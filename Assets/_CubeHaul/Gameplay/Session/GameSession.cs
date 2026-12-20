using System;
using System.Collections.Generic;
using CubeHaul.Domain;
using CubeHaul.Gameplay.Roads;
using CubeHaul.Gameplay.Shuffle;
using CubeHaul.Gameplay.Trucks;
using CubeHaul.Gameplay.Wild;
using CubeHaul.Levels;

namespace CubeHaul.Gameplay.Session
{
    /// <summary>
    /// One level being played with trucks (Task 15, docs/SESSION.md): the rules (<see cref="GameEngine"/>) joined to
    /// main.ts's clock, engine-free. <see cref="Advance"/> is one frame of main.ts App.update, in the same order:
    /// <list type="number">
    /// <item>slot cooldowns count down (simulation time = real time × speed);</item>
    /// <item>while Playing, GameEngine.Tick with the ready slots: each claimed cube gets a truck (cheapest ramp lane), the
    /// slot waits POP_INTERVAL, an emptied crate leaves;</item>
    /// <item>each ramp lane lets its next truck out when its spacing is up;</item>
    /// <item>the trucks move; one reaching its cube collects it (GameEngine.Collect) right then, loads, drives home; mystery
    /// cubes that collection revealed are told (<see cref="CubeRevealed"/>, Task 42), then the layers of ice it broke
    /// (<see cref="IceCracked"/>, Task 43);</item>
    /// <item>trucks back in the tunnel leave; tapped crates fly on in real time and land.</item>
    /// </list>
    /// So a cube is claimed by exactly one truck and leaves the board only when that truck picks it up; the cubes
    /// behind it stay closed until then. The speed (1x, 2x, 3x) scales driving, loading, cooldowns and lane spacing,
    /// but not the crate flight (B-31, B-32). The same calls with the same frame times give the same game as
    /// cube-hunt (golden sessions/*.json).
    /// </summary>
    public sealed class GameSession
    {
        readonly List<Dispatch> sent = new List<Dispatch>(SimConstants.MaxSlots);
        readonly List<int> landed = new List<int>(SimConstants.MaxSlots);
        readonly Func<int, bool> docked;
        /// <summary>Mystery cubes revealed so far that <see cref="CubeRevealed"/> has told about (Board.RevealedCount).</summary>
        int revealsTold;
        /// <summary>Layers of ice lost so far that <see cref="IceCracked"/> has told about (Board.CrackCount).</summary>
        int cracksTold;
        /// <summary>Keys earned so far that <see cref="KeyCollected"/> has told about (Board.EarnedCount).</summary>
        int keysTold;
        /// <summary>Locks opened so far that <see cref="LockOpened"/> has told about (Board.OpenedCount).</summary>
        int locksTold;
        /// <summary>Cubes uncovered so far that <see cref="CubeUncovered"/> has told about (Board.UncoveredCount).</summary>
        int uncoversTold;
        /// <summary>Road openings opened so far that <see cref="RoadOpened"/> has told about (Board.RoadOpenedCount).</summary>
        int roadsTold;

        public GameSession(GameEngine game)
        {
            Game = game ?? throw new ArgumentNullException(nameof(game));
            Roads = RoadPathPlanner.ForBoard(game.Board);
            Scheduler = new DispatchScheduler();
            Fleet = new TruckFleet(Roads);
            Fleet.Continued += OnContinued;
            docked = IsDocked;
            // Cubes revealed before the first move (exposed from the start) were never hidden from the player.
            revealsTold = game.Board.RevealedCount;
            cracksTold = game.Board.CrackCount;
            keysTold = game.Board.EarnedCount;
            locksTold = game.Board.OpenedCount;
            uncoversTold = game.Board.UncoveredCount;
            roadsTold = game.Board.RoadOpenedCount;
        }

        /// <summary>A copy of another session exactly as it is now (<see cref="Copy"/>).</summary>
        GameSession(GameSession from)
        {
            Game = from.Game.Copy();
            Roads = RoadPathPlanner.ForBoard(Game.Board);
            Scheduler = from.Scheduler.Copy();
            Fleet = new TruckFleet(from.Fleet, Roads);
            Fleet.Continued += OnContinued;
            Speed = from.Speed;
            RealTime = from.RealTime;
            SimTime = from.SimTime;
            Frames = from.Frames;
            SlotBoostUsed = from.SlotBoostUsed;
            WildTrucksSent = from.WildTrucksSent;
            Seed = from.Seed;
            ShufflesDone = from.ShufflesDone;
            OverlayDelay = from.OverlayDelay;
            docked = IsDocked;
            revealsTold = Game.Board.RevealedCount;
            cracksTold = Game.Board.CrackCount;
            keysTold = Game.Board.EarnedCount;
            locksTold = Game.Board.OpenedCount;
            uncoversTold = Game.Board.UncoveredCount;
            roadsTold = Game.Board.RoadOpenedCount;
        }

        /// <summary>The crate in this slot has landed (none is flying there).</summary>
        bool IsDocked(int slot) => !Scheduler.IsFlying(slot);

        void OnContinued(TruckMotion truck, bool slotEmptied)
        {
            TruckContinued?.Invoke(truck);
            // Its claim took the crate's last unit: the crate leaves the dock, as when a slot sends its last truck.
            if (slotEmptied) CrateEmptied?.Invoke(truck.Slot, truck.Color);
        }

        /// <summary>
        /// An independent copy of the whole session as it is now (Task 33, docs/UNDO.md): the game (board, claims, tray,
        /// slots), the slot cooldowns and the crates still flying, every truck where it is (ramp queues, the road, loading),
        /// the speed, the clocks, the +1 Slot flag, the Wild Trucks sent and the Shuffle's seed and count (Task 35).
        /// Nothing is shared but the level's fixed data; the copy sends no event to anyone listening to this one. The rules
        /// have no randomness (the Shuffle draws only from the seed and count), so nothing else is needed for the copy to
        /// play exactly as this one would.
        /// </summary>
        public GameSession Copy() => new GameSession(this);

        /// <summary>This session was made by undoing a move (a copy of a checkpoint), not by starting the level.</summary>
        public bool IsRestored { get; internal set; }

        /// <summary>A fresh game of this level (its rules and its trucks' cargo capacity, Task 48, included).</summary>
        public static GameSession For(LevelDefinition level) => new GameSession(level.CreateGame());

        public GameEngine Game { get; }
        public RoadPathPlanner Roads { get; }
        public DispatchScheduler Scheduler { get; }
        public TruckFleet Fleet { get; }

        /// <summary>1, 2 or 3 (main.ts speed button).</summary>
        public int Speed { get; private set; } = 1;
        /// <summary>Real seconds since the level started.</summary>
        public double RealTime { get; private set; }
        /// <summary>Simulation seconds (each frame's real time × the speed).</summary>
        public double SimTime { get; private set; }
        public long Frames { get; private set; }
        /// <summary>The +1 Slot booster was used (once per level, B-30).</summary>
        public bool SlotBoostUsed { get; private set; }
        /// <summary>Wild Trucks sent this game (Task 34).</summary>
        public int WildTrucksSent { get; private set; }
        /// <summary>
        /// The session's seed (Task 35): with <see cref="ShufflesDone"/>, where the Shuffle's random orders come from. The
        /// rules themselves have no randomness; a scene sets it when the level starts (TrayShuffle.SeedFor its id).
        /// </summary>
        public int Seed { get; set; }
        /// <summary>Shuffles done this game (Task 35): each one draws new orders.</summary>
        public int ShufflesDone { get; private set; }
        /// <summary>Real seconds since the game ended and the last truck came home (main.ts overlayDelay, B-36).</summary>
        public double OverlayDelay { get; private set; }

        /// <summary>Trucks on the road or waiting in the ramp (main.ts trucksOut).</summary>
        public int TrucksOut => Fleet.Count;
        /// <summary>Won or stuck, and every truck is home.</summary>
        public bool IsOver => Game.Status != GameStatus.Playing && Fleet.Count == 0;
        /// <summary>The end panel would be showing (main.ts: overlayDelay has reached 0.4 s).</summary>
        public bool ShowsEndPanel => OverlayDelay >= SimConstants.EndPanelDelay;
        /// <summary>
        /// The +1 Slot booster is still there: once per level, up to MAX_SLOTS, not after a win (main.ts canSlot, B-30).
        /// The session never charges for it: no ad or purchase stands in front of it (Task 17); with the coin economy on,
        /// GameSessionDriver.AddSlot pays for it once it is added (Task 37, docs/ECONOMY.md).
        /// </summary>
        public bool CanAddSlot => !SlotBoostUsed && Game.State.SlotCount < SimConstants.MaxSlots && Game.Status != GameStatus.Won;

        /// <summary>A crate was tapped from a column into a slot (it now flies there).</summary>
        public event Action<int, int> CrateTapped;
        /// <summary>A tap was refused because every slot is full (main.ts shakes the tray).</summary>
        public event Action<int> TapRefused;
        /// <summary>A crate landed in its slot; it may send trucks from now on.</summary>
        public event Action<int> CrateLanded;
        /// <summary>A crate's last truck left: the slot (and the crate's color) is free again.</summary>
        public event Action<int, int> CrateEmptied;
        /// <summary>A truck was sent for a claimed cube; it waits in its ramp lane.</summary>
        public event Action<TruckMotion> TruckSent;
        /// <summary>
        /// A big truck collected a cube and its haul claimed the next one (Task 48, docs/MECHANICS.md): it drives there
        /// from where it stands once it has loaded (TruckMotion.NextRoute). Raised after <see cref="CubeCollected"/>; if
        /// that claim emptied its crate, <see cref="CrateEmptied"/> follows.
        /// </summary>
        public event Action<TruckMotion> TruckContinued;
        public event Action SlotAdded;
        /// <summary>
        /// A Wild Truck was sent (Task 34): the truck (also reported by <see cref="TruckSent"/>) and the crate whose truck it
        /// stands in for. A slot crate emptied by it is also reported by <see cref="CrateEmptied"/>.
        /// </summary>
        public event Action<TruckMotion, WildSource> WildTruckSent;
        public event Action<int> SpeedChanged;
        /// <summary>The tray was shuffled (Task 35): the plan applied. Only the tray changed.</summary>
        public event Action<ShufflePlan> TrayShuffled;
        /// <summary>
        /// A mystery cube showed its color (Task 42, docs/MECHANICS.md): its cell and its real color. Raised once per cube,
        /// in the frame the cube that revealed it was collected, after <see cref="CubeCollected"/>. The rule is the
        /// board's; the view only shows it (the question mark goes, a short reveal animation plays).
        /// </summary>
        public event Action<int, int> CubeRevealed;
        /// <summary>
        /// An iced cube lost a layer (Task 43, docs/MECHANICS.md): its cell and the layers left (0 = melted, it can be
        /// collected now). Raised once per layer, in order, in the frame the neighbor that broke it was collected, after
        /// <see cref="CubeRevealed"/>. The rule is the board's; the view's animation changes nothing.
        /// </summary>
        public event Action<int, int> IceCracked;
        /// <summary>
        /// A key was earned (Task 44, docs/MECHANICS.md): the key (its number on the board, the order of rules.keys.cubes)
        /// and the cell of the key cube collected. Raised once per key, in the frame the cube was collected (never when it
        /// was claimed), after <see cref="IceCracked"/>, before the <see cref="LockOpened"/> it causes.
        /// </summary>
        public event Action<int, int> KeyCollected;
        /// <summary>
        /// A lock opened (Task 44): its cell (a locked cube, now free to collect, or a gate, now open road) and its key.
        /// Raised once per lock, in order, after the <see cref="KeyCollected"/> that opened it. The rule is the board's.
        /// </summary>
        public event Action<int, int> LockOpened;
        /// <summary>
        /// A stacked cell's top cube was collected and the cube under it is the cell's cube now (Task 46,
        /// docs/MECHANICS.md): its cell and that cube's color. Raised once per cell, in the frame the top cube was collected,
        /// after <see cref="CubeCollected"/>. The cube can be claimed at once; the cell still blocks the way.
        /// </summary>
        public event Action<int, int> CubeUncovered;
        /// <summary>
        /// A road opening opened (Task 47, docs/ROADS.md): its index in the level's order (Board.RoadOpeningAt). Raised once
        /// per opening, in order, in the frame its cube was collected or its key earned (never on a claim), after
        /// <see cref="LockOpened"/>. From then on new trucks plan on the bigger network; the trucks already sent keep
        /// their routes.
        /// </summary>
        public event Action<int> RoadOpened;

        /// <summary>Trucks leaving the ramp, collecting, loading, returning: see <see cref="TruckFleet"/>.</summary>
        public event Action<TruckMotion> TruckLaunched
        {
            add => Fleet.Launched += value;
            remove => Fleet.Launched -= value;
        }

        public event Action<TruckMotion> CubeCollected
        {
            add => Fleet.Collected += value;
            remove => Fleet.Collected -= value;
        }

        public event Action<TruckMotion> TruckLoaded
        {
            add => Fleet.Loaded += value;
            remove => Fleet.Loaded -= value;
        }

        public event Action<TruckMotion> TruckReturned
        {
            add => Fleet.Returned += value;
            remove => Fleet.Returned -= value;
        }

        public void SetSpeed(int speed)
        {
            if (speed < 1 || speed > 3) throw new ArgumentOutOfRangeException(nameof(speed), "1, 2 or 3");
            if (speed == Speed) return;
            Speed = speed;
            SpeedChanged?.Invoke(speed);
        }

        /// <summary>main.ts speed button: 1x → 2x → 3x → 1x.</summary>
        public int CycleSpeed()
        {
            SetSpeed(Speed % 3 + 1);
            return Speed;
        }

        /// <summary>
        /// main.ts tapColumn: the column's front crate goes to the first free slot and starts flying there. Refused
        /// (-1) for an empty column or when the game is over; with every slot full it is refused and reported.
        /// </summary>
        public int Tap(int col)
        {
            if (Game.State.Front(col) == null || Game.Status != GameStatus.Playing) return -1;
            if (!Game.State.HasFreeSlot())
            {
                TapRefused?.Invoke(col);
                return -1;
            }
            int slot = Game.Tap(col);
            if (slot < 0) return -1;
            Scheduler.CrateTapped(slot);
            CrateTapped?.Invoke(col, slot);
            return slot;
        }

        /// <summary>main.ts addSlot: the +1 Slot booster, once per level and up to MAX_SLOTS; un-sticks the game.</summary>
        public bool AddSlot()
        {
            if (!CanAddSlot) return false;
            SlotBoostUsed = true;
            Game.AddSlot();
            OverlayDelay = 0;
            SlotAdded?.Invoke();
            return true;
        }

        /// <summary>Why a Wild Truck cannot go for the cube in <paramref name="cell"/> now; None when it can (Task 34).</summary>
        public WildBlock WildBlockerFor(int cell)
        {
            switch (Game.Status)
            {
                case GameStatus.Won: return WildBlock.Won;
                case GameStatus.Stuck: return WildBlock.Stuck;
            }
            Board board = Game.Board;
            if (cell < 0 || cell >= board.CellCount || board.Cell(cell) == Cells.Empty) return WildBlock.NoCube;
            if (board.IsClaimed(cell)) return WildBlock.Claimed;
            if (board.IsHidden(cell)) return WildBlock.Hidden;
            if (board.IsIced(cell)) return WildBlock.Frozen;
            if (board.IsLocked(cell)) return WildBlock.KeyLocked;
            if (!board.IsReachable(cell)) return WildBlock.Unreachable;
            if (!Game.FindWildSource(board.Cell(cell), docked, out _, out _, out _, out _)) return WildBlock.NoTruckLeft;
            return WildBlock.None;
        }

        /// <summary>
        /// A Wild Truck (Task 34, docs/WILD_TRUCK.md) for the cube in <paramref name="cell"/>: one step of the game
        /// (GameEngine.WildDispatch: the cube claimed, one truck of a crate of its color taken) and the truck queued in
        /// its ramp lane like any other, on the roads the rules allow. It then collects its cube and drives home as every
        /// truck does. Slots and their cooldowns are untouched; a crate emptied while still flying to its slot never
        /// lands. Returns the truck, or null (nothing changed) when <see cref="WildBlockerFor"/> says no.
        /// </summary>
        public TruckMotion SendWildTruck(int cell)
        {
            if (WildBlockerFor(cell) != WildBlock.None) return null;
            if (!Game.WildDispatch(cell, docked, out Dispatch d, out WildSource source)) return null;
            if (source.InSlot && source.Emptied) Scheduler.CancelFlight(source.Slot);
            TruckMotion truck = Fleet.Send(d);
            truck.Wild = true;
            WildTrucksSent++;
            TruckSent?.Invoke(truck);
            WildTruckSent?.Invoke(truck, source);
            if (source.InSlot && source.Emptied) CrateEmptied?.Invoke(source.Slot, source.Color);
            return truck;
        }

        /// <summary>
        /// The next Shuffle's plan (Task 35, docs/SHUFFLE.md): a preview, nothing changes (<see cref="TrayShuffle.Plan"/>).
        /// </summary>
        public ShufflePlan PlanShuffle(int maxCandidates = TrayShuffle.DefaultCandidates, int maxTicks = TrayShuffle.DefaultMaxTicks) =>
            TrayShuffle.Plan(this, maxCandidates, maxTicks);

        /// <summary>
        /// Shuffles the tray (Task 35, docs/SHUFFLE.md): plans, then applies (<see cref="ApplyShuffle"/>). The plan says what
        /// happened: <see cref="ShufflePlan.Ok"/> when the tray changed, otherwise why not (nothing changed).
        /// </summary>
        public ShufflePlan Shuffle(int maxCandidates = TrayShuffle.DefaultCandidates, int maxTicks = TrayShuffle.DefaultMaxTicks)
        {
            ShufflePlan plan = PlanShuffle(maxCandidates, maxTicks);
            return !plan.Ok || ApplyShuffle(plan) ? plan : ShufflePlan.Refused(ShuffleBlock.Stale);
        }

        /// <summary>
        /// Puts the tray in the plan's order: only the tray changes (no slot, flight, truck or cube), the shuffle count goes
        /// up and <see cref="TrayShuffled"/> is raised. False, and nothing changes, for a refusal or a plan made for another
        /// state (stale: a tap, a truck sent or a cube collected since, another shuffle, another session).
        /// </summary>
        public bool ApplyShuffle(ShufflePlan plan)
        {
            if (!TrayShuffle.Fits(plan, this) || Game.Status != GameStatus.Playing) return false;
            if (!Game.RearrangeTray(plan.Order)) return false;
            ShufflesDone++;
            TrayShuffled?.Invoke(plan);
            return true;
        }

        /// <summary>
        /// Raises <see cref="CubeRevealed"/>, <see cref="IceCracked"/>, <see cref="KeyCollected"/> and
        /// <see cref="LockOpened"/>, <see cref="CubeUncovered"/> and <see cref="RoadOpened"/> for what the board logged since
        /// the last time (Tasks 42–44, 46, 47).
        /// </summary>
        void TellReveals()
        {
            Board board = Game.Board;
            while (revealsTold < board.RevealedCount)
            {
                int cell = board.RevealedAt(revealsTold++);
                CubeRevealed?.Invoke(cell, board.Cell(cell));
            }
            while (cracksTold < board.CrackCount)
            {
                (int cell, int left) = board.CrackAt(cracksTold++);
                IceCracked?.Invoke(cell, left);
            }
            while (keysTold < board.EarnedCount)
            {
                (int key, int cell) = board.EarnedAt(keysTold++);
                KeyCollected?.Invoke(key, cell);
            }
            while (locksTold < board.OpenedCount)
            {
                (int cell, int key) = board.OpenedAt(locksTold++);
                LockOpened?.Invoke(cell, key);
            }
            while (uncoversTold < board.UncoveredCount)
            {
                (int cell, int color) = board.UncoveredAt(uncoversTold++);
                CubeUncovered?.Invoke(cell, color);
            }
            while (roadsTold < board.RoadOpenedCount)
            {
                // Counted outside the call: ?.Invoke skips its arguments when nobody listens.
                int opening = board.RoadOpenedAt(roadsTold++);
                RoadOpened?.Invoke(opening);
            }
        }

        /// <summary>One frame of main.ts update(<paramref name="realSeconds"/>); see the class notes for the order.</summary>
        public void Advance(double realSeconds)
        {
            if (realSeconds < 0 || double.IsNaN(realSeconds)) throw new ArgumentOutOfRangeException(nameof(realSeconds));
            double sdt = realSeconds * Speed;
            RealTime += realSeconds;
            SimTime += sdt;
            Frames++;

            Scheduler.AdvanceCooldowns(sdt);
            if (Game.Status == GameStatus.Playing)
            {
                Game.Tick(Scheduler.Ready, sent);
                for (int k = 0; k < sent.Count; k++)
                {
                    Dispatch d = sent[k];
                    TruckMotion truck = Fleet.Send(d, Game.CargoCapacity);
                    Scheduler.TruckSent(d.Slot);
                    TruckSent?.Invoke(truck);
                    // That was the crate's last truck: it leaves the dock.
                    if (Game.State.SlotAt(d.Slot) == null) CrateEmptied?.Invoke(d.Slot, d.Color);
                }
            }

            Fleet.AdvanceRamp(sdt);
            Fleet.AdvanceCars(sdt, Game);
            TellReveals();

            landed.Clear();
            Scheduler.AdvanceFlights(realSeconds, landed);
            for (int k = 0; k < landed.Count; k++) CrateLanded?.Invoke(landed[k]);

            if (Game.Status != GameStatus.Playing && Fleet.Count == 0) OverlayDelay += realSeconds;
        }
    }
}

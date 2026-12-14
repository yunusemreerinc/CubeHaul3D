using System;
using System.Collections.Generic;
using CubeHaul.Gameplay.Grid;
using CubeHaul.Gameplay.Layout;
using CubeHaul.Gameplay.Visual;

namespace CubeHaul.Gameplay.Environments
{
    /// <summary>
    /// Where decoration may stand and how much of it each quality level draws (Task 39, docs/ENVIRONMENTS.md).
    ///
    /// The play area is kept clear: the board with its road and the trucks on it, the ramp and the tunnel's driveway, and
    /// the whole column of the slots and the tray (the HUD, where the player taps), each with a margin. A prop must stand
    /// outside all of them, and so must everything the camera shows of it: seen from the tilted camera a prop's top
    /// appears further up the screen than its foot, as if it stood <c>height × cot(pitch)</c> further from the camera,
    /// so the rules sweep its footprint that far towards the board too (<see cref="MinPitch"/>: the steepest view the
    /// rules allow for). Decoration only ever sits on the ground around the play area, so the routes, the board's
    /// coordinates and every tap stay exactly where they were. Engine-free.
    /// </summary>
    public static class EnvironmentRules
    {
        /// <summary>Clear space around the play area, design units.</summary>
        public const double Margin = 6;
        /// <summary>
        /// The flattest camera tilt the rules hold for (degrees; the game's camera is at 55°). A prop's top sweeps
        /// <c>height × cot(MinPitch)</c> towards the board.
        /// </summary>
        public const double MinPitch = 45;
        /// <summary>Props at least this tall (design units, after scaling) cast realtime shadows on Medium; on High every prop does.</summary>
        public const double LargeProp = 24;
        /// <summary>At most this many props an environment.</summary>
        public const int MaxProps = 64;
        /// <summary>At most this many ambient particles alive at once.</summary>
        public const int MaxAmbient = 48;

        /// <summary>The board (with its road and everything driving on it), plus <see cref="Margin"/>.</summary>
        public static readonly RectD Board = RectD.FromMinMax(SimConstants.BoardX - Margin, SimConstants.BoardY - Margin,
            SimConstants.BoardX + SimConstants.BoardWidth + Margin, SimConstants.BoardY + SimConstants.BoardHeight + Margin);
        /// <summary>The ramp: the tunnel's portal and the driveway between it and the board, down to the HUD.</summary>
        public static readonly RectD Ramp = RectD.FromMinMax(DesignLayout.Tunnel.XMin - 12 - Margin, SimConstants.BoardY + SimConstants.BoardHeight,
            DesignLayout.Tunnel.XMax + 12 + Margin, DesignLayout.HudTop);
        /// <summary>
        /// The slots and the tray, and the ground under them (drawn flat as UI, tapped by the player): the whole column
        /// below the HUD's top, a little wider than the design screen (a wide tray scrolls past its edges).
        /// </summary>
        public static readonly RectD Hud = RectD.FromMinMax(-40, DesignLayout.HudTop - Margin, DesignLayout.Width + 40, 100000);

        /// <summary>
        /// The top bar (the level title and the restart, previous, next and speed buttons), as ground: the camera fits the
        /// board's far edge (<see cref="DesignLayout.WorldContent"/>) right under the bar on every screen where the board
        /// fills the height, so all ground beyond that edge, across the whole width, shows behind the bar.
        /// </summary>
        public static readonly RectD Header = RectD.FromMinMax(-100000, -100000, 100000, DesignLayout.WorldContent.YMin);

        /// <summary>The ground decoration must keep off (design units, y down).</summary>
        public static readonly IReadOnlyList<RectD> KeepOut = new[] { Board, Ramp, Hud, Header };

        /// <summary>
        /// Where the ambient particles (leaves, petals, dust) are born: two bands of ground beside the board, beyond the
        /// design screen's sides (seen on tablets and wide screens), clear of the top bar and the slots. Particles drift at
        /// most <see cref="AmbientDrift"/> in any direction while they live; even at their highest, seen at
        /// <see cref="MinPitch"/>, they stay off the play area (a test checks).
        /// </summary>
        public static readonly IReadOnlyList<RectD> AmbientAreas = new[]
        {
            RectD.FromMinMax(-240, 130, -32, 496),
            RectD.FromMinMax(DesignLayout.Width + 32, 130, DesignLayout.Width + 240, 496),
        };
        public const double AmbientDrift = 18;
        /// <summary>How high above the ground ambient particles are born (design units).</summary>
        public const double AmbientMinHeight = 8, AmbientMaxHeight = 30;
        /// <summary>Seconds an ambient particle lives.</summary>
        public const double AmbientLifetime = 4;

        /// <summary>
        /// The ground a prop covers: its kind's box scaled, turned by its yaw, as the design rectangle around it.
        /// </summary>
        public static RectD Footprint(PropPlacement p)
        {
            PropShape s = PropKinds.Of(p.Kind);
            double yaw = p.Yaw * Math.PI / 180;
            double c = Math.Abs(Math.Cos(yaw)), sn = Math.Abs(Math.Sin(yaw));
            double w = (s.Width * c + s.Depth * sn) * p.Scale, d = (s.Width * sn + s.Depth * c) * p.Scale;
            return new RectD(p.X - w / 2, p.Y - d / 2, w, d);
        }

        /// <summary>The prop's height, design units.</summary>
        public static double Height(PropPlacement p) => PropKinds.Of(p.Kind).Height * p.Scale;

        /// <summary>
        /// Everything of the prop the camera may show, as ground: its footprint swept towards the board (smaller design y)
        /// by its height seen at <see cref="MinPitch"/>.
        /// </summary>
        public static RectD Silhouette(PropPlacement p)
        {
            RectD f = Footprint(p);
            double sweep = Height(p) / Math.Tan(MinPitch * Math.PI / 180);
            return RectD.FromMinMax(f.XMin, f.YMin - sweep, f.XMax, f.YMax);
        }

        /// <summary>True if neither the prop nor anything the camera shows of it touches the play area.</summary>
        public static bool IsClear(PropPlacement p)
        {
            RectD s = Silhouette(p);
            foreach (RectD k in KeepOut)
                if (k.Overlaps(s, 0)) return false;
            return true;
        }

        /// <summary>Whether a quality level draws the prop at all (its <see cref="PropPlacement.Detail"/> and up).</summary>
        public static bool Draws(PropPlacement p, QualityTier tier) => tier >= p.Detail;

        /// <summary>
        /// Whether the prop casts a realtime shadow: never without shadow maps (Low), on Medium only the large props, on
        /// High every prop.
        /// </summary>
        public static bool CastsShadow(PropPlacement p, VisualProfile profile) =>
            profile.RealtimeShadows && (profile.SoftShadows || Height(p) >= LargeProp);

        /// <summary>
        /// Ambient particles alive at once: none on Low or with effects off, else the environment's count scaled like the
        /// game's other particles.
        /// </summary>
        public static int AmbientParticles(EnvironmentDefinition e, VisualProfile profile)
        {
            if (e == null || e.Ambient == AmbientKind.None || profile.Tier == QualityTier.Low || !profile.HasParticles) return 0;
            return profile.Particles(e.AmbientCount);
        }

        /// <summary>
        /// The shared light language: the sun stays a near-white, slightly warm or cool, of about the default table's
        /// strength, and the ambient light stays light and near-neutral, so a picture's colors (and two close ones) read
        /// the same in every environment. Empty when the light keeps to it.
        /// </summary>
        public static IEnumerable<string> LightProblems(EnvironmentLight l)
        {
            if (l == null)
            {
                yield return "no light";
                yield break;
            }
            if (Min(l.Sun) < 0.85 || Spread(l.Sun) > 0.12) yield return $"sun {l.Sun} is not a near-white (every channel 0.85+, spread 0.12 at most)";
            if (!(l.Intensity >= 1.0 && l.Intensity <= 1.3)) yield return $"sun intensity {l.Intensity} is not 1..1.3";
            if (Min(l.Sky) < 0.72 || Spread(l.Sky) > 0.12) yield return $"ambient sky {l.Sky} is not light and near-neutral";
            if (Min(l.Equator) < 0.55 || Spread(l.Equator) > 0.14) yield return $"ambient equator {l.Equator} is not light and near-neutral";
            if (Min(l.Ground) < 0.3 || Spread(l.Ground) > 0.16) yield return $"ambient ground {l.Ground} is not near-neutral";
        }

        static double Min(PaletteColor c) => Math.Min(c.R, Math.Min(c.G, c.B)) / 255.0;
        static double Spread(PaletteColor c) => (Math.Max(c.R, Math.Max(c.G, c.B)) - Math.Min(c.R, Math.Min(c.G, c.B))) / 255.0;
    }
}

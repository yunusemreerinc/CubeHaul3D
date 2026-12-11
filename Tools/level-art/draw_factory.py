"""Draws the Factory theme's levels (LevelSources/factory), one pixel per cube.

Twenty-four things of a factory, each on a 48 x 36 board over a pale concrete grey: conveyor belt, bottling line,
smokestack, pulley, pallet jack, oil can, cardboard box, lathe, drill press, anvil, welding mask, pressure gauge,
control panel, time clock, overhead crane, crucible, steel coil, storage tank, cooling tower, shipping container,
loading dock, sewing machine, ear defenders and pipe valve. Drawn from simple shapes only (no outside artwork, no
brand and no company's logo); the levels are played by measured difficulty, not in this order. The factory, the gear,
the wrench, the hammer, the oil drum, the toolbox and the safety vest are emoji levels already, the forklift and the
hard hat construction things, the robot arm a robot and the punch card a computer thing: level names stay unique.

Colours too close together merge into one when a picture is made into a level, so the script stops if any two colours
of a picture are nearer than MIN_DISTANCE (RGB).

    python3 Tools/level-art/draw_factory.py LevelSources/factory

The pictures are drawn 48 x 36; those whose top row and bottom row are each one colour were then made 48 x 48
by Tools/level-art/pad_to_48x48.py (six rows more above and below): run it again after drawing them.

Needs Pillow.
"""
import itertools, math, os, sys
from PIL import Image, ImageDraw

W, H = 48, 36
MIN_DISTANCE = 40
BG = '#e6e1d6'                                                             # a pale concrete grey
RED, DRED, ORG, YEL, LYEL = '#d93a3a', '#8c2020', '#f08a24', '#f5c022', '#fbe38a'
CARD, DCARD, WOOD = '#c8955a', '#8a5a2b', '#a8703a'
BLUE, LBLUE, NAVY, TEAL = '#3d7bd6', '#9cc7f0', '#22325e', '#2a9d8f'
GRN, MGRN, DGRN = '#4cae4f', '#4f8a6b', '#2e5a44'
GREY, LGREY, DGREY, INK, WHT = '#8f98a6', '#b8bec8', '#4f5664', '#262a33', '#ffffff'
ORDER = ['conveyor-belt', 'bottling-line', 'smokestack', 'pulley', 'pallet-jack', 'oil-can', 'cardboard-box', 'lathe',
         'drill-press', 'anvil', 'welding-mask', 'pressure-gauge', 'control-panel', 'time-clock', 'overhead-crane',
         'crucible', 'steel-coil', 'storage-tank', 'cooling-tower', 'shipping-container', 'loading-dock',
         'sewing-machine', 'ear-defenders', 'pipe-valve']
NAMES = {s: ' '.join(w.capitalize() for w in s.split('-')) for s in ORDER}


def rgb(h): return tuple(int(h[i:i + 2], 16) for i in (1, 3, 5)) + (255,)


class Pic:
    def __init__(self):
        self.im = Image.new('RGBA', (W, H), rgb(BG))
        self.d = ImageDraw.Draw(self.im)
    def ell(self, box, c): self.d.ellipse(box, fill=rgb(c))
    def ring(self, box, c, w=1): self.d.ellipse(box, outline=rgb(c), width=w)
    def rect(self, box, c): self.d.rectangle(box, fill=rgb(c))
    def frame(self, box, c, w=1): self.d.rectangle(box, outline=rgb(c), width=w)
    def rrect(self, box, r, c): self.d.rounded_rectangle(box, r, fill=rgb(c))
    def poly(self, pts, c): self.d.polygon(pts, fill=rgb(c))
    def line(self, pts, c, w=1): self.d.line(pts, fill=rgb(c), width=w)
    def arc(self, box, a, b, c, w=1): self.d.arc(box, a, b, fill=rgb(c), width=w)
    def dot(self, x, y, c): self.d.point((x, y), fill=rgb(c))
    def circle(self, x, y, r, c): self.ell((x - r, y - r, x + r, y + r), c)


def conveyor_belt(p):
    for x in (8, 22, 38): p.rect((x, 29, x + 2, 35), DGREY)                # the legs
    p.rrect((2, 23, 45, 29), 3, DGREY)                                     # the belt
    for x in range(6, 44, 6): p.circle(x, 26, 1, LGREY)                    # its rollers
    for (x, w, h) in ((5, 10, 9), (19, 9, 13), (33, 10, 8)):               # boxes riding on it
        p.rect((x, 22 - h, x + w, 22), CARD)
        p.rect((x + w // 2 - 1, 22 - h, x + w // 2, 22), YEL)              # their tape
    p.poly([(40, 4), (46, 8), (40, 12)], DGREY); p.rect((30, 7, 40, 9), DGREY)  # the way it runs


def bottling_line(p):
    p.rect((14, 1, 33, 6), LGREY); p.rect((17, 6, 18, 9), DGREY); p.rect((29, 6, 30, 9), DGREY)  # the filler
    p.rect((0, 28, 47, 31), DGREY)                                         # the belt
    for x in (6, 22, 40): p.rect((x, 31, x + 2, 35), DGREY)
    for x in range(3, 46, 8):                                              # the bottles
        p.rect((x + 1, 11, x + 3, 15), GRN); p.rrect((x - 1, 15, x + 5, 27), 2, GRN)
        p.rect((x + 1, 10, x + 3, 11), RED)                                # their caps
        p.rect((x, 19, x + 4, 23), WHT)                                    # and labels


def smokestack(p):
    for (x, h) in ((8, 26), (17, 22)):                                     # the chimneys
        p.rect((x, 34 - h, x + 4, 22), RED)
        for y in range(34 - h + 2, 22, 6): p.rect((x, y, x + 4, y + 1), WHT)
    p.ell((3, 0, 15, 7), LGREY); p.ell((12, 3, 22, 10), LGREY); p.ell((20, 0, 30, 6), LGREY)  # the smoke
    p.poly([(4, 22), (14, 16), (14, 22), (24, 16), (24, 22), (34, 16), (34, 22), (44, 16), (44, 35), (4, 35)], DRED)  # sawtooth roof
    for x in range(8, 41, 8): p.rect((x, 26, x + 4, 30), YEL)              # lit windows


def pulley(p):
    p.rect((4, 0, 43, 2), DGREY); p.rect((22, 2, 25, 6), DGREY)            # the beam and the bracket
    p.circle(24, 12, 7, GREY); p.circle(24, 12, 5, BG)                     # the wheel
    for a in range(0, 360, 60): p.line([(24, 12), (24 + 5 * math.cos(math.radians(a)), 12 + 5 * math.sin(math.radians(a)))], GREY)
    p.circle(24, 12, 1, DGREY)
    p.line([(17, 12), (17, 23)], WOOD, 2); p.line([(31, 12), (31, 34)], WOOD, 2)  # the rope
    p.rect((11, 23, 23, 33), ORG); p.frame((11, 23, 23, 33), DRED)         # the load
    p.line([(17, 23), (17, 25)], DRED)


def pallet_jack(p):
    p.rect((18, 29, 46, 30), WOOD); p.rect((18, 32, 46, 33), WOOD)         # the pallet
    for x in (18, 31, 44): p.rect((x, 30, x + 2, 32), WOOD)
    p.rect((20, 15, 31, 28), CARD); p.rect((32, 19, 44, 28), CARD)         # boxes on it
    p.rect((25, 15, 26, 28), WOOD); p.rect((37, 19, 38, 28), WOOD)
    p.rect((10, 25, 16, 31), RED); p.line([(13, 25), (4, 6)], RED, 2)     # the jack and its handle
    p.rect((1, 3, 7, 5), INK)
    p.circle(13, 32, 2, INK)


def oil_can(p):
    p.ell((6, 26, 30, 34), DGREY)                                          # the base
    p.poly([(8, 30), (28, 30), (21, 13), (15, 13)], LGREY)                 # the cone body
    p.rect((10, 22, 26, 26), RED)                                          # its label band
    p.line([(18, 13), (43, 3)], DGREY, 2)                                  # the long spout
    p.arc((3, 12, 21, 32), 100, 250, DGREY, 2)                             # the handle
    p.ell((42, 7, 45, 12), YEL); p.ell((42, 15, 45, 19), YEL)              # oil drops


def cardboard_box(p):
    p.poly([(4, 8), (14, 2), (24, 8)], DCARD); p.poly([(24, 8), (34, 2), (44, 8)], DCARD)  # the open flaps
    p.rect((4, 8, 44, 34), CARD)                                           # the box
    p.rect((4, 8, 44, 10), DCARD)
    p.rect((22, 8, 26, 34), YEL)                                           # the tape
    for x in (9, 32):                                                      # this way up
        p.poly([(x, 18), (x + 3, 14), (x + 6, 18)], INK); p.rect((x + 2, 18, x + 4, 23), INK)
    p.rect((8, 27, 17, 29), INK)


def lathe(p):
    for x in (6, 38): p.rect((x, 24, x + 4, 35), DGREY)                    # the legs
    p.rect((2, 20, 45, 24), DGREY)                                         # the bed
    p.rect((3, 6, 14, 20), MGRN)                                           # the headstock
    p.rect((14, 10, 17, 16), INK)                                          # the chuck
    p.rect((17, 11, 34, 15), LGREY)                                        # the work turning
    p.rect((34, 9, 42, 20), MGRN); p.rect((31, 12, 34, 14), INK)           # the tailstock
    p.rect((22, 16, 27, 20), MGRN); p.poly([(24, 15), (26, 15), (25, 16)], INK)  # the tool post
    for (x, y) in ((28, 17), (30, 18), (21, 18)): p.dot(x, y, ORG)          # chips flying


def drill_press(p):
    p.rect((10, 31, 36, 35), DGREY)                                        # the base
    p.rect((27, 4, 30, 31), LGREY)                                         # the column
    p.rect((10, 22, 31, 24), DGREY)                                        # the table
    p.rect((13, 18, 24, 21), WOOD)                                         # a block on it
    p.rrect((11, 2, 33, 12), 2, MGRN)                                      # the head
    p.rect((17, 12, 20, 15), DGREY); p.rect((18, 15, 19, 17), INK)         # the chuck and the bit
    for (x, y) in ((42, 3), (43, 12), (36, 17)):                           # the feed handles
        p.line([(34, 8), (x, y)], INK); p.circle(x, y, 1, INK)
    p.circle(34, 8, 2, INK)


def anvil(p):
    p.rect((14, 27, 34, 35), WOOD)          # the stump
    p.poly([(3, 10), (12, 10), (12, 8), (40, 8), (40, 15), (32, 17), (30, 21), (34, 27), (14, 27), (18, 21), (16, 17), (10, 14)], DGREY)  # the anvil
    p.rect((12, 8, 40, 9), GREY)
    p.rect((20, 5, 32, 7), ORG); p.rect((22, 6, 30, 7), YEL)               # red-hot iron on it
    for (x, y) in ((24, 1), (30, 2), (35, 4), (18, 2), (14, 4)): p.dot(x, y, YEL); p.dot(x + 1, y + 1, ORG)  # sparks


def welding_mask(p):
    for (x, y) in ((40, 4), (43, 9), (38, 30), (44, 26), (5, 28), (3, 6)): p.circle(x, y, 1, YEL)  # sparks
    p.ell((8, 6, 39, 18), INK)                                             # the headband
    p.rrect((10, 4, 37, 34), 8, DGREY)                                     # the mask
    p.rect((15, 12, 32, 19), INK); p.rect((16, 13, 31, 18), DGRN)          # the dark glass
    for y in (24, 27, 30): p.line([(19, y), (28, y)], INK)                 # the vents
    p.rect((10, 11, 11, 15), INK); p.rect((36, 11, 37, 15), INK)           # the pivots


def pressure_gauge(p):
    p.rect((21, 28, 26, 35), DGREY); p.rect((19, 29, 28, 31), INK)        # the pipe and its nut
    p.circle(23, 15, 14, DGREY); p.circle(23, 15, 12, WHT)                 # the gauge
    p.arc((13, 5, 33, 25), 150, 300, GRN, 2); p.arc((13, 5, 33, 25), 300, 30, RED, 2)  # zones
    for a in range(150, 391, 30):
        r = math.radians(a); p.dot(23 + 8 * math.cos(r), 15 + 8 * math.sin(r), INK)
    p.line([(23, 15), (30, 9)], INK, 2); p.circle(23, 15, 2, INK)          # the needle


def control_panel(p):
    p.poly([(2, 14), (45, 14), (45, 35), (2, 35)], LGREY)                  # the desk
    p.poly([(4, 3), (43, 3), (46, 14), (1, 14)], GREY)                     # the sloping panel
    p.rect((6, 5, 20, 12), INK); p.line([(8, 10), (11, 7), (14, 9), (18, 6)], GRN)  # a screen with a trace
    for (x, c) in ((24, RED), (30, GRN), (36, GRN)): p.circle(x, 8, 2, c)   # lamps
    for (x, c) in ((8, RED), (16, GRN), (24, GRN)): p.rect((x, 19, x + 4, 22), c)  # buttons
    p.circle(39, 21, 3, RED); p.circle(39, 21, 1, INK)                    # the big stop button
    for x in (10, 18, 26): p.line([(x, 32), (x + 2, 26)], INK); p.circle(x + 2, 26, 1, INK)  # levers


def time_clock(p):
    p.rect((4, 3, 24, 34), DGREY)                                          # the clock box
    p.circle(14, 12, 7, WHT); p.line([(14, 12), (14, 7)], INK); p.line([(14, 12), (18, 13)], INK)  # its clock
    p.rect((8, 23, 20, 25), INK)                                           # the card slot
    p.rect((11, 18, 17, 24), LYEL)                                         # a card going in
    p.rect((28, 4, 44, 34), WOOD)                                          # the card rack
    for y in range(6, 32, 5):
        p.rect((30, y + 3, 42, y + 4), INK); p.rect((32, y, 40, y + 3), LYEL)  # cards in their pockets


def overhead_crane(p):
    p.rect((2, 4, 5, 35), YEL); p.rect((42, 4, 45, 35), YEL)               # the legs
    p.rect((2, 3, 45, 8), YEL)                                             # the girder
    for x in range(6, 42, 4): p.line([(x, 4), (x + 2, 7)], DGREY)
    p.rect((18, 8, 28, 11), DGREY)                                         # the trolley
    p.line([(23, 11), (23, 20)], INK)                                      # the cable
    p.arc((20, 19, 26, 25), 0, 180, INK, 2)                                # the hook
    p.line([(23, 21), (15, 26)], INK); p.line([(23, 21), (31, 26)], INK)   # the slings
    p.rect((12, 26, 34, 31), BLUE); p.rect((12, 26, 34, 27), LBLUE)        # a steel beam lifted
    p.rect((0, 34, 47, 35), DGREY)


def crucible(p):
    p.rect((0, 32, 47, 35), DGREY)                                         # the floor
    p.rect((28, 22, 44, 32), GREY); p.rect((30, 22, 42, 26), ORG)          # the mould filling up
    p.poly([(4, 6), (22, 2), (26, 16), (10, 22)], GREY)                    # the tipped crucible
    p.poly([(8, 8), (21, 5), (23, 13), (11, 17)], DGREY)
    p.poly([(21, 5), (26, 4), (31, 10), (34, 22), (31, 22), (28, 12), (23, 13)], ORG)  # the pour
    p.poly([(26, 6), (29, 10), (32, 21), (30, 21), (27, 11)], YEL)
    p.line([(14, 21), (14, 32)], INK, 2)                                   # its stand


def steel_coil(p):
    p.poly([(8, 34), (40, 34), (34, 27), (14, 27)], DGREY)                 # the cradle
    p.circle(24, 16, 14, GREY)                                             # the coil of sheet steel
    for r in (11, 8): p.ring((24 - r, 16 - r, 24 + r, 16 + r), LGREY)      # its turns
    p.circle(24, 16, 5, BG)                                                # the hole
    p.rect((23, 2, 24, 10), BLUE); p.rect((23, 22, 24, 30), BLUE)          # a strap


def storage_tank(p):
    p.rect((0, 33, 47, 35), DGREY)                                         # the ground
    p.rect((8, 8, 34, 33), WHT); p.ell((8, 3, 34, 13), LGREY)              # the tank and its roof
    p.rect((8, 16, 34, 19), YEL)                                           # its band
    for k in range(6): p.line([(34 - k * 4, 33 - k * 4), (30 - k * 4, 33 - k * 4)], DGREY)  # the stair winding up
    p.line([(34, 33), (12, 11)], DGREY)
    p.rect((34, 26, 46, 28), DGREY); p.rect((42, 20, 44, 33), DGREY)       # a pipe out
    p.circle(43, 22, 2, RED)                                               # its valve


def cooling_tower(p):
    p.rect((0, 32, 47, 35), GRN)                                           # the ground
    p.ell((8, 0, 24, 9), WHT); p.ell((18, 0, 34, 10), WHT); p.ell((26, 2, 40, 9), WHT)  # the steam
    p.poly([(12, 8), (34, 8), (31, 18), (37, 33), (9, 33), (15, 18)], LGREY)  # the tower's waist
    p.rect((12, 8, 34, 9), GREY)
    for x in range(12, 36, 4): p.line([(x, 30), (x, 33)], GREY)           # its legs at the foot
    p.poly([(38, 33), (38, 20), (42, 20), (42, 33)], RED); p.rect((38, 22, 42, 23), WHT)  # a little stack beside


def shipping_container(p):
    p.rect((4, 6, 43, 18), BLUE)                                           # the top container
    p.rect((4, 20, 43, 32), ORG)                                           # the one under it
    for x in range(7, 42, 3): p.line([(x, 7), (x, 17)], NAVY); p.line([(x, 21), (x, 31)], DRED)  # corrugation
    p.frame((4, 6, 43, 18), NAVY); p.frame((4, 20, 43, 32), DRED)
    for x in (36, 39): p.line([(x, 7), (x, 17)], WHT); p.line([(x, 21), (x, 31)], WHT)  # door bars


def loading_dock(p):
    p.rect((0, 4, 47, 26), LGREY)                                          # the wall
    p.rect((0, 2, 47, 4), DGREY)
    p.rect((4, 8, 20, 26), YEL)                                            # a shut roller door
    for y in range(10, 26, 3): p.line([(4, y), (20, y)], DGREY)
    p.rect((26, 8, 44, 26), INK)                                           # an open one
    p.rect((28, 14, 34, 26), CARD); p.rect((35, 18, 41, 26), CARD)         # boxes inside
    for x in (2, 22, 45): p.rect((x, 20, x + 1, 26), INK)                  # bumpers
    p.rect((0, 27, 47, 35), DGREY)                                         # the dock edge
    for x in range(0, 48, 6): p.poly([(x, 27), (x + 3, 27), (x, 30)], YEL)


def sewing_machine(p):
    p.rect((0, 26, 47, 29), WOOD); p.rect((4, 29, 6, 35), DGREY); p.rect((41, 29, 43, 35), DGREY)  # the table
    p.rect((8, 21, 40, 26), TEAL)                                          # the bed
    p.rect((32, 6, 40, 21), TEAL)                                          # the pillar
    p.rect((10, 6, 40, 11), TEAL)                                          # the arm
    p.rect((10, 11, 14, 17), TEAL); p.rect((12, 17, 12, 21), DGREY)          # the head and the needle
    p.circle(43, 12, 4, DGREY); p.circle(43, 12, 1, BG)                 # the hand wheel
    p.rect((25, 1, 28, 6), RED); p.rect((24, 1, 29, 1), WOOD); p.rect((24, 5, 29, 5), WOOD)  # a thread spool on top
    p.line([(25, 3), (12, 12)], RED)
    p.rect((6, 22, 12, 24), WHT)                                           # cloth under it


def ear_defenders(p):
    p.arc((8, 2, 40, 34), 180, 360, DGREY, 4)                              # the headband
    for x in (4, 32):
        p.rrect((x, 14, x + 12, 34), 5, RED)                               # the cups
        p.rrect((x + 3, 18, x + 9, 30), 3, YEL)
    p.rect((9, 10, 11, 14), INK); p.rect((37, 10, 39, 14), INK)            # the sliders


def pipe_valve(p):
    p.rect((0, 22, 47, 29), GREY)                                          # the pipe
    for x in (12, 32): p.rect((x, 19, x + 3, 32), DGREY)                   # its flanges
    p.rrect((16, 18, 31, 32), 3, DGREY)                                    # the valve body
    p.rect((22, 9, 25, 18), GREY)                                          # the stem
    p.circle(23, 8, 7, RED); p.circle(23, 8, 5, BG)                        # the hand wheel
    p.line([(17, 8), (29, 8)], RED); p.line([(23, 2), (23, 14)], RED)
    p.circle(23, 8, 1, INK)
    for x in (4, 40): p.line([(x, 24), (x + 4, 24)], LGREY)                # a shine on the pipe


DRAW = {s: globals()[s.replace('-', '_')] for s in ORDER}


if __name__ == '__main__':
    out = sys.argv[1]
    os.makedirs(out, exist_ok=True)
    for slug in ORDER:
        p = Pic(); DRAW[slug](p); im = p.im
        cols = sorted({c[:3] for c in im.get_flattened_data()})
        near = min(((math.dist(a, b), a, b) for a, b in itertools.combinations(cols, 2)), default=(999, None, None))
        if near[0] < MIN_DISTANCE: sys.exit(f'{slug}: colours {near[1]} and {near[2]} are only {near[0]:.0f} apart')
        im.convert('RGB').save(os.path.join(out, f'fac-{slug}.png'))
        print(f'fac-{slug}: {NAMES[slug]}, {len(cols)} colours, nearest pair {near[0]:.0f}')

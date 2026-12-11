"""Draws the Garden Tools theme's levels (LevelSources/garden), one pixel per cube.

Twenty-four garden tools, each on a 48 x 36 board under a pale sky with grass below: garden spade, rake, hoe,
trowel, hand fork, pitchfork, pruning shears, hedge shears, loppers, watering can, wheelbarrow, garden hose,
sprinkler, lawn mower, leaf blower, hedge trimmer, chainsaw, seed packet, compost bin, pressure sprayer, scythe,
dibber, garden kneeler and bulb planter. None of them is a level of another theme (the emojis' shovel, gloves, axe,
ladder, bucket, pick, broom and potted plant). Drawn from simple shapes only (no outside artwork); the levels are
played by measured difficulty, not in the order above.

Colours too close together merge into one when a picture is made into a level, so the script stops if any two colours
of a picture are nearer than MIN_DISTANCE (RGB).

    python3 Tools/level-art/draw_garden.py LevelSources/garden

The pictures are drawn 48 x 36; those whose top row and bottom row are each one colour were then made 48 x 48
by Tools/level-art/pad_to_48x48.py (six rows more above and below): run it again after drawing them.

Needs Pillow.
"""
import itertools, math, os, sys
from PIL import Image, ImageDraw

W, H = 48, 36
MIN_DISTANCE = 40
BG, GRASS = '#cde9f7', '#6dbb45'
RED, BLU, YEL, GRN, ORG, PUR = '#e63946', '#2f6fe0', '#ffd23f', '#2e7d4f', '#ff8c2b', '#8e5bd0'
WHT, INK, GREY, SILV, DGREY = '#ffffff', '#24262e', '#7d8590', '#b4bcc6', '#4a5058'
WOOD, DWOOD, CREAM, PINK = '#e3a868', '#6e4523', '#f6e2b0', '#ff8fb8'
ORDER = ['garden-spade', 'rake', 'hoe', 'trowel', 'hand-fork', 'pitchfork', 'pruning-shears', 'hedge-shears',
         'loppers', 'watering-can', 'wheelbarrow', 'garden-hose', 'sprinkler', 'lawn-mower', 'leaf-blower',
         'hedge-trimmer', 'chainsaw', 'seed-packet', 'compost-bin', 'pressure-sprayer', 'scythe', 'dibber',
         'garden-kneeler', 'bulb-planter']
NAMES = {s: ' '.join(w.capitalize() for w in s.split('-')) for s in ORDER}


def rgb(h): return tuple(int(h[i:i + 2], 16) for i in (1, 3, 5)) + (255,)


class Pic:
    def __init__(self, top=30):
        self.im = Image.new('RGBA', (W, H), rgb(BG))
        self.d = ImageDraw.Draw(self.im)
        self.rect((0, top, W - 1, H - 1), GRASS)
    def ell(self, box, c): self.d.ellipse(box, fill=rgb(c))
    def rect(self, box, c): self.d.rectangle(box, fill=rgb(c))
    def rrect(self, box, c, r=2): self.d.rounded_rectangle(box, r, fill=rgb(c))
    def poly(self, pts, c): self.d.polygon(pts, fill=rgb(c))
    def line(self, pts, c, w=1): self.d.line(pts, fill=rgb(c), width=w)
    def arc(self, box, a, b, c, w=1): self.d.arc(box, a, b, fill=rgb(c), width=w)
    def chord(self, box, a, b, c): self.d.chord(box, a, b, fill=rgb(c))
    def ring(self, box, c, w=1): self.d.ellipse(box, outline=rgb(c), width=w)
    def dot(self, x, y, c): self.d.point((x, y), fill=rgb(c))
    def circle(self, x, y, r, c): self.ell((x - r, y - r, x + r, y + r), c)


def garden_spade(p):
    p.chord((6, 24, 42, 40), 180, 360, DWOOD)                              # a mound of dug earth
    p.rect((22, 4, 26, 19), WOOD)                                          # the shaft
    p.rect((18, 0, 30, 2), DWOOD); p.rect((18, 0, 19, 5), DWOOD); p.rect((29, 0, 30, 5), DWOOD)  # the D-grip
    p.rect((21, 17, 27, 21), GREY)                                         # the collar
    p.poly([(16, 21), (32, 21), (32, 30), (24, 34), (16, 30)], SILV)       # the blade, pushed into the ground


def rake(p):
    p.ell((28, 2, 40, 7), WHT); p.ell((34, 0, 46, 6), WHT)                 # a cloud
    for (x, y, c) in ((5, 28, ORG), (10, 30, RED), (14, 28, YEL), (8, 25, DWOOD), (13, 32, ORG), (4, 32, RED),
                      (18, 31, DWOOD), (2, 27, YEL)):
        p.ell((x - 3, y - 2, x + 3, y + 2), c)                             # a pile of fallen leaves
    p.line([(4, 1), (32, 24)], WOOD, 2)                                    # the long handle
    p.rect((22, 23, 46, 25), GREY)                                         # the head
    for x in range(23, 47, 3): p.rect((x, 25, x, 30), GREY)                # its tines


def hoe(p):
    for x in (4, 16): p.ell((x, 29, x + 10, 33), DWOOD)                    # rows of hoed soil
    for x in (9, 21): p.rect((x, 25, x, 29), GRN); p.dot(x - 1, 26, GRN); p.dot(x + 1, 27, GRN)  # seedlings
    for x in (6, 12, 18, 24): p.rect((x, 32, x + 1, 33), ORG)              # carrots under the soil
    p.line([(36, 34), (39, 32), (42, 34), (45, 32)], PINK, 2)              # a worm
    p.ell((2, 2, 10, 10), YEL)                                             # the sun
    p.line([(12, 1), (34, 24)], WOOD, 2)                                   # the handle
    p.line([(34, 24), (36, 28)], DGREY, 2)                                 # the neck
    p.rect((30, 28, 44, 31), SILV)                                         # the blade


def trowel(p):
    p.chord((6, 26, 42, 42), 180, 360, DWOOD)                              # loose soil
    p.rrect((20, 1, 28, 12), GRN, 3)                                       # the handle
    p.rect((22, 12, 26, 14), SILV)                                         # the ferrule
    p.poly([(15, 15), (33, 15), (31, 24), (24, 32), (17, 24)], SILV)       # the scoop
    p.line([(24, 16), (24, 28)], GREY)                                     # its spine


def hand_fork(p):
    p.chord((6, 26, 42, 42), 180, 360, DWOOD)                              # loose soil
    p.rrect((20, 0, 28, 10), ORG, 3)                                       # the handle
    p.rect((22, 10, 26, 13), SILV)                                         # the ferrule
    p.rect((16, 13, 32, 15), SILV)                                         # the bridge
    for x in (16, 23, 30): p.rect((x, 15, x + 2, 29), SILV)                # three tines
    p.line([(34, 31), (37, 29), (40, 31), (43, 29)], PINK, 2)              # a worm


def pitchfork(p):
    p.rect((30, 0, 47, 16), RED)                                           # the barn behind
    p.rect((30, 0, 31, 16), WHT); p.rect((36, 6, 44, 16), DWOOD)  # its trim and door
    p.line([(36, 6), (44, 16)], WHT); p.line([(44, 6), (36, 16)], WHT)
    p.chord((26, 14, 48, 44), 180, 360, YEL)                               # a heap of hay
    for x in (30, 35, 40, 45): p.line([(x, 22), (x - 3, 30)], WOOD)
    p.rect((14, 0, 16, 17), WOOD)                                          # the long handle
    p.rect((13, 16, 17, 19), DGREY)                                        # the socket
    p.rect((6, 19, 24, 21), SILV)                                          # the crossbar
    for x in (6, 12, 18, 24): p.rect((x, 21, x, 31), SILV)                 # four tines


def pruning_shears(p):
    p.poly([(23, 19), (19, 5), (22, 1), (27, 16)], SILV)                   # the cutting blade
    p.poly([(25, 19), (29, 4), (33, 6), (28, 19)], GREY)                   # the anvil
    p.line([(24, 19), (12, 34)], RED, 5)                                   # the handles
    p.line([(26, 19), (38, 34)], RED, 5)
    p.line([(18, 27), (32, 27)], YEL)                                      # the spring
    p.circle(25, 18, 2, INK)                                               # the pivot


def hedge_shears(p):
    p.rect((0, 22, 10, 29), GRN); p.ell((0, 17, 12, 27), GRN)              # a trimmed hedge
    p.poly([(22, 18), (2, 4), (5, 1), (26, 15)], SILV)                     # the two long blades
    p.poly([(26, 18), (46, 4), (43, 1), (22, 15)], SILV)
    p.line([(24, 18), (14, 33)], WOOD, 3); p.line([(24, 18), (34, 33)], WOOD, 3)  # the wooden handles
    p.line([(17, 29), (14, 33)], RED, 3); p.line([(31, 29), (34, 33)], RED, 3)  # their grips
    p.circle(24, 17, 2, INK)                                               # the pivot


def loppers(p):
    p.line([(4, 7), (46, 3)], DWOOD, 3)                                    # a branch being cut
    for (x, y) in ((36, 1), (42, 6), (46, 0)): p.ell((x - 2, y - 1, x + 2, y + 2), GRN)
    p.poly([(24, 15), (15, 6), (18, 1), (27, 9)], SILV)                    # the hooked blade
    p.poly([(24, 15), (33, 6), (30, 1), (21, 9)], GREY)                    # the anvil jaw
    p.circle(24, 14, 2, INK)                                               # the pivot
    p.line([(23, 15), (4, 33)], DGREY, 3); p.line([(25, 15), (44, 33)], DGREY, 3)  # the long arms
    p.line([(8, 29), (3, 34)], ORG, 3); p.line([(40, 29), (45, 34)], ORG, 3)  # the grips


def watering_can(p):
    p.rrect((10, 12, 30, 29), GRN, 3)                                      # the can
    p.rect((10, 18, 30, 20), YEL)                                          # a band
    p.arc((12, 4, 28, 20), 180, 360, GRN, 2)                               # the handle
    p.line([(30, 24), (42, 10)], GRN, 3)                                   # the spout
    p.poly([(40, 6), (46, 12), (44, 14), (38, 8)], GRN)                    # the rose
    for (x, y) in ((44, 17), (46, 21), (41, 19), (43, 24), (46, 27)): p.rect((x, y, x, y + 1), BLU)  # water


def wheelbarrow(p):
    p.line([(2, 12), (14, 16)], WOOD, 2)                                   # the handles
    p.poly([(8, 12), (40, 12), (34, 24), (14, 24)], RED)                   # the tray
    p.chord((12, 6, 36, 18), 180, 360, DWOOD)                              # a load of soil
    p.line([(16, 24), (14, 31)], DGREY, 2)                                 # the leg
    p.line([(30, 24), (37, 26)], DGREY, 2)                                 # the wheel strut
    p.circle(38, 26, 5, INK); p.circle(38, 26, 2, SILV)                    # the wheel


def garden_hose(p):
    p.line([(10, 18), (6, 31)], YEL, 2); p.line([(26, 18), (30, 31)], YEL, 2)  # the reel's stand
    p.circle(18, 16, 12, DGREY)                                            # the reel
    for r in (11, 8, 5): p.ring((18 - r, 16 - r, 18 + r, 16 + r), GRN, 2)  # the coiled hose
    p.circle(18, 16, 2, YEL)                                               # the crank
    p.line([(18, 28), (30, 29), (36, 24)], GRN, 2)                         # the hose running out
    p.rect((35, 21, 39, 24), ORG)                                          # the nozzle
    for (x, y) in ((41, 19), (43, 17), (45, 15), (42, 15), (44, 12), (46, 18)): p.dot(x, y, BLU)  # the spray


def sprinkler(p):
    for k in range(6):                                                     # the fan of water
        a = math.pi * (1.15 + 0.14 * k)
        for r in range(10, 24, 3): p.dot(round(24 + r * math.cos(a)), round(26 + r * math.sin(a)), BLU)
    for k in range(6):
        a = math.pi * (1.15 + 0.14 * k)
        p.dot(round(24 + 25 * math.cos(a)), round(26 + 25 * math.sin(a)), WHT)
    for (x, c) in ((3, PINK), (7, PUR), (41, ORG), (45, PINK)):            # flowers being watered
        p.rect((x, 26, x, 31), GRN); p.circle(x, 25, 1, c)
    p.rect((10, 26, 38, 30), YEL)                                          # the base
    p.rect((14, 22, 34, 23), SILV)                                         # the spray tube
    for x in (14, 33): p.rect((x, 23, x + 1, 26), SILV)


def lawn_mower(p):
    for x in range(0, 48, 8): p.rect((x, 30, x + 3, 35), GRN)              # mown stripes
    p.line([(30, 18), (44, 2)], DGREY, 2)                                  # the handle
    p.rect((41, 1, 46, 3), INK)                                            # its grip
    p.chord((4, 14, 34, 40), 180, 360, RED)                                # the deck
    p.rect((12, 12, 24, 17), DGREY)                                        # the engine
    p.rect((16, 10, 20, 12), INK)
    for x in (9, 29): p.circle(x, 28, 4, INK); p.circle(x, 28, 1, SILV)    # the wheels


def leaf_blower(p):
    p.rrect((4, 10, 22, 24), ORG, 4)                                       # the motor
    p.arc((6, 2, 20, 18), 180, 360, INK, 2)                                # the handle
    p.rect((8, 20, 18, 22), DGREY)
    p.line([(20, 18), (38, 24)], DGREY, 4)                                 # the tube
    for (x, y) in ((44, 20), (37, 16), (45, 27)): p.line([(x - 4, y), (x, y)], WHT)  # the rush of air
    for (x, y, c) in ((42, 23, RED), (46, 17, YEL), (40, 28, YEL), (46, 31, RED), (36, 30, ORG)):
        p.ell((x - 2, y - 1, x + 1, y + 1), c)                             # leaves flying


def hedge_trimmer(p):
    p.rect((0, 20, 47, 29), GRN)                                           # a hedge
    for x in range(2, 48, 6): p.ell((x - 3, 17, x + 3, 23), GRN)
    for (x, y, c) in ((6, 24, PINK), (18, 26, WHT), (30, 23, PINK), (40, 26, WHT), (12, 28, PINK), (36, 28, WHT)):
        p.circle(x, y, 1, c)                                               # its flowers
    p.rect((20, 10, 46, 12), SILV)                                         # the long blade
    for x in range(21, 46, 3): p.rect((x, 9, x, 13), DGREY)                # its teeth
    p.rrect((4, 6, 22, 16), BLU, 3)                                        # the body
    p.rect((8, 14, 11, 16), RED)                                           # the trigger
    p.arc((10, 0, 22, 12), 180, 360, INK, 2)                               # the front handle
    p.rect((0, 10, 4, 12), INK)                                            # the cord


def chainsaw(p):
    p.ell((24, 22, 46, 34), DWOOD); p.ell((32, 23, 44, 33), WOOD)          # a log, its cut end
    p.ring((35, 25, 41, 31), DWOOD)
    p.rrect((2, 10, 20, 24), ORG, 3)                                       # the body
    p.arc((4, 2, 18, 16), 180, 360, INK, 2)                                # the top handle
    p.rrect((18, 14, 40, 20), SILV, 3)                                     # the bar
    for x in range(20, 40, 3): p.dot(x, 14, INK); p.dot(x + 1, 20, INK)    # the chain
    for (x, y) in ((22, 26), (18, 29), (24, 31)): p.dot(x, y, WOOD)        # sawdust


def seed_packet(p):
    p.rect((12, 2, 36, 30), WHT)                                           # the packet
    for x in range(12, 37, 4): p.poly([(x, 2), (x + 2, 0), (x + 4, 2)], WHT)  # its torn top
    p.rect((16, 25, 32, 25), INK); p.rect((19, 27, 29, 27), INK)           # the writing
    p.rect((23, 12, 25, 23), GRN); p.ell((25, 16, 30, 19), GRN)            # a pictured flower
    for (x, y) in ((24, 6), (20, 9), (28, 9), (21, 13), (27, 13)): p.circle(x, y, 2, RED)
    p.circle(24, 10, 2, YEL)
    for (x, y) in ((40, 31), (43, 33), (6, 32), (39, 34), (8, 34)): p.dot(x, y, DWOOD)  # spilt seeds


def compost_bin(p):
    p.poly([(10, 6), (38, 6), (40, 29), (8, 29)], GRN)                    # the bin
    p.chord((8, 0, 40, 12), 180, 360, DGREY); p.rect((8, 6, 40, 7), DGREY)  # the lid
    for y in (11, 16, 21): p.rect((10, y, 38, y), DGREY)                   # its ribs
    p.rect((16, 23, 32, 29), DWOOD)                                        # the open hatch, full of compost
    p.rect((19, 25, 22, 26), ORG); p.rect((27, 24, 29, 25), YEL)           # peel in it
    p.rect((23, 27, 25, 28), RED); p.line([(28, 28), (31, 27)], PINK)      # an apple core and a worm
    p.rect((42, 26, 46, 29), ORG); p.rect((43, 23, 45, 25), GRN)          # a carrot top waiting


def pressure_sprayer(p):
    p.rrect((8, 8, 26, 29), YEL, 5)                                        # the tank
    p.rect((14, 2, 20, 8), INK); p.rect((10, 1, 24, 2), INK)               # the pump handle
    p.line([(8, 12), (4, 22)], RED, 2)                                     # the strap
    p.line([(26, 24), (32, 20)], INK, 2)                                   # the hose
    p.line([(32, 20), (42, 10)], SILV, 2)                                  # the wand
    for (x, y) in ((44, 7), (46, 5), (45, 10), (47, 8), (43, 4)): p.dot(x, y, BLU)  # the mist


def scythe(p):
    for x in range(30, 48, 3): p.poly([(x, 30), (x + 1, 16 + (x % 5)), (x + 2, 30)], GRN)  # tall uncut grass
    p.line([(6, 34), (20, 2)], DWOOD, 2)                                   # the snath
    for y in (12, 24): p.line([(13 - (y - 12) // 4, y), (18 - (y - 12) // 4, y + 1)], WOOD, 2)  # its grips
    top = [(x, 2 + 8 * ((x - 19) / 27) ** 2) for x in range(19, 47)]       # the curved blade, wide at the heel
    bottom = [(x, y + 4 - 3 * (x - 19) / 27) for (x, y) in reversed(top)]
    p.poly(top + bottom, SILV)


def dibber(p):
    p.rect((0, 29, 47, 32), DWOOD)                                         # a seed bed
    for x in (6, 34, 42): p.ell((x - 2, 30, x + 2, 32), INK)               # holes made already
    for x in (6, 42): p.rect((x, 25, x, 29), GRN); p.dot(x - 1, 26, GRN); p.dot(x + 1, 25, GRN)  # seedlings in two
    p.rect((14, 2, 30, 6), WOOD)                                           # the T-handle
    p.poly([(19, 6), (25, 6), (22, 31)], WOOD)                             # the pointed shaft
    for y in (14, 18, 22): p.rect((20 + (y - 14) // 8, y, 24 - (y - 14) // 8, y), DWOOD)  # depth marks


def garden_kneeler(p):
    p.line([(10, 18), (10, 31)], DGREY, 2); p.line([(38, 18), (38, 31)], DGREY, 2)  # the legs
    for x in (6, 34):                                                      # the handles
        p.rect((x, 6, x + 8, 7), DGREY); p.rect((x, 6, x + 1, 18), DGREY); p.rect((x + 7, 6, x + 8, 18), DGREY)
    p.rrect((4, 18, 44, 24), BLU, 3)                                       # the padded seat
    p.rect((16, 25, 32, 30), ORG)                                          # a tool pouch
    p.rect((20, 21, 21, 26), SILV); p.rect((26, 22, 27, 26), SILV)         # tools in it


def bulb_planter(p):
    p.rect((0, 29, 47, 32), DWOOD)                                         # a bed of soil
    p.rect((14, 2, 34, 5), RED)                                            # the T-handle
    p.rect((22, 5, 26, 11), RED)
    p.poly([(16, 11), (32, 11), (30, 27), (18, 27)], SILV)                 # the coring tube
    for y in (15, 19, 23): p.rect((18, y, 22, y), INK)                     # its depth marks
    for x in (6, 40):                                                      # two bulbs waiting
        p.ell((x - 4, 23, x + 4, 31), CREAM); p.poly([(x - 1, 23), (x, 18), (x + 1, 23)], GRN)


DRAW = {s: globals()[s.replace('-', '_')] for s in ORDER}


if __name__ == '__main__':
    out = sys.argv[1]
    os.makedirs(out, exist_ok=True)
    for slug in ORDER:
        p = Pic(); DRAW[slug](p); im = p.im
        cols = sorted({c[:3] for c in im.get_flattened_data()})
        near = min(((math.dist(a, b), a, b) for a, b in itertools.combinations(cols, 2)), default=(999, None, None))
        if near[0] < MIN_DISTANCE: sys.exit(f'{slug}: colours {near[1]} and {near[2]} are only {near[0]:.0f} apart')
        im.convert('RGB').save(os.path.join(out, f'gdn-{slug}.png'))
        print(f'gdn-{slug}: {NAMES[slug]}, {len(cols)} colours, nearest pair {near[0]:.0f}')

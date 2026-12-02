"""Draws the Dinosaurs theme's levels (LevelSources/dinosaurs), one pixel per cube.

Twelve things from the age of the dinosaurs, each on a 48 x 36 board of a pale prehistoric sky over sandy ground:
dinosaur egg, dinosaur skull, ammonite, stegosaurus, brachiosaurus, triceratops, pteranodon, T. rex, ankylosaurus, hatchling,
volcano and prehistoric valley, from the plainest to the busiest. Drawn from simple shapes only (no outside artwork).

Colours too close together merge into one when a picture is made into a level, so the script stops if any two colours
of a picture are nearer than MIN_DISTANCE (RGB).

    python3 Tools/level-art/draw_dinosaurs.py LevelSources/dinosaurs

Needs Pillow.
"""
import itertools, math, os, sys
from PIL import Image, ImageDraw

W, H = 48, 36
MIN_DISTANCE = 40
SKY, SAND = '#cdeef2', '#d9b26f'
GRN, DGRN, ORG, PUR, TEAL, BRN = '#5fae4a', '#2f6b3a', '#f08a3c', '#8a5cc7', '#2fa7a0', '#7a4e2d'
CRM, INK, WHT, RED, YEL, GRY = '#f6ead0', '#1d2333', '#ffffff', '#e63946', '#ffd23f', '#8d8d95'
ORDER = ['egg', 'skull', 'ammonite', 'stegosaurus', 'brachiosaurus', 'triceratops', 'pteranodon', 't-rex',
         'ankylosaurus', 'hatchling', 'volcano', 'prehistoric-valley']
NAMES = {'egg': 'Dinosaur Egg', 'skull': 'Dinosaur Skull', 'ammonite': 'Ammonite', 'stegosaurus': 'Stegosaurus',
         'brachiosaurus': 'Brachiosaurus', 'triceratops': 'Triceratops', 'pteranodon': 'Pteranodon', 't-rex': 'T. Rex',
         'ankylosaurus': 'Ankylosaurus', 'hatchling': 'Hatchling', 'volcano': 'Volcano',
         'prehistoric-valley': 'Prehistoric Valley'}


def rgb(h): return tuple(int(h[i:i + 2], 16) for i in (1, 3, 5)) + (255,)


class Pic:
    def __init__(self, ground=31, sky=SKY):
        self.im = Image.new('RGBA', (W, H), rgb(sky))
        self.d = ImageDraw.Draw(self.im)
        self.rect((0, ground, W - 1, H - 1), SAND)
    def ell(self, box, c): self.d.ellipse(box, fill=rgb(c))
    def rect(self, box, c): self.d.rectangle(box, fill=rgb(c))
    def poly(self, pts, c): self.d.polygon(pts, fill=rgb(c))
    def line(self, pts, c, w=1): self.d.line(pts, fill=rgb(c), width=w)
    def dot(self, x, y, c): self.d.point((x, y), fill=rgb(c))


def egg(p):
    p.ell((8, 22, 40, 34), BRN)                                          # the nest
    for x in range(10, 40, 4): p.line([(x, 25), (x + 3, 31)], '#b07a3e')  # its twigs
    p.ell((15, 3, 33, 28), CRM)                                          # the egg
    for (x, y, r) in ((20, 9, 2), (27, 13, 3), (21, 19, 2), (28, 22, 1)): p.ell((x - r, y - r, x + r, y + r), GRN)  # spots


def skull(p):
    BONE, HOLE = CRM, '#5a3a21'
    p.ell((6, 9, 26, 29), BONE)                                          # the back of the skull
    p.poly([(18, 10), (40, 13), (44, 17), (44, 21), (18, 21)], BONE)     # the long snout
    p.poly([(12, 25), (43, 25), (42, 28), (16, 30)], BONE)               # the lower jaw, a little open
    p.rect((22, 22, 44, 24), SKY)                                        # the gap between the jaws
    for x in range(23, 43, 4): p.rect((x, 22, x + 1, 23), WHT)          # upper teeth
    for x in range(25, 41, 4): p.rect((x, 23, x + 1, 24), WHT)          # lower teeth
    p.ell((11, 12, 19, 20), HOLE)                                        # the eye socket
    p.ell((22, 13, 27, 18), HOLE)                                        # the hole behind the snout
    p.ell((39, 15, 41, 17), HOLE)                                        # nostril
    p.rect((30, 30, 40, 31), BONE); p.ell((28, 29, 31, 32), BONE); p.ell((39, 29, 42, 32), BONE)  # a bone beside it
    p.ell((2, 30, 7, 33), GRY)                                           # a pebble


def ammonite(p):
    p.ell((8, 2, 40, 32), '#c98f4a')                                     # the shell
    cx, cy = 24, 17
    pts = [(cx + (1.2 + t * 0.55) * math.cos(t), cy + (1.2 + t * 0.55) * math.sin(t)) for t in [i / 6 for i in range(0, 160)]]
    p.line(pts, BRN, 2)                                                  # the spiral
    for k in range(10):                                                  # ridges
        a = k * math.pi / 5
        p.line([(cx + 10 * math.cos(a), cy + 10 * math.sin(a)), (cx + 15 * math.cos(a), cy + 14 * math.sin(a))], CRM)
    p.ell((2, 29, 12, 34), GRY); p.ell((36, 30, 46, 35), GRY)


def stegosaurus(p):
    for (x, h) in ((14, 7), (19, 9), (24, 10), (29, 9), (34, 6)):        # the back plates
        p.poly([(x - 3, 17), (x, 17 - h), (x + 3, 17)], ORG)
    p.ell((8, 14, 38, 28), GRN)                                          # body
    p.poly([(36, 18), (46, 24), (36, 25)], GRN)                          # tail
    for (x, y) in ((43, 20), (46, 21)): p.line([(x, y), (x + 1, y - 3)], CRM)  # tail spikes
    p.ell((1, 19, 10, 25), GRN)                                          # head
    p.dot(4, 21, INK)
    for x in (12, 18, 26, 32): p.rect((x, 26, x + 3, 31), DGRN)          # legs


def brachiosaurus(p):
    p.ell((14, 16, 40, 29), TEAL)                                        # body
    p.line([(18, 20), (12, 3)], TEAL, 5)                                 # the long neck
    p.ell((8, 0, 18, 6), TEAL)                                           # head
    p.dot(14, 2, INK)
    p.poly([(38, 20), (47, 26), (38, 26)], TEAL)                         # tail
    for x in (16, 22, 30, 35): p.rect((x, 26, x + 3, 31), '#1f6f6a')     # legs
    p.ell((22, 19, 34, 25), '#7fd3c6')                                   # pale belly
    p.ell((36, 2, 46, 8), WHT)                                           # a cloud


def triceratops(p):
    p.ell((14, 14, 42, 28), ORG)                                         # body
    p.poly([(40, 18), (47, 24), (40, 24)], ORG)                          # tail
    p.ell((2, 8, 16, 22), '#c45c1c')                                     # the frill
    p.ell((4, 14, 16, 24), ORG)                                          # head
    p.line([(8, 15), (1, 10)], CRM, 2); p.line([(12, 14), (8, 7)], CRM, 2)  # brow horns
    p.poly([(4, 20), (0, 19), (4, 22)], CRM)                             # nose horn
    p.dot(9, 17, INK)
    for x in (17, 23, 31, 37): p.rect((x, 26, x + 3, 31), '#c45c1c')     # legs
    for (x, y) in ((24, 18), (31, 17), (28, 22)): p.ell((x - 1, y - 1, x + 1, y + 1), '#c45c1c')  # spots


def pteranodon(p):
    p.ell((36, 2, 46, 12), YEL)                                          # the sun
    p.poly([(24, 15), (2, 6), (8, 14), (20, 19)], PUR)                   # wings
    p.poly([(24, 15), (46, 8), (40, 15), (28, 19)], PUR)
    p.ell((19, 13, 29, 20), PUR)                                         # body
    p.poly([(22, 13), (16, 8), (24, 12)], PUR)                           # head crest
    p.poly([(24, 13), (33, 16), (26, 16)], ORG)                          # beak
    p.dot(24, 14, INK)
    for (x, y) in ((8, 26), (14, 28), (38, 26)): p.poly([(x, y), (x + 3, y - 4), (x + 6, y)], DGRN)  # ferns
    p.ell((40, 20, 47, 24), WHT)


def t_rex(p):
    p.ell((14, 10, 32, 26), DGRN)                                        # body
    p.poly([(14, 16), (0, 26), (16, 24)], DGRN)                          # tail
    p.rect((28, 3, 44, 12), DGRN)                                        # the big head
    p.rect((32, 10, 44, 13), '#e9e1c8')                                  # lower jaw
    for x in range(33, 44, 2): p.dot(x, 10, WHT)                         # teeth
    p.dot(37, 5, YEL); p.dot(38, 5, INK)
    p.line([(30, 16), (34, 19)], DGRN, 2)                                # tiny arm
    p.rect((17, 24, 21, 31), DGRN); p.rect((25, 24, 29, 31), DGRN)       # legs
    p.rect((16, 30, 23, 31), DGRN); p.rect((24, 30, 31, 31), DGRN)       # feet
    for (x, y) in ((20, 14), (24, 18), (18, 20)): p.ell((x - 1, y - 1, x + 1, y + 1), GRN)  # stripes


def ankylosaurus(p):
    p.ell((8, 14, 38, 30), BRN)                                          # the armoured body
    for (x, y) in ((13, 18), (19, 16), (25, 16), (31, 18), (16, 23), (22, 21), (28, 21), (34, 24)):
        p.poly([(x - 2, y + 1), (x, y - 2), (x + 2, y + 1)], CRM)        # spikes
    p.poly([(36, 22), (46, 22), (46, 24), (36, 26)], BRN)                # tail
    p.ell((41, 19, 47, 27), '#3e2716')                                   # the tail club
    p.ell((1, 20, 11, 28), BRN)                                          # head
    p.dot(4, 22, INK)
    for x in (11, 18, 26, 32): p.rect((x, 27, x + 3, 31), '#3e2716')     # legs
    p.ell((14, 4, 24, 9), WHT)                                           # a cloud


def hatchling(p):
    p.ell((2, 24, 46, 35), BRN)                                          # the nest
    for x in range(4, 44, 4): p.line([(x, 27), (x + 3, 33)], '#b07a3e')
    p.ell((26, 18, 40, 30), CRM)                                         # another egg, still whole
    p.ell((31, 22, 34, 25), GRN)
    p.ell((8, 16, 24, 30), CRM)                                          # the cracked egg's bottom
    p.ell((10, 4, 22, 16), GRN)                                          # the baby's head
    p.ell((12, 12, 20, 20), GRN)                                         # its neck
    p.dot(13, 8, INK); p.dot(19, 8, INK); p.d.arc((13, 9, 19, 13), 20, 160, fill=rgb(DGRN))  # face
    p.poly([(8, 18), (12, 15), (14, 19), (17, 15), (20, 19), (23, 15), (25, 18), (24, 22), (9, 22)], CRM)  # jagged shell rim
    p.poly([(22, 2), (26, 0), (28, 4)], CRM)                             # a shell bit on top
    for (x, y) in ((4, 6), (40, 8), (34, 3)): p.rect((x, y, x + 1, y + 1), YEL)  # sparkles


def volcano(p):
    p.ell((6, 4, 16, 9), GRY); p.ell((12, 0, 22, 6), GRY)               # the smoke
    p.poly([(4, 31), (18, 8), (30, 8), (44, 31)], BRN)                   # the volcano
    p.poly([(18, 8), (30, 8), (27, 11), (21, 11)], RED)                  # lava in the crater
    p.poly([(23, 11), (26, 11), (28, 20), (25, 24), (21, 18)], ORG)      # a lava stream
    for (x, y) in ((16, 2), (30, 3), (34, 6)): p.ell((x, y, x + 2, y + 2), ORG)  # sparks
    p.ell((36, 24, 46, 31), GRN); p.line([(41, 26), (41, 31)], DGRN)     # a bush
    p.poly([(2, 31), (5, 24), (8, 31)], DGRN)                            # a fern


def prehistoric_valley(p):
    p.ell((38, 1, 46, 9), YEL)                                           # the sun
    p.poly([(26, 20), (34, 6), (40, 6), (47, 20)], '#8a6a52')            # a distant volcano
    p.ell((32, 0, 38, 5), GRY)
    p.rect((0, 20, W - 1, 30), GRN)                                      # a green valley
    p.ell((2, 22, 18, 30), '#3f8fd1')                                    # a lake
    p.line([(10, 22), (6, 6)], TEAL, 3); p.ell((3, 3, 9, 8), TEAL)       # a long-necked dinosaur wading
    p.ell((6, 21, 16, 27), TEAL)
    p.line([(22, 30), (22, 18)], BRN, 2)                                 # a palm tree
    for dx in (-5, 5): p.line([(22, 17), (22 + dx, 20)], DGRN, 2)
    p.ell((18, 14, 26, 19), DGRN)
    p.ell((28, 22, 38, 29), ORG); p.ell((25, 21, 30, 26), ORG)           # a little triceratops
    p.poly([(25, 22), (22, 20), (26, 23)], CRM)
    p.poly([(12, 4), (18, 2), (24, 5), (18, 6)], PUR)                    # a pteranodon
    for x in (40, 44): p.poly([(x - 2, 30), (x, 25), (x + 2, 30)], DGRN)  # ferns


DRAW = {n: globals()[n.replace('-', '_')] for n in ORDER}

if __name__ == '__main__':
    out = sys.argv[1]
    os.makedirs(out, exist_ok=True)
    worst = []
    for name in ORDER:
        p = Pic()
        DRAW[name](p)
        cols = list({c[:3] for c in p.im.get_flattened_data()})
        d, a, b = min((sum((x - y) ** 2 for x, y in zip(a, b)) ** 0.5, a, b) for a, b in itertools.combinations(cols, 2))
        if d < MIN_DISTANCE: worst.append(f'{name}: #%02x%02x%02x and #%02x%02x%02x are {d:.0f} apart' % (a + b))
        p.im.save(os.path.join(out, f'dino-{name}.png'))
        print(f'dino-{name}: {NAMES[name]}, {len(cols)} colours, nearest pair {d:.0f}')
    if worst: sys.exit('colours too close: ' + '; '.join(worst))

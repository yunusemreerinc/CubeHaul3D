"""Draws the Dinosaurs theme's levels (LevelSources/dinosaurs), one pixel per cube.

Twelve things from the age of the dinosaurs, each on a 48 x 36 board of a pale prehistoric sky over sandy ground:
dinosaur egg, dinosaur skull, ammonite, stegosaurus, brachiosaurus, triceratops, pteranodon, T. rex, ankylosaurus, hatchling,
volcano and prehistoric valley, from the plainest to the busiest. Drawn from simple shapes only (no outside artwork).

Twelve more were added later (Dinosaur Footprint, Dinosaur Nest, Iguanodon, Diplodocus, Velociraptor,
Pachycephalosaurus, Parasaurolophus, Archaeopteryx, Plesiosaur, Spinosaurus, Mosasaur and Fossil Dig), placed among the
first ones by difficulty, so that the theme is 24.

Colours too close together merge into one when a picture is made into a level, so the script stops if any two colours
of a picture are nearer than MIN_DISTANCE (RGB).

    python3 Tools/level-art/draw_dinosaurs.py LevelSources/dinosaurs

The pictures are drawn 48 x 36; those whose top row and bottom row are each one colour were then made 48 x 48
by Tools/level-art/pad_to_48x48.py (six rows more above and below): run it again after drawing them.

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


# The dinosaurs added later.
SEA, DEEP, STONE, DIRT = '#3f8fd1', '#1f4f8a', '#a8a29a', '#a0703a'


def footprint(p):
    p.rect((0, 12, W - 1, H - 1), SAND)                                  # a wide sandy ground
    p.ell((14, 16, 34, 32), DIRT)                                        # the heel of the print
    for (x0, y0, x1, y1) in ((8, 6, 17, 22), (19, 1, 29, 19), (31, 6, 40, 22)): p.ell((x0, y0, x1, y1), DIRT)  # three toes
    p.ell((40, 26, 44, 29), STONE); p.ell((2, 28, 7, 31), STONE)         # pebbles


def nest(p):
    p.ell((4, 20, 44, 35), BRN)                                          # the big nest
    for x in range(6, 42, 4): p.line([(x, 23), (x + 3, 31)], '#b07a3e')  # twigs
    for (x, c) in ((10, CRM), (19, WHT), (28, CRM)):                     # three eggs
        p.ell((x, 12, x + 10, 26), c)
    p.ell((13, 16, 15, 18), GRN); p.ell((32, 15, 34, 17), GRN)           # spots
    p.ell((36, 2, 44, 10), YEL)                                          # the sun


def diplodocus(p):
    p.ell((12, 14, 32, 26), GRN)                                         # body
    p.line([(30, 18), (38, 6)], GRN, 4)                                  # the long neck
    p.ell((36, 3, 44, 8), GRN); p.dot(41, 5, INK)                        # head
    p.line([(14, 20), (2, 28)], GRN, 3); p.line([(2, 28), (0, 29)], GRN)  # the long tail
    for x in (14, 19, 24, 28): p.rect((x, 24, x + 3, 31), DGRN)          # legs
    p.ell((4, 4, 14, 9), WHT)                                            # a cloud


def iguanodon(p):
    p.ell((14, 10, 30, 24), TEAL)                                        # body, standing up
    p.poly([(16, 18), (2, 30), (20, 24)], TEAL)                          # tail
    p.line([(25, 13), (29, 7)], TEAL, 5)                                 # neck
    p.ell((26, 2, 38, 10), TEAL); p.dot(33, 4, INK)                      # head
    p.poly([(36, 6), (42, 8), (36, 9)], CRM)                             # the beak
    p.line([(28, 14), (34, 16)], TEAL, 2); p.poly([(34, 13), (36, 16), (33, 16)], WHT)  # arm and thumb spike
    p.rect((17, 22, 20, 31), DGRN); p.rect((24, 22, 27, 31), DGRN)       # legs
    p.poly([(42, 31), (44, 24), (46, 31)], DGRN)                         # a fern


def velociraptor(p):
    p.ell((14, 12, 30, 22), ORG)                                         # body
    p.poly([(15, 15), (0, 12), (16, 20)], ORG)                           # stiff tail
    p.line([(27, 15), (31, 10)], ORG, 4)                                 # neck
    p.ell((28, 6, 40, 13), ORG); p.dot(35, 8, INK)                       # head
    p.poly([(38, 10), (44, 11), (38, 13)], ORG)                          # snout
    for x in range(18, 30, 3): p.line([(x, 13), (x - 1, 18)], BRN)       # stripes
    p.line([(28, 16), (32, 20)], ORG, 2)                                 # arm
    p.rect((18, 21, 20, 31), BRN); p.rect((25, 21, 27, 31), BRN)         # legs
    p.poly([(27, 29), (31, 27), (29, 31)], INK)                          # the big claw


def pachycephalosaurus(p):
    p.ell((12, 12, 30, 24), PUR)                                         # body
    p.poly([(14, 16), (0, 22), (16, 22)], PUR)                           # tail
    p.line([(26, 16), (31, 12)], PUR, 5)                                 # neck
    p.ell((27, 8, 39, 18), PUR)                                          # head
    p.ell((28, 4, 38, 12), CRM)                                          # the thick dome
    for x in (28, 31, 35, 38): p.dot(x, 11, WHT)                         # bumps round the dome
    p.dot(35, 14, INK)
    p.line([(28, 17), (32, 20)], PUR, 2)                                 # arm
    p.rect((16, 22, 19, 31), INK); p.rect((23, 22, 26, 31), INK)         # legs
    p.ell((38, 24, 46, 31), GRN)                                         # a bush


def parasaurolophus(p):
    p.ell((12, 14, 32, 26), GRN)                                         # body
    p.poly([(14, 18), (0, 26), (16, 24)], GRN)                           # tail
    p.line([(30, 18), (34, 10)], GRN, 3)                                 # neck
    p.ell((31, 6, 41, 13), GRN); p.dot(36, 8, INK)                       # head
    p.poly([(40, 10), (45, 12), (40, 13)], CRM)                          # duck bill
    p.line([(33, 7), (22, 1)], RED, 3)                                   # the long crest
    for x in range(16, 30, 4): p.ell((x, 15, x + 2, 17), YEL)            # spots
    for x in (15, 21, 25): p.rect((x, 24, x + 3, 31), DGRN)              # legs
    p.ell((2, 3, 12, 8), WHT)                                            # a cloud


def spinosaurus(p):
    p.rect((0, 27, W - 1, 31), SEA)                                      # a river
    p.line([(4, 29), (10, 29)], WHT); p.line([(34, 28), (38, 28)], WHT)  # ripples
    p.rect((40, 6, 42, 27), BRN); p.ell((34, 0, 48, 8), DGRN)            # a palm-like tree
    p.ell((0, 16, 8, 27), GRN)                                           # a bush
    p.poly([(14, 16), (18, 2), (24, 0), (30, 4), (34, 16)], RED)         # the tall sail
    for x in range(18, 32, 4): p.line([(x, 15), (x + 1, 3)], ORG)       # its spines
    p.ell((10, 13, 36, 26), TEAL)                                        # body
    p.poly([(12, 18), (0, 22), (12, 24)], TEAL)                          # tail
    p.poly([(34, 14), (47, 16), (47, 18), (34, 20)], TEAL)               # the long croc snout
    p.dot(38, 15, INK)
    for x in range(14, 32, 4): p.dot(x, 22, CRM)                         # pale spots
    p.rect((16, 24, 19, 29), DGRN); p.rect((27, 24, 30, 29), DGRN)       # legs in the water
    p.ell((40, 23, 45, 26), GRY); p.poly([(45, 24), (47, 22), (47, 27)], GRY)  # a fish
    p.ell((4, 2, 12, 6), WHT)                                            # a cloud


def plesiosaur(p):
    p.rect((0, 0, W - 1, 30), SEA)                                       # under the sea
    p.rect((0, 0, W - 1, 2), '#7fc8f0')                                  # the bright surface
    for x in (6, 18, 30): p.poly([(x, 3), (x + 4, 3), (x + 8, 16), (x + 6, 16)], '#5aa8e8')  # rays of light
    p.ell((8, 14, 28, 24), TEAL)                                         # body
    p.line([(26, 17), (38, 7)], TEAL, 3)                                 # the long neck
    p.ell((36, 4, 44, 9), TEAL); p.dot(41, 6, INK)                       # head
    p.poly([(10, 18), (0, 21), (10, 21)], TEAL)                          # short tail
    for (x, y, dx) in ((12, 22, -5), (24, 22, 5)): p.poly([(x, y), (x + dx, y + 6), (x + dx // 2, y)], DEEP)  # flippers
    for (x, y) in ((44, 12), (46, 15), (42, 16)): p.ell((x, y, x + 1, y + 1), WHT)  # bubbles
    for x in (4, 34): p.poly([(x, 31), (x + 2, 24), (x + 4, 31)], GRN)    # seaweed
    p.poly([(40, 31), (42, 22), (44, 31)], RED)                          # red seaweed
    for (x, y) in ((30, 26), (36, 28), (33, 30)): p.ell((x, y, x + 3, y + 1), YEL); p.dot(x + 4, y, YEL)  # a school of fish
    p.ell((14, 29, 24, 33), STONE); p.ell((18, 31, 20, 32), ORG)         # a rock and a shell


def mosasaur(p):
    p.rect((0, 0, W - 1, 30), DEEP)                                      # the deep sea
    p.ell((6, 10, 36, 22), GRY)                                          # the long body
    p.ell((10, 16, 34, 22), CRM)                                         # pale belly
    p.poly([(8, 14), (0, 8), (2, 16), (0, 24), (8, 18)], GRY)            # the tail fin
    p.poly([(32, 11), (46, 14), (46, 19), (32, 20)], GRY)                # the long jaws
    p.line([(36, 17), (46, 17)], INK)                                    # the mouth
    for x in range(37, 46, 3): p.dot(x, 16, WHT); p.dot(x + 1, 18, WHT)  # teeth
    p.dot(36, 13, YEL)
    p.poly([(18, 21), (14, 28), (22, 22)], GRY); p.poly([(28, 21), (26, 27), (31, 22)], GRY)  # flippers
    for (x, y) in ((40, 4), (44, 6), (12, 4)): p.ell((x, y, x + 2, y + 1), SEA)  # little fish


def archaeopteryx(p):
    p.line([(0, 26), (47, 22)], BRN, 3)                                  # a branch
    for (x, y) in ((6, 22), (40, 18)): p.ell((x - 3, y - 3, x + 3, y + 3), DGRN)  # leaves
    p.ell((16, 10, 30, 22), BLUE)                                        # body
    p.poly([(18, 13), (4, 4), (8, 12), (2, 14), (16, 19)], RED)          # the feathered wing
    p.poly([(16, 17), (2, 24), (6, 18)], BLUE)                           # the long feathered tail
    p.ell((26, 4, 36, 13), BLUE); p.dot(32, 7, INK)                      # head
    p.poly([(35, 8), (42, 9), (35, 11)], YEL)                            # a toothy beak
    p.dot(37, 9, WHT); p.dot(39, 9, WHT)
    p.line([(22, 21), (21, 25)], INK); p.line([(26, 21), (27, 24)], INK)  # legs on the branch


def fossil_dig(p):
    p.rect((0, 12, W - 1, H - 1), DIRT)                                  # the dig site
    p.rect((0, 12, W - 1, 13), GRN)                                      # grass at the top
    BONE = CRM
    p.line([(6, 22), (34, 22)], BONE, 2)                                 # a backbone
    for x in range(10, 32, 4): p.line([(x, 18), (x + 1, 27)], BONE)      # ribs
    p.ell((34, 18, 42, 26), BONE); p.ell((37, 20, 39, 22), INK)          # the skull
    p.line([(4, 28), (14, 30)], BONE, 2)                                 # a leg bone
    p.rect((24, 2, 25, 12), BRN); p.poly([(20, 0), (30, 2), (25, 4)], GRY)  # a pick in the ground
    p.rect((40, 6, 46, 11), YEL)                                         # a brush box
    for (x, y) in ((18, 31), (30, 32), (44, 30)): p.ell((x, y, x + 2, y + 2), GRY)  # stones


BLUE = '#3f6fd1'
ORDER += ['footprint', 'nest', 'diplodocus', 'iguanodon', 'velociraptor', 'pachycephalosaurus', 'parasaurolophus',
          'spinosaurus', 'plesiosaur', 'mosasaur', 'archaeopteryx', 'fossil-dig']
NAMES.update({'footprint': 'Dinosaur Footprint', 'nest': 'Dinosaur Nest', 'diplodocus': 'Diplodocus', 'iguanodon': 'Iguanodon',
              'velociraptor': 'Velociraptor', 'pachycephalosaurus': 'Pachycephalosaurus',
              'parasaurolophus': 'Parasaurolophus', 'spinosaurus': 'Spinosaurus', 'plesiosaur': 'Plesiosaur',
              'mosasaur': 'Mosasaur', 'archaeopteryx': 'Archaeopteryx', 'fossil-dig': 'Fossil Dig'})
DRAW.update({n: globals()[n.replace('-', '_')] for n in ORDER[12:]})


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

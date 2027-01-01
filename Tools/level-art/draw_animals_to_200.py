"""Draws the twenty-six animals that bring the Animals theme to two hundred levels (LevelSources/animals), one pixel per cube.

Five dogs and two cats (the Kangal with its spiked collar and the odd-eyed Van cat among them), eight more mammals, eight
birds, two reptiles and the fire salamander, each on a 48 x 48 board in the place where it is met: the dalmatian by a
hydrant, the marmot on its rock, the kookaburra on a gum tree, the barn owl in the barn's window.

All of them are this project's own: drawn from simple shapes only (no outside artwork); the theme places every animal by
its measured difficulty, not in this order. None of them is in another theme.

Colours too close together merge into one when a picture is made into a level, so the script stops if any two colours
of a picture are nearer than MIN_DISTANCE (RGB). The drawing tools are the other animals' (draw_animals_more.py).

    python3 Tools/level-art/draw_animals_to_200.py LevelSources/animals

Needs Pillow.
"""
import math, os, sys

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from draw_mothers_day import Pic, CREAM, CORAL, close_pairs
from draw_birthday import (RED, DRED, PINK, LPINK, GOLD, YEL, GRN, DGRN, LGRN, BRN, DBRN, TAN, SKY, BLUE, NAVY, LBLUE, PURP, LPURP, TEAL,
                           GREY, DGREY, LGREY, INK, WHT, ORG)
from draw_animals_more import RUST, ROSE, OLIVE, eye, waves

NAMES = {'dalmatian': 'Dalmatian', 'husky': 'Husky', 'dachshund': 'Dachshund', 'pug': 'Pug', 'kangal': 'Kangal', 'siamese-cat': 'Siamese Cat',
         'van-cat': 'Van Cat', 'alpaca': 'Alpaca', 'highland-cow': 'Highland Cow', 'ibex': 'Ibex', 'puma': 'Puma', 'serval': 'Serval',
         'wolverine': 'Wolverine', 'coati': 'Coati', 'marmot': 'Marmot', 'emu': 'Emu', 'macaw': 'Macaw', 'budgie': 'Budgie',
         'kookaburra': 'Kookaburra', 'vulture': 'Vulture', 'barn-owl': 'Barn Owl', 'pheasant': 'Pheasant', 'mallard': 'Mallard',
         'cobra': 'Cobra', 'iguana': 'Iguana', 'fire-salamander': 'Fire Salamander'}
ORDER = list(NAMES)


class Both:                                                                # the same on both halves; x counts from the middle
    def __init__(self, p): self.p = p
    def ell(self, b, c): self.p.ell((24 + b[0], b[1], 24 + b[2], b[3]), c); self.p.ell((23 - b[2], b[1], 23 - b[0], b[3]), c)
    def rect(self, b, c): self.p.rect((24 + b[0], b[1], 24 + b[2], b[3]), c); self.p.rect((23 - b[2], b[1], 23 - b[0], b[3]), c)
    def poly(self, pts, c): self.p.poly([(24 + x, y) for x, y in pts], c); self.p.poly([(23 - x, y) for x, y in pts], c)
    def line(self, pts, c, w=1): self.p.line([(24 + x, y) for x, y in pts], c, w); self.p.line([(23 - x, y) for x, y in pts], c, w)
    def eyes(self, x, y, c, r=2, pupil=INK):                               # two round eyes looking ahead
        self.ell((x - r, y - r, x + r, y + r), c); self.rect((x - 1, y - 1, x + (r > 2), y + 1), pupil)
        for m in (24 + x - 1, 23 - x): self.p.dot(m, y - 1, WHT)


def leaf(p, x, y, dx, dy, c, vein=None):                                   # a rounded leaf from (x, y) towards (dx, dy)
    at = lambda t, w: (x + dx * t - dy * w, y + dy * t + dx * w)
    p.poly([(x, y), at(.2, .13), at(.45, .19), at(.75, .11), (x + dx, y + dy), at(.75, -.11), at(.45, -.19), at(.2, -.13)], c)
    if vein: p.line([(x, y), at(.8, 0)], vein)
def thick(p, pts, c, w):                                                   # a rounded tube through the points
    p.line(pts, c, w)
    for x, y in pts: p.ell((x - w / 2 + .5, y - w / 2 + .5, x + w / 2 - .5, y + w / 2 - .5), c)
def hills(p, y, c, tops):                                                  # rolling ground down to the board's foot
    p.rect((0, y, 47, 47), c)
    for x, r, h in tops: p.ell((x - r, y - h, x + r, y + h), c)
def fir(p, x, y, h, c, snow=None):
    for k in range(3): w = h * (k + 2) // 8; p.poly([(x, y - h + k * h // 4), (x - w, y - h + (k + 2) * h // 4), (x + w, y - h + (k + 2) * h // 4)], c)
    if snow: p.poly([(x, y - h), (x - 2, y - h + 3), (x + 2, y - h + 3)], snow)


# ---- dogs and cats ----
def dalmatian(p):
    p.rect((0, 39, 47, 47), GRN); p.rect((0, 39, 47, 39), LGRN)
    p.rect((37, 22, 43, 43), RED); p.ell((37, 17, 43, 26), RED); p.rect((35, 24, 45, 26), DRED); p.rect((35, 42, 45, 44), DRED)   # the hydrant
    p.circle(40, 32, 2, DRED); p.rect((39, 15, 41, 17), DRED)
    p.line([(30, 40), (34, 37), (34, 31)], WHT, 3)                         # the tail
    p.ell((13, 24, 32, 44), WHT); p.poly([(11, 22), (22, 20), (28, 30), (20, 42), (11, 34)], WHT)
    p.rect((10, 30, 14, 44), WHT); p.rect((17, 32, 21, 44), WHT); p.rect((8, 43, 14, 44), WHT); p.rect((16, 43, 21, 44), WHT); p.rect((23, 42, 31, 44), WHT)
    p.line([(15, 32), (15, 44)], LGREY); p.line([(22, 36), (22, 44)], LGREY)
    p.circle(16, 12, 8, WHT); p.rrect((3, 12, 15, 19), 3, WHT); p.rect((2, 12, 5, 14), INK); p.line([(5, 18), (12, 18)], LGREY)
    p.ell((18, 5, 25, 20), INK); eye(p, 11, 9)
    p.poly([(10, 21), (23, 19), (24, 22), (11, 24)], RED); p.rect((13, 24, 14, 26), GOLD)
    for x, y in ((14, 6), (8, 15), (15, 15), (13, 29), (19, 27), (25, 27), (20, 33), (29, 33), (25, 36), (11, 36), (18, 39), (28, 40), (33, 33), (12, 41)):
        p.rect((x, y, x + 1, y + 1), INK)
    p.rect((26, 31, 28, 32), INK); p.rect((17, 25, 18, 25), INK)


def husky(p):
    b = Both(p)
    p.bits(((3, 5), (42, 3), (38, 14), (6, 17), (2, 30), (44, 26), (21, 2)), (WHT,))
    p.rect((0, 38, 47, 47), LGREY)
    b.poly([(4, 14), (13, 0), (19, 16)], INK); b.poly([(9, 13), (13, 5), (16, 14)], ROSE)   # ears
    p.ell((3, 8, 44, 42), DGREY); p.ell((13, 27, 34, 47), WHT)             # the ruff
    b.poly([(4, 14), (13, 13), (20, 25), (15, 40), (4, 40), (0, 26)], WHT) # white cheeks and brows
    b.ell((3, 12, 11, 17), WHT); b.poly([(0, 9), (4, 14), (0, 26)], INK)
    p.poly([(23, 12), (24, 12), (27, 28), (20, 28)], WHT)
    b.poly([(3, 18), (9, 17), (13, 23), (6, 25)], DGREY)
    b.eyes(8, 21, BLUE); p.ell((17, 25, 30, 38), WHT)
    p.ell((20, 26, 27, 31), INK); p.rect((23, 31, 24, 34), INK); b.line([(0, 34), (4, 36), (7, 34)], INK)
    p.rect((22, 36, 25, 39), PINK); p.rect((22, 40, 25, 40), PINK)


def dachshund(p):
    p.rect((0, 37, 47, 47), TAN); p.rect((0, 37, 47, 38), BRN); p.rect((12, 0, 35, 13), LBLUE); p.rect((12, 6, 35, 6), WHT); p.rect((23, 0, 24, 13), WHT)   # a window
    p.rect((11, 13, 36, 14), WHT)
    p.ell((1, 40, 9, 47), RED); p.arc((1, 40, 9, 47), 200, 340, WHT)        # a ball
    p.line([(42, 25), (45, 20), (45, 14)], RUST, 3)                        # the tail
    p.rrect((12, 22, 43, 34), 6, RUST)
    p.rrect((18, 22, 35, 34), 2, TEAL)                                     # its knitted coat
    for x in (22, 26, 30): p.rect((x, 22, x + 1, 34), WHT)
    p.rect((18, 22, 19, 34), NAVY); p.rect((35, 22, 36, 34), NAVY)
    for x in (13, 19, 34, 39): p.rect((x, 33, x + 3, 40), RUST); p.rect((x - 1, 39, x + 3, 41), DBRN)
    p.poly([(11, 24), (10, 14), (18, 14), (19, 32), (13, 32)], RUST)
    p.ell((7, 9, 20, 22), RUST); p.poly([(10, 12), (0, 17), (0, 21), (12, 22)], RUST); p.rect((0, 16, 2, 18), INK)
    p.poly([(3, 21), (12, 19), (12, 22)], ORG)
    p.ell((14, 11, 21, 27), DBRN); eye(p, 9, 13)


def pug(p):
    b = Both(p)
    p.ell((-4, 33, 51, 60), PURP); p.bits(((4, 41), (12, 44), (34, 44), (42, 41)), (PINK,))   # its cushion
    p.ell((8, 30, 39, 52), TAN); p.ell((2, 4, 45, 41), TAN)
    b.poly([(9, 4), (17, 2), (23, 6), (22, 19), (15, 15)], INK)            # folded ears
    b.line([(1, 8), (5, 9), (9, 12)], BRN); b.line([(1, 12), (4, 13)], BRN); b.line([(1, 5), (4, 6)], BRN)
    p.ell((11, 20, 36, 40), INK); b.ell((5, 14, 16, 26), INK)
    b.ell((7, 16, 14, 23), WHT); b.ell((8, 17, 13, 23), DBRN); b.rect((9, 18, 11, 21), INK); p.dots([(33, 18), (13, 18)], WHT)
    b.line([(1, 21), (5, 19)], TAN, 1); p.ell((19, 22, 28, 27), DGREY); b.rect((2, 24, 3, 25), INK)
    p.rect((23, 27, 24, 31), DGREY); b.line([(0, 31), (5, 33), (9, 31)], DGREY)
    p.rrect((20, 33, 27, 40), 3, PINK); p.rect((23, 34, 24, 37), DRED)
    b.line([(9, 38), (4, 43), (0, 44)], RED, 3); p.circle(23, 45, 2, GOLD)


def kangal(p):
    p.ell((-14, 26, 26, 60), LGRN); p.ell((18, 29, 66, 60), LGRN); p.rect((0, 41, 47, 47), GRN); p.circle(42, 5, 4, YEL)
    p.ell((37, 28, 47, 35), WHT); p.rect((45, 26, 47, 30), INK); p.rect((39, 35, 40, 37), INK); p.rect((44, 35, 45, 37), INK)   # a sheep of its flock
    p.arc((25, 7, 38, 22), 150, 70, TAN, 4); p.arc((29, 11, 34, 18), 170, 40, CREAM, 1)   # the curled tail
    p.ell((9, 17, 35, 33), TAN); p.poly([(9, 22), (12, 14), (22, 18), (20, 34), (11, 34)], TAN)
    for x in (10, 16, 26, 31): p.rect((x, 29, x + 3, 44), TAN); p.rect((x - 1, 43, x + 3, 44), WHT)
    p.rect((14, 33, 15, 44), BRN); p.rect((30, 33, 30, 44), BRN); p.poly([(12, 28), (20, 30), (26, 32), (16, 33)], CREAM)
    p.ell((5, 4, 20, 20), TAN); p.rrect((1, 11, 11, 18), 3, INK); p.rect((1, 10, 3, 12), INK); p.poly([(5, 12), (12, 11), (12, 15), (6, 16)], INK)
    p.poly([(13, 4), (18, 5), (20, 14), (17, 17), (13, 12)], DBRN); eye(p, 8, 8); p.line([(3, 17), (9, 17)], GREY)
    p.poly([(10, 20), (20, 17), (21, 21), (11, 24)], GREY)
    for x, y in ((11, 25), (15, 24), (19, 22), (11, 18), (15, 17), (19, 15)): p.rect((x, y, x, y + 1), WHT)   # the spiked collar



def siamese_cat(p):
    b = Both(p)
    p.circle(38, 9, 6, CREAM); p.bits(((5, 5), (13, 13), (30, 3), (43, 22), (4, 24)), (YEL,)); p.rect((0, 42, 47, 47), RED); p.rect((0, 42, 47, 42), GOLD)
    thick(p, [(34, 42), (42, 40), (43, 33), (40, 27)], DBRN, 4)
    p.ell((9, 22, 38, 47), CREAM); p.ell((14, 14, 33, 40), CREAM)
    b.rect((1, 34, 5, 46), CREAM); b.rect((1, 41, 6, 46), DBRN); p.rect((23, 34, 24, 46), TAN); b.ell((7, 40, 14, 46), DBRN)
    b.poly([(3, 9), (13, 0), (14, 15)], DBRN); b.poly([(7, 8), (11, 4), (12, 12)], ROSE)
    p.ell((10, 5, 37, 27), CREAM); p.ell((15, 11, 32, 27), DBRN); b.poly([(1, 10), (4, 6), (7, 13), (3, 16)], DBRN)
    b.ell((4, 13, 10, 18), SKY); b.rect((6, 14, 7, 17), INK); p.poly([(22, 19), (25, 19), (24, 21), (23, 21)], ROSE)
    b.line([(0, 22), (3, 23)], ROSE); b.line([(6, 21), (15, 19)], WHT); b.line([(6, 23), (15, 24)], WHT)


def van_cat(p):
    b = Both(p)
    p.poly([(-4, 20), (10, 6), (24, 20)], LPURP); p.poly([(20, 20), (38, 4), (54, 20)], LPURP); p.poly([(6, 10), (10, 6), (14, 10)], WHT); p.poly([(32, 9), (38, 4), (44, 10)], WHT)
    p.rect((0, 20, 47, 38), BLUE); waves(p, ((1, 23), (43, 22), (1, 35)), SKY); p.rect((0, 38, 47, 47), GRN)   # the lake
    thick(p, [(36, 44), (43, 40), (43, 31), (39, 25)], ORG, 5)
    for y in (29, 35): p.rect((41, y, 45, y + 1), RUST)
    p.ell((9, 28, 38, 56), WHT)
    b.poly([(4, 12), (15, 2), (17, 20)], ORG); b.poly([(9, 11), (14, 6), (15, 15)], PINK)
    p.ell((6, 9, 41, 36), WHT); b.poly([(2, 10), (8, 9), (13, 14), (4, 16)], ORG)   # ginger only above the eyes
    p.ell((11, 18, 20, 26), SKY); p.ell((27, 18, 36, 26), GOLD); b.rect((6, 19, 8, 25), INK); p.dots([(31, 20), (15, 20)], WHT); p.dots([(30, 20), (16, 20)], WHT)
    p.poly([(21, 27), (26, 27), (24, 30), (23, 30)], PINK); b.line([(0, 31), (3, 32), (6, 31)], INK)
    b.line([(9, 28), (19, 26)], LGREY); b.line([(9, 30), (19, 32)], LGREY); b.line([(1, 42), (1, 47)], LGREY)


# ---- mammals ----
def alpaca(p):
    b = Both(p)
    p.poly([(-6, 32), (8, 12), (22, 32)], LPURP); p.poly([(26, 32), (42, 8), (58, 32)], LPURP); p.poly([(4, 18), (8, 12), (12, 18)], WHT); p.poly([(37, 15), (42, 8), (47, 15)], WHT)
    hills(p, 33, GRN, ((6, 20, 4), (44, 18, 5)))
    for x, y in ((13, 40), (34, 40), (10, 34), (37, 34), (18, 45), (29, 45), (24, 38)): p.circle(x, y, 7, CREAM)   # its fleece
    p.rrect((14, 18, 33, 40), 6, CREAM)
    b.poly([(8, 14), (12, 3), (15, 4), (13, 16)], TAN); b.line([(12, 6), (11, 13)], ROSE)
    p.ell((12, 10, 35, 30), CREAM); p.ell((15, 13, 32, 32), TAN)
    for x, y, r in ((24, 7, 6), (17, 9, 4), (30, 9, 4), (20, 12, 3), (28, 12, 3)): p.circle(x, y, r, CREAM)
    b.ell((5, 16, 8, 20), INK); p.dots([(29, 17), (17, 17)], WHT)
    p.ell((18, 21, 29, 31), WHT); p.poly([(21, 23), (26, 23), (24, 26), (23, 26)], INK); b.line([(0, 27), (3, 28)], INK)
    b.poly([(9, 30), (2, 34), (2, 36), (10, 33)], RED); p.rect((22, 34, 25, 38), RED); p.bits(((20, 34), (26, 34), (16, 32), (30, 32)), (GOLD,))   # a woven band
    p.arc((14, 36, 22, 44), 20, 160, TAN); p.arc((26, 37, 34, 45), 20, 160, TAN); p.arc((6, 33, 13, 40), 20, 160, TAN); p.arc((35, 33, 42, 40), 20, 160, TAN)


def highland_cow(p):
    b = Both(p)
    hills(p, 34, GRN, ((4, 20, 8), (42, 22, 6))); p.bits(((3, 38), (43, 38), (8, 44), (38, 45)), (PURP,)); p.ell((2, 3, 15, 7), WHT); p.ell((33, 5, 45, 9), WHT)
    b.poly([(7, 14), (17, 17), (21, 12), (22, 3), (23, 12), (20, 20), (8, 20)], CREAM); b.poly([(22, 3), (21, 8), (23, 9)], DGREY)   # wide horns
    b.poly([(9, 19), (20, 20), (22, 24), (12, 27)], RUST); b.poly([(12, 21), (19, 22), (13, 24)], ROSE)
    p.ell((8, 28, 39, 60), RUST); p.ell((11, 11, 36, 42), ORG)
    p.ell((14, 30, 33, 44), ROSE); b.ell((3, 34, 5, 37), DBRN); b.line([(0, 41), (5, 40)], DBRN)
    b.ell((6, 24, 9, 27), INK)
    for x, y in ((-13, 26), (-10, 31), (-7, 29), (-4, 33), (-1, 30), (2, 33), (5, 29), (8, 31), (11, 26)):   # the long fringe
        p.poly([(24, 8), (24 + x * .9 - 2, 12), (24 + x - 2, y - 5), (24 + x, y), (24 + x + 2, y - 5), (24 + x * .9 + 2, 12)], ORG)
    for x, y in ((-9, 29), (-5, 27), (0, 29), (4, 27), (9, 28)): p.line([(23 + x // 3, 9), (23 + x, 15), (23 + x, y)], RUST)
    b.line([(9, 43), (11, 47)], ORG, 2); b.line([(3, 45), (4, 47)], ORG, 2)


def ibex(p):
    p.poly([(-4, 48), (0, 34), (10, 30), (20, 37), (34, 33), (47, 40), (50, 50)], GREY); p.poly([(0, 40), (10, 35), (16, 41), (8, 47), (0, 47)], DGREY); p.poly([(26, 41), (36, 37), (44, 44), (30, 47)], DGREY)
    p.poly([(30, 36), (40, 14), (52, 38), (44, 38)], LGREY); p.poly([(36, 22), (40, 14), (45, 22), (41, 25)], WHT)
    p.poly([(34, 33), (47, 40), (47, 47), (30, 47)], GREY)
    p.rect((13, 25, 15, 36), BRN); p.rect((18, 27, 20, 38), BRN); p.rect((29, 25, 31, 36), BRN); p.rect((33, 25, 35, 38), BRN)
    for x, y in ((13, 35), (18, 37), (29, 35), (33, 37)): p.rect((x, y, x + 2, y + 1), INK)
    p.ell((11, 17, 37, 31), TAN); p.poly([(11, 24), (10, 12), (17, 11), (22, 20), (18, 30)], TAN); p.rect((35, 17, 38, 19), BRN)
    p.poly([(14, 29), (32, 28), (28, 31), (18, 31)], CREAM)
    p.arc((11, 0, 36, 30), 188, 310, DBRN, 4)                              # the great ringed horn
    for a in range(200, 306, 13): x, y = 23.5 + 11 * math.cos(math.radians(a)), 15 + 13.5 * math.sin(math.radians(a)); p.rect((round(x), round(y), round(x) + 1, round(y) + 1), GOLD)
    p.poly([(9, 10), (17, 10), (16, 17), (6, 21), (3, 19), (3, 16)], TAN); p.rect((2, 16, 4, 18), DBRN); eye(p, 9, 12); p.poly([(17, 12), (22, 13), (18, 16)], BRN)
    p.poly([(6, 21), (10, 19), (9, 27)], DBRN)                             # its beard


def puma(p):
    p.rect((0, 0, 47, 14), PURP); p.circle(27, 12, 6, YEL); p.rect((0, 15, 47, 22), CORAL)
    p.rect((34, 5, 47, 24), RUST); p.rect((31, 14, 47, 24), RUST); p.rect((34, 6, 47, 6), DBRN); p.rect((31, 17, 47, 18), DBRN)   # mesas
    p.rect((0, 23, 47, 47), ORG); p.poly([(0, 38), (14, 40), (30, 38), (47, 41), (47, 47), (0, 47)], RUST)
    thick(p, [(39, 25), (44, 22), (45, 15), (42, 11)], TAN, 3); p.rect((40, 9, 43, 12), DBRN)
    p.ell((14, 20, 42, 34), TAN); p.rect((12, 26, 22, 33), TAN)
    for x, y in ((13, 41), (20, 39), (32, 41), (38, 39)): p.poly([(x, 28), (x + 4, 28), (x + 4, y), (x, y)], TAN); p.rect((x - 1, y, x + 4, y + 1), CREAM)
    p.line([(18, 33), (18, 40)], BRN); p.line([(37, 32), (37, 40)], BRN); p.poly([(19, 32), (31, 31), (31, 34), (19, 34)], CREAM)
    p.ell((1, 8, 8, 16), TAN); p.ell((17, 8, 24, 16), TAN); p.ell((3, 10, 7, 15), DBRN); p.ell((18, 10, 22, 15), DBRN)   # it looks out of the board
    p.ell((2, 10, 23, 29), TAN); p.ell((7, 20, 18, 30), WHT); p.rect((10, 20, 15, 21), DRED); p.rect((11, 22, 14, 22), DRED); p.rect((12, 23, 13, 25), DBRN)
    p.line([(9, 26), (12, 25)], DBRN); p.line([(13, 25), (16, 26)], DBRN)
    for x in (6, 16): p.rect((x, 15, x + 3, 18), YEL); p.rect((x + 1, 15, x + 2, 18), INK)
    p.line([(9, 19), (8, 22)], DBRN); p.line([(16, 19), (17, 22)], DBRN); p.rect((12, 11, 13, 15), BRN)



def serval(p):
    p.rect((0, 30, 47, 47), GOLD); p.circle(7, 9, 5, WHT)
    p.rect((39, 14, 41, 31), DBRN); p.ell((27, 7, 53, 16), DGRN); p.line([(40, 20), (45, 14)], DBRN, 2)   # an acacia
    for x in (2, 7, 37, 43): p.poly([(x, 47), (x - 1, 37), (x + 2, 47), (x + 5, 36), (x + 4, 47)], OLIVE)
    thick(p, [(31, 43), (37, 42), (39, 36)], ORG, 4); p.rect((36, 38, 41, 39), INK); p.rect((37, 34, 40, 35), INK)
    p.ell((13, 25, 34, 47), ORG); p.poly([(16, 20), (27, 20), (31, 34), (27, 46), (14, 46), (13, 32)], ORG)
    p.poly([(18, 23), (25, 23), (24, 36), (19, 36)], CREAM); p.rect((14, 36, 18, 46), ORG); p.rect((23, 36, 27, 46), ORG); p.rect((20, 37, 21, 46), RUST); p.rect((13, 45, 18, 46), CREAM); p.rect((23, 45, 28, 46), CREAM)
    p.poly([(12, 16), (10, 2), (14, 0), (20, 11)], ORG); p.poly([(31, 16), (33, 2), (29, 0), (23, 11)], ORG)    # very tall ears
    p.poly([(12, 5), (14, 3), (17, 11), (14, 13)], INK); p.poly([(31, 5), (29, 3), (26, 11), (29, 13)], INK)
    p.ell((12, 10, 31, 25), ORG); p.ell((16, 17, 27, 26), CREAM); p.rect((20, 18, 23, 20), DRED); p.rect((21, 21, 22, 23), INK)
    for x in (14, 25): p.rect((x, 14, x + 3, 17), YEL); p.rect((x + 1, 14, x + 2, 17), INK)
    p.rect((19, 10, 19, 15), INK); p.rect((24, 10, 24, 15), INK); p.rect((21, 10, 22, 13), INK)
    for x, y in ((14, 28), (28, 27), (15, 33), (27, 32), (31, 33), (30, 38), (15, 39), (25, 39), (17, 42), (24, 43), (32, 42), (27, 35)): p.rect((x, y, x + 1, y + 1), INK)


def wolverine(p):
    for x, y, h in ((5, 27, 24), (15, 25, 17), (43, 28, 26), (33, 25, 16)): fir(p, x, y, h, TEAL, WHT)
    p.rect((0, 25, 47, 47), WHT); p.ell((-8, 38, 24, 54), LGREY); p.ell((30, 40, 60, 54), LGREY)
    p.poly([(36, 24), (45, 24), (47, 34), (43, 36), (36, 32)], DBRN); p.poly([(41, 28), (47, 34), (43, 36)], INK)   # a bushy tail
    p.ell((13, 18, 41, 36), DBRN); p.poly([(10, 24), (18, 17), (26, 20), (22, 34), (12, 33)], DBRN)
    p.arc((17, 20, 43, 42), 190, 350, TAN, 3)                              # the pale band along the side
    for x in (12, 19, 31, 37): p.rect((x, 32, x + 4, 40), INK); p.rect((x - 1, 40, x + 4, 40), CREAM)
    p.circle(4, 17, 3, INK); p.circle(21, 17, 3, INK); p.dots([(4, 17), (21, 17)], TAN)
    p.ell((2, 14, 23, 34), DBRN); p.poly([(5, 17), (12, 15), (13, 15), (20, 17), (22, 22), (16, 20), (9, 20), (3, 22)], TAN)   # the pale brow
    p.ell((6, 23, 19, 36), INK); p.rect((10, 22, 15, 25), INK); p.rect((11, 24, 14, 26), DGREY)
    p.rect((5, 21, 7, 23), WHT); p.rect((18, 21, 20, 23), WHT); p.rect((6, 21, 7, 23), INK); p.rect((18, 21, 19, 23), INK)
    p.rect((8, 29, 17, 31), RED); p.dots([(8, 29), (10, 29), (15, 29), (17, 29), (8, 30), (17, 30), (11, 31), (14, 31)], WHT)   # and its teeth
    p.bits(((9, 3), (24, 6), (37, 4), (27, 14), (1, 12)), (WHT,))


def coati(p):
    p.ell((-8, -10, 14, 8), GRN); p.ell((22, -12, 56, 5), GRN); p.rect((0, 38, 47, 47), DBRN); p.rect((0, 37, 47, 38), LGRN)
    leaf(p, 0, 34, 11, -14, GRN, LGRN); leaf(p, 47, 36, -5, -16, GRN, LGRN); leaf(p, 2, 37, -4, -14, GRN)
    path = [(37, 28), (41, 24), (42, 18), (40, 12), (36, 8)]
    thick(p, path, TAN, 5)                                                 # the ringed tail held high
    for (x, y), (a, b) in (((39, 26), (43, 28)), ((39, 21), (44, 22)), ((39, 16), (44, 15)), ((36, 11), (40, 7))): p.line([(x, y), (a, b)], DBRN, 3)
    p.ell((14, 19, 40, 34), RUST); p.poly([(14, 22), (22, 18), (22, 33), (16, 34)], RUST)
    for x in (16, 21, 31, 36): p.rect((x, 30, x + 3, 38), RUST); p.rect((x - 1, 38, x + 3, 39), INK)
    p.poly([(18, 32), (32, 31), (30, 34), (20, 34)], TAN)
    p.circle(14, 20, 6, RUST); p.poly([(11, 15), (0, 23), (1, 27), (13, 26)], TAN); p.poly([(0, 21), (4, 20), (3, 26), (0, 26)], INK)
    p.poly([(9, 17), (14, 18), (12, 22), (6, 21)], DBRN); p.rect((10, 18, 11, 19), WHT); p.dot(10, 19, INK); p.rect((10, 16, 12, 16), WHT)
    p.ell((15, 11, 20, 16), WHT); p.ell((16, 12, 19, 16), DBRN)
    p.ell((4, 40, 9, 45), RED); p.ell((10, 41, 15, 46), ORG); p.rect((6, 39, 6, 40), GRN)   # fallen fruit


def marmot(p):
    b = Both(p)
    p.poly([(-6, 30), (10, 8), (26, 30)], LPURP); p.poly([(20, 30), (39, 5), (56, 30)], LPURP); p.poly([(6, 14), (10, 8), (14, 14), (10, 16)], WHT); p.poly([(34, 11), (39, 5), (44, 12), (39, 15)], WHT)
    hills(p, 31, LGRN, ((4, 16, 4), (44, 16, 5)))
    p.poly([(4, 48), (8, 39), (18, 36), (32, 36), (41, 40), (45, 48)], GREY); p.poly([(6, 42), (12, 38), (12, 45), (8, 46)], LPURP); p.poly([(36, 40), (41, 42), (38, 46)], LPURP)
    p.ell((10, 18, 37, 43), BRN); p.ell((15, 21, 32, 42), TAN); b.ell((3, 38, 11, 43), DBRN)
    p.ell((12, 5, 35, 25), BRN); b.ell((9, 5, 13, 10), DBRN)
    p.ell((16, 14, 31, 25), CREAM); p.ell((20, 13, 27, 17), INK); p.rect((22, 19, 25, 22), WHT); p.rect((22, 18, 25, 18), DBRN)
    b.ell((5, 9, 8, 13), INK); p.dots([(29, 10), (17, 10)], WHT)
    b.poly([(12, 24), (14, 29), (6, 32), (4, 29), (9, 27)], DBRN)          # paws on its belly
    for x, y, c in ((3, 38, WHT), (43, 36, YEL), (3, 45, YEL), (46, 44, WHT)): p.daisy(x, y, c, ORG)


# ---- birds ----
def emu(p):
    p.ell((29, 4, 45, 9), WHT); p.ell((-6, 18, 9, 22), WHT); p.rect((0, 34, 47, 47), ORG); p.poly([(24, 34), (30, 27), (47, 25), (47, 34)], RUST); p.bits(((3, 40), (43, 42), (8, 45), (33, 45)), (RUST,))
    for x in (2, 41): p.poly([(x, 36), (x - 2, 28), (x + 1, 32), (x + 3, 26), (x + 4, 32), (x + 7, 29), (x + 5, 36)], OLIVE)
    p.line([(24, 34), (22, 40), (23, 46)], DGREY, 2); p.line([(31, 34), (32, 40), (30, 46)], DGREY, 2)
    for x, y in ((23, 46), (30, 46)): p.line([(x - 5, y), (x + 1, y)], DGREY, 2)
    p.ell((14, 16, 42, 38), BRN); p.poly([(34, 20), (46, 32), (42, 38), (34, 37)], BRN)   # a haystack of feathers
    for k, (x, y) in enumerate(((19, 21), (24, 19), (29, 19), (34, 22), (20, 27), (26, 26), (32, 27), (38, 28), (23, 32), (29, 33), (35, 33), (40, 34))): p.line([(x, y), (x + 3, y + 5)], DBRN if k % 2 else TAN, 2)
    p.poly([(16, 26), (13, 10), (18, 9), (24, 20)], DBRN); p.poly([(13, 11), (17, 11), (20, 20), (15, 21)], BLUE)
    p.ell((9, 2, 20, 13), INK); p.poly([(11, 6), (2, 9), (2, 11), (11, 11)], DGREY); p.ell((10, 6, 16, 11), BLUE); p.rect((12, 7, 13, 8), YEL); p.dot(12, 7, INK)
    for x, y in ((13, 0), (17, 0), (20, 2)): p.line([(15, 4), (x, y)], INK)


def macaw(p):
    p.ell((34, -10, 58, 14), GRN); leaf(p, 0, 26, 12, -4, GRN); p.ell((-12, 34, 10, 60), GRN); leaf(p, 47, 47, -10, -14, GRN, LGRN)
    p.rect((0, 32, 47, 35), BRN); p.rect((0, 35, 47, 35), DBRN)            # its branch
    p.poly([(25, 28), (33, 28), (40, 47), (33, 47)], BLUE); p.poly([(28, 30), (30, 30), (36, 47), (34, 47)], GOLD)
    p.ell((13, 11, 32, 36), GOLD); p.poly([(20, 12), (31, 14), (36, 26), (34, 38), (24, 28)], BLUE)
    p.line([(26, 20), (32, 28)], NAVY); p.line([(25, 24), (32, 33)], NAVY); p.line([(29, 17), (34, 26)], NAVY)
    p.circle(19, 11, 9, BLUE); p.chord((10, 2, 28, 20), 200, 290, GRN); p.ell((10, 7, 20, 17), WHT)
    p.ell((3, 6, 12, 16), INK); p.poly([(4, 10), (8, 14), (7, 20), (5, 21), (3, 16)], INK); p.rect((9, 16, 13, 18), INK); p.rect((15, 9, 17, 11), YEL); p.rect((15, 10, 16, 11), INK)
    p.dots([(13, 13), (15, 13), (17, 13), (14, 15), (16, 15)], INK); p.line([(12, 18), (18, 17)], INK, 2)
    for x in (18, 23): p.rect((x, 31, x + 2, 34), DGREY)


def budgie(p):
    b = Both(p)
    for x in (3, 11, 36, 44): p.rect((x, 0, x, 47), WHT)                   # the cage
    p.rect((0, 40, 47, 42), TAN); p.arc((2, -22, 45, 41), 0, 180, GOLD, 2)  # its swing
    p.poly([(20, 38), (27, 38), (25, 48), (22, 48)], BLUE)
    p.ell((11, 14, 36, 43), LGRN); b.poly([(8, 20), (13, 24), (12, 36), (7, 40), (9, 30)], INK)
    for y in (25, 29, 33): b.line([(9, y), (12, y + 1)], YEL)
    p.ell((13, 3, 34, 25), YEL)
    b.line([(2, 4), (7, 6)], INK); b.line([(7, 9), (9, 11)], INK); b.line([(9, 14), (10, 15)], INK)
    b.ell((3, 8, 6, 12), INK); p.dots([(27, 9), (18, 9), (28, 9), (19, 9)], WHT)
    p.ell((21, 12, 26, 15), BLUE); p.poly([(21, 14), (26, 14), (24, 20), (23, 20)], ORG)
    b.rect((1, 21, 2, 22), INK); b.rect((5, 20, 6, 21), INK); b.ell((6, 15, 9, 18), BLUE)   # throat spots and cheeks
    b.rect((2, 39, 5, 42), GREY); b.rect((3, 39, 3, 42), INK)


def kookaburra(p):
    leaf(p, 47, 4, -5, 17, TEAL, LGRN); leaf(p, 36, -2, 3, 15, TEAL, LGRN); leaf(p, 2, 43, 14, 3, TEAL); leaf(p, 5, 24, -2, 14, TEAL, LGRN)
    p.poly([(0, 38), (47, 33), (47, 38), (0, 43)], RUST); p.line([(0, 43), (47, 38)], DBRN)
    p.poly([(32, 28), (44, 38), (47, 46), (40, 46), (29, 34)], RUST); p.line([(37, 37), (42, 34)], INK, 2); p.line([(40, 42), (46, 39)], INK, 2)
    p.ell((13, 14, 37, 38), CREAM); p.poly([(20, 18), (32, 17), (39, 28), (38, 35), (28, 31)], BRN)
    for x, y in ((25, 21), (30, 21), (29, 25), (34, 25)): p.rect((x, y, x + 2, y + 1), BLUE)
    p.ell((9, 4, 32, 22), CREAM); p.poly([(13, 6), (22, 2), (30, 6), (24, 8)], BRN); p.poly([(12, 11), (31, 10), (33, 14), (24, 15)], BRN)   # crown and the band through the eye
    p.poly([(14, 10), (0, 13), (0, 15), (14, 16)], INK); p.poly([(1, 16), (14, 16), (13, 19)], ROSE); eye(p, 17, 11)
    for x in (21, 27): p.rect((x, 35, x + 2, 38), GREY)


def vulture(p):
    p.circle(37, 11, 7, YEL); p.poly([(0, 47), (0, 41), (14, 38), (30, 42), (47, 38), (47, 47)], RUST)
    p.poly([(20, 48), (22, 36), (20, 33), (4, 30), (3, 27), (20, 30), (24, 32), (32, 30), (45, 24), (46, 27), (34, 34), (28, 36), (29, 48)], DBRN); p.line([(8, 28), (6, 22)], DBRN, 2); p.line([(40, 27), (43, 20)], DBRN, 2)   # a bare tree
    p.poly([(18, 12), (34, 14), (38, 26), (34, 38), (24, 34), (14, 34), (12, 20)], BRN)
    p.poly([(24, 14), (36, 16), (39, 28), (36, 41), (29, 34)], INK); p.line([(28, 19), (34, 27)], GREY); p.line([(27, 24), (33, 33)], GREY); p.line([(32, 18), (36, 24)], GREY)
    p.poly([(13, 21), (17, 20), (20, 31), (15, 32)], TAN)
    for x, y in ((14, 17), (18, 16), (22, 14), (26, 13), (12, 20), (17, 19)): p.circle(x, y, 3, WHT)      # the ruff
    p.poly([(12, 18), (10, 8), (15, 6), (20, 15)], ROSE); p.ell((6, 3, 16, 12), ROSE); p.poly([(8, 5), (2, 7), (1, 13), (4, 11), (9, 10)], INK); p.rect((10, 6, 11, 7), INK); p.dot(10, 6, WHT)
    for x in (18, 23): p.rect((x, 32, x + 2, 34), GREY)


def barn_owl(p):
    b = Both(p)
    p.rect((3, 0, 3, 47), DBRN); p.rect((44, 0, 44, 47), DBRN)             # the barn's boards and its window
    p.rect((7, 0, 40, 41), TAN); p.rect((10, 0, 37, 38), NAVY); p.bits(((12, 4), (34, 3), (12, 26)), (YEL,)); p.rect((4, 39, 43, 42), TAN); p.rect((4, 42, 43, 42), DBRN)
    p.ell((11, 9, 36, 46), GOLD); p.ell((16, 20, 31, 46), WHT); p.rect((4, 43, 43, 47), RUST)
    p.rect((4, 40, 43, 42), TAN); p.rect((4, 42, 43, 42), DBRN)
    b.ell((-2, 3, 13, 20), GOLD); b.ell((-1, 5, 11, 19), WHT); p.poly([(13, 13), (34, 13), (25, 25), (22, 25)], WHT); p.poly([(20, 2), (27, 2), (24, 9), (23, 9)], GOLD)   # the heart of its face
    b.ell((3, 10, 7, 14), INK); p.dots([(28, 11), (18, 11)], WHT); p.poly([(22, 14), (25, 14), (24, 20), (23, 20)], ROSE)
    for x, y in ((2, 27), (5, 30), (1, 33), (4, 36)): b.rect((x, y, x, y), BRN)
    for x, y in ((10, 22), (11, 27), (10, 32), (9, 37)): b.rect((x, y, x + 1, y + 1), BRN)
    b.rect((2, 39, 5, 41), GREY)


def pheasant(p):
    p.rect((0, 34, 47, 47), GRN); p.ell((14, 26, 60, 44), LGRN); p.rect((0, 38, 47, 47), GRN)
    for x in (3, 8, 41, 45): p.rect((x, 34, x, 47), GOLD); p.ell((x - 1, 28, x + 1, 35), GOLD)
    p.poly([(28, 22), (47, 8), (47, 12), (33, 31)], TAN)                   # a very long tail
    for x, y in ((34, 20), (38, 17), (42, 14), (46, 11)): p.line([(x, y - 2), (x + 1, y + 3)], DBRN, 2)
    p.line([(20, 34), (19, 43)], GREY, 2); p.line([(27, 34), (28, 43)], GREY, 2); p.line([(15, 43), (20, 43)], GREY, 2); p.line([(24, 43), (29, 43)], GREY, 2)
    p.ell((11, 17, 35, 36), RUST); p.poly([(20, 21), (32, 20), (35, 28), (26, 31)], TAN)
    for x, y in ((14, 25), (17, 29), (22, 32), (15, 32), (28, 33), (12, 28)): p.rect((x, y, x + 1, y + 1), DBRN)
    for x, y in ((23, 23), (27, 23), (25, 26), (30, 25)): p.rect((x, y, x + 1, y), WHT)
    p.poly([(11, 24), (10, 9), (18, 9), (22, 20)], TEAL); p.poly([(10, 17), (19, 14), (20, 17), (11, 21)], WHT)   # green neck, white ring
    p.ell((8, 4, 19, 14), TEAL); p.ell((9, 6, 15, 13), RED); p.poly([(9, 8), (4, 10), (9, 12)], GOLD); p.rect((12, 8, 13, 9), WHT); p.dot(12, 9, INK); p.line([(17, 5), (21, 2)], TEAL, 2)


def mallard(p):
    p.rect((0, 0, 47, 17), SKY); p.ell((26, 3, 42, 8), WHT); p.ell((-6, 11, 20, 24), LGRN); p.ell((22, 12, 60, 24), LGRN); p.rect((0, 18, 47, 47), BLUE)
    for x in (38, 42, 46): p.rect((x, 6, x, 30), DGRN); p.rect((x - 1, 7, x + 1, 13), RUST)
    waves(p, ((2, 22), (36, 41), (4, 41), (20, 44), (41, 35), (0, 34)), SKY)
    p.poly([(35, 23), (45, 20), (42, 30), (34, 31)], WHT); p.poly([(36, 21), (41, 17), (41, 23), (36, 26)], INK)
    p.ell((8, 20, 39, 40), LGREY); p.poly([(20, 22), (36, 22), (40, 28), (30, 34), (20, 32)], GREY); p.poly([(27, 29), (35, 27), (34, 31), (29, 33)], WHT); p.poly([(28, 30), (34, 28), (33, 30), (30, 32)], PURP)
    p.ell((8, 21, 21, 39), RUST); p.poly([(8, 24), (9, 12), (19, 12), (20, 24)], DGRN); p.poly([(8, 21), (20, 20), (20, 22), (8, 23)], WHT)   # chestnut breast, white ring
    p.circle(14, 10, 8, DGRN); p.poly([(9, 9), (1, 13), (1, 16), (10, 15)], GOLD); eye(p, 11, 7); p.line([(16, 5), (20, 10)], LGRN, 2)
    p.rect((7, 37, 40, 41), BLUE); p.rect((9, 37, 37, 37), SKY)


# ---- reptiles and the salamander ----
def cobra(p):
    b = Both(p)
    p.circle(39, 8, 5, YEL); p.rect((0, 36, 47, 47), TAN); p.ell((-10, 30, 14, 44), RUST); p.ell((36, 32, 58, 46), RUST)
    p.ell((6, 33, 41, 47), OLIVE); p.arc((6, 33, 41, 47), 0, 180, DGRN, 2); p.ell((13, 33, 34, 42), DGRN); p.ell((15, 32, 32, 40), OLIVE)
    p.rect((18, 24, 29, 38), OLIVE)
    p.poly([(18, 34), (8, 24), (6, 15), (12, 7), (35, 7), (41, 15), (39, 24), (29, 34)], DGRN); p.poly([(19, 33), (10, 23), (9, 15), (14, 9), (33, 9), (38, 15), (37, 23), (28, 33)], OLIVE)   # the hood
    p.poly([(19, 14), (28, 14), (29, 38), (18, 38)], CREAM)
    for y in range(17, 38, 4): p.rect((18, y, 29, y), GOLD)
    b.ell((7, 14, 12, 21), INK); b.ell((9, 16, 11, 19), CREAM)             # the marks on it
    p.ell((14, 1, 33, 15), OLIVE); p.ell((17, 8, 30, 15), CREAM); b.ell((4, 4, 7, 8), RED); b.rect((5, 5, 5, 8), INK); b.rect((1, 9, 1, 9), INK)
    p.line([(18, 12), (29, 12)], INK); p.rect((23, 13, 24, 17), RED); p.dots([(22, 18), (25, 18), (21, 19), (26, 19)], RED)


def iguana(p):
    p.ell((26, -6, 52, 12), DGRN); p.ell((-10, -8, 10, 8), DGRN)
    p.poly([(0, 36), (47, 31), (47, 38), (0, 44)], BRN); p.line([(0, 44), (47, 38)], DBRN, 2); p.rect((0, 46, 47, 47), DGRN)
    thick(p, [(35, 27), (41, 29), (44, 34), (44, 46)], GRN, 4)             # the ringed tail hangs down
    for y in (33, 37, 41, 45): p.rect((43, y, 46, y + 1), YEL)
    p.ell((13, 18, 40, 34), GRN)
    for x, y in ((14, 13), (18, 15), (22, 17), (26, 18), (30, 19), (34, 21)): p.poly([(x, y + 3), (x + 2, y - 5), (x + 3, y - 5), (x + 4, y + 3)], ORG)   # the crest of spines
    p.poly([(12, 14), (20, 15), (24, 24), (20, 32), (13, 28)], GRN)
    p.ell((3, 9, 19, 22), GRN); p.poly([(7, 21), (15, 20), (14, 32), (9, 27)], LGRN); p.line([(4, 18), (12, 18)], DGRN)   # and its dewlap
    p.circle(14, 18, 2, LGRN); p.rect((8, 11, 10, 13), YEL); p.rect((8, 12, 9, 13), INK); p.dot(4, 14, INK)
    p.poly([(20, 28), (25, 27), (22, 36), (18, 38), (17, 36)], GRN); p.poly([(31, 28), (37, 28), (35, 34), (30, 36)], GRN); p.line([(14, 38), (20, 37)], GRN, 2); p.line([(27, 36), (33, 35)], GRN, 2)
    for x, y in ((24, 21), (29, 21), (34, 23), (27, 25), (32, 27), (21, 24)): p.rect((x, y, x + 1, y + 1), LGRN)


def fire_salamander(p):
    p.poly([(0, 26), (12, 30), (26, 40), (30, 48), (0, 48)], RUST); p.poly([(22, 0), (48, 0), (48, 22), (38, 14), (28, 12)], LGRN)   # a leafy bank, moss
    leaf(p, 46, 2, -15, 6, GRN); leaf(p, 2, 34, 13, 7, ORG, BRN); leaf(p, 5, 46, 14, -2, ORG, BRN); p.bits(((3, 21), (43, 33), (45, 44), (41, 17)), (GRN,))
    for pts in ([(16, 14), (22, 8), (27, 9)], [(12, 21), (5, 23), (3, 28)], [(33, 27), (39, 22), (44, 24)], [(26, 31), (21, 36), (23, 41)]): p.line(pts, INK, 3)
    for x, y in ((27, 9), (3, 28), (44, 24), (23, 41)): p.circle(x, y, 1, INK)
    thick(p, [(10, 11), (14, 17), (20, 22), (27, 26), (33, 31)], INK, 11); thick(p, [(33, 31), (37, 37), (36, 42), (32, 47)], INK, 6)   # it walks into the picture
    p.ell((2, 2, 16, 15), INK); p.rect((0, 0, 12, 4), DGRN); p.ell((2, 2, 16, 15), INK)
    for x, y, w, h in ((4, 8, 3, 3), (11, 3, 3, 3), (13, 13, 4, 3), (10, 17, 2, 2), (18, 17, 4, 4), (17, 24, 3, 2), (24, 22, 4, 3), (24, 28, 4, 3), (31, 26, 3, 4), (31, 34, 4, 3), (36, 38, 3, 3), (32, 43, 3, 3), (22, 9, 2, 1), (5, 23, 2, 1), (39, 22, 2, 1), (21, 36, 2, 2)):
        p.rect((x, y, x + w - 1, y + h - 1), YEL)
    p.rect((4, 4, 5, 5), WHT); p.rect((12, 9, 13, 10), WHT); p.dot(4, 5, RED); p.dot(12, 10, RED)


BACK = {'dalmatian': SKY, 'husky': SKY, 'dachshund': CREAM, 'pug': SKY, 'kangal': SKY, 'siamese-cat': PURP, 'van-cat': LBLUE, 'alpaca': SKY,
        'highland-cow': SKY, 'ibex': SKY, 'puma': PURP, 'serval': SKY, 'wolverine': LBLUE, 'coati': SKY, 'marmot': SKY, 'emu': SKY, 'macaw': LBLUE,
        'budgie': LBLUE, 'kookaburra': LBLUE, 'vulture': CORAL, 'barn-owl': RUST, 'pheasant': LBLUE, 'mallard': SKY, 'cobra': SKY, 'iguana': LBLUE,
        'fire-salamander': DGRN}
DRAW = {k: globals()[k.replace('-', '_')] for k in ORDER}


def main(out):
    os.makedirs(out, exist_ok=True)
    bad = []
    for key in ORDER:
        p = Pic(BACK[key])
        DRAW[key](p)
        bad += [f'{key}: {a} and {b} are too close' for a, b in close_pairs(p.im)]
        p.im.save(os.path.join(out, f'{key}.png'))
    if bad: sys.exit('\n'.join(bad))
    print(f'{len(ORDER)} pictures in {out}')


if __name__ == '__main__': main(sys.argv[1] if len(sys.argv) > 1 else 'LevelSources/animals')

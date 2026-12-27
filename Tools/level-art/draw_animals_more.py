"""Draws forty-eight more animals of the Animals theme (LevelSources/animals), one pixel per cube.

Twenty-one birds of towns, gardens, fields and shores, the weasel, the marten, the mole and the carp, and twenty-three
insects, spiders and other small creatures, each on a 48 x 48 board in the place where it is met: the gull on its post,
the stork on the chimney, the jay with an acorn, the silverfish on the bathroom tiles, the flea in the fur.

All of them are this project's own: drawn from simple shapes only (no outside artwork); the theme places every animal by
its measured difficulty, not in this order. The theme's Bumblebee in Stripes and Leaf Insect Wing Veins are other
pictures of a bumblebee and a leaf insect, its Star-Nosed Mole and Mole Cricket other animals.

Colours too close together merge into one when a picture is made into a level, so the script stops if any two colours
of a picture are nearer than MIN_DISTANCE (RGB). The drawing tools are the Birthday and Mother's Day themes'.

    python3 Tools/level-art/draw_animals_more.py LevelSources/animals

Needs Pillow.
"""
import math, os, sys

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from draw_mothers_day import Pic, CREAM, CORAL, close_pairs
from draw_birthday import (RED, DRED, PINK, GOLD, YEL, GRN, DGRN, LGRN, BRN, DBRN, TAN, SKY, BLUE, NAVY, LBLUE, PURP, LPURP, TEAL,
                           GREY, DGREY, LGREY, INK, WHT, ORG)

RUST, ROSE, OLIVE = '#b5502a', '#dba7a0', '#8f8a3a'
NAMES = {'seagull': 'Seagull', 'sparrow': 'Sparrow', 'magpie': 'Magpie', 'turtle-dove': 'Turtle Dove', 'swallow': 'Swallow', 'stork': 'Stork',
         'cormorant': 'Cormorant', 'starling': 'Starling', 'great-tit': 'Great Tit', 'finch': 'Finch', 'robin': 'Robin', 'weasel': 'Weasel',
         'marten': 'Marten', 'mole': 'Mole', 'carp': 'Carp', 'jay': 'Jay', 'jackdaw': 'Jackdaw', 'heron': 'Heron', 'coot': 'Coot',
         'hoopoe': 'Hoopoe', 'bee-eater': 'Bee-Eater', 'wagtail': 'Wagtail', 'nightingale': 'Nightingale', 'kestrel': 'Kestrel',
         'wasp': 'Wasp', 'hornet': 'Hornet', 'bumblebee': 'Bumblebee', 'silverfish': 'Silverfish', 'rhinoceros-beetle': 'Rhinoceros Beetle',
         'bedbug': 'Bedbug', 'horsefly': 'Horsefly', 'fruit-fly': 'Fruit Fly', 'flea': 'Flea', 'louse': 'Louse', 'tick': 'Tick',
         'termite': 'Termite', 'cicada': 'Cicada', 'cockchafer': 'Cockchafer', 'pill-bug': 'Pill Bug', 'aphid': 'Aphid',
         'stink-bug': 'Stink Bug', 'stick-insect': 'Stick Insect', 'leaf-insect': 'Leaf Insect', 'tarantula': 'Tarantula',
         'black-widow': 'Black Widow', 'water-strider': 'Water Strider', 'earwig': 'Earwig', 'centipede': 'Centipede'}
ORDER = list(NAMES)


def eye(p, x, y, c=INK, glint=WHT): p.rect((x, y, x + 1, y + 1), c); p.dot(x, y, glint)
def both(p, f):                                                            # the same on the left and mirrored on the right
    for s in (-1, 1): f(lambda x: 24 + s * x if s > 0 else 23 - x, s)
def waves(p, pts, c=WHT):
    for x, y in pts: p.rect((x, y, x + 4, y), c)
def leaf(p, x, y, dx, dy, c, vein=None):                                   # a pointed leaf from (x, y) towards (dx, dy)
    nx, ny = -dy / 3, dx / 3
    p.poly([(x, y), (x + dx * .45 + nx, y + dy * .45 + ny), (x + dx, y + dy), (x + dx * .45 - nx, y + dy * .45 - ny)], c)
    if vein: p.line([(x, y), (x + dx * .8, y + dy * .8)], vein)


# ---- birds ----
def seagull(p):
    p.rect((0, 35, 47, 47), BLUE); waves(p, ((2, 38), (36, 37), (41, 43), (8, 44), (0, 41)))
    p.rect((19, 38, 31, 47), BRN); p.rect((19, 38, 31, 39), TAN)           # its post
    p.poly([(9, 21), (1, 26), (1, 29), (12, 30)], INK)                     # the wing tips
    p.ell((8, 16, 37, 34), WHT); p.poly([(28, 20), (29, 10), (39, 12), (37, 27)], WHT)
    p.circle(34, 11, 6, WHT)
    p.poly([(5, 24), (14, 18), (28, 18), (29, 24), (22, 29), (10, 28)], GREY)
    p.poly([(39, 10), (46, 12), (46, 15), (39, 14)], GOLD); p.rect((44, 14, 45, 15), RED)
    eye(p, 35, 9)
    for x in (22, 28): p.rect((x, 34, x + 1, 37), ORG)


def sparrow(p):
    p.rect((0, 38, 47, 42), BRN); p.rect((0, 38, 47, 38), TAN); p.rect((4, 43, 9, 47), BRN); p.rect((38, 43, 43, 47), BRN)   # a fence
    p.poly([(12, 28), (1, 36), (4, 39), (16, 34)], DBRN)                   # the tail
    p.ell((9, 14, 35, 37), CREAM)
    p.poly([(9, 27), (13, 17), (26, 15), (27, 25), (18, 32), (8, 33)], BRN)
    for a, b in (((12, 22), (17, 19)), ((13, 26), (21, 21)), ((14, 30), (23, 25))): p.line([a, b], DBRN, 2)
    p.line([(17, 31), (26, 24)], WHT, 1)
    p.circle(31, 14, 8, LGREY); p.chord((23, 5, 39, 21), 180, 360, BRN); p.rect((26, 8, 36, 11), GREY)   # grey crown, brown sides
    p.poly([(31, 18), (39, 16), (37, 25), (30, 25)], INK)                  # the black bib
    p.poly([(38, 12), (44, 15), (38, 17)], INK); eye(p, 34, 12)
    for x in (20, 27): p.rect((x, 36, x + 1, 38), DBRN)


def magpie(p):
    p.rect((0, 38, 47, 47), GRN); p.bits(((4, 42), (18, 44), (33, 41), (42, 44)), (LGRN,))
    p.poly([(18, 25), (0, 34), (2, 38), (20, 32)], TEAL); p.line([(1, 36), (18, 29)], NAVY, 2)   # the long tail
    p.ell((13, 15, 34, 34), WHT)
    p.poly([(13, 27), (17, 18), (28, 17), (24, 26), (14, 31)], NAVY); p.poly([(14, 24), (22, 19), (22, 23)], WHT)
    p.poly([(23, 17), (30, 8), (38, 14), (33, 26), (27, 23)], INK); p.circle(32, 11, 6, INK)
    p.poly([(37, 9), (45, 11), (37, 14)], INK); eye(p, 33, 9, WHT, INK)
    p.circle(43, 16, 3, GOLD); p.circle(43, 16, 1, SKY)                    # a ring it has found
    for x in (21, 27): p.rect((x, 33, x + 1, 38), INK)


def turtle_dove(p):
    p.rect((0, 37, 47, 39), DGREY)
    for x in range(3, 48, 10): p.rect((x, 40, x + 1, 47), DGREY)           # a balcony rail
    p.poly([(12, 27), (0, 35), (3, 38), (17, 34)], LGREY); p.poly([(6, 31), (0, 35), (3, 38), (9, 35)], WHT)
    p.ell((8, 16, 36, 36), ROSE); p.poly([(26, 20), (28, 9), (37, 11), (36, 27)], ROSE); p.circle(32, 10, 5, ROSE)
    p.poly([(7, 28), (12, 19), (26, 18), (26, 26), (17, 33), (6, 33)], TAN)
    for x, y in ((13, 24), (18, 22), (17, 28), (22, 26)): p.rect((x, y, x + 2, y + 1), BRN)
    p.line([(26, 16), (31, 19)], WHT, 3); p.line([(26, 17), (31, 20)], INK, 2)                    # the collar
    p.poly([(37, 9), (42, 12), (37, 12)], DGREY); eye(p, 33, 8, DRED)
    for x in (20, 27): p.rect((x, 35, x + 1, 37), RED)


def swallow(p):
    for x, y, w in ((1, 8, 10), (34, 40, 13), (2, 42, 8)): p.rrect((x, y, x + w, y + 3), 2, WHT)
    p.poly([(22, 26), (6, 36), (1, 46), (13, 38), (24, 31)], NAVY); p.poly([(22, 28), (12, 40), (12, 47), (19, 39), (27, 31)], NAVY)   # the fork
    p.poly([(24, 22), (10, 14), (0, 19), (8, 23), (18, 30)], NAVY); p.poly([(27, 19), (24, 6), (33, 0), (33, 10), (35, 23)], NAVY)     # the wings
    p.line([(8, 19), (20, 24)], BLUE, 2); p.line([(30, 6), (30, 18)], BLUE, 2)
    p.poly([(19, 27), (30, 15), (38, 14), (38, 22), (26, 33)], NAVY); p.poly([(24, 31), (36, 19), (38, 23), (28, 34)], CREAM)
    p.circle(38, 16, 5, NAVY); p.poly([(37, 18), (43, 17), (41, 23), (36, 23)], RED); p.poly([(42, 13), (47, 16), (42, 17)], INK)
    p.rect((38, 13, 39, 14), WHT); p.dot(39, 14, INK)


def stork(p):
    p.rect((11, 40, 36, 47), CORAL); p.rect((11, 43, 36, 43), CREAM); p.rect((23, 40, 24, 42), CREAM); p.rect((17, 44, 18, 47), CREAM); p.rect((30, 44, 31, 47), CREAM)
    p.poly([(5, 33), (42, 33), (38, 41), (9, 41)], BRN)                    # the nest on the chimney
    for x in range(6, 40, 6): p.line([(x, 34), (x + 5, 39)], TAN)
    for x in (19, 25): p.rect((x, 26, x + 1, 33), RED)
    p.ell((8, 12, 31, 27), WHT); p.poly([(4, 21), (20, 17), (22, 22), (12, 27), (3, 26)], INK)
    p.poly([(24, 16), (28, 5), (33, 5), (33, 12), (29, 22)], WHT); p.circle(32, 6, 4, WHT)
    p.poly([(35, 4), (47, 11), (46, 13), (34, 8)], RED); eye(p, 32, 4)
    p.poly([(41, 33), (43, 27), (45, 33)], BRN)


def cormorant(p):
    p.rect((0, 32, 47, 47), TEAL); waves(p, ((1, 36), (40, 35), (3, 43), (42, 42)))
    p.poly([(12, 47), (16, 37), (32, 36), (37, 47)], GREY); p.poly([(16, 37), (32, 36), (33, 39), (15, 40)], LGREY)      # a rock
    both(p, lambda m, s: (p.poly([(m(4), 17), (m(14), 11), (m(23), 14), (m(22), 31), (m(18), 25), (m(16), 32), (m(12), 26), (m(9), 31), (m(4), 26)], INK),
                          p.line([(m(6), 19), (m(14), 14), (m(21), 16)], DGREY, 2)))                  # the wings hung out to dry
    p.ell((17, 14, 30, 37), INK); p.poly([(21, 17), (21, 6), (27, 6), (28, 18)], INK); p.circle(25, 6, 4, INK)
    p.rect((26, 5, 29, 9), GOLD); p.poly([(29, 5), (37, 6), (38, 9), (36, 8), (29, 8)], TAN); eye(p, 25, 4, TEAL)
    p.ell((21, 20, 26, 33), DGREY)
    for x in (20, 26): p.rect((x, 36, x + 2, 37), GOLD)


def starling(p):
    p.rect((0, 37, 47, 47), LGRN); p.bits(((3, 41), (15, 44), (30, 43), (43, 40)), (GRN,))
    p.poly([(12, 25), (2, 32), (5, 36), (17, 32)], INK)
    p.ell((9, 14, 34, 35), INK); p.circle(32, 13, 7, INK); p.poly([(24, 14), (38, 15), (35, 26), (26, 25)], PURP)
    p.poly([(8, 27), (13, 18), (24, 17), (23, 26), (14, 32)], TEAL)
    for x, y in ((12, 24), (16, 21), (20, 19), (15, 27), (19, 24), (27, 20), (31, 21), (29, 24), (24, 29), (28, 28), (20, 32), (25, 33)): p.dot(x, y, CREAM); p.dot(x + 1, y, CREAM)
    p.poly([(37, 11), (46, 15), (37, 16)], GOLD); eye(p, 33, 11, WHT, INK)
    p.line([(45, 15), (46, 20), (43, 22), (45, 26)], CORAL, 2)             # a worm
    for x in (19, 26): p.rect((x, 34, x + 1, 38), CORAL)


def great_tit(p):
    p.rect((0, 38, 47, 42), BRN); p.rect((0, 38, 47, 38), TAN); leaf(p, 7, 38, -6, -12, GRN); leaf(p, 41, 38, 6, -13, GRN); leaf(p, 5, 42, 9, 5, GRN)
    p.ell((9, 15, 38, 41), GRN); p.ell((13, 16, 34, 41), YEL)
    both(p, lambda m, s: p.poly([(m(11), 23), (m(15), 26), (m(14), 37), (m(10), 32)], BLUE))
    p.ell((13, 3, 34, 24), INK); p.poly([(13, 15), (20, 16), (19, 22), (15, 21)], WHT); p.poly([(34, 15), (27, 16), (28, 22), (32, 21)], WHT)
    p.rect((21, 20, 26, 38), INK)                                          # the black tie
    p.poly([(21, 13), (26, 13), (24, 17), (23, 17)], GREY); eye(p, 17, 10, WHT, INK); eye(p, 29, 10, WHT, INK)
    for x in (18, 28): p.rect((x, 38, x + 1, 40), GREY)


def finch(p):
    p.line([(0, 41), (20, 37), (47, 38)], BRN, 4); p.line([(38, 38), (45, 27)], BRN, 2)
    for x, y in ((6, 38), (43, 41), (44, 26), (36, 43), (14, 44)): p.daisy(x, y, WHT, GOLD)
    p.poly([(13, 27), (1, 33), (3, 37), (17, 33)], INK); p.line([(3, 34), (13, 30)], WHT)
    p.ell((9, 14, 34, 37), CORAL); p.poly([(9, 26), (14, 17), (26, 16), (25, 27), (15, 33)], INK)
    p.line([(12, 24), (24, 20)], WHT, 2); p.line([(13, 29), (23, 25)], WHT, 2)
    p.circle(30, 13, 7, CORAL); p.poly([(22, 15), (24, 7), (31, 5), (36, 9), (28, 11), (27, 18)], GREY)
    p.poly([(36, 11), (43, 10), (37, 13)], DGREY); p.poly([(36, 14), (41, 17), (36, 16)], DGREY); eye(p, 32, 11)
    for x in (19, 25): p.rect((x, 35, x + 1, 38), BRN)


def robin(p):
    p.rect((0, 40, 47, 47), WHT); p.rrect((3, 33, 44, 43), 4, BRN); p.rrect((3, 33, 44, 36), 2, WHT); p.ell((38, 35, 44, 43), TAN)   # a snowy log
    p.bits(((3, 5), (13, 9), (42, 4), (44, 20), (2, 20), (40, 29), (6, 28)), (WHT,))
    p.poly([(13, 24), (3, 28), (5, 32), (17, 31)], DBRN)
    p.ell((10, 11, 35, 34), CREAM); p.poly([(10, 25), (14, 15), (26, 12), (22, 26), (15, 31)], BRN)
    p.circle(29, 12, 8, BRN); p.poly([(26, 9), (36, 10), (37, 18), (34, 26), (24, 25), (23, 16)], ORG)
    p.poly([(36, 11), (42, 13), (36, 15)], INK); eye(p, 31, 9)
    for x in (20, 26): p.rect((x, 32, x + 1, 35), DBRN)


# ---- mammals and the carp ----
def weasel(p):
    p.rect((0, 35, 47, 47), GRN); p.bits(((2, 38), (40, 44), (44, 38), (5, 44)), (LGRN,))
    p.ell((1, 28, 20, 46), GREY); p.ell((29, 32, 46, 47), GREY); p.ell((4, 30, 13, 36), LGREY); p.ell((34, 34, 42, 38), LGREY)       # stones
    p.poly([(29, 38), (38, 27), (42, 18), (45, 20), (42, 31), (33, 43)], RUST); p.poly([(41, 21), (42, 16), (46, 17), (45, 23)], INK)
    p.rrect((15, 14, 31, 46), 8, RUST); p.rrect((19, 17, 27, 46), 4, CREAM)          # standing up tall
    p.circle(15, 7, 3, RUST); p.circle(31, 7, 3, RUST); p.dot(15, 7, PINK); p.dot(31, 7, PINK)
    p.ell((14, 4, 32, 18), RUST); p.ell((18, 11, 28, 18), CREAM)
    p.rect((22, 11, 24, 12), INK); eye(p, 18, 8); eye(p, 27, 8)
    p.line([(17, 23), (21, 28)], BRN, 3); p.line([(29, 23), (25, 28)], BRN, 3)


def marten(p):
    p.circle(39, 8, 5, YEL); p.bits(((2, 3), (23, 3), (28, 12), (45, 1)), (WHT,))
    p.line([(0, 36), (47, 33)], DBRN, 6); p.line([(0, 34), (47, 31)], TAN); leaf(p, 42, 30, 5, -9, GRN); leaf(p, 5, 39, 8, 7, GRN); leaf(p, 34, 37, -7, 9, GRN)
    p.poly([(35, 21), (42, 14), (46, 25), (44, 41), (39, 46), (36, 38), (37, 28)], BRN); p.poly([(44, 38), (39, 46), (37, 40)], INK)
    p.ell((14, 16, 40, 31), BRN)
    for x in (16, 21, 31, 36): p.rrect((x, 27, x + 3, 34), 1, INK)
    p.poly([(9, 20), (18, 17), (22, 28), (13, 30)], CREAM)                 # the pale bib
    p.circle(7, 9, 3, BRN); p.circle(17, 8, 3, BRN); p.dot(7, 9, CREAM); p.dot(17, 8, CREAM)
    p.ell((4, 8, 20, 22), BRN); p.ell((1, 14, 11, 21), CREAM); p.rect((1, 15, 3, 16), INK); eye(p, 8, 12, INK); eye(p, 14, 12, INK)


def mole(p):
    p.rect((0, 26, 47, 47), GRN); p.bits(((2, 30), (42, 29), (45, 34), (1, 36)), (LGRN,)); p.daisy(5, 24, WHT, GOLD); p.daisy(43, 23, WHT, GOLD)
    p.ell((9, 9, 38, 42), DGREY)
    p.poly([(0, 47), (6, 38), (14, 33), (34, 33), (42, 38), (47, 47)], BRN)           # its hill
    for x, y in ((6, 42), (15, 38), (24, 43), (33, 39), (39, 44), (11, 45), (30, 45)): p.rect((x, y, x + 2, y + 1), DBRN)
    both(p, lambda m, s: (p.ell((min(m(9), m(18)), 27, max(m(9), m(18)), 36), PINK), [p.line([(m(11 + 3 * k), 35), (m(12 + 3 * k), 38)], WHT, 2) for k in range(3)]))
    p.ell((17, 17, 30, 28), LGREY); p.ell((20, 15, 27, 21), PINK); p.rect((21, 17, 22, 18), DRED); p.rect((25, 17, 26, 18), DRED)
    p.rect((16, 15, 17, 16), INK); p.rect((30, 15, 31, 16), INK)
    p.line([(21, 25), (24, 26), (27, 25)], INK)


def carp(p):
    p.rect((0, 40, 47, 47), TAN); p.bits(((5, 43), (20, 44), (40, 43)), (CREAM,))
    p.ell((30, -4, 46, 4), GRN); p.ell((2, -4, 15, 4), GRN)   # lily pads above
    p.line([(2, 40), (3, 33), (1, 27)], GRN, 2); p.line([(44, 40), (45, 36), (46, 32)], GRN, 2)
    p.poly([(16, 14), (24, 8), (34, 13)], RUST); p.poly([(34, 22), (47, 12), (44, 23), (47, 34)], RUST); p.poly([(18, 31), (25, 38), (28, 30)], RUST)
    p.ell((3, 11, 38, 33), GOLD); p.chord((3, 11, 38, 33), 20, 160, CREAM)
    for r, y in enumerate((15, 19, 23)):
        for x in range(16 + r % 2 * 3, 34, 6): p.arc((x, y, x + 5, y + 5), 90, 270, RUST)
    p.arc((5, 13, 17, 31), 290, 70, RUST, 2); eye(p, 9, 18)
    p.line([(3, 23), (7, 25)], RUST, 2); p.line([(5, 26), (3, 31)], RUST); p.line([(8, 27), (7, 32)], RUST)     # mouth and barbels
    p.circle(4, 14, 1, WHT); p.circle(2, 9, 1, WHT)


# ---- more birds ----
def jay(p):
    p.line([(0, 40), (47, 36)], BRN, 5); leaf(p, 6, 38, -5, -12, GOLD); leaf(p, 42, 36, 5, -13, GOLD); leaf(p, 36, 40, 9, 7, GOLD)
    p.poly([(14, 25), (1, 32), (3, 37), (18, 33)], INK)
    p.ell((9, 13, 34, 36), ROSE); p.poly([(8, 28), (13, 18), (26, 16), (26, 26), (16, 33)], INK)
    p.poly([(13, 20), (25, 16), (25, 21), (15, 25)], BLUE)
    for x in (16, 19, 22): p.line([(x, 19), (x + 1, 23)], WHT)             # the barred blue patch
    p.rect((17, 27, 22, 28), WHT); p.circle(30, 11, 7, ROSE)
    for x in (26, 29, 32): p.line([(x, 5), (x + 1, 8)], INK)               # the streaked crown
    p.poly([(31, 14), (37, 13), (35, 20), (30, 19)], INK); p.poly([(36, 9), (43, 12), (36, 14)], DGREY); eye(p, 32, 9, INK)
    p.ell((41, 12, 47, 19), TAN); p.rect((41, 11, 46, 13), BRN)            # an acorn
    for x in (19, 26): p.rect((x, 34, x + 1, 37), BRN)


def jackdaw(p):
    p.rect((0, 34, 47, 47), TAN); p.rect((0, 34, 47, 35), CREAM)
    for y in (39, 44): p.rect((0, y, 47, y), BRN)
    for x, y in ((9, 36), (30, 36), (18, 40), (40, 40), (9, 45), (30, 45)): p.rect((x, y, x, y + 3), BRN)       # an old wall
    p.poly([(13, 23), (1, 28), (3, 33), (17, 31)], INK)
    p.ell((9, 11, 35, 33), INK); p.circle(31, 10, 7, INK)
    p.poly([(23, 12), (25, 5), (31, 8), (31, 15), (27, 19)], GREY)         # the grey nape
    p.poly([(9, 24), (14, 16), (25, 17), (22, 26), (14, 30)], NAVY); p.line([(14, 25), (22, 20)], DGREY, 2)
    p.poly([(37, 8), (43, 11), (37, 13)], INK); eye(p, 33, 8, WHT, INK)
    for x in (20, 27): p.rect((x, 31, x + 1, 34), INK)
    p.rrect((2, 5, 14, 9), 2, WHT); p.rrect((39, 21, 52, 25), 2, WHT)


def heron(p):
    p.rect((0, 37, 47, 47), BLUE); waves(p, ((2, 41), (15, 44), (37, 40), (41, 45)), LBLUE)
    for x, h in ((3, 15), (7, 21), (42, 24), (45, 17)): p.line([(x, h), (x, 40)], DGRN, 1); p.rect((x - 1, h, x + 1, h + 6), BRN)   # reeds
    for x in (20, 26): p.rect((x, 31, x, 42), GOLD)
    p.ell((10, 18, 33, 33), GREY); p.poly([(12, 23), (4, 34), (17, 32)], DGREY); p.poly([(13, 23), (28, 21), (24, 30), (11, 32)], DGREY)
    p.line([(29, 24), (33, 19), (27, 13), (29, 6)], WHT, 5); p.line([(31, 22), (31, 18), (27, 14)], INK, 1)          # the S of its neck
    p.circle(29, 6, 4, WHT); p.line([(30, 3), (22, 6), (18, 9)], INK, 2)
    p.poly([(32, 4), (46, 8), (32, 9)], GOLD); eye(p, 30, 5)


def coot(p):
    p.rect((0, 26, 47, 47), TEAL); waves(p, ((2, 31), (40, 30), (4, 42), (20, 45), (38, 43)), LBLUE)
    for x, h in ((2, 8), (6, 14), (10, 5), (43, 10)): p.line([(x, h), (x + 1, 27)], GRN, 2)
    p.ell((6, 17, 36, 39), INK); p.poly([(8, 25), (3, 20), (12, 21)], INK); p.poly([(26, 25), (28, 12), (39, 13), (36, 30)], INK); p.circle(34, 13, 7, INK)
    p.poly([(9, 25), (22, 22), (27, 27), (19, 32), (11, 30)], DGREY)
    p.ell((37, 6, 41, 13), WHT); p.poly([(39, 11), (46, 14), (38, 16)], WHT); eye(p, 35, 11, RED)
    p.rect((4, 38, 38, 39), LBLUE)
    p.ell((38, 33, 46, 39), INK); p.circle(44, 32, 2, CORAL); p.dot(45, 31, INK)     # a chick, its head still red


def hoopoe(p):
    p.rect((0, 38, 47, 47), LGRN); p.bits(((5, 42), (16, 44), (28, 41), (41, 44)), (GRN,))
    for k, (x, y) in enumerate(((12, 10), (14, 5), (19, 2), (24, 1), (29, 2))): p.line([(28, 13), (x, y)], ORG, 3); p.circle(x, y, 1, INK)   # the crest
    p.poly([(11, 27), (0, 33), (2, 37), (16, 33)], INK); p.line([(4, 32), (6, 36)], WHT, 2)
    p.ell((9, 17, 33, 36), ORG); p.circle(30, 15, 6, ORG)
    p.poly([(7, 29), (13, 20), (26, 19), (24, 28), (14, 34)], INK)
    for a, b in (((12, 22), (14, 32)), ((17, 20), (19, 30)), ((22, 20), (23, 28))): p.line([a, b], WHT, 2)
    p.poly([(35, 13), (43, 16), (47, 21), (42, 18), (35, 17)], DGREY); eye(p, 31, 13)
    for x in (18, 25): p.rect((x, 35, x + 1, 39), DGREY)


def bee_eater(p):
    p.line([(0, 39), (24, 37), (47, 40)], DBRN, 3); leaf(p, 8, 38, -7, 8, GRN); leaf(p, 41, 40, 6, 6, GRN)
    p.poly([(14, 29), (4, 41), (3, 47), (8, 46), (20, 35)], TEAL)
    p.ell((9, 14, 31, 37), TEAL); p.poly([(8, 27), (14, 16), (25, 14), (23, 25), (14, 33)], RUST); p.poly([(8, 28), (13, 25), (19, 29), (12, 34)], GRN)
    p.circle(27, 11, 7, RUST); p.poly([(25, 13), (33, 13), (32, 19), (25, 20)], YEL); p.line([(24, 20), (32, 19)], INK, 1); p.line([(24, 11), (34, 11)], INK, 2)
    p.poly([(33, 9), (41, 9), (45, 13), (40, 11), (33, 12)], INK); p.rect((28, 10, 29, 11), RED)
    p.ell((41, 12, 47, 17), GOLD); p.rect((43, 12, 43, 17), INK); p.rect((45, 12, 45, 17), INK); p.ell((40, 7, 44, 11), WHT)      # the bee
    for x in (18, 24): p.rect((x, 35, x + 1, 38), DGREY)


def wagtail(p):
    p.rect((0, 34, 47, 47), SKY); waves(p, ((1, 38), (41, 37), (2, 45), (40, 44)))
    p.ell((8, 33, 39, 46), GREY); p.ell((13, 34, 30, 39), LGREY); p.ell((37, 40, 50, 50), GREY)
    p.poly([(14, 21), (1, 8), (0, 12), (13, 28)], INK); p.line([(2, 9), (14, 22)], WHT, 1)       # the wagging tail
    p.ell((10, 14, 33, 31), WHT); p.poly([(10, 25), (14, 16), (26, 15), (24, 24), (15, 29)], DGREY); p.line([(14, 24), (23, 20)], WHT, 2)
    p.circle(31, 12, 7, WHT); p.poly([(23, 15), (25, 6), (32, 4), (35, 8), (30, 9), (28, 17)], INK); p.poly([(30, 17), (38, 15), (35, 23), (29, 23)], INK)
    p.poly([(37, 11), (44, 13), (37, 14)], INK); eye(p, 33, 10)
    for x in (19, 25): p.rect((x, 30, x + 1, 35), INK)


def nightingale(p):
    p.circle(9, 9, 6, YEL); p.circle(12, 7, 5, NAVY); p.bits(((22, 3), (3, 22), (19, 12)), (YEL,))
    p.line([(0, 40), (47, 37)], DGRN, 3)
    for x, y in ((6, 37), (42, 40), (35, 35)): p.circle(x, y, 4, RED); p.circle(x, y, 1, DRED)   # roses
    leaf(p, 14, 40, 5, 7, GRN); leaf(p, 28, 39, -5, 8, GRN)
    p.poly([(12, 28), (0, 31), (1, 35), (15, 34)], RUST)
    p.ell((8, 16, 31, 36), TAN); p.poly([(8, 28), (13, 19), (25, 17), (22, 28), (14, 33)], BRN); p.poly([(22, 20), (29, 14), (33, 20), (30, 28)], TAN)
    p.circle(27, 15, 6, BRN); p.poly([(31, 12), (38, 8), (33, 14)], GOLD); p.poly([(32, 15), (38, 18), (32, 18)], GOLD); eye(p, 28, 13)
    for x, y in ((41, 18), (43, 6)): p.rect((x + 2, y - 5, x + 2, y), WHT); p.rect((x, y - 1, x + 2, y + 1), WHT); p.dot(x + 3, y - 4, WHT)      # its song
    for x in (17, 23): p.rect((x, 34, x + 1, 38), TAN)


def kestrel(p):
    p.rect((0, 41, 47, 47), GOLD); p.rect((0, 41, 47, 42), GRN); p.ell((1, 6, 12, 9), WHT); p.ell((36, 33, 47, 36), WHT)
    both(p, lambda m, s: (p.poly([(m(3), 17), (m(9), 5), (m(17), 1), (m(23), 4), (m(21), 13), (m(13), 21), (m(4), 25)], RUST),
                          p.poly([(m(17), 1), (m(23), 4), (m(21), 13), (m(17), 17)], DBRN),
                          [p.rect((min(m(x), m(x + 1)), y, max(m(x), m(x + 1)), y), INK) for x, y in ((8, 10), (12, 8), (9, 15), (13, 13), (7, 20))]))
    p.poly([(20, 26), (27, 26), (33, 39), (14, 39)], GREY); p.poly([(15, 36), (32, 36), (33, 39), (14, 39)], INK)                  # the fanned tail
    p.ell((17, 12, 30, 30), CREAM)
    for x, y in ((20, 18), (26, 18), (23, 21), (20, 24), (26, 24), (23, 27)): p.rect((x, y, x + 1, y + 1), INK)
    p.circle(23, 10, 5, GREY); p.poly([(22, 11), (25, 11), (23, 15)], INK)
    for x in (20, 25): p.rect((x, 9, x + 1, 10), INK); p.dot(x, 9, YEL)
    p.rect((20, 29, 21, 31), YEL); p.rect((26, 29, 27, 31), YEL)


# ---- insects, spiders and other small creatures ----
def legs(p, pts, c, w=1):                                                  # three or four pairs, each a bent line from the body
    both(p, lambda m, s: [p.line([(m(x), y) for x, y in leg], c, w) for leg in pts])
def me(p, m, box, c): x0, y0, x1, y1 = box; p.ell((min(m(x0), m(x1)), y0, max(m(x0), m(x1)), y1), c)


def wasp(p):
    p.ell((0, 36, 47, 58), RED); p.ell((4, 39, 43, 58), DRED); p.bits(((8, 42), (18, 41), (30, 43), (38, 41)), (CORAL,))      # a dish of jam
    p.poly([(26, 18), (30, 2), (40, 1), (42, 8), (32, 20)], WHT); p.poly([(25, 18), (18, 3), (26, 1), (31, 8), (29, 19)], LBLUE); p.line([(28, 17), (37, 4)], GREY)
    p.poly([(29, 19), (40, 18), (46, 26), (46, 34), (38, 33), (30, 25)], YEL)
    for a, b in (((33, 19), (32, 27)), ((38, 18), (36, 31)), ((43, 22), (41, 33))): p.line([a, b], INK, 2)
    p.poly([(44, 33), (47, 39), (46, 32)], INK); p.ell((16, 15, 29, 26), INK); p.rect((19, 17, 22, 18), YEL)
    p.ell((6, 14, 17, 26), YEL); p.ell((8, 15, 12, 21), INK); p.line([(8, 14), (4, 8), (1, 8)], INK, 1); p.line([(12, 14), (10, 7), (7, 4)], INK, 1)
    for a in (((19, 25), (14, 30), (13, 37)), ((23, 26), (22, 32), (24, 38)), ((27, 25), (32, 32), (33, 38))): p.line(a, INK, 2)
    p.line([(8, 25), (6, 27)], INK, 1)


def hornet(p):
    p.ell((-12, 24, 15, 58), TAN)
    for y in (30, 36, 42): p.arc((-12, y, 14, y + 12), 200, 350, CREAM, 2)
    p.ell((3, 38, 9, 44), DBRN)                                            # its paper nest
    legs(p, [((5, 18), (13, 13), (16, 6)), ((6, 21), (16, 22), (21, 28)), ((5, 24), (12, 30), (14, 40))], DBRN, 2)
    both(p, lambda m, s: (p.poly([(m(4), 18), (m(20), 17), (m(23), 24), (m(17), 30), (m(6), 24)], WHT), p.line([(m(5), 19), (m(20), 22)], TAN), p.line([(m(6), 22), (m(17), 28)], TAN)))
    p.ell((15, 24, 32, 46), GOLD)
    for y in (27, 33, 38): p.line([(16, y), (31, y)], DBRN, 2)
    p.poly([(21, 44), (26, 44), (23, 47)], DBRN)
    p.ell((16, 13, 31, 26), RUST); p.ell((19, 15, 28, 21), DBRN)
    p.ell((15, 4, 32, 15), ORG); both(p, lambda m, s: (me(p, m, (4, 5, 7, 11), DBRN), p.line([(m(2), 4), (m(6), 1), (m(11), 1)], DBRN)))
    p.rect((22, 12, 25, 14), YEL)


def bumblebee(p):
    p.line([(9, 47), (9, 34)], DGRN, 2); p.line([(26, 47), (25, 40)], DGRN, 2); leaf(p, 10, 45, 11, -4, GRN); leaf(p, 26, 46, 14, -3, GRN)
    for r, c in ((9, PURP), (5, LPURP)): p.circle(9, 31, r, c)             # clover heads
    p.ell((17, 36, 34, 45), PURP); p.ell((21, 37, 30, 42), LPURP)
    p.ell((22, 1, 35, 18), LBLUE); p.ell((32, 4, 44, 18), LBLUE); p.line([(28, 5), (30, 15)], GREY); p.line([(39, 7), (36, 15)], GREY)
    p.ell((13, 12, 45, 36), INK); p.chord((13, 12, 45, 36), 118, 242, GOLD)
    p.poly([(31, 12), (37, 14), (37, 35), (31, 36)], GOLD); p.poly([(41, 16), (46, 21), (46, 28), (41, 32)], WHT)
    p.circle(14, 24, 7, INK); eye(p, 11, 22, WHT, INK); p.line([(13, 17), (9, 12), (5, 12)], INK, 1); p.line([(17, 17), (15, 10)], INK, 1)
    for x in (20, 27, 34): p.line([(x, 35), (x - 2, 40)], INK, 2)


def silverfish(p):
    for v in (15, 31): p.rect((v, 0, v, 47), WHT); p.rect((0, v, 47, v), WHT)
    p.circle(39, 8, 3, WHT); p.circle(7, 40, 2, WHT)                       # bathroom tiles, a drop or two
    both(p, lambda m, s: (p.line([(m(2), 7), (m(9), 2), (m(18), 3)], DGREY), p.line([(m(2), 40), (m(11), 45)], DGREY),
                          [p.line([(m(6), y), (m(12), y + 4)], DGREY, 1) for y in (14, 19, 24)]))
    p.line([(23, 40), (23, 47)], DGREY, 2)
    p.poly([(17, 9), (30, 9), (32, 16), (30, 28), (25, 42), (22, 42), (17, 28), (15, 16)], LGREY); p.ell((17, 4, 30, 13), LGREY)
    for y, w in ((13, 8), (18, 8), (23, 7), (28, 5), (33, 4), (37, 2)): p.line([(24 - w, y), (23 + w, y)], GREY, 2)
    p.rect((18, 7, 19, 8), INK); p.rect((28, 7, 29, 8), INK)


def rhinoceros_beetle(p):
    p.rect((0, 36, 47, 47), TAN); p.rrect((0, 35, 47, 39), 2, OLIVE)
    for y in (42, 46): p.line([(0, y), (47, y - 1)], CREAM)
    leaf(p, 44, 35, 2, -14, GRN)
    for a in (((17, 30), (11, 33), (9, 37)), ((24, 32), (22, 36), (19, 38)), ((33, 31), (38, 34), (40, 38))): p.line(a, INK, 2)
    p.ell((15, 11, 44, 34), BRN); p.arc((17, 13, 42, 30), 200, 320, RUST, 2); p.line([(18, 28), (43, 26)], DBRN, 1)
    p.ell((8, 14, 24, 33), DBRN); p.poly([(13, 17), (15, 7), (20, 14)], DBRN)          # the horns
    p.ell((3, 22, 14, 33), DBRN); p.poly([(3, 28), (1, 16), (3, 8), (10, 2), (12, 4), (7, 9), (6, 16), (10, 25)], DBRN)
    eye(p, 8, 25, INK); p.rect((26, 15, 33, 15), CREAM); p.rect((16, 18, 18, 18), RUST)


def bedbug(p):
    for x in (7, 23, 39):
        for y in (7, 23, 39): p.rect((x, y, x + 1, y + 1), BLUE)           # a quilted mattress
    for a, b in (((0, 0), (47, 47)), ((0, 47), (47, 0))): p.line([a, b], SKY, 1)
    legs(p, [((8, 15), (15, 12), (18, 6)), ((11, 20), (18, 21), (21, 27)), ((11, 26), (17, 33), (18, 41))], DBRN, 2)
    p.ell((9, 13, 38, 44), RUST)
    for y in (22, 27, 32, 37): p.arc((9, y - 12, 38, y + 2), 25, 155, DBRN, 2)
    p.ell((13, 9, 34, 20), DRED); p.ell((18, 4, 29, 13), RUST); p.rect((16, 7, 18, 9), INK); p.rect((29, 7, 31, 9), INK)
    p.line([(20, 5), (14, 1)], DBRN); p.line([(27, 5), (33, 1)], DBRN); p.rect((18, 13, 21, 14), CORAL)


def horsefly(p):
    p.poly([(0, 0), (18, 0), (10, 13), (0, 18)], CREAM); p.poly([(47, 27), (47, 47), (30, 47), (37, 35)], CREAM); p.ell((2, 36, 10, 43), CREAM)    # a piebald hide
    legs(p, [((5, 18), (13, 13), (15, 8)), ((6, 22), (10, 25), (20, 40)), ((5, 24), (9, 34), (10, 44))], INK, 2)
    p.ell((15, 22, 32, 45), DGREY)
    for y in (28, 33, 38): p.rect((17, y, 30, y), LGREY); p.poly([(22, y - 2), (25, y - 2), (23, y + 1)], LGREY)
    both(p, lambda m, s: (p.poly([(m(4), 17), (m(9), 17), (m(22), 34), (m(18), 41), (m(11), 39)], LBLUE), p.line([(m(6), 19), (m(18), 36)], GREY), p.line([(m(12), 22), (m(20), 33)], GREY)))
    p.ell((15, 12, 32, 27), DGREY); p.rect((20, 14, 20, 24), LGREY); p.rect((27, 14, 27, 24), LGREY)
    p.ell((13, 3, 34, 15), INK)
    both(p, lambda m, s: (me(p, m, (1, 3, 10, 13), GRN), p.line([(m(3), 5), (m(9), 10)], RED, 1), p.line([(m(2), 8), (m(6), 12)], RED, 1)))
    p.rect((22, 14, 25, 17), INK)


def fruit_fly(p):
    p.ell((-6, 27, 53, 70), CORAL); p.ell((-2, 31, 49, 70), YEL); p.ell((14, 39, 33, 60), RUST); p.ell((18, 42, 26, 48), BRN)    # half a peach
    for a in (((17, 25), (12, 30), (10, 34)), ((21, 26), (21, 32), (18, 36)), ((25, 25), (30, 30), (30, 35))): p.line(a, DBRN, 1)
    p.ell((22, 12, 42, 28), TAN)
    for x in (30, 34, 38): p.arc((x - 6, 12, x + 1, 28), 270, 90, DBRN, 2)
    p.poly([(18, 14), (28, 4), (42, 2), (46, 7), (36, 16), (24, 18)], WHT); p.line([(21, 14), (42, 5)], GREY); p.line([(25, 16), (38, 12)], GREY)
    p.ell((13, 12, 27, 27), TAN); p.ell((5, 12, 17, 25), TAN); p.ell((5, 12, 13, 21), RED); p.rect((7, 14, 8, 15), WHT)
    p.line([(6, 22), (4, 26)], DBRN, 2); p.line([(10, 12), (7, 8)], DBRN)


def flea(p):
    p.rect((0, 38, 47, 47), TAN)
    for x in range(-2, 50, 5): p.poly([(x, 40), (x + 3, 31 + (x * 7) % 5), (x + 5, 40)], TAN); p.line([(x + 1, 46), (x + 3, 40)], BRN)              # the fur
    for x, y in ((3, 28), (6, 22), (10, 17)): p.rect((x, y, x + 1, y + 1), WHT)         # its jump
    p.ell((14, 7, 39, 27), RUST)
    for k in range(5): p.arc((9 + 5 * k, 7, 19 + 5 * k, 27), 285, 75, DBRN, 1)
    p.ell((9, 11, 19, 23), RUST); p.rect((11, 14, 12, 15), INK); p.line([(10, 21), (7, 28)], DBRN, 2); p.line([(11, 12), (8, 8)], DBRN)
    p.line([(18, 24), (15, 31)], DBRN, 2); p.line([(24, 26), (23, 33)], DBRN, 2); p.rect((20, 10, 27, 10), CREAM)
    p.poly([(27, 25), (30, 15), (37, 7), (42, 7), (43, 11), (39, 22), (32, 28)], ORG); p.line([(42, 10), (37, 30), (45, 34)], DBRN, 2)          # the great hind leg


def louse(p):
    for x, c in ((2, BRN), (8, DBRN), (13, BRN), (36, DBRN), (41, BRN), (46, DBRN)): p.line([(x, 0), (x + 2, 24), (x, 47)], c, 3)          # strands of hair
    legs(p, [((5, 14), (13, 10), (16, 14)), ((6, 18), (15, 19), (17, 24)), ((6, 21), (13, 28), (16, 34))], RUST, 2)
    p.ell((13, 19, 34, 45), CREAM)
    for y in (26, 31, 36): p.line([(16, y), (31, y)], TAN, 1)
    p.ell((20, 25, 27, 38), RUST); both(p, lambda m, s: [p.rect((min(m(9), m(8)), y, max(m(9), m(8)), y + 1), RUST) for y in (28, 33, 38)])
    p.ell((16, 11, 31, 23), CREAM); p.ell((18, 3, 29, 14), CREAM); p.rect((18, 7, 19, 8), INK); p.rect((28, 7, 29, 8), INK)
    p.line([(19, 4), (15, 1)], RUST, 1); p.line([(28, 4), (32, 1)], RUST, 1)


def tick(p):
    p.poly([(0, 47), (0, 38), (30, 10), (47, 0), (47, 8), (22, 47)], GRN); p.line([(3, 47), (46, 4)], LGRN, 2)            # a blade of grass
    legs(p, [((6, 15), (12, 8), (13, 3)), ((9, 18), (18, 13), (21, 8)), ((10, 22), (19, 24), (22, 30)), ((9, 27), (17, 33), (19, 41))], INK, 2)
    p.ell((10, 13, 37, 43), RUST); [p.line([(x, 34 - abs(x - 23.5) / 3), (x + (x - 23.5) / 6, 41 - abs(x - 23.5) / 2)], DBRN, 1) for x in (14, 19, 28, 33)]; p.line([(23, 33), (23, 41)], DBRN, 2)
    p.ell((15, 11, 32, 26), DBRN); p.poly([(23, 14), (28, 18), (24, 24), (23, 24), (19, 18)], TAN)
    p.line([(21, 11), (20, 6)], INK, 2); p.line([(26, 11), (27, 6)], INK, 2); p.rect((23, 7, 24, 11), RUST)


def termite(p):
    p.poly([(0, 11), (14, 8), (30, 12), (47, 8), (47, 18), (40, 21), (47, 26), (47, 35), (30, 38), (12, 35), (0, 38)], DBRN)      # a tunnel in the wood
    for y in (4, 43): p.line([(0, y), (47, y - 1)], TAN, 1)
    p.ell((30, 0, 41, 5), DBRN); p.ell((5, 41, 14, 47), DBRN)
    for a in (((15, 25), (11, 30), (10, 34)), ((20, 26), (19, 31), (16, 35)), ((24, 25), (28, 30), (28, 35))): p.line(a, GOLD, 2)
    p.ell((22, 13, 44, 30), CREAM)
    for x in (28, 33, 38): p.arc((x - 6, 13, x + 1, 30), 280, 80, TAN, 1)
    p.ell((13, 14, 25, 27), CREAM); p.ell((4, 13, 17, 27), ORG); p.rect((8, 17, 9, 18), INK)
    p.poly([(5, 21), (0, 22), (3, 26), (7, 26)], INK); p.line([(8, 14), (3, 11)], GOLD); p.line([(12, 14), (9, 10)], GOLD)


def cicada(p):
    p.rect((8, 0, 39, 47), BRN)                                            # a tree trunk
    for x, y in ((11, 4), (35, 2), (12, 34), (34, 36), (36, 20), (10, 18)): p.line([(x, y), (x, y + 8)], DBRN, 2)
    leaf(p, 8, 8, -8, 12, GRN); leaf(p, 39, 30, 8, 12, GRN)
    legs(p, [((8, 13), (13, 9), (14, 5)), ((8, 17), (14, 19), (16, 23))], INK, 1)
    p.ell((16, 18, 31, 41), OLIVE)
    for y in (26, 31, 36): p.rect((19, y, 28, y), INK)
    both(p, lambda m, s: (p.poly([(m(4), 14), (m(9), 14), (m(14), 28), (m(12), 43), (m(7), 46), (m(3), 32)], LBLUE), p.line([(m(6), 16), (m(9), 43)], TEAL), p.line([(m(9), 22), (m(12), 38)], TEAL), p.line([(m(6), 30), (m(11), 27)], TEAL)))
    p.ell((14, 9, 33, 21), OLIVE); p.line([(18, 14), (21, 18), (23, 14), (24, 14), (26, 18), (29, 14)], LGRN, 2)
    p.ell((14, 4, 33, 13), OLIVE); me(p, lambda x: 24 + x, (7, 5, 11, 9), RED); me(p, lambda x: 23 - x, (7, 5, 11, 9), RED)


def cockchafer(p):
    p.ell((-6, 27, 54, 62), GRN); p.line([(23, 28), (24, 47)], LGRN, 2)
    for y in (34, 40): p.line([(24, y + 4), (7, y - 2)], LGRN); p.line([(24, y + 4), (41, y - 2)], LGRN)
    legs(p, [((8, 14), (15, 12), (18, 7)), ((10, 21), (18, 22), (21, 27)), ((9, 30), (16, 35), (18, 42))], DBRN, 2)
    p.ell((12, 14, 35, 43), RUST); p.rect((23, 18, 24, 41), DBRN)
    both(p, lambda m, s: (p.line([(m(4), 20), (m(5), 38)], TAN, 1), p.line([(m(8), 21), (m(8), 35)], TAN, 1), [p.poly([(m(10), y), (m(12), y + 1), (m(10), y + 3)], WHT) for y in (24, 29, 34)]))
    p.ell((14, 9, 33, 21), DBRN); p.ell((18, 5, 29, 13), DBRN); p.rect((18, 14, 21, 15), TAN)
    both(p, lambda m, s: [p.line([(m(4), 7), (m(8 + 2 * k), 1 + k * 2)], GOLD, 1) for k in range(4)])    # the fans it feels with
    p.poly([(21, 42), (26, 42), (23, 46)], DBRN)


def pill_bug(p):
    p.rect((0, 37, 47, 47), BRN); p.bits(((4, 41), (19, 43), (30, 40), (42, 44)), (TAN,)); leaf(p, 47, 38, -14, -3, GRN); leaf(p, 0, 37, 6, -14, GRN)
    for x in range(10, 33, 4): p.line([(x, 31), (x - 1, 37)], INK, 1)
    p.chord((4, 9, 37, 54), 180, 360, DGREY)
    for x in (10, 15, 20, 25, 30): p.line([(x + 1, 33 - 22 * math.sqrt(max(0, 1 - ((x - 19.5) / 16.5) ** 2))), (x, 30)], LGREY, 1)
    p.rect((4, 31, 37, 32), DGREY); p.ell((2, 25, 9, 33), DGREY); p.rect((4, 27, 5, 28), WHT); p.line([(3, 26), (0, 19)], INK, 1); p.line([(6, 25), (4, 18)], INK, 1)
    p.circle(39, 13, 7, GREY)                                              # another, rolled up tight
    for r in (2, 5): p.arc((39 - r, 13 - r, 39 + r, 13 + r), 30, 300, INK, 1)


def aphid(p):
    p.line([(0, 44), (24, 32), (47, 12)], DGRN, 5); leaf(p, 30, 27, 5, -26, DGRN, TEAL); leaf(p, 12, 38, 12, 9, DGRN, TEAL)
    for x, y, k in ((15, 21, 2), (36, 33, 2)):                             # two fat ones on the stem
        for dx in (-5, 0, 5): p.line([(x + dx, y + 4), (x + dx - 2, y + 12)], INK, 1)
        p.ell((x - 11, y - 9, x + 9, y + 8), LGRN); p.ell((x - 14, y - 5, x - 5, y + 5), LGRN); p.rect((x - 12, y - 2, x - 11, y - 1), INK)
        p.line([(x - 12, y - 5), (x - 9, y - 12), (x - 2, y - 14)], INK, 1); p.line([(x + 7, y - 4), (x + 11, y - 8)], INK, 2)
        p.ell((x - 2, y - 6, x + 4, y - 3), YEL); p.line([(x - 4, y - 7), (x - 5, y + 5)], GRN, 1); p.line([(x + 1, y - 1), (x, y + 6)], GRN, 1)
    p.circle(44, 25, 2, WHT); p.circle(43, 7, 3, RED); p.rect((42, 5, 42, 6), INK); p.rect((44, 8, 44, 9), INK)       # honeydew; a ladybird is coming


def stink_bug(p):
    for x, y in ((6, 31), (41, 31)): p.arc((x - 4, y, x + 3, y + 7), 90, 270, OLIVE, 2); p.arc((x - 3, y + 6, x + 4, y + 13), 270, 90, OLIVE, 2)     # the smell
    legs(p, [((8, 14), (15, 10), (16, 4)), ((11, 21), (20, 20), (22, 25)), ((8, 31), (13, 36), (13, 44))], BRN, 2)
    p.poly([(15, 12), (32, 12), (39, 19), (36, 31), (28, 43), (19, 43), (11, 31), (8, 19)], GRN)
    p.poly([(16, 21), (31, 21), (23, 35)], LGRN); p.poly([(19, 43), (20, 33), (24, 30), (27, 33), (28, 43)], RUST)
    both(p, lambda m, s: [p.rect((min(m(x), m(x - 1)), y, max(m(x), m(x - 1)), y + 1), YEL) for x, y in ((12, 27), (9, 33), (13, 22))])
    p.line([(12, 19), (35, 19)], DGRN, 1); p.poly([(19, 12), (20, 6), (27, 6), (28, 12)], GRN); p.rect((18, 8, 19, 9), INK); p.rect((28, 8, 29, 9), INK)
    p.line([(20, 6), (15, 1)], BRN); p.line([(27, 6), (32, 1)], BRN)


def stick_insect(p):
    p.line([(0, 47), (47, 26)], DBRN, 5); p.line([(33, 32), (40, 47)], DBRN, 3)
    for x, y, dx, dy in ((8, 43, -7, -14), (42, 28, 5, -14), (39, 44, -10, -1), (20, 39, 8, 8)): leaf(p, x, y, dx, dy, GRN, LGRN)
    for a in (((14, 26), (8, 21), (3, 25)), ((14, 26), (16, 33), (13, 39)), ((22, 20), (18, 12), (12, 11)), ((22, 20), (27, 27), (26, 34)), ((30, 14), (30, 6), (25, 2)), ((30, 14), (37, 20), (37, 28))): p.line(a, OLIVE, 2)
    p.line([(4, 33), (38, 8)], TAN, 3)                                     # as thin as the twig
    for x, y in ((12, 27), (20, 21), (28, 15)): p.line([(x, y), (x + 1, y + 2)], BRN, 2)
    p.ell((36, 4, 42, 10), TAN); p.rect((39, 6, 40, 7), INK); p.line([(41, 5), (47, 1)], OLIVE); p.line([(41, 8), (47, 9)], OLIVE)


def leaf_insect(p):
    p.line([(0, 4), (47, 7)], BRN, 3); leaf(p, 6, 5, -5, 18, DGRN); leaf(p, 42, 7, 4, 19, DGRN)
    both(p, lambda m, s: (p.poly([(m(3), 15), (m(9), 9), (m(14), 9), (m(12), 14), (m(6), 18)], GRN), p.line([(m(11), 9), (m(9), 6)], GRN, 2),
                          p.poly([(m(5), 20), (m(14), 19), (m(19), 24), (m(15), 26), (m(7), 24)], GRN), p.poly([(m(8), 32), (m(15), 35), (m(17), 42), (m(12), 41)], GRN)))
    p.poly([(20, 17), (27, 17), (36, 27), (34, 38), (27, 46), (20, 46), (13, 38), (11, 27)], LGRN)
    p.rect((23, 18, 24, 45), DGRN)
    for y in (24, 30, 36): both(p, lambda m, s: p.line([(m(0), y + 4), (m(9), y)], DGRN, 1))
    p.rect((12, 30, 13, 32), GOLD); p.rect((33, 35, 34, 37), GOLD); p.rect((30, 42, 31, 43), GOLD)     # the brown edges of a leaf
    p.poly([(20, 18), (19, 9), (28, 9), (27, 18)], LGRN); p.rect((19, 10, 20, 11), INK); p.rect((27, 10, 28, 11), INK)


def tarantula(p):
    p.bits(((2, 2), (22, 1), (43, 3), (1, 24), (45, 25), (4, 45), (42, 44)), (TAN,)); p.ell((36, 38, 54, 54), GREY)
    L = [((5, 16), (11, 8), (12, 1)), ((7, 19), (17, 13), (21, 6)), ((7, 22), (18, 24), (22, 31)), ((6, 25), (15, 34), (17, 44))]
    legs(p, L, DBRN, 4)
    both(p, lambda m, s: [p.rect((min(m(x), m(x + 2)), y, max(m(x), m(x + 2)), y + 2), ORG) for x, y in ((10, 7), (15, 12), (16, 23), (13, 32))])         # the orange knees
    p.ell((13, 25, 34, 46), DBRN)
    for x, y in ((17, 31), (23, 28), (29, 31), (19, 37), (27, 37), (23, 42), (23, 34)): p.line([(x, y), (x, y + 2)], RUST, 1)
    p.ell((15, 11, 32, 27), RUST); p.ell((19, 14, 28, 23), DBRN); p.rect((20, 9, 21, 13), INK); p.rect((26, 9, 27, 13), INK)
    p.rect((22, 13, 22, 13), WHT); p.rect((25, 13, 25, 13), WHT)


def black_widow(p):
    for a, b in (((23, 0), (23, 47)), ((0, 23), (47, 23)), ((0, 0), (47, 47)), ((47, 0), (0, 47))): p.line([a, b], LGREY)
    for r in (9, 16, 23): [p.line([(23 + r * math.cos(k * math.pi / 4), 23 + r * math.sin(k * math.pi / 4)), (23 + r * math.cos((k + 1) * math.pi / 4), 23 + r * math.sin((k + 1) * math.pi / 4))], LGREY) for k in range(8)]
    legs(p, [((3, 13), (11, 7), (13, 1)), ((4, 15), (17, 12), (20, 5)), ((4, 17), (17, 23), (20, 33)), ((3, 19), (12, 31), (13, 45))], INK, 2)
    p.ell((11, 19, 36, 43), INK); p.ell((17, 9, 30, 21), INK)
    p.poly([(19, 26), (28, 26), (24, 31), (28, 37), (19, 37), (23, 31)], RED)          # the red hourglass
    p.arc((14, 22, 33, 40), 190, 250, GREY, 2); p.rect((20, 11, 21, 12), RED); p.rect((26, 11, 27, 12), RED)


def water_strider(p):
    for x, y, r in ((5, 13, 5), (42, 13, 5), (4, 40, 4), (43, 40, 4)): p.ell((x - r, y - r // 2, x + r, y + r // 2), SKY); p.ell((x - r + 2, y - 1, x + r - 2, y + 1), LBLUE)
    p.ell((-8, 20, 6, 30), GRN); p.ell((36, -4, 54, 5), GRN); p.poly([(2, 25), (6, 22), (6, 27)], BLUE)                      # pond leaves
    waves(p, ((12, 3), (33, 45), (12, 45)), SKY)
    legs(p, [((2, 17), (9, 21), (18, 13)), ((2, 25), (11, 28), (19, 40)), ((2, 11), (5, 7), (7, 2))], INK, 2)
    p.ell((18, 8, 29, 41), DBRN); p.ell((20, 12, 27, 38), BRN); p.rect((23, 14, 24, 36), TAN); p.ell((19, 5, 28, 13), DBRN)
    p.rect((18, 7, 19, 9), RED); p.rect((28, 7, 29, 9), RED); p.line([(21, 5), (19, 1)], INK); p.line([(26, 5), (28, 1)], INK)


def earwig(p):
    for k in range(6): a = k * math.pi / 3 + .3; p.ell((23 + 19 * math.cos(a) - 11, 23 + 19 * math.sin(a) - 11, 23 + 19 * math.cos(a) + 11, 23 + 19 * math.sin(a) + 11), PINK if k % 2 else CORAL)   # on a flower
    p.circle(23, 23, 13, YEL)
    legs(p, [((4, 14), (10, 11), (12, 7)), ((4, 18), (11, 19), (14, 23)), ((4, 22), (10, 27), (11, 33))], DBRN, 2)
    p.poly([(18, 21), (29, 21), (30, 32), (27, 38), (20, 38), (17, 32)], RUST)
    for y in (25, 29, 33): p.rect((18, y, 29, y), DBRN)
    p.rrect((18, 12, 29, 23), 2, BRN); p.rect((23, 14, 24, 22), TAN); p.ell((19, 5, 28, 13), RUST); p.rect((20, 7, 21, 8), INK); p.rect((26, 7, 27, 8), INK)
    p.line([(20, 5), (14, 0)], DBRN); p.line([(27, 5), (33, 0)], DBRN)
    p.arc((16, 34, 24, 47), 90, 270, DBRN, 2); p.arc((23, 34, 31, 47), 270, 90, DBRN, 2)     # the pincers


def centipede(p):
    p.ell((-8, 28, 16, 58), GREY); p.ell((30, -10, 56, 12), GREY); p.bits(((20, 5), (3, 5), (44, 20), (24, 43), (38, 44), (14, 24)), (TAN,))
    path = [(8, 22)]                                                       # one long wave between two stones, a step every 4 cubes
    for x in range(80, 401):
        q = (x / 10, 24 - 8 * math.sin((x / 10 - 5) * math.pi / 18))
        if math.dist(q, path[-1]) >= 4: path.append(q)
    for i, (x, y) in enumerate(path[1:-1], 1):
        (ax, ay), (bx, by) = path[i - 1], path[i + 1]; d = math.hypot(bx - ax, by - ay); nx, ny = -(by - ay) / d, (bx - ax) / d
        for s in (-1, 1): p.line([(x, y), (x + s * nx * 8, y + s * ny * 8)], GOLD, 1)
    p.line([path[-1], (47, 14)], GOLD, 1); p.line([path[-1], (47, 24)], GOLD, 1)
    for i, (x, y) in enumerate(path): p.circle(round(x), round(y), 3, RUST if i % 2 else ORG)
    p.circle(6, 23, 4, DRED); p.rect((4, 21, 5, 22), WHT); p.line([(5, 19), (3, 12)], GOLD); p.line([(3, 25), (0, 29)], GOLD)


BACK = {k: SKY for k in ORDER} | {'great-tit': LBLUE, 'robin': SKY, 'marten': NAVY, 'carp': TEAL, 'nightingale': NAVY, 'swallow': SKY, 'heron': LBLUE,
        'wagtail': LGRN, 'wasp': LGRN, 'hornet': LGRN, 'bumblebee': CREAM, 'silverfish': SKY, 'rhinoceros-beetle': LGRN, 'bedbug': LBLUE, 'horsefly': RUST,
        'fruit-fly': SKY, 'flea': TEAL, 'louse': TAN, 'tick': SKY, 'termite': BRN, 'cicada': SKY, 'cockchafer': LBLUE, 'pill-bug': LGRN, 'aphid': LBLUE,
        'stink-bug': CREAM, 'stick-insect': LBLUE, 'leaf-insect': LBLUE, 'tarantula': CREAM, 'black-widow': PURP, 'water-strider': BLUE, 'earwig': GRN,
        'centipede': DBRN, 'jackdaw': SKY, 'starling': LBLUE}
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

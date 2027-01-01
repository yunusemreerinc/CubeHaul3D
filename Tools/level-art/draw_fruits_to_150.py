"""Draws the twenty-four pictures that bring the Fruits theme to a hundred and fifty levels (LevelSources/fruits), one pixel per cube.

Each on a 48 x 48 board, every cell filled: fruits the theme did not have (durian, soursop, guava, clementine, blood orange,
cantaloupe, honeydew, pomelo, cranberries, blackcurrants, elderberries, sea buckthorn, cloudberry, finger lime, a mango turned
inside out, a coconut with a straw, avocado halves, limes and a punnet of blueberries), and ones it knows in another shape (a bunch
of bananas, a square watermelon, pineapple rings, an apple with a worm and a fruit salad).

All of them are this project's own drawings, made from simple shapes only (no outside artwork, no brand, logo or
character). The rest of the theme is draw_fruits.py's. The levels are played by measured difficulty, not in this order.

Colours too close together merge into one when a picture is made into a level, so the script stops if any two colours
of a picture are nearer than MIN_DISTANCE (RGB).

    python3 Tools/level-art/draw_fruits_to_150.py LevelSources/fruits

Needs Pillow.
"""
import math, os, sys

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from draw_mothers_day import CREAM, CORAL, close_pairs
from draw_birthday import (RED, DRED, PINK, GOLD, YEL, GRN, DGRN, LGRN, BRN, DBRN, TAN, SKY, BLUE, NAVY, LBLUE, PURP, DPURP, LPURP, TEAL,
                           INK, WHT, ORG)
from draw_animals_more import RUST, ROSE
from draw_animals_to_200 import leaf, thick
from draw_cars_to_200 import Pic, at
from draw_food_street import checks, table

NAMES = {'durian': 'Durian', 'soursop': 'Soursop', 'pink-guava': 'Pink Guava', 'peeled-clementine': 'Peeled Clementine',
         'blood-orange': 'Blood Orange', 'cantaloupe': 'Cantaloupe', 'honeydew': 'Honeydew', 'pomelo': 'Pomelo',
         'cranberry-bog': 'Cranberry Bog', 'blackcurrants': 'Blackcurrants', 'elderberries': 'Elderberries',
         'sea-buckthorn': 'Sea Buckthorn', 'cloudberry': 'Cloudberry', 'finger-lime': 'Finger Lime', 'mango-hedgehog': 'Mango Hedgehog',
         'coconut-with-a-straw': 'Coconut with a Straw', 'avocado-halves': 'Avocado Halves', 'limes-and-mint': 'Limes and Mint',
         'blueberry-punnet': 'Punnet of Blueberries', 'banana-bunch': 'Bunch of Bananas', 'square-watermelon': 'Square Watermelon',
         'pineapple-rings': 'Pineapple Rings', 'apple-with-a-worm': 'Apple with a Worm', 'fruit-salad': 'Fruit Salad'}
ORDER = list(NAMES)
BACK = {'durian': TEAL, 'soursop': CORAL, 'pink-guava': YEL, 'peeled-clementine': BLUE, 'blood-orange': TEAL, 'cantaloupe': SKY,
        'honeydew': PURP, 'pomelo': LPURP, 'cranberry-bog': SKY, 'blackcurrants': YEL, 'elderberries': SKY, 'sea-buckthorn': BLUE,
        'cloudberry': LBLUE, 'finger-lime': CREAM, 'mango-hedgehog': TEAL, 'coconut-with-a-straw': SKY, 'avocado-halves': CORAL,
        'limes-and-mint': LBLUE, 'blueberry-punnet': PINK, 'banana-bunch': PURP, 'square-watermelon': ORG, 'pineapple-rings': TEAL,
        'apple-with-a-worm': SKY, 'fruit-salad': NAVY}


def dot(p, x, y, c, w=1, h=1): p.rect((round(x), round(y), round(x) + w - 1, round(y) + h - 1), c)


def citrus(p, x, y, r, rind, pith, flesh, n=9, edge=2, first=0):            # a fruit cut across: rind, pith and n wedges of flesh
    p.circle(x, y, r, rind); p.circle(x, y, r - 1, pith); p.circle(x, y, r - edge - 1, flesh)
    for k in range(n): p.line([(x, y), at(x, y, first + k * 360 / n, r - edge - 1)], pith, 1)
    p.circle(x, y, 1, pith)


def durian(p):
    table(p, 39, BRN, TAN)
    for a in range(0, 360, 15): p.poly([at(21, 23, a - 8, 17), at(21, 23, a, 22), at(21, 23, a + 8, 17)], DGRN)     # thorns all round
    p.circle(21, 23, 18, DGRN)
    for y in range(9, 40, 6):
        for x in range(4 + (y // 6 % 2) * 4, 40, 8):
            if math.hypot(x - 21, y - 23) < 18: p.poly([(x - 3, y + 2), (x, y - 3), (x + 3, y + 2)], GRN); dot(p, x - 1, y - 1, LGRN, 2)
    thick(p, [(21, 6), (20, 1)], BRN, 4)
    p.poly([(22, 13), (29, 15), (34, 22), (34, 29), (28, 35), (21, 35), (18, 28), (19, 19)], WHT)   # split open
    for x, y in ((25, 20), (27, 29)): p.ell((x - 5, y - 4, x + 5, y + 4), GOLD); p.ell((x - 4, y - 4, x + 3, y + 2), YEL)   # the pods in it
    p.ell((33, 35, 46, 44), GOLD); p.ell((34, 35, 44, 42), YEL); p.ell((38, 37, 42, 40), BRN)                        # one taken out, its seed
    leaf(p, 46, 2, -13, 8, LGRN, GRN)


def soursop(p):
    table(p, 40, TEAL, WHT); thick(p, [(18, 8), (20, 1)], BRN, 3); leaf(p, 20, 4, 14, -3, DGRN, LGRN)
    p.ell((1, 6, 31, 34), DGRN); p.poly([(2, 24), (30, 24), (22, 41), (13, 43)], DGRN); p.ell((3, 8, 27, 31), GRN); p.poly([(5, 25), (26, 25), (19, 39), (13, 40)], GRN)
    for i, y in enumerate(range(12, 40, 5)):
        for x in range(6 + (i % 2) * 3, 28, 6):
            if x < 29 - max(0, y - 24) * .7 and x > 3 + max(0, y - 24) * .5: p.line([(x, y), (x + 1, y - 2)], LGRN, 1); dot(p, x, y + 1, DGRN)   # soft spines
    p.ell((21, 15, 46, 42), DGRN); p.ell((22, 16, 45, 41), LGRN); p.ell((24, 18, 43, 39), WHT)                      # one cut across
    for a in range(0, 360, 45): dot(p, *at(32.5, 27.5, a, 6.4), INK, 2, 3)
    for a in range(22, 360, 45): p.line([at(33.5, 28.5, a, 4), at(33.5, 28.5, a, 9)], CREAM, 1)
    p.ell((31, 26, 35, 30), CREAM)


def pink_guava(p):
    table(p, 36, CORAL, WHT); thick(p, [(17, 10), (20, 3)], BRN, 2); leaf(p, 20, 5, 15, -3, DGRN, GRN); leaf(p, 18, 6, -15, 1, GRN, DGRN)
    p.circle(17, 21, 13, GRN); p.circle(16, 20, 11, LGRN); p.ell((9, 12, 14, 16), WHT); p.rect((15, 32, 19, 34), BRN)   # a whole one
    for x, y, r in ((33, 27, 13), (15, 37, 10)):                                                                  # and the two halves
        p.circle(x, y, r, GRN); p.circle(x, y, r - 1, LGRN); p.circle(x, y, r - 2, ROSE); p.circle(x, y, r - 4, PINK); p.circle(x, y, 2, ROSE)
        for a in range(0, 360, 36): dot(p, *at(x - .5, y - .5, a, r * .47), CREAM, 2, 1)
    leaf(p, 29, 46, 15, -3, GRN, DGRN)


def peeled_clementine(p):
    for a in range(0, 360, 60): p.poly([at(23, 24, a - 30, 10), at(23, 24, a - 22, 19), at(23, 24, a, 25), at(23, 24, a + 22, 19), at(23, 24, a + 30, 10)], ORG); p.poly([at(23, 24, a - 24, 10), at(23, 24, a - 17, 18), at(23, 24, a, 22), at(23, 24, a + 17, 18), at(23, 24, a + 24, 10)], CREAM)   # the peel, opened like a flower
    p.circle(23, 24, 13, RUST); p.circle(23, 24, 12, ORG)
    for k in range(9):                                                                                            # its segments
        a = k * 40 - 90; p.line([at(23, 24, a, 2), at(23, 24, a, 12)], CREAM, 1); p.line([at(23, 24, a + 20, 6), at(23, 24, a + 20, 10)], GOLD, 2)
    p.circle(23, 24, 2, WHT)
    thick(p, [(3, 42), (6, 44), (10, 43)], RUST, 7); thick(p, [(3, 41), (6, 43), (10, 42)], GOLD, 5); p.line([(3, 41), (6, 43), (10, 42)], CREAM, 1)   # one aside
    leaf(p, 47, 1, -14, 7, GRN, LGRN); leaf(p, 47, 4, -7, 12, DGRN, GRN)


def blood_orange(p):
    checks(p, 34, WHT, LBLUE); thick(p, [(13, 8), (14, 2)], BRN, 2); leaf(p, 14, 4, 14, -2, DGRN, LGRN)
    p.circle(14, 21, 14, RUST); p.circle(13, 20, 12, ORG); p.ell((3, 18, 17, 32), RED); p.ell((5, 11, 10, 15), YEL); [dot(p, x, y, RUST) for x, y in ((14, 12), (19, 17), (21, 23), (17, 9), (22, 13))]
    citrus(p, 31, 29, 16, ORG, CREAM, DRED, 10)
    for k in range(10):
        if k % 3 != 1: a = k * 36 + 18; p.line([at(31, 29, a, 6), at(31, 29, a, 10)], RED, 3)                       # paler in places
    p.chord((2, 32, 22, 52), 180, 360, ORG); p.chord((3, 33, 21, 51), 180, 360, CREAM); p.chord((5, 35, 19, 49), 180, 360, RED); [p.line([(12, 43), at(12, 43, a, 8)], CREAM, 1) for a in (-135, -90, -45)]; p.rect((2, 43, 22, 47), WHT)
    dot(p, 9, 45, DRED, 2, 2); dot(p, 15, 46, DRED, 2)


def cantaloupe(p):
    table(p, 35, GRN, LGRN); p.circle(17, 19, 17, BRN); p.circle(17, 19, 16, TAN)
    for k in (-14, -8, -2, 4, 10): p.arc((17 - abs(k) - 1, 3, 17 + abs(k) + 1, 35), 90 if k < 0 else 270, 270 if k < 0 else 90, GRN, 1)   # its ribs
    for i, y in enumerate(range(5, 34, 4)):
        for x in range(4 + (i % 2) * 3, 32, 6):
            if math.hypot(x - 17, y - 19) < 14: p.line([(x - 1, y), (x + 1, y - 1), (x + 2, y + 1)], CREAM, 1)        # the net over it
    thick(p, [(17, 3), (16, 0)], DGRN, 3)
    p.circle(32, 29, 15, BRN); p.circle(32, 29, 14, CREAM); p.circle(32, 29, 13, LGRN); p.circle(32, 29, 12, ORG); p.circle(32, 29, 7, GOLD); p.circle(32, 29, 5, RUST)
    for a in range(0, 360, 40): x, y = at(31.5, 28.5, a, 5.3); p.rect((x - 1, y, x + 1, y + 1), CREAM)                # seeds
    p.poly([(1, 35), (5, 42), (13, 46), (22, 45), (26, 42), (16, 42), (8, 38)], ORG); p.line([(1, 36), (5, 43), (13, 47), (23, 46)], CREAM, 2)   # a slice


def honeydew(p):
    checks(p, 34, LPURP, WHT); p.circle(15, 17, 15, LGRN); p.circle(14, 16, 13, CREAM); p.ell((5, 7, 11, 12), WHT); thick(p, [(15, 3), (17, 0)], DGRN, 3); leaf(p, 18, 2, 15, 2, GRN, DGRN)
    p.ell((13, 13, 47, 43), GRN); p.ell((14, 14, 46, 42), CREAM); p.ell((16, 16, 44, 40), LGRN); p.ell((22, 21, 38, 35), YEL); p.ell((25, 24, 35, 32), GOLD)
    for x, y in ((24, 27), (27, 23), (32, 22), (36, 26), (36, 30), (31, 33), (26, 32), (29, 27), (33, 28)): p.rect((x - 1, y, x + 1, y), WHT)   # seeds
    p.poly([(0, 33), (4, 41), (12, 46), (22, 46), (12, 41), (6, 34)], LGRN); p.line([(0, 34), (4, 42), (12, 47), (22, 47)], GRN, 1)
    for x, y in ((39, 44), (30, 45)): p.circle(x, y, 2, LGRN); dot(p, x - 1, y - 1, WHT)                              # two melon balls


def pomelo(p):
    table(p, 40, BLUE, WHT); leaf(p, 12, 6, 16, -4, GRN, DGRN); leaf(p, 11, 5, -11, -3, DGRN, GRN)
    p.circle(13, 21, 15, GOLD); p.circle(12, 20, 13, YEL); p.ell((3, 10, 9, 15), WHT); [dot(p, x, y, GOLD) for x, y in ((12, 13), (17, 17), (9, 21), (14, 26), (6, 26), (19, 11))]
    citrus(p, 30, 27, 17, GOLD, WHT, ROSE, 11, 4)                                                                  # the thick white pith
    for k in range(11): a = (k + .5) * 360 / 11; p.line([at(30, 27, a, 6), at(30, 27, a, 11)], PINK, 2)
    for a in (50, 180, 310): dot(p, *at(30, 27, a, 5), CREAM, 2)
    p.chord((0, 36, 20, 56), 180, 360, GOLD); p.chord((1, 37, 19, 55), 180, 360, WHT); p.chord((4, 40, 16, 52), 180, 360, PINK); [p.line([(10, 46), at(10, 46, a, 6)], WHT, 1) for a in (-130, -90, -50)]   # half a slice


def cranberry_bog(p):
    [p.ell((x - 6, y - 7, x + 6, y + 8), c) for x, y, c in ((4, 9, ORG), (14, 11, GRN), (24, 10, GOLD), (33, 13, RED), (44, 13, GRN))]   # an autumn wood
    p.rect((0, 14, 47, 47), BLUE); p.rect((0, 14, 47, 15), DGRN); [p.line([(x, y), (x + 5, y)], LBLUE, 1) for x, y in ((3, 18), (18, 17), (33, 19), (41, 17))]
    for i, y in enumerate(range(22, 48, 5)):                                                                      # berries afloat, larger nearer
        r = 2 if y < 31 else 3; s = 2 * r + 1
        for k, x in enumerate(range(-1 + (i % 2) * 3, 50, s)):
            p.circle(x, y, r, DRED); p.circle(x, y, r - 1, RED); dot(p, x - 1, y - 1, WHT)
    thick(p, [(47, 12), (33, 27)], TAN, 3); p.poly([(17, 27), (34, 24), (37, 33), (20, 37)], BRN); p.poly([(19, 29), (33, 26), (35, 32), (21, 35)], DBRN)   # a wooden scoop
    for x, y in ((23, 31), (27, 30), (31, 29), (26, 33), (31, 32)): p.circle(x, y, 1, RED); dot(p, x - 1, y - 1, WHT)
    [p.line([(20 + k * 4, 37 - k), (21 + k * 4, 40 - k)], TAN, 1) for k in range(5)]                                 # its teeth


def blackcurrants(p):
    p.rect((0, 0, 47, 3), BRN); p.line([(0, 4), (47, 2)], DBRN, 1)
    for x, y, s, c, v in ((12, 7, 1, GRN, LGRN), (37, 7, 1, DGRN, GRN)):                                          # lobed leaves
        for dx, dy in ((-13, 2), (-8, 12), (0, 15), (8, 12), (13, 2)): leaf(p, x, y - 4, dx, dy, c, v)
        p.circle(x, y, 4, c)
    for x, top, n in ((9, 12, 5), (25, 5, 7), (40, 13, 5)):
        p.line([(x, top - 8), (x, top + n * 5)], GRN, 1)
        for k in range(n):
            w = 5 if k < n - 2 else 3 if k < n - 1 else 0
            for dx in ({-w, w}): a, b = x + dx, top + 3 + k * 6; p.circle(a, b, 4 if k < n - 2 else 3, INK); p.circle(a, b, 2, DPURP); dot(p, a - 2, b - 2, WHT, 2); dot(p, a, b + 3, TAN, 1, 2)
    leaf(p, 2, 47, 10, -5, GRN, LGRN)


def elderberries(p):
    p.ell((-8, 36, 30, 60), LGRN); p.ell((20, 39, 58, 60), GRN); thick(p, [(24, 47), (24, 34)], DRED, 2)
    leaf(p, 24, 42, -20, -4, DGRN, LGRN); leaf(p, 24, 42, 20, -4, DGRN, LGRN)
    tips = [(5, 21), (12, 13), (20, 8), (29, 8), (37, 13), (43, 21), (12, 26), (20, 20), (29, 20), (36, 26), (24, 28)]
    for x, y in tips: p.line([(24, 36), ((24 + x) / 2, (40 + y) / 2), (x, y)], RED, 1)                               # a red umbrella of stalks
    for i, (x, y) in enumerate(tips):
        for dx, dy in ((-3, 1), (3, 1), (0, -3), (0, 3)): p.circle(x + dx, y + dy, 2, INK if (i + dx) % 2 else DPURP)
        for dx, dy in ((-3, 1), (3, 1), (0, -3)): dot(p, x + dx - 1, y + dy - 1, LPURP if i % 3 else WHT)
    dot(p, 41, 5, WHT, 6, 2); dot(p, 43, 3, WHT, 4, 2); dot(p, 1, 7, WHT, 6, 2); dot(p, 2, 5, WHT, 3, 2)


def sea_buckthorn(p):
    p.poly([(0, 46), (30, 44), (47, 41), (47, 47), (0, 47)], CREAM)                                                  # a dune
    p.ell((3, 3, 12, 8), WHT); p.ell((8, 1, 17, 8), WHT); dot(p, 3, 6, WHT, 15, 3)
    thick(p, [(0, 43), (16, 30), (30, 18), (47, 5)], RUST, 3)
    for t in range(7):                                                                                           # narrow leaves
        x, y = 4 + t * 6.9, 40 - t * 5.7; leaf(p, x, y, -6, -15, LGRN, DGRN); leaf(p, x, y, 7, 15, LGRN, DGRN)
    for t in range(6):                                                                                           # berries crowded on the branch
        for k, (dx, dy) in enumerate(((-3, -5), (4, 4), (5, -4), (-4, 3))):
            x, y = round(5 + t * 7.4 + dx), round(38 - t * 6.1 + dy); p.circle(x, y, 4, RUST); p.circle(x, y, 3, ORG if (t + k) % 3 else GOLD); dot(p, x - 1, y - 2, WHT, 2)


def cloudberry(p):
    p.rect((0, 29, 47, 47), GRN); p.ell((-6, 24, 20, 36), TEAL); p.ell((16, 25, 54, 37), TEAL); p.ell((31, 41, 50, 46), SKY); p.ell((-4, 42, 12, 46), SKY)   # a bog with its pools
    thick(p, [(24, 46), (24, 26)], RUST, 2)
    for x, y in ((11, 36), (37, 36)):                                                                              # round-lobed leaves
        for dx, dy in ((-6, 2), (-5, -4), (0, -6), (5, -4), (6, 2)): p.circle(x + dx, y + dy, 4, DGRN)
        for dx, dy in ((-7, 2), (-5, -5), (0, -7), (5, -5), (7, 2)): p.line([(x, y + 3), (x + dx, y + dy)], LGRN, 1)
        p.line([(x, y + 4), (24, 44)], RUST, 1)
    for a in (160, 200, 340, 20, 180, 0): p.poly([(24, 24), at(24, 24, a - 8, 8), at(24, 24, a, 17), at(24, 24, a + 8, 8)], RED)   # the red calyx
    for x, y in ((24, 6), (17, 9), (31, 9), (12, 16), (20, 14), (28, 14), (36, 16), (15, 22), (24, 21), (33, 22)):    # plump drupelets
        p.circle(x, y, 5, RUST); p.circle(x, y, 4, ORG); p.circle(x - 1, y - 1, 2, GOLD); dot(p, x - 2, y - 2, WHT)


def finger_lime(p):
    table(p, 38, TAN, BRN)
    a = [(4, 9), (16, 5), (30, 7), (44, 13)]; thick(p, a, DGRN, 10); thick(p, [(x, y - 1) for x, y in a], GRN, 7); p.line([(7, 6), (17, 3), (29, 5)], LGRN, 2); p.rect((0, 7, 2, 10), BRN)
    b = [(4, 24), (14, 20), (25, 21)]; thick(p, b, DPURP, 11); thick(p, [(x, y - 1) for x, y in b], PURP, 8); p.line([(6, 20), (15, 16), (23, 17)], LPURP, 2)
    p.ell((21, 15, 32, 28), DPURP); p.ell((22, 16, 31, 27), LGRN); p.ell((23, 17, 30, 26), WHT)                       # cut, its pearls falling out
    pearls = [(26, 19), (27, 23), (31, 22), (35, 20), (34, 25), (38, 24), (30, 28), (35, 30), (40, 29), (43, 25), (38, 34), (32, 33), (43, 34), (27, 33), (36, 39), (42, 40), (30, 38), (24, 38)]
    for i, (x, y) in enumerate(pearls): p.circle(x, y, 2, (PINK, CORAL, PINK, RED)[i % 4]); dot(p, x - 1, y - 1, WHT)
    p.circle(10, 38, 8, DGRN); p.circle(10, 38, 7, LGRN); p.circle(10, 38, 5, WHT); [dot(p, *at(9.5, 37.5, k * 60, 3.2), PINK, 2, 2) for k in range(6)]; dot(p, 9, 37, CORAL, 2, 2)   # a round slice
    leaf(p, 47, 1, -10, 5, DGRN)


def mango_hedgehog(p):
    table(p, 38, CREAM, WHT); thick(p, [(11, 6), (12, 1)], BRN, 2); leaf(p, 12, 3, 17, -1, DGRN, LGRN)
    p.ell((0, 4, 27, 29), RUST); p.ell((1, 4, 25, 26), ORG); p.ell((2, 5, 15, 20), RED); p.ell((12, 13, 25, 27), GOLD); p.ell((5, 7, 10, 12), CORAL)   # a whole one
    p.poly([(5, 31), (43, 31), (37, 42), (29, 45), (18, 45), (10, 42)], RUST); p.poly([(7, 32), (41, 32), (35, 41), (28, 43), (19, 43), (12, 41)], RED)
    p.poly([(5, 33), (5, 25), (9, 17), (13, 9), (38, 9), (42, 17), (46, 25), (46, 33)], RUST)
    for y, n in ((10, 3), (18, 4), (26, 5)):                                                                       # cubes standing out of the skin
        for k in range(n): x = 26 - n * 4 + k * 8; p.rect((x, y, x + 6, y + 6), ORG); p.rect((x, y, x + 5, y + 6), GOLD); p.rect((x, y, x + 6, y + 1), YEL)
    leaf(p, 47, 47, -9, -7, GRN, DGRN)


def coconut_with_a_straw(p):
    p.circle(7, 7, 5, YEL); p.rect((0, 24, 47, 35), BLUE); [p.line([(x, y), (x + 6, y)], LBLUE, 1) for x, y in ((1, 27), (38, 26), (3, 32), (41, 31))]; p.rect((0, 35, 47, 47), CREAM); p.line([(0, 35), (47, 35)], WHT, 1)
    thick(p, [(19, 22), (13, 6), (7, 3)], RED, 3); [dot(p, x, y, WHT, 3, 2) for x, y in ((9, 3), (13, 8), (15, 13), (17, 18))]   # a striped straw
    p.line([(28, 22), (37, 5)], BRN, 1)
    for k, c in enumerate((PINK, YEL, PINK, YEL, PINK)): p.poly([(37, 3), (24 + k * 5, 13 + (k - 1) * 1), (29 + k * 5, 13 + k * 1)], c)   # a paper umbrella
    p.circle(23, 31, 15, DBRN); p.circle(23, 31, 14, BRN); [p.line([(x, y), (x + 2, y + 4)], TAN, 1) for x, y in ((12, 32), (17, 36), (23, 38), (29, 36), (33, 31), (15, 40), (27, 42), (21, 33))]
    p.ell((9, 17, 37, 30), DBRN); p.ell((10, 18, 36, 29), WHT); p.ell((13, 20, 33, 27), LBLUE); thick(p, [(19, 23), (18, 19)], RED, 3)
    p.circle(43, 43, 5, DBRN); p.circle(43, 43, 4, WHT); p.circle(43, 43, 2, LBLUE)                                 # a small one cut open
    p.ell((2, 41, 9, 46), PINK); [p.line([(5, 46), (x, 41)], CORAL, 1) for x in (3, 5, 8)]                             # a shell


def avocado(p, x, y, s, pit):                                               # half an avocado, its middle at (x, y)
    for d, c in ((0, DGRN), (1.5, GRN), (3, LGRN), (5, YEL)): p.circle(x, round(y + 5 * s), round(11 * s - d), c); p.poly([(x - 9 * s + d, y + 1 * s), (x - 5 * s + d * .7, y - 11 * s + d), (x, y - 14 * s + d), (x + 5 * s - d * .7, y - 11 * s + d), (x + 9 * s - d, y + 1 * s)], c)
    r = round(5 * s); p.circle(x, round(y + 5 * s), r, pit)


def avocado_halves(p):
    table(p, 39, LBLUE, WHT)
    avocado(p, 13, 17, 1.05, DBRN); p.circle(13, 22, 4, BRN); dot(p, 10, 19, TAN, 3, 2)                              # the one with the stone
    avocado(p, 34, 26, 1.05, GOLD); p.circle(34, 32, 3, TAN)                                                         # and its hollow
    p.ell((1, 37, 19, 47), DGRN); p.ell((2, 38, 15, 45), GRN); [dot(p, x, y, LGRN, 2) for x, y in ((5, 40), (9, 39), (12, 42), (7, 43))]   # another, whole
    leaf(p, 46, 1, -18, 3, GRN, DGRN); leaf(p, 46, 2, -9, 9, DGRN, GRN)
    p.circle(43, 44, 3, RED); dot(p, 41, 42, WHT, 2); p.circle(27, 45, 2, RED); dot(p, 26, 44, WHT)


def limes_and_mint(p):
    [p.rect((x, 0, x, 47), WHT) for x in range(7, 48, 12)]; [p.rect((0, y, 47, y), WHT) for y in range(9, 40, 12)]; table(p, 37, TAN, BRN)   # tiles and a board
    p.ell((2, 6, 30, 28), DGRN); p.ell((3, 6, 29, 26), GRN); p.rect((29, 15, 32, 19), DGRN); p.rect((0, 15, 3, 18), BRN); p.ell((7, 9, 14, 13), LGRN); [dot(p, x, y, DGRN) for x, y in ((18, 11), (23, 15), (12, 18), (18, 21), (24, 21), (8, 20))]
    citrus(p, 31, 29, 14, DGRN, CREAM, LGRN, 9)
    for k in range(9): a = k * 40 + 20; p.line([at(31, 29, a, 5), at(31, 29, a, 9)], GRN if k % 2 else YEL, 1)
    p.chord((1, 26, 19, 46), 0, 180, DGRN); p.chord((2, 27, 18, 44), 0, 180, CREAM); p.chord((4, 28, 16, 42), 0, 180, LGRN); [p.line([(10, 36), at(10, 36, a, 6)], CREAM, 1) for a in (45, 90, 135)]; p.rect((1, 35, 19, 36), YEL)
    for x, y, a, b in ((39, 4, 7, 4), (43, 11, 4, 6), (25, 43, 6, 3)): p.ell((x - a, y - b, x + a, y + b), TEAL); p.line([(x - a + 1, y + (b > a) * 0), (x + a - 1, y)] if a > b else [(x, y - b + 1), (x, y + b - 1)], DGRN, 1)   # mint
    [p.line([(x, 2), (x + 2, 4), (x, 6)], DGRN, 1) for x in (35, 40)]; [p.line([(41, y), (43, y + 2), (45, y)], DGRN, 1) for y in (8, 12)]; [p.line([(x, 41), (x + 2, 43), (x, 45)], DGRN, 1) for x in (21, 26)]


def blueberry_punnet(p):
    checks(p, 36, WHT, CORAL)
    rows = [(12, (16, 24, 32)), (18, (8, 16, 24, 32, 40)), (24, (5, 12, 20, 28, 36, 43))]
    for j, (y, xs) in enumerate(rows):
        for k, x in enumerate(xs):                                                                               # each with its little crown
            p.circle(x, y, 5, NAVY); p.circle(x, y, 4, PURP if (j + k) % 3 == 1 else BLUE)
            if (j + k) % 2: p.circle(x, y, 1, NAVY); [dot(p, x + a, y + b, NAVY) for a, b in ((-2, -2), (2, -2), (-2, 2), (2, 2))]
            else: dot(p, x - 2, y - 3, LBLUE, 3); dot(p, x - 3, y - 2, LBLUE, 1, 2)
    p.poly([(1, 25), (46, 25), (41, 43), (6, 43)], BRN); p.rect((0, 24, 47, 27), TAN)                                # a wooden punnet
    for i, y in enumerate(range(29, 43, 5)): [p.rect((x, y, x + 4, y + 3), TAN if (x // 6 + i) % 2 else CREAM) for x in range(5 + i, 41 - i, 6)]
    leaf(p, 24, 9, -14, -5, GRN, DGRN); leaf(p, 24, 9, 14, -6, DGRN, GRN)
    for x, y in ((4, 43), (43, 44)): p.circle(x, y, 3, NAVY); p.circle(x, y, 2, BLUE); dot(p, x - 1, y - 1, LBLUE)


def banana_bunch(p):
    table(p, 42, TEAL, LPURP); p.ell((4, 40, 44, 46), DPURP)
    for k, b in enumerate(([(35, 7), (43, 17), (42, 30), (35, 40)], [(33, 7), (36, 20), (32, 32), (23, 41)], [(31, 7), (28, 19), (21, 30), (11, 37)], [(29, 7), (20, 15), (12, 22), (4, 24)])):   # four of them from one stalk
        c = GOLD if k == 0 else YEL; thick(p, b, RUST, 11); thick(p, b, c, 9); p.line([(x + 2, y + 2) for x, y in b], ORG if k == 0 else GOLD, 2)
        x, y = b[-1]; p.rect((x - 4, y + 1, x - 1, y + 4), DBRN)
    p.poly([(27, 2), (38, 2), (39, 10), (26, 10)], GRN); p.poly([(29, 0), (38, 0), (37, 3), (30, 3)], DBRN); p.line([(30, 5), (29, 9)], LGRN, 2); p.line([(35, 5), (36, 9)], LGRN, 1)
    for x, y in ((17, 16), (24, 24), (34, 27), (19, 31), (29, 15), (41, 23)): dot(p, x, y, BRN, 2); dot(p, x + 1, y + 2, BRN)   # ripe spots


def square_watermelon(p):
    table(p, 41, TAN, BRN)
    p.poly([(3, 14), (13, 5), (41, 5), (31, 14)], LGRN); p.poly([(31, 14), (41, 5), (41, 32), (31, 42)], DGRN); p.rrect((2, 14, 31, 42), 3, GRN)
    for x in range(5, 31, 7): p.line([(x, 15), (x + 2, 21), (x - 1, 27), (x + 2, 34), (x, 41)], DGRN, 3); p.line([(x, 14), (x + 10, 5)], GRN, 2)   # stripes over two faces
    for y in (12, 20, 28): p.line([(33, y + 2), (36, y + 1), (40, y - 4)], GRN, 2)
    thick(p, [(22, 9), (21, 4), (26, 1)], BRN, 3); p.rrect((5, 17, 8, 24), 1, WHT)
    p.poly([(22, 46), (46, 46), (46, 22)], DGRN); p.poly([(25, 45), (45, 45), (45, 25)], WHT); p.poly([(29, 44), (44, 44), (44, 29)], RED)   # a corner cut off
    for x, y in ((41, 34), (37, 39), (42, 40), (34, 42), (40, 43)): dot(p, x, y, INK, 1, 2)
    leaf(p, 26, 2, 13, 1, DGRN)


def pineapple_rings(p):
    for dx, dy, c in ((-20, -3, DGRN), (20, -3, DGRN), (-15, -9, GRN), (15, -9, GRN), (-7, -13, DGRN), (7, -13, DGRN), (0, -14, GRN)): leaf(p, 23, 14, dx, dy, c, LGRN)
    p.ell((9, 9, 38, 40), RUST); p.ell((10, 10, 37, 39), GOLD); [dot(p, x, y, RUST) for x in range(11, 37) for y in range(11, 38) if math.hypot((x - 23.5) / 13.5, (y - 24.5) / 14.5) < 1 and ((x + y) % 6 == 0 or (x - y) % 6 == 0)]   # the fruit behind
    p.ell((-2, 27, 49, 47), BLUE); p.ell((0, 27, 47, 45), WHT)
    for x, y in ((11, 32), (36, 32), (23, 36)):                                                                    # three rings on a plate
        p.circle(x, y, 10, ORG); p.circle(x, y, 9, YEL)
        for a in range(0, 360, 30): p.line([at(x, y, a, 5), at(x, y, a, 8)], GOLD, 1)
        p.circle(x, y, 3, ORG); p.circle(x, y, 2, WHT)
    p.circle(23, 35, 3, RED); dot(p, 22, 33, PINK, 2); p.line([(24, 32), (27, 27)], DGRN, 1)                          # a cherry in the middle
    for x in (3, 44): p.circle(x, 42, 2, RED); dot(p, x - 1, 41, PINK)


def apple_with_a_worm(p):
    p.ell((-10, 35, 34, 60), LGRN); p.ell((14, 37, 60, 60), GRN); thick(p, [(23, 12), (25, 2)], BRN, 3); leaf(p, 25, 6, 15, -4, DGRN, LGRN)
    p.ell((3, 9, 29, 40), DRED); p.ell((18, 9, 44, 40), DRED); p.ell((8, 20, 39, 44), DRED); p.ell((4, 9, 28, 37), RED); p.ell((18, 9, 41, 37), RED); p.ell((10, 20, 36, 42), RED)
    p.ell((18, 9, 29, 14), DRED); p.ell((8, 13, 14, 21), CORAL); dot(p, 10, 14, WHT, 2, 3)
    p.circle(30, 27, 6, DBRN); p.circle(31, 26, 4, INK)                                                            # the hole and who lives there
    w = [(30, 27), (34, 23), (39, 25), (42, 20), (41, 14)]; thick(p, w, DGRN, 7); thick(p, w, YEL, 5); [p.line([(x - 1, y - 2), (x + 1, y + 2)], GRN, 1) for x, y in ((33, 24), (37, 24), (41, 22))]
    p.circle(41, 13, 5, DGRN); p.circle(41, 13, 4, YEL); p.rect((39, 11, 40, 13), INK); p.rect((43, 11, 44, 13), INK); p.line([(40, 16), (43, 16)], RED, 1); p.line([(39, 8), (38, 6)], DGRN, 1); p.line([(43, 8), (45, 6)], DGRN, 1)
    for x in (4, 9, 40, 45): p.line([(x, 47), (x - 1, 41)], DGRN, 1); p.line([(x + 2, 47), (x + 3, 43)], DGRN, 1)
    p.ell((1, 3, 10, 7), WHT); p.ell((5, 1, 14, 7), WHT)


def fruit_salad(p):
    for x, y in ((3, 4), (43, 3), (6, 15), (45, 14)): dot(p, x, y, LPURP, 2, 2)
    table(p, 43, PURP, LPURP)
    p.circle(9, 21, 7, BRN); p.circle(9, 21, 6, LGRN); p.circle(9, 21, 2, WHT); [dot(p, *at(8.5, 20.5, a, 4), NAVY) for a in range(0, 360, 45)]   # kiwi
    citrus(p, 37, 19, 8, ORG, CREAM, GOLD, 8, 1)                                                                     # orange
    p.poly([(15, 10), (21, 6), (28, 10), (27, 17), (21, 23), (16, 17)], RED); [dot(p, x, y, YEL) for x, y in ((18, 12), (22, 10), (25, 13), (20, 16), (23, 18))]; leaf(p, 21, 8, -6, -4, GRN); leaf(p, 21, 8, 6, -5, GRN); leaf(p, 21, 8, 0, -7, GRN)   # strawberry
    for x, y in ((16, 22), (29, 21), (4, 27), (43, 26)): p.circle(x, y, 3, BLUE); dot(p, x - 1, y - 2, LBLUE, 2)       # blueberries
    for x, y in ((23, 23), (35, 27)): p.circle(x, y, 4, YEL); p.circle(x, y, 2, CREAM); dot(p, x, y, BRN)             # banana
    for x, y in ((12, 28), (29, 28)): p.circle(x, y, 3, PURP); dot(p, x - 1, y - 2, LPURP, 2)                          # grapes
    p.chord((1, 4, 46, 46), 8, 172, LBLUE); p.rect((1, 26, 46, 29), WHT)                                            # a glass bowl
    for x, y, c in ((9, 33, LGRN), (15, 36, RED), (22, 33, GOLD), (29, 37, LGRN), (35, 33, RED), (22, 40, PURP), (40, 31, YEL)): p.rrect((x - 3, y - 2, x + 2, y + 2), 1, c)
    p.rect((17, 44, 30, 46), LBLUE); p.line([(5, 32), (9, 39)], WHT, 1)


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


if __name__ == '__main__': main(sys.argv[1] if len(sys.argv) > 1 else 'LevelSources/fruits')

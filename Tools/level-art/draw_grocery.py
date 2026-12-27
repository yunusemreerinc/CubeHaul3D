"""Draws the Grocery theme's levels (LevelSources/grocery), one pixel per cube.

Twenty-four things from the shelves of a Turkish grocery, each on a 48 x 48 board: flour, sugar, bulgur, lentils and
chickpeas, chili flakes, the two oils, tea and coffee, yeast and baking powder, chips, ketchup and mustard, halva, the big
water jug, foil, film and zip bags, paper towels, chewing gum and matches.

All of them are this project's own drawings, made from simple shapes only (no outside artwork, no brand, logo or
character): a packet shows what is in it, never a name. The levels are played by measured difficulty, not in this order.

Colours too close together merge into one when a picture is made into a level, so the script stops if any two colours
of a picture are nearer than MIN_DISTANCE (RGB). The drawing tools are the Mother's Day theme's.

    python3 Tools/level-art/draw_grocery.py LevelSources/grocery

Needs Pillow.
"""
import math, os, sys

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from draw_mothers_day import Pic, CREAM, close_pairs
from draw_birthday import (RED, DRED, PINK, GOLD, YEL, GRN, DGRN, LGRN, BRN, TAN, SKY, BLUE, NAVY, LBLUE, PURP, LPURP, TEAL,
                           GREY, DGREY, LGREY, INK, WHT, ORG)

NAMES = {'flour': 'Bag of Flour', 'sugar-bag': 'Bag of Sugar', 'bulgur': 'Bulgur', 'lentils': 'Red and Green Lentils', 'chili-flakes': 'Chili Flakes',
         'sunflower-oil': 'Sunflower Oil', 'olive-oil': 'Olive Oil', 'tea-packet': 'Tea Packet', 'coffee-jar': 'Coffee Jar',
         'paper-towel': 'Paper Towel', 'chickpeas': 'Chickpeas', 'semolina': 'Semolina', 'yeast-packet': 'Yeast Packet',
         'baking-powder': 'Baking Powder', 'chips-bag': 'Bag of Chips', 'ketchup': 'Ketchup', 'mustard': 'Mustard',
         'chewing-gum': 'Chewing Gum', 'tahini-halva': 'Tahini Halva', 'water-jug': 'Water Jug', 'aluminium-foil': 'Aluminium Foil',
         'cling-film': 'Cling Film', 'zip-bag': 'Zip Bag', 'matches': 'Box of Matches'}
ORDER = list(NAMES)


def shelf(p, board, tags, y=41):                                           # the shelf at the bottom, a price tag for each colour
    p.rect((0, y, 47, 47), board); w = 48 // max(1, len(tags))
    for i, c in enumerate(tags): x = i * w + (w - 7) // 2; p.rect((x, y + 2, x + 6, 47), c)


def wheat(p, x, y, c, stem):                                               # an ear of wheat, its foot at (x, y)
    p.rect((x, y - 15, x, y), stem)
    for k in range(4): p.rect((x - 3, y - 14 + 3 * k, x - 1, y - 13 + 3 * k), c); p.rect((x + 1, y - 14 + 3 * k, x + 3, y - 13 + 3 * k), c)
    p.rect((x - 1, y - 18, x + 1, y - 15), c)


def crimp(p, x0, x1, y, c, back, up):                                      # a packet's zigzag edge
    p.rect((x0, y, x1, y + 2), c); [p.dot(x, y if up else y + 2, back) for x in range(x0, x1 + 1, 2)]


def flour(p):
    shelf(p, BRN, (WHT, BLUE, GOLD))
    p.poly([(9, 12), (36, 12), (38, 41), (7, 41)], WHT); p.rect((11, 4, 34, 12), WHT); p.rect((11, 7, 34, 8), LGREY); p.rect((9, 12, 36, 13), LGREY); p.rect((8, 33, 37, 37), BLUE); p.rect((9, 16, 36, 17), BLUE)
    p.circle(22, 24, 7, RED); wheat(p, 22, 31, GOLD, GOLD)
    p.ell((34, 34, 47, 44), CREAM); p.line([(40, 36), (46, 22)], RED, 3); p.circle(40, 35, 3, CREAM)   # a scoop of it
    p.rect((0, 0, 47, 2), BRN); p.rect((0, 3, 5, 20), GOLD); p.rect((0, 7, 5, 9), RED)


def sugar_bag(p):
    shelf(p, PURP, (WHT, PINK, RED))
    p.rrect((5, 8, 29, 42), 2, PINK); p.poly([(7, 8), (10, 2), (24, 2), (27, 8)], PINK); p.rect((9, 5, 25, 6), RED); p.ell((8, 16, 26, 34), WHT); p.rect((5, 37, 29, 38), WHT)
    p.poly([(12, 25), (17, 20), (22, 25), (17, 30)], LBLUE); p.rect((16, 24, 18, 26), WHT)   # a crystal
    for x, y in ((31, 33), (39, 33), (35, 25)): p.rect((x, y, x + 7, y + 7), WHT); p.rect((x + 6, y, x + 7, y + 7), LBLUE); p.rect((x, y + 6, x + 7, y + 7), LBLUE)   # cubes
    p.line([(33, 20), (46, 6)], GREY, 3); p.ell((29, 16, 38, 23), GREY); p.ell((31, 15, 37, 20), WHT)
    p.rect((0, 0, 47, 1), PURP); p.circle(41, 20, 1, WHT); p.circle(45, 26, 1, WHT)


def bulgur(p):
    shelf(p, GRN, (GOLD, WHT, RED))
    p.rrect((4, 7, 27, 42), 2, GOLD); crimp(p, 4, 27, 3, WHT, TEAL, True); p.rect((4, 6, 27, 9), WHT)
    for i in range(46): x, y = 6 + (i * 7 + i * i * 3) % 20, 11 + (i * 11) % 30; p.rect((x, y, x + 1, y), BRN if i % 3 else CREAM)
    p.rect((4, 19, 27, 32), WHT); p.rect((4, 19, 27, 20), RED); p.rect((4, 31, 27, 32), RED); p.chord((8, 19, 23, 33), 0, 180, GRN); p.ell((8, 23, 23, 28), GOLD)   # pilaf on its label
    p.chord((28, 22, 47, 50), 0, 180, WHT); p.rect((28, 35, 47, 37), RED); p.ell((28, 29, 47, 39), GOLD); p.circle(37, 30, 4, GOLD); [p.rect((x, y, x + 1, y), BRN) for x, y in ((34, 29), (39, 28), (37, 32), (32, 33), (42, 33), (36, 35))]; p.line([(43, 30), (47, 18)], BRN, 3)
    p.circle(39, 8, 6, YEL); p.rect((0, 0, 47, 1), GRN)


def lentils(p):
    p.rect((0, 40, 47, 47), BRN); p.rect((0, 40, 47, 41), GOLD)
    for x, c, d in ((0, ORG, RED), (25, GRN, LGRN)):
        p.rrect((x, 17, x + 22, 47), 4, TAN); p.ell((x, 9, x + 22, 25), c); p.rect((x, 21, x + 22, 25), TAN); p.rrect((x - 1, 20, x + 23, 24), 1, CREAM)
        for i in range(14): a = i * 2.4; r = 1.2 + i * .55; px, py = round(x + 11 + r * math.cos(a)), round(15 + r * .55 * math.sin(a)); p.rect((px, py, px + 1, py), d)
        p.rrect((x + 5, 29, x + 17, 40), 1, WHT); p.ell((x + 7, 31, x + 15, 38), c); p.ell((x + 9, 33, x + 12, 35), d)
    p.line([(14, 14), (22, 1)], GREY, 3); p.poly([(8, 11), (17, 9), (17, 17), (10, 18)], GREY); p.ell((9, 11, 15, 16), ORG)   # the scoop
    p.rect((33, 0, 47, 6), WHT); p.rect((35, 2, 45, 3), RED); p.rect((0, 0, 8, 4), GRN)


def chili_flakes(p):
    shelf(p, WHT, (RED, GRN, GOLD))
    p.rrect((5, 11, 27, 42), 3, LBLUE); p.rrect((7, 16, 25, 40), 2, RED); p.rrect((7, 3, 25, 11), 1, INK); p.rect((9, 5, 10, 9), WHT)
    for i in range(34): x, y = 8 + (i * 7) % 17, 17 + (i * 5) % 22; p.rect((x, y, x + (i % 2), y), (GOLD, DRED, DRED)[i % 3])
    p.rect((5, 23, 27, 33), WHT); p.poly([(9, 25), (14, 25), (22, 30), (13, 31)], RED); p.rect((8, 25, 10, 27), GRN)
    p.poly([(33, 10), (41, 8), (45, 16), (42, 28), (33, 39), (31, 38), (36, 26), (35, 17)], RED); p.line([(37, 12), (40, 18), (37, 28)], PINK, 2); p.poly([(32, 10), (42, 7), (43, 11), (34, 13)], GRN); p.line([(37, 8), (40, 1)], GRN, 3)   # the pepper
    for x, y in ((29, 40), (38, 39), (43, 37), (45, 40)): p.rect((x, y, x + 1, y), DRED)
    p.rect((0, 0, 3, 47), GOLD); p.rect((0, 0, 3, 9), INK); p.rect((0, 26, 3, 34), DRED); p.rect((45, 20, 47, 34), LBLUE)


def sunflower_oil(p):
    shelf(p, BLUE, (YEL, WHT, ORG))
    p.poly([(15, 9), (24, 9), (32, 18), (32, 42), (7, 42), (7, 18)], YEL); p.rect((15, 6, 24, 9), YEL); p.rect((14, 1, 25, 6), RED); p.rrect((24, 12, 29, 20), 1, SKY); p.rect((9, 19, 10, 40), WHT)   # its bottle, with a grip
    p.rect((7, 22, 32, 38), WHT)
    for i in range(10): a = i * math.pi / 5; p.circle(round(19.5 + 6 * math.cos(a)), round(30 + 6 * math.sin(a)), 2, ORG)
    p.circle(19, 30, 4, BRN); p.rect((18, 29, 20, 31), INK)
    p.rect((40, 22, 41, 42), GRN); p.ell((34, 28, 40, 32), GRN); p.ell((42, 32, 47, 36), GRN)
    for i in range(10): a = i * math.pi / 5 + .3; p.circle(round(40.5 + 6 * math.cos(a)), round(15 + 6 * math.sin(a)), 2, ORG)
    p.circle(40, 15, 4, BRN); p.rect((39, 14, 41, 16), INK); p.rect((0, 0, 4, 9), RED); p.rect((0, 30, 3, 47), GRN)


def olive_oil(p):
    shelf(p, BRN, (GRN, GOLD, WHT))
    p.rrect((5, 17, 21, 42), 3, DGRN); p.poly([(10, 9), (16, 9), (21, 19), (5, 19)], DGRN); p.rect((10, 5, 16, 10), DGRN); p.rect((9, 1, 17, 5), GOLD); p.rect((7, 20, 8, 38), LGRN); p.rect((5, 24, 21, 36), CREAM); p.ell((8, 26, 14, 33), GRN); p.ell((13, 28, 18, 34), PURP); p.rect((11, 25, 16, 26), GRN)
    p.rect((25, 14, 43, 42), GOLD); p.rect((25, 14, 43, 17), GRN); p.rect((25, 38, 43, 42), GRN); p.rect((31, 10, 36, 14), RED); p.ell((28, 20, 40, 35), WHT); p.ell((30, 24, 35, 31), GRN); p.ell((34, 26, 39, 33), PURP); p.rect((33, 21, 34, 25), BRN)   # and a tin of it
    p.line([(47, 3), (38, 5), (27, 2)], BRN, 1); p.ell((40, 5, 46, 9), GRN); p.ell((32, 5, 37, 9), GRN); p.ell((24, 3, 29, 6), GRN); p.rect((46, 20, 47, 40), PURP)


def tea_packet(p):
    shelf(p, GRN, (RED, GOLD, WHT))
    p.rect((3, 6, 25, 42), RED); p.poly([(3, 6), (7, 1), (29, 1), (25, 6)], DRED); p.poly([(25, 6), (29, 1), (29, 37), (25, 42)], DRED); p.rect((3, 10, 25, 11), GOLD); p.rect((3, 36, 25, 37), GOLD); p.circle(14, 23, 9, GOLD)
    p.poly([(14, 16), (20, 21), (14, 31), (8, 21)], GRN); p.rect((14, 19, 14, 30), WHT)   # a tea leaf
    p.poly([(33, 13), (45, 13), (43, 22), (45, 33), (42, 38), (36, 38), (33, 33), (35, 22)], WHT); p.poly([(35, 18), (43, 18), (42, 22), (44, 33), (41, 36), (37, 36), (34, 33), (36, 22)], ORG); p.ell((30, 37, 47, 42), WHT); p.ell((32, 38, 45, 41), RED)   # a glass of it
    p.line([(37, 10), (40, 7), (37, 4), (40, 0)], WHT, 2); p.rect((0, 0, 1, 40), GOLD)


def coffee_jar(p):
    shelf(p, ORG, (BRN, INK, WHT))
    p.rrect((5, 11, 28, 42), 4, LBLUE); p.rrect((7, 17, 26, 40), 3, BRN); p.rrect((6, 3, 27, 11), 2, INK); p.rect((8, 5, 9, 9), GREY)
    for i in range(26): x, y = 8 + (i * 7) % 18, 18 + (i * 5) % 21; p.rect((x, y, x, y), TAN)
    p.rect((5, 22, 28, 34), CREAM); p.ell((9, 24, 16, 33), BRN); p.line([(13, 24), (12, 32)], CREAM, 1); p.ell((17, 23, 24, 32), BRN); p.line([(21, 23), (20, 31)], CREAM, 1)
    p.rrect((31, 26, 43, 40), 3, WHT); p.arc((39, 28, 47, 37), 270, 90, WHT, 2); p.ell((31, 24, 43, 29), BRN); p.rect((31, 33, 43, 34), RED); p.rect((29, 40, 46, 42), WHT)
    p.line([(35, 21), (38, 17), (35, 13), (38, 9)], GREY, 2); p.line([(41, 21), (44, 17), (41, 13), (44, 9)], GREY, 2); p.rect((0, 0, 47, 1), INK); p.rect((0, 12, 2, 30), RED)


def paper_towel(p):
    shelf(p, TEAL, (WHT, PINK, GRN))
    p.rect((6, 7, 25, 40), WHT); p.ell((6, 2, 25, 12), WHT); p.ell((6, 35, 25, 44), WHT); p.ell((6, 2, 25, 12), LGREY); p.ell((8, 3, 23, 11), WHT); p.ell((12, 5, 19, 9), BRN)   # the roll
    p.poly([(25, 8), (43, 8), (43, 40), (38, 38), (34, 41), (30, 38), (25, 41)], WHT); p.rect((25, 8, 26, 40), LGREY); [p.dot(x, 24, GREY) for x in range(27, 44, 2)]
    for x, y in ((31, 14), (39, 18), (31, 30), (39, 33), (11, 18), (20, 23), (11, 31)): p.circle(x, y, 2, PINK); p.dot(x, y, YEL); p.rect((x + 1, y + 3, x + 2, y + 3), GRN)
    p.rect((0, 0, 47, 1), BRN); p.rect((0, 2, 2, 20), PINK); p.circle(45, 45, 1, WHT)


def chickpeas(p):
    shelf(p, BRN, (GOLD, RED, WHT))
    p.rect((4, 10, 27, 40), RED); p.ell((4, 35, 27, 44), RED); p.ell((4, 5, 27, 14), GREY); p.ell((6, 6, 25, 13), GOLD); [p.circle(x, y, 1, CREAM) for x, y in ((10, 9), (15, 8), (20, 10), (15, 11))]; p.rect((4, 12, 5, 40), GREY)
    p.ell((24, -2, 41, 10), LGREY); p.ell((30, 2, 35, 6), GREY)            # its lid, ring and all
    p.ell((7, 19, 25, 35), WHT); [p.circle(x, y, 2, GOLD) for x, y in ((12, 25), (18, 23), (21, 29), (15, 30))]
    p.chord((26, 18, 47, 47), 0, 180, SKY); p.ell((26, 28, 47, 37), WHT)
    for x, y in ((31, 31), (36, 28), (42, 31), (37, 33), (33, 26), (40, 26), (36, 22)): p.circle(x, y, 3, GOLD); p.dot(x - 1, y - 1, CREAM)
    p.rect((0, 0, 3, 5), RED); p.circle(43, 17, 2, GRN); p.circle(46, 14, 2, GRN)


def semolina(p):
    shelf(p, RED, (YEL, WHT, BLUE))
    p.rrect((3, 6, 26, 42), 1, BLUE); crimp(p, 3, 26, 3, WHT, LGRN, True); p.rect((3, 5, 26, 7), WHT); wheat(p, 15, 27, YEL, YEL); p.rrect((6, 29, 23, 39), 2, WHT); p.rrect((8, 31, 21, 37), 1, YEL)   # its window
    p.ell((26, 32, 47, 43), WHT); p.poly([(29, 26), (44, 26), (46, 37), (27, 37)], GOLD); p.ell((29, 22, 44, 29), GOLD); [p.rect((x, y, x + 1, y), BRN) for x, y in ((32, 25), (38, 24), (41, 27), (31, 31), (36, 30), (42, 33), (34, 35), (39, 35))]; p.circle(36, 21, 3, PINK); p.rect((36, 16, 37, 19), GRN)   # semolina halva
    p.rect((0, 0, 47, 1), RED); p.circle(37, 8, 4, YEL); p.rect((45, 2, 47, 14), PINK); p.rect((0, 28, 1, 40), GOLD)


def yeast_packet(p):
    shelf(p, GOLD, (RED, WHT, BLUE))
    p.rect((4, 5, 23, 38), WHT); crimp(p, 4, 23, 2, RED, TEAL, True); crimp(p, 4, 23, 38, RED, TEAL, False); p.rect((4, 9, 23, 16), RED); p.rrect((8, 20, 19, 29), 3, ORG); [p.line([(x, 21), (x + 1, 24)], CREAM, 1) for x in (10, 13, 16)]; p.rect((7, 32, 20, 33), BLUE)   # a loaf on it
    for x, y in ((26, 33), (24, 36), (27, 38)): p.rect((x, y, x + 1, y), BRN)
    p.chord((26, 14, 47, 45), 0, 180, BLUE); p.circle(36, 21, 9, CREAM); p.rect((26, 25, 47, 32), BLUE); p.rect((28, 33, 45, 34), WHT); p.arc((30, 14, 40, 24), 190, 280, WHT, 2)   # the dough has risen
    p.line([(32, 8), (32, 3)], WHT, 2); p.line([(40, 8), (40, 3)], WHT, 2); p.rect((0, 0, 1, 40), BRN)


def baking_powder(p):
    p.rect((0, 41, 47, 47), PINK); p.rect((0, 41, 47, 42), WHT); p.rect((0, 43, 9, 47), BRN); p.rect((38, 43, 47, 47), BRN); p.rect((0, 0, 47, 0), RED)
    for x, c in ((0, YEL), (17, PINK), (34, YEL)):
        p.rect((x, 3, x + 13, 24), c); crimp(p, x, x + 13, 1, WHT, PURP, True); crimp(p, x, x + 13, 24, WHT, PURP, False)
        p.poly([(x + 4, 15), (x + 9, 15), (x + 8, 20), (x + 5, 20)], BLUE); p.circle(x + 6, 12, 3, WHT); p.dot(x + 6, 8, RED); p.dot(x + 7, 8, RED)   # three sachets
    p.poly([(14, 33), (33, 33), (30, 47), (17, 47)], BLUE); [p.line([(x, 34), (x + (23 - x) // 5, 44)], WHT, 1) for x in (17, 21, 26, 30)]; p.ell((11, 26, 36, 36), BRN); p.ell((14, 24, 33, 32), BRN); p.circle(23, 26, 2, RED)
    p.poly([(0, 40), (5, 33), (11, 40)], WHT); p.line([(40, 40), (47, 30)], GREY, 3); p.ell((34, 36, 43, 42), GREY); p.ell((36, 36, 42, 40), WHT)


def chips_bag(p):
    shelf(p, NAVY, (YEL, RED, GRN))
    p.poly([(8, 4), (33, 4), (35, 12), (33, 24), (36, 41), (5, 41), (8, 24), (6, 12)], RED); crimp(p, 8, 33, 2, WHT, TEAL, True); crimp(p, 5, 36, 39, WHT, NAVY, False); p.line([(10, 7), (9, 13)], PINK, 2); p.line([(32, 28), (33, 36)], DRED, 2)
    p.ell((9, 10, 32, 21), GRN); p.rect((13, 14, 28, 16), WHT)             # no name on it, only a stripe
    for x, y in ((14, 28), (22, 25), (27, 31), (19, 34)): p.ell((x - 5, y - 3, x + 5, y + 3), GOLD); p.ell((x - 3, y - 2, x + 2, y + 1), YEL)
    for x, y in ((42, 37), (41, 29)): p.ell((x - 5, y - 4, x + 5, y + 4), YEL); p.ell((x - 2, y - 2, x + 2, y + 1), GOLD)
    p.rect((0, 0, 47, 1), NAVY); p.poly([(38, 8), (47, 4), (47, 18), (40, 17)], TAN); p.rect((45, 8, 45, 9), BRN)


def ketchup(p):
    shelf(p, LGRN, (RED, WHT, GRN))
    p.rrect((8, 14, 26, 42), 4, RED); p.poly([(11, 15), (14, 8), (20, 8), (23, 15)], WHT); p.poly([(16, 8), (17, 1), (18, 8)], WHT); p.rect((10, 17, 11, 38), PINK); p.rrect((8, 22, 26, 36), 1, WHT); p.circle(17, 30, 5, RED); p.poly([(13, 25), (17, 27), (21, 25), (18, 23)], GRN)
    p.circle(38, 33, 8, RED); p.poly([(32, 26), (38, 28), (44, 26), (40, 23), (38, 20), (36, 23)], GRN); p.ell((33, 29, 36, 33), PINK)   # a tomato
    p.ell((27, 4, 47, 17), WHT); p.line([(30, 11), (33, 8), (36, 12), (39, 8), (42, 12), (45, 9)], RED, 2)
    p.rect((0, 0, 3, 14), PINK); p.rect((0, 28, 3, 40), GOLD); p.rect((0, 0, 47, 1), GOLD)


def mustard(p):
    shelf(p, BRN, (YEL, RED, WHT))
    p.rrect((4, 12, 20, 42), 4, YEL); p.poly([(7, 13), (10, 7), (15, 7), (18, 13)], RED); p.poly([(12, 7), (12, 1), (13, 1), (13, 7)], RED); p.rrect((4, 20, 20, 35), 1, WHT); p.circle(12, 27, 5, GRN); [p.circle(x, y, 1, YEL) for x, y in ((12, 24), (9, 27), (15, 27), (12, 30))]; p.dot(12, 27, ORG); p.rect((6, 15, 7, 18), WHT)
    p.rrect((22, 25, 47, 39), 6, ORG); p.rrect((22, 23, 47, 32), 4, RED); p.rrect((24, 31, 47, 40), 4, TAN); p.line([(24, 27), (28, 24), (31, 29), (35, 24), (38, 29), (42, 24), (46, 28)], YEL, 2)   # on a sausage
    p.line([(30, 20), (33, 16), (30, 12), (33, 8)], WHT, 2); p.line([(39, 20), (42, 16), (39, 12), (42, 8)], WHT, 2); p.rect((0, 0, 47, 1), GRN); p.rect((0, 26, 1, 41), ORG)


def chewing_gum(p):
    p.rect((0, 36, 47, 47), PINK); p.rect((0, 36, 47, 37), WHT)
    for x, y, c in ((8, 6, PINK), (15, 3, WHT), (22, 7, PINK)): p.rect((x, y, x + 5, 24), GREY); p.rect((x, y, x + 5, y + 5), c)   # sticks, one unwrapped
    p.rect((4, 17, 31, 41), GRN); p.rect((4, 17, 31, 20), WHT); p.poly([(8, 31), (13, 25), (18, 29), (13, 35)], LGRN); p.poly([(17, 29), (24, 24), (27, 30), (21, 34)], LGRN); p.line([(9, 31), (17, 29)], WHT, 1); p.line([(18, 30), (26, 28)], WHT, 1); p.rect((4, 38, 31, 41), DGRN)
    p.circle(40, 13, 8, PURP); p.circle(37, 10, 2, WHT); p.rect((38, 20, 41, 22), PURP); p.rrect((32, 22, 47, 27), 2, RED); p.rect((34, 24, 45, 24), DRED)   # and a bubble
    p.poly([(35, 40), (45, 38), (46, 43), (36, 45)], WHT); p.rect((39, 39, 42, 44), GRN); p.rect((0, 0, 3, 12), DGRN); p.rect((0, 12, 3, 24), PURP)


def tahini_halva(p):
    p.rect((0, 38, 47, 47), RED); p.rect((0, 38, 47, 39), WHT); [p.rect((x, 42, x + 3, 45), WHT) for x in range(2, 48, 8)]
    p.ell((1, 31, 46, 45), WHT); p.ell((4, 33, 43, 43), SKY)
    p.poly([(7, 18), (12, 12), (35, 12), (31, 18)], CREAM); p.rect((7, 18, 31, 37), TAN); p.poly([(31, 18), (35, 12), (35, 31), (31, 37)], BRN)
    for i in range(20): x, y = 9 + (i * 7 + i * i * 2) % 21, 20 + (i * 5) % 17; p.rect((x, y, x + 1, y), GRN if i % 2 else CREAM)
    [p.rect((x, y, x + 1, y), GRN) for x, y in ((14, 14), (20, 15), (26, 13), (30, 15))]
    p.poly([(36, 30), (45, 30), (45, 38), (36, 38)], TAN); p.rect((38, 32, 39, 32), GRN); p.rect((42, 35, 43, 35), GRN)
    p.poly([(38, 1), (43, 1), (43, 22), (38, 26)], GREY); p.rect((38, 0, 43, 4), INK); p.rect((44, 0, 47, 2), INK)   # a knife has cut a slice
    p.circle(5, 6, 3, GRN); p.circle(14, 4, 2, GRN); p.circle(25, 5, 2, GRN); p.rect((0, 20, 2, 30), BRN); p.rect((0, 0, 2, 2), TAN)


def water_jug(p):
    p.rect((0, 40, 47, 47), GREY); p.rect((0, 40, 47, 41), WHT); p.rect((0, 0, 47, 2), GREY)
    p.rrect((8, 14, 36, 46), 4, BLUE); p.poly([(8, 18), (16, 9), (28, 9), (36, 18)], BLUE); p.rect((18, 5, 26, 10), BLUE); [p.rect((8, y, 36, y + 1), NAVY) for y in (22, 38)]; p.rect((11, 18, 13, 42), SKY); p.rrect((15, 26, 32, 35), 1, WHT)
    p.poly([(23, 26), (27, 31), (26, 34), (20, 34), (19, 31)], SKY)
    p.rect((17, 2, 27, 6), WHT); p.rect((20, 0, 24, 2), RED); p.line([(25, 3), (38, 3), (42, 8), (42, 14)], WHT, 3)   # a pump on top
    p.poly([(38, 29), (47, 29), (46, 43), (39, 43)], WHT); p.poly([(39, 33), (46, 33), (45, 41), (40, 41)], SKY); p.rect((42, 17, 42, 20), SKY); p.rect((41, 23, 43, 26), SKY); p.rect((0, 18, 3, 30), RED); p.rect((0, 31, 3, 34), NAVY)


def aluminium_foil(p):
    shelf(p, BRN, (GREY, RED, YEL))
    p.poly([(2, 14), (30, 14), (36, 8), (8, 8)], WHT); p.rect((2, 14, 30, 27), RED); p.poly([(30, 14), (36, 8), (36, 21), (30, 27)], DRED); p.ell((6, 17, 14, 24), YEL); p.rect((17, 18, 27, 19), WHT); p.rect((17, 22, 24, 23), WHT)   # its box
    p.poly([(4, 27), (30, 27), (40, 44), (12, 44)], LGREY); p.line([(9, 28), (18, 43)], GREY, 2); p.line([(18, 28), (27, 43)], WHT, 2); p.line([(26, 28), (35, 43)], GREY, 2); [p.dot(x, 44, BRN) for x in range(13, 40, 2)]
    p.rect((2, 26, 30, 27), GREY); p.circle(43, 32, 4, TAN); p.ell((37, 28, 47, 40), LGREY); p.line([(39, 31), (45, 37)], GREY, 2); p.line([(44, 30), (40, 38)], WHT, 1)   # and something wrapped in it
    p.rect((0, 0, 47, 1), GREY); p.circle(42, 6, 3, YEL); p.rect((0, 30, 1, 40), DRED)


def cling_film(p):
    p.rect((0, 39, 47, 47), YEL); p.rect((0, 39, 47, 40), WHT)
    p.rect((3, 3, 34, 12), GRN); p.poly([(34, 3), (39, 0), (39, 9), (34, 12)], DGRN); p.rect((3, 0, 38, 2), WHT); p.circle(9, 7, 3, YEL); p.rect((15, 6, 28, 7), WHT)
    p.poly([(5, 13), (34, 13), (42, 25), (4, 25)], LBLUE); [p.line([(x, 14), (x + 2, 24)], WHT, 1) for x in (9, 16, 23, 30)]   # film, pulled over a melon
    p.chord((3, 4, 44, 46), 0, 180, DGRN); p.chord((5, 6, 42, 43), 0, 180, WHT); p.chord((7, 8, 40, 40), 0, 180, RED); p.rect((3, 23, 44, 25), LBLUE); [p.rect((x, y, x, y + 1), INK) for x, y in ((14, 28), (20, 30), (26, 28), (32, 30), (23, 34), (17, 34), (30, 34))]
    p.poly([(12, 44), (35, 44), (32, 47), (15, 47)], BLUE); p.rect((0, 14, 2, 24), RED); p.rect((44, 0, 47, 12), BLUE); p.rect((45, 30, 47, 38), INK)


def zip_bag(p):
    shelf(p, BLUE, (RED, GRN, WHT))
    p.rrect((5, 5, 35, 42), 2, LBLUE); p.rect((5, 8, 35, 9), RED); p.rect((5, 11, 35, 12), BLUE); p.rect((29, 6, 33, 14), WHT); p.rect((7, 15, 8, 39), WHT)   # zipped shut
    for x, y in ((15, 22), (26, 23), (13, 33), (22, 33), (30, 34)):
        p.poly([(x - 4, y - 2), (x + 4, y - 2), (x + 3, y + 3), (x, y + 6), (x - 3, y + 3)], RED); p.rect((x - 3, y - 4, x + 3, y - 3), GRN); p.dot(x, y - 5, GRN); [p.dot(x + a, y + b, YEL) for a, b in ((-2, 0), (2, 0), (0, 2))]
    p.rect((38, 16, 47, 42), PURP); p.rect((38, 20, 47, 26), WHT); p.poly([(40, 16), (45, 16), (46, 10), (39, 10)], LBLUE); p.rect((40, 31, 45, 38), YEL); p.rect((0, 0, 47, 1), PURP); p.rect((0, 20, 2, 32), YEL)


def matches(p):
    p.rect((0, 38, 47, 47), BRN); p.rect((0, 38, 47, 39), GOLD)
    p.poly([(3, 26), (26, 26), (26, 43), (3, 43)], BLUE); p.rect((3, 26, 26, 28), WHT); p.rect((3, 40, 26, 43), DRED); p.circle(14, 34, 5, YEL); p.rect((13, 31, 15, 36), RED); p.rect((14, 36, 15, 38), WHT)   # the box
    p.rect((26, 28, 43, 41), WHT); p.rect((28, 30, 43, 39), NAVY)
    for y in (31, 33, 35, 37): p.rect((26, y, 40, y), TAN); p.rect((39, y, 41, y), RED)
    p.line([(8, 24), (24, 13)], TAN, 3); p.circle(25, 12, 2, INK); p.poly([(27, 1), (21, 9), (22, 15), (27, 18), (33, 15), (33, 8)], RED); p.poly([(27, 6), (24, 11), (26, 16), (30, 15), (31, 10)], ORG); p.poly([(27, 10), (26, 14), (29, 14)], YEL)   # one is lit
    for x, y in ((5, 4), (41, 6), (12, 11), (43, 19)): p.circle(x, y, 1, YEL)
    p.rect((0, 0, 1, 20), DRED); p.rect((46, 24, 47, 37), BLUE)


BACK = {'flour': TEAL, 'sugar-bag': SKY, 'bulgur': TEAL, 'lentils': SKY, 'chili-flakes': TEAL, 'sunflower-oil': SKY, 'olive-oil': SKY, 'tea-packet': SKY,
        'coffee-jar': TEAL, 'paper-towel': SKY, 'chickpeas': TEAL, 'semolina': LGRN, 'yeast-packet': TEAL, 'baking-powder': PURP, 'chips-bag': TEAL,
        'ketchup': SKY, 'mustard': TEAL, 'chewing-gum': SKY, 'tahini-halva': PURP, 'water-jug': LGRN, 'aluminium-foil': TEAL, 'cling-film': PINK,
        'zip-bag': TEAL, 'matches': NAVY}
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


if __name__ == '__main__': main(sys.argv[1] if len(sys.argv) > 1 else 'LevelSources/grocery')

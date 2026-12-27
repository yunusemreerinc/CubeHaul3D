"""Draws the Food theme's twenty-four more dishes (LevelSources/food), one pixel per cube.

What is sold on the streets and in the bakeries of Turkey, each on a 48 x 48 board: mussels stuffed and fried, lahmacun,
kokorec, fish, meatballs and fries in bread, tantuni, liver on skewers, cig kofte, rice with chickpeas, the bakery's acma,
boyoz, pisi and cig borek, and the sweets: lokma, tulumba, sambali, kunefe, bici bici, Maras ice cream, walnut sucuk,
leblebi and a glass of sira.

All of them are this project's own drawings, made from simple shapes only (no outside artwork, no brand, logo or
character). The rest of the theme is draw_food.py's. The levels are played by measured difficulty, not in this order.

Colours too close together merge into one when a picture is made into a level, so the script stops if any two colours
of a picture are nearer than MIN_DISTANCE (RGB). The drawing tools are the Mother's Day theme's.

    python3 Tools/level-art/draw_food_street.py LevelSources/food

Needs Pillow.
"""
import math, os, sys

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from draw_mothers_day import Pic, CREAM, close_pairs
from draw_birthday import (RED, DRED, PINK, GOLD, YEL, GRN, DGRN, LGRN, BRN, DBRN, TAN, SKY, BLUE, NAVY, LBLUE, PURP, LPURP, TEAL,
                           GREY, DGREY, LGREY, INK, WHT, ORG)

NAMES = {'stuffed-mussels': 'Stuffed Mussels', 'lahmacun': 'Lahmacun', 'kokorec': 'Kokoreç', 'fish-sandwich': 'Fish Sandwich',
         'tantuni': 'Tantuni', 'maras-ice-cream': 'Maraş Ice Cream', 'cig-kofte': 'Çiğ Köfte', 'lokma': 'Lokma', 'bici-bici': 'Bici Bici',
         'fried-mussels': 'Fried Mussels', 'chickpea-pilaf': 'Chickpea Pilaf', 'liver-skewer': 'Liver Skewer', 'acma': 'Açma',
         'meatball-sandwich': 'Meatball Sandwich', 'cig-borek': 'Çiğ Börek', 'pisi': 'Pişi', 'tulumba': 'Tulumba', 'boyoz': 'Boyoz',
         'patso': 'Patso', 'sambali': 'Şambali', 'leblebi': 'Leblebi', 'sira': 'Şıra', 'walnut-sucuk': 'Walnut Sucuk', 'kunefe': 'Künefe'}
ORDER = list(NAMES)


def table(p, y, c, edge): p.rect((0, y, 47, 47), c); p.rect((0, y, 47, y + 1), edge)


def checks(p, y, c, d):                                                    # a checked cloth from y down
    p.rect((0, y, 47, 47), c)
    for j in range(y, 48, 4):
        for i in range(0, 48, 4):
            if (i // 4 + (j - y) // 4) % 2: p.rect((i, j, i + 3, j + 3), d)


def lemon(p, x, y, r):                                                     # a slice of lemon
    p.circle(x, y, r, YEL); p.circle(x, y, r - 1, WHT); p.circle(x, y, r - 2, YEL); p.rect((x, y - r + 2, x, y + r - 2), WHT); p.rect((x - r + 2, y, x + r - 2, y), WHT)


def tea(p, x, y, s=1):                                                     # a glass of tea on its saucer, its foot at y
    p.poly([(x - 5, y - 16), (x + 5, y - 16), (x + 3, y - 9), (x + 5, y - 2), (x - 5, y - 2), (x - 3, y - 9)], WHT)
    p.poly([(x - 4, y - 13), (x + 4, y - 13), (x + 2, y - 9), (x + 4, y - 3), (x - 4, y - 3), (x - 2, y - 9)], RED); p.ell((x - 8, y - 2, x + 8, y + 2), WHT)


def specks(p, box, n, *cs):
    x0, y0, x1, y1 = box
    for i in range(n): x, y = x0 + (i * 7 + i * i * 3) % (x1 - x0), y0 + (i * 5 + i // 3) % (y1 - y0 + 1); p.rect((x, y, x + 1, y), cs[i % len(cs)])


def stuffed_mussels(p):
    table(p, 40, BRN, GOLD); p.ell((0, 6, 47, 45), WHT); p.ell((3, 9, 44, 42), LBLUE)
    for x, y in ((14, 17), (34, 17), (11, 31), (37, 31), (24, 37)):
        p.ell((x - 9, y - 6, x + 9, y + 5), INK); p.ell((x - 7, y - 3, x + 7, y + 4), ORG)
        for a, b in ((-4, 0), (0, -2), (3, 1), (-1, 2), (5, -1)): p.rect((x + a, y + b, x + a + 1, y + b), CREAM)
        p.dot(x - 2, y, BRN); p.dot(x + 3, y - 1, BRN)
    lemon(p, 24, 25, 5); p.rect((0, 0, 47, 2), RED); p.circle(24, 10, 2, GRN)


def lahmacun(p):
    p.rect((0, 0, 47, 47), GRN); p.rrect((1, 4, 46, 47), 4, BRN)           # on a board
    p.circle(22, 25, 20, TAN); p.circle(22, 25, 17, ORG)
    for i in range(46): a = i * 2.4; r = 2.3 * math.sqrt(i); x, y = round(22 + r * math.cos(a)), round(25 + r * math.sin(a)); p.rect((x, y, x + (i % 2), y + (i % 3 == 0)), (RED, GRN, RED, BRN)[i % 4])
    for a in (0.4, 1.7, 2.9, 4.2, 5.5): p.circle(round(22 + 18 * math.cos(a)), round(25 + 18 * math.sin(a)), 1, BRN)
    p.poly([(33, 40), (47, 33), (47, 47), (36, 47)], WHT); p.chord((32, 32, 50, 50), 170, 290, YEL)
    lemon(p, 41, 41, 6); p.circle(41, 7, 3, RED); p.rect((40, 6, 41, 7), PINK); p.circle(4, 44, 2, LGRN)


def kokorec(p):
    p.rect((0, 0, 47, 47), TEAL); table(p, 40, RED, WHT)
    p.rect((0, 9, 47, 11), GREY); p.rrect((5, 3, 42, 17), 6, BRN)          # on the spit
    for x in range(8, 42, 6): p.line([(x, 4), (x - 4, 16)], TAN, 2)
    p.rect((0, 6, 2, 14), INK); p.rect((45, 6, 47, 14), INK)
    for x in (12, 24, 36): p.poly([(x - 3, 22), (x, 18), (x + 3, 22)], ORG)
    p.rrect((3, 23, 44, 32), 5, GOLD); p.rect((3, 29, 44, 35), DBRN)       # and in bread
    specks(p, (5, 29, 43, 34), 30, TAN, RED, GRN, TAN); p.rrect((3, 34, 44, 43), 4, GOLD); p.rect((3, 34, 44, 36), CREAM); p.rect((8, 25, 38, 25), CREAM)


def fish_sandwich(p):
    p.rect((0, 0, 47, 16), SKY); p.rect((0, 14, 47, 20), BLUE); p.poly([(4, 11), (20, 11), (17, 15), (7, 15)], RED); p.rect((8, 7, 15, 11), WHT); p.rect((11, 3, 13, 7), RED); p.circle(38, 6, 3, YEL)   # by the sea
    table(p, 40, WHT, RED)
    p.rrect((3, 14, 40, 26), 5, GOLD); [p.line([(x, 17), (x + 3, 20)], CREAM, 1) for x in (10, 18, 26, 34)]
    p.rect((3, 24, 41, 28), GRN); [p.circle(x, 28, 1, GRN) for x in range(4, 42, 4)]
    p.ell((0, 26, 40, 35), GREY); p.poly([(38, 30), (47, 24), (45, 31), (47, 37)], GREY); p.circle(5, 30, 1, WHT); p.dot(5, 30, INK); [p.line([(x, 28), (x - 1, 32)], INK, 1) for x in (14, 21, 28)]
    [p.rect((x, 34, x + 6, 35), RED) for x in (6, 17, 28)]; p.rrect((3, 35, 41, 44), 4, GOLD); p.rect((3, 35, 41, 36), CREAM)


def tantuni(p):
    p.rect((0, 0, 47, 47), SKY); table(p, 38, BRN, GOLD); p.ell((0, 34, 47, 46), GREY); p.ell((3, 35, 44, 43), WHT)
    for x, s in ((12, -1), (32, 1)):                                        # two wraps in paper
        p.poly([(x - 9, 12), (x + 9, 12), (x + 6, 41), (x - 6, 41)], CREAM); p.ell((x - 9, 6, x + 9, 17), TAN); p.ell((x - 7, 7, x + 7, 15), BRN)
        for a, b, c in ((-5, 10, RED), (-1, 8, GRN), (3, 10, RED), (0, 12, WHT), (-3, 13, GRN), (4, 13, GRN)): p.rect((x + a, b, x + a + 1, b + 1), c)
        p.poly([(x - 8, 24), (x + 8, 20), (x + 6, 41), (x - 6, 41)], WHT); [p.line([(x - 7, y), (x + 6, y - 3)], RED, 1) for y in (29, 34, 39)]
        p.rect((x - 5, 18, x - 4, 21), BRN); p.rect((x + 3, 16, x + 4, 18), BRN)
    lemon(p, 22, 41, 5); p.poly([(36, 40), (47, 36), (47, 40), (38, 43)], GRN)


def maras_ice_cream(p):
    p.rect((0, 0, 47, 47), PURP); [p.rect((x, 0, x + 5, 6), RED if x % 12 else WHT) for x in range(0, 48, 6)]; [p.chord((x, 2, x + 5, 10), 0, 180, RED if x % 12 else WHT) for x in range(0, 48, 6)]   # the seller's awning
    p.poly([(14, 27), (17, 21), (24, 18), (33, 15), (36, 20), (31, 25), (32, 33), (10, 33)], WHT); p.circle(15, 28, 6, WHT); p.circle(27, 28, 6, WHT)   # it stretches
    p.line([(47, 11), (36, 16)], GOLD, 4); p.poly([(28, 14), (38, 12), (41, 19), (31, 23)], GREY); p.line([(30, 16), (37, 14)], LBLUE, 1)   # up to his long paddle
    specks(p, (12, 22, 27, 31), 11, GRN); p.rect((13, 25, 14, 26), PINK); p.rect((22, 21, 23, 22), PINK); p.rect((26, 29, 27, 30), PINK)   # pistachios
    p.poly([(9, 33), (33, 33), (21, 47)], ORG); p.rect((9, 33, 33, 35), BRN); [p.line([(12 + k, 36), (12 + k + (21 - 12 - k) // 2, 42)], BRN, 1) for k in (3, 7, 11, 15)]; p.line([(15, 39), (27, 39)], BRN, 1)
    p.rect((38, 30, 47, 47), GREY); p.rect((37, 28, 47, 30), GOLD); p.rect((40, 34, 42, 44), WHT); p.rect((0, 41, 6, 47), GREY); p.rect((0, 39, 7, 41), GOLD)


def cig_kofte(p):
    p.rect((0, 0, 47, 47), YEL); p.ell((0, 5, 47, 46), WHT); p.ell((3, 8, 44, 43), SKY)
    for x, y in ((9, 15), (24, 10), (38, 15), (7, 29), (40, 30), (24, 40), (12, 38), (36, 39)): p.circle(x, y, 5, GRN); p.circle(x, y, 2, LGRN)   # lettuce
    for x, y in ((14, 18), (32, 18), (11, 29), (36, 29), (24, 35)):
        p.rrect((x - 8, y - 4, x + 8, y + 5), 4, RED); [p.rect((x + a, y - 3, x + a + 1, y + 3), DRED) for a in (-5, -1, 3)]   # the marks of the fingers
    lemon(p, 24, 24, 5); p.rect((0, 0, 47, 1), RED)


def lokma(p):
    p.rect((0, 0, 47, 47), TEAL); table(p, 39, RED, WHT)
    for x, y in ((24, 9), (16, 16), (32, 16), (24, 17), (9, 24), (17, 25), (25, 25), (33, 25), (40, 24), (13, 31), (35, 31), (24, 32)):
        p.circle(x, y, 6, BRN); p.circle(x, y, 5, GOLD); p.arc((x - 3, y - 3, x + 3, y + 3), 180, 280, CREAM, 1)   # a heap of them
    p.chord((3, 14, 44, 46), 0, 180, WHT); p.rect((3, 29, 44, 31), WHT); p.rect((16, 45, 31, 47), WHT); p.chord((9, 26, 38, 42), 20, 160, BLUE)
    p.line([(28, 2), (27, 8), (29, 13)], ORG, 2); p.line([(18, 12), (17, 17)], ORG, 2); p.line([(38, 19), (39, 26)], ORG, 2); p.poly([(26, 0), (34, 0), (30, 4)], ORG)   # syrup


def bici_bici(p):
    p.rect((0, 0, 47, 47), YEL); table(p, 41, BLUE, WHT)
    p.poly([(5, 21), (42, 21), (36, 39), (11, 39)], LBLUE); p.rect((19, 39, 28, 42), LBLUE); p.ell((12, 41, 35, 46), LBLUE)   # a glass bowl
    p.poly([(9, 24), (38, 24), (34, 36), (13, 36)], RED); [p.rect((x, y, x + 3, y + 3), WHT) for x, y in ((12, 28), (18, 31), (24, 27), (30, 30))]   # starch cubes in rose syrup
    p.poly([(6, 21), (14, 9), (22, 4), (30, 8), (41, 21)], WHT); p.poly([(13, 11), (22, 4), (31, 9), (34, 15), (28, 13), (24, 18), (18, 12), (13, 16)], PINK)   # shaved ice
    specks(p, (12, 14, 34, 20), 9, LBLUE); p.circle(22, 5, 3, RED); p.line([(34, 18), (46, 2)], GREY, 3); p.circle(4, 34, 3, PINK); p.rect((3, 33, 5, 35), RED); p.poly([(0, 38), (3, 36), (6, 39)], GRN)


def fried_mussels(p):
    p.rect((0, 0, 47, 47), SKY); table(p, 37, RED, WHT); p.rrect((0, 8, 47, 45), 5, WHT)
    for y0 in (6, 19, 32):                                                   # three sticks
        p.line([(0, y0 + 5), (34, y0)], BRN, 1)
        for k in range(4): x, y = 6 + 7 * k, y0 + 4 - k; p.ell((x - 4, y - 4, x + 4, y + 5), ORG); p.ell((x - 3, y - 3, x + 3, y + 3), GOLD); p.rect((x - 1, y - 2, x, y - 2), CREAM)
    p.circle(39, 29, 8, BLUE); p.circle(39, 29, 6, CREAM); p.rect((37, 27, 38, 28), GRN); p.rect((41, 30, 42, 31), GRN)   # tarator
    p.circle(40, 13, 5, YEL); p.circle(40, 13, 3, WHT); p.circle(40, 13, 2, YEL)


def chickpea_pilaf(p):
    p.rect((0, 0, 47, 47), TEAL); table(p, 39, ORG, WHT); p.ell((0, 28, 47, 45), BLUE); p.ell((3, 29, 44, 41), WHT)
    p.chord((6, 8, 41, 58), 180, 360, CREAM); p.rect((6, 32, 41, 34), CREAM); specks(p, (10, 14, 37, 33), 24, WHT)
    for x, y in ((24, 11), (17, 15), (31, 15), (12, 23), (21, 20), (28, 23), (36, 23), (16, 29), (24, 29), (33, 30)): p.circle(x, y, 2, GOLD); p.dot(x, y, BRN)
    for x, y in ((19, 9), (27, 17), (15, 19), (32, 26)): p.rect((x, y, x + 5, y + 1), BRN)   # shreds of chicken
    p.poly([(36, 36), (46, 31), (47, 34), (38, 39)], GRN); p.rect((2, 5, 11, 20), WHT); p.rect((2, 9, 11, 17), BLUE); p.rect((4, 11, 9, 15), WHT); p.ell((2, 2, 11, 7), WHT)   # a pickled pepper, an ayran


def liver_skewer(p):
    p.rect((0, 0, 47, 47), GRN); p.ell((0, 3, 47, 45), WHT); p.poly([(3, 12), (44, 7), (45, 38), (4, 41)], TAN); specks(p, (6, 12, 43, 38), 14, GOLD)   # on lavash
    for y in (12, 22, 32):
        p.line([(0, y + 3), (47, y - 2)], GREY, 1)
        for k in range(6): x, yy = 8 + 6 * k, y + 2 - (k * 5) // 9; p.rrect((x - 2, yy - 3, x + 2, yy + 3), 1, WHT if k in (2,) else BRN); k not in (2,) and p.rect((x - 1, yy - 2, x, yy - 1), DRED)
    for x in (8, 17): p.arc((x - 5, 35, x + 5, 45), 0, 360, PURP, 2)
    p.circle(33, 41, 5, RED); p.circle(33, 41, 3, ORG); p.poly([(38, 38), (47, 32), (47, 37), (41, 42)], LGRN); p.rect((0, 46, 47, 47), RED)


def acma(p):
    p.rect((0, 0, 47, 47), SKY); table(p, 37, BRN, TAN); p.ell((0, 32, 35, 46), WHT)
    p.ell((1, 9, 34, 40), ORG); p.ell((2, 9, 33, 36), GOLD); p.ell((12, 19, 23, 29), BRN); p.ell((13, 21, 22, 29), WHT)   # a soft ring
    for a in range(0, 360, 45): r = math.radians(a); p.line([(round(17.5 + 7 * math.cos(r)), round(23.5 + 6 * math.sin(r))), (round(17.5 + 15 * math.cos(r + .5)), round(23 + 13 * math.sin(r + .5)))], ORG, 2)
    [p.line([(x, y), (x + 3, y - 1)], CREAM, 1) for x, y in ((9, 14), (16, 12), (24, 14), (5, 20))]
    [p.rect((x, y, x, y), INK) for x, y in ((12, 17), (20, 16), (26, 19), (28, 26), (8, 27), (14, 32), (22, 33), (7, 22))]
    tea(p, 40, 41); p.rect((0, 0, 47, 3), RED); [p.rect((x, 4, x + 3, 5), RED) for x in range(0, 48, 8)]


def meatball_sandwich(p):
    p.rect((0, 0, 47, 47), TEAL); checks(p, 32, WHT, RED)
    p.rrect((2, 5, 45, 20), 7, GOLD); [p.line([(x, 8), (x + 4, 12)], CREAM, 1) for x in (9, 18, 27, 36)]
    [p.circle(x, 20, 2, GRN) for x in range(4, 46, 5)]; p.rect((3, 20, 44, 21), GRN); [p.rrect((x, 21, x + 9, 24), 1, RED) for x in (4, 19, 34)]; [p.rect((x, 21, x + 3, 22), WHT) for x in (14, 29)]
    for x in (8, 19, 30, 41): p.ell((x - 6, 23, x + 5, 32), BRN); p.line([(x - 3, 26), (x + 1, 25)], DBRN, 1); p.line([(x - 3, 29), (x + 2, 28)], DBRN, 1)
    p.rrect((2, 31, 45, 42), 5, GOLD); p.rect((3, 31, 44, 33), CREAM); p.poly([(30, 44), (46, 38), (47, 42), (33, 47)], GRN)


def cig_borek(p):
    p.rect((0, 0, 47, 47), RED); p.ell((0, 5, 47, 47), WHT); p.ell((3, 8, 44, 44), SKY)
    p.chord((4, 3, 43, 43), 180, 360, ORG); p.chord((7, 6, 40, 42), 180, 360, GOLD); [p.circle(round(23.5 + 19 * math.cos(a)), round(23 - 19 * math.sin(a)), 1, BRN) for a in [math.pi * k / 11 for k in range(12)]]
    for x, y, r in ((16, 15, 2), (26, 12, 2), (32, 18, 2), (21, 20, 1), (12, 20, 1)): p.circle(x, y, r, ORG); p.dot(x, y, CREAM)   # blisters
    p.poly([(9, 27), (30, 27), (28, 38), (19, 42), (11, 37)], GOLD); p.poly([(28, 27), (34, 29), (32, 37), (27, 39)], BRN); p.rect((29, 31, 30, 32), GRN); p.rect((30, 34, 31, 35), WHT); p.line([(12, 36), (19, 41), (26, 38)], ORG, 2); p.circle(17, 32, 2, ORG)   # one bitten
    p.circle(39, 36, 4, WHT); p.circle(39, 36, 2, RED); p.rect((0, 0, 47, 1), WHT)


def pisi(p):
    p.rect((0, 0, 47, 47), GRN); table(p, 38, WHT, RED); p.ell((0, 26, 40, 46), BLUE); p.ell((2, 27, 38, 43), WHT)
    for x, y in ((11, 32), (28, 33), (19, 27), (9, 21), (28, 20), (19, 12)):
        p.ell((x - 10, y - 7, x + 10, y + 7), BRN); p.ell((x - 9, y - 7, x + 9, y + 5), GOLD); p.arc((x - 7, y - 5, x + 7, y + 4), 190, 270, CREAM, 1); [p.ell((x + a - 1, y + b - 1, x + a + 2, y + b), ORG) for a, b in ((-3, 1), (3, -2), (4, 3))]
    p.rect((37, 13, 46, 30), WHT); p.rect((38, 17, 45, 29), RED); p.rect((36, 9, 47, 13), GOLD); p.rect((40, 20, 43, 24), PINK)   # jam
    p.poly([(34, 40), (45, 36), (47, 42), (38, 46)], CREAM); p.poly([(0, 0), (16, 0), (0, 10)], YEL)


def tulumba(p):
    p.rect((0, 0, 47, 47), PURP); table(p, 38, TAN, WHT); p.ell((0, 22, 47, 46), WHT); p.ell((3, 25, 44, 43), GOLD)   # a plate of syrup
    for x, y in ((12, 32), (24, 35), (36, 32), (18, 25), (30, 25), (24, 17), (12, 21), (36, 21), (24, 9)):
        p.rrect((x - 7, y - 4, x + 7, y + 4), 3, ORG); [p.rect((x - 6, y + k, x + 6, y + k), BRN) for k in (-2, 1)]; p.ell((x + 4, y - 4, x + 8, y + 4), BRN); p.rect((x + 6, y - 1, x + 7, y + 1), CREAM); p.rect((x - 4, y - 4, x, y - 4), CREAM)
    specks(p, (14, 5, 34, 24), 8, GRN); p.line([(40, 0), (40, 8)], GOLD, 3); p.circle(40, 11, 2, GOLD); p.circle(5, 7, 3, PINK); p.rect((4, 6, 6, 8), YEL)


def boyoz(p):
    p.rect((0, 0, 47, 47), LGRN); table(p, 38, BRN, GOLD); p.ell((0, 28, 38, 46), WHT)
    p.ell((1, 8, 36, 40), BRN); p.ell((2, 7, 35, 37), GOLD)                # a coil of flaky dough
    for r, c in ((14, ORG), (12, GOLD), (10, ORG), (8, GOLD), (6, BRN), (4, GOLD)): p.ell((18 - r, 21 - round(r * .85), 18 + r, 21 + round(r * .85)), c)
    [p.line([(round(18 + 6 * math.cos(a)), round(21 + 5 * math.sin(a))), (round(18 + 14 * math.cos(a + .4)), round(21 + 12 * math.sin(a + .4)))], CREAM, 1) for a in (0.2, 1.3, 2.5, 3.7, 5)]
    p.ell((32, 32, 47, 46), WHT); p.ell((36, 35, 43, 42), YEL); p.ell((38, 37, 40, 39), ORG)   # and half an egg
    tea(p, 41, 26); p.rect((0, 0, 30, 3), RED); p.rect((26, 42, 28, 43), INK); p.rect((30, 45, 31, 46), INK)


def patso(p):
    p.rect((0, 0, 47, 47), BLUE); checks(p, 36, WHT, YEL)
    for i, x in enumerate(range(3, 44, 4)): p.poly([(x, 24), (x + (i % 3 - 1) * 2, 5 + (i * 5) % 8), (x + 3 + (i % 3 - 1) * 2, 5 + (i * 5) % 8), (x + 3, 24)], YEL); p.line([(x + 3, 24), (x + 3 + (i % 3 - 1) * 2, 6 + (i * 5) % 8)], ORG, 1)   # the fries
    p.line([(4, 18), (10, 14), (16, 19), (22, 14), (28, 19), (34, 14), (42, 18)], RED, 3); p.line([(6, 22), (14, 20), (22, 23), (30, 20), (40, 22)], WHT, 2)
    p.rrect((1, 23, 46, 40), 7, BRN); p.rrect((1, 22, 46, 38), 7, TAN); p.rect((4, 22, 43, 25), CREAM); [p.line([(x, 28), (x + 4, 33)], CREAM, 1) for x in (9, 18, 27, 36)]
    p.rrect((0, 34, 47, 45), 3, WHT); [p.line([(x, 35), (x + 3, 44)], RED, 2) for x in range(4, 46, 8)]   # in its paper


def sambali(p):
    p.rect((0, 0, 47, 47), GREY); p.rect((2, 2, 45, 45), WHT); p.rect((4, 4, 43, 43), GOLD)   # a tray of it
    for j in range(3):
        for i in range(3):
            x, y = 5 + 13 * i, 5 + 13 * j
            if (i, j) == (2, 2): p.rect((x, y, x + 11, y + 11), GREY); continue
            p.rect((x, y, x + 11, y + 11), BRN); p.rect((x, y, x + 10, y + 9), ORG); p.ell((x + 3, y + 2, x + 8, y + 7), CREAM); p.rect((x + 1, y + 1, x + 2, y + 1), YEL)
    p.poly([(28, 32), (40, 28), (45, 38), (33, 43)], WHT); p.poly([(30, 31), (39, 28), (43, 36), (34, 40)], ORG); p.poly([(34, 40), (43, 36), (43, 39), (35, 43)], BRN); p.ell((34, 31, 39, 36), CREAM)   # one lifted out
    p.line([(41, 41), (47, 47)], RED, 4)


def leblebi(p):
    p.rect((0, 0, 47, 47), SKY); table(p, 39, GRN, WHT)
    for i, (x, y) in enumerate(((23, 5), (17, 8), (29, 8), (12, 12), (23, 11), (34, 12), (17, 15), (29, 15), (9, 17), (37, 17), (23, 18))): p.circle(x, y, 4, BRN); p.circle(x, y, 3, GOLD); p.dot(x - 1, y - 1, WHT); p.dot(x + 1, y + 1, ORG)
    p.poly([(4, 18), (42, 18), (24, 46), (22, 46)], WHT); [p.poly([(4 + 38 * k // 6, 18), (4 + 38 * (k + 1) // 6, 18), (23, 46)], RED) for k in (0, 2, 4)]; p.rect((4, 18, 42, 20), CREAM)   # a paper cone
    for x, y in ((37, 38), (43, 42), (34, 44), (7, 41), (13, 44), (3, 45)): p.circle(x, y, 3, BRN); p.circle(x, y, 2, GOLD); p.dot(x - 1, y - 1, WHT)


def sira(p):
    p.rect((0, 0, 47, 47), GOLD); table(p, 39, BRN, WHT)
    p.poly([(3, 7), (25, 7), (22, 43), (6, 43)], WHT); p.poly([(5, 14), (23, 14), (20, 41), (8, 41)], PURP); p.ell((5, 11, 23, 17), LPURP); p.rect((8, 19, 9, 36), LPURP)   # a cold glass
    p.line([(17, 14), (22, 0)], RED, 2); p.rect((12, 22, 17, 27), LPURP); p.rect((14, 30, 18, 34), LPURP)
    for x, y in ((30, 18), (36, 17), (42, 18), (33, 23), (39, 23), (45, 23), (30, 28), (36, 28), (42, 28), (33, 33), (39, 33), (36, 38)): p.circle(x, y, 3, PURP); p.dot(x - 1, y - 1, WHT)
    p.line([(37, 15), (38, 5)], BRN, 2); p.poly([(26, 10), (31, 4), (38, 7), (45, 3), (46, 10), (40, 14), (33, 14)], GRN); p.line([(29, 9), (43, 8)], LGRN, 1)


def walnut_sucuk(p):
    p.rect((0, 0, 47, 47), TEAL); p.rect((0, 0, 47, 5), BRN); p.rect((0, 6, 47, 6), GOLD); table(p, 40, CREAM, WHT)
    for x, l in ((6, 34), (16, 37), (26, 33)):                               # strings of them, hung to dry
        p.rect((x, 4, x, 10), WHT); y = 11
        while y < l: p.ell((x - 4, y - 3, x + 4, y + 4), DRED); p.rect((x - 2, y - 1, x - 1, y + 1), RED); y += 5
        p.rect((x, l + 2, x, l + 4), WHT)
    for x, y in ((38, 17), (40, 32)): p.circle(x, y, 7, DRED); p.circle(x, y, 5, TAN); p.line([(x, y - 5), (x, y + 5)], DRED, 1); [p.line([(x + 2 * m, y - 3), (x + 3 * m, y), (x + 2 * m, y + 3)], BRN, 1) for m in (-1, 1)]   # cut across: a walnut
    p.circle(7, 43, 4, TAN); p.line([(3, 43), (11, 43)], BRN, 1); p.ell((17, 41, 25, 47), TAN); p.line([(18, 44), (24, 44)], BRN, 1); p.circle(33, 44, 2, GRN); p.circle(38, 45, 2, GRN)


def kunefe(p):
    p.rect((0, 0, 47, 47), BLUE); table(p, 40, WHT, RED); p.ell((0, 18, 47, 46), GREY); p.ell((2, 18, 45, 42), BRN); p.ell((4, 17, 43, 39), ORG)   # in its little pan
    for i in range(26): a = i * 2.4; r = 3.4 * math.sqrt(i); x, y = round(23 + r * math.cos(a)), round(28 + .55 * r * math.sin(a)); p.line([(x - 1, y), (x + 2, y + (i % 3 - 1))], GOLD, 1)
    p.poly([(26, 26), (43, 22), (40, 34), (30, 38)], BRN); p.poly([(20, 14), (38, 7), (41, 13), (26, 21)], ORG); p.poly([(26, 21), (41, 13), (41, 16), (26, 24)], CREAM); [p.line([(24 + k, 13), (28 + k, 15)], GOLD, 1) for k in (0, 6, 11)]
    for x in (28, 32, 36, 39): p.line([(x, 22 - (x - 28) // 2), (x, 33 - (x - 28) // 4)], CREAM, 2)   # cheese that stretches
    p.poly([(7, 24), (12, 21), (18, 23), (15, 29), (9, 29)], GRN); p.rect((11, 24, 13, 25), LGRN); p.rect((29, 9, 33, 11), GRN); p.line([(40, 9), (47, 2)], WHT, 3)
    p.line([(6, 14), (9, 10), (6, 6), (9, 2)], WHT, 1); p.line([(14, 12), (17, 8), (14, 4)], WHT, 1)


BACK = dict.fromkeys(ORDER, SKY)
BACK['stuffed-mussels'] = TEAL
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


if __name__ == '__main__': main(sys.argv[1] if len(sys.argv) > 1 else 'LevelSources/food')

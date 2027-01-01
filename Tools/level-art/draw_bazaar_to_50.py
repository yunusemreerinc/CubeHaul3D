"""Draws the twenty-six pictures that bring the Bazaar theme to fifty levels (LevelSources/bazaar), one pixel per cube.

More of a weekly street market: the pyramid of tomatoes, watermelons sold by the knock, olives and pickles in tubs, eggs,
honeycomb, strings of peppers, live chicks, socks by the dozen, rugs, copper, cut flowers, the scales, the porter's basket,
the cat under the stall. All of them are this project's own drawings (no market's sign or mark, no brand, no outside
artwork). The theme places them by measured difficulty.

    python3 Tools/level-art/draw_bazaar_to_50.py LevelSources/bazaar

Needs Pillow.
"""
from fifty import *

P = 'bzr-'
NAMES = {P + k: v for k, v in {
    'tomato-pyramid': 'Pyramid of Tomatoes', 'watermelon-stall': 'Watermelon Stall', 'olive-stall': 'Olive Stall', 'pickle-tubs': 'Pickle Tubs', 'egg-trays': 'Trays of Eggs', 'fish-on-ice': 'Fish on Ice', 'cheese-wheels': 'Wheels of Cheese', 'dried-aubergines': 'Strings of Dried Aubergines',
    'sock-stall': 'Sock Stall', 'rug-seller': 'Rug Seller', 'copper-stall': 'Copper Stall', 'cut-flowers': 'Buckets of Cut Flowers', 'hanging-scale': 'Hanging Scale', 'porters-basket': 'Porter\'s Basket', 'stall-cat': 'Cat under the Stall', 'baby-chicks': 'Box of Chicks',
    'honey-jars': 'Honey Jar Stall', 'corn-seller': 'Corn on the Coals', 'lemonade-seller': 'Lemonade Seller', 'toy-stall': 'Toy Stall', 'dress-rail': 'Rail of Dresses', 'price-sign': 'Price on a Stick', 'apple-crates': 'Crates of Apples', 'village-bread': 'Village Bread Stall',
    'basket-stall': 'Basket Stall', 'market-from-above': 'Market from Above'}.items()}


def awning(p, a, b, y=0, k=6, h=8):
    for i, x in enumerate(range(0, 48, k)): c = (a, b)[i % 2]; p.rect((x, y, x + k - 1, y + h), c); p.chord((x, y + h - k // 2, x + k - 1, y + h + k // 2), 0, 180, c)
def counter(p, y, c, d): p.rect((0, y, 47, 47), c); p.rect((0, y, 47, y + 1), d)
def price(p, x, y, n, c=RED): w = len(n) * 4 + 1; p.rect((x, y, x + w, y + 6), WHT); p.txt(x + 1, y + 1, n, c)
def shine(p, x, y, r, c, d=WHT): p.circle(x, y, r, c); p.dot(x - r // 2, y - r // 2, d)


def tomato_pyramid(p):
    awning(p, GRN, WHT); counter(p, 39, BRN, GOLD)
    for j in range(5):
        for i in range(5 - j): x, y = 7 + i * 8 + j * 4, 35 - j * 5; p.circle(x, y, 4, DRED if (i + j) % 3 == 1 else RED); p.rect((x - 1, y - 3, x + 1, y - 3), GRN); p.dot(x - 2, y - 1, CORAL)
    p.rect((36, 15, 37, 24), BRN); price(p, 31, 12, '12', NAVY); p.rect((0, 42, 47, 43), DBRN)


def watermelon_stall(p):
    p.rect((0, 0, 47, 47), LBLUE); awning(p, RED, YEL); p.rect((0, 33, 47, 47), TAN)
    for x, y in ((10, 30), (28, 30), (19, 20)): p.circle(x, y, 8, GRN); [p.arc((x - k, y - 8, x + k, y + 8), 90, 270, DGRN, 1) for k in (3, 7)]; [p.arc((x - k, y - 8, x + k, y + 8), 270, 90, DGRN, 1) for k in (3, 7)]
    p.chord((26, 28, 46, 48), 0, 180, GRN); p.chord((27, 29, 45, 47), 0, 180, WHT); p.chord((29, 30, 43, 45), 0, 180, RED); [p.rect((x, y, x, y + 1), INK) for x, y in ((32, 40), (36, 42), (40, 40), (36, 39))]; p.poly([(38, 13), (46, 13), (46, 24), (38, 24)], WHT); p.txt(41, 16, '9', RED); p.rect((3, 40, 20, 42), BRN); p.rect((3, 44, 20, 46), BRN)


def olive_stall(p):
    awning(p, PURP, CREAM); counter(p, 43, BRN, DBRN)
    for (x, y), c, d in zip(((12, 21), (35, 21), (12, 36), (35, 36)), (GRN, INK, LGRN, PURP), (LGRN, GREY, DGRN, LPURP)):
        p.ell((x - 11, y - 6, x + 11, y + 7), WHT); p.ell((x - 9, y - 5, x + 9, y + 4), OLIVE); [p.rect((x + a, y + b, x + a + 2, y + b + 1), c) for a, b in ((-7, -1), (-3, -3), (1, -4), (5, -2), (-5, 2), (-1, 0), (3, 1), (-1, 3))]; [p.dot(x + a, y + b, d) for a, b in ((-7, -1), (1, -4), (3, 1), (-5, 2))]
    p.line([(21, 12), (16, 20)], LGREY, 2); p.ell((12, 18, 18, 22), LGREY)


def pickle_tubs(p):
    p.rect((0, 0, 47, 47), YEL); awning(p, GRN, WHT); p.rect((0, 40, 47, 47), GREY)
    for x, c, d in ((8, BLUE, GRN), (24, RED, LGRN), (40, BLUE, ORG)): p.rrect((x - 7, 24, x + 7, 44), 2, c); p.ell((x - 7, 20, x + 7, 28), WHT); p.ell((x - 6, 21, x + 6, 27), OLIVE); [p.rrect((x + a, 20 + b, x + a + 2, 25 + b), 1, d) for a, b in ((-4, 0), (0, -1), (3, 1))]; p.rect((x - 4, 32, x + 4, 38), WHT); p.rect((x - 2, 34, x + 2, 36), d)
    p.line([(24, 11), (24, 20)], BRN, 1); [p.ell((x, 12, x + 4, 18), GRN) for x in (5, 37)]


def egg_trays(p):
    counter(p, 0, TEAL, DGRN)
    for y0, c, d in ((4, CREAM, TAN), (26, TAN, BRN)):
        p.rect((2, y0, 36, y0 + 19), GREY); [(p.ell((4 + i * 6, y0 + 2 + j * 6, 8 + i * 6, y0 + 7 + j * 6), c if (i + j) % 4 else WHT), p.dot(7 + i * 6, y0 + 6 + j * 6, d)) for i in range(5) for j in range(3)]
    p.rect((26, 33, 32, 38), GREY); p.ell((38, 9, 46, 19), WHT); p.ell((40, 11, 45, 16), YEL); p.poly([(38, 27), (47, 27), (47, 41), (38, 41)], RED); p.txt(39, 29, '3', WHT); p.txt(43, 29, '0', WHT); p.rect((40, 36, 45, 37), YEL)


def fish_on_ice(p):
    p.rect((0, 0, 47, 47), BLUE); awning(p, NAVY, WHT); p.poly([(3, 15), (44, 15), (47, 42), (0, 42)], LBLUE); [p.poly([(x, y), (x + 3, y - 1), (x + 4, y + 2), (x + 1, y + 3)], WHT) for x, y in ((5, 17), (14, 20), (26, 17), (38, 20), (3, 29), (20, 28), (33, 31), (42, 29), (8, 38), (24, 38), (39, 38))]
    for x, y, c, d in ((15, 23, GREY, INK), (33, 25, CORAL, RED), (14, 34, CORAL, RED), (34, 36, GREY, INK)): p.ell((x - 8, y - 3, x + 6, y + 3), c); p.poly([(x - 7, y), (x - 12, y - 4), (x - 12, y + 4)], c); p.dot(x + 3, y - 1, INK); p.line([(x - 4, y), (x + 1, y)], d, 1)
    p.chord((41, 12, 47, 22), 180, 360, YEL); p.ell((39, 15, 47, 21), YEL); p.rect((0, 43, 47, 47), TEAL)


def cheese_wheels(p):
    p.rect((0, 0, 47, 47), LGRN); awning(p, YEL, WHT); counter(p, 40, BRN, DBRN)
    for x, y, w, c, d in ((3, 30, 19, GOLD, ORG), (5, 21, 15, YEL, GOLD), (27, 31, 18, CREAM, TAN)): p.rect((x, y + 2, x + w, y + 8), d); p.ell((x, y + 5, x + w, y + 11), d); p.ell((x, y - 2, x + w, y + 5), c)
    p.poly([(28, 28), (42, 21), (43, 29)], GOLD); p.circle(38, 26, 1, ORG); p.rrect((12, 13, 21, 20), 3, RED); p.rect((15, 15, 18, 17), WHT); p.line([(26, 17), (35, 12)], GREY, 3); p.line([(35, 12), (40, 9)], BRN, 3)


def dried_aubergines(p):
    p.rect((0, 0, 47, 47), ORG); p.rect((0, 2, 47, 5), BRN)
    for x, c, d in ((6, PURP, DPURP), (18, RED, DRED), (30, PURP, DPURP), (42, GRN, DGRN)): p.rect((x, 5, x, 40), CREAM); [(p.poly([(x - 4, y), (x + 4, y), (x + 3, y + 5), (x - 3, y + 5)], c), p.rect((x - 4, y, x + 4, y), d)) for y in range(8, 40, 7)]; p.circle(x, 42, 1, CREAM)
    p.rect((0, 45, 47, 47), BRN)


def sock_stall(p):
    awning(p, PINK, WHT); p.rect((0, 12, 47, 47), SKY); p.rect((0, 15, 47, 16), BRN); cs = ((RED, WHT), (GRN, YEL), (NAVY, ORG), (PURP, WHT), (YEL, RED), (WHT, BLUE), (ORG, NAVY), (TEAL, CREAM))
    for k, (c, d) in enumerate(cs): x, y = 3 + k % 4 * 11, 17 + k // 4 * 15; p.rect((x, y, x + 4, y + 8), c); p.rrect((x, y + 7, x + 8, y + 12), 1, c); p.rect((x, y + 2, x + 4, y + 3), d); p.rect((x, y + 5, x + 4, y + 5), d); p.rect((x + 7, y + 8, x + 8, y + 11), d); p.rect((x + 2, y - 1, x + 2, y), INK)
    p.rect((0, 31, 47, 31), BRN); p.rect((0, 46, 47, 47), BRN)


def rug_seller(p):
    p.rect((0, 0, 47, 47), TAN); p.rect((2, 2, 27, 41), RED); p.rect((4, 5, 25, 38), NAVY); p.rect((6, 7, 23, 36), RED); p.poly([(14, 9), (22, 21), (14, 34), (7, 21)], YEL); p.poly([(14, 15), (18, 21), (14, 28), (11, 21)], TEAL); [p.rect((x, 42, x, 44), CREAM) for x in range(3, 28, 2)]; [p.rect((x, 5, x + 1, 6), YEL) for x in range(5, 25, 4)]; [p.rect((x, 37, x + 1, 38), YEL) for x in range(5, 25, 4)]
    for y, c, d in ((10, PURP, YEL), (21, GRN, CREAM), (32, BLUE, ORG)): p.rect((31, y, 47, y + 8), c); p.circle(33, y + 4, 4, c); p.circle(33, y + 4, 2, d); p.circle(33, y + 4, 1, c); p.rect((40, y, 41, y + 8), d)


def copper_stall(p):
    p.rect((0, 0, 47, 47), TEAL); p.rect((0, 20, 47, 22), BRN); p.rect((0, 43, 47, 47), BRN); [p.rect((x, 0, x, 4), INK) for x in (8, 24, 40)]; p.ell((2, 4, 15, 17), ORG); p.ell((4, 6, 13, 15), RUST); p.ell((18, 3, 31, 16), ORG); p.ell((20, 5, 29, 14), CORAL); p.ell((33, 4, 46, 17), ORG); p.ell((35, 6, 44, 15), RUST)
    p.ell((3, 27, 19, 43), ORG); p.rect((8, 23, 14, 29), ORG); p.rect((6, 22, 16, 24), RUST); p.tube([(18, 36), (23, 28)], ORG, 3); p.tube([(4, 31), (1, 36), (5, 40)], RUST, 2); p.line([(7, 33), (15, 33)], RUST, 1); p.poly([(27, 34), (39, 34), (37, 43), (29, 43)], RUST); p.line([(39, 35), (47, 28)], BRN, 2); p.rect((26, 32, 40, 34), ORG); p.circle(8, 34, 1, CREAM)


def cut_flowers(p):
    p.rect((0, 0, 47, 47), LBLUE); awning(p, LGRN, WHT); p.rect((0, 42, 47, 47), GREY)
    for x, c, d, b in ((8, RED, DRED, BLUE), (24, YEL, ORG, RED), (40, PINK, WHT, TEAL)): [p.line([(x, 34), (x + a, y)], GRN, 1) for a, y in ((-5, 20), (0, 17), (5, 20))]; [(p.circle(x + a, y, 3, c), p.circle(x + a, y, 1, d)) for a, y in ((-5, 22), (5, 22), (0, 18), (0, 26))]; p.poly([(x - 6, 31), (x + 6, 31), (x + 4, 45), (x - 4, 45)], b); p.rect((x - 6, 31, x + 6, 32), LGREY)


def hanging_scale(p):
    p.rect((0, 0, 47, 47), CORAL); awning(p, BLUE, WHT); p.rect((23, 10, 24, 15), INK); p.circle(23, 21, 7, INK); p.circle(23, 21, 5, WHT); p.line([(23, 21), (26, 18)], RED, 1); [p.dot(round(a), round(b), INK) for a, b in (at(23, 21, k, 4) for k in range(0, 360, 60))]; [p.line([(23, 28), (x, 36)], INK, 1) for x in (8, 23, 39)]; p.chord((6, 25, 41, 46), 0, 180, LGREY); p.rect((6, 35, 41, 37), GREY)
    [p.circle(x, y, 3, c) for x, y, c in ((13, 34, ORG), (20, 33, ORG), (27, 33, ORG), (34, 34, ORG), (24, 30, ORG))]; [p.dot(x, y, GRN) for x, y in ((13, 32), (20, 31), (27, 31), (34, 32))]; p.rect((2, 42, 12, 47), YEL); p.rect((36, 42, 45, 47), YEL)


def porters_basket(p):
    p.rect((0, 0, 47, 47), LGRN); p.rect((0, 40, 47, 47), TAN); p.poly([(5, 12), (34, 12), (29, 38), (10, 38)], BRN); [p.line([(6 + k // 3, 12 + k), (33 - k // 3, 12 + k)], GOLD, 1) for k in range(3, 26, 5)]; [p.line([(x, 13), (x + (19 - x) // 4, 38)], DBRN, 1) for x in (11, 19, 27)]; [p.circle(x, y, 4, c) for x, y, c in ((10, 9, RED), (18, 7, ORG), (26, 9, YEL))]; leaf(p, 30, 11, 8, -8, GRN, DGRN); leaf(p, 29, 10, 3, -10, GRN, DGRN)
    p.tube([(33, 16), (40, 22), (31, 34)], RED, 2); head(p, 42, 20, 4, SKIN, INK, hat=NAVY); p.rrect((37, 25, 47, 36), 2, BLUE); p.rect((38, 36, 41, 44), NAVY); p.rect((43, 36, 46, 44), NAVY); p.rect((3, 10, 36, 13), GOLD)


def stall_cat(p):
    awning(p, RED, WHT, 0, 6, 5); p.rect((0, 9, 47, 19), TEAL); [p.circle(x, 16, 3, c) for x, c in zip(range(4, 48, 7), (ORG, RED, GRN, ORG, RED, GRN, ORG))]; p.rect((0, 19, 47, 23), BRN); p.rect((0, 24, 47, 47), DBRN); p.rect((2, 24, 5, 47), BRN); p.rect((42, 24, 45, 47), BRN); p.ell((12, 33, 36, 46), GREY); p.circle(18, 33, 6, GREY); p.poly([(12, 32), (12, 24), (17, 28)], GREY); p.poly([(24, 32), (24, 24), (19, 28)], GREY); p.rect((14, 32, 16, 33), YEL); p.rect((20, 32, 22, 33), YEL); p.rect((17, 35, 19, 36), PINK)
    p.tube([(34, 42), (40, 38), (38, 31)], GREY, 3); [p.line([(x, 34), (x + 1, 38)], LGREY, 1) for x in (26, 29, 32)]; p.rect((0, 45, 47, 47), TAN); p.ell((6, 41, 11, 44), ORG)


def baby_chicks(p):
    p.rect((0, 0, 47, 47), LBLUE); p.rect((0, 38, 47, 47), TAN); p.rect((3, 20, 44, 44), GOLD)
    for x, y in ((9, 17), (23, 15), (37, 17), (16, 24), (30, 24)): p.circle(x, y, 6, YEL); p.dots(((x - 2, y - 1), (x + 2, y - 1)), INK); p.poly([(x - 1, y + 1), (x + 1, y + 1), (x, y + 2)], RED)
    p.rect((3, 28, 44, 44), BRN); [p.rect((3, y, 44, y), DBRN) for y in (33, 39)]; p.rect((3, 28, 44, 29), GOLD); p.rect((17, 32, 30, 40), WHT); p.txt(20, 34, '20', RED); [p.line([(x, 4), (x + 3, 8)], GOLD, 1) for x in (5, 20, 38)]


def honey_jars(p):
    p.rect((0, 0, 47, 47), LGRN); awning(p, ORG, CREAM); p.rect((0, 27, 47, 29), BRN); counter(p, 44, BRN, DBRN)
    for x, y, c in ((7, 26, GOLD), (19, 26, ORG), (31, 26, RUST), (43, 26, GOLD), (13, 43, RUST), (25, 43, GOLD)): p.rrect((x - 4, y - 10, x + 4, y), 1, c); p.rect((x - 4, y - 12, x + 4, y - 10), WHT); p.rect((x - 2, y - 7, x + 2, y - 3), CREAM)
    p.rect((33, 32, 46, 43), YEL); [p.circle(x, y, 1, ORG) for x, y in ((35, 34), (39, 34), (43, 34), (37, 37), (41, 37), (45, 37), (35, 40), (39, 40), (43, 40))]; p.rect((3, 34, 5, 41), YEL); p.rect((3, 36, 5, 36), INK); p.rect((3, 39, 5, 39), INK); p.ell((0, 33, 3, 38), WHT)


def corn_seller(p):
    p.rect((0, 0, 47, 47), NAVY); awning(p, YEL, WHT); p.rect((3, 31, 44, 42), RED); p.rect((3, 28, 44, 31), INK); [p.rect((x, 26, x + 2, 28), ORG) for x in range(4, 44, 5)]; p.rect((3, 24, 44, 25), GREY)
    for x in (7, 17, 27): p.ell((x, 17, x + 7, 25), YEL); [p.rect((a, b, a, b), BRN) for a, b in ((x + 2, 19), (x + 5, 21), (x + 3, 23), (x + 5, 18))]; p.poly([(x + 1, 24), (x + 6, 24), (x + 3, 29)], LGRN)
    p.line([(40, 25), (40, 12)], GRN, 2); p.ell((37, 12, 44, 23), GOLD); p.circle(10, 43, 4, INK); p.circle(10, 43, 1, YEL); p.circle(37, 43, 4, INK); p.circle(37, 43, 1, YEL); p.rect((15, 34, 32, 39), WHT); p.txt(17, 34, 'CORN', RED); steam(p, (12, 31), 16, 4, LGREY)


def lemonade_seller(p):
    p.rect((0, 0, 47, 47), SKY); awning(p, YEL, WHT); counter(p, 40, GRN, DGRN); p.rrect((4, 14, 24, 39), 4, WHT); p.rrect((6, 18, 22, 37), 3, YEL); p.rect((3, 12, 25, 15), GREY); [(p.circle(x, y, 3, CREAM), p.circle(x, y, 2, GOLD)) for x, y in ((10, 23), (17, 28), (11, 33))]; p.rect((22, 32, 28, 34), GREY); p.rect((27, 34, 28, 36), GREY)
    p.poly([(31, 26), (43, 26), (41, 39), (33, 39)], WHT); p.poly([(33, 29), (41, 29), (40, 37), (34, 37)], YEL); p.line([(37, 29), (41, 18)], RED, 1); p.circle(32, 26, 3, GOLD); leaf(p, 36, 27, -3, -6, GRN); p.ell((7, 42, 15, 47), GOLD); p.ell((18, 42, 26, 47), GOLD); p.ell((29, 42, 37, 47), LGRN)


def toy_stall(p):
    p.rect((0, 0, 47, 47), LPURP); awning(p, TEAL, WHT); p.rect((0, 28, 47, 30), BRN); counter(p, 44, BRN, DBRN); p.circle(8, 22, 5, BRN); p.circle(4, 17, 2, BRN); p.circle(12, 17, 2, BRN); p.circle(8, 24, 2, CREAM); p.dots(((6, 21), (10, 21)), INK); p.rect((18, 20, 30, 26), RED); p.rect((21, 16, 27, 20), RED); p.rect((22, 17, 26, 19), LBLUE); p.circle(20, 27, 2, INK); p.circle(28, 27, 2, INK); p.circle(40, 21, 6, WHT); p.poly([(40, 15), (40, 27), (34, 21)], BLUE); p.rect((34, 20, 46, 22), YEL)
    p.poly([(5, 43), (5, 33), (11, 33), (11, 43)], GRN); p.rect((11, 37, 18, 43), YEL); p.circle(8, 43, 2, INK); p.circle(15, 43, 2, INK); p.poly([(25, 32), (32, 38), (25, 43), (19, 38)], ORG); p.rect((24, 30, 26, 33), INK); p.rect((35, 38, 39, 43), RED); p.rect((40, 38, 44, 43), BLUE); p.rect((38, 33, 42, 37), YEL)


def dress_rail(p):
    p.rect((0, 0, 47, 47), CREAM); awning(p, PURP, WHT); p.rect((1, 14, 46, 15), GREY); p.rect((1, 14, 2, 46), GREY); p.rect((45, 14, 46, 46), GREY); p.rect((0, 45, 47, 47), TAN)
    for x, c, d in ((10, RED, WHT), (23, TEAL, YEL), (36, ORG, PURP)): p.line([(x, 15), (x - 4, 19)], INK, 1); p.line([(x, 15), (x + 4, 19)], INK, 1); p.poly([(x - 4, 19), (x + 4, 19), (x + 3, 26), (x + 6, 42), (x - 6, 42), (x - 3, 26)], c); p.rect((x - 3, 26, x + 3, 27), d); p.rect((x - 6, 40, x + 6, 41), d); [p.rect((x + a, b, x + a + 1, b + 1), d) for a, b in ((-3, 31), (2, 33), (-2, 36))]


def price_sign(p):
    p.rect((0, 0, 47, 47), LBLUE); p.rect((0, 32, 47, 47), BRN); [p.circle(x, y, 5, c) for y, r in ((36, 0), (43, 5)) for x, c in zip(range(3 + r, 52, 10), (GRN, LGRN, GRN, LGRN, GRN))]; [p.rect((x, y, x, y + 1), BRN) for y, r in ((31, 0), (38, 5)) for x in range(3 + r, 48, 10)]; p.rect((22, 24, 25, 36), TAN); p.rrect((5, 3, 42, 25), 1, BRN); p.rrect((7, 5, 40, 23), 1, INK); p.txt(11, 8, '15', YEL, 2); p.txt(29, 8, 'TL', WHT); p.rect((11, 20, 36, 20), RED); p.line([(28, 17), (38, 14)], WHT, 1); p.sparks(((3, 29), (44, 28)), ORG)


def apple_crates(p):
    p.rect((0, 0, 47, 47), TEAL); awning(p, RED, CREAM)
    for x, y, c, d in ((1, 15, RED, DRED), (25, 15, GRN, DGRN), (1, 32, YEL, GOLD), (25, 32, RED, DRED)):
        p.rect((x, y + 4, x + 21, y + 14), TAN); [(p.circle(x + 3 + i * 5, y + 4, 3, c), p.dot(x + 3 + i * 5, y + 1, BRN), p.dot(x + 4 + i * 5, y + 5, d)) for i in range(4)]; p.rect((x, y + 7, x + 21, y + 9), TAN); p.rect((x, y + 10, x + 21, y + 10), BRN); p.rect((x, y + 11, x + 21, y + 14), TAN); p.rect((x, y + 5, x + 1, y + 14), BRN); p.rect((x + 20, y + 5, x + 21, y + 14), BRN)
    p.rect((9, 26, 14, 31), WHT); p.txt(10, 26, '7', BLUE)


def village_bread(p):
    p.rect((0, 0, 47, 47), SKY); awning(p, BRN, CREAM); counter(p, 40, WHT, RED); [p.rect((x, 42, x + 3, 47), RED) for x in range(0, 48, 8)]
    for x, y, r in ((12, 31, 10), (35, 32, 9), (24, 21, 9)): p.ell((x - r, y - r + 3, x + r, y + r - 2), RUST); p.ell((x - r + 2, y - r + 4, x + r - 2, y + r - 5), ORG); [p.line([(x - r // 2 + k * 4, y - 3), (x - r // 2 + 3 + k * 4, y + 2)], CREAM, 1) for k in range(3)]
    p.poly([(39, 12), (46, 15), (42, 23), (36, 19)], GOLD); p.circle(4, 16, 2, GOLD); p.line([(4, 16), (10, 20)], GOLD, 1)


def basket_stall(p):
    p.rect((0, 0, 47, 47), LGRN); awning(p, ORG, WHT); p.rect((0, 43, 47, 47), TAN)
    def bk(x, y, w, h, c, d): p.arc((x + 1, y - h, x + w - 1, y + h), 180, 360, d, 2); p.poly([(x, y), (x + w, y), (x + w - 2, y + h), (x + 2, y + h)], c); [p.line([(x + 1, v), (x + w - 1, v)], d, 1) for v in range(y + 3, y + h, 3)]; p.rect((x, y, x + w, y + 1), d)
    bk(2, 19, 17, 9, GOLD, BRN); bk(26, 19, 19, 9, RUST, DBRN); bk(1, 36, 21, 9, TAN, BRN); bk(27, 36, 19, 9, GOLD, BRN); [p.circle(x, 35, 2, c) for x, c in ((32, RED), (37, YEL), (41, RED))]; p.rect((27, 36, 46, 37), BRN)


def market_from_above(p):
    p.rect((0, 0, 47, 47), LGREY); cs = ((RED, WHT), (YEL, ORG), (TEAL, WHT), (PURP, WHT), (GRN, WHT), (BLUE, WHT), (ORG, WHT), (RED, YEL))
    for k, (a, b) in enumerate(cs): x, y = (1, 27)[k % 2], 1 + k // 2 * 12; [p.rect((x + i * 4, y, x + i * 4 + 3, y + 8), a if i % 2 else b) for i in range(5)]; [p.circle(x + 2 + i * 4, y + 10, 1, (RED, GRN, YEL)[(i + k) % 3]) for i in range(5)]
    for x, y, c in ((23, 4, INK), (24, 14, BRN), (22, 22, INK), (25, 31, INK), (23, 41, BRN), (23, 36, BRN)): p.circle(x, y, 1, c)


BACK = {k[len(P):]: CREAM for k in NAMES}

if __name__ == '__main__': run(NAMES, BACK, globals(), 'bazaar', P)

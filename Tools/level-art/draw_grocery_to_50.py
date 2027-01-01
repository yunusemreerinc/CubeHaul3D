"""Draws the twenty-six pictures that bring the Grocery theme to fifty levels (LevelSources/grocery), one pixel per cube.

What else the corner grocer's shelves, fridge and freezer hold, each packet, tin, tub and jar in its own colours on its own
shelf, and the basket and the receipt at the till. All of them are this project's own drawings (no outside artwork, no real
brand or logo); the theme places them by measured difficulty.

    python3 Tools/level-art/draw_grocery_to_50.py LevelSources/grocery

Needs Pillow.
"""
from fifty import *

NAMES = {'milk-carton': 'Carton of Milk', 'egg-box': 'Box of Ten Eggs', 'tuna-tin': 'Tin of Tuna', 'tomato-paste-tin': 'Tin of Tomato Paste', 'olive-jar': 'Jar of Olives',
         'pickle-jar': 'Jar of Gherkins', 'spaghetti-packet': 'Packet of Spaghetti', 'rice-bag': 'Bag of Rice', 'cereal-box': 'Box of Cereal', 'yogurt-tub': 'Tub of Yogurt',
         'feta-block': 'White Cheese in Brine', 'honey-jar': 'Jar of Honey', 'hazelnut-spread': 'Hazelnut Spread', 'mayonnaise': 'Mayonnaise', 'biscuit-packet': 'Packet of Biscuits',
         'dish-soap': 'Dish Soap', 'washing-powder': 'Washing Powder', 'kitchen-sponges': 'Kitchen Sponges', 'toilet-rolls': 'Pack of Toilet Rolls', 'cat-food': 'Tin of Cat Food',
         'bulb-box': 'Light Bulb in a Box', 'ice-cream-tub': 'Ice Cream Tub', 'frozen-peas': 'Frozen Peas', 'grape-vinegar': 'Grape Vinegar', 'shopping-basket': 'Shopping Basket',
         'till-receipt': 'Till Receipt'}


def shelf(p, y, c=BRN, e=GOLD, tags=(4, 20, 36)):                          # a shelf's front with price tags
    p.rect((0, y, 47, 47), c); p.rect((0, y, 47, y + 1), e)
    for x in tags: p.rect((x, y + 3, x + 7, y + 6), WHT); p.rect((x + 1, y + 4, x + 4, y + 4), RED)
def tin(p, x0, y0, x1, y1, c, lid=LGREY):                                  # a round tin standing up
    w = (x1 - x0) // 8 + 1; p.ell((x0, y1 - w, x1, y1 + w), c); p.rect((x0, y0, x1, y1), c); p.ell((x0, y0 - w, x1, y0 + w), lid)
def jar(p, x0, y0, x1, y1, c, lid):                                        # a glass jar full to the neck
    p.rrect((x0, y0 + 5, x1, y1), 4, LBLUE); p.rrect((x0 + 2, y0 + 9, x1 - 2, y1 - 2), 3, c); p.rrect((x0 + 2, y0, x1 - 2, y0 + 6), 1, lid)


def milk_carton(p):
    shelf(p, 40, TEAL, WHT); p.poly([(12, 14), (17, 5), (33, 5), (37, 14)], BLUE); p.rect((16, 2, 34, 5), WHT); p.rect((12, 14, 30, 40), WHT); p.poly([(30, 14), (37, 14), (37, 38), (30, 40)], LBLUE)
    p.rect((12, 31, 30, 40), LGRN); p.poly([(30, 31), (37, 30), (37, 38), (30, 40)], GRN); p.circle(33, 9, 3, RED); p.txt(13, 17, 'MILK', BLUE)
    p.rect((15, 25, 25, 31), INK); p.rect((16, 24, 24, 30), WHT); p.spots(((17, 25), (21, 27)), INK, 3, 3); p.rect((15, 31, 16, 34), WHT); p.rect((23, 31, 24, 34), WHT); p.rect((25, 24, 28, 28), PINK)   # a cow
    p.rrect((1, 26, 8, 40), 1, LBLUE); p.rect((2, 30, 7, 39), WHT); p.circle(43, 35, 4, GOLD)


def egg_box(p):
    p.rect((0, 42, 47, 47), TEAL); p.rrect((2, 3, 45, 20), 2, GREY); p.rect((5, 6, 42, 17), LGREY); p.rrect((13, 7, 34, 16), 1, YEL); p.txt(20, 9, '10', RED); p.circle(10, 11, 2, WHT); p.circle(37, 11, 2, WHT)
    for i in range(5): x = 6 + i * 9; p.ell((x - 4, 20, x + 4, 31), (CREAM, WHT, CREAM, TAN, CREAM)[i])
    for i in range(5): x = 6 + i * 9; p.ell((x - 4, 26, x + 4, 38), (TAN, CREAM, WHT, CREAM, TAN)[i])
    p.rect((1, 34, 46, 43), GREY); [p.poly([(x - 2, 34), (x + 2, 34), (x, 30)], GREY) for x in range(1, 48, 9)]; p.rect((3, 39, 44, 40), LGREY)


def tuna_tin(p):
    shelf(p, 41, NAVY, LGREY); tin(p, 5, 20, 42, 36, BLUE); p.ell((9, 16, 38, 24), GREY); p.ell((26, 17, 33, 20), WHT); p.ell((28, 18, 31, 19), GREY)
    p.ell((12, 26, 32, 37), SKY); p.poly([(13, 31), (6, 26), (6, 37)], SKY); p.ell((14, 31, 31, 37), WHT); p.dot(28, 29, INK); p.poly([(19, 27), (24, 23), (25, 27)], SKY); p.rect((34, 27, 40, 30), YEL); p.rect((34, 32, 40, 33), WHT)
    p.circle(8, 8, 5, YEL); p.circle(8, 8, 3, WHT); [p.line([(8, 8), at(8, 8, a, 3)], YEL) for a in (0, 60, 120, 180, 240, 300)]; p.line([(20, 8), (44, 8)], WHT, 1); p.line([(26, 4), (40, 4)], WHT, 1)


def tomato_paste_tin(p):
    shelf(p, 42, BRN, GOLD); tin(p, 11, 8, 36, 38, RED); p.ell((14, 6, 33, 10), GREY); p.rect((11, 13, 36, 14), GOLD); p.rect((11, 35, 36, 36), GOLD)
    p.circle(23, 24, 8, CORAL); p.poly([(23, 20), (16, 16), (21, 15), (23, 12), (26, 15), (31, 16)], GRN); p.rect((17, 32, 29, 34), WHT)
    p.circle(5, 36, 5, RED); p.poly([(5, 33), (1, 31), (9, 31)], GRN); p.circle(43, 36, 5, RED); p.poly([(43, 33), (39, 31), (47, 31)], GRN); p.line([(18, 21), (19, 26)], WHT, 1)


def olive_jar(p):
    shelf(p, 42, ORG, DBRN); jar(p, 9, 3, 38, 42, GRN, GOLD)
    for i, (x, y) in enumerate(((15, 15), (23, 14), (31, 16), (19, 21), (27, 22), (14, 27), (33, 28), (15, 37), (23, 38), (31, 37))): p.ell((x - 3, y - 2, x + 3, y + 3), (INK, OLIVE)[i % 2]); p.dot(x - 1, y - 1, WHT)
    p.rect((11, 25, 36, 34), CREAM); p.ell((14, 26, 21, 33), OLIVE); p.rect((17, 29, 18, 30), RED); p.line([(22, 30), (33, 27)], DGRN, 2); leaf(p, 26, 29, 5, 4, DGRN); leaf(p, 29, 28, 4, -4, DGRN)
    p.circle(43, 39, 3, INK); p.circle(4, 39, 3, INK)


def pickle_jar(p):
    p.check((0, 38, 47, 47), 5, WHT, RED); jar(p, 7, 4, 32, 43, LGRN, RED)
    for x, y, h in ((11, 15, 24), (17, 13, 27), (23, 15, 25), (28, 17, 22)): p.rrect((x - 2, y, x + 2, y + h), 2, GRN); p.spots(((x - 1, y + 4), (x + 1, y + 9), (x - 1, y + 15), (x, y + 20)), DGRN)
    p.rect((9, 26, 30, 34), YEL); p.line([(12, 30), (20, 30)], GRN, 3); p.rect((22, 28, 28, 29), RED); p.rect((22, 31, 26, 32), RED)
    p.ell((36, 17, 45, 42), GRN); p.rect((40, 14, 41, 18), DGRN); p.spots(((39, 22), (42, 27), (39, 32), (42, 36)), DGRN, 2, 2); p.circle(40, 8, 4, WHT); p.rect((38, 6, 42, 7), LGRN)


def spaghetti_packet(p):
    shelf(p, 43, BRN, DBRN, ()); p.rrect((13, 2, 34, 45), 2, BLUE); [p.rect((x, 4, x, 43), GOLD if x % 2 else YEL) for x in range(15, 33)]; p.rect((13, 3, 34, 5), NAVY); p.rect((13, 41, 34, 43), NAVY)
    p.rect((13, 9, 34, 15), BLUE); p.txt(15, 10, 'PASTA', WHT); p.ell((16, 24, 31, 37), BLUE); p.ell((18, 26, 29, 35), WHT); [p.arc((18 + k, 26 + k, 29 - k, 35 - k), 0, 360, GOLD, 1) for k in (1, 3)]; p.circle(23, 30, 1, RED)
    for x in (3, 7, 40, 44): p.line([(x, 20), (x + 1, 43)], YEL, 1)
    p.circle(5, 12, 4, RED); p.rect((4, 7, 6, 8), GRN); p.circle(42, 12, 4, RED); p.rect((41, 7, 43, 8), GRN)


def rice_bag(p):
    shelf(p, 43, TEAL, WHT, ()); p.rrect((8, 7, 39, 45), 4, WHT); p.poly([(14, 8), (33, 8), (37, 1), (10, 1)], WHT); p.rect((13, 7, 34, 9), RED)
    p.rect((8, 14, 39, 22), GRN); p.txt(16, 16, 'RICE', WHT); p.rrect((13, 26, 34, 41), 2, LBLUE)
    for i in range(22): x, y = 15 + (i * 7) % 18, 28 + (i * 5) % 12; p.line([(x, y), (x + 1, y + 1)], WHT if i % 3 else GREY, 1)
    for x in (3, 44): p.line([(x, 43), (x, 22)], GRN, 1); [p.line([(x, y), (x + d, y - 3)], GOLD, 2) for y in (24, 29, 34) for d in (-2, 2)]


def cereal_box(p):
    shelf(p, 43, LGREY, GREY, ()); p.rect((7, 2, 35, 44), YEL); p.poly([(35, 2), (41, 5), (41, 42), (35, 44)], ORG); p.rect((7, 2, 35, 13), RED); p.txt(10, 5, 'CRUNCH', WHT)
    p.ell((9, 24, 33, 42), BLUE); p.ell((10, 21, 32, 31), WHT)
    for i, (x, y) in enumerate(((13, 23), (18, 21), (23, 24), (28, 23), (17, 26), (26, 27), (21, 28))): ring(p, x + 1, y + 1, 2, (ORG, GRN, RED, PURP)[i % 4], 1)
    p.line([(31, 24), (37, 14)], GREY, 2); p.poly([(15, 15), (19, 15), (18, 20), (16, 20)], WHT); p.sparks(((27, 17), (11, 18)), WHT)


def yogurt_tub(p):
    shelf(p, 42, SKY, WHT); p.poly([(5, 14), (36, 14), (33, 42), (8, 42)], WHT); p.ell((3, 9, 38, 18), BLUE); p.ell((6, 10, 35, 16), WHT); p.ell((13, 11, 27, 14), LBLUE)
    p.poly([(6, 22), (35, 22), (34, 35), (7, 35)], LGRN); p.ell((12, 24, 22, 33), WHT); p.rect((14, 27, 15, 29), INK); p.rect((19, 27, 20, 29), INK); p.rect((15, 31, 19, 32), PINK); p.rect((11, 24, 13, 26), INK); p.rect((21, 24, 23, 26), INK); p.rect((25, 26, 32, 27), GRN); p.rect((25, 30, 31, 31), GRN)
    p.line([(42, 2), (37, 24)], GREY, 2); p.ell((34, 24, 40, 32), GREY); p.ell((42, 32, 47, 42), BLUE); p.sparks(((8, 4), (22, 4)), WHT)


def feta_block(p):
    p.rect((0, 38, 47, 47), GOLD); p.rrect((3, 10, 44, 42), 4, LBLUE); p.rect((5, 16, 42, 40), SKY)
    p.poly([(9, 20), (30, 20), (35, 24), (35, 37), (14, 37), (9, 33)], WHT); p.line([(14, 24), (35, 24)], LGREY, 1); p.line([(14, 24), (14, 37)], LGREY, 1); p.line([(9, 20), (14, 24)], LGREY, 1); p.spots(((18, 27), (25, 30), (31, 27), (20, 34), (29, 35)), LGREY, 2, 1)
    p.rrect((1, 6, 46, 13), 2, RED); p.rect((4, 9, 43, 10), WHT); leaf(p, 38, 33, 4, -12, GRN); p.circle(40, 20, 2, INK); p.circle(38, 36, 2, INK)
    p.rect((18, 2, 29, 6), RED)


def honey_jar(p):
    shelf(p, 43, BRN, DBRN, ()); p.rrect((7, 10, 34, 44), 5, ORG); p.rrect((9, 13, 32, 42), 4, GOLD); p.rrect((8, 3, 33, 11), 2, YEL); p.rect((10, 5, 31, 6), WHT); p.rect((11, 15, 12, 38), YEL)
    p.rect((9, 21, 32, 35), WHT); p.ell((14, 25, 25, 33), YEL); p.rect((17, 25, 18, 33), INK); p.rect((21, 25, 22, 33), INK); p.circle(26, 29, 2, INK); p.ell((15, 21, 20, 26), LBLUE); p.ell((20, 21, 25, 26), LBLUE)
    p.line([(46, 4), (40, 24)], DBRN, 2); [p.ell((36, y, 44, y + 3), BRN) for y in (23, 27, 31)]; p.line([(40, 35), (40, 42)], GOLD, 2)


def hazelnut_spread(p):
    shelf(p, 43, LGRN, GRN, ()); p.rrect((9, 12, 36, 44), 5, DBRN); p.rrect((8, 3, 37, 13), 2, WHT); [p.rect((x, 4, x, 12), LGREY) for x in range(11, 36, 4)]
    p.rect((9, 19, 36, 36), CREAM); p.poly([(12, 27), (24, 24), (30, 30), (18, 34)], GOLD); p.poly([(13, 26), (23, 23), (28, 28), (18, 31)], DBRN); p.circle(31, 24, 3, TAN); p.rect((29, 21, 33, 22), BRN); p.rect((12, 14, 13, 17), BRN)
    for x, y in ((3, 40), (43, 39), (42, 32)): p.circle(x, y, 4, TAN); p.chord((x - 4, y - 5, x + 4, y + 2), 180, 360, BRN)


def mayonnaise(p):
    shelf(p, 42, RED, WHT, ()); p.rrect((13, 14, 34, 45), 5, YEL); p.poly([(19, 15), (28, 15), (26, 8), (21, 8)], BLUE); p.rect((22, 2, 25, 8), BLUE); p.rect((17, 13, 30, 16), BLUE)
    p.rect((13, 24, 34, 37), WHT); p.ell((16, 26, 25, 35), CREAM); p.circle(20, 30, 2, ORG); p.poly([(26, 34), (28, 27), (32, 30)], LGRN); p.rect((15, 18, 15, 22), WHT)
    p.ell((36, 32, 47, 42), TAN); [p.rect((x, y, x + 1, y + 6), GOLD) for x, y in ((38, 24), (41, 22), (44, 25), (40, 28), (43, 29))]; p.rect((36, 33, 47, 37), RED); p.tube([(2, 38), (6, 34), (9, 38), (5, 40)], WHT, 3)


def biscuit_packet(p):
    shelf(p, 42, BRN, GOLD); p.rrect((3, 14, 35, 36), 3, RED); [p.poly([(3 + 32 * (k > 0), y), (0 + 38 * (k > 0), y + 2), (3 + 32 * (k > 0), y + 4)], GOLD) for k in (0, 1) for y in range(14, 34, 4)]
    p.rect((3, 18, 35, 19), YEL); p.rect((3, 31, 35, 32), YEL); p.circle(14, 25, 6, TAN); p.spots(((11, 23), (15, 22), (13, 26), (17, 26), (14, 29)), DBRN, 2, 1); p.rect((23, 23, 32, 24), WHT); p.rect((23, 27, 29, 28), WHT)
    for x, y in ((41, 36), (39, 31), (42, 26)): p.ell((x - 6, y - 3, x + 6, y + 3), TAN); p.ell((x - 5, y - 2, x + 5, y + 1), GOLD); p.spots(((x - 3, y - 1), (x + 1, y)), DBRN, 2, 1)
    p.circle(10, 7, 4, WHT); p.circle(38, 8, 4, WHT)


def dish_soap(p):
    tiles(p, (0, 0, 47, 37), 8, LBLUE, WHT); p.rect((0, 38, 47, 47), GREY); p.rect((0, 38, 47, 39), LGREY)
    p.poly([(16, 14), (29, 14), (33, 22), (33, 44), (12, 44), (12, 22)], LGRN); p.rect((19, 8, 26, 14), WHT); p.rect((21, 3, 24, 8), ORG); p.rect((12, 26, 33, 37), YEL); p.ell((15, 27, 23, 36), GRN); p.circle(19, 31, 2, WHT); p.rect((25, 29, 31, 30), GRN); p.rect((25, 33, 29, 34), GRN)
    for x, y, r in ((38, 30, 4), (43, 24, 3), (37, 20, 2), (42, 14, 2), (6, 33, 3), (4, 25, 2)): p.circle(x, y, r, WHT); p.circle(x, y, r - 1, SKY)
    p.rrect((36, 37, 47, 43), 1, YEL); p.rect((36, 41, 47, 43), GRN)


def washing_powder(p):
    shelf(p, 43, WHT, GREY, ()); p.rect((5, 9, 33, 44), BLUE); p.poly([(33, 9), (41, 5), (41, 41), (33, 44)], NAVY); p.poly([(5, 9), (13, 5), (41, 5), (33, 9)], SKY); p.rect((18, 2, 29, 6), WHT); p.rect((20, 4, 27, 6), LPURP)
    p.star(9, 13, YEL, 4); p.ell((8, 30, 30, 42), WHT); p.poly([(11, 34), (15, 31), (22, 31), (26, 34), (24, 37), (22, 35), (22, 41), (15, 41), (15, 35), (13, 37)], RED)
    for x, y, r in ((31, 14, 2), (44, 12, 2), (2, 30, 1), (44, 30, 2)): p.circle(x, y, r, WHT)


def kitchen_sponges(p):
    p.rect((0, 39, 47, 47), GREY); p.rect((0, 39, 47, 40), WHT)
    for i, (x, y, c, d) in enumerate(((4, 26, YEL, GRN), (24, 26, PINK, PURP), (13, 12, ORG, BLUE))):
        p.rrect((x, y, x + 20, y + 13), 2, c); p.rect((x, y, x + 20, y + 3), d); p.spots(((x + 3, y + 6), (x + 9, y + 8), (x + 15, y + 6), (x + 5, y + 10), (x + 12, y + 11), (x + 17, y + 10)), WHT, 2, 1)
    for x, y, r in ((6, 9, 4), (41, 8, 5), (4, 19, 2), (43, 19, 2), (36, 15, 2)): p.circle(x, y, r, WHT); p.circle(x, y, r - 2, LBLUE)
    p.rect((16, 2, 31, 8), RED); p.txt(20, 3, '3', WHT); p.txt(25, 3, 'X', WHT)


def toilet_rolls(p):
    shelf(p, 43, PURP, LPURP, ()); p.rrect((3, 3, 44, 43), 3, LBLUE)
    for x in (13, 34):
        for y in (13, 33): p.circle(x, y, 9, WHT); p.circle(x, y, 7, LGREY); p.circle(x, y, 6, WHT); p.circle(x, y, 3, TAN); p.circle(x, y, 1, BRN)
    p.rect((3, 21, 44, 26), PINK); p.txt(9, 21, 'SOFT', WHT); p.heart(30, 21, WHT); p.rect((19, 0, 28, 4), PINK)


def cat_food(p):
    shelf(p, 42, TEAL, WHT); tin(p, 7, 14, 40, 37, PURP); p.ell((11, 12, 36, 17), GREY); p.ell((20, 12, 28, 15), WHT)
    p.circle(23, 29, 8, ORG); p.poly([(16, 27), (16, 19), (21, 23)], ORG); p.poly([(30, 27), (30, 19), (25, 23)], ORG); p.rect((19, 27, 20, 29), INK); p.rect((26, 27, 27, 29), INK); p.rect((22, 31, 24, 31), PINK); p.line([(13, 30), (17, 31)], WHT, 1); p.line([(29, 31), (33, 30)], WHT, 1); p.line([(13, 33), (17, 33)], WHT, 1); p.line([(29, 33), (33, 33)], WHT, 1); p.rect((21, 34, 25, 34), WHT)
    p.rect((36, 22, 39, 34), YEL); p.ell((2, 4, 12, 9), SKY); p.poly([(12, 6), (16, 3), (16, 9)], SKY); p.ell((32, 4, 42, 9), SKY); p.poly([(32, 6), (28, 3), (28, 9)], SKY)


def bulb_box(p):
    shelf(p, 43, NAVY, GREY, ()); p.rect((9, 3, 38, 44), ORG); p.poly([(38, 3), (43, 6), (43, 41), (38, 44)], RED); p.rect((12, 7, 35, 32), INK)
    for a in range(0, 360, 45): p.line([at(23, 17, a, 10), at(23, 17, a, 12)], GOLD, 1)
    p.circle(23, 17, 7, YEL); p.rect((20, 22, 26, 25), YEL); p.rect((20, 25, 26, 30), LGREY); p.rect((20, 27, 26, 27), GREY); p.line([(21, 22), (21, 17), (23, 19), (25, 17), (25, 22)], ORG, 1)
    p.txt(12, 36, '9W', WHT); p.rect((24, 37, 35, 38), YEL); p.rect((24, 41, 31, 42), YEL)


def ice_cream_tub(p):
    p.rect((0, 40, 47, 47), LBLUE); p.rect((0, 40, 47, 41), WHT); p.poly([(6, 24), (41, 24), (38, 44), (9, 44)], PURP)
    for x, y, c in ((14, 17, PINK), (24, 14, CREAM), (33, 17, BRN)): p.circle(x, y, 8, c); p.ell((x - 5, y - 6, x - 1, y - 3), WHT)
    p.rect((4, 21, 43, 26), WHT); p.rect((6, 29, 41, 30), PINK); p.rect((16, 33, 31, 41), WHT); p.poly([(20, 36), (27, 36), (23, 41)], TAN); p.circle(23, 35, 2, PINK)
    p.line([(40, 2), (30, 11)], GREY, 2); p.circle(41, 2, 2, RED); p.sparks(((4, 6), (12, 4), (44, 12), (3, 15)), WHT)


def frozen_peas(p):
    p.rect((0, 41, 47, 47), SKY); p.poly([(7, 4), (40, 4), (42, 24), (39, 45), (8, 45), (5, 24)], GRN); [p.poly([(x, 4), (x + 2, 1), (x + 4, 4)], GRN) for x in range(7, 38, 4)]; p.rect((7, 6, 40, 7), LGRN)
    p.ell((10, 11, 37, 21), WHT); p.txt(15, 14, 'PEAS', DGRN)
    for i, (x, y) in enumerate(((13, 29), (20, 27), (27, 29), (34, 28), (16, 35), (23, 34), (30, 35), (12, 40), (20, 41), (27, 41), (35, 40))): p.circle(x, y, 3, LGRN); p.dot(x - 1, y - 1, WHT)
    for x, y in ((2, 10), (45, 12), (2, 32), (45, 34)): p.art(x - 2, y - 2, ('#.#.#', '.###.', '#####', '.###.', '#.#.#'), WHT)


def grape_vinegar(p):
    shelf(p, 43, LGREY, GREY, ()); p.rrect((8, 17, 27, 45), 3, DRED); p.rect((13, 8, 22, 18), DRED); p.rect((12, 2, 23, 8), GRN); p.rect((10, 19, 11, 42), RED); p.rect((8, 25, 27, 38), CREAM)
    for x, y in ((14, 28), (18, 28), (22, 28), (16, 31), (20, 31), (18, 34)): p.circle(x, y, 1, PURP)
    p.rect((18, 24, 19, 27), GRN); leaf(p, 19, 25, 6, -2, GRN)
    for x, y in ((33, 24), (38, 24), (43, 24), (35, 28), (40, 28), (45, 28), (33, 32), (38, 32), (43, 32), (36, 36), (41, 36), (38, 40)): p.circle(x, y, 2, PURP); p.dot(x - 1, y - 1, LPURP)
    p.line([(38, 21), (38, 14)], BRN, 2); leaf(p, 38, 16, -9, -6, GRN, DGRN); leaf(p, 38, 16, 9, -4, GRN, DGRN)


def shopping_basket(p):
    p.check((0, 36, 47, 47), 6, WHT, LGREY)
    p.rrect((8, 8, 15, 30), 1, WHT); p.rect((8, 12, 15, 17), BLUE); p.ell((26, 12, 38, 26), GRN); p.ell((29, 15, 35, 22), LGRN); p.tube([(20, 24), (23, 6)], GOLD, 6); [p.line([(20, y + 2), (23, y)], BRN, 1) for y in (10, 14, 18)]; p.circle(40, 21, 4, ORG)
    p.arc((8, 2, 39, 46), 180, 360, INK, 3)
    p.poly([(2, 23), (45, 23), (40, 44), (7, 44)], RED); p.rect((1, 21, 46, 25), DRED); [p.rect((x, 28, x + 2, 40), DRED) for x in range(9, 39, 5)]; p.rect((20, 30, 27, 33), WHT)


def till_receipt(p):
    p.rect((0, 37, 47, 47), INK); p.rrect((6, 33, 41, 47), 3, DGREY); p.rect((10, 35, 37, 37), INK); p.spots([(x, y) for x in range(12, 37, 6) for y in (40, 44)], GRN, 3, 2)
    p.rect((12, 2, 35, 36), WHT); [p.poly([(x, 2), (x + 2, 0), (x + 4, 2)], WHT) for x in range(12, 34, 4)]; p.rect((16, 5, 31, 6), BLUE)
    for i, (w, v) in enumerate(((7, '3'), (5, '7'), (8, '2'))): y = 9 + i * 6; p.rect((14, y + 1, 14 + w, y + 2), INK); p.txt(30, y - 1, v, INK)
    p.rect((14, 26, 33, 26), GREY); p.txt(14, 28, 'SUM', RED); p.txt(28, 28, '12', RED)
    p.circle(5, 30, 4, GOLD); p.circle(5, 30, 2, YEL); p.circle(43, 29, 4, GOLD); p.circle(43, 29, 2, YEL); p.circle(42, 20, 3, LGREY)


BACK = {'milk-carton': LPURP, 'egg-box': SKY, 'tuna-tin': SKY, 'tomato-paste-tin': SKY, 'olive-jar': SKY, 'pickle-jar': SKY, 'spaghetti-packet': SKY, 'rice-bag': YEL,
        'cereal-box': SKY, 'yogurt-tub': PINK, 'feta-block': TEAL, 'honey-jar': SKY, 'hazelnut-spread': SKY, 'mayonnaise': SKY, 'biscuit-packet': TEAL, 'dish-soap': LBLUE,
        'washing-powder': LPURP, 'kitchen-sponges': TEAL, 'toilet-rolls': TEAL, 'cat-food': YEL, 'bulb-box': SKY, 'ice-cream-tub': TEAL, 'frozen-peas': BLUE, 'grape-vinegar': SKY,
        'shopping-basket': SKY, 'till-receipt': LGRN}

if __name__ == '__main__': run(NAMES, BACK, globals(), 'grocery')

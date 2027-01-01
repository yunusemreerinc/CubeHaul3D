"""Draws the twenty-six pictures that bring the Seasonal Chores theme to fifty levels (LevelSources/seasonal-chores), one pixel per cube.

More of the work that comes round once a year: wheat and the mill, honey, apricots on the roof, sowing, ploughing, pruning,
strawberries, cherries, corn, pumpkins, butter and cheese, soap, the snow off the roof, winter tyres, quilts aired in the sun.
All of them are this project's own drawings (no icon set, no outside artwork, no brand); people are nobody in particular. The
theme places them by measured difficulty.

    python3 Tools/level-art/draw_seasonal_chores_to_50.py LevelSources/seasonal-chores

Needs Pillow.
"""
from fifty import *

P = 'szn-'
NAMES = {P + k: v for k, v in {
    'wheat-reaping': 'Reaping the Wheat', 'flour-milling': 'Milling the Flour', 'honey-harvest': 'Taking the Honey', 'apricot-drying': 'Apricots on the Roof', 'sowing-seeds': 'Sowing the Seeds', 'ploughing': 'Ploughing the Field', 'pruning': 'Pruning the Trees',
    'strawberry-picking': 'Strawberry Picking', 'cherry-picking': 'Cherry Picking', 'corn-harvest': 'Corn Harvest', 'pumpkin-storing': 'Pumpkins for Winter', 'butter-churning': 'Churning Butter', 'cheese-making': 'Making Cheese', 'soap-boiling': 'Boiling Soap',
    'roof-snow': 'Snow off the Roof', 'winter-tyres': 'Winter Tyres', 'airing-quilts': 'Airing the Quilts', 'whitewashing': 'Whitewashing the Wall', 'fly-screen': 'Fixing the Fly Screen', 'potato-digging': 'Digging Potatoes', 'cotton-picking': 'Cotton Picking',
    'onion-braiding': 'Braiding Onions', 'chimney-sweep': 'Sweeping the Chimney', 'seedling-trays': 'Seedlings on the Sill', 'sunflower-heads': 'Sunflower Harvest', 'boat-painting': 'Painting the Boat'}.items()}


def wheat_reaping(p):
    p.rect((0, 0, 47, 17), SKY); sun(p, 9, 8, 4, ORG); p.rect((0, 18, 47, 47), GOLD)
    for x in range(1, 48, 5): p.line([(x, 47), (x + 1, 24)], YEL, 2); p.ell((x - 1, 15 + x % 3, x + 3, 25 + x % 3), YEL); p.line([(x + 1, 18 + x % 3), (x + 1, 23)], ORG, 1)
    p.poly([(0, 38), (47, 32), (47, 47), (0, 47)], TAN); [p.line([(x, 40), (x + 1, 43)], GOLD, 1) for x in range(3, 47, 6)]; p.arc((14, 12, 40, 40), 250, 60, GREY, 4); p.arc((16, 14, 38, 38), 250, 60, LGREY, 1); p.line([(33, 37), (25, 45)], BRN, 4); p.poly([(3, 36), (15, 36), (13, 45), (5, 45)], YEL); p.rect((4, 40, 14, 41), RED)


def flour_milling(p):
    p.rect((0, 0, 47, 27), LBLUE); p.ell((-12, 22, 30, 60), LGRN); p.rect((0, 32, 47, 47), LGRN); p.poly([(10, 36), (28, 36), (25, 13), (13, 13)], CREAM); p.poly([(11, 14), (27, 14), (19, 5)], RED); p.rect((16, 27, 22, 36), BRN); p.rect((17, 19, 21, 23), SKY)
    for a in (40, 130, 220, 310): x, y = at(19, 13, a, 17); p.line([(19, 13), (x, y)], BRN, 2); q = at(19, 13, a + 20, 15); r = at(19, 13, a + 30, 6); p.poly([(x, y), q, r, at(19, 13, a, 5)], WHT)
    p.circle(19, 13, 2, INK); p.rrect((31, 30, 45, 46), 3, WHT); p.rect((33, 28, 43, 31), WHT); p.line([(33, 31), (43, 31)], RED, 1); p.line([(38, 35), (38, 43)], GOLD, 1); [p.line([(38, y), (38 + s * 3, y - 2)], GOLD, 1) for y in (37, 40, 43) for s in (-1, 1)]; p.ell((1, 41, 14, 47), GOLD)


def honey_harvest(p):
    p.rect((0, 0, 47, 47), LGRN); p.rect((0, 0, 47, 11), SKY); p.rrect((15, 4, 44, 42), 1, BRN); p.rect((11, 4, 47, 9), BRN); p.rect((18, 11, 41, 39), YEL)
    for j in range(7):
        for i in range(6): x = 20 + i * 4 - (j % 2) * 2; p.rect((x, 12 + j * 4, x + 2, 14 + j * 4), (GOLD, ORG, GOLD, CREAM)[(i * 2 + j) % 4])
    p.rrect((1, 29, 12, 46), 2, ORG); p.rect((1, 27, 12, 30), WHT); p.rect((3, 34, 10, 40), CREAM); [drop(p, x, y, 1, ORG) for x, y in ((20, 45), (29, 44))]; p.ell((2, 12, 11, 19), YEL); p.rect((5, 12, 6, 19), INK); p.rect((8, 12, 9, 19), INK); p.ell((4, 7, 9, 13), WHT); p.ell((33, 20, 42, 27), YEL); p.rect((36, 20, 37, 27), INK); p.rect((39, 20, 40, 27), INK); p.ell((35, 15, 40, 21), WHT)


def apricot_drying(p):
    p.rect((0, 0, 47, 16), SKY); sun(p, 39, 7, 4, YEL, GOLD); p.poly([(0, 17), (10, 8), (22, 17)], LPURP); p.rect((0, 17, 47, 47), TAN); p.rect((0, 17, 47, 18), WHT); p.poly([(5, 21), (42, 21), (47, 45), (0, 45)], WHT)
    for j in range(4):
        for i in range(6): x = 7.5 - j * 1.4 + i * (32 + j * 2.8) / 5; y = 24 + j * 6; p.circle(round(x), y, 2, ORG); p.dot(round(x), y, RED)
    p.chord((1, 5, 15, 18), 0, 180, BRN); p.circle(5, 10, 2, ORG); p.circle(10, 10, 2, ORG); p.circle(8, 8, 2, ORG)


def sowing_seeds(p):
    p.rect((0, 0, 47, 14), LBLUE); p.rect((0, 14, 47, 47), BRN); [p.poly([(x, 14), (x + 4, 14), (x + (x - 21) // 2 + 6, 47), (x + (x - 21) // 2 - 2, 47)], DBRN) for x in (4, 20, 36)]; arm(p, 27, 12, 'r', SKIN, GRN, 7, YEL, 9); [p.line([(22 + k * 3, 13), (20 + k * 3, 19)], SKIN, 2) for k in range(3)]; [p.rect((x, y, x + 1, y + 1), YEL) for x, y in ((21, 22), (25, 24), (19, 27), (23, 30), (27, 28), (21, 34), (26, 35), (23, 40))]
    for x, y in ((6, 27), (7, 40), (41, 27), (41, 41)): p.line([(x, y), (x, y - 5)], LGRN, 1); leaf(p, x, y - 4, 4, -3, LGRN); leaf(p, x, y - 4, -4, -3, LGRN)
    p.rect((2, 2, 13, 17), WHT); p.circle(7, 8, 3, RED); p.rect((4, 13, 11, 14), GRN)


def ploughing(p):
    p.rect((0, 0, 47, 21), SKY); cloud(p, 37, 9, WHT); p.rect((0, 20, 47, 47), BRN); [p.line([(0, y), (47, y + 2)], DBRN, 2) for y in (38, 42, 46)]; p.rect((0, 20, 47, 25), LGRN); p.rect((19, 14, 41, 29), RED); p.rect((8, 6, 23, 27), RED); p.rect((11, 9, 20, 17), LBLUE); p.rect((7, 4, 24, 6), DRED); p.rect((35, 6, 37, 14), INK); p.rect((38, 18, 41, 24), LGREY)
    p.circle(14, 29, 9, INK); p.circle(14, 29, 5, YEL); p.circle(14, 29, 2, INK); p.circle(36, 32, 6, INK); p.circle(36, 32, 3, YEL); p.poly([(0, 30), (6, 33), (0, 38)], GREY); p.circle(36, 4, 2, GREY); p.circle(39, 2, 2, GREY); p.dots(((3, 41), (20, 43), (30, 40), (44, 44)), ORG)


def pruning(p):
    p.rect((0, 0, 47, 47), LBLUE); p.tube([(-2, 14), (20, 17), (34, 8), (49, 5)], BRN, 5); p.tube([(20, 17), (28, 27)], BRN, 3); p.tube([(8, 14), (13, 3)], BRN, 3); [leaf(p, x, y, dx, dy, GRN, DGRN) for x, y, dx, dy in ((12, 5, 8, -3), (11, 7, -8, -4), (36, 8, 5, -7), (42, 6, 4, 7), (6, 16, -2, 9))]
    p.poly([(20, 40), (31, 25), (35, 27), (26, 42)], GREY); p.poly([(25, 42), (26, 25), (22, 24), (20, 38)], LGREY); p.tube([(22, 41), (12, 47)], RED, 4); p.tube([(24, 42), (26, 49)], RED, 4); p.circle(23, 39, 2, INK); p.tube([(37, 32), (43, 41)], BRN, 3); leaf(p, 40, 36, 7, -3, GRN); leaf(p, 41, 39, -7, 4, GRN); p.circle(30, 11, 2, PINK); p.circle(17, 14, 2, PINK)


def strawberry(p, x, y, r=4): p.poly([(x - r, y), (x + r, y), (x + r // 2, y + r + 1), (x, y + r * 2 - 1), (x - r // 2, y + r + 1)], RED); p.ell((x - r, y - r // 2, x + r, y + r), RED); p.rect((x - r + 1, y - r // 2 - 1, x + r - 1, y - r // 2), DGRN); p.dots(((x - 2, y + 2), (x + 2, y + 2), (x, y + 4)), YEL)


def strawberry_picking(p):
    p.rect((0, 0, 47, 47), BRN); p.rect((0, 0, 47, 9), LGRN); [p.ell((x, 3, x + 14, 17), GRN) for x in (-3, 9, 21, 33)]; [p.circle(x, y, 1, WHT) for x, y in ((6, 8), (28, 7), (41, 10))]; [strawberry(p, x, y, 3) for x, y in ((9, 18), (20, 16), (31, 19), (43, 18))]
    p.poly([(3, 32), (36, 32), (32, 46), (7, 46)], TAN); [p.rect((4, y, 35, y), GOLD) for y in (36, 41)]; p.arc((5, 20, 34, 44), 180, 360, TAN, 2); [strawberry(p, x, y, 4) for x, y in ((9, 27), (19, 26), (29, 27), (14, 29), (24, 29))]; p.rect((2, 32, 37, 34), GOLD); arm(p, 41, 31, 'r', SKIN, PURP, 5, None, 3)


def cherry_picking(p):
    p.rect((0, 0, 47, 47), SKY); [p.circle(x, y, r, GRN) for x, y, r in ((4, 4, 10), (17, 0, 10), (31, 3, 9), (43, 2, 9))]; p.tube([(-1, 6), (24, 5), (48, 9)], BRN, 3)
    for x, y in ((8, 20), (23, 17), (37, 21)): p.line([(x + 2, y - 11), (x - 2, y)], DGRN, 1); p.line([(x + 2, y - 11), (x + 5, y + 1)], DGRN, 1); p.circle(x - 2, y + 2, 3, RED); p.circle(x + 5, y + 3, 3, RED); p.dots(((x - 3, y + 1), (x + 4, y + 2)), WHT)
    p.rect((0, 42, 47, 47), LGRN); p.poly([(8, 32), (39, 32), (36, 46), (11, 46)], BLUE); p.rect((7, 31, 40, 33), NAVY); [p.circle(x, y, 3, DRED if i % 2 else RED) for i, (x, y) in enumerate(((12, 30), (18, 29), (24, 30), (30, 29), (36, 30)))]; p.rect((20, 37, 27, 41), WHT)


def corn(p, x, y, h=18): p.ell((x - 4, y, x + 4, y + h), YEL); [p.rect((x - 2 + (k % 2), y + 3 + k * 2, x - 2 + (k % 2), y + 3 + k * 2), ORG) for k in range(h // 2 - 3)]; [p.rect((x + 1 + (k % 2), y + 3 + k * 2, x + 1 + (k % 2), y + 3 + k * 2), ORG) for k in range(h // 2 - 3)]; p.poly([(x, y + h + 3), (x - 7, y + h // 3), (x - 3, y + h - 5)], GRN); p.poly([(x, y + h + 3), (x + 7, y + h // 3), (x + 3, y + h - 5)], GRN); p.rect((x - 1, y + h, x + 1, y + h + 3), DGRN)


def corn_harvest(p):
    p.rect((0, 0, 47, 47), LBLUE); p.rect((0, 31, 47, 47), GOLD)
    for x in (4, 43): p.rect((x - 1, 3, x + 1, 42), DGRN); [leaf(p, x, y, dx, -6, GRN) for y, dx in ((34, 7), (28, -7), (20, 7), (14, -7))]; p.poly([(x - 2, 6), (x + 2, 6), (x, 0)], GOLD)
    corn(p, 15, 5, 22); corn(p, 31, 5, 22); p.poly([(7, 33), (40, 33), (37, 46), (10, 46)], BRN); p.rect((6, 32, 41, 34), DBRN); [p.ell((x, 27, x + 7, 34), YEL) for x in (9, 16, 23, 30)]; p.rect((6, 33, 41, 35), DBRN); [p.rect((8, y, 39, y), TAN) for y in (38, 42)]


def pumpkin(p, x, y, w, h, c, d): p.ell((x - w, y - h, x + w, y + h), c); p.arc((x - w // 2, y - h, x + w // 2, y + h), 0, 360, d, 1); p.rect((x, y - h + 1, x, y + h - 1), d); p.rect((x - 1, y - h - 3, x + 1, y - h), GRN)


def pumpkin_storing(p):
    p.rect((0, 0, 47, 47), DBRN); p.rect((0, 21, 47, 24), TAN); p.rect((0, 43, 47, 47), TAN); pumpkin(p, 9, 14, 8, 6, ORG, RUST); pumpkin(p, 26, 15, 7, 5, YEL, GOLD); pumpkin(p, 40, 14, 6, 6, TEAL, DGRN); pumpkin(p, 14, 34, 13, 8, ORG, RUST); pumpkin(p, 37, 35, 9, 7, RED, DRED); p.rect((24, 0, 24, 4), INK); p.circle(24, 5, 2, CREAM)


def butter_churning(p):
    p.rect((0, 0, 47, 36), LGRN); p.rect((0, 36, 47, 47), TAN); p.poly([(8, 16), (25, 16), (29, 43), (4, 43)], BRN); [p.line([(x, 17), (x + (x - 16) // 3, 42)], DBRN, 1) for x in (12, 17, 22)]; [p.rect((6 - k, y, 27 + k, y + 1), GREY) for k, y in ((0, 21), (2, 37))]; p.ell((7, 12, 26, 19), DBRN); p.ell((9, 13, 24, 17), CREAM); p.rect((15, -1, 17, 15), YEL); p.rect((11, 4, 21, 6), YEL); p.ell((12, 2, 15, 9), SKIN); p.ell((17, 2, 20, 9), SKIN); p.line([(13, 5), (3, -2)], RED, 4); p.line([(19, 5), (30, -2)], RED, 4)
    p.ell((31, 35, 47, 45), WHT); p.rrect((33, 29, 45, 39), 1, YEL); p.rect((33, 29, 45, 31), CREAM); p.rect((36, 31, 36, 38), GOLD); p.poly([(32, 14), (45, 14), (43, 26), (34, 26)], WHT); p.rect((34, 11, 43, 14), SKY); p.rect((32, 18, 45, 19), BLUE)


def cheese_making(p):
    p.rect((0, 0, 47, 47), TEAL); p.rect((0, 20, 47, 23), BRN); p.rect((0, 43, 47, 47), BRN); [(p.rrect((x, y, x + 12, y + 7), 1, c), p.rect((x, y, x + 12, y + 1), WHT)) for x, y, c in ((2, 13, YEL), (17, 13, ORG), (32, 13, YEL), (9, 5, GOLD), (25, 5, YEL))]
    p.poly([(2, 30), (26, 30), (23, 43), (5, 43)], GREY); p.ell((2, 26, 26, 34), WHT); p.line([(13, 31), (20, 22)], TAN, 2); [p.rect((x, y, x + 1, y + 1), LGREY) for x, y in ((6, 29), (11, 31), (18, 31), (21, 29))]; p.poly([(29, 43), (47, 43), (47, 32)], YEL); p.rect((29, 41, 47, 43), GOLD); [p.circle(x, y, 1, ORG) for x, y in ((43, 36), (38, 40), (45, 40))]; p.poly([(32, 27), (40, 27), (36, 36)], WHT); drop(p, 36, 38, 0, WHT)


def soap_boiling(p):
    p.rect((0, 0, 47, 47), LPURP); p.rect((0, 39, 47, 47), TAN); [p.poly([(x, 43), (x + 2, 34), (x + 5, 43)], c) for x, c in ((5, ORG), (9, YEL), (13, ORG), (17, YEL), (21, ORG))]; p.rrect((3, 18, 28, 36), 4, INK); p.rect((1, 17, 30, 20), GREY); p.ell((4, 12, 27, 21), LGRN); [p.circle(x, y, r, WHT) for x, y, r in ((8, 11, 2), (15, 9, 3), (22, 12, 2), (19, 5, 1), (11, 5, 1), (26, 7, 1))]; p.line([(20, 15), (30, 3)], BRN, 2)
    for i, c in enumerate((GRN, CREAM, PINK)): p.rect((34, 9 + i * 10, 45, 16 + i * 10), c); p.rect((36, 12 + i * 10, 43, 13 + i * 10), WHT if i != 1 else GOLD)
    p.rect((33, 38, 46, 40), BRN); leaf(p, 36, 46, 8, -4, GRN)


def roof_snow(p):
    p.rect((0, 0, 47, 47), SKY); p.poly([(24, 12), (47, 31), (47, 47), (6, 47), (6, 28)], CREAM); p.poly([(24, 8), (49, 29), (47, 34), (24, 15), (2, 33), (-1, 29)], RED); p.poly([(24, 3), (49, 24), (49, 30), (24, 10), (10, 21), (6, 18)], WHT); p.rect((34, 4, 39, 14), BRN); p.rect((33, 2, 40, 5), WHT); p.rect((18, 27, 30, 38), BLUE); p.rect((23, 27, 24, 38), WHT); p.rect((18, 32, 30, 33), WHT)
    p.ell((-6, 38, 16, 54), WHT); p.rect((0, 43, 47, 47), WHT); p.circle(5, 31, 3, WHT); p.circle(2, 37, 2, WHT); p.line([(12, 21), (1, 9)], BRN, 2); p.poly([(10, 18), (16, 21), (12, 26), (7, 22)], GREY); [p.dot(x, y, WHT) for x, y in ((4, 3), (12, 6), (20, 2), (44, 9), (42, 18), (9, 14), (30, 4))]; p.rect((36, 38, 42, 47), GRN)


def winter_tyres(p):
    p.rect((0, 0, 47, 47), LBLUE); p.rect((0, 38, 47, 47), WHT)
    for x, y in ((16, 33), (16, 21)): p.rrect((3, y - 1, 29, y + 10), 3, INK); [p.rect((k, y, k + 1, y + 3), GREY) for k in range(5, 28, 4)]; [p.rect((k + 2, y + 6, k + 3, y + 9), GREY) for k in range(5, 26, 4)]
    p.circle(34, 27, 13, INK); [p.line([at(34, 27, a, 11), at(34, 27, a, 13)], GREY, 2) for a in range(0, 360, 30)]; p.circle(34, 27, 8, LGREY); p.circle(34, 27, 6, RED); [p.line([(34, 27), at(34, 27, a, 7)], LGREY, 2) for a in range(18, 378, 72)]; p.circle(34, 27, 2, YEL)
    [p.line([at(13, 9, a, 7), at(13, 9, a + 180, 7)], BLUE, 2) for a in (0, 60, 120)]; p.line([(33, 9), (46, 3)], ORG, 3); p.circle(33, 9, 3, ORG); p.circle(33, 9, 1, LBLUE); [p.circle(x, y, 1, WHT) for x, y in ((24, 4), (4, 17), (43, 11))]


def airing_quilts(p):
    p.rect((0, 0, 47, 47), SKY); p.rect((0, 24, 47, 47), CORAL); [p.rect((0, y, 47, y), RED) for y in (30, 36, 42)]; cloud(p, 10, 8, WHT); sun(p, 40, 7, 4, YEL); p.rect((0, 18, 47, 20), BRN); [p.rect((x, 20, x + 1, 30), BRN) for x in range(1, 48, 5)]; p.rect((0, 30, 47, 32), BRN)
    for x, c, d in ((3, WHT, BLUE), (26, PURP, YEL)): p.rect((x, 15, x + 18, 43), c); [p.poly([(x + 3 + i * 7, y), (x + 5 + i * 7, y - 3), (x + 7 + i * 7, y), (x + 5 + i * 7, y + 3)], d) for i in range(2) for y in (22, 30, 38)]; p.rect((x, 41, x + 18, 43), d); p.rect((x, 15, x + 18, 16), d)


def whitewashing(p):
    p.rect((0, 0, 47, 40), TAN); [p.rect((x, y, x + 6, y + 3), RUST) for j, y in enumerate(range(2, 40, 6)) for x in range(-3 + (j % 2) * 5, 48, 10)]; p.rect((0, 0, 28, 40), WHT); p.poly([(28, 0), (34, 0), (30, 12), (33, 24), (28, 33)], WHT); p.rect((0, 41, 47, 47), LGRN); p.rect((5, 8, 18, 24), BLUE); p.rect((7, 10, 16, 22), LBLUE); p.rect((11, 8, 12, 24), BLUE); [p.ell((x, 25, x + 5, 30), RED) for x in (4, 9, 14)]; p.rect((4, 29, 19, 32), BRN)
    p.line([(47, 10), (36, 17)], BRN, 3); p.poly([(27, 14), (36, 12), (38, 22), (29, 24)], GREY); p.poly([(24, 14), (29, 13), (31, 24), (26, 25)], YEL); p.poly([(32, 34), (45, 34), (43, 45), (34, 45)], GREY); p.ell((32, 31, 45, 37), WHT)


def fly_screen(p):
    p.rect((0, 0, 47, 47), YEL); p.rect((4, 2, 43, 45), WHT); p.rect((7, 5, 40, 42), LGRN); p.ell((6, 24, 28, 44), GRN); p.rect((7, 5, 40, 20), SKY); p.rect((7, 42, 40, 45), WHT); [p.rect((x, 5, x, 42), LGREY) for x in range(9, 27, 3)]; [p.rect((7, y, 26, y), LGREY) for y in range(7, 42, 3)]; p.rect((26, 3, 29, 44), BRN)
    for x, y in ((35, 13), (33, 27), (38, 34)): p.circle(x, y, 1, INK); p.ell((x - 3, y - 3, x - 1, y), WHT); p.ell((x + 1, y - 3, x + 3, y), WHT)
    arm(p, 32, 20, 'r', SKIN, TEAL, 5, None, 8); p.rrect((26, 17, 33, 22), 1, ORG); p.rect((0, 45, 47, 47), ORG)


def potato_digging(p):
    p.rect((0, 0, 47, 14), SKY); p.rect((0, 15, 47, 47), BRN); [leaf(p, 11, 15, dx, dy, GRN, DGRN) for dx, dy in ((-8, -6), (8, -6), (-3, -11), (4, -11))]; [p.line([(11, 15), (x, 27)], TAN, 1) for x in (6, 12, 17)]; [p.ell((x, y, x + 9, y + 7), GOLD) for x, y in ((1, 25), (9, 29), (15, 23), (3, 37), (15, 38), (26, 36))]; [p.dots(((x + 3, y + 2), (x + 6, y + 4)), BRN) for x, y in ((1, 25), (9, 29), (15, 23), (3, 37), (15, 38), (26, 36))]
    p.rect((34, -1, 36, 22), YEL); p.rect((31, 0, 39, 2), RED); p.rect((29, 21, 41, 23), GREY); [p.rect((x, 22, x + 1, 36), GREY) for x in (29, 33, 36, 40)]; p.ell((38, 38, 47, 45), GOLD); p.tube([(40, 31), (44, 29), (47, 32)], PINK, 2); p.dots(((24, 18), (26, 33), (46, 21), (22, 46)), DBRN)


def cotton_picking(p):
    p.rect((0, 0, 47, 13), LBLUE); p.rect((0, 14, 47, 47), BRN)
    for x, y in ((8, 20), (24, 15), (40, 20), (15, 37), (34, 38)):
        p.line([(x, y + 9), (x, y)], DGRN, 2); leaf(p, x, y + 7, 7, -2, GRN); leaf(p, x, y + 7, -7, -2, GRN); [p.circle(x + a, y + b, 3, WHT) for a, b in ((-3, 0), (3, 0), (0, -4), (0, 1))]; p.rect((x - 1, y - 1, x + 1, y), LGREY)
    p.rect((0, 46, 47, 47), DBRN); sun(p, 7, 5, 3, YEL); p.poly([(20, 31), (28, 31), (30, 47), (18, 47)], RED); p.rect((20, 30, 28, 32), YEL); p.circle(24, 29, 3, WHT); p.circle(21, 30, 2, WHT); p.circle(27, 30, 2, WHT)


def onion_braiding(p):
    p.rect((0, 0, 47, 47), TEAL); p.rect((0, 2, 47, 5), BRN)
    for x, c, d in ((10, GOLD, BRN), (25, RUST, DRED), (40, CREAM, LGREY)):
        p.rect((x, 5, x, 10), LGRN); p.line([(x - 3, 6), (x + 2, 13)], LGRN, 1); p.line([(x + 3, 6), (x - 2, 13)], LGRN, 1)
        for k in range(4): y = 14 + k * 8; [(p.ell((x + s * 3 - 3, y + (s > 0) * 2, x + s * 3 + 3, y + 7 + (s > 0) * 2), c), p.rect((x + s * 3, y + 2 + (s > 0) * 2, x + s * 3, y + 5 + (s > 0) * 2), d)) for s in (-1, 1)]
    p.rect((0, 47, 47, 47), DGRN)


def chimney_sweep(p):
    p.rect((0, 0, 47, 47), ORG); sun(p, 9, 12, 5, YEL); bricks(p, (18, 18, 38, 41), RED, DRED); p.rect((15, 14, 41, 19), DRED); p.rect((21, 14, 35, 16), INK); p.poly([(0, 47), (0, 42), (47, 36), (47, 47)], PURP); p.line([(28, 15), (28, 6)], INK, 2); [p.line([(28, 6), at(28, 6, a, 9)], INK, 2) for a in range(0, 360, 30)]; p.circle(28, 6, 3, GREY); [p.circle(x, y, r, GREY) for x, y, r in ((14, 29, 3), (9, 35, 2), (41, 25, 3), (44, 31, 2))]; p.line([(6, 39), (4, 25)], BRN, 1); p.line([(12, 39), (10, 25)], BRN, 1); [p.line([(4 + k, 27 + k * 4), (10 + k // 2, 27 + k * 4)], BRN, 1) for k in range(3)]


def seedling_trays(p):
    p.rect((0, 0, 47, 47), CREAM); window(p, (3, 1, 44, 26), WHT, SKY); sun(p, 12, 8, 3, YEL); p.rect((0, 27, 47, 30), BRN); p.rect((0, 31, 47, 47), TEAL)
    for i, x in enumerate((2, 10, 18, 26, 34)): p.poly([(x, 19), (x + 7, 19), (x + 6, 27), (x + 1, 27)], (RED, ORG)[i % 2]); p.rect((x, 18, x + 7, 20), DBRN); p.line([(x + 3, 18), (x + 3, 12 - i % 2)], GRN, 1); leaf(p, x + 3, 13, 4, -3, GRN); leaf(p, x + 3, 13, -4, -3, GRN)
    p.rrect((5, 35, 20, 45), 1, DBRN); [p.line([(x, 35), (x, 32)], LGRN, 1) for x in (7, 11, 15, 19)]; p.poly([(29, 34), (40, 34), (41, 45), (28, 45)], YEL); p.line([(40, 42), (46, 35)], YEL, 2); p.arc((23, 35, 32, 44), 90, 270, GOLD, 2)


def sunflower_heads(p):
    p.rect((0, 0, 47, 47), SKY); p.rect((0, 40, 47, 47), LGRN); p.rect((21, 26, 24, 47), GRN); leaf(p, 22, 41, 15, -6, GRN, DGRN); leaf(p, 22, 42, -14, -6, GRN, DGRN); [p.poly([at(23, 18, a - 9, 9), at(23, 18, a, 18), at(23, 18, a + 9, 9)], YEL if i % 2 else GOLD) for i, a in enumerate(range(0, 360, 20))]; p.circle(23, 18, 10, BRN)
    [p.rect((x, y, x, y), ORG) for x in range(15, 32, 3) for y in range(10, 27, 3) if math.hypot(x - 23, y - 18) < 9]; p.circle(23, 18, 4, DBRN); p.poly([(34, 34), (46, 34), (44, 46), (36, 46)], RED); p.ell((34, 31, 46, 37), INK); p.dots(((37, 33), (41, 34), (44, 33)), WHT)


def boat_painting(p):
    p.rect((0, 0, 47, 19), SKY); p.rect((0, 16, 47, 22), BLUE); p.rect((0, 23, 47, 47), CREAM); p.line([(13, 46), (17, 36)], BRN, 3); p.line([(33, 46), (29, 36)], BRN, 3); p.poly([(1, 20), (46, 20), (38, 39), (9, 39)], WHT); p.poly([(1, 20), (46, 20), (44, 24), (3, 24)], RED); p.poly([(5, 30), (22, 30), (24, 39), (9, 39)], TEAL); p.poly([(22, 30), (28, 30), (26, 34), (27, 39), (22, 39)], TEAL); p.rect((22, 5, 24, 20), BRN); p.poly([(25, 6), (36, 16), (25, 16)], YEL)
    p.line([(44, 44), (33, 36)], BRN, 2); p.poly([(28, 31), (34, 34), (31, 39), (26, 36)], ORG); p.poly([(1, 37), (9, 37), (8, 46), (2, 46)], GREY); p.ell((1, 35, 9, 39), TEAL); p.line([(5, 9), (8, 12)], WHT, 1); p.line([(8, 12), (11, 9)], WHT, 1)


BACK = {k[len(P):]: CREAM for k in NAMES}

if __name__ == '__main__': run(NAMES, BACK, globals(), 'seasonal-chores', P)

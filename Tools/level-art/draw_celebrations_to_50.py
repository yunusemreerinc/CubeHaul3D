"""Draws the twenty-six pictures that bring the Celebrations theme to fifty levels (LevelSources/celebrations), one pixel per cube.

More of the days people keep: the wedding cake, the rings, the thrown bouquet, the first dance; the Ramadan drummer, a bowl
of Eid sweets, lanterns on the water; caps in the air, the baby shower, the golden anniversary, the ribbon across a new door;
oil lamps, painted eggs, the lion dance, the maypole, colour powder, the pinata. All of them are this project's own drawings
(no nation's or faith's official mark, no outside artwork, no brand); people are nobody in particular. The theme places them
by measured difficulty.

    python3 Tools/level-art/draw_celebrations_to_50.py LevelSources/celebrations

Needs Pillow.
"""
from fifty import *

P = 'cel-'
NAMES = {P + k: v for k, v in {
    'wedding-cake': 'Three-Tier Wedding Cake', 'wedding-rings': 'Rings on a Cushion', 'bouquet-toss': 'Throwing the Bouquet', 'first-dance': 'First Dance', 'just-married': 'Tins on a String', 'ramadan-drummer': 'Ramadan Drummer', 'eid-sweets': 'Bowl of Eid Sweets',
    'pocket-money': 'Holiday Pocket Money', 'lantern-walk': 'Lantern Walk', 'water-lanterns': 'Lanterns on the Water', 'caps-in-air': 'Caps in the Air', 'diploma': 'Diploma and Ribbon', 'baby-shower': 'Baby Shower', 'golden-anniversary': 'Golden Anniversary', 'ribbon-opening': 'Opening a New Door',
    'oil-lamps': 'Row of Oil Lamps', 'painted-eggs': 'Painted Eggs', 'lion-dance': 'Lion Dance', 'maypole': 'Round the Maypole', 'colour-powder': 'Day of Colours', 'pinata': 'Star Pinata', 'paper-dragon': 'Paper Dragon Parade', 'childrens-day': 'Children\'s Day Ring', 'confetti-popper': 'Confetti Popper',
    'harvest-table': 'Harvest Supper', 'retirement-clock': 'Retirement Party'}.items()}


def wedding_cake(p):
    p.rect((0, 0, 47, 47), LPURP); p.rect((0, 41, 47, 47), PURP); p.rect((6, 38, 41, 41), GREY); [p.rect((a, y, b, y + 9), WHT) for a, b, y in ((8, 39, 29), (13, 34, 20), (18, 29, 11))]
    for a, b, y in ((8, 39, 29), (13, 34, 20), (18, 29, 11)): [p.chord((x, y - 2, x + 4, y + 4), 0, 180, PINK) for x in range(a, b, 4)]; p.rect((a, y + 8, b, y + 9), YEL)
    p.circle(21, 5, 2, SKIN); p.rect((19, 7, 22, 11), INK); p.circle(26, 5, 2, SKIN); p.poly([(25, 7), (28, 7), (30, 11), (24, 11)], WHT); [p.circle(x, y, 2, RED) for x, y in ((11, 27), (36, 27), (31, 18))]; leaf(p, 13, 28, 5, 2, GRN); leaf(p, 33, 19, 4, 2, GRN); p.sparks(((5, 8), (42, 12), (7, 20)), WHT)


def wedding_rings(p):
    p.rect((0, 0, 47, 47), TEAL); p.poly([(4, 20), (24, 12), (43, 20), (45, 38), (24, 44), (2, 38)], WHT); p.line([(4, 20), (24, 27)], LGREY, 1); p.line([(43, 20), (24, 27)], LGREY, 1); p.line([(24, 27), (24, 44)], LGREY, 1); [p.circle(x, y, 2, YEL) for x, y in ((3, 20), (44, 20), (2, 39), (45, 39))]; ring(p, 17, 23, 8, GOLD, 3); ring(p, 30, 23, 8, GOLD, 3); p.arc((10, 16, 24, 30), 180, 260, YEL, 1); p.poly([(27, 12), (33, 12), (30, 17)], SKY); p.rect((27, 10, 33, 12), LBLUE)
    p.tube([(17, 31), (23, 34), (30, 31)], RED, 2); p.line([(23, 34), (19, 41)], RED, 2); p.line([(24, 34), (29, 41)], RED, 2); p.sparks(((7, 7), (40, 6), (22, 5)), WHT)


def bouquet_toss(p):
    p.rect((0, 0, 47, 47), SKY); p.rect((0, 40, 47, 47), LGRN); [p.circle(x, y, 3, c) for x, y, c in ((26, 6, RED), (31, 4, PINK), (35, 8, RED), (30, 9, YEL))]; p.poly([(27, 11), (33, 11), (28, 18)], GRN); p.arc((8, 2, 40, 40), 225, 275, WHT, 1)
    p.poly([(4, 15), (14, 15), (17, 32), (1, 32)], LBLUE); p.circle(9, 15, 5, BRN); p.rect((5, 11, 13, 12), YEL); p.poly([(5, 21), (13, 21), (19, 45), (0, 45)], WHT); p.line([(13, 23), (18, 13)], SKIN, 2); p.line([(5, 23), (1, 15)], SKIN, 2); p.rect((6, 27, 12, 28), PINK)
    for x, c, h in ((27, PURP, YEL), (36, ORG, INK), (45, RED, BRN)): p.line([(x - 2, 32), (x - 4, 20)], SKIN, 2); p.line([(x + 2, 32), (x + 4, 20)], SKIN, 2); p.circle(x, 27, 3, SKIN); p.chord((x - 4, 22, x + 4, 30), 180, 360, h); p.poly([(x - 3, 31), (x + 3, 31), (x + 4, 42), (x - 4, 42)], c)


def first_dance(p):
    p.rect((0, 0, 47, 47), DPURP); p.poly([(18, 0), (29, 0), (44, 47), (3, 47)], PURP); p.ell((6, 38, 41, 47), LPURP); p.circle(23, 2, 4, YEL); head(p, 19, 12, 4, SKIN, INK); p.rrect((14, 17, 23, 29), 1, INK); p.rect((18, 17, 20, 22), WHT); p.rect((15, 29, 17, 42), INK); p.rect((20, 29, 22, 42), INK); head(p, 29, 14, 4, TAN, RUST, 'bun'); p.rect((26, 19, 32, 28), WHT); p.poly([(26, 27), (32, 27), (40, 43), (21, 43)], WHT); p.line([(22, 20), (30, 22)], INK, 2); p.line([(14, 20), (7, 16), (4, 12)], INK, 2); p.line([(32, 20), (38, 16)], TAN, 2)
    p.sparks(((6, 24), (40, 8), (42, 27), (9, 5)), YEL); p.art(34, 2, ('.##', '.#.', '##.', '##.'), PINK)


def just_married(p):
    p.rect((0, 0, 47, 47), LGRN); p.rect((0, 30, 47, 47), GREY); p.rrect((0, 6, 27, 29), 4, WHT); p.rect((3, 9, 24, 17), LBLUE); p.circle(9, 14, 3, BRN); p.circle(18, 14, 3, YEL); p.heart(10, 19, RED); p.rect((1, 20, 5, 23), RED); p.rect((22, 20, 26, 23), RED); p.rect((0, 27, 27, 30), LGREY); p.rect((3, 30, 8, 34), INK); p.rect((19, 30, 24, 34), INK)
    for (x, y), c in zip(((32, 31), (41, 36), (30, 40), (15, 40)), (RED, BLUE, YEL, TEAL)): p.line([(14, 29), (x, y)], BRN, 1); p.rect((x - 3, y, x + 3, y + 6), c); p.rect((x - 3, y, x + 3, y), WHT); p.rect((x - 3, y + 6, x + 3, y + 6), WHT)
    p.sparks(((34, 8), (42, 15), (33, 21)), PINK, YEL)


def ramadan_drummer(p):
    p.rect((0, 0, 47, 47), NAVY); p.circle(38, 9, 7, YEL); p.circle(35, 7, 6, NAVY); p.sparks(((5, 6), (26, 5), (45, 23)), WHT); p.rect((0, 24, 8, 47), PURP); p.rect((39, 28, 47, 47), PURP); [p.rect((x, y, x + 2, y + 3), YEL) for x, y in ((2, 28), (2, 36), (43, 32))]; p.rect((0, 42, 47, 47), GREY); head(p, 19, 13, 5, SKIN, INK, 'beard', hat=RED); p.rrect((12, 19, 26, 32), 2, GRN); p.rect((13, 32, 17, 42), BRN); p.rect((21, 32, 25, 42), BRN); p.ell((21, 20, 38, 37), BRN); p.ell((27, 20, 39, 37), CREAM); [p.line([(a, b), (c, d)], RED, 1) for a, b, c, d in ((23, 23, 29, 22), (22, 29, 28, 29), (24, 35, 30, 35))]; p.line([(36, 14), (34, 27)], BRN, 2); p.circle(37, 13, 1, SKIN); p.line([(25, 21), (36, 14)], GRN, 2)


def eid_sweets(p):
    p.rect((0, 0, 47, 47), TEAL); p.rect((0, 35, 47, 47), CREAM); [p.rect((x, 36, x + 2, 47), RED) for x in range(1, 48, 6)]
    for x, y, c in ((10, 21, RED), (19, 18, YEL), (28, 17, PURP), (37, 21, ORG), (15, 25, GRN), (24, 24, PINK), (33, 25, BLUE)): p.ell((x - 3, y - 2, x + 3, y + 3), c); p.poly([(x - 3, y), (x - 6, y - 2), (x - 6, y + 3)], c); p.poly([(x + 3, y), (x + 6, y - 2), (x + 6, y + 3)], c); p.rect((x, y - 1, x, y + 1), WHT)
    p.chord((4, 10, 43, 44), 0, 180, SKY); p.rect((4, 27, 43, 29), WHT); p.rect((17, 43, 30, 46), SKY); p.rect((9, 33, 38, 34), WHT); p.circle(8, 8, 4, YEL); p.circle(10, 7, 3, TEAL); p.sparks(((38, 7), (24, 7)), YEL)


def pocket_money(p):
    p.rect((0, 0, 47, 47), LGRN); p.poly([(7, 13), (40, 13), (40, 24), (7, 24)], GRN); p.poly([(5, 20), (42, 20), (42, 42), (5, 42)], RED); p.poly([(12, 8), (35, 4), (38, 22), (14, 26)], TEAL); p.poly([(14, 10), (33, 7), (35, 20), (16, 24)], LBLUE); p.circle(25, 15, 4, TEAL); p.rect((5, 24, 42, 42), RED); p.poly([(5, 24), (42, 24), (24, 36)], DRED); p.circle(24, 34, 3, YEL); p.circle(8, 8, 4, GOLD); p.circle(8, 8, 2, YEL); p.circle(42, 12, 4, GOLD); p.circle(42, 12, 2, YEL); p.sparks(((3, 16), (30, 2), (45, 21)), WHT); p.rect((0, 43, 47, 47), DGRN)


def lantern_walk(p):
    p.rect((0, 0, 47, 47), NAVY); p.circle(8, 8, 4, WHT); p.rect((0, 40, 47, 47), DGRN); [p.rect((x, 24 - h, x + 9, 40), DPURP) for x, h in ((0, 4), (19, 8), (38, 2))]; [p.rect((x, y, x + 1, y + 2), YEL) for x, y in ((3, 25), (23, 22), (42, 28))]
    for x, c, h, l in ((10, RED, BRN, ORG), (24, BLUE, YEL, PINK), (38, GRN, INK, ORG)): p.line([(x + 3, 31), (x + 5, 12)], BRN, 1); p.circle(x + 5, 15, 4, l); p.rect((x + 4, 13, x + 6, 17), YEL); p.rect((x + 3, 10, x + 7, 11), GOLD); p.rect((x + 3, 19, x + 7, 20), GOLD); head(p, x - 1, 27, 4, SKIN, h); p.rrect((x - 5, 32, x + 3, 41), 1, c); p.rect((x - 4, 41, x - 2, 44), INK); p.rect((x, 41, x + 2, 44), INK)


def water_lanterns(p):
    p.rect((0, 0, 47, 47), NAVY); p.rect((0, 0, 47, 17), DPURP); p.poly([(0, 18), (12, 8), (22, 18)], INK); p.poly([(18, 18), (34, 5), (47, 18)], INK); p.sparks(((5, 4), (20, 6), (44, 5)), WHT)
    for x, y, k, c in ((9, 25, 3, ORG), (26, 23, 3, PINK), (40, 27, 3, ORG), (17, 36, 5, RED), (36, 40, 5, ORG)): p.rect((x - k, y - k - 1, x + k, y + k - 1), c); p.rect((x - k + 1, y - k + 1, x + k - 1, y + k - 2), YEL); p.rect((x - k - 1, y + k, x + k + 1, y + k), BRN); p.rect((x - k + 1, y + k + 2, x + k - 1, y + k + 2), YEL); p.rect((x - k + 2, y + k + 4, x + k - 2, y + k + 4), GOLD)


def caps_in_air(p):
    p.rect((0, 0, 47, 47), SKY); cloud(p, 24, 24, WHT); p.rect((0, 42, 47, 47), LGRN)
    for x, y, c in ((9, 12, INK), (25, 7, NAVY), (40, 13, INK)): p.poly([(x - 8, y), (x, y - 4), (x + 8, y), (x, y + 4)], c); p.rect((x - 4, y + 1, x + 4, y + 6), c); p.line([(x, y), (x + 7, y + 2), (x + 7, y + 7)], YEL, 1); p.rect((x + 6, y + 7, x + 8, y + 8), YEL)
    for x, c, h, s in ((8, RED, BRN, SKIN), (23, BLUE, YEL, TAN), (39, PURP, INK, SKIN)): p.line([(x - 4, 36), (x - 7, 24)], c, 3); p.line([(x + 4, 36), (x + 7, 24)], c, 3); p.circle(x - 7, 23, 1, s); p.circle(x + 7, 23, 1, s); head(p, x, 31, 4, s, h); p.rrect((x - 5, 36, x + 5, 47), 2, c); p.rect((x, 37, x, 47), YEL)


def diploma(p):
    p.rect((0, 0, 47, 47), ORG); p.rect((4, 6, 43, 36), CREAM); p.rect((4, 6, 43, 7), GOLD); p.rect((4, 35, 43, 36), GOLD); p.rect((4, 6, 5, 36), GOLD); p.rect((42, 6, 43, 36), GOLD); p.txt(12, 10, 'BRAVO', NAVY); [p.rect((a, y, b, y), GREY) for a, b, y in ((10, 37, 18), (13, 34, 21), (10, 37, 24))]; p.poly([(28, 32), (34, 34), (31, 46), (28, 43), (25, 46)], RED); p.poly([(34, 32), (38, 46), (34, 43), (31, 46), (30, 34)], DRED); p.poly([at(31, 30, a, 7 if i % 2 else 5.5) for i, a in enumerate(range(0, 360, 18))], YEL); p.circle(31, 30, 3, RED); p.rect((3, 40, 22, 45), BRN); p.rect((3, 38, 22, 40), NAVY); p.rect((9, 29, 18, 30), NAVY)


def baby_shower(p):
    p.rect((0, 0, 47, 47), LBLUE); cloud(p, 14, 12, WHT, 1); cloud(p, 36, 9, WHT, 1); [drop(p, x, y, 1, BLUE) for x, y in ((9, 19), (18, 18), (32, 16), (41, 17))]; p.chord((5, 16, 29, 42), 180, 360, PINK); p.rect((5, 29, 29, 30), PURP); p.poly([(5, 29), (29, 29), (26, 39), (9, 39)], PINK); p.line([(29, 29), (35, 21)], PURP, 2); p.circle(10, 42, 3, INK); p.circle(24, 42, 3, INK); p.circle(10, 42, 1, WHT); p.circle(24, 42, 1, WHT); p.line([(17, 17), (17, 29)], PURP, 1); p.line([(17, 17), (9, 29)], PURP, 1); p.line([(17, 17), (25, 29)], PURP, 1); gift(p, (34, 31, 46, 45), YEL, RED); p.rect((0, 46, 47, 47), LGRN)


def golden_anniversary(p):
    p.rect((0, 0, 47, 47), DRED); [p.line([(23, 22), at(23, 22, a, 40)], RED, 4) for a in range(0, 360, 30)]; [p.ell((round(x) - 2, round(y) - 2, round(x) + 2, round(y) + 2), GOLD) for x, y in (at(23, 22, a, 19) for a in range(110, 431, 20))]; p.big(9, 14, ('###', '#..', '###', '..#', '###'), YEL, 4); p.rrect((24, 14, 37, 33), 3, YEL); p.rect((28, 18, 33, 29), DRED); p.tube([(23, 41), (16, 46)], GOLD, 3); p.tube([(24, 41), (31, 46)], GOLD, 3); p.circle(23, 41, 2, ORG); p.sparks(((4, 4), (43, 4), (4, 43), (43, 43)), WHT)


def ribbon_opening(p):
    p.rect((0, 0, 47, 47), CREAM); p.rect((3, 2, 44, 47), BLUE); p.rect((6, 5, 22, 47), LBLUE); p.rect((25, 5, 41, 47), LBLUE); p.rect((21, 24, 22, 32), YEL); p.rect((25, 24, 26, 32), YEL); p.rect((0, 27, 47, 31), RED); [p.ell((x, 21, x + 9, 29), RED) for x in (14, 24)]; [p.ell((x, 23, x + 4, 27), DRED) for x in (17, 27)]; p.circle(23, 27, 3, DRED); p.line([(22, 30), (17, 41)], RED, 3); p.line([(25, 30), (30, 41)], RED, 3)
    p.line([(33, 35), (43, 24)], LGREY, 2); p.line([(35, 25), (43, 35)], LGREY, 2); ring(p, 45, 37, 3, ORG, 2); ring(p, 45, 22, 3, ORG, 2); [p.circle(x, y, 3, c) for x, y, c in ((4, 6, RED), (10, 3, YEL), (17, 4, GRN), (31, 4, PURP), (37, 3, YEL), (44, 6, RED))]


def oil_lamps(p):
    p.rect((0, 0, 47, 47), DPURP); [p.poly([at(23, 50, a - 4, 12), at(23, 50, a, 50), at(23, 50, a + 4, 12)], PURP) for a in range(200, 341, 20)]
    for x, y, k in ((9, 26, 1), (38, 26, 1), (23, 17, 1), (12, 42, 1), (35, 42, 1), (23, 32, 1)): p.chord((x - 8, y - 7, x + 8, y + 5), 0, 180, ORG); p.rect((x - 8, y - 2, x + 8, y - 1), GOLD); p.rect((x - 5, y + 1, x + 5, y + 1), RED); drop(p, x, y - 5, 2, YEL); p.dot(x, y - 5, WHT); p.dot(x, y - 4, WHT)
    p.sparks(((5, 7), (42, 7), (23, 3)), PINK)


def painted_eggs(p):
    p.rect((0, 0, 47, 47), SKY); p.rect((0, 31, 47, 47), LGRN); [p.poly([(x, 47), (x + 2, 36), (x + 4, 47)], GRN) for x in range(0, 48, 6)]
    for x, y, c, d, e in ((10, 26, RED, WHT, YEL), (24, 21, YEL, PURP, WHT), (38, 26, BLUE, YEL, WHT), (17, 38, PURP, PINK, YEL), (31, 38, ORG, WHT, TEAL)):
        p.ell((x - 6, y - 9, x + 6, y + 8), c); p.rect((x - 5, y - 2, x + 5, y - 1), d); [p.dot(x + a, y + 1 + (a % 2), e) for a in range(-5, 6)]; [p.rect((x + a, y + 4, x + a + 1, y + 5), d) for a in (-3, 0, 3)]; [p.dot(x + a, y - 5, e) for a in (-2, 0, 2)]
    p.ell((1, 4, 8, 9), WHT); p.ell((38, 3, 46, 8), WHT)


def lion_dance(p):
    p.rect((0, 0, 47, 47), ORG); p.ell((3, 5, 44, 44), YEL); [p.circle(round(x), round(y), 4, WHT) for x, y in (at(23, 24, a, 19) for a in range(0, 360, 30))]; p.ell((7, 8, 40, 41), RED); p.circle(15, 20, 5, WHT); p.circle(32, 20, 5, WHT); p.circle(15, 20, 2, INK); p.circle(32, 20, 2, INK); p.tube([(9, 13), (20, 14)], GOLD, 3); p.tube([(38, 13), (27, 14)], GOLD, 3); p.ell((19, 22, 28, 29), GOLD); p.rrect((11, 31, 36, 39), 3, DRED); [p.rect((x, 31, x + 2, 33), WHT) for x in (13, 18, 27, 32)]; p.rect((19, 35, 28, 39), PINK); p.circle(23, 8, 4, TEAL); p.circle(23, 8, 2, WHT); p.ell((1, 8, 8, 17), TEAL); p.ell((39, 8, 46, 17), TEAL)


def maypole(p):
    p.rect((0, 0, 47, 47), SKY); p.ell((-10, 30, 57, 60), LGRN); cs = (RED, YEL, BLUE, PINK, GRN, PURP); pts = ((4, 31), (12, 36), (20, 39), (29, 39), (37, 36), (44, 31))
    for (x, y), c in zip(pts, cs): p.line([(23, 6), (x, y - 2)], c, 2)
    p.rect((22, 3, 25, 41), WHT); [p.rect((22, y, 25, y + 1), RED) for y in range(8, 41, 6)]; p.ell((17, 2, 30, 8), GRN); [p.circle(x, 5, 1, c) for x, c in ((19, PINK), (23, YEL), (28, PINK))]
    for i, ((x, y), c) in enumerate(zip(pts, cs)): p.circle(x, y, 2, SKIN); p.chord((x - 3, y - 4, x + 3, y + 2), 180, 360, (BRN, YEL, INK)[i % 3]); p.poly([(x - 1, y + 3), (x + 2, y + 3), (x + 4, y + 9), (x - 3, y + 9)], c)


def colour_powder(p):
    p.rect((0, 0, 47, 47), WHT)
    for x, y, r, c in ((8, 9, 10, PINK), (38, 8, 11, YEL), (23, 5, 8, SKY), (6, 30, 9, ORG), (43, 29, 9, PURP), (24, 20, 7, LGRN), (12, 20, 5, PURP), (36, 20, 5, RED)): p.circle(x, y, r, c); [p.circle(round(a), round(b), 1, c) for a, b in (at(x, y, k, r + 3) for k in range(20, 380, 60))]
    for x, c, h, s, m in ((12, WHT, INK, SKIN, PINK), (34, WHT, BRN, TAN, GRN)): p.line([(x - 5, 38), (x - 9, 27)], s, 3); p.line([(x + 5, 38), (x + 9, 27)], s, 3); head(p, x, 31, 5, s, h); p.rrect((x - 6, 37, x + 6, 48), 2, c); p.circle(x - 2, 42, 2, m); p.circle(x + 3, 45, 2, ORG); p.rect((x - 4, 32, x - 3, 33), m)


def pinata(p):
    p.rect((0, 0, 47, 47), LGRN); p.line([(0, 2), (23, 6), (47, 2)], BRN, 1); p.line([(23, 6), (23, 10)], BRN, 1); cs = (RED, YEL, BLUE, ORG, PURP)
    for i in range(5): a = i * 72 - 90; p.poly([at(23, 23, a, 19), at(23, 23, a + 36, 9), (23, 23), at(23, 23, a - 36, 9)], cs[i]); x, y = at(23, 23, a, 14); p.circle(round(x), round(y), 1, WHT)
    p.circle(23, 23, 7, PINK); p.circle(23, 23, 4, WHT); p.circle(23, 23, 2, PINK); p.line([(46, 46), (34, 34)], BRN, 3); [p.ell((x, y, x + 3, y + 2), c) for x, y, c in ((18, 42, RED), (26, 44, BLUE), (10, 44, YEL), (22, 38, ORG), (5, 39, PURP))]; [p.line([(a, b), (c, d)], WHT, 1) for a, b, c, d in ((3, 20, 3, 26), (44, 18, 44, 24))]


def paper_dragon(p):
    p.rect((0, 0, 47, 47), NAVY); p.tube([(33, 16), (24, 24), (14, 18), (4, 26)], GRN, 8); [p.poly([(x - 2, y), (x + 2, y), (x, y - 4)], ORG) for x, y in ((27, 18), (21, 19), (14, 14), (7, 19))]; p.tube([(32, 18), (24, 27), (14, 21), (5, 28)], YEL, 2); p.ell((29, 5, 46, 23), GRN); p.poly([(40, 14), (47, 12), (47, 20), (40, 20)], GRN); p.rect((39, 18, 47, 20), RED); p.circle(38, 11, 3, WHT); p.circle(39, 11, 1, INK); p.line([(33, 7), (29, 1)], YEL, 2); p.line([(37, 6), (36, 0)], YEL, 2); p.rect((42, 20, 43, 22), WHT); p.rect((45, 12, 46, 13), INK)
    for x, y, c in ((6, 30, RED), (17, 26, ORG), (30, 24, RED)): p.line([(x, y), (x, 36)], BRN, 1); p.circle(x, 36, 2, SKIN); p.rect((x - 2, 38, x + 2, 43), c); p.rect((x - 2, 43, x - 1, 46), INK); p.rect((x + 1, 43, x + 2, 46), INK)
    p.rect((0, 46, 47, 47), PURP); p.circle(42, 34, 4, RED); p.rect((41, 32, 43, 36), YEL); p.sparks(((7, 6), (20, 7)), YEL)


def childrens_day(p):
    p.rect((0, 0, 47, 47), SKY); p.circle(23, 24, 11, BLUE); p.ell((15, 16, 23, 25), GRN); p.ell((23, 25, 32, 32), GRN); p.ell((26, 15, 32, 20), GRN)
    for i, (c, h, s) in enumerate(((RED, BRN, SKIN), (YEL, INK, TAN), (PURP, YEL, SKIN), (ORG, INK, BRN), (PINK, BRN, SKIN), (RED, INK, TAN))):
        a = i * 60 - 90; x, y = at(23.5, 24, a, 19); q = at(23.5, 24, a, 14); r1 = at(23.5, 24, a + 30, 15); p.line([at(23.5, 24, a + 14, 15), at(23.5, 24, a + 46, 15)], s, 2); p.line([at(23.5, 24, a, 11), at(23.5, 24, a, 16)], c, 6)
        p.circle(round(x), round(y), 3, s); u = at(x, y, a, 2); p.circle(round(u[0]), round(u[1]), 2, h)
    p.sparks(((4, 4), (43, 4), (4, 43), (43, 43)), WHT)


def confetti_popper(p):
    p.rect((0, 0, 47, 47), DPURP); p.poly([(3, 47), (0, 44), (15, 22), (27, 33)], GOLD); p.poly([(6, 35), (15, 42), (11, 45), (3, 40)], RED); p.poly([(11, 28), (21, 37), (18, 39), (9, 31)], RED); p.ell((12, 20, 30, 35), YEL); p.ell((15, 22, 27, 33), ORG); [p.tube(q, c, 2) for q, c in (([(22, 24), (20, 15), (25, 9), (22, 2)], TEAL), ([(26, 28), (35, 27), (38, 33), (46, 31)], PINK), ([(25, 25), (32, 19), (31, 12), (39, 7)], SKY))]
    cs = (RED, YEL, LGRN, PINK, SKY, WHT); [p.rect((x, y, x + 1, y + 1), cs[i % 6]) for i, (x, y) in enumerate(((8, 6), (13, 12), (29, 5), (35, 3), (44, 12), (40, 18), (45, 23), (34, 38), (41, 42), (28, 42), (6, 17), (16, 5), (36, 23), (43, 3), (9, 24), (45, 38)))]


def harvest_table(p):
    p.check((0, 0, 47, 47), 6, RED, CREAM); p.ell((4, 5, 43, 42), WHT); p.ell((7, 8, 40, 39), LGREY); p.ell((9, 10, 38, 37), WHT); p.ell((13, 15, 34, 33), RUST); p.ell((16, 16, 31, 27), ORG); p.ell((8, 24, 18, 32), RUST); p.ell((29, 24, 39, 32), RUST); p.rect((8, 30, 10, 34), WHT); p.rect((37, 30, 39, 34), WHT); p.arc((18, 18, 29, 30), 200, 290, YEL, 2)   # the roast and what goes round it
    [p.circle(x, y, 2, c) for x, y, c in ((14, 13, GRN), (19, 11, ORG), (28, 11, GRN), (33, 13, ORG), (16, 35, GRN), (23, 36, ORG), (30, 35, GRN))]; leaf(p, 3, 3, 7, 5, GOLD, BRN); leaf(p, 44, 44, -7, -5, GOLD, BRN); p.circle(43, 5, 3, YEL); p.circle(4, 43, 3, PURP)


def retirement_clock(p):
    p.rect((0, 0, 47, 47), TEAL); [(p.ell((x - 4, y - 5, x + 4, y + 5), c), p.line([(x, y + 6), (x + d, 31)], WHT, 1)) for x, y, c, d in ((7, 9, RED, 3), (40, 9, YEL, -3))]; p.rect((0, 38, 47, 47), BRN); p.rect((12, 34, 35, 38), GOLD); p.rect((14, 12, 33, 34), GOLD); p.chord((14, 3, 33, 22), 180, 360, GOLD); p.circle(23, 16, 8, WHT); p.circle(23, 16, 8, WHT); [p.dot(round(x), round(y), INK) for x, y in (at(23, 16, a, 7) for a in range(0, 360, 30))]; p.line([(23, 16), (23, 11)], INK, 1); p.line([(23, 16), (27, 18)], INK, 1); p.rect((18, 26, 29, 32), BRN); p.circle(23, 29, 2, YEL)
    p.rect((3, 40, 44, 46), CREAM); p.txt(8, 41, 'THANKS', RED); p.sparks(((5, 24), (43, 25), (22, 1)), WHT)


BACK = {k[len(P):]: SKY for k in NAMES}

if __name__ == '__main__': run(NAMES, BACK, globals(), 'celebrations', P)

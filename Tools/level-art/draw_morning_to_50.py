"""Draws the twenty-six pictures that bring the Morning theme to fifty levels (LevelSources/morning), one pixel per cube.

From the rooster and the sun over the roofs to the locked door and the run for the bus: teeth, shower, bed, coffee, toast,
eggs, the iron, the tie, the laces and the dog. All of them are this project's own drawings (no outside artwork, no brand;
the people are nobody in particular); the theme places them by measured difficulty.

    python3 Tools/level-art/draw_morning_to_50.py LevelSources/morning

Needs Pillow.
"""
from fifty import *

NAMES = {'rooster-call': 'Rooster at Dawn', 'rooftop-sunrise': 'Sunrise over the Roofs', 'brushing-teeth': 'Brushing Teeth', 'morning-shower': 'Morning Shower',
         'making-the-bed': 'Making the Bed', 'first-coffee': 'First Coffee', 'squeezing-oranges': 'Squeezing Oranges', 'toast-pops-up': 'Toast Pops Up', 'soft-boiled-egg': 'Soft-Boiled Egg',
         'packing-lunch': 'Packing the Lunchbox', 'tying-laces': 'Tying the Laces', 'locking-the-door': 'Locking the Door', 'morning-dog-walk': 'Morning Dog Walk', 'watering-the-pots': 'Watering the Pots',
         'morning-run': 'Morning Run', 'morning-headlines': 'Morning Headlines', 'taking-vitamins': 'Taking Vitamins', 'ironing-the-shirt': 'Ironing the Shirt', 'knotting-the-tie': 'Knotting the Tie',
         'blow-drying': 'Blow-Drying', 'sun-salutation': 'Sun Salutation', 'dew-on-the-web': 'Dew on the Web', 'bowl-of-cereal': 'Bowl of Cereal', 'catching-the-bus': 'Running for the Bus',
         'icy-windscreen': 'Icy Windscreen', 'list-for-today': 'List for Today'}


def rooster_call(p):
    p.rect((0, 20, 47, 30), ORG); p.circle(37, 27, 9, YEL); p.rect((0, 30, 47, 47), DGRN); p.rect((0, 30, 47, 31), GRN)
    for x in (3, 13, 23, 33, 43): p.rect((x, 32, x + 4, 47), WHT); p.poly([(x, 32), (x + 2, 28), (x + 4, 32)], WHT)
    p.rect((0, 36, 47, 38), WHT); p.poly([(3, 10), (10, 6), (14, 19), (26, 17), (28, 24), (22, 33), (13, 33), (7, 24), (2, 20)], RED); p.tube([(4, 9), (8, 19)], TEAL, 4); p.tube([(9, 6), (11, 17)], GRN, 4)
    p.tube([(25, 21), (27, 11)], GOLD, 7); p.circle(27, 9, 4, GOLD); p.poly([(23, 6), (24, 1), (26, 4), (28, 0), (30, 4), (32, 2), (31, 7)], RED); p.poly([(30, 7), (37, 5), (31, 9)], INK); p.poly([(30, 9), (36, 12), (30, 11)], INK); p.ell((28, 12, 31, 17), RED); p.dot(28, 8, INK); p.ell((12, 21, 22, 28), DRED)
    p.line([(39, 4), (44, 1)], WHT, 1); p.line([(40, 8), (46, 8)], WHT, 1); p.line([(39, 12), (44, 15)], WHT, 1)


def rooftop_sunrise(p):
    p.rect((0, 0, 47, 10), LPURP); p.rect((0, 11, 47, 20), PINK); p.rect((0, 21, 47, 32), ORG); sun(p, 24, 25, 9, YEL, GOLD, 12, 5)
    for x, y, w, c, r in ((-3, 30, 17, NAVY, DRED), (33, 28, 18, NAVY, DRED), (12, 36, 24, INK, RED)):
        p.rect((x, y, x + w, 47), c); p.poly([(x - 2, y), (x + w // 2, y - 8), (x + w + 2, y)], r); p.spots([(a, b) for a in range(max(1, x + 3), x + w - 1, 6) for b in (y + 4, y + 11)], YEL, 2, 3)
    p.rect((40, 17, 43, 25), DRED); [p.line([(x, y), (x + 2, y + 1), (x + 4, y)], NAVY, 1) for x, y in ((6, 6), (13, 3), (36, 7))]


def brushing_teeth(p):
    tiles(p, (0, 0, 47, 47), 8, TEAL, GRN); p.ell((6, 2, 41, 46), SKIN); p.chord((5, 0, 42, 20), 180, 360, BRN); p.rect((5, 10, 8, 18), BRN); p.rect((39, 10, 42, 18), BRN); p.rect((12, 12, 16, 16), INK); p.rect((31, 12, 35, 16), INK); p.dots(((13, 13), (32, 13)), WHT); p.poly([(22, 17), (26, 17), (28, 23), (20, 23)], TAN)
    p.rrect((11, 27, 36, 39), 4, DRED); p.rect((13, 28, 34, 32), WHT); p.rect((13, 34, 34, 37), WHT); [p.rect((x, 28, x, 37), LGREY) for x in (17, 22, 27, 32)]
    p.line([(30, 33), (47, 39)], BLUE, 4); p.rect((17, 30, 30, 35), BLUE); p.rect((17, 27, 30, 30), LBLUE); [p.circle(x, y, 2, WHT) for x, y in ((12, 36), (18, 40), (24, 41), (34, 29), (10, 31))]


def morning_shower(p):
    tiles(p, (0, 0, 47, 47), 8, LBLUE, WHT); p.rect((36, 0, 47, 47), PINK); [p.rect((x, 0, x + 1, 47), DPINK) for x in (39, 44)]; p.rect((0, 2, 47, 3), GREY)
    p.rect((9, 3, 11, 9), GREY); p.poly([(4, 9), (30, 9), (33, 13), (1, 13)], GREY)
    for i, x in enumerate(range(3, 33, 4)): [p.rect((x, y, x, y + 2), BLUE) for y in range(15 + (i % 2) * 3, 46, 6)]
    head(p, 17, 27, 7, SKIN, BRN, 'short', eyes=BRN); p.rrect((8, 35, 26, 50), 4, SKIN); [p.circle(x, y, 3, WHT) for x, y in ((11, 20), (15, 18), (20, 18), (23, 21), (17, 21))]; p.tube([(9, 38), (5, 30), (10, 23)], SKIN, 4); p.tube([(25, 38), (30, 30), (24, 23)], SKIN, 4)
    p.circle(13, 41, 2, WHT); p.circle(21, 43, 2, WHT); p.rect((1, 32, 6, 33), GREY); p.rect((2, 29, 5, 32), YEL)


def making_the_bed(p):
    p.rect((0, 0, 47, 14), CREAM); p.rect((0, 14, 47, 15), WHT); window(p, (3, 1, 16, 12), WHT, SKY); p.rect((22, 6, 47, 24), BRN); p.rect((22, 6, 47, 8), DBRN)
    p.rrect((24, 14, 34, 24), 2, WHT); p.rrect((37, 14, 47, 24), 2, WHT); p.poly([(20, 23), (47, 23), (47, 44), (14, 44)], BLUE); p.poly([(20, 23), (47, 23), (47, 27), (19, 27)], WHT); [p.star(x, y, YEL) for x, y in ((24, 30), (33, 35), (41, 30), (22, 38), (42, 39))]; p.rect((14, 43, 47, 47), DBRN)
    person(p, 9, 15, 4, TAN, INK, RED, NAVY, 'bun', hands=((-1.2, 3), (3, 2.4))); p.line([(21, 29), (28, 25)], LBLUE, 2)


def first_coffee(p):
    p.rect((0, 0, 47, 20), ORG); p.circle(24, 20, 12, YEL); p.rect((0, 20, 47, 23), GRN); p.rect((0, 24, 47, 47), WHT); p.rect((0, 24, 47, 25), LGREY)   # on the sill, the sun rising behind
    p.rrect((12, 18, 33, 43), 4, RED); p.ell((12, 15, 33, 23), WHT); p.ell((14, 16, 31, 22), DBRN); p.arc((29, 22, 42, 37), 270, 90, RED, 4); p.heart(19, 29, WHT); p.rect((14, 25, 15, 38), CORAL)
    for x in (18, 25): p.line([(x, 13), (x + 2, 9), (x - 1, 5), (x + 1, 1)], WHT, 2)
    p.rrect((2, 37, 9, 42), 2, GOLD); p.line([(3, 39), (8, 39)], BRN, 1)


def squeezing_oranges(p):
    p.rect((0, 38, 47, 47), TEAL); p.rect((0, 38, 47, 39), WHT)
    p.poly([(6, 27), (34, 27), (30, 42), (10, 42)], LBLUE); p.rect((9, 33, 31, 41), ORG); p.rect((9, 32, 31, 33), YEL); p.ell((3, 21, 37, 30), GREY); p.poly([(13, 25), (20, 15), (27, 25)], LGREY); [p.line([(20, 15), (x, 25)], GREY, 1) for x in (16, 20, 24)]
    p.chord((9, 4, 31, 27), 180, 360, ORG); p.rect((9, 15, 31, 17), YEL); p.rrect((11, 0, 35, 9), 4, SKIN); [p.rect((x, 4, x + 3, 12), SKIN) for x in (12, 17, 22)]; p.rect((34, 0, 47, 6), PURP)
    p.circle(41, 32, 6, ORG); p.circle(41, 32, 4, YEL); [p.line([(41, 32), at(41, 32, a, 4)], ORG, 1) for a in range(0, 360, 60)]; [drop(p, x, y, 1, YEL) for x, y in ((7, 18), (33, 19), (36, 14))]


def toast_pops_up(p):
    p.rect((0, 38, 47, 47), BRN); p.rect((0, 38, 47, 39), GOLD); p.check((0, 0, 47, 7), 4, WHT, SKY)
    p.rrect((5, 21, 42, 42), 5, RED); p.rect((11, 20, 36, 23), INK); p.rect((42, 26, 45, 30), INK); p.circle(35, 34, 3, WHT); p.rect((35, 32, 35, 34), INK); p.rect((9, 26, 10, 37), PINK); p.rect((8, 42, 13, 44), INK); p.rect((34, 42, 39, 44), INK)
    for x in (12, 25): p.rrect((x, 7, x + 10, 21), 2, BRN); p.ell((x - 1, 5, x + 11, 12), BRN); p.rect((x + 2, 9, x + 8, 20), TAN)
    for x in (9, 23, 38): p.line([(x, 17), (x, 12)], WHT, 1)
    p.heart(15, 12, YEL); p.txt(28, 12, '1', YEL); p.rrect((1, 33, 4, 38), 1, YEL)


def soft_boiled_egg(p):
    p.check((0, 34, 47, 47), 6, WHT, RED); p.poly([(13, 27), (34, 27), (30, 35), (27, 36), (27, 41), (32, 44), (15, 44), (20, 41), (20, 36), (17, 35)], BLUE); p.rect((13, 27, 34, 29), LBLUE)
    p.ell((13, 7, 34, 38), CREAM); p.rect((13, 27, 34, 36), BLUE); p.poly([(13, 27), (34, 27), (30, 35), (17, 35)], BLUE); p.ell((14, 12, 33, 22), WHT); p.ell((18, 14, 29, 20), ORG); p.ell((20, 15, 25, 17), YEL); p.rect((16, 25, 31, 26), TAN)
    p.ell((1, 20, 11, 27), CREAM); p.rect((1, 20, 11, 22), LPURP); p.ell((2, 21, 10, 24), WHT); p.line([(46, 3), (30, 15)], GREY, 2); p.poly([(36, 21), (41, 17), (47, 32), (42, 35)], GOLD); p.line([(39, 20), (44, 32)], YEL, 1)


def packing_lunch(p):
    p.rect((0, 40, 47, 47), TAN); p.rrect((2, 14, 45, 42), 4, BLUE); p.rect((5, 17, 42, 39), LBLUE); p.rect((24, 17, 25, 39), BLUE); p.rect((25, 28, 42, 29), BLUE)
    p.poly([(6, 37), (22, 37), (22, 20)], CREAM); p.poly([(6, 38), (23, 38), (23, 36), (7, 36)], GRN); p.poly([(10, 34), (22, 34), (22, 24)], WHT); p.line([(9, 35), (21, 22)], BRN, 2); p.circle(13, 24, 4, RED); p.line([(13, 20), (14, 18)], BRN, 1); p.circle(20, 20, 2, RED)
    for x in (28, 33, 38): p.circle(x, 22, 2, PURP); p.circle(x + 2, 25, 2, PURP)
    for x, y in ((28, 33), (34, 32), (39, 34), (31, 37), (37, 37)): p.rect((x - 1, y - 1, x + 2, y + 1), ORG)
    p.rrect((7, 1, 40, 12), 3, YEL); p.rect((10, 4, 20, 5), ORG); p.heart(30, 3, RED)


def tying_laces(p):
    boards(p, 36, GOLD, BRN); p.poly([(8, 0), (25, 0), (24, 14), (9, 14)], NAVY); p.rect((9, 13, 24, 18), WHT); p.poly([(7, 18), (26, 18), (31, 25), (43, 28), (46, 36), (5, 36)], RED); p.rect((4, 35, 46, 39), WHT); p.rect((4, 38, 46, 39), LGREY); p.rect((7, 18, 13, 27), DRED)
    for i in range(3): p.line([(24 + i * 4, 20 + i * 3), (29 + i * 4, 18 + i * 3)], WHT, 1)
    p.line([(26, 17), (17, 8), (14, 12), (26, 18)], WHT, 2); p.line([(27, 17), (37, 6), (41, 10), (28, 18)], WHT, 2); arm(p, 14, 9, 'l', SKIN, GRN, 5, l=5); arm(p, 41, 8, 'r', SKIN, GRN, 5, l=4); p.line([(27, 18), (23, 25)], WHT, 1)


def locking_the_door(p):
    p.rect((0, 0, 40, 47), DGRN); p.rect((40, 0, 47, 47), CREAM); p.rect((38, 0, 40, 47), WHT); p.rrect((3, 3, 20, 20), 1, GRN); p.rrect((3, 27, 20, 44), 1, GRN); p.rrect((24, 9, 34, 38), 3, GOLD); p.circle(29, 15, 3, YEL); p.line([(29, 15), (18, 15)], YEL, 3)
    p.circle(29, 27, 4, INK); p.rect((28, 27, 30, 33), INK); p.line([(29, 28), (38, 34)], LGREY, 3); p.circle(39, 35, 5, LGREY); p.circle(40, 36, 2, DGRN); p.rrect((36, 31, 47, 44), 3, SKIN); [p.rect((38, y, 46, y), TAN) for y in (35, 39)]; p.rect((45, 32, 47, 47), RED); p.circle(31, 42, 3, ORG); p.line([(37, 38), (32, 41)], LGREY, 1); p.txt(8, 9, '12', YEL)


def morning_dog_walk(p):
    p.rect((0, 35, 47, 47), LGRN); p.rect((0, 39, 47, 43), LGREY); sun(p, 41, 6, 4, YEL); tree(p, 40, 36, 20, GRN, BRN, LGRN)
    person(p, 11, 11, 4, SKIN, BRN, RED, NAVY, 'pony', hands=((-1.5, 2.6), (2.6, 1.2)), shoes=WHT); p.line([(22, 18), (32, 32)], YEL, 1)
    p.rrect((24, 31, 36, 37), 2, GOLD); p.circle(37, 29, 4, GOLD); p.ell((33, 27, 36, 33), BRN); p.rect((40, 29, 42, 31), GOLD); p.dot(42, 29, INK); p.dot(38, 28, INK); p.rect((25, 37, 26, 41), GOLD); p.rect((34, 37, 35, 41), GOLD); p.line([(24, 32), (21, 27)], GOLD, 2); p.rect((33, 32, 36, 33), RED)
    cloud(p, 26, 8, WHT)


def watering_the_pots(p):
    bricks(p, (0, 0, 47, 47), CREAM, TAN); p.rect((0, 41, 47, 47), BRN); p.rect((0, 41, 47, 42), DBRN)
    for x, c, d in ((8, PINK, YEL), (20, RED, YEL), (32, PURP, YEL)):
        p.line([(x, 30), (x, 20)], GRN, 2); leaf(p, x, 29, -5, -5, GRN); leaf(p, x, 29, 5, -5, GRN); p.circle(x - 3, 19, 2, c); p.circle(x + 3, 19, 2, c); p.circle(x, 16, 2, c); p.circle(x, 22, 2, c); p.circle(x, 19, 1, d); p.poly([(x - 5, 31), (x + 5, 31), (x + 4, 41), (x - 4, 41)], ORG)
    p.rrect((31, 2, 43, 13), 2, TEAL); p.line([(32, 9), (23, 5)], TEAL, 3); p.line([(21, 3), (21, 8)], TEAL, 2); p.arc((40, 2, 47, 12), 270, 90, TEAL, 2); [p.rect((x, y, x, y + 1), BLUE) for x, y in ((19, 9), (16, 12), (20, 13), (13, 15), (17, 16), (22, 11), (10, 10), (14, 9))]


def morning_run(p):
    p.rect((0, 30, 47, 47), LGRN); p.poly([(0, 47), (0, 40), (47, 36), (47, 47)], TAN); sun(p, 8, 8, 5, YEL, ORG, 8, 3); p.ell((26, 20, 60, 40), GRN); p.ell((-10, 24, 16, 40), GRN)
    p.circle(28, 9, 5, TAN); p.chord((22, 3, 33, 14), 180, 340, INK); p.rect((23, 6, 33, 7), RED); p.dot(31, 9, INK); p.poly([(21, 15), (30, 14), (29, 27), (19, 27)], YEL); p.tube([(28, 17), (34, 22), (38, 17)], TAN, 3); p.tube([(22, 17), (16, 22), (12, 18)], TAN, 3); p.tube([(27, 27), (35, 31), (33, 39)], NAVY, 4); p.tube([(21, 27), (15, 34), (7, 33)], NAVY, 4)
    p.rect((32, 39, 38, 41), WHT); p.rect((4, 31, 6, 37), WHT); [p.line([(a, b), (a + 6, b)], WHT, 1) for a, b in ((3, 20), (1, 25), (10, 13))]; drop(p, 38, 9, 1, WHT)


def morning_headlines(p):
    p.rect((0, 38, 47, 47), BRN); p.circle(23, 9, 9, SKIN); p.chord((14, -1, 32, 17), 180, 360, GREY); p.rect((16, 9, 21, 12), LBLUE); p.rect((25, 9, 30, 12), LBLUE); p.rect((21, 10, 25, 10), INK); p.rect((18, 10, 19, 11), INK); p.rect((27, 10, 28, 11), INK); p.rect((8, 18, 38, 30), PURP)
    p.poly([(2, 17), (22, 20), (22, 45), (2, 42)], WHT); p.poly([(44, 17), (24, 20), (24, 45), (44, 42)], WHT); p.rect((22, 20, 24, 45), LGREY); p.txt(5, 21, 'NEWS', RED); p.rect((5, 29, 19, 36), BLUE); p.circle(15, 31, 1, YEL); p.poly([(5, 36), (10, 31), (15, 36)], GRN)
    [p.rect((27, y, 41, y), INK) for y in (23, 25, 27)]; p.rect((27, 30, 33, 38), ORG); [p.rect((35, y, 41, y), INK) for y in (30, 32, 34, 36)]; p.rect((5, 39, 19, 39), INK); [p.circle(x, 31, 2, SKIN) for x in (1, 45)]


def taking_vitamins(p):
    p.rect((0, 36, 47, 47), TEAL); p.rect((0, 36, 47, 37), WHT); p.rrect((3, 13, 21, 41), 3, ORG); p.rrect((2, 5, 22, 13), 1, WHT); [p.rect((x, 6, x, 12), LGREY) for x in range(5, 21, 3)]; p.rect((3, 19, 21, 34), WHT); p.txt(5, 22, 'D', RED, 2); p.rect((13, 22, 18, 31), YEL); p.circle(15, 26, 2, ORG)
    p.poly([(28, 9), (42, 9), (40, 33), (30, 33)], LBLUE); p.rect((30, 16, 40, 32), SKY); p.rect((31, 12, 31, 29), WHT)
    p.rrect((24, 36, 47, 46), 4, SKIN); p.rect((40, 37, 47, 47), LPURP); p.ell((27, 34, 34, 38), YEL); p.rect((27, 34, 30, 38), RED); p.ell((27, 34, 29, 38), RED)


def ironing_the_shirt(p):
    p.poly([(0, 30), (40, 30), (47, 34), (47, 38), (0, 38)], LPURP); p.line([(10, 38), (30, 47)], GREY, 2); p.line([(32, 38), (12, 47)], GREY, 2); p.poly([(0, 24), (42, 24), (45, 33), (0, 33)], WHT); p.poly([(0, 24), (9, 20), (14, 24)], WHT); p.rect((0, 27, 30, 28), SKY); p.rect((0, 30, 32, 31), SKY); [p.rect((x, 24, x, 33), LBLUE) for x in (5, 20)]
    p.poly([(16, 24), (40, 24), (40, 19), (34, 13), (24, 15), (17, 20)], BLUE); p.rect((15, 24, 41, 26), GREY); p.arc((23, 4, 41, 24), 180, 20, INK, 4); p.circle(25, 20, 2, RED); p.line([(40, 12), (46, 4), (47, 0)], INK, 2); p.rrect((26, 2, 37, 9), 3, SKIN); [p.rect((x, 3, x, 8), TAN) for x in (29, 33)]
    cloud(p, 7, 17, WHT); p.circle(3, 11, 2, WHT); p.circle(11, 9, 2, WHT)


def knotting_the_tie(p):
    p.rect((0, 0, 47, 47), WHT); p.rect((17, 0, 30, 7), SKIN); p.poly([(5, 0), (17, 2), (23, 14), (14, 20), (4, 8)], LBLUE); p.poly([(42, 0), (30, 2), (24, 14), (33, 20), (43, 8)], LBLUE); p.poly([(0, 6), (6, 8), (18, 47), (0, 47)], NAVY); p.poly([(47, 6), (41, 8), (29, 47), (47, 47)], NAVY)
    p.poly([(19, 13), (28, 13), (26, 20), (21, 20)], DRED); p.poly([(21, 20), (26, 20), (31, 40), (23, 47), (16, 40)], RED); [p.line([(17 + k, 34 - k * 2), (28 + k // 2, 28 - k * 2)], YEL, 2) for k in (0, 3)]; p.line([(17, 41), (30, 34)], YEL, 2)
    arm(p, 15, 24, 'l', SKIN, NAVY, 7, WHT, 7); arm(p, 33, 20, 'r', SKIN, NAVY, 7, WHT, 7)


def blow_drying(p):
    p.rect((0, 42, 47, 47), PURP); p.rrect((3, 38, 30, 50), 5, RED); p.rect((12, 33, 20, 40), SKIN); p.circle(16, 24, 11, SKIN); p.chord((4, 11, 28, 34), 180, 350, ORG)
    for k, y in enumerate((10, 15, 20, 25, 30)): p.tube([(10, 14 + k * 2), (4, y), (-1, y - 2)], ORG, 4)
    p.rect((11, 24, 12, 26), INK); p.rect((20, 24, 21, 26), INK); p.rect((14, 31, 19, 31), RED); p.ell((21, 27, 24, 30), PINK)
    p.ell((32, 8, 46, 22), INK); p.poly([(28, 10), (37, 9), (37, 21), (28, 19)], INK); p.rect((26, 9, 29, 20), LGREY); p.circle(41, 15, 3, GOLD); p.line([(41, 20), (40, 38)], INK, 5); p.rrect((34, 27, 46, 37), 3, SKIN); [p.line([(25, y), (19, y + 1)], WHT, 1) for y in (11, 15, 19)]


def sun_salutation(p):
    sun(p, 24, 17, 12, YEL); p.rect((0, 32, 47, 47), TEAL); [p.rect((x, y, x + 6, y), WHT) for x, y in ((3, 35), (36, 36), (8, 44), (30, 45))]; p.ell((9, 37, 38, 43), PURP); p.rect((9, 36, 38, 40), LPURP)
    p.ell((12, 32, 24, 38), NAVY); p.ell((23, 32, 35, 38), NAVY); p.rrect((19, 20, 28, 34), 3, DPINK); head(p, 23, 14, 5, TAN, INK, 'bun'); p.tube([(20, 22), (14, 15), (22, 4)], TAN, 3); p.tube([(27, 22), (33, 15), (25, 4)], TAN, 3); p.rect((22, 1, 25, 5), TAN)
    p.line([(3, 9), (6, 11), (9, 9)], BRN, 1); p.line([(38, 5), (41, 7), (44, 5)], BRN, 1)


def dew_on_the_web(p):
    p.rect((0, 0, 4, 47), BRN); p.rect((0, 42, 47, 47), BRN); leaf(p, 4, 43, 12, -6, GRN); leaf(p, 44, 47, -4, -14, GRN); leaf(p, 5, 4, 9, -3, GRN); pts = [at(25, 21, a, 24) for a in range(0, 360, 45)]
    for q in pts: p.line([(25, 21), q], WHT, 1)
    for r in (5, 10, 15, 20): p.line([at(25, 21, a, r) for a in range(0, 405, 45)], WHT, 1)
    for i, (r, a) in enumerate([(r, a) for r in (10, 15, 20) for a in range(0, 360, 45)]):
        if i % 2 == 0: x, y = at(25, 21, a, r); p.circle(round(x), round(y), 1, YEL if i % 3 == 0 else LBLUE)
    p.circle(25, 21, 3, INK); p.circle(25, 17, 2, INK); [p.line([(25, 20), at(25, 20, a, 7)], INK, 1) for a in (20, 50, 130, 160, 200, 340)]; p.dot(25, 21, RED)


def bowl_of_cereal(p):
    p.stripes((0, 0, 47, 47), 6, YEL, CREAM); p.circle(22, 26, 20, BLUE); p.circle(22, 26, 17, SKY); p.circle(22, 26, 15, WHT)
    for i, (x, y) in enumerate(((13, 18), (21, 15), (29, 19), (16, 26), (25, 25), (32, 28), (12, 33), (20, 34), (28, 35), (23, 20))): c = (ORG, RED, GRN, PURP)[i % 4]; ring(p, x, y, 2, c, 1)
    p.circle(18, 30, 2, RED); p.circle(27, 30, 2, RED); p.line([(47, 5), (33, 20)], GREY, 3); p.ell((26, 18, 35, 27), GREY); p.ell((28, 20, 33, 25), LGREY); p.poly([(0, 0), (12, 0), (9, 10), (0, 12)], LGREY); p.tube([(9, 9), (14, 13)], WHT, 3)


def catching_the_bus(p):
    p.rect((0, 38, 47, 47), DGREY); p.rect((0, 38, 47, 39), LGREY); p.rrect((22, 8, 52, 38), 3, RED); p.rect((25, 12, 32, 22), SKY); p.rect((35, 12, 47, 22), SKY); p.rect((22, 25, 47, 26), WHT); p.circle(38, 38, 5, INK); p.circle(38, 38, 2, GREY); p.rect((23, 30, 26, 33), YEL); p.rect((25, 5, 42, 9), INK); p.rect((28, 6, 38, 7), YEL)
    p.circle(13, 12, 4, SKIN); p.chord((8, 6, 17, 16), 170, 340, BRN); p.dot(15, 12, INK); p.poly([(8, 17), (15, 16), (14, 27), (7, 27)], GRN); p.tube([(13, 18), (18, 21), (21, 15)], GRN, 2); p.circle(21, 14, 1, SKIN); p.tube([(8, 19), (3, 22)], GRN, 2); p.tube([(13, 27), (18, 31), (16, 37)], NAVY, 3); p.tube([(8, 27), (5, 33), (0, 34)], NAVY, 3); p.rect((15, 37, 19, 38), WHT); p.rect((1, 21, 5, 27), BRN)
    [p.line([(a, b), (a + 4, b)], WHT, 1) for a, b in ((1, 14), (0, 10), (2, 6))]; p.circle(45, 3, 2, WHT)


def icy_windscreen(p):
    p.rect((0, 30, 47, 47), RED); p.poly([(6, 8), (41, 8), (47, 31), (0, 31)], INK); p.poly([(8, 10), (39, 10), (44, 29), (3, 29)], LBLUE); p.poly([(20, 10), (39, 10), (44, 29), (28, 29)], BLUE); p.poly([(20, 10), (27, 10), (36, 29), (28, 29)], SKY)
    for x, y in ((9, 15), (15, 24), (9, 25), (16, 14)): p.art(x - 2, y - 2, ('#.#.#', '.###.', '#####', '.###.', '#.#.#'), WHT)
    p.line([(30, 23), (43, 35)], ORG, 5); p.poly([(22, 20), (29, 14), (33, 20), (27, 26)], YEL); p.rrect((38, 31, 47, 42), 3, GRN); p.rrect((3, 35, 12, 41), 1, YEL); p.rect((15, 38, 33, 39), DRED); [p.rect((x, y, x + 1, y + 1), WHT) for x, y in ((24, 4), (36, 3), (10, 3), (44, 7), (3, 6), (30, 6))]; p.rect((8, 6, 39, 8), WHT); p.circle(21, 29, 1, WHT); p.circle(25, 31, 1, WHT)


def list_for_today(p):
    p.rect((0, 0, 47, 47), ORG); p.rrect((6, 3, 37, 45), 2, YEL); p.rect((6, 3, 37, 9), RED); [p.rect((x, 1, x + 1, 6), INK) for x in (11, 17, 23, 29)]
    for i, (w, c) in enumerate(((18, 1), (14, 1), (20, 0), (12, 0))):
        y = 14 + i * 8; p.rect((9, y, 14, y + 5), WHT); p.rect((17, y + 1, 17 + w - 2, y + 2), INK); p.rect((17, y + 4, 17 + w - 7, y + 4), INK)
        if c: p.line([(10, y + 2), (12, y + 4), (15, y - 1)], GRN, 2)
    p.line([(45, 22), (36, 38)], BLUE, 4); p.poly([(34, 37), (38, 39), (34, 43)], WHT); p.rrect((39, 27, 47, 41), 3, SKIN); p.circle(44, 7, 5, WHT); p.circle(44, 7, 3, DBRN)


BACK = {'rooster-call': PINK, 'rooftop-sunrise': PINK, 'brushing-teeth': TEAL, 'morning-shower': LBLUE, 'making-the-bed': TAN, 'first-coffee': ORG, 'squeezing-oranges': SKY,
        'toast-pops-up': TEAL, 'soft-boiled-egg': SKY, 'packing-lunch': LGRN, 'tying-laces': SKY, 'locking-the-door': DGRN, 'morning-dog-walk': SKY, 'watering-the-pots': CREAM,
        'morning-run': SKY, 'morning-headlines': SKY, 'taking-vitamins': YEL, 'ironing-the-shirt': ORG, 'knotting-the-tie': WHT, 'blow-drying': SKY, 'sun-salutation': CORAL,
        'dew-on-the-web': TEAL, 'bowl-of-cereal': YEL, 'catching-the-bus': SKY, 'icy-windscreen': SKY, 'list-for-today': ORG}

if __name__ == '__main__': run(NAMES, BACK, globals(), 'morning')

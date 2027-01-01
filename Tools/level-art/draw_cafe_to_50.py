"""Draws the twenty-six pictures that bring the Cafe theme to fifty levels (LevelSources/cafe), one pixel per cube.

Behind the counter and on it: the espresso machine, the grinder and the tamper, the drinks that were missing, what is eaten
with them, and the places to sit. All of them are this project's own drawings (no outside artwork, no brand or logo; the
people are nobody in particular); the theme places them by measured difficulty.

    python3 Tools/level-art/draw_cafe_to_50.py LevelSources/cafe

Needs Pillow.
"""
from fifty import *

P = 'caf-'
NAMES = {P + k: v for k, v in {
    'espresso-machine': 'Espresso Machine', 'coffee-grinder': 'Coffee Grinder', 'portafilter': 'Portafilter', 'tamper': 'Coffee Tamper', 'press-pot': 'Coffee in the Press',
    'iced-coffee': 'Iced Coffee', 'layered-latte': 'Layered Latte', 'rosetta': 'Rosetta in the Foam', 'croissant-plate': 'Croissant on a Plate', 'cheesecake': 'Slice of Cheesecake',
    'turkish-coffee': 'Turkish Coffee', 'siphon-brewer': 'Siphon Brewer', 'cold-drip': 'Cold Drip Tower', 'tea-infuser': 'Tea Infuser', 'loyalty-card': 'Loyalty Card',
    'laptop-corner': 'Laptop Corner', 'window-seat': 'Window Seat', 'cafe-terrace': 'Cafe Terrace', 'cafe-cat': 'Cafe Cat', 'cookie-jar': 'Cookie Jar',
    'pendant-lamps': 'Pendant Lamps', 'marshmallow-cocoa': 'Cocoa with Marshmallows', 'cinnamon-sticks': 'Cinnamon Sticks', 'berry-waffle': 'Berry Waffle',
    'takeaway-tray': 'Two to Take Away', 'affogato': 'Affogato'}.items()}


def counter(p, y=38, c=BRN, e=DBRN): p.rect((0, y, 47, 47), c); p.rect((0, y, 47, y + 1), e)


def espresso_machine(p):
    counter(p, 41); p.rect((4, 8, 43, 14), LGREY); p.rect((6, 14, 41, 24), RED); p.rect((4, 24, 43, 27), LGREY); p.rect((6, 27, 41, 37), INK); p.rect((3, 36, 44, 41), LGREY)
    p.circle(23, 18, 3, WHT); p.line([(23, 18), (25, 16)], INK, 1); p.spots(((10, 17), (14, 17), (31, 17), (35, 17)), YEL, 2, 2)
    for x in (14, 33): p.rect((x - 3, 27, x + 3, 29), GREY); p.rect((x + (3 if x > 20 else -8), 27, x + (8 if x > 20 else -3), 29), BRN); p.rect((x - 1, 30, x - 1, 32), DBRN); p.rect((x + 1, 30, x + 1, 32), DBRN); cup(p, x, 36, 6, 4, WHT)
    for x, c in ((10, WHT), (18, ORG), (26, WHT), (34, ORG)): p.rect((x - 2, 3, x + 3, 7), c)


def coffee_grinder(p):
    counter(p, 41); p.poly([(10, 2), (37, 2), (30, 17), (17, 17)], LBLUE); p.poly([(13, 7), (34, 7), (29, 16), (18, 16)], DBRN); p.spots(((16, 8), (21, 9), (27, 8), (23, 12), (29, 11), (19, 12)), BRN, 2, 2); p.rect((8, 1, 39, 3), INK)
    p.rrect((14, 17, 33, 41), 2, TEAL); p.rect((14, 21, 33, 22), WHT); p.circle(23, 27, 3, WHT); p.rect((23, 25, 24, 27), RED); p.rect((18, 32, 29, 40), INK); p.rect((21, 31, 26, 34), GREY); p.poly([(20, 41), (27, 41), (24, 36)], BRN)
    for x, y in ((5, 38), (40, 37), (44, 39)): p.ell((x - 3, y - 2, x + 2, y + 2), DBRN); p.line([(x - 2, y), (x + 1, y)], TAN, 1)


def portafilter(p):
    p.poly([(0, 47), (0, 35), (47, 23), (47, 47)], TEAL)
    p.circle(17, 20, 15, GREY); p.circle(17, 20, 13, LGREY); p.circle(17, 20, 11, DBRN); p.circle(17, 20, 11, DBRN); p.spots(((11, 14), (19, 12), (23, 18), (13, 21), (18, 25), (9, 20), (24, 24), (16, 17)), BRN, 2, 2)
    p.line([(28, 27), (33, 31)], GREY, 6); p.line([(33, 31), (46, 40)], INK, 8); p.line([(34, 29), (45, 37)], RED, 1); p.rect((1, 17, 4, 23), GREY)
    for x, y in ((38, 7), (43, 13), (35, 14)): p.ell((x - 3, y - 2, x + 3, y + 2), DBRN); p.line([(x - 2, y), (x + 2, y)], WHT, 1)


def tamper(p):
    counter(p, 40); p.ell((12, 32, 35, 41), INK); p.rect((12, 30, 35, 36), INK); p.ell((12, 25, 35, 34), BRN)
    p.ell((12, 23, 35, 30), GREY); p.rect((12, 20, 35, 26), LGREY); p.ell((12, 17, 35, 23), WHT); p.rect((20, 12, 27, 20), LGREY); p.ell((15, 1, 32, 14), RED); p.ell((18, 3, 24, 6), CORAL); p.rect((21, 11, 26, 13), GOLD)
    p.spots(((5, 42), (9, 45), (40, 43), (44, 45), (3, 45)), DBRN, 2, 1); steam(p, (4, 42), 30, 18, WHT)


def press_pot(p):
    counter(p, 41); p.rect((22, 1, 25, 11), GREY); p.circle(23, 3, 3, INK); p.rect((11, 10, 36, 14), LGREY); p.rect((13, 14, 34, 41), LBLUE); p.rect((14, 21, 33, 40), DBRN); p.rect((14, 19, 33, 21), TAN); p.rect((14, 27, 33, 28), LGREY); p.rect((23, 14, 24, 27), GREY)
    p.rect((11, 14, 13, 41), GREY); p.rect((34, 14, 36, 41), GREY); p.rect((11, 32, 36, 33), GREY); p.arc((32, 15, 44, 36), 270, 90, INK, 3); p.rect((16, 23, 16, 38), BRN); p.poly([(11, 11), (7, 9), (11, 15)], LGREY)
    cup(p, 4, 41, 8, 8, WHT, BRN)


def iced_coffee(p):
    counter(p, 41, TEAL, WHT); p.line([(28, 2), (23, 20)], RED, 3); p.poly([(11, 12), (36, 12), (33, 42), (14, 42)], LBLUE); p.poly([(13, 17), (34, 17), (32, 40), (15, 40)], BRN); p.rect((13, 17, 34, 20), TAN)
    for x, y in ((15, 19), (24, 18), (19, 26), (27, 27), (17, 33), (25, 35)): p.rrect((x, y, x + 6, y + 6), 1, WHT); p.rect((x + 1, y + 1, x + 2, y + 2), SKY)
    drop(p, 39, 30, 1, SKY); drop(p, 8, 27, 1, SKY); drop(p, 40, 20, 1, SKY)


def layered_latte(p):
    counter(p, 42); p.poly([(13, 7), (34, 7), (31, 37), (16, 37)], LBLUE); p.ell((15, 2, 32, 12), WHT); p.poly([(15, 11), (32, 11), (31, 18), (16, 18)], DBRN); p.rect((16, 18, 31, 22), BRN); p.rect((16, 23, 31, 27), TAN); p.rect((17, 28, 30, 35), WHT)
    p.rect((21, 37, 26, 40), LBLUE); p.ell((13, 39, 34, 44), LBLUE); p.arc((29, 13, 40, 29), 270, 90, LBLUE, 3); p.rect((18, 12, 18, 34), YEL); p.line([(20, 1), (15, 8)], GREY, 2); p.spots(((19, 5), (24, 4), (27, 7)), BRN, 2, 1)
    for x in (4, 8): p.rect((x - 2, 36, x + 1, 42), WHT)
    p.ell((37, 36, 46, 43), TAN)


def rosetta(p):
    p.circle(22, 24, 23, WHT); p.circle(22, 24, 20, LGREY); p.circle(22, 24, 18, WHT); p.circle(22, 24, 16, BRN); p.arc((6, 8, 38, 40), 0, 360, DBRN, 2)
    for i, y in enumerate((13, 18, 23, 28)): w = (5, 8, 9, 7)[i]; p.poly([(22 - w, y - 2), (22, y + 3), (22 + w, y - 2), (22 + w - 1, y + 1), (22, y + 6), (22 - w + 1, y + 1)], CREAM)
    p.line([(22, 10), (22, 38)], BRN, 1); p.poly([(20, 9), (22, 11), (25, 9), (22, 14)], CREAM); p.rrect((43, 19, 47, 29), 1, WHT)


def croissant_plate(p):
    counter(p, 36, TEAL, WHT); p.ell((2, 26, 45, 44), WHT); p.ell((7, 29, 40, 41), LBLUE)
    for x, y, r in ((9, 29, 4), (14, 23, 6), (23, 20, 8), (32, 23, 6), (38, 29, 4)): p.circle(x, y, r + 1, BRN); p.circle(x, y, r, GOLD)
    for a, b in (((13, 16), (16, 30)), ((20, 12), (19, 28)), ((27, 12), (28, 28)), ((34, 16), (31, 30))): p.line([a, b], BRN, 1)
    p.ell((15, 27, 32, 36), LBLUE); p.line([(21, 15), (22, 24)], YEL, 2); p.line([(13, 20), (13, 25)], YEL, 1); p.spots(((12, 38), (22, 39), (33, 37)), GOLD, 2, 1); steam(p, (16, 30), 9, 8, WHT)


def cheesecake(p):
    counter(p, 39); p.ell((2, 34, 45, 45), WHT); p.ell((6, 35, 41, 42), LGREY)
    p.poly([(5, 20), (40, 14), (40, 35), (5, 38)], YEL); p.poly([(5, 33), (40, 29), (40, 36), (5, 39)], BRN); p.poly([(5, 20), (28, 9), (40, 14)], RED); p.poly([(5, 20), (40, 14), (40, 17), (28, 19), (26, 24), (22, 19), (16, 21), (14, 26), (11, 21), (5, 22)], DRED)
    p.circle(25, 10, 4, BLUE); p.circle(31, 12, 3, BLUE); p.circle(24, 9, 1, WHT); leaf(p, 29, 8, 6, -6, GRN); p.line([(46, 4), (43, 30)], GREY, 2); p.rect((41, 26, 46, 31), GREY)


def turkish_coffee(p):
    counter(p, 39); p.ell((18, 33, 47, 44), WHT); p.ell((23, 35, 42, 41), BLUE); p.poly([(24, 24), (41, 24), (37, 38), (28, 38)], WHT); p.ell((24, 21, 41, 27), BLUE); p.ell((26, 22, 39, 26), DBRN); p.arc((38, 25, 46, 34), 270, 120, BLUE, 2); p.spots(((28, 30), (32, 32), (36, 30)), RED, 2, 2)
    p.poly([(4, 13), (17, 13), (15, 19), (19, 32), (2, 32), (6, 19)], ORG); p.ell((4, 10, 17, 16), RUST); p.rect((2, 29, 19, 32), RUST); p.line([(16, 15), (34, 5)], DBRN, 3); p.poly([(4, 12), (1, 10), (5, 17)], ORG); p.line([(8, 19), (7, 28)], YEL, 1)
    p.rect((6, 41, 11, 45), PINK); p.rect((6, 41, 11, 42), WHT); steam(p, (29, 36), 19, 11, WHT)


def siphon_brewer(p):
    counter(p, 41); p.rect((36, 4, 39, 42), DBRN); p.rect((28, 38, 44, 42), DBRN); p.rect((20, 20, 38, 22), GOLD)
    p.poly([(9, 3), (28, 3), (28, 17), (22, 20), (15, 20), (9, 17)], LBLUE); p.rect((10, 9, 27, 17), BRN); p.rect((10, 8, 27, 9), TAN); p.rect((7, 2, 30, 4), GREY); p.rect((17, 19, 20, 24), LBLUE); p.circle(18, 29, 8, LBLUE); p.chord((11, 22, 25, 36), 0, 180, BRN); p.line([(13, 26), (15, 23)], WHT, 1)
    p.rect((14, 39, 23, 42), GREY); p.poly([(18, 32), (22, 38), (15, 38)], ORG); p.poly([(18, 35), (20, 38), (17, 38)], YEL); p.spots(((13, 5), (21, 6)), WHT, 2, 1)


def cold_drip(p):
    counter(p, 42); p.rect((6, 2, 8, 42), BRN); p.rect((39, 2, 41, 42), BRN); p.rect((4, 1, 43, 3), BRN); p.rect((6, 17, 41, 18), BRN); p.rect((6, 29, 41, 30), BRN)
    p.ell((14, 4, 33, 17), LBLUE); p.rect((16, 9, 31, 14), SKY); p.spots(((17, 9), (22, 10), (27, 9)), WHT, 3, 3); p.rect((18, 19, 29, 28), LBLUE); p.rect((19, 21, 28, 27), DBRN); p.rect((23, 18, 24, 20), SKY)
    p.poly([(21, 31), (26, 31), (33, 42), (14, 42)], LBLUE); p.poly([(18, 37), (29, 37), (32, 41), (15, 41)], BRN); p.rect((23, 31, 24, 32), DBRN); p.rect((23, 34, 24, 35), DBRN); p.circle(11, 23, 1, GOLD); p.circle(36, 23, 1, GOLD); p.circle(11, 10, 1, GOLD); p.circle(36, 10, 1, GOLD)


def tea_infuser(p):
    counter(p, 40); p.poly([(7, 17), (36, 17), (32, 42), (11, 42)], LBLUE); p.poly([(9, 22), (34, 22), (31, 40), (12, 40)], ORG); p.arc((32, 20, 45, 35), 270, 90, LBLUE, 3)
    p.line([(21, 5), (21, 25)], GREY, 1); p.ell((15, 24, 28, 36), GREY); p.rect((15, 29, 28, 30), LGREY); p.spots(((18, 26), (23, 26), (18, 33), (23, 33), (20, 32)), DGREY, 2, 1); p.circle(21, 4, 2, RED); p.rect((21, 36, 22, 38), RUST)
    p.ell((36, 2, 44, 14), WHT); leaf(p, 37, 12, 6, -9, GRN); leaf(p, 4, 38, -1, -12, GRN); leaf(p, 4, 38, 4, -9, LGRN); p.line([(11, 24), (13, 36)], YEL, 1)


def loyalty_card(p):
    p.rrect((2, 8, 45, 40), 3, TEAL); p.rect((2, 13, 45, 14), WHT); p.rect((6, 10, 25, 11), WHT)
    for i in range(10):
        x, y = 8 + (i % 5) * 8, 22 + (i // 5) * 10; p.circle(x, y, 3, WHT)
        if i < 7: p.ell((x - 2, y - 3, x + 2, y + 3), DBRN); p.line([(x, y - 2), (x, y + 2)], TAN, 1)
        if i == 9: p.circle(x, y, 3, YEL); p.heart(x - 3, y - 2, RED)
    p.poly([(28, 47), (29, 41), (38, 38), (45, 43), (47, 47)], RED); p.rect((31, 36, 36, 42), RED)


def laptop_corner(p):
    counter(p, 37); p.poly([(5, 10), (32, 10), (32, 30), (5, 30)], INK); p.rect((7, 12, 30, 28), SKY); p.rect((9, 14, 18, 15), WHT); [p.rect((9, y, 20 - y % 4, y), WHT) for y in (18, 20, 22, 24)]; p.rect((22, 17, 28, 25), YEL); p.poly([(2, 36), (35, 36), (32, 30), (5, 30)], GREY); p.rect((8, 32, 29, 33), INK)
    cup(p, 40, 38, 10, 9, RED, DBRN, -1); steam(p, (39,), 26, 12, WHT); p.rect((36, 40, 46, 41), WHT); p.rrect((8, 40, 22, 45), 1, GRN); p.rect((10, 42, 20, 42), WHT); p.line([(26, 44), (34, 41)], YEL, 2); p.rect((38, 2, 46, 9), ORG)


def window_seat(p):
    p.rect((3, 2, 44, 29), WHT); p.rect((5, 4, 42, 27), SKY); p.rect((23, 2, 24, 29), WHT); p.rect((5, 20, 42, 27), GRN); tree(p, 12, 25, 16, DGRN, BRN); tree(p, 35, 24, 14, DGRN, BRN); [p.line([(x, 5), (x - 2, 10)], WHT, 1) for x in (20, 29, 40)]
    p.rect((0, 33, 47, 47), BRN); p.rect((0, 32, 47, 34), DBRN); p.rrect((2, 27, 16, 37), 3, RED); p.rrect((31, 27, 45, 37), 3, ORG); p.rect((18, 29, 30, 31), DBRN); p.rect((23, 31, 25, 46), DBRN); cup(p, 23, 28, 6, 5, WHT); p.rect((4, 40, 43, 41), DBRN)


def cafe_terrace(p):
    p.stripes((0, 0, 47, 10), 6, RED, WHT); [p.chord((x, 7, x + 5, 14), 0, 180, RED if (x // 6) % 2 == 0 else WHT) for x in range(0, 48, 6)]
    p.rect((6, 16, 22, 36), SKY); p.rect((13, 16, 14, 36), WHT); p.rect((28, 16, 40, 36), GRN); p.rect((30, 18, 38, 26), SKY); p.rect((36, 29, 37, 30), GOLD); tiles(p, (0, 37, 47, 47), 6, GREY, LGREY)
    p.ell((13, 31, 34, 34), WHT); p.rect((23, 34, 24, 44), INK); p.rect((19, 44, 28, 45), INK); p.rect((4, 26, 6, 45), INK); p.rect((4, 36, 12, 37), INK); p.rect((11, 37, 12, 45), INK); p.rect((41, 26, 43, 45), INK); p.rect((35, 36, 43, 37), INK); p.rect((35, 37, 36, 45), INK)
    p.rect((17, 28, 20, 31), ORG); p.rect((26, 28, 29, 31), ORG); p.circle(23, 27, 2, PINK)


def cafe_cat(p):
    counter(p, 39); p.ell((7, 14, 29, 42), ORG); p.circle(18, 13, 9, ORG); p.poly([(10, 11), (10, 1), (17, 6)], ORG); p.poly([(26, 11), (26, 1), (19, 6)], ORG); p.ell((12, 24, 24, 41), WHT); p.rect((14, 11, 15, 13), INK); p.rect((21, 11, 22, 13), INK); p.rect((17, 15, 19, 15), PINK); p.rect((15, 17, 21, 18), WHT)
    for y in (6, 8): p.rect((15, y, 21, y), BRN)
    [p.line([(25, y), (29, y + 1)], BRN, 1) for y in (24, 29, 34)]; p.tube([(27, 39), (34, 41), (33, 35)], ORG, 3); cup(p, 38, 39, 11, 10, TEAL, DBRN); steam(p, (37,), 27, 13, WHT); p.rect((11, 39, 16, 42), WHT); p.rect((20, 39, 25, 42), WHT)


def cookie_jar(p):
    counter(p, 42); p.rrect((8, 13, 37, 43), 6, LBLUE); p.rect((13, 9, 32, 14), LBLUE); p.ell((11, 5, 34, 12), RED); p.circle(22, 4, 3, RED); p.rect((11, 8, 34, 10), DRED)
    for x, y in ((15, 36), (24, 37), (31, 35), (18, 28), (28, 28), (14, 22), (23, 20), (32, 21)): p.circle(x, y, 4, TAN); p.spots(((x - 2, y - 2), (x + 1, y - 1), (x - 1, y + 1)), DBRN, 2, 1)
    p.line([(11, 18), (11, 34)], WHT, 1); p.circle(43, 39, 4, TAN); p.spots(((41, 37), (44, 39)), DBRN, 2, 1)


def pendant_lamps(p):
    p.rect((0, 0, 47, 3), DBRN); counter(p, 42)
    for x, l, c in ((9, 9, RED), (24, 15, TEAL), (39, 9, RED)):
        p.rect((x, 3, x, l), INK); p.poly([(x - 2, l + 4), (x + 2, l + 4), (x + 12, 42), (x - 12, 42)], YEL)
    for x, l, c in ((9, 9, RED), (24, 15, TEAL), (39, 9, RED)): p.chord((x - 7, l, x + 7, l + 14), 180, 360, c); p.rect((x - 2, l - 2, x + 2, l), GOLD); p.circle(x, l + 8, 2, WHT)
    cup(p, 24, 42, 8, 7, WHT, BRN); p.rect((4, 39, 14, 42), ORG); p.rect((6, 36, 12, 39), PINK); p.rect((34, 38, 43, 42), GRN)


def marshmallow_cocoa(p):
    counter(p, 41, RED, WHT); p.rrect((8, 16, 35, 43), 4, PURP); p.arc((31, 20, 46, 37), 270, 90, PURP, 4); p.ell((8, 11, 35, 21), LPURP); p.ell((10, 12, 33, 20), BRN)
    for x, y, c in ((11, 9, WHT), (19, 7, PINK), (26, 10, WHT), (16, 13, PINK), (23, 14, WHT)): p.rrect((x, y, x + 6, y + 5), 1, c)
    p.star(18, 26, YEL, 1); p.star(11, 32, YEL); p.star(25, 33, YEL); p.line([(33, 2), (28, 14)], WHT, 3); p.line([(33, 3), (32, 6)], RED, 3); p.line([(31, 8), (30, 11)], RED, 3)


def cinnamon_sticks(p):
    counter(p, 40, TEAL, WHT)
    for a, b in (((4, 13), (40, 6)), ((3, 21), (43, 15)), ((6, 29), (41, 25))): p.line([a, b], BRN, 7); p.line([(a[0], a[1] - 2), (b[0], b[1] - 2)], RUST, 2); p.circle(b[0] + 1, b[1], 3, DBRN); p.circle(b[0] + 1, b[1], 1, TAN)
    p.line([(19, 4), (23, 34)], RED, 3); p.bow(21, 19, 7, RED, WHT); p.art(5, 33, ('..#..', '#.#.#', '.###.', '#####', '.###.', '#.#.#', '..#..'), DBRN); p.art(38, 33, ('..#..', '#.#.#', '.###.', '#####', '.###.', '#.#.#', '..#..'), DBRN)


def berry_waffle(p):
    p.circle(23, 24, 23, WHT); p.circle(23, 24, 19, SKY); p.rrect((9, 10, 38, 39), 4, GOLD); [p.rect((x, 12, x + 1, 37), BRN) for x in (15, 21, 27, 33)]; [p.rect((11, y, 36, y + 1), BRN) for y in (16, 22, 28, 34)]
    p.circle(23, 22, 7, WHT); p.circle(19, 26, 4, WHT); p.circle(28, 26, 4, WHT)
    for x, y, c in ((18, 18, RED), (28, 18, RED), (23, 28, RED), (24, 20, PURP), (31, 25, PURP), (15, 25, PURP)): p.circle(x, y, 2, c); p.dot(x - 1, y - 1, WHT)
    leaf(p, 25, 15, 6, -4, GRN); p.tube([(12, 34), (17, 32), (22, 35), (32, 33)], DBRN, 1)


def takeaway_tray(p):
    counter(p, 41); p.rrect((3, 29, 44, 42), 3, TAN); p.rect((3, 33, 44, 34), BRN); p.rect((17, 36, 30, 42), BRN)
    for x, c, l in ((7, RED, WHT), (27, TEAL, WHT)):
        p.poly([(x, 9), (x + 14, 9), (x + 12, 30), (x + 2, 30)], WHT); p.poly([(x + 1, 15), (x + 13, 15), (x + 12, 25), (x + 2, 25)], c); p.rect((x - 1, 5, x + 15, 9), INK); p.rect((x + 2, 3, x + 12, 5), INK); p.ell((x + 5, 17, x + 9, 23), YEL); p.line([(x + 7, 18), (x + 7, 22)], c, 1)
    p.rect((23, 12, 23, 20), ORG); p.rect((21, 20, 26, 30), ORG)


def affogato(p):
    counter(p, 41, TEAL, WHT); p.poly([(7, 17), (34, 17), (29, 33), (12, 33)], LBLUE); p.poly([(10, 24), (31, 24), (28, 32), (13, 32)], BRN); p.rect((18, 33, 23, 39), LBLUE); p.ell((10, 37, 31, 43), LBLUE)
    p.circle(15, 15, 7, WHT); p.circle(26, 15, 7, YEL); p.poly([(10, 18), (31, 18), (28, 23), (24, 20), (20, 25), (16, 21), (13, 24)], DBRN); p.line([(40, 9), (24, 12)], DBRN, 2); p.poly([(34, 2), (46, 5), (44, 12), (35, 11)], WHT); p.rect((42, 4, 47, 8), WHT); p.spots(((13, 11), (23, 10)), GOLD, 2, 1)
    p.ell((36, 38, 42, 42), DBRN); p.ell((41, 42, 46, 45), DBRN)


WALL = '#f5e2cb'                                                           # the theme's pale latte
BACK = {k[len(P):]: WALL for k in NAMES} | {'rosetta': TAN}

if __name__ == '__main__': run(NAMES, BACK, globals(), 'cafe', P)

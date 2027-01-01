"""Draws the twenty-six pictures that bring the Little Troubles theme to fifty levels (LevelSources/little-troubles), one pixel per cube.

More of the day's small bad luck: a tangle, a dropped ice cream, the sock with no partner, gum underfoot, the umbrella turned
inside out, the button that came off and the balloon that got away. All of them are this project's own drawings (no outside
artwork, no brand; the people are nobody in particular); the theme places them by measured difficulty.

    python3 Tools/level-art/draw_little_troubles_to_50.py LevelSources/little-troubles

Needs Pillow.
"""
from fifty import *

NAMES = {'tangled-earphones': 'Tangled Earphones', 'dropped-ice-cream': 'Dropped Ice Cream', 'missing-sock': 'Missing Sock', 'gum-on-the-shoe': 'Gum on the Shoe',
         'inside-out-umbrella': 'Inside-Out Umbrella', 'cracked-phone': 'Cracked Phone', 'night-mosquito': 'Mosquito at Night', 'pigeon-surprise': 'Surprise from a Pigeon',
         'broken-heel': 'Broken Heel', 'empty-roll': 'Empty Toilet Roll', 'lost-button': 'Lost Button', 'shrunken-sweater': 'Shrunken Sweater', 'sauce-stain': 'Sauce on the Shirt',
         'snapped-pencil': 'Snapped Pencil', 'parking-ticket': 'Parking Ticket', 'stuck-lid': 'Lid That Will Not Open', 'overflowing-sink': 'Overflowing Sink', 'lost-balloon': 'Balloon That Got Away',
         'cat-on-the-keyboard': 'Cat on the Keyboard', 'wet-paint': 'Wet Paint', 'splinter': 'Splinter', 'fogged-glasses': 'Fogged Glasses', 'stuck-snack': 'Snack Stuck in the Machine',
         'keys-down-the-drain': 'Keys Down the Drain', 'melted-chocolate': 'Melted Chocolate', 'sunburn': 'Sunburn'}


def tangled_earphones(p):
    pts = [(23, 47), (23, 38), (10, 34), (8, 22), (20, 16), (33, 20), (37, 31), (26, 36), (14, 28), (17, 18), (30, 15), (39, 24), (32, 34), (19, 33), (12, 24), (25, 22), (35, 27)]
    p.line(pts, WHT, 2); p.line([(20, 16), (9, 9)], WHT, 2); p.line([(30, 15), (39, 9)], WHT, 2)
    for x, s in ((8, 1), (40, -1)): p.rrect((x - 3, 3, x + 3, 12), 3, RED); p.circle(x + s * 3, 6, 3, INK); p.circle(x + s * 3, 6, 1, GREY)
    p.rect((21, 41, 26, 47), INK); p.rect((22, 43, 25, 44), GOLD); p.txt(42, 38, '?', YEL); p.txt(3, 36, '!', YEL); p.ell((18, 21, 29, 30), TEAL); p.line([(18, 30), (29, 21)], WHT, 2); p.line([(19, 21), (28, 30)], WHT, 2)


def dropped_ice_cream(p):
    p.rect((0, 27, 47, 47), GREY); tiles(p, (0, 27, 47, 47), 10, GREY, LGREY)
    p.poly([(16, 20), (31, 20), (24, 2)], GOLD); [p.line([(19 + k * 4, 20), (22 + k * 2, 8)], BRN, 1) for k in (0, 1, 2)]; p.line([(18, 15), (29, 15)], BRN, 1); p.rect((15, 19, 32, 22), TAN)
    p.ell((6, 32, 41, 43), PINK); p.ell((2, 36, 14, 42), PINK); p.ell((34, 37, 46, 44), PINK); p.circle(23, 29, 9, PINK); p.ell((17, 23, 23, 27), WHT); [p.rect((x, y, x + 2, y), c) for x, y, c in ((16, 30, RED), (25, 27, YEL), (28, 33, TEAL), (20, 35, YEL), (11, 38, RED), (34, 39, TEAL))]
    p.circle(42, 10, 5, SKIN); p.rect((40, 8, 40, 9), INK); p.rect((44, 8, 44, 9), INK); p.arc((39, 11, 45, 16), 190, 350, RED, 1); p.rect((38, 15, 46, 26), BLUE); p.chord((37, 4, 47, 12), 180, 360, BRN); drop(p, 38, 13, 0, WHT)


def missing_sock(p):
    p.rect((0, 6, 47, 7), WHT); p.rect((0, 40, 47, 47), LGRN)
    p.poly([(6, 8), (19, 8), (19, 24), (26, 29), (26, 36), (14, 36), (6, 29)], RED); [p.rect((6, y, 19, y + 2), WHT) for y in (13, 19)]; p.ell((19, 28, 28, 37), YEL); p.rect((6, 8, 19, 10), YEL); p.circle(9, 31, 3, YEL); p.rect((9, 3, 11, 10), BRN)
    for (x, y) in ((30, 8), (34, 8), (38, 8), (42, 8), (43, 12), (43, 16), (43, 20), (30, 12), (30, 16), (30, 20), (30, 24), (45, 24), (47, 28), (32, 30), (36, 34), (41, 35), (46, 33)): p.rect((x, y, x + 1, y + 1), NAVY)
    p.txt(34, 15, '?', NAVY, 2); p.rect((36, 3, 38, 10), BRN); p.daisy(5, 43, WHT, YEL); p.daisy(40, 44, WHT, YEL)


def gum_on_the_shoe(p):
    tiles(p, (0, 34, 47, 47), 9, LGREY, GREY); p.rect((8, 0, 20, 8), NAVY); p.poly([(7, 7), (22, 7), (28, 14), (42, 17), (44, 24), (6, 24)], BRN); p.rect((5, 23, 45, 27), DBRN); [p.line([(24 + k * 4, 11 + k), (28 + k * 4, 9 + k)], YEL, 1) for k in range(3)]; p.rect((7, 7, 21, 9), TAN)
    for x, w in ((14, 2), (21, 3), (29, 2), (35, 1)): p.poly([(x - w - 1, 27), (x + w + 1, 27), (x, 34), (x + w + 2, 41), (x - w - 2, 41), (x - 1, 34)], PINK)
    p.ell((6, 37, 42, 44), PINK); p.ell((11, 38, 20, 40), LPINK); p.txt(3, 28, '!', RED); p.txt(42, 29, '!', RED)


def inside_out_umbrella(p):
    cloud(p, 9, 10, GREY); cloud(p, 40, 8, GREY); [p.line([(x, y), (x - 4, y + 5)], SKY, 1) for x, y in ((6, 15), (12, 22), (4, 29), (44, 13), (46, 24), (42, 33), (10, 37), (30, 6))]
    p.poly([(7, 11), (23, 29), (40, 11), (34, 15), (29, 10), (23, 16), (18, 10), (13, 15)], RED); p.poly([(13, 15), (23, 29), (18, 10)], YEL); p.poly([(34, 15), (23, 29), (29, 10)], YEL); [p.line([(23, 28), q], INK, 1) for q in ((7, 11), (18, 10), (29, 10), (40, 11))]
    p.rect((23, 27, 24, 42), INK); p.arc((23, 38, 31, 46), 0, 180, INK, 2); p.rrect((19, 34, 28, 40), 2, SKIN); p.rect((0, 35, 19, 39), BLUE); [p.line([(a, b), (a + 9, b)], WHT, 1) for a, b in ((30, 28), (33, 32), (2, 42))]


def cracked_phone(p):
    p.rect((0, 0, 47, 47), ORG); p.rrect((10, 1, 37, 46), 4, INK); p.rect((12, 5, 35, 41), SKY); p.circle(24, 43, 1, GREY); p.rect((20, 3, 27, 3), GREY); p.txt(15, 9, '9:41', WHT); [p.rrect((x, y, x + 5, y + 5), 1, c) for x, y, c in ((14, 30, GRN), (21, 30, RED), (28, 30, YEL), (14, 37, PURP))]
    for q in ((12, 13), (17, 41), (33, 41), (35, 12), (26, 5), (12, 27), (35, 28)): p.line([(25, 22), ((25 + q[0]) // 2 + 2, (22 + q[1]) // 2 - 1), q], WHT, 1)
    p.line([(20, 18), (27, 15), (31, 21), (28, 28), (20, 27), (20, 18)], WHT, 1); p.rect((24, 21, 26, 23), INK); p.sparks(((5, 8), (42, 14), (4, 30), (43, 36)), YEL)


def night_mosquito(p):
    p.circle(40, 7, 5, YEL); p.circle(37, 5, 4, NAVY); p.sparks(((5, 5), (17, 9), (44, 20)), YEL); p.rect((0, 39, 47, 47), PURP); p.rrect((1, 27, 24, 41), 4, WHT); p.circle(14, 29, 8, SKIN); p.chord((5, 19, 21, 35), 160, 320, BRN); p.rect((10, 29, 12, 30), INK); p.rect((17, 29, 19, 30), INK); p.rect((11, 34, 17, 34), RED); p.circle(20, 25, 2, RED); p.rect((0, 38, 30, 47), BLUE); p.rect((0, 38, 30, 40), LBLUE)
    p.poly([(36, 22), (41, 11), (45, 14), (39, 23)], LBLUE); p.poly([(34, 22), (33, 12), (37, 11), (37, 22)], LBLUE); p.line([(33, 23), (44, 26)], GREY, 3); p.circle(32, 22, 2, GREY); p.dot(31, 22, RED); p.line([(30, 23), (24, 26)], WHT, 1)   # its sting out
    [p.line([(x, 24), (x + 3, 28), (x + 1, 34)], GREY, 1) for x in (34, 38, 42)]; p.txt(17, 13, 'Z', WHT); p.txt(22, 8, 'Z', WHT); p.txt(27, 3, 'Z', WHT)


def pigeon_surprise(p):
    p.rect((0, 9, 47, 10), DBRN); p.ell((26, 1, 42, 10), GREY); p.circle(27, 3, 3, TEAL); p.poly([(25, 3), (21, 4), (25, 5)], ORG); p.poly([(40, 5), (47, 2), (47, 7)], DGREY); p.dot(27, 2, INK); p.rect((32, 9, 33, 11), ORG); p.rect((36, 9, 37, 11), ORG); p.ell((31, 3, 40, 8), DGREY)
    p.rect((38, 13, 39, 15), WHT); p.rect((38, 18, 39, 21), WHT); p.rrect((5, 33, 42, 50), 6, RED); p.circle(23, 26, 10, SKIN); p.chord((12, 15, 34, 34), 180, 360, BRN); p.circle(34, 36, 3, WHT); p.rect((33, 38, 34, 43), WHT); p.rect((36, 37, 36, 41), WHT); p.rect((17, 25, 19, 27), INK); p.rect((27, 25, 29, 27), INK); p.arc((19, 30, 27, 37), 190, 350, DRED, 1); p.txt(4, 18, '!', YEL); p.rect((20, 36, 27, 38), SKIN)
    cloud(p, 9, 7, WHT)


def broken_heel(p):
    tiles(p, (0, 37, 47, 47), 8, LGREY, GREY); p.poly([(5, 12), (11, 10), (20, 22), (32, 30), (44, 33), (45, 37), (28, 37), (14, 29), (8, 25)], RED); p.poly([(11, 12), (17, 21), (26, 29), (20, 29), (11, 23), (8, 15)], DRED); p.rect((44, 36, 45, 37), INK); p.line([(28, 37), (45, 37)], INK, 1)
    p.poly([(6, 24), (12, 27), (11, 30), (6, 28)], RED); p.poly([(4, 42), (17, 39), (18, 41), (6, 45)], RED); p.rect((16, 38, 18, 41), INK); p.line([(3, 31), (6, 34)], YEL, 1); p.line([(10, 33), (10, 37)], YEL, 1); p.line([(15, 32), (13, 35)], YEL, 1); p.bow(36, 27, 4, WHT, YEL)
    p.rect((16, 0, 24, 8), SKIN); p.poly([(16, 8), (24, 8), (33, 22), (38, 27), (32, 29), (18, 18)], SKIN)


def empty_roll(p):
    tiles(p, (0, 0, 47, 47), 8, LBLUE, WHT); p.rect((7, 9, 40, 13), GREY); p.rect((7, 9, 10, 26), GREY); p.rect((37, 9, 40, 26), GREY); p.rect((8, 23, 39, 25), LGREY)
    p.rrect((13, 17, 34, 31), 2, TAN); p.ell((11, 17, 17, 31), BRN); p.ell((12, 19, 16, 29), DBRN); p.line([(20, 17), (24, 31)], BRN, 1); p.line([(27, 17), (31, 31)], BRN, 1); p.poly([(19, 31), (28, 31), (28, 38), (25, 36), (23, 39), (19, 37)], WHT); p.txt(22, 41, '?!', RED)
    p.circle(5, 42, 4, GRN); p.circle(43, 42, 4, GRN)


def lost_button(p):
    p.rect((0, 0, 47, 47), TEAL); p.rect((20, 0, 29, 47), DGRN); p.line([(24, 0), (24, 47)], GRN, 1); p.poly([(8, 0), (24, 12), (39, 0)], WHT)
    for y in (19, 41): p.circle(24, y, 4, YEL); p.circle(24, y, 3, GOLD); p.spots(((23, y - 1), (25, y - 1), (23, y + 1), (25, y + 1)), INK)
    p.line([(24, 29), (27, 31), (25, 34), (30, 36), (35, 33)], WHT, 1); p.line([(24, 30), (21, 33), (18, 31)], WHT, 1); p.circle(39, 38, 5, YEL); p.circle(39, 38, 4, GOLD); p.spots(((38, 37), (40, 37), (38, 39), (40, 39)), INK); [p.arc((33 - k, 32 - k, 45 + k, 44 + k), 20, 70, WHT, 1) for k in (1, 3)]; p.rect((4, 22, 15, 23), DGRN); p.rect((4, 22, 15, 34), GRN); p.rect((4, 22, 15, 23), DGRN)


def shrunken_sweater(p):
    p.rect((0, 42, 47, 47), LPURP); p.circle(23, 12, 8, TAN); p.chord((14, 2, 32, 20), 180, 360, INK); p.rect((19, 12, 20, 14), INK); p.rect((26, 12, 27, 14), INK); p.arc((19, 15, 27, 21), 190, 350, RED, 1); p.rect((15, 21, 31, 43), TAN); p.rect((22, 33, 24, 34), BRN)
    p.rrect((14, 20, 32, 30), 2, RED); [p.rect((x, 24, x + 1, 25), WHT) for x in range(15, 32, 4)]; p.rect((14, 29, 32, 30), WHT); p.tube([(14, 23), (9, 27)], RED, 4); p.tube([(32, 23), (37, 27)], RED, 4); p.tube([(8, 28), (4, 37)], TAN, 4); p.tube([(38, 28), (42, 37)], TAN, 4); p.rect((15, 40, 31, 47), BLUE); p.rect((20, 19, 26, 21), WHT)
    p.rrect((0, 2, 11, 14), 1, WHT); p.circle(5, 8, 4, BLUE); p.circle(5, 8, 2, LBLUE); p.txt(40, 4, '!', YEL); p.txt(36, 4, '!', YEL)


def sauce_stain(p):
    p.rect((0, 0, 47, 47), WHT); p.rect((16, 0, 31, 5), SKIN); p.poly([(8, 0), (17, 0), (23, 12), (14, 15)], LBLUE); p.poly([(39, 0), (30, 0), (24, 12), (33, 15)], LBLUE); p.rect((23, 12, 24, 47), LBLUE); [p.circle(24, y, 1, GREY) for y in (19, 29, 39)]; p.rect((0, 0, 4, 47), SKY); p.rect((43, 0, 47, 47), SKY)
    p.circle(13, 27, 6, RED); p.ell((8, 23, 20, 30), RED); p.rect((10, 30, 11, 38), RED); p.rect((15, 31, 16, 35), RED); p.circle(19, 20, 1, RED); p.circle(6, 35, 1, RED); p.ell((10, 24, 14, 27), CORAL); p.rect((31, 22, 40, 23), LBLUE); p.rect((31, 22, 40, 32), LGREY); p.rect((31, 22, 40, 23), GREY)
    p.line([(47, 46), (36, 38)], GREY, 2); [p.line([(36, 38 - k), (29, 35 - k)], GREY, 1) for k in (-2, 0, 2)]; p.line([(30, 35), (26, 40), (31, 43)], YEL, 2)


def snapped_pencil(p):
    p.rect((0, 0, 47, 47), TEAL); p.poly([(4, 12), (44, 8), (46, 44), (6, 46)], WHT); [p.line([(8, y), (42, y - 3)], SKY, 1) for y in (19, 25, 31, 37, 43)]; p.line([(9, 17), (14, 15), (18, 18), (23, 14)], INK, 1)
    p.line([(2, 2), (19, 20)], YEL, 5); p.line([(3, 1), (20, 18)], ORG, 1); p.rect((0, 0, 4, 4), PINK); p.poly([(17, 22), (22, 17), (24, 20), (21, 21), (22, 24)], TAN); p.line([(29, 27), (38, 35)], YEL, 5); p.poly([(27, 29), (31, 24), (28, 25), (26, 24), (26, 27)], TAN); p.poly([(36, 38), (41, 33), (44, 41)], TAN); p.poly([(41, 39), (43, 37), (45, 42)], INK)
    p.sparks(((27, 17), (21, 29)), RED); p.dots(((24, 24), (25, 22)), INK)


def parking_ticket(p):
    p.rect((0, 30, 47, 47), BLUE); p.poly([(5, 6), (42, 6), (47, 31), (0, 31)], INK); p.poly([(8, 9), (39, 9), (43, 28), (4, 28)], SKY); p.poly([(10, 11), (17, 11), (12, 24), (7, 24)], WHT); p.line([(8, 29), (36, 17)], GREY, 2); p.line([(20, 30), (44, 24)], INK, 1)
    p.poly([(19, 15), (34, 12), (38, 30), (23, 34)], YEL); p.line([(22, 18), (32, 16)], RED, 2); p.line([(23, 22), (34, 20)], INK, 1); p.line([(24, 25), (32, 23)], INK, 1); p.txt(26, 27, '$', RED); p.line([(8, 29), (36, 15)], INK, 2)
    p.rrect((3, 35, 12, 41), 1, WHT); p.rrect((35, 35, 44, 41), 1, WHT); p.rect((16, 37, 31, 41), NAVY); p.rect((18, 38, 29, 40), WHT); p.rect((0, 44, 47, 47), GREY); p.circle(43, 3, 2, RED)


def stuck_lid(p):
    p.rrect((11, 15, 36, 46), 5, LBLUE); p.rrect((13, 21, 34, 44), 4, RED); p.rect((11, 28, 36, 38), WHT); p.circle(23, 33, 4, CORAL); p.rect((22, 28, 25, 29), GRN); p.rrect((10, 7, 37, 16), 2, GOLD); [p.rect((x, 8, x, 15), BRN) for x in range(13, 36, 4)]
    p.tube([(-2, 4), (8, 6)], SKIN, 7); p.rrect((8, 2, 32, 11), 4, SKIN); [p.rect((x, 3, x, 10), TAN) for x in (16, 21, 26)]; p.rect((0, 0, 3, 9), PURP); p.tube([(49, 40), (40, 38)], SKIN, 7); p.rrect((33, 31, 41, 43), 3, SKIN); [p.rect((33, y, 39, y), TAN) for y in (34, 37, 40)]; p.rect((44, 35, 47, 46), PURP)
    p.arc((38, 2, 46, 14), 250, 70, RED, 2); p.poly([(40, 14), (46, 12), (44, 18)], RED); drop(p, 4, 20, 1, BLUE); drop(p, 7, 30, 1, BLUE); p.txt(2, 36, '!', RED)


def overflowing_sink(p):
    tiles(p, (0, 0, 47, 47), 8, LGRN, WHT); p.rect((21, 2, 26, 20), GREY); p.rect((10, 2, 26, 6), GREY); p.rect((10, 2, 14, 11), GREY); p.rect((28, 6, 34, 9), RED); p.rect((26, 7, 28, 8), GREY); p.rect((11, 12, 13, 22), BLUE)
    p.poly([(2, 19), (45, 19), (39, 36), (8, 36)], WHT); p.ell((3, 17, 44, 25), BLUE); p.ell((7, 18, 24, 22), SKY); p.rect((19, 36, 28, 47), WHT)
    for x, h in ((3, 24), (9, 20), (36, 22), (43, 24)): p.rrect((x - 1, 21, x + 2, 21 + h), 1, BLUE); p.rect((x, 23, x, 15 + h), SKY)
    p.rect((0, 42, 47, 47), BLUE); [p.rect((x, 44, x + 5, 44), WHT) for x in (4, 18, 33)]; p.ell((27, 12, 34, 19), YEL); p.poly([(34, 15), (38, 14), (34, 18)], ORG); p.dot(32, 14, INK)


def lost_balloon(p):
    p.rect((0, 38, 47, 47), LGRN); cloud(p, 10, 14, WHT); cloud(p, 41, 30, WHT); p.ell((25, 1, 40, 19), RED); p.ell((28, 4, 32, 9), PINK); p.poly([(31, 21), (35, 21), (33, 18)], RED); p.line([(33, 21), (30, 26), (34, 30), (31, 34)], WHT, 1)
    person(p, 12, 24, 4, SKIN, ORG, YEL, BLUE, 'pony', hands=((-1.5, 2.6), (2.6, -1.4)), shoes=RED); p.dot(10, 25, SKY); p.dot(14, 25, SKY); tree(p, 42, 42, 12, GRN, BRN)


def cat_on_the_keyboard(p):
    p.rect((0, 28, 47, 47), GOLD); p.rrect((8, 1, 39, 22), 2, INK); p.rect((10, 3, 37, 19), SKY); p.txt(12, 5, 'JJJKKK', WHT); p.txt(12, 12, '%#=?', WHT); p.rect((20, 22, 27, 28), INK); p.rrect((1, 33, 46, 46), 2, LGREY)
    for j in range(3): [p.rect((3 + i * 5, 35 + j * 4, 6 + i * 5, 37 + j * 4), WHT) for i in range(9)]
    p.ell((9, 24, 37, 41), DGREY); p.circle(13, 24, 7, DGREY); p.poly([(7, 22), (7, 14), (12, 18)], DGREY); p.poly([(19, 22), (19, 14), (14, 18)], DGREY); p.rect((10, 23, 11, 24), YEL); p.rect((15, 23, 16, 24), YEL); p.rect((12, 26, 14, 26), PINK); p.tube([(35, 36), (43, 32), (44, 25)], DGREY, 3); p.ell((10, 36, 17, 41), WHT); [p.line([(x, 25), (x + 1, 30)], INK, 1) for x in (22, 27, 32)]


def wet_paint(p):
    p.rect((0, 0, 47, 24), SKY); tree(p, 40, 25, 20, GRN, BRN); p.rect((0, 24, 47, 47), LGRN); [p.rect((2, y, 45, y + 4), TEAL) for y in (13, 20, 30)]; p.rect((5, 11, 8, 44), INK); p.rect((39, 11, 42, 44), INK); [p.rect((2, y, 45, y + 4), TEAL) for y in (13, 20, 30)]
    p.poly([(13, 8), (34, 6), (35, 23), (14, 25)], WHT); p.txt(17, 9, 'WET', RED); p.txt(15, 16, 'PAINT', RED); [p.rect((x, 35, x, 35 + h), TEAL) for x, h in ((12, 3), (18, 6), (26, 2), (33, 5))]
    p.rrect((16, 27, 20, 33), 1, SKIN); [p.rect((16 + k * 2, 25, 16 + k * 2, 28), SKIN) for k in range(3)]; p.rect((0, 40, 8, 47), GREY); p.rect((0, 39, 8, 41), TEAL)


def splinter(p):
    p.poly([(0, 47), (0, 30), (12, 24), (17, 8), (24, 2), (32, 5), (34, 14), (28, 34), (18, 47)], SKIN); p.ell((18, 2, 33, 20), SKIN); p.ell((20, 7, 31, 19), CREAM); [p.arc((21 + k, 8 + k, 30 - k, 18 - k), 160, 20, TAN, 1) for k in (0, 2)]; p.circle(26, 14, 3, RED); p.line([(26, 14), (35, 7)], DBRN, 2); p.line([(18, 27), (26, 30)], TAN, 1)
    p.line([(47, 2), (36, 7)], LGREY, 2); p.line([(47, 9), (36, 8)], LGREY, 2); p.rrect((43, 0, 47, 12), 1, SKIN); p.rect((0, 42, 20, 47), ORG); p.rrect((31, 31, 46, 38), 2, PINK); p.rect((36, 31, 41, 38), WHT); p.dots(((37, 33), (39, 35), (37, 36), (40, 33)), PINK); p.sparks(((10, 8), (40, 22), (38, 44)), YEL)


def fogged_glasses(p):
    p.rect((0, 38, 47, 47), BRN); p.circle(23, 18, 16, SKIN); p.chord((6, 0, 40, 34), 185, 355, INK); [p.circle(x, 15, 6, INK) for x in (16, 31)]; [p.circle(x, 15, 5, WHT) for x in (16, 31)]; [p.circle(x, 15, 4, LGREY) for x in (16, 31)]; [p.line([(x - 2, 17), (x + 2, 13)], WHT, 1) for x in (16, 31)]; p.rect((21, 14, 26, 15), INK); p.rect((20, 27, 27, 28), RED)
    p.rrect((15, 32, 32, 46), 3, TEAL); p.rect((15, 32, 32, 34), WHT); p.arc((30, 34, 38, 43), 270, 90, TEAL, 2); p.rect((12, 36, 15, 42), SKIN); steam(p, (18, 23, 28), 31, 8, WHT); p.rect((4, 31, 10, 45), RED); p.rect((37, 42, 47, 47), RED)


def stuck_snack(p):
    p.rect((0, 0, 47, 47), RED); p.rect((4, 2, 35, 35), INK); p.rect((6, 4, 33, 33), LBLUE); p.rect((6, 14, 33, 15), GREY); [p.rect((x, 6, x + 7, 13), c) for x, c in ((7, GRN), (16, YEL), (25, GRN))]
    p.poly([(13, 19), (22, 14), (29, 27), (20, 32)], ORG); p.poly([(16, 21), (22, 18), (24, 22), (18, 25)], WHT); p.rect((4, 38, 35, 45), INK); p.rect((38, 4, 44, 12), YEL); p.rect((40, 20, 42, 28), INK); p.rect((38, 33, 44, 43), YEL); p.rect((40, 35, 42, 38), RED); p.rect((40, 40, 42, 41), RED)   # hung up on its spring


def keys_down_the_drain(p):
    bricks(p, (0, 0, 47, 47), LGREY, GREY, 12, 8); p.rrect((3, 17, 44, 44), 2, DGREY); p.rect((6, 20, 41, 41), INK); p.ell((10, 30, 30, 39), BLUE); ring(p, 18, 30, 4, YEL, 2); p.line([(21, 32), (30, 37)], GOLD, 2); p.rect((27, 36, 28, 39), GOLD); p.line([(17, 34), (14, 39)], GOLD, 2)
    for x in range(10, 41, 7): p.rect((x, 18, x + 1, 43), GREY)
    p.tube([(33, -2), (26, 8)], SKIN, 7); p.rect((27, 0, 40, 4), RED); [p.line([(24 + k * 3, 9), (21 + k * 3, 15)], SKIN, 2) for k in range(3)]; p.txt(6, 5, '!', RED); p.txt(11, 5, '!', RED)


def melted_chocolate(p):
    p.rect((0, 30, 47, 47), BLUE); p.rect((0, 30, 47, 31), SKY); sun(p, 40, 7, 5, YEL, ORG, 8, 3); p.poly([(10, 4), (27, 2), (31, 22), (9, 26)], DBRN)
    for i in range(3):
        for j in range(3): p.rect((12 + i * 5 + j // 2, 6 + j * 6, 15 + i * 5 + j // 2, 9 + j * 6), BRN)
    p.poly([(7, 20), (33, 17), (36, 36), (30, 35), (27, 43), (22, 36), (17, 38), (14, 45), (10, 36), (6, 34)], DBRN); p.poly([(8, 20), (32, 17), (34, 28), (7, 31)], RED); p.line([(10, 25), (31, 22)], YEL, 2); p.ell((8, 42, 30, 47), DBRN); p.rect((11, 32, 12, 38), BRN); p.rect((28, 32, 29, 37), BRN); arm(p, 37, 26, 'r', SKIN, PINK, 7, l=6)


def sunburn(p):
    sun(p, 7, 7, 6, YEL, ORG, 8, 3); p.rect((0, 30, 47, 38), BLUE); p.rect((0, 37, 47, 47), GOLD); [p.rect((x, 33, x + 4, 33), WHT) for x in (3, 38)]; p.rrect((10, 32, 37, 50), 5, CORAL); p.rect((15, 32, 17, 47), CREAM); p.rect((30, 32, 32, 47), CREAM); p.rect((20, 28, 27, 34), CORAL); p.circle(23, 19, 11, CORAL); p.chord((12, 6, 34, 26), 180, 360, BRN); p.rect((13, 17, 21, 21), CREAM); p.rect((26, 17, 34, 21), CREAM); p.rect((21, 18, 26, 19), CREAM)
    p.rect((17, 18, 18, 20), INK); p.rect((29, 18, 30, 20), INK); p.arc((19, 24, 27, 31), 190, 350, DRED, 1); [p.line([(x, 8), (x + 2, 5), (x, 2)], RED, 1) for x in (38, 42)]; p.rrect((40, 32, 46, 44), 1, WHT); p.rect((41, 29, 45, 32), ORG); p.circle(43, 38, 2, ORG)


BACK = {'tangled-earphones': TEAL, 'dropped-ice-cream': SKY, 'missing-sock': SKY, 'gum-on-the-shoe': SKY, 'inside-out-umbrella': NAVY, 'cracked-phone': ORG, 'night-mosquito': NAVY,
        'pigeon-surprise': SKY, 'broken-heel': TEAL, 'empty-roll': LBLUE, 'lost-button': TEAL, 'shrunken-sweater': TEAL, 'sauce-stain': WHT, 'snapped-pencil': TEAL, 'parking-ticket': LGRN,
        'stuck-lid': YEL, 'overflowing-sink': LGRN, 'lost-balloon': SKY, 'cat-on-the-keyboard': TEAL, 'wet-paint': SKY, 'splinter': TEAL, 'fogged-glasses': ORG, 'stuck-snack': TEAL,
        'keys-down-the-drain': LGREY, 'melted-chocolate': LBLUE, 'sunburn': LBLUE}

if __name__ == '__main__': run(NAMES, BACK, globals(), 'little-troubles')

"""Draws the twenty-six pictures that bring the Hobbies theme to fifty levels (LevelSources/hobbies), one pixel per cube.

More of what is done for the joy of it: candles and soap, clay, wood and thread, a small railway, a ship in its bottle, card
tricks, juggling, the metal detector and the drone. All of them are this project's own drawings (no outside artwork, no brand
or character; the people are nobody in particular); the theme places them by measured difficulty.

    python3 Tools/level-art/draw_hobbies_to_50.py LevelSources/hobbies

Needs Pillow.
"""
from fifty import *

NAMES = {'candle-making': 'Candle Making', 'soap-making': 'Soap Making', 'whittling': 'Whittling', 'throwing-clay': 'Throwing Clay', 'table-loom': 'Table Loom',
         'metal-detecting': 'Metal Detecting', 'hobby-beekeeping': 'Keeping Bees', 'bonsai-trimming': 'Trimming a Bonsai', 'kite-making': 'Kite Making',
         'model-railway': 'Model Railway', 'ship-in-a-bottle': 'Building a Bottle Ship', 'brush-lettering': 'Brush Lettering', 'watercolor-painting': 'Watercolor Painting',
         'card-tricks': 'Card Tricks', 'juggling-balls': 'Juggling', 'yo-yo-tricks': 'Yo-Yo Tricks', 'drone-flying': 'Drone Flying', 'fossil-hunting': 'Fossil Hunting',
         'pressed-flowers': 'Pressed Flowers', 'patchwork-quilt': 'Patchwork Quilt', 'mosaic-making': 'Mosaic Making', 'tie-dye': 'Tie-Dye', 'record-collecting': 'Record Collecting',
         'fly-tying': 'Fly Tying', 'dollhouse-rooms': 'Furnishing a Dollhouse', 'string-art': 'String Art'}


def table(p, y, c=BRN, e=GOLD): p.rect((0, y, 47, 47), c); p.rect((0, y, 47, y + 1), e)


def candle_making(p):
    table(p, 36); p.poly([(20, 3), (42, 3), (39, 17), (23, 17)], GREY); p.rect((18, 2, 44, 4), LGREY); p.poly([(20, 4), (14, 7), (22, 11)], GREY); p.rect((43, 6, 47, 8), INK)   # a jug of melted wax
    p.poly([(14, 7), (17, 6), (17, 24), (14, 24)], YEL)
    for x, c, d in ((6, PINK, 0), (20, TEAL, 1), (34, LPURP, 1)):
        p.rrect((x, 22, x + 12, 41), 2, LBLUE); p.rect((x + 1, 25 if d else 31, x + 11, 40), c if d else YEL); p.rect((x + 6, 17 if d else 20, x + 6, 27 if d else 32), WHT); p.line([(x + 1, 20), (x + 11, 20)], TAN, 2)
    p.ell((1, 41, 10, 46), RED); p.ell((37, 42, 46, 46), GRN)


def soap_making(p):
    table(p, 38, TEAL, WHT); p.rect((3, 20, 44, 40), TAN); p.rect((5, 22, 42, 38), BRN)   # a mould and the bars cut from it
    for i, c in enumerate((PINK, LGRN, LPURP, YEL)): x = 6 + i * 9; p.rrect((x, 23, x + 8, 37), 1, c); p.line([(x + 1, 28), (x + 4, 26), (x + 7, 29)], WHT, 2); p.line([(x + 1, 33), (x + 4, 31), (x + 7, 34)], WHT, 2)
    bottle(p, 8, 17, 9, 16, PURP, GOLD, WHT); bottle(p, 20, 17, 9, 14, GRN, GOLD, WHT); leaf(p, 30, 18, 3, -14, GRN); leaf(p, 33, 18, 9, -10, GRN); [p.circle(31 + i * 2, 5 + i * 3, 1, PURP) for i in range(4)]
    for x, y, r in ((44, 6, 3), (38, 3, 2), (45, 14, 2)): p.circle(x, y, r, WHT)
    p.rect((3, 42, 44, 43), WHT)


def whittling(p):
    table(p, 40, DGRN, GRN); p.rrect((8, 10, 21, 42), 4, TAN); p.ell((6, 4, 23, 20), TAN); p.ell((1, 1, 10, 11), TAN); p.ell((18, 1, 27, 11), TAN); p.ell((3, 3, 8, 9), BRN); p.ell((20, 3, 25, 9), BRN)   # a wooden bear
    p.rect((10, 11, 11, 13), INK); p.rect((18, 11, 19, 13), INK); p.ell((12, 13, 17, 18), CREAM); p.rect((14, 14, 15, 15), INK); p.line([(10, 26), (13, 34)], BRN, 2); p.line([(19, 26), (16, 34)], BRN, 2); p.rect((8, 39, 21, 42), BRN)
    p.poly([(21, 24), (33, 20), (34, 25), (24, 29)], LGREY); p.tube([(33, 23), (47, 20)], RED, 5); p.rrect((35, 15, 47, 28), 4, SKIN); [p.rect((36, y, 45, y), TAN) for y in (18, 21, 24)]
    for x, y in ((28, 34), (34, 37), (4, 36), (40, 35), (25, 39)): p.arc((x - 3, y - 2, x + 3, y + 3), 180, 60, GOLD, 2)


def throwing_clay(p):
    p.rect((0, 0, 47, 8), TEAL); p.rect((0, 8, 47, 9), WHT); [bottle(p, x, 8, 7, 9, c, c) for x, c in ((8, CORAL), (23, GOLD), (38, CORAL))]
    p.ell((2, 33, 45, 46), GREY); p.ell((5, 33, 42, 42), LGREY); p.ell((12, 33, 35, 40), BRN); p.poly([(12, 36), (35, 36), (38, 22), (32, 14), (15, 14), (9, 22)], CORAL); p.ell((15, 11, 32, 18), RUST); p.ell((18, 12, 29, 17), DBRN)
    for y in (20, 25, 30): p.line([(12, y), (23, y + 2), (35, y)], RUST, 1)
    p.tube([(0, 34), (7, 27), (12, 22)], SKIN, 6); p.tube([(47, 34), (40, 27), (35, 22)], SKIN, 6); p.rect((0, 33, 3, 39), BLUE); p.rect((44, 33, 47, 39), BLUE); p.spots(((6, 29), (41, 30), (9, 25)), CORAL, 2, 1)


def table_loom(p):
    table(p, 43); p.rect((2, 2, 6, 44), BRN); p.rect((41, 2, 45, 44), BRN); p.rect((1, 3, 46, 7), GOLD); p.rect((1, 39, 46, 43), GOLD)
    for x in range(9, 40, 3): p.rect((x, 7, x, 39), WHT)
    for i, c in enumerate((RED, YEL, TEAL, RED, PURP, YEL)): p.rect((8, 36 - i * 3, 39, 38 - i * 3), c); [p.rect((x + (i % 2) * 3, 37 - i * 3, x + (i % 2) * 3, 37 - i * 3), WHT) for x in range(9, 37, 6)]
    p.poly([(4, 17), (12, 14), (36, 14), (44, 17), (36, 20), (12, 20)], ORG); p.rect((16, 16, 32, 18), TEAL); p.line([(40, 18), (39, 23)], TEAL, 1)


def metal_detecting(p):
    sun(p, 40, 7, 5, YEL, ORG, 8, 3); p.rect((0, 20, 47, 26), BLUE); waves(p, ((3, 22), (20, 24), (36, 22)), WHT)
    p.rect((0, 27, 47, 47), GOLD); p.ell((21, 35, 41, 43), INK); p.ell((24, 36, 38, 41), GOLD); p.line([(31, 38), (15, 15)], GREY, 2); p.rect((9, 14, 19, 17), INK); p.rrect((8, 7, 16, 13), 1, RED); p.rect((10, 9, 14, 11), LGRN)
    p.tube([(0, 24), (8, 20), (15, 18)], SKIN, 4); p.rect((0, 20, 4, 28), GRN); p.circle(31, 46, 4, YEL); p.circle(31, 46, 2, ORG)
    for r in (3, 6): p.arc((31 - 10 - r, 30 - r, 31 + 10 + r, 44 + r), 210, 330, WHT, 1)
    p.spots(((4, 33), (12, 38), (7, 43), (44, 31), (16, 45)), TAN, 2, 1)


def hobby_beekeeping(p):
    p.rect((0, 34, 47, 47), GRN); p.rect((0, 34, 47, 35), LGRN); p.daisy(4, 40, WHT, YEL); p.daisy(20, 43, PINK, YEL)
    for i, c in enumerate((YEL, WHT, YEL)): p.rect((25, 18 + i * 8, 44, 25 + i * 8), c); p.rect((25, 25 + i * 8, 44, 25 + i * 8), ORG); p.rect((32, 21 + i * 8, 37, 22 + i * 8), BRN)
    p.rect((23, 14, 46, 18), BRN); p.rect((27, 42, 29, 46), BRN); p.rect((40, 42, 42, 46), BRN)
    p.ell((2, 6, 21, 11), TAN); p.ell((6, 1, 17, 10), TAN); p.rect((5, 10, 18, 21), LGREY); head(p, 11, 14, 4, SKIN, BRN); p.rrect((3, 21, 19, 42), 3, WHT); p.rect((10, 23, 11, 40), GREY); p.tube([(17, 25), (24, 30)], WHT, 4); p.circle(25, 30, 1, SKIN)
    for x, y in ((28, 7), (38, 9), (43, 3), (22, 24)): p.rect((x, y, x + 2, y + 1), YEL); p.dot(x + 1, y, INK); p.dot(x + 1, y + 1, INK); p.rect((x, y - 1, x + 2, y - 1), WHT)


def bonsai_trimming(p):
    table(p, 41); p.poly([(8, 33), (35, 33), (32, 42), (11, 42)], BLUE); p.rect((7, 31, 36, 34), NAVY); p.ell((11, 28, 32, 34), LGRN)
    p.tube([(22, 31), (18, 25), (23, 19), (19, 12)], BRN, 4); p.tube([(22, 21), (31, 18)], BRN, 3); p.tube([(18, 25), (11, 23)], BRN, 3)
    for x, y, w in ((19, 9, 11), (33, 17, 8), (10, 21, 8)): p.ell((x - w, y - 4, x + w, y + 3), DGRN); p.ell((x - w + 2, y - 4, x + w - 3, y), GRN)
    p.line([(47, 34), (37, 24)], LGREY, 2); p.line([(47, 24), (38, 29)], LGREY, 2); ring(p, 46, 36, 3, RED, 2); ring(p, 46, 22, 3, RED, 2); p.spots(((29, 27), (34, 29), (27, 24)), GRN, 2, 1)


def kite_making(p):
    table(p, 0, TAN, BRN); p.poly([(20, 2), (36, 17), (20, 38), (4, 17)], RED); p.poly([(20, 2), (36, 17), (20, 17)], YEL); p.poly([(20, 17), (36, 17), (20, 38)], BLUE); p.poly([(20, 17), (4, 17), (20, 38)], GRN)
    p.rect((20, 2, 21, 38), BRN); p.rect((4, 17, 36, 18), BRN); p.tube([(20, 38), (25, 43), (33, 41), (40, 45)], WHT, 1)
    for x, y, c in ((25, 43, PINK), (33, 41, YEL), (40, 45, BLUE)): p.poly([(x - 3, y - 2), (x, y), (x - 3, y + 2)], c); p.poly([(x + 3, y - 2), (x, y), (x + 3, y + 2)], c)
    p.rrect((37, 3, 45, 12), 1, WHT); p.rect((39, 1, 43, 14), ORG); [p.rect((39, y, 43, y), WHT) for y in (4, 7, 10)]; p.rect((3, 32, 10, 45), GREY); p.rect((4, 30, 9, 32), RED); p.rect((4, 36, 9, 40), WHT)


def model_railway(p):
    p.rect((0, 0, 47, 47), LGRN); p.ell((1, 9, 46, 46), BRN); p.ell((6, 14, 41, 41), LGRN)
    for a in range(0, 360, 15): x, y = at(23.5, 27.5, a, 20, .83); p.circle(round(x), round(y), 1, GOLD)
    p.arc((3, 11, 44, 44), 0, 360, GREY, 1)
    p.rect((13, 22, 25, 33), CREAM); p.poly([(11, 23), (19, 15), (27, 23)], RED); p.rect((17, 27, 20, 33), BRN); p.rect((22, 26, 24, 29), SKY); tree(p, 33, 33, 13, GRN, BRN)
    for i, (x, y, c) in enumerate(((6, 5, INK), (18, 3, RED), (30, 4, BLUE))): p.rrect((x, y, x + 10, y + 7), 1, c); p.rect((x + 2, y + 2, x + 4, y + 4), YEL); p.rect((x + 6, y + 2, x + 8, y + 4), YEL); p.circle(x + 2, y + 8, 1, DGREY); p.circle(x + 8, y + 8, 1, DGREY)
    p.rect((7, 1, 9, 5), INK); p.circle(4, 2, 2, WHT)


def ship_in_a_bottle(p):
    table(p, 38); p.rect((9, 35, 12, 42), DBRN); p.rect((31, 35, 34, 42), DBRN); p.rect((6, 40, 38, 42), DBRN)
    p.rrect((2, 7, 37, 37), 8, LBLUE); p.rect((34, 17, 42, 27), LBLUE); p.rect((41, 18, 47, 26), TAN); p.rrect((4, 9, 35, 35), 7, SKY); p.chord((4, 9, 35, 35), 30, 150, BLUE); p.rect((6, 29, 33, 31), BLUE)
    p.poly([(8, 24), (32, 24), (28, 31), (12, 31)], BRN); p.rect((19, 11, 20, 24), DBRN); p.rect((12, 14, 13, 24), DBRN); p.rect((27, 15, 28, 24), DBRN)
    p.poly([(15, 12), (25, 12), (26, 21), (14, 21)], WHT); p.poly([(9, 15), (13, 15), (13, 22), (8, 22)], WHT); p.poly([(28, 16), (32, 22), (28, 22)], WHT); p.rect((20, 9, 23, 10), RED); p.line([(7, 13), (11, 10)], WHT, 1)


def brush_lettering(p):
    p.rect((0, 0, 47, 47), TEAL); p.poly([(3, 6), (40, 3), (43, 42), (6, 45)], WHT)
    p.tube([(10, 12), (11, 34)], INK, 3); p.tube([(10, 24), (19, 22)], INK, 2); p.tube([(20, 11), (20, 34)], INK, 4)   # h i, in ink
    p.tube([(29, 22), (28, 33), (32, 34)], INK, 4); p.circle(29, 15, 2, RED); p.line([(9, 38), (37, 36)], RED, 2)
    p.line([(47, 8), (34, 30)], GOLD, 4); p.poly([(36, 25), (32, 28), (31, 34), (37, 30)], DBRN); p.rrect((34, 37, 46, 47), 2, NAVY); p.rect((36, 35, 44, 38), LGREY)


def watercolor_painting(p):
    table(p, 0, TAN, BRN); p.rect((2, 2, 33, 28), WHT); p.rect((4, 4, 31, 15), SKY); p.ell((20, 5, 28, 13), YEL); p.poly([(4, 17), (12, 9), (19, 17)], PURP); p.poly([(13, 17), (22, 11), (31, 17)], LPURP); p.rect((4, 17, 31, 26), LGRN); p.ell((8, 19, 20, 25), BLUE)
    p.rrect((3, 31, 32, 45), 2, INK); [p.ell((5 + i % 4 * 7, 33 + i // 4 * 6, 9 + i % 4 * 7, 37 + i // 4 * 6), c) for i, c in enumerate((RED, ORG, YEL, GRN, BLUE, PURP, BRN, WHT))]
    p.poly([(36, 28), (47, 28), (45, 46), (38, 46)], LBLUE); p.rect((37, 33, 46, 45), PURP); p.line([(43, 2), (35, 21)], RED, 2); p.poly([(36, 17), (32, 21), (31, 26), (38, 21)], INK)


def card_tricks(p):
    p.rect((0, 0, 47, 47), GRN); p.poly([(0, 0), (17, 0), (0, 20)], DRED); p.poly([(47, 0), (30, 0), (47, 20)], DRED)
    for a, c in ((-40, BLUE), (-20, BLUE), (20, BLUE), (40, BLUE), (0, WHT)):   # a fan of cards, one of them turned
        r = math.radians(a); ux, uy = math.sin(r), -math.cos(r); vx, vy = -uy, ux; B = (24 + ux * 2, 40 + uy * 2); q = lambda u, v: (B[0] + ux * u + vx * v, B[1] + uy * u + vy * v)
        p.poly([q(0, -6), q(30, -6), q(30, 6), q(0, 6)], WHT); p.poly([q(3, -4), q(28, -4), q(28, 4), q(3, 4)], c)
    p.heart(21, 15, RED); p.txt(19, 10, 'A', RED); p.rrect((13, 34, 35, 47), 5, SKIN); [p.rect((x, 35, x, 42), TAN) for x in (18, 23, 28)]; p.rect((10, 44, 38, 47), INK); p.sparks(((7, 29), (41, 29), (24, 4)), YEL)


def juggling_balls(p):
    p.rect((0, 38, 47, 47), LGRN); p.rect((0, 38, 47, 39), GRN)
    p.rrect((15, 26, 32, 47), 4, BLUE); [p.rect((15, y, 32, y + 1), WHT) for y in (30, 35, 40, 45)]; head(p, 23, 18, 7, SKIN, ORG, 'curly')
    for s in (-1, 1): p.tube([(23.5 + s * 8, 29), (23.5 + s * 14, 35), (23.5 + s * 17, 29)], BLUE, 4); p.circle(round(23.5 + s * 17), 27, 2, SKIN)
    for (x, y), c in zip(((5, 21), (8, 10), (18, 3), (30, 3), (39, 10), (42, 21)), (RED, YEL, PURP, GRN, ORG, RED)): p.circle(x, y, 3, c); p.dot(x - 1, y - 1, WHT)


def yo_yo_tricks(p):
    p.poly([(0, 0), (20, 0), (0, 20)], ORG); p.poly([(47, 47), (27, 47), (47, 27)], ORG)
    p.line([(13, 9), (23, 26)], WHT, 1); p.line([(37, 8), (25, 26)], WHT, 1); p.line([(13, 9), (37, 8)], WHT, 1)
    p.circle(24, 32, 12, DRED); p.circle(24, 32, 10, RED); p.circle(24, 32, 6, YEL); p.star(22, 30, RED); p.arc((15, 23, 33, 41), 190, 250, PINK, 2)
    for x, s in ((8, 1), (39, -1)): p.tube([(-2 if s > 0 else 49, 12), (x, 9)], SKIN, 8); p.tube([(x, 7), (x + s * 7, 8)], SKIN, 3); p.rect((0 if s > 0 else 44, 6, 3 if s > 0 else 47, 19), PURP)
    p.arc((6, 14, 42, 50), 200, 240, WHT, 1); p.arc((6, 14, 42, 50), 300, 340, WHT, 1); p.sparks(((5, 27), (42, 26)), YEL)


def drone_flying(p):
    p.rect((0, 33, 47, 47), GRN); cloud(p, 10, 29, WHT); cloud(p, 40, 30, WHT)
    p.line([(8, 9), (39, 9)], INK, 3); p.line([(8, 9), (17, 15)], INK, 2); p.line([(39, 9), (30, 15)], INK, 2); p.rrect((16, 9, 31, 18), 3, RED); p.circle(23, 18, 3, INK); p.circle(23, 18, 1, SKY); p.rect((20, 11, 21, 12), LGRN); p.rect((26, 11, 27, 12), LGRN)
    for x in (8, 39): p.rect((x - 1, 5, x + 1, 9), INK); p.ell((x - 8, 3, x + 8, 5), LGREY)
    p.line([(15, 18), (13, 23)], INK, 1); p.line([(32, 18), (34, 23)], INK, 1)
    p.rrect((11, 36, 36, 46), 3, NAVY); p.circle(17, 41, 2, GREY); p.circle(30, 41, 2, GREY); p.rect((21, 38, 26, 43), LBLUE); p.rect((15, 30, 15, 36), GREY); p.rect((32, 30, 32, 36), GREY); p.rrect((4, 38, 13, 47), 3, SKIN); p.rrect((34, 38, 43, 47), 3, SKIN)


def fossil_hunting(p):
    p.rect((0, 0, 47, 47), TAN)
    for pts in ([(0, 9), (14, 12), (30, 8), (47, 11)], [(0, 40), (20, 43), (47, 38)]): p.line(pts, BRN, 2)
    p.circle(20, 24, 15, BRN); p.circle(20, 24, 13, CREAM)
    pts = [at(20, 24, a, 12 - a / 90) for a in range(0, 1000, 20)]; p.line(pts, BRN, 2)
    for a in range(0, 360, 30): p.line([at(20, 24, a, 9), at(20, 24, a, 12)], GOLD, 1)
    p.line([(47, 47), (38, 37)], BLUE, 4); p.poly([(39, 33), (33, 37), (36, 41), (42, 39)], ORG); [p.line([(34 + k, 38 + k), (31 + k, 41 + k)], DBRN, 1) for k in (0, 2)]
    p.line([(46, 4), (35, 14)], BRN, 3); p.poly([(30, 9), (34, 5), (42, 16), (38, 19)], GREY); p.spots(((5, 4), (3, 44), (24, 45), (42, 27), (4, 17)), BRN, 2, 2)


def pressed_flowers(p):
    p.rect((0, 0, 47, 47), BRN); p.poly([(1, 7), (23, 10), (23, 45), (1, 42)], CREAM); p.poly([(46, 7), (24, 10), (24, 45), (46, 42)], WHT); p.rect((23, 10, 24, 45), TAN)
    for x, y, c, e in ((9, 15, PURP, YEL), (16, 22, PINK, RED)): p.line([(x, y), (x + 1, 38)], GRN, 1); p.daisy(x, y, c, e); p.circle(x - 3, y - 3, 1, c); p.circle(x + 3, y - 3, 1, c); p.circle(x - 3, y + 3, 1, c); p.circle(x + 3, y + 3, 1, c); leaf(p, x + 1, 33, -6, -6, GRN)
    p.line([(35, 39), (35, 16)], DGRN, 1); [leaf(p, 35, y, s * 8, -4, DGRN) for y in (20, 26, 32) for s in (-1, 1)]; p.circle(35, 14, 2, ORG); p.rect((28, 41, 41, 41), GREY)
    p.rect((30, 0, 44, 5), RED); p.rect((30, 2, 44, 2), GOLD); p.rect((4, 0, 20, 5), TEAL)


def patchwork_quilt(p):
    C = (RED, SKY, YEL, GRN, PURP, PINK)
    for j in range(4):
        for i in range(4):
            x, y = i * 12, j * 12; c, d = C[(i + 2 * j) % 6], C[(i + 2 * j + 3) % 6]; p.rect((x, y, x + 11, y + 11), c)
            k = (i + j) % 4
            if k == 0: p.poly([(x + 5, y + 1), (x + 10, y + 6), (x + 5, y + 10), (x + 1, y + 6)], d)
            elif k == 1: p.poly([(x, y), (x + 11, y), (x, y + 11)], d)
            elif k == 2: p.heart(x + 2, y + 3, WHT)
            else: p.stripes((x, y, x + 11, y + 11), 3, c, WHT)
    p.line([(47, 5), (30, 22)], LGREY, 2); p.tube([(30, 22), (22, 20), (17, 27), (24, 33), (34, 30)], INK, 1)


def mosaic_making(p):
    rows = ('ssbssssssbss', 'bsssooosssss', 'ssoocoocssoo', 'soiocoocoooc', 'sooocoocoooc', 'ssoocoocssoo', 'bsssooosssbs', 'ssbsssssssss', 'ssssssbsssss', 'gygygsgygygy', 'ygygygygygyg', 'gygygygygygy')
    for y, row in enumerate(rows):
        for x, ch in enumerate(row): p.rect((x * 4, y * 4, x * 4 + 2, y * 4 + 2), {'s': SKY, 'b': BLUE, 'o': ORG, 'c': RED, 'i': INK, 'g': GOLD, 'y': YEL}[ch])   # a fish of small tiles
    p.rrect((34, 36, 47, 47), 3, SKIN); p.rect((31, 33, 36, 38), PURP)


def tie_dye(p):
    p.rect((0, 41, 47, 47), TAN); p.rect((0, 5, 47, 5), WHT); p.poly([(13, 7), (34, 7), (47, 16), (41, 25), (36, 22), (36, 44), (11, 44), (11, 22), (6, 25), (0, 16)], WHT)
    im = p.im.load()
    for y in range(7, 45):
        for x in range(48):
            if im[x, y][:3] == (255, 255, 255):
                r, a = math.hypot(x - 23.5, y - 24), math.degrees(math.atan2(y - 24, x - 23.5)); k = int((a + r * 9) % 360 // 60); p.dot(x, y, (RED, ORG, YEL, GRN, BLUE, PURP)[k])
    p.ell((18, 4, 29, 11), LPURP); p.rect((9, 3, 11, 9), BRN); p.rect((36, 3, 38, 9), BRN)


def record_collecting(p):
    p.rect((0, 0, 47, 47), ORG); p.rect((0, 30, 47, 47), BRN); [p.rect((0, y, 47, y), DBRN) for y in (35, 41)]
    for i, c in enumerate((RED, TEAL, YEL, PURP)): p.rect((2 + i * 3, 9 - i, 20 + i * 3, 30), c); p.rect((2 + i * 3, 9 - i, 2 + i * 3, 30), WHT)
    p.rect((12, 7, 29, 30), SKY); p.circle(20, 17, 6, YEL); p.poly([(12, 30), (20, 20), (29, 30)], GRN)
    p.circle(35, 20, 12, INK); [p.arc((35 - r, 20 - r, 35 + r, 20 + r), 200, 320, GREY, 1) for r in (7, 9)]; p.circle(35, 20, 4, RED); p.circle(35, 20, 1, WHT); p.rect((12, 7, 29, 30), SKY); p.circle(20, 17, 5, YEL); p.poly([(12, 30), (20, 21), (29, 30)], GRN)
    p.rect((18, 37, 29, 39), DBRN)


def fly_tying(p):
    table(p, 40, GRN, DGRN); p.rect((8, 26, 11, 42), GREY); p.poly([(5, 20), (14, 20), (20, 24), (14, 28), (5, 28)], GREY); p.rect((3, 40, 16, 43), INK)   # a hook in the vise
    p.line([(19, 24), (38, 24)], INK, 2); p.arc((32, 24, 44, 36), 270, 90, INK, 2); p.line([(38, 36), (34, 32)], INK, 2)
    p.rrect((22, 22, 36, 26), 2, YEL); [p.rect((x, 22, x, 26), INK) for x in (25, 29, 33)]; p.poly([(23, 22), (30, 8), (36, 10), (29, 22)], RED); p.poly([(24, 22), (36, 13), (41, 16), (31, 22)], ORG); [p.line([(22, 24), at(22, 24, a, 8)], WHT, 1) for a in (80, 100, 120, 240, 260, 280)]
    for x, c in ((25, RED), (34, PURP), (42, YEL)): p.rect((x - 3, 41, x + 2, 46), c); p.rect((x - 4, 40, x + 3, 40), WHT); p.rect((x - 4, 46, x + 3, 46), WHT)
    leaf(p, 3, 16, 8, -14, TEAL, WHT)


def dollhouse_rooms(p):
    p.poly([(23, 0), (47, 14), (0, 14)], RED); p.rect((3, 14, 44, 45), WHT); p.rect((20, 4, 27, 11), YEL); p.rect((23, 4, 24, 11), WHT)
    for (x0, y0, x1, y1), c in (((5, 16, 22, 28), PINK), ((25, 16, 42, 28), LBLUE), ((5, 31, 22, 43), YEL), ((25, 31, 42, 43), LGRN)): p.rect((x0, y0, x1, y1), c)
    p.rect((7, 22, 18, 27), PURP); p.rect((7, 20, 10, 22), WHT); p.rect((7, 27, 8, 28), BRN); p.rect((17, 27, 18, 28), BRN); p.rect((15, 17, 20, 20), SKY)   # the bedroom, the bath, the kitchen, the sitting room
    p.rrect((27, 23, 38, 28), 2, WHT); p.rect((27, 22, 38, 23), GREY); p.rect((39, 17, 40, 23), GREY); p.circle(30, 21, 1, WHT); p.circle(33, 20, 1, WHT)
    p.rect((7, 36, 12, 43), RED); p.rect((8, 38, 11, 41), INK); p.rect((15, 37, 21, 38), BRN); p.rect((17, 39, 18, 43), BRN); p.rrect((27, 36, 37, 42), 2, BLUE); p.rect((28, 42, 29, 43), BRN); p.rect((35, 42, 36, 43), BRN); p.rect((40, 34, 40, 43), BRN); p.poly([(38, 34), (42, 34), (41, 31), (39, 31)], ORG)
    p.rect((0, 46, 47, 47), GRN)


def string_art(p):
    p.rect((0, 0, 47, 47), DBRN); p.rect((3, 3, 44, 44), BRN); pts = [at(23.5, 23.5, a, 18) for a in range(-90, 270, 20)]; n = len(pts)
    for k, c in ((7, SKY), (5, YEL), (3, PINK)):
        for i in range(n): p.line([pts[i], pts[(i + k) % n]], c, 1)
    for x, y in pts: p.rect((round(x) - 1, round(y) - 1, round(x), round(y)), WHT)
    p.circle(23, 23, 3, RED)


BACK = {'candle-making': TEAL, 'soap-making': SKY, 'whittling': SKY, 'throwing-clay': LBLUE, 'table-loom': SKY, 'metal-detecting': SKY, 'hobby-beekeeping': SKY,
        'bonsai-trimming': CREAM, 'kite-making': TAN, 'model-railway': LGRN, 'ship-in-a-bottle': TEAL, 'brush-lettering': TEAL, 'watercolor-painting': TAN,
        'card-tricks': GRN, 'juggling-balls': SKY, 'yo-yo-tricks': TEAL, 'drone-flying': SKY, 'fossil-hunting': TAN, 'pressed-flowers': BRN, 'patchwork-quilt': WHT,
        'mosaic-making': WHT, 'tie-dye': SKY, 'record-collecting': ORG, 'fly-tying': SKY, 'dollhouse-rooms': SKY, 'string-art': BRN}

if __name__ == '__main__': run(NAMES, BACK, globals(), 'hobbies')

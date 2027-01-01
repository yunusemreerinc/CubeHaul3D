"""Draws the twenty-six pictures that bring the Weekend theme to fifty levels (LevelSources/weekend), one pixel per cube.

More ways to spend two days off: the picnic, the bike ride, a hammock and a book, bowling, skating, the road trip, stars over
a tent, paddling, pizza on the sofa, mini golf, the ferry, the bubble bath. All of them are this project's own drawings (no
icon set, no outside artwork, no brand); people are nobody in particular. The theme places them by measured difficulty.

    python3 Tools/level-art/draw_weekend_to_50.py LevelSources/weekend

Needs Pillow.
"""
from fifty import *

P = 'wkd-'
NAMES = {P + k: v for k, v in {
    'park-picnic': 'Picnic in the Park', 'bike-ride': 'Saturday Bike Ride', 'hammock': 'Book in a Hammock', 'bowling': 'Bowling Evening', 'ice-skating': 'Ice Skating Afternoon', 'road-trip': 'Weekend Road Trip', 'stargazing': 'Stargazing Night',
    'canoe': 'Canoe on the Lake', 'pizza-night': 'Pizza Night', 'mini-golf': 'Mini Golf', 'ferry-trip': 'Ferry to the Island', 'bubble-bath': 'Long Bubble Bath', 'museum-day': 'Museum Day', 'zoo-trip': 'Trip to the Zoo', 'jigsaw': 'Jigsaw on the Table',
    'open-air-cinema': 'Open-Air Cinema', 'dog-park': 'Morning at the Dog Park', 'lakeside-fishing': 'Lakeside Fishing', 'baking-day': 'Baking Day', 'funfair': 'Night at the Funfair', 'chess-in-park': 'Chess in the Park', 'photo-walk': 'Photo Walk',
    'pool-day': 'Day at the Pool', 'campfire-songs': 'Songs by the Campfire', 'library-visit': 'Library Visit', 'apple-picking': 'Apple Picking'}.items()}


def park_picnic(p):
    p.rect((0, 0, 47, 15), SKY); p.rect((0, 16, 47, 47), LGRN); tree(p, 9, 19, 18, GRN, BRN, RED); cloud(p, 33, 9, WHT); p.poly([(8, 24), (39, 24), (46, 45), (1, 45)], WHT)
    for j in range(5):
        for i in range(7):
            if (i + j) % 2: p.poly([(8 - j * 1.5 + i * (31 + j * 3) / 7, 24 + j * 4), (8 - j * 1.5 + (i + 1) * (31 + j * 3) / 7, 24 + j * 4), (6.5 - j * 1.5 + (i + 1) * (34 + j * 3) / 7, 28 + j * 4), (6.5 - j * 1.5 + i * (34 + j * 3) / 7, 28 + j * 4)], RED)
    p.arc((5, 20, 23, 42), 180, 360, BRN, 2); p.rect((5, 30, 23, 41), TAN); [p.rect((5, y, 23, y), BRN) for y in (33, 37)]; p.rect((5, 29, 23, 31), BRN); p.ell((27, 32, 42, 42), CREAM); p.poly([(29, 36), (40, 36), (34, 41)], GOLD); p.circle(36, 34, 2, DRED); bottle(p, 30, 31, 5, 10, PURP, YEL)


def bike_ride(p):
    p.rect((0, 0, 47, 28), SKY); p.ell((-10, 18, 28, 44), GRN); p.ell((18, 20, 60, 44), LGRN); sun(p, 39, 8, 4, YEL, ORG); p.rect((0, 38, 47, 47), GREY); [p.rect((x, 43, x + 5, 44), WHT) for x in (2, 15, 28, 41)]
    for x in (12, 35): ring(p, x, 33, 8, INK, 2); p.circle(x, 33, 1, WHT)
    p.line([(12, 33), (18, 22), (30, 22), (22, 33), (12, 33)], RED, 2); p.line([(18, 22), (22, 33)], RED, 2); p.line([(30, 19), (35, 33)], RED, 2); p.line([(29, 18), (34, 18)], INK, 2); p.rect((14, 20, 20, 21), INK); p.tube([(18, 19), (22, 12)], BLUE, 5); p.line([(22, 13), (30, 18)], SKIN, 2); p.line([(18, 20), (24, 25), (22, 32)], NAVY, 3); head(p, 23, 6, 4, SKIN, BRN, hat=ORG)


def hammock(p):
    p.rect((0, 0, 47, 33), LBLUE); p.rect((0, 34, 47, 47), LGRN); p.rect((2, 6, 6, 40), BRN); p.rect((41, 6, 45, 40), BRN); p.ell((-8, -8, 16, 12), GRN); p.ell((32, -8, 56, 12), GRN); p.chord((7, 6, 40, 38), 10, 170, RED); [p.line([(x, 25), (x + (x - 23) * -.2, 37 - abs(x - 23) * .5)], YEL, 2) for x in (13, 20, 27, 34)]; p.line([(6, 18), (11, 25)], INK, 1); p.line([(41, 18), (36, 25)], INK, 1)
    head(p, 14, 20, 4, SKIN, INK, mouth=None); p.tube([(19, 26), (34, 24)], TEAL, 5); p.rect((34, 22, 37, 25), SKIN); p.poly([(21, 14), (27, 12), (27, 20), (21, 22)], ORG); p.poly([(27, 12), (33, 14), (33, 22), (27, 20)], WHT); p.rect((20, 41, 27, 46), ORG); p.rect((19, 40, 28, 41), WHT)


def bowling(p):
    p.rect((0, 0, 47, 14), NAVY); p.sparks(((6, 5), (20, 3), (41, 7)), YEL); p.poly([(13, 14), (34, 14), (47, 47), (0, 47)], GOLD); p.line([(18, 14), (12, 47)], ORG, 1); p.line([(29, 14), (35, 47)], ORG, 1)
    for x, y in ((16, 21), (31, 21), (23, 27)): p.ell((x - 3, y - 9, x + 3, y + 3), WHT); p.rect((x - 1, y - 12, x + 1, y - 8), WHT); p.circle(x, y - 14, 2, WHT); p.rect((x - 1, y - 10, x + 1, y - 9), RED)
    p.circle(30, 40, 7, PURP); p.rect((27, 36, 28, 37), INK); p.rect((32, 36, 33, 37), INK); p.rect((30, 40, 31, 41), INK); p.arc((24, 34, 36, 46), 130, 220, LPURP, 1); p.poly([(0, 15), (12, 15), (0, 44)], TEAL); p.poly([(35, 15), (47, 15), (47, 44)], TEAL)


def ice_skating(p):
    p.rect((0, 0, 47, 20), NAVY); [p.poly([(x - 6, 20), (x + 6, 20), (x, 5)], GRN) for x in (5, 42)]; [p.poly([(x - 3, 10), (x + 3, 10), (x, 4)], WHT) for x in (5, 42)]; p.rect((0, 20, 47, 23), WHT); p.rect((0, 24, 47, 47), SKY); p.arc((4, 30, 44, 52), 200, 340, WHT, 1); p.line([(4, 43), (20, 46)], WHT, 1)
    for x, c, d, h in ((15, RED, NAVY, YEL), (31, PURP, BRN, INK)): head(p, x, 11, 4, SKIN, h, hat=c); p.rrect((x - 4, 16, x + 4, 26), 1, c); p.rect((x - 3, 26, x - 1, 35), d); p.rect((x + 1, 26, x + 3, 33), d); p.rect((x - 4, 35, x - 1, 37), WHT); p.rect((x + 1, 33, x + 5, 35), WHT); p.rect((x - 5, 38, x, 38), INK); p.rect((x, 36, x + 6, 36), INK)
    p.line([(18, 18), (23, 23), (28, 18)], SKIN, 2); p.line([(12, 18), (6, 15)], RED, 2); p.line([(34, 18), (40, 15)], PURP, 2); p.dots(((11, 3), (22, 5), (28, 2), (36, 4)), WHT)


def road_trip(p):
    p.rect((0, 0, 47, 22), SKY); sun(p, 38, 9, 5, ORG); p.poly([(0, 24), (12, 9), (22, 20), (30, 13), (47, 24)], PURP); p.rect((0, 23, 47, 47), LGRN); p.poly([(20, 23), (27, 23), (47, 47), (0, 47)], GREY); [p.rect((23 - k // 2, 26 + k * 6, 24 + k // 2, 28 + k * 6 + k // 2), WHT) for k in range(3)]
    p.rrect((11, 24, 36, 40), 3, RED); p.poly([(14, 24), (33, 24), (31, 17), (16, 17)], RED); p.poly([(16, 24), (31, 24), (29, 19), (18, 19)], LBLUE); p.rect((13, 11, 34, 16), BRN); p.rect((15, 7, 23, 11), YEL); p.rect((25, 9, 32, 11), TEAL); p.circle(15, 30, 2, YEL); p.circle(32, 30, 2, YEL); p.rect((20, 33, 27, 36), WHT); p.rect((12, 41, 17, 44), INK); p.rect((30, 41, 35, 44), INK); p.rect((11, 38, 36, 40), DRED)


def stargazing(p):
    p.sparks(((7, 6), (17, 12), (38, 5), (44, 16), (29, 8), (6, 21)), WHT, YEL); p.line([(17, 12), (29, 8), (38, 5)], PURP, 1); p.line([(29, 8), (44, 16)], PURP, 1); p.sparks(((17, 12), (38, 5), (29, 8), (44, 16)), YEL); p.ell((-10, 36, 58, 60), DGRN); p.poly([(2, 41), (12, 26), (22, 41)], ORG); p.poly([(9, 41), (12, 31), (15, 41)], YEL)
    p.line([(37, 30), (32, 43)], GREY, 2); p.line([(37, 30), (42, 43)], GREY, 2); p.line([(28, 34), (44, 23)], RED, 6); p.line([(42, 25), (46, 22)], WHT, 6); head(p, 24, 31, 4, SKIN, INK, mouth=None); p.chord((18, 35, 30, 50), 180, 360, TEAL); p.line([(0, 10), (5, 13)], WHT, 1)


def canoe(p):
    p.rect((0, 0, 47, 24), LBLUE); p.poly([(0, 25), (14, 7), (26, 22), (36, 11), (47, 25)], TEAL); p.poly([(10, 12), (14, 7), (18, 12), (14, 15)], WHT); p.poly([(33, 15), (36, 11), (39, 15)], WHT); p.rect((0, 24, 47, 47), BLUE); p.rect((0, 24, 47, 25), DGRN)
    for x, c, h in ((16, YEL, BRN), (31, ORG, INK)): head(p, x, 21, 4, SKIN, h); p.rrect((x - 5, 26, x + 5, 35), 2, c); p.line([(x - 5, 29), (x + 9, 32)], SKIN, 2)
    p.line([(9, 20), (5, 45)], BRN, 2); p.ell((3, 40, 8, 47), GOLD); p.line([(40, 19), (43, 45)], BRN, 2); p.ell((40, 40, 46, 47), GOLD); p.poly([(0, 31), (5, 34), (42, 34), (47, 31), (42, 42), (6, 42)], RED); p.rect((5, 36, 42, 37), WHT); [p.line([(x, 45), (x + 7, 45)], SKY, 1) for x in (11, 24)]


def pizza_night(p):
    p.rect((0, 0, 47, 47), TEAL); p.poly([(3, 20), (44, 20), (47, 47), (0, 47)], BRN); p.poly([(5, 2), (42, 2), (44, 20), (3, 20)], CREAM); p.txt(15, 8, 'PIZZA', RED); p.circle(23, 33, 15, GOLD); p.circle(23, 33, 13, RED); p.circle(23, 33, 12, YEL); [p.line([(23, 33), at(23, 33, a, 13)], GOLD, 1) for a in range(0, 360, 60)]; p.poly([(23, 33), at(23, 33, 0, 17), at(23, 33, 30, 18), at(23, 33, 60, 17)], BRN)
    [p.circle(round(x), round(y), 2, DRED) for x, y in (at(23, 33, a, 8) for a in (90, 150, 210, 270, 330))]; [p.rect((round(x), round(y), round(x) + 1, round(y) + 1), DGRN) for x, y in (at(23, 33, a, 10) for a in (120, 180, 240, 300))]; p.poly([(34, 36), (47, 32), (46, 43)], YEL); p.line([(47, 31), (46, 44)], GOLD, 2); p.circle(42, 38, 1, DRED)


def mini_golf(p):
    p.rect((0, 0, 47, 15), SKY); p.rect((0, 16, 47, 47), LGRN); p.poly([(13, 24), (34, 24), (30, 8), (17, 8)], WHT); p.poly([(15, 8), (32, 8), (23, 0)], RED); p.rect((20, 18, 27, 24), INK); p.rect((6, 24, 41, 46), GRN); p.rect((4, 22, 6, 47), BRN); p.rect((41, 22, 43, 47), BRN); [p.line([(23, 11), at(23, 11, a, 12)], ORG, 2) for a in (20, 110, 200, 290)]; p.circle(23, 11, 1, YEL)
    p.circle(18, 40, 2, WHT); p.line([(22, 42), (36, 20)], GREY, 2); p.rect((18, 42, 23, 44), INK); p.rect((34, 30, 34, 42), BLUE); p.poly([(35, 30), (40, 32), (35, 35)], YEL); p.ell((32, 41, 37, 43), INK)


def ferry_trip(p):
    p.rect((0, 0, 47, 30), SKY); p.ell((28, 20, 56, 42), GRN); p.rect((40, 14, 42, 24), WHT); p.rect((40, 12, 42, 15), RED); p.rect((0, 31, 47, 47), BLUE); p.rect((16, 6, 22, 15), ORG); p.rect((16, 8, 22, 10), INK); cloud(p, 10, 6, LGREY); p.rect((8, 14, 32, 21), WHT); p.rect((4, 21, 36, 28), WHT); [p.rect((x, 16, x + 2, 18), NAVY) for x in range(10, 31, 5)]; [p.rect((x, 23, x + 2, 25), NAVY) for x in range(6, 35, 5)]
    p.poly([(0, 28), (42, 28), (36, 40), (6, 40)], NAVY); p.rect((2, 30, 40, 31), YEL); [p.arc((x, 37, x + 8, 43), 180, 360, WHT, 2) for x in range(-2, 48, 8)]; p.line([(34, 5), (37, 7), (40, 5)], INK, 1); p.line([(27, 3), (29, 5), (31, 3)], INK, 1)


def bubble_bath(p):
    tiles(p, (0, 0, 47, 31), 8, LPURP, WHT); p.rect((0, 32, 47, 47), PURP); head(p, 17, 15, 6, TAN, RUST, 'bun', mouth=None); p.rect((11, 14, 23, 16), LGRN); p.rect((16, 19, 19, 19), RED); p.rrect((3, 24, 44, 42), 6, WHT); p.rect((1, 23, 46, 26), LGREY); [p.circle(x, y, r, WHT) for x, y, r in ((8, 22, 3), (26, 21, 4), (32, 20, 4), (38, 22, 3), (13, 23, 3), (20, 23, 3))]; [p.circle(x, y, 1, SKY) for x, y in ((27, 19), (33, 18), (37, 21), (9, 21), (30, 11), (26, 6), (35, 13))]
    p.rect((8, 42, 12, 45), GOLD); p.rect((35, 42, 39, 45), GOLD); p.tube([(42, 23), (42, 12), (37, 12), (37, 14)], GREY, 2); p.rect((40, 36, 46, 46), ORG); p.rect((43, 32, 43, 36), YEL); p.ell((22, 31, 30, 35), PINK)


def museum_day(p):
    p.rect((0, 0, 47, 47), CREAM); p.rect((0, 38, 47, 47), BRN); p.rect((0, 37, 47, 38), DBRN); p.rect((2, 3, 21, 25), GOLD); p.rect((5, 6, 18, 22), TEAL); p.circle(12, 13, 4, YEL); p.poly([(5, 22), (12, 15), (18, 22)], DRED); p.rect((28, 31, 45, 46), LGREY); p.rect((26, 29, 47, 32), GREY); p.poly([(31, 29), (33, 17), (41, 17), (43, 29)], RUST); p.ell((30, 13, 44, 27), RUST); p.rect((34, 7, 40, 14), RUST); p.rect((32, 6, 42, 8), INK); p.rect((31, 19, 43, 21), INK); p.tube([(33, 10), (28, 14), (31, 19)], INK, 1)
    head(p, 11, 31, 4, SKIN, BLUE, 'back'); p.rrect((5, 35, 17, 46), 2, RED); p.rect((21, 32, 22, 46), GOLD); p.tube([(0, 37), (4, 39)], RED, 1); p.tube([(17, 38), (21, 34)], DRED, 2)


def zoo_trip(p):
    p.rect((0, 0, 47, 32), SKY); p.rect((0, 33, 47, 47), LGRN); p.ell((-6, 20, 18, 42), GRN); p.poly([(27, 33), (30, 10), (36, 10), (38, 33)], YEL); p.ell((21, 3, 38, 13), YEL); p.rect((30, 0, 31, 4), BRN); p.rect((34, 0, 35, 4), BRN); p.ell((36, 3, 42, 7), YEL); p.dot(29, 7, INK); p.rect((21, 9, 24, 11), CREAM); p.ell((26, 26, 47, 46), YEL); [p.rect((x, y, x + 2, y + 2), ORG) for x, y in ((31, 14), (33, 19), (30, 23), (34, 27), (29, 31), (38, 30), (43, 33), (34, 35))]
    p.rect((0, 38, 47, 39), BRN); p.rect((0, 44, 47, 45), BRN); [p.rect((x, 35, x + 1, 47), BRN) for x in range(3, 48, 9)]; head(p, 10, 30, 4, SKIN, RUST); p.rrect((5, 35, 15, 43), 1, RED); p.tube([(14, 36), (19, 24)], SKIN, 2); p.ell((17, 17, 23, 24), GRN); p.rect((20, 12, 21, 18), DGRN)


def jigsaw(p):
    p.rect((0, 0, 47, 47), BRN); [p.rect((0, y, 47, y), DBRN) for y in (11, 23, 35)]; p.rect((4, 4, 37, 37), SKY); p.circle(12, 11, 4, YEL); p.poly([(4, 37), (16, 17), (28, 37)], GRN); p.poly([(18, 37), (29, 22), (37, 34), (37, 37)], TEAL); [p.rect((x, 4, x, 37), WHT) for x in (15, 26)]; [p.rect((4, y, 37, y), WHT) for y in (15, 26)]; p.rect((27, 4, 37, 14), BRN); p.rect((27, 27, 37, 37), BRN)
    for x, y in ((15, 9), (15, 20), (15, 31), (26, 20)): ring(p, x + 1, y, 2, WHT, 1)
    p.rect((35, 2, 45, 12), SKY); p.circle(34, 7, 2, SKY); p.rect((38, 5, 43, 8), WHT); p.rect((36, 34, 46, 44), TEAL); p.circle(41, 33, 2, TEAL); p.rect((8, 40, 17, 46), ORG); p.circle(18, 43, 2, ORG); p.rect((23, 40, 31, 46), RED)


def open_air_cinema(p):
    p.sparks(((3, 4), (43, 3), (45, 12)), YEL); p.rect((5, 3, 42, 25), INK); p.rect((7, 5, 40, 23), WHT); p.rect((7, 5, 40, 23), CORAL); p.circle(23, 18, 7, YEL); p.rect((7, 18, 40, 23), PURP); p.poly([(13, 19), (19, 19), (16, 8)], DPURP); p.rect((8, 26, 10, 33), GREY); p.rect((37, 26, 39, 33), GREY); p.rect((0, 32, 47, 47), DGRN)
    for x, c, h in ((8, RED, BRN), (19, BLUE, YEL), (31, ORG, INK), (41, PURP, BRN)): p.circle(x, 34, 4, h); p.chord((x - 6, 36, x + 6, 54), 180, 360, c)
    p.poly([(23, 38), (28, 38), (27, 46), (24, 46)], WHT); p.ell((23, 35, 28, 39), YEL)


def dog_park(p):
    p.rect((0, 0, 47, 17), SKY); tree(p, 41, 20, 18, GRN, BRN); p.rect((0, 17, 47, 47), LGRN); [p.rect((x, 12, x + 1, 20), WHT) for x in range(1, 34, 5)]; p.rect((0, 14, 34, 15), WHT); p.ell((7, 24, 27, 36), ORG); p.circle(30, 21, 6, ORG); p.poly([(25, 17), (22, 25), (27, 25)], BRN); p.rect((34, 21, 38, 25), CREAM); p.rect((37, 20, 38, 21), INK); p.dot(31, 19, INK); p.line([(10, 33), (4, 41)], ORG, 3); p.line([(23, 34), (31, 39)], ORG, 3); p.line([(8, 26), (3, 18)], ORG, 2); p.rect((26, 26, 31, 27), RED)
    p.circle(42, 29, 3, RED); p.rect((40, 28, 44, 29), WHT); p.ell((33, 36, 47, 45), INK); p.circle(37, 37, 3, INK); p.rect((33, 37, 36, 39), WHT); p.ell((5, 42, 28, 46), GRN); p.line([(46, 39), (47, 33)], INK, 2)


def lakeside_fishing(p):
    p.rect((0, 0, 47, 22), ORG); p.circle(35, 20, 8, YEL); p.poly([(0, 23), (9, 13), (22, 23)], RUST); p.rect((0, 23, 47, 47), TEAL); [p.rect((x, y, x + w, y), YEL) for x, y, w in ((30, 26, 11), (32, 29, 7), (34, 32, 4))]; p.rect((0, 34, 24, 37), BRN); [p.rect((x, 37, x + 1, 47), DBRN) for x in (4, 18)]; head(p, 12, 18, 4, SKIN, INK, hat=GRN); p.rrect((7, 23, 17, 33), 2, RED); p.line([(10, 33), (20, 33), (21, 41)], NAVY, 3); p.line([(16, 27), (40, 9)], INK, 1); p.line([(40, 9), (40, 38)], WHT, 1)
    p.circle(40, 38, 1, RED); p.rect((1, 28, 5, 33), BLUE); p.ell((30, 40, 39, 45), SKY); p.poly([(30, 42), (26, 39), (26, 46)], SKY); p.dot(37, 42, INK)


def baking_day(p):
    p.check((0, 0, 47, 27), 4, CREAM, WHT); p.rect((0, 28, 47, 47), BRN); p.poly([(3, 20), (24, 20), (20, 33), (7, 33)], BLUE); p.ell((3, 17, 24, 23), YEL); p.line([(14, 20), (25, 6)], TAN, 3); p.rect((29, 9, 42, 27), WHT); p.rect((29, 9, 42, 12), RED); p.txt(30, 16, 'MIX', RED); p.ell((3, 35, 9, 43), WHT); p.ell((10, 36, 16, 44), WHT)
    p.rect((20, 34, 46, 44), GREY); [p.circle(24 + i * 6, 37 + j * 4, 1, ORG) for i in range(4) for j in range(2)]; [p.rect((22 + i * 6, 36 + j * 4, 26 + i * 6, 38 + j * 4), ORG) for i in range(4) for j in range(2)]; [p.dot(23 + i * 6, 37 + j * 4, DBRN) for i in range(4) for j in range(2)]; p.line([(30, 30), (46, 30)], TAN, 3); p.rect((30, 29, 32, 31), RED); p.rect((44, 29, 46, 31), RED)


def funfair(p):
    p.circle(29, 20, 17, PURP); ring(p, 29, 20, 17, YEL, 1); [p.line([(29, 20), at(29, 20, a, 17)], LPURP, 1) for a in range(0, 360, 45)]; p.line([(29, 20), (19, 45)], RED, 2); p.line([(29, 20), (39, 45)], RED, 2)
    for i in range(8): x, y = at(29, 20, i * 45 + 20, 16); p.rrect((round(x) - 2, round(y) - 1, round(x) + 2, round(y) + 3), 1, (RED, ORG, TEAL, PINK)[i % 4]); p.rect((round(x) - 2, round(y) - 2, round(x) + 2, round(y) - 2), WHT)
    p.circle(29, 20, 2, YEL); p.rect((0, 43, 47, 47), DGRN); p.rect((1, 32, 15, 44), WHT); [p.rect((x, 32, x + 2, 44), RED) for x in (1, 7, 13)]; p.poly([(0, 32), (16, 32), (8, 22)], TEAL); p.rect((5, 36, 11, 43), INK); p.poly([(8, 22), (8, 17), (12, 19)], YEL); p.sparks(((5, 6), (4, 14), (44, 41)), YEL)


def chess_in_park(p):
    p.rect((0, 0, 47, 20), LBLUE); p.ell((-6, -4, 20, 16), GRN); p.ell((30, -6, 56, 16), GRN); p.rect((0, 20, 47, 47), LGRN); p.poly([(8, 24), (39, 24), (45, 42), (2, 42)], BRN)
    for j in range(4):
        for i in range(6): y = 25 + j * 4; w = 30 + j * 3; x0 = 23.5 - w / 2; p.rect((round(x0 + i * w / 6), y, round(x0 + (i + 1) * w / 6) - 1, y + 3), CREAM if (i + j) % 2 else RUST)
    for x, y, c, t in ((11, 30, WHT, 0), (20, 27, WHT, 1), (29, 34, INK, 1), (37, 29, INK, 0), (16, 38, INK, 0), (34, 39, WHT, 0)):
        p.poly([(x - 3, y), (x + 3, y), (x + 1, y - 8), (x - 1, y - 8)], c); p.circle(x, y - 9, 2, c); p.rect((x - 3, y, x + 3, y + 1), c)
        if t: p.rect((x - 2, y - 14, x + 2, y - 13), c); p.rect((x, y - 16, x, y - 11), c)
    p.rect((20, 43, 27, 47), BRN)


def photo_walk(p):
    p.rect((0, 0, 47, 47), SKY); [p.rect((x, 20 - h, x + 6, 26), c) for x, h, c in ((0, 10, LPURP), (7, 15, CORAL), (34, 13, CORAL), (41, 8, LPURP))]; p.rect((0, 26, 47, 47), LGRN); p.rrect((8, 17, 39, 40), 3, INK); p.rect((15, 12, 26, 17), INK); p.rect((8, 22, 39, 26), BRN); p.circle(24, 29, 10, LGREY); p.circle(24, 29, 8, NAVY); p.circle(24, 29, 5, BLUE); p.circle(21, 26, 2, WHT); p.rect((31, 19, 36, 21), YEL); p.rect((10, 14, 13, 16), RED); p.tube([(8, 20), (2, 30), (6, 46)], ORG, 2); p.tube([(39, 20), (45, 30), (41, 46)], ORG, 2); [p.rect((a + 2, b, a + 3, b + 1), YEL) for a, b in ((1, 13), (9, 9), (36, 11), (42, 16))]


def pool_day(p):
    p.rect((0, 0, 47, 12), YEL); p.rect((0, 12, 47, 15), WHT); p.rect((0, 16, 47, 47), SKY); [p.arc((x, y, x + 9, y + 5), 180, 360, LBLUE, 1) for x in range(-3, 48, 12) for y in (20, 42)]; p.circle(20, 32, 13, RED); p.circle(20, 32, 13, RED); [p.poly([(20, 32), at(20, 32, a, 13), at(20, 32, a + 35, 13)], WHT) for a in (0, 90, 180, 270)]; p.circle(20, 32, 6, BLUE); head(p, 20, 29, 5, SKIN, BRN, hat=None); p.rect((15, 28, 25, 30), INK)
    p.rect((35, 2, 36, 25), GREY); p.rect((42, 2, 43, 25), GREY); [p.rect((35, y, 43, y), GREY) for y in (12, 17, 22)]; p.circle(40, 36, 5, ORG); p.chord((35, 31, 45, 41), 90, 270, WHT); p.rect((4, 4, 18, 9), TEAL); p.rect((4, 4, 7, 9), WHT)


def campfire_songs(p):
    p.sparks(((6, 5), (41, 4), (24, 7)), YEL); p.rect((0, 33, 47, 47), DGRN); p.poly([(38, 33), (50, 33), (44, 10)], TEAL); p.poly([(24, 20), (30, 32), (28, 40), (19, 40), (17, 31)], ORG); p.poly([(24, 28), (27, 35), (25, 40), (21, 40), (20, 34)], YEL); p.line([(15, 43), (32, 39)], BRN, 3); p.line([(15, 39), (32, 43)], BRN, 3)
    head(p, 8, 21, 4, SKIN, INK); p.rrect((3, 26, 13, 37), 2, RED); p.rect((3, 37, 13, 40), BLUE); p.ell((9, 29, 17, 37), GOLD); p.circle(13, 33, 1, INK); p.line([(10, 33), (1, 27)], BRN, 2); head(p, 38, 22, 4, TAN, YEL, 'long'); p.rrect((33, 27, 43, 37), 2, PURP); p.rect((33, 37, 43, 40), NAVY); [p.art(x, y, ('.##', '.#.', '##.', '##.'), WHT) for x, y in ((15, 12), (30, 10), (21, 14))]


def library_visit(p):
    p.rect((0, 0, 47, 47), BRN); cs = (RED, YEL, TEAL, BLUE, ORG, GRN, PURP)
    for j, y in enumerate((2, 16, 30)):
        p.rect((2, y, 45, y + 11), DBRN); x = 2
        for k in range(30):
            w = (3, 2, 4, 3)[(k + j) % 4]
            if x + w > 45: break
            h = (9, 11, 8, 10, 11)[(k * 2 + j) % 5]; c = cs[(k * 3 + j * 2) % 7]; p.rect((x, y + 11 - h, x + w, y + 11), c); p.rect((x + 1, y + 14 - h, x + w - 1, y + 14 - h), CREAM); x += w + 1
    p.rect((0, 42, 47, 47), TAN); p.rrect((16, 24, 40, 42), 1, NAVY); p.poly([(18, 26), (28, 28), (28, 41), (18, 39)], WHT); p.poly([(38, 26), (28, 28), (28, 41), (38, 39)], WHT); [p.rect((a, y, a + 5, y), GREY) for a in (20, 31) for y in (31, 34, 37)]; p.rect((28, 27, 28, 42), NAVY)


def apple_picking(p):
    p.rect((0, 0, 47, 47), SKY); p.rect((0, 39, 47, 47), LGRN); p.rect((18, 22, 23, 41), BRN); [p.circle(x, y, r, GRN) for x, y, r in ((12, 14, 10), (29, 13, 11), (20, 9, 10), (21, 19, 9))]; [p.circle(x, y, 2, RED) for x, y in ((8, 12), (15, 7), (14, 19), (24, 5), (27, 20), (34, 9), (21, 13), (35, 17))]; p.line([(32, 42), (37, 12)], YEL, 2); p.line([(40, 42), (42, 12)], YEL, 2); [p.line([(33 + k, 38 - k * 6), (40 + k // 2, 38 - k * 6)], YEL, 1) for k in range(5)]
    p.poly([(2, 33), (16, 33), (14, 44), (4, 44)], TAN); p.rect((2, 32, 16, 34), BRN); [p.circle(x, 31, 2, RED) for x in (5, 9, 13)]; p.circle(7, 29, 2, RED); p.circle(11, 29, 2, YEL); p.circle(25, 43, 2, RED)


BACK = {k[len(P):]: CREAM for k in NAMES} | {k: NAVY for k in ('stargazing', 'open-air-cinema', 'funfair', 'campfire-songs')}

if __name__ == '__main__': run(NAMES, BACK, globals(), 'weekend', P)

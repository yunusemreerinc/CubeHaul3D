"""Draws the twenty-six pictures that bring the Commute theme to fifty levels (LevelSources/commute), one pixel per cube.

The rest of the way to work and back: the night bus, the tram, the minibus full of beads, the ferry's gulls, the bridge, the
traffic jam, the rush for the doors, the bus driver, folding bikes and scooters, the podcast, the wet umbrella. All of them
are this project's own drawings (no line's map, uniform or mark, no outside artwork); people are nobody in particular. The
theme places them by measured difficulty.

    python3 Tools/level-art/draw_commute_to_50.py LevelSources/commute

Needs Pillow.
"""
from fifty import *

P = 'com-'
NAMES = {P + k: v for k, v in {
    'bus-stop': 'Waiting at the Bus Stop', 'bus-driver': 'Bus Driver', 'tram-street': 'Tram down the Street', 'minibus': 'Minibus Dashboard', 'metro-arriving': 'Metro Pulling In', 'traffic-jam': 'Traffic Jam', 'gull-and-ferry': 'Gulls behind the Ferry',
    'morning-bridge': 'Bridge in the Morning', 'chasing-bus': 'Chasing the Bus', 'folding-bike': 'Folding Bike', 'kick-scooter': 'Scooter to Work', 'headphones-ride': 'Music on the Ride', 'reading-ride': 'Reading on the Train', 'metro-tunnel': 'Lights in the Tunnel',
    'mind-gap': 'Mind the Gap', 'next-buses': 'Next Buses', 'by-the-window': 'Seat by the Window', 'travel-mug': 'Coffee on the Way', 'taxi-rank': 'Taxi Rank', 'level-crossing': 'Level Crossing', 'cable-car': 'Cable Car over the Bay',
    'funicular': 'Funicular up the Hill', 'busker': 'Busker in the Underpass', 'wet-umbrellas': 'Wet Umbrellas', 'car-pool': 'Sharing a Car', 'last-metro': 'Last Metro Home'}.items()}


def bus(p, x0, y0, x1, y1, c, d, win=LBLUE, n=4):                          # a bus from the side
    p.rrect((x0, y0, x1, y1), 2, c); w = (x1 - x0 - 2) // n
    for i in range(n): p.rect((x0 + 2 + i * w, y0 + 4, x0 + w + i * w, y0 + 4 + (y1 - y0) // 3), win)
    p.rect((x0, y1 - 5, x1, y1 - 4), d)
    for x in (x0 + 8, x1 - 8): p.circle(x, y1, 4, INK); p.circle(x, y1, 1, LGREY)


def bus_stop(p):
    p.rect((0, 0, 47, 47), LBLUE); cloud(p, 34, 9, WHT); p.rect((0, 40, 47, 47), GREY); p.rect((2, 13, 33, 16), TEAL); p.rect((3, 16, 5, 41), INK); p.rect((31, 16, 33, 41), INK); p.rect((6, 17, 30, 35), SKY); p.rect((8, 33, 28, 35), BRN); p.rect((40, 6, 42, 41), INK); p.rrect((35, 2, 47, 14), 1, BLUE); p.rrect((37, 4, 45, 10), 1, WHT); p.rect((38, 5, 44, 7), BLUE); p.rect((38, 11, 39, 12), YEL); p.rect((43, 11, 44, 12), YEL)
    for x, c, h in ((12, RED, BRN), (23, YEL, INK)): head(p, x, 21, 4, SKIN, h); p.rrect((x - 4, 26, x + 4, 34), 1, c); p.rect((x - 3, 34, x - 1, 41), NAVY); p.rect((x + 1, 34, x + 3, 41), NAVY)


def bus_driver(p):
    p.rect((0, 0, 47, 47), SKY); [p.rect((x, 20 - h, x + 8, 30), c) for x, h, c in ((2, 10, CORAL), (12, 5, LPURP), (34, 13, CORAL))]; p.rect((0, 28, 47, 47), INK); p.rect((0, 0, 47, 4), INK); p.rect((0, 0, 3, 47), INK); p.rect((44, 0, 47, 47), INK); p.rect((16, 2, 31, 7), GREY); p.rect((18, 3, 29, 6), LBLUE)
    head(p, 23, 17, 7, SKIN, GREY, hat=NAVY); p.chord((10, 24, 36, 50), 180, 360, BLUE); p.poly([(20, 24), (26, 24), (23, 29)], WHT); p.rect((22, 27, 24, 34), RED); ring(p, 23, 42, 11, BRN, 3); p.rect((13, 41, 33, 43), BRN); p.circle(13, 38, 2, SKIN); p.circle(33, 38, 2, SKIN); p.rect((37, 33, 42, 38), YEL); p.circle(39, 43, 2, RED); p.circle(7, 41, 3, LGRN)


def tram_street(p):
    p.rect((0, 0, 47, 47), LBLUE); p.rect((0, 6, 12, 40), YEL); p.rect((36, 3, 47, 40), CORAL); [p.rect((x, y, x + 2, y + 4), BRN) for x in (2, 7, 39, 43) for y in (10, 19, 28)]; p.rect((0, 38, 47, 47), GREY); [p.line([(x, 47), (x + (23 - x) // 3, 38)], LGREY, 1) for x in (11, 36)]; p.rect((0, 3, 47, 3), INK); p.line([(18, 10), (23, 3), (29, 10)], INK, 1)
    p.rrect((11, 9, 36, 41), 3, RED); p.rect((13, 15, 34, 26), WHT); p.rect((14, 16, 22, 25), NAVY); p.rect((25, 16, 33, 25), NAVY); p.rect((18, 10, 29, 13), INK); p.txt(20, 10, '7', YEL); p.rect((25, 11, 27, 12), YEL); p.circle(23, 32, 3, YEL); p.rect((11, 37, 36, 41), DRED); p.rect((13, 42, 34, 43), INK); p.rect((11, 28, 36, 28), WHT)


def minibus(p):
    p.rect((0, 0, 47, 24), SKY); p.rect((0, 14, 47, 24), LGRN); p.poly([(20, 14), (27, 14), (34, 24), (13, 24)], GREY); p.rect((0, 25, 47, 47), BRN); p.rect((0, 24, 47, 27), DBRN); p.rect((0, 0, 47, 2), RED); [(p.rect((x, 3, x, 6 + (x % 3) * 2), YEL), p.circle(x, 8 + (x % 3) * 2, 1, (RED, GOLD, TEAL)[x % 3])) for x in range(2, 47, 4)]
    ring(p, 14, 42, 13, INK, 3); p.rect((3, 41, 25, 43), INK); p.circle(14, 42, 3, RED); p.circle(33, 34, 5, WHT); p.line([(33, 34), (35, 31)], RED, 1); p.circle(43, 34, 3, LGRN); p.rrect((28, 41, 45, 47), 1, GREY); [p.circle(x, 44, 1, GOLD) for x in (31, 35, 39, 43)]; p.ell((20, 19, 27, 27), YEL); p.circle(23, 18, 3, ORG); p.dots(((22, 18), (24, 18)), INK)


def metro_arriving(p):
    p.rect((0, 0, 47, 47), CREAM); tiles(p, (0, 0, 47, 12), 6, WHT, LGREY); p.rect((0, 13, 47, 15), RED); p.chord((2, 6, 45, 70), 180, 360, INK); p.rrect((8, 12, 39, 41), 5, LGREY); p.rect((11, 16, 36, 27), NAVY); p.rect((23, 16, 24, 41), GREY); p.rect((8, 30, 39, 32), RED); p.circle(13, 36, 2, YEL); p.circle(34, 36, 2, YEL); p.rect((17, 13, 30, 15), INK); p.rect((19, 14, 27, 14), ORG); p.poly([(13, 17), (17, 17), (13, 24)], SKY); p.rect((0, 42, 47, 47), GREY); p.rect((0, 42, 47, 43), YEL)
    head(p, 4, 32, 3, SKIN, BRN, 'back'); p.rect((1, 36, 7, 47), TEAL); p.rect((42, 34, 46, 47), PURP); p.circle(44, 31, 3, INK)


def traffic_jam(p):
    p.rect((0, 0, 47, 47), GREY); [p.rect((x, y, x + 1, y + 5), WHT) for x in (15, 31) for y in range(2, 48, 11)]
    for x, y, c, d in ((2, 2, RED, DRED), (18, 0, YEL, GOLD), (34, 3, BLUE, NAVY), (2, 25, TEAL, INK), (18, 23, WHT, INK), (34, 26, ORG, RUST)):
        p.rect((x - 1, y + 3, x + 12, y + 6), INK); p.rect((x - 1, y + 15, x + 12, y + 18), INK); p.rrect((x, y, x + 11, y + 20), 3, c); p.rect((x + 1, y + 5, x + 10, y + 8), LBLUE); p.rect((x + 2, y + 9, x + 9, y + 14), d); p.rect((x + 1, y + 15, x + 10, y + 16), LBLUE); p.rect((x + 1, y + 20, x + 2, y + 20), RED if c != RED else YEL); p.rect((x + 9, y + 20, x + 10, y + 20), RED if c != RED else YEL)


def gull_and_ferry(p):
    p.rect((0, 0, 47, 47), SKY); p.rect((0, 30, 47, 47), TEAL); p.ell((-10, 22, 20, 40), LPURP); p.rect((0, 30, 47, 47), TEAL); p.poly([(24, 30), (47, 30), (47, 40), (28, 40)], NAVY); p.rect((28, 23, 47, 30), WHT); p.rect((33, 17, 47, 23), WHT); [p.rect((x, 25, x + 2, 27), NAVY) for x in (30, 35, 40, 45)]; p.rect((38, 9, 43, 17), YEL); p.rect((38, 9, 43, 11), INK); p.rect((24, 40, 47, 41), WHT)
    for x, y in ((10, 9), (23, 18), (8, 24)): p.poly([(x - 9, y - 4), (x, y), (x - 2, y + 3)], WHT); p.poly([(x + 9, y - 5), (x, y), (x + 3, y + 3)], WHT); p.ell((x - 2, y - 1, x + 6, y + 3), WHT); p.rect((x + 6, y, x + 7, y + 1), ORG); p.dot(x + 4, y, INK); p.line([(x - 9, y - 4), (x - 6, y - 3)], INK, 1)
    [p.line([(x, y), (x + 6, y)], WHT, 1) for x, y in ((3, 36), (14, 41), (5, 45), (30, 45))]; p.poly([(20, 31), (22, 33), (18, 34)], GOLD)


def morning_bridge(p):
    p.rect((0, 0, 47, 47), ORG); p.circle(23, 24, 9, YEL); p.rect((0, 30, 47, 47), PURP); [p.line([(23 - w, y), (24 + w, y)], YEL, 1) for w, y in ((8, 36), (5, 39), (7, 42), (3, 45))]
    for x in (9, 38): p.rect((x - 2, 4, x + 2, 38), RED); p.rect((x - 3, 4, x + 3, 6), DRED); p.rect((x - 4, 36, x + 4, 40), DRED)
    [p.line([(9 + i, 6 + round(18 * (1 - ((i - 14.5) / 14.5) ** 2))), (10 + i, 6 + round(18 * (1 - ((i - 13.5) / 14.5) ** 2)))], RED, 1) for i in range(29)]; p.line([(9, 6), (-4, 26)], RED, 1); p.line([(38, 6), (51, 26)], RED, 1); [p.rect((x, 6 + round(18 * (1 - ((x - 23.5) / 14.5) ** 2)), x, 28), RED) for x in range(13, 36, 4)]; p.rect((0, 28, 47, 31), DRED); [p.rect((x, 25, x + 4, 28), c) for x, c in ((2, WHT), (15, TEAL), (22, WHT), (30, TEAL), (42, WHT))]


def chasing_bus(p):
    p.rect((0, 0, 47, 47), SKY); p.rect((0, 36, 47, 47), GREY); bus(p, 24, 9, 60, 36, YEL, ORG); p.rect((24, 12, 25, 16), RED); p.rect((24, 27, 25, 29), RED); [p.circle(x, y, r, WHT) for x, y, r in ((21, 33, 2), (18, 31, 1))]; head(p, 11, 12, 4, SKIN, BRN); p.tube([(11, 18), (9, 27)], BLUE, 7); p.line([(12, 19), (18, 22), (21, 17)], BLUE, 2); p.circle(21, 16, 1, SKIN); p.line([(9, 19), (3, 23)], BLUE, 2); p.rect((0, 22, 6, 28), BRN); p.line([(10, 27), (16, 33), (14, 40)], NAVY, 3); p.line([(8, 27), (5, 36), (0, 37)], NAVY, 3); p.rect((13, 40, 18, 41), INK); [p.line([(0, y), (4, y)], WHT, 1) for y in (9, 14, 18)]; p.rect((12, 17, 13, 24), RED); [p.rect((x, 44, x + 7, 45), WHT) for x in (4, 20, 36)]


def folding_bike(p):
    p.rect((0, 0, 47, 47), CORAL); p.rect((0, 35, 47, 47), LGREY); [p.rect((0, y, 47, y), GREY) for y in (35, 41)]; p.rrect((26, 2, 45, 35), 1, LBLUE); p.rect((35, 2, 36, 35), WHT); [ring(p, x, 33, 8, INK, 3) for x in (12, 20)]; p.circle(12, 33, 2, GREY); p.circle(20, 33, 2, GREY); p.line([(12, 33), (17, 19), (23, 33)], GRN, 3); p.line([(17, 19), (16, 11)], GREY, 2); p.rect((12, 9, 21, 11), INK); p.line([(23, 33), (28, 10)], GRN, 2); p.line([(26, 10), (32, 8)], INK, 3); p.circle(17, 20, 2, YEL); p.rect((17, 40, 24, 41), INK); p.rect((6, 3, 13, 5), WHT)


def kick_scooter(p):
    p.rect((0, 0, 47, 47), LGRN); p.rect((0, 0, 47, 22), LBLUE); tree(p, 42, 26, 20, GRN, BRN); p.rect((0, 36, 47, 47), GREY); p.rect((0, 41, 47, 42), YEL); p.line([(31, 13), (37, 38)], INK, 2); p.line([(28, 13), (34, 12)], INK, 2); p.rect((11, 36, 36, 38), TEAL); p.circle(11, 39, 3, INK); p.circle(37, 39, 3, INK); head(p, 19, 7, 4, SKIN, INK, hat=WHT); p.rrect((14, 12, 24, 24), 2, PURP); p.line([(22, 15), (30, 14)], PURP, 3); p.rect((29, 13, 31, 15), SKIN); p.line([(17, 24), (16, 35)], NAVY, 3); p.line([(21, 24), (23, 35)], NAVY, 3); p.rect((14, 34, 19, 36), RED); p.rect((21, 34, 26, 36), RED); p.rrect((9, 13, 15, 23), 2, ORG)


def headphones_ride(p):
    p.rect((0, 0, 47, 47), TEAL); p.rrect((2, 3, 45, 24), 4, SKY); [p.rect((x, 24 - h, x + 7, 24), c) for x, h, c in ((4, 9, LPURP), (13, 13, PURP), (32, 11, LPURP), (40, 7, PURP))]; head(p, 23, 22, 9, TAN, DBRN, 'long'); p.chord((7, 32, 39, 62), 180, 360, RED); p.arc((11, 9, 35, 34), 180, 360, INK, 3); p.rrect((9, 18, 14, 28), 2, ORG); p.rrect((32, 18, 37, 28), 2, ORG); [p.art(x, y, ('..##', '.###', '.#..', '.#..', '##..', '##..'), YEL) for x, y in ((2, 29), (41, 27), (3, 7), (40, 6))]; p.rect((19, 21, 21, 21), INK); p.rect((26, 21, 28, 21), INK)


def reading_ride(p):
    p.rect((0, 0, 47, 47), LPURP); p.rrect((4, 2, 43, 17), 3, NAVY); [p.line([(x, y), (x + 7, y)], YEL, 1) for x, y in ((7, 6), (20, 10), (32, 7), (11, 14), (30, 13))]; p.rect((0, 33, 47, 47), BLUE); p.rect((0, 33, 47, 34), NAVY); head(p, 23, 14, 7, SKIN, RUST, 'bun'); p.rrect((13, 22, 34, 47), 4, GRN); p.poly([(7, 25), (23, 28), (23, 44), (7, 41)], ORG); p.poly([(40, 25), (24, 28), (24, 44), (40, 41)], RED); p.poly([(9, 23), (23, 26), (23, 28), (7, 25)], WHT); p.poly([(38, 23), (24, 26), (24, 28), (40, 25)], WHT); p.rect((11, 31, 18, 32), YEL); p.rect((30, 32, 35, 33), YEL); [p.rrect((x, 33, x + 4, 38), 1, SKIN) for x in (5, 38)]; p.rect((15, 13, 31, 14), SKIN); p.rect((17, 14, 21, 16), INK); p.rect((25, 14, 29, 16), INK); p.rect((18, 15, 20, 15), WHT); p.rect((26, 15, 28, 15), WHT)


def metro_tunnel(p):
    for r, c in ((40, DBRN), (30, BRN), (23, DBRN), (17, RUST), (11, ORG), (6, YEL), (3, WHT)): p.circle(23, 24, r, c)
    p.poly([(21, 26), (26, 26), (41, 47), (6, 47)], INK); p.line([(22, 27), (13, 47)], GREY, 1); p.line([(25, 27), (34, 47)], GREY, 1); [p.rect((23 - w, y, 24 + w, y + 1), RUST) for w, y in ((3, 30), (6, 35), (10, 41))]
    for k, r in ((1, 15), (1, 21), (2, 28)): [p.rect((round(23 + s * r) - (s < 0) * k, 20 - r // 6, round(23 + s * r) + (s > 0) * k, 21 + k - r // 6), YEL) for s in (-1, 1)]
    p.line([(0, 8), (20, 22)], TEAL, 1); p.line([(47, 8), (27, 22)], TEAL, 1); p.circle(23, 8, 2, RED)


def mind_gap(p):
    p.rect((0, 0, 47, 14), BLUE); p.rect((0, 12, 47, 14), NAVY); p.rect((8, 0, 20, 12), LBLUE); p.rect((27, 0, 39, 12), LBLUE); p.rect((0, 14, 47, 20), INK); p.rect((0, 21, 47, 47), GREY); p.rect((0, 21, 47, 24), YEL); [p.circle(x, 27, 1, WHT) for x in range(3, 48, 5)]; 
    for x, c in ((13, RED), (23, RED)): p.rrect((x, 29, x + 7, 44), 3, c); p.rect((x + 1, 36, x + 6, 37), WHT); p.rect((x + 2, 31, x + 5, 32), WHT); p.rect((x, 42, x + 7, 44), DRED)
    p.rect((14, 44, 19, 47), NAVY); p.rect((24, 44, 29, 47), NAVY); p.poly([(36, 30), (44, 30), (40, 22)], ORG); p.rect((39, 30, 41, 38), ORG); p.poly([(36, 15), (44, 15), (40, 20)], ORG)


def next_buses(p):
    p.rect((0, 0, 47, 47), LBLUE); p.rect((9, 0, 10, 5), GREY); p.rect((37, 0, 38, 5), GREY); p.rrect((1, 4, 46, 43), 2, INK); p.rect((3, 6, 44, 12), BLUE); p.rect((6, 8, 15, 9), WHT); p.rect((24, 8, 36, 9), WHT)
    for i, (n, c, w, m, e) in enumerate((('12', RED, 12, '2', LGRN), ('7', GRN, 15, '5', LGRN), ('34', PURP, 10, '9', YEL), ('5', ORG, 14, '15', YEL))): y = 15 + i * 7; p.rect((4, y - 1, 12, y + 5), c); p.txt(5 if len(n) > 1 else 7, y, n, WHT); p.rect((15, y + 1, 15 + w, y + 2), YEL); p.txt(36 if len(m) > 1 else 40, y, m, e)
    p.rect((12, 44, 35, 47), GREY)


def by_the_window(p):
    p.rect((0, 0, 47, 47), GRN); p.rrect((3, 2, 44, 32), 5, WHT); p.rrect((6, 5, 41, 29), 3, SKY); p.ell((2, 20, 30, 40), LGRN); p.ell((22, 17, 52, 40), LGRN); p.rect((0, 30, 47, 32), WHT); p.rect((0, 33, 47, 47), GRN); p.rect((12, 14, 20, 21), RED); p.poly([(10, 14), (22, 14), (16, 8)], BRN); p.rect((15, 17, 17, 21), WHT); cloud(p, 29, 12, WHT); head(p, 37, 24, 7, SKIN, INK, mouth=None); p.chord((26, 30, 50, 54), 180, 360, ORG); p.rrect((-4, 26, 12, 47), 4, BLUE); p.rect((-4, 26, 12, 30), WHT); [p.rect((x, 36, x + 1, 37), YEL) for x in (3, 8)]; p.rect((3, 42, 4, 43), YEL); p.rect((8, 42, 9, 43), YEL); p.rect((32, 27, 35, 27), RED)


def travel_mug(p):
    p.rect((0, 0, 47, 47), YEL); p.poly([(0, 30), (47, 22), (47, 47), (0, 47)], ORG); p.poly([(14, 15), (33, 15), (30, 45), (17, 45)], TEAL); p.rrect((12, 10, 35, 16), 2, INK); p.rect((20, 7, 27, 10), INK); p.poly([(15, 24), (32, 24), (31, 35), (16, 35)], BRN); p.circle(23, 29, 4, CREAM); p.ell((22, 27, 24, 31), BRN); steam(p, (21, 27), 7, 7, WHT); p.rrect((36, 25, 46, 42), 1, RED); p.rect((38, 28, 44, 32), WHT); p.rect((38, 36, 44, 37), YEL); ring(p, 6, 36, 4, GREY, 2); p.rect((5, 40, 7, 46), GREY); p.rect((7, 43, 9, 44), GREY)


def taxi_rank(p):
    p.rect((0, 0, 47, 47), LPURP); [p.rect((x, 6 + h, x + 9, 24), PURP) for x, h in ((0, 4), (11, 0), (24, 7), (36, 2))]; [p.rect((x, y, x + 1, y + 1), YEL) for x, y in ((3, 13), (6, 17), (14, 9), (17, 14), (39, 11), (43, 15))]; p.rect((0, 24, 47, 47), GREY)
    for y in (25, 39):
        for x in (-10, 20): p.rrect((x, y, x + 26, y + 6), 2, GOLD); p.poly([(x + 5, y), (x + 20, y), (x + 17, y - 6), (x + 8, y - 6)], GOLD); p.poly([(x + 7, y - 1), (x + 18, y - 1), (x + 16, y - 4), (x + 9, y - 4)], LBLUE); p.rect((x + 10, y - 9, x + 15, y - 7), WHT); [p.rect((x + 1 + k * 4, y + 2, x + 2 + k * 4, y + 3), INK) for k in range(6)]; [p.circle(x + k, y + 6, 2, INK) for k in (5, 20)]


def level_crossing(p):
    p.rect((0, 0, 47, 47), SKY); p.rect((0, 24, 47, 47), LGRN); p.poly([(16, 47), (31, 47), (28, 24), (19, 24)], GREY); p.rect((0, 11, 29, 26), RED); p.poly([(29, 11), (38, 18), (38, 26), (29, 26)], RED); [p.rect((x, 14, x + 5, 19), LBLUE) for x in (2, 10, 18)]; p.poly([(29, 14), (34, 18), (29, 18)], LBLUE); p.rect((0, 21, 38, 22), YEL); [p.circle(x, 27, 2, INK) for x in (4, 12, 22, 33)]; p.rect((0, 29, 47, 30), BRN); p.rect((3, 34, 47, 37), WHT); [p.poly([(x, 34), (x + 4, 34), (x + 2, 37), (x - 2, 37)], RED) for x in range(8, 47, 9)]
    p.rect((3, 20, 5, 46), INK); p.line([(0, 15), (9, 24)], WHT, 2); p.line([(9, 15), (0, 24)], WHT, 2); p.circle(2, 29, 2, RED); p.circle(7, 29, 2, INK); p.rect((1, 43, 8, 47), BRN)


def cable_car(p):
    p.rect((0, 0, 47, 47), CORAL); p.circle(37, 13, 5, YEL); p.poly([(0, 47), (0, 25), (14, 38), (20, 47)], DGRN); p.rect((0, 40, 47, 47), TEAL); p.poly([(0, 47), (0, 27), (15, 40), (20, 47)], DGRN); [p.rect((x, 40 - h, x + 4, 41), PURP) for x, h in ((24, 7), (30, 11), (36, 6), (42, 9))]; p.line([(0, 2), (47, 12)], INK, 2); p.line([(20, 7), (20, 14)], INK, 2); p.rect((17, 5, 24, 7), GREY); p.rrect((8, 13, 33, 33), 4, WHT); p.rect((8, 25, 33, 29), RED); p.rect((11, 17, 18, 24), NAVY); p.rect((22, 17, 30, 24), NAVY); p.circle(15, 21, 2, SKIN); p.rect((13, 23, 17, 24), YEL); p.circle(26, 21, 2, SKIN); p.rect((24, 23, 28, 24), ORG); p.line([(2, 11), (4, 13), (6, 11)], WHT, 1)


def funicular(p):
    p.rect((0, 0, 47, 47), SKY); p.poly([(0, 47), (47, 14), (47, 47)], GRN); p.poly([(0, 41), (47, 8), (47, 14), (0, 47)], BRN); [p.line([(x, 46 - x * .7), (x - 2, 42 - x * .7)], LGREY, 1) for x in range(3, 48, 5)]; [p.rect((x, y, x + 5, y + 6), c) for x, y, c in ((28, 38, CORAL), (37, 31, YEL), (18, 42, WHT), (40, 41, CORAL))]; [p.poly([(x - 1, y), (x + 6, y), (x + 2, y - 4)], RED) for x, y in ((28, 38), (37, 31), (18, 42), (40, 41))]; cloud(p, 11, 9, WHT)
    for i in range(3): x, y = 9 + i * 9, 25 - i * 7; p.rect((x, y, x + 9, y + 12), RED if i % 2 == 0 else ORG); p.rect((x + 2, y + 2, x + 7, y + 7), LBLUE); p.rect((x, y - 1, x + 9, y), INK)
    p.circle(13, 38, 2, INK); p.circle(32, 24, 2, INK)


def busker(p):
    tiles(p, (0, 0, 47, 47), 8, YEL, GOLD); p.rect((0, 38, 47, 47), GREY); p.rrect((33, 5, 45, 20), 1, TEAL); p.rect((35, 8, 43, 9), WHT); p.circle(39, 14, 3, RED); head(p, 18, 10, 5, SKIN, BRN, 'beard', hat=RED); p.rrect((11, 16, 25, 30), 2, NAVY); p.rect((12, 30, 16, 41), BRN); p.rect((20, 30, 24, 41), BRN); p.rect((10, 41, 16, 42), INK); p.rect((20, 41, 26, 42), INK); p.ell((14, 21, 24, 31), ORG); p.ell((21, 20, 29, 28), ORG); p.circle(20, 26, 2, INK); p.line([(25, 24), (37, 17)], DBRN, 2); p.rect((36, 15, 39, 18), DBRN); p.rect((22, 24, 24, 26), SKIN); p.rect((32, 20, 34, 21), SKIN); p.poly([(28, 38), (46, 38), (44, 45), (30, 45)], RED); p.rect((28, 38, 46, 39), DRED); [p.circle(x, 41, 1, GOLD) for x in (33, 37, 41)]; [p.art(x, y, ('.##', '.#.', '##.', '##.'), PURP) for x, y in ((3, 4), (4, 14), (28, 4))]


def wet_umbrellas(p):
    p.rect((0, 0, 47, 47), TEAL); p.rect((0, 40, 47, 47), DGRN); p.ell((6, 41, 42, 47), SKY)
    for x, c, d in ((11, RED, DRED), (24, YEL, GOLD), (37, PURP, DPURP)): p.tube([(x, 12), (x, 5), (x + 4, 4), (x + 5, 7)], BRN, 2); p.poly([(x - 5, 13), (x + 5, 13), (x + 2, 33), (x, 38), (x - 2, 33)], c); p.line([(x - 2, 14), (x, 35)], d, 1); p.line([(x + 3, 14), (x + 1, 32)], d, 1); p.rect((x - 4, 21, x + 4, 22), WHT); drop(p, x, 42, 1, BLUE); p.dot(x - 5, 33, SKY)
    p.rect((3, 29, 45, 30), GREY); p.rect((2, 29, 3, 44), GREY); p.rect((44, 29, 45, 44), GREY)


def car_pool(p):
    p.rect((0, 0, 47, 47), LBLUE); p.rect((0, 38, 47, 47), GREY); p.rrect((3, 20, 44, 40), 4, BLUE); p.poly([(7, 21), (40, 21), (34, 4), (13, 4)], BLUE); p.poly([(10, 20), (37, 20), (32, 7), (15, 7)], SKY)
    for x, h, s, c in ((16, BRN, SKIN, RED), (23, YEL, TAN, GRN), (31, INK, SKIN, ORG)): p.circle(x, 13, 3, s); p.chord((x - 3, 9, x + 3, 15), 180, 360, h); p.rect((x - 3, 17, x + 3, 20), c)
    p.circle(8, 27, 3, YEL); p.circle(39, 27, 3, YEL); p.rect((14, 26, 33, 31), INK); [p.rect((15, y, 32, y), GREY) for y in (27, 29)]; p.rect((3, 34, 44, 37), LGREY); p.rect((18, 33, 29, 37), WHT); p.rect((5, 40, 11, 44), INK); p.rect((36, 40, 42, 44), INK)


def last_metro(p):
    p.rect((0, 0, 47, 47), DPURP); p.circle(9, 8, 5, YEL); p.circle(6, 7, 4, DPURP); p.sparks(((20, 9), (29, 4), (44, 7)), WHT); p.rect((4, 17, 30, 42), TEAL); p.rect((4, 17, 30, 23), RED); p.txt(7, 18, 'METRO', WHT); p.poly([(7, 42), (27, 42), (23, 26), (11, 26)], INK); [p.rect((11 - k, 28 + k * 4, 23 + k, 29 + k * 4), ORG) for k in range(4)]; p.rect((0, 42, 47, 47), GREY); p.rect((40, 17, 41, 43), INK); p.circle(40, 16, 3, YEL); p.circle(34, 29, 3, SKIN); p.chord((30, 25, 38, 31), 180, 360, BRN); p.rect((31, 33, 37, 39), ORG); p.rect((32, 39, 33, 44), NAVY); p.rect((35, 39, 36, 44), NAVY)


BACK = {k[len(P):]: SKY for k in NAMES} | {'metro-tunnel': DBRN}

if __name__ == '__main__': run(NAMES, BACK, globals(), 'commute', P)

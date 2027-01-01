"""Draws the twenty-six pictures that bring the Delivery theme to fifty levels (LevelSources/delivery), one pixel per cube.

The rest of a parcel's journey: the van, the scooter, the cargo bike, the drone, the conveyor belt, the scanner, the scales,
the parcel lockers, the lift, the dog behind the gate, the neighbour who takes it in, flowers, pizza and a piano. All of them
are this project's own drawings (no company's van, uniform or mark, no outside artwork); people are nobody in particular. The
theme places them by measured difficulty.

    python3 Tools/level-art/draw_delivery_to_50.py LevelSources/delivery

Needs Pillow.
"""
from fifty import *

P = 'dlv-'
NAMES = {P + k: v for k, v in {
    'delivery-van': 'Van Full of Parcels', 'courier-scooter': 'Courier on a Scooter', 'cargo-bike': 'Parcels by Cargo Bike', 'parcel-drone': 'Parcel by Drone', 'conveyor-belt': 'Sorting Belt', 'parcel-scanner': 'Scanning the Parcel', 'parcel-scales': 'Weighing the Parcel',
    'parcel-locker': 'Parcel Lockers', 'dog-at-gate': 'Dog Behind the Gate', 'neighbour-parcel': 'Left with the Neighbour', 'flower-delivery': 'Flower Delivery', 'pizza-box': 'Pizza at the Door', 'door-camera': 'Courier on the Door Camera', 'forklift': 'Forklift and Pallet', 'cold-box': 'Cold Delivery Box',
    'rainy-delivery': 'Delivery in the Rain', 'parcel-plane': 'Parcels by Plane', 'cargo-ship-boxes': 'Containers at Sea', 'gift-wrap-desk': 'Gift-Wrapping Desk', 'piano-delivery': 'Piano Delivery', 'parcel-string': 'Parcel Tied with String', 'house-number': 'Looking for Number Seven',
    'grocery-delivery': 'Groceries at the Door', 'rating-stars': 'Five Stars for the Courier', 'cat-in-box': 'Cat in the Empty Box', 'delivery-robot': 'Delivery Robot'}.items()}


def parcel(p, x0, y0, x1, y1, c=TAN, d=BRN, tape=CREAM, mark=None):        # a box seen from the front
    m = (x0 + x1) // 2; p.rect((x0, y0, x1, y1), c); p.rect((x0, y0, x1, y0), d); p.rect((m - 1, y0, m + 1, y0 + (y1 - y0) // 2), tape)
    if mark: p.rect((x1 - 4, y1 - 3, x1 - 1, y1 - 1), mark)


def delivery_van(p):
    p.rect((0, 0, 47, 35), SKY); p.rect((0, 36, 47, 47), GREY); [p.rect((x, 42, x + 6, 43), WHT) for x in (3, 18, 33)]; p.rrect((1, 7, 33, 37), 2, WHT); p.rect((4, 10, 28, 33), NAVY); parcel(p, 5, 22, 15, 33, TAN, BRN, CREAM, RED); parcel(p, 17, 24, 27, 33, TAN, BRN, CREAM, RED); parcel(p, 8, 14, 17, 21, ORG, BRN); parcel(p, 19, 16, 26, 23, ORG, BRN)
    p.poly([(33, 15), (41, 15), (46, 25), (46, 37), (33, 37)], ORG); p.poly([(35, 17), (40, 17), (43, 24), (35, 24)], SKY); p.rect((1, 34, 46, 37), ORG); p.rect((44, 29, 46, 31), YEL); [(p.circle(x, 38, 4, INK), p.circle(x, 38, 1, WHT)) for x in (10, 38)]


def courier_scooter(p):
    p.rect((0, 0, 47, 47), CREAM); [p.rect((x, 30 - h, x + 7, 38), LPURP) for x, h in ((0, 18), (9, 10), (38, 22))]; p.rect((0, 39, 47, 47), GREY); [p.rect((x, 44, x + 6, 44), WHT) for x in (2, 17, 32)]; p.rrect((3, 12, 17, 26), 1, RED); p.rect((3, 15, 17, 16), DRED); p.rect((7, 19, 13, 22), WHT); p.poly([(4, 28), (22, 28), (26, 35), (34, 35), (36, 20), (39, 20), (39, 38), (6, 38)], TEAL); p.rect((10, 26, 22, 28), INK)
    p.circle(11, 39, 5, INK); p.circle(11, 39, 2, LGREY); p.circle(38, 39, 5, INK); p.circle(38, 39, 2, LGREY); p.tube([(20, 25), (23, 16)], ORG, 7); p.line([(24, 17), (35, 20)], ORG, 3); p.line([(20, 26), (29, 27), (29, 35)], NAVY, 4); p.line([(33, 18), (38, 18)], INK, 2); p.circle(25, 8, 6, ORG); p.chord((21, 5, 33, 14), 290, 90, INK); p.rect((38, 22, 41, 24), YEL); [p.line([(0, y), (4, y)], WHT, 1) for y in (30, 34)]


def cargo_bike(p):
    p.rect((0, 0, 47, 47), SKY); tree(p, 5, 36, 22, GRN, BRN); p.rect((0, 36, 47, 47), LGRN); p.rect((0, 42, 47, 47), GREY); ring(p, 10, 36, 7, INK, 2); ring(p, 41, 38, 5, INK, 2); p.line([(10, 36), (15, 25), (20, 36), (10, 36)], RED, 2); p.line([(20, 36), (41, 38)], RED, 2); p.line([(23, 36), (23, 21)], RED, 2); p.rect((12, 23, 18, 24), INK); p.line([(20, 21), (25, 21)], INK, 2); p.poly([(25, 27), (44, 27), (42, 36), (27, 36)], BRN); parcel(p, 26, 17, 34, 27, TAN, BRN); parcel(p, 36, 19, 43, 27, ORG, BRN); parcel(p, 29, 10, 38, 17, ORG, BRN)
    p.tube([(15, 22), (17, 15)], BLUE, 5); p.line([(17, 16), (23, 20)], SKIN, 2); p.line([(15, 23), (20, 28), (19, 35)], NAVY, 3); head(p, 17, 9, 4, SKIN, BRN, hat=YEL)


def parcel_drone(p):
    p.rect((0, 0, 47, 47), LBLUE); cloud(p, 9, 32, WHT); p.ell((-8, 38, 56, 64), LGRN); p.rect((32, 34, 44, 44), WHT); p.poly([(30, 35), (46, 35), (38, 27)], RED); p.rect((36, 38, 40, 44), BRN); p.line([(5, 9), (42, 9)], INK, 2); [p.rect((x, 5, x + 2, 9), INK) for x in (6, 39)]; [p.ell((x, 2, x + 14, 5), GREY) for x in (0, 33)]; p.rrect((14, 5, 33, 15), 3, ORG); p.rect((14, 9, 33, 10), YEL); p.circle(23, 13, 2, INK); p.line([(17, 15), (17, 19)], INK, 1); p.line([(30, 15), (30, 19)], INK, 1)
    parcel(p, 14, 19, 33, 33, TAN, BRN, CREAM, RED); p.circle(18, 7, 1, LGRN); p.circle(29, 7, 1, RED); p.sparks(((40, 18), (6, 18)), YEL)


def conveyor_belt(p):
    p.rect((0, 0, 47, 47), TEAL); p.rect((0, 0, 47, 5), DGRN); [p.rect((x, 5, x + 5, 13), YEL) for x in (6, 36)]; p.rrect((0, 24, 47, 33), 4, INK); [(p.circle(x, 29, 3, GREY), p.circle(x, 29, 1, WHT)) for x in range(5, 48, 9)]; parcel(p, 2, 13, 13, 24, TAN, BRN, CREAM, RED); parcel(p, 17, 9, 31, 24, GOLD, BRN, CREAM, BLUE); parcel(p, 35, 15, 45, 24, TAN, BRN, CREAM, RED); p.rect((6, 34, 9, 47), GREY); p.rect((38, 34, 41, 47), GREY); p.poly([(14, 38), (27, 38), (27, 35), (34, 41), (27, 46), (27, 43), (14, 43)], ORG)


def parcel_scanner(p):
    p.rect((0, 0, 47, 47), LPURP); p.poly([(4, 23), (40, 23), (44, 46), (0, 46)], TAN); p.rect((4, 23, 40, 24), BRN); p.rect((9, 28, 34, 43), WHT); x = 11
    for w in (2, 1, 3, 1, 2, 1, 1, 3, 1):
        p.rect((x, 30, x + w - 1, 38), INK); x += w + 1
    p.rect((11, 40, 26, 41), GREY); p.rect((8, 34, 35, 35), RED); p.poly([(27, 2), (40, 2), (43, 8), (38, 15), (25, 12)], NAVY); p.poly([(25, 8), (29, 9), (27, 16), (23, 14)], INK); p.poly([(37, 8), (46, 8), (47, 24), (41, 24)], NAVY); p.rect((31, 4, 37, 7), LGRN); arm(p, 44, 17, 'r', SKIN, ORG, 6, None, 2); p.line([(24, 16), (18, 27)], CORAL, 1); p.line([(26, 16), (28, 27)], CORAL, 1); p.sparks(((7, 7), (13, 14), (6, 17)), WHT)


def parcel_scales(p):
    p.rect((0, 0, 47, 47), LGRN); p.rect((0, 41, 47, 47), BRN); parcel(p, 9, 6, 32, 25, TAN, BRN, CREAM, RED); p.line([(9, 15), (32, 15)], CREAM, 1); p.rect((3, 26, 38, 29), LGREY); p.rect((18, 29, 23, 33), GREY); p.poly([(4, 33), (37, 33), (40, 42), (1, 42)], BLUE); p.rect((10, 35, 31, 40), INK); p.txt(13, 36, '2 7', YEL); p.rect((20, 39, 20, 39), YEL); p.rect((41, 10, 42, 41), GREY); p.circle(41, 9, 5, WHT); p.circle(41, 9, 3, RED); p.line([(41, 9), (43, 7)], WHT, 1)


def parcel_locker(p):
    p.rect((0, 0, 47, 47), SKY); p.rect((0, 42, 47, 47), GREY); p.rect((1, 3, 46, 43), NAVY); cs = [YEL, YEL, ORG, YEL, YEL, YEL, ORG, YEL, YEL]; k = 0
    for i in range(3):
        for j in range(3):
            x, y = 3 + i * 15, 6 + j * 12
            if (i, j) == (1, 1): p.rect((x, y, x + 12, y + 10), INK); p.rect((x + 1, y + 2, x + 11, y + 8), LBLUE); p.rect((x + 3, y + 4, x + 9, y + 6), GRN)
            elif (i, j) == (2, 1): p.rect((x, y, x + 12, y + 10), INK); parcel(p, x + 2, y + 3, x + 10, y + 10, TAN, BRN); p.poly([(x + 12, y), (x + 14, y + 2), (x + 14, y + 12), (x + 12, y + 10)], GOLD)
            else: p.rect((x, y, x + 12, y + 10), cs[k]); p.rect((x + 10, y + 4, x + 11, y + 6), INK); p.rect((x + 2, y + 2, x + 4, y + 3), WHT)
            k += 1


def dog_at_gate(p):
    p.rect((0, 0, 47, 29), SKY); p.rect((0, 30, 47, 47), LGRN); p.ell((11, 12, 35, 36), BRN); p.ell((6, 11, 15, 30), DBRN); p.ell((31, 11, 40, 30), DBRN); p.ell((16, 22, 30, 36), CREAM); p.rect((17, 19, 19, 22), INK); p.rect((27, 19, 29, 22), INK); p.ell((20, 23, 26, 27), INK); p.rect((19, 30, 27, 34), RED); p.rect((20, 30, 26, 30), WHT); p.rect((11, 36, 35, 47), BRN)
    [(p.rect((x, 30, x + 3, 47), WHT), p.poly([(x, 30), (x + 1, 27), (x + 2, 27), (x + 3, 30)], WHT)) for x in range(0, 48, 7)]; p.rect((0, 33, 47, 35), WHT); p.rect((0, 42, 47, 44), WHT); p.rrect((29, 1, 47, 9), 1, YEL); p.txt(31, 3, 'WOOF', RED); parcel(p, 1, 1, 10, 9, TAN, BRN)


def neighbour_parcel(p):
    p.rect((0, 0, 47, 47), CREAM); p.rect((0, 41, 47, 47), GREY); p.rect((2, 5, 20, 42), TEAL); p.rect((4, 7, 18, 42), INK); p.rect((27, 5, 45, 42), ORG); p.rect((29, 7, 43, 42), RED); p.rect((31, 10, 41, 20), DRED); p.rect((31, 25, 41, 37), DRED); p.circle(31, 24, 1, YEL); p.rect((34, 2, 38, 4), INK); p.rect((9, 2, 13, 4), INK); head(p, 11, 16, 5, SKIN, LGREY, 'bun'); p.rrect((4, 22, 18, 40), 2, PURP); parcel(p, 5, 26, 17, 36, TAN, BRN, CREAM, RED); p.rect((4, 30, 6, 32), SKIN); p.rect((16, 30, 18, 32), SKIN); p.rect((31, 13, 38, 19), YEL); p.line([(32, 15), (37, 15)], INK, 1); p.line([(32, 17), (35, 17)], INK, 1)


def flower_delivery(p):
    p.rect((0, 0, 47, 47), LBLUE); p.poly([(10, 24), (37, 24), (28, 46), (19, 46)], CREAM); p.poly([(10, 24), (24, 32), (19, 46)], WHT); p.rect((17, 36, 30, 38), RED); [p.line([(24, 30), (x, y)], GRN, 2) for x, y in ((12, 14), (24, 8), (36, 14))]
    for x, y, c, d in ((12, 12, PINK, YEL), (24, 7, RED, DRED), (36, 12, YEL, ORG), (18, 18, PURP, YEL), (30, 18, WHT, GOLD), (24, 22, ORG, RED)): [p.circle(round(a), round(b), 2, c) for a, b in (at(x, y, k, 3) for k in range(0, 360, 60))]; p.circle(x, y, 2, d)
    leaf(p, 10, 22, -8, -3, GRN); leaf(p, 37, 22, 8, -3, GRN); arm(p, 24, 41, 'b', SKIN, BLUE, 9, None, 3); p.poly([(37, 30), (46, 28), (47, 37), (38, 39)], WHT); p.heart(39, 31, RED)


def pizza_box(p):
    p.rect((0, 0, 47, 47), TEAL); p.rect((3, 0, 44, 47), BRN); p.rect((6, 2, 41, 47), ORG); p.rect((10, 5, 21, 19), RUST); p.rect((26, 5, 37, 19), RUST); p.circle(38, 24, 1, YEL); p.poly([(6, 17), (41, 17), (46, 31), (1, 31)], WHT); p.ell((9, 18, 38, 30), GOLD); p.ell((11, 19, 36, 29), YEL); [p.ell((x, y, x + 4, y + 2), RED) for x, y in ((15, 21), (25, 20), (20, 24), (29, 24), (14, 25), (24, 27))]; p.rect((1, 31, 46, 35), RED); steam(p, (12, 23, 34), 15, 10, CREAM); [p.rrect((x, 29, x + 6, 37), 2, SKIN) for x in (3, 38)]; p.rect((2, 37, 9, 47), BLUE); p.rect((38, 37, 45, 47), BLUE); p.rect((13, 41, 34, 47), DGRN); p.rect((16, 43, 31, 44), LGRN)


def door_camera(p):
    bricks(p, (0, 0, 47, 47), CORAL, RED); p.rrect((3, 2, 32, 45), 3, INK); p.circle(17, 23, 13, SKY); head(p, 17, 19, 6, SKIN, BRN, hat=ORG); p.chord((7, 25, 27, 46), 180, 360, ORG); p.rect((6, 36, 29, 39), INK); parcel(p, 12, 28, 23, 35, TAN, BRN); ring(p, 17, 23, 14, GREY, 2); p.circle(8, 6, 1, RED); p.rect((13, 5, 24, 6), GREY); p.circle(17, 41, 2, LGRN); p.rect((36, 10, 45, 32), GOLD); p.rect((38, 12, 43, 18), WHT); p.circle(40, 25, 3, RED); p.circle(40, 25, 1, WHT)


def forklift(p):
    p.rect((0, 0, 47, 38), LGREY); p.rect((0, 39, 47, 47), GREY); [p.rect((x, 2, x + 9, 5), YEL) for x in (3, 19, 35)]; p.rect((25, 6, 27, 40), INK); p.rect((28, 34, 46, 36), INK); p.rect((30, 31, 46, 33), BRN); parcel(p, 30, 20, 37, 31, TAN, DBRN); parcel(p, 39, 20, 46, 31, TAN, DBRN); parcel(p, 33, 10, 43, 20, TAN, DBRN, CREAM, RED); p.rect((3, 24, 24, 38), ORG); p.rect((3, 28, 10, 38), RED); p.line([(6, 24), (9, 9)], INK, 2); p.line([(20, 24), (18, 9)], INK, 2); p.rect((7, 8, 20, 10), INK); p.circle(8, 40, 4, INK); p.circle(8, 40, 1, YEL); p.circle(21, 40, 4, INK); p.circle(21, 40, 1, YEL)
    p.circle(13, 15, 3, SKIN); p.chord((9, 10, 17, 18), 180, 360, YEL); p.rect((11, 19, 16, 26), BLUE); p.line([(14, 21), (20, 22)], BLUE, 2)


def cold_box(p):
    p.rect((0, 0, 47, 47), BLUE); [p.line([at(x, y, a, 4), at(x, y, a + 180, 4)], LBLUE, 1) for x, y in ((6, 7), (41, 7), (6, 30), (42, 31)) for a in (0, 60, 120)]; p.poly([(6, 20), (41, 20), (38, 45), (9, 45)], WHT); p.rect((4, 17, 43, 21), TEAL); p.rect((9, 29, 38, 37), SKY)
    p.rect((11, 7, 16, 17), WHT); p.rect((11, 7, 16, 9), RED); p.ell((18, 9, 27, 18), RED); p.rect((21, 7, 23, 9), GRN); p.poly([(29, 17), (31, 5), (34, 5), (36, 17)], ORG); p.poly([(30, 5), (35, 5), (33, 1)], GRN); [p.line([at(23, 33, a, 3), at(23, 33, a + 180, 3)], BLUE, 1) for a in (0, 60, 120)]; p.rect((12, 32, 17, 33), WHT); p.rect((30, 32, 35, 33), WHT); p.rect((4, 17, 43, 18), DGRN)


def rainy_delivery(p):
    p.rect((0, 0, 47, 47), LPURP); cloud(p, 11, 8, GREY); cloud(p, 37, 7, GREY); [p.line([(x, y), (x - 2, y + 4)], BLUE, 1) for x, y in ((6, 12), (43, 11), (3, 24), (45, 23), (39, 19), (5, 36), (43, 35), (9, 18), (40, 28))]; p.rect((0, 43, 47, 47), PURP); p.ell((6, 42, 42, 47), SKY); p.chord((8, 4, 39, 32), 180, 360, RED); [p.poly([(23, 4), (x, 18), (x + 5, 18)], YEL) for x in (13, 29)]; p.rect((23, 2, 24, 30), INK)
    head(p, 18, 22, 4, SKIN, INK, hat=None); p.rrect((11, 27, 25, 38), 2, YEL); p.rect((13, 38, 17, 44), NAVY); p.rect((19, 38, 23, 44), NAVY); p.rect((12, 43, 17, 45), GRN); p.rect((19, 43, 24, 45), GRN); parcel(p, 24, 28, 36, 37, TAN, BRN, CREAM); p.rect((22, 27, 25, 30), SKIN)


def parcel_plane(p):
    p.rect((0, 0, 47, 47), SKY); cloud(p, 10, 44, WHT); cloud(p, 39, 10, WHT); p.poly([(2, 12), (8, 12), (14, 22), (5, 23)], RED); p.rrect((4, 20, 43, 32), 6, WHT); p.poly([(5, 27), (43, 27), (38, 32), (10, 32)], RED); p.poly([(37, 22), (41, 22), (43, 26), (37, 26)], NAVY); [p.circle(x, 24, 1, BLUE) for x in (22, 27, 32)]; p.poly([(18, 28), (29, 28), (17, 42), (11, 42)], ORG); p.poly([(20, 20), (28, 20), (20, 10), (16, 10)], ORG); p.rect((18, 35, 24, 38), INK); p.rect((9, 22, 16, 31), INK); parcel(p, 10, 24, 15, 31, TAN, BRN)
    parcel(p, 31, 37, 39, 44, TAN, BRN); p.chord((29, 33, 41, 41), 180, 360, YEL); p.rect((29, 37, 30, 37), YEL)


def cargo_ship_boxes(p):
    p.rect((0, 0, 47, 47), CORAL); p.circle(37, 9, 5, YEL); cs = (RED, BLUE, GRN, YEL, ORG, TEAL)
    for j in range(4):
        for i in range(4):
            if j == 0 and i in (0, 3): continue
            x, y = 2 + i * 8, 9 + j * 5; p.rect((x, y, x + 7, y + 4), cs[(i * 2 + j * 3) % 6]); p.rect((x, y + 4, x + 7, y + 4), INK); p.rect((x + 7, y, x + 7, y + 4), INK); p.rect((x + 3, y + 1, x + 3, y + 2), WHT)
    p.rect((36, 14, 43, 29), WHT); p.rect((34, 14, 45, 18), WHT); p.rect((36, 15, 43, 16), NAVY); p.rect((38, 8, 41, 14), RED); p.poly([(0, 29), (47, 29), (43, 40), (4, 40)], NAVY); p.poly([(2, 35), (45, 35), (43, 40), (4, 40)], DRED); p.rect((0, 40, 47, 47), BLUE); [p.arc((x, 39, x + 7, 44), 180, 360, WHT, 1) for x in range(0, 48, 8)]; [p.rect((x, 45, x + 5, 45), SKY) for x in (5, 22, 37)]


def gift_wrap_desk(p):
    p.rect((0, 0, 47, 47), PINK); p.rect((0, 32, 47, 47), BRN); p.rect((0, 32, 47, 33), GOLD); gift(p, (12, 17, 32, 38), BLUE, YEL); [p.circle(x, y, 1, WHT) for x, y in ((15, 28), (18, 35), (27, 29), (30, 35), (27, 19), (15, 20))]
    for i, c in enumerate((RED, GRN, PURP)): p.rect((3 + i * 1, 2, 4 + i, 2), c)
    p.rect((35, 4, 45, 9), RED); p.rect((35, 11, 45, 16), GRN); p.rect((35, 18, 45, 23), YEL); [p.rect((34, y, 35, y + 5), WHT) for y in (4, 11, 18)]; [p.rect((45, y, 46, y + 5), WHT) for y in (4, 11, 18)]; p.line([(3, 43), (12, 40)], LGREY, 2); p.line([(3, 40), (12, 43)], LGREY, 2); ring(p, 2, 39, 2, RED, 1); ring(p, 2, 44, 2, RED, 1); p.circle(39, 41, 5, WHT); p.circle(39, 41, 3, ORG); p.circle(39, 41, 1, WHT); p.rect((3, 2, 9, 2), PINK); p.tube([(4, 6), (9, 12), (4, 18), (9, 24)], PURP, 2)


def piano_delivery(p):
    p.rect((0, 0, 47, 47), LGRN); p.rect((0, 40, 47, 47), TAN); p.rect((11, 10, 37, 38), INK); p.rect((9, 8, 39, 11), DBRN); p.rect((14, 14, 34, 20), DBRN); p.rect((8, 23, 40, 28), WHT); [p.rect((x, 23, x + 1, 26), INK) for x in (11, 15, 21, 25, 29, 35)]; [p.rect((x, 23, x, 28), LGREY) for x in range(9, 40, 4)]; p.rect((8, 29, 40, 31), DBRN); p.rect((7, 38, 41, 40), RED); [(p.circle(x, 42, 2, INK),) for x in (11, 37)]; p.rect((11, 16, 37, 17), YEL); p.rect((23, 31, 25, 37), GOLD)
    for x, s, c, h in ((4, 1, BLUE, DBRN), (43, -1, RED, DBRN)): p.circle(x, 14, 4, SKIN); p.chord((x - 4, 9, x + 4, 17), 180, 360, h); p.rect((x - 3, 18, x + 3, 30), c); p.rect((x - 3, 30, x - 1, 41), NAVY); p.rect((x + 1, 30, x + 3, 41), NAVY); p.line([(x, 21), (x + s * 7, 26)], c, 3)


def parcel_string(p):
    p.rect((0, 0, 47, 47), TEAL); p.poly([(5, 16), (30, 11), (43, 17), (43, 37), (20, 45), (5, 36)], TAN); p.poly([(5, 16), (30, 11), (43, 17), (19, 23)], CREAM); p.poly([(19, 23), (43, 17), (43, 37), (20, 45)], GOLD); p.line([(17, 14), (31, 20), (31, 41)], RED, 2); p.line([(36, 14), (12, 20), (12, 41)], RED, 2); p.line([(19, 33), (43, 27)], RED, 1); p.line([(5, 26), (19, 33)], RED, 1)
    p.ell((15, 8, 24, 16), RED); p.ell((17, 10, 22, 14), CREAM); p.ell((25, 8, 34, 16), RED); p.ell((27, 10, 32, 14), CREAM); p.circle(24, 15, 2, DRED); p.poly([(34, 2), (45, 4), (43, 11), (33, 8)], WHT); p.line([(36, 5), (42, 6)], INK, 1); p.sparks(((6, 7), (4, 42), (43, 43)), YEL)


def house_number(p):
    p.rect((0, 0, 47, 47), SKY); p.rect((0, 40, 47, 47), GREY)
    for x, c, d, n in ((0, CORAL, RED, '5'), (16, YEL, ORG, '7'), (32, LGRN, GRN, '9')): p.rect((x, 16, x + 15, 41), c); p.poly([(x - 1, 17), (x + 16, 17), (x + 8, 6)], d); p.rect((x + 5, 29, x + 11, 41), BRN); p.rect((x + 4, 19, x + 12, 26), WHT); p.txt(x + 7, 20, n, INK)
    p.circle(24, 22, 9, INK); p.circle(24, 22, 7, WHT); p.txt(21, 17, '7', RED, 2); p.line([(30, 29), (37, 36)], INK, 3); head(p, 41, 35, 4, SKIN, BRN, hat=BLUE); p.chord((35, 38, 47, 54), 180, 360, BLUE); p.circle(8, 12, 1, WHT); p.circle(40, 12, 1, WHT)


def grocery_delivery(p):
    p.rect((0, 0, 47, 47), LPURP); p.rect((6, 0, 41, 42), WHT); p.rect((9, 2, 38, 42), GRN); p.rect((12, 5, 22, 18), DGRN); p.rect((25, 5, 35, 18), DGRN); p.circle(35, 23, 1, YEL); p.rect((0, 42, 47, 47), BRN); p.rect((8, 42, 39, 45), RED)
    for x, c in ((3, TAN), (25, TAN)): p.poly([(x, 27), (x + 19, 27), (x + 18, 45), (x + 1, 45)], c); [p.rect((x + 1 + k * 4, 26, x + 2 + k * 4, 27), c) for k in range(5)]; p.circle(x + 9, 36, 4, WHT)
    p.ell((4, 20, 12, 28), LGRN); p.line([(15, 26), (21, 14)], GOLD, 5); p.rect((11, 21, 14, 27), WHT); p.ell((27, 21, 34, 28), RED); p.ell((33, 22, 40, 29), ORG); p.rect((39, 17, 43, 27), SKY); p.rect((3, 27, 22, 29), GOLD); p.rect((25, 27, 44, 29), GOLD); p.heart(9, 34, RED); p.heart(31, 34, RED)


def rating_stars(p):
    p.rect((0, 0, 47, 47), BLUE); p.rrect((3, 3, 44, 44), 4, WHT); p.rect((12, 9, 35, 27), TAN); p.rect((12, 9, 35, 14), BRN); p.rect((21, 9, 26, 27), ORG)
    for k in range(3): x, y = 11 + k * 13, 36; p.poly([at(x, y, a * 36 - 90, 6.5 if a % 2 == 0 else 3) for a in range(10)], GOLD if k < 2 else LGREY)


def cat_in_box(p):
    p.rect((0, 0, 47, 47), SKY); p.rect((0, 39, 47, 47), CREAM); p.poly([(12, 6), (20, 12), (13, 18)], ORG); p.poly([(35, 6), (27, 12), (34, 18)], ORG); p.circle(23, 18, 11, ORG); [p.rect((x, 8, x, 12), RUST) for x in (20, 23, 26)]; p.rect((17, 16, 19, 19), INK); p.rect((27, 16, 29, 19), INK); p.dot(17, 16, WHT); p.dot(27, 16, WHT); p.poly([(21, 21), (25, 21), (23, 23)], PINK); [p.line([(a, b), (c, d)], WHT, 1) for a, b, c, d in ((17, 22, 9, 21), (17, 24, 10, 26), (29, 22, 37, 21), (29, 24, 36, 26))]
    p.rect((6, 27, 41, 45), TAN); p.rect((6, 27, 41, 28), BRN); p.poly([(6, 27), (0, 33), (0, 37), (6, 31)], GOLD); p.poly([(41, 27), (47, 33), (47, 37), (41, 31)], GOLD); [p.rrect((x, 25, x + 6, 31), 2, ORG) for x in (11, 30)]; p.rect((29, 36, 38, 42), WHT); p.rect((31, 38, 36, 38), INK); p.rect((31, 40, 34, 40), INK); p.poly([(13, 42), (16, 42), (16, 38), (18, 38), (14, 34), (11, 38), (13, 38)], RED)


def delivery_robot(p):
    p.rect((0, 0, 47, 47), LGRN); p.rect((0, 0, 47, 16), LBLUE); tree(p, 41, 19, 18, GRN, BRN); p.rect((0, 36, 47, 47), LGREY); [p.line([(x, 36), (x - 3, 47)], GREY, 1) for x in (12, 25, 38)]; p.rrect((6, 17, 37, 38), 4, WHT); p.rect((6, 22, 37, 24), ORG); p.rrect((10, 26, 26, 33), 2, INK); p.rect((13, 28, 15, 31), LGRN); p.rect((21, 28, 23, 31), LGRN); p.rect((6, 35, 37, 38), GREY); [(p.circle(x, 39, 4, INK), p.circle(x, 39, 1, LGREY)) for x in (11, 22, 33)]; p.line([(9, 17), (9, 3)], GREY, 1); p.poly([(10, 3), (18, 6), (10, 9)], ORG); p.circle(32, 29, 2, RED); parcel(p, 19, 9, 31, 17, TAN, BRN, CREAM, BLUE)


BACK = {k[len(P):]: SKY for k in NAMES}

if __name__ == '__main__': run(NAMES, BACK, globals(), 'delivery', P)

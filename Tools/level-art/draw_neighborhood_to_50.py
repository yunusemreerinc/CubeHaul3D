"""Draws the twenty-six pictures that bring the Neighborhood theme to fifty levels (LevelSources/neighborhood), one pixel per cube.

The doors the first twenty-four left out: the bakery, the cobbler, the tailor, the fishmonger, the cheese shop, the pet shop,
the watchmaker, the laundrette, the post office, the fire station, the school, the playground, the library, the coffee
roaster, the record shop. All of them are this project's own drawings (no shop's sign or mark, no brand, no outside artwork).
The theme places them by measured difficulty.

    python3 Tools/level-art/draw_neighborhood_to_50.py LevelSources/neighborhood

Needs Pillow.
"""
from fifty import *

P = 'nbh-'
NAMES = {P + k: v for k, v in {
    'bakery': 'Corner Bakery', 'cobbler': 'Cobbler', 'tailor': 'Tailor\'s Window', 'fishmonger': 'Fishmonger', 'cheese-shop': 'Cheese Shop', 'pet-shop': 'Pet Shop', 'watchmaker': 'Watchmaker', 'laundrette': 'Laundrette', 'post-office': 'Post Office on the Square',
    'fire-station': 'Engine in the Fire Station', 'primary-school': 'Primary School', 'playground': 'Playground', 'coffee-roaster': 'Coffee Roaster', 'record-shop': 'Record Shop', 'ice-cream-parlour': 'Ice Cream Parlour', 'pizzeria': 'Pizzeria', 'dentist': 'Dentist\'s Sign',
    'vet': 'Vet on the Corner', 'bank-branch': 'Bank on the Corner', 'hat-shop': 'Hat Shop', 'music-shop': 'Music Shop', 'sweet-shop': 'Sweet Shop', 'plant-nursery': 'Plant Nursery', 'car-wash': 'Car Wash on the Avenue', 'antique-shop': 'Antique Shop', 'photo-studio': 'Photo Studio'}.items()}


def shop(p, wall, trim, door, awn=None, glass=LBLUE, side='r', sill=True):
    """A shop's front: a board over it, an awning in two colours, a window (x 3-29 or 18-44, y 18-35) and a door."""
    p.rect((0, 0, 47, 41), wall); p.rect((0, 42, 47, 47), GREY); p.rect((1, 1, 46, 9), trim); w, d = ((3, 29), (34, 44)) if side == 'r' else ((18, 44), (3, 13))
    p.rect((w[0] - 1, 15, w[1] + 1, 36), trim); p.rect((w[0] + 1, 17, w[1] - 1, 34), glass); p.rect((d[0] - 1, 15, d[1] + 1, 41), trim); p.rect((d[0] + 1, 17, d[1] - 1, 41), door); p.rect((d[0] + 2, 19, d[1] - 2, 28), glass); p.rect((d[1] - 2, 31, d[1] - 2, 33), YEL)
    if awn:
        for i, x in enumerate(range(0, 48, 6)): c = awn[i % 2]; p.rect((x, 10, x + 5, 14), c); p.chord((x, 12, x + 5, 17), 0, 180, c)
    return w[0] + 1, 34


def bakery(p):
    x, y = shop(p, CREAM, BRN, RUST, (ORG, WHT)); p.ell((7, 3, 15, 8), GOLD); [p.line([(8 + k * 2, 4), (9 + k * 2, 6)], BRN, 1) for k in range(3)]; p.txt(19, 3, 'BREAD', YEL); [p.rect((4, v, 28, v), BRN) for v in (26, 34)]; [p.ell((x + k * 8, 20, x + k * 8 + 7, 25), GOLD) for k in range(3)]; [p.line([(x + k * 8 + 2, 21), (x + k * 8 + 3, 23)], RUST, 1) for k in range(3)]; [p.ell((x + k * 6, 29, x + k * 6 + 5, 33), ORG) for k in range(4)]; p.rect((6, 37, 26, 41), RUST)


def cobbler(p):
    x, y = shop(p, LGRN, DGRN, BRN, None, CREAM); p.rect((0, 10, 47, 14), LGRN); p.poly([(18, 2), (22, 2), (23, 5), (30, 6), (30, 8), (18, 8)], YEL); p.rect((18, 9, 21, 9), YEL)
    p.poly([(6, 20), (11, 20), (12, 24), (17, 25), (17, 27), (6, 27)], RED); p.poly([(19, 20), (23, 20), (24, 24), (28, 25), (28, 27), (19, 27)], BLUE); p.rect((4, 27, 28, 28), DGRN); p.poly([(7, 29), (10, 29), (11, 31), (15, 32), (15, 34), (7, 34)], ORG); p.line([(19, 33), (26, 30)], BRN, 2); p.rect((24, 29, 28, 32), GREY); p.rect((3, 37, 29, 41), TEAL); p.ell((38, 10, 45, 14), YEL)


def tailor(p):
    x, y = shop(p, CORAL, NAVY, TEAL, (NAVY, CREAM), WHT, 'l'); p.line([(8, 4), (18, 7)], LGREY, 2); p.line([(8, 7), (18, 4)], LGREY, 2); p.circle(6, 3, 1, RED); p.circle(6, 8, 1, RED); p.rect((24, 4, 41, 6), YEL); [p.rect((a, 4, a, 5), NAVY) for a in range(26, 41, 3)]
    p.poly([(22, 19), (29, 19), (32, 24), (29, 26), (29, 33), (22, 33), (22, 26), (19, 24)], BLUE); p.poly([(24, 19), (27, 19), (25, 24)], WHT); p.rect((25, 20, 26, 24), RED); p.poly([(36, 19), (41, 19), (41, 24), (44 - 1, 33), (34, 33), (36, 24)], PINK); p.rect((36, 24, 41, 25), YEL); p.rect((19, 37, 43, 41), ORG)


def fish(p, x, y, c, d=WHT, s=1): p.ell((x - 5, y - 2, x + 5, y + 3), c); p.poly([(x - s * 4, y), (x - s * 8, y - 3), (x - s * 8, y + 3)], c); p.dot(x + s * 3, y, INK); p.line([(x - 2, y + 2), (x + 2, y + 2)], d, 1)


def fishmonger(p):
    p.rect((0, 0, 47, 47), SKY); p.rect((0, 0, 47, 8), BLUE); fish(p, 22, 4, WHT, LBLUE); [(p.rect((x, 9, x + 5, 16), c), p.chord((x, 13, x + 5, 19), 0, 180, c)) for x, c in zip(range(0, 48, 6), (BLUE, WHT) * 4)]; p.poly([(3, 24), (44, 24), (47, 39), (0, 39)], WHT); [p.rect((a, b, a + 2, b + 1), LBLUE) for a, b in ((6, 27), (15, 36), (24, 26), (33, 37), (41, 30), (4, 35))]
    fish(p, 13, 28, CORAL); fish(p, 32, 28, GREY); fish(p, 12, 34, GREY); fish(p, 27, 34, ORG); fish(p, 41, 34, GREY); p.rect((0, 39, 47, 47), TEAL); p.rect((4, 41, 20, 45), YEL); p.rect((27, 41, 43, 45), YEL); p.rect((21, 17, 21, 20), INK); p.ell((16, 20, 27, 23), RED)


def cheese_shop(p):
    x, y = shop(p, YEL, RED, ORG, (RED, CREAM), WHT); p.poly([(18, 8), (30, 8), (30, 3)], GOLD); p.circle(27, 6, 1, RED); [p.rect((4, v, 28, v), RED) for v in (25, 34)]; p.ell((5, 18, 15, 24), GOLD); p.rect((5, 21, 15, 24), GOLD); p.poly([(17, 24), (27, 24), (27, 18)], ORG); p.circle(24, 22, 1, CREAM); p.rrect((5, 28, 12, 33), 2, RED); p.poly([(14, 33), (20, 27), (20, 33)], CREAM); p.poly([(21, 33), (28, 33), (28, 28)], GOLD); p.circle(25, 31, 1, ORG); p.rect((3, 37, 29, 41), BRN)


def pet_shop(p):                                                          # the window close up: a cat and a dog looking out
    p.rect((0, 0, 47, 47), CREAM); p.rect((0, 0, 47, 10), GRN); p.art(20, 2, ('.#.#.', '.#.#.', '#...#', '.###.', '#####', '.#.#.'), WHT); p.rect((0, 41, 47, 47), RED)
    p.circle(12, 27, 8, ORG); p.poly([(4, 26), (4, 14), (11, 20)], ORG); p.poly([(20, 26), (20, 14), (13, 20)], ORG); p.rect((5, 34, 19, 40), ORG); p.rect((8, 25, 9, 27), INK); p.rect((15, 25, 16, 27), INK)
    p.circle(35, 27, 8, BRN); p.rrect((24, 20, 29, 34), 2, INK); p.rrect((41, 20, 46, 34), 2, INK); p.rect((28, 34, 42, 40), BRN); p.rect((32, 28, 38, 34), WHT); p.rect((34, 28, 36, 30), INK); p.rect((31, 24, 32, 26), INK); p.rect((38, 24, 39, 26), INK)


def watchmaker(p):
    p.rect((0, 0, 47, 47), BRN); p.rect((3, 3, 44, 44), TEAL)
    for x, y, r, c, a, b in ((14, 14, 9, GOLD, 270, 0), (35, 13, 7, RED, 300, 90), (13, 34, 7, BLUE, 180, 270), (33, 33, 10, ORG, 210, 330)):
        p.circle(x, y, r, c); p.circle(x, y, r - 2, WHT); [p.dot(round(u), round(v), INK) for u, v in (at(x, y, k, r - 3) for k in range(0, 360, 45))]; p.line([(x, y), at(x, y, a, r - 4)], INK, 1); p.line([(x, y), at(x, y, b, r - 3)], INK, 1)
    p.circle(28, 23, 2, GOLD); p.circle(38, 23, 2, GOLD); p.rect((10, 41, 11, 44), BLUE); p.rect((15, 41, 16, 44), BLUE); p.rect((22, 22, 25, 25), LGRN)


def laundrette(p):
    p.rect((0, 0, 47, 47), LPURP); p.rect((0, 0, 47, 9), BLUE); [p.circle(x, y, r, WHT) for x, y, r in ((8, 5, 2), (14, 4, 1), (39, 5, 2), (33, 4, 1))]; p.txt(17, 2, 'WASH', WHT); p.check((0, 41, 47, 47), 4, WHT, SKY)
    for i, (a, b) in enumerate(((RED, YEL), (GRN, ORG), (PINK, BLUE))):
        x = 1 + i * 16; p.rrect((x, 14, x + 13, 41), 1, WHT); p.rect((x + 2, 16, x + 6, 18), TEAL); p.circle(x + 10, 17, 1, RED); p.circle(x + 6, 29, 6, GREY); p.circle(x + 6, 29, 4, SKY); p.chord((x + 2, 25, x + 10, 33), 0, 180, a); p.rect((x + 6, 30, x + 9, 31), b)


def post_office(p):
    p.rect((0, 0, 47, 47), SKY); p.rect((3, 13, 44, 41), YEL); p.poly([(1, 14), (46, 14), (23, 2)], GOLD); p.rect((1, 13, 46, 15), RUST); p.rect((18, 7, 28, 12), WHT); p.line([(18, 7), (23, 10), (28, 7)], RED, 1); [p.rect((x, 16, x + 3, 40), WHT) for x in (5, 15, 29, 39)]; p.rect((20, 24, 27, 41), BLUE); p.rect((21, 26, 26, 32), LBLUE); [p.rect((x, 20, x + 4, 29), LBLUE) for x in (10, 34)]; p.rect((3, 40, 44, 42), RUST); p.rect((0, 43, 47, 47), LGREY); p.rect((34, 32, 40, 42), RED); p.rect((35, 34, 39, 35), INK); p.rect((20, 18, 27, 22), RED)


def fire_station(p):
    p.rect((0, 0, 47, 47), SKY); bricks(p, (0, 10, 47, 42), CORAL, RED); p.rect((34, 0, 45, 42), CORAL); p.rect((33, 0, 46, 2), DRED); p.rect((37, 5, 42, 12), YEL); p.rect((2, 17, 31, 42), INK); p.rect((2, 14, 31, 17), WHT); p.rect((4, 22, 29, 39), RED); p.rect((7, 24, 26, 30), LBLUE); p.rect((16, 24, 17, 30), RED); p.rect((4, 32, 29, 34), WHT); p.rect((11, 19, 22, 22), BLUE); p.circle(8, 36, 2, YEL); p.circle(25, 36, 2, YEL); p.rect((12, 35, 21, 38), GREY); p.rect((6, 39, 10, 43), INK); p.rect((23, 39, 27, 43), INK); p.rect((36, 24, 43, 42), BRN); p.rect((36, 17, 43, 21), YEL); p.rect((0, 43, 47, 47), GREY); p.rect((0, 9, 32, 11), DRED)


def primary_school(p):
    p.rect((0, 0, 47, 47), LBLUE); p.rect((2, 19, 45, 41), YEL); p.rect((0, 16, 47, 19), RED); p.poly([(14, 17), (33, 17), (23, 6)], RED); p.rect((17, 17, 30, 41), ORG); p.circle(23, 14, 3, WHT); p.line([(23, 14), (23, 12)], INK, 1); p.line([(23, 14), (25, 14)], INK, 1); p.rect((23, 0, 23, 6), INK); p.poly([(24, 0), (31, 2), (24, 4)], GRN); p.rect((20, 28, 27, 41), BRN); p.rect((23, 28, 24, 41), DBRN); p.rect((18, 21, 29, 25), WHT); p.txt(18, 21, 'ABC', BLUE); [(p.rect((x, y, x + 4, y + 5), BLUE), p.rect((x + 2, y, x + 2, y + 5), WHT)) for x in (4, 11, 32, 39) for y in (22, 32)]; p.rect((0, 41, 47, 47), LGRN); p.poly([(20, 41), (27, 41), (32, 47), (15, 47)], TAN)


def playground(p):
    p.rect((0, 0, 47, 47), SKY); sun(p, 6, 6, 3, YEL); p.rect((0, 32, 47, 47), LGRN); p.line([(4, 36), (10, 14)], RED, 2); p.line([(16, 36), (10, 14)], RED, 2); p.line([(26, 36), (21, 14)], RED, 2); p.line([(10, 14), (21, 14)], RED, 2); p.line([(13, 15), (11, 30)], INK, 1); p.line([(18, 15), (16, 30)], INK, 1); p.rect((10, 30, 17, 31), BLUE); p.rect((32, 12, 42, 14), ORG); p.rect((33, 14, 34, 40), ORG); p.rect((41, 14, 42, 40), ORG); p.poly([(37, 2), (45, 12), (30, 12)], PURP); [p.rect((34, y, 41, y), ORG) for y in (28, 33, 38)]; p.rect((33, 21, 42, 23), PURP); p.poly([(33, 22), (33, 26), (20, 44), (14, 44), (14, 41), (19, 41)], YEL); p.ell((26, 38, 47, 47), TAN); p.rect((36, 40, 40, 43), RED)


def coffee_roaster(p):
    x, y = shop(p, TEAL, DBRN, ORG, (DBRN, CREAM), CREAM); p.ell((19, 2, 27, 8), TAN); p.line([(21, 7), (25, 3)], DBRN, 1); p.rect((7, 19, 18, 29), GREY); p.circle(12, 24, 4, INK); p.circle(12, 24, 2, BRN); p.poly([(8, 19), (17, 19), (14, 16)], GREY); p.rect((9, 29, 10, 33), INK); p.rect((16, 29, 17, 33), INK); p.poly([(20, 25), (28, 25), (28, 34), (20, 34)], TAN); [p.ell((a, b, a + 2, b + 1), DBRN) for a, b in ((20, 23), (23, 22), (26, 23))]; p.rect((22, 28, 26, 31), WHT); p.rect((3, 37, 29, 41), DBRN); [p.ell((a, 38, a + 3, 40), TAN) for a in (6, 12, 18, 24)]


def record_shop(p):
    p.rect((0, 0, 47, 47), PURP); p.rect((0, 0, 47, 10), INK); p.txt(6, 3, 'RECORDS', YEL); p.circle(23, 26, 14, INK); ring(p, 23, 26, 11, GREY, 1); ring(p, 23, 26, 8, GREY, 1); p.circle(23, 26, 5, RED); p.circle(23, 26, 1, WHT); p.line([(38, 14), (40, 26), (32, 32)], LGREY, 2); p.rect((36, 12, 41, 16), LGREY); p.rect((0, 41, 47, 47), BRN); [p.rect((2 + i * 6, 36, 6 + i * 6, 43), c) for i, c in enumerate((YEL, TEAL, ORG, PINK, SKY, RED, LGRN))]; p.rect((0, 43, 47, 47), BRN); [p.art(a, b, ('.##', '.#.', '##.', '##.'), YEL) for a, b in ((3, 15), (4, 27))]


def ice_cream_parlour(p):
    x, y = shop(p, PINK, WHT, TEAL, (PINK, WHT), SKY, 'l'); p.poly([(20, 5), (26, 5), (23, 10)], GOLD); p.circle(23, 3, 2, PINK); [p.rect((a, 4, a + 5, 6), TEAL) for a in (5, 32)]
    for a, c in ((24, CREAM), (31, RED), (38, LGRN)): p.circle(a, 22, 3, c); p.poly([(a - 3, 24), (a + 3, 24), (a, 33)], GOLD)
    p.rect((17, 34, 45, 36), WHT); p.rect((18, 37, 44, 41), TEAL); p.rect((27, 38, 35, 40), YEL)


def pizzeria(p):
    bricks(p, (0, 0, 47, 47), CORAL, RED); p.chord((3, 8, 44, 54), 180, 360, GREY); p.rect((3, 31, 44, 43), GREY); p.chord((9, 15, 38, 48), 180, 360, INK); p.rect((9, 31, 38, 35), INK); [p.poly([(x, 31), (x + 3, 20 + x % 4), (x + 6, 31)], ORG) for x in (10, 15, 27, 31)]; [p.poly([(x, 31), (x + 1, 26), (x + 3, 31)], YEL) for x in (12, 17, 29, 33)]; p.ell((12, 28, 35, 36), GOLD); p.ell((14, 29, 33, 34), YEL); [p.rect((x, y, x + 1, y + 1), RED) for x, y in ((18, 30), (24, 29), (29, 31), (22, 32))]; p.rect((3, 36, 44, 38), LGREY); p.rect((0, 43, 47, 47), BRN); p.rect((12, 1, 35, 9), GRN); p.txt(14, 3, 'PIZZA', WHT); p.line([(23, 36), (23, 47)], TAN, 2)


def dentist(p):
    p.rect((0, 0, 47, 47), LBLUE); p.rect((0, 40, 47, 47), LGREY); p.rrect((8, 3, 39, 36), 3, TEAL); p.rrect((10, 5, 37, 34), 2, SKY); p.ell((13, 7, 25, 23), WHT); p.ell((22, 7, 34, 23), WHT); p.rect((15, 13, 32, 22), WHT); p.poly([(15, 21), (22, 21), (19, 33)], WHT); p.poly([(25, 21), (32, 21), (28, 33)], WHT); p.rect((17, 15, 19, 17), INK); p.rect((28, 15, 30, 17), INK); p.arc((18, 15, 29, 23), 20, 160, RED, 2); p.rect((22, 36, 25, 43), GREY); p.line([(40, 44), (46, 26)], BLUE, 2); p.rect((41, 24, 47, 28), WHT); p.rect((42, 22, 47, 24), LGRN); p.rect((1, 32, 6, 44), RED); p.rect((2, 29, 5, 32), WHT); p.sparks(((14, 9), (35, 28)), YEL)


def vet(p):
    x, y = shop(p, WHT, GRN, LGRN, (GRN, WHT), LBLUE, 'l'); p.rect((21, 3, 25, 7), WHT); p.rect((22, 2, 24, 8), WHT); p.rect((20, 4, 26, 6), WHT); p.circle(31, 26, 6, ORG); p.poly([(25, 25), (25, 17), (30, 21)], ORG); p.poly([(37, 25), (37, 17), (32, 21)], ORG); p.dots(((29, 25), (33, 25)), INK); p.rect((30, 27, 32, 28), PINK); p.poly([(24, 27), (21, 35), (41, 35), (38, 27), (36, 31), (26, 31)], WHT); p.rect((24, 32, 38, 34), ORG); p.rect((18, 37, 44, 41), RED); p.rect((0, 41, 47, 42), GREY); p.rect((15, 15, 16, 41), WHT)


def bank_branch(p):
    p.rect((0, 0, 47, 47), SKY); p.poly([(1, 15), (46, 15), (23, 1)], CREAM); p.poly([(8, 14), (39, 14), (23, 4)], TAN); p.circle(23, 10, 3, YEL); p.rect((1, 15, 46, 19), CREAM); p.rect((1, 19, 46, 20), TAN); p.rect((3, 21, 44, 38), BRN); [(p.rect((x, 21, x + 4, 38), CREAM), p.rect((x + 3, 21, x + 4, 38), TAN)) for x in (4, 13, 30, 39)]; p.rect((19, 25, 28, 38), GRN); p.rect((23, 25, 24, 38), DGRN); p.dots(((22, 32), (25, 32)), YEL); p.rect((1, 39, 46, 41), CREAM); p.rect((0, 42, 47, 43), TAN); p.rect((0, 44, 47, 47), GREY)


def hat_shop(p):
    p.rect((0, 0, 47, 47), LPURP); p.rect((0, 0, 47, 8), DPURP); p.rect((13, 5, 34, 6), YEL); p.chord((17, 0, 30, 11), 180, 360, YEL); [p.rect((2, v, 45, v + 1), BRN) for v in (25, 41)]; p.rect((6, 13, 15, 23), INK); p.rect((3, 22, 18, 24), INK); p.rect((6, 19, 15, 20), RED); p.chord((25, 13, 42, 35), 180, 360, YEL); p.rect((21, 22, 46, 24), YEL); p.rect((26, 20, 41, 21), GRN); p.chord((3, 29, 18, 50), 180, 360, BLUE); p.rect((3, 38, 23, 40), BLUE); p.circle(10, 29, 1, WHT); p.chord((27, 30, 42, 50), 180, 360, RED); p.rect((26, 37, 43, 40), WHT); p.circle(34, 29, 2, WHT); p.rect((0, 43, 47, 47), DPURP); p.circle(40, 20, 2, PINK)


def music_shop(p):
    p.rect((0, 0, 47, 47), TEAL); p.rect((0, 41, 47, 47), BRN); p.ell((5, 23, 21, 41), ORG); p.ell((7, 15, 19, 27), ORG); p.circle(13, 26, 3, INK); p.rect((12, 2, 14, 25), DBRN); p.rect((10, 0, 16, 4), DBRN); p.rect((10, 34, 16, 35), DBRN); p.tube([(26, 5), (26, 31), (32, 36), (38, 30), (38, 24)], GOLD, 4); p.poly([(33, 25), (43, 25), (39, 31), (37, 31)], GOLD); p.line([(26, 5), (30, 3)], INK, 2); [p.circle(26, y, 1, WHT) for y in (11, 16, 21, 26)]; p.rect((33, 6, 45, 15), RED); p.rect((33, 6, 45, 7), WHT); p.rect((33, 14, 45, 15), WHT); p.line([(33, 4), (40, 1)], CREAM, 1); p.rect((27, 38, 45, 41), WHT); [p.rect((x, 38, x, 39), INK) for x in range(29, 45, 3)]


def sweet_shop(p):
    x, y = shop(p, LGRN, PINK, PURP, (RED, WHT), WHT); p.ell((19, 2, 28, 8), YEL); p.poly([(19, 5), (15, 2), (15, 8)], YEL); p.poly([(28, 5), (32, 2), (32, 8)], YEL); [p.rect((4, v, 28, v), PINK) for v in (26, 34)]
    for i, c in enumerate((RED, YEL, BLUE)): a = 5 + i * 8; p.rrect((a, 19, a + 6, 25), 1, LBLUE); [p.rect((a + 1 + (k % 3) * 2, 21 + k // 3 * 2, a + 1 + (k % 3) * 2, 22 + k // 3 * 2), c) for k in range(6)]; p.rect((a, 18, a + 6, 18), c)
    for i, c in enumerate((PINK, ORG, GRN)): a = 8 + i * 8; p.circle(a, 29, 2, c); p.rect((a, 31, a, 33), INK)
    p.rect((3, 37, 29, 41), PURP)


def plant_nursery(p):
    p.rect((0, 0, 47, 47), SKY); p.poly([(2, 16), (45, 16), (23, 2)], LBLUE); p.rect((4, 16, 43, 40), LBLUE); [p.line([(x, 40), (x, 16 - max(0, 12 - abs(x - 23) * .6))], GRN, 1) for x in (4, 14, 23, 33, 43)]; p.line([(2, 16), (23, 2)], GRN, 2); p.line([(23, 2), (45, 16)], GRN, 2); p.rect((3, 16, 44, 17), GRN); p.rect((3, 28, 44, 29), BRN); p.rect((0, 40, 47, 47), TAN)
    for x, c in ((9, RED), (18, YEL), (28, PINK), (38, PURP)): p.rect((x - 2, 25, x + 2, 27), RUST); p.circle(x, 23, 2, GRN); p.circle(x, 20, 2, c)
    for x in (9, 23, 37): p.poly([(x - 4, 36), (x + 4, 36), (x + 3, 44), (x - 3, 44)], ORG); [leaf(p, x, 36, d, e, DGRN) for d, e in ((-6, -3), (6, -3), (0, -6))]


def car_wash(p):
    p.rect((0, 0, 47, 47), TEAL); p.rect((0, 38, 47, 47), GREY); [p.rrect((x, 4, x + 8, 40), 3, c) for x, c in ((0, BLUE), (39, BLUE))]; [p.rect((x, y, x + 8, y + 2), SKY) for x in (0, 39) for y in range(7, 40, 6)]; p.rrect((8, 0, 39, 8), 2, RED); p.txt(12, 2, 'WASH', WHT); p.rrect((10, 24, 37, 38), 3, YEL); p.poly([(13, 24), (34, 24), (30, 14), (17, 14)], YEL); p.poly([(16, 23), (31, 23), (28, 16), (19, 16)], LBLUE); p.circle(14, 29, 2, WHT); p.circle(33, 29, 2, WHT); p.rect((18, 29, 29, 33), INK); p.rect((12, 38, 16, 42), INK); p.rect((31, 38, 35, 42), INK); [p.circle(x, y, r, WHT) for x, y, r in ((13, 20, 2), (24, 13, 3), (35, 20, 2), (11, 35, 2), (37, 34, 2), (19, 12, 2), (29, 12, 2), (24, 36, 2))]


def antique_shop(p):
    p.rect((0, 0, 47, 47), DRED); [p.rect((x, 0, x + 1, 33), RED) for x in range(3, 48, 6)]; p.rect((0, 34, 47, 47), BRN); p.ell((3, 3, 20, 25), GOLD); p.ell((6, 6, 17, 22), LBLUE); p.line([(9, 15), (14, 9)], WHT, 1); p.rect((26, 2, 42, 22), DBRN); p.circle(34, 9, 5, CREAM); p.line([(34, 9), (34, 6)], INK, 1); p.line([(34, 9), (37, 9)], INK, 1); p.rect((33, 15, 34, 19), GOLD); p.circle(33, 20, 1, GOLD); p.ell((5, 28, 15, 39), TEAL); p.rect((8, 25, 12, 29), TEAL); p.line([(6, 33), (14, 33)], WHT, 1)
    p.poly([(20, 24), (31, 28), (24, 33)], GOLD); p.rect((20, 36, 32, 43), TAN); p.line([(24, 33), (26, 36)], GOLD, 2); p.circle(26, 39, 2, INK); p.rect((36, 33, 44, 42), CREAM); p.rect((38, 29, 42, 33), CREAM); p.rect((38, 36, 42, 38), BLUE)


def photo_studio(p):
    p.rect((0, 0, 47, 47), LGREY); p.rect((14, 0, 47, 39), CORAL); p.rect((14, 0, 47, 3), BRN); p.rect((0, 39, 47, 47), TAN); p.ell((12, 36, 52, 46), CORAL); head(p, 34, 16, 5, SKIN, INK, 'long'); p.chord((26, 20, 42, 42), 180, 360, YEL); p.rect((26, 31, 42, 34), YEL); p.rect((30, 34, 38, 42), BRN); p.rect((5, 15, 18, 25), INK); p.rect((9, 12, 14, 15), INK); p.circle(18, 20, 4, NAVY); p.circle(18, 20, 2, SKY); p.line([(11, 25), (4, 45)], INK, 2); p.line([(12, 25), (19, 45)], INK, 2); p.rect((11, 25, 12, 45), INK); p.poly([(1, 1), (11, 3), (9, 11), (1, 9)], WHT); p.rect((1, 4, 2, 7), YEL)


BACK = {k[len(P):]: SKY for k in NAMES}

if __name__ == '__main__': run(NAMES, BACK, globals(), 'neighborhood', P)

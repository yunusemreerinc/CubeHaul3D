"""Draws the twenty-six pictures that bring the Street theme to fifty levels (LevelSources/street), one pixel per cube.

More of what stands along a street: the post box, the telephone box, the street clock, the fountain and its pigeons, the book
exchange, the bottle bank, the charging post, the chestnut cart, hopscotch on the pavement, washing across an alley, painted
steps, umbrellas overhead. All of them are this project's own drawings (no city's furniture or mark, no brand, no outside
artwork); people are nobody in particular. The theme places them by measured difficulty.

    python3 Tools/level-art/draw_street_to_50.py LevelSources/street

Needs Pillow.
"""
from fifty import *

P = 'str-'
NAMES = {P + k: v for k, v in {
    'post-box': 'Post Box on the Corner', 'phone-box': 'Telephone Box', 'street-clock': 'Street Clock', 'square-fountain': 'Fountain on the Square', 'statue-pigeons': 'Statue and Pigeons', 'roadworks': 'Roadworks', 'zebra-crossing': 'Zebra Crossing', 'bikes-parked': 'Bikes at the Railings',
    'charging-post': 'Charging Post', 'chestnut-cart': 'Chestnut Cart', 'simit-cart': 'Simit Cart', 'pavement-cafe': 'Pavement Cafe', 'graffiti-wall': 'Painted Wall', 'after-rain': 'Puddle After the Rain', 'book-exchange': 'Book Exchange Box', 'bottle-bank': 'Bottle Bank',
    'washing-alley': 'Washing across the Alley', 'painted-steps': 'Painted Steps', 'umbrella-street': 'Umbrella Street', 'hopscotch': 'Hopscotch on the Pavement', 'drinking-tap': 'Street Fountain Tap', 'cash-machine': 'Cash Machine in the Wall', 'tree-grille': 'Tree in the Pavement',
    'flower-baskets': 'Hanging Flower Baskets', 'street-sweeper': 'Street Sweeper\'s Cart', 'road-hump': 'Hump in the Road'}.items()}


def pavement(p, y, c=LGREY, d=GREY, k=12):                                 # slabs from y down
    p.rect((0, y, 47, 47), c); [p.rect((0, v, 47, v), d) for v in range(y + 6, 48, 6)]
    for j, v in enumerate(range(y, 48, 6)): [p.rect((x, v, x, v + 5), d) for x in range(4 + (j % 2) * (k // 2), 48, k)]
def houses(p, y, cs, win=YEL, w=12):                                       # a row of houses down to y
    for i, c in enumerate(cs): x = i * w; h = 20 + (i * 7) % 11; p.rect((x, y - h, x + w - 1, y), c); [p.rect((a, b, a + 2, b + 3), win) for a in (x + 2, x + w - 5) for b in range(y - h + 3, y - 4, 7)]


def post_box(p):
    bricks(p, (0, 0, 47, 47), TAN, BRN); pavement(p, 41); p.rect((20, 34, 27, 44), INK); p.rrect((11, 8, 36, 36), 6, YEL); p.rect((11, 14, 36, 16), GOLD); p.rect((16, 18, 31, 21), INK); p.poly([(18, 9), (32, 6), (34, 15), (20, 19)], WHT); p.line([(19, 9), (27, 13), (33, 7)], LGREY, 1); p.rect((29, 15, 31, 16), RED); p.rect((11, 18, 36, 19), GOLD); p.rect((17, 19, 30, 21), INK); p.rect((16, 25, 31, 32), WHT); p.poly([(16, 25), (31, 25), (24, 30)], LBLUE)


def phone_box(p):
    p.rect((0, 0, 47, 47), LPURP); houses(p, 40, (PURP, LPURP, LPURP, PURP)); pavement(p, 40); p.rect((11, 4, 36, 44), TEAL); p.rect((9, 2, 38, 8), DGRN); p.rect((16, 4, 31, 6), WHT); p.rect((14, 11, 33, 41), LBLUE); [p.rect((14, y, 33, y), TEAL) for y in (18, 25, 32)]; p.rect((23, 11, 24, 41), TEAL); p.rect((26, 15, 32, 28), INK); p.rrect((27, 16, 29, 24), 1, YEL); p.rect((31, 17, 31, 18), RED); p.rect((31, 21, 31, 22), WHT); p.line([(28, 24), (29, 30), (26, 34)], INK, 1); p.rect((9, 42, 38, 44), DGRN)


def street_clock(p):
    p.rect((0, 0, 47, 47), LBLUE); tree(p, 6, 42, 22, GRN, BRN); tree(p, 42, 42, 18, GRN, BRN); pavement(p, 41); p.rect((21, 28, 26, 44), INK); p.rect((17, 42, 30, 45), INK); p.rect((19, 30, 28, 32), GOLD); p.circle(23, 15, 14, INK); p.circle(23, 15, 12, WHT); p.poly([(18, 2), (29, 2), (23, -3)], GOLD); [p.line([at(23, 15, a, 9), at(23, 15, a, 11)], INK if a % 90 else RED, 2) for a in range(0, 360, 30)]; p.line([(23, 15), (23, 7)], INK, 2); p.line([(23, 15), (29, 18)], INK, 2); p.circle(23, 15, 1, RED)


def square_fountain(p):
    p.rect((0, 0, 47, 47), CREAM); houses(p, 34, (CORAL, YEL, CORAL, YEL), BRN); p.rect((0, 34, 47, 47), LGREY); [p.arc((23 - w, 6, 24 + w, 50), 180, 360, LBLUE, 2) for w in (6, 12)]; p.rect((22, 5, 25, 17), LBLUE); p.ell((13, 20, 34, 25), GREY); p.ell((15, 20, 32, 23), SKY); p.rect((21, 24, 26, 36), GREY); p.ell((3, 33, 44, 45), GREY); p.ell((6, 34, 41, 42), BLUE); [p.ell((x, 37, x + 5, 39), WHT) for x in (11, 21, 31)]; p.sparks(((9, 14), (38, 14)), LBLUE)


def statue_pigeons(p):
    p.rect((0, 0, 47, 47), SKY); p.ell((-8, 8, 16, 44), GRN); p.ell((32, 4, 56, 44), GRN); pavement(p, 40, CREAM, TAN); p.rect((12, 30, 35, 44), LGREY); p.rect((10, 28, 37, 31), GREY); p.rect((16, 35, 31, 39), GOLD); p.circle(23, 6, 4, TEAL); p.poly([(17, 11), (30, 11), (32, 28), (15, 28)], TEAL); p.line([(29, 12), (37, 5)], TEAL, 3); p.line([(18, 13), (13, 20)], TEAL, 3); p.rect((36, 1, 39, 6), YEL); p.rect((23, 12, 23, 28), DGRN); p.rect((19, 20, 28, 21), DGRN)
    for x, y, s in ((6, 42, 1), (41, 42, -1), (22, 2, 1)): p.ell((x - 4, y - 2, x + 4, y + 3), GREY if y > 9 else WHT); p.circle(x + s * 4, y - 3, 2, PURP if y > 9 else WHT); p.dot(x + s * 7, y - 3, ORG)


def roadworks(p):
    p.rect((0, 0, 47, 47), GREY); p.rect((0, 0, 47, 12), LGRN); p.ell((6, 26, 44, 46), DBRN); p.ell((10, 29, 40, 44), BRN); p.ell((-6, 24, 14, 40), TAN); p.rect((2, 9, 45, 21), WHT); [p.poly([(x, 9), (x + 6, 9), (x + 1, 21), (x - 5, 21)], RED) for x in range(6, 50, 12)]; p.rect((0, 9, 1, 21), GREY); p.rect((46, 9, 47, 21), GREY); [p.rect((x, 21, x + 2, 30), ORG) for x in (6, 39)]; [p.circle(x, 6, 3, YEL) for x in (7, 40)]
    p.poly([(31, 45), (36, 28), (38, 28), (43, 45)], ORG); p.rect((33, 37, 41, 39), WHT); p.rect((29, 44, 45, 46), ORG); p.line([(16, 41), (25, 22)], YEL, 2); p.poly([(13, 38), (19, 41), (15, 47), (11, 44)], INK); p.line([(20, 33), (31, 38)], BLUE, 2)


def zebra_crossing(p):
    p.rect((0, 0, 47, 47), INK); p.rect((0, 0, 47, 7), LGRN); p.rect((0, 7, 47, 10), LGREY); p.rect((0, 43, 47, 47), LGREY); [p.rect((x, 13, x + 4, 40), WHT) for x in range(1, 48, 9)]; [p.ell((x, 32 - y, x + 3, 36 - y), BRN) for x, y in ()]
    for x in (5, 14, 23): p.ell((x - 4, 27, x + 4, 34), YEL); p.circle(x + 3, 25, 3, YEL); p.dot(x + 4, 24, INK); p.rect((x + 6, 25, x + 7, 26), RED); p.rect((x - 1, 34, x, 37), RED)
    p.ell((27, 19, 43, 33), BRN); p.circle(41, 14, 4, GRN); p.rect((38, 17, 42, 22), BRN); p.rect((38, 18, 43, 19), LGREY); p.poly([(45, 13), (47, 15), (45, 16)], ORG); p.dot(42, 13, WHT); p.rect((33, 33, 34, 37), ORG); p.rect((38, 33, 39, 37), ORG); p.ell((29, 22, 38, 29), TAN)   # a duck and her young


def bikes_parked(p):
    p.rect((0, 0, 47, 47), CREAM); p.rect((0, 0, 47, 24), CORAL); [p.rect((x, 2, x + 7, 13), LBLUE) for x in (4, 20, 36)]; [p.rect((x - 1, 13, x + 8, 15), WHT) for x in (4, 20, 36)]; p.rect((0, 38, 47, 47), LGREY)
    p.rect((1, 22, 46, 23), GREY); [p.rect((x, 22, x + 1, 42), GREY) for x in (1, 23, 45)]
    for x, c in ((6, BLUE), (29, RED)):
        ring(p, x, 37, 6, INK, 2); ring(p, x + 12, 37, 6, INK, 2); p.line([(x, 37), (x + 3, 27), (x + 10, 27), (x + 6, 37), (x + 3, 27)], c, 2); p.line([(x + 9, 24), (x + 12, 37)], c, 2); p.line([(x + 8, 23), (x + 12, 22)], INK, 2); p.rect((x + 1, 24, x + 5, 25), BRN)
    p.rect((38, 16, 44, 22), YEL); p.rect((17, 17, 22, 22), ORG)


def charging_post(p):
    p.rect((0, 0, 47, 47), SKY); p.rect((0, 30, 47, 47), GREY); p.rect((0, 30, 47, 32), LGREY); p.rrect((17, 18, 55, 38), 5, TEAL); p.poly([(24, 19), (29, 9), (49, 9), (49, 19)], TEAL); p.poly([(27, 18), (31, 11), (47, 11), (47, 18)], LBLUE); p.rect((37, 11, 38, 30), DGRN); p.circle(28, 38, 6, INK); p.circle(28, 38, 3, LGREY); p.rect((17, 25, 20, 27), YEL); p.rect((21, 22, 25, 26), INK); p.rrect((2, 8, 12, 40), 2, WHT); p.rect((4, 11, 10, 19), INK); p.poly([(8, 11), (5, 16), (7, 16), (6, 19), (10, 14), (8, 14)], YEL); p.rect((4, 23, 10, 24), LGRN); p.rect((1, 39, 13, 42), INK)
    p.tube([(12, 28), (16, 36), (20, 33), (22, 26)], ORG, 2); [p.rect((x, 44, x + 6, 45), WHT) for x in (4, 20, 36)]


def chestnut_cart(p):
    p.rect((0, 0, 47, 47), NAVY); houses(p, 40, (PURP, DPURP, PURP, DPURP)); p.rect((0, 40, 47, 47), GREY); p.poly([(3, 6), (44, 6), (47, 15), (0, 15)], RED); [p.poly([(x, 6), (x + 4, 6), (x + 4, 15), (x - 1, 15)], WHT) for x in (9, 20, 31, 42)]; p.rect((4, 15, 5, 26), BRN); p.rect((42, 15, 43, 26), BRN); p.rect((3, 26, 44, 39), BRN); p.rect((3, 26, 44, 28), GOLD); p.ell((8, 21, 30, 28), INK); [p.ell((x, y, x + 4, y + 3), RUST) for x, y in ((10, 21), (15, 20), (20, 20), (24, 22), (13, 23), (19, 23))]; [p.rect((x, y, x + 1, y), CREAM) for x, y in ((12, 22), (17, 21), (22, 21), (15, 24), (21, 24))]; steam(p, (17, 23), 19, 4, LGREY)
    p.poly([(33, 19), (39, 19), (36, 27)], CREAM); p.circle(35, 18, 1, RUST); p.circle(37, 18, 1, RUST); p.rect((9, 31, 24, 36), ORG); p.rect((11, 32, 22, 35), YEL); p.circle(12, 41, 5, INK); p.circle(12, 41, 2, GOLD); p.circle(36, 41, 5, INK); p.circle(36, 41, 2, GOLD)


def simit_cart(p):
    p.rect((0, 0, 47, 47), SKY); cloud(p, 38, 8, WHT); pavement(p, 39, CREAM, TAN); p.rect((5, 10, 40, 27), RED); p.rect((7, 13, 38, 26), LBLUE); p.rect((3, 7, 42, 11), YEL); p.rect((7, 19, 38, 20), WHT)
    for y in (16, 23):
        for x in (11, 18, 25, 32): ring(p, x, y, 3, ORG, 2); p.dot(x - 2, y - 2, CREAM); p.dot(x + 2, y + 1, CREAM)
    p.rect((3, 27, 42, 37), RED); p.rect((9, 29, 36, 34), WHT); p.txt(13, 29, 'SIMIT', RED); p.rect((42, 28, 47, 29), BRN); [(p.circle(x, 39, 6, INK), p.circle(x, 39, 4, WHT), p.circle(x, 39, 1, RED)) for x in (11, 34)]


def pavement_cafe(p):
    p.rect((0, 0, 47, 47), CREAM); p.rect((3, 12, 44, 34), BRN); p.rect((6, 14, 20, 32), LBLUE); p.rect((26, 14, 41, 32), LBLUE); [p.poly([(x, 3), (x + 6, 3), (x + 6, 12), (x, 12)], c) for x, c in zip(range(0, 48, 6), (GRN, WHT) * 4)]; [p.chord((x, 9, x + 5, 15), 0, 180, c) for x, c in zip(range(0, 48, 6), (GRN, WHT) * 4)]; pavement(p, 36); p.ell((14, 26, 33, 31), WHT); p.rect((23, 30, 24, 43), INK); p.rect((19, 43, 28, 44), INK); cup(p, 20, 27, 5, 4, RED, BRN); p.rect((27, 21, 29, 27), YEL); p.circle(28, 20, 2, PINK)
    for x, s in ((6, 1), (41, -1)): p.rect((x - s * 3 - 1, 21, x - s * 3, 44), ORG); p.rect((min(x - s * 3, x + s * 4), 32, max(x - s * 3, x + s * 4), 34), ORG); p.rect((x + s * 3, 34, x + s * 3 + 1, 44), ORG)


def graffiti_wall(p):
    bricks(p, (0, 0, 47, 47), CORAL, RED); pavement(p, 42); p.ell((4, 8, 32, 38), YEL); p.circle(14, 19, 3, WHT); p.circle(24, 19, 3, WHT); p.circle(15, 19, 1, INK); p.circle(25, 19, 1, INK); p.chord((10, 18, 28, 34), 10, 170, INK); p.chord((14, 26, 24, 34), 20, 160, PINK); p.tube([(33, 34), (38, 24), (34, 16), (42, 8)], TEAL, 4); p.tube([(38, 36), (43, 27), (40, 18)], PURP, 3); p.sparks(((4, 5), (34, 5), (44, 18)), BLUE); [p.line([(x, 36), (x, 39)], YEL, 1) for x in (12, 19, 25)]; p.rrect((40, 33, 45, 44), 1, BLUE); p.rect((41, 31, 44, 33), LGREY); p.rect((36, 38, 39, 44), GRN); p.rect((36, 36, 38, 38), LGREY)


def after_rain(p):
    pavement(p, 0, LGREY, GREY); p.ell((2, 14, 45, 44), BLUE); p.ell((5, 17, 42, 41), SKY); [p.arc((9 + k, 21 + k, 38 - k, 52 - k), 180, 360, c, 2) for k, c in ((0, RED), (2, YEL), (4, GRN), (6, PURP))]; p.rect((9, 38, 38, 41), SKY); p.ell((25, 35, 36, 38), WHT); p.poly([(3, 2), (14, 4), (12, 9), (5, 8)], ORG); p.line([(8, 5), (12, 12)], RUST, 1)
    p.rrect((27, 0, 33, 16), 2, RED); p.rrect((27, 11, 37, 17), 2, RED); p.rect((27, 16, 37, 18), DRED); p.rrect((38, -4, 44, 11), 2, RED); p.rrect((38, 6, 47, 12), 2, RED); p.rect((38, 11, 47, 13), DRED); [p.line([(x, y), (x + d, y - 3)], BLUE, 1) for x, y, d in ((24, 17, -3), (40, 19, 3), (21, 12, -2))]


def book_exchange(p):
    p.rect((0, 0, 47, 47), LGRN); tree(p, 5, 42, 30, GRN, BRN); p.rect((0, 41, 47, 47), GRN); p.rect((23, 32, 26, 46), BRN); p.rect((10, 12, 39, 34), BLUE); p.poly([(7, 13), (42, 13), (25, 1)], RED); p.rect((13, 15, 36, 32), WHT); p.rect((13, 23, 36, 24), BLUE); x = 14
    for i, (w, h, c) in enumerate(((2, 7, RED), (3, 6, YEL), (2, 7, PURP), (3, 5, TEAL), (2, 7, ORG), (3, 6, NAVY))): p.rect((x, 22 - h, x + w - 1, 22), c); x += w + 1
    x = 14
    for i, (w, h, c) in enumerate(((3, 6, GRN), (2, 7, ORG), (3, 5, BLUE), (2, 7, RED), (3, 6, PURP), (2, 7, YEL))): p.rect((x, 31 - h, x + w - 1, 31), c); x += w + 1
    p.circle(38, 24, 1, YEL); p.heart(22, 6, WHT)


def bottle_bank(p):
    p.rect((0, 0, 47, 47), LBLUE); p.ell((-6, 20, 54, 60), LGRN); pavement(p, 41)
    for x, c, d, b in ((12, GRN, DGRN, LGRN), (35, ORG, RUST, BRN)): p.chord((x - 11, 9, x + 11, 37), 180, 360, c); p.rect((x - 11, 23, x + 11, 43), c); p.rect((x - 11, 40, x + 11, 43), d); p.circle(x - 1, 19, 4, INK); ring(p, x - 1, 19, 5, WHT, 1); p.rect((x - 5, 29, x + 5, 37), WHT); bottle(p, x, 36, 3, 6, b, d)
    p.poly([(21, 3), (25, 5), (17, 18), (13, 15)], DGRN); p.poly([(24, 1), (27, 2), (25, 6), (22, 4)], DGRN); p.rect((26, 0, 27, 1), YEL); p.poly([(41, 4), (45, 7), (38, 17), (34, 14)], BRN)


def washing_alley(p):
    p.rect((0, 0, 47, 47), SKY); p.poly([(0, 0), (13, 0), (17, 40), (0, 47)], CORAL); p.poly([(47, 0), (34, 0), (30, 40), (47, 47)], YEL); p.poly([(17, 39), (30, 39), (47, 47), (0, 47)], GREY); [p.rect((x, y, x + 4, y + 6), BRN) for x, y in ((3, 4), (4, 17), (5, 30), (40, 4), (39, 17), (38, 30))]; [p.rect((x - 1, y + 7, x + 5, y + 8), WHT) for x, y in ((3, 4), (4, 17), (5, 30), (40, 4), (39, 17), (38, 30))]
    for y, cs in ((6, (WHT, RED, BLUE)), (19, (GRN, WHT, PURP))): p.line([(12, y - 2), (23, y), (35, y - 2)], INK, 1); [p.rect((14 + i * 7, y, 19 + i * 7, y + 8), c) for i, c in enumerate(cs)]
    p.rect((16, 8, 17, 14), SKY); p.rect((22, 29, 25, 33), ORG); p.rect((20, 28, 27, 29), INK); p.line([(18, 27), (29, 27)], INK, 1)


def painted_steps(p):
    p.rect((0, 0, 47, 47), LBLUE); p.rect((0, 0, 8, 47), TAN); p.rect((39, 0, 47, 47), TAN); cs = (PURP, BLUE, SKY, GRN, YEL, ORG, RED)
    for i, c in enumerate(cs): y = 5 + i * 6; w = 9 + i; p.rect((23 - w, y, 24 + w, y + 5), c); p.rect((23 - w, y, 24 + w, y + 1), WHT)
    p.rect((2, 6, 6, 14), BRN); p.rect((41, 6, 45, 14), BRN); p.rect((1, 22, 7, 28), GRN); p.rect((40, 22, 46, 28), GRN); p.rect((1, 28, 7, 30), RUST); p.rect((40, 28, 46, 30), RUST); [p.circle(x, y, 1, PINK) for x, y in ((3, 23), (6, 25), (42, 23), (45, 25))]; p.ell((20, 15, 27, 21), INK); p.circle(21, 14, 2, INK); p.rect((26, 17, 30, 18), INK); p.rect((20, 11, 20, 12), INK); p.rect((22, 11, 22, 12), INK)


def umbrella_street(p):
    p.rect((0, 0, 47, 47), SKY); p.poly([(0, 0), (8, 0), (14, 40), (0, 47)], CREAM); p.poly([(47, 0), (39, 0), (33, 40), (47, 47)], CREAM); p.poly([(14, 39), (33, 39), (47, 47), (0, 47)], GREY); [p.rect((x, y, x + 3, y + 5), BRN) for x, y in ((2, 24), (4, 34), (42, 24), (40, 34))]
    for x, y, r, c, d in ((6, 9, 8, RED, WHT), (23, 7, 8, YEL, ORG), (41, 9, 8, TEAL, WHT), (14, 19, 7, PURP, WHT), (33, 19, 7, ORG, WHT), (23, 29, 5, RED, WHT)): p.chord((x - r, y - r, x + r, y + r), 180, 360, c); p.line([(x, y - r), (x - r // 2, y)], d, 1); p.line([(x, y - r), (x + r // 2, y)], d, 1); p.rect((x, y, x, y + 4), INK)
    p.rect((21, 36, 23, 42), NAVY); p.circle(22, 35, 1, SKIN); p.rect((26, 37, 28, 42), RED); p.circle(27, 36, 1, SKIN)


def hopscotch(p):
    p.rect((0, 0, 47, 47), GREY); cs = {1: YEL, 2: PINK, 3: SKY, 4: LGRN, 5: ORG, 6: WHT}
    def box(x, y, n): p.rect((x, y, x + 10, y + 9), WHT); p.rect((x + 1, y + 1, x + 9, y + 8), cs[n]); p.txt(x + 4, y + 2, str(n), INK)
    box(18, 37, 1); box(18, 28, 2); box(12, 19, 3); box(24, 19, 4); box(18, 10, 5); p.chord((15, -1, 31, 20), 180, 360, WHT); p.chord((17, 1, 29, 18), 180, 360, RED); p.poly([(2, 38), (9, 36), (11, 42), (4, 44)], LPURP); p.poly([(38, 6), (45, 9), (43, 13), (36, 10)], YEL); p.poly([(39, 36), (46, 38), (45, 42), (38, 40)], TEAL); p.circle(41, 24, 3, BRN); p.circle(6, 14, 3, LGREY)


def drinking_tap(p):
    p.rect((0, 0, 47, 47), LGRN); p.rect((6, 7, 41, 43), LGREY); p.poly([(4, 8), (43, 8), (23, -2)], GREY); p.chord((11, 12, 36, 38), 180, 360, WHT); p.rect((11, 25, 36, 33), WHT); tiles(p, (14, 20, 33, 32), 5, BLUE, SKY); p.rect((19, 14, 28, 16), GOLD); p.rect((21, 23, 30, 26), GOLD); p.rect((20, 20, 23, 23), RED); p.rect((28, 26, 30, 28), GOLD); p.rect((28, 29, 30, 37), LBLUE); p.rect((8, 36, 39, 43), GREY); p.ell((11, 35, 36, 40), BLUE); p.rect((28, 29, 30, 37), LBLUE); p.rect((0, 43, 47, 47), GRN); p.ell((1, 36, 9, 42), BRN); p.circle(2, 35, 2, BRN); p.dot(0, 35, ORG); p.rect((4, 42, 4, 44), ORG)


def cash_machine(p):
    bricks(p, (0, 0, 47, 47), CREAM, TAN); p.rrect((7, 3, 40, 44), 2, BLUE); p.rect((7, 3, 40, 9), NAVY); p.circle(13, 6, 1, YEL); p.rect((17, 5, 34, 6), WHT); p.rect((11, 12, 29, 24), INK); p.rect((13, 14, 27, 22), LGRN); p.rect((15, 16, 22, 16), DGRN); p.rect((15, 19, 25, 19), DGRN); [p.rect((32 + i * 2, 12 + j * 3, 32 + i * 2, 13 + j * 3), WHT) for i in range(3) for j in range(4)]; p.rect((31, 25, 37, 27), INK); p.rect((32, 25, 36, 30), ORG); p.rect((10, 29, 29, 32), INK); p.poly([(12, 31), (27, 31), (28, 40), (11, 40)], GRN); p.circle(19, 35, 2, WHT); p.rect((13, 37, 14, 38), WHT); p.rect((24, 37, 25, 38), WHT); arm(p, 33, 41, 'b', SKIN, RED, 6, None, 3)


def tree_grille(p):
    p.rect((0, 0, 47, 47), LBLUE); pavement(p, 30, CREAM, TAN); p.ell((8, 32, 39, 46), GREY); p.ell((11, 34, 36, 44), INK); [p.line([(23, 39), at(23, 39, a, 14, .5)], GREY, 1) for a in range(0, 360, 30)]; p.rect((20, 18, 26, 40), BRN); p.rect((21, 20, 22, 38), DBRN); [p.circle(x, y, r, GRN) for x, y, r in ((12, 12, 9), (34, 12, 9), (23, 8, 11), (23, 17, 8))]; [p.circle(x, y, 2, PINK) for x, y in ((9, 9), (17, 5), (29, 6), (37, 11), (14, 16), (24, 13), (32, 17), (22, 20))]; p.rect((15, 27, 16, 41), LGREY); p.rect((30, 27, 31, 41), LGREY); p.rect((15, 29, 31, 30), LGREY)


def flower_baskets(p):
    p.rect((0, 0, 47, 47), SKY); p.rect((22, 4, 25, 47), INK); p.circle(23, 4, 3, YEL); p.rect((4, 9, 43, 10), INK); p.arc((6, 9, 24, 27), 200, 270, INK, 1); [p.line([(x, 10), (x + d, 20)], INK, 1) for x in (9, 38) for d in (-6, 6)]
    for x in (9, 38): p.chord((x - 9, 12, x + 9, 31), 0, 180, BRN); [p.circle(x + a, b, 3, GRN) for a, b in ((-6, 21), (0, 19), (6, 21), (-7, 26), (7, 26))]; [p.circle(x + a, b, 2, c) for a, b, c in ((-6, 19, RED), (0, 17, PINK), (6, 19, YEL), (-3, 22, WHT), (4, 23, RED), (-8, 27, PINK), (8, 28, PINK), (-7, 32, GRN), (7, 33, GRN))]
    p.rect((0, 42, 47, 47), LGREY); p.rect((19, 40, 28, 44), INK)


def street_sweeper(p):
    p.rect((0, 0, 47, 47), LBLUE); houses(p, 36, (YEL, CORAL, YEL, CORAL), WHT); pavement(p, 36); p.poly([(20, 18), (41, 18), (39, 40), (22, 40)], GRN); p.rect((18, 15, 43, 19), DGRN); p.circle(24, 41, 3, INK); p.circle(38, 41, 3, INK); p.rect((42, 17, 47, 18), INK); p.rect((25, 24, 36, 31), WHT); p.circle(30, 27, 2, GRN); p.line([(14, 5), (19, 40)], BRN, 2); p.poly([(15, 34), (22, 33), (24, 44), (13, 44)], YEL); [p.line([(x, 37), (x - 1, 44)], GOLD, 1) for x in (17, 20)]; [p.ell((x, y, x + 3, y + 2), ORG) for x, y in ((3, 42), (7, 39), (1, 37), (9, 44))]; p.line([(36, 15), (40, 3)], RED, 2); p.rect((37, 2, 44, 5), GREY)


def road_hump(p):
    p.rect((0, 0, 47, 47), LGRN); p.rect((0, 0, 47, 14), SKY); p.rect((0, 30, 47, 47), GREY); p.ell((20, 32, 54, 50), INK); [p.poly([(x, 32 + abs(x - 37) // 5), (x + 4, 32 + abs(x - 37) // 5), (x + 2, 44), (x - 2, 44)], YEL) for x in (26, 34, 42)]; p.rect((0, 42, 47, 47), GREY); [p.rect((x, 44, x + 7, 45), WHT) for x in (3, 18, 33)]
    p.poly([(0, 20), (9, 18), (20, 24), (20, 32), (0, 34)], RED); p.poly([(0, 9), (6, 9), (12, 19), (0, 21)], RED); p.poly([(0, 11), (5, 11), (9, 18), (0, 19)], LBLUE); p.circle(11, 36, 5, INK); p.circle(11, 36, 2, LGREY); p.rect((17, 24, 19, 27), YEL); p.rect((37, 10, 38, 31), INK); p.poly([(37, -2), (48, 15), (27, 15)], RED); p.poly([(37, 3), (44, 13), (31, 13)], WHT); p.chord((33, 9, 42, 17), 180, 360, INK)


BACK = {k[len(P):]: SKY for k in NAMES}

if __name__ == '__main__': run(NAMES, BACK, globals(), 'street', P)

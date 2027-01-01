"""Draws the twenty-six pictures that bring the Birthday theme to fifty levels (LevelSources/birthday), one pixel per cube.

More of a birthday party: cupcakes in a stand, the candle blown out, a dinosaur cake, a pirate map, a bouncy castle, pass the
parcel, face paint, a magic wand, sack races, a unicorn, a robot in a hat, the balloon arch, the goody bags, the photo booth.
All of them are this project's own drawings (no icon set, no outside artwork, no brand or character); people are nobody in
particular. The theme places them by measured difficulty.

    python3 Tools/level-art/draw_birthday_to_50.py LevelSources/birthday

Needs Pillow.
"""
from fifty import *

P = 'bday-'
NAMES = {P + k: v for k, v in {
    'cupcake-stand': 'Cupcake Stand', 'candles-out': 'Blowing Out the Candles', 'dino-cake': 'Dinosaur Cake', 'treasure-hunt': 'Party Treasure Hunt', 'bouncy-castle': 'Bouncy Castle', 'pass-the-parcel': 'Pass the Parcel', 'face-paint': 'Face Painted like a Tiger', 'magic-wand': 'Birthday Magic Show',
    'sack-race': 'Party Sack Race', 'unicorn-cake': 'Unicorn Cake', 'party-robot': 'Robot in a Party Hat', 'balloon-arch': 'Balloon Arch', 'goody-bags': 'Party Goody Bags', 'photo-booth': 'Party Photo Booth', 'number-five-cake': 'Number Five Cake', 'party-blower': 'Party Blower',
    'donut-tower': 'Birthday Donut Tower', 'party-hats': 'Row of Party Hats', 'rocket-cake': 'Rocket Cake', 'dance-floor': 'Birthday Dance Floor', 'party-plate': 'Party Plate', 'bubble-machine': 'Bubbles at the Party', 'birthday-calendar': 'Birthday on the Calendar', 'puppet-show': 'Birthday Puppet Show',
    'giant-lollipops': 'Giant Lollipops', 'dog-steals-cake': 'Dog Steals the Cake'}.items()}


def candle(p, x, y, h, c, lit=True):
    p.rect((x - 1, y - h, x + 1, y), c); [p.dot(x - 1 + k % 3, y - 1 - k * 2, WHT) for k in range(h // 2)]
    if lit: p.ell((x - 1, y - h - 5, x + 1, y - h - 1), YEL); p.dot(x, y - h - 2, ORG)
def balloon(p, x, y, r, c, d=WHT): p.ell((x - r, y - r - 1, x + r, y + r), c); p.rect((x - 1, y + r, x + 1, y + r + 1), c); p.line([(x - r // 2, y - r // 2), (x - r // 2, y - r // 2 - 1)], d, 1)
def confetti(p, pts, *cs): [p.rect((x, y, x + 1, y + 1), cs[i % len(cs)]) for i, (x, y) in enumerate(pts)]
def cupcake(p, x, y, icing, case, top=RED): p.poly([(x - 4, y - 5), (x + 4, y - 5), (x + 3, y), (x - 3, y)], case); p.ell((x - 5, y - 9, x + 5, y - 4), icing); p.ell((x - 3, y - 12, x + 3, y - 7), icing); p.circle(x, y - 12, 1, top)


def cupcake_stand(p):
    p.rect((0, 0, 47, 47), LPURP); p.rect((0, 43, 47, 47), PURP); p.rect((22, 8, 25, 43), GOLD); [p.rect((a, y, b, y + 1), WHT) for a, b, y in ((12, 35, 15), (7, 40, 28), (2, 45, 41))]
    cupcake(p, 18, 14, PINK, BLUE); cupcake(p, 30, 14, YEL, RED, TEAL); [cupcake(p, x, 27, a, b, t) for x, a, b, t in ((12, WHT, TEAL, RED), (24, BRN, ORG, RED), (36, PINK, BLUE, YEL))]; [cupcake(p, x, 40, a, b, t) for x, a, b, t in ((7, YEL, RED, TEAL), (18, PINK, TEAL, RED), (30, WHT, RED, BLUE), (41, BRN, BLUE, YEL))]; p.circle(24, 6, 2, GOLD)


def candles_out(p):
    p.rect((0, 0, 47, 47), TEAL); head(p, 10, 17, 8, SKIN, BRN, mouth=None); p.circle(17, 21, 2, RED); p.poly([(3, 9), (16, 7), (7, -2)], YEL); p.chord((0, 25, 20, 48), 180, 360, ORG); [p.line([(a, 20), (b, 19 + i)], WHT, 1) for i, (a, b) in enumerate(((20, 25), (20, 24)))]; p.rect((21, 32, 46, 44), PINK); p.rect((21, 32, 46, 35), WHT); [p.chord((x, 33, x + 4, 39), 0, 180, WHT) for x in range(21, 46, 5)]; p.rect((19, 44, 47, 47), GREY)
    for x, c in ((26, BLUE), (34, PURP), (42, BLUE)): candle(p, x, 31, 8, c, False); p.line([(x, 21), (x + 2, 18), (x, 15), (x + 2, 11)], LGREY, 1)


def dino_cake(p):
    p.rect((0, 0, 47, 47), SKY); p.rect((0, 41, 47, 47), ORG); p.ell((3, 38, 44, 44), WHT); p.ell((9, 19, 33, 41), GRN); p.rect((9, 31, 33, 40), GRN); p.poly([(28, 24), (34, 8), (41, 8), (38, 30)], GRN); p.ell((32, 5, 46, 15), GRN); p.poly([(10, 30), (2, 37), (4, 40), (14, 39)], GRN); [p.poly([at(21, 31, a - 9, 11), at(21, 31, a, 17), at(21, 31, a + 9, 11)], YEL) for a in range(190, 311, 20)]; p.circle(40, 9, 1, INK); p.rect((41, 12, 45, 12), DGRN)
    [p.circle(x, y, 2, LGRN) for x, y in ((16, 28), (24, 26), (20, 34), (28, 33))]; p.rect((12, 36, 16, 41), DGRN); p.rect((26, 36, 30, 41), DGRN); candle(p, 21, 12, 5, RED); confetti(p, ((4, 6), (10, 12), (6, 20), (44, 22), (42, 30)), PINK, WHT)


def treasure_hunt(p):
    p.rect((0, 0, 47, 47), TEAL); p.poly([(3, 7), (16, 4), (31, 8), (45, 4), (44, 40), (30, 44), (16, 40), (4, 44)], CREAM); p.poly([(16, 4), (31, 8), (30, 44), (16, 40)], TAN); p.ell((6, 10, 14, 17), GRN); p.poly([(22, 20), (28, 20), (25, 12)], BRN); p.ell((33, 14, 42, 20), SKY); [p.rect((x, y, x + 2, y + 1), RED) for x, y in ((9, 22), (12, 26), (16, 29), (21, 30), (26, 29), (30, 26), (33, 29))]; p.line([(34, 31), (41, 38)], RED, 3); p.line([(41, 31), (34, 38)], RED, 3); p.circle(9, 36, 4, BRN); p.circle(9, 36, 2, YEL); gift(p, (18, 33, 26, 40), PURP, YEL)


def bouncy_castle(p):
    p.rect((0, 0, 47, 47), SKY); p.rect((0, 41, 47, 47), LGRN); p.rect((5, 14, 42, 42), YEL); p.rect((10, 17, 37, 34), ORG); p.rrect((2, 31, 45, 43), 4, RED); [p.rect((x, 31, x + 1, 43), DRED) for x in (12, 23, 34)]
    for x in (5, 42): p.rrect((x - 5, 11, x + 5, 42), 4, BLUE); p.poly([(x - 6, 12), (x + 6, 12), (x, 1)], PURP); [p.rect((x - 5, y, x + 5, y), SKY) for y in (20, 29)]
    p.chord((10, 8, 37, 26), 180, 360, RED)
    for x, y, c, h in ((18, 20, TEAL, BRN), (29, 17, PINK, INK)): p.circle(x, y, 3, SKIN); p.chord((x - 3, y - 4, x + 3, y + 2), 180, 360, h); p.rect((x - 2, y + 3, x + 2, y + 8), c); p.line([(x - 2, y + 4), (x - 5, y)], SKIN, 1); p.line([(x + 2, y + 4), (x + 5, y)], SKIN, 1); p.rect((x - 3, y + 9, x - 1, y + 11), NAVY); p.rect((x + 1, y + 9, x + 3, y + 11), NAVY)


def pass_the_parcel(p):
    p.rect((0, 0, 47, 47), YEL); p.ell((4, 6, 43, 44), ORG); gift(p, (16, 18, 31, 31), PURP, WHT)
    for i, (c, h, s) in enumerate(((RED, BRN, SKIN), (BLUE, INK, TAN), (TEAL, YEL, SKIN), (PINK, INK, SKIN), (TEAL, BRN, TAN), (RED, BRN, SKIN))): a = i * 60 - 90; x, y = at(23.5, 25, a, 19); q = at(23.5, 25, a, 14); p.circle(round(q[0]), round(q[1]), 4, c); p.circle(round(x), round(y), 4, s); u = at(x, y, a, 1); p.circle(round(u[0]), round(u[1]), 3, h)


def face_paint(p):
    p.rect((0, 0, 47, 47), PURP); head(p, 21, 23, 15, ORG, BRN, mouth=None, eyes=INK); p.ell((12, 27, 20, 35), WHT); p.ell((22, 27, 30, 35), WHT); p.poly([(18, 26), (24, 26), (21, 30)], INK); p.rect((18, 34, 24, 35), RED); [p.poly([(a, y), (a + s * 7, y + 1), (a, y + 2)], INK) for a, s in ((6, 1), (36, -1)) for y in (20, 25, 30)]; [p.poly([(x, 17), (x + 2, 17), (x + 1, 22)], INK) for x in (16, 20, 24)]; p.chord((8, 38, 34, 60), 180, 360, TEAL); p.rect((13, 22, 15, 24), WHT); p.rect((27, 22, 29, 24), WHT); p.rect((14, 23, 15, 24), INK); p.rect((27, 23, 28, 24), INK)
    p.line([(46, 42), (38, 32)], BRN, 2); p.poly([(36, 28), (40, 31), (37, 34)], ORG); [p.circle(x, y, 2, c) for x, y, c in ((40, 6, RED), (44, 11, YEL), (40, 15, BLUE))]


def magic_wand(p):
    p.rect((0, 0, 47, 47), DPURP); p.poly([(13, 27), (34, 27), (32, 45), (15, 45)], INK); p.ell((8, 23, 39, 30), INK); p.ell((12, 24, 35, 29), GREY); p.rect((14, 33, 33, 36), RED); p.ell((19, 10, 26, 22), WHT); p.circle(25, 10, 3, WHT); p.poly([(27, 9), (31, 11), (27, 12)], ORG); p.dot(26, 9, INK); p.poly([(21, 15), (10, 8), (12, 18)], WHT); p.rect((20, 21, 27, 26), WHT); p.line([(33, 20), (44, 9)], INK, 3); p.line([(33, 20), (35, 18)], WHT, 3); p.line([(43, 10), (45, 8)], WHT, 3)
    p.star(38, 20, YEL); p.sparks(((6, 5), (18, 4), (37, 4), (5, 22), (42, 30)), YEL, PINK); [p.rect((x, y, x + 4, y + 6), c) for x, y, c in ((2, 34, WHT), (41, 37, WHT))]; p.dot(4, 37, RED); p.dot(43, 40, INK)


def sack_race(p):
    p.rect((0, 0, 47, 47), SKY); p.rect((0, 32, 47, 47), LGRN); p.line([(0, 4), (24, 8), (47, 4)], BRN, 1); [p.poly([(x, 5 + (x > 8) * 2 - (x > 32) * 2), (x + 6, 5 + (x > 8) * 2 - (x > 32) * 2), (x + 3, 12 + (x > 8) * 2 - (x > 32) * 2)], c) for x, c in ((2, RED), (12, YEL), (22, BLUE), (32, ORG), (41, RED))]
    for x, y, c, h, s in ((10, 22, RED, BRN, SKIN), (24, 18, YEL, INK, TAN), (38, 23, BLUE, ORG, SKIN)): head(p, x, y, 4, s, h); p.rrect((x - 4, y + 5, x + 4, y + 11), 1, c); p.poly([(x - 5, y + 10), (x + 5, y + 10), (x + 6, y + 21), (x - 6, y + 21)], TAN); p.rect((x - 5, y + 10, x + 5, y + 11), BRN); p.rect((x - 5, y + 8, x - 4, y + 10), s); p.rect((x + 4, y + 8, x + 5, y + 10), s); p.ell((x - 5, 44, x + 5, 46), GRN)


def unicorn_cake(p):
    p.rect((0, 0, 47, 47), LPURP); p.rect((0, 42, 47, 47), PURP); p.rect((6, 41, 41, 43), GREY); p.rrect((9, 19, 38, 41), 3, WHT); p.ell((9, 15, 38, 24), WHT); p.poly([(20, 16), (27, 16), (24, 0)], YEL); [p.line([(21, y), (26, y - 2)], ORG, 1) for y in (13, 9, 5)]; p.poly([(10, 17), (16, 15), (11, 8)], PINK); p.poly([(37, 17), (31, 15), (36, 8)], PINK); [p.circle(x, y, 3, c) for x, y, c in ((13, 18, PINK), (19, 17, TEAL), (29, 17, PINK), (35, 18, YEL), (8, 22, YEL), (39, 23, TEAL), (40, 29, PINK))]; p.arc((13, 24, 20, 31), 0, 180, INK, 1); p.arc((27, 24, 34, 31), 0, 180, INK, 1); p.circle(13, 34, 2, PINK); p.circle(34, 34, 2, PINK); p.arc((20, 29, 27, 36), 20, 160, RED, 1)


def party_robot(p):
    p.rect((0, 0, 47, 47), YEL); p.poly([(17, 12), (30, 12), (24, 0)], RED); [p.circle(x, y, 1, WHT) for x, y in ((21, 10), (26, 9), (23, 5))]; p.rrect((12, 12, 35, 27), 2, GREY); p.rect((15, 15, 32, 24), INK); p.circle(20, 19, 2, SKY); p.circle(27, 19, 2, SKY); p.rect((20, 23, 27, 23), LGRN); p.rect((9, 17, 11, 22), ORG); p.rect((36, 17, 38, 22), ORG); p.rect((21, 27, 26, 29), INK); p.rrect((11, 29, 36, 44), 2, TEAL); p.heart(20, 32, RED); p.rect((14, 40, 33, 42), LGREY); [p.rect((x, 40, x + 1, 42), c) for x, c in ((16, RED), (20, YEL), (24, BLUE), (28, GRN))]
    p.tube([(11, 32), (5, 36), (5, 41)], GREY, 3); p.tube([(36, 32), (42, 28), (42, 22)], GREY, 3); p.line([(42, 21), (42, 14)], WHT, 1); balloon(p, 42, 8, 4, PINK); p.rect((14, 45, 20, 47), INK); p.rect((27, 45, 33, 47), INK); confetti(p, ((4, 5), (8, 11), (4, 24), (33, 4)), RED, BLUE)


def balloon_arch(p):
    p.rect((0, 0, 47, 47), LBLUE); p.rect((0, 41, 47, 47), TAN); cs = (PINK, YEL, RED, WHT, TEAL)
    for i in range(15): a = 176 + i * 13.4; x, y = at(23.5, 30, a, 19, 1.25); p.circle(round(x), round(y), 4, cs[i % 5]); p.dot(round(x) - 1, round(y) - 2, WHT if cs[i % 5] != WHT else PINK)
    for x in (4, 43): p.circle(x, 36, 4, RED if x < 10 else YEL); p.circle(x, 42, 4, TEAL if x < 10 else PINK)
    p.rect((13, 34, 34, 36), WHT); p.rect((15, 36, 17, 45), WHT); p.rect((30, 36, 32, 45), WHT); p.rect((17, 26, 30, 34), PINK); p.rect((17, 26, 30, 28), WHT); candle(p, 21, 25, 4, BLUE); candle(p, 26, 25, 4, BLUE)


def goody_bags(p):
    p.rect((0, 0, 47, 47), TEAL); p.rect((0, 40, 47, 47), DGRN)
    for x, c, d in ((3, PINK, WHT), (17, YEL, RED), (31, PURP, YEL)): p.tube([(x + 3, 21), (x + 3, 15), (x + 10, 15), (x + 10, 21)], WHT, 1); p.ell((x + 1, 15, x + 7, 22), ORG); p.ell((x + 6, 14, x + 12, 22), LGRN); p.poly([(x, 20), (x + 13, 20), (x + 12, 43), (x + 1, 43)], c); [p.poly([(x + k * 3, 20), (x + k * 3 + 2, 18), (x + k * 3 + 3, 20)], c) for k in range(4)]; p.star(x + 4, 28, d); p.rect((x + 1, 37, x + 12, 38), d)
    p.line([(0, 3), (47, 3)], BRN, 1); [balloon(p, x, 6, 3, c) for x, c in ((8, RED), (24, ORG), (40, BLUE))]


def photo_booth(p):
    p.rect((0, 0, 47, 47), RED); p.rect((2, 2, 45, 9), INK); p.txt(7, 3, 'PHOTOS', YEL); p.rect((4, 11, 31, 44), SKY); [p.rect((x, 11, x + 2, 44), PURP) for x in (4, 9)]; [p.rect((x, 11, x + 1, 44), DPURP) for x in (7, 12)]
    for y, h, s, c, m in ((20, BRN, SKIN, YEL, 1), (32, INK, TAN, TEAL, 2)): head(p, 22, y, 5, s, h, mouth=RED); p.chord((14, y + 5, 30, y + 18), 180, 360, c)
    p.rect((17, 31, 27, 34), INK); p.rect((18, 32, 20, 33), PINK); p.rect((24, 32, 26, 33), PINK); p.rect((19, 23, 25, 24), BRN); p.rect((35, 12, 44, 44), WHT); [(p.rect((36, y, 43, y + 8), c), p.circle(39, y + 3, 2, SKIN), p.rect((37, y + 6, 42, y + 8), d)) for y, c, d in ((13, SKY, YEL), (23, PINK, TEAL), (33, YEL, RED))]


def number_five_cake(p):
    p.rect((0, 0, 47, 47), LGRN); p.rect((0, 42, 47, 47), GRN); p.rrect((6, 2, 41, 45), 3, WHT); g = ('#####', '#....', '#....', '####.', '....#', '....#', '#...#', '.###.')
    p.big(11, 4, g, BRN, 5)
    for j, r in enumerate(g):
        for i, ch in enumerate(r):
            if ch == '#': x, y = 11 + i * 5, 4 + j * 5; p.rect((x, y, x + 4, y + 3), PINK); p.rect((x + 1, y + 1, x + 2, y + 2), (YEL, RED, BLUE, WHT)[(i + j) % 4])
    p.sparks(((3, 6), (44, 10), (3, 30), (44, 34)), YEL)


def party_blower(p):
    p.rect((0, 0, 47, 47), ORG); head(p, 11, 24, 9, SKIN, INK, mouth=None); p.poly([(4, 16), (19, 15), (10, 2)], BLUE); [p.circle(x, y, 1, YEL) for x, y in ((9, 13), (14, 12), (11, 7))]; p.chord((-2, 33, 24, 58), 180, 360, PURP); p.rect((18, 27, 22, 29), WHT); p.poly([(22, 26), (36, 23), (36, 33), (22, 30)], RED); [p.poly([(x, 26 - (x - 22) // 4), (x + 2, 25 - (x - 22) // 4), (x + 2, 30 + (x - 22) // 4), (x, 30 + (x - 22) // 5)], YEL) for x in (25, 31)]; p.circle(39, 28, 6, RED); p.circle(39, 28, 4, YEL); p.circle(39, 28, 2, RED); p.art(28, 6, ('.###', '.#.#', '.#.#', '##.#', '##.#'), WHT); confetti(p, ((26, 15), (36, 14), (43, 8), (44, 18), (32, 39), (40, 42), (28, 44)), TEAL, WHT, PINK)


def donut_tower(p):
    p.rect((0, 0, 47, 47), SKY); p.rect((0, 42, 47, 47), TEAL); p.rect((4, 40, 43, 42), WHT)
    for x, y, c, d in ((10, 35, PINK, WHT), (23, 35, BRN, YEL), (37, 35, WHT, RED), (16, 24, YEL, RED), (30, 24, PINK, BLUE), (23, 13, BRN, WHT)): p.circle(x, y, 6, GOLD); p.ell((x - 6, y - 6, x + 6, y + 4), c); p.circle(x, y - 1, 2, GOLD); p.circle(x, y - 1, 1, SKY); [p.dot(round(a), round(b), d) for a, b in (at(x, y - 1, k, 4) for k in range(20, 380, 60))]
    candle(p, 23, 6, 3, RED); confetti(p, ((5, 6), (10, 14), (38, 8), (42, 17), (4, 22)), RED, YEL)


def party_hats(p):
    p.rect((0, 0, 47, 47), LGRN); p.rect((0, 40, 47, 47), GRN)
    for x, c, d, t, k in ((9, RED, YEL, WHT, 0), (24, BLUE, WHT, YEL, 1), (39, PURP, PINK, WHT, 2)):
        p.poly([(x - 8, 40), (x + 8, 40), (x, 11)], c)
        if k == 0: [p.line([(x - 7 + i, 37 - i * 7), (x + 7 - i, 34 - i * 7)], d, 2) for i in range(4) if i < 3]
        if k == 1: [p.circle(x + a, b, 1, d) for a, b in ((-4, 36), (3, 36), (0, 30), (-2, 23), (2, 24), (0, 17))]
        if k == 2: [p.rect((x - 7 + i, 37 - i * 6, x + 7 - i, 38 - i * 6), d) for i in range(0, 4)]
        p.circle(x, 9, 3, t); [p.line([(x, 9), at(x, 9, a, 5)], t, 1) for a in range(0, 360, 60)]
    confetti(p, ((3, 4), (16, 5), (31, 4), (44, 20), (2, 24), (17, 18)), ORG, TEAL)


def rocket_cake(p):
    p.rect((0, 0, 47, 47), NAVY); p.sparks(((5, 6), (41, 5), (7, 25), (43, 23)), WHT, YEL); p.rect((5, 41, 42, 44), GREY); p.ell((3, 43, 44, 47), LGREY); p.poly([(15, 14), (32, 14), (24, 1)], RED); p.rrect((15, 13, 32, 37), 2, WHT); p.rect((15, 13, 32, 15), ORG); p.circle(23, 22, 5, BLUE); p.circle(23, 22, 3, SKY); p.poly([(15, 27), (7, 38), (15, 37)], RED); p.poly([(32, 27), (40, 38), (32, 37)], RED); p.rect((15, 31, 32, 33), ORG); [p.poly([(x, 37), (x + 5, 37), (x + 2, 43)], YEL) for x in (15, 21, 27)]; p.circle(10, 15, 3, PINK); p.circle(38, 14, 3, TEAL); p.rect((9, 39, 38, 41), PINK)


def dance_floor(p):
    p.rect((0, 0, 47, 24), DPURP); cs = (PINK, YEL, TEAL, BLUE)
    for j in range(4):
        for i in range(6): x0 = lambda v, k: 23.5 + (v - 3) * (7 + k * 1.7); y = 25 + j * 6; p.poly([(x0(i, j), y), (x0(i + 1, j), y), (x0(i + 1, j + 1), y + 6), (x0(i, j + 1), y + 6)], cs[(i * 3 + j * 2 + j // 2) % 4])
    p.rect((23, 0, 24, 3), LGREY); p.circle(23, 8, 6, LGREY); p.check((19, 4, 27, 12), 2, WHT, LGREY); [p.poly([(23, 8), (x, 24), (x + 7, 24)], PURP) for x in (0, 38)]; p.circle(23, 8, 5, LGREY); p.check((20, 5, 26, 11), 2, WHT, LGREY)
    for x, y, c, h in ((12, 22, RED, BRN), (35, 24, WHT, INK)): head(p, x, y, 4, SKIN, h); p.rrect((x - 4, y + 5, x + 4, y + 13), 1, c); p.line([(x - 4, y + 7), (x - 8, y)], SKIN, 2); p.line([(x + 4, y + 7), (x + 8, y + 2)], SKIN, 2); p.line([(x - 2, y + 13), (x - 4, y + 20)], NAVY, 3); p.line([(x + 2, y + 13), (x + 5, y + 20)], NAVY, 3)


def party_plate(p):
    p.check((0, 0, 47, 47), 6, WHT, SKY); p.circle(22, 24, 20, RED); p.circle(22, 24, 18, WHT); p.poly([(10, 15), (25, 11), (24, 22)], YEL); p.poly([(10, 15), (25, 11), (25, 13), (11, 17)], ORG); p.circle(18, 15, 1, RED); p.rect((7, 24, 17, 31), CREAM); p.rect((7, 27, 17, 28), GRN); p.rect((7, 29, 17, 29), RED); [p.rrect((x, 26, x + 2, 36), 1, GOLD) for x in (21, 25, 29)]; p.circle(33, 19, 3, BRN); p.circle(35, 27, 2, GRN); p.circle(14, 36, 3, ORG); p.rect((43, 8, 44, 40), GREY); p.rect((41, 8, 46, 15), GREY); p.rect((42, 8, 42, 12), WHT); p.rect((45, 8, 45, 12), WHT)


def bubble_machine(p):
    p.rect((0, 0, 47, 47), LPURP); p.rect((0, 40, 47, 47), GRN); p.rrect((1, 25, 18, 42), 3, RED); p.circle(10, 33, 5, YEL); p.circle(10, 33, 2, ORG); p.rect((16, 22, 20, 29), INK)
    for x, y, r in ((24, 20, 4), (33, 26, 6), (29, 9, 5), (41, 13, 6), (16, 9, 4), (42, 33, 4), (24, 34, 3), (6, 14, 3)): p.circle(x, y, r, WHT); p.circle(x, y, r - 1, LBLUE); p.rect((x - r // 2, y - r // 2, x - r // 2, y - r // 2), WHT); p.dot(x + 1, y + r - 2, PINK)
    head(p, 32, 37, 4, SKIN, BRN, mouth=RED); p.rect((27, 42, 37, 47), BLUE)


def birthday_calendar(p):
    p.rect((0, 0, 47, 47), PINK); p.rrect((4, 5, 43, 45), 2, WHT); p.rect((4, 5, 43, 14), PURP); [p.rect((x, 2, x + 2, 8), INK) for x in (11, 34)]; p.txt(16, 8, 'JUNE', WHT); cs = (LBLUE, CREAM)
    for k in range(28): i, j = k % 7, k // 7; x, y = 7 + i * 5, 17 + j * 7; p.rect((x, y, x + 3, y + 4), cs[(i + j) % 2])
    p.circle(27, 31, 8, RED); p.circle(27, 31, 6, YEL); p.rect((23, 31, 31, 35), ORG); p.rect((23, 31, 31, 32), WHT); p.rect((27, 28, 27, 31), BLUE); p.rect((27, 26, 27, 27), RED); [p.line([(x, y), (x + 3, y + 3)], GREY, 1) for x, y in ((7, 17), (12, 17), (17, 17), (22, 17))]


def puppet_show(p):
    p.rect((0, 0, 47, 47), LBLUE); p.rect((4, 3, 43, 47), RED); p.rect((8, 8, 39, 29), NAVY); [p.rect((x, 32, x + 3, 47), YEL) for x in range(6, 43, 8)]; p.rect((4, 29, 43, 32), GOLD); p.poly([(4, 3), (43, 3), (24, -4)], GOLD); [p.chord((x, 4, x + 7, 13), 0, 180, YEL) for x in range(8, 39, 8)]; p.poly([(8, 8), (14, 8), (8, 29)], PURP); p.poly([(39, 8), (33, 8), (39, 29)], PURP)
    p.circle(18, 19, 4, GRN); p.circle(16, 15, 2, GRN); p.circle(20, 15, 2, GRN); p.dots(((16, 15), (20, 15)), INK); p.rect((16, 21, 20, 21), RED); p.rect((14, 24, 22, 29), ORG); p.circle(30, 19, 4, SKIN); p.poly([(26, 16), (34, 16), (30, 9)], GOLD); p.rect((29, 21, 31, 21), RED); p.dots(((28, 19), (32, 19)), INK); p.rect((26, 24, 34, 29), PINK)


def giant_lollipops(p):
    p.rect((0, 0, 47, 47), SKY); p.ell((-10, 34, 58, 62), LGRN)
    for x, y, r, c, d in ((12, 17, 10, RED, WHT), (35, 13, 10, YEL, ORG), (27, 33, 7, PINK, PURP)):
        p.rect((x - 1, y + r, x, 47), WHT); p.circle(x, y, r, c); q = [at(x, y, k * 30, k * r / 24) for k in range(25)]; [p.line([q[i], q[i + 1]], d, 2) for i in range(24)]
    [p.bow(x, y, 4, c, c) for x, y, c in ((12, 31, TEAL), (35, 27, RED))]; p.circle(5, 42, 2, WHT); p.circle(42, 43, 2, PINK)


def dog_steals_cake(p):
    p.rect((0, 0, 47, 47), LGRN); p.rect((0, 0, 47, 25), CREAM); p.rect((20, 24, 47, 27), BRN); p.rect((23, 27, 26, 47), BRN); p.rect((43, 27, 46, 47), BRN); p.rect((27, 21, 45, 24), WHT); p.rect((31, 12, 44, 21), PINK); p.rect((31, 12, 44, 14), WHT); p.poly([(31, 12), (36, 12), (33, 21), (31, 21)], CREAM); candle(p, 40, 11, 5, BLUE)
    p.ell((1, 25, 17, 46), BRN); p.circle(15, 20, 7, BRN); p.ell((7, 14, 12, 28), DBRN); p.ell((17, 19, 26, 26), TAN); p.circle(26, 20, 1, INK); p.rect((16, 16, 18, 18), WHT); p.dot(18, 17, INK); p.rect((22, 24, 25, 28), PINK); p.rect((19, 23, 26, 23), INK); p.rect((11, 38, 15, 46), TAN); p.tube([(2, 38), (-1, 31)], BRN, 3); p.rect((9, 27, 17, 28), RED); p.circle(24, 15, 1, WHT); p.circle(27, 17, 1, PINK)


BACK = {k[len(P):]: YEL for k in NAMES}

if __name__ == '__main__': run(NAMES, BACK, globals(), 'birthday', P)

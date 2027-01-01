"""Draws the twenty-six pictures that bring the Labels theme to fifty levels (LevelSources/labels), one pixel per cube.

More of what is printed on boxes, packets, bottles and collars: the oven and the microwave, the nut and the sugar cube, two
to a heavy box, the price and the size, the bin, the rabbit, the cotton and the chillies. Each is drawn in this project's own
way, as a small picture with colour behind it; none is the real certification mark, and no brand is shown.

    python3 Tools/level-art/draw_labels_to_50.py LevelSources/labels

Needs Pillow.
"""
from fifty import *

P = 'lbl-'
NAMES = {P + k: v for k, v in {
    'microwave-safe': 'Microwave Safe', 'oven-safe': 'Oven Safe', 'plastic-code': 'Plastic Code One', 'out-of-reach': 'Keep Out of Reach of Children', 'toxic': 'Toxic', 'sugar-free': 'Sugar Free',
    'contains-nuts': 'Contains Nuts', 'barcode': 'Barcode Sticker', 'price-tag': 'Price Tag', 'half-price': 'Half-Price Sticker', 'nutrition-facts': 'Nutrition Facts', 'serve-chilled': 'Serve Chilled',
    'two-person-lift': 'Two-Person Lift', 'keep-cool': 'Keep Between Two and Eight', 'centre-of-gravity': 'Centre of Gravity', 'do-not-stack': 'Do Not Stack', 'no-knives': 'Do Not Open with a Knife',
    'shake-well': 'Shake Well', 'under-threes': 'Not for Under Threes', 'use-the-bin': 'Put It in the Bin', 'cruelty-free': 'Cruelty Free', 'pure-cotton': 'Pure Cotton', 'size-medium': 'Size Medium',
    'handmade-tag': 'Handmade Tag', 'three-chillies': 'Three Chillies Hot', 'waterproof': 'Waterproof'}.items()}


def quarters(p, a, b, c, d):                                               # the four corners' colours
    p.rect((0, 0, 23, 23), a); p.rect((24, 0, 47, 23), b); p.rect((0, 24, 23, 47), c); p.rect((24, 24, 47, 47), d)
def diamond(p, c=RED, inner=WHT):
    p.poly([(23.5, 0), (47, 23.5), (23.5, 47), (0, 23.5)], c); p.poly([(23.5, 6), (41, 23.5), (23.5, 41), (6, 23.5)], inner)
def barred(p, c=RED, r=21): ring(p, 23, 23, r, c, 4); p.line([(23 - r * .68, 23 - r * .68), (23 + r * .68, 23 + r * .68)], c, 4)
def box(p, x0, y0, x1, y1): p.rect((x0, y0, x1, y1), GOLD); p.rect((x0, y0, x1, y0 + 1), BRN); m = (x0 + x1) // 2; p.rect((m - 1, y0, m + 1, y0 + (y1 - y0) // 2), CREAM)


def microwave_safe(p):
    p.rect((0, 38, 47, 47), TEAL); p.rrect((2, 7, 45, 40), 3, INK); p.rect((4, 9, 43, 38), LGREY); p.rect((6, 11, 33, 36), NAVY); p.poly([(10, 27), (29, 27), (25, 34), (14, 34)], RED); p.rect((9, 26, 30, 27), WHT)
    for x in (13, 19, 25): p.line([(x, 24), (x + 2, 21), (x - 1, 17), (x + 1, 14)], YEL, 2)
    p.rect((36, 12, 41, 16), LGRN); [p.rect((x, y, x + 1, y + 1), ORG) for x in (36, 40) for y in (20, 24, 28)]; p.circle(38, 34, 2, INK); p.rect((6, 40, 11, 42), INK); p.rect((36, 40, 41, 42), INK)


def oven_safe(p):
    p.rrect((4, 2, 43, 45), 3, INK); p.rect((6, 4, 41, 12), RED); [p.circle(x, 8, 2, WHT) for x in (11, 18, 29, 36)]; p.rect((22, 6, 25, 10), YEL); p.rect((6, 14, 41, 43), GREY); p.rect((10, 17, 37, 19), LGREY); p.rect((10, 22, 37, 40), NAVY)
    p.rrect((14, 27, 33, 35), 2, BLUE); p.rect((12, 27, 35, 29), SKY); p.rect((11, 30, 13, 31), SKY); p.rect((34, 30, 36, 31), SKY); p.rect((10, 36, 37, 36), LGREY); [p.poly([(x, 40), (x + 2, 36), (x + 4, 40)], ORG) for x in range(10, 36, 5)]; [p.line([(x, 26), (x + 1, 23)], WHT, 1) for x in (18, 24, 30)]


def plastic_code(p):
    quarters(p, TEAL, SKY, SKY, TEAL); pts = [(24, 2), (46, 40), (2, 40)]
    for i, c in enumerate((GRN, LGRN, DGRN)):
        a, b = pts[i], pts[(i + 1) % 3]; g = math.degrees(math.atan2(b[1] - a[1], b[0] - a[0])); q = lambda t: (a[0] + (b[0] - a[0]) * t, a[1] + (b[1] - a[1]) * t)
        p.line([q(.12), q(.62)], c, 7); p.poly([at(*q(.88), g, 1), at(*q(.6), g + 90, 8), at(*q(.6), g - 90, 8)], c)   # an arrow along each side
    p.txt(20, 18, '1', INK, 3); p.rect((11, 43, 36, 47), WHT); p.rect((15, 45, 32, 45), INK)


def out_of_reach(p):
    p.rect((0, 0, 47, 10), YEL); p.rect((0, 11, 47, 13), BRN); bottle(p, 33, 11, 11, 11, RED, WHT); p.rect((27, 4, 39, 8), WHT); p.rect((32, 5, 33, 8), RED); p.rect((31, 6, 34, 7), RED); p.rect((0, 40, 47, 47), GRN)
    p.circle(17, 29, 6, SKIN); p.chord((10, 22, 23, 34), 180, 360, BRN); p.dot(19, 29, INK); p.dot(15, 29, INK); p.rrect((11, 35, 23, 47), 2, BLUE); p.tube([(21, 37), (26, 29), (29, 23)], SKIN, 3); p.tube([(13, 37), (9, 42)], SKIN, 3); [p.line([(x, 14), (x, 17)], WHT, 1) for x in (29, 33, 37)]
    p.line([(3, 20), (11, 12)], RED, 2); p.line([(3, 12), (11, 20)], RED, 2); p.rect((40, 20, 44, 38), ORG); [p.rect((40, y, 42, y), INK) for y in range(21, 38, 4)]


def toxic(p):
    quarters(p, PURP, LGRN, LGRN, PURP); diamond(p); p.line([(12, 34), (35, 24)], LGREY, 4); p.line([(12, 24), (35, 34)], LGREY, 4); [p.circle(x, y, 2, LGREY) for x in (12, 35) for y in (23, 34)]
    p.circle(23, 18, 8, INK); p.rect((19, 23, 28, 28), INK); p.rect((18, 17, 21, 20), WHT); p.rect((26, 17, 29, 20), WHT); p.rect((23, 22, 24, 23), WHT); [p.rect((x, 26, x, 28), WHT) for x in (21, 23, 25, 27)]


def sugar_free(p):
    quarters(p, PINK, SKY, SKY, PINK); p.circle(23, 23, 20, WHT)
    for x, y in ((13, 24), (24, 24), (18, 14)): p.poly([(x, y), (x + 5, y - 3), (x + 10, y), (x + 5, y + 3)], LBLUE); p.poly([(x, y), (x + 5, y + 3), (x + 5, y + 10), (x, y + 7)], LGREY); p.poly([(x + 10, y), (x + 5, y + 3), (x + 5, y + 10), (x + 10, y + 7)], GREY)
    barred(p)


def contains_nuts(p):
    p.rect((0, 0, 47, 47), ORG); p.circle(23, 23, 22, YEL); p.circle(23, 23, 19, CREAM); p.ell((8, 14, 25, 24), TAN); p.ell((6, 20, 21, 34), TAN); p.ell((12, 16, 21, 29), TAN)
    for x, y in ((11, 18), (16, 17), (21, 19), (10, 24), (15, 23), (10, 29), (15, 29)): p.rect((x, y, x + 1, y + 1), BRN)
    p.circle(32, 29, 7, RUST); p.chord((25, 21, 39, 35), 180, 360, DBRN); p.poly([(30, 22), (34, 22), (32, 18)], DBRN); p.line([(28, 31), (28, 33)], TAN, 1); p.ell((26, 9, 36, 17), DBRN); p.line([(27, 13), (35, 13)], TAN, 1); p.poly([(2, 2), (8, 2), (2, 8)], RED); p.poly([(45, 45), (39, 45), (45, 39)], RED)


def barcode(p):
    p.stripes((0, 0, 47, 47), 8, RED, ORG); p.rrect((3, 7, 44, 41), 2, WHT); x = 6
    for w, g in ((2, 1), (1, 1), (3, 2), (1, 1), (1, 2), (2, 1), (3, 1), (1, 2), (2, 2), (1, 1), (1, 1), (3, 1), (2, 9)):
        if x + w > 43: break
        p.rect((x, 10, x + w - 1, 31), INK); x += w + g
    p.txt(6, 34, '869', INK); p.txt(20, 34, '502', INK); p.txt(34, 34, '71', INK); p.rect((0, 20, 47, 21), GRN)


def price_tag(p):
    p.rect((0, 0, 47, 47), TEAL); p.tube([(8, 9), (3, 4), (9, -1)], WHT, 1); p.poly([(5, 5), (22, 3), (46, 27), (27, 46), (3, 22)], DGOLD); p.poly([(7, 7), (21, 5), (43, 27), (27, 43), (5, 21)], YEL); p.circle(12, 12, 3, TEAL); p.circle(12, 12, 1, WHT)
    p.rrect((16, 18, 33, 32), 1, RED); p.txt(18, 20, '9', WHT, 2); p.txt(27, 20, '9', WHT); p.rect((27, 27, 31, 28), WHT); p.line([(8, 20), (21, 7)], ORG, 1)


def half_price(p):
    quarters(p, PURP, SKY, SKY, PURP); pts = []
    for i in range(32): pts.append(at(23.5, 23.5, i * 11.25, 23 if i % 2 else 18))
    p.poly(pts, RED); p.circle(23, 23, 16, YEL); p.circle(23, 23, 15, RED); p.txt(10, 14, '50', WHT, 2); p.txt(28, 14, '%', YEL, 2); p.rect((11, 27, 36, 35), YEL); p.txt(18, 29, 'OFF', RED)


def nutrition_facts(p):
    p.rect((0, 0, 47, 47), LGRN); p.rect((6, 2, 41, 45), INK); p.rect((8, 4, 39, 43), WHT); p.txt(10, 6, 'FACTS', INK); p.rect((8, 13, 39, 15), INK)
    for i, (w, c, v) in enumerate(((10, ORG, 14), (7, RED, 9), (12, BLUE, 6), (8, GRN, 12), (5, PURP, 4))): y = 18 + i * 5; p.rect((10, y, 10 + w, y + 1), INK); p.rect((24, y, 24 + v, y + 2), c); p.rect((8, y + 3, 39, y + 3), LGREY)
    p.circle(3, 8, 2, RED); p.circle(44, 8, 2, ORG); p.circle(3, 38, 2, YEL); p.circle(44, 38, 2, PURP)


def serve_chilled(p):
    quarters(p, BLUE, NAVY, NAVY, BLUE); p.rrect((15, 15, 32, 45), 4, GRN); p.rect((20, 5, 27, 16), GRN); p.rect((19, 2, 28, 6), RED); p.rect((15, 25, 32, 37), WHT); p.circle(23, 31, 4, ORG); p.rect((18, 18, 18, 42), LGRN)
    for x, y in ((7, 12), (40, 12), (7, 34), (40, 34)): [p.line([at(x, y, a, 6), at(x, y, a + 180, 6)], LBLUE, 1) for a in (0, 60, 120)]
    p.poly([(4, 42), (10, 40), (12, 46), (6, 47)], LBLUE); p.poly([(36, 42), (42, 40), (44, 46), (38, 47)], LBLUE)


def two_person_lift(p):
    p.rect((0, 0, 47, 47), YEL); p.rect((2, 2, 45, 45), INK); p.rect((4, 4, 43, 43), YEL); box(p, 15, 16, 32, 31); p.rect((18, 24, 29, 30), WHT); p.txt(20, 25, '40', RED)
    for x, s in ((9, 1), (38, -1)): p.circle(x, 11, 3, INK); p.rect((x - 2, 15, x + 2, 27), INK); p.line([(x, 17), (x + s * 5, 25), (x + s * 8, 30)], INK, 3); p.line([(x - 1, 27), (x - 1 - s * 2, 41)], INK, 3); p.line([(x + 1, 27), (x + 1 + s * 3, 41)], INK, 3)
    p.poly([(20, 14), (27, 14), (23, 8)], RED); p.rect((22, 13, 25, 15), RED); p.rect((4, 41, 43, 43), ORG)


def keep_cool(p):
    quarters(p, SKY, TEAL, TEAL, SKY); p.rrect((6, 5, 41, 42), 3, WHT); p.rrect((19, 8, 28, 32), 4, INK); p.circle(23, 33, 6, INK); p.rect((21, 10, 26, 32), LBLUE); p.circle(23, 33, 4, BLUE); p.rect((22, 20, 25, 32), BLUE); p.txt(31, 10, '+8', RED); p.txt(31, 24, '+2', BLUE)
    p.rect((29, 12, 30, 12), INK); p.rect((29, 26, 30, 26), INK); p.art(8, 20, ('..#.#..', '...#...', '#..#..#', '.#####.', '#..#..#', '...#...', '..#.#..'), BLUE); p.rect((10, 38, 37, 39), BLUE)


def centre_of_gravity(p):
    p.rect((0, 0, 47, 47), BRN); [p.rect((0, y, 47, y), DBRN) for y in (11, 23, 35)]; p.rrect((5, 3, 42, 44), 2, CREAM); ring(p, 23, 23, 13, INK, 3); p.chord((14, 14, 32, 32), 180, 270, RED); p.chord((14, 14, 32, 32), 0, 90, RED); p.chord((14, 14, 32, 32), 270, 360, WHT)
    p.poly([(23, 23), (14, 23), (23, 14)], RED); p.poly([(24, 24), (33, 24), (24, 33)], RED); p.rect((23, 5, 24, 42), INK); p.rect((7, 23, 40, 24), INK); p.circle(23, 23, 2, YEL); p.rect((7, 5, 11, 9), BLUE); p.rect((36, 38, 40, 42), BLUE)


def do_not_stack(p):
    quarters(p, ORG, YEL, YEL, ORG); p.circle(23, 23, 21, WHT); box(p, 11, 26, 34, 40); box(p, 15, 11, 30, 22); p.line([(18, 24), (21, 24)], INK, 1); p.line([(26, 24), (29, 24)], INK, 1); p.rect((13, 34, 18, 38), WHT); p.rect((29, 34, 32, 38), RED); barred(p)


def no_knives(p):
    quarters(p, SKY, LPURP, LPURP, SKY); p.circle(23, 23, 21, WHT); box(p, 9, 25, 37, 38); p.poly([(20, 24), (34, 6), (38, 10), (24, 26)], GREY); p.line([(21, 24), (35, 8)], LGREY, 1); p.line([(35, 9), (40, 3)], INK, 5); p.rect((12, 31, 17, 35), TEAL); barred(p)


def shake_well(p):
    p.rect((0, 0, 47, 47), PURP); p.poly([(10, 12), (17, 8), (18, 4), (26, 2), (29, 7), (36, 9), (41, 38), (17, 44)], INK); p.poly([(12, 13), (20, 9), (34, 11), (38, 36), (18, 41)], TEAL); p.poly([(20, 5), (26, 4), (27, 8), (20, 9)], WHT); p.poly([(13, 20), (36, 16), (38, 30), (16, 34)], YEL); p.circle(25, 25, 5, ORG); p.circle(25, 25, 2, WHT)
    for x, a in ((4, 120), (1, 120)): p.arc((x, 12, x + 14, 38), 130, 230, WHT, 2)
    for x in (32, 35): p.arc((x, 8, x + 14, 34), 310, 50, WHT, 2)


def under_threes(p):
    quarters(p, LGRN, CORAL, CORAL, LGRN); p.circle(23, 23, 21, WHT); p.circle(23, 24, 13, SKIN); p.rect((16, 21, 18, 24), INK); p.rect((28, 21, 30, 24), INK); p.arc((17, 27, 29, 35), 190, 350, RED, 2); p.tube([(22, 11), (26, 8), (22, 7)], BRN, 2); p.ell((12, 26, 15, 28), PINK); p.ell((31, 26, 34, 28), PINK); barred(p); p.rrect((15, 37, 32, 46), 2, RED); p.txt(18, 39, '0-3', WHT)


def use_the_bin(p):
    p.rect((0, 0, 47, 47), LBLUE); p.rect((2, 2, 45, 45), GRN); p.rect((4, 4, 43, 43), WHT); p.circle(15, 11, 5, INK); p.poly([(10, 17), (20, 17), (19, 30), (11, 30)], INK); p.line([(18, 19), (26, 21), (31, 17)], INK, 3); p.line([(12, 19), (8, 27)], INK, 3); p.line([(13, 30), (11, 42)], INK, 4); p.line([(17, 30), (20, 42)], INK, 4)
    p.poly([(26, 27), (41, 27), (39, 43), (28, 43)], GRN); p.rect((25, 25, 42, 28), DGRN); [p.rect((x, 31, x, 41), WHT) for x in (31, 34, 37)]; p.poly([(31, 13), (36, 11), (37, 17), (32, 18)], ORG); p.line([(35, 20), (35, 23)], RED, 1); p.poly([(33, 22), (37, 22), (35, 24)], RED); p.rect((4, 43, 43, 43), DGRN)


def cruelty_free(p):
    quarters(p, PINK, LPURP, LPURP, PINK); p.circle(23, 23, 22, WHT); ring(p, 23, 23, 22, PURP, 2); p.ell((14, 3, 21, 23), GREY); p.ell((26, 3, 33, 23), GREY); p.ell((16, 6, 19, 20), PINK); p.ell((28, 6, 31, 20), PINK); p.ell((11, 17, 36, 40), GREY); p.ell((16, 27, 31, 39), LGREY)
    p.rect((16, 24, 18, 27), INK); p.rect((29, 24, 31, 27), INK); p.dots(((16, 24), (29, 24)), WHT); p.poly([(21, 29), (26, 29), (23, 32)], PINK); p.rect((22, 34, 25, 37), WHT); p.heart(20, 40, RED); [p.line([(a, b), (c, d)], INK, 1) for a, b, c, d in ((14, 31, 7, 30), (14, 34, 7, 36), (33, 31, 40, 30), (33, 34, 40, 36))]


def pure_cotton(p):
    p.rect((0, 0, 47, 47), SKY); p.stripes((0, 38, 47, 47), 3, TEAL, WHT); p.tube([(24, 40), (23, 30)], BRN, 3); p.tube([(23, 33), (12, 27)], BRN, 2); leaf(p, 24, 37, 15, -3, GRN, DGRN); leaf(p, 23, 38, -14, 0, GRN, DGRN)
    for x, y, r in ((24, 12, 6), (16, 17, 6), (32, 17, 6), (20, 24, 6), (29, 24, 6)): p.circle(x, y, r, WHT)
    p.circle(24, 19, 5, WHT); p.arc((11, 12, 21, 22), 100, 200, LGREY, 1); p.arc((27, 12, 37, 22), 300, 60, LGREY, 1); p.poly([(18, 27), (24, 33), (31, 27), (28, 33), (24, 36), (20, 33)], BRN); p.circle(8, 24, 4, WHT); p.circle(5, 27, 3, WHT); p.circle(11, 27, 3, WHT); p.sparks(((42, 7), (5, 8)), YEL)


def size_medium(p):
    p.rect((0, 0, 47, 47), RED); [p.line([(x, 0), (x - 12, 47)], DRED, 1) for x in range(4, 62, 6)]; p.rect((8, 5, 39, 42), INK); p.rect((10, 7, 37, 40), WHT); p.big(14, 11, ('#...#', '##.##', '#.#.#', '#.#.#', '#...#'), BLUE, 4); p.rect((13, 34, 34, 35), GREY); p.rect((17, 37, 30, 37), GREY)
    for x in range(9, 39, 4): p.rect((x, 3, x + 1, 5), YEL); p.rect((x, 42, x + 1, 44), YEL)


def handmade_tag(p):
    p.rect((0, 0, 47, 47), TEAL); p.tube([(24, 8), (20, 3), (28, -2)], RED, 1); p.poly([(13, 10), (18, 5), (29, 5), (34, 10), (34, 45), (13, 45)], BRN); p.poly([(15, 11), (19, 7), (28, 7), (32, 11), (32, 43), (15, 43)], TAN); p.circle(23, 11, 2, WHT)
    p.rrect((18, 24, 29, 36), 3, SKIN); [p.rect((18 + k * 3, 17 + (k in (0, 3)), 19 + k * 3, 26), SKIN) for k in range(4)]; p.tube([(18, 31), (15, 27)], SKIN, 2); p.heart(20, 26, RED); p.rect((18, 39, 29, 40), BRN); [p.line([(x, y), (x + 3, y + 3)], YEL, 1) for x, y in ((3, 10), (40, 14), (5, 30), (41, 35))]; p.line([(38, 4), (46, 12)], LGREY, 1); p.circle(6, 41, 4, PINK); p.circle(6, 41, 2, WHT)


def three_chillies(p):
    p.rect((0, 0, 47, 47), ORG); p.rrect((2, 4, 45, 43), 4, YEL)
    for i, x in enumerate((7, 20, 33)): p.poly([(x, 15), (x + 8, 15), (x + 9, 24), (x + 5, 34), (x - 1, 39), (x + 1, 30)], RED); p.ell((x, 12, x + 8, 19), RED); p.line([(x + 2, 17), (x + 3, 27)], CORAL, 1); p.rect((x + 1, 11, x + 7, 13), GRN); p.line([(x + 4, 11), (x + 6, 7)], GRN, 2)
    p.rect((0, 0, 47, 2), DRED); p.rect((0, 45, 47, 47), DRED)


def waterproof(p):
    quarters(p, NAVY, BLUE, BLUE, NAVY); p.circle(23, 23, 22, WHT); p.circle(23, 23, 19, SKY)
    p.poly([(16, 15), (31, 15), (37, 21), (35, 27), (31, 25), (32, 39), (15, 39), (16, 25), (12, 27), (10, 21)], YEL); p.circle(23, 12, 6, YEL); p.circle(23, 13, 4, ORG); p.rect((23, 18, 24, 39), ORG); [p.rect((22, y, 25, y + 1), RED) for y in (21, 27, 33)]; p.rect((17, 30, 20, 31), ORG); p.rect((27, 30, 30, 31), ORG)   # a raincoat
    for x, y in ((11, 13), (36, 13), (8, 33), (39, 33)): drop(p, x, y, 1, BLUE)
    for x, y, d in ((15, 7, -3), (31, 7, 3), (23, 3, 0)): p.line([(x, y), (x + d, y - 2)], WHT, 1)


BACK = {k[len(P):]: SKY for k in NAMES} | {'microwave-safe': ORG, 'oven-safe': YEL}

if __name__ == '__main__': run(NAMES, BACK, globals(), 'labels', P)

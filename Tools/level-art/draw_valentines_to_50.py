"""Draws the twenty-six pictures that bring the Valentine's Day theme to fifty levels (LevelSources/valentines), one pixel per cube.

More hearts and sweethearts: a box of chocolates, the key to a heart, a letter sealed with wax, a serenade under a balcony,
hot-air balloon, hedgehogs, foxes, giraffes and two mugs, a picnic for two, a heart in the snow, in the clouds and in the
stitches. All of them are this project's own drawings (no icon set, no outside artwork, no brand); people are nobody in
particular. The theme places them by measured difficulty.

    python3 Tools/level-art/draw_valentines_to_50.py LevelSources/valentines

Needs Pillow.
"""
from fifty import *

P = 'val-'
NAMES = {P + k: v for k, v in {
    'chocolate-box': 'Box of Chocolates', 'key-to-heart': 'Key to My Heart', 'sealed-letter': 'Letter Sealed with Wax', 'serenade': 'Serenade at the Balcony', 'heart-balloon-ride': 'Heart Balloon Ride', 'fox-couple': 'Two Foxes', 'hedgehog-hug': 'Hedgehogs in Love', 'giraffe-kiss': 'Giraffe Kiss',
    'matching-mugs': 'Two Mugs, One Heart', 'picnic-for-two': 'Picnic for Two', 'snow-heart': 'Heart in the Snow', 'cloud-heart': 'Heart-Shaped Cloud', 'cross-stitch': 'Cross-Stitch Heart', 'heart-cookies': 'Heart Cookies', 'ring-box': 'Ring in a Box', 'heart-pizza': 'Heart-Shaped Pizza',
    'paper-hearts': 'String of Paper Hearts', 'heart-kite': 'Heart Kite', 'cat-tails': 'Cats with Heart Tails', 'park-bench-pair': 'Pair on a Park Bench', 'heart-keys': 'Heart on the Keys', 'glass-heart': 'Heart in the Window', 'rose-petals': 'Rose Petal Path', 'heart-waffles': 'Heart Waffles',
    'ferris-date': 'Top of the Big Wheel', 'message-bottle': 'Love Note in a Bottle'}.items()}


def hrt(p, x, y, r, c):                                                    # a smooth heart, its middle at (x, y), 2r wide
    k = r // 2; p.circle(x - k, y - k // 2, k, c); p.circle(x + k, y - k // 2, k, c); p.poly([(x - 2 * k, y), (x + 2 * k, y), (x, y + r)], c); p.rect((x - k, y - k // 2, x + k, y), c)


def chocolate_box(p):
    p.rect((0, 0, 47, 47), PINK); hrt(p, 23, 22, 22, DRED); hrt(p, 23, 22, 18, CREAM)
    for x, y, c, d in ((13, 14, BRN, WHT), (32, 14, DBRN, PINK), (22, 19, WHT, BRN), (11, 23, DBRN, ORG), (34, 23, BRN, RED), (17, 28, BRN, PINK), (28, 28, DBRN, WHT), (23, 36, BRN, YEL)): p.circle(x, y, 3, c); p.dot(x - 1, y - 1, d); p.dot(x, y, d); p.dot(x + 1, y + 1, d)
    p.sparks(((4, 5), (43, 5), (5, 41), (42, 41)), WHT)


def key_to_heart(p):
    p.rect((0, 0, 47, 47), TEAL); hrt(p, 30, 27, 18, DRED); hrt(p, 30, 26, 16, RED); p.circle(30, 23, 3, INK); p.poly([(30, 22), (27, 32), (33, 32)], INK); p.line([(10, 12), (22, 24)], GOLD, 3); p.ell((2, 3, 9, 10), GOLD); p.ell((7, 1, 14, 8), GOLD); p.poly([(2, 8), (13, 3), (12, 14)], GOLD); p.circle(6, 7, 1, TEAL); p.circle(10, 5, 1, TEAL); p.poly([(17, 23), (20, 20), (22, 22), (19, 25)], GOLD); p.poly([(13, 19), (16, 16), (18, 18), (15, 21)], GOLD); p.arc((18, 13, 40, 35), 190, 250, PINK, 2); p.sparks(((40, 5), (6, 32), (25, 5)), WHT)


def sealed_letter(p):
    p.rect((0, 0, 47, 47), BRN); [p.rect((0, y, 47, y), DBRN) for y in (11, 23, 35)]; p.rect((3, 10, 44, 38), CREAM); p.poly([(3, 10), (44, 10), (24, 28)], WHT); p.line([(3, 38), (19, 23)], TAN, 1); p.line([(44, 38), (28, 23)], TAN, 1); p.line([(3, 10), (23, 28)], TAN, 1); p.line([(44, 10), (24, 28)], TAN, 1); p.circle(24, 27, 7, DRED); p.circle(24, 27, 5, RED); p.heart(21, 25, PINK); p.line([(37, 46), (46, 30)], WHT, 3); p.line([(38, 46), (45, 34)], SKY, 1); p.rect((2, 41, 10, 47), NAVY); p.rect((4, 39, 8, 41), GREY)


def serenade(p):
    p.rect((0, 0, 47, 47), NAVY); p.circle(8, 8, 5, YEL); p.sparks(((18, 5), (16, 15)), WHT); p.rect((27, 0, 47, 47), CORAL); p.rect((33, 6, 42, 21), YEL); head(p, 37, 13, 4, SKIN, RUST, 'long'); p.rect((34, 18, 41, 22), PURP); p.rect((27, 21, 47, 23), WHT); [p.rect((x, 23, x + 1, 30), WHT) for x in range(28, 47, 4)]; p.rect((27, 30, 47, 32), WHT); [p.circle(x, 21, 1, PINK) for x in (30, 45)]
    p.rect((0, 42, 47, 47), DGRN); head(p, 12, 24, 4, SKIN, BRN, hat=RED); p.rrect((7, 29, 17, 38), 2, TEAL); p.rect((8, 38, 10, 44), INK); p.rect((14, 38, 16, 44), INK); p.ell((12, 31, 20, 38), ORG); p.circle(16, 34, 1, INK); p.line([(18, 32), (26, 26)], BRN, 2); p.heart(20, 16, RED); p.art(21, 8, ('.##', '.#.', '##.', '##.'), WHT)


def heart_balloon_ride(p):
    p.rect((0, 0, 47, 47), SKY); cloud(p, 8, 16, WHT); cloud(p, 41, 31, WHT); p.ell((-8, 40, 56, 60), LGRN); hrt(p, 24, 15, 16, RED); [p.poly([(24, 30), (x - 2, 8), (x + 2, 8)], c) for x, c in ((17, YEL), (31, YEL))]; p.line([(18, 26), (19, 34)], BRN, 1); p.line([(30, 26), (28, 34)], BRN, 1); p.rect((18, 34, 29, 41), BRN); p.rect((17, 33, 30, 35), TAN); p.circle(21, 31, 2, SKIN); p.circle(27, 31, 2, SKIN); p.rect((19, 29, 22, 29), DBRN); p.rect((25, 29, 28, 29), ORG); p.rect((18, 38, 29, 38), DBRN)


def fox_couple(p):
    p.rect((0, 0, 47, 47), LBLUE); p.rect((0, 38, 47, 47), WHT)
    for x, s in ((14, 1), (33, -1)):
        p.ell((x - 8, 24, x + 8, 45), ORG); p.ell((x - 3, 29, x + 3, 43), WHT); p.poly([(x - 9, 13), (x + 9, 13), (x, 29)], ORG); p.poly([(x - 9, 14), (x - 9, 4), (x - 3, 11)], ORG); p.poly([(x + 9, 14), (x + 9, 4), (x + 3, 11)], ORG); p.poly([(x - 9, 16), (x - 1, 22), (x, 28)], WHT); p.poly([(x + 9, 16), (x + 1, 22), (x, 28)], WHT); p.rect((x - 4, 16, x - 3, 18), INK); p.rect((x + 3, 16, x + 4, 18), INK); p.rect((x - 1, 26, x + 1, 28), INK); p.tube([(x - s * 7, 42), (x - s * 12, 36), (x - s * 11, 29)], ORG, 4); p.circle(x - s * 11, 28, 2, WHT)
    hrt(p, 23, 6, 6, RED); p.sparks(((5, 20), (43, 21)), PINK)


def hedgehog_hug(p):
    p.rect((0, 0, 47, 47), LGRN); p.rect((0, 38, 47, 47), GRN)
    for x, s in ((13, 1), (34, -1)):
        [p.poly([at(x - s * 2, 29, a - 9, 10), at(x - s * 2, 29, a, 15), at(x - s * 2, 29, a + 9, 10)], DBRN) for a in range(0, 360, 24)]; p.circle(x - s * 2, 29, 11, BRN); p.ell((x - 6 + s * 2, 23, x + 6 + s * 2, 38), TAN); p.rect((x + s * 1, 27, x + s * 1 + 1, 29), INK); p.rect((x + s * 6 - 1, 27, x + s * 6, 29), INK); p.circle(x + s * 4, 31, 1, INK); p.ell((x - 1, 32, x + 1, 33), PINK)
        p.rect((x - 4, 40, x - 1, 42), DBRN); p.rect((x + 1, 40, x + 4, 42), DBRN)
    hrt(p, 23, 9, 8, RED); p.circle(5, 7, 2, WHT); p.circle(42, 7, 2, WHT); p.circle(5, 44, 1, YEL); p.circle(42, 44, 1, YEL)


def giraffe_kiss(p):
    p.rect((0, 0, 47, 47), CORAL); p.circle(23, 31, 9, YEL); p.rect((0, 41, 47, 47), DGRN)
    for s in (1, -1):
        f = (lambda v: v) if s == 1 else (lambda v: 47 - v); R = lambda a, b, c, d, k: p.rect((min(f(a), f(c)), b, max(f(a), f(c)), d), k)
        p.poly([(f(0), 47), (f(0), 30), (f(8), 12), (f(14), 12), (f(13), 47)], GOLD); p.ell((min(f(7), f(21)), 7, max(f(7), f(21)), 16), GOLD); R(9, 2, 9, 8, BRN); R(13, 2, 13, 8, BRN); R(8, 1, 10, 3, BRN); R(12, 1, 14, 3, BRN); R(14, 10, 15, 11, INK); R(19, 12, 21, 15, CREAM)
        for a, b in ((9, 18), (6, 24), (10, 26), (3, 31), (8, 33), (4, 39), (10, 41)): R(a, b, a + 2, b + 3, BRN)
    p.heart(20, 2, RED)


def matching_mugs(p):
    p.rect((0, 0, 47, 47), LPURP); p.rect((0, 37, 47, 47), BRN); ring(p, 4, 27, 5, RED, 2); ring(p, 43, 27, 5, BLUE, 2); p.rrect((5, 15, 22, 39), 2, RED); p.rrect((25, 15, 42, 39), 2, BLUE); p.rect((5, 15, 22, 17), DBRN); p.rect((25, 15, 42, 17), DBRN); hrt(p, 23, 26, 10, WHT); p.rect((23, 15, 24, 39), LPURP); p.rect((23, 37, 24, 39), BRN); steam(p, (12, 33), 12, 9, WHT); p.ell((14, 41, 33, 46), TAN); p.circle(19, 43, 1, DBRN); p.circle(27, 43, 1, DBRN)


def picnic_for_two(p):
    p.rect((0, 0, 47, 47), LGRN); p.poly([(23, 3), (46, 23), (24, 45), (1, 24)], RED); [p.line([(23 - k * 4.5, 3 + k * 4.2), (46 - k * 4.5, 23 + k * 4.4)], WHT, 2) for k in range(1, 5)]; [p.line([(23 + k * 4.5, 3 + k * 4), (1 + k * 4.5, 24 + k * 4.2)], CORAL, 1) for k in range(1, 5)]
    for x, y in ((14, 23), (33, 23)): p.circle(x, y, 6, WHT); p.circle(x, y, 4, LBLUE); p.heart(x - 3, y - 2, RED)
    p.rect((19, 29, 28, 37), BRN); p.rect((18, 28, 29, 30), TAN); p.arc((19, 23, 28, 35), 180, 360, BRN, 1); bottle(p, 24, 17, 4, 10, GRN, YEL, WHT); p.circle(5, 6, 3, WHT); p.circle(5, 6, 1, YEL); p.circle(42, 41, 3, WHT); p.circle(42, 41, 1, YEL); p.circle(5, 41, 3, PINK); p.circle(42, 6, 3, PINK)


def snow_heart(p):
    p.rect((0, 0, 47, 47), WHT); p.rect((0, 0, 47, 10), SKY); [p.poly([(x - 5, 14), (x + 5, 14), (x, 2)], DGRN) for x in (5, 17, 31, 43)]; [p.poly([(x - 2, 6), (x + 2, 6), (x, 2)], WHT) for x in (5, 17, 31, 43)]; hrt(p, 23, 27, 14, LBLUE); hrt(p, 23, 27, 9, WHT); [p.ell((x, y, x + 2, y + 3), SKY) for x, y in ((38, 44), (42, 40), (39, 36), (43, 32), (39, 29))]; p.rrect((3, 34, 12, 44), 3, RED); p.rect((3, 33, 10, 36), CREAM); p.ell((10, 36, 14, 41), RED); p.dots(((26, 6), (11, 3), (37, 7), (24, 2)), WHT)


def cloud_heart(p):
    p.rect((0, 0, 47, 47), BLUE); p.rect((0, 30, 47, 47), SKY); [p.circle(x, y, r, WHT) for x, y, r in ((13, 11, 6), (20, 13, 6), (28, 13, 6), (35, 11, 6), (11, 17, 5), (37, 17, 5), (17, 21, 6), (31, 21, 6), (24, 20, 7), (24, 28, 5), (21, 25, 5), (28, 25, 5))]; p.arc((10, 7, 20, 17), 180, 270, PINK, 1); p.arc((29, 7, 39, 17), 180, 270, PINK, 1); p.ell((-10, 38, 58, 62), LGRN); tree(p, 40, 43, 12, GRN, BRN); p.circle(13, 37, 2, SKIN); p.circle(18, 37, 2, SKIN); p.rect((11, 40, 14, 43), RED); p.rect((17, 40, 20, 43), PURP); p.rect((11, 35, 15, 35), BRN); p.rect((16, 35, 20, 35), YEL)


def cross_stitch(p):
    p.rect((0, 0, 47, 47), GREY); p.circle(23, 24, 22, BRN); p.circle(23, 24, 20, CREAM); p.rect((20, 0, 27, 4), GOLD); rows = ('.##...##.', '####.####', '#########', '#########', '.#######.', '..#####..', '...###...', '....#....')
    for j, r in enumerate(rows):
        for i, ch in enumerate(r):
            if ch == '#': x, y = 6 + i * 4, 9 + j * 4; c = PINK if (i + j) % 3 == 0 else RED; p.rect((x, y, x + 2, y + 2), c); p.dot(x + 1, y, CREAM); p.dot(x + 1, y + 2, CREAM)
    p.line([(33, 38), (44, 46)], LGREY, 1); p.tube([(33, 38), (29, 41), (33, 45)], RED, 1)


def heart_cookies(p):
    p.rect((0, 0, 47, 47), SKY); p.rect((2, 4, 45, 43), GREY); p.rect((4, 6, 43, 41), LGREY)
    for x, y, c, d in ((13, 14, PINK, WHT), (34, 14, WHT, RED), (23, 24, RED, WHT), (13, 34, WHT, PINK), (34, 34, PINK, RED)): hrt(p, x, y, 10, GOLD); hrt(p, x, y, 6, c); p.dots(((x - 3, y - 2), (x + 3, y - 2), (x, y), (x, y + 3), (x - 1, y - 2)), d)


def ring_box(p):
    p.rect((0, 0, 47, 47), LPURP); p.poly([(8, 5), (39, 5), (42, 22), (5, 22)], DRED); p.poly([(10, 7), (37, 7), (39, 20), (8, 20)], WHT); p.rect((5, 23, 42, 42), RED); p.rect((5, 23, 42, 27), DRED); p.ell((11, 19, 36, 29), WHT); ring(p, 23, 19, 8, GOLD, 2); p.rect((11, 25, 36, 29), LGREY); p.poly([(18, 7), (28, 7), (23, 13)], SKY); p.poly([(18, 7), (20, 4), (26, 4), (28, 7)], LBLUE); p.rect((20, 33, 27, 36), YEL); p.sparks(((31, 4), (14, 9), (34, 14)), PINK); p.rect((0, 43, 47, 47), PURP)


def heart_pizza(p):
    p.rect((0, 0, 47, 47), GRN); p.check((0, 0, 47, 47), 8, GRN, LGRN); hrt(p, 23, 22, 22, RUST); hrt(p, 23, 22, 19, GOLD); hrt(p, 23, 22, 16, YEL)
    for x, y in ((13, 13), (32, 12), (22, 19), (13, 22), (33, 21), (20, 29), (29, 27)): p.circle(x, y, 2, RED)
    [leaf(p, x, y, a, b, DGRN) for x, y, a, b in ((20, 14, 4, 2), (27, 20, 3, 4), (24, 34, 2, -5))]; p.dots(((17, 18), (18, 24), (28, 15), (25, 25), (36, 15), (9, 18)), INK)


def paper_hearts(p):
    p.rect((0, 0, 47, 47), CREAM); window(p, (3, 15, 44, 46), WHT, SKY); p.rect((0, 46, 47, 47), BRN)
    for y, cs, o in ((4, (RED, PINK, PURP, RED, PINK), 0), (22, (ORG, RED, PINK, ORG), 5)): p.line([(0, y - 2), (23, y + 2), (47, y - 2)], BRN, 1); [hrt(p, 5 + o + i * 9 + (i > 0), y + 5 + (i in (1, 2, 3)), 6, c) for i, c in enumerate(cs)]
    p.rect((8, 38, 13, 45), ORG); p.circle(10, 35, 3, PINK); p.ell((31, 36, 40, 45), GREY); p.circle(33, 34, 3, GREY); p.dots(((32, 34), (34, 34)), INK); p.poly([(30, 33), (30, 29), (33, 31)], GREY); p.poly([(36, 33), (36, 29), (33, 31)], GREY)


def heart_kite(p):
    p.rect((0, 0, 47, 47), SKY); cloud(p, 9, 13, WHT); p.ell((-10, 34, 40, 60), LGRN); p.ell((20, 38, 60, 60), GRN); hrt(p, 32, 13, 14, RED); p.line([(32, 4), (32, 26)], PINK, 1); p.line([(20, 11), (44, 11)], PINK, 1); p.tube([(32, 27), (37, 32), (32, 36), (36, 41)], YEL, 1); [p.poly([(x - 2, y - 1), (x + 2, y + 1), (x + 2, y - 1), (x - 2, y + 1)], ORG) for x, y in ((36, 31), (33, 36))]; p.line([(30, 24), (16, 33)], WHT, 1)
    for x, c, h in ((8, BLUE, BRN), (15, PINK, INK)): p.circle(x, 29, 3, SKIN); p.chord((x - 3, 25, x + 3, 31), 180, 360, h); p.rect((x - 3, 33, x + 3, 40), c); p.rect((x - 2, 40, x - 1, 44), NAVY); p.rect((x + 1, 40, x + 2, 44), NAVY)


def cat_tails(p):
    p.rect((0, 0, 47, 47), DPURP); p.circle(23, 15, 13, YEL); p.sparks(((5, 6), (42, 8), (4, 22)), WHT); p.rect((0, 39, 47, 47), BRN); [p.rect((x, 40, x + 5, 47), RUST) for x in range(1, 48, 8)]
    for x, s, c in ((12, 1, INK), (35, -1, GREY)): p.ell((x - 6, 23, x + 6, 41), c); p.circle(x, 20, 5, c); p.poly([(x - 5, 19), (x - 5, 11), (x - 1, 16)], c); p.poly([(x + 5, 19), (x + 5, 11), (x + 1, 16)], c)
    p.tube([(16, 39), (21, 37), (23, 33)], INK, 3); p.tube([(23, 33), (18, 28), (19, 24), (23, 27)], INK, 2); p.tube([(31, 39), (26, 37), (24, 33)], GREY, 3); p.tube([(24, 33), (29, 28), (28, 24), (24, 27)], GREY, 2)


def park_bench_pair(p):
    p.rect((0, 0, 47, 47), ORG); p.circle(35, 12, 6, YEL); p.rect((0, 36, 47, 47), DGRN); tree(p, 6, 38, 30, RED, BRN); p.rect((11, 23, 41, 25), BRN); p.rect((11, 28, 41, 30), BRN); p.rect((11, 34, 41, 36), BRN); p.rect((13, 21, 14, 43), INK); p.rect((38, 21, 39, 43), INK)
    p.circle(22, 16, 4, INK); p.circle(29, 17, 4, RUST); p.poly([(25, 15), (33, 15), (34, 24), (26, 22)], RUST); p.rrect((17, 20, 26, 35), 2, BLUE); p.rrect((26, 21, 34, 35), 2, PINK); p.line([(19, 23), (32, 26)], BLUE, 3); p.heart(21, 3, RED); [p.ell((x, y, x + 2, y + 1), RED) for x, y in ((5, 42), (20, 45), (30, 41), (43, 44))]


def heart_keys(p):
    p.rect((0, 0, 47, 47), NAVY); p.rrect((1, 8, 46, 42), 3, GREY)
    for j in range(4):
        for i in range(6): x, y = 3 + i * 7 + (0, 1, 0, 1)[j], 10 + j * 8; c = RED if (i, j) == (3, 1) else WHT; p.rrect((x, y, x + 5, y + 6), 1, c); p.rect((x + 1, y + 5, x + 4, y + 6), DRED if c == RED else LGREY)
    p.big(26, 19, ('#.#', '###', '.#.'), WHT, 1); p.rect((10, 34, 37, 40), WHT); p.rect((11, 39, 36, 40), LGREY); p.tube([(23, 8), (23, 2), (36, 0)], GREY, 1); arm(p, 33, 31, 'b', SKIN, PINK, 5, None, 5); p.rect((31, 24, 33, 31), SKIN)


def glass_heart(p):
    p.rect((0, 0, 47, 47), INK); p.rect((2, 2, 45, 45), NAVY)
    for i, (a, c) in enumerate(zip(range(0, 360, 45), (BLUE, TEAL, SKY, TEAL, BLUE, TEAL, SKY, TEAL))): p.poly([(23, 23), at(23, 23, a + 2, 40), at(23, 23, a + 43, 40)], c)
    p.rect((0, 0, 47, 1), INK); p.rect((0, 46, 47, 47), INK); p.rect((0, 0, 1, 47), INK); p.rect((46, 0, 47, 47), INK); [p.line([(23, 23), at(23, 23, a, 40)], INK, 1) for a in range(0, 360, 45)]; hrt(p, 23, 22, 16, INK); hrt(p, 23, 22, 14, RED); p.poly([(23, 15), (36, 22), (23, 36)], PINK); p.line([(23, 15), (23, 36)], INK, 1); p.line([(10, 21), (37, 21)], INK, 1); p.poly([(11, 22), (22, 22), (22, 34)], ORG)


def rose_petals(p):
    p.rect((0, 0, 47, 47), DPURP); p.poly([(18, 14), (29, 14), (42, 47), (5, 47)], PURP); p.rect((15, 0, 32, 15), BRN); p.rect((17, 2, 30, 15), YEL); p.rect((23, 2, 24, 15), BRN); hrt(p, 23, 8, 6, RED)
    for x, y in ((6, 20), (9, 30), (3, 41), (41, 20), (38, 30), (44, 41)): p.rect((x - 2, y, x + 2, y + 5), WHT); p.rect((x, y - 2, x, y - 1), YEL); p.dot(x, y - 3, ORG)
    for i, (x, y) in enumerate(((21, 18), (26, 20), (19, 23), (28, 26), (22, 27), (16, 30), (25, 32), (32, 33), (19, 36), (28, 38), (13, 40), (22, 42), (34, 42), (17, 45), (29, 45))): p.ell((x, y, x + 3, y + 2), PINK if i % 3 == 0 else RED)


def heart_waffles(p):
    p.rect((0, 0, 47, 47), TEAL); p.circle(23, 25, 21, WHT); p.circle(23, 25, 18, LBLUE)
    for x, y in ((14, 18), (32, 18), (23, 33)): hrt(p, x, y, 12, RUST); hrt(p, x, y, 10, GOLD); [p.rect((x + a, y + b, x + a + 1, y + b + 1), ORG) for a, b in ((-5, -3), (-1, -2), (4, -3), (-3, 1), (2, 1), (0, 5))]
    p.circle(23, 22, 3, WHT); p.circle(23, 20, 2, RED); [p.circle(x, y, 1, BLUE) for x, y in ((8, 31), (38, 31), (12, 35), (35, 35))]; p.line([(3, 2), (3, 15)], LGREY, 1); p.line([(43, 2), (43, 15)], LGREY, 2)


def ferris_date(p):
    p.rect((0, 0, 47, 47), NAVY); p.arc((-16, 20, 64, 100), 180, 360, YEL, 2); [p.line([(24, 60), at(24, 60, a, 39)], GOLD, 1) for a in (210, 240, 300, 330)]; p.sparks(((5, 6), (42, 4), (43, 17), (6, 17)), WHT); p.line([(24, 20), (24, 47)], GOLD, 1)
    p.poly([(9, 6), (38, 6), (24, -2)], RED); p.rect((10, 6, 37, 8), WHT); p.rect((11, 8, 12, 24), WHT); p.rect((35, 8, 36, 24), WHT); p.poly([(8, 22), (39, 22), (35, 33), (12, 33)], RED); p.rect((8, 22, 39, 24), WHT); hrt(p, 23, 28, 5, PINK); head(p, 19, 16, 4, SKIN, BRN); head(p, 28, 16, 4, TAN, INK, 'long')
    for x, y, c in ((4, 37, TEAL), (43, 37, ORG)): p.rect((x - 4, y, x + 4, y + 5), c); p.poly([(x - 5, y - 4), (x + 5, y - 4), (x, y - 8)], c)


def message_bottle(p):
    p.rect((0, 0, 47, 17), ORG); p.circle(23, 17, 8, YEL); p.rect((0, 18, 47, 47), TEAL); [p.arc((x, 33, x + 9, 39), 180, 360, WHT, 1) for x in range(-2, 48, 9)]; p.rect((0, 36, 47, 47), BLUE); p.poly([(5, 27), (11, 18), (35, 26), (36, 30), (32, 37), (8, 32)], LBLUE); p.poly([(34, 27), (43, 30), (42, 34), (33, 33)], LBLUE); p.poly([(42, 29), (46, 31), (45, 35), (41, 34)], BRN); p.poly([(11, 22), (28, 27), (27, 34), (10, 29)], CREAM); p.heart(16, 25, RED); p.line([(22, 29), (26, 30)], GREY, 1); p.rect((27, 27, 28, 34), RED)
    [p.arc((x, 38, x + 9, 44), 180, 360, SKY, 1) for x in range(2, 48, 9)]; p.line([(6, 7), (9, 10)], WHT, 1); p.line([(9, 10), (12, 7)], WHT, 1); p.line([(36, 5), (39, 8)], WHT, 1); p.line([(39, 8), (42, 5)], WHT, 1)


BACK = {k[len(P):]: PINK for k in NAMES}

if __name__ == '__main__': run(NAMES, BACK, globals(), 'valentines', P)

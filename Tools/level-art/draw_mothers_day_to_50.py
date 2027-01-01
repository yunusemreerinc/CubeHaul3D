"""Draws the twenty-six pictures that bring the Mother's Day theme to fifty levels (LevelSources/mothers-day), one pixel per cube.

More mothers and what is made for them: whales, a giraffe, koalas and an owl with their young, a plait done before school,
a walk in the rain, baking together, a hug, the hand-made vase, tulips in a pot, the photo album, slippers and a bubble bath.
All of them are this project's own drawings (no icon set, no outside artwork, no brand); people are nobody in particular.
The theme places them by measured difficulty.

    python3 Tools/level-art/draw_mothers_day_to_50.py LevelSources/mothers-day

Needs Pillow.
"""
from fifty import *

P = 'mom-'
NAMES = {P + k: v for k, v in {
    'whale-and-calf': 'Whale and Her Calf', 'koala-and-joey': 'Koala on Mom\'s Back', 'owl-and-owlets': 'Owl and Her Owlets', 'giraffe-and-calf': 'Giraffe and Her Little One', 'sheep-and-lamb': 'Ewe and Lamb', 'mare-and-foal': 'Mare and Foal', 'hug-for-mom': 'Hug for Mom', 'plaiting-hair': 'Plaiting Her Hair',
    'rainy-walk': 'Under Mom\'s Umbrella', 'baking-together': 'Baking with Mom', 'tulip-pot': 'Tulips for Mom', 'photo-album': 'Mom\'s Photo Album', 'bubble-bath': 'Bubble Bath for Mom', 'slippers-gift': 'Slippers with a Bow', 'mom-necklace': 'Heart Necklace for Mom', 'baby-in-sling': 'Baby in a Sling',
    'lullaby': 'Lullaby by the Window', 'sewing-machine': 'Mom\'s Sewing Machine', 'garden-together': 'Planting with Mom', 'scarf-from-mom': 'Scarf Mom Knitted', 'swan-and-cygnets': 'Swan and Her Cygnets', 'super-mom': 'Super Mom', 'flower-crown': 'Flower Crown', 'mom-balloon': 'Balloon for Mom',
    'painted-vase': 'Hand-Painted Vase', 'pushing-swing': 'Push on the Swing'}.items()}


def whale_and_calf(p):
    p.rect((0, 0, 47, 47), TEAL); p.rect((0, 0, 47, 7), SKY); [p.chord((x, 4, x + 9, 11), 0, 180, SKY) for x in range(-2, 48, 9)]; p.ell((3, 12, 37, 33), BLUE); p.chord((3, 12, 37, 33), 20, 160, WHT); p.poly([(33, 24), (42, 16), (47, 13), (45, 21), (47, 26), (40, 25)], BLUE); p.rect((10, 20, 11, 22), INK); p.arc((6, 20, 18, 29), 20, 120, NAVY, 1); p.poly([(18, 27), (26, 27), (24, 35)], NAVY)
    p.ell((8, 34, 26, 45), SKY); p.chord((8, 34, 26, 45), 20, 160, WHT); p.poly([(24, 40), (31, 35), (32, 42)], SKY); p.rect((12, 38, 13, 39), INK); p.heart(35, 33, RED); [p.circle(x, y, 1, WHT) for x, y in ((40, 31), (44, 36), (4, 37), (3, 31))]


def koala_and_joey(p):
    p.rect((0, 0, 47, 47), LGRN); p.rect((36, 0, 43, 47), BRN); p.line([(36, 12), (20, 2)], BRN, 3); [leaf(p, x, y, a, b, DGRN) for x, y, a, b in ((24, 4, -7, 6), (30, 8, -2, 8), (20, 2, -8, 1), (42, 22, 5, -7), (42, 36, 5, 6))]
    p.ell((14, 22, 36, 46), GREY); p.circle(24, 18, 9, GREY); p.circle(15, 11, 5, GREY); p.circle(33, 11, 5, GREY); p.circle(15, 11, 3, PINK); p.circle(33, 11, 3, PINK); p.rect((19, 16, 20, 18), INK); p.rect((28, 16, 29, 18), INK); p.ell((22, 17, 26, 23), INK); p.ell((20, 29, 30, 42), LGREY); p.line([(33, 30), (41, 27)], GREY, 4); p.line([(32, 41), (41, 41)], GREY, 4)
    p.ell((5, 29, 17, 44), LGREY); p.circle(11, 27, 6, LGREY); p.circle(5, 22, 3, LGREY); p.circle(17, 22, 3, LGREY); p.rect((8, 26, 8, 27), INK); p.rect((14, 26, 14, 27), INK); p.ell((10, 27, 12, 30), INK)


def owl_and_owlets(p):
    p.rect((0, 0, 47, 47), DPURP); p.circle(39, 8, 6, YEL); p.sparks(((6, 6), (8, 22), (43, 22)), WHT); p.rect((0, 39, 47, 43), BRN); p.ell((12, 6, 35, 40), BRN); p.poly([(12, 16), (12, 3), (20, 9)], BRN); p.poly([(35, 16), (35, 3), (27, 9)], BRN); p.circle(18, 15, 5, WHT); p.circle(29, 15, 5, WHT); p.circle(18, 15, 2, INK); p.circle(29, 15, 2, INK); p.poly([(21, 18), (26, 18), (23, 23)], ORG); p.ell((16, 23, 31, 38), CREAM); [p.rect((x, y, x + 1, y + 1), TAN) for x, y in ((19, 27), (23, 27), (27, 27), (21, 31), (25, 31))]
    for x in (7, 40): p.ell((x - 6, 26, x + 6, 40), TAN); p.poly([(x - 6, 30), (x - 6, 23), (x - 1, 27)], TAN); p.poly([(x + 6, 30), (x + 6, 23), (x + 1, 27)], TAN); p.circle(x - 3, 31, 2, WHT); p.circle(x + 3, 31, 2, WHT); p.dot(x - 3, 31, INK); p.dot(x + 3, 31, INK); p.rect((x - 1, 33, x + 1, 34), ORG)
    [p.rect((x, 39, x + 2, 41), ORG) for x in (19, 26)]


def giraffe_and_calf(p):
    p.rect((0, 0, 47, 47), SKY); p.rect((0, 41, 47, 47), LGRN); cloud(p, 38, 7, WHT); p.ell((2, 24, 23, 36), GOLD); p.poly([(14, 28), (20, 9), (26, 9), (23, 30)], GOLD); p.ell((18, 5, 33, 13), GOLD); [p.rect((x, 33, x + 2, 43), GOLD) for x in (4, 9, 15, 19)]; p.rect((21, 1, 21, 6), BRN); p.rect((25, 1, 25, 6), BRN); p.rect((26, 7, 27, 8), INK); p.ell((29, 8, 34, 12), CREAM); [p.rect((x, y, x + 2, y + 2), BRN) for x, y in ((21, 13), (18, 18), (21, 22), (16, 26), (6, 27), (11, 30), (11, 25), (17, 31), (5, 32))]
    p.ell((28, 31, 42, 38), YEL); p.poly([(29, 34), (29, 20), (33, 20), (35, 33)], YEL); p.ell((25, 17, 35, 23), YEL); [p.rect((x, 36, x + 1, 43), YEL) for x in (30, 33, 37, 40)]; p.rect((30, 14, 30, 18), BRN); p.rect((33, 14, 33, 18), BRN); p.rect((28, 19, 28, 20), INK); [p.rect((x, y, x + 1, y + 1), ORG) for x, y in ((31, 24), (30, 29), (35, 33), (39, 34), (32, 34))]


def sheep_and_lamb(p):
    p.rect((0, 0, 47, 47), SKY); p.rect((0, 27, 47, 47), LGRN); sun(p, 41, 6, 4, YEL); [p.circle(x, y, 5, WHT) for x, y in ((9, 18), (15, 14), (22, 14), (28, 18), (30, 24), (25, 28), (17, 29), (9, 27), (6, 22), (18, 22))]; p.ell((27, 14, 37, 26), INK); p.ell((25, 15, 29, 18), INK); p.circle(31, 13, 3, WHT); p.rect((33, 18, 34, 19), WHT); [p.rect((x, 32, x + 2, 40), INK) for x in (9, 13, 21, 25)]
    [p.circle(x, y, 3, WHT) for x, y in ((32, 35), (36, 33), (40, 35), (39, 38), (33, 38))]; p.ell((26, 30, 33, 37), TAN); p.rect((28, 33, 28, 34), INK); p.circle(30, 29, 2, WHT); [p.rect((x, 40, x + 1, 45), TAN) for x in (32, 35, 38, 41)]; [p.circle(x, y, 1, c) for x, y, c in ((4, 43, PINK), (18, 44, YEL), (26, 44, PINK), (45, 43, YEL))]


def mare_and_foal(p):
    p.rect((0, 0, 47, 47), LGRN); p.rect((0, 0, 47, 15), SKY); [p.rect((x, 11, x + 2, 27), WHT) for x in range(1, 48, 10)]; p.rect((0, 14, 47, 15), WHT); p.rect((0, 20, 47, 21), WHT); p.ell((2, 17, 24, 30), BRN); p.poly([(16, 23), (22, 7), (28, 10), (25, 26)], BRN); p.poly([(21, 6), (29, 5), (35, 13), (32, 16), (24, 13)], BRN); p.poly([(16, 21), (20, 5), (24, 4), (22, 14)], DBRN); [p.rect((x, 27, x + 2, 42), BRN) for x in (4, 9, 18, 22)]; p.tube([(4, 20), (0, 25), (1, 34)], DBRN, 2); p.rect((27, 8, 28, 9), INK)
    p.ell((28, 28, 43, 36), TAN); p.poly([(28, 32), (27, 21), (32, 21), (36, 31)], TAN); p.poly([(32, 19), (26, 18), (22, 24), (25, 26), (31, 24)], TAN); p.line([(32, 20), (35, 28)], ORG, 2); [p.rect((x, 34, x + 1, 43), TAN) for x in (30, 33, 38, 41)]; p.tube([(42, 30), (45, 36)], ORG, 2); p.rect((27, 20, 28, 21), INK); [p.rect((x, 43, x + 3, 44), DBRN) for x in (4, 9, 18, 22, 29, 33, 37, 41)]


def hug_for_mom(p):
    p.rect((0, 0, 47, 47), PINK); hrt = p.heart; p.ell((-4, 41, 52, 58), CORAL); p.ell((11, 4, 29, 26), BRN); p.circle(20, 14, 7, SKIN); p.chord((12, 5, 28, 19), 180, 360, BRN); p.poly([(13, 22), (27, 22), (32, 47), (9, 47)], TEAL); p.arc((15, 11, 19, 15), 180, 360, INK, 1); p.arc((22, 11, 26, 15), 180, 360, INK, 1); p.rect((19, 17, 22, 18), RED); p.circle(30, 26, 6, SKIN); p.chord((24, 19, 37, 31), 190, 360, INK); p.arc((27, 25, 31, 29), 180, 360, INK, 1); p.poly([(25, 32), (36, 32), (38, 47), (24, 47)], YEL); p.tube([(14, 27), (12, 35), (24, 38), (36, 36)], TEAL, 4); p.circle(38, 36, 2, SKIN); p.tube([(27, 34), (18, 30)], YEL, 3); p.circle(17, 30, 2, SKIN)
    for x, y in ((3, 6), (36, 8), (4, 25), (39, 21)): hrt(x, y, RED)


def plaiting_hair(p):
    p.rect((0, 0, 47, 47), LBLUE); p.rect((0, 0, 47, 4), PURP); p.ell((9, 1, 38, 34), ORG); p.ell((6, 17, 11, 23), SKIN); p.ell((36, 17, 41, 23), SKIN); [p.arc((14 - k, 2, 33 + k, 46), 200, 340, GOLD, 1) for k in (-5, 0)]; p.chord((6, 30, 41, 66), 180, 360, RED)
    for k, y in enumerate(range(20, 40, 5)): p.poly([(19, y), (24, y), (28, y + 5), (21, y + 5)], GOLD if k % 2 else ORG); p.poly([(28, y), (24, y), (20, y + 5), (26, y + 5)], ORG if k % 2 else GOLD)
    p.rect((21, 39, 26, 41), TEAL); p.poly([(20, 42), (27, 42), (24, 47)], ORG); p.line([(0, 30), (13, 27)], PURP, 6); p.line([(47, 30), (35, 27)], PURP, 6); [p.rrect((a, 24, a + 5, 30), 2, SKIN) for a in (13, 30)]; p.rect((17, 25, 20, 26), SKIN); p.rect((28, 25, 31, 26), SKIN); p.bow(23, 40, 4, TEAL, TEAL)


def rainy_walk(p):
    p.rect((0, 0, 47, 47), GREY); [p.line([(x, y), (x - 1, y + 3)], LBLUE, 1) for x, y in ((3, 4), (10, 9), (42, 5), (45, 18), (3, 20), (4, 33), (44, 31), (38, 2), (8, 0))]; p.chord((5, 2, 42, 34), 180, 360, RED); p.chord((16, 2, 31, 34), 180, 360, YEL); [p.chord((x, 14, x + 9, 22), 180, 360, GREY) for x in (5, 14, 24, 33)]; p.rect((23, 1, 24, 30), BRN); head(p, 17, 23, 4, SKIN, INK, 'long'); p.poly([(13, 28), (22, 28), (24, 40), (11, 40)], TEAL); p.rect((13, 40, 15, 44), INK); p.rect((19, 40, 21, 44), INK); p.line([(20, 30), (24, 27)], TEAL, 2); head(p, 31, 30, 3, SKIN, BRN, hat=ORG); p.rect((28, 34, 35, 41), ORG); p.rect((28, 41, 30, 44), BLUE); p.rect((33, 41, 35, 44), BLUE); p.line([(22, 31), (28, 36)], SKIN, 1); p.rect((0, 45, 47, 47), NAVY); p.ell((34, 43, 46, 47), LBLUE)


def baking_together(p):
    p.rect((0, 0, 47, 47), YEL); p.rect((30, 3, 45, 15), WHT); p.rect((32, 5, 43, 13), SKY); p.rect((0, 32, 47, 47), TEAL); p.rect((0, 31, 47, 33), WHT); head(p, 13, 13, 5, SKIN, BRN, 'bun'); p.rrect((6, 19, 20, 32), 2, RED); p.rect((9, 22, 17, 31), WHT); head(p, 32, 20, 4, SKIN, INK, hat=WHT); p.rrect((26, 25, 38, 32), 2, PURP); p.rect((29, 27, 35, 31), WHT); p.chord((12, 20, 30, 38), 0, 180, LBLUE); p.rect((12, 28, 30, 29), WHT); p.line([(25, 29), (29, 20)], BRN, 2); p.line([(18, 21), (23, 27)], RED, 3)
    p.rect((3, 36, 44, 45), GREY); [p.circle(x, 40, 3, c) for x, c in ((8, GOLD), (16, BRN), (24, GOLD), (32, BRN), (40, GOLD))]; p.ell((38, 27, 43, 32), CREAM); p.rect((42, 24, 45, 31), CORAL)


def tulip_pot(p):
    p.rect((0, 0, 47, 47), LBLUE); p.rect((0, 41, 47, 47), TAN); [p.line([(a, b), (23 + (a - 23) // 4, 31)], GRN, 2) for a, b in ((7, 17), (16, 12), (25, 9), (33, 13), (41, 18))]; [leaf(p, 23, 31, a, b, DGRN) for a, b in ((-15, -6), (-9, -13), (10, -12), (16, -5))]
    for x, y, c, d in ((7, 14, PINK, RED), (16, 9, YEL, ORG), (25, 6, RED, PINK), (34, 10, PURP, LPURP), (41, 15, PINK, RED)): p.ell((x - 4, y - 4, x + 4, y + 5), c); p.poly([(x - 4, y), (x - 4, y - 6), (x - 1, y - 3), (x, y - 7), (x + 1, y - 3), (x + 4, y - 6), (x + 4, y)], c); p.rect((x, y - 3, x, y + 3), d)
    p.rect((11, 30, 36, 33), ORG); p.poly([(13, 34), (34, 34), (31, 44), (16, 44)], ORG); p.heart(20, 35, WHT)


def photo_album(p):
    p.rect((0, 0, 47, 47), BRN); p.rrect((1, 7, 46, 42), 2, DRED); p.rect((3, 9, 23, 40), CREAM); p.rect((25, 9, 44, 40), CREAM); [p.rect((23, y, 25, y + 2), GOLD) for y in (12, 23, 34)]
    for x, y, c, d, h in ((5, 11, SKY, RED, BRN), (27, 11, LGRN, PURP, YEL), (27, 26, YEL, BLUE, INK)): p.rect((x, y, x + 15, y + 12), WHT); p.rect((x + 1, y + 1, x + 14, y + 11), c); p.circle(x + 5, y + 5, 2, SKIN); p.rect((x + 3, y + 2, x + 7, y + 3), h); p.rect((x + 3, y + 8, x + 7, y + 11), d); p.circle(x + 11, y + 7, 1, SKIN); p.rect((x + 10, y + 9, x + 12, y + 11), d)
    p.heart(10, 27, RED); [p.rect((6, y, b, y), GREY) for y, b in ((35, 20), (37, 16))]


def bubble_bath(p):
    p.rect((0, 0, 47, 47), TEAL); tiles(p, (0, 0, 47, 38), 8, TEAL, LBLUE); p.rect((0, 40, 47, 47), PURP); head(p, 11, 17, 5, SKIN, RUST, 'bun'); p.rect((7, 16, 9, 18), LGRN); p.rect((12, 16, 14, 18), LGRN); p.rrect((3, 24, 44, 42), 6, WHT); p.rect((3, 24, 44, 30), WHT); p.rect((1, 23, 46, 26), LGREY); [p.circle(x, y, r, WHT) for x, y, r in ((3, 23, 2), (20, 22, 3), (27, 20, 5), (35, 21, 4), (41, 22, 3), (30, 14, 3), (37, 13, 2))]; [p.circle(x, y, 1, PINK) for x, y in ((27, 19), (36, 20), (20, 20))]; p.rect((8, 42, 12, 45), GOLD); p.rect((35, 42, 39, 45), GOLD); p.circle(32, 6, 2, WHT); p.circle(41, 8, 2, WHT); p.tube([(44, 23), (44, 16), (40, 16)], GOLD, 2)


def slippers_gift(p):
    p.rect((0, 0, 47, 47), LGRN); p.rrect((3, 20, 44, 45), 2, WHT); p.rect((3, 3, 44, 18), ORG); p.rect((20, 3, 27, 18), RED)
    for x in (7, 26): p.rrect((x, 17, x + 14, 43), 6, PURP); p.rrect((x + 2, 29, x + 12, 41), 4, LPURP); p.rrect((x - 1, 16, x + 15, 29), 5, PINK); p.heart(x + 4, 20, RED)
    p.ell((13, 5, 22, 14), RED); p.ell((25, 5, 34, 14), RED); p.circle(23, 10, 3, DRED); [p.rect((x, 44, x + 3, 45), LGREY) for x in range(4, 44, 6)]


def mom_necklace(p):
    p.rect((0, 0, 47, 47), NAVY); p.rrect((3, 3, 44, 44), 3, DRED); p.rrect((6, 6, 41, 41), 2, CREAM); p.ell((11, 9, 36, 28), CREAM); [p.circle(round(x), round(y), 1, GOLD) for x, y in (at(23.5, 9, a, 15, 1.1) for a in range(5, 180, 13))]; p.poly([(12, 28), (35, 28), (23, 40)], RED); p.circle(17, 26, 5, RED); p.circle(30, 26, 5, RED); p.rect((17, 24, 30, 28), RED); p.txt(18, 27, 'MOM', WHT); p.sparks(((10, 36), (37, 36), (23, 12)), ORG)


def baby_in_sling(p):
    p.rect((0, 0, 47, 47), LPURP); head(p, 22, 12, 8, TAN, INK, 'long', mouth=RED); p.rrect((8, 22, 37, 50), 5, WHT); p.poly([(9, 24), (16, 22), (40, 38), (37, 47), (22, 47)], ORG); p.poly([(17, 29), (36, 36), (30, 46), (17, 43)], YEL); p.circle(25, 32, 5, TAN); p.chord((20, 26, 30, 36), 180, 360, INK); p.arc((21, 31, 24, 34), 0, 180, INK, 1); p.arc((26, 31, 29, 34), 0, 180, INK, 1); p.tube([(37, 28), (39, 39), (29, 43)], WHT, 5); p.circle(27, 43, 2, TAN); [p.circle(x, y, 1, RED) for x, y in ((14, 27), (20, 43), (32, 41), (25, 41))]; p.heart(38, 6, RED); p.heart(3, 9, RED)


def lullaby(p):
    p.rect((0, 0, 47, 47), DPURP); window(p, (25, 3, 45, 25), WHT, NAVY); p.circle(39, 9, 3, YEL); p.sparks(((30, 9), (30, 19)), WHT); p.rect((0, 42, 47, 47), BRN); head(p, 14, 14, 6, SKIN, RUST, 'bun'); p.poly([(7, 21), (21, 21), (26, 43), (4, 43)], TEAL); p.ell((12, 25, 30, 36), WHT); p.circle(27, 28, 4, SKIN); p.chord((23, 23, 31, 31), 200, 360, BRN); p.arc((24, 27, 27, 30), 0, 180, INK, 1); p.tube([(8, 25), (10, 34), (24, 36)], TEAL, 4); p.circle(25, 36, 2, SKIN); p.rect((1, 18, 3, 44), ORG); p.rect((1, 34, 7, 36), ORG); p.art(36, 29, ('.###', '.#.#', '.#.#', '##.#', '##.#'), PINK); p.art(20, 3, ('.##', '.#.', '##.', '##.'), PINK)


def sewing_machine(p):
    p.rect((0, 0, 47, 47), CORAL); p.rect((0, 39, 47, 47), BRN); p.rrect((5, 31, 43, 39), 1, TEAL); p.rect((32, 10, 42, 33), TEAL); p.rrect((6, 9, 42, 19), 3, TEAL); p.rect((7, 18, 14, 25), TEAL); p.rect((10, 25, 11, 31), LGREY); p.circle(42, 18, 5, GREY); p.circle(42, 18, 2, WHT); p.rect((18, 3, 23, 9), RED); p.rect((17, 2, 24, 3), BRN); p.line([(23, 6), (11, 9)], RED, 1); p.line([(11, 9), (11, 25)], RED, 1); p.heart(22, 12, WHT); p.poly([(0, 30), (20, 30), (24, 34), (22, 42), (0, 44)], YEL); [p.circle(x, y, 1, PURP) for x, y in ((4, 33), (11, 34), (18, 33), (7, 38), (15, 38), (3, 42), (11, 42))]; p.rect((34, 25, 40, 28), GOLD)


def garden_together(p):
    p.rect((0, 0, 47, 47), SKY); cloud(p, 24, 7, WHT); p.rect((0, 30, 47, 47), LGRN); p.ell((3, 37, 44, 46), BRN); head(p, 9, 18, 4, SKIN, BRN, hat=YEL); p.rrect((4, 23, 15, 33), 2, PURP); p.rect((3, 33, 15, 39), BLUE); p.line([(13, 26), (19, 35)], PURP, 3); p.line([(19, 34), (21, 39)], BLUE, 2); head(p, 39, 22, 4, SKIN, INK, hat=ORG); p.rrect((34, 27, 43, 35), 2, RED); p.rect((33, 35, 44, 40), BLUE); p.rect((28, 27, 32, 32), TEAL); p.line([(28, 29), (25, 32)], TEAL, 1); [p.rect((x, y, x, y), BLUE) for x, y in ((24, 34), (25, 36), (23, 36))]; p.line([(35, 29), (32, 29)], RED, 2)
    for x, c in ((10, PINK), (24, YEL), (36, PINK)): p.line([(x, 42), (x, 38)], GRN, 1); p.circle(x, 42, 1, GRN); p.circle(x, 39 if x == 24 else 41, 1, c)


def scarf_from_mom(p):
    p.rect((0, 0, 47, 47), SKY); [p.dot(x, y, WHT) for x, y in ((4, 4), (12, 9), (40, 5), (45, 14), (3, 20), (43, 27), (6, 33))]; head(p, 23, 15, 9, SKIN, BRN, hat=PURP); p.circle(23, 3, 3, WHT); p.chord((6, 30, 41, 66), 180, 360, BLUE); cs = (RED, YEL, WHT); [p.rect((12 + i * 4, 25, 15 + i * 4, 31), cs[i % 3]) for i in range(6)]; [p.rect((28, 29 + i * 3, 35, 31 + i * 3), cs[i % 3]) for i in range(5)]; [p.rect((x, 44, x, 47), RED) for x in (28, 30, 32, 34)]; p.circle(17, 19, 1, PINK); p.circle(29, 19, 1, PINK); p.heart(13, 37, WHT)


def swan_and_cygnets(p):
    p.rect((0, 0, 47, 47), LGRN); p.rect((0, 14, 47, 47), BLUE); [p.rect((x, 5, x + 1, 16), GRN) for x in (2, 6, 41, 45)]; [p.rect((x, 2, x + 1, 6), BRN) for x in (2, 45)]; p.ell((5, 18, 33, 34), WHT); p.poly([(5, 24), (1, 15), (15, 20)], WHT); p.tube([(29, 26), (36, 20), (35, 11), (31, 8)], WHT, 5); p.circle(32, 9, 4, WHT); p.poly([(28, 8), (28, 12), (22, 12)], ORG); p.rect((29, 7, 31, 8), INK); p.ell((10, 22, 25, 30), LGREY); p.rect((4, 33, 34, 34), SKY)
    for x in (7, 21, 35): p.ell((x - 4, 38, x + 6, 44), LGREY); p.circle(x - 2, 38, 2, LGREY); p.rect((x - 6, 38, x - 5, 39), ORG); p.dot(x - 2, 37, INK); p.rect((x - 6, 44, x + 6, 44), SKY)


def super_mom(p):
    p.rect((0, 0, 47, 47), ORG); [p.poly([(23, 24), at(23, 24, a - 7, 45), at(23, 24, a + 7, 45)], YEL) for a in range(0, 360, 30)]; p.poly([(15, 19), (32, 19), (43, 43), (5, 43)], RED); head(p, 23, 11, 6, SKIN, INK, 'long'); p.rrect((16, 18, 31, 32), 2, BLUE); p.poly([(16, 32), (31, 32), (34, 37), (13, 37)], BLUE); p.rect((17, 37, 21, 44), SKIN); p.rect((26, 37, 30, 44), SKIN); p.rect((16, 42, 21, 46), RED); p.rect((26, 42, 31, 46), RED); p.rect((16, 30, 31, 31), YEL); p.txt(22, 21, 'M', YEL); p.line([(16, 20), (9, 26), (15, 30)], BLUE, 3); p.line([(31, 20), (38, 26), (32, 30)], BLUE, 3); p.rect((18, 10, 22, 11), RED); p.rect((24, 10, 28, 11), RED); p.rect((20, 10, 20, 11), WHT); p.rect((26, 10, 26, 11), WHT)


def flower_crown(p):
    p.rect((0, 0, 47, 47), SKY); p.ell((7, 8, 40, 50), BRN); p.circle(23, 25, 13, TAN); p.chord((10, 11, 37, 35), 180, 360, BRN); p.arc((14, 23, 20, 29), 0, 180, INK, 1); p.arc((27, 23, 33, 29), 0, 180, INK, 1); p.arc((18, 27, 29, 35), 20, 160, RED, 2); p.circle(14, 31, 2, PINK); p.circle(32, 31, 2, PINK); p.chord((5, 40, 42, 70), 180, 360, WHT)
    for x, y, c, d in ((9, 17, RED, YEL), (16, 12, WHT, ORG), (23, 10, PINK, RED), (31, 12, YEL, ORG), (38, 17, RED, YEL)): [p.circle(round(a), round(b), 2, c) for a, b in (at(x, y, k, 3) for k in range(0, 360, 72))]; p.circle(x, y, 1, d)
    [leaf(p, x, y, a, b, GRN) for x, y, a, b in ((12, 9, -3, -5), (20, 6, -2, -5), (27, 6, 3, -5), (35, 9, 4, -5))]


def mom_balloon(p):
    p.rect((0, 0, 47, 47), TEAL); p.circle(14, 14, 10, RED); p.circle(32, 14, 10, RED); p.poly([(5, 18), (41, 18), (23, 39)], RED); p.rect((14, 8, 32, 20), RED); p.txt(10, 14, 'MOM', WHT, 2); p.arc((7, 7, 19, 19), 190, 260, PINK, 2); p.poly([(21, 38), (26, 38), (24, 42)], DRED); p.tube([(24, 42), (21, 45), (25, 47)], WHT, 1); p.circle(6, 36, 4, YEL); p.circle(41, 35, 4, PURP); p.line([(6, 40), (10, 47)], WHT, 1); p.line([(41, 39), (37, 47)], WHT, 1); p.sparks(((23, 3), (44, 5), (3, 4)), YEL)


def painted_vase(p):
    p.rect((0, 0, 47, 47), CREAM); p.rect((0, 40, 47, 47), GRN); [p.line([(23 + d, 18), (x, y)], GRN, 1) for x, y, d in ((13, 8, -1), (23, 5, 0), (34, 8, 2))]
    for x, y, c in ((12, 8, ORG), (23, 5, RED), (35, 8, ORG)): [p.circle(round(a), round(b), 2, c) for a, b in (at(x, y, k, 3) for k in range(0, 360, 60))]; p.circle(x, y, 2, YEL)
    p.rect((18, 16, 29, 20), BLUE); p.rect((17, 15, 30, 17), WHT); p.ell((9, 19, 38, 45), BLUE); p.rect((17, 42, 30, 45), BLUE); p.rect((11, 25, 36, 27), WHT); [p.rect((x, 26, x + 1, 26), RED) for x in range(12, 36, 4)]; p.big(17, 30, ('.#.#.', '#####', '#####', '.###.', '..#..'), PINK, 2); [p.circle(x, y, 1, YEL) for x, y in ((14, 32), (33, 32), (15, 38), (31, 38))]; p.line([(41, 40), (46, 27)], BRN, 2); p.rect((39, 39, 42, 42), PINK)


def pushing_swing(p):
    p.rect((0, 0, 47, 47), LBLUE); p.rect((0, 40, 47, 47), LGRN); p.rect((0, 3, 47, 5), BRN); tree(p, 43, 41, 20, GRN, BRN); head(p, 9, 18, 4, SKIN, BRN, 'pony'); p.poly([(5, 23), (13, 23), (16, 36), (3, 36)], RED); p.rect((5, 36, 7, 43), SKIN); p.rect((11, 36, 13, 43), SKIN); p.line([(12, 25), (19, 27)], RED, 3); p.circle(20, 27, 1, SKIN); p.line([(20, 5), (23, 33)], GREY, 1); p.line([(32, 5), (35, 31)], GREY, 1); p.line([(22, 34), (36, 32)], ORG, 2); head(p, 28, 18, 4, SKIN, YEL); p.rrect((25, 23, 32, 31), 1, PURP); p.line([(29, 31), (38, 31), (41, 36)], BLUE, 3); p.circle(25, 26, 1, SKIN); p.circle(31, 25, 1, SKIN); cloud(p, 9, 10, WHT, 1)


BACK = {k[len(P):]: PINK for k in NAMES}

if __name__ == '__main__': run(NAMES, BACK, globals(), 'mothers-day', P)

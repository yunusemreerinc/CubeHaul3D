"""Draws the Celebrations theme's levels (LevelSources/celebrations), one pixel per cube.

Twenty-four things of the feasts and family days of Turkey, each on a 48 x 48 board: a wedding dress, the henna night,
kissing an elder's hand, the iftar table and its pide, the ram of Eid al-Adha, davul and zurna, the wish tree of Hidirellez, gold for
the bride, the handkerchief of the halay, ashure, the fire of Nowruz, the salty coffee and bread and salt for a new house.

All of them are this project's own drawings, made from simple shapes only (no outside artwork, no brand, logo or
character). The people are nobody in particular. The levels are played by measured difficulty, not in this order.

Colours too close together merge into one when a picture is made into a level, so the script stops if any two colours
of a picture are nearer than MIN_DISTANCE (RGB). The drawing tools are the Mother's Day theme's.

    python3 Tools/level-art/draw_celebrations.py LevelSources/celebrations

Needs Pillow.
"""
import math, os, sys

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from draw_mothers_day import Pic, CREAM, close_pairs
from draw_birthday import (RED, DRED, PINK, GOLD, YEL, GRN, DGRN, LGRN, BRN, TAN, SKY, BLUE, NAVY, LBLUE, PURP, LPURP, TEAL,
                           GREY, DGREY, LGREY, INK, WHT, ORG)

NAMES = {'wedding-dress': 'Wedding Dress', 'henna-night': 'Henna Night', 'hand-kissing': "Kissing an Elder's Hand", 'iftar-table': 'Iftar Table',
         'ramadan-pide': 'Ramadan Pide', 'eid-al-adha': 'Eid al-Adha', 'davul-zurna': 'Davul and Zurna', 'wish-tree': 'Hidirellez Wish Tree',
         'wedding-gold': 'Wedding Gold', 'bridal-car': 'Bridal Car', 'wedding-favor': 'Wedding Favor', 'halay-handkerchief': 'Halay Handkerchief',
         'ashure': 'Ashure', 'kandil-simit': 'Kandil Simit', 'nowruz-bonfire': 'Nowruz Bonfire', 'dis-bugdayi': 'First Tooth Wheat',
         'lohusa-sherbet': 'Lohusa Sherbet', 'holiday-shoes': 'Holiday Shoes', 'number-candles': 'Number Candles',
         'engagement-tray': 'Engagement Tray', 'salty-coffee': 'Salty Coffee', 'promise-ribbon-cutting': 'Cutting the Promise Ribbon',
         'youth-day-torch': 'Youth Day Torch', 'housewarming-bread-salt': 'Housewarming Bread and Salt'}
ORDER = list(NAMES)
STAR = ('...#...', '...#...', '#######', '.#####.', '..###..', '.##.##.', '.#...#.')


def bow(p, x, y, r, c, knot):                                              # a ribbon's bow, its knot at (x, y)
    p.poly([(x, y), (x - r, y - r // 2 - 1), (x - r, y + r // 2 + 1)], c); p.poly([(x + 1, y), (x + r + 1, y - r // 2 - 1), (x + r + 1, y + r // 2 + 1)], c)
    p.rect((x - 1, y - 2, x + 2, y + 2), knot)


def crescent(p, x, y, r, c, back):                                         # its horns to the right
    p.circle(x, y, r, c); p.circle(x + r // 2, y, r - max(1, r // 4), back)


def flame(p, x, y, k, c):                                                  # its foot's middle at (x, y), k high
    p.poly([(x - k * .36, y - k * .2), (x - k * .3, y - k * .55), (x - k * .16, y - k * .42), (x - k * .02, y - k), (x + k * .2, y - k * .62), (x + k * .3, y - k * .74), (x + k * .38, y - k * .24), (x + k * .2, y), (x - k * .2, y)], c)


def wedding_dress(p):
    p.rect((0, 40, 47, 47), GOLD); p.rect((0, 0, 7, 39), PURP); p.rect((40, 0, 47, 39), PURP); p.rect((23, 0, 24, 5), INK); p.line([(14, 9), (23, 5), (33, 9)], INK, 2)   # on a hanger
    p.rect((17, 8, 18, 16), WHT); p.rect((29, 8, 30, 16), WHT); p.poly([(15, 16), (19, 14), (23, 18), (24, 18), (28, 14), (32, 16), (28, 25), (19, 25)], WHT)
    p.poly([(19, 25), (28, 25), (44, 40), (47, 47), (0, 47), (3, 40)], WHT); p.rect((19, 23, 28, 25), PINK); bow(p, 32, 25, 4, PINK, RED); p.line([(33, 27), (36, 36)], PINK, 2)
    for a in (((19, 28), (10, 47)), ((22, 28), (19, 47)), ((25, 28), (28, 47)), ((28, 29), (38, 47))): p.line(a, LBLUE, 2)
    p.line([(20, 19), (21, 22)], LBLUE, 1); p.line([(27, 19), (26, 22)], LBLUE, 1); p.rect((0, 0, 47, 1), PINK)


def henna_night(p):
    p.rect((0, 0, 47, 5), GOLD); [p.rect((x, 6, x + 1, 8), GOLD) for x in range(1, 47, 5)]
    p.rrect((13, 22, 34, 44), 5, TAN); p.rect((16, 40, 31, 47), TAN)
    for x, y in ((13, 14), (19, 10), (25, 11), (31, 15)): p.rrect((x - 1, y, x + 3, 28), 2, TAN); p.rrect((x - 1, y, x + 3, y + 5), 2, BRN)
    p.poly([(34, 34), (40, 25), (43, 27), (38, 39), (33, 42)], TAN); p.poly([(39, 27), (41, 24), (44, 27), (42, 30)], BRN)
    p.circle(23, 32, 7, BRN); p.circle(23, 32, 4, GOLD); p.circle(23, 32, 1, YEL)   # henna in the palm, and a gold coin in it
    p.rect((0, 43, 47, 47), GRN); p.rect((14, 41, 33, 47), DRED); p.rect((14, 41, 33, 42), GOLD)
    for x in (3, 9, 38, 44): p.rect((x - 1, 36, x + 1, 44), WHT); p.poly([(x, 29), (x - 2, 34), (x + 2, 34)], YEL); p.rect((x - 1, 34, x + 1, 35), ORG)


def hand_kissing(p):
    p.rect((0, 38, 47, 47), RED); p.rect((0, 44, 47, 47), GOLD); p.rect((0, 12, 4, 44), BRN); p.rect((0, 30, 17, 33), BRN); p.rect((14, 33, 17, 44), BRN)   # grandma's chair
    p.rrect((4, 15, 15, 31), 3, PURP); p.rect((8, 27, 22, 32), PURP); p.rect((18, 27, 22, 41), PURP); p.rect((18, 41, 25, 43), INK); p.circle(11, 9, 6, WHT); p.circle(12, 10, 4, CREAM); p.rect((14, 9, 15, 10), INK); p.rect((12, 13, 15, 13), RED)
    p.line([(11, 19), (22, 21)], LPURP, 4); p.rect((22, 20, 27, 22), CREAM)   # her hand, and the child who bends to it
    p.circle(31, 17, 5, CREAM); p.chord((25, 9, 38, 23), 200, 20, BRN); p.rect((28, 17, 29, 17), INK); p.line([(34, 21), (39, 29)], GRN, 9); p.line([(33, 25), (26, 24)], GRN, 3)
    p.rect((35, 31, 38, 42), NAVY); p.rect((40, 31, 43, 42), NAVY); p.rect((33, 42, 38, 43), INK); p.rect((39, 42, 43, 43), INK)
    p.rect((37, 0, 47, 11), WHT); p.rect((39, 0, 47, 9), YEL)


def iftar_table(p):
    p.circle(37, 22, 9, YEL); p.rect((0, 22, 47, 30), PURP); p.chord((8, 12, 27, 34), 180, 360, PURP); p.rect((2, 6, 5, 28), PURP); p.poly([(2, 6), (5, 6), (4, 1), (3, 1)], PURP); p.rect((17, 8, 18, 13), PURP)   # the sun is down
    crescent(p, 27, 6, 4, WHT, ORG)
    p.rect((0, 29, 47, 47), WHT); p.rect((0, 29, 47, 31), RED); p.rect((0, 44, 47, 47), RED)
    p.ell((1, 32, 21, 42), BLUE); p.ell((3, 33, 19, 39), ORG); p.rect((9, 35, 12, 36), GRN); p.ell((17, 36, 38, 46), GOLD)   # soup, pide, dates and water
    for x in (22, 27, 32): p.line([(x, 38), (x, 44)], BRN, 1)
    p.line([(19, 41), (36, 41)], BRN, 1); p.ell((26, 30, 38, 36), GREY); [p.ell((x, 30, x + 3, 33), BRN) for x in (27, 31, 34)]
    p.rect((41, 29, 46, 41), SKY); p.rect((42, 30, 43, 39), LBLUE)


def ramadan_pide(p):
    p.rect((0, 0, 47, 7), RED); [p.poly([(x, 0), (x + 7, 0), (x + 3, 6)], WHT) for x in range(0, 48, 8)]; p.rect((0, 40, 47, 47), RED); [p.poly([(x + 3, 41), (x, 47), (x + 7, 47)], WHT) for x in range(0, 48, 8)]
    p.circle(23, 24, 22, BRN); p.circle(23, 24, 20, GOLD); p.circle(23, 24, 15, ORG)
    for d in (-12, -4, 4, 12): h = round((15 ** 2 - d * d) ** .5); p.line([(23 + d, 24 - h), (23 + d, 24 + h)], BRN, 2); p.line([(23 - h, 24 + d), (23 + h, 24 + d)], BRN, 2)   # the baker's finger marks
    for i in range(18): a = i * math.pi / 9; x, y = round(23 + 17 * math.cos(a)), round(24 + 17 * math.sin(a)); p.rect((x, y, x + 1, y + i % 2), INK if i % 3 == 0 else CREAM)
    for x, y in ((19, 20), (27, 20), (19, 28), (27, 28), (11, 24), (35, 24), (23, 12), (23, 35)): p.rect((x - 1, y, x, y), CREAM)


def eid_al_adha(p):
    p.rect((0, 32, 47, 47), LGRN); p.rect((0, 43, 47, 47), GRN); crescent(p, 7, 7, 5, YEL, SKY)
    for x in (12, 18, 29, 34): p.rect((x, 34, x + 3, 45), DGREY)
    for x, y, r in ((12, 24, 6), (17, 19, 6), (25, 18, 6), (32, 21, 6), (35, 28, 6), (29, 33, 5), (20, 34, 5), (13, 31, 5), (23, 27, 8)): p.circle(x, y, r, WHT)
    p.circle(8, 27, 3, WHT); p.poly([(31, 14), (39, 11), (46, 20), (44, 25), (37, 26), (31, 21)], DGREY); p.rect((39, 15, 41, 17), WHT); p.rect((40, 16, 41, 17), INK); p.circle(32, 14, 5, BRN); p.circle(32, 14, 3, TAN); p.circle(32, 14, 1, BRN)   # the ram and his horn
    p.line([(31, 21), (37, 28)], RED, 3); p.circle(38, 30, 2, BLUE); p.poly([(28, 22), (26, 32), (30, 30), (33, 24)], RED); p.rect((22, 24, 25, 27), PINK); p.rect((15, 26, 17, 28), PINK)


def davul_zurna(p):
    p.rect((0, 39, 47, 47), GRN); p.rect((0, 45, 47, 47), GOLD)
    p.line([(4, 3), (21, 12)], RED, 3); p.line([(43, 3), (26, 12)], RED, 3)   # the strap
    p.circle(23, 25, 19, BRN); p.circle(23, 25, 17, RED); p.circle(23, 25, 15, WHT)
    for i in range(12): a = i * math.pi / 6; p.circle(round(23.5 + 17 * math.cos(a)), round(25.5 + 17 * math.sin(a)), 1, GOLD)
    p.circle(23, 25, 8, YEL); p.circle(23, 25, 6, WHT); p.big(20, 22, ('...#...', '.#.#.#.', '..###..', '#######', '..###..', '.#.#.#.', '...#...'), RED, 1)
    p.line([(47, 13), (33, 24)], INK, 3); p.circle(32, 25, 3, INK)         # its mallet
    p.line([(0, 28), (17, 39)], ORG, 5); p.poly([(15, 34), (27, 38), (22, 47), (12, 41)], ORG); p.poly([(26, 38), (28, 39), (23, 47), (21, 47)], BRN); p.line([(0, 28), (3, 30)], INK, 3)   # and the zurna
    for x, y in ((6, 32), (10, 34), (14, 37)): p.rect((x, y, x + 1, y + 1), INK)
    for x, y, c in ((3, 14, PURP), (42, 38, PURP), (12, 1, PURP), (34, 1, PURP)): p.circle(x, y, 2, c)


def wish_tree(p):
    p.rect((0, 38, 47, 47), GRN); p.rect((20, 22, 27, 42), BRN); p.line([(23, 27), (9, 15)], BRN, 4); p.line([(24, 26), (38, 14)], BRN, 4)
    for x, y, r in ((9, 14, 9), (23, 9, 10), (38, 14, 9)): p.circle(x, y, r, DGRN)
    for x, y, c in ((3, 14, RED), (9, 18, YEL), (15, 14, WHT), (21, 16, PINK), (27, 14, ORG), (33, 18, RED), (39, 16, WHT), (44, 13, YEL), (12, 5, ORG), (24, 3, YEL), (35, 6, PINK)): p.rect((x - 1, y, x + 1, y + 1), c); p.rect((x - 1, y + 2, x, y + 9), c)   # a rag for each wish
    p.poly([(0, 47), (5, 40), (12, 47)], RED); p.circle(5, 39, 3, PINK); p.circle(42, 39, 3, PINK); p.rect((41, 42, 42, 47), LGRN); p.rrect((29, 40, 37, 46), 1, WHT); p.rect((31, 42, 35, 42), BLUE); p.rect((31, 44, 34, 44), BLUE)


def wedding_gold(p):
    p.rect((0, 0, 47, 8), RED); p.rect((0, 8, 47, 9), DRED); p.poly([(0, 9), (9, 9), (0, 26)], RED); p.poly([(47, 9), (38, 9), (47, 26)], RED); bow(p, 23, 5, 9, PINK, DRED)
    for x, y, r in ((11, 17, 6), (35, 17, 6), (23, 20, 7)):
        p.rect((x - 1, 8, x + 1, y - r + 1), PINK); p.circle(x, y, r, GOLD); p.circle(x, y, r - 2, YEL); p.circle(x, y, 2, GOLD)   # coins on their ribbons
    p.rect((0, 38, 47, 47), WHT); p.rect((0, 38, 47, 39), LPURP)
    for x in (2, 17, 32): p.ell((x, 30, x + 14, 44), GOLD); p.ell((x + 3, 33, x + 11, 41), NAVY); p.arc((x, 30, x + 14, 44), 200, 260, YEL, 2)   # and bracelets
    for x, y in ((4, 29), (43, 29), (16, 28), (31, 28)): p.rect((x, y - 1, x, y + 1), WHT); p.rect((x - 1, y, x + 1, y), WHT)


def bridal_car(p):
    p.rect((0, 36, 47, 47), DGREY); p.rect((2, 43, 12, 44), WHT); p.rect((19, 43, 29, 44), WHT); p.rect((36, 43, 46, 44), WHT); p.rect((0, 32, 47, 35), LGRN)
    p.poly([(11, 23), (16, 13), (34, 13), (40, 23)], WHT); p.poly([(14, 22), (18, 15), (24, 15), (24, 22)], NAVY); p.poly([(26, 22), (26, 15), (33, 15), (37, 22)], NAVY); p.rrect((2, 22, 47, 36), 3, WHT); p.rect((2, 31, 47, 32), GREY)
    p.line([(11, 23), (2, 29)], RED, 2); p.line([(40, 23), (47, 28)], RED, 2); p.rect((2, 26, 47, 27), RED); bow(p, 24, 26, 6, RED, GOLD)   # ribbons end to end
    for x in (11, 38): p.circle(x, 36, 5, INK); p.circle(x, 36, 2, GREY)
    for x, y, c in ((19, 11, PINK), (23, 10, YEL), (27, 10, PINK), (31, 11, YEL)): p.circle(x, y, 2, c)
    p.rect((44, 28, 47, 30), YEL); p.big(3, 4, ('.##.##.', '#######', '#######', '.#####.', '..###..', '...#...'), PINK, 1); p.big(38, 3, ('.##.##.', '#######', '#######', '.#####.', '..###..', '...#...'), RED, 1)


def wedding_favor(p):
    p.rect((0, 38, 47, 47), PURP); p.rect((0, 38, 47, 39), GOLD)
    p.poly([(12, 0), (18, 3), (23, 0), (29, 3), (35, 0), (28, 16), (19, 16)], WHT); p.ell((6, 14, 41, 46), WHT); p.ell((9, 20, 38, 45), PINK)   # a tulle bag
    for x, y, c in ((13, 31, WHT), (21, 27, LBLUE), (29, 28, WHT), (17, 38, LBLUE), (25, 36, YEL), (33, 36, LBLUE), (24, 43, WHT)): p.ell((x - 4, y - 3, x + 4, y + 2), c)
    p.rect((17, 14, 30, 17), RED); bow(p, 23, 16, 11, RED, GOLD); p.line([(21, 18), (15, 27)], RED, 2); p.line([(26, 18), (32, 27)], RED, 2)
    for x, y in ((3, 6), (43, 8), (2, 27), (44, 28)): p.circle(x, y, 2, YEL)


def halay_handkerchief(p):
    p.rect((0, 37, 47, 47), GRN); p.poly([(1, 4), (12, 1), (22, 5), (31, 2), (30, 13), (26, 20), (17, 17), (9, 23), (2, 19), (5, 11)], RED); p.line([(1, 4), (12, 1), (22, 5), (31, 2)], GOLD, 2); p.line([(2, 19), (9, 23), (17, 17), (26, 20)], GOLD, 2)
    for x, y in ((9, 7), (16, 10), (23, 11), (9, 15)): p.circle(x, y, 1, YEL)
    p.rrect((30, 1, 39, 10), 2, TAN); p.poly([(34, 8), (41, 7), (47, 20), (47, 30), (42, 27)], WHT); p.line([(36, 10), (41, 8)], NAVY, 2)   # the head of the line waves it
    for x, c in ((5, PURP), (16, ORG), (27, PURP), (38, ORG)):
        p.circle(x, 27, 3, INK); p.rect((x - 1, 28, x + 2, 30), TAN); p.rect((x - 3, 31, x + 3, 38), c); p.rect((x - 3, 39, x - 1, 45), NAVY); p.rect((x + 1, 39, x + 3, 45), NAVY); p.line([(x + 3, 33), (x + 8, 33)], TAN, 2)


def ashure(p):
    p.rect((0, 0, 47, 47), GRN); [p.rect((x, 0, x + 5, 47), LGRN) for x in range(0, 48, 12)]
    p.circle(23, 23, 22, BLUE); p.circle(23, 23, 19, WHT); p.circle(23, 23, 17, CREAM)
    for i in range(12): a = i * math.pi / 6; p.circle(round(23 + 13 * math.cos(a)), round(23 + 13 * math.sin(a)), 2, RED if i % 2 else BRN)   # pomegranate and walnut
    p.circle(23, 23, 7, ORG); p.circle(23, 23, 5, CREAM); p.poly([(23, 17), (25, 23), (23, 29), (21, 23)], DGRN); p.poly([(17, 23), (23, 21), (29, 23), (23, 25)], DGRN); p.circle(23, 23, 1, RED)
    for x, y in ((18, 14), (29, 14), (14, 28), (32, 29), (14, 18), (32, 18), (19, 32), (27, 32)): p.rect((x, y, x + 1, y + 1), PURP)
    p.poly([(40, 47), (47, 38), (47, 47)], GREY); p.poly([(0, 0), (9, 0), (0, 9)], RED)


def kandil_simit(p):
    p.rect((0, 34, 47, 47), RED); p.rect((0, 34, 47, 35), GOLD)
    p.line([(23, 0), (23, 4)], GOLD, 2); p.poly([(18, 4), (29, 4), (32, 10), (28, 17), (19, 17), (15, 10)], TEAL); p.ell((19, 7, 28, 15), YEL); p.rect((21, 17, 26, 18), GOLD)   # the lamp of the holy night
    crescent(p, 7, 8, 5, WHT, NAVY); p.big(37, 5, STAR, WHT, 1)
    p.ell((1, 36, 46, 47), WHT)
    for x, y in ((12, 27), (35, 27), (12, 39), (35, 39), (23, 33)):
        p.circle(x, y, 8, BRN); p.circle(x, y, 6, ORG); p.circle(x, y, 3, BRN); p.circle(x, y, 2, WHT if y > 30 else NAVY)
        for i in range(6): a = i * math.pi / 3 + .4; p.dot(round(x + 5 * math.cos(a)), round(y + 5 * math.sin(a)), CREAM)


def nowruz_bonfire(p):
    p.rect((0, 38, 47, 47), DGRN); p.poly([(0, 38), (0, 30), (12, 24), (22, 32), (34, 25), (47, 31), (47, 38)], PURP)
    flame(p, 23.5, 43, 25, RED); flame(p, 23.5, 43, 18, ORG); flame(p, 23.5, 43, 10, YEL); p.line([(10, 45), (36, 40)], BRN, 3); p.line([(11, 40), (37, 45)], BRN, 3)
    p.circle(28, 5, 4, TAN); p.chord((23, 0, 33, 9), 170, 350, INK); p.line([(26, 9), (21, 15)], WHT, 6); p.line([(27, 10), (36, 8)], TAN, 3); p.line([(23, 10), (15, 6)], TAN, 3)   # over it for luck
    p.line([(21, 16), (30, 19), (38, 15)], BLUE, 4); p.line([(19, 15), (11, 19), (4, 16)], BLUE, 4); p.rect((37, 12, 41, 16), RED); p.rect((1, 14, 5, 18), RED)
    for x, y in ((3, 3), (9, 10), (42, 4), (44, 22), (3, 25)): p.rect((x, y, x + 1, y + 1), YEL)
    p.circle(3, 42, 2, PINK); p.circle(44, 43, 2, PINK)


def dis_bugdayi(p):
    p.rect((0, 37, 47, 47), PINK); p.rect((0, 37, 47, 38), WHT)
    p.poly([(14, 4), (19, 2), (23, 4), (28, 2), (33, 4), (35, 11), (31, 25), (27, 25), (24, 17), (23, 17), (20, 25), (16, 25), (12, 11)], WHT); p.rect((18, 9, 19, 11), INK); p.rect((28, 9, 29, 11), INK); p.rect((21, 13, 26, 14), RED); p.rect((14, 12, 16, 13), PINK); p.rect((31, 12, 33, 13), PINK)   # the first tooth
    p.ell((3, 24, 44, 36), GOLD); p.chord((3, 14, 44, 46), 0, 180, BLUE); p.rect((3, 30, 44, 32), WHT)
    for i, (x, y) in enumerate(((8, 28), (13, 26), (19, 28), (25, 27), (31, 28), (36, 26), (40, 28), (16, 29), (28, 25), (34, 29))): p.rect((x, y, x + 1, y + 1), (RED, BRN, CREAM)[i % 3])
    for x in (4, 42): p.line([(x, 22), (x, 5)], GRN, 2); [p.circle(x + dx, y, 1, GOLD) for y in (5, 9, 13) for dx in (-2, 3)]
    p.rect((18, 38, 29, 40), YEL)


def lohusa_sherbet(p):
    p.rect((0, 38, 47, 47), WHT); p.rect((0, 38, 47, 39), PINK); [p.poly([(x, 40), (x + 7, 40), (x + 3, 46)], PINK) for x in range(0, 48, 8)]
    p.poly([(11, 4), (24, 4), (23, 13), (29, 22), (29, 36), (25, 41), (10, 41), (6, 36), (6, 22), (12, 13)], LBLUE); p.poly([(12, 15), (23, 15), (27, 23), (27, 35), (24, 39), (11, 39), (8, 35), (8, 23)], RED); p.arc((23, 20, 34, 33), 270, 90, LBLUE, 3)   # a jug of it
    p.rect((11, 11, 24, 13), GOLD); bow(p, 17, 13, 6, DRED, GOLD); p.rect((11, 1, 24, 4), PURP); p.rect((10, 26, 12, 34), PINK)
    for x, y in ((17, 24), (22, 29), (16, 33)): p.rect((x, y, x + 1, y + 2), BRN); p.rect((x - 1, y, x + 2, y), BRN)
    p.poly([(34, 26), (47, 26), (45, 43), (36, 43)], LBLUE); p.poly([(35, 30), (46, 30), (44, 41), (37, 41)], RED); p.rect((40, 31, 41, 38), PINK)
    p.circle(40, 7, 6, TAN); p.rect((38, 7, 38, 7), INK); p.rect((42, 7, 42, 7), INK); p.rect((39, 9, 41, 10), RED); p.chord((33, 0, 47, 12), 180, 360, YEL); p.rect((34, 13, 47, 17), YEL)   # for the newborn


def holiday_shoes(p):
    p.rect((0, 0, 47, 9), BLUE); p.rect((0, 8, 47, 9), WHT); p.rect((0, 36, 47, 47), TAN)
    p.poly([(3, 31), (44, 31), (41, 47), (6, 47)], GRN); p.rect((1, 28, 46, 33), LGRN); p.rect((20, 28, 27, 47), GOLD)   # on their box, by the bed
    for x in (2, 25):
        p.rrect((x, 13, x + 7, 25), 2, RED); p.ell((x + 6, 16, x + 20, 32), RED); p.rect((x, 21, x + 14, 25), RED); p.rect((x + 8, 15, x + 10, 20), WHT); p.rect((x + 4, 16, x + 13, 18), DRED); p.rect((x + 10, 16, x + 11, 18), GOLD)
        p.rect((x, 26, x + 20, 33), LGRN); p.rect((x, 26, x + 20, 27), INK); p.rect((x, 26, x + 5, 28), INK); p.rect((x + 15, 19, x + 17, 20), WHT)
    p.rect((20, 28, 27, 33), GOLD); p.rrect((6, 1, 18, 6), 1, WHT); p.poly([(33, 4), (30, 1), (30, 7)], PINK); p.circle(36, 4, 3, PINK); p.poly([(39, 4), (42, 1), (42, 7)], PINK); p.circle(3, 41, 2, ORG); p.circle(44, 41, 2, ORG)


def number_candles(p):
    p.rect((0, 41, 47, 47), TEAL); p.rect((2, 39, 45, 43), WHT); p.rrect((5, 27, 42, 41), 2, PINK); p.rect((5, 32, 42, 34), CREAM)
    p.rrect((5, 25, 42, 29), 2, WHT); [p.ell((x, 26, x + 5, 33), WHT) for x in range(5, 41, 8)]
    p.rect((14, 9, 18, 26), RED); p.rect((10, 12, 14, 15), RED); p.rect((10, 23, 22, 26), RED); p.rrect((26, 9, 38, 26), 3, BLUE); p.rrect((30, 13, 34, 22), 1, PURP)   # ten today
    for y in (12, 17, 22): p.rect((15, y, 17, y + 1), YEL); p.rect((27, y, 28, y + 1), YEL); p.rect((36, y, 37, y + 1), YEL)
    for x in (16, 32): p.rect((x, 6, x, 9), INK); p.poly([(x, 0), (x - 3, 4), (x - 2, 7), (x + 2, 7), (x + 3, 4)], ORG); p.rect((x - 1, 4, x + 1, 6), YEL)
    for x, y, c in ((3, 4, YEL), (6, 17, WHT), (42, 5, WHT), (43, 18, YEL), (24, 3, RED), (2, 29, RED), (45, 31, BLUE)): p.rect((x, y, x + 1, y + 1), c)
    for x, c in ((10, RED), (18, GRN), (26, RED), (34, GRN)): p.circle(x, 37, 1, c)


def engagement_tray(p):
    p.rect((0, 0, 47, 47), PURP); p.ell((0, 3, 47, 44), GREY); p.ell((4, 7, 43, 40), WHT)
    p.rect((14, 21, 33, 23), RED); bow(p, 23, 22, 5, RED, GOLD); p.rect((20, 25, 21, 27), RED); p.rect((26, 25, 27, 27), RED)   # one ribbon ties two rings
    for x in (11, 36): p.circle(x, 22, 5, GOLD); p.circle(x, 22, 3, WHT)
    for x, y, c in ((17, 14, RED), (23, 11, PINK), (30, 14, RED)): p.circle(x, y, 3, c); p.dot(x, y, GOLD)
    p.circle(12, 13, 1, GRN); p.circle(35, 13, 1, GRN)
    p.line([(13, 29), (26, 35)], INK, 2); p.line([(13, 36), (26, 30)], INK, 2); p.circle(29, 29, 3, GRN); p.circle(29, 29, 1, WHT); p.circle(29, 36, 3, GRN); p.circle(29, 36, 1, WHT)   # the scissors wait
    for x, y in ((0, 0), (43, 0), (0, 43), (43, 43)): p.rect((x, y, x + 4, y + 4), GOLD)
    p.rect((18, 0, 29, 2), RED); p.rect((18, 45, 29, 47), PINK); p.rect((0, 19, 1, 28), INK); p.rect((46, 19, 47, 28), INK); p.rect((5, 0, 10, 2), GRN); p.rect((37, 0, 42, 2), GRN)


def salty_coffee(p):
    p.rect((0, 37, 47, 47), PURP); p.ell((0, 34, 40, 46), GOLD); p.ell((4, 35, 36, 43), WHT); p.ell((7, 35, 31, 42), LGREY)
    p.poly([(6, 19), (31, 19), (28, 36), (23, 40), (14, 40), (9, 36)], WHT); p.arc((27, 20, 40, 33), 250, 110, GOLD, 3); p.rect((7, 26, 30, 28), BLUE); [p.rect((x, 29, x + 1, 30), RED) for x in (10, 16, 22, 27)]; p.ell((6, 15, 31, 23), GOLD); p.ell((8, 16, 29, 22), BRN); p.ell((11, 17, 19, 20), TAN)
    p.poly([(29, 9), (40, 0), (47, 0), (47, 8), (36, 17)], LBLUE); p.poly([(26, 12), (30, 7), (37, 15), (33, 19)], DGREY)   # the bride-to-be salts it
    for x, y in ((27, 15), (23, 13), (25, 18), (21, 16), (22, 9)): p.rect((x, y, x + 1, y), WHT)
    p.line([(7, 11), (10, 8), (7, 5), (10, 1)], LGREY, 2); p.line([(14, 11), (17, 8), (14, 5), (17, 1)], LGREY, 2); p.rrect((40, 38, 46, 43), 1, PINK); p.rect((41, 39, 42, 40), WHT)


def promise_ribbon_cutting(p):
    p.rect((0, 41, 47, 47), LPURP)
    for s in (0, 1):
        f = lambda x: 47 - x if s else x
        p.rect((min(f(0), f(19)), 20, max(f(0), f(19)), 23), RED); p.poly([(f(17), 20), (f(21), 20), (f(20), 30), (f(18), 27), (f(16), 30)], RED)   # the ribbon, cut in two
        p.circle(f(8), 27, 5, GOLD); p.circle(f(8), 27, 3, TEAL); p.rect((min(f(7), f(9)), 20, max(f(7), f(9)), 23), GOLD)
        p.poly([(f(0), 34), (f(7), 31), (f(14), 31), (f(15), 36), (f(9), 41), (f(0), 43)], CREAM if s else TAN); p.poly([(f(0), 34), (f(4), 32), (f(6), 42), (f(0), 45)], PINK if s else INK)
    p.line([(17, 8), (26, 24)], GREY, 3); p.line([(30, 8), (21, 24)], GREY, 3); p.circle(23, 17, 1, INK); p.circle(15, 5, 5, ORG); p.circle(15, 5, 2, TEAL); p.circle(32, 5, 5, ORG); p.circle(32, 5, 2, TEAL)   # the scissors
    for x, y, c in ((3, 5, YEL), (43, 5, YEL), (5, 14, WHT), (42, 14, WHT), (23, 38, YEL)): p.circle(x, y, 2, c)


def youth_day_torch(p):
    for a in range(0, 360, 30): c, s = math.cos(math.radians(a)), math.sin(math.radians(a)); c2, s2 = math.cos(math.radians(a + 15)), math.sin(math.radians(a + 15)); p.poly([(23, 16), (23 + 60 * c, 16 + 60 * s), (23 + 60 * c2, 16 + 60 * s2)], LBLUE)
    p.rect((0, 41, 47, 47), GRN); flame(p, 23.5, 21, 22, RED); flame(p, 23.5, 21, 16, ORG); flame(p, 23.5, 21, 9, YEL)
    p.poly([(14, 20), (33, 20), (29, 26), (18, 26)], GOLD); p.poly([(19, 26), (28, 26), (26, 44), (21, 44)], GREY); p.rect((14, 20, 33, 21), BRN)
    p.rrect((15, 30, 30, 39), 3, TAN); p.rect((15, 33, 25, 33), BRN); p.rect((15, 36, 25, 36), BRN); p.poly([(24, 33), (32, 33), (38, 47), (25, 47)], WHT); p.rect((25, 38, 33, 39), RED)
    for x, c in ((3, RED), (42, RED)): p.circle(x, 37, 2, TAN); p.rect((x - 2, 40, x + 2, 47), c)


def housewarming_bread_salt(p):
    p.rect((0, 33, 47, 47), WHT); p.rect((0, 33, 47, 34), RED); p.rect((0, 45, 47, 47), RED); [p.poly([(x, 40), (x + 2, 37), (x + 4, 40), (x + 2, 43)], RED) for x in (1, 8, 35, 42)]
    p.poly([(2, 15), (12, 5), (13, 5), (23, 15)], RED); p.rect((4, 15, 21, 32), YEL); p.rect((10, 22, 15, 32), BRN); p.rect((16, 18, 19, 21), SKY); p.rect((6, 18, 8, 21), SKY)   # the new house
    p.rrect((9, 25, 40, 42), 7, BRN); p.rrect((11, 26, 38, 39), 6, ORG); [p.line([(x, 29), (x + 4, 36)], CREAM, 2) for x in (14, 31)]
    p.poly([(18, 21), (31, 21), (29, 30), (20, 30)], BLUE); p.ell((18, 17, 31, 24), LBLUE); p.poly([(20, 20), (24, 15), (29, 20)], WHT); p.rect((20, 25, 29, 26), WHT)   # salt on the loaf
    p.circle(37, 7, 5, GOLD); p.circle(37, 7, 2, GRN); p.rect((36, 12, 38, 22), GOLD); p.rect((39, 17, 41, 18), GOLD); p.rect((39, 21, 42, 22), GOLD); p.rect((44, 0, 47, 32), DGRN)


BACK = {'wedding-dress': LPURP, 'henna-night': RED, 'hand-kissing': SKY, 'iftar-table': ORG, 'ramadan-pide': TEAL, 'eid-al-adha': SKY,
        'davul-zurna': SKY, 'wish-tree': SKY, 'wedding-gold': NAVY, 'bridal-car': SKY, 'wedding-favor': TEAL, 'halay-handkerchief': SKY,
        'ashure': GRN, 'kandil-simit': NAVY, 'nowruz-bonfire': NAVY, 'dis-bugdayi': SKY, 'lohusa-sherbet': TEAL, 'holiday-shoes': LPURP,
        'number-candles': PURP, 'engagement-tray': PURP, 'salty-coffee': TEAL, 'promise-ribbon-cutting': TEAL, 'youth-day-torch': SKY,
        'housewarming-bread-salt': GRN}
DRAW = {k: globals()[k.replace('-', '_')] for k in ORDER}


def main(out):
    os.makedirs(out, exist_ok=True)
    bad = []
    for key in ORDER:
        p = Pic(BACK[key])
        DRAW[key](p)
        bad += [f'{key}: {a} and {b} are too close' for a, b in close_pairs(p.im)]
        p.im.save(os.path.join(out, f'{key}.png'))
    if bad: sys.exit('\n'.join(bad))
    print(f'{len(ORDER)} pictures in {out}')


if __name__ == '__main__': main(sys.argv[1] if len(sys.argv) > 1 else 'LevelSources/celebrations')

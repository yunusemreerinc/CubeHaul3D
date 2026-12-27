"""Draws the Labels theme's levels (LevelSources/labels), one pixel per cube.

Twenty-four labels found on boxes, food and bottles, each on a 48 x 48 board: fragile, this side up, keep dry, an energy
label, an expiry date, organic and vegan badges, dishwasher safe, the bin that says no to batteries, flammable, corrosive
and the other warnings.

All of them are this project's own drawings, made from simple shapes only. The badges are our own, not any
organisation's certification mark: the green dot is a green disc with a box and one arrow round it, gluten free is an ear of wheat
behind a bar. The levels are played by measured difficulty, not in this order.

Colours too close together merge into one when a picture is made into a level, so the script stops if any two colours
of a picture are nearer than MIN_DISTANCE (RGB). The drawing tools are the Mother's Day, Street and UI Icons themes'.

    python3 Tools/level-art/draw_labels.py LevelSources/labels

Needs Pillow.
"""
import math, os, sys

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from draw_mothers_day import Pic, CREAM, close_pairs
from draw_birthday import (RED, DRED, PINK, GOLD, YEL, GRN, DGRN, LGRN, BRN, DBRN, TAN, SKY, BLUE, NAVY, LBLUE, PURP, LPURP, TEAL,
                           GREY, DGREY, LGREY, INK, WHT, ORG)
from draw_street import FONT, text
from draw_ui_icons import ring

NAMES = {'fragile': 'Fragile', 'this-side-up': 'This Side Up', 'keep-dry': 'Keep Dry', 'keep-out-of-sun': 'Keep Out of the Sun',
         'stacking-limit': 'Stacking Limit', 'energy-label': 'Energy Label', 'expiry-date': 'Expiry Date', 'organic-badge': 'Organic Badge',
         'vegan-badge': 'Vegan Badge', 'gluten-free': 'Gluten Free', 'lactose-free': 'Lactose Free', 'dishwasher-safe': 'Dishwasher Safe',
         'freezer-safe': 'Freezer Safe', 'food-safe': 'Food Safe', 'battery-disposal': 'Battery Disposal', 'flammable': 'Flammable',
         'corrosive': 'Corrosive', 'period-after-opening': 'Period After Opening', 'weee-bin': 'Electronic Waste', 'green-dot': 'Green Dot',
         'explosive': 'Explosive', 'environmental-hazard': 'Environmental Hazard', 'gas-under-pressure': 'Gas Under Pressure',
         'health-hazard': 'Health Hazard'}
ORDER = list(NAMES)
FONT.update({'1': ('.#.', '##.', '.#.', '.#.', '###'), '6': ('###', '#..', '###', '#.#', '###'), '8': ('###', '#.#', '###', '#.#', '###'),
             '5': ('###', '#..', '###', '..#', '###'), 'X': ('#.#', '#.#', '.#.', '#.#', '#.#'), '-': ('..', '..', '##', '..', '..'),
             'B': ('##.', '#.#', '##.', '#.#', '##.'), 'D': ('##.', '#.#', '#.#', '#.#', '##.'), 'L': ('#..', '#..', '#..', '#..', '###'),
             'V': ('#.#', '#.#', '#.#', '#.#', '.#.')})
FLAKE = ('....#....', '.#..#..#.', '..#.#.#..', '...###...', '#########', '...###...', '..#.#.#..', '.#..#..#.', '....#....')


def carton(p):                                                             # a box's side: cardboard and a strip of tape
    p.rect((0, 0, 47, 47), TAN); p.rect((20, 0, 27, 47), CREAM); p.rect((0, 45, 47, 47), BRN); p.rect((0, 0, 47, 1), BRN)


def diamond(p, corners, inner=WHT):                                        # a red warning diamond, a colour in each corner
    for (x, y), c in zip(((0, 0), (24, 0), (0, 24), (24, 24)), corners): p.rect((x, y, x + 23, y + 23), c)
    for d, c in ((0, RED), (5, inner)): p.poly([(23, d), (24, d), (47 - d, 23), (47 - d, 24), (24, 47 - d), (23, 47 - d), (d, 24), (d, 23)], c)


def ban(p, x, y, r, w=3):                                                  # no: a red ring and a bar through it
    ring(p, x, y, r - w, r, 0, 360, RED); k = (r - 1) * .7071; p.line([(round(x - k), round(y - k)), (round(x + k), round(y + k))], RED, w)


def drop(p, x, y, c):
    p.poly([(x, y - 4), (x - 2, y), (x + 2, y)], c); p.circle(x, y + 1, 2, c)


def flame(p, x, y, k, c):                                                  # its foot's middle at (x, y), k high
    p.poly([(x - k * .36, y - k * .2), (x - k * .3, y - k * .55), (x - k * .16, y - k * .42), (x - k * .02, y - k), (x + k * .2, y - k * .62), (x + k * .3, y - k * .74), (x + k * .38, y - k * .24), (x + k * .2, y), (x - k * .2, y)], c)


def fragile(p):
    carton(p); p.rrect((5, 4, 42, 43), 3, RED); p.rrect((7, 6, 40, 41), 2, WHT)
    p.poly([(14, 9), (33, 9), (31, 22), (26, 26), (21, 26), (16, 22)], BLUE); p.poly([(15, 14), (32, 14), (31, 22), (26, 26), (21, 26), (16, 22)], PURP); p.rect((22, 26, 25, 36), BLUE); p.rrect((15, 35, 32, 38), 1, BLUE)
    p.line([(26, 9), (23, 13), (27, 16), (24, 20)], WHT, 2); p.rect((17, 11, 18, 17), SKY)
    for x, y, c in ((0, 6, GRN), (0, 34, ORG), (43, 6, ORG), (43, 34, GRN)): p.rect((x, y, x + 4, y + 6), c)


def this_side_up(p):
    carton(p); p.rect((4, 5, 43, 42), WHT)
    for x, c, d in ((14, RED, DRED), (33, BLUE, NAVY)):
        p.poly([(x - 1, 8), (x, 8), (x + 8, 19), (x - 9, 19)], c); p.rect((x - 5, 19, x + 4, 32), c); p.rect((x + 2, 19, x + 4, 32), d)
    p.rect((7, 35, 40, 38), INK)
    p.rect((0, 12, 3, 24), GRN); p.rect((44, 12, 47, 24), GRN); p.rect((0, 28, 3, 36), YEL); p.rect((44, 28, 47, 36), YEL)


def keep_dry(p):
    p.rect((0, 38, 47, 47), BLUE); p.rect((0, 41, 47, 42), WHT)
    for x, y in ((4, 9), (12, 5), (36, 5), (44, 10), (3, 24), (44, 25)): drop(p, x, y, BLUE)
    p.chord((4, 6, 43, 42), 180, 360, RED); p.chord((14, 6, 33, 42), 180, 360, YEL); p.rect((23, 3, 24, 8), INK)
    for x in (4, 14, 24, 34): p.chord((x, 21, x + 9, 28), 180, 360, SKY)
    p.rect((23, 22, 24, 33), INK); p.rect((14, 29, 34, 45), TAN); p.rect((22, 29, 26, 45), CREAM); p.rect((14, 29, 34, 30), BRN); p.rect((29, 38, 32, 42), WHT); p.rect((30, 39, 31, 41), GRN)   # a dry box under it


def keep_out_of_sun(p):
    p.rect((0, 38, 47, 47), GRN); p.circle(23, 5, 11, ORG); p.circle(23, 5, 9, YEL)
    for a in (15, 45, 75, 105, 135, 165): c, s = math.cos(math.radians(a)), math.sin(math.radians(a)); p.line([(round(23 + 13 * c), round(5 + 13 * s)), (round(23 + 18 * c), round(5 + 18 * s))], ORG, 3)
    p.poly([(0, 30), (23, 17), (24, 17), (47, 30), (47, 34), (24, 22), (23, 22), (0, 34)], NAVY)   # a roof over the box
    p.rect((13, 29, 34, 44), TAN); p.rect((13, 29, 34, 31), BRN); p.rect((21, 29, 26, 44), CREAM); p.rect((3, 33, 6, 47), NAVY); p.rect((41, 33, 44, 47), NAVY); p.rect((29, 36, 32, 40), RED)


def stacking_limit(p):
    p.rect((0, 41, 47, 47), GREY); p.rect((0, 41, 47, 42), DGREY)
    for i, (x, c, d) in enumerate(((3, BLUE, NAVY), (5, GRN, DGRN), (2, RED, DRED))):
        y = 31 - i * 11; p.rect((x, y, x + 23, y + 10), c); p.rect((x, y + 9, x + 23, y + 10), d); p.rect((x + 9, y, x + 13, y + 8), YEL); p.rect((x + 16, y + 3, x + 20, y + 5), WHT)
    p.rect((0, 4, 29, 6), INK); p.line([(3, 0), (9, 4)], INK, 2); p.line([(25, 0), (19, 4)], INK, 2)   # no higher
    p.rrect((31, 4, 46, 38), 2, WHT); p.big(34, 8, FONT['5'], RED, 3); p.rect((34, 27, 43, 29), ORG); p.rect((34, 32, 40, 34), ORG)


def energy_label(p):
    p.rect((4, 0, 43, 47), WHT); p.rect((4, 0, 43, 6), NAVY); p.poly([(10, 0), (6, 4), (9, 4), (8, 6), (12, 3), (9, 3), (11, 0)], YEL); p.rect((15, 2, 38, 4), WHT)
    for i, (c, w) in enumerate(((DGRN, 10), (GRN, 14), (LGRN, 18), (YEL, 22), (GOLD, 26), (ORG, 30), (RED, 34))):
        y = 9 + i * 5; p.rect((4, y, 4 + w - 3, y + 3), c); p.poly([(4 + w - 3, y), (4 + w - 1, y + 1), (4 + w - 1, y + 2), (4 + w - 3, y + 3)], c)
    p.poly([(26, 14), (31, 8), (43, 8), (43, 20), (31, 20)], INK); p.big(33, 10, FONT['B'], WHT, 2)
    p.rect((4, 44, 43, 47), BLUE); p.rect((0, 0, 3, 23), PURP); p.rect((44, 24, 47, 47), PURP)


def expiry_date(p):
    p.rect((0, 0, 47, 10), RED); p.rrect((11, 0, 36, 7), 1, DRED); p.rect((0, 40, 47, 47), SKY)   # a carton's top, its cap
    p.rect((0, 13, 47, 38), WHT); p.rect((0, 13, 47, 20), NAVY); text(p, 7, 14, 'EXP', YEL); p.rect((22, 16, 41, 17), WHT)
    text(p, 6, 24, '12', INK, 2); p.rect((21, 28, 23, 29), RED); text(p, 26, 24, '28', INK, 2)
    p.rect((0, 36, 47, 37), GRN); p.circle(8, 43, 3, GRN); p.circle(40, 43, 3, ORG); p.rect((16, 42, 31, 44), WHT)


def rosette(p, c, d, r=20):                                                # a badge with a notched rim
    for i in range(16): a = i * math.pi / 8; p.circle(round(23.5 + r * math.cos(a)), round(21.5 + r * math.sin(a)), 4, d)
    p.circle(23, 21, r, d); p.circle(23, 21, r - 2, c)


def organic_badge(p):
    p.poly([(9, 32), (20, 38), (14, 47), (11, 43), (4, 44)], RED); p.poly([(38, 32), (27, 38), (33, 47), (36, 43), (43, 44)], RED)
    rosette(p, LGRN, DGRN, 18); p.circle(23, 21, 13, CREAM)
    p.poly([(12, 27), (13, 16), (21, 10), (33, 11), (33, 21), (27, 29), (18, 31)], GRN); p.line([(14, 31), (29, 15)], DGRN, 2); p.line([(19, 26), (19, 18)], DGRN); p.line([(23, 22), (30, 23)], DGRN)
    for x, y, c in ((2, 2, ORG), (43, 2, ORG), (2, 36, PURP), (43, 36, PURP)): p.rect((x, y, x + 2, y + 2), c)


def vegan_badge(p):
    p.rect((0, 36, 47, 47), BRN); p.circle(23, 23, 23, DGRN); p.circle(23, 23, 20, YEL)
    p.line([(12, 14), (22, 36)], GRN, 6); p.line([(24, 36), (31, 18)], GRN, 6)
    p.poly([(29, 19), (30, 9), (43, 7), (42, 16), (35, 21)], LGRN); p.line([(31, 18), (39, 10)], DGRN, 2)   # the V puts out a leaf
    p.circle(9, 25, 2, RED); p.circle(38, 28, 2, RED); p.rect((2, 1, 6, 5), PURP); p.rect((41, 42, 45, 46), ORG); p.rect((2, 42, 6, 46), ORG); p.rect((42, 0, 46, 3), PURP)


def gluten_free(p):
    p.rect((0, 30, 47, 47), ORG); p.circle(23, 23, 21, WHT); p.rect((23, 12, 24, 42), BRN)
    for y in (14, 21, 28, 35):                                             # an ear of wheat, grain by grain
        p.poly([(21, y + 3), (14, y), (12, y - 5), (18, y - 3)], GOLD); p.poly([(26, y + 3), (33, y), (35, y - 5), (29, y - 3)], GOLD); p.line([(15, y - 2), (19, y + 1)], BRN); p.line([(32, y - 2), (28, y + 1)], BRN)
    p.ell((21, 4, 26, 13), GOLD); ban(p, 23.5, 23.5, 23, 4)
    for x, y in ((0, 0), (43, 0)): p.rect((x, y, x + 4, y + 4), GRN)
    for x, y in ((0, 43), (43, 43)): p.rect((x, y, x + 4, y + 4), PURP)


def lactose_free(p):
    p.rect((0, 34, 47, 47), LGRN); p.poly([(13, 14), (19, 5), (30, 5), (34, 14)], SKY); p.rect((19, 2, 30, 5), BLUE); p.rect((13, 14, 34, 43), WHT); p.rect((13, 14, 34, 15), BLUE)   # a carton of milk
    p.ell((25, 17, 33, 24), INK); p.ell((14, 23, 20, 30), INK); p.rect((29, 28, 32, 30), INK)   # a cow's patches on it
    p.rect((13, 33, 34, 43), BLUE); text(p, 16, 36, 'MILK', WHT); ban(p, 23.5, 23.5, 23, 3)
    p.rect((0, 0, 5, 3), YEL); p.rect((42, 0, 47, 3), YEL); p.rect((0, 44, 5, 47), ORG); p.rect((42, 44, 47, 47), ORG)


def dishwasher_safe(p):
    p.rrect((0, 11, 47, 52), 4, LBLUE); p.rect((0, 40, 47, 47), DGREY)
    for x, c, d in ((9, RED, PINK), (22, YEL, WHT)): p.circle(x + 4, 27, 11, c); p.circle(x + 4, 27, 8, d); p.circle(x + 4, 27, 5, c)
    p.poly([(35, 18), (45, 18), (44, 36), (36, 36)], TEAL); p.rect((36, 20, 37, 33), WHT)
    for x in range(1, 47, 5): p.rect((x, 34, x + 1, 41), GREY)
    p.rect((0, 38, 47, 39), GREY); p.rect((14, 0, 33, 4), DGREY); p.rect((18, 5, 29, 6), DGREY)
    for x, y in ((6, 11), (15, 9), (23, 12), (32, 9), (41, 11)): drop(p, x, y, BLUE)
    for x in (4, 22, 40): p.rect((x, 43, x + 3, 45), GRN)


def freezer_safe(p):
    p.rrect((5, 5, 42, 42), 5, BLUE); p.rrect((7, 7, 40, 40), 4, NAVY); p.big(10, 9, FLAKE, WHT, 3); p.rect((22, 21, 25, 24), SKY)
    p.rect((0, 0, 8, 8), WHT); p.big(0, 0, FLAKE, TEAL, 1); p.rect((39, 39, 47, 47), WHT); p.big(39, 39, FLAKE, TEAL, 1)
    p.rrect((1, 35, 21, 46), 2, RED); text(p, 4, 38, '-18', WHT); p.rect((18, 38, 19, 39), YEL)
    p.rect((39, 1, 44, 12), LGREY); p.rect((41, 3, 42, 15), RED); p.circle(41, 15, 3, RED)


def food_safe(p):
    p.rect((24, 0, 47, 47), TEAL)
    p.poly([(4, 5), (21, 5), (20, 19), (15, 25), (10, 25), (5, 19)], WHT); p.poly([(5, 12), (20, 12), (20, 19), (15, 25), (10, 25), (5, 19)], RED); p.rect((11, 25, 14, 38), WHT); p.rrect((4, 38, 21, 42), 1, WHT); p.rect((7, 14, 8, 19), PINK)   # a glass
    for x in (29, 34, 39): p.rect((x, 5, x + 2, 16), YEL)
    p.rrect((29, 15, 41, 23), 3, YEL); p.rect((33, 22, 37, 43), YEL); p.rect((36, 23, 37, 43), GOLD)   # and a fork
    p.rect((0, 44, 23, 47), PURP); p.rect((24, 44, 47, 47), NAVY); p.rect((0, 0, 23, 2), PURP); p.rect((24, 0, 47, 2), NAVY)


def battery(p, x, y, c):                                                   # its top at y
    p.rect((x + 4, y, x + 7, y + 2), GREY); p.rrect((x, y + 2, x + 11, y + 22), 1, INK); p.rect((x, y + 9, x + 11, y + 21), c)
    p.rect((x + 3, y + 14, x + 8, y + 15), WHT); p.rect((x + 5, y + 12, x + 6, y + 17), WHT)


def battery_disposal(p):
    p.rect((0, 37, 47, 47), GRN); p.circle(23, 23, 22, WHT)
    battery(p, 11, 10, ORG); battery(p, 25, 15, BLUE)
    p.poly([(9, 38), (38, 38), (36, 44), (11, 44)], DGREY)
    ban(p, 23.5, 23.5, 23, 4)
    for x, y, c in ((0, 0, PURP), (42, 0, PURP), (0, 42, YEL), (42, 42, YEL)): p.rect((x, y, x + 5, y + 5), c)


def flammable(p):
    diamond(p, (GOLD, TEAL, TEAL, GOLD)); flame(p, 23.5, 34, 25, ORG); flame(p, 23.5, 34, 15, YEL); p.rect((13, 35, 34, 37), INK)
    for x, y, c in ((2, 2, PURP), (43, 2, PURP), (2, 43, NAVY), (43, 43, NAVY)): p.rect((x, y, x + 2, y + 2), c)


def corrosive(p):
    diamond(p, (PURP, YEL, YEL, PURP)); p.line([(12, 21), (20, 14)], TEAL, 5); p.rect((19, 13, 21, 16), INK); p.line([(35, 21), (27, 14)], TEAL, 5); p.rect((26, 13, 28, 16), INK)   # two tubes, tipped
    drop(p, 20, 23, GRN); drop(p, 27, 23, GRN)
    p.rect((13, 29, 22, 34), GREY); p.poly([(17, 29), (22, 29), (20, 32)], INK); p.poly([(25, 31), (29, 29), (34, 29), (34, 34), (25, 34)], TAN); p.poly([(26, 30), (31, 29), (29, 32)], DRED)   # a metal bar and a hand
    p.rect((17, 36, 30, 38), INK)


def period_after_opening(p):
    p.rect((0, 38, 47, 47), PURP); p.rect((0, 38, 47, 39), GOLD)
    p.rrect((7, 19, 40, 44), 4, INK); p.rrect((9, 21, 38, 42), 3, WHT); p.rect((9, 16, 38, 20), INK); p.rect((11, 18, 36, 20), LBLUE)
    p.poly([(7, 12), (37, 2), (40, 8), (10, 18)], INK); p.poly([(10, 12), (36, 4), (37, 7), (11, 15)], GOLD)   # its lid comes off
    text(p, 11, 26, '12', RED, 2) ; p.big(26, 26, FONT['M'], TEAL, 2)
    p.rect((12, 38, 35, 39), GRN)
    for x, y in ((3, 4), (43, 14), (3, 26), (44, 27)): p.big(x - 1, y - 1, ('.#.', '###', '.#.'), RED if y < 20 else GRN, 1)


def weee_bin(p):
    p.rect((0, 40, 47, 47), GREY); p.circle(41, 14, 7, YEL)
    p.rrect((8, 7, 38, 11), 1, DGRN); p.rect((19, 4, 27, 7), DGRN); p.poly([(10, 12), (36, 12), (33, 38), (13, 38)], GRN)
    for x in (17, 23, 29): p.rect((x, 16, x, 34), DGRN)
    p.circle(32, 39, 4, INK); p.circle(32, 39, 1, WHT); p.rect((13, 38, 17, 42), DGRN)
    p.line([(1, 1), (44, 42)], RED, 4); p.line([(46, 1), (3, 42)], RED, 4)
    p.rect((0, 43, 47, 47), INK); p.rect((0, 23, 6, 33), BLUE); p.rect((1, 25, 5, 29), LBLUE); p.rect((41, 23, 47, 33), PURP); p.rect((42, 25, 46, 28), WHT)   # a phone and a player


def green_dot(p):
    p.circle(23, 23, 23, DGRN); p.circle(23, 23, 21, GRN); ring(p, 23.5, 23.5, 14, 18, 300, 590, WHT); p.poly([(26, 1), (26, 14), (35, 8), (35, 7)], WHT)
    p.poly([(14, 20), (23, 15), (33, 20), (23, 25)], CREAM); p.poly([(14, 20), (23, 25), (23, 34), (14, 29)], TAN); p.poly([(24, 25), (33, 20), (33, 29), (24, 34)], BRN)   # a box to give back
    for x, y, c in ((0, 0, YEL), (42, 0, ORG), (0, 42, ORG), (42, 42, YEL)): p.poly([(x, y), (x + 5, y), (x + 5, y + 5), (x, y + 5)], c)


def explosive(p):
    diamond(p, (NAVY, ORG, ORG, NAVY))
    p.poly([(23, 8), (26, 16), (33, 11), (31, 19), (39, 21), (32, 25), (36, 32), (28, 29), (26, 37), (22, 30), (14, 34), (16, 26), (8, 24), (16, 20), (13, 12), (21, 16)], GOLD); p.circle(23, 23, 7, INK); p.rect((20, 19, 21, 21), WHT); p.line([(27, 18), (31, 14)], BRN, 2); p.rect((31, 12, 33, 14), RED)
    for x, y, c in ((2, 2, TEAL), (43, 2, GRN), (2, 43, GRN), (43, 43, TEAL)): p.rect((x, y, x + 2, y + 2), c)


def environmental_hazard(p):
    diamond(p, (SKY, GRN, GRN, SKY))
    p.rect((20, 13, 22, 33), BRN); p.line([(21, 24), (15, 17)], BRN, 2); p.line([(21, 21), (28, 13)], BRN, 2); p.line([(15, 17), (12, 18)], BRN); p.line([(28, 13), (28, 10)], BRN); p.line([(21, 13), (19, 9)], BRN)   # a bare tree
    p.rect((11, 33, 36, 35), INK); p.poly([(24, 30), (33, 26), (37, 29), (33, 32)], TEAL); p.poly([(23, 27), (26, 29), (23, 32)], TEAL); p.dot(34, 28, WHT); p.poly([(15, 36), (32, 36), (24, 42), (23, 42)], BLUE)
    for x, y, c in ((2, 2, YEL), (43, 2, PURP), (2, 43, PURP), (43, 43, YEL)): p.rect((x, y, x + 2, y + 2), c)


def gas_under_pressure(p):
    diamond(p, (LPURP, BLUE, BLUE, LPURP)); p.line([(15, 28), (29, 20)], TEAL, 9); p.circle(15, 28, 4, TEAL); p.line([(14, 26), (27, 18)], SKY, 2); p.line([(22, 19), (26, 27)], WHT, 2)   # a bottle, lying
    p.line([(31, 19), (33, 18)], INK, 5); p.rect((34, 15, 36, 19), GOLD); p.rect((17, 35, 30, 37), INK)
    for x, y, c in ((2, 2, ORG), (43, 2, GRN), (2, 43, GRN), (43, 43, ORG)): p.rect((x, y, x + 2, y + 2), c)


def health_hazard(p):
    diamond(p, (TEAL, PINK, PINK, TEAL)); p.circle(23, 12, 4, NAVY); p.poly([(13, 32), (13, 24), (18, 18), (29, 18), (34, 24), (34, 32), (24, 41), (23, 41)], NAVY)
    p.poly([(23, 17), (25, 22), (31, 20), (28, 26), (33, 30), (26, 30), (23, 37), (20, 30), (14, 30), (18, 26), (16, 20), (21, 22)], WHT); p.circle(23, 26, 2, ORG)
    for x, y, c in ((2, 2, YEL), (43, 2, PURP), (2, 43, PURP), (43, 43, YEL)): p.rect((x, y, x + 2, y + 2), c)


BACK = {'fragile': TAN, 'this-side-up': TAN, 'keep-dry': SKY, 'keep-out-of-sun': SKY, 'stacking-limit': LPURP, 'energy-label': PURP,
        'expiry-date': SKY, 'organic-badge': SKY, 'vegan-badge': SKY, 'gluten-free': SKY, 'lactose-free': LPURP, 'dishwasher-safe': LPURP,
        'freezer-safe': LBLUE, 'food-safe': ORG, 'battery-disposal': SKY, 'flammable': GOLD, 'corrosive': PURP, 'period-after-opening': PINK,
        'weee-bin': SKY, 'green-dot': LPURP, 'explosive': NAVY, 'environmental-hazard': SKY, 'gas-under-pressure': LPURP, 'health-hazard': TEAL}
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


if __name__ == '__main__': main(sys.argv[1] if len(sys.argv) > 1 else 'LevelSources/labels')

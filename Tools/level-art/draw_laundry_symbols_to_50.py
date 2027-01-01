"""Draws the twenty-six pictures that bring the Laundry Symbols theme to fifty levels (LevelSources/laundry-symbols), one pixel per cube.

The care labels the first twenty-four left out: the other temperatures, one bar and two under the tub, the hot dryer and the
cold one, steam and no steam, shade, no wringing and no soaking, the laundry bag, the half load, zips done up. The stitched
label is the one of draw_laundry_symbols.py, six rows further down, with what is cared for that way beside it over the whole
height of the board. Drawn from simple shapes only, not traced from any label's artwork; no brand is shown.

    python3 Tools/level-art/draw_laundry_symbols_to_50.py LevelSources/laundry-symbols

Needs Pillow.
"""
import draw_laundry_symbols as first
from fifty import *
from draw_laundry_symbols import INK, SLATE, GREY, WHT, RED, ORG, YEL, GRN, TEAL, SKY, BLUE, NAVY, PURP, PINK, SKIN, BRN

P = 'lau-'
NAMES = {P + k: v for k, v in {
    'wash-20': 'Wash at 20', 'wash-50': 'Wash at 50', 'wash-70': 'Wash at 70', 'cold-wash': 'Cold Wash', 'very-gentle': 'Very Gentle Wash', 'easy-care': 'Easy-Care Wash', 'dry-high': 'Tumble Dry High',
    'dry-no-heat': 'Tumble Dry Without Heat', 'drip-shade': 'Drip Dry in Shade', 'flat-shade': 'Dry Flat in Shade', 'no-steam': 'Iron Without Steam', 'steam-iron': 'Iron with Steam', 'do-not-wring': 'Do Not Wring',
    'no-wet-clean': 'Do Not Wet Clean', 'gentle-clean': 'Gentle Dry Clean', 'inside-out': 'Wash Inside Out', 'like-colours': 'Wash with Like Colours', 'laundry-bag': 'Use a Laundry Bag', 'do-not-soak': 'Do Not Soak',
    'out-of-sun': 'Dry Out of the Sun', 'press-cloth': 'Iron Under a Cloth', 'reshape': 'Reshape While Damp', 'wool-wash': 'Wool Wash', 'half-load': 'Half Load Only', 'slow-spin': 'Slow Spin', 'close-zips': 'Close the Zips'}.items()}
first.DIGITS |= {'2': ('111', '001', '111', '100', '111'), '5': ('111', '100', '111', '001', '111'), '7': ('111', '001', '011', '010', '010')}


def label(p, cx, c, what=None):                                            # the label, and what is on it, six rows down
    q = first.Pic(); first.label(q, cx, c)
    if what: what(q)
    x0 = cx - 15; p.im.paste(q.im.crop((x0, 2, cx + 15, 34)), (x0, 8))
def line(p, x0, x1, y, pegs=(), c=ORG):                                    # a washing line with its pegs
    p.rect((x0, y, x1, y), SLATE); [p.rect((x, y - 2, x + 1, y + 2), c) for x in pegs]
def snow(p, x, y, r, c): [p.line([at(x, y, a, r), at(x, y, a + 180, r)], c, 1) for a in (0, 60, 120)]
def cross(p, x0, y0, x1, y1, w=4): p.line([(x0, y0), (x1, y1)], RED, w); p.line([(x1, y0), (x0, y1)], RED, w)


def wash_20(p):
    label(p, 16, BLUE, lambda q: first.tub(q, 16, BLUE, '20')); line(p, 31, 47, 3, (34, 43)); p.rect((34, 5, 45, 21), PURP); [p.rect((34, y, 45, y + 1), YEL) for y in (8, 13, 18)]; p.rect((34, 27, 45, 43), ORG); line(p, 31, 47, 25, (34, 43), GRN); [p.rect((x, 27, x + 1, 43), WHT) for x in (37, 41)]


def wash_50(p):
    label(p, 31, GRN, lambda q: first.tub(q, 31, GRN, '50')); first.tee(p, 0, 3, WHT, RED); p.rect((5, 9, 9, 15), RED); first.tee(p, 0, 25, YEL, BLUE); p.circle(7, 35, 2, BLUE)


def wash_70(p):
    label(p, 16, RED, lambda q: first.tub(q, 16, RED, '70')); p.rrect((32, 4, 46, 21), 1, WHT); p.check((34, 6, 44, 19), 2, SKY, WHT); p.rrect((32, 25, 46, 42), 1, WHT); p.check((34, 27, 44, 40), 2, ORG, WHT); steam(p, (35, 43), 24, 3, GREY)


def cold_wash(p):
    label(p, 31, SKY, lambda q: (first.tub(q, 31, NAVY), snow(q, 30, 18, 6, WHT))); p.rect((1, 4, 13, 26), NAVY); p.rect((1, 4, 13, 7), ORG); p.rect((6, 12, 8, 26), BG); p.rect((1, 24, 5, 26), ORG); p.rect((9, 24, 13, 26), ORG); snow(p, 7, 36, 6, SKY); snow(p, 40, 3, 3, SKY); snow(p, 22, 44, 3, SKY)


def very_gentle(p):
    label(p, 16, PINK, lambda q: first.tub(q, 16, PINK, bars=2)); p.poly([(9, 26), (20, 17), (24, 17), (22, 22), (13, 27)], WHT); p.line([(8, 28), (22, 18)], PURP, 1)
    p.tube([(37, 4), (43, 11), (36, 19), (43, 28), (37, 38), (42, 46)], PURP, 6); p.tube([(37, 4), (43, 11), (36, 19), (43, 28), (37, 38), (42, 46)], PINK, 2); p.sparks(((33, 10), (46, 20), (34, 30)), WHT)


def easy_care(p):
    label(p, 31, NAVY, lambda q: (first.tub(q, 31, SKY, bars=1), q.poly([(24, 15), (28, 13), (33, 13), (37, 15), (35, 18), (34, 17), (34, 23), (27, 23), (27, 17), (26, 18)], WHT)))
    p.rect((2, 6, 12, 41), SKY); p.poly([(2, 6), (0, 11), (0, 26), (2, 26)], SKY); p.poly([(12, 6), (14, 11), (14, 26), (12, 26)], SKY); p.poly([(3, 5), (7, 11), (11, 5)], WHT); [p.rect((7, y, 7, y + 1), NAVY) for y in range(14, 40, 5)]; p.rect((9, 15, 11, 18), NAVY); p.rect((2, 40, 12, 41), NAVY)


def dry_high(p):
    label(p, 16, ORG, lambda q: first.dryer(q, 16, RED, 3)); p.poly([(36, 3), (42, 3), (46, 9), (46, 29), (43, 29), (43, 44), (35, 44), (35, 29), (32, 29), (32, 9)], WHT); p.poly([(37, 3), (41, 3), (39, 20)], SKY); p.rect((35, 23, 43, 25), SKY); p.rect((39, 26, 40, 34), SKY); p.rect((32, 27, 34, 29), SKY); p.rect((44, 27, 46, 29), SKY)
    for x in (6, 15, 24): p.line([(x, 46), (x + 1, 43), (x, 41)], ORG, 1); p.line([(x, 6), (x + 1, 3), (x, 1)], ORG, 1)


def dry_no_heat(p):
    label(p, 31, INK, lambda q: first.dryer(q, 31, INK, 0)); p.circle(7, 11, 6, BRN); p.circle(2, 6, 2, BRN); p.circle(12, 6, 2, BRN); p.circle(7, 13, 3, YEL); p.dot(4, 9, INK); p.dot(10, 9, INK); p.rect((6, 12, 8, 13), INK); p.ell((1, 17, 13, 34), BRN); p.ell((4, 20, 10, 31), YEL); p.ell((0, 31, 6, 38), BRN); p.ell((8, 31, 14, 38), BRN); p.rect((4, 16, 10, 17), RED); snow(p, 7, 43, 3, SKY)


def drip_shade(p):
    label(p, 16, NAVY, lambda q: (first.square(q, 16, WHT), [q.rect((x, 12, x + 1, 27), INK) for x in (14, 19, 24)], q.poly([(6, 8), (13, 8), (6, 15)], INK), q.line([(6, 18), (16, 8)], INK, 1)))
    line(p, 31, 47, 4, (34, 43)); p.poly([(34, 6), (36, 6), (37, 12), (41, 12), (42, 6), (44, 6), (45, 16), (43, 22), (45, 27), (40, 33), (38, 33), (33, 27), (35, 22), (33, 16)], TEAL); p.rect((35, 21, 43, 23), YEL); [drop(p, x, y, 1, SKY) for x, y in ((35, 38), (41, 37), (38, 44), (45, 43))]


def flat_shade(p):
    label(p, 31, GRN, lambda q: (first.square(q, 31, WHT), q.rect((23, 19, 38, 21), INK), q.poly([(21, 8), (28, 8), (21, 15)], INK), q.line([(21, 18), (31, 8)], INK, 1)))
    p.rect((0, 36, 14, 38), SLATE); p.rect((1, 39, 2, 46), SLATE); p.rect((12, 39, 13, 46), SLATE); [p.rect((0, y, 14, y + 4), c) for y, c in ((31, GRN), (26, YEL), (21, GRN))]; p.chord((1, 4, 13, 28), 180, 360, PURP); p.rect((0, 15, 14, 19), ORG); p.circle(7, 4, 3, ORG); [p.rect((x, 15, x, 19), YEL) for x in range(1, 15, 3)]


def no_steam(p):
    label(p, 16, PURP, lambda q: (first.iron(q, 16, PURP, 1),)); [p.line([(x, 42), (x + 1, 39), (x, 36)], SKY, 1) for x in (9, 15, 21)]; cross(p, 6, 34, 25, 40, 2)
    p.rect((33, 5, 45, 23), YEL); p.rect((33, 5, 45, 7), BRN); [p.rect((x, 8, x, 23), ORG) for x in range(34, 46, 3)]; p.rect((34, 26, 44, 44), PINK); p.rect((34, 26, 44, 28), PURP); [p.circle(x, y, 1, WHT) for x, y in ((37, 32), (41, 35), (37, 39), (42, 42))]


def steam_iron(p):
    label(p, 31, TEAL, lambda q: first.iron(q, 31, TEAL, 2)); [p.line([(x, 41), (x + 1, 38), (x, 36)], SKY, 2) for x in (22, 30, 38)]; p.rect((2, 4, 12, 44), TEAL); p.rect((2, 4, 12, 6), BRN); p.rect((6, 3, 8, 7), YEL); p.rect((7, 14, 7, 44), BG); p.rect((4, 10, 4, 42), WHT); p.rect((10, 10, 10, 42), WHT)


def do_not_wring(p):
    label(p, 16, ORG); p.poly([(3, 20), (10, 21), (14, 24), (17, 24), (21, 21), (28, 20), (28, 29), (21, 28), (17, 26), (14, 26), (10, 28), (3, 29)], YEL); [p.line([(x, 20), (x + 3, 28)], ORG, 1) for x in (6, 10, 18, 23)]; [drop(p, x, 34, 1, SKY) for x in (12, 16, 20)]; cross(p, 5, 13, 26, 35, 3)
    first.sweater(p, 32, 4, GRN, WHT); first.sweater(p, 32, 26, RED, YEL)


def no_wet_clean(p):
    label(p, 31, RED, lambda q: (first.ringed(q, 31, SKY), [drop(q, x, 19, 2, WHT) for x in (26, 34)], first.cross(q, 31)))
    p.rect((2, 6, 12, 34), BRN); p.poly([(2, 6), (0, 11), (0, 30), (2, 30)], BRN); p.poly([(12, 6), (14, 11), (14, 30), (12, 30)], BRN); p.poly([(3, 5), (7, 14), (11, 5)], WHT); p.rect((7, 13, 7, 34), YEL); p.rect((3, 22, 5, 23), INK); p.rect((9, 22, 11, 23), INK); p.rect((2, 33, 12, 34), INK); p.rrect((1, 38, 13, 44), 2, BRN); p.rect((1, 43, 13, 44), INK)


def gentle_clean(p):
    label(p, 16, PURP, lambda q: (first.ringed(q, 16, PINK), first.hanger(q, 8, 12, WHT), q.line([(9, 20), (21, 20)], WHT, 1))); p.rect((8, 36, 22, 37), INK)
    line(p, 31, 47, 3); p.rect((36, 5, 37, 10), NAVY); p.rect((41, 5, 42, 10), NAVY); p.rect((35, 10, 43, 19), NAVY); p.poly([(35, 19), (43, 19), (47, 45), (31, 45)], NAVY); p.rect((35, 19, 43, 20), YEL); p.sparks(((36, 29), (42, 34), (37, 40), (39, 14)), YEL)


def inside_out(p):
    label(p, 31, BLUE); first.tee(p, 23, 15, SKY, BLUE); [p.rect((x, 20, x, 32), WHT) for x in (27, 33)]; p.arc((19, 11, 41, 37), 200, 340, ORG, 2); p.poly([(41, 15), (37, 21), (43, 22)], ORG); p.rect((29, 18, 31, 19), RED)
    p.rect((1, 5, 13, 41), BLUE); p.rect((1, 5, 13, 8), SLATE); p.rect((7, 15, 7, 41), BG); [p.rect((x, 9, x, 41), ORG) for x in (3, 11)]; p.rect((4, 11, 6, 14), SKY); p.rect((8, 11, 10, 14), SKY)


def like_colours(p):
    label(p, 16, GRN, lambda q: first.tub(q, 16, SKY)); [p.rrect((x, 19, x + 5, 27), 1, c) for x, c in ((7, RED), (13, ORG), (19, PINK))]
    for i, (c, d) in enumerate(((RED, WHT), (ORG, WHT), (PINK, WHT))): p.rrect((32, 3 + i * 15, 46, 14 + i * 15), 2, c); p.rect((36, 3 + i * 15, 42, 5 + i * 15), d); p.rect((34, 9 + i * 15, 44, 9 + i * 15), d)


def laundry_bag(p):
    label(p, 31, TEAL, lambda q: first.tub(q, 31, SKY)); p.rrect((23, 20, 37, 29), 2, WHT); [p.line([(x, 20), (x + 4, 29)], TEAL, 1) for x in (24, 28, 32)]; p.rect((23, 20, 37, 21), ORG)
    p.rect((0, 6, 14, 42), WHT); [p.line([(0, y), (14, y + 10)], SKY, 1) for y in range(6, 33, 5)]; [p.line([(14, y), (0, y + 10)], SKY, 1) for y in range(6, 33, 5)]; p.rect((0, 6, 14, 8), ORG); p.rect((10, 4, 13, 10), YEL); p.circle(5, 24, 3, PINK); p.circle(10, 31, 3, PURP)


def do_not_soak(p):
    label(p, 16, NAVY, lambda q: (first.tub(q, 16, SKY), q.circle(15, 17, 6, WHT), q.ring((9, 11, 21, 23), INK, 1), q.line([(15, 13), (15, 17), (18, 19)], INK, 1), first.cross(q, 16)))
    p.rect((34, 4, 38, 24), ORG); p.rrect((34, 19, 44, 25), 2, ORG); p.rect((34, 4, 38, 6), WHT); p.rect((34, 9, 38, 10), WHT); p.rect((34, 27, 38, 43), PURP); p.rrect((34, 38, 44, 44), 2, PURP); p.rect((34, 27, 38, 29), YEL); p.rect((34, 32, 38, 33), YEL)


def out_of_sun(p):
    label(p, 31, YEL, lambda q: first.square(q, 31, WHT)); sun(p, 30, 24, 5, ORG, YEL, 8, 3); cross(p, 21, 15, 39, 32, 3); p.chord((0, 4, 14, 20), 180, 360, RED); [p.poly([(7, 4), (x, 12), (x + 2, 12)], WHT) for x in (3, 9)]; p.rect((7, 12, 7, 22), BRN)
    p.rect((1, 23, 13, 23), SLATE); p.rect((2, 24, 12, 38), BLUE); p.rect((2, 27, 12, 28), WHT); p.rect((2, 33, 12, 34), WHT); p.rect((0, 42, 14, 46), GRN)


def press_cloth(p):
    label(p, 16, SKY, lambda q: first.iron(q, 16, BLUE, 2)); p.rect((3, 32, 28, 34), WHT); p.rect((3, 32, 28, 36), YEL); [p.rect((x, 32, x + 1, 36), ORG) for x in range(4, 28, 4)]; p.rect((3, 37, 28, 38), NAVY)
    line(p, 31, 47, 3, (34, 43), RED); p.rect((33, 5, 45, 24), NAVY); [p.sparks(((x, y),), YEL) for x, y in ((36, 9), (42, 13), (36, 18), (42, 22))]; p.rect((33, 29, 45, 44), YEL); [p.rect((x, 29, x + 1, 44), ORG) for x in (35, 39, 43)]


def reshape(p):
    label(p, 31, PURP); first.sweater(p, 23, 16, PURP, WHT); [p.poly(t, ORG) for t in ([(21, 20), (21, 28), (17, 24)], [(39, 20), (39, 28), (43, 24)])]; p.poly([(26, 14), (34, 14), (30, 11)], ORG); p.poly([(26, 36), (34, 36), (30, 38)], ORG)
    first.sweater(p, 0, 4, TEAL, YEL); first.sweater(p, 0, 26, PINK, WHT)


def wool_wash(p):
    label(p, 16, RED, lambda q: first.tub(q, 16, SKY)); p.circle(15, 24, 5, RED); p.arc((11, 20, 20, 29), 120, 300, WHT, 1); p.line([(12, 22), (18, 27)], WHT, 1); p.line([(13, 27), (19, 22)], PINK, 1)
    for x, y in ((36, 8), (42, 8), (35, 13), (43, 13), (39, 15), (39, 7)): p.circle(x, y, 4, WHT)
    p.ell((36, 9, 42, 17), INK); p.dot(38, 12, WHT); p.dot(40, 12, WHT); p.rect((35, 19, 36, 24), INK); p.rect((42, 19, 43, 24), INK); first.sweater(p, 32, 27, ORG, WHT)


def half_load(p):
    label(p, 31, SLATE); p.rect((18, 11, 42, 37), GREY); p.rect((18, 11, 42, 14), SLATE); p.circle(22, 12, 1, YEL); p.circle(30, 26, 10, INK); p.circle(30, 26, 8, SKY); p.chord((22, 18, 38, 34), 0, 180, ORG); p.rect((25, 26, 28, 29), RED); p.rect((32, 26, 35, 28), YEL)
    p.poly([(0, 20), (14, 20), (12, 42), (2, 42)], YEL); [p.line([(1, y), (13, y)], BRN, 1) for y in (24, 29, 34, 39)]; p.rect((0, 19, 14, 21), BRN); p.ell((1, 12, 8, 20), RED); p.ell((6, 10, 13, 20), BLUE); p.rect((0, 19, 14, 21), BRN)


def slow_spin(p):
    label(p, 16, TEAL); p.circle(15, 24, 12, TEAL); p.circle(15, 24, 10, WHT)
    for k in range(40): p.line([at(15, 24, k * 20, k * .24), at(15, 24, k * 20 + 20, (k + 1) * .24)], BLUE, 1)
    p.chord((32, 8, 46, 26), 180, 360, GRN); p.rect((32, 17, 46, 19), GRN); p.circle(36, 13, 2, ORG); p.circle(42, 13, 2, ORG); p.circle(46, 17, 2, YEL); p.rect((33, 20, 35, 22), YEL); p.rect((42, 20, 44, 22), YEL); p.rect((33, 27, 45, 43), RED); p.rect((33, 27, 45, 29), YEL); p.rect((38, 30, 40, 43), BG)   # slow as a tortoise


def close_zips(p):
    label(p, 31, ORG); p.rect((20, 12, 29, 36), ORG); p.rect((31, 12, 40, 36), ORG); p.rect((30, 11, 30, 37), INK)
    for y in range(12, 37, 3): p.rect((28, y, 29, y), YEL); p.rect((31, y + 1, 32, y + 1), YEL)
    p.rrect((27, 14, 33, 18), 1, SLATE); p.rect((29, 18, 31, 24), SLATE); p.rect((1, 5, 13, 41), GRN); [p.rect((1, y, 13, y), TEAL) for y in (11, 17, 23, 29, 35)]; p.rect((7, 5, 7, 41), YEL); p.rect((4, 3, 10, 5), TEAL); p.rect((6, 7, 8, 11), INK)


BG = first.BG
BACK = {k[len(P):]: BG for k in NAMES}

if __name__ == '__main__': run(NAMES, BACK, globals(), 'laundry-symbols', P)

"""Draws the Street theme's levels (LevelSources/street), one pixel per cube.

Twenty-four things that stand on a street, each on a 48 x 48 board: a pedestrian light, a bench, a street lamp, a fire
hydrant, a manhole cover, a newsstand, a parking meter, a shelter for the street's cats, a signpost and the like.

All of them are this project's own: drawn from simple shapes only (no outside artwork, no brand, logo or real street's
name); the levels are played by measured difficulty, not in this order.

Colours too close together merge into one when a picture is made into a level, so the script stops if any two colours
of a picture are nearer than MIN_DISTANCE (RGB). The drawing tools are the Mother's Day theme's (draw_mothers_day.py).

    python3 Tools/level-art/draw_street.py LevelSources/street

Needs Pillow.
"""
import os, sys

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from draw_mothers_day import Pic, HEART, CREAM, close_pairs
from draw_birthday import (RED, DRED, PINK, GOLD, YEL, GRN, DGRN, LGRN, MINT, BRN, DBRN, TAN, SKY, BLUE, NAVY, LBLUE, PURP,
                           LPURP, TEAL, GREY, DGREY, LGREY, INK, WHT, ORG)

NAMES = {'pedestrian-light': 'Pedestrian Light', 'bench': 'Bench', 'street-lamp': 'Street Lamp', 'recycling-bin': 'Recycling Bin',
         'fire-hydrant': 'Fire Hydrant', 'manhole-cover': 'Manhole Cover', 'vending-machine': 'Vending Machine', 'newsstand': 'Newsstand',
         'bollard': 'Bollard', 'billboard': 'Billboard', 'parking-meter': 'Parking Meter', 'street-name-sign': 'Street Name Sign',
         'utility-pole': 'Utility Pole', 'sidewalk': 'Sidewalk', 'planter-barrier': 'Planter Barrier', 'traffic-camera': 'Traffic Camera',
         'convex-mirror': 'Convex Mirror', 'street-cabinet': 'Street Cabinet', 'dog-waste-bin': 'Dog Waste Bin', 'cat-shelter': 'Cat Shelter',
         'storm-drain': 'Storm Drain', 'advertising-column': 'Advertising Column', 'grit-bin': 'Grit Bin', 'signpost': 'Signpost'}
ORDER = list(NAMES)
FONT = {'A': ('.#.', '#.#', '###', '#.#', '#.#'), 'E': ('###', '#..', '##.', '#..', '###'), 'G': ('###', '#..', '#.#', '#.#', '###'),
        'I': ('#', '#', '#', '#', '#'), 'K': ('#.#', '#.#', '##.', '#.#', '#.#'), 'M': ('#...#', '##.##', '#.#.#', '#...#', '#...#'),
        'N': ('#..#', '##.#', '#.##', '#..#', '#..#'), 'O': ('###', '#.#', '#.#', '#.#', '###'), 'P': ('###', '#.#', '###', '#..', '#..'),
        'R': ('##.', '#.#', '##.', '#.#', '#.#'), 'S': ('###', '#..', '###', '..#', '###'), 'T': ('###', '.#.', '.#.', '.#.', '.#.'),
        'W': ('#...#', '#...#', '#.#.#', '##.##', '#...#'), ' ': ('.', '.', '.', '.', '.')}
STANDS = ('..###..', '..###..', '.......', '.#####.', '#.###.#', '#.###.#', '#.###.#', '..#.#..', '..#.#..', '..#.#..', '.##.##.')
WALKS = ('...##..', '...##..', '..##...', '.####..', '#.##.#.', '..##..#', '..###..', '.##.#..', '.#..##.', '#....#.')

ARROWS = ('........###........', '.......#####.......', '......###.###......', '.....###...###.....', '....###.....###.#..', '...###.......####..',
          '............#####..', '.#####.............', '.####..........###.', '.#####..........###', '###.#...#.......###', '###....##......####',
          '#####.############.', '.####.###########..', '.......##..........', '........#..........')   # three, one after another


def text(p, x, y, s, c, k=1):
    for ch in s: p.big(x, y, FONT[ch], c, k); x += (len(FONT[ch][0]) + 1) * k


def ground(p, y, slab=LGREY, joint=GREY):                                  # the pavement from y down, and its joints
    p.rect((0, y, 47, 47), slab); p.rect((0, y, 47, y), joint)
    for yy in range(y + 5, 48, 5): p.rect((0, yy, 47, yy), joint)
    for i, yy in enumerate(range(y, 48, 5)):
        for x in range(5 + i % 2 * 6, 48, 12): p.rect((x, yy, x, yy + 5), joint)


def skyline(p, y, c, lit=None, tops=((0, 14), (9, 8), (17, 17), (27, 11), (36, 19), (43, 13))):   # houses in a row, down to y
    for i, (x, h) in enumerate(tops):
        x1 = tops[i + 1][0] - 1 if i + 1 < len(tops) else 47
        p.rect((x, y - h, x1, y), c)
        if lit:
            for yy in range(y - h + 2, y - 2, 4):
                for xx in range(x + 1, x1 - 1, 3): p.rect((xx, yy, xx, yy + 1), lit)


def bricks(p, y0, y1, joint, step=8):                                      # joints of a brick wall over the background
    for i, y in enumerate(range(y0, y1 + 1, 4)):
        p.rect((0, y, 47, y), joint)
        for x in range(3 + i % 2 * (step // 2), 48, step): p.rect((x, y, x, min(y + 4, y1)), joint)


def pedestrian_light(p):
    skyline(p, 40, LBLUE); ground(p, 41)
    p.rect((22, 34, 25, 47), DGREY); p.rect((19, 45, 28, 47), DGREY)
    p.rrect((11, 1, 36, 35), 3, INK)
    p.circle(24, 10, 7, DRED); p.circle(24, 26, 7, DGRN)
    p.big(21, 5, STANDS, RED, 1); p.big(21, 21, WALKS, WHT, 1)
    p.rect((14, 1, 33, 2), DGREY); p.rect((14, 17, 33, 18), DGREY)          # the hoods
    p.rect((20, 38, 27, 43), YEL); p.rect((23, 40, 24, 41), RED)            # the button


def bench(p):
    p.rect((0, 32, 47, 47), LGRN); p.rect((0, 38, 47, 47), TAN)
    p.rect((36, 12, 40, 34), DBRN); p.circle(38, 8, 9, GRN); p.circle(30, 11, 5, GRN); p.circle(45, 13, 5, GRN); p.circle(40, 5, 2, LGRN); p.circle(33, 9, 1, LGRN)   # a tree
    for y in (18, 23, 28): p.rrect((3, y, 44, y + 3), 1, BRN); p.rect((4, y, 43, y), ORG)   # the back
    p.poly([(5, 33), (42, 33), (45, 37), (2, 37)], BRN); p.rect((2, 37, 45, 38), DBRN); p.rect((5, 33, 42, 33), ORG); p.rect((4, 35, 43, 35), ORG)
    for x in (7, 38): p.rect((x, 16, x + 2, 45), INK); p.rect((x - 3, 44, x + 5, 45), INK)
    for x in (2, 43): p.rect((x, 28, x + 2, 29), INK); p.rect((x + 1, 29, x + 1, 36), INK)
    p.ell((16, 11, 25, 17), GREY); p.circle(24, 10, 2, DGREY); p.dot(25, 10, WHT); p.poly([(17, 14), (11, 12), (13, 16)], DGREY); p.rect((27, 10, 27, 10), ORG); p.rect((20, 17, 20, 18), RED); p.rect((22, 17, 22, 18), RED)   # a pigeon
    p.circle(8, 6, 3, YEL)


def street_lamp(p):
    p.dots([(4, 5), (10, 11), (40, 4), (44, 12), (35, 9), (6, 17)], WHT)
    skyline(p, 40, PURP, YEL, ((0, 16), (10, 10), (18, 0), (30, 13), (39, 19))); ground(p, 40, GREY, DGREY)
    p.circle(24, 14, 13, GOLD); p.circle(24, 14, 10, YEL)                  # the light round it
    p.rect((22, 21, 25, 42), INK); p.rect((20, 27, 27, 28), INK); p.rect((20, 38, 27, 41), INK); p.rect((18, 42, 29, 44), INK)
    p.poly([(17, 9), (30, 9), (27, 20), (20, 20)], WHT); p.poly([(15, 9), (32, 9), (27, 4), (20, 4)], INK); p.rect((23, 1, 24, 4), INK); p.rect((19, 20, 28, 21), INK)
    p.line([(17, 9), (20, 20)], INK); p.line([(30, 9), (27, 20)], INK); p.rect((23, 9, 24, 20), INK); p.rect((23, 13, 24, 17), ORG)
    p.line([(16, 27), (20, 27)], INK, 2); p.line([(27, 27), (31, 27)], INK, 2)
    p.ell((14, 44, 33, 46), YEL); p.rect((18, 42, 29, 44), INK)


def bank(p, x, y, r, c, hole):                                             # a bottle bank: a dome on a round drum, its foot at y
    p.chord((x - r, y - 2 * r - r // 2, x + r, y - r // 2 + 1), 180, 360, c); p.rect((x - r, y - r - r // 2, x + r, y), c)
    p.rect((x - 2, y - 2 * r - r // 2 - 3, x + 2, y - 2 * r - r // 2 + 1), INK)
    p.circle(x, y - r - r // 2 - 2, 3 if r > 9 else 2, hole)


def recycling_bin(p):
    skyline(p, 36, LBLUE); ground(p, 37)
    bank(p, 9, 38, 8, BLUE, INK); bank(p, 39, 38, 8, YEL, INK)
    p.rect((4, 31, 14, 35), WHT); p.rect((34, 31, 44, 35), WHT); p.rect((5, 32, 13, 32), SKY); p.rect((5, 34, 10, 34), SKY); p.rect((37, 32, 41, 34), ORG)
    bank(p, 24, 44, 13, GRN, INK); p.rect((11, 43, 37, 45), DGRN); p.rect((11, 24, 37, 25), DGRN)
    p.big(15, 26, ARROWS, WHT, 1)
    p.poly([(30, 11), (35, 6), (38, 9), (33, 14)], TEAL); p.line([(37, 6), (41, 2)], TEAL, 2); p.rect((40, 1, 42, 2), ORG)   # a bottle on its way in


def fire_hydrant(p):
    bricks(p, 0, 32, DRED); ground(p, 33)
    p.ell((3, 41, 45, 47), SKY)                                            # a puddle
    p.rrect((15, 14, 32, 41), 1, RED); p.chord((14, 3, 33, 22), 180, 360, RED); p.rect((12, 12, 35, 15), YEL); p.rect((21, 1, 26, 4), YEL)
    p.rect((8, 20, 14, 27), RED); p.rect((33, 20, 39, 27), RED); p.rect((6, 19, 8, 28), YEL); p.rect((39, 19, 41, 28), YEL)
    p.circle(24, 25, 6, YEL); p.circle(24, 25, 4, GOLD); p.rect((23, 24, 24, 25), INK)
    p.rect((17, 16, 18, 34), PINK); p.rect((13, 36, 34, 38), YEL); p.rect((11, 41, 36, 44), INK); p.rect((18, 7, 19, 10), PINK)
    for x in (14, 20, 26, 32): p.rect((x, 42, x + 1, 43), LGREY)


def manhole_cover(p):
    for x, y in ((3, 4), (12, 2), (41, 3), (45, 11), (2, 40), (6, 45), (43, 44), (36, 46), (1, 14), (46, 36)): p.rect((x, y, x + 1, y), DGREY)
    p.rect((0, 20, 47, 27), YEL)                                           # the lane's line, cut by the cover
    p.circle(24, 24, 22, DGREY); p.circle(24, 24, 20, LGREY); p.circle(24, 24, 18, INK)
    for r, c in ((16, BRN), (14, INK)): p.circle(24, 24, r, c)
    p.circle(24, 24, 13, DGREY)
    for y in range(13, 37, 4):
        for x in range(13, 37, 4):
            if (x + 1 - 24) ** 2 + (y + 1 - 24) ** 2 < 125: p.rect((x, y, x + 1, y + 1), LGREY)
    p.circle(24, 24, 6, INK); p.circle(24, 24, 5, TEAL)
    for x, y in ((23, 6), (23, 41), (6, 23), (41, 23)): p.rect((x, y, x + 1, y + 1), GOLD)
    p.line([(20, 23), (22, 22), (24, 24), (26, 22), (28, 23)], WHT); p.line([(20, 26), (22, 25), (24, 27), (26, 25), (28, 26)], WHT)
    p.rect((41, 38, 42, 43), GRN); p.circle(42, 37, 2, ORG)                # something grows at its edge


def vending_machine(p):
    ground(p, 41)
    p.rrect((7, 2, 41, 45), 2, RED); p.rect((7, 42, 41, 45), DRED); p.rect((9, 4, 39, 8), WHT); p.poly([(12, 8), (15, 4), (18, 8), (21, 4), (24, 8), (27, 4), (30, 8), (33, 4), (36, 8)], RED)
    p.rect((10, 11, 30, 34), NAVY)
    for y, c in ((12, ORG), (20, GRN), (28, YEL)):                         # a drink to a shelf
        for x in (12, 17, 22, 27): p.rect((x, y, x + 1, y + 1), c); p.rect((x - 1, y + 2, x + 2, y + 5), c)
        p.rect((10, y + 6, 30, y + 6), LGREY)
    p.rect((33, 12, 38, 15), GRN); p.rect((33, 17, 38, 26), LGREY)
    for y in (18, 21, 24):
        for x in (34, 37): p.rect((x, y, x, y + 1), INK)
    p.rect((34, 29, 37, 30), INK); p.rect((35, 32, 36, 34), YEL)
    p.rect((11, 37, 29, 41), INK); p.rect((17, 39, 23, 41), ORG)           # one is out


def newsstand(p):
    skyline(p, 38, LPURP); ground(p, 39)
    p.rect((5, 14, 42, 44), DGRN); p.rect((8, 16, 39, 30), CREAM)
    p.circle(24, 21, 4, TAN); p.chord((19, 15, 29, 25), 180, 360, DBRN); p.rect((18, 26, 30, 30), BLUE); p.dots([(22, 21), (26, 21)], INK); p.rect((23, 23, 25, 23), RED)   # the seller
    for i, x in enumerate((9, 13, 32, 36)): p.rect((x, 18, x + 2, 22), (RED, YEL, ORG, SKY)[i]); p.rect((x, 24, x + 2, 28), (YEL, SKY, RED, ORG)[i])
    p.rect((3, 31, 44, 33), GRN)
    for x in range(6, 40, 9): p.rect((x, 35, x + 7, 42), WHT); p.rect((x + 1, 36, x + 6, 37), INK); p.rect((x + 1, 39, x + 3, 41), SKY); p.rect((x + 5, 39, x + 6, 39), GREY); p.rect((x + 5, 41, x + 6, 41), GREY)
    for i, x in enumerate(range(2, 46, 5)): p.poly([(x + 2, 8), (x + 5, 8), (x + 4, 15), (x, 15)] if x < 24 else [(x, 8), (x + 3, 8), (x + 4, 15), (x, 15)], RED if i % 2 == 0 else WHT); p.ell((x, 13, x + 4, 17), RED if i % 2 == 0 else WHT)
    p.rect((9, 1, 38, 8), DGRN); text(p, 16, 2, 'NEWS', YEL)


def bollard(p):
    p.rect((0, 20, 47, 30), DGREY); p.rect((3, 25, 12, 26), WHT); p.rect((21, 25, 30, 26), WHT); p.rect((39, 25, 47, 26), WHT)
    skyline(p, 19, LBLUE, None, ((0, 9), (12, 14), (22, 7), (34, 12))); p.rect((0, 30, 47, 47), LGREY); p.rect((0, 30, 47, 32), GREY)
    for x in range(-20, 80, 14): p.line([(24 + (x - 24) // 2, 33), (x, 47)], GREY)
    p.line([(0, 22), (4, 25), (9, 22)], GOLD, 2); p.line([(9, 22), (17, 29), (24, 18)], GOLD, 2); p.line([(24, 18), (32, 29), (39, 22)], GOLD, 2); p.line([(39, 22), (44, 26), (47, 24)], GOLD, 2)   # a chain
    for x, w, top, y in ((9, 3, 14, 40), (39, 3, 14, 40), (24, 6, 6, 45)):
        p.rect((x - w, top, x + w, y), NAVY); p.chord((x - w, top - w, x + w, top + w), 180, 360, NAVY); p.rect((x - w - 1, y - 2, x + w + 1, y), INK); p.rect((x - w - 1, top + 1, x + w + 1, top + 2), INK)
        p.rect((x - w, top + 6, x + w, top + 8 + w // 4), RED); p.rect((x - w, top + 9 + w // 4, x + w, top + 11 + w // 2), WHT)
    p.rect((20, 24, 21, 40), BLUE)


def billboard(p):
    skyline(p, 47, TEAL, YEL, ((0, 12), (9, 7), (16, 10), (27, 6), (34, 14), (42, 9)))
    p.rect((13, 34, 15, 47), DGREY); p.rect((32, 34, 34, 47), DGREY); p.line([(15, 45), (32, 36)], DGREY)
    p.rect((2, 3, 45, 34), DGREY); p.rect((4, 5, 43, 32), PINK)
    p.poly([(4, 32), (4, 24), (43, 12), (43, 32)], PURP)
    p.poly([(9, 17), (21, 17), (15, 31)], TAN); p.line([(11, 18), (17, 26)], BRN); p.line([(19, 18), (13, 26)], BRN); p.circle(15, 13, 6, WHT); p.chord((9, 7, 21, 19), 180, 360, RED); p.rect((9, 13, 21, 14), RED); p.rect((12, 15, 13, 17), RED); p.circle(15, 6, 1, YEL)   # an ice cream
    p.big(25, 8, HEART, WHT, 2)
    p.rect((26, 23, 40, 24), YEL); p.rect((26, 27, 36, 28), YEL)
    for x in (9, 23, 37): p.rect((x, 35, x + 1, 37), INK); p.rect((x - 1, 35, x + 2, 35), YEL)   # the lamps under it


def parking_meter(p):
    skyline(p, 33, LBLUE, None, ((0, 12), (14, 17), (30, 9))); p.rect((0, 34, 47, 39), DGREY); p.rect((0, 40, 47, 47), LGREY); p.rect((0, 40, 47, 41), WHT)
    p.poly([(26, 26), (31, 18), (47, 18), (47, 26)], RED); p.rect((23, 26, 47, 35), RED); p.poly([(30, 25), (33, 20), (47, 20), (47, 25)], SKY); p.circle(33, 36, 4, INK); p.circle(33, 36, 1, LGREY); p.rect((23, 28, 25, 30), YEL)   # a car waits
    p.rect((17, 30, 20, 47), INK); p.rect((14, 45, 23, 47), INK)
    p.rrect((7, 9, 30, 30), 3, GREY); p.chord((7, 1, 30, 24), 180, 360, WHT); p.rect((9, 12, 28, 13), DGREY)   # no rim around the glass: it would shut the white in
    for x, y in ((11, 10), (13, 6), (18, 4), (24, 6), (26, 10)): p.rect((x, y, x, y + 1), INK)
    p.line([(19, 12), (24, 7)], RED, 2)
    p.rect((10, 16, 18, 27), BLUE); p.big(12, 19, FONT['P'], WHT, 1); p.rect((21, 16, 27, 20), INK); p.rect((23, 18, 25, 18), GOLD); p.circle(24, 25, 2, GOLD)


def street_name_sign(p):
    p.circle(3, 42, 9, GRN); p.circle(13, 45, 7, GRN); p.circle(44, 41, 10, GRN); p.circle(34, 46, 6, GRN); p.circle(43, 38, 3, LGRN); p.circle(5, 39, 2, LGRN)
    p.rect((0, 6, 10, 10), WHT); p.ell((32, 2, 45, 7), WHT)
    p.rect((22, 6, 25, 47), DGREY); p.circle(24, 4, 3, GOLD)
    p.rrect((3, 11, 44, 21), 1, WHT); p.rrect((4, 12, 43, 20), 1, BLUE); text(p, 8, 14, 'MAIN ST', WHT)
    p.poly([(9, 24), (39, 24), (44, 29), (39, 34), (9, 34)], WHT); p.poly([(10, 25), (38, 25), (42, 29), (38, 33), (10, 33)], RED); text(p, 13, 27, 'PARK', WHT)
    p.rect((34, 28, 38, 29), WHT); p.dots([(36, 26), (37, 27), (37, 30), (36, 31)], WHT)
    p.rect((21, 22, 26, 23), INK); p.rect((21, 35, 26, 36), INK)
    p.big(15, 38, ('..#..', '.###.', '..#..'), PINK, 1); p.big(40, 43, ('.#.', '###', '.#.'), PINK, 1)


def utility_pole(p):
    p.rect((0, 41, 47, 47), GRN); skyline(p, 41, PURP, None, ((0, 7), (8, 11), (14, 5), (20, 0), (30, 9), (38, 6)))
    for y0, y1 in ((8, 12), (19, 23)):
        for dx in (0, 5): p.line([(0, y0 + dx - 3), (8, y1 + dx - 5)], INK); p.line([(40, y1 + dx - 5), (47, y0 + dx - 4)], INK)
    p.rect((21, 2, 26, 47), BRN); p.rect((21, 2, 22, 47), DBRN)
    for y in (9, 20):
        p.rect((5, y, 42, y + 2), DBRN)
        for x in (7, 13, 33, 39): p.rect((x, y - 4, x + 2, y - 1), TEAL); p.rect((x, y - 2, x + 2, y - 2), WHT)
        p.line([(12, y + 3), (20, y + 8)], DBRN); p.line([(35, y + 3), (27, y + 8)], DBRN)
    p.rrect((29, 25, 38, 37), 2, GREY); p.rect((29, 28, 38, 28), LGREY); p.rect((31, 23, 32, 25), TEAL); p.rect((35, 23, 36, 25), TEAL); p.big(32, 31, ('..#', '.#.', '###', '.#.', '#..'), YEL, 1); p.rect((27, 30, 28, 31), DGREY)   # the transformer
    for x, d in ((17, 1), (30, -1)): p.ell((x - 1, 4, x + 2, 8), INK); p.rect((x, 2, x + 1, 4), INK); p.dot(x + (d > 0), 3, YEL)   # two starlings on the arm
    for y in (30, 34, 38, 42): p.rect((19 if y % 8 else 26, y, 21 if y % 8 else 28, y), LGREY)


def sidewalk(p):
    p.ell((30, 3, 41, 7), WHT); p.circle(44, 4, 4, YEL)
    p.poly([(0, 47), (0, 0), (20, 14), (20, 18), (4, 47)], ORG); p.poly([(0, 18), (0, 6), (7, 10), (7, 18)], LBLUE); p.poly([(10, 18), (10, 12), (14, 14), (14, 18)], LBLUE); p.poly([(0, 47), (0, 25), (6, 23), (6, 36)], DBRN); p.poly([(10, 29), (10, 22), (13, 21), (13, 24)], DBRN)   # shops along it
    p.poly([(0, 24), (0, 19), (17, 17), (17, 19)], RED)
    p.rect((20, 14, 47, 19), GRN); p.circle(27, 12, 3, GRN); p.circle(34, 13, 3, GRN); p.circle(42, 12, 4, GRN)
    p.poly([(28, 19), (47, 19), (47, 47), (36, 47)], DGREY); p.poly([(44, 26), (45, 26), (47, 34), (47, 38)], YEL)
    p.poly([(20, 18), (26, 18), (34, 47), (3, 47)], LGREY); p.poly([(26, 18), (28, 18), (38, 47), (34, 47)], WHT)
    for t in (21, 25, 30, 37, 45): p.line([(20 - round((t - 18) * 17 / 29), t), (26 + round((t - 18) * 8 / 29), t)], GREY)
    p.line([(22, 18), (13, 47)], GREY); p.line([(24, 18), (24, 47)], GREY)
    p.rect((17, 27, 20, 32), BLUE); p.circle(19, 24, 2, TAN); p.rect((17, 33, 18, 37), INK); p.rect((20, 33, 21, 37), INK); p.rect((17, 22, 20, 22), DBRN); p.rect((21, 28, 21, 31), BLUE)   # someone on a walk
    p.poly([(29, 40), (33, 38), (32, 42)], ORG); p.poly([(9, 41), (12, 39), (12, 43)], ORG)


def planter_barrier(p):
    skyline(p, 26, LPURP, WHT, ((0, 16), (11, 21), (22, 13), (35, 18))); p.rect((0, 27, 47, 47), DGREY); p.rect((0, 44, 47, 45), YEL)
    for x0, x1, y0, y1 in ((0, 13, 24, 36), (34, 47, 24, 36), (9, 38, 27, 42)):
        big = x1 - x0 > 20
        for i, x in enumerate(range(x0 + 2, x1 - 1, 5)):
            h = y0 - (9 if big else 6) - i % 2 * 3
            p.line([(x, y0), (x, h)], GRN, 2); p.circle(x, h, 2, (RED, YEL, WHT)[i % 3]); p.dot(x, h, ORG)
        for x in range(x0 + 1, x1, 3): p.circle(x, y0 - 1, 2, GRN)
        p.rect((x0, y0, x1, y1), LGREY); p.rect((x0, y0, x1, y0 + 1), WHT); p.rect((x0, y1 - 1, x1, y1), GREY)
        p.rect((x0, y0 + 5, x1, y0 + 8), WHT)
        for x in range(x0, x1 + 1, 6): p.poly([(x, y0 + 8), (x + 2, y0 + 5), (min(x1, x + 4), y0 + 5), (min(x1, x + 2), y0 + 8)], RED)
    for x in (9, 38): p.rect((x, 27, x, 42), GREY)


def traffic_camera(p):
    p.ell((2, 5, 14, 10), WHT); p.ell((6, 3, 12, 9), WHT); p.rect((0, 38, 47, 47), DGREY); p.rect((0, 36, 47, 38), LGRN)
    for x in (2, 16, 30): p.rect((x, 45, x + 7, 45), WHT)
    p.rect((40, 0, 44, 41), GREY); p.rect((38, 40, 46, 43), INK); p.line([(40, 6), (28, 6)], GREY, 3); p.rect((26, 5, 29, 11), INK)   # the pole and its arm
    p.poly([(10, 14), (37, 10), (40, 22), (13, 27)], WHT); p.poly([(8, 13), (38, 8), (39, 11), (9, 16)], ORG); p.poly([(13, 27), (40, 22), (39, 20), (12, 25)], LGREY)   # the housing under its roof
    p.circle(12, 21, 6, INK); p.circle(12, 21, 4, BLUE); p.rect((10, 19, 11, 20), WHT); p.rect((33, 14, 35, 16), RED); p.rect((22, 17, 30, 18), LGREY)
    p.poly([(6, 24), (0, 27), (0, 33), (7, 27)], YEL)                      # its flash
    p.rrect((6, 35, 30, 42), 2, RED); p.poly([(10, 35), (14, 30), (23, 30), (27, 35)], RED); p.rect((14, 31, 17, 34), SKY); p.rect((19, 31, 22, 34), SKY); p.circle(12, 42, 2, INK); p.circle(25, 42, 2, INK); p.rect((6, 37, 7, 38), YEL)


def convex_mirror(p):
    bricks(p, 0, 40, BRN); p.rect((0, 41, 47, 47), LGREY); p.rect((0, 41, 47, 41), GREY)
    p.rect((22, 36, 25, 47), DGREY); p.rect((19, 45, 28, 47), DGREY)
    p.circle(24, 20, 19, ORG); p.circle(24, 20, 16, INK); p.circle(24, 20, 15, SKY)
    p.chord((9, 5, 39, 35), 10, 170, GRN); p.poly([(24, 20), (15, 32), (20, 35), (29, 35), (33, 32), (26, 20)], GREY)   # the street, bent
    p.line([(24, 22), (24, 25)], WHT); p.line([(24, 28), (24, 32)], WHT, 2)
    p.poly([(10, 23), (10, 15), (15, 12), (19, 16), (19, 23)], RED); p.rect((13, 17, 15, 19), YEL); p.poly([(29, 22), (29, 14), (33, 11), (38, 16), (37, 23)], TAN); p.rect((32, 16, 34, 18), YEL)
    p.rrect((26, 25, 34, 30), 1, BLUE); p.rect((28, 23, 32, 25), BLUE); p.rect((28, 26, 32, 26), WHT); p.rect((26, 28, 26, 28), YEL); p.rect((34, 28, 34, 28), YEL)
    p.line([(13, 13), (17, 8)], WHT, 2)
    p.rect((17, 1, 30, 2), ORG)


def street_cabinet(p):
    bricks(p, 0, 36, DRED); ground(p, 37)
    p.rect((6, 8, 41, 41), GRN); p.poly([(4, 9), (7, 6), (40, 6), (43, 9)], DGRN); p.rect((4, 9, 43, 10), DGRN); p.rect((6, 41, 41, 44), DGREY)
    p.rect((23, 10, 24, 41), DGRN); p.rect((26, 24, 27, 29), INK); p.rect((20, 24, 21, 29), INK)
    for x in (9, 27):
        for y in (12, 14, 16): p.rect((x, y, x + 10, y), DGRN)
    p.poly([(14, 19), (20, 31), (8, 31)], YEL); p.big(12, 22, ('..#.', '.##.', '####', '.##.', '.#..', '#...'), INK, 1); p.rect((8, 31, 20, 31), INK)
    p.rect((29, 20, 38, 26), WHT); p.rect((30, 21, 34, 22), BLUE); p.rect((30, 24, 37, 24), GREY)
    p.big(30, 31, HEART, PINK, 1); p.circle(13, 36, 2, SKY); p.circle(17, 37, 1, ORG)   # stickers
    p.ell((28, 2, 34, 5), GREY); p.rect((33, 1, 35, 3), GREY); p.rect((36, 2, 36, 2), YEL); p.dot(35, 1, INK); p.rect((26, 2, 28, 2), GREY)   # a sparrow

def dog_waste_bin(p):
    p.rect((0, 34, 47, 47), LGRN); p.poly([(0, 41), (47, 38), (47, 47), (0, 47)], TAN)
    p.circle(6, 26, 8, DGRN); p.circle(16, 29, 6, DGRN)
    p.rect((29, 30, 32, 46), DGREY); p.rect((26, 45, 35, 46), DGREY)
    p.rrect((20, 11, 41, 36), 2, GRN); p.poly([(18, 11), (22, 6), (39, 6), (43, 11)], DGRN); p.rect((18, 11, 43, 12), DGRN); p.rect((24, 14, 37, 16), INK)
    p.rect((23, 19, 38, 32), WHT); p.big(24, 21, ('........##..', '#.......###.', '#......#####', '.#########..', '..########..', '..########..', '..##...##...', '..#.....#...', '..#.....#...'), INK, 1)
    p.rect((34, 0, 41, 5), RED); p.rect((36, 2, 39, 3), WHT); p.rect((37, 6, 38, 8), WHT)   # the bags
    p.ell((2, 29, 14, 46), BRN); p.circle(10, 26, 5, BRN); p.ell((12, 26, 18, 30), TAN); p.rect((17, 26, 18, 27), INK); p.dot(11, 24, INK); p.ell((4, 22, 8, 31), DBRN); p.rect((8, 31, 14, 32), RED); p.rect((10, 40, 12, 46), BRN); p.rect((3, 45, 15, 46), DBRN); p.line([(3, 42), (0, 37)], BRN, 2)   # and its dog


def cat_shelter(p):
    p.rect((0, 36, 47, 47), LGRN); bricks(p, 0, 35, TAN)
    p.rect((5, 18, 42, 43), ORG)
    for y in (22, 26, 30, 34, 38): p.rect((5, y, 42, y), BRN)
    p.poly([(1, 19), (12, 5), (36, 5), (46, 19)], TEAL); p.rect((1, 18, 46, 19), DGREY); p.rect((7, 44, 10, 46), DBRN); p.rect((37, 44, 40, 46), DBRN); p.rect((5, 42, 42, 43), DBRN)
    p.chord((9, 21, 25, 40), 180, 360, INK); p.rect((9, 30, 25, 41), INK)
    p.circle(17, 33, 5, GREY); p.poly([(12, 32), (12, 25), (16, 29)], GREY); p.poly([(22, 32), (22, 25), (18, 29)], GREY); p.rect((11, 38, 23, 41), GREY); p.rect((14, 32, 15, 33), YEL); p.rect((19, 32, 20, 33), YEL); p.rect((16, 35, 18, 35), PINK); p.rect((12, 40, 14, 42), WHT); p.rect((20, 40, 22, 42), WHT)   # who lives here
    p.circle(34, 28, 4, YEL); p.rect((34, 24, 34, 32), BRN); p.rect((30, 28, 38, 28), BRN)
    p.big(21, 10, ('#...#', '##.##', '#####', '#.#.#', '#####', '.###.'), WHT, 1)
    p.rrect((29, 40, 36, 45), 1, RED); p.rect((29, 40, 36, 41), DBRN); p.rrect((38, 41, 45, 45), 1, BLUE); p.rect((38, 41, 45, 42), WHT)


def storm_drain(p):
    for x, y in ((3, 2), (11, 5), (20, 1), (29, 4), (38, 2), (45, 6), (6, 10), (24, 9), (42, 12)): p.line([(x, y), (x - 2, y + 3)], WHT)
    p.rect((0, 14, 47, 19), LGREY); p.rect((0, 14, 47, 14), WHT); p.rect((0, 20, 47, 24), GREY)
    for x in (7, 40): p.rect((x, 14, x, 24), DGREY)
    p.rect((0, 25, 47, 47), DGREY)
    p.poly([(0, 26), (11, 27), (11, 45), (0, 41)], BLUE); p.poly([(47, 26), (36, 27), (36, 45), (47, 41)], BLUE); p.line([(0, 31), (10, 33)], SKY); p.line([(0, 36), (10, 38)], SKY); p.line([(47, 31), (37, 33)], SKY); p.line([(47, 36), (37, 38)], SKY)
    p.rect((14, 17, 33, 23), INK)                                          # the kerb's mouth
    p.rrect((9, 26, 38, 46), 1, BRN); p.rect((11, 28, 36, 44), INK)
    for x in (14, 19, 24, 29, 33): p.rect((x, 28, x + 1, 44), BRN)
    p.rect((11, 35, 36, 36), BRN)
    p.poly([(38, 32), (47, 32), (45, 36), (40, 36)], WHT); p.poly([(41, 31), (46, 31), (43, 25)], WHT); p.line([(43, 27), (43, 31)], LGREY)   # a paper boat
    p.poly([(4, 38), (9, 35), (8, 40)], ORG); p.poly([(20, 30), (25, 28), (24, 33)], YEL); p.rect((29, 39, 32, 41), GRN)


def advertising_column(p):
    skyline(p, 38, LPURP); ground(p, 39)
    p.rect((12, 13, 35, 42), CREAM); p.ell((10, 40, 37, 46), DGREY); p.rect((12, 38, 35, 42), DGREY)
    p.rect((9, 10, 38, 13), DGRN); p.chord((11, 1, 36, 20), 180, 360, GRN); p.rect((9, 11, 38, 13), DGRN); p.rect((22, 0, 25, 2), YEL); p.rect((9, 10, 38, 10), YEL)
    p.rect((13, 15, 21, 26), RED); p.circle(17, 19, 3, YEL); p.rect((15, 24, 19, 24), WHT)
    p.rect((23, 15, 34, 23), BLUE); p.rect((28, 17, 28, 21), WHT); p.rect((28, 17, 31, 17), WHT); p.rect((31, 17, 31, 20), WHT); p.rect((26, 20, 28, 21), WHT); p.rect((30, 19, 31, 20), WHT)   # music tonight
    p.rect((13, 28, 24, 36), PURP); p.poly([(15, 34), (18, 29), (22, 34)], ORG); p.rect((15, 35, 22, 35), WHT)
    p.rect((26, 25, 34, 36), SKY); p.big(27, 27, HEART, PINK, 1); p.rect((28, 34, 32, 34), WHT)


def grit_bin(p):
    for x, y in ((3, 4), (10, 9), (18, 3), (27, 7), (36, 2), (44, 8), (6, 16), (41, 17), (23, 13)): p.rect((x, y, x + 1, y + 1), WHT)
    for x, h in ((5, 14), (43, 11)): p.poly([(x - 8, 33), (x, h), (x + 8, 33)], DGRN); p.poly([(x - 3, h + 7), (x, h), (x + 3, h + 7)], WHT)
    p.rect((0, 31, 47, 47), WHT); p.ell((-6, 40, 54, 56), LBLUE)
    p.poly([(7, 25), (40, 25), (38, 44), (9, 44)], YEL); p.poly([(5, 24), (10, 15), (37, 15), (42, 24)], GOLD); p.rect((5, 23, 42, 25), ORG)
    p.poly([(9, 17), (12, 12), (20, 13), (27, 11), (35, 13), (38, 17), (30, 16), (24, 18), (17, 16)], WHT)   # snow on its lid
    text(p, 11, 29, 'GRIT', INK, 2)
    p.rect((9, 42, 38, 44), ORG)
    p.line([(45, 14), (41, 36)], BRN, 2); p.rect((43, 12, 47, 14), RED); p.poly([(37, 35), (44, 36), (43, 46), (36, 44)], RED)   # the shovel


def signpost(p):
    p.poly([(0, 36), (10, 22), (18, 33), (30, 20), (47, 36)], TEAL); p.rect((0, 35, 47, 47), LGRN); p.poly([(18, 47), (22, 35), (27, 35), (34, 47)], TAN)
    p.circle(41, 6, 4, YEL); p.ell((2, 3, 13, 8), WHT)
    p.rect((22, 3, 26, 45), BRN); p.rect((22, 3, 23, 45), DBRN); p.poly([(21, 3), (24, 0), (27, 3)], RED)
    p.poly([(12, 6), (40, 6), (45, 10), (40, 14), (12, 14)], RED); p.poly([(36, 17), (8, 17), (3, 21), (8, 25), (36, 25)], BLUE); p.poly([(14, 28), (38, 28), (43, 32), (38, 36), (14, 36)], ORG)
    p.rect((16, 8, 17, 12), WHT); p.poly([(14, 10), (18, 7), (22, 10)], WHT); p.rect((15, 10, 21, 12), WHT); p.rect((26, 9, 37, 9), WHT); p.rect((26, 11, 34, 11), WHT)
    p.rect((11, 20, 22, 20), WHT); p.rect((14, 22, 22, 22), WHT); p.big(27, 18, ('..#..', '.###.', '#####', '.###.', '#####', '..#..'), WHT, 1)
    p.big(17, 30, ('#.#', '#.#', '.#.', '.#.', '.#.'), WHT, 1); p.rect((24, 31, 35, 31), WHT); p.rect((24, 33, 32, 33), WHT)
    for x, y in ((5, 40), (12, 44), (38, 41), (43, 45)): p.rect((x, y, x + 1, y + 1), PINK)


BACK = {'pedestrian-light': SKY, 'bench': SKY, 'street-lamp': NAVY, 'recycling-bin': SKY, 'fire-hydrant': TAN, 'manhole-cover': GREY,
        'vending-machine': TEAL, 'newsstand': SKY, 'bollard': SKY, 'billboard': SKY, 'parking-meter': SKY, 'street-name-sign': SKY,
        'utility-pole': ORG, 'sidewalk': SKY, 'planter-barrier': SKY, 'traffic-camera': SKY, 'convex-mirror': TAN, 'street-cabinet': TAN,
        'dog-waste-bin': SKY, 'cat-shelter': CREAM, 'storm-drain': TEAL, 'advertising-column': SKY, 'grit-bin': SKY, 'signpost': SKY}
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


if __name__ == '__main__': main(sys.argv[1] if len(sys.argv) > 1 else 'LevelSources/street')

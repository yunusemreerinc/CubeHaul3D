"""Draws the Father's Day theme's levels (LevelSources/fathers-day), one pixel per cube.

Twenty-four things of a Father's Day, each on a 48 x 48 board: a ride on dad's shoulders, a day's fishing, a barbecue, a
cup that says DAD, a card folded like a shirt, a first ride on a bicycle, a tree house, a night in a tent, a page of June,
and fathers of the animals with their young.

All of them are this project's own: drawn from simple shapes only (no outside artwork, no brand, logo or character); the
levels are played by measured difficulty, not in this order. The necktie, the trophy, the toolbox, the razor and the kite
alone are other themes' levels: no name here is another level's.

Colours too close together merge into one when a picture is made into a level, so the script stops if any two colours
of a picture are nearer than MIN_DISTANCE (RGB). The drawing tools are the Mother's Day theme's (draw_mothers_day.py).

    python3 Tools/level-art/draw_fathers_day.py LevelSources/fathers-day

Needs Pillow.
"""
import math, os, sys

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from draw_mothers_day import Pic, HEART, CREAM, close_pairs
from draw_birthday import (STAR, RED, DRED, PINK, GOLD, YEL, GRN, DGRN, LGRN, MINT, BRN, DBRN, TAN, SKY, BLUE, NAVY, LBLUE, PURP,
                           LPURP, TEAL, GREY, DGREY, LGREY, INK, WHT, ORG)

NAMES = {'shoulder-ride': "Ride on Dad's Shoulders", 'fishing-trip': 'Fishing with Dad', 'barbecue': 'Backyard Barbecue',
         'dad-cup': 'Golden Cup for Dad', 'shirt-card': 'Shirt and Tie Card', 'mustache-mug': 'Mustache Mug',
         'penguin-father': 'Penguin Father and Chick', 'seahorse-father': 'Seahorse Father and Babies', 'lion-cub': 'Lion and His Cub',
         'evening-paper': "Dad's Evening Paper", 'first-bike-ride': 'First Bike Ride', 'kite-day': 'Flying a Kite with Dad',
         'tree-house': 'Building a Tree House', 'car-wash': "Washing Dad's Car", 'pancake-stack': 'Pancake Stack for Dad',
         'shaving-shelf': "Dad's Shaving Shelf", 'two-pairs-of-boots': 'Big Boots, Little Boots', 'camping-night': 'Camping with Dad',
         'third-sunday': 'Third Sunday of June', 'little-hand': 'Little Hand, Big Hand', 'watch-gift': 'Watch in a Gift Box',
         'workbench': "Dad's Workbench", 'wolf-and-pup': 'Wolf and Pup at Moonrise', 'game-of-catch': 'Game of Catch'}
ORDER = list(NAMES)
D, A = ('####.', '#...#', '#...#', '#...#', '####.'), ('.###.', '#...#', '#####', '#...#', '#...#')
MUSTACHE = ('..###...###..', '.#####.#####.', '#############', '#.####.####.#', '....#...#....')


def dad(p, x, y, cs, k=1):
    for i, rows in enumerate((D, A, D)): p.big(x + i * 6 * k, y, rows, cs[i % len(cs)], k)


def shoulder_ride(p):
    p.circle(41, 6, 4, YEL); p.ell((1, 6, 12, 11), WHT); p.ell((5, 3, 12, 10), WHT)
    p.rect((0, 41, 47, 47), GRN)
    p.rrect((12, 29, 36, 50), 3, BLUE); p.rect((22, 28, 26, 31), TAN)      # dad
    p.circle(24, 21, 7, TAN); p.chord((17, 15, 31, 30), 0, 180, DBRN); p.rect((21, 25, 27, 26), RED); p.rect((21, 20, 21, 21), INK); p.rect((27, 20, 27, 21), INK)
    p.rrect((18, 8, 30, 16), 2, RED)                                       # the child
    p.line([(18, 10), (10, 4)], RED, 3); p.line([(30, 10), (38, 4)], RED, 3); p.circle(9, 3, 1, TAN); p.circle(39, 3, 1, TAN)
    p.circle(24, 5, 4, TAN); p.chord((19, 0, 29, 9), 180, 360, ORG); p.dots([(22, 6), (26, 6)], INK)
    p.line([(18, 16), (14, 29)], NAVY, 4); p.line([(30, 16), (34, 29)], NAVY, 4); p.rect((12, 29, 16, 32), WHT); p.rect((32, 29, 36, 32), WHT)
    p.line([(9, 44), (9, 34), (13, 31)], BLUE, 4); p.line([(39, 44), (39, 34), (35, 31)], BLUE, 4); p.circle(14, 34, 2, TAN); p.circle(34, 34, 2, TAN)
    p.rect((16, 38, 32, 39), WHT)


def fishing_trip(p):
    p.circle(8, 8, 5, YEL); p.poly([(0, 30), (12, 17), (22, 30)], GRN); p.poly([(26, 30), (40, 15), (54, 30)], GRN)
    p.rect((0, 30, 47, 47), BLUE)
    p.rrect((12, 21, 19, 33), 2, RED); p.circle(16, 17, 4, TAN); p.rect((10, 14, 22, 15), GOLD); p.rect((12, 11, 19, 14), GOLD); p.dot(18, 17, INK)   # dad in his hat
    p.rrect((25, 25, 30, 33), 1, PURP); p.circle(28, 21, 3, TAN); p.rect((25, 18, 31, 19), DBRN); p.dot(29, 21, INK)
    p.line([(18, 26), (24, 20), (38, 6)], DBRN); p.line([(38, 6), (42, 9), (42, 33)], WHT)
    p.poly([(4, 31), (36, 31), (32, 39), (8, 39)], BRN); p.rect((3, 30, 37, 31), DBRN); p.rect((7, 35, 33, 35), DBRN)
    p.ell((36, 38, 44, 43), ORG); p.poly([(37, 40), (33, 37), (33, 44)], ORG); p.dot(42, 40, INK); p.rect((42, 34, 42, 37), WHT)   # it bites
    for x, y in ((2, 42), (14, 43), (24, 46), (40, 46), (1, 36)): p.rect((x, y, x + 5, y), SKY)


def barbecue(p):
    p.rect((0, 37, 47, 47), GRN)
    for x, y in ((15, 0), (22, 2), (29, 0)): p.line([(x, y + 8), (x + 2, y + 5), (x, y + 2), (x + 2, y)], WHT, 2)   # smoke
    p.line([(13, 32), (8, 45)], DGREY, 2); p.line([(32, 32), (37, 45)], DGREY, 2); p.rect((12, 39, 33, 40), DGREY); p.circle(36, 44, 3, INK); p.circle(36, 44, 1, GREY)
    for i, x in enumerate(range(8, 38, 5)): p.poly([(x - 2, 24), (x + 1, 17 + i % 2 * 2), (x + 4, 24)], ORG)
    p.chord((4, 10, 41, 38), 0, 180, RED); p.rect((4, 23, 41, 25), INK)    # the bowl and the grate
    for x in (7, 14): p.rrect((x, 19, x + 5, 22), 1, BRN)
    for x in (22, 27, 32): p.rrect((x, 16, x + 2, 22), 1, DRED)
    p.rect((20, 30, 25, 31), INK)
    p.rect((40, 27, 47, 29), TAN); p.rect((44, 30, 45, 46), TAN); p.rect((42, 19, 45, 26), YEL); p.rect((43, 16, 44, 18), RED)   # the mustard
    p.line([(2, 12), (8, 20)], GREY, 2)
    p.rect((0, 9, 3, 13), DGREY)


def dad_cup(p):
    for x, y, c in ((4, 6, RED), (9, 16, SKY), (42, 5, GRN), (39, 15, PINK), (3, 28, GRN), (44, 27, RED), (7, 38, PINK), (41, 38, SKY), (13, 3, PINK), (33, 2, SKY)): p.rect((x, y, x + 1, y + 1), c)
    p.arc((5, 9, 20, 25), 80, 280, GOLD, 3); p.arc((27, 9, 42, 25), 260, 100, GOLD, 3)
    p.rect((12, 6, 35, 8), YEL); p.chord((12, -8, 35, 32), 0, 180, GOLD); p.rect((12, 8, 35, 12), GOLD)
    p.rect((22, 30, 25, 37), GOLD); p.rect((18, 35, 29, 37), YEL)
    p.rect((12, 38, 35, 46), DBRN); p.rect((16, 40, 31, 44), YEL); p.rect((18, 42, 29, 42), DBRN)
    dad(p, 15, 13, (RED,)); p.big(20, 20, STAR, WHT, 1); p.rect((14, 10, 14, 20), YEL)


def shirt_card(p):
    p.rrect((5, 5, 42, 46), 1, LBLUE)
    for x in range(9, 42, 6): p.rect((x, 6, x, 46), SKY)                   # a thin stripe
    p.poly([(24, 12), (12, 2), (5, 9), (15, 20)], WHT); p.poly([(23, 12), (35, 2), (42, 9), (32, 20)], WHT); p.poly([(13, 2), (34, 2), (24, 10)], NAVY)
    p.poly([(20, 10), (27, 10), (26, 16), (21, 16)], DRED); p.poly([(21, 16), (26, 16), (30, 36), (24, 43), (17, 36)], RED)   # the tie
    for y in (20, 26, 32): p.line([(18 + (36 - y) // 6, y + 3), (29 - (36 - y) // 6, y - 2)], GOLD, 2)
    p.rect((31, 25, 39, 34), WHT); p.rect((31, 25, 39, 26), NAVY); p.big(32, 28, HEART, RED, 1)
    p.rect((37, 20, 37, 24), GOLD)
    p.rect((10, 26, 11, 27), WHT); p.rect((10, 34, 11, 35), WHT)


def mustache_mug(p):
    p.rect((0, 37, 47, 47), TEAL)
    p.arc((30, 17, 46, 35), 270, 90, ORG, 4)
    p.rrect((5, 12, 35, 42), 3, ORG); p.ell((5, 8, 35, 16), WHT); p.ell((7, 9, 33, 15), DBRN)
    for x in (12, 27): p.circle(x, 21, 3, WHT); p.rect((x, 20, x + 1, 22), INK)
    p.big(7, 26, MUSTACHE, INK, 2); dad(p, 12, 36, (WHT,))
    for x in (14, 24): p.line([(x, 6), (x + 2, 4), (x, 2), (x + 1, 0)], WHT, 2)
    p.circle(41, 41, 5, TAN); p.dots([(39, 39), (42, 40), (40, 43), (43, 43)], DBRN)


def penguin_father(p):
    p.poly([(0, 26), (9, 12), (18, 27), (30, 18), (47, 30), (47, 47), (0, 47)], LBLUE); p.rect((0, 38, 47, 47), WHT)
    for x, y in ((3, 4), (10, 8), (38, 4), (43, 12), (5, 15), (36, 12)): p.rect((x, y, x + 1, y + 1), WHT)
    p.ell((10, 13, 36, 46), NAVY); p.circle(22, 11, 8, NAVY); p.poly([(12, 22), (5, 36), (12, 34)], NAVY); p.poly([(34, 22), (42, 34), (34, 34)], NAVY)
    p.ell((14, 19, 32, 45), WHT); p.ell((26, 11, 30, 18), YEL); p.ell((14, 11, 18, 18), YEL)
    p.poly([(20, 11), (24, 11), (22, 15)], ORG); p.rect((18, 7, 19, 8), WHT); p.rect((25, 7, 26, 8), WHT)
    p.ell((15, 43, 22, 46), ORG); p.ell((25, 43, 32, 46), ORG)
    p.ell((18, 29, 29, 44), GREY); p.circle(23, 28, 5, INK); p.ell((19, 26, 23, 31), WHT); p.ell((24, 26, 28, 31), WHT); p.dots([(21, 28), (26, 28)], INK); p.rect((23, 30, 24, 31), ORG)   # the chick on his feet


def tiny_seahorse(p, x, y, c):
    p.big(x, y, ('.##..', '###..', '.###.', '..##.', '.##..', '.#.#.', '.###.'), c, 1); p.dot(x + 1, y, INK)


def seahorse_father(p):
    p.poly([(0, 44), (12, 41), (30, 44), (47, 40), (47, 47), (0, 47)], TAN)
    for x, h in ((3, 24), (8, 30), (44, 20)): p.line([(x, 45), (x + 2, 40), (x, 35), (x + 2, h)], GRN, 2)
    p.line([(25, 14), (30, 22), (28, 32)], ORG, 9); p.ell((17, 19, 34, 36), ORG)
    p.circle(22, 10, 6, ORG); p.rect((10, 10, 18, 13), ORG); p.rect((9, 9, 10, 14), ORG)   # head and snout
    for x, y in ((18, 3), (22, 1), (26, 3), (29, 8), (32, 14)): p.poly([(x - 1, y + 3), (x + 1, y), (x + 3, y + 4)], RED)
    p.poly([(34, 21), (40, 18), (40, 29), (34, 28)], RED)                  # the fin
    p.line([(28, 34), (30, 40), (26, 44), (21, 43), (20, 39), (24, 38)], ORG, 4)
    p.ell((16, 22, 27, 34), YEL); p.line([(17, 25), (25, 25)], ORG); p.line([(17, 29), (26, 29)], ORG)
    p.circle(20, 9, 2, WHT); p.rect((19, 9, 20, 10), INK)
    tiny_seahorse(p, 9, 18, YEL); tiny_seahorse(p, 38, 5, PINK); tiny_seahorse(p, 12, 32, PINK) ; tiny_seahorse(p, 38, 32, YEL)
    for x, y in ((5, 4), (7, 8), (33, 3), (45, 15)): p.rect((x, y, x + 1, y + 1), LBLUE)


def lion_cub(p):
    p.rect((0, 38, 47, 47), GRN); p.circle(42, 6, 4, WHT)
    p.ell((4, 26, 34, 52), GOLD)
    for i in range(12): p.circle(round(18 + 13 * math.cos(i * math.pi / 6)), round(18 + 13 * math.sin(i * math.pi / 6)), 4, BRN)
    p.circle(18, 18, 14, BRN)
    for x in (9, 27): p.circle(x, 9, 3, GOLD); p.dot(x, 9, DBRN)
    p.circle(18, 19, 10, GOLD); p.ell((12, 21, 24, 29), CREAM); p.poly([(15, 20), (21, 20), (18, 23)], DBRN); p.rect((18, 23, 18, 26), DBRN)
    p.rect((13, 15, 14, 17), INK); p.rect((22, 15, 23, 17), INK); p.line([(15, 27), (18, 26), (21, 27)], DBRN)
    p.ell((28, 34, 45, 52), YEL); p.circle(30, 25, 3, YEL); p.circle(43, 25, 3, YEL); p.circle(36, 31, 8, YEL)   # the cub
    p.dots([(30, 25), (43, 25)], DBRN); p.ell((32, 32, 41, 38), CREAM); p.rect((35, 32, 38, 33), DBRN); p.rect((32, 28, 33, 30), INK); p.rect((39, 28, 40, 30), INK); p.rect((36, 34, 36, 36), DBRN)
    p.rect((36, 21, 36, 24), BRN); p.rect((33, 23, 33, 24), BRN); p.rect((39, 23, 39, 24), BRN)


def evening_paper(p):
    p.rect((0, 40, 47, 47), BRN); p.rect((0, 40, 47, 40), DBRN)
    p.rrect((8, 5, 37, 34), 5, RED); p.rrect((3, 20, 12, 41), 3, DRED); p.rrect((33, 20, 42, 41), 3, DRED); p.rect((12, 30, 33, 39), RED)   # the armchair
    p.rect((5, 42, 8, 44), DBRN); p.rect((37, 42, 40, 44), DBRN)
    p.circle(23, 11, 5, TAN); p.chord((17, 4, 29, 17), 180, 360, DGREY); p.rect((20, 11, 21, 12), INK); p.rect((25, 11, 26, 12), INK); p.rect((22, 11, 24, 11), INK)
    p.rect((16, 34, 21, 44), NAVY); p.rect((25, 34, 30, 44), NAVY); p.rrect((13, 43, 21, 46), 1, TEAL); p.rrect((25, 43, 33, 46), 1, TEAL)   # legs in slippers
    p.poly([(23, 16), (8, 14), (8, 33), (23, 35)], WHT); p.poly([(23, 16), (38, 14), (38, 33), (23, 35)], LGREY)
    p.rect((11, 17, 20, 18), INK); p.rect((26, 17, 35, 18), INK); p.rect((11, 21, 15, 26), SKY)
    for y in (21, 23, 25, 28, 30): p.rect((17 if y < 27 else 11, y, 20, y), DGREY); p.rect((26, y, 35, y), DGREY)
    p.circle(7, 25, 2, TAN); p.circle(39, 25, 2, TAN)
    p.rect((44, 8, 45, 39), DGREY); p.poly([(41, 3), (47, 3), (47, 11), (39, 11)], YEL)


def first_bike_ride(p):
    p.circle(7, 7, 4, YEL); p.ell((25, 3, 38, 8), WHT); p.ell((30, 1, 37, 7), WHT)
    p.rect((0, 32, 47, 47), GRN); p.rect((0, 40, 47, 47), GREY); p.rect((3, 44, 9, 44), WHT); p.rect((20, 46, 26, 46), WHT); p.rect((37, 46, 43, 46), WHT)
    for x in (24, 41): p.circle(x, 38, 6, INK); p.circle(x, 38, 4, LGREY); p.dot(x, 38, INK)
    p.line([(24, 38), (28, 29), (38, 29), (41, 38)], RED, 2); p.line([(28, 30), (33, 38), (38, 29)], RED, 2); p.line([(24, 38), (33, 38)], RED, 2); p.line([(38, 29), (37, 25), (40, 24)], INK, 2); p.rect((25, 27, 30, 28), INK)
    p.rrect((26, 16, 32, 27), 1, YEL); p.line([(31, 19), (37, 24)], YEL, 2); p.line([(29, 27), (34, 31), (33, 37)], NAVY, 3)   # the child
    p.circle(30, 12, 4, TAN); p.chord((25, 6, 35, 16), 180, 360, RED); p.rect((25, 11, 35, 11), WHT); p.dot(33, 13, INK)
    p.rect((8, 28, 11, 43), NAVY); p.line([(14, 28), (17, 36), (16, 43)], NAVY, 4); p.rrect((7, 13, 16, 29), 2, TEAL)   # dad runs behind
    p.line([(14, 17), (20, 23), (26, 27)], TEAL, 3); p.circle(26, 26, 1, TAN); p.circle(13, 8, 4, TAN); p.chord((8, 2, 18, 13), 160, 330, DBRN); p.dot(15, 8, INK); p.rect((7, 43, 12, 45), WHT); p.rect((14, 43, 19, 45), WHT)


def kite_day(p):
    p.ell((1, 5, 15, 11), WHT); p.ell((5, 2, 12, 9), WHT); p.ell((20, 17, 31, 21), WHT)
    p.ell((-12, 31, 60, 70), GRN)
    p.line([(34, 24), (22, 33), (14, 33)], INK)
    p.poly([(34, 2), (43, 12), (34, 25), (34, 12)], YEL); p.poly([(34, 2), (25, 12), (34, 12)], RED); p.poly([(25, 12), (34, 25), (34, 12)], BLUE); p.poly([(34, 2), (43, 12), (34, 12)], ORG)
    p.line([(34, 25), (37, 29), (35, 33), (39, 37)], INK)
    for x, y, c in ((37, 28, RED), (35, 32, YEL), (39, 36, BLUE)): p.poly([(x - 3, y - 1), (x - 3, y + 2), (x + 3, y - 1), (x + 3, y + 2)], c)
    p.rrect((5, 26, 12, 37), 1, PURP); p.circle(9, 22, 4, TAN); p.chord((4, 17, 14, 26), 180, 360, DBRN); p.line([(11, 28), (16, 32)], PURP, 2); p.rect((5, 37, 8, 45), NAVY); p.rect((10, 37, 13, 45), NAVY)
    p.rrect((18, 33, 23, 40), 1, RED); p.circle(21, 30, 3, TAN); p.rect((18, 27, 24, 28), DBRN); p.rect((18, 40, 19, 45), NAVY); p.rect((22, 40, 23, 45), NAVY)
    for x, y in ((30, 43), (42, 42), (2, 41), (34, 40)): p.rect((x, y, x + 1, y + 1), WHT)


def tree_house(p):
    p.rect((0, 41, 47, 47), GRN)
    for x, y, r in ((12, 12, 11), (34, 10, 11), (23, 7, 9), (6, 20, 6), (42, 19, 6)): p.circle(x, y, r, DGRN)
    p.poly([(18, 26), (30, 26), (33, 43), (15, 43)], BRN); p.line([(20, 28), (10, 20)], BRN, 4); p.line([(28, 28), (39, 19)], BRN, 4)
    p.rect((8, 27, 40, 29), DBRN)                                          # the floor
    p.rect((12, 14, 36, 26), TAN)
    for y in (17, 20, 23): p.rect((12, y, 36, y), BRN)
    p.poly([(8, 15), (24, 4), (40, 15)], RED); p.rect((27, 18, 32, 26), DBRN); p.rect((15, 17, 21, 22), YEL); p.rect((18, 17, 18, 22), DBRN); p.rect((15, 19, 21, 19), DBRN)
    p.rect((34, 28, 35, 45), GOLD); p.rect((41, 28, 42, 45), GOLD)
    for y in range(31, 45, 4): p.rect((34, y, 42, y), GOLD)                # the ladder
    p.rect((3, 43, 14, 44), TAN); p.rect((4, 40, 13, 41), TAN); p.rect((6, 34, 7, 39), RED); p.rect((3, 32, 10, 34), LGREY)   # boards and a hammer
    p.poly([(24, 4), (24, -1), (30, 1)], ORG)


def car_wash(p):
    p.rect((0, 32, 47, 47), GREY); p.rect((0, 24, 47, 31), GRN)
    p.poly([(10, 25), (15, 13), (31, 13), (37, 25)], RED); p.poly([(13, 24), (17, 16), (23, 16), (23, 24)], SKY); p.poly([(25, 16), (30, 16), (34, 24), (25, 24)], SKY)
    p.rrect((3, 23, 44, 37), 3, RED); p.rect((3, 32, 44, 33), DRED); p.rect((41, 26, 44, 29), YEL); p.rect((3, 26, 5, 29), ORG); p.rect((26, 27, 29, 27), DRED)
    for x in (12, 35): p.circle(x, 37, 5, INK); p.circle(x, 37, 2, LGREY)
    for x, y, r in ((8, 21, 3), (14, 12, 3), (19, 10, 2), (22, 12, 3), (6, 24, 2), (27, 23, 3), (31, 25, 2), (23, 25, 2), (38, 22, 2)): p.circle(x, y, r, WHT)   # suds
    for x, y in ((4, 14), (10, 7), (27, 6), (33, 9), (41, 16), (18, 4)): p.circle(x, y, 1, WHT)
    p.poly([(20, 37), (30, 37), (28, 46), (22, 46)], BLUE); p.ell((20, 35, 30, 39), WHT); p.rect((22, 33, 27, 36), YEL)   # the bucket
    p.line([(47, 42), (41, 45), (36, 44), (33, 46)], GRN, 2)


def pancake_stack(p):
    p.rect((0, 36, 47, 47), TEAL); p.ell((2, 34, 45, 45), WHT); p.ell((6, 35, 41, 42), LGREY)
    for i, y in enumerate((35, 31, 27, 23, 19)): p.rrect((8 + i % 2, y, 38 + i % 2, y + 4), 2, TAN); p.rect((10, y + 3, 37, y + 4), BRN)
    p.ell((8, 14, 39, 22), TAN); p.ell((11, 15, 36, 21), DRED)             # syrup
    for x, h in ((12, 27), (18, 33), (27, 25), (34, 30)): p.rrect((x, 18, x + 2, h), 1, DRED)
    p.rrect((19, 13, 28, 18), 1, YEL)
    p.rect((23, 0, 23, 13), DBRN); p.poly([(24, 0), (45, 0), (42, 4), (45, 8), (24, 8)], RED); dad(p, 25, 2, (WHT,))
    for x, y in ((5, 38), (42, 37), (38, 40)): p.circle(x, y, 2, BLUE)


def shaving_shelf(p):
    for x in range(0, 48, 8): p.rect((x, 0, x, 47), WHT)
    for y in range(3, 48, 8): p.rect((0, y, 47, y), WHT)
    p.circle(24, 14, 13, GOLD); p.circle(24, 14, 11, LBLUE); p.line([(18, 15), (25, 8)], WHT, 2); p.line([(22, 19), (31, 10)], WHT, 2)   # the mirror
    p.rect((0, 40, 47, 43), BRN); p.rect((5, 44, 7, 47), DBRN); p.rect((40, 44, 42, 47), DBRN)
    p.rrect((4, 27, 17, 40), 2, BLUE); p.arc((14, 29, 22, 37), 270, 90, BLUE, 2)   # the bowl of foam
    for x, y, r in ((6, 25, 3), (11, 22, 4), (15, 25, 3)): p.circle(x, y, r, WHT)
    p.rrect((24, 33, 30, 39), 2, DBRN); p.rect((25, 31, 29, 33), GOLD); p.poly([(25, 31), (29, 31), (32, 22), (22, 22)], TAN); p.rect((22, 21, 32, 22), CREAM)   # the brush
    p.rect((38, 25, 39, 39), RED); p.rect((34, 21, 43, 24), DGREY); p.rect((34, 20, 43, 20), LGREY)   # the razor
    p.rect((42, 33, 46, 39), GRN); p.rect((43, 30, 45, 32), WHT)


def boot(p, x, y, w, h, c, cuff, lace):                                   # an outlined boot, its toe to the right; the sole's bottom at y
    foot = w * 3 // 2
    for g, col in ((1, INK), (0, c)):
        p.rrect((x - g, y - h - g, x + w + g, y - 4 + g), 1, col); p.ell((x - g, y - w - 1 - g, x + foot + g, y + w - 4 + g), col)
    p.rect((x - 1, y - 3, x + foot + 1, y + w), GOLD); p.rect((x - 1, y - 3, x + foot + 1, y), INK)
    p.rect((x - 1, y - h - 1, x + w + 1, y - h + w // 4), cuff)
    for j in range(y - h + w // 2 + 2, y - w - 1, 4): p.rect((x + w // 2, j, x + w, j), lace)


def two_pairs_of_boots(p):
    for x in range(0, 48, 12): p.rect((x, 0, x, 33), TEAL)
    p.rect((0, 29, 47, 31), WHT); p.rect((0, 32, 47, 47), BRN)
    boot(p, 15, 39, 8, 30, NAVY, LGREY, WHT); boot(p, 2, 39, 8, 30, NAVY, LGREY, WHT)   # dad's
    boot(p, 39, 39, 5, 14, RED, YEL, WHT); boot(p, 31, 39, 5, 14, RED, YEL, WHT)        # and the little ones
    p.rect((0, 42, 47, 47), TEAL); p.rect((0, 44, 47, 45), RED)
    p.big(34, 6, HEART, RED, 1)


def camping_night(p):
    p.circle(39, 8, 6, YEL); p.circle(42, 6, 5, NAVY)
    p.dots([(4, 5), (12, 9), (21, 3), (29, 7), (31, 14), (45, 18), (2, 16)], WHT)
    for x, h in ((4, 12), (43, 16)): p.poly([(x - 7, 36), (x, h), (x + 7, 36)], DGRN)
    p.rect((0, 35, 47, 47), GRN)
    p.poly([(4, 38), (18, 12), (32, 38)], ORG); p.poly([(8, 38), (18, 15), (28, 38)], DBRN)
    p.line([(18, 12), (16, 9)], TAN); p.line([(18, 12), (20, 9)], TAN); p.line([(4, 38), (18, 12)], YEL); p.line([(32, 38), (18, 12)], YEL)
    p.circle(14, 31, 2, TAN); p.circle(21, 33, 2, TAN); p.rect((12, 29, 16, 29), INK); p.rect((19, 31, 23, 31), RED); p.rect((11, 34, 17, 38), BLUE); p.rect((18, 36, 24, 38), PURP)   # two in the tent
    p.poly([(33, 43), (38, 28), (43, 43)], RED); p.poly([(35, 43), (38, 34), (41, 43)], YEL)
    p.line([(31, 45), (45, 42)], BRN, 3); p.line([(31, 42), (45, 45)], BRN, 3)
    for x in (4, 10, 24): p.rect((x, 43, x + 2, 44), DGRN)


def third_sunday(p):
    p.rrect((4, 5, 43, 45), 2, WHT); p.rect((4, 5, 43, 15), BLUE)
    for x in (12, 23, 34): p.rect((x, 2, x + 1, 8), DGREY)
    p.big(14, 9, ('..###', '...#.', '...#.', '#..#.', '.##..'), WHT, 1); p.big(21, 9, ('#...#', '#...#', '#...#', '#...#', '.###.'), WHT, 1); p.big(28, 9, ('#...#', '##..#', '#.#.#', '#..##', '#...#'), WHT, 1)
    for r in range(5):
        for c in range(7):
            if (r == 0 and c < 4) or (r == 4 and c > 4): continue
            x, y = 7 + c * 5, 18 + r * 5
            p.rect((x, y, x + 2, y + 2), RED if c == 6 else LGRN)
    p.circle(38, 29, 4, YEL); p.big(36, 27, ('.#.#.', '#####', '.###.', '..#..'), RED, 1)   # the third one
    p.big(8, 17, ('##...##', '###.###', '#######', '###.###', '##...##'), NAVY, 1)                # a bow tie
    p.rect((33, 39, 40, 40), INK); p.dots([(32, 38), (41, 38), (32, 39), (41, 39)], INK); p.rect((34, 41, 35, 41), INK); p.rect((38, 41, 39, 41), INK)


def hand(p, x, y, k, c):                                                   # an open hand; the palm's middle at (x, y)
    p.rrect((x - 5 * k, y - 4 * k, x + 5 * k, y + 6 * k), 2 * k, c)
    for dx, top in ((-4, -12), (-1, -15), (2, -14), (5, -10)): p.rrect((x + dx * k - k, y + top * k, x + dx * k + k, y), k, c)
    p.line([(x - 4 * k, y + 3 * k), (x - 10 * k, y - 3 * k)], c, 3 * k)


def little_hand(p):
    for x, y in ((5, 5), (42, 7), (4, 36), (43, 34), (40, 20)): p.big(x - 2, y - 2, ('.#.#.', '#####', '.###.', '..#..'), PINK, 1)
    p.rect((14, 40, 38, 47), BLUE); p.rect((14, 40, 38, 41), WHT)
    hand(p, 26, 29, 2, BRN)
    for x in (19, 25, 31): p.rect((x + 1, 16, x + 1, 23), DBRN)
    p.rect((22, 41, 32, 47), YEL); p.rect((22, 41, 32, 42), RED)
    p.rrect((21, 30, 32, 40), 2, TAN)                                      # the little one laid in it
    for x, top in ((21, 25), (24, 22), (27, 21), (30, 24)): p.rrect((x, top, x + 1, 31), 1, TAN)
    p.line([(22, 37), (17, 32)], TAN, 2)


def watch_gift(p):
    p.rect((0, 38, 47, 47), PURP)
    p.poly([(5, 2), (42, 2), (44, 13), (3, 13)], RED); p.rect((21, 2, 26, 13), YEL); p.bow(24, 6, 7, YEL, ORG)   # the lid
    p.rect((3, 14, 44, 44), RED); p.rect((6, 16, 41, 41), WHT); p.rect((3, 44, 44, 45), DRED)
    p.rect((19, 16, 28, 41), BRN)
    for y in (18, 38): p.rect((23, y, 24, y + 1), DBRN)
    p.rect((19, 16, 19, 41), DBRN); p.rect((28, 16, 28, 41), DBRN)
    p.circle(24, 29, 9, GOLD); p.circle(24, 29, 7, NAVY); p.rect((33, 28, 34, 30), GOLD)
    for x, y in ((24, 23), (24, 35), (18, 29), (30, 29)): p.dot(x, y, WHT)
    p.line([(24, 29), (24, 25)], WHT); p.line([(24, 29), (27, 31)], WHT); p.dot(24, 29, ORG)
    p.big(8, 19, HEART, PINK, 1); p.big(33, 34, HEART, PINK, 1)


def workbench(p):
    p.rect((2, 2, 45, 28), TAN)
    for y in range(4, 28, 4):
        for x in range(4, 45, 4): p.dot(x, y, BRN)
    p.rect((7, 10, 9, 25), RED); p.rect((3, 5, 13, 9), DGREY)              # hammer
    p.poly([(16, 5), (20, 5), (20, 22), (16, 25)], LGREY); p.rect((15, 21, 22, 26), GOLD); p.rect((17, 23, 20, 24), TAN)   # saw
    p.line([(28, 9), (28, 24)], DGREY, 3); p.circle(28, 7, 4, DGREY); p.rect((27, 2, 29, 6), TAN); p.circle(28, 24, 2, DGREY)   # wrench
    p.rect((35, 4, 38, 12), BLUE); p.rect((36, 13, 37, 24), GREY) ; p.rect((41, 4, 44, 12), ORG); p.rect((42, 13, 43, 22), GREY)
    p.rect((0, 34, 47, 38), DBRN); p.rect((3, 39, 8, 47), DBRN); p.rect((39, 39, 44, 47), DBRN)
    p.rect((13, 42, 34, 47), RED); p.rect((13, 44, 34, 44), DRED); p.rect((22, 40, 25, 42), INK)   # a toolbox under it
    p.rect((25, 30, 42, 33), YEL); p.rect((32, 30, 32, 33), ORG); p.rect((38, 30, 38, 33), ORG)
    p.rect((7, 28, 17, 33), SKY); p.poly([(5, 29), (12, 23), (19, 29)], RED); p.circle(12, 31, 1, INK)   # a bird's house, half made


def wolf(p, x, y, k, c, light):                                            # sits and howls to the right, its paws at y; k: its size
    q = lambda pts: [(round(x + a * k), round(y - b * k)) for a, b in pts]
    p.poly(q([(-7, 0), (-7, 5), (-4, 11), (0, 14), (4, 14), (5, 8), (5, 0)]), c)
    p.poly(q([(-1, 12), (-1, 19), (2, 21), (8, 27), (9.5, 25.5), (6.5, 20), (5, 12)]), c); p.poly(q([(-1, 19), (-5, 21), (0, 22)]), c)
    p.poly(q([(-6, 0), (-13, 3), (-14, 7), (-11, 6), (-6, 4)]), c); p.poly(q([(2, 13), (5, 13), (4.5, 5), (2.5, 8)]), light)
    p.dot(round(x + 3 * k), round(y - 21 * k), INK)


def wolf_and_pup(p):
    p.circle(33, 14, 12, YEL); p.circle(29, 10, 2, GOLD); p.circle(37, 18, 3, GOLD); p.circle(38, 8, 1, GOLD)
    p.dots([(4, 4), (11, 9), (3, 17), (17, 3), (46, 30), (44, 3), (7, 24)], WHT)
    for x, h in ((3, 24), (45, 26)): p.poly([(x - 6, 42), (x, h), (x + 6, 42)], DGRN)
    p.ell((-8, 37, 56, 66), TEAL)
    wolf(p, 19, 42, 1.25, GREY, WHT); wolf(p, 36, 43, .7, LGREY, WHT)
    for x, y in ((6, 44), (28, 45), (42, 44)): p.rect((x, y, x + 2, y), WHT)


def game_of_catch(p):
    p.rect((0, 12, 47, 47), GRN); p.rect((0, 9, 47, 13), DGRN); p.poly([(0, 47), (0, 40), (24, 30), (47, 40), (47, 47)], TAN)
    for x, top in ((9, 14), (15, 9), (22, 7), (29, 10)): p.rrect((x, top, x + 6, 34), 3, BRN)   # the glove
    p.rrect((8, 24, 36, 44), 6, BRN); p.line([(35, 36), (41, 26), (40, 19)], BRN, 7)
    for x in (15, 22, 29): p.rect((x, 16, x, 27), DBRN)
    p.line([(31, 16), (39, 20)], GOLD, 2); p.line([(32, 21), (39, 25)], GOLD, 2); p.line([(32, 26), (37, 29)], GOLD, 2)   # the web
    p.rect((14, 41, 30, 44), RED); p.rect((14, 41, 30, 41), WHT)
    p.circle(22, 30, 7, WHT); p.arc((9, 22, 20, 38), 300, 60, RED); p.arc((24, 22, 35, 38), 120, 240, RED)   # the ball
    p.circle(42, 5, 3, YEL)


BACK = {'shoulder-ride': SKY, 'fishing-trip': LBLUE, 'barbecue': LBLUE, 'dad-cup': PURP, 'shirt-card': TAN, 'mustache-mug': YEL,
        'penguin-father': SKY, 'seahorse-father': TEAL, 'lion-cub': SKY, 'evening-paper': LGRN, 'first-bike-ride': SKY, 'kite-day': SKY,
        'tree-house': LBLUE, 'car-wash': LBLUE, 'pancake-stack': LGRN, 'shaving-shelf': LPURP, 'two-pairs-of-boots': SKY,
        'camping-night': NAVY, 'third-sunday': ORG, 'little-hand': LPURP, 'watch-gift': LBLUE, 'workbench': TEAL, 'wolf-and-pup': NAVY,
        'game-of-catch': SKY}
DRAW = {k: globals()[k.replace('-', '_')] for k in ORDER}


def main(out):
    os.makedirs(out, exist_ok=True)
    bad = []
    for key in ORDER:
        p = Pic(BACK[key])
        DRAW[key](p)
        bad += [f'{key}: {a} and {b} are too close' for a, b in close_pairs(p.im)]
        p.im.save(os.path.join(out, f'dad-{key}.png'))
    if bad: sys.exit('\n'.join(bad))
    print(f'{len(ORDER)} pictures in {out}')


if __name__ == '__main__': main(sys.argv[1] if len(sys.argv) > 1 else 'LevelSources/fathers-day')

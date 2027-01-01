"""Draws the twelve dishes that bring the Food theme to a hundred and fifty levels (LevelSources/food), one pixel per cube.

Each on a 48 x 48 board, every cell filled: doner on its spit, iskender, stuffed vine leaves and icli kofte; ramen, spaghetti and
meatballs, a basket of dim sum, a T-bone steak and a roast chicken; and for dessert tiramisu, profiteroles and a banana split.

All of them are this project's own drawings, made from simple shapes only (no outside artwork, no brand, logo or
character). The rest of the theme is draw_food.py's and draw_food_street.py's. The levels are played by measured
difficulty, not in this order.

Colours too close together merge into one when a picture is made into a level, so the script stops if any two colours
of a picture are nearer than MIN_DISTANCE (RGB).

    python3 Tools/level-art/draw_food_to_150.py LevelSources/food

Needs Pillow.
"""
import math, os, sys

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from draw_mothers_day import CREAM, CORAL, close_pairs
from draw_birthday import (RED, DRED, PINK, GOLD, YEL, GRN, DGRN, LGRN, BRN, DBRN, TAN, SKY, BLUE, NAVY, LBLUE, PURP, DPURP, LPURP, TEAL,
                           GREY, DGREY, LGREY, INK, WHT, ORG)
from draw_animals_more import RUST, ROSE
from draw_animals_to_200 import leaf, thick
from draw_cars_to_200 import Pic, at, turn, box
from draw_food_street import checks, lemon, table

NAMES = {'doner': 'Döner', 'iskender': 'İskender', 'yaprak-sarma': 'Yaprak Sarma', 'icli-kofte': 'İçli Köfte', 'ramen': 'Ramen',
         'spaghetti-and-meatballs': 'Spaghetti and Meatballs', 'dim-sum': 'Dim Sum Basket', 't-bone-steak': 'T-Bone Steak',
         'roast-chicken': 'Roast Chicken', 'tiramisu': 'Tiramisu', 'profiteroles': 'Profiteroles', 'banana-split': 'Banana Split'}
ORDER = list(NAMES)
BACK = {'doner': TEAL, 'iskender': BLUE, 'yaprak-sarma': CORAL, 'icli-kofte': PURP, 'ramen': DRED, 'spaghetti-and-meatballs': SKY,
        'dim-sum': DRED, 't-bone-steak': INK, 'roast-chicken': DPURP, 'tiramisu': LGRN, 'profiteroles': PINK, 'banana-split': SKY}


def doner(p):
    p.rect((38, 2, 47, 39), DGREY); [p.rect((40, y, 47, y + 2), ORG) for y in range(5, 38, 6)]                     # the fire beside it
    p.rect((22, 0, 24, 45), LGREY); p.circle(23, 4, 4, RED); p.rect((21, 0, 25, 1), GRN)                          # a tomato on the spit
    p.poly([(5, 8), (8, 6), (38, 6), (41, 8), (32, 37), (29, 39), (17, 39), (14, 37)], BRN)
    for i, y in enumerate(range(9, 37, 4)): w = 17 - (y - 8) * .32; p.line([(23 - w, y), (23 - w / 3, y + 1), (23 + w / 3, y), (23 + w - 1, y + 1)], TAN if i % 2 else RUST, 2)   # layer on layer
    p.poly([(33, 8), (40, 8), (31, 37), (28, 37)], DBRN)                                                           # crisp where the fire is
    table(p, 43, GREY, WHT); p.ell((5, 39, 41, 47), WHT); [p.poly([(x, 44), (x + 2, 40), (x + 6, 40), (x + 5, 45)], BRN if k % 2 else RUST) for k, x in enumerate(range(9, 34, 5))]
    p.line([(0, 32), (15, 17)], WHT, 3); p.line([(0, 41), (1, 33)], INK, 4)                                       # the long knife


def iskender(p):
    checks(p, 0, BLUE, NAVY); p.ell((-1, 9, 48, 47), WHT); p.ell((2, 12, 45, 44), LBLUE)
    [p.rrect((x, y, x + 7, y + 6), 1, GOLD) for x, y in ((6, 34), (15, 37), (25, 37), (33, 34), (7, 17), (34, 17))]   # bread under it
    for i, (x, y) in enumerate(((8, 21), (11, 26), (14, 31), (20, 18), (23, 23), (26, 28))): p.poly([(x, y), (x + 15, y - 2), (x + 17, y + 3), (x + 1, y + 6)], BRN); p.line([(x + 2, y + 3), (x + 15, y + 1)], DBRN, 1)
    for x, y in ((13, 20), (17, 29), (26, 20), (31, 26)): p.ell((x - 1, y, x + 9, y + 4), RED)                     # tomato sauce
    p.circle(38, 36, 7, WHT); p.ell((35, 33, 39, 36), LGREY); p.circle(9, 31, 5, RED); p.circle(9, 31, 3, CORAL)   # yogurt, a tomato
    thick(p, [(18, 13), (25, 11), (32, 13)], GRN, 4); p.rect((33, 11, 36, 13), DGRN)                                # a pepper
    p.poly([(0, 0), (18, 0), (16, 8), (4, 8)], ORG); p.rect((0, 0, 18, 1), YEL); p.line([(16, 4), (21, 8), (22, 24)], YEL, 3); p.ell((18, 22, 28, 27), YEL)   # hot butter over it


def yaprak_sarma(p):
    p.circle(23, 23, 23, WHT); p.circle(23, 23, 21, LBLUE)
    for i in range(8):                                                                                            # rolls round a bowl
        a = i * 45 + 22.5; x, y = at(23.5, 23.5, a, 15); r = lambda l, w: turn(box(x - l, y - w, x + l, y + w), x, y, a)
        p.poly([at(u, v, a, 1.6) for u, v in r(6.5, 2.6)], CREAM); p.poly(r(6.5, 4.6), DGRN); p.poly(r(5.5, 3.2), GRN); p.line([at(x, y, a, -5), at(x, y, a, 4)], LGRN, 1)
        for k in (-1, 2): u, v = at(x, y, a, k * 2); p.line([at(u, v, a + 90, 3), at(u, v, a + 50, 1)], DGRN, 1)      # veins of the leaf
    p.circle(23, 23, 8, BLUE); p.circle(23, 23, 6, WHT); [p.rect((x, y, x + 1, y + 1), RED) for x, y in ((20, 21), (25, 20), (23, 24), (19, 25), (26, 25))]   # yogurt with red pepper
    for x, y in ((2, 2), (45, 45)): p.circle(x, y, 8, YEL); p.circle(x, y, 6, WHT); p.circle(x, y, 5, YEL)
    leaf(p, 47, 0, -9, 9, GRN, LGRN); leaf(p, 0, 47, 9, -9, GRN, LGRN)


def kofte(p, x, y, l, h, c): p.poly([(x - l, y), (x - l * .6, y - h * .75), (x, y - h), (x + l * .6, y - h * .75), (x + l, y), (x + l * .6, y + h * .75), (x, y + h), (x - l * .6, y + h * .75)], c)


def icli_kofte(p):
    p.rrect((1, 1, 46, 46), 8, WHT); p.rrect((3, 3, 44, 44), 7, LBLUE)
    for x, y in ((13, 11), (34, 16), (13, 32)):
        kofte(p, x, y, 11, 8, BRN); kofte(p, x, y - 1, 10, 7, ORG); p.line([(x - 5, y - 4), (x + 1, y - 5)], YEL, 2)
        for a, b in ((-5, 1), (2, 3), (5, -1), (-1, 0), (-2, 4)): p.rect((x + a, y + b, x + a + 1, y + b), BRN)
    kofte(p, 34, 36, 11, 9, BRN); p.circle(33, 36, 8, ORG); p.circle(33, 36, 5, DBRN)                              # one broken open: the meat in it
    for x, y, c in ((30, 34, CREAM), (34, 33, RED), (35, 37, CREAM), (31, 38, RED), (33, 35, TAN)): p.rect((x, y, x + 1, y + 1), c)
    p.circle(13, 46, 6, YEL); p.circle(13, 46, 4, WHT); p.circle(13, 46, 3, YEL); leaf(p, 46, 2, -18, 4, GRN); leaf(p, 46, 2, -4, 9, GRN)


def ramen(p):
    p.circle(23, 25, 22, INK); p.circle(23, 25, 21, RED); p.circle(23, 25, 18, WHT); p.circle(23, 25, 17, ORG)
    for i in range(6): p.line([(x, 16 + i * 4 + (1 if (x // 4 + i) % 2 else -1)) for x in range(10, 39, 4)], YEL, 2)   # noodles
    p.rrect((24, 8, 38, 20), 2, ROSE); p.rrect((26, 10, 36, 18), 2, BRN); p.line([(28, 12), (33, 16)], ROSE, 2)      # a slice of pork
    for x, y in ((14, 17), (13, 32)): p.ell((x - 6, y - 5, x + 6, y + 5), WHT); p.ell((x - 3, y - 3, x + 3, y + 3), GOLD); p.rect((x - 1, y - 2, x, y - 1), YEL)   # an egg in two
    p.rect((29, 23, 41, 35), DGRN); [p.rect((31, y, 39, y), INK) for y in (26, 30, 33)]                              # nori
    p.circle(24, 35, 5, WHT); p.arc((21, 32, 27, 38), 30, 320, PINK, 2); p.rect((24, 35, 25, 36), PINK)               # a fish cake
    for x, y in ((21, 11), (22, 23), (25, 26), (8, 24), (20, 28), (32, 38), (35, 21)): p.rect((x, y, x + 1, y + 1), LGRN)
    p.line([(28, 47), (47, 3)], TAN, 2); p.line([(34, 47), (47, 14)], TAN, 2)                                        # chopsticks


def spaghetti_and_meatballs(p):
    checks(p, 32, WHT, RED); p.ell((0, 27, 47, 46), BLUE); p.ell((1, 26, 46, 43), WHT)
    p.chord((4, 7, 43, 51), 180, 360, GOLD); p.ell((4, 24, 43, 38), GOLD)
    for k in range(4): p.arc((6 + k * 4, 10 + k * 4, 41 - k * 4, 46 - k * 3), 185, 355, YEL, 2)                        # strand over strand
    for x in (8, 17, 27, 36): p.arc((x - 6, 25, x + 7, 36), 10, 170, YEL, 2)
    p.poly([(12, 18), (17, 11), (31, 11), (37, 19), (34, 26), (29, 23), (25, 29), (20, 24), (14, 27)], RED)
    for x, y in ((18, 15), (31, 16), (24, 21), (24, 9)): p.circle(x, y, 5, DBRN); p.circle(x, y - 1, 4, BRN); p.rect((x - 2, y - 3, x - 1, y - 2), CREAM); p.rect((x + 1, y, x + 2, y), CREAM)
    leaf(p, 24, 6, -9, -3, GRN); leaf(p, 24, 6, 9, -4, GRN)
    p.line([(46, 2), (40, 24)], GREY, 2); p.line([(37, 23), (43, 25)], GREY, 2); p.ell((34, 24, 44, 35), YEL); [p.line([(35, y), (43, y + 1)], GOLD, 1) for y in (27, 30, 33)]   # a forkful


def dim_sum(p):
    p.circle(22, 24, 22, BRN); p.circle(22, 24, 20, TAN); p.circle(22, 24, 18, BRN); p.circle(22, 24, 17, CREAM)
    [p.rect((x, 9, x, 40), TAN) for x in range(8, 38, 4)]                                                         # slats
    for x, y in ((14, 16), (30, 31)):                                                                             # steamed buns
        p.circle(x, y, 7, GREY); p.circle(x, y - 1, 6, WHT); p.art(x - 4, y - 5, ('...###...', '..#.#.#..', '.#..#..#.', '#...#...#', '#...#...#'), GREY)
    for x, y in ((29, 15), (14, 32)):                                                                             # open dumplings
        p.circle(x, y, 6, YEL); p.circle(x, y, 4, PINK); p.rect((x - 1, y - 1, x + 1, y + 1), ORG); [p.rect((round(u), round(v), round(u), round(v)), TAN) for u, v in (at(x, y, a, 5) for a in range(0, 360, 45))]
    p.ell((18, 20, 26, 28), GRN); p.ell((20, 22, 24, 26), LGRN)
    p.circle(43, 43, 8, WHT); p.circle(43, 43, 6, INK); p.rect((40, 41, 42, 41), BRN)                                # soy sauce
    p.line([(38, 0), (47, 27)], YEL, 2); p.line([(44, 0), (47, 10)], YEL, 2); leaf(p, 0, 47, 10, -6, GRN, LGRN)


def t_bone_steak(p):
    [p.rect((0, y, 47, y + 1), DGREY) for y in range(2, 48, 6)]                                                   # the grill
    for x in range(1, 48, 8): p.poly([(x - 2, 47), (x, 41), (x + 2, 44), (x + 4, 39), (x + 6, 47)], ORG); p.rect((x, 46, x + 4, 47), YEL)
    s = [(8, 7), (22, 4), (37, 6), (45, 14), (44, 25), (36, 33), (30, 41), (20, 42), (14, 34), (5, 27), (2, 16)]
    p.poly(s, CREAM); p.poly([(23 + (x - 23) * .87, 22 + (y - 22) * .87) for x, y in s], BRN)
    for a, b in (((7, 21), (17, 9)), ((11, 28), (19, 18)), ((29, 17), (37, 9)), ((29, 26), (41, 13)), ((29, 34), (38, 25))): p.line([a, b], DBRN, 2)   # marks of the grill
    p.poly([(8, 7), (22, 4), (37, 6), (39, 11), (32, 10), (26, 12), (24, 19), (25, 27), (22, 33), (20, 27), (21, 19), (19, 12), (12, 11), (6, 13)], WHT); p.line([(11, 9), (22, 7), (34, 8)], LGREY, 2); p.line([(22, 11), (22, 28)], LGREY, 1)   # the bone
    p.poly([(28, 20), (35, 18), (37, 24), (30, 26)], YEL); p.rect((31, 21, 32, 22), GRN); p.rect((34, 20, 34, 21), GRN)   # butter with herbs
    leaf(p, 9, 30, 9, -7, GRN, LGRN)


def roast_chicken(p):
    table(p, 40, BRN, TAN); p.ell((0, 30, 47, 45), LGREY); p.ell((2, 30, 45, 42), WHT)
    p.ell((6, 9, 40, 37), ORG); p.ell((4, 17, 22, 36), ORG); p.ell((10, 11, 32, 25), GOLD); p.ell((13, 12, 24, 17), YEL)   # the breast
    thick(p, [(30, 27), (38, 20), (42, 11)], RUST, 9); thick(p, [(30, 26), (37, 19), (40, 13)], ORG, 7); thick(p, [(41, 13), (43, 6)], CREAM, 3); p.rect((40, 3, 46, 7), WHT); p.rect((41, 1, 42, 3), WHT); p.rect((44, 1, 45, 3), WHT)   # a leg with its paper frill
    p.arc((11, 20, 27, 34), 20, 200, RUST, 2); p.line([(13, 28), (22, 24)], RUST, 2)                               # the wing
    for x, y in ((6, 36), (16, 39), (38, 38)): p.ell((x - 5, y - 4, x + 5, y + 3), YEL); p.rect((x - 2, y - 2, x, y - 2), WHT); p.rect((x + 1, y, x + 3, y), GOLD)   # potatoes
    lemon(p, 28, 38, 5); leaf(p, 44, 42, -4, -10, GRN); leaf(p, 1, 42, 3, -12, GRN); leaf(p, 21, 44, 0, -9, GRN)
    for x in (10, 19, 28): p.line([(x, 7), (x + 2, 5), (x, 3), (x + 2, 0)], LPURP, 2)                                # steam


def tiramisu(p):
    table(p, 38, BRN, TAN); p.ell((0, 33, 47, 46), BLUE); p.ell((1, 32, 46, 43), WHT)
    p.poly([(4, 16), (31, 16), (31, 38), (4, 38)], CREAM); p.poly([(31, 16), (42, 9), (42, 30), (31, 38)], GOLD)
    for y in (21, 31): p.rect((4, y, 31, y + 4), RUST); [p.rect((x, y, x + 1, y + 4), TAN) for x in range(8, 31, 6)]; p.poly([(31, y), (42, y - 8), (42, y - 4), (31, y + 5)], DBRN)   # coffee-soaked biscuits
    p.poly([(4, 16), (15, 8), (43, 8), (31, 16)], DBRN); p.rect((4, 15, 31, 17), DBRN); [p.rect((x, 18, x + 1, 18 + k % 2), DBRN) for k, x in enumerate(range(6, 30, 4))]
    for x, y in ((14, 12), (20, 10), (27, 13), (33, 10)): p.rect((x, y, x + 1, y), RUST)                              # cocoa
    leaf(p, 24, 10, -7, -7, GRN); leaf(p, 24, 10, 8, -7, GRN); p.circle(24, 10, 2, RED)
    for x, y in ((5, 41), (12, 43), (40, 40)): p.ell((x - 2, y - 2, x + 3, y + 1), DBRN); p.rect((x, y - 1, x + 1, y - 1), TAN)   # coffee beans
    p.ell((36, 36, 45, 42), GREY); p.line([(37, 40), (24, 45)], GREY, 2)


def profiteroles(p):
    table(p, 41, PURP, WHT); p.rect((20, 40, 27, 47), WHT); p.ell((0, 33, 47, 43), WHT); p.ell((2, 33, 45, 40), LPURP)
    for x, y in ((9, 31), (24, 32), (39, 31), (16, 20), (32, 20), (24, 9)):
        p.circle(x, y, 8, BRN); p.circle(x, y, 7, GOLD); p.ell((x - 7, y, x + 7, y + 3), CREAM)                        # puffs with cream inside
        p.chord((x - 7, y - 8, x + 7, y + 6), 180, 360, DBRN); [p.rect((x + a, y - 2, x + a + 1, y + b), DBRN) for a, b in ((-6, 1), (-2, 3), (3, 2), (5, 0))]; p.rect((x - 3, y - 5, x - 1, y - 4), RUST)
    for x, y in ((24, 2), (14, 13), (34, 13), (8, 25), (40, 25), (25, 26)): p.rect((x - 1, y, x, y), LGRN); p.rect((x + 2, y + 1, x + 3, y + 1), LGRN)   # pistachios
    p.circle(4, 39, 3, RED); p.circle(43, 39, 3, RED); leaf(p, 5, 37, 5, -3, GRN); leaf(p, 42, 37, -5, -3, GRN)


def banana_split(p):
    [p.rect((x, 0, x + 3, 47), LBLUE) for x in range(0, 48, 8)]; table(p, 42, CORAL, WHT)
    for x, c, d in ((12, CREAM, WHT), (24, PINK, WHT), (36, BRN, TAN)): p.circle(x, 20, 8, c); p.rect((x - 4, 15, x - 2, 16), d)   # three scoops
    p.poly([(5, 17), (8, 11), (16, 11), (19, 17), (17, 21), (15, 17), (12, 22), (9, 17), (7, 20)], DBRN)               # chocolate over the first
    p.poly([(29, 17), (32, 11), (40, 11), (43, 17), (41, 20), (38, 17), (36, 21), (33, 17), (31, 20)], GOLD)
    for x in (12, 24, 36): p.ell((x - 5, 8, x + 5, 13), WHT); p.ell((x - 3, 5, x + 3, 10), WHT); p.circle(x, 4, 2, RED)   # whipped cream and cherries
    p.line([(13, 2), (17, 0)], DGRN, 1); p.line([(25, 2), (29, 0)], DGRN, 1); p.line([(37, 2), (41, 0)], DGRN, 1)
    thick(p, [(3, 20), (6, 25), (14, 28), (23, 29), (33, 28), (41, 25), (44, 20)], YEL, 7); p.line([(5, 26), (14, 30), (33, 30), (42, 26)], GOLD, 1); p.rect((1, 15, 4, 18), DBRN); p.rect((43, 15, 46, 18), DBRN)   # the banana
    p.poly([(2, 31), (45, 31), (38, 41), (9, 41)], TEAL); p.rect((1, 30, 46, 32), WHT); [p.line([(x, 34), (x + (x - 23) // -6, 39)], WHT, 1) for x in range(9, 42, 6)]; p.rect((17, 41, 30, 44), TEAL); p.rect((12, 44, 35, 46), TEAL)   # a glass boat
    for k, (x, y) in enumerate(((20, 20), (23, 23), (27, 18), (25, 15), (21, 16), (28, 23))): p.rect((x, y, x + 1, y), (RED, YEL, TEAL)[k % 3])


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


if __name__ == '__main__': main(sys.argv[1] if len(sys.argv) > 1 else 'LevelSources/food')

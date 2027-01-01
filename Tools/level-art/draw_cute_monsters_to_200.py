"""Draws the ninety-six pictures that bring the Cute Monsters theme to two hundred levels (LevelSources/cute-monsters), one pixel per cube.

Monsters made of food, monsters that live in the house, monsters of the garden and the weather, monsters with a hobby or a
job, and monsters known by one odd feature, each on a 48 x 48 board.

All of them are this project's own: drawn from simple shapes only, after no game's, cartoon's, film's or toy's monsters (no
outside artwork, no brand, logo or character, and no well-known monster's look). The theme places every picture by its
measured difficulty, not in this order.

    python3 Tools/level-art/draw_cute_monsters_to_200.py LevelSources/cute-monsters

The tools and the colours are picture_kit.py's. Needs Pillow.
"""
import os, sys

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from picture_kit import *


# ---- monsters made of food ----
@art('pancake-stack', 'Pancake Stack Monster', SKY)
def _(p):
    p.rect((0, 37, 47, 47), RED); p.spots([(x, y) for y in (39, 43) for x in range(y % 8 - 3, 48, 8)], WHT, 4, 4)
    p.ell((2, 35, 45, 44), WHT)
    for y in (32, 26, 20, 14): p.rrect((7, y, 40, y + 7), 3, TAN); p.rect((9, y + 5, 38, y + 7), BRN)
    p.ell((8, 9, 39, 19), GOLD); p.rect((12, 15, 15, 27), GOLD); p.rect((30, 15, 34, 23), GOLD); p.rect((22, 15, 25, 20), GOLD)   # syrup
    p.poly([(18, 8), (25, 5), (31, 9), (24, 13)], YEL)                     # butter
    p.eyes(M, 25, 6.5, 4); p.grin(M, 32, 5, 5, False)


@art('cupcake', 'Cupcake Monster', LPURP)
def _(p):
    p.bits(((3, 6), (40, 4), (5, 22), (42, 20), (1, 36), (44, 37)), (WHT, YEL))
    p.poly([(9, 27), (38, 27), (34, 46), (13, 46)], TEAL)
    for x in range(12, 38, 5): p.line([(x, 28), (x + (24 - x) // 6, 45)], MINT, 2)
    for y, w in ((22, 18), (15, 14), (9, 9)): p.rrect((24 - w, y, 23 + w, y + 8), 4, PINK)
    p.circle(M, 6, 4, RED); p.line([(24, 3), (28, 0)], DGRN)
    for x, y in ((11, 25), (34, 26), (14, 18), (33, 17), (18, 12), (29, 11)): p.rect((x, y, x + 1, y + 1), YEL)
    p.eyes(M, 21, 6.5, 4); p.smile(M, 27, 4)


@art('popcorn', 'Popcorn Monster', NAVY)
def _(p):
    p.poly([(8, 22), (39, 22), (35, 47), (12, 47)], WHT)
    for x in (10, 19, 28): p.poly([(x, 22), (x + 4, 22), (x + 4 + (20 - x) // 8, 47), (x + (22 - x) // 6, 47)], RED)
    p.rect((35, 22, 38, 30), RED); p.rect((34, 30, 36, 40), RED)
    for x, y, r in ((10, 19, 5), (18, 21, 5), (28, 21, 5), (37, 19, 5), (14, 12, 5), (23, 13, 6), (33, 12, 5), (19, 6, 4), (28, 6, 4)): p.circle(x, y, r, CREAM)
    for x, y in ((9, 21), (18, 22), (29, 22), (38, 21), (12, 13), (35, 13), (23, 8)): p.rect((x, y, x + 2, y + 1), GOLD)
    for x, y in ((4, 6), (42, 5), (3, 30)): p.circle(x, y, 2, CREAM)
    p.eyes(M, 30, 6.5, 4); p.grin(M, 37, 5, 5, False)


@art('noodle-bowl', 'Noodle Bowl Monster', CORAL)
def _(p):
    p.rect((0, 40, 47, 47), DBRN)
    p.line([(39, 0), (29, 20)], BRN, 2); p.line([(46, 3), (33, 21)], BRN, 2)   # chopsticks
    p.ell((5, 8, 42, 34), YEL)
    for x in range(8, 41, 5): p.line([(x, 12 + abs(x - 24) // 3), (x + 2, 22), (x, 30)], GOLD, 2)
    p.circle(10, 15, 4, WHT); p.circle(10, 15, 2, ORG); p.rect((16, 6, 22, 9), LGRN); p.rect((20, 4, 25, 7), GRN)
    p.chord((3, 10, 44, 46), 0, 180, BLUE); p.rect((3, 26, 44, 29), NAVY); p.rect((16, 44, 31, 46), NAVY)
    p.eyes(M, 20, 6.5, 4); p.cheeks(M, 35, 12, PINK); p.grin(M, 34, 4, 5, False)


@art('avocado', 'Avocado Monster', TAN)
def _(p):
    p.ell((8, 15, 39, 46), DGRN); p.ell((14, 1, 33, 30), DGRN); p.poly([(14, 15), (33, 15), (39, 30), (8, 30)], DGRN)
    p.ell((11, 17, 36, 43), LGRN); p.ell((17, 4, 30, 30), LGRN); p.poly([(17, 15), (30, 15), (36, 30), (11, 30)], LGRN)
    p.ell((16, 26, 31, 41), BRN); p.ell((19, 28, 23, 32), RUST)
    p.line([(9, 26), (2, 20)], DGRN, 3); p.line([(38, 26), (45, 20)], DGRN, 3); p.rect((13, 44, 18, 47), DGRN); p.rect((29, 44, 34, 47), DGRN)
    p.eyes(M, 12, 4.5, 3); p.smile(M, 18, 3); p.rect((22, 0, 25, 1), BRN)


@art('strawberry-beret', 'Strawberry Monster', LBLUE)
def _(p):
    hills(p, 40, GRN, ((8, 14, 3), (40, 12, 3)))
    p.poly([(5, 15), (12, 8), (35, 8), (42, 15), (40, 28), (24, 45), (7, 28)], RED); p.ell((5, 8, 24, 26), RED); p.ell((23, 8, 42, 26), RED)
    for x, y in ((10, 14), (18, 13), (28, 13), (37, 14), (8, 22), (39, 22), (14, 30), (33, 30), (20, 37), (27, 37)): p.rect((x, y, x, y + 1), YEL)
    p.poly([(24, 5), (8, 3), (15, 11), (20, 9), (24, 15), (28, 9), (33, 11), (40, 3)], DGRN); p.rect((23, 0, 25, 6), DGRN)
    p.eyes(M, 21, 6.5, 4); p.grin(M, 28, 5, 5); p.cheeks(M, 27, 11)


@art('taco', 'Taco Monster', TEAL)
def _(p):
    p.rect((0, 41, 47, 47), DGRN); p.ell((4, 7, 43, 40), GRN)
    for x, y, c in ((9, 14, RED), (16, 9, LGRN), (24, 7, RED), (32, 9, LGRN), (39, 15, RED)): p.circle(x, y, 4, c)
    p.chord((2, 10, 45, 68), 180, 360, GOLD); p.rect((2, 36, 45, 42), GOLD); p.spots(((6, 32), (40, 31), (9, 24), (37, 23), (20, 14), (28, 15), (5, 38), (41, 38)), DGOLD)
    p.eyes(M, 24, 8.5, 5); p.grin(M, 31, 7, 7); p.rect((11, 42, 16, 45), BRN); p.rect((31, 42, 36, 45), BRN)


@art('wobbly-jelly', 'Wobbly Jelly Monster', CREAM)
def _(p):
    p.rect((0, 41, 47, 47), TAN); p.ell((2, 36, 45, 46), LGREY); p.ell((5, 36, 42, 43), WHT)
    p.poly([(7, 40), (13, 10), (34, 10), (40, 40)], RED); p.ell((12, 4, 35, 16), CORAL)
    for x in (15, 23, 31): p.line([(x, 12), (x + (x - 23) // 3, 38)], CORAL, 2)
    p.circle(M, 4, 3, DRED); p.line([(3, 15), (1, 20), (3, 25)], ORG); p.line([(44, 15), (46, 20), (44, 25)], ORG); p.line([(7, 12), (5, 17)], ORG); p.line([(40, 12), (42, 17)], ORG)
    p.eyes(M, 22, 5.5, 4); p.grin(M, 29, 5, 5, False)


@art('ice-lolly', 'Ice Lolly Monster', BLUE)
def _(p):
    p.rect((20, 36, 27, 47), TAN); p.rect((20, 36, 22, 47), CREAM)
    p.rrect((9, 1, 38, 38), 12, PINK); p.rect((9, 15, 38, 27), YEL); p.rrect((9, 20, 38, 38), 3, LGRN); p.rect((9, 20, 38, 26), YEL)
    p.rect((13, 9, 14, 34), WHT); p.poly([(34, 1), (38, 1), (38, 11), (33, 8)], BLUE)   # a bite out of it
    p.ell((9, 37, 13, 43), LGRN); p.ell((32, 37, 36, 41), LGRN); p.circle(11, 46, 1, LGRN)
    p.eyes(M, 19, 6.5, 4); p.grin(M, 27, 5, 6); p.bits(((3, 6), (42, 14), (4, 28), (43, 33)), (WHT,))


@art('toast-and-egg', 'Toast Monster', LGRN)
def _(p):
    p.ell((-2, 36, 49, 52), WHT); p.ell((3, 38, 44, 50), LBLUE)
    p.rrect((7, 8, 40, 43), 4, BRN); p.ell((5, 2, 25, 20), BRN); p.ell((22, 2, 42, 20), BRN)
    p.rrect((10, 10, 37, 40), 3, CREAM); p.ell((8, 5, 24, 18), CREAM); p.ell((23, 5, 39, 18), CREAM)
    p.ell((11, 9, 36, 25), WHT); p.ell((27, 16, 38, 29), WHT); p.circle(M, 16, 5, ORG); p.rect((20, 13, 21, 14), YEL)   # an egg for a hat
    p.eyes(M, 30, 6.5, 3); p.smile(M, 35, 3); p.cheeks(M, 34, 10, CORAL); p.line([(7, 28), (2, 24)], BRN, 3); p.line([(40, 28), (45, 24)], BRN, 3)


@art('pickle-jar', 'Pickle Jar Monster', ORG)
def _(p):
    p.rect((0, 42, 47, 47), BRN); p.rrect((8, 9, 39, 45), 6, MINT); p.rect((10, 3, 37, 10), RED); p.rect((10, 6, 37, 7), DRED)
    p.rrect((14, 14, 33, 43), 9, GRN); p.spots(((16, 20), (30, 19), (16, 30), (30, 32), (20, 40), (27, 39), (23, 15)), DGRN)
    p.line([(14, 30), (10, 25)], GRN, 3); p.line([(33, 30), (37, 25)], GRN, 3); p.rect((11, 14, 12, 38), WHT)
    p.eyes(M, 23, 4.5, 4); p.grin(M, 30, 4, 5, False); p.circle(36, 39, 1, WHT); p.circle(35, 15, 1, WHT)


@art('broccoli-hair', 'Broccoli Monster', YEL)
def _(p):
    p.rect((0, 42, 47, 47), ORG); p.poly([(17, 22), (30, 22), (33, 45), (14, 45)], LGRN)
    p.line([(16, 30), (7, 35)], LGRN, 4); p.line([(31, 30), (40, 35)], LGRN, 4); p.circle(6, 35, 3, GRN); p.circle(41, 35, 3, GRN)
    for x, y, r in ((11, 17, 8), (36, 17, 8), (16, 9, 8), (31, 9, 8), (24, 7, 7), (24, 17, 9)): p.circle(x, y, r, GRN)
    for x, y in ((9, 15), (16, 7), (26, 4), (33, 9), (38, 18), (21, 13), (28, 16), (13, 20)): p.rect((x, y, x + 2, y + 1), DGRN)
    p.eyes(M, 29, 4.5, 3); p.grin(M, 35, 4, 4, False)


@art('cherry-twins', 'Cherry Twin Monsters', MINT)
def _(p):
    leaf(p, 25, 4, 19, 4, GRN, DGRN); p.line([(24, 3), (16, 14), (13, 24)], DGRN, 2); p.line([(24, 3), (32, 14), (35, 24)], DGRN, 2)
    p.circle(13, 32, 11, RED); p.circle(35, 32, 11, DRED); p.rect((5, 27, 7, 30), CORAL); p.rect((27, 27, 29, 30), RED)
    p.eyes(13, 31, 4, 3); p.eyes(35, 31, 4, 3, look=(-1, 0)); p.smile(13, 37, 3); p.grin(35, 36, 3, 3, False, CORAL, INK)
    for x in (9, 17, 31, 39): p.rect((x - 1, 42, x + 1, 46), INK)


@art('hatching-egg', 'Hatching Monster', SKY)
def _(p):
    p.rect((0, 40, 47, 47), GOLD); hills(p, 41, GOLD, ((10, 14, 4), (38, 14, 4)))
    for x in range(1, 47, 6): p.line([(x, 47), (x + 4, 40)], DGOLD)
    p.ell((9, 12, 38, 44), WHT); p.ell((12, 8, 35, 34), PURP); p.poly([(9, 28), (14, 24), (18, 29), (23, 24), (28, 29), (33, 24), (38, 28), (38, 35), (9, 35)], WHT)
    for x, y in ((13, 34), (30, 33), (20, 38), (33, 38)): p.ell((x, y, x + 3, y + 3), LBLUE)
    p.poly([(12, 11), (15, 2), (21, 0), (28, 1), (35, 11), (31, 9), (27, 12), (23, 8), (18, 12)], WHT)   # the cap of the shell
    p.eyes(M, 18, 5.5, 4); p.line([(11, 23), (5, 18)], PURP, 3); p.line([(36, 23), (42, 18)], PURP, 3)


@art('sushi-roll', 'Sushi Roll Monster', LPINK)
def _(p):
    p.rect((0, 38, 47, 47), BRN); p.rect((0, 38, 47, 39), DBRN); p.ell((6, 36, 41, 44), DBRN)
    p.rrect((5, 6, 42, 41), 16, INK); p.ell((9, 9, 38, 38), WHT); p.ell((17, 11, 30, 19), CORAL); p.rect((22, 8, 25, 12), GRN)
    for x, y in ((12, 17), (34, 16), (11, 27), (35, 28), (18, 34), (29, 35)): p.rect((x, y, x + 1, y), LGREY)
    p.eyes(M, 24, 6.5, 4, LBLUE); p.grin(M, 30, 4, 4, False); p.rect((11, 42, 15, 45), INK); p.rect((32, 42, 36, 45), INK)
    p.ell((40, 33, 46, 38), LGRN)


@art('toasted-marshmallow', 'Toasted Marshmallow Monster', NAVY)
def _(p):
    p.bits(((4, 4), (40, 3), (44, 15), (7, 17), (30, 2)), (YEL,))
    p.line([(47, 11), (0, 27)], BRN, 3); p.rrect((12, 7, 35, 30), 6, CREAM); p.rrect((12, 22, 35, 30), 5, TAN); p.rect((12, 21, 35, 24), TAN); p.spots(((14, 25), (22, 27), (31, 25)), BRN, 3, 2)
    for x, h, c in ((24, 15, RED), (17, 11, RED), (31, 11, RED), (24, 10, ORG), (19, 6, ORG), (29, 6, ORG), (24, 5, YEL)): p.poly([(x - 6, 44), (x, 44 - h), (x + 6, 44)], c)
    p.line([(8, 46), (39, 42)], DBRN, 3); p.line([(8, 42), (39, 46)], DBRN, 3)
    p.eyes(M, 15, 5.5, 3); p.grin(M, 19, 3, 4, False)


@art('pineapple-hair', 'Pineapple Monster', PURP)
def _(p):
    for dx, h in ((-11, 6), (11, 6), (-7, 2), (7, 2), (0, 0)): p.poly([(20, 16), (24 + dx, h), (27, 16)], GRN)
    for dx, h in ((-5, 7), (5, 7)): p.poly([(22, 17), (24 + dx, h), (26, 17)], LGRN)
    p.ell((9, 13, 38, 46), GOLD)
    for y in range(17, 45, 5):
        for x in range(12 + y // 5 % 2 * 3, 37, 6):
            if ((x - 23.5) / 12) ** 2 + ((y - 29.5) / 14) ** 2 < 1: p.rect((x, y, x + 1, y + 1), ORG)
    p.ell((14, 20, 33, 39), GOLD); p.eyes(M, 26, 5.5, 4, look=(0, 1)); p.grin(M, 33, 5, 5)
    p.line([(9, 31), (3, 36)], DGOLD, 3); p.line([(38, 31), (44, 36)], DGOLD, 3)


@art('pretzel-arms', 'Pretzel Monster', GRN)
def _(p):
    p.rect((0, 0, 47, 3), DGRN); p.rect((0, 44, 47, 47), DGRN)
    thick(p, [(24, 40), (10, 32), (6, 20), (12, 9), (20, 11), (26, 24), (36, 38)], RUST, 7); thick(p, [(23, 40), (37, 32), (41, 20), (35, 9), (27, 11), (21, 24), (11, 38)], RUST, 7)
    thick(p, [(11, 38), (24, 42), (36, 38)], RUST, 7)
    for x, y in ((6, 24), (9, 12), (17, 8), (30, 8), (38, 13), (41, 24), (15, 40), (32, 40), (24, 42)): p.rect((x, y, x + 1, y + 1), WHT)
    p.ell((15, 15, 32, 31), RUST); p.eyes(M, 21, 4.5, 3); p.smile(M, 27, 3)


# ---- monsters of the house ----
@art('teapot', 'Teapot Monster', CREAM)
def _(p):
    p.floor(39, BRN, DBRN, 12); p.arc((32, 15, 46, 35), 250, 110, BLUE, 4); p.poly([(13, 32), (1, 18), (6, 15), (15, 24)], BLUE)
    p.ell((8, 12, 39, 43), BLUE); p.ell((14, 8, 33, 16), NAVY); p.circle(M, 6, 2, NAVY)
    for x, y in ((3, 10), (6, 5), (2, 1)): p.ell((x - 1, y - 1, x + 2, y + 2), WHT)
    p.ell((12, 15, 17, 21), SKY); p.eyes(M, 23, 6.5, 4); p.smile(M, 30, 4); p.cheeks(M, 29, 11)


@art('mop-hair', 'Mop-Haired Monster', LBLUE)
def _(p):
    p.floor(36, TEAL, None); p.ell((2, 38, 45, 47), SKY); p.rect((22, 0, 25, 9), BRN)
    p.ell((9, 7, 38, 32), CREAM)
    for i, x in enumerate(range(5, 43, 5)): p.rrect((x, 14, x + 4, 40 + i % 2 * 3), 2, CREAM if i % 2 else TAN)
    p.rect((13, 9, 34, 11), RED); p.ell((14, 20, 33, 37), LGRN); p.eyes(M, 26, 4.5, 3); p.grin(M, 31, 3, 4, False)


@art('laundry-basket', 'Laundry Basket Monster', LPURP)
def _(p):
    p.rect((0, 41, 47, 47), PURP); p.ell((6, 6, 41, 32), GRN); p.poly([(8, 14), (5, 3), (16, 9)], GRN); p.poly([(39, 14), (42, 3), (31, 9)], GRN)
    p.poly([(13, 7), (22, 2), (36, 5), (37, 11), (26, 9), (14, 13)], RED); p.rect((19, 4, 22, 8), WHT); p.rect((28, 4, 31, 8), WHT)   # a sock on its head
    p.eyes(M, 18, 6.5, 4)
    p.poly([(4, 25), (43, 25), (39, 45), (8, 45)], GOLD); p.rect((3, 24, 44, 27), DGOLD)
    for y in (31, 37): p.spots([(x, y) for x in range(9, 38, 6)], DBRN, 3, 3)
    p.ell((5, 22, 13, 29), GRN); p.ell((34, 22, 42, 29), GRN); p.poly([(16, 24), (26, 24), (24, 36), (18, 34)], SKY)


@art('bubble-bath', 'Bubble Bath Monster', PINK)
def _(p):
    for y in range(0, 30, 8): p.rect((0, y, 47, y), LPINK)
    for x in range(7, 48, 8): p.rect((x, 0, x, 30), LPINK)
    p.rect((0, 42, 47, 47), TEAL); p.ell((10, 7, 37, 40), ORG); p.poly([(13, 12), (10, 3), (19, 8)], ORG); p.poly([(34, 12), (37, 3), (28, 8)], ORG)
    p.eyes(M, 17, 5.5, 4); p.grin(M, 23, 4, 4, False, CORAL)
    p.rrect((2, 27, 45, 43), 6, WHT); p.rect((1, 27, 46, 29), LGREY); p.rect((7, 43, 11, 46), DGOLD); p.rect((36, 43, 40, 46), DGOLD)
    for x, y, r in ((7, 25, 4), (14, 27, 3), (33, 26, 4), (41, 24, 4), (24, 28, 3), (20, 5, 4), (27, 4, 4), (24, 2, 3)): p.circle(x, y, r, LBLUE)
    p.circle(4, 12, 2, LBLUE); p.circle(43, 9, 3, LBLUE)


@art('alarm-clock', 'Alarm Clock Monster', DPURP)
def _(p):
    p.rect((0, 41, 47, 47), BRN); p.ell((5, 2, 18, 13), GOLD); p.ell((29, 2, 42, 13), GOLD); p.rect((22, 1, 25, 8), LGREY)
    p.line([(12, 38), (7, 44)], GOLD, 4); p.line([(35, 38), (40, 44)], GOLD, 4)
    p.circle(M, 24, 18, RED); p.circle(M, 24, 14, WHT)
    for x, y in ((23, 11), (23, 36), (11, 23), (35, 23)): p.rect((x, y, x + 1, y + 1), INK)
    p.eyes(M, 20, 5.5, 3, LBLUE); p.line([(24, 26), (24, 20)], INK, 2); p.grin(M, 28, 5, 5); p.line([(3, 14), (1, 10)], YEL, 2); p.line([(44, 14), (46, 10)], YEL, 2)


@art('pillow-fort', 'Pillow Fort Monster', NAVY)
def _(p):
    p.bits(((4, 3), (42, 5), (24, 1)), (YEL,)); p.floor(40, PURP)
    p.poly([(24, 3), (46, 22), (46, 26), (2, 26), (2, 22)], LPINK); p.poly([(24, 3), (31, 26), (17, 26)], PINK)
    p.rect((4, 26, 43, 42), DPURP); p.ell((12, 19, 35, 44), LGRN); p.poly([(14, 24), (12, 16), (20, 20)], LGRN); p.poly([(33, 24), (35, 16), (27, 20)], LGRN)
    p.eyes(M, 28, 5.5, 3); p.smile(M, 33, 3)
    for x, c in ((1, SKY), (33, SKY)): p.rrect((x, 29, x + 13, 37), 3, c); p.rrect((x, 37, x + 13, 46), 3, CREAM)
    p.rrect((15, 39, 32, 47), 3, RED)


@art('rainy-umbrella', 'Umbrella Monster', SKY)
def _(p):
    p.spots([(x, y) for x, y in ((2, 3), (12, 0), (42, 2), (34, 0), (1, 26), (45, 27), (6, 35), (41, 37), (2, 43))], BLUE, 1, 3)
    p.ell((4, 40, 43, 47), BLUE); p.chord((3, 3, 44, 41), 180, 360, RED)
    for x in (3, 13, 24, 34): p.chord((x, 18, x + 10, 27), 180, 360, SKY)
    p.chord((16, 3, 31, 41), 180, 360, YEL); p.chord((16, 18, 31, 27), 180, 360, SKY); p.rect((23, 1, 24, 4), DBRN)
    p.ell((12, 22, 35, 44), TEAL); p.eyes(M, 29, 5.5, 4); p.smile(M, 35, 3); p.ell((11, 41, 20, 46), YEL); p.ell((27, 41, 36, 46), YEL)


@art('mailbox', 'Mailbox Monster', LGRN)
def _(p):
    hills(p, 38, GRN, ((8, 16, 4), (40, 14, 3))); p.cloud(9, 8); p.cloud(40, 5)
    p.rect((20, 34, 27, 46), BRN); p.rrect((6, 9, 41, 37), 9, RED); p.rect((6, 22, 41, 37), RED); p.rect((41, 12, 43, 24), DRED); p.rect((43, 12, 47, 17), YEL)
    p.rect((11, 25, 36, 34), DRED); p.poly([(14, 27), (33, 24), (34, 37), (16, 39)], WHT); p.line([(14, 27), (25, 33), (33, 24)], LGREY)   # a letter in its mouth
    p.eyes(M, 17, 7.5, 4); p.rect((4, 37, 9, 41), DRED); p.rect((38, 37, 43, 41), DRED)


@art('little-suitcase', 'Suitcase Monster', GOLD)
def _(p):
    p.floor(40, DGREY); p.rect((0, 40, 47, 41), LGREY); p.arc((16, 1, 31, 17), 180, 360, DBRN, 3)
    p.rrect((5, 9, 42, 42), 5, BRN); p.rect((5, 23, 42, 26), DBRN)
    for x in (9, 35): p.rect((x, 9, x + 3, 42), TAN)
    p.rect((20, 31, 27, 37), TEAL); p.circle(31, 34, 2, RED); p.star(17, 35, 3, YEL)
    p.eyes(M, 16, 6.5, 4); p.rect((13, 24, 34, 27), DRED); p.spots([(x, 24) for x in range(14, 34, 5)], WHT, 3, 2); p.circle(10, 45, 2, INK); p.circle(37, 45, 2, INK)


@art('boom-box', 'Boom Box Monster', TEAL)
def _(p):
    p.rect((0, 42, 47, 47), DGRN); p.arc((9, 2, 38, 24), 180, 360, DGREY, 3); p.rrect((2, 12, 45, 42), 4, CORAL)
    for x in (12, 35): p.circle(x, 27, 8, INK); p.circle(x, 27, 6, WHT); p.circle(x, 27, 3, INK); p.rect((x - 2, 25, x - 1, 26), WHT)
    p.rect((20, 15, 27, 19), YEL); p.rect((21, 22, 26, 32), LGREY)
    p.grin(M, 34, 7, 6); p.spots(((5, 15), (10, 15), (37, 15), (41, 15)), RED, 3, 2); p.line([(32, 12), (44, 1)], DGREY); p.rect((43, 0, 45, 2), RED)
    p.rect((7, 43, 12, 45), DGREY); p.rect((35, 43, 40, 45), DGREY)


@art('warm-sweater', 'Sweater Monster', LBLUE)
def _(p):
    p.ell((3, 40, 44, 54), WHT); p.bits(((4, 5), (40, 7), (8, 17), (43, 24), (2, 30), (22, 1)), (WHT,))
    p.ell((9, 4, 38, 30), LPURP); p.ell((3, 8, 13, 18), LPURP); p.ell((34, 8, 44, 18), LPURP); p.ell((5, 10, 11, 16), PINK); p.ell((36, 10, 42, 16), PINK)
    p.rrect((8, 25, 39, 47), 6, RED); p.line([(10, 31), (4, 42)], RED, 6); p.line([(37, 31), (43, 42)], RED, 6); p.rect((12, 23, 35, 27), DRED)
    for x in range(10, 38, 6): p.poly([(x, 36), (x + 2, 33), (x + 5, 36), (x + 2, 39)], WHT)
    p.rect((9, 43, 38, 44), DRED); p.eyes(M, 14, 5.5, 3); p.smile(M, 19, 3)


@art('toothbrush-time', 'Toothbrushing Monster', MINT)
def _(p):
    p.rect((0, 38, 47, 47), WHT); p.rect((0, 38, 47, 39), TEAL)
    p.rrect((8, 7, 39, 47), 14, SKY); p.poly([(12, 13), (8, 2), (19, 8)], SKY); p.poly([(35, 13), (39, 2), (28, 8)], SKY)
    p.eyes(M, 17, 5.5, 4); p.rrect((13, 25, 34, 36), 4, DRED); p.rect((15, 25, 32, 28), WHT); p.rect((15, 33, 32, 35), WHT)
    for x in (18, 22, 26, 30): p.rect((x, 25, x, 28), TEAL)
    p.rect((26, 29, 46, 31), RED); p.rect((23, 27, 29, 31), LGRN); p.ell((40, 26, 47, 35), SKY)
    for x, y in ((13, 36), (20, 38), (31, 37)): p.circle(x, y, 2, WHT)


@art('dust-bunny', 'Dust Bunny Monster', TAN)
def _(p):
    p.floor(33, BRN, DBRN, 12); p.ell((5, 41, 42, 46), DBRN)
    p.rrect((12, 0, 18, 22), 3, GREY); p.rrect((29, 0, 35, 22), 3, GREY); p.rect((14, 3, 16, 18), ROSE); p.rect((31, 3, 33, 18), ROSE)
    p.shag(24, 29, 19, 16, 15, 4, GREY); p.ell((12, 19, 35, 39), LGREY)
    p.eyes(M, 26, 5.5, 3); p.rect((22, 30, 25, 31), ROSE); p.smile(M, 33, 3); p.circle(4, 29, 2, GREY); p.circle(44, 38, 2, GREY); p.circle(42, 12, 1, GREY)


@art('tissue-box', 'Tissue Box Monster', YEL)
def _(p):
    p.rect((0, 41, 47, 47), ORG); p.poly([(14, 20), (9, 7), (18, 10), (23, 1), (29, 9), (38, 5), (33, 20)], WHT); p.line([(20, 12), (22, 19)], LGREY); p.line([(30, 11), (27, 19)], LGREY)
    p.rect((4, 19, 43, 43), SKY); p.rect((4, 19, 43, 22), BLUE); p.ell((13, 17, 34, 23), NAVY); p.poly([(15, 20), (20, 12), (29, 12), (32, 20)], WHT)
    for x, y in ((7, 26), (39, 26), (7, 37), (39, 37), (23, 40)): p.circle(x, y, 1, WHT)
    p.eyes(M, 29, 8.5, 4); p.circle(M, 34, 3, RED); p.smile(M, 39, 3); p.line([(4, 32), (0, 27)], BLUE, 3); p.line([(43, 32), (47, 27)], BLUE, 3)


@art('soap-bubbles', 'Soap Bar Monster', BLUE)
def _(p):
    p.ell((4, 38, 43, 47), NAVY); p.rrect((5, 16, 42, 42), 9, LPINK); p.rrect((8, 18, 39, 24), 3, WHT)
    for x, y, r in ((8, 11, 6), (20, 7, 5), (39, 10, 7), (30, 3, 3), (4, 27, 3), (45, 29, 3)): p.circle(x, y, r, LBLUE); p.rect((x - r // 2, y - r // 2, x - r // 2 + 1, y - r // 2 + 1), WHT)
    p.eyes(M, 27, 7.5, 4); p.grin(M, 33, 5, 5); p.cheeks(M, 33, 13, PINK)


@art('button-box', 'Button-Eyed Ragdoll Monster', GOLD)
def _(p):
    p.rect((0, 40, 47, 47), DGOLD)
    for x in (10, 32): p.rrect((x, 30, x + 6, 46), 2, CORAL)
    p.line([(13, 26), (4, 34)], CORAL, 5); p.line([(34, 26), (43, 34)], CORAL, 5); p.rrect((12, 21, 35, 41), 5, TEAL)
    p.ell((8, 4, 39, 30), CREAM)
    for k in range(8): x = 9 + k * 4; p.line([(x, 11 - min(k, 7 - k) * 2), (x - 2 + k // 2, 4 - min(k, 7 - k))], DRED, 3)
    for x, c in ((16, BLUE), (31, RED)): p.circle(x, 16, 4, c); p.dots(((x - 1, 15), (x + 1, 15), (x - 1, 17), (x + 1, 17)), WHT)
    p.line([(17, 24), (30, 24)], DRED); p.spots([(x, 23) for x in (18, 21, 24, 27)], DRED, 1, 3); p.rect((27, 30, 32, 35), YEL)


@art('cushion-pile', 'Sofa Monster', MINT)
def _(p):
    p.floor(41, TAN); p.rrect((5, 8, 42, 34), 7, PURP); p.rrect((9, 26, 38, 42), 3, LPURP); p.rrect((1, 20, 10, 43), 4, DPURP); p.rrect((37, 20, 46, 43), 4, DPURP)
    p.rect((3, 43, 8, 46), DBRN); p.rect((39, 43, 44, 46), DBRN); p.eyes(M, 18, 6.5, 5, look=(0, 1)); p.grin(M, 28, 9, 9); p.poly([(28, 26), (36, 24), (38, 32), (30, 34)], GOLD)


# ---- monsters of the garden and the weather ----
@art('cactus-flower', 'Cactus Monster', ORG)
def _(p):
    p.sun(39, 9, 6); p.rect((0, 38, 47, 47), GOLD); p.ell((-6, 34, 20, 48), GOLD)
    p.rrect((14, 9, 33, 46), 9, GRN); p.line([(14, 30), (6, 30), (6, 20)], GRN, 6); p.circle(6, 19, 3, GRN); p.line([(33, 26), (41, 26), (41, 17)], GRN, 6); p.circle(41, 17, 3, GRN)
    for x, y in ((17, 15), (30, 14), (17, 36), (30, 37), (23, 41), (5, 24), (41, 21)): p.rect((x, y, x, y + 2), DGRN)
    for dx, dy in ((-4, 0), (4, 0), (0, -3), (-3, 3), (3, 3)): p.circle(24 + dx, 6 + dy, 2, PINK)
    p.circle(24, 6, 1, YEL); p.eyes(M, 21, 4.5, 4); p.grin(M, 28, 4, 5)


@art('lily-pad-hat', 'Pond Monster', DGRN)
def _(p):
    p.ell((-14, 20, 62, 60), TEAL); p.ell((2, 38, 15, 43), LGRN); p.ell((35, 41, 47, 46), LGRN)
    p.ell((8, 12, 39, 46), BLUE); p.rect((4, 38, 43, 47), TEAL); p.ell((3, 7, 44, 17), LGRN)
    for dx in (-5, 0, 5): p.poly([(20 + dx, 9), (22 + dx * 2, 1) if dx else (23, -1), (26 + dx, 9)], LPINK)
    p.rect((20, 6, 26, 8), PINK); p.eyes(M, 24, 6.5, 5); p.smile(M, 33, 5); p.line([(1, 41), (9, 39)], LBLUE); p.line([(36, 38), (46, 39)], LBLUE); p.rect((10, 17, 11, 20), LGRN); p.rect((34, 17, 35, 22), LGRN)


@art('little-yeti', 'Little Yeti Monster', BLUE)
def _(p):
    p.bits(((4, 5), (41, 3), (6, 22), (42, 19), (22, 1)), (WHT,)); hills(p, 41, LBLUE, ((8, 14, 4), (40, 14, 4)))
    p.shag(24, 26, 19, 21, 18, 3, WHT); p.ell((12, 14, 35, 33), SKY); p.poly([(12, 9), (7, 1), (17, 5)], NAVY); p.poly([(35, 9), (40, 1), (30, 5)], NAVY)
    p.eyes(M, 21, 5.5, 3); p.grin(M, 26, 5, 5, False); p.fangs(M, 26, 3.5); p.ell((9, 42, 20, 47), SKY); p.ell((27, 42, 38, 47), SKY); p.circle(41, 29, 4, WHT); p.circle(6, 29, 4, WHT)


@art('autumn-leaf-pile', 'Leaf Pile Monster', SKY)
def _(p):
    p.rect((0, 42, 47, 47), GRN); p.ell((3, 12, 44, 60), ORG); p.rect((0, 46, 47, 47), GRN)
    for i, (x, y) in enumerate(((7, 31), (13, 20), (24, 12), (34, 19), (41, 30), (5, 41), (16, 41), (31, 42), (43, 41), (18, 15), (39, 24))):
        leaf(p, x - 4, y + 2, 9, (-4, 3, -2)[i % 3], (RED, GOLD, RUST)[i % 3])
    p.eyes(M, 26, 6.5, 5, YEL); p.grin(M, 34, 5, 5, False, None, DBRN); leaf(p, 4, 9, 8, 4, GOLD); leaf(p, 36, 5, 8, 3, RED)


@art('acorn-cap', 'Acorn-Capped Monster', LGRN)
def _(p):
    p.ell((-10, 34, 30, 60), GRN); p.ell((20, 36, 60, 60), GRN); p.ell((11, 12, 36, 44), GOLD)
    p.chord((6, 3, 41, 36), 180, 360, BRN); p.rrect((5, 16, 42, 21), 2, BRN); p.line([(24, 5), (27, 0)], DBRN, 3)
    for y in (8, 13, 18): p.spots([(x, y) for x in range(9 + (18 - y) // 2 + y % 2 * 2, 39 - (18 - y) // 2, 5)], DBRN)
    p.eyes(M, 27, 5.5, 4); p.grin(M, 34, 4, 4); p.line([(12, 32), (5, 37)], DGOLD, 3); p.line([(35, 32), (42, 37)], DGOLD, 3); p.rect((16, 43, 20, 46), DGOLD); p.rect((27, 43, 31, 46), DGOLD)


@art('sunflower-mane', 'Sunflower Monster', BLUE)
def _(p):
    p.rect((0, 42, 47, 47), GRN); p.rect((22, 30, 25, 47), DGRN); leaf(p, 23, 45, -17, -7, LGRN); leaf(p, 24, 45, 17, -7, LGRN)
    for k in range(14): a = k * math.pi / 7; leaf(p, 24 + 9 * math.cos(a), 19 + 9 * math.sin(a), 11 * math.cos(a), 11 * math.sin(a), YEL if k % 2 else GOLD)
    p.circle(M, 19, 12, BRN); p.eyes(M, 17, 5.5, 4); p.grin(M, 23, 5, 5)


@art('seaweed-wig', 'Seaweed-Haired Monster', BLUE)
def _(p):
    p.rect((0, 41, 47, 47), TAN); p.ell((10, 11, 37, 46), CORAL)
    for x0, x1, y in ((23, 3, 34), (21, 8, 41), (18, 1, 20), (26, 44, 34), (28, 39, 41), (30, 46, 20)):
        p.line([(x0, 8), ((x0 + x1) // 2, 11), (x1 + (24 - x1) // 5, y // 2 + 4), (x1, y)], DGRN if y == 41 else GRN, 4)
    p.ell((13, 5, 34, 15), GRN); p.star(33, 8, 5, YEL)
    p.eyes(M, 24, 5.5, 4); p.smile(M, 32, 3); p.cheeks(M, 30, 9, PINK)
    for x, y, r in ((6, 6, 2), (11, 2, 1), (43, 9, 2), (40, 3, 1)): p.circle(x, y, r, LBLUE)


@art('puffball', 'Dandelion-Puff Monster', TEAL)
def _(p):
    p.rect((0, 43, 47, 47), GRN); p.rect((22, 34, 25, 47), LGRN)
    for k in range(16): a = k * math.pi / 8; x, y = 24 + 19 * math.cos(a), 20 + 19 * math.sin(a); p.line([(24, 20), (x, y)], MINT, 1); p.circle(round(x), round(y), 1, WHT)
    p.circle(M, 20, 13, WHT); p.eyes(M, 18, 5.5, 3, SKY); p.smile(M, 24, 3); p.cheeks(M, 23, 9, LPINK)


@art('crescent-nap', 'Moon Hammock Monster', NAVY)
def _(p):
    p.bits(((5, 6), (40, 8), (44, 30), (34, 2), (20, 4)), (WHT,)); p.circle(22, 25, 20, YEL); p.circle(30, 19, 17, NAVY)
    p.ell((16, 21, 38, 39), LPURP); p.poly([(19, 25), (17, 16), (25, 21)], LPURP); p.poly([(35, 25), (38, 16), (30, 21)], LPURP); p.shut(27, 29, 5, INK, -1); p.smile(27, 33, 2, d=1)
    p.chord((9, 20, 41, 46), 15, 170, RED); p.line([(11, 37), (39, 37)], WHT, 2); p.line([(37, 11), (42, 11), (37, 16), (42, 16)], WHT); p.line([(31, 6), (34, 6), (31, 9), (34, 9)], WHT)


@art('rainbow-stripes', 'Rainbow-Bellied Monster', WHT)
def _(p):
    p.rect((0, 0, 47, 47), SKY); p.cloud(8, 41, WHT, 1); p.cloud(39, 41, WHT, 1); p.cloud(7, 8); p.ell((0, 42, 47, 54), WHT)
    p.ell((7, 6, 40, 46), BLUE)
    for r, c in ((14, RED), (11, ORG), (8, YEL), (5, GRN), (2, PURP)): p.chord((24 - r, 40 - r, 23 + r, 40 + r), 180, 360, c)
    p.rect((10, 41, 37, 44), BLUE); p.poly([(13, 11), (9, 1), (20, 7)], BLUE); p.poly([(34, 11), (38, 1), (27, 7)], BLUE)
    p.eyes(M, 15, 6.5, 4); p.smile(M, 22, 3)


@art('raindrop-tears', 'Raindrop Monster', GREY)
def _(p):
    p.ell((-4, -8, 22, 9), LGREY); p.ell((16, -10, 52, 8), LGREY); p.ell((6, 40, 41, 47), BLUE)
    p.poly([(24, 3), (38, 25), (9, 25)], SKY); p.ell((8, 15, 39, 44), SKY); p.ell((13, 21, 17, 29), WHT)
    for x, y in ((3, 14), (43, 12), (5, 28), (44, 27), (2, 40), (40, 36)): p.rect((x, y, x + 1, y + 3), BLUE)
    p.eyes(M, 27, 5.5, 4); p.grin(M, 34, 4, 5); p.cheeks(M, 33, 10)


@art('storm-cloud', 'Thundercloud Monster', DPURP)
def _(p):
    for x in (6, 42): p.poly([(x + 2, 29), (x - 3, 38), (x, 38), (x - 2, 46), (x + 4, 35), (x + 1, 35), (x + 4, 29)], YEL)
    p.poly([(25, 30), (18, 40), (23, 40), (20, 47), (30, 37), (25, 37), (30, 30)], YEL)
    for x, y, r in ((10, 22, 9), (38, 22, 9), (18, 13, 10), (31, 14, 10), (24, 23, 11)): p.circle(x, y, r, GREY)
    p.rect((16, 9, 20, 10), LGREY); p.rect((11, 14, 13, 15), LGREY)
    p.eyes(M, 20, 6.5, 4); p.line([(12, 13), (20, 17)], INK, 2); p.line([(35, 13), (27, 17)], INK, 2); p.smile(M, 30, 4, d=-2)


@art('snowball-trio', 'Snowball Stack Monster', NAVY)
def _(p):
    p.bits(((3, 9), (8, 23), (41, 6), (44, 24), (38, 15), (12, 3)), (WHT,)); p.rect((0, 42, 47, 47), LBLUE)
    p.circle(M, 34, 12, WHT); p.circle(M, 19, 9, WHT); p.ell((17, 4, 30, 14), WHT); p.rect((15, 25, 32, 28), RED); p.rect((29, 27, 33, 37), RED)
    p.line([(13, 27), (4, 20)], BRN, 2); p.line([(34, 27), (43, 20)], BRN, 2); p.line([(6, 22), (2, 23)], BRN); p.line([(41, 22), (45, 23)], BRN)
    p.eyes(M, 17, 3.5, 3, SKY); p.poly([(23, 20), (24, 22), (32, 22)], ORG); p.poly([(17, 9), (10, 1), (22, 5)], PURP); p.poly([(30, 9), (37, 1), (25, 5)], PURP); p.spots(((23, 33), (23, 39)), INK)


@art('sprouting-head', 'Seedling Monster', CREAM)
def _(p):
    p.rect((0, 32, 47, 47), BRN); p.spots(((4, 36), (41, 38), (9, 44), (37, 45), (44, 43)), DBRN, 3, 2)
    p.ell((9, 17, 38, 43), TAN); p.rect((23, 5, 24, 18), GRN); leaf(p, 23, 8, -15, -4, GRN, DGRN); leaf(p, 24, 8, 15, -4, GRN, DGRN)
    p.eyes(M, 26, 6.5, 5); p.smile(M, 35, 3); p.line([(14, 41), (10, 47)], TAN, 2); p.line([(33, 41), (37, 47)], TAN, 2); p.line([(24, 42), (24, 47)], TAN, 2)
    p.sun(5, 5, 4, ORG)


@art('beehive-body', 'Beehive Monster', SKY)
def _(p):
    p.rect((0, 0, 47, 4), GRN); p.ell((-6, -6, 16, 9), DGRN); p.ell((34, -6, 54, 9), DGRN)
    for y, w in ((6, 9), (12, 14), (19, 17), (27, 17), (34, 13), (40, 8)): p.rrect((24 - w, y, 23 + w, y + 6), 3, GOLD); p.rect((26 - w, y + 6, 21 + w, y + 6), DGOLD)
    p.eyes(M, 20, 6.5, 5); p.circle(M, 34, 5, DBRN)
    for x, y in ((3, 16), (41, 11), (40, 38), (4, 38)): p.ell((x - 1, y - 3, x + 3, y), WHT); p.rect((x - 1, y, x + 4, y + 2), YEL); p.rect((x + 1, y, x + 1, y + 2), INK); p.rect((x + 4, y, x + 4, y + 2), INK)


@art('caterpillar-long', 'Caterpillar Monster', MINT)
def _(p):
    p.line([(0, 41), (47, 37)], BRN, 4); leaf(p, 30, 39, 15, -14, DGRN)
    for x, y, c in ((42, 30, TEAL), (35, 24, LGRN), (28, 29, TEAL), (22, 33, LGRN)): p.circle(x, y, 7, c); p.rect((x - 3, y + 6, x - 2, y + 9), DBRN); p.rect((x + 2, y + 6, x + 3, y + 9), DBRN)
    p.line([(8, 14), (4, 3)], DBRN); p.line([(18, 14), (22, 3)], DBRN); p.circle(4, 3, 2, RED); p.circle(22, 3, 2, RED)
    p.circle(13, 22, 12, TEAL); p.eyes(13, 20, 5, 4); p.grin(13, 26, 5, 5)


# ---- monsters with a hobby or a job ----
@art('skateboard-trick', 'Skateboarding Monster', CORAL)
def _(p):
    p.rect((0, 38, 47, 47), GREY); p.poly([(47, 20), (47, 47), (26, 47), (36, 41), (42, 32)], DGREY)
    p.ell((11, 7, 34, 34), GRN); p.line([(13, 22), (4, 15)], GRN, 4); p.line([(32, 22), (41, 14)], GRN, 4); p.line([(18, 31), (15, 37)], GRN, 4); p.line([(28, 31), (31, 36)], GRN, 4)
    p.chord((12, 4, 33, 22), 180, 360, BLUE); p.rect((30, 11, 38, 13), BLUE); p.line([(7, 37), (38, 37)], YEL, 3); p.line([(4, 34), (7, 37)], YEL, 3); p.line([(41, 34), (38, 37)], YEL, 3)
    p.circle(13, 41, 2, INK); p.circle(32, 41, 2, INK); p.eyes(22.5, 17, 4.5, 3); p.grin(22.5, 23, 4, 4)


@art('surf-wave', 'Surfing Monster', YEL)
def _(p):
    p.sun(40, 8, 6, ORG); p.poly([(0, 14), (8, 9), (17, 13), (20, 21), (14, 18), (10, 22), (14, 32), (47, 38), (47, 47), (0, 47)], BLUE)
    p.line([(0, 15), (8, 10), (17, 14), (20, 21)], WHT, 2); p.line([(6, 20), (9, 32), (22, 39)], SKY, 2); p.line([(3, 28), (8, 40), (26, 44)], SKY, 2)
    p.poly([(15, 32), (22, 31), (44, 37), (40, 40), (20, 37)], RED); p.line([(18, 33), (41, 38)], WHT)
    p.ell((21, 9, 40, 31), PURP); p.line([(23, 20), (14, 24)], PURP, 3); p.line([(38, 20), (45, 15)], PURP, 3); p.line([(25, 29), (24, 33)], PURP, 4); p.line([(34, 29), (37, 35)], PURP, 4)
    p.eyes(30, 17, 4, 3); p.grin(30, 23, 4, 4); p.poly([(23, 12), (22, 5), (28, 9)], PURP); p.poly([(37, 12), (39, 5), (33, 9)], PURP)


@art('drum-solo', 'Drumming Monster', DPURP)
def _(p):
    p.poly([(12, 0), (20, 0), (34, 47), (0, 47)], PURP); p.ell((12, 3, 35, 28), ORG); p.line([(14, 20), (5, 15)], ORG, 4); p.line([(33, 20), (42, 15)], ORG, 4)
    for k in range(5): p.poly([(13 + k * 4, 8), (14 + k * 5 - 1, -1), (18 + k * 4, 7)], LGRN)
    p.line([(4, 14), (13, 27)], TAN, 2); p.line([(43, 14), (34, 27)], TAN, 2)
    p.ell((3, 24, 18, 31), GOLD); p.ell((29, 24, 44, 31), GOLD); p.rrect((11, 26, 36, 47), 9, RED); p.ell((14, 27, 33, 46), WHT); p.star(24, 37, 7, BLUE)
    p.eyes(M, 13, 5.5, 3); p.grin(M, 19, 5, 4)


@art('space-walk', 'Astronaut Monster', INK)
def _(p):
    p.bits(((3, 4), (42, 6), (6, 38), (44, 30), (38, 43), (20, 1)), (WHT,)); p.circle(3, 47, 11, GOLD); p.ell((-10, 41, 20, 45), ORG)
    p.rrect((13, 28, 34, 44), 5, WHT); p.line([(14, 32), (5, 26)], WHT, 5); p.line([(33, 32), (42, 38)], WHT, 5); p.circle(5, 26, 2, RED); p.circle(42, 38, 2, RED)
    p.rect((14, 43, 20, 46), RED); p.rect((27, 43, 33, 46), RED); p.circle(M, 18, 14, WHT); p.circle(M, 18, 11, NAVY); p.ell((15, 11, 32, 28), TEAL)
    p.eyes(M, 18, 4.5, 3); p.smile(M, 24, 2); p.rect((20, 33, 27, 37), BLUE); p.rect((17, 34, 18, 35), YEL); p.line([(16, 11), (19, 9)], SKY)


@art('pirate-parrot', 'Pirate Monster', SKY)
def _(p):
    p.rect((0, 36, 47, 47), BLUE); p.rect((0, 41, 47, 47), BRN); p.ell((9, 11, 38, 44), LGRN); p.poly([(3, 15), (9, 5), (24, 1), (38, 5), (44, 15)], INK)
    p.circle(M, 8, 3, WHT); p.rect((22, 9, 25, 12), WHT); p.rect((3, 14, 44, 16), DGOLD)
    p.eyes(16, 23, 0, 4); p.circle(31, 23, 4, INK); p.line([(10, 17), (38, 25)], INK); p.grin(M, 30, 6, 6); p.rect((20, 30, 22, 31), GOLD)
    p.rect((9, 38, 38, 42), RED); p.line([(37, 35), (44, 30)], LGRN, 4); p.line([(45, 20), (45, 31)], LGREY, 2); p.rect((43, 30, 47, 31), GOLD)


@art('star-wizard', 'Wizard Monster', NAVY)
def _(p):
    p.poly([(24, 0), (38, 19), (9, 19)], BLUE); p.rect((4, 18, 43, 21), SKY); p.star(24, 11, 5, YEL); p.rect((15, 15, 16, 16), YEL); p.rect((31, 15, 32, 16), YEL)
    p.ell((11, 17, 36, 46), PINK); p.rect((4, 18, 43, 21), SKY); p.poly([(13, 32), (34, 32), (24, 47)], WHT); p.eyes(M, 26, 5.5, 4); p.smile(M, 33, 3)
    p.line([(37, 34), (43, 20)], BRN, 2); p.star(43, 13, 5, YEL); p.ell((34, 32, 40, 37), PINK); p.bits(((4, 6), (7, 34), (36, 4), (4, 44), (41, 42)), (LPURP,))


@art('soup-chef', 'Chef Monster', RED)
def _(p):
    p.rect((0, 42, 47, 47), DRED); p.circle(15, 9, 7, WHT); p.circle(32, 9, 7, WHT); p.circle(M, 7, 7, WHT); p.rect((13, 10, 34, 19), WHT); p.rect((13, 17, 34, 18), LGREY)
    p.ell((9, 18, 38, 47), SKY); p.poly([(15, 36), (32, 36), (36, 47), (11, 47)], WHT); p.eyes(M, 25, 5.5, 4); p.smile(M, 32, 4)
    p.line([(37, 34), (43, 24)], TAN, 2); p.ell((39, 15, 47, 24), TAN); p.line([(36, 36), (41, 33)], SKY, 4); p.rect((18, 40, 29, 41), RED); p.line([(10, 36), (4, 40)], SKY, 4)


@art('clue-finder', 'Detective Monster', GREY)
def _(p):
    p.rect((0, 40, 47, 47), DGREY); p.ell((7, 11, 34, 46), ORG); p.chord((7, 3, 34, 27), 180, 360, BRN); p.rect((3, 14, 38, 17), BRN); p.rect((8, 11, 33, 13), DBRN)
    p.circle(14, 23, 3, WHT); p.rect((13, 22, 15, 24), INK); p.line([(35, 31), (43, 42)], DBRN, 4); p.circle(28, 24, 10, GOLD); p.circle(28, 24, 8, LBLUE)
    p.eyes(28, 24, 0, 6); p.smile(19, 36, 4); p.line([(33, 38), (40, 39)], ORG, 4)
    for x, y in ((3, 43), (44, 9), (41, 4)): p.rect((x, y, x + 1, y + 2), INK)


@art('lasso-cowboy', 'Cowboy Monster', GOLD)
def _(p):
    p.rect((0, 39, 47, 47), RUST); p.rect((38, 24, 41, 39), GRN); p.line([(39, 33), (45, 33), (45, 28)], GRN, 2)
    p.arc((26, 1, 46, 11), 0, 360, CREAM, 2); p.line([(36, 10), (35, 30)], CREAM, 2); p.ell((6, 14, 33, 45), TEAL); p.ell((1, 12, 38, 18), BRN); p.rrect((9, 3, 30, 16), 5, BRN); p.rect((9, 11, 30, 13), RED)
    p.eyes(19, 23, 5, 4); p.grin(19, 30, 5, 5, tongue=None); p.poly([(9, 36), (30, 36), (20, 45)], RED); p.spots(((15, 38), (22, 38), (19, 41)), WHT, 1, 1); p.ell((32, 27, 38, 33), TEAL)


@art('caped-hero', 'Caped Hero Monster', SKY)
def _(p):
    for x, h in ((1, 14), (11, 9), (22, 17), (34, 10), (42, 15)): p.rect((x, 47 - h, x + 8, 47), NAVY); p.spots(((x + 1, 50 - h), (x + 5, 50 - h)), YEL)
    p.poly([(17, 16), (6, 40), (18, 33), (27, 42), (33, 33), (42, 37), (31, 15)], RED)
    p.ell((12, 6, 35, 33), YEL); p.line([(33, 15), (43, 3)], YEL, 5); p.line([(14, 24), (8, 27)], YEL, 4); p.rrect((12, 11, 35, 19), 3, BLUE)
    p.eyes(M, 15, 5.5, 3); p.grin(M, 22, 4, 4); p.star(24, 29, 3, RED)


@art('deep-diver', 'Diving Monster', BLUE)
def _(p):
    p.rect((0, 41, 47, 47), TAN); p.line([(4, 41), (5, 30), (3, 22)], GRN, 2); p.line([(44, 41), (42, 32), (45, 25)], GRN, 2)
    p.ell((9, 9, 38, 42), ORG); p.rrect((10, 13, 37, 27), 5, INK); p.rrect((12, 15, 35, 25), 4, LBLUE); p.eyes(M, 20, 5.5, 4); p.line([(39, 24), (40, 4)], RED, 3); p.line([(30, 31), (39, 26)], RED, 3)
    p.circle(27, 31, 3, DRED); p.poly([(12, 38), (4, 46), (17, 46)], GRN); p.poly([(35, 38), (43, 46), (30, 46)], GRN)
    for x, y, r in ((40, 1, 1), (45, 7, 2), (4, 6, 2), (8, 13, 1)): p.circle(x, y, r, WHT)


@art('tiny-king', 'Little King Monster', DRED)
def _(p):
    p.poly([(0, 0), (8, 0), (5, 20), (0, 30)], GOLD); p.poly([(47, 0), (39, 0), (42, 20), (47, 30)], GOLD)
    p.rrect((7, 4, 40, 47), 8, BRN); p.ell((11, 16, 36, 46), SKY); p.poly([(13, 17), (11, 4), (18, 10), (24, 2), (29, 10), (36, 4), (34, 17)], YEL); p.rect((13, 15, 34, 18), GOLD)
    p.spots(((16, 15), (23, 15), (30, 15)), RED, 2, 3); p.poly([(8, 34), (39, 34), (44, 47), (3, 47)], RED); p.rect((8, 33, 39, 36), WHT); p.spots(((12, 34), (20, 34), (28, 34), (35, 34)), INK, 1, 2)
    p.eyes(M, 24, 5.5, 3); p.smile(M, 29, 2); p.line([(39, 45), (39, 25)], GOLD, 2); p.circle(39, 24, 3, YEL)


@art('fishing-pier', 'Fishing Monster', CORAL)
def _(p):
    p.sun(38, 23, 7); p.rect((0, 29, 47, 47), TEAL); p.rect((0, 33, 24, 36), BRN); p.rect((4, 36, 7, 47), DBRN); p.rect((18, 36, 21, 47), DBRN)
    p.ell((3, 9, 22, 33), BLUE); p.ell((1, 9, 24, 13), YEL); p.chord((6, 2, 19, 18), 180, 360, YEL); p.line([(20, 24), (36, 6)], DBRN, 2); p.line([(36, 6), (38, 38)], INK)
    p.ell((34, 37, 41, 42), ORG); p.poly([(40, 39), (45, 36), (45, 43)], ORG); p.rect((36, 38, 36, 39), INK); p.eyes(13, 18, 4, 3, look=(1, 0)); p.smile(14, 25, 3); p.line([(14, 32), (15, 40)], BLUE, 3)
    for x, y in ((28, 32), (40, 31), (26, 44), (10, 42), (44, 46)): p.rect((x, y, x + 3, y), SKY)


@art('juggling-act', 'Juggling Monster', TEAL)
def _(p):
    p.ell((6, 41, 41, 50), DRED); p.ell((10, 17, 37, 45), PINK); p.poly([(14, 22), (10, 11), (20, 17)], PINK); p.poly([(33, 22), (37, 11), (27, 17)], PINK)
    p.line([(12, 32), (4, 26)], PINK, 4); p.line([(35, 32), (43, 26)], PINK, 4)
    for x, y, c in ((4, 19, YEL), (9, 7, RED), (23, 4, BLUE), (37, 7, YEL), (43, 19, RED)): p.circle(x, y, 3, c); p.rect((x - 1, y - 1, x, y), WHT)
    p.eyes(M, 26, 5.5, 4, look=(0, -1)); p.circle(M, 31, 2, RED); p.grin(M, 35, 4, 4, False)


@art('bounce-high', 'Trampoline Monster', LGRN)
def _(p):
    p.cloud(8, 10); p.cloud(39, 14); p.rect((0, 39, 47, 47), GRN); p.ell((4, 35, 43, 42), BLUE); p.ell((8, 36, 39, 40), NAVY); p.rect((6, 40, 8, 46), DGREY); p.rect((39, 40, 41, 46), DGREY)
    p.ell((13, 5, 34, 28), ORG); p.poly([(15, 9), (12, 0), (21, 5)], ORG); p.poly([(32, 9), (35, 0), (26, 5)], ORG); p.line([(15, 18), (6, 20)], ORG, 4); p.line([(32, 18), (41, 20)], ORG, 4)
    p.line([(18, 26), (12, 31)], ORG, 4); p.line([(29, 26), (35, 31)], ORG, 4); p.eyes(M, 13, 4.5, 3); p.grin(M, 18, 5, 6)
    for x in (18, 24, 30): p.rect((x, 32, x, 34), WHT)


@art('balloon-ride', 'Hot-Air Balloon Monster', SKY)
def _(p):
    p.cloud(6, 30); p.cloud(42, 38); hills(p, 44, GRN, ((12, 16, 3), (40, 14, 2)))
    p.ell((8, 0, 39, 31), RED); p.chord((13, 0, 34, 31), 0, 360, YEL); p.chord((19, 0, 28, 31), 0, 360, RED); p.poly([(13, 26), (34, 26), (29, 34), (18, 34)], RED)
    p.ell((14, 7, 33, 24), YEL) ; p.eyes(M, 13, 5.5, 3); p.grin(M, 19, 4, 4); p.line([(17, 33), (18, 38)], DBRN); p.line([(30, 33), (29, 38)], DBRN); p.rect((17, 38, 30, 45), BRN); p.rect((16, 37, 31, 38), DBRN)
    p.ell((20, 33, 27, 39), PURP); p.rect((22, 35, 22, 36), WHT); p.rect((25, 35, 25, 36), WHT)


@art('tricycle', 'Tricycle Monster', LBLUE)
def _(p):
    p.rect((0, 41, 47, 47), DGREY); p.spots(((3, 44), (19, 44), (35, 44)), WHT, 8, 1); p.circle(36, 36, 8, INK); p.circle(36, 36, 5, WHT); p.circle(36, 36, 1, INK); p.circle(11, 40, 5, INK); p.circle(11, 40, 2, WHT)
    p.line([(11, 38), (24, 35), (33, 20), (36, 36)], RED, 3); p.line([(29, 18), (37, 20)], RED, 3); p.ell((8, 7, 27, 33), GRN); p.line([(23, 22), (33, 19)], GRN, 4); p.line([(18, 31), (27, 36)], GRN, 4)
    p.chord((8, 3, 27, 22), 180, 360, YEL); p.rect((8, 11, 27, 13), YEL); p.eyes(19, 17, 4, 3, look=(1, 0)); p.smile(20, 24, 3)


@art('pocket-rocket', 'Rocket-Riding Monster', NAVY)
def _(p):
    p.bits(((4, 4), (40, 30), (43, 4), (8, 25), (26, 44)), (WHT,)); p.circle(41, 41, 9, LPURP)
    p.poly([(4, 47), (1, 38), (10, 34), (15, 40)], ORG); p.poly([(5, 44), (5, 39), (11, 36), (13, 39)], YEL); p.poly([(9, 34), (30, 15), (43, 8), (38, 22), (17, 41)], WHT); p.poly([(36, 11), (43, 8), (41, 15)], RED)
    p.poly([(10, 33), (6, 25), (18, 26)], RED); p.poly([(18, 40), (27, 44), (26, 33)], RED); p.ell((11, 8, 30, 28), TEAL); p.poly([(13, 13), (10, 4), (19, 9)], TEAL); p.poly([(28, 13), (31, 4), (22, 9)], TEAL)
    p.eyes(20.5, 16, 4.5, 3, look=(1, 0)); p.grin(21, 21, 4, 4); p.circle(33, 21, 2, BLUE)


@art('guitar-band', 'Guitarist Monster', DRED)
def _(p):
    p.poly([(18, 0), (29, 0), (44, 44), (3, 44)], RED); p.rect((0, 42, 47, 47), DBRN); p.ell((11, 9, 36, 43), YEL); p.ell((14, 41, 21, 46), GOLD); p.ell((26, 41, 33, 46), GOLD)
    for k in range(6): p.poly([(12 + k * 4, 14), (9 + k * 5 + k % 2, 1 + abs(k * 2 - 5)), (17 + k * 4, 12)], INK)
    p.rrect((15, 14, 32, 21), 3, INK); p.rect((18, 16, 20, 17), WHT); p.grin(M, 23, 5, 4)
    p.line([(20, 36), (43, 24)], BRN, 3); p.ell((9, 30, 20, 43), BLUE); p.ell((15, 29, 25, 39), BLUE); p.circle(17, 35, 2, WHT); p.rect((41, 22, 46, 26), BLUE)


@art('bedtime-reader', 'Bookworm Monster', DGRN)
def _(p):
    for y in (4, 18): p.rect((0, y + 9, 47, y + 10), DBRN)
    for i, x in enumerate((1, 5, 9, 36, 40, 44)): p.rect((x, 4 + i % 3, x + 2, 12), (RED, GOLD, BLUE)[i % 3]); p.rect((x, 17 + i % 2, x + 2, 26), (BLUE, RED, GOLD)[i % 3])
    p.rect((0, 40, 47, 47), BRN); p.ell((10, 8, 37, 44), LPINK); p.circle(16, 20, 5, INK); p.circle(31, 20, 5, INK); p.rect((21, 19, 26, 20), INK); p.circle(16, 20, 4, WHT); p.circle(31, 20, 4, WHT); p.eyes(M, 20, 7.5, 3, look=(0, 1))
    p.smile(M, 27, 2); p.poly([(5, 31), (23, 34), (23, 46), (5, 43)], BLUE); p.poly([(42, 31), (24, 34), (24, 46), (42, 43)], BLUE); p.star(14, 38, 4, YEL); p.rect((23, 34, 24, 46), NAVY)


@art('jump-rope', 'Jump Rope Monster', YEL)
def _(p):
    p.rect((0, 41, 47, 47), CORAL); p.arc((2, 0, 45, 44), 180, 360, RED, 2); p.line([(3, 22), (6, 28)], RED, 2); p.line([(44, 22), (41, 28)], RED, 2)
    p.ell((14, 9, 33, 34), TEAL); p.line([(15, 22), (6, 28)], TEAL, 3); p.line([(32, 22), (41, 28)], TEAL, 3); p.line([(19, 33), (18, 37)], TEAL, 4); p.line([(28, 33), (29, 37)], TEAL, 4)
    p.ell((13, 36, 20, 39), BLUE); p.ell((27, 36, 34, 39), BLUE); p.ell((13, 42, 34, 45), RUST)
    for dx in (-8, 8): p.circle(24 + dx, 9, 4, TEAL); p.circle(24 + dx, 9, 2, MINT)
    p.eyes(M, 18, 4.5, 3); p.grin(M, 24, 4, 5)


@art('hula-hoop', 'Hula Hoop Monster', PINK)
def _(p):
    p.rect((0, 41, 47, 47), DPINK); p.ell((15, 3, 32, 20), LGRN); p.ell((12, 15, 35, 42), LGRN); p.line([(17, 22), (9, 13)], LGRN, 3); p.line([(30, 22), (38, 13)], LGRN, 3)
    p.arc((1, 24, 46, 38), 0, 180, BLUE, 3); p.arc((1, 24, 46, 38), 180, 220, BLUE, 3); p.arc((1, 24, 46, 38), 320, 360, BLUE, 3); p.ell((13, 40, 20, 45), GRN); p.ell((27, 40, 34, 45), GRN)
    p.eyes(M, 10, 0, 5); p.smile(M, 16, 3); p.ell((18, 22, 29, 34), YEL); p.bits(((4, 5), (40, 4), (6, 40), (42, 20)), (WHT,))


@art('ice-skater', 'Ice-Skating Monster', LPURP)
def _(p):
    for x, h in ((5, 18), (15, 12), (35, 13), (44, 19)): fir(p, x, 30, h, TEAL)
    p.rect((0, 29, 47, 47), SKY); p.ell((8, 38, 40, 46), LBLUE); p.ell((13, 5, 36, 34), ORG); p.rect((13, 22, 36, 26), RED); p.poly([(13, 22), (1, 19), (3, 26), (13, 26)], RED)
    p.chord((14, 2, 35, 20), 180, 360, BLUE); p.circle(M, 3, 3, WHT); p.rect((13, 10, 36, 12), WHT); p.line([(20, 33), (19, 39)], ORG, 4); p.line([(30, 32), (40, 34)], ORG, 4)
    p.rect((15, 41, 24, 42), DGREY); p.rect((42, 30, 43, 38), DGREY); p.rect((17, 38, 22, 40), WHT); p.rect((39, 32, 41, 36), WHT); p.eyes(M, 16, 4.5, 3); p.smile(M, 29, 3)


@art('garden-swing', 'Swinging Monster', SKY)
def _(p):
    p.ell((-8, -12, 56, 7), DGRN); p.rect((0, 41, 47, 47), GRN); p.line([(7, 3), (12, 33)], BRN, 2); p.line([(40, 3), (35, 33)], BRN, 2); p.rect((9, 33, 38, 36), DBRN)
    p.ell((12, 9, 35, 34), PURP); p.line([(14, 20), (10, 18)], PURP, 4); p.line([(33, 20), (37, 18)], PURP, 4); p.line([(18, 35), (16, 41)], PURP, 4); p.line([(29, 35), (31, 41)], PURP, 4)
    p.spots(((16, 29), (22, 31), (28, 29), (30, 13), (16, 13)), LPURP, 3, 2); p.eyes(M, 18, 5.5, 4); p.grin(M, 25, 4, 4); p.ell((12, 40, 18, 44), YEL); p.ell((29, 40, 35, 44), YEL)


@art('party-hat', 'Party Hat Monster', MINT)
def _(p):
    p.bits(((3, 8), (9, 2), (38, 3), (43, 12), (2, 27), (44, 30), (5, 40), (41, 42)), (RED, BLUE, PURP)); p.ell((8, 15, 39, 46), RED); p.ell((15, 30, 32, 45), CORAL)
    p.poly([(24, 0), (34, 17), (13, 17)], BLUE); p.circle(24, 2, 2, YEL); p.line([(18, 10), (29, 13)], YEL, 2); p.line([(15, 15), (32, 17)], YEL, 2)
    p.eyes(M, 22, 5.5, 4); p.line([(27, 30), (40, 27), (42, 24)], GOLD, 3); p.line([(40, 27), (44, 29)], GOLD, 2); p.circle(M, 30, 2, DRED); p.ell((1, 26, 10, 33), RED)


# ---- monsters known by one odd feature ----
@art('two-headed', 'Two-Headed Monster', LBLUE)
def _(p):
    hills(p, 41, GRN, ((10, 14, 3), (40, 12, 2))); p.ell((8, 22, 39, 46), TEAL); p.line([(16, 30), (12, 18)], TEAL, 7); p.line([(31, 30), (35, 18)], TEAL, 7); p.circle(12, 12, 9, TEAL); p.circle(35, 12, 9, TEAL)
    for x in (6, 17, 30, 41): p.poly([(x - 2, 6), (x, -1), (x + 2, 6)], YEL)
    p.eyes(12, 11, 3, 3, look=(1, 0)); p.eyes(35, 11, 3, 3, look=(-1, 0)); p.grin(12, 15, 4, 4); p.smile(35, 17, 3); p.ell((15, 30, 32, 44), LGRN)
    for y in (33, 37, 41): p.rect((18, y, 29, y), TEAL)


@art('giraffe-neck', 'Long-Necked Monster', WHT)
def _(p):
    p.rect((0, 0, 47, 47), SKY); p.cloud(8, 19); p.cloud(42, 12); p.rect((0, 43, 47, 47), GRN); p.rrect((9, 32, 37, 46), 6, ORG); p.poly([(25, 36), (36, 36), (33, 8), (27, 8)], ORG); p.rrect((22, 2, 42, 17), 6, ORG)
    for x, y in ((29, 21), (31, 27), (29, 33), (14, 36), (20, 40), (30, 40), (12, 41)): p.rect((x, y, x + 2, y + 2), RUST)
    p.rect((27, 0, 28, 3), RUST); p.rect((35, 0, 36, 3), RUST); p.eyes(32, 8, 4, 3); p.smile(33, 13, 4); p.line([(9, 37), (2, 31)], ORG, 2); p.circle(2, 31, 1, RUST)


@art('enormous-feet', 'Big-Footed Monster', CORAL)
def _(p):
    p.rect((0, 42, 47, 47), DRED); p.rect((17, 22, 20, 34), BLUE); p.rect((27, 22, 30, 34), BLUE); p.circle(M, 14, 12, BLUE); p.line([(13, 17), (5, 22)], BLUE, 2); p.line([(34, 17), (42, 22)], BLUE, 2)
    p.rrect((1, 31, 22, 45), 6, BLUE); p.rrect((25, 31, 46, 45), 6, BLUE)
    for x in (2, 8, 14, 27, 33, 39): p.ell((x, 39, x + 5, 46), SKY)
    p.eyes(M, 12, 4.5, 3); p.smile(M, 19, 3); p.line([(18, 2), (14, -1)], NAVY, 2); p.line([(29, 2), (33, -1)], NAVY, 2)


@art('four-hugs', 'Four-Armed Monster', CREAM)
def _(p):
    p.rect((0, 43, 47, 47), TAN); p.rrect((13, 5, 34, 45), 10, DPINK)
    for s in (-1, 1):
        x = lambda v: 23.5 + s * v
        p.line([(x(10), 20), (x(18), 14), (x(18), 7)], DPINK, 4); p.line([(x(10), 30), (x(19), 32), (x(20), 38)], DPINK, 4); p.circle(round(x(18)), 6, 3, PINK); p.circle(round(x(20)), 38, 3, PINK)
    p.eyes(M, 15, 4.5, 4, YEL); p.grin(M, 22, 6, 6); p.ell((17, 31, 30, 43), PINK); p.fangs(M, 24, 4)


@art('caterpillar-legs', 'Six-Legged Monster', LGRN)
def _(p):
    p.rect((0, 40, 47, 47), DGRN); p.rrect((3, 13, 44, 37), 11, GOLD)
    for x in (6, 13, 20, 27, 34, 41): p.rect((x - 1, 34, x + 1, 43), GOLD); p.rect((x - 2, 42, x + 2, 45), RED)
    for x in (10, 18, 26, 34, 41): p.poly([(x - 3, 15), (x, 6), (x + 3, 15)], ORG)
    p.eyes(12, 22, 5, 4); p.grin(12, 29, 4, 4); p.spots(((25, 20), (33, 24), (26, 29), (38, 30), (38, 18)), ORG, 3, 3)


@art('wide-mouth', 'Big-Mouthed Monster', NAVY)
def _(p):
    p.ell((3, 5, 44, 46), LGRN); p.ell((7, 18, 40, 44), DRED); p.chord((7, 18, 40, 44), 200, 340, WHT); p.ell((7, 22, 40, 44), DRED); p.ell((12, 33, 35, 46), PINK); p.line([(24, 36), (24, 43)], DPINK, 2)
    p.chord((9, 20, 38, 44), 215, 325, WHT); p.eyes(15, 9, 0, 6); p.eyes(32, 9, 0, 6); p.spots(((4, 20), (42, 20), (23, 15), (5, 31), (41, 31)), GRN)


@art('long-tongue', 'Long-Tongued Monster', PURP)
def _(p):
    p.rect((0, 41, 47, 47), DPURP); p.ell((3, 9, 30, 43), ORG); p.poly([(7, 14), (4, 4), (13, 10)], ORG); p.poly([(25, 13), (29, 4), (19, 10)], ORG); p.eyes(16, 19, 5, 4, look=(1, 0))
    p.chord((8, 20, 27, 36), 0, 180, DRED); p.line([(18, 31), (29, 33), (37, 26), (38, 14)], PINK, 4); p.circle(38, 12, 3, PINK); p.rect((9, 28, 26, 29), WHT)
    p.ell((34, 3, 39, 8), LBLUE); p.ell((40, 3, 45, 8), LBLUE); p.rect((38, 5, 41, 11), INK); p.ell((6, 41, 14, 46), RUST); p.ell((19, 41, 27, 46), RUST)


@art('star-shaped', 'Star-Shaped Monster', DPURP)
def _(p):
    p.bits(((3, 4), (42, 4), (4, 30), (43, 32), (23, 45)), (LPURP,)); p.star(24, 26, 25, YEL, 5, .6); p.star(24, 26, 20, GOLD, 5, .62); p.ell((11, 13, 36, 38), YEL)
    p.eyes(M, 23, 5.5, 4); p.grin(M, 30, 5, 5); p.cheeks(M, 29, 10, CORAL)


@art('cube-shaped', 'Cube-Shaped Monster', ORG)
def _(p):
    p.ell((2, 38, 45, 47), RUST); p.poly([(3, 15), (15, 5), (45, 5), (33, 15)], LGRN); p.poly([(33, 15), (45, 5), (45, 34), (33, 44)], DGRN); p.rect((3, 15, 33, 44), GRN)
    p.eyes(18, 25, 6, 5); p.grin(18, 33, 7, 6); p.spots(((5, 17), (29, 17), (5, 39), (29, 39)), LGRN, 3, 3); p.spots(((38, 17), (38, 27)), GRN, 3, 3); p.line([(20, 9), (19, 1)], DGRN, 2); p.circle(19, 1, 1, RED)


@art('handlebar-moustache', 'Moustache Monster', DGOLD)
def _(p):
    p.rect((0, 42, 47, 47), DBRN); p.ell((7, 10, 40, 46), SKY); p.rect((13, 9, 34, 11), INK); p.rrect((16, 0, 31, 10), 2, INK); p.rect((16, 6, 31, 7), RED)
    p.eyes(M, 20, 6.5, 4); p.circle(31, 20, 1, INK); p.ell((20, 24, 27, 30), BLUE)
    for s in (-1, 1): x = lambda v: 23.5 + s * v; p.poly([(x(0), 30), (x(9), 31), (x(17), 27), (x(19), 24), (x(18), 32), (x(10), 37), (x(0), 35)], DBRN)
    p.bow(24, 42, 6, RED, DRED)


@art('shiny-braces', 'Monster with Braces', GRN)
def _(p):
    p.rrect((5, 6, 42, 46), 14, LPURP); p.poly([(10, 11), (6, 1), (17, 7)], LPURP); p.poly([(37, 11), (41, 1), (30, 7)], LPURP); p.eyes(M, 18, 7.5, 5)
    p.rrect((11, 27, 36, 39), 4, DRED); p.rect((13, 28, 34, 32), WHT); p.rect((13, 34, 34, 37), WHT)
    for x in range(14, 34, 5): p.rect((x, 29, x + 2, 31), BLUE); p.rect((x, 35, x + 2, 36), BLUE)
    p.rect((13, 30, 34, 30), GREY); p.spots(((8, 23), (37, 23), (9, 26), (38, 26)), PURP)


@art('zigzag-fur', 'Zigzag Monster', BLUE)
def _(p):
    p.rect((0, 42, 47, 47), NAVY); p.rrect((8, 7, 39, 45), 8, YEL)
    for y, c in ((26, RED), (34, TEAL)): p.poly([(8, y + 4), (12, y), (16, y + 4), (20, y), (24, y + 4), (28, y), (32, y + 4), (36, y), (39, y + 3), (39, y + 8), (36, y + 5), (32, y + 9), (28, y + 5), (24, y + 9), (20, y + 5), (16, y + 9), (12, y + 5), (8, y + 9)], c)
    p.poly([(8, 12), (8, 1), (14, 6), (18, 0), (23, 6), (29, 0), (33, 6), (39, 1), (39, 12)], YEL); p.eyes(M, 15, 6.5, 4); p.smile(M, 22, 3)


@art('peacock-eyes', 'Many-Eyed Monster', CREAM)
def _(p):
    p.rect((0, 43, 47, 47), TAN); p.ell((5, 5, 42, 46), TEAL)
    for x, y, r in ((24, 11, 4), (14, 15, 3), (34, 15, 3), (24, 22, 5), (12, 25, 3), (36, 25, 3)): p.eyes(x, y, 0, r)
    for x, y in ((9, 5), (38, 5)): p.line([(x, y), (24 + (x - 24) // 2, 10)], TEAL, 3); p.eyes(x, 4, 0, 4)
    p.grin(M, 31, 9, 9)


@art('pink-mohawk', 'Mohawk Monster', LGREY)
def _(p):
    p.rect((0, 41, 47, 47), DGREY); p.rrect((9, 13, 38, 46), 10, GRN)
    for k, h in enumerate((8, 3, 0, 3, 8)): p.poly([(15 + k * 4, 17), (16 + k * 4, h), (22 + k * 4, 17)], DPINK)
    p.eyes(M, 23, 6.5, 4); p.line([(12, 17), (20, 20)], DGRN, 2); p.line([(35, 17), (27, 20)], DGRN, 2); p.rect((15, 33, 32, 37), DRED); p.spots([(x, 33) for x in range(16, 32, 4)], WHT, 3, 2); p.circle(9, 28, 2, GOLD)
    p.rect((9, 41, 38, 43), INK); p.spots([(x, 41) for x in range(11, 38, 5)], WHT)


@art('big-sneeze', 'Sneezing Monster', LPINK)
def _(p):
    p.rect((0, 42, 47, 47), PINK); p.ell((2, 9, 31, 45), BLUE); p.poly([(5, 15), (3, 5), (12, 10)], BLUE); p.poly([(25, 13), (29, 4), (18, 9)], BLUE); p.line([(8, 21), (13, 23), (8, 25)], INK, 2); p.line([(22, 21), (17, 23), (22, 25)], INK, 2)
    p.ell((20, 25, 29, 33), RED); p.ell((15, 33, 24, 41), DRED)
    for x, y, r in ((34, 31, 2), (38, 26, 2), (40, 34, 3), (44, 29, 2), (36, 38, 2), (45, 38, 2), (43, 21, 2)): p.circle(x, y, r, WHT)
    p.poly([(4, 34), (12, 31), (14, 40), (5, 43)], YEL)


@art('glow-in-the-dark', 'Glow-in-the-Dark Monster', INK)
def _(p):
    p.ell((3, 3, 44, 47), NAVY); p.ell((9, 9, 38, 46), LGRN); p.ell((13, 14, 34, 42), YEL); p.poly([(13, 14), (8, 3), (19, 10)], LGRN); p.poly([(34, 14), (39, 3), (28, 10)], LGRN)
    p.eyes(M, 22, 5.5, 4, INK, WHT); p.grin(M, 31, 5, 6, False, None, INK); p.line([(11, 30), (4, 24)], LGRN, 3); p.line([(36, 30), (43, 24)], LGRN, 3)


@art('spring-body', 'Coil-Bodied Monster', GOLD)
def _(p):
    p.rect((0, 41, 47, 47), BRN); p.rrect((10, 1, 37, 21), 7, CORAL); p.eyes(M, 9, 5.5, 4); p.grin(M, 15, 5, 4)
    for i, y in enumerate((21, 26, 31, 36)): p.rrect((14 - i, y, 33 + i, y + 2), 1, BLUE); p.rect((17, y + 2, 30, y + 4), TEAL)
    p.rrect((6, 40, 41, 45), 2, CORAL); p.line([(10, 12), (3, 18)], CORAL, 3); p.line([(37, 12), (44, 6)], CORAL, 3)


@art('hide-and-seek-curtain', 'Hide-and-Seek Monster', CREAM)
def _(p):
    p.rect((0, 41, 47, 47), BRN); p.rect((0, 2, 47, 4), DGOLD); p.ell((15, 13, 42, 43), PURP); p.eyes(32, 24, 4, 4, look=(1, 0)); p.smile(33, 32, 3); p.poly([(36, 17), (41, 8), (41, 20)], PURP)
    p.poly([(2, 4), (26, 4), (23, 20), (27, 42), (2, 42)], RED)
    for x in (6, 12, 18): p.line([(x, 5), (x - 1, 41)], DRED, 2)
    p.rect((21, 22, 28, 24), PURP); p.rect((21, 27, 28, 29), PURP); p.ell((24, 41, 33, 46), LPURP); p.ell((4, 41, 13, 46), LPURP)


@art('spiral-tail', 'Spiral-Tailed Monster', SKY)
def _(p):
    hills(p, 41, LGRN, ((10, 14, 3), (38, 14, 3))); p.circle(35, 17, 11, ORG); p.circle(35, 17, 8, SKY); p.circle(34, 18, 6, ORG); p.circle(34, 18, 3, SKY); p.line([(44, 20), (40, 36), (28, 40)], ORG, 4)
    p.ell((5, 16, 30, 45), ORG); p.poly([(8, 21), (5, 10), (15, 17)], ORG); p.poly([(25, 20), (26, 9), (18, 16)], ORG); p.eyes(16, 25, 5, 4); p.grin(16, 32, 4, 4); p.ell((6, 42, 14, 46), RUST); p.ell((19, 42, 27, 46), RUST)


@art('ear-wings', 'Ear-Flying Monster', WHT)
def _(p):
    p.rect((0, 0, 47, 47), LBLUE); p.cloud(7, 40); p.cloud(40, 43)
    for s in (-1, 1): x = lambda v: 23.5 + s * v; p.poly([(x(8), 20), (x(14), 3), (x(23), 4), (x(22), 18), (x(13), 27)], DPINK); p.poly([(x(10), 20), (x(15), 7), (x(20), 8), (x(19), 17), (x(13), 23)], PINK)
    p.circle(M, 23, 12, DPINK); p.eyes(M, 21, 4.5, 4); p.grin(M, 28, 4, 4); p.ell((16, 33, 21, 38), PINK); p.ell((26, 33, 31, 38), PINK)
    for x in (12, 35): p.rect((x, 36, x + 1, 40), BLUE)


if __name__ == '__main__': run('cmo-', sys.argv[1] if len(sys.argv) > 1 else 'LevelSources/cute-monsters')

"""Draws the ninety-six pictures that bring the Element Monsters theme to two hundred levels (LevelSources/element-monsters), one pixel per cube.

Monsters of fire, water, ice, air, lightning, earth, plants, light and shadow, and metal, each on a 48 x 48 board.

All of them are this project's own: drawn from simple shapes only, after no game's, cartoon's, film's or card's monsters
(no outside artwork, no brand, logo or character). The theme places every picture by its measured difficulty, not in this
order. The plain animals are other themes' levels: every name here says what the monster is made of.

    python3 Tools/level-art/draw_element_monsters_to_200.py LevelSources/element-monsters

The tools and the colours are picture_kit.py's. Needs Pillow.
"""
import math, os, sys

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from picture_kit import *


def fire(p, x, y, w, h, cs=(RED, ORG, YEL)):                               # a flame on the line y, one colour in the other
    for k, c in enumerate(cs):
        f = 1 - k * .32; a, b = w * f / 2, h * f
        p.poly([(x - a, y - b * .25), (x - a * .7, y - b * .6), (x - a * .2, y - b * .7), (x, y - b), (x + a * .5, y - b * .6), (x + a, y - b * .3), (x + a * .6, y), (x - a * .6, y)], c)
def bolt(p, x, y, s, c=YEL, f=1):                                          # a lightning bolt down from (x, y), s high
    k = s / 12 * f; v = s / 12
    p.poly([(x + 2 * k, y), (x - 3 * k, y + 6 * v), (x, y + 6 * v), (x - 2 * k, y + 12 * v), (x + 4 * k, y + 5 * v), (x + 1 * k, y + 5 * v), (x + 4 * k, y)], c)
def spike(p, x, y, dx, dy, w, c, lit=None):                                # a spike from (x, y) to (x + dx, y + dy), w wide
    n = math.hypot(dx, dy); nx, ny = -dy / n * w / 2, dx / n * w / 2
    p.poly([(x - nx, y - ny), (x + dx, y + dy), (x + nx, y + ny)], c)
    if lit: p.poly([(x, y), (x + dx, y + dy), (x + nx, y + ny)], lit)
def flake(p, x, y, r, c=WHT):                                              # a snowflake
    for a in (0, 60, 120): dx, dy = r * math.cos(math.radians(a + 90)), r * math.sin(math.radians(a + 90)); p.line([(x - dx, y - dy), (x + dx, y + dy)], c)
def snow(p, pts=((4, 5), (41, 3), (44, 20), (3, 24), (22, 1), (37, 12), (9, 14))): p.bits(pts, (WHT,))
def stars(p, pts=((4, 5), (41, 4), (44, 21), (3, 26), (20, 2), (36, 11)), c=WHT): p.bits(pts, (c,))
def legs(p, xs, y, h, w, c, foot=None):
    for x in xs:
        p.rect((x, y, x + w - 1, y + h), c)
        if foot: p.rect((x - 1, y + h - 1, x + w - 1, y + h), foot)


# ---- fire ----
@art('bonfire-bear', 'Bonfire Bear', NAVY)
def _(p):
    for x, w, h in ((8, 14, 34), (39, 14, 34), (16, 14, 42), (31, 14, 42), (24, 14, 47)): fire(p, x, 47, w, h, (RED, ORG))
    p.b.ell((7, 12, 15, 21), BRN); p.b.ell((9, 14, 13, 19), RUST); p.ell((8, 14, 39, 44), BRN); p.ell((16, 28, 31, 42), TAN)
    p.rect((21, 30, 26, 33), INK); p.smile(M, 37, 4); p.eyes(M, 25, 7.5, 3, YEL); p.bits(((4, 4), (42, 6)), (YEL,))


@art('ember-fox', 'Ember Fox', DRED)
def _(p):
    p.b.poly([(5, 15), (17, 1), (19, 20)], ORG); p.b.poly([(9, 14), (15, 6), (16, 17)], YEL)
    p.b.poly([(0, 11), (14, 13), (21, 24), (14, 34), (0, 44)], ORG); p.b.poly([(4, 30), (19, 25), (13, 35), (0, 44)], WHT); p.b.poly([(0, 24), (4, 32), (0, 44)], ORG)
    p.b.rect((0, 39, 2, 42), INK); p.eyes(M, 24, 8.5, 3, YEL)
    fire(p, 24, 17, 9, 14, (RED, YEL)); fire(p, 5, 46, 9, 12, (RED, YEL)); fire(p, 42, 46, 9, 12, (RED, YEL))


@art('lava-toad', 'Lava Toad', RUST)
def _(p):
    p.rect((0, 38, 47, 47), ORG); p.ell((-4, 36, 20, 42), RED); p.ell((30, 40, 54, 46), YEL)
    p.ell((4, 14, 43, 44), DBRN); p.circle(13, 14, 7, DBRN); p.circle(34, 14, 7, DBRN); p.ell((1, 32, 14, 45), DBRN); p.ell((33, 32, 46, 45), DBRN)
    p.eyes(13, 13, 0, 4, YEL); p.eyes(34, 13, 0, 4, YEL); p.line([(8, 29), (16, 33), (31, 33), (39, 29)], ORG, 2)
    for pts in ([(20, 18), (23, 23), (21, 27)], [(28, 20), (30, 25)], [(8, 35), (10, 41)], [(38, 35), (37, 42)], [(20, 38), (26, 41), (28, 37)]): p.line(pts, ORG, 2)


@art('cinder-cat', 'Cinder Cat', PURP)
def _(p):
    p.rect((0, 40, 47, 47), DPURP); p.line([(33, 41), (42, 36), (42, 22)], INK, 4); fire(p, 42, 22, 11, 19)
    p.ell((9, 20, 34, 46), INK); p.ell((9, 7, 32, 27), INK); p.poly([(10, 14), (10, 1), (18, 9)], INK); p.poly([(31, 14), (31, 1), (23, 9)], INK)
    p.eyes(20.5, 16, 5.5, 3, YEL); p.rect((20, 20, 21, 21), RED); p.line([(4, 19), (11, 20)], GREY); p.line([(30, 20), (37, 19)], GREY)
    p.spots(((14, 30), (27, 32), (20, 37), (16, 42), (26, 41)), ORG)


@art('candle-imp', 'Candle Imp', DBRN)
def _(p):
    p.ell((4, 2, 43, 40), BRN); p.ell((7, 41, 40, 47), DGOLD); fire(p, 24, 17, 13, 18); p.rect((23, 15, 24, 19), INK)
    p.rrect((13, 18, 34, 44), 4, CREAM); p.rrect((11, 24, 16, 38), 2, CREAM); p.rrect((32, 20, 36, 32), 2, CREAM); p.rect((16, 20, 17, 40), WHT)
    p.eyes(M, 27, 4.5, 3, ORG); p.grin(M, 33, 5, 5, False); p.line([(11, 31), (4, 25)], CREAM, 3); p.line([(36, 30), (43, 24)], CREAM, 3)


@art('magma-worm', 'Magma Worm', INK)
def _(p):
    p.rect((0, 37, 47, 47), ORG); p.ell((4, 35, 24, 41), YEL); p.ell((28, 41, 46, 46), YEL); p.poly([(0, 37), (0, 18), (10, 30), (14, 37)], DGREY)
    for x, y, r in ((39, 37, 6), (38, 29, 7), (33, 21, 7), (26, 16, 8)): p.circle(x, y, r, RED); p.circle(x, y, r - 3, DRED)
    p.circle(15, 16, 11, RED); p.circle(12, 19, 7, INK)
    for a in range(0, 360, 45): x, y = 12 + 6 * math.cos(math.radians(a)), 19 + 6 * math.sin(math.radians(a)); p.rect((round(x), round(y), round(x) + 1, round(y) + 1), WHT)
    p.circle(12, 19, 2, ORG); p.eyes(18, 9, 4, 2, YEL); p.rect((32, 34, 45, 38), ORG)


@art('flame-quilled-porcupine', 'Flame-Quilled Porcupine', TEAL)
def _(p):
    p.rect((0, 39, 47, 47), DGRN)
    for a, h in ((200, 15), (222, 18), (244, 20), (266, 21), (288, 20), (310, 18), (332, 16), (352, 14)):
        x, y = 27 + 11 * math.cos(math.radians(a)), 31 + 9 * math.sin(math.radians(a)); spike(p, x, y, h * .8 * math.cos(math.radians(a)), h * .8 * math.sin(math.radians(a)), 8, RED, ORG)
    p.ell((13, 20, 42, 42), BRN); p.ell((3, 26, 22, 42), TAN); p.circle(4, 34, 2, INK); p.eyes(12, 32, 0, 3); p.line([(6, 38), (11, 39)], INK); legs(p, (15, 32), 39, 5, 5, DBRN)


@art('furnace-golem', 'Furnace Golem', DGREY)
def _(p):
    p.rect((0, 42, 47, 47), INK); p.rect((31, 0, 37, 12), INK); p.rrect((9, 9, 38, 43), 4, GREY); p.rect((9, 20, 38, 21), INK)
    p.rrect((14, 24, 33, 39), 3, INK); fire(p, 24, 39, 18, 15); p.eyes(M, 15, 7.5, 3, YEL); p.rect((1, 18, 9, 36), GREY); p.rect((38, 18, 46, 36), GREY); p.rect((0, 34, 9, 40), RUST); p.rect((38, 34, 47, 40), RUST)
    p.rect((11, 43, 18, 46), RUST); p.rect((29, 43, 36, 46), RUST); p.spots(((11, 11), (35, 11), (11, 40), (35, 40)), LGREY)


@art('smoke-serpent', 'Smoke Serpent', CORAL)
def _(p):
    p.poly([(12, 47), (20, 33), (31, 33), (40, 47)], RUST); p.poly([(20, 33), (31, 33), (29, 37), (26, 35), (23, 38)], ORG); p.rect((0, 45, 47, 47), DBRN)
    thick(p, [(26, 34), (33, 29), (40, 24), (37, 17), (28, 19), (19, 23), (10, 21), (9, 13)], GREY, 9); thick(p, [(9, 13), (14, 9)], GREY, 10)
    p.ell((6, 2, 24, 15), GREY); p.poly([(20, 6), (29, 7), (29, 12), (20, 13)], GREY); p.eyes(14, 7, 0, 3, YEL); p.line([(22, 10), (29, 10)], DGREY); p.line([(29, 9), (34, 7)], RED)
    for x, y in ((38, 26), (30, 18), (20, 23), (11, 19)): p.rect((x - 1, y - 1, x + 1, y), LGREY)
    p.circle(43, 9, 3, LGREY); p.circle(38, 4, 2, LGREY)


@art('sunfire-lion', 'Sunfire Lion', SKY)
def _(p):
    for k in range(14): a = k * math.pi / 7; spike(p, 24 + 14 * math.cos(a), 24 + 14 * math.sin(a), 10 * math.cos(a), 10 * math.sin(a), 9, ORG if k % 2 else RED)
    p.circle(M, 24, 17, ORG); p.circle(M, 25, 12, YEL); p.b.ell((7, 10, 12, 15), YEL); p.ell((17, 26, 30, 37), WHT); p.poly([(20, 25), (27, 25), (24, 29)], RED)
    p.eyes(M, 21, 5.5, 3); p.line([(24, 29), (24, 31), (20, 33)], INK); p.line([(24, 31), (27, 33)], INK)


@art('firework-bird', 'Firework Bird', INK)
def _(p):
    for a, c, r in ((180, RED, 20), (205, YEL, 23), (230, PINK, 20), (255, SKY, 22), (155, LGRN, 21), (130, YEL, 20)):
        x, y = 23 + r * math.cos(math.radians(a)), 26 + r * math.sin(math.radians(a)); p.line([(23, 26), (x, y)], c, 2); p.circle(round(x), round(y), 2, c)
    p.ell((17, 18, 38, 36), RED); p.circle(37, 16, 7, RED); p.poly([(43, 14), (47, 17), (42, 19)], YEL); p.eyes(39, 15, 0, 2); p.poly([(20, 21), (33, 22), (24, 33)], ORG)
    for dx in (-3, 0, 3): p.line([(37 + dx // 2, 10), (37 + dx, 4)], YEL); p.rect((37 + dx, 3, 38 + dx, 4), PINK)
    p.line([(26, 35), (25, 42)], GOLD, 2); p.line([(31, 35), (32, 42)], GOLD, 2); p.bits(((3, 3), (44, 30), (40, 43), (28, 2)), (YEL,))


@art('hearth-hound', 'Hearth Hound', CREAM)
def _(p):
    p.rect((0, 38, 47, 47), RUST); p.b.poly([(9, 10), (20, 12), (22, 30), (15, 33), (11, 20)], DRED); p.ell((9, 5, 38, 36), RED); p.ell((15, 20, 32, 40), CORAL)
    p.ell((19, 20, 28, 26), INK); p.line([(24, 26), (24, 30)], INK); p.smile(M, 30, 5, d=2); p.rrect((21, 32, 26, 38), 2, PINK); p.eyes(M, 16, 6.5, 3, YEL)
    fire(p, 16, 11, 7, 9, (ORG, YEL)); fire(p, 31, 11, 7, 9, (ORG, YEL)); fire(p, 24, 8, 7, 9, (ORG, YEL)); p.rect((14, 39, 33, 42), GOLD); p.circle(M, 44, 2, YEL)


@art('volcano-rhino', 'Volcano Rhino', LPURP)
def _(p):
    p.rect((0, 39, 47, 47), PURP); p.ell((15, 17, 45, 40), DGREY); p.poly([(20, 21), (26, 9), (37, 9), (43, 21)], DGREY); p.poly([(26, 9), (37, 9), (36, 15), (33, 12), (30, 18), (28, 12)], ORG)
    fire(p, 32, 10, 10, 10, (RED, YEL)); p.ell((3, 20, 23, 38), DGREY); p.poly([(5, 24), (1, 10), (12, 21)], ORG); p.poly([(11, 22), (11, 15), (16, 21)], ORG)
    p.eyes(12, 27, 0, 3, YEL); p.line([(3, 34), (9, 34)], INK); p.poly([(19, 21), (22, 14), (25, 22)], GREY); legs(p, (17, 25, 32, 39), 36, 8, 5, DGREY, INK); p.line([(44, 26), (47, 33)], DGREY, 2)


@art('obsidian-scorpion', 'Obsidian Scorpion', GOLD)
def _(p):
    p.rect((0, 39, 47, 47), DGOLD); p.line([(30, 31), (40, 28), (43, 18), (37, 9), (28, 9)], INK, 5)
    for x, y in ((40, 28), (43, 19), (38, 10)): p.circle(x, y, 3, INK); p.rect((x - 1, y - 1, x, y), PURP)
    spike(p, 29, 8, -7, 8, 6, RED); p.ell((12, 24, 34, 38), INK); p.ell((7, 23, 20, 36), INK)
    for x in (18, 24, 30): p.line([(x, 35), (x + 3, 43)], INK, 2)
    p.line([(11, 26), (6, 18)], INK, 3); p.circle(6, 14, 5, INK); p.poly([(6, 14), (2, 7), (8, 7)], GOLD); p.line([(12, 35), (5, 37)], INK, 3); p.circle(4, 36, 3, INK)
    p.eyes(12, 29, 3, 2, RED, YEL); p.line([(20, 27), (30, 29)], PURP, 2)


@art('ash-phoenix', 'Ash Phoenix', DGREY)
def _(p):
    p.ell((6, 40, 41, 50), GREY); p.b.poly([(3, 22), (15, 4), (23, 2), (21, 14), (22, 24), (14, 28), (4, 32)], RED); p.b.poly([(5, 22), (15, 9), (19, 8), (17, 17), (14, 24), (5, 28)], ORG)
    p.ell((15, 16, 32, 42), ORG); p.ell((19, 24, 28, 40), YEL); p.circle(M, 14, 7, ORG); p.poly([(21, 15), (26, 15), (24, 20)], GOLD); p.eyes(M, 12, 3.5, 2)
    fire(p, 24, 8, 9, 9, (RED, YEL)); p.bits(((4, 34), (41, 34), (8, 39), (37, 38)), (ORG,))


# ---- water ----
@art('wave-horse', 'Wave Horse', CREAM)
def _(p):
    p.ell((20, 8, 50, 60), BLUE); p.poly([(26, 20), (14, 47), (47, 47), (44, 16)], BLUE); p.poly([(14, 10), (26, 3), (36, 9), (36, 24), (25, 27), (11, 32), (5, 29), (5, 23)], BLUE); p.poly([(25, 6), (26, -2), (32, 6)], BLUE)
    for x, y, r in ((31, 4, 4), (37, 9, 5), (41, 17, 5), (43, 26, 5), (44, 35, 5)): p.circle(x, y, r, WHT); p.circle(x - 2, y + 2, r - 2, SKY)
    p.eyes(20, 14, 0, 3); p.rect((7, 25, 8, 26), NAVY); p.line([(8, 30), (15, 28)], NAVY); p.line([(20, 46), (27, 34)], SKY, 2); p.line([(30, 46), (35, 32)], SKY, 2); p.rect((0, 44, 47, 47), TEAL); waves(p, ((3, 42), (10, 40)), TEAL)


@art('whirlpool-octopus', 'Whirlpool Octopus', TEAL)
def _(p):
    for r, c in ((23, BLUE), (18, TEAL), (13, BLUE)): p.ell((24 - r, 34 - r * .55, 24 + r, 34 + r * .55), c)
    for pts in ([(16, 27), (7, 30), (4, 38), (9, 41)], [(31, 27), (40, 30), (43, 38), (38, 41)], [(19, 29), (14, 37), (18, 44)], [(28, 29), (33, 37), (29, 44)]): thick(p, pts, CORAL, 5)
    p.ell((10, 2, 37, 31), CORAL); p.spots(((14, 7), (20, 4), (31, 8)), RED, 3, 2); p.eyes(M, 17, 6.5, 4); p.circle(M, 25, 2, DRED)


@art('waterfall-dragon', 'Waterfall Dragon', LGRN)
def _(p):
    p.rect((26, 0, 47, 47), GREY); p.poly([(26, 0), (22, 20), (26, 47)], GREY); p.rect((31, 8, 42, 47), SKY)
    for x in (33, 37, 41): p.line([(x, 10), (x, 44)], WHT)
    p.ell((18, 40, 56, 52), BLUE); thick(p, [(37, 12), (26, 7), (14, 12)], BLUE, 11); p.rrect((3, 9, 22, 21), 4, BLUE); p.rect((3, 17, 16, 19), LBLUE); p.rect((5, 19, 15, 23), BLUE)
    p.poly([(18, 7), (27, -1), (24, 9)], GOLD); p.poly([(13, 7), (17, -1), (18, 8)], GOLD); p.eyes(14, 12, 0, 3); p.rect((4, 11, 5, 12), NAVY); p.line([(4, 22), (1, 30)], SKY); p.line([(9, 24), (8, 32)], SKY)
    for x in (26, 31, 36): p.poly([(x - 2, 4), (x + 1, -1), (x + 3, 5)], TEAL)
    p.rect((0, 43, 25, 47), DGRN)


@art('foam-swan', 'Foam Swan', BLUE)
def _(p):
    p.rect((0, 34, 47, 47), NAVY); thick(p, [(14, 32), (9, 24), (14, 16), (18, 10), (14, 6)], WHT, 6); p.circle(13, 7, 5, WHT); p.poly([(9, 6), (2, 9), (9, 10)], ORG); p.rect((11, 5, 12, 6), INK)
    p.ell((8, 22, 43, 42), WHT)
    for x, y, r in ((26, 19, 6), (35, 17, 6), (41, 22, 5), (20, 24, 5), (32, 25, 6)): p.circle(x, y, r, LBLUE); p.circle(x - 1, y - 1, r - 2, WHT)
    p.rect((0, 39, 47, 47), NAVY); waves(p, ((3, 41), (20, 43), (36, 41), (11, 45)), SKY); p.circle(4, 36, 2, LBLUE); p.circle(45, 35, 2, LBLUE)


@art('geyser-elephant', 'Geyser Elephant', CREAM)
def _(p):
    p.rect((0, 41, 47, 47), TAN); p.line([(8, 24), (8, 2)], SKY, 4)
    for x, y, r in ((3, 4, 3), (13, 4, 3), (8, 2, 4), (4, 12, 1), (13, 14, 1)): p.circle(x, y, r, SKY); p.circle(x, y - 1, max(0, r - 2), WHT)
    p.ell((20, 15, 46, 41), TEAL); p.circle(20, 20, 10, TEAL); p.line([(13, 23), (8, 29), (8, 22)], TEAL, 5); p.ell((19, 10, 33, 29), MINT); p.ell((21, 13, 31, 27), TEAL)
    legs(p, (22, 29, 36, 41), 35, 8, 5, TEAL, WHT); p.eyes(16, 18, 0, 3); p.poly([(13, 27), (11, 33), (17, 28)], WHT); p.line([(45, 24), (47, 31)], TEAL, 2)


@art('raincloud-frog', 'Raincloud Frog', GREY)
def _(p):
    p.spots(((5, 20), (42, 19), (3, 30), (44, 32), (12, 22), (36, 21), (8, 38), (40, 40)), BLUE, 1, 4); p.rect((0, 43, 47, 47), DGREY)
    p.ell((7, 21, 40, 46), GRN); p.circle(14, 22, 6, GRN); p.circle(33, 22, 6, GRN); p.ell((13, 32, 34, 46), LGRN); p.eyes(M, 21, 9.5, 4, YEL); p.line([(13, 30), (19, 33), (28, 33), (34, 30)], DGRN, 2)
    p.ell((3, 38, 14, 46), GRN); p.ell((33, 38, 44, 46), GRN)
    for x, y, r in ((12, 11, 6), (35, 11, 6), (19, 7, 7), (29, 7, 7), (24, 12, 6)): p.circle(x, y, r, WHT)
    p.rect((9, 16, 38, 17), LGREY)


@art('deep-glow-angler', 'Deep-Glow Anglerfish', INK)
def _(p):
    p.circle(8, 10, 8, NAVY); p.circle(8, 10, 5, TEAL); p.circle(8, 10, 2, YEL); p.line([(8, 9), (14, 4), (24, 8), (27, 14)], PURP, 2)
    p.ell((8, 11, 40, 43), PURP); p.poly([(36, 27), (47, 16), (46, 38)], DPURP); p.chord((4, 20, 28, 44), 90, 270, INK); p.poly([(8, 24), (22, 24), (22, 37), (10, 39)], INK)
    for x in (9, 13, 17, 21): p.poly([(x - 1, 24), (x + 2, 24), (x, 29)], WHT); p.poly([(x, 38), (x + 3, 38), (x + 1, 33)], WHT)
    p.eyes(20, 19, 0, 3, YEL); p.poly([(26, 13), (34, 5), (36, 17)], DPURP); p.poly([(28, 28), (36, 25), (36, 33)], DPURP); p.spots(((30, 20), (33, 38), (26, 39)), TEAL)


@art('island-turtle', 'Tide-Shell Turtle', SKY)
def _(p):
    p.rect((0, 32, 47, 47), BLUE); p.ell((10, 12, 41, 46), DGRN); p.rect((5, 32, 47, 47), BLUE); p.ell((7, 27, 44, 36), TEAL); p.ell((13, 15, 38, 31), LGRN)
    p.line([(24, 18), (26, 7)], BRN, 2)
    for dx, dy in ((-7, 3), (7, 2), (-4, -2), (5, -3)): p.line([(26, 7), (26 + dx, 7 + dy)], GRN, 2)
    p.ell((1, 22, 14, 34), GRN); p.eyes(6, 26, 0, 2); p.line([(2, 30), (6, 31)], INK); p.ell((12, 33, 20, 42), GRN); p.ell((32, 33, 40, 42), GRN); waves(p, ((2, 38), (22, 40), (40, 44), (8, 45)), WHT); p.rect((17, 22, 21, 24), CREAM); p.rect((29, 21, 34, 23), CREAM)


@art('kelp-serpent', 'Kelp Serpent', NAVY)
def _(p):
    p.ell((-6, 42, 53, 56), TAN)
    for x in (4, 42): p.line([(x, 44), (x + 3, 30), (x - 2, 18), (x + 2, 6)], TEAL, 2)
    thick(p, [(16, 43), (30, 38), (34, 30), (24, 25), (14, 20), (16, 11), (26, 9)], GRN, 7)
    for x, y, dx, dy in ((33, 36, 9, 3), (36, 28, 8, -5), (20, 27, -6, 7), (11, 22, -7, 4), (11, 13, -6, -6), (22, 41, -2, -8)): leaf(p, x, y, dx, dy, LGRN)
    p.ell((18, 3, 36, 16), GRN); p.eyes(26, 7, 0, 3, YEL); p.line([(28, 13), (35, 11)], DGRN); p.line([(36, 11), (41, 10)], RED); p.circle(43, 6, 1, SKY); p.circle(39, 3, 1, SKY)


@art('dewdrop-slime', 'Dewdrop Slime', DGRN)
def _(p):
    leaf(p, 46, 46, -44, -5, LGRN, GRN); leaf(p, 1, 3, 30, 6, GRN); p.poly([(24, 3), (33, 18), (14, 18)], SKY); p.ell((7, 11, 40, 41), SKY); p.ell((4, 30, 43, 42), SKY); p.ell((12, 16, 17, 25), WHT)
    p.eyes(M, 25, 6.5, 4, WHT, BLUE); p.grin(M, 32, 4, 4, False, WHT, BLUE); p.circle(41, 20, 3, SKY); p.circle(6, 22, 2, SKY); p.circle(37, 10, 2, SKY)


@art('mist-heron', 'Mist Heron', LBLUE)
def _(p):
    p.rect((0, 34, 47, 47), TEAL); p.ell((-10, 27, 24, 37), WHT); p.ell((22, 30, 60, 38), WHT)
    p.ell((18, 17, 43, 33), SKY); p.poly([(36, 20), (47, 27), (36, 30)], BLUE); p.poly([(24, 19), (40, 22), (28, 30)], BLUE); thick(p, [(22, 22), (14, 20), (18, 12), (14, 6)], SKY, 4); p.circle(14, 6, 4, SKY)
    p.poly([(11, 4), (0, 8), (11, 8)], GOLD); p.rect((13, 5, 14, 6), INK); p.line([(16, 4), (24, 8)], NAVY, 2); p.line([(27, 32), (27, 43)], DGOLD, 2); p.line([(33, 32), (36, 37), (33, 43)], DGOLD, 2)
    for x, y in ((4, 40), (38, 42), (12, 45)): p.rect((x, y, x + 6, y), LBLUE)


@art('tsunami-shark', 'Tsunami Shark', CORAL)
def _(p):
    p.poly([(0, 20), (6, 10), (16, 6), (26, 9), (30, 17), (22, 14), (18, 20), (22, 30), (47, 36), (47, 47), (0, 47)], BLUE)
    p.line([(1, 19), (7, 10), (16, 6), (26, 9), (30, 17)], WHT, 3); p.line([(6, 22), (8, 34), (20, 44)], SKY, 2); p.line([(13, 18), (15, 30), (34, 41)], SKY, 2)
    p.poly([(18, 22), (28, 13), (41, 14), (47, 20), (38, 29), (26, 35)], DGREY); p.poly([(25, 30), (38, 21), (47, 21), (38, 29), (27, 35)], WHT); p.poly([(28, 15), (27, 4), (36, 13)], DGREY); p.poly([(20, 23), (11, 22), (17, 31), (25, 31)], DGREY)
    p.eyes(39, 17, 0, 2, YEL); p.line([(37, 26), (45, 21)], DRED, 2); p.line([(31, 19), (33, 24)], INK); p.line([(28, 21), (30, 26)], INK)


@art('brook-otter', 'Brook Otter', DGRN)
def _(p):
    p.rect((0, 13, 47, 47), TEAL); p.ell((0, 8, 12, 17), GREY); p.ell((37, 6, 50, 17), GREY); p.ell((5, 19, 42, 43), SKY); p.ell((9, 21, 38, 46), BLUE)
    p.ell((12, 23, 35, 45), BRN); p.ell((17, 27, 30, 43), TAN); p.ell((11, 5, 36, 27), BRN); p.ell((11, 5, 16, 10), BRN); p.ell((31, 5, 36, 10), BRN); p.ell((16, 15, 31, 26), TAN); p.rect((21, 16, 26, 18), INK)
    p.eyes(M, 12, 5.5, 2); p.smile(M, 21, 3); p.line([(15, 30), (21, 33)], DBRN, 3); p.line([(32, 30), (26, 33)], DBRN, 3); p.circle(M, 33, 3, LBLUE); waves(p, ((1, 24), (41, 27), (3, 42), (40, 43)), LBLUE)


@art('steam-lizard', 'Steam Lizard', CREAM)
def _(p):
    p.rect((0, 38, 47, 47), RUST); thick(p, [(40, 36), (30, 38), (20, 34), (12, 26)], TEAL, 9); thick(p, [(40, 36), (45, 28), (42, 20), (37, 24)], TEAL, 4); p.ell((3, 14, 23, 31), TEAL); p.eyes(12, 19, 0, 4, YEL); p.line([(4, 26), (14, 28)], DGRN, 2)
    for x in (22, 29, 36): p.rect((x, 24, x + 3, 33), DGREY); p.ell((x - 2, 14, x + 5, 22), WHT); p.ell((x, 6 - x % 3, x + 8, 14), WHT)
    p.line([(17, 35), (13, 43)], TEAL, 4); p.line([(33, 38), (36, 44)], TEAL, 4); p.line([(3, 21), (0, 18)], WHT, 2)


# ---- ice ----
@art('frost-wolf', 'Frost Wolf', NAVY)
def _(p):
    snow(p, ((3, 4), (43, 5), (45, 40), (2, 41), (22, 2))); p.b.poly([(6, 14), (16, 1), (19, 21)], SKY); p.b.poly([(10, 13), (15, 6), (16, 17)], BLUE)
    p.b.poly([(0, 10), (14, 12), (23, 25), (18, 27), (20, 34), (13, 35), (10, 42), (0, 47)], SKY); p.b.poly([(0, 22), (5, 26), (18, 26), (13, 36), (0, 46)], WHT); p.b.poly([(0, 10), (4, 11), (4, 27), (0, 32)], BLUE)
    p.b.poly([(5, 20), (13, 19), (12, 24), (6, 24)], YEL); p.b.rect((8, 20, 9, 24), INK); p.ell((20, 32, 27, 37), INK); p.smile(M, 41, 3, NAVY); p.b.poly([(3, 41), (5, 41), (4, 45)], LBLUE)


@art('avalanche-ram', 'Avalanche Ram', BLUE)
def _(p):
    p.poly([(0, 47), (0, 24), (10, 12), (20, 30), (38, 8), (47, 20), (47, 47)], LBLUE); p.rect((0, 41, 47, 47), WHT)
    for s in (-1, 1):
        x = lambda v: 23.5 + s * v
        for r, c in ((10, SKY), (7, NAVY), (5, SKY), (2, NAVY)): p.circle(x(14), 20, r, c)
    p.ell((12, 11, 35, 45), WHT); p.shag(23.5, 11, 11, 7, 11, 2, WHT); p.ell((15, 17, 32, 43), DGREY); p.eyes(M, 24, 5.5, 3, YEL); p.ell((20, 35, 27, 40), GREY); p.rect((21, 37, 22, 38), INK); p.rect((25, 37, 26, 38), INK)


@art('glacier-mammoth', 'Glacier Mammoth', SKY)
def _(p):
    p.poly([(0, 38), (10, 20), (22, 38)], WHT); p.rect((0, 38, 47, 47), LBLUE); p.ell((16, 12, 46, 42), BLUE); p.ell((7, 6, 30, 32), BLUE); p.ell((11, 3, 23, 12), NAVY)
    for x in range(17, 46, 5): p.poly([(x, 34), (x + 5, 34), (x + 2, 43)], BLUE)
    legs(p, (20, 27, 35, 41), 38, 7, 5, NAVY); p.line([(10, 22), (6, 32), (8, 41)], BLUE, 6); p.arc((8, 22, 28, 40), 60, 175, WHT, 3); p.ell((20, 14, 30, 27), NAVY); p.eyes(13, 17, 0, 3); p.spots(((28, 15), (36, 18), (41, 26), (33, 27)), SKY, 3, 2)


@art('frost-spider', 'Frost Spider', INK)
def _(p):
    for a in range(0, 360, 45): p.line([(24, 22), (24 + 34 * math.cos(math.radians(a + 22)), 22 + 34 * math.sin(math.radians(a + 22)))], NAVY)
    for s in (-1, 1):
        x = lambda v: 23.5 + s * v
        for pts in ([(6, 20), (15, 9), (20, 15)], [(7, 23), (19, 20), (22, 28)], [(7, 27), (18, 31), (20, 40)], [(6, 30), (11, 38), (11, 45)]): p.line([(x(a), b) for a, b in pts], SKY, 2)
    p.ell((13, 17, 34, 40), BLUE); p.ell((15, 8, 32, 23), SKY); flake(p, 24, 30, 7); p.eyes(M, 15, 4.5, 3, WHT, RED); p.dots(((21, 10), (26, 10), (19, 11), (28, 11)), RED); p.fangs(M, 22, 2.5)


@art('snowflake-stag', 'Snowflake Stag', BLUE)
def _(p):
    p.rect((0, 40, 47, 47), WHT); snow(p, ((3, 20), (43, 27), (36, 2), (2, 34), (45, 14)))
    p.b.line([(5, 14), (11, 9), (12, 1)], LBLUE, 2); p.b.line([(11, 9), (19, 7), (20, 2)], LBLUE, 2); p.b.line([(9, 11), (17, 14), (21, 12)], LBLUE, 2)
    p.b.poly([(8, 18), (20, 16), (17, 23), (8, 23)], SKY); p.poly([(15, 15), (32, 15), (34, 26), (28, 40), (19, 40), (13, 26)], SKY); p.poly([(12, 47), (16, 33), (31, 33), (35, 47)], SKY); p.ell((18, 29, 29, 42), WHT); p.ell((21, 33, 26, 37), NAVY)
    p.eyes(M, 24, 6.5, 3); flake(p, 24, 17, 4)


@art('ice-block-golem', 'Ice Block Golem', NAVY)
def _(p):
    snow(p); p.rect((0, 42, 47, 47), WHT); p.rect((14, 3, 33, 17), LBLUE); p.rect((9, 18, 38, 36), SKY); p.rect((1, 20, 8, 34), LBLUE); p.rect((39, 20, 46, 34), LBLUE); p.rect((0, 33, 9, 40), SKY); p.rect((38, 33, 47, 40), SKY)
    p.rect((12, 36, 20, 45), LBLUE); p.rect((27, 36, 35, 45), LBLUE); p.eyes(M, 9, 4.5, 3, WHT, BLUE); p.rect((19, 14, 28, 15), BLUE); p.poly([(11, 20), (20, 20), (11, 28)], WHT); p.poly([(16, 4), (21, 4), (16, 8)], WHT); p.rect((22, 24, 25, 32), BLUE); p.rect((20, 26, 27, 30), BLUE)


@art('hailstone-penguin', 'Hailstone Penguin', DPURP)
def _(p):
    p.rect((0, 41, 47, 47), LBLUE); p.ell((9, 4, 38, 46), BLUE); p.ell((14, 14, 33, 45), WHT); p.b.ell((0, 7, 10, 21), WHT); p.poly([(10, 18), (2, 34), (11, 32)], BLUE); p.poly([(37, 18), (45, 34), (36, 32)], BLUE)
    p.eyes(M, 14, 4.5, 3); p.poly([(20, 18), (27, 18), (24, 23)], ORG); p.ell((12, 42, 21, 46), ORG); p.ell((26, 42, 35, 46), ORG)
    for x, y, r in ((4, 8, 3), (43, 7, 3), (6, 22, 2), (42, 22, 2), (36, 2, 2), (24, 33, 5)): p.circle(x, y, r, SKY); p.rect((x - 1, y - 1, x, y - 1), WHT)


@art('aurora-serpent', 'Aurora Serpent', INK)
def _(p):
    stars(p, ((4, 3), (44, 4), (3, 22), (45, 26), (25, 2))); p.poly([(0, 47), (0, 40), (12, 34), (24, 41), (36, 33), (47, 40), (47, 47)], WHT)
    path = [(4, 33), (12, 27), (22, 31), (32, 27), (36, 19), (28, 15)]
    for dy, c in ((-5, PURP), (0, TEAL), (4, LGRN)): thick(p, [(x, y + dy) for x, y in path], c, 5)
    p.ell((14, 4, 33, 20), TEAL); p.poly([(28, 7), (39, 2), (33, 12)], LGRN); p.poly([(25, 5), (32, -2), (30, 8)], PURP); p.eyes(21, 10, 0, 3, YEL); p.line([(14, 15), (20, 16)], NAVY)


@art('frostwing-dragon', 'Frostwing Dragon', LPURP)
def _(p):
    p.b.poly([(5, 26), (12, 8), (23, 3), (22, 16), (23, 28), (16, 26), (10, 32)], SKY); p.b.line([(8, 26), (20, 6)], WHT, 2); p.b.line([(9, 28), (21, 24)], WHT)
    p.ell((12, 23, 35, 46), BLUE); p.ell((17, 27, 30, 45), LBLUE); p.b.poly([(3, 7), (8, -1), (9, 9)], WHT); p.ell((13, 6, 34, 26), BLUE); p.ell((17, 16, 30, 26), SKY); p.eyes(M, 14, 5.5, 3); p.rect((20, 19, 21, 20), NAVY); p.rect((26, 19, 27, 20), NAVY); p.fangs(M, 25, 3.5)
    for y in (31, 35, 39): p.rect((19, y, 28, y), SKY)
    p.ell((9, 40, 17, 46), BLUE); p.ell((30, 40, 38, 46), BLUE)


@art('ice-tusk-narwhal', 'Ice-Tusk Narwhal', LBLUE)
def _(p):
    p.rect((0, 30, 47, 47), BLUE); p.poly([(30, 30), (38, 18), (47, 30)], WHT); p.poly([(36, 30), (38, 18), (41, 30)], SKY)
    p.ell((9, 15, 42, 42), DGREY); p.poly([(34, 34), (47, 39), (44, 46), (32, 41)], DGREY); p.ell((11, 29, 36, 42), WHT); p.poly([(12, 21), (1, 3), (17, 17)], WHT); p.line([(5, 8), (8, 8)], SKY); p.line([(7, 12), (11, 12)], SKY); p.line([(9, 16), (14, 15)], SKY)
    p.eyes(18, 26, 0, 3); p.smile(13, 31, 3, NAVY); p.poly([(24, 34), (33, 36), (28, 43)], NAVY); p.spots(((28, 19), (33, 23), (26, 24), (37, 29)), GREY); p.rect((0, 42, 47, 47), TEAL)


@art('blizzard-owl', 'Blizzard Owl', DGREY)
def _(p):
    snow(p, ((3, 5), (43, 4), (44, 22), (2, 25), (5, 38), (42, 38))); p.rect((0, 42, 47, 44), BRN); p.ell((8, 5, 39, 45), WHT); p.b.poly([(5, 8), (15, 2), (13, 13)], WHT)
    p.b.poly([(11, 19), (17, 24), (14, 41), (9, 36)], LBLUE); p.b.ell((0, 9, 13, 23), LBLUE); p.eyes(M, 16, 6.5, 4, YEL); p.poly([(21, 20), (26, 20), (24, 25)], INK)
    for y in (29, 34, 39): p.spots([(x, y) for x in range(16 + y % 2 * 2, 32, 5)], SKY, 3, 1)
    p.rect((17, 42, 21, 46), ORG); p.rect((26, 42, 30, 46), ORG)


@art('iceberg-crab', 'Iceberg-Shelled Crab', TEAL)
def _(p):
    p.rect((0, 40, 47, 47), TAN); p.poly([(9, 30), (14, 14), (20, 17), (25, 3), (33, 14), (37, 11), (40, 30)], WHT); p.poly([(25, 3), (33, 14), (37, 11), (40, 30), (27, 30)], SKY); p.line([(20, 17), (22, 29)], LBLUE, 2)
    p.ell((7, 24, 40, 41), CORAL)
    for x0, x1 in ((11, 5), (16, 12), (31, 35), (36, 42)): p.line([(x0, 38), (x1, 45)], CORAL, 2)
    p.line([(9, 30), (4, 25)], CORAL, 3); p.line([(38, 30), (43, 25)], CORAL, 3); p.circle(5, 20, 4, CORAL); p.circle(42, 20, 4, CORAL); p.poly([(5, 20), (2, 14), (8, 14)], TEAL); p.poly([(42, 20), (39, 14), (45, 14)], TEAL)
    p.eyes(M, 30, 5.5, 4); p.smile(M, 37, 3)


@art('frozen-lantern-ghost', 'Frozen Lantern Ghost', NAVY)
def _(p):
    snow(p, ((4, 6), (42, 9), (3, 33), (44, 36), (36, 2))); p.arc((16, 0, 31, 15), 180, 360, GOLD, 2); p.rect((12, 8, 35, 11), GOLD); p.rect((12, 40, 35, 43), GOLD); p.rrect((9, 11, 38, 40), 3, LBLUE); p.rect((14, 43, 33, 45), DGOLD)
    p.ell((14, 14, 33, 34), WHT); p.poly([(14, 25), (33, 25), (33, 37), (29, 34), (26, 38), (22, 34), (18, 38), (14, 35)], WHT); p.eyes(M, 23, 4.5, 3, BLUE, INK); p.circle(M, 29, 2, INK)
    for x in (12, 20, 28, 34): p.poly([(x - 2, 11), (x + 2, 11), (x, 17)], SKY)


# ---- air ----
@art('cyclone-genie', 'Cyclone Genie', CREAM)
def _(p):
    for y, w, dx in ((28, 15, 0), (32, 12, 2), (36, 9, -1), (40, 6, 1), (44, 3, -1)): p.ell((23 - w + dx, y - 2, 24 + w + dx, y + 3), TEAL if y % 8 else SKY)
    p.rrect((12, 15, 35, 31), 6, SKY); p.line([(12, 20), (4, 24), (12, 28)], SKY, 4); p.line([(35, 20), (43, 24), (35, 28)], SKY, 4); p.ell((14, 2, 33, 20), SKY); p.rect((14, 6, 33, 9), PURP); p.circle(M, 7, 2, YEL); p.poly([(22, 3), (26, -2), (27, 4)], PURP)
    p.eyes(M, 12, 4.5, 2); p.grin(M, 15, 4, 3, False); p.spots(((3, 36), (40, 38), (2, 10), (43, 8)), TAN, 4, 1)


@art('breeze-butterfly', 'Breeze Butterfly', LGRN)
def _(p):
    p.b.ell((2, 4, 22, 26), WHT); p.b.ell((2, 22, 17, 42), SKY); p.b.ell((6, 8, 18, 21), SKY); p.b.ell((10, 11, 16, 17), BLUE); p.b.ell((6, 27, 13, 36), WHT)
    p.rrect((21, 15, 26, 42), 2, PURP); p.circle(M, 12, 6, PURP); p.b.line([(2, 7), (7, 1)], PURP); p.eyes(M, 11, 2.5, 2); p.smile(M, 15, 2, WHT, 1)
    for x, y in ((1, 44), (34, 45), (17, 46)): p.line([(x, y), (x + 9, y)], WHT)


@art('kite-ray', 'Kite Ray', SKY)
def _(p):
    p.cloud(8, 40); p.cloud(40, 9); p.poly([(20, 2), (44, 20), (26, 34), (3, 16)], RED); p.poly([(20, 2), (26, 34), (3, 16)], YEL); p.poly([(20, 2), (44, 20), (23, 18)], ORG); p.poly([(23, 18), (26, 34), (3, 16)], CORAL)
    p.line([(26, 34), (30, 39), (26, 43), (32, 46)], NAVY, 1)
    for x, y in ((30, 39), (26, 43)): p.bow(x, y, 3, BLUE, NAVY)
    p.eyes(18, 15, 5, 3); p.eyes(18, 15, 5, 3); p.smile(19, 21, 3)


@art('storm-crow', 'Storm Crow', DGREY)
def _(p):
    for x, y, r in ((6, 6, 7), (17, 3, 7), (30, 4, 8), (42, 6, 7)): p.circle(x, y, r, GREY)
    bolt(p, 7, 14, 26); bolt(p, 42, 14, 26); p.rect((0, 42, 47, 44), BRN); p.ell((14, 17, 36, 41), INK); p.poly([(30, 26), (40, 42), (28, 40)], INK); p.circle(19, 17, 7, INK); p.poly([(13, 15), (4, 19), (14, 20)], GOLD)
    p.eyes(18, 15, 0, 3, WHT, BLUE); p.poly([(22, 24), (34, 26), (30, 37)], NAVY); p.line([(22, 39), (21, 43)], GOLD, 2); p.line([(27, 39), (28, 43)], GOLD, 2)


@art('cloud-sheep', 'Cloud Sheep', BLUE)
def _(p):
    for x, y in ((3, 8), (36, 4), (41, 44)): p.rect((x, y, x + 6, y), SKY)
    for x in (16, 23, 31, 37): p.rect((x, 34, x + 2, 42), INK)
    for x, y, r in ((18, 20, 8), (28, 16, 9), (37, 21, 8), (40, 28, 6), (20, 29, 8), (31, 29, 9)): p.circle(x, y, r, WHT)
    for x, y in ((28, 19), (35, 25), (25, 30)): p.arc((x - 4, y - 3, x + 4, y + 4), 20, 170, LBLUE, 2)
    p.ell((5, 15, 20, 33), INK); p.ell((1, 19, 9, 24), INK); p.eyes(12, 22, 3, 2, YEL); p.rect((11, 28, 13, 29), PINK); p.circle(13, 14, 4, WHT); p.circle(17, 12, 3, WHT)


@art('breeze-snail', 'Wind-Spiral Snail', LPINK)
def _(p):
    p.rect((0, 41, 47, 47), GRN); p.rrect((3, 34, 43, 42), 4, TEAL); p.line([(9, 36), (7, 24)], TEAL, 6)
    for r, c, d in ((15, SKY, 0), (12, WHT, 1), (9, SKY, 0), (6, WHT, 1), (3, SKY, 0)): p.circle(28 - d, 23 + d, r, c)
    p.line([(28, 8), (43, 4)], SKY, 3); p.line([(40, 15), (47, 13)], WHT, 2); p.circle(7, 24, 5, TEAL); p.line([(5, 21), (3, 14)], TEAL, 2); p.line([(9, 21), (11, 14)], TEAL, 2); p.eyes(7, 12, 4, 2); p.smile(7, 26, 2)


@art('inflated-blowfish', 'Air-Puffed Blowfish', NAVY)
def _(p):
    for k in range(18): a = k * math.pi / 9; spike(p, 24 + 16 * math.cos(a), 24 + 16 * math.sin(a), 6 * math.cos(a), 6 * math.sin(a), 5, GOLD)
    p.circle(M, 24, 17, YEL); p.chord((7, 7, 40, 41), 10, 170, WHT); p.b.poly([(16, 20), (23, 15), (23, 29)], ORG); p.eyes(M, 19, 7.5, 5); p.circle(M, 27, 3, CORAL); p.circle(M, 27, 1, DRED)
    for x, y, r in ((5, 5, 2), (9, 1, 1), (42, 42, 2), (45, 37, 1)): p.circle(x, y, r, LBLUE)


@art('jet-stream-swallow', 'Jet-Stream Swallow', CORAL)
def _(p):
    p.rect((0, 34, 47, 47), LPINK); p.cloud(10, 40); p.cloud(38, 42)
    for y in (8, 16, 27): p.line([(24, y + 6), (47, y)], WHT, 2)
    p.poly([(2, 19), (12, 14), (26, 19), (44, 30), (34, 30), (38, 38), (26, 29), (12, 26)], NAVY); p.poly([(15, 16), (34, 1), (28, 20)], NAVY); p.poly([(16, 24), (20, 41), (28, 25)], BLUE); p.ell((4, 14, 19, 26), NAVY); p.poly([(5, 21), (17, 22), (13, 26), (7, 25)], RED); p.poly([(5, 18), (-1, 20), (5, 22)], GOLD)
    p.eyes(10, 18, 0, 2); p.poly([(14, 25), (26, 24), (20, 28)], WHT)


# ---- lightning ----
@art('thunderhorn-bull', 'Thunderhorn Bull', DPURP)
def _(p):
    for s in (-1, 1): x = lambda v: 23.5 + s * v; p.poly([(x(9), 17), (x(17), 15), (x(15), 9), (x(22), 11), (x(20), 1), (x(23), 15), (x(17), 20), (x(9), 24)], YEL)
    p.b.poly([(10, 20), (21, 23), (13, 28)], NAVY); p.poly([(11, 13), (36, 13), (37, 28), (31, 45), (16, 45), (10, 28)], NAVY); p.ell((14, 32, 33, 46), LPURP); p.shag(23.5, 13, 10, 6, 9, 2, INK)
    p.rect((18, 37, 20, 39), INK); p.rect((27, 37, 29, 39), INK); p.arc((18, 36, 29, 46), 20, 160, YEL, 2); p.eyes(M, 25, 7.5, 3, YEL, RED)


@art('plasma-globe-ghost', 'Plasma Globe Ghost', INK)
def _(p):
    p.poly([(13, 47), (17, 38), (30, 38), (34, 47)], DGREY); p.circle(M, 21, 20, PURP); p.circle(M, 21, 17, DPURP)
    for pts in ([(24, 21), (17, 13), (16, 6)], [(24, 21), (32, 14), (34, 7)], [(24, 21), (13, 23), (8, 19)], [(24, 21), (35, 24), (40, 20)], [(24, 21), (17, 31), (13, 33)], [(24, 21), (31, 30), (36, 33)]): p.line(pts, PINK, 2)
    p.ell((14, 12, 33, 30), LPINK); p.eyes(M, 20, 4.5, 3, WHT, PURP); p.circle(M, 26, 2, DPURP); p.rect((17, 42, 30, 43), YEL)


@art('battery-beetle', 'Battery Beetle', MINT)
def _(p):
    for s in (-1, 1):
        for y0, y1 in ((20, 15), (28, 29), (36, 42)): p.line([(23.5 + s * 10, y0), (23.5 + s * 18, y1), (23.5 + s * 21, y1 + 4)], INK, 2)
    p.ell((13, 2, 34, 18), DGREY); p.b.line([(4, 4), (9, -1)], INK, 2); p.rrect((10, 13, 37, 46), 6, INK); p.rect((10, 15, 37, 23), GOLD); p.rect((23, 16, 24, 46), DGREY); p.rect((22, 17, 25, 21), INK); p.rect((20, 18, 27, 20), INK)
    for k, c in enumerate((GRN, GRN, YEL, RED)): p.rect((13, 26 + k * 5, 20, 28 + k * 5), c); p.rect((27, 26 + k * 5, 34, 28 + k * 5), c)
    p.eyes(M, 9, 5.5, 3, YEL)


@art('circuit-snake', 'Circuit Snake', DGRN)
def _(p):
    for pts in ([(0, 6), (12, 6), (16, 2)], [(47, 42), (38, 42), (34, 46)], [(0, 41), (6, 41), (10, 46)], [(47, 24), (42, 20)]): p.line(pts, GRN, 1)
    p.line([(8, 38), (38, 38), (38, 27), (12, 27), (12, 15), (28, 15)], GOLD, 7); p.rect((35, 35, 41, 41), GOLD); p.rect((35, 24, 41, 30), GOLD); p.rect((9, 24, 15, 30), GOLD); p.rect((9, 12, 15, 18), GOLD)
    for x, y in ((14, 38), (22, 38), (30, 38), (38, 32), (30, 27), (21, 27), (12, 21)): p.rect((x - 1, y - 1, x + 1, y + 1), INK)
    p.rrect((24, 7, 44, 22), 3, INK); p.eyes(36, 12, 4, 3, LGRN); p.rect((29, 18, 42, 18), GREY); p.line([(8, 38), (3, 33)], GOLD, 3); p.rect((27, 4, 28, 7), GREY); p.rect((34, 4, 35, 7), GREY); p.rect((41, 4, 42, 7), GREY)


@art('light-bulb-moth', 'Light Bulb Moth', NAVY)
def _(p):
    p.circle(M, 26, 21, PURP); p.b.poly([(5, 17), (19, 4), (23, 14), (20, 26), (6, 30)], CREAM); p.b.poly([(5, 28), (17, 29), (14, 42), (6, 37)], TAN); p.b.ell((11, 11, 17, 17), ORG); p.b.ell((9, 31, 13, 35), ORG)
    p.b.line([(3, 10), (9, 2)], CREAM, 2); p.ell((15, 8, 32, 27), YEL); p.rect((19, 24, 28, 31), YEL); p.rect((19, 31, 28, 41), GREY); p.rect((19, 34, 28, 34), DGREY); p.rect((19, 38, 28, 38), DGREY); p.rect((21, 42, 26, 44), DGREY); p.eyes(M, 17, 4.5, 3); p.smile(M, 23, 2)


@art('magnet-crab', 'Magnet Crab', CREAM)
def _(p):
    p.rect((0, 40, 47, 47), GREY)
    for s in (-1, 1):
        x = lambda v: 23.5 + s * v
        p.line([(x(12), 29), (x(18), 24), (x(16), 18)], DGREY, 3); p.chord((min(x(8), x(22)), 5, max(x(8), x(22)), 21), 0, 360, RED); p.rect((min(x(12), x(18)), 1, max(x(12), x(18)), 14), CREAM)
        p.rect((min(x(8), x(12)), 2, max(x(8), x(12)), 12), RED); p.rect((min(x(18), x(22)), 2, max(x(18), x(22)), 12), RED); p.rect((min(x(8), x(12)), 2, max(x(8), x(12)), 5), DGREY); p.rect((min(x(18), x(22)), 2, max(x(18), x(22)), 5), DGREY)
        for a, b in ((8, 11), (12, 18), (14, 22)): p.line([(x(a), 36), (x(b), 44)], DGREY, 2)
    p.ell((8, 21, 39, 41), BLUE); p.eyes(M, 28, 6.5, 4); p.smile(M, 36, 4)


@art('neon-gecko', 'Neon Gecko', INK)
def _(p):
    for y in range(6, 48, 9): p.rect((0, y, 47, y), NAVY)
    thick(p, [(18, 15), (23, 24), (28, 31)], LGRN, 10); thick(p, [(28, 31), (34, 38), (31, 44), (23, 44)], DPINK, 4)
    for pts in ([(18, 19), (9, 23), (6, 29)], [(23, 17), (33, 15), (39, 9)], [(25, 30), (16, 35), (14, 42)], [(30, 27), (38, 27), (43, 32)]): p.line(pts, LGRN, 3); p.circle(pts[-1][0], pts[-1][1], 2, YEL)
    p.ell((6, 3, 24, 19), LGRN); p.eyes(10, 9, 0, 3, YEL); p.eyes(19, 7, 0, 3, YEL); p.spots(((20, 20), (23, 25), (27, 30)), DPINK, 3, 2); p.line([(9, 15), (16, 15)], DGRN)


@art('static-cat', 'Static-Fur Cat', BLUE)
def _(p):
    p.shag(23.5, 26, 22, 19, 20, 5, LGREY); p.b.poly([(5, 14), (13, 1), (17, 17)], LGREY); p.b.poly([(9, 13), (13, 6), (14, 16)], PINK); p.ell((11, 14, 36, 38), WHT)
    p.eyes(M, 23, 6.5, 4, SKY); p.poly([(21, 28), (26, 28), (24, 30)], DPINK); p.smile(M, 32, 3); p.b.line([(9, 29), (17, 27)], DGREY); p.b.line([(9, 32), (17, 34)], DGREY)
    for x, y in ((3, 4), (43, 5), (2, 39), (44, 38)): bolt(p, x, y, 8)


@art('lightning-tiger', 'Lightning-Striped Tiger', TEAL)
def _(p):
    p.b.ell((9, 4, 19, 14), ORG); p.b.ell((11, 6, 17, 12), INK); p.ell((4, 6, 43, 45), ORG); p.b.poly([(3, 30), (14, 27), (17, 36), (9, 43), (0, 44)], WHT); p.ell((16, 26, 31, 41), WHT)
    p.poly([(22, 6), (26, 6), (25, 12), (28, 12), (22, 20), (23, 14), (20, 14)], YEL)
    for s in (-1, 1): x = lambda v: 23.5 + s * v; p.poly([(x(20), 19), (x(13), 22), (x(15), 24), (x(10), 27), (x(19), 24), (x(17), 22)], INK); p.poly([(x(18), 29), (x(12), 31), (x(14), 33), (x(9), 36), (x(17), 34)], INK); p.poly([(x(8), 7), (x(6), 13), (x(8), 13), (x(6), 18), (x(11), 11), (x(9), 11)], INK)
    p.eyes(M, 22, 7.5, 3, YEL); p.poly([(20, 28), (27, 28), (24, 32)], DPINK); p.smile(M, 35, 4)


@art('radio-wave-bat', 'Radio Wave Bat', LPURP)
def _(p):
    for r in (22, 17, 12): p.arc((24 - r, 14 - r, 24 + r, 14 + r), 215, 325, WHT, 2)
    p.b.poly([(5, 24), (16, 14), (23, 19), (23, 34), (18, 30), (14, 36), (10, 31), (5, 37)], DPURP); p.ell((13, 16, 34, 41), PURP); p.b.poly([(3, 19), (9, 7), (10, 21)], PURP); p.eyes(M, 25, 4.5, 4, YEL); p.grin(M, 31, 4, 4, False, None); p.fangs(M, 31, 2.5)
    p.line([(24, 17), (24, 8)], DGREY, 2); p.circle(M, 7, 2, RED); p.rect((18, 41, 20, 44), DPURP); p.rect((27, 41, 29, 44), DPURP)


@art('socket-goblin', 'Plug-Tailed Goblin', GOLD)
def _(p):
    p.rect((0, 41, 47, 47), DGOLD); p.rect((36, 5, 46, 17), WHT); p.rect((39, 9, 40, 13), INK); p.rect((43, 9, 44, 13), INK); p.line([(30, 38), (40, 38), (42, 27)], INK, 2); p.rect((38, 21, 45, 27), INK); p.rect((39, 18, 40, 21), GREY); p.rect((43, 18, 44, 21), GREY)
    p.ell((9, 22, 32, 45), TEAL); p.poly([(7, 17), (-1, 9), (9, 24)], GRN); p.poly([(33, 17), (35, 3), (29, 13)], GRN); p.ell((5, 7, 34, 31), GRN); p.eyes(19.5, 17, 5.5, 4, YEL); p.grin(19.5, 23, 6, 5, True, None); p.rect((9, 43, 16, 46), GRN); p.rect((24, 43, 31, 46), GRN); bolt(p, 20, 31, 11)


# ---- earth ----
@art('sand-tunnel-worm', 'Sand Tunnel Worm', SKY)
def _(p):
    p.circle(39, 8, 5, YEL); p.poly([(0, 38), (12, 33), (26, 38), (40, 33), (47, 36), (47, 47), (0, 47)], GOLD); p.ell((10, 35, 35, 45), BRN)
    for y, c in ((36, CORAL), (30, ROSE), (24, CORAL), (18, ROSE)): p.ell((12, y - 7, 33, y + 6), c)
    p.ell((11, 4, 34, 22), CORAL); p.ell((15, 11, 30, 21), DRED)
    for x in (17, 21, 25): p.poly([(x, 12), (x + 4, 12), (x + 2, 16)], WHT)
    p.eyes(M, 8, 6.5, 3); p.poly([(5, 42), (20, 40), (40, 42), (47, 47), (0, 47)], GOLD)


@art('amethyst-bat', 'Amethyst Bat', INK)
def _(p):
    for x, h in ((2, 9), (9, 5), (37, 6), (44, 10)): p.poly([(x - 4, 0), (x + 4, 0), (x, h)], DGREY)
    p.b.poly([(5, 20), (13, 10), (22, 14), (23, 27), (18, 25), (15, 32), (10, 27), (5, 34)], PURP); p.b.poly([(5, 20), (13, 10), (15, 32)], LPURP); p.b.poly([(13, 10), (22, 14), (18, 25)], DPURP)
    p.poly([(17, 15), (30, 15), (35, 27), (24, 43), (12, 27)], LPURP); p.poly([(24, 15), (30, 15), (35, 27), (24, 43)], PURP); p.b.poly([(2, 15), (8, 5), (9, 18)], LPURP); p.eyes(M, 23, 4.5, 3); p.fangs(M, 29, 3); p.rect((19, 28, 28, 29), INK)


@art('geode-tortoise', 'Geode Tortoise', CREAM)
def _(p):
    p.rect((0, 41, 47, 47), TAN); p.chord((6, 7, 42, 59), 180, 360, DGREY); p.chord((11, 13, 37, 53), 180, 360, LPURP); p.chord((16, 19, 32, 47), 180, 360, PURP)
    for x in (15, 21, 27, 33): p.poly([(x - 3, 33), (x + 3, 33), (x, 24)], WHT)
    p.rect((6, 33, 42, 36), GREY); p.ell((-2, 20, 12, 34), GRN); p.eyes(4, 25, 0, 3); p.line([(0, 30), (5, 31)], DGRN); legs(p, (9, 31), 36, 8, 7, GRN); p.poly([(41, 34), (47, 38), (41, 38)], GRN)


@art('canyon-camel', 'Canyon Camel', SKY)
def _(p):
    for y, c in ((8, ORG), (14, RUST), (20, ORG), (26, RUST)): p.poly([(0, y), (9 + y // 4, y), (11 + y // 4, y + 6), (0, y + 6)], c)
    p.rect((0, 32, 47, 38), ORG); p.rect((0, 39, 47, 47), RUST); p.ell((17, 17, 42, 34), TAN); p.ell((21, 9, 30, 24), TAN); p.ell((31, 9, 40, 24), TAN); p.line([(20, 27), (13, 25), (12, 13)], TAN, 5); p.ell((4, 7, 17, 17), TAN); p.poly([(14, 8), (18, 3), (17, 10)], BRN)
    p.eyes(11, 11, 0, 2); p.rect((4, 14, 10, 14), BRN); p.rect((22, 9, 29, 11), BRN); p.rect((32, 9, 39, 11), BRN)
    for x in (20, 25, 34, 39): p.rect((x, 31, x + 2, 43), TAN); p.rect((x - 1, 43, x + 2, 44), BRN)


@art('ruby-scarab', 'Ruby Scarab', GOLD)
def _(p):
    p.circle(M, 24, 22, CREAM)
    for s in (-1, 1):
        for pts in ([(8, 16), (17, 11), (19, 5)], [(12, 27), (20, 26), (22, 31)], [(9, 37), (16, 41), (16, 46)]): p.line([(23.5 + s * x, y) for x, y in pts], INK, 2)
    p.ell((15, 3, 32, 15), INK); p.ell((12, 8, 35, 20), DRED); p.ell((10, 15, 37, 45), RED); p.poly([(13, 24), (22, 18), (22, 30)], CORAL); p.poly([(34, 24), (25, 18), (25, 30)], DRED); p.poly([(22, 30), (13, 32), (20, 42)], DRED); p.poly([(25, 30), (34, 32), (27, 42)], CORAL); p.rect((23, 16, 24, 45), INK); p.eyes(M, 8, 4.5, 2, YEL)


@art('emerald-mantis', 'Emerald Mantis', DPURP)
def _(p):
    p.b.line([(5, 20), (17, 26), (9, 34)], GRN, 3); p.b.line([(5, 36), (16, 40), (19, 46)], GRN, 2); p.b.line([(9, 34), (15, 29)], MINT, 1); p.poly([(20, 19), (27, 19), (30, 34), (24, 47), (17, 34)], GRN); p.poly([(24, 19), (27, 19), (30, 34), (24, 47)], DGRN); p.rect((21, 24, 23, 34), MINT)
    p.poly([(9, 6), (38, 6), (24, 22)], GRN); p.poly([(24, 6), (38, 6), (24, 22)], DGRN); p.b.line([(4, 6), (10, -1)], MINT); p.b.ell((8, 3, 17, 13), MINT); p.b.rect((11, 7, 13, 9), INK); p.rect((22, 17, 25, 18), INK)


@art('sapphire-peacock', 'Sapphire Peacock', CREAM)
def _(p):
    for k in range(-4, 5):
        a = math.radians(-90 + k * 20); x, y = 24 + 20 * math.cos(a), 30 + 23 * math.sin(a); p.line([(24, 34), (x, y)], TEAL, 5); p.circle(x, y, 4, TEAL); p.circle(x, y, 2, BLUE)
    p.ell((14, 22, 33, 46), NAVY); p.poly([(19, 26), (24, 17), (29, 26), (24, 42)], BLUE); p.circle(M, 17, 6, NAVY)
    for x in (20, 24, 28): p.line([(24, 12), (x, 6)], NAVY); p.rect((x - 1, 5, x, 6), GOLD)
    p.eyes(M, 16, 3, 2); p.poly([(22, 19), (26, 19), (24, 23)], GOLD)


@art('stalactite-troll', 'Stalactite Troll', DGREY)
def _(p):
    for x, h in ((3, 16), (11, 9), (36, 9), (44, 17)): p.poly([(x - 4, 0), (x + 4, 0), (x, h)], GREY); p.poly([(x - 4, 47), (x + 4, 47), (x, 47 - h // 2)], GREY)
    p.ell((8, 29, 39, 54), OLIVE); p.b.poly([(11, 20), (22, 14), (17, 27), (11, 28)], OLIVE); p.ell((9, 9, 38, 38), OLIVE)
    for x, h in ((14, 8), (19, 2), (24, 6), (29, 1), (34, 8)): p.poly([(x - 3, 13), (x + 3, 13), (x, h)], LGREY)
    p.eyes(M, 20, 5.5, 3, YEL); p.ell((20, 22, 27, 29), LGRN); p.rect((16, 32, 31, 33), INK); p.poly([(17, 32), (20, 32), (18, 27)], WHT); p.poly([(27, 32), (30, 32), (29, 27)], WHT)


@art('terracotta-horse', 'Terracotta Horse', TEAL)
def _(p):
    p.rect((0, 42, 47, 47), DBRN); p.ell((12, 20, 41, 36), RUST); p.poly([(13, 29), (9, 12), (17, 6), (24, 23)], RUST); p.poly([(15, 6), (2, 15), (3, 20), (16, 17)], RUST); p.poly([(13, 8), (15, 1), (18, 8)], RUST); p.line([(18, 6), (24, 20)], DBRN, 3)
    for x in (15, 21, 32, 37): p.rect((x, 32, x + 3, 42), RUST)
    p.line([(40, 24), (45, 34)], DBRN, 3); p.rect((22, 19, 33, 27), CREAM); p.rect((22, 22, 33, 24), ORG); p.eyes(11, 11, 0, 2); p.line([(28, 28), (30, 31), (28, 34)], DBRN); p.line([(14, 20), (17, 23), (15, 27)], DBRN); p.rect((3, 16, 4, 17), DBRN)


@art('diamondback-snake', 'Diamond-Backed Snake', RUST)
def _(p):
    path = [(6, 41), (20, 42), (38, 40), (39, 29), (22, 29), (9, 26), (11, 15), (24, 13)]; thick(p, path, TAN, 9)
    for x, y in ((11, 42), (21, 42), (31, 41), (40, 35), (33, 29), (22, 29), (11, 27), (10, 18)): p.poly([(x - 3, y), (x, y - 3), (x + 3, y), (x, y + 3)], LBLUE); p.rect((x, y, x, y), BLUE)
    p.ell((18, 4, 40, 20), TAN); p.eyes(29, 10, 5, 3, YEL); p.line([(38, 14), (45, 14)], DRED); p.rect((28, 17, 37, 17), DBRN); p.rect((1, 38, 4, 43), CREAM); p.rect((-1, 39, 1, 42), DBRN)


@art('fossil-fish-ghost', 'Fossil Fish Ghost', BRN)
def _(p):
    p.b.rect((0, 0, 24, 3), DBRN); p.rect((0, 44, 47, 47), DBRN); p.ell((3, 10, 45, 40), TAN); p.ell((5, 14, 20, 34), CREAM); p.line([(18, 24), (38, 24)], CREAM, 2); p.poly([(36, 24), (44, 14), (42, 24), (44, 34)], CREAM)
    for x, h in ((22, 9), (26, 8), (30, 6), (34, 4)): p.line([(x, 24 - h), (x + 2, 24), (x, 24 + h)], CREAM)
    p.circle(12, 21, 4, TEAL); p.circle(11, 21, 1, WHT)
    for y in (27, 29): p.rect((5, y, 12, y), DBRN)
    p.rect((7, 27, 7, 29), DBRN); p.rect((10, 27, 10, 29), DBRN)


# ---- plants ----
@art('leaf-antlered-deer', 'Leaf-Antlered Deer', YEL)
def _(p):
    p.b.line([(4, 15), (10, 8), (12, 2)], DBRN, 2); p.b.line([(10, 8), (18, 7)], DBRN, 2)
    for x, y in ((12, 2), (18, 5), (8, 6), (20, 10), (15, 10)): p.b.ell((x - 3, y - 2, x + 2, y + 2), GRN)
    p.b.poly([(8, 20), (20, 18), (17, 25), (8, 25)], BRN); p.poly([(14, 16), (33, 16), (34, 28), (28, 41), (19, 41), (13, 28)], BRN); p.ell((17, 28, 30, 42), CREAM); p.ell((20, 31, 27, 36), INK); p.poly([(10, 47), (15, 39), (32, 39), (37, 47)], BRN); p.ell((18, 29, 29, 42), CREAM); p.ell((20, 31, 27, 36), INK); p.eyes(M, 25, 6.5, 3); p.spots(((20, 18), (26, 18), (23, 21)), CREAM)


@art('thorn-vine-serpent', 'Thorn-Vine Serpent', CREAM)
def _(p):
    path = [(6, 45), (14, 38), (34, 39), (40, 31), (30, 25), (14, 27), (8, 18), (16, 11), (26, 12)]; thick(p, path, DGRN, 5)
    for x, y, dx, dy in ((16, 35, -2, -5), (27, 42, 2, 4), (43, 31, 5, 0), (28, 22, 1, -5), (20, 30, -1, 4), (5, 19, -5, 0), (12, 9, -2, -5), (36, 41, 3, 3)): spike(p, x, y, dx, dy, 3, RUST)
    for x, y in ((22, 20), (36, 23), (8, 31), (42, 43)): p.ell((x - 3, y - 2, x + 4, y + 2), GRN)
    p.ell((20, 3, 41, 20), DGRN); p.eyes(31, 9, 5, 3, YEL); p.line([(24, 15), (38, 15)], INK); p.poly([(26, 15), (29, 15), (27, 18)], WHT); p.poly([(34, 15), (37, 15), (35, 18)], WHT); p.daisy(44, 7, PINK, YEL)


@art('petal-fairy', 'Petal Fairy', NAVY)
def _(p):
    stars(p, ((4, 5), (42, 8), (6, 40), (43, 37))); p.b.ell((4, 16, 20, 30), LBLUE); p.b.ell((4, 27, 15, 38), LBLUE)
    for x in (13, 18, 23, 28): p.ell((x, 25, x + 7, 42), DPINK if x % 2 else PINK)
    p.b.rect((2, 41, 3, 46), CREAM); p.circle(M, 17, 9, CREAM)
    for a in range(180, 361, 30): p.circle(23.5 + 10 * math.cos(math.radians(a)), 15 + 9 * math.sin(math.radians(a)), 4, PINK)
    p.circle(M, 6, 2, YEL); p.ell((16, 12, 31, 26), CREAM); p.eyes(M, 18, 3.5, 2); p.smile(M, 22, 2)


@art('bamboo-panda', 'Bamboo Panda', LGRN)
def _(p):
    for x in (2, 41): p.rect((x, 0, x + 4, 47), GRN); [p.rect((x, y, x + 4, y), DGRN) for y in (9, 21, 33, 45)]
    p.b.ell((8, 3, 18, 13), INK); p.ell((8, 6, 39, 34), WHT); p.ell((10, 30, 37, 52), INK); p.b.ell((3, 15, 11, 25), INK); p.eyes(M, 20, 6.5, 2); p.ell((21, 24, 26, 28), INK); p.smile(M, 29, 3); p.line([(12, 41), (36, 33)], GRN, 3); p.line([(20, 38), (21, 35)], DGRN, 1); p.b.ell((6, 34, 14, 42), INK); p.ell((34, 27, 42, 32), DGRN)


@art('toadstool-ogre', 'Toadstool Ogre', DGRN)
def _(p):
    p.rect((0, 42, 47, 47), OLIVE); p.rrect((12, 20, 35, 45), 5, CREAM); p.ell((3, 2, 44, 36), RED); p.rect((3, 24, 44, 36), DGRN); p.rrect((12, 23, 35, 45), 4, CREAM); p.rect((5, 20, 42, 24), RED)
    for x, y, r in ((13, 12, 3), (24, 7, 4), (35, 13, 3), (8, 20, 2), (28, 17, 3), (39, 21, 2)): p.circle(x, y, r, WHT)
    p.eyes(M, 29, 5.5, 3, YEL); p.rect((15, 25, 21, 26), INK); p.rect((26, 25, 32, 26), INK); p.rect((16, 37, 31, 38), INK); p.poly([(17, 37), (20, 37), (18, 33)], WHT); p.poly([(27, 37), (30, 37), (29, 33)], WHT); p.b.ell((12, 30, 18, 42), CREAM)


@art('oak-guardian', 'Oak Guardian', SKY)
def _(p):
    p.rect((0, 42, 47, 47), GRN); p.poly([(14, 46), (17, 22), (30, 22), (33, 46)], BRN); p.b.line([(7, 30), (17, 24), (19, 34)], BRN, 3); p.poly([(14, 46), (8, 47), (16, 40)], BRN); p.poly([(33, 46), (39, 47), (31, 40)], BRN)
    for x, y, r in ((12, 14, 9), (24, 9, 9), (35, 14, 9), (18, 18, 7), (30, 18, 7)): p.circle(x, y, r, DGRN)
    for x, y in ((10, 10), (25, 5), (37, 12), (17, 17), (30, 17)): p.ell((x - 3, y - 1, x + 3, y + 2), LGRN)
    p.eyes(M, 28, 3.5, 3, YEL); p.ell((20, 34, 27, 40), INK); p.rect((8, 20, 10, 22), GOLD); p.rect((37, 21, 39, 23), GOLD)


@art('cactus-owl', 'Cactus Owl', ORG)
def _(p):
    p.rect((0, 41, 47, 47), GOLD); p.rrect((11, 6, 36, 44), 10, GRN); p.b.poly([(4, 9), (12, 1), (12, 14)], GRN); p.rrect((2, 22, 8, 34), 3, GRN); p.rect((6, 30, 12, 34), GRN); p.rrect((39, 18, 45, 30), 3, GRN); p.rect((35, 26, 41, 30), GRN)
    for x, y in ((14, 28), (19, 33), (24, 29), (29, 34), (33, 28), (16, 38), (25, 39), (32, 40), (4, 26), (42, 22)): p.rect((x, y, x, y + 1), CREAM)
    p.eyes(M, 16, 6, 5, YEL); p.poly([(21, 20), (26, 20), (24, 25)], DBRN); p.daisy(24, 4, DPINK, YEL)


@art('lotus-koi', 'Lotus Koi', DGRN)
def _(p):
    p.ell((1, 30, 17, 42), GRN); p.ell((32, 3, 46, 14), GRN); p.poly([(33, 27), (45, 20), (41, 30), (46, 41), (33, 34)], ORG); p.ell((8, 18, 38, 40), WHT); p.poly([(20, 20), (29, 12), (30, 21)], ORG); p.ell((11, 19, 22, 28), ORG); p.ell((26, 24, 36, 36), ORG); p.poly([(20, 36), (28, 45), (28, 36)], LPINK); p.eyes(14, 27, 0, 3); p.line([(8, 32), (12, 34)], RED)
    for x in (9, 14, 19): p.ell((x - 4, 3, x + 4, 15), PINK)
    p.ell((9, 7, 19, 16), LPINK); p.rect((12, 12, 16, 13), YEL); p.line([(8, 33), (3, 36)], ORG)


@art('fern-raptor', 'Fern Raptor', CREAM)
def _(p):
    p.rect((0, 42, 47, 47), BRN); p.line([(28, 27), (38, 24), (46, 15)], GRN, 5); p.ell((15, 18, 36, 34), GRN); p.line([(18, 24), (14, 12)], GRN, 7); p.ell((2, 4, 21, 15), GRN); p.poly([(3, 11), (14, 12), (13, 18), (4, 15)], GRN)
    p.line([(25, 31), (21, 37), (24, 43)], GRN, 4); p.line([(31, 31), (30, 38), (33, 43)], DGRN, 4); p.line([(15, 27), (9, 30)], DGRN, 2)
    for x, y in ((18, 4), (20, 9), (21, 15), (25, 18), (31, 19), (38, 22)): p.line([(x, y), (x + 6, y - 6)], DGRN, 2); p.line([(x + 2, y - 2), (x + 6, y - 1)], LGRN, 1)
    p.eyes(12, 8, 0, 3, YEL)
    for x in (5, 8, 11): p.rect((x, 13, x, 14), WHT)


@art('pinecone-pangolin', 'Pinecone Pangolin', LGRN)
def _(p):
    p.rect((0, 41, 47, 47), DGRN); p.ell((10, 11, 41, 42), BRN); p.line([(38, 33), (45, 40)], BRN, 6)
    for y in range(13, 41, 5):
        for x in range(12 + (y // 5) % 2 * 3, 42, 6):
            if ((x - 25.5) / 15) ** 2 + ((y - 26) / 15) ** 2 < .95: p.poly([(x - 3, y - 1), (x + 3, y - 1), (x, y + 4)], TAN if y % 2 else ORG)
    p.poly([(14, 24), (1, 31), (2, 35), (16, 36)], CREAM); p.rect((0, 31, 2, 34), INK); p.eyes(11, 29, 0, 2); p.line([(18, 38), (16, 44)], CREAM, 3); p.line([(31, 39), (32, 44)], CREAM, 3)


@art('autumn-leaf-squirrel', 'Autumn Leaf Squirrel', CREAM)
def _(p):
    p.rect((0, 42, 47, 47), GOLD); p.poly([(28, 42), (26, 32), (20, 30), (27, 25), (22, 14), (31, 17), (34, 3), (39, 16), (47, 12), (44, 24), (47, 30), (40, 33), (38, 42)], RED); p.line([(32, 41), (35, 9)], DRED); p.line([(33, 30), (43, 27)], DRED); p.line([(33, 24), (27, 20)], DRED)
    p.ell((9, 24, 29, 45), RUST); p.ell((12, 28, 22, 43), TAN); p.ell((5, 10, 25, 28), RUST); p.poly([(8, 13), (8, 4), (14, 11)], RUST); p.poly([(17, 11), (23, 4), (22, 14)], RUST); p.eyes(14, 18, 4, 3); p.rect((13, 22, 15, 23), DBRN); p.ell((7, 30, 15, 38), DBRN); p.rect((6, 29, 16, 31), OLIVE)


@art('flytrap-dragon', 'Flytrap Dragon', SKY)
def _(p):
    p.rect((0, 41, 47, 47), BRN); p.line([(24, 45), (28, 36), (22, 29)], GRN, 5); p.ell((6, 37, 24, 44), GRN); p.ell((26, 36, 45, 43), GRN); p.chord((4, 3, 42, 35), 180, 360, GRN); p.chord((4, 9, 42, 35), 0, 180, GRN); p.chord((8, 9, 40, 31), 180, 360, DPINK); p.chord((8, 15, 40, 31), 0, 180, CORAL)
    for x in range(8, 40, 5): p.poly([(x, 16), (x + 3, 16), (x + 1, 20)], WHT); p.poly([(x + 2, 26), (x + 5, 26), (x + 4, 21)], WHT)
    p.eyes(M, 7, 8.5, 4, YEL); p.poly([(6, 9), (1, 1), (11, 5)], LGRN); p.poly([(40, 9), (45, 1), (35, 5)], LGRN); p.circle(37, 31, 1, INK)


@art('pumpkin-vine-golem', 'Pumpkin Vine Golem', DPURP)
def _(p):
    p.circle(40, 7, 5, CREAM); p.rect((0, 42, 47, 47), DGRN); p.b.line([(8, 27), (17, 23), (20, 34)], GRN, 4); p.b.line([(5, 38), (8, 46)], GRN, 5); p.ell((13, 23, 34, 42), RUST); p.ell((7, 3, 40, 27), ORG); p.ell((16, 3, 31, 27), GOLD); p.rect((22, 0, 26, 5), GRN); p.line([(26, 2), (33, 0)], GRN)
    p.b.poly([(4, 14), (12, 14), (8, 8)], INK); p.poly([(13, 18), (34, 18), (29, 24), (18, 24)], INK); p.rect((18, 18, 20, 20), GOLD); p.rect((26, 18, 28, 20), GOLD); p.rect((22, 22, 24, 24), GOLD); p.b.ell((17, 32, 23, 38), ORG)


@art('moss-sloth', 'Moss Sloth', LBLUE)
def _(p):
    p.rect((0, 5, 47, 9), DBRN); p.line([(12, 7), (12, 26)], BRN, 6); p.line([(36, 7), (36, 26)], BRN, 6); p.ell((8, 15, 40, 45), BRN); p.ell((12, 13, 35, 34), TAN); p.b.poly([(4, 23), (10, 21), (10, 25), (4, 26)], DBRN); p.b.rect((6, 23, 7, 24), WHT); p.ell((21, 25, 26, 29), INK); p.smile(M, 30, 4)
    for x, y in ((13, 38), (22, 42), (31, 39), (11, 28), (36, 30), (20, 12), (29, 13)): p.ell((x - 4, y - 2, x + 4, y + 2), GRN)
    for x in (9, 12, 15, 33, 36, 39): p.rect((x, 4, x, 7), CREAM)
    p.ell((40, 2, 47, 6), GRN)


@art('cherry-blossom-crane', 'Cherry Blossom Crane', LBLUE)
def _(p):
    p.circle(37, 12, 8, CORAL); p.rect((0, 42, 47, 47), TEAL); p.ell((14, 19, 38, 34), WHT); p.poly([(30, 22), (46, 32), (36, 36), (27, 33)], INK); p.line([(18, 25), (11, 17), (14, 8)], WHT, 4); p.circle(14, 7, 4, WHT); p.rect((12, 3, 16, 5), RED); p.poly([(11, 7), (1, 10), (11, 10)], DGREY); p.rect((13, 6, 14, 7), INK); p.line([(23, 33), (22, 45)], DGREY, 2); p.line([(28, 33), (29, 38), (24, 38)], DGREY, 2)
    p.line([(0, 31), (10, 36), (14, 44)], DBRN, 2)
    for x, y in ((3, 30), (9, 37), (13, 42), (24, 25), (30, 27), (42, 22), (4, 20)): p.daisy(x, y, PINK, DPINK)


# ---- light, shadow, stars and metal ----
@art('moonlight-moth', 'Moonlight Moth', NAVY)
def _(p):
    p.circle(M, 13, 12, CREAM); p.circle(28, 9, 2, TAN); p.circle(18, 7, 1, TAN); stars(p, ((3, 4), (44, 6), (4, 44), (42, 45)))
    p.b.poly([(3, 18), (22, 10), (22, 24), (14, 31), (4, 30)], LPURP); p.b.poly([(4, 29), (15, 30), (17, 41), (9, 46), (4, 37)], PURP); p.b.ell((11, 16, 18, 23), DPURP); p.b.ell((13, 18, 16, 21), YEL); p.b.ell((9, 33, 14, 38), LPURP)
    p.ell((18, 17, 29, 42), WHT); p.b.line([(2, 17), (7, 8)], WHT, 2); p.eyes(M, 23, 3.5, 2); p.rect((19, 31, 28, 32), LPURP); p.rect((19, 36, 28, 37), LPURP)


@art('shadow-panther', 'Shadow Panther', PURP)
def _(p):
    p.poly([(0, 47), (0, 30), (12, 36), (24, 30), (36, 36), (47, 30), (47, 47)], DPURP); p.b.poly([(5, 14), (14, 3), (18, 20)], INK); p.b.poly([(9, 13), (13, 8), (14, 16)], LPURP); p.ell((6, 8, 41, 42), INK); p.ell((14, 25, 33, 41), DGREY)
    p.b.poly([(4, 23), (13, 17), (14, 23), (8, 26)], YEL); p.b.rect((8, 19, 9, 25), INK); p.poly([(20, 27), (27, 27), (24, 31)], PINK); p.smile(M, 34, 4, INK)
    for y in (31, 35): p.b.line([(8, y), (18, y - 1)], LPURP)


@art('comet-hare', 'Comet Hare', INK)
def _(p):
    stars(p, ((5, 6), (16, 3), (44, 42), (7, 42), (30, 45)))
    for dy, c in ((0, BLUE), (3, SKY), (6, WHT)): p.poly([(14 - dy // 2, 16 + dy), (47, 1 + dy), (47, 17 - dy), (22, 38 - dy)], c)
    p.ell((4, 15, 29, 39), WHT); p.poly([(12, 17), (18, 1), (22, 4), (19, 18)], WHT); p.poly([(19, 18), (30, 5), (33, 9), (25, 21)], WHT); p.line([(16, 15), (19, 5)], PINK, 2); p.line([(23, 17), (30, 9)], PINK, 2)
    p.eyes(14, 25, 4.5, 3, WHT, BLUE); p.poly([(12, 30), (16, 30), (14, 32)], DPINK); p.smile(14, 33, 2); p.ell((6, 35, 13, 41), WHT); p.ell((17, 35, 25, 41), WHT)


@art('prism-chameleon', 'Prism Chameleon', CREAM)
def _(p):
    p.line([(0, 41), (47, 37)], BRN, 4)
    for y in range(14, 38):
        w = int(13.5 * (1 - ((y - 25.5) / 12) ** 2) ** .5)
        for x in range(26 - w, 26 + w): p.dot(x, y, (RED, ORG, YEL, GRN, BLUE, PURP)[min(5, (x - 12) * 6 // 27)])
    p.ell((3, 10, 21, 30), RED); p.poly([(12, 11), (23, 5), (21, 19)], DRED); p.circle(11, 18, 5, YEL); p.circle(10, 18, 2, INK); p.line([(3, 25), (12, 26)], DRED); p.line([(18, 33), (16, 40)], ORG, 3); p.line([(31, 34), (32, 38)], BLUE, 3)
    p.arc((33, 24, 46, 38), 200, 90, PURP, 3); p.circle(40, 31, 2, PURP)


@art('nebula-whale', 'Nebula Whale', INK)
def _(p):
    stars(p, ((4, 5), (14, 2), (43, 4), (3, 43), (30, 45), (45, 40), (24, 6))); p.ell((3, 13, 38, 40), DPURP); p.poly([(32, 28), (40, 22), (38, 12), (46, 18), (47, 26), (42, 32), (34, 36)], DPURP); p.chord((3, 13, 38, 40), 20, 160, LPURP)
    p.ell((14, 16, 30, 25), PURP); p.ell((20, 18, 33, 28), DPINK); p.spots(((17, 20), (26, 22), (31, 26), (24, 17)), WHT, 1, 1); p.eyes(10, 27, 0, 3); p.poly([(18, 32), (28, 34), (20, 42)], PURP); p.line([(16, 12), (16, 7), (11, 4)], SKY, 2); p.line([(16, 7), (21, 4)], SKY, 2)


@art('void-squid', 'Void Squid', DPINK)
def _(p):
    p.poly([(24, -1), (38, 15), (33, 28), (14, 28), (9, 15)], INK); p.b.poly([(10, 4), (21, 15), (12, 16)], DPURP); p.ell((11, 14, 36, 33), INK)
    for x0, x1, x2 in ((13, 4, 7), (17, 12, 15), (22, 21, 18), (26, 27, 30), (30, 35, 32), (34, 43, 40)): p.line([(x0, 29), (x1, 38), (x2, 46)], INK, 3); p.rect((x1 - 1, 37, x1, 38), PURP)
    p.eyes(M, 22, 6, 4, LGRN, WHT); p.spots(((23, 5), (19, 10), (28, 11), (24, 14)), LPURP, 2, 2)


@art('bronze-gorilla', 'Bronze Gorilla', TEAL)
def _(p):
    p.rect((0, 42, 47, 47), DGRN); p.b.ell((6, 16, 22, 46), RUST); p.ell((9, 14, 38, 46), RUST); p.ell((14, 21, 33, 39), ORG); p.ell((12, 1, 35, 24), RUST); p.b.ell((9, 9, 14, 15), ORG); p.ell((15, 8, 32, 25), ORG); p.rect((14, 9, 33, 10), DBRN); p.eyes(M, 13, 4.5, 2, CREAM)
    p.rect((21, 17, 22, 18), DBRN); p.rect((25, 17, 26, 18), DBRN); p.rect((18, 21, 29, 21), DBRN); p.b.ell((11, 38, 21, 46), DBRN)
    for x, y in ((9, 26), (37, 26), (23, 24), (23, 35)): p.rect((x, y, x + 1, y + 1), GOLD)


@art('gear-snail', 'Gear-Shelled Snail', LPURP)
def _(p):
    p.rect((0, 41, 47, 47), DGREY); p.rrect((3, 34, 44, 41), 3, LGREY)
    for k in range(8): a = k * math.pi / 4 + .2; x, y = 28 + 15 * math.cos(a), 21 + 15 * math.sin(a); p.line([(28, 21), (x, y)], DGOLD, 6)
    p.circle(28, 21, 13, GOLD); p.circle(28, 21, 8, DGOLD); p.circle(28, 21, 5, GOLD); p.circle(28, 21, 2, INK); p.line([(8, 37), (7, 24)], LGREY, 6); p.circle(7, 24, 5, LGREY); p.line([(5, 21), (4, 13)], DGREY, 1); p.line([(9, 21), (11, 13)], DGREY, 1); p.eyes(7, 12, 4, 3); p.smile(7, 26, 2)


@art('mercury-slime', 'Mercury Slime', RUST)
def _(p):
    p.poly([(0, 41), (47, 41), (47, 47), (0, 47)], DBRN); p.poly([(3, 43), (7, 30), (13, 24), (16, 12), (24, 7), (31, 13), (34, 24), (41, 31), (44, 43)], LGREY); p.ell((1, 37, 46, 46), LGREY); p.ell((13, 7, 34, 30), LGREY); p.poly([(34, 24), (41, 31), (44, 43), (33, 44)], GREY); p.rrect((17, 11, 20, 19), 1, WHT); p.rect((9, 32, 12, 36), WHT)
    p.eyes(25, 24, 5.5, 4); p.smile(25, 33, 5); p.circle(39, 15, 3, LGREY); p.circle(8, 13, 2, LGREY); p.circle(42, 6, 2, LGREY)


if __name__ == '__main__': run('elm-', sys.argv[1] if len(sys.argv) > 1 else 'LevelSources/element-monsters')

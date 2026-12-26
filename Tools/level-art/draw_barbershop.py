"""Draws the Barbershop theme's levels (LevelSources/barbershop), one pixel per cube.

Twenty-four things of the barber's and the hairdresser's, each on a 48 x 48 board: the barber chair, the clipper and its
guards, shaving foam in its bowl, the razor strop, the hot towel, the cape and the neck strip, the wash basin, dye, foils and
the hood dryer, threading and waxing, the flame for the ears, a braid, a bun and the poster of haircuts on the wall.

All of them are this project's own drawings, made from simple shapes only (no outside artwork, no brand, logo or
character). The people are nobody in particular. The levels are played by measured difficulty, not in this order.

Colours too close together merge into one when a picture is made into a level, so the script stops if any two colours
of a picture are nearer than MIN_DISTANCE (RGB). The drawing tools are the Mother's Day theme's.

    python3 Tools/level-art/draw_barbershop.py LevelSources/barbershop

Needs Pillow.
"""
import math, os, sys

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from draw_mothers_day import Pic, CREAM, close_pairs
from draw_birthday import (RED, DRED, PINK, GOLD, YEL, GRN, DGRN, LGRN, BRN, TAN, SKY, BLUE, NAVY, LBLUE, PURP, LPURP, TEAL,
                           GREY, DGREY, LGREY, INK, WHT, ORG)

NAMES = {'barber-chair': 'Barber Chair', 'hair-clipper': 'Hair Clipper', 'shaving-foam': 'Shaving Foam', 'hair-dye-bowl': 'Hair Dye Bowl',
         'barber-cape': 'Barber Cape', 'shampoo-chair': 'Shampoo Chair', 'hot-towel': 'Hot Towel', 'neck-duster': 'Neck Duster',
         'cut-hair': 'Lock of Cut Hair', 'beard-trim': 'Beard Trim', 'ear-hair-flame': 'Ear Hair Flame', 'threading': 'Threading',
         'waxing': 'Waxing', 'highlight-foils': 'Highlight Foils', 'hood-dryer': 'Hood Dryer', 'hairstyle-poster': 'Hairstyle Poster',
         'beard-oil': 'Beard Oil', 'shaving-bowl': 'Shaving Bowl', 'razor-strop': 'Razor Strop', 'kids-barber-seat': 'Kids Barber Seat',
         'neck-strip': 'Neck Strip', 'braid': 'Braid', 'hair-bun': 'Hair Bun', 'clipper-guards': 'Clipper Guards'}
ORDER = list(NAMES)


def pole(p, x, y0, y1):                                                    # a barber's pole, seven wide
    p.rect((x, y0, x + 6, y1), WHT)
    for y in range(y0, y1 + 1):
        for k in range(7):
            t = (y + k) % 12
            if t < 3: p.dot(x + k, y, RED)
            elif 6 <= t < 9: p.dot(x + k, y, BLUE)
    p.rect((x - 1, y0 - 2, x + 7, y0), GOLD); p.rect((x - 1, y1, x + 7, y1 + 2), GOLD)


def comb(p, x, y, w, h, c, step=3):                                        # its back above, its teeth below
    p.rect((x, y, x + w, y + 2), c); [p.rect((k, y, k + step // 2, y + h), c) for k in range(x, x + w + 1, step)]


def barber_chair(p):
    p.rect((0, 38, 47, 47), WHT); [p.rect((x, y, x + 5, y + 4), INK) for y in (38, 43) for x in range(0 if y == 38 else 6, 48, 12)]
    p.rect((0, 0, 47, 3), TEAL); pole(p, 2, 6, 30)
    p.rrect((19, 3, 31, 9), 2, RED); p.rect((23, 9, 27, 12), GREY); p.rrect((16, 11, 34, 28), 3, RED); p.rect((19, 14, 31, 25), DRED); [p.rect((x, y, x + 1, y + 1), GOLD) for x in (21, 28) for y in (16, 22)]
    p.rrect((11, 26, 39, 32), 2, RED); p.rect((9, 19, 14, 22), WHT); p.rect((36, 19, 41, 22), WHT); p.rect((10, 22, 12, 30), GREY); p.rect((38, 22, 40, 30), GREY)
    p.rect((22, 32, 28, 41), GREY); p.ell((13, 40, 37, 46), GREY); p.rect((14, 34, 36, 35), GOLD)
    p.rrect((41, 5, 47, 17), 1, GOLD); p.rect((42, 7, 47, 15), LBLUE)      # the mirror


def hair_clipper(p):
    p.poly([(0, 0), (14, 0), (0, 14)], YEL); p.poly([(47, 47), (30, 47), (47, 30)], PURP)
    p.rrect((15, 12, 32, 42), 4, INK); p.rect((15, 14, 17, 38), RED); p.rect((30, 14, 32, 38), RED); p.rrect((21, 20, 26, 29), 2, RED); p.rect((23, 21, 24, 24), WHT); p.rect((20, 33, 27, 34), GOLD); p.rect((20, 36, 27, 37), GOLD)
    p.rect((14, 9, 33, 13), GREY); p.rect((13, 6, 34, 9), LGREY); [p.rect((x, 2, x + 1, 6), LGREY) for x in range(13, 35, 3)]
    p.line([(23, 42), (23, 45), (14, 46), (6, 41), (0, 43)], INK, 3)       # its cord
    for x, y in ((6, 20), (9, 28), (40, 10), (38, 22), (43, 27), (5, 34), (40, 4)): p.arc((x - 3, y - 3, x + 3, y + 3), 180, 330, BRN, 2)


def shaving_foam(p):
    p.rect((0, 37, 47, 47), RED); p.rect((0, 37, 47, 38), WHT)
    p.rrect((4, 14, 18, 44), 2, BLUE); p.rect((4, 20, 18, 23), WHT); p.rect((4, 32, 18, 35), RED); p.rect((6, 10, 16, 14), GREY); p.rrect((8, 5, 14, 10), 1, RED); p.rect((14, 6, 18, 8), RED); p.rect((9, 25, 13, 29), YEL)
    p.line([(18, 7), (24, 9)], WHT, 3)
    p.rrect((20, 32, 40, 36), 2, TAN); p.rrect((22, 35, 47, 43), 3, TAN); p.rect((38, 33, 47, 43), TAN); p.line([(23, 37), (31, 37)], ORG, 1); p.line([(24, 40), (31, 40)], ORG, 1); p.rect((43, 31, 47, 45), YEL)   # a hand full of foam
    for x, y, r in ((26, 29, 4), (32, 26, 6), (38, 29, 4), (30, 20, 5), (36, 21, 4), (33, 15, 3)): p.circle(x, y, r, WHT)
    p.arc((27, 19, 38, 29), 20, 130, LBLUE, 2); p.arc((28, 11, 36, 19), 20, 130, LBLUE, 2)
    p.rrect((41, 1, 47, 9), 1, GOLD); p.poly([(0, 0), (6, 0), (0, 6)], GOLD)


def hair_dye_bowl(p):
    p.rect((0, 39, 47, 47), GREY); p.rect((0, 39, 47, 40), WHT)
    p.poly([(4, 22), (39, 22), (33, 42), (10, 42)], INK); p.ell((3, 16, 40, 28), INK); p.ell((6, 18, 37, 26), PURP); p.ell((11, 19, 24, 23), PINK); p.rect((10, 33, 32, 35), GOLD)
    p.line([(26, 21), (41, 3)], WHT, 4); p.line([(26, 21), (30, 16)], INK, 5); p.line([(23, 24), (27, 19)], PURP, 5)   # the tint brush
    p.rrect((0, 2, 12, 9), 2, PINK); p.rect((0, 9, 12, 11), WHT); p.rect((3, 11, 9, 13), WHT)
    for x, y in ((18, 5), (20, 11), (44, 16), (44, 27)): p.circle(x, y, 2, PURP)
    p.rrect((38, 32, 46, 45), 1, ORG); p.rect((40, 28, 44, 32), WHT); p.rect((38, 37, 46, 40), YEL)


def barber_cape(p):
    p.rect((0, 40, 47, 47), GREY); pole(p, 1, 4, 32); p.rect((39, 0, 47, 24), GOLD); p.rect((41, 2, 47, 22), LBLUE)
    p.poly([(16, 21), (31, 21), (44, 34), (47, 47), (0, 47), (4, 34)], INK)
    for a, b in (((19, 22), (8, 47)), ((22, 22), (18, 47)), ((26, 22), (29, 47)), ((29, 22), (40, 47))): p.line([a, b], WHT, 2)
    p.circle(23, 11, 8, CREAM); p.rect((20, 17, 27, 21), CREAM); p.rect((16, 20, 31, 22), RED); p.chord((14, 0, 33, 18), 180, 360, BRN); p.rect((14, 8, 16, 12), BRN); p.rect((31, 8, 33, 12), BRN)
    p.rect((19, 11, 20, 12), INK); p.rect((27, 11, 28, 12), INK); p.rect((21, 15, 26, 15), RED)
    for x, y in ((12, 36), (24, 33), (34, 38), (22, 43), (38, 44), (6, 43)): p.rect((x, y, x + 2, y), BRN)


def shampoo_chair(p):
    p.rect((0, 40, 47, 47), TEAL); [p.rect((x, 0, x, 39), WHT) for x in range(7, 48, 8)]; [p.rect((0, y, 47, y), WHT) for y in range(7, 40, 8)]
    p.poly([(26, 18), (47, 18), (45, 30), (30, 30)], WHT); p.rect((24, 16, 47, 19), GREY); p.rect((36, 30, 42, 42), GREY); p.arc((36, 5, 46, 17), 180, 360, DGREY, 3); p.rect((35, 10, 38, 14), DGREY); p.rect((36, 14, 37, 17), SKY)   # the basin
    p.rrect((3, 28, 22, 33), 2, INK); p.poly([(18, 32), (23, 15), (28, 16), (24, 33)], INK); p.rect((10, 33, 14, 42), GREY); p.rect((5, 41, 19, 43), GREY)
    p.line([(22, 22), (9, 27)], PURP, 7); p.line([(9, 27), (2, 38)], NAVY, 5); p.rect((0, 37, 5, 40), RED); p.circle(29, 13, 5, CREAM); p.rect((25, 15, 27, 19), CREAM); p.circle(33, 14, 4, BRN); p.rect((27, 10, 27, 12), INK); p.rect((24, 14, 24, 15), RED)
    for x, y, r in ((31, 9, 3), (35, 10, 2), (36, 16, 2), (29, 6, 2), (40, 2, 1), (24, 4, 2), (18, 9, 1)): p.circle(x, y, r, PINK)


def hot_towel(p):
    p.rect((0, 38, 47, 47), BRN); p.rect((0, 38, 47, 39), GOLD)
    p.ell((1, 32, 46, 46), GREY); p.ell((4, 33, 43, 43), INK)
    for x, y, c, d in ((4, 27, WHT, LBLUE), (24, 27, WHT, LBLUE), (14, 17, RED, DRED)):
        p.rrect((x, y, x + 19, y + 11), 4, c); p.circle(x + 5, y + 5, 5, c); p.circle(x + 5, y + 5, 3, d); p.circle(x + 5, y + 5, 1, c); p.rect((x + 14, y, x + 15, y + 11), d)
    for x in (10, 23, 36): p.line([(x, 14), (x + 3, 10), (x, 6), (x + 3, 1)], WHT, 2)   # steam
    p.rect((0, 0, 3, 14), ORG); p.rect((44, 0, 47, 14), ORG)
    p.circle(42, 24, 3, GRN); p.circle(5, 23, 2, GRN)


def neck_duster(p):
    p.poly([(0, 47), (0, 34), (20, 40), (47, 33), (47, 47)], INK); p.line([(4, 38), (6, 47)], WHT, 2); p.line([(40, 38), (38, 47)], WHT, 2)
    p.poly([(20, 24), (27, 24), (40, 42), (32, 46), (15, 46), (7, 42)], CREAM); [p.line([(23 + (x - 23) // 3, 26), (x, 43)], ORG, 1) for x in (12, 18, 24, 30, 36)]
    p.rrect((18, 18, 29, 25), 1, GOLD); p.rrect((20, 3, 27, 18), 3, RED); p.rect((22, 5, 23, 14), PINK); p.circle(23, 3, 3, RED); p.rect((18, 21, 29, 22), DRED)
    for x, y in ((5, 26), (41, 27), (3, 32), (44, 33), (10, 20), (37, 19)): p.arc((x - 3, y - 3, x + 3, y + 3), 200, 340, BRN, 2)
    p.rect((0, 0, 10, 12), GOLD); p.rect((0, 0, 8, 10), LBLUE); p.rect((37, 0, 47, 12), GOLD); p.rect((39, 0, 47, 10), LBLUE)


def cut_hair(p):
    [p.rect((x, y, x + 11, y + 11), WHT) for y in range(0, 48, 12) for x in range((y // 12 % 2) * 12, 48, 24)]
    p.poly([(17, 6), (30, 6), (36, 18), (33, 32), (22, 43), (12, 45), (18, 34), (17, 24), (12, 15)], BRN)
    p.line([(20, 9), (22, 22), (20, 34), (15, 42)], ORG, 2); p.line([(26, 9), (30, 20), (27, 30), (20, 40)], ORG, 2); p.line([(29, 9), (33, 19)], GOLD, 1)
    p.rrect((14, 3, 33, 8), 2, RED); p.poly([(14, 5), (6, 0), (6, 11)], RED); p.poly([(33, 5), (41, 0), (41, 11)], RED); p.rect((21, 3, 26, 8), DRED)
    for x, y in ((6, 22), (41, 24), (39, 38), (5, 38), (29, 44), (44, 14)): p.arc((x - 3, y - 3, x + 3, y + 3), 180, 320, BRN, 2)
    p.line([(33, 47), (47, 33)], GREY, 3); p.circle(45, 45, 3, INK)


def beard_trim(p):
    p.rect((0, 41, 47, 47), INK); p.rect((0, 41, 47, 42), GOLD); p.rect((0, 0, 47, 2), GOLD)
    p.rrect((8, 6, 33, 34), 7, TAN); p.rect((14, 34, 27, 42), TAN); p.poly([(8, 21), (12, 21), (15, 26), (26, 26), (29, 21), (33, 21), (33, 33), (26, 42), (15, 42), (8, 33)], BRN); p.chord((7, 2, 34, 24), 180, 360, BRN); p.rect((15, 25, 26, 27), BRN); p.rect((17, 29, 24, 30), RED)
    p.rect((13, 15, 16, 16), INK); p.rect((25, 15, 28, 16), INK); p.rect((14, 18, 15, 19), WHT); p.rect((26, 18, 27, 19), WHT); p.poly([(20, 18), (18, 24), (23, 24)], ORG)
    p.line([(33, 34), (46, 21)], GREY, 3); p.line([(33, 29), (46, 34)], GREY, 3); p.circle(45, 18, 3, RED); p.circle(45, 37, 3, RED); p.rect((38, 30, 39, 31), INK)
    comb(p, 36, 4, 11, 8, WHT)
    for x, y in ((3, 30), (4, 37), (38, 42)): p.rect((x, y, x + 2, y), BRN)


def ear_hair_flame(p):
    p.rect((0, 0, 9, 47), BRN); p.rect((9, 0, 22, 3), BRN); p.poly([(9, 4), (16, 4), (13, 40), (9, 47)], TAN)
    p.ell((8, 6, 28, 28), CREAM); p.ell((9, 18, 21, 40), CREAM); p.arc((11, 9, 25, 26), 170, 60, ORG, 3); p.arc((13, 15, 21, 29), 270, 90, ORG, 2); p.circle(14, 24, 2, DRED)
    for a in ((24, 9, 29, 5), (27, 14, 32, 12), (27, 19, 32, 20), (21, 32, 26, 34)): p.line([a[:2], a[2:]], INK, 1)
    p.line([(37, 27), (47, 41)], GREY, 3); p.circle(36, 25, 3, WHT); p.poly([(36, 6), (30, 17), (31, 24), (36, 27), (41, 24), (42, 16)], RED); p.poly([(36, 12), (33, 19), (34, 24), (38, 24), (39, 18)], ORG); p.poly([(36, 17), (35, 23), (37, 23)], YEL)   # a swab alight, only for a blink
    p.poly([(39, 38), (47, 36), (47, 47), (36, 47)], TAN); p.rect((22, 42, 47, 47), RED); p.rect((22, 42, 47, 43), WHT)


def threading(p):
    p.rrect((8, 14, 39, 47), 9, CREAM); p.chord((4, 0, 43, 34), 180, 360, INK); p.rect((4, 16, 9, 47), INK); p.rect((38, 16, 43, 47), INK)
    p.arc((11, 20, 21, 30), 200, 340, BRN, 2); p.arc((26, 20, 36, 30), 200, 340, BRN, 2); p.rect((13, 28, 19, 29), INK); p.rect((28, 28, 34, 29), INK); p.rect((22, 30, 25, 35), TAN); p.rect((19, 40, 28, 42), RED)
    p.line([(47, 6), (31, 20), (22, 6)], WHT, 2); p.line([(47, 20), (31, 13), (20, 24)], WHT, 2)   # the twisted thread
    p.rrect((40, 1, 47, 9), 2, TAN); p.rrect((41, 16, 47, 25), 2, TAN); p.rrect((15, 1, 24, 7), 2, TAN)
    p.rect((0, 38, 7, 47), PURP); p.rect((0, 36, 7, 38), GOLD); p.rect((0, 45, 7, 47), GOLD); p.rect((0, 0, 3, 20), PURP)


def waxing(p):
    p.rect((0, 38, 47, 47), PINK); p.rect((0, 38, 47, 39), WHT)
    p.rrect((4, 18, 25, 41), 3, WHT); p.rect((4, 30, 25, 33), PURP); p.circle(14, 36, 2, RED); p.ell((3, 14, 26, 23), GREY); p.ell((6, 16, 23, 22), GOLD)   # the pot is warm
    p.line([(15, 19), (24, 2)], TAN, 4); p.line([(14, 20), (17, 15)], GOLD, 5); p.rect((14, 21, 16, 27), GOLD)
    p.poly([(29, 26), (47, 22), (47, 36), (29, 38)], CREAM); p.poly([(31, 13), (44, 8), (46, 22), (31, 27)], LBLUE); p.poly([(33, 19), (44, 15), (45, 22), (33, 26)], GOLD); [p.line([(x, 26 - k), (x + 1, 22 - k)], BRN, 1) for k, x in enumerate((34, 37, 40, 43))]
    p.poly([(29, 27), (33, 26), (33, 37), (29, 38)], ORG)
    for x, y in ((3, 4), (10, 9), (38, 3), (44, 44)): p.circle(x, y, 2, YEL)


def highlight_foils(p):
    p.rect((0, 41, 47, 47), INK); p.circle(23, 24, 20, BRN); p.rect((3, 24, 43, 43), BRN); p.rrect((13, 17, 34, 41), 6, CREAM); p.rect((19, 40, 28, 44), CREAM); p.rect((10, 43, 37, 47), PURP)
    p.rect((17, 26, 19, 27), INK); p.rect((28, 26, 30, 27), INK); p.rect((21, 35, 26, 36), RED); p.rect((15, 31, 17, 32), PINK); p.rect((30, 31, 32, 32), PINK)
    for x, y, h in ((3, 13, 26), (8, 6, 30), (36, 6, 30), (41, 13, 26)): p.rect((x, y, x + 3, y + h), LGREY); p.rect((x, y + 8, x + 3, y + 9), GREY); p.rect((x, y + h - 5, x + 3, y + h), GOLD)
    for x in (14, 21, 28): p.poly([(x, 2), (x + 5, 2), (x + 4, 16), (x + 1, 16)], LGREY); p.rect((x, 6, x + 5, 7), GREY); p.rect((x + 1, 13, x + 4, 16), GOLD)
    p.line([(47, 2), (40, 8)], INK, 3); p.rect((0, 0, 4, 4), PURP); p.rect((43, 0, 47, 3), PURP)


def hood_dryer(p):
    p.rect((0, 40, 47, 47), LPURP); p.rect((41, 6, 44, 42), GREY); p.rect((36, 41, 47, 44), GREY); p.line([(42, 8), (34, 8)], GREY, 3)
    p.poly([(8, 47), (10, 36), (18, 32), (27, 32), (36, 36), (38, 47)], RED); p.rrect((14, 14, 32, 34), 6, CREAM); p.rect((20, 32, 26, 36), CREAM)
    p.rect((17, 25, 19, 26), INK); p.rect((27, 25, 29, 26), INK); p.rect((20, 30, 26, 31), RED)
    p.chord((5, 1, 41, 41), 180, 360, WHT); p.rect((5, 20, 41, 23), PINK); p.rect((17, 3, 29, 5), YEL); p.ell((11, 7, 35, 19), LBLUE)   # the hood
    for x in (12, 18, 24, 30): p.circle(x + 1, 19, 2, BRN); p.dot(x + 1, 19, PINK)
    p.poly([(16, 38), (30, 38), (32, 46), (14, 46)], YEL); p.rect((22, 38, 23, 46), INK); p.rect((17, 41, 20, 43), BLUE); p.rect((26, 41, 29, 43), BLUE); p.rect((0, 24, 2, 39), WHT)   # with a magazine


def hairstyle_poster(p):
    p.rect((0, 0, 47, 47), GOLD); p.rect((2, 2, 45, 45), WHT); p.rect((2, 2, 45, 7), RED); [p.rect((x, 4, x + 3, 5), WHT) for x in range(8, 40, 6)]
    skins = (CREAM, TAN, CREAM, TAN, CREAM, TAN)
    for i in range(6):
        x, y = 4 + 14 * (i % 3), 9 + 19 * (i // 3)
        p.rect((x, y, x + 11, y + 16), (SKY, YEL, LGRN, LGRN, SKY, YEL)[i]); p.rrect((x + 2, y + 4, x + 9, y + 13), 2, skins[i]); p.rect((x + 4, y + 13, x + 7, y + 16), skins[i]); p.rect((x + 3, y + 8, x + 4, y + 8), INK); p.rect((x + 7, y + 8, x + 8, y + 8), INK)
        c = (BRN, INK, ORG, INK, BRN, INK)[i]
        if i == 0: p.rect((x + 1, y + 2, x + 10, y + 5), c)
        elif i == 1: p.rect((x + 5, y, x + 6, y + 6), c)
        elif i == 2: p.circle(x + 5, y + 3, 4, c); p.rect((x + 1, y + 3, x + 2, y + 13), c); p.rect((x + 9, y + 3, x + 10, y + 13), c)
        elif i == 3: p.circle(x + 5, y + 4, 5, c); p.rrect((x + 3, y + 6, x + 8, y + 13), 1, skins[i]); p.rect((x + 3, y + 8, x + 4, y + 8), INK); p.rect((x + 7, y + 8, x + 8, y + 8), INK)
        elif i == 4: p.poly([(x + 1, y + 5), (x + 2, y + 1), (x + 10, y + 1), (x + 10, y + 4)], c); p.rect((x + 2, y + 10, x + 9, y + 13), c)
        else: p.rect((x + 2, y + 3, x + 9, y + 4), c); p.rect((x + 4, y, x + 7, y + 2), c)


def beard_oil(p):
    p.rect((0, 39, 47, 47), BRN); p.rect((0, 39, 47, 40), GOLD)
    p.rrect((5, 21, 24, 44), 2, ORG); p.rect((9, 17, 20, 21), ORG); p.rrect((9, 9, 20, 17), 1, INK); p.rrect((11, 1, 18, 9), 3, INK); p.rect((5, 26, 24, 40), CREAM); p.big(8, 28, ('###...##...###', '.############.', '..####..####..'), BRN, 1); p.rect((9, 34, 20, 35), RED); p.rect((11, 37, 18, 37), RED)   # a moustache on its label
    p.line([(44, 1), (35, 15)], INK, 5); p.line([(35, 15), (31, 22)], LBLUE, 3); p.poly([(30, 24), (28, 29), (32, 29)], YEL); p.circle(30, 30, 2, YEL)   # a drop from the dropper
    p.poly([(26, 36), (47, 32), (47, 44), (30, 44)], TAN); p.circle(33, 37, 2, YEL)
    p.circle(3, 9, 3, LGRN); p.circle(26, 6, 2, LGRN); p.circle(43, 24, 3, LGRN); p.rect((0, 0, 3, 3), RED)


def shaving_bowl(p):
    p.rect((0, 38, 47, 47), DGRN); p.rect((0, 38, 47, 39), GOLD)
    p.poly([(3, 23), (34, 23), (29, 43), (8, 43)], BLUE); p.rect((8, 41, 29, 45), BLUE); p.rect((5, 29, 32, 31), WHT); p.rect((7, 35, 30, 36), WHT); p.ell((2, 18, 35, 28), LBLUE)
    for x, y, r in ((9, 20, 5), (17, 17, 6), (25, 19, 6), (31, 22, 3), (14, 12, 3)): p.circle(x, y, r, WHT)
    p.arc((12, 12, 22, 22), 20, 130, LBLUE, 2)
    p.poly([(37, 26), (46, 26), (44, 14), (39, 14)], TAN); p.rrect((36, 26, 47, 30), 1, GOLD); p.rrect((38, 30, 45, 45), 2, RED); p.rect((40, 32, 41, 41), PINK); p.rect((38, 12, 45, 16), WHT)   # the badger brush
    p.line([(2, 2), (22, 6)], GREY, 4); p.line([(22, 6), (34, 2)], INK, 4); p.circle(44, 4, 2, PINK)


def razor_strop(p):
    p.rect((0, 0, 47, 3), BRN); p.rect((14, 0, 21, 3), GOLD); p.circle(17, 6, 4, GOLD); p.circle(17, 6, 2, TEAL)
    p.poly([(12, 9), (23, 9), (26, 42), (10, 42)], ORG); p.line([(14, 11), (12, 40)], BRN, 1); p.line([(21, 11), (24, 40)], BRN, 1); p.rrect((9, 41, 27, 46), 1, INK); p.rect((11, 9, 24, 12), INK); p.rect((16, 43, 20, 44), GOLD)   # leather, hung on its hook
    p.poly([(19, 21), (41, 13), (43, 19), (21, 29)], LGREY); p.line([(21, 28), (43, 19)], WHT, 2); p.rect((40, 13, 44, 20), GREY); p.line([(43, 18), (36, 34)], RED, 5); p.rect((42, 16, 43, 17), GOLD)
    p.poly([(30, 34), (39, 31), (47, 38), (47, 47), (36, 47)], TAN); p.poly([(41, 43), (47, 40), (47, 47), (39, 47)], WHT)
    p.rrect((1, 14, 7, 30), 1, WHT); p.rect((1, 18, 7, 21), RED); p.rect((0, 40, 6, 47), RED); p.rect((31, 5, 47, 7), BRN)


def kids_barber_seat(p):
    p.rect((0, 40, 47, 47), LPURP); p.rect((21, 32, 27, 43), GREY); p.ell((12, 41, 36, 47), GREY)
    p.poly([(4, 22), (44, 22), (46, 31), (42, 35), (6, 35), (2, 31)], RED); p.circle(11, 35, 5, INK); p.circle(11, 35, 2, YEL); p.circle(37, 35, 5, INK); p.circle(37, 35, 2, YEL); p.rect((43, 26, 46, 28), YEL); p.rect((4, 28, 42, 29), WHT)   # a little car for a seat
    p.poly([(14, 24), (17, 15), (28, 15), (31, 24)], BLUE); p.circle(22, 8, 6, CREAM); p.chord((15, 0, 29, 14), 180, 360, BRN); p.rect((19, 9, 20, 9), INK); p.rect((25, 9, 26, 9), INK); p.rect((21, 12, 24, 12), RED); p.arc((31, 14, 39, 24), 90, 270, INK, 2)
    p.line([(26, 18), (32, 18)], BLUE, 3); p.circle(5, 6, 4, ORG); p.line([(5, 10), (6, 21)], INK, 1); p.circle(42, 6, 4, GRN); p.line([(42, 10), (41, 21)], INK, 1)


def neck_strip(p):
    p.rect((0, 40, 47, 47), BLUE); p.rect((0, 40, 47, 41), WHT)
    p.rrect((14, 0, 33, 24), 4, CREAM); p.rect((16, 18, 31, 34), CREAM); p.rect((13, 0, 34, 9), BRN); p.rect((16, 9, 31, 12), BRN); p.rect((19, 12, 28, 13), BRN); p.rect((11, 6, 13, 14), TAN); p.rect((34, 6, 36, 14), TAN)   # from behind
    p.poly([(12, 31), (35, 31), (47, 38), (47, 47), (0, 47), (0, 38)], NAVY); p.rect((14, 25, 33, 31), WHT); [p.rect((x, 25, x, 31), GREY) for x in range(16, 33, 4)]; p.line([(33, 26), (43, 22), (47, 25)], WHT, 4)
    p.rect((0, 13, 8, 27), RED); p.rect((1, 17, 8, 21), WHT); p.rect((3, 27, 6, 32), WHT); p.rect((40, 2, 47, 14), GOLD); p.rect((42, 4, 47, 12), LGRN); p.rect((22, 38, 25, 47), RED)


def braid(p):
    p.rect((0, 41, 47, 47), PURP); p.chord((8, -14, 39, 18), 0, 180, BRN); p.rect((8, 0, 39, 3), BRN); p.rect((22, 0, 23, 9), CREAM)
    p.rect((6, 22, 41, 47), TEAL); p.rrect((3, 21, 44, 47), 8, TEAL); p.rect((18, 14, 29, 22), CREAM)
    for k in range(6):
        y = 9 + 5 * k; w = 8 - k // 2
        p.poly([(23, y + 6), (23 - w, y + 1), (23 - w + 2, y - 4), (24, y)], BRN if k % 2 else ORG); p.poly([(24, y + 6), (24 + w, y + 1), (24 + w - 2, y - 4), (23, y)], ORG if k % 2 else BRN)
    p.rect((20, 38, 27, 41), RED); p.poly([(20, 39), (12, 35), (12, 44)], RED); p.poly([(27, 39), (35, 35), (35, 44)], RED); p.poly([(21, 42), (26, 42), (28, 47), (19, 47)], ORG); p.rect((23, 38, 24, 41), GOLD)
    for x, y, c in ((3, 6, WHT), (44, 6, WHT), (4, 15, YEL), (43, 15, YEL)): p.circle(x, y, 2, c)


def hair_bun(p):
    p.rect((0, 41, 47, 47), GOLD); p.rrect((3, 38, 44, 47), 5, RED); p.rect((18, 32, 29, 40), CREAM); p.circle(23, 25, 12, BRN); p.rect((13, 25, 34, 31), BRN); p.poly([(14, 31), (33, 31), (27, 36), (20, 36)], BRN); p.rect((9, 24, 11, 29), CREAM); p.rect((35, 24, 37, 29), CREAM)
    p.circle(23, 9, 9, BRN); p.arc((16, 2, 30, 16), 160, 20, ORG, 2); p.arc((19, 5, 27, 13), 340, 200, ORG, 2); p.rect((16, 16, 30, 18), PURP)   # a bun, seen from behind
    for a in ((17, 21, 14, 28), (21, 20, 20, 33), (26, 20, 27, 33), (30, 21, 33, 28)): p.line([a[:2], a[2:]], ORG, 1)
    p.line([(8, 2), (38, 15)], GOLD, 2); p.circle(7, 2, 2, PINK); p.circle(9, 31, 1, GOLD); p.circle(36, 31, 1, GOLD); p.circle(42, 5, 3, PINK); p.circle(42, 5, 1, YEL); p.circle(4, 18, 3, PINK); p.circle(4, 18, 1, YEL)


def clipper_guards(p):
    p.rect((0, 0, 47, 3), INK); p.rect((0, 44, 47, 47), INK)               # a drawer of them, a tab for each
    for i, c in enumerate((RED, YEL, GRN, BLUE, PURP, ORG)):
        x, y = 2 + 15 * (i % 3), 6 + 20 * (i // 3); n = 5 + i * 2
        p.rrect((x, y, x + 13, y + 7), 1, c); [p.rect((k, y + 7, k + 1, y + 7 + min(n, 11)), c) for k in range(x, x + 14, 3)]
        p.rect((x + 4, y + 2, x + 9, y + 5), WHT); [p.rect((x + 4 + 2 * k, y + 3, x + 4 + 2 * k, y + 4), INK) for k in range(1 + i % 3)]
    for i, c in enumerate((RED, YEL, GRN, BLUE, PURP, ORG)): p.rect((4 + 15 * (i % 3), 44 * (i // 3), 13 + 15 * (i % 3), 3 + 44 * (i // 3)), c)
    p.rect((0, 4, 1, 43), WHT); p.rect((46, 4, 47, 43), WHT)


BACK = {'barber-chair': SKY, 'hair-clipper': SKY, 'shaving-foam': TEAL, 'hair-dye-bowl': LGRN, 'barber-cape': TEAL, 'shampoo-chair': LBLUE,
        'hot-towel': TEAL, 'neck-duster': TEAL, 'cut-hair': LBLUE, 'beard-trim': TEAL, 'ear-hair-flame': NAVY, 'threading': TEAL,
        'waxing': TEAL, 'highlight-foils': TEAL, 'hood-dryer': TEAL, 'hairstyle-poster': GOLD, 'beard-oil': TEAL, 'shaving-bowl': ORG,
        'razor-strop': TEAL, 'kids-barber-seat': SKY, 'neck-strip': TEAL, 'braid': SKY, 'hair-bun': SKY, 'clipper-guards': LBLUE}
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


if __name__ == '__main__': main(sys.argv[1] if len(sys.argv) > 1 else 'LevelSources/barbershop')

"""Draws the Little Troubles theme's levels (LevelSources/little-troubles), one pixel per cube.

Twenty-four small things that go wrong in a day, each on a 48 x 48 board: no internet, a long queue, spilled coffee, a flat
tire, burnt toast, the lift that is out of order, the zipper that is stuck, the password nobody remembers, a paper cut and
the plug that goes in only the third time.

All of them are this project's own drawings, made from simple shapes only (no outside artwork, no brand, logo or
character; the plug carries no trade mark). The people are nobody in particular. The levels are played by measured
difficulty, not in this order.

Colours too close together merge into one when a picture is made into a level, so the script stops if any two colours
of a picture are nearer than MIN_DISTANCE (RGB). The drawing tools are the Mother's Day, Street and Morning themes'.

    python3 Tools/level-art/draw_little_troubles.py LevelSources/little-troubles

Needs Pillow.
"""
import os, sys

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from draw_mothers_day import Pic, CREAM, CORAL, close_pairs, person
from draw_birthday import (RED, DRED, PINK, GOLD, YEL, GRN, DGRN, LGRN, BRN, DBRN, TAN, SKY, BLUE, NAVY, LBLUE, PURP, LPURP, TEAL,
                           GREY, DGREY, LGREY, INK, WHT, ORG)
from draw_street import FONT, text
import draw_morning                                                        # its digits and question mark join FONT

NAMES = {'no-internet': 'No Internet', 'long-queue': 'Long Queue', 'spilled-coffee': 'Spilled Coffee', 'flat-tire': 'Flat Tire',
         'power-outage': 'Power Outage', 'missed-dolmus': 'Missed Dolmus', 'burnt-toast': 'Burnt Toast', 'water-cut': 'Water Cut Off',
         'shoe-blister': 'Shoe Blister', 'broken-elevator': 'Broken Elevator', 'stuck-zipper': 'Stuck Zipper', 'locked-out': 'Locked Out',
         'torn-bag': 'Torn Bag', 'dripping-faucet': 'Dripping Faucet', 'forgotten-password': 'Forgotten Password',
         'caught-in-rain': 'Caught in the Rain', 'puddle-splash': 'Puddle Splash', 'paper-cut': 'Paper Cut', 'burnt-tongue': 'Burnt Tongue',
         'stubbed-toe': 'Stubbed Toe', 'broken-glass': 'Broken Glass', 'frozen-screen': 'Frozen Screen', 'paper-jam': 'Paper Jam',
         'upside-down-usb': 'Upside-Down USB'}
ORDER = list(NAMES)


def drop(p, x, y, c, r=2):                                                 # a drop, its round part's middle at (x, y)
    p.poly([(x, y - r * 2 - 1), (x - r, y), (x + r, y)], c); p.circle(x, y, r, c)


def burst(p, x, y, r, c):                                                  # ouch: an eight-pointed star
    k = r // 3
    p.poly([(x, y - r), (x + k, y - k * 2), (x + r - 1, y - r + 1), (x + k * 2, y - k), (x + r, y), (x + k * 2, y + k), (x + r - 1, y + r - 1), (x + k, y + k * 2),
            (x, y + r), (x - k, y + k * 2), (x - r + 1, y + r - 1), (x - k * 2, y + k), (x - r, y), (x - k * 2, y - k), (x - r + 1, y - r + 1), (x - k, y - k * 2)], c)


def cross(p, x, y, r, c, w=3):
    p.line([(x - r, y - r), (x + r, y + r)], c, w); p.line([(x + r, y - r), (x - r, y + r)], c, w)


def no_internet(p):
    p.rect((0, 40, 47, 47), BRN); p.rect((0, 40, 47, 41), GOLD)
    for r in (28, 19, 10): p.arc((23 - r, 32 - r, 24 + r, 32 + r), 222, 318, NAVY, 5)
    p.rect((21, 28, 26, 32), NAVY); p.line([(0, 1), (43, 33)], RED, 5)     # cut across
    p.rect((3, 24, 5, 36), INK); p.rect((42, 24, 44, 36), INK); p.rrect((1, 34, 46, 43), 2, INK)
    for x, c in ((8, RED), (15, RED), (22, ORG)): p.rect((x, 38, x + 3, 40), c)
    p.rect((32, 38, 42, 39), GREY)


def long_queue(p):
    p.rect((0, 38, 47, 47), TAN); p.rect((0, 45, 47, 47), RED); p.rect((36, 0, 47, 40), PURP); p.rect((38, 15, 47, 27), YEL); p.rect((34, 28, 47, 31), WHT); p.circle(44, 19, 3, BRN); p.rect((42, 20, 47, 23), CREAM); p.rect((41, 24, 47, 27), GRN)   # the counter
    p.rect((0, 0, 31, 12), INK); text(p, 5, 2, '02', YEL, 2); p.rect((21, 3, 28, 4), YEL); p.rect((21, 8, 28, 9), YEL)
    for x, body, hair, top in ((27, RED, INK, 19), (19, YEL, BRN, 22), (11, PURP, INK, 18), (3, GRN, BRN, 21)):
        p.rect((x - 3, 34, x - 1, 44), INK); p.rect((x + 1, 34, x + 3, 44), INK); p.rrect((x - 3, top + 7, x + 3, 37), 1, body); p.rect((x - 1, top + 4, x + 2, top + 7), CREAM); p.circle(x, top + 2, 3, hair); p.rect((x + 2, top + 2, x + 4, top + 5), CREAM)


def spilled_coffee(p):
    p.poly([(0, 0), (20, 0), (15, 19), (0, 16)], WHT)
    for y in (4, 8, 12): p.line([(2, y), (13, y + 1)], BLUE, 1)
    p.ell((0, 17, 32, 38), BRN); p.ell((16, 23, 40, 47), BRN); p.rect((22, 34, 33, 47), BRN); p.ell((5, 22, 17, 30), DBRN); p.ell((23, 31, 33, 40), DBRN)   # it runs to the edge
    p.arc((29, 1, 43, 14), 160, 20, DRED, 3); p.poly([(20, 14), (42, 7), (47, 21), (25, 29)], RED); p.ell((17, 13, 28, 30), WHT); p.ell((19, 16, 26, 28), DBRN); p.poly([(33, 13), (38, 11), (41, 20), (36, 22)], YEL)
    p.circle(4, 42, 2, BRN); p.circle(43, 33, 2, BRN); p.rect((0, 45, 13, 47), GRN); p.rect((40, 42, 47, 47), GRN)


def flat_tire(p):
    p.rect((0, 5, 47, 33), RED); p.rect((0, 9, 47, 10), WHT); p.rect((0, 0, 47, 4), SKY); p.rect((8, 0, 39, 5), LBLUE); p.rect((0, 30, 47, 33), DRED); p.circle(23, 27, 18, DRED); p.rect((0, 38, 47, 47), DGREY); p.rect((0, 45, 47, 47), YEL)
    p.circle(23, 26, 15, INK); p.poly([(8, 28), (38, 28), (43, 38), (41, 41), (5, 41), (3, 38)], INK)   # the rubber spreads on the road
    p.circle(23, 26, 9, LGREY); p.circle(23, 26, 7, GREY); p.circle(23, 26, 3, WHT); p.rect((22, 19, 24, 21), INK); p.rect((22, 31, 24, 33), INK); p.rect((16, 25, 18, 27), INK); p.rect((28, 25, 30, 27), INK)
    p.line([(35, 35), (43, 31)], WHT, 2); p.rect((42, 28, 44, 32), WHT); p.rect((0, 14, 4, 18), YEL)   # a nail


def power_outage(p):
    p.rect((0, 38, 47, 47), BRN); p.circle(23, 22, 17, PURP); p.circle(23, 20, 11, ORG)   # a candle's light
    p.poly([(23, 8), (19, 17), (20, 22), (27, 22), (28, 17)], YEL); p.rect((23, 20, 23, 25), INK); p.rect((19, 24, 28, 39), WHT); p.rect((19, 24, 20, 31), CREAM); p.rect((26, 24, 28, 28), CREAM)
    p.rrect((12, 38, 35, 42), 2, GOLD); p.rect((0, 45, 47, 47), RED)
    p.rect((0, 0, 11, 15), SKY); p.rect((0, 0, 9, 13), INK); p.circle(4, 5, 3, YEL); p.rect((0, 13, 11, 15), SKY)   # the moon, and the lamp that is out
    p.rect((39, 0, 40, 6), WHT); p.circle(40, 12, 5, GREY); p.rect((37, 5, 42, 8), RED)


def missed_dolmus(p):
    p.rect((0, 34, 47, 47), DGREY); p.rect((0, 42, 8, 43), WHT); p.rect((16, 42, 26, 43), WHT); p.rect((34, 42, 44, 43), WHT); p.rect((0, 30, 47, 34), LGREY)
    p.poly([(19, 11), (22, 7), (47, 7), (47, 35), (19, 35)], YEL); p.rect((22, 11, 28, 19), SKY); p.rect((31, 11, 38, 19), SKY); p.rect((41, 11, 47, 19), SKY); p.rect((19, 23, 47, 26), BLUE); p.rect((19, 28, 21, 31), RED); p.rect((24, 4, 38, 7), RED)   # off it goes
    p.circle(27, 35, 5, INK); p.circle(27, 35, 2, WHT); p.circle(43, 35, 5, INK); p.circle(43, 35, 2, WHT); p.circle(16, 35, 2, WHT); p.circle(12, 37, 1, WHT)
    p.line([(7, 30), (3, 37), (0, 38)], NAVY, 3); p.line([(8, 30), (12, 36), (10, 41)], NAVY, 3); p.poly([(4, 19), (10, 18), (11, 30), (5, 31)], RED); p.line([(9, 21), (16, 16)], CREAM, 3); p.line([(5, 21), (0, 26)], CREAM, 3)
    p.circle(8, 13, 4, CREAM); p.chord((2, 7, 12, 17), 150, 340, BRN); p.rect((10, 13, 10, 14), INK)


def burnt_toast(p):
    p.rect((0, 39, 47, 47), TEAL); p.rect((0, 44, 47, 47), WHT)
    for pts in (((8, 0), (13, 5), (7, 10), (12, 15)), ((24, 0), (20, 4), (25, 8)), ((40, 0), (35, 5), (41, 10), (36, 15))): p.line(pts, GREY, 4)   # smoke
    for x in (8, 26): p.rrect((x, 9, x + 14, 28), 3, DBRN); p.rrect((x + 2, 11, x + 12, 28), 2, INK); p.rect((x + 4, 13, x + 5, 15), ORG); p.rect((x + 9, 17, x + 10, 19), ORG)
    p.rrect((3, 22, 44, 42), 4, RED); p.rect((6, 22, 41, 24), DRED); p.rect((8, 34, 39, 35), WHT); p.rect((5, 42, 11, 44), INK); p.rect((36, 42, 42, 44), INK); p.circle(33, 29, 2, YEL); p.rect((44, 26, 47, 29), INK)


def water_cut(p):
    p.rect((0, 0, 47, 3), TEAL); p.rect((0, 12, 47, 13), WHT); p.rect((0, 24, 47, 25), WHT); p.rect((11, 0, 12, 34), WHT); p.rect((35, 0, 36, 34), WHT)
    p.rrect((14, 8, 21, 34), 2, GREY); p.arc((14, 4, 33, 26), 180, 360, GREY, 6); p.rect((28, 14, 33, 20), GREY); p.rect((27, 20, 34, 22), DGREY); p.rect((11, 24, 16, 27), RED)   # not a drop
    p.circle(39, 9, 8, RED); p.circle(39, 9, 6, WHT); drop(p, 39, 10, BLUE); p.line([(34, 4), (44, 14)], RED, 2)
    p.rect((0, 34, 47, 47), LGREY); p.rect((3, 37, 44, 47), DGREY); p.ell((5, 36, 27, 43), YEL); p.ell((7, 40, 29, 47), ORG); p.ell((12, 41, 24, 45), BRN); p.rrect((31, 33, 41, 46), 2, PURP); p.rect((33, 33, 39, 35), BRN)   # and the washing-up waits


def shoe_blister(p):
    p.rect((0, 37, 47, 47), LGRN); p.poly([(9, 0), (25, 0), (25, 18), (34, 26), (44, 30), (45, 37), (8, 37), (6, 30), (10, 20)], TAN); p.rect((9, 0, 25, 4), BLUE); p.rect((36, 31, 44, 32), BRN)
    p.circle(12, 27, 6, ORG); p.circle(12, 27, 4, RED); p.circle(12, 27, 1, WHT)   # the heel is rubbed sore
    for a in (((0, 18), (4, 21)), ((0, 27), (3, 27)), ((0, 36), (4, 33))): p.line(a, RED, 2)
    p.poly([(26, 7), (31, 2), (43, 13), (38, 18)], CREAM); p.poly([(32, 9), (35, 6), (39, 10), (36, 13)], PINK)   # a plaster
    p.poly([(14, 38), (22, 38), (30, 42), (42, 43), (45, 47), (12, 47)], PURP); p.rect((12, 46, 47, 47), INK); p.ell((14, 37, 24, 41), INK)


def broken_elevator(p):
    p.rect((0, 41, 47, 47), BRN); p.rect((6, 7, 41, 41), DGREY); p.rect((8, 9, 22, 41), LGREY); p.rect((25, 9, 39, 41), LGREY); p.rect((23, 9, 24, 41), INK); p.rect((15, 1, 32, 6), INK); p.rect((18, 3, 22, 4), RED); p.rect((25, 3, 29, 4), RED)
    p.poly([(0, 11), (0, 16), (47, 35), (47, 30)], YEL); p.poly([(47, 11), (47, 16), (0, 35), (0, 30)], YEL)   # taped off
    for x in range(2, 47, 9): y = 11 + x * 19 // 47; p.poly([(x, y + 1), (x + 3, y + 2), (x + 2, y + 6), (x - 1, y + 5)], INK); y = 11 + (47 - x) * 19 // 47; p.poly([(x, y + 1), (x + 3, y), (x + 4, y + 4), (x + 1, y + 5)], INK)
    p.rrect((14, 14, 33, 31), 1, WHT); cross(p, 23, 22, 5, RED, 3); p.rect((21, 12, 26, 15), SKY); p.rect((43, 19, 46, 26), GOLD); p.rect((44, 21, 45, 22), RED); p.rect((0, 44, 47, 47), GRN)


def stuck_zipper(p):
    p.poly([(8, 0), (39, 0), (47, 8), (47, 47), (0, 47), (0, 8)], TEAL); p.poly([(13, 0), (34, 0), (26, 24), (21, 24)], YEL); p.poly([(18, 0), (29, 0), (24, 7), (23, 7)], TAN)
    for s in (0, 1):
        f = lambda x: 47 - x if s else x
        p.line([(f(13), 0), (f(21), 24)], NAVY, 4)
        for k in range(6): p.rect((min(f(14 + int(k * 1.4)), f(16 + int(k * 1.4))), 2 + 4 * k, max(f(14 + int(k * 1.4)), f(16 + int(k * 1.4))), 3 + 4 * k), LGREY)
        p.poly([(f(0), 33), (f(9), 31), (f(9), 40), (f(0), 43)], RED); p.rrect((min(f(9), f(17)), 31, max(f(9), f(17)), 39), 2, TAN)
    p.rect((20, 24, 27, 47), NAVY); [p.rect((21 + 3 * (k % 2), 25 + 2 * k, 23 + 3 * (k % 2), 25 + 2 * k), LGREY) for k in range(11)]
    p.rrect((18, 21, 29, 28), 1, GOLD); p.rect((22, 28, 25, 38), GOLD); p.rect((23, 34, 24, 36), INK); p.poly([(26, 18), (32, 21), (29, 27), (26, 25)], CORAL)   # the lining is caught in it


def locked_out(p):
    p.rect((0, 41, 47, 47), GREY); p.rect((3, 2, 28, 42), WHT); p.rect((5, 4, 26, 41), GRN); p.rect((8, 7, 23, 16), DGRN); p.rect((22, 22, 25, 28), GOLD); p.rect((23, 25, 24, 27), INK)
    p.rect((31, 5, 47, 26), WHT); p.rect((33, 7, 47, 24), YEL); p.rect((39, 7, 40, 11), INK); p.circle(40, 13, 3, RED); p.circle(40, 13, 1, YEL); p.rect((39, 16, 40, 22), RED); p.rect((41, 18, 43, 19), RED); p.rect((41, 21, 42, 22), RED)   # the key hangs inside
    p.rect((2, 43, 30, 46), RED); person(p, 14, 45, 29, BRN, BLUE, True); p.big(33, 29, FONT['?'], NAVY, 2); p.rect((40, 34, 47, 43), PURP); p.rect((42, 31, 45, 33), PURP); p.rect((43, 33, 44, 33), WHT)


def torn_bag(p):
    p.rect((0, 40, 47, 47), GREY); p.rrect((14, 0, 33, 6), 2, TAN); p.rect((17, 0, 30, 1), RED); p.line([(15, 14), (18, 5)], WHT, 3); p.line([(32, 14), (29, 5)], WHT, 3)
    p.poly([(7, 13), (40, 13), (42, 34), (36, 30), (33, 36), (28, 27), (23, 32), (18, 26), (14, 35), (9, 30), (5, 34)], WHT); p.rect((8, 17, 39, 19), BLUE); p.circle(23, 23, 2, BLUE)   # its bottom has gone
    p.poly([(14, 35), (18, 26), (23, 32), (28, 27), (33, 36), (28, 34), (19, 34)], INK)
    for x, y, c in ((9, 41, RED), (23, 38, ORG), (36, 42, ORG)): p.circle(x, y, 4, c); p.rect((x - 1, y - 5, x, y - 4), GRN)
    p.poly([(41, 36), (47, 33), (47, 40), (43, 42)], GOLD); p.poly([(13, 47), (17, 43), (28, 44), (31, 47)], GRN); p.poly([(0, 34), (4, 37), (3, 44), (0, 45)], YEL)


def dripping_faucet(p):
    for y in (11, 23): p.rect((0, y, 47, y), WHT)
    for x in (11, 35): p.rect((x, 0, x, 38), WHT)
    p.rect((0, 38, 47, 47), LPURP); p.rect((40, 3, 47, 19), DGREY); p.rect((18, 7, 41, 15), GREY); p.rrect((11, 7, 21, 15), 3, GREY); p.rect((11, 12, 18, 20), GREY); p.rect((10, 20, 19, 22), DGREY); p.rect((22, 8, 39, 9), WHT)
    p.rect((27, 2, 30, 7), DGREY); p.rrect((21, 0, 36, 3), 1, RED)
    drop(p, 14, 28, BLUE); drop(p, 14, 36, BLUE, 1)
    p.poly([(3, 37), (26, 37), (23, 47), (6, 47)], ORG); p.ell((3, 34, 26, 40), BLUE); p.ell((9, 36, 20, 38), WHT); p.poly([(28, 43), (45, 43), (47, 46), (26, 46)], BLUE); p.rect((3, 43, 5, 44), RED); p.rect((40, 28, 47, 37), YEL); p.rect((40, 31, 47, 32), RED)   # a bucket and a cloth


def forgotten_password(p):
    p.rect((0, 42, 47, 47), BRN); p.rrect((4, 3, 43, 36), 2, INK); p.rect((7, 6, 40, 33), BLUE); p.rect((20, 37, 27, 41), GREY); p.rect((13, 41, 34, 43), GREY)
    p.arc((18, 6, 29, 19), 180, 360, WHT, 2); p.rect((18, 12, 19, 15), WHT); p.rrect((16, 14, 31, 23), 1, GOLD); p.rect((23, 17, 24, 20), INK)
    p.rect((10, 25, 37, 31), WHT); [p.rect((x, 27, x + 1, 28), INK) for x in (12, 16, 20)]; p.rect((24, 26, 24, 30), RED); cross(p, 33, 28, 2, RED, 2)
    p.rect((0, 10, 9, 20), YEL); text(p, 3, 13, '?', RED); p.rect((37, 0, 47, 10), PINK); text(p, 41, 3, '?', PURP); p.rect((38, 22, 47, 32), LGRN); text(p, 41, 25, '?', RED)   # and notes that do not help


def caught_in_rain(p):
    p.rect((0, 41, 47, 47), DGREY); p.ell((3, 42, 44, 47), SKY)
    for x, y, r in ((4, 3, 7), (15, 2, 8), (28, 1, 8), (40, 3, 8)): p.circle(x, y, r, GREY)
    for x, y in ((3, 14), (9, 24), (4, 33), (43, 14), (38, 25), (44, 32), (16, 11), (32, 11)): p.line([(x, y), (x - 2, y + 4)], SKY, 2)
    p.rect((18, 38, 22, 44), CREAM); p.rect((25, 38, 29, 44), CREAM); p.rect((17, 43, 22, 45), RED); p.rect((25, 43, 30, 45), RED); p.poly([(17, 26), (30, 26), (35, 40), (12, 40)], YEL); p.rect((23, 28, 24, 40), ORG)
    p.line([(18, 28), (12, 24), (14, 15)], YEL, 4); p.line([(29, 28), (35, 24), (33, 15)], YEL, 4); p.circle(23, 21, 6, CREAM); p.rect((17, 15, 30, 19), BRN); p.rect((17, 19, 18, 26), BRN); p.rect((29, 19, 30, 26), BRN)
    p.rect((20, 21, 21, 22), INK); p.rect((26, 21, 27, 22), INK); p.rect((22, 25, 25, 25), RED); p.poly([(7, 14), (23, 9), (24, 9), (40, 14), (40, 17), (24, 13), (23, 13), (7, 17)], WHT); p.rect((12, 14, 15, 14), INK)   # a newspaper for a roof


def puddle_splash(p):
    p.rect((0, 12, 47, 47), LGREY); p.rect((0, 12, 47, 13), GREY); p.line([(12, 13), (4, 47)], GREY, 1); p.line([(36, 13), (44, 47)], GREY, 1); p.rect((0, 0, 47, 11), GRN)
    p.ell((-3, 27, 50, 46), BLUE); p.ell((5, 31, 42, 43), SKY); p.ell((11, 33, 36, 41), BLUE)
    p.rect((26, 0, 35, 15), NAVY); p.poly([(26, 15), (35, 15), (36, 20), (45, 22), (46, 26), (26, 26)], RED); p.rect((26, 25, 47, 27), WHT)
    p.poly([(12, 0), (22, 0), (23, 26), (14, 26)], NAVY); p.poly([(13, 25), (23, 25), (26, 30), (34, 32), (35, 36), (13, 36)], RED); p.rect((13, 35, 35, 37), WHT)
    for a in (((11, 35), (6, 24)), ((14, 38), (1, 31)), ((35, 36), (41, 29)), ((9, 31), (10, 19))): p.line(a, WHT, 3)
    for x, y in ((3, 19), (8, 14), (1, 25), (42, 30), (45, 34)): p.circle(x, y, 1, SKY)


def paper_cut(p):
    p.poly([(26, 14), (47, 4), (47, 47), (30, 47)], WHT); [p.line([(33, y + 3), (47, y - 3)], SKY, 1) for y in (19, 25, 31, 37, 43)]; p.line([(26, 14), (30, 47)], GREY, 1)
    p.rrect((8, 3, 24, 60), 7, TAN); p.rrect((12, 5, 20, 14), 3, PINK); p.rect((11, 27, 21, 27), BRN); p.rect((10, 40, 22, 40), BRN)
    p.poly([(14, 20), (28, 16), (28, 19), (15, 23)], RED); drop(p, 18, 32, RED, 3); p.rect((0, 40, 7, 47), GRN)
    burst(p, 38, 8, 7, YEL); p.rect((0, 34, 7, 39), RED)


def burnt_tongue(p):
    p.circle(23, 19, 19, TAN); p.chord((3, -4, 43, 28), 180, 360, BRN); p.rect((6, 13, 40, 16), TAN)
    for s in (-1, 1): p.line([(23.5 + s * 12, 14), (23.5 + s * 6, 17), (23.5 + s * 12, 20)], INK, 2)   # eyes shut tight
    p.ell((13, 21, 34, 35), DRED); p.rect((17, 22, 30, 23), WHT); p.rrect((17, 27, 30, 42), 5, PINK); p.rrect((19, 34, 28, 41), 3, RED); p.rect((23, 28, 24, 33), RED)
    for x in (9, 38): p.line([(x, 28), (x - 2, 31), (x + 1, 34)], WHT, 2)
    p.rect((0, 42, 47, 47), GRN); p.poly([(33, 36), (47, 36), (47, 47), (35, 47)], WHT); p.rect((34, 38, 47, 43), ORG); p.line([(40, 34), (42, 31), (39, 28), (42, 25)], LGREY, 2)   # the tea was hot
    p.rect((0, 34, 7, 41), YEL); p.poly([(0, 0), (6, 0), (0, 7)], YEL)


def stubbed_toe(p):
    p.rect((0, 40, 47, 47), TAN); p.rect((0, 45, 47, 47), GRN); p.rect((28, 0, 47, 8), BRN); p.rect((36, 8, 43, 42), BRN); p.rect((40, 8, 43, 42), DBRN); p.rect((28, 7, 47, 8), DBRN)   # the table's leg
    p.poly([(2, 0), (16, 0), (15, 20), (24, 29), (31, 32), (32, 40), (1, 40), (0, 32)], CREAM); p.rect((2, 0, 16, 7), PURP); p.rect((2, 8, 16, 9), LPURP)
    burst(p, 34, 28, 13, ORG); burst(p, 34, 28, 9, YEL); p.circle(30, 34, 5, RED); p.rect((31, 31, 33, 33), PINK); p.rect((18, 36, 25, 36), TAN); p.rect((22, 32, 25, 32), TAN)
    p.line([(20, 13), (24, 16)], RED, 2); p.line([(22, 5), (26, 10)], RED, 2)


def broken_glass(p):
    p.rect((0, 26, 47, 47), TAN); p.rect((0, 34, 47, 34), BRN); p.rect((0, 42, 47, 42), BRN); p.rect((0, 24, 47, 26), WHT)
    p.ell((4, 32, 47, 45), BLUE); p.poly([(11, 16), (15, 21), (18, 10), (23, 19), (27, 13), (30, 22), (35, 15), (32, 41), (14, 41)], LBLUE); p.poly([(12, 25), (34, 25), (32, 41), (14, 41)], SKY); p.rect((16, 26, 17, 38), WHT); p.rect((14, 39, 32, 41), TEAL)
    for pts in (((3, 3), (9, 5), (5, 12)), ((40, 2), (45, 8), (37, 10)), ((23, 0), (28, 2), (24, 7)), ((0, 33), (7, 36), (1, 40)), ((38, 34), (47, 30), (45, 38)), ((36, 44), (42, 40), (44, 47)), ((3, 47), (9, 42), (12, 47)), ((0, 17), (5, 19), (1, 23)), ((42, 17), (47, 15), (47, 22))): p.poly(pts, LBLUE)
    p.line([(36, 12), (40, 13)], RED, 2); p.line([(8, 12), (11, 14)], RED, 2); p.line([(30, 5), (29, 10)], RED, 2)


def frozen_screen(p):
    p.rect((0, 39, 47, 47), WHT); p.rrect((3, 3, 44, 35), 2, DGREY); p.rect((6, 6, 41, 32), BLUE); p.poly([(0, 40), (5, 35), (42, 35), (47, 40), (47, 43), (0, 43)], GREY); p.rect((9, 37, 38, 39), DGREY); p.rect((18, 41, 29, 42), DGREY)
    p.rect((16, 11, 31, 13), BRN); p.rect((16, 28, 31, 30), BRN); p.poly([(18, 14), (29, 14), (24, 21), (29, 27), (18, 27), (23, 21)], YEL); p.poly([(19, 27), (28, 27), (24, 23), (23, 23)], ORG)   # wait, and wait
    p.rect((0, 0, 47, 3), WHT)
    for x, h in ((1, 14), (7, 9), (12, 6), (33, 7), (38, 12), (44, 17)): p.poly([(x - 2, 3), (x + 3, 3), (x, 3 + h)], WHT); p.line([(x, 3), (x, h)], LBLUE, 1)
    p.poly([(33, 19), (33, 28), (35, 26), (37, 30), (39, 29), (37, 25), (40, 25)], RED)
    for x in (4, 24, 41): p.circle(x, 45, 2, LBLUE)


def paper_jam(p):
    p.rect((0, 40, 47, 47), BRN); p.poly([(12, 0), (35, 0), (36, 14), (11, 14)], WHT); [p.rect((15, y, 32, y), SKY) for y in (3, 6, 9)]
    p.rrect((2, 13, 45, 41), 3, GREY); p.rect((2, 18, 45, 19), DGREY); p.rect((7, 24, 40, 28), INK)
    p.poly([(10, 26), (37, 26), (39, 33), (34, 36), (37, 41), (29, 39), (25, 45), (20, 38), (12, 42), (14, 35), (7, 34)], WHT); p.line([(12, 30), (18, 33), (24, 29), (30, 34), (36, 30)], SKY, 1); p.line([(16, 38), (22, 35), (28, 38)], SKY, 1); p.line([(20, 27), (22, 34), (19, 37)], DGREY, 1)   # crumpled and stuck
    p.circle(39, 15, 1, RED); p.rect((37, 14, 42, 16), RED); p.rect((6, 14, 8, 16), GRN); p.poly([(41, 1), (47, 11), (35, 11)], YEL); p.rect((41, 4, 41, 7), INK); p.rect((41, 9, 41, 9), INK); p.rect((0, 45, 47, 47), RED)


def upside_down_usb(p):
    p.rect((0, 0, 47, 14), GREY); p.rect((0, 12, 47, 14), DGREY); p.rect((12, 3, 35, 10), INK); p.rect((15, 4, 32, 6), WHT); p.rect((2, 5, 7, 8), INK); p.circle(42, 6, 2, GRN)   # the socket: its tongue is above
    p.rect((15, 18, 32, 28), LGREY); p.rect((18, 20, 21, 23), INK); p.rect((26, 20, 29, 23), INK); p.rect((15, 27, 32, 28), DGREY); p.rrect((12, 28, 35, 43), 2, WHT); p.rect((20, 43, 27, 47), WHT); p.poly([(23, 38), (24, 38), (29, 32), (18, 32)], BLUE)
    p.arc((3, 17, 44, 45), 100, 165, ORG, 3); p.arc((3, 17, 44, 45), 280, 345, ORG, 3); p.poly([(0, 31), (8, 31), (4, 24)], ORG); p.poly([(39, 31), (47, 31), (43, 38)], ORG)   # turn it over
    cross(p, 6, 19, 3, RED, 2); cross(p, 41, 19, 3, RED, 2); p.rect((0, 44, 14, 47), GOLD); p.rect((33, 44, 47, 47), GOLD)


BACK = {'no-internet': SKY, 'long-queue': SKY, 'spilled-coffee': LGRN, 'flat-tire': RED, 'power-outage': NAVY, 'missed-dolmus': LGRN,
        'burnt-toast': LBLUE, 'water-cut': SKY, 'shoe-blister': SKY, 'broken-elevator': TEAL, 'stuck-zipper': PURP, 'locked-out': CORAL,
        'torn-bag': SKY, 'dripping-faucet': TEAL, 'forgotten-password': LPURP, 'caught-in-rain': NAVY, 'puddle-splash': LGREY,
        'paper-cut': TEAL, 'burnt-tongue': SKY, 'stubbed-toe': SKY, 'broken-glass': PURP, 'frozen-screen': NAVY, 'paper-jam': TEAL,
        'upside-down-usb': PURP}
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


if __name__ == '__main__': main(sys.argv[1] if len(sys.argv) > 1 else 'LevelSources/little-troubles')

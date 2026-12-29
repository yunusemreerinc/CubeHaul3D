"""Draws the Morning theme's levels (LevelSources/morning), one pixel per cube.

Twenty-four moments of a morning, each on a 48 x 48 board: the snooze button, a stretch, opening the curtains, washing the
face, getting dressed, breakfast in the pan, looking for the slippers and the card, the fogged mirror, the cat's bowl, the
school gate, the shuttle and the bread on the door.

All of them are this project's own drawings, made from simple shapes only (no outside artwork, no brand, logo or
character). The people are nobody in particular. The levels are played by measured difficulty, not in this order.

Colours too close together merge into one when a picture is made into a level, so the script stops if any two colours
of a picture are nearer than MIN_DISTANCE (RGB). The drawing tools are the Mother's Day, Street and UI Icons themes'.

    python3 Tools/level-art/draw_morning.py LevelSources/morning

Needs Pillow.
"""
import os, sys

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from draw_mothers_day import Pic, CREAM, CORAL, close_pairs, person
from draw_birthday import (RED, DRED, PINK, GOLD, YEL, GRN, DGRN, LGRN, BRN, DBRN, TAN, SKY, BLUE, NAVY, LBLUE, PURP, DPURP, LPURP, TEAL,
                           GREY, DGREY, LGREY, INK, WHT, ORG)
from draw_street import FONT, text
import draw_ui_icons                                                       # its digits and colon join FONT

NAMES = {'snooze-button': 'Snooze Button', 'morning-stretch': 'Morning Stretch', 'opening-curtains': 'Opening the Curtains',
         'face-washing': 'Face Washing', 'getting-dressed': 'Getting Dressed', 'making-breakfast': 'Making Breakfast', 'waking-up': 'Waking Up',
         'finding-slippers': 'Finding the Slippers', 'fogged-mirror': 'Fogged Mirror', 'contact-lenses': 'Contact Lenses',
         'push-ups': 'Push-Ups', 'feeding-the-cat': 'Feeding the Cat', 'searching-for-card': 'Searching for the Card',
         'unplugging-phone': 'Unplugging the Phone', 'combing-hair': 'Combing Hair', 'school-drop-off': 'School Drop-Off',
         'waiting-for-shuttle': 'Waiting for the Shuttle', 'shoehorn': 'Shoehorn', 'bread-hanger': 'Bread on the Door',
         'checking-weather': 'Checking the Weather', 'feeding-birds': 'Feeding the Birds', 'buttoning-shirt': 'Buttoning a Shirt',
         'bed-hair': 'Bed Hair', 'airing-the-room': 'Airing the Room'}
ORDER = list(NAMES)
FONT.update({'7': ('###', '..#', '.#.', '.#.', '.#.'), 'Z': ('###', '..#', '.#.', '#..', '###'), '?': ('###', '..#', '.#.', '...', '.#.'), 'L': ('#..', '#..', '#..', '#..', '###'), 'R': ('##.', '#.#', '##.', '#.#', '#.#'),
             '1': ('.#.', '##.', '.#.', '.#.', '###'), '8': ('###', '#.#', '###', '#.#', '###')})


def eyes(p, x, y, gap, shut=False):                                        # two eyes, gap either side of x; shut: two lines
    for s in (-1, 1):
        if shut: p.rect((x + s * gap - 1, y, x + s * gap + 1, y), INK)
        else: p.rect((x + s * gap - (s < 0), y - 1, x + s * gap + (s > 0), y + 1), INK)


def window(p, x0, y0, x1, y1, sky=SKY):                                    # a white frame, a bar down the middle
    p.rect((x0, y0, x1, y1), WHT); p.rect((x0 + 2, y0 + 2, x1 - 2, y1 - 2), sky)


def snooze_button(p):
    p.rect((0, 40, 47, 47), BRN); p.rect((0, 40, 47, 41), GOLD)
    p.rrect((5, 19, 42, 41), 4, RED); p.rrect((9, 24, 38, 37), 1, INK); text(p, 11, 26, '7:00', LGRN, 2); p.rrect((12, 15, 35, 19), 1, YEL)
    p.rect((26, 0, 37, 4), TEAL); p.rrect((25, 4, 38, 11), 2, CREAM); p.rect((21, 7, 25, 14), CREAM); p.rect((21, 7, 30, 10), CREAM)   # a finger comes down on it
    text(p, 2, 9, 'Z', WHT, 2); text(p, 11, 3, 'Z', WHT); p.rect((41, 3, 44, 6), YEL); p.rect((43, 12, 45, 14), YEL)


def morning_stretch(p):
    p.rect((6, 0, 41, 28), WHT); p.rect((8, 0, 39, 27), SKY); p.circle(23, 17, 13, YEL); p.rect((0, 22, 4, 31), BRN); p.rect((43, 22, 47, 31), BRN)
    p.rect((0, 31, 47, 47), PURP); p.rect((0, 36, 47, 38), YEL); p.rect((0, 43, 47, 47), TEAL); p.rrect((3, 24, 13, 32), 2, WHT); p.rrect((34, 24, 44, 32), 2, WHT)
    for s in (-1, 1): p.line([(23.5 + s * 6, 25), (23.5 + s * 15, 14), (23.5 + s * 11, 4)], TEAL, 5); p.rrect((round(23.5 + s * 11) - 3, -3, round(23.5 + s * 11) + 3, 4), 2, TAN)
    p.rrect((15, 22, 32, 35), 3, TEAL); p.rect((21, 19, 26, 24), TAN); p.circle(23, 14, 7, TAN); p.chord((15, 5, 31, 20), 180, 360, BRN)
    p.rect((19, 14, 21, 14), BRN); p.rect((25, 14, 27, 14), BRN); p.rect((22, 17, 25, 19), BRN)                # a yawn


def opening_curtains(p):
    p.rect((0, 41, 47, 47), BRN); window(p, 9, 4, 38, 38); p.circle(23, 15, 7, YEL); p.poly([(11, 30), (20, 24), (30, 29), (36, 25), (36, 36), (11, 36)], GRN)
    p.rect((23, 4, 24, 38), WHT); p.rect((0, 38, 47, 40), WHT); p.rect((0, 0, 47, 2), GOLD)
    for s in (0, 1):
        f = lambda x: 47 - x if s else x
        p.poly([(f(0), 3), (f(17), 3), (f(12), 22), (f(9), 44), (f(0), 44)], RED)
        p.poly([(f(0), 3), (f(4), 3), (f(3), 44), (f(0), 44)], LPURP)       # the wall beside it: the picture's background
        for a, b in ((4, 3), (10, 7)): p.line([(f(a), 3), (f(b), 44)], DRED, 2)
        p.circle(f(12), 24, 3, TAN); p.line([(f(13), 26), (f(17), 40), (f(17), 47)], TEAL, 5)   # a hand on each, from below


def face_washing(p):
    p.rect((0, 0, 7, 47), TEAL); p.rect((40, 0, 47, 47), TEAL); p.circle(23, 15, 13, DBRN); p.circle(23, 18, 11, TAN); p.rect((11, 8, 36, 11), PINK)   # a band holds the hair
    eyes(p, 23, 17, 5, True); p.rect((22, 19, 25, 21), CORAL)
    for x, y, r in ((14, 23, 4), (33, 23, 4), (19, 26, 4), (28, 26, 4), (23, 28, 3)): p.circle(x, y, r, WHT)
    p.poly([(4, 47), (9, 27), (14, 25), (16, 30), (12, 47)], TAN); p.poly([(43, 47), (38, 27), (33, 25), (31, 30), (35, 47)], TAN)
    p.rrect((0, 38, 47, 52), 3, WHT); p.rect((4, 41, 43, 43), BLUE); p.rect((22, 32, 25, 41), GREY); p.rect((20, 32, 27, 34), GREY)
    for x, y in ((3, 6), (43, 12), (2, 22), (44, 27)): p.rect((x, y, x + 1, y + 2), LBLUE)


def getting_dressed(p):
    p.rect((0, 0, 9, 47), BRN); p.rect((38, 0, 47, 47), BRN); p.rect((0, 41, 47, 47), DBRN); p.rect((7, 20, 8, 25), GOLD); p.rect((39, 20, 40, 25), GOLD)
    p.rect((16, 34, 22, 45), BLUE); p.rect((25, 34, 31, 45), BLUE); p.rect((16, 34, 31, 37), BLUE)
    for s in (-1, 1): p.line([(23.5 + s * 7, 21), (23.5 + s * 16, 12), (23.5 + s * 14, 3)], RED, 7); p.circle(round(23.5 + s * 14), 1, 3, TAN)
    p.rect((14, 17, 33, 35), RED); p.rect((14, 22, 33, 24), YEL); p.rect((14, 28, 33, 30), YEL)
    p.circle(23, 12, 6, TAN); p.chord((16, 4, 31, 17), 180, 360, INK); p.line([(18, 5), (16, 1)], INK, 2); p.line([(24, 5), (25, 0)], INK, 2); p.line([(29, 6), (32, 3)], INK, 2)
    eyes(p, 23, 13, 3); p.rect((15, 15, 32, 19), DRED)                    # the collar, still over the chin


def making_breakfast(p):
    p.rect((0, 0, 47, 7), WHT); p.rect((0, 40, 47, 47), WHT)
    for x in range(0, 48, 8): p.rect((x, 0, x + 3, 3), RED); p.rect((x + 4, 4, x + 7, 7), RED); p.rect((x, 40, x + 3, 43), RED); p.rect((x + 4, 44, x + 7, 47), RED)
    p.line([(27, 30), (45, 47)], BRN, 6); p.circle(18, 22, 17, INK); p.circle(18, 22, 14, DGREY)   # a pan with two eggs
    p.ell((6, 13, 21, 26), WHT); p.ell((15, 20, 30, 33), WHT); p.circle(13, 19, 3, GOLD); p.circle(23, 26, 3, GOLD); p.poly([(20, 12), (28, 14), (29, 18), (21, 16)], GRN)
    p.rrect((35, 9, 47, 21), 2, BRN); p.rrect((37, 11, 46, 19), 1, TAN); p.rect((40, 13, 43, 16), YEL)   # buttered toast
    p.circle(43, 30, 4, RED); p.rect((42, 25, 44, 26), GRN)


def waking_up(p):
    window(p, 28, 2, 45, 19, ORG); p.chord((31, 9, 42, 26), 180, 360, YEL); p.rect((28, 18, 45, 19), WHT)
    p.rect((0, 41, 47, 47), TAN); p.rect((0, 14, 3, 45), BRN); p.rect((0, 35, 29, 39), BRN); p.rect((25, 39, 28, 45), BRN); p.rect((0, 28, 29, 34), BLUE); p.rrect((2, 22, 12, 28), 2, WHT)
    p.poly([(17, 30), (18, 18), (23, 15), (29, 18), (29, 30)], GRN); p.rect((19, 26, 36, 31), NAVY); p.rect((32, 26, 36, 41), NAVY); p.rect((32, 41, 40, 44), CREAM)   # on the edge of the bed
    p.circle(26, 10, 6, CREAM); p.chord((18, 2, 32, 17), 150, 330, RED); p.rect((29, 10, 30, 10), INK); p.line([(24, 20), (30, 26)], LGRN, 3); p.rect((30, 25, 33, 27), CREAM)
    text(p, 6, 8, 'Z', PURP, 2); text(p, 14, 3, 'Z', PURP)


def finding_slippers(p):
    p.rect((0, 0, 47, 13), BLUE); p.rect((0, 3, 47, 5), WHT); p.rect((0, 14, 47, 27), NAVY); p.rect((0, 12, 47, 14), YEL)
    p.rect((0, 14, 3, 30), BRN); p.rect((44, 14, 47, 30), BRN)
    def slipper(x, y): p.rrect((x, y, x + 18, y + 9), 4, RED); p.rrect((x + 2, y + 2, x + 16, y + 7), 2, WHT); p.rrect((x + 8, y, x + 18, y + 9), 4, PINK); p.rect((x + 8, y, x + 9, y + 9), RED)
    slipper(24, 16)                                                       # one of them is far under the bed
    for x in (7, 16): p.rect((x, 6, x + 5, 34), CREAM); p.rrect((x - 2, 33, x + 6, 40), 2, CREAM); p.rect((x, 4, x + 5, 15), PURP)
    slipper(0, 38); p.big(30, 30, FONT['?'], ORG, 3)


def fogged_mirror(p):
    p.rrect((4, 1, 43, 37), 5, GOLD); p.rrect((7, 4, 40, 34), 3, LGREY)    # fog, and a hand's wipe through it
    p.line([(13, 25), (32, 13)], SKY, 14); p.circle(13, 25, 6, SKY); p.circle(33, 13, 6, SKY)
    p.circle(23, 19, 6, TAN); p.chord((16, 10, 30, 25), 180, 360, BRN); eyes(p, 23, 19, 2); p.rect((22, 22, 24, 22), RED)
    p.circle(12, 10, 4, WHT); p.circle(12, 10, 3, LGREY); p.dots(((11, 9), (13, 9), (11, 11), (12, 12), (13, 11)), WHT)   # a smile drawn in it
    p.line([(33, 26), (33, 32)], WHT, 2); p.line([(37, 22), (37, 28)], WHT, 2)
    p.rect((0, 39, 47, 41), WHT); p.rect((0, 42, 47, 47), TEAL); p.rrect((3, 30, 10, 40), 1, RED); p.line([(5, 30), (3, 22)], GRN, 2); p.line([(8, 30), (10, 23)], BLUE, 2); p.rect((38, 34, 44, 40), PURP); p.rect((40, 32, 42, 33), INK)


def contact_lenses(p):
    p.poly([(0, 14), (9, 5), (22, 3), (34, 9), (40, 16), (30, 24), (16, 26), (6, 22)], WHT); p.circle(20, 14, 9, GRN); p.circle(20, 14, 4, INK); p.rect((16, 9, 18, 11), WHT)
    p.line([(0, 13), (9, 4), (22, 2), (34, 8), (41, 15)], DBRN, 3)
    for a, b in (((6, 4), (3, 0)), ((14, 1), (13, 0)), ((27, 3), (30, 0)), ((35, 7), (39, 3))): p.line([a, b], DBRN, 2)
    p.poly([(47, 21), (38, 18), (32, 22), (35, 28), (47, 36)], BRN); p.poly([(47, 23), (38, 20), (34, 22), (36, 26), (47, 33)], TAN); p.chord((26, 14, 37, 27), 60, 240, LBLUE); p.arc((26, 14, 37, 27), 60, 240, BLUE, 2)   # a lens on a fingertip
    p.rect((0, 32, 47, 47), PURP); p.rrect((3, 34, 44, 46), 5, LPURP)
    for x, c, ch in ((12, TEAL, 'L'), (35, RED, 'R')): p.circle(x, 40, 6, c); text(p, x - 1, 38, ch, WHT)


def push_ups(p):
    p.rect((0, 0, 19, 16), WHT); p.rect((0, 0, 17, 14), SKY); p.circle(9, 7, 4, YEL); p.rect((0, 31, 47, 33), BRN); p.rect((0, 34, 47, 47), TAN); p.rect((0, 37, 47, 43), PURP); p.rect((0, 40, 47, 40), RED)
    p.line([(6, 36), (22, 29)], INK, 6); p.line([(20, 29), (36, 22)], RED, 8); p.rect((0, 34, 5, 38), ORG)
    p.line([(34, 24), (40, 30), (35, 37)], CREAM, 4); p.rect((34, 35, 40, 38), CREAM); p.circle(42, 17, 5, CREAM); p.chord((35, 10, 48, 22), 170, 340, BRN); p.rect((36, 13, 47, 14), YEL); p.rect((45, 18, 46, 18), INK)
    for x, y in ((32, 8), (46, 26), (28, 14)): p.rect((x, y, x + 1, y + 2), SKY)
    p.rect((6, 45, 20, 46), INK); p.rect((6, 43, 9, 47), INK); p.rect((19, 43, 22, 47), INK)


def feeding_the_cat(p):
    p.rect((0, 36, 47, 47), LGRN)
    p.line([(42, 40), (45, 30), (42, 22)], ORG, 4); p.ell((23, 21, 42, 44), ORG); p.rrect((25, 38, 30, 44), 1, WHT); p.rrect((34, 38, 39, 44), 1, WHT); p.ell((28, 26, 36, 38), WHT)
    p.poly([(22, 14), (23, 4), (29, 9)], ORG); p.poly([(41, 14), (40, 4), (34, 9)], ORG); p.circle(31, 16, 9, ORG); p.rect((30, 8, 32, 11), BRN); p.rect((38, 27, 41, 28), BRN); p.rect((38, 32, 41, 33), BRN)
    p.ell((26, 16, 36, 24), WHT); p.rect((26, 13, 27, 16), INK); p.rect((35, 13, 36, 16), INK); p.rect((30, 17, 32, 18), PINK); p.rect((27, 21, 35, 21), RED)
    p.poly([(2, 38), (19, 38), (21, 46), (0, 46)], RED); p.ell((2, 34, 19, 40), BRN); p.rect((6, 41, 14, 43), WHT)   # its bowl
    p.rect((0, 6, 6, 11), PURP); p.rect((6, 7, 11, 12), TAN); p.poly([(8, 9), (17, 9), (19, 17), (12, 18)], BLUE)   # a scoop is tipped
    for x, y in ((14, 20), (11, 23), (15, 25), (9, 28), (13, 30)): p.rect((x, y, x + 1, y + 1), BRN)


def searching_for_card(p):
    p.rect((0, 38, 47, 47), TAN); p.arc((13, 6, 34, 34), 180, 360, DBRN, 3)
    p.poly([(5, 21), (42, 21), (45, 44), (2, 44)], ORG); p.ell((5, 17, 42, 25), DBRN); p.rrect((9, 30, 30, 42), 2, BRN); p.rect((9, 30, 30, 32), GOLD)   # an open bag
    p.poly([(16, 0), (25, 0), (28, 18), (28, 22), (20, 22), (19, 18)], TEAL); p.rect((20, 17, 28, 23), CREAM); p.rect((5, 22, 42, 23), ORG)
    p.poly([(33, 25), (44, 27), (42, 36), (31, 34)], BLUE); p.poly([(33, 27), (44, 29), (44, 30), (33, 28)], WHT); p.rect((34, 31, 36, 32), YEL)   # the card is in the side pocket
    p.rect((31, 34, 43, 41), BRN); text(p, 3, 3, '?', RED, 3); text(p, 35, 2, '?', PURP, 3)
    p.circle(5, 41, 3, GREY); p.circle(5, 41, 1, TAN); p.rect((8, 45, 15, 46), GREY)


def unplugging_phone(p):
    p.rect((0, 0, 47, 3), BRN); p.rrect((8, 1, 31, 32), 3, INK); p.rect((10, 4, 29, 28), SKY); p.rect((13, 10, 25, 20), WHT); p.rect((26, 13, 27, 17), WHT); p.rect((14, 11, 24, 19), GRN); p.poly([(20, 11), (16, 16), (19, 16), (18, 19), (23, 14), (20, 14)], YEL)
    text(p, 13, 23, '100', NAVY); p.rect((17, 30, 22, 30), GREY)
    p.rect((18, 35, 21, 37), GREY); p.rrect((15, 37, 24, 44), 1, WHT); p.line([(19, 44), (19, 47)], WHT, 3)   # the plug is out
    p.rect((38, 34, 47, 47), RED); p.rrect((22, 36, 39, 46), 3, TAN); p.rrect((13, 38, 25, 41), 1, TAN); p.rrect((14, 42, 25, 45), 1, TAN); p.rect((14, 41, 24, 41), BRN)
    for a, b in (((13, 34), (10, 37)), ((25, 34), (28, 34))): p.line([a, b], ORG, 2)
    p.rect((38, 8, 47, 24), WHT); p.circle(43, 16, 4, LGREY); p.rect((41, 15, 41, 16), INK); p.rect((45, 15, 45, 16), INK)   # the socket


def combing_hair(p):
    p.rect((0, 40, 47, 47), PURP); p.ell((9, 2, 36, 32), BRN); p.rect((9, 16, 36, 40), BRN); p.rect((18, 27, 27, 38), CREAM); p.poly([(5, 47), (10, 37), (35, 37), (40, 47)], YEL); p.ell((18, 32, 27, 40), CREAM)
    p.ell((13, 8, 32, 31), CREAM); p.chord((12, 3, 34, 22), 180, 330, BRN); eyes(p, 22, 19, 5); p.rect((20, 26, 25, 27), RED); p.rect((14, 22, 16, 23), PINK); p.rect((29, 22, 31, 23), PINK)
    for x in (11, 34): p.line([(x, 18), (x, 38)], DBRN, 1)
    p.rect((33, 14, 45, 18), RED); [p.rect((x, 19, x, 23), RED) for x in range(33, 42, 2)]; p.rrect((40, 14, 47, 22), 2, CREAM); p.rect((43, 23, 47, 47), YEL); p.rect((43, 20, 47, 23), CREAM)   # a comb and the hand with it
    p.rect((0, 0, 3, 39), WHT); p.rect((2, 0, 3, 39), LBLUE)


def school_drop_off(p):
    p.rect((0, 34, 47, 47), LGRN); p.poly([(18, 32), (29, 32), (36, 47), (11, 47)], CREAM)
    p.rect((3, 13, 44, 33), CORAL); p.poly([(1, 13), (23, 3), (24, 3), (46, 13)], RED); p.circle(23, 11, 3, WHT); p.rect((23, 9, 23, 11), INK); p.rect((19, 21, 28, 33), BRN)
    for x in (6, 12, 32, 38): p.rect((x, 17, x + 3, 21), SKY); p.rect((x, 25, x + 3, 29), SKY)
    p.rect((23, 0, 23, 3), INK); p.rect((24, 0, 30, 2), YEL)
    person(p, 17, 45, 27, DBRN, PURP, True); person(p, 32, 45, 19, INK, BLUE, False); p.rrect((29, 34, 35, 40), 1, YEL); p.line([(21, 30), (26, 37), (29, 37)], TAN, 2)


def waiting_for_shuttle(p):
    p.rect((0, 33, 47, 38), LGREY); p.rect((0, 39, 47, 47), DGREY); p.rect((2, 43, 11, 44), WHT); p.rect((20, 43, 29, 44), WHT); p.rect((38, 43, 47, 44), WHT)
    p.rrect((21, 14, 51, 38), 3, YEL); p.rect((24, 18, 31, 26), LBLUE); p.rect((34, 18, 40, 24), LBLUE); p.rect((43, 18, 47, 24), LBLUE); p.rect((21, 29, 47, 31), ORG); p.rect((21, 32, 23, 34), WHT)   # it is here
    for x in (29, 43): p.circle(x, 38, 4, INK); p.circle(x, 38, 1, WHT)
    p.rect((17, 6, 18, 38), INK); p.rrect((13, 1, 22, 11), 2, RED); p.rect((15, 3, 20, 8), WHT); p.rect((16, 4, 19, 6), BLUE)
    p.rect((4, 30, 7, 39), NAVY); p.rect((9, 30, 12, 39), NAVY); p.rrect((3, 18, 13, 31), 2, GRN); p.circle(8, 13, 5, TAN); p.chord((2, 6, 14, 18), 180, 360, BRN); p.rect((11, 13, 11, 14), INK)
    p.line([(10, 21), (13, 27)], TAN, 2); p.rrect((0, 22, 5, 31), 1, PURP)


def shoehorn(p):
    p.rect((0, 40, 47, 47), GOLD); p.rect((0, 45, 47, 47), GRN)
    p.poly([(12, 0), (28, 0), (26, 14), (14, 14)], NAVY); p.rect((15, 14, 25, 21), WHT); p.rect((15, 16, 25, 17), RED); p.poly([(15, 20), (25, 20), (31, 28), (14, 28)], WHT)
    p.poly([(9, 21), (14, 24), (25, 24), (34, 30), (44, 32), (46, 38), (9, 38)], BRN); p.rect((8, 37, 47, 40), INK); p.rect((8, 40, 16, 42), INK); p.poly([(35, 31), (44, 32), (46, 37), (37, 37)], DBRN)
    for x, y in ((26, 25), (29, 27), (32, 29)): p.line([(x - 2, y + 2), (x + 1, y - 1)], CREAM, 2)
    p.line([(11, 27), (5, 3)], TEAL, 4); p.poly([(8, 22), (13, 20), (15, 31), (11, 32)], TEAL); p.rrect((1, 2, 10, 10), 2, TAN); p.rect((0, 0, 7, 4), PURP)   # behind the heel
    p.rrect((36, 6, 47, 24), 1, ORG); p.rect((38, 8, 47, 11), YEL); p.rect((38, 14, 47, 17), YEL)


def bread_hanger(p):
    p.rect((0, 0, 2, 47), WHT); p.rect((45, 0, 47, 47), WHT); p.rect((0, 42, 47, 47), TAN); p.rect((8, 43, 39, 47), RED)
    p.rect((7, 0, 20, 14), DGRN); p.rect((27, 0, 40, 14), DGRN); p.rect((21, 0, 26, 6), GOLD)
    p.poly([(16, 27), (18, 11), (21, 11), (22, 27)], TAN); p.poly([(23, 27), (25, 9), (28, 9), (29, 27)], TAN); p.line([(19, 14), (20, 24)], BRN, 1); p.line([(26, 12), (25, 24)], BRN, 1)
    p.rect((28, 17, 47, 19), GOLD); p.rrect((38, 14, 47, 23), 2, GOLD); p.arc((17, 17, 32, 36), 180, 360, RED, 2)   # over the door's handle
    p.poly([(12, 24), (35, 24), (33, 40), (14, 40)], WHT); p.rect((12, 27, 35, 29), RED); p.ell((19, 31, 28, 38), TAN); p.rect((22, 34, 25, 34), BRN)   # a cloth bag of loaves
    p.poly([(0, 33), (8, 33), (7, 44), (0, 44)], BRN); p.circle(3, 28, 5, GRN); p.rect((3, 30, 4, 32), GRN)


def checking_weather(p):
    p.rect((0, 34, 47, 47), LPURP); p.poly([(0, 47), (0, 30), (10, 22), (14, 26), (14, 47)], TAN); p.rrect((33, 24, 41, 28), 2, TAN); p.rrect((33, 30, 41, 34), 2, TAN)
    p.rrect((9, 1, 38, 46), 4, INK); p.rect((11, 5, 36, 42), BLUE); p.circle(19, 12, 5, YEL)
    p.circle(23, 16, 4, WHT); p.circle(28, 13, 5, WHT); p.rect((22, 15, 33, 19), WHT); [p.line([(x, 21), (x - 1, 24)], SKY, 1) for x in (23, 27, 31)]
    text(p, 14, 23, '18', WHT); p.rect((11, 31, 36, 42), NAVY)
    for x, c in ((13, YEL), (20, GREY), (27, YEL)): p.rect((x, 33, x + 5, 37), c); p.rect((x + 1, 39, x + 4, 40), CORAL)
    p.rect((20, 44, 27, 44), WHT); p.rrect((9, 32, 14, 47), 2, TAN)
    for x, y in ((3, 4), (43, 3), (4, 15), (42, 14)): p.rect((x, y, x + 1, y + 3), BLUE)


def bird(p, x, y, c, wing, s=1):                                           # standing, its feet at y; s: the way it looks
    p.ell((x - 6, y - 10, x + 5, y - 1), c); p.circle(x + s * 4, y - 11, 3, c); p.poly([(x - s * 4, y - 7), (x - s * 11, y - 9), (x - s * 10, y - 5)], wing); p.ell((x - 4, y - 8, x + 2, y - 3), wing)
    p.rect((min(x + s * 7, x + s * 8), y - 11, max(x + s * 7, x + s * 8), y - 10), ORG); p.dot(x + s * 5, y - 12, INK); p.rect((x - 1, y - 1, x - 1, y), INK); p.rect((x + 2, y - 1, x + 2, y), INK)


def feeding_birds(p):
    p.rect((0, 40, 47, 47), GRN); p.circle(42, 5, 8, YEL)
    p.line([(0, 9), (22, 13), (36, 12)], BRN, 3); p.circle(4, 5, 4, GRN); p.circle(12, 6, 3, GRN); bird(p, 24, 11, PINK, DRED, -1)
    p.poly([(0, 26), (13, 24), (25, 27), (29, 31), (22, 34), (0, 36)], TAN); p.rect((0, 24, 6, 38), RED); p.ell((13, 22, 25, 28), GOLD)   # a palm of seeds
    for x, y in ((27, 34), (30, 38), (24, 38), (20, 42), (34, 44)): p.rect((x, y, x + 1, y + 1), GOLD)
    bird(p, 38, 30, BLUE, NAVY, -1); p.rect((31, 30, 47, 32), BRN); bird(p, 11, 46, RED, DRED); bird(p, 41, 46, WHT, SKY, -1)


def buttoning_shirt(p):
    p.poly([(8, 4), (39, 4), (47, 12), (47, 47), (0, 47), (0, 12)], SKY); p.poly([(17, 0), (30, 0), (24, 14), (23, 14)], TAN); p.rect((20, 13, 27, 47), LBLUE); p.rect((20, 13, 20, 47), BLUE); p.rect((27, 13, 27, 47), BLUE)
    p.poly([(16, 0), (23, 12), (16, 19), (9, 5)], WHT); p.poly([(31, 0), (24, 12), (31, 19), (38, 5)], WHT)
    for y in (18, 27, 36, 44): p.circle(23, y, 1, RED)
    p.rrect((33, 22, 43, 32), 1, BLUE); p.rect((35, 20, 36, 27), YEL)     # a pocket and a pencil
    for s in (0, 1):
        f = lambda x: 47 - x if s else x
        p.poly([(f(0), 34), (f(8), 32), (f(10), 41), (f(0), 45)], WHT); p.poly([(f(9), 32), (f(17), 32), (f(21), 34), (f(21), 38), (f(16), 41), (f(10), 41)], TAN); p.rect((min(f(17), f(21)), 36, max(f(17), f(21)), 36), BRN); p.rect((min(f(7), f(8)), 35, max(f(7), f(8)), 37), GOLD)


def bed_hair(p):
    p.rrect((1, 12, 46, 44), 6, WHT); p.rect((0, 38, 47, 47), BLUE); p.rect((0, 38, 47, 40), YEL)
    for a, b, c in (((12, 22), (1, 17), (13, 14)), ((12, 15), (4, 4), (18, 10)), ((16, 11), (15, 0), (23, 9)), ((21, 10), (28, 0), (28, 9)), ((27, 10), (41, 3), (34, 14)), ((33, 14), (47, 16), (34, 22)), ((12, 26), (3, 28), (13, 19)), ((34, 26), (45, 28), (33, 19))): p.poly([a, b, c], ORG)
    p.circle(23, 20, 12, ORG); p.ell((13, 14, 33, 36), CREAM); p.poly([(13, 20), (17, 12), (21, 18), (24, 12), (27, 18), (31, 12), (33, 20), (31, 14), (15, 14)], ORG)
    p.rect((16, 22, 20, 25), WHT); p.rect((26, 22, 30, 25), WHT); p.rect((16, 21, 20, 22), PURP); p.rect((26, 21, 30, 22), PURP); p.rect((18, 23, 19, 25), INK); p.rect((27, 23, 28, 25), INK)   # half asleep
    p.rect((21, 31, 25, 31), RED); p.rect((15, 28, 17, 29), PINK); p.rect((29, 28, 31, 29), PINK); p.rect((16, 36, 30, 38), TEAL); p.rect((6, 43, 9, 45), YEL); p.rect((22, 43, 25, 45), YEL); p.rect((38, 43, 41, 45), YEL)


def airing_the_room(p):
    p.rect((10, 2, 37, 34), WHT); p.rect((12, 4, 35, 34), SKY); p.circle(29, 10, 4, YEL); p.rect((12, 25, 35, 33), LGRN); p.rect((16, 19, 17, 27), BRN); p.circle(16, 16, 4, GRN)
    for s in (0, 1):                                                       # both sashes stand open
        f = lambda x: 47 - x if s else x
        p.poly([(f(11), 3), (f(1), 0), (f(1), 39), (f(11), 34)], WHT); p.poly([(f(9), 6), (f(3), 4), (f(3), 17), (f(9), 17)], LBLUE); p.poly([(f(9), 20), (f(3), 20), (f(3), 35), (f(9), 31)], LBLUE)
    p.rect((0, 40, 47, 47), BRN); p.rect((8, 33, 39, 36), WHT); p.poly([(14, 31), (33, 31), (35, 45), (12, 45)], RED); p.rect((13, 41, 34, 42), YEL)   # a quilt over the sill
    for x, y in ((17, 34), (23, 34), (29, 34), (20, 38), (26, 38)): p.rect((x, y, x + 1, y + 1), YEL)
    for y, x0 in ((14, 18), (19, 20), (23, 16)): p.line([(x0, y), (x0 + 6, y - 1), (x0 + 14, y + 1)], TEAL, 1)   # a breeze


BACK = {'snooze-button': NAVY, 'morning-stretch': CORAL, 'opening-curtains': CREAM, 'face-washing': SKY, 'getting-dressed': LGRN,
        'making-breakfast': TEAL, 'waking-up': LPURP, 'finding-slippers': TAN, 'fogged-mirror': LPURP, 'contact-lenses': TAN, 'push-ups': TEAL,
        'feeding-the-cat': SKY, 'searching-for-card': LBLUE, 'unplugging-phone': LPURP, 'combing-hair': SKY, 'school-drop-off': SKY,
        'waiting-for-shuttle': SKY, 'shoehorn': LPURP, 'bread-hanger': TEAL, 'checking-weather': LGREY, 'feeding-birds': SKY,
        'buttoning-shirt': PURP, 'bed-hair': LPURP, 'airing-the-room': PURP}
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


if __name__ == '__main__': main(sys.argv[1] if len(sys.argv) > 1 else 'LevelSources/morning')

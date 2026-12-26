"""Draws the Mother's Day theme's levels (LevelSources/mothers-day), one pixel per cube.

Twenty-four things of a Mother's Day, each on a 48 x 48 board: carnations in paper, breakfast in bed, a card made with
crayons, flowers of handprints, a macaroni necklace, a cake that says MOM, a drawing on the fridge, a page of May, a walk
hand in hand, a story at bedtime, and mothers of the animals with their young.

All of them are this project's own: drawn from simple shapes only (no outside artwork, no brand, logo or character); the
levels are played by measured difficulty, not in this order. The bunch of roses is Valentine's Day's level, the ceramic
mug, the perfume and the photo frame the gifts', the family, the teapot and the ball of yarn the emojis': no name here is
another level's.

Colours too close together merge into one when a picture is made into a level, so the script stops if any two colours
of a picture are nearer than MIN_DISTANCE (RGB). The drawing tools are the Birthday theme's (draw_birthday.py).

    python3 Tools/level-art/draw_mothers_day.py LevelSources/mothers-day

Needs Pillow.
"""
import itertools, math, os, sys
from PIL import Image, ImageDraw

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import draw_birthday as party
from draw_birthday import (RED, DRED, PINK, DPINK, LPINK, GOLD, DGOLD, YEL, GRN, DGRN, LGRN, MINT, BRN, DBRN, TAN, SKY, BLUE, NAVY,
                           LBLUE, PURP, DPURP, LPURP, TEAL, GREY, DGREY, LGREY, INK, WHT, ORG, MIN_DISTANCE, rgb)

SIZE = 48
CREAM, CORAL = '#ffe3b0', '#ff8a70'
NAMES = {'carnations': 'Carnations in Paper', 'breakfast-in-bed': 'Breakfast in Bed', 'crayon-card': 'Crayon Card for Mom',
         'handprint-flowers': 'Handprint Flowers', 'macaroni-necklace': 'Macaroni Necklace', 'mom-cake': 'Cake for Mom',
         'fridge-drawing': 'Drawing on the Fridge', 'second-sunday': 'Second Sunday of May', 'hand-in-hand': 'Walking Hand in Hand',
         'bedtime-story': 'Bedtime Story', 'moms-mug': "Mom's Morning Mug", 'tea-for-mom': 'Tea for Mom and Me',
         'moms-apron': "Mom's Pocket Apron", 'rocking-chair': "Grandma's Rocking Chair", 'knitting-basket': 'Knitting Basket',
         'crib-mobile': 'Crib Under a Mobile', 'pram-in-the-park': 'Pram in the Park', 'hen-and-chicks': 'Mother Hen and Chicks',
         'duck-family': 'Mother Duck and Ducklings', 'kangaroo-joey': 'Kangaroo and Joey', 'elephant-calf': 'Elephant and Her Calf',
         'bear-cub': 'Mother Bear and Cub', 'nestlings': 'Feeding the Nestlings', 'cat-and-kittens': 'Cat and Her Kittens'}
ORDER = list(NAMES)
HEART = ('.##.##.', '#######', '#######', '.#####.', '..###..', '...#...')
M, O = ('#...#', '##.##', '#.#.#', '#...#', '#...#'), ('.###.', '#...#', '#...#', '#...#', '.###.')


class Pic(party.Pic):
    def __init__(self, bg):
        self.im = Image.new('RGBA', (SIZE, SIZE), rgb(bg)); self.d = ImageDraw.Draw(self.im)
    def big(self, x, y, rows, c, k):                                       # a little drawing, k x k to a '#'
        for j, row in enumerate(rows):
            for i, ch in enumerate(row):
                if ch == '#': self.rect((x + i * k, y + j * k, x + i * k + k - 1, y + j * k + k - 1), c)
    def mom(self, x, y, cs, k=1):
        for i, rows in enumerate((M, O, M)): self.big(x + i * 6 * k, y, rows, cs[i % len(cs)], k)
    def daisy(self, x, y, c, eye):
        for dx, dy in ((-2, 0), (2, 0), (0, -2), (0, 2)): self.rect((x + dx - (dx == 0), y + dy - (dy == 0), x + dx + (dx == 0), y + dy + (dy == 0)), c)
        self.rect((x - 1, y - 1, x + 1, y + 1), c); self.dot(x, y, eye)
    def eye(self, x, y): self.rect((x, y, x + 1, y + 2), INK); self.dot(x, y, WHT)


def carnation(p, x, y, r, c, d):                                           # a ruffled head: notches round it, folds in it
    p.circle(x, y, r, c)
    for i in range(9):
        a = i * 2 * math.pi / 9 - math.pi / 2; p.circle(round(x + r * math.cos(a)), round(y + r * math.sin(a)), 1, c)
    for dx, dy in ((-3, -2), (0, -3), (3, -2), (-2, 1), (2, 1)): p.line([(x + dx - 1, y + dy), (x + dx, y + dy + 1), (x + dx + 1, y + dy)], d)


def carnations(p):
    for x, y in ((10, 15), (38, 15), (17, 8), (31, 8), (24, 17)): p.line([(x, y), (24, 40)], DGRN, 2)
    for x, y in ((7, 24), (41, 24), (13, 26), (35, 26)): p.ell((x - 3, y - 2, x + 3, y + 1), GRN)
    carnation(p, 9, 14, 5, PINK, DPINK); carnation(p, 39, 14, 5, PINK, DPINK)
    carnation(p, 17, 8, 5, WHT, PINK); carnation(p, 31, 8, 5, WHT, PINK); carnation(p, 24, 17, 6, RED, DRED)
    p.poly([(8, 25), (24, 30), (40, 25), (28, 46), (20, 46)], TAN); p.poly([(8, 25), (24, 30), (23, 46), (20, 46)], CREAM)   # the paper
    p.bow(24, 38, 6, DPINK, DRED)


def breakfast_in_bed(p):
    p.rect((0, 0, 47, 20), BRN); p.rect((0, 0, 47, 2), DBRN)               # the headboard
    for x in (11, 23, 35): p.rect((x, 3, x + 1, 20), DBRN)
    p.rrect((3, 9, 21, 22), 4, WHT); p.rrect((26, 9, 44, 22), 4, WHT)      # pillows
    p.rect((0, 21, 47, 47), LPURP)
    for y in range(24, 48, 8):
        for x in range(3 + (y // 8 % 2) * 4, 48, 8): p.rect((x, y, x + 1, y + 1), PURP)   # the quilt
    p.rrect((5, 25, 42, 44), 2, GOLD); p.rect((7, 27, 40, 42), CREAM)      # the tray
    p.circle(16, 35, 7, SKY); p.circle(16, 35, 5, WHT); p.ell((12, 33, 17, 38), WHT); p.circle(15, 35, 2, ORG)   # a fried egg
    p.rrect((25, 28, 32, 34), 2, BRN); p.rect((26, 30, 31, 34), TAN)       # toast
    p.rect((27, 37, 33, 41), RED); p.rect((34, 38, 35, 40), RED); p.rect((28, 37, 32, 37), DBRN)   # a cup
    p.rect((36, 34, 38, 40), SKY); p.rect((37, 32, 37, 34), GRN); p.daisy(37, 31, PINK, ORG)


def crayon_card(p):
    p.rect((0, 0, 47, 47), TAN)
    p.poly([(5, 5), (36, 2), (39, 41), (8, 44)], WHT)                      # the folded sheet
    p.big(12, 8, HEART, RED, 3); p.big(15, 11, ('.#.#.', '#####', '.###.', '..#..'), PINK, 3)
    p.mom(13, 30, (BLUE, ORG, GRN))
    p.line([(12, 38), (18, 37), (24, 38), (30, 36), (34, 37)], PURP)       # a wavy line
    for x, y, c in ((9, 27, GRN), (34, 26, ORG), (32, 7, BLUE), (9, 9, PURP)): p.rect((x, y, x + 1, y + 1), c)
    for x, y, c in ((41, 6, BLUE), (41, 24, GRN)):                         # crayons
        p.rect((x, y + 3, x + 3, y + 14), c); p.rect((x + 1, y, x + 2, y + 2), c); p.rect((x, y + 5, x + 3, y + 5), INK); p.rect((x, y + 12, x + 3, y + 12), INK)


def handprint(p, x, y, c, flip=1):                                         # a small open hand, its palm's middle at (x, y)
    p.ell((x - 5, y - 4, x + 5, y + 6), c)
    for dx, top in ((-4, -10), (-1, -13), (2, -12), (5, -9)): p.rrect((x + dx * flip - 1, y + top, x + dx * flip + 1, y), 1, c)
    p.line([(x - 4 * flip, y + 3), (x - 9 * flip, y - 2)], c, 3)


def handprint_flowers(p):
    p.rect((2, 2, 45, 45), WHT)
    for x0, x1, y0 in ((13, 20, 21), (35, 28, 24)): p.line([(x0, y0), (x1, 36)], GRN, 2)
    p.poly([(13, 28), (5, 24), (7, 30)], GRN); p.poly([(34, 31), (42, 28), (40, 33)], GRN)
    handprint(p, 13, 17, RED); handprint(p, 34, 19, BLUE, -1)
    p.big(10, 15, HEART, YEL, 1); p.big(31, 17, HEART, YEL, 1)
    p.poly([(11, 34), (37, 34), (35, 43), (13, 43)], ORG); p.rect((10, 33, 38, 35), BRN)   # the pot
    p.mom(16, 37, (WHT,))
    for x, y in ((5, 5), (41, 5), (5, 40), (41, 40)): p.rect((x, y, x + 1, y + 1), PURP)


def macaroni_necklace(p):
    p.rrect((3, 8, 44, 45), 3, DPURP); p.rrect((5, 10, 42, 43), 2, LPURP)  # the box it lies in
    p.arc((10, -8, 37, 37), 15, 165, DBRN)
    cs = (YEL, RED, YEL, TEAL, YEL, ORG, YEL, RED, YEL, TEAL, YEL)
    for i, c in enumerate(cs):
        a = math.radians(172 - i * 16.4); x, y = round(23.5 + 14 * math.cos(a)), round(14 + 21 * math.sin(a))
        p.ell((x - 2, y - 2, x + 2, y + 2), c); p.dot(x, y, DBRN)
    p.big(20, 37, HEART, DPINK, 1)
    p.rect((8, 0, 39, 7), PINK); p.rect((22, 0, 25, 7), WHT); p.bow(24, 5, 7, WHT, RED)   # the lid's ribbon
    p.dots([(12, 3), (17, 5), (31, 3), (36, 5)], WHT)


def mom_cake(p):
    p.rect((0, 40, 47, 47), TEAL)
    p.rect((21, 36, 26, 43), WHT); p.rect((13, 43, 34, 45), WHT); p.rect((3, 34, 44, 36), WHT)   # the stand
    p.rect((6, 17, 41, 33), PINK); p.rect((6, 17, 41, 19), CREAM)
    for i, x in enumerate(range(6, 41, 4)): p.rect((x, 20, x + 1, 21 + i % 2 * 2), CREAM)
    p.mom(15, 25, (RED,))
    p.rect((6, 32, 41, 33), DPINK)
    for x in (10, 38): p.big(x - 2, 25, ('.#.#.', '#####', '.###.', '..#..'), WHT, 1)
    for x, c in ((11, YEL), (24, RED), (37, YEL)):                         # sugar flowers on top
        p.ell((x - 6, 13, x - 1, 16), GRN); p.ell((x + 1, 13, x + 6, 16), GRN)
        p.circle(x, 11, 3, c)
        for i in range(6): p.circle(round(x + 3 * math.cos(i * math.pi / 3)), round(11 + 3 * math.sin(i * math.pi / 3)), 1, c)
        p.circle(x, 11, 1, ORG)


def fridge_drawing(p):
    p.rrect((5, 1, 42, 46), 3, LGREY); p.rect((5, 14, 42, 15), DGREY); p.rect((8, 5, 9, 11), DGREY); p.rect((8, 18, 9, 28), DGREY)   # the fridge
    p.rect((8, 46, 12, 47), INK); p.rect((35, 46, 39, 47), INK)
    p.rect((13, 18, 39, 42), WHT)
    p.rect((14, 37, 38, 41), GRN); p.circle(35, 22, 2, YEL)                # the drawing: mom, a child and the sun
    p.poly([(20, 27), (15, 37), (25, 37)], RED); p.circle(20, 25, 3, TAN); p.arc((16, 20, 24, 28), 180, 360, DBRN, 2)
    p.rect((29, 31, 33, 36), BLUE); p.circle(31, 29, 2, TAN); p.rect((29, 26, 33, 27), DBRN)
    p.line([(24, 32), (28, 33)], INK); p.line([(18, 38), (18, 40)], INK); p.line([(22, 38), (22, 40)], INK); p.line([(30, 37), (30, 40)], INK); p.line([(32, 37), (32, 40)], INK)
    for x, c in ((14, RED), (37, BLUE)): p.rect((x, 16, x + 1, 19), c)     # magnets
    p.big(18, 4, HEART, RED, 1); p.rect((29, 5, 36, 10), YEL); p.rect((31, 7, 34, 7), DGREY); p.rect((31, 9, 33, 9), DGREY)


def second_sunday(p):
    p.rrect((4, 5, 43, 45), 2, WHT); p.rect((4, 5, 43, 15), GRN)
    for x in (12, 23, 34): p.rect((x, 2, x + 1, 8), DGREY)                 # rings
    p.big(14, 9, ('#...#', '##.##', '#.#.#', '#...#', '#...#'), WHT, 1); p.big(21, 9, ('.###.', '#...#', '#####', '#...#', '#...#'), WHT, 1); p.big(28, 9, ('#...#', '.#.#.', '..#..', '..#..', '..#..'), WHT, 1)
    for r in range(5):
        for c in range(7):
            if (r == 0 and c < 5) or (r == 4 and c > 5): continue
            x, y = 7 + c * 5, 18 + r * 5
            p.rect((x, y, x + 2, y + 2), RED if c == 6 else SKY)           # the days, Sundays last
    p.big(35, 22, HEART, DPINK, 1); p.dot(38, 24, WHT)                     # the second one
    p.daisy(8, 19, YEL, ORG); p.daisy(17, 19, PINK, ORG)


def person(p, x, y, h, hair, dress, long):                                 # seen from behind; its feet at y
    w = h // 6
    p.rect((x - w, y - 5, x - w + 1, y), TAN); p.rect((x + w - 1, y - 5, x + w, y), TAN)
    p.poly([(x - w, y - h + 9), (x + w, y - h + 9), (x + w + 3, y - 4), (x - w - 3, y - 4)], dress)
    p.circle(x, y - h + 5, 4 if h > 24 else 3, hair)
    if long: p.rect((x - 3, y - h + 5, x + 3, y - h + 14), hair)


def hand_in_hand(p):
    p.rect((0, 0, 47, 28), CORAL); p.circle(24, 26, 11, YEL)               # the evening sun
    p.rect((0, 27, 47, 47), GRN); p.poly([(17, 27), (31, 27), (42, 47), (6, 47)], CREAM)   # the path
    for x, y, r in ((4, 20, 6), (43, 19, 7)): p.rect((x - 1, y, x + 1, 30), DBRN); p.circle(x, y - 3, r, DGRN)
    person(p, 19, 43, 31, DBRN, DPURP, True); person(p, 35, 43, 20, INK, RED, False)
    p.line([(23, 24), (29, 33), (33, 33)], TAN, 2)
    for x, y in ((3, 36), (7, 32), (42, 34), (45, 41), (2, 44)): p.rect((x, y, x + 1, y + 1), PINK)


def bedtime_story(p):
    p.rect((3, 3, 26, 24), DBRN); p.rect((5, 5, 24, 22), BLUE); p.circle(15, 13, 6, YEL); p.circle(18, 11, 5, BLUE)   # the moon
    p.dots([(7, 7), (21, 18), (8, 19), (22, 7), (12, 20)], WHT); p.rect((14, 5, 15, 5), DBRN)
    p.poly([(33, 6), (41, 6), (45, 16), (29, 16)], ORG); p.rect((36, 17, 38, 27), DGREY); p.rect((32, 27, 42, 28), DGREY)   # the lamp
    p.rect((28, 29, 47, 47), BRN); p.rect((28, 29, 47, 30), DBRN)          # the table
    p.rrect((0, 34, 33, 50), 3, PURP)   # the quilt
    p.poly([(16, 30), (3, 26), (3, 40), (16, 44)], WHT); p.poly([(17, 30), (30, 26), (30, 40), (17, 44)], CREAM)   # the open book
    p.line([(3, 41), (16, 45), (30, 41)], RED, 2)
    p.big(6, 31, HEART, PINK, 1)
    for y in (31, 34, 37): p.line([(20, y + 1), (28, y - 1)], DGREY)
    p.circle(41, 38, 3, GOLD); p.dots([(33, 21), (42, 21)], YEL)


def moms_mug(p):
    p.rect((0, 38, 47, 47), BRN); p.ell((3, 38, 43, 45), TAN)              # the table and the mat
    p.arc((31, 19, 45, 35), 270, 90, TEAL, 3)
    p.rrect((7, 14, 35, 42), 3, TEAL); p.ell((7, 11, 35, 17), WHT); p.ell((9, 12, 33, 16), DBRN)
    p.big(14, 20, HEART, WHT, 2); p.mom(13, 34, (YEL,))
    for x in (13, 21, 29): p.line([(x, 9), (x - 1, 7), (x + 1, 4), (x, 1)], WHT, 2)   # steam
    p.daisy(42, 41, PINK, YEL)


def cup(p, x, y, c):
    p.arc((x + 3, y + 1, x + 10, y + 7), 270, 90, c, 2); p.chord((x - 6, y - 9, x + 6, y + 9), 0, 180, c); p.rect((x - 6, y, x + 6, y), WHT)
    p.rect((x - 8, y + 10, x + 8, y + 11), WHT)


def tea_for_mom(p):
    p.rect((0, 31, 47, 47), PINK)                                          # the cloth
    for x in range(3, 48, 8): p.rect((x, 45, x + 1, 46), DPINK)
    p.rect((0, 31, 47, 33), DPINK)
    p.arc((29, 9, 43, 25), 270, 90, GOLD, 3); p.poly([(13, 20), (3, 9), (7, 8), (17, 15)], GOLD)   # handle and spout
    p.ell((11, 8, 35, 30), PURP); p.ell((16, 5, 30, 12), GOLD); p.circle(23, 4, 2, GOLD); p.rect((16, 28, 30, 30), GOLD)
    p.daisy(18, 18, WHT, YEL); p.daisy(28, 21, WHT, YEL); p.daisy(24, 14, WHT, YEL)
    cup(p, 11, 32, BLUE); cup(p, 35, 32, RED)
    p.bits([(40, 3), (44, 8), (3, 3), (2, 20)], (WHT,))


def moms_apron(p):
    p.rect((0, 3, 47, 4), DBRN); p.rect((22, 2, 25, 6), GREY)              # the rail and the hook
    p.line([(17, 14), (22, 5)], RED, 2); p.line([(30, 14), (25, 5)], RED, 2)   # the neck band
    p.poly([(16, 13), (31, 13), (33, 24), (40, 28), (42, 44), (5, 44), (7, 28), (14, 24)], CORAL)
    p.line([(9, 26), (1, 32), (3, 38)], RED, 2); p.line([(38, 26), (46, 32), (44, 38)], RED, 2)   # ties
    for x, y in ((19, 17), (27, 17), (23, 21), (11, 31), (36, 31), (9, 38), (38, 38)): p.rect((x, y, x + 1, y + 1), WHT)
    p.rrect((14, 29, 33, 40), 2, YEL); p.rect((14, 29, 33, 30), RED); p.big(20, 33, HEART, RED, 1)
    p.rect((17, 22, 18, 28), BRN); p.ell((15, 17, 20, 23), BRN); p.rect((28, 23, 29, 28), DGREY); p.rect((26, 20, 31, 23), DGREY)   # a spoon and a turner
    for x in range(5, 43, 4): p.rect((x, 44, x + 1, 45), RED)


def rocking_chair(p):
    p.rect((0, 38, 47, 47), TAN); p.ell((2, 38, 45, 46), TEAL); p.ell((6, 39, 41, 45), CREAM)   # the rug
    p.arc((5, 14, 43, 44), 25, 155, DBRN, 3)                               # the rocker
    p.line([(14, 6), (16, 42)], DBRN, 3); p.line([(36, 27), (35, 41)], DBRN, 3)
    for x in (12, 18): p.rect((x, 5, x + 1, 26), BRN)
    p.rrect((10, 3, 22, 8), 2, DBRN); p.rect((11, 13, 21, 14), DBRN); p.rect((11, 19, 21, 20), DBRN)
    p.rect((14, 27, 38, 30), DBRN); p.rect((18, 18, 38, 20), DBRN); p.rect((35, 18, 37, 29), DBRN)   # seat and arm
    p.rrect((17, 23, 36, 27), 1, RED); p.rrect((15, 10, 22, 22), 2, RED); p.rect((17, 13, 18, 14), YEL); p.rect((19, 18, 20, 19), YEL)   # cushions
    p.rect((30, 1, 45, 14), GOLD); p.rect((32, 3, 43, 12), SKY); p.big(34, 5, HEART, DPINK, 1)   # a picture on the wall
    p.circle(28, 22, 3, PURP); p.dots([(27, 21), (28, 22), (29, 23)], WHT)


def yarn(p, x, y, r, c, d):
    p.circle(x, y, r, c); p.arc((x - r, y - r - 4, x + r, y + r - 4), 20, 160, d); p.arc((x - r - 4, y - r, x + r - 4, y + r), 290, 70, d); p.arc((x - r + 3, y - r + 3, x + r + 3, y + r + 3), 180, 280, d)


def knitting_basket(p):
    p.rect((0, 41, 47, 47), DGREY)
    p.arc((7, 3, 40, 46), 180, 360, DBRN, 2)                               # the handle
    p.line([(9, 6), (29, 27)], LGREY, 2); p.line([(39, 6), (18, 27)], LGREY, 2); p.circle(9, 6, 2, RED); p.circle(39, 6, 2, RED)   # needles
    yarn(p, 14, 21, 7, PINK, DPINK); yarn(p, 34, 21, 7, TEAL, WHT); yarn(p, 24, 17, 7, YEL, ORG)
    p.poly([(5, 25), (43, 25), (38, 44), (10, 44)], TAN); p.rect((4, 24, 44, 27), BRN)
    for j, y in enumerate(range(29, 44, 3)):
        for x in range(8 + (j % 2) * 3, 40, 6): p.rect((x, y, x + 2, y + 1), BRN)
    p.line([(33, 27), (35, 35), (41, 40), (45, 40)], TEAL)
    p.rect((0, 46, 47, 47), DGREY)


def crib_mobile(p):
    p.rect((6, 2, 41, 3), DBRN); p.rect((23, 0, 24, 3), DBRN)              # the mobile
    for x, y, c, rows in ((8, 9, YEL, party.STAR), (20, 13, RED, HEART), (33, 9, YEL, party.STAR)): p.rect((x + 3, 4, x + 3, y), DGREY); p.big(x, y, rows, c, 1)
    p.rect((3, 22, 5, 46), WHT); p.rect((42, 22, 44, 46), WHT)             # the crib
    p.rrect((6, 31, 41, 42), 2, PURP)
    p.ell((8, 25, 20, 34), WHT); p.circle(15, 29, 4, TAN); p.dots([(13, 29), (17, 29)], INK); p.dot(15, 31, RED); p.dot(15, 25, DBRN)   # the baby
    p.rrect((18, 28, 40, 36), 3, PINK)
    p.rect((3, 36, 44, 37), WHT); p.rect((3, 43, 44, 44), WHT)
    for x in range(9, 42, 5): p.rect((x, 36, x + 1, 44), WHT)
    p.circle(4, 21, 2, GOLD); p.circle(43, 21, 2, GOLD)
    for x, y in ((24, 31), (30, 33), (35, 30)): p.rect((x, y, x + 1, y + 1), WHT)


def pram_in_the_park(p):
    p.rect((0, 36, 47, 47), LGRN); p.rect((0, 41, 47, 44), TAN)
    p.rect((3, 15, 6, 37), BRN); p.circle(5, 11, 10, DGRN); p.circle(8, 6, 2, PINK); p.circle(3, 13, 2, PINK); p.circle(10, 14, 2, PINK)   # a tree in bloom
    p.chord((13, 9, 39, 39), 0, 180, RED); p.d.pieslice((13, 9, 39, 39), 180, 280, fill=rgb(NAVY))   # basket and hood
    for a in (200, 225, 250): p.line([(26, 24), (round(26 + 13 * math.cos(math.radians(a))), round(24 + 14 * math.sin(math.radians(a))))], WHT)
    p.rect((13, 23, 39, 25), WHT); p.line([(39, 24), (44, 16)], DBRN, 2); p.rect((43, 15, 46, 16), DBRN)
    p.circle(32, 21, 3, TAN); p.dot(31, 20, INK); p.dot(33, 20, INK)
    p.big(23, 29, HEART, WHT, 1)
    for x in (18, 34): p.circle(x, 41, 4, INK); p.circle(x, 41, 2, WHT); p.dot(x, 41, RED)
    p.circle(42, 5, 3, YEL)


def chick(p, x, y, look=1):                                                # its feet at y
    p.circle(x, y - 4, 3, YEL); p.circle(x + 2 * look, y - 7, 2, YEL); p.dot(x + 2 * look, y - 8, INK)
    p.rect((x + 5 * look, y - 7, x + 5 * look, y - 7), ORG); p.dots([(x - 1, y), (x + 1, y)], ORG)


def hen_and_chicks(p):
    p.rect((0, 38, 47, 47), GRN)
    p.poly([(9, 22), (2, 8), (9, 9), (12, 5), (18, 18)], DBRN)             # the tail
    p.ell((6, 14, 33, 39), BRN); p.poly([(22, 20), (26, 7), (34, 7), (34, 26)], BRN); p.circle(30, 9, 5, BRN)
    for x in (27, 30, 33): p.circle(x, 3, 1, RED)                          # comb
    p.rect((27, 4, 33, 4), RED); p.poly([(35, 8), (40, 10), (35, 12)], ORG); p.rect((34, 12, 36, 16), RED); p.eye(31, 7)
    p.chord((10, 14, 27, 34), 0, 180, TAN); p.arc((12, 18, 25, 31), 20, 160, DBRN)   # the wing
    p.rect((16, 39, 17, 42), ORG); p.rect((22, 39, 23, 42), ORG)
    chick(p, 8, 45); chick(p, 30, 45); chick(p, 41, 43, -1)
    p.dots([(2, 41), (18, 45), (46, 45), (37, 40)], YEL)


def duck(p, x, y, c, k):                                                   # swimming; its waterline at y
    p.ell((x - 5 * k, y - 4 * k, x + 4 * k, y + 2 * k), c); p.poly([(x - 5 * k, y - 2 * k), (x - 7 * k, y - 4 * k), (x - 3 * k, y - 3 * k)], c)


def duck_family(p):
    p.rect((0, 0, 47, 15), LGRN)
    for x in (3, 7, 46): p.rect((x, 5, x, 17), DGRN); p.rect((x - 1, 2, x + 1, 8), BRN)   # bulrushes
    duck(p, 24, 24, WHT, 3); p.rect((29, 6, 34, 18), WHT); p.circle(32, 8, 5, WHT); p.poly([(36, 7), (42, 9), (36, 11)], ORG); p.eye(33, 6)   # mother
    p.chord((14, 12, 30, 28), 10, 170, LGREY)
    p.rect((0, 29, 47, 47), BLUE)
    for x in (7, 21, 35): duck(p, x, 37, YEL, 1); p.circle(x + 4, 31, 2, YEL); p.rect((x + 7, 31, x + 8, 32), ORG); p.dot(x + 5, 30, INK)
    p.rect((0, 38, 47, 47), BLUE)
    for x, y in ((3, 41), (17, 43), (31, 41), (42, 44), (8, 45)): p.rect((x, y, x + 5, y), WHT)
    p.rect((4, 29, 40, 29), SKY)


def kangaroo_joey(p):
    p.rect((0, 40, 47, 47), ORG); p.circle(8, 9, 5, YEL)
    p.line([(18, 36), (8, 42), (1, 41)], BRN, 5)                           # the tail
    p.ell((13, 18, 34, 43), BRN); p.poly([(20, 24), (22, 10), (32, 10), (33, 28)], BRN)
    p.ell((22, 4, 36, 14), BRN); p.ell((32, 8, 40, 14), BRN); p.ell((20, 0, 24, 9), BRN); p.ell((26, 0, 30, 8), BRN); p.rect((22, 3, 22, 7), PINK); p.rect((28, 2, 28, 6), PINK)
    p.eye(31, 7); p.rect((39, 9, 40, 10), INK)
    p.ell((24, 21, 36, 40), TAN); p.line([(31, 19), (38, 23)], BRN, 3)     # belly and arm
    p.rect((20, 42, 38, 45), BRN); p.rect((20, 45, 38, 45), DBRN)          # the foot
    p.circle(31, 26, 4, DBRN); p.rect((27, 16, 28, 24), DBRN); p.rect((33, 16, 34, 24), DBRN); p.dot(29, 25, WHT); p.dot(33, 25, WHT)
    p.ell((29, 26, 33, 31), TAN); p.rect((31, 27, 31, 27), INK)   # the joey
    p.chord((23, 22, 37, 38), 0, 180, CREAM); p.rect((24, 30, 36, 30), DBRN)   # the pouch
    for x in (43, 45): p.line([(x, 40), (x + 1, 33)], DGRN)


def elephant(p, x, y, k, c, d, ear):                                       # facing right, its feet at y; k: half its height
    p.ell((x - k, y - 2 * k + 2, x + k // 2, y - k // 3), c)
    for dx in (-k + 2, -k // 2, 0): p.rect((x + dx, y - k, x + dx + k // 4, y), c); p.rect((x + dx, y, x + dx + k // 4, y), WHT)
    p.circle(x + k // 2 + 2, y - 2 * k + k // 2 + 1, k // 2 + 1, c)
    p.ell((x - k // 6, y - 2 * k + 2, x + k // 2 + 1, y - k + 1), d); p.ell((x + 1 - k // 6, y - 2 * k + 4, x + k // 2 - 1, y - k), ear)


def elephant_calf(p):
    p.rect((0, 39, 47, 47), LGRN); p.circle(41, 6, 4, YEL)
    elephant(p, 17, 42, 17, GREY, DGREY, PINK)
    p.line([(33, 18), (37, 26), (38, 31)], GREY, 5); p.poly([(30, 22), (36, 25), (31, 25)], WHT); p.eye(29, 14)
    p.line([(0, 22), (1, 30)], DGREY, 2)
    elephant(p, 34, 45, 8, LGREY, DGREY, PINK)
    p.line([(42, 36), (45, 35), (45, 29)], LGREY, 2); p.dot(40, 34, INK); p.dot(40, 33, INK)
    for x, y in ((3, 45), (15, 45), (45, 41)): p.rect((x, y, x + 1, y + 1), RED)


def bear_head(p, x, y, r, c, muzzle):
    for s in (-1, 1): p.circle(x + s * (r - 1), y - r + 1, r // 3 + 1, c); p.circle(x + s * (r - 1), y - r + 1, r // 3 - 1, muzzle)
    p.circle(x, y, r, c); p.ell((x - r // 2, y + 1, x + r // 2, y + r - 1), muzzle); p.rect((x - 1, y + 1, x + 1, y + 2), INK)


def bear_cub(p):
    p.rect((0, 36, 47, 47), DGRN)
    for x, y in ((4, 5), (12, 2), (40, 8), (44, 3), (3, 20)): p.rect((x, y, x + 1, y + 1), WHT)
    p.ell((5, 18, 39, 50), BRN); bear_head(p, 19, 14, 11, BRN, TAN)
    p.line([(13, 13), (15, 14), (16, 13)], INK); p.line([(22, 13), (24, 14), (25, 13)], INK)   # her eyes closed
    p.ell((13, 28, 27, 46), TAN)
    p.ell((26, 30, 44, 50), DBRN); bear_head(p, 34, 26, 7, DBRN, TAN); p.dots([(31, 25), (37, 25)], WHT)
    p.line([(37, 28), (43, 36), (36, 43)], BRN, 5)                         # her arm round the cub
    p.rect((0, 46, 47, 47), DGRN); p.big(38, 13, HEART, RED, 1)


def nestlings(p):
    p.line([(0, 41), (47, 37)], DBRN, 5); p.line([(39, 38), (47, 28)], DBRN, 3)   # the branch
    for x, y in ((43, 24), (4, 35), (45, 45)): p.ell((x - 4, y - 2, x + 3, y + 2), GRN)
    for x in (11, 20, 29): p.rect((x - 1, 24, x + 1, 32), CORAL); p.circle(x, 24, 3, CORAL); p.poly([(x - 3, 17), (x + 3, 17), (x, 23)], YEL); p.poly([(x - 1, 17), (x + 1, 17), (x, 20)], RED); p.dots([(x - 2, 24), (x + 2, 24)], INK)
    p.chord((3, 16, 37, 43), 0, 180, TAN); p.rect((3, 29, 37, 31), BRN)    # the nest
    for i, x in enumerate(range(6, 34, 5)): p.line([(x, 33 + i % 2), (x + 4, 35 - i % 2)], BRN); p.line([(x + 2, 38), (x + 5, 37)], BRN)
    p.ell((26, 4, 42, 15), BLUE); p.poly([(38, 8), (47, 2), (47, 10)], BLUE); p.circle(26, 8, 5, BLUE); p.eye(24, 6)   # the mother
    p.poly([(21, 8), (16, 10), (22, 11)], YEL); p.poly([(31, 7), (40, 0), (37, 11)], NAVY); p.ell((26, 10, 35, 15), CREAM)
    p.line([(17, 10), (15, 13), (18, 14)], DPINK, 2)                       # a worm


def cat_and_kittens(p):
    p.rect((0, 0, 47, 26), MINT); p.rect((0, 27, 47, 47), LPURP)
    p.ell((2, 24, 45, 46), DPURP); p.ell((5, 25, 42, 41), PINK)            # the basket bed
    p.ell((9, 14, 40, 38), ORG)
    for x in (24, 29, 34): p.line([(x, 14), (x + 1, 19)], BRN, 2)
    p.poly([(7, 11), (7, 2), (14, 6)], ORG); p.poly([(23, 11), (23, 2), (16, 6)], ORG); p.ell((5, 5, 25, 21), ORG)   # her head
    for x in (12, 15, 18): p.rect((x, 6, x, 8), BRN)
    p.arc((8, 10, 13, 15), 200, 340, INK); p.arc((17, 10, 22, 15), 200, 340, INK); p.ell((11, 13, 19, 19), WHT); p.rect((14, 14, 16, 15), DPINK)
    for x, c, d in ((15, GREY, WHT), (26, WHT, GREY), (37, BRN, WHT)):       # the kittens
        p.ell((x - 5, 30, x + 5, 40), c); p.poly([(x - 4, 29), (x - 4, 25), (x, 28)], c); p.poly([(x + 4, 29), (x + 4, 25), (x, 28)], c); p.circle(x, 30, 4, c)
        p.dots([(x - 2, 30), (x + 2, 30)], INK); p.rect((x - 1, 32, x + 1, 32), d); p.dot(x, 31, DPINK)
    p.chord((2, 20, 45, 47), 15, 165, DPURP); p.rect((14, 41, 33, 42), YEL)
    p.big(34, 4, HEART, RED, 1)


BACK = {'carnations': LBLUE, 'breakfast-in-bed': BRN, 'crayon-card': TAN, 'handprint-flowers': SKY, 'macaroni-necklace': CREAM,
        'mom-cake': LBLUE, 'fridge-drawing': LPURP, 'second-sunday': LPINK, 'hand-in-hand': CORAL, 'bedtime-story': NAVY, 'moms-mug': LPINK,
        'tea-for-mom': MINT, 'moms-apron': LBLUE, 'rocking-chair': LGRN, 'knitting-basket': CREAM, 'crib-mobile': SKY,
        'pram-in-the-park': LBLUE, 'hen-and-chicks': SKY, 'duck-family': SKY, 'kangaroo-joey': SKY, 'elephant-calf': CREAM,
        'bear-cub': NAVY, 'nestlings': LBLUE, 'cat-and-kittens': MINT}
DRAW = {k: globals()[k.replace('-', '_')] for k in ORDER}


def close_pairs(im):
    cs = sorted({c[1][:3] for c in im.getcolors(SIZE * SIZE)})
    return [(a, b) for a, b in itertools.combinations(cs, 2) if math.dist(a, b) < MIN_DISTANCE]


def main(out):
    os.makedirs(out, exist_ok=True)
    bad = []
    for key in ORDER:
        p = Pic(BACK[key])
        DRAW[key](p)
        bad += [f'{key}: {a} and {b} are too close' for a, b in close_pairs(p.im)]
        p.im.save(os.path.join(out, f'mom-{key}.png'))
    if bad: sys.exit('\n'.join(bad))
    print(f'{len(ORDER)} pictures in {out}')


if __name__ == '__main__': main(sys.argv[1] if len(sys.argv) > 1 else 'LevelSources/mothers-day')

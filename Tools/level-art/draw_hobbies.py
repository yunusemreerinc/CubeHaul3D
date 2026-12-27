"""Draws the Hobbies theme's levels (LevelSources/hobbies), one pixel per cube.

Twenty-four hobbies, each on a 48 x 48 board with the thing being made and the tool that makes it: knitting and crochet,
beads, macrame, embroidery and cross-stitch, felting, leather, origami and quilling, scrapbooks, stamps and coins, ebru,
sand art, painted rocks and miniatures, linocut, pyrography, a darkroom, a terrarium, a birdhouse, a model airplane and an
RC car.

All of them are this project's own drawings, made from simple shapes only (no outside artwork, no brand, logo or
character); the stamps and the coins carry plain pictures (a tree, a boat, a sun, a fish), no country's flag, crest or portrait. The levels are played by
measured difficulty, not in this order.

Colours too close together merge into one when a picture is made into a level, so the script stops if any two colours
of a picture are nearer than MIN_DISTANCE (RGB). The drawing tools are the Mother's Day theme's.

    python3 Tools/level-art/draw_hobbies.py LevelSources/hobbies

Needs Pillow.
"""
import math, os, sys

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from draw_mothers_day import Pic, CREAM, close_pairs
from draw_birthday import (RED, DRED, PINK, GOLD, YEL, GRN, DGRN, LGRN, BRN, DBRN, TAN, SKY, BLUE, NAVY, LBLUE, PURP, LPURP, TEAL,
                           GREY, DGREY, LGREY, INK, WHT, ORG)

NAMES = {'knitting-needles': 'Knitting Needles', 'model-airplane': 'Model Airplane', 'stamp-album': 'Stamp Album', 'origami': 'Origami',
         'beading': 'Beading', 'macrame': 'Macrame', 'ebru-marbling': 'Ebru Marbling', 'sand-art': 'Sand Art',
         'birdhouse-building': 'Birdhouse Building', 'terrarium': 'Terrarium', 'leatherwork': 'Leatherwork',
         'embroidery-hoop': 'Embroidery Hoop', 'cross-stitch': 'Cross-Stitch', 'needle-felting': 'Needle Felting',
         'scrapbooking': 'Scrapbooking', 'rc-car': 'RC Car', 'painted-rocks': 'Painted Rocks', 'pyrography': 'Pyrography',
         'linocut': 'Linocut', 'darkroom': 'Darkroom', 'coin-album': 'Coin Album', 'crochet-hook': 'Crochet Hook',
         'paper-quilling': 'Paper Quilling', 'miniature-painting': 'Miniature Painting'}
ORDER = list(NAMES)


def table(p, y, c, edge): p.rect((0, y, 47, 47), c); p.rect((0, y, 47, y + 1), edge)


def yarn(p, x, y, r, c, d):                                                # a ball of yarn, wound two ways
    p.circle(x, y, r, c)
    for y1 in range(y - r + 1, y + r):
        for x1 in range(x - r + 1, x + r):
            if (x1 - x) ** 2 + (y1 - y) ** 2 > (r - 1) ** 2: continue
            if (x1 - y1 < x - y and (x1 + y1) % 4 == 0) or (x1 - y1 >= x - y and (x1 - y1) % 4 == 0): p.dot(x1, y1, d)


def leaf(p, x, y, w, h, c): p.ell((x - w, y - h, x + w, y + h), c)


def knitting_needles(p):
    table(p, 40, BRN, GOLD)
    p.line([(3, 3), (29, 22)], TAN, 3); p.line([(44, 3), (18, 22)], TAN, 3); p.circle(3, 3, 3, BLUE); p.circle(44, 3, 3, BLUE)
    p.rect((8, 16, 39, 37), RED)
    for x in range(8, 40, 4): p.rect((x, 13, x + 2, 17), RED)              # the stitches still on the needle
    p.line([(4, 15), (43, 15)], TAN, 2)
    for y in (22, 32): p.rect((8, y, 39, y + 2), WHT)
    for x in range(9, 34, 6): p.line([(x, 28), (x + 2, 30), (x + 4, 28)], WHT, 1)
    p.line([(39, 36), (43, 40), (39, 44), (30, 43)], RED, 1)
    yarn(p, 12, 38, 9, RED, PINK); yarn(p, 32, 41, 6, YEL, ORG)


def model_airplane(p):
    table(p, 38, GRN, WHT); [p.rect((x, 42, x + 1, 47), LGRN) for x in range(3, 48, 8)]; [p.rect((0, y, 47, y), LGRN) for y in (43,)]   # the cutting mat
    p.rrect((9, 16, 38, 25), 4, YEL); p.poly([(4, 9), (9, 9), (14, 17), (8, 19)], BLUE); p.rect((3, 18, 13, 20), BLUE)   # tail
    p.rrect((15, 5, 41, 9), 1, RED); p.rrect((15, 25, 41, 29), 1, RED)     # two wings, one over the other
    for x in (18, 34): p.rect((x, 10, x + 1, 24), BRN)
    p.chord((21, 12, 30, 21), 180, 360, LBLUE); p.rect((37, 15, 41, 26), GREY); p.rect((42, 11, 43, 30), BRN); p.rect((42, 20, 45, 21), INK)
    p.line([(28, 29), (25, 34)], GREY, 2); p.line([(32, 29), (35, 34)], GREY, 2); p.circle(30, 34, 3, INK); p.dot(30, 34, WHT); p.rect((10, 22, 36, 22), WHT)
    p.rrect((2, 32, 12, 44), 2, WHT); p.rect((4, 28, 10, 32), ORG); p.rect((6, 25, 8, 28), ORG); p.rect((2, 36, 12, 39), BLUE)   # the glue
    p.poly([(38, 43), (47, 34), (47, 39), (41, 45)], ORG)


def stamp(p, x, y, w, h, c):                                               # a stamp with a perforated edge
    p.rect((x, y, x + w, y + h), WHT)
    for i in range(0, w + 1, 2): p.dot(x + i, y, TAN); p.dot(x + i, y + h, TAN)
    for i in range(0, h + 1, 2): p.dot(x, y + i, TAN); p.dot(x + w, y + i, TAN)
    p.rect((x + 2, y + 2, x + w - 2, y + h - 2), c)


def stamp_album(p):
    p.rrect((0, 3, 47, 45), 2, DRED); p.rect((2, 5, 45, 43), TAN); p.rect((23, 3, 24, 45), DRED)
    stamp(p, 4, 7, 16, 14, SKY); p.poly([(8, 17), (16, 17), (14, 19), (10, 19)], BRN); p.poly([(12, 9), (12, 16), (8, 16)], WHT); p.poly([(13, 10), (13, 16), (16, 16)], RED)
    stamp(p, 4, 25, 16, 16, YEL); p.rect((12, 33, 12, 39), GRN); [p.circle(a, b, 1, RED) for a, b in ((12, 28), (9, 31), (15, 31), (12, 33))]; p.dot(12, 31, WHT); p.rect((13, 36, 15, 36), GRN)
    stamp(p, 27, 7, 16, 18, GRN); p.poly([(29, 22), (35, 12), (41, 22)], WHT); p.poly([(31, 23), (38, 15), (41, 20), (41, 23)], BLUE); p.circle(39, 11, 1, YEL)
    stamp(p, 27, 29, 12, 12, RED); p.ell((30, 33, 36, 38), YEL); p.poly([(35, 35), (37, 33), (37, 38)], YEL); p.dot(31, 35, INK)
    p.ell((36, 27, 47, 38), INK); p.ell((38, 29, 45, 36), LBLUE); p.line([(39, 37), (34, 46)], INK, 4)   # the magnifying glass


def origami(p):
    table(p, 40, BRN, GOLD)
    p.poly([(19, 26), (27, 1), (34, 24)], RED); p.poly([(27, 1), (34, 24), (30, 27)], DRED)   # the far wing up
    p.poly([(9, 30), (24, 22), (40, 27), (27, 36)], RED); p.poly([(20, 28), (8, 6), (30, 26)], PINK); p.poly([(20, 28), (8, 6), (22, 24)], RED)
    p.poly([(10, 30), (2, 14), (18, 27)], RED); p.poly([(2, 14), (0, 20), (6, 20)], DRED)     # neck and beak
    p.poly([(36, 28), (47, 12), (42, 31)], DRED); p.poly([(9, 30), (27, 36), (24, 28)], PINK)
    p.poly([(2, 45), (12, 36), (20, 45)], YEL); p.poly([(12, 36), (20, 45), (12, 45)], ORG)   # a little boat and a square of paper, one corner turned
    p.poly([(28, 38), (43, 36), (46, 45), (31, 47)], BLUE); p.poly([(28, 38), (36, 37), (30, 43)], WHT)
    p.circle(41, 6, 3, WHT)


def beading(p):
    p.rect((0, 34, 47, 47), CREAM); p.rect((0, 34, 47, 35), GOLD)
    cs = (RED, BLUE, YEL, GRN, WHT)
    for i in range(16):
        a = math.pi * (0.06 + i * .88 / 15); x, y = round(24 - 20 * math.cos(a)), round(2 + 27 * math.sin(a)); big = i in (7, 8)
        p.circle(x, y, 2 if not big else 2, cs[i % 5]); p.dot(x - 1, y - 1, CREAM if cs[i % 5] != WHT else GREY)
    p.poly([(24, 29), (30, 35), (24, 42), (18, 35)], PURP); p.poly([(24, 31), (27, 35), (24, 38), (21, 35)], PINK)   # the pendant
    p.circle(24, 13, 7, WHT); p.circle(24, 13, 5, GRN)                      # a bowl of beads
    for x, y, c in ((22, 11, RED), (26, 12, YEL), (23, 15, BLUE), (27, 16, WHT), (20, 14, YEL)): p.rect((x, y, x + 1, y + 1), c)
    p.line([(2, 44), (14, 38)], GREY, 1); p.rect((1, 43, 3, 45), GREY)      # the needle
    for x, y, c in ((37, 40, RED), (43, 43, BLUE), (36, 45, GRN), (10, 44, YEL), (43, 38, PINK)): p.circle(x, y, 1, c)


def macrame(p):
    p.rect((3, 5, 44, 8), BRN); p.circle(3, 6, 3, BRN); p.circle(44, 6, 3, BRN); p.line([(8, 5), (24, 0), (40, 5)], CREAM, 1)
    for i, x in enumerate(range(7, 42, 5)):
        l = 38 + (3 - abs(3 - i)) * 3; p.rect((x, 9, x + 2, l), CREAM); p.rect((x - 1, 8, x + 3, 11), WHT); [p.rect((x + k, l - 5, x + k, l), TAN) for k in (1,)]
    for k in range(3): p.line([(8 + k, 14 + k * 5), (23, 26 + k * 5)], WHT, 2); p.line([(39 - k, 14 + k * 5), (24, 26 + k * 5)], WHT, 2)   # rows of knots, a point in the middle
    p.poly([(23, 13), (29, 19), (23, 25), (17, 19)], TAN); p.poly([(23, 16), (26, 19), (23, 22), (20, 19)], RED)
    for x in (8, 38): p.circle(x, 34, 2, GOLD)
    p.circle(23, 41, 2, GOLD)
    p.poly([(0, 36), (7, 36), (6, 47), (0, 47)], RED); [p.line([(3, 35), (a, b)], GRN, 2) for a, b in ((0, 25), (4, 24), (8, 28))]


def ebru(p):
    p.rect((1, 3, 46, 38), BRN); p.rect((4, 6, 43, 35), BLUE)               # the tray of thickened water
    for x, y, r, c in ((8, 10, 4, WHT), (8, 10, 2, BLUE), (39, 10, 4, WHT), (39, 10, 2, YEL), (8, 31, 4, YEL), (8, 31, 2, RED), (39, 31, 4, WHT), (39, 31, 2, BLUE)): p.circle(x, y, r, c)
    p.line([(23, 21), (24, 34)], GRN, 2); p.poly([(23, 34), (14, 28), (13, 20), (19, 26)], GRN); p.poly([(25, 34), (33, 29), (35, 20), (28, 26)], GRN)   # an ebru tulip
    p.poly([(16, 7), (20, 12), (23, 5), (27, 12), (31, 7), (31, 17), (27, 23), (20, 23), (16, 17)], RED); p.poly([(23, 9), (26, 16), (23, 22), (20, 16)], PINK)
    p.line([(33, 20), (45, 1)], GOLD, 2)                                    # the awl that draws it
    for x, c in ((1, RED), (13, YEL), (25, WHT), (37, GRN)): p.rect((x, 40, x + 8, 47), LGREY); p.rect((x + 1, 41, x + 7, 43), c)   # paint pots
    p.rect((0, 0, 47, 1), CREAM)


def sand_art(p):
    table(p, 41, PURP, WHT)
    p.rrect((9, 9, 33, 45), 6, LBLUE); p.rect((14, 4, 28, 10), LBLUE); p.rrect((13, 0, 29, 4), 1, BRN); 
    p.rect((11, 17, 31, 39), YEL)
    p.poly([(11, 23), (16, 19), (21, 24), (27, 19), (31, 23), (31, 40), (11, 40)], ORG); p.poly([(11, 28), (17, 25), (22, 29), (27, 25), (31, 28), (31, 40), (11, 40)], RED)
    p.poly([(11, 33), (16, 30), (21, 34), (26, 31), (31, 34), (31, 40), (11, 40)], TEAL); p.rrect((11, 36, 31, 43), 3, BLUE); p.rect((11, 12, 12, 34), WHT)
    p.rect((36, 24, 46, 44), LBLUE); p.rect((36, 21, 46, 24), RED); p.rect((37, 29, 45, 33), GRN); p.rect((37, 34, 45, 38), YEL); p.rect((37, 39, 45, 43), RED)   # a small one done
    p.poly([(34, 3), (47, 3), (42, 11), (39, 11)], WHT); p.rect((40, 11, 41, 15), WHT); p.poly([(36, 3), (45, 3), (42, 8), (39, 8)], ORG); [p.rect((40, y, 41, y), ORG) for y in (17, 19)]   # the funnel
    p.poly([(0, 41), (4, 34), (8, 41)], ORG); p.rect((0, 0, 3, 12), WHT); p.rect((0, 13, 3, 15), PURP)


def birdhouse(p):
    table(p, 41, BRN, GOLD)
    p.poly([(11, 17), (24, 6), (37, 17), (37, 41), (11, 41)], TAN); [p.rect((12, y, 36, y), BRN) for y in (23, 32)]
    p.poly([(5, 19), (24, 2), (43, 19), (40, 22), (24, 8), (8, 22)], RED); p.circle(24, 24, 5, INK); p.rect((23, 33, 25, 35), GOLD); p.rect((21, 34, 27, 35), GOLD)
    p.ell((21, 21, 27, 28), YEL); p.rect((23, 23, 23, 23), INK); p.poly([(25, 24), (29, 25), (25, 26)], ORG)   # somebody has moved in already
    p.line([(3, 44), (10, 30)], GOLD, 3); p.poly([(4, 27), (14, 24), (16, 30), (7, 33)], GREY)   # the hammer
    for x, y in ((14, 38), (34, 38), (14, 20), (34, 20)): p.dot(x, y, INK)
    p.rect((39, 32, 46, 41), WHT); p.rect((39, 32, 46, 35), RED); p.rect((42, 24, 43, 32), GOLD); p.rect((41, 21, 44, 25), RED)   # paint and brush
    p.rect((20, 44, 36, 45), GREY); p.rect((36, 43, 37, 46), GREY)
    p.circle(6, 7, 3, WHT); p.circle(10, 6, 3, WHT); p.circle(41, 6, 2, WHT)


def terrarium(p):
    table(p, 42, BRN, GOLD)
    p.circle(24, 25, 20, LBLUE); p.rect((14, 2, 34, 6), TAN); p.rect((16, 5, 32, 8), LBLUE)
    p.chord((4, 5, 44, 45), 20, 160, BRN); p.chord((6, 7, 42, 44), 42, 138, GREY); [p.rect((x, 41, x + 2, 42), WHT) for x in (18, 24, 29)]
    p.rect((5, 31, 43, 32), DGRN)
    p.line([(15, 31), (15, 18)], DGRN, 1)
    for y, w in ((17, 3), (21, 6), (25, 8)): p.poly([(15, y), (15 - w, y + 3), (15, y + 3)], GRN); p.poly([(15, y), (15 + w, y + 3), (15, y + 3)], GRN)   # a fern
    p.rrect((29, 16, 35, 32), 3, DGRN); p.rrect((36, 22, 39, 26), 1, DGRN); [p.dot(x, y, WHT) for x, y in ((30, 19), (33, 21), (31, 24), (34, 27), (31, 29))]; p.circle(32, 15, 1, PINK)   # a cactus
    p.rect((23, 27, 25, 32), WHT); p.chord((19, 22, 29, 32), 180, 360, RED); [p.dot(x, y, WHT) for x, y in ((22, 25), (26, 24), (24, 23))]
    p.arc((7, 8, 41, 42), 200, 235, WHT, 2); p.circle(41, 40, 3, GREY); p.rect((0, 42, 3, 47), RED)


def leatherwork(p):
    p.rect((0, 0, 47, 47), GRN); [p.rect((x, 0, x, 47), LGRN) for x in (5, 17, 29, 41)]; [p.rect((0, y, 47, y), LGRN) for y in (5, 17, 29, 41)]
    p.rrect((4, 12, 31, 40), 3, BRN); p.rrect((4, 12, 31, 26), 3, ORG); p.circle(17, 26, 3, GOLD); p.dot(17, 26, INK)   # a wallet
    for x in range(7, 30, 3): p.rect((x, 14, x + 1, 14), CREAM); p.rect((x, 38, x + 1, 38), CREAM)
    for y in range(17, 37, 3): p.rect((6, y, 6, y + 1), CREAM); p.rect((29, y, 29, y + 1), CREAM)
    p.rrect((35, 3, 41, 18), 2, RED); p.rect((37, 18, 39, 21), GOLD); p.poly([(37, 21), (39, 21), (38, 31)], WHT)   # an awl
    p.rect((43, 8, 46, 30), INK); p.rect((42, 30, 47, 32), GREY); [p.rect((x, 32, x, 37), GREY) for x in (42, 44, 46)]   # a pricking iron
    p.line([(29, 38), (36, 42), (45, 40)], CREAM, 1); p.rect((35, 40, 41, 46), CREAM); p.rect((34, 39, 42, 40), RED); p.rect((34, 46, 42, 47), RED)
    p.poly([(3, 2), (25, 2), (28, 8), (4, 9)], BRN); [p.dot(x, 5, INK) for x in range(8, 24, 4)]


def embroidery_hoop(p):
    p.circle(23, 26, 21, GOLD); p.circle(23, 26, 18, WHT); p.rect((20, 1, 26, 5), GREY); p.rect((18, 2, 28, 3), GREY)
    p.line([(23, 40), (23, 24)], GRN, 2); p.line([(23, 36), (13, 29)], GRN, 2); p.line([(23, 34), (33, 28)], GRN, 2); leaf(p, 17, 36, 3, 1, GRN); leaf(p, 29, 36, 3, 1, GRN)
    for x, y, r, c, e in ((23, 18, 4, RED, YEL), (12, 25, 3, BLUE, YEL), (34, 25, 3, PURP, YEL)):
        for i in range(6): a = i * math.pi / 3; p.circle(round(x + r * math.cos(a)), round(y + r * math.sin(a)), r // 2, c)
        p.circle(x, y, 1, e)
    for x, y in ((13, 17), (33, 16), (12, 34), (35, 34)): p.rect((x, y, x + 1, y + 1), PINK)
    p.line([(30, 36), (38, 42), (42, 30)], RED, 1); p.line([(38, 32), (46, 14)], INK, 2); p.dot(45, 16, WHT)   # needle and thread
    p.rrect((0, 38, 8, 47), 1, RED); p.rect((0, 37, 8, 38), BRN); p.rect((0, 46, 8, 47), BRN)


def cross_stitch(p):
    p.rect((3, 3, 44, 44), CREAM); p.rect((3, 3, 44, 5), BRN); p.rect((3, 42, 44, 44), BRN); p.rect((3, 3, 5, 44), BRN); p.rect((42, 3, 44, 44), BRN)
    rows = ('..RR...RR..', '.RRRR.RRRR.', 'RRPRRRRRRRR', 'RPRRRRRRRRR', 'RRRRRRRRRRR', '.RRRRRRRRR.', '..RRRRRRR..', '...RRRRR...', '....RRR....', '.....R.....')
    for j, row in enumerate(rows):
        for i, ch in enumerate(row):
            if ch != '.': x, y = 8 + i * 3, 9 + j * 3; c = RED if ch == 'R' else PINK; p.rect((x, y, x + 1, y + 1), c); (i + j) % 2 and p.dot(x, y, DRED)   # a heart in stitches
    for x in range(8, 40, 6): p.rect((x, 38, x + 1, 39), GRN); p.rect((x + 3, 38, x + 4, 39), BLUE)
    for x, y in ((8, 31), (11, 34), (38, 31), (35, 34)): p.rect((x, y, x + 1, y + 1), GRN)
    p.line([(28, 32), (45, 47)], GREY, 2); p.line([(41, 43), (44, 36), (47, 38)], RED, 1)


def needle_felting(p):
    table(p, 39, ORG, WHT); p.rrect((4, 33, 38, 44), 1, GREY); p.rect((4, 33, 38, 35), LGREY)   # the foam pad
    p.ell((8, 17, 33, 36), WHT); [p.circle(x, y, 3, WHT) for x, y in ((11, 20), (17, 17), (24, 17), (30, 21), (32, 28))]   # a felt sheep
    p.arc((13, 21, 19, 27), 0, 300, LGREY, 1); p.arc((22, 20, 28, 26), 30, 330, LGREY, 1); p.arc((18, 27, 24, 33), 0, 280, LGREY, 1)
    p.ell((3, 17, 14, 29), INK); p.circle(6, 22, 1, WHT); p.ell((11, 15, 17, 19), INK); p.circle(8, 16, 3, WHT); p.rect((5, 26, 8, 26), PINK)
    for x in (14, 26): p.rect((x, 33, x + 3, 37), INK)
    p.rrect((33, 1, 39, 12), 2, RED); p.line([(35, 12), (27, 22)], GREY, 1); p.line([(37, 12), (30, 23)], GREY, 1)   # needles in a handle
    for x, y, c in ((43, 27, PINK), (42, 35, BLUE), (44, 43, YEL)): p.circle(x, y, 4, c); p.arc((x - 2, y - 2, x + 2, y + 2), 20, 250, WHT, 1)   # tufts of wool
    p.circle(12, 6, 3, YEL); p.circle(5, 8, 2, BLUE)


def photo(p, x, y, w, h, sky, land): p.rect((x, y, x + w, y + h), WHT); p.rect((x + 2, y + 2, x + w - 2, y + h - 4), sky); p.rect((x + 2, y + h - 7, x + w - 2, y + h - 4), land)


def scrapbooking(p):
    p.rrect((0, 2, 47, 45), 2, PURP); p.rect((2, 4, 45, 43), CREAM); [p.circle(24, y, 1, GREY) for y in range(6, 44, 5)]; p.rect((23, 4, 23, 43), PURP)
    photo(p, 4, 7, 16, 16, SKY, GRN); p.circle(9, 12, 2, YEL); p.poly([(10, 16), (14, 11), (18, 16)], WHT); p.rect((9, 5, 15, 8), PINK)   # a taped photo
    photo(p, 28, 22, 15, 17, YEL, SKY); p.poly([(35, 25), (35, 32), (31, 32)], RED); p.rect((31, 33, 39, 34), PURP); p.rect((32, 20, 38, 23), GRN)
    p.poly([(6, 30), (9, 27), (12, 30), (15, 27), (18, 30), (12, 38)], RED)  # a paper heart
    p.rect((4, 40, 20, 41), GRN); [p.dot(x, 40, YEL) for x in range(5, 20, 3)]
    p.daisy(31, 11, RED, YEL); p.daisy(39, 13, PINK, YEL); p.rect((31, 14, 31, 18), GRN); p.rect((39, 16, 39, 18), GRN); p.rect((28, 18, 43, 18), GRN)
    p.line([(19, 47), (31, 35)], GREY, 2); p.line([(31, 47), (19, 35)], GREY, 2); p.arc((14, 41, 22, 49), 0, 360, RED, 2); p.arc((28, 41, 36, 49), 0, 360, RED, 2)


def rc_car(p):
    p.rect((0, 30, 47, 47), ORG); [p.rect((x, y, x + 2, y), GOLD) for x, y in ((3, 45), (40, 33), (30, 46), (44, 41), (1, 38))]
    p.rrect((8, 21, 45, 30), 3, RED); p.poly([(17, 21), (22, 13), (34, 13), (40, 21)], RED); p.poly([(20, 20), (24, 15), (28, 15), (28, 20)], SKY); p.poly([(30, 15), (33, 15), (37, 20), (30, 20)], SKY)
    p.rect((8, 25, 45, 26), YEL); p.rect((5, 14, 13, 16), INK); p.rect((8, 16, 10, 21), INK); p.rect((43, 22, 45, 24), YEL); p.line([(14, 20), (10, 2)], INK, 1); p.circle(10, 2, 1, YEL)
    for x in (16, 37): p.circle(x, 31, 7, INK); p.circle(x, 31, 3, GREY); p.dot(x, 31, WHT); [p.rect((x + a, 24 if a % 2 else 38, x + a, 24 if a % 2 else 38), INK) for a in (-3, 0, 3)]
    p.rrect((9, 39, 32, 47), 2, BLUE); p.circle(14, 43, 2, WHT); p.circle(27, 43, 2, WHT); p.rect((19, 42, 22, 44), YEL); p.line([(32, 42), (45, 39)], GREY, 2)   # the remote
    for r in (5, 9): p.arc((10 - r, 4 - r, 10 + r, 4 + r), 320, 40, WHT, 2)   # its signal
    p.poly([(0, 30), (2, 24), (4, 30)], YEL); p.circle(40, 7, 3, WHT); p.circle(36, 8, 2, WHT)


def rock(p, x0, y0, x1, y1, c, lo): p.rrect((x0, y0, x1, y1), min(x1 - x0, y1 - y0) // 2, lo); p.rrect((x0, y0, x1, y1 - 2), (min(x1 - x0, y1 - y0) - 2) // 2, c)


def painted_rocks(p):
    p.rect((0, 32, 47, 47), BRN)                                          # the garden table
    rock(p, 2, 3, 22, 20, RED, INK); p.rect((12, 3, 12, 17), INK); p.rrect((2, 7, 6, 15), 2, INK); [p.circle(x, y, 1, INK) for x, y in ((9, 7), (9, 13), (16, 7), (16, 13), (20, 10))]; p.dot(4, 9, WHT)   # a ladybird
    rock(p, 26, 2, 45, 19, BLUE, GREY); p.circle(33, 10, 5, YEL); p.circle(36, 8, 4, BLUE); [p.dot(x, y, WHT) for x, y in ((40, 6), (42, 11), (38, 14), (29, 5))]   # the moon
    rock(p, 2, 23, 21, 38, GRN, GREY); p.circle(8, 27, 2, WHT); p.circle(16, 27, 2, WHT); p.dot(8, 27, INK); p.dot(16, 27, INK); p.line([(7, 32), (12, 34), (17, 32)], INK, 1)   # a frog
    rock(p, 25, 22, 46, 39, PURP, GREY); [p.circle(35 + round(4.5 * math.cos(i * math.pi / 3)), 30 + round(4.5 * math.sin(i * math.pi / 3)), 2, WHT) for i in range(6)]; p.circle(35, 30, 2, YEL)
    p.line([(2, 45), (24, 42)], WHT, 3); p.rect((23, 41, 26, 44), YEL); p.poly([(27, 40), (32, 42), (27, 45)], RED)   # the brush


def pyrography(p):
    p.rect((0, 0, 47, 47), TEAL); p.circle(21, 25, 20, DBRN); p.circle(21, 25, 18, TAN); p.arc((6, 10, 36, 40), 0, 360, CREAM, 1)   # a slice of a trunk
    p.poly([(21, 11), (28, 20), (14, 20)], DBRN); p.poly([(21, 16), (30, 26), (12, 26)], DBRN); p.poly([(21, 21), (32, 33), (10, 33)], DBRN); p.rect((19, 33, 22, 37), DBRN)   # a burnt fir
    p.line([(17, 19), (21, 14)], TAN, 1); p.line([(15, 25), (21, 19)], TAN, 1); p.line([(13, 32), (21, 25)], TAN, 1)
    p.rect((9, 36, 33, 36), DBRN)
    p.rrect((36, 0, 43, 16), 2, BLUE); p.rect((36, 12, 43, 14), YEL); p.rect((37, 17, 42, 20), GREY); p.line([(39, 21), (34, 29)], GREY, 2); p.rect((33, 29, 34, 30), ORG)   # the hot pen
    p.line([(33, 25), (30, 22), (33, 19), (30, 15)], WHT, 1); p.line([(40, 0), (45, 4), (46, 24)], INK, 2)
    p.rrect((40, 25, 47, 41), 1, RED); p.circle(43, 30, 2, WHT); p.rect((42, 36, 45, 37), YEL)
    p.poly([(2, 47), (8, 41), (14, 47)], CREAM); p.rect((26, 45, 40, 47), TAN)


def fish(p, x, y, s, c, d):
    p.ell((x - 7, y - 5, x + 7, y + 5), c); p.poly([(x + 5 * s, y), (x + 10 * s, y - 5), (x + 10 * s, y + 5)], c); p.rect((x - 5 * s, y - 2, x - 4 * s, y - 1) if s > 0 else (x + 4, y - 2, x + 5, y - 1), d)
    p.line([(x - 2 * s, y - 4), (x - 1 * s, y), (x - 2 * s, y + 4)], d, 1); [p.dot(x + a * s, y + b, d) for a, b in ((2, -2), (2, 2), (4, 0))]


def linocut(p):
    p.rect((0, 0, 47, 47), GOLD)
    p.rect((2, 3, 24, 28), DGREY); fish(p, 12, 16, 1, CREAM, DGREY); [p.line([(x, 25), (x + 2, 23), (x + 4, 25)], CREAM, 1) for x in (4, 10, 16)]; p.circle(6, 7, 1, CREAM); p.circle(20, 6, 1, CREAM)   # a fish cut in the block
    p.rect((26, 14, 47, 41), WHT); p.rect((28, 16, 45, 38), RED); fish(p, 37, 26, -1, WHT, RED); [p.line([(x, 36), (x + 2, 34), (x + 4, 36)], WHT, 1) for x in (29, 35, 41)]; p.circle(42, 19, 1, WHT); p.circle(31, 19, 1, WHT)   # and its print, the other way round
    p.rect((3, 34, 23, 40), RED); p.rect((3, 34, 23, 35), PINK); p.rect((2, 32, 2, 42), INK); p.rect((24, 36, 24, 43), INK); p.line([(13, 42), (13, 47)], BRN, 4); p.rect((2, 42, 24, 42), INK)   # the roller
    p.line([(27, 3), (38, 7)], GREY, 2); p.line([(38, 7), (46, 10)], BRN, 4); [p.rect((x, y, x + 1, y), DGREY) for x, y in ((27, 9), (31, 11), (26, 6))]; p.rect((30, 43, 46, 45), BLUE)


def darkroom(p):
    p.rect((0, 0, 47, 47), DRED); p.rect((0, 10, 47, 10), INK); p.rect((19, 0, 28, 2), INK); p.chord((17, -4, 30, 8), 0, 180, RED); p.rect((22, 5, 25, 6), ORG)
    for x, k in ((2, 0), (17, 1), (32, 2)):                                 # photos pegged on a line
        p.rect((x, 12, x + 13, 27), WHT); p.rect((x + 2, 14, x + 11, 24), GREY); p.rect((x + 6, 8, x + 7, 13), TAN)
        if k == 0: p.poly([(x + 2, 24), (x + 6, 17), (x + 11, 24)], INK); p.circle(x + 9, 16, 1, WHT)
        if k == 1: p.rect((x + 6, 19, x + 7, 24), INK); p.circle(x + 6, 18, 3, INK)
        if k == 2: p.rect((x + 2, 22, x + 11, 24), INK); p.poly([(x + 7, 15), (x + 7, 21), (x + 3, 21)], WHT); p.rect((x + 4, 22, x + 9, 22), WHT)
    p.rect((0, 33, 47, 47), INK)
    for x, c in ((1, SKY), (17, GOLD), (33, SKY)): p.rect((x, 35, x + 13, 45), WHT); p.rect((x + 1, 37, x + 12, 44), c)   # three trays
    p.rect((20, 39, 27, 43), WHT); p.rect((21, 40, 26, 41), GREY); p.line([(29, 30), (26, 40)], TAN, 1); p.line([(32, 31), (27, 40)], TAN, 1)
    p.rect((3, 29, 7, 34), BRN); p.rect((4, 28, 6, 29), WHT); p.rect((41, 29, 45, 34), BRN); p.rect((42, 28, 44, 29), WHT)


COINS = (('..#..', '.###.', '#####', '..#..', '..#..'), ('..#..', '.##..', '###..', '.....', '#####'),   # a tree, a boat, a sun, a fish
         ('#.#.#', '.###.', '##.##', '.###.', '#.#.#'), ('.....', '.##.#', '#####', '.##.#', '.....'))


def coin_album(p):
    p.rrect((0, 1, 47, 46), 2, BRN); p.rect((3, 4, 44, 43), BLUE); [p.circle(1, y, 1, GREY) for y in (8, 24, 39)]
    k = 0
    for y in (11, 24, 37):
        for x in (11, 24, 37):
            c, e = ((GOLD, BRN), (LGREY, GREY), (ORG, BRN))[(k * 2 + k // 3) % 3]
            if k == 7: p.circle(x, y, 5, NAVY)                              # one is still missing
            else:
                p.circle(x, y, 5, e); p.circle(x, y, 4, c)
                p.big(x - 2, y - 2, COINS[k % 4], e, 1)
            k += 1
    [p.rect((3, y, 44, y), WHT) for y in (17, 30)]; [p.rect((x, 4, x, 43), WHT) for x in (17, 30)]
    p.line([(47, 47), (31, 37)], RED, 2); p.line([(47, 42), (31, 35)], RED, 2)   # tweezers


def crochet_hook(p):
    table(p, 40, TAN, WHT)
    p.poly([(4, 8), (8, 4), (32, 4), (36, 8), (36, 34), (32, 38), (8, 38), (4, 34)], WHT); p.rect((7, 7, 33, 35), PURP); p.rect((10, 10, 30, 32), WHT); p.rect((12, 12, 28, 30), YEL); p.rect((15, 15, 25, 27), WHT)   # a granny square
    p.circle(20, 21, 5, RED); p.circle(20, 21, 2, YEL)
    for k in range(9, 33, 4): p.rect((k, 8, k + 1, 8), WHT); p.rect((k, 34, k + 1, 34), WHT); p.rect((8, k, 8, k + 1), WHT); p.rect((32, k, 32, k + 1), WHT)
    p.line([(28, 28), (45, 3)], BLUE, 3); p.rrect((38, 6, 43, 13), 1, NAVY); p.rect((25, 27, 29, 30), BLUE); p.rect((25, 30, 27, 32), BLUE)   # the hook
    p.line([(26, 32), (32, 38), (40, 34)], PURP, 1); yarn(p, 39, 37, 8, PURP, PINK); p.circle(8, 43, 3, RED); p.circle(16, 44, 2, YEL)


def coil(p, x, y, r, c, d): p.circle(x, y, r, c); p.arc((x - r + 2, y - r + 2, x + r - 2, y + r - 2), 0, 300, d, 1); p.dot(x, y, d)


def paper_quilling(p):
    p.rect((2, 2, 45, 45), WHT); p.rect((4, 4, 43, 43), CREAM)
    p.line([(20, 24), (20, 42)], GRN, 2); p.line([(35, 22), (35, 34), (21, 41)], GRN, 2); p.ell((9, 32, 19, 38), GRN); p.ell((11, 34, 16, 36), LGRN); p.ell((22, 29, 31, 34), GRN); p.ell((24, 31, 28, 32), LGRN)
    for i in range(6): a = i * math.pi / 3 + .5; coil(p, round(18 + 8 * math.cos(a)), round(17 + 8 * math.sin(a)), 4, RED, PINK)   # petals of coiled strips
    coil(p, 18, 17, 4, YEL, ORG)
    for i in range(5): a = i * 2 * math.pi / 5 - math.pi / 2; coil(p, round(35 + 5 * math.cos(a)), round(18 + 5 * math.sin(a)), 3, BLUE, WHT)
    p.circle(35, 18, 2, YEL)
    coil(p, 38, 38, 4, PURP, WHT); p.line([(42, 38), (47, 33)], PURP, 1); p.rect((0, 46, 28, 47), RED); p.rect((0, 0, 1, 30), YEL); p.line([(30, 47), (34, 42)], GREY, 2)


def miniature_painting(p):
    table(p, 41, BRN, GOLD)
    p.ell((6, 36, 30, 46), INK); p.ell((8, 36, 28, 43), GRN)               # a knight on his stand
    p.rect((13, 28, 16, 38), GREY); p.rect((20, 28, 23, 38), GREY); p.rrect((11, 15, 25, 30), 2, RED); p.rect((17, 15, 19, 30), WHT); p.rect((11, 22, 25, 23), GOLD)
    p.rrect((13, 5, 23, 15), 3, GREY); p.rect((14, 9, 22, 11), INK); p.rect((17, 7, 19, 14), LGREY); p.rect((17, 0, 19, 5), RED); p.rect((19, 0, 22, 2), RED)
    p.rrect((3, 17, 12, 29), 3, BLUE); p.poly([(7, 19), (10, 23), (7, 27), (4, 23)], YEL); p.rect((7, 22, 8, 24), BLUE); p.rect((26, 3, 27, 24), LGREY); p.rect((24, 24, 29, 25), GOLD); p.rect((26, 26, 27, 29), BRN)
    p.line([(47, 8), (34, 20)], GOLD, 3); p.line([(34, 20), (31, 22)], GREY, 3); p.line([(30, 23), (27, 25)], RED, 2)   # a tiny brush
    for x, c in ((33, BLUE), (41, RED)): p.rect((x, 32, x + 6, 43), WHT); p.rect((x, 35, x + 6, 43), c); p.rect((x + 1, 29, x + 5, 32), INK)
    p.circle(39, 25, 1, WHT)


BACK = {'knitting-needles': SKY, 'model-airplane': SKY, 'stamp-album': GRN, 'origami': SKY, 'beading': TEAL, 'macrame': TEAL, 'ebru-marbling': TEAL,
        'sand-art': PINK, 'birdhouse-building': SKY, 'terrarium': PINK, 'leatherwork': GRN, 'embroidery-hoop': SKY, 'cross-stitch': SKY,
        'needle-felting': TEAL, 'scrapbooking': PINK, 'rc-car': SKY, 'painted-rocks': SKY, 'pyrography': TEAL, 'linocut': GOLD, 'darkroom': DRED,
        'coin-album': BRN, 'crochet-hook': TEAL, 'paper-quilling': TEAL, 'miniature-painting': SKY}
DRAW = dict(zip(ORDER, (knitting_needles, model_airplane, stamp_album, origami, beading, macrame, ebru, sand_art, birdhouse, terrarium, leatherwork,
                        embroidery_hoop, cross_stitch, needle_felting, scrapbooking, rc_car, painted_rocks, pyrography, linocut, darkroom, coin_album,
                        crochet_hook, paper_quilling, miniature_painting)))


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


if __name__ == '__main__': main(sys.argv[1] if len(sys.argv) > 1 else 'LevelSources/hobbies')

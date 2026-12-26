"""Draws the Seasonal Chores theme's levels (LevelSources/seasonal-chores), one pixel per cube.

Twenty-four jobs that come round once a year, each on a 48 x 36 board of pale sage: making tomato paste, pickles,
noodles, molasses and jam, drying tomatoes in the sun and peppers on a string, the grape, olive, hazelnut, tea and walnut
harvests, the hay, setting up the stove, chopping firewood, shoveling snow, moving up to the highland pasture, spring
cleaning, washing the carpets, rolling yufka, sorting beans, laying out grapes for raisins, shearing the sheep and
getting the winter's coal in. Drawn from simple shapes only; no brands and no writing. The levels are played by measured
difficulty, not in this order.

Colours too close together merge into one when a picture is made into a level, so the script stops if any two colours
of a picture are nearer than MIN_DISTANCE (RGB), and if a picture has more than MAX_COLOURS colours.

    python3 Tools/level-art/draw_seasonal_chores.py LevelSources/seasonal-chores

The pictures are drawn 48 x 36; those whose top row and bottom row are each one colour were then made 48 x 48
by Tools/level-art/pad_to_48x48.py (six rows more above and below): run it again after drawing them.

Needs Pillow.
"""
import itertools, math, os, sys
from PIL import Image, ImageDraw

W, H = 48, 36
MIN_DISTANCE = 40
MAX_COLOURS = 6
BG = '#e2e8cb'                                                             # pale sage
INK, SLATE, GREY, WHT = '#2b2a35', '#68707f', '#a7aebb', '#ffffff'
RED, WINE, ORG, YEL = '#d43c3a', '#7d2440', '#ee8630', '#f2bd2c'
GRN, DGRN, SKY, BLUE = '#4fa349', '#24653a', '#7fc6e8', '#2f6fbe'
PURP, SKIN, BRN = '#7a4fb0', '#dc9a6c', '#7b4c2d'

ORDER = ['making-tomato-paste', 'pickling', 'cutting-noodles', 'boiling-molasses', 'making-jam', 'sun-drying-tomatoes',
         'pepper-string', 'grape-harvest', 'olive-harvest', 'hazelnut-picking', 'tea-picking', 'hay-bale',
         'setting-up-stove', 'chopping-firewood', 'shoveling-snow', 'highland-migration', 'spring-cleaning',
         'carpet-washing', 'rolling-yufka', 'sorting-beans', 'drying-grapes', 'walnut-harvest', 'sheep-shearing',
         'winter-coal']
NAMES = {s: ' '.join(w.capitalize() for w in s.split('-')) for s in ORDER}


def rgb(h): return tuple(int(h[i:i + 2], 16) for i in (1, 3, 5)) + (255,)


class Pic:
    def __init__(self):
        self.im = Image.new('RGBA', (W, H), rgb(BG))
        self.d = ImageDraw.Draw(self.im)
    def ell(self, box, c): self.d.ellipse(box, fill=rgb(c))
    def ring(self, box, c, w=1): self.d.ellipse(box, outline=rgb(c), width=w)
    def rect(self, box, c): self.d.rectangle(box, fill=rgb(c))
    def frame(self, box, c, w=1): self.d.rectangle(box, outline=rgb(c), width=w)
    def rrect(self, box, r, c): self.d.rounded_rectangle(box, r, fill=rgb(c))
    def poly(self, pts, c): self.d.polygon(pts, fill=rgb(c))
    def line(self, pts, c, w=1): self.d.line(pts, fill=rgb(c), width=w)
    def arc(self, box, a, b, c, w=1): self.d.arc(box, a, b, fill=rgb(c), width=w)
    def chord(self, box, a, b, c): self.d.chord(box, a, b, fill=rgb(c))
    def pie(self, box, a, b, c): self.d.pieslice(box, a, b, fill=rgb(c))
    def dot(self, x, y, c): self.d.point((x, y), fill=rgb(c))
    def circle(self, x, y, r, c): self.ell((x - r, y - r, x + r, y + r), c)


def box(p, x0, y0, x1, y1, c): p.rect((min(x0, x1), min(y0, y1), max(x0, x1), max(y0, y1)), c)


def arm(p, x, y, d, sleeve, n=40, hand=SKIN):                              # a hand from the side d comes from, its tips at x
    box(p, x - 9 * d, y, x - (9 + n) * d, y + 5, sleeve)
    box(p, x, y + 1, x - 8 * d, y + 5, hand); box(p, x - d, y, x - 6 * d, y, hand)
    box(p, x - 4 * d, y - 2, x - 6 * d, y, hand)                           # the thumb


def reach(p, x, y, sleeve, n=40, hand=SKIN):                               # a hand from above, its tips at y
    box(p, x, y - 9, x + 5, max(1, y - 9 - n), sleeve); box(p, x, y - 8, x + 5, y, hand)
    box(p, x - 2, y - 6, x, y - 3, hand)


def fire(p, x0, x1, y):                                                    # flames from x0 to x1, standing on y
    for k, x in enumerate(range(x0, x1 - 3, 5)):
        h = 6 + k % 2 * 2
        p.poly([(x, y), (x + 2, y - h), (x + 5, y)], RED); p.poly([(x + 1, y), (x + 2, y - h + 4), (x + 4, y)], YEL)


def grapes(p, x, y, c, shine, n=4):                                        # a bunch n across, hanging from x, y
    for j in range(n):
        for i in range(n - j):
            a, b = x - (n - j) * 1.5 + i * 3, y + j * 3
            p.rect((int(a), int(b), int(a) + 2, int(b) + 2), c); p.dot(int(a), int(b), shine)


def person(p, x, y, top, legs, hat, skin=SKIN):                            # 6 wide, 20 high, x, y the head's corner
    p.rect((x, y, x + 5, y + 5), skin); p.rect((x - 1, y, x + 6, y + 1), hat); p.rect((x + 1, y - 2, x + 4, y), hat)
    p.rect((x, y + 6, x + 5, y + 13), top); p.rect((x, y + 14, x + 2, y + 19), legs); p.rect((x + 4, y + 14, x + 5, y + 19), legs)


def making_tomato_paste(p):
    p.poly([(4, 15), (33, 15), (30, 28), (7, 28)], BRN); p.rect((2, 14, 35, 16), BRN); p.ell((5, 11, 32, 18), RED)  # the big pan
    for x, y in ((10, 14), (17, 12), (22, 15), (27, 13)): p.rect((x, y, x + 1, y), YEL)
    p.line([(20, 15), (29, 3)], BRN, 3)                                    # a paddle through it
    arm(p, 26, 5, -1, WHT)
    fire(p, 6, 32, 34)
    p.rect((36, 24, 46, 34), BRN); p.rect((36, 27, 46, 27), YEL); p.rect((36, 31, 46, 31), YEL)  # a crate of tomatoes
    for x, y in ((38, 22), (42, 21), (45, 23), (40, 18), (44, 18)): p.circle(x, y, 2, RED)
    for x, y in ((5, 3), (11, 6), (15, 2)): p.line([(x, y), (x + 1, y + 2), (x, y + 4)], WHT)


def pickling(p):
    for x, lid in ((2, RED), (18, YEL)):                                   # two jars full
        p.rect((x + 2, 5, x + 11, 8), lid); p.rrect((x, 9, x + 13, 33), 2, WHT)
    for x, y in ((4, 12), (8, 13), (11, 11)): p.rrect((x, y, x + 2, y + 11), 1, GRN)  # cucumbers
    for x, y in ((3, 25), (7, 26), (11, 24)): p.rrect((x, y, x + 2, y + 6), 1, GRN)
    for x in (4, 8, 11): p.dot(x + 1, 15, YEL); p.dot(x + 1, 19, YEL)
    for x, y in ((20, 12), (25, 14), (20, 20), (26, 22), (21, 27)): p.poly([(x, y), (x + 3, y), (x + 2, y + 6), (x, y + 4)], RED); p.rect((x + 1, y - 1, x + 1, y), GRN)  # peppers
    for x, y in ((25, 11), (23, 18), (28, 19), (25, 29)): p.rect((x, y, x + 1, y + 1), YEL)
    p.rrect((34, 19, 46, 33), 2, WHT); p.rect((34, 25, 46, 32), GRN); p.rect((36, 27, 44, 28), YEL)  # one being filled
    reach(p, 38, 12, RED); p.rrect((38, 11, 42, 21), 1, GRN); p.dot(40, 14, YEL); p.dot(40, 18, YEL)
    p.rect((0, 34, 47, 34), RED)


def cutting_noodles(p):
    p.rrect((1, 16, 46, 34), 2, BRN)                                       # the board
    p.rrect((3, 20, 21, 30), 3, YEL); p.arc((14, 20, 22, 30), 270, 90, BG); p.rect((17, 23, 18, 27), BG)  # dough rolled up
    for k in range(6): p.line([(26 + k * 3, 19), (25 + k * 3, 25), (27 + k * 3, 32)], YEL)  # and cut in ribbons
    for k in range(5): p.line([(28 + k * 3, 21), (29 + k * 3, 30)], BG)
    p.poly([(20, 5), (24, 5), (24, 29), (20, 26)], GREY); p.rect((23, 5, 24, 28), GREY)  # the knife
    arm(p, 26, 3, -1, RED); arm(p, 12, 16, 1, RED)
    p.line([(2, 3), (17, 9)], BRN, 3); p.rect((1, 11, 5, 12), BG); p.rect((9, 12, 12, 12), BG)


def boiling_molasses(p):
    p.poly([(3, 19), (36, 19), (33, 26), (6, 26)], INK); p.rect((0, 17, 39, 19), INK); p.ell((3, 14, 36, 20), WINE)  # a wide pan
    for x, y in ((9, 16), (15, 18), (28, 17), (32, 16)): p.circle(x, y, 1, RED)
    fire(p, 5, 34, 34)
    p.line([(30, 3), (22, 10)], INK, 2); p.chord((16, 6, 25, 14), 0, 180, INK); p.rect((20, 13, 21, 17), WINE)  # a ladle lifts a thread of it
    grapes(p, 43, 6, WINE, WHT, 3); p.rect((42, 2, 43, 6), INK)
    p.rrect((40, 20, 46, 33), 1, WINE); p.rect((41, 17, 45, 19), YEL); p.rect((41, 24, 45, 28), WHT)  # a jar of last year's
    for x in (4, 10): p.line([(x, 4), (x + 2, 7), (x, 10)], WHT)


def making_jam(p):
    p.rrect((2, 13, 25, 28), 3, SLATE); p.rect((0, 17, 28, 19), SLATE); p.rect((2, 12, 25, 14), WHT); p.ell((4, 9, 23, 15), RED)  # a pot
    for x, y in ((8, 11), (13, 13), (18, 11)): p.rect((x, y, x + 1, y), YEL)
    p.line([(15, 11), (22, 2)], INK, 2); p.rect((6, 21, 7, 25), WHT)
    p.rect((1, 29, 27, 34), INK); fire(p, 6, 23, 31)
    for x, y in ((31, 19), (40, 19), (36, 4)):                              # jars with cloth caps
        p.rrect((x, y + 3, x + 7, y + 14), 1, RED); p.rect((x - 1, y, x + 8, y + 2), WHT); p.rect((x, y + 3, x + 7, y + 3), WHT)
        for k in range(0, 9, 3): p.dot(x + k, y + 1, RED)
        p.rect((x + 2, y + 6, x + 5, y + 10), WHT); p.rect((x + 3, y + 7, x + 4, y + 9), RED)
    p.rect((29, 34, 47, 34), INK); p.rect((33, 18, 47, 18), INK)


def sun_drying_tomatoes(p):
    p.circle(41, 7, 4, YEL)
    for x, y in ((41, 1), (34, 7), (36, 2), (46, 2), (47, 7)): p.dot(x, y, YEL)
    p.rect((1, 13, 46, 33), WHT); p.frame((1, 13, 46, 33), BRN)            # halves in rows on a cloth
    for j in range(3):
        for i in range(7):
            x, y = 5 + i * 6 + j % 2 * 2, 17 + j * 6
            if x < 45: p.circle(x, y, 2, RED); p.dot(x, y, YEL)
    p.rect((3, 6, 15, 12), BRN)                                            # a basket of them waiting
    for x in (5, 9, 13): p.circle(x, 5, 2, RED); p.dot(x, 3, BRN); p.rect((x, 8, x, 11), YEL)
    arm(p, 24, 8, -1, BRN, n=3)
    p.rect((22, 7, 23, 11), RED)


def pepper_string(p):
    p.rect((1, 1, 46, 34), WHT); p.rect((1, 1, 46, 3), BRN)                 # a whitewashed wall
    p.rect((15, 9, 32, 27), BRN); p.rect((17, 11, 30, 25), SKY); p.rect((23, 11, 24, 25), BRN); p.rect((17, 17, 30, 18), BRN)
    for x in (5, 11, 36, 42):                                              # strings of red peppers
        p.rect((x, 3, x, 31), BRN)
        for k in range(6):
            y, d = 6 + k * 4, 1 if k % 2 else -1
            p.poly([(x, y), (x + 3 * d, y + 1), (x + 3 * d, y + 4), (x + d, y + 3)], RED); p.dot(x, y, GRN); p.poly([(x, y + 2), (x - 2 * d, y + 3), (x - 2 * d, y + 5)], RED)
    p.rect((16, 28, 31, 31), GRN); p.rect((18, 26, 29, 27), GRN); p.rect((20, 26, 21, 27), RED); p.rect((26, 26, 27, 27), RED)


def grape_harvest(p):
    p.line([(0, 4), (47, 6)], BRN, 2); p.rect((6, 4, 8, 34), BRN)          # the vine
    for x, y in ((3, 7), (14, 4), (24, 7), (36, 5), (44, 8)): p.poly([(x - 4, y), (x, y - 3), (x + 4, y), (x + 2, y + 4), (x - 2, y + 4)], GRN)
    grapes(p, 16, 9, PURP, WHT); grapes(p, 40, 11, PURP, WHT, 3)
    p.line([(29, 7), (29, 11)], BRN); grapes(p, 29, 12, PURP, WHT)
    p.poly([(13, 26), (36, 26), (33, 34), (16, 34)], BRN)                  # the basket
    for x in range(16, 34, 4): p.rect((x, 29, x + 1, 32), BG)
    for x in (16, 20, 24, 28, 32): p.circle(x, 25, 2, PURP); p.dot(x - 1, 24, WHT)
    arm(p, 31, 22, -1, WHT)


def olive_harvest(p):
    p.rect((15, 14, 18, 31), BRN); p.line([(16, 18), (9, 10)], BRN, 2); p.line([(17, 18), (25, 9)], BRN, 2)
    for x, y, r in ((8, 8, 6), (17, 6, 5), (26, 8, 6)): p.circle(x, y, r, DGRN)
    for x, y in ((5, 6), (9, 10), (13, 5), (18, 8), (22, 5), (26, 11), (29, 7), (10, 5)): p.rect((x, y, x + 1, y + 1), PURP)
    p.poly([(1, 31), (33, 31), (30, 34), (4, 34)], WHT)                    # a sheet to catch them
    for x in (5, 9, 13, 20, 24, 28): p.rect((x, 32, x + 1, 33), PURP)
    for x, y in ((8, 19), (12, 25), (23, 21), (26, 26)): p.rect((x, y, x + 1, y + 1), PURP)
    person(p, 38, 14, WHT, PURP, BRN); p.line([(38, 23), (29, 3)], BRN); p.rect((35, 22, 38, 23), SKIN)  # and a long stick
    p.rect((35, 34, 46, 34), DGRN)


def hazelnut_picking(p):
    p.line([(0, 6), (20, 9), (38, 4)], BRN, 2)                             # a loaded branch
    for x, y in ((6, 4), (28, 4), (40, 5)): p.ell((x - 5, y - 3, x + 5, y + 4), GRN); p.line([(x - 4, y), (x + 4, y)], DGRN)
    for x, y in ((13, 14), (26, 14)):                                      # nuts in their frills
        for a, b in ((-3, 0), (3, 0), (0, 4)):
            p.poly([(x + a - 4, y + b - 2), (x + a, y + b - 5), (x + a + 4, y + b - 2), (x + a + 3, y + b + 2), (x + a - 3, y + b + 2)], GRN)
            p.circle(x + a, y + b + 1, 2, ORG); p.dot(x + a - 1, y + b, WHT)
    p.poly([(4, 26), (32, 26), (29, 34), (7, 34)], BRN)                    # a basketful
    for x in range(7, 30, 4): p.circle(x, 25, 2, ORG); p.dot(x - 1, 24, WHT); p.rect((x, 29, x, 33), ORG)
    arm(p, 32, 15, -1, DGRN, hand=ORG)
    for x, y in ((38, 31), (43, 28), (44, 33)): p.circle(x, y, 1, ORG)


def tea_picking(p):
    p.rect((0, 0, 47, 9), SKY); p.ell((4, 2, 16, 6), WHT); p.ell((34, 3, 45, 7), WHT)  # clouds on the hills
    p.poly([(0, 14), (14, 5), (28, 12), (40, 6), (47, 10), (47, 34), (0, 34)], DGRN)
    for j in range(5):                                                     # rows of tea
        y = 14 + j * 5
        for x in range(-2 + j % 2 * 3, 47, 6): p.chord((max(x, 0), y, x + 6, y + 6), 180, 360, GRN)
    p.rect((21, 9, 27, 15), RED); p.rect((23, 11, 27, 14), BG); p.rect((20, 15, 28, 25), RED); p.rect((21, 20, 27, 25), WHT)  # a picker in a headscarf
    p.rrect((11, 12, 19, 25), 2, WHT); p.rect((13, 9, 19, 12), GRN)        # a basket on the back
    for y in (15, 18, 21): p.rect((12, y, 18, y), DGRN)
    p.rect((28, 17, 34, 19), RED); p.rect((35, 17, 36, 20), BG); p.rect((37, 16, 38, 18), BG); p.rect((0, 34, 47, 35), DGRN)


def hay_bale(p):
    p.circle(8, 7, 4, ORG)
    p.rect((0, 24, 47, 34), YEL)                                           # stubble
    for x, y in ((2, 27), (9, 31), (18, 33), (29, 33), (38, 28), (44, 32)): p.rect((x, y, x + 3, y), BRN)
    for cx, cy, r in ((17, 21, 10), (36, 23, 8)):                          # round bales
        p.circle(cx, cy, r, BRN); p.circle(cx, cy, r - 1, YEL)
        for q in range(r - 3, 0, -3): p.ring((cx - q, cy - q, cx + q, cy + q), ORG)
        p.dot(cx, cy, BRN)
    p.line([(28, 3), (27, 30)], BRN, 2); p.rect((24, 26, 31, 27), SLATE); p.rect((24, 27, 24, 32), SLATE); p.rect((27, 27, 28, 32), SLATE); p.rect((31, 27, 31, 32), SLATE)  # a fork
    p.line([(36, 5), (39, 7), (42, 5)], SLATE); p.line([(42, 9), (44, 11), (46, 9)], SLATE)


def setting_up_stove(p):
    p.rect((6, 14, 26, 31), INK); p.rect((4, 12, 28, 14), GREY); p.rect((8, 31, 10, 34), INK); p.rect((22, 31, 24, 34), INK)  # the stove
    p.rect((10, 18, 22, 25), GREY); p.rect((12, 20, 20, 24), RED); p.poly([(13, 24), (16, 20), (19, 24)], YEL); p.rect((11, 28, 21, 29), GREY)
    p.rect((13, 1, 18, 12), GREY); p.rect((13, 1, 34, 5), GREY)            # its pipe, being joined
    p.rect((13, 8, 18, 8), INK); p.rect((24, 1, 24, 5), INK); p.rect((36, 1, 47, 5), GREY); p.rect((40, 1, 40, 5), INK)
    arm(p, 33, 6, -1, RED); p.rect((30, 1, 30, 5), INK)
    p.poly([(33, 22), (46, 22), (44, 34), (35, 34)], GREY); p.arc((33, 15, 46, 28), 180, 360, INK)  # a bucket of kindling
    for x in (35, 38, 41): p.rect((x, 18 + x % 2, x + 1, 23), YEL)
    p.rect((35, 26, 44, 27), INK)


def chopping_firewood(p):
    p.rect((10, 23, 28, 34), BRN); p.ell((10, 20, 28, 26), YEL); p.ring((14, 21, 24, 25), BRN)  # the block
    p.poly([(12, 8), (17, 10), (16, 22), (10, 20)], YEL); p.poly([(10, 7), (12, 8), (10, 20), (8, 19)], BRN)  # a log in two
    p.poly([(26, 8), (22, 10), (22, 22), (28, 20)], YEL); p.poly([(28, 7), (26, 8), (28, 20), (30, 19)], BRN)
    p.poly([(16, 3), (23, 3), (22, 9), (19, 13), (17, 9)], GREY); p.rect((16, 2, 23, 4), SLATE); p.line([(20, 3), (36, 9)], RED, 3)  # the axe
    for r, y in enumerate((31, 25, 19)):                                   # the pile by the wall
        for k in range(3 - r // 2): p.circle(35 + k * 6 - (r % 2) * 1, y, 3, BRN) if 35 + k * 6 < 46 else None
        for k in range(2): p.circle(35 + k * 6 - (r % 2), y, 2, YEL); p.dot(35 + k * 6 - (r % 2), y, BRN)
    for x, y in ((4, 26), (7, 30), (2, 32), (6, 15)): p.rect((x, y, x + 2, y), YEL)


def shoveling_snow(p):
    p.rect((0, 0, 47, 35), SKY)
    p.rect((30, 9, 45, 34), BRN); p.poly([(27, 10), (37, 2), (47, 10)], RED); p.poly([(27, 8), (37, 1), (47, 8), (47, 6), (37, 1)], WHT)  # home
    p.rect((35, 18, 41, 34), RED); p.rect((39, 25, 39, 26), WHT); p.rect((31, 13, 34, 16), BG); p.rect((42, 13, 44, 16), BG)
    p.rect((0, 31, 47, 35), WHT); p.chord((-2, 20, 12, 42), 180, 360, WHT); p.chord((41, 27, 50, 38), 180, 360, WHT)
    p.rect((20, 11, 25, 15), BG); p.rect((19, 9, 26, 11), RED); p.rect((22, 7, 23, 9), WHT)  # someone in a woolly hat
    p.rect((19, 16, 26, 25), INK); p.rect((19, 16, 26, 17), RED); p.rect((19, 26, 21, 31), BRN); p.rect((24, 26, 26, 31), BRN)
    p.line([(27, 14), (12, 25)], BRN); p.rect((14, 19, 20, 21), INK); p.poly([(13, 22), (15, 27), (9, 29), (7, 25)], RED); p.poly([(8, 24), (12, 21), (13, 24)], WHT)
    for x, y in ((3, 4), (10, 8), (15, 3), (28, 3), (4, 14), (11, 15), (26, 6)): p.rect((x, y, x + 1, y + 1), WHT)
    p.rect((0, 35, 47, 35), WHT)


def highland_migration(p):
    p.poly([(8, 3), (22, 18), (0, 18), (0, 10)], SLATE); p.poly([(30, 1), (47, 16), (47, 20), (14, 20)], SLATE)  # up to the pasture
    p.poly([(8, 3), (12, 7), (8, 9), (4, 7)], WHT); p.poly([(30, 1), (36, 6), (30, 9), (24, 7)], WHT)
    p.rect((0, 18, 47, 34), GRN)
    p.rrect((17, 17, 31, 25), 2, BRN); p.poly([(30, 18), (36, 12), (40, 15), (39, 18), (33, 22)], BRN); p.rect((35, 9, 36, 13), BRN)  # a loaded mule
    for x in (18, 21, 27, 30): p.rect((x, 25, x + 1, 32), BRN)
    p.rrect((18, 9, 30, 17), 2, RED); p.rect((21, 9, 22, 20), WHT); p.rect((26, 9, 27, 20), WHT)
    for x, y in ((2, 22), (6, 28)):                                        # and the sheep behind
        p.rrect((x, y, x + 9, y + 5), 2, WHT); p.rect((x + 9, y, x + 11, y + 3), BRN); p.rect((x + 1, y + 5, x + 2, y + 6), BRN); p.rect((x + 7, y + 5, x + 8, y + 6), BRN)
    p.rect((41, 15, 45, 19), BRN); p.rect((40, 13, 46, 15), RED); p.rect((41, 20, 45, 27), WHT); p.rect((41, 28, 42, 33), RED); p.rect((44, 28, 45, 33), RED)


def spring_cleaning(p):
    p.rect((3, 2, 29, 23), WHT); p.rect((5, 4, 27, 21), SKY); p.rect((15, 4, 17, 21), WHT)  # wide open windows
    p.circle(23, 8, 3, YEL); p.rect((5, 18, 27, 21), GRN)
    p.poly([(4, 1), (12, 1), (9, 12), (4, 20)], YEL); p.poly([(21, 1), (30, 1), (30, 20), (26, 12)], YEL)
    for x in (6, 9, 25, 28): p.line([(x, 2), (x - 1, 12)], WHT)
    p.poly([(4, 25), (18, 25), (16, 34), (6, 34)], RED); p.ell((4, 22, 18, 27), WHT); p.circle(8, 22, 2, WHT); p.circle(14, 21, 2, WHT)  # a foaming bucket
    p.line([(40, 1), (34, 23)], RED, 2); p.poly([(30, 23), (39, 24), (41, 34), (27, 34)], YEL)  # a broom
    for x in range(29, 40, 3): p.line([(x + 1, 27), (x, 33)], RED)
    p.rect((42, 14, 46, 27), GRN); p.rect((43, 11, 45, 13), WHT); p.rect((40, 10, 44, 11), WHT); p.rect((43, 18, 45, 23), WHT); p.rect((20, 30, 25, 34), SKY); p.rect((20, 30, 25, 31), WHT)


def carpet_washing(p):
    p.rect((3, 5, 35, 33), RED); p.frame((5, 7, 33, 31), BLUE, 2); p.frame((8, 10, 30, 28), YEL)  # a rug in the yard
    for y in range(5, 34, 2): p.rect((1, y, 2, y), WHT); p.rect((36, y, 37, y), WHT)
    p.poly([(19, 11), (27, 19), (19, 27), (11, 19)], BLUE); p.poly([(19, 14), (24, 19), (19, 24), (14, 19)], YEL); p.rect((18, 18, 20, 20), RED)
    for x, y in ((10, 12), (27, 12), (10, 25), (27, 25)): p.rect((x, y, x + 1, y + 1), YEL)
    for x, y, r in ((25, 8, 3), (30, 10, 4), (22, 11, 2), (34, 15, 3), (29, 16, 2)): p.circle(x, y, r, WHT)  # foam
    p.rect((28, 11, 40, 13), YEL); p.rect((29, 14, 39, 15), BLUE); arm(p, 32, 7, -1, BLUE)
    p.line([(47, 30), (41, 28), (40, 22)], BLUE, 2)
    for x, y in ((39, 18), (42, 17), (44, 20), (38, 21)): p.dot(x, y, BLUE)


def rolling_yufka(p):
    p.ell((1, 9, 36, 34), BRN); p.ell((3, 9, 34, 32), WHT)                 # a sheet as wide as the table
    for x, y in ((9, 18), (15, 27), (22, 14), (28, 22), (12, 22), (20, 29), (26, 27)): p.rect((x, y, x + 1, y), YEL)
    p.line([(1, 26), (36, 12)], YEL, 3); p.line([(1, 27), (36, 13)], BRN)   # a long thin pin
    p.rect((7, 13, 12, 24), SKIN); p.rect((7, 1, 12, 14), RED); p.rect((24, 7, 29, 18), SKIN); p.rect((24, 1, 29, 8), RED)  # two hands on it
    for k in range(5): p.ell((37, 24 + k * 2 - 2, 47, 28 + k * 2 - 2), WHT if k % 2 else YEL)
    for x, y in ((40, 6), (44, 9), (40, 13)): p.circle(x, y, 2, WHT)       # balls of dough
    p.rect((37, 33, 46, 34), BRN)


def sorting_beans(p):
    p.ell((1, 6, 36, 33), BRN); p.ell((3, 8, 34, 31), YEL)                 # a tray on the knees
    for k, (x, y) in enumerate(((8, 14), (13, 11), (19, 10), (25, 12), (8, 20), (13, 17), (18, 15), (12, 24), (17, 21), (22, 26), (18, 28), (27, 26), (30, 20))):
        p.rect((x, y, x + 2, y + 1), WHT); p.dot(x + (k % 2) * 2, y + 2, WHT)
    for x, y in ((10, 27), (22, 13), (15, 14)): p.rect((x, y, x + 1, y + 1), BRN)  # stones to pick out
    arm(p, 24, 17, -1, RED); p.rect((22, 19, 23, 20), BRN)
    p.poly([(38, 25), (47, 25), (45, 33), (40, 33)], RED); p.rect((40, 24, 41, 24), BRN); p.rect((43, 23, 44, 24), BRN)  # a bowl for those
    p.poly([(38, 13), (39, 3), (46, 3), (47, 13)], WHT); p.rect((40, 1, 45, 3), BRN); p.rect((41, 6, 44, 9), RED)


def drying_grapes(p):
    p.circle(6, 6, 4, ORG); p.rect((13, 6, 14, 6), ORG); p.rect((11, 11, 12, 11), ORG); p.rect((6, 12, 6, 13), ORG)
    p.poly([(20, 1), (47, 1), (47, 10), (20, 10)], GRN)                    # the vines
    for x in (23, 30, 37, 44): p.rect((x, 6, x, 13), BRN); p.circle(x - 2, 6, 1, PURP); p.circle(x + 1, 8, 1, PURP)
    for x, c, d in ((1, GRN, WHT), (17, PURP, WHT), (33, BRN, ORG)):        # three sheets: fresh, drying, raisins
        p.rect((x, 16, x + 13, 34), WHT)
        for j in range(4):
            for i in range(4 if j % 2 else 3):
                a, b = x + 1 + i * 3 + (0 if j % 2 else 2), 18 + j * 4
                p.rect((a, b, a + 1, b + (2 if c != BRN else 1)), c)
    p.rect((15, 24, 16, 25), ORG); p.rect((31, 24, 32, 25), ORG)


def walnut_harvest(p):
    p.rect((0, 0, 47, 10), GRN); p.rect((0, 0, 47, 0), GRN)
    for x in range(0, 48, 8): p.chord((x - 1, 5, x + 8, 15), 0, 180, GRN)
    for x, y in ((4, 4), (14, 7), (24, 3), (33, 8), (42, 4)): p.circle(x, y, 2, DGRN); p.dot(x, y - 1, YEL)  # nuts still in green
    p.line([(47, 30), (28, 7)], BRN, 2); arm(p, 40, 24, -1, WHT, hand=YEL)  # a pole shakes them down
    for x, y in ((8, 19), (19, 17), (29, 20)): p.circle(x, y, 3, BRN); p.line([(x, y - 2), (x, y + 2)], YEL)
    p.line([(8, 14), (8, 15)], WHT); p.line([(19, 13), (19, 13)], WHT)
    p.circle(9, 29, 5, DGRN); p.circle(10, 29, 3, BRN); p.line([(10, 27), (10, 31)], YEL)  # one splitting its husk
    p.circle(24, 29, 5, BRN); p.circle(24, 29, 4, YEL); p.rect((24, 25, 24, 33), BRN); p.rect((21, 28, 22, 30), BRN); p.rect((26, 28, 27, 30), BRN)  # and one cracked
    p.rect((0, 34, 47, 35), DGRN)


def sheep_shearing(p):
    p.rrect((8, 10, 33, 26), 4, WHT)                                       # half woolly, half bare
    for x, y in ((9, 11), (14, 9), (19, 9), (9, 17), (9, 23), (14, 26)): p.circle(x, y, 3, WHT)
    p.rrect((22, 13, 34, 26), 2, SKIN)
    for x in (11, 16, 26, 31): p.rect((x, 26, x + 2, 33), INK)
    p.rrect((32, 7, 41, 18), 2, INK); p.rect((29, 9, 32, 11), INK); p.rect((36, 11, 37, 12), WHT); p.rect((33, 5, 38, 8), WHT); p.rect((39, 16, 41, 16), SKIN)
    for x, y in ((12, 14), (17, 13), (13, 20), (18, 21)): p.arc((x - 2, y - 2, x + 2, y + 2), 180, 360, INK)
    p.rect((21, 4, 24, 14), RED); p.rect((20, 14, 25, 15), INK); arm(p, 24, 4, 1, BRN, n=9) ; p.rect((20, 16, 25, 16), INK)  # the clippers
    for x, y in ((3, 31), (7, 32), (21, 32), (37, 31), (42, 30), (45, 33), (40, 33)): p.circle(x, y, 2 if y < 33 else 1, WHT)  # wool
    p.rect((0, 34, 47, 34), BRN)


def winter_coal(p):
    p.poly([(1, 33), (5, 23), (11, 16), (17, 14), (23, 20), (28, 27), (31, 33)], INK)  # the heap
    for x, y in ((9, 21), (15, 17), (13, 26), (20, 23), (24, 29), (7, 29), (18, 30)): p.poly([(x, y), (x + 3, y - 1), (x + 3, y + 1), (x + 1, y + 2)], SLATE)
    p.line([(33, 3), (22, 21)], BRN, 2); p.rect((31, 2, 36, 3), BRN); p.poly([(17, 18), (24, 21), (21, 28), (15, 25)], SLATE); p.rect((17, 19, 20, 22), INK)  # a shovel
    p.rrect((33, 15, 46, 33), 2, YEL); p.rect((36, 12, 43, 15), YEL); p.rect((35, 15, 44, 16), BRN); p.poly([(37, 13), (40, 10), (43, 13)], INK)  # a sack
    p.rect((36, 21, 43, 28), BRN); p.rect((38, 23, 41, 26), INK)
    for x, y in ((4, 5), (12, 8), (20, 4), (42, 5), (26, 10), (4, 14)): p.line([(x - 1, y), (x + 1, y)], WHT); p.line([(x, y - 1), (x, y + 1)], WHT)  # it is snowing
    p.rect((0, 34, 47, 34), WHT)


DRAW = {s: globals()[s.replace('-', '_')] for s in ORDER}


if __name__ == '__main__':
    out = sys.argv[1]
    os.makedirs(out, exist_ok=True)
    for slug in ORDER:
        p = Pic(); DRAW[slug](p); im = p.im
        cols = sorted({c[:3] for c in im.get_flattened_data()})
        if len(cols) > MAX_COLOURS: sys.exit(f'{slug}: {len(cols)} colours, more than {MAX_COLOURS}')
        near = min(((math.dist(a, b), a, b) for a, b in itertools.combinations(cols, 2)), default=(999, None, None))
        if near[0] < MIN_DISTANCE: sys.exit(f'{slug}: colours {near[1]} and {near[2]} are only {near[0]:.0f} apart')
        im.convert('RGB').save(os.path.join(out, f'szn-{slug}.png'))
        print(f'szn-{slug}: {NAMES[slug]}, {len(cols)} colours, nearest pair {near[0]:.0f}')

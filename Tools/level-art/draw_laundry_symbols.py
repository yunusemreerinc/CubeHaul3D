"""Draws the Laundry Symbols theme's levels (LevelSources/laundry-symbols), one pixel per cube.

Twenty-four things a care label says, each on a 48 x 36 board of pale rose: wash at 30, 40, 60 and 90 degrees, wash by
hand, do not wash, gentle wash, bleach allowed, non-chlorine bleach, do not bleach, tumble dry low and normal, do not
tumble dry, line dry, drip dry, dry flat, dry in the shade, iron low, medium and high, do not iron, dry clean, do not
dry clean and professional wet cleaning. Each is a stitched label with the idea in colour, and beside it something that
is cared for that way (towels at 60, a woolly hat kept out of the dryer). Drawn from simple shapes only, not traced
from any label's artwork. No writing: the professional cleaning circles hold a hanger and drops instead of letters;
only the four wash temperatures are digits. The levels are played by measured difficulty, not in this order.

Colours too close together merge into one when a picture is made into a level, so the script stops if any two colours
of a picture are nearer than MIN_DISTANCE (RGB), and if a picture has more than MAX_COLOURS colours.

    python3 Tools/level-art/draw_laundry_symbols.py LevelSources/laundry-symbols

The pictures are drawn 48 x 36; those whose top row and bottom row are each one colour were then made 48 x 48
by Tools/level-art/pad_to_48x48.py (six rows more above and below): run it again after drawing them.

Needs Pillow.
"""
import itertools, math, os, sys
from PIL import Image, ImageDraw

W, H = 48, 36
MIN_DISTANCE = 40
MAX_COLOURS = 6
BG = '#f3d7df'                                                             # pale rose
INK, SLATE, GREY, WHT = '#2a2b40', '#646c86', '#a9b0c2', '#ffffff'
RED, ORG, YEL, GRN = '#dc3545', '#f28c38', '#f8c831', '#36a862'
TEAL, SKY, BLUE, NAVY = '#1f9c9c', '#74c2ee', '#2f6fd0', '#25438a'
PURP, PINK, SKIN, BRN = '#7d4fc4', '#e8649a', '#edb087', '#8b5535'

ORDER = ['wash-30', 'wash-40', 'wash-60', 'wash-90', 'hand-wash-symbol', 'do-not-wash', 'gentle-wash', 'bleach-allowed',
         'non-chlorine-bleach', 'do-not-bleach', 'tumble-dry-low', 'tumble-dry-normal', 'do-not-tumble-dry', 'line-dry',
         'drip-dry', 'dry-flat', 'dry-in-shade', 'iron-low', 'iron-medium', 'iron-high', 'do-not-iron', 'dry-clean',
         'do-not-dry-clean', 'wet-clean']
NAMES = {s: ' '.join(w if w == 'in' else w.capitalize() for w in s.split('-')) for s in ORDER}
NAMES.update({f'wash-{t}': f'Wash at {t}' for t in (30, 40, 60, 90)})
NAMES['non-chlorine-bleach'] = 'Non-Chlorine Bleach'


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


DIGITS = {'0': ('111', '101', '101', '101', '111'), '3': ('111', '001', '111', '001', '111'),
          '4': ('101', '101', '111', '001', '001'), '6': ('111', '100', '111', '101', '111'),
          '9': ('111', '101', '111', '001', '111')}


DROP = ('00100', '00100', '01110', '11111', '11111', '01110')


def bits(p, x, y, rows, c, s=1):                                           # a small bitmap, each bit s cubes wide
    for j, row in enumerate(rows):
        for i, b in enumerate(row):
            if b == '1': p.rect((x + i * s, y + j * s, x + i * s + s - 1, y + j * s + s - 1), c)


# ---- the label and what it says; cx is the middle of the label ----

def label(p, cx, c):                                                       # 30 wide, stitched on at its corners
    p.rrect((cx - 15, 2, cx + 14, 33), 2, c); p.rrect((cx - 14, 3, cx + 13, 32), 1, WHT)
    for x in range(cx - 12, cx + 12, 4): p.rect((x, 4, x + 1, 4), c); p.rect((x, 31, x + 1, 31), c)


def tub(p, cx, water, digits=None, bars=0):
    p.poly([(cx - 12, 11), (cx + 11, 11), (cx + 8, 26), (cx - 9, 26)], INK)
    p.poly([(cx - 10, 11), (cx + 9, 11), (cx + 7, 24), (cx - 8, 24)], water)
    p.rect((cx - 12, 7, cx - 11, 12), INK); p.rect((cx + 10, 7, cx + 11, 12), INK)
    p.rect((cx - 10, 7, cx + 9, 10), WHT)
    for k in range(4): p.rect((cx - 9 + k * 5, 10, cx - 7 + k * 5, 10), water)  # ripples
    if digits: bits(p, cx - 7, 13, DIGITS[digits[0]], WHT, 2); bits(p, cx + 1, 13, DIGITS[digits[1]], WHT, 2)
    for k in range(bars): p.rect((cx - 9, 28 + k * 2, cx + 8, 28 + k * 2), INK)


def triangle(p, cx, c):
    p.poly([(cx - 1, 6), (cx, 6), (cx + 12, 28), (cx - 13, 28)], INK); p.poly([(cx - 1, 10), (cx, 10), (cx + 8, 26), (cx - 9, 26)], c)


def square(p, cx, c): p.rect((cx - 12, 6, cx + 11, 29), INK); p.rect((cx - 10, 8, cx + 9, 27), c)


def dryer(p, cx, c, dots):
    square(p, cx, WHT); p.ell((cx - 10, 8, cx + 9, 27), INK); p.ell((cx - 8, 10, cx + 7, 25), c)
    for k in range(dots):
        x = cx - 2 + (k * 2 - dots + 1) * 3
        p.rect((x, 16, x + 2, 18), WHT)


def iron(p, cx, c, dots):
    p.poly([(cx - 13, 26), (cx - 9, 15), (cx + 9, 15), (cx + 11, 26)], INK); p.poly([(cx - 10, 24), (cx - 7, 17), (cx + 7, 17), (cx + 9, 24)], c)
    p.rect((cx - 6, 9, cx + 8, 10), INK); p.rect((cx + 7, 9, cx + 9, 16), INK); p.rect((cx - 6, 9, cx - 5, 12), INK)
    for k in range(dots):
        x = cx - 1 + (k * 2 - dots + 1) * 2
        p.rect((x, 20, x + 1, 21), WHT)
    for k in range(dots): p.rect((cx - 9 + k * 7, 28, cx - 5 + k * 7, 28), c)  # the heat under it


def ringed(p, cx, c): p.circle(cx - 1, 17, 12, INK); p.circle(cx - 1, 17, 10, c)


def cross(p, cx, c=RED):
    p.line([(cx - 11, 7), (cx + 10, 28)], c, 3); p.line([(cx + 10, 7), (cx - 11, 28)], c, 3)


# ---- what is cared for that way; x is its left side, about 15 wide ----

def tee(p, x, y, c, trim):
    p.poly([(x + 3, y), (x + 11, y), (x + 14, y + 4), (x + 12, y + 7), (x + 11, y + 6), (x + 11, y + 18), (x + 3, y + 18), (x + 3, y + 6), (x + 2, y + 7), (x, y + 4)], c)
    p.rect((x + 5, y, x + 9, y + 1), trim); p.rect((x + 3, y + 17, x + 11, y + 18), trim)


def sweater(p, x, y, c, trim):
    p.rect((x + 3, y, x + 11, y + 18), c); p.poly([(x + 3, y), (x, y + 4), (x, y + 15), (x + 2, y + 15), (x + 3, y + 7)], c)
    p.poly([(x + 11, y), (x + 14, y + 4), (x + 14, y + 15), (x + 12, y + 15), (x + 11, y + 7)], c)
    p.rect((x + 5, y, x + 9, y + 1), trim); p.rect((x + 3, y + 17, x + 11, y + 18), trim)
    p.rect((x, y + 14, x + 1, y + 15), trim); p.rect((x + 13, y + 14, x + 14, y + 15), trim)
    for k in range(9): p.dot(x + 3 + k, y + 7 + k % 2, trim); p.dot(x + 3 + k, y + 11 + k % 2, trim)  # a knitted zigzag


def dress(p, x, y, c, trim):
    p.rect((x + 4, y, x + 5, y + 3), c); p.rect((x + 9, y, x + 10, y + 3), c); p.rect((x + 4, y + 3, x + 10, y + 9), c)
    p.poly([(x + 4, y + 9), (x + 10, y + 9), (x + 14, y + 25), (x, y + 25)], c); p.rect((x + 4, y + 9, x + 10, y + 10), trim)
    for k in range(4): p.rect((x + 1 + k * 4, y + 23, x + 2 + k * 4, y + 24), trim)


def hanger(p, x, y, c):
    p.rect((x + 7, y + 1, x + 7, y + 3), c); p.rect((x + 7, y, x + 9, y), c); p.line([(x + 7, y + 3), (x + 1, y + 7)], c); p.line([(x + 7, y + 3), (x + 13, y + 7)], c)


def bottle(p, x, y, c, cap):
    p.rect((x + 4, y, x + 8, y + 3), cap); p.rrect((x + 1, y + 5, x + 12, y + 25), 2, c); p.rect((x + 4, y + 4, x + 8, y + 6), c)
    p.rect((x + 9, y + 8, x + 10, y + 13), BG)                             # its handle
    p.rect((x + 3, y + 15, x + 10, y + 22), WHT)


def wash_30(p):
    label(p, 16, SKY); tub(p, 16, SKY, '30')
    tee(p, 32, 8, YEL, ORG)


def wash_40(p):
    label(p, 31, TEAL); tub(p, 31, TEAL, '40')
    for x, y in ((1, 6), (7, 12)):                                         # striped socks
        p.rect((x, y, x + 4, y + 14), RED); p.rrect((x, y + 12, x + 7, y + 17), 2, RED)
        for k in range(3): p.rect((x, y + 3 + k * 4, x + 4, y + 4 + k * 4), YEL)


def wash_60(p):
    label(p, 16, ORG); tub(p, 16, ORG, '60')
    for k, c in enumerate((SKY, WHT, NAVY, SKY)):                          # folded towels
        y = 9 + k * 6
        p.rrect((32, y, 46, y + 5), 2, c); p.rect((41, y, 42, y + 5), NAVY if c != NAVY else SKY)


def wash_90(p):
    label(p, 31, RED); tub(p, 31, RED, '90')
    for x in (3, 7, 11): p.line([(x, 3), (x + 1, 5), (x, 7), (x + 1, 9)], GREY)  # steam over
    p.rrect((0, 12, 14, 20), 3, WHT); p.rect((2, 16, 12, 16), GREY)         # a pillow and sheets
    for k in range(3): p.rect((0, 22 + k * 4, 14, 24 + k * 4), WHT); p.rect((0, 25 + k * 4, 14, 25 + k * 4), SKY)


def hand_wash_symbol(p):
    label(p, 16, TEAL); tub(p, 16, SKY)
    p.poly([(23, 5), (28, 9), (19, 17), (15, 13)], TEAL)                    # a sleeve, and a hand in the water
    p.poly([(15, 12), (20, 16), (14, 21), (8, 22), (7, 20), (11, 18), (8, 17), (9, 15)], SKIN)
    sweater(p, 32, 9, TEAL, WHT)
    for x, y in ((34, 4), (39, 6), (43, 3)): p.circle(x, y, 1, WHT)


def do_not_wash(p):
    label(p, 31, INK); tub(p, 31, SKY); cross(p, 31)
    p.arc((3, 6, 12, 22), 180, 360, INK, 2)                                # a leather bag
    p.rrect((0, 14, 14, 30), 2, BRN); p.rect((0, 19, 14, 19), INK); p.rect((6, 18, 8, 21), SKY)
    for x in range(1, 14, 3): p.dot(x, 28, SKY)


def gentle_wash(p):
    label(p, 16, PURP); tub(p, 16, SKY, bars=2); p.rect((3, 31, 28, 31), WHT)            # twice as gently
    p.line([(14, 21), (20, 14)], PURP); p.poly([(13, 21), (12, 16), (17, 13), (21, 13), (20, 17), (17, 21)], WHT); p.line([(13, 21), (19, 15)], PURP)  # a feather
    dress(p, 32, 5, PINK, PURP)


def bleach_allowed(p):
    label(p, 31, BLUE); triangle(p, 31, SKY)
    bits(p, 26, 13, DROP, WHT, 2)                                          # a drop of it
    bottle(p, 1, 4, BLUE, YEL)
    p.poly([(7, 20), (9, 24), (6, 24), (5, 23)], BLUE)


def non_chlorine_bleach(p):
    label(p, 16, GRN); triangle(p, 16, WHT)
    p.line([(14, 26), (21, 15)], INK, 2); p.line([(9, 26), (18, 11)], INK, 2)
    bottle(p, 33, 4, GRN, YEL)
    p.poly([(37, 25), (37, 21), (42, 20), (42, 23), (39, 25)], GRN); p.line([(36, 26), (40, 22)], YEL)  # a leaf on it


def do_not_bleach(p):
    label(p, 31, NAVY); triangle(p, 31, SKY); cross(p, 31)
    p.rect((1, 4, 13, 12), NAVY); p.rect((1, 12, 6, 31), NAVY); p.rect((8, 12, 13, 31), NAVY)  # dark jeans
    p.rect((1, 4, 13, 5), SKY); p.rect((7, 6, 7, 10), SKY); p.rect((2, 8, 4, 8), SKY); p.rect((10, 8, 12, 8), SKY)
    p.rect((1, 29, 6, 31), SKY); p.rect((8, 29, 13, 31), SKY)


def tumble_dry_low(p):
    label(p, 16, TEAL); dryer(p, 16, TEAL, 1)
    p.rrect((32, 8, 46, 19), 3, YEL); p.rect((36, 19, 42, 21), YEL)         # a baby's bodysuit
    p.poly([(32, 12), (46, 12), (44, 24), (41, 29), (37, 29), (34, 24)], YEL); p.rect((36, 8, 42, 10), WHT)
    for x in (37, 39, 41): p.dot(x, 28, TEAL)
    p.circle(39, 18, 2, ORG); p.dot(37, 16, ORG); p.dot(41, 16, ORG)


def tumble_dry_normal(p):
    label(p, 31, ORG); dryer(p, 31, ORG, 2)
    p.rect((0, 6, 14, 7), INK)                                             # a towel on its rail
    p.rect((2, 5, 12, 28), SKY)
    for y in (10, 13, 23): p.rect((2, y, 12, y + 1), WHT)
    for x in range(2, 13, 2): p.rect((x, 29, x, 30), SKY)


def do_not_tumble_dry(p):
    label(p, 16, PURP); dryer(p, 16, SKY, 0); cross(p, 16)
    p.circle(39, 7, 3, WHT); p.chord((32, 9, 46, 31), 180, 360, PURP)      # a woolly hat
    for k in range(5): p.line([(33 + k * 3, 14), (35 + k * 2, 18)], WHT)
    p.rrect((31, 20, 47, 25), 1, SKY)
    for x in range(32, 47, 3): p.rect((x, 20, x, 25), PURP)


def line_dry(p):
    label(p, 31, BLUE); square(p, 31, WHT); p.chord((21, -2, 40, 18), 0, 180, INK); p.chord((22, -3, 39, 16), 0, 180, SKY)
    p.rect((19, 6, 42, 7), INK); p.rect((17, 5, 44, 5), WHT)
    p.line([(0, 7), (15, 9)], INK)                                         # washing on the line
    tee(p, 0, 9, YEL, BLUE); p.rect((3, 6, 4, 10), BLUE); p.rect((10, 7, 11, 11), BLUE)


def drip_dry(p):
    label(p, 16, NAVY); square(p, 16, SKY)
    for x in (9, 15, 21): p.rect((x, 11, x + 1, 24), INK)
    hanger(p, 32, 2, INK); tee(p, 32, 7, PINK, NAVY)
    for x, y in ((35, 27), (39, 29), (43, 27), (37, 31), (42, 32)): p.rect((x, y, x, y + 1), NAVY)  # it still drips


def dry_flat(p):
    label(p, 31, GRN); square(p, 31, YEL); p.rect((23, 17, 38, 18), INK)
    sweater(p, 0, 5, GRN, WHT)                                             # laid out on a rack
    p.rect((0, 26, 14, 27), INK)
    for x in range(0, 15, 3): p.rect((x, 28, x, 29), INK)
    p.rect((0, 30, 14, 30), INK)


def dry_in_shade(p):
    label(p, 16, PURP); square(p, 16, YEL)
    for k in (6, 11, 16): p.line([(6, 8 + k), (6 + k, 8)], INK, 2)
    p.circle(43, 6, 3, ORG)                                                # out of the sun, under a parasol
    p.chord((32, 10, 46, 26), 180, 360, PURP)
    p.pie((36, 10, 42, 26), 180, 360, YEL)
    p.rect((39, 18, 39, 32), INK); p.rect((35, 32, 43, 32), INK)
    p.rect((33, 25, 37, 30), ORG); p.rect((41, 25, 45, 30), ORG)


def iron_low(p):
    label(p, 31, SKY); iron(p, 31, SKY, 1)
    p.poly([(4, 3), (10, 3), (9, 8), (5, 8)], PURP); p.poly([(5, 8), (9, 8), (12, 26), (7, 32), (2, 26)], PURP)  # a silk tie
    for k in range(5): p.line([(4 - k // 3, 13 + k * 4), (9 + k // 2, 10 + k * 4)], YEL)


def iron_medium(p):
    label(p, 16, ORG); iron(p, 16, ORG, 2)
    p.rect((33, 3, 45, 5), INK); p.rect((33, 6, 38, 32), SLATE); p.rect((40, 6, 45, 32), SLATE); p.rect((33, 6, 45, 12), SLATE)  # wool trousers
    p.rect((35, 12, 35, 32), GREY); p.rect((43, 12, 43, 32), GREY); p.rect((38, 3, 40, 5), ORG)


def iron_high(p):
    label(p, 31, RED); iron(p, 31, RED, 3)
    p.poly([(3, 6), (11, 6), (14, 10), (14, 22), (12, 22), (11, 14), (11, 31), (3, 31), (3, 14), (2, 22), (0, 22), (0, 10)], SKY)  # a cotton shirt
    p.poly([(4, 5), (7, 9), (10, 5), (12, 8), (9, 11), (7, 9), (5, 11), (2, 8)], WHT); p.rect((7, 10, 7, 31), WHT)
    for y in (13, 18, 23, 28): p.dot(7, y, NAVY)
    p.rect((9, 14, 10, 16), NAVY); p.rect((0, 21, 1, 22), WHT); p.rect((13, 21, 14, 22), WHT)


def do_not_iron(p):
    label(p, 16, PINK); iron(p, 16, PINK, 0); cross(p, 16)
    tee(p, 32, 8, INK, PINK)                                               # a printed shirt
    p.poly([(39, 13), (41, 16), (43, 17), (41, 19), (42, 22), (39, 21), (36, 22), (37, 19), (35, 17), (37, 16)], YEL)


def dry_clean(p):
    label(p, 31, NAVY); ringed(p, 31, SKY); hanger(p, 23, 12, INK); p.rect((24, 19, 36, 20), INK)
    hanger(p, 0, 1, INK)                                                   # a suit fresh from the cleaner's
    p.poly([(2, 8), (12, 8), (14, 12), (14, 24), (11, 24), (11, 30), (3, 30), (3, 24), (0, 24), (0, 12)], NAVY)
    p.poly([(5, 8), (9, 8), (7, 16)], WHT); p.rect((7, 9, 7, 14), RED); p.dot(7, 19, SKY); p.dot(7, 22, SKY); p.dot(7, 25, SKY)
    p.rect((10, 14, 12, 14), RED)


def do_not_dry_clean(p):
    label(p, 16, TEAL); ringed(p, 16, WHT); hanger(p, 8, 12, INK); p.rect((9, 19, 21, 20), INK); cross(p, 16)
    p.chord((35, 2, 43, 14), 180, 360, YEL); p.rect((35, 8, 43, 10), YEL); p.rect((37, 6, 41, 9), INK)  # a raincoat
    p.poly([(35, 10), (43, 10), (46, 14), (46, 23), (44, 23), (44, 31), (34, 31), (34, 23), (32, 23), (32, 14)], YEL)
    p.rect((39, 11, 39, 31), TEAL)
    for y in (13, 18, 23): p.rect((38, y, 40, y), INK)
    p.rect((35, 25, 37, 26), TEAL); p.rect((41, 25, 43, 26), TEAL)


def wet_clean(p):
    label(p, 31, TEAL); ringed(p, 31, SKY)
    for x, y in ((30, 9), (25, 13), (35, 13)): bits(p, x - 2, y, DROP, WHT)
    for k in range(2):                                                     # drops and waves
        for j in range(3): p.line([(22 + j * 6, 22 + k * 3), (24 + j * 6, 20 + k * 3), (27 + j * 6, 22 + k * 3)], INK if k else WHT)
    dress(p, 0, 5, RED, INK)
    for x, y in ((6, 19), (9, 23), (4, 24), (7, 27)): p.dot(x, y, WHT)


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
        im.convert('RGB').save(os.path.join(out, f'lau-{slug}.png'))
        print(f'lau-{slug}: {NAMES[slug]}, {len(cols)} colours, nearest pair {near[0]:.0f}')

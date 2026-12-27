"""Draws the Cafe theme's levels (LevelSources/cafe), one pixel per cube.

Twenty-four things seen in a cafe, each on a 48 x 36 board of pale latte: the menu, sugar cubes, a stirrer, a paper cup,
its lid and its sleeve, the tip jar, napkins, the flower on the table, the waiter's tray, a milk frother, coffee beans,
the pager that buzzes, pour-over coffee, a moka pot, the cake dome, bar stools, a bag of coffee, a cup with a name on it
(a scribble, not a word), the ring a cup leaves, chocolate syrup, a saucer, the barista and the table's number. Drawn
from simple shapes only; no brands and no writing. The levels are played by measured difficulty, not in this order.

Colours too close together merge into one when a picture is made into a level, so the script stops if any two colours
of a picture are nearer than MIN_DISTANCE (RGB), and if a picture has more than MAX_COLOURS colours.

    python3 Tools/level-art/draw_cafe.py LevelSources/cafe

The pictures are drawn 48 x 36; those whose top row and bottom row are each one colour were then made 48 x 48
by Tools/level-art/pad_to_48x48.py (six rows more above and below): run it again after drawing them.

Needs Pillow.
"""
import itertools, math, os, sys
from PIL import Image, ImageDraw

W, H = 48, 36
MIN_DISTANCE = 40
MAX_COLOURS = 6
BG = '#f5e2cb'                                                             # pale latte
INK, SLATE, GREY, WHT = '#2b2a35', '#6a7180', '#a9b0bb', '#ffffff'
ESP, BRN, TAN = '#4a2a1a', '#8c5630', '#c9925a'
RED, PINK, ORG, YEL = '#d2433e', '#f08fa8', '#ec8433', '#f2b830'
GRN, DGRN, TEAL, SKY, BLUE = '#45a05a', '#1f5f45', '#1f9a94', '#8ccbe8', '#3170c0'
SKIN = '#dc9a6c'

ORDER = ['cafe-menu', 'sugar-cube', 'coffee-stirrer', 'paper-cup', 'cup-lid', 'tip-jar', 'napkin-holder',
         'table-flower', 'serving-tray', 'cup-sleeve', 'milk-frother', 'coffee-beans', 'order-pager', 'pour-over',
         'moka-pot', 'cake-dome', 'bar-stool', 'coffee-bag', 'named-cup', 'coffee-ring-stain', 'chocolate-syrup',
         'saucer', 'barista', 'table-number']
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


def steam(p, x, y, c, n=3, gap=5):                                         # n wisps, 7 high
    for k in range(n):
        a = x + k * gap
        p.line([(a, y), (a + 1, y + 1), (a + 1, y + 2), (a, y + 3), (a, y + 4), (a + 1, y + 6)], c)


def cup(p, x, y, w, h, c):                                                 # a paper cup, wider at the top
    d = max(1, w // 7)
    p.poly([(x, y), (x + w, y), (x + w - d, y + h), (x + d, y + h)], c)


def mug(p, x, y, c, w=10, h=7):                                            # with its handle on the right
    p.rect((x + w, y + 1, x + w + 3, y + h - 2), c); p.rect((x + w, y + 2, x + w + 1, y + h - 3), BG)
    p.rrect((x, y, x + w, y + h), 2, c); p.rect((x, y, x + w, y + 2), c)


def bean(p, x, y, r, c, split, tilt=1):                                    # a coffee bean, its split leaning with tilt
    p.poly([(x - r, y - 1), (x - r // 2, y - r + 1), (x + r // 2, y - r + 1), (x + r, y - 1), (x + r, y + 1),
            (x + r // 2, y + r - 1), (x - r // 2, y + r - 1), (x - r, y + 1)], c)
    p.line([(x - tilt * r // 2, y - r + 2), (x, y - 1), (x, y + 1), (x + tilt * r // 2, y + r - 2)], split)


def heart(p, x, y, c):                                                     # 7 wide, x, y its middle
    p.rect((x - 3, y - 2, x - 1, y), c); p.rect((x + 1, y - 2, x + 3, y), c); p.rect((x - 2, y - 1, x + 2, y + 1), c)
    p.rect((x - 1, y + 2, x + 1, y + 2), c); p.dot(x, y + 3, c)


def cafe_menu(p):
    p.poly([(6, 2), (30, 2), (33, 33), (3, 33)], BRN); p.rect((8, 5, 28, 28), INK); p.rect((10, 30, 26, 34), BG)  # a board on the pavement
    p.rect((14, 7, 20, 11), WHT); p.rect((21, 8, 22, 10), WHT); p.rect((13, 12, 22, 12), WHT)
    for y, c in ((16, RED), (20, YEL), (24, RED)): p.rect((10, y, 12, y + 1), c); p.rect((14, y, 21, y), WHT); p.rect((25, y, 26, y), YEL)
    steam(p, 37, 10, WHT, 2); mug(p, 34, 19, RED, 8, 8); p.rect((36, 19, 41, 20), INK)
    p.rect((32, 28, 46, 29), WHT); p.rect((38, 30, 40, 34), BRN); p.rect((35, 34, 43, 34), BRN)


def sugar_cube(p):
    def cube(x, y, s):                                                     # x, y the top corner
        p.poly([(x, y), (x + s, y + s // 2), (x, y + s), (x - s, y + s // 2)], WHT)
        p.poly([(x - s, y + s // 2 + 1), (x, y + s + 1), (x, y + 2 * s), (x - s, y + s + s // 2)], SKY)
        p.poly([(x + s, y + s // 2 + 1), (x + 1, y + s + 1), (x + 1, y + 2 * s), (x + s, y + s + s // 2)], GREY)
        for a, b in ((-s // 2, s), (-3, s + 4), (-s + 2, s - 1)): p.dot(x + a, y + b, WHT)
        for a, b in ((s // 2, s), (3, s + 4), (s - 2, s - 1)): p.dot(x + a, y + b, WHT)
    cube(11, 14, 10); cube(33, 14, 10); cube(22, 2, 10)
    for x, y in ((2, 32), (22, 31), (23, 28), (44, 33), (45, 13), (3, 14)): p.rect((x, y, x + 1, y), WHT)
    p.poly([(38, 1), (41, 1), (32, 9), (30, 8)], BRN); p.poly([(44, 4), (46, 6), (35, 12), (33, 11)], BRN)  # the tongs


def coffee_stirrer(p):
    p.circle(18, 18, 16, WHT); p.circle(18, 18, 13, ESP)                   # a cup from above
    for r, a, b in ((10, 200, 60), (7, 20, 250), (4, 180, 40)): p.arc((18 - r, 18 - r, 18 + r, 18 + r), a, b, TAN)
    p.poly([(18, 15), (45, 3), (46, 6), (19, 19)], YEL); p.line([(21, 17), (45, 6)], BRN)  # the stick going round
    for x in (37, 41, 45): p.rrect((x, 14, x + 1, 33), 0, YEL); p.rect((x, 32, x + 1, 33), BRN)  # and three more
    p.rect((35, 22, 47, 26), BRN)


def paper_cup(p):
    p.rect((0, 32, 47, 35), BRN)
    cup(p, 9, 10, 22, 22, WHT); p.rect((8, 8, 32, 10), WHT); p.rect((10, 8, 30, 9), ESP)  # full to the brim
    p.poly([(10, 16), (30, 16), (29, 25), (11, 25)], ORG); bean(p, 20, 20, 4, WHT, ORG)
    steam(p, 14, 1, WHT, 3, 5)
    for k in range(4): y = 28 - k * 4; p.rect((37, y, 44, y + 3), WHT); p.rect((36, y, 45, y), ORG)  # a stack of empties
    p.rect((38, 31, 43, 31), WHT)


def cup_lid(p):
    p.circle(17, 18, 16, INK); p.ring((4, 5, 30, 31), SLATE); p.ring((7, 8, 27, 28), SLATE)  # one from above
    p.rrect((13, 9, 21, 11), 1, WHT); p.dot(17, 24, WHT); p.rect((11, 17, 23, 19), SLATE)
    p.rect((37, 5, 44, 6), INK); p.rect((36, 7, 45, 9), INK); p.rect((35, 10, 46, 11), SLATE)  # and one on its cup
    cup(p, 36, 12, 9, 21, WHT); p.rect((36, 18, 45, 26), RED); p.rect((39, 21, 42, 23), WHT)
    p.rect((39, 3, 41, 3), BG)


def tip_jar(p):
    p.rect((0, 33, 47, 35), BRN)
    p.rrect((8, 9, 32, 33), 3, SKY); p.rect((10, 6, 30, 9), WHT); p.rect((10, 12, 11, 28), WHT)  # a jar
    for x, y in ((14, 30), (20, 31), (26, 30), (29, 26), (17, 26), (23, 27)): p.circle(x, y, 2, YEL); p.dot(x, y, BRN)
    p.poly([(16, 2), (26, 4), (24, 15), (14, 13)], GRN); p.rect((19, 7, 21, 10), WHT)  # a note going in
    p.rect((14, 16, 27, 23), WHT); heart(p, 20, 19, GRN)
    p.circle(40, 9, 4, YEL); p.dot(40, 9, BRN); p.line([(40, 1), (40, 3)], WHT); p.circle(39, 29, 3, YEL); p.dot(39, 29, BRN); p.circle(44, 31, 1, YEL)


def napkin_holder(p):
    p.rect((0, 32, 47, 35), BRN)
    for k in range(5): p.poly([(9 + k * 4, 4 + k % 2 * 2), (17 + k * 4, 4 + k % 2 * 2), (17 + k * 4, 28), (9 + k * 4, 28)], WHT if k % 2 == 0 else TEAL)  # napkins
    p.rrect((5, 13, 37, 31), 3, SLATE); p.rrect((8, 16, 34, 29), 2, GREY); p.rect((11, 18, 13, 26), WHT)
    p.circle(23, 22, 4, SLATE); p.circle(23, 22, 2, GREY)
    p.poly([(38, 31), (46, 31), (46, 22)], WHT); p.line([(39, 31), (46, 24)], TEAL)   # one folded beside it


def table_flower(p):
    p.rect((18, 13, 19, 23), GRN); p.poly([(19, 19), (26, 14), (24, 19)], GRN); p.poly([(18, 21), (11, 16), (13, 21)], GRN)
    for a, b in ((0, -5), (5, -1), (3, 4), (-3, 4), (-5, -1)): p.circle(18 + a, 9 + b, 3, PINK)  # one bloom
    p.circle(18, 9, 2, YEL)
    p.poly([(15, 20), (22, 20), (24, 29), (13, 29)], WHT); p.rect((13, 24, 24, 25), TEAL); p.rect((16, 19, 21, 20), WHT)
    p.rect((0, 30, 47, 35), TEAL)
    for x in range(0, 48, 6): p.rect((x, 32, x + 2, 33), WHT)              # the tablecloth
    mug(p, 32, 20, WHT, 8, 7); p.rect((30, 28, 45, 29), WHT); p.rect((34, 22, 38, 23), PINK); steam(p, 34, 11, WHT, 2, 4)


def serving_tray(p):
    p.ell((3, 18, 44, 24), INK); p.rect((3, 20, 44, 21), GREY)             # a tray held high
    cup(p, 7, 7, 8, 11, WHT); p.rect((7, 10, 15, 13), RED); p.rect((6, 6, 16, 7), RED)
    mug(p, 20, 11, WHT, 8, 7); p.rect((22, 11, 26, 12), RED); steam(p, 22, 3, WHT, 2, 4)
    p.poly([(35, 18), (43, 18), (43, 11)], RED); p.poly([(35, 17), (43, 10), (43, 13), (37, 18)], WHT); p.rect((41, 8, 42, 9), RED)  # a slice of cake
    p.poly([(16, 24), (31, 24), (27, 29), (20, 29)], SKIN); p.rect((20, 28, 27, 30), WHT); p.rect((19, 30, 28, 34), INK); p.dot(24, 29, INK)


def cup_sleeve(p):
    cup(p, 4, 6, 20, 27, WHT); p.rect((3, 3, 25, 6), ESP); p.rect((6, 1, 22, 3), ESP)  # a cup wearing one
    p.poly([(4, 13), (25, 13), (23, 26), (6, 26)], TAN)
    for x in range(7, 23, 3): p.line([(x, 14), (x + (1 if x < 14 else -1 if x > 15 else 0), 25)], BRN)
    p.rect((10, 17, 18, 22), WHT); heart(p, 14, 19, RED)
    p.poly([(29, 11), (46, 11), (44, 24), (31, 24)], TAN); p.ell((29, 8, 46, 14), BRN); p.ell((31, 10, 44, 13), BG)  # and a spare
    for x in range(32, 44, 3): p.line([(x, 16), (x, 23)], BRN)
    p.rect((2, 34, 46, 34), ESP)


def milk_frother(p):
    p.poly([(5, 14), (27, 14), (29, 33), (3, 33)], GREY); p.poly([(1, 11), (8, 14), (5, 20)], GREY); p.ell((4, 10, 28, 17), WHT)  # a jug of milk
    p.arc((22, 16, 35, 29), 270, 90, SLATE); p.arc((22, 17, 34, 28), 270, 90, SLATE); p.rect((7, 21, 9, 30), WHT); p.rect((3, 32, 29, 33), SLATE)
    for x, y, r in ((9, 11, 2), (14, 9, 3), (21, 10, 3), (25, 12, 2)): p.circle(x, y, r, WHT)
    p.rrect((15, 1, 20, 6), 1, TEAL); p.rect((17, 7, 18, 12), SLATE)       # the little whisk
    p.rrect((39, 3, 43, 17), 1, TEAL); p.rect((40, 5, 42, 6), WHT); p.rect((41, 18, 41, 27), SLATE); p.ring((38, 27, 44, 31), SLATE)  # another, to show its ring
    for x, y in ((33, 5), (30, 9), (5, 5), (34, 11)): p.circle(x, y, 1, WHT)


def coffee_beans(p):
    for x, y, r, c, t in ((9, 9, 7, BRN, 1), (25, 7, 6, ESP, -1), (40, 9, 7, BRN, 1), (17, 20, 7, ESP, -1), (34, 21, 7, BRN, -1), (7, 27, 6, BRN, -1), (25, 30, 5, BRN, 1), (43, 29, 4, ESP, 1)):
        bean(p, x, y, r, c, TAN, t)
    for x, y in ((6, 6), (37, 6), (31, 18), (4, 25)): p.rect((x, y, x + 1, y), WHT)
    for x, y in ((16, 3), (31, 13), (14, 33), (34, 33), (46, 18), (1, 17)): p.rect((x, y, x + 1, y), TAN)


def order_pager(p):
    p.circle(23, 18, 13, INK); p.ring((12, 7, 34, 29), SLATE)              # a round pager, buzzing
    for k in range(8):
        a = math.pi * k / 4; x, y = round(23 + 9 * math.cos(a)), round(18 + 9 * math.sin(a)); p.rect((x - 1, y - 1, x + 1, y + 1), RED if k % 2 else YEL)
    p.rect((20, 15, 26, 20), WHT); p.rect((27, 16, 28, 18), WHT); p.rect((19, 21, 27, 21), WHT)
    for d in (0, 4):
        p.arc((5 - d, 7 - d, 24, 29 + d), 140, 220, RED); p.arc((22, 7 - d, 41 + d, 29 + d), 320, 40, RED)
    p.rect((20, 1, 21, 3), YEL); p.rect((26, 1, 27, 3), YEL); p.rect((20, 32, 21, 34), YEL); p.rect((26, 32, 27, 34), YEL)


def pour_over(p):
    p.rect((0, 33, 47, 35), BRN)
    p.poly([(8, 10), (30, 10), (22, 20), (16, 20)], WHT); p.rect((10, 10, 28, 11), ESP); p.arc((26, 11, 33, 17), 270, 90, WHT)  # the cone
    for x in (14, 18, 22): p.line([(x, 13), (18 + (x - 18) // 2, 18)], GREY)
    p.rect((9, 20, 29, 21), WHT)
    p.poly([(13, 22), (25, 22), (30, 32), (8, 32)], SKY); p.poly([(11, 27), (27, 27), (29, 32), (9, 32)], ESP); p.rect((19, 22, 19, 26), ESP)  # the glass below
    p.rrect((34, 9, 45, 22), 2, GREY); p.rect((36, 7, 43, 9), BRN); p.rect((39, 5, 40, 6), BRN); p.rect((36, 12, 37, 19), WHT)  # a kettle with a thin neck
    p.line([(34, 19), (30, 14), (27, 5), (21, 3)], GREY, 2); p.rect((20, 4, 20, 9), SKY)


def moka_pot(p):
    p.poly([(14, 6), (29, 6), (26, 17), (17, 17)], GREY); p.poly([(14, 6), (9, 8), (15, 11)], GREY); p.poly([(13, 6), (30, 6), (24, 3), (19, 3)], SLATE); p.rect((20, 1, 23, 2), INK)
    p.rect((16, 17, 27, 18), SLATE); p.poly([(17, 19), (26, 19), (31, 29), (12, 29)], GREY)  # two eight-sided halves
    p.rect((20, 7, 20, 16), WHT); p.poly([(20, 19), (20, 28), (17, 28), (19, 19)], WHT); p.line([(24, 7), (23, 16)], SLATE); p.line([(24, 19), (27, 28)], SLATE)
    p.poly([(29, 7), (36, 7), (37, 19), (34, 19), (33, 10), (29, 10)], INK)
    p.rect((7, 30, 36, 31), INK)
    for x in range(10, 34, 5): p.poly([(x, 34), (x + 1, 32), (x + 3, 32), (x + 4, 34)], BLUE)
    steam(p, 3, 1, WHT, 2, 4)
    p.rrect((39, 25, 46, 32), 2, WHT); p.rect((39, 25, 46, 26), INK); p.rect((38, 33, 47, 34), WHT)


def cake_dome(p):
    p.chord((6, 3, 41, 45), 180, 360, SKY); p.rect((6, 23, 41, 25), SKY); p.rect((22, 1, 25, 3), BRN)  # the glass
    p.arc((10, 7, 37, 41), 190, 235, WHT); p.arc((11, 7, 38, 41), 190, 235, WHT)
    p.rect((14, 14, 34, 25), BRN); p.rect((14, 12, 34, 15), WHT); p.rect((14, 19, 34, 20), WHT)  # the cake
    for x in (15, 20, 25, 30, 34): p.rect((x, 16, x, 17), WHT)
    for x in (16, 21, 26, 31): p.circle(x + 0, 11, 1, RED)
    p.rect((3, 26, 44, 27), WHT); p.rect((20, 28, 27, 31), WHT); p.poly([(20, 31), (27, 31), (33, 34), (14, 34)], WHT)


def bar_stool(p):
    p.rect((0, 2, 47, 5), BRN); p.rect((0, 6, 47, 7), ESP)                 # the counter
    for x, c in ((4, RED), (27, TEAL)):
        p.rrect((x, 11, x + 16, 15), 2, c); p.rect((x + 2, 12, x + 7, 12), WHT); p.rect((x + 2, 16, x + 14, 16), ESP)
        for a, b in ((x + 3, x), (x + 13, x + 16)): p.line([(a, 17), (b, 34)], ESP, 2)
        p.rect((x + 1, 25, x + 15, 26), ESP); p.line([(x + 8, 17), (x + 8, 33)], ESP)


def coffee_bag(p):
    p.poly([(7, 7), (29, 7), (31, 33), (5, 33)], TAN); p.rect((7, 3, 29, 7), BRN); p.rect((5, 4, 31, 5), RED)  # a bag folded over
    p.line([(9, 9), (8, 31)], BRN); p.line([(27, 9), (28, 31)], BRN)
    p.rect((11, 14, 25, 28), WHT); p.rect((11, 14, 25, 15), RED); bean(p, 18, 21, 5, ESP, WHT); p.circle(18, 10, 1, ESP)
    for x, y, r in ((38, 31, 3), (44, 29, 3), (40, 24, 3)): bean(p, x, y, r + 1 if x < 44 else r, ESP, TAN)
    p.line([(46, 8), (39, 15)], BRN, 2); p.ell((33, 13, 41, 20), BRN); p.ell((35, 14, 39, 17), ESP)  # a scoop


def named_cup(p):
    cup(p, 6, 8, 21, 25, WHT); p.rect((5, 5, 28, 8), TEAL); p.rect((8, 2, 25, 5), TEAL)
    p.line([(10, 17), (12, 14), (13, 19), (15, 15), (17, 19), (18, 15), (20, 18), (23, 16)], INK)  # a scribble for a name
    p.rect((11, 23, 22, 23), INK); heart(p, 16, 27, RED)
    p.line([(26, 17), (35, 9)], INK, 3); p.line([(29, 14), (34, 10)], RED, 3)  # the marker
    p.dot(25, 18, INK)
    arm(p, 33, 11, -1, TEAL)
    p.rect((3, 34, 30, 34), INK)


def coffee_ring_stain(p):
    p.rect((2, 2, 45, 33), WHT)                                            # rings on a sheet of paper
    for k in (0, 1): p.arc((5 + k, 5 + k, 25 - k, 25 - k), 20, 340, BRN)
    p.arc((7, 7, 23, 23), 60, 200, TAN); p.arc((17, 15, 35, 32), 100, 60, TAN); p.arc((18, 16, 34, 31), 150, 20, TAN)
    for x, y, r in ((31, 7, 2), (36, 11, 1), (29, 12, 1), (9, 29, 1), (13, 31, 1)): p.circle(x, y, r, BRN)
    p.circle(39, 24, 6, RED); p.circle(39, 24, 4, ESP); p.rect((38, 15, 40, 18), RED)  # the culprit
    p.rect((38, 22, 40, 22), TAN); p.poly([(38, 2), (45, 2), (45, 9)], BG)


def chocolate_syrup(p):
    p.rect((7, 17, 23, 30), TAN); p.rect((7, 17, 23, 20), WHT); p.rect((13, 30, 17, 33), WHT); p.rect((8, 33, 22, 34), WHT)  # a tall iced drink
    for x, y, r in ((9, 15, 4), (21, 15, 4), (15, 12, 5)): p.circle(x, y, r, WHT)
    p.line([(8, 17), (12, 14), (16, 17), (20, 14), (23, 16)], ESP, 2); p.line([(12, 11), (15, 9), (18, 11)], ESP, 2)
    for x, h in ((9, 8), (14, 10), (20, 7)): p.rect((x, 21, x + 1, 19 + h), ESP)
    p.poly([(16, 6), (27, 2), (29, 7)], RED)  # the bottle over it
    p.poly([(27, 1), (45, 3), (45, 14), (29, 9)], ESP); p.rect((36, 4, 42, 10), WHT); p.rect((38, 6, 40, 8), RED); p.rect((15, 6, 16, 8), ESP)
    for x, y in ((32, 30), (38, 26), (43, 31)): p.poly([(x, y), (x + 4, y), (x + 4, y + 3), (x, y + 3)], ESP); p.rect((x, y, x + 3, y), RED)


def saucer(p):
    p.ell((1, 2, 34, 34), WHT); p.ring((3, 4, 32, 32), BLUE); p.ring((10, 11, 25, 25), GREY); p.circle(17, 18, 5, SKY)  # one from above
    for k in range(12):
        a = math.pi * k / 6; p.rect((round(17.5 + 11 * math.cos(a)), round(18 + 11 * math.sin(a)), round(17.5 + 11 * math.cos(a)) + 1, round(18 + 11 * math.sin(a))), BLUE)
    p.ell((36, 3, 43, 13), GREY); p.rect((39, 12, 40, 33), GREY); p.rect((38, 5, 39, 9), WHT); p.rect((38, 31, 41, 33), GREY)  # its spoon
    p.circle(27, 27, 4, BRN); p.rect((26, 26, 27, 27), WHT); p.dot(29, 28, WHT)  # and a biscuit


def barista(p):
    p.rect((0, 29, 47, 35), BRN)
    p.rect((12, 6, 21, 14), SKIN); p.rect((11, 3, 22, 6), INK); p.rect((11, 6, 12, 9), INK); p.rect((21, 6, 22, 9), INK); p.rect((14, 9, 15, 10), INK); p.rect((18, 9, 19, 10), INK); p.rect((15, 12, 18, 12), WHT)
    p.rrect((8, 15, 25, 28), 2, WHT); p.rect((12, 17, 21, 28), RED); p.rect((12, 15, 13, 17), RED); p.rect((20, 15, 21, 17), RED); p.rect((14, 22, 19, 25), INK)  # an apron
    p.rect((23, 18, 29, 21), WHT); p.rect((29, 18, 31, 21), SKIN); p.rect((5, 18, 9, 24), WHT); p.rect((5, 24, 8, 27), SKIN)
    p.rect((31, 8, 46, 28), INK); p.rect((31, 8, 46, 11), RED); p.rect((33, 18, 44, 25), BG); p.rect((36, 16, 40, 18), INK); p.rect((38, 19, 38, 21), BRN)  # the machine
    p.rect((36, 22, 40, 25), WHT); p.rect((33, 13, 34, 14), WHT); p.rect((37, 13, 38, 14), WHT); p.rect((42, 13, 43, 14), SKIN)
    p.rect((34, 5, 38, 7), WHT); p.rect((40, 5, 44, 7), WHT)


def table_number(p):
    p.rect((0, 32, 47, 35), BRN)
    p.rrect((9, 2, 29, 23), 2, INK); p.rrect((11, 4, 27, 21), 1, WHT)      # a card on a stand
    p.rect((14, 6, 24, 9), RED); p.poly([(21, 9), (24, 9), (19, 19), (16, 19)], RED)
    p.rect((18, 24, 20, 29), INK); p.rect((13, 29, 25, 31), INK)
    mug(p, 32, 23, WHT, 9, 7); p.rect((34, 25, 39, 26), RED); p.rect((31, 31, 45, 31), WHT); steam(p, 34, 14, WHT, 2, 4)
    p.rect((2, 24, 7, 31), WHT); p.rect((2, 26, 7, 28), YEL); p.rect((3, 22, 6, 23), INK)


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
        im.convert('RGB').save(os.path.join(out, f'caf-{slug}.png'))
        print(f'caf-{slug}: {NAMES[slug]}, {len(cols)} colours, nearest pair {near[0]:.0f}')

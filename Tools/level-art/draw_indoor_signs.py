"""Draws the Indoor Signs theme's levels (LevelSources/indoor-signs), one pixel per cube.

Twenty-four signs seen inside a building, each on a 48 x 36 board of pale mint wall: the emergency exit, a fire alarm,
the stairs, a wet floor, push, pull, open, closed, the assembly point, the prayer room, staff only, the nursing room, a
CCTV notice, no pets, no food or drink, take your shoes off, mind the step, occupied and vacant, wash your hands, take a
number, the opening hours, do not touch, no photography and the "you are here" map. Drawn from simple shapes only: the
colours follow what such signs share everywhere (green for safety, yellow for a warning, a red ring for "do not"), the
pictograms are this project's own. No writing, so they read the same in every language, but for the digits of the queue
ticket. The levels are played by measured difficulty, not in this order.

Colours too close together merge into one when a picture is made into a level, so the script stops if any two colours
of a picture are nearer than MIN_DISTANCE (RGB), and if a picture has more than MAX_COLOURS colours.

    python3 Tools/level-art/draw_indoor_signs.py LevelSources/indoor-signs

The pictures are drawn 48 x 36; those whose top row and bottom row are each one colour were then made 48 x 48
by Tools/level-art/pad_to_48x48.py (six rows more above and below): run it again after drawing them.

Needs Pillow.
"""
import itertools, math, os, sys
from PIL import Image, ImageDraw

W, H = 48, 36
MIN_DISTANCE = 40
MAX_COLOURS = 6
BG = '#d6ebe0'                                                             # pale mint wall
INK, SLATE, GREY, WHT = '#23282f', '#5d6875', '#a4adb8', '#ffffff'
RED, WINE, ORG, YEL = '#dd3b3b', '#97242f', '#f08a34', '#f9c82b'
GRN, DGRN, BLUE, NAVY, SKY = '#23a05a', '#12663a', '#2b72d6', '#1c4185', '#7cc4f0'
TEAL, PINK, SKIN, BRN = '#1a9a95', '#ef86ad', '#ecb48c', '#8a5532'

ORDER = ['emergency-exit', 'fire-alarm', 'stairs-sign', 'wet-floor', 'push-sign', 'pull-sign', 'open-sign', 'closed-sign',
         'assembly-point', 'prayer-room', 'staff-only', 'nursing-room', 'cctv-sign', 'no-pets', 'no-food-or-drink',
         'remove-shoes', 'mind-the-step', 'occupied-vacant', 'wash-your-hands', 'take-a-number', 'opening-hours',
         'do-not-touch', 'no-photography', 'you-are-here-map']
SMALL = {'a', 'or', 'the'}
NAMES = {s: ' '.join(w if w in SMALL else w.capitalize() for w in s.split('-')) for s in ORDER}
NAMES.update({'cctv-sign': 'CCTV Sign', 'occupied-vacant': 'Occupied or Vacant'})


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


DIGITS = {'4': ('101', '101', '111', '001', '001'), '7': ('111', '001', '010', '010', '010')}


def bits(p, x, y, rows, c, s=1):                                           # a small bitmap, each bit s cubes wide
    for j, row in enumerate(rows):
        for i, b in enumerate(row):
            if b == '1': p.rect((x + i * s, y + j * s, x + i * s + s - 1, y + j * s + s - 1), c)


def plate(p, box, c, rim, r=3):                                            # a sign on the wall, with a rim
    p.rrect(box, r, rim); p.rrect((box[0] + 1, box[1] + 1, box[2] - 1, box[3] - 1), max(1, r - 1), c)


def figure(p, head, limbs, c, r=2, w=3):                                   # a pictogram person
    p.circle(*head, r, c)
    for l in limbs: p.line(l, c, w)


def arrow(p, x, y, dx, dy, c, n=6):                                        # tip at x, y; the shaft n cubes behind it
    for k in range(4):
        if dx: p.rect((x - dx * k, y - k, x - dx * k, y + k), c)
        else: p.rect((x - k, y - dy * k, x + k, y - dy * k), c)
    a, b = (x - dx * (n + 3), y - dy * (n + 3)), (x - dx * 3, y - dy * 3)
    g = (0, 1) if dx else (1, 0)
    p.rect((min(a[0], b[0]) - g[0], min(a[1], b[1]) - g[1], max(a[0], b[0]) + g[0], max(a[1], b[1]) + g[1]), c)


def ban(p, cx=24, cy=17, r=16, ring=True):                                 # the red ring; again with ring=False for the bar
    if ring: p.circle(cx, cy, r, RED); p.circle(cx, cy, r - 3, WHT)
    else:
        k = round((r - 2) * 0.707); p.line([(cx - k, cy - k), (cx + k, cy + k)], RED, 3)


def palm(p, x, y, c):                                                      # an open hand, 15 wide and 18 high
    for i, t in enumerate((3, 0, 0, 2)): p.rect((x + 4 + i * 3, y + t, x + 5 + i * 3, y + 10), c)
    p.rect((x + 4, y + 9, x + 14, y + 15), c); p.rect((x + 6, y + 16, x + 12, y + 18), c)
    p.poly([(x + 4, y + 14), (x, y + 9), (x + 1, y + 8), (x + 5, y + 10)], c)


def emergency_exit(p):
    plate(p, (1, 4, 46, 31), GRN, DGRN)
    p.rect((30, 7, 42, 28), WHT); p.rect((33, 10, 42, 28), DGRN)            # the way out
    figure(p, (20, 10), ([(19, 14), (16, 20)], [(19, 14), (25, 17), (28, 15)], [(18, 14), (13, 14), (11, 18)],
                         [(16, 20), (21, 23), (20, 28)], [(16, 20), (13, 25), (7, 25)]), WHT)  # someone running to it
    p.rect((4, 8, 9, 8), WHT); p.rect((4, 11, 8, 11), WHT)                  # fast


def fire_alarm(p):
    p.rrect((3, 3, 28, 32), 3, WINE); p.rrect((3, 3, 28, 30), 3, RED)       # the call point
    p.rrect((7, 7, 24, 26), 2, WHT); p.circle(15, 16, 5, INK); p.circle(15, 16, 3, RED)
    for x, y in ((9, 9), (22, 9), (9, 24), (22, 24)): p.dot(x, y, INK)
    p.poly([(39, 4), (45, 15), (45, 21), (41, 25), (36, 25), (32, 21), (32, 15), (35, 11), (37, 13)], RED)  # fire
    p.poly([(39, 13), (42, 19), (41, 23), (36, 23), (35, 18)], YEL)
    p.rect((32, 28, 45, 29), INK); p.rect((34, 31, 43, 32), INK)


def stairs_sign(p):
    plate(p, (2, 2, 45, 33), BLUE, NAVY)
    for k in range(5): p.rect((8 + k * 7, 28 - k * 4, 42, 30 - k * 4 + 1), WHT)  # the steps
    for k in range(5): p.rect((8 + k * 7, 28 - k * 4, 14 + k * 7, 28 - k * 4), YEL)
    figure(p, (22, 6), ([(21, 9), (20, 15)], [(20, 15), (25, 16), (25, 19)], [(20, 15), (18, 23)], [(22, 10), (27, 12)], [(21, 10), (16, 14)]), WHT, 2, 2)
    arrow(p, 10, 6, 0, -1, YEL, 6)


def wet_floor(p):
    p.ell((1, 27, 46, 34), SKY)                                            # the puddle
    p.poly([(17, 2), (31, 2), (40, 31), (35, 31), (33, 27), (15, 27), (13, 31), (8, 31)], YEL)  # the stand
    p.line([(17, 2), (8, 31)], ORG, 2); p.line([(31, 2), (40, 31)], ORG, 2); p.rect((21, 3, 27, 4), INK)
    figure(p, (20, 10), ([(21, 13), (24, 18)], [(24, 18), (29, 17)], [(24, 18), (30, 21)], [(21, 13), (27, 12)], [(21, 13), (17, 17)]), INK, 2, 2)
    p.line([(16, 24), (19, 23), (22, 24), (25, 23), (28, 24), (31, 23)], INK)
    for x, y in ((5, 22), (43, 21), (41, 12)): p.rect((x, y, x + 1, y + 2), SKY); p.dot(x, y - 1, SKY)


def push_sign(p):
    p.rect((26, 1, 45, 34), BRN); p.rect((29, 4, 42, 15), SKY); p.line([(31, 13), (38, 6)], GREY)  # the door and its pane
    p.rect((29, 19, 36, 31), GREY); p.rect((40, 20, 42, 24), GREY)
    p.rect((1, 21, 9, 30), BLUE)                                           # a hand flat on its plate
    p.rect((10, 22, 23, 29), SKIN); p.rect((22, 17, 25, 31), SKIN); p.poly([(14, 22), (19, 17), (22, 18), (22, 23)], SKIN)
    arrow(p, 21, 8, 1, 0, BLUE, 14)


def pull_sign(p):
    p.rect((26, 1, 45, 34), BRN); p.rect((29, 4, 42, 15), SKY); p.line([(31, 13), (38, 6)], GREY)
    p.rect((21, 17, 27, 18), GREY); p.rect((21, 32, 27, 33), GREY); p.rect((21, 17, 22, 33), GREY)  # the long handle
    p.rect((31, 19, 42, 31), GREY)
    p.rect((1, 21, 7, 30), GRN); p.rect((8, 22, 17, 29), SKIN)             # fingers round it
    for y in (20, 23, 26, 29): p.rect((16, y, 24, y + 1), SKIN)
    p.rect((15, 20, 19, 30), SKIN)
    arrow(p, 3, 8, -1, 0, GRN, 14)


def hanging(p, c, rim):                                                    # a board on a string and a nail
    p.line([(24, 3), (9, 12)], SLATE); p.line([(24, 3), (39, 12)], SLATE); p.circle(24, 3, 1, SLATE)
    plate(p, (3, 11, 44, 33), c, rim)
    p.dot(9, 13, WHT); p.dot(39, 13, WHT)


def open_sign(p):
    hanging(p, GRN, DGRN)
    p.rect((18, 14, 32, 31), WHT); p.rect((20, 16, 30, 31), YEL)           # a door standing open, the light on
    p.poly([(20, 16), (12, 14), (12, 32), (20, 31)], WHT); p.rect((17, 22, 17, 24), DGRN)
    arrow(p, 35, 23, -1, 0, WHT, 5)


def closed_sign(p):
    hanging(p, RED, WINE)
    p.arc((17, 13, 30, 28), 180, 360, WHT, 3); p.rect((17, 20, 19, 22), WHT); p.rect((28, 20, 30, 22), WHT)  # a padlock
    p.rrect((14, 21, 33, 31), 2, YEL); p.rect((22, 24, 25, 26), WINE); p.rect((23, 27, 24, 29), WINE)
    p.rect((6, 21, 10, 22), WHT); p.rect((37, 21, 41, 22), WHT)


def assembly_point(p):
    plate(p, (2, 1, 45, 34), GRN, DGRN)
    for x, y in ((17, 12), (30, 12)): p.circle(x, y, 2, YEL); p.chord((x - 4, y + 3, x + 4, y + 14), 180, 360, YEL)
    p.circle(24, 14, 3, WHT); p.chord((18, 18, 30, 34), 180, 360, WHT)      # people together
    p.rect((17, 26, 31, 26), GRN)
    for sx, sy in ((1, 1), (-1, 1), (1, -1), (-1, -1)):                    # and four ways to them
        x, y = 23.5 - sx * 18.5, 17.5 - sy * 13.5
        p.line([(x, y), (x + sx * 6, y + sy * 5)], WHT, 2)
        p.poly([(x + sx * 8, y + sy * 7), (x + sx * 8, y + sy * 2), (x + sx * 3, y + sy * 7)], WHT)


def prayer_room(p):
    plate(p, (2, 1, 45, 34), TEAL, INK)
    p.chord((14, 8, 33, 30), 180, 360, WHT); p.rect((14, 18, 33, 26), WHT)  # the dome
    p.rect((23, 7, 24, 8), YEL); bits(p, 22, 3, ('011', '110', '110', '011'), YEL)
    for x in (8, 37): p.rect((x, 11, x + 2, 26), WHT); p.poly([(x, 10), (x + 1, 6), (x + 2, 10)], YEL); p.rect((x - 1, 15, x + 3, 15), YEL)
    p.chord((20, 16, 27, 24), 180, 360, INK); p.rect((20, 20, 27, 26), INK)  # its door
    for x in (16, 30): p.rect((x, 20, x + 1, 23), TEAL)
    p.rect((6, 28, 41, 32), RED); p.rect((8, 30, 39, 30), YEL)             # the rug
    for x in range(6, 42, 3): p.dot(x, 28, YEL); p.dot(x, 32, YEL)


def staff_only(p):
    p.rect((2, 1, 27, 34), SLATE); p.rect((4, 3, 25, 34), GREY)            # a door
    p.circle(14, 13, 8, RED); p.rect((9, 12, 19, 14), WHT); p.rect((21, 23, 23, 27), SLATE)
    p.line([(33, 1), (38, 14)], BLUE, 2); p.line([(44, 1), (39, 14)], BLUE, 2); p.rect((37, 13, 40, 15), SLATE)  # a pass on a ribbon
    p.rrect((31, 15, 46, 33), 2, BLUE); p.rect((32, 18, 45, 32), WHT)
    p.circle(38, 21, 2, SLATE); p.chord((34, 24, 42, 32), 180, 360, SLATE); p.rect((34, 30, 43, 30), RED)


def nursing_room(p):
    plate(p, (2, 1, 45, 34), PINK, WINE)
    p.circle(17, 8, 4, WHT); p.chord((7, 13, 27, 45), 180, 360, WHT)       # a parent
    p.rect((7, 29, 27, 32), WHT)
    p.ell((13, 19, 29, 27), YEL); p.circle(12, 20, 3, SKIN); p.dot(11, 20, WINE)  # the baby in a blanket
    p.line([(9, 26), (19, 29), (27, 25)], WINE)
    p.rect((35, 8, 38, 10), YEL); p.rect((36, 6, 37, 7), YEL); p.rect((33, 11, 40, 12), WINE)  # and a bottle
    p.rrect((33, 13, 40, 29), 2, WHT); p.rect((34, 20, 39, 27), SKIN)
    for y in (16, 19, 22, 25): p.rect((38, y, 40, y), WINE)


def cctv_sign(p):
    plate(p, (2, 1, 45, 34), YEL, INK)
    p.rect((6, 5, 8, 17), INK); p.rect((8, 10, 14, 12), INK)               # the bracket
    p.poly([(12, 7), (32, 12), (30, 21), (10, 16)], INK); p.poly([(13, 9), (29, 13), (29, 14), (13, 10)], GREY)
    p.poly([(32, 11), (37, 15), (35, 22), (30, 21)], GREY); p.rect((32, 16, 34, 18), RED)
    p.dot(14, 14, RED)
    for a, b in (((36, 24), (34, 31)), ((38, 22), (39, 31)), ((40, 20), (43, 28))): p.line([a, b], RED)  # it is looking
    p.rect((6, 24, 22, 25), INK); p.rect((6, 28, 18, 29), INK)


def no_pets(p):
    ban(p)
    p.poly([(17, 27), (16, 21), (19, 16), (25, 12), (30, 14), (29, 27)], BRN)  # a dog sitting, its head clear of the bar
    p.rrect((23, 6, 32, 14), 2, BRN); p.rect((31, 10, 35, 13), BRN); p.rect((34, 10, 35, 11), INK); p.dot(30, 9, WHT)
    p.rect((22, 6, 25, 13), INK); p.rect((24, 15, 31, 16), YEL)             # its ear and its collar
    p.rect((28, 25, 32, 27), BRN); p.line([(17, 26), (13, 24), (12, 20)], BRN, 2); p.line([(26, 20), (26, 27)], INK)
    ban(p, ring=False)


def no_food_or_drink(p):
    ban(p)
    p.poly([(26, 9), (35, 9), (33, 22), (28, 22)], ORG); p.rect((26, 8, 35, 9), BRN); p.line([(30, 7), (32, 4)], GRN)  # a cup
    p.rect((27, 13, 34, 16), GRN)
    p.chord((11, 16, 25, 27), 180, 360, ORG); p.rect((12, 22, 24, 22), GRN); p.rect((12, 23, 25, 24), BRN); p.rect((13, 25, 24, 26), ORG)  # a burger
    for x in (15, 18, 21): p.dot(x, 18, WHT)
    ban(p, ring=False)


def remove_shoes(p):
    p.rrect((2, 29, 45, 34), 1, SLATE)                                     # the mat at the door
    for x in range(4, 44, 3): p.rect((x, 31, x + 1, 32), YEL)
    ban(p, 24, 15, 14)
    p.poly([(34, 9), (28, 9), (24, 13), (16, 17), (14, 20), (34, 20)], BLUE); p.rect((14, 20, 34, 21), SLATE)  # a shoe
    p.rect((29, 7, 33, 8), SLATE); p.line([(27, 13), (25, 11)], WHT); p.line([(24, 15), (22, 13)], WHT); p.rect((30, 14, 33, 16), YEL)
    ban(p, 24, 15, 14, ring=False)


def mind_the_step(p):
    plate(p, (2, 1, 45, 34), YEL, INK)                                     # a warning
    p.rect((3, 21, 25, 33), WHT); p.rect((26, 27, 44, 33), WHT)             # the floor drops
    p.rect((3, 21, 25, 22), INK); p.rect((24, 21, 25, 28), INK); p.rect((26, 27, 44, 28), INK)
    figure(p, (24, 7), ([(23, 10), (21, 14)], [(21, 14), (17, 20)], [(21, 14), (27, 16), (28, 21)], [(23, 10), (30, 12)], [(22, 10), (16, 12)]), INK, 2, 2)
    arrow(p, 37, 24, 0, 1, RED, 9)


def occupied_vacant(p):
    for x, c in ((2, RED), (25, GRN)):                                     # two locks: one shut, one free
        p.rrect((x, 2, x + 20, 33), 3, SLATE); p.rrect((x + 1, 3, x + 19, 32), 2, GREY)
        p.pie((x + 3, 5, x + 17, 19), 180, 360, INK); p.pie((x + 4, 6, x + 16, 18), 180, 360, c)
        p.circle(x + 10, 23, 6, SLATE); p.dot(x + 2, 4, INK); p.dot(x + 18, 4, INK); p.dot(x + 2, 31, INK); p.dot(x + 18, 31, INK)
    p.rect((6, 22, 18, 24), INK); p.rect((34, 17, 36, 29), INK)            # the knob turned, and not
    p.rect((9, 8, 15, 9), GREY); p.line([(32, 9), (34, 11), (38, 7)], GREY)


def wash_your_hands(p):
    plate(p, (2, 1, 45, 34), BLUE, NAVY)
    p.rect((20, 3, 23, 9), GREY); p.rect((14, 3, 29, 4), GREY); p.rect((20, 7, 33, 9), GREY); p.rect((30, 7, 33, 12), GREY)  # the tap
    for x, y in ((30, 14), (33, 15), (31, 17)): p.rect((x, y, x, y + 1), WHT)
    p.poly([(41, 25), (33, 21), (22, 22), (17, 25), (17, 28), (30, 30), (41, 31)], SKIN)  # one hand from the right
    p.rect((39, 23, 43, 32), WHT)
    p.poly([(6, 17), (14, 16), (25, 19), (31, 23), (30, 25), (24, 25), (12, 26), (6, 26)], NAVY)
    p.poly([(6, 17), (14, 15), (25, 18), (31, 22), (29, 23), (22, 23), (12, 25), (6, 25)], SKIN)  # and one from the left
    p.line([(20, 20), (27, 22)], NAVY); p.rect((4, 15, 7, 27), WHT)
    for x, y, r in ((40, 8, 3), (39, 16, 2), (9, 8, 2), (14, 11, 1), (12, 30, 2), (22, 32, 1)): p.circle(x, y, r, WHT); p.dot(x, y, BLUE)  # soap


def take_a_number(p):
    p.rrect((3, 1, 26, 24), 5, WINE); p.rrect((3, 1, 26, 22), 5, RED); p.circle(14, 11, 6, WHT); p.circle(14, 11, 2, WINE)  # the roll
    p.poly([(9, 22), (20, 22), (20, 34), (9, 34)], WHT); p.rect((9, 24, 20, 24), GREY)  # a ticket coming out
    bits(p, 11, 27, DIGITS['4'], INK); bits(p, 16, 27, DIGITS['7'], INK)
    p.rrect((28, 5, 46, 22), 2, INK); bits(p, 30, 8, DIGITS['4'], RED, 2); bits(p, 38, 8, DIGITS['4'], RED, 2)  # and who is next
    p.rect((30, 20, 44, 20), GREY); p.rect((36, 23, 38, 34), GREY)


def opening_hours(p):
    plate(p, (1, 1, 46, 34), WHT, INK)
    p.circle(12, 12, 9, INK); p.circle(12, 12, 7, YEL); p.line([(12, 12), (12, 7)], INK, 2); p.line([(12, 12), (16, 14)], INK, 2)  # the clock
    p.rrect((4, 24, 20, 31), 2, GRN); p.line([(8, 27), (11, 29), (16, 25)], WHT, 2)
    for k in range(7):                                                     # seven days, one of them shut
        y, c = 4 + k * 4, RED if k == 6 else GRN
        p.rect((24, y, 26, y + 2), c); p.rect((29, y, 34 if k < 6 else 43, y + 1), INK if k < 6 else RED)
        if k < 6: p.rect((38, y, 43 - (k == 5) * 2, y + 1), INK); p.rect((36, y + 1, 36, y + 1), INK)


def do_not_touch(p):
    ban(p)
    palm(p, 15, 8, SKIN)
    p.rect((20, 24, 28, 27), INK)
    ban(p, ring=False)
    for x in (2, 43): p.rect((x, 6, x + 2, 34), INK); p.circle(x + 1, 5, 1, YEL)  # the posts and rope before it
    p.line([(4, 12), (7, 16), (9, 17)], YEL, 2); p.line([(43, 12), (40, 16), (38, 17)], YEL, 2)


def no_photography(p):
    ban(p)
    p.rrect((12, 11, 36, 25), 2, INK); p.rect((18, 8, 26, 11), INK); p.rect((13, 14, 35, 15), GREY)  # a camera
    p.circle(24, 18, 5, GREY); p.circle(24, 18, 3, WHT); p.rect((31, 12, 33, 13), YEL)
    ban(p, ring=False)
    for a, b in (((40, 5), (43, 2)), ((42, 9), (46, 8)), ((36, 2), (37, 1))): p.line([a, b], YEL, 2)  # the flash


def you_are_here_map(p):
    p.rect((1, 1, 46, 34), INK); p.rect((2, 2, 45, 33), BG)                 # the floor
    for box, c in (((2, 2, 12, 11), SKY), ((14, 2, 25, 11), YEL), ((35, 2, 45, 14), GRN), ((2, 19, 10, 33), YEL),
                   ((12, 24, 22, 33), GRN), ((24, 24, 34, 33), SKY), ((36, 22, 45, 33), YEL)):
        p.rect(box, c); p.frame((box[0] - 1, box[1] - 1, box[2] + 1, box[3] + 1), INK)
    for x, y in ((6, 12), (19, 12), (11, 27), (17, 23), (29, 23), (40, 15), (40, 21)): p.rect((x, y, x + 2 if y != 27 else x, y if y != 27 else y + 2), BG)
    for x in range(5, 24, 4): p.rect((x, 16, x + 1, 17), RED)              # the way
    p.circle(29, 9, 5, RED); p.poly([(24, 11), (34, 11), (29, 19)], RED); p.circle(29, 9, 2, BG)  # here
    p.rect((4, 5, 6, 7), BG); p.rect((38, 5, 42, 6), BG); p.rect((39, 27, 42, 28), INK); p.rect((5, 23, 7, 24), INK)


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
        im.convert('RGB').save(os.path.join(out, f'ins-{slug}.png'))
        print(f'ins-{slug}: {NAMES[slug]}, {len(cols)} colours, nearest pair {near[0]:.0f}')

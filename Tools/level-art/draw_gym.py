"""Draws the Gym theme's levels (LevelSources/gym), one pixel per cube.

Twenty-four things of a gym, each on a 48 x 36 board of pale mint: the treadmill, the elliptical, the exercise bike and
the leg press, the bench, the rack and the bar on the wall, a kettlebell, a weight plate and a medicine ball, the mat, the
big ball, the step, the roller, the ab wheel, the rope, the bands, the straps and the battle ropes, and what comes in the
bag: a belt, chalk, a shaker, a protein bar and the bag itself. Drawn from simple shapes only; no brands and no writing.
The levels are played by measured difficulty, not in this order.

Colours too close together merge into one when a picture is made into a level, so the script stops if any two colours
of a picture are nearer than MIN_DISTANCE (RGB), and if a picture has more than MAX_COLOURS colours.

    python3 Tools/level-art/draw_gym.py LevelSources/gym

The pictures are drawn 48 x 36; those whose top row and bottom row are each one colour were then made 48 x 48
by Tools/level-art/pad_to_48x48.py (six rows more above and below): run it again after drawing them.

Needs Pillow.
"""
import itertools, math, os, sys
from PIL import Image, ImageDraw

W, H = 48, 36
MIN_DISTANCE = 40
MAX_COLOURS = 6
BG = '#cdeee0'                                                             # pale mint
INK, SLATE, GREY, WHT = '#2b2a35', '#5f6b7e', '#98a3b3', '#ffffff'
RED, WINE, PINK, ORG, YEL = '#d8433f', '#8a2432', '#f08fa8', '#ee8433', '#f4bb30'
GRN, TEAL, SKY, BLUE = '#3f9e58', '#17857f', '#6fb7e4', '#2f6cc0'
PURP, LILAC, SKIN, BRN = '#7050b4', '#b9a2e6', '#dc9a6c', '#6e4226'
KRAFT = '#c68d52'

ORDER = ['treadmill', 'elliptical-trainer', 'exercise-bike', 'yoga-mat', 'kettlebell', 'jump-rope', 'weight-plate',
         'weight-bench', 'exercise-ball', 'resistance-band', 'foam-roller', 'pull-up-bar', 'protein-bar', 'gym-bag',
         'aerobic-step', 'leg-press', 'ab-roller', 'squat-rack', 'chalk-bag', 'lifting-belt', 'protein-shaker',
         'suspension-trainer', 'medicine-ball', 'battle-ropes']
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


def shoe(p, x, y, c, sole=WHT):                                            # a trainer 11 wide, toes to the right, x, y its heel's top
    p.rect((x, y, x + 5, y + 4), c); p.rect((x + 5, y + 2, x + 9, y + 4), c); p.rect((x + 10, y + 3, x + 10, y + 4), c)
    p.rect((x, y + 5, x + 10, y + 5), sole); p.dot(x + 5, y + 1, sole); p.dot(x + 7, y + 2, sole)


def treadmill(p):
    p.poly([(2, 30), (39, 27), (39, 33), (2, 33)], INK); p.line([(3, 29), (38, 26)], GREY, 1)  # the belt
    for x in range(5, 37, 6): p.rect((x, 32 - x // 14, x + 2, 32 - x // 14), GREY)
    p.poly([(36, 30), (42, 30), (46, 9), (41, 9)], RED); p.poly([(31, 5), (46, 1), (46, 9), (33, 11)], INK); p.poly([(34, 6), (43, 3), (43, 7), (35, 8)], SKY)
    p.line([(42, 14), (28, 14)], GREY, 2); p.rect((27, 13, 29, 15), RED)
    p.rect((20, 13, 23, 21), SKY); shoe(p, 19, 20, RED)                    # someone running
    p.line([(9, 9), (15, 14)], SKY, 3); shoe(p, 5, 15, RED)
    for x, y in ((1, 9), (0, 14), (2, 24)): p.rect((x, y, x + 3, y), WHT)
    p.rect((0, 34, 47, 35), GREY)


def elliptical_trainer(p):
    p.rect((0, 34, 47, 35), SLATE)
    p.circle(35, 23, 9, INK); p.circle(35, 23, 6, SLATE); p.circle(35, 23, 2, ORG)  # the wheel
    p.rect((4, 31, 44, 33), INK)
    p.line([(35, 19), (8, 28)], ORG, 3); p.line([(35, 27), (12, 22)], WHT, 3)  # two long feet
    p.rect((8, 25, 18, 27), INK); p.rect((14, 19, 24, 21), INK)
    p.line([(9, 31), (17, 9)], SLATE, 2)
    p.line([(10, 28), (13, 12), (22, 3)], ORG, 2); p.line([(14, 22), (9, 10), (3, 4)], WHT, 2)  # two long arms
    p.rect((20, 1, 25, 4), INK); p.rect((1, 2, 5, 5), INK)
    p.rrect((14, 5, 22, 11), 1, INK); p.rect((16, 7, 20, 9), WHT)
    for x, y in ((31, 4), (36, 7), (41, 3)): p.rect((x, y, x + 3, y), WHT)


def exercise_bike(p):
    p.rect((0, 34, 47, 35), SLATE); p.rect((4, 32, 14, 33), INK); p.rect((32, 32, 44, 33), INK)
    p.circle(35, 23, 9, SLATE); p.circle(35, 23, 7, WHT); p.circle(35, 23, 5, SLATE); p.circle(35, 23, 1, YEL)  # the wheel
    p.line([(9, 32), (13, 11)], YEL, 3); p.line([(11, 25), (34, 23)], YEL, 3); p.line([(13, 20), (33, 11)], YEL, 3); p.line([(39, 31), (32, 6)], YEL, 3)
    p.poly([(5, 8), (18, 8), (20, 10), (12, 12), (6, 11)], INK)            # saddle and bars
    p.line([(32, 6), (39, 4), (42, 7)], INK, 2); p.rrect((26, 2, 34, 7), 1, INK); p.rect((28, 4, 32, 5), WHT)
    p.circle(21, 25, 4, INK); p.circle(21, 25, 1, WHT); p.line([(21, 25), (26, 31)], INK, 2); p.rect((23, 31, 29, 32), INK)
    p.rect((22, 14, 24, 17), WHT)


def yoga_mat(p):
    p.poly([(2, 13), (33, 13), (46, 29), (14, 29)], PURP); p.poly([(7, 15), (32, 15), (42, 27), (16, 27)], LILAC)  # unrolled
    p.poly([(9, 16), (31, 16), (40, 26), (17, 26)], PURP)
    for x, y in ((24, 21), (21, 21), (27, 21), (24, 19)): p.ell((x - 2, y - 1, x + 2, y + 2), PINK)
    p.rect((23, 20, 25, 21), YEL)
    p.rrect((8, 27, 47, 34), 3, PURP); p.rect((13, 27, 15, 34), LILAC); p.rect((38, 27, 40, 34), LILAC); p.circle(11, 31, 2, LILAC); p.dot(11, 31, PURP)  # its rolled end
    p.rect((2, 3, 13, 9), PINK); p.rect((2, 3, 13, 4), WHT); p.rect((4, 6, 11, 6), WHT)  # a block
    p.circle(38, 6, 4, YEL); p.rect((19, 8, 24, 9), WHT)


def kettlebell(p):
    p.poly([(9, 16), (11, 3), (15, 1), (27, 1), (31, 3), (33, 16)], INK); p.poly([(14, 15), (15, 6), (17, 5), (25, 5), (27, 6), (28, 15)], BG)  # the handle
    p.circle(21, 23, 11, INK); p.rect((12, 31, 30, 34), INK); p.rect((12, 34, 30, 34), SLATE)
    p.circle(21, 23, 6, ORG); p.circle(21, 23, 4, WHT); p.rect((20, 20, 22, 26), ORG); p.rect((13, 17, 14, 21), SLATE); p.rect((15, 15, 16, 16), SLATE)
    p.rect((13, 4, 14, 9), SLATE)
    p.poly([(35, 24), (36, 17), (43, 17), (44, 24)], ORG); p.rect((38, 20, 41, 23), BG); p.circle(40, 28, 5, ORG); p.rect((36, 32, 44, 34), ORG); p.circle(40, 28, 2, WHT)  # a lighter one


def jump_rope(p):
    p.arc((2, 13, 45, 34), 0, 180, BLUE, 2); p.rect((2, 17, 3, 24), BLUE); p.rect((44, 17, 45, 24), BLUE)  # the rope
    p.arc((9, 8, 38, 28), 20, 160, BLUE, 2)
    p.line([(3, 17), (8, 12)], BLUE, 2); p.line([(44, 17), (39, 12)], BLUE, 2)
    p.line([(8, 12), (16, 2)], RED, 4); p.line([(39, 12), (31, 2)], RED, 4)  # its handles
    for a, b in ((11, 8), (14, 4)): p.line([(a - 1, b - 1), (a + 1, b + 1)], WHT)
    for a, b in ((36, 8), (33, 4)): p.line([(a + 1, b - 1), (a - 1, b + 1)], WHT)
    shoe(p, 11, 18, YEL); shoe(p, 25, 18, YEL)


def weight_plate(p):
    p.circle(18, 18, 16, INK); p.ring((4, 4, 32, 32), GREY); p.circle(18, 18, 9, SLATE); p.circle(18, 18, 5, INK); p.circle(18, 18, 2, BG)  # one plate, close
    for a in (90, 210, 330):                                               # three holes to hold it by
        x, y = 18 + 11.5 * math.cos(math.radians(a)), 18 - 11.5 * math.sin(math.radians(a)); p.ell((round(x) - 3, round(y) - 1, round(x) + 3, round(y) + 1), BG)
    p.rect((10, 9, 11, 10), WHT); p.rect((12, 8, 13, 8), WHT)
    for k, (h, c) in enumerate(((26, RED), (20, INK), (14, RED))): p.rrect((36 + k * 4, 34 - h, 38 + k * 4, 34), 1, c)  # and three on edge
    p.rect((36, 17, 36, 25), WHT); p.rect((44, 25, 44, 29), WHT); p.rect((34, 34, 47, 34), GREY)


def weight_bench(p):
    p.rect((0, 34, 47, 35), SLATE)
    p.poly([(12, 21), (44, 21), (44, 25), (12, 25)], RED); p.rect((12, 21, 44, 21), WHT); p.rect((14, 26, 42, 27), INK)
    p.rect((17, 27, 19, 33), INK); p.rect((38, 27, 40, 33), INK); p.rect((14, 32, 22, 33), INK); p.rect((35, 32, 43, 33), INK)
    p.rect((9, 8, 11, 33), INK); p.rect((9, 8, 13, 9), INK); p.rect((5, 32, 13, 33), INK)  # the post
    p.rect((2, 5, 46, 6), GREY)                                            # and the bar across
    for x, h, c in ((4, 5, RED), (7, 4, INK), (39, 5, RED), (36, 4, INK)): p.rect((x, 5 - h + 1, x + 2, 6 + h), c)
    p.rect((1, 5, 3, 6), GREY); p.rect((18, 12, 28, 18), WHT); p.rect((20, 14, 26, 14), GREY); p.rect((20, 16, 24, 16), GREY)
    p.rect((17, 5, 28, 6), INK)


def exercise_ball(p):
    p.rect((0, 33, 47, 35), TEAL)
    p.circle(20, 18, 15, LILAC)                                            # a big soft ball
    for r in (12, 8, 4): p.arc((20 - r, 3, 20 + r, 33), 90, 270, PURP); p.arc((20 - r, 3, 20 + r, 33), 270, 90, PURP)
    p.rect((20, 3, 20, 33), PURP); p.arc((5, 3, 35, 33), 0, 130, PURP, 2)
    p.ell((10, 7, 15, 12), WHT); p.rect((9, 14, 10, 16), WHT)
    p.rect((40, 16, 44, 31), PINK); p.rect((38, 31, 46, 32), PURP); p.rect((42, 9, 42, 16), PURP); p.rect((38, 8, 46, 9), PURP); p.line([(40, 27), (34, 30)], PURP)  # its pump
    p.rect((41, 19, 41, 27), WHT)


def resistance_band(p):
    p.poly([(12, 5), (36, 5), (36, 7), (12, 7)], RED); p.poly([(12, 12), (36, 12), (36, 14), (12, 14)], RED); p.rect((10, 6, 12, 13), RED); p.rect((36, 6, 38, 13), RED)  # stretched between two hands
    arm(p, 14, 7, 1, YEL); arm(p, 34, 7, -1, YEL)
    p.rect((21, 9, 27, 10), WHT); p.poly([(20, 8), (20, 11), (18, 9)], WHT); p.poly([(28, 8), (28, 11), (30, 9)], WHT)
    for x, c in ((2, YEL), (17, BLUE), (32, RED)):                         # and three more: light, middling, hard
        p.ell((x, 19, x + 13, 33), c); p.ell((x + 3, 22, x + 10, 30), BG); p.arc((x + 1, 20, x + 12, 32), 190, 260, WHT)


def foam_roller(p):
    p.rrect((10, 8, 45, 27), 3, ORG); p.ell((2, 7, 19, 28), INK); p.ell((5, 11, 16, 24), WHT); p.ell((7, 13, 14, 22), INK)  # a tube from its end
    for j in range(4):
        for i in range(5):
            x, y = 21 + i * 5 + j % 2 * 2, 10 + j * 4
            if x < 43: p.rect((x, y, x + 2, y + 2), YEL)
    p.rect((20, 8, 43, 8), YEL); p.rect((18, 27, 43, 27), INK)
    p.rect((1, 30, 46, 32), GREY); p.rect((1, 33, 46, 34), INK)
    p.line([(30, 2), (38, 2)], INK); p.poly([(38, 1), (41, 2), (38, 4)], INK); p.line([(20, 4), (27, 4)], INK)


def pull_up_bar(p):
    p.rect((1, 3, 46, 5), INK); p.rect((3, 1, 6, 8), GREY); p.rect((41, 1, 44, 8), GREY); p.rect((3, 34, 44, 34), INK)
    p.rect((13, 2, 17, 6), SKIN); p.rect((30, 2, 34, 6), SKIN)             # someone on the way up
    p.poly([(13, 7), (17, 7), (19, 16), (15, 18)], SKIN); p.poly([(34, 7), (30, 7), (28, 16), (32, 18)], SKIN)
    p.rect((20, 7, 27, 14), SKIN); p.rect((19, 6, 28, 11), INK); p.rect((19, 9, 28, 9), RED)  # from behind
    p.poly([(15, 15), (32, 15), (29, 26), (18, 26)], RED); p.rect((22, 17, 25, 22), WHT)
    p.rect((18, 26, 29, 29), INK); p.rect((18, 30, 22, 32), SKIN); p.rect((25, 30, 29, 32), SKIN); p.rect((17, 32, 22, 33), WHT); p.rect((25, 32, 30, 33), WHT)
    for x, y in ((6, 14), (41, 14), (8, 22), (39, 22)): p.poly([(x, y), (x + 1, y - 2), (x + 2, y)], GREY); p.rect((x + 1, y, x + 1, y + 3), GREY)


def protein_bar(p):
    p.poly([(2, 24), (24, 11), (31, 23), (9, 34)], TEAL); p.poly([(2, 24), (6, 22), (13, 32), (9, 34)], WHT)  # half out of its wrapper
    p.poly([(12, 21), (20, 16), (24, 23), (16, 28)], YEL); p.poly([(24, 11), (27, 6), (28, 11), (33, 11), (31, 16), (36, 19), (31, 23)], WHT)
    p.poly([(27, 10), (39, 3), (45, 13), (32, 21)], BRN); p.poly([(28, 11), (39, 4), (41, 7), (30, 14)], KRAFT)
    for x, y in ((33, 15), (37, 12), (41, 11), (36, 17), (40, 7)): p.rect((x, y, x + 1, y + 1), YEL)
    p.circle(45, 4, 3, BG); p.circle(46, 9, 2, BG)                         # one bite gone
    p.rect((37, 26, 41, 29), BRN); p.rect((43, 31, 45, 33), BRN); p.rect((35, 32, 37, 33), KRAFT); p.rect((44, 25, 45, 26), YEL)
    p.line([(4, 5), (10, 5)], WHT); p.line([(4, 9), (14, 9)], WHT); p.line([(4, 13), (9, 13)], WHT)


def gym_bag(p):
    p.rect((1, 34, 46, 34), INK)
    p.poly([(10, 14), (15, 5), (18, 3), (29, 3), (32, 5), (37, 14)], INK); p.poly([(14, 14), (18, 7), (29, 7), (33, 14)], BG)  # handles
    p.rrect((3, 12, 44, 33), 5, BLUE); p.rect((3, 16, 44, 17), INK); p.rect((11, 12, 14, 33), INK); p.rect((33, 12, 36, 33), INK)
    p.rrect((17, 20, 30, 31), 1, INK); p.rrect((18, 21, 29, 30), 1, YEL); p.rect((20, 25, 27, 26), INK); p.rect((19, 23, 21, 28), INK); p.rect((26, 23, 28, 28), INK)  # a dumbbell on its pocket
    p.poly([(36, 12), (37, 4), (45, 6), (43, 13)], WHT); p.line([(38, 7), (44, 8)], RED); p.line([(37, 9), (44, 10)], RED)  # a towel
    p.rect((4, 6, 8, 13), RED); p.rect((5, 3, 7, 5), WHT); p.rect((5, 8, 5, 11), WHT)
    p.rect((5, 20, 7, 24), WHT); p.rect((40, 20, 41, 28), WHT)


def aerobic_step(p):
    p.poly([(8, 17), (40, 17), (46, 23), (2, 23)], TEAL); p.rect((2, 23, 46, 26), INK)  # the step
    for x in range(10, 40, 4): p.rect((x, 19, x + 1, 19), WHT); p.rect((x - 1, 21, x, 21), WHT)
    for x in (4, 34): p.rect((x, 27, x + 10, 29), ORG); p.rect((x, 30, x + 10, 30), INK); p.rect((x, 31, x + 10, 33), ORG)
    p.rect((0, 34, 47, 35), INK)
    p.rect((16, 1, 19, 9), SKIN); p.rect((16, 8, 19, 10), WHT); shoe(p, 15, 11, ORG)  # one foot up
    p.line([(37, 13), (37, 4)], INK, 1); p.poly([(35, 5), (37, 2), (39, 5)], INK); p.line([(43, 3), (43, 12)], INK); p.poly([(41, 11), (43, 14), (45, 11)], INK)


def leg_press(p):
    p.rect((0, 34, 47, 35), INK)
    p.line([(8, 32), (44, 6)], SLATE, 3); p.line([(2, 32), (44, 32)], SLATE, 3); p.line([(43, 6), (43, 32)], SLATE, 3)  # rails on a slope
    p.poly([(26, 6), (30, 3), (41, 17), (37, 20)], INK); p.line([(27, 7), (37, 19)], WHT)  # the plate to push
    for r, c in ((7, RED), (5, INK), (3, RED), (0, WHT)): p.circle(38, 9, r, c)
    p.poly([(2, 15), (6, 14), (12, 27), (22, 27), (22, 31), (9, 31)], RED); p.line([(3, 16), (9, 29)], WHT)  # the seat
    p.rrect((1, 9, 6, 14), 1, RED); p.rect((17, 22, 18, 27), INK); p.rect((15, 21, 20, 22), INK)
    p.rect((26, 24, 34, 26), SLATE)
    p.poly([(12, 4), (18, 4), (18, 2), (22, 5), (18, 8), (18, 6), (12, 6)], WHT)


def ab_roller(p):
    p.circle(24, 16, 14, INK); p.ring((12, 4, 36, 28), GREY); p.circle(24, 16, 9, RED); p.circle(24, 16, 5, INK); p.circle(24, 16, 2, GREY)  # the wheel
    for a in range(0, 360, 60):
        x, y = 24 + 7 * math.cos(math.radians(a)), 16 + 7 * math.sin(math.radians(a)); p.rect((round(x), round(y), round(x) + 1, round(y) + 1), WHT)
    p.rect((1, 14, 10, 18), RED); p.rect((37, 14, 46, 18), RED)             # and its two grips
    for x in (3, 6, 9, 38, 41, 44): p.rect((x, 14, x, 18), INK)
    p.rect((11, 15, 18, 17), GREY); p.rect((30, 15, 36, 17), GREY); p.rect((1, 14, 1, 18), GREY); p.rect((46, 14, 46, 18), GREY)
    p.rect((2, 31, 45, 34), GREY); p.rect((4, 32, 43, 32), WHT)


def squat_rack(p):
    p.rect((0, 34, 47, 35), INK)
    for x in (11, 34): p.rect((x, 1, x + 2, 33), BLUE); [p.dot(x + 1, y, WHT) for y in range(3, 32, 3)]
    p.rect((11, 1, 36, 3), BLUE); p.rect((7, 31, 17, 33), BLUE); p.rect((30, 31, 40, 33), BLUE)
    p.rect((1, 12, 46, 13), INK)                                          # the bar, loaded
    for x, h, c in ((3, 8, RED), (6, 6, YEL), (42, 8, RED), (39, 6, YEL)): p.rect((x, 12 - h + 1, x + 2, 13 + h), c)
    p.rect((10, 14, 14, 15), INK); p.rect((33, 14, 37, 15), INK); p.rect((14, 24, 33, 25), YEL); p.rect((19, 12, 28, 13), INK)
    p.rect((20, 28, 27, 33), INK); p.rect((22, 30, 25, 31), YEL)


def chalk_bag(p):
    p.poly([(9, 14), (31, 14), (34, 32), (31, 34), (9, 34), (6, 32)], PURP); p.ell((8, 9, 32, 17), INK); p.ell((10, 10, 30, 16), WHT)  # full of chalk
    p.rect((8, 19, 32, 21), YEL); p.rrect((13, 24, 27, 32), 1, YEL); p.rrect((14, 25, 26, 31), 1, PURP)
    p.line([(32, 14), (37, 20), (35, 27)], INK, 1); p.rect((34, 27, 36, 29), YEL)
    arm(p, 26, 6, -1, YEL); p.rect((22, 6, 26, 11), WHT); p.rect((26, 7, 28, 10), WHT)  # a hand white to the wrist
    for x, y, r in ((5, 5, 2), (12, 4, 3), (18, 2, 1), (3, 11, 1), (39, 16, 1), (41, 22, 2), (42, 31, 2), (38, 33, 1)): p.circle(x, y, r, WHT)


def lifting_belt(p):
    p.ell((3, 3, 44, 22), BRN); p.ell((7, 6, 40, 17), INK); p.ell((10, 9, 37, 17), BG)  # a wide belt, closed
    p.poly([(3, 12), (44, 12), (44, 22), (36, 30), (24, 32), (11, 30), (3, 22)], BRN)
    p.ell((7, 5, 40, 17), INK); p.ell((10, 8, 37, 18), BG)
    p.line([(4, 17), (12, 23), (24, 25), (35, 23), (43, 17)], KRAFT); p.line([(4, 23), (12, 28), (24, 30), (35, 28), (43, 23)], KRAFT)
    p.rect((17, 18, 30, 32), GREY); p.rect((20, 21, 27, 29), BRN); p.rect((23, 20, 24, 27), GREY)  # the buckle
    for x in (33, 37): p.rect((x, 24 - (x - 33) // 2, x + 1, 25 - (x - 33) // 2), INK)
    for x in (9, 13): p.rect((x, 23 + (x - 9) // 2, x + 1, 24 + (x - 9) // 2), INK)
    p.rect((18, 19, 18, 30), WHT)


def protein_shaker(p):
    p.poly([(7, 11), (26, 11), (24, 34), (9, 34)], WHT); p.poly([(8, 19), (25, 19), (24, 33), (9, 33)], PINK)  # a shake in the making
    p.rect((6, 7, 27, 11), RED); p.rect((8, 4, 19, 7), RED); p.rect((19, 2, 25, 7), INK); p.arc((5, 1, 15, 8), 180, 360, INK)
    for y in (15, 19, 23, 27): p.rect((21, y, 23, y), INK)
    p.circle(15, 26, 4, WHT); p.ring((11, 22, 19, 30), INK); p.line([(12, 24), (18, 28)], INK); p.line([(12, 28), (18, 24)], INK)  # the little wire ball
    p.poly([(31, 14), (42, 14), (40, 22), (33, 22)], INK); p.rect((42, 15, 47, 17), INK); p.poly([(31, 13), (36, 8), (42, 13)], PINK)  # a scoop of powder
    for x, y in ((33, 5), (39, 6), (36, 3)): p.rect((x, y, x + 1, y), PINK)
    p.rrect((31, 26, 45, 34), 1, RED); p.rect((33, 28, 43, 32), WHT); p.rect((35, 30, 41, 30), RED)


def suspension_trainer(p):
    p.rect((0, 0, 47, 3), SLATE); p.rect((22, 3, 25, 6), GREY); p.circle(24, 8, 2, INK)  # hung from the ceiling
    p.line([(23, 9), (11, 25)], RED, 3); p.line([(25, 9), (37, 25)], RED, 3)
    for a, b in ((19, 15), (15, 20)): p.rect((a - 1, b, a + 2, b + 1), INK); p.rect((46 - a, b, 49 - a, b + 1), INK)
    for x in (10, 37):                                                     # two grips
        p.poly([(x, 24), (x - 6, 31), (x + 6, 31)], INK); p.poly([(x, 27), (x - 3, 30), (x + 3, 30)], BG)
        p.rrect((x - 7, 30, x + 7, 34), 1, RED); [p.rect((k, 30, k, 34), INK) for k in range(x - 5, x + 7, 3)]
    p.rect((4, 9, 9, 10), WHT); p.rect((38, 9, 43, 10), WHT); p.poly([(21, 24), (24, 19), (27, 24)], WHT); p.rect((23, 24, 25, 28), WHT)


def medicine_ball(p):
    p.circle(20, 17, 16, WINE); p.chord((4, 1, 36, 33), 200, 340, RED); p.chord((4, 1, 36, 33), 20, 160, RED)  # a heavy ball in panels
    p.line([(5, 12), (35, 12)], YEL); p.line([(5, 22), (35, 22)], YEL)
    for x in range(7, 35, 4): p.rect((x, 11, x, 13), YEL); p.rect((x, 21, x, 23), YEL)
    p.rect((14, 15, 26, 19), WHT); p.rect((16, 17, 24, 17), WINE); p.rect((15, 15, 16, 19), WINE); p.rect((24, 15, 25, 19), WINE)
    p.rect((11, 5, 14, 6), WHT); p.rect((9, 7, 10, 8), WHT)
    p.circle(42, 28, 5, TEAL); p.line([(38, 28), (46, 28)], YEL); p.rect((39, 25, 40, 25), WHT)  # and a small one
    p.rect((2, 34, 47, 34), TEAL)


def battle_ropes(p):
    p.rect((0, 33, 47, 35), INK)
    p.rect((1, 22, 5, 32), INK); p.circle(3, 25, 2, YEL)                   # tied to a post
    for ph, c in ((0, BRN), (math.pi, YEL)):                               # and thrown into waves
        pts = [(x, 21 + round(7 * math.sin(ph + (x - 5) / 24 * 2 * math.pi) * min(1, (x - 3) / 9))) for x in range(5, 31)]
        p.line(pts, c, 3)
        for x, y in pts[2::4]: p.rect((x, y - 1, x, y + 1), INK)
    p.rect((37, 3, 43, 10), SKIN); p.rect((36, 2, 44, 4), BRN); p.rect((43, 4, 44, 7), BRN); p.rect((36, 5, 44, 5), YEL); p.rect((38, 7, 39, 7), INK)  # by someone
    p.poly([(37, 11), (45, 11), (46, 23), (38, 23)], WHT); p.rect((39, 14, 43, 15), YEL); p.rect((40, 18, 44, 19), YEL)
    p.line([(38, 13), (31, 14)], SKIN, 3); p.line([(39, 17), (31, 24)], SKIN, 3)
    p.rect((38, 23, 46, 26), INK); p.rect((37, 27, 40, 30), SKIN); p.rect((43, 27, 46, 30), SKIN); p.rect((35, 31, 40, 32), YEL); p.rect((41, 31, 46, 32), YEL)
    for x, y in ((3, 6), (12, 6), (21, 6)):                                # weights along the wall
        p.rect((x, y, x + 5, y), INK); p.rect((x, y - 2, x + 1, y + 2), BRN); p.rect((x + 4, y - 2, x + 5, y + 2), BRN)
    p.rect((1, 9, 29, 9), INK)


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
        im.convert('RGB').save(os.path.join(out, f'gym-{slug}.png'))
        print(f'gym-{slug}: {NAMES[slug]}, {len(cols)} colours, nearest pair {near[0]:.0f}')

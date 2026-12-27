"""Draws the Chores theme's levels (LevelSources/chores), one pixel per cube.

Twenty-four jobs about the house, each on a 48 x 36 board of pale peach: washing and drying the dishes, hanging, folding
and sorting the laundry, setting and clearing the table, taking out the trash, the fight with a duvet cover, hanging the
curtains, organizing the closet and the pantry, chopping vegetables, kneading dough, sewing on a button, polishing shoes,
repotting a plant, washing the balcony, bathing the dog, the shopping list, swapping the winter clothes for the summer
ones, fluffing the pillows, tidying the toys and cleaning the oven. Each shows the job being done, not only its tools.
Drawn from simple shapes only; no brands and no writing. The levels are played by measured difficulty, not in this order.

Colours too close together merge into one when a picture is made into a level, so the script stops if any two colours
of a picture are nearer than MIN_DISTANCE (RGB), and if a picture has more than MAX_COLOURS colours.

    python3 Tools/level-art/draw_chores.py LevelSources/chores

The pictures are drawn 48 x 36; those whose top row and bottom row are each one colour were then made 48 x 48
by Tools/level-art/pad_to_48x48.py (six rows more above and below): run it again after drawing them.

Needs Pillow.
"""
import itertools, math, os, sys
from PIL import Image, ImageDraw

W, H = 48, 36
MIN_DISTANCE = 40
MAX_COLOURS = 6
BG = '#fbe1cf'                                                             # pale peach
INK, SLATE, GREY, WHT = '#2b2a3a', '#66708a', '#aab3c4', '#ffffff'
RED, ORG, YEL, GRN = '#d93a45', '#f08030', '#f6c52c', '#3fa45b'
TEAL, SKY, BLUE, NAVY = '#1d9a96', '#79c5ec', '#2f70cc', '#263f82'
PURP, PINK, SKIN, BRN = '#7f52bf', '#e76f9c', '#dc9a6c', '#7d4a2c'

ORDER = ['washing-dishes', 'hanging-laundry', 'folding-laundry', 'setting-the-table', 'clearing-the-table',
         'taking-out-trash', 'duvet-cover-struggle', 'hanging-curtains', 'organizing-closet', 'drying-dishes',
         'chopping-vegetables', 'kneading-dough', 'sewing-a-button', 'polishing-shoes', 'repotting-plant',
         'washing-balcony', 'pet-bath', 'shopping-list', 'organizing-pantry', 'seasonal-wardrobe-swap',
         'sorting-laundry', 'fluffing-pillows', 'tidying-toys', 'cleaning-oven']
NAMES = {s: ' '.join(w if w in ('a', 'the') else w.capitalize() for w in s.split('-')) for s in ORDER}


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


def tee(p, x, y, c, trim):
    p.poly([(x + 3, y), (x + 10, y), (x + 13, y + 3), (x + 11, y + 6), (x + 10, y + 5), (x + 10, y + 13), (x + 3, y + 13), (x + 3, y + 5), (x + 2, y + 6), (x, y + 3)], c)
    p.rect((x + 5, y, x + 8, y), trim)


def bubble(p, x, y, r, c, shine): p.circle(x, y, r, c); p.dot(x - r // 2, y - r // 2, shine)


def washing_dishes(p):
    p.rect((22, 1, 25, 12), GREY); p.rect((22, 1, 35, 4), GREY); p.rect((32, 4, 35, 8), GREY)  # the tap
    p.rect((33, 9, 34, 18), SKY)
    p.circle(20, 15, 9, WHT); p.ring((13, 8, 27, 22), SKY)                 # a plate in yellow gloves
    p.rect((2, 22, 45, 34), BLUE); p.rect((2, 22, 45, 24), GREY)           # the sink
    for x, y, r in ((6, 22, 3), (12, 23, 4), (29, 22, 3), (36, 22, 4), (42, 23, 3)): bubble(p, x, y, r, WHT, SKY)
    arm(p, 16, 14, 1, YEL, hand=YEL); p.rect((2, 14, 4, 19), WHT)
    arm(p, 27, 12, -1, YEL, hand=YEL); p.rect((43, 12, 45, 17), WHT)
    for x, y in ((40, 6), (8, 7), (44, 3)): bubble(p, x, y, 1, WHT, SKY)
    p.rect((6, 29, 41, 30), SKY)


def hanging_laundry(p):
    p.line([(0, 5), (24, 7), (47, 5)], BRN)
    tee(p, 2, 7, RED, WHT); p.rect((19, 7, 27, 21), SKY); p.rect((19, 17, 27, 18), WHT)  # a shirt, a towel
    for x in (4, 12, 20, 26): p.rect((x, 4, x, 8), BRN)
    p.rect((33, 7, 36, 14), YEL); p.rrect((33, 12, 39, 16), 1, YEL)        # a sock being pegged up
    p.rect((33, 9, 36, 10), RED); p.rect((34, 3, 35, 8), BRN)
    arm(p, 37, 8, -1, SKY, hand=BRN)
    p.poly([(12, 25), (35, 25), (32, 34), (15, 34)], BRN)                  # more in the basket
    for x in range(15, 33, 4): p.rect((x, 28, x + 1, 32), YEL)
    p.chord((14, 20, 24, 29), 180, 360, WHT); p.chord((22, 19, 33, 30), 180, 360, RED)


def folding_laundry(p):
    for k, c in enumerate((TEAL, WHT, RED, TEAL)):                          # the finished pile
        p.rrect((2, 11 + k * 5, 17, 15 + k * 5), 2, c)
        p.rect((12, 12 + k * 5, 17, 12 + k * 5), INK)
    p.rect((0, 31, 47, 33), INK)
    p.rect((25, 12, 39, 30), TEAL); p.poly([(25, 12), (21, 17), (24, 20), (26, 18)], TEAL)  # a shirt, one side folded in
    p.rect((33, 14, 39, 30), WHT); p.poly([(33, 14), (39, 14), (33, 22)], RED); p.rect((29, 12, 33, 13), INK)
    arm(p, 37, 20, -1, RED)
    p.arc((26, 2, 42, 16), 190, 340, INK); p.poly([(25, 5), (29, 9), (24, 10)], INK)  # over it goes
    p.rect((26, 26, 32, 27), RED)


def setting_the_table(p):
    p.rrect((2, 3, 45, 34), 3, RED)
    for x in range(5, 44, 6): p.rect((x, 3, x + 1, 34), WHT)               # a striped cloth
    p.circle(24, 20, 11, WHT); p.circle(24, 20, 10, SKY); p.circle(24, 20, 7, WHT)  # a plate
    p.rect((8, 11, 9, 31), INK); p.rect((6, 10, 6, 16), INK); p.rect((8, 10, 9, 16), INK); p.rect((11, 10, 11, 16), INK); p.rect((6, 16, 11, 17), INK)  # a fork
    p.rect((38, 13, 39, 31), INK); p.poly([(38, 12), (40, 14), (40, 23), (38, 23)], INK)  # the knife going down
    arm(p, 38, 22, -1, SKY)
    p.circle(39, 7, 3, SKY); p.circle(39, 7, 1, WHT)                       # a glass from above


def clearing_the_table(p):
    p.rect((0, 30, 47, 34), BRN)
    p.rect((12, 23, 36, 25), RED); p.rect((10, 21, 38, 22), RED)           # a tray of what is left
    for k in range(3): p.rrect((12, 12 + k * 3, 26, 14 + k * 3), 1, WHT); p.rect((15, 14 + k * 3, 23, 14 + k * 3), SKY)
    p.poly([(29, 8), (36, 8), (35, 20), (30, 20)], SKY); p.rect((30, 15, 35, 20), WHT)
    p.line([(14, 11), (20, 5)], BRN, 2); p.line([(19, 11), (25, 7)], BRN); p.chord((14, 8, 24, 16), 180, 360, RED)
    arm(p, 13, 21, 1, SKY); arm(p, 35, 21, -1, SKY)
    for x, y in ((8, 29), (15, 28), (22, 29), (30, 28), (38, 29)): p.rect((x, y, x + 1, y), WHT)  # crumbs


def taking_out_trash(p):
    p.rect((26, 12, 45, 33), GRN); p.rect((29, 16, 30, 30), INK); p.rect((35, 16, 36, 30), INK); p.rect((41, 16, 42, 30), INK)  # the bin
    p.poly([(26, 11), (24, 9), (42, 1), (45, 4)], GRN); p.line([(26, 11), (45, 4)], INK)
    p.circle(29, 32, 2, INK); p.circle(42, 32, 2, INK)
    p.ell((3, 14, 22, 34), INK); p.rect((5, 28, 20, 34), INK)     # a full bag, tied
    p.poly([(12, 16), (7, 10), (10, 9), (13, 12), (16, 9), (18, 11)], INK)
    p.line([(8, 20), (6, 26)], WHT); p.line([(10, 19), (9, 21)], WHT); p.rect((9, 14, 15, 15), RED)
    reach(p, 10, 12, RED)
    p.poly([(29, 11), (32, 7), (36, 10)], WHT); p.rect((38, 8, 41, 11), WHT)  # and a full bin


def duvet_cover_struggle(p):
    p.rect((1, 24, 46, 29), BRN); p.rect((1, 14, 4, 34), BRN); p.rect((43, 20, 46, 34), BRN)  # the bed
    p.rrect((5, 18, 15, 24), 2, WHT)
    p.poly([(14, 24), (15, 11), (20, 4), (28, 2), (35, 5), (38, 14), (41, 24), (39, 28), (15, 28)], PURP)  # someone in the cover
    p.poly([(15, 13), (8, 7), (10, 4), (20, 9)], PURP); p.poly([(36, 11), (43, 3), (45, 6), (38, 16)], PURP)
    for x, y in ((20, 8), (27, 5), (33, 9), (18, 15), (25, 13), (32, 17), (21, 22), (28, 21), (36, 23)): p.rect((x, y, x + 1, y + 1), YEL)
    p.rect((22, 28, 24, 32), SKIN); p.rect((30, 28, 32, 32), SKIN); p.rect((20, 32, 24, 34), YEL); p.rect((30, 32, 34, 34), YEL)  # only feet to be seen


def hanging_curtains(p):
    p.rect((9, 7, 37, 29), WHT); p.rect((11, 9, 35, 27), SKY); p.rect((22, 9, 24, 27), WHT); p.rect((11, 17, 35, 18), WHT)  # the window
    p.rect((2, 3, 45, 4), BRN); p.circle(2, 3, 1, BRN); p.circle(45, 3, 1, BRN)
    p.poly([(4, 5), (15, 5), (13, 18), (15, 32), (3, 32)], RED)            # one is up
    for x in (6, 9, 12): p.line([(x, 6), (x - 1, 31)], WHT)
    p.poly([(29, 5), (36, 5), (44, 13), (45, 32), (33, 32), (34, 16)], RED)  # one still going on
    for x in (36, 39, 42): p.line([(x - 3, 12), (x, 31)], WHT)
    for x in (4, 8, 12, 29, 33): p.rect((x, 2, x + 1, 5), WHT)
    arm(p, 37, 8, -1, BRN)


def organizing_closet(p):
    p.rect((1, 1, 46, 34), BRN); p.rect((3, 3, 28, 32), WHT); p.rect((31, 3, 44, 32), WHT)
    p.rect((3, 6, 28, 6), BRN)                                             # clothes on the rail
    for k, (c, n) in enumerate(((RED, 14), (TEAL, 11), (YEL, 16), (RED, 10), (TEAL, 14))):
        x = 4 + k * 5
        p.dot(x + 1, 5, BRN); p.poly([(x, 8), (x + 1, 7), (x + 2, 7), (x + 3, 8), (x + 3, 8 + n), (x, 8 + n)], c); p.rect((x + 1, 11, x + 1, 6 + n), BRN if k % 2 else WHT)
    p.rect((3, 26, 28, 26), BRN)
    for k in range(3): p.rrect((5 + k * 8, 29, 10 + k * 8, 31), 1, (RED, BRN, TEAL)[k]); p.rect((5 + k * 8, 28, 7 + k * 8, 30), (RED, BRN, TEAL)[k])  # shoes
    for y in (12, 22): p.rect((31, y, 44, y), BRN)
    for k, c in enumerate((TEAL, YEL, RED)): p.rect((33, 5 + k * 2 + (k > 1), 42, 6 + k * 2 + (k > 1)), c)
    for k, c in enumerate((YEL, RED, TEAL)): p.rect((33, 15 + k * 2, 42, 16 + k * 2), c)
    p.rect((33, 25, 42, 31), YEL); p.rect((36, 27, 39, 28), BRN)


def drying_dishes(p):
    p.rect((1, 31, 26, 33), INK)                                           # the rack
    for k in range(4): p.ell((1 + k * 6, 16, 6 + k * 6, 31), WHT); p.ell((2 + k * 6, 19, 4 + k * 6, 28), SKY)
    for k in range(5): p.rect((k * 6 + 1, 25, k * 6 + 1, 32), INK)
    p.circle(32, 14, 11, WHT); p.ring((24, 6, 40, 22), SKY)                # a plate and a checked towel
    p.poly([(28, 12), (40, 9), (46, 14), (44, 33), (34, 31), (36, 22), (27, 20)], RED)
    for k in range(4): p.line([(31 + k * 4, 11 + k // 2), (34 + k * 3, 30)], WHT)
    p.line([(29, 16), (45, 18)], WHT); p.line([(36, 25), (45, 26)], WHT)
    arm(p, 31, 13, -1, SKY)
    arm(p, 25, 8, 1, SKY)
    p.line([(28, 1), (30, 3)], WHT); p.rect((44, 3, 44, 7), WHT); p.rect((42, 5, 46, 5), WHT)  # it shines


def chopping_vegetables(p):
    p.rrect((2, 18, 45, 33), 3, BRN); p.circle(41, 25, 1, BG)              # the board
    p.poly([(4, 24), (22, 21), (22, 29), (4, 27)], ORG)                    # a carrot in slices
    p.poly([(4, 24), (4, 27), (1, 25)], ORG); p.line([(9, 24), (9, 25)], BG); p.line([(15, 26), (15, 27)], BG)
    for x, y in ((29, 29), (34, 26), (36, 31), (30, 22)): p.circle(x, y, 2, ORG); p.dot(x, y, BG)
    p.poly([(21, 8), (43, 8), (43, 13), (26, 21), (21, 21)], GREY); p.rect((21, 7, 43, 8), BRN)  # the knife
    p.rect((37, 6, 47, 10), BRN)
    arm(p, 37, 5, -1, GRN); arm(p, 17, 17, 1, GRN)
    p.circle(5, 7, 4, GRN); p.circle(11, 6, 4, GRN); p.circle(8, 3, 2, GRN); p.rect((7, 10, 9, 14), GRN)  # and broccoli waiting


def kneading_dough(p):
    p.rect((0, 27, 47, 33), BRN)
    p.chord((9, 13, 38, 42), 180, 360, YEL); p.rect((9, 27, 38, 27), YEL)   # the dough
    p.poly([(17, 1), (22, 1), (22, 12), (17, 12)], RED); p.poly([(26, 1), (31, 1), (31, 12), (26, 12)], RED)  # two hands press it
    p.rect((17, 10, 22, 18), SKIN); p.rect((26, 10, 31, 18), SKIN); p.rect((22, 13, 23, 16), SKIN); p.rect((25, 13, 26, 16), SKIN)
    for x in (18, 20, 28, 30): p.rect((x, 17, x, 19), YEL)
    p.line([(13, 22), (17, 25)], WHT); p.line([(34, 22), (30, 25)], WHT)
    for x, y in ((3, 28), (8, 30), (15, 29), (24, 31), (33, 29), (41, 31), (45, 28), (28, 29), (19, 31)): p.rect((x, y, x + 1, y), WHT)  # flour
    p.rect((1, 21, 7, 26), WHT); p.poly([(1, 21), (4, 17), (7, 21)], WHT); p.rect((3, 23, 5, 24), RED)
    p.rect((41, 14, 45, 26), RED); p.rect((42, 10, 44, 13), SKIN)


def sewing_a_button(p):
    p.rrect((2, 8, 38, 34), 2, BLUE)                                       # a shirt front
    for x in range(4, 37, 3): p.dot(x, 10, WHT); p.dot(x, 32, WHT)
    p.circle(18, 21, 9, NAVY); p.circle(18, 21, 8, YEL); p.arc((12, 15, 24, 27), 190, 260, WHT)  # the button
    for x, y in ((15, 18), (20, 18), (15, 23), (20, 23)): p.rect((x, y, x + 1, y + 1), NAVY)
    p.line([(16, 18), (21, 23)], RED); p.line([(21, 18), (16, 23)], RED)
    p.line([(21, 18), (28, 10), (33, 13), (40, 5)], RED)                   # thread and needle
    p.line([(31, 1), (44, 9)], NAVY); p.line([(31, 2), (43, 9)], WHT)
    p.rect((40, 20, 46, 21), NAVY); p.rect((41, 22, 45, 30), RED); p.rect((40, 31, 46, 32), NAVY)  # the reel
    for y in (24, 26, 28): p.rect((41, y, 45, y), WHT)


def polishing_shoes(p):
    p.poly([(5, 14), (17, 14), (20, 19), (31, 22), (35, 26), (35, 30), (5, 30)], BRN)  # the shoe
    p.rect((4, 30, 36, 32), INK); p.rect((4, 32, 11, 34), INK)
    for k in range(3): p.line([(17 + k * 3, 19 + k), (20 + k * 3, 16 + k)], WHT)
    p.rect((7, 12, 16, 14), INK); p.line([(27, 23), (32, 26)], WHT); p.rect((8, 18, 9, 24), WHT)
    p.rect((25, 12, 41, 15), RED); p.rect((26, 16, 40, 18), INK)           # the brush
    for x in range(27, 41, 2): p.dot(x, 19, INK)
    arm(p, 30, 8, -1, RED)
    p.ell((37, 27, 47, 34), RED); p.ell((38, 27, 46, 31), INK)             # the tin
    for a, b in (((8, 4), (8, 8)), ((6, 6), (10, 6)), ((17, 3), (17, 7)), ((15, 5), (19, 5))): p.line([a, b], WHT)


def repotting_plant(p):
    p.rect((23, 5, 24, 16), GRN)                                           # the plant, lifted out
    for a in ((23, 8, 12, 3), (24, 8, 35, 3), (23, 13, 11, 8), (24, 13, 36, 8)):
        p.poly([(a[0], a[1]), ((a[0] + a[2]) // 2, a[3] - 1), (a[2], a[3]), ((a[0] + a[2]) // 2, a[1] + 1)], GRN)
    p.poly([(18, 15), (29, 15), (28, 21), (19, 21)], BRN)                  # its roots
    for x in (20, 23, 26): p.line([(x, 17), (x + 1, 22)], WHT)
    p.rect((14, 24, 33, 27), ORG); p.poly([(16, 28), (31, 28), (29, 34), (18, 34)], ORG); p.rect((16, 24, 31, 25), BRN)  # a bigger pot
    p.rect((1, 28, 9, 34), ORG); p.rect((0, 26, 10, 28), ORG); p.rect((2, 29, 8, 29), BRN)  # the old one
    p.poly([(38, 22), (44, 22), (44, 30), (41, 34), (38, 30)], WHT); p.rect((40, 13, 42, 21), WHT); p.rect((39, 8, 43, 14), GRN)  # a trowel
    arm(p, 20, 16, 1, WHT, hand=SKIN)


def washing_balcony(p):
    p.rect((0, 1, 47, 14), SKY); p.circle(41, 5, 3, YEL)                   # the sky beyond
    p.rect((0, 8, 47, 9), INK)
    for x in range(1, 48, 5): p.rect((x, 9, x, 20), INK)                   # the rail
    p.rect((0, 20, 47, 21), INK)
    for y in range(22, 34, 4):                                             # a tiled floor
        for x in range(-4 + (y // 4 % 2) * 4, 48, 8):
            if x >= 0: p.rect((x, y, x + 3, y + 3), WHT)
    p.poly([(12, 29), (30, 29), (36, 33), (6, 33)], SKY)                   # water, and a broom in it
    p.line([(30, 3), (20, 25)], BRN, 2); p.poly([(15, 24), (25, 26), (24, 31), (13, 29)], BRN); p.line([(15, 26), (24, 28)], YEL)
    p.poly([(36, 20), (46, 20), (44, 31), (38, 31)], YEL); p.rect((37, 20, 45, 21), SKY); p.arc((37, 13, 45, 27), 180, 360, INK)
    p.rect((0, 34, 47, 34), INK)


def pet_bath(p):
    p.rrect((3, 20, 44, 32), 5, SKY); p.rect((1, 19, 46, 21), BLUE); p.rect((8, 32, 11, 34), BLUE); p.rect((36, 32, 39, 34), BLUE)  # the tub
    p.rrect((15, 5, 28, 18), 4, BRN); p.rect((12, 6, 15, 15), INK); p.rect((28, 6, 31, 15), INK)  # a wet dog
    p.rect((18, 10, 19, 11), INK); p.rect((24, 10, 25, 11), INK); p.rrect((19, 13, 24, 17), 1, WHT); p.rect((21, 13, 22, 14), INK)
    for x, y, r in ((8, 18, 3), (14, 19, 4), (21, 19, 3), (28, 19, 4), (35, 18, 4), (41, 19, 3), (21, 4, 3), (25, 4, 2), (18, 5, 2)): bubble(p, x, y, r, WHT, SKY)
    p.rect((44, 1, 45, 18), INK); p.rect((36, 1, 45, 2), INK); p.rect((33, 3, 39, 5), INK)  # the shower
    for x, y in ((34, 7), (37, 8), (35, 11), (38, 12), (33, 13)): p.rect((x, y, x, y + 1), BLUE)
    p.rect((8, 26, 39, 27), BLUE)


def shopping_list(p):
    p.rect((3, 1, 32, 34), WHT); p.rect((3, 1, 32, 4), RED)                # a page of the pad
    for x in range(5, 32, 4): p.rect((x, 1, x + 1, 2), INK)
    for k, y in enumerate((7, 14, 21, 28)):
        p.frame((5, y, 9, y + 4), INK); p.rect((20, y + 1, 29 - k % 2 * 3, y + 1), INK); p.rect((20, y + 3, 26, y + 3), INK)
        if k < 3: p.line([(6, y + 2), (7, y + 3), (10, y - 1)], GRN, 2)     # got it
    p.circle(14, 9, 2, RED); p.dot(14, 6, GRN)                             # an apple, milk, bread, a carrot
    p.rect((13, 15, 16, 18), GRN); p.rect((14, 13, 15, 14), GRN)
    p.rrect((12, 21, 17, 25), 2, YEL); p.poly([(12, 30), (17, 28), (17, 32)], YEL); p.rect((18, 29, 18, 31), GRN)
    p.poly([(29, 30), (31, 25), (42, 9), (46, 12), (34, 28)], YEL); p.poly([(29, 30), (30, 27), (32, 29)], INK); p.poly([(42, 9), (44, 6), (47, 9), (46, 12)], RED)  # the pencil


def organizing_pantry(p):
    p.rect((1, 1, 46, 34), BRN); p.rect((3, 3, 44, 32), WHT)
    for y in (12, 22): p.rect((3, y, 44, y + 1), BRN)
    for x, c in ((4, RED), (12, YEL), (20, GRN)): p.rect((x + 1, 4, x + 5, 5), BRN); p.rrect((x, 6, x + 6, 11), 1, c); p.rect((x + 2, 8, x + 4, 9), WHT)  # jars
    p.rect((29, 4, 35, 11), YEL); p.rect((29, 6, 35, 7), RED); p.rect((37, 5, 43, 11), RED); p.rect((39, 7, 41, 9), YEL)
    for k in range(4): p.rect((4 + k * 6, 16, 8 + k * 6, 21), (GRN, RED)[k % 2]); p.rect((4 + k * 6, 18, 8 + k * 6, 19), YEL)  # tins
    p.rect((30, 14, 33, 21), BRN); p.rect((31, 13, 32, 14), GRN); p.rect((30, 17, 33, 19), YEL); p.rect((36, 15, 42, 21), GRN); p.rect((38, 17, 40, 19), WHT)
    for x in (4, 24): p.rect((x, 26, x + 17, 31), BRN); p.rect((x + 1, 27, x + 16, 30), YEL)  # baskets below
    for x in range(6, 40, 3):
        if x not in (21, 24): p.rect((x, 27, x, 30), BRN)
    for x, c in ((6, RED), (11, RED), (16, RED), (26, GRN), (31, GRN), (36, GRN)): p.chord((x, 23, x + 4, 28), 180, 360, c)


def seasonal_wardrobe_swap(p):
    p.poly([(5, 5), (14, 5), (18, 9), (18, 22), (15, 22), (15, 27), (4, 27), (4, 22), (1, 22), (1, 9)], NAVY)  # the winter coat
    p.rect((6, 3, 13, 6), WHT); p.rect((9, 7, 9, 27), WHT); p.rect((1, 21, 3, 22), WHT); p.rect((16, 21, 18, 22), WHT); p.rect((4, 26, 15, 27), WHT)
    for y in (11, 16, 21): p.dot(11, y, YEL)
    tee(p, 32, 9, YEL, RED); p.rect((36, 15, 41, 16), RED); p.rect((34, 24, 43, 27), RED); p.rect((34, 27, 37, 29), RED); p.rect((40, 27, 43, 29), RED)  # summer
    p.circle(42, 4, 2, YEL)
    p.rect((20, 11, 29, 12), RED); p.poly([(29, 8), (32, 11), (32, 12), (29, 15)], RED)  # in and out
    p.rect((22, 19, 31, 20), NAVY); p.poly([(22, 16), (19, 19), (19, 20), (22, 23)], NAVY)
    for x, y in ((22, 4), (28, 6)): p.line([(x - 2, y), (x + 2, y)], SKY); p.line([(x, y - 2), (x, y + 2)], SKY)  # snow
    p.rect((2, 30, 45, 34), SKY); p.rect((2, 30, 45, 30), NAVY); p.rect((20, 32, 27, 32), NAVY)  # the box under the bed


def sorting_laundry(p):
    for x, c, d in ((1, WHT, TEAL), (17, RED, YEL), (33, INK, WHT)):      # whites, colours and darks
        p.chord((x, 13, x + 8, 27), 180, 360, c); p.chord((x + 5, 11, x + 13, 27), 180, 360, c); p.line([(x + 3, 16), (x + 6, 19)], d); p.rect((x + 9, 14, x + 11, 14), d)
        p.poly([(x - 1, 20), (x + 14, 20), (x + 12, 34), (x + 1, 34)], TEAL); p.rect((x - 1, 20, x + 14, 21), c)
        for k in range(3): p.rect((x + 3 + k * 3, 24, x + 4 + k * 3, 31), BG)
    tee(p, 17, 1, YEL, RED)                                                # which one is this?
    p.rect((3, 3, 6, 8), WHT); p.rrect((3, 6, 9, 9), 1, WHT); p.rect((3, 4, 6, 4), RED)
    p.rect((38, 2, 41, 7), INK); p.rrect((38, 5, 44, 8), 1, INK); p.rect((38, 3, 41, 3), WHT)


def fluffing_pillows(p):
    p.poly([(12, 9), (24, 7), (36, 9), (39, 5), (37, 16), (39, 27), (35, 24), (24, 26), (13, 24), (9, 27), (11, 16), (9, 5)], SKY)  # a pillow
    p.line([(14, 11), (24, 9), (34, 11)], WHT); p.line([(14, 22), (24, 24), (34, 22)], WHT)
    p.line([(17, 12), (20, 17), (17, 22)], BLUE); p.line([(31, 12), (28, 17), (31, 22)], BLUE)
    arm(p, 14, 14, 1, PINK); arm(p, 34, 14, -1, PINK)                      # patted from both sides
    for x, y in ((6, 4), (18, 2), (29, 3), (42, 4), (44, 10), (3, 10)): p.line([(x, y + 1), (x + 2, y - 1)], WHT, 2)  # feathers
    p.rrect((1, 29, 23, 34), 2, WHT); p.rrect((25, 29, 46, 34), 2, WHT); p.rect((1, 34, 46, 34), BLUE); p.rect((5, 31, 19, 31), PINK); p.rect((29, 31, 42, 31), PINK)


def tidying_toys(p):
    p.circle(13, 14, 5, BRN); p.circle(9, 9, 2, BRN); p.circle(17, 9, 2, BRN); p.dot(11, 13, INK); p.dot(15, 13, INK); p.rect((12, 15, 14, 16), YEL)  # a teddy
    p.circle(38, 15, 5, RED); p.rect((33, 14, 43, 15), YEL)                # a ball
    p.rect((22, 13, 28, 19), YEL); p.rect((24, 15, 26, 17), RED)           # a block
    p.rect((4, 19, 43, 33), BLUE); p.rect((3, 19, 44, 21), INK)            # the toy box
    p.poly([(12, 23), (13, 26), (16, 26), (14, 28), (15, 31), (12, 29), (9, 31), (10, 28), (8, 26), (11, 26)], YEL); p.circle(24, 27, 3, RED); p.rect((32, 24, 37, 30), YEL)
    p.rect((23, 6, 31, 9), RED); p.poly([(25, 6), (26, 3), (29, 3), (30, 6)], RED); p.circle(25, 10, 1, INK); p.circle(30, 10, 1, INK)  # a car going in
    arm(p, 28, 3, -1, BLUE, hand=BRN)
    p.rect((1, 32, 3, 34), RED); p.rect((44, 31, 46, 34), YEL)


def cleaning_oven(p):
    p.rect((3, 1, 38, 34), SLATE); p.rect((3, 1, 38, 6), INK)              # the oven, its door down
    for x in (6, 12, 29, 35): p.circle(x, 3, 1, WHT)
    p.rect((17, 3, 24, 4), RED)
    p.rect((6, 8, 35, 24), INK)
    for y in (12, 18): p.rect((7, y, 34, y), SLATE)
    for x in range(9, 34, 4): p.rect((x, 12, x, 13), SLATE); p.rect((x, 18, x, 19), SLATE)
    p.rect((1, 26, 40, 31), SLATE); p.rect((5, 27, 36, 29), INK); p.rect((10, 32, 31, 32), WHT)
    for x, y, r in ((10, 22, 2), (14, 21, 3), (19, 22, 2), (12, 15, 1), (24, 22, 1)): p.circle(x, y, r, WHT)  # foam
    p.rect((17, 13, 23, 18), RED); arm(p, 21, 12, -1, YEL, hand=YEL)       # a sponge in a glove
    p.rect((42, 22, 46, 34), RED); p.rect((43, 18, 45, 21), WHT); p.rect((40, 18, 44, 19), WHT); p.rect((43, 26, 45, 30), WHT)  # and the spray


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
        im.convert('RGB').save(os.path.join(out, f'cho-{slug}.png'))
        print(f'cho-{slug}: {NAMES[slug]}, {len(cols)} colours, nearest pair {near[0]:.0f}')

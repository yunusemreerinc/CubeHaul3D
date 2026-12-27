"""Draws the Delivery theme's levels (LevelSources/delivery), one pixel per cube.

Twenty-four things a parcel meets on its way, each on a 48 x 36 board of pale ice blue: the courier, the bag and the
helmet, packing tape, bubble wrap and packing peanuts, the box, a stack of them and a damaged one, the hand truck, the
warehouse shelves and the packing table, the tracking screen, the signature pad, a parcel on the doorstep, the note on
the door, the letter slot, the return label, the wrong address, cash on delivery, a padded envelope, a poly mailer, the
mail sack and the unboxing. Drawn from simple shapes only; no brands, no company's colours and no writing. The levels are
played by measured difficulty, not in this order.

Colours too close together merge into one when a picture is made into a level, so the script stops if any two colours
of a picture are nearer than MIN_DISTANCE (RGB), and if a picture has more than MAX_COLOURS colours.

    python3 Tools/level-art/draw_delivery.py LevelSources/delivery

The pictures are drawn 48 x 36; those whose top row and bottom row are each one colour were then made 48 x 48
by Tools/level-art/pad_to_48x48.py (six rows more above and below): run it again after drawing them.

Needs Pillow.
"""
import itertools, math, os, sys
from PIL import Image, ImageDraw

W, H = 48, 36
MIN_DISTANCE = 40
MAX_COLOURS = 6
BG = '#d6e4f0'                                                             # pale ice blue
INK, SLATE, GREY, WHT = '#2b2a35', '#5f6b7e', '#98a3b3', '#ffffff'
KRAFT, BRN, TAPE = '#bd8449', '#7a4a28', '#edcb93'                         # cardboard, its edges, the tape
RED, WINE, PINK, ORG, YEL = '#d2433e', '#8a2432', '#f08fa8', '#ec8433', '#f2b830'
GRN, DGRN, TEAL, SKY, BLUE, NAVY = '#45a05a', '#1f5f45', '#1f9a94', '#7fc0e6', '#3170c0', '#24386e'
PURP, SKIN = '#7a55b5', '#dc9a6c'

ORDER = ['courier', 'delivery-bag', 'packing-tape', 'bubble-wrap', 'parcel-box', 'hand-truck', 'parcel-tracking',
         'signature-pad', 'damaged-box', 'doorstep-parcel', 'return-label', 'box-stack', 'missed-delivery-note',
         'packing-peanuts', 'letter-slot', 'unboxing', 'padded-envelope', 'mail-sack', 'courier-helmet',
         'wrong-address', 'packing-station', 'warehouse-shelves', 'cash-on-delivery', 'poly-mailer']
NAMES = {s: ' '.join(w if w == 'on' else w.capitalize() for w in s.split('-')) for s in ORDER}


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


def carton(p, x0, y0, x1, y1, tape=TAPE, edge=BRN, face=KRAFT):               # a closed box from the front
    p.rect((x0, y0, x1, y1), face); m = (x0 + x1) // 2; w = max(1, (x1 - x0) // 10)
    p.rect((x0, y0, x1, y0 + max(0, (y1 - y0) // 9)), edge); p.rect((m - w, y0, m + w, y0 + (y1 - y0) // 2), tape)


def pin(p, x, y, c, eye=WHT):                                              # a map pin, x, y its point
    p.circle(x, y - 8, 4, c); p.poly([(x - 3, y - 6), (x + 3, y - 6), (x, y)], c); p.rect((x - 1, y - 9, x + 1, y - 7), eye)


def label(p, x, y, w, h, ink=INK):                                         # a white label: lines and a bar code
    p.rect((x, y, x + w, y + h), WHT); p.rect((x + 2, y + 2, x + w - 3, y + 2), ink)
    if h > 7: p.rect((x + 2, y + 4, x + w // 2, y + 4), ink)
    for k in range(x + 2, x + w - 1, 2): p.rect((k, y + h - 3, k, y + h - 1), ink)


def courier(p):
    p.rect((1, 11, 21, 29), BLUE); p.rect((3, 14, 9, 20), BG); p.rect((12, 13, 19, 25), TAPE); p.rect((0, 26, 21, 29), INK)  # the van
    p.circle(6, 30, 3, INK); p.dot(6, 30, BG)
    p.rect((27, 6, 37, 14), SKIN); p.rect((26, 3, 38, 6), BLUE); p.rect((28, 1, 36, 3), BLUE); p.rect((22, 6, 30, 7), INK)  # and who came in it
    p.rect((29, 9, 30, 10), INK); p.rect((34, 9, 35, 10), INK); p.rect((30, 12, 34, 12), INK)
    p.rrect((23, 15, 42, 34), 2, BLUE); p.rect((31, 15, 34, 17), SKIN)
    carton(p, 18, 19, 38, 32, edge=TAPE); p.rect((21, 27, 26, 30), TAPE)
    p.rect((36, 23, 41, 27), SKIN); p.rect((17, 24, 20, 28), SKIN)
    p.rect((0, 34, 47, 35), INK)


def delivery_bag(p):
    p.rrect((8, 6, 33, 33), 3, RED); p.rect((34, 9, 40, 31), WINE); p.poly([(33, 6), (40, 9), (33, 12)], WINE)  # a square bag for the back
    p.rect((8, 11, 33, 12), WINE); p.arc((15, 1, 26, 11), 180, 360, INK, 2)
    p.rect((11, 27, 30, 29), WHT); p.rect((35, 25, 39, 27), WHT)           # its reflecting stripes
    p.rect((14, 15, 27, 23), WHT); p.rect((16, 18, 22, 21), RED); p.rect((23, 19, 25, 21), RED); p.dot(18, 22, INK); p.dot(23, 22, INK)
    p.arc((36, 8, 46, 30), 270, 90, INK, 2); p.rect((41, 18, 42, 20), WHT)  # a strap
    p.rect((10, 13, 11, 25), GREY); p.rect((3, 34, 44, 34), GREY)


def packing_tape(p):
    p.circle(16, 14, 13, KRAFT); p.ring((5, 3, 27, 25), TAPE); p.ring((7, 5, 25, 23), TAPE)  # a roll
    p.circle(16, 14, 7, WHT); p.circle(16, 14, 5, BG)
    p.poly([(14, 25), (18, 27), (46, 27), (46, 24), (28, 22), (24, 24)], KRAFT)
    p.rect((3, 28, 46, 35), BRN); p.rect((3, 27, 46, 28), KRAFT)            # going onto a box
    for x in range(20, 47, 5): p.rect((x, 25, x + 1, 25), TAPE)
    p.poly([(33, 5), (45, 5), (45, 18), (41, 18), (41, 11), (33, 11)], RED); p.rect((31, 5, 33, 8), BRN); p.rect((31, 9, 32, 12), BRN)  # the gun
    p.rect((43, 13, 44, 16), WHT)
    p.rect((0, 34, 47, 35), BRN)


def bubble_wrap(p):
    p.poly([(3, 3), (44, 3), (44, 26), (38, 33), (3, 33)], SKY)
    for j in range(5):
        for i in range(6):
            x, y = 7 + i * 7 + (j % 2) * 3, 6 + j * 6
            if x > 42 or (x > 32 and y > 23): continue
            p.circle(x, y, 2, BLUE)
            if (i * 3 + j * 5) % 8 == 0: p.line([(x - 1, y - 1), (x + 1, y + 1)], SKY); p.dot(x + 1, y - 1, SKY)  # popped
            else: p.rect((x - 1, y - 1, x, y), WHT)
    p.poly([(44, 25), (37, 25), (37, 33)], BLUE); p.line([(37, 25), (44, 25)], WHT)  # a corner turned up
    p.rect((38, 28, 41, 32), SKIN); p.rect((40, 30, 47, 34), RED); p.rect((37, 27, 39, 29), SKIN)  # and a thumb


def parcel_box(p):
    p.poly([(24, 1), (45, 9), (24, 17), (3, 9)], TAPE); p.poly([(3, 10), (23, 18), (23, 34), (3, 26)], KRAFT); p.poly([(24, 18), (45, 10), (45, 26), (24, 34)], BRN)
    p.poly([(12, 5), (16, 4), (36, 12), (32, 14)], WHT); p.poly([(32, 15), (36, 13), (36, 19), (32, 21)], WHT)  # taped over the top
    for x in (7, 14):                                                      # this way up
        y = 16 + (x - 3) * 8 // 20; p.rect((x + 1, y, x + 2, y + 7), BRN); p.rect((x, y + 1, x + 3, y + 2), BRN); p.dot(x - 1, y + 2, BRN); p.dot(x + 4, y + 3, BRN)
    p.poly([(27, 24), (31, 22), (31, 27), (27, 29)], WHT); p.rect((28, 25, 30, 25), RED)
    p.poly([(39, 17), (43, 15), (43, 20), (39, 22)], RED)


def hand_truck(p):
    p.line([(9, 3), (15, 31)], RED, 2); p.line([(5, 3), (10, 3)], INK, 2); p.rect((13, 31, 38, 32), RED)  # a truck leaning back
    for y in (10, 17, 24): p.rect((10 + (y - 3) // 5, y, 17, y), RED)
    carton(p, 18, 19, 38, 30, edge=TAPE); p.rect((32, 24, 36, 28), WHT)
    carton(p, 17, 9, 33, 18, edge=TAPE); p.rect((28, 13, 31, 16), WHT); carton(p, 16, 2, 27, 8, edge=TAPE)
    p.circle(12, 31, 3, INK); p.dot(12, 31, WHT)
    p.rect((41, 5, 42, 9), WHT); p.rect((42, 15, 44, 15), WHT); p.rect((41, 21, 45, 21), WHT)
    p.rect((0, 34, 47, 35), INK)


def parcel_tracking(p):
    p.rrect((9, 1, 39, 34), 3, INK); p.rect((11, 4, 37, 31), WHT)           # a phone with the way on it
    p.rect((11, 4, 37, 18), GRN)
    for x in (17, 25, 32): p.rect((x, 4, x, 18), WHT)
    p.rect((11, 9, 37, 9), WHT); p.rect((11, 14, 37, 14), WHT)
    p.line([(14, 16), (17, 14), (25, 14), (25, 9), (32, 9)], BLUE, 2); pin(p, 33, 13, RED); p.circle(14, 16, 1, BLUE)
    for k, x in enumerate((15, 24, 33)): p.circle(x, 22, 2, GRN if k < 2 else BG)
    p.rect((17, 22, 22, 22), GRN); p.rect((26, 22, 31, 22), BG)
    p.rect((14, 26, 21, 29), RED); p.rect((22, 27, 24, 29), RED); p.dot(16, 30, INK); p.dot(23, 30, INK); p.rect((27, 27, 35, 27), INK); p.rect((27, 29, 32, 29), INK)


def signature_pad(p):
    p.rrect((3, 3, 31, 33), 3, SLATE); p.rect((6, 6, 28, 20), WHT)         # the courier's machine
    p.line([(8, 15), (10, 10), (12, 16), (14, 11), (16, 16), (18, 13), (20, 16), (23, 14)], BLUE); p.rect((8, 18, 26, 18), GREY)
    for j in range(3):
        for i in range(4): p.rect((7 + i * 6, 23 + j * 3, 10 + i * 6, 24 + j * 3), BLUE if (i, j) == (3, 2) else GREY)
    p.line([(24, 14), (36, 4)], BLUE, 2)
    arm(p, 32, 8, -1, WHT)
    p.line([(33, 24), (37, 28), (45, 19)], BLUE, 3)                        # done


def damaged_box(p):
    p.poly([(4, 13), (10, 9), (15, 13), (22, 10), (30, 14), (37, 9), (43, 12), (41, 20), (44, 27), (42, 34), (6, 34), (3, 28), (6, 21)], KRAFT)  # crushed
    p.poly([(4, 13), (10, 9), (15, 13), (22, 10), (30, 14), (37, 9), (43, 12), (42, 16), (31, 18), (22, 14), (14, 17), (5, 16)], BRN)
    p.poly([(21, 11), (26, 13), (26, 34), (21, 34)], TAPE); p.poly([(21, 22), (26, 20), (26, 23), (21, 25)], KRAFT)  # the tape torn through
    p.poly([(29, 22), (33, 20), (34, 24), (39, 25), (34, 28), (35, 32), (31, 29), (27, 31), (29, 27)], BRN)  # a hole
    p.line([(8, 20), (11, 24), (9, 27), (13, 31)], BRN); p.line([(16, 19), (18, 24)], BRN)
    p.poly([(6, 2), (10, 2), (9, 6), (12, 6), (7, 11), (8, 7), (5, 7)], RED)
    for a in ((22, 2, 22, 6), (30, 4, 31, 7), (38, 1, 37, 5)): p.line([a[:2], a[2:]], RED)
    p.rect((32, 24, 33, 26), WHT); p.poly([(10, 25), (17, 25), (17, 29), (10, 30)], WHT)


def doorstep_parcel(p):
    p.rect((8, 1, 31, 30), WHT); p.rect((10, 3, 29, 30), RED)              # the door, and what was left at it
    for x in (12, 21): p.rect((x, 5, x + 6, 11), BG); p.rect((x, 14, x + 6, 20), BRN)
    p.rect((27, 16, 28, 18), WHT)
    p.rect((0, 31, 47, 35), BRN)
    p.rect((4, 31, 34, 32), WHT)
    carton(p, 19, 19, 39, 32, edge=TAPE); p.rect((22, 26, 27, 29), WHT)
    carton(p, 23, 11, 35, 18, edge=TAPE)
    p.rect((40, 6, 46, 10), WHT); p.rect((41, 7, 45, 9), TAPE)


def return_label(p):
    p.rect((1, 5, 46, 34), KRAFT); p.rect((1, 5, 46, 7), TAPE); p.rect((20, 5, 26, 34), TAPE)
    p.rect((6, 10, 41, 31), WHT)                                           # sent back
    p.arc((14, 13, 29, 26), 270, 90, RED, 2); p.rect((14, 13, 22, 14), RED); p.rect((11, 25, 22, 26), RED); p.poly([(9, 14), (14, 10), (14, 18)], RED)
    for k, x in enumerate((32, 34, 36, 38)): p.rect((x, 13, x, 20), INK)
    p.rect((32, 23, 38, 23), INK); p.rect((32, 25, 36, 25), INK)
    for x in range(9, 39, 3): p.rect((x, 28, x + (x // 3) % 2, 29), INK)
    p.rect((13, 1, 22, 3), RED); p.rect((25, 1, 34, 3), RED)


def box_stack(p):
    p.rect((0, 34, 47, 35), BRN)
    carton(p, 2, 21, 23, 33); carton(p, 25, 19, 46, 33); carton(p, 7, 9, 25, 20); carton(p, 28, 9, 41, 18, face=TAPE, tape=KRAFT); carton(p, 13, 1, 24, 8, face=TAPE, tape=KRAFT)
    for x, y in ((4, 28), (9, 15), (39, 26)): p.rect((x, y, x + 4, y + 3), WHT); p.rect((x + 1, y + 1, x + 3, y + 1), BRN)
    p.rect((28, 27, 31, 30), RED); p.rect((29, 26, 30, 26), RED); p.rect((37, 14, 39, 16), RED); p.rect((19, 5, 22, 6), RED); p.rect((17, 28, 20, 30), RED)


def missed_delivery_note(p):
    p.rect((2, 0, 47, 35), TEAL); p.rect((5, 3, 44, 12), DGRN); p.rect((5, 16, 44, 32), DGRN); p.rect((7, 5, 42, 10), TEAL); p.rect((7, 18, 42, 30), TEAL)
    p.rect((0, 0, 1, 35), BG); p.rect((0, 0, 47, 1), DGRN); p.rect((0, 34, 47, 35), DGRN)
    p.circle(40, 14, 3, YEL); p.rect((8, 4, 32, 31), WHT)                  # a note on the door
    p.circle(20, 4, 1, YEL); p.rect((11, 8, 20, 15), YEL); p.rect((15, 8, 16, 11), WHT); p.rect((11, 8, 20, 8), DGRN)
    p.circle(27, 12, 4, DGRN); p.circle(27, 12, 3, WHT); p.rect((27, 10, 27, 12), DGRN); p.rect((27, 12, 29, 12), DGRN)
    for y in (19, 22, 25): p.rect((14, y, 29 if y != 25 else 24, y), DGRN); p.rect((11, y, 12, y), YEL)
    p.rect((14, 28, 27, 29), TEAL)


def packing_peanuts(p):
    p.poly([(6, 17), (41, 17), (41, 34), (6, 34)], KRAFT); p.poly([(6, 17), (0, 11), (3, 9), (12, 17)], TAPE); p.poly([(41, 17), (47, 11), (44, 9), (35, 17)], TAPE)
    p.rect((6, 17, 41, 18), BRN); p.rect((21, 21, 26, 34), TAPE)
    p.rect((7, 8, 40, 17), BRN)                                            # looking in: foam, and some of it flying out
    for k, (x, y) in enumerate(((9, 10), (16, 9), (23, 10), (30, 9), (36, 11), (12, 14), (19, 14), (26, 14), (33, 14), (12, 3), (22, 2), (33, 3), (41, 5), (4, 5))):
        c = (WHT, PINK)[k % 2] if k < 9 else PINK
        p.rect((x - 1, y, x + 1, y + 1), c); p.rect((x + 1, y + 1, x + 3, y + 2), c)
    p.rect((10, 24, 16, 29), WHT); p.rect((31, 24, 36, 25), BRN); p.rect((31, 27, 36, 28), BRN)
    p.rect((2, 32, 4, 33), PINK); p.rect((43, 31, 45, 33), WHT)


def letter_slot(p):
    p.rect((0, 0, 47, 35), GRN); p.frame((2, 2, 45, 33), DGRN)             # a green door
    p.rrect((6, 14, 41, 29), 2, YEL); p.rect((9, 18, 38, 25), DGRN); p.rect((9, 26, 38, 26), WHT)
    p.dot(8, 21, DGRN); p.dot(39, 21, DGRN)
    p.poly([(13, 5), (35, 5), (35, 21), (13, 21)], WHT); p.line([(13, 5), (24, 14), (35, 5)], BG); p.line([(13, 6), (24, 15), (35, 6)], BG)  # the post coming through
    p.rect((30, 16, 33, 19), RED); p.rect((15, 17, 22, 17), BG); p.rect((15, 19, 20, 19), BG)
    p.rect((4, 31, 43, 31), BG); p.circle(41, 7, 2, YEL)


def unboxing(p):
    p.poly([(9, 19), (38, 19), (38, 34), (9, 34)], KRAFT); p.rect((9, 19, 38, 20), BRN); p.rect((21, 22, 26, 34), TAPE)
    p.poly([(9, 19), (1, 13), (5, 11), (15, 19)], TAPE); p.poly([(38, 19), (46, 13), (42, 11), (32, 19)], TAPE)  # open at last
    p.rect((16, 9, 31, 18), RED); p.rect((22, 9, 25, 18), WHT); p.rect((14, 7, 33, 10), RED); p.rect((22, 7, 25, 10), WHT); p.poly([(23, 6), (17, 2), (16, 6)], WHT); p.poly([(24, 6), (30, 2), (31, 6)], WHT)
    for x, y in ((6, 5), (41, 4), (36, 8), (10, 9)): p.line([(x - 1, y), (x + 1, y)], RED); p.line([(x, y - 1), (x, y + 1)], RED)
    p.rect((12, 24, 18, 29), WHT); p.rect((30, 24, 35, 25), BRN); p.rect((30, 27, 33, 28), BRN)


def padded_envelope(p):
    p.poly([(5, 14), (37, 9), (42, 30), (10, 34)], YEL); p.poly([(5, 14), (37, 9), (38, 12), (6, 17)], SKY)  # bubbles inside
    for k in range(7): p.rect((8 + k * 4 + 1, 14 - k * 4 * 5 // 32, 9 + k * 4 + 1, 15 - k * 4 * 5 // 32), WHT)
    p.poly([(5, 14), (37, 9), (31, 2), (6, 6)], ORG); p.poly([(8, 7), (30, 3), (31, 5), (8, 9)], WHT)  # the flap
    p.poly([(12, 21), (26, 19), (28, 28), (14, 30)], WHT); p.line([(15, 23), (24, 22)], INK); p.line([(15, 26), (22, 25)], INK)
    p.rect((32, 17, 36, 21), INK); p.rect((33, 18, 35, 20), SKY)
    p.line([(10, 34), (42, 30)], ORG)
    for x, y in ((43, 8), (45, 12), (41, 5)): p.circle(x, y, 1, WHT)


def mail_sack(p):
    p.poly([(12, 11), (32, 11), (38, 22), (37, 34), (7, 34), (6, 22)], TAPE); p.rect((12, 10, 32, 12), RED); p.poly([(32, 11), (38, 22), (37, 34), (33, 34), (34, 22), (29, 13)], KRAFT)  # a full sack
    for pts in ([(10, 2), (20, 1), (21, 9), (12, 10)], [(22, 2), (32, 4), (30, 10), (21, 9)]): p.poly(pts, WHT)
    p.line([(10, 2), (16, 6), (20, 1)], RED); p.line([(22, 2), (26, 7), (32, 4)], BLUE)
    p.rect((13, 19, 28, 29), WHT); p.line([(13, 19), (20, 25), (21, 25), (28, 19)], BLUE); p.frame((13, 19, 28, 29), BLUE)
    p.rect((38, 27, 47, 33), WHT); p.line([(38, 27), (42, 30), (47, 27)], RED); p.rect((40, 19, 46, 23), BLUE); p.rect((41, 20, 45, 20), WHT)
    p.rect((1, 29, 5, 33), WHT); p.rect((2, 30, 3, 31), RED)
    p.rect((0, 34, 47, 35), KRAFT)


def courier_helmet(p):
    p.chord((5, 2, 41, 42), 180, 360, ORG); p.rrect((5, 20, 34, 31), 3, ORG); p.rect((5, 20, 17, 30), ORG)
    p.poly([(21, 12), (40, 12), (43, 23), (24, 25), (21, 21)], INK); p.poly([(24, 14), (37, 14), (38, 17), (25, 18)], SLATE)  # the visor
    p.rect((26, 15, 30, 15), WHT); p.circle(19, 18, 3, WHT); p.circle(19, 18, 1, INK)
    p.poly([(24, 27), (42, 25), (40, 32), (26, 33)], ORG); p.rect((30, 28, 37, 29), INK)
    p.poly([(8, 13), (13, 6), (16, 6), (10, 16)], WHT); p.poly([(18, 4), (24, 3), (23, 6), (18, 7)], WHT)
    p.rect((7, 31, 24, 33), INK); p.line([(12, 32), (18, 34), (24, 32)], INK)
    p.rect((6, 23, 16, 28), WHT); p.rect((8, 24, 14, 27), KRAFT); p.rect((10, 24, 11, 26), WHT)  # a parcel on its side


def wrong_address(p):
    for x, c in ((2, GRN), (32, KRAFT)):                                     # two doors: which one?
        p.rect((x, 14, x + 13, 28), WHT); p.poly([(x - 2, 14), (x + 6, 6), (x + 7, 6), (x + 15, 14)], c); p.rect((x + 5, 20, x + 9, 28), c); p.rect((x + 2, 16, x + 4, 18), INK); p.rect((x + 10, 16, x + 12, 18), INK)
    pin(p, 24, 13, RED)
    p.rect((17, 16, 30, 28), KRAFT); p.rect((22, 16, 25, 19), WHT)
    p.line([(20, 20), (27, 27)], RED, 2); p.line([(27, 20), (20, 27)], RED, 2)
    p.rect((0, 29, 47, 35), INK)
    for x in range(1, 47, 8): p.rect((x, 32, x + 4, 32), WHT)


def packing_station(p):
    p.rect((1, 20, 46, 22), BRN); p.rect((4, 23, 6, 34), BRN); p.rect((41, 23, 43, 34), BRN); p.rect((4, 29, 43, 30), BRN)  # the table
    p.poly([(12, 9), (28, 9), (28, 19), (12, 19)], KRAFT); p.poly([(12, 9), (7, 5), (10, 4), (16, 9)], TAPE); p.poly([(28, 9), (33, 5), (30, 4), (24, 9)], TAPE); p.rect((18, 12, 21, 19), TAPE)
    p.rect((15, 6, 24, 8), WHT); p.circle(38, 15, 4, TAPE); p.circle(38, 15, 2, BG); p.rect((33, 18, 44, 19), RED); p.rect((32, 14, 33, 18), RED)
    p.rrect((1, 11, 6, 19), 1, WHT); p.rect((2, 13, 5, 14), RED)
    p.rect((9, 24, 20, 28), KRAFT); p.rect((14, 24, 15, 26), TAPE); p.rect((23, 25, 32, 28), KRAFT); p.rect((27, 25, 28, 26), TAPE); p.rect((34, 24, 39, 28), WHT)
    p.rect((1, 1, 46, 2), BRN); p.rrect((36, 3, 45, 7), 1, WHT); p.rect((37, 5, 44, 5), RED)
    p.rect((9, 31, 19, 34), WHT); p.rect((0, 35, 47, 35), BG)


def warehouse_shelves(p):
    for y in (11, 22, 33): p.rect((1, y, 46, y + 1), ORG)
    for x in (1, 23, 45): p.rect((x, 1, x + 1, 34), BLUE)
    for x0, y1, bs in ((4, 10, ((0, 8, 7), (10, 7, 5))), (26, 10, ((0, 6, 5), (8, 9, 8))), (4, 21, ((0, 6, 6), (8, 9, 8))), (26, 21, ((0, 9, 8), (11, 6, 5))), (4, 32, ((0, 9, 8), (11, 6, 6))), (26, 32, ((0, 7, 6), (9, 8, 8)))):
        for k, (dx, w, h) in enumerate(bs):
            x = x0 + dx; f = KRAFT if (x + y1) % 3 else TAPE
            p.rect((x, y1 - h + 1, x + w, y1), f); p.rect((x + w // 2, y1 - h + 1, x + w // 2 + 1, y1 - h // 2), TAPE if f == KRAFT else KRAFT); p.rect((x + 1, y1 - 1, x + 2, y1 - 1), WHT)


def cash_on_delivery(p):
    carton(p, 21, 17, 40, 32, edge=TAPE); p.rect((33, 26, 38, 30), TAPE)   # the box from one side
    arm(p, 34, 21, -1, BLUE)
    p.poly([(16, 4), (35, 2), (36, 12), (17, 14)], GRN); p.poly([(14, 7), (33, 7), (33, 17), (14, 17)], GRN)  # and the money from the other
    p.frame((15, 8, 32, 16), BG); p.circle(24, 12, 3, BG); p.circle(24, 12, 1, GRN); p.dot(18, 12, BG); p.dot(29, 12, BG)
    arm(p, 16, 11, 1, KRAFT)
    for x, y in ((8, 25), (13, 29), (7, 32)): p.ell((x - 3, y - 2, x + 3, y + 2), TAPE); p.rect((x - 1, y, x + 1, y), KRAFT)


def poly_mailer(p):
    p.poly([(5, 6), (38, 3), (43, 30), (9, 34)], PURP); p.poly([(5, 6), (38, 3), (39, 9), (6, 12)], NAVY)  # a plastic bag, stuck down
    p.line([(7, 10), (38, 7)], WHT)
    p.poly([(13, 16), (31, 14), (33, 26), (15, 29)], WHT); p.line([(16, 19), (27, 18)], NAVY); p.line([(16, 22), (23, 21)], NAVY)
    for k in range(6): p.line([(18 + k * 2, 25 - k // 4), (18 + k * 2, 26 - k // 4)], NAVY)
    p.line([(36, 13), (38, 20)], PINK); p.line([(35, 22), (39, 27)], PINK); p.line([(9, 18), (11, 27)], PINK); p.line([(10, 15), (12, 14)], PINK)
    p.poly([(34, 12), (38, 11), (38, 15), (35, 16)], PINK)
    p.rect((43, 7, 46, 8), PINK); p.rect((43, 12, 46, 13), PINK)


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
        im.convert('RGB').save(os.path.join(out, f'dlv-{slug}.png'))
        print(f'dlv-{slug}: {NAMES[slug]}, {len(cols)} colours, nearest pair {near[0]:.0f}')

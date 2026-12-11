"""Draws the Gifts theme's levels (LevelSources/gifts), one pixel per cube.

Twenty-four gifts and gift wrappings, each on a 48 x 36 board over a pale lilac background with a plum table below:
gift box, gift bag, gift card, gift tag, greeting card, wrapping paper, ribbon bow, chocolate box, jewelry box, ring box,
perfume, snow globe, music box, pinata, gift basket, party hat, photo frame, locket, piggy bank, matryoshka, advent
calendar, Christmas cracker, keychain and mittens. None of them is a level of another theme (the emojis' wrapped gift,
ribbon, balloon, party popper, teddy bear and ring, the New Year theme's gift, bauble and stocking, the toys). Drawn
from simple shapes only (no outside artwork); the levels are played by measured difficulty, not in the order above.

Colours too close together merge into one when a picture is made into a level, so the script stops if any two colours
of a picture are nearer than MIN_DISTANCE (RGB).

    python3 Tools/level-art/draw_gifts.py LevelSources/gifts

The pictures are drawn 48 x 36; those whose top row and bottom row are each one colour were then made 48 x 48
by Tools/level-art/pad_to_48x48.py (six rows more above and below): run it again after drawing them.

Needs Pillow.
"""
import itertools, math, os, sys
from PIL import Image, ImageDraw

W, H = 48, 36
MIN_DISTANCE = 40
BG, TABLE = '#e2d4f0', '#6d4a8f'
RED, DRED, GOLD, DGOLD, GRN, DGRN = '#e63946', '#9b1d2a', '#ffc93c', '#c8892a', '#2e9e4f', '#1d5e34'
BLU, NAVY, SKY, PINK, HPINK, WHT = '#2f6fe0', '#1f2f6b', '#7fb8f0', '#ff8fb8', '#e0457b', '#ffffff'
INK, BROWN, WOOD, TEAL, ORG, GREY = '#24262e', '#5a3418', '#c08a52', '#2a9d8f', '#ff8c2b', '#8a929c'
SKIN, LILAC = '#f6cfa8', '#9d7fd6'
ORDER = ['gift-box', 'gift-bag', 'gift-card', 'gift-tag', 'greeting-card', 'wrapping-paper', 'ribbon-bow',
         'chocolate-box', 'jewelry-box', 'ring-box', 'perfume', 'snow-globe', 'music-box', 'pinata', 'gift-basket',
         'party-hat', 'photo-frame', 'locket', 'piggy-bank', 'matryoshka', 'advent-calendar', 'christmas-cracker',
         'keychain', 'mittens']
SPELLING = {'christmas-cracker': 'Christmas Cracker'}
NAMES = {s: SPELLING.get(s, ' '.join(w.capitalize() for w in s.split('-'))) for s in ORDER}


def rgb(h): return tuple(int(h[i:i + 2], 16) for i in (1, 3, 5)) + (255,)


class Pic:
    def __init__(self, top=31):
        self.im = Image.new('RGBA', (W, H), rgb(BG))
        self.d = ImageDraw.Draw(self.im)
        self.rect((0, top, W - 1, H - 1), TABLE)
    def ell(self, box, c): self.d.ellipse(box, fill=rgb(c))
    def rect(self, box, c): self.d.rectangle(box, fill=rgb(c))
    def poly(self, pts, c): self.d.polygon(pts, fill=rgb(c))
    def line(self, pts, c, w=1): self.d.line(pts, fill=rgb(c), width=w)
    def arc(self, box, a, b, c, w=1): self.d.arc(box, a, b, fill=rgb(c), width=w)
    def chord(self, box, a, b, c): self.d.chord(box, a, b, fill=rgb(c))
    def dot(self, x, y, c): self.d.point((x, y), fill=rgb(c))
    def circle(self, x, y, r, c): self.ell((x - r, y - r, x + r, y + r), c)
    def heart(self, x, y, r, c):
        """A heart whose lobes sit above y and whose point is r below it."""
        self.ell((x - r, y - r, x, y), c); self.ell((x, y - r, x + r, y), c)
        self.poly([(x - r, y - r // 2), (x + r, y - r // 2), (x, y + r)], c)


def gift_box(p):
    p.rect((10, 15, 37, 30), RED)                                          # the box
    p.rect((8, 11, 39, 15), DRED)                                          # its lid
    p.rect((22, 11, 25, 30), GOLD)                                         # the ribbon round it
    p.ell((11, 3, 23, 11), GOLD); p.ell((24, 3, 36, 11), GOLD)             # a big bow on top
    p.ell((14, 5, 21, 9), DRED); p.ell((26, 5, 33, 9), DRED)
    p.rect((21, 5, 26, 11), GOLD)                                          # its knot
    for (x, y) in ((14, 19), (31, 19), (17, 25), (29, 25), (12, 27), (35, 27)): p.circle(x, y, 1, DRED)  # spots


def gift_bag(p):
    p.arc((13, 1, 22, 22), 180, 360, INK); p.arc((26, 1, 35, 22), 180, 360, INK)  # rope handles
    p.poly([(16, 12), (19, 6), (23, 12)], TEAL); p.poly([(25, 12), (29, 5), (32, 12)], TEAL)  # tissue paper
    p.poly([(21, 12), (24, 7), (27, 12)], WHT)
    p.poly([(11, 12), (37, 12), (39, 30), (9, 30)], PINK)                  # the bag
    p.rect((11, 12, 37, 14), HPINK)                                        # its folded top
    p.heart(22, 21, 5, HPINK)                                              # a heart on the front
    p.rect((31, 21, 35, 25), WHT); p.line([(33, 21), (35, 15)], INK)       # a little tag


def gift_card(p):
    p.rect((5, 9, 42, 30), NAVY)                                           # the card, standing up
    for (x, y) in ((5, 9), (42, 9), (5, 30), (42, 30)): p.dot(x, y, BG)    # rounded corners
    p.rect((9, 15, 15, 19), GOLD); p.line([(9, 17), (15, 17)], NAVY)       # a chip
    p.rect((9, 12, 22, 12), WHT); p.rect((9, 25, 19, 26), WHT)             # writing
    p.rect((27, 15, 37, 25), RED)                                          # a gift drawn on it
    p.rect((31, 15, 33, 25), GOLD); p.rect((27, 19, 37, 20), GOLD)
    p.ell((26, 10, 31, 15), GOLD); p.ell((33, 10, 38, 15), GOLD)


def gift_tag(p):
    p.poly([(6, 8), (34, 8), (43, 18), (34, 28), (6, 28)], WOOD)           # a brown paper tag
    p.line([(9, 11), (32, 11), (37, 18), (32, 25), (9, 25), (9, 11)], BROWN)  # its stitched edge
    p.circle(39, 18, 1, BG)                                                # the hole
    p.line(curvepts(40, 17, 45, 1, 3), INK)                                # its string
    p.heart(21, 17, 6, RED)                                                # a heart on it


def greeting_card(p):
    p.poly([(24, 4), (41, 8), (41, 30), (24, 30)], WHT)                    # the inside page
    for y in (13, 17, 21): p.line([(28, y), (37, y + 1)], GREY)            # a written message
    p.poly([(7, 8), (24, 4), (24, 30), (7, 30)], GOLD)                     # the front, open towards us
    p.heart(15, 15, 6, RED)                                                # a heart on the front
    for (x, y) in ((10, 26), (14, 27), (18, 26), (21, 27)): p.dot(x, y, RED)


def wrapping_paper(p):
    p.rect((4, 12, 32, 30), BLU)                                           # the unrolled sheet
    p.rect((4, 3, 38, 12), BLU)                                            # the roll
    p.ell((35, 3, 42, 12), WHT); p.ell((37, 6, 40, 9), WOOD)               # its end and cardboard tube
    for (x, y) in ((8, 6), (16, 9), (24, 5), (31, 8), (9, 16), (18, 20), (27, 17), (12, 26), (24, 25)):
        p.line([(x - 1, y), (x + 1, y)], GOLD); p.line([(x, y - 1), (x, y + 1)], GOLD)  # stars
    for (x, y) in ((12, 9), (20, 6), (28, 10), (14, 21), (23, 15), (30, 22), (7, 22), (18, 28)): p.dot(x, y, RED)
    p.line([(36, 30), (44, 24)], GREY, 2); p.line([(36, 24), (44, 30)], GREY, 2)  # scissors
    p.circle(35, 23, 2, RED); p.circle(35, 31, 2, RED)


def ribbon_bow(p):
    p.rect((0, 16, 47, 19), RED)                                           # the ribbon
    p.ell((4, 5, 24, 23), RED); p.ell((24, 5, 44, 23), RED)                # the bow's loops
    p.ell((9, 9, 20, 19), DRED); p.ell((28, 9, 39, 19), DRED)              # their insides
    p.poly([(21, 18), (13, 31), (16, 29), (18, 31), (24, 20)], RED)        # tails with cut ends
    p.poly([(27, 18), (35, 31), (32, 29), (30, 31), (24, 20)], RED)
    p.rect((20, 11, 28, 21), RED); p.line([(21, 12), (21, 20)], DRED); p.line([(27, 12), (27, 20)], DRED)  # the knot
    p.arc((6, 6, 22, 20), 200, 290, PINK); p.arc((26, 6, 42, 20), 250, 340, PINK)  # shine


def chocolate_box(p):
    p.rect((10, 2, 37, 12), DRED)                                          # the lid, standing behind
    p.rect((22, 2, 25, 12), GOLD)
    p.rect((6, 12, 41, 30), RED)                                           # the box
    p.rect((8, 14, 39, 28), GOLD)                                          # gold paper inside
    for j, y in enumerate((17, 21, 25)):
        for k, x in enumerate(range(11, 38, 5)):                           # rows of chocolates
            dark = (j + k) % 2 == 0
            p.circle(x, y, 2, BROWN if dark else WOOD)
            if (j + k) % 3 == 0: p.line([(x - 1, y), (x + 1, y)], WHT)     # some with white drizzle


def jewelry_box(p):
    p.rect((8, 3, 39, 16), WOOD); p.rect((11, 5, 36, 14), SKY)             # the open lid with a mirror
    p.line([(13, 12), (18, 7)], WHT)
    p.rect((8, 17, 39, 30), WOOD); p.rect((10, 17, 37, 20), RED)           # the box and its velvet
    p.line([(8, 23), (39, 23)], BROWN)                                     # a drawer
    p.rect((22, 25, 25, 27), GOLD); p.rect((8, 30, 10, 30), BROWN); p.rect((37, 30, 39, 30), BROWN)
    for t in range(13):                                                    # pearls hanging over the front
        a = math.pi * t / 12
        x, y = round(14 + 20 * t / 12), round(19 + 8 * math.sin(a))
        p.dot(x, y, WHT)
    p.circle(24, 28, 1, GOLD)


def ring_box(p):
    p.rect((12, 2, 35, 15), NAVY); p.rect((14, 4, 33, 13), WHT)            # the open lid, lined with satin
    p.rect((12, 16, 35, 30), NAVY)                                         # the box
    p.arc((19, 10, 29, 20), 0, 360, GOLD, 2)                               # a gold ring standing up
    p.rect((14, 18, 33, 23), WHT); p.line([(14, 20), (33, 20)], INK)       # in a cushion with a slit
    p.rect((19, 18, 20, 19), GOLD); p.rect((28, 18, 29, 19), GOLD)
    p.poly([(24, 5), (26, 7), (24, 9), (22, 7)], SKY)                      # its stone
    for (x, y) in ((17, 7), (31, 7), (24, 4)): p.dot(x, y, GOLD)           # sparkle


def perfume(p):
    p.poly([(12, 14), (32, 14), (36, 22), (32, 30), (12, 30), (8, 22)], PINK)  # a cut-glass bottle
    p.line([(12, 18), (12, 26)], WHT); p.line([(14, 16), (16, 16)], WHT)
    p.rect((18, 10, 26, 13), GOLD)                                         # its neck
    p.ell((17, 3, 27, 10), LILAC)                                          # the glass stopper
    p.line([(26, 11), (36, 11), (40, 8)], GOLD)                            # a tube to the spray bulb
    p.circle(42, 8, 3, RED); p.line([(44, 10), (45, 16)], GOLD)            # the bulb and its tassel
    for (x, y) in ((4, 8), (6, 5), (3, 3), (8, 2)): p.dot(x, y, LILAC)     # mist


def snow_globe(p):
    p.rect((8, 25, 39, 30), RED); p.rect((8, 27, 39, 27), GOLD)            # the base
    p.circle(24, 14, 12, SKY)                                              # the glass globe
    p.chord((12, 14, 36, 34), 180, 360, WHT)                               # snow on the ground inside
    p.poly([(18, 4), (24, 16), (12, 16)], GRN); p.poly([(18, 9), (25, 20), (11, 20)], GRN)  # a fir tree
    p.rect((17, 20, 19, 22), BROWN)
    p.rect((27, 15, 33, 21), RED); p.poly([(26, 15), (30, 11), (34, 15)], WHT)  # a little house
    p.rect((29, 18, 30, 21), BROWN)
    for (x, y) in ((16, 6), (28, 5), (33, 9), (14, 12), (24, 9), (21, 13), (31, 7)): p.dot(x, y, WHT)  # snowflakes


def music_box(p):
    p.rect((8, 18, 39, 30), WOOD); p.line([(8, 21), (39, 21)], BROWN)      # the wooden box
    p.rect((20, 24, 27, 27), BROWN)
    p.rect((40, 22, 41, 24), GOLD); p.rect((42, 20, 43, 26), GOLD)         # its winding key
    p.ell((18, 15, 30, 18), GOLD)                                          # the turning stage
    p.ell((17, 9, 31, 13), PINK)                                           # a dancer's tutu
    p.rect((23, 5, 25, 11), PINK); p.circle(24, 3, 2, PINK)                # her body and head
    p.line([(23, 6), (18, 3)], PINK); p.line([(25, 6), (30, 3)], PINK)     # raised arms
    p.line([(23, 13), (22, 15)], PINK); p.line([(25, 13), (26, 15)], PINK)
    for (x, y) in ((6, 6), (40, 9), (11, 12)):                             # music notes
        p.circle(x, y, 1, INK); p.line([(x + 1, y), (x + 1, y - 4)], INK); p.dot(x + 2, y - 4, INK)


def pinata(p):
    p.line([(24, 0), (24, 8)], INK)                                        # the hanging string
    cols = (PINK, BLU, GRN, GOLD, ORG)
    for k in range(5):                                                     # a star of paper cones
        a = math.pi * (-0.5 + 0.4 * k)
        tip = (24 + 17 * math.cos(a), 17 + 14 * math.sin(a))
        nx, ny = -math.sin(a) * 5, math.cos(a) * 5
        p.poly([(24 + nx, 17 + ny), tip, (24 - nx, 17 - ny)], cols[k])
        tx, ty = round(tip[0]), round(tip[1])
        for d in (-1, 0, 1): p.line([(tx, ty), (tx + d, ty + 3)], RED)    # tassels
    p.circle(24, 17, 5, RED)                                               # the round middle
    for y in (15, 19): p.line([(20, y), (28, y)], PINK)                    # fringe stripes


def gift_basket(p):
    p.arc((10, 2, 38, 30), 180, 360, BROWN, 2)                             # the handle
    p.rect((14, 6, 17, 18), GRN); p.rect((15, 3, 16, 6), GRN); p.rect((14, 10, 17, 13), GOLD)  # a bottle
    p.circle(22, 15, 4, RED); p.circle(29, 14, 4, ORG); p.circle(35, 16, 3, RED)  # fruit
    p.line([(22, 11), (23, 9)], BROWN); p.poly([(29, 10), (32, 8), (31, 11)], GRN)
    p.poly([(8, 18), (40, 18), (36, 30), (12, 30)], WOOD)                  # the wicker basket
    for y in (21, 24, 27): p.line([(10, y), (38, y)], BROWN)
    for x in range(14, 36, 5): p.line([(x, 18), (x + 1, 30)], BROWN)
    p.ell((4, 16, 12, 22), RED); p.ell((12, 16, 20, 22), RED); p.rect((10, 17, 13, 21), GOLD)  # a bow


def party_hat(p):
    p.poly([(24, 4), (36, 28), (12, 28)], BLU)                             # the cone
    for y in (9, 15, 21):                                                  # stripes
        for yy in (y, y + 1, y + 2):
            h = (yy - 4) // 2
            p.line([(24 - h, yy), (24 + h, yy)], PINK)
    for (x, y) in ((24, 12), (20, 19), (28, 19), (17, 25), (24, 25), (31, 25)): p.dot(x, y, GOLD)  # dots
    p.ell((10, 26, 38, 30), WHT)                                           # a frilly brim
    p.circle(24, 4, 3, GOLD)                                               # the pompom
    for (x, y, c) in ((5, 6, GRN), (40, 4, RED), (8, 16, RED), (42, 14, GRN), (4, 24, GOLD), (44, 22, PINK)):
        p.rect((x, y, x + 1, y + 1), c)                                    # confetti


def photo_frame(p):
    p.rect((12, 7, 35, 26), SKY)                                           # the photo: sky,
    p.circle(30, 12, 3, ORG)                                               # the sun,
    p.chord((10, 16, 30, 40), 180, 360, GRN); p.chord((20, 18, 37, 40), 180, 360, GRN)  # green hills
    p.rect((17, 17, 21, 21), WHT); p.poly([(16, 17), (19, 14), (22, 17)], ORG)  # and a little house
    for (w, c) in ((0, GOLD), (2, DGOLD)):                                 # the frame round it
        for box in ((8 + w, 3 + w, 39 - w, 4 + w), (8 + w, 29 - w, 39 - w, 30 - w), (8 + w, 3 + w, 9 + w, 30 - w),
                    (38 - w, 3 + w, 39 - w, 30 - w)):
            p.rect(box, c)


def locket(p):
    for t in range(17):                                                    # the chain
        x = round(3 + 21 * t / 16); y = round(0 + 11 * t / 16)
        p.dot(x, y, GOLD if t % 2 else DGOLD); p.dot(47 - x - 1, y, GOLD if t % 2 else DGOLD)
    p.rect((23, 10, 24, 12), DGOLD)                                        # the bail
    p.heart(24, 21, 10, GOLD)                                              # the heart locket
    p.heart(24, 21, 6, DGOLD); p.heart(24, 21, 4, GOLD)                    # its engraved edge
    p.circle(24, 20, 1, RED)                                               # a small stone
    p.line([(17, 14), (19, 13)], WHT)                                      # shine


def piggy_bank(p):
    p.ell((8, 10, 38, 28), PINK)                                           # the body
    for x in (12, 18, 28, 33): p.rect((x, 26, x + 3, 30), HPINK)           # legs
    p.poly([(28, 12), (32, 5), (35, 13)], HPINK)                           # an ear
    p.ell((35, 15, 43, 22), HPINK); p.dot(38, 18, INK); p.dot(40, 18, INK)  # the snout
    p.circle(31, 15, 1, INK)                                               # an eye
    p.rect((18, 10, 26, 11), INK)                                          # the coin slot
    p.arc((3, 14, 10, 20), 90, 330, HPINK)                                 # a curly tail
    p.circle(22, 4, 3, GOLD); p.line([(21, 3), (21, 5)], DGOLD)            # a coin dropping in


def doll(p, x, top, h):
    """A nesting doll h tall whose head starts at top."""
    r, w = max(3, h * 3 // 10), h * 2 // 5 + 1
    c = top + r
    p.ell((x - w, c, x + w, top + h), RED)                                 # the body
    p.circle(x, c, r, RED); p.circle(x, c, r - 2, SKIN)                    # the headscarf and face
    p.dot(x - 1, c - 1, INK); p.dot(x + 1, c - 1, INK)
    if r > 3: p.dot(x - 2, c + 1, PINK); p.dot(x + 2, c + 1, PINK)         # rosy cheeks
    p.ell((x - w + 2, c + r + 1, x + w - 2, top + h - 1), WHT)             # the apron
    m = (c + r + top + h) // 2
    p.circle(x, m, max(1, w // 4), GOLD); p.dot(x, m - max(1, w // 4) - 1, GRN)  # with a flower


def matryoshka(p):
    doll(p, 12, 3, 27); doll(p, 31, 11, 19); doll(p, 42, 18, 12)


def advent_calendar(p):
    p.poly([(4, 11), (24, 1), (43, 11)], RED)                              # the roof
    p.poly([(10, 8), (24, 1), (38, 8)], WHT)                               # snow on it
    p.rect((6, 11, 41, 30), GRN)                                           # the house
    for j in range(4):
        for k in range(5):                                                 # little doors
            x, y = 9 + 6 * k, 13 + 4 * j
            p.rect((x, y, x + 4, y + 2), RED if (j + k) % 2 else GOLD)
    p.rect((21, 21, 25, 23), BROWN); p.rect((26, 21, 27, 23), WHT)         # one door open, a chocolate inside
    p.circle(23, 22, 1, GOLD)


def christmas_cracker(p):
    p.rect((14, 12, 33, 23), RED)                                          # the tube
    p.rect((14, 12, 16, 23), GOLD); p.rect((31, 12, 33, 23), GOLD)         # gold bands
    p.rect((21, 12, 26, 23), GRN)                                          # a middle band
    p.line([(23, 15), (24, 20)], WHT); p.line([(21, 17), (26, 17)], WHT)   # with a star
    p.rect((10, 15, 13, 20), DRED); p.rect((34, 15, 37, 20), DRED)         # twisted necks
    p.poly([(2, 9), (10, 15), (10, 20), (2, 26)], RED); p.poly([(45, 9), (37, 15), (37, 20), (45, 26)], RED)  # ends
    for y in range(9, 27, 2): p.dot(2, y, GOLD); p.dot(45, y, GOLD)        # fringes
    p.line([(17, 14), (19, 22)], WHT); p.line([(28, 14), (30, 22)], WHT)   # paper stripes


def keychain(p):
    p.arc((6, 2, 20, 16), 0, 360, GREY, 2)                                 # the key ring
    p.circle(20, 15, 3, GOLD); p.circle(20, 15, 1, BG)                     # a gold key's head
    p.line([(22, 17), (36, 28)], GOLD, 2)                                  # its blade
    p.line([(31, 24), (33, 22)], GOLD); p.line([(34, 26), (36, 24)], GOLD)  # its teeth
    p.circle(10, 18, 3, GREY); p.circle(10, 18, 1, BG)                     # a silver key
    p.line([(10, 21), (10, 30)], GREY, 2); p.line([(11, 26), (13, 26)], GREY); p.line([(11, 28), (13, 28)], GREY)
    p.line([(14, 15), (16, 22)], INK); p.heart(17, 25, 4, RED)             # a heart charm on a chain
    p.dot(16, 22, WHT)


def mitten(p, x0, flip):
    p.rect((x0, 23, x0 + 11, 30), WHT)                                     # the cuff
    for x in range(x0 + 1, x0 + 11, 2): p.line([(x, 24), (x, 30)], GREY)
    p.ell((x0, 6, x0 + 11, 25), RED)                                       # the hand
    tx = x0 - 3 if flip else x0 + 9
    p.ell((tx, 12, tx + 5, 20), RED)                                       # the thumb
    p.rect((x0 + 1, 16, x0 + 10, 18), WHT)                                 # a knitted stripe
    for x in range(x0 + 2, x0 + 10, 3): p.dot(x, 17, GRN)
    p.dot(x0 + 5, 11, WHT); p.dot(x0 + 4, 10, WHT); p.dot(x0 + 6, 10, WHT); p.dot(x0 + 5, 9, WHT)  # a snowflake


def mittens(p):
    p.arc((10, 0, 38, 14), 180, 360, INK)                                  # the string joining them
    mitten(p, 7, True); mitten(p, 29, False)


def curvepts(x0, y0, x1, y1, bend, n=12):
    """Points along a gentle bow from (x0, y0) to (x1, y1)."""
    mx, my = (x0 + x1) / 2 - bend * (y1 - y0) / 20, (y0 + y1) / 2 + bend * (x1 - x0) / 20
    return [((1 - t) ** 2 * x0 + 2 * (1 - t) * t * mx + t * t * x1, (1 - t) ** 2 * y0 + 2 * (1 - t) * t * my + t * t * y1)
            for t in (k / n for k in range(n + 1))]


DRAW = {s: globals()[s.replace('-', '_')] for s in ORDER}


if __name__ == '__main__':
    out = sys.argv[1]
    os.makedirs(out, exist_ok=True)
    for slug in ORDER:
        p = Pic(); DRAW[slug](p); im = p.im
        cols = sorted({c[:3] for c in im.get_flattened_data()})
        near = min(((math.dist(a, b), a, b) for a, b in itertools.combinations(cols, 2)), default=(999, None, None))
        if near[0] < MIN_DISTANCE: sys.exit(f'{slug}: colours {near[1]} and {near[2]} are only {near[0]:.0f} apart')
        im.convert('RGB').save(os.path.join(out, f'gft-{slug}.png'))
        print(f'gft-{slug}: {NAMES[slug]}, {len(cols)} colours, nearest pair {near[0]:.0f}')

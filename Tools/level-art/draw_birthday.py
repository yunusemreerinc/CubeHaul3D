"""Draws the Birthday theme's levels (LevelSources/birthday), one pixel per cube.

Twenty-four things of a birthday party, each on a 48 x 36 board: a cake of three tiers, a slice of it, a bunch of
balloons, a balloon dog, a stack of presents, a box with a surprise, a puppy in a party hat, a kitten with a cupcake,
bunting over the lawn, a paper crown, the balloons of a tenth birthday, candles to wish on, a card, an invitation, a
clown, a rabbit in a hat, a punch bowl, musical chairs, pin the tail on the donkey, a birthday train, a sundae, a jar of
sweets, cake pops and a birthday badge.

All of them are this project's own: drawn from simple shapes only (no outside artwork, no brand, logo or character); the
levels are played by measured difficulty, not in this order. The party hat and the pinata are the gifts' levels, the
confetti and the party horn New Year's, the birthday cake and the party popper the emojis': every name here is its own.

Colours too close together merge into one when a picture is made into a level, so the script stops if any two colours
of a picture are nearer than MIN_DISTANCE (RGB). It also stops if a picture's top row or bottom row is not one colour:
the pictures are drawn 48 x 36 and then made 48 x 48 by Tools/level-art/pad_to_48x48.py (six rows more above and below).
Run it again after drawing them.

    python3 Tools/level-art/draw_birthday.py LevelSources/birthday
    python3 Tools/level-art/pad_to_48x48.py LevelSources/birthday

Needs Pillow.
"""
import itertools, math, os, sys
from PIL import Image, ImageDraw

W, H = 48, 36
MIN_DISTANCE = 40
BG = '#fdeeb8'                                                             # a pale lemon
RED, DRED, PINK, DPINK, LPINK = '#e0303f', '#96132b', '#f77fa3', '#c8356f', '#fdc4d6'
GOLD, DGOLD, YEL = '#f0b429', '#a8741a', '#ffe066'
GRN, DGRN, LGRN, MINT = '#4c9f50', '#2b6636', '#9ad17f', '#bfead8'
BRN, DBRN, TAN = '#8a5230', '#4d2b1b', '#d9a066'
SKY, BLUE, NAVY, LBLUE = '#8fd0f0', '#3f7fd0', '#2b2f5c', '#c4e8f7'
PURP, DPURP, LPURP, TEAL = '#7b4bb3', '#4b2a78', '#c9a2e8', '#2fa39a'
GREY, DGREY, LGREY = '#8e93a6', '#555a6e', '#c9ccd8'
INK, WHT, ORG = '#262430', '#ffffff', '#f28a2e'
NAMES = {'three-tier-cake': 'Three-Tier Birthday Cake', 'cake-slice': 'Slice of Birthday Cake',
         'party-balloons': 'Bunch of Party Balloons', 'balloon-dog': 'Balloon Dog', 'present-stack': 'Stack of Presents',
         'surprise-box': 'Surprise in the Box', 'party-puppy': 'Puppy in a Party Hat',
         'kitten-cupcake': 'Kitten and Cupcake', 'party-bunting': 'Party Bunting', 'paper-crown': 'Paper Party Crown',
         'number-ten': 'Number Ten Balloons', 'make-a-wish': 'Make a Wish', 'birthday-card': 'Birthday Card',
         'party-invitation': 'Party Invitation', 'party-clown': 'Party Clown', 'rabbit-in-the-hat': 'Rabbit in the Hat',
         'punch-bowl': 'Party Punch Bowl', 'musical-chairs': 'Musical Chairs', 'pin-the-tail': 'Pin the Tail',
         'birthday-train': 'Birthday Train', 'birthday-sundae': 'Birthday Sundae', 'sweet-jar': 'Jar of Party Sweets',
         'cake-pops': 'Cake Pops', 'birthday-badge': 'Birthday Badge'}
ORDER = list(NAMES)
LETTERS = {'A': ('.#.', '#.#', '###', '#.#', '#.#'), 'P': ('##.', '#.#', '##.', '#..', '#..'),
           'R': ('##.', '#.#', '##.', '#.#', '#.#'), 'T': ('###', '.#.', '.#.', '.#.', '.#.'),
           'Y': ('#.#', '#.#', '.#.', '.#.', '.#.'), 'O': ('###', '#.#', '#.#', '#.#', '###')}
STAR = ('...#...', '...#...', '#######', '.#####.', '.#####.', '##...##')
NOTE = ('..###', '..#.#', '..#..', '###..', '###..')


def rgb(h): return tuple(int(h[i:i + 2], 16) for i in (1, 3, 5)) + (255,)


class Pic:
    def __init__(self, bg=BG):
        self.im = Image.new('RGBA', (W, H), rgb(bg))
        self.d = ImageDraw.Draw(self.im)
    def fill(self, c): self.rect((0, 0, W - 1, H - 1), c)
    def ell(self, box, c): self.d.ellipse(box, fill=rgb(c))
    def rect(self, box, c): self.d.rectangle(box, fill=rgb(c))
    def rrect(self, box, r, c): self.d.rounded_rectangle(box, r, fill=rgb(c))
    def poly(self, pts, c): self.d.polygon(pts, fill=rgb(c))
    def line(self, pts, c, w=1): self.d.line(pts, fill=rgb(c), width=w)
    def arc(self, box, a, b, c, w=1): self.d.arc(box, a, b, fill=rgb(c), width=w)
    def chord(self, box, a, b, c): self.d.chord(box, a, b, fill=rgb(c))
    def dot(self, x, y, c): self.d.point((x, y), fill=rgb(c))
    def dots(self, pts, c):
        for x, y in pts: self.dot(x, y, c)
    def bits(self, pts, cs):                                               # confetti: 2 x 2 bits, the colours in turn
        for i, (x, y) in enumerate(pts): self.rect((x, y, x + 1, y + 1), cs[i % len(cs)])
    def circle(self, x, y, r, c): self.ell((x - r, y - r, x + r, y + r), c)
    def art(self, x, y, rows, c):                                          # a little drawing, '#' to a cube
        for j, row in enumerate(rows):
            for i, ch in enumerate(row):
                if ch == '#': self.dot(x + i, y + j, c)
    def text(self, x, y, s, c):
        for i, ch in enumerate(s): self.art(x + 4 * i, y, LETTERS[ch], c)
    def flame(self, x, y):                                                 # a small flame, its foot at (x, y)
        self.rect((x, y - 2, x, y), ORG)
    def bow(self, x, y, s, c, knot):
        self.poly([(x, y), (x - s, y - s // 2 - 1), (x - s, y + s // 2 + 1)], c)
        self.poly([(x, y), (x + s, y - s // 2 - 1), (x + s, y + s // 2 + 1)], c)
        self.rect((x - 1, y - 1, x + 1, y + 1), knot)


def three_tier_cake(p):
    p.rect((0, 33, 47, 35), BRN)                                           # the table
    p.rect((4, 32, 43, 32), GREY)                                          # the plate
    for x0, x1, y0, y1, c, icing in ((8, 39, 23, 31, PINK, WHT), (13, 34, 15, 22, TEAL, WHT), (18, 29, 9, 14, PURP, WHT)):
        p.rect((x0, y0, x1, y1), c); p.rect((x0, y0, x1, y0 + 1), icing)
        for i, x in enumerate(range(x0, x1, 4)): p.rect((x, y0, x + 1, y0 + (4 if i % 2 else 3)), icing)   # icing runs down
    for x in (20, 24, 28): p.rect((x - 1, 5, x - 1, 8), RED); p.flame(x - 1, 4)
    for x in range(11, 40, 5): p.rect((x, 29, x + 1, 30), YEL)
    for x in range(15, 34, 5): p.rect((x + 1, 20, x + 2, 21), YEL)
    p.bits([(3, 5), (9, 12), (4, 19), (41, 4), (37, 11), (42, 18)], (PINK, TEAL, PURP))


def cake_slice(p):
    p.fill(MINT)
    p.ell((1, 27, 46, 34), BLUE); p.ell((4, 27, 43, 32), WHT)              # the plate
    p.poly([(6, 15), (38, 7), (42, 15)], PINK)                             # the icing on top
    p.rect((6, 15, 42, 30), TAN)
    p.rect((6, 15, 42, 17), PINK); p.rect((6, 22, 42, 23), WHT); p.rect((6, 24, 42, 24), RED)   # icing, cream, jam
    for x in (9, 16, 24, 31, 38): p.rect((x, 17, x + 2, 19), PINK)
    p.rect((6, 30, 42, 30), BRN)
    p.dots([(20, 13), (25, 14), (33, 13), (36, 10), (29, 11), (38, 13), (14, 14)], YEL)
    p.dots([(23, 12), (34, 10), (30, 14), (39, 11)], BLUE)
    p.rect((31, 4, 32, 11), WHT); p.dots([(31, 5), (32, 7), (31, 9), (32, 11)], RED)   # the candle
    p.rect((31, 1, 32, 3), ORG)


def balloon(p, x, y, rx, ry, c, shine=WHT):
    p.ell((x - rx, y - ry, x + rx, y + ry), c); p.poly([(x, y + ry - 1), (x - 1, y + ry + 2), (x + 1, y + ry + 2)], c)
    p.rect((x - rx + 3, y - ry + 3, x - rx + 3, y - ry + 6), shine)


def party_balloons(p):
    p.fill(SKY)
    p.ell((-4, 26, 9, 31), WHT); p.ell((36, 23, 52, 28), WHT)              # clouds
    for x, y in ((8, 14), (17, 9), (31, 9), (40, 14), (24, 19)): p.line([(x, y), (24, 34)], INK)
    balloon(p, 8, 13, 5, 6, GRN); balloon(p, 40, 13, 5, 6, ORG)
    balloon(p, 16, 8, 6, 7, YEL); balloon(p, 32, 8, 6, 7, PURP); balloon(p, 24, 15, 6, 7, RED)
    p.bow(24, 31, 4, DPINK, DPINK)


def balloon_dog(p):
    p.fill(LPURP)
    p.rect((0, 32, 47, 35), PURP)
    for x in (10, 16, 28, 34): p.ell((x, 20, x + 5, 32), RED)              # legs
    p.line([(9, 15), (6, 9)], RED, 2); p.ell((3, 2, 9, 11), RED)          # tail
    p.ell((9, 13, 39, 22), RED)                                            # body
    p.ell((32, 9, 37, 18), RED)                                            # neck
    p.ell((25, 1, 31, 10), RED); p.ell((33, 0, 39, 8), RED); p.rect((0, 0, 47, 0), LPURP)   # ears
    p.ell((34, 7, 45, 13), RED); p.rect((44, 9, 46, 11), DRED)             # head and its knot
    for box in ((15, 19, 16, 23), (33, 19, 34, 23), (31, 8, 35, 9), (32, 15, 37, 15)): p.rect(box, DRED)   # twists
    p.rect((9, 14, 10, 16), DRED)
    p.rect((14, 15, 25, 15), WHT); p.rect((39, 9, 42, 9), WHT); p.rect((5, 4, 5, 7), WHT); p.rect((27, 3, 27, 6), WHT); p.rect((35, 2, 35, 5), WHT)   # shines
    for x in (12, 18, 30, 36): p.rect((x, 24, x, 28), WHT)


def present(p, x0, y0, x1, y1, c, ribbon):
    m = (x0 + x1) // 2
    p.rect((x0, y0, x1, y1), c); p.rect((m - 1, y0, m + 1, y1), ribbon); p.rect((x0, (y0 + y1) // 2, x1, (y0 + y1) // 2 + 1), ribbon)


def present_stack(p):
    p.fill(LBLUE)
    p.rect((0, 34, 47, 35), BRN)
    present(p, 6, 23, 41, 33, RED, YEL); present(p, 11, 13, 34, 22, PURP, WHT); present(p, 17, 6, 32, 12, GRN, PINK)
    p.bow(24, 4, 5, PINK, DPINK)
    p.dots([(9, 25), (13, 31), (18, 25), (29, 31), (34, 25), (39, 31), (9, 31), (39, 25)], WHT)
    p.dots([(14, 15), (18, 20), (28, 15), (32, 20)], YEL)


def surprise_box(p):
    p.fill(NAVY)
    for pts in ([(24, 24), (3, 13), (3, 19)], [(24, 24), (7, 1), (14, 1)], [(24, 24), (21, 1), (27, 1)],
                [(24, 24), (34, 1), (41, 1)], [(24, 24), (45, 13), (45, 19)]): p.poly(pts, YEL)   # rays
    p.art(21, 7, STAR, WHT); p.art(8, 10, STAR, PINK); p.art(34, 10, STAR, TEAL)
    p.bits([(17, 3), (30, 4), (18, 17), (30, 17), (4, 6), (43, 6), (12, 19), (35, 20)], (RED, TEAL, PINK))
    p.poly([(12, 23), (3, 27), (5, 30), (12, 27)], DRED); p.poly([(36, 23), (45, 27), (43, 30), (36, 27)], DRED)   # the lids
    p.rect((11, 23, 37, 34), RED); p.rect((11, 23, 37, 24), DRED); p.rect((22, 23, 26, 34), WHT)
    p.rect((0, 35, 47, 35), NAVY)


def party_puppy(p):
    p.fill(LBLUE)
    p.ell((13, 9, 35, 33), TAN)                                            # the head
    p.ell((7, 12, 15, 28), BRN); p.ell((33, 12, 41, 28), BRN)              # ears
    p.poly([(24, 2), (16, 13), (32, 13)], DPINK); p.rect((17, 12, 31, 13), YEL)   # the hat
    p.dots([(24, 6), (21, 10), (26, 9), (28, 11), (23, 8)], WHT); p.circle(24, 2, 1, YEL)
    p.ell((26, 14, 33, 22), BRN)                                           # a patch
    p.rect((18, 17, 20, 20), INK); p.rect((28, 17, 30, 20), INK); p.dot(18, 17, WHT); p.dot(28, 17, WHT)
    p.ell((17, 21, 31, 31), WHT); p.ell((21, 20, 27, 24), INK)             # muzzle and nose
    p.rect((24, 24, 24, 26), INK); p.arc((18, 22, 24, 28), 20, 120, INK); p.arc((24, 22, 30, 28), 60, 160, INK)
    p.rrect((22, 28, 26, 32), 1, PINK)
    p.bits([(4, 5), (10, 3), (3, 31), (37, 4), (43, 8), (43, 30)], (DPINK, YEL, WHT))


def cupcake(p, x, y, c, icing, dots):                                      # its foot at y
    p.poly([(x - 7, y - 8), (x + 7, y - 8), (x + 5, y), (x - 5, y)], c)
    for i in (-4, 0, 4): p.rect((x + i, y - 7, x + i, y), WHT)
    p.ell((x - 8, y - 14, x + 8, y - 6), icing); p.ell((x - 5, y - 18, x + 5, y - 10), icing)
    p.dots([(x - 5, y - 9), (x - 2, y - 12), (x + 3, y - 10), (x + 2, y - 15), (x - 3, y - 15), (x + 6, y - 9)], dots)


def kitten_cupcake(p):
    p.rect((0, 33, 47, 35), TEAL)
    p.arc((1, 17, 13, 34), 60, 270, DGREY, 2)                              # the tail
    p.ell((8, 18, 24, 35), GREY); p.ell((12, 21, 20, 33), WHT)             # the body
    p.poly([(8, 11), (8, 1), (15, 6)], GREY); p.poly([(24, 11), (24, 1), (17, 6)], GREY)   # ears
    p.poly([(9, 8), (9, 4), (12, 6)], PINK); p.poly([(23, 8), (23, 4), (20, 6)], PINK)
    p.ell((7, 5, 25, 20), GREY)
    for y in (6, 8): p.rect((15, y - 1, 17, y - 1), DGREY)                 # stripes
    p.rect((11, 11, 12, 13), INK); p.rect((20, 11, 21, 13), INK); p.ell((13, 13, 19, 18), WHT)
    p.rect((15, 13, 17, 14), PINK); p.rect((16, 15, 16, 16), INK)
    p.rect((0, 33, 47, 35), TEAL); p.ell((9, 30, 15, 34), WHT); p.ell((17, 30, 23, 34), WHT)   # paws
    p.rect((0, 35, 47, 35), TEAL)
    cupcake(p, 36, 33, PURP, PINK, RED)
    p.rect((36, 9, 36, 15), RED); p.flame(36, 8)


def party_bunting(p):
    p.fill(SKY)
    p.rect((0, 30, 47, 35), GRN)
    p.rect((2, 3, 4, 32), BRN); p.rect((43, 3, 45, 32), BRN)               # the posts
    cs = (RED, YEL, BLUE, WHT, PURP, ORG)
    for y0, sag, shift in ((4, 4, 0), (15, 5, 3)):
        ys = [y0 + round(sag * (1 - ((x - 23.5) / 19) ** 2)) for x in range(5, 43)]
        for i in range(6):
            x = 6 + i * 6; y = ys[x + 2 - 5]
            p.poly([(x, y), (x + 4, y), (x + 2, y + 7)], cs[(i + shift) % 6])
        for x, y in zip(range(5, 43), ys): p.dot(x, y, INK)
    for x, y in ((9, 33), (17, 31), (29, 33), (38, 32)): p.dot(x, y, YEL)


def paper_crown(p):
    p.fill(PURP)
    p.poly([(6, 31), (4, 10), (12, 20), (16, 6), (22, 17), (24, 4), (26, 17), (32, 6), (36, 20), (44, 10), (42, 31)], GOLD)
    for x, y, c in ((4, 9, RED), (16, 5, TEAL), (24, 4, RED), (32, 5, TEAL), (44, 9, RED)): p.circle(x, y, 2, c)
    p.rect((6, 25, 42, 31), YEL); p.rect((6, 25, 42, 25), DGOLD); p.rect((6, 31, 42, 31), DGOLD)
    for i, x in enumerate(range(10, 42, 7)): p.rect((x - 1, 27, x + 1, 29), (RED, TEAL)[i % 2])
    p.art(21, 17, STAR, WHT)
    p.bits([(9, 2), (38, 2), (1, 20), (45, 20), (2, 32), (44, 32)], (PINK, WHT))


def number_ten(p):
    p.fill(LPINK)
    p.line([(13, 26), (23, 34)], DGREY); p.line([(33, 26), (23, 34)], DGREY)
    for c, g in ((DGOLD, 0), (GOLD, 1)):                                   # the 1
        p.poly([(5 + g, 10), (12, 2 + g), (17 - g, 2 + g), (17 - g, 27 - g), (10 + g, 27 - g), (10 + g, 11), (7, 13 - g)], c)
    p.rrect((22, 2, 43, 27), 9, NAVY); p.rrect((23, 3, 42, 26), 8, BLUE)   # the 0
    p.rrect((29, 9, 36, 20), 3, NAVY); p.rrect((30, 10, 35, 19), 2, LPINK)
    p.rect((13, 5, 13, 11), WHT); p.rect((26, 9, 26, 16), WHT)
    p.rect((12, 27, 14, 28), DGOLD); p.rect((32, 27, 34, 28), NAVY)
    p.bits([(2, 3), (3, 21), (22, 30), (45, 4), (44, 30), (6, 31), (38, 31)], (WHT, DPINK))


def make_a_wish(p):
    p.fill(NAVY)
    for x in (9, 24, 39): p.circle(x, 8, 6, PURP)                          # the glow
    for x, c in ((9, RED), (24, TEAL), (39, RED)):
        p.poly([(x, 2), (x - 3, 8), (x - 1, 11), (x + 1, 11), (x + 3, 8)], ORG); p.rect((x, 7, x, 10), YEL)
        p.rect((x - 2, 12, x + 2, 27), WHT)
        for y in (14, 19, 24): p.poly([(x - 2, y + 2), (x + 2, y - 1), (x + 2, y + 1), (x - 2, y + 4)], c)   # its stripes
    p.rect((0, 26, 47, 35), PINK)                                          # the cake
    for i, x in enumerate(range(0, 48, 6)): p.rect((x, 26, x + 2, 29 + i % 2), WHT)
    p.rect((0, 26, 47, 27), WHT)
    for i, x in enumerate(range(4, 47, 6)): p.rect((x, 32, x + 1, 32), (TEAL, YEL)[i % 2])
    p.dots([(17, 3), (31, 5), (16, 14), (32, 16), (2, 18), (46, 2)], YEL)


def birthday_card(p):
    p.fill(TEAL)
    p.poly([(24, 3), (43, 6), (43, 33), (24, 32)], LPURP)                  # the inside
    p.rect((6, 3, 32, 33), WHT); p.rect((7, 4, 31, 32), YEL); p.rect((9, 6, 29, 30), WHT)   # the front
    p.rect((11, 21, 27, 28), PINK); p.rect((11, 21, 27, 22), RED)          # a cake
    for x in (12, 17, 22): p.rect((x, 21, x + 1, 24), RED)
    for x in (14, 19, 24): p.rect((x, 16, x, 20), BLUE); p.flame(x, 15)
    p.text(13, 7, 'YAY', PURP)
    for y in (12, 16, 20): p.rect((35, y, 40, y), PURP)                    # the lines written inside
    p.rect((35, 25, 38, 25), RED)


def party_invitation(p):
    p.fill(SKY)
    p.rect((5, 14, 42, 34), DPINK)                                         # the envelope
    p.poly([(5, 14), (24, 2), (42, 14)], DRED)                             # its open flap
    p.rect((10, 4, 37, 27), WHT); p.rect((11, 5, 36, 6), YEL)              # the card
    p.text(14, 9, 'PARTY', PURP)
    for i, x in enumerate((13, 19, 25, 31)): p.poly([(x, 16), (x + 4, 16), (x + 2, 20)], (RED, GRN, ORG, PURP)[i])
    p.poly([(5, 14), (24, 27), (5, 34)], PINK); p.poly([(42, 14), (24, 27), (42, 34)], PINK)
    p.poly([(5, 34), (24, 22), (42, 34)], DPINK)
    p.circle(24, 27, 2, YEL)
    p.rect((0, 35, 47, 35), SKY)


def party_clown(p):
    p.fill(LGRN)
    for x, y in ((10, 11), (8, 17), (11, 22), (38, 11), (40, 17), (37, 22)): p.circle(x, y, 5, ORG)   # hair
    p.ell((11, 5, 37, 30), WHT)
    p.poly([(24, 1), (18, 8), (30, 8)], PURP); p.rect((17, 7, 31, 8), YEL); p.dots([(24, 4), (22, 6), (26, 5)], YEL)   # hat
    for x in (18, 30): p.poly([(x, 10), (x - 2, 15), (x, 20), (x + 2, 15)], BLUE); p.rect((x - 1, 14, x, 16), INK)
    p.chord((15, 16, 33, 28), 10, 170, RED); p.chord((18, 18, 30, 25), 10, 170, WHT)   # the smile
    p.circle(24, 18, 3, RED); p.dot(23, 17, WHT)
    p.circle(14, 21, 1, PINK); p.circle(34, 21, 1, PINK)
    p.poly([(24, 31), (13, 27), (13, 34)], PURP); p.poly([(24, 31), (35, 27), (35, 34)], PURP)   # the bow tie
    p.rect((22, 29, 26, 33), YEL); p.dots([(16, 30), (18, 32), (32, 30), (30, 32), (15, 32), (33, 32)], YEL)


def rabbit_in_the_hat(p):
    p.fill(DPINK)
    p.ell((17, 1, 22, 15), WHT); p.ell((27, 1, 32, 15), WHT)               # ears
    p.rect((19, 4, 20, 12), PINK); p.rect((29, 4, 30, 12), PINK)
    p.ell((14, 9, 35, 26), WHT)
    p.rect((18, 14, 20, 17), INK); p.rect((29, 14, 31, 17), INK); p.dot(18, 14, WHT); p.dot(29, 14, WHT)
    p.rect((24, 17, 25, 18), PINK); p.rect((22, 19, 27, 19), GREY)
    p.rect((13, 24, 36, 33), INK); p.ell((6, 20, 43, 25), INK)             # the hat
    p.rect((13, 26, 36, 28), GOLD)
    p.ell((14, 18, 19, 23), WHT); p.ell((30, 18, 35, 23), WHT)             # its paws over the brim
    p.line([(39, 17), (45, 5)], INK, 2); p.rect((44, 3, 46, 6), WHT)       # the wand
    p.art(3, 5, STAR, GOLD); p.art(37, 28, ('.#.', '###', '.#.'), GOLD); p.art(3, 28, ('.#.', '###', '.#.'), GOLD)
    p.dots([(12, 3), (35, 3), (4, 16), (41, 12), (9, 14)], GOLD)


def punch_bowl(p):
    p.rect((0, 30, 47, 35), PURP)
    p.line([(34, 14), (42, 2)], DGREY, 2); p.rect((41, 2, 45, 3), DGREY)   # the ladle
    p.chord((6, -5, 41, 27), 0, 180, SKY); p.rect((6, 11, 41, 12), WHT)
    p.chord((8, -3, 39, 25), 10, 170, RED)                                 # the punch
    p.ell((8, 11, 39, 16), RED); p.rect((6, 10, 41, 11), WHT)
    p.poly([(20, 26), (27, 26), (31, 31), (16, 31)], SKY)                  # its foot
    for x, y, c in ((14, 15, ORG), (25, 17, ORG), (33, 14, GRN), (20, 20, GRN)):   # slices of fruit
        p.circle(x, y, 2, c); p.dot(x, y, WHT)
    for x in (2, 39): p.rect((x, 24, x + 6, 33), SKY); p.rect((x + 1, 26, x + 5, 32), RED); p.rect((x + 3, 20, x + 3, 25), WHT)   # cups
    p.bits([(3, 4), (12, 3), (24, 5), (4, 14), (33, 4)], (PURP, GRN, RED))


def musical_chairs(p):
    p.fill(LPURP)
    p.rect((0, 28, 47, 35), BRN)
    for x, c in ((3, RED), (18, YEL), (33, TEAL)):                         # three chairs
        p.rect((x, 9, x + 1, 33), c); p.rect((x + 10, 9, x + 11, 33), c)
        p.rect((x, 9, x + 11, 11), c); p.rect((x, 14, x + 11, 15), c)
        p.rect((x - 1, 21, x + 12, 24), c); p.rect((x - 1, 24, x + 12, 24), INK)
    for x, y in ((5, 2), (21, 3), (38, 2), (13, 3), (30, 1)): p.art(x, y, NOTE, INK)
    p.rect((0, 34, 47, 35), BRN)


def pin_the_tail(p):
    p.fill(GRN)
    p.rect((4, 2, 43, 33), WHT); p.rect((5, 3, 42, 32), SKY); p.rect((5, 27, 42, 32), LGRN)   # the poster
    for x in (15, 19, 27, 31): p.rect((x, 20, x + 2, 30), GREY); p.rect((x, 29, x + 2, 30), INK)   # legs
    p.ell((13, 13, 35, 24), GREY)
    p.poly([(14, 19), (9, 9), (15, 7), (20, 15)], GREY); p.ell((6, 8, 15, 15), GREY)   # neck and head
    p.ell((5, 11, 9, 15), WHT); p.rect((10, 10, 10, 11), INK); p.dot(6, 13, INK)
    p.poly([(12, 9), (11, 3), (14, 8)], GREY); p.poly([(14, 9), (16, 3), (17, 9)], GREY)   # ears
    p.line([(16, 8), (21, 14)], INK, 2)                                    # mane
    p.art(33, 15, ('#.#', '.#.', '#.#'), RED)                              # where the tail goes
    p.line([(38, 13), (39, 21)], GREY, 2); p.ell((37, 20, 41, 26), INK)    # the tail, pinned beside
    p.circle(38, 12, 1, RED)
    for x, y in ((4, 2), (42, 2), (4, 32), (42, 32)): p.rect((x, y, x + 1, y + 1), RED)   # pins


def birthday_train(p):
    p.fill(LBLUE)
    p.rect((0, 32, 47, 35), GRN); p.rect((0, 31, 47, 31), DBRN)
    p.rect((3, 14, 12, 27), RED); p.rect((5, 16, 9, 20), YEL); p.rect((2, 12, 13, 13), DBRN)   # the cab
    p.rect((12, 18, 20, 27), RED); p.rect((17, 11, 19, 18), DBRN); p.rect((16, 10, 20, 11), DBRN)   # boiler and chimney
    p.circle(15, 6, 2, WHT); p.circle(10, 4, 2, WHT); p.circle(19, 8, 1, WHT)
    for x, c in ((23, BLUE), (36, PURP)): p.rect((x, 21, x + 9, 27), c); p.rect((x - 2, 25, x, 26), DBRN); p.rect((x, 21, x + 9, 21), YEL)
    p.rect((24, 14, 31, 20), GRN); p.rect((27, 14, 28, 20), YEL); p.rect((24, 17, 31, 17), YEL)   # a present
    p.rect((25, 12, 26, 13), YEL); p.rect((29, 12, 30, 13), YEL)
    p.rect((37, 16, 44, 20), WHT); p.rect((37, 16, 44, 17), PINK)          # a cake
    for x in (38, 41, 44): p.rect((x - 0, 12, x, 15), BLUE); p.flame(x, 11)
    for x in (5, 11, 17, 25, 30, 38, 43): p.circle(x, 28, 2, DBRN); p.dot(x, 28, YEL)   # wheels


def birthday_sundae(p):
    p.fill(SKY)
    p.rect((0, 33, 47, 35), DPINK)
    p.poly([(33, 16), (38, 2), (41, 3), (37, 17)], TAN); p.line([(39, 4), (35, 15)], BRN)   # the wafer
    p.circle(17, 13, 6, PINK); p.circle(31, 13, 6, YEL); p.circle(24, 9, 7, WHT)   # the scoops
    p.poly([(17, 6), (31, 6), (30, 11), (28, 8), (26, 13), (24, 9), (21, 12), (20, 8), (18, 10)], DBRN)   # chocolate
    p.ell((18, 2, 30, 9), DBRN); p.circle(24, 3, 2, RED)
    p.dots([(20, 6), (27, 6), (23, 7), (29, 8)], YEL)
    p.poly([(10, 16), (38, 16), (30, 27), (18, 27)], WHT); p.poly([(13, 18), (35, 18), (29, 26), (19, 26)], PINK)   # the glass
    p.poly([(15, 21), (33, 21), (31, 23), (17, 23)], YEL)
    p.rect((23, 27, 25, 31), WHT); p.rect((17, 31, 31, 33), WHT)
    p.rect((9, 6, 10, 15), RED); p.rect((9, 8, 10, 9), WHT); p.rect((9, 12, 10, 13), WHT)   # a straw


def sweet_jar(p):
    p.rect((0, 33, 47, 35), BRN)
    p.rrect((9, 7, 38, 33), 5, SKY); p.rrect((11, 9, 36, 32), 4, WHT)
    p.rect((12, 2, 35, 7), RED); p.rect((12, 5, 35, 5), DRED); p.rect((21, 1, 26, 1), RED)   # the lid
    cs = (PINK, GRN, ORG, PURP, BLUE)
    for j, y in enumerate((29, 24, 19, 14)):
        for i in range(5 - (j == 3)):
            x = 13 + i * 5 + (j % 2) * 1 + (2 if j == 3 else 0)
            if x + 2 <= 36: p.circle(x + 1, y, 2, cs[(i + 2 * j) % 5]); p.dot(x, y - 1, WHT)
    p.rect((37, 13, 38, 28), SKY)
    p.rrect((16, 19, 31, 27), 2, YEL); p.art(20, 20, STAR, RED)            # the label
    p.circle(4, 31, 2, ORG); p.circle(43, 31, 2, PINK)                     # two outside
    p.dot(3, 30, WHT); p.dot(42, 30, WHT)


def cake_pops(p):
    p.fill(MINT)
    for x, y, c, icing, d in ((8, 12, DBRN, PINK, WHT), (24, 9, DBRN, YEL, RED), (39, 12, DBRN, PURP, WHT)):
        p.rect((x, y, x + 1, 30), WHT)
        p.ell((x - 6, y - 7, x + 7, y + 6), c); p.chord((x - 6, y - 7, x + 7, y + 6), 175, 5, icing)
        for i, xx in enumerate(range(x - 5, x + 6, 3)): p.rect((xx, y - 1, xx + 1, y + (2 if i % 2 else 1)), icing)
        p.dots([(x - 2, y - 4), (x + 2, y - 5), (x + 4, y - 2), (x - 4, y - 1), (x, y - 1)], d)
    p.poly([(4, 27), (43, 27), (46, 34), (1, 34)], RED); p.rect((4, 27, 43, 28), DRED)   # the stand
    for x in range(6, 44, 7): p.rect((x, 31, x + 1, 32), YEL)
    for x, c in ((8, PINK), (24, YEL), (39, PURP)): p.poly([(x - 4, 22), (x, 24), (x - 4, 26)], c); p.poly([(x + 5, 22), (x + 1, 24), (x + 5, 26)], c); p.rect((x, 23, x + 1, 25), c)   # bows


def birthday_badge(p):
    p.fill(LBLUE)
    p.poly([(17, 20), (25, 24), (19, 34), (16, 30), (10, 32)], BLUE); p.poly([(31, 20), (23, 24), (29, 34), (32, 30), (38, 32)], BLUE)   # ribbons
    for i in range(8):                                                     # its scalloped edge
        a = (i + 0.5) * math.pi / 4
        p.circle(round(24 + 10 * math.cos(a)), round(14 + 10 * math.sin(a)), 4, ORG)
    p.rect((0, 0, 47, 0), LBLUE); p.circle(24, 14, 10, RED); p.circle(24, 14, 9, YEL); p.circle(24, 14, 8, WHT)
    p.rrect((20, 8, 28, 20), 3, PURP); p.rect((23, 10, 28, 12), WHT); p.rect((23, 15, 25, 17), WHT); p.rect((27, 9, 28, 10), PURP)   # a 6
    p.bits([(3, 4), (6, 14), (3, 24), (42, 4), (40, 15), (43, 25)], (RED, ORG, BLUE))


DRAW = {k: globals()[k.replace('-', '_')] for k in ORDER}


def close_pairs(im):
    cs = sorted({c[1][:3] for c in im.getcolors(W * H)})
    return [(a, b) for a, b in itertools.combinations(cs, 2) if math.dist(a, b) < MIN_DISTANCE]


def main(out):
    os.makedirs(out, exist_ok=True)
    bad = []
    for key in ORDER:
        p = Pic()
        DRAW[key](p)
        bad += [f'{key}: {a} and {b} are too close' for a, b in close_pairs(p.im)]
        for y in (0, H - 1):
            if len({p.im.getpixel((x, y)) for x in range(W)}) > 1: bad.append(f'{key}: row {y} is not one colour')
        p.im.save(os.path.join(out, f'bday-{key}.png'))
    if bad: sys.exit('\n'.join(bad))
    print(f'{len(ORDER)} pictures in {out}')


if __name__ == '__main__': main(sys.argv[1] if len(sys.argv) > 1 else 'LevelSources/birthday')

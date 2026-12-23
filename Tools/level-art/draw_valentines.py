"""Draws the Valentine's Day theme's levels (LevelSources/valentines), one pixel per cube.

Twenty-four things of the fourteenth of February, each on a 48 x 36 board over a blush pink: an arrow through a heart,
two lovebirds, a bunch of roses, a rose in a vase, heart balloons, a dinner by candlelight, a heart lollipop, a love
potion, a teddy with a heart, a love lock on a bridge, a locket, two swans, a tandem, two glasses, a mailbox, a cake,
candy hearts, the tunnel of love, the calendar's page, dipped strawberries, a latte, a shared umbrella, two penguins and
a heart carved in a tree.

All of them are this project's own: drawn from simple shapes only (no outside artwork, no brand, logo or character); the
levels are played by measured difficulty, not in this order. Hearts of one colour are the emojis' levels and the ring box
and the chocolate box are the gifts': every name here is its own.

Colours too close together merge into one when a picture is made into a level, so the script stops if any two colours
of a picture are nearer than MIN_DISTANCE (RGB). It also stops if a picture's top row or bottom row is not one colour:
the pictures are drawn 48 x 36 and then made 48 x 48 by Tools/level-art/pad_to_48x48.py (six rows more above and below).
Run it again after drawing them.

    python3 Tools/level-art/draw_valentines.py LevelSources/valentines
    python3 Tools/level-art/pad_to_48x48.py LevelSources/valentines

Needs Pillow.
"""
import itertools, math, os, sys
from PIL import Image, ImageDraw

W, H = 48, 36
MIN_DISTANCE = 40
BG = '#fbd0dc'                                                             # a blush pink
RED, DRED, PINK, DPINK, LPINK = '#e0263f', '#96132b', '#f77fa3', '#c8356f', '#fda9c0'
GOLD, DGOLD, YEL, CREAM = '#f0b429', '#a8741a', '#ffe066', '#fff3d6'
GRN, DGRN, LGRN = '#4c9f50', '#2b6636', '#9ad17f'
BRN, DBRN, TAN = '#8a5230', '#4d2b1b', '#d9a066'
SKY, BLUE, NAVY, LBLUE = '#8fd0f0', '#3f7fd0', '#2b2f5c', '#c4e8f7'
PURP, LPURP, TEAL = '#7b4bb3', '#c9a2e8', '#2fa39a'
GREY, DGREY, LGREY = '#8e93a6', '#555a6e', '#c9ccd8'
INK, WHT, ORG = '#262430', '#ffffff', '#f28a2e'
NAMES = {'cupids-arrow': "Cupid's Arrow", 'lovebirds': 'Two Lovebirds', 'rose-bouquet': 'Bouquet of Roses',
         'rose-in-a-vase': 'Red Rose in a Vase', 'heart-balloons': 'Heart Balloons',
         'candlelight-dinner': 'Candlelight Dinner', 'heart-lollipop': 'Heart Lollipop', 'love-potion': 'Love Potion',
         'valentine-teddy': 'Valentine Teddy', 'love-lock': 'Love Lock', 'heart-locket': 'Heart Locket',
         'swan-couple': 'Swan Couple', 'tandem-ride': 'Tandem Ride', 'toast-for-two': 'Toast for Two',
         'valentine-mailbox': 'Valentine Mailbox', 'heart-cake': 'Heart Cake', 'candy-hearts': 'Candy Hearts',
         'tunnel-of-love': 'Tunnel of Love', 'february-fourteenth': 'February Fourteenth',
         'dipped-strawberries': 'Dipped Strawberries', 'heart-latte': 'Heart Latte',
         'shared-umbrella': 'Shared Umbrella', 'penguin-couple': 'Penguin Couple', 'carved-heart-tree': 'Carved Heart Tree'}
ORDER = list(NAMES)
HEARTS = {3: ('#.#', '###', '.#.'),
          5: ('.#.#.', '#####', '#####', '.###.', '..#..'),
          7: ('.##.##.', '#######', '#######', '#######', '.#####.', '..###..', '...#...'),
          9: ('.###.###.', '#########', '#########', '#########', '#########', '.#######.', '..#####..', '...###...',
              '....#....'),
          11: ('..###.###..', '.#########.', '###########', '###########', '###########', '###########', '.#########.',
               '..#######..', '...#####...', '....###....', '.....#.....')}


def rgb(h): return tuple(int(h[i:i + 2], 16) for i in (1, 3, 5)) + (255,)


class Pic:
    def __init__(self, bg=BG):
        self.im = Image.new('RGBA', (W, H), rgb(bg))
        self.d = ImageDraw.Draw(self.im)
    def ell(self, box, c): self.d.ellipse(box, fill=rgb(c))
    def ring(self, box, c, w=1): self.d.ellipse(box, outline=rgb(c), width=w)
    def rect(self, box, c): self.d.rectangle(box, fill=rgb(c))
    def rrect(self, box, r, c): self.d.rounded_rectangle(box, r, fill=rgb(c))
    def poly(self, pts, c): self.d.polygon(pts, fill=rgb(c))
    def line(self, pts, c, w=1): self.d.line(pts, fill=rgb(c), width=w)
    def arc(self, box, a, b, c, w=1): self.d.arc(box, a, b, fill=rgb(c), width=w)
    def chord(self, box, a, b, c): self.d.chord(box, a, b, fill=rgb(c))
    def dot(self, x, y, c): self.d.point((x, y), fill=rgb(c))
    def circle(self, x, y, r, c): self.ell((x - r, y - r, x + r, y + r), c)
    def art(self, x, y, rows, key):                                        # a little drawing, a letter to a cube
        for j, row in enumerate(rows):
            for i, ch in enumerate(row):
                if ch in key: self.dot(x + i, y + j, key[ch])
    def small(self, cx, y, n, c): self.art(cx - n // 2, y, HEARTS[n], {'#': c})   # a heart n cubes wide, from row y down
    def heart(self, cx, cy, s, c):                                         # a big heart, about 2.3 s wide, 2.2 s tall
        for y in range(H):
            for x in range(W):
                u, v = (x - cx) / s, (cy - y) / s + 0.12
                if (u * u + v * v - 1) ** 3 - u * u * v ** 3 <= 0: self.dot(x, y, c)


def cupids_arrow(p):
    p.rect((1, 17, 42, 18), GOLD)                                          # the arrow
    for x in (1, 4, 7):                                                    # its feathers
        p.poly([(x, 16), (x + 2, 16), (x, 11), (x - 1, 11)], WHT if x != 4 else PINK)
        p.poly([(x, 19), (x + 2, 19), (x, 24), (x - 1, 24)], WHT if x != 4 else PINK)
    p.poly([(40, 11), (40, 24), (47, 18), (47, 17)], DGOLD)                # its head
    p.heart(24, 18, 13.5, DRED); p.heart(24, 18, 12, RED)                  # it goes in at the left and out at the right
    p.ell((14, 8, 19, 12), LPINK)                                          # a shine
    p.rect((32, 17, 38, 18), GOLD); p.rect((31, 15, 31, 20), DRED)


def bird(p, cx, face, body, wing, belly):                                  # a round lovebird; face is 1 or -1
    p.poly([(cx - 5 * face, 22), (cx - 10 * face, 33), (cx - 5 * face, 33), (cx - 1 * face, 26)], wing)   # tail
    p.ell((cx - 7, 12, cx + 7, 28), body)
    p.ell((min(cx, cx + 7 * face), 17, max(cx, cx + 7 * face), 27), belly)
    p.ell((cx - 6, 5, cx + 6, 17), body)                                   # head
    p.ell((min(cx - 6 * face, cx), 16, max(cx - 6 * face, cx), 26), wing)
    x = cx + 6 * face
    p.poly([(x, 9), (x + 3 * face, 11), (x, 13)], ORG)                     # beak
    p.rect((cx + 2 * face - 1, 8, cx + 2 * face, 9), INK)                  # eye


def lovebirds(p):
    p.rect((0, 28, 47, 30), BRN)                                           # the branch
    bird(p, 13, 1, GRN, DGRN, LGRN); bird(p, 34, -1, SKY, BLUE, WHT)
    p.rect((0, 28, 47, 30), BRN)
    for x in (11, 15, 32, 36): p.rect((x, 27, x, 29), ORG)                 # toes
    p.small(24, 1, 7, RED)


def rose(p, x, y, c=RED, dark=DRED):                                       # a rose seen from above
    p.circle(x, y, 4, c); p.arc((x - 3, y - 3, x + 3, y + 3), 200, 40, dark); p.arc((x - 2, y - 1, x + 2, y + 2), 20, 200, dark)
    p.dot(x, y, dark)


def rose_bouquet(p):
    for x, y in ((9, 13), (39, 13), (12, 6), (36, 6), (24, 3)): p.ell((x - 4, y - 2, x + 4, y + 5), GRN)   # leaves
    p.poly([(8, 16), (40, 16), (27, 33), (21, 33)], WHT)                 # the paper
    p.poly([(8, 16), (17, 16), (23, 30)], TAN); p.poly([(40, 16), (31, 16), (25, 30)], TAN)
    for x, y in ((24, 6), (15, 8), (33, 8)): rose(p, x, y)
    for x, y in ((11, 15), (37, 15)): rose(p, x, y, PINK, DPINK)
    for x, y in ((20, 14), (29, 14)): rose(p, x, y)
    p.rect((20, 27, 28, 28), DPINK)                                        # the ribbon and its bow
    p.poly([(24, 27), (17, 24), (17, 31)], DPINK); p.poly([(24, 27), (31, 24), (31, 31)], DPINK)
    p.rect((23, 26, 25, 29), RED)


def rose_in_a_vase(p):
    p.rect((0, 31, 47, 35), BRN)                                           # the table
    p.line([(24, 10), (24, 24)], DGRN, 2)
    p.poly([(24, 18), (15, 13), (16, 18)], GRN); p.poly([(25, 20), (34, 15), (33, 20)], GRN)
    p.ell((17, 1, 31, 14), RED); p.poly([(17, 7), (20, 2), (24, 6), (28, 2), (31, 7)], RED)   # the flower
    p.arc((19, 3, 29, 12), 160, 20, DRED); p.arc((21, 5, 27, 11), 340, 200, DRED); p.line([(24, 7), (25, 9)], DRED)
    p.poly([(20, 13), (24, 16), (29, 13), (25, 12)], GRN)
    p.poly([(20, 20), (29, 20), (28, 24), (32, 28), (30, 32), (19, 32), (17, 28), (21, 24)], BLUE)   # the vase
    p.rect((19, 20, 30, 21), LBLUE); p.rect((20, 26, 21, 29), LBLUE)
    for x, y in ((9, 32), (38, 32)): p.ell((x - 3, y - 2, x + 2, y), RED)  # fallen petals
    p.dot(9, 30, LPINK); p.dot(38, 30, LPINK)


def heart_balloons(p):
    p.rect((0, 0, 47, 35), SKY)
    for x0, y0, w in ((0, 25, 14), (34, 28, 12)): p.ell((x0, y0, x0 + w, y0 + 4), WHT)   # clouds
    for x in (12, 24, 36): p.line([(x, 16), (24, 33)], INK)
    p.heart(12, 11, 6.6, PINK); p.heart(36, 11, 6.6, PURP); p.heart(24, 12, 8.2, RED)
    p.rect((8, 7, 9, 9), WHT); p.rect((39, 7, 40, 9), WHT); p.rect((19, 7, 20, 10), WHT)
    p.rect((23, 21, 25, 22), DRED)
    p.poly([(24, 30), (20, 28), (20, 33)], GOLD); p.poly([(24, 30), (28, 28), (28, 33)], GOLD)   # the bow


def candlelight_dinner(p):
    p.rect((0, 0, 47, 35), NAVY)                                           # the night
    for x, y in ((4, 4), (11, 9), (37, 3), (44, 8), (32, 8), (16, 3)): p.dot(x, y, YEL)
    p.rect((0, 25, 47, 35), RED); p.rect((0, 25, 47, 26), WHT)             # the tablecloth
    p.ell((18, 3, 30, 15), PURP)                                           # the glow
    p.poly([(24, 3), (21, 9), (24, 12), (27, 9)], ORG); p.rect((24, 8, 24, 10), YEL)
    p.rect((22, 12, 26, 23), CREAM); p.rect((20, 22, 28, 24), GOLD)        # candle and holder
    for x in (10, 38):
        p.chord((x - 5, 9, x + 5, 21), 0, 180, LBLUE); p.rect((x - 5, 12, x + 5, 15), LBLUE)   # wine glasses
        p.chord((x - 4, 10, x + 4, 20), 0, 180, DPINK)
        p.rect((x, 21, x, 25), LBLUE); p.rect((x - 3, 26, x + 3, 26), LBLUE)
    for x in (10, 38): p.ell((x - 8, 28, x + 8, 33), WHT); p.small(x, 29, 3, DPINK)   # plates
    p.small(24, 28, 5, PINK)


def heart_lollipop(p):
    p.rect((23, 24, 24, 35), WHT)
    p.rect((0, 35, 47, 35), BG); p.rect((23, 34, 24, 34), WHT)
    p.heart(24, 14, 12, RED)
    for r, c in ((10, WHT), (8, RED), (6, PINK), (4, RED), (2, WHT)): p.heart(24, 14, r, c)   # rings of sugar
    p.poly([(24, 29), (16, 26), (16, 33)], TEAL); p.poly([(24, 29), (32, 26), (32, 33)], TEAL)   # the bow
    p.rect((22, 28, 25, 31), GOLD)
    for x, y in ((5, 6), (42, 5), (6, 27), (41, 26)): p.small(x, y, 5, PINK)


def love_potion(p):
    p.rect((0, 32, 47, 35), PURP)
    p.circle(24, 21, 12, LBLUE); p.rect((20, 5, 28, 12), LBLUE)            # the flask
    p.chord((14, 11, 34, 31), 0, 180, DPINK); p.rect((14, 20, 34, 21), DPINK)   # the potion
    p.rect((17, 19, 31, 21), DPINK)
    p.rect((19, 5, 29, 6), GREY); p.rrect((21, 1, 27, 5), 1, BRN)          # rim and cork
    p.small(24, 21, 9, RED); p.rect((21, 22, 21, 23), WHT)
    for x, y in ((17, 23), (31, 24), (19, 28), (30, 28)): p.rect((x, y, x + 1, y + 1), LPINK)   # bubbles
    p.rect((16, 14, 17, 17), WHT)                                          # a shine on the glass
    for x, y, n in ((8, 4, 5), (38, 6, 5), (12, 13, 3), (37, 15, 3)): p.small(x, y, n, RED)


def valentine_teddy(p):
    p.circle(15, 5, 4, BRN); p.circle(33, 5, 4, BRN); p.circle(15, 5, 2, TAN); p.circle(33, 5, 2, TAN)   # ears
    p.ell((10, 18, 38, 38), BRN)                                           # body
    p.ell((13, 2, 35, 20), BRN)                                            # head
    p.ell((18, 10, 30, 19), TAN)
    p.rect((18, 8, 19, 9), INK); p.rect((29, 8, 30, 9), INK)
    p.rect((23, 11, 25, 12), INK); p.arc((20, 11, 24, 16), 20, 160, INK); p.arc((24, 11, 28, 16), 20, 160, INK)
    p.heart(24, 27, 7.6, RED); p.rect((18, 22, 19, 24), LPINK)             # the heart it holds
    p.ell((9, 21, 18, 29), BRN); p.ell((30, 21, 39, 29), BRN)              # paws around it
    p.ell((14, 24, 18, 28), TAN); p.ell((30, 24, 34, 28), TAN)
    p.ell((6, 28, 15, 36), DBRN); p.ell((33, 28, 42, 36), DBRN)            # feet
    p.rect((0, 34, 47, 35), GRN)                                           # on the grass


def love_lock(p):
    p.rect((0, 0, 47, 35), SKY)
    p.rect((0, 24, 47, 35), BLUE)                                          # the river
    for x in range(-36, 60, 9):                                            # the bridge's wire
        p.line([(x, 5), (x + 26, 31)], DGREY); p.line([(x + 26, 5), (x, 31)], DGREY)
    p.rect((0, 0, 47, 1), SKY); p.rect((0, 3, 47, 5), NAVY); p.rect((0, 31, 47, 32), NAVY)   # its rails
    p.rrect((16, 7, 32, 30), 7, LGREY); p.rrect((19, 10, 29, 30), 4, SKY)  # the shackle
    p.heart(24, 23, 9.6, DGOLD); p.heart(24, 23, 8.4, GOLD)                # the lock is a heart
    p.circle(24, 21, 2, INK); p.rect((23, 22, 25, 26), INK)                # the keyhole
    p.rect((17, 18, 18, 19), YEL)
    for x, c in ((8, RED), (40, PINK)):                                    # two more locks
        p.rrect((x - 3, 7, x + 3, 16), 2, LGREY); p.rect((x - 1, 9, x + 1, 12), SKY); p.rect((x - 4, 12, x + 4, 18), c)


def heart_locket(p):
    p.arc((6, -26, 42, 14), 20, 160, DGOLD, 2)                             # the chain
    p.rect((0, 0, 47, 0), BG)
    p.ring((21, 10, 27, 16), DGOLD, 2)
    p.heart(15, 23, 9, DGOLD); p.heart(33, 23, 9, DGOLD)                   # open: two halves
    p.heart(15, 23, 7.8, GOLD); p.heart(33, 23, 7.8, GOLD)
    p.heart(15, 23, 6.2, WHT); p.heart(33, 23, 6.2, WHT)
    p.rect((23, 18, 25, 25), DGOLD)                                        # the hinge
    for x, hair in ((15, BRN), (33, INK)):                                 # a little portrait in each
        p.ell((x - 3, 18, x + 3, 25), hair); p.ell((x - 2, 20, x + 2, 25), TAN); p.rect((x - 2, 26, x + 2, 27), RED)
        p.dot(x - 1, 22, INK); p.dot(x + 1, 22, INK)
    for x, y in ((5, 5), (42, 5)): p.small(x, y, 5, RED)


def swan_couple(p):
    p.rect((0, 24, 47, 35), BLUE)                                          # the lake
    p.ell((13, 1, 35, 23), LPURP)                                          # the evening sun
    p.rect((0, 0, 47, 0), BG)
    for s in (1, -1):
        X = lambda x: x if s == 1 else 47 - x
        p.ell((min(X(1), X(18)), 17, max(X(1), X(18)), 29), WHT)           # body
        p.poly([(X(1), 23), (X(0), 14), (X(9), 18)], WHT)                  # tail feathers
        p.line([(X(16), 23), (X(12), 17), (X(11), 12), (X(13), 8), (X(16), 7)], WHT, 3)   # neck
        p.ell((min(X(14), X(20)), 6, max(X(14), X(20)), 11), WHT)
        p.rect((min(X(20), X(23)), 9, max(X(20), X(23)), 10), ORG); p.dot(X(18), 8, INK)   # beak to beak
        p.arc((min(X(4), X(15)), 18, max(X(4), X(15)), 26), 20, 160, LGREY)                  # wing
    p.rect((0, 28, 47, 35), BLUE)
    for x0, x1, y in ((2, 9, 30), (38, 45, 30), (15, 32, 31), (6, 14, 33), (33, 41, 33)): p.rect((x0, y, x1, y), SKY)
    p.small(24, 2, 5, RED)


def wheel(p, x, y, r):
    p.ring((x - r, y - r, x + r, y + r), INK, 2)
    p.line([(x - r + 2, y), (x + r - 2, y)], LGREY); p.line([(x, y - r + 2), (x, y + r - 2)], LGREY); p.dot(x, y, INK)


def tandem_ride(p):
    p.rect((0, 0, 47, 35), SKY)
    p.rect((0, 31, 47, 35), GRN)
    p.ell((34, 2, 46, 6), WHT); p.ell((2, 4, 11, 8), WHT)
    wheel(p, 8, 25, 6); wheel(p, 39, 25, 6)
    for a, b in (((8, 25), (15, 16)), ((15, 16), (35, 16)), ((15, 16), (18, 26)), ((18, 26), (28, 26)), ((28, 26), (25, 16)),
                 ((28, 26), (35, 16)), ((8, 25), (18, 26)), ((35, 13), (39, 25))): p.line([a, b], RED, 2)   # the long frame
    p.rect((14, 12, 15, 16), RED); p.rect((24, 12, 25, 16), RED)
    p.rrect((11, 10, 17, 12), 1, BRN); p.rrect((21, 10, 27, 12), 1, BRN)   # two saddles
    p.line([(26, 14), (22, 14)], INK); p.rect((32, 11, 36, 12), INK)       # handlebars
    p.circle(18, 26, 2, GOLD); p.circle(28, 26, 2, GOLD)
    p.rrect((36, 13, 44, 18), 1, TAN); p.small(38, 9, 5, DPINK); p.small(42, 10, 5, DPINK)   # a basket of hearts
    p.rect((36, 14, 44, 18), TAN)
    p.small(20, 2, 7, RED)


def toast_for_two(p):
    p.rect((0, 32, 47, 35), DPINK)
    for s in (1, -1):                                                      # two tall glasses, rim to rim
        X = lambda x: x if s == 1 else 47 - x
        def box(x0, y0, x1, y1, c): p.rect((min(X(x0), X(x1)), y0, max(X(x0), X(x1)), y1), c)
        p.poly([(X(11), 7), (X(22), 7), (X(21), 18), (X(19), 22), (X(14), 22), (X(12), 18)], LBLUE)
        p.poly([(X(13), 11), (X(20), 11), (X(20), 17), (X(18), 21), (X(15), 21), (X(13), 17)], GOLD)   # sparkling
        box(16, 23, 17, 30, LBLUE); box(12, 30, 21, 31, LBLUE)             # stem and foot
        for x, y in ((14, 13), (18, 12), (16, 16), (19, 15), (17, 19)): p.dot(X(x), y, WHT)   # bubbles
        p.rect((min(X(12), X(13)), 9, max(X(12), X(13)), 9), WHT)
    p.small(24, 1, 5, RED); p.small(24, 24, 7, RED)
    for x, y in ((15, 2), (32, 2), (5, 6), (42, 6), (5, 18), (42, 18), (7, 27), (40, 27)): p.small(x, y, 3, RED)


def valentine_mailbox(p):
    p.rect((0, 0, 47, 35), SKY)
    p.rect((0, 31, 47, 35), GRN)
    p.rect((21, 21, 25, 33), BRN)                                          # the post
    p.ell((8, 5, 20, 21), RED); p.rect((14, 5, 34, 21), RED); p.rect((8, 12, 20, 21), RED)   # the round box
    p.ell((28, 5, 40, 21), DRED); p.rect((28, 12, 40, 21), DRED)           # its open mouth
    p.rect((14, 4, 15, 11), GOLD); p.rect((14, 4, 19, 7), GOLD)            # the flag is up
    p.poly([(29, 11), (45, 9), (46, 18), (30, 20)], WHT)                   # a letter sticks out
    p.line([(29, 11), (38, 15), (45, 9)], GREY); p.small(38, 13, 3, RED)
    p.small(19, 11, 7, PINK)
    for x in (6, 41): p.rect((x, 27, x, 31), DGRN); p.circle(x, 26, 2, PINK); p.dot(x, 26, YEL)   # flowers


def heart_cake(p):
    p.rect((0, 33, 47, 35), BRN)
    p.ell((3, 27, 45, 34), LGREY); p.rect((0, 34, 47, 35), BRN)            # the stand
    p.rect((8, 14, 40, 29), PINK); p.ell((8, 24, 40, 32), PINK)            # the cake's side
    p.rect((8, 21, 40, 22), DPINK)
    p.ell((8, 9, 40, 19), WHT)                                             # icing on top
    for x in range(8, 41, 4): p.rect((x, 14, min(x + 2, 40), 17 + (x // 4) % 3), WHT)   # drips
    p.heart(24, 13, 5, RED)
    for x in (12, 36): p.rect((x - 1, 5, x, 12), YEL); p.rect((x - 1, 2, x, 4), ORG)   # two candles
    for x in (12, 18, 24, 30, 36): p.small(x, 25, 5, DRED)


def candy_hearts(p):
    for cx, cy, c, word in ((13, 11, PINK, ('#.#.#', '#.#.#', '###.#', '#.#.#', '#.#.#')),            # HI
                            (35, 11, LGRN, ('###.#.#', '#.#.##.', '#.#.#..', '#.#.##.', '###.#.#')),  # OK
                            (13, 27, YEL, ('#.#.###', '#.#.#.#', '.#..#.#', '#.#.#.#', '#.#.###')),   # XO
                            (35, 27, LPURP, ('#...#.###', '##.##.#..', '#.#.#.##.', '#...#.#..', '#...#.###'))):   # ME
        p.heart(cx, cy, 9, WHT); p.heart(cx, cy, 7.9, c)
        p.art(cx - len(word[0]) // 2, cy - 4, word, {'#': DRED})
    p.small(24, 16, 5, RED)
    p.rect((0, 0, 47, 0), BG); p.rect((0, 35, 47, 35), BG)


def tunnel_of_love(p):
    p.rect((0, 0, 47, 35), NAVY)
    p.rect((3, 6, 44, 35), DPINK); p.poly([(3, 6), (24, 1), (44, 6)], DPINK)   # the front
    p.heart(24, 19, 13.6, GOLD); p.heart(24, 19, 12, INK)                  # the heart-shaped way in
    p.rect((0, 26, 47, 35), BLUE)                                          # the water
    for x, y in ((8, 8), (40, 8), (6, 14), (42, 14), (6, 20), (42, 20)): p.rect((x - 1, y, x, y + 1), YEL)   # lamps
    p.poly([(11, 24), (37, 24), (33, 31), (15, 31)], WHT); p.rect((11, 24, 37, 25), RED)   # the boat
    for x, hair, coat in ((20, BRN, LBLUE), (28, GOLD, PINK)):             # two in it
        p.rect((x - 3, 20, x + 3, 23), coat); p.circle(x, 16, 3, hair); p.rect((x - 1, 15, x + 2, 18), TAN)
    p.small(24, 27, 3, RED)
    for x0, x1, y in ((1, 8, 29), (39, 46, 29), (4, 12, 32), (35, 43, 32)): p.rect((x0, y, x1, y), SKY)
    p.rect((0, 35, 47, 35), BLUE)


def february_fourteenth(p):
    p.rrect((7, 4, 41, 34), 2, GREY); p.rrect((6, 3, 40, 33), 2, WHT)      # the calendar
    p.rect((6, 5, 40, 11), RED); p.rrect((6, 3, 40, 8), 2, RED)
    for x in (13, 23, 33): p.rect((x, 1, x + 1, 5), INK)                   # its rings
    p.rect((17, 7, 30, 9), LPINK)
    p.heart(23, 23, 9.6, PINK)                                             # 14 on a heart
    p.art(19, 19, ('.##....#..', '###...##..', '.##..#.#..', '.##.#..#..', '.##.######', '.##....#..', '####...#..'), {'#': DRED})
    for x in (9, 36):
        for y in (15, 20, 25, 30): p.rect((x, y, x + 1, y + 1), GREY)
    p.rect((0, 35, 47, 35), BG)


def dipped_strawberries(p):
    p.rect((0, 0, 47, 35), CREAM)
    p.ell((1, 26, 46, 35), LBLUE); p.rect((0, 34, 47, 35), CREAM); p.rect((0, 35, 47, 35), CREAM)   # the plate
    for cx, top, choc, line in ((8, 5, DBRN, WHT), (39, 5, WHT, DBRN), (24, 7, DBRN, PINK)):
        p.poly([(cx - 7, top + 5), (cx - 5, top + 2), (cx + 5, top + 2), (cx + 7, top + 5), (cx + 6, top + 13), (cx, top + 23),
                (cx - 6, top + 13)], RED)
        for y in range(top + 9, top + 24):                                 # dipped up to here
            for x in range(cx - 8, cx + 9):
                if p.im.getpixel((x, y)) == rgb(RED) and y >= top + 9 + (x % 4 == 1): p.dot(x, y, choc)
        for k in (0, 4):                                                   # an icing zigzag
            for x in range(cx - 6 + k // 2, cx + 7 - k // 2):
                y = top + 12 + k + abs((x - cx) % 4 - 2)
                if p.im.getpixel((x, y)) == rgb(choc): p.dot(x, y, line)
        for x, y in ((cx - 4, top + 5), (cx + 3, top + 6), (cx, top + 5)): p.dot(x, y, YEL)   # seeds
        p.poly([(cx - 6, top + 1), (cx, top + 4), (cx + 6, top + 1), (cx + 2, top), (cx, top - 3), (cx - 2, top)], GRN)


def heart_latte(p):
    p.rect((0, 0, 47, 35), TAN)                                            # the table, from above
    p.ell((36, 12, 46, 23), WHT); p.ell((38, 15, 43, 20), TAN)             # the handle
    p.ell((3, 1, 39, 34), RED); p.ell((5, 3, 37, 32), WHT)                 # saucer and cup
    p.ell((7, 5, 35, 30), BRN)                                             # coffee
    p.heart(21, 17, 9.6, CREAM); p.heart(21, 17, 6.4, BRN); p.heart(21, 17, 4, CREAM)   # the milk's heart
    p.rrect((41, 26, 46, 31), 1, DBRN); p.rrect((41, 3, 46, 8), 1, DBRN)   # two chocolates
    p.small(43, 27, 3, PINK); p.small(43, 4, 3, PINK)
    p.rect((0, 0, 47, 0), TAN); p.rect((0, 35, 47, 35), TAN)


def shared_umbrella(p):
    p.rect((0, 0, 47, 35), LBLUE)
    p.rect((0, 32, 47, 35), GREY)
    for x, y in ((3, 4), (43, 5), (3, 20), (44, 22), (4, 12), (43, 14)): p.small(x, y, 3, PINK)   # it rains hearts
    p.chord((7, 1, 40, 31), 180, 360, RED)                                 # the umbrella
    p.chord((17, 1, 30, 31), 180, 360, WHT)
    for x in (7, 17, 30): p.chord((x, 13, x + 10 + 3 * (x == 17), 19), 180, 360, LBLUE)   # its scalloped edge
    p.rect((23, 14, 24, 25), DBRN)
    for x, hair, coat, legs in ((18, DBRN, BLUE, INK), (30, GOLD, DPINK, INK)):
        p.circle(x, 18, 3, hair); p.rect((x - 2, 18, x + 2, 21), TAN); p.dot(x - 1, 19, INK); p.dot(x + 1, 19, INK)
        p.rrect((x - 4, 22, x + 4, 29), 1, coat); p.rect((x - 3, 30, x - 1, 32), legs); p.rect((x + 1, 30, x + 3, 32), legs)
    p.rect((22, 24, 25, 25), TAN)                                          # both hold it


def penguin(p, cx, face, scarf):
    p.ell((cx - 8, 7, cx + 8, 33), INK)                                    # body
    p.ell((cx - 6, 1, cx + 6, 15), INK)
    p.ell((cx - 5, 14, cx + 5, 32), WHT)
    p.ell((cx - 4, 5, cx + 4, 13), WHT); p.rect((cx, 4, cx, 6), INK)       # its face
    p.rect((cx - 3, 8, cx - 2, 9), INK); p.rect((cx + 2, 8, cx + 3, 9), INK)
    p.poly([(cx - 1, 10), (cx + 1, 10), (cx, 12)], ORG)
    p.rect((cx - 6, 14, cx + 6, 15), scarf); p.rect((cx - 4 * face - 1, 16, cx - 4 * face, 20), scarf)
    p.ell((cx - 6, 31, cx - 1, 34), ORG); p.ell((cx + 1, 31, cx + 6, 34), ORG)
    p.line([(cx - 7 * face, 17), (cx - 9 * face, 25)], INK, 3); p.line([(cx + 7 * face, 17), (cx + 9 * face, 22)], INK, 2)


def penguin_couple(p):
    p.rect((0, 0, 47, 35), SKY)
    p.rect((0, 31, 47, 35), LBLUE)                                         # the ice
    p.poly([(0, 31), (0, 22), (5, 17), (10, 31)], LBLUE); p.poly([(47, 31), (47, 20), (42, 16), (37, 31)], LBLUE)
    penguin(p, 13, 1, RED); penguin(p, 34, -1, PURP)
    p.small(24, 17, 7, RED)                                                # the heart between them
    p.small(24, 5, 5, PINK)
    p.rect((0, 35, 47, 35), LBLUE)


def carved_heart_tree(p):
    p.rect((0, 0, 47, 35), SKY)
    p.rect((0, 31, 47, 35), GRN)
    p.rect((0, 0, 47, 4), DGRN)                                            # leaves above
    for x, r in ((3, 5), (11, 4), (37, 5), (45, 4)): p.circle(x, 5, r, DGRN)
    p.rect((0, 0, 47, 1), DGRN)
    p.poly([(13, 0), (35, 0), (35, 26), (41, 32), (7, 32), (13, 26)], BRN)   # the trunk
    p.rect((0, 0, 47, 1), DGRN)
    for x, y0, y1 in ((15, 5, 13), (33, 8, 20), (15, 20, 29), (32, 25, 30), (20, 27, 31), (27, 28, 31)): p.rect((x, y0, x, y1), DBRN)
    p.heart(24, 15, 8.6, DBRN); p.heart(24, 15, 7.2, TAN)                  # the carved heart
    p.art(19, 11, ('.#.', '#.#', '###', '#.#', '#.#'), {'#': DBRN})        # A
    p.art(23, 12, ('.#.', '###', '.#.'), {'#': RED})                       # +
    p.art(27, 11, ('##.', '#.#', '##.', '#.#', '##.'), {'#': DBRN})        # B
    for x, c in ((3, PINK), (44, PINK), (9, YEL), (39, YEL)): p.rect((x, 27, x, 31), DGRN); p.circle(x, 26, 1, c)   # flowers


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
        p.im.save(os.path.join(out, f'val-{key}.png'))
    if bad: sys.exit('\n'.join(bad))
    print(f'{len(ORDER)} pictures in {out}')


if __name__ == '__main__': main(sys.argv[1] if len(sys.argv) > 1 else 'LevelSources/valentines')

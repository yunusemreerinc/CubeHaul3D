"""Draws the New Year theme's levels (LevelSources/new-year), one pixel per cube.

Twelve New Year sights, each on a 48 x 36 board of a snowy night over snow: bauble, candy cane, gift, bell, Santa hat,
stocking, gingerbread man, snowman, reindeer, sleigh, New Year tree and fireworks, from the plainest to the busiest.
Drawn from simple shapes only (no outside artwork).

    python3 Tools/level-art/draw_new_year.py LevelSources/new-year

Needs Pillow.
"""
import math, os, sys
from PIL import Image, ImageDraw

W, H = 48, 36
NIGHT, SNOW, FLAKE = '#1d2b5a', '#f4f8ff', '#c9d8ff'
RED, DRED, GRN, DGRN, GOLD, YEL, WHT, BRN, INK, BLU, PNK = ('#e63946', '#a8202d', '#2e9e4f', '#1f6b35', '#e0a800',
                                                           '#ffd23f', '#ffffff', '#8a5a2b', '#2b2d3a', '#3a86ff',
                                                           '#ff8fc7')
ORDER = ['bauble', 'candy-cane', 'gift', 'bell', 'santa-hat', 'stocking', 'gingerbread', 'snowman', 'reindeer', 'sleigh',
         'tree', 'fireworks']
NAMES = {'bauble': 'Bauble', 'candy-cane': 'Candy Cane', 'gift': 'Gift', 'bell': 'Bell', 'santa-hat': 'Santa Hat',
         'stocking': 'Stocking', 'gingerbread': 'Gingerbread', 'snowman': 'Snowman', 'reindeer': 'Reindeer',
         'sleigh': 'Sleigh', 'tree': 'New Year Tree', 'fireworks': 'Fireworks'}
FLAKES = ((3, 4), (10, 12), (42, 5), (44, 14), (6, 22), (38, 24), (20, 2), (30, 9))


def rgb(h): return tuple(int(h[i:i + 2], 16) for i in (1, 3, 5)) + (255,)


class Pic:
    def __init__(self, ground=31, flakes=FLAKES):
        self.im = Image.new('RGBA', (W, H), rgb(NIGHT))
        self.d = ImageDraw.Draw(self.im)
        for (x, y) in flakes: self.im.putpixel((x, y), rgb(FLAKE))      # falling snow
        self.ell((-6, ground - 2, 26, ground + 6), SNOW); self.ell((20, ground - 1, 54, ground + 7), SNOW)
        self.rect((0, ground + 2, W - 1, H - 1), SNOW)                   # snowy ground
    def ell(self, box, c): self.d.ellipse(box, fill=rgb(c))
    def rect(self, box, c): self.d.rectangle(box, fill=rgb(c))
    def poly(self, pts, c): self.d.polygon(pts, fill=rgb(c))
    def line(self, pts, c, w=1): self.d.line(pts, fill=rgb(c), width=w)


def bauble(p):
    p.line([(24, 0), (24, 5)], GOLD)                                     # the hanging thread
    p.rect((21, 5, 27, 8), GOLD)                                         # the cap
    p.ell((12, 8, 36, 30), RED)                                          # the ball
    p.ell((17, 12, 22, 17), '#ff8a90')                                   # shine
    p.rect((12, 18, 36, 20), GOLD)                                       # a band


def candy_cane(p):
    p.d.arc((14, 3, 32, 21), 180, 360, fill=rgb(WHT), width=5)           # the hook
    p.line([(29, 12), (29, 31)], WHT, 5)                                 # the stick
    for y in range(13, 31, 5): p.line([(27, y + 2), (31, y)], RED, 2)    # stripes on the stick
    for a in (200, 250, 300):
        t = math.radians(a); p.line([(23 + 7 * math.cos(t), 12 + 7 * math.sin(t)), (23 + 9 * math.cos(t), 12 + 9 * math.sin(t))], RED, 2)


def gift(p):
    p.rect((10, 13, 38, 31), RED)                                        # the box
    p.rect((8, 9, 40, 14), DRED)                                         # the lid
    p.rect((22, 9, 26, 31), GOLD)                                        # ribbons
    p.rect((8, 11, 40, 12), GOLD)
    p.ell((14, 2, 24, 10), GOLD); p.ell((24, 2, 34, 10), GOLD)           # the bow
    p.ell((17, 4, 21, 8), DRED); p.ell((27, 4, 31, 8), DRED)


def bell(p):
    p.poly([(24, 3), (34, 12), (36, 26), (12, 26), (14, 12)], GOLD)      # the bell
    p.rect((10, 25, 38, 27), YEL)                                        # the rim
    p.ell((21, 26, 27, 31), BRN)                                         # the clapper
    p.ell((17, 9, 21, 13), YEL)                                          # shine
    p.poly([(24, 3), (14, 0), (16, 6)], GRN); p.poly([(24, 3), (34, 0), (32, 6)], GRN)  # holly
    p.ell((22, 1, 26, 5), RED)                                           # berry


def santa_hat(p):
    p.poly([(10, 26), (38, 26), (34, 6), (20, 4)], RED)                  # the hat
    p.poly([(20, 4), (34, 6), (42, 14), (36, 10)], RED)                  # its flop
    p.ell((38, 12, 46, 20), WHT)                                         # the pompom
    p.d.rounded_rectangle((6, 24, 42, 31), radius=3, fill=rgb(WHT))      # the fur trim
    p.ell((22, 9, 26, 13), '#ff8a90')


def stocking(p):
    p.line([(24, 0), (24, 4)], BRN)                                      # a nail and string
    p.rect((14, 4, 30, 9), WHT)                                          # the cuff
    p.rect((16, 9, 28, 22), RED)                                         # the leg
    p.ell((10, 18, 32, 31), RED)                                         # the foot
    p.rect((16, 12, 28, 13), GRN); p.rect((16, 16, 28, 17), GRN)         # stripes
    p.ell((26, 22, 31, 27), WHT)                                         # a toe patch
    p.poly([(28, 4), (33, 0), (36, 3), (31, 6)], '#c97a3a')               # a candy peeking out


def gingerbread(p):
    c = '#b8743a'
    p.ell((18, 2, 30, 13), c)                                            # head
    p.rect((16, 12, 32, 24), c)                                          # body
    p.ell((8, 12, 18, 18), c); p.ell((30, 12, 40, 18), c)                # arms
    p.ell((14, 22, 23, 32), c); p.ell((25, 22, 34, 32), c)               # legs
    for (x, y) in ((21, 6), (26, 6)): p.rect((x, y, x + 1, y + 1), WHT)  # eyes
    p.d.arc((21, 7, 27, 11), 20, 160, fill=rgb(WHT))                     # smile
    for y in (15, 19): p.ell((23, y, 25, y + 2), RED)                    # buttons
    for (x0, x1, y) in ((9, 15, 15), (33, 39, 15), (16, 21, 30), (27, 32, 30)): p.line([(x0, y), (x1, y)], WHT)  # icing


def snowman(p):
    p.ell((14, 18, 34, 33), WHT); p.ell((17, 8, 31, 21), WHT)            # body
    p.ell((19, 0, 29, 10), WHT)                                          # head
    p.rect((18, -1, 30, 1), INK); p.rect((21, -3, 27, 0), INK)           # hat
    for (x, y) in ((22, 3), (26, 3)): p.rect((x, y, x, y), INK)          # eyes
    p.poly([(24, 5), (30, 6), (24, 7)], '#ff8c2b')                       # carrot nose
    p.rect((17, 9, 31, 11), RED); p.rect((27, 11, 29, 16), RED)          # scarf
    for y in (13, 17, 23, 27): p.ell((23, y, 25, y + 2), INK)            # buttons
    p.line([(17, 14), (8, 8)], BRN); p.line([(31, 14), (40, 8)], BRN)    # stick arms


def reindeer(p):
    c = '#9c6b3a'
    p.ell((8, 14, 32, 26), c)                                            # body
    for x in (11, 16, 24, 29): p.rect((x, 24, x + 2, 31), c)             # legs
    p.rect((28, 8, 32, 18), c)                                           # neck
    p.ell((28, 4, 40, 12), c)                                            # head
    p.ell((38, 7, 42, 11), RED)                                          # the red nose
    p.rect((32, 6, 33, 7), INK)                                          # eye
    for (x0, dx) in ((30, -1), (34, 1)):                                 # antlers
        p.line([(x0, 4), (x0 + 3 * dx, -1)], BRN); p.line([(x0 + dx, 2), (x0 + 4 * dx, 2)], BRN)
    p.ell((6, 14, 10, 18), WHT)                                          # tail


def sleigh(p):
    p.poly([(8, 14), (34, 14), (38, 24), (12, 24)], RED)                 # the sleigh
    p.poly([(6, 8), (12, 8), (12, 18), (8, 18)], RED)                    # the high back
    p.rect((8, 14, 34, 15), GOLD)                                        # trim
    p.line([(10, 28), (40, 28)], GOLD, 2); p.d.arc((36, 20, 46, 30), 270, 90, fill=rgb(GOLD), width=2)  # runners
    for x in (16, 30): p.line([(x, 24), (x, 28)], GOLD)
    p.rect((18, 8, 26, 14), '#2e9e4f'); p.rect((26, 10, 32, 14), BLU)    # a sack of gifts
    p.rect((21, 8, 22, 14), GOLD); p.rect((28, 10, 29, 14), YEL)


def tree(p):
    for (top, bottom, half) in ((2, 12, 8), (8, 20, 12), (15, 28, 16)):  # three tiers
        p.poly([(24, top), (24 + half, bottom), (24 - half, bottom)], GRN)
    p.rect((21, 28, 27, 32), BRN)                                        # trunk
    p.poly([(24, -2), (26, 2), (22, 2)], YEL); p.ell((22, 0, 26, 4), YEL)  # the star
    for (x, y, c) in ((22, 9, RED), (27, 14, BLU), (18, 17, GOLD), (30, 22, RED), (20, 24, BLU), (26, 20, PNK), (14, 26, GOLD), (33, 26, PNK)):
        p.ell((x - 1, y - 1, x + 1, y + 1), c)                           # baubles
    p.line([(19, 12), (29, 16)], DGRN); p.line([(16, 21), (32, 25)], DGRN)  # tinsel shadows


def fireworks(p):
    for (cx, cy, r, c) in ((14, 9, 8, RED), (33, 7, 7, YEL), (24, 18, 6, BLU), (40, 19, 5, PNK)):
        for k in range(12):                                              # bursts
            a = k * math.pi / 6
            p.line([(cx + 2 * math.cos(a), cy + 2 * math.sin(a)), (cx + r * math.cos(a), cy + r * math.sin(a))], c)
        p.ell((cx - 1, cy - 1, cx + 1, cy + 1), WHT)
    for (x, c) in ((14, RED), (33, YEL)): p.line([(x, 30), (x, 18)], GOLD)  # rising trails
    for x in range(4, 46, 6): p.rect((x, 27, x + 3, 30), '#3a4a7a')       # rooftops


DRAW = {n: globals()[n.replace('-', '_')] for n in ORDER}

if __name__ == '__main__':
    out = sys.argv[1]
    os.makedirs(out, exist_ok=True)
    for name in ORDER:
        p = Pic()
        DRAW[name](p)
        p.im.save(os.path.join(out, f'newyear-{name}.png'))
        print(f'newyear-{name}: {NAMES[name]}, {len(set(p.im.get_flattened_data()))} colours')

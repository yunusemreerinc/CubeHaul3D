"""Draws the Vegetables theme's levels (LevelSources/vegetables), one pixel per cube.

Twelve vegetables, each on a 36 x 36 board of pale green with a soft shadow under it: tomato, carrot, potato, onion,
radish, pepper, cucumber, eggplant, corn, peas, broccoli and pumpkin, from the plainest to the busiest. Drawn from
simple shapes only (no outside artwork).

    python3 Tools/level-art/draw_vegetables.py LevelSources/vegetables

Needs Pillow.
"""
import math, os, sys
from PIL import Image, ImageDraw

W = H = 36
BG, SHADOW = '#eef6e0', '#d3e2bd'
LEAF, LEAF_DK, LEAF_LT = '#4caf50', '#2e7d32', '#8bc34a'
ORDER = ['tomato', 'carrot', 'potato', 'onion', 'radish', 'pepper', 'cucumber', 'eggplant', 'corn', 'peas', 'broccoli',
         'pumpkin']
NAMES = {n: n.capitalize() for n in ORDER}


def rgb(h): return tuple(int(h[i:i + 2], 16) for i in (1, 3, 5)) + (255,)


class Pic:
    def __init__(self, shadow=(6, 29, 30, 34)):
        self.im = Image.new('RGBA', (W, H), rgb(BG))
        self.d = ImageDraw.Draw(self.im)
        if shadow: self.ell(shadow, SHADOW)
    def ell(self, box, c): self.d.ellipse(box, fill=rgb(c))
    def rect(self, box, c): self.d.rectangle(box, fill=rgb(c))
    def poly(self, pts, c): self.d.polygon(pts, fill=rgb(c))
    def line(self, pts, c, w=1): self.d.line(pts, fill=rgb(c), width=w)


def tomato(p):
    p.ell((4, 8, 32, 32), '#e53935')
    p.ell((9, 12, 14, 17), '#ff8a80')                                    # shine
    for a in range(5):                                                   # the green star on top
        t = math.radians(-90 + a * 72)
        p.poly([(18, 9), (18 + 8 * math.cos(t - 0.3), 9 + 5 * math.sin(t - 0.3) + 1),
                (18 + 8 * math.cos(t + 0.3), 9 + 5 * math.sin(t + 0.3) + 1)], LEAF)
    p.rect((17, 3, 18, 9), LEAF_DK)


def carrot(p):
    p.poly([(9, 9), (27, 9), (18, 34)], '#fb8c00')                       # the root
    for y in (14, 19, 24): p.line([(13 + (y - 14) // 3, y), (17, y)], '#e65100')  # ridges
    for (pts, c) in (([(18, 10), (11, 0), (16, 9)], LEAF), ([(18, 10), (25, 0), (20, 9)], LEAF),
                     ([(18, 10), (18, 0), (20, 10)], LEAF_DK)):
        p.poly(pts, c)                                                   # the leaves


def potato(p):
    p.ell((3, 9, 33, 31), '#c8a165')
    p.ell((7, 12, 15, 18), '#dcbc85')                                    # shine
    for (x, y) in ((22, 14), (27, 21), (14, 24), (20, 27), (10, 19)): p.rect((x, y, x + 1, y), '#8d6e45')  # eyes


def onion(p):
    p.ell((6, 9, 30, 32), '#b5651d')                                     # skin
    p.poly([(14, 11), (18, 2), (22, 11)], '#b5651d')                     # the neck
    p.d.ellipse((12, 10, 24, 32), outline=rgb('#7f4512'))              # the layers
    p.line([(18, 4), (18, 31)], '#7f4512')
    p.ell((10, 14, 14, 19), '#d68a45')
    for x in (15, 18, 21): p.rect((x, 31, x, 33), '#e8d3a8')             # roots


def radish(p):
    p.ell((8, 12, 28, 31), '#d81b60')
    p.poly([(14, 29), (22, 29), (18, 35)], '#f8bbd0')                    # the white tip
    p.ell((11, 15, 15, 20), '#f06292')
    for (pts, c) in (([(18, 13), (8, 1), (15, 12)], LEAF), ([(18, 13), (28, 1), (21, 12)], LEAF_DK),
                     ([(18, 13), (17, 0), (21, 12)], LEAF_LT)):
        p.poly(pts, c)


def pepper(p):
    p.ell((5, 9, 19, 33), '#e53935'); p.ell((17, 9, 31, 33), '#e53935')  # two lobes
    p.ell((13, 10, 23, 33), '#c62828')                                   # the middle lobe, darker
    p.ell((8, 13, 11, 19), '#ff8a80')
    p.rect((15, 6, 21, 10), LEAF_DK); p.rect((17, 1, 19, 6), LEAF)        # stem


def cucumber(p):
    p.d.rounded_rectangle((2, 11, 33, 25), radius=7, fill=rgb('#388e3c'))
    p.d.rounded_rectangle((4, 13, 31, 16), radius=2, fill=rgb('#66bb6a'))  # the light stripe
    for (x, y) in ((8, 20), (13, 22), (18, 19), (23, 22), (28, 20), (11, 17), (25, 17)): p.im.putpixel((x, y), rgb('#c5e1a5'))  # bumps
    p.rect((33, 16, 34, 19), '#8d6e45')                                  # stalk


def eggplant(p):
    p.ell((8, 12, 30, 33), '#5e35b1')                                    # body
    p.ell((12, 6, 24, 20), '#5e35b1')
    p.ell((12, 16, 16, 24), '#9575cd')                                   # shine
    p.poly([(11, 10), (25, 10), (22, 14), (18, 12), (14, 14)], LEAF)     # the cap
    p.rect((17, 2, 19, 10), LEAF_DK)


def corn(p):
    for (pts, c) in (([(18, 34), (3, 12), (7, 12), (15, 28)], LEAF), ([(18, 34), (33, 12), (29, 12), (21, 28)], LEAF_DK)):
        p.poly(pts, c)                                                   # husks
    p.ell((11, 2, 25, 32), '#fdd835')                                    # the cob
    for y in range(5, 31, 3):
        for x in range(13, 24, 3):
            if ((x - 18) / 7) ** 2 + ((y - 17) / 15) ** 2 < 0.9: p.rect((x, y, x + 1, y + 1), '#f9a825')  # kernels
    p.poly([(18, 34), (9, 18), (12, 18), (17, 30)], LEAF_LT); p.poly([(18, 34), (27, 18), (24, 18), (19, 30)], LEAF)


def peas(p):
    p.d.chord((1, 2, 35, 32), 0, 180, fill=rgb('#7cb342'))               # the open pod
    p.d.chord((4, 4, 32, 28), 0, 180, fill=rgb('#c5e1a5'))               # its inside
    for x in (8, 13, 18, 23, 28):                                        # the peas, in the pod
        p.ell((x - 3, 17, x + 3, 23), '#43a047')
        p.ell((x - 2, 18, x - 1, 19), '#a5d6a7')
    p.line([(1, 17), (0, 12)], '#558b2f', 2)                             # stalk


def broccoli(p):
    p.poly([(14, 34), (22, 34), (21, 20), (15, 20)], '#9ccc65')          # stalk
    p.line([(18, 22), (11, 15)], '#9ccc65', 3); p.line([(18, 22), (25, 15)], '#9ccc65', 3)
    for (x, y, r) in ((10, 12, 7), (26, 12, 7), (18, 8, 8), (13, 18, 6), (23, 18, 6)):
        p.ell((x - r, y - r, x + r, y + r), '#2e7d32')                   # florets
    for (x, y) in ((8, 9), (14, 6), (20, 4), (24, 9), (29, 12), (11, 16), (17, 12), (22, 16), (26, 18), (15, 20)):
        p.ell((x - 1, y - 1, x + 1, y + 1), '#43a047')


def pumpkin(p):
    for (x0, x1, c) in ((3, 17, '#ef6c00'), (19, 33, '#ef6c00'), (8, 22, '#fb8c00'), (14, 28, '#fb8c00'), (11, 25, '#ffa726')):
        p.ell((x0, 9, x1, 33), c)                                        # the ribs
    for x in (11, 18, 25): p.line([(x, 11), (x, 31)], '#e65100')
    p.rect((16, 3, 20, 10), '#6d4c41')                                   # stem
    p.poly([(20, 5), (30, 2), (27, 8)], LEAF); p.d.arc((22, 3, 32, 13), 180, 300, fill=rgb(LEAF_DK))  # leaf and curl


DRAW = {n: globals()[n] for n in ORDER}

if __name__ == '__main__':
    out = sys.argv[1]
    os.makedirs(out, exist_ok=True)
    for name in ORDER:
        p = Pic()
        DRAW[name](p)
        p.im.save(os.path.join(out, f'vegetable-{name}.png'))
        print(f'vegetable-{name}: {NAMES[name]}, {len(set(p.im.get_flattened_data()))} colours')

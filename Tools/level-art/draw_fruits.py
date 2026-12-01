"""Draws the Fruits theme's new levels (LevelSources/fruits), one pixel per cube.

Ten fruits, each on a 36 x 36 board of cream with a soft shadow under it: apple, cherry, lemon, orange, pear, banana,
peach, kiwi, grapes and pineapple. The theme also plays cube-hunt's Strawberry and Watermelon, moved from Nature (their
files are cube-hunt's, unchanged; themes.json places them). Drawn from simple shapes only (no outside artwork).

    python3 Tools/level-art/draw_fruits.py LevelSources/fruits

Needs Pillow.
"""
import math, os, sys
from PIL import Image, ImageDraw

W = H = 36
BG, SHADOW = '#fff4dc', '#f0dcb4'
LEAF, LEAF_DK, STEM = '#5cb85c', '#3d8b3d', '#7a4a2a'
ORDER = ['apple', 'cherry', 'lemon', 'orange', 'pear', 'banana', 'peach', 'kiwi', 'grapes', 'pineapple']
NAMES = {n: n.capitalize() for n in ORDER}


def rgb(h): return tuple(int(h[i:i + 2], 16) for i in (1, 3, 5)) + (255,)


class Pic:
    def __init__(self, shadow=(7, 29, 29, 34)):
        self.im = Image.new('RGBA', (W, H), rgb(BG))
        self.d = ImageDraw.Draw(self.im)
        if shadow: self.ell(shadow, SHADOW)
    def ell(self, box, c): self.d.ellipse(box, fill=rgb(c))
    def rect(self, box, c): self.d.rectangle(box, fill=rgb(c))
    def poly(self, pts, c): self.d.polygon(pts, fill=rgb(c))
    def line(self, pts, c, w=1): self.d.line(pts, fill=rgb(c), width=w)
    def leaf(self, pts, c=LEAF): self.poly(pts, c)


def apple(p):
    p.ell((5, 8, 19, 30), '#e63946'); p.ell((16, 8, 30, 30), '#e63946')  # two lobes
    p.ell((9, 12, 13, 18), '#ff8a8a')                                    # shine
    p.line([(18, 10), (19, 3)], STEM, 2)
    p.leaf([(20, 6), (27, 2), (25, 8)])


def cherry(p):
    p.line([(11, 22), (19, 4)], LEAF_DK, 1); p.line([(25, 21), (19, 4)], LEAF_DK, 1)  # stems
    p.leaf([(19, 4), (27, 2), (24, 7)])
    for cx in (10, 25):
        p.ell((cx - 6, 19, cx + 6, 31), '#c1121f')
        p.ell((cx - 3, 21, cx - 1, 24), '#ff6b6b')


def lemon(p):
    p.ell((5, 9, 31, 29), '#ffd60a')
    p.poly([(5, 19), (1, 18), (5, 16)], '#ffd60a'); p.poly([(31, 19), (35, 18), (31, 16)], '#ffd60a')  # the tips
    p.ell((10, 12, 17, 16), '#fff3a3')
    p.leaf([(17, 9), (22, 3), (24, 8)])


def orange(p):
    p.ell((5, 6, 31, 32), '#fb8500')
    p.ell((9, 10, 15, 16), '#ffb347')
    for (x, y) in ((22, 14), (25, 22), (14, 25), (20, 27)): p.im.putpixel((x, y), rgb('#d96f00'))  # pores
    p.line([(18, 6), (18, 3)], STEM, 2)
    p.leaf([(19, 4), (27, 1), (25, 6)]); p.leaf([(17, 4), (10, 2), (13, 6)], LEAF_DK)


def pear(p):
    p.ell((6, 14, 30, 33), '#b5d33d')                                    # bottom
    p.ell((11, 5, 25, 22), '#b5d33d')                                    # top
    p.ell((10, 19, 15, 26), '#d9ec8a')                                   # shine
    p.line([(18, 6), (20, 1)], STEM, 2)
    p.leaf([(20, 3), (27, 1), (24, 6)])


def banana(p):
    p.d.chord((2, -6, 34, 28), 20, 160, fill=rgb('#ffd23f'))            # the curved fruit
    p.d.chord((6, -6, 30, 22), 20, 160, fill=rgb(BG))                    # cut out the inside of the curve
    p.d.arc((2, -6, 34, 28), 30, 150, fill=rgb('#e0a800'), width=1)       # the underside
    p.rect((30, 14, 32, 17), '#6b4a2a')                                  # stem end
    p.rect((3, 15, 5, 17), '#4a3320')                                    # tip


def peach(p):
    p.ell((5, 7, 31, 32), '#ffb4a2')
    p.ell((17, 9, 31, 31), '#ff8c69')                                    # the blush
    p.line([(18, 9), (17, 30)], '#e56b55', 1)                            # the crease
    p.ell((9, 12, 13, 17), '#ffd6cc')
    p.line([(18, 8), (18, 4)], STEM, 2)
    p.leaf([(19, 5), (27, 1), (26, 7)]); p.leaf([(17, 6), (10, 3), (12, 8)], LEAF_DK)


def kiwi(p):
    p.ell((1, 6, 19, 30), '#8a6a3b')                                     # the whole fruit, behind
    p.ell((3, 10, 9, 15), '#a8885a')
    p.ell((11, 5, 34, 30), '#6b8e23')                                    # the half: skin
    p.ell((13, 7, 32, 28), '#9acd32')                                    # flesh
    p.ell((19, 13, 26, 22), '#d4ec8c')                                   # core
    for k in range(10):                                                  # seeds round the core
        a = k * math.pi / 5
        p.im.putpixel((int(22.5 + 6 * math.cos(a)), int(17.5 + 7 * math.sin(a))), rgb('#222222'))


def grapes(p):
    p.line([(18, 6), (20, 1)], STEM, 2)
    p.leaf([(20, 4), (30, 1), (28, 8)]); p.leaf([(17, 5), (8, 2), (11, 8)], LEAF_DK)
    rows = ((6, (8, 14, 20, 26)), (12, (11, 17, 23)), (18, (8, 14, 20, 26)), (24, (11, 17, 23)), (29, (14, 20)))
    for (y, xs) in rows:
        for x in xs:
            p.ell((x - 3, y, x + 3, y + 6), '#7b2cbf')
            p.ell((x - 2, y + 1, x - 1, y + 2), '#c77dff')


def pineapple(p):
    for (pts, c) in (([(14, 13), (6, 3), (19, 10)], LEAF_DK), ([(22, 13), (30, 3), (17, 10)], LEAF_DK),
                     ([(15, 13), (11, 0), (20, 11)], LEAF), ([(21, 13), (25, 0), (16, 11)], LEAF),
                     ([(16, 13), (18, 0), (20, 13)], LEAF_DK)):
        p.poly(pts, c)                                                   # the crown
    p.ell((8, 11, 28, 34), '#f4a300')                                    # the body
    for k in range(-3, 4):                                               # the criss-cross
        p.line([(8 + k * 6, 11), (28 + k * 6, 34)], '#c27c00')
        p.line([(28 - k * 6, 11), (8 - k * 6, 34)], '#c27c00')
    p.d.ellipse((8, 11, 28, 34), outline=rgb('#c27c00'))
    # Clip the lines that ran outside the body back to the board.
    for y in range(11, 35):
        for x in range(W):
            if p.im.getpixel((x, y)) == rgb('#c27c00'):
                if ((x - 18) / 10.5) ** 2 + ((y - 22.5) / 12) ** 2 > 1.0: p.im.putpixel((x, y), rgb(BG))


DRAW = {n: globals()[n] for n in ORDER}

if __name__ == '__main__':
    out = sys.argv[1]
    os.makedirs(out, exist_ok=True)
    for name in ORDER:
        p = Pic()
        DRAW[name](p)
        p.im.save(os.path.join(out, f'fruit-{name}.png'))
        print(f'fruit-{name}: {NAMES[name]}, {len(set(p.im.get_flattened_data()))} colours')

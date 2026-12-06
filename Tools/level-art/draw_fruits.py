"""Draws the Fruits theme's new levels (LevelSources/fruits), one pixel per cube.

Twenty-two fruits, each on a 36 x 36 board of cream with a soft shadow under it: apple, cherry, lemon, orange, pear,
banana, peach, kiwi, grapes and pineapple, then plum, apricot, fig, pomegranate, papaya, dragon fruit, grapefruit,
raspberry, blackberry, lychee, persimmon and passion fruit (added later; the theme places every fruit by its measured
difficulty), and a strawberry: the theme's first level, in place of cube-hunt's 29 x 29 Strawberry (527 cubes, retired:
its file stays, unchanged, but no theme plays it). The theme also plays cube-hunt's Watermelon, moved from Nature (its
file is cube-hunt's, unchanged; themes.json places it). Drawn from simple shapes only (no outside artwork).

    python3 Tools/level-art/draw_fruits.py LevelSources/fruits

Needs Pillow.
"""
import math, os, sys
from PIL import Image, ImageDraw

W = H = 36
BG, SHADOW = '#fff4dc', '#f0dcb4'
LEAF, LEAF_DK, STEM = '#5cb85c', '#3d8b3d', '#7a4a2a'
ORDER = ['apple', 'cherry', 'lemon', 'orange', 'pear', 'banana', 'peach', 'kiwi', 'grapes', 'pineapple',
         'plum', 'apricot', 'fig', 'pomegranate', 'papaya', 'dragon-fruit', 'grapefruit', 'raspberry', 'blackberry',
         'lychee', 'persimmon', 'passion-fruit', 'strawberry']
NAMES = {n: ' '.join(w.capitalize() for w in n.split('-')) for n in ORDER}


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


def plum(p):
    p.ell((6, 8, 30, 32), '#6a2c70')
    p.line([(17, 9), (14, 20), (16, 31)], '#43184a')                     # the crease
    p.ell((21, 13, 26, 19), '#a86bb0')                                   # the bloom
    p.line([(18, 9), (19, 3)], STEM, 2)
    p.leaf([(20, 5), (28, 2), (26, 8)])


def apricot(p):
    p.ell((5, 8, 31, 32), '#f9a03f')
    p.ell((5, 14, 20, 32), '#ec6f3b')                                    # the blush
    p.line([(18, 9), (19, 31)], '#b5541f')                               # the crease
    p.ell((23, 13, 27, 18), '#ffd08a')
    p.line([(18, 9), (18, 4)], STEM, 2)
    p.leaf([(19, 5), (27, 2), (25, 8)])


def fig(p):
    p.ell((2, 10, 18, 31), '#5e3a5e'); p.poly([(7, 13), (10, 3), (13, 13)], '#5e3a5e')  # a whole fig, behind
    p.line([(10, 3), (10, 1)], STEM)
    p.ell((15, 12, 34, 33), '#5e3a5e'); p.poly([(21, 15), (24, 6), (28, 15)], '#5e3a5e')  # a fig cut in half
    p.ell((17, 14, 32, 31), '#c5d86d')                                   # its pale green rind
    p.ell((19, 16, 30, 29), '#d6336c')                                   # its red flesh
    for (x, y) in ((22, 19), (26, 18), (24, 22), (21, 25), (27, 25), (24, 27), (28, 21)): p.im.putpixel((x, y), rgb('#ffd166'))  # seeds


def pomegranate(p):
    p.ell((5, 9, 31, 33), '#c1121f')
    p.poly([(14, 10), (15, 3), (18, 7), (21, 3), (22, 10)], '#8f0d17')  # the crown
    p.ell((10, 13, 15, 19), '#ff6b6b')                                   # shine
    p.line([(9, 25), (14, 29)], '#8f0d17')


def papaya(p):
    p.ell((2, 6, 34, 32), '#6a994e')                                     # the skin, halved lengthways
    p.ell((4, 8, 32, 30), '#ff8c42')                                     # the flesh
    p.ell((11, 13, 25, 25), '#c45d2a')                                   # the hollow
    for (x, y) in ((14, 17), (17, 15), (20, 16), (23, 18), (15, 21), (19, 20), (22, 22), (18, 23)):
        p.ell((x - 1, y - 1, x + 1, y + 1), '#222222')                   # black seeds


def dragon_fruit(p):
    p.ell((7, 6, 29, 33), '#e0218a')
    for (x, y, d) in ((8, 14, -1), (28, 14, 1), (7, 23, -1), (29, 23, 1), (12, 8, -1), (24, 8, 1), (18, 5, 0)):
        p.poly([(x, y), (x + 5 * d + (2 if d == 0 else 0), y - 4), (x + 2, y + 2)], '#7cb518')  # green-tipped scales
    for (x, y) in ((14, 16), (22, 15), (18, 22), (13, 26), (23, 26)):
        p.poly([(x, y), (x + 3, y - 3), (x + 4, y + 1)], '#ff7ab8')      # pink scales
    p.ell((11, 12, 14, 17), '#ff9fd0')


def grapefruit(p):
    p.ell((4, 4, 32, 32), '#f7b538')                                     # the peel
    p.ell((6, 6, 30, 30), '#ffb0a8')                                     # the pith
    p.ell((8, 8, 28, 28), '#ef6f6c')                                     # the pink flesh
    for k in range(8):                                                   # segment walls
        a = k * math.pi / 4
        p.line([(18, 18), (round(18 + 10 * math.cos(a)), round(18 + 10 * math.sin(a)))], '#ffb0a8')
    p.ell((16, 16, 20, 20), '#ffb0a8')


def berry(p, body, light, calyx):
    for (x, y) in ((12, 12), (18, 11), (24, 12), (10, 18), (16, 17), (22, 17), (27, 18), (12, 24), (18, 23), (24, 24),
                   (15, 29), (21, 29)):
        p.ell((x - 3, y - 3, x + 3, y + 3), body)                        # the little drupelets
        p.im.putpixel((x - 1, y - 1), rgb(light))
    p.poly([(13, 8), (18, 3), (23, 8), (18, 6)], calyx); p.poly([(10, 7), (18, 5), (26, 7), (18, 9)], calyx)
    p.line([(18, 4), (19, 0)], STEM, 2)


def raspberry(p): berry(p, '#d62246', '#ff8fa3', LEAF)


def blackberry(p): berry(p, '#2d1e3e', '#7d6a9e', LEAF_DK)


def lychee(p):
    p.ell((2, 10, 20, 30), '#c9184a')                                    # a lychee in its rough red shell
    for (x, y) in ((6, 14), (11, 13), (15, 16), (7, 20), (12, 19), (16, 22), (6, 25), (11, 26)): p.im.putpixel((x, y), rgb('#7a0f2c'))
    p.ell((16, 12, 34, 30), '#c9184a')                                   # and one peeled
    p.ell((18, 14, 32, 28), '#d8e2f0')                                   # its white flesh
    p.line([(10, 10), (12, 4)], STEM, 2)


def persimmon(p):
    p.ell((4, 10, 32, 32), '#f57c00')                                    # a squat round fruit
    p.ell((9, 15, 15, 20), '#ffb04c')
    for (pts) in ([(18, 12), (10, 9), (14, 13)], [(18, 12), (26, 9), (22, 13)], [(18, 12), (13, 15), (17, 15)],
                  [(18, 12), (23, 15), (19, 15)]):
        p.poly(pts, '#5a7d2a')                                           # the four-leaved cap
    p.rect((17, 7, 19, 11), STEM)


def passion_fruit(p):
    p.ell((1, 8, 21, 30), '#4a1942')                                     # a wrinkled purple fruit
    for (x, y) in ((6, 13), (12, 12), (16, 17), (8, 21), (14, 24), (5, 25)): p.im.putpixel((x, y), rgb('#7a3d6f'))
    p.ell((14, 9, 35, 31), '#4a1942')                                    # and one cut open
    p.ell((16, 11, 33, 29), '#e8d5f0')                                   # the pith
    p.ell((18, 13, 31, 27), '#ffc300')                                   # the golden pulp
    for (x, y) in ((21, 16), (25, 15), (28, 18), (20, 21), (24, 20), (28, 23), (22, 25), (26, 25)): p.im.putpixel((x, y), rgb('#222222'))


def strawberry(p):
    p.ell((6, 9, 30, 25), '#e63950')                                     # the wide shoulders
    p.poly([(7, 19), (29, 19), (20, 32), (16, 32)], '#e63950')           # narrowing to the tip
    p.ell((14, 27, 22, 33), '#e63950')
    for (x, y) in ((9, 18), (15, 18), (21, 18), (26, 18), (12, 22), (18, 22), (24, 22), (15, 26), (21, 26), (18, 29)):
        p.rect((x, y, x + 1, y + 1), '#ffe27a')                          # the seeds
    for pts in ([(17, 9), (6, 12), (12, 15), (16, 13)], [(19, 9), (30, 12), (24, 15), (20, 13)],
                [(16, 10), (12, 16), (18, 13)], [(20, 10), (24, 16), (18, 13)], [(17, 10), (18, 16), (19, 10)]):
        p.poly(pts, LEAF)                                                # the green calyx
    p.ell((14, 7, 22, 12), LEAF)
    p.line([(18, 8), (19, 2)], LEAF_DK, 2)                               # the stalk


DRAW = {n: globals()[n.replace('-', '_')] for n in ORDER}

if __name__ == '__main__':
    out = sys.argv[1]
    os.makedirs(out, exist_ok=True)
    for name in ORDER:
        p = Pic()
        DRAW[name](p)
        p.im.save(os.path.join(out, f'fruit-{name}.png'))
        print(f'fruit-{name}: {NAMES[name]}, {len(set(p.im.get_flattened_data()))} colours')

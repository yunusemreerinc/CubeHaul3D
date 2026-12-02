"""Draws the Zoo theme's levels (LevelSources/zoo), one pixel per cube.

Twelve zoo animals, each on a 48 x 36 board of sky over grass: flamingo, panda, elephant, hippo, lion, monkey, giraffe,
zebra, koala, kangaroo, crocodile and tiger, from the plainest to the busiest. None of them is in the Animals or Sea Life
themes. Drawn from simple shapes only (no outside artwork).

Colours too close together merge into one when a picture is made into a level, so the script stops if any two colours
of a picture are nearer than MIN_DISTANCE (RGB).

    python3 Tools/level-art/draw_zoo.py LevelSources/zoo

Needs Pillow.
"""
import itertools, os, sys
from PIL import Image, ImageDraw

W, H = 48, 36
MIN_DISTANCE = 40
SKY, GRASS = '#bfe3f5', '#6cbf4a'
WHT, INK, WATER, LEAF, BARK = '#ffffff', '#1d2333', '#3f8fd1', '#2f7d32', '#5a3a22'
ORDER = ['flamingo', 'panda', 'elephant', 'hippo', 'lion', 'monkey', 'giraffe', 'zebra', 'koala', 'kangaroo', 'crocodile',
         'tiger']
NAMES = {n: n.capitalize() for n in ORDER}


def rgb(h): return tuple(int(h[i:i + 2], 16) for i in (1, 3, 5)) + (255,)


class Pic:
    def __init__(self, grass=28):
        self.im = Image.new('RGBA', (W, H), rgb(SKY))
        self.d = ImageDraw.Draw(self.im)
        self.rect((0, grass, W - 1, H - 1), GRASS)
    def ell(self, box, c): self.d.ellipse(box, fill=rgb(c))
    def rect(self, box, c): self.d.rectangle(box, fill=rgb(c))
    def poly(self, pts, c): self.d.polygon(pts, fill=rgb(c))
    def line(self, pts, c, w=1): self.d.line(pts, fill=rgb(c), width=w)
    def eye(self, x, y): self.ell((x - 1, y - 1, x + 1, y + 1), WHT); self.im.putpixel((x, y), rgb(INK))


def flamingo(p):
    pink, dark = '#ff8fb1', '#c9446c'
    p.ell((12, 10, 30, 22), pink)                                        # body
    p.poly([(12, 14), (6, 12), (10, 18)], dark)                          # tail feathers
    p.line([(27, 13), (30, 4)], pink, 3)                                 # neck
    p.ell((28, 1, 35, 7), pink)                                          # head
    p.poly([(34, 3), (40, 6), (34, 7)], WHT); p.poly([(37, 5), (40, 6), (37, 7)], INK)  # beak
    p.im.putpixel((31, 3), rgb(INK))                                     # eye
    p.line([(20, 22), (20, 32)], dark); p.line([(23, 22), (25, 27), (21, 28)], dark)  # one leg tucked up


def panda(p):
    p.line([(40, 0), (40, 28)], LEAF, 2); p.poly([(41, 8), (46, 5), (42, 11)], LEAF)  # bamboo
    p.ell((10, 14, 34, 32), WHT)                                         # body
    p.rect((10, 22, 34, 25), INK)                                        # black band
    p.ell((12, 2, 32, 18), WHT)                                          # head
    p.ell((11, 0, 17, 6), INK); p.ell((27, 0, 33, 6), INK)               # ears
    p.ell((15, 7, 20, 12), INK); p.ell((24, 7, 29, 12), INK)             # eye patches
    p.im.putpixel((18, 9), rgb(WHT)); p.im.putpixel((26, 9), rgb(WHT))
    p.ell((20, 12, 24, 15), INK)                                         # nose
    p.ell((8, 26, 16, 32), INK); p.ell((28, 26, 36, 32), INK)            # paws


def elephant(p):
    grey, dark = '#9aa3b5', '#5f6880'
    p.ell((6, 8, 34, 28), grey)                                          # body
    for x in (9, 15, 24, 30): p.rect((x, 24, x + 4, 31), grey)           # legs
    p.ell((28, 3, 44, 19), grey)                                         # head
    p.ell((24, 4, 34, 18), dark)                                         # ear
    p.line([(42, 15), (44, 22), (41, 28)], grey, 3)                      # trunk
    p.line([(38, 17), (41, 20)], WHT, 2)                                 # tusk
    p.eye(38, 9)
    p.line([(6, 14), (3, 20)], dark)                                     # tail


def hippo(p):
    body, mouth = '#8e7aa6', '#f2a0b0'
    p.rect((0, 24, W - 1, H - 1), WATER)                                 # the pool
    p.ell((4, 12, 34, 30), body)                                         # body in the water
    p.ell((26, 6, 46, 22), body)                                         # head
    p.ell((32, 14, 46, 24), mouth)                                       # open mouth
    p.rect((35, 15, 36, 18), WHT); p.rect((42, 15, 43, 18), WHT)         # teeth
    p.ell((28, 3, 32, 8), body); p.ell((36, 3, 40, 8), body)             # ears
    p.eye(31, 10); p.eye(38, 10)
    p.rect((0, 24, W - 1, 24), WHT)                                      # the waterline


def lion(p):
    body, mane = '#e8a23a', '#a85a1a'
    p.ell((14, 14, 42, 30), body)                                        # body
    for x in (18, 24, 34, 38): p.rect((x, 26, x + 3, 31), body)          # legs
    p.ell((2, 2, 24, 24), mane)                                          # mane
    p.ell((6, 6, 20, 20), body)                                          # face
    p.eye(10, 11); p.eye(16, 11)
    p.poly([(12, 15), (14, 15), (13, 17)], INK)                          # nose
    p.line([(42, 22), (46, 14)], body); p.ell((44, 11, 47, 15), mane)    # tail and its tuft


def monkey(p):
    fur, face = '#8a5a2b', '#e8c39a'
    p.line([(0, 6), (47, 4)], BARK, 3)                                   # the branch
    p.poly([(40, 2), (46, 0), (44, 6)], LEAF)
    p.line([(22, 14), (16, 5)], fur, 3); p.line([(26, 14), (30, 5)], fur, 3)  # arms up to the branch
    p.ell((16, 14, 32, 30), fur)                                         # body
    p.ell((19, 18, 29, 28), face)                                        # belly
    p.ell((14, 6, 34, 20), fur)                                          # head... behind the arms
    p.ell((17, 9, 31, 19), face)                                         # face
    p.ell((11, 9, 16, 14), face); p.ell((32, 9, 37, 14), face)           # ears
    p.eye(21, 12); p.eye(27, 12)
    p.line([(22, 16), (26, 16)], INK)                                    # smile
    p.line([(30, 28), (38, 31), (40, 24)], fur, 2)                       # tail


def giraffe(p):
    coat, spot = '#f2c14e', '#a0602a'
    p.ell((6, 14, 28, 24), coat)                                         # body
    for x in (8, 12, 22, 26): p.rect((x, 22, x + 2, 31), coat)           # legs
    p.poly([(22, 16), (28, 16), (36, 4), (32, 2)], coat)                 # long neck
    p.ell((31, 0, 42, 7), coat)                                          # head
    p.rect((33, 0, 33, 1), spot); p.rect((36, 0, 36, 1), spot)           # ossicones
    for (x, y) in ((10, 16), (16, 18), (22, 16), (13, 20), (28, 12), (31, 8), (19, 21)):
        p.ell((x - 1, y - 1, x + 2, y + 1), spot)                        # spots
    p.eye(37, 3)
    p.line([(6, 17), (2, 24)], spot)                                     # tail
    p.ell((40, 2, 46, 8), LEAF)                                          # a leaf to munch


def zebra(p):
    p.ell((8, 12, 32, 26), WHT)                                          # body
    for x in (10, 15, 24, 29): p.rect((x, 23, x + 2, 31), WHT)           # legs
    p.poly([(26, 14), (32, 14), (40, 4), (35, 2)], WHT)                  # neck
    p.ell((34, 1, 46, 10), WHT)                                          # head
    p.ell((41, 5, 47, 10), INK)                                          # muzzle
    for x in range(10, 32, 3): p.line([(x, 13), (x + 2, 24)], INK)       # stripes
    for x in (10, 15, 24, 29):                                           # leg stripes, on each leg
        for y in (26, 29): p.rect((x, y, x + 2, y), INK)
    p.line([(28, 13), (36, 1)], INK, 2)                                  # mane
    p.eye(38, 4)
    p.line([(8, 16), (4, 22)], INK)                                      # tail


def koala(p):
    fur, nose = '#a7aab6', INK
    p.line([(38, 0), (38, 35)], BARK, 4)                                 # the tree
    for (x, y) in ((42, 6), (42, 16), (33, 22)): p.ell((x - 3, y - 2, x + 3, y + 2), LEAF)  # eucalyptus
    p.ell((14, 14, 36, 32), fur)                                         # body hugging the tree
    p.ell((12, 2, 34, 22), fur)                                          # head
    p.ell((6, 0, 18, 12), fur); p.ell((28, 0, 40, 12), fur)              # big ears
    p.ell((9, 3, 15, 9), WHT); p.ell((31, 3, 37, 9), WHT)                # ear fluff
    p.ell((19, 10, 27, 19), nose)                                        # the big nose
    p.eye(17, 9); p.eye(29, 9)
    p.line([(34, 20), (38, 22)], fur, 2)                                 # an arm round the tree


def kangaroo(p):
    fur, joey = '#c98a4b', '#e9be86'
    p.line([(12, 27), (2, 34)], fur, 4)                                  # the tail
    p.ell((10, 9, 28, 30), fur)                                          # body
    p.rect((20, 7, 26, 13), fur)                                         # neck
    p.ell((18, 0, 31, 11), fur)                                          # head
    p.poly([(20, 2), (19, -3), (23, 1)], fur); p.poly([(26, 1), (28, -3), (29, 3)], fur)  # ears
    p.eye(26, 4); p.im.putpixel((30, 7), rgb(INK))                       # eye and nose
    p.ell((15, 18, 26, 28), joey)                                        # the pouch
    p.ell((17, 15, 23, 21), joey); p.eye(20, 17)                         # a joey peeking out
    p.rect((18, 28, 32, 31), fur)                                        # big feet
    p.line([(26, 14), (31, 18)], fur, 2)                                 # little arms


def crocodile(p):
    body, belly = '#4f8a3a', '#b7d98a'
    p.rect((0, 22, W - 1, 27), WATER)                                    # the river
    p.poly([(2, 20), (30, 16), (46, 18), (46, 22), (30, 24), (2, 22)], body)  # body and snout
    p.poly([(30, 22), (46, 22), (46, 25), (30, 24)], belly)              # the lower jaw
    for x in range(32, 46, 3): p.poly([(x, 21), (x + 1, 23), (x + 2, 21)], WHT)  # teeth
    for x in range(6, 30, 4): p.poly([(x, 18), (x + 2, 15), (x + 4, 18)], body)  # back ridges
    p.ell((28, 13, 33, 18), body); p.eye(30, 15)                         # the eye bump
    for x in (10, 22): p.rect((x, 22, x + 3, 26), body)                  # legs in the water


def tiger(p):
    coat, muzzle = '#f08a24', '#fff1d6'
    p.ell((14, 12, 44, 28), coat)                                        # body
    for x in (18, 24, 36, 40): p.rect((x, 24, x + 3, 31), coat)          # legs
    for x in range(18, 42, 4): p.line([(x, 13), (x + 2, 22)], INK, 2)    # stripes
    p.ell((2, 4, 22, 22), coat)                                          # head
    p.ell((3, 1, 9, 7), coat); p.ell((15, 1, 21, 7), coat)               # ears
    p.ell((6, 12, 18, 21), muzzle)                                       # muzzle
    p.eye(8, 10); p.eye(16, 10)
    p.poly([(11, 14), (13, 14), (12, 16)], '#e0607a')                    # nose
    for (x0, x1) in ((3, 6), (18, 21)): p.line([(x0, 8), (x1, 9)], INK)  # face stripes
    p.line([(44, 18), (47, 10)], coat, 2); p.rect((46, 9, 47, 11), INK)  # tail


DRAW = {n: globals()[n] for n in ORDER}

if __name__ == '__main__':
    out = sys.argv[1]
    os.makedirs(out, exist_ok=True)
    worst = []
    for name in ORDER:
        p = Pic()
        DRAW[name](p)
        cols = list({c[:3] for c in p.im.get_flattened_data()})
        d, a, b = min((sum((x - y) ** 2 for x, y in zip(a, b)) ** 0.5, a, b) for a, b in itertools.combinations(cols, 2))
        if d < MIN_DISTANCE: worst.append(f'{name}: #%02x%02x%02x and #%02x%02x%02x are {d:.0f} apart' % (a + b))
        p.im.save(os.path.join(out, f'zoo-{name}.png'))
        print(f'zoo-{name}: {NAMES[name]}, {len(cols)} colours, nearest pair {d:.0f}')
    if worst: sys.exit('colours too close: ' + '; '.join(worst))

"""Draws the Sea Life theme's levels (LevelSources/sea-life), one pixel per cube.

Twelve sea creatures under water, each on a 48 x 36 board of sea over a sandy floor with a few bubbles: starfish,
jellyfish, crab, seahorse, pufferfish, octopus, dolphin, whale, shark, stingray, lobster and squid, from the plainest
to the busiest. Drawn from simple shapes only (no outside artwork).

    python3 Tools/level-art/draw_sea_life.py LevelSources/sea-life

Needs Pillow.
"""
import math, os, sys
from PIL import Image, ImageDraw

W, H = 48, 36
SEA, SAND, BUBBLE = '#2f8fd1', '#f2d49b', '#bfe6ff'
INK, WHT = '#1d2333', '#ffffff'
ORDER = ['starfish', 'jellyfish', 'crab', 'seahorse', 'pufferfish', 'octopus', 'dolphin', 'whale', 'shark', 'stingray',
         'lobster', 'squid']
NAMES = {n: n.capitalize() for n in ORDER}


def rgb(h): return tuple(int(h[i:i + 2], 16) for i in (1, 3, 5)) + (255,)


class Pic:
    def __init__(self, bubbles=((41, 5), (44, 10), (39, 13))):
        self.im = Image.new('RGBA', (W, H), rgb(SEA))
        self.d = ImageDraw.Draw(self.im)
        self.d.rectangle((0, 32, W - 1, H - 1), fill=rgb(SAND))
        self.d.ellipse((-6, 29, 14, 37), fill=rgb(SAND)); self.d.ellipse((30, 30, 54, 38), fill=rgb(SAND))
        for (x, y) in bubbles: self.d.ellipse((x - 1, y - 1, x + 1, y + 1), fill=rgb(BUBBLE))
    def ell(self, box, c): self.d.ellipse(box, fill=rgb(c))
    def rect(self, box, c): self.d.rectangle(box, fill=rgb(c))
    def poly(self, pts, c): self.d.polygon(pts, fill=rgb(c))
    def line(self, pts, c, w=1): self.d.line(pts, fill=rgb(c), width=w)
    def eye(self, x, y): self.ell((x - 1, y - 1, x + 1, y + 1), WHT); self.im.putpixel((x, y), rgb(INK))


def star(cx, cy, r1, r2, n=5, rot=-90):
    return [(cx + (r1 if k % 2 == 0 else r2) * math.cos(math.radians(rot + 180 * k / n)),
             cy + (r1 if k % 2 == 0 else r2) * math.sin(math.radians(rot + 180 * k / n))) for k in range(2 * n)]


def starfish(p):
    p.poly(star(23.5, 17, 15, 6), '#ff7a59')
    p.poly(star(23.5, 17, 9, 3.5), '#ffb38a')


def jellyfish(p):
    for x in range(14, 34, 4):                                         # tentacles
        p.line([(x, 17), (x + 1, 23), (x, 29)], '#c77dff', 1)
    p.d.pieslice((12, 4, 35, 27), 180, 360, fill=rgb('#e0a8ff'))      # bell
    p.rect((12, 15, 35, 17), '#c77dff')
    p.ell((17, 8, 22, 12), '#f3dcff')                                  # shine


def crab(p):
    p.ell((13, 16, 34, 29), '#e8424f')                                 # shell
    for x in (13, 16, 31, 34): p.line([(x, 25), (x - (3 if x < 24 else -3), 31)], '#e8424f', 2)  # legs
    p.ell((6, 8, 13, 15), '#e8424f'); p.ell((34, 8, 41, 15), '#e8424f')  # claws
    p.line([(12, 15), (16, 19)], '#e8424f', 2); p.line([(35, 15), (31, 19)], '#e8424f', 2)
    p.line([(20, 16), (20, 12)], '#b0263a'); p.line([(27, 16), (27, 12)], '#b0263a')  # eye stalks
    p.eye(20, 11); p.eye(27, 11)


def seahorse(p):
    p.ell((18, 3, 27, 11), '#ffb703')                                  # head
    p.poly([(26, 6), (33, 7), (33, 9), (26, 9)], '#ffb703')            # snout
    p.ell((17, 9, 28, 24), '#ffb703')                                  # belly
    p.d.arc((14, 20, 26, 31), 0, 270, fill=rgb('#ffb703'), width=3)    # curled tail
    for y in range(11, 23, 3): p.line([(19, y), (26, y)], '#fb8500')   # rings
    p.poly([(16, 10), (12, 14), (17, 17)], '#fb8500')                  # fin
    p.eye(22, 6)


def pufferfish(p):
    p.ell((10, 6, 36, 30), '#f9d65c')
    p.ell((14, 16, 32, 29), '#fff3c4')                                 # belly
    for k in range(16):                                                # spikes
        a = math.radians(k * 22.5)
        x, y = 23 + 14 * math.cos(a), 18 + 13 * math.sin(a)
        p.line([(23 + 12 * math.cos(a), 18 + 11 * math.sin(a)), (x, y)], '#b88a00')
    for (x, y) in ((17, 12), (24, 10), (30, 13), (20, 16)): p.rect((x, y, x + 1, y + 1), '#b88a00')  # spots
    p.eye(30, 14)
    p.poly([(10, 18), (4, 13), (4, 23)], '#f9d65c')                    # tail


def octopus(p):
    for k in range(6):                                                 # arms
        x = 12 + k * 5
        p.d.arc((x - 3, 20, x + 3, 32), 90 if k % 2 else 0, 270 if k % 2 else 180, fill=rgb('#d1495b'), width=2)
        p.line([(x, 19), (x, 27)], '#d1495b', 2)
    p.ell((13, 3, 35, 23), '#d1495b')                                  # head
    for (x, y) in ((18, 8), (29, 7), (23, 13)): p.ell((x - 1, y - 1, x + 1, y + 1), '#f28b9a')  # spots
    p.eye(19, 15); p.eye(28, 15)


def dolphin(p):
    p.ell((6, 11, 38, 25), '#7aa6c2')                                  # body
    p.ell((10, 17, 34, 25), '#d6e6f0')                                 # belly
    p.poly([(36, 17), (45, 19), (36, 21)], '#7aa6c2')                  # snout
    p.poly([(20, 12), (24, 4), (27, 12)], '#5a87a6')                   # dorsal fin
    p.poly([(8, 17), (1, 11), (3, 18), (1, 25)], '#5a87a6')            # tail
    p.poly([(22, 22), (19, 28), (26, 23)], '#5a87a6')                  # flipper
    p.eye(33, 16)


def whale(p):
    p.ell((4, 8, 40, 28), '#3d5a80')
    p.ell((10, 20, 38, 28), '#98c1d9')                                 # belly
    for x in range(14, 36, 4): p.line([(x, 22), (x + 1, 27)], '#3d5a80')  # throat grooves
    p.poly([(6, 16), (0, 8), (1, 18), (0, 26)], '#3d5a80')             # tail
    p.eye(33, 15)
    p.line([(27, 7), (25, 2)], BUBBLE); p.line([(27, 7), (30, 2)], BUBBLE)  # spout


def shark(p):
    p.ell((5, 12, 40, 26), '#8d99ae')
    p.ell((14, 19, 40, 26), '#edf2f4')                                 # belly
    p.poly([(20, 13), (24, 3), (28, 13)], '#6c7a91')                   # dorsal fin
    p.poly([(7, 18), (0, 8), (2, 19), (0, 28)], '#6c7a91')             # tail
    p.poly([(24, 24), (20, 31), (29, 25)], '#6c7a91')                  # pectoral fin
    p.line([(33, 22), (38, 21)], INK)                                  # mouth
    for x in range(34, 38, 2): p.rect((x, 22, x, 22), WHT)             # teeth
    for x in (28, 30, 32): p.line([(x, 16), (x, 19)], '#6c7a91')       # gills
    p.eye(35, 17)


def stingray(p):
    p.poly([(23.5, 5), (44, 17), (23.5, 25), (3, 17)], '#9b7653')      # wings
    p.poly([(23.5, 9), (36, 17), (23.5, 22), (11, 17)], '#b89470')
    for (x, y) in ((17, 15), (30, 15), (23, 19), (20, 12), (27, 12)): p.ell((x - 1, y - 1, x + 1, y + 1), '#6e5038')  # spots
    p.line([(23, 25), (23, 34)], '#6e5038', 1); p.line([(23, 34), (21, 35)], '#6e5038')  # tail
    p.eye(21, 9); p.eye(26, 9)


def lobster(p):
    p.ell((17, 9, 30, 22), '#c0392b')                                  # body
    for y in range(21, 31, 3): p.ell((19, y, 28, y + 3), '#c0392b')    # tail segments
    p.poly([(18, 30), (23, 34), (29, 30)], '#e74c3c')                  # tail fan
    p.line([(19, 11), (10, 5)], '#c0392b', 2); p.line([(28, 11), (37, 5)], '#c0392b', 2)  # arms
    p.ell((4, 1, 12, 8), '#e74c3c'); p.ell((35, 1, 43, 8), '#e74c3c')  # claws
    p.rect((7, 1, 8, 4), SEA); p.rect((39, 1, 40, 4), SEA)            # pincer gaps
    for y in (14, 17, 20): p.line([(17, y), (12, y + 3)], '#c0392b'); p.line([(30, y), (35, y + 3)], '#c0392b')  # legs
    p.line([(21, 9), (15, 1)], '#e74c3c'); p.line([(26, 9), (32, 1)], '#e74c3c')  # antennae
    p.eye(21, 11); p.eye(26, 11)


def squid(p):
    p.poly([(23.5, 1), (31, 10), (29, 20), (18, 20), (16, 10)], '#f4a261')  # mantle
    p.poly([(23.5, 1), (28, 6), (19, 6)], '#e76f51')                   # fin
    for x in range(17, 31, 3): p.line([(x, 20), (x + (1 if x % 2 else -1), 29)], '#e76f51', 1)  # arms
    p.line([(19, 20), (12, 31)], '#e76f51', 2); p.line([(28, 20), (35, 31)], '#e76f51', 2)  # two long tentacles
    for (x, y) in ((21, 9), (26, 12), (22, 15)): p.ell((x - 1, y - 1, x + 1, y + 1), '#e76f51')
    p.eye(20, 17); p.eye(27, 17)


DRAW = {n: globals()[n.replace('-', '_')] for n in ORDER}

if __name__ == '__main__':
    out = sys.argv[1]
    os.makedirs(out, exist_ok=True)
    for name in ORDER:
        p = Pic()
        DRAW[name](p)
        p.im.save(os.path.join(out, f'sea-{name}.png'))
        print(f'sea-{name}: {NAMES[name]}, {len(set(p.im.get_flattened_data()))} colours')

"""Draws the Sea Life theme's levels (LevelSources/sea-life), one pixel per cube.

Twelve sea creatures under water, each on a 48 x 36 board of sea over a sandy floor with a few bubbles: starfish,
jellyfish, crab, seahorse, pufferfish, octopus, dolphin, whale, shark, stingray, lobster and squid, from the plainest
to the busiest. Drawn from simple shapes only (no outside artwork).

Twelve more were added later (Sea Urchin, Sea Slug, Clam, Manatee, Walrus, Sea Turtle, Anglerfish, Swordfish, Sea Otter,
Sea Anemone, Hermit Crab and Moray Eel), placed among the first ones by difficulty, so that the theme is 24.

    python3 Tools/level-art/draw_sea_life.py LevelSources/sea-life

The pictures are drawn 48 x 36; those whose top row and bottom row are each one colour were then made 48 x 48
by Tools/level-art/pad_to_48x48.py (six rows more above and below): run it again after drawing them.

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


# The creatures added later.

def urchin(p):
    for k in range(18):                                                # spines
        a = math.radians(180 + k * 10.6)
        p.line([(23.5, 25), (23.5 + 16 * math.cos(a), 25 + 15 * math.sin(a))], '#7b4fa8', 1)
    p.ell((13, 16, 34, 34), '#4a2c6a')
    p.ell((17, 19, 23, 23), '#7b4fa8')                                 # a shine


def clam(p):
    p.d.pieslice((8, 6, 40, 38), 200, 340, fill=rgb('#d9a6c7'))        # the upper shell, open
    p.d.pieslice((8, 14, 40, 46), 180, 360, fill=rgb('#b07a9c'))       # the lower shell
    for x in (14, 19, 24, 29, 34): p.line([(24, 30), (x, 17)], '#b07a9c')  # ribs
    p.ell((20, 24, 27, 30), WHT)                                       # the pearl
    p.rect((8, 30, 40, 31), '#8a5a7c')


def manatee(p):
    p.ell((6, 10, 38, 28), '#8e8e8e')                                  # body
    p.ell((30, 11, 44, 24), '#8e8e8e')                                 # head
    p.ell((38, 16, 46, 24), '#6e6e6e')                                 # snout
    p.ell((-2, 12, 10, 26), '#6e6e6e')                                 # round paddle tail
    p.poly([(28, 24), (25, 31), (32, 25)], '#6e6e6e')                  # flipper
    for (x, y) in ((42, 19), (44, 21)): p.rect((x, y, x, y), INK)      # whiskers
    p.eye(37, 15)


def slug(p):
    p.ell((6, 18, 42, 30), '#7e3ff2')                                  # body
    p.rect((6, 26, 42, 30), SEA); p.ell((4, 24, 44, 31), '#ffe066')    # its yellow frill
    p.ell((6, 18, 42, 29), '#7e3ff2')
    for x in range(10, 38, 4): p.ell((x, 13, x + 3, 20), '#ff9f1c')    # gills along its back
    p.line([(37, 19), (40, 12)], '#ff9f1c', 2); p.line([(40, 20), (44, 13)], '#ff9f1c', 2)  # horns


def otter(p):
    p.rect((0, 0, W - 1, 4), BUBBLE)                                   # the surface
    p.ell((6, 4, 38, 14), '#7b4a2a')                                   # floating on its back
    p.ell((14, 6, 30, 12), '#d9b38c')                                  # pale belly
    p.ell((34, 1, 45, 11), '#d9b38c')                                  # head
    p.ell((42, 5, 44, 7), INK)                                         # nose
    p.eye(38, 5)
    p.ell((22, 2, 27, 7), '#e2725b')                                   # a shell on its belly
    p.poly([(6, 9), (0, 6), (0, 13)], '#7b4a2a')                       # tail
    p.ell((14, 12, 18, 17), '#5a341c'); p.ell((26, 12, 30, 17), '#5a341c')  # paws under water


def walrus(p):
    p.ell((4, 12, 34, 32), '#b07a62')                                  # body on the sand
    p.ell((24, 6, 42, 24), '#b07a62')                                  # head
    p.ell((30, 15, 44, 23), '#d9a48c')                                 # muzzle
    p.rect((33, 22, 34, 31), WHT); p.rect((39, 22, 40, 31), WHT)       # tusks
    for y in (17, 19): p.line([(36, y), (44, y + 1)], '#8a5a45')       # whiskers
    p.poly([(14, 28), (8, 33), (20, 33)], '#8a5a45')                   # flipper
    p.eye(31, 12)


def turtle(p):
    p.ell((9, 7, 21, 16), '#9ccc65'); p.ell((9, 22, 21, 31), '#9ccc65')    # back flippers
    p.ell((25, 2, 41, 12), '#9ccc65'); p.ell((25, 23, 41, 33), '#9ccc65')  # front flippers
    p.ell((37, 13, 46, 21), '#9ccc65')                                 # head
    p.ell((8, 9, 40, 27), '#2e7d32')                                   # shell
    for (x, y) in ((16, 13), (24, 12), (32, 13), (16, 19), (24, 20), (32, 19)):
        p.ell((x - 3, y - 2, x + 3, y + 2), '#81c784')                 # its plates
    p.eye(42, 16)


def swordfish(p):
    p.line([(36, 17), (47, 15)], '#5c6b7a', 2)                         # the sword
    p.ell((8, 12, 38, 23), '#1f4e79')                                  # body
    p.ell((14, 18, 36, 23), '#9fb3c8')                                 # belly
    p.poly([(16, 13), (19, 3), (25, 13)], '#3b6fa0')                   # dorsal sail
    p.poly([(9, 17), (1, 8), (4, 17), (1, 27)], '#3b6fa0')             # tail
    p.poly([(26, 21), (23, 27), (30, 22)], '#3b6fa0')                  # fin
    p.eye(33, 16)


def anemone(p):
    p.ell((8, 26, 40, 36), '#7d7d8c')                                  # its rock
    p.rect((17, 16, 30, 28), '#e85d75')                                # column
    for k in range(9):                                                 # tentacles
        x = 13 + k * 2.6
        p.line([(23.5, 17), (x, 5 + abs(k - 4))], '#ff9eb0', 2)
    p.ell((33, 9, 44, 15), '#ff8c1a')                                  # a clownfish at home
    p.rect((36, 9, 37, 15), WHT); p.rect((40, 9, 41, 15), WHT)
    p.poly([(44, 12), (47, 9), (47, 15)], '#ff8c1a')
    p.eye(35, 11)


def hermit_crab(p):
    p.ell((16, 10, 40, 32), '#e0b07a')                                 # the borrowed shell
    p.d.arc((21, 14, 35, 28), 0, 300, fill=rgb('#b5804a'), width=2)    # its spiral
    p.d.arc((25, 18, 31, 24), 60, 360, fill=rgb('#b5804a'), width=2)
    p.ell((8, 22, 20, 31), '#e8424f')                                  # the crab peeping out
    p.ell((3, 19, 10, 26), '#e8424f')                                  # big claw
    for x in (11, 15, 19): p.line([(x, 29), (x - 2, 33)], '#e8424f', 2)  # legs
    p.line([(13, 22), (12, 17)], '#b0263a'); p.line([(17, 22), (17, 17)], '#b0263a')
    p.eye(12, 16); p.eye(17, 16)


def moray_eel(p):
    p.ell((-6, 6, 22, 34), '#5d5d6e'); p.ell((0, 12, 12, 28), INK)    # the rock and its cave
    p.line([(8, 22), (16, 16), (24, 22), (32, 15)], '#6b8e23', 6)      # the eel's long body
    p.ell((30, 9, 44, 20), '#6b8e23')                                  # head
    p.poly([(36, 16), (46, 15), (44, 20), (36, 19)], '#c9a227')        # open mouth
    p.rect((38, 16, 44, 17), INK)
    for (x, y) in ((14, 18), (20, 19), (26, 18), (33, 13)): p.rect((x, y, x + 1, y + 1), '#3d5214')  # spots
    p.eye(36, 12)


def anglerfish(p):
    p.ell((6, 10, 36, 32), '#46345c')                                  # round dark body
    p.poly([(7, 20), (0, 13), (0, 28)], '#46345c')                     # tail
    p.poly([(22, 22), (38, 18), (38, 30), (22, 29)], '#1d2333')        # the huge mouth
    for x in range(24, 38, 3):                                          # teeth
        p.poly([(x, 19), (x + 2, 19), (x + 1, 23)], WHT); p.poly([(x, 29), (x + 2, 29), (x + 1, 25)], WHT)
    p.line([(26, 11), (32, 2), (40, 6)], '#8e7aa8', 1)                 # the rod
    p.ell((38, 5, 43, 10), '#fff176')                                  # its glowing lure
    p.ell((14, 13, 18, 17), '#fff176'); p.rect((16, 15, 16, 15), INK)  # eye


ORDER += ['turtle', 'urchin', 'otter', 'walrus', 'manatee', 'anemone', 'clam', 'swordfish', 'moray-eel',
          'hermit-crab', 'anglerfish', 'slug']
NAMES.update({'turtle': 'Sea Turtle', 'urchin': 'Sea Urchin', 'otter': 'Sea Otter', 'walrus': 'Walrus',
              'manatee': 'Manatee', 'anemone': 'Sea Anemone', 'clam': 'Clam', 'swordfish': 'Swordfish',
              'moray-eel': 'Moray Eel', 'hermit-crab': 'Hermit Crab', 'anglerfish': 'Anglerfish', 'slug': 'Sea Slug'})
DRAW.update({n: globals()[n.replace('-', '_')] for n in ORDER[12:]})


if __name__ == '__main__':
    out = sys.argv[1]
    os.makedirs(out, exist_ok=True)
    for name in ORDER:
        p = Pic()
        DRAW[name](p)
        p.im.save(os.path.join(out, f'sea-{name}.png'))
        print(f'sea-{name}: {NAMES[name]}, {len(set(p.im.get_flattened_data()))} colours')

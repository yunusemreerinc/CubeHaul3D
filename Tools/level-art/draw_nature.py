"""Draws the Nature theme's added levels (LevelSources/nature), one pixel per cube.

Fifteen sights of nature, each on a 44 x 36 board under a pale sky: waterfall, acorn, pinecone, iceberg, geyser, oasis,
canyon, cave, glacier, hot spring, tree stump, geode, pebbles, honeycomb and cocoon. The theme's first nine (Leaf,
Tulip, Mushroom, Cactus, Pine Tree, Rainbow, Sunset, Ringed Planet and Sunflower: cube-hunt's and the starter pack's)
are unchanged; the theme places every level by its measured difficulty. None of them is a level of another theme (the
emojis' volcano, mountains, desert, island and nest, the Sky, Weather and Plants themes). Drawn from simple shapes only
(no outside artwork).

Colours too close together merge into one when a picture is made into a level, so the script stops if any two colours
of a picture are nearer than MIN_DISTANCE (RGB).

    python3 Tools/level-art/draw_nature.py LevelSources/nature

Needs Pillow.
"""
import itertools, math, os, sys
from PIL import Image, ImageDraw

W, H = 44, 36
MIN_DISTANCE = 40
SKY, GRASS = '#cdeefd', '#6cbf4a'
INK, WHT, ROCK, DROCK, WATER, ICE = '#2b2340', '#ffffff', '#8a929c', '#5d636b', '#3a8fd6', '#9fd3ee'
SAND, BROWN, TAN, DGRN, YEL, ORA = '#f2d28b', '#7a4a21', '#d9a066', '#2e7d4f', '#ffd23f', '#ff8c1a'
RED, PURP, LPURP, GOLD, DGOLD, RUST = '#e8424f', '#7b2cbf', '#c77dff', '#f4a300', '#a86a00', '#c4501f'
ORDER = ['waterfall', 'acorn', 'pinecone', 'iceberg', 'geyser', 'oasis', 'canyon', 'cave', 'glacier', 'hot-spring',
         'tree-stump', 'geode', 'pebbles', 'honeycomb', 'cocoon']
NAMES = {s: ' '.join(w.capitalize() for w in s.split('-')) for s in ORDER}


def rgb(h): return tuple(int(h[i:i + 2], 16) for i in (1, 3, 5)) + (255,)


class Pic:
    def __init__(self, ground=GRASS, top=31):
        self.im = Image.new('RGBA', (W, H), rgb(SKY))
        self.d = ImageDraw.Draw(self.im)
        if ground: self.rect((0, top, W - 1, H - 1), ground)
    def ell(self, box, c): self.d.ellipse(box, fill=rgb(c))
    def rect(self, box, c): self.d.rectangle(box, fill=rgb(c))
    def poly(self, pts, c): self.d.polygon(pts, fill=rgb(c))
    def line(self, pts, c, w=1): self.d.line(pts, fill=rgb(c), width=w)
    def arc(self, box, a, b, c, w=1): self.d.arc(box, a, b, fill=rgb(c), width=w)
    def chord(self, box, a, b, c): self.d.chord(box, a, b, fill=rgb(c))
    def dot(self, x, y, c): self.d.point((x, y), fill=rgb(c))
    def circle(self, x, y, r, c): self.ell((x - r, y - r, x + r, y + r), c)


def waterfall(p):
    p.poly([(0, 4), (16, 6), (17, 31), (0, 31)], ROCK); p.poly([(27, 6), (43, 3), (43, 31), (26, 31)], ROCK)  # cliffs
    p.rect((16, 6, 27, 27), WATER)                                       # the falling water
    for x in (18, 21, 24): p.line([(x, 7), (x, 26)], WHT)
    p.ell((8, 25, 36, 33), WATER)                                        # the pool
    for (x, y) in ((14, 26), (20, 25), (26, 26), (30, 27)): p.circle(x, y, 1, WHT)  # spray
    for (x, y) in ((4, 9), (37, 8), (6, 18)): p.line([(x, y), (x + 4, y + 1)], DROCK)


def acorn(p):
    p.poly([(28, 6), (40, 2), (42, 10), (34, 12)], GRASS); p.line([(30, 8), (41, 4)], DGRN)  # an oak leaf
    p.ell((12, 12, 32, 34), TAN)                                         # the nut
    p.poly([(20, 33), (22, 36), (24, 33)], TAN)
    p.ell((14, 16, 18, 24), SAND)                                        # shine
    p.chord((9, 4, 35, 22), 180, 360, BROWN); p.rect((9, 12, 35, 15), BROWN)  # the scaly cap
    for x in range(12, 34, 4): p.line([(x, 8), (x + 3, 14)], '#4a2a10')
    p.rect((21, 1, 23, 5), BROWN)                                        # the stalk


def pinecone(p):
    p.rect((21, 0, 23, 5), BROWN)                                        # the stalk
    p.poly([(22, 3), (34, 12), (33, 22), (22, 33), (11, 22), (10, 12)], BROWN)  # the cone
    for k, y in enumerate(range(6, 31, 4)):                              # rows of woody scales
        for x in range(10 + (2 if k % 2 else 0), 35, 4):
            if abs(x - 22) * 3 > 37 - abs(y - 16) * 2: continue
            p.poly([(x - 2, y), (x + 2, y), (x, y + 3)], TAN)
            p.dot(x, y + 2, '#4a2a10')
    for (x, y) in ((4, 30), (8, 29), (34, 30), (39, 29)): p.line([(x, y), (x + 4, y - 3)], DGRN)  # fallen needles


def iceberg(p):
    p.rect((0, 16, W - 1, H - 1), WATER)                                 # the sea
    p.poly([(8, 16), (14, 6), (20, 9), (26, 2), (34, 10), (38, 16)], WHT)  # the iceberg above water
    p.poly([(26, 2), (34, 10), (38, 16), (30, 16)], ICE)                 # its shaded side
    p.poly([(6, 17), (40, 17), (36, 30), (12, 34), (4, 26)], '#6fb3e0')  # most of it below
    for x in range(0, W, 8): p.line([(x, 16), (x + 4, 16)], WHT)
    p.circle(40, 5, 3, YEL)


def geyser(p):
    p.rect((0, 27, W - 1, 31), TAN)                                      # bare ground
    p.ell((14, 25, 30, 31), DROCK)                                       # the vent
    p.poly([(19, 27), (16, 6), (22, 1), (28, 6), (25, 27)], WHT)         # the shooting plume
    for (x, y, r) in ((14, 8, 4), (30, 7, 4), (22, 2, 3), (12, 14, 3), (32, 13, 3)): p.circle(x, y, r, WHT)  # steam
    for (x, y) in ((19, 12), (24, 18), (21, 22), (26, 10)): p.line([(x, y), (x, y + 3)], ICE)  # water inside it
    for (x, y) in ((6, 28), (36, 29), (40, 27)): p.ell((x - 2, y - 1, x + 2, y + 1), ROCK)


def oasis(p):
    p.rect((0, 22, W - 1, H - 1), SAND)                                  # the desert
    p.chord((-10, 14, 20, 34), 180, 360, SAND); p.chord((26, 12, 54, 34), 180, 360, SAND)  # dunes
    p.ell((10, 25, 34, 32), WATER)                                       # the pool
    p.line([(16, 27), (20, 27)], WHT)
    for (x, h, lean) in ((12, 8, -2), (30, 6, 2)):                       # palm trees
        p.line([(x, 26), (x + lean, h)], BROWN, 2)
        for (dx, dy) in ((-7, 3), (7, 3), (-5, -2), (5, -2), (0, -4)):
            p.line([(x + lean, h), (x + lean + dx, h + dy)], GRASS, 2)
    p.circle(38, 5, 3, ORA)                                              # the hot sun


def canyon(p):
    p.poly([(0, 6), (12, 8), (16, 31), (0, 31)], RUST); p.poly([(30, 31), (32, 9), (43, 5), (43, 31)], RUST)  # red walls
    for y in (12, 18, 24): p.line([(0, y), (13 + (y - 12) // 6, y)], ORA); p.line([(31, y), (43, y)], ORA)  # their layers
    p.poly([(12, 8), (20, 18), (16, 31)], '#8f3a17'); p.poly([(32, 9), (25, 20), (30, 31)], '#8f3a17')  # shadows
    p.poly([(16, 31), (21, 22), (25, 22), (30, 31)], WATER)              # the river far below
    p.circle(22, 4, 2, YEL)


def cave(p):
    p.chord((-4, 4, 48, 56), 180, 360, ROCK)                             # a rocky hill
    p.chord((12, 14, 32, 46), 180, 360, INK)                             # the dark mouth of the cave
    for x in (15, 19, 24, 28): p.poly([(x, 16), (x + 2, 16), (x + 1, 20 + (x % 3))], ROCK)  # stalactites
    for (x, y) in ((6, 14), (36, 12), (10, 22), (38, 22)): p.line([(x, y), (x + 3, y + 1)], DROCK)
    p.ell((-2, 27, 10, 33), GRASS); p.ell((34, 27, 46, 33), GRASS)


def glacier(p):
    p.poly([(0, 18), (10, 4), (18, 14), (26, 2), (36, 12), (43, 8), (43, 22), (0, 22)], DROCK)  # mountains
    p.poly([(7, 8), (10, 4), (13, 8)], WHT); p.poly([(23, 6), (26, 2), (29, 6)], WHT)  # snowy peaks
    p.poly([(14, 12), (26, 8), (34, 12), (30, 26), (16, 26)], WHT)       # the river of ice
    for x in (19, 24, 29): p.line([(x, 12), (x - 1, 25)], ICE)           # its cracks
    p.rect((0, 26, W - 1, H - 1), WATER)                                 # meltwater below
    p.poly([(16, 26), (30, 26), (28, 30), (18, 30)], WHT)                # a broken edge
    p.rect((20, 31, 22, 32), ICE)


def hot_spring(p):
    p.rect((0, 22, W - 1, 31), GRASS)
    p.ell((6, 20, 38, 32), ROCK)                                         # a ring of stones
    p.ell((9, 22, 35, 30), '#4fd1c5')                                    # the warm turquoise pool
    for (x, y) in ((8, 23), (14, 29), (24, 30), (33, 27), (36, 23)): p.circle(x, y, 1, DROCK)
    for (x, y, r) in ((14, 16, 3), (22, 12, 4), (30, 16, 3), (18, 7, 3), (27, 6, 3)): p.circle(x, y, r, WHT)  # rising steam
    p.poly([(36, 20), (40, 10), (44, 20)], DGRN)


def tree_stump(p):
    p.poly([(10, 30), (12, 14), (32, 14), (34, 30)], BROWN)              # the stump
    p.poly([(6, 31), (12, 26), (12, 31)], BROWN); p.poly([(38, 31), (32, 26), (32, 31)], BROWN)  # roots
    p.ell((11, 9, 33, 19), TAN)                                          # the cut top
    for r in (3, 6, 9): p.arc((22 - r, 14 - r // 2, 22 + r, 14 + r // 2), 0, 360, BROWN)  # growth rings
    for x in (16, 22, 28): p.line([(x, 19), (x, 29)], '#4a2a10')         # bark
    p.chord((34, 22, 42, 30), 180, 360, RED); p.rect((37, 26, 38, 30), WHT)  # a mushroom
    p.dot(36, 24, WHT); p.dot(40, 25, WHT)


def geode(p):
    for (cx, flip) in ((12, -1), (32, 1)):                               # a rock split in two
        p.ell((cx - 10, 8, cx + 10, 30), ROCK)
        p.ell((cx - 8, 10, cx + 8, 28), WHT)                             # the pale rim
        p.ell((cx - 6, 12, cx + 6, 26), PURP)                            # amethyst inside
        for (dx, dy) in ((-3, -4), (2, -3), (-1, 1), (3, 3), (-3, 4), (1, 6), (4, -1)):
            p.poly([(cx + dx, 19 + dy - 2), (cx + dx + 1, 19 + dy), (cx + dx, 19 + dy + 2), (cx + dx - 1, 19 + dy)], LPURP)  # crystals
    p.rect((0, 30, W - 1, 31), SAND)


def pebbles(p):
    p.rect((0, 25, W - 1, 31), SAND)                                     # a pebble beach
    p.rect((0, 20, W - 1, 24), WATER); p.line([(4, 21), (10, 21)], WHT); p.line([(30, 22), (37, 22)], WHT)
    for (y, rx, c) in ((27, 11, DROCK), (21, 9, ROCK), (16, 7, TAN), (11, 6, DROCK), (7, 4, ROCK), (3, 2, TAN)):
        p.ell((22 - rx, y - 3, 22 + rx, y + 3), c)                       # a balanced stack of stones
    for (x, y, c) in ((5, 29, ROCK), (38, 28, TAN), (34, 30, DROCK), (9, 27, TAN)): p.ell((x - 2, y - 1, x + 2, y + 1), c)


def honeycomb(p):
    p.line([(0, 2), (43, 2)], BROWN, 2)                                  # a branch it hangs from
    for row in range(5):                                                 # six-sided wax cells
        for col in range(6):
            cx, cy = 9 + 6 * col + (3 if row % 2 else 0), 7 + 5 * row
            if cx > 40: continue
            pts = [(cx - 3, cy), (cx - 1, cy - 3), (cx + 2, cy - 3), (cx + 3, cy), (cx + 2, cy + 3), (cx - 1, cy + 3)]
            p.poly(pts, DGOLD); p.ell((cx - 2, cy - 2, cx + 2, cy + 2), GOLD if (row + col) % 3 else YEL)
    p.ell((32, 26, 40, 32), YEL)                                         # a bee
    for x in (34, 37): p.line([(x, 26), (x, 32)], INK)
    p.ell((32, 22, 37, 27), WHT); p.dot(40, 29, INK)
    for (x, y) in ((14, 31), (18, 34)): p.ell((x - 1, y - 2, x + 1, y + 1), GOLD)  # dripping honey


def cocoon(p):
    p.line([(0, 4), (43, 7)], BROWN, 2)                                  # a twig
    p.ell((26, 0, 34, 6), GRASS)                                         # a leaf on it
    p.line([(14, 6), (14, 9)], WHT)
    p.ell((9, 9, 19, 30), TAN)                                           # the hanging cocoon
    for y in (13, 17, 21, 25): p.line([(10, y), (18, y + 1)], BROWN)     # its silk wrapping
    for (x0, s) in ((26, 1),):                                           # a butterfly just out
        p.poly([(31, 18), (24, 10), (23, 20)], ORA); p.poly([(33, 18), (40, 10), (41, 20)], ORA)
        p.poly([(31, 19), (25, 27), (30, 26)], ORA); p.poly([(33, 19), (39, 27), (34, 26)], ORA)
        p.rect((31, 14, 32, 25), INK)
        p.dot(26, 13, INK); p.dot(38, 13, INK); p.dot(25, 18, WHT); p.dot(39, 18, WHT)


DRAW = {s: globals()[s.replace('-', '_')] for s in ORDER}


if __name__ == '__main__':
    out = sys.argv[1]
    os.makedirs(out, exist_ok=True)
    for slug in ORDER:
        p = Pic(); DRAW[slug](p); im = p.im
        cols = sorted({c[:3] for c in im.get_flattened_data()})
        near = min(((math.dist(a, b), a, b) for a, b in itertools.combinations(cols, 2)), default=(999, None, None))
        if near[0] < MIN_DISTANCE: sys.exit(f'{slug}: colours {near[1]} and {near[2]} are only {near[0]:.0f} apart')
        im.convert('RGB').save(os.path.join(out, f'nature-{slug}.png'))
        print(f'nature-{slug}: {NAMES[slug]}, {len(cols)} colours, nearest pair {near[0]:.0f}')

"""Draws the Plants theme's levels (LevelSources/plants), one pixel per cube.

Twenty-four plants, each on a 48 x 36 board over a warm cream background with brown earth below: fern, moss, ivy,
bamboo, aloe vera, succulent, monstera, snake plant, bonsai, Venus flytrap, pitcher plant, basil, wheat, cattail, kelp,
oak tree, weeping willow, baobab, jade plant, spider plant, cotton plant, papyrus, rosemary and tumbleweed. None of
them is a level of another theme (the emojis' cactus, potted plant, seedling, herb, shamrock, four leaf clover, palm,
pine and other trees, leaves and mushrooms, and the Flowers theme). Drawn from simple shapes only (no outside artwork);
the levels are played by measured difficulty, not in the order above.

Colours too close together merge into one when a picture is made into a level, so the script stops if any two colours
of a picture are nearer than MIN_DISTANCE (RGB).

    python3 Tools/level-art/draw_plants.py LevelSources/plants

The pictures are drawn 48 x 36; those whose top row and bottom row are each one colour were then made 48 x 48
by Tools/level-art/pad_to_48x48.py (six rows more above and below): run it again after drawing them.

Needs Pillow.
"""
import itertools, math, os, random, sys
from PIL import Image, ImageDraw

W, H = 48, 36
MIN_DISTANCE = 40
BG, EARTH = '#f3e6cf', '#8c6a48'
GRN, DGRN, LGRN, OLIVE, TEAL, YGRN = '#2e9e4f', '#1d5e34', '#8fd16a', '#7a8f3a', '#2a9d8f', '#c5e063'
TERRA, WHT, BLU, BROWN, WOOD, GREY = '#d0643a', '#ffffff', '#2f6fe0', '#5a3418', '#c08a52', '#8a929c'
INK, RED, YEL, PINK, SKY, SEA, ORG = '#24262e', '#e63946', '#ffd23f', '#ff8fb8', '#7fb8f0', '#2a6fb0', '#ff8c2b'
ORDER = ['fern', 'moss', 'ivy', 'bamboo', 'aloe-vera', 'succulent', 'monstera', 'snake-plant', 'bonsai',
         'venus-flytrap', 'pitcher-plant', 'basil', 'wheat', 'cattail', 'kelp', 'oak-tree', 'weeping-willow', 'baobab',
         'jade-plant', 'spider-plant', 'cotton-plant', 'papyrus', 'rosemary', 'tumbleweed']
SPELLING = {'venus-flytrap': 'Venus Flytrap'}
NAMES = {s: SPELLING.get(s, ' '.join(w.capitalize() for w in s.split('-'))) for s in ORDER}


def rgb(h): return tuple(int(h[i:i + 2], 16) for i in (1, 3, 5)) + (255,)


class Pic:
    def __init__(self, top=31):
        self.im = Image.new('RGBA', (W, H), rgb(BG))
        self.d = ImageDraw.Draw(self.im)
        self.rect((0, top, W - 1, H - 1), EARTH)
    def ell(self, box, c): self.d.ellipse(box, fill=rgb(c))
    def rect(self, box, c): self.d.rectangle(box, fill=rgb(c))
    def poly(self, pts, c): self.d.polygon(pts, fill=rgb(c))
    def line(self, pts, c, w=1): self.d.line(pts, fill=rgb(c), width=w)
    def arc(self, box, a, b, c, w=1): self.d.arc(box, a, b, fill=rgb(c), width=w)
    def chord(self, box, a, b, c): self.d.chord(box, a, b, fill=rgb(c))
    def dot(self, x, y, c): self.d.point((x, y), fill=rgb(c))
    def circle(self, x, y, r, c): self.ell((x - r, y - r, x + r, y + r), c)
    def pot(self, x0, x1, top, c, rim=None):
        self.poly([(x0, top), (x1, top), (x1 - 3, 34), (x0 + 3, 34)], c)
        self.rect((x0 - 1, top - 2, x1 + 1, top), rim or c)


def curve(x0, y0, x1, y1, bend, n=12):
    """Points along a gentle bow from (x0, y0) to (x1, y1)."""
    mx, my = (x0 + x1) / 2 - bend * (y1 - y0) / 20, (y0 + y1) / 2 + bend * (x1 - x0) / 20
    return [((1 - t) ** 2 * x0 + 2 * (1 - t) * t * mx + t * t * x1, (1 - t) ** 2 * y0 + 2 * (1 - t) * t * my + t * t * y1)
            for t in (k / n for k in range(n + 1))]


def fern(p):
    for (x1, y1, b) in ((4, 8, 3), (14, 2, 2), (24, 0, 0), (34, 2, -2), (44, 8, -3), (8, 18, 2), (40, 18, -2)):
        pts = curve(24, 31, x1, y1, b)                                     # a frond
        p.line(pts, DGRN)
        for k, (x, y) in enumerate(pts[2:-1]):                             # its leaflets, smaller towards the tip
            s = max(1, 4 - k // 3)
            p.line([(x, y), (x - s, y - 1)], GRN); p.line([(x, y), (x + s, y - 1)], GRN)
    p.arc((21, 26, 27, 32), 180, 450, LGRN)                                # a curled fiddlehead


def moss(p):
    p.chord((4, 10, 44, 50), 180, 360, GREY)                               # a rock
    for (x, y, r) in ((10, 22, 5), (18, 17, 6), (28, 16, 6), (37, 20, 5), (24, 21, 5), (14, 26, 4), (34, 26, 4)):
        p.circle(x, y, r, GRN)                                             # a cushion of moss over it
    for (x, y) in ((12, 20), (20, 15), (30, 14), (36, 18), (26, 19), (16, 24)): p.dot(x, y, LGRN)
    for (x, h) in ((16, 6), (22, 4), (30, 5), (34, 8)):                    # spore stalks
        p.line([(x, 14), (x, h)], WOOD); p.rect((x, h - 1, x + 1, h), BROWN)


def ivy(p):
    for y in range(0, 30, 5):                                              # a brick wall
        for x in range(-6 if (y // 5) % 2 else -2, 48, 8): p.rect((x, y, x + 6, y + 3), TERRA)
    p.line([(4, 31), (10, 20), (18, 12), (28, 8), (40, 2)], BROWN)         # the climbing vine
    p.line([(18, 12), (16, 2)], BROWN); p.line([(28, 8), (36, 18), (44, 22)], BROWN)
    for (x, y, c) in ((8, 23, GRN), (12, 16, DGRN), (20, 10, GRN), (16, 4, DGRN), (26, 6, GRN), (34, 4, DGRN),
                      (40, 2, GRN), (34, 15, GRN), (40, 20, DGRN), (45, 24, GRN), (5, 28, DGRN)):  # three-pointed leaves
        p.poly([(x, y - 3), (x + 1, y - 1), (x + 3, y - 1), (x + 2, y + 1), (x, y + 3), (x - 2, y + 1), (x - 3, y - 1), (x - 1, y - 1)], c)


def bamboo(p):
    for (x, h, c) in ((8, 2, GRN), (17, 6, LGRN), (27, 0, GRN), (37, 4, LGRN)):  # canes
        p.rect((x, h, x + 3, 31), c)
        for y in range(h + 5, 31, 6): p.rect((x - 1, y, x + 4, y), DGRN)   # their nodes
    for (x, y, d) in ((11, 8, 1), (7, 14, -1), (20, 12, 1), (30, 6, 1), (26, 18, -1), (40, 10, 1), (36, 22, -1)):
        p.poly([(x, y), (x + 7 * d, y - 3), (x + 9 * d, y - 2), (x + 2 * d, y + 1)], DGRN)  # narrow leaves


def aloe_vera(p):
    p.pot(14, 34, 24, TERRA)                                               # a clay pot
    for (x1, y1) in ((4, 8), (10, 2), (18, 0), (28, 0), (36, 2), (44, 8), (24, 4)):  # thick pointed leaves
        p.poly([(22, 23), (x1, y1), (26, 23)], TEAL)
    for (x, y) in ((12, 12), (19, 8), (29, 9), (36, 12), (24, 14), (15, 6), (33, 6)): p.dot(x, y, WHT)  # pale speckles


def succulent(p):
    p.pot(12, 36, 24, WHT)                                                 # a white pot
    for (r, n, c) in ((15, 7, TEAL), (11, 6, LGRN), (7, 5, TEAL), (4, 3, LGRN)):  # the rosette, layer on layer
        for k in range(n):
            a = math.pi * (1.08 + 0.84 * k / (n - 1))
            tx, ty = 24 + r * math.cos(a), 22 + r * 0.8 * math.sin(a)
            nx, ny = -math.sin(a) * 2.5, math.cos(a) * 2.5
            mx, my = 24 + r * 0.55 * math.cos(a), 22 + r * 0.45 * math.sin(a)
            p.poly([(24, 22), (mx + nx, my + ny), (tx, ty), (mx - nx, my - ny)], c)
            p.dot(round(tx), round(ty), PINK)                              # blushed tips


def monstera(p):
    p.pot(16, 32, 25, BLU)                                                 # a blue pot
    for (x, y, r, sx) in ((12, 10, 9, 1), (32, 8, 10, -1), (24, 18, 6, 1)):  # big split leaves
        p.line([(24, 25), (x, y + r // 2)], GRN, 2)
        p.circle(x, y, r, DGRN)
        for k in range(3):                                                 # the splits and holes
            yy = y - r // 2 + k * r // 2
            p.line([(x + sx * (r // 2 - 1), yy), (x + sx * r, yy - 1)], BG)
            p.line([(x - sx * (r // 2 - 1), yy), (x - sx * r, yy - 1)], BG)
        p.line([(x, y - r + 1), (x, y + r - 1)], GRN)                      # the midrib


def snake_plant(p):
    p.pot(12, 36, 24, YEL)                                                 # a yellow pot
    for (x, h, w) in ((14, 4, 3), (19, 0, 4), (25, 2, 4), (31, 6, 3), (35, 10, 3), (10, 12, 3)):  # upright blades
        p.poly([(x, 24), (x + w // 2, h), (x + w, 24)], DGRN)
        p.line([(x, 24), (x + w // 2, h)], YGRN)                           # the yellow edges
        for y in range(h + 4, 24, 4): p.dot(x + w // 2, y, GRN)            # banding


def bonsai(p):
    p.rect((8, 27, 40, 31), BLU); p.rect((10, 31, 13, 32), BLU); p.rect((35, 31, 38, 32), BLU)  # a shallow tray
    p.ell((10, 25, 38, 29), LGRN)                                          # moss on top
    p.line([(24, 27), (20, 20), (26, 14), (20, 8)], BROWN, 3)              # a twisting trunk
    p.line([(26, 14), (36, 10)], BROWN, 2); p.line([(21, 19), (10, 16)], BROWN, 2)
    for (x, y, rx) in ((20, 5, 8), (38, 8, 7), (9, 13, 6), (28, 11, 5)):   # foliage pads
        p.ell((x - rx, y - 3, x + rx, y + 3), DGRN); p.ell((x - rx + 2, y - 3, x + rx - 2, y), GRN)


def venus_flytrap(p):
    p.pot(14, 34, 26, TERRA)
    for (x, y, a) in ((12, 10, -0.6), (24, 4, 0.0), (36, 12, 0.6)):        # three snapping traps
        p.line([(24, 26), (x, y + 6)], GRN, 2)
        p.chord((x - 6, y - 4, x + 6, y + 4), 180, 360, GRN); p.chord((x - 6, y, x + 6, y + 8), 0, 180, GRN)
        p.ell((x - 4, y - 1, x + 4, y + 5), RED)                           # the red inside
        for k in range(-5, 6, 2): p.dot(x + k, y - 3, LGRN); p.dot(x + k, y + 7, LGRN)  # the teeth
    p.circle(24, 6, 1, INK); p.dot(22, 5, WHT); p.dot(26, 5, WHT)          # a fly about to be caught


def pitcher_plant(p):
    for (x, h) in ((8, 10), (16, 4), (25, 2), (34, 6), (42, 12)):          # upright pitchers
        p.poly([(x - 1, 31), (x - 3, h + 4), (x + 3, h + 4), (x + 2, 31)], YGRN)
        for y in range(h + 6, 30, 3): p.line([(x - 2, y), (x + 2, y + 1)], RED)  # red veins
        p.ell((x - 4, h, x + 4, h + 5), RED)                               # the open mouth
        p.poly([(x - 1, h + 1), (x + 4, h - 4), (x + 5, h)], GRN)          # the lid
    for x in (4, 21, 30, 46): p.ell((x - 2, 27, x + 2, 31), GRN)


def basil(p):
    p.pot(14, 34, 24, TERRA)
    for k in range(5): p.line([(24, 24), (10 + 7 * k, 10)], DGRN)          # stems
    for (x, y, c) in ((10, 12, GRN), (16, 6, LGRN), (24, 4, GRN), (32, 6, LGRN), (38, 12, GRN), (14, 17, LGRN),
                      (24, 12, LGRN), (34, 17, GRN), (20, 19, GRN), (28, 19, LGRN)):  # round glossy leaves
        p.ell((x - 4, y - 3, x + 4, y + 3), c); p.line([(x - 3, y), (x + 3, y)], DGRN)


def wheat(p):
    for k, x in enumerate(range(3, 48, 5)):                                # a row of stalks
        h = 4 + (k * 7) % 5
        p.line([(x, 31), (x + 1, h + 8)], OLIVE)
        for j in range(5):                                                 # the ear of grain
            y = h + 2 * j
            p.ell((x - 2, y, x, y + 2), WOOD); p.ell((x + 1, y, x + 3, y + 2), YEL)
        p.line([(x, h), (x - 2, h - 4)], YEL); p.line([(x + 1, h), (x + 3, h - 4)], YEL)  # the whiskers


def cattail(p):
    p.rect((0, 24, 47, 30), SEA)                                           # the water's edge
    for (x, y) in ((30, 26), (6, 28)): p.line([(x, y), (x + 5, y)], SKY)
    for (x, d) in ((6, 1), (16, -1), (40, 1), (44, -1), (12, 1), (34, -1)):  # long leaves
        p.poly([(x, 31), (x + 3 * d, 6), (x + 1, 31)], GRN)
    for (x, h) in ((10, 4), (22, 2), (28, 8), (37, 5)):                    # the brown heads on their stalks
        p.line([(x, 31), (x, h)], OLIVE)
        p.ell((x - 2, h + 4, x + 2, h + 12), BROWN)


def kelp(p):
    p.rect((0, 6, 47, 30), SEA)                                            # the sea, below the sky
    for x in range(0, 48, 6): p.line([(x, 6), (x + 3, 7)], SKY)            # the surface
    for (x0, h) in ((8, 8), (20, 10), (34, 8), (42, 14)):                  # wavy kelp fronds
        for y in range(h, 31):
            x = x0 + round(2 * math.sin(y / 3 + x0))
            p.rect((x, y, x + 1, y), OLIVE)
            if y % 5 == 0: p.ell((x + 1, y - 1, x + 5, y + 1), YGRN)       # blades
            if y % 7 == 3: p.circle(x - 1, y, 1, YEL)                      # air bladders
    p.poly([(24, 18), (30, 15), (30, 21)], ORG); p.ell((28, 15, 34, 21), ORG); p.dot(32, 17, INK)  # a fish


def oak_tree(p):
    p.poly([(21, 31), (22, 16), (26, 16), (27, 31)], BROWN)                # the trunk
    p.line([(24, 18), (14, 12)], BROWN, 2); p.line([(24, 18), (34, 10)], BROWN, 2)
    for (x, y, r, c) in ((24, 9, 9, GRN), (12, 12, 8, GRN), (36, 12, 8, GRN), (18, 6, 5, DGRN), (30, 5, 5, DGRN),
                         (24, 13, 6, DGRN)):                               # the spreading crown
        p.circle(x, y, r, c)
    for (x, y) in ((12, 28), (34, 27), (40, 29)):                          # fallen acorns
        p.ell((x - 2, y - 2, x + 2, y + 3), WOOD); p.dot(x, y + 4, WOOD)   # the nut, pointed below
        p.rect((x - 2, y - 3, x + 2, y - 1), BROWN); p.dot(x, y - 4, BROWN)  # its cup and stalk


def weeping_willow(p):
    p.rect((26, 27, 47, 30), SEA)                                          # a pond beside it
    p.poly([(14, 31), (16, 12), (20, 12), (22, 31)], BROWN)                # the trunk
    p.chord((2, 0, 36, 22), 180, 360, GRN)                                 # the crown
    for k, x in enumerate(range(3, 36, 2)):                                # long hanging curtains
        top = 6 if 8 < x < 30 else 10
        p.line([(x, top), (x + (1 if k % 2 else 0), 20 + (k * 5) % 9)], LGRN if k % 2 else GRN)


def baobab(p):
    p.rect((0, 28, 47, 30), YGRN)                                          # dry savanna grass
    p.poly([(16, 31), (14, 20), (17, 10), (31, 10), (34, 20), (32, 31)], WOOD)  # the bottle-shaped trunk
    p.line([(20, 12), (20, 18)], BROWN); p.line([(28, 14), (28, 22)], BROWN)
    for (x1, y1) in ((10, 4), (18, 2), (28, 1), (38, 4), (24, 6)):         # stubby branches
        p.line([(24, 10), (x1, y1)], WOOD, 2); p.ell((x1 - 4, y1 - 2, x1 + 4, y1 + 2), GRN)
    p.circle(43, 6, 3, ORG)                                                # a low sun


def jade_plant(p):
    p.pot(14, 34, 26, WHT)
    p.line([(24, 26), (24, 16), (16, 10)], OLIVE, 2); p.line([(24, 18), (34, 8)], OLIVE, 2)  # thick stems
    p.line([(24, 22), (12, 20)], OLIVE)
    for (x, y) in ((14, 7), (18, 12), (12, 17), (30, 5), (36, 9), (30, 12), (24, 12), (36, 4), (9, 21), (20, 6)):
        p.ell((x - 3, y - 2, x + 3, y + 2), GRN)                           # fat round leaves
        p.dot(x - 3, y, RED); p.dot(x + 3, y, RED)                         # with red edges


def spider_plant(p):
    p.line([(24, 0), (14, 10)], INK); p.line([(24, 0), (34, 10)], INK)     # hanging cords
    for (x1, y1, b) in ((2, 24, 4), (8, 30, 3), (46, 24, -4), (40, 30, -3), (16, 30, 1), (32, 30, -1)):
        pts = curve(24, 10, x1, y1, b)                                     # long arching leaves
        p.line(pts, GRN, 3); p.line(pts[1:-1], WHT)                        # each with a pale stripe
    p.chord((12, 2, 36, 22), 0, 180, WOOD)                                 # a woven basket
    for y in (15, 18): p.line([(14, y), (34, y)], BROWN)
    for (x, y) in ((4, 18), (44, 18)):                                     # baby plants on runners
        for d in (-2, 0, 2): p.line([(x, y), (x + d, y - 3)], OLIVE)


def cotton_plant(p):
    p.line([(24, 31), (24, 6)], BROWN, 2)                                  # the woody stem
    for (y, d) in ((10, -1), (16, 1), (22, -1), (8, 1)): p.line([(24, y + 2), (24 + 10 * d, y)], BROWN)
    for (x, y) in ((24, 4), (14, 10), (34, 14), (14, 22), (34, 7)):        # fluffy open bolls
        p.poly([(x - 3, y + 3), (x, y + 1), (x + 3, y + 3), (x, y + 5)], BROWN)
        p.circle(x - 2, y, 2, WHT); p.circle(x + 2, y, 2, WHT); p.circle(x, y - 1, 2, WHT)
    for (x, y) in ((30, 22), (18, 16), (32, 28)): p.poly([(x - 4, y), (x, y - 3), (x + 4, y), (x, y + 3)], GRN)  # leaves


def papyrus(p):
    p.rect((0, 26, 47, 30), SEA)                                           # a river's edge
    p.line([(4, 28), (9, 28)], SKY); p.line([(36, 27), (41, 27)], SKY)
    for (x, h) in ((10, 8), (18, 4), (26, 10), (34, 6), (40, 12)):         # tall stalks
        p.line([(x, 31), (x, h)], GRN)
        for k in range(9):                                                 # a starburst of threads on top
            a = math.pi * (1.05 + 0.9 * k / 8)
            p.line([(x, h), (round(x + 6 * math.cos(a)), round(h + 5 * math.sin(a)))], LGRN)
        p.dot(x, h, DGRN)


def rosemary(p):
    p.pot(14, 34, 25, TERRA)
    for (x1, y1) in ((12, 4), (18, 1), (24, 0), (30, 2), (36, 5), (20, 8), (28, 8)):  # woody upright stems
        p.line([(24, 25), (x1, y1)], BROWN)
        for t in (0.2, 0.4, 0.6, 0.8):                                     # needle leaves along them
            x, y = round(24 + (x1 - 24) * t), round(25 + (y1 - 25) * t)
            p.line([(x - 2, y + 1), (x + 2, y - 1)], DGRN)
    for (x, y) in ((13, 6), (25, 2), (35, 7), (21, 10), (29, 10)): p.dot(x, y, SKY); p.dot(x + 1, y, BLU)  # tiny blue flowers


def tumbleweed(p):
    rnd = random.Random(7)
    for k in range(140):                                                   # a tangled ball of dry twigs
        a, r = rnd.uniform(0, 2 * math.pi), rnd.uniform(0, 11)
        x, y = 24 + r * math.cos(a), 19 + r * math.sin(a)
        b = rnd.uniform(0, 2 * math.pi); l = rnd.uniform(3, 7)
        x2, y2 = x + l * math.cos(b), y + l * math.sin(b)
        if math.dist((x2, y2), (24, 19)) <= 12: p.line([(x, y), (x2, y2)], WOOD if k % 3 else BROWN)
    for (x, y) in ((4, 14), (6, 20), (2, 25)): p.line([(x, y), (x + 6, y)], GREY)  # rolling in the wind
    for (x, y) in ((40, 30), (44, 29), (42, 31)): p.dot(x, y, WOOD)        # dust


DRAW = {s: globals()[s.replace('-', '_')] for s in ORDER}


if __name__ == '__main__':
    out = sys.argv[1]
    os.makedirs(out, exist_ok=True)
    for slug in ORDER:
        p = Pic(); DRAW[slug](p); im = p.im
        cols = sorted({c[:3] for c in im.get_flattened_data()})
        near = min(((math.dist(a, b), a, b) for a, b in itertools.combinations(cols, 2)), default=(999, None, None))
        if near[0] < MIN_DISTANCE: sys.exit(f'{slug}: colours {near[1]} and {near[2]} are only {near[0]:.0f} apart')
        im.convert('RGB').save(os.path.join(out, f'plt-{slug}.png'))
        print(f'plt-{slug}: {NAMES[slug]}, {len(cols)} colours, nearest pair {near[0]:.0f}')

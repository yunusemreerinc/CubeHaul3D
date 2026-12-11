"""Draws the Flowers theme's levels (LevelSources/flowers), one pixel per cube.

Twenty-four flowers, each on a 48 x 36 board over a soft green background with a flowerbed of earth below: daisy,
poppy, lavender, iris, daffodil, dandelion, carnation, peony, marigold, lilac, magnolia, bluebell, snowdrop, crocus,
pansy, foxglove, dahlia, water lily, morning glory, forget-me-not, bird of paradise, lupin, calla lily and orchid.
None of them is a level of another theme (the emojis' rose, tulip, sunflower, lotus, hyacinth, hibiscus, blossom,
cherry blossom, white flower, bouquet and four leaf clover). Drawn from simple shapes only (no outside artwork); the
levels are played by measured difficulty, not in the order above.

Colours too close together merge into one when a picture is made into a level, so the script stops if any two colours
of a picture are nearer than MIN_DISTANCE (RGB).

    python3 Tools/level-art/draw_flowers.py LevelSources/flowers

The pictures are drawn 48 x 36; those whose top row and bottom row are each one colour were then made 48 x 48
by Tools/level-art/pad_to_48x48.py (six rows more above and below): run it again after drawing them.

Needs Pillow.
"""
import itertools, math, os, sys
from PIL import Image, ImageDraw

W, H = 48, 36
MIN_DISTANCE = 40
BG, SOIL = '#cfe8d4', '#8a5a3c'
RED, PINK, HOT, PUR, LAV = '#e63946', '#ff8fb8', '#e0447f', '#8e5bd0', '#b79ce6'
BLU, SKY, YEL, ORG, WHT, INK = '#2f6fe0', '#7fb8f0', '#ffd23f', '#ff8c2b', '#ffffff', '#24262e'
GRN, DGRN, BROWN, GREY = '#2e9e4f', '#1d5e34', '#5a3418', '#8a929c'
ORDER = ['daisy', 'poppy', 'lavender', 'iris', 'daffodil', 'dandelion', 'carnation', 'peony', 'marigold', 'lilac',
         'magnolia', 'bluebell', 'snowdrop', 'crocus', 'pansy', 'foxglove', 'dahlia', 'water-lily', 'morning-glory',
         'forget-me-not', 'bird-of-paradise', 'lupin', 'calla-lily', 'orchid']
SPELLING = {'forget-me-not': 'Forget-Me-Not', 'bird-of-paradise': 'Bird of Paradise'}
NAMES = {s: SPELLING.get(s, ' '.join(w.capitalize() for w in s.split('-'))) for s in ORDER}


def rgb(h): return tuple(int(h[i:i + 2], 16) for i in (1, 3, 5)) + (255,)


class Pic:
    def __init__(self, top=31):
        self.im = Image.new('RGBA', (W, H), rgb(BG))
        self.d = ImageDraw.Draw(self.im)
        self.rect((0, top, W - 1, H - 1), SOIL)
    def ell(self, box, c): self.d.ellipse(box, fill=rgb(c))
    def rect(self, box, c): self.d.rectangle(box, fill=rgb(c))
    def poly(self, pts, c): self.d.polygon(pts, fill=rgb(c))
    def line(self, pts, c, w=1): self.d.line(pts, fill=rgb(c), width=w)
    def arc(self, box, a, b, c, w=1): self.d.arc(box, a, b, fill=rgb(c), width=w)
    def chord(self, box, a, b, c): self.d.chord(box, a, b, fill=rgb(c))
    def dot(self, x, y, c): self.d.point((x, y), fill=rgb(c))
    def circle(self, x, y, r, c): self.ell((x - r, y - r, x + r, y + r), c)
    def petals(self, cx, cy, n, r, pr, c, turn=0.0):
        for k in range(n):
            a = 2 * math.pi * (k + turn) / n
            self.circle(round(cx + r * math.cos(a)), round(cy + r * math.sin(a)), pr, c)
    def leaf(self, x, y, dx, dy, c=GRN):
        self.poly([(x, y), (x + dx // 2, y + dy // 2 - 2), (x + dx, y + dy), (x + dx // 2, y + dy // 2 + 2)], c)


def daisy(p):
    p.line([(24, 16), (24, 31)], GRN, 2)                                   # the stem
    p.leaf(24, 26, -9, -4); p.leaf(25, 23, 9, -4)                          # two leaves
    p.petals(24, 12, 14, 7, 3, WHT)                                        # a ring of white petals
    p.circle(24, 12, 4, YEL)                                               # the yellow heart
    for x in (8, 40): p.line([(x, 25), (x, 31)], GRN); p.petals(x, 24, 8, 2, 1, WHT); p.dot(x, 24, YEL)  # buds opening


def poppy(p):
    p.line([(22, 14), (20, 22), (22, 31)], GRN, 2)                         # the stem
    p.line([(36, 31), (38, 22), (36, 18)], GRN); p.ell((33, 12, 39, 19), GRN)  # a bud
    for (x, y) in ((16, 8), (28, 8), (16, 17), (28, 17)): p.circle(x, y, 7, RED)  # four wide petals
    p.circle(22, 12, 4, INK)                                               # the dark heart
    for (x, y) in ((20, 10), (24, 10), (22, 14), (19, 13), (25, 13)): p.dot(x, y, RED)


def lavender(p):
    for k, x in enumerate((8, 16, 24, 32, 40)):                            # five spikes
        top = 3 + 3 * (k % 2)
        p.line([(x, top + 14), (x + (k - 2), 31)], GRN)
        for j in range(6):
            p.ell((x - 2, top + 2 * j, x + 2, top + 2 * j + 2), PUR if j % 2 else LAV)
    for x in (12, 28, 36): p.line([(x, 31), (x - 2, 22)], GRN)             # grey-green leaves


def iris(p):
    for (x, h) in ((10, 6), (14, 10), (34, 8), (38, 4)): p.poly([(x - 2, 31), (x + 1, h), (x + 2, 31)], GRN)  # sword leaves
    p.line([(24, 18), (24, 31)], GRN, 2)                                   # the stem
    p.poly([(24, 2), (18, 12), (24, 16), (30, 12)], PUR)                   # the upright standards
    p.poly([(23, 14), (10, 16), (12, 23), (22, 18)], BLU)                  # the drooping falls
    p.poly([(25, 14), (38, 16), (36, 23), (26, 18)], BLU)
    p.line([(14, 18), (21, 16)], YEL); p.line([(34, 18), (27, 16)], YEL)   # their yellow beards
    for (x, y) in ((13, 20), (35, 20)): p.dot(x, y, WHT)


def daffodil(p):
    for x in (12, 32):
        p.line([(x, 14), (x + 2, 31)], GRN, 2)                             # the stems
        p.poly([(x + 4, 31), (x + 6, 16), (x + 7, 31)], DGRN)              # strap leaves
    for (x, y) in ((12, 11), (32, 9)):
        p.petals(x, y, 6, 4, 3, YEL)                                       # six petals
        p.circle(x, y, 3, ORG); p.circle(x, y, 1, YEL)                     # the trumpet, seen from the front


def dandelion(p):
    p.line([(14, 16), (14, 31)], GRN, 2)                                   # a flower still yellow
    p.petals(14, 12, 12, 4, 2, YEL); p.circle(14, 12, 3, ORG)
    p.line([(34, 16), (33, 31)], GRN, 2)                                   # a seed clock
    for k in range(16):
        a = 2 * math.pi * k / 16
        p.line([(34, 10), (round(34 + 7 * math.cos(a)), round(10 + 7 * math.sin(a)))], GREY)
        p.dot(round(34 + 8 * math.cos(a)), round(10 + 8 * math.sin(a)), WHT)
    for (x, y) in ((43, 3), (46, 6), (41, 0)): p.dot(x, y, WHT); p.dot(x - 1, y + 1, GREY)  # seeds blowing away
    for x in (6, 22, 42): p.poly([(x, 31), (x + 4, 26), (x + 2, 29), (x + 6, 24), (x + 5, 31)], GRN)  # toothed leaves


def carnation(p):
    p.line([(24, 14), (24, 31)], GRN, 2)
    for y in (22, 27): p.line([(24, y), (16, y - 3)], GRN); p.line([(24, y), (32, y - 3)], GRN)  # narrow leaves
    p.poly([(21, 12), (27, 12), (25, 17), (23, 17)], DGRN)                 # the calyx
    for (x, y) in ((18, 8), (24, 6), (30, 8), (21, 3), (27, 3), (24, 10)): p.circle(x, y, 4, PINK)  # frilly petals
    for x in range(14, 35, 2): p.dot(x, 4 + abs(x - 24) // 3 - (x % 4) // 2, HOT)  # the pinked edges
    for x in range(16, 33, 3): p.dot(x, 10, HOT)


def peony(p):
    for (x, y, dx) in ((10, 26, 10), (38, 26, -10), (14, 30, 8)): p.leaf(x, y, dx, -6, DGRN)  # deep leaves
    p.circle(24, 14, 13, PINK)                                             # the big bloom
    p.circle(24, 15, 9, HOT); p.circle(24, 15, 6, PINK); p.circle(24, 16, 3, HOT)  # layer on layer of petals
    for (x, y) in ((14, 9), (33, 9), (24, 3)): p.circle(x, y, 1, WHT)      # light on the outer petals


def marigold(p):
    for x in (8, 40):                                                      # feathery leaves
        for k in range(4): p.line([(x, 31 - 3 * k), (x + (3 if x < 24 else -3), 29 - 3 * k)], DGRN)
        p.line([(x, 31), (x, 19)], DGRN)
    p.line([(24, 20), (24, 31)], GRN, 2)
    p.petals(24, 12, 12, 9, 3, ORG)                                        # the ruffled pom-pom
    p.circle(24, 12, 8, ORG); p.petals(24, 12, 8, 5, 2, YEL, 0.5); p.circle(24, 12, 2, BROWN)


def lilac(p):
    p.line([(4, 31), (16, 22), (34, 18)], BROWN, 2)                        # the branch
    for (x, y, dx) in ((14, 24, -8), (30, 20, 8), (20, 22, 2)): p.ell((x + min(0, dx) - 2, y, x + max(0, dx) + 2, y + 6), GRN)  # heart leaves
    for j in range(7):                                                     # a cone of tiny florets
        w = 9 - j
        for i in range(-w, w + 1, 3):
            x, y = 26 + i + (j % 2), 18 - 2 * j
            p.rect((x - 1, y, x + 1, y + 1), LAV if (i // 3 + j) % 2 else PUR)
            p.dot(x, y, WHT)


def magnolia(p):
    p.line([(2, 30), (20, 24), (44, 18)], BROWN, 2)                        # a bare branch
    p.line([(30, 21), (36, 14)], BROWN)
    for (x, y, h) in ((18, 8, 14), (36, 4, 9)):                            # two open cups
        p.poly([(x - 1, y + h), (x - 9, y + 1), (x - 7, y - 3), (x + 1, y + h - 4)], WHT)  # the side petals
        p.poly([(x + 1, y + h), (x + 9, y + 1), (x + 7, y - 3), (x - 1, y + h - 4)], WHT)
        p.poly([(x - 3, y + h), (x - 3, y - 1), (x, y - 5), (x + 3, y - 1), (x + 3, y + h)], WHT)  # the middle petal
        for dx in (-4, 4): p.line([(x + dx, y + h - 1), (x + dx, y + 1)], PINK)  # where the petals meet
        p.poly([(x - 4, y + h - 3), (x + 4, y + h - 3), (x, y + h + 1)], PINK)  # the pink base
    p.ell((40, 17, 44, 22), GREY)                                          # a furry bud


def bluebell(p):
    for x0 in (6, 26):                                                     # two arching stems
        p.line([(x0, 31), (x0, 8)], GRN); p.line([(x0, 8), (x0 + 18, 16)], GRN)
        for k in range(4):                                                 # bells hanging along them
            x = x0 + 3 + 5 * k; y = 8 + (5 * k + 3) * 8 // 18
            p.rect((x - 1, y + 1, x + 1, y + 5), BLU)
            p.dot(x - 2, y + 6, SKY); p.dot(x + 2, y + 6, SKY); p.rect((x - 1, y + 6, x + 1, y + 6), BLU)
    for x in (3, 18, 23, 44): p.poly([(x - 1, 31), (x, 20), (x + 1, 31)], DGRN)  # strap leaves


def snowdrop(p):
    for (x, h) in ((10, 10), (24, 6), (36, 12)):                           # three nodding flowers
        p.line([(x, 31), (x, h)], GRN); p.line([(x, h), (x + 4, h + 2)], GRN)
        bx, by = x + 5, h + 3
        p.poly([(bx, by), (bx - 4, by + 7), (bx - 2, by + 9), (bx, by + 7), (bx + 2, by + 9), (bx + 4, by + 7)], WHT)  # the white bell
        p.dot(bx, by + 7, GRN)                                             # its green mark
        p.poly([(x - 2, 31), (x - 1, h + 8), (x, 31)], DGRN)               # a thin leaf
    p.ell((0, 28, 14, 33), WHT); p.ell((34, 29, 47, 34), WHT)              # the last of the snow


def crocus(p):
    for (x, c, s) in ((10, PUR, LAV), (24, YEL, ORG), (38, LAV, PUR)):     # three cups
        p.line([(x, 20), (x, 31)], WHT)
        for dx in (-3, 3): p.poly([(x + dx - 1, 31), (x + dx, 18), (x + dx + 1, 31)], GRN)  # grassy leaves
        p.poly([(x - 5, 8), (x + 5, 8), (x + 3, 20), (x - 3, 20)], c)
        p.poly([(x - 2, 6), (x + 2, 6), (x + 1, 18), (x - 1, 18)], s)      # the stripe of the inner petal
        p.rect((x, 4, x, 8), ORG if c != YEL else RED)                     # the stamens


def pansy(p):
    p.leaf(8, 30, 12, -8); p.leaf(40, 30, -12, -8)
    p.circle(17, 8, 7, PUR); p.circle(31, 8, 7, PUR)                       # the two top petals
    p.circle(13, 17, 6, LAV); p.circle(35, 17, 6, LAV)                     # the side petals
    p.circle(24, 20, 9, YEL)                                               # the wide bottom petal
    for (dx, dy) in ((-6, -2), (-3, 2), (0, 4), (3, 2), (6, -2)): p.line([(24, 15), (24 + dx, 15 + 4 + dy)], INK)  # the face
    p.circle(24, 15, 2, ORG)


def foxglove(p):
    p.line([(22, 2), (22, 31)], GRN, 2)                                    # the tall spike
    for x in (8, 36): p.leaf(22, 29, x - 22, -6, DGRN)
    for k in range(6):                                                     # hanging bells, small at the top
        y = 3 + 4 * k; side = 1 if k % 2 else -1; x = 22 + side * (4 + k // 2)
        p.line([(22, y), (x, y)], GRN)
        p.rect((x - 1 - k // 3, y + 1, x + 1 + k // 3, y + 4), HOT)
        p.rect((x - 2 - k // 3, y + 5, x + 2 + k // 3, y + 5), PINK)       # the open mouth
        p.dot(x, y + 4, WHT); p.dot(x + side, y + 3, INK)                  # the spotted throat


def dahlia(p):
    p.line([(24, 22), (24, 31)], GRN, 2); p.leaf(24, 28, -10, -5, DGRN); p.leaf(24, 27, 10, -5, DGRN)
    for (r, n, c, t) in ((13, 16, RED, 0), (10, 14, ORG, 0.5), (7, 12, YEL, 0), (4, 8, ORG, 0.5)):  # rings of pointed petals
        for k in range(n):
            a = 2 * math.pi * (k + t) / n; b = 2 * math.pi / n * 0.45
            p.poly([(24, 13), (24 + r * math.cos(a - b), 13 + r * math.sin(a - b)),
                    (24 + (r + 2) * math.cos(a), 13 + (r + 2) * math.sin(a)), (24 + r * math.cos(a + b), 13 + r * math.sin(a + b))], c)
    p.circle(24, 13, 2, BROWN)


def water_lily(p):
    p.rect((0, 18, 47, 30), SKY)                                           # a pond above the bank
    for (x, y) in ((6, 20), (30, 27), (40, 21)): p.line([(x, y), (x + 4, y)], WHT)  # ripples
    for (x, y, r) in ((10, 25, 6), (38, 26, 5)):                           # notched lily pads
        p.circle(x, y, r, GRN); p.poly([(x, y), (x + r, y - 2), (x + r, y + 2)], SKY)
    p.ell((14, 20, 34, 26), GRN)                                           # the pad under the flower
    for k in range(7):                                                     # pointed petals
        x = 16 + 3 * k
        p.poly([(x - 2, 21), (x + 1, 8 + abs(k - 3) * 2), (x + 3, 21)], PINK if k % 2 else WHT)
    p.ell((19, 17, 29, 22), YEL)                                           # the golden heart


def morning_glory(p):
    for x in (8, 24, 40): p.rect((x - 1, 0, x, 31), BROWN)                 # a trellis
    for y in (6, 18): p.rect((0, y, 47, y + 1), BROWN)
    p.line([(2, 31), (10, 22), (18, 14), (26, 10), (34, 4), (46, 2)], GRN)  # the twining vine
    for (x, y) in ((12, 26), (30, 20), (38, 12)): p.ell((x - 3, y - 2, x + 3, y + 3), GRN)  # heart leaves
    for (x, y) in ((16, 14), (28, 4), (42, 22)):                           # three trumpets, open to the sun
        p.circle(x, y, 5, BLU); p.circle(x, y, 2, WHT); p.dot(x, y, YEL)
        for k in range(5): a = 2 * math.pi * k / 5; p.line([(x, y), (round(x + 5 * math.cos(a)), round(y + 5 * math.sin(a)))], WHT)


def forget_me_not(p):
    for x in (6, 16, 26, 36, 44): p.line([(x, 31), (x + 2, 14)], GRN)      # thin stems
    for (x, y) in ((8, 12), (14, 6), (20, 12), (28, 8), (24, 16), (34, 12), (40, 6), (44, 14), (10, 20),
                   (30, 20), (38, 20), (18, 22), (4, 6), (24, 2)):         # clusters of tiny flowers
        p.petals(x, y, 5, 2, 1, SKY); p.dot(x, y, YEL)
    for (x, y) in ((14, 6), (34, 12), (10, 20)): p.dot(x, y, WHT)
    for x in (2, 22, 40): p.ell((x, 26, x + 6, 30), DGRN)                  # leaves at the base


def bird_of_paradise(p):
    p.line([(18, 31), (20, 18)], GRN, 2)                                   # the stalk
    p.poly([(36, 4), (44, 0), (46, 3)], GRN)
    for (x, h) in ((6, 10), (40, 14)): p.ell((x - 4, h, x + 4, 31), DGRN)  # paddle leaves
    p.poly([(10, 18), (38, 14), (36, 19), (20, 21)], GRN)                  # the beak-shaped bract
    p.line([(10, 18), (36, 15)], RED)
    for k in range(4): p.poly([(20 + 4 * k, 16), (16 + 5 * k, 2 + 2 * k), (24 + 4 * k, 14)], ORG)  # the orange crest
    p.poly([(24, 15), (34, 6), (30, 15)], BLU)                             # the blue tongue


def lupin(p):
    for (x, c, h) in ((8, PUR, 6), (18, PINK, 2), (28, BLU, 8), (38, YEL, 4), (44, PUR, 12)):  # spikes of many colours
        p.line([(x, h + 14), (x, 31)], GRN)
        for j in range(7):
            w = 1 + j // 2
            p.ell((x - w, h + 2 * j, x + w, h + 2 * j + 2), c)
            if j % 2: p.dot(x, h + 2 * j, WHT)
    for x in (13, 33): p.petals(x, 27, 7, 3, 1, DGRN); p.line([(x, 27), (x, 31)], DGRN)  # palm-shaped leaves


def calla_lily(p):
    for (x, dx) in ((10, -6), (38, 6)):                                    # arrow-shaped leaves
        p.poly([(x, 31), (x + dx, 14), (x + dx // 2, 18), (x, 12), (x - dx // 2, 18)], DGRN)
    p.line([(24, 18), (24, 31)], GRN, 2)
    p.poly([(24, 22), (16, 8), (16, 3), (22, 0), (30, 0), (35, 3), (28, 12)], WHT)  # the funnel of the spathe
    p.poly([(24, 20), (19, 6), (22, 3)], GREY)                             # its shaded fold
    p.line([(24, 16), (25, 6)], YEL, 2)                                    # the golden spadix


def orchid(p):
    p.poly([(14, 24), (34, 24), (31, 34), (17, 34)], ORG)                  # a pot on the bed
    p.rect((13, 22, 35, 24), ORG)
    for (x, dx) in ((22, -10), (26, 10)): p.ell((x + min(0, dx), 18, x + max(0, dx), 23), DGRN)  # broad leaves
    p.line([(24, 20), (24, 8), (30, 2), (44, 6)], GREY)                    # the arching spike
    for (x, y) in ((16, 10), (28, 6), (40, 12)):                           # moth-like flowers
        p.petals(x, y, 5, 3, 2, WHT, 0.25)
        p.circle(x, y + 2, 2, HOT); p.dot(x, y, YEL)
    p.ell((44, 8, 47, 12), PINK)                                           # a bud


DRAW = {s: globals()[s.replace('-', '_')] for s in ORDER}


if __name__ == '__main__':
    out = sys.argv[1]
    os.makedirs(out, exist_ok=True)
    for slug in ORDER:
        p = Pic(); DRAW[slug](p); im = p.im
        cols = sorted({c[:3] for c in im.get_flattened_data()})
        near = min(((math.dist(a, b), a, b) for a, b in itertools.combinations(cols, 2)), default=(999, None, None))
        if near[0] < MIN_DISTANCE: sys.exit(f'{slug}: colours {near[1]} and {near[2]} are only {near[0]:.0f} apart')
        im.convert('RGB').save(os.path.join(out, f'flw-{slug}.png'))
        print(f'flw-{slug}: {NAMES[slug]}, {len(cols)} colours, nearest pair {near[0]:.0f}')

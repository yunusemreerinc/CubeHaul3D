"""Draws the small levels again, bigger and with more detail (each a scene that fills its grid, like the Bus).

The starter pack's 15 pictures were 109 to 806 cubes; Fish and Car (drawn in Task 20) 520 and 640. Each is drawn here
again at roughly 40 x 34 to 50 x 46 cells, one pixel a cube, with a background (sky, water, grass, road...) so the
picture fills its grid: about 1300 to 2000 cubes. Made from simple shapes only (no outside image, font or artwork).

    python3 Tools/level-art/draw_bigger_levels.py LevelSources/starter-pack <out-dir-for-fish-and-car> [contact-sheet.png]

Writes LevelSources/starter-pack/<theme>/<id>.png for the pack's 15 (built with the pack tool's `build --replace`) and
fish.png and car.png into the second folder (their level files are baked from them; docs/LEVEL_PACK.md). Needs Pillow.
"""
import math, os, sys
from PIL import Image, ImageDraw

PACK = sys.argv[1]
OTHER = sys.argv[2]
SHEET = sys.argv[3] if len(sys.argv) > 3 else None


def hexc(h):
    h = h.lstrip('#'); return (int(h[0:2], 16), int(h[2:4], 16), int(h[4:6], 16), 255)


class Pic:
    def __init__(self, w, h, bg):
        self.w, self.h = w, h
        self.im = Image.new('RGBA', (w, h), hexc(bg)); self.d = ImageDraw.Draw(self.im)
    def ell(self, box, c): self.d.ellipse(box, fill=hexc(c))
    def rect(self, box, c): self.d.rectangle(box, fill=hexc(c))
    def poly(self, pts, c): self.d.polygon(pts, fill=hexc(c))
    def line(self, pts, c, w=1): self.d.line(pts, fill=hexc(c), width=w)
    def px(self, x, y, c):
        if 0 <= x < self.w and 0 <= y < self.h: self.im.putpixel((x, y), hexc(c))
    def pie(self, box, a0, a1, c): self.d.pieslice(box, a0, a1, fill=hexc(c))
    def wheel(self, cx, cy, r, tyre, hub, axle):
        for y in range(cy - r - 1, cy + r + 2):
            for x in range(cx - r - 1, cx + r + 2):
                dd = math.hypot(x - cx, y - cy)
                if dd <= r + 0.5: self.px(x, y, tyre if dd > r * 0.5 or dd < r * 0.18 else hub)
        self.px(cx, cy, axle)
    def road(self, y0, gray, dash, step=7):
        self.rect((0, y0, self.w - 1, self.h - 1), gray)
        mid = (y0 + self.h - 1) // 2
        for x in range(1, self.w, step): self.rect((x, mid, x + 3, mid), dash)


INK, WHITE = '#2b2340', '#ffffff'
pics, other = {}, {}

# ---------------- Animals ----------------

def fish():
    W1, SAND, WEED, OR, ST, FIN, BUB = '#4fb3e8', '#f2d49b', '#3fa34d', '#ff8c1a', '#fff4e0', '#d9541a', '#d8f3ff'
    p = Pic(44, 32, W1)
    p.rect((0, 27, 43, 31), SAND); p.ell((4, 25, 16, 30), SAND); p.ell((28, 24, 42, 30), SAND)
    for x0, h in ((3, 12), (7, 8), (37, 14), (40, 9)):
        for y in range(27 - h, 28):
            p.px(x0 + (1 if (y // 2) % 2 else 0), y, WEED); p.px(x0 + 1 + (1 if (y // 2) % 2 else 0), y, WEED)
    p.poly([(9, 15), (2, 7), (2, 23)], FIN)                          # tail
    p.ell((7, 7, 35, 23), OR)                                          # body
    p.poly([(16, 8), (22, 2), (27, 8)], FIN)                           # top fin
    p.poly([(18, 22), (22, 26), (25, 22)], FIN)                        # bottom fin
    for x in (15, 22):                                                 # stripes
        p.rect((x, 8, x + 2, 22), ST)
    p.ell((27, 10, 32, 15), WHITE); p.ell((29, 11, 31, 14), INK)       # eye
    p.line([(31, 18), (34, 17)], FIN)                                  # mouth
    p.ell((16, 14, 21, 18), FIN)                                       # side fin
    for (x, y, r) in ((37, 8, 1), (39, 4, 2), (36, 2, 1)):             # bubbles
        p.ell((x - r, y - r, x + r, y + r), BUB)
    return p
other['fish'] = fish()


def chick():
    SKY, GR, Y, YD, O, SHELL, FL = '#bfe6ff', '#7ccf5b', '#ffd23f', '#f2a900', '#ff8c1a', '#fff8e7', '#ff7eb6'
    p = Pic(40, 36, SKY)
    p.rect((0, 28, 39, 35), GR); p.ell((-6, 24, 18, 34), GR); p.ell((24, 25, 46, 34), GR)
    p.ell((30, 3, 37, 8), WHITE); p.ell((26, 5, 33, 10), WHITE)        # cloud
    p.ell((9, 13, 31, 32), Y)                                          # body
    p.ell((11, 3, 27, 18), Y)                                          # head
    p.poly([(17, 1), (19, 4), (21, 1)], YD)                            # tuft
    p.pie((12, 17, 22, 27), 90, 270, YD)                               # wing
    p.poly([(26, 9), (32, 11), (26, 13)], O)                           # beak
    p.ell((21, 7, 24, 10), INK); p.px(22, 8, WHITE)                    # eye
    p.ell((24, 12, 26, 13), FL)                                        # cheek
    p.rect((14, 31, 16, 33), O); p.rect((23, 31, 25, 33), O)           # legs
    p.rect((12, 33, 17, 33), O); p.rect((22, 33, 27, 33), O)
    p.rect((1, 29, 9, 33), SHELL); p.poly([(1, 29), (3, 26), (5, 29), (7, 26), (9, 29)], SHELL)  # eggshell
    for x in (32, 36):                                                 # flowers
        p.px(x, 30, FL); p.px(x - 1, 31, FL); p.px(x + 1, 31, FL); p.px(x, 32, FL); p.px(x, 31, Y)
    return p
pics['animals/chick'] = chick()


def frog():
    WA, PAD, G, L, PK = '#5fb7e5', '#2f8a3c', '#4caf50', '#b6f07a', '#ff7eb6'
    p = Pic(44, 34, WA)
    p.ell((2, 22, 42, 33), PAD); p.pie((2, 22, 42, 33), 280, 300, WA)  # lily pad with a notch
    p.ell((6, 9, 38, 29), G)                                           # body
    p.ell((7, 1, 18, 12), G); p.ell((26, 1, 37, 12), G)                # eye bumps
    p.ell((9, 3, 16, 10), WHITE); p.ell((28, 3, 35, 10), WHITE)
    p.ell((11, 5, 14, 8), INK); p.ell((30, 5, 33, 8), INK)
    p.ell((13, 16, 31, 28), L)                                         # belly
    p.line([(13, 14), (31, 14)], INK); p.px(12, 13, INK); p.px(32, 13, INK)  # smile
    p.ell((9, 13, 11, 15), PK); p.ell((33, 13, 35, 15), PK)            # cheeks
    p.ell((3, 24, 12, 30), G); p.ell((32, 24, 41, 30), G)              # legs
    for x in (3, 6, 9): p.rect((x, 30, x + 1, 31), G)
    for x in (34, 37, 40): p.rect((x, 30, x + 1, 31), G)
    p.ell((38, 2, 43, 7), PK); p.px(40, 4, '#ffd23f')                  # water flower
    return p
pics['animals/frog'] = frog()


def turtle():
    SEA, SAND, S, P, B, A = '#4fb3e8', '#f2d49b', '#2e7d4f', '#8fd16a', '#7a4a21', '#c5e17a'
    p = Pic(46, 32, SAND)
    p.rect((0, 0, 45, 9), SEA)
    for x in range(0, 46, 6): p.ell((x - 1, 7, x + 4, 11), SEA)       # waves on the shore
    p.ell((6, 21, 14, 29), A); p.ell((25, 21, 33, 29), A)              # legs
    p.poly([(0, 20), (6, 16), (6, 22)], A)                             # tail
    p.ell((3, 5, 37, 26), B)                                           # shell rim
    p.ell((5, 7, 35, 24), S)                                           # shell
    for (x, y) in ((12, 11), (20, 10), (28, 12), (15, 18), (24, 18), (8, 16), (32, 18)):
        p.ell((x - 2, y - 2, x + 2, y + 2), P)
    p.rect((4, 23, 36, 24), B)
    p.ell((34, 10, 45, 20), A); p.rect((33, 14, 36, 18), A)            # head and neck
    p.ell((39, 12, 42, 15), INK); p.px(40, 13, WHITE)
    p.line([(40, 17), (44, 17)], INK)
    for (x, y) in ((40, 27), (2, 29)): p.px(x, y, B); p.px(x + 1, y, B)  # pebbles
    return p
pics['animals/turtle'] = turtle()


def penguin():
    SKY, ICE, K, W, O, R, SN = '#7ec4ef', '#d6eef9', '#1d2333', '#f7f7f2', '#ff9a1f', '#e8424f', '#ffffff'
    p = Pic(36, 44, SKY)
    p.rect((0, 36, 35, 43), ICE); p.poly([(0, 36), (8, 32), (14, 36)], ICE); p.poly([(24, 36), (31, 31), (35, 34), (35, 36)], ICE)
    for (x, y) in ((3, 4), (30, 7), (6, 17), (32, 20), (2, 27), (27, 2), (14, 1)):
        p.px(x, y, SN); p.px(x - 1, y, SN); p.px(x + 1, y, SN); p.px(x, y - 1, SN); p.px(x, y + 1, SN)
    p.ell((7, 8, 29, 39), K)                                           # body
    p.ell((10, 2, 26, 17), K)                                          # head
    p.ell((11, 15, 25, 37), W)                                         # belly
    p.ell((12, 5, 24, 15), W)                                          # face
    p.ell((14, 7, 16, 10), K); p.ell((20, 7, 22, 10), K)               # eyes
    p.poly([(17, 10), (19, 10), (18, 13)], O)                          # beak
    p.rect((10, 16, 26, 18), R); p.rect((21, 19, 23, 25), R)           # scarf
    p.poly([(8, 18), (2, 30), (8, 28)], K); p.poly([(28, 18), (34, 30), (28, 28)], K)  # flippers
    p.ell((10, 37, 17, 40), O); p.ell((19, 37, 26, 40), O)             # feet
    return p
pics['animals/penguin'] = penguin()


def fox():
    SKY, GR, O, Wt, Br, Cr, TR = '#cdeefd', '#6cbf4a', '#f07c22', '#fbf3e4', '#6b3a1e', '#ffd6a0', '#2f8a3c'
    p = Pic(46, 36, SKY)
    p.rect((0, 31, 45, 35), GR)
    p.poly([(38, 31), (42, 10), (46, 31)], TR); p.rect((41, 28, 42, 31), Br)  # tree behind
    p.ell((24, 13, 45, 31), O)                                         # tail
    p.ell((35, 20, 45, 30), Wt)                                        # tail tip
    p.ell((10, 15, 33, 31), O)                                         # body
    p.ell((14, 21, 24, 31), Wt)                                        # chest
    p.rect((12, 28, 15, 32), Br); p.rect((26, 28, 29, 32), Br)         # legs
    p.poly([(2, 11), (8, 0), (11, 8)], O); p.poly([(16, 8), (20, 0), (24, 11)], O)  # ears
    p.poly([(5, 9), (8, 3), (10, 8)], Cr); p.poly([(18, 8), (20, 3), (22, 9)], Cr)
    p.ell((2, 5, 24, 22), O)                                           # head
    p.poly([(2, 16), (13, 12), (24, 16), (13, 23)], Wt)                # muzzle
    p.rect((11, 20, 15, 21), INK)                                      # nose
    p.ell((7, 11, 9, 13), INK); p.ell((17, 11, 19, 13), INK)           # eyes
    for x in (3, 9, 33): p.px(x, 30, '#ffd23f'); p.px(x + 1, 29, Wt)  # flowers in the grass
    return p
pics['animals/fox'] = fox()

# ---------------- Nature ----------------

def leaf():
    SKY, G, LG, D, Bn, DR = '#e3f4ff', '#5cc464', '#9be07f', '#2f8a3c', '#8b5a2b', '#7fc8f2'
    p = Pic(36, 40, SKY)
    p.poly([(18, 1), (31, 10), (33, 20), (28, 29), (18, 33), (8, 29), (3, 20), (5, 10)], G)
    p.poly([(18, 3), (28, 11), (19, 14)], LG)                          # light
    p.line([(18, 2), (18, 32)], D)
    for y, dx in ((8, 7), (14, 10), (20, 11), (26, 8)):
        p.line([(18, y + 4), (18 - dx, y)], D); p.line([(18, y + 4), (18 + dx, y)], D)
    p.line([(18, 33), (18, 39)], Bn, 2)
    p.ell((26, 21, 30, 26), DR); p.poly([(28, 18), (26, 22), (30, 22)], DR); p.px(27, 22, WHITE)  # drop
    return p
pics['nature/leaf'] = leaf()


def tulip():
    SKY, GR, R, RD, ST, LF, POT = '#cdeefd', '#7ccf5b', '#e8424f', '#b0263a', '#3f9e46', '#2f7d32', '#c96b3c'
    p = Pic(34, 44, SKY)
    p.rect((0, 38, 33, 43), GR)
    p.ell((24, 3, 31, 8), WHITE); p.ell((20, 5, 27, 9), WHITE)         # cloud
    p.rect((16, 18, 18, 38), ST)                                       # stem
    p.poly([(17, 34), (5, 20), (8, 30)], LF); p.poly([(17, 30), (29, 16), (27, 27)], LF)  # leaves
    p.ell((8, 6, 26, 22), R)                                           # cup
    p.poly([(8, 13), (9, 2), (14, 9)], R); p.poly([(13, 9), (17, 0), (21, 9)], RD); p.poly([(20, 9), (25, 2), (26, 13)], R)
    p.line([(17, 10), (17, 20)], RD)
    p.poly([(9, 36), (25, 36), (23, 43), (11, 43)], POT); p.rect((8, 35, 26, 37), RD)  # pot
    return p
pics['nature/tulip'] = tulip()


def pine_tree():
    SKY, SNOW, G1, G2, TR, STAR, ORN = '#28385e', '#eef6fb', '#2f8a3c', '#5cc464', '#7a4a21', '#ffd23f', '#e8424f'
    p = Pic(40, 46, SKY)
    for (x, y) in ((3, 4), (35, 6), (6, 15), (33, 18), (2, 26), (37, 30), (12, 2), (28, 2)):
        p.px(x, y, SNOW)
    p.rect((0, 40, 39, 45), SNOW); p.ell((-4, 37, 16, 44), SNOW); p.ell((24, 36, 44, 44), SNOW)
    p.rect((17, 35, 22, 41), TR)
    for (y0, y1, half) in ((4, 15, 8), (10, 24, 12), (17, 32, 15), (24, 37, 18)):
        p.poly([(19.5, y0), (19.5 - half, y1), (19.5 + half, y1)], G1)
        p.poly([(19.5, y0 + 2), (19.5 - half + 4, y1 - 1), (19.5, y1 - 2)], G2)
    p.poly([(19, 0), (21, 3), (19, 5), (17, 3)], STAR); p.px(19, 3, STAR); p.px(20, 1, STAR)
    for (x, y) in ((16, 12), (23, 14), (13, 20), (25, 22), (19, 27), (10, 30), (29, 31), (16, 34)):
        p.ell((x - 1, y - 1, x + 1, y + 1), ORN)
    p.line([(12, 21), (26, 16)], STAR); p.line([(9, 32), (30, 27)], STAR)  # garlands
    return p
pics['nature/pine-tree'] = pine_tree()


def rainbow():
    SKY, CL, SUN = '#8fd0f2', '#ffffff', '#ffd23f'
    bands = ['#e8424f', '#ff8c1a', '#ffe14d', '#5cc464', '#3f7de8', '#8e5bd6']
    p = Pic(48, 30, SKY)
    p.ell((38, 1, 46, 9), SUN)
    for i, c in enumerate(bands):
        r = 22 - i * 3
        p.pie((24 - r, 28 - r, 24 + r, 28 + r), 180, 360, c)
    p.pie((24 - 4, 28 - 4, 24 + 4, 28 + 4), 180, 360, SKY)
    p.rect((0, 28, 47, 29), SKY)
    for (cx, cy) in ((5, 25), (43, 25)):                                 # clouds over the feet
        p.ell((cx - 6, cy - 3, cx + 6, cy + 4), CL); p.ell((cx - 3, cy - 6, cx + 4, cy), CL)
    p.ell((14, 3, 22, 7), CL); p.ell((17, 1, 24, 6), CL)
    return p
pics['nature/rainbow'] = rainbow()


def sunflower():
    SKY, Y, YD, BR, SEED, ST, LF, GR = '#cdeefd', '#ffd23f', '#f2a900', '#8b5a2b', '#4a2c14', '#3f9e46', '#2f7d32', '#7ccf5b'
    p = Pic(36, 46, SKY)
    p.rect((0, 41, 35, 45), GR)
    p.rect((17, 20, 19, 42), ST)
    p.poly([(18, 34), (5, 26), (9, 34)], LF); p.poly([(18, 30), (31, 22), (28, 31)], LF)
    cx, cy = 18, 14
    for k in range(12):
        a = k * math.pi / 6
        x, y = cx + 10 * math.cos(a), cy + 10 * math.sin(a)
        p.ell((x - 4, y - 4, x + 4, y + 4), Y if k % 2 else YD)
    p.ell((cx - 7, cy - 7, cx + 7, cy + 7), BR)
    for y in range(cy - 6, cy + 7, 2):
        for x in range(cx - 6 + (y % 4 == 0), cx + 7, 2):
            if math.hypot(x - cx, y - cy) < 6.5: p.px(x, y, SEED)
    p.ell((28, 36, 33, 41), Y); p.ell((29, 37, 32, 40), BR)            # a small one
    return p
pics['nature/sunflower'] = sunflower()

# ---------------- Cars ----------------

def car():
    GR, R, RD, GL, K, HUB, ROAD, LT, TL = '#c9efc0', '#e8424f', '#a8222f', '#e8f7ff', '#2b2d3a', '#b9c0cc', '#7a7f8c', '#fffbe6', '#ffc72c'
    p = Pic(46, 28, GR)
    p.road(24, ROAD, TL)
    p.poly([(12, 5), (30, 5), (36, 11), (12, 11)], R)                  # roof and cabin
    p.rect((3, 11, 43, 20), R)                                         # body
    p.poly([(14, 7), (21, 7), (21, 11), (14, 11)], GL); p.poly([(23, 7), (29, 7), (33, 11), (23, 11)], GL)  # windows
    p.px(15, 8, WHITE); p.px(24, 8, WHITE)
    p.rect((22, 11, 22, 19), RD); p.rect((3, 15, 43, 15), RD)          # door and line
    p.rect((24, 13, 26, 13), K)                                        # handle
    p.rect((41, 12, 43, 14), LT); p.rect((3, 12, 4, 14), '#ff7a1a')   # lights
    p.rect((2, 19, 44, 20), K)                                         # bumpers
    p.wheel(11, 21, 4, K, HUB, K); p.wheel(35, 21, 4, K, HUB, K)
    return p
other['car'] = car()


def scooter():
    SKY, ROAD, B, BD, K, HUB, LT, TL = '#cdeefd', '#7a7f8c', '#3f7de8', '#24519e', '#2b2d3a', '#b9c0cc', '#fffbe6', '#ffd23f'
    p = Pic(40, 30, SKY)
    p.ell((4, 2, 12, 6), WHITE); p.ell((8, 1, 15, 5), WHITE)
    p.road(26, ROAD, TL)
    p.rect((10, 19, 30, 21), BD)                                       # deck
    p.poly([(4, 13), (16, 13), (16, 21), (6, 21)], B)                  # rear body
    p.rect((5, 11, 14, 12), K)                                         # seat
    p.line([(30, 21), (27, 6)], BD, 2)                                 # steering column
    p.poly([(26, 10), (32, 10), (33, 22), (28, 22)], B)                # front shield
    p.rect((24, 5, 31, 6), K)                                          # handlebar
    p.rect((31, 9, 33, 11), LT)                                        # headlight
    p.px(23, 4, K); p.px(22, 3, HUB)                                   # mirror
    p.wheel(8, 22, 4, K, HUB, K); p.wheel(31, 22, 4, K, HUB, K)
    return p
pics['cars/scooter'] = scooter()


def taxi():
    SKY, Y, K, GL, HUB, ROAD, LT, BLD = '#cdeefd', '#ffc72c', '#2b2d3a', '#e8f7ff', '#b9c0cc', '#7a7f8c', '#fffbe6', '#9aa7c7'
    p = Pic(44, 28, SKY)
    for (x0, x1, top) in ((0, 7, 4), (9, 15, 1), (30, 36, 3), (38, 43, 6)):  # city
        p.rect((x0, top, x1, 21), BLD)
        for y in range(top + 2, 20, 3):
            for x in range(x0 + 1, x1, 3): p.px(x, y, GL)
    p.road(24, ROAD, Y)
    p.poly([(12, 6), (29, 6), (34, 11), (10, 11)], Y)                  # cabin
    p.rect((17, 3, 24, 5), K); p.rect((18, 4, 23, 4), Y)               # TAXI sign
    p.rect((3, 11, 41, 20), Y)
    p.poly([(13, 7), (20, 7), (20, 11), (12, 11)], GL); p.poly([(22, 7), (28, 7), (32, 11), (22, 11)], GL)
    for x in range(3, 41, 4): p.rect((x, 15, x + 1, 15), K); p.rect((x + 2, 16, x + 3, 16), K)  # checker strip
    p.rect((39, 12, 41, 13), LT); p.rect((2, 19, 42, 20), K)
    p.wheel(11, 21, 4, K, HUB, K); p.wheel(33, 21, 4, K, HUB, K)
    return p
pics['cars/taxi'] = taxi()


def tractor():
    SKY, FIELD, ROW, G, GD, K, HUB, GL = '#cdeefd', '#a0703f', '#7a4f26', '#3fa34d', '#2a7a37', '#2b2d3a', '#ffc72c', '#e8f7ff'
    p = Pic(44, 34, SKY)
    p.ell((33, 2, 41, 10), '#ffd23f')                                  # sun
    p.rect((0, 26, 43, 33), FIELD)
    for y in (28, 31): p.line([(0, y), (43, y)], ROW)
    p.rect((14, 4, 27, 16), G); p.rect((16, 6, 25, 13), GL)            # cabin
    p.rect((13, 3, 28, 4), GD)                                         # roof
    p.rect((8, 16, 40, 23), G); p.rect((27, 12, 40, 16), G)            # body and hood
    p.rect((34, 6, 35, 12), K); p.rect((33, 4, 36, 5), K)              # exhaust
    p.rect((27, 18, 40, 18), GD)
    p.wheel(14, 23, 8, K, HUB, K)                                      # big rear wheel
    p.wheel(35, 26, 5, K, HUB, K)                                      # front wheel
    return p
pics['cars/tractor'] = tractor()


def fire_truck():
    SKY, R, RD, K, GL, HUB, ROAD, WH, LB = '#cdeefd', '#e8424f', '#a8222f', '#2b2d3a', '#e8f7ff', '#b9c0cc', '#7a7f8c', '#fff4e0', '#3f7de8'
    p = Pic(50, 30, SKY)
    p.road(26, ROAD, WH)
    p.rect((2, 9, 34, 22), R)                                          # body
    p.rect((34, 5, 47, 22), R)                                         # cab
    p.poly([(38, 7), (46, 7), (46, 13), (38, 13)], GL); p.px(39, 8, WHITE)
    p.rect((42, 2, 44, 4), LB)                                         # siren
    p.rect((2, 15, 47, 16), WH)                                        # stripe
    for x in range(4, 33, 6): p.rect((x, 11, x + 3, 13), RD)           # lockers
    p.line([(1, 7), (33, 3)], HUB, 2)                                  # ladder
    for x in range(3, 33, 3): p.px(x, 7 - x // 8, K)
    p.rect((46, 17, 47, 19), '#ffd23f'); p.rect((1, 21, 48, 22), K)
    p.wheel(10, 23, 4, K, HUB, K); p.wheel(26, 23, 4, K, HUB, K); p.wheel(41, 23, 4, K, HUB, K)
    return p
pics['cars/fire-truck'] = fire_truck()


def race_car():
    GR, TRK, CR, B, BD, K, HUB, WH, Y = '#6cbf4a', '#7a7f8c', '#e8424f', '#3f7de8', '#24519e', '#2b2d3a', '#b9c0cc', '#ffffff', '#ffd23f'
    p = Pic(50, 28, GR)
    p.rect((0, 21, 49, 27), TRK)
    for x in range(0, 50, 4): p.rect((x, 20, x + 1, 20), CR); p.rect((x + 2, 20, x + 3, 20), WH)  # curb
    p.poly([(4, 13), (42, 11), (48, 15), (48, 18), (4, 18)], B)        # body
    p.poly([(18, 11), (22, 7), (30, 7), (32, 11)], BD)                 # cockpit
    p.ell((23, 8, 27, 12), Y)                                          # helmet
    p.rect((1, 6, 6, 8), BD); p.rect((3, 8, 4, 13), K)                 # spoiler
    p.rect((4, 15, 47, 15), WH)                                        # stripe
    p.ell((32, 12, 38, 17), WH); p.rect((35, 13, 35, 16), K); p.px(34, 14, K)  # number 1
    p.wheel(11, 19, 4, K, HUB, K); p.wheel(40, 19, 4, K, HUB, K)
    for x in range(2, 50, 9): p.px(x, 3, '#c9efc0'); p.px(x + 4, 1, '#c9efc0')  # tufts
    return p
pics['cars/race-car'] = race_car()


for name, pic in pics.items():
    path = os.path.join(PACK, name + '.png'); os.makedirs(os.path.dirname(path), exist_ok=True); pic.im.save(path)
os.makedirs(OTHER, exist_ok=True)
for name, pic in other.items(): pic.im.save(os.path.join(OTHER, name + '.png'))

def colours(im): return len({c for c in im.get_flattened_data() if c[3] >= 128})
for name, pic in list(pics.items()) + list(other.items()):
    print(f"{name}: {pic.w}x{pic.h} {sum(1 for c in pic.im.get_flattened_data() if c[3] >= 128)} cubes {colours(pic.im)} colours")

if SHEET:
    all_ = list(pics.items()) + list(other.items())
    scale, cols = 6, 6
    cw, ch = 52 * scale, 48 * scale
    rows = (len(all_) + cols - 1) // cols
    sheet = Image.new('RGBA', (cols * cw, rows * ch), (36, 48, 63, 255))
    for i, (name, pic) in enumerate(all_):
        big = pic.im.resize((pic.w * scale, pic.h * scale), Image.NEAREST)
        sheet.alpha_composite(big, ((i % cols) * cw + 6, (i // cols) * ch + 6))
    sheet.save(SHEET)

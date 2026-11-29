"""Draws the starter pack's 25 original pictures at grid resolution (one pixel = one cube).

Every picture is made here from simple shapes (ellipses, polygons, lines) and a 5 x 7 block font: no outside image,
font file or artwork is used, so the pack carries no third-party rights (docs/LEVEL_PACK.md). This script drew the
first version of LevelSources/starter-pack/<theme>/<id>.png; the PNG files are the source from then on (edit them in
any pixel editor, or change a picture here and draw it again).

    python3 Tools/level-art/draw_starter_pack.py LevelSources/starter-pack [contact-sheet.png]

Needs Pillow. Pixels below alpha 128 become fully see-through (empty cells), the rest fully solid.
"""
import os, sys
from PIL import Image, ImageDraw

OUT = sys.argv[1]
SHEET = sys.argv[2] if len(sys.argv) > 2 else None

def hexc(h):
    h = h.lstrip('#'); return (int(h[0:2], 16), int(h[2:4], 16), int(h[4:6], 16), 255)

class Pic:
    def __init__(self, w, h):
        self.im = Image.new('RGBA', (w, h), (0, 0, 0, 0)); self.d = ImageDraw.Draw(self.im)
    def ell(self, box, c): self.d.ellipse(box, fill=hexc(c))
    def rect(self, box, c): self.d.rectangle(box, fill=hexc(c))
    def poly(self, pts, c): self.d.polygon(pts, fill=hexc(c))
    def line(self, pts, c, w=1): self.d.line(pts, fill=hexc(c), width=w)
    def px(self, x, y, c): self.im.putpixel((x, y), hexc(c))
    def pie(self, box, a0, a1, c): self.d.pieslice(box, a0, a1, fill=hexc(c))
    def clear(self, box): self.d.rectangle(box, fill=(0, 0, 0, 0))

pics = {}

# ---------------- Animals ----------------
YEL, ORA, INK, WHITE = '#ffd23f', '#ff8c1a', '#2b2340', '#ffffff'

def chick():
    p = Pic(14, 15)
    p.ell((2, 6, 13, 13), YEL)          # body
    p.ell((3, 0, 10, 7), YEL)           # head
    p.poly([(3, 3), (0, 4), (3, 5)], ORA)  # beak
    p.px(5, 3, INK)                     # eye
    p.rect((5, 14, 6, 14), ORA); p.rect((9, 14, 10, 14), ORA)  # feet
    p.px(6, 13, ORA); p.px(9, 13, ORA)
    return p
pics['chick'] = chick()

def frog():
    G, L = '#4caf50', '#b6f07a'
    p = Pic(18, 15)
    p.ell((0, 4, 17, 13), G)            # body
    p.ell((1, 0, 6, 5), G); p.ell((11, 0, 16, 5), G)  # eye bumps
    p.ell((2, 1, 5, 4), WHITE); p.ell((12, 1, 15, 4), WHITE)
    p.rect((3, 2, 4, 3), INK); p.rect((13, 2, 14, 3), INK)
    p.line([(4, 8), (13, 8)], INK); p.px(3, 7, INK); p.px(14, 7, INK)  # smile
    p.ell((4, 9, 13, 13), L)            # belly
    p.rect((0, 13, 3, 14), G); p.rect((14, 13, 17, 14), G)  # feet
    return p
pics['frog'] = frog()

def turtle():
    S, P, B, A = '#2e7d4f', '#8fd16a', '#7a4a21', '#c5e17a'
    p = Pic(23, 16)
    p.ell((17, 4, 22, 9), A)            # head
    p.px(20, 6, INK)
    p.rect((3, 11, 6, 14), A); p.rect((13, 11, 16, 14), A)  # legs
    p.poly([(0, 10), (3, 8), (3, 11)], A)  # tail
    p.ell((1, 1, 19, 13), B)            # shell rim
    p.ell((2, 2, 18, 12), S)            # shell
    for (x, y) in [(6, 4), (11, 4), (8, 8), (13, 8), (4, 8), (15, 5)]:
        p.ell((x - 1, y - 1, x + 1, y + 1), P)
    p.rect((2, 11, 18, 12), B)          # shell bottom edge
    return p
pics['turtle'] = turtle()

def penguin():
    K, W, O, R, I = '#1d2333', '#f7f7f2', '#ff9a1f', '#e8424f', '#a9dcf5'
    p = Pic(22, 26)
    p.rect((0, 22, 21, 25), I)          # ice
    p.ell((3, 4, 18, 23), K)            # body
    p.ell((6, 0, 15, 9), K)             # head
    p.ell((6, 8, 15, 22), W)            # belly
    p.ell((7, 2, 14, 8), W)             # face
    p.px(9, 4, K); p.px(12, 4, K)       # eyes
    p.poly([(10, 6), (11, 6), (11, 8), (10, 8)], O)  # beak
    p.rect((6, 9, 15, 10), R); p.rect((13, 11, 14, 14), R)  # scarf
    p.poly([(3, 11), (0, 18), (4, 17)], K); p.poly([(18, 11), (21, 18), (17, 17)], K)  # flippers
    p.rect((6, 22, 9, 23), O); p.rect((12, 22, 15, 23), O)  # feet
    return p
pics['penguin'] = penguin()

def fox():
    O, Wt, Br, K, Cr, Gr = '#f07c22', '#fbf3e4', '#6b3a1e', '#1d1b26', '#ffd6a0', '#6cbf4a'
    p = Pic(28, 24)
    p.rect((0, 21, 27, 23), Gr)                         # grass
    p.ell((14, 9, 27, 21), O)                           # tail
    p.ell((21, 13, 27, 20), Wt)                         # tail tip
    p.ell((6, 10, 20, 21), O)                           # body
    p.ell((9, 14, 15, 21), Wt)                          # chest
    p.rect((7, 19, 9, 21), Br); p.rect((14, 19, 16, 21), Br)  # legs
    p.poly([(1, 7), (5, 0), (7, 5)], O); p.poly([(10, 5), (12, 0), (15, 7)], O)  # ears
    p.poly([(3, 6), (5, 2), (6, 5)], Cr); p.poly([(11, 5), (12, 2), (13, 6)], Cr)
    p.ell((1, 3, 15, 14), O)                            # head
    p.poly([(1, 10), (8, 8), (15, 10), (8, 15)], Wt)    # muzzle
    p.rect((7, 13, 9, 14), K)                           # nose
    p.px(5, 8, K); p.px(11, 8, K); p.px(5, 7, K); p.px(11, 7, K)  # eyes
    return p
pics['fox'] = fox()

# ---------------- Nature ----------------
def leaf():
    G, D, Bn = '#5cc464', '#2f8a3c', '#8b5a2b'
    p = Pic(14, 16)
    p.poly([(7, 0), (13, 6), (11, 11), (7, 13), (3, 11), (1, 6)], G)
    p.line([(7, 1), (7, 12)], D)
    p.line([(7, 5), (4, 3)], D); p.line([(7, 5), (10, 3)], D)
    p.line([(7, 9), (3, 7)], D); p.line([(7, 9), (11, 7)], D)
    p.line([(7, 13), (7, 15)], Bn); p.px(8, 15, Bn)
    return p
pics['leaf'] = leaf()

def tulip():
    R, DR, G, DG, Pot = '#ff4f6d', '#c22745', '#6fcf5b', '#2e8b3e', '#c8643c'
    p = Pic(18, 22)
    p.line([(9, 9), (9, 16)], DG, 2)
    p.poly([(9, 15), (3, 8), (4, 7), (9, 13)], G)       # leaf left
    p.poly([(10, 15), (15, 9), (14, 8), (10, 12)], G)   # leaf right
    p.ell((4, 2, 14, 11), R)                            # cup
    p.poly([(4, 0), (7, 4), (9, 1), (11, 4), (14, 0), (14, 6), (4, 6)], R)  # petal tips
    p.line([(9, 2), (9, 10)], DR); p.line([(6, 5), (7, 10)], DR); p.line([(12, 5), (11, 10)], DR)
    p.poly([(3, 16), (15, 16), (13, 21), (5, 21)], Pot)  # pot
    p.rect((2, 16, 16, 17), DR)                         # pot rim
    p.line([(5, 19), (13, 19)], DR)
    return p
pics['tulip'] = tulip()

def pine():
    G, DG, Bn, Sn, St, Rd, Bl = '#3fa34d', '#1f6e35', '#7a4a21', '#f4f9ff', '#ffd23f', '#e8424f', '#3a86ff'
    p = Pic(22, 27)
    p.rect((0, 24, 21, 26), Sn)                         # snowy ground
    p.rect((9, 21, 12, 25), Bn)
    for (top, bot, half) in [(2, 9, 5), (6, 15, 7), (11, 21, 9)]:
        p.poly([(10.5, top), (10.5 + half, bot), (10.5 - half, bot)], G)
        p.poly([(10.5, top), (10.5 + half, bot), (13, bot)], DG)
        p.line([(10.5 - half + 1, bot), (10.5 + half - 1, bot)], Sn)
    p.poly([(10.5, 0), (12, 2), (10.5, 3), (9, 2)], St)
    for (x, y, c) in [(9, 6, Rd), (12, 8, Bl), (7, 11, St), (13, 12, Rd), (10, 14, Bl), (5, 17, Rd), (15, 18, St), (9, 19, Bl), (12, 16, St), (8, 14, Rd), (14, 6, St)]:
        p.px(x, y, c)
    p.rect((2, 22, 4, 23), Rd); p.px(3, 21, St)          # gifts
    p.rect((16, 22, 18, 23), Bl); p.px(17, 21, St)
    return p
pics['pine-tree'] = pine()

def rainbow():
    bands = ['#ff4b4b', '#ff9a2e', '#ffd93d', '#5cc464', '#3a86ff', '#9b5de5']
    W = '#ffffff'
    p = Pic(28, 17)
    cx, cy = 13.5, 15
    for i, c in enumerate(bands):
        r = 13.5 - i * 2
        p.ell((cx - r, cy - r, cx + r, cy + r), c)
    r = 13.5 - len(bands) * 2
    p.d.ellipse((cx - r, cy - r, cx + r, cy + r), fill=(0, 0, 0, 0))
    p.clear((0, 16, 27, 16))
    for (x0, y0) in [(0, 11), (20, 11)]:
        p.ell((x0, y0 + 1, x0 + 5, y0 + 5), W); p.ell((x0 + 2, y0 - 1, x0 + 7, y0 + 4), W)
        p.rect((x0, y0 + 3, x0 + 7, y0 + 5), W)
    return p
pics['rainbow'] = rainbow()

def sunflower():
    Y, Y2, Bn, DB, G, DG, Sky = '#ffd23f', '#f2a516', '#8b5a2b', '#4a2c14', '#5cc464', '#2e8b3e', '#9fd8f0'
    p = Pic(26, 31)
    p.rect((0, 0, 25, 30), Sky)
    p.rect((0, 27, 25, 30), G)                          # meadow
    p.rect((12, 17, 13, 28), G)
    p.poly([(12, 25), (4, 19), (3, 21), (11, 27)], DG)
    p.poly([(13, 22), (21, 17), (22, 19), (14, 24)], DG)
    import math
    cx, cy = 12.5, 10
    for k in range(12):
        a = k * math.pi / 6
        x, y = cx + 7.5 * math.cos(a), cy + 7.5 * math.sin(a)
        p.ell((x - 3, y - 3, x + 3, y + 3), Y if k % 2 == 0 else Y2)
    p.ell((cx - 5.5, cy - 5.5, cx + 5.5, cy + 5.5), Bn)
    for (x, y) in [(10, 8), (13, 7), (15, 10), (12, 11), (9, 12), (14, 13), (11, 14), (10, 5), (16, 7)]:
        p.px(x, y, DB)
    for x in range(1, 25, 3): p.px(x, 27, DG)
    return p
pics['sunflower'] = sunflower()

# ---------------- Cars ----------------
def scooter():
    R, T, Gy = '#e8424f', '#2b2340', '#b8bec8'
    p = Pic(16, 12)
    p.ell((0, 3, 7, 9), R)                                  # rear body
    p.rect((4, 7, 12, 8), R)                                # deck
    p.rect((1, 2, 5, 3), T)                                 # seat
    p.line([(12, 8), (11, 1)], R, 2)                        # stem
    p.line([(9, 0), (14, 0)], T)                            # handlebar
    p.px(13, 3, Gy)                                         # lamp
    p.ell((0, 7, 4, 11), T); p.ell((11, 7, 15, 11), T)      # wheels
    p.px(2, 9, Gy); p.px(13, 9, Gy)
    return p
pics['scooter'] = scooter()

def taxi():
    Y, K, Gl, Gy, Wt = '#ffc21a', '#22222c', '#9fd8f0', '#b8bec8', '#fff4c2'
    p = Pic(21, 13)
    p.rect((0, 5, 20, 10), Y)
    p.poly([(4, 5), (6, 1), (15, 1), (17, 5)], Y)
    p.poly([(6, 4), (7, 2), (10, 2), (10, 4)], Gl); p.poly([(11, 4), (11, 2), (14, 2), (15, 4)], Gl)
    p.rect((8, 0, 12, 0), K)                               # roof sign
    for x in range(1, 20, 2):
        p.px(x, 7, K); p.px(x + 1 if x + 1 < 20 else x, 8, K)
    p.rect((19, 6, 20, 6), Wt); p.rect((0, 6, 0, 6), '#e8424f')
    p.ell((2, 9, 6, 12), K); p.ell((14, 9, 18, 12), K)
    p.px(4, 10, Gy); p.px(16, 10, Gy)
    return p
pics['taxi'] = taxi()

def tractor():
    G, Yl, K, Gl, Gy = '#3fa34d', '#ffd23f', '#22222c', '#9fd8f0', '#8a8f99'
    p = Pic(23, 18)
    p.rect((3, 7, 20, 12), G)                              # body
    p.rect((3, 1, 10, 7), G)                               # cab
    p.rect((4, 2, 9, 5), Gl)                               # window
    p.rect((16, 3, 17, 7), Gy)                             # exhaust
    p.ell((1, 8, 11, 17), K); p.ell((4, 11, 8, 15), Yl)    # big wheel
    p.ell((15, 11, 21, 17), K); p.ell((17, 13, 19, 15), Yl)  # small wheel
    p.rect((20, 8, 22, 10), Yl)                            # light
    return p
pics['tractor'] = tractor()

def firetruck():
    R, Wt, K, Gy, Gl, Yl = '#e3262f', '#f4f4f4', '#22222c', '#a0a6b0', '#9fd8f0', '#ffd23f'
    p = Pic(31, 16)
    p.rect((0, 4, 22, 12), R)                              # body
    p.poly([(22, 3), (27, 3), (30, 8), (30, 12), (22, 12)], R)  # cab
    p.poly([(23, 4), (26, 4), (28, 8), (23, 8)], Gl)       # window
    p.rect((1, 1, 21, 1), Wt); p.rect((1, 3, 21, 3), Wt)   # ladder rails
    for x in range(2, 21, 3): p.px(x, 2, Wt)
    p.rect((24, 1, 26, 2), Yl)                             # siren
    p.rect((2, 6, 20, 6), Wt); p.rect((2, 9, 20, 9), Gy)   # stripes
    for x in (5, 11, 17): p.rect((x, 7, x + 2, 8), Gy)     # lockers
    p.ell((2, 11, 7, 15), K); p.ell((10, 11, 15, 15), K); p.ell((23, 11, 28, 15), K)
    for x in (4, 12, 25): p.rect((x, 12, x + 1, 13), Gy)
    p.rect((29, 10, 30, 11), Yl)
    return p
pics['fire-truck'] = firetruck()

def racecar():
    B, Wt, K, Gy, R, Yl, N, Gl, As = '#2f6fe0', '#f4f4f4', '#22222c', '#a0a6b0', '#e8424f', '#ffd23f', '#1b3f8f', '#9fd8f0', '#5b6170'
    p = Pic(31, 20)
    p.rect((0, 12, 30, 19), As)                         # track
    for x in range(0, 31, 4):
        p.rect((x, 17, x + 1, 18), R); p.rect((x + 2, 17, x + 3, 18), Wt)  # curb
    for x in range(1, 31, 6): p.rect((x, 15, x + 2, 15), Wt)              # lane marks
    p.poly([(1, 9), (4, 5), (12, 5), (15, 2), (19, 2), (22, 5), (30, 7), (30, 10), (1, 10)], B)
    p.rect((0, 2, 3, 4), R); p.rect((1, 4, 2, 6), R)       # spoiler
    p.poly([(15, 3), (18, 3), (20, 5), (14, 5)], Gl)
    p.rect((4, 7, 29, 7), Wt)                              # stripe
    p.ell((8, 5, 13, 10), Wt); p.rect((10, 6, 11, 9), N)   # number plate "1"
    p.rect((26, 8, 30, 9), Yl)                             # nose
    p.rect((2, 9, 29, 10), N)                              # sill
    p.ell((3, 8, 8, 13), K); p.ell((21, 8, 26, 13), K)
    p.rect((5, 10, 6, 11), Gy); p.rect((23, 10, 24, 11), Gy)
    return p
pics['race-car'] = racecar()

# ---------------- Letters and numbers ----------------
FONT = {
 'D': ["####.", "#...#", "#...#", "#...#", "#...#", "#...#", "####."],
 'E': ["#####", "#....", "#....", "####.", "#....", "#....", "#####"],
 'F': ["#####", "#....", "#....", "####.", "#....", "#....", "#...."],
 'G': [".###.", "#...#", "#....", "#.###", "#...#", "#...#", ".###."],
 'H': ["#...#", "#...#", "#...#", "#####", "#...#", "#...#", "#...#"],
 '4': ["...#.", "..##.", ".#.#.", "#..#.", "#####", "...#.", "...#."],
 '5': ["#####", "#....", "####.", "....#", "....#", "#...#", ".###."],
 '6': ["..##.", ".#...", "#....", "####.", "#...#", "#...#", ".###."],
 '7': ["#####", "....#", "...#.", "..#..", ".#...", ".#...", ".#..."],
 '8': [".###.", "#...#", "#...#", ".###.", "#...#", "#...#", ".###."],
}

def glyph_mask(ch, s):
    rows = FONT[ch]
    return [[rows[y // s][x // s] == '#' for x in range(5 * s)] for y in range(7 * s)]

def lettering(ch, s, pad, colors, style, bg=None, bg2=None):
    """A block glyph scaled by s, padded; style picks how the colors are laid on it."""
    m = glyph_mask(ch, s)
    gw, gh = 5 * s, 7 * s
    w, h = gw + 2 * pad, gh + 2 * pad
    p = Pic(w, h)
    def inside(x, y):
        gx, gy = x - pad, y - pad
        return 0 <= gx < gw and 0 <= gy < gh and m[gy][gx]
    if bg:
        for y in range(h):
            for x in range(w):
                c = bg if bg2 is None or ((x // 3 + y // 3) % 2 == 0) else bg2
                p.px(x, y, c)
    # outline ring
    if 'outline' in style:
        for y in range(h):
            for x in range(w):
                if not inside(x, y) and any(inside(x + dx, y + dy) for dx in (-1, 0, 1) for dy in (-1, 0, 1)):
                    p.px(x, y, style['outline'])
    if 'shadow' in style:
        for y in range(h):
            for x in range(w):
                if not inside(x, y) and inside(x - 1, y - 1) and (style.get('outline') is None or True):
                    p.px(x, y, style['shadow'])
    for y in range(h):
        for x in range(w):
            if not inside(x, y): continue
            kind = style['fill']
            if kind == 'solid': c = colors[0]
            elif kind == 'bands': c = colors[((y - pad) * len(colors)) // gh]
            elif kind == 'stripes': c = colors[((x + y) // 2) % len(colors)]
            elif kind == 'checker': c = colors[((x - pad) // s + (y - pad) // s) % len(colors)]
            elif kind == 'dots': c = colors[1] if ((x - pad) % s == s // 2 and (y - pad) % s == s // 2) else colors[0]
            p.px(x, y, c)
    return p

BLUE, NAVY, SKY, PINK, LIME, ORG, PUR, RED, TEAL, CREAM = '#3a86ff', '#1f3c88', '#bfe0ff', '#ff6fa8', '#8bd346', '#ff9a2e', '#9b5de5', '#e8424f', '#1fb5a8', '#fff3d6'

pics['letter-d'] = lettering('D', 3, 2, [BLUE], {'fill': 'solid', 'outline': NAVY}, bg=CREAM)
pics['letter-e'] = lettering('E', 3, 2, [RED, ORG], {'fill': 'stripes', 'outline': NAVY}, bg=CREAM)
pics['letter-f'] = lettering('F', 3, 2, [LIME, TEAL], {'fill': 'dots', 'outline': NAVY}, bg=CREAM)
pics['letter-g'] = lettering('G', 4, 2, [PINK, PUR, BLUE], {'fill': 'bands', 'outline': NAVY}, bg=SKY)
pics['letter-h'] = lettering('H', 5, 2, [ORG, RED, PUR], {'fill': 'checker', 'outline': NAVY, 'shadow': '#5a6270'}, bg=CREAM, bg2='#ffe2a8')

pics['number-4'] = lettering('4', 3, 1, [PUR, PINK], {'fill': 'stripes', 'outline': NAVY})
pics['number-5'] = lettering('5', 3, 2, [TEAL, LIME], {'fill': 'stripes', 'outline': NAVY}, bg=CREAM)
pics['number-6'] = lettering('6', 3, 2, [ORG, '#ffd23f'], {'fill': 'dots', 'outline': NAVY}, bg=CREAM)
pics['number-7'] = lettering('7', 4, 2, [RED, ORG, '#ffd23f'], {'fill': 'bands', 'outline': NAVY}, bg=SKY)
pics['number-8'] = lettering('8', 5, 2, [BLUE, TEAL, LIME], {'fill': 'checker', 'outline': NAVY, 'shadow': '#5a6270'}, bg=CREAM, bg2='#ffe2a8')

THEMES = {
    'animals': ['chick', 'frog', 'turtle', 'penguin', 'fox'],
    'nature': ['leaf', 'tulip', 'pine-tree', 'rainbow', 'sunflower'],
    'cars': ['scooter', 'taxi', 'tractor', 'fire-truck', 'race-car'],
    'letters': ['letter-d', 'letter-e', 'letter-f', 'letter-g', 'letter-h'],
    'numbers': ['number-4', 'number-5', 'number-6', 'number-7', 'number-8'],
}

for theme, ids in THEMES.items():
    os.makedirs(os.path.join(OUT, theme), exist_ok=True)
    for i in ids:
        im = pics[i].im
        # Fully see-through or fully solid pixels only.
        im.putdata([(r, g, b, 255) if a >= 128 else (0, 0, 0, 0) for (r, g, b, a) in im.get_flattened_data()])
        im.save(os.path.join(OUT, theme, i + '.png'), optimize=True)
        colors = {px[:3] for px in im.get_flattened_data() if px[3]}
        print(f"{theme:8} {i:11} {im.width}x{im.height} cubes={sum(1 for px in im.get_flattened_data() if px[3])} colors={len(colors)}")

if SHEET:
    scale, gap = 10, 12
    cols = 5
    cell = 32 * scale
    sheet = Image.new('RGBA', (cols * (cell + gap) + gap, len(THEMES) * (cell + gap) + gap), (36, 48, 63, 255))
    for r, (theme, ids) in enumerate(THEMES.items()):
        for c, i in enumerate(ids):
            im = pics[i].im.resize((pics[i].im.width * scale, pics[i].im.height * scale), Image.NEAREST)
            bgc = Image.new('RGBA', im.size, (233, 220, 198, 255))
            bgc.alpha_composite(im)
            sheet.paste(bgc, (gap + c * (cell + gap), gap + r * (cell + gap)))
    sheet.save(SHEET)

"""Draws the ninety-six pictures that bring the Puzzles theme to two hundred levels (LevelSources/puzzles), one pixel per cube.

Board and pencil puzzles, riddles told as a scene, mazes, jigsaws and cut-up shapes, wooden and metal puzzles, things to
look at twice, each on a 48 x 48 board.

All of them are this project's own: drawn from simple shapes only, after no publisher's or maker's puzzle (no outside
artwork, no brand or product name). Where a picture shows a position or an answer it is a right one: the eight queens
do not meet, the squares add up, the sudokus hold, each bridge of the seven stands where it stood. The theme places every
picture by its measured difficulty, not in this order.

    python3 Tools/level-art/draw_puzzles_to_200.py LevelSources/puzzles

The tools and the colours are picture_kit.py's. Needs Pillow.
"""
import math, os, sys

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from picture_kit import *

GLYPHS = {k: v.split() for k, v in {
    'A': '.#. #.# ### #.# #.#', 'B': '##. #.# ##. #.# ##.', 'C': '### #.. #.. #.. ###', 'D': '##. #.# #.# #.# ##.', 'E': '### #.. ##. #.. ###',
    'F': '### #.. ##. #.. #..', 'G': '### #.. #.# #.# ###', 'H': '#.# #.# ### #.# #.#', 'I': '### .#. .#. .#. ###', 'K': '#.# #.# ##. #.# #.#',
    'L': '#.. #.. #.. #.. ###', 'M': '#.# ### ### #.# #.#', 'N': '##. #.# #.# #.# #.#', 'O': '### #.# #.# #.# ###', 'P': '### #.# ### #.. #..',
    'R': '### #.# ##. #.# #.#', 'S': '### #.. ### ..# ###', 'T': '### .#. .#. .#. .#.', 'U': '#.# #.# #.# #.# ###', 'V': '#.# #.# #.# #.# .#.',
    'W': '#.# #.# ### ### #.#', 'X': '#.# #.# .#. #.# #.#', 'Y': '#.# #.# .#. .#. .#.', 'Z': '### ..# .#. #.. ###', '0': '### #.# #.# #.# ###',
    '1': '.#. ##. .#. .#. ###', '2': '### ..# ### #.. ###', '3': '### ..# ### ..# ###', '4': '#.# #.# ### ..# ..#', '5': '### #.. ### ..# ###',
    '6': '### #.. ### #.# ###', '7': '### ..# ..# .#. .#.', '8': '### #.# ### #.# ###', '9': '### #.# ### ..# ###', '?': '### ..# .#. ... .#.',
    '+': '... .#. ### .#. ...', '=': '... ### ... ### ...', '-': '... ... ### ... ...', ' ': '... ... ... ... ...'}.items()}


def say(p, x, y, s, c, k=1):                                               # words, k cubes to a dot, one apart
    for ch in s: p.big(x, y, GLYPHS[ch], c, k); x += 4 * k


def grid(p, n, s, x, y, line=INK, fill=WHT, m=None, w=1):                  # n columns and m rows of cells s wide; gives each cell's corner
    m = m or n; p.rect((x, y, x + n * (s + w) + w - 1, y + m * (s + w) + w - 1), line)
    at = lambda c, r: (x + w + c * (s + w), y + w + r * (s + w))
    for r in range(m):
        for c in range(n): a, b = at(c, r); p.rect((a, b, a + s - 1, b + s - 1), fill(c, r) if callable(fill) else fill)
    return at


def box(p, at, c, r, s, col): a, b = at(c, r); p.rect((a, b, a + s - 1, b + s - 1), col)


def mid(p, at, c, r, s, ch, col, k=1): a, b = at(c, r); say(p, a + (s - 3 * k) // 2, b + (s - 5 * k) // 2, ch, col, k)


def cube(p, x, y, s, top, left, right):                                    # a cube seen from a corner: (x, y) is its top's middle, s its half width
    h = s // 2
    p.poly([(x, y - h), (x + s, y), (x, y + h), (x - s, y)], top); p.poly([(x - s, y), (x, y + h), (x, y + h + s), (x - s, y + s)], left)
    p.poly([(x + s, y), (x, y + h), (x, y + h + s), (x + s, y + s)], right)


def jigsaw(p, x, y, n, m, s, col, gone=(), k=None):                        # pieces s wide with a knob on every shared side
    k = k or max(1, s // 5); on = lambda c, r: 0 <= c < n and 0 <= r < m and (c, r) not in gone
    for r in range(m):
        for c in range(n):
            if on(c, r): p.rect((x + c * s, y + r * s, x + c * s + s - 1, y + r * s + s - 1), col(c, r))
    for r in range(m):
        for c in range(n):
            a, b = x + c * s, y + r * s; h = s // 2
            for dc, dr in ((1, 0), (0, 1)):
                e = (c + dc, r + dr)
                if not (e[0] < n and e[1] < m): continue
                out = (c + r) % 2 == 0; own, other = ((c, r), e) if out else (e, (c, r)); way = 1 if out else -1
                if not on(*own): continue
                q = (a + s * dc + (h if dr else 0) + (way * k * dc if way > 0 else (-k - 1) * dc), b + s * dr + (h if dc else 0) + (way * k * dr if way > 0 else (-k - 1) * dr))
                p.circle(q[0], q[1], k, col(*own))


def match(p, x0, y0, x1, y1, head=RED, wood=CREAM, w=2): p.line([(x0, y0), (x1, y1)], wood, w); p.circle(x1, y1, 1 if w < 3 else 2, head)


def coin(p, x, y, r, c=GOLD, d=DGOLD): p.circle(x, y, r, d); p.circle(x, y, r - 1, c)


# ---- boards and stones ----
@art('mate-in-one', 'Mate in One', CREAM)
def _(p):
    for r in range(4):
        for c in range(4):
            if (r + c) % 2: p.rect((c * 12, r * 12, c * 12 + 11, r * 12 + 11), TAN)
    p.rect((12, 12, 23, 23), YEL)
    king = ('....##....', '..######..', '....##....', '.###..###.', '##########', '##########', '.########.', '..######..', '.########.', '##########')
    queen = ('#...##...#', '##..##..##', '##.####.##', '##########', '.########.', '.########.', '..######..', '..######..', '.########.', '##########')
    p.art(1, 1, king, INK); p.art(25, 25, king, RED); p.art(13, 37, queen, RED); p.line([(18, 34), (18, 18)], GRN, 2); p.poly([(13, 20), (22, 20), (18, 14)], GRN)


@art('eight-queens', 'Eight Queens', CREAM)
def _(p):
    for r in range(8):
        for c in range(8):
            if (r + c) % 2: p.rect((c * 6, r * 6, c * 6 + 5, r * 6 + 5), BRN)
    for c, r in enumerate((0, 4, 7, 5, 2, 6, 1, 3)): p.art(c * 6 + 1, r * 6 + 1, ('#..#', '####', '.##.', '####'), RED if c else INK)


@art('checkers-jump', 'Checkers Jump', CREAM)
def _(p):
    for r in range(4):
        for c in range(4):
            if (r + c) % 2 == 0: p.rect((c * 12, r * 12, c * 12 + 11, r * 12 + 11), DGRN)
    for x, y, c, d in ((6, 42, RED, DRED), (18, 30, INK, DGREY), (42, 30, RED, DRED), (18, 6, INK, DGREY), (42, 6, INK, DGREY)): p.circle(x, y, 5, c); p.circle(x, y, 2, d)
    p.arc((6, 15, 35, 50), 185, 300, YEL, 2); p.poly([(27, 14), (34, 20), (26, 23)], YEL); p.circle(30, 18, 1, YEL)


@art('go-stones', 'Surrounded Go Stones', GOLD)
def _(p):
    for k in range(6): p.rect((4 + k * 8, 4, 4 + k * 8, 44), BRN); p.rect((4, 4 + k * 8, 44, 4 + k * 8), BRN)
    for c, r in ((2, 0), (3, 0), (1, 1), (4, 1), (1, 2), (4, 2), (2, 3), (0, 4)): p.circle(4 + c * 8, 4 + r * 8, 3, INK)
    for c, r in ((2, 1), (3, 1), (2, 2), (3, 2), (5, 3), (4, 4), (2, 5)): p.circle(4 + c * 8, 4 + r * 8, 3, WHT)
    p.rect((27, 27, 29, 29), RED)


@art('domino-tiling', 'Domino Tiling', NAVY)
def _(p):
    for x, y, v, c in ((0, 0, 0, RED), (2, 0, 1, YEL), (3, 0, 1, SKY), (0, 1, 1, SKY), (1, 1, 1, YEL), (2, 2, 0, RED), (0, 3, 0, RED), (2, 3, 1, SKY), (3, 3, 1, YEL), (0, 4, 1, YEL), (1, 4, 1, SKY), (2, 5, 0, RED)):
        a, b = 6 + x * 9, 2 + y * 7 + 1; w, h = (16, 5) if not v else (7, 12); p.rect((a + 1, b, a + w, b + h - 1 + (0 if v else 0)), c)
        for dx, dy in (((w // 4, h // 2), (w - w // 4, h // 2)) if not v else ((w // 2 + 1, 2), (w // 2 + 1, 9))): p.rect((a + dx, b + dy, a + dx, b + dy), INK)


@art('clipped-chessboard', 'Clipped Chessboard', TEAL)
def _(p):
    for r in range(8):
        for c in range(8):
            if (c, r) not in ((0, 0), (7, 7)): p.rect((4 + c * 5, 4 + r * 5, 8 + c * 5, 8 + r * 5), CREAM if (r + c) % 2 else DBRN)
    for c, r, v in ((1, 0, 0), (3, 1, 1), (5, 2, 0), (0, 3, 1), (5, 5, 1), (2, 6, 0)):
        p.rect((5 + c * 5, 5 + r * 5, 5 + c * 5 + (2 if v else 7), 5 + r * 5 + (7 if v else 2)), RED)


@art('magic-square', 'Magic Square', PURP)
def _(p):
    at = grid(p, 3, 14, 1, 1, NAVY, lambda c, r: YEL if (c + r) % 2 == 0 else CREAM)
    for r, row in enumerate(('276', '951', '438')):
        for c, ch in enumerate(row): mid(p, at, c, r, 14, ch, NAVY, 2)


@art('magic-triangle', 'Magic Triangle', LGRN)
def _(p):
    p.line([(24, 8), (8, 40), (40, 40), (24, 8)], DGRN, 3)
    for x, y, ch, c in ((24, 7, '1', RED), (7, 40, '2', RED), (40, 40, '3', RED), (15, 24, '6', CREAM), (32, 24, '5', CREAM), (24, 40, '4', CREAM)): p.circle(x, y, 6, DGRN); p.circle(x, y, 5, c); say(p, x - 1, y - 2, ch, WHT if c == RED else INK)


@art('shape-and-color-square', 'Shapes and Colors Square', NAVY)
def _(p):
    at = grid(p, 4, 10, 1, 1, NAVY, WHT); cs = (RED, GOLD, GRN, BLUE); two = (0, 2, 3, 1)
    for r in range(4):
        for c in range(4):
            a, b = at(c, r); s, k = r ^ c, cs[two[r] ^ c]
            if s == 0: p.ell((a + 1, b + 1, a + 8, b + 8), k)
            elif s == 1: p.rect((a + 2, b + 2, a + 7, b + 7), k)
            elif s == 2: p.poly([(a + 4, b + 1), (a + 5, b + 1), (a + 8, b + 8), (a + 1, b + 8)], k)
            else: p.rect((a + 4, b + 1, a + 5, b + 8), k); p.rect((a + 1, b + 4, a + 8, b + 5), k)


@art('logic-grid', 'Who Owns What Logic Grid', CREAM)
def _(p):
    at = grid(p, 3, 8, 18, 18, DBRN, WHT)
    for c, (ok) in enumerate((1, 2, 0)):
        for r in range(3):
            a, b = at(c, r)
            if r == ok: p.line([(a + 1, b + 4), (a + 3, b + 6), (a + 6, b + 1)], GRN, 2)
            else: p.line([(a + 2, b + 2), (a + 5, b + 5)], RED); p.line([(a + 5, b + 2), (a + 2, b + 5)], RED)
    for r, c in enumerate((ORG, SKY, PINK)): p.circle(9, 23 + r * 9, 4, c); p.rect((7, 22 + r * 9, 7, 23 + r * 9), INK); p.rect((11, 22 + r * 9, 11, 23 + r * 9), INK); p.rect((8, 25 + r * 9, 10, 25 + r * 9), INK)
    p.poly([(18, 15), (18, 8), (21, 10), (23, 10), (26, 8), (26, 15)], DGREY); p.ell((28, 9, 35, 15), GOLD); p.poly([(34, 12), (37, 9), (37, 15)], GOLD); p.ell((39, 8, 43, 15), GRN); p.rect((39, 13, 46, 15), GRN); p.ell((38, 6, 41, 10), GRN)


@art('tic-tac-toe', 'Tic-Tac-Toe Winning Move', NAVY)
def _(p):
    for k in (16, 31): p.rect((k, 2, k + 1, 45), WHT); p.rect((2, k, 45, k + 1), WHT)
    X = lambda x, y: (p.line([(x - 4, y - 4), (x + 4, y + 4)], CORAL, 3), p.line([(x + 4, y - 4), (x - 4, y + 4)], CORAL, 3))
    def O(x, y): p.circle(x, y, 5, SKY); p.circle(x, y, 2, NAVY)
    X(8, 8); X(24, 24); O(24, 8); O(8, 39); p.rect((34, 34, 45, 45), YEL); X(39, 39); O(39, 8)


@art('dots-and-boxes', 'Dots and Boxes', CREAM)
def _(p):
    for c, r, k in ((0, 0, CORAL), (1, 1, SKY), (2, 1, SKY), (0, 3, CORAL), (3, 2, SKY)): p.rect((5 + c * 10, 5 + r * 10, 13 + c * 10, 13 + r * 10), k)
    for a, b, c, d in ((0, 0, 1, 0), (0, 0, 0, 1), (1, 0, 1, 1), (0, 1, 1, 1), (1, 1, 3, 1), (1, 2, 3, 2), (1, 1, 1, 2), (2, 1, 2, 2), (3, 1, 3, 2), (0, 3, 1, 3), (0, 4, 1, 4), (0, 3, 0, 4), (1, 3, 1, 4), (3, 2, 4, 2), (3, 3, 4, 3), (3, 2, 3, 3), (4, 2, 4, 3), (2, 3, 2, 4), (3, 0, 4, 0), (4, 0, 4, 1)): p.rect((4 + a * 10, 4 + b * 10, 4 + c * 10, 4 + d * 10), NAVY)
    for r in range(5):
        for c in range(5): p.rect((3 + c * 10, 3 + r * 10, 5 + c * 10, 5 + r * 10), NAVY)


@art('sprouts-game', 'Sprouts Pencil Game', LBLUE)
def _(p):
    p.rect((4, 3, 43, 44), WHT); p.arc((10, 9, 33, 30), 150, 20, BLUE, 2); p.arc((10, 17, 24, 38), 60, 250, BLUE, 2); p.line([(18, 37), (35, 35)], RED, 2); p.line([(33, 20), (37, 27), (35, 35)], RED, 2)
    for x, y in ((11, 21), (33, 18), (18, 37), (35, 35), (23, 10), (26, 36)): p.circle(x, y, 2, INK)
    p.poly([(31, 47), (43, 28), (47, 31), (36, 47)], GOLD); p.poly([(43, 28), (47, 31), (47, 24)], CREAM); p.circle(45, 27, 0, INK)


@art('frogs-lily-pads', 'Frogs Switching Lily Pads', BLUE)
def _(p):
    for k in range(5): x = (5, 15, 24, 33, 43)[k]; p.ell((x - 4, 34, x + 3, 40), DGRN)
    def frog(x, c, s): p.ell((x - 4, 26, x + 3, 36), c); p.rect((x + 2 * s - 1, 24, x + 2 * s, 26), c); p.rect((x + 2 * s, 27, x + 2 * s, 28), INK); p.rect((x - 4, 35, x + 3, 36), c)
    frog(5, LGRN, 1); frog(15, LGRN, 1); frog(33, ORG, -1); frog(43, ORG, -1); p.arc((15, 12, 33, 38), 190, 350, WHT, 2); p.poly([(28, 20), (36, 20), (32, 26)], WHT)
    for x, y in ((6, 8), (30, 5), (38, 44), (10, 44)): p.rect((x, y, x + 5, y), SKY)
    p.ell((18, 4, 24, 8), DGRN); p.ell((40, 10, 47, 14), DGRN)


# ---- old riddles ----
@art('wolf-goat-cabbage', 'Wolf, Goat and Cabbage', SKY)
def _(p):
    p.rect((0, 26, 47, 47), BLUE); p.poly([(0, 22), (11, 22), (15, 47), (0, 47)], GRN); p.poly([(47, 20), (38, 21), (35, 36), (47, 40)], GRN)
    p.poly([(13, 32), (44, 32), (39, 40), (18, 40)], BRN); p.ell((17, 22, 28, 33), DGREY); p.poly([(18, 24), (17, 17), (21, 22)], DGREY); p.poly([(24, 22), (27, 17), (27, 24)], DGREY); p.eyes(22, 26, 3, 1, YEL); p.rect((21, 29, 23, 30), INK)
    p.ell((31, 21, 41, 33), WHT); p.poly([(33, 22), (30, 15), (35, 20)], TAN); p.poly([(37, 20), (42, 15), (39, 22)], TAN); p.eyes(36, 26, 3, 1, INK); p.rect((35, 30, 37, 31), PINK)
    p.circle(6, 24, 5, LGRN); p.line([(6, 20), (6, 28)], DGRN); p.line([(3, 22), (6, 25), (9, 22)], DGRN); p.cloud(10, 8); p.cloud(37, 7); p.rect((20, 44, 28, 44), SKY)


@art('three-jugs', 'Three Jugs of Water', CREAM)
def _(p):
    p.rect((0, 40, 47, 47), BRN)
    for x, w, h, f in ((2, 16, 33, 20), (21, 12, 24, 24), (36, 9, 16, 4)):
        p.rect((x, 40 - h, x + w, 40), TEAL); p.rect((x + 2, 40 - h, x + w - 2, 38), WHT); p.rect((x + 2, 39 - f + 3, x + w - 2, 38), SKY)
        for y in range(35, 42 - h, -5): p.rect((x + 2, y, x + 4, y), TEAL)
    say(p, 8, 43 - 1, '8', WHT); say(p, 26, 42, '5', WHT); say(p, 39, 42, '3', WHT)
    p.arc((16, 4, 34, 24), 200, 340, RED, 2); p.poly([(29, 9), (36, 9), (33, 15)], RED)


@art('false-coin-scale', 'Find the False Coin', DGRN)
def _(p):
    p.rect((10, 42, 37, 45), DGOLD); p.rect((23, 9, 24, 42), DGOLD); p.line([(6, 9), (41, 15)], GOLD, 3); p.circle(24, 10, 3, GOLD)
    for x, y in ((7, 10), (40, 15)): p.line([(x, y), (x - 6, y + 13)], CREAM); p.line([(x, y), (x + 6, y + 13)], CREAM); p.chord((x - 8, y + 6, x + 8, y + 20), 0, 180, GOLD)
    for x, y in ((4, 20), (10, 20), (7, 16)): coin(p, x, y, 3, YEL, ORG)
    for x, y in ((37, 25), (43, 25)): coin(p, x, y, 3, YEL, ORG)
    coin(p, 40, 21, 3, LGREY, INK); coin(p, 31, 38, 3, YEL, ORG); coin(p, 16, 38, 3, YEL, ORG)


@art('seven-bridges', 'Seven Bridges Walk', LGRN)
def _(p):
    p.rect((0, 13, 47, 34), BLUE); p.ell((3, 16, 25, 31), GRN); p.poly([(47, 14), (36, 18), (34, 24), (36, 30), (47, 33)], GRN)
    for x0, y0, x1, y1 in ((9, 12, 9, 19), (18, 12, 18, 19), (9, 28, 9, 35), (18, 28, 18, 35), (23, 23, 36, 23), (41, 12, 41, 18), (41, 30, 41, 35)): p.line([(x0, y0), (x1, y1)], BRN, 4)
    for x, y, c in ((4, 3, RED), (13, 5, ORG), (30, 4, RED), (39, 3, ORG), (6, 40, ORG), (25, 41, RED), (36, 39, ORG), (11, 21, RED), (41, 22, ORG)): p.rect((x, y + 2, x + 4, y + 5), CREAM); p.poly([(x - 1, y + 2), (x + 5, y + 2), (x + 2, y - 1)], c)


@art('four-color-map', 'Four-Color Map', WHT)
def _(p):
    p.rect((0, 0, 47, 47), INK)
    for pts, c in (([(1, 1), (20, 1), (15, 13), (1, 17)], RED), ([(22, 1), (46, 1), (46, 13), (32, 17), (17, 13)], YEL), ([(1, 19), (15, 15), (19, 27), (10, 33), (1, 30)], GRN), ([(17, 15), (31, 19), (30, 30), (21, 27)], BLUE), ([(33, 19), (46, 15), (46, 33), (32, 31)], RED),
                   ([(1, 32), (10, 35), (14, 46), (1, 46)], YEL), ([(12, 34), (20, 29), (29, 32), (27, 46), (16, 46)], RED), ([(31, 33), (46, 35), (46, 46), (29, 46)], GRN)): p.poly(pts, c)


@art('nine-dots', 'Nine Dots, Four Lines', NAVY)
def _(p):
    for a, b, c, d, k in ((10, 40, 10, 4, CORAL), (10, 4, 46, 40, SKY), (46, 41, 10, 41, LGRN), (10, 40, 34, 16, WHT)): p.line([(a, b), (c, d)], k, 2)
    for c in range(3):
        for r in range(3): p.circle(10 + c * 12, 16 + r * 12, 3, YEL)


@art('two-hourglasses', 'Two Hourglasses Riddle', LPURP)
def _(p):
    p.rect((0, 39, 47, 47), PURP)
    for x, w, t, f in ((13, 9, 5, 9), (36, 7, 15, 4)):
        m = (t + 39) // 2; p.rect((x - w - 1, t, x + w + 1, t + 2), BRN); p.rect((x - w - 1, 38, x + w + 1, 40), BRN); p.poly([(x - w, t + 3), (x + w, t + 3), (x + 1, m), (x + w, 37), (x - w, 37), (x - 1, m)], WHT)
        p.poly([(x - w + 4, m - f), (x + w - 4, m - f), (x, m)], ORG); p.poly([(x, 30 if w > 8 else 33), (x + w - 1, 37), (x - w + 1, 37)], ORG); p.rect((x, m, x, 36), ORG)
    say(p, 10, 42, '7', WHT); say(p, 34, 42, '4', WHT)


@art('three-switches', 'Three Switches, One Bulb', TEAL)
def _(p):
    p.rect((23, 0, 24, 6), INK); p.rect((20, 6, 27, 11), DGREY); p.circle(M, 17, 8, YEL); p.line([(21, 16), (23, 19), (25, 19), (27, 16)], ORG)
    for a in (200, 160, 130, 50, 20, -20): x, y = math.cos(math.radians(a)), math.sin(math.radians(a)); p.line([(24 + 11 * x, 17 + 11 * y), (24 + 15 * x, 17 + 15 * y)], YEL)
    for k, up in enumerate((0, 1, 0)): x = 5 + k * 14; p.rrect((x, 30, x + 9, 45), 1, WHT); p.rect((x + 3, 33, x + 6, 42), LGREY); p.rect((x + 3, 33 if up else 38, x + 6, 37 if up else 42), RED if up else INK)


@art('two-doors-guards', 'Two Doors and Two Guards', GREY)
def _(p):
    p.rect((0, 41, 47, 47), DGREY)
    for x, c, d in ((3, RED, DRED), (27, BLUE, NAVY)): p.chord((x, 4, x + 17, 26), 180, 360, CREAM); p.rect((x, 15, x + 17, 40), CREAM); p.chord((x + 2, 7, x + 15, 27), 180, 360, c); p.rect((x + 2, 16, x + 15, 40), c); p.rect((x + 4, 15, x + 7, 21), d); p.rect((x + 10, 15, x + 13, 21), d); p.circle(x + 12, 29, 1, YEL)
    for x, c in ((8, GOLD), (39, GOLD)): p.rect((x - 4, 34, x + 4, 45), INK); p.circle(x, 30, 4, CREAM); p.chord((x - 4, 24, x + 4, 34), 180, 360, c); p.rect((x - 2, 30, x - 2, 31), INK); p.rect((x + 2, 30, x + 2, 31), INK)
    p.line([(23, 46), (23, 21)], BRN, 1); p.line([(24, 46), (24, 21)], BRN, 1); p.poly([(21, 21), (26, 21), (24, 15)], WHT)


@art('torch-and-bridge', 'Bridge and Torch Riddle', NAVY)
def _(p):
    stars = ((5, 5), (17, 3), (29, 7), (42, 4)); p.spots(stars, YEL, 1, 1); p.poly([(0, 30), (8, 30), (12, 47), (0, 47)], DGREY); p.poly([(47, 30), (39, 30), (35, 47), (47, 47)], DGREY); p.rect((12, 43, 36, 47), BLUE)
    p.arc((-4, 6, 51, 36), 20, 160, TAN, 3)
    for x in range(7, 42, 5): y = 20 + 15 * (1 - ((x - 24) / 27.5) ** 2) ** .5; p.rect((x, y - 9, x, y), TAN)
    p.arc((-4, -3, 51, 27), 20, 160, TAN, 1)
    for x, c in ((17, RED), (28, GRN)): p.rect((x - 2, 23, x + 2, 33), c); p.circle(x, 20, 3, CREAM)
    p.line([(31, 27), (35, 22)], BRN, 2); p.circle(36, 18, 3, ORG); p.circle(36, 19, 1, YEL)
    for x, c in ((3, PURP),): p.rect((x - 2, 20, x + 2, 29), c); p.circle(x, 17, 3, CREAM)


@art('snail-in-well', 'Snail Climbing a Well', LGRN)
def _(p):
    p.rect((0, 12, 47, 47), BRN); p.rect((6, 7, 41, 47), GREY)
    for y in range(7, 47, 5):
        p.rect((6, y, 41, y), DGREY)
        for x in range(9 + (y % 2) * 4, 42, 8): p.rect((x, y, x, y + 4), DGREY)
    p.rect((14, 7, 33, 47), INK); p.rect((14, 40, 33, 47), BLUE); p.rect((4, 5, 43, 9), LGREY); p.rect((14, 5, 33, 9), LGRN); p.rect((14, 9, 33, 9), INK)
    p.rect((14, 18, 17, 34), ORG); p.ell((15, 13, 22, 20), ORG); p.circle(22, 27, 6, CORAL); p.circle(22, 27, 3, CREAM); p.line([(19, 14), (22, 10)], ORG); p.line([(21, 16), (25, 13)], ORG); p.rect((19, 16, 19, 16), INK)
    for y in range(12, 40, 4): p.rect((31, y, 33, y), YEL)


@art('sphinx-riddle', 'Riddle of the Sphinx', SKY)
def _(p):
    p.circle(8, 8, 5, YEL); p.rect((0, 38, 47, 47), GOLD); p.poly([(28, 38), (40, 14), (47, 28), (47, 38)], ORG); p.ell((16, 24, 44, 44), TAN); p.rect((8, 36, 44, 42), TAN); p.rect((4, 38, 20, 42), TAN)
    p.poly([(12, 8), (26, 8), (32, 31), (6, 31)], BLUE)
    for y in (13, 18, 23, 28): p.rect((9 if y < 20 else 7, y, 29 if y < 20 else 31, y + 1), YEL)
    p.rrect((13, 10, 25, 27), 3, TAN); p.eyes(19, 17, 3, 1, INK); p.rect((16, 23, 22, 23), DRED); p.rect((18, 27, 20, 32), DBRN); p.rect((12, 7, 26, 10), YEL); p.rect((40, 33, 44, 37), TAN)
    for x in (8, 12, 16): p.rect((x, 40, x, 42), DBRN)


# ---- mazes ----
@art('ball-maze-box', 'Tilting Ball Maze', BRN)
def _(p):
    p.rect((3, 3, 44, 44), TAN)
    for a in ((3, 12, 14, 13), (22, 3, 23, 20), (22, 19, 33, 20), (12, 21, 13, 34), (12, 27, 24, 28), (33, 9, 34, 20), (30, 28, 44, 29), (21, 36, 22, 44), (30, 35, 31, 40)): p.rect(a, DBRN)
    for x, y in ((17, 7), (7, 19), (39, 23), (18, 23), (27, 33), (8, 39), (29, 14)): p.circle(x, y, 2, INK)
    p.circle(8, 8, 3, LGREY); p.rect((7, 6, 7, 7), WHT); p.rect((36, 34, 43, 43), GRN); p.circle(40, 38, 2, YEL); p.circle(0, 24, 2, RED); p.circle(24, 47, 2, RED)


@art('hedge-maze', 'Garden Hedge Maze', CREAM)
def _(p):
    for k, c in ((0, 1), (8, 1), (16, 1)): p.rect((k, k, 47 - k, 47 - k), DGRN); p.rect((k + 4, k + 4, 43 - k, 43 - k), CREAM)
    p.rect((21, 44, 26, 47), CREAM); p.rect((8, 21, 11, 26), CREAM); p.rect((21, 16, 26, 19), CREAM); p.rect((4, 12, 7, 15), DGRN); p.rect((36, 33, 43, 36), DGRN); p.rect((12, 30, 15, 33), DGRN); p.rect((29, 12, 32, 15), DGRN)
    for x, y in ((2, 2), (15, 1), (33, 2), (45, 14), (46, 32), (2, 30), (12, 45), (36, 45), (9, 14), (38, 22), (26, 9), (17, 37), (30, 38), (18, 22), (30, 27)): p.spots(((x, y),), LGRN, 2, 2)
    p.circle(M, 24, 3, SKY); p.rect((23, 20, 24, 24), WHT)
    for x, y in ((17, 9), (46, 7), (1, 20), (30, 45)): p.rect((x, y, x + 1, y + 1), RED)


@art('round-maze', 'Round Maze', YEL)
def _(p):
    for r, g in ((22, 90), (17, 300), (12, 150), (7, 20)):
        w = 500 // r // 2; p.arc((24 - r, 24 - r, 23 + r, 23 + r), g + w, g - w, PURP, 2)
    for a, r0, r1 in ((40, 17, 22), (200, 12, 17), (330, 7, 12), (120, 7, 12), (250, 17, 22)): c, s = math.cos(math.radians(a)), math.sin(math.radians(a)); p.line([(23.5 + r0 * c, 23.5 + r0 * s), (23.5 + r1 * c, 23.5 + r1 * s)], PURP, 2)
    p.star(24, 24, 5, RED); p.rect((22, 44, 25, 47), YEL); p.circle(24, 44, 2, BLUE)


@art('spiral-maze', 'Square Spiral Maze', TEAL)
def _(p):
    k = 0; pts = [(2, 47), (2, 2), (45, 2), (45, 45), (9, 45), (9, 9), (38, 9), (38, 38), (16, 38), (16, 16), (31, 16), (31, 31), (23, 31), (23, 23)]
    for i in range(1, len(pts)): (a, b), (c, d) = pts[i - 1], pts[i]; p.rect((min(a, c) - 1, min(b, d) - 1, max(a, c) + 1, max(b, d) + 1), NAVY)
    p.rect((26, 26, 28, 28), YEL); p.rect((5, 43, 6, 46), CORAL); p.rect((5, 6, 6, 42), CORAL); p.rect((5, 5, 20, 6), CORAL); p.poly([(20, 2), (20, 9), (25, 5)], CORAL); p.rect((26, 20, 28, 25), YEL); p.rect((19, 20, 28, 21), YEL)


@art('mouse-cheese-maze', 'Mouse and Cheese Maze', LPINK)
def _(p):
    W = PURP
    for a in ((0, 0, 47, 1), (0, 46, 47, 47), (0, 0, 1, 47), (46, 0, 47, 47), (14, 0, 15, 13), (1, 24, 14, 25), (14, 24, 15, 36), (24, 12, 25, 36), (24, 12, 36, 13), (36, 22, 37, 36), (24, 35, 37, 36)): p.rect(a, W)
    p.ell((3, 5, 11, 13), GREY); p.circle(4, 5, 2, GREY); p.circle(10, 5, 2, GREY); p.rect((5, 8, 5, 9), INK); p.rect((9, 8, 9, 9), INK); p.rect((7, 11, 7, 12), DPINK); p.line([(7, 13), (7, 20)], GREY)
    p.poly([(27, 31), (35, 24), (35, 31)], GOLD); p.rect((27, 28, 35, 33), GOLD); p.circle(31, 30, 1, DGOLD); p.rect((33, 27, 34, 28), DGOLD)
    for x, y in ((19, 18), (19, 24), (19, 30), (19, 36), (20, 41), (26, 41), (32, 41), (38, 41), (41, 36), (41, 30), (41, 24), (40, 18), (34, 18), (19, 12), (19, 7), (13, 18)): p.rect((x, y, x + 1, y + 1), DPINK)


# ---- jigsaws and cut-up shapes ----
@art('last-missing-piece', 'Last Missing Piece', GOLD)
def _(p):
    p.rect((1, 1, 38, 38), BRN); jigsaw(p, 2, 2, 3, 3, 12, lambda c, r: ((SKY, LBLUE), (SKY, LBLUE), (GRN, LGRN))[r][(c + r) % 2], {(2, 2)}); p.circle(10, 10, 4, YEL); p.poly([(13, 26), (19, 17), (25, 26)], RED); p.rect((15, 26, 23, 31), WHT); p.rect((18, 28, 20, 31), BRN)
    p.rect((33, 33, 44, 44), GRN); p.circle(38, 32, 2, GRN); p.circle(32, 38, 2, GRN); p.circle(39, 39, 2, RED); p.circle(39, 39, 0, YEL)


@art('edge-pieces-first', 'Edge Pieces First', BRN)
def _(p):
    inside = {(c, r) for c in range(1, 4) for r in range(1, 4)}
    jigsaw(p, 2, 2, 5, 5, 9, lambda c, r: (SKY if (c + r) % 2 else BLUE) if r < 3 else (GRN if (c + r) % 2 else DGRN), inside)
    for x, y, c in ((16, 16, YEL), (27, 20, GRN), (18, 27, SKY)): p.rect((x, y, x + 5, y + 5), c); p.circle(x + 3, y - 1, 1, c); p.circle(x + 7, y + 3, 1, c)


@art('round-jigsaw', 'Round Jigsaw', NAVY)
def _(p):
    p.circle(M, 23.5, 22, YEL); cs = (RED, ORG, GRN, TEAL, BLUE, PURP)
    for k, c in enumerate(cs): p.d.pieslice((1, 1, 46, 46), k * 60, k * 60 + 60, fill=rgb(c))
    for k, c in enumerate(cs): a = math.radians(k * 60 + 60 - 9); p.circle(23.5 + 16 * math.cos(a + .3), 23.5 + 16 * math.sin(a + .3), 2, c)
    p.circle(M, 23.5, 9, YEL); p.circle(M, 23.5, 9, YEL); p.eyes(M, 21, 3.5, 2); p.smile(M, 26, 4)


@art('elephant-jigsaw', 'Wooden Elephant Jigsaw', LGRN)
def _(p):
    p.rect((0, 41, 47, 47), DGRN); p.ell((13, 10, 45, 36), LGREY); p.ell((3, 8, 24, 30), SKY); p.poly([(3, 18), (9, 24), (8, 36), (3, 40), (0, 36), (3, 33)], SKY); p.ell((13, 8, 27, 29), PINK); p.rect((15, 30, 22, 42), GOLD); p.rect((34, 28, 42, 42), CORAL)
    p.chord((13, 10, 45, 36), -75, 55, CORAL); p.rect((29, 11, 33, 35), LGREY); p.circle(34, 18, 3, LGREY); p.circle(33, 29, 3, CORAL); p.circle(18, 31, 2, LGREY); p.eyes(9, 17, 0, 2); p.line([(44, 22), (47, 29)], CORAL, 2)


@art('world-map-jigsaw', 'World Map Jigsaw', SKY)
def _(p):
    jigsaw(p, 0, 0, 4, 4, 12, lambda c, r: BLUE if (c + r) % 2 else SKY)
    for pts, c in (([(1, 8), (14, 5), (18, 9), (12, 17), (9, 22), (4, 14)], GRN), ([(11, 24), (17, 27), (15, 36), (12, 42), (10, 32)], YEL), ([(21, 8), (28, 6), (28, 14), (21, 16)], PURP), ([(20, 18), (30, 18), (32, 24), (27, 36), (24, 36), (23, 26), (19, 24)], ORG), ([(29, 5), (45, 6), (46, 13), (40, 21), (36, 25), (34, 18), (29, 15)], RED), ([(37, 31), (45, 31), (46, 38), (38, 39)], CORAL), ([(6, 45), (41, 45), (44, 47), (3, 47)], WHT)): p.poly(pts, c)


@art('tangram-cat', 'Tangram Cat', CREAM)
def _(p):
    p.poly([(7, 2), (7, 14), (13, 8)], RED); p.poly([(19, 2), (19, 14), (13, 8)], ORG); p.poly([(13, 8), (20, 15), (13, 22), (6, 15)], YEL)
    p.poly([(13, 20), (28, 35), (13, 35)], TEAL); p.poly([(14, 22), (36, 44), (14, 44)], BLUE); p.poly([(13, 21), (13, 44), (36, 44)], BLUE); p.poly([(13, 22), (23, 12), (23, 32)], GRN); p.poly([(36, 44), (43, 37), (43, 23), (36, 30)], PURP)
    p.rect((10, 13, 11, 14), INK); p.rect((15, 13, 16, 14), INK)


@art('tangram-sailboat', 'Tangram Sailboat', LBLUE)
def _(p):
    p.rect((0, 42, 47, 47), BLUE); p.poly([(24, 1), (24, 27), (11, 14)], RED); p.poly([(24, 28), (11, 15), (11, 28)], ORG); p.poly([(26, 3), (26, 28), (38, 16)], YEL); p.poly([(26, 28), (38, 17), (38, 28)], PINK); p.poly([(3, 30), (16, 30), (16, 41), (14, 41)], GRN); p.rect((17, 30, 30, 41), PURP); p.poly([(31, 30), (44, 30), (33, 41), (31, 41)], TEAL); p.poly([(25, 1), (34, 3), (25, 6)], DRED)


@art('tangram-rabbit', 'Tangram Rabbit', LPURP)
def _(p):
    p.poly([(14, 15), (14, 5), (21, 0), (21, 10)], PINK); p.poly([(8, 14), (17, 14), (21, 20), (15, 26), (8, 21)], WHT); p.poly([(15, 14), (28, 27), (15, 27)], ORG); p.poly([(17, 28), (37, 28), (17, 47)], GRN); p.poly([(38, 28), (18, 47), (38, 47)], BLUE); p.poly([(39, 33), (45, 39), (39, 45)], YEL); p.poly([(15, 30), (15, 41), (8, 36)], RED); p.rect((11, 17, 12, 18), INK)


@art('heart-tangram', 'Heart Tangram', LBLUE)
def _(p):
    # Eight flat pieces laid out on a table.
    p.rect((0, 30, 47, 47), BRN)
    p.chord((2, 8, 23, 31), 180, 360, RED); p.poly([(1, 20), (12, 20), (12, 31)], ORG); p.chord((24, 8, 45, 31), 180, 360, ORG); p.poly([(35, 20), (46, 20), (35, 32)], RED)
    p.rect((24, 20, 34, 31), YEL); p.rect((13, 20, 23, 31), PINK); p.poly([(13, 32), (23, 32), (23, 43)], RED); p.poly([(24, 32), (34, 32), (24, 43)], ORG)


@art('t-puzzle', 'Four-Piece T Puzzle', NAVY)
def _(p):
    for y in range(4, 45):
        for x in (range(4, 44) if y < 18 else range(17, 31)):
            k = x + y; p.dot(x, y, NAVY if k in (21, 36) or (y > 17 and k == 50) else RED if k < 21 else YEL if k < 36 else SKY if y < 18 or k < 50 else GRN)


@art('missing-square', 'Missing Square Triangle', CREAM)
def _(p):
    for k in range(0, 48, 5): p.rect((k, 0, k, 47), TAN); p.rect((0, k, 47, k), TAN)
    p.poly([(1, 40), (24, 30), (24, 40)], TEAL); p.poly([(25, 30), (46, 12), (46, 30)], RED); p.rect((25, 31, 46, 35), GOLD); p.rect((38, 31, 46, 40), GRN); p.rect((25, 31, 37, 35), GOLD); p.rect((25, 36, 31, 40), GOLD); p.rect((32, 36, 37, 40), WHT); p.line([(32, 36), (37, 36), (37, 40), (32, 40), (32, 36)], INK); say(p, 11, 6, '?', INK, 3)


@art('kite-dart-tiles', 'Kite and Dart Tiles', NAVY)
def _(p):
    pt = lambda r, a: (23.5 + r * math.cos(math.radians(a - 90)), 23.5 + r * math.sin(math.radians(a - 90)))
    for k in range(5):
        a = k * 72; p.poly([pt(0, 0), pt(14, a), pt(15, a + 36), pt(14, a + 72)], ORG); p.poly([pt(14, a), pt(23, a - 24), pt(24, a), pt(23, a + 24)], SKY); p.poly([pt(15, a + 36), pt(23, a + 18), pt(20, a + 36), pt(23, a + 54)], YEL)
        p.line([pt(0, 0), pt(14, a)], NAVY); p.line([pt(14, a), pt(15, a + 36), pt(14, a + 72)], NAVY); p.line([pt(14, a), pt(23, a + 24)], NAVY); p.line([pt(14, a), pt(23, a - 24)], NAVY)


@art('fish-tiles', 'Fish That Fit Together', TEAL)
def _(p):
    for r in range(5):
        for c in range(-1, 4):
            x, y = c * 16 + (r % 2) * 8, r * 12 - 6; col = (ORG, YEL, RED)[(c + r) % 3]; p.poly([(x + 1, y + 6), (x + 6, y + 1), (x + 11, y + 6), (x + 15, y + 2), (x + 15, y + 10), (x + 11, y + 6), (x + 6, y + 11)], col); p.rect((x + 3, y + 5, x + 4, y + 6), INK)


# ---- pencil grids ----
@art('battleships', 'Battleships Puzzle', NAVY)
def _(p):
    at = grid(p, 6, 6, 5, 5, BLUE, LBLUE)
    for c, r, n, v in ((0, 0, 3, 0), (4, 1, 2, 1), (1, 3, 1, 0), (3, 5, 3, 0)):
        x, y = at(c, r); w, h = (n * 7 - 2, 5) if not v else (5, n * 7 - 2); p.rrect((x, y, x + w, y + h), 2, INK); [p.rect((x + 2 + (0 if v else k * 7), y + 2 + (k * 7 if v else 0), x + 3 + (0 if v else k * 7), y + 3 + (k * 7 if v else 0)), GREY) for k in range(n)]
    for c, r in ((4, 0), (2, 2), (5, 4), (0, 5)): x, y = at(c, r); p.line([(x + 1, y + 2), (x + 3, y + 1), (x + 4, y + 2)], BLUE); p.line([(x + 1, y + 4), (x + 3, y + 3), (x + 4, y + 4)], BLUE)
    for k, n in enumerate((3, 1, 1, 1, 0, 3)): p.rect((1, 6 + k * 7, 3, 11 + k * 7), (WHT, YEL, ORG, CORAL)[n])


@art('flags-and-mines', 'Flags and Mines', DGREY)
def _(p):
    at = grid(p, 5, 8, 1, 1, DGREY, LGREY)
    for c, r in ((0, 0), (1, 0), (2, 0), (0, 1), (1, 1), (0, 2), (4, 3), (4, 4), (3, 4)): box(p, at, c, r, 8, WHT)
    flag = lambda c, r: (lambda x, y: (p.rect((x + 3, y + 1, x + 3, y + 6), INK), p.poly([(x + 4, y + 1), (x + 7, y + 2), (x + 4, y + 4)], RED), p.rect((x + 2, y + 7, x + 5, y + 7), INK)))(*at(c, r))
    for c, r in ((3, 1), (1, 3)): flag(c, r)
    x, y = at(3, 3); box(p, at, 3, 3, 8, RED); p.circle(x + 4, y + 4, 2, INK); p.line([(x + 1, y + 1), (x + 7, y + 7)], INK); p.line([(x + 7, y + 1), (x + 1, y + 7)], INK)
    for c, r, ch, k in ((2, 0, '1', BLUE), (2, 1, '1', BLUE), (1, 2, '1', BLUE), (0, 2, '1', BLUE), (2, 2, '3', DRED), (4, 4, '1', BLUE), (3, 4, '1', BLUE), (4, 3, '1', BLUE)): box(p, at, c, r, 8, WHT); mid(p, at, c, r, 8, ch, k)


@art('lights-out', 'Turn Off All the Lights', INK)
def _(p):
    on = {(2, 1), (1, 2), (2, 2), (3, 2), (2, 3), (0, 0), (4, 4), (0, 4)}
    for r in range(5):
        for c in range(5):
            x, y = 1 + c * 9 + (c > 0), 1 + r * 9 + (r > 0); k = (c, r) in on; p.rrect((x, y, x + 7, y + 7), 2, ORG if k else DPURP); p.rect((x + 2, y + 2, x + 5, y + 5), YEL if k else PURP)


@art('color-flood', 'Color Flood Grid', DBRN)
def _(p):
    g = ('RRRYBBGG', 'RYRRYBGB', 'RRGRYYBB', 'YGGRRPPB', 'YYGBRPGG', 'BYBBRRPG', 'BBYPPRRY', 'GBBPYYRR'); cs = dict(R=RED, Y=YEL, B=BLUE, G=GRN, P=PINK)
    for r, row in enumerate(g):
        for c, ch in enumerate(row): p.rect((2 + c * 5 + c // 2, 2 + r * 5 + r // 2, 6 + c * 5 + c // 2, 6 + r * 5 + r // 2), cs[ch])


@art('honeycomb-numbers', 'Honeycomb Numbers', BRN)
def _(p):
    hexa = lambda x, y, c: p.poly([(x - 5, y - 4), (x, y - 7), (x + 5, y - 4), (x + 5, y + 3), (x, y + 6), (x - 5, y + 3)], c)
    for q, r, ch in ((0, 0, '5'), (1, 0, '4'), (-1, 0, '1'), (0, -1, '6'), (1, -1, '3'), (-1, 1, '7'), (0, 1, '2')):
        x, y = 24 + q * 13 + r * 6.5, 24 + r * 12; x = round(x); hexa(x, y, YEL if (q, r) != (0, 0) else ORG); say(p, x - 1, y - 2, ch, INK)
    for x, y in ((11, 0), (37, 0), (11, 48), (37, 48), (-1, 24), (48, 24)) : hexa(x, y, GOLD)
    p.ell((38, 4, 45, 9), INK); p.rect((41, 4, 42, 9), YEL); p.ell((39, 0, 44, 4), WHT)


@art('killer-sudoku', 'Killer Sudoku Cages', INK)
def _(p):
    cage = ('AABB', 'CDDB', 'CEEF', 'GGFF'); cs = dict(A=PINK, B=YEL, C=SKY, D=LGRN, E=PINK, F=SKY, G=YEL); at = grid(p, 4, 10, 1, 1, INK, lambda c, r: cs[cage[r][c]])
    for r in range(4):
        for c in range(4):
            x, y = at(c, r)
            if c < 3 and cage[r][c] == cage[r][c + 1]: p.rect((x + 10, y, x + 10, y + 9), cs[cage[r][c]])
            if r < 3 and cage[r][c] == cage[r + 1][c]: p.rect((x, y + 10, x + 9, y + 10), cs[cage[r][c]])
    for c, r, ch in ((0, 0, '1'), (1, 0, '2'), (3, 1, '2'), (2, 1, '1'), (0, 2, '2'), (3, 2, '3'), (1, 3, '3'), (2, 3, '2')): mid(p, at, c, r, 10, ch, INK)


@art('diagonal-sudoku', 'Diagonal Sudoku', NAVY)
def _(p):
    at = grid(p, 4, 10, 1, 1, NAVY, lambda c, r: ORG if c == r else SKY if c + r == 3 else WHT); p.rect((23, 1, 24, 45), NAVY)
    p.rect((1, 23, 45, 24), NAVY)
    for r, row in enumerate(('1234', '3412', '4321', '2143')):
        for c, ch in enumerate(row):
            if (c, r) not in ((1, 0), (2, 1), (0, 3), (3, 2)): mid(p, at, c, r, 10, ch, NAVY)


@art('fruit-sudoku', 'Fruit Sudoku', BRN)
def _(p):
    at = grid(p, 4, 10, 1, 1, BRN, CREAM); p.rect((23, 1, 24, 45), BRN); p.rect((1, 23, 45, 24), BRN)
    for r, row in enumerate(('AOGB', 'GBAO', 'BGOA', 'OAB?')):
        for c, ch in enumerate(row):
            x, y = at(c, r)
            if ch == 'A': p.ell((x + 1, y + 2, x + 8, y + 9), RED); p.rect((x + 4, y, x + 5, y + 2), GRN)
            elif ch == 'O': p.ell((x + 1, y + 1, x + 8, y + 8), ORG); p.rect((x + 4, y + 1, x + 5, y + 1), GRN)
            elif ch == 'G': [p.rect((x + a, y + b, x + a + 2, y + b + 2), PURP) for a, b in ((1, 2), (4, 2), (7, 2), (2, 5), (5, 5), (4, 7))]; p.rect((x + 4, y, x + 5, y + 1), GRN)
            elif ch == 'B': p.line([(x + 2, y + 1), (x + 3, y + 6), (x + 8, y + 7)], YEL, 3); p.rect((x + 1, y, x + 2, y + 1), DBRN)
            else: say(p, x + 3, y + 3, '?', INK)


@art('samurai-sudoku', 'Samurai Sudoku', CREAM)
def _(p):
    for x, y, c in ((0, 0, RED), (28, 0, BLUE), (0, 28, GRN), (28, 28, GOLD), (14, 14, PURP)):
        p.rect((x + 1, y + 1, x + 18, y + 18), c)
    for x, y in ((0, 0), (28, 0), (0, 28), (28, 28), (14, 14)):
        for r in range(3):
            for c in range(3):
                a, b = x + 2 + c * 6, y + 2 + r * 6; p.rect((a, b, a + 4, b + 4), WHT); h = (c * 2 + r * 3 + x + y) % 4; p.rect((a + h % 3 + (h == 3), b + (h * 2) % 5, a + h % 3 + (h == 3), b + (h * 2) % 5), INK); p.rect((a + 4 - h, b + 4 - h % 3, a + 4 - h, b + 4 - h % 3), INK)


@art('arrow-word', 'Arrow-Word Puzzle', INK)
def _(p):
    at = grid(p, 5, 8, 1, 1, INK, WHT)
    def clue(c, r, k, way):
        box(p, at, c, r, 8, k); x, y = at(c, r)
        p.poly([(x + 3, y + 1), (x + 3, y + 6), (x + 6, y + 3), (x + 6, y + 4)] if way == 'r' else [(x + 1, y + 3), (x + 6, y + 3), (x + 4, y + 6), (x + 3, y + 6)], INK)
    for c, r, k, way in ((0, 0, CORAL, 'r'), (0, 1, SKY, 'r'), (4, 0, YEL, 'd'), (0, 3, YEL, 'r'), (2, 2, CORAL, 'r'), (0, 4, SKY, 'r'), (1, 2, LGRN, 'd')): clue(c, r, k, way)
    for c, r, ch in ((1, 0, 'S'), (2, 0, 'U'), (3, 0, 'N'), (1, 3, 'O'), (2, 3, 'W'), (3, 3, 'L'), (1, 1, 'O')): mid(p, at, c, r, 8, ch, NAVY)


@art('color-by-number-parrot', 'Color by Number Parrot', WHT)
def _(p):
    p.ell((13, 3, 33, 23), INK); p.ell((14, 4, 32, 22), RED); p.poly([(13, 14), (33, 14), (38, 32), (28, 45), (16, 38)], INK); p.poly([(15, 15), (31, 15), (36, 31), (28, 43), (18, 36)], WHT); p.poly([(15, 15), (23, 15), (24, 40), (18, 36)], RED); p.poly([(24, 20), (33, 20), (36, 31), (30, 36)], WHT)
    p.line([(24, 15), (25, 41)], INK); p.line([(25, 28), (36, 28)], INK); p.poly([(13, 9), (4, 13), (8, 20), (14, 17)], INK); p.poly([(13, 11), (6, 14), (9, 18), (14, 16)], GOLD); p.circle(19, 11, 3, WHT); p.rect((18, 10, 19, 11), INK); say(p, 27, 18, '2', BLUE); say(p, 28, 31, '3', BLUE); p.rect((0, 43, 47, 45), BRN)
    for k, c in enumerate((RED, BLUE, GRN)): p.circle(42, 6 + k * 11, 4, c); say(p, 41, 4 + k * 11, str(k + 1), WHT)


@art('word-ladder', 'Word Ladder', SKY)
def _(p):
    p.rect((3, 0, 5, 47), BRN); p.rect((42, 0, 44, 47), BRN)
    for r, w in enumerate(('CAT', 'COT', 'COG', 'DOG')):
        y = 1 + r * 12; p.rect((3, y + 4, 44, y + 6), BRN)
        for c, ch in enumerate(w): x = 8 + c * 11; p.rect((x, y, x + 9, y + 10), YEL if (r, c) in ((1, 1), (2, 2), (3, 0)) else CREAM); say(p, x + 3, y + 3, ch, NAVY)


@art('word-snake', 'Word Snake', CREAM)
def _(p):
    path = [(5, 8), (41, 8), (41, 22), (7, 22), (7, 36), (36, 36)]
    for i in range(1, 6): (a, b), (c, d) = path[i - 1], path[i]; p.rect((min(a, c) - 4, min(b, d) - 4, max(a, c) + 4, max(b, d) + 4), GRN)
    for k, ch in enumerate('SNAKES'): say(p, 4 + k * 7, 6, ch, WHT)
    for k, ch in enumerate('SPIDER'): say(p, 39 - k * 7, 20, ch, YEL)
    for k, ch in enumerate('RAT'): say(p, 6 + k * 7, 34, ch, WHT)
    p.ell((32, 29, 46, 43), GRN); p.eyes(41, 33, 0, 2); p.line([(44, 39), (47, 41)], RED, 1)


@art('missing-letter', 'Missing Letter Word', LBLUE)
def _(p):
    p.circle(M, 15, 10, YEL); p.smile(M, 17, 4); p.rect((19, 12, 20, 14), INK); p.rect((27, 12, 28, 14), INK)
    for a in range(0, 360, 45): c, s = math.cos(math.radians(a)), math.sin(math.radians(a)); p.line([(23.5 + 12 * c, 15 + 12 * s), (23.5 + 15 * c, 15 + 15 * s)], ORG, 2)
    for x, ch, c in ((2, 'S', WHT), (17, '?', CORAL), (32, 'N', WHT)): p.rect((x, 32, x + 13, 46), NAVY); p.rect((x + 1, 33, x + 12, 45), c); say(p, x + 4, 34, ch, NAVY, 2)


@art('anagram-tiles', 'Anagram Tiles', DGRN)
def _(p):
    p.rect((0, 24, 47, 47), TEAL)
    for x, y, ch in ((0, 4, 'P'), (17, 8, 'A'), (34, 3, 'M')): p.rect((x, y, x + 13, y + 12), CREAM); say(p, x + 4, y + 1, ch, DBRN, 2)
    for x, ch in ((0, 'M'), (17, 'A'), (34, 'P')): p.rect((x, 35, x + 13, 47), YEL); say(p, x + 4, 36, ch, DBRN, 2)
    p.poly([(20, 24), (27, 24), (27, 27), (30, 27), (23, 33), (17, 27), (20, 27)], CORAL)


@art('pigpen-cipher', 'Secret Shape Cipher', TAN)
def _(p):
    p.rect((3, 3, 44, 44), CREAM); p.rect((3, 3, 44, 4), BRN); p.rect((3, 43, 44, 44), BRN)
    for k in (15, 22): p.rect((k, 8, k, 27), NAVY)
    p.rect((8, 14, 29, 14), NAVY); p.rect((8, 21, 29, 21), NAVY)
    for k, ch in enumerate('ABCDEFGHI'): say(p, 10 + k % 3 * 7 - (k % 3 == 0), 8 + k // 3 * 7 + (k // 3 == 0) * 0, ch, RED) if k % 2 == 0 else p.rect((11 + k % 3 * 7, 10 + k // 3 * 7, 12 + k % 3 * 7, 11 + k // 3 * 7), BLUE)
    for x, s in ((7, 'rb'), (16, 'lrb'), (25, 'lb'), (34, 'rtb')):
        for e in s: p.rect({'l': (x, 33, x, 39), 'r': (x + 6, 33, x + 6, 39), 't': (x, 33, x + 6, 33), 'b': (x, 39, x + 6, 39)}[e], NAVY)
    p.rect((28, 36, 29, 36), RED); p.line([(34, 10), (41, 17), (34, 24)], GRN, 2)


@art('morse-message', 'Dots and Dashes Message', BRN)
def _(p):
    p.poly([(0, 6), (47, 2), (47, 16), (0, 20)], CREAM)
    for x, w in ((3, 1), (7, 1), (11, 1), (16, 4), (23, 4), (30, 4), (37, 1), (41, 1), (45, 1)): y = 13 - x * 4 // 47; p.rect((x, y - 1, x + w, y), NAVY)
    p.rect((5, 38, 42, 44), DBRN); p.rect((9, 35, 14, 38), GOLD); p.rect((34, 34, 37, 38), GOLD); p.line([(11, 33), (40, 29)], GOLD, 3); p.circle(38, 27, 4, INK); p.rect((20, 33, 23, 38), GREY); p.line([(5, 41), (0, 36)], RED, 1)


# ---- look again ----
@art('match-the-shadow', 'Match the Shadow', CREAM)
def _(p):
    p.rect((0, 24, 47, 47), LPURP)
    def duck(x, y, c, b): p.ell((x, y + 6, x + 12, y + 14), c); p.circle(x + 10, y + 4, 3, c); p.poly([(x + 13, y + 3), (x + 15, y + 5), (x + 12, y + 6)], b)
    def tree(x, y, c, b): p.poly([(x + 6, y), (x + 12, y + 11), (x, y + 11)], c); p.rect((x + 5, y + 11, x + 7, y + 14), b)
    def cup(x, y, c, b): p.rect((x, y + 2, x + 8, y + 13), c); p.arc((x + 5, y + 4, x + 12, y + 11), 270, 90, b, 2)
    duck(1, 4, YEL, ORG); tree(18, 4, GRN, BRN); cup(34, 4, RED, RED); cup(3, 28, INK, INK); duck(16, 28, INK, INK); tree(34, 28, INK, INK)


@art('odd-one-out', 'Odd One Out', TEAL)
def _(p):
    for r in range(3):
        for c in range(3):
            x, y = 2 + c * 15, 1 + r * 16; odd = (c, r) == (2, 1); p.poly([(x + 2, y + 1), (x + 6, y + 5), (x + 1, y + 7)], ORG); p.poly([(x + 11, y + 1), (x + 7, y + 5), (x + 12, y + 7)], ORG); p.ell((x + 1, y + 3, x + 12, y + 13), ORG); p.rect((x + 4, y + 7, x + 4, y + 8), INK); p.rect((x + 9, y + 7, x + 9, y + 8), INK); p.rect((x + 6, y + 10, x + 7, y + 10), PINK)
            if odd: p.rect((x + 3, y + 6, x + 5, y + 8), INK); p.rect((x + 8, y + 6, x + 10, y + 8), INK); p.rect((x + 6, y + 7, x + 7, y + 7), INK); p.rect((x + 4, y + 7, x + 4, y + 7), WHT); p.rect((x + 9, y + 7, x + 9, y + 7), WHT)


@art('finish-the-butterfly', 'Draw the Other Half', WHT)
def _(p):
    for k in range(0, 48, 6): p.rect((k, 0, k, 47), LBLUE); p.rect((0, k, 47, k), LBLUE)
    p.ell((2, 4, 24, 26), PURP); p.ell((6, 8, 18, 20), PINK); p.ell((5, 23, 24, 43), ORG); p.ell((10, 28, 19, 38), YEL); p.rect((24, 0, 47, 47), WHT)
    for k in range(24, 48, 6): p.rect((k, 0, k, 47), LBLUE)
    for k in range(0, 48, 6): p.rect((24, k, 47, k), LBLUE)
    p.arc((23, 4, 45, 26), 0, 360, INK, 1); p.arc((23, 23, 42, 43), 270, 40, INK, 1); p.rect((22, 10, 25, 42), INK); p.line([(23, 10), (17, 3)], INK); p.line([(24, 10), (30, 3)], INK); p.poly([(41, 37), (47, 41), (47, 47), (44, 47), (38, 41)], GOLD); p.poly([(38, 38), (42, 38), (39, 42)], TAN)


@art('how-many-triangles', 'How Many Triangles', GOLD)
def _(p):
    cs = (RED, WHT, SKY); h = 13; w = 7
    for r in range(3):
        for k in range(2 * r + 1):
            x, y = 24 - r * w + k * w, 4 + r * h; p.poly([(x - w, y + h), (x + w, y + h), (x, y)] if k % 2 == 0 else [(x - w, y), (x + w, y), (x, y + h)], (RED, WHT)[k % 2] if r != 1 else (SKY, WHT)[k % 2])
    for r in range(4): p.line([(24 - r * w, 4 + r * h), (24 + r * w, 4 + r * h)], NAVY); p.line([(24 - r * w, 4 + r * h), (24 - r * w + (3 - r) * 2 * w - (3 - r) * w, 43)], NAVY); p.line([(24 + r * w, 4 + r * h), (24 + r * w - (3 - r) * w, 43)], NAVY)


@art('impossible-triangle', 'Impossible Triangle', LPINK)
def _(p):
    a = 23.5
    P = lambda r, t: (23.5 + r * math.cos(math.radians(t)), 27 + r * math.sin(math.radians(t)))
    o = [(19, 2), (28, 2), (46, 34), (42, 42), (5, 42), (1, 34)]; i = [(23.5, 18), (31, 31), (16, 31)]
    p.poly(o, PURP); p.poly([(19, 2), (28, 2), (23.5, 10), (10, 34), (37, 34), (42, 42), (5, 42), (1, 34)], ORG); p.poly([(1, 34), (5, 42), (42, 42), (37, 34), (10, 34)], TEAL); p.poly([(19, 2), (1, 34), (5, 42), (23.5, 10), (37, 34), (32, 26), (28, 18)], ORG); p.poly([(28, 2), (46, 34), (42, 42), (23.5, 10), (19, 2)], PURP)
    p.poly([(23.5, 10), (10, 34), (37, 34)], TEAL); p.poly([(23.5, 10), (37, 34), (32, 34), (23, 19), (14, 34), (10, 34)], ORG); p.poly([(23.5, 19), (32, 34), (15, 34)], LPINK); p.poly([(5, 42), (10, 34), (37, 34), (42, 42)], TEAL)


@art('faces-or-vase', 'Two Faces or a Vase', INK)
def _(p):
    half = [(0, 2), (11, 2), (11, 6), (8, 9), (7, 15), (8, 18), (3, 24), (6, 26), (5, 28), (6, 30), (5, 32), (7, 36), (4, 40), (11, 43), (11, 45), (0, 45)]
    p.b.poly(half, GOLD); p.b.rect((0, 2, 11, 4), DGOLD); p.b.rect((0, 43, 11, 45), DGOLD); p.rect((22, 10, 25, 11), RED); p.rect((20, 12, 27, 13), RED); p.rect((22, 14, 25, 15), RED)


@art('cafe-wall', 'Crooked Wall Tiles', GREY)
def _(p):
    for r in range(6):
        o = (0, 2, 4, 2, 0, 2)[r]
        for x in range(-8 + o, 48, 12): p.rect((x, r * 8, x + 5, r * 8 + 6), INK); p.rect((x + 6, r * 8, x + 11, r * 8 + 6), (CREAM, ORG)[r % 2])


@art('which-line-longer', 'Which Line Is Longer', LGRN)
def _(p):
    for y, d, c in ((11, 1, RED), (24, -1, BLUE), (37, 1, PURP)):
        a, b = 9, 38; p.rect((a, y - 1, b, y), c)
        for x, s in ((a, -1), (b, 1)): p.line([(x, y - 1), (x - s * d * 5, y - 6)], INK, 2); p.line([(x, y), (x - s * d * 5, y + 5)], INK, 2)


@art('hidden-objects', 'Find the Hidden Objects', GOLD)
def _(p):
    p.rect((0, 32, 47, 47), BRN); p.rect((3, 5, 19, 19), BRN); p.rect((5, 7, 17, 17), SKY); p.poly([(5, 17), (11, 10), (17, 17)], GRN); p.rect((26, 12, 45, 33), RUST); p.rect((28, 14, 43, 20), DBRN); p.rect((28, 23, 43, 31), DBRN)
    for x, c, h in ((29, RED, 6), (32, TEAL, 5), (35, YEL, 6), (40, WHT, 4)): p.rect((x, 20 - h + 1, x + 2, 20), c)
    p.ell((4, 29, 22, 42), RED); p.rect((4, 34, 22, 40), RED); p.rect((6, 39, 8, 44), DBRN); p.rect((18, 39, 20, 44), DBRN); p.circle(36, 27, 3, CORAL); p.rect((34, 2, 37, 6), TEAL); p.poly([(31, 11), (40, 11), (38, 5), (33, 5)], YEL); p.line([(28, 42), (35, 42)], YEL, 1); p.circle(27, 42, 1, YEL); p.circle(42, 41, 3, WHT); p.rect((41, 40, 43, 42), BRN); p.ell((11, 26, 16, 31), INK); p.rect((11, 25, 11, 26), INK); p.rect((15, 25, 15, 26), INK)


# ---- wood and metal ----
@art('seven-piece-cube', 'Seven-Piece Cube', LBLUE)
def _(p):
    p.poly([(24, 0), (46, 11), (46, 36), (24, 47), (2, 36), (2, 11)], NAVY); pal = dict(R=(CORAL, RED, RED), Y=(YEL, GOLD, GOLD), G=(LGRN, GRN, GRN), B=(WHT, BLUE, BLUE))
    top = ('RRY', 'GRY', 'GGB'); left = ('GGB', 'RGB', 'RRY'); right = ('BYY', 'BRG', 'RRG')
    for r in range(3):
        for c in range(3):
            x, y = 24 + (c - r) * 7, 4 + (c + r) * 3.5; p.poly([(x, y - 3), (x + 6, y), (x, y + 3), (x - 6, y)], pal[top[r][c]][0])
    for r in range(3):
        for c in range(3):
            x, y = 3 + c * 7, 15 + r * 8 + c * 3.5; p.poly([(x, y), (x + 6, y + 3), (x + 6, y + 10), (x, y + 7)], pal[left[r][c]][1]); x, y = 25 + c * 7, 25.5 + r * 8 - c * 3.5; p.poly([(x, y), (x + 6, y - 3), (x + 6, y + 4), (x, y + 7)], pal[right[r][c]][2])


@art('snake-cube', 'Wooden Snake Cube', DGRN)
def _(p):
    path = [(0, 0), (1, 0), (2, 0), (2, 1), (2, 2), (1, 2), (0, 2), (0, 3), (0, 4), (1, 4), (2, 4), (3, 4), (3, 3), (3, 2), (4, 2), (4, 1), (4, 0)]
    for (a, b), (c, d) in zip(path, path[1:]): p.line([(6 + a * 9, 6 + b * 9), (6 + c * 9, 6 + d * 9)], RED, 2)
    for i, (c, r) in enumerate(path): x, y = 2 + c * 9, 2 + r * 9; p.rect((x, y, x + 7, y + 7), CREAM if i % 2 else BRN); p.rect((x, y, x + 7, y + 1), WHT if i % 2 else TAN)


@art('ball-pyramid', 'Ball Pyramid Puzzle', NAVY)
def _(p):
    rows = ('R', 'RY', 'GYY', 'GGYB', 'PPBBB'); cs = dict(R=RED, Y=YEL, G=GRN, B=SKY, P=PINK); p.rect((1, 43, 46, 46), BRN)
    for r, row in enumerate(rows):
        for c, ch in enumerate(row): x, y = 24 - r * 4.5 + c * 9, 6 + r * 8; x = round(x); p.circle(x, y, 4, cs[ch]); p.rect((x - 2, y - 2, x - 1, y - 2), WHT)


@art('rope-and-ring', 'Rope and Ring Puzzle', CREAM)
def _(p):
    p.rrect((3, 17, 44, 27), 3, BRN); p.circle(8, 22, 2, DBRN); p.circle(24, 22, 2, DBRN); p.circle(39, 22, 2, DBRN); p.line([(8, 22), (9, 34), (15, 41), (22, 34), (24, 22)], GRN, 2); p.line([(24, 22), (27, 8), (34, 6), (39, 12), (39, 22)], GRN, 2)
    for x, y in ((11, 38), (34, 7)): p.ell((x - 6, y - 6, x + 6, y + 6), RED); p.ell((x - 3, y - 3, x + 3, y + 3), CREAM)
    p.line([(9, 34), (15, 41)], GRN, 2); p.line([(30, 7), (37, 9)], GRN, 2)


@art('horseshoe-rings', 'Horseshoes and Ring', TEAL)
def _(p):
    for cx, c, d in ((15, LGREY, DGREY), (32, GREY, INK)): p.arc((cx - 12, 5, cx + 12, 41), 130, 50, c, 5); [p.rect((cx + a, b, cx + a, b + 1), d) for a, b in ((-10, 16), (-10, 26), (9, 16), (9, 26), (0, 7))]
    p.ell((9, 20, 38, 31), GOLD); p.ell((12, 23, 35, 28), TEAL); p.line([(22, 24), (22, 28)], LGREY, 3); p.line([(25, 24), (25, 28)], GREY, 3)


@art('number-padlock', 'Four-Number Padlock', PURP)
def _(p):
    p.arc((11, 1, 36, 32), 180, 360, LGREY, 5); p.rect((11, 16, 15, 22), LGREY); p.rect((32, 16, 36, 22), LGREY); p.rrect((5, 20, 42, 46), 4, GOLD); p.rect((7, 22, 40, 23), YEL); p.rect((7, 27, 40, 39), INK)
    for k, ch in enumerate('2749'): x = 8 + k * 8; p.rect((x, 28, x + 7, 38), WHT if k % 2 else CREAM); say(p, x + 2, 31, ch, INK)
    p.rect((7, 43, 40, 43), DGOLD)


@art('safe-dial', 'Combination Safe Dial', GREY)
def _(p):
    p.rect((2, 2, 45, 45), DGREY); p.rect((4, 4, 43, 43), TEAL); p.circle(21, 22, 15, INK); p.circle(21, 22, 13, WHT)
    for k in range(12): a = k * math.pi / 6; p.line([(21 + 10 * math.cos(a), 22 + 10 * math.sin(a)), (21 + 12 * math.cos(a), 22 + 12 * math.sin(a))], RED if k == 9 else INK)
    p.circle(21, 22, 7, GREY); p.line([(21, 22), (17, 16)], RED, 2); p.circle(21, 22, 2, INK); p.rect((38, 15, 40, 31), GOLD); p.circle(39, 15, 2, GOLD); p.circle(39, 31, 2, GOLD); p.rect((2, 9, 3, 14), GOLD); p.rect((2, 33, 3, 38), GOLD)


@art('escape-room-door', 'Escape Room Door', NAVY)
def _(p):
    p.rect((0, 42, 47, 47), DBRN); p.rect((11, 4, 36, 42), BRN); p.rect((13, 6, 34, 41), RUST); p.rect((16, 9, 31, 19), BRN); p.rect((16, 26, 31, 38), BRN); p.line([(8, 12), (39, 24)], LGREY, 2); p.line([(8, 24), (39, 12)], LGREY, 2); p.rrect((19, 14, 28, 24), 1, GOLD); p.rect((23, 17, 24, 21), NAVY); p.arc((20, 9, 27, 18), 180, 360, LGREY, 2)
    p.rect((40, 7, 45, 12), GOLD); p.rect((41, 9, 44, 9), NAVY); p.rect((1, 29, 7, 37), CREAM); say(p, 3, 31, '?', RED); p.rect((40, 17, 45, 21), RED); p.rect((40, 30, 45, 34), GRN); p.rect((1, 8, 8, 16), CREAM); p.line([(4, 12), (4, 9)], NAVY); p.line([(4, 12), (7, 12)], NAVY)


@art('which-key-fits', 'Which Key Fits the Lock', LPURP)
def _(p):
    p.rrect((15, 2, 32, 20), 3, NAVY); p.circle(M, 9, 3, YEL); p.poly([(22, 10), (25, 10), (27, 17), (20, 17)], YEL)
    for x, c, t in ((8, RED, (0, 3)), (24, GOLD, (0, 2, 4)), (39, GRN, (1, 4))):
        p.circle(x, 27, 4, c); p.circle(x, 27, 1, LPURP); p.rect((x - 1, 31, x, 46), c)
        for k in t: p.rect((x + 1, 36 + k * 2, x + 3 + k % 2, 37 + k * 2), c)


@art('triangle-peg-game', 'Triangle Peg Game', TEAL)
def _(p):
    p.poly([(23, 0), (24, 0), (47, 44), (0, 44)], DBRN); p.poly([(23, 3), (24, 3), (44, 42), (3, 42)], TAN); cs = (RED, YEL, BLUE, WHT); k = 0
    for r in range(5):
        for c in range(r + 1):
            x, y = 24 - r * 4 + c * 8, 9 + r * 7
            if r == 0: p.circle(x, y, 1, INK)
            else: p.circle(x, y, 2, cs[(r + c * 2 + r // 3) % 4])


# ---- sorting and sliding ----
@art('parking-lot-escape', 'Parking Lot Escape', DGREY)
def _(p):
    for k in range(1, 6): p.rect((k * 8 - 1, 1, k * 8 - 1, 46), GREY) if k % 2 else None
    p.rect((0, 0, 47, 0), YEL); p.rect((0, 47, 47, 47), YEL); p.rect((0, 0, 0, 47), YEL); p.rect((47, 0, 47, 15), YEL); p.rect((47, 25, 47, 47), YEL)
    def car(c, r, n, v, k):
        x, y = 1 + c * 8, 1 + r * 8; w, h = (7, n * 8 - 2) if v else (n * 8 - 2, 7); p.rrect((x, y, x + w - 1, y + h - 1), 2, k)
        if v: p.rect((x + 1, y + 3, x + 5, y + 4), LBLUE); p.rect((x + 1, y + h - 4, x + 5, y + h - 4), LBLUE)
        else: p.rect((x + 3, y + 1, x + 4, y + 5), LBLUE); p.rect((x + w - 5, y + 1, x + w - 4, y + 5), LBLUE)
    car(1, 2, 2, 0, RED); car(3, 1, 3, 1, GOLD); car(5, 1, 2, 1, BLUE); car(0, 0, 2, 0, GRN); car(4, 4, 2, 0, GRN); car(0, 3, 3, 1, BLUE); car(1, 5, 2, 0, GOLD); p.poly([(41, 27), (41, 32), (46, 29)], WHT)


@art('crate-warehouse', 'Crates in the Warehouse', TAN)
def _(p):
    wall = {(c, r) for c in range(6) for r in range(6) if c in (0, 5) or r in (0, 5)} | {(3, 1), (1, 3)}
    for c, r in wall: x, y = c * 8, r * 8; p.rect((x, y, x + 7, y + 7), DRED); p.rect((x, y + 3, x + 7, y + 3), CORAL); p.rect((x + 3 + (c % 2), y, x + 3 + (c % 2), y + 3), CORAL)
    for c, r in ((4, 1), (4, 4), (2, 4)): p.circle(c * 8 + 4, r * 8 + 4, 2, GRN)
    def crate(c, r): x, y = c * 8, r * 8; p.rect((x, y, x + 7, y + 7), DBRN); p.rect((x + 1, y + 1, x + 6, y + 6), GOLD); p.line([(x + 1, y + 6), (x + 6, y + 1)], DBRN)
    crate(3, 2); crate(2, 3); crate(4, 4); p.ell((9, 17, 15, 24), BLUE); p.circle(12, 14, 3, CREAM); p.chord((8, 10, 16, 17), 180, 360, YEL); p.rect((13, 14, 13, 15), DBRN); p.rect((15, 19, 20, 20), BLUE)


@art('ball-sort', 'Ball Sort Tubes', DPURP)
def _(p):
    for k, row in enumerate(('RYGR', 'YGRY', 'GRYG', '')):
        x = 1 + k * 12; p.rrect((x, 5, x + 9, 45), 4, WHT); p.rect((x, 5, x + 9, 12), WHT); p.rrect((x + 1, 5, x + 8, 44), 3, NAVY); p.rect((x + 1, 5, x + 8, 12), NAVY)
        for j, ch in enumerate(row): p.circle(x + 4.5, 39.5 - j * 8, 3.5, dict(R=CORAL, Y=YEL, G=TEAL)[ch])
    p.arc((26, 2, 44, 18), 190, 350, LPURP, 2)


@art('nuts-and-bolts-sort', 'Nuts and Bolts Sorting', CREAM)
def _(p):
    p.rect((0, 42, 47, 47), DGREY)
    for k, row in enumerate(('RBGR', 'GRBG', 'BG')):
        x = 8 + k * 16; p.rect((x - 1, 4, x + 1, 42), GREY); [p.rect((x - 1, y, x + 1, y), DGREY) for y in range(6, 42, 3)]
        for j, ch in enumerate(row): y = 41 - j * 8; p.poly([(x - 5, y), (x + 5, y), (x + 7, y - 3), (x + 5, y - 6), (x - 5, y - 6), (x - 7, y - 3)], dict(R=RED, B=BLUE, G=GOLD)[ch]); p.rect((x - 2, y - 5, x + 1, y - 5), WHT)


@art('tangled-balloons', 'Whose Balloon Is It', LBLUE)
def _(p):
    p.rect((0, 43, 47, 47), GRN)
    for pts, c in (([(8, 14), (12, 22), (34, 27), (39, 34)], RED), ([(24, 13), (16, 23), (20, 29), (8, 35)], ORG), ([(40, 14), (33, 20), (14, 27), (24, 35)], PURP)): p.line(pts, INK, 1)
    for x, c in ((8, RED), (24, ORG), (40, PURP)): p.ell((x - 6, 1, x + 6, 14), c); p.rect((x - 3, 4, x - 2, 6), WHT)
    for x, c in ((8, BLUE), (24, YEL), (40, DGRN)): p.rect((x - 3, 39, x + 3, 45), c); p.circle(x, 35, 3, CREAM); p.chord((x - 3, 31, x + 3, 37), 180, 360, BRN)


@art('ball-under-cup', 'Which Cup Hides the Ball', DGRN)
def _(p):
    p.rect((0, 36, 47, 47), BRN)
    for x, y in ((8, 20), (24, 8), (40, 20)): p.poly([(x - 4, y), (x + 4, y), (x + 7, y + 19), (x - 7, y + 19)], RED); p.rect((x - 7, y + 17, x + 7, y + 19), YEL); p.rect((x - 5, y + 4, x + 5, y + 5), YEL)
    p.circle(24, 36, 3, WHT); p.arc((6, 34, 41, 47), 20, 160, CREAM, 2); p.poly([(4, 38), (10, 38), (6, 43)], CREAM); p.poly([(43, 38), (37, 38), (41, 43)], CREAM)


# ---- numbers and shapes ----
@art('growing-squares', 'Growing Squares Spiral', NAVY)
def _(p):
    s = 3.55
    for x, y, n, c in ((0, 0, 8, RED), (8, 0, 5, ORG), (10, 5, 3, YEL), (8, 6, 2, GRN), (8, 5, 1, SKY), (9, 5, 1, PINK)): p.rect((round(1 + x * s), round(8 + y * s * 1.0), round(1 + (x + n) * s) - 2, round(8 + (y + n) * s) - 2), c)
    for x, y, ch, c in ((13, 20, '8', WHT), (36, 15, '5', NAVY), (40, 28, '3', NAVY), (31, 30, '2', WHT)): say(p, x, y, ch, c) if ch != '8' else say(p, x - 1, y - 2, ch, c, 2)
    for k, ch in enumerate('1123'): say(p, 3 + k * 7, 40, ch, WHT)
    say(p, 31, 40, '5', WHT); say(p, 38, 40, '?', YEL)


@art('fruit-equation', 'Fruit Equation', WHT)
def _(p):
    def apple(x, y): p.ell((x, y + 2, x + 8, y + 10), RED); p.rect((x + 4, y, x + 5, y + 3), GRN)
    def pear(x, y): p.ell((x, y + 4, x + 8, y + 11), LGRN); p.ell((x + 2, y + 1, x + 6, y + 8), LGRN); p.rect((x + 4, y - 1, x + 4, y + 1), BRN)
    for y, a, b, ch in ((3, apple, apple, '6'), (18, apple, pear, '8'), (33, pear, pear, '?')): a(1, y); say(p, 12, y + 4, '+', INK); b(17, y); say(p, 29, y + 4, '=', INK); p.rect((35, y, 46, y + 12), ORG if ch == '?' else LBLUE); say(p, 38, y + 2, ch, INK, 2)
    p.rect((0, 15, 47, 15), LGREY); p.rect((0, 30, 47, 30), LGREY)


@art('clock-puzzle', 'What Time Comes Next', CORAL)
def _(p):
    for x, y, h in ((12, 12, 3), (35, 12, 6), (12, 35, 9), (35, 35, None)):
        p.circle(x, y, 11, NAVY); p.circle(x, y, 9, WHT if h else YEL)
        if h: a = math.radians(h * 30 - 90); p.rect((x, y - 7, x, y), NAVY); p.line([(x, y), (x + 5 * math.cos(a), y + 5 * math.sin(a))], RED, 2); [p.rect((x + b, y + c, x + b, y + c), NAVY) for b, c in ((8, 0), (-8, 0), (0, 8), (0, -8))]
        else: say(p, x - 2, y - 5, '?', NAVY, 2)


@art('two-dice', 'Two Dice Riddle', GRN)
def _(p):
    cube(p, 15, 10, 14, WHT, LGREY, GREY); cube(p, 33, 27, 12, RED, DRED, CORAL)
    for x, y in ((15, 10),): p.rect((x - 1, y - 1, x + 1, y), INK)
    for x, y in ((4, 15), (8, 21), (11, 26)): p.rect((x, y, x + 1, y + 2), INK)
    for x, y in ((19, 20), (26, 24), (26, 15), (19, 28)): p.rect((x, y, x + 1, y + 2), INK)
    for x, y in ((27, 27), (33, 24), (33, 30), (39, 27)): p.rect((x - 1, y - 1, x, y - 1), WHT)
    for x, y in ((24, 31), (29, 39)): p.rect((x, y, x + 1, y + 2), WHT)
    for x, y in ((38, 34),): p.rect((x, y, x + 1, y + 2), WHT)


@art('fold-and-punch', 'Fold and Punch', TEAL)
def _(p):
    p.rect((3, 3, 20, 20), CREAM); p.rect((12, 3, 12, 20), GOLD); p.poly([(27, 3), (36, 3), (36, 20), (27, 20)], ORG); p.rect((36, 3, 44, 20), TEAL); p.circle(31, 8, 1, INK); p.circle(31, 15, 1, INK); p.line([(21, 11), (25, 11)], WHT, 2); p.poly([(24, 8), (24, 14), (27, 11)], WHT)
    for k, pts in enumerate((((7, 32), (16, 32), (7, 40), (16, 40)), ((7, 32), (7, 40), (13, 36)))): x = 2 + k * 23; p.rect((x, 26, x + 19, 46), RED if k else YEL); p.rect((x + 1, 27, x + 18, 45), CREAM); [p.circle(x - 2 + a, b, 1, INK) for a, b in pts]


@art('turning-gears', 'Which Way Does It Turn', SKY)
def _(p):
    def gear(x, y, r, n, c, t=0):
        for k in range(n): a = 2 * math.pi * k / n + t; p.line([(x, y), (x + (r + 3) * math.cos(a), y + (r + 3) * math.sin(a))], c, 4)
        p.circle(x, y, r, c); p.circle(x, y, r // 2, WHT); p.circle(x, y, 1, INK)
    gear(14, 15, 9, 9, RED); gear(35, 24, 7, 7, GOLD, .3); gear(16, 38, 6, 7, PURP, .2)
    p.arc((26, 1, 46, 21), 200, 340, INK, 2); p.poly([(41, 9), (47, 7), (46, 14)], INK); say(p, 37, 38, '?', INK)


@art('shape-balance', 'Balance the Shapes', CREAM)
def _(p):
    p.rect((23, 0, 24, 6), BRN); p.rect((8, 6, 39, 7), BRN); p.rect((8, 8, 8, 20), DGREY); p.rect((39, 8, 39, 15), DGREY); p.rect((31, 16, 46, 17), BRN); p.rect((32, 18, 32, 26), DGREY); p.rect((45, 18, 45, 26), DGREY)
    p.rect((2, 20, 14, 31), BLUE); p.rect((8, 32, 8, 34), DGREY); p.poly([(8, 33), (15, 45), (1, 45)], GRN); p.circle(32, 29, 4, RED); p.circle(42, 29, 4, RED); p.circle(32, 38, 4, RED); p.poly([(42, 33), (47, 43), (37, 43)], GRN); p.circle(24, 20, 4, YEL); say(p, 23, 18, '?', DGREY)


@art('is-it-a-knot', 'Is It a Knot', PURP)
def _(p):
    path = [(2, 34), (12, 36), (30, 34), (39, 25), (34, 13), (22, 9), (11, 15), (10, 27), (20, 33)]
    for c, w in ((DBRN, 7), (GOLD, 5)): thick(p, path, c, w)
    for c, w in ((DBRN, 7), (GOLD, 5)): thick(p, [(18, 32), (26, 22), (30, 12)], c, w)
    for c, w in ((DBRN, 7), (GOLD, 5)): thick(p, [(30, 12), (36, 4), (45, 3)], c, w)
    for c, w in ((DBRN, 7), (GOLD, 5)): thick(p, [(24, 35), (36, 30), (40, 22)], c, w)
    say(p, 36, 35, '?', WHT, 2)


@art('matchstick-fish', 'Matchstick Fish', DGRN)
def _(p):
    for a in ((4, 24, 14, 13), (16, 12, 26, 23), (4, 25, 14, 36), (16, 37, 26, 26), (28, 24, 38, 13), (28, 26, 38, 37), (40, 13, 40, 23), (40, 36, 40, 27)): match(p, *a)
    p.circle(13, 22, 1, YEL); p.arc((33, 1, 45, 11), 190, 340, WHT, 2); p.poly([(42, 6), (47, 6), (45, 11)], WHT)


@art('treasure-map-riddle', 'Treasure Map Riddle', BLUE)
def _(p):
    p.poly([(2, 5), (13, 2), (24, 5), (35, 2), (45, 5), (45, 43), (35, 46), (24, 43), (13, 46), (2, 43)], CREAM); p.rect((13, 3, 13, 45), TAN); p.rect((24, 5, 24, 43), TAN); p.rect((35, 3, 35, 45), TAN); p.poly([(5, 14), (17, 9), (30, 12), (41, 9), (42, 30), (33, 38), (14, 40), (6, 32)], GRN)
    for x, y in ((9, 33), (12, 29), (16, 27), (21, 27), (25, 24), (26, 19), (30, 17)): p.rect((x, y, x + 1, y + 1), WHT)
    p.line([(33, 13), (39, 19)], RED, 2); p.line([(39, 13), (33, 19)], RED, 2); p.poly([(10, 23), (15, 14), (20, 23)], BRN); p.poly([(13, 17), (15, 14), (17, 17)], WHT); p.line([(34, 33), (34, 27)], BRN, 2); p.ell((29, 24, 39, 28), DGRN)


if __name__ == '__main__': run('pzl-', sys.argv[1] if len(sys.argv) > 1 else 'LevelSources/puzzles')

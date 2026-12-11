"""Draws the Puzzles theme's levels (LevelSources/puzzles), one pixel per cube.

Twenty-four puzzles, each on a 48 x 36 board over a pale pink: sudoku, crossword, maze, tangram, sliding tile puzzle,
tower of Hanoi, word search, nonogram, connect the dots, spot the difference, pentomino, peg solitaire, wire puzzle,
burr puzzle, matchstick puzzle, coin triangle, water sort puzzle, jigsaw box, number pyramid, bridges puzzle, pipe
puzzle, secret box, riddle scroll and knight's tour. Drawn from simple shapes only (no outside artwork, no maker's name,
logo or emblem, no puzzle copied from a book or a game); the levels are played by measured difficulty, not in this
order. The puzzle piece and the question marks are emojis already and the puzzle cube a toy: level names stay unique.

Colours too close together merge into one when a picture is made into a level, so the script stops if any two colours
of a picture are nearer than MIN_DISTANCE (RGB).

    python3 Tools/level-art/draw_puzzles.py LevelSources/puzzles

The pictures are drawn 48 x 36; those whose top row and bottom row are each one colour were then made 48 x 48
by Tools/level-art/pad_to_48x48.py (six rows more above and below): run it again after drawing them.

Needs Pillow.
"""
import itertools, math, os, random, sys
from PIL import Image, ImageDraw

W, H = 48, 36
MIN_DISTANCE = 40
BG = '#f7dde6'                                                             # a pale pink
WOOD, DWOOD, LWOOD = '#a0673a', '#5e3a1e', '#d8a86b'
RED, ORG, YEL, GOLD = '#c0392b', '#e9822f', '#f2c230', '#d4a017'
BLUE, LBLUE, NAVY, TEAL = '#2f6db5', '#8fbfe8', '#22325e', '#2a9d8f'
GRN, PURP = '#3f9a52', '#7a4cc2'
GREY, DGREY, INK, WHT, CREAM = '#8f98a6', '#4f5664', '#262a33', '#ffffff', '#fbe4a0'
ORDER = ['sudoku', 'crossword', 'maze', 'tangram', 'sliding-tile-puzzle', 'tower-of-hanoi', 'word-search', 'nonogram',
         'connect-the-dots', 'spot-the-difference', 'pentomino', 'peg-solitaire', 'wire-puzzle', 'burr-puzzle',
         'matchstick-puzzle', 'coin-triangle', 'water-sort-puzzle', 'jigsaw-box', 'number-pyramid', 'bridges-puzzle',
         'pipe-puzzle', 'secret-box', 'riddle-scroll', 'knights-tour']
NAMES = {s: ' '.join(w.capitalize() for w in s.split('-')) for s in ORDER}
NAMES.update({'tower-of-hanoi': 'Tower of Hanoi', 'connect-the-dots': 'Connect the Dots',
              'spot-the-difference': 'Spot the Difference', 'knights-tour': "Knight's Tour"})

GLYPHS = {                                                                 # a tiny 3 x 4 font of our own
    '0': '111 101 101 111', '1': '010 110 010 111', '2': '110 001 010 111', '3': '111 011 001 111',
    '4': '101 101 111 001', '5': '111 100 011 110', '6': '100 111 101 111', '7': '111 001 010 010',
    '8': '111 111 101 111', '9': '111 101 111 001',
    'A': '010 101 111 101', 'C': '111 100 100 111', 'D': '110 101 101 110', 'E': '111 110 100 111',
    'H': '101 111 101 101', 'I': '111 010 010 111', 'L': '100 100 100 111', 'N': '111 101 101 101',
    'O': '111 101 101 111', 'P': '111 101 111 100', 'R': '110 101 110 101', 'S': '011 110 001 110',
    'T': '111 010 010 010', 'U': '101 101 101 111', 'Z': '111 001 100 111'}


def rgb(h): return tuple(int(h[i:i + 2], 16) for i in (1, 3, 5)) + (255,)


class Pic:
    def __init__(self):
        self.im = Image.new('RGBA', (W, H), rgb(BG))
        self.d = ImageDraw.Draw(self.im)
    def ell(self, box, c): self.d.ellipse(box, fill=rgb(c))
    def ring(self, box, c, w=1): self.d.ellipse(box, outline=rgb(c), width=w)
    def rect(self, box, c): self.d.rectangle(box, fill=rgb(c))
    def frame(self, box, c, w=1): self.d.rectangle(box, outline=rgb(c), width=w)
    def rrect(self, box, r, c): self.d.rounded_rectangle(box, r, fill=rgb(c))
    def poly(self, pts, c, edge=None): self.d.polygon(pts, fill=rgb(c), outline=rgb(edge) if edge else None)
    def line(self, pts, c, w=1): self.d.line(pts, fill=rgb(c), width=w)
    def arc(self, box, a, b, c, w=1): self.d.arc(box, a, b, fill=rgb(c), width=w)
    def dot(self, x, y, c): self.d.point((x, y), fill=rgb(c))
    def circle(self, x, y, r, c): self.ell((x - r, y - r, x + r, y + r), c)
    def text(self, x, y, s, c):                                            # glyphs 3 wide, 1 apart
        for k, ch in enumerate(s):
            for j, row in enumerate(GLYPHS[ch].split()):
                for i, b in enumerate(row):
                    if b == '1': self.dot(x + 4 * k + i, y + j, c)


def sudoku(p):
    p.rect((7, 1, 39, 33), INK)                                            # a six by six sudoku, boxes of two by three
    grid = ['123456', '456123', '231564', '564231', '312645', '645312']
    shown = ['1.3.5.', '.5.1.3', '2..5.4', '..42..', '3.2.4.', '6.5..2']
    pen = {(1, 0), (3, 3), (4, 5)}                                         # filled in by the solver, in blue
    for r in range(6):
        for c in range(6):
            x = 8 + c * 5 + (c >= 3); y = 2 + r * 5 + (r >= 2) + (r >= 4)
            p.rect((x, y, x + 3, y + 3), WHT)
            if r == 2 or r == 4: pass
            if shown[r][c] != '.': p.text(x, y, grid[r][c], INK)
            elif (r, c) in pen: p.text(x, y, grid[r][c], BLUE)
    p.line([(42, 33), (46, 21)], YEL, 2); p.dot(41, 35, INK); p.dot(42, 34, INK)   # a pencil


def crossword(p):
    blk = ['...#....#', '.#.#.##..', '.........', '..##.#.#.', '.........', '#.#.#.#.#', '....#....']
    p.rect((1, 0, 46, 35), INK)                                            # nine by seven squares
    for r, row in enumerate(blk):
        for c, ch in enumerate(row):
            x, y = 2 + c * 5, 1 + r * 5
            if ch == '.':
                p.rect((x, y, x + 3, y + 3), WHT)
                start = (c == 0 or row[c - 1] == '#') and c < 8 and row[c + 1] == '.'
                down = (r == 0 or blk[r - 1][c] == '#') and r < 6 and blk[r + 1][c] == '.'
                if start or down: p.dot(x, y, RED)                         # the clue numbers' corner


def maze(p):
    cw, ch = 15, 11                                                        # cells of two, walls of one
    p.rect((1, 1, 46, 34), GRN)                                            # the hedge
    rnd = random.Random(7); seen = {(0, 0)}; stack = [(0, 0)]
    def cell(c, r): return 2 + c * 3, 2 + r * 3
    x, y = cell(0, 0); p.rect((x, y, x + 1, y + 1), LWOOD)
    while stack:
        c, r = stack[-1]
        nxt = [(c + dc, r + dr) for dc, dr in ((1, 0), (-1, 0), (0, 1), (0, -1))
               if 0 <= c + dc < cw and 0 <= r + dr < ch and (c + dc, r + dr) not in seen]
        if not nxt: stack.pop(); continue
        n = rnd.choice(nxt); seen.add(n); stack.append(n)
        (x0, y0), (x1, y1) = cell(c, r), cell(*n)
        p.rect((min(x0, x1), min(y0, y1), max(x0, x1) + 1, max(y0, y1) + 1), LWOOD)
    p.rect((0, 2, 1, 3), LWOOD); p.rect((46, 32, 47, 33), LWOOD)           # the way in and the way out
    p.rect((2, 2, 3, 3), RED)                                              # you are here
    p.rect((44, 32, 45, 33), YEL)                                          # the goal


def tangram(p):
    pieces = [([(0, 0), (32, 0), (16, 16)], RED), ([(0, 0), (16, 16), (0, 32)], BLUE),
              ([(32, 16), (32, 32), (16, 32)], YEL), ([(32, 0), (32, 16), (24, 8)], GRN),
              ([(16, 16), (24, 8), (32, 16), (24, 24)], ORG), ([(16, 16), (24, 24), (8, 24)], GRN),
              ([(8, 24), (24, 24), (16, 32), (0, 32)], YEL)]
    for pts, c in pieces:
        p.poly([(x + 8, y + 2) for x, y in pts], c, BG)                    # seven pieces, a little apart


def sliding_tile_puzzle(p):
    p.rrect((6, 0, 41, 35), 2, DWOOD)                                      # the tray
    for k in range(15):
        c, r = k % 4, k // 4
        if k == 14: c = 3                                                  # one tile slid, the gap behind it
        x, y = 9 + c * 8, 2 + r * 8
        p.rect((x, y, x + 6, y + 6), CREAM)
        n = str(k + 1)
        p.text(x + 2 if len(n) == 1 else x - 1, y + 2, n, RED if k % 2 else INK)


def tower_of_hanoi(p):
    p.rect((2, 30, 45, 34), WOOD)                                          # the base
    for x in (9, 24, 39): p.rect((x - 1, 6, x, 29), WOOD)                  # the three pegs
    for k, (w, c) in enumerate(((7, RED), (6, YEL), (5, GRN), (4, BLUE))):  # the discs, biggest at the bottom
        y = 25 - k * 5; p.rrect((9 - w - 1, y, 9 + w, y + 4), 1, c)
    p.rrect((39 - 4, 25, 39 + 3, 29), 1, RED)                              # one moved across
    p.rrect((24 - 6, 1, 24 + 5, 5), 1, BLUE)                               # one in the hand, going over


def word_search(p):
    p.rect((3, 0, 44, 35), WHT)                                            # the page
    rows = ['CATSLIPE', 'OPUZZLEN', 'DRNOTIRS', 'ELUSHAIT', 'SEARCHOP']
    def at(c, r): return 6 + c * 5, 3 + r * 7
    x0, y0 = at(1, 1); x1, _ = at(6, 1); p.rrect((x0 - 2, y0 - 2, x1 + 4, y0 + 5), 3, YEL)   # PUZZLE
    x0, y0 = at(0, 4); x1, _ = at(5, 4); p.rrect((x0 - 2, y0 - 2, x1 + 4, y0 + 5), 3, LBLUE)  # SEARCH
    x0, y0 = at(0, 0); _, y1 = at(0, 4); p.rrect((x0 - 1, y0 - 2, x0 + 3, y1 + 5), 2, PURP)    # CODES, down
    for r, row in enumerate(rows):
        for c, ch in enumerate(row):
            x, y = at(c, r); p.text(x, y, ch, WHT if c == 0 else INK)


def nonogram(p):
    pic = ['...XX...', '..XXXX..', '.XXXXXX.', 'XXXXXXXX', '...XX...', '...XX...']
    gx, gy = 6, 5
    p.rect((0, 0, 47, 35), WHT)                                            # the page
    p.rect((gx, gy, gx + 40, gy + 30), GREY)                               # the grid's lines
    for r, row in enumerate(pic):
        for c, ch in enumerate(row):
            x, y = gx + 1 + c * 5, gy + 1 + r * 5
            filled = ch == 'X' and r < 4                                   # the trunk not filled in yet
            p.rect((x, y, x + 3, y + 3), INK if filled else WHT)
            if ch == '.' and r < 2: p.dot(x + 1, y + 1, RED); p.dot(x + 2, y + 2, RED)   # crossed out as empty
    for c, n in enumerate('12366321'): p.text(gx + 1 + c * 5, 0, n, INK)   # the clues over the columns
    for r, n in enumerate('246822'): p.text(1, gy + 1 + r * 5, n, INK)     # and beside the rows


def connect_the_dots(p):
    p.rect((2, 0, 45, 35), WHT)                                            # the page
    pts = []
    for k in range(10):                                                    # a five-pointed star's corners
        a = -math.pi / 2 + k * math.pi / 5; r = 16 if k % 2 == 0 else 7
        pts.append((round(22 + r * math.cos(a) * 1.15), round(19 + r * math.sin(a))))
    p.line(pts[:7], BLUE)                                                  # joined up so far
    for k, (x, y) in enumerate(pts): p.circle(x, y, 1, RED if k == 0 else INK)
    p.line([(38, 30), (45, 9)], YEL, 2); p.dot(37, 32, INK); p.dot(38, 31, INK)    # the pencil


def spot_the_difference(p):
    for x0, other in ((1, False), (25, True)):                             # two pictures, nearly alike
        p.rect((x0, 6, x0 + 21, 29), LBLUE)                                # the sky
        p.poly([(x0, 29), (x0, 22), (x0 + 6, 19), (x0 + 15, 19), (x0 + 21, 22), (x0 + 21, 29)], GRN)   # the hill
        p.rect((x0 + 9, 15, x0 + 16, 23), RED); p.poly([(x0 + 8, 15), (x0 + 12, 11), (x0 + 17, 15)], RED)  # a house
        p.rect((x0 + 11, 18, x0 + 13, 23), WHT if not other else LBLUE)    # its door
        if not other: p.circle(x0 + 4, 10, 2, YEL)                         # the sun
        p.ell((x0 + 13 - (6 if other else 0), 7, x0 + 19 - (6 if other else 0), 10), WHT)   # a cloud
    p.ring((25, 6, 33, 14), RED)                                           # one found, ringed


def pentomino(p):
    def cells(x0, y0, cs, c):
        for r, k in cs: p.rect((x0 + k * 5, y0 + r * 5, x0 + k * 5 + 3, y0 + r * 5 + 3), c)
    cells(2, 2, [(0, 0), (0, 1), (0, 2), (0, 3), (1, 0)], RED)            # a box of four pieces, five squares each
    cells(2, 2, [(0, 4), (1, 4), (2, 4), (3, 4), (3, 3)], BLUE)
    cells(2, 2, [(1, 1), (1, 2), (1, 3), (2, 2), (2, 3)], YEL)
    cells(2, 2, [(2, 0), (2, 1), (3, 0), (3, 1), (3, 2)], GRN)
    cells(31, 2, [(0, 1), (1, 0), (1, 1), (1, 2), (2, 1)], RED)           # and three still to place
    cells(4, 28, [(0, 0), (0, 1), (0, 2), (0, 3), (0, 4)], BLUE)
    cells(31, 19, [(0, 0), (0, 1), (0, 2), (1, 1), (2, 1)], YEL)


def peg_solitaire(p):
    p.ell((5, 0, 42, 35), WOOD)                                            # the round board
    p.ring((5, 0, 42, 35), DWOOD)
    gone = {(0, 0), (1, 0), (0, -2), (-2, 1)}                              # pegs already jumped off
    for i in range(-3, 4):
        for j in range(-3, 4):
            if abs(i) > 1 and abs(j) > 1: continue                         # the cross of thirty-three holes
            x, y = 24 + i * 5, 18 + j * 4
            if (i, j) in gone: p.dot(x, y, DWOOD); p.dot(x - 1, y, DWOOD)
            else: p.rect((x - 1, y - 1, x, y), BLUE); p.dot(x - 1, y - 1, LBLUE)
    for x in (2, 44): p.rect((x - 1, 31, x, 32), BLUE)                     # the taken ones, set aside


def wire_puzzle(p):
    p.arc((3, 6, 27, 30), 90, 270, GREY, 2)                                # one horseshoe of bent wire
    p.line([(15, 6), (27, 6)], GREY, 2); p.line([(15, 29), (27, 29)], GREY, 2)
    p.arc((20, 10, 44, 26), 270, 90, DGREY, 2)                             # the other, through it
    p.line([(21, 10), (32, 10)], DGREY, 2); p.line([(21, 25), (32, 25)], DGREY, 2)
    for y in range(7, 30, 3): p.ring((26, y, 28, y + 3), INK)              # the chain between the ends
    p.ring((22, 13, 33, 23), GOLD, 2)                                      # the ring to free


def burr_puzzle(p):
    for y in (12, 19):                                                     # two sticks across
        p.rect((3, y, 44, y + 5), LWOOD); p.line([(3, y + 6), (44, y + 6)], DWOOD)
    for x in (17, 24):                                                     # two sticks up and down
        p.rect((x, 1, x + 5, 34), WOOD); p.line([(x + 6, 1), (x + 6, 34)], DWOOD)
    for x, y in ((17, 12), (24, 12), (17, 19), (24, 19)):                  # two sticks coming out at you
        p.rect((x, y, x + 5, y + 5), CREAM); p.frame((x + 1, y + 1, x + 4, y + 4), LWOOD)
    p.rect((10, 15, 12, 17), DWOOD); p.rect((34, 21, 36, 22), DWOOD)       # the notches in the sticks


def matchstick_puzzle(p):
    def match(x0, y0, x1, y1, c=LWOOD):
        p.line([(x0, y0), (x1, y1)], c); p.rect((x1 - (x1 > x0), y1 - (y1 > y0), x1, y1), RED)
    def digit(x, y, segs):
        s = {'a': (x + 1, y, x + 6, y), 'b': (x + 7, y + 1, x + 7, y + 7), 'c': (x + 7, y + 9, x + 7, y + 15),
             'd': (x + 1, y + 16, x + 6, y + 16), 'e': (x, y + 9, x, y + 15), 'f': (x, y + 1, x, y + 7),
             'g': (x + 1, y + 8, x + 6, y + 8)}
        for k in segs: match(*s[k])
    digit(1, 7, 'afgedc')                                                  # 6 + 4 = 4: move one match
    match(12, 15, 19, 15); match(15, 11, 15, 19)
    digit(21, 7, 'fgbc')
    match(31, 13, 37, 13); match(31, 17, 37, 17)
    digit(39, 7, 'fgbc')
    match(14, 32, 26, 29, YEL)                                             # the one picked up


def coin_triangle(p):
    p.rect((0, 0, 47, 35), BG)
    rows = [(4, 4), (3, 11), (2, 18), (1, 25)]                             # ten coins in a triangle, point down
    for n, y in rows:
        for k in range(n):
            x = 24 - (n - 1) * 4 + k * 8
            moving = (n == 4 and k in (0, 3)) or n == 1
            p.circle(x, y + 3, 3, GOLD); p.dot(x - 1, y + 2, YEL); p.dot(x, y + 2, YEL)
            if moving: p.ring((x - 3, y, x + 3, y + 6), RED)               # three coins to move
    p.line([(10, 10), (10, 26), (13, 26)], RED)                            # where they go: flip it over
    p.line([(37, 10), (37, 26), (34, 26)], RED)


def water_sort_puzzle(p):
    tubes = [[RED, YEL, BLUE, RED], [GRN, BLUE, YEL, GRN], [BLUE, RED, GRN, YEL], [YEL, GRN, RED, BLUE], []]
    for i, layers in enumerate(tubes):
        x = 3 + i * 9
        p.rrect((x, 3, x + 6, 34), 3, WHT)                                 # the glass tube
        for k, c in enumerate(layers):                                     # its layers, from the bottom
            y1 = 32 - k * 6; p.rrect((x + 1, y1 - 5, x + 5, y1), 2 if k == 0 else 0, c)


def jigsaw_box(p):
    p.rect((2, 2, 32, 26), RED)                                            # the box lid
    p.rect((4, 4, 30, 23), LBLUE)                                          # its picture: sky,
    p.poly([(4, 23), (4, 17), (9, 14), (15, 17), (21, 13), (30, 18), (30, 23)], GRN)   # hills,
    p.circle(23, 9, 3, YEL)                                                # and sun
    def piece(x, y, c, knob):
        p.rect((x, y, x + 5, y + 5), c)
        if knob: p.circle(x + 7, y + 2, 1, c)
        p.circle(x + 2, y - 1, 1, BG)                                      # the notch
    piece(36, 5, LBLUE, True); piece(37, 16, GRN, True); piece(34, 28, GRN, False)
    piece(11, 30, LBLUE, True); piece(22, 30, YEL, True)


def number_pyramid(p):
    rows = [(4, 27, ['2', '5', '1', '4']), (9, 20, ['', '6', '5']), (14, 13, ['', '']), (19, 6, ['24'])]
    pen = {(1, 0): '7'}                                                    # each brick, the two under it added up
    for k, (x0, y0, vals) in enumerate(rows):
        for i, v in enumerate(vals):
            x = x0 + i * 10
            p.rect((x, y0, x + 10, y0 + 7), WOOD); p.rect((x + 1, y0 + 1, x + 9, y0 + 6), CREAM if v else WHT)
            s = v or pen.get((k, i), '')
            if s: p.text(x + (4 if len(s) == 1 else 2), y0 + 2, s, INK if v else BLUE)


def bridges_puzzle(p):
    isl = {'A': (5, 5, '3'), 'B': (24, 5, '5'), 'C': (42, 5, '3'), 'D': (5, 18, '4'), 'E': (24, 18, '4'),
           'H': (42, 18, '4'), 'F': (5, 30, '4'), 'G': (42, 30, '3')}
    for a, b, n in (('A', 'B', 2), ('B', 'C', 1), ('A', 'D', 1), ('B', 'E', 2), ('C', 'H', 2), ('D', 'E', 1),
                    ('D', 'F', 2), ('E', 'H', 1), ('H', 'G', 1), ('F', 'G', 2)):
        (x0, y0, _), (x1, y1, _) = isl[a], isl[b]
        offs = (0,) if n == 1 else (-1, 1)
        for o in offs:                                                     # one bridge or two
            if y0 == y1: p.line([(x0, y0 + o), (x1, y1 + o)], BLUE)
            else: p.line([(x0 + o, y0), (x1 + o, y1)], BLUE)
    for x, y, n in isl.values():                                           # the islands, with how many bridges
        p.circle(x, y, 4, INK); p.circle(x, y, 3, YEL); p.text(x - 1, y - 2, n, INK)


def pipe_puzzle(p):
    rnd = random.Random(11)
    path = {(0, 1): 'WS', (1, 1): 'WS', (1, 2): 'NE', (2, 2): 'WE', (3, 2): 'WN', (3, 1): 'SN', (3, 0): 'SE',
            (4, 0): 'WE'}
    path[(0, 1)] = 'WE'; path[(1, 1)] = 'WS'
    for r in range(4):
        for c in range(5):
            x, y = 4 + c * 8, 2 + r * 8
            p.rect((x, y, x + 6, y + 6), DGREY)                            # the tiles
            ends = path.get((c, r)) or rnd.choice(['WE', 'NS', 'NE', 'ES', 'SW', 'WN'])
            col = BLUE if (c, r) in path else GREY                         # water through the joined-up ones
            for e in ends:
                box = {'N': (x + 2, y, x + 4, y + 4), 'S': (x + 2, y + 2, x + 4, y + 6),
                       'W': (x, y + 2, x + 4, y + 4), 'E': (x + 2, y + 2, x + 6, y + 4)}[e]
                p.rect(box, col)
    p.rect((0, 11, 3, 15), RED); p.rect((1, 9, 2, 10), RED)                # the tap
    p.rect((44, 4, 47, 6), BLUE)                                           # out it comes


def secret_box(p):
    p.poly([(7, 12), (33, 12), (42, 4), (16, 4)], LWOOD)                   # the lid
    p.poly([(33, 12), (42, 4), (42, 26), (33, 34)], DWOOD)                 # the side
    p.rect((7, 12, 33, 34), WOOD)                                          # the front
    for i in range(4):                                                     # its inlaid diamonds
        cx = 10 + i * 6
        p.poly([(cx, 23), (cx + 3, 19), (cx + 6, 23), (cx + 3, 27)], CREAM)
    p.rect((7, 15, 33, 15), DWOOD); p.rect((7, 31, 33, 31), DWOOD)
    p.poly([(16, 4), (24, 4), (21, 7), (13, 7)], CREAM)                    # the panel slid open
    p.poly([(24, 4), (29, 0), (37, 0), (32, 4)], LWOOD)                    # pushed out at the back


def riddle_scroll(p):
    p.rect((9, 4, 38, 31), CREAM)                                          # the paper
    p.rect((6, 1, 41, 4), WOOD); p.rect((6, 31, 41, 34), WOOD)             # the rolled ends
    for x in (4, 5, 42, 43): p.rect((x, 2, x, 3), DWOOD); p.rect((x, 32, x, 33), DWOOD)
    p.arc((17, 7, 29, 17), 180, 60, RED, 2)                                # a big question mark
    p.line([(26, 15), (23, 18), (23, 20)], RED, 2); p.rect((22, 23, 24, 24), RED)
    for y, x1 in ((27, 34), (29, 28)): p.line([(13, y), (x1, y)], DWOOD)   # the riddle's lines


def knights_tour(p):
    for r in range(6):
        for c in range(6):                                                 # a small six by six board
            x, y = 2 + c * 5, 3 + r * 5
            p.rect((x, y, x + 4, y + 4), LWOOD if (r + c) % 2 == 0 else WOOD)
    tour = [(0, 0), (1, 2), (0, 4), (2, 5), (4, 4), (5, 2), (4, 0), (2, 1), (3, 3), (1, 4)]
    cen = [(2 + c * 5 + 2, 3 + r * 5 + 2) for c, r in tour]
    p.line(cen, RED)                                                       # the knight's path, a jump at a time
    for x, y in cen: p.rect((x - 1, y - 1, x, y), RED)
    p.rect((35, 31, 46, 33), INK); p.rect((37, 28, 44, 30), INK)          # the knight: its base,
    p.poly([(38, 28), (37, 18), (39, 11), (42, 9), (46, 15), (45, 17), (42, 16), (43, 28)], INK)   # its horse's head
    p.dot(41, 13, LWOOD)


DRAW = {s: globals()[s.replace('-', '_')] for s in ORDER}


if __name__ == '__main__':
    out = sys.argv[1]
    os.makedirs(out, exist_ok=True)
    for slug in ORDER:
        p = Pic(); DRAW[slug](p); im = p.im
        cols = sorted({c[:3] for c in im.get_flattened_data()})
        near = min(((math.dist(a, b), a, b) for a, b in itertools.combinations(cols, 2)), default=(999, None, None))
        if near[0] < MIN_DISTANCE: sys.exit(f'{slug}: colours {near[1]} and {near[2]} are only {near[0]:.0f} apart')
        im.convert('RGB').save(os.path.join(out, f'pzl-{slug}.png'))
        print(f'pzl-{slug}: {NAMES[slug]}, {len(cols)} colours, nearest pair {near[0]:.0f}')

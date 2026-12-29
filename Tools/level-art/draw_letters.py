"""Draws the letter levels A-Z, Ç Ğ İ Ö Ş Ü and the small letters l-z, ç ğ ı ö ş ü (LevelSources/letters), one pixel per cube.

The design is cube-hunt's own (src/levels/letters.ts, from its commit b09c2e9), the same as its digits: a 32 x 40
board, a dark background (palette color 0), the letter's 5 x 7 glyph with every glyph pixel a 4 x 4 block of cubes,
6 cubes in from the top left, in three horizontal color bands (rows 0-1, 2-4, 5-6) whose colors step round five colors
with the letter's place in the alphabet. This script draws exactly that, so the pictures match cube-hunt's pixel for
pixel.

The six Turkish letters after Z are CubeHaul3D's own, in the same style: the glyph of their plain letter in the same
place, and its mark in the empty rows above or below it. Their bands start two colors further on than the plain
letter's, so the two are told apart by color too, and a mark has the color of the band furthest from it.

The small letters go on from Task 60's a to k (draw_mechanics.py) and look like them: the letter in one color with a
shadow, over a plain scene with a floor. They have the capitals' board, 32 x 40, every glyph pixel a 4 x 4 block; the
marks of ç ğ ö ş ü are the same shapes as the capitals'.

    python3 Tools/level-art/draw_letters.py LevelSources/letters

Needs Pillow.
"""
import sys
from PIL import Image, ImageDraw

LETTERS = [
    ("A", [".###.", "#...#", "#...#", "#####", "#...#", "#...#", "#...#"]),
    ("B", ["####.", "#...#", "#...#", "####.", "#...#", "#...#", "####."]),
    ("C", [".####", "#....", "#....", "#....", "#....", "#....", ".####"]),
    ("D", ["####.", "#...#", "#...#", "#...#", "#...#", "#...#", "####."]),
    ("E", ["#####", "#....", "#....", "####.", "#....", "#....", "#####"]),
    ("F", ["#####", "#....", "#....", "####.", "#....", "#....", "#...."]),
    ("G", [".####", "#....", "#....", "#.###", "#...#", "#...#", ".###."]),
    ("H", ["#...#", "#...#", "#...#", "#####", "#...#", "#...#", "#...#"]),
    ("I", ["#####", "..#..", "..#..", "..#..", "..#..", "..#..", "#####"]),
    ("J", ["#####", "...#.", "...#.", "...#.", "...#.", "#..#.", ".##.."]),
    ("K", ["#...#", "#..#.", "#.#..", "##...", "#.#..", "#..#.", "#...#"]),
    ("L", ["#....", "#....", "#....", "#....", "#....", "#....", "#####"]),
    ("M", ["#...#", "##.##", "#.#.#", "#.#.#", "#...#", "#...#", "#...#"]),
    ("N", ["#...#", "##..#", "##..#", "#.#.#", "#..##", "#..##", "#...#"]),
    ("O", [".###.", "#...#", "#...#", "#...#", "#...#", "#...#", ".###."]),
    ("P", ["####.", "#...#", "#...#", "####.", "#....", "#....", "#...."]),
    ("Q", [".###.", "#...#", "#...#", "#...#", "#.#.#", "#..#.", ".##.#"]),
    ("R", ["####.", "#...#", "#...#", "####.", "#.#..", "#..#.", "#...#"]),
    ("S", [".####", "#....", "#....", ".###.", "....#", "....#", "####."]),
    ("T", ["#####", "..#..", "..#..", "..#..", "..#..", "..#..", "..#.."]),
    ("U", ["#...#", "#...#", "#...#", "#...#", "#...#", "#...#", ".###."]),
    ("V", ["#...#", "#...#", "#...#", "#...#", "#...#", ".#.#.", "..#.."]),
    ("W", ["#...#", "#...#", "#...#", "#.#.#", "#.#.#", "##.##", "#...#"]),
    ("X", ["#...#", "#...#", ".#.#.", "..#..", ".#.#.", "#...#", "#...#"]),
    ("Y", ["#...#", "#...#", ".#.#.", "..#..", "..#..", "..#..", "..#.."]),
    ("Z", ["#####", "....#", "...#.", "..#..", ".#...", "#....", "#####"]),
]

# id, the plain letter, and the mark's boxes (x0, y0, x1, y1), in cubes.
DOTS = [(10, 1, 13, 4), (18, 1, 21, 4)]


def cedilla(x):
    return [(x, 34, x + 2, 34), (x, 35, x + 4, 35), (x + 3, 36, x + 5, 37), (x - 2, 38, x + 4, 39)]


TURKISH = [
    ("c-cedilla", "C", cedilla(16)),
    ("g-breve", "G", [(9, 0, 11, 2), (11, 2, 20, 4), (20, 0, 22, 2)]),
    ("dotted-i", "I", [(14, 1, 17, 4)]),
    ("o-umlaut", "O", DOTS),
    ("s-cedilla", "S", cedilla(12)),
    ("u-umlaut", "U", DOTS),
]

COLORS = ["#ff586b", "#ff992e", "#ffe05a", "#51d5a0", "#b28aff"]
W, H, S, M = 32, 40, 4, 6


def rgb(h):
    return tuple(int(h[i:i + 2], 16) for i in (1, 3, 5)) + (255,)


def draw(glyph, first, mark, name):
    pal = ["#252b50"] + [COLORS[(first + o) % 5] for o in range(3)]
    im = Image.new('RGBA', (W, H), rgb(pal[0]))
    for y, row in enumerate(glyph):
        c = 1 if y < 2 else 2 if y < 5 else 3
        for x, ch in enumerate(row):
            if ch != '#':
                continue
            for dy in range(S):
                for dx in range(S):
                    im.putpixel((M + x * S + dx, M + y * S + dy), rgb(pal[c]))
    for x0, y0, x1, y1 in mark:
        for y in range(y0, y1 + 1):
            for x in range(x0, x1 + 1):
                im.putpixel((x, y), rgb(pal[3 if y < M else 1]))
    im.save(f"{sys.argv[1]}/letter-{name}.png")


for index, (letter, glyph) in enumerate(LETTERS):
    draw(glyph, index, [], letter.lower())
for name, plain, mark in TURKISH:
    index = ord(plain) - ord("A")
    draw(LETTERS[index][1], index + 2, mark, name)


# ---- The small letters --------------------------------------------------------------------------------------------

INK, WHT, ORA, YEL, RED, PINK = '#17101f', '#ffffff', '#ff8c1a', '#ffd23f', '#e0394a', '#ff9ec4'
BROWN, TAN, BLUE, SEA, SKY, NIGHT = '#7a4a21', '#d9a066', '#2f6fe0', '#2a93b8', '#bfe6f7', '#27305e'
CREAM, PURP, LILAC, SAND, RUST, TEAL = '#f6deb0', '#7b4bb3', '#c4a3e8', '#e8c98a', '#b5471b', '#1fa38a'
MINT, GRASS, DGRN = '#cde6c8', '#6cbf4a', '#2f7d4a'
NEAREST = 40

SMALL = {
    'l': ['###..', '..#..', '..#..', '..#..', '..#..', '..#..', '#####'],
    'm': ['###.##.', '#..#..#', '#..#..#', '#..#..#', '#..#..#', '#..#..#'],
    'n': ['#.###.', '##...#', '#....#', '#....#', '#....#', '#....#'],
    'o': ['.####.', '#....#', '#....#', '#....#', '#....#', '.####.'],
    'p': ['#.###.', '##...#', '#....#', '##...#', '#.###.', '#.....', '#.....'],
    'q': ['.###.#.', '#...##.', '#....#.', '#...##.', '.###.#.', '.....#.', '.....##'],
    'r': ['#.###.', '##...#', '#.....', '#.....', '#.....', '#.....'],
    's': ['.#####', '#.....', '.####.', '.....#', '.....#', '#####.'],
    't': ['.#....', '.#....', '#####.', '.#....', '.#....', '.#...#', '..###.'],
    'u': ['#....#', '#....#', '#....#', '#....#', '#...##', '.###.#'],
    'v': ['#.....#', '#.....#', '.#...#.', '.#...#.', '..#.#..', '...#...'],
    'w': ['#.....#', '#.....#', '#..#..#', '#..#..#', '#..#..#', '.##.##.'],
    'x': ['#....#', '.#..#.', '..##..', '..##..', '.#..#.', '#....#'],
    'y': ['#....#', '#....#', '#...##', '.###.#', '.....#', '#....#', '.####.'],
    'z': ['######', '....#.', '...#..', '..#...', '.#....', '######'],
    # The same as Task 60's c, g and (without its dot) i.
    'c': ['.####.', '#....#', '#.....', '#.....', '#....#', '.####.'],
    'g': ['.###.#', '#...##', '#....#', '#...##', '.###.#', '.....#', '.####.'],
    'dotless-i': ['###..', '..#..', '..#..', '..#..', '#####'],
}


def dots(y):
    return [(9, y, 12, y + 3), (19, y, 22, y + 3)]


def breve(y):
    return [(9, y, 11, y + 2), (11, y + 2, 20, y + 4), (20, y, 22, y + 2)]


def under(x, y):
    return [(x, y, x + 2, y), (x, y + 1, x + 4, y + 1), (x + 3, y + 2, x + 5, y + 3), (x - 2, y + 4, x + 4, y + 5)]


def small(name, ground, face, shade, x, y, scene, glyph=None, mark=()):
    im = Image.new('RGB', (W, H), rgb(ground)[:3])
    d = ImageDraw.Draw(im)
    scene(d)
    boxes = [(x + i * S, y + j * S, x + i * S + S - 1, y + j * S + S - 1)
             for j, row in enumerate(SMALL[glyph or name]) for i, ch in enumerate(row) if ch == '#'] + list(mark)
    for x0, y0, x1, y1 in boxes:
        d.rectangle((x0 + 1, y0 + 1, x1 + 1, y1 + 1), fill=shade)
    for b in boxes:
        d.rectangle(b, fill=face)
    colors = [c for _, c in im.getcolors()]
    for i, a in enumerate(colors):
        for b in colors[:i]:
            assert sum((p - q) ** 2 for p, q in zip(a, b)) ** .5 >= NEAREST, (name, a, b)
    assert len(colors) <= 6, (name, len(colors))
    im.convert('RGBA').save(f"{sys.argv[1]}/small-{name}.png")


def floor(d, y, c):
    d.rectangle((0, y, W - 1, H - 1), fill=c)


def spots(d, pts, c, r=1):
    for x, y in pts:
        d.rectangle((x, y, x + r, y + r), fill=c)


def _l(d):
    for y in range(2, 34, 8):
        d.rectangle((0, y, W - 1, y + 2), fill=WHT)
    floor(d, 34, GRASS)


def _m(d):
    d.polygon([(-4, 34), (8, 12), (20, 34)], fill=LILAC)
    d.polygon([(12, 34), (25, 8), (38, 34)], fill=LILAC)
    floor(d, 34, TEAL)


def _n(d):
    spots(d, [(3, 3), (13, 5), (24, 2), (28, 10), (2, 14)], WHT)
    d.ellipse((17, 1, 21, 5), fill=YEL)
    floor(d, 35, PURP)


def _o(d):
    d.ellipse((-2, 2, 33, 37), fill=YEL)
    floor(d, 36, SEA)


def _p(d):
    spots(d, [(2, 2), (10, 2), (18, 2), (26, 2), (16, 16), (12, 30), (20, 30), (28, 30)], WHT)
    floor(d, 36, RED)


def _q(d):
    d.rectangle((0, 0, 3, H - 1), fill=PURP)
    d.rectangle((28, 0, 31, H - 1), fill=PURP)
    floor(d, 36, YEL)


def _r(d):
    for k, c in enumerate((YEL, WHT)):
        d.arc((-6 + 4 * k, 2 + 4 * k, 37 - 4 * k, 60), 180, 360, fill=c, width=3)
    floor(d, 35, GRASS)


def _s(d):
    for y in (6, 16, 26):
        d.line([(0, y), (7, y - 3), (15, y), (23, y - 3), (31, y)], fill=SKY, width=2)
    floor(d, 34, SAND)


def _t(d):
    d.rectangle((15, 0, 31, H - 1), fill='#dcb468')  # SAND is too near CREAM
    floor(d, 35, BROWN)


def _u(d):
    d.polygon([(0, 0), (31, 0), (0, 39)], fill=PINK)
    floor(d, 34, PURP)


def _v(d):
    for x in range(0, 32, 8):
        d.rectangle((x, 0, x + 3, 33), fill=CREAM)
    floor(d, 34, DGRN)


def _w(d):
    for y in range(30, 40, 4):
        d.line([(0, y + 2), (5, y), (10, y + 2), (16, y), (21, y + 2), (26, y), (31, y + 2)], fill=WHT, width=2)
    d.ellipse((12, 2, 18, 8), fill=YEL)


def _x(d):
    for x in range(0, 32, 8):
        for y in range(0, 40, 8):
            if (x + y) // 8 % 2:
                d.rectangle((x, y, x + 7, y + 7), fill=TAN)
    floor(d, 36, BLUE)


def _y(d):
    for a in ((0, 0, 12, 0), (20, 0, 31, 0), (31, 8, 31, 22), (0, 8, 0, 22)):
        d.polygon([(16, 20), a[:2], a[2:]], fill=CREAM)
    d.ellipse((5, 9, 26, 30), fill=YEL)
    floor(d, 36, RUST)


def _z(d):
    d.ellipse((21, 0, 28, 7), fill=YEL)
    d.ellipse((18, 0, 25, 5), fill=NIGHT)
    spots(d, [(3, 4), (12, 2), (2, 33), (28, 14), (1, 18)], WHT, 0)
    floor(d, 35, TEAL)


def _c2(d):
    for i in range(-40, 32, 12):
        d.line([(i, 39), (i + 39, 0)], fill=WHT, width=4)


def _g2(d):
    d.ellipse((0, 6, 31, 34), fill=PINK)
    floor(d, 37, BLUE)


def _i2(d):
    d.rectangle((0, 0, 31, 5), fill=RED)
    for x in range(0, 32, 8):
        d.rectangle((x, 0, x + 3, 7), fill=WHT)
    floor(d, 34, BROWN)


def _o2(d):
    d.rectangle((2, 2, 29, 37), fill=MINT)


def _s2(d):
    floor(d, 20, YEL)
    floor(d, 38, RUST)


def _u2(d):
    for k, c in enumerate((SEA, SKY)):
        d.ellipse((-4 + 5 * k, 3 + 5 * k, 35 - 5 * k, 42 - 5 * k), fill=c)
    floor(d, 36, RED)


small('l', SKY, RED, INK, 6, 5, _l)
small('m', CREAM, BLUE, INK, 1, 9, _m)
small('n', NIGHT, ORA, RUST, 4, 10, _n)
small('o', SKY, RED, INK, 4, 9, _o)
small('p', PINK, PURP, INK, 4, 6, _p)
small('q', LILAC, WHT, INK, 3, 6, _q)
small('r', SKY, RUST, INK, 4, 10, _r)
small('s', SEA, YEL, INK, 4, 8, _s)
small('t', CREAM, TEAL, INK, 5, 5, _t)
small('u', YEL, BLUE, INK, 4, 8, _u)
small('v', MINT, PURP, INK, 2, 8, _v)
small('w', SEA, ORA, INK, 2, 6, _w)
small('x', SAND, RED, INK, 4, 8, _x)
small('y', YEL, SEA, INK, 4, 6, _y)
small('z', NIGHT, PINK, PURP, 4, 10, _z)
small('c-cedilla', PINK, DGRN, INK, 4, 6, _c2, 'c', under(14, 30))
small('g-breve', CREAM, TEAL, INK, 4, 8, _g2, 'g', breve(1))
small('dotless-i', SKY, ORA, INK, 6, 12, _i2)
small('o-umlaut', PURP, RED, INK, 4, 11, _o2, 'o', dots(4))
small('s-cedilla', LILAC, BLUE, INK, 4, 5, _s2, 's', under(14, 29))
small('u-umlaut', BLUE, YEL, INK, 4, 11, _u2, 'u', dots(4))

"""Draws the letter levels A-Z and Ç Ğ İ Ö Ş Ü (LevelSources/letters), one pixel per cube.

The design is cube-hunt's own (src/levels/letters.ts, from its commit b09c2e9), the same as its digits: a 32 x 40
board, a dark background (palette color 0), the letter's 5 x 7 glyph with every glyph pixel a 4 x 4 block of cubes,
6 cubes in from the top left, in three horizontal color bands (rows 0-1, 2-4, 5-6) whose colors step round five colors
with the letter's place in the alphabet. This script draws exactly that, so the pictures match cube-hunt's pixel for
pixel.

The six Turkish letters after Z are CubeHaul3D's own, in the same style: the glyph of their plain letter in the same
place, and its mark in the empty rows above or below it. Their bands start two colors further on than the plain
letter's, so the two are told apart by color too, and a mark has the color of the band furthest from it.

    python3 Tools/level-art/draw_letters.py LevelSources/letters

Needs Pillow.
"""
import sys
from PIL import Image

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

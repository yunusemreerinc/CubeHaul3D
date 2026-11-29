"""Draws the letter levels A-Z (LevelSources/letters), one pixel per cube.

The design is cube-hunt's own (src/levels/letters.ts, from its commit b09c2e9), the same as its digits: a 32 x 40
board, a dark background (palette color 0), the letter's 5 x 7 glyph with every glyph pixel a 4 x 4 block of cubes,
6 cubes in from the top left, in three horizontal color bands (rows 0-1, 2-4, 5-6) whose colors step round five colors
with the letter's place in the alphabet. This script draws exactly that, so the pictures match cube-hunt's pixel for
pixel.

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

COLORS = ["#ff586b", "#ff992e", "#ffe05a", "#51d5a0", "#b28aff"]
W, H, S, M = 32, 40, 4, 6


def rgb(h):
    return tuple(int(h[i:i + 2], 16) for i in (1, 3, 5)) + (255,)


out = sys.argv[1]
for index, (letter, glyph) in enumerate(LETTERS):
    pal = ["#252b50"] + [COLORS[(index + o) % 5] for o in range(3)]
    im = Image.new('RGBA', (W, H), rgb(pal[0]))
    for y, row in enumerate(glyph):
        c = 1 if y < 2 else 2 if y < 5 else 3
        for x, ch in enumerate(row):
            if ch != '#':
                continue
            for dy in range(S):
                for dx in range(S):
                    im.putpixel((M + x * S + dx, M + y * S + dy), rgb(pal[c]))
    im.save(f"{out}/letter-{letter.lower()}.png")

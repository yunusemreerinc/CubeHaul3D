"""Draws the number levels 0-99 (LevelSources/numbers), one pixel per cube.

The design is cube-hunt's own (src/levels/numbers.ts, from its commit b09c2e9): a 32 x 40 board, a dark background
(palette color 0), the digit's 5 x 7 glyph with every glyph pixel a 4 x 4 block of cubes, 6 cubes in from the top
left, in three horizontal color bands (rows 0-1, 2-4, 5-6) whose colors step round five colors with the digit. This
script draws exactly that, so the pictures match cube-hunt's pixel for pixel. The two-digit numbers 10-99 follow in the
same style on a 56 x 40 board (below).

    python3 Tools/level-art/draw_numbers.py LevelSources/numbers

Needs Pillow.
"""
import sys, json
from PIL import Image
DIGITS = [
  [".###.", "#...#", "#...#", "#...#", "#...#", "#...#", ".###."],
  ["..#..", ".##..", "..#..", "..#..", "..#..", "..#..", ".###."],
  [".###.", "#...#", "....#", "...#.", "..#..", ".#...", "#####"],
  ["####.", "....#", "....#", ".###.", "....#", "....#", "####."],
  ["...#.", "..##.", ".#.#.", "#..#.", "#####", "...#.", "...#."],
  ["#####", "#....", "#....", "####.", "....#", "....#", "####."],
  [".###.", "#....", "#....", "####.", "#...#", "#...#", ".###."],
  ["#####", "....#", "...#.", "..#..", ".#...", ".#...", ".#..."],
  [".###.", "#...#", "#...#", ".###.", "#...#", "#...#", ".###."],
  [".###.", "#...#", "#...#", ".####", "....#", "....#", ".###."],
]
COLORS = ["#ff586b", "#ff992e", "#ffe05a", "#51d5a0", "#b28aff"]
W,H,S,M = 32,40,4,6
def rgb(h): return tuple(int(h[i:i+2],16) for i in (1,3,5))+(255,)
out=sys.argv[1]
for d,glyph in enumerate(DIGITS):
    pal=["#252b50"]+[COLORS[(d+o)%5] for o in range(3)]
    im=Image.new('RGBA',(W,H),rgb(pal[0]))
    for y,row in enumerate(glyph):
        c = 1 if y<2 else 2 if y<5 else 3
        for x,ch in enumerate(row):
            if ch!='#': continue
            for dy in range(S):
                for dx in range(S):
                    im.putpixel((M+x*S+dx, M+y*S+dy), rgb(pal[c]))
    im.save(f"{out}/number-{d}.png")

# The two-digit numbers 10-99, in the same style on a wider board: the two glyphs side by side, one glyph pixel (4 cubes)
# apart, 6 cubes in from every side (56 x 40), the colors stepping round with the number as the digits' do.
W2 = M + 5 * S + S + 5 * S + M
for n in range(10, 100):
    pal = ["#252b50"] + [COLORS[(n + o) % 5] for o in range(3)]
    im = Image.new('RGBA', (W2, H), rgb(pal[0]))
    for k, d in enumerate((n // 10, n % 10)):
        x0 = M + k * 6 * S
        for y, row in enumerate(DIGITS[d]):
            c = 1 if y < 2 else 2 if y < 5 else 3
            for x, ch in enumerate(row):
                if ch != '#': continue
                for dy in range(S):
                    for dx in range(S):
                        im.putpixel((x0 + x * S + dx, M + y * S + dy), rgb(pal[c]))
    im.save(f"{out}/number-{n}.png")

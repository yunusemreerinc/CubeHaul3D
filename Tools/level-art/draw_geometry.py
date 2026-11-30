"""Draws the Geometry theme's levels (LevelSources/geometry), one pixel per cube.

Each level is a geometric shape on a blueprint: a 40 x 40 board, a blueprint-blue background (palette color 0), the
shape outlined in a light chalk line and filled in three horizontal color bands (its top, middle and bottom third),
the colors stepping round six colors with the level. The solids (cube, pyramid) show their faces in three shades
instead of bands. From the plainest shape to the busiest: circle, square, triangle, rectangle, diamond, oval, pentagon,
hexagon, octagon, star, cube and pyramid.

    python3 Tools/level-art/draw_geometry.py LevelSources/geometry

Needs Pillow. Drawn from simple shapes only (no outside artwork).
"""
import math, os, sys
from PIL import Image, ImageDraw

W = H = 40
BOARD, LINE = '#1b3a5c', '#e8f1fa'
COLORS = ['#ff586b', '#ff992e', '#ffe05a', '#51d5a0', '#5cc8ff', '#b28aff']
ORDER = ['circle', 'square', 'triangle', 'rectangle', 'diamond', 'oval', 'pentagon', 'hexagon', 'octagon', 'star', 'cube', 'pyramid']
NAMES = {s: s.capitalize() for s in ORDER}


def rgb(h): return tuple(int(h[i:i + 2], 16) for i in (1, 3, 5)) + (255,)


def regular(n, r, rot=-90, cx=19.5, cy=19.5):
    return [(cx + r * math.cos(math.radians(rot + 360 * k / n)), cy + r * math.sin(math.radians(rot + 360 * k / n))) for k in range(n)]


def star(points=5, r1=17, r2=7.5, cx=19.5, cy=20.5):
    pts = []
    for k in range(points * 2):
        r = r1 if k % 2 == 0 else r2
        a = math.radians(-90 + 180 * k / points)
        pts.append((cx + r * math.cos(a), cy + r * math.sin(a)))
    return pts


def flat(draw_mask):
    """A shape as a mask (filled pixels) drawn by draw_mask(ImageDraw) in white on black."""
    m = Image.new('L', (W, H), 0)
    draw_mask(ImageDraw.Draw(m))
    return m


MASKS = {
    'circle': lambda d: d.ellipse((4, 4, 35, 35), fill=255),
    'square': lambda d: d.rectangle((6, 6, 33, 33), fill=255),
    'triangle': lambda d: d.polygon([(19.5, 4), (36, 34), (3, 34)], fill=255),
    'rectangle': lambda d: d.rectangle((3, 10, 36, 29), fill=255),
    'diamond': lambda d: d.polygon([(19.5, 2), (34, 19.5), (19.5, 37), (5, 19.5)], fill=255),
    'oval': lambda d: d.ellipse((2, 9, 37, 30), fill=255),
    'pentagon': lambda d: d.polygon(regular(5, 17.5, cy=21), fill=255),
    'hexagon': lambda d: d.polygon(regular(6, 17.5, rot=0), fill=255),
    'octagon': lambda d: d.polygon(regular(8, 18, rot=22.5), fill=255),
    'star': lambda d: d.polygon(star(), fill=255),
}


def paint_flat(im, mask, colors):
    """The mask filled in three bands (top, middle, bottom third of its height) with a one-cube light outline."""
    px = mask.load()
    ys = [y for y in range(H) for x in range(W) if px[x, y]]
    top, bottom = min(ys), max(ys)
    span = bottom - top + 1
    for y in range(H):
        for x in range(W):
            if not px[x, y]: continue
            edge = any(not (0 <= x + dx < W and 0 <= y + dy < H and px[x + dx, y + dy]) for dx, dy in ((1, 0), (-1, 0), (0, 1), (0, -1)))
            band = min(2, (y - top) * 3 // span)
            im.putpixel((x, y), rgb(LINE if edge else colors[band]))


def solid_cube(im, colors):
    d = ImageDraw.Draw(im)
    top = [(19.5, 4), (35, 11), (19.5, 18), (4, 11)]
    left = [(4, 11), (19.5, 18), (19.5, 36), (4, 29)]
    right = [(19.5, 18), (35, 11), (35, 29), (19.5, 36)]
    for face, c in ((left, colors[1]), (right, colors[2]), (top, colors[0])):
        d.polygon(face, fill=rgb(c), outline=rgb(LINE))
    d.line([(19.5, 18), (19.5, 36)], fill=rgb(LINE))


def solid_pyramid(im, colors):
    d = ImageDraw.Draw(im)
    apex, l, m, r = (19.5, 3), (3, 31), (26, 36), (37, 28)
    d.ellipse((2, 30, 38, 38), fill=rgb(colors[2]))  # its shadow on the ground
    d.polygon([apex, l, m], fill=rgb(colors[0]), outline=rgb(LINE))
    d.polygon([apex, m, r], fill=rgb(colors[1]), outline=rgb(LINE))
    d.line([apex, m], fill=rgb(LINE))


if __name__ == '__main__':
    out = sys.argv[1]
    os.makedirs(out, exist_ok=True)
    for k, shape in enumerate(ORDER):
        colors = [COLORS[(k + o) % len(COLORS)] for o in range(3)]
        im = Image.new('RGBA', (W, H), rgb(BOARD))
        if shape == 'cube': solid_cube(im, colors)
        elif shape == 'pyramid': solid_pyramid(im, colors)
        else: paint_flat(im, flat(MASKS[shape]), colors)
        im.save(os.path.join(out, f'geometry-{shape}.png'))
        n = len({c for c in im.get_flattened_data()})
        print(f'geometry-{shape}: {NAMES[shape]}, {n} colours')

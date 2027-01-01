from kit import *
X = Theme('geometry', 'geom150-')


def cube(x, y, k, a, b, c):                                                # a cube seen from a corner; (x, y) is its top's middle
    h = k // 2; P(a, x, y - h, x + k, y, x, y + h, x - k, y); P(b, x - k, y, x, y + h, x, y + h + k, x - k, y + k); P(c, x + k, y, x, y + h, x, y + h + k, x + k, y + k)
def fan(x, y, r, n, cs, a=0):                                              # slices about a point
    for i in range(n): W(x - r, y - r, x + r, y + r, a + i * 360 / n, a + (i + 1) * 360 / n, cs[i % len(cs)])


@X('Tangram Cat', 'c')
def _():
    fill('m'); L('w', 1, 0, 44, 47, 44)
    for c, *p in (('r', 9, 4, 9, 14, 15, 9), ('O', 21, 4, 21, 14, 15, 9), ('y', 15, 9, 21, 15, 15, 21, 9, 15), ('g', 15, 21, 28, 34, 15, 43), ('b', 28, 21, 28, 43, 15, 43) if False else ('b', 15, 21, 30, 21, 30, 43), ('v', 30, 30, 30, 43, 38, 43), ('p', 38, 43, 45, 36, 45, 27, 38, 34)):
        with obj('w'): P(c, *p)


@X('Tangram Swan', 'B')
def _():
    fill('B'); R(0, 40, 47, 47, 'b'); wave('s', 43, 1, 12, 1)
    for c, *p in (('w', 12, 4, 20, 4, 20, 12), ('O', 12, 4, 12, 10, 4, 10), ('S', 20, 5, 20, 17, 13, 24, 13, 12), ('p', 13, 24, 20, 17, 27, 24), ('s', 13, 24, 27, 24, 20, 38) if False else ('s', 13, 25, 28, 25, 28, 39), ('u', 28, 25, 42, 39, 28, 39), ('m', 28, 24, 44, 12, 44, 38)):
        with obj('B'): P(c, *p)


@X('Tangram Sailboat', 's')
def _():
    fill('c'); R(0, 40, 47, 47, 't')
    for c, *p in (('r', 22, 3, 22, 31, 6, 31), ('o', 25, 7, 25, 19, 37, 19), ('b', 25, 20, 41, 31, 25, 31), ('v', 4, 33, 14, 43, 14, 33), ('g', 15, 33, 33, 33, 33, 43, 15, 43), ('P', 34, 33, 44, 33, 34, 43)):
        with obj('w'): P(c, *p)


@X('Eight-Pointed Mosaic Star', 't')
def _():
    fill('t')
    with obj('w'): R(9, 9, 38, 38, 'b'); P('b', 23.5, 2, 45, 23.5, 23.5, 45, 2, 23.5)
    N(23.5, 23.5, 15, 8, 22, 'y'); star(23.5, 23.5, 14, 'O', 8, .55); C(23.5, 23.5, 4, 'w')
    for x, y in ((0, 0), (47, 0), (0, 47), (47, 47)): C(x, y, 8, 'c'); C(x, y, 4, 'e')


@X('Pinwheel Quilt Block', 'w')
def _():
    fill('c')
    for i in range(3):
        for j in range(3):
            x, y = i * 16, j * 16
            for c, *p in (('r', 0, 0, 7, 0, 7, 7), ('b', 15, 0, 15, 7, 8, 7), ('r', 15, 15, 8, 15, 8, 8), ('b', 0, 15, 0, 8, 7, 8)) if (i + j) % 2 == 0 else (('g', 0, 0, 7, 0, 7, 7), ('o', 15, 0, 15, 7, 8, 7), ('g', 15, 15, 8, 15, 8, 8), ('o', 0, 15, 0, 8, 7, 8)): P(c, *[v + (x if k % 2 == 0 else y) for k, v in enumerate(p)])


@X('Rose Window of Circles', '3')
def _():
    fill('3'); C(23.5, 23.5, 22, '4')
    for (x, y), c in zip(around(23.5, 23.5, 15, 8), 'rbrbrbrb'): C(x, y, 5, c); C(x, y, 2, 'y')
    for (x, y), c in zip(around(23.5, 23.5, 7, 8, 22), 'gvgvgvgv'): C(x, y, 2, c)
    C(23.5, 23.5, 4, 'o'); C(23.5, 23.5, 1, 'w'); D('2', 4, 4, 1, 1, 42, 1, 1, 42, 42, 42)


@X('Spirograph Flower', 'V')
def _():
    fill('V')
    for (x, y), c in zip(around(23.5, 23.5, 10, 9), 'pysmpysmO'): A(x - 12, y - 12, x + 12, y + 12, 0, 360, c, 1)
    C(23.5, 23.5, 2, 'w')


@X('Three-Colour Honeycomb', 'N')
def _():
    fill('N')
    for j in range(5):
        for i in range(-1, 5): x, y = 6 + i * 12 + j % 2 * 6, 4 + j * 10; N(x, y, 6, 6, 0 if False else 90, 'oOy'[(i + j + j // 2) % 3]) if False else N(x, y, 6, 6, 0, 'oOy'[(i - j // 2 + 2 * (j % 2)) % 3])


@X('Nested Hexagon Tunnel', 'B')
def _():
    fill('B')
    for i, c in enumerate('vPkOyw'): N(23.5, 23.5, 23 - i * 4, 6, i * 8, c)


@X('Six Rings and a Bullseye', 'w')
def _():
    fill('m')
    for i, c in enumerate('wrwbwgwy'): C(23.5, 23.5, 22 - i * 3, c)


@X('Impossible Triangle', 'o')
def _():
    fill('o')
    with obj('4'): P('b', 23.5, 2, 29, 2, 46, 34, 40, 44, 7, 44, 1, 36) if False else P('s', 20, 3, 27, 3, 46, 36, 42, 43, 5, 43, 1, 36)
    P('b', 20, 3, 27, 3, 43, 31, 36, 31, 23.5, 10, 7, 38, 4, 41, 1, 36); P('B', 27, 3, 46, 36, 42, 43, 23.5, 11) if False else P('B', 46, 36, 42, 43, 5, 43, 9, 36, 33, 36, 36, 31, 43, 31)
    P('s', 23.5, 11, 27, 17, 16, 36, 33, 36, 9, 36, 5, 43, 2, 39); P('o', 23.5, 22, 30, 32, 17, 32); L('4', 1, 23.5, 10, 9, 36, 33, 36); L('4', 1, 27, 17, 17, 33, 30, 33, 20, 3) if False else L('4', 1, 23.5, 10, 36, 31, 43, 31)


@X('Isometric Block Staircase', 'T')
def _():
    fill('T')
    for i in range(4):
        for k in range(i + 1): cube(8 + i * 8 + 3, 33 - i * 4 + 4 - k * 8 + i * 0, 8, 'm', 'g', 'G') if False else None
    for x, y, n in ((11, 35, 1), (19, 31, 2), (27, 27, 3), (35, 23, 4)):
        for k in range(n): cube(x, y + 4 - k * 7 + (n - 1) * 3, 8, 'y', 'O', 'e')


@X('Origami Crane from Triangles', 'k')
def _():
    fill('k'); C(36, 37, 8, 'c')
    with obj('N'): P('r', 20, 26, 6, 4, 28, 22); P('R', 25, 25, 43, 5, 33, 28); P('p', 15, 30, 34, 26, 25, 39); P('r', 17, 29, 3, 14, 12, 32); P('R', 3, 14, 1, 21, 6, 18); P('R', 32, 27, 46, 24, 29, 34)


@X('Robot Built of Basic Shapes', 'y')
def _():
    fill('s')
    with obj('4'): R(14, 20, 33, 36, 'r'); N(23.5, 11, 9, 6, 0, 'o'); P('g', 14, 36, 22, 36, 18, 46, 11, 46); P('g', 33, 36, 25, 36, 29, 46, 36, 46); E(2, 20, 12, 28, 'v'); E(35, 20, 45, 28, 'v'); R(22, 1, 25, 3, 'P')
    C(20, 10, 2, 'w'); C(28, 10, 2, 'w'); R(20, 14, 28, 15, '4'); P('y', 23.5, 22, 30, 33, 17, 33); C(23.5, 30, 2, 'b')


@X('Train of Circles and Squares', 'l')
def _():
    fill('l'); R(0, 40, 47, 47, 'n')
    with obj('4'): R(4, 18, 16, 34, 'b'); R(17, 24, 31, 34, 'r'); P('O', 26, 24, 30, 24, 33, 14, 23, 14); R(33, 26, 45, 34, 'y'); P('v', 2, 18, 18, 18, 10, 9)
    for x in (10, 24, 39): 
        with obj('4'): C(x, 36, 4, 'w')
        C(x, 36, 1, 'r')
    R(8, 21, 13, 27, 'S'); N(39, 30, 3, 4, 45, 'g'); C(33, 8, 3, 'w'); C(40, 5, 2, 'w')


@X('Fish Made of Triangles', 'T')
def _():
    fill('T'); D('m', 2, 2, 5, 8, 9, 3, 3, 15, 41, 40)
    with obj('4'): P('O', 3, 24, 17, 10, 17, 38); P('o', 17, 10, 31, 24, 17, 24); P('r', 17, 38, 31, 24, 17, 24); P('y', 31, 24, 45, 11, 45, 24); P('k', 31, 24, 45, 37, 45, 24); P('p', 17, 9, 27, 9, 25, 16)
    C(11, 22, 2, 'w'); R(11, 22, 11, 22, '4')


@X('Bauhaus Poster', 'c')
def _():
    fill('c'); R(0, 0, 15, 29, 'r'); W(0, 14, 31, 45, 90, 270, '4') if False else C(28, 18, 14, 'b'); W(14, 4, 42, 32, 270, 90, 'y'); R(0, 30, 27, 35, '4'); P('O', 28, 47, 47, 28, 47, 47); H(9, 15, 6, 'c', 2); R(5, 39, 24, 40, 'r'); R(5, 43, 18, 44, '4'); R(44, 0, 45, 27, '4')


@X('Primary Colour Grid Painting', 'w')
def _():
    fill('w'); R(0, 0, 13, 17, 'r'); R(30, 20, 47, 37, 'b'); R(17, 40, 27, 47, 'y'); R(33, 0, 47, 8, 'y'); R(0, 33, 13, 47, '1'); R(17, 21, 27, 28, 'O')
    for v in (14, 28): R(v, 0, v + 2, 47, '4')
    for v in (18, 38): R(0, v, 47, v + 2, '4')
    R(0, 31, 16, 32, '4'); R(28, 9, 47, 11, '4')


@X('Tilted Shapes Composition', 'w')
def _():
    fill('c')
    with obj(None, turn=-28): R(6, 19, 42, 26, 'r'); R(20, 5, 24, 42, '4'); R(28, 10, 40, 13, 'b'); R(2, 31, 16, 34, 'o')
    C(36, 33, 7, '4'); C(36, 33, 3, 'O'); P('g', 4, 5, 15, 7, 6, 16); L('P', 2, 31, 3, 45, 11); R(8, 41, 24, 42, 'P')


@X('Sunburst of Wedges', 'O')
def _():
    fan(23.5, 34, 50, 20, 'yrO'[:2] + 'yO'); C(23.5, 34, 11, 'w'); C(23.5, 34, 8, 'r'); R(0, 40, 47, 47, 'B'); R(0, 38, 47, 39, 'w')


@X('Argyle Diamond Knit', 'B')
def _():
    fill('B')
    for i in range(-1, 4):
        for j in range(-1, 4): x, y = i * 16 + 8 * (j % 2), j * 12 + 6; P('r' if j % 2 else 't', x, y - 11, x + 7, y, x, y + 11, x - 7, y)
    for i in range(-3, 7): L('w', 1, i * 16 - 8, 0, i * 16 + 24, 48); L('w', 1, i * 16 + 24, 0, i * 16 - 8, 48)


@X('Herringbone Floor Tiles', 'n')
def _():
    fill('N')
    for i in range(-2, 8):
        for j in range(-2, 8):
            x, y = i * 12, j * 8; c = 'aoe'[(i * 2 + j) % 3]; d = 'eao'[(i + j) % 3]
            P(c, x, y, x + 5, y + 5, x + 5, y + 11, x, y + 6); P(d, x + 11, y, x + 6, y + 5, x + 6, y + 11, x + 11, y + 6)


@X('Fish-Scale Tile Wall', 'B')
def _():
    fill('B')
    for j in range(7, -1, -1):
        for i in range(-1, 7): x, y = i * 9 + (j % 2) * 4.5 + 2, j * 7 - 1; C(x, y, 5, 'w'); C(x, y, 4, 'tsbm'[(i + j * 2) % 4])


@X('Star Inside a Gold Circle', 'R')
def _():
    fill('R'); C(23.5, 23.5, 22, 'o'); C(23.5, 23.5, 19, 'B'); p = around(23.5, 23.5, 19, 5, -90) if False else around(23.5, 23.5, 18, 5)
    for i in range(5): L('y', 2, *p[i], *p[(i + 2) % 5])
    for x, y in p: C(x, y, 2, 'w')
    N(23.5, 23.5, 6, 5, 180 if False else 0, 'p')


@X('Cut Gem from Above', 'V')
def _():
    fill('V')
    with obj('w'): N(23.5, 23.5, 22, 8, 22, 's')
    p, q = around(23.5, 23.5, 20, 8, 22), around(23.5, 23.5, 11, 8, 22)
    for i in range(8): P('bsSsbBbB'[i], *p[i], *p[(i + 1) % 8], *q[(i + 1) % 8], *q[i])
    N(23.5, 23.5, 11, 8, 22, 'S'); P('w', 17, 17, 26, 17, 17, 26); star(38, 8, 4, 'w', 4, .3)


@X('Endless Square Knot', 'G')
def _():
    fill('G')
    with obj('w'): H(17, 17, 12, 'o', 4); H(30, 17, 12, 'r', 4); H(17, 30, 12, 's', 4); H(30, 30, 12, 'p', 4)
    A(5, 5, 29, 29, -40, 30, 'o', 4); A(18, 18, 42, 42, 150, 210, 'p', 4); R(22, 22, 25, 25, 'w')


@X('Shaded Ball on a Grid Floor', 'u')
def _():
    fill('u'); R(0, 28, 47, 47, 'V')
    for x in range(-60, 110, 12): L('p', 1, 23.5 + (x - 23.5) * .35, 28, x, 48)
    for y in (28, 31, 36, 43): R(0, y, 47, y, 'p')
    E(12, 36, 42, 43, '4'); C(22, 23, 16, 'O'); C(20, 20, 12, 'o'); C(17, 17, 6, 'y'); C(15, 15, 2, 'w')


@X('Low-Poly Fox Face', 't')
def _():
    fill('t')
    with obj('N'): P('O', 4, 3, 19, 13, 28, 13, 43, 3, 42, 26, 23.5, 45, 5, 26)
    P('e', 4, 3, 19, 13, 6, 20); P('e', 43, 3, 28, 13, 41, 20); P('o', 19, 13, 28, 13, 23.5, 30); P('w', 5, 26, 18, 27, 22, 40, 20, 42); P('w', 42, 26, 29, 27, 25, 40, 27, 42); P('c', 18, 27, 23.5, 30, 29, 27, 25, 40, 22, 40); P('4', 20, 40, 27, 40, 23.5, 45); P('4', 12, 22, 18, 24, 14, 26); P('4', 35, 22, 29, 24, 33, 26)


@X('Low-Poly Mountain Lake', 'k')
def _():
    fill('k'); N(36, 11, 6, 6, 0, 'y'); P('v', 0, 30, 16, 6, 24, 30); P('V', 16, 6, 24, 30, 34, 30); P('w', 16, 6, 11, 14, 16, 17, 21, 14); P('u', 24, 30, 36, 15, 47, 30); P('v', 36, 15, 40, 30, 47, 30)
    R(0, 30, 47, 47, 'b'); P('s', 0, 30, 20, 30, 0, 44); P('B', 47, 30, 28, 30, 47, 45); P('s', 24, 47, 30, 38, 38, 47); P('t', 0, 47, 12, 40, 20, 47)


@X('String Art Corner Curves', '4')
def _():
    fill('4')
    for i in range(0, 46, 4): L('p', 1, 1, i, i + 2, 46); L('s', 1, 46, 47 - i, 45 - i, 1)
    D('w', 1, 1, 1, 1, 46, 46, 1, 46, 46, 1); C(23.5, 23.5, 3, 'y')


@X('Folded Paper Fan', 'g')
def _():
    fill('m')
    with obj('4'): W(-1, 7, 48, 64, 200, 340, 'r')
    for i in range(8): W(-1, 7, 48, 64, 200 + i * 17.5, 208.7 + i * 17.5, 'y')
    with obj('4'): W(14, 24, 33, 46, 200, 340, 'P')
    with obj('4'): C(23.5, 36, 3, 'o')
    L('r', 2, 23, 39, 20, 46); L('r', 2, 24, 39, 28, 46)


@X('Rainbow Chevron Zigzag', 'w')
def _():
    fill('w')
    for i, c in enumerate('rOygsbvPrO'):
        y = i * 7 - 10
        for x in range(0, 48, 16): P(c, x, y + 8, x + 8, y, x + 15, y + 7, x + 15, y + 11, x + 8, y + 4, x, y + 12)


@X('Yin and Yang Halves', 't')
def _():
    fill('o'); C(23.5, 23.5, 22, 'r')
    C(23.5, 23.5, 19, 'w'); W(4, 4, 43, 43, 270, 90, '4'); C(23.5, 14, 9, 'w'); C(23.5, 33, 9, '4'); C(23.5, 14, 3, '4'); C(23.5, 33, 3, 'w')


@X('Kaleidoscope Snowflake', 'B')
def _():
    fill('B'); N(23.5, 23.5, 23, 6, 0, 'V')
    for r, n, k, c in ((18, 6, 5, 'p'), (13, 6, 4, 's'), (9, 12, 1, 'y')):
        for x, y in around(23.5, 23.5, r, n, 30 if r == 13 else 0): N(x, y, k, 4, 0, c)
    star(23.5, 23.5, 7, 'w', 6, .5); C(23.5, 23.5, 2, 'P')


@X('Windmill of Four Trapezoids', 's')
def _():
    fill('s')
    with obj('4'):
        for a, c in zip((0, 90, 180, 270), 'rygv'):
            p = [(0, 0), (0, -21), (13, -21), (13, -13)]; m = {0: lambda u, v: (u, v), 90: lambda u, v: (-v, u), 180: lambda u, v: (-u, -v), 270: lambda u, v: (v, -u)}[a]; P(c, *[w + 23.5 for u, v in p for w in m(u, v)])
    with obj('4'): C(23.5, 23.5, 3, 'w')


@X('Checkered Sphere', 'O')
def _():
    fill('o'); E(8, 41, 39, 46, 'd')
    for y in range(2, 43):
        h = (20 ** 2 - (y - 22) ** 2) ** .5 if abs(y - 22) <= 20 else 0
        for x in range(0, 48):
            if abs(x - 23.5) <= h:
                import math
                u = math.asin(max(-1, min(1, (x - 23.5) / max(h, 1)))); v = math.asin(max(-1, min(1, (y - 22) / 20))); R(x, y, x, y, ('P' if u > .7 else 'r') if (int((u + 3.2) / .52) + int((v + 3.2) / .52)) % 2 else ('1' if u > .7 else 'w'))


@X('Square Spiral Maze', 'y')
def _():
    fill('y'); L('B', 3, 4, 4, 43, 4, 43, 43, 4, 43, 4, 12, 35, 12, 35, 35, 12, 35, 12, 20, 27, 20, 27, 27, 20, 27); C(23, 24, 1, 'r'); C(1, 8, 1, 'r'); R(0, 7, 4, 9, 'O')

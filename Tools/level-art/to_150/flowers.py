from kit import *
X = Theme('flowers', 'flow150-')


def petals(x, y, r, n, c, line=None, w=.42, a=-90, inner=0):              # long round petals about a middle
    def one():
        for i in range(n):
            t = math.radians(a + 360 * i / n); px, py = x + r * .58 * math.cos(t), y + r * .58 * math.sin(t); k = r * w
            L(c, max(1, round(k)), x, y, px, py); C(px + r * .12 * math.cos(t), py + r * .12 * math.sin(t), k * .75, c)
    if line:
        with obj(line): one()
    else: one()
def tulip(x, y, c, h=10, s='g', e=None):
    R(x, y, x + 1, y + h, s)
    with obj(e) if e else obj(): P(c, x - 4, y - 8, x - 2, y - 5, x + .5, y - 9, x + 3, y - 5, x + 5, y - 8, x + 5, y - 1, x + 2, y + 2, x - 1, y + 2, x - 4, y - 1)
def vase(x0, y0, x1, y1, c, line='4'):
    m = (x0 + x1) / 2
    with obj(line): P(c, m - 4, y0, m + 4, y0, m + 3, y0 + 4, x1, (y0 + y1) / 2 + 2, x1 - 3, y1, x0 + 3, y1, x0, (y0 + y1) / 2 + 2, m - 3, y0 + 4)


@X('Sunflowers in a Blue Vase', 'O')
def _():
    fill('O'); R(0, 40, 47, 47, 'n'); vase(13, 28, 34, 45, 'b')
    for x, y in ((11, 18), (36, 18), (23.5, 11)): L('g', 2, x, y, 23.5, 30); 
    for x, y in ((11, 18), (36, 18), (23.5, 11)): petals(x, y, 10, 10, 'y', None, .4); C(x, y, 4, 'N')
    R(17, 36, 30, 38, 'w')


@X('Tulip Field and a Windmill', 's')
def _():
    fill('s'); R(0, 27, 47, 47, 'g'); cloud(9, 7, 12)
    with obj('4'): P('n', 30, 14, 38, 14, 41, 30, 27, 30)
    R(32, 24, 36, 30, 'w'); L('w', 2, 24, 4, 44, 23); L('w', 2, 44, 4, 24, 23); C(34, 13.5, 2, 'r')
    for y, c in ((29, 'p'), (33, 'r'), (38, 'y'), (44, 'v')):
        R(0, y, 47, y + 2 + (y > 35), c)
        for x in range((y % 3) * 2, 48, 6): R(x, y + 2, x, y + 4, 'G')


@X('Rose Under a Glass Dome', 'V')
def _():
    fill('V'); D('y', 1, 1, 4, 6, 42, 9, 6, 28, 43, 31)
    E(9, 2, 38, 34, 'b'); R(9, 18, 38, 39, 'b'); L('g', 2, 23.5, 20, 23.5, 38); leaf(23, 31, -8, -5, 'g'); leaf(24, 28, 8, -5, 'g')
    with obj('R'): C(23.5, 15, 7, 'r')
    A(19, 11, 28, 19, 0, 270, 'R', 1); C(24, 15, 1, 'R'); A(10, 3, 37, 33, 190, 240, 'w', 2); C(31, 36, 2, 'r'); R(23, 0, 24, 2, 'o')
    with obj('N'): R(6, 39, 41, 44, 'n')


@X('Cherry Branch by the Moon', 'B')
def _():
    fill('B'); C(31, 15, 12, 'c'); L('N', 4, 0, 42, 16, 30, 46, 22); L('N', 2, 16, 30, 22, 14, 34, 6); L('N', 2, 30, 26, 38, 36)
    for x, y in ((9, 34), (19, 24), (23, 13), (34, 7), (30, 25), (41, 23), (38, 35), (16, 32)): petals(x, y, 4, 5, 'p', None, .5); R(x, y, x, y, 'R')
    D('q', 2, 2, 8, 12, 14, 44, 27, 41, 44, 44, 5, 24)


@X('Hibiscus with a Long Stamen', 't')
def _():
    fill('t'); leaf(22, 30, -24, 12, 'G', 'g'); leaf(26, 30, 24, 14, 'G', 'g'); leaf(24, 20, 22, -18, 'G', 'g')
    petals(23, 23, 21, 5, 'r', 'R', .55); C(23, 23, 4, 'R'); L('y', 2, 23, 23, 38, 10)
    for x, y in ((34, 9), (38, 7), (41, 11), (37, 13)): C(x, y, 1, 'o')


@X('Bumblebee in a Clover Patch', 'l')
def _():
    fill('l'); R(0, 32, 47, 47, 'g')
    for x, y in ((8, 30), (36, 34), (22, 40)):
        R(x, y, x + 1, 47, 'G'); C(x + .5, y - 4, 6, 'q'); rays(x + .5, y - 1, 0, 9, 7, 'p', 1, 180); C(x + .5, y - 7, 3, 'p')
    for x, y in ((3, 43), (30, 45), (44, 44)): C(x - 2, y, 2, 'G'); C(x + 2, y, 2, 'G'); C(x, y - 3, 2, 'G')
    with obj('4'): E(17, 9, 36, 22, 'y'); E(20, 2, 27, 12, 'w'); E(26, 2, 33, 12, 'w')
    for x in (22, 28): R(x, 9, x + 2, 22, '4')
    R(33, 13, 34, 14, '4')


@X('Flower Crown for a Queen', 'u')
def _():
    fill('u')
    with obj('N'): E(10, 14, 37, 46, 'n'); E(13, 16, 34, 42, 'c')
    R(13, 16, 34, 21, 'n'); D('4', 2, 3, 18, 27, 28, 27); R(22, 32, 25, 33, 'k'); A(18, 33, 29, 39, 20, 160, 'R', 1)
    for i, (x, c) in enumerate(((8, 'r'), (15, 'w'), (23.5, 'p'), (32, 'w'), (39, 'r'))): y = 17 - (2 - abs(i - 2)) * 4; C(x - 3, y + 2, 3, 'g'); petals(x, y, 6, 6, c, None, .5); C(x, y, 1, 'o')


@X('Hummingbird at a Red Trumpet', 'm')
def _():
    fill('m'); L('G', 2, 47, 4, 38, 12, 36, 30)
    with obj('R'): P('r', 24, 15, 27, 12, 37, 13, 42, 16, 37, 20, 27, 21, 24, 24)
    with obj('R'): P('r', 24, 33, 27, 30, 37, 31, 42, 34, 37, 38, 27, 39, 24, 42)
    with obj('4'): E(4, 17, 18, 29, 't'); P('t', 6, 25, 1, 39, 7, 35, 12, 28); P('s', 8, 18, 3, 4, 14, 10, 16, 18); C(15, 17, 4, 't')
    E(10, 21, 18, 28, 'P'); R(16, 16, 17, 17, '4'); L('4', 1, 18, 18, 27, 18)


@X('Pressed Flower in a Frame', 'e')
def _():
    fill('e'); stripes(0, 47, 'k', 12, 2)
    with obj('N'): R(5, 2, 42, 45, 'o')
    R(9, 6, 38, 41, 'c'); L('g', 1, 23, 20, 23, 38, 20, 40); leaf(23, 34, -8, -6, 'g'); leaf(23, 31, 8, -6, 'g'); petals(23, 17, 10, 8, 'v', None, .36); C(23, 17, 2, 'y'); T(29, 36, '9', 'n')


@X('Flower Cart at the Corner', 's')
def _():
    fill('c'); R(0, 40, 47, 47, '2')
    with obj('4'): P('p', 3, 8, 44, 8, 47, 15, 0, 15); R(5, 15, 6, 32, 'N'); R(41, 15, 42, 32, 'N'); P('t', 3, 29, 44, 29, 40, 39, 7, 39)
    stripes(8, 14, 'w', 12, 6, 6, 42)
    for i, x in enumerate(range(9, 42, 6)): R(x, 24, x, 29, 'g'); bloom(x, 22 + i % 2 * 3, 3, 'rywOrv'[i], 'w' if i != 2 else 'y', 6)
    wheel(13, 40, 5, '4', 'o'); wheel(34, 40, 5, '4', 'o')


@X('Bluebell Wood Path', 'G')
def _():
    fill('l'); R(0, 24, 47, 47, 'b'); P('a', 20, 24, 27, 24, 38, 47, 9, 47)
    for x, w in ((3, 5), (13, 3), (32, 3), (41, 5)): R(x, 0, x + w, 30 + w, 'N')
    R(0, 0, 47, 6, 'g'); dots(26, 46, 'v', 8, 2); P('a', 20, 26, 27, 26, 37, 47, 10, 47)
    for x, w in ((3, 5), (41, 5)): R(x, 20, x + w, 36, 'N')
    D('G', 1, 3, 5, 41, 43, 40, 2, 45, 46, 45)


@X('Wedding Bouquet with Pearls', 'S')
def _():
    fill('b')
    for a, b in ((-15, 5), (15, 5), (-12, -6), (12, -6)): leaf(23.5, 20, a * 1.3, b * 1.4, 'g')
    for x, y in ((15, 14), (32, 14), (23.5, 9), (14, 23), (33, 23), (23.5, 19), (23.5, 28)):
        with obj('1'): C(x, y, 5, 'w')
        A(x - 3, y - 3, x + 3, y + 3, 0, 250, 'q', 1); R(x, y, x, y, 'p')
    with obj('4'): P('q', 19, 33, 28, 33, 30, 46, 17, 46)
    D('w', 2, 2, 20, 35, 26, 35, 23, 39, 20, 43, 26, 43)


@X('Poppies in Golden Wheat', 'y')
def _():
    fill('s'); R(0, 18, 47, 47, 'o')
    for i, x in enumerate(range(1, 48, 4)): R(x, 20 + i % 3 * 2, x, 47, 'd'); E(x - 1, 14 + i % 3 * 2, x + 1, 22 + i % 3 * 2, 'y')
    for x, y, r in ((11, 30, 8), (34, 27, 9), (24, 41, 6)):
        R(x, y, x + 1, 47, 'G')
        with obj('R'): C(x - r // 2, y, r // 2 + 1, 'r'); C(x + r // 2, y, r // 2 + 1, 'r'); C(x, y - r // 2, r // 2 + 1, 'r'); C(x, y + r // 3, r // 2 + 1, 'r')
        C(x, y, 2, '4')


@X('Hyacinth in a Glass Bulb Jar', 'c')
def _():
    fill('k'); R(0, 41, 47, 47, 'w')
    for dx, dy in ((-11, -18), (11, -18), (-7, -14), (7, -14)): leaf(23.5, 30, dx, dy, 'g')
    for y in range(4, 24, 4):
        w = 6 - abs(y - 12) // 4
        for x in range(-w, w + 1, 4): C(23.5 + x, y, 2, 'v'); R(23 + x, y, 23 + x, y, 'u')
    with obj('4'): P('S', 17, 31, 30, 31, 29, 34, 35, 44, 12, 44, 18, 34)
    with obj('N'): E(17, 25, 30, 34, 'a')
    for x in (19, 23, 27): L('w', 1, x, 35, x - 1, 42)


@X('Wisteria over a Garden Gate', 'S')
def _():
    fill('S'); R(0, 38, 47, 47, 'l'); R(4, 8, 7, 44, 'N'); R(40, 8, 43, 44, 'N'); R(0, 6, 47, 9, 'n')
    for i, x in enumerate(range(2, 48, 6)): h = 14 + (i * 5) % 9; P('u' if i % 2 else 'v', x - 3, 9, x + 4, 9, x + .5, 9 + h); D('w', 1, 1, x, 13, x + 1, 17)
    for x in range(12, 36, 5): R(x, 29, x + 1, 43, 'N')
    R(8, 32, 39, 33, 'N'); R(8, 40, 39, 41, 'N'); C(9, 5, 4, 'g'); C(25, 4, 4, 'g'); C(39, 5, 4, 'g')


@X('Ikebana with a Single Lily', 'R')
def _():
    fill('R'); C(31, 17, 14, 'e'); R(0, 41, 47, 47, '4')
    L('N', 2, 18, 36, 12, 18, 18, 5); L('N', 1, 12, 20, 5, 12); L('g', 1, 21, 36, 30, 20); leaf(22, 35, 18, 2, 'g')
    with obj('k'): petals(31, 18, 11, 6, 'w', None, .34)
    C(31, 18, 2, 'o'); R(17, 4, 18, 5, 'p'); R(5, 11, 6, 12, 'p')
    with obj('2'): P('3', 8, 36, 33, 36, 29, 42, 12, 42)


@X('Flower Clock in the Square', 'g')
def _():
    fill('g')
    for i, (x, y) in enumerate(around(23.5, 23.5, 20, 20)): C(x, y, 3, 'ry'[i % 2])
    C(23.5, 23.5, 16, 'l')
    for x, y in around(23.5, 23.5, 12, 12): R(x, y, x + 1, y + 1, 'w')
    for x, y in around(23.5, 23.5, 12, 4): bloom(x, y, 2, 'P', 'w', 5)
    L('N', 3, 23.5, 23.5, 31, 15); L('N', 2, 23.5, 23.5, 14, 30); C(23.5, 23.5, 2, 'o')


@X('Daisy Chain Necklace', 'b')
def _():
    fill('b'); A(6, 0, 41, 42, 0, 360, 'l', 1)
    for x, y in around(23.5, 21, 17, 9, 90): petals(x, y, 6, 8, 'w', None, .4); C(x, y, 2, 'o')
    heart(23.5, 20, 5, 'p')


@X('Snowdrops Under the Snow', 'B')
def _():
    fill('b'); D('w', 2, 2, 5, 5, 15, 12, 30, 4, 41, 11, 24, 18, 3, 20); hills(38, 'w', 24, 30, 5)
    for x, h, s in ((11, 20, 1), (24, 26, 1), (37, 20, -1)):
        L('g', 2, x, 41, x, 41 - h, x + 4 * s, 39 - h); leaf(x, 42, -5, -14, 'G'); leaf(x, 42, 5, -13, 'G'); k = x + 5 * s
        with obj('B'): P('w', k, 38 - h, k + 4, 48 - h, k + 1, 46 - h, k, 50 - h, k - 1, 46 - h, k - 4, 48 - h)
        R(k - 1, 45 - h, k + 1, 45 - h, 'l')


@X('Mandala of Lotus Petals', 'V')
def _():
    fill('V'); petals(23.5, 23.5, 25, 12, 'v', None, .26); petals(23.5, 23.5, 21, 8, 'P', None, .36); petals(23.5, 23.5, 15, 8, 'p', None, .36, -67.5); petals(23.5, 23.5, 10, 8, 'q', None, .36); C(23.5, 23.5, 4, 'o'); C(23.5, 23.5, 1, 'R')
    for x, y in ((3, 3), (44, 3), (3, 44), (44, 44)): C(x, y, 2, 'o')


@X('Fox Hiding in Foxgloves', 'm')
def _():
    fill('m'); R(0, 38, 47, 47, 'g')
    with obj('4'): P('O', 9, 24, 10, 8, 19, 15, 28, 15, 37, 8, 38, 24, 23.5, 40)
    P('w', 9, 25, 20, 30, 23.5, 40); P('w', 38, 25, 27, 30, 23.5, 40); R(16, 22, 18, 24, '4'); R(29, 22, 31, 24, '4'); C(23.5, 37, 2, '4'); P('N', 12, 12, 16, 16, 12, 18); P('N', 35, 12, 31, 16, 35, 18)
    for x, t in ((4, 8), (43, 6), (11, 29), (36, 29)):
        R(x, t, x, 47, 'G')
        for i, y in enumerate(range(t + 2, 44, 5)): k = 1 if i % 2 else -1; E(x - 2 + k * 2, y, x + 2 + k * 2, y + 4, 'P'); R(x + k * 2, y + 3, x + k * 2, y + 4, 'q')


@X('Blossoms Floating Downstream', 'T')
def _():
    fill('T'); P('t', 12, 0, 32, 0, 42, 20, 30, 47, 4, 47, 18, 24); 
    for y in (7, 19, 31, 43): L('m', 1, 15 + y // 6, y, 24 + y // 6, y + 2)
    for x, y, c in ((20, 8, 'p'), (32, 20, 'w'), (22, 31, 'p'), (13, 42, 'w')): petals(x, y, 6, 5, c, None, .5); C(x, y, 1, 'o')
    for x, y, r in ((5, 12, 6), (43, 8, 5), (43, 36, 7), (6, 32, 5)): E(x - r, y - r // 2, x + r, y + r // 2 + 1, '2')


@X('Delft Vase of Anemones', 'y')
def _():
    fill('y'); R(0, 41, 47, 47, 'O'); vase(11, 24, 36, 45, 'w')
    petals(23.5, 37, 6, 6, 'b', None, .35); D('b', 2, 2, 14, 36, 32, 36); R(20, 25, 27, 26, 'b')
    for x, y, c in ((12, 15, 'r'), (35, 15, 'v'), (23.5, 9, 'P')): L('g', 2, x, y, 23.5, 25)
    for x, y, c in ((12, 15, 'r'), (35, 15, 'v'), (23.5, 9, 'P')): petals(x, y, 9, 7, c, None, .5); C(x, y, 3, 'w'); C(x, y, 1, '4')


@X('Flower Truck Full of Blooms', 'l')
def _():
    fill('S'); R(0, 37, 47, 47, '3'); D('w', 5, 1, 3, 43, 21, 43, 39, 43)
    for x, y, c in ((5, 19, 'r'), (12, 15, 'y'), (19, 18, 'p'), (26, 15, 'v'), (9, 22, 'w'), (23, 22, 'O')): C(x, y + 4, 4, 'g')
    for x, y, c in ((5, 19, 'r'), (12, 15, 'y'), (19, 18, 'p'), (26, 15, 'w'), (23, 22, 'O')): bloom(x, y, 4, c, 'N')
    with obj('4'): R(2, 25, 29, 36, 'b'); P('b', 30, 36, 30, 16, 39, 16, 42, 26, 46, 27, 46, 36)
    P('w', 32, 25, 32, 18, 38, 18, 40, 25); wheel(10, 38, 5); wheel(38, 38, 5); R(5, 29, 26, 31, 'w')


@X('Anthurium Shiny Red Heart', 'w')
def _():
    fill('m'); leaf(20, 46, -18, -24, 'G', 'g'); leaf(30, 46, 16, -22, 'G', 'g'); L('g', 2, 24, 26, 24, 47)
    with obj('R'): heart(23.5, 20, 16, 'r')
    with obj('O'): L('y', 4, 23.5, 20, 30, 4)
    L('k', 2, 12, 16, 12, 12, 15, 9); D('o', 1, 1, 26, 12, 28, 8, 25, 16)


@X('Chrysanthemum Firework', '4')
def _():
    fill('B'); rays(23.5, 23.5, 8, 23, 32, 'O', 2); rays(23.5, 23.5, 6, 18, 24, 'o', 2, 4); rays(23.5, 23.5, 3, 12, 18, 'y', 2); C(23.5, 23.5, 4, 'w'); C(23.5, 23.5, 2, 'O')
    D('r', 2, 2, 3, 3, 43, 3, 3, 43, 43, 43)


@X('Hanging Petunia Basket', 'k')
def _():
    fill('c'); R(0, 0, 47, 2, 'n'); L('3', 1, 24, 2, 9, 23); L('3', 1, 24, 2, 39, 23)
    with obj('N'): K(8, 8, 39, 42, 0, 180, 'n')
    for x in (13, 19, 28, 34): L('a', 1, x, 26, 23 + (x - 23) // 3, 41)
    for x, y, c in ((7, 24, 'P'), (17, 21, 'w'), (28, 20, 'P'), (39, 24, 'v'), (22, 28, 'v'), (34, 29, 'w'), (5, 34, 'v'), (43, 34, 'P')): C(x, y + 3, 3, 'g')
    for x, y, c in ((7, 24, 'P'), (17, 21, 'w'), (28, 20, 'P'), (39, 24, 'v'), (22, 28, 'v'), (34, 29, 'w'), (5, 34, 'v'), (43, 34, 'P')): C(x, y, 4, c); R(x, y, x, y, 'y')


@X('Plumeria Lei on the Sand', 'c')
def _():
    fill('b'); wave('w', 11, 2, 16, 3); R(0, 15, 47, 47, 'c'); wave('S', 14, 2, 16, 2); R(0, 18, 47, 47, 'c')
    for i, (x, y) in enumerate(around(23.5, 31, 13, 8)): 
        with obj('a'): petals(x, y, 6, 5, 'w' if i % 2 else 'p', None, .5)
        C(x, y, 1, 'o')
    star(23.5, 31, 5, 'O')


@X('Amaryllis in a Tin Can', 'G')
def _():
    fill('G'); D('g', 3, 3, 5, 5, 38, 4, 3, 27, 42, 30); R(0, 42, 47, 47, 'n'); R(22, 18, 25, 32, 'g'); leaf(20, 33, -14, -12, 'l')
    with obj('R'): petals(14, 13, 11, 6, 'r', None, .38); petals(33, 13, 11, 6, 'r', None, .38, -60)
    for x in (14, 33): C(x, 13, 3, 'w'); L('y', 1, x, 13, x + 4, 17)
    with obj('4'): R(14, 29, 33, 44, '1'); R(14, 33, 33, 40, 'w')
    T(18, 34, 'TEA', 'b')


@X('Cornflowers and a Ladybird', 'o')
def _():
    fill('c')
    for x, y, r in ((13, 14, 11), (34, 19, 11)):
        L('G', 2, x, y, 23 + (x - 23) // 4, 47); rays(x, y, 3, r, 10, 'b', 3); rays(x, y, 2, 6, 8, 'v', 2, 18); C(x, y, 2, 'V')
    leaf(20, 42, -13, -8, 'g'); leaf(27, 42, 14, -7, 'g')
    with obj('4'): C(38, 35, 4, 'r')
    R(38, 31, 38, 39, '4'); D('4', 1, 1, 36, 34, 40, 34, 36, 37, 40, 37)


@X('Butterfly on a Lilac Cone', 'q')
def _():
    fill('q'); R(22, 36, 24, 47, 'G'); leaf(23, 42, -17, -7, 'g', 'l'); leaf(23, 42, 17, -6, 'g', 'l')
    for y in range(6, 40, 4):
        w = 2 + y // 4
        for x in range(-w, w + 1, 4): C(23 + x, y, 2, 'v'); R(23 + x, y - 1, 23 + x, y - 1, 'u')
    with obj('4'): P('o', 33, 15, 45, 3, 46, 15); P('o', 33, 16, 45, 18, 41, 28); L('4', 2, 30, 20, 36, 12)
    D('w', 2, 2, 42, 7, 42, 21)


@X('Edelweiss on a Cliff Edge', 'b')
def _():
    fill('b'); mount(36, 47, 22, 34, 'S', 'w'); P('3', 0, 20, 16, 28, 22, 47, 0, 47); P('2', 0, 20, 16, 28, 6, 32)
    L('g', 2, 15, 30, 20, 18); L('g', 2, 12, 30, 8, 24)
    with obj('B'): petals(21, 15, 12, 8, 'w', None, .3)
    C(21, 15, 3, 'y'); D('o', 1, 1, 20, 14, 22, 15, 21, 17)


@X('Protea Crown in Firelight', 'N')
def _():
    fill('N'); R(0, 39, 47, 47, 'e'); R(21, 34, 26, 47, 'g')
    with obj('N'):
        for dx, dy in ((-20, -12), (20, -12), (-15, -22), (15, -22), (-8, -28), (8, -28), (0, -30)): leaf(23.5, 36, dx, dy, 'p')
        for dx, dy in ((-13, -11), (13, -11), (-7, -16), (7, -16)): leaf(23.5, 37, dx, dy, 'P')
        E(16, 14, 31, 35, 'c')
    for x in (19, 23, 27): L('o', 1, 23.5, 34, x, 17)


@X('Rainbow Row of Tulips', 'S')
def _():
    fill('S'); R(0, 38, 47, 47, 'n')
    for i, c in enumerate('rOygbv'):
        x = 4 + i * 8; h = 14 + i % 2 * 4; leaf(x, 41, -5, -12, 'G'); leaf(x, 41, 5, -12, 'G'); tulip(x, h, c, 27)


@X('Vine of Blue Morning Bells', 'O')
def _():
    fill('y'); wave_v(24, 0, 47, 'G', 6, 30, 2)
    for x, y, r in ((13, 10, 9), (35, 23, 9), (14, 37, 9)):
        with obj('B'): C(x, y, r, 'b')
        star(x, y, r - 1, 's', 5, .5); C(x, y, 2, 'w')
    leaf(28, 8, 14, -4, 'g', 'l'); leaf(20, 24, -15, -2, 'g', 'l'); leaf(28, 38, 15, 4, 'g', 'l')


@X('Child Holding a Giant Daisy', 'g')
def _():
    fill('s'); R(0, 37, 47, 47, 'l'); R(31, 20, 32, 44, 'G'); person(15, 44, 'r', 'B', h=22, hair='N', arms=((11, -3), (-5, 1)))
    with obj('b'): petals(31, 15, 16, 10, 'w', None, .32)
    C(31, 15, 5, 'o'); leaf(32, 34, 11, -5, 'g')

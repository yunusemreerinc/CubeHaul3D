from kit import *
X = Theme('cells', 'cell150-')


def smile(x, y, d=4, c='4', k=2): R(x - d, y, x - d + k - 1, y + k, c); R(x + d - k + 1, y, x + d, y + k, c); A(x - d, y, x + d, y + d * 2, 20, 160, c, 1)
def germ(x, y, r, c, n=10, edge='4', w=2):                                 # a round germ with knobs
    with obj(edge):
        for u, v in around(x, y, r + 4, n): L(c, w, x, y, u, v); C(u, v, 1, c)
        C(x, y, r, c)
def lens(c='w', rim='4'):                                                  # the round view down a microscope
    fill(rim); C(23.5, 23.5, 22, c)


@X('Microscope on a Lab Bench', 'm')
def _():
    fill('m'); R(0, 41, 47, 47, 'n')
    with obj('4'): R(8, 36, 37, 41, 'B'); A(8, 9, 38, 41, 275, 70, 'B', 5)
    with obj('4', turn=-20, at=(20, 16)): R(15, 4, 24, 24, 'w'); R(17, 0, 22, 4, '4'); R(17, 24, 22, 30, '1')
    with obj('4'): R(9, 31, 30, 34, '2')
    R(15, 29, 24, 30, 's'); C(19, 30, 1, 'r'); C(36, 30, 2, 'o')


@X('Petri Dish of Bright Spots', '1')
def _():
    fill('1'); C(23.5, 23.5, 22, 'w'); C(23.5, 23.5, 20, 'c')
    for x, y, r, c, e in ((15, 14, 6, 'r', 'P'), (31, 13, 4, 'y', 'o'), (34, 25, 5, 'g', 'G'), (14, 29, 4, 'b', 'B'), (25, 34, 6, 'v', 'V'), (23, 22, 3, 'o', 'b')): C(x, y, r, c); C(x, y, max(1, r - 3), e)


@X('Twisted DNA Ladder', 'B')
def _():
    import math
    fill('B')
    for y in range(1, 48, 4):
        a = math.sin(y / 7.6) * 14; R(min(23.5 - a, 23.5 + a), y, 23.5, y + 1, 'y' if y % 8 == 1 else 'g'); R(23.5, y, max(23.5 - a, 23.5 + a), y + 1, 'r' if y % 8 == 1 else 'p')
    for s, c in ((1, 's'), (-1, 'w')): L(c, 4, *[v for y in range(-1, 50) for v in (23.5 + s * math.sin(y / 7.6) * 14, y)])


@X('Pair of Chromosomes', 'v')
def _():
    fill('V')
    for x, c, e in ((13, 'p', 'P'), (34, 's', 'b')):
        with obj('w'): L(c, 7, x - 5, 8, x, 23, x - 5, 39); L(c, 7, x + 5, 8, x, 23, x + 5, 39)
        for y in (10, 15, 31, 36): R(x - 7, y, x - 2, y + 1, e); R(x + 2, y, x + 7, y + 1, e)
        C(x, 23, 3, 'y')


@X('Purple Spiky Virus', 'y')
def _():
    fill('y')
    germ(23.5, 23.5, 13, 'v', 12, '4', 3); C(18, 17, 3, 'u'); R(18, 21, 20, 24, 'w'); R(27, 21, 29, 24, 'w'); R(19, 22, 20, 24, '4'); R(27, 22, 28, 24, '4'); L('4', 2, 19, 31, 24, 28, 29, 31)


@X('Bacteriophage Landing', 'T')
def _():
    fill('T'); E(-8, 37, 55, 70, 'g'); E(-8, 40, 55, 70, 'l'); D('G', 4, 2, 8, 43, 30, 44, 19, 45)
    with obj('w'): N(23.5, 12, 10, 6, 30, 'O'); R(21, 22, 26, 33, 's')
    for y in (24, 27, 30): R(21, y, 26, y, 'b')
    for dx in (-18, -11, 11, 18): L('y', 2, 23.5, 33, 23.5 + dx * .7, 24, 23.5 + dx, 39)
    P('o', 23.5, 4, 31, 9, 16, 9)


@X('Antibodies Catching a Germ', 'P')
def _():
    fill('q'); germ(23.5, 23.5, 9, 'g', 8, '4', 2); smile(23.5, 21, 4)
    for x, y, a in ((8, 8, 135), (39, 8, 225), (8, 39, 45), (39, 39, 315)):
        with obj('4', turn=a - 180, at=(x, y)): L('r', 3, x, y + 7, x, y); L('r', 3, x, y, x - 5, y - 6); L('r', 3, x, y, x + 5, y - 6)


@X('White Cell Eats a Microbe', 'k')
def _():
    fill('R'); [E(x, y, x + 9, y + 6, 'r') for x, y in ((2, 3), (36, 4), (3, 39), (20, 41))]
    with obj('4'): C(22, 23, 16, 'w'); C(13, 13, 6, 'w'); C(10, 30, 6, 'w')
    W(6, 7, 38, 39, -30, 30, 'R')
    with obj('4'): C(37, 23, 5, 'g')
    R(38, 21, 39, 23, '4'); C(17, 15, 3, 'u'); C(14, 27, 4, 'u'); R(25, 13, 27, 16, '4')


@X('Water Bear under the Lens', '4')
def _():
    lens('s')
    with obj('e'): E(8, 16, 38, 33, 'a'); C(36, 23, 7, 'a'); [Q(x, 29, x + 5, 38, 2, 'a') for x in (11, 18, 25, 32)]
    for x in (16, 23, 30): R(x, 18, x, 30, 'n')
    R(37, 21, 38, 22, '4'); C(42, 25, 2, 'k'); D('g', 3, 2, 14, 8, 28, 6, 22, 40, 38, 12)


@X('Cell Splitting in Four Steps', 'B')
def _():
    fill('B'); R(23, 0, 24, 47, 'b'); R(0, 23, 47, 24, 'b')
    C(11, 11, 9, 'p'); C(11, 11, 4, 'P'); E(25, 4, 45, 19, 'p'); R(33, 7, 37, 16, 'P'); E(2, 27, 15, 44, 'p'); E(9, 27, 21, 44, 'p'); C(7, 35, 3, 'P'); C(16, 35, 3, 'P')
    C(30, 31, 6, 'p'); C(41, 40, 6, 'p'); C(30, 31, 2, 'P'); C(41, 40, 2, 'P')


@X('Rush Hour in a Blood Vessel', 'k')
def _():
    fill('k'); R(0, 7, 47, 40, 'R'); R(0, 7, 47, 9, 'P'); R(0, 38, 47, 40, 'P')
    for x, y in ((6, 15), (20, 13), (37, 16), (13, 25), (30, 26), (6, 33), (43, 32), (23, 35)): E(x - 6, y - 4, x + 6, y + 4, 'r'); E(x - 3, y - 1, x + 3, y + 1, 'k')
    with obj('4'): None; C(29, 18, 3, 'w'); C(16, 33, 2, 'y')


@X('Nucleus with Tiny Pores', 'u')
def _():
    fill('o'); [C(x, y, 2, 'O') for x, y in ((3, 4), (43, 6), (5, 42), (42, 41), (2, 23), (45, 24))]
    with obj('V'): C(23.5, 23.5, 19, 'v')
    C(23.5, 23.5, 15, 'u'); C(20, 20, 6, 'P'); L('V', 2, 14, 32, 20, 29, 27, 33, 33, 27); L('V', 2, 28, 15, 34, 20)
    for x, y in around(23.5, 23.5, 17, 12): C(x, y, 1, 'w')


@X('Golgi Pancake Stack', 't')
def _():
    fill('t')
    for i, c in enumerate('OoOoO'): A(4 + i * 2, 8 + i * 6, 43 - i * 2, 34 + i * 5, 15, 165, c, 4)
    for x, y in ((7, 9), (41, 11), (5, 38), (43, 36), (13, 43), (35, 44), (23, 6), (32, 4)): C(x, y, 2, 'y')


@X('Ribosomes on a String', 'B')
def _():
    fill('V'); wave('s', 26, 5, 24, 3)
    for x, y in ((8, 20), (24, 30), (40, 20)):
        with obj('4'): C(x, y - 4, 6, 'g'); E(x - 5, y + 2, x + 5, y + 8, 'l')
    for i, c in enumerate('roypo'): C(36 - i * 5, 9 - (i % 2) * 3, 2, c); C(20 - i * 4, 41 + (i % 2) * 2, 2, c)


@X('Gatekeeper in the Membrane', 'b')
def _():
    fill('b'); R(0, 31, 47, 47, 'B')
    for x in range(1, 48, 6): 
        R(x + 1, 18, x + 1, 31, 'y'); C(x + 1, 16, 2, 'O'); C(x + 1, 33, 2, 'O')
    with obj('4'): Q(14, 10, 21, 39, 3, 'g'); Q(27, 10, 34, 39, 3, 'g')
    R(22, 10, 26, 39, 's'); C(24, 5, 2, 'r'); C(24, 21, 2, 'r'); C(24, 42, 2, 'r'); C(8, 6, 2, 'r'); C(40, 7, 2, 'r')


@X('Cell Built Like a Town', 'l')
def _():
    fill('l')
    with obj('G'): C(23.5, 23.5, 22, 'c')
    L('2', 3, 23.5, 23.5, 23.5, 3); L('2', 3, 23.5, 23.5, 42, 34); L('2', 3, 23.5, 23.5, 6, 34); C(23.5, 23.5, 9, '2')
    with obj('4'): R(18, 20, 29, 29, 'v'); P('V', 16, 20, 23.5, 12, 31, 20)
    R(22, 24, 25, 29, 'y'); house(6, 20, 8, 5, 'O', 'r'); house(33, 20, 8, 5, 's', 'b'); E(17, 35, 30, 42, 'b'); R(36, 37, 37, 41, 'n')


@X('Jelly Cell Model on a Plate', 'P')
def _():
    fill('P'); E(1, 18, 46, 46, 'w'); E(5, 21, 42, 43, '1')
    with obj('4'): W(7, 7, 40, 52, 180, 360, 'm'); E(7, 24, 40, 36, 'm')
    C(20, 22, 6, 'r'); C(20, 22, 3, 'o'); E(29, 17, 35, 21, 'O'); E(28, 27, 36, 31, 'b'); E(12, 28, 17, 32, 'y'); L('w', 2, 11, 23, 14, 15)


@X('Green Trumpet Animal', 'T')
def _():
    fill('T'); D('t', 2, 2, 5, 6, 41, 30, 7, 36, 40, 42, 30, 41)
    with obj('G'): P('g', 7, 9, 40, 9, 29, 24, 25, 40, 22, 47, 20, 40, 19, 24)
    E(7, 4, 40, 15, 'l'); E(12, 7, 35, 13, 'G'); [R(x, 1, x, 5, 'w') for x in range(9, 40, 4)]; [C(x, y, 1, 'y') for x, y in ((20, 20), (26, 24), (23, 30), (28, 18), (22, 36))]


@X('Hydra Waving Its Arms', 'b')
def _():
    fill('b'); R(0, 42, 47, 47, 'o')
    with obj('B'): Q(18, 18, 29, 44, 4, 'O'); [L('O', 2, 23.5, 19, *p) for p in ((12, 14, 4, 20), (14, 8, 6, 3), (22, 8, 18, 1), (27, 8, 32, 2), (34, 10, 43, 6), (35, 17, 44, 22))]; L('O', 4, 28, 32, 37, 27)
    for x, y in ((4, 20), (6, 3), (43, 6), (44, 22)): C(x, y, 1, 'y')
    C(23.5, 20, 2, 'e')


@X('Bell Animals on Curly Stalks', 'g')
def _():
    fill('G'); R(0, 43, 47, 47, 'n')
    for x, y, c in ((10, 16, 's'), (25, 9, 'p'), (39, 18, 'y')):
        L('l', 1, *[v for i in range(0, (43 - y - 8) // 3 + 1) for v in (x + (1.5 if i % 2 else -1.5), y + 8 + i * 3)])
        with obj('4'): P(c, x - 7, y - 4, x + 7, y - 4, x + 4, y + 5, x + 1, y + 8, x - 1, y + 8, x - 4, y + 5)
        E(x - 7, y - 7, x + 7, y - 2, 'w'); D('4', 1, 2, x - 2, y, x + 2, y)


@X('Spiral Green Pond Threads', 's')
def _():
    fill('s')
    for x in (3, 19, 35):
        with obj('G'): R(x, -2, x + 10, 49, 'l')
        for y in range(-4, 48, 8): L('G', 2, x + 1, y, x + 9, y + 4, x + 1, y + 8)
        for y in (7, 23, 39): C(x + 5, y, 2, 'y')


@X('Pipette Dropping Blue Dye', 'w')
def _():
    fill('w'); R(0, 40, 47, 47, '1'); E(3, 31, 44, 43, 's'); E(6, 33, 41, 41, 'w'); E(15, 34, 32, 40, 'b')
    with obj('4', turn=20, at=(26, 14)): Q(21, -4, 31, 8, 4, 'r'); R(23, 9, 29, 20, 'S'); R(25, 21, 27, 27, 'S'); R(23, 14, 29, 20, 'b')
    C(20, 31, 1, 'b')


@X('Rack of Bright Test Tubes', 'o')
def _():
    fill('o'); R(0, 43, 47, 47, 'e')
    for x, c, h in ((8, 'r', 18), (18, 'g', 26), (28, 'b', 14), (38, 'P', 22)):
        with obj('4'): Q(x - 4, 6, x + 3, 40, 3, 'w')
        Q(x - 3, 39 - h, x + 2, 39, 2, c); C(x, 36 - h // 2, 0, 'w'); R(x - 4, 5, x + 3, 7, '1')
    with obj('4'): R(1, 15, 46, 18, 'n'); R(1, 33, 46, 36, 'n'); R(1, 15, 3, 43, 'n'); R(44, 15, 46, 43, 'n')


@X('Glowing Nerve Network', '4')
def _():
    fill('B'); p = ((10, 10), (34, 8), (24, 24), (8, 37), (40, 34))
    for a, b in ((0, 2), (1, 2), (3, 2), (4, 2), (0, 1), (3, 4)): L('b', 1, *p[a], *p[b])
    for i, (x, y) in enumerate(p):
        for u, v in around(x, y, 8, 7, i * 20): L('v', 1, x, y, u, v)
        C(x, y, 4, 'P'); C(x, y, 2, 'y')
    D('w', 2, 2, 17, 17, 29, 16, 16, 31, 32, 29)


@X('Butterfly Wing Scales', 'O')
def _():
    fill('4')
    for j in range(8, -1, -1):
        for i in range(-1, 7): x, y = i * 9 + (j % 2) * 4, j * 6 - 2; c = 'bsb' if j < 3 else 'vPv' if j < 5 else 'OoO'; Q(x, y - 2, x + 7, y + 7, 3, c[(i + j) % 3])


@X('Frogspawn with Tadpoles', 'g')
def _():
    fill('G')
    for x, y in ((9, 9), (25, 8), (40, 12), (15, 24), (32, 24), (8, 38), (24, 39), (41, 37)): C(x, y, 7, 'l'); C(x, y, 6, 'm'); C(x - 1, y, 2, '4'); L('4', 1, x, y, x + 3, y + 2, x + 4, y)


@X('Mould on a Slice of Bread', 's')
def _():
    fill('b')
    with obj('n'): Q(6, 9, 41, 45, 4, 'c'); E(3, 3, 24, 22, 'c'); E(23, 3, 44, 22, 'c')
    Q(8, 10, 39, 43, 4, 'c'); E(5, 5, 24, 20, 'c'); E(23, 5, 42, 20, 'c')
    for x, y, r in ((15, 17, 6), (31, 30, 7), (17, 36, 4)): C(x, y, r, 'g'); C(x, y, r - 2, 'T'); C(x, y, max(1, r - 4), 'w')


@X('Ant Giant under a Magnifier', 'l')
def _():
    fill('l'); grass(44, 'g', 4, 14, 40)
    with obj('4'): L('n', 5, 34, 34, 45, 45); C(21, 20, 19, 'n')
    C(21, 20, 16, 'w')
    for p in ((21, 20, 15, 12, 11, 11), (22, 20, 27, 12, 31, 11), (21, 22, 15, 29, 11, 31), (23, 22, 28, 29, 32, 31), (21, 21, 20, 30)): L('4', 1, *p)
    E(7, 15, 18, 26, 'e'); E(17, 17, 25, 24, 'e'); C(29, 20, 4, 'e'); L('4', 1, 31, 17, 35, 13); R(30, 19, 31, 20, '4')


@X('Happy Cell with a Crown', 'p')
def _():
    fill('u')
    with obj('4'): C(23.5, 28, 17, 's'); P('o', 13, 14, 13, 2, 19, 8, 23.5, 1, 28, 8, 34, 2, 34, 14)
    C(23.5, 28, 15, 'S'); C(32, 34, 5, 'v'); C(32, 34, 2, 'V'); R(16, 24, 18, 27, '4'); R(28, 24, 30, 27, '4'); A(17, 25, 29, 36, 20, 160, '4', 1); E(11, 33, 17, 37, 'O'); D('r', 2, 2, 23, 10)


@X('Mitochondrion Power Station', 'B')
def _():
    fill('B')
    with obj('w'): E(1, 9, 46, 38, 'e')
    E(4, 12, 43, 35, 'O'); L('e', 2, 11, 13, 11, 28); L('e', 2, 18, 34, 18, 17); L('e', 2, 25, 13, 25, 29); L('e', 2, 32, 34, 32, 18); P('y', 23, 2, 17, 13, 22, 13, 19, 22, 30, 9, 25, 9, 28, 2)
    D('y', 2, 2, 5, 4, 40, 4, 6, 41, 40, 42)


@X('Diatom Snowflake Jewels', 'T')
def _():
    fill('B')
    with obj('w'): C(14, 14, 11, 'y'); N(35, 13, 10, 3, 0, 's'); E(3, 31, 25, 43, 'l'); N(36, 35, 10, 5, 0, 'p')
    for x, y in around(14, 14, 7, 8): C(x, y, 1, 'O')
    C(14, 14, 2, 'O'); C(35, 14, 2, 'B'); [R(x, 33, x, 41, 'G') for x in range(7, 24, 3)]; R(5, 37, 23, 37, 'G'); C(36, 35, 3, 'P')


@X('Sour Dough Yeast Bubbles', 'c')
def _():
    fill('s'); R(0, 42, 47, 47, 'n')
    with obj('4'): Q(8, 9, 39, 44, 5, 'S'); R(11, 4, 36, 9, 'o')
    Q(10, 20, 37, 42, 4, 'c'); [C(x, 20, 4, 'c') for x in (14, 21, 28, 34)]
    for x, y, r in ((16, 27, 3), (26, 24, 2), (31, 32, 3), (20, 36, 2), (14, 35, 1)): C(x, y, r, 'a'); C(x, y, r - 1, 'w')
    R(11, 12, 12, 17, 'w'); R(9, 15, 38, 15, 'r')


@X('Heart Muscle Fibres in Pink', 'p')
def _():
    fill('P')
    for i, (x, dx) in enumerate(((-2, 3), (10, -2), (22, 3), (34, -2))):
        with obj('R'): P('k', x, -2, x + 10, -2, x + 10 + dx, 24, x + 10, 50, x, 50, x + dx, 24)
        for y in range(1, 48, 4): R(x + 2, y, x + 8, y, 'p')
        E(x + 3, 10 + i * 7, x + 8, 17 + i * 7, 'v')


@X('Cell Cake with Candy Parts', 'm')
def _():
    fill('m'); R(0, 40, 47, 47, 'n'); E(2, 33, 45, 45, 'w')
    with obj('4'): R(6, 20, 41, 38, 'p'); E(6, 10, 41, 28, 'q')
    for x in range(8, 41, 6): C(x, 29, 2, 'w')
    with obj('P'): C(20, 18, 5, 'v')
    C(20, 18, 2, 'y'); E(28, 20, 36, 24, 'O'); C(31, 15, 2, 'g'); C(12, 20, 2, 'r')


@X('Two Rod Germs Dancing', 'y')
def _():
    fill('o'); [C(x, y, 2, 'y') for x, y in ((4, 5), (43, 7), (23, 4), (4, 41), (44, 42))]
    for a, x, c in ((20, 14, 'g'), (-20, 33, 'P')):
        with obj('4', turn=a, at=(x, 24)): Q(x - 6, 9, x + 6, 37, 6, c); [L(c, 1, x + s * 6, y, x + s * 10, y - 2) for s in (-1, 1) for y in (15, 22, 29)]; L(c, 1, x, 38, x + 3, 42, x - 2, 46)
        with obj(None, turn=a, at=(x, 24)): R(x - 3, 16, x - 2, 18, 'w'); R(x + 2, 16, x + 3, 18, 'w'); R(x - 2, 23, x + 2, 24, 'w')


@X('Green Cells of a Water Leaf', 'G')
def _():
    fill('G')
    for j in range(4):
        for i in range(-1, 4):
            x, y = i * 16 + (j % 2) * 8, j * 12; Q(x, y, x + 14, y + 10, 2, 'l'); E(x + 4, y + 2, x + 10, y + 8, 'm')
            for dx, dy in ((2, 2), (12, 3), (3, 8), (11, 8)): C(x + dx, y + dy, 1, 'g')


@X('Pill-Shaped Algae Necklace', 'P')
def _():
    fill('T'); R(0, 0, 47, 8, 't')
    for i, (x, y) in enumerate(((7, 14), (15, 22), (25, 27), (35, 26), (43, 18))):
        with obj('4'): C(x, y, 6, 'l' if i != 2 else 'y')
        C(x, y, 3, 'g' if i != 2 else 'o')
    for i, (x, y) in enumerate(((5, 33), (14, 40), (25, 42), (36, 39))):
        with obj('4'): C(x, y, 5, 'p')
        C(x, y, 2, 'P')

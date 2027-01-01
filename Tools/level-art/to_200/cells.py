from kit import *
X = Theme('cells', 'cell200-')


def germ(x, y, r, c, n=8, tip=None, face=True, line='4'):
    with obj(line): [L(c, 2, x, y, *p) for p in around(x, y, r + 3, n)]; C(x, y, r, c)
    tip and [C(*p, 1, tip) for p in around(x, y, r + 3, n)]
    if face: dot_eyes(x, y - r // 4, max(2, r // 2), '4', 1 if r < 8 else 2); grin(x, y + r // 4, max(2, r // 3))
def cell(x, y, rx, ry, c, mem, nuc=None, nr=4): E(x - rx, y - ry, x + rx, y + ry, mem); E(x - rx + 2, y - ry + 2, x + rx - 2, y + ry - 2, c); nuc and (C(x, y, nr, nuc), C(x - nr // 3, y - nr // 3, max(0, nr // 3), 'w'))
def rbc(x, y, r, c='r', d='R'): C(x, y, r, c); C(x, y, max(1, r // 2), d)


@X('Platelet Repair Crew', 'p')
def _():
    fill('p'); R(0, 30, 47, 47, 'r'); R(16, 28, 31, 40, 'R'); [L('y', 1, *v) for v in ((14, 31, 33, 37), (14, 37, 33, 31), (18, 29, 28, 41), (29, 29, 19, 41))]
    for x, y in ((9, 20), (24, 17), (39, 20)):
        with obj('4'): N(x, y, 7, 7, 10, 'c'); K(x - 6, y - 11, x + 6, y + 1, 180, 360, 'y')
        dot_eyes(x, y - 1, 2, '4', 1); grin(x, y + 1, 2)
    L('2', 2, 31, 22, 27, 29)


@X('Amoeba Goes Bowling', 's')
def _():
    fill('m'); R(0, 36, 47, 47, 'a'); [L('d', 1, x, 36, x * 2 - 24, 47) for x in (12, 24, 36)]
    with obj('4'): P('v', 4, 34, 2, 22, 8, 12, 18, 10, 24, 18, 34, 20, 34, 25, 24, 26, 22, 36, 14, 33, 9, 38)
    C(12, 26, 4, 'V'); dot_eyes(14, 17, 3, 'w', 2)
    with obj('4'): C(35, 29, 5, '4')
    R(33, 27, 34, 27, 'w'); [(C(x, 32, 2, 'w'), R(x, 27, x, 32, 'w'), R(x, 29, x, 29, 'r')) for x in (43, 46)]


@X('Neuron Handshake Spark', 'V')
def _():
    fill('V')
    for x, s, c in ((8, 1, 'b'), (39, -1, 'P')):
        with obj('4'): [L(c, 2, x, 20, *p) for p in around(x, 20, 12, 7, 20)]; C(x, 20, 7, c); L(c, 3, x, 20, x + s * 13, 28)
        C(x, 20, 3, 'w'); dot_eyes(x, 19, 2, '4', 1)
    star(23.5, 29, 5, 'y', 8); [C(x, y, 0, 'y') for x, y in ((23, 20), (18, 36), (30, 36), (24, 40))]


@X('Sunny Chloroplast Kitchen', 'l')
def _():
    fill('l'); C(8, 8, 6, 'y'); rays(8, 8, 8, 12, 10, 'o', 1)
    with obj('G'): E(5, 15, 43, 42, 'g')
    for x, n in ((14, 3), (24, 4), (34, 3)): [(R(x - 4, 23 + i * 4 - n, x + 4, 25 + i * 4 - n, 'G'), R(x - 4, 23 + i * 4 - n, x + 4, 23 + i * 4 - n, 'l')) for i in range(n)]
    with obj('4'): R(20, 11, 28, 18, 'w'); [C(x, 11, 2, 'w') for x in (20, 24, 28)]


@X('Paramecium Rowing Team', 'b')
def _():
    fill('b'); [L('w', 1, *p, *q) for p, q in zip(around(23.5, 24, 1, 1, 0) * 22, [(23.5 + 24 * math.cos(a * .2856), 24 + 15 * math.sin(a * .2856)) for a in range(22)])]
    with obj('4'): E(4, 13, 43, 35, 't')
    E(7, 16, 40, 32, 'm'); E(18, 20, 29, 28, 'V'); C(12, 24, 2, 'y'); C(34, 21, 2, 'y'); C(34, 28, 2, 'O'); P('T', 14, 31, 22, 31, 20, 27); R(0, 44, 47, 47, 'B')


@X('Blood Type Drops', 's')
def _():
    fill('s')
    for x, y, t, c in ((11, 15, 'A', 'r'), (35, 15, 'B', 'b'), (11, 38, 'AB', 'P'), (35, 38, 'O', 'O')):
        with obj('4'): P(c, x, y - 13, x + 8, y + 1, x - 8, y + 1); C(x, y + 1, 8, c)
        C(x, y, 7, c); T(x - (3 if len(t) > 1 else 1), y - 1, t, 'w', 1)


@X('Microscope View of Onion', 'c')
def _():
    fill('4'); C(23.5, 23.5, 22, 'v')
    for j in range(6):
        for i in range(4):
            x, y = 2 + i * 13 - (j % 2) * 6, 3 + j * 8
            for dx in range(0, 12):
                pass
            Q(x, y, x + 11, y + 6, 2, 'p'); C(x + 4 + (i * 3) % 4, y + 3, 1, 'P')
    for y in range(48):
        k = int((22 ** 2 - min(22, abs(y - 23.5)) ** 2) ** .5); R(0, y, int(23.5 - k), y, '4'); R(int(23.5 + k), y, 47, y, '4')


@X('Bacteria Bubble Bath', 't')
def _():
    fill('t'); tiles(0, 't', 'm', 8)
    for x, y, c in ((13, 24, 'g'), (25, 20, 'y'), (36, 24, 'P')):
        with obj('4'): Q(x - 4, y - 10, x + 4, y + 8, 4, c)
        dot_eyes(x, y - 4, 2, '4', 1); grin(x, y - 2, 2)
    with obj('4'): Q(3, 28, 44, 44, 5, 'w')
    [C(x, y, r, 'S') for x, y, r in ((7, 28, 4), (15, 29, 3), (21, 27, 4), (30, 28, 4), (39, 28, 4), (10, 10, 2), (40, 8, 3))]; R(4, 33, 43, 34, 'b')


@X('Stem Cell Career Fair', 'y')
def _():
    fill('y'); C(23.5, 12, 8, 'w'); C(23.5, 12, 4, 'O'); dot_eyes(23.5, 11, 2, '4', 1); [L('4', 1, 23.5, 22, x, 30) for x in (8, 23.5, 39)]; [P('4', x - 2, 29, x + 2, 29, x, 32) for x in (8, 23, 39)]
    rbc(8, 39, 6); [L('b', 1, 23.5, 39, *p) for p in around(23.5, 39, 7, 7)]; C(23.5, 39, 3, 'b')
    with obj('4'): E(32, 35, 46, 43, 'p')
    [L('P', 1, x, 36, x, 42) for x in (36, 39, 42)]; H(23.5, 12, 8, '4', 1)


@X('Yeast Cell Bakery Party', 'o')
def _():
    fill('o'); R(0, 40, 47, 47, 'e')
    with obj('4'): E(4, 20, 44, 44, 'a')
    [L('c', 2, x, 24, x + 5, 32) for x in (12, 21, 30)]
    for x, y, r in ((10, 11, 6), (25, 9, 7), (40, 12, 5)):
        with obj('4'): C(x, y, r, 'w'); C(x + r - 1, y - r + 1, r // 2, 'w')
        dot_eyes(x, y, 2, '4', 1); R(x, y + 2, x, y + 2, 'r')


@X('Pond Tadpole Race', 'B')
def _():
    fill('t'); [wave('m', y, 1, 12, 1) for y in (4, 44)]
    for x, y, c in ((34, 12, 'g'), (26, 24, 'G'), (38, 36, 'g')):
        L(c, 2, x, y, x - 8, y + 2, x - 14, y - 1, x - 20, y + 2)
        with obj('4'): E(x - 5, y - 4, x + 6, y + 4, c)
        C(x + 3, y - 1, 1, 'w')
    [R(44, y, 46, y + 2, '4' if (y // 3) % 2 else 'w') for y in range(0, 48, 3)]; C(8, 14, 2, 'w'); C(6, 30, 1, 'w'); C(14, 38, 2, 'w')


@X('Vacuole Water Balloon', 'g')
def _():
    fill('G'); R(3, 3, 44, 44, 'l'); R(5, 5, 42, 42, 'g')
    with obj('B'): Q(11, 12, 37, 37, 9, 's')
    R(15, 16, 17, 22, 'w'); [E(x, y, x + 7, y + 4, 'G') for x, y in ((7, 7), (18, 6), (30, 7), (6, 20), (37, 24) if 0 else (34, 38), (20, 39), (7, 37))]; C(40, 20, 2, 'P'); C(40, 14, 1, 'y'); dot_eyes(25, 23, 4, '4', 2); grin(25, 27, 4)


@X('Lysosome Cleanup Truck', '2')
def _():
    fill('p'); R(0, 38, 47, 47, 'P')
    with obj('4'): C(17, 23, 13, 'g'); R(29, 20, 43, 37, 'O'); R(5, 34, 44, 38, '3')
    R(34, 23, 42, 29, 's'); [C(x, y, r, c) for x, y, r, c in ((12, 19, 3, 'l'), (21, 17, 2, 'y'), (17, 27, 3, 'l'), (24, 26, 2, 'r'))]; wheel(13, 40, 4); wheel(36, 40, 4); [C(x, y, 1, 'V') for x, y in ((4, 6), (40, 8), (34, 12), (44, 16))]


@X('Mitochondria Hamster Wheels', 'O')
def _():
    fill('y')
    for x, y in ((12, 14), (35, 14), (23.5, 35)):
        with obj('4'): E(x - 11, y - 8, x + 11, y + 8, 'O')
        H(x, y, 6, 'r', 2); [L('r', 1, x, y, *p) for p in around(x, y, 5, 6)]; pet(x, y + 2, 2, 'a', 'mouse', None, None); [L('e', 2, x + k, y - 6, x + k, y - 1) for k in (-9, 9)]
    star(4, 36, 2, 'o', 4); star(43, 36, 2, 'o', 4)


@X('Giant Axon Squid Lab', 'V')
def _():
    fill('V')
    with obj('4'): P('p', 23.5, 1, 32, 10, 30, 26, 17, 26, 15, 10); [L('p', 3, x, 26, x + d, 36, x + d * 2, 44) for x, d in ((17, -4), (21, -1), (26, 1), (30, 4))]; P('P', 16, 6, 6, 14, 15, 16); P('P', 31, 6, 41, 14, 32, 16)
    dot_eyes(23.5, 20, 5, 'w', 4); dot_eyes(23.5, 21, 5, '4', 2); L('y', 1, 23, 6, 21, 11, 25, 12, 23, 17); [C(x, y, 1, 's') for x, y in ((6, 30), (41, 30), (4, 6), (43, 5))]


@X('Cell Wall Brick Layers', 'g')
def _():
    fill('s')
    for j in range(3):
        for i in range(4): x = i * 14 - (j % 2) * 7; R(x, 22 + j * 9, x + 12, 29 + j * 9, 'g'); R(x + 1, 23 + j * 9, x + 11, 28 + j * 9, 'l'); C(x + 6, 25 + j * 9, 1, 'G')
    R(0, 21, 47, 21, 'G'); person(12, 21, 'O', 'B', h=17, hair='y'); person(33, 21, 'r', 'B', h=17, hair='y')
    with obj('4'): R(18, 13, 27, 20, 'l')


@X('Flu Virus in a Spotlight', 'B')
def _():
    fill('B'); P('y', 24, 0, 46, 40, 2, 40); E(2, 34, 46, 46, 'y'); germ(24, 24, 9, 'r', 12, 'O'); R(19, 19, 21, 19, '4'); R(27, 19, 29, 19, '4')


@X('Flagellum Motorboat', 's')
def _():
    fill('s'); R(0, 26, 47, 47, 'b'); cloud(38, 7, 12)
    with obj('4'): Q(12, 14, 44, 32, 8, 'g')
    dot_eyes(35, 20, 3, 'w', 3); dot_eyes(36, 21, 3, '4', 1); [C(x, 24, 2, 'l') for x in (18, 25)]; gear(12, 24, 4, 'o', 6, '4'); wave('P', 26, 3, 7, 2, 0, 9); R(0, 32, 47, 33, 'w'); wave('s', 40, 1, 12, 1)


@X('Sugar Crystal Ant Lunch', 'e')
def _():
    fill('e'); [R(0, y, 47, y, 'n') for y in (12, 28, 44)]
    with obj('4'): P('w', 22, 8, 38, 4, 45, 14, 44, 28, 28, 34, 20, 24); 
    L('S', 1, 22, 8, 30, 16, 45, 14); L('S', 1, 30, 16, 28, 34); P('S', 30, 16, 44, 15, 43, 27, 29, 33)
    with obj('4'): C(5, 34, 4, 'r'); C(11, 32, 3, 'r'); C(17, 29, 4, 'r')
    [L('4', 1, 11, 33, x, 42) for x in (5, 11, 17)]; L('4', 1, 18, 26, 21, 20); L('4', 1, 16, 26, 14, 20); C(18, 28, 0, 'w')


@X('Cilia Carpet Ride', 'V')
def _():
    fill('V'); night('y', 14, 20, 4); [L('p', 2, x, 47, x + 3, 34 + (x // 4) % 3) for x in range(1, 48, 4)]; R(0, 44, 47, 47, 'P')
    with obj('4'): P('r', 6, 30, 16, 26, 30, 31, 42, 26, 40, 31, 28, 36, 16, 31, 8, 35)
    with obj('4'): C(23, 20, 8, 't')
    dot_eyes(23, 18, 3, '4', 2); grin(23, 21, 3); moon(41, 8, 4, 'y', 'V')


@X('Fat Cell Sumo Match', 'd')
def _():
    fill('a'); E(3, 32, 44, 46, 'd'); E(6, 34, 41, 44, 'a')
    for x, c, s in ((12, 'y', 1), (35, 'c', -1)):
        with obj('4'): C(x, 22, 11, c); E(x - 8, 29, x - 1, 38, c); E(x + 1, 29, x + 8, 38, c)
        R(x - 9, 27, x + 9, 29, 'r' if s > 0 else 'b'); C(x - s * 6, 16, 2, 'O'); R(x - 1 + s * 2, 18, x + s * 2, 19, '4'); R(x + 3 + s * 2, 18, x + 4 + s * 2, 19, '4')
        with obj('4'): C(x, 9, 2, '4')


@X('Virus Costume Halloween', 'N')
def _():
    fill('V'); R(0, 40, 47, 47, 'N'); moon(40, 8, 5, 'y', 'V'); germ(20, 20, 10, 'l', 9, 'r', face=False); head(20, 20, 5, 'c', 'n'); R(15, 33, 18, 43, 'g'); R(22, 33, 25, 43, 'g')
    with obj('4'): C(38, 34, 6, 'O')
    dot_eyes(38, 32, 2, 'y', 2); R(36, 36, 40, 36, 'y')


@X('Bread Mold Forest', 'c')
def _():
    fill('b'); R(0, 34, 47, 47, 'c'); [C(x, y, 1, 'a') for x, y in ((6, 39), (18, 43), (30, 38), (41, 42))]
    for x, h, c in ((6, 20, 'T'), (16, 28, 'G'), (26, 17, 'T'), (35, 26, 'G'), (43, 14, 'T')): L('w', 1, x, 34, x, 34 - h); C(x, 34 - h, 4, c); [C(*p, 0, 'l') for p in around(x, 34 - h, 2, 5)]; [L('w', 1, x, 34, x + d, 37) for d in (-3, 3)]
    with obj('4'): E(20, 33, 27, 37, 'r')


@X('Egg Cell and a Crown of Rays', 'R')
def _():
    fill('R'); [L('p', 2, 23.5, 23.5, *p) for p in around(23.5, 23.5, 21, 24)]; C(23.5, 23.5, 16, 'w'); C(23.5, 23.5, 14, 'O'); C(23.5, 23.5, 13, 'o'); C(20, 21, 5, 'y'); C(20, 21, 1, 'O'); [C(x, y, 0, 'O') for x, y in ((28, 18), (30, 26), (24, 32), (17, 30), (32, 21))]


@X('Plasma Lava Lamp', 'P')
def _():
    fill('B'); R(0, 42, 47, 47, 'n')
    with obj('4'): P('y', 16, 8, 31, 8, 36, 36, 11, 36); P('2', 18, 8, 29, 8, 27, 2, 20, 2); P('2', 11, 36, 36, 36, 31, 44, 16, 44)
    rbc(24, 14, 3); rbc(19, 22, 4); rbc(29, 27, 4); rbc(20, 32, 3); C(30, 18, 2, 'w'); [C(x, y, 1, 's') for x, y in ((5, 8), (42, 14), (4, 30), (43, 32))]


@X('Scientist Meets a Huge Cell', 'm')
def _():
    fill('m'); R(0, 42, 47, 47, 'T'); cell(30, 21, 17, 18, 'p', 'P', 'V', 6); [E(x, y, x + 6, y + 3, 'O') for x, y in ((20, 10), (34, 8), (37, 26), (20, 30))]; [C(x, y, 1, 'y') for x, y in ((28, 34), (19, 20), (41, 18))]; person(7, 45, 'w', 'B', h=24, hands=((13, 24), (2, 36))); C(7, 24, 1, 's') if 0 else None


@X('Microbe Tug of War', 's')
def _():
    fill('s'); R(0, 34, 47, 47, 'l'); L('a', 1, 4, 30, 43, 30); R(23, 27, 24, 34, 'r')
    for x, c in ((6, 'P'), (16, 'O')): germ(x, 28, 4, c, 6)
    for x, c in ((32, 'b'), (42, 'V')): germ(x, 28, 4, c, 6)
    T(8, 6, 'PULL!', 'r', 2) if 0 else T(14, 8, 'PULL!', 'r', 1)


@X('Protein Ribbon Roller', 'w')
def _():
    fill('V'); night('w', 8, 47, 2)
    for i, c in enumerate('royglbvP'): x = 3 + i * 5; A(x, 8 + (i % 2) * 2, x + 9, 26 + (i % 2) * 2, 180, 360, c, 3); A(x + 5, 14 + (i % 2) * 2, x + 12, 34, 0, 180, c, 3) if i < 7 else None
    with obj('4'): P('y', 6, 38, 30, 38, 30, 34, 42, 41, 30, 47, 30, 44, 6, 44)


@X('Cell Phone with Real Cells', 'O')
def _():
    fill('o'); rays(23.5, 24, 16, 38, 12, 'O', 4)
    with obj('4'): Q(11, 2, 36, 45, 4, '3')
    R(14, 7, 33, 38, 'w'); C(23.5, 41.5, 1, 'w'); cell(19, 14, 5, 5, 'p', 'P', 'V', 1); cell(28, 15, 4, 4, 'l', 'g', 'V', 1); cell(19, 25, 4, 5, 'p', 'P', 'V', 1); cell(28, 25, 5, 5, 'l', 'g', 'V', 1); cell(23, 34, 6, 3, 'p', 'P', 'V', 1)


@X('Spore Dandelion Puff', 'k')
def _():
    fill('k'); R(0, 41, 47, 47, 'e'); L('c', 3, 16, 44, 17, 30)
    with obj('4'): C(17, 20, 11, 'c')
    C(17, 18, 3, 'N'); [C(x, y, 1, 'g') for x, y in ((18, 12), (24, 6), (30, 10), (28, 2), (36, 5), (40, 12), (34, 16), (44, 7), (42, 20), (26, 14))]; [C(x, y, 1, 'a') for x, y in ((11, 24), (22, 26), (9, 18), (25, 20))]


@X('Cryo Freezer Cell Nap', 'b')
def _():
    fill('b')
    with obj('4'): Q(5, 5, 42, 44, 4, 'w'); R(9, 9, 38, 38, 'S')
    germ(23.5, 25, 8, 't', 8, face=False); R(19, 23, 21, 23, '4'); R(26, 23, 28, 23, '4'); R(23, 27, 24, 27, '4'); P('P', 15, 28, 32, 28, 34, 37, 13, 37); T(30, 11, 'Z', 'B', 1); T(25, 10, 'Z', 'B', 1) if 0 else None; [star(x, y, 2, 'b', 6) for x, y in ((13, 13), (34, 20))]; R(39, 20, 40, 30, '2'); [P('S', x, 44, x + 3, 44, x + 1, 47) for x in (10, 20, 30)]


@X('Blood Drop Escalator', 'R')
def _():
    fill('p'); P('r', 0, 47, 0, 40, 40, 6, 47, 6, 47, 47); [P('R', 2 + i * 8, 42 - i * 7, 10 + i * 8, 42 - i * 7, 10 + i * 8, 35 - i * 7) for i in range(5)]
    for x, y in ((8, 29), (22, 17), (36, 5)) if 0 else ((8, 28), (21, 17), (34, 7)):
        with obj('4'): P('r', x, y - 9, x + 5, y + 1, x - 5, y + 1); C(x, y + 2, 5, 'r')
        C(x, y + 1, 4, 'r'); dot_eyes(x, y, 2, 'w', 1); R(x - 1, y + 4, x + 1, y + 4, 'w')


@X('Algae Ball Christmas Tree', 'B')
def _():
    fill('B'); night('w', 16, 47, 6); R(21, 40, 26, 46, 'n')
    for j, (y, n) in enumerate(((10, 1), (18, 2), (26, 3), (34, 4))):
        for i in range(n): x = 23.5 + (i - (n - 1) / 2) * 9; C(x, y, 5, 'g'); H(x, y, 5, 'l', 1); C(x, y, 1, 'ryP'[(i + j) % 3])
    star(23.5, 4, 3, 'y')


@X('Nerve Cell Lightning Tree', 'V')
def _():
    fill('V'); L('y', 3, 23.5, 47, 23.5, 20)
    for v in ((23, 30, 12, 20, 6, 8), (12, 20, 3, 22), (24, 28, 36, 18, 42, 6), (36, 18, 45, 20), (23, 20, 18, 8, 12, 2), (24, 20, 30, 8, 34, 2), (18, 8, 24, 2)): L('y', 1, *v)
    with obj('o'): C(23.5, 20, 6, 'O')
    C(23.5, 20, 2, 'r'); [C(x, y, 1, 'w') for x, y in ((6, 7), (3, 22), (42, 5), (45, 20), (12, 2), (34, 2), (24, 2))]; R(0, 44, 47, 47, 'P')


@X('Immune Cell Knight', 'e')
def _():
    fill('p'); R(0, 40, 47, 47, 'P')
    with obj('4'): C(18, 28, 12, 'w'); K(7, 6, 29, 30, 180, 360, '2'); P('r', 18, 7, 12, 0, 22, 2)
    R(10, 20, 26, 22, '4'); [C(x, 21, 0, 's') for x in (15, 21)]; C(20, 31, 4, 'v'); L('1', 2, 29, 32, 42, 12); L('n', 3, 29, 28, 33, 32); germ(40, 36, 4, 'g', 7)
    with obj('4'): P('b', 2, 24, 11, 24, 11, 33, 6.5, 39, 2, 33)


@X('Leaf Pore Opening Mouth', 'g')
def _():
    fill('g'); [L('G', 1, *v) for v in ((0, 10, 14, 6, 30, 8, 47, 4), (0, 38, 14, 42, 30, 40, 47, 44), (14, 6, 12, 0), (30, 8, 32, 0), (14, 42, 12, 47), (30, 40, 32, 47), (4, 24, 0, 24), (43, 24, 47, 24))]
    with obj('G'): A(4, 8, 43, 40, 180, 360, 'l', 9); A(4, 8, 43, 40, 0, 180, 'l', 9); 
    E(14, 18, 33, 30, 'G'); E(16, 20, 31, 28, '4'); [C(x, y, 1, 'g') for x, y in ((10, 20), (18, 13), (29, 13), (37, 20), (10, 29), (18, 35), (29, 35), (37, 29))]; drops('s', 24, 14)


@X('Cheese Culture Mouse Lab', 'y')
def _():
    fill('t'); R(0, 36, 47, 47, 'w')
    with obj('4'): sit(11, 42, 30, '2', 'mouse', 'w', 'p', None)
    R(6, 28, 16, 38, 'w'); specs(11, 18, 2, '4', 's') if 0 else None
    with obj('4'): R(25, 29, 46, 40, 'S'); P('y', 28, 38, 28, 32, 42, 27, 44, 32, 44, 38)
    [C(x, y, 1, 'o') for x, y in ((32, 35), (38, 33), (41, 36))]; L('3', 3, 30, 12, 36, 24); L('3', 2, 34, 8, 30, 12); L('3', 2, 20, 30, 24, 33)


@X('Taste Bud Ice Cream Tour', 'p')
def _():
    fill('P'); [E(x, y, x + 9, y + 12, 'p') for x, y in ((0, 34), (10, 36), (20, 34), (30, 36), (40, 34))]; [dot_eyes(x, y, 2, '4', 1) for x, y in ((4, 39), (15, 41), (25, 39), (35, 41), (44, 39))]
    with obj('4'): C(17, 11, 6, 'm'); C(29, 11, 6, 'w'); C(23, 7, 6, 'O'); P('a', 12, 16, 34, 16, 23, 33)
    L('e', 1, 18, 17, 27, 26); L('e', 1, 28, 17, 20, 26)


@X('Plankton Jewel Box', 'B')
def _():
    fill('B')
    for x, y, r, c, d, n in ((11, 11, 8, 'm', 'T', 6), (35, 10, 7, 'y', 'O', 8), (11, 35, 8, 'p', 'P', 8), (36, 35, 9, 's', 'b', 6), (23.5, 23, 6, 'w', '2', 5)): N(x, y, r, n, 0, c); [L(d, 1, x, y, *p) for p in around(x, y, r - 1, n)]; C(x, y, max(1, r // 3), d); [C(*p, 0, 'w') for p in around(x, y, r + 1, n)]


@X('Cell Membrane Beach Balls', 's')
def _():
    fill('s'); R(0, 0, 47, 10, 'b'); R(0, 37, 47, 47, 'b')
    for x in range(2, 48, 6): C(x, 14, 2, 'r'); C(x, 33, 2, 'r'); [L('o', 1, x + d, 17, x + d, 23) for d in (-1, 1)]; [L('o', 1, x + d, 24, x + d, 30) for d in (-1, 1)]
    with obj('4'): Q(18, 9, 29, 38, 4, 'g')
    R(22, 9, 25, 38, 'l'); [C(x, y, 2, 'y') for x, y in ((23, 4), (23.5, 20), (23, 43))]; C(8, 5, 2, 'w'); C(38, 42, 2, 'w')


@X('Nucleus Library of Genes', 'u')
def _():
    fill('u'); C(23.5, 23.5, 22, 'V'); C(23.5, 23.5, 20, 'P')
    for y, cs in ((18, 'ryblO'), (34, 'bOrgy')): R(8, y + 1, 39, y + 2, 'n'); [R(10 + i * 6, y - 10 + (i % 2) * 2, 13 + i * 6, y, c) for i, c in enumerate(cs)]; [R(10 + i * 6, y - 6, 13 + i * 6, y - 6, 'w') for i in range(5)]
    [C(*p, 1, 'u') for p in around(23.5, 23.5, 21, 14)]


@X('Snowflake Yeast Skiers', 'S')
def _():
    fill('b'); P('w', 0, 16, 47, 38, 47, 47, 0, 47)
    for x, y in ((12, 16), (31, 25)):
        with obj('4'): C(x, y, 5, 'y'); C(x + 4, y - 5, 3, 'y')
        dot_eyes(x, y, 2, '4', 1); L('r', 2, x - 8, y + 4, x + 9, y + 11); L('3', 1, x + 5, y, x + 9, y + 9)
    [star(x, y, 3, 'w', 6) for x, y in ((40, 8), (22, 4), (4, 6))]


@X('Kidney Cell Water Slide', 's')
def _():
    fill('s'); R(0, 38, 47, 47, 'b'); wave('w', 39, 1, 10, 1); [R(x, 8, x + 1, 40, 'n') for x in (4, 12)]; L('o', 6, 8, 8, 20, 16, 26, 28, 40, 34); L('y', 2, 8, 7, 20, 15, 26, 27, 40, 33)
    for x, y, c in ((10, 4, 'r'), (23, 17, 'P'), (38, 29, 'V')): C(x, y, 5, c); dot_eyes(x, y - 1, 2, 'w', 1); R(x - 1, y + 2, x + 1, y + 2, 'w')


@X('Germ Jail Behind Soap', 'T')
def _():
    fill('T'); germ(23.5, 23, 9, 'l', 9); [R(x, 0, x + 1, 36, '2') for x in range(3, 48, 8)]
    with obj('4'): Q(5, 33, 42, 46, 4, 'p')
    Q(11, 36, 36, 43, 2, 'P'); T(16, 37, 'SOAP', 'w', 1); [C(x, y, 2, 'w') for x, y in ((4, 30), (42, 30), (45, 24))]


@X('Cell Division Twin Balloons', 'y')
def _():
    fill('y'); cloud(8, 10, 10); cloud(40, 42, 12)
    with obj('4'): C(15, 20, 11, 'p'); C(32, 20, 11, 'p'); R(18, 16, 29, 24, 'p')
    for x in (14, 33): C(x, 20, 5, 'P'); L('w', 1, x - 2, 18, x + 2, 22); L('w', 1, x + 2, 18, x - 2, 22)
    L('4', 1, 15, 32, 23, 46); L('4', 1, 32, 32, 24, 46)


@X('Zebrafish Egg Nursery', 'B')
def _():
    fill('B'); R(0, 41, 47, 47, 'V')
    for x, y in ((11, 12), (35, 12), (11, 34), (35, 34)): C(x, y, 9, 's'); C(x - 1, y + 2, 4, 'y'); A(x - 6, y - 6, x + 6, y + 6, 170, 400, 'c', 3); C(x - 5, y, 1, '4'); C(x + 4, y - 5, 0, 'w')


@X('Bacteria Birthday Chain', 'p')
def _():
    fill('p'); bunting(2, 'r', 'b', 'y', 'g')
    for i, c in enumerate('gObPt'):
        x, y = 6 + i * 9, 28 + (i % 2) * 3
        with obj('4'): C(x, y, 5, c); P('y', x - 3, y - 4, x + 3, y - 4, x, y - 11)
        dot_eyes(x, y - 1, 2, 'w', 1); R(x, y + 2, x, y + 2, 'w')
    R(0, 42, 47, 47, 'V')


@X('Spider Silk Cell Factory', 'N')
def _():
    fill('V'); [L('2', 1, 23.5, 20, *p) for p in around(23.5, 20, 34, 8)]; [N(23.5, 20, r, 8, 0, '2') for r in ()]
    for r in (8, 14, 20): L('2', 1, *[v for p in around(23.5, 20, r, 8) + around(23.5, 20, r, 8)[:1] for v in p])
    with obj('w'): C(23.5, 20, 5, '4'); E(18, 23, 29, 36, 'r')
    dot_eyes(23.5, 19, 2, 'w', 1); cell(8, 40, 6, 5, 's', 'b', 'B', 1); cell(39, 40, 6, 5, 's', 'b', 'B', 1)


@X('Magnified Salt and Sand', 'a')
def _():
    fill('a'); [R((i * 13) % 47, (i * 29) % 47, (i * 13) % 47 + 1, (i * 29) % 47, 'd') for i in range(30)]; L('n', 5, 34, 34, 45, 45)
    with obj('4'): C(20, 20, 18, 's')
    for x, y, c in ((10, 12, 'w'), (22, 9, 'w'), (26, 22, 'w'), (12, 25, 'w')): R(x, y, x + 7, y + 7, c); R(x + 5, y + 1, x + 7, y + 7, '1')
    C(20, 31, 3, 'o'); C(31, 15, 2, 'O')


@X('T Cell Detective Badge', 'B')
def _():
    fill('b'); R(0, 40, 47, 47, 'B')
    with obj('4'): C(19, 27, 13, 'c'); E(4, 13, 34, 20, 'e'); K(9, 4, 29, 26, 180, 360, 'e')
    R(10, 13, 28, 15, '4'); dot_eyes(19, 25, 4, '4', 2); grin(19, 31, 4)
    with obj('4'): N(37, 32, 8, 5, -90, 'y')
    star(37, 32, 5, 'o'); T(36, 30, 'T', '4', 1)


@X('Hungry White Cell Dinner', 'r')
def _():
    fill('r'); R(0, 37, 47, 47, 'w'); [R(x, y, x + 3, y + 4, 'p') for x in range(0, 48, 8) for y in (37,)]; [R(x, 42, x + 3, 47, 'p') for x in range(4, 48, 8)]
    with obj('4'): C(23.5, 18, 15, 'w')
    C(30, 12, 4, 'v'); dot_eyes(20, 13, 4, '4', 2); K(13, 14, 29, 30, 0, 180, '4'); germ(21, 24, 2, 'g', 6, face=False, line=None); L('2', 2, 4, 30, 4, 44); [L('2', 1, x, 24, x, 30) for x in (2, 4, 6)]; L('2', 2, 43, 24, 43, 44)
    with obj('4'): E(14, 38, 33, 46, 's')
    C(20, 41, 2, 'g'); C(27, 42, 2, 'g')


@X('Moss Cell Checkerboard', 'G')
def _():
    fill('G')
    for j in range(5):
        for i in range(5):
            x, y = 1 + i * 9 + (j % 2) * 4, 1 + j * 9; N(x + 4, y + 4, 5, 6, 90, 'l' if (i + j) % 2 else 'g'); C(x + 4, y + 4, 1, 'y' if (i + j) % 2 else 'l')

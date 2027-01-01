from kit import *
from kit import C as disc


def C(x, y, r, c): R(round(x), round(y), round(x), round(y), c) if r < 1 else disc(x, y, r, c)     # a radius of 0 is one cell


X = Theme('school', 'scho200-')


def pencil(x0, y0, x1, y1, c='y', w=5):
    a = math.atan2(y1 - y0, x1 - x0); ux, uy = math.cos(a), math.sin(a); k = w * 1.3; px, py = -uy * w / 2, ux * w / 2
    L(c, w, x0, y0, x1, y1); L('p', w, x0, y0, x0 + ux * 2, y0 + uy * 2); P('c', x1 + px, y1 + py, x1 - px, y1 - py, x1 + ux * k, y1 + uy * k); C(x1 + ux * (k - 1), y1 + uy * (k - 1), 0, '4')
def board(x0=3, y0=3, x1=44, y1=30, c='G'):
    with obj('4'): R(x0, y0, x1, y1, 'e')
    R(x0 + 2, y0 + 2, x1 - 2, y1 - 2, c)


@X('Yellow School Bus Front', 'b')
def _():
    fill('s'); R(0, 40, 47, 47, '3')
    with obj('4'): Q(6, 6, 41, 42, 5, 'o'); [R(x, 40, x + 6, 45, '4') for x in (9, 32)]
    R(10, 13, 37, 23, 's'); R(23, 13, 24, 23, 'o'); [C(x, 9, 1, 'r') for x in (11, 36)]; R(16, 8, 31, 10, 'w'); [C(x, 33, 3, 'w') for x in (12, 35)]; R(18, 29, 29, 36, '4'); [R(19, y, 28, y, '2') for y in (31, 34)]; head(16, 20, 3, 'c', 'n') if 0 else C(16, 20, 3, 'c'); C(31, 20, 3, 'a'); R(7, 38, 40, 39, '2')


@X('Art Room Paint Splash', 'w')
def _():
    fill('w')
    for x, y, r, c in ((12, 12, 8, 'r'), (34, 10, 7, 'b'), (10, 34, 7, 'y'), (36, 35, 8, 'g')): C(x, y, r, c); [C(*p, 2, c) for p in around(x, y, r + 2, 7, x)]; [C(*p, 0, c) for p in around(x, y, r + 6, 5, y)]
    with obj('4', turn=45, at=(24, 24)): R(22, 4, 26, 30, 'e'); R(21, 28, 27, 33, '2'); P('P', 21, 33, 27, 33, 28, 40, 24, 46, 20, 40)


@X('Recorder Concert Trio', 'V')
def _():
    fill('V'); R(0, 40, 47, 47, 'e')
    for x, h, c in ((9, 'n', 'r'), (24, 'O', 'b'), (39, 'N', 'g')):
        with obj('4'): R(x - 5, 29, x + 5, 47, c)
        head(x, 19, 6, 'c', h, None) if 0 else head(x, 19, 6, 'c', h); L('w', 2, x, 23, x + 1, 36); [C(x + 1, y, 0, '4') for y in (28, 31, 34)]
    notes('y', 14, 6, 30, 8, 42, 4)


@X('School Camp Tent', 'B')
def _():
    fill('B'); night('w', 14, 16, 4); moon(40, 7, 4, 'y', 'B'); R(0, 38, 47, 47, 'G')
    with obj('4'): P('O', 21, 8, 42, 40, 0, 40)
    P('y', 21, 14, 31, 40, 11, 40); C(18, 32, 3, 'c'); C(25, 32, 3, 'a'); R(15, 35, 21, 40, 'r'); R(22, 35, 28, 40, 'b'); L('O', 1, 21, 8, 21, 14); flame(42, 43, 6)


@X('Ruler and Triangle Castle', 's')
def _():
    fill('s'); R(0, 41, 47, 47, 'l')
    with obj('4'): R(5, 16, 13, 42, 'y'); R(34, 16, 42, 42, 'y'); R(14, 24, 33, 42, 'o'); P('r', 3, 16, 15, 16, 9, 3); P('r', 32, 16, 44, 16, 38, 3)
    [R(5, y, 7 + (y // 3) % 2 * 2, y, '4') for y in range(19, 42, 3)]; [R(34, y, 36 + (y // 3) % 2 * 2, y, '4') for y in range(19, 42, 3)]; K(18, 30, 29, 54, 180, 360, 'n'); [R(x, 21, x + 3, 24, 'o') for x in (15, 22, 29)]


@X('Hamster in the Classroom', 'c')
def _():
    fill('t'); R(0, 36, 47, 47, 'e')
    with obj('4'): R(5, 10, 42, 37, 's'); R(5, 33, 42, 37, 'a')
    [R(x, 11, x, 32, '2') for x in range(8, 42, 5)]; H(33, 22, 9, 'O', 2); [L('O', 1, 33, 22, *p) for p in around(33, 22, 8, 6)]
    with obj('4'): E(9, 20, 25, 34, 'a'); C(13, 19, 2, 'p')
    E(11, 26, 20, 33, 'w'); dot_eyes(14, 24, 2, '4', 1); C(12, 27, 0, 'p'); R(4, 7, 43, 10, 'r')


@X('Snack Time Juice Box', 'O')
def _():
    fill('p'); R(0, 39, 47, 47, 'P')
    with obj('4'): R(9, 14, 26, 42, 'O'); P('y', 9, 14, 13, 9, 30, 9, 26, 14); P('e', 26, 14, 30, 9, 30, 37, 26, 42)
    L('w', 2, 20, 11, 23, 2, 29, 2); C(17.5, 27, 6, 'y'); leaf(17, 21, 5, -3, 'g'); dot_eyes(17.5, 26, 2, '4', 1); grin(17.5, 29, 2)
    with obj('4'): C(38, 36, 6, 'a')
    [C(x, y, 1, 'n') for x, y in ((36, 34), (40, 35), (37, 39))]; C(43, 31, 2, 'p')


@X('Library Corner Caterpillar', 'l')
def _():
    fill('l'); R(0, 41, 47, 47, 'g')
    for i, c in enumerate('royb'):
        x, y = 40 - i * 8, 34 - (i % 2) * 3
        with obj('4'): C(x, y, 6, c)
        R(x - 2, y + 6, x - 1, y + 9, '4')
    with obj('4'): C(9, 24, 8, 'g')
    specs(9, 23, 3, '4', 'w'); L('4', 1, 5, 17, 3, 11); L('4', 1, 13, 17, 15, 11)
    with obj('4'): P('w', 16, 12, 25, 15, 25, 28, 16, 25); P('w', 34, 12, 25, 15, 25, 28, 34, 25)
    [L('2', 1, 18, y, 23, y + 1) for y in (16, 20)]; [L('2', 1, 27, y + 1, 32, y) for y in (16, 20)]


@X('Kids in a Cardboard Rocket', 'B')
def _():
    fill('B'); night('y', 14, 20, 5)
    with obj('4'): P('a', 23.5, 1, 36, 16, 36, 40, 11, 40, 11, 16); P('e', 11, 28, 2, 42, 11, 40); P('e', 36, 28, 45, 42, 36, 40)
    C(18, 23, 5, 's'); C(30, 23, 5, 's'); C(18, 24, 3, 'c'); C(30, 24, 3, 'a'); L('n', 1, 12, 16, 35, 16); L('r', 2, 14, 34, 33, 34); [P(c, x, 41, x + 6, 41, x + 3, 47) for x, c in ((13, 'O'), (20, 'y'), (27, 'O'))]


@X('Blackboard Full of Doodles', 'G')
def _():
    fill('n'); board(1, 1, 46, 40); star(9, 11, 4, 'y', 5); H(23, 11, 5, 'w', 1); dot_eyes(23, 10, 2, 'w', 1); grin(23, 13, 2, 'w'); heart(38, 11, 4, 'p'); L('w', 1, 6, 32, 6, 24, 12, 19, 18, 24, 18, 32, 6, 32); L('s', 1, 24, 30, 27, 24, 30, 30, 33, 24, 36, 30); rays(40, 28, 1, 5, 8, 'y', 1); R(4, 42, 14, 44, 'w'); R(34, 42, 43, 45, 'b')


@X('PE Class Hoop Octopus', 'y')
def _():
    fill('y'); R(0, 40, 47, 47, 'O')
    with obj('4'): C(23.5, 14, 10, 'P'); [L('P', 4, x, 21, x2, 34, x3, 41) for x, x2, x3 in ((16, 9, 5), (21, 19, 17), (27, 29, 31), (31, 38, 42))]
    dot_eyes(23.5, 12, 4, 'w', 3); dot_eyes(23.5, 13, 4, '4', 1); grin(23.5, 18, 3); H(7, 28, 6, 'b', 1); H(40, 28, 6, 'r', 1); H(23.5, 29, 6, 'g', 1)


@X('Glue Stick and Scissors', 't')
def _():
    fill('t'); R(4, 4, 30, 24, 'w'); [L('2', 1, x, 15, x + 2, 15) for x in range(5, 30, 4)]
    with obj('4', turn=20, at=(38, 24)): R(33, 18, 43, 42, 'y'); R(33, 8, 43, 18, 'w'); R(35, 3, 41, 8, 'S')
    with obj(turn=20, at=(38, 24)): R(33, 26, 43, 34, 'r')
    L('1', 3, 20, 14, 12, 34); L('2', 3, 10, 16, 20, 34); H(9, 38, 4, 'r', 2); H(22, 38, 4, 'r', 2); C(15, 25, 1, '4')


@X('Costume Day Little Pirate', 's')
def _():
    fill('m'); R(0, 38, 47, 47, 't')
    with obj('4'): P('r', 11, 48, 14, 32, 33, 32, 36, 48)
    head(23.5, 22, 10, 'c', 'n'); [R(12, y, 35, y + 1, 'w') for y in (38, 43)]
    with obj('4'): P('4', 8, 15, 23.5, 2, 39, 15)
    C(23.5, 10, 2, 'w'); R(26, 20, 31, 24, '4'); L('4', 1, 14, 17, 33, 22); L('1', 3, 41, 18, 41, 34); R(37, 34, 45, 36, 'o')


@X('Measuring Height on the Door', 'd')
def _():
    fill('c')
    with obj('4'): R(22, 2, 44, 46, 't')
    R(25, 6, 41, 20, 'T'); R(25, 26, 41, 42, 'T'); C(25, 23, 1, 'y'); R(16, 2, 20, 46, 'w'); [R(16, y, 18, y, 'r') for y in range(4, 46, 4)]; person(9, 46, 'O', 'B', h=30, hair='e'); R(4, 14, 20, 15, 'b')


@X('Crossing Duck Family', '2')
def _():
    fill('3'); R(0, 0, 47, 9, 'l'); R(0, 40, 47, 47, 'l'); [R(x, 10, x + 5, 39, 'w') for x in range(1, 48, 10)]
    bird(13, 22, 9, 'y', 'o', 'O', flip=True, legs='O') if 0 else bird(14, 22, 9, 'y', 'o', 'O', legs='O'); bird(29, 28, 4, 'y', 'o', 'O', legs='O'); bird(40, 29, 4, 'y', 'o', 'O', legs='O')


@X('Magnifier over an Ink Blot', 'u')
def _():
    fill('w'); [R(0, y, 47, y, 's') for y in range(5, 48, 6)]; R(6, 0, 6, 47, 'p'); L('n', 5, 32, 34, 44, 46); C(22, 22, 16, 'o'); C(22, 22, 13, 'S'); C(22, 22, 7, 'B'); [C(*p, r, 'B') for p, r in zip(around(22, 22, 8, 6, 10), (3, 2, 3, 2, 3, 2))]; C(19, 19, 1, 'b')


@X('School Roof Weather Cock', 'k')
def _():
    fill('k'); cloud(8, 10, 10); cloud(41, 20, 10)
    with obj('4'): P('b', 0, 47, 0, 42, 23.5, 30, 47, 42, 47, 47); R(23, 16, 24, 32, '4')
    R(10, 24, 37, 25, '4'); T(6, 23, 'W', '4', 1); T(39, 23, 'E', '4', 1)
    with obj('4'): E(14, 7, 31, 19, 'O'); C(31, 7, 4, 'O'); P('r', 16, 14, 4, 4, 14, 2, 20, 9); P('y', 34, 6, 39, 8, 34, 9)
    [C(x, 2, 1, 'r') for x in (30, 33)]; C(32, 6, 0, '4')


@X('Maths Cubes Staircase', 'P')
def _():
    fill('p')
    for i, c in enumerate('rOygb'):
        for j in range(i + 1):
            x, y = 2 + i * 9, 38 - j * 8
            with obj('4'): R(x, y, x + 7, y + 7, c)
            C(x + 2, y + 2, 0, 'w')
    R(0, 46, 47, 47, 'P'); pet(11, 22, 4, '2', 'mouse', 'w', None); star(39, 2, 2, 'y', 4) if 0 else None


@X('Singing Assembly Hall', 'R')
def _():
    fill('R'); R(0, 0, 47, 6, 'o'); [R(x, 6, x + 5, 30, 'r') for x in (0, 9, 34, 43)]
    for j, y in enumerate((17, 28)):
        for i in range(4 if j else 3): x = 8 + i * 11 if j else 13 + i * 11; C(x, y, 4, 'cace'[i]); K(x - 4, y - 4, x + 4, y + 4, 180, 360, 'NnOy'[(i + j) % 4]); E(x - 1, y + 1, x + 1, y + 3, '4'); R(x - 4, y + 5, x + 4, y + 9, 'w')
    R(0, 38, 47, 47, 'n'); notes('y', 4, 10, 42, 12)


@X('Bike Shed Rainbow Row', 'S')
def _():
    fill('s'); R(0, 38, 47, 47, '2'); P('R', 0, 8, 47, 4, 47, 9, 0, 13); [R(x, 10, x + 1, 40, 'e') for x in (2, 44)]
    for x, c in ((8, 'r'), (18, 'o'), (28, 'g'), (38, 'V')): H(x - 1, 36, 6, '4', 1); L(c, 2, x, 36, x + 2, 24); L(c, 2, x - 1, 24, x + 6, 22); L('4', 1, x - 2, 20, x + 3, 20)


@X('Nature Table Treasures', 'a')
def _():
    fill('l'); R(0, 30, 47, 47, 'e'); R(0, 30, 47, 32, 'n')
    with obj('4'): E(4, 18, 16, 32, 'a'); K(3, 15, 17, 28, 180, 360, 'n')
    R(9, 12, 11, 16, 'N'); N(26, 22, 9, 5, -90, 'O', .5) if 0 else star(27, 22, 8, 'O')
    with obj('4'): C(40, 24, 6, 'P')
    A(35, 19, 45, 29, 0, 300, 'p', 1); A(38, 22, 43, 27, 90, 400, 'p', 1); leaf(18, 42, 14, -4, 'r'); leaf(44, 40, -12, 3, 'y'); [C(x, 42, 2, '2') for x in (6, 11)]


@X('Snow Day Closed Gate', 'b')
def _():
    fill('b'); [C(x, y, 1, 'w') for x, y in ((5, 6), (18, 3), (30, 9), (43, 5), (10, 15), (38, 16), (24, 14))]; R(0, 36, 47, 47, 'w')
    with obj('4'): R(2, 14, 8, 40, 'e'); R(39, 14, 45, 40, 'e')
    R(1, 11, 9, 14, 'w'); R(38, 11, 46, 14, 'w'); [R(x, 20, x, 40, '4') for x in range(11, 38, 4)]; R(9, 22, 38, 23, '4'); R(9, 36, 38, 37, '4')
    with obj('4'): R(13, 25, 34, 33, 'y')
    T(16, 27, 'SNOW', 'r', 1) if 0 else T(15, 27, 'SNOW', 'r', 1)


@X('Teacher Owl Flash Cards', 'e')
def _():
    fill('T'); R(0, 40, 47, 47, 'n')
    with obj('4'): E(5, 11, 27, 43, 'e'); C(16, 14, 9, 'e'); P('e', 7, 10, 7, 1, 14, 6); P('e', 25, 10, 25, 1, 18, 6)
    E(10, 23, 22, 40, 'c'); [(C(x, 13, 4, 'w'), C(x, 13, 1, '4')) for x in (12, 20)]; P('O', 14, 17, 18, 17, 16, 21)
    with obj('4'): R(28, 12, 44, 32, 'w')
    with obj('4'): C(36, 23, 5, 'r')
    R(36, 16, 36, 18, 'n'); leaf(37, 17, 4, -3, 'g'); L('e', 3, 24, 28, 29, 24)


@X('Tug of Yarn Knitting Club', 'm')
def _():
    fill('m'); R(0, 38, 47, 47, 'e')
    with obj('4'): C(13, 27, 11, 'P'); C(37, 31, 8, 'b')
    [A(13 - w, 16, 13 + w, 38, 90, 270, 'p', 1) for w in (4, 9)]; [A(37 - w, 23, 37 + w, 39, 90, 270, 's', 1) for w in (3, 6)]; L('o', 2, 4, 6, 24, 30); L('o', 2, 24, 6, 4, 32); C(4, 6, 2, 'r'); C(24, 6, 2, 'r'); L('b', 1, 37, 39, 28, 44, 14, 42, 4, 45)


@X('Solar System Mobile', 'V')
def _():
    fill('V'); R(0, 0, 47, 2, 'e')
    for x, y, r, c in ((7, 24, 4, 'O'), (16, 34, 5, 'b'), (27, 20, 7, 'y'), (38, 32, 5, 'r'), (43, 14, 3, 'm')):
        L('w', 1, x, 3, x, y - r)
        with obj('4'): C(x, y, r, c)
    A(14, 14, 40, 26, 0, 180, 'w', 1); E(13, 32, 17, 36, 'g'); [C(x, y, 0, 'w') for x, y in ((4, 40), (28, 42), (44, 42), (20, 12))]


@X('Sports Day Sack Race', 'g')
def _():
    fill('s'); R(0, 24, 47, 47, 'g'); [R(0, y, 47, y, 'w') for y in (32, 46)]; bunting(2, 'r', 'y', 'b')
    for x, y, h in ((9, 15, 'n'), (24, 19, 'y'), (39, 15, 'O')):
        with obj('4'): C(x, y, 4, 'c'); R(x - 4, y + 5, x + 4, y + 10, 'rbP'[x // 15]); P('a', x - 5, y + 10, x + 5, y + 10, x + 6, y + 24, x - 6, y + 24)
        K(x - 4, y - 4, x + 4, y + 4, 180, 360, h); dot_eyes(x, y + 1, 1, '4', 1)


@X('Lunch Tray Smiley Food', 'b')
def _():
    fill('b')
    with obj('4'): Q(2, 5, 45, 43, 4, 'O')
    C(17, 24, 13, 'w'); C(17, 24, 11, 'S'); dot_eyes(17, 20, 5, 'g', 3); A(9, 20, 25, 33, 20, 160, 'r', 3); C(17, 25, 2, 'o')
    with obj('4'): R(34, 9, 42, 23, 'w'); R(34, 27, 42, 39, 'y')
    R(35, 13, 41, 18, 'b'); E(35, 29, 41, 37, 'P')


@X('Bee Spelling Flowers', 's')
def _():
    fill('s'); R(0, 38, 47, 47, 'g')
    for x, t, c in ((8, 'B', 'P'), (23, 'E', 'V'), (38, 'E', 'O')): R(x, 32, x + 1, 42, 'G'); bloom(x, 28, 7, c, 'w', 6); C(x, 28, 3, 'w'); T(x - 1, 26, t, '4', 1)
    with obj('4'): E(14, 7, 31, 18, 'y'); E(18, 1, 25, 8, 'w')
    [R(x, 8, x + 1, 17, '4') for x in (19, 24)]; C(29, 11, 0, '4'); [L('4', 1, *v) for v in ((12, 13, 6, 11, 3, 15),)]


@X('Paper Chain Snowmen', 'R')
def _():
    fill('R'); [C(x, y, 0, 'w') for x, y in ((3, 4), (16, 7), (30, 3), (44, 8), (22, 44), (6, 42), (40, 43))]
    for x, c in ((8, 'g'), (24, 'b'), (40, 'y')): C(x, 30, 8, 'w'); C(x, 17, 5, 'w'); dot_eyes(x, 16, 2, '4', 1); C(x, 18, 0, 'O'); R(x - 5, 21, x + 5, 23, c); [C(x, y, 0, '4') for y in (28, 32)]; R(x - 4, 11, x + 4, 12, '4'); R(x - 2, 7, x + 2, 11, '4')
    R(14, 27, 18, 31, 'w'); R(30, 27, 34, 31, 'w')


@X('Calculator Robot Pal', 'y')
def _():
    fill('o'); R(0, 42, 47, 47, 'e'); L('2', 2, 11, 24, 4, 32); L('2', 2, 36, 24, 43, 14); C(43, 12, 2, '4'); C(4, 34, 2, '4')
    with obj('4'): Q(11, 3, 36, 43, 3, '3')
    R(14, 6, 33, 17, 'l'); dot_eyes(23.5, 10, 4, '4', 2); grin(23.5, 13, 4); [R(14 + i * 7, 21 + j * 7, 18 + i * 7, 25 + j * 7, 'O' if i == 2 else 'w') for i in range(3) for j in range(3)]


@X('Puddle Jump at Break', 's')
def _():
    fill('s'); R(0, 34, 47, 47, '2'); E(6, 36, 42, 46, 'b'); drops('b', 8, 30, 14, 26, 35, 26, 41, 31); head(23.5, 12, 6, 'c', 'e'); 
    with obj('4'): P('y', 15, 19, 32, 19, 34, 32, 13, 32); L('y', 4, 16, 21, 7, 15); L('y', 4, 31, 21, 40, 15); R(16, 33, 21, 40, 'r'); R(26, 33, 31, 40, 'r')
    K(16, 4, 31, 20, 180, 360, 'y'); R(23, 20, 24, 31, 'o')


@X('Science Fair Ribbon Plant', 'G')
def _():
    fill('m'); R(0, 40, 47, 47, 'e')
    with obj('4'): R(3, 4, 12, 30, 'w'); R(35, 4, 44, 30, 'w'); R(13, 4, 34, 30, 'w')
    for i, h in enumerate((4, 8, 13)): R(5 + i * 2, 26 - h, 6 + i * 2, 26, 'b')
    C(39.5, 14, 3, 'o'); pot(23.5, 33, 12, 9, 'O', 'e') if 0 else P('O', 17, 31, 30, 31, 28, 41, 19, 41); R(23, 14, 24, 31, 'g'); leaf(24, 24, 9, -7, 'g'); leaf(23, 26, -9, -7, 'g'); bloom(23.5, 11, 4, 'P', 'y', 6)
    with obj('4'): C(40, 36, 4, 'b')
    P('b', 38, 39, 36, 46, 40, 43); P('b', 42, 39, 45, 46, 40, 43); C(40, 36, 1, 'w')


@X('School Guitar Lesson Cat', 'O')
def _():
    fill('V'); R(0, 41, 47, 47, 'v')
    with obj('4'): sit(23.5, 45, 42, 'O', 'cat', 'w', 'p', 'w')
    with obj('4', turn=-25, at=(24, 34)): E(10, 28, 24, 42, 'e'); E(20, 30, 30, 40, 'e'); R(28, 33, 48, 36, 'n')
    with obj(turn=-25, at=(24, 34)): C(21, 35, 2, '4'); L('w', 1, 14, 35, 46, 35)
    notes('y', 4, 8, 40, 6)


@X('Times Table Ladybugs', 'l')
def _():
    fill('g')
    for x, y, n in ((12, 13, 2), (35, 13, 4), (12, 35, 6), (35, 35, 8)):
        with obj('4'): C(x, y - 7, 3, '4'); C(x, y, 8, 'r')
        R(x, y - 7, x, y + 8, '4'); [C(x + (-4 if i % 2 else 4), y - 4 + (i // 2) * 3, 0 if n > 4 else 1, '4') for i in range(n)]; dot_eyes(x, y - 8, 1, 'w', 1)


@X('Hallway Coat Pegs', 'y')
def _():
    fill('y'); R(0, 10, 47, 13, 'e'); R(0, 42, 47, 47, 'n')
    for x, c in ((8, 'r'), (23, 'b'), (38, 'g')):
        R(x, 11, x + 1, 16, '2')
        with obj('4'): P(c, x - 3, 16, x + 4, 16, x + 7, 22, x + 5, 36, x - 4, 36, x - 6, 22)
        R(x, 17, x + 1, 36, 'w'); heart(x + .5, 5, 3, c)
    with obj('4'): [E(x, 38, x + 7, 44, c) for x, c in ((3, 'O'), (11, 'O'), (30, 'P'), (38, 'P'))]


@X('Parachute Game Circle', 'g')
def _():
    fill('g'); [P('ryb'[i % 3] if i < 9 else 'O', 23.5, 23.5, *around(23.5, 23.5, 17, 12, i * 30)[0], *around(23.5, 23.5, 17, 12, i * 30)[1]) for i in range(12)]; C(23.5, 23.5, 3, 'w'); [(C(*p, 3, c), C(*p, 1, h)) for p, c, h in zip(around(23.5, 23.5, 20, 8, 15), 'cacacaca', 'nNOynNOy')]


@X('Wobbly Stack of Chairs', 'P')
def _():
    fill('u'); R(0, 43, 47, 47, 'v')
    for i, c in enumerate('bOgr'):
        x, y = 13 + (i % 2) * 3, 34 - i * 9
        L('2', 2, x, y, x - 1, y + 9); L('2', 2, x + 15, y, x + 16, y + 9)
        with obj('4'): R(x - 1, y - 3, x + 17, y, c); R(x - 2, y - 11, x + 2, y, c)
    pet(40, 36, 4, '2', 'mouse', 'p', None)


@X('Goodbye Summer School Sun', 'o')
def _():
    fill('k'); C(23.5, 18, 12, 'y'); rays(23.5, 18, 15, 22, 14, 'o', 2); dot_eyes(23.5, 16, 5, '4', 2); grin(23.5, 21, 5); R(0, 36, 47, 47, 'G')
    with obj('4'): R(4, 30, 20, 44, 'w'); P('r', 2, 30, 22, 30, 12, 22)
    R(10, 37, 14, 44, 'e'); person(29, 45, 'b', 'B', h=15, hair='n', hands=((33, 29), (25, 38))); person(39, 45, 'P', 'V', h=15, hair='y', hands=((43, 29), (35, 38)))


@X('Abacus on a Windowsill', 's')
def _():
    fill('s'); R(0, 40, 47, 47, 'e'); cloud(10, 8, 10)
    with obj('4'): R(5, 11, 42, 42, 'n')
    R(8, 14, 39, 39, 'c')
    for j, c in enumerate('rygbP'): y = 16 + j * 5; R(8, y + 1, 39, y + 1, '2'); [R(x, y, x + 2, y + 3, c) for x in [9 + i * 4 for i in range(5 - j)] + [36 - i * 4 for i in range(j)]]


@X('School Photo Say Cheese', 'P')
def _():
    fill('V'); R(0, 40, 47, 47, 'B')
    with obj('4'): R(3, 4, 44, 38, 'w')
    R(6, 7, 41, 35, 's')
    for x, y, s, h, c in ((13, 18, 'c', 'O', 'r'), (24, 21, 'a', 'N', 'y'), (35, 18, 'c', 'y', 'g')): R(x - 5, y + 6, x + 5, 35, c); head(x, y, 5, s, h)
    R(18, 41, 30, 45, 'o')


@X('Compass Drawing Flower', 'w')
def _():
    fill('w'); [R(x, 0, x, 47, 'S') for x in range(3, 48, 6)]; [R(0, y, 47, y, 'S') for y in range(3, 48, 6)]; H(20, 27, 15, 'b', 1); [H(*p, 8, c, 1) for p, c in zip(around(20, 27, 8, 6), 'PVPVPV')]
    with obj('4'): L('2', 3, 32, 6, 20, 27); L('2', 3, 32, 6, 42, 28); C(32, 6, 3, 'o')
    L('r', 3, 40, 24, 43, 31)


@X('Show and Tell Tarantula', 'o')
def _():
    fill('o'); R(0, 40, 47, 47, 'e')
    with obj('4'): R(6, 8, 41, 42, 's'); R(6, 34, 41, 42, 'd'); R(4, 5, 43, 9, '3')
    [L('4', 2, 23.5, 25, 23.5 + s * 9, 18 + i * 4, 23.5 + s * 13, 25 + i * 4) for s in (-1, 1) for i in range(4)]
    with obj('4'): C(23.5, 29, 6, 'n'); C(23.5, 21, 4, 'n')
    dot_eyes(23.5, 20, 2, 'w', 1); R(20, 28, 27, 29, 'O'); leaf(10, 34, 4, -10, 'g')


@X('Wind Chime of Spoons', 'm')
def _():
    fill('m'); cloud(40, 40, 12); L('e', 3, 4, 10, 43, 10); L('4', 1, 23, 2, 8, 10); L('4', 1, 24, 2, 39, 10)
    for x, h, c in ((7, 18, '2'), (15, 24, 'O'), (23, 20, '2'), (31, 26, 'b'), (39, 19, '2')):
        L('4', 1, x, 11, x, 16); L(c, 2, x, 16, x, 16 + h - 8)
        with obj('4'): E(x - 3, 10 + h, x + 3, 19 + h, c)


@X('Fire Drill Line Up', 'l')
def _():
    fill('s'); R(0, 30, 47, 47, 'l')
    with obj('4'): R(2, 4, 45, 18, 'O')
    [R(x, 7, x + 6, 14, 'y') for x in (6, 16, 26, 36)]; [person(x, 42, c, 'B', k, h, h=20) for x, c, k, h in ((6, 'r', 'c', 'n'), (15, 'b', 'a', 'N'), (24, 'g', 'c', 'O'), (33, 'P', 'c', 'y'), (42, 'y', 'a', 'N'))]; C(41, 21, 2, 'r')


@X('Origami Fox and Frog', 'V')
def _():
    fill('V'); [R(x, y, x + 7, y + 7, 'v') for x in range(0, 48, 16) for y in range(0, 48, 16)]
    with obj('4'): P('O', 3, 4, 13, 12, 22, 4, 22, 20, 13, 30, 3, 20)
    P('w', 3, 20, 13, 22, 13, 30); P('w', 22, 20, 13, 22, 13, 30); dot_eyes(12.5, 17, 4, '4', 2)
    with obj('4'): P('g', 24, 40, 28, 28, 35, 22, 42, 28, 46, 40, 40, 44, 30, 44)
    P('l', 28, 28, 35, 22, 42, 28, 35, 34); P('G', 24, 40, 35, 36, 46, 40, 40, 44, 30, 44); dot_eyes(35, 28, 4, '4', 2)


@X('Geography Volcano Map', 'b')
def _():
    fill('b'); P('a', 4, 30, 10, 14, 24, 8, 38, 14, 44, 28, 36, 40, 16, 42); P('g', 8, 28, 14, 16, 24, 11, 35, 16, 40, 28, 34, 36, 17, 38); P('e', 15, 30, 21, 16, 27, 16, 33, 30); P('r', 21, 16, 27, 16, 28, 21, 25, 19, 23, 24, 20, 20); smoke(24, 10, 'w') if 0 else [C(x, y, r, 'w') for x, y, r in ((24, 11, 2), (27, 7, 3), (32, 4, 3))]; palm(12, 32, 9, 'G', 'n'); L('r', 1, 20, 34, 24, 36, 30, 34); [L('s', 1, x, y, x + 4, y) for x, y in ((2, 6), (40, 8), (3, 42), (41, 42))]


@X('Homework Eaten by the Dog', 'y')
def _():
    fill('y'); R(0, 41, 47, 47, 'o')
    with obj('4'): sit(16, 45, 40, 'w', 'dog', 'w', 'e', 'w')
    E(17, 13, 24, 21, 'e') if 0 else None
    with obj('4'): P('S', 20, 22, 44, 18, 46, 40, 24, 42, 26, 37, 22, 34, 26, 30)
    [L('b', 1, 29, y, 42, y - 2) for y in (26, 30, 34)]; T(36, 34, 'A', 'r', 1); [C(x, y, 1, 'S') for x, y in ((6, 42), (32, 45))]


@X('Hopscotch Frog Champion', '2')
def _():
    fill('2')
    for n, (x, y) in enumerate(((17, 35), (17, 24), (5, 13), (29, 13), (17, 2))): H(0, 0, 0, 'w', 1) if 0 else (R(x, y, x + 12, y + 10, 'w'), R(x + 1, y + 1, x + 11, y + 9, 'ryPbO'[n]), T(x + 5, y + 3, str(n + 1), 'w', 1))
    with obj('4'): C(38, 34, 7, 'g'); C(34, 26, 3, 'g'); C(42, 26, 3, 'g')
    C(34, 26, 1, '4'); C(42, 26, 1, '4'); grin(38, 33, 4); E(33, 36, 43, 41, 'l')


@X('Choir Bird on a Music Stand', 'T')
def _():
    fill('T'); R(0, 42, 47, 47, 't'); L('2', 2, 23, 28, 23, 42); L('2', 2, 23, 40, 14, 46); L('2', 2, 24, 40, 33, 46)
    with obj('4'): P('w', 6, 16, 23, 19, 23, 33, 6, 30); P('w', 41, 16, 24, 19, 24, 33, 41, 30)
    [L('2', 1, 8, y, 21, y + 2) for y in (19, 23, 27)]; [L('2', 1, 26, y + 2, 39, y) for y in (19, 23, 27)]; [C(x, y, 1, '4') for x, y in ((11, 23), (17, 26), (30, 26), (36, 22))]; bird(24, 11, 6, 'y', 'o', 'O'); notes('p', 38, 8)


@X('Class Jar of Ladybird Beans', 'p')
def _():
    fill('p'); R(0, 40, 47, 47, 'P')
    with obj('4'): Q(8, 13, 39, 44, 6, 'S'); R(11, 6, 36, 13, 'b')
    [C(10 + (i * 7) % 29, 24 + (i // 4) * 4 + (i % 2), 2, 'rygVO'[i % 5]) for i in range(19)]
    with obj('4'): R(14, 16, 33, 24, 'w')
    T(16, 18, '100!', 'r', 1)


@X('Umbrella Dance Rehearsal', 'B')
def _():
    fill('B'); R(0, 38, 47, 47, 'n'); P('v', 0, 0, 14, 0, 30, 38, 4, 38)
    for x, c in ((11, 'y'), (35, 'P')):
        with obj('4'): K(x - 10, 3, x + 10, 25, 180, 360, c)
        L('w', 1, x, 4, x, 13); L('2', 1, x + 5, 14, x + 5, 28); person(x, 43, c, 'w', h=22, hair='n' if x < 20 else 'O', hands=((x + 5, 26), (x - 6, 32)))


@X('Parrot Repeats the Lesson', 'g')
def _():
    fill('l'); board(20, 2, 46, 22); T(24, 6, 'ABC', 'w', 1); T(24, 14, 'ABC', 'y', 1); R(0, 40, 47, 47, 'e'); R(4, 38, 30, 40, 'n'); R(14, 40, 17, 47, 'n')
    with obj('4'): E(8, 12, 24, 40, 'b'); C(17, 14, 8, 'b'); P('o', 23, 10, 31, 15, 28, 22, 22, 18); P('B', 9, 22, 16, 24, 12, 38, 8, 34)
    C(19, 12, 2, 'w'); D('4', 1, 1, 19, 12); E(14, 24, 22, 38, 'y')
    with obj('4'): R(34, 30, 44, 42, 'w')

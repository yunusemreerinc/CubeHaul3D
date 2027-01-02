"""The drawing kit of the pictures that bring the shelf's 114-level themes to one hundred and fifty (draw_to_150.py) and
then to two hundred (draw_to_200.py).

Every picture is a 48 x 48 board, one pixel per cube. The functions draw on the board being made; a colour is one
character of COLOURS. All shapes are this project's own: simple geometry, no outside artwork.
"""
import math, os, random, re, sys
from contextlib import contextmanager
from PIL import Image, ImageDraw

sys.path.insert(0, os.path.dirname(os.path.dirname(os.path.abspath(__file__))))
from draw_birthday import rgb

SIZE = 48
COLOURS = {'r': '#e0303f', 'R': '#96132b', 'p': '#f77fa3', 'P': '#c8356f', 'q': '#fdc4d6', 'o': '#f0b429', 'd': '#a8741a', 'y': '#ffe066',
           'O': '#f28a2e', 'g': '#4c9f50', 'G': '#2b6636', 'l': '#9ad17f', 'm': '#a6e8c8', 'n': '#8a5230', 'N': '#4d2b1b', 'a': '#d9a066',
           'c': '#ffe3b0', 'k': '#ff8a70', 'e': '#b5502a', 'f': '#8f8a3a', 's': '#8fd0f0', 'b': '#3f7fd0', 'B': '#2b2f5c', 'S': '#c4e8f7',
           'v': '#7b4bb3', 'V': '#4b2a78', 'u': '#c9a2e8', 't': '#2fa39a', 'T': '#1b5f66', '1': '#c9ccd8', '2': '#8e93a6', '3': '#555a6e',
           '4': '#262430', 'w': '#ffffff'}
FONT = {'0': '###/#.#/#.#/#.#/###', '1': '.#./##./.#./.#./###', '2': '###/..#/###/#../###', '3': '###/..#/.##/..#/###', '4': '#.#/#.#/###/..#/..#',
        '5': '###/#../###/..#/###', '6': '###/#../###/#.#/###', '7': '###/..#/..#/.#./.#.', '8': '###/#.#/###/#.#/###', '9': '###/#.#/###/..#/###',
        'A': '.#./#.#/###/#.#/#.#', 'B': '##./#.#/##./#.#/##.', 'C': '.##/#../#../#../.##', 'D': '##./#.#/#.#/#.#/##.', 'E': '###/#../##./#../###',
        'F': '###/#../##./#../#..', 'G': '.##/#../#.#/#.#/.##', 'H': '#.#/#.#/###/#.#/#.#', 'I': '###/.#./.#./.#./###', 'J': '..#/..#/..#/#.#/.#.',
        'K': '#.#/#.#/##./#.#/#.#', 'L': '#../#../#../#../###', 'M': '#.#/###/###/#.#/#.#', 'N': '##./#.#/#.#/#.#/#.#', 'O': '.#./#.#/#.#/#.#/.#.',
        'P': '##./#.#/##./#../#..', 'Q': '.#./#.#/#.#/.#./..#', 'R': '##./#.#/##./#.#/#.#', 'S': '.##/#../.#./..#/##.', 'T': '###/.#./.#./.#./.#.',
        'U': '#.#/#.#/#.#/#.#/###', 'V': '#.#/#.#/#.#/#.#/.#.', 'W': '#.#/#.#/###/###/#.#', 'X': '#.#/#.#/.#./#.#/#.#', 'Y': '#.#/#.#/.#./.#./.#.',
        'Z': '###/..#/.#./#../###', '+': '.../.#./###/.#./...', '-': '.../.../###/.../...', '=': '.../###/.../###/...', '!': '.#./.#./.#./.../.#.',
        '?': '##./..#/.#./.../.#.', ' ': '.../.../.../.../...', '.': '.../.../.../.../.#.', ':': '.../.#./.../.#./...', '/': '..#/..#/.#./#../#..',
        '*': '.../#.#/.#./#.#/...', '<': '..#/.#./#../.#./..#', '>': '#../.#./..#/.#./#..', '%': '#.#/..#/.#./#../#.#', '(': '.#./#../#../#../.#.', ')': '.#./..#/..#/..#/.#.'}


class _Board: im = d = None
_b = _Board()


def _set(im): _b.im, _b.d = im, ImageDraw.Draw(im)
def _c(c): return rgb(COLOURS[c])
def _pts(v): return [(v[i], v[i + 1]) for i in range(0, len(v), 2)]


# ---- shapes ----
def fill(c): R(0, 0, 47, 47, c)
def R(x0, y0, x1, y1, c): _b.d.rectangle((min(x0, x1), min(y0, y1), max(x0, x1), max(y0, y1)), fill=_c(c))
def Q(x0, y0, x1, y1, r, c): _b.d.rounded_rectangle((x0, y0, x1, y1), r, fill=_c(c))
def E(x0, y0, x1, y1, c): _b.d.ellipse((min(x0, x1), min(y0, y1), max(x0, x1), max(y0, y1)), fill=_c(c))
def C(x, y, r, c): E(x - r, y - r, x + r, y + r, c)
def P(c, *v): _b.d.polygon(_pts(v), fill=_c(c))
def K(x0, y0, x1, y1, a, b, c): _b.d.chord((x0, y0, x1, y1), a, b, fill=_c(c))
def W(x0, y0, x1, y1, a, b, c): _b.d.pieslice((x0, y0, x1, y1), a, b, fill=_c(c))
def A(x0, y0, x1, y1, a, b, c, w=1): _b.d.arc((x0, y0, x1, y1), a, b, fill=_c(c), width=w)
def L(c, w, *v):                                                           # a line through the points, its ends round when it is thick
    pts = _pts(v); _b.d.line(pts, fill=_c(c), width=w)
    if w > 2:
        h = (w - 1) / 2
        for x, y in pts: _b.d.ellipse((x - h, y - h, x + h, y + h), fill=_c(c))
def D(c, w, h, *v):                                                        # w x h spots, each at its top left corner
    for x, y in _pts(v): R(x, y, x + w - 1, y + h - 1, c)
def H(x, y, r, c, w=2): A(x - r, y - r, x + r, y + r, 0, 360, c, w)         # a ring
def B(x, y, k, rows, c=None):                                              # a little drawing, k x k to a character: '#' is c, else a colour
    for j, row in enumerate(rows.split('/')):
        for i, ch in enumerate(row):
            if ch != '.': R(x + i * k, y + j * k, x + i * k + k - 1, y + j * k + k - 1, c if ch == '#' else ch)
def T(x, y, s, c, k=1):                                                    # 3 x 5 letters, k x k to a dot
    for i, ch in enumerate(s): B(x + 4 * k * i, y, k, FONT[ch], c)
def N(x, y, r, n, a, c, squash=1): _b.d.polygon([(x + r * math.cos(math.radians(a + 360 * i / n)), y + squash * r * math.sin(math.radians(a + 360 * i / n))) for i in range(n)], fill=_c(c))
def star(x, y, r, c, n=5, inner=.45, a=-90):
    _b.d.polygon([(x + (r if i % 2 == 0 else r * inner) * math.cos(math.radians(a + 180 * i / n)), y + (r if i % 2 == 0 else r * inner) * math.sin(math.radians(a + 180 * i / n))) for i in range(2 * n)], fill=_c(c))
def rays(x, y, r0, r1, n, c, w=1, a=0):
    for i in range(n):
        t = math.radians(a + 360 * i / n)
        _b.d.line([(x + r0 * math.cos(t), y + r0 * math.sin(t)), (x + r1 * math.cos(t), y + r1 * math.sin(t))], fill=_c(c), width=w)
def around(x, y, r, n, a=0): return [(round(x + r * math.cos(math.radians(a + 360 * i / n))), round(y + r * math.sin(math.radians(a + 360 * i / n)))) for i in range(n)]
def gear(x, y, r, c, n=8, hole=None):
    for i in range(n):
        t = math.radians(360 * i / n); dx, dy = math.cos(t), math.sin(t)
        _b.d.line([(x, y), (x + dx * (r + 2), y + dy * (r + 2))], fill=_c(c), width=max(2, r // 3))
    C(x, y, r, c)
    if hole: C(x, y, max(1, r // 3), hole)
def heart(x, y, s, c):                                                     # its middle at (x, y), 2 s wide
    if s < 5: B(x - 3, y - 2, 1, '.##.##./#######/#######/.#####./..###../...#...', c); return
    h = s // 2; C(x - h, y - h // 2, h, c); C(x + h, y - h // 2, h, c); P(c, x - s, y - h // 2 + 1, x + s, y - h // 2 + 1, x, y + s)
def leaf(x, y, dx, dy, c, vein=None):
    def at(t, w): return (x + dx * t - dy * w, y + dy * t + dx * w)
    _b.d.polygon([(x, y), at(.2, .13), at(.45, .19), at(.75, .11), (x + dx, y + dy), at(.75, -.11), at(.45, -.19), at(.2, -.13)], fill=_c(c))
    if vein: _b.d.line([(x, y), at(.8, 0)], fill=_c(vein))
def wave(c, y, amp=2, per=12, w=1, x0=0, x1=47, ph=0): _b.d.line([(x, round(y + amp * math.sin((x + ph) * 2 * math.pi / per))) for x in range(x0, x1 + 1)], fill=_c(c), width=w)
def wave_v(x, y0, y1, c, amp=2, per=12, w=2): _b.d.line([(round(x + amp * math.sin(y * 2 * math.pi / per)), y) for y in range(y0, y1 + 1)], fill=_c(c), width=w)   # a weed
def mirror(): _b.im.paste(_b.im.crop((0, 0, 24, 48)).transpose(Image.FLIP_LEFT_RIGHT), (24, 0))     # the left half again on the right
@contextmanager
def obj(line=None, turn=0, dx=0, dy=0, flip=False, at=(23.5, 23.5)):       # what is drawn inside, turned or flipped, gets an outline
    under = _b.im; _set(Image.new('RGBA', (SIZE, SIZE), (0, 0, 0, 0)))
    yield
    top = _b.im
    if flip: top = top.transpose(Image.FLIP_LEFT_RIGHT)
    if turn: top = top.rotate(turn, Image.NEAREST, center=at)
    if dx or dy: moved = Image.new('RGBA', (SIZE, SIZE), (0, 0, 0, 0)); moved.paste(top, (dx, dy)); top = moved
    _set(under)
    if line:
        m = top.getchannel('A'); flat = Image.new('RGBA', (SIZE, SIZE), _c(line))
        for x, y in ((1, 0), (-1, 0), (0, 1), (0, -1)): s = Image.new('L', (SIZE, SIZE), 0); s.paste(m, (x, y)); under.paste(flat, (0, 0), s)
    under.paste(top, (0, 0), top)


# ---- places ----
def cloud(x, y, w=12, c='w'): E(x - w // 2, y - 2, x + w // 2, y + 2, c); E(x - w // 4, y - 4, x + w // 4, y + 1, c)
def sun(x, y, r=5, c='y', ray=None):
    if ray: rays(x, y, r + 2, r + 5, 8, ray, 2)
    C(x, y, r, c)
def hills(y, c, *tops):                                                    # rolling ground to the foot; tops: x, half width, height ...
    R(0, y, 47, 47, c)
    for i in range(0, len(tops), 3): E(tops[i] - tops[i + 1], y - tops[i + 2], tops[i] + tops[i + 1], y + tops[i + 2], c)
def grass(y, c, *xs):
    for i, x in enumerate(xs): L(c, 1, x - 1, y - 3, x, y); L(c, 1, x + 1, y - 2 - i % 2, x, y)
def sea(y, c='b', foam='s', n=9):
    R(0, y, 47, 47, c)
    for i in range(n): x = (i * 17 + 3) % 42; yy = y + 2 + (i * 5) % max(1, 45 - y); R(x, yy, x + 4, yy, foam)
def road(y, h=9, c='3', dash='w'):
    R(0, y, 47, y + h, c)
    for x in range(1, 48, 10): R(x, y + h // 2, x + 5, y + h // 2, dash)
def planks(y, c='n', line='N', step=5):
    R(0, y, 47, 47, c)
    for i, yy in enumerate(range(y, 48, step)):
        R(0, yy, 47, yy, line)
        for x in range(7 + i % 2 * 9, 48, 18): R(x, yy, x, min(47, yy + step - 1), line)
def tiles(y, a, b, s=6):
    for j, yy in enumerate(range(y, 48, s)):
        for i, x in enumerate(range(0, 48, s)): R(x, yy, x + s - 1, min(47, yy + s - 1), a if (i + j) % 2 else b)
def bricks(y0, y1, c, line, w=8, h=4):
    R(0, y0, 47, y1, c)
    for j, y in enumerate(range(y0 + h - 1, y1 + 1, h)):
        R(0, y, 47, y, line)
        for x in range(j % 2 * w // 2 + 1, 48, w): R(x, y - h + 1, x, y, line)
def stripes(y0, y1, c, step=8, w=4, x0=0, x1=47):
    for x in range(x0, x1 + 1, step): R(x, y0, min(x1, x + w - 1), y1, c)
def dots(y0, y1, c, step=8, s=2):
    for j, y in enumerate(range(y0 + 2, y1, step // 2)):
        for x in range(2 + j % 2 * step // 2, 48, step): R(x, y, min(47, x + s - 1), min(y1, y + s - 1), c)
def night(c='w', n=14, y1=30, seed=1):
    r = random.Random(seed)
    for i in range(n): _b.d.point((r.randrange(1, 47), r.randrange(1, y1)), fill=_c(c))
def moon(x, y, r, c='y', bg='B'): C(x, y, r, c); C(x + r // 2 + 1, y - r // 3, r - 1, bg)
def mount(x, y, w, h, c, snow=None):                                       # a peak with its foot on y
    P(c, x - w, y, x, y - h, x + w, y)
    if snow: k = h // 3; q = w * k // h; P(snow, x, y - h, x - q, y - h + k, x - q // 2, y - h + k - 1, x, y - h + k + 2, x + q // 2, y - h + k - 1, x + q, y - h + k)
def tree(x, y, r, c='g', trunk='n'): R(x - 1, y - r, x + 1, y, trunk); C(x, y - r - r // 2, r, c)
def fir(x, y, h, c='G', snow=None):
    for k in range(3): w = h * (k + 2) // 8; P(c, x, y - h + k * h // 4, x - w, y - h + (k + 2) * h // 4, x + w, y - h + (k + 2) * h // 4)
    R(x, y - h // 4, x + 1, y, 'N')
    if snow: P(snow, x, y - h, x - 2, y - h + 3, x + 2, y - h + 3)
def house(x, y, w, h, c, roof, door='N', win='y'):                         # its left foot at (x, y)
    R(x, y - h, x + w, y, c); P(roof, x - 2, y - h, x + w // 2, y - h - w // 2, x + w + 2, y - h); R(x + w // 2 - 1, y - h // 2, x + w // 2 + 1, y, door)
    if w > 9: R(x + 2, y - h + 2, x + 4, y - h + 4, win); R(x + w - 4, y - h + 2, x + w - 2, y - h + 4, win)
def window(x0, y0, x1, y1, frame='w', glass='s', cross=True):
    R(x0, y0, x1, y1, frame); R(x0 + 2, y0 + 2, x1 - 2, y1 - 2, glass)
    if cross: R((x0 + x1) // 2, y0, (x0 + x1 + 1) // 2, y1, frame); R(x0, (y0 + y1) // 2, x1, (y0 + y1 + 1) // 2, frame)
def table(y, c='n', edge='N', legs=True):
    R(1, y, 46, y + 3, c); R(1, y + 3, 46, y + 3, edge)
    if legs: R(4, y + 4, 7, 47, edge); R(40, y + 4, 43, 47, edge)
def wheel(x, y, r, tyre='4', hub='1'): C(x, y, r, tyre); C(x, y, max(1, r // 2), hub)
def flame(x, y, h, c='O', core='y'): P(c, x - h // 3, y, x - h // 3 - 1, y - h // 3, x, y - h, x + h // 3 + 1, y - h // 3, x + h // 3, y); E(x - h // 3, y - h // 3, x + h // 3, y + 1, c); E(x - h // 5, y - h // 3, x + h // 5, y, core)
def smoke(x, y, c='1', n=3, dx=2):
    for i in range(n): C(x + i * dx, y - i * 4, 2 + i, c)
def sprout(x, y, h, c='g'): R(x, y - h, x, y, c); leaf(x, y - h // 2, -h // 2 - 1, -h // 3, c); leaf(x, y - h // 2, h // 2 + 1, -h // 3, c)
def bloom(x, y, r, c, eye='y', n=6):                                       # a flower head
    for px, py in around(x, y, r, n): C(px, py, max(1, r * 2 // 3), c)
    C(x, y, max(1, r // 2), eye)
def head(x, y, r, skin='c', hair='n', smile='R'):                          # a face looking ahead
    C(x, y, r, skin); K(x - r, y - r - 1, x + r, y + r - 1, 180, 360, hair); R(x - r + 2, y - r // 4, x + r - 2, y, skin)
    k = max(2, r // 2); D('4', 1 if r < 7 else 2, 2, x - k, y, x + k - (r > 6), y)
    L(smile, 1, x - k // 2, y + r // 2, x, y + r // 2 + 1, x + k // 2, y + r // 2)
def person(x, y, shirt, legs='B', skin='c', hair='n', h=18, arms=None, hands=None):    # standing, feet at (x, y); arms: both hands from the hips, hands: their points
    k = h // 6; t = y - h
    if hands: arms = [(a - x, b - y + 2 * k + 1) for a, b in hands]
    for s in (-1, 1): R(x + s * k // 2 - (s < 0), y - 2 * k - 1, x + s * k // 2 + (s > 0), y, legs)
    for hx, hy in (arms or ((-k - 2, 0), (k + 2, 0))): L(shirt, 2, x, y - 3 * k - 2, x + hx, y - 2 * k + hy - 1); R(x + hx - (hx < 0), y - 2 * k + hy - 1, x + hx + (hx > 0), y - 2 * k + hy, skin)
    Q(x - k, y - 4 * k - 1, x + k, y - 2 * k, 1, shirt); C(x, t + k, k, skin); K(x - k, t - 1, x + k, t + 2 * k - 1, 180, 360, hair)
def frame(c, inner=None, w=2):
    for i in range(w): _b.d.rectangle((i, i, 47 - i, 47 - i), outline=_c(c))
    if inner: _b.d.rectangle((w, w, 47 - w, 47 - w), outline=_c(inner))
def book(x0, y0, x1, y1, c, band=None): R(x0, y0, x1, y1, c); (band and (R(x0, y0 + 2, x1, y0 + 2, band), R(x0, y1 - 2, x1, y1 - 2, band)))


# ---- things that come back (draw_to_200.py) ----
def dot_eyes(x, y, d=4, c='4', s=2): R(x - d, y, x - d + s - 1, y + s - 1, c); R(x + d - s + 1, y, x + d, y + s - 1, c)
def grin(x, y, w=3, c='4', t=1): A(x - w, y - w, x + w, y + w, 25, 155, c, t)
def pet(x, y, r, c, ears='cat', inner=None, muzzle=None, nose='4', eye='4'):   # an animal's face looking ahead
    k = max(2, r // 3); inner = inner or c
    for s in (-1, 1):
        if ears == 'cat': P(c, x + s * (r - 1), y - r - k, x + s * r, y - k // 2, x + s * (r // 5), y - r + 1); P(inner, x + s * (r - 2), y - r - k + 3, x + s * (r - 2), y - r // 2, x + s * (r // 2), y - r + 2)
        if ears == 'bear': C(x + s * (r - k + 1), y - r + k - 1, k + 1, c); C(x + s * (r - k + 1), y - r + k - 1, max(1, k - 1), inner)
        if ears == 'mouse': C(x + s * r, y - r + 1, k + 2, c); C(x + s * r, y - r + 1, k, inner)
        if ears == 'bunny': q = x + s * r // 2; E(q - k, y - 2 * r - k, q + k, y - r // 2, c); E(q - k + 2, y - 2 * r - k + 3, q + k - 2, y - r // 2, inner)
    C(x, y, r, c)
    if ears == 'dog':
        for s in (-1, 1): E(x + s * r - k, y - r + 1, x + s * r + k, y + k + 1, inner)
    if muzzle: E(x - r // 2 - 1, y, x + r // 2 + 1, y + r - 1, muzzle)
    q = 1 if r < 6 else 2; dot_eyes(x, y - r // 4 - q // 2, r // 2 + (r > 8), eye, q)
    R(x - (r > 5), y + r // 5, x + (r > 5), y + r // 5 + (r > 8), nose)
    if r > 6: R(x, y + r // 5 + 1, x, y + r // 2, nose); A(x - 4, y + r // 2 - 3, x, y + r // 2 + 1, 20, 160, nose, 1); A(x, y + r // 2 - 3, x + 4, y + r // 2 + 1, 20, 160, nose, 1)
def sit(x, y, h, c, ears='cat', belly=None, inner=None, muzzle=None, nose='4'):  # the whole animal sitting, feet at y
    r = h * 3 // 10; E(x - r, y - h // 2 - 1, x + r, y, c)
    if belly: E(x - r // 2 - 1, y - h // 2 + 2, x + r // 2 + 1, y - 2, belly)
    E(x - r - 1, y - 3, x - 1, y + 1, c); E(x + 1, y - 3, x + r + 1, y + 1, c); pet(x, y - h + r, r, c, ears, inner, muzzle, nose)
def bird(x, y, r, c, wing, beak='O', flip=False, legs=None, eye='4'):      # from the side, looking right (left: flip)
    s = -1 if flip else 1; q = max(2, r * 2 // 3); hx, hy = x + s * (r - 1), y - r + 1
    if legs: L(legs, 1, x - 2, y + r - 2, x - 2, y + r + 3); L(legs, 1, x + 2, y + r - 2, x + 2, y + r + 3)
    P(c, x - s * (r - 1), y - 2, x - s * (r * 2), y - r // 2 - 1, x - s * (r * 2), y + 2, x - s * (r - 2), y + r // 2)
    E(x - r, y - r + 2, x + r, y + r - 1, c); C(hx, hy, q, c); P(beak, hx + s * (q - 1), hy - 2, hx + s * (q + max(3, r // 2)), hy, hx + s * (q - 1), hy + 2)
    E(x - s * r // 3 - r // 2 - 1, y - r // 3, x - s * r // 3 + r // 2 + 1, y + r // 2, wing); R(hx + s * (q // 3), hy - q // 3, hx + s * (q // 3) + (r > 6), hy - q // 3 + (r > 6), eye)
def fish(x, y, w, h, c, fin, flip=False, eye='4'):                         # looking right (left: flip)
    s = -1 if flip else 1; P(fin, x - s * (w // 2 - 2), y, x - s * (w // 2 + w // 4), y - h // 2, x - s * (w // 2 + w // 4), y + h // 2)
    P(fin, x - s * 3, y - h // 2 + 1, x + s * 1, y - h // 2 - max(2, h // 4), x + s * (w // 5), y - h // 2 + 2); E(x - w // 2, y - h // 2, x + w // 2, y + h // 2, c)
    P(fin, x - s * 2, y, x - s * (w // 5 + 2), y + h // 4 + 1, x + s * 1, y + h // 4); ex = x + s * (w // 4 + 1); R(ex - 1, y - h // 5 - 1, ex + 1, y - h // 5 + 1, 'w'); R(ex, y - h // 5, ex + (w > 16) * s, y - h // 5, eye)
def car(x, y, w, c, glass='s', tyre='4', hub='1'):                         # from the side, its left at x, wheels on y
    h = w // 4; r = max(3, w // 8); Q(x + w // 5, y - 2 * h - r, x + w * 4 // 5, y - h, 3, c); Q(x, y - h - r, x + w, y - r + 1, 2, c)
    R(x + w // 5 + 2, y - 2 * h - r + 2, x + w // 2 - 1, y - h - r, glass); R(x + w // 2 + 1, y - 2 * h - r + 2, x + w * 4 // 5 - 2, y - h - r, glass)
    wheel(x + w // 5 + 1, y - r, r, tyre, hub); wheel(x + w * 4 // 5 - 1, y - r, r, tyre, hub)
def balloon(x, y, r, c, to=None, string='4'):
    if to: L(string, 1, x, y + r + 2, *to)
    E(x - r, y - r - 1, x + r, y + r + 1, c); P(c, x - 1, y + r + 3, x, y + r, x + 1, y + r + 3); R(x - r // 2, y - r // 2, x - r // 2 + (r > 5), y - r // 2 + 1, 'w')
def bow(x, y, w, c): P(c, x, y, x - w, y - w // 2 - 1, x - w, y + w // 2 + 1); P(c, x, y, x + w, y - w // 2 - 1, x + w, y + w // 2 + 1); R(x - 1, y - 1, x + 1, y + 1, c)
def gift(x, y, w, h, c, band):                                             # its left foot at (x, y)
    m = x + w // 2; R(x, y - h, x + w, y, c); R(m - 1, y - h, m + 1, y, band); R(x, y - h // 2 - 1, x + w, y - h // 2, band); bow(m, y - h - 2, max(3, w // 4), band)
def flag(x, y, h, c, w=10, pole='n', s=1, c2=None):                        # its pole's foot at (x, y), flying to the right (s = -1: left)
    R(x, y - h, x + 1, y, pole); k = max(5, h // 3); P(c, x + (s > 0) * 2 - (s < 0), y - h, x + s * w, y - h + k // 2, x + (s > 0) * 2 - (s < 0), y - h + k)
def bunting(y, *cs):                                                       # little flags on a line across
    for i in range(6): P(cs[i % len(cs)], i * 8, y + (i % 3 > 0), i * 8 + 6, y + (i % 3 > 0), i * 8 + 3, y + 6 + (i % 3 > 0))
    R(0, y, 47, y, '4')
def pot(x, y, w, h, c, rim=None): P(c, x - w // 2, y, x + w // 2, y, x + w // 2 - h // 4, y + h, x - w // 2 + h // 4, y + h); R(x - w // 2 - 1, y, x + w // 2 + 1, y + 2, rim or c)   # the middle of its top at (x, y)
def cup(x, y, w, h, c, drink=None, s=1):                                   # its top left at (x, y); s: the handle's side, 0: none
    if s: A(x + (w - 3 if s > 0 else -5), y + 2, x + (w + 5 if s > 0 else 3), y + h - 3, 0, 360, c, 2)
    Q(x, y, x + w, y + h, 2, c)
    if drink: R(x + 2, y, x + w - 2, y + 1, drink)
def boat(x, y, w, c, sail=None, mast='n'):                                 # the middle of its deck at (x, y)
    if sail: R(x, y - w * 3 // 4, x + 1, y, mast); P(sail, x + 3, y - w * 3 // 4, x + 3, y - 2, x + w // 2, y - 2); P(sail, x - 2, y - w // 2, x - 2, y - 2, x - w // 3, y - 2)
    P(c, x - w // 2, y, x + w // 2, y, x + w // 2 - w // 6, y + w // 5 + 1, x - w // 2 + w // 6, y + w // 5 + 1)
def say(x0, y0, x1, y1, tx, ty, c='w'): m = (x0 + x1) // 2; k = 1 if tx > m else -1; P(c, m + k * 2, y1 - 2, m + k * 7, y1 - 2, tx, ty); Q(x0, y0, x1, y1, 3, c)    # a speech bubble
def candle(x, y, h, c, w=2): R(x, y - h, x + w, y, c); flame(x + w // 2, y - h - 1, 5)   # standing on y
def cactus(x, y, h, c='G', w=5): k = w // 2; Q(x - k, y - h, x + k, y, k, c); L(c, 3, x - k, y - h // 3, x - w - 1, y - h // 3, x - w - 1, y - h * 2 // 3); L(c, 3, x + k, y - h // 2, x + w + 1, y - h // 2, x + w + 1, y - h * 4 // 5)
def palm(x, y, h, c='g', trunk='n'):
    L(trunk, 3, x, y, x + 1, y - h // 2, x + 3, y - h)
    for dx, dy in ((-11, 1), (-9, -6), (1, -9), (10, -5), (11, 2)): leaf(x + 3, y - h, dx, dy, c)
def snowman(x, y, h, hat='4', scarf='r'):                                  # standing on y
    r = h // 4; C(x, y - r, r, 'w'); q = r * 3 // 4; t = y - 2 * r - q + 2; C(x, t, q, 'w'); R(x - q, t + q - 1, x + q, t + q + 1, scarf); dot_eyes(x, t - 1, q // 2, '4', 1); P('O', x, t + 1, x + q, t + 2, x, t + 3)
    R(x - q, t - q, x + q, t - q + 1, hat); R(x - q // 2, t - q - r // 2 - 1, x + q // 2, t - q, hat); D('4', 1, 1, x, y - r - 2, x, y - r + 1)
def pumpkin(x, y, r, c='O', line='e', face=None, stem='G'):
    R(x - 1, y - r - 2, x + 1, y - r + 2, stem)
    for q in (r, r * 3 // 5, r // 4): E(x - q, y - r + 1, x + q, y + r - 1, line); E(x - q + 1, y - r + 1, x + q - 1, y + r - 1, c)
    if face: k = max(2, r // 3); [P(face, x + s * k * 3 // 2 - k // 2 - 1, y - 1, x + s * k * 3 // 2 + k // 2 + 1, y - 1, x + s * k * 3 // 2, y - k - 1) for s in (-1, 1)]; K(x - r // 2 - 1, y - r // 2 + 1, x + r // 2 + 1, y + r * 2 // 3, 0, 180, face); R(x - 1, y + 1, x + 1, y + 3, c)
def ghost(x, y, w, h, c='w', eye='4'):                                     # the middle of its foot at (x, y)
    k = w // 2; Q(x - k, y - h, x + k, y - 2, k, c); R(x - k, y - h // 2, x + k, y - 3, c); [C(x - k + k // 3 + i * (2 * k // 3), y - 2, k // 3, c) for i in range(3)]; dot_eyes(x, y - h * 2 // 3, k // 2, eye, 2 if w > 9 else 1); w > 9 and E(x - 1, y - h * 2 // 3 + 4, x + 1, y - h * 2 // 3 + 7, eye)
def bush(x, y, w, c): C(x - w // 3, y - w // 5, w // 4, c); C(x + w // 3, y - w // 5, w // 4, c); C(x, y - w // 3, w // 3, c); R(x - w // 2, y - w // 5, x + w // 2, y, c)
def rocket(x, y, h, c='w', fin='r', glass='s', fire=True):                 # its nozzle at (x, y)
    k = h // 5; fire and flame_down(x, y + 1, k * 2)
    P(fin, x - k, y - k * 2, x - k * 2, y, x - k, y); P(fin, x + k, y - k * 2, x + k * 2, y, x + k, y); E(x - k, y - h, x + k, y - k, c); R(x - k, y - h // 2, x + k, y, c); K(x - k, y - h, x + k, y - h + 3 * k, 180, 360, fin); C(x, y - h // 2, max(1, k * 2 // 3), glass)
def flame_down(x, y, h, c='O', core='y'): P(c, x - h // 3, y, x + h // 3, y, x, y + h); P(core, x - h // 6, y, x + h // 6, y, x, y + h // 2)
def ufo(x, y, w, c='1', dome='s', light='y'): K(x - w // 4, y - w // 3, x + w // 4, y + w // 4, 180, 360, dome); E(x - w // 2, y - w // 9, x + w // 2, y + w // 6, c); [R(x + i * w // 4 - 1, y + 1, x + i * w // 4, y + 2, light) for i in (-1, 0, 1)]
def robot(x, y, h, c, eye='y', dark='3', chest='r'):                       # standing, feet at (x, y)
    k = h // 6; R(x - k, y - k - 1, x - k + 2, y, dark); R(x + k - 2, y - k - 1, x + k, y, dark); L(dark, 2, x - 2 * k, y - h // 2 + 1, x - 2 * k - 2, y - k - 1); L(dark, 2, x + 2 * k, y - h // 2 + 1, x + 2 * k + 2, y - k - 1)
    Q(x - 2 * k, y - h // 2 - 1, x + 2 * k, y - k, 2, c); Q(x - 2 * k + 1, y - h + 2, x + 2 * k - 1, y - h // 2 - 2, 2, c); dot_eyes(x, y - h * 3 // 4, k, eye, 2); R(x - k, y - h // 2 - 5 + k // 2, x + k, y - h // 2 - 5 + k // 2, dark); R(x, y - h, x, y - h + 2, dark); R(x - 1, y - h - 1, x + 1, y - h, chest); R(x - 1, y - h // 2 + 2, x + 1, y - h // 2 + 4, chest)
def crown(x, y, w, c='o', gem='r'): k = w // 2; P(c, x - k, y, x - k, y - k, x - k // 2, y - k // 2, x, y - k - 1, x + k // 2, y - k // 2, x + k, y - k, x + k, y); R(x - 1, y - k // 2 + 1, x, y - k // 2 + 2, gem)
def specs(x, y, r, c='4', glass=None):                                     # a pair of glasses, its bridge at (x, y)
    for s in (-1, 1): (glass and C(x + s * (r + 1), y, r, glass)); H(x + s * (r + 1), y, r, c, 1)
    R(x - 1, y, x + 1, y, c)
def cap(x, y, w, c='r', trim='w'): P(c, x - w // 2, y, x + w // 2, y, x + w // 2 + 2, y - w // 2); R(x - w // 2 - 1, y, x + w // 2 + 1, y + 2, trim); C(x + w // 2 + 2, y - w // 2, max(1, w // 7), trim)   # a winter cap
def lamp(x, y, h, c='3', light='y'): R(x, y - h, x + 1, y, c); R(x - 2, y - 1, x + 3, y, c); R(x - 2, y - h - 5, x + 3, y - h, light); R(x - 3, y - h - 6, x + 4, y - h - 6, c)   # a street lamp
def shelf(x0, x1, y, c='n'): R(x0, y, x1, y + 2, c)
def books(x, y, *v):                                                       # upright on y, each: colour and height
    for i in range(0, len(v), 2): R(x, y - v[i + 1], x + 3, y, v[i]); R(x, y - v[i + 1] + 2, x + 3, y - v[i + 1] + 2, 'c'); x += 5
def screen(x0, y0, x1, y1, c='3', glass='s'): Q(x0, y0, x1, y1, 2, c); R(x0 + 2, y0 + 2, x1 - 2, y1 - 2, glass)
def notes(c, *v):                                                          # music in the air
    for x, y in _pts(v): R(x, y - 6, x, y, c); R(x - 2, y - 1, x, y, c); R(x, y - 6, x + 2, y - 5, c)
def drops(c, *v):
    for x, y in _pts(v): R(x, y, x, y + 3, c); R(x - 1, y + 2, x + 1, y + 3, c)
def sparkle(c, *v):
    for x, y in _pts(v): R(x - 2, y, x + 2, y, c); R(x, y - 2, x, y + 2, c)


# ---- the theme's list ----
class Theme:
    def __init__(self, theme, prefix): self.theme, self.prefix, self.items = theme, prefix, []
    def __call__(self, name, bg):
        def add(draw): self.items.append((self.prefix + re.sub(r'[^a-z0-9]+', '-', name.lower().replace("'", '')).strip('-'), name, bg, draw)); return draw
        return add
    def paint(self, item): _set(Image.new('RGBA', (SIZE, SIZE), _c(item[2]))); item[3](); return _b.im

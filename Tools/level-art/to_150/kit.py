"""The drawing kit of the pictures that bring the shelf's 114-level themes to one hundred and fifty (draw_to_150.py).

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
def person(x, y, shirt, legs='B', skin='c', hair='n', h=18, arms=None):    # standing, feet at (x, y); arms: both hands' points
    k = h // 6; t = y - h
    for s in (-1, 1): R(x + s * k // 2 - (s < 0), y - 2 * k - 1, x + s * k // 2 + (s > 0), y, legs)
    for hx, hy in (arms or ((-k - 2, 0), (k + 2, 0))): L(shirt, 2, x, y - 3 * k - 2, x + hx, y - 2 * k + hy - 1); R(x + hx - (hx < 0), y - 2 * k + hy - 1, x + hx + (hx > 0), y - 2 * k + hy, skin)
    Q(x - k, y - 4 * k - 1, x + k, y - 2 * k, 1, shirt); C(x, t + k, k, skin); K(x - k, t - 1, x + k, t + 2 * k - 1, 180, 360, hair)
def frame(c, inner=None, w=2):
    for i in range(w): _b.d.rectangle((i, i, 47 - i, 47 - i), outline=_c(c))
    if inner: _b.d.rectangle((w, w, 47 - w, 47 - w), outline=_c(inner))
def book(x0, y0, x1, y1, c, band=None): R(x0, y0, x1, y1, c); (band and (R(x0, y0 + 2, x1, y0 + 2, band), R(x0, y1 - 2, x1, y1 - 2, band)))


# ---- the theme's list ----
class Theme:
    def __init__(self, theme, prefix): self.theme, self.prefix, self.items = theme, prefix, []
    def __call__(self, name, bg):
        def add(draw): self.items.append((self.prefix + re.sub(r'[^a-z0-9]+', '-', name.lower().replace("'", '')).strip('-'), name, bg, draw)); return draw
        return add
    def paint(self, item): _set(Image.new('RGBA', (SIZE, SIZE), _c(item[2]))); item[3](); return _b.im

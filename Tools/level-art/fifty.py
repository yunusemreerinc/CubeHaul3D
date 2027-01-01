"""What the scripts that bring the small shelf themes to fifty levels share (draw_<theme>_to_50.py): the colours, a whole
little alphabet, heads, people, hands, windows, tables, plants and weather, and the run that checks and saves the pictures.

Everything is drawn from simple shapes only, one pixel per cube, on a 48 x 48 board with no empty cell.
"""
import math, os, sys

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from draw_mothers_day import Pic as Base, CREAM, CORAL, HEART, close_pairs
from draw_birthday import (RED, DRED, PINK, DPINK, LPINK, GOLD, DGOLD, YEL, GRN, DGRN, LGRN, MINT, BRN, DBRN, TAN, SKY, BLUE, NAVY, LBLUE,
                           PURP, DPURP, LPURP, TEAL, GREY, DGREY, LGREY, INK, WHT, ORG)
from draw_animals_more import RUST, OLIVE, waves
from draw_animals_to_200 import leaf, thick, hills, fir

SKIN = '#f2c08d'
FONT = {'A': '.#.#.####.##.#', 'B': '##.#.###.#.###.', 'C': '.###..#..#...##', 'D': '##.#.##.##.###.', 'E': '####..##.#..###', 'F': '####..##.#..#..',
        'G': '.###..#.##.#.##', 'H': '#.##.#####.##.#', 'I': '###.#..#..#.###', 'J': '..#..#..##.#.#.', 'K': '#.##.###.#.##.#', 'L': '#..#..#..#..###',
        'M': '#.#####.##.##.#', 'N': '##.#.##.##.##.#', 'O': '####.##.##.####', 'P': '##.#.###.#..#..', 'Q': '####.##.####..#', 'R': '##.#.###.#.##.#',
        'S': '####..###..####', 'T': '###.#..#..#..#.', 'U': '#.##.##.##.####', 'V': '#.##.##.##.#.#.', 'W': '#.##.##.#####.#', 'X': '#.##.#.#.#.##.#',
        'Y': '#.##.#.#..#..#.', 'Z': '###..#.#.#..###', '0': '####.##.##.####', '1': '.#.##..#..#.###', '2': '###..#####..###', '3': '###..####..####',
        '4': '#.##.####..#..#', '5': '####..###..####', '6': '####..####.####', '7': '###..#..#..#..#', '8': '####.#####.####', '9': '####.####..####',
        '!': '.#..#..#.....#.', '?': '###..#.##....#.', '+': '....#.###.#....', '-': '......###......', '%': '#.#..#.#.#..#.#', '/': '..#..#.#.#..#..',
        ':': '....#.....#....', '.': '.............#.', '#': '#.#####.#####.#', '=': '...###...###...', '>': '#...#...#.#.#..', '<': '..#.#.#...#...#',
        '*': '#.#.#.###.#.#.#', "'": '.#..#..........', '$': '.######.#.####.', '&': '.#.#.#.#.#.#.##'}
FONT['A'] = '.#.#.#####.##.#'
DIAMOND, PLUS = ('..#..', '.###.', '#####', '.###.', '..#..'), ('.#.', '###', '.#.')
STAR5 = ('..#..', '.###.', '#####', '.###.', '#...#')


class Pic(Base):
    def txt(self, x, y, s, c, k=1):                                        # letters 3 x 5, k x k to a '#'
        for ch in s:
            if ch != ' ': self.big(x, y, [FONT[ch][i:i + 3] for i in range(0, 15, 3)], c, k)
            x += 4 * k if ch != ' ' else 2 * k
    def heart(self, x, y, c, k=1): self.big(x, y, HEART, c, k)             # 7k wide, 6k high, from its corner
    def star(self, x, y, c, k=1): self.big(x, y, STAR5, c, k)
    def spark(self, x, y, c): self.art(x - 1, y - 1, PLUS, c)              # its middle at (x, y)
    def sparks(self, pts, *cs):
        for i, (x, y) in enumerate(pts): self.spark(x, y, cs[i % len(cs)])
    def check(self, box, k, a, b):                                         # a chequered field
        x0, y0, x1, y1 = box; self.rect(box, a)
        for j, y in enumerate(range(y0, y1 + 1, k)):
            for x in range(x0 + (j % 2) * k, x1 + 1, 2 * k): self.rect((x, y, min(x + k - 1, x1), min(y + k - 1, y1)), b)
    def stripes(self, box, k, *cs):                                        # upright stripes k wide
        x0, y0, x1, y1 = box
        for i, x in enumerate(range(x0, x1 + 1, k)): self.rect((x, y0, min(x + k - 1, x1), y1), cs[i % len(cs)])
    def bands(self, box, k, *cs):                                          # level stripes k high
        x0, y0, x1, y1 = box
        for i, y in enumerate(range(y0, y1 + 1, k)): self.rect((x0, y, x1, min(y + k - 1, y1)), cs[i % len(cs)])
    def spots(self, pts, c, w=1, h=1):
        for x, y in pts: self.rect((x, y, x + w - 1, y + h - 1), c)
    def tube(self, pts, c, w): thick(self, pts, c, w)


def at(x, y, a, r, e=1): return (x + r * math.cos(math.radians(a)), y + r * e * math.sin(math.radians(a)))   # r from (x, y) towards the angle a
def ring(p, x, y, r, c, w=2): p.arc((x - r, y - r, x + r, y + r), 0, 360, c, w)
def floor(p, y, c, edge=None):
    p.rect((0, y, 47, 47), c)
    if edge: p.rect((0, y, 47, y + 1), edge)
def boards(p, y, c, d, k=9):                                               # a wooden floor
    p.rect((0, y, 47, 47), c)
    for j, yy in enumerate(range(y, 48, 5)):
        p.rect((0, yy, 47, yy), d)
        for x in range(4 + (j % 2) * k, 48, 2 * k): p.rect((x, yy, x, min(yy + 4, 47)), d)
def tiles(p, box, k, c, d):                                                # tiles and their joints
    x0, y0, x1, y1 = box; p.rect(box, c)
    for x in range(x0 + k - 1, x1 + 1, k): p.rect((x, y0, x, y1), d)
    for y in range(y0 + k - 1, y1 + 1, k): p.rect((x0, y, x1, y), d)
def bricks(p, box, c, d, w=8, h=4):
    x0, y0, x1, y1 = box; p.rect(box, c)
    for j, y in enumerate(range(y0 + h - 1, y1 + 1, h)):
        p.rect((x0, y, x1, y), d)
        for x in range(x0 + (w // 2) * (j % 2) + w // 2 - 1, x1 + 1, w): p.rect((x, max(y0, y - h + 1), x, y), d)
def window(p, box, frame, sky, sill=None, cross=True):
    x0, y0, x1, y1 = box; p.rect(box, frame); p.rect((x0 + 2, y0 + 2, x1 - 2, y1 - 2), sky)
    if cross: m = (x0 + x1) // 2; n = (y0 + y1) // 2; p.rect((m, y0, m + 1, y1), frame); p.rect((x0, n, x1, n + 1), frame)
    if sill: p.rect((x0 - 2, y1, x1 + 2, y1 + 2), sill)
def cloud(p, x, y, c, k=1):                                                # its foot's middle at (x, y)
    p.ell((x - 7 * k, y - 4 * k, x - k, y), c); p.ell((x - 4 * k, y - 7 * k, x + 3 * k, y), c); p.ell((x, y - 5 * k, x + 7 * k, y), c); p.rect((x - 4 * k, y - 2 * k, x + 4 * k, y), c)
def sun(p, x, y, r, c, ray=None, n=8, l=4):
    for i in range(n if ray else 0): a = i * 360 / n; p.line([at(x, y, a, r + 2), at(x, y, a, r + 1 + l)], ray, 2)
    p.circle(x, y, r, c)
def tree(p, x, y, h, c, trunk, d=None):                                    # a round tree, its foot at (x, y)
    r = h // 3; p.rect((x - 1, y - h + r, x + 1, y), trunk); p.circle(x, y - h + r, r, c); p.circle(x - r + 1, y - h + r + 3, r - 2, c); p.circle(x + r - 1, y - h + r + 3, r - 2, c)
    if d: p.spots(((x - r + 1, y - h + r), (x + 1, y - h + 3), (x + r - 2, y - h + r + 3)), d, 2, 2)
def plant(p, x, y, pot, c, h=12):                                          # a potted plant, its foot at (x, y)
    for a in (-60, -90, -120, -35, -145): leaf(p, x, y - 6, *[round(v) for v in at(0, 0, a, h)], c)
    p.poly([(x - 4, y - 7), (x + 4, y - 7), (x + 3, y), (x - 3, y)], pot)
def steam(p, xs, y, h, c):                                                 # wavy steam up from the line y
    for x in xs: p.line([(x, y), (x + 2, y - h // 3), (x - 1, y - 2 * h // 3), (x + 1, y - h)], c, 2)
def cup(p, x, y, w, h, c, drink=None, side=1):                             # its foot's middle at (x, y)
    p.arc((x + side * w // 2 - 3, y - h + 1, x + side * w // 2 + 4, y - h // 3 + 1), 0, 360, c, 2)
    p.rrect((x - w // 2, y - h, x + w // 2, y), 2, c); p.rect((x - w // 2, y - h, x + w // 2, y - h + 3), c)
    if drink: p.rect((x - w // 2 + 1, y - h, x + w // 2 - 1, y - h + 1), drink)
def drop(p, x, y, r, c): p.circle(x, y, r, c); p.poly([(x, y - 2 * r - 1), (x - r, y - 1), (x + r, y - 1)], c)
def bottle(p, x, y, w, h, c, cap, label=None):                             # its foot's middle at (x, y)
    p.rrect((x - w // 2, y - h * 2 // 3, x + w // 2, y), 2, c); p.rect((x - w // 4, y - h + 3, x + w // 4, y - h * 2 // 3 + 1), c); p.rect((x - w // 4 - 1, y - h, x + w // 4 + 1, y - h + 3), cap)
    if label: p.rect((x - w // 2, y - h // 2, x + w // 2, y - h // 5), label)
def gift(p, box, c, band):
    x0, y0, x1, y1 = box; m = (x0 + x1) // 2; p.rect(box, c); p.rect((m - 1, y0, m + 1, y1), band); p.rect((x0, y0 + (y1 - y0) // 3, x1, y0 + (y1 - y0) // 3 + 1), band); p.bow(m, y0 - 2, 5, band, band)


def head(p, x, y, r, skin, hair, style='short', mouth=RED, eyes=INK, hat=None):   # its middle at (x, y)
    h = y - max(2, r // 3)                                                 # the hair's lower edge over the face
    if style == 'long':
        for s in (-1, 1): a, b = sorted((x + s * (r + 1), x + s * (r - r // 2))); p.rrect((a, y - r // 2, b, y + r + r // 2), 1, hair)
    if style == 'bun': p.circle(x, y - r - 2, r // 2 + 1, hair)
    if style == 'curly': [p.circle(round(a), round(b), r // 2, hair) for a, b in (at(x, y - 1, d, r) for d in range(150, 400, 30))]
    if style == 'back': p.circle(x, y, r, hair); p.rect((x - r // 2, y + r - 1, x + r // 2, y + r + 1), skin); return
    p.circle(x, y, r, skin)
    if style == 'scarf': p.chord((x - r - 1, y - r - 1, x + r + 1, 2 * h - y + r + 1), 180, 360, hair); p.rect((x - r - 1, h, x - r + r // 4, y + r), hair); p.rect((x + r - r // 4, h, x + r + 1, y + r), hair); p.rect((x - r, y + r - 1, x + r, y + r + 1), hair)
    elif style != 'bald': p.chord((x - r, y - r - 1, x + r, 2 * h - y + r + 1), 180, 360, hair); p.rect((x - r, h, x - r + (r > 5), y + r // 4), hair); p.rect((x + r - (r > 5), h, x + r, y + r // 4), hair)
    if style == 'pony': p.ell((x + r, y - r + 1, x + 2 * r, y + r + 1), hair)
    if style == 'beard': p.chord((x - r, y - r + 2, x + r, y + r + 2), 10, 170, hair)
    f = y
    if r > 3: p.rect((x - r // 2, f, x - r // 2 + (r > 7), f + 1), eyes); p.rect((x + r // 2 - (r > 7), f, x + r // 2, f + 1), eyes)
    else: p.dots(((x - 1, f), (x + 1, f)), eyes)
    if mouth and r > 3: p.rect((x - r // 4, f + r * 2 // 3 + 1, x + r // 4, f + r * 2 // 3 + 1), mouth)
    if hat: p.chord((x - r - 1, y - r - 2, x + r + 1, y + r), 180, 360, hat); p.rect((x - r - 2, y - 2, x + r + 2, y - 1), hat)


def body(p, x, y, r, skin, top, legs, hands=((-2, 3), (2, 3)), shoes=INK, skirt=False, sit=False):
    """A body under a head of radius r whose middle is (x, y); hands: where they are, in r from the shoulders' middle."""
    t = y + r; w = r + r // 3; b = t + 2 * r + 1; a = max(2, r * 2 // 3)
    if not sit:
        if skirt: p.poly([(x - w + 1, b - 1), (x + w - 1, b - 1), (x + w + 2, b + r), (x - w - 2, b + r)], legs); p.rect((x - w + 2, b + r, x - 2, b + 2 * r - 1), skin); p.rect((x + 2, b + r, x + w - 2, b + 2 * r - 1), skin)
        else: p.rect((x - w + 1, b, x - 1, b + 2 * r - 1), legs); p.rect((x + 1, b, x + w - 1, b + 2 * r - 1), legs)
        p.rect((x - w, b + 2 * r - 1, x - 1, b + 2 * r), shoes); p.rect((x + 1, b + 2 * r - 1, x + w, b + 2 * r), shoes)
    p.rect((x - r // 3, t - 1, x + r // 3, t + 1), skin); p.rrect((x - w, t + 1, x + w, b), 2, top)
    for s, (hx, hy) in zip((-1, 1), hands):
        ex, ey = x + hx * r, t + 1 + hy * r / 1.5; p.tube([(x + s * (w - 1), t + 3), (ex, ey)], top, a); k = max(1, a // 2); p.rect((round(ex) - k + (r < 4), round(ey) - k + (r < 4), round(ex) + k, round(ey) + k), skin)


def person(p, x, y, r, skin, hair, top, legs, style='short', hands=((-1.6, 2.6), (1.6, 2.6)), hat=None, **k):
    body(p, x, y, r, skin, top, legs, hands, **k); head(p, x, y, r, skin, hair, style, hat=hat)


def arm(p, x, y, side, skin, sleeve, w=7, cuff=None, l=10):                # from an edge of the board to the fist at (x, y)
    h = w // 2; far = {'l': (-2, y), 'r': (49, y), 't': (x, -2), 'b': (x, 49)}[side]
    p.line([far, (x, y)], skin, w); near = {'l': (x - l, y), 'r': (x + l, y), 't': (x, y - l), 'b': (x, y + l)}[side]
    p.line([far, near], sleeve, w + 2)
    if cuff: dx, dy = near[0] - far[0], near[1] - far[1]; n = math.hypot(dx, dy) or 1; p.line([near, (near[0] - 2 * dx / n, near[1] - 2 * dy / n)], cuff, w + 2)
    p.circle(x, y, h + 1, skin)


def run(names, back, scope, folder, prefix=''):
    """Draws every picture of names over its ground, checks its colours and saves it. prefix: of the ids, not in the functions' names."""
    out = sys.argv[1] if len(sys.argv) > 1 else 'LevelSources/' + folder
    only = sys.argv[2].split(',') if len(sys.argv) > 2 else None
    os.makedirs(out, exist_ok=True); bad = []
    for key in names:
        if only and key not in only: continue
        short = key[len(prefix):]; p = Pic(back[short]); scope[short.replace('-', '_')](p)
        bad += [f'{key}: {a} and {b} are too close' for a, b in close_pairs(p.im)]
        n = len(p.im.getcolors(4096))
        if not 5 <= n <= 14: bad.append(f'{key}: {n} colours')
        p.im.save(os.path.join(out, f'{key}.png'))
    if bad: print('\n'.join(bad)); sys.exit(1)
    print(f'{len(names)} pictures in {out}')

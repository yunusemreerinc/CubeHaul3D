"""Draws the mechanic pack (Task 60, docs/CONTENT_PACK_100.md): sixty levels with rules, twelve at the end of five themes.

Each function draws one original picture from simple shapes (no outside artwork), one pixel per cube, and says where its
rule sits on it. The script writes a draft per level (LevelSources/mechanics/<id>.draft.json: picture, colours, rules; no
tray) and plan.json, the order and what each level is for. The level pack tool then finds a tray for each (`mechanics
tune`), checks them and adds them to the game (`mechanics build`).

A draft that is there already keeps its settings (edges, slots, generation), so drawing again changes only the picture.
The script stops if two colours of a picture are nearer than MIN_DISTANCE (RGB), as the other packs' scripts do.

    python3 Tools/level-art/draw_mechanics.py LevelSources/mechanics

Needs Pillow.
"""
import itertools, json, math, os, sys
from PIL import Image, ImageDraw

MIN_DISTANCE = 40
SKY, PALE, NIGHT, GRASS, DGRN, LGRN = '#bfe3f7', '#cde6c8', '#25305c', '#6cbf4a', '#2e7d4f', '#b4e07a'
INK, WHT, ORA, YEL, RED, PINK = '#17101f', '#ffffff', '#ff8c1a', '#ffd23f', '#e0394a', '#ff9ec4'
BROWN, TAN, GREY, LGREY, BLUE, SEA = '#7a4a21', '#d9a066', '#7f8894', '#aab3c0', '#2f6fe0', '#2a93b8'
CREAM, PURP, LILAC, SAND, RUST, TEAL = '#f6deb0', '#7b4bb3', '#c4a3e8', '#e8c98a', '#b5471b', '#1fa38a'
MILK, OCHRE = '#fff0d2', '#dcb468'  # for CREAM beside SAND and SAND beside CREAM, which are hard to tell apart
LEVELS = []


def rgb(h): return tuple(int(h[i:i + 2], 16) for i in (1, 3, 5))


class Pic:
    def __init__(self, w, h, ground):
        self.w, self.h = w, h
        self.im = Image.new('RGB', (w, h), rgb(ground))
        self.d = ImageDraw.Draw(self.im)
        self.holes, self.rules, self.edges, self.mix = set(), {}, None, 0

    # Shapes
    def rect(self, x0, y0, x1, y1, c): self.d.rectangle((x0, y0, x1, y1), fill=rgb(c))
    def ell(self, x0, y0, x1, y1, c): self.d.ellipse((x0, y0, x1, y1), fill=rgb(c))
    def poly(self, pts, c): self.d.polygon(pts, fill=rgb(c))
    def line(self, pts, c, w=1): self.d.line(pts, fill=rgb(c), width=w)
    def dots(self, pts, c):
        for x, y in pts: self.im.putpixel((x, y), rgb(c))
    def mirror(self):
        """The right half becomes the left half's mirror image."""
        for y in range(self.h):
            for x in range(self.w // 2): self.im.putpixel((self.w - 1 - x, y), self.im.getpixel((x, y)))
    def rows(self, x, y, rows, colours):
        for j, row in enumerate(rows):
            for i, ch in enumerate(row):
                if ch != '.': self.im.putpixel((x + i, y + j), rgb(colours[ch]))
    def hole(self, x0, y0, x1, y1): self.holes |= {(x, y) for x in range(x0, x1 + 1) for y in range(y0, y1 + 1)}

    # Places
    def of(self, c, box=None):
        x0, y0, x1, y1 = box or (0, 0, self.w - 1, self.h - 1)
        return [(x, y) for y in range(y0, y1 + 1) for x in range(x0, x1 + 1) if self.im.getpixel((x, y)) == rgb(c) and (x, y) not in self.holes]
    @staticmethod
    def box(x0, y0, x1, y1): return [(x, y) for y in range(y0, y1 + 1) for x in range(x0, x1 + 1)]

    # Rules
    def on(self, name): return self.rules.setdefault(name, {})
    def mystery(self, cells, reveal='exposed'): self.on('mystery').setdefault('cubes', []).extend((c, reveal) for c in cells)
    def ice(self, cells, layers=1): self.on('ice').setdefault('cubes', []).extend((c, layers) for c in cells)
    def under(self, cells, colour): self.on('stacked').setdefault('cubes', []).extend((c, colour) for c in cells)
    def key(self, x, y, name): self.on('keys').setdefault('cubes', []).append(((x, y), name))
    def lock(self, cells, name): self.on('keys').setdefault('locks', []).extend((c, name) for c in cells)
    def road(self, x, y, side, collect=None, key=None): self.on('roads').setdefault('openings', []).append(((x, y), side, collect, key))
    def cargo(self, n): self.on('bigTrucks')['cargoCapacity'] = n
    def tactics(self, budget, **actions): self.on('challenge').update(budget=budget, actions={k.replace('_', '-'): v for k, v in actions.items()})
    def crates(self, pairs): self.on('multiColor'); self.mix = pairs


def level(theme, id, name, w, h, ground, goal, role='single', games=None):
    """games: the random games the file's win rate and label are from, where the usual 24 gave the wrong label."""
    def add(draw):
        LEVELS.append(dict(theme=theme, id=id, name=name, w=w, h=h, ground=ground, goal=goal, role=role, games=games, draw=draw))
        return draw
    return add


# ---- Animals: mystery cubes, then multi-color crates --------------------------------------------------------------

@level('animals', 'mystery-ladybug', 'Spotted Ladybug', 16, 16, LGRN, 1.0, 'intro')
def _(p):
    p.ell(2, 3, 13, 14, RED); p.ell(5, 1, 10, 5, INK); p.line([(7, 5), (7, 14)], INK, 2)
    for x, y in ((4, 7), (10, 7), (4, 11), (10, 11)): p.rect(x, y, x + 1, y + 1, INK)
    p.dots([(6, 3), (9, 3)], WHT)
    p.mystery(p.box(4, 7, 5, 8) + p.box(10, 7, 11, 8) + p.box(4, 11, 5, 12) + p.box(10, 11, 11, 12))


@level('animals', 'mystery-night-owl', 'Owl on a Night Watch', 18, 18, NIGHT, .95)
def _(p):
    p.ell(3, 2, 14, 16, BROWN); p.poly([(3, 1), (3, 6), (7, 3)], BROWN); p.poly([(14, 1), (14, 6), (10, 3)], BROWN)
    p.ell(4, 4, 8, 8, YEL); p.ell(9, 4, 13, 8, YEL); p.rect(6, 6, 6, 6, INK); p.rect(11, 6, 11, 6, INK)
    p.poly([(8, 8), (9, 8), (9, 10)], ORA); p.ell(6, 10, 11, 15, TAN); p.rect(0, 16, 17, 17, RUST)
    p.dots([(1, 3), (16, 9), (1, 12)], YEL)
    p.mystery(p.of(YEL, (4, 4, 13, 8)) + p.of(INK))


@level('animals', 'crates-bumble-bee', 'Bumblebee in Stripes', 18, 16, SKY, .95, 'intro')
def _(p):
    p.ell(4, 1, 9, 7, WHT); p.ell(8, 1, 13, 7, WHT); p.ell(2, 5, 15, 13, YEL)
    for x in (6, 10): p.rect(x, 5, x + 1, 13, INK)
    p.rect(2, 7, 4, 11, INK); p.dots([(3, 8)], WHT); p.rect(15, 9, 16, 9, INK)
    p.rect(0, 14, 17, 15, GRASS); p.dots([(2, 13), (14, 14)], PINK)
    p.crates(2)


@level('animals', 'crates-reef-clownfish', 'Clownfish at the Reef', 20, 16, SEA, .88)
def _(p):
    p.poly([(14, 8), (18, 3), (18, 12)], ORA); p.ell(2, 3, 15, 12, ORA)
    p.rect(6, 3, 7, 12, WHT); p.rect(11, 4, 12, 11, WHT); p.dots([(4, 6)], INK); p.line([(8, 2), (12, 2)], ORA)
    p.rect(0, 14, 19, 15, SAND); p.line([(17, 13), (17, 11)], PINK, 2); p.line([(1, 13), (1, 10)], PINK, 2); p.dots([(2, 2), (3, 1)], WHT)
    p.crates(3)


@level('animals', 'mystery-pond-turtle', 'Turtle with a Secret Shell', 20, 16, SKY, .8)
def _(p):
    p.rect(0, 13, 19, 15, SAND); p.ell(14, 6, 19, 11, LGRN); p.dots([(17, 8)], INK)
    p.rect(4, 11, 6, 13, LGRN); p.rect(11, 11, 13, 13, LGRN); p.ell(2, 3, 15, 15, DGRN); p.rect(2, 12, 15, 12, LGRN)
    p.rect(2, 13, 3, 15, SAND); p.rect(7, 13, 10, 15, SAND); p.rect(14, 13, 15, 15, SAND); p.rect(0, 14, 19, 15, SAND)
    for x, y in ((5, 6), (8, 5), (11, 6), (6, 9), (10, 9)): p.rect(x, y, x + 1, y + 1, ORA)
    p.mystery(p.of(ORA) + p.of(DGRN, (7, 6, 10, 9)))


@level('animals', 'crates-zebra-portrait', 'Zebra in Black and White', 20, 18, GRASS, .75)
def _(p):
    p.poly([(4, 1), (6, 0), (8, 5), (4, 6)], WHT); p.ell(4, 2, 15, 14, WHT); p.ell(6, 9, 13, 17, GREY)
    for y in (4, 7, 10): p.line([(3, y), (7, y + 1)], INK)
    p.rect(9, 0, 10, 6, INK); p.dots([(6, 6), (7, 14), (5, 2)], INK); p.dots([(6, 3)], PINK); p.mirror()
    p.crates(4)


@level('animals', 'mystery-nesting-hen', 'Hen Hiding Her Eggs', 20, 18, SKY, .68)
def _(p):
    p.ell(3, 4, 15, 14, WHT); p.ell(11, 1, 17, 7, WHT); p.poly([(1, 3), (5, 6), (3, 10)], WHT)
    p.rect(12, 0, 15, 1, RED); p.poly([(17, 4), (19, 4), (17, 5)], ORA); p.dots([(15, 3)], INK); p.rect(16, 6, 17, 7, RED)
    p.rect(0, 15, 19, 17, GRASS); p.poly([(1, 11), (18, 11), (15, 17), (4, 17)], BROWN); p.line([(2, 13), (17, 13)], TAN)
    for x in (5, 9, 13): p.ell(x, 9, x + 2, 12, CREAM)
    p.mystery(p.of(CREAM), 'neighborCollected')


@level('animals', 'crates-parrot-feathers', 'Parrot of Many Feathers', 18, 22, PALE, .6, games=960)
def _(p):
    p.rect(0, 15, 17, 16, BROWN); p.ell(4, 1, 12, 9, RED); p.ell(4, 5, 13, 17, RED); p.poly([(8, 8), (13, 9), (12, 18), (9, 18)], BLUE)
    p.poly([(8, 8), (12, 8), (11, 12), (8, 12)], YEL); p.poly([(8, 17), (12, 17), (13, 21), (10, 21)], BLUE); p.line([(9, 17), (9, 21)], GRASS, 2)
    p.ell(4, 3, 7, 7, WHT); p.dots([(6, 4)], INK); p.poly([(1, 5), (4, 4), (4, 8), (2, 8)], INK); p.rect(6, 15, 7, 16, GREY); p.rect(0, 19, 5, 21, GRASS); p.rect(14, 19, 17, 21, GRASS)
    p.crates(5)


@level('animals', 'mystery-lantern-moth', 'Moth by the Lantern', 22, 18, NIGHT, .55)
def _(p):
    p.poly([(10, 6), (2, 1), (0, 7), (4, 11), (10, 10)], TAN); p.poly([(10, 10), (4, 11), (3, 16), (8, 16), (10, 13)], LILAC)
    p.ell(3, 3, 7, 7, CREAM); p.rect(5, 5, 5, 5, RED); p.rect(4, 4, 6, 6, RED); p.ell(5, 11, 8, 14, RED)
    p.rect(10, 4, 10, 15, BROWN); p.line([(9, 1), (10, 4)], BROWN); p.dots([(1, 14), (7, 0)], YEL); p.mirror()
    p.mystery(p.of(RED) + p.of(CREAM)); p.mystery(p.of(BROWN, (10, 6, 11, 13)), 'neighborCollected')


@level('animals', 'crates-tiger-gaze', 'Tiger Gaze', 22, 20, DGRN, .48, games=960)
def _(p):
    p.ell(2, 1, 7, 6, ORA); p.ell(3, 2, 6, 5, PINK); p.ell(2, 2, 19, 18, ORA); p.ell(6, 11, 15, 18, WHT); p.ell(4, 7, 8, 10, WHT)
    p.rect(6, 8, 7, 9, INK); p.rect(9, 11, 10, 12, PINK); p.line([(10, 13), (10, 15)], INK); p.line([(8, 15), (10, 15)], INK)
    for y in (6, 11, 14): p.line([(2, y), (4, y)], INK)
    p.line([(10, 2), (10, 5)], INK); p.line([(7, 3), (8, 5)], INK); p.mirror()
    p.crates(6)


@level('animals', 'mystery-hedgehog-burrow', 'Hedgehog in Its Burrow', 24, 18, BROWN, .4, games=10000)
def _(p):
    p.rect(0, 0, 23, 3, GRASS); p.ell(2, 4, 21, 19, SAND); p.ell(4, 6, 17, 17, INK); p.rect(2, 16, 21, 17, TAN)
    for x, y in ((6, 8), (9, 7), (12, 7), (7, 11), (10, 10), (13, 10), (8, 14), (11, 13)): p.line([(x, y), (x + 1, y + 1)], GREY)
    p.ell(13, 10, 19, 16, MILK); p.poly([(18, 12), (21, 14), (18, 15)], MILK); p.dots([(20, 14), (16, 12)], RED); p.dots([(3, 1), (18, 2)], RED)
    p.mystery(p.of(GREY) + p.of(INK, (8, 9, 13, 14))); p.mystery(p.of(MILK, (14, 11, 16, 13)), 'neighborCollected')


@level('animals', 'mystery-peacock-fan', 'Grand Peacock Fan', 28, 24, PALE, .33, 'final')
def _(p):
    p.ell(1, 1, 26, 26, TEAL); p.ell(4, 4, 23, 26, DGRN)
    for a in (180, 205, 230, 255, 285, 310, 335, 360):
        x, y = 13.5 + 10.3 * math.cos(math.radians(a)), 13.5 + 10.3 * math.sin(math.radians(a))
        x, y = round(x - .5), round(y - .5); p.rect(x - 1, y - 1, x + 2, y + 2, YEL); p.rect(x, y, x + 1, y + 1, PURP)
    p.ell(9, 13, 18, 25, BLUE); p.ell(10, 7, 17, 14, BLUE); p.dots([(12, 10), (15, 10)], WHT); p.rect(13, 12, 14, 13, ORA)
    p.line([(11, 5), (12, 7)], BLUE); p.rect(13, 4, 14, 7, BLUE); p.line([(16, 5), (15, 7)], BLUE); p.rect(0, 22, 27, 23, GRASS)
    p.mystery(p.of(PURP)); p.mystery(p.of(YEL), 'neighborCollected'); p.mystery(p.box(12, 16, 15, 20))


# ---- Nature: ice, then stacked cubes ------------------------------------------------------------------------------

@level('nature', 'ice-lost-feather', 'Feather Caught in Ice', 16, 16, WHT, 1.0, 'intro')
def _(p):
    p.rect(2, 2, 13, 13, SKY); p.poly([(12, 3), (12, 7), (7, 12), (4, 12), (4, 9), (8, 4)], BLUE); p.poly([(12, 3), (12, 5), (8, 9), (6, 8), (9, 4)], TEAL)
    p.line([(3, 13), (11, 4)], INK); p.rect(2, 14, 13, 15, LGREY)
    p.ice([(4, 6), (10, 11), (6, 4), (12, 9)], 1)


@level('nature', 'ice-winter-reeds', 'Reeds in a Frozen Pond', 18, 18, NIGHT, .95)
def _(p):
    p.ell(11, 1, 15, 5, CREAM); p.rect(0, 12, 17, 17, SEA); p.rect(0, 11, 4, 12, WHT); p.rect(13, 11, 17, 12, WHT)
    for x, y in ((3, 5), (6, 3), (9, 6), (14, 8)): p.rect(x, y, x, 14, GRASS); p.rect(x, y, x + 1, y + 3, RUST)
    p.line([(6, 12), (8, 9)], GRASS); p.dots([(1, 2), (9, 1), (17, 8), (12, 8)], WHT); p.line([(5, 15), (11, 15)], WHT); p.line([(10, 13), (13, 13)], WHT)
    p.ice(p.of(WHT, (5, 13, 13, 15)), 1); p.ice([(6, 14), (9, 14)], 2)


@level('nature', 'layers-river-pebbles', 'River Pebble Tower', 16, 16, PALE, .95, 'intro')
def _(p):
    p.rect(0, 13, 15, 15, SEA); p.ell(2, 10, 13, 14, GREY); p.ell(3, 7, 12, 10, TAN); p.ell(4, 4, 11, 7, LGREY); p.ell(6, 1, 9, 4, RUST)
    p.under([(6, 12), (9, 12), (6, 8), (9, 8)], RUST)


@level('nature', 'layers-rolling-hills', 'Rolling Hills in Layers', 20, 16, SKY, .88)
def _(p):
    p.ell(13, 1, 17, 5, YEL); p.ell(-4, 5, 11, 20, LILAC); p.ell(7, 6, 25, 24, TEAL); p.ell(-6, 9, 13, 26, GRASS); p.ell(8, 11, 28, 26, LGRN)
    p.dots([(3, 13), (6, 11), (15, 14)], RED)
    p.under(p.box(2, 11, 4, 12), YEL); p.under(p.box(14, 9, 16, 9), LILAC)


@level('nature', 'ice-snowed-cabin', 'Snowed-In Cabin', 20, 18, NIGHT, .8)
def _(p):
    p.rect(0, 14, 19, 17, WHT); p.rect(4, 7, 15, 14, BROWN); p.poly([(2, 8), (9, 2), (10, 2), (17, 8)], WHT); p.poly([(5, 8), (9, 4), (10, 4), (14, 8)], RUST); p.rect(13, 1, 14, 4, GREY)
    p.rect(5, 9, 7, 11, YEL); p.rect(12, 9, 14, 11, YEL); p.rect(9, 10, 10, 14, TAN); p.dots([(1, 2), (5, 1), (17, 4), (2, 10), (18, 11)], WHT); p.poly([(0, 14), (3, 11), (5, 14)], WHT); p.poly([(14, 14), (17, 12), (19, 14)], WHT)
    p.ice(p.of(YEL), 1); p.ice([(6, 10), (13, 10)], 2); p.ice(p.of(TAN), 1)


@level('nature', 'layers-autumn-pile', 'Autumn Leaf Pile', 20, 16, SKY, .75)
def _(p):
    p.rect(0, 12, 19, 15, DGRN); p.rect(2, 0, 4, 12, BROWN); p.line([(4, 3), (8, 0)], BROWN)
    p.poly([(7, 13), (9, 8), (13, 5), (17, 9), (19, 13)], ORA)
    for x, y, c in ((10, 9, RED), (13, 7, YEL), (15, 10, RED), (11, 12, YEL), (17, 12, YEL), (8, 11, RED), (13, 11, RED)): p.rect(x, y, x + 1, y + 1, c)
    p.dots([(7, 3), (10, 2), (6, 7), (15, 2)], ORA); p.dots([(12, 4), (0, 4), (17, 5)], RED)
    p.under(p.of(ORA, (9, 8, 16, 12)), BROWN)


@level('nature', 'ice-fishing-hole', 'Fish Under the Ice Hole', 20, 20, BLUE, .68)
def _(p):
    p.rect(0, 0, 19, 3, SKY); p.rect(0, 4, 19, 8, WHT); p.rect(7, 4, 12, 8, TEAL); p.rect(1, 2, 3, 4, RUST); p.line([(3, 2), (9, 0)], BROWN); p.line([(9, 0), (9, 12)], INK)
    p.ell(9, 11, 17, 16, ORA); p.poly([(16, 13), (19, 10), (19, 17)], ORA); p.dots([(11, 13)], INK); p.line([(13, 12), (13, 15)], YEL); p.rect(0, 18, 19, 19, SAND); p.dots([(3, 11), (5, 14), (2, 15)], SKY); p.line([(3, 17), (3, 14)], GRASS)
    p.ice(p.of(TEAL), 1); p.ice(p.of(WHT, (4, 6, 6, 8)) + p.of(WHT, (13, 6, 15, 8)), 1); p.ice(p.of(ORA, (12, 12, 15, 15)), 2)


@level('nature', 'layers-beaver-dam', 'Beaver Dam, Stick on Stick', 22, 18, SKY, .6)
def _(p):
    p.rect(0, 0, 21, 3, DGRN); p.rect(0, 9, 21, 17, SEA); p.poly([(1, 13), (6, 7), (15, 7), (20, 13)], BROWN)
    for x in (4, 8, 12, 16): p.line([(x - 2, 12), (x + 1, 8)], TAN)
    p.ell(8, 3, 14, 8, RUST); p.dots([(9, 3), (13, 3), (10, 5), (12, 5)], INK); p.rect(11, 7, 11, 7, WHT); p.rect(0, 16, 21, 17, SAND); p.dots([(3, 15), (17, 14), (10, 15)], WHT)
    p.under(p.of(BROWN, (3, 9, 18, 12)), TAN)


@level('nature', 'ice-aurora-lake', 'Aurora Over a Frozen Lake', 24, 18, NIGHT, .55)
def _(p):
    p.line([(0, 5), (6, 2), (12, 5), (18, 2), (23, 4)], TEAL, 3); p.line([(0, 7), (6, 4), (12, 7), (18, 4), (23, 6)], LGRN)
    p.poly([(0, 11), (5, 6), (9, 11)], PURP); p.poly([(12, 11), (18, 7), (23, 11)], PURP); p.rect(0, 11, 23, 17, SKY); p.dots([(2, 1), (10, 1), (15, 0), (21, 0)], WHT)
    p.poly([(5, 13), (11, 12), (17, 14), (10, 16)], WHT); p.rect(0, 16, 3, 17, WHT); p.rect(20, 15, 23, 17, WHT)
    p.ice(p.of(WHT, (5, 12, 17, 16)), 1); p.ice(p.of(SKY, (8, 11, 16, 12)), 2)


@level('nature', 'layers-coral-shelf', 'Coral Shelf', 22, 18, BLUE, .48, games=10000)
def _(p):
    p.poly([(0, 11), (6, 9), (13, 12), (21, 10), (21, 17), (0, 17)], SAND)
    p.line([(4, 11), (4, 5)], RED, 2); p.line([(4, 8), (1, 6)], RED, 2); p.line([(5, 7), (7, 5)], RED, 2)
    p.ell(9, 7, 15, 13, PINK); p.line([(10, 10), (14, 10)], PURP); p.line([(12, 8), (12, 12)], PURP); p.line([(18, 12), (18, 5)], ORA, 2); p.line([(18, 7), (20, 5)], ORA)
    p.poly([(11, 3), (14, 1), (14, 5)], YEL); p.dots([(15, 3), (1, 2), (19, 2)], WHT); p.rect(15, 2, 16, 4, YEL)
    p.under(p.of(PINK, (10, 8, 14, 12)), SAND); p.under(p.box(3, 13, 7, 14), RED)


@level('nature', 'ice-snow-crystal', 'Giant Snow Crystal', 23, 23, BLUE, .4)
def _(p):
    for a in range(0, 180, 45):
        x, y = 10 * math.cos(math.radians(a)), 10 * math.sin(math.radians(a)); p.line([(round(11 - x), round(11 - y)), (round(11 + x), round(11 + y))], WHT)
    for dx, dy in ((0, 1), (0, -1), (1, 0), (-1, 0)):
        for s in (-1, 1):
            x, y = 11 + 7 * dx, 11 + 7 * dy; p.line([(x, y), (x + 2 * dx + 2 * s * dy, y + 2 * dy + 2 * s * dx)], TEAL)
    p.poly([(11, 6), (16, 11), (11, 16), (6, 11)], SKY); p.poly([(11, 8), (14, 11), (11, 14), (8, 11)], LILAC); p.rect(10, 10, 12, 12, WHT)
    for x, y in ((3, 7), (19, 7), (3, 15), (19, 15), (7, 3), (15, 3), (7, 19), (15, 19)): p.dots([(x, y)], TEAL)
    p.ice(p.of(SKY), 1); p.ice(p.of(LILAC), 2); p.ice(p.box(10, 10, 12, 12), 1); p.ice([(11, 11)], 3)


@level('nature', 'layers-volcano-heart', 'Volcano Down to Its Heart', 28, 24, NIGHT, .33, 'final')
def _(p):
    p.poly([(2, 21), (10, 7), (17, 7), (25, 21)], BROWN); p.poly([(5, 21), (11, 10), (16, 10), (22, 21)], RUST); p.poly([(11, 7), (16, 7), (15, 14), (18, 21), (9, 21), (12, 14)], ORA)
    p.poly([(12, 11), (15, 11), (15, 21), (12, 21)], YEL); p.ell(8, 0, 14, 5, GREY); p.ell(12, 1, 20, 6, GREY); p.rect(12, 5, 15, 7, RED)
    p.dots([(9, 6), (18, 5), (20, 8), (7, 9)], RED); p.rect(0, 21, 27, 23, DGRN); p.dots([(2, 3), (24, 2), (25, 9), (3, 11)], WHT)
    p.under(p.of(RUST, (8, 14, 19, 19)), YEL); p.under(p.of(GREY, (11, 2, 17, 4)), RED)


# ---- Cars: keys and gates, road openings, then both together ------------------------------------------------------

def car(p, x, y, w, body, glass=SKY, wheel=INK):
    """A side-on car w wide, its wheels' lowest row at y."""
    m = x + w // 2
    p.rect(x, y - 4, x + w - 1, y - 1, body); p.poly([(x + 2, y - 5), (x + 3, y - 7), (x + w - 4, y - 7), (x + w - 3, y - 5)], body)
    p.rect(x + 4, y - 6, m - 1, y - 5, glass); p.rect(m + 1, y - 6, max(m + 1, x + w - 5), y - 5, glass)
    for wx in (x + 2, x + w - 4): p.rect(wx, y - 1, wx + 1, y, wheel)


@level('cars', 'keys-little-garage', 'Little Locked Garage', 18, 16, SKY, .95, 'intro')
def _(p):
    p.poly([(0, 5), (8, 0), (9, 0), (17, 5)], RED); p.rect(1, 5, 16, 15, CREAM); p.rect(3, 6, 14, 14, GREY); car(p, 3, 13, 12, BLUE, WHT); p.rect(0, 14, 17, 15, GREY)
    p.dots([(8, 3), (9, 3)], YEL); p.rect(15, 11, 16, 12, YEL)
    p.edges = 'sides'; p.key(15, 14, 'gold'); p.lock([(6, 13), (9, 13), (12, 13)], 'gold')


@level('cars', 'roads-toll-booth', 'Toll Booth Opens', 18, 16, LGREY, .95, 'intro')
def _(p):
    p.rect(0, 0, 17, 3, SKY); p.rect(1, 3, 6, 12, YEL); p.rect(2, 5, 5, 8, SEA); p.rect(0, 2, 7, 3, RED)
    for x in range(7, 17, 4): p.rect(x, 7, x + 1, 8, RED); p.rect(x + 2, 7, min(17, x + 3), 8, WHT)
    p.rect(0, 13, 17, 15, INK); p.rect(3, 14, 5, 14, YEL); p.rect(9, 14, 11, 14, YEL); p.rect(15, 14, 16, 14, YEL)
    p.edges = 'bottom'; p.road(0, 6, 'left', collect=(4, 14)); p.road(17, 7, 'right', collect=(10, 14))


@level('cars', 'keys-patrol-car', 'Patrol Car Keys', 22, 14, PALE, .9, games=960)
def _(p):
    car(p, 1, 11, 20, BLUE, WHT); p.rect(1, 9, 20, 9, WHT); p.rect(9, 3, 10, 3, RED); p.rect(11, 3, 12, 3, SEA); p.dots([(20, 8), (1, 8)], YEL); p.rect(0, 12, 21, 13, GREY); p.dots([(3, 12), (10, 12), (17, 12)], YEL)
    p.edges = 'bottom'; p.key(10, 12, 'gold'); p.lock([(7, 8), (10, 8), (13, 8), (10, 9)], 'gold')


@level('cars', 'roads-tunnel-van', 'Van Out of the Tunnel', 22, 16, GRASS, .85)
def _(p):
    p.rect(0, 0, 21, 2, SKY); p.ell(1, 2, 20, 22, GREY); p.ell(3, 4, 18, 22, INK); p.rect(5, 6, 16, 13, ORA); p.rect(6, 7, 15, 9, SKY); p.rect(10, 7, 11, 9, ORA)
    p.rect(6, 11, 7, 11, YEL); p.rect(14, 11, 15, 11, YEL); p.rect(9, 12, 12, 12, WHT); p.rect(0, 14, 21, 15, LGREY); p.rect(6, 14, 7, 14, INK); p.rect(14, 14, 15, 14, INK)
    p.edges = 'bottom'; p.road(0, 5, 'left', collect=(6, 11)); p.road(21, 5, 'right', collect=(15, 11)); p.road(10, 0, 'top', collect=(10, 12))


@level('cars', 'keys-tow-yard', 'Tow Yard Gate', 22, 18, SAND, .78)
def _(p):
    p.rect(0, 0, 21, 2, SKY); p.rect(0, 3, 21, 3, GREY); car(p, 1, 11, 11, RED, WHT); car(p, 11, 11, 10, TEAL, WHT); p.rect(0, 12, 21, 12, GREY)
    p.hole(9, 12, 12, 12); p.hole(9, 13, 12, 13); p.rect(0, 14, 21, 17, INK); p.dots([(2, 15), (6, 15), (15, 15), (19, 15)], YEL)
    p.edges = 'bottom'; p.key(6, 15, 'gold'); p.key(19, 15, 'silver'); p.lock(p.box(9, 12, 12, 12), 'gold'); p.lock([(3, 9), (7, 9), (13, 9), (17, 9)], 'silver')


@level('cars', 'roads-river-bridge', 'Bus on the River Bridge', 22, 18, SKY, .7)
def _(p):
    p.rect(3, 2, 18, 9, YEL); p.rect(4, 3, 17, 5, SEA)
    for x in (7, 11, 14): p.rect(x, 3, x, 5, YEL)
    p.rect(3, 7, 18, 7, RED); p.rect(5, 9, 6, 10, INK); p.rect(15, 9, 16, 10, INK); p.rect(0, 11, 21, 12, GREY); p.rect(0, 13, 21, 17, BLUE)
    for x in (3, 10, 17): p.rect(x, 13, x + 1, 17, GREY)
    p.dots([(1, 15), (6, 14), (13, 16), (20, 14)], WHT)
    p.edges = 'bottom'; p.road(0, 11, 'left', collect=(3, 13)); p.road(21, 11, 'right', collect=(18, 13)); p.road(4, 0, 'top', collect=(5, 9))


@level('cars', 'keys-money-truck', 'Money Truck, Triple Locked', 24, 16, LGRN, .62)
def _(p):
    p.rect(1, 2, 16, 11, GREY); p.rect(17, 5, 22, 11, INK); p.rect(18, 6, 21, 8, SKY); p.rect(1, 9, 22, 9, YEL); p.rect(6, 4, 11, 8, DGRN); p.rect(8, 5, 9, 7, WHT)
    p.rect(4, 11, 6, 12, INK); p.rect(17, 11, 19, 12, INK); p.rect(0, 13, 23, 15, LGREY); p.dots([(3, 14), (11, 14), (20, 14)], RED)
    p.edges = 'bottom'; p.key(3, 14, 'gold'); p.key(20, 14, 'silver'); p.key(18, 9, 'copper')
    p.lock([(4, 9), (8, 9), (12, 9)], 'gold'); p.lock([(17, 9), (22, 9)], 'silver'); p.lock([(7, 6), (10, 6), (8, 4)], 'copper')


@level('cars', 'roads-ferry-deck', 'Ferry Deck Loading', 24, 20, SEA, .55)
def _(p):
    p.rect(0, 0, 23, 3, SKY); p.poly([(1, 12), (22, 12), (19, 17), (4, 17)], RED); p.rect(3, 9, 20, 12, WHT); p.rect(13, 4, 19, 9, WHT); p.rect(14, 5, 18, 6, INK); p.rect(15, 1, 17, 4, ORA)
    p.rect(3, 6, 6, 8, YEL); p.rect(8, 6, 11, 8, PURP); p.dots([(3, 9), (6, 9), (8, 9), (11, 9)], INK)
    for x in (6, 10, 14): p.rect(x, 14, x + 1, 15, YEL)
    p.dots([(2, 18), (8, 19), (15, 18), (21, 19)], WHT)
    p.edges = 'bottom'; p.road(0, 8, 'left', collect=(6, 14)); p.road(23, 8, 'right', collect=(14, 14)); p.road(9, 0, 'top', collect=(8, 9))


@level('cars', 'crossing-parking-barrier', 'Parking Barrier', 24, 18, GREY, .55, 'combination')
def _(p):
    p.rect(0, 0, 23, 1, DGRN); p.rect(7, 2, 7, 9, WHT); p.rect(16, 2, 16, 9, WHT); p.rect(1, 3, 5, 8, RED); p.rect(2, 4, 4, 5, SKY); p.rect(9, 3, 14, 8, YEL); p.rect(10, 4, 13, 5, SKY); p.rect(18, 3, 22, 8, TEAL); p.rect(19, 4, 21, 5, SKY)
    for x in range(0, 24, 4): p.rect(x, 11, x + 1, 11, RED); p.rect(x + 2, 11, x + 3, 11, WHT)
    p.rect(0, 14, 23, 17, INK); p.dots([(4, 15), (12, 15), (19, 15)], YEL)
    p.edges = 'bottom'; p.key(4, 15, 'gold'); p.lock([(3, 7), (11, 7), (12, 7), (20, 7)], 'gold'); p.road(0, 6, 'left', key='gold'); p.road(23, 6, 'right', collect=(19, 15))


@level('cars', 'crossing-drawbridge-taxi', 'Taxi at the Drawbridge', 24, 20, SKY, .48, 'combination')
def _(p):
    p.rect(1, 1, 4, 12, RUST); p.rect(19, 1, 22, 12, RUST); p.rect(1, 0, 1, 0, RUST); p.rect(4, 0, 4, 0, RUST); p.rect(19, 0, 19, 0, RUST); p.rect(22, 0, 22, 0, RUST); p.dots([(2, 4), (21, 4)], INK)
    p.line([(4, 2), (10, 10)], GREY); p.line([(19, 2), (13, 10)], GREY); car(p, 5, 11, 14, YEL, WHT); p.rect(10, 3, 13, 3, INK); p.rect(0, 12, 23, 13, BROWN)
    p.rect(0, 14, 23, 19, BLUE); p.rect(4, 15, 6, 15, WHT); p.rect(15, 17, 18, 17, WHT); p.dots([(10, 18), (11, 18)], ORA)
    p.hole(11, 14, 12, 15)
    p.edges = 'bottom'; p.key(10, 18, 'gold'); p.key(5, 15, 'silver'); p.lock([(11, 14), (12, 14)], 'gold'); p.lock([(9, 8), (14, 8), (11, 9)], 'silver'); p.road(0, 8, 'left', key='silver'); p.road(23, 8, 'right', collect=(16, 17))


@level('cars', 'crossing-pit-stop', 'Pit Stop', 26, 18, LGREY, .4, 'combination', games=960)
def _(p):
    for x in range(26):
        for y in range(2):
            if (x + y) % 2: p.dots([(x, y)], INK)
    p.poly([(2, 10), (8, 7), (17, 7), (24, 10), (24, 12), (2, 12)], RED); p.rect(10, 5, 14, 7, WHT); p.rect(11, 5, 13, 6, INK); p.rect(1, 6, 3, 8, RED); p.rect(9, 9, 13, 11, WHT); p.dots([(11, 10)], BLUE)
    for x in (4, 18): p.rect(x, 10, x + 3, 13, INK); p.rect(x + 1, 11, x + 2, 12, YEL)
    p.rect(0, 14, 25, 17, GREY); p.rect(2, 15, 5, 16, ORA); p.rect(20, 15, 23, 16, BLUE); p.dots([(12, 15), (13, 15)], YEL)
    p.edges = 'bottom'; p.key(12, 15, 'gold'); p.key(3, 15, 'silver'); p.lock([(5, 11), (19, 11), (6, 12), (20, 12)], 'gold'); p.lock([(10, 10), (12, 10)], 'silver')
    p.road(0, 9, 'left', key='gold'); p.road(25, 9, 'right', key='silver'); p.road(12, 0, 'top', collect=(11, 10))


@level('cars', 'crossing-grand-garage', 'Grand Garage', 30, 24, SKY, .33, 'final')
def _(p):
    p.rect(1, 3, 28, 21, RUST); p.rect(0, 2, 29, 3, INK); p.rect(9, 0, 20, 2, YEL)
    for y in (5, 13):
        for x in (3, 16): p.rect(x, y, x + 10, y + 6, CREAM)
    car(p, 3, 11, 11, RED, WHT); car(p, 16, 11, 11, BLUE, WHT); car(p, 3, 19, 11, TEAL, WHT); car(p, 16, 19, 11, ORA, WHT); p.rect(0, 20, 29, 23, GREY)
    p.dots([(4, 21), (5, 21), (14, 22), (15, 22), (24, 21), (25, 21)], YEL)
    p.edges = 'bottom'; p.key(4, 21, 'gold'); p.key(25, 21, 'silver'); p.key(8, 16, 'copper')
    p.lock([(6, 9), (10, 9)], 'gold'); p.lock([(19, 9), (23, 9), (21, 17)], 'silver'); p.lock([(12, 1), (17, 1)], 'copper')
    p.road(0, 8, 'left', key='gold'); p.road(29, 8, 'right', key='silver'); p.road(14, 0, 'top', key='copper'); p.road(0, 16, 'left', collect=(14, 22))


# ---- Letters: big trucks, then the tactic budget ------------------------------------------------------------------

GLYPHS = {
    'a': ['..####.', '......#', '..#####', '.#....#', '.#....#', '..####.#'],
    'b': ['#......', '#......', '#.###..', '##...#.', '#....#.', '##...#.', '#.###..'],
    'c': ['..####.', '.#....#', '.#.....', '.#.....', '.#....#', '..####.'],
    'd': ['.....#', '.....#', '..###.#', '.#...##', '.#....#', '.#...##', '..###.#'],
    'e': ['..####.', '.#....#', '.######', '.#.....', '.#....#', '..####.'],
    'f': ['..###', '.#...', '.#...', '####.', '.#...', '.#...', '.#...'],
    'g': ['.###.#', '#...##', '#....#', '#...##', '.###.#', '.....#', '.####.'],
    'h': ['#.....', '#.....', '#.###.', '##...#', '#....#', '#....#', '#....#'],
    'i': ['.##.', '....', '###.', '..#.', '..#.', '..#.', '#####'],
    'j': ['...##', '.....', '..###', '....#', '....#', '#...#', '.###.'],
    'k': ['#.....', '#...#.', '#..#..', '###...', '#..#..', '#...#.', '#....#'],
}


def glyph(p, ch, x, y, s, face, shade):
    """A letter of s x s dots, its lower shadow (when it has one) first."""
    cells = [(i, j) for j, row in enumerate(GLYPHS[ch]) for i, c in enumerate(row) if c == '#']
    for i, j in cells if shade else (): p.rect(x + i * s + 1, y + j * s + 1, x + i * s + s, y + j * s + s, shade)
    for i, j in cells: p.rect(x + i * s, y + j * s, x + i * s + s - 1, y + j * s + s - 1, face)


@level('letters', 'small-a', 'Small a', 20, 18, CREAM, 1.0, 'intro')
def _(p):
    p.rect(0, 15, 19, 17, TAN); glyph(p, 'a', 1, 2, 2, RED, INK); p.cargo(2)


@level('letters', 'small-b', 'Small b', 18, 20, SKY, .95)
def _(p):
    for y in range(0, 20, 4): p.rect(0, y, 17, y, WHT)
    glyph(p, 'b', 2, 3, 2, BLUE, INK); p.cargo(2)


@level('letters', 'small-c', 'Small c', 20, 18, PALE, .95, 'intro')
def _(p):
    for x in range(1, 20, 4): p.dots([(x, y) for y in range(1 + x % 8 // 4 * 2, 18, 4)], PINK)
    glyph(p, 'c', 2, 2, 2, ORA, BROWN); p.rect(0, 16, 19, 17, PINK); p.tactics(6, hint=1, undo=1, add_slot=2)


@level('letters', 'small-d', 'Small d', 20, 20, LILAC, .88)
def _(p):
    p.rect(0, 0, 19, 1, PURP); p.rect(0, 18, 19, 19, PURP); glyph(p, 'd', 2, 2, 2, YEL, INK); p.cargo(2)


@level('letters', 'small-e', 'Small e', 20, 18, LGRN, .8)
def _(p):
    p.rect(0, 0, 1, 17, DGRN); p.rect(18, 0, 19, 17, DGRN); glyph(p, 'e', 2, 2, 2, WHT, INK); p.rect(2, 16, 17, 17, YEL); p.tactics(5, hint=1, undo=1, shuffle=2)


@level('letters', 'small-f', 'Small f', 18, 22, OCHRE, .75)
def _(p):
    for i in range(-22, 18, 6): p.line([(i, 21), (i + 21, 0)], CREAM, 2)
    glyph(p, 'f', 3, 3, 2, TEAL, INK); p.rect(0, 19, 17, 21, RUST); p.cargo(3)


@level('letters', 'small-g', 'Small g', 18, 22, SKY, .68)
def _(p):
    p.ell(1, 1, 16, 16, WHT); glyph(p, 'g', 2, 3, 2, PURP, INK); p.rect(0, 19, 17, 21, GRASS); p.tactics(4, hint=1, undo=1, shuffle=2, add_slot=3)


@level('letters', 'small-h', 'Small h', 20, 22, NIGHT, .6)
def _(p):
    p.dots([(1, 2), (17, 3), (10, 1), (18, 10), (1, 14), (15, 6)], WHT); glyph(p, 'h', 3, 3, 2, YEL, RUST); p.rect(0, 19, 19, 21, PURP); p.cargo(3)


@level('letters', 'small-i', 'Small i', 18, 22, PINK, .55)
def _(p):
    p.poly([(0, 0), (17, 0), (0, 21)], CREAM); glyph(p, 'i', 3, 3, 2, RED, INK); p.rect(0, 19, 17, 21, TEAL); p.tactics(4, hint=1, undo=2, shuffle=2)


@level('letters', 'small-j', 'Small j', 20, 22, SEA, .48)
def _(p):
    for y in (4, 10, 16): p.line([(0, y), (5, y - 2), (10, y), (15, y - 2), (19, y)], SKY)
    glyph(p, 'j', 4, 3, 2, ORA, INK); p.rect(0, 19, 19, 21, SAND); p.cargo(4)


@level('letters', 'small-k', 'Small k', 20, 22, CREAM, .4, games=10000)
def _(p):
    for x in range(0, 20, 5): p.rect(x, 0, x, 18, OCHRE)
    glyph(p, 'k', 4, 2, 2, GRASS, INK); p.rect(0, 18, 19, 21, BLUE); p.dots([(2, 20), (8, 20), (14, 20)], WHT); p.tactics(3, hint=1, undo=2, shuffle=3)


@level('letters', 'small-abc', 'a b c on the Shelf', 30, 22, PALE, .33, 'final')
def _(p):
    p.rect(0, 0, 29, 1, LILAC)
    for x, c in ((1, RED), (11, BLUE), (21, ORA)): p.rect(x, 7, x + 8, 17, c); p.rect(x + 8, 8, x + 8, 17, INK); p.rect(x, 17, x + 8, 17, INK)
    for ch, x, y in (('a', 1, 10), ('b', 12, 9), ('c', 21, 10)): glyph(p, ch, x, y, 1, WHT, None)
    p.ell(12, 1, 18, 7, YEL); p.dots([(14, 3), (16, 3)], INK); p.rect(0, 18, 29, 19, BROWN); p.rect(0, 20, 29, 21, TAN)
    p.tactics(3, hint=1, undo=2, shuffle=3, add_slot=3)


# ---- Fruits: every rule once more, then keys and roads together ----------------------------------------------------

@level('fruits', 'mystery-gumball-jar', 'Jar of Fruit Gumballs', 18, 20, LILAC, 1.0)
def _(p):
    p.rect(4, 1, 13, 3, RED); p.ell(2, 3, 15, 16, SKY); p.rect(3, 15, 14, 18, RED); p.rect(0, 19, 17, 19, BROWN); p.rect(8, 16, 9, 17, YEL)
    for x, y, c in ((4, 8, YEL), (7, 7, GRASS), (10, 8, ORA), (12, 10, PURP), (5, 11, ORA), (8, 10, PURP), (10, 12, GRASS), (7, 13, YEL)): p.rect(x, y, x + 1, y + 1, c)
    p.mystery(p.of(YEL, (3, 6, 14, 14)) + p.of(GRASS) + p.of(ORA) + p.of(PURP))


@level('fruits', 'ice-berry-bowl', 'Berries on Ice', 20, 16, CREAM, .92)
def _(p):
    for x, y, c in ((3, 3, RED), (8, 1, PURP), (13, 3, RED), (6, 5, BLUE), (11, 5, BLUE)): p.ell(x, y, x + 4, y + 4, c); p.dots([(x + 1, y + 1)], WHT)
    p.poly([(1, 9), (18, 9), (14, 14), (5, 14)], SEA); p.rect(1, 9, 18, 9, WHT); p.rect(0, 14, 19, 15, TAN)
    p.ice(p.of(BLUE, (6, 5, 15, 8)), 1); p.ice(p.of(PURP, (9, 3, 11, 5)), 2)


@level('fruits', 'layers-melon-slice', 'Melon Slice in Layers', 22, 16, SKY, .88)
def _(p):
    p.ell(1, -10, 20, 14, DGRN); p.ell(2, -10, 19, 12, LGRN); p.ell(4, -10, 17, 10, ORA); p.rect(0, 0, 21, 1, SKY); p.dots([(8, 3), (13, 3), (10, 6), (7, 6), (14, 6)], CREAM); p.rect(0, 15, 21, 15, TAN); p.rect(1, 2, 20, 2, WHT)
    p.under(p.box(8, 4, 13, 5), RED)


@level('fruits', 'crates-fruit-skewer', 'Rainbow Fruit Skewer', 16, 24, PALE, .8)
def _(p):
    p.rect(7, 0, 8, 23, BROWN)
    for y, c, s in ((2, RED, INK), (7, ORA, YEL), (12, GRASS, DGRN), (17, PURP, LILAC)): p.ell(3, y, 12, y + 4, c); p.rect(6, y + 1, 7, y + 2, s)
    p.dots([(1, 5), (14, 10), (1, 15), (14, 20)], PINK); p.crates(6)


@level('fruits', 'keys-orchard-gate', 'Orchard Behind the Gate', 24, 18, SKY, .72)
def _(p):
    p.rect(0, 11, 23, 17, GRASS)
    for x, c in ((1, RED), (9, ORA), (17, YEL)):
        p.rect(x + 2, 7, x + 3, 11, BROWN); p.ell(x, 1, x + 5, 8, DGRN); p.dots([(x + 1, 4), (x + 3, 2), (x + 4, 5), (x + 2, 6)], c)
    p.rect(0, 13, 23, 13, WHT); p.hole(10, 13, 13, 13); p.dots([(4, 15), (19, 15), (8, 16)], PINK)
    p.edges = 'bottom'; p.key(4, 15, 'gold'); p.key(19, 15, 'silver'); p.lock(p.box(10, 13, 13, 13), 'gold'); p.lock([(3, 6), (11, 6), (19, 6)], 'silver')


@level('fruits', 'roads-juice-stand', 'Juice Stand Rush', 24, 20, LGRN, .65, games=10000)
def _(p):
    for x in range(0, 24, 4): p.rect(x, 0, x + 1, 4, RED); p.rect(x + 2, 0, x + 3, 4, WHT)
    p.rect(2, 5, 2, 12, BROWN); p.rect(21, 5, 21, 12, BROWN); p.rect(4, 7, 7, 12, ORA); p.rect(10, 7, 13, 12, YEL); p.rect(16, 7, 19, 12, PURP)
    for x in (4, 10, 16): p.rect(x, 6, x + 3, 6, SKY); p.rect(x + 2, 5, x + 2, 6, INK)
    p.rect(0, 13, 23, 18, TAN); p.ell(9, 13, 14, 18, ORA); p.ell(10, 14, 13, 17, YEL); p.rect(0, 19, 23, 19, BROWN)
    p.edges = 'bottom'; p.road(0, 9, 'left', collect=(3, 17)); p.road(23, 9, 'right', collect=(20, 17)); p.road(12, 0, 'top', collect=(11, 15))


@level('fruits', 'mystery-fruit-vending', 'Fruit Vending Machine', 24, 22, NIGHT, .58)
def _(p):
    p.rect(1, 2, 20, 19, RED); p.rect(2, 0, 19, 3, YEL); p.rect(3, 6, 18, 12, WHT); p.rect(8, 6, 8, 12, GREY); p.rect(13, 6, 13, 12, GREY); p.rect(4, 15, 13, 17, INK); p.rect(16, 14, 17, 15, YEL); p.rect(16, 17, 17, 17, GREY)
    for x, c in ((4, PURP), (9, ORA), (14, GRASS)): p.ell(x, 8, x + 3, 11, c); p.dots([(x + 2, 7)], DGRN)
    p.rect(0, 20, 23, 21, BROWN)
    p.mystery(p.box(3, 6, 7, 12)); p.mystery(p.box(9, 6, 12, 12), 'neighborCollected'); p.mystery(p.box(14, 6, 18, 12))


@level('fruits', 'ice-kiwi-pops', 'Kiwi Ice Pops', 22, 20, PINK, .52)
def _(p):
    for x in (2, 12):
        p.rect(x, 3, x + 7, 13, GRASS); p.rect(x + 1, 2, x + 6, 2, GRASS); p.ell(x + 1, 4, x + 6, 11, LGRN); p.rect(x + 3, 6, x + 4, 9, WHT); p.dots([(x + 2, 6), (x + 5, 6), (x + 2, 9), (x + 5, 9), (x + 3, 5), (x + 4, 10)], INK); p.rect(x + 3, 14, x + 4, 17, SAND)
    p.rect(0, 18, 21, 19, SEA)
    p.ice(p.of(LGRN) + p.of(WHT), 1); p.ice(p.of(INK), 2)


@level('fruits', 'layers-fruit-tart', 'Fruit Tart, Two Deep', 24, 18, SKY, .46, games=10000)
def _(p):
    p.poly([(1, 8), (22, 8), (19, 16), (4, 16)], TAN)
    for x in (5, 9, 13, 17): p.line([(x, 9), (x, 15)], BROWN)
    p.rect(1, 6, 22, 8, CREAM)
    for x, c in ((2, RED), (7, GRASS), (12, RED), (17, PURP)): p.ell(x, 2, x + 4, 6, c); p.dots([(x + 1, 3)], WHT)
    p.rect(0, 17, 23, 17, WHT)
    p.under(p.of(CREAM), YEL); p.under(p.of(RED, (3, 4, 15, 5)), CREAM)


@level('fruits', 'crates-picnic-basket', 'Picnic Fruit Basket', 24, 22, GRASS, .4)
def _(p):
    p.ell(4, 0, 19, 18, BROWN); p.ell(6, 2, 17, 18, GRASS); p.ell(3, 6, 9, 12, RED); p.ell(9, 5, 14, 11, YEL); p.ell(14, 6, 20, 12, PURP); p.ell(7, 8, 12, 12, ORA); p.dots([(6, 6), (11, 5), (17, 6)], DGRN)
    p.poly([(2, 11), (21, 11), (18, 19), (5, 19)], TAN)
    for y in (13, 16): p.line([(3, y), (20, y)], BROWN)
    for x in (7, 11, 15): p.line([(x, 12), (x, 19)], BROWN)
    p.rect(0, 20, 23, 21, WHT); p.rect(4, 20, 7, 21, RED); p.rect(12, 20, 15, 21, RED); p.rect(20, 20, 23, 21, RED); p.crates(7)


@level('fruits', 'crossing-cellar-crates', 'Crates in the Fruit Cellar', 26, 20, GREY, .4, 'combination')
def _(p):
    p.rect(0, 0, 25, 1, BROWN); p.rect(0, 16, 25, 19, INK)
    for x, c in ((2, RED), (10, ORA), (18, GRASS)):
        p.rect(x, 9, x + 5, 15, TAN); p.rect(x, 12, x + 5, 12, BROWN); p.rect(x, 7, x + 5, 8, c); p.rect(x + 1, 6, x + 4, 6, c)
    p.rect(11, 2, 14, 4, YEL); p.dots([(4, 17), (20, 17), (13, 18)], YEL)
    p.edges = 'bottom'; p.key(4, 17, 'gold'); p.key(20, 17, 'silver'); p.lock([(4, 7), (12, 7), (13, 7)], 'gold'); p.lock([(20, 7), (21, 7), (12, 3)], 'silver')
    p.road(0, 7, 'left', key='gold'); p.road(25, 7, 'right', key='silver'); p.road(12, 0, 'top', collect=(13, 12))


@level('fruits', 'crossing-harvest-market', 'Harvest Market Day', 30, 24, SKY, .33, 'final')
def _(p):
    for k, x in enumerate((0, 10, 20)):
        a = (RED, BLUE, PURP)[k]
        p.rect(x, 2, x + 9, 6, a); p.rect(x + 2, 2, x + 3, 6, WHT); p.rect(x + 6, 2, x + 7, 6, WHT)
        p.rect(x, 7, x, 17, BROWN); p.rect(x + 9, 7, x + 9, 17, BROWN); p.rect(x + 1, 12, x + 8, 17, TAN)
        f = (ORA, YEL, GRASS)[k]; p.rect(x + 1, 11, x + 8, 12, f); p.rect(x + 2, 9, x + 7, 10, f); p.rect(x + 4, 8, x + 5, 8, f); p.rect(x + 3, 14, x + 6, 15, CREAM)
    p.rect(0, 18, 29, 23, GREY); p.dots([(4, 20), (5, 20), (14, 21), (15, 21), (24, 20), (25, 20)], RED)
    p.edges = 'bottom'; p.key(4, 20, 'gold'); p.key(25, 20, 'silver'); p.key(14, 14, 'copper')
    p.lock([(4, 10), (5, 10), (14, 11)], 'gold'); p.lock([(24, 10), (25, 10), (15, 11)], 'silver'); p.lock([(4, 4), (14, 4), (24, 4)], 'copper')
    p.road(0, 9, 'left', key='gold'); p.road(29, 9, 'right', key='silver'); p.road(15, 0, 'top', key='copper'); p.road(29, 16, 'right', collect=(15, 21))


# ---- Writing --------------------------------------------------------------------------------------------------------

ORDER = ['mystery', 'ice', 'keys', 'multiColor', 'stacked', 'roads', 'bigTrucks', 'challenge']


def build(l, old):
    p = Pic(l['w'], l['h'], l['ground'])
    l['draw'](p)
    w, n = p.w, p.w * p.h
    seen, cells = [], []
    for i in range(n):
        x, y = i % w, i // w
        if (x, y) in p.holes: cells.append(-1); continue
        c = '#%02x%02x%02x' % p.im.getpixel((x, y))
        if c not in seen: seen.append(c)
        cells.append(seen.index(c))
    for _, c in p.rules.get('stacked', {}).get('cubes', []):
        if c not in seen: seen.append(c)
    for a, b in itertools.combinations(seen, 2):
        if math.dist(rgb(a), rgb(b)) < MIN_DISTANCE: sys.exit(f"{l['id']}: {a} and {b} are too close")
    at = lambda c: c[1] * w + c[0]
    rules = {'mechanics': [m for m in ORDER if m in p.rules]}
    for m in rules['mechanics']:
        r = p.rules[m]
        if m == 'mystery': rules[m] = {'cubes': [{'cell': at(c), 'reveal': v} for c, v in sorted(dict(r['cubes']).items(), key=lambda e: at(e[0]))]}
        elif m == 'ice': rules[m] = {'cubes': [{'cell': at(c), 'layers': v} for c, v in sorted(dict(r['cubes']).items(), key=lambda e: at(e[0]))]}
        elif m == 'stacked': rules[m] = {'cubes': [{'cell': at(c), 'color': seen.index(v)} for c, v in sorted(dict(r['cubes']).items(), key=lambda e: at(e[0]))]}
        elif m == 'keys': rules[m] = {'cubes': [{'cell': at(c), 'key': k} for c, k in r['cubes']], 'locks': [{'cell': at(c), 'key': k} for c, k in r['locks']]}
        elif m == 'roads': rules[m] = {'openings': [dict(cell=at(c), side=s, **({'collect': at(o)} if o else {'key': k})) for c, s, o, k in r['openings']]}
        elif m != 'multiColor': rules[m] = r
    level = {'$schema': '../../../../LevelFormat/level-definition.v2.schema.json', 'schemaVersion': 2, 'levelId': l['id'], 'themeId': l['theme'], 'name': l['name'],
             'picture': {'width': w, 'height': p.h, 'palette': seen, 'cells': cells},
             'edges': p.edges or old.get('edges', 'all'), 'slotCount': old.get('slotCount', 5), 'rules': rules,
             'generation': old.get('generation', {'seed': 1, 'shuffle': 0.2, 'targetWinRate': l['goal'], 'columns': 4})}
    return level, p.mix


def main(folder):
    os.makedirs(folder, exist_ok=True)
    plan = []
    for l in LEVELS:
        path = os.path.join(folder, l['id'] + '.draft.json')
        old = json.load(open(path)) if os.path.exists(path) else {}
        level, mix = build(l, old)
        text = json.dumps(level, ensure_ascii=False, indent=2)
        rows = [', '.join('%2d' % c for c in level['picture']['cells'][r * l['w']:(r + 1) * l['w']]) for r in range(l['h'])]
        head, rest = text.split('"cells": [', 1)
        text = head + '"cells": [\n      ' + ',\n      '.join(rows) + '\n    ]' + rest.split(']', 1)[1]
        assert json.loads(text) == level
        open(path, 'w').write(text + '\n')
        e = dict(levelId=l['id'], themeId=l['theme'], role=l['role'], mechanics=level['rules']['mechanics'], goal=l['goal'])
        if mix: e['mixedCrates'] = mix
        if l['games']: e['randomGames'] = l['games']
        plan.append(e)
    body = ',\n'.join('    ' + json.dumps(e) for e in plan)
    open(os.path.join(folder, 'plan.json'), 'w').write('{\n  "format": "cubehaul.mechanic-plan",\n  "schemaVersion": 1,\n  "levels": [\n' + body + '\n  ]\n}\n')
    for f in os.listdir(folder):
        if f.endswith('.draft.json') and f[:-11] not in {l['id'] for l in LEVELS}: sys.exit('not in the plan: ' + f)
    print(len(LEVELS), 'levels')


if __name__ == '__main__':
    main(sys.argv[1] if len(sys.argv) > 1 else 'LevelSources/mechanics')

"""Draws the Animals theme's added levels (LevelSources/animals), one pixel per cube.

Sixteen animals, each on a 44 x 36 board under a pale sky: puffin, toucan, red panda, meerkat, axolotl, narwhal,
platypus, armadillo, chameleon, hummingbird, woodpecker, lemur, guinea pig, corgi, squirrel and pelican. The theme's
first eight (Fish, Chick, Frog, Turtle, Rubber Duck, Penguin, Cat and Fox: cube-hunt's and the starter pack's) are
unchanged; the theme places every animal by its measured difficulty. None of them is a level of another theme (the
emojis' and the Zoo's animals). Drawn from simple shapes only (no outside artwork).

Colours too close together merge into one when a picture is made into a level, so the script stops if any two colours
of a picture are nearer than MIN_DISTANCE (RGB).

    python3 Tools/level-art/draw_animals.py LevelSources/animals

Needs Pillow.
"""
import itertools, math, os, sys
from PIL import Image, ImageDraw

W, H = 44, 36
MIN_DISTANCE = 40
SKY, GRASS = '#cdeefd', '#6cbf4a'
INK, WHT, ORA, YEL, RED, PINK = '#2b2340', '#ffffff', '#ff8c1a', '#ffd23f', '#e8424f', '#ff9ec4'
BROWN, TAN, GREY, DGRN, BLUE, SEA = '#7a4a21', '#d9a066', '#8a929c', '#2e7d4f', '#2f6fe0', '#3a8fd6'
RUST, HPINK, CREAM, LGRN = '#c4501f', '#e0457b', '#f6deb0', '#a6e05a'
ORDER = ['puffin', 'toucan', 'red-panda', 'meerkat', 'axolotl', 'narwhal', 'platypus', 'armadillo', 'chameleon',
         'hummingbird', 'woodpecker', 'lemur', 'guinea-pig', 'corgi', 'squirrel', 'pelican']
NAMES = {s: ' '.join(w.capitalize() for w in s.split('-')) for s in ORDER}


def rgb(h): return tuple(int(h[i:i + 2], 16) for i in (1, 3, 5)) + (255,)


class Pic:
    def __init__(self, ground=GRASS, top=31):
        self.im = Image.new('RGBA', (W, H), rgb(SKY))
        self.d = ImageDraw.Draw(self.im)
        if ground: self.rect((0, top, W - 1, H - 1), ground)
    def ell(self, box, c): self.d.ellipse(box, fill=rgb(c))
    def rect(self, box, c): self.d.rectangle(box, fill=rgb(c))
    def poly(self, pts, c): self.d.polygon(pts, fill=rgb(c))
    def line(self, pts, c, w=1): self.d.line(pts, fill=rgb(c), width=w)
    def arc(self, box, a, b, c, w=1): self.d.arc(box, a, b, fill=rgb(c), width=w)
    def chord(self, box, a, b, c): self.d.chord(box, a, b, fill=rgb(c))
    def dot(self, x, y, c): self.d.point((x, y), fill=rgb(c))
    def circle(self, x, y, r, c): self.ell((x - r, y - r, x + r, y + r), c)


def puffin(p):
    p.rect((0, 26, 20, 35), GREY); p.rect((0, 31, 20, 35), GRASS)        # a grassy cliff top
    p.ell((16, 10, 32, 30), INK)                                         # the body
    p.ell((20, 15, 30, 29), WHT)                                         # the belly
    p.circle(24, 9, 6, INK); p.ell((20, 5, 28, 13), WHT)                 # the head and white face
    p.dot(25, 8, INK)
    p.poly([(28, 7), (35, 10), (28, 13)], ORA); p.line([(29, 8), (29, 12)], YEL)  # the striped beak
    p.poly([(31, 10), (35, 10), (31, 12)], RED)
    p.rect((20, 30, 23, 31), ORA); p.rect((26, 30, 29, 31), ORA)         # orange feet


def toucan(p):
    p.line([(0, 26), (43, 22)], BROWN, 3)                                # a branch
    for (x, y) in ((4, 20), (38, 17), (40, 26)): p.ell((x - 4, y - 2, x + 4, y + 2), DGRN)  # leaves
    p.ell((10, 8, 22, 28), INK)                                          # the body
    p.poly([(12, 26), (8, 34), (15, 27)], INK)                           # the tail
    p.ell((14, 9, 21, 16), YEL)                                          # the yellow throat
    p.circle(17, 9, 1, BLUE); p.dot(17, 9, INK)                          # a blue eye ring
    p.poly([(20, 7), (38, 9), (34, 13), (20, 13)], ORA)                  # the huge beak
    p.poly([(34, 9), (38, 9), (35, 12)], INK)
    p.rect((14, 24, 17, 25), RED)                                        # red under the tail


def red_panda(p):
    p.ell((24, 14, 41, 24), RUST)                                        # the bushy tail
    for x in (28, 33, 38): p.rect((x, 14, x + 1, 24), TAN)               # its pale rings
    p.ell((10, 14, 30, 30), RUST)                                        # the body
    p.rect((12, 26, 15, 30), INK); p.rect((24, 26, 27, 30), INK)         # dark legs
    p.circle(13, 11, 8, RUST)                                            # the head
    p.poly([(6, 6), (7, 1), (10, 4)], RUST); p.poly([(16, 4), (19, 1), (20, 6)], RUST)  # ears
    p.dot(8, 3, WHT); p.dot(18, 3, WHT)
    p.ell((8, 8, 12, 12), WHT); p.ell((14, 8, 18, 12), WHT)              # white face marks
    p.ell((9, 12, 17, 17), WHT); p.dot(10, 10, INK); p.dot(16, 10, INK)
    p.rect((12, 13, 14, 14), INK)                                        # the nose


def meerkat(p):
    p.ell((24, 26, 43, 36), BROWN); p.ell((30, 28, 37, 33), INK)         # a burrow
    p.ell((10, 10, 22, 32), TAN)                                         # standing up tall
    p.ell((12, 15, 20, 30), CREAM)                                       # the pale belly
    p.circle(16, 7, 5, TAN); p.poly([(18, 6), (24, 8), (18, 10)], TAN)   # the head and snout
    p.ell((14, 5, 18, 9), BROWN); p.dot(16, 7, INK)                      # dark eye patches
    p.dot(24, 8, INK)
    p.line([(13, 16), (11, 22)], TAN, 2); p.line([(19, 16), (21, 22)], TAN, 2)  # front paws
    p.line([(11, 30), (6, 33)], BROWN, 2)                                # the tail
    p.circle(38, 6, 3, YEL)                                              # desert sun


def axolotl(p):
    p.ell((2, 18, 42, 35), SEA)                                          # a pond
    p.ell((8, 20, 30, 30), PINK)                                         # the body
    p.poly([(28, 23), (40, 22), (36, 27), (28, 27)], PINK)               # the tail
    p.circle(11, 19, 6, PINK)                                            # the wide head
    for (x0, y0, x1, y1) in ((6, 16, 2, 12), (7, 19, 2, 19), (6, 22, 2, 25), (16, 16, 20, 12), (16, 22, 20, 25)):
        p.line([(x0, y0), (x1, y1)], HPINK, 2)                           # the frilly gills
    p.dot(9, 18, INK); p.dot(13, 18, INK); p.line([(10, 21), (12, 21)], HPINK)
    p.rect((12, 29, 13, 32), PINK); p.rect((24, 29, 25, 32), PINK)        # little legs


def narwhal(p):
    p.rect((0, 12, W - 1, H - 1), SEA)                                   # the sea
    for x in range(0, W, 7): p.line([(x, 12), (x + 3, 13)], WHT)
    p.ell((14, 16, 40, 30), GREY)                                        # the body
    p.ell((18, 22, 38, 30), '#c7d3dc')                                   # its pale belly
    p.poly([(38, 22), (43, 16), (43, 28)], GREY)                         # the tail flukes
    for (x, y) in ((20, 18), (25, 19), (30, 18), (34, 20), (28, 21)): p.dot(x, y, INK)  # spots
    p.line([(16, 20), (1, 9)], CREAM, 2)                                 # the long tusk
    for k in range(3, 14, 3): p.dot(16 - k, 20 - round(k * 11 / 15), TAN)
    p.dot(19, 22, INK)


def platypus(p):
    p.rect((0, 26, 43, 30), SEA)                                         # a river
    p.ell((8, 14, 32, 28), BROWN)                                        # the body
    p.ell((28, 18, 42, 26), '#3e2414')                                   # the flat tail
    for x in (32, 35, 38): p.line([(x, 19), (x, 25)], BROWN)
    p.circle(12, 19, 5, BROWN)                                           # the head
    p.poly([(9, 18), (2, 18), (1, 22), (9, 22)], GREY)                   # the duck bill
    p.dot(12, 17, INK)
    p.rect((12, 26, 15, 28), BROWN); p.rect((24, 26, 27, 28), BROWN)     # webbed feet
    p.rect((11, 28, 16, 29), INK); p.rect((23, 28, 28, 29), INK)


def armadillo(p):
    p.chord((8, 10, 34, 42), 180, 360, GREY)                             # the domed shell
    for x in (14, 18, 22, 26, 30): p.line([(x, 12), (x, 26)], '#5d636b')  # its bands
    p.rect((8, 24, 34, 26), '#5d636b')
    p.poly([(8, 20), (1, 25), (8, 26)], GREY)                            # the pointed head
    p.poly([(7, 19), (5, 14), (9, 18)], PINK)                            # an ear
    p.dot(5, 22, INK)
    p.poly([(34, 22), (43, 28), (34, 26)], GREY)                         # the tail
    p.rect((12, 26, 14, 30), GREY); p.rect((28, 26, 30, 30), GREY)        # legs


def chameleon(p):
    p.line([(0, 28), (43, 24)], BROWN, 3)                                # a branch
    for (x, y) in ((40, 20), (3, 23)): p.ell((x - 3, y - 2, x + 3, y + 2), DGRN)
    p.ell((10, 10, 30, 25), GRASS)                                       # the body
    p.poly([(10, 12), (20, 6), (30, 12)], GRASS)                         # the crest
    p.line([(10, 18), (30, 18)], YEL)                                    # a stripe
    p.circle(8, 15, 5, GRASS); p.circle(7, 14, 2, YEL); p.dot(7, 14, INK)  # the head and its turret eye
    p.arc((26, 14, 38, 26), 270, 180, GRASS, 2)                          # the curled tail
    p.line([(14, 24), (12, 27)], GRASS, 2); p.line([(25, 24), (27, 26)], GRASS, 2)  # gripping feet
    p.line([(3, 17), (0, 18)], PINK)                                     # the tongue


def hummingbird(p):
    p.line([(36, 35), (36, 16)], DGRN, 2)                                # a flower
    p.ell((32, 18, 40, 24), DGRN)
    p.poly([(31, 10), (41, 10), (39, 18), (33, 18)], HPINK); p.poly([(34, 10), (36, 4), (38, 10)], PINK)
    p.ell((8, 14, 22, 22), GRASS)                                        # the body
    p.circle(22, 14, 4, GRASS); p.ell((19, 15, 24, 19), RED)             # the head and red throat
    p.dot(23, 13, INK)
    p.line([(26, 14), (33, 13)], INK)                                    # the long beak
    p.poly([(14, 15), (8, 3), (18, 13)], '#8fc9e8')                      # whirring wings
    p.poly([(12, 16), (2, 8), (14, 14)], '#8fc9e8')
    p.poly([(8, 18), (1, 23), (9, 20)], DGRN)                            # the tail


def woodpecker(p):
    p.rect((26, 0, 37, 35), BROWN)                                       # a tree trunk
    for y in (5, 14, 23): p.line([(28, y), (30, y + 3)], '#3e2414')
    p.circle(32, 18, 2, INK)                                             # a hole
    p.ell((12, 10, 26, 30), INK)                                         # the body
    p.ell((14, 15, 22, 28), WHT)                                         # its white front
    p.circle(20, 8, 5, INK); p.ell((16, 6, 22, 11), WHT); p.dot(20, 8, INK)  # the head
    p.ell((15, 2, 23, 6), RED)                                           # the red cap
    p.poly([(24, 7), (30, 8), (24, 10)], GREY)                           # the beak
    p.poly([(14, 28), (10, 35), (17, 30)], INK)                          # stiff tail feathers


def lemur(p):
    for k in range(9):                                                   # the ringed tail
        p.rect((30, 2 + 3 * k, 34, 4 + 3 * k), INK if k % 2 else WHT)
    p.ell((14, 14, 32, 31), GREY)                                        # the body
    p.ell((17, 18, 28, 30), '#b8c0c8')
    p.circle(16, 10, 7, GREY)                                            # the head
    p.ell((11, 6, 21, 15), WHT)                                          # the white face
    p.ell((12, 8, 15, 11), INK); p.ell((17, 8, 20, 11), INK)             # dark eye patches
    p.dot(13, 9, ORA); p.dot(18, 9, ORA)                                 # amber eyes
    p.poly([(14, 13), (16, 16), (18, 13)], INK)                          # the snout
    p.poly([(9, 5), (11, 1), (13, 5)], GREY); p.poly([(19, 5), (21, 1), (23, 5)], GREY)


def guinea_pig(p):
    p.ell((6, 12, 38, 31), WHT)                                          # a round body
    p.ell((6, 12, 20, 30), ORA)                                          # patches
    p.ell((24, 14, 38, 29), BROWN)
    p.ell((2, 14, 14, 26), ORA)                                          # the head
    p.ell((6, 11, 10, 15), PINK)                                         # an ear
    p.dot(6, 18, INK); p.rect((2, 21, 3, 22), HPINK)                     # eye and nose
    for x in (10, 18, 26, 32): p.rect((x, 30, x + 2, 31), PINK)          # little feet


def corgi(p):
    p.ell((12, 12, 38, 26), ORA)                                         # the long body
    p.ell((14, 18, 26, 26), WHT)                                         # the white chest
    for x in (15, 22, 29, 34): p.rect((x, 24, x + 2, 30), WHT)           # short legs
    p.circle(12, 11, 7, ORA)                                             # the head
    p.poly([(6, 7), (7, 0), (11, 5)], ORA); p.poly([(13, 5), (16, 0), (18, 7)], ORA)  # big ears
    p.poly([(8, 6), (8, 2), (10, 5)], PINK); p.poly([(14, 5), (16, 2), (16, 6)], PINK)
    p.ell((4, 11, 14, 18), WHT); p.rect((4, 13, 6, 14), INK)             # the muzzle and nose
    p.dot(10, 9, INK); p.dot(15, 9, INK)
    p.poly([(9, 17), (11, 19), (13, 17)], RED)                           # a tongue


def squirrel(p):
    p.ell((22, 2, 40, 28), RUST)                                         # the bushy tail
    p.ell((26, 6, 36, 22), ORA)
    p.ell((10, 14, 28, 31), RUST)                                        # the body
    p.ell((12, 18, 20, 30), CREAM)                                       # the pale belly
    p.circle(14, 11, 6, RUST); p.poly([(12, 6), (14, 1), (16, 6)], RUST)  # the head and an ear
    p.dot(12, 10, INK); p.dot(8, 12, INK)
    p.ell((6, 17, 12, 24), TAN); p.rect((7, 15, 11, 17), BROWN)           # an acorn in its paws
    p.line([(10, 30), (14, 30)], RUST, 2)


def pelican(p):
    p.rect((0, 24, W - 1, 30), SEA)                                      # the sea
    p.rect((10, 24, 14, 35), BROWN)                                      # a wooden post
    p.ell((6, 8, 24, 26), WHT)                                           # the body
    p.ell((10, 14, 26, 24), GREY)                                        # its folded wing
    p.circle(26, 6, 4, WHT); p.dot(27, 5, INK)                           # the head
    p.poly([(29, 5), (43, 8), (29, 8)], YEL)                             # the long bill
    p.poly([(29, 8), (42, 9), (32, 15)], ORA)                            # and its pouch
    p.line([(22, 10), (24, 20)], WHT, 3)                                 # the neck


DRAW = {s: globals()[s.replace('-', '_')] for s in ORDER}


if __name__ == '__main__':
    out = sys.argv[1]
    os.makedirs(out, exist_ok=True)
    for slug in ORDER:
        p = Pic(); DRAW[slug](p); im = p.im
        cols = sorted({c[:3] for c in im.get_flattened_data()})
        near = min(((math.dist(a, b), a, b) for a, b in itertools.combinations(cols, 2)), default=(999, None, None))
        if near[0] < MIN_DISTANCE: sys.exit(f'{slug}: colours {near[1]} and {near[2]} are only {near[0]:.0f} apart')
        im.convert('RGB').save(os.path.join(out, f'animal-{slug}.png'))
        print(f'animal-{slug}: {NAMES[slug]}, {len(cols)} colours, nearest pair {near[0]:.0f}')

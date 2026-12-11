"""Draws the Toys theme's levels (LevelSources/toys), one pixel per cube.

Twenty-four toys, each on a 48 x 36 board of a playroom (a cream wall over a wooden floor): building blocks, spinning
top, toy duck, toy drum, rocking horse, toy train, jack-in-the-box, rag doll, toy sailboat, pull-along dog,
stacking rings, hobby horse, wind-up mouse, kaleidoscope, marbles, bouncy ball, shape sorter, toy xylophone,
dollhouse, toy soldier, pinwheel, puzzle cube, plush bunny and sand bucket. None of them is a level of another theme
(the emojis' teddy bear, kite, yo-yo, nesting dolls and puzzle piece, Robots' wind-up robot, Amusement Park's carousel
horse, the first levels' rubber duck). Drawn from simple shapes only (no outside artwork); the levels are played by measured difficulty, not in the
order above.

Colours too close together merge into one when a picture is made into a level, so the script stops if any two colours
of a picture are nearer than MIN_DISTANCE (RGB).

    python3 Tools/level-art/draw_toys.py LevelSources/toys

The pictures are drawn 48 x 36; those whose top row and bottom row are each one colour were then made 48 x 48
by Tools/level-art/pad_to_48x48.py (six rows more above and below): run it again after drawing them.

Needs Pillow.
"""
import itertools, math, os, sys
from PIL import Image, ImageDraw

W, H = 48, 36
MIN_DISTANCE = 40
WALL, FLOOR = '#fbe7c6', '#c98b52'
RED, BLU, YEL, GRN, ORG, PUR, PINK = '#e63946', '#3a86ff', '#ffd23f', '#43aa5b', '#ff8c2b', '#8e5bd0', '#ff8fb1'
WHT, INK, GREY, WOOD, DWOOD, SKIN, SKY = '#ffffff', '#2b2b33', '#9aa3b0', '#e0b07a', '#8a5a2b', '#ffcfa0', '#8fd3ff'
ORDER = ['building-blocks', 'spinning-top', 'toy-duck', 'toy-drum', 'rocking-horse', 'toy-train', 'jack-in-the-box',
         'rag-doll', 'toy-sailboat', 'pull-along-dog', 'stacking-rings', 'hobby-horse', 'wind-up-mouse', 'kaleidoscope',
         'marbles', 'bouncy-ball', 'shape-sorter', 'toy-xylophone', 'dollhouse', 'toy-soldier', 'pinwheel',
         'puzzle-cube', 'plush-bunny', 'sand-bucket']
SPELLING = {'jack-in-the-box': 'Jack-in-the-Box', 'pull-along-dog': 'Pull-Along Dog', 'wind-up-mouse': 'Wind-Up Mouse'}
NAMES = {s: SPELLING.get(s, ' '.join(w.capitalize() for w in s.split('-'))) for s in ORDER}


def rgb(h): return tuple(int(h[i:i + 2], 16) for i in (1, 3, 5)) + (255,)


class Pic:
    def __init__(self, floor=29):
        self.im = Image.new('RGBA', (W, H), rgb(WALL))
        self.d = ImageDraw.Draw(self.im)
        self.rect((0, floor, W - 1, H - 1), FLOOR)
    def ell(self, box, c): self.d.ellipse(box, fill=rgb(c))
    def rect(self, box, c): self.d.rectangle(box, fill=rgb(c))
    def rrect(self, box, c, r=2): self.d.rounded_rectangle(box, r, fill=rgb(c))
    def poly(self, pts, c): self.d.polygon(pts, fill=rgb(c))
    def line(self, pts, c, w=1): self.d.line(pts, fill=rgb(c), width=w)
    def chord(self, box, a, b, c): self.d.chord(box, a, b, fill=rgb(c))
    def ring(self, box, c, w=2): self.d.ellipse(box, outline=rgb(c), width=w)
    def dot(self, x, y, c): self.d.point((x, y), fill=rgb(c))
    def circle(self, x, y, r, c): self.ell((x - r, y - r, x + r, y + r), c)
    def wheel(self, x, y, r=3, c=INK, hub=GREY): self.circle(x, y, r, c); self.circle(x, y, max(1, r // 3), hub)


def building_blocks(p):
    for (x, y, c) in ((6, 19, RED), (17, 19, BLU), (28, 19, YEL), (12, 8, GRN), (23, 8, ORG)):  # a little pile
        p.rect((x, y, x + 10, y + 10), c)
        p.rect((x + 3, y + 3, x + 7, y + 7), WHT)


def spinning_top(p):
    p.poly([(12, 14), (36, 14), (24, 30)], RED)                            # the cone
    p.chord((12, 6, 36, 22), 180, 360, BLU)                                # the dome
    p.rect((12, 13, 36, 15), YEL)                                          # a stripe round it
    p.rect((23, 1, 25, 7), INK)                                            # the handle
    for x in (6, 40): p.line([(x, 24), (x + 2, 22)], INK)                  # whirling marks


def toy_duck(p):
    p.ell((8, 14, 36, 30), YEL)                                            # the body
    p.circle(30, 11, 7, YEL)                                               # the head
    p.poly([(36, 10), (44, 12), (36, 14)], ORG)                            # the beak
    p.rect((31, 8, 32, 9), INK)
    p.chord((12, 16, 26, 26), 0, 180, ORG)                                 # the wing


def toy_drum(p):
    p.rect((8, 10, 40, 28), RED)                                           # the shell
    p.ell((8, 5, 40, 15), WHT)                                             # the drumhead
    for k in range(5): x = 8 + 8 * k; p.line([(x, 12), (x + 4 if k < 4 else x, 26)], YEL, 2)  # the cords
    p.rect((8, 25, 40, 28), BLU); p.rect((8, 9, 40, 11), BLU)              # the hoops
    for (a, b) in (((32, 0), (20, 8)), ((40, 2), (26, 8))): p.line([a, b], DWOOD, 2)  # the sticks


def rocking_horse(p):
    p.d.arc((4, -4, 44, 28), 35, 145, fill=rgb(DWOOD), width=3)            # the rocker
    for (a, b) in (((14, 19), (11, 25)), ((30, 19), (33, 25))): p.line([a, b], WOOD, 3)  # legs
    p.ell((10, 11, 34, 21), WOOD)                                          # the body
    p.poly([(27, 14), (31, 4), (36, 4), (34, 16)], WOOD)                   # the neck
    p.poly([(31, 3), (42, 7), (42, 11), (33, 9)], WOOD)                    # the head
    p.poly([(31, 4), (32, 0), (34, 4)], WOOD)                              # an ear
    p.line([(30, 4), (27, 13)], RED, 2)                                    # the mane
    p.line([(10, 14), (5, 20)], RED, 2)                                    # the tail
    p.rect((17, 10, 23, 13), RED)                                          # the saddle
    p.rect((36, 6, 37, 7), INK)


def toy_train(p):
    p.rect((4, 14, 18, 26), RED); p.rect((6, 16, 16, 20), SKY)             # the cab and its window
    p.rect((18, 18, 32, 26), BLU); p.rect((26, 12, 29, 18), INK)           # the boiler and chimney
    p.poly([(32, 26), (32, 20), (36, 26)], YEL)                            # the cowcatcher
    p.rect((36, 20, 46, 26), GRN)                                          # a wagon
    for x in (8, 16, 24, 30, 40): p.wheel(x, 27, 2, INK, YEL)
    p.rect((2, 30, 47, 31), DWOOD)                                         # the track
    p.circle(30, 8, 2, WHT); p.circle(34, 5, 2, WHT)                       # puffs of steam


def jack_in_the_box(p):
    p.rect((10, 18, 34, 31), BLU); p.rect((10, 18, 34, 20), YEL)           # the box
    p.rect((19, 23, 25, 27), RED)                                          # a star-ish patch
    p.poly([(10, 18), (4, 10), (8, 8), (14, 18)], BLU)                     # the open lid
    for y in range(9, 18, 3): p.line([(20, y), (26, y + 1)], GREY, 2)      # the spring
    p.circle(23, 6, 5, SKIN); p.dot(21, 5, INK); p.dot(25, 5, INK)         # the clown
    p.poly([(18, 2), (23, -5), (28, 2)], RED); p.circle(23, 8, 1, RED)
    p.rect((36, 22, 40, 23), GREY); p.rect((39, 20, 41, 26), GREY)         # the crank


def rag_doll(p):
    p.poly([(16, 30), (20, 14), (28, 14), (32, 30)], PUR)                  # the dress
    for x in (20, 26): p.rect((x, 30, x + 2, 33), SKIN)                    # legs
    for (a, b) in (((20, 16), (12, 22)), ((28, 16), (36, 22))): p.line([a, b], SKIN, 3)  # arms
    p.circle(24, 9, 6, SKIN)                                               # the head
    for x in (16, 32): p.line([(x, 4), (x, 14)], ORG, 3)                   # yarn hair
    p.chord((17, 2, 31, 12), 180, 360, ORG)
    p.dot(22, 9, INK); p.dot(26, 9, INK); p.line([(22, 12), (26, 12)], RED)
    p.rect((20, 20, 28, 21), WHT)


def toy_sailboat(p):
    p.rect((0, 26, 47, 32), SKY)                                           # a puddle of water on the floor
    p.poly([(8, 22), (40, 22), (34, 28), (14, 28)], RED)                   # the hull
    p.line([(24, 2), (24, 22)], DWOOD, 2)                                  # the mast
    p.poly([(25, 3), (25, 20), (38, 20)], WHT)                             # the sail
    p.poly([(23, 6), (23, 20), (12, 20)], YEL)
    p.poly([(24, 1), (30, 3), (24, 5)], BLU)                               # the flag
    for x in (6, 34): p.line([(x, 31), (x + 6, 31)], WHT)


def pull_along_dog(p):
    p.ell((8, 12, 32, 24), ORG)                                            # the body
    p.circle(32, 11, 6, ORG); p.dot(34, 9, INK); p.circle(38, 12, 1, INK)  # the head
    p.ell((26, 8, 30, 18), DWOOD)                                          # an ear
    p.line([(9, 14), (4, 9)], ORG, 2)                                      # the tail
    p.rect((8, 23, 32, 25), DWOOD)                                         # the board
    for x in (12, 28): p.wheel(x, 27, 3, RED, YEL)
    p.line([(38, 15), (46, 29)], INK)                                      # the string


def stacking_rings(p):
    p.rect((12, 27, 36, 30), DWOOD); p.rect((23, 2, 25, 27), WOOD)         # the base and the peg
    p.circle(24, 3, 3, RED)
    for (y, w, c) in ((24, 11, PUR), (20, 9, BLU), (16, 7, GRN), (12, 6, YEL), (8, 5, ORG)):  # the rings, biggest at the bottom
        p.ell((24 - w, y - 2, 24 + w, y + 2), c)


def hobby_horse(p):
    p.line([(8, 33), (30, 12)], DWOOD, 2)                                  # the stick
    p.ell((24, 4, 36, 16), GREY)                                           # the head
    p.poly([(32, 6), (44, 13), (42, 18), (30, 14)], GREY)                  # the long muzzle
    p.poly([(27, 5), (28, 0), (31, 5)], GREY)                              # an ear
    p.line([(25, 6), (24, 16)], INK, 2)                                    # the mane
    p.rect((32, 8, 33, 9), INK); p.line([(31, 15), (41, 15)], RED)         # eye and reins
    p.wheel(8, 31, 3, RED, YEL)                                            # the wheel at the foot


def wind_up_mouse(p):
    p.chord((8, 12, 36, 36), 180, 360, GREY)                               # the body
    p.poly([(8, 24), (2, 20), (10, 21)], GREY)                             # the nose
    p.circle(14, 14, 4, PINK); p.circle(14, 14, 2, GREY)                   # an ear
    p.dot(10, 20, INK); p.circle(3, 21, 1, PINK)
    p.line([(36, 22), (44, 18), (46, 24)], PINK)                           # the tail
    p.rect((24, 6, 26, 13), DWOOD); p.ell((17, 1, 25, 8), YEL); p.ell((25, 1, 33, 8), YEL)  # the key
    for x in (14, 28): p.wheel(x, 25, 2, INK, GREY)


def kaleidoscope(p):
    p.poly([(4, 22), (34, 10), (37, 17), (7, 29)], PUR)                    # the tube
    for t in (0.3, 0.6): x, y = 4 + 30 * t, 22 - 12 * t; p.line([(x + 1, y), (x + 3, y + 7)], YEL, 2)  # bands
    p.ell((32, 6, 44, 22), YEL); p.ell((34, 8, 42, 20), INK)               # the eyepiece
    for (x, y, c) in ((37, 11, RED), (40, 14, GRN), (37, 16, BLU), (35, 13, ORG)): p.circle(x, y, 1, c)  # the pattern


def marbles(p):
    for (x, y, r, c, s) in ((10, 24, 5, BLU, WHT), (22, 26, 4, RED, YEL), (33, 22, 6, GRN, WHT), (40, 30, 3, PUR, WHT),
                            (17, 17, 3, ORG, RED)):
        p.circle(x, y, r, c); p.line([(x - r + 1, y), (x + r - 1, y - 1)], s); p.dot(x - r // 2, y - r // 2, WHT)


def bouncy_ball(p):
    p.ell((12, 28, 36, 32), DWOOD)                                         # its shadow
    p.circle(24, 14, 12, RED)
    p.chord((12, 2, 36, 26), 200, 340, YEL)                                # a band across it
    p.chord((12, 2, 36, 26), 20, 160, BLU)
    p.circle(19, 9, 2, WHT)
    for x in (6, 42): p.line([(x, 6), (x, 14)], INK)                       # bounce marks


def shape_sorter(p):
    p.rect((6, 12, 42, 30), BLU); p.rect((6, 10, 42, 13), YEL)             # the box
    p.circle(14, 20, 3, INK); p.rect((21, 17, 27, 23), INK); p.poly([(32, 23), (36, 16), (40, 23)], INK)  # the holes
    p.circle(12, 33, 3, RED); p.rect((30, 30, 36, 35), GRN); p.poly([(20, 35), (24, 29), (28, 35)], ORG)  # the shapes
    p.rect((20, 2, 26, 8), PUR)                                            # one more, about to drop in


def toy_xylophone(p):
    p.poly([(4, 10), (44, 16), (44, 26), (4, 30)], DWOOD)                  # the frame, wide end at the left
    for k, c in enumerate((RED, ORG, YEL, GRN, BLU, PUR, PINK)):          # bars shorter to the right
        x = 6 + 5 * k; h = 9 - k
        p.rect((x, 20 - h, x + 3, 20 + h), c); p.dot(x + 1, 20 - h + 1, WHT); p.dot(x + 1, 20 + h - 1, WHT)
    p.line([(30, 2), (40, 12)], WOOD, 2); p.circle(29, 2, 2, RED)          # the mallet
    for x in (8, 40): p.wheel(x, 31, 2, INK, GREY)


def dollhouse(p):
    p.poly([(6, 12), (24, 1), (42, 12)], RED)                              # the roof
    p.rect((8, 12, 40, 31), PINK)                                          # the house, open at the front
    p.rect((10, 14, 23, 21), WALL); p.rect((25, 14, 38, 21), SKY)          # the rooms
    p.rect((10, 23, 23, 30), SKY); p.rect((25, 23, 38, 30), WALL)
    p.rect((8, 21, 40, 22), WHT)                                           # the floor between
    p.rect((12, 18, 16, 21), GRN); p.rect((30, 26, 36, 30), PUR)           # a sofa and a bed
    p.circle(18, 26, 2, YEL); p.rect((27, 16, 30, 20), BLU)                # a lamp and a cupboard
    p.rect((22, 5, 26, 9), YEL)                                            # the attic window


def toy_soldier(p):
    p.rect((20, 0, 28, 6), INK)                                            # the tall hat
    p.rect((23, 2, 25, 3), YEL)
    p.rect((20, 7, 28, 13), SKIN); p.dot(22, 9, INK); p.dot(26, 9, INK); p.dot(21, 11, PINK); p.dot(27, 11, PINK)
    p.rect((18, 14, 30, 23), RED)                                          # the coat
    p.line([(18, 15), (30, 22)], WHT, 2); p.rect((18, 22, 30, 23), WHT)    # the sash and belt
    for x in (20, 26): p.rect((x, 24, x + 2, 32), BLU)                     # trousers
    for x in (19, 25): p.rect((x, 32, x + 4, 33), INK)                     # boots
    p.rect((15, 14, 17, 24), RED); p.rect((31, 14, 33, 24), RED)           # arms
    p.line([(34, 6), (34, 24)], GREY, 2)                                   # the rifle
    p.rect((14, 34, 34, 35), GRN)                                          # the stand


def pinwheel(p):
    p.line([(24, 18), (24, 34)], DWOOD, 2)                                 # the stick
    cx, cy = 24, 14
    for k, c in enumerate((RED, BLU, YEL, GRN)):                           # four blades, each folded
        a = math.radians(90 * k)
        tip = (cx + 12 * math.cos(a), cy + 12 * math.sin(a))
        side = (cx + 10 * math.cos(a + math.radians(75)), cy + 10 * math.sin(a + math.radians(75)))
        p.poly([(cx, cy), tip, side], c)
    p.circle(cx, cy, 2, WHT)


def puzzle_cube(p):
    front = ((RED, WHT, BLU), (YEL, GRN, ORG), (BLU, RED, WHT))
    top = ((YEL, RED, GRN), (WHT, BLU, YEL), (GRN, ORG, RED))           # back row first
    side = ((ORG, GRN, BLU), (WHT, YEL, RED), (RED, BLU, GRN))
    p.poly([(9, 13), (18, 4), (41, 4), (41, 26), (32, 35), (9, 35)], INK)  # the cube behind the stickers
    for i in range(3):                                                     # the front face
        for j in range(3): p.rect((10 + 7 * j, 14 + 7 * i, 15 + 7 * j, 19 + 7 * i), front[i][j])
    for k in range(3):                                                     # the top face, slanted back
        yb = 12 - 3 * k; sh = 3 * k
        for j in range(3):
            xl = 10 + 7 * j + sh
            p.poly([(xl, yb), (xl + 5, yb), (xl + 6, yb - 1), (xl + 1, yb - 1)], top[2 - k][j])
    for k in range(3):                                                     # the side face
        xl = 32 + 3 * k
        for i in range(3):
            yt = 14 + 7 * i - 3 * k
            p.poly([(xl, yt), (xl + 1, yt - 1), (xl + 1, yt + 4), (xl, yt + 5)], side[i][k])


def plush_bunny(p):
    for x in (17, 27): p.ell((x - 3, 0, x + 3, 14), PINK); p.ell((x - 1, 2, x + 1, 12), WHT)  # the ears
    p.circle(22, 14, 7, PINK)                                              # the head
    p.ell((12, 18, 32, 33), PINK)                                          # the body
    p.ell((17, 22, 27, 31), WHT)                                           # the tummy
    p.dot(19, 13, INK); p.dot(25, 13, INK); p.circle(22, 16, 1, RED)
    for x in (12, 30): p.ell((x - 3, 28, x + 3, 33), PINK)                 # the feet
    p.rect((16, 19, 28, 20), BLU); p.poly([(22, 20), (19, 24), (25, 24)], BLU)  # a bow tie


def sand_bucket(p):
    p.rect((0, 31, 47, 35), '#f2d98c')                                     # sand spilt on the floor
    p.poly([(8, 10), (30, 10), (27, 31), (11, 31)], BLU)                   # the bucket
    p.rect((8, 10, 30, 12), YEL); p.rect((11, 20, 27, 22), YEL)
    p.chord((8, 0, 30, 20), 180, 360, WALL); p.d.arc((8, 0, 30, 20), 180, 360, fill=rgb(INK), width=1)  # the handle
    p.poly([(32, 26), (42, 18), (44, 20), (36, 30)], RED)                  # the spade
    p.line([(42, 18), (46, 12)], RED, 2)
    p.poly([(36, 30), (46, 30), (41, 25)], ORG)                            # a starfish-ish sand mould
    p.ell((6, 30, 14, 33), '#d4b25a')


DRAW = {s: globals()[s.replace('-', '_')] for s in ORDER}


if __name__ == '__main__':
    out = sys.argv[1]
    os.makedirs(out, exist_ok=True)
    for slug in ORDER:
        p = Pic(); DRAW[slug](p); im = p.im
        cols = sorted({c[:3] for c in im.get_flattened_data()})
        near = min(((math.dist(a, b), a, b) for a, b in itertools.combinations(cols, 2)), default=(999, None, None))
        if near[0] < MIN_DISTANCE: sys.exit(f'{slug}: colours {near[1]} and {near[2]} are only {near[0]:.0f} apart')
        im.convert('RGB').save(os.path.join(out, f'toy-{slug}.png'))
        print(f'toy-{slug}: {NAMES[slug]}, {len(cols)} colours, nearest pair {near[0]:.0f}')

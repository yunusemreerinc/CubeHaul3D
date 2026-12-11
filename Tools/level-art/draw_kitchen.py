"""Draws the Kitchenware theme's levels (LevelSources/kitchen), one pixel per cube.

Twenty-four kitchen tools and appliances, each on a 48 x 36 board over a mint tiled wall with a worktop below:
rolling pin, whisk, spatula, ladle, colander, grater, frying pan, saucepan, kettle, toaster, blender, stand mixer,
microwave, oven mitt, cutting board, measuring cups, pepper mill, coffee maker, French press, waffle iron, mortar and
pestle, egg timer, juicer and spice rack. None of them is a level of another theme (the emojis' teapot, kitchen knife,
spoon, fork and knife, bowl with spoon, jar and cooking pan). Drawn from simple shapes only (no outside artwork); the
levels are played by measured difficulty, not in the order above.

Colours too close together merge into one when a picture is made into a level, so the script stops if any two colours
of a picture are nearer than MIN_DISTANCE (RGB).

    python3 Tools/level-art/draw_kitchen.py LevelSources/kitchen

The pictures are drawn 48 x 36; those whose top row and bottom row are each one colour were then made 48 x 48
by Tools/level-art/pad_to_48x48.py (six rows more above and below): run it again after drawing them.

Needs Pillow.
"""
import itertools, math, os, sys
from PIL import Image, ImageDraw

W, H = 48, 36
MIN_DISTANCE = 40
BG, TOP = '#d6ede4', '#9c7a5a'
RED, BLU, YEL, GRN, ORG, PUR = '#e63946', '#2f6fe0', '#ffd23f', '#2e9e4f', '#ff8c2b', '#8e5bd0'
WHT, INK, GREY, SILV, DGREY = '#ffffff', '#24262e', '#7d8590', '#b4bcc6', '#4a5058'
WOOD, DWOOD, CREAM, COPPER, GLASS, BROWN = '#e3a868', '#6e4523', '#f6e2b0', '#c8743a', '#a8d0f0', '#5a3418'
ORDER = ['rolling-pin', 'whisk', 'spatula', 'ladle', 'colander', 'grater', 'frying-pan', 'saucepan', 'kettle',
         'toaster', 'blender', 'stand-mixer', 'microwave', 'oven-mitt', 'cutting-board', 'measuring-cups',
         'pepper-mill', 'coffee-maker', 'french-press', 'waffle-iron', 'mortar-and-pestle', 'egg-timer', 'juicer',
         'spice-rack']
SPELLING = {'french-press': 'French Press', 'mortar-and-pestle': 'Mortar and Pestle'}
NAMES = {s: SPELLING.get(s, ' '.join(w.capitalize() for w in s.split('-'))) for s in ORDER}


def rgb(h): return tuple(int(h[i:i + 2], 16) for i in (1, 3, 5)) + (255,)


class Pic:
    def __init__(self, top=30):
        self.im = Image.new('RGBA', (W, H), rgb(BG))
        self.d = ImageDraw.Draw(self.im)
        self.rect((0, top, W - 1, H - 1), TOP)
    def ell(self, box, c): self.d.ellipse(box, fill=rgb(c))
    def rect(self, box, c): self.d.rectangle(box, fill=rgb(c))
    def rrect(self, box, c, r=2): self.d.rounded_rectangle(box, r, fill=rgb(c))
    def poly(self, pts, c): self.d.polygon(pts, fill=rgb(c))
    def line(self, pts, c, w=1): self.d.line(pts, fill=rgb(c), width=w)
    def arc(self, box, a, b, c, w=1): self.d.arc(box, a, b, fill=rgb(c), width=w)
    def chord(self, box, a, b, c): self.d.chord(box, a, b, fill=rgb(c))
    def ring(self, box, c, w=1): self.d.ellipse(box, outline=rgb(c), width=w)
    def dot(self, x, y, c): self.d.point((x, y), fill=rgb(c))
    def circle(self, x, y, r, c): self.ell((x - r, y - r, x + r, y + r), c)
    def grid(self, x0, y0, cols, rows, dx, dy, c, w=1, h=1):
        for i in range(cols):
            for j in range(rows): self.rect((x0 + i * dx, y0 + j * dy, x0 + i * dx + w - 1, y0 + j * dy + h - 1), c)


def rolling_pin(p):
    p.ell((6, 24, 42, 33), CREAM)                                          # a sheet of dough
    p.rrect((10, 14, 38, 22), WOOD, 3)                                     # the roller
    p.rect((12, 16, 36, 16), CREAM)                                        # its shine
    for x in (2, 39): p.rrect((x, 16, x + 7, 20), DWOOD, 2)                # the handles


def whisk(p):
    for k, w in enumerate((10, 7, 4, 1)):                                  # the wire loops
        p.ring((24 - w, 1, 24 + w, 22), SILV)
    p.rect((21, 20, 27, 22), GREY)                                         # the collar
    p.rrect((21, 22, 27, 33), RED, 2)                                      # the handle
    p.circle(24, 31, 1, INK)                                               # its hanging hole


def spatula(p):
    p.line([(4, 32), (22, 16)], DWOOD, 3)                                  # the wooden handle
    p.poly([(20, 12), (32, 2), (44, 14), (32, 24)], INK)                   # the slotted turner
    for k in range(3): p.line([(26 + 3 * k, 12 - 2 * k), (32 + 3 * k, 18 - 2 * k)], GREY)
    p.ell((28, 26, 46, 31), WOOD)                                          # a pancake waiting


def ladle(p):
    p.line([(30, 20), (40, 3)], SILV, 2)                                   # the long handle
    p.arc((36, 0, 44, 6), 180, 360, SILV, 2)                               # its hook
    p.chord((8, 6, 34, 32), 0, 180, SILV)                                  # the deep bowl
    p.ell((8, 16, 34, 22), ORG)                                            # soup in it
    p.rect((8, 19, 34, 19), SILV)
    for x in (16, 24): p.line([(x, 14), (x - 2, 11), (x, 8)], WHT)        # steam


def colander(p):
    p.chord((6, -6, 42, 30), 0, 180, RED)                                  # the bowl
    for y in range(15, 27, 3):                                             # its holes
        for x in range(12, 37, 3):
            if (x - 24) ** 2 / 18 ** 2 + (y - 12) ** 2 / 16 ** 2 < 0.8: p.dot(x, y, WHT)
    p.rect((4, 11, 44, 13), RED)                                           # the rim and its handles
    p.rect((1, 10, 5, 12), RED); p.rect((43, 10, 47, 12), RED)
    p.rect((18, 28, 30, 29), RED)                                          # the foot
    p.circle(18, 8, 3, GRN); p.circle(26, 7, 3, GRN); p.circle(32, 9, 2, GRN)  # washed peas on top


def grater(p):
    p.poly([(12, 4), (28, 4), (32, 29), (8, 29)], SILV)                    # the box grater
    for y in range(8, 27, 3):                                              # its blades
        for x in range(12, 30, 3): p.rect((x, y, x + 1, y), DGREY)
    p.rrect((14, 0, 26, 4), INK, 2)                                        # the handle
    p.poly([(34, 29), (46, 29), (46, 20)], YEL)                            # a wedge of cheese
    for (x, y) in ((40, 26), (43, 24)): p.dot(x, y, ORG)


def frying_pan(p):
    p.rect((32, 14, 47, 18), INK)                                          # the handle
    p.circle(18, 16, 15, DGREY); p.circle(18, 16, 12, INK)                 # the pan, seen from above
    p.poly([(10, 12), (16, 8), (24, 9), (27, 16), (22, 23), (12, 22)], WHT)  # an egg
    p.circle(18, 15, 3, YEL)


def saucepan(p):
    p.rect((12, 14, 36, 29), COPPER)                                       # the pot
    p.rect((12, 18, 36, 19), DWOOD)
    p.rect((2, 15, 12, 17), INK)                                           # the long handle
    p.rect((10, 12, 38, 14), SILV)                                         # the lid
    p.rect((22, 9, 26, 11), INK)                                           # its knob
    for x in (18, 30): p.line([(x, 7), (x - 2, 4), (x, 1)], WHT)           # steam


def kettle(p):
    p.chord((8, 6, 36, 46), 180, 360, RED)                                 # the body
    p.rect((8, 26, 36, 29), RED)
    p.poly([(34, 18), (44, 10), (46, 12), (36, 24)], RED)                  # the spout
    p.arc((12, 0, 32, 16), 180, 360, INK, 2)                               # the handle
    p.circle(22, 6, 2, INK)                                                # the lid knob
    p.rect((14, 17, 20, 18), WHT)                                          # a shine


def toaster(p):
    p.poly([(14, 2), (20, 2), (20, 12), (14, 12)], WOOD); p.rect((14, 2, 20, 3), DWOOD)  # two slices popping up
    p.poly([(26, 4), (32, 4), (32, 12), (26, 12)], WOOD); p.rect((26, 4, 32, 5), DWOOD)
    p.rrect((8, 10, 38, 29), SILV, 4)                                      # the toaster
    p.rect((13, 10, 21, 12), INK); p.rect((25, 10, 33, 12), INK)           # the slots
    p.rect((38, 15, 41, 18), INK)                                          # the lever
    p.circle(30, 23, 2, RED)                                               # the dial


def blender(p):
    p.rect((14, 23, 34, 29), DGREY)                                        # the base
    for (x, c) in ((18, GRN), (24, RED), (30, WHT)): p.rect((x - 1, 25, x + 1, 27), c)  # its buttons
    p.poly([(14, 4), (34, 4), (31, 23), (17, 23)], GLASS)                  # the jug
    p.poly([(16, 12), (32, 12), (31, 23), (17, 23)], RED)                  # a strawberry smoothie
    p.rect((13, 1, 35, 4), INK)                                            # the lid
    p.rect((34, 6, 38, 18), INK)                                           # the handle


def stand_mixer(p):
    p.rect((6, 26, 38, 29), RED)                                           # the base
    p.rect((30, 8, 38, 26), RED)                                           # the column
    p.rrect((8, 2, 40, 12), RED, 4)                                        # the head
    p.rect((4, 6, 8, 8), SILV)                                             # the hub cover
    p.chord((10, 6, 32, 34), 0, 180, SILV)                                 # the bowl
    p.rect((10, 20, 32, 21), SILV)
    p.line([(20, 12), (20, 19)], GREY, 2)                                  # the beater
    p.ell((16, 17, 24, 22), CREAM)                                         # batter


def microwave(p):
    p.rrect((2, 4, 46, 29), SILV, 2)                                       # the oven
    p.rect((5, 7, 32, 26), INK)                                            # the door window
    p.ell((8, 20, 28, 25), GREY); p.ell((12, 16, 24, 22), ORG)             # the turntable and a bowl of soup
    p.rect((35, 7, 43, 10), INK); p.rect((36, 8, 42, 9), GRN)              # the clock
    p.grid(36, 13, 3, 3, 3, 3, DGREY, 1, 1)                                # the keypad
    p.rect((36, 23, 42, 25), DGREY)                                        # the start button


def oven_mitt(p):
    p.poly([(12, 2), (30, 2), (34, 8), (34, 24), (12, 24)], RED)           # the mitt
    p.ell((28, 8, 42, 18), RED)                                            # the thumb
    p.rect((12, 2, 30, 6), RED)
    p.ell((10, 0, 32, 8), RED)
    for k in range(4): p.line([(14, 6 + 4 * k), (32, 10 + 4 * k)], WHT)   # quilting
    p.rect((10, 24, 36, 29), WHT)                                          # the cuff
    p.arc((34, 22, 40, 28), 270, 90, INK)                                  # the hanging loop


def cutting_board(p):
    p.rrect((2, 14, 40, 29), WOOD, 4)                                      # the board
    p.circle(36, 21, 2, BG)                                                # its hanging hole
    p.rect((4, 27, 40, 29), DWOOD)
    for x in (8, 13, 18): p.circle(x, 21, 2, ORG)                          # carrot slices
    p.circle(27, 20, 5, RED); p.chord((22, 15, 32, 25), 200, 340, GRN)     # a tomato
    p.line([(28, 10), (46, 4)], SILV, 2); p.line([(22, 12), (28, 10)], INK, 2)  # a knife resting on top


def measuring_cups(p):
    for k, (r, c) in enumerate(((8, BLU), (6, GRN), (5, ORG), (4, RED))):  # four cups, biggest first
        x = 10 + 11 * k - (4 - r) * 2
        p.chord((x - r, 29 - 2 * r - 4, x + r, 29), 0, 180, c)
        p.rect((x - r, 29 - r - 2, x + r, 29 - r - 1), c)
        p.rect((x + r, 29 - r - 2, x + r + 4, 29 - r - 1), c)              # the handles
    p.rect((4, 6, 44, 7), DGREY)                                           # the ring they hang from
    for k in range(4): p.line([(10 + 11 * k, 7), (10 + 11 * k, 16 - k)], DGREY)


def pepper_mill(p):
    p.circle(24, 3, 2, DWOOD)                                              # the knob
    p.rect((19, 5, 29, 10), DWOOD)                                         # the cap
    p.poly([(19, 10), (29, 10), (27, 18), (29, 27), (19, 27), (21, 18)], WOOD)  # the waisted body
    p.rect((18, 26, 30, 29), DWOOD)
    for (x, y) in ((36, 28), (38, 27), (40, 29), (34, 29), (10, 28), (12, 29)): p.dot(x, y, INK)  # peppercorns


def coffee_maker(p):
    p.rect((10, 2, 38, 8), INK); p.rect((32, 8, 38, 29), INK)              # the top and the water tower
    p.rect((10, 26, 32, 29), INK)                                          # the warming plate
    p.rect((34, 12, 37, 20), GLASS)                                        # the water window
    p.circle(35, 24, 1, RED)                                               # the on light
    p.rect((14, 8, 28, 11), DGREY)                                         # the filter basket
    p.poly([(14, 13), (28, 13), (30, 26), (12, 26)], GLASS)                # the glass jug
    p.poly([(13, 18), (29, 18), (30, 26), (12, 26)], BROWN)                # coffee in it
    p.rect((8, 16, 11, 24), INK)                                           # the jug handle


def french_press(p):
    p.circle(22, 2, 2, INK); p.rect((21, 2, 23, 9), SILV)                  # the plunger
    p.rect((12, 8, 32, 10), SILV)                                          # the lid
    p.rect((13, 10, 31, 27), GLASS)                                        # the glass
    p.rect((13, 15, 31, 27), BROWN)                                        # coffee
    p.rect((13, 14, 31, 14), WOOD)                                         # the crema
    for x in (12, 31): p.rect((x, 10, x, 28), SILV)                        # the frame
    p.rect((12, 27, 32, 29), SILV)
    p.rect((33, 12, 37, 24), INK)                                          # the handle
    p.rect((32, 12, 33, 13), INK); p.rect((32, 23, 33, 24), INK)


def waffle_iron(p):
    p.chord((6, 0, 34, 28), 180, 360, INK)                                 # the open lid
    p.chord((9, 3, 31, 25), 180, 360, DGREY)
    for x in range(12, 30, 4): p.line([(x, 6), (x, 13)], INK)
    p.rect((4, 18, 36, 29), INK)                                           # the base
    p.ell((8, 19, 32, 28), WOOD)                                           # the waffle
    for x in range(11, 31, 4): p.line([(x, 20), (x, 27)], DWOOD)
    for y in (22, 25): p.line([(9, y), (31, y)], DWOOD)
    p.rect((36, 22, 44, 24), INK)                                          # the handle
    p.circle(40, 26, 1, RED)


def mortar_and_pestle(p):
    p.chord((8, 4, 36, 32), 0, 180, GREY)                                  # the stone bowl
    p.rect((8, 17, 36, 19), GREY)
    p.ell((11, 15, 33, 20), DGREY)                                         # its hollow
    p.rect((16, 28, 28, 29), GREY)
    p.line([(26, 16), (38, 2)], GREY, 4); p.circle(38, 2, 2, GREY)         # the pestle
    for (x, y) in ((14, 16), (18, 15), (30, 16)): p.circle(x, y, 1, GRN)   # herbs
    p.ell((38, 26, 44, 29), GRN); p.line([(41, 26), (41, 22)], GRN)        # a sprig on the worktop


def egg_timer(p):
    p.ell((12, 2, 36, 30), WHT)                                            # the egg
    p.rect((12, 15, 36, 17), RED)                                          # the turning band
    for k in range(9): x = 14 + 2 * k + k // 2; p.rect((x, 13, x, 14), INK)  # the minute marks
    p.poly([(23, 17), (25, 17), (24, 21)], INK)                            # the pointer
    p.ell((14, 26, 34, 30), YEL)                                           # the yolk-yellow stand
    p.rect((12, 29, 36, 29), YEL)


def juicer(p):
    p.ell((4, 22, 30, 29), GLASS)                                          # the dish
    p.poly([(11, 23), (17, 8), (23, 23)], YEL)                             # the ridged cone
    for x in (14, 17, 20): p.line([(17, 9), (x, 23)], ORG)
    p.chord((26, 12, 44, 30), 180, 360, ORG); p.chord((28, 14, 42, 28), 180, 360, YEL)  # half an orange
    for k in range(5): p.line([(35, 21), (35 + 6 * math.cos(math.pi * (1 + k / 4)), 21 + 6 * math.sin(math.pi * (1 + k / 4)))], ORG)
    p.rect((26, 21, 44, 22), ORG)


def spice_rack(p):
    p.rect((2, 4, 45, 6), DWOOD); p.rect((2, 17, 45, 19), DWOOD); p.rect((2, 29, 45, 29), DWOOD)  # the shelves
    for x in (2, 44): p.rect((x, 4, x + 1, 29), DWOOD)
    cols = ((RED, ORG, YEL, GRN, RED), (YEL, GRN, RED, ORG, YEL))
    for row, y in enumerate((7, 20)):                                      # two rows of jars
        for k in range(5):
            x = 5 + 8 * k
            p.rect((x, y + 2, x + 5, y + 9), cols[row][k]); p.rect((x, y, x + 5, y + 2), INK)
            p.rect((x + 1, y + 5, x + 4, y + 6), WHT)                      # the labels


DRAW = {s: globals()[s.replace('-', '_')] for s in ORDER}


if __name__ == '__main__':
    out = sys.argv[1]
    os.makedirs(out, exist_ok=True)
    for slug in ORDER:
        p = Pic(); DRAW[slug](p); im = p.im
        cols = sorted({c[:3] for c in im.get_flattened_data()})
        near = min(((math.dist(a, b), a, b) for a, b in itertools.combinations(cols, 2)), default=(999, None, None))
        if near[0] < MIN_DISTANCE: sys.exit(f'{slug}: colours {near[1]} and {near[2]} are only {near[0]:.0f} apart')
        im.convert('RGB').save(os.path.join(out, f'kit-{slug}.png'))
        print(f'kit-{slug}: {NAMES[slug]}, {len(cols)} colours, nearest pair {near[0]:.0f}')

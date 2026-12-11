"""Draws the School theme's levels (LevelSources/school), one pixel per cube.

Twenty-four things of a school, each on a 48 x 36 board over a pale classroom-wall yellow: chalkboard, school desk,
school bell, pencil case, eraser, pencil sharpener, ruler, protractor, set square, glue stick, lunch box, locker, water
bottle, exercise book, ring binder, stapler, paint palette, easel, bookcase, report card, gold star, flagpole,
hopscotch and beaker. Drawn from simple shapes only (no outside artwork, no brands and no country's flag); the levels
are played by measured difficulty, not in this order. The pencil, crayon, backpack, notebook, books, abacus, scissors
and graduation cap are emoji levels already, the globe a continent, the school bus a car, the schoolhouse a building
and the teacher a profession: level names stay unique.

Colours too close together merge into one when a picture is made into a level, so the script stops if any two colours
of a picture are nearer than MIN_DISTANCE (RGB).

    python3 Tools/level-art/draw_school.py LevelSources/school

The pictures are drawn 48 x 36; those whose top row and bottom row are each one colour were then made 48 x 48
by Tools/level-art/pad_to_48x48.py (six rows more above and below): run it again after drawing them.

Needs Pillow.
"""
import itertools, math, os, sys
from PIL import Image, ImageDraw

W, H = 48, 36
MIN_DISTANCE = 40
BG = '#f4ecc8'                                                             # the classroom wall
BOARD, WOOD, DWOOD = '#2f6b4f', '#b57a3f', '#7a4a1f'
RED, DRED, PINK, LPINK = '#d93a3a', '#8c2020', '#f49ac1', '#f8c0d8'
BLUE, LBLUE, NAVY = '#3d7bd6', '#9cc7f0', '#22325e'
YEL, ORG, DORG = '#f5c83b', '#f08a24', '#a8520f'
GRN, LGRN, TEAL = '#4cae4f', '#a6dc8a', '#2a9d8f'
PURP, DPURP = '#8e5bd6', '#55308f'
GREY, LGREY, DGREY, INK, WHT = '#8f98a6', '#c4cad4', '#4f5664', '#262a33', '#ffffff'
ORDER = ['chalkboard', 'school-desk', 'school-bell', 'pencil-case', 'eraser', 'pencil-sharpener', 'ruler', 'protractor',
         'set-square', 'glue-stick', 'lunch-box', 'locker', 'water-bottle', 'exercise-book', 'ring-binder', 'stapler',
         'paint-palette', 'easel', 'bookcase', 'report-card', 'gold-star', 'flagpole', 'hopscotch', 'beaker']
NAMES = {s: ' '.join(w.capitalize() for w in s.split('-')) for s in ORDER}


def rgb(h): return tuple(int(h[i:i + 2], 16) for i in (1, 3, 5)) + (255,)


class Pic:
    def __init__(self):
        self.im = Image.new('RGBA', (W, H), rgb(BG))
        self.d = ImageDraw.Draw(self.im)
    def ell(self, box, c): self.d.ellipse(box, fill=rgb(c))
    def ring(self, box, c, w=1): self.d.ellipse(box, outline=rgb(c), width=w)
    def rect(self, box, c): self.d.rectangle(box, fill=rgb(c))
    def frame(self, box, c, w=1): self.d.rectangle(box, outline=rgb(c), width=w)
    def rrect(self, box, r, c): self.d.rounded_rectangle(box, r, fill=rgb(c))
    def poly(self, pts, c): self.d.polygon(pts, fill=rgb(c))
    def line(self, pts, c, w=1): self.d.line(pts, fill=rgb(c), width=w)
    def arc(self, box, a, b, c, w=1): self.d.arc(box, a, b, fill=rgb(c), width=w)
    def dot(self, x, y, c): self.d.point((x, y), fill=rgb(c))
    def circle(self, x, y, r, c): self.ell((x - r, y - r, x + r, y + r), c)


def star(cx, cy, r, k=0.45, turn=-90):
    return [(cx + (r if i % 2 == 0 else r * k) * math.cos(math.radians(turn + i * 36)),
             cy + (r if i % 2 == 0 else r * k) * math.sin(math.radians(turn + i * 36))) for i in range(10)]


def chalkboard(p):
    p.rect((2, 2, 45, 29), WOOD); p.rect((4, 4, 43, 27), BOARD)            # the frame and the board
    p.line([(8, 20), (11, 9), (14, 20)], WHT); p.line([(9, 16), (13, 16)], WHT)  # A
    p.line([(17, 9), (17, 20)], WHT); p.arc((14, 9, 21, 14), 270, 90, WHT); p.arc((14, 14, 22, 20), 270, 90, WHT)  # B
    p.arc((24, 9, 32, 20), 60, 300, WHT)                                   # C
    p.line([(35, 14), (40, 14)], WHT); p.line([(37, 12), (37, 16)], WHT)   # and a plus
    p.rect((4, 30, 43, 32), DWOOD)                                         # the chalk tray
    p.rect((10, 29, 15, 30), WHT); p.rect((30, 29, 36, 30), WHT)


def school_desk(p):
    p.poly([(6, 10), (40, 8), (42, 13), (8, 15)], WOOD)                    # the sloping lid
    p.rect((8, 15, 40, 21), DWOOD)                                         # the box under it
    for x in (10, 38): p.line([(x, 21), (x, 34)], GREY, 2)                 # the metal legs
    p.line([(10, 30), (38, 30)], GREY)
    p.poly([(14, 7), (24, 6), (25, 10), (15, 11)], RED)                    # a book on top
    p.line([(28, 9), (37, 6)], YEL, 2)                                     # and a pencil


def school_bell(p):
    p.rect((21, 1, 26, 11), WOOD)                                          # the handle
    p.poly([(16, 12), (31, 12), (36, 26), (11, 26)], YEL)                  # the brass bell
    p.ell((14, 9, 33, 15), YEL); p.ell((8, 24, 39, 30), ORG)               # its rim
    p.circle(24, 31, 2, DGREY)                                             # the clapper
    for (a, b) in (((6, 12), (3, 9)), ((5, 18), (1, 18)), ((41, 12), (44, 9)), ((42, 18), (46, 18))):
        p.line([a, b], DGREY)                                              # ringing


def pencil_case(p):
    for (x, c, top) in ((12, YEL, 2), (20, RED, 5), (28, YEL, 3)):         # pencils sticking out
        p.rect((x, top + 3, x + 3, 14), c); p.poly([(x, top + 3), (x + 3, top + 3), (x + 1, top)], WOOD)
    p.rrect((4, 12, 43, 31), 5, BLUE)                                      # the zipped pouch
    p.line([(8, 16), (39, 16)], LGREY); p.rect((35, 16, 37, 21), LGREY)    # the zip and its pull


def eraser(p):
    p.poly([(8, 15), (14, 9), (42, 9), (36, 15)], LPINK)                   # the top of the rubber
    p.rect((8, 15, 26, 27), PINK)                                          # its front
    p.poly([(26, 9), (42, 9), (36, 15), (26, 15)], LBLUE)                  # the paper sleeve, top
    p.rect((26, 15, 36, 27), BLUE)                                         # and front
    p.poly([(36, 15), (42, 9), (42, 21), (36, 27)], BLUE)
    for (x, y) in ((6, 31), (12, 32), (17, 30), (30, 32)): p.rect((x, y, x + 1, y + 1), LPINK)  # crumbs


def pencil_sharpener(p):
    p.rect((20, 10, 38, 26), GREY)                                         # the metal sharpener
    p.poly([(20, 10), (25, 6), (43, 6), (38, 10)], LGREY); p.poly([(38, 10), (43, 6), (43, 22), (38, 26)], DGREY)
    p.rect((26, 14, 31, 21), DGREY)                                        # the hole
    p.rect((2, 15, 24, 20), YEL)                                           # the pencil going in
    p.poly([(24, 15), (28, 17), (24, 20)], WOOD)
    for (x, y) in ((8, 28), (13, 31), (31, 30)): p.arc((x, y, x + 5, y + 4), 0, 270, WOOD)  # shavings


def ruler(p):
    p.rect((2, 12, 45, 23), YEL); p.line([(2, 23), (45, 23)], ORG)         # the yellow ruler
    for k, x in enumerate(range(4, 45, 2)):                                # its marks
        p.line([(x, 12), (x, 12 + (6 if k % 5 == 0 else 3))], INK)
    p.circle(42, 19, 1, ORG)                                               # the hanging hole


def protractor(p):
    p.ell((4, 6, 43, 44), LBLUE); p.rect((4, 26, 43, 35), BG)              # the half circle
    p.ell((17, 19, 30, 33), BG); p.rect((4, 26, 43, 27), LBLUE)            # its window
    for a in range(180, 361, 10):                                          # the degree marks
        c, s = math.cos(math.radians(a)), math.sin(math.radians(a))
        n = 4 if a % 30 == 0 else 2
        p.line([(23.5 + 19 * c, 25 + 19 * s), (23.5 + (19 - n) * c, 25 + (19 - n) * s)], NAVY)
    p.line([(23, 25), (24, 25)], NAVY); p.line([(23, 25), (14, 12)], BLUE)


def set_square(p):
    p.poly([(5, 4), (5, 33), (42, 33)], ORG)                               # the triangle
    p.poly([(10, 14), (10, 29), (27, 29)], DORG)                           # its hole
    p.poly([(11, 16), (11, 28), (25, 28)], BG)
    for y in range(7, 33, 3): p.line([(5, y), (7, y)], INK)                # the marks
    for x in range(8, 41, 3): p.line([(x, 33), (x, 31)], INK)


def glue_stick(p):
    p.ell((17, 1, 30, 6), WHT); p.rect((17, 3, 30, 8), WHT)                # the glue, twisted up
    p.rect((15, 8, 32, 33), PURP)                                          # the tube
    p.rect((15, 8, 32, 10), DPURP); p.rect((15, 30, 32, 33), DPURP)
    p.rect((17, 14, 30, 25), WHT); p.line([(19, 18), (28, 18)], DPURP); p.line([(19, 21), (26, 21)], DPURP)  # the label


def lunch_box(p):
    p.arc((16, 2, 31, 14), 180, 360, DGREY, 3)                             # the handle
    p.rrect((5, 8, 42, 32), 3, RED)                                        # the box
    p.line([(5, 15), (42, 15)], DRED)                                      # the lid
    p.rect((21, 13, 26, 18), WHT)                                          # the catch
    p.circle(13, 24, 3, WHT); p.line([(13, 20), (15, 19)], DRED)           # an apple sticker


def locker(p):
    for x0 in (4, 25):                                                     # two lockers side by side
        p.rect((x0, 1, x0 + 18, 35), BLUE)
        for y in (4, 6, 8): p.line([(x0 + 4, y), (x0 + 14, y)], NAVY)      # the vents
        p.rect((x0 + 6, 12, x0 + 12, 15), WHT)                             # the number plate
        p.rect((x0 + 14, 19, x0 + 15, 25), LGREY)                          # the handle
    p.rect((37, 26, 40, 29), YEL); p.arc((37, 23, 40, 27), 180, 360, LGREY)  # a padlock
    p.line([(23, 1), (23, 35)], NAVY, 2)


def water_bottle(p):
    p.rect((20, 1, 27, 4), WHT); p.rect((19, 4, 28, 8), WHT)               # the cap and its spout
    p.rrect((15, 8, 32, 34), 4, TEAL)                                      # the bottle
    p.rect((18, 14, 29, 28), LBLUE)                                        # the window onto the water
    p.line([(18, 18), (29, 18)], WHT)
    p.arc((28, 2, 40, 14), 270, 90, DGREY, 2)                              # the loop


def exercise_book(p):
    p.rect((3, 4, 44, 32), BLUE)                                           # the cover round the pages
    p.rect((5, 6, 23, 30), WHT); p.rect((24, 6, 42, 30), WHT)              # two open pages
    for y in range(10, 30, 3): p.line([(5, y), (23, y)], LBLUE); p.line([(24, y), (42, y)], LBLUE)
    p.line([(9, 6), (9, 30)], RED); p.line([(28, 6), (28, 30)], RED)       # the margins
    for y in (12, 15, 18): p.line([(11, y - 1), (20 - (y % 4), y - 1)], INK)  # some writing


def ring_binder(p):
    p.rect((3, 3, 22, 33), PURP); p.rect((25, 3, 44, 33), PURP)            # the two covers
    p.rect((26, 5, 42, 31), WHT)                                           # the paper
    for y in range(9, 31, 4): p.line([(29, y), (40, y)], LBLUE)
    for y in (10, 18, 26):                                                 # the rings and the holes
        p.circle(27, y, 1, BG); p.arc((19, y - 3, 30, y + 3), 90, 270, GREY, 2)


def stapler(p):
    p.rect((4, 25, 43, 30), DGREY)                                         # the base
    p.poly([(5, 16), (40, 12), (43, 16), (42, 22), (6, 24)], RED)          # the top arm
    p.line([(6, 23), (42, 21)], DRED)
    p.circle(7, 22, 3, DGREY)                                              # the hinge
    for x in (18, 24, 30): p.line([(x, 33), (x + 3, 33)], LGREY); p.dot(x, 32, LGREY); p.dot(x + 3, 32, LGREY)  # staples


def paint_palette(p):
    p.ell((3, 4, 44, 33), WOOD); p.ell((30, 20, 41, 36), BG)               # the palette with its curve cut out
    p.ell((11, 20, 17, 26), BG)                                            # the thumb hole
    for (x, y, c) in ((12, 10, RED), (21, 8, YEL), (30, 10, BLUE), (37, 16, GRN), (23, 17, RED), (20, 26, BLUE)):
        p.circle(x, y, 3, c)                                               # blobs of paint


def easel(p):
    p.line([(12, 34), (21, 2)], WOOD, 2); p.line([(35, 34), (26, 2)], WOOD, 2); p.line([(23, 4), (23, 34)], WOOD, 2)  # the legs
    p.rect((8, 5, 39, 25), WHT)                                            # the canvas
    p.rect((10, 7, 37, 23), LBLUE)                                         # a painted sky
    p.poly([(10, 23), (10, 17), (16, 14), (22, 16), (28, 13), (37, 17), (37, 23)], GRN)  # and hills
    p.circle(31, 10, 2, YEL)                                               # the sun
    p.line([(6, 26), (41, 26)], WOOD, 2)                                   # the ledge


def bookcase(p):
    p.rect((5, 1, 42, 35), WOOD)                                           # the case
    for y0 in (3, 14, 25):                                                 # three shelves of books
        p.rect((7, y0, 40, y0 + 8), BG)
        x = 8
        for k, (w, h, c) in enumerate(((3, 8, RED), (2, 6, BLUE), (4, 8, GRN), (3, 7, YEL), (2, 8, RED), (4, 6, BLUE),
                                       (3, 8, YEL), (2, 7, GRN), (4, 8, RED), (3, 6, BLUE))):
            w = w + (y0 % 2); h = max(5, h - (y0 % 3))
            if x + w > 40: break
            p.rect((x, y0 + 8 - h, x + w - 1, y0 + 8), c); x += w + 1


def report_card(p):
    p.rect((8, 2, 39, 34), WHT)                                            # the card
    p.rect((8, 2, 39, 7), BLUE)                                            # its heading
    for y in (12, 17, 22, 27): p.line([(11, y), (26, y)], GREY)            # the subjects
    p.line([(30, 10), (33, 6 + 4), (36, 10)], RED)                         # an A,
    for y in (15, 20, 25): p.line([(31, y), (35, y)], RED)                 # and more marks
    p.poly(star(34, 30, 4), YEL)                                           # a gold star


def gold_star(p):
    p.poly(star(24, 19, 17), ORG)                                          # the star sticker
    p.poly(star(24, 19, 14), YEL)
    p.circle(20, 17, 1, ORG); p.circle(28, 17, 1, ORG); p.arc((19, 18, 29, 25), 20, 160, ORG)  # its smile
    for (x, y) in ((4, 5), (43, 6), (6, 31), (42, 30)):                    # sparkles
        p.line([(x - 2, y), (x + 2, y)], WHT); p.line([(x, y - 2), (x, y + 2)], WHT)


def flagpole(p):
    p.rect((0, 31, 47, 35), GRN)                                           # the grass
    p.rect((8, 3, 9, 32), GREY); p.circle(8, 2, 2, YEL)                    # the pole and its ball
    p.rect((5, 31, 12, 33), GREY)
    p.poly([(10, 4), (38, 6), (42, 11), (38, 16), (10, 16)], TEAL)         # the school's flag
    p.poly(star(24, 10, 4), YEL)
    p.line([(10, 17), (12, 30)], LGREY)                                    # the rope


def hopscotch(p):
    p.rect((1, 4, 46, 31), DGREY)                                          # the playground
    for x0 in (4, 12, 20, 36):                                             # the single squares
        p.frame((x0, 12, x0 + 7, 23), WHT)
    p.frame((28, 6, 35, 17), WHT); p.frame((28, 18, 35, 29), WHT)          # and the pair
    for (x, n) in ((7, 1), (15, 2), (23, 3), (39, 5)):                     # chalk numbers, as tally marks
        for k in range(n): p.line([(x - n // 2 + k, 16), (x - n // 2 + k, 19)], YEL)
    p.ell((13, 25, 18, 29), ORG)                                           # the stone


def beaker(p):
    p.poly([(12, 4), (35, 4), (33, 33), (14, 33)], LGREY)                  # the glass
    p.poly([(14, 6), (33, 6), (32, 31), (15, 31)], BG)
    p.line([(10, 3), (13, 5)], LGREY, 2)                                   # its spout
    p.poly([(14, 15), (33, 15), (32, 31), (15, 31)], GRN)                  # the green liquid
    for y in (10, 15, 20, 25): p.line([(29, y), (32, y)], GREY)            # the marks
    for (x, y, r) in ((20, 22, 1), (25, 26, 2), (22, 12, 1), (26, 8, 1), (18, 27, 1)): p.circle(x, y, r, WHT)  # bubbles


DRAW = {s: globals()[s.replace('-', '_')] for s in ORDER}


if __name__ == '__main__':
    out = sys.argv[1]
    os.makedirs(out, exist_ok=True)
    for slug in ORDER:
        p = Pic(); DRAW[slug](p); im = p.im
        cols = sorted({c[:3] for c in im.get_flattened_data()})
        near = min(((math.dist(a, b), a, b) for a, b in itertools.combinations(cols, 2)), default=(999, None, None))
        if near[0] < MIN_DISTANCE: sys.exit(f'{slug}: colours {near[1]} and {near[2]} are only {near[0]:.0f} apart')
        im.convert('RGB').save(os.path.join(out, f'school-{slug}.png'))
        print(f'school-{slug}: {NAMES[slug]}, {len(cols)} colours, nearest pair {near[0]:.0f}')

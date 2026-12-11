"""Draws the University theme's levels (LevelSources/university), one pixel per cube.

Twenty-four things of a university, each on a 48 x 36 board over a pale lavender: diploma, lecture hall, lectern,
graduation gown, campus gate, dormitory, student ID card, thesis, Erlenmeyer flask, Bunsen burner, molecule model,
projector screen, laurel wreath, university crest, desk lamp, scientific calculator, whiteboard, campus map, bike rack,
pipette, periodic table, lanyard, noticeboard and college pennant. Drawn from simple shapes only (no outside artwork,
and no real university's name, crest or colours); the levels are played by measured difficulty, not in this order.
The graduation cap, microscope, lab coat, petri dish and goggles are emoji levels already, the telescope a space
thing, the clock tower and the hourglass clocks, the library a building and the easel a school thing: level names
stay unique.

Colours too close together merge into one when a picture is made into a level, so the script stops if any two colours
of a picture are nearer than MIN_DISTANCE (RGB).

    python3 Tools/level-art/draw_university.py LevelSources/university

The pictures are drawn 48 x 36; those whose top row and bottom row are each one colour were then made 48 x 48
by Tools/level-art/pad_to_48x48.py (six rows more above and below): run it again after drawing them.

Needs Pillow.
"""
import itertools, math, os, sys
from PIL import Image, ImageDraw

W, H = 48, 36
MIN_DISTANCE = 40
BG = '#e2def0'                                                             # a pale lavender
NAVY, MAROON, RED, PINK = '#22325e', '#7d1f3a', '#d93a3a', '#f49ac1'
GOLD, YEL, PARCH, ORG = '#d9a521', '#f5c83b', '#f3e2b3', '#f08a24'
WOOD, DWOOD, CORK = '#a8703a', '#6e4520', '#d39a5e'
BLUE, LBLUE, TEAL, PURP = '#3d7bd6', '#9cc7f0', '#2a9d8f', '#7a4fc0'
GRN, DGRN, LGRN, BOARD = '#4cae4f', '#2e6b4a', '#bfe0b0', '#2f5e48'
GREY, LGREY, DGREY, INK, WHT = '#8f98a6', '#c4cad4', '#4f5664', '#262a33', '#ffffff'
ORDER = ['diploma', 'lecture-hall', 'lectern', 'graduation-gown', 'campus-gate', 'dormitory', 'student-id-card',
         'thesis', 'erlenmeyer-flask', 'bunsen-burner', 'molecule-model', 'projector-screen', 'laurel-wreath',
         'university-crest', 'desk-lamp', 'scientific-calculator', 'whiteboard', 'campus-map', 'bike-rack', 'pipette',
         'periodic-table', 'lanyard', 'noticeboard', 'college-pennant']
NAMES = {s: ' '.join(w.capitalize() for w in s.split('-')) for s in ORDER}
NAMES['student-id-card'] = 'Student ID Card'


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


def star(cx, cy, r, k=0.45):
    return [(cx + (r if i % 2 == 0 else r * k) * math.cos(math.radians(-90 + i * 36)),
             cy + (r if i % 2 == 0 else r * k) * math.sin(math.radians(-90 + i * 36))) for i in range(10)]


def diploma(p):
    p.rect((6, 12, 41, 23), PARCH)                                         # the rolled-up paper
    p.ell((2, 12, 9, 23), GOLD); p.ell((4, 14, 7, 21), PARCH)              # its rolled end
    p.ell((38, 12, 45, 23), PARCH)
    p.rect((21, 11, 25, 24), RED)                                          # the ribbon round it
    p.ell((14, 4, 23, 12), RED); p.ell((23, 4, 32, 12), RED); p.circle(23, 10, 2, MAROON)  # the bow
    p.poly([(21, 24), (17, 33), (20, 32), (22, 34), (23, 24)], RED); p.poly([(24, 24), (26, 34), (28, 32), (31, 33), (26, 24)], RED)


def lecture_hall(p):
    p.rect((13, 1, 34, 10), BOARD)                                         # the board at the front
    for y in (4, 7): p.line([(16, y), (31 - (y % 3) * 4, y)], WHT)
    for k in range(4):                                                     # the rising rows of benches
        y = 14 + 5 * k; x0, x1 = 10 - 3 * k, 37 + 3 * k
        p.rect((x0, y, x1, y + 2), WOOD); p.rect((x0, y + 3, x1, y + 3), DWOOD)
    p.line([(23, 13), (23, 35)], BG, 2)                                    # the stairs between them


def lectern(p):
    p.line([(30, 4), (26, 10)], GREY); p.circle(31, 3, 2, GREY)            # the microphone
    p.poly([(9, 9), (38, 9), (40, 14), (7, 14)], WOOD)                     # the sloping top
    p.poly([(12, 7), (24, 7), (25, 10), (11, 10)], WHT)                    # the speech on it
    p.poly([(12, 15), (35, 15), (32, 34), (15, 34)], DWOOD)                # the stand
    p.circle(23, 22, 4, GOLD); p.circle(23, 22, 2, DWOOD)                  # an emblem
    p.rect((10, 34, 37, 35), DWOOD)


def graduation_gown(p):
    p.arc((19, 0, 28, 8), 180, 360, GREY, 2); p.line([(23, 0), (23, 4)], GREY)  # the hanger hook
    p.line([(11, 6), (36, 6)], GREY, 2)                                    # and its bar
    p.poly([(14, 6), (33, 6), (44, 20), (37, 24), (34, 16), (36, 35), (11, 35), (13, 16), (10, 24), (3, 20)], NAVY)  # the gown
    p.poly([(19, 6), (28, 6), (23, 12)], WHT)                              # the collar
    p.poly([(19, 7), (22, 11), (21, 35), (17, 35)], GOLD); p.poly([(28, 7), (25, 11), (26, 35), (30, 35)], GOLD)  # the stole


def campus_gate(p):
    p.rect((0, 32, 47, 35), GRN)                                           # the lawn
    for x0 in (4, 37):                                                     # the stone pillars
        p.rect((x0, 10, x0 + 6, 33), LGREY); p.rect((x0 - 1, 8, x0 + 7, 10), GREY)
        p.circle(x0 + 3, 5, 2, YEL)                                        # their lamps
    p.arc((10, 4, 37, 26), 180, 360, DGREY, 2)                             # the iron arch
    for x in range(13, 36, 3): p.line([(x, 14 if 16 < x < 31 else 16), (x, 32)], DGREY)  # the gates
    p.line([(11, 20), (36, 20)], DGREY); p.line([(23, 14), (23, 32)], DGREY, 2)


def dormitory(p):
    p.poly([(4, 7), (23, 1), (43, 7)], DGREY)                              # the roof
    p.rect((6, 7, 41, 35), MAROON)                                         # the brick building
    for r, y in enumerate(range(10, 30, 6)):                               # rows of windows, a few lit
        for c, x in enumerate(range(9, 40, 6)):
            p.rect((x, y, x + 3, y + 3), YEL if (r * 5 + c) % 4 == 1 else LBLUE)
    p.rect((21, 28, 26, 35), WOOD)                                         # the door


def student_id_card(p):
    p.rrect((3, 5, 44, 31), 3, WHT)                                        # the card
    p.rrect((3, 5, 44, 11), 3, BLUE); p.rect((3, 9, 44, 11), BLUE)         # its band
    p.rect((7, 14, 18, 27), LGREY)                                         # the photo
    p.circle(12, 18, 3, GREY); p.ell((7, 22, 18, 30), GREY); p.rect((7, 28, 18, 30), WHT)
    for y in (16, 19, 22): p.line([(21, y), (39 - (y % 4) * 2, y)], GREY)  # name and number
    for x in range(21, 41, 2): p.line([(x, 25), (x, 28)], INK if x % 4 else GREY)  # the barcode


def thesis(p):
    p.rect((36, 5, 39, 33), WHT)                                           # the pages
    p.rect((9, 3, 36, 33), MAROON)                                         # the hard cover
    p.frame((12, 6, 33, 30), GOLD)                                         # its gold border
    for (y, w) in ((11, 14), (14, 10), (24, 8)): p.line([(23 - w // 2, y), (23 + w // 2, y)], GOLD)  # the gold title


def erlenmeyer_flask(p):
    p.rect((20, 1, 27, 3), DGREY)                                          # the stopper's lip
    p.poly([(20, 3), (27, 3), (27, 12), (40, 33), (7, 33), (20, 12)], LGREY)  # the glass
    p.poly([(22, 4), (25, 4), (25, 13), (37, 31), (10, 31), (22, 13)], BG)
    p.poly([(15, 20), (32, 20), (37, 31), (10, 31)], PURP)                 # the purple liquid
    for (x, y) in ((19, 25), (25, 28), (28, 23), (23, 16), (24, 9)): p.circle(x, y, 1, WHT)  # bubbles
    for y in (16, 22, 27): p.line([(29 - (y - 16) // 3, y), (32 - (y - 16) // 3 + (y - 16) // 2, y)], DGREY)


def bunsen_burner(p):
    p.ell((7, 30, 33, 35), DGREY)                                          # the base
    p.rect((17, 13, 22, 31), GREY); p.rect((16, 23, 23, 26), DGREY)        # the tube and its collar
    p.line([(23, 29), (34, 30), (44, 26), (46, 20)], ORG, 2)               # the gas hose
    p.poly([(19, 0), (24, 9), (23, 12), (16, 12), (15, 9)], BLUE)          # the flame
    p.poly([(19, 4), (21, 9), (20, 12), (18, 12), (17, 9)], LBLUE)


def molecule_model(p):
    for (x, y) in ((8, 6), (39, 7), (10, 30), (37, 29), (24, 4)):          # the sticks
        p.line([(24, 18), (x, y)], LGREY, 2)
    p.circle(24, 18, 7, INK)                                               # the carbon atom
    for (x, y) in ((8, 6), (39, 7), (10, 30)): p.circle(x, y, 4, WHT)      # hydrogens
    p.circle(37, 29, 5, RED); p.circle(24, 4, 3, WHT)                      # an oxygen
    p.circle(21, 15, 1, DGREY)


def projector_screen(p):
    p.rect((4, 1, 43, 4), DGREY)                                           # the roller case
    p.rect((6, 4, 41, 26), WHT)                                            # the screen
    p.line([(10, 7), (28, 7)], GREY)                                       # the slide's title
    for (x, h, c) in ((11, 8, BLUE), (17, 12, ORG), (23, 6, BLUE), (29, 14, ORG), (35, 10, BLUE)):
        p.rect((x, 23 - h, x + 3, 23), c)                                  # a bar chart
    p.line([(23, 26), (23, 33)], GREY, 2)                                  # the tripod
    p.line([(23, 33), (15, 35)], GREY); p.line([(23, 33), (31, 35)], GREY)


def laurel_wreath(p):
    for side in (-1, 1):                                                   # two curved branches
        for k in range(9):
            x, y = 24 - side * 14 * math.sin(math.radians(k * 19 - 10)), 31 - 14 * (1 - math.cos(math.radians(k * 19 - 10)))
            p.ell((x - 3, y - 2, x + 3, y + 2), GRN if k % 2 else DGRN)
    p.arc((10, 3, 38, 33), 100, 260, DGRN, 1); p.arc((10, 3, 38, 33), 280, 80, DGRN, 1)
    p.poly([(20, 30), (24, 33), (28, 30), (29, 35), (24, 33), (19, 35)], RED)  # the ribbon


def university_crest(p):
    p.poly([(9, 2), (38, 2), (38, 18), (23, 33), (9, 18)], GOLD)           # the shield's gold rim
    p.poly([(11, 4), (36, 4), (36, 17), (23, 30), (11, 17)], NAVY)
    p.poly(star(23, 9, 4), GOLD)                                           # a star
    p.poly([(14, 16), (23, 14), (32, 16), (32, 23), (23, 21), (14, 23)], WHT)  # an open book
    p.line([(23, 14), (23, 21)], NAVY)
    p.poly([(4, 28), (14, 26), (33, 26), (43, 28), (40, 31), (43, 34), (33, 32), (14, 32), (4, 34), (7, 31)], MAROON)  # the banner


def desk_lamp(p):
    p.rect((0, 31, 47, 35), WOOD)                                          # the desk
    p.ell((6, 28, 18, 32), DGREY)                                          # the lamp's base
    p.line([(12, 29), (19, 14)], GREY, 2); p.line([(19, 14), (30, 8)], GREY, 2)  # its arms
    p.circle(19, 14, 2, DGREY)
    p.poly([(28, 5), (34, 3), (41, 14), (32, 17)], TEAL)                   # the shade
    p.poly([(33, 17), (40, 15), (46, 31), (27, 31)], YEL)                  # the light on the desk


def scientific_calculator(p):
    p.rrect((11, 1, 36, 35), 3, DGREY)                                     # the calculator
    p.rect((14, 4, 33, 10), LGRN)                                          # its screen
    for x in range(22, 33, 3): p.line([(x, 6), (x, 8)], INK); p.dot(x + 1, 6, INK); p.dot(x + 1, 8, INK)
    for r in range(5):                                                     # its keys
        for c in range(4):
            p.rect((14 + c * 5, 13 + r * 4, 16 + c * 5, 15 + r * 4), ORG if c == 3 else GREY)


def whiteboard(p):
    p.rect((2, 2, 45, 29), GREY); p.rect((4, 4, 43, 27), WHT)              # the board
    p.line([(8, 6), (8, 25), (26, 25)], INK)                               # the axes
    p.line([(9 + i, 7 + int((i - 8) ** 2 / 4)) for i in range(17)], BLUE)  # a parabola
    for y in (8, 13, 18): p.line([(30, y), (40 - (y % 3) * 2, y)], RED)    # some sums
    p.line([(31, 22), (34, 22)], RED); p.line([(32, 21), (32, 23)], RED)
    p.rect((14, 30, 34, 31), GREY)                                         # the tray
    p.rect((17, 29, 21, 29), BLUE); p.rect((25, 29, 29, 29), RED)          # two markers


def campus_map(p):
    p.rect((2, 2, 45, 33), PARCH)                                          # the map
    p.rect((4, 4, 20, 15), GRN); p.rect((24, 18, 43, 31), GRN)             # the lawns
    p.line([(2, 25), (12, 22), (18, 31), (24, 33)], LBLUE, 2)              # the river
    for (x, y, w, h) in ((24, 5, 8, 5), (35, 4, 8, 8), (6, 18, 7, 5), (28, 22, 6, 6)): p.rect((x, y, x + w, y + h), MAROON)  # buildings
    p.circle(39, 21, 3, RED); p.circle(39, 21, 1, PARCH); p.poly([(37, 23), (41, 23), (39, 27)], RED)  # you are here


def bike_rack(p):
    p.rect((0, 31, 47, 35), GREY)                                          # the pavement
    for x in (6, 18, 30, 42): p.arc((x - 4, 14, x + 4, 30), 180, 360, DGREY, 2); p.line([(x - 4, 22), (x - 4, 31)], DGREY, 2); p.line([(x + 4, 22), (x + 4, 31)], DGREY, 2)  # the hoops
    p.ring((10, 19, 22, 31), INK, 2); p.ring((26, 19, 38, 31), INK, 2)     # a bicycle's wheels
    p.line([(16, 25), (22, 17), (32, 17), (32, 25), (22, 25), (22, 17)], BLUE, 2)  # its frame
    p.line([(22, 17), (20, 13)], BLUE, 2); p.line([(18, 13), (23, 13)], INK, 2)  # the saddle
    p.line([(32, 17), (33, 12)], BLUE, 2); p.line([(31, 12), (36, 12)], INK, 2)  # the handlebar


def pipette(p):
    p.line([(10, 4), (36, 28)], LGREY, 4)                                  # the glass tube
    p.line([(12, 6), (34, 26)], WHT, 1)
    for k in range(4, 22, 4): p.line([(10 + k, 4 + k - 2), (10 + k - 2, 4 + k)], DGREY)  # its marks
    p.ell((3, 0, 13, 9), RED)                                              # the bulb
    p.line([(36, 28), (40, 32)], LGREY, 2)                                 # the tip
    p.ell((40, 31, 44, 36), BLUE)                                          # a drop


def periodic_table(p):
    x0, y0 = 2, 3
    def cell(c, r, col, dy=0): p.rect((x0 + c * 3, y0 + r * 3 + dy, x0 + c * 3 + 1, y0 + r * 3 + 1 + dy), col)
    cols = lambda c: ORG if c < 2 else BLUE if c < 10 else GRN if c < 14 else PURP
    cell(0, 0, ORG); cell(14, 0, PURP)
    for r in (1, 2):
        for c in list(range(2)) + list(range(10, 15)): cell(c, r, cols(c))
    for r in range(3, 7):
        for c in range(15): cell(c, r, cols(c))
    for r in (8, 9):                                                       # the two rows set apart
        for c in range(2, 13): cell(c, r, YEL, -1)


def lanyard(p):
    p.line([(8, 0), (21, 18)], BLUE, 3); p.line([(39, 0), (26, 18)], BLUE, 3)  # the strap
    p.rect((21, 17, 26, 21), GREY)                                         # the clip
    p.rrect((14, 21, 33, 35), 2, WHT)                                      # the key card
    p.rect((17, 24, 23, 31), LGREY)                                        # its photo
    for y in (25, 28): p.line([(25, y), (30, y)], GREY)


def noticeboard(p):
    p.rect((2, 2, 45, 33), WOOD); p.rect((4, 4, 43, 31), CORK)             # the frame and the cork
    for (x, y, w, h, c) in ((7, 7, 10, 12, WHT), (20, 6, 9, 9, YEL), (32, 8, 8, 11, WHT), (10, 21, 12, 8, WHT), (27, 20, 7, 7, YEL)):
        p.rect((x, y, x + w, y + h), c)                                    # notes and posters
        p.circle(x + w // 2, y + 1, 1, RED)                                # pinned up
    for y in (11, 14, 17): p.line([(9, y), (15, y)], CORK); p.line([(34, y + 2), (38, y + 2)], CORK)


def college_pennant(p):
    p.rect((3, 3, 5, 35), WOOD)                                            # the stick
    p.poly([(6, 4), (45, 15), (6, 26)], MAROON)                            # the pennant
    p.poly([(6, 4), (11, 5), (11, 25), (6, 26)], WHT)                      # its white edge
    p.poly(star(21, 15, 5), GOLD)                                          # and a gold star


DRAW = {s: globals()[s.replace('-', '_')] for s in ORDER}


if __name__ == '__main__':
    out = sys.argv[1]
    os.makedirs(out, exist_ok=True)
    for slug in ORDER:
        p = Pic(); DRAW[slug](p); im = p.im
        cols = sorted({c[:3] for c in im.get_flattened_data()})
        near = min(((math.dist(a, b), a, b) for a, b in itertools.combinations(cols, 2)), default=(999, None, None))
        if near[0] < MIN_DISTANCE: sys.exit(f'{slug}: colours {near[1]} and {near[2]} are only {near[0]:.0f} apart')
        im.convert('RGB').save(os.path.join(out, f'uni-{slug}.png'))
        print(f'uni-{slug}: {NAMES[slug]}, {len(cols)} colours, nearest pair {near[0]:.0f}')

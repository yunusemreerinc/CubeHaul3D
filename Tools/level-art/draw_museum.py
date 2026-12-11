"""Draws the Museum theme's levels (LevelSources/museum), one pixel per cube.

Twenty-four things of a museum, each on a 48 x 36 board over a pale mauve gallery wall: suit of armor, sarcophagus,
velvet rope, audio guide, mosaic, tapestry, cave painting, meteorite, insect collection, Foucault pendulum, hanging
mobile, Ionic column, cuneiform tablet, scarab amulet, hieroglyphs, trilobite, astrolabe, armillary sphere, spinning
wheel, weaving loom, sextant, Tesla coil, gallery bench and gramophone. Drawn from simple shapes only (no outside
artwork, no museum's name, logo or emblem, no copy of a real work of art); the levels are played by measured
difficulty, not in this order. The amphora, the admission tickets, the framed picture, the treasure chest and the
mirror are emojis already, the mummy and the skeleton Halloween sights, the ammonite a dinosaur thing, the Greek temple
and the triumphal arch structures of architecture, the museum a building, the pocket watch a clock, the music box a
gift, the easel a school thing, the bicycle a land vehicle and the pendulum ride a fairground sight: level names stay
unique.

Colours too close together merge into one when a picture is made into a level, so the script stops if any two colours
of a picture are nearer than MIN_DISTANCE (RGB).

    python3 Tools/level-art/draw_museum.py LevelSources/museum

The pictures are drawn 48 x 36; those whose top row and bottom row are each one colour were then made 48 x 48
by Tools/level-art/pad_to_48x48.py (six rows more above and below): run it again after drawing them.

Needs Pillow.
"""
import itertools, math, os, sys
from PIL import Image, ImageDraw

W, H = 48, 36
MIN_DISTANCE = 40
BG = '#e6dce6'                                                             # a pale mauve gallery wall
WOOD, DWOOD, LWOOD = '#a0673a', '#5e3a1e', '#d8a86b'
RED, DRED, ORG, DORG, YEL, GOLD = '#c0392b', '#7a1f17', '#e9822f', '#a8501a', '#f2c230', '#d4a017'
BLUE, LBLUE, NAVY, TEAL = '#2f6db5', '#8fbfe8', '#22325e', '#2a9d8f'
GRN, PURP = '#3f9a52', '#7a4fc0'
GREY, DGREY, INK, WHT, CREAM = '#8f98a6', '#4f5664', '#262a33', '#ffffff', '#fbe4a0'
ORDER = ['suit-of-armor', 'sarcophagus', 'velvet-rope', 'audio-guide', 'mosaic', 'tapestry', 'cave-painting',
         'meteorite', 'insect-collection', 'foucault-pendulum', 'hanging-mobile', 'ionic-column', 'cuneiform-tablet',
         'scarab-amulet', 'hieroglyphs', 'trilobite', 'astrolabe', 'armillary-sphere', 'spinning-wheel', 'weaving-loom',
         'sextant', 'tesla-coil', 'gallery-bench', 'gramophone']
NAMES = {s: ' '.join(w.capitalize() for w in s.split('-')) for s in ORDER}
NAMES.update({'suit-of-armor': 'Suit of Armor'})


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


def suit_of_armor(p):
    p.rect((12, 34, 35, 35), WOOD)                                         # the plinth
    p.rrect((19, 2, 28, 11), 3, GREY); p.line([(20, 7), (27, 7)], DGREY)   # the helmet and its visor slit
    p.poly([(22, 2), (26, 2), (29, 0), (21, 0)], RED)                      # the plume
    p.ell((11, 11, 18, 17), DGREY); p.ell((29, 11, 36, 17), DGREY)         # the shoulder plates
    p.poly([(16, 12), (31, 12), (30, 22), (17, 22)], GREY)                 # the breastplate
    p.line([(23, 13), (23, 21)], DGREY)
    p.rect((12, 16, 15, 25), GREY); p.rect((32, 16, 35, 25), GREY)         # the arms
    p.rect((12, 26, 15, 28), DGREY); p.rect((32, 26, 35, 28), DGREY)       # the gauntlets
    p.rect((17, 22, 30, 23), DGREY)                                        # the belt
    p.rect((18, 24, 22, 31), GREY); p.rect((25, 24, 29, 31), GREY)         # the legs
    p.rect((19, 27, 21, 28), DGREY); p.rect((26, 27, 28, 28), DGREY)       # the knees
    p.rect((16, 32, 22, 33), DGREY); p.rect((25, 32, 31, 33), DGREY)       # the feet


def sarcophagus(p):
    p.poly([(16, 9), (31, 9), (29, 34), (18, 34)], GOLD)                   # the case
    p.ell((16, 1, 31, 16), GOLD)                                           # its head
    for x in (16, 30): p.rect((x, 9, x + 1, 21), BLUE)                     # the striped headdress
    for y in (10, 13, 16, 19): p.line([(16, y), (17, y)], GOLD); p.line([(30, y), (31, y)], GOLD)
    p.ell((19, 4, 28, 14), LWOOD)                                          # the face
    p.dot(21, 8, INK); p.dot(26, 8, INK); p.line([(22, 11), (25, 11)], INK)
    p.rect((22, 14, 25, 16), BLUE)                                         # the beard
    for y in (19, 24, 29): p.rect((18, y, 29, y + 1), BLUE)                # the bands
    p.poly([(19, 20), (28, 20), (23, 23)], LWOOD)                          # the crossed hands


def velvet_rope(p):
    p.rect((0, 30, 47, 35), WOOD)                                          # the floor
    for x in range(0, 48, 8): p.line([(x, 30), (x, 35)], DWOOD)
    for x in (9, 38):
        p.rect((x - 1, 10, x + 1, 29), GOLD); p.circle(x, 9, 2, GOLD)      # the stanchions
        p.ell((x - 4, 28, x + 4, 31), GOLD)
    p.arc((9, 4, 38, 22), 0, 180, RED, 2)                                  # the rope between them
    p.arc((-20, 4, 9, 22), 0, 90, RED, 2); p.arc((38, 4, 67, 22), 90, 180, RED, 2)


def audio_guide(p):
    p.rrect((12, 2, 28, 33), 3, DGREY)                                     # the handset
    p.rect((15, 5, 25, 12), LBLUE)                                         # its screen
    p.rect((17, 7, 23, 8), WHT); p.rect((17, 10, 21, 10), WHT)             # the stop's number
    for x in (15, 19, 23):
        for y in (15, 19, 23, 27): p.rect((x, y, x + 2, y + 2), WHT)       # the keypad
    p.arc((30, 6, 46, 26), 180, 360, BLUE, 2)                              # the headphones
    p.rrect((29, 15, 33, 23), 1, BLUE); p.rrect((43, 15, 47, 23), 1, BLUE)
    p.line([(31, 24), (31, 30), (28, 30)], BLUE)                           # the cord


def mosaic(p):
    p.rect((5, 0, 42, 34), DGREY)                                          # the grout
    for i in range(12):
        for j in range(11):
            d = abs(i - 5.5) + abs(j - 5)
            c = RED if d < 2 else GOLD if d < 4 else BLUE if d < 6 else CREAM  # a star of tiles
            if i in (0, 11) or j in (0, 10): c = RED if (i + j) % 2 else GOLD  # the border
            x, y = 6 + i * 3, 1 + j * 3
            p.rect((x, y, x + 1, y + 1), c)


def tapestry(p):
    p.rect((5, 2, 42, 3), DWOOD); p.circle(5, 2, 1, DWOOD); p.circle(42, 2, 1, DWOOD)  # the rod
    p.rect((9, 4, 38, 31), RED)                                            # the cloth
    p.frame((9, 4, 38, 31), GOLD, 2)                                       # its border
    p.ell((15, 8, 32, 22), GRN)                                            # a tree
    p.rect((22, 21, 25, 28), GOLD); p.line([(12, 28), (35, 28)], GRN)
    for x, y in ((18, 12), (27, 13), (22, 17), (25, 10)): p.dot(x, y, GOLD)  # its fruit
    for x in range(10, 38, 2): p.line([(x, 32), (x, 34)], GOLD)            # the fringe


def cave_painting(p):
    p.rrect((1, 2, 46, 33), 7, LWOOD)                                      # the rock
    p.line([(4, 26), (12, 29), (20, 27)], WOOD); p.line([(30, 6), (38, 9), (44, 7)], WOOD)  # cracks
    p.ell((10, 9, 30, 21), DRED)                                           # a great beast
    p.ell((26, 7, 34, 15), DRED); p.poly([(33, 8), (37, 5), (34, 10)], INK)  # its head and horn
    for x in (13, 17, 24, 28): p.line([(x, 20), (x, 25)], DRED)            # its legs
    p.line([(10, 13), (6, 17)], DRED)                                      # its tail
    for x in (8, 38):                                                      # two hunters
        p.circle(x, 24, 1, INK); p.line([(x, 25), (x, 29)], INK)
        p.line([(x - 2, 31), (x, 29), (x + 2, 31)], INK); p.line([(x - 2, 26), (x + 2, 27)], INK)
    p.line([(36, 30), (42, 18)], INK)                                      # a spear
    p.rect((39, 25, 42, 28), DRED)                                         # a handprint
    for x in (39, 40, 41, 42): p.line([(x, 22 + (x % 2)), (x, 25)], DRED)
    p.line([(37, 27), (38, 26)], DRED)


def meteorite(p):
    p.rect((14, 27, 33, 35), WHT)                                          # the pedestal
    p.rect((19, 30, 28, 32), GOLD)                                         # its label plate
    p.poly([(11, 15), (17, 6), (28, 3), (37, 9), (38, 19), (31, 26), (16, 26)], DGREY)  # the stone
    for (a, b, c, d) in ((15, 12, 19, 16), (26, 15, 31, 20), (21, 20, 25, 23), (30, 7, 33, 10)):
        p.ell((a, b, c, d), INK)                                           # its pits
    p.line([(19, 6), (27, 4)], GREY); p.line([(34, 11), (36, 17)], GREY)   # the bright metal showing
    p.rect((22, 9, 24, 10), GREY)


def insect_collection(p):
    p.rect((3, 2, 44, 33), DWOOD)                                          # the case
    p.rect((5, 4, 42, 31), CREAM)
    for k, (x, y) in enumerate(((11, 10), (23, 10), (35, 10), (11, 24), (23, 24), (35, 24))):
        if k % 2 == 0:                                                     # a butterfly
            c = BLUE if k != 2 else ORG
            p.ell((x - 6, y - 5, x, y + 1), c); p.ell((x, y - 5, x + 6, y + 1), c)
            p.ell((x - 4, y, x, y + 4), c); p.ell((x, y, x + 4, y + 4), c)
            p.line([(x, y - 4), (x, y + 4)], DWOOD)
        else:                                                              # a beetle
            p.ell((x - 3, y - 4, x + 3, y + 5), GRN if k != 3 else ORG)
            p.circle(x, y - 5, 1, DWOOD)
            for dy in (-2, 1, 3): p.line([(x - 5, y + dy), (x + 5, y + dy)], DWOOD)
            p.ell((x - 3, y - 4, x + 3, y + 5), GRN if k != 3 else ORG)
            p.line([(x, y - 3), (x, y + 4)], DWOOD)


def foucault_pendulum(p):
    p.ell((3, 25, 44, 35), WHT)                                            # the floor dial
    p.ring((9, 27, 38, 33), GREY)
    for k in range(16):                                                    # the pins round it
        a = k * math.pi / 8
        p.rect((round(23.5 + 16 * math.cos(a)), round(30 + 4 * math.sin(a))) * 2, RED)
    p.line([(23, 0), (26, 22)], DGREY)                                     # the wire, swinging
    p.circle(26, 24, 4, GOLD)                                              # the bob
    p.dot(25, 22, WHT); p.line([(26, 28), (26, 29)], DGREY)


def hanging_mobile(p):
    p.line([(28, 0), (28, 5)], INK)
    p.line([(10, 7), (44, 4)], INK); p.line([(44, 4), (44, 9)], INK); p.circle(44, 12, 3, BLUE)
    p.line([(10, 7), (10, 12)], INK); p.line([(2, 14), (26, 12)], INK)
    p.line([(2, 14), (2, 18)], INK); p.circle(3, 21, 3, YEL)
    p.line([(26, 12), (26, 18)], INK); p.line([(15, 19), (38, 21)], INK)
    p.line([(15, 19), (15, 22)], INK); p.circle(15, 26, 4, RED)
    p.line([(38, 21), (38, 23)], INK); p.circle(38, 28, 5, INK)
    p.poly([(30, 9), (36, 8), (33, 14)], RED); p.line([(33, 6), (33, 9)], INK)  # a little triangle


def ionic_column(p):
    p.rect((9, 33, 38, 35), GREY); p.rect((11, 30, 36, 32), WHT)           # the plinth and the base
    p.rect((14, 10, 33, 29), WHT)                                          # the shaft
    for x in (17, 20, 23, 26, 29): p.line([(x, 11), (x, 28)], GREY)        # its flutes
    p.rect((31, 10, 33, 29), DGREY)                                        # its shade
    p.rect((12, 6, 35, 9), WHT); p.rect((8, 3, 39, 5), WHT)                # the capital
    p.ring((5, 4, 15, 14), GREY, 2); p.ring((32, 4, 42, 14), GREY, 2)      # the volutes
    p.ell((9, 8, 11, 10), GREY); p.ell((36, 8, 38, 10), GREY)
    p.rect((20, 33, 27, 34), GOLD)                                         # the label


def cuneiform_tablet(p):
    p.rrect((12, 5, 40, 34), 3, WOOD)                                      # its shadow side
    p.rrect((9, 3, 38, 32), 3, LWOOD)                                      # the clay tablet
    p.poly([(31, 3), (38, 3), (38, 9)], WOOD)                              # a chipped corner
    p.poly([(32, 2), (39, 2), (39, 9)], BG)
    for r, y in enumerate(range(7, 30, 4)):
        p.line([(11, y + 2), (36, y + 2)], WOOD)                           # the ruled lines
        for k, x in enumerate(range(12 + (r % 2) * 2, 34, 4)):
            if (k * 7 + r * 3) % 5 == 4: continue
            if (k + r) % 3 == 0: p.poly([(x, y - 1), (x + 2, y - 1), (x + 1, y + 1)], DWOOD)  # a wedge down
            else: p.poly([(x, y - 1), (x + 2, y), (x, y + 1)], DWOOD)      # a wedge across


def scarab_amulet(p):
    p.poly([(17, 15), (2, 9), (1, 14), (4, 19), (17, 23)], GOLD)           # the outspread wings
    p.poly([(30, 15), (45, 9), (46, 14), (43, 19), (30, 23)], GOLD)
    for y in (12, 15, 18): p.line([(5, y), (16, y + 3)], NAVY); p.line([(42, y), (31, y + 3)], NAVY)
    p.ell((16, 12, 31, 32), TEAL)                                          # the beetle
    p.ell((19, 6, 28, 14), TEAL)                                           # its head
    p.line([(23, 14), (23, 31)], NAVY); p.line([(16, 18), (31, 18)], NAVY)
    p.circle(23, 3, 2, RED)                                                # the sun disc it rolls
    for y in (20, 25): p.line([(16, y), (13, y + 3)], NAVY); p.line([(31, y), (34, y + 3)], NAVY)


def hieroglyphs(p):
    p.rect((3, 1, 44, 34), LWOOD)                                          # the sandstone wall
    for x in (13, 24, 35): p.line([(x, 2), (x, 33)], DWOOD)                # the column lines
    p.frame((3, 1, 44, 34), DWOOD)
    # column one: a bird, water and a sun
    p.ell((5, 4, 11, 9), BLUE); p.circle(10, 4, 2, BLUE); p.line([(7, 9), (7, 12)], DWOOD); p.line([(10, 9), (10, 12)], DWOOD)
    for y in (15, 18): p.line([(5, y + 1), (6, y), (7, y + 1), (8, y), (9, y + 1), (10, y), (11, y + 1)], BLUE)
    p.circle(8, 26, 3, RED); p.dot(8, 26, DWOOD)
    # column two: a reed, an eye and a hand
    p.ell((17, 3, 21, 12), RED); p.line([(19, 12), (19, 14)], DWOOD)
    p.ell((15, 17, 22, 21), DWOOD); p.ell((17, 18, 20, 20), LWOOD); p.dot(18, 19, DWOOD); p.line([(17, 22), (16, 24)], DWOOD)
    p.rect((15, 27, 21, 29), BLUE); p.rect((21, 26, 22, 27), BLUE)
    # column three: a snake, a loaf and a basket
    p.line([(26, 6), (28, 4), (30, 6), (32, 4), (33, 6)], DWOOD); p.circle(33, 6, 1, DWOOD)
    p.poly([(26, 15), (33, 15), (31, 12), (28, 12)], RED)
    p.arc((26, 19, 33, 29), 0, 180, BLUE, 2)
    # column four: a lion lying down, two strokes and a water jar
    p.ell((37, 4, 43, 9), RED); p.circle(37, 5, 2, RED); p.line([(43, 6), (43, 4)], RED)
    p.line([(39, 14), (39, 19)], DWOOD); p.line([(41, 14), (41, 19)], DWOOD)
    p.ell((37, 23, 43, 30), BLUE); p.rect((39, 21, 41, 23), BLUE)


def trilobite(p):
    p.rrect((4, 2, 43, 33), 5, GREY)                                       # the stone slab
    p.ell((12, 3, 35, 14), WOOD)                                           # the head shield
    p.ell((16, 8, 31, 31), WOOD)                                           # the body
    p.poly([(20, 30), (27, 30), (23, 34)], WOOD)                           # the tail
    p.rect((21, 7, 26, 29), LWOOD)                                         # the middle lobe
    for y in range(14, 30, 2): p.line([(16, y), (31, y)], DWOOD)           # the segments
    p.ell((15, 6, 18, 9), DWOOD); p.ell((29, 6, 32, 9), DWOOD)             # the eyes
    p.line([(12, 11), (9, 18)], WOOD); p.line([(35, 11), (38, 18)], WOOD)  # the cheek spines


def astrolabe(p):
    p.ring((21, 0, 27, 6), GOLD, 2)                                        # the hanging ring
    p.circle(24, 20, 15, GOLD)                                             # the brass disc
    p.circle(24, 20, 12, CREAM)                                            # the plate
    p.ring((14, 10, 34, 30), DWOOD); p.ring((18, 12, 32, 26), DWOOD)       # the rete's circles
    for a in range(0, 360, 30):                                            # the hour marks on the rim
        x, y = 24 + 14 * math.cos(math.radians(a)), 20 + 14 * math.sin(math.radians(a))
        p.dot(round(x), round(y), DWOOD)
    for (x, y) in ((17, 16), (30, 15), (27, 27), (19, 25)): p.line([(24, 20), (x, y)], DWOOD)  # star pointers
    p.line([(11, 29), (37, 11)], INK, 2)                                   # the rule
    p.circle(24, 20, 1, INK)


def armillary_sphere(p):
    p.ell((15, 32, 33, 35), DWOOD); p.rect((23, 29, 25, 32), DWOOD)        # the stand
    p.ring((9, 2, 39, 30), GOLD, 2)                                        # the meridian ring
    p.ring((9, 12, 39, 20), GOLD, 2)                                       # the equator
    p.ring((18, 2, 30, 30), GOLD)                                          # the colure
    p.line([(11, 23), (37, 9)], BLUE, 2)                                   # the ecliptic band, edge on
    p.line([(17, 1), (31, 31)], DWOOD)                                     # the axis
    p.circle(24, 16, 3, BLUE)                                              # the earth inside


def spinning_wheel(p):
    p.ring((17, 1, 45, 29), WOOD, 2)                                       # the wheel
    for a in range(0, 180, 30):
        c, s = math.cos(math.radians(a)), math.sin(math.radians(a))
        p.line([(31 - 13 * c, 15 - 13 * s), (31 + 13 * c, 15 + 13 * s)], WOOD)  # its spokes
    p.circle(31, 15, 2, DWOOD)                                             # the hub
    p.rect((3, 24, 36, 26), WOOD)                                          # the bench
    for x0, x1 in ((6, 3), (33, 36), (27, 31), (12, 9)): p.line([(x0, 26), (x1, 34)], DWOOD)  # its legs
    p.line([(28, 16), (31, 25)], DWOOD); p.line([(34, 16), (31, 25)], DWOOD)  # the uprights
    p.line([(3, 13), (17, 13)], DWOOD)                                     # the spindle
    p.ell((7, 10, 13, 16), CREAM)                                          # the bobbin
    p.ell((0, 17, 7, 24), RED)                                             # a ball of yarn


def weaving_loom(p):
    p.rect((6, 2, 8, 35), DWOOD); p.rect((39, 2, 41, 35), DWOOD)           # the posts
    p.rect((6, 2, 41, 4), DWOOD); p.rect((6, 30, 41, 32), DWOOD)           # the beams
    for x in range(10, 38, 2): p.line([(x, 5), (x, 29)], CREAM)            # the warp
    for k, y in enumerate(range(20, 30, 2)):
        p.rect((10, y, 37, y + 1), RED if k % 2 == 0 else BLUE)            # the cloth woven so far
    p.rect((10, 26, 37, 27), CREAM)
    p.poly([(11, 15), (34, 15), (37, 16), (34, 17), (11, 17), (8, 16)], WOOD)  # the shuttle
    p.line([(10, 10), (37, 10)], WOOD)                                     # the heddle bar


def sextant(p):
    p.arc((6, -10, 42, 34), 30, 150, GOLD, 3)                              # the graduated arc
    p.line([(24, 2), (39, 23)], GOLD, 2); p.line([(24, 2), (9, 23)], GOLD, 2)  # the frame
    p.line([(15, 14), (33, 14)], GOLD)
    p.line([(24, 3), (28, 33)], DWOOD, 2)                                  # the index arm
    p.rect((12, 9, 30, 12), DGREY)                                         # the telescope
    p.rect((22, 0, 27, 4), LBLUE); p.rect((32, 7, 35, 12), LBLUE)          # the mirrors
    p.rrect((38, 13, 42, 26), 2, WOOD)                                     # the handle


def tesla_coil(p):
    p.rect((15, 28, 32, 35), DGREY)                                        # the base
    p.rect((20, 11, 27, 27), ORG)                                          # the coil
    for y in range(12, 27, 2): p.line([(20, y), (27, y)], DORG)            # its windings
    p.ell((11, 4, 36, 11), GREY)                                           # the torus
    p.line([(12, 7), (7, 3), (9, 9), (2, 6)], PURP)                        # the sparks
    p.line([(35, 7), (40, 2), (38, 9), (46, 5)], PURP)
    p.line([(24, 4), (22, 0)], PURP); p.line([(33, 10), (41, 15), (38, 18), (45, 21)], PURP)


def gallery_bench(p):
    p.rect((0, 26, 47, 35), WOOD)                                          # the floor
    p.rect((14, 2, 33, 15), GOLD)                                          # a framed painting on the wall
    p.rect((16, 4, 31, 13), LBLUE); p.rect((16, 10, 31, 13), RED)
    p.rect((6, 18, 41, 21), RED)                                           # the bench's cushion
    p.rect((8, 22, 9, 31), DGREY); p.rect((38, 22, 39, 31), DGREY)         # its legs
    p.rect((6, 22, 41, 22), DGREY)


def gramophone(p):
    p.rect((6, 22, 30, 33), WOOD)                                          # the cabinet
    p.rect((8, 25, 28, 30), DORG)
    p.ell((5, 19, 31, 24), DGREY)                                          # the turntable
    p.ell((9, 19, 27, 23), INK)                                            # the record
    p.line([(30, 27), (34, 27), (34, 30)], DGREY)                          # the crank
    p.poly([(16, 20), (19, 22), (34, 13), (30, 8)], GOLD)                  # the horn's neck
    p.ell((27, 0, 46, 18), GOLD)                                           # its bell
    p.ell((31, 3, 43, 15), DORG)


DRAW = {s: globals()[s.replace('-', '_')] for s in ORDER}


if __name__ == '__main__':
    out = sys.argv[1]
    os.makedirs(out, exist_ok=True)
    for slug in ORDER:
        p = Pic(); DRAW[slug](p); im = p.im
        cols = sorted({c[:3] for c in im.get_flattened_data()})
        near = min(((math.dist(a, b), a, b) for a, b in itertools.combinations(cols, 2)), default=(999, None, None))
        if near[0] < MIN_DISTANCE: sys.exit(f'{slug}: colours {near[1]} and {near[2]} are only {near[0]:.0f} apart')
        im.convert('RGB').save(os.path.join(out, f'mus-{slug}.png'))
        print(f'mus-{slug}: {NAMES[slug]}, {len(cols)} colours, nearest pair {near[0]:.0f}')

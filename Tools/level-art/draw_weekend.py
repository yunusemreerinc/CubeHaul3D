"""Draws the Weekend theme's levels (LevelSources/weekend), one pixel per cube.

Twenty-four ways to spend a day off, each on a 48 x 36 board where the pale lemon of the theme is the daylight, or, at
night, the light of a lamp, a window or a screen: a long breakfast, movie night, an afternoon nap, a walk by the sea,
game night, the tea garden, a gardening day, a concert, a pajama day, karaoke night, coffee fortune telling, a forest
hike, birdwatching, sleeping in, coffee on the balcony, a street festival, meeting friends, a visit to the animal
shelter, the flea market, a rainy day in, a beach clean-up, tea time, planting a tree and the family's Sunday dinner.
Drawn from simple shapes only; no brands, no real people and no writing. The levels are played by measured difficulty,
not in this order.

Colours too close together merge into one when a picture is made into a level, so the script stops if any two colours
of a picture are nearer than MIN_DISTANCE (RGB), and if a picture has more than MAX_COLOURS colours.

    python3 Tools/level-art/draw_weekend.py LevelSources/weekend

The pictures are drawn 48 x 36; those whose top row and bottom row are each one colour were then made 48 x 48
by Tools/level-art/pad_to_48x48.py (six rows more above and below): run it again after drawing them.

Needs Pillow.
"""
import itertools, math, os, sys
from PIL import Image, ImageDraw

W, H = 48, 36
MIN_DISTANCE = 40
MAX_COLOURS = 6
BG = '#fbf0b8'                                                             # pale lemon
INK, SLATE, GREY, WHT = '#2a2838', '#667089', '#a8b1c1', '#ffffff'
RED, ORG, YEL, GRN = '#d8394a', '#ee8433', '#f3b61f', '#46a758'
DGRN, TEAL, SKY, BLUE = '#1f6b45', '#1f9a94', '#7ac6ea', '#2f73c9'
NAVY, PURP, PINK, SKIN, BRN = '#28356e', '#8156c0', '#e8739f', '#dd9b6d', '#7c4b2e'

ORDER = ['long-breakfast', 'movie-night', 'afternoon-nap', 'seaside-walk', 'game-night', 'tea-garden', 'gardening-day',
         'concert', 'pajama-day', 'karaoke-night', 'coffee-fortune', 'forest-hike', 'birdwatching', 'sleeping-in',
         'balcony-coffee', 'street-festival', 'friends-meetup', 'shelter-visit', 'flea-market', 'rainy-day-in',
         'beach-cleanup', 'tea-time', 'tree-planting', 'family-sunday-dinner']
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
    def chord(self, box, a, b, c): self.d.chord(box, a, b, fill=rgb(c))
    def pie(self, box, a, b, c): self.d.pieslice(box, a, b, fill=rgb(c))
    def dot(self, x, y, c): self.d.point((x, y), fill=rgb(c))
    def circle(self, x, y, r, c): self.ell((x - r, y - r, x + r, y + r), c)


def sky(p, c): p.rect((0, 0, 47, 35), c)                                    # the whole board, for a night


def walker(p, x, y, top, legs, hair, skin=SKIN, step=1):                   # someone 5 wide and 16 high, x, y the head's corner
    p.rect((x, y, x + 4, y + 4), skin); p.rect((x, y, x + 4, y + 1), hair)
    p.rect((x, y + 5, x + 4, y + 10), top)
    p.rect((x - step, y + 11, x + 1, y + 15), legs); p.rect((x + 3, y + 11, x + 4 + step, y + 15), legs)


def bust(p, cx, cy, top, hair, skin=SKIN, r=3):                            # head and shoulders
    p.chord((cx - 2 * r, cy + r, cx + 2 * r, cy + 5 * r), 180, 360, top); p.circle(cx, cy, r, skin)
    p.chord((cx - r, cy - r - 1, cx + r, cy + r - 1), 180, 360, hair)


def glass(p, x, y, tea, rim):                                              # a tulip tea glass on its saucer, 7 wide, 9 high
    p.rect((x + 1, y, x + 5, y + 1), rim); p.rect((x + 1, y + 2, x + 5, y + 3), tea); p.rect((x + 2, y + 4, x + 4, y + 4), tea)
    p.rect((x + 1, y + 5, x + 5, y + 7), tea); p.rect((x, y + 8, x + 6, y + 8), rim)


def note(p, x, y, c): p.rect((x, y + 4, x + 2, y + 6), c); p.rect((x + 2, y, x + 2, y + 5), c); p.rect((x + 3, y, x + 4, y + 1), c)


def tree(p, cx, y, n, c, trunk):                                           # a pine of n storeys
    for k in range(n): p.poly([(cx, y + k * 5), (cx + 4 + k, y + 7 + k * 5), (cx - 4 - k, y + 7 + k * 5)], c)
    p.rect((cx - 1, y + 3 + n * 5, cx + 1, y + 6 + n * 5), trunk)


def long_breakfast(p):
    p.rrect((1, 1, 46, 34), 4, BRN)                                        # the table from above
    for x, y, r in ((9, 9, 6), (24, 8, 5), (39, 9, 6), (8, 26, 6), (40, 26, 6)): p.circle(x, y, r, WHT)
    p.circle(9, 9, 4, RED); p.circle(9, 9, 2, WHT)                         # tomatoes, cheese, olives, a bagel, honey
    for x, y in ((21, 5), (24, 8), (22, 10), (26, 6)): p.rect((x, y, x + 1, y + 1), GRN)
    p.poly([(36, 11), (39, 5), (42, 11)], YEL); p.rect((36, 12, 42, 12), YEL)
    p.circle(8, 26, 4, YEL); p.circle(8, 26, 1, WHT)
    for x, y in ((38, 23), (42, 24), (37, 27), (41, 28)): p.rect((x, y, x + 1, y + 1), RED)
    p.circle(24, 23, 9, BG); p.circle(24, 23, 7, WHT); p.circle(21, 21, 2, YEL); p.circle(27, 24, 2, YEL)  # eggs in the pan
    p.rect((23, 31, 25, 34), BG)
    p.circle(16, 17, 3, WHT); p.circle(16, 17, 2, RED); p.circle(33, 17, 3, WHT); p.circle(33, 17, 2, RED)  # tea
    for y in (16, 18, 20): p.rect((2, y, 8, y), GRN)


def movie_night(p):
    sky(p, INK)
    p.rect((8, 2, 39, 18), WHT); p.rect((9, 3, 38, 17), SKY)               # the film: a sunset at sea
    p.rect((9, 12, 38, 17), BG); p.chord((18, 6, 29, 18), 180, 360, YEL); p.poly([(31, 11), (36, 11), (34, 5)], WHT)
    p.rect((9, 15, 38, 15), SKY)
    for x in (2, 14, 26, 38):                                              # rows of seats, two heads together
        p.rrect((x - 1, 25, x + 9, 34), 2, RED); p.rect((x - 1, 33, x + 9, 34), RED)
    p.circle(18, 23, 3, YEL); p.circle(31, 23, 3, WHT)
    p.poly([(22, 26), (28, 26), (27, 33), (23, 33)], WHT); p.rect((24, 26, 24, 33), RED); p.rect((26, 26, 26, 33), RED)  # popcorn
    for x, y in ((22, 24), (24, 23), (26, 24), (28, 24)): p.rect((x, y, x + 1, y + 1), YEL)
    p.rect((0, 35, 47, 35), INK)


def afternoon_nap(p):
    p.rect((26, 2, 44, 14), WHT); p.rect((27, 3, 43, 13), SKY); p.circle(38, 7, 2, WHT); p.rect((35, 3, 35, 13), WHT)  # a bright window
    p.rrect((1, 14, 46, 32), 4, TEAL); p.rrect((1, 18, 8, 32), 2, TEAL); p.rect((4, 32, 6, 34), BRN); p.rect((41, 32, 43, 34), BRN)
    p.rrect((5, 18, 15, 25), 2, WHT)                                       # a head on a cushion, a blanket
    p.circle(13, 20, 4, SKIN); p.chord((9, 15, 17, 23), 150, 330, BRN); p.rect((14, 20, 15, 20), BRN)
    p.poly([(17, 20), (30, 17), (42, 21), (42, 29), (14, 29), (14, 25)], WHT)
    for x in range(17, 42, 5): p.line([(x, 21), (x - 2, 29)], SKY, 2)
    p.ell((29, 11, 39, 18), BRN); p.rect((37, 9, 38, 12), BRN); p.rect((40, 9, 41, 12), BRN); p.rrect((36, 10, 42, 16), 2, BRN); p.rect((38, 13, 38, 13), WHT)  # the cat too
    for x, y, r in ((18, 12, 1), (15, 8, 1), (19, 4, 2)): p.circle(x, y, r, TEAL)  # dreaming


def seaside_walk(p):
    p.rect((0, 0, 47, 12), SKY); p.circle(38, 6, 4, WHT)
    p.rect((0, 11, 47, 21), BLUE)
    for x, y in ((3, 13), (14, 15), (28, 13), (40, 16), (8, 18), (22, 18)): p.rect((x, y, x + 5, y), SKY)
    for x in range(0, 48, 8): p.chord((x, 18, x + 8, 25), 180, 360, WHT)    # the edge of the waves
    p.rect((0, 22, 47, 35), BG)
    walker(p, 15, 12, RED, INK, INK, skin=BG); walker(p, 24, 12, WHT, INK, RED, skin=BG); p.rect((20, 19, 23, 20), RED)  # hand in hand
    for k, x in enumerate((2, 7, 33, 38, 43)): p.rect((x, 29 + k % 2 * 2, x + 2, 29 + k % 2 * 2), BLUE)
    p.line([(5, 5), (8, 7), (11, 5)], INK); p.line([(14, 3), (16, 5), (18, 3)], INK)
    p.poly([(41, 26), (43, 24), (45, 26), (43, 28)], RED)


def game_night(p):
    p.rrect((1, 1, 30, 34), 2, BRN)                                        # a board of squares round the edge
    for k in range(6):
        for x, y in ((3 + k * 4, 3), (3 + k * 4, 29), (3, 3 + k * 4 + k // 2), (25, 5 + k * 4)):
            p.rect((x, y, x + 3, y + 3), (RED, WHT, BLUE, WHT)[(x + y) // 4 % 4])
    p.rect((9, 9, 22, 26), BG); p.poly([(16, 11), (20, 17), (16, 24), (12, 17)], RED); p.poly([(16, 14), (18, 17), (16, 21), (14, 17)], WHT)
    for x, y, c in ((5, 6, RED), (19, 26, BLUE)): p.circle(x + 1, y, 2, c); p.rect((x - 1, y + 2, x + 3, y + 5), c)  # two men
    p.rrect((33, 3, 41, 11), 1, WHT); p.rrect((38, 13, 46, 21), 1, RED)    # the dice
    for x, y in ((35, 5), (39, 5), (37, 7), (35, 9), (39, 9)): p.dot(x, y, INK)
    for x, y in ((40, 15), (44, 19), (42, 17)): p.dot(x, y, WHT)
    p.rect((33, 23, 38, 33), BLUE); p.rect((39, 24, 46, 34), WHT); p.rect((41, 27, 44, 31), RED); p.rect((33, 14, 36, 20), BLUE)


def tea_garden(p):
    p.rect((0, 30, 47, 34), GRN)
    p.rect((4, 12, 7, 31), BRN); p.circle(6, 7, 6, GRN); p.circle(14, 5, 4, GRN); p.circle(1, 12, 4, GRN)  # a plane tree
    p.line([(14, 3), (30, 5), (47, 2)], BRN)                              # lights between the branches
    for x, y, c in ((20, 4, RED), (27, 6, YEL), (34, 5, RED), (41, 4, YEL)): p.circle(x, y + 2, 2, c)
    p.rect((14, 21, 36, 23), RED); p.rect((24, 24, 26, 30), BRN); p.rect((20, 30, 30, 31), BRN)  # a table for two
    for x in range(14, 36, 4): p.rect((x, 21, x + 1, 23), WHT)
    glass(p, 16, 12, RED, WHT); glass(p, 28, 12, RED, WHT)
    p.rect((9, 17, 10, 33), BRN); p.rect((9, 25, 14, 26), BRN); p.rect((14, 26, 14, 33), BRN)
    p.rect((40, 17, 41, 33), BRN); p.rect((36, 25, 41, 26), BRN); p.rect((36, 26, 36, 33), BRN)


def gardening_day(p):
    p.rect((0, 27, 47, 34), BRN)
    for k, (x, c) in enumerate(((4, RED), (12, YEL), (20, RED), (28, YEL))):  # a row in flower
        p.rect((x, 20 - k % 2 * 2, x, 27), GRN); p.poly([(x, 25), (x + 3, 22), (x + 3, 24)], GRN); p.poly([(x, 25), (x - 3, 22), (x - 3, 24)], GRN)
        y = 17 - k % 2 * 2
        for a, b in ((-2, 0), (2, 0), (0, -2), (0, 2)): p.circle(x + a, y + b, 1, c)
        p.rect((x - 1, y - 1, x + 1, y + 1), WHT)
    p.rect((29, 5, 41, 16), GRN); p.poly([(29, 14), (21, 7), (19, 8), (28, 16)], GRN); p.poly([(18, 5), (22, 5), (19, 10), (16, 8)], RED)  # the can
    p.ring((37, 5, 46, 15), GRN, 2); p.rect((31, 8, 39, 9), WHT)
    for x, y in ((17, 11), (14, 12), (18, 14), (11, 10), (13, 8)): p.rect((x, y, x, y + 1), WHT)
    p.rect((41, 18, 42, 26), YEL); p.rect((39, 17, 44, 18), YEL); p.poly([(38, 25), (45, 25), (44, 32), (41, 34), (39, 32)], WHT)  # a spade
    for x in range(2, 38, 6): p.rect((x, 30, x + 2, 30), WHT)


def concert(p):
    sky(p, NAVY)
    for x, c in ((8, PURP), (24, BG), (40, PURP)):                         # the lights
        p.poly([(x, 3), (x - 9, 26), (x + 9, 26)], c); p.rect((x - 2, 1, x + 2, 3), WHT)
    p.rect((6, 25, 41, 28), RED)
    p.circle(24, 9, 3, WHT); p.chord((21, 5, 27, 12), 180, 360, INK); p.rect((21, 13, 27, 19), RED)  # a singer with a guitar
    p.rect((21, 20, 23, 25), INK); p.rect((25, 20, 27, 25), INK)
    p.ell((18, 15, 24, 21), INK); p.line([(23, 17), (32, 12)], INK, 2); p.rect((20, 17, 22, 18), WHT)
    p.rect((30, 9, 30, 24), INK); p.rect((28, 8, 30, 9), INK)
    for x in (3, 38): p.rect((x, 17, x + 6, 24), INK); p.circle(x + 3, 20, 2, WHT)  # loudspeakers
    for k, x in enumerate(range(2, 47, 6)):                                # the crowd, arms up
        p.circle(x, 31 - k % 2, 2, INK); p.rect((x - 2, 33, x + 2, 34), INK); p.rect((x + 3, 27 + k % 3, x + 3, 34), INK)
    p.rect((0, 34, 47, 35), INK)


def pajama_day(p):
    p.poly([(9, 3), (22, 3), (28, 8), (25, 13), (22, 11), (22, 20), (9, 20), (9, 11), (6, 13), (3, 8)], SKY)  # a striped top
    for x in range(6, 26, 4): p.rect((x, 6, x, 19), WHT)
    p.poly([(12, 3), (19, 3), (15, 9)], BG); p.rect((15, 9, 16, 20), BLUE)
    for y in (12, 15, 18): p.rect((15, y, 16, y), WHT)
    p.rect((9, 22, 22, 25), BLUE); p.rect((9, 24, 14, 34), SKY); p.rect((17, 24, 22, 34), SKY)  # and bottoms
    for x in (10, 13, 18, 21): p.rect((x, 26, x, 34), WHT)
    for x in (27, 37):                                                     # rabbit slippers
        p.ell((x, 25, x + 9, 34), PINK); p.rect((x + 1, 19, x + 2, 27), PINK); p.rect((x + 6, 19, x + 7, 27), PINK)
        p.dot(x + 3, 29, INK); p.dot(x + 6, 29, INK); p.rect((x + 4, 31, x + 5, 31), WHT)
    p.rect((32, 6, 41, 15), PINK); p.ring((40, 7, 46, 13), PINK, 2); p.rect((33, 6, 40, 7), INK); p.rect((35, 10, 38, 12), WHT)  # cocoa
    p.line([(34, 1), (35, 4)], BLUE); p.line([(38, 1), (39, 4)], BLUE)


def karaoke_night(p):
    sky(p, PURP)
    p.rect((24, 3, 45, 18), INK); p.rect((25, 4, 44, 17), BG)              # the screen, tune and words to come
    for x, y in ((27, 5), (33, 6), (39, 5)): note(p, x, y, PINK)
    p.rect((27, 13, 42, 13), INK); p.rect((27, 15, 34, 15), PINK); p.rect((35, 15, 40, 15), INK)
    p.circle(13, 5, 4, WHT)                                                # a mirror ball
    for x, y in ((11, 3), (14, 3), (12, 6), (15, 6), (10, 5)): p.dot(x, y, INK)
    p.rect((13, 0, 13, 1), INK)
    for a, b in (((8, 8), (3, 13)), ((13, 11), (13, 13)), ((18, 8), (21, 11))): p.line([a, b], BG)
    bust(p, 11, 20, PINK, INK, r=4); p.dot(9, 21, INK); p.dot(13, 21, INK)  # and somebody singing their heart out
    p.rect((7, 30, 15, 35), PINK); p.circle(18, 23, 2, INK); p.line([(19, 25), (23, 31)], INK, 2); p.rect((15, 28, 22, 31), PINK)
    bust(p, 31, 26, WHT, INK, r=3); bust(p, 41, 26, BG, INK, r=3)
    p.rect((0, 35, 47, 35), PURP)
    p.rect((0, 0, 47, 0), PURP)


def coffee_fortune(p):
    p.ell((1, 24, 24, 33), WHT); p.ell((4, 25, 21, 31), RED)               # a cup turned over to cool
    p.poly([(5, 14), (20, 14), (21, 27), (4, 27)], WHT); p.rect((8, 12, 17, 14), WHT); p.rect((5, 23, 20, 24), RED); p.ring((19, 16, 24, 22), WHT, 2)
    for x in (8, 12, 16): p.rect((x, 18, x + 1, 20), RED)
    p.circle(35, 17, 12, WHT); p.circle(35, 17, 10, BRN)                   # and what the grounds in it say
    p.poly([(28, 13), (32, 15), (35, 12), (36, 15), (39, 16), (35, 18), (31, 18)], WHT)  # a bird
    p.line([(30, 24), (34, 20), (37, 23), (41, 19)], WHT)                  # a road
    p.circle(39, 11, 1, YEL); p.circle(30, 20, 1, YEL)
    p.poly([(12, 9), (8, 5), (9, 2), (12, 4), (15, 2), (16, 5)], RED)       # love, of course
    p.ell((26, 30, 45, 34), WHT); p.rect((31, 31, 40, 32), RED); p.line([(3, 5), (3, 9)], YEL); p.line([(1, 7), (5, 7)], YEL); p.line([(21, 4), (21, 8)], YEL); p.line([(19, 6), (23, 6)], YEL)


def forest_hike(p):
    p.poly([(16, 2), (32, 22), (0, 22)], GREY); p.poly([(16, 2), (20, 8), (16, 10), (12, 8)], WHT)  # the hill
    p.rect((0, 20, 47, 34), GRN)
    p.poly([(20, 34), (34, 34), (30, 26), (22, 22), (26, 19), (23, 19), (17, 22), (22, 27)], BG)  # the path
    tree(p, 6, 6, 3, DGRN, BRN); tree(p, 41, 2, 4, DGRN, BRN); tree(p, 33, 9, 2, DGRN, BRN); tree(p, 13, 14, 2, DGRN, BRN)
    p.rect((25, 13, 28, 17), BRN); p.rect((23, 12, 30, 12), WHT); p.rect((25, 10, 28, 11), WHT); p.rect((24, 18, 29, 24), WHT); p.rrect((20, 17, 24, 24), 1, BRN)  # a walker and pack
    p.rect((24, 25, 25, 30), BRN); p.rect((28, 25, 29, 30), BRN); p.line([(32, 18), (33, 30)], BRN); p.rect((29, 20, 32, 20), WHT)


def birdwatching(p):
    p.rect((24, 24, 47, 25), BRN); p.line([(36, 25), (44, 18)], BRN, 2)     # a robin on a branch
    p.ell((27, 9, 41, 24), BRN); p.circle(31, 9, 5, BRN); p.ell((26, 12, 35, 23), RED); p.circle(30, 11, 3, RED)
    p.poly([(26, 8), (22, 10), (26, 11)], YEL); p.rect((30, 7, 31, 8), INK); p.poly([(38, 18), (46, 25), (43, 27), (36, 22)], BRN)
    p.rect((32, 24, 32, 26), INK); p.rect((35, 24, 35, 26), INK)
    for x, y in ((41, 16), (45, 14), (25, 27), (29, 28), (42, 29)): p.poly([(x - 2, y), (x, y - 2), (x + 2, y), (x, y + 2)], GRN)
    p.rect((2, 9, 8, 25), INK); p.rect((12, 9, 18, 25), INK); p.rect((8, 13, 12, 19), INK)  # the glasses on it
    p.ell((0, 22, 9, 32), INK); p.ell((11, 22, 20, 32), INK); p.circle(5, 27, 3, GRN); p.circle(16, 27, 3, GRN)
    p.rect((3, 6, 7, 9), YEL); p.rect((13, 6, 17, 9), YEL); p.rect((2, 20, 8, 21), YEL); p.rect((12, 20, 18, 21), YEL)
    p.line([(2, 8), (6, 2), (14, 2), (18, 8)], RED)


def sleeping_in(p):
    p.rect((3, 2, 20, 16), WHT); p.rect((4, 3, 19, 15), SKY); p.circle(12, 8, 4, YEL); p.rect((11, 3, 12, 3), WHT)  # the sun is long up
    for a, b in (((6, 8), (5, 8)), ((18, 8), (19, 8)), ((12, 14), (12, 15))): p.line([a, b], YEL)
    p.rect((3, 23, 5, 34), BRN); p.rect((43, 12, 46, 34), BRN); p.rect((5, 28, 44, 32), BRN)  # the bed
    p.rrect((31, 17, 43, 25), 2, WHT); p.circle(35, 19, 4, SKIN); p.chord((30, 13, 40, 24), 190, 350, BRN); p.rect((33, 20, 34, 20), BRN); p.rect((36, 20, 37, 20), BRN)
    p.poly([(5, 24), (14, 20), (30, 20), (38, 23), (42, 26), (42, 30), (5, 30)], SKY)
    for x in range(9, 40, 6): p.rect((x, 24, x + 2, 26), WHT)
    p.circle(34, 7, 4, WHT); p.ring((29, 2, 39, 12), YEL, 2); p.line([(34, 7), (34, 5)], BRN); p.line([(34, 7), (36, 8)], BRN)  # let it ring
    p.circle(30, 2, 1, YEL); p.circle(38, 2, 1, YEL); p.line([(26, 5), (24, 4)], BRN); p.line([(26, 9), (24, 10)], BRN); p.line([(42, 5), (44, 4)], BRN); p.line([(42, 9), (44, 10)], BRN)


def balcony_coffee(p):
    for x, y, w in ((1, 9, 7), (9, 4, 8), (18, 10, 6), (25, 6, 7), (33, 2, 6), (40, 8, 7)):  # the town below
        p.rect((x, y, x + w - 1, 22), SKY)
        for a in range(x + 1, x + w - 1, 2):
            for b in range(y + 2, 20, 3): p.dot(a, b, WHT)
    p.rect((0, 17, 47, 18), INK)
    for x in range(1, 48, 4): p.rect((x, 18, x, 32), INK)
    p.rect((0, 32, 47, 34), INK)
    p.rect((2, 19, 14, 24), RED)                                           # flowers on the rail
    for x in (3, 7, 11): p.circle(x + 1, 15, 2, RED); p.rect((x + 1, 17, x + 1, 18), GRN); p.rect((x - 1, 18, x + 3, 18), GRN)
    p.rect((20, 24, 46, 26), WHT); p.rect((32, 27, 34, 34), WHT)            # a little table
    p.rect((25, 14, 35, 22), WHT); p.ring((34, 15, 40, 20), WHT, 2); p.rect((26, 14, 34, 15), INK); p.rect((23, 23, 38, 23), RED)
    p.rect((26, 18, 34, 19), RED); p.line([(28, 8), (29, 10), (28, 12)], WHT); p.line([(32, 8), (33, 10), (32, 12)], WHT)
    p.circle(43, 22, 1, GRN)


def street_festival(p):
    p.line([(0, 2), (24, 6), (47, 2)], INK)                                # flags over the street
    for k, x in enumerate(range(2, 46, 6)): y = 3 + (3 - abs(3 - k) if k < 7 else 0); p.poly([(x, y), (x + 4, y), (x + 2, y + 5)], (RED, BLUE, YEL)[k % 3])
    p.rect((2, 18, 14, 32), WHT)                                           # a stall
    for k in range(4): p.rect((1 + k * 4, 14, 3 + k * 4, 18), RED if k % 2 else WHT)
    p.rect((1, 13, 15, 13), INK); p.rect((2, 24, 14, 26), BLUE)
    for x in (4, 8, 12): p.circle(x, 22, 1, YEL)
    p.ell((18, 21, 30, 25), WHT); p.rect((18, 23, 30, 31), RED); p.ell((18, 28, 30, 34), RED); p.ell((18, 20, 30, 25), WHT)  # a drum
    for x in range(18, 30, 4): p.line([(x, 25), (x + 2, 31), (x + 4, 25)], YEL)
    p.line([(17, 14), (23, 21)], INK, 2); p.line([(31, 14), (26, 21)], INK, 2)
    for x, y, c in ((36, 14, YEL), (43, 12, BLUE), (40, 19, RED)): p.ell((x - 3, y - 4, x + 3, y + 3), c); p.line([(x, y + 4), (40, 32)], INK)  # balloons
    for x, y, c in ((18, 11, YEL), (25, 13, BLUE), (31, 10, RED), (34, 28, BLUE), (45, 27, YEL), (17, 18, BLUE)): p.rect((x, y, x + 1, y), c)


def friends_meetup(p):
    for cx, cy, top, hair in ((8, 14, RED, BRN), (40, 14, BLUE, BRN), (19, 10, BLUE, BRN), (30, 10, RED, BRN)):
        bust(p, cx, cy, top, hair, r=4); p.dot(cx - 2, cy + 1, BRN); p.dot(cx + 2, cy + 1, BRN); p.line([(cx - 1, cy + 3), (cx + 1, cy + 3)], WHT)
    p.rect((0, 27, 47, 34), WHT); p.rect((0, 27, 47, 28), BRN)             # round one table
    for x in (6, 16, 28, 38): p.rect((x, 20, x + 4, 27), WHT); p.rect((x, 22, x + 4, 27), RED if x % 4 else BLUE); p.rect((x + 1, 18, x + 1, 21), BRN)  # glasses and straws
    p.ell((18, 29, 30, 33), BRN); p.ell((20, 29, 28, 32), RED)
    for x in (3, 10, 35, 42): p.rect((x, 31, x + 3, 32), BRN)
    p.poly([(24, 5), (21, 2), (22, 1), (24, 2), (26, 1), (27, 2)], RED)


def shelter_visit(p):
    p.rect((1, 1, 46, 3), BRN); p.rect((1, 32, 46, 34), BRN)               # two pens
    for x in (1, 22, 45): p.rect((x, 1, x + 1, 34), BRN)
    p.rrect((5, 11, 17, 23), 3, ORG); p.rect((3, 12, 5, 21), BRN); p.rect((17, 12, 19, 21), BRN)  # a dog
    p.rect((8, 15, 9, 16), INK); p.rect((13, 15, 14, 16), INK); p.rrect((8, 18, 14, 23), 1, WHT); p.rect((10, 18, 12, 19), INK); p.rect((10, 22, 12, 25), RED)
    p.rrect((6, 25, 16, 31), 2, ORG); p.rect((6, 29, 9, 31), WHT); p.rect((13, 29, 16, 31), WHT); p.rect((6, 24, 16, 25), RED)
    p.rrect((28, 13, 39, 23), 3, INK); p.poly([(28, 15), (28, 9), (32, 13)], INK); p.poly([(39, 15), (39, 9), (35, 13)], INK)  # and a cat
    p.rect((30, 16, 31, 18), ORG); p.rect((36, 16, 37, 18), ORG); p.rect((33, 19, 34, 19), RED); p.line([(25, 20), (29, 20)], WHT); p.line([(38, 20), (42, 20)], WHT)
    p.rrect((29, 23, 38, 31), 2, INK); p.rect((31, 24, 36, 28), WHT); p.line([(39, 30), (42, 26), (42, 22)], INK, 2)
    for x in (12, 33): p.poly([(x, 9), (x - 3, 6), (x - 2, 4), (x, 5), (x + 2, 4), (x + 3, 6)], RED)  # take us home


def flea_market(p):
    p.rect((0, 25, 47, 27), RED); p.rect((0, 28, 47, 34), WHT)             # a stall of old things
    for x in range(0, 48, 6): p.chord((x, 24, x + 5, 32), 0, 180, RED)
    p.rect((2, 17, 14, 24), BRN); p.rect((4, 20, 12, 21), YEL); p.rect((3, 15, 13, 16), INK)  # a gramophone
    p.poly([(9, 14), (8, 9), (3, 2), (15, 2), (12, 9), (11, 14)], YEL); p.rect((3, 2, 15, 3), BRN)
    p.rect((18, 7, 27, 24), BRN); p.circle(22, 12, 4, WHT); p.line([(22, 12), (22, 9)], INK); p.line([(22, 12), (24, 13)], INK); p.rect((20, 18, 25, 23), INK); p.rect((22, 18, 22, 20), YEL); p.circle(22, 21, 1, YEL)  # a clock
    p.poly([(18, 7), (22, 3), (23, 3), (27, 7)], BRN)
    p.poly([(31, 13), (33, 5), (40, 5), (42, 13)], RED); p.rect((36, 14, 37, 21), YEL); p.rect((33, 22, 40, 24), YEL); p.rect((32, 11, 41, 11), WHT)  # a lamp
    p.rect((42, 15, 47, 24), YEL); p.rect((43, 17, 46, 22), INK); p.rect((44, 18, 45, 20), WHT)


def rainy_day_in(p):
    p.rect((1, 1, 32, 26), WHT); p.rect((3, 3, 30, 24), NAVY); p.rect((16, 3, 17, 24), WHT); p.rect((3, 13, 30, 14), WHT)  # a wet window
    for k in range(7):
        for j in range(4):
            x, y = 4 + k * 4, 4 + j * 5 + k % 2 * 2
            if y not in (12, 13, 14) and x != 16: p.rect((x, y, x, y + 1), SKY)
    p.rect((0, 26, 47, 28), BRN)
    p.ell((5, 14, 15, 26), ORG); p.circle(11, 13, 4, ORG); p.poly([(7, 12), (7, 7), (11, 10)], ORG); p.poly([(15, 12), (15, 7), (11, 10)], ORG)  # the cat watches
    p.line([(5, 25), (2, 22), (3, 19)], ORG, 2)
    p.rect((20, 19, 27, 25), ORG); p.ring((26, 20, 31, 24), ORG); p.rect((21, 19, 26, 19), BRN)
    p.poly([(34, 11), (36, 3), (43, 3), (46, 11)], ORG); p.rect((39, 12, 40, 25), BRN); p.rect((36, 24, 43, 25), BRN)  # a lamp and books
    p.rect((4, 29, 20, 31), NAVY); p.rect((6, 32, 24, 34), ORG); p.rect((17, 30, 20, 30), WHT); p.rect((20, 33, 24, 33), WHT)
    p.poly([(28, 34), (28, 30), (36, 31), (44, 30), (44, 34)], WHT); p.line([(36, 31), (36, 34)], NAVY); p.line([(30, 32), (34, 32)], NAVY); p.line([(38, 32), (42, 32)], NAVY)


def beach_cleanup(p):
    p.rect((0, 0, 47, 7), SKY); p.rect((0, 6, 47, 14), BLUE)
    for x, y in ((4, 8), (18, 9), (34, 8), (42, 11), (10, 11)): p.rect((x, y, x + 5, y), SKY)
    for x in range(0, 48, 8): p.chord((x, 11, x + 8, 18), 180, 360, WHT)
    p.rect((0, 15, 47, 35), BG)
    p.poly([(26, 15), (44, 15), (46, 32), (42, 34), (27, 34), (24, 31)], GRN); p.rect((26, 13, 44, 15), WHT)  # a full bag
    p.rect((30, 9, 33, 13), BLUE); p.rect((37, 8, 41, 13), RED); p.rect((38, 8, 40, 9), WHT)
    p.poly([(35, 20), (39, 25), (36, 25), (36, 29), (34, 29), (34, 25), (31, 25)], WHT)
    p.rect((0, 19, 9, 24), RED); p.rect((10, 19, 16, 24), WHT); p.rect((13, 23, 16, 26), WHT); p.rect((10, 23, 11, 26), WHT)  # a glove picking up
    p.rect((11, 26, 14, 28), BLUE); p.rrect((10, 28, 15, 34), 1, SKY); p.rect((10, 30, 15, 32), BLUE)  # a bottle
    p.rect((2, 29, 6, 33), RED); p.rect((2, 30, 6, 31), WHT); p.line([(19, 31), (22, 33)], RED)


def tea_time(p):
    p.ell((3, 8, 24, 27), RED); p.rect((8, 25, 19, 28), RED); p.chord((7, 4, 20, 14), 180, 360, WHT); p.circle(13, 4, 2, RED)  # a teapot pours
    p.poly([(21, 14), (29, 6), (32, 7), (25, 20)], RED); p.ring((0, 12, 7, 22), RED, 2)
    for x, y in ((9, 17), (14, 19), (18, 16), (12, 14)): p.circle(x, y, 1, WHT)
    p.line([(32, 8), (34, 11), (34, 18)], ORG, 2)
    p.rect((29, 15, 39, 17), WHT); p.rect((29, 18, 39, 21), ORG); p.rect((31, 22, 37, 23), ORG); p.rect((29, 24, 39, 28), ORG); p.rect((26, 29, 42, 30), WHT)  # the glass
    p.rect((38, 15, 39, 28), WHT); p.rect((41, 26, 46, 27), GREY)
    p.rect((0, 31, 47, 34), BRN)
    p.ell((7, 28, 24, 32), WHT)
    for x in (9, 14, 19): p.circle(x + 1, 28, 2, BRN); p.dot(x + 1, 27, WHT)  # biscuits
    p.line([(37, 5), (38, 8), (37, 11)], GREY); p.line([(41, 5), (42, 8), (41, 11)], GREY); p.rect((43, 21, 46, 25), WHT); p.rect((43, 21, 46, 21), GREY)


def tree_planting(p):
    p.rect((0, 27, 47, 34), BRN); p.poly([(17, 27), (31, 27), (28, 32), (20, 32)], INK)
    p.rect((23, 11, 24, 29), INK); p.circle(24, 8, 6, GRN); p.circle(19, 11, 4, GRN); p.circle(29, 11, 4, GRN)  # a sapling goes in
    for x, y in ((22, 6), (27, 9), (18, 11)): p.rect((x, y, x + 1, y + 1), BG)
    p.poly([(14, 27), (17, 23), (20, 27)], BRN); p.poly([(28, 27), (31, 23), (34, 27)], BRN)
    walker(p, 7, 11, RED, INK, INK); p.rect((12, 17, 21, 18), RED); p.rect((21, 17, 22, 18), SKIN)  # one holds it, one digs
    walker(p, 37, 11, GRN, INK, BRN); p.rect((33, 17, 37, 18), GRN); p.line([(35, 10), (32, 26)], INK); p.rect((30, 23, 33, 28), RED)
    for x in (3, 12, 38, 44): p.rect((x, 30, x + 2, 30), INK)


def family_sunday_dinner(p):
    for cx, cy, top, hair in ((6, 11, RED, BRN), (17, 8, TEAL, WHT), (30, 8, RED, WHT), (41, 11, TEAL, BRN)):  # everyone is here
        bust(p, cx, cy, top, hair, r=4); p.dot(cx - 2, cy + 1, BRN); p.dot(cx + 2, cy + 1, BRN)
    bust(p, 24, 16, WHT, BRN, r=3)
    p.rect((0, 23, 47, 34), WHT); p.rect((0, 23, 47, 23), RED)             # the long table
    for x in range(1, 47, 4): p.rect((x, 33, x + 1, 34), RED)
    p.ell((15, 24, 32, 31), TEAL); p.ell((18, 22, 29, 29), BRN); p.rect((29, 24, 32, 25), BRN); p.rect((32, 23, 33, 26), BG)  # the roast
    for x in (6, 41): p.ell((x - 5, 25, x + 4, 30), RED); p.ell((x - 3, 26, x + 2, 29), BG)
    p.rect((11, 26, 13, 31), TEAL); p.rect((35, 26, 37, 31), TEAL)


DRAW = {s: globals()[s.replace('-', '_')] for s in ORDER}


if __name__ == '__main__':
    out = sys.argv[1]
    os.makedirs(out, exist_ok=True)
    for slug in ORDER:
        p = Pic(); DRAW[slug](p); im = p.im
        cols = sorted({c[:3] for c in im.get_flattened_data()})
        if len(cols) > MAX_COLOURS: sys.exit(f'{slug}: {len(cols)} colours, more than {MAX_COLOURS}')
        near = min(((math.dist(a, b), a, b) for a, b in itertools.combinations(cols, 2)), default=(999, None, None))
        if near[0] < MIN_DISTANCE: sys.exit(f'{slug}: colours {near[1]} and {near[2]} are only {near[0]:.0f} apart')
        im.convert('RGB').save(os.path.join(out, f'wkd-{slug}.png'))
        print(f'wkd-{slug}: {NAMES[slug]}, {len(cols)} colours, nearest pair {near[0]:.0f}')

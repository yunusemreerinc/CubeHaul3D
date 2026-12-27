"""Draws the Neighborhood Shops theme's levels (LevelSources/neighborhood), one pixel per cube.

Twenty-four shops of a neighbourhood street, each on a 48 x 36 board under a pale sky: corner shop, greengrocer, butcher
shop, hair salon, pharmacy, florist, stationery shop, tea house, shoeshine box, dry cleaner, hardware store, locksmith,
nut shop, doner shop, toy shop, phone shop, optician, glassware shop, haberdashery, bookshop, herbalist, print shop,
bike shop and diner. Most are a shop front: a sign with a picture, an awning, a shop window showing what is sold and a
door; the shoeshine box stands on the pavement by itself. Drawn from simple shapes only (no outside artwork, no shop's
name, logo or emblem, no writing); the levels are played by measured difficulty, not in this order. The barber's pole,
the tailor, the repair shop, the bakery, the fish market and the pastry counter are levels of other themes already, so
they are not here: level names stay unique.

Colours too close together merge into one when a picture is made into a level, so the script stops if any two colours
of a picture are nearer than MIN_DISTANCE (RGB), and if a picture has more than MAX_COLOURS colours.

    python3 Tools/level-art/draw_neighborhood.py LevelSources/neighborhood

The pictures are drawn 48 x 36; those whose top row and bottom row are each one colour were then made 48 x 48
by Tools/level-art/pad_to_48x48.py (six rows more above and below): run it again after drawing them.

Needs Pillow.
"""
import itertools, math, os, sys
from PIL import Image, ImageDraw

W, H = 48, 36
MIN_DISTANCE = 40
MAX_COLOURS = 6
BG = '#cddff2'                                                             # a pale sky
INK, DGREY, GREY, WHT = '#2b2f3a', '#59606e', '#9aa3b1', '#ffffff'
RED, DRED, ORG, YEL, GOLD = '#c8372d', '#7e1f1a', '#ea8a2e', '#f3c530', '#c99a1c'
GRN, DGRN, LGRN = '#3e9a4f', '#1f5a2c', '#9fd36f'
BLUE, NAVY, TEAL, PURP, PINK = '#2f6fbf', '#22325e', '#2a9d8f', '#7b4bb5', '#ee8fb3'
BRN, DBRN, TAN, CREAM = '#9a5f33', '#5a3519', '#d9b07a', '#f7e3a8'

ORDER = ['corner-shop', 'greengrocer', 'butcher-shop', 'hair-salon', 'pharmacy', 'florist', 'stationery-shop',
         'tea-house', 'shoeshine-box', 'dry-cleaner', 'hardware-store', 'locksmith', 'nut-shop', 'doner-shop',
         'toy-shop', 'phone-shop', 'optician', 'glassware-shop', 'haberdashery', 'bookshop', 'herbalist',
         'print-shop', 'bike-shop', 'diner']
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


# The shop front every shop but the shoeshine box shares: the wall from the roof line down, a sign board above an
# awning, the shop window on the left (its glass the pale sky's colour), the door on the right and the pavement.
WIN = (4, 17, 30, 31)                                                      # the shop window's glass
DOOR = (34, 16, 43, 33)


def front(p, wall, awning, stripe, sign, dark, awning_kind='stripes', door=True):
    p.rect((1, 2, 46, 33), wall)                                           # the building
    p.rect((0, 1, 47, 2), dark)                                            # the roof line
    p.rect((6, 4, 41, 10), sign)                                           # the sign board
    if awning_kind == 'stripes':                                           # a striped awning, scalloped
        for x in range(2, 46, 4):
            p.poly([(x, 11), (x + 3, 11), (x + 3, 14), (x, 14)], awning if (x // 4) % 2 == 0 else stripe)
        for x in range(2, 46, 4): p.circle(x + 1, 15, 1, awning if (x // 4) % 2 == 0 else stripe)
    elif awning_kind == 'plain':
        p.poly([(1, 11), (46, 11), (45, 14), (2, 14)], awning)
        for x in range(3, 45, 3): p.dot(x, 15, awning)
    p.rect((WIN[0] - 1, WIN[1] - 1, WIN[2] + 1, WIN[3] + 1), dark)         # the window frame
    p.rect(WIN, BG)                                                        # the glass
    if door:
        p.rect(DOOR, dark)                                                 # the door
        p.rect((DOOR[0] + 2, DOOR[1] + 2, DOOR[2] - 2, DOOR[1] + 8), BG)   # its glass panel
        p.dot(DOOR[0] + 2, DOOR[1] + 11, wall)                             # its handle
    p.rect((0, 34, 47, 35), dark)                                          # the pavement


def corner_shop(p):
    front(p, CREAM, RED, WHT, RED, INK)
    p.rrect((19, 5, 28, 9), 1, WHT); p.arc((20, 2, 27, 8), 180, 360, WHT)  # the sign: a shopping basket
    for y in (22, 27): p.line([(4, y), (30, y)], INK)                      # shelves in the window
    for k, x in enumerate(range(5, 30, 3)):
        c = (RED, YEL, WHT)[k % 3]
        p.rect((x, 18, x + 1, 21), c); p.dot(x, 17, c)                     # bottles on the top shelf
        p.rect((x, 24, x + 1, 26), (YEL, RED, WHT)[k % 3])                # tins on the middle shelf
    p.rect((6, 28, 28, 31), YEL)                                           # loaves of bread below
    for x in range(8, 28, 5): p.line([(x, 29), (x + 2, 29)], RED)


def greengrocer(p):
    front(p, TAN, GRN, TAN, GRN, DBRN)
    p.circle(24, 7, 2, RED); p.line([(24, 4), (25, 5)], DBRN)              # the sign: an apple
    for x0, c in ((3, RED), (12, ORG), (21, GRN), (30, RED)):              # crates of fruit on the pavement
        p.rect((x0, 28, x0 + 7, 33), DBRN)
        for x in range(x0, x0 + 7, 3):
            for y in (24, 26): p.rect((x + (y == 24), y, x + 1 + (y == 24), y + 1), c)
    for x, c in ((6, GRN), (15, RED), (23, ORG)):                          # more in the window
        for dx in (0, 3): p.rect((x + dx, 19, x + dx + 1, 20), c); p.rect((x + dx + 1, 22, x + dx + 2, 23), c)


def butcher_shop(p):
    front(p, WHT, RED, WHT, RED, INK)
    p.ell((18, 5, 27, 9), WHT); p.circle(29, 7, 1, WHT)                    # the sign: a ham bone
    p.circle(17, 6, 1, WHT); p.circle(17, 8, 1, WHT)
    p.line([(4, 18), (30, 18)], GREY)                                      # the hook rail
    for x in (8, 15, 22, 28):                                              # cuts hanging from hooks
        p.line([(x, 18), (x, 20)], GREY)
        p.ell((x - 2, 20, x + 2, 27), RED); p.ell((x - 1, 21, x + 1, 24), PINK)
    p.rect((4, 29, 30, 31), GREY)                                          # the counter's glass top
    for x in range(6, 30, 4): p.rect((x, 30, x + 2, 31), PINK)             # mince and cutlets


def hair_salon(p):
    front(p, PINK, PURP, WHT, PURP, INK)
    p.line([(20, 5), (27, 9)], WHT); p.line([(20, 9), (27, 5)], WHT)       # the sign: open scissors
    p.circle(19, 5, 1, WHT); p.circle(19, 9, 1, WHT)
    p.ell((6, 18, 13, 24), PURP)                                           # a hood dryer
    p.line([(12, 24), (14, 30)], GREY)
    p.rect((9, 25, 13, 27), INK); p.rect((10, 28, 12, 31), INK)            # its chair
    p.rrect((18, 17, 28, 26), 3, WHT); p.rrect((19, 18, 27, 25), 2, BG)    # a round mirror
    p.rect((17, 27, 29, 28), PURP)                                         # the shelf below it
    for x, c in ((19, PINK), (22, WHT), (25, PURP)): p.rect((x, 24, x + 1, 26), c)  # bottles on it


def pharmacy(p):
    front(p, WHT, GRN, WHT, GRN, DGRN, awning_kind='plain')
    p.rect((22, 4, 25, 10), WHT); p.rect((20, 6, 27, 8), WHT)              # the sign: a cross
    p.rect((22, 19, 25, 27), GRN); p.rect((19, 22, 28, 24), GRN)           # a lit cross in the window
    for x in (6, 10):                                                      # medicine boxes
        p.rect((x, 26, x + 3, 30), WHT); p.line([(x, 28), (x + 3, 28)], RED)
    p.rrect((28, 25, 30, 30), 1, RED)                                      # a bottle of syrup
    p.rect((6, 19, 9, 23), RED); p.rect((7, 20, 8, 22), WHT)               # a first-aid box


def florist(p):
    front(p, LGRN, PINK, WHT, DGRN, DGRN)
    p.circle(24, 7, 1, WHT)                                                # the sign: a flower
    for dx, dy in ((0, -2), (2, 0), (0, 2), (-2, 0)): p.circle(24 + dx, 7 + dy, 1, PINK)
    for x0, c in ((3, RED), (11, WHT), (19, PINK), (27, RED)):             # buckets of flowers on the pavement
        p.rect((x0 + 1, 29, x0 + 5, 33), DGRN)
        for x in (x0 + 1, x0 + 3, x0 + 5):
            p.line([(x, 25), (x0 + 3, 29)], DGRN); p.circle(x, 24, 1, c)
    for x, c in ((8, RED), (16, WHT), (24, PINK)):                         # potted flowers in the window
        p.rect((x - 1, 21, x + 1, 23), RED if c != RED else PINK); p.circle(x, 19, 1, c)


def stationery_shop(p):
    front(p, YEL, BLUE, WHT, BLUE, NAVY)
    p.poly([(18, 8), (26, 5), (28, 6), (20, 9)], YEL); p.poly([(18, 8), (17, 9), (19, 9)], WHT)  # sign: a pencil
    for k, x in enumerate(range(5, 17, 2)):                                # pencils standing in a cup
        p.line([(x, 18), (x, 24)], (RED, YEL, BLUE)[k % 3]); p.dot(x, 17, NAVY)
    p.rect((4, 24, 17, 31), NAVY)
    for k, y in enumerate(range(19, 31, 3)):                               # a stack of exercise books
        p.rect((19, y, 29, y + 2), (RED, BLUE, YEL, WHT)[k % 4])
    p.line([(8, 27), (13, 27)], YEL)


def tea_house(p):
    front(p, BRN, DRED, CREAM, DRED, DBRN)
    p.d.chord((20, 4, 27, 11), 0, 180, fill=rgb(CREAM))                    # the sign: a tea glass on a saucer
    p.rect((20, 4, 27, 7), CREAM); p.line([(19, 10), (28, 10)], CREAM)
    p.rect((7, 22, 15, 30), GREY); p.rect((9, 18, 13, 21), GREY)           # the double teapot on its stove
    p.line([(15, 25), (18, 23)], GREY); p.rect((6, 31, 16, 31), DBRN)
    for x in (20, 24, 28):                                                 # tea glasses on a tray
        p.rect((x - 1, 25, x + 1, 29), DRED); p.dot(x, 24, CREAM)
    p.line([(18, 30), (30, 30)], CREAM)


def shoeshine_box(p):
    p.rect((0, 33, 47, 35), GREY)                                          # the pavement
    p.rect((8, 16, 39, 32), BRN)                                           # the box
    p.rect((8, 16, 39, 17), GOLD); p.rect((8, 31, 39, 32), GOLD)           # its brass bands
    for x in (12, 20, 28, 36): p.circle(x, 24, 2, GOLD)                    # brass studs
    p.rect((20, 4, 27, 15), BRN); p.rect((19, 4, 28, 5), GOLD)             # the foot rest's stand
    p.poly([(15, 1), (32, 1), (30, 4), (17, 4)], GOLD)                     # the brass foot rest
    for x, c in ((10, RED), (14, INK)):                                    # tins of polish on top
        p.ell((x - 2, 12, x + 2, 15), c); p.line([(x - 2, 13), (x + 2, 13)], GOLD)
    p.rect((31, 12, 38, 15), INK); p.rect((33, 9, 35, 11), BRN)            # a brush
    for x in range(32, 38): p.dot(x, 15, GOLD)


def dry_cleaner(p):
    front(p, LGRN, BLUE, WHT, BLUE, NAVY)
    p.arc((20, 4, 27, 8), 180, 360, WHT); p.line([(19, 9), (28, 9)], WHT)  # the sign: a hanger
    p.line([(20, 9), (23, 6)], WHT); p.line([(27, 9), (24, 6)], WHT); p.dot(23, 4, WHT)
    p.line([(4, 18), (30, 18)], NAVY)                                      # the rail
    for x, c in ((8, WHT), (15, BLUE), (22, LGRN), (28, WHT)):             # clothes in their covers
        p.line([(x, 18), (x, 19)], NAVY)
        p.poly([(x - 3, 20), (x + 3, 20), (x + 2, 31), (x - 2, 31)], c)
        p.line([(x - 3, 20), (x - 2, 31)], NAVY)


def hardware_store(p):
    front(p, GREY, ORG, INK, ORG, INK)
    p.rect((19, 6, 26, 8), INK); p.rect((25, 5, 28, 9), INK)               # the sign: a hammer
    p.line([(18, 7), (19, 7)], INK)
    p.rect((5, 18, 29, 24), DGREY)                                         # the pegboard
    p.rect((7, 19, 8, 23), ORG); p.rect((6, 19, 9, 20), INK)               # a hammer
    p.line([(12, 19), (12, 23)], INK); p.rect((11, 19, 13, 20), INK)       # a screwdriver
    p.line([(17, 19), (20, 23)], ORG); p.line([(20, 19), (17, 23)], ORG)   # pliers
    p.line([(24, 19), (27, 22)], INK, 2)                                   # a spanner
    for x, c in ((6, ORG), (13, WHT), (20, ORG)):                          # tins of paint
        p.rect((x, 26, x + 5, 31), c); p.rect((x, 26, x + 5, 27), INK)
    p.line([(27, 26), (27, 31)], ORG); p.line([(29, 26), (29, 31)], ORG)   # a ladder
    for y in (27, 29, 31): p.dot(28, y, ORG)


def locksmith(p):
    front(p, NAVY, YEL, NAVY, YEL, DGREY, awning_kind='plain')
    p.circle(17, 7, 2, NAVY); p.dot(17, 7, YEL)                            # the sign: a big key
    p.line([(19, 7), (30, 7)], NAVY); p.line([(27, 8), (27, 9)], NAVY); p.line([(30, 8), (30, 9)], NAVY)
    for k, (x, y) in enumerate((x, y) for y in (19, 25) for x in (6, 12, 18, 24)):  # keys hanging on hooks
        p.dot(x + 2, y - 1, GREY)
        p.circle(x + 2, y + 1, 1, YEL if k % 2 else GREY)
        p.line([(x + 2, y + 2), (x + 2, y + 5)], YEL if k % 2 else GREY)
    p.rect((26, 28, 30, 31), GREY); p.arc((26, 25, 30, 30), 180, 360, GREY)  # a padlock
    p.dot(28, 29, NAVY)


def nut_shop(p):
    front(p, CREAM, BRN, CREAM, BRN, DBRN)
    p.ell((20, 5, 27, 10), CREAM); p.line([(23, 4), (24, 6)], CREAM)       # the sign: a hazelnut
    for x0, c in ((5, BRN), (13, TAN), (21, GOLD)):                        # trays of nuts in the window
        p.rect((x0, 26, x0 + 6, 30), DBRN)
        for x in range(x0 + 1, x0 + 6, 2):
            p.circle(x, 25, 1, c)
        p.circle(x0 + 3, 24, 1, c)
    for x, c in ((8, GOLD), (16, BRN), (24, TAN)):                         # jars on a shelf
        p.rect((x - 2, 18, x + 2, 22), c); p.rect((x - 2, 17, x + 2, 17), DBRN)
    p.d.pieslice((26, 25, 31, 33), 180, 360, fill=rgb(TAN))                # a scoop


def doner_shop(p):
    front(p, YEL, RED, YEL, RED, INK)
    p.poly([(21, 4), (26, 4), (25, 10), (22, 10)], BRN); p.line([(23, 3), (23, 10)], YEL)  # the sign: a doner
    p.rect((7, 18, 15, 31), INK)                                          # the grill behind the spit
    for y in range(19, 31, 3): p.line([(8, y), (14, y)], RED)              # its glow
    p.line([(18, 17), (18, 31)], INK)                                     # the spit
    p.poly([(15, 19), (21, 19), (20, 29), (16, 29)], BRN)                  # the meat, turning
    for y in (21, 24, 27): p.line([(16, y), (20, y)], INK)
    p.rect((22, 27, 30, 31), INK)                                          # the counter
    p.ell((23, 24, 29, 27), YEL); p.line([(24, 25), (28, 25)], RED)        # a wrap on it


def toy_shop(p):
    front(p, BLUE, YEL, RED, YEL, NAVY)
    p.circle(23, 7, 2, RED); p.line([(23, 9), (23, 10)], NAVY)             # the sign: a balloon
    p.circle(10, 22, 4, BRN); p.circle(7, 18, 1, BRN); p.circle(13, 18, 1, BRN)  # a teddy bear
    p.dot(9, 21, NAVY); p.dot(11, 21, NAVY); p.ell((6, 25, 14, 31), BRN)
    p.circle(20, 28, 3, RED); p.line([(17, 28), (23, 28)], YEL)            # a ball
    for k, y in enumerate((18, 21, 24)): p.rect((23, y, 28, y + 2), (RED, YEL, BLUE)[k])  # a stack of blocks
    p.line([(4, 31), (30, 31)], NAVY)


def phone_shop(p):
    front(p, INK, TEAL, WHT, TEAL, DGREY, awning_kind='plain')
    p.rrect((21, 4, 26, 10), 1, WHT); p.rect((22, 5, 25, 8), INK)          # the sign: a phone
    for x, c in ((6, TEAL), (13, ORG), (20, WHT)):                        # phones standing in the window
        p.rrect((x, 19, x + 5, 29), 1, INK); p.rect((x + 1, 20, x + 4, 27), c)
    p.ell((26, 20, 30, 28), INK); p.ell((27, 21, 29, 27), ORG)             # earbuds' case
    p.line([(4, 30), (30, 30)], DGREY)


def optician(p):
    front(p, WHT, NAVY, WHT, NAVY, DGREY, awning_kind='plain')
    p.ring((15, 5, 21, 9), WHT); p.ring((26, 5, 32, 9), WHT); p.line([(21, 6), (26, 6)], WHT)  # sign: big glasses
    for y in (20, 26):                                                     # glasses on stands
        for x0 in (6, 18):
            p.ring((x0, y, x0 + 4, y + 3), RED if y == 20 else NAVY); p.ring((x0 + 6, y, x0 + 10, y + 3), RED if y == 20 else NAVY)
            p.line([(x0 + 4, y + 1), (x0 + 6, y + 1)], RED if y == 20 else NAVY)
    p.line([(4, 31), (30, 31)], GREY)


def glassware_shop(p):
    front(p, TEAL, WHT, TEAL, WHT, INK)
    p.poly([(21, 4), (27, 4), (26, 8), (22, 8)], TEAL); p.line([(24, 8), (24, 10)], TEAL)  # sign: a wine glass
    p.line([(22, 10), (26, 10)], TEAL)
    for y in (24, 31): p.line([(4, y), (30, y)], INK)                      # shelves
    for x in (6, 12, 18, 24):                                              # glasses on the top shelf
        p.rect((x, 19, x + 3, 23), WHT); p.rect((x + 1, 20, x + 2, 22), BG)
    for x in (8, 19):                                                      # plates standing on the lower one
        p.circle(x + 2, 28, 3, WHT); p.circle(x + 2, 28, 1, TEAL)
    p.ell((14, 26, 17, 30), TEAL); p.rect((15, 25, 16, 25), TEAL)          # a jug
    p.ell((25, 26, 29, 30), WHT)


def haberdashery(p):
    front(p, PINK, PURP, PINK, PURP, INK)
    p.circle(23, 7, 3, WHT); p.dot(22, 6, PURP); p.dot(24, 6, PURP); p.dot(22, 8, PURP); p.dot(24, 8, PURP)  # a button
    for x, c in ((6, YEL), (11, PURP), (16, PINK), (21, WHT), (26, YEL)):  # spools of thread
        p.rect((x, 18, x + 3, 19), INK); p.rect((x, 20, x + 3, 23), c); p.rect((x, 24, x + 3, 25), INK)
    for x, c in ((7, YEL), (12, PURP), (17, PINK), (22, WHT), (27, PURP)):  # buttons on a card
        p.circle(x, 29, 1, c)
    p.line([(4, 27), (30, 27)], INK)


def bookshop(p):
    front(p, DGRN, CREAM, DGRN, CREAM, INK)
    p.rect((19, 5, 23, 9), DGRN); p.rect((24, 5, 28, 9), DGRN); p.line([(23, 5), (23, 9)], CREAM)  # sign: open book
    for y0 in (17, 24):                                                    # shelves of book spines
        for k, x in enumerate(range(4, 30, 2)):
            h = (5, 6, 4, 6, 5)[k % 5]
            p.rect((x, y0 + 6 - h, x + 1, y0 + 5), (RED, CREAM, ORG, DGRN, RED, ORG)[k % 6])
        p.line([(4, y0 + 6), (30, y0 + 6)], INK)


def herbalist(p):
    front(p, TAN, DGRN, TAN, DGRN, DBRN)
    p.line([(24, 4), (24, 10)], TAN)                                      # the sign: a sprig
    for y in (5, 7, 9): p.dot(23, y, TAN); p.dot(25, y - 1, TAN)
    for x in range(7, 30, 5):                                              # bunches of herbs hanging up
        p.line([(x, 17), (x, 19)], DBRN); p.poly([(x - 1, 19), (x + 1, 19), (x + 2, 23), (x - 2, 23)], DGRN)
    for x0, c in ((4, RED), (12, ORG), (20, DGRN), (27, RED)):             # open sacks of spices
        p.poly([(x0, 31), (x0 + 6 if x0 < 27 else 30, 31), (x0 + 5 if x0 < 27 else 30, 26), (x0 + 1, 26)], TAN)
        p.ell((x0 + 1, 25, (x0 + 5) if x0 < 27 else 30, 27), c)
        p.line([(x0, 31), (x0 + 1, 26)], DBRN)


def print_shop(p):
    front(p, WHT, INK, WHT, INK, INK)
    p.rect((19, 6, 28, 9), WHT); p.rect((21, 4, 26, 6), WHT); p.rect((21, 9, 26, 10), CREAM)  # sign: a printer
    p.rect((6, 22, 18, 30), BLUE); p.rect((8, 19, 16, 21), CREAM)         # the press with paper going in
    p.rect((5, 30, 19, 31), INK); p.circle(12, 26, 2, WHT)
    for k, y in enumerate(range(20, 31, 2)): p.rect((21, y, 29, y + 1), (CREAM, BLUE, CREAM, RED, CREAM, RED)[k])  # stacks of prints


def bike_shop(p):
    front(p, ORG, INK, ORG, INK, INK, awning_kind='plain')
    p.ring((18, 6, 21, 9), WHT); p.ring((26, 6, 29, 9), WHT)               # the sign: a bicycle
    p.line([(20, 8), (23, 6), (27, 8)], WHT); p.line([(23, 6), (25, 6)], WHT)
    for x, c in ((10, RED), (23, BLUE)):                                   # bicycles in the window
        p.ring((x - 5, 23, x - 1, 27), c); p.ring((x + 1, 23, x + 5, 27), c)
        p.line([(x - 3, 25), (x, 21), (x + 3, 25)], c); p.line([(x, 21), (x + 2, 20)], c)
    p.ring((5, 28, 9, 31), INK); p.ring((22, 28, 26, 31), INK)             # spare tyres
    p.circle(15, 30, 1, WHT); p.line([(15, 28), (15, 29)], WHT)            # a pump


def diner(p):
    front(p, CREAM, RED, CREAM, RED, INK)
    p.ell((19, 5, 28, 10), CREAM); p.line([(22, 4), (22, 5)], CREAM)       # the sign: a steaming pot
    p.line([(25, 3), (25, 4)], CREAM); p.rect((19, 7, 28, 10), CREAM)
    p.rect((4, 25, 30, 31), INK)                                          # the steam table
    for x, c in ((5, RED), (12, YEL), (19, GRN), (25, YEL)):               # trays of the day's dishes
        p.rect((x, 22, x + 5, 25), CREAM); p.rect((x + 1, 22, x + 4, 24), c)
    for x in range(7, 30, 6): p.line([(x, 18), (x - 1, 20)], CREAM)          # steam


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
        im.convert('RGB').save(os.path.join(out, f'nbh-{slug}.png'))
        print(f'nbh-{slug}: {NAMES[slug]}, {len(cols)} colours, nearest pair {near[0]:.0f}')

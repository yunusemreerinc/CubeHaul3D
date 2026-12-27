"""Draws the Bazaar theme's levels (LevelSources/bazaar), one pixel per cube.

Twenty-four sights of a weekly neighbourhood street market, each on a 48 x 36 board of pale straw: the awning, the
scale weights, the shopping trolley, the string bag, the spice sacks, a parsley bunch, the gozleme griddle, the tea tray,
a produce crate, a plastic stool, the hanging stall lamp, the tarp, a tasting slice, a paper bag, the sapling stall, the
lace stall, the pottery stall, the shouting vendor, the market setup, the closing-time sale, a seed cone, the headscarf
stall, the cookware stall and the cash tin. Drawn from simple shapes only (no outside artwork, no brand, no writing);
the levels are played by measured difficulty, not in this order. The emojis' shopping cart and balance scale are levels
already, and the fish market and New Year's market stall wait in LevelsToBeAdded, so they are not here: level names
stay unique.

Colours too close together merge into one when a picture is made into a level, so the script stops if any two colours
of a picture are nearer than MIN_DISTANCE (RGB), and if a picture has more than MAX_COLOURS colours.

    python3 Tools/level-art/draw_bazaar.py LevelSources/bazaar

The pictures are drawn 48 x 36; those whose top row and bottom row are each one colour were then made 48 x 48
by Tools/level-art/pad_to_48x48.py (six rows more above and below): run it again after drawing them.

Needs Pillow.
"""
import itertools, math, os, sys
from PIL import Image, ImageDraw

W, H = 48, 36
MIN_DISTANCE = 40
MAX_COLOURS = 6
BG = '#f4e9d3'                                                             # pale straw
INK, DGREY, GREY, WHT = '#2b2f3a', '#59606e', '#9aa3b1', '#ffffff'
RED, DRED, ORG, YEL, GOLD = '#c8372d', '#7e1f1a', '#ea8a2e', '#f3c530', '#b8860b'
GRN, DGRN, LGRN = '#3e9a4f', '#1f5a2c', '#9fd36f'
BLUE, NAVY, PURP, PINK = '#2f6fbf', '#22325e', '#7b4bb5', '#ee8fb3'
BRN, DBRN, TAN, CREAM, SKIN, CLAY = '#9a5f33', '#5a3519', '#d9b07a', '#f7e3a8', '#e8a87c', '#c0643a'

ORDER = ['awning', 'scale-weights', 'shopping-trolley', 'string-bag', 'spice-sacks', 'parsley-bunch',
         'gozleme-griddle', 'tea-tray', 'produce-crate', 'plastic-stool', 'hanging-stall-lamp', 'tarp',
         'tasting-slice', 'paper-bag', 'sapling-stall', 'lace-stall', 'pottery-stall', 'shouting-vendor',
         'market-setup', 'closing-time-sale', 'seed-cone', 'headscarf-stall', 'cookware-stall', 'cash-tin']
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


def table(p, y, top, legs, x0=3, x1=44):                                   # a market table: a top and two legs
    p.rect((x0, y, x1, y + 2), top)
    p.rect((x0 + 2, y + 3, x0 + 3, 33), legs); p.rect((x1 - 3, y + 3, x1 - 2, 33), legs)


def awning(p):
    p.rect((4, 6, 5, 33), DGREY); p.rect((42, 6, 43, 33), DGREY)           # the poles
    for k, x in enumerate(range(2, 46, 4)):                                # a striped awning, scalloped
        c = RED if k % 2 == 0 else WHT
        p.poly([(x + 1, 3), (x + 4, 3), (x + 4, 13), (x, 13)], c)
        p.chord((x, 11, x + 4, 16), 0, 180, c)
    p.rect((1, 2, 46, 3), DRED)                                            # its front bar
    table(p, 25, DRED, DGREY, 4, 43)
    for x in range(8, 40, 5): p.circle(x, 23, 2, RED); p.dot(x, 21, GRN)   # tomatoes on the table


def scale_weights(p):
    for x0, w, h in ((3, 10, 14), (15, 8, 11), (25, 6, 8), (33, 4, 6), (39, 3, 4)):  # brass weights, big to small
        y1 = 30
        p.rect((x0, y1 - h, x0 + w, y1), GOLD)
        p.rect((x0, y1 - h, x0 + w, y1 - h + 1), YEL)                       # their shoulder
        p.rect((x0 + w // 2 - 1, y1 - h - 3, x0 + w // 2 + 1, y1 - h - 1), GOLD); p.rect((x0 + w // 2 - 2, y1 - h - 4, x0 + w // 2 + 2, y1 - h - 3), YEL)
        p.line([(x0 + 1, y1 - h + 3), (x0 + 1, y1 - 1)], YEL)
    for x0 in (6, 22):                                                      # iron weights with a ring
        p.poly([(x0, 33), (x0 + 12, 33), (x0 + 10, 31), (x0 + 2, 31)], INK)
    p.rect((0, 33, 47, 33), DGREY)                                          # the board they stand on


def shopping_trolley(p):
    p.line([(30, 3), (30, 30)], GREY, 2)                                    # the frame
    p.rect((26, 2, 34, 4), DGREY)                                           # the handle
    p.rrect((12, 8, 29, 30), 3, RED)                                        # the tartan bag
    for x in (16, 22, 27): p.line([(x, 9), (x, 29)], NAVY)
    for y in (13, 19, 25): p.line([(13, y), (28, y)], NAVY)
    for x in (17, 23):
        for y in (11, 17, 23): p.dot(x, y, WHT)
    p.rect((14, 7, 27, 9), NAVY)                                            # its drawstring top
    p.line([(30, 30), (18, 31)], GREY, 2)                                   # the foot plate
    p.circle(30, 30, 3, DGREY); p.circle(30, 30, 1, GREY)                   # the wheels


def string_bag(p):
    p.arc((14, 1, 24, 13), 180, 360, GRN); p.arc((24, 1, 34, 13), 180, 360, GRN)  # the handles
    p.rect((13, 7, 35, 8), DGRN)                                            # the rim
    for (x, y, c) in ((17, 13, ORG), (24, 12, ORG), (31, 13, YEL), (20, 19, YEL), (28, 19, ORG), (17, 25, ORG),
                      (24, 25, YEL), (31, 24, ORG), (24, 30, ORG)):        # oranges and lemons inside
        p.circle(x, y, 3, c)
    for k in range(-30, 40, 5):                                             # the net over them
        p.line([(13 + k, 8), (13 + k + 24, 32)], GRN); p.line([(35 - k, 8), (35 - k - 24, 32)], GRN)
    p.rect((0, 0, 12, 35), BG); p.rect((36, 0, 47, 35), BG); p.rect((0, 33, 47, 35), BG)   # trim the net to the bag


def spice_sacks(p):
    for x0, c in ((2, RED), (14, YEL), (26, ORG), (38, BRN)):              # open sacks, rims rolled down
        p.poly([(x0, 32), (x0 + 9, 32), (x0 + 8, 17), (x0 + 1, 17)], TAN)
        p.rect((x0, 15, x0 + 9, 17), BRN)
        p.chord((x0 + 1, 9, x0 + 8, 19), 180, 360, c)                       # the heaped spice
        p.line([(x0 + 2, 22), (x0 + 7, 22)], BRN)
    p.rect((0, 33, 47, 33), BRN)


def parsley_bunch(p):
    for x in range(19, 30, 2): p.line([(x, 20), (24, 32)], GRN)             # the stems
    p.rect((21, 25, 27, 26), RED)                                           # the rubber band
    for (x, y) in ((16, 10), (20, 6), (25, 5), (30, 7), (33, 12), (14, 15), (19, 13), (24, 11), (29, 13), (34, 17),
                   (18, 18), (24, 17), (30, 19)):                          # curly leaf clusters
        p.circle(x, y, 3, DGRN); p.circle(x - 1, y - 1, 2, GRN); p.dot(x, y - 2, LGRN); p.dot(x - 2, y, LGRN)


def gozleme_griddle(p):
    p.chord((4, 14, 43, 30), 180, 360, INK)                                 # the domed griddle
    p.ell((12, 15, 35, 21), CREAM); p.line([(13, 18), (34, 18)], BRN)       # a folded gozleme on it
    for x in (16, 22, 28, 32): p.dot(x, 16, BRN); p.dot(x - 2, 20, BRN)
    p.rect((4, 22, 43, 22), INK)
    for x in range(8, 41, 4):                                               # the fire under it
        p.poly([(x - 2, 31), (x + 2, 31), (x, 24)], RED); p.poly([(x - 1, 31), (x + 1, 31), (x, 27)], ORG)
    p.rect((6, 32, 41, 33), INK)                                            # the hearth stones
    p.rect((10, 6, 37, 7), BRN); p.rect((7, 6, 9, 7), INK); p.rect((38, 6, 40, 7), INK)  # the rolling pin


def tea_tray(p):
    p.ring((21, 1, 26, 5), GREY)                                            # the ring it hangs by
    p.arc((6, 4, 41, 46), 200, 270, GREY); p.arc((6, 4, 41, 46), 270, 340, GREY); p.line([(23, 5), (23, 22)], GREY)
    for x in (12, 19, 28, 35):                                              # tea glasses
        p.poly([(x - 2, 17), (x + 2, 17), (x + 1, 24), (x - 1, 24)], DRED); p.dot(x - 1, 18, CREAM)
        p.rect((x - 3, 25, x + 3, 25), CREAM)                               # saucers
    p.ell((4, 25, 43, 31), GREY); p.ell((7, 26, 40, 29), DGREY)             # the round tray


def produce_crate(p):
    for (x, y) in [(x, y) for y in (10, 14) for x in range(8, 41, 4)]:     # tomatoes heaped above the rim
        p.circle(x + (2 if y == 10 else 0), y, 2, RED); p.dot(x + (2 if y == 10 else 0), y - 2, GRN)
    p.rect((5, 15, 42, 32), TAN)                                            # the crate
    for y in (19, 24, 29): p.line([(5, y), (42, y)], BRN)                   # its slats
    p.rect((5, 15, 6, 32), BRN); p.rect((41, 15, 42, 32), BRN)
    p.rect((20, 20, 27, 22), BRN)                                           # the hand hole


def plastic_stool(p):
    for x0, c, d in ((6, BLUE, NAVY), (25, RED, DRED)):                     # two stools
        p.ell((x0, 8, x0 + 16, 14), c); p.ell((x0 + 6, 10, x0 + 10, 12), d)  # the seat with its hole
        p.poly([(x0 + 1, 12), (x0 + 15, 12), (x0 + 17, 32), (x0 - 1, 32)], c)
        p.poly([(x0 + 4, 18), (x0 + 12, 18), (x0 + 13, 32), (x0 + 3, 32)], BG)  # cut between the legs
        p.line([(x0 + 1, 16), (x0 + 15, 16)], d)
        p.line([(x0 - 1, 32), (x0 + 3, 32)], d); p.line([(x0 + 13, 32), (x0 + 17, 32)], d)


def hanging_stall_lamp(p):
    p.line([(0, 2), (47, 2)], INK)                                          # the wire across the stall
    p.line([(23, 2), (23, 8)], INK)
    p.chord((9, 13, 37, 41), 180, 360, CREAM)                               # the glow
    p.chord((15, 7, 31, 19), 180, 360, GREY); p.rect((22, 7, 24, 9), INK)    # the metal shade
    p.circle(23, 14, 2, YEL)                                                # the bulb
    table(p, 26, BRN, INK)
    for x in range(7, 42, 4): p.circle(x, 24, 1, YEL); p.dot(x, 22, BRN)    # lemons under it


def tarp(p):
    p.rect((5, 8, 6, 33), DGREY); p.rect((41, 8, 42, 33), DGREY)            # poles
    p.poly([(1, 5), (46, 5), (44, 14), (24, 18), (3, 14)], BLUE)            # the tarp, sagging
    p.line([(3, 14), (24, 18), (44, 14)], NAVY)
    for x in (2, 12, 24, 35, 45): p.dot(x, 6, WHT)                          # eyelets
    p.line([(1, 5), (0, 20)], NAVY); p.line([(46, 5), (47, 20)], NAVY)      # ropes
    table(p, 25, TAN, DGREY, 8, 39)
    for x in range(11, 37, 6): p.rect((x, 22, x + 3, 24), WHT)              # cloth bundles on the table


def tasting_slice(p):
    p.chord((3, 12, 27, 36), 180, 360, GRN); p.chord((5, 14, 25, 34), 180, 360, RED)  # a cut watermelon
    for (x, y) in ((10, 19), (15, 17), (20, 19), (13, 21), (18, 21)): p.dot(x, y, INK)
    p.rect((2, 24, 28, 25), GRN)
    p.line([(26, 22), (45, 6)], GREY, 2); p.line([(22, 26), (27, 22)], BRN, 3)  # a knife held out
    p.poly([(36, 12), (44, 5), (45, 12)], RED); p.line([(36, 12), (45, 12)], GRN)  # the slice on its tip
    p.dot(41, 9, INK)


def paper_bag(p):
    p.poly([(12, 9), (34, 9), (36, 32), (10, 32)], TAN)                    # the bag
    p.poly([(12, 9), (34, 9), (33, 6), (13, 6)], BRN)                       # its folded top
    p.line([(12, 9), (10, 32)], BRN); p.line([(23, 13), (23, 30)], BRN)
    for (x, y) in ((30, 30), (34, 33), (38, 30), (40, 33)):                 # cherries spilling out
        p.circle(x, y, 1, RED); p.line([(x, y - 2), (x + 2, y - 5)], DGRN)
    for (x, y) in ((17, 5), (21, 4), (26, 4), (30, 5)): p.circle(x, y, 1, RED)


def sapling_stall(p):
    table(p, 24, BRN, DBRN)
    for k, x in enumerate(range(6, 44, 8)):                                 # saplings in black pots
        h = (9, 13, 10, 14, 11)[k]
        p.poly([(x - 3, 23), (x + 3, 23), (x + 2, 18), (x - 2, 18)], INK)
        p.line([(x, 18), (x, 18 - h // 2)], BRN)
        p.circle(x, 18 - h // 2 - 2, 3, GRN); p.circle(x - 2, 18 - h // 2, 2, DGRN); p.circle(x + 2, 18 - h // 2 - 4, 2, DGRN)


def lace_stall(p):
    p.rect((2, 2, 45, 22), PURP)                                            # the cloth backdrop
    p.line([(2, 3), (45, 3)], BRN)                                          # the line they hang on
    for x in (9, 23, 37):                                                   # round lace doilies
        p.circle(x, 11, 6, WHT)
        for a in range(0, 360, 45):
            p.dot(x + round(4 * math.cos(math.radians(a))), 11 + round(4 * math.sin(math.radians(a))), PURP)
        p.circle(x, 11, 1, PINK)
    table(p, 24, PINK, BRN)
    for x in (8, 20, 32): p.rect((x, 21, x + 8, 23), WHT); p.line([(x, 22), (x + 8, 22)], PINK)  # folded lace


def pottery_stall(p):
    table(p, 26, TAN, DBRN)
    p.ell((4, 12, 14, 25), CLAY); p.rect((7, 8, 11, 12), CLAY); p.rect((6, 7, 12, 8), DBRN)  # a water jug
    p.arc((11, 11, 17, 19), 270, 90, CLAY, 2)
    p.ell((17, 17, 29, 25), CLAY); p.rect((17, 17, 29, 19), DBRN)            # a stew pot
    p.ell((31, 9, 43, 25), CLAY); p.rect((34, 5, 40, 9), CLAY)              # a big jar
    for (x0, x1, y) in ((5, 13, 18), (18, 28, 22), (32, 42, 15), (32, 42, 19)): p.line([(x0, y), (x1, y)], CREAM)


def shouting_vendor(p):
    table(p, 25, BRN, INK, 2, 45)
    for x in range(5, 44, 4): p.circle(x, 23, 2, RED)                      # the produce
    p.rect((17, 16, 30, 24), BLUE)                                          # the apron
    p.circle(24, 10, 5, SKIN)                                               # the head
    p.chord((18, 2, 30, 12), 180, 360, BLUE); p.rect((18, 6, 33, 7), BLUE)  # the cap
    p.dot(23, 9, INK); p.ell((25, 11, 28, 14), INK)                         # an eye, the mouth wide open
    p.rect((13, 14, 16, 22), SKIN); p.rect((31, 9, 33, 15), SKIN)           # one arm up, one hand at the mouth
    for (a, b) in (((35, 6), (39, 3)), ((36, 10), (41, 10)), ((35, 14), (39, 17))): p.line([a, b], RED)  # the shout


def market_setup(p):
    for x in (4, 22, 40): p.rect((x, 6, x + 1, 33), GREY)                   # the frame going up
    p.line([(4, 6), (41, 6)], GREY)
    p.poly([(4, 6), (22, 6), (22, 11), (4, 13)], BLUE)                      # half the tarp on
    p.line([(4, 13), (22, 11)], NAVY)
    p.rrect((24, 28, 40, 33), 2, BLUE); p.line([(24, 30), (40, 30)], NAVY)  # the rest still rolled
    for y in (27, 21):                                                      # crates waiting
        p.rect((7, y, 18, y + 5), TAN); p.line([(7, y + 2), (18, y + 2)], BRN); p.frame((7, y, 18, y + 5), BRN)
    p.line([(26, 27), (38, 12)], BRN, 2)                                    # a pole leaning, not up yet


def closing_time_sale(p):
    p.chord((14, 2, 34, 22), 180, 360, ORG)                                 # the sun going down
    table(p, 24, TAN, BRN)
    for x in range(6, 42, 4): p.circle(x, 22, 2, YEL)                       # the last of the lemons
    for x in range(8, 40, 4): p.circle(x, 19, 2, YEL)
    p.poly([(36, 13), (44, 13), (44, 19), (40, 22), (36, 19)], RED)         # a price tag, cut down
    p.line([(40, 14), (40, 19)], BG); p.line([(38, 17), (40, 19), (42, 17)], BG)


def seed_cone(p):
    p.poly([(14, 8), (34, 8), (24, 33)], WHT)                               # the paper cone
    for y in range(11, 28, 3): p.line([(16 + (y - 8) // 3, y), (32 - (y - 8) // 3, y)], GREY)  # its newsprint
    p.line([(24, 8), (24, 33)], GREY)
    for (x, y) in ((17, 6), (20, 5), (23, 4), (26, 5), (29, 6), (31, 7), (19, 7), (25, 7), (28, 3), (22, 2)):
        p.ell((x - 1, y - 1, x + 1, y + 1), INK); p.dot(x, y, WHT)          # sunflower seeds heaped on top
    for (x, y) in ((36, 29), (39, 31), (34, 32), (41, 28)): p.dot(x, y, INK); p.dot(x + 1, y, INK)  # shells dropped


def headscarf_stall(p):
    p.line([(1, 4), (46, 4)], BRN)                                          # the line
    for k, x in enumerate(range(2, 44, 9)):                                 # folded scarves hanging in triangles
        c, d = ((RED, YEL), (NAVY, RED), (GRN, YEL), (YEL, NAVY), (RED, GRN))[k]
        p.poly([(x, 4), (x + 8, 4), (x + 4, 18)], c)
        for i in range(1, 8, 2): p.dot(x + i, 5, d)
        p.line([(x + 1, 6), (x + 4, 15), (x + 7, 6)], d)
    table(p, 25, BRN, BRN)
    for k, x in enumerate(range(5, 42, 8)): p.rect((x, 22, x + 6, 24), (NAVY, GRN, RED, YEL, NAVY)[k])  # folded piles


def cookware_stall(p):
    table(p, 26, TAN, INK)
    p.rect((4, 15, 18, 25), GREY); p.rect((2, 16, 4, 17), INK); p.rect((18, 16, 20, 17), INK)  # a big pot
    p.rect((4, 13, 18, 14), DGREY); p.rect((10, 11, 12, 12), INK)
    p.rect((22, 19, 31, 25), GREY); p.rect((24, 14, 29, 18), DGREY); p.line([(31, 21), (34, 18)], GREY)  # a double teapot
    p.rect((25, 12, 28, 13), INK)
    p.ell((34, 6, 44, 16), ORG); p.ell((36, 8, 42, 14), DGREY)              # a copper pan hanging up
    p.line([(39, 1), (39, 6)], INK); p.line([(39, 16), (39, 22)], INK)


def cash_tin(p):
    p.poly([(6, 4), (41, 4), (38, 12), (9, 12)], DRED)                      # the open lid
    p.rect((5, 14, 42, 31), RED); p.rect((8, 16, 39, 23), DRED)             # the box and its tray
    for x in (10, 17, 24, 31):                                              # coin wells
        p.circle(x + 2, 19, 2, GOLD)
    p.rect((10, 25, 22, 29), GRN); p.circle(16, 27, 1, LGRN)                # banknotes in front
    p.rect((25, 25, 37, 29), LGRN); p.circle(31, 27, 1, GRN)
    p.rect((5, 12, 42, 13), DRED)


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
        im.convert('RGB').save(os.path.join(out, f'bzr-{slug}.png'))
        print(f'bzr-{slug}: {NAMES[slug]}, {len(cols)} colours, nearest pair {near[0]:.0f}')

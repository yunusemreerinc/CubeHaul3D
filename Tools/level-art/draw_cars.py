"""Draws the Cars theme's added levels (LevelSources/cars), one pixel per cube.

Sixteen vehicles, each on a 48 x 36 board of sky over a road (or sand, snow or grass): ice cream truck, tow truck,
limousine, jeep, convertible, dune buggy, tanker truck, car transporter, school bus, double-decker bus, snowmobile, quad
bike, golf cart, mail truck, vintage car and street sweeper. The theme's first eight (Car, Scooter, Bus, Taxi, Tractor,
Rocket, Fire Truck and Race Car: cube-hunt's and the starter pack's) are unchanged; the theme places every level by its
measured difficulty. None of them is a level of the Land Vehicles or Construction themes. Drawn from simple shapes only
(no outside artwork).

Colours too close together merge into one when a picture is made into a level, so the script stops if any two colours
of a picture are nearer than MIN_DISTANCE (RGB).

    python3 Tools/level-art/draw_cars.py LevelSources/cars

The pictures are drawn 48 x 36 and were then made 48 x 48 by Tools/level-art/pad_to_48x48.py, six rows of sky above and
six of road below: run it again after drawing them.

Needs Pillow.
"""
import itertools, math, os, sys
from PIL import Image, ImageDraw

W, H = 48, 36
MIN_DISTANCE = 40
SKY, ROAD, LINE = '#cde9fb', '#7d8597', '#ffffff'
RED, YEL, BLU, ORG, GRN, WHT, INK, GRY, DGR, BRN, WIN = ('#e63946', '#ffd23f', '#3a86ff', '#ff8c2b', '#2a9d8f', '#ffffff',
                                                        '#2b2d3a', '#c3cad6', '#4a5266', '#8a5a2b', '#7fc8f8')
PINK, TAN, SAND, GRASS, CREAM, MAROON = '#ff9ec4', '#d9a066', '#f2d28b', '#6cbf4a', '#f6deb0', '#7b1e3a'
ORDER = ['ice-cream-truck', 'tow-truck', 'limousine', 'jeep', 'convertible', 'dune-buggy', 'tanker-truck',
         'car-transporter', 'school-bus', 'double-decker-bus', 'snowmobile', 'quad-bike', 'golf-cart', 'mail-truck',
         'vintage-car', 'street-sweeper']
NAMES = {s: ' '.join(w.capitalize() for w in s.split('-')) for s in ORDER}
NAMES['double-decker-bus'] = 'Double-Decker Bus'


def rgb(h): return tuple(int(h[i:i + 2], 16) for i in (1, 3, 5)) + (255,)


class Pic:
    def __init__(self, road=30, dashes=True):
        self.im = Image.new('RGBA', (W, H), rgb(SKY))
        self.d = ImageDraw.Draw(self.im)
        self.rect((0, road, W - 1, H - 1), ROAD)
        if dashes:
            for x in range(1, W, 8): self.rect((x, road + 3, x + 3, road + 3), LINE)  # lane markings
    def ell(self, box, c): self.d.ellipse(box, fill=rgb(c))
    def rect(self, box, c): self.d.rectangle(box, fill=rgb(c))
    def rrect(self, box, r, c): self.d.rounded_rectangle(box, radius=r, fill=rgb(c))
    def poly(self, pts, c): self.d.polygon(pts, fill=rgb(c))
    def line(self, pts, c, w=1): self.d.line(pts, fill=rgb(c), width=w)
    def chord(self, box, a, b, c): self.d.chord(box, a, b, fill=rgb(c))
    def circle(self, x, y, r, c): self.ell((x - r, y - r, x + r, y + r), c)
    def ground(self, c, top=29): self.rect((0, top, W - 1, H - 1), c)
    def wheel(self, cx, cy, r, hub=GRY):
        self.ell((cx - r, cy - r, cx + r, cy + r), INK)
        h = max(1, r // 2)
        self.ell((cx - h, cy - h, cx + h, cy + h), hub)


def ice_cream_truck(p):
    p.rect((3, 11, 36, 27), WHT); p.poly([(36, 15), (42, 15), (45, 20), (45, 27), (36, 27)], WHT)  # box and cab
    p.rect((39, 17, 43, 20), WIN)                                        # windshield
    p.rect((8, 15, 28, 21), INK)                                         # the serving window
    for x in range(8, 29, 4): p.rect((x, 13, x + 1, 14), PINK)           # a striped awning
    p.rect((3, 23, 45, 24), PINK)
    p.poly([(15, 6), (23, 6), (19, 11)], TAN); p.circle(19, 4, 3, PINK)  # a big cone on the roof
    p.rect((44, 22, 45, 23), YEL)
    p.wheel(11, 28, 4); p.wheel(37, 28, 4)


def tow_truck(p):
    p.rect((4, 20, 32, 26), DGR)                                         # the flat back
    p.rect((30, 12, 44, 26), YEL); p.rect((33, 14, 40, 19), WIN)         # the cab
    p.rect((34, 9, 39, 11), ORG)                                         # warning lights
    p.line([(26, 20), (6, 8)], ORG, 2)                                   # the towing boom
    p.line([(6, 8), (6, 17)], INK); p.rect((5, 17, 8, 18), INK)          # its cable and hook
    p.rect((43, 22, 45, 26), INK)
    p.wheel(12, 28, 4); p.wheel(36, 28, 4)


def limousine(p):
    p.poly([(8, 18), (12, 12), (38, 12), (42, 18)], DGR)                 # a long roof
    p.rect((1, 18, 46, 26), DGR)                                         # a very long body
    for x in range(13, 37, 6): p.rect((x, 14, x + 3, 17), WIN)           # many windows
    p.line([(1, 21), (46, 21)], GRY)                                     # a chrome line
    p.rect((45, 19, 46, 20), YEL); p.rect((1, 19, 2, 20), RED)
    p.wheel(9, 27, 4); p.wheel(39, 27, 4)


def jeep(p):
    p.rect((6, 17, 42, 26), GRN)                                         # a boxy body
    p.line([(12, 17), (12, 9), (24, 9), (24, 17)], INK, 2)               # the roll bar of an open top
    p.rect((30, 10, 32, 17), INK); p.rect((31, 11, 31, 16), WIN)         # an upright windshield
    p.wheel(4, 20, 4)                                                    # the spare wheel at the back
    p.rect((40, 19, 42, 21), YEL); p.rect((34, 22, 42, 23), INK)         # headlight and grille
    p.wheel(13, 27, 5); p.wheel(35, 27, 5)


def convertible(p):
    p.poly([(2, 22), (4, 18), (44, 18), (46, 22), (46, 26), (2, 26)], RED)  # a low body, top down
    p.rect((12, 13, 16, 18), BRN); p.rect((20, 13, 24, 18), BRN)        # two seats
    p.line([(29, 18), (32, 12)], WIN, 2)                                 # the windshield
    p.line([(4, 21), (44, 21)], WHT)                                     # a racing stripe
    p.rect((44, 19, 46, 20), YEL); p.rect((2, 19, 3, 20), ORG)
    p.wheel(11, 27, 4); p.wheel(37, 27, 4)


def dune_buggy(p):
    p.ground(SAND, 27); p.chord((24, 22, 60, 40), 180, 360, SAND)        # sand dunes
    p.wheel(10, 25, 6); p.wheel(38, 25, 6)                               # big wheels
    p.poly([(4, 18), (42, 18), (45, 22), (6, 22)], ORG)                  # a light body
    p.line([(13, 18), (18, 7), (30, 7), (34, 18)], INK, 2)               # its tube cage
    p.rect((19, 12, 23, 18), BLU)                                        # the seat
    p.rect((42, 19, 44, 20), YEL)


def tanker_truck(p):
    p.rect((2, 24, 36, 26), DGR)                                         # the chassis
    p.rrect((2, 11, 34, 24), 6, GRY)                                     # the round tank
    for x in (11, 18, 25): p.line([(x, 11), (x, 24)], DGR)               # its bands
    p.rect((14, 9, 20, 11), DGR)                                         # a hatch
    p.rect((36, 13, 46, 26), RED); p.rect((38, 15, 44, 19), WIN)         # the cab
    p.wheel(8, 28, 3); p.wheel(16, 28, 3); p.wheel(40, 28, 3)


def small_car(p, x, y, c):
    p.rect((x, y, x + 12, y + 3), c); p.rect((x + 3, y - 3, x + 9, y), c); p.rect((x + 5, y - 2, x + 7, y - 1), WIN)
    p.rect((x + 2, y + 4, x + 3, y + 4), INK); p.rect((x + 9, y + 4, x + 10, y + 4), INK)


def car_transporter(p):
    p.rect((2, 25, 36, 26), DGR); p.rect((2, 15, 36, 16), DGR)           # two decks
    for x in (2, 19, 35): p.line([(x, 15), (x, 26)], DGR)
    small_car(p, 4, 21, RED); small_car(p, 21, 21, YEL)                  # cars on the lower deck
    small_car(p, 4, 11, GRN); small_car(p, 21, 11, WHT)                  # and on the upper deck
    p.rect((37, 13, 46, 27), BLU); p.rect((40, 15, 45, 19), WIN)         # the cab
    p.wheel(8, 29, 3); p.wheel(28, 29, 3); p.wheel(41, 29, 3)


def school_bus(p):
    p.rrect((2, 10, 45, 27), 3, YEL)                                     # a long yellow bus
    for x in range(6, 34, 6): p.rect((x, 13, x + 4, 18), WIN)            # a row of windows
    p.rect((36, 13, 39, 26), INK); p.rect((41, 13, 45, 18), WIN)         # door and windshield
    p.line([(2, 21), (34, 21)], INK); p.line([(2, 24), (34, 24)], INK)   # black stripes
    p.rect((30, 19, 33, 22), RED)                                        # the stop sign
    p.wheel(10, 28, 4); p.wheel(38, 28, 4)


def double_decker_bus(p):
    p.rrect((4, 2, 44, 27), 3, RED)                                      # a tall bus
    for x in range(7, 42, 6): p.rect((x, 4, x + 4, 9), WIN)              # upper windows
    p.rect((4, 11, 44, 12), CREAM)                                       # a band between the decks
    for x in range(7, 36, 6): p.rect((x, 14, x + 4, 19), WIN)            # lower windows
    p.rect((38, 14, 41, 26), INK)                                        # the door
    p.wheel(12, 28, 4); p.wheel(36, 28, 4)


def snowmobile(p):
    p.ground(WHT, 28)                                                    # snow
    for (x, y) in ((4, 4), (14, 9), (40, 3), (44, 12), (24, 2)): p.rect((x, y, x, y), WHT)  # falling snowflakes
    p.rrect((6, 21, 26, 28), 3, INK)                                     # the track
    for x in (10, 16, 22): p.circle(x, 25, 1, GRY)
    p.poly([(6, 21), (10, 16), (28, 16), (40, 20), (42, 24), (26, 24)], BLU)  # the body
    p.poly([(30, 16), (34, 10), (36, 17)], WIN)                          # windshield
    p.rect((12, 13, 24, 16), INK)                                        # seat
    p.line([(36, 22), (36, 26)], DGR); p.line([(28, 27), (44, 27)], DGR, 2); p.line([(44, 27), (46, 24)], DGR, 2)  # a ski
    p.rect((16, 5, 22, 13), RED); p.circle(19, 3, 2, YEL)                # a rider in a red jacket and a yellow helmet
    p.line([(22, 8), (30, 12)], RED, 2)                                  # holding the handlebar
    for x in (3, 42):                                                    # snowy pine trees
        p.poly([(x - 3, 27), (x, 17), (x + 3, 27)], GRN); p.poly([(x - 1, 20), (x, 17), (x + 1, 20)], WHT)


def quad_bike(p):
    p.ground(TAN, 30)                                                    # a dirt track
    p.wheel(11, 25, 6); p.wheel(37, 25, 6)                               # chunky wheels
    p.poly([(3, 19), (16, 16), (32, 16), (45, 19), (45, 22), (3, 22)], GRN)  # fenders
    p.rect((17, 13, 29, 16), INK)                                        # seat
    p.line([(32, 16), (34, 10)], DGR, 2); p.line([(31, 10), (37, 10)], DGR, 2)  # handlebar
    p.rect((38, 15, 44, 16), DGR); p.rect((3, 15, 9, 16), DGR)           # racks
    p.rect((44, 19, 45, 20), YEL)


def golf_cart(p):
    p.ground(GRASS, 30)                                                  # the green
    p.line([(44, 13), (44, 29)], WHT); p.poly([(44, 13), (47, 15), (44, 17)], RED)  # the flag in the hole
    p.rect((8, 6, 36, 8), GRN)                                           # a canopy
    p.line([(10, 8), (10, 20)], GRY); p.line([(34, 8), (34, 18)], GRY)
    p.poly([(6, 20), (36, 18), (40, 22), (40, 26), (6, 26)], WHT)        # the cart
    p.rect((14, 15, 22, 20), BRN)                                        # seat
    p.rect((2, 11, 5, 22), RED); p.line([(3, 6), (3, 11)], GRY); p.line([(5, 7), (4, 11)], GRY)  # a golf bag with clubs
    p.wheel(12, 28, 3); p.wheel(34, 28, 3)


def mail_truck(p):
    p.rect((4, 10, 34, 27), WHT); p.rect((34, 14, 44, 27), WHT)          # box and cab
    p.rect((36, 16, 42, 21), WIN)
    p.rect((4, 23, 44, 24), BLU)                                         # a blue stripe
    p.rect((11, 13, 27, 21), BLU); p.rect((12, 14, 26, 20), WHT)         # a big envelope
    p.line([(12, 14), (19, 18), (26, 14)], BLU)
    p.rect((43, 19, 44, 20), YEL)
    p.wheel(12, 28, 4); p.wheel(36, 28, 4)


def vintage_car(p):
    p.chord((3, 20, 19, 34), 180, 360, INK); p.chord((29, 20, 45, 34), 180, 360, INK)  # round mudguards
    p.rect((16, 25, 32, 26), INK)                                        # the running board
    p.rect((14, 9, 30, 25), MAROON); p.rect((13, 8, 31, 9), INK)         # an upright cabin
    p.rect((16, 11, 21, 16), WIN); p.rect((23, 11, 28, 16), WIN)
    p.rect((30, 17, 43, 24), MAROON)                                     # the long hood
    p.rect((44, 16, 45, 24), GRY); p.circle(42, 15, 1, YEL)              # radiator and lamp
    p.wheel(11, 28, 4, WHT); p.wheel(37, 28, 4, WHT)                     # spoked wheels


def street_sweeper(p):
    p.rect((4, 12, 34, 26), ORG)                                         # the body
    p.line([(4, 16), (34, 16)], WHT)
    p.rect((34, 10, 44, 26), WHT); p.rect((36, 12, 42, 18), WIN)         # the cab
    p.rect((38, 7, 40, 9), YEL)                                          # a beacon
    p.circle(43, 28, 3, YEL)                                             # the round brush
    for (x, y) in ((39, 28), (47, 28), (43, 24)): p.rect((x, y, x, y), INK)
    for (x, y, r) in ((4, 26, 2), (1, 23, 2), (8, 22, 1)): p.circle(x, y, r, GRY)  # dust left behind
    p.wheel(12, 28, 3); p.wheel(30, 28, 3)


DRAW = {s: globals()[s.replace('-', '_')] for s in ORDER}


if __name__ == '__main__':
    out = sys.argv[1]
    os.makedirs(out, exist_ok=True)
    for slug in ORDER:
        p = Pic(); DRAW[slug](p); im = p.im
        cols = sorted({c[:3] for c in im.get_flattened_data()})
        near = min(((math.dist(a, b), a, b) for a, b in itertools.combinations(cols, 2)), default=(999, None, None))
        if near[0] < MIN_DISTANCE: sys.exit(f'{slug}: colours {near[1]} and {near[2]} are only {near[0]:.0f} apart')
        im.convert('RGB').save(os.path.join(out, f'vehicle-{slug}.png'))
        print(f'vehicle-{slug}: {NAMES[slug]}, {len(cols)} colours, nearest pair {near[0]:.0f}')

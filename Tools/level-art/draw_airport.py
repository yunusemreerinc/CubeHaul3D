"""Draws the Airport theme's levels (LevelSources/airport), one pixel per cube.

Twenty-four things of an airport, each on a 48 x 36 board over a pale sky blue: boarding pass, departure board,
passport, X-ray scanner, metal detector, jet bridge, runway, baggage tractor, luggage trolley, pushback tug,
marshalling wands, radar screen, check-in desk, neck pillow, luggage tag, boarding stairs, hangar, jet engine, seat belt
sign, drinks trolley, in-flight meal, oxygen mask, airplane window and life vest. Drawn from simple shapes only (no
outside artwork, no airline's name, logo or livery and no country's emblem); the levels are played by measured
difficulty, not in this order. The luggage, the baggage claim, passport control, customs and the airplane are emoji
levels already, the control tower, the airliner and the helicopter aircraft things and the windsock a weather thing:
level names stay unique.

Colours too close together merge into one when a picture is made into a level, so the script stops if any two colours
of a picture are nearer than MIN_DISTANCE (RGB).

    python3 Tools/level-art/draw_airport.py LevelSources/airport

The pictures are drawn 48 x 36; those whose top row and bottom row are each one colour were then made 48 x 48
by Tools/level-art/pad_to_48x48.py (six rows more above and below): run it again after drawing them.

Needs Pillow.
"""
import itertools, math, os, sys
from PIL import Image, ImageDraw

W, H = 48, 36
MIN_DISTANCE = 40
BG = '#dbe9f4'                                                             # a pale sky blue
RED, DRED, ORG, YEL, GOLD = '#d93a3a', '#8c2020', '#f08a24', '#f5c022', '#d9a521'
BLUE, LBLUE, NAVY, TEAL = '#3d7bd6', '#8fbfe8', '#22325e', '#2a9d8f'
GRN, DGRN, PURP, CARD, PINK = '#4cae4f', '#1f6b3a', '#7a4fc0', '#c8955a', '#f49ac1'
GREY, LGREY, DGREY, INK, WHT = '#8f98a6', '#b8bec8', '#4f5664', '#262a33', '#ffffff'
ORDER = ['boarding-pass', 'departure-board', 'passport', 'x-ray-scanner', 'metal-detector', 'jet-bridge', 'runway',
         'baggage-tractor', 'luggage-trolley', 'pushback-tug', 'marshalling-wands', 'radar-screen', 'check-in-desk',
         'neck-pillow', 'luggage-tag', 'boarding-stairs', 'hangar', 'jet-engine', 'seat-belt-sign', 'drinks-trolley',
         'inflight-meal', 'oxygen-mask', 'airplane-window', 'life-vest']
NAMES = {s: ' '.join(w.capitalize() for w in s.split('-')) for s in ORDER}
NAMES.update({'x-ray-scanner': 'X-Ray Scanner', 'check-in-desk': 'Check-in Desk', 'inflight-meal': 'In-Flight Meal'})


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


def plane_icon(p, x, y, c):                                                # a little plane seen from above, nose right
    p.rect((x, y + 2, x + 9, y + 3), c); p.poly([(x + 9, y + 2), (x + 11, y + 2.5), (x + 9, y + 3)], c)
    p.poly([(x + 4, y + 2), (x + 6, y + 2), (x + 3, y - 2), (x + 2, y - 2)], c)
    p.poly([(x + 4, y + 3), (x + 6, y + 3), (x + 3, y + 7), (x + 2, y + 7)], c)
    p.poly([(x, y + 2), (x + 2, y + 2), (x, y)], c)                         # the tail


def boarding_pass(p):
    p.rrect((2, 6, 45, 30), 2, WHT)                                        # the pass
    p.rrect((2, 6, 45, 12), 2, BLUE); p.rect((2, 10, 45, 12), BLUE)        # its band
    plane_icon(p, 6, 14, BLUE)
    for y in (15, 19, 23): p.line([(20, y), (31 - (y % 3) * 2, y)], GREY)  # from, to, seat
    for y in range(7, 30, 2): p.dot(34, y, GREY)                           # the tear line
    for x in range(37, 43, 2): p.line([(x, 15), (x, 27)], INK)             # the stub's barcode
    p.line([(38, 15), (38, 27)], INK)


def departure_board(p):
    p.rect((1, 2, 46, 33), DGREY); p.rect((3, 4, 44, 31), INK)             # the board
    for k, y in enumerate(range(7, 30, 4)):                                # the flights
        p.rect((5, y, 9, y + 1), YEL); p.rect((12, y, 25 - (k * 3) % 7, y + 1), YEL)
        p.rect((30, y, 34, y + 1), YEL)
        p.rect((38, y, 42, y + 1), RED if k == 2 else GRN)                 # boarding, or delayed


def passport(p):
    p.rect((32, 8, 44, 30), WHT); p.rect((32, 8, 44, 11), BLUE)            # a boarding pass tucked in
    p.rrect((8, 3, 36, 33), 2, NAVY)                                       # the passport
    p.ring((14, 12, 30, 28), GOLD); p.line([(14, 20), (30, 20)], GOLD)     # an emblem of no country
    p.arc((18, 12, 26, 28), 90, 270, GOLD); p.arc((18, 12, 26, 28), 270, 90, GOLD)
    p.line([(14, 7), (30, 7)], GOLD); p.line([(17, 30), (27, 30)], GOLD)   # its title


def x_ray_scanner(p):
    p.rect((0, 24, 47, 27), DGREY)                                         # the belt
    for x in (3, 44): p.rect((x, 27, x + 1, 35), DGREY)
    p.rect((12, 10, 36, 24), LGREY); p.rect((15, 14, 33, 24), INK)         # the tunnel
    for x in range(16, 33, 3): p.line([(x, 14), (x, 21)], DGREY)           # its flaps
    p.rrect((2, 16, 11, 24), 1, RED); p.rect((5, 14, 8, 16), INK)          # a bag going in
    p.rect((18, 1, 30, 9), DGREY); p.rect((19, 2, 29, 8), LBLUE)           # the screen
    p.rect((21, 4, 27, 7), RED); p.rect((23, 3, 25, 4), RED)


def metal_detector(p):
    p.rect((0, 33, 47, 35), GREY)                                          # the floor
    p.rect((8, 4, 39, 9), DGREY)                                           # the top
    p.circle(21, 6, 1, GRN); p.circle(26, 6, 1, RED)                       # its lamps
    p.rect((8, 9, 13, 33), LGREY); p.rect((34, 9, 39, 33), LGREY)          # the sides
    for y in range(12, 31, 4): p.line([(10, y), (11, y)], DGREY); p.line([(36, y), (37, y)], DGREY)
    p.rect((14, 31, 33, 33), DGREY)                                        # the mat


def jet_bridge(p):
    p.rect((0, 6, 9, 33), DGREY)                                           # the terminal
    for y in (9, 15, 21): p.rect((2, y, 7, y + 3), BLUE)
    p.poly([(9, 10), (30, 13), (30, 21), (9, 20)], LGREY)                  # the bridge
    p.poly([(9, 18), (30, 19), (30, 21), (9, 20)], DGREY)
    p.line([(19, 21), (19, 30)], INK, 2); p.circle(19, 31, 2, INK)         # its wheel leg
    p.ell((26, 4, 70, 30), WHT)                                            # the plane's nose
    p.rrect((33, 10, 37, 18), 1, DGREY)                                    # its door
    for x in (41, 45): p.rrect((x, 11, x + 2, 14), 1, BLUE)
    p.poly([(26, 18), (46, 18), (46, 19), (27, 21)], BLUE)                 # a stripe
    p.rect((0, 33, 47, 35), DGREY)


def runway(p):
    p.rect((0, 12, 47, 35), GRN)                                           # the grass
    p.poly([(20, 12), (27, 12), (44, 35), (3, 35)], DGREY)                 # the runway in perspective
    for (y0, y1) in ((13, 14), (17, 19), (23, 26)): p.rect((23, y0, 24, y1), WHT)  # its centre line
    for x in (8, 12, 16, 31, 35, 39): p.rect((x, 31, x + 1, 35), WHT)      # the threshold bars
    for (x, y) in ((19, 13), (28, 13), (14, 20), (33, 20), (8, 28), (39, 28)): p.dot(x, y, YEL)  # edge lights


def baggage_tractor(p):
    p.rect((0, 33, 47, 35), GREY)
    for x0 in (16, 32):                                                    # two baggage carts
        p.rect((x0, 22, x0 + 13, 28), GREY)
        p.circle(x0 + 3, 30, 2, INK); p.circle(x0 + 10, 30, 2, INK)
    p.rect((17, 14, 22, 21), RED); p.rect((23, 16, 28, 21), BLUE)          # the bags on them
    p.rect((33, 13, 39, 21), BLUE); p.rect((40, 17, 44, 21), RED)
    p.line([(13, 26), (16, 26)], INK); p.line([(29, 26), (32, 26)], INK)   # the tow bars
    p.rect((1, 18, 13, 27), YEL); p.rect((3, 12, 9, 18), YEL); p.rect((4, 13, 8, 17), BG)  # the tractor
    p.circle(4, 29, 3, INK); p.circle(11, 30, 2, INK)


def luggage_trolley(p):
    p.line([(36, 4), (40, 30)], GREY, 2); p.line([(33, 4), (39, 4)], GREY, 2)  # the handle
    p.rect((6, 28, 40, 30), GREY)                                          # the base
    p.circle(10, 32, 2, INK); p.circle(35, 32, 2, INK)
    p.rrect((8, 16, 33, 27), 2, RED); p.rect((18, 13, 23, 16), INK)        # a big suitcase
    p.rrect((11, 6, 28, 15), 2, TEAL); p.rect((17, 4, 22, 6), INK)         # a smaller one on top
    for x in (14, 27): p.line([(x, 17), (x, 26)], DRED)


def pushback_tug(p):
    p.rect((0, 33, 47, 35), DGREY)
    p.ell((14, -6, 70, 18), WHT)                                           # the plane's nose above
    for x in (24, 29): p.rrect((x, 5, x + 3, 8), 1, BLUE)
    p.line([(36, 18), (36, 27)], DGREY, 2); p.circle(36, 29, 3, INK)       # its nose wheel
    p.line([(18, 27), (33, 28)], DGREY, 2)                                 # the tow bar
    p.rect((2, 22, 19, 30), YEL); p.rect((6, 17, 13, 22), DGREY); p.rect((7, 18, 12, 21), BG)  # the tug
    p.circle(6, 31, 2, INK); p.circle(15, 31, 2, INK)


def marshalling_wands(p):
    for (a, b) in (((10, 33), (20, 3)), ((37, 33), (27, 3))):              # two lit wands raised
        p.line([a, b], ORG, 4)
        p.line([b, (b[0] + (a[0] - b[0]) // 6, b[1] + (a[1] - b[1]) // 6)], YEL, 4)
        p.line([a, (a[0] + (b[0] - a[0]) // 5, a[1] + (b[1] - a[1]) // 5)], INK, 5)  # the grips
    for (x, y) in ((17, 2), (23, 4), (30, 2)): p.dot(x, y, YEL)


def radar_screen(p):
    p.rect((4, 1, 43, 35), DGREY)                                          # the console
    p.circle(23, 18, 15, INK)                                              # the scope
    for r in (14, 10, 6): p.ring((23 - r, 18 - r, 23 + r, 18 + r), DGRN)
    p.line([(9, 18), (37, 18)], DGRN); p.line([(23, 4), (23, 32)], DGRN)
    p.d.pieslice((9, 4, 37, 32), 300, 340, fill=rgb(GRN))                  # the sweep
    for (x, y) in ((31, 10), (14, 24), (28, 27)): p.rect((x, y, x + 1, y + 1), GRN)  # blips


def check_in_desk(p):
    p.rect((26, 1, 40, 9), INK); p.rect((28, 3, 31, 7), YEL); p.rect((33, 4, 38, 6), YEL)  # the desk's screen
    p.line([(33, 9), (33, 14)], DGREY)
    p.rect((2, 18, 30, 35), BLUE); p.rect((2, 16, 30, 18), INK)            # the counter
    for x in (6, 14, 22): p.line([(x, 20), (x, 33)], DGREY)
    p.rect((31, 28, 46, 32), DGREY); p.rect((31, 32, 46, 35), INK)         # the bag belt and its scale
    p.rrect((33, 14, 44, 27), 2, RED); p.rect((37, 11, 40, 14), INK)       # a suitcase on it


def neck_pillow(p):
    p.ell((4, 2, 44, 34), PURP)                                            # the pillow
    p.ell((15, 11, 33, 33), BG); p.rect((19, 22, 29, 35), BG)              # the gap for the neck
    p.arc((7, 5, 41, 31), 200, 340, PINK, 1)                               # its seam
    p.rect((30, 22, 35, 25), WHT)                                          # the strap that closes it


def luggage_tag(p):
    p.arc((4, 2, 24, 22), 180, 360, DGREY, 2); p.line([(4, 12), (10, 18)], DGREY, 2)  # the strap
    p.poly([(14, 10), (40, 10), (44, 14), (44, 32), (14, 32)], ORG)        # the tag
    p.circle(19, 15, 2, BG); p.ring((16, 12, 22, 18), DGREY)               # its hole
    p.rect((18, 21, 41, 29), WHT)                                          # the name window
    for y in (23, 26): p.line([(20, y), (37 - y % 5, y)], DGREY)


def boarding_stairs(p):
    p.rect((0, 33, 47, 35), DGREY)
    p.ell((-34, -6, 18, 24), WHT); p.rect((0, 16, 16, 18), BLUE)           # the plane, its stripe
    p.rect((10, 3, 14, 12), DGREY)                                         # and its open door
    for k in range(9): p.rect((14 + 2 * k, 12 + 2 * k, 18 + 2 * k, 13 + 2 * k), DGREY)  # the steps
    p.line([(14, 8), (33, 22)], INK, 1)                                    # the rail
    p.rect((26, 28, 46, 32), BLUE); p.rect((38, 22, 46, 28), BLUE); p.rect((40, 23, 44, 26), WHT)  # the truck
    p.circle(29, 33, 2, INK); p.circle(42, 33, 2, INK)


def hangar(p):
    p.rect((0, 32, 47, 35), DGREY)
    p.ell((2, 4, 45, 56), LGREY)                                           # the arched hangar
    for x in (8, 16, 31, 39): p.line([(x, 12), (x, 31)], DGREY)
    p.rect((12, 16, 35, 31), INK)                                          # its open door
    p.poly([(23, 18), (27, 18), (29, 27), (21, 27)], WHT)                  # a plane's tail inside
    p.rect((14, 27, 33, 30), WHT)
    p.rect((25, 18, 27, 21), RED)


def jet_engine(p):
    p.circle(23, 17, 16, WHT)                                              # the nacelle
    p.circle(23, 17, 13, INK)
    for a in range(0, 360, 24):                                            # the fan blades
        r = math.radians(a); p.line([(23 + 3 * math.cos(r), 17 + 3 * math.sin(r)), (23 + 12 * math.cos(r + 0.3), 17 + 12 * math.sin(r + 0.3))], GREY)
    p.circle(23, 17, 4, LGREY); p.line([(21, 16), (25, 18)], DGREY)       # the spinner and its swirl
    p.rect((6, 33, 40, 35), DGREY)


def seat_belt_sign(p):
    p.rrect((2, 8, 45, 28), 4, LGREY)                                      # the panel
    for x0 in (6, 26):
        p.rrect((x0, 11, x0 + 15, 25), 2, WHT)                             # two lit signs
    p.rect((8, 17, 19, 19), INK); p.rect((11, 16, 16, 20), DGREY); p.rect((12, 17, 15, 19), WHT)  # a buckled belt
    p.rect((30, 13, 33, 22), INK); p.rect((30, 19, 38, 22), INK); p.rect((31, 22, 32, 24), INK); p.rect((36, 22, 37, 24), INK)  # a seat
    p.circle(23, 31, 1, YEL)                                               # a reading light


def drinks_trolley(p):
    p.rect((8, 12, 40, 32), DGREY)                                         # the trolley
    for y in (14, 20, 26): p.rect((10, y, 38, y + 4), LGREY)               # its drawers
    for y in (16, 22, 28): p.rect((22, y, 26, y), DGREY)
    for (x, c) in ((10, RED), (16, BLUE)): p.rect((x, 1, x + 3, 11), c); p.rect((x + 1, 0, x + 2, 1), c)  # bottles
    for x in (25, 30, 35): p.rect((x, 6, x + 3, 11), WHT)                  # cups
    for x in (11, 36): p.circle(x, 33, 2, DGREY)


def inflight_meal(p):
    p.rect((2, 4, 45, 33), GREY)                                           # the tray
    p.rect((4, 6, 26, 20), WHT); p.rect((6, 8, 24, 18), ORG)               # the hot dish
    p.rect((28, 6, 43, 14), WHT); p.ell((30, 7, 41, 13), GRN)              # a salad
    p.ell((28, 16, 36, 22), CARD); p.ell((38, 16, 43, 22), WHT)            # a roll and the butter
    p.rect((4, 23, 16, 31), WHT); p.ell((6, 24, 14, 30), CARD)             # a cake
    p.rect((19, 23, 26, 31), WHT)                                          # a cup
    p.line([(30, 26), (43, 26)], WHT, 2); p.line([(30, 29), (43, 29)], WHT, 2)  # cutlery


def oxygen_mask(p):
    p.rect((4, 0, 43, 5), LGREY); p.rect((14, 5, 33, 7), DGREY)            # the ceiling panel, open
    p.line([(23, 7), (23, 18)], WHT); p.line([(21, 7), (17, 19)], WHT)     # the tubes
    p.ell((16, 18, 30, 30), YEL); p.ell((19, 21, 27, 28), ORG)             # the cup
    p.arc((10, 14, 36, 36), 200, 340, DGREY, 1)                            # its strap
    p.rect((26, 9, 34, 16), YEL)                                           # the bag


def airplane_window(p):
    p.rect((0, 0, 47, 35), LGREY)                                          # the cabin wall
    p.rrect((11, 2, 36, 33), 11, WHT)                                      # the window's frame
    p.rrect((14, 5, 33, 30), 9, LBLUE)                                     # the sky outside
    p.ell((16, 9, 26, 14), WHT); p.ell((22, 13, 32, 17), WHT)              # clouds
    p.poly([(14, 24), (33, 19), (33, 23), (14, 28)], GREY)                 # the wing
    p.rect((14, 3, 33, 6), DGREY)                                          # the half-drawn shade


def life_vest(p):
    p.poly([(6, 6), (18, 2), (21, 4), (17, 34), (6, 30)], YEL)             # the left half
    p.poly([(41, 6), (29, 2), (26, 4), (30, 34), (41, 30)], YEL)           # the right half
    p.ell((17, 0, 30, 8), BG)                                              # the neck
    p.line([(4, 24), (43, 24)], INK, 2)                                    # the waist strap
    p.rect((21, 22, 26, 26), DGREY)                                        # its buckle
    p.rect((10, 30, 12, 35), RED); p.rect((35, 30, 37, 35), RED)           # the pull tabs
    p.circle(37, 12, 2, ORG); p.line([(37, 14), (38, 18)], ORG)            # the whistle


DRAW = {s: globals()[s.replace('-', '_')] for s in ORDER}


if __name__ == '__main__':
    out = sys.argv[1]
    os.makedirs(out, exist_ok=True)
    for slug in ORDER:
        p = Pic(); DRAW[slug](p); im = p.im
        cols = sorted({c[:3] for c in im.get_flattened_data()})
        near = min(((math.dist(a, b), a, b) for a, b in itertools.combinations(cols, 2)), default=(999, None, None))
        if near[0] < MIN_DISTANCE: sys.exit(f'{slug}: colours {near[1]} and {near[2]} are only {near[0]:.0f} apart')
        im.convert('RGB').save(os.path.join(out, f'apt-{slug}.png'))
        print(f'apt-{slug}: {NAMES[slug]}, {len(cols)} colours, nearest pair {near[0]:.0f}')

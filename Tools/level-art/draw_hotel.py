"""Draws the Hotel theme's levels (LevelSources/hotel), one pixel per cube.

Twenty-four things of a hotel, each on a 48 x 36 board over a pale peach: key card lock, do not disturb sign, key rack,
revolving door, minibar, bathrobe, slippers, rolled towels, pillow mint, toiletries, ice bucket, room safe, luggage rack,
room service tray, sun lounger, room number, hair dryer, ironing board, chandelier, clothes hanger, hot tub, nightstand,
chafing dish and trouser press. Drawn from simple shapes only (no outside artwork, no hotel's name, logo or emblem); the
levels are played by measured difficulty, not in this order. The hotel, the bellhop bell, the bed, the door, the key,
the elevator, the shower, the soap and the swimming pool are emojis already, the hotel sign a road sign, the luggage
trolley and the check-in desk airport things, the circulation desk a library thing and the kettle a kitchen tool: level
names stay unique.

Colours too close together merge into one when a picture is made into a level, so the script stops if any two colours
of a picture are nearer than MIN_DISTANCE (RGB).

    python3 Tools/level-art/draw_hotel.py LevelSources/hotel

The pictures are drawn 48 x 36; those whose top row and bottom row are each one colour were then made 48 x 48
by Tools/level-art/pad_to_48x48.py (six rows more above and below): run it again after drawing them.

Needs Pillow.
"""
import itertools, math, os, sys
from PIL import Image, ImageDraw

W, H = 48, 36
MIN_DISTANCE = 40
BG = '#f1e0d2'                                                             # a pale peach
WOOD, DWOOD, LWOOD = '#a0673a', '#5e3a1e', '#d8a86b'
RED, ORG, YEL, GOLD = '#c0392b', '#e9822f', '#f2c230', '#d4a017'
BLUE, LBLUE, NAVY, TEAL = '#2f6db5', '#8fbfe8', '#22325e', '#2a9d8f'
GRN, PINK = '#3f9a52', '#ef8fb5'
GREY, DGREY, INK, WHT, CREAM = '#8f98a6', '#4f5664', '#262a33', '#ffffff', '#fbe4a0'
ORDER = ['key-card-lock', 'do-not-disturb-sign', 'key-rack', 'revolving-door', 'minibar', 'bathrobe', 'slippers',
         'rolled-towels', 'pillow-mint', 'toiletries', 'ice-bucket', 'room-safe', 'luggage-rack', 'room-service-tray',
         'sun-lounger', 'room-number', 'hair-dryer', 'ironing-board', 'chandelier', 'clothes-hanger', 'hot-tub',
         'nightstand', 'chafing-dish', 'trouser-press']
NAMES = {s: ' '.join(w.capitalize() for w in s.split('-')) for s in ORDER}
NAMES.update({'do-not-disturb-sign': 'Do Not Disturb Sign'})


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


def key_card_lock(p):
    p.rect((8, 0, 39, 35), WOOD)                                           # the room door
    p.rrect((25, 9, 35, 27), 2, DGREY)                                     # the lock
    p.line([(27, 12), (33, 12)], WOOD)                                     # its card slot
    p.circle(30, 23, 1, GRN)                                               # the green light: open
    p.rect((27, 2, 33, 11), WHT)                                           # the key card going in
    p.rect((13, 18, 26, 20), GOLD); p.circle(26, 19, 2, GOLD)              # the lever handle


def do_not_disturb_sign(p):
    p.rect((6, 0, 41, 35), WOOD)                                           # the door
    p.rrect((13, 3, 34, 34), 3, RED)                                       # the door hanger
    p.circle(23, 6, 3, WOOD); p.circle(23, 6, 2, GOLD)                     # hung on the knob
    p.circle(22, 20, 6, YEL); p.circle(25, 18, 5, RED)                     # a crescent moon
    for x, y, s in ((27, 23, 3), (30, 19, 2), (32, 15, 2)):                # Zzz
        p.line([(x, y), (x + s, y), (x, y + s), (x + s, y + s)], WHT)
    p.rect((16, 29, 31, 30), WHT)                                          # the line of writing


def key_rack(p):
    p.rect((4, 2, 43, 33), WOOD)                                           # the board
    for k, (x, y) in enumerate((x, y) for y in (5, 14, 23) for x in (7, 16, 25, 34)):
        p.rect((x, y, x + 6, y + 7), DWOOD)                                # a pigeonhole
        p.dot(x + 3, y + 1, GOLD)                                          # its hook
        if k % 5 != 2:                                                     # a key left on it, with its tag
            p.line([(x + 3, y + 1), (x + 3, y + 3)], GOLD)
            p.rrect((x + 1, y + 3, x + 5, y + 7), 1, RED if k % 2 else BLUE)


def revolving_door(p):
    p.rect((6, 2, 41, 5), DGREY)                                           # the canopy
    p.rect((10, 6, 37, 32), LBLUE)                                         # the glass drum
    p.rect((10, 6, 11, 32), DGREY); p.rect((36, 6, 37, 32), DGREY)         # its sides
    for x in (17, 23, 30): p.rect((x, 6, x + 1, 32), DGREY)                # the wings, turning
    for x0, x1 in ((12, 16), (19, 22), (25, 29), (32, 35)): p.line([(x0, 19), (x1, 19)], GOLD)  # push bars
    for x in (13, 26): p.line([(x, 10), (x + 3, 7)], WHT); p.line([(x, 14), (x + 3, 11)], WHT)  # glints
    p.rect((6, 33, 41, 35), DGREY)                                         # the floor plate


def minibar(p):
    p.rect((10, 4, 37, 34), WOOD)                                          # the cabinet
    p.rect((13, 7, 34, 29), INK)                                           # its glass door, dark inside
    p.line([(13, 18), (34, 18)], WOOD)                                     # the shelf
    for k, x in enumerate(range(15, 33, 4)):                               # bottles on the shelf
        p.rect((x, 11, x + 2, 17), (GRN, RED, YEL)[k % 3]); p.rect((x + 1, 9, x + 1, 10), (GRN, RED, YEL)[k % 3])
    for k, x in enumerate(range(15, 33, 5)):                               # cans below
        p.rect((x, 23, x + 3, 28), (RED, YEL, GRN)[k % 3])
    p.rect((31, 31, 35, 32), YEL)                                          # the price list


def bathrobe(p):
    p.line([(23, 0), (23, 3)], GOLD)                                       # the hook
    p.poly([(15, 5), (7, 22), (11, 24), (17, 12)], WHT)                    # the sleeves
    p.poly([(32, 5), (40, 22), (36, 24), (30, 12)], WHT)
    p.poly([(15, 4), (32, 4), (36, 34), (11, 34)], WHT)                    # the robe
    p.line([(18, 4), (24, 20)], GREY); p.line([(29, 4), (24, 20)], GREY)   # the shawl collar
    p.line([(24, 20), (24, 34)], GREY)
    p.frame((14, 25, 19, 29), GREY)                                        # a pocket
    p.rect((12, 20, 35, 22), BLUE)                                         # the belt
    p.line([(22, 22), (20, 29)], BLUE); p.line([(26, 22), (28, 29)], BLUE)


def slippers(p):
    for x0, y0 in ((7, 4), (26, 2)):
        p.ell((x0, y0, x0 + 14, y0 + 30), GREY)                            # the sole's edge
        p.ell((x0 + 1, y0 + 1, x0 + 13, y0 + 29), WHT)                     # the terry sole
        p.ell((x0, y0, x0 + 14, y0 + 13), LBLUE)                           # the band over the toes
        p.rect((x0, y0 + 9, x0 + 14, y0 + 11), LBLUE)
        p.circle(x0 + 7, y0 + 6, 1, GOLD)                                  # a little embroidered dot


def rolled_towels(p):
    p.rect((4, 31, 43, 35), WOOD)                                          # the basket
    for x in range(6, 43, 4): p.line([(x, 31), (x, 35)], DWOOD)
    for x, y in ((12, 25), (24, 25), (36, 25), (18, 15), (30, 15), (24, 5)):
        p.circle(x, y, 6, WHT)                                             # a rolled towel, end on
        p.ring((x - 3, y - 3, x + 3, y + 3), GREY)                         # its spiral
        p.dot(x, y, GREY)
        p.arc((x - 6, y - 6, x + 6, y + 6), 20, 160, GREY)


def pillow_mint(p):
    p.rrect((3, 5, 44, 32), 9, GREY)                                       # the pillow's seam
    p.rrect((4, 6, 43, 31), 8, WHT)                                        # the pillow
    p.line([(12, 9), (35, 9)], GREY); p.line([(12, 28), (35, 28)], GREY)
    p.rect((19, 15, 28, 22), GRN)                                          # the mint, in its foil
    p.rect((19, 17, 28, 19), GOLD)                                         # its band
    p.poly([(19, 16), (15, 14), (15, 23), (19, 21)], GRN); p.poly([(28, 16), (32, 14), (32, 23), (28, 21)], GRN)


def toiletries(p):
    p.rect((3, 31, 44, 33), GREY)                                          # the tray
    p.rect((7, 10, 15, 30), BLUE); p.rect((9, 6, 13, 9), WHT)              # shampoo
    p.rect((8, 17, 14, 22), WHT)
    p.rect((19, 13, 27, 30), LBLUE); p.rect((22, 8, 24, 12), GREY)         # lotion with its pump
    p.rect((22, 7, 27, 8), GREY); p.rect((20, 19, 26, 24), WHT)
    p.rrect((31, 20, 41, 30), 3, PINK); p.rect((31, 18, 41, 20), WHT)      # a jar of cream
    p.rect((33, 23, 39, 26), WHT)


def ice_bucket(p):
    p.poly([(11, 12), (36, 12), (33, 33), (14, 33)], GREY)                 # the bucket
    p.ell((10, 9, 37, 15), DGREY)                                          # its rim
    for x, y in ((13, 5), (19, 3), (25, 6), (30, 4)):
        p.rect((x, y, x + 5, y + 6), LBLUE); p.line([(x + 1, y + 1), (x + 2, y + 1)], WHT)  # ice cubes
    p.ring((5, 16, 11, 22), DGREY); p.ring((36, 16, 42, 22), DGREY)        # the handles
    p.line([(16, 18), (31, 18)], DGREY)
    p.line([(34, 0), (24, 10)], GOLD); p.line([(39, 1), (27, 10)], GOLD)   # the tongs


def room_safe(p):
    p.rect((8, 5, 39, 32), DGREY)                                          # the safe
    p.rect((11, 8, 36, 29), GREY)                                          # its door
    p.rect((14, 11, 26, 14), GRN)                                          # the display
    for x in (15, 19, 23):
        for y in (17, 21, 25): p.rect((x, y, x + 1, y + 1), WHT)           # the keypad
    p.circle(31, 19, 3, INK); p.line([(31, 19), (33, 17)], WHT)            # the handle
    p.rect((11, 12, 12, 14), INK); p.rect((11, 23, 12, 25), INK)           # the hinges


def luggage_rack(p):
    p.line([(8, 15), (39, 34)], DWOOD, 2); p.line([(39, 15), (8, 34)], DWOOD, 2)  # the folding legs
    p.rect((6, 13, 41, 14), WOOD)                                          # the rails
    for x in (12, 22, 32): p.rect((x, 12, x + 3, 15), BLUE)                # the straps
    p.rrect((9, 1, 38, 12), 2, RED)                                        # a suitcase on it
    p.rect((14, 4, 16, 6), GOLD); p.rect((31, 4, 33, 6), GOLD)             # its latches
    p.line([(9, 7), (38, 7)], DWOOD)


def room_service_tray(p):
    p.ell((9, 8, 38, 44), GREY)                                            # the cloche
    p.rect((0, 27, 47, 35), BG)
    p.ell((2, 25, 45, 33), DGREY)                                          # the tray
    p.rect((9, 26, 38, 27), DGREY)
    p.circle(23, 6, 2, DGREY)                                              # the knob
    p.arc((13, 11, 30, 40), 200, 250, WHT, 2)                              # its shine
    p.poly([(38, 22), (45, 18), (44, 27)], RED)                            # a napkin


def sun_lounger(p):
    p.rect((0, 28, 47, 35), TEAL)                                          # the pool
    for x in range(2, 46, 8): p.line([(x, 31), (x + 2, 30), (x + 4, 31)], LBLUE)
    p.line([(10, 22), (10, 27)], DGREY); p.line([(32, 22), (32, 27)], DGREY)  # the legs
    p.line([(38, 21), (40, 27)], DGREY)
    p.rect((8, 20, 34, 22), WHT)                                           # the seat
    p.poly([(34, 20), (36, 22), (44, 8), (42, 6)], WHT)                    # the backrest
    p.rect((14, 19, 28, 20), BLUE)                                         # a towel laid on it
    p.poly([(36, 18), (38, 19), (42, 11), (40, 10)], BLUE)


DIGITS = {'2': ['111', '001', '111', '100', '111'], '1': ['010', '110', '010', '010', '111'],
          '4': ['101', '101', '111', '001', '001']}


def room_number(p):
    p.rect((4, 0, 43, 35), WOOD)                                           # the door
    p.rrect((8, 6, 39, 29), 3, GOLD)                                       # the plate
    p.rrect((10, 8, 37, 27), 2, DWOOD)
    for k, ch in enumerate('214'):                                         # the room's number
        for r, row in enumerate(DIGITS[ch]):
            for c, bit in enumerate(row):
                if bit == '1': p.rect((13 + k * 8 + c * 2, 10 + r * 3, 14 + k * 8 + c * 2, 12 + r * 3), GOLD)


def hair_dryer(p):
    p.ell((20, 4, 38, 20), PINK)                                           # the body
    p.rect((6, 8, 24, 16), PINK)                                           # the nozzle
    p.rect((3, 9, 6, 15), DGREY)
    p.ell((34, 7, 40, 17), DGREY)                                          # the vent
    p.poly([(24, 18), (31, 18), (28, 32), (23, 32)], PINK)                 # the handle
    p.rect((25, 22, 27, 24), WHT)                                          # the switch
    p.line([(25, 32), (24, 35)], DGREY)                                    # the cord
    for y in (7, 12, 17): p.arc((-6, y - 3, 2, y + 3), 270, 90, LBLUE)     # warm air blowing


def ironing_board(p):
    p.line([(10, 16), (30, 34)], GREY, 2); p.line([(30, 16), (10, 34)], GREY, 2)  # the legs
    p.poly([(3, 11), (36, 10), (45, 13), (36, 17), (3, 16)], LBLUE)        # the board's cover
    for x in range(6, 38, 5): p.dot(x, 13 + (x % 2), BLUE)                 # its pattern
    p.poly([(26, 10), (40, 10), (37, 4), (29, 4)], RED)                    # the iron
    p.rect((25, 9, 41, 10), GREY)                                          # its plate
    p.line([(30, 4), (30, 1), (36, 1), (36, 4)], RED)                      # its handle


def chandelier(p):
    p.rect((22, 0, 25, 28), GOLD)                                          # the stem
    p.ell((20, 27, 27, 33), GOLD)
    p.arc((5, 6, 42, 26), 0, 180, GOLD, 2)                                 # the lower arms
    p.arc((13, 4, 34, 14), 0, 180, GOLD, 2)                                # the upper arms
    for x, y in ((6, 16), (41, 16), (11, 23), (36, 23), (14, 9), (33, 9)):
        p.rect((x - 1, y - 6, x + 1, y - 1), WHT)                          # candles
        p.ell((x - 1, y - 9, x + 1, y - 6), YEL)                           # their flames
    for x, y in ((9, 21), (16, 26), (31, 26), (38, 21), (18, 14), (29, 14), (23, 34)):
        p.line([(x, y), (x, y + 2)], LBLUE)                                # crystal drops


def clothes_hanger(p):
    p.poly([(8, 22), (39, 22), (36, 35), (11, 35)], LBLUE)                 # a shirt
    p.poly([(8, 22), (3, 33), (8, 34), (12, 26)], LBLUE); p.poly([(39, 22), (44, 33), (39, 34), (35, 26)], LBLUE)
    p.poly([(19, 21), (24, 27), (29, 21)], WHT)                            # its collar
    for y in (28, 31, 34): p.dot(24, y, WHT)                               # its buttons
    p.arc((20, 0, 28, 8), 180, 360, GREY, 2); p.line([(28, 4), (24, 10)], GREY)  # the hook
    p.line([(24, 10), (4, 23)], WOOD, 3); p.line([(24, 10), (43, 23)], WOOD, 3)  # the wooden hanger
    p.line([(5, 23), (42, 23)], WOOD, 2)


def hot_tub(p):
    p.ell((2, 12, 45, 35), WOOD)                                           # the wooden surround
    p.ell((6, 15, 41, 32), TEAL)                                           # the water
    for x, y, r in ((14, 20, 1), (20, 25, 2), (28, 21, 1), (33, 26, 2), (24, 19, 1), (12, 27, 1), (36, 20, 1)):
        p.circle(x, y, r, WHT)                                             # bubbles
    p.arc((10, 17, 37, 30), 200, 340, LBLUE)                               # a ripple
    for x in (14, 23, 32):                                                 # steam
        p.line([(x, 11), (x - 2, 8), (x, 5), (x - 2, 2)], WHT)


def nightstand(p):
    p.rect((12, 16, 35, 31), WOOD)                                         # the cabinet
    p.line([(14, 23), (33, 23)], DWOOD); p.frame((14, 18, 33, 29), DWOOD)  # its drawers
    p.rect((22, 20, 25, 21), GOLD); p.rect((22, 25, 25, 26), GOLD)         # the knobs
    p.rect((13, 32, 15, 35), DWOOD); p.rect((32, 32, 34, 35), DWOOD)       # the legs
    p.rect((19, 12, 21, 15), GOLD); p.rect((17, 14, 23, 15), GOLD)         # a lamp
    p.poly([(15, 3), (25, 3), (28, 12), (12, 12)], CREAM)
    p.rect((29, 8, 32, 15), LBLUE)                                         # a glass of water


def chafing_dish(p):
    p.arc((7, 0, 40, 28), 200, 340, GREY, 2)                               # the rolled-back lid
    p.ell((8, 11, 39, 17), YEL)                                            # the scrambled eggs
    p.rect((6, 15, 41, 16), DGREY)                                         # the rim
    p.rect((7, 17, 40, 23), GREY)                                          # the pan
    p.line([(8, 23), (6, 33)], DGREY); p.line([(39, 23), (41, 33)], DGREY)  # the stand
    p.line([(6, 33), (41, 33)], DGREY)
    for x in (15, 30):
        p.rect((x - 2, 28, x + 2, 32), RED)                                # a burner
        p.poly([(x - 2, 28), (x, 24), (x + 2, 28)], ORG)                   # its flame


def trouser_press(p):
    p.rect((12, 0, 35, 33), WOOD)                                          # the press
    p.rect((15, 3, 32, 6), NAVY)                                           # the trousers' waistband
    p.rect((14, 6, 33, 26), LWOOD)                                         # the pressing panel
    p.rect((16, 26, 23, 35), NAVY); p.rect((25, 26, 32, 35), NAVY)         # the legs hanging out
    p.rect((26, 8, 31, 10), GRN); p.circle(28, 13, 1, RED)                 # its timer and its switch


DRAW = {s: globals()[s.replace('-', '_')] for s in ORDER}


if __name__ == '__main__':
    out = sys.argv[1]
    os.makedirs(out, exist_ok=True)
    for slug in ORDER:
        p = Pic(); DRAW[slug](p); im = p.im
        cols = sorted({c[:3] for c in im.get_flattened_data()})
        near = min(((math.dist(a, b), a, b) for a, b in itertools.combinations(cols, 2)), default=(999, None, None))
        if near[0] < MIN_DISTANCE: sys.exit(f'{slug}: colours {near[1]} and {near[2]} are only {near[0]:.0f} apart')
        im.convert('RGB').save(os.path.join(out, f'htl-{slug}.png'))
        print(f'htl-{slug}: {NAMES[slug]}, {len(cols)} colours, nearest pair {near[0]:.0f}')

"""Draws the Boats theme's levels (LevelSources/boats), one pixel per cube.

Twelve boats and ships, each on a 48 x 36 board of sky over the sea: canoe, rowboat, sailboat, jet ski, speedboat,
fishing boat, tugboat, submarine, ferry, yacht, cargo ship and cruise ship, from the plainest to the busiest. Drawn
from simple shapes only (no outside artwork).

    python3 Tools/level-art/draw_boats.py LevelSources/boats

Needs Pillow.
"""
import os, sys
from PIL import Image, ImageDraw

W, H = 48, 36
SKY, SEA, FOAM = '#cfeaff', '#2f7fc1', '#9fd3ff'
RED, YEL, WHT, BLU, ORG, GRN, INK, GRY, BRN, NAVY = ('#e63946', '#ffd23f', '#ffffff', '#3a86ff', '#ff8c2b', '#2a9d8f',
                                                     '#2b2d3a', '#9aa3b5', '#8a5a2b', '#1d3557')
ORDER = ['canoe', 'rowboat', 'sailboat', 'jet-ski', 'speedboat', 'fishing-boat', 'tugboat', 'submarine', 'ferry', 'yacht',
         'cargo-ship', 'cruise-ship']
NAMES = {'canoe': 'Canoe', 'rowboat': 'Rowboat', 'sailboat': 'Sailboat', 'jet-ski': 'Jet Ski', 'speedboat': 'Speedboat',
         'fishing-boat': 'Fishing Boat', 'tugboat': 'Tugboat', 'submarine': 'Submarine', 'ferry': 'Ferry', 'yacht': 'Yacht',
         'cargo-ship': 'Cargo Ship', 'cruise-ship': 'Cruise Ship'}


def rgb(h): return tuple(int(h[i:i + 2], 16) for i in (1, 3, 5)) + (255,)


class Pic:
    def __init__(self, sea=24):
        self.im = Image.new('RGBA', (W, H), rgb(SKY))
        self.d = ImageDraw.Draw(self.im)
        self.rect((0, sea, W - 1, H - 1), SEA)
        for (x, y) in ((4, sea + 5), (16, sea + 8), (35, sea + 4), (42, sea + 9)):
            self.rect((x, y, x + 3, y), FOAM)                            # little waves
    def ell(self, box, c): self.d.ellipse(box, fill=rgb(c))
    def rect(self, box, c): self.d.rectangle(box, fill=rgb(c))
    def poly(self, pts, c): self.d.polygon(pts, fill=rgb(c))
    def line(self, pts, c, w=1): self.d.line(pts, fill=rgb(c), width=w)
    def hull(self, x0, x1, top, bottom, c, bow=4):
        """A hull from x0 to x1, its deck at top and keel at bottom, the bow pointing right."""
        self.poly([(x0, top), (x1 + bow, top), (x1, bottom), (x0 + 2, bottom)], c)


def canoe(p):
    p.d.chord((4, 10, 44, 30), 0, 180, fill=rgb(RED))                    # the hull
    p.rect((6, 20, 42, 20), BRN)                                         # gunwale
    p.line([(30, 6), (16, 28)], BRN, 1); p.ell((13, 26, 18, 30), BRN)    # a paddle
    p.ell((20, 13, 25, 18), YEL); p.rect((20, 18, 25, 20), BLU)          # the paddler


def rowboat(p):
    p.hull(6, 38, 19, 27, BRN)
    p.line([(8, 21), (40, 21)], '#c08a50')                               # planks
    p.line([(10, 18), (2, 30)], '#c08a50', 2); p.line([(36, 18), (44, 30)], '#c08a50', 2)  # oars
    p.ell((20, 11, 25, 16), YEL); p.rect((19, 16, 26, 19), RED)          # the rower


def sailboat(p):
    p.hull(8, 36, 23, 29, WHT)
    p.rect((8, 25, 39, 25), BLU)                                         # a stripe
    p.line([(22, 3), (22, 23)], BRN)                                     # the mast
    p.poly([(23, 3), (36, 21), (23, 21)], WHT)                           # mainsail
    p.poly([(21, 5), (21, 21), (11, 21)], RED)                           # jib
    p.poly([(22, 1), (27, 2), (22, 3)], YEL)                             # pennant


def jet_ski(p):
    p.poly([(6, 20), (36, 20), (42, 24), (8, 27)], YEL)                  # the body
    p.poly([(8, 24), (42, 24), (36, 27), (10, 27)], INK)
    p.rect((18, 15, 28, 19), INK)                                        # seat
    p.line([(30, 19), (34, 12)], INK, 2); p.line([(31, 12), (37, 12)], INK, 2)  # handlebar
    p.ell((24, 4, 29, 9), '#f2c98a'); p.rect((23, 9, 29, 15), RED)       # the rider
    for (x, y) in ((2, 25), (4, 22), (1, 21)): p.rect((x, y, x + 2, y), FOAM)  # spray


def speedboat(p):
    p.poly([(4, 18), (34, 18), (46, 22), (40, 27), (6, 27)], WHT)        # hull
    p.poly([(4, 23), (46, 22), (40, 27), (6, 27)], RED)
    p.poly([(16, 18), (22, 11), (30, 11), (32, 18)], BLU)                # windscreen and cabin
    p.rect((23, 12, 29, 15), '#bfe6ff')
    for (x, y) in ((0, 24), (2, 26), (1, 22)): p.rect((x, y, x + 3, y), FOAM)  # wake


def fishing_boat(p):
    p.hull(4, 38, 18, 28, BLU)
    p.rect((4, 21, 42, 22), WHT)
    p.rect((26, 9, 37, 18), WHT); p.rect((28, 11, 35, 14), '#bfe6ff')    # wheelhouse
    p.line([(12, 18), (12, 3)], BRN); p.line([(12, 4), (2, 14)], BRN)   # the boom
    p.line([(2, 14), (2, 26)], INK)                                      # the net line
    p.d.ellipse((0, 26, 6, 32), outline=rgb(YEL))                        # the net
    p.rect((29, 6, 31, 9), RED)                                          # funnel


def tugboat(p):
    p.hull(4, 38, 19, 28, RED)
    p.d.rounded_rectangle((2, 17, 44, 21), radius=2, fill=rgb(INK))      # rubber fenders
    p.rect((14, 9, 32, 17), WHT); p.rect((16, 11, 30, 13), '#bfe6ff')     # cabin
    p.rect((20, 4, 26, 9), YEL)                                          # bridge
    p.rect((34, 6, 37, 17), INK); p.rect((34, 6, 37, 7), RED)            # funnel
    p.ell((36, 0, 41, 4), GRY)                                           # smoke
    p.line([(8, 17), (8, 11)], BRN); p.ell((6, 9, 10, 12), YEL)          # a bollard and lamp


def submarine(p):
    p.d.rounded_rectangle((3, 20, 45, 31), radius=5, fill=rgb(YEL))      # the hull, half under water
    p.rect((18, 12, 30, 20), YEL)                                        # the sail (tower)
    p.line([(26, 12), (26, 4)], INK); p.line([(26, 4), (30, 4)], INK)    # periscope
    for x in (10, 18, 26, 34): p.ell((x, 23, x + 4, 27), '#bfe6ff')      # portholes
    p.poly([(3, 24), (0, 20), (0, 31), (3, 28)], ORG)                    # the propeller fin
    p.rect((3, 24, 45, 24), SEA)                                         # the waterline over the hull


def ferry(p):
    p.hull(2, 42, 20, 29, WHT)
    p.rect((2, 24, 46, 26), BLU)
    p.rect((6, 13, 38, 20), WHT)                                         # the passenger deck
    for x in range(8, 37, 4): p.rect((x, 15, x + 2, 17), BLU)            # windows
    p.rect((12, 8, 30, 13), WHT); p.rect((14, 9, 28, 11), '#bfe6ff')
    p.rect((32, 5, 36, 13), YEL); p.rect((32, 5, 36, 6), INK)            # funnel
    for (x, y) in ((40, 18), (10, 11)): p.rect((x, y, x + 1, y + 1), RED)  # lifebuoys


def yacht(p):
    p.poly([(2, 18), (36, 18), (46, 21), (40, 27), (4, 27)], WHT)        # hull
    p.line([(4, 23), (44, 22)], NAVY, 2)
    p.poly([(8, 18), (12, 11), (34, 11), (38, 18)], WHT)                 # upper deck
    p.poly([(14, 11), (18, 6), (30, 6), (32, 11)], WHT)                  # flybridge
    p.rect((14, 13, 34, 15), NAVY)                                       # tinted windows
    p.rect((20, 7, 28, 9), NAVY)
    p.line([(24, 6), (24, 1)], GRY); p.rect((24, 1, 27, 2), RED)         # mast and flag


def cargo_ship(p):
    p.hull(0, 40, 21, 30, RED)
    p.rect((0, 21, 44, 23), NAVY)
    for (x, y, c) in ((4, 17, BLU), (10, 17, ORG), (16, 17, GRN), (22, 17, YEL), (4, 13, GRN), (10, 13, RED),
                      (16, 13, BLU), (22, 13, ORG), (10, 9, YEL), (16, 9, BLU)):
        p.rect((x, y, x + 5, y + 3), c)                                  # containers
        p.line([(x + 2, y), (x + 2, y + 3)], INK)
    p.rect((32, 7, 40, 21), WHT); p.rect((33, 9, 39, 10), NAVY)          # the bridge
    p.rect((36, 3, 39, 7), INK)                                          # funnel


def cruise_ship(p):
    p.hull(0, 42, 19, 30, WHT)
    p.rect((0, 26, 46, 30), NAVY)                                        # the hull's lower half
    for (y0, x0, x1) in ((14, 4, 40), (10, 7, 37), (6, 11, 33)):         # decks
        p.rect((x0, y0, x1, y0 + 4), WHT)
        for x in range(x0 + 2, x1 - 1, 3): p.rect((x, y0 + 2, x + 1, y0 + 2), BLU)  # cabin windows
    for x in range(4, 44, 3): p.rect((x, 22, x + 1, 23), BLU)            # portholes
    p.rect((24, 1, 29, 6), RED); p.rect((24, 1, 29, 2), INK)             # funnel
    p.rect((14, 3, 18, 5), GRN)                                          # a pool deck
    p.line([(36, 6), (36, 2)], GRY)


DRAW = {n: globals()[n.replace('-', '_')] for n in ORDER}

if __name__ == '__main__':
    out = sys.argv[1]
    os.makedirs(out, exist_ok=True)
    for name in ORDER:
        p = Pic()
        DRAW[name](p)
        p.im.save(os.path.join(out, f'boat-{name}.png'))
        print(f'boat-{name}: {NAMES[name]}, {len(set(p.im.get_flattened_data()))} colours')

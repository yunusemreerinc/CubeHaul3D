"""Draws the Boats theme's levels (LevelSources/boats), one pixel per cube.

Twelve boats and ships, each on a 48 x 36 board of sky over the sea: canoe, rowboat, sailboat, jet ski, speedboat,
fishing boat, tugboat, submarine, ferry, yacht, cargo ship and cruise ship, from the plainest to the busiest. Drawn
from simple shapes only (no outside artwork).

Twelve more were added later (Kayak, Rubber Dinghy, Catamaran, Icebreaker, Lifeboat, Hovercraft, Aircraft Carrier,
Gondola, Houseboat, Paddle Steamer, Viking Longship and Dragon Boat), placed among the first ones by difficulty, so that
the theme is 24.

The pictures are drawn 48 x 36. All but the Tugboat (its smoke reaches the top edge) were then made 48 x 48 by
Tools/level-art/pad_to_48x48.py, six rows of sky above and six of sea below: run it again after drawing them.

    python3 Tools/level-art/draw_boats.py LevelSources/boats

Needs Pillow.
"""
import math, os, sys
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


# The boats added later.
ICE = FOAM


def kayak(p):
    p.poly([(2, 23), (46, 21), (40, 26), (8, 26)], YEL)                # the long thin hull
    p.ell((20, 20, 28, 24), INK)                                       # the cockpit
    p.ell((22, 14, 26, 18), ORG); p.rect((22, 18, 26, 21), RED)        # the paddler
    p.line([(12, 28), (36, 10)], INK, 1)                               # the paddle
    p.rect((10, 27, 13, 29), RED); p.rect((35, 9, 38, 11), RED)        # its blades


def rubber_dinghy(p):
    p.d.rounded_rectangle((6, 18, 40, 27), radius=4, fill=rgb(ORG))    # the air tube
    p.rect((10, 20, 36, 23), INK)                                      # inside
    p.rect((40, 19, 44, 24), INK); p.rect((44, 21, 45, 28), GRY)       # the outboard motor
    for x in (12, 22, 32): p.rect((x, 18, x, 27), YEL)                 # seams
    p.ell((17, 12, 21, 16), YEL); p.rect((17, 16, 21, 20), RED)        # someone aboard


def catamaran(p):
    p.hull(4, 38, 22, 25, WHT, 3); p.hull(10, 42, 19, 21, GRY, 3)      # the two hulls, one behind the other
    p.rect((10, 18, 40, 19), BLU)                                      # the deck between them
    p.rect((23, 2, 24, 18), INK)                                       # the mast
    p.poly([(25, 3), (25, 17), (38, 17)], WHT)                         # the sail
    p.poly([(22, 5), (22, 17), (12, 17)], RED)                         # the jib


def houseboat(p):
    p.hull(3, 41, 21, 26, BRN, 3)
    p.rect((8, 11, 36, 21), GRN)                                       # the house on it
    p.poly([(5, 11), (22, 4), (39, 11)], RED)                          # its roof
    for x in (11, 19, 27): p.rect((x, 14, x + 4, 18), YEL)             # lit windows
    p.rect((32, 14, 34, 21), WHT)                                      # the door
    p.rect((14, 3, 15, 7), INK)                                        # the stove pipe
    for x in (6, 40): p.rect((x, 19, x + 1, 20), ORG)                  # flower pots


def gondola(p):
    p.poly([(3, 15), (8, 22), (40, 22), (46, 12), (42, 20), (40, 25), (9, 25)], INK)  # the long black boat, curled ends
    p.rect((43, 11, 46, 13), GRY)                                      # the iron at its bow
    p.rect((20, 19, 30, 21), RED)                                      # the seat
    p.ell((10, 3, 14, 7), ORG); p.rect((10, 7, 14, 15), WHT)           # the gondolier
    for y in (9, 12): p.rect((10, y, 14, y), RED)                      # striped shirt
    p.rect((9, 2, 15, 3), YEL)                                         # straw hat
    p.line([(6, 28), (16, 5)], BRN, 1)                                 # the oar


def lifeboat(p):
    p.hull(4, 38, 17, 26, ORG, 4)
    p.rect((10, 10, 34, 17), ORG); p.rect((12, 12, 32, 14), WHT)       # the wheelhouse
    for x in (14, 20, 26): p.rect((x, 12, x + 3, 14), INK)             # windows
    p.rect((20, 3, 22, 10), WHT); p.rect((19, 3, 23, 4), BLU)          # the mast and a blue light
    p.rect((4, 20, 42, 21), BLU)                                       # the stripe
    p.d.ellipse((5, 11, 9, 15), outline=rgb(RED), width=2)             # a lifebuoy


def hovercraft(p):
    p.d.rounded_rectangle((3, 17, 43, 25), radius=4, fill=rgb(INK))    # the air skirt
    p.rect((6, 10, 38, 17), WHT)                                       # the cabin
    for x in range(9, 36, 5): p.rect((x, 12, x + 2, 14), BLU)          # windows
    for x in (8, 30): p.ell((x, 2, x + 9, 11), GRY); p.ell((x + 3, 5, x + 6, 8), INK)  # the propellers behind
    p.rect((6, 15, 38, 16), RED)
    for (x, y) in ((2, 27), (8, 28), (40, 27), (45, 28)): p.rect((x, y, x + 2, y), WHT)  # spray


def dragon_boat(p):
    p.poly([(2, 18), (40, 20), (38, 25), (6, 25)], RED)                # the long hull
    p.poly([(38, 20), (42, 10), (47, 11), (45, 15), (42, 15), (41, 21)], GRN)  # the dragon's head
    p.rect((44, 11, 44, 11), YEL)                                      # its eye
    p.poly([(2, 18), (0, 10), (5, 17)], GRN)                           # its tail
    for x in range(8, 36, 5):                                          # the paddlers
        p.ell((x, 13, x + 2, 15), ORG); p.rect((x, 16, x + 2, 18), YEL)
        p.line([(x + 1, 17), (x - 2, 27)], BRN)
    p.rect((4, 11, 6, 17), BLU)                                        # the drummer
    p.rect((3, 21, 38, 21), YEL)                                       # scales


def paddle_steamer(p):
    p.hull(4, 38, 19, 25, WHT, 3)
    p.rect((6, 13, 36, 19), WHT); p.rect((10, 8, 30, 13), WHT)         # two decks
    p.rect((6, 13, 36, 14), RED); p.rect((10, 8, 30, 9), RED)
    for x in range(8, 36, 4): p.rect((x, 15, x + 1, 17), INK)          # windows
    p.rect((14, 1, 16, 8), INK); p.rect((24, 1, 26, 8), INK)           # tall funnels
    p.rect((13, 1, 17, 1), YEL); p.rect((23, 1, 27, 1), YEL)
    p.ell((28, 15, 40, 27), RED); p.ell((31, 18, 37, 24), BRN)         # the big paddle wheel
    for k in range(4): p.line([(34, 21), (34 + 6 * math.cos(k * 0.8), 21 + 6 * math.sin(k * 0.8))], WHT)


def viking_longship(p):
    p.poly([(4, 18), (40, 18), (36, 25), (8, 25)], BRN)                # the hull
    p.poly([(40, 18), (44, 6), (47, 7), (44, 10), (42, 19)], BRN)      # the dragon prow
    p.poly([(4, 18), (1, 9), (6, 17)], BRN)                            # the stern
    for x in range(8, 38, 5): p.ell((x, 16, x + 4, 20), [RED, YEL][x // 5 % 2])  # the shields along its side
    p.rect((21, 1, 22, 17), INK)                                       # the mast
    p.rect((12, 3, 32, 14), WHT)                                       # the striped sail
    for x in range(12, 32, 6): p.rect((x, 3, x + 2, 14), RED)
    for x in (10, 18, 26, 34): p.line([(x, 22), (x - 3, 30)], BRN)     # oars


def icebreaker(p):
    p.rect((0, 24, W - 1, 27), ICE)                                    # the sea ice
    for (x0, x1) in ((0, 10), (26, 34), (40, 47)): p.poly([(x0, 24), (x1, 24), (x1 - 2, 28), (x0 + 1, 28)], ICE)
    p.hull(6, 38, 17, 26, RED, 6)                                      # the red hull
    p.rect((6, 17, 44, 18), INK)
    p.rect((10, 9, 28, 17), WHT); p.rect((14, 5, 24, 9), WHT)          # the superstructure
    for x in range(12, 27, 4): p.rect((x, 11, x + 2, 13), INK)
    p.rect((18, 1, 21, 5), ORG)                                        # the funnel
    for (x, y) in ((40, 25), (44, 23), (37, 22)): p.rect((x, y, x + 2, y + 1), ICE)  # broken floes


def aircraft_carrier(p):
    p.poly([(1, 16), (47, 14), (44, 25), (5, 25)], GRY)                # the hull
    p.rect((1, 14, 47, 16), INK)                                       # the flight deck
    for x in range(4, 46, 6): p.rect((x, 15, x + 2, 15), WHT)          # its centre line
    p.rect((30, 6, 37, 14), GRY); p.rect((32, 2, 34, 6), INK)          # the island and its mast
    for x in (31, 34): p.rect((x, 8, x + 1, 9), BLU)
    p.poly([(6, 11), (14, 11), (16, 13), (4, 13)], YEL)                # a plane on deck
    p.poly([(18, 6), (26, 6), (24, 8), (16, 8)], YEL)                  # one taking off
    for x in range(8, 42, 8): p.rect((x, 20, x + 1, 20), INK)          # portholes


ORDER += ['kayak', 'gondola', 'rubber-dinghy', 'catamaran', 'houseboat', 'hovercraft', 'lifeboat', 'dragon-boat',
          'paddle-steamer', 'viking-longship', 'icebreaker', 'aircraft-carrier']
NAMES.update({'kayak': 'Kayak', 'gondola': 'Gondola', 'rubber-dinghy': 'Rubber Dinghy', 'catamaran': 'Catamaran',
              'houseboat': 'Houseboat', 'hovercraft': 'Hovercraft', 'lifeboat': 'Lifeboat', 'dragon-boat': 'Dragon Boat',
              'paddle-steamer': 'Paddle Steamer', 'viking-longship': 'Viking Longship', 'icebreaker': 'Icebreaker',
              'aircraft-carrier': 'Aircraft Carrier'})
DRAW.update({n: globals()[n.replace('-', '_')] for n in ORDER[12:]})


if __name__ == '__main__':
    out = sys.argv[1]
    os.makedirs(out, exist_ok=True)
    for name in ORDER:
        p = Pic()
        DRAW[name](p)
        p.im.save(os.path.join(out, f'boat-{name}.png'))
        print(f'boat-{name}: {NAMES[name]}, {len(set(p.im.get_flattened_data()))} colours')

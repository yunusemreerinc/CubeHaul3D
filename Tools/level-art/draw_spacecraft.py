"""Draws the Spacecraft theme's levels (LevelSources/spacecraft), one pixel per cube.

Twelve spacecraft, each on a 48 x 36 board of starry space (with the ground of the Moon, Mars or the Earth under the
ones that land or lift off): capsule, lunar lander, space probe, solar sail, escape pod, Mars helicopter, space plane,
cargo ship, starfighter, asteroid miner, launch pad and space dock, from the plainest to the busiest. None of them is a
level of Space (its rocket, UFO, satellite, rover, space shuttle, space station and telescope) or of Cars (its rocket).
Drawn from simple shapes only (no outside artwork).

Twelve more were added later (Space Tug, Space Taxi, Cargo Capsule, Orbital Hotel, Rocket Booster, Lunar Rover, Ground
Station, Space Elevator, Ion Drive Probe, Space Ark, Mars Base and Comet Lander), placed among the first ones by
difficulty, so that the theme is 24.

Colours too close together merge into one when a picture is made into a level, so the script stops if any two colours
of a picture are nearer than MIN_DISTANCE (RGB).

    python3 Tools/level-art/draw_spacecraft.py LevelSources/spacecraft

The pictures are drawn 48 x 36; those whose top row and bottom row are each one colour were then made 48 x 48
by Tools/level-art/pad_to_48x48.py (six rows more above and below): run it again after drawing them.

Needs Pillow.
"""
import itertools, math, os, sys
from PIL import Image, ImageDraw

W, H = 48, 36
MIN_DISTANCE = 40
SPACE, STAR = '#0f1640', '#ffffff'
HULL, DARK, INK, ORG, YEL, RED, BLU, CELL, GLASS = ('#c9d1de', '#6b7489', '#000000', '#ff8c2b', '#ffd23f', '#e63946',
                                                    '#3a86ff', '#2f4fa8', '#7fe8ff')
MOON, MARS, EARTH = '#8d8d95', '#c1502e', '#3f7d3a'
ORDER = ['capsule', 'lunar-lander', 'space-probe', 'solar-sail', 'escape-pod', 'mars-helicopter', 'space-plane',
         'cargo-ship', 'starfighter', 'asteroid-miner', 'launch-pad', 'space-dock']
NAMES = {'capsule': 'Capsule', 'lunar-lander': 'Lunar Lander', 'space-probe': 'Space Probe', 'solar-sail': 'Solar Sail',
         'escape-pod': 'Escape Pod', 'mars-helicopter': 'Mars Helicopter', 'space-plane': 'Space Plane',
         'cargo-ship': 'Space Freighter', 'starfighter': 'Starfighter', 'asteroid-miner': 'Asteroid Miner',
         'launch-pad': 'Launch Pad', 'space-dock': 'Space Dock'}
GROUND = {'lunar-lander': MOON, 'mars-helicopter': MARS, 'launch-pad': EARTH}
STARS = ((3, 3), (9, 20), (44, 4), (40, 26), (20, 2), (31, 6), (5, 30), (46, 15), (14, 12), (36, 33))


def rgb(h): return tuple(int(h[i:i + 2], 16) for i in (1, 3, 5)) + (255,)


class Pic:
    def __init__(self, ground_colour=None, ground=31):
        self.im = Image.new('RGBA', (W, H), rgb(SPACE))
        self.d = ImageDraw.Draw(self.im)
        for (x, y) in STARS: self.im.putpixel((x, y), rgb(STAR))
        if ground_colour: self.rect((0, ground, W - 1, H - 1), ground_colour)
    def ell(self, box, c): self.d.ellipse(box, fill=rgb(c))
    def rect(self, box, c): self.d.rectangle(box, fill=rgb(c))
    def poly(self, pts, c): self.d.polygon(pts, fill=rgb(c))
    def line(self, pts, c, w=1): self.d.line(pts, fill=rgb(c), width=w)
    def dot(self, x, y, c): self.d.point((x, y), fill=rgb(c))
    def panel(self, box):
        """A solar panel: blue cells in a light grid."""
        x0, y0, x1, y1 = box
        self.rect(box, CELL)
        for x in range(x0 + 3, x1, 3): self.line([(x, y0), (x, y1)], '#8fb3e0')
        self.line([(x0, (y0 + y1) // 2), (x1, (y0 + y1) // 2)], '#8fb3e0')


def capsule(p):
    p.poly([(14, 30), (18, 14), (30, 14), (34, 30)], HULL)               # the capsule, coming home
    p.rect((12, 29, 36, 32), DARK)                                       # its heat shield
    p.ell((21, 18, 27, 24), GLASS)                                       # the window
    for x in (16, 32): p.line([(x, 14), (24, 4)], HULL)                 # parachute lines
    p.d.chord((8, -6, 40, 14), 180, 360, fill=rgb(ORG))                  # the parachute
    p.d.chord((16, -6, 32, 14), 180, 360, fill=rgb(STAR))


def lunar_lander(p):
    p.ell((36, 2, 46, 12), BLU); p.ell((38, 3, 43, 8), '#3f7d3a')        # the Earth in the sky
    p.poly([(16, 8), (32, 8), (34, 18), (14, 18)], HULL)                 # the cabin
    p.ell((21, 10, 27, 15), GLASS)
    p.rect((12, 18, 36, 24), YEL)                                        # the gold descent stage
    for (x0, x1) in ((12, 6), (36, 42)): p.line([(x0, 22), (x1, 31)], DARK, 2); p.rect((x1 - 2, 31, x1 + 2, 31), DARK)  # legs
    p.line([(24, 24), (24, 30)], DARK)
    for (x, y) in ((8, 33), (30, 34)): p.ell((x, y, x + 4, y + 2), '#5c5c63')  # craters


def space_probe(p):
    p.ell((10, 6, 30, 16), STAR); p.ell((13, 8, 27, 14), HULL)           # the big dish
    p.line([(20, 11), (20, 4)], DARK)
    p.rect((16, 16, 24, 26), YEL)                                        # the body, wrapped in gold foil
    p.line([(24, 20), (44, 30)], DARK)                                   # a boom
    p.ell((42, 28, 46, 32), RED)                                         # its instrument
    p.rect((26, 22, 30, 26), DARK); p.ell((27, 23, 29, 25), INK)         # the power unit
    p.ell((2, 26, 14, 38), '#d9a066')                                    # a planet it flies past


def solar_sail(p):
    p.poly([(24, 2), (44, 18), (24, 34), (4, 18)], '#d7dce6')            # the huge thin sail
    p.line([(24, 2), (24, 34)], DARK); p.line([(4, 18), (44, 18)], DARK)  # its booms
    p.poly([(24, 6), (40, 18), (24, 30), (8, 18)], '#b8bfcc')            # light on it
    p.rect((21, 15, 27, 21), ORG)                                        # the little craft at the centre
    p.ell((40, 2, 47, 9), YEL)                                           # the Sun pushing it


def escape_pod(p):
    p.ell((12, 6, 36, 28), HULL)                                         # the round pod
    p.rect((10, 15, 38, 19), RED)                                        # its band
    p.ell((19, 9, 29, 17), GLASS); p.ell((21, 11, 25, 14), STAR)         # the window
    for x in (16, 24, 32): p.poly([(x - 2, 28), (x + 2, 28), (x, 33)], ORG)  # thrusters firing
    p.rect((2, 2, 9, 8), DARK); p.rect((5, 8, 6, 12), DARK)             # the mother ship far behind
    p.line([(9, 5), (14, 5)], DARK)


def mars_helicopter(p):
    p.ell((2, 2, 14, 14), '#e8a87c')                                     # a dusty sky glow
    for y in (6, 10): p.line([(6, y), (42, y)], DARK, 2)                 # two rotors
    p.line([(24, 6), (24, 16)], HULL)                                    # the mast
    p.rect((18, 16, 30, 23), HULL); p.rect((20, 18, 28, 21), CELL)      # the body and its panel
    for (x0, x1) in ((19, 12), (29, 36)): p.line([(x0, 23), (x1, 31)], HULL)  # legs
    p.line([(24, 23), (24, 31)], HULL)
    for (x, y) in ((4, 33), (38, 32), (28, 34)): p.ell((x, y, x + 5, y + 2), '#7d2f1a')  # rocks


def space_plane(p):
    p.poly([(4, 18), (14, 13), (40, 13), (46, 18), (40, 22), (14, 22)], STAR)  # the fuselage
    p.poly([(16, 22), (32, 22), (22, 31), (14, 31)], HULL)               # the delta wing
    p.poly([(32, 13), (40, 4), (42, 4), (38, 13)], HULL)                 # the tail
    p.poly([(40, 15), (46, 18), (40, 18)], INK)                          # the cockpit
    p.rect((6, 16, 9, 20), INK)                                          # the engine
    p.poly([(0, 15), (6, 16), (6, 20), (0, 21)], ORG); p.poly([(0, 17), (5, 17), (5, 19), (0, 19)], YEL)  # its flame
    p.rect((20, 15, 34, 16), BLU)                                        # a stripe


def cargo_ship(p):
    p.poly([(40, 12), (47, 18), (40, 24)], HULL)                         # the nose
    p.rect((8, 12, 40, 24), DARK)                                        # the spine
    for k, c in enumerate((ORG, BLU, YEL, RED)):                         # four cargo containers
        p.rect((10 + k * 7, 8, 15 + k * 7, 28), c)
    p.rect((4, 14, 8, 22), HULL)                                         # the engine block
    p.poly([(0, 15), (4, 16), (4, 20), (0, 21)], '#ff4a1f')              # its flame
    p.ell((41, 16, 44, 19), GLASS)


def starfighter(p):
    p.poly([(4, 18), (30, 15), (44, 18), (30, 21)], HULL)                # the body
    p.poly([(16, 15), (30, 15), (20, 3), (14, 3)], DARK)                 # the upper wing
    p.poly([(16, 21), (30, 21), (20, 33), (14, 33)], DARK)               # the lower wing
    p.rect((13, 2, 21, 4), RED); p.rect((13, 32, 21, 34), RED)           # wingtip stripes
    p.ell((30, 16, 36, 20), GLASS)                                       # the canopy
    p.poly([(0, 17), (4, 16), (4, 20), (0, 19)], ORG)                    # the exhaust
    for y in (10, 26): p.line([(36, y), (46, y)], '#3ddc84')             # laser bolts


def asteroid_miner(p):
    p.ell((24, 6, 47, 32), '#7a6a5a')                                    # the asteroid
    for (x, y, r) in ((32, 12, 3), (40, 22, 2), (30, 24, 2)): p.ell((x - r, y - r, x + r, y + r), '#55493d')  # its craters
    p.ell((36, 15, 39, 18), YEL); p.ell((33, 26, 35, 28), YEL)           # gold in it
    p.rect((4, 14, 18, 22), ORG)                                         # the mining ship
    p.ell((6, 15, 10, 19), GLASS)
    p.line([(18, 18), (28, 18)], DARK, 2)                                # its drill arm
    p.poly([(28, 15), (33, 18), (28, 21)], HULL)                         # the drill
    p.panel((4, 4, 16, 12)); p.line([(10, 12), (10, 14)], DARK)
    p.panel((4, 24, 16, 32)); p.line([(10, 22), (10, 24)], DARK)
    for (x, y) in ((24, 10), (22, 26), (26, 22)): p.rect((x, y, x + 1, y + 1), '#55493d')  # flying rubble


def launch_pad(p):
    p.rect((30, 4, 34, 31), RED)                                         # the service tower
    for y in range(6, 30, 4): p.line([(30, y), (34, y + 4)], '#8a2b2b')
    p.line([(30, 12), (26, 12)], RED)
    p.poly([(20, 4), (23, 0), (26, 4)], RED)                             # the rocket's nose
    p.rect((20, 4, 26, 26), STAR); p.rect((20, 14, 26, 15), INK)         # the rocket
    p.poly([(18, 26), (20, 20), (20, 26)], DARK); p.poly([(28, 26), (26, 20), (26, 26)], DARK)  # its fins
    p.rect((8, 26, 40, 31), '#9aa3b2')                                   # the pad
    p.ell((14, 25, 34, 33), '#d0d4dc')                                   # smoke at lift-off
    p.poly([(21, 26), (25, 26), (23, 31)], ORG)
    p.ell((2, 2, 8, 8), '#f2e6b0')                                       # the Moon


def space_dock(p):
    p.rect((3, 14, 44, 22), DARK)                                        # the dock's long arm
    for x in range(6, 42, 6): p.rect((x, 16, x + 3, 19), YEL)            # its lit bays
    p.panel((4, 2, 18, 10)); p.panel((30, 2, 44, 10))                    # solar panels above
    for x in (11, 37): p.line([(x, 10), (x, 14)], HULL)
    p.ell((18, 24, 30, 34), HULL); p.rect((22, 22, 26, 24), HULL)        # a ship docked below
    p.ell((22, 27, 26, 31), GLASS)
    p.poly([(36, 26), (44, 28), (36, 30)], ORG)                          # a small ship arriving
    p.line([(31, 28), (36, 28)], '#ff4a1f')
    p.poly([(4, 24), (12, 28), (4, 32)], BLU)                            # another leaving
    p.dot(13, 28, RED)


DRAW = {n: globals()[n.replace('-', '_')] for n in ORDER}


# The craft added later.
GRN, PURPLE, BROWN = '#3ddc84', '#9b5de5', '#8a5a3c'


def space_tug(p):
    p.rect((14, 12, 30, 24), YEL)                                        # the stubby tug
    p.ell((26, 13, 36, 23), HULL); p.ell((29, 15, 34, 20), GLASS)        # its round cabin
    for y in (12, 22): p.rect((8, y, 14, y + 2), DARK)                   # thrusters
    p.poly([(2, 12), (8, 12), (8, 14)], ORG); p.poly([(2, 24), (8, 22), (8, 24)], ORG)
    p.line([(36, 18), (40, 18)], DARK, 2)                                # the tow cable
    p.rect((40, 12, 46, 24), RED)                                        # the barrel it pulls


def cargo_capsule(p):
    p.poly([(16, 10), (32, 10), (36, 28), (12, 28)], STAR)               # the cargo capsule
    p.rect((12, 28, 36, 31), DARK)                                       # its heat shield
    p.rect((20, 4, 28, 10), HULL); p.rect((22, 2, 26, 4), DARK)          # the docking port
    p.rect((18, 15, 30, 22), BLU); p.rect((20, 17, 28, 20), YEL)         # the cargo hatch
    for (x0, x1) in ((12, 2), (36, 46)):                                 # its solar wings
        p.panel((min(x0, x1), 16, max(x0, x1), 22))


def space_taxi(p):
    p.ell((8, 12, 40, 28), YEL)                                          # the yellow taxi
    p.rect((14, 20, 34, 24), INK)
    for x in range(15, 34, 4): p.rect((x, 21, x + 1, 22), STAR)          # the chequered stripe
    p.ell((16, 8, 32, 20), GLASS); p.ell((19, 10, 24, 14), STAR)         # the bubble roof
    p.rect((21, 5, 27, 8), RED)                                          # the taxi sign
    for x in (12, 34): p.poly([(x, 28), (x + 4, 28), (x + 2, 33)], ORG)  # jets underneath
    p.ell((40, 2, 46, 8), '#d9a066')                                     # a planet behind


def space_elevator(p):
    p.ell((-12, 28, 60, 48), BLU)                                        # the Earth's curve
    for (x0, x1) in ((4, 12), (30, 40)): p.ell((x0, 30, x1, 34), EARTH)  # its land
    p.line([(24, 0), (24, 30)], HULL, 2)                                 # the long cable
    p.rect((20, 2, 28, 5), DARK); p.panel((10, 2, 19, 6)); p.panel((29, 2, 38, 6))  # the station at the top
    p.rect((20, 16, 28, 22), ORG); p.rect((21, 17, 27, 19), GLASS)       # a climber going up
    p.rect((21, 25, 27, 28), RED)                                        # the base
    p.rect((22, 9, 26, 12), YEL)                                         # another climber


def orbital_hotel(p):
    p.d.ellipse((4, 6, 44, 30), outline=rgb(HULL), width=4)              # the spinning ring
    for (x, y) in ((10, 8), (36, 8), (10, 26), (36, 26), (4, 17), (42, 17)):
        p.rect((x - 1, y - 1, x + 2, y + 1), YEL)                        # lit rooms
    p.line([(8, 18), (40, 18)], DARK, 2); p.line([(24, 8), (24, 28)], DARK, 2)  # spokes
    p.ell((18, 12, 30, 24), STAR); p.ell((21, 15, 27, 21), PURPLE)       # the hub with the lobby
    p.rect((22, 0, 26, 6), RED); p.ell((22, -2, 26, 2), GLASS)           # a shuttle docked on top
    p.ell((38, 28, 46, 36), '#d9a066')                                   # a moon below
    for (x, y) in ((14, 31), (30, 32)): p.rect((x, y, x + 2, y + 1), GLASS)  # guests' pods


def ion_drive_probe(p):
    p.rect((20, 12, 30, 24), YEL); p.line([(20, 18), (30, 18)], ORG)     # the gold body
    p.panel((2, 14, 19, 22)); p.panel((31, 14, 46, 22))                  # long solar wings
    p.ell((22, 4, 28, 10), HULL); p.line([(25, 10), (25, 12)], DARK)     # its antenna dish
    p.rect((22, 24, 28, 27), DARK)                                       # the ion engine
    p.poly([(22, 27), (28, 27), (30, 35), (20, 35)], GLASS)              # the blue glow
    p.poly([(24, 27), (26, 27), (27, 35), (23, 35)], BLU)
    p.ell((38, 2, 46, 10), '#7a6a5a'); p.ell((41, 4, 43, 6), '#55493d')  # the asteroid it is heading to


def lunar_rover(p):
    p.ell((36, 2, 46, 12), BLU); p.ell((38, 3, 43, 8), GRN)              # the Earth in the sky
    p.rect((10, 20, 38, 24), HULL); p.rect((10, 18, 38, 19), DARK)       # the open rover
    p.rect((18, 12, 22, 20), STAR); p.ell((17, 8, 23, 14), STAR)         # the astronaut
    p.ell((18, 9, 22, 12), YEL)                                          # the gold visor
    p.rect((26, 14, 30, 18), ORG)                                        # the seat back
    p.line([(34, 18), (34, 8)], DARK); p.ell((31, 5, 37, 9), HULL)       # the antenna dish
    for x in (10, 20, 30): p.ell((x, 23, x + 8, 31), INK); p.ell((x + 3, 26, x + 5, 28), DARK)  # wheels
    for (x, y) in ((2, 33), (40, 34)): p.ell((x, y, x + 5, y + 2), '#5c5c63')  # craters
    p.line([(0, 31), (9, 31)], '#5c5c63')                                # its tracks


def space_ark(p):
    p.poly([(38, 10), (47, 18), (38, 26)], HULL)                         # the long ark's nose
    p.rect((6, 10, 38, 26), DARK)
    for k in range(3):                                                   # three garden domes
        x = 10 + k * 10
        p.ell((x, 4, x + 8, 16), GLASS); p.rect((x, 10, x + 8, 12), GRN)
        p.rect((x + 3, 7, x + 4, 10), BROWN); p.ell((x + 2, 5, x + 6, 8), GRN)  # a tree in each
    for x in range(8, 38, 4): p.rect((x, 19, x + 1, 21), YEL)            # cabin windows
    p.rect((6, 23, 38, 24), RED)
    p.rect((2, 12, 6, 24), HULL)                                         # engines
    p.poly([(0, 13), (2, 14), (2, 22), (0, 23)], ORG)
    p.panel((10, 28, 34, 34))                                            # the solar keel


def comet_lander(p):
    p.poly([(0, 0), (20, 14), (14, 20)], '#a8e6ff')                      # the comet's tail streaming off
    p.poly([(4, 0), (22, 12), (18, 14)], STAR)
    p.ell((10, 12, 44, 36), '#6e6458')                                   # the dark icy comet
    p.ell((18, 16, 30, 24), '#8a8072'); p.ell((32, 26, 40, 32), '#4e463d')
    for (x, y) in ((14, 26), (36, 18)): p.rect((x, y, x + 2, y + 1), STAR)  # ice patches
    p.rect((26, 4, 34, 10), YEL); p.ell((28, 5, 32, 9), GLASS)           # the lander touching down
    p.panel((16, 5, 25, 9)); p.panel((35, 5, 44, 9))
    for (x0, x1) in ((27, 24), (33, 36)): p.line([(x0, 10), (x1, 15)], DARK)  # legs
    p.line([(30, 10), (30, 16)], RED)                                    # the harpoon


def mars_base(p):
    p.ell((2, 2, 12, 12), '#e8a87c')                                     # a dusty sky glow
    p.d.chord((4, 16, 22, 40), 180, 360, fill=rgb(STAR))                 # the big dome
    p.d.chord((8, 20, 18, 34), 180, 360, fill=rgb(GLASS))
    p.rect((11, 24, 13, 27), GRN); p.ell((9, 22, 15, 25), GRN)           # a plant inside
    p.rect((22, 22, 36, 31), HULL); p.rect((24, 24, 27, 27), YEL); p.rect((30, 24, 33, 27), YEL)  # the habitat
    p.rect((20, 26, 22, 30), DARK)                                       # the tunnel between
    p.panel((37, 24, 47, 30))                                            # solar panels
    p.line([(40, 24), (40, 14)], DARK); p.ell((37, 11, 43, 15), HULL)    # the radio mast
    p.rect((26, 16, 30, 22), RED)                                        # the rocket home
    p.poly([(26, 16), (28, 12), (30, 16)], RED)
    for (x, y) in ((4, 33), (34, 33)): p.ell((x, y, x + 5, y + 2), '#7d2f1a')  # rocks


def rocket_booster(p):
    p.rect((18, 2, 30, 26), STAR); p.rect((18, 6, 30, 8), INK)           # the booster coming back
    p.rect((18, 16, 30, 17), INK)
    for (x0, x1) in ((18, 12), (30, 36)): p.poly([(x0, 2), (x1, 0), (x1, 3), (x0, 5)], DARK)  # grid fins
    for (x0, x1) in ((18, 10), (30, 38)): p.line([(x0, 24), (x1, 30)], DARK, 2)  # landing legs
    p.poly([(20, 26), (28, 26), (26, 30), (22, 30)], ORG)                # the landing burn
    p.rect((4, 30, 44, 33), '#4a5568'); p.ell((16, 29, 32, 33), YEL)     # the drone ship below
    for x in (6, 40): p.rect((x, 27, x + 2, 30), RED)
    p.rect((0, 33, 47, 35), BLU)                                         # the sea
    p.ell((2, 2, 10, 10), '#f2e6b0')


def ground_station(p):
    p.ell((40, 2, 46, 8), '#f2e6b0')                                     # the Moon
    p.ell((4, 4, 26, 18), STAR); p.ell((7, 6, 23, 16), HULL)            # the big dish
    p.line([(15, 11), (15, 4)], DARK)
    p.poly([(12, 18), (18, 18), (20, 31), (10, 31)], DARK)               # its stand
    p.ell((30, 12, 40, 18), STAR); p.line([(35, 18), (35, 26)], DARK)    # a smaller dish
    p.rect((26, 24, 44, 31), '#d8c3a0'); p.rect((28, 26, 31, 28), YEL)  # the control building
    p.rect((34, 26, 37, 28), YEL); p.rect((40, 27, 42, 31), BROWN)
    for x in (2, 44): p.ell((x - 2, 26, x + 2, 31), GRN)                 # bushes
    for (x, y) in ((20, 2), (24, 6), (28, 10)):                          # a signal going out
        p.dot(x, y, RED); p.dot(x + 1, y + 1, RED)


ORDER += ['space-tug', 'cargo-capsule', 'space-taxi', 'space-elevator', 'orbital-hotel', 'ion-drive-probe',
          'lunar-rover', 'space-ark', 'comet-lander', 'mars-base', 'rocket-booster', 'ground-station']
NAMES.update({'space-tug': 'Space Tug', 'cargo-capsule': 'Cargo Capsule', 'space-taxi': 'Space Taxi',
              'space-elevator': 'Space Elevator', 'orbital-hotel': 'Orbital Hotel', 'ion-drive-probe': 'Ion Drive Probe',
              'lunar-rover': 'Lunar Rover', 'space-ark': 'Space Ark', 'comet-lander': 'Comet Lander',
              'mars-base': 'Mars Base', 'rocket-booster': 'Rocket Booster', 'ground-station': 'Ground Station'})
GROUND.update({'lunar-rover': MOON, 'mars-base': MARS, 'ground-station': EARTH})
DRAW.update({n: globals()[n.replace('-', '_')] for n in ORDER[12:]})


if __name__ == '__main__':
    out = sys.argv[1]
    os.makedirs(out, exist_ok=True)
    worst = []
    for name in ORDER:
        p = Pic(GROUND.get(name))
        DRAW[name](p)
        cols = list({c[:3] for c in p.im.get_flattened_data()})
        d, a, b = min((sum((x - y) ** 2 for x, y in zip(a, b)) ** 0.5, a, b) for a, b in itertools.combinations(cols, 2))
        if d < MIN_DISTANCE: worst.append(f'{name}: #%02x%02x%02x and #%02x%02x%02x are {d:.0f} apart' % (a + b))
        p.im.save(os.path.join(out, f'craft-{name}.png'))
        print(f'craft-{name}: {NAMES[name]}, {len(cols)} colours, nearest pair {d:.0f}')
    if worst: sys.exit('colours too close: ' + '; '.join(worst))

"""Draws the Spacecraft theme's levels (LevelSources/spacecraft), one pixel per cube.

Twelve spacecraft, each on a 48 x 36 board of starry space (with the ground of the Moon, Mars or the Earth under the
ones that land or lift off): capsule, lunar lander, space probe, solar sail, escape pod, Mars helicopter, space plane,
cargo ship, starfighter, asteroid miner, launch pad and space dock, from the plainest to the busiest. None of them is a
level of Space (its rocket, UFO, satellite, rover, space shuttle, space station and telescope) or of Cars (its rocket).
Drawn from simple shapes only (no outside artwork).

Colours too close together merge into one when a picture is made into a level, so the script stops if any two colours
of a picture are nearer than MIN_DISTANCE (RGB).

    python3 Tools/level-art/draw_spacecraft.py LevelSources/spacecraft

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

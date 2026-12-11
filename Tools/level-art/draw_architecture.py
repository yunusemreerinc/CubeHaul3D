"""Draws the Architecture theme's levels (LevelSources/architecture), one pixel per cube.

Twelve great structures of architecture, each on a 48 x 36 board of daytime sky over the ground it stands on: obelisk,
stone circle, step pyramid, triumphal arch, aqueduct, Greek temple, bell tower, ziggurat, onion domes, Gothic
cathedral, geodesic dome and amphitheater, from the plainest to the busiest. Kinds of structure, not any one
landmark, and none of them a level of Buildings (its igloo, tent, log cabin, lighthouse, windmill, skyscraper,
treehouse, castle, pagoda, suspension bridge and stadium) or of another theme. Drawn from simple shapes only (no
outside artwork).

Twelve more were added later (Spire, Watchtower, Colonnade, Rotunda, Minaret, Stone Bridge, Stilt House, Drawbridge,
Castle Keep, Cave Dwelling, Forum Ruins and Glass Dome), placed among the first ones by difficulty, so that the theme is
24.

Colours too close together merge into one when a picture is made into a level, so the script stops if any two colours
of a picture are nearer than MIN_DISTANCE (RGB).

    python3 Tools/level-art/draw_architecture.py LevelSources/architecture

The pictures are drawn 48 x 36; those whose top row and bottom row are each one colour were then made 48 x 48
by Tools/level-art/pad_to_48x48.py (six rows more above and below): run it again after drawing them.

Needs Pillow.
"""
import itertools, math, os, sys
from PIL import Image, ImageDraw

W, H = 48, 36
MIN_DISTANCE = 40
SKY = '#a9d8f5'
SAND, GRASS, WATER = '#e8c98a', '#6db34f', '#3d8fd6'
STONE, SHADE, DARK = '#d9d2c3', '#a39a88', '#5e584e'
ICE = '#d8f1ff'
GOLD, SUN, CLOUD, RED, BRICK, GREEN, BLUE, INK = ('#f2b632', '#ffe066', '#ffffff', '#d64545', '#b8643a', '#2f9e6b',
                                                 '#2f5fc4', '#2b2b33')
ORDER = ['obelisk', 'stone-circle', 'step-pyramid', 'triumphal-arch', 'aqueduct', 'greek-temple', 'bell-tower',
         'ziggurat', 'onion-domes', 'gothic-cathedral', 'geodesic-dome', 'amphitheater']
NAMES = {'obelisk': 'Obelisk', 'stone-circle': 'Stone Circle', 'step-pyramid': 'Step Pyramid',
         'triumphal-arch': 'Triumphal Arch', 'aqueduct': 'Aqueduct', 'greek-temple': 'Greek Temple',
         'bell-tower': 'Bell Tower', 'ziggurat': 'Ziggurat', 'onion-domes': 'Onion Domes',
         'gothic-cathedral': 'Gothic Cathedral', 'geodesic-dome': 'Geodesic Dome', 'amphitheater': 'Amphitheater'}


def rgb(h): return tuple(int(h[i:i + 2], 16) for i in (1, 3, 5)) + (255,)


class Pic:
    def __init__(self, ground=None, top=30):
        self.im = Image.new('RGBA', (W, H), rgb(SKY))
        self.d = ImageDraw.Draw(self.im)
        if ground: self.rect((0, top, W - 1, H - 1), ground)
    def ell(self, box, c): self.d.ellipse(box, fill=rgb(c))
    def rect(self, box, c): self.d.rectangle(box, fill=rgb(c))
    def poly(self, pts, c): self.d.polygon(pts, fill=rgb(c))
    def line(self, pts, c, w=1): self.d.line(pts, fill=rgb(c), width=w)
    def chord(self, box, a, b, c): self.d.chord(box, a, b, fill=rgb(c))
    def dot(self, x, y, c): self.d.point((x, y), fill=rgb(c))
    def sun(self, x, y, r=4): self.ell((x - r, y - r, x + r, y + r), SUN)
    def cloud(self, x, y):
        for (dx, dy, r) in ((0, 0, 3), (4, -2, 4), (8, 0, 3)): self.ell((x + dx - r, y + dy - r, x + dx + r, y + dy + r), CLOUD)
        self.rect((x, y, x + 8, y + 3), CLOUD)
    def arch(self, x0, y0, x1, y1, c):
        """An opening with a round top: x0..x1 wide, the top of the round at y0, the foot at y1."""
        r = (x1 - x0) // 2
        self.chord((x0, y0, x1, y0 + 2 * r), 180, 360, c); self.rect((x0, y0 + r, x1, y1), c)
    def pointed(self, x0, y0, x1, y1, c):
        """A Gothic opening: a pointed top over straight sides."""
        m = (x0 + x1) / 2; h = min((x1 - x0) * 3 // 4, y1 - y0)
        self.poly([(x0, y0 + h), (m, y0), (x1, y0 + h)], c); self.rect((x0, y0 + h, x1, y1), c)


def obelisk(p):
    p.sun(38, 8)
    p.poly([(20, 30), (22, 6), (26, 6), (28, 30)], STONE)                  # the shaft, a little narrower at the top
    p.poly([(24, 6), (26, 6), (28, 30), (24, 30)], SHADE)                  # its shaded side
    p.poly([(22, 6), (24, 1), (26, 6)], GOLD)                              # the gilded tip
    p.rect((16, 30, 32, 32), SHADE); p.rect((18, 29, 30, 30), STONE)       # the plinth


def stone_circle(p):
    p.sun(40, 7); p.cloud(6, 6)
    for (x, h) in ((2, 14), (10, 16), (30, 16), (40, 14)):                 # the standing stones, two pairs with lintels
        p.rect((x, 30 - h, x + 5, 30), STONE); p.rect((x + 4, 30 - h, x + 5, 30), SHADE)
    for x in (2, 30): p.rect((x - 1, 13 if x == 30 else 15, x + 14, 16 if x == 30 else 18), DARK)
    p.rect((19, 18, 26, 30), STONE); p.rect((25, 18, 26, 30), SHADE)       # a lone stone in the middle


def step_pyramid(p):
    p.sun(39, 7)
    for k in range(6):                                                     # six steps, each one narrower
        y = 30 - 4 * (k + 1); x0, x1 = 4 + 3 * k, 44 - 3 * k
        p.rect((x0, y, x1, y + 4), SAND); p.rect((x0, y + 3, x1, y + 4), SHADE)
        p.rect((24, y, x1, y + 2), STONE)                                  # the lit side
    p.rect((22, 6, 26, 30), SHADE); p.rect((23, 6, 25, 30), DARK)           # the stair up the front


def triumphal_arch(p):
    p.cloud(4, 5); p.cloud(36, 4)
    p.rect((8, 6, 40, 30), STONE)                                          # the gate
    p.rect((6, 4, 42, 8), SHADE); p.rect((10, 1, 38, 4), STONE)            # cornice and attic
    p.rect((16, 2, 32, 3), GOLD)                                           # the inscription
    p.arch(18, 13, 30, 30, SKY)                                            # the great arch, sky through it
    for x in (10, 34): p.arch(x, 18, x + 4, 30, SHADE)                     # the small side arches
    for x in (16, 31): p.rect((x, 10, x + 1, 30), SHADE)                   # columns
    p.rect((0, 31, 47, 35), DARK)                                          # the road


def aqueduct(p):
    p.cloud(36, 24)
    p.rect((0, 30, 47, 35), WATER)                                         # the river under it
    p.rect((0, 6, 47, 9), SHADE); p.rect((0, 5, 47, 6), BLUE)              # the water channel on top
    p.rect((0, 9, 47, 30), STONE)
    for x in range(-2, 48, 8): p.arch(x + 2, 10, x + 7, 18, SKY)           # the upper tier, small arches
    for x in range(-4, 48, 12): p.arch(x + 2, 21, x + 11, 32, SKY)         # the lower tier, big arches
    p.rect((0, 19, 47, 20), SHADE)


def greek_temple(p):
    p.cloud(2, 4); p.sun(42, 5, 3)
    p.poly([(4, 11), (24, 2), (44, 11)], STONE)                            # the pediment
    p.poly([(10, 10), (24, 4), (38, 10)], SHADE)
    p.rect((4, 11, 44, 13), STONE); p.rect((4, 13, 44, 14), SHADE)         # the beam over the columns
    for x in range(6, 44, 6): p.rect((x, 14, x + 3, 27), STONE); p.rect((x + 2, 14, x + 3, 27), SHADE)  # columns
    for (y, i) in ((27, 0), (29, 2), (31, 4)): p.rect((2 + i, y, 46 - i, y + 1), STONE); p.rect((2 + i, y + 1, 46 - i, y + 1), SHADE)  # steps
    p.rect((0, 33, 47, 35), GRASS)


def bell_tower(p):
    p.cloud(32, 6)
    p.rect((16, 10, 32, 31), BRICK)                                        # the tower
    p.rect((14, 8, 34, 10), STONE); p.rect((14, 18, 34, 19), STONE)        # cornices
    p.poly([(16, 8), (24, -1), (32, 8)], GREEN)                            # the copper spire
    p.arch(19, 11, 29, 18, INK)                                            # the belfry, open
    p.chord((20, 13, 28, 21), 180, 360, GOLD); p.rect((23, 17, 25, 18), GOLD)  # the bell
    for y in (22, 26): p.rect((20, y, 22, y + 2), INK); p.rect((26, y, 28, y + 2), INK)  # windows
    p.rect((0, 31, 47, 35), GRASS); p.rect((14, 31, 34, 32), STONE)


def ziggurat(p):
    p.sun(8, 7)
    for (y, x0, x1, c) in ((24, 2, 46, BRICK), (17, 9, 39, SAND), (11, 15, 33, BRICK)):  # three terraces
        p.rect((x0, y, x1, y + 7 if y == 24 else y + 6), c); p.rect((x0, y, x1, y + 1), SHADE)
    p.rect((19, 5, 29, 11), STONE); p.rect((22, 7, 26, 11), INK)           # the shrine on top
    p.poly([(21, 31), (22, 11), (26, 11), (27, 31)], STONE)                # the great stair
    for y in range(13, 31, 3): p.line([(21, y), (27, y)], SHADE)
    for x in (6, 42): p.rect((x - 1, 26, x + 1, 31), INK)                  # doors at the foot
    p.rect((0, 31, 47, 35), SAND)


def onion(p, cx, top, r, c, band):
    """An onion dome on a drum: a round bulb pinched to a point, with a gold cross-tip."""
    p.ell((cx - r, top + 2, cx + r, top + 2 + 2 * r), c)
    p.poly([(cx - r + 1, top + 4), (cx, top - 1), (cx + r - 1, top + 4)], c)
    p.line([(cx, top - 4), (cx, top - 1)], GOLD); p.line([(cx - 1, top - 3), (cx + 1, top - 3)], GOLD)
    for k in (-r // 2, r // 2): p.line([(cx + k, top + 3), (cx + k, top + 1 + 2 * r)], band)


def onion_domes(p):
    p.cloud(2, 3)
    p.rect((6, 20, 42, 31), CLOUD)                                         # the white walls
    for (cx, w, h) in ((12, 3, 10), (24, 4, 14), (36, 3, 10)): p.rect((cx - w, 30 - h - 6, cx + w, 31), CLOUD)  # drums
    onion(p, 12, 6, 4, RED, GOLD); onion(p, 24, 2, 5, BLUE, GOLD); onion(p, 36, 6, 4, GREEN, GOLD)
    for x in (10, 22, 34): p.arch(x, 23, x + 4, 28, INK)                   # windows
    p.arch(21, 24, 27, 31, BRICK)                                          # the door
    p.rect((0, 31, 47, 35), GRASS)


def gothic_cathedral(p):
    p.cloud(18, 2)
    p.rect((8, 12, 40, 31), STONE)                                         # the front
    for x0 in (4, 34):                                                     # the two towers and their spires
        p.rect((x0, 8, x0 + 10, 31), STONE); p.rect((x0 + 8, 8, x0 + 10, 31), SHADE)
        p.poly([(x0, 8), (x0 + 5, -4), (x0 + 10, 8)], DARK)
        p.pointed(x0 + 3, 12, x0 + 7, 18, INK)
    p.poly([(14, 12), (24, 4), (34, 12)], SHADE)                            # the gable
    p.ell((19, 11, 29, 21), INK); p.ell((20, 12, 28, 20), BLUE)            # the rose window
    p.line([(24, 12), (24, 20)], INK); p.line([(20, 16), (28, 16)], INK); p.ell((22, 14, 26, 18), RED)
    p.pointed(19, 22, 29, 31, BRICK)                                       # the doorway
    p.line([(24, 25), (24, 31)], INK)
    p.rect((0, 31, 47, 35), DARK)


def geodesic_dome(p):
    p.sun(42, 6, 3); p.cloud(3, 4)
    p.chord((4, 6, 44, 54), 180, 360, ICE)                                 # the glass half-sphere
    cx, cy, r = 24, 30, 20
    rings = [(0, 1), (24, 1), (48, 1), (72, 1)]
    pts = {}
    for i, (deg, _) in enumerate(rings):                                   # nodes on four rings, a few to a ring
        n = [10, 8, 6, 1][i]; rr = r * math.cos(math.radians(deg)); y = cy - r * math.sin(math.radians(deg))
        pts[i] = [(cx - rr + 2 * rr * k / max(1, n - 1), y) if n > 1 else (cx, y) for k in range(n)]
    for i in range(3):
        for a, b in zip(pts[i], pts[i][1:]): p.line([a, b], DARK)
        for k, a in enumerate(pts[i]):
            up = pts[i + 1]
            j = min(range(len(up)), key=lambda j: abs(up[j][0] - a[0]))
            p.line([a, up[j]], DARK)
            if j + 1 < len(up) and up[j][0] < a[0]: p.line([a, up[j + 1]], DARK)
            if j > 0 and up[j][0] > a[0]: p.line([a, up[j - 1]], DARK)
    p.arch(20, 23, 28, 30, INK)                                            # the way in
    p.rect((0, 30, 47, 35), GRASS); p.rect((2, 30, 46, 31), SHADE)


def amphitheater(p):
    p.sun(41, 5, 3); p.cloud(2, 3)
    p.ell((1, 6, 46, 34), SHADE)                                           # the outer wall, an oval seen from above
    p.ell((4, 9, 43, 31), STONE)                                           # the stands
    for k in range(3): p.ell((8 + 2 * k, 12 + k, 39 - 2 * k, 28 - k), SHADE if k % 2 else STONE)  # rows of seats
    p.ell((13, 15, 34, 25), SAND)                                          # the arena
    p.ell((20, 18, 27, 22), BRICK)                                         # the floor's middle
    for x in range(4, 45, 5):                                              # arches round the front of the wall
        y = 28 + int(3 * math.sin(math.pi * (x - 1) / 45))
        p.rect((x, y, x + 2, y + 2), INK)
    p.rect((0, 34, 47, 35), GRASS)


DRAW = {'obelisk': (obelisk, SAND, 30), 'stone-circle': (stone_circle, GRASS, 30), 'step-pyramid': (step_pyramid, SAND, 30),
        'triumphal-arch': (triumphal_arch, None, 30), 'aqueduct': (aqueduct, None, 30), 'greek-temple': (greek_temple, None, 30),
        'bell-tower': (bell_tower, None, 30), 'ziggurat': (ziggurat, None, 30), 'onion-domes': (onion_domes, None, 30),
        'gothic-cathedral': (gothic_cathedral, None, 30), 'geodesic-dome': (geodesic_dome, None, 30),
        'amphitheater': (amphitheater, None, 30)}


def draw(slug):
    fn, ground, top = DRAW[slug]
    p = Pic(ground, top); fn(p)
    return p.im


# The buildings added later.
WOOD, TEAL, PURPLE = '#7a4a26', '#36c2b4', '#7b4fc9'


def spire(p):
    p.cloud(4, 6)
    p.poly([(20, 30), (24, 2), (28, 30)], STONE)                           # the tall thin spire
    p.poly([(24, 2), (28, 30), (24, 30)], SHADE)                           # its shaded side
    p.rect((16, 26, 32, 30), STONE); p.rect((16, 29, 32, 30), SHADE)       # the base


def colonnade(p):
    p.sun(40, 6)
    p.rect((4, 9, 43, 12), STONE); p.rect((4, 12, 43, 13), SHADE)         # the long beam
    for x in range(6, 42, 6): p.rect((x, 13, x + 2, 29), STONE); p.rect((x + 2, 13, x + 2, 29), SHADE)  # a row of columns
    p.rect((4, 29, 43, 30), SHADE)


def rotunda(p):
    p.cloud(34, 4)
    p.chord((10, 4, 38, 24), 180, 360, STONE)                              # the round dome
    p.chord((24, 4, 38, 24), 270, 360, SHADE)
    p.rect((10, 14, 38, 16), SHADE)                                        # the ring under it
    for x in range(12, 37, 5): p.rect((x, 16, x + 2, 28), STONE)           # columns all round
    p.rect((8, 28, 40, 30), SHADE); p.dot(24, 4, GOLD)


def minaret(p):
    p.sun(8, 6)
    p.rect((21, 8, 27, 30), CLOUD)                                         # the slim tower
    for y in (12, 20): p.rect((19, y, 29, y + 1), STONE)                   # its balconies
    p.poly([(21, 8), (24, 1), (27, 8)], TEAL)                              # the pointed cap
    p.dot(24, 0, GOLD)
    for y in (15, 24): p.rect((23, y, 25, y + 2), INK)                     # small windows
    p.rect((12, 26, 36, 30), STONE); p.chord((14, 20, 22, 30), 180, 360, TEAL)  # the hall at its foot


def watchtower(p):
    p.cloud(32, 5)
    for (x0, x1) in ((14, 18), (34, 30)): p.line([(x0, 30), (x1, 12)], WOOD, 2)  # the legs
    p.line([(16, 22), (32, 22)], WOOD); p.line([(17, 22), (31, 14)], WOOD); p.line([(31, 22), (17, 14)], WOOD)  # cross braces
    p.rect((14, 8, 34, 13), WOOD); p.rect((16, 9, 32, 11), SKY)            # the lookout
    p.poly([(12, 8), (24, 2), (36, 8)], RED)                               # its roof
    p.line([(22, 13), (22, 30)], SHADE)                                    # the ladder
    for y in range(15, 30, 3): p.line([(21, y), (23, y)], SHADE)
    for x in (4, 42): p.poly([(x - 3, 30), (x, 22), (x + 3, 30)], GREEN)   # trees


def stone_bridge(p):
    p.cloud(4, 4); p.sun(40, 6)
    p.rect((0, 26, 47, 35), WATER)                                         # the river
    p.rect((0, 12, 47, 16), STONE); p.rect((0, 10, 47, 11), SHADE)         # the road deck and its wall
    for x in (0, 16, 32): p.rect((x, 16, x + 15, 28), STONE)
    for x in (2, 18, 34): p.arch(x, 17, x + 11, 28, WATER)                 # three arches over the water
    for x in (2, 18, 34): p.chord((x, 17, x + 11, 28), 180, 360, SKY)
    for x in (15, 31): p.rect((x, 16, x + 1, 28), SHADE)                   # the piers
    p.rect((20, 30, 26, 31), CLOUD)                                        # a ripple
    p.rect((6, 7, 9, 9), RED); p.rect((30, 7, 33, 9), BLUE)                # people crossing


def castle_keep(p):
    p.cloud(2, 4)
    p.rect((12, 8, 36, 30), STONE); p.rect((30, 8, 36, 30), SHADE)         # the square keep
    for x in range(12, 37, 4): p.rect((x, 5, x + 2, 8), STONE)             # battlements
    p.arch(20, 20, 28, 30, WOOD); p.line([(24, 20), (24, 30)], DARK)       # the door
    for x in (16, 30): p.rect((x, 12, x + 1, 16), INK)                     # arrow slits
    p.rect((22, 12, 26, 15), INK)
    p.line([(24, 5), (24, -1)], DARK); p.poly([(25, 0), (32, 2), (25, 4)], RED)  # the flag
    p.rect((0, 30, 47, 35), GRASS); p.rect((20, 30, 28, 35), SAND)        # the path
    for x in (4, 42): p.ell((x - 3, 24, x + 3, 30), GREEN)


def stilt_house(p):
    p.sun(40, 6)
    p.rect((0, 27, 47, 35), WATER); p.rect((0, 31, 47, 32), BLUE)          # the lake
    for x in (12, 20, 28, 36): p.rect((x, 18, x + 1, 33), WOOD)            # the stilts
    p.rect((10, 12, 38, 19), SAND); p.rect((10, 18, 38, 19), WOOD)         # the hut
    p.poly([(6, 13), (24, 2), (42, 13)], BRICK)                            # the thatched roof
    p.line([(12, 10), (36, 10)], WOOD)
    p.rect((22, 13, 26, 18), INK); p.rect((14, 14, 17, 16), INK); p.rect((31, 14, 34, 16), INK)  # door and windows
    p.rect((38, 17, 46, 18), WOOD); p.line([(46, 18), (46, 30)], WOOD)     # the jetty
    p.poly([(2, 24), (10, 24), (8, 26), (4, 26)], RED)                     # a little boat
    p.line([(6, 18), (6, 24)], DARK)


def drawbridge(p):
    p.cloud(32, 3)
    p.rect((0, 26, 47, 35), WATER)                                         # the moat
    p.rect((26, 6, 47, 30), STONE); p.rect((26, 6, 28, 30), SHADE)         # the gatehouse
    for x in range(26, 47, 4): p.rect((x, 3, x + 2, 6), STONE)
    p.arch(30, 14, 40, 30, INK)                                            # the gateway
    for x in range(31, 40, 2): p.line([(x, 14), (x, 22)], DARK)            # the portcullis, half up
    p.poly([(2, 25), (30, 25), (30, 28), (2, 28)], WOOD)                   # the bridge, let down
    for x in range(6, 30, 4): p.line([(x, 25), (x, 28)], DARK)
    p.line([(30, 12), (4, 25)], DARK); p.line([(30, 10), (2, 24)], DARK)   # the chains
    p.rect((0, 22, 2, 35), GRASS)
    p.rect((40, 10, 42, 12), INK); p.line([(44, 3), (44, -1)], DARK); p.rect((45, 0, 47, 2), BLUE)  # a window and a flag


def cave_dwelling(p):
    p.sun(41, 5, 3)
    p.poly([(0, 4), (12, 2), (30, 5), (47, 3), (47, 35), (0, 35)], BRICK)  # the cliff face
    p.poly([(0, 12), (20, 10), (47, 13), (47, 16), (0, 16)], SAND)         # a layer of paler rock
    p.poly([(0, 26), (47, 24), (47, 27), (0, 29)], SAND)
    for (x, y) in ((4, 6), (16, 5), (32, 7)): p.arch(x, y, x + 6, y + 5, INK)  # rooms cut into the rock
    for (x, y) in ((8, 18), (26, 18), (38, 17)): p.arch(x, y, x + 7, y + 6, INK)
    for (x, y) in ((6, 7), (34, 8)): p.rect((x, y + 1, x + 1, y + 3), GOLD)  # lamplight inside
    p.rect((10, 20, 12, 23), GOLD)
    for x in (13, 33): p.line([(x, 11), (x, 18)], WOOD); [p.line([(x - 1, y), (x + 1, y)], WOOD) for y in (12, 15)]  # ladders
    p.rect((20, 30, 30, 35), DARK); p.arch(21, 29, 29, 35, INK)            # the big doorway below
    for x in (2, 44): p.poly([(x - 2, 35), (x, 29), (x + 2, 35)], GREEN)   # bushes
    p.rect((24, 15, 26, 16), RED)                                          # a hanging rug


def forum_ruins(p):
    p.cloud(2, 3); p.sun(42, 5, 3)
    p.rect((0, 28, 47, 35), SAND); p.rect((0, 30, 47, 31), SHADE)          # the old paving
    for (x, h) in ((4, 18), (11, 22), (18, 12), (36, 22), (43, 16)): p.rect((x, 28 - h, x + 3, 28), STONE); p.rect((x + 3, 28 - h, x + 3, 28), SHADE)  # broken columns
    p.rect((9, 4, 16, 6), STONE); p.rect((9, 6, 16, 6), SHADE)             # a beam still on two
    p.poly([(26, 28), (24, 16), (30, 12), (34, 28)], BRICK)                # a crumbling brick wall
    p.arch(27, 19, 31, 28, INK)
    for (x, y) in ((20, 31), (30, 32), (6, 32), (40, 33)): p.rect((x, y, x + 3, y + 1), STONE)  # fallen stones
    p.rect((22, 26, 23, 27), GRASS); p.rect((38, 24, 39, 27), GRASS); p.rect((14, 27, 16, 28), GRASS)  # weeds
    p.rect((44, 32, 46, 34), RED); p.rect((44, 30, 46, 31), INK)           # a visitor


def glass_dome(p):
    p.cloud(2, 2); p.cloud(37, 3)
    p.rect((0, 30, 47, 35), GRASS)
    p.chord((6, 6, 42, 50), 180, 360, ICE)                                 # the glass dome
    for x in (12, 18, 24, 30, 36): p.line([(24, 6), (x, 28)], SHADE)      # its ribs
    for (y, x0, x1) in ((12, 15, 33), (19, 9, 39), (25, 7, 41)): p.line([(x0, y), (x1, y)], SHADE)
    for (x, y, c) in ((14, 22, GREEN), (20, 18, GREEN), (30, 20, GREEN), (34, 24, GREEN)):  # palms inside
        p.ell((x - 3, y - 2, x + 3, y + 2), c); p.line([(x, y + 2), (x, 28)], WOOD)
    for (x, y, c) in ((17, 26, RED), (26, 25, PURPLE), (38, 27, GOLD), (10, 27, PURPLE)): p.rect((x, y, x + 1, y + 1), c)  # flowers
    p.rect((4, 28, 44, 30), STONE); p.rect((22, 24, 26, 28), TEAL)         # the base and the door
    p.dot(24, 5, RED)


ORDER += ['spire', 'colonnade', 'rotunda', 'minaret', 'watchtower', 'stone-bridge', 'castle-keep', 'stilt-house',
          'drawbridge', 'cave-dwelling', 'forum-ruins', 'glass-dome']
NAMES.update({'spire': 'Spire', 'colonnade': 'Colonnade', 'rotunda': 'Rotunda', 'minaret': 'Minaret',
              'watchtower': 'Watchtower', 'stone-bridge': 'Stone Bridge', 'castle-keep': 'Castle Keep',
              'stilt-house': 'Stilt House', 'drawbridge': 'Drawbridge', 'cave-dwelling': 'Cave Dwelling',
              'forum-ruins': 'Forum Ruins', 'glass-dome': 'Glass Dome'})
DRAW.update({'spire': (spire, GRASS, 30), 'colonnade': (colonnade, SAND, 30), 'rotunda': (rotunda, GRASS, 30),
             'minaret': (minaret, SAND, 30), 'watchtower': (watchtower, GRASS, 30), 'stone-bridge': (stone_bridge, None, 30),
             'castle-keep': (castle_keep, None, 30), 'stilt-house': (stilt_house, None, 30), 'drawbridge': (drawbridge, None, 30),
             'cave-dwelling': (cave_dwelling, None, 30), 'forum-ruins': (forum_ruins, None, 30), 'glass-dome': (glass_dome, None, 30)})


if __name__ == '__main__':
    out = sys.argv[1]
    os.makedirs(out, exist_ok=True)
    for slug in ORDER:
        im = draw(slug)
        cols = sorted({c[:3] for c in im.get_flattened_data()})
        near = min(((math.dist(a, b), a, b) for a, b in itertools.combinations(cols, 2)), default=(999, None, None))
        if near[0] < MIN_DISTANCE: sys.exit(f'{slug}: colours {near[1]} and {near[2]} are only {near[0]:.0f} apart')
        im.convert('RGB').save(os.path.join(out, f'arch-{slug}.png'))
        print(f'arch-{slug}: {NAMES[slug]}, {len(cols)} colours, nearest pair {near[0]:.0f}')

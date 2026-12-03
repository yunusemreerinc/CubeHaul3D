"""Draws the Architecture theme's levels (LevelSources/architecture), one pixel per cube.

Twelve great structures of architecture, each on a 48 x 36 board of daytime sky over the ground it stands on: obelisk,
stone circle, step pyramid, triumphal arch, aqueduct, Greek temple, bell tower, ziggurat, onion domes, Gothic
cathedral, geodesic dome and amphitheater, from the plainest to the busiest. Kinds of structure, not any one
landmark, and none of them a level of Buildings (its igloo, tent, log cabin, lighthouse, windmill, skyscraper,
treehouse, castle, pagoda, suspension bridge and stadium) or of another theme. Drawn from simple shapes only (no
outside artwork).

Colours too close together merge into one when a picture is made into a level, so the script stops if any two colours
of a picture are nearer than MIN_DISTANCE (RGB).

    python3 Tools/level-art/draw_architecture.py LevelSources/architecture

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

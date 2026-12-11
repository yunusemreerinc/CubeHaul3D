"""Draws the Sky theme's levels (LevelSources/sky), one pixel per cube.

Twelve things in the sky, each on a 48 x 36 board of a day, stormy or night sky over the ground: cloud, raindrop,
snowflake, crescent moon, lightning, kite, birds, umbrella in the rain, tornado, weather vane, constellation and
aurora, from the plainest to the busiest. None of them is a level of Space, Planets, Aircraft or Nature (its rainbow and
sunset). Drawn from simple shapes only (no outside artwork).

Twelve more were added later (Thundercloud, Sunbeams, Rain Shower, Mackerel Sky, Contrail, Half Moon, Moonrise, Night
Sky, Sky Lantern, Sun Halo, Storm Front and Double Rainbow), placed among the first ones by difficulty, so that the
theme is 24.

Colours too close together merge into one when a picture is made into a level, so the script stops if any two colours
of a picture are nearer than MIN_DISTANCE (RGB).

    python3 Tools/level-art/draw_sky.py LevelSources/sky

The pictures are drawn 48 x 36; those whose top row and bottom row are each one colour were then made 48 x 48
by Tools/level-art/pad_to_48x48.py (six rows more above and below): run it again after drawing them.

Needs Pillow.
"""
import itertools, math, os, sys
from PIL import Image, ImageDraw

W, H = 48, 36
MIN_DISTANCE = 40
DAY, STORM, NIGHT = '#8ecdf2', '#5f6f86', '#16204a'
GRASS, WET, HILL = '#5aa64a', '#33503a', '#2e4a3c'
WHT, INK, YEL, RED, BLU, GRY, ORG = '#ffffff', '#1d2333', '#ffd23f', '#e63946', '#2f6fd1', '#c3cad6', '#ff8c2b'
ORDER = ['cloud', 'raindrop', 'snowflake', 'crescent-moon', 'lightning', 'kite', 'birds', 'umbrella', 'tornado',
         'weather-vane', 'constellation', 'aurora']
NAMES = {'cloud': 'Cloud', 'raindrop': 'Raindrop', 'snowflake': 'Snowflake', 'crescent-moon': 'Crescent Moon',
         'lightning': 'Lightning', 'kite': 'Kite', 'birds': 'Birds', 'umbrella': 'Umbrella', 'tornado': 'Tornado',
         'weather-vane': 'Weather Vane', 'constellation': 'Constellation', 'aurora': 'Aurora'}
SKY = {'cloud': DAY, 'raindrop': STORM, 'snowflake': NIGHT, 'crescent-moon': NIGHT, 'lightning': STORM, 'kite': DAY,
       'birds': DAY, 'umbrella': STORM, 'tornado': STORM, 'weather-vane': DAY, 'constellation': NIGHT, 'aurora': NIGHT}
GROUND = {DAY: GRASS, STORM: WET, NIGHT: HILL}


def rgb(h): return tuple(int(h[i:i + 2], 16) for i in (1, 3, 5)) + (255,)


class Pic:
    def __init__(self, sky, ground=31):
        self.im = Image.new('RGBA', (W, H), rgb(sky))
        self.d = ImageDraw.Draw(self.im)
        self.rect((0, ground, W - 1, H - 1), GROUND[sky])
    def ell(self, box, c): self.d.ellipse(box, fill=rgb(c))
    def rect(self, box, c): self.d.rectangle(box, fill=rgb(c))
    def poly(self, pts, c): self.d.polygon(pts, fill=rgb(c))
    def line(self, pts, c, w=1): self.d.line(pts, fill=rgb(c), width=w)
    def puff(self, x, y, w, c=WHT):
        """A cloud w wide, its bottom at y."""
        self.ell((x, y - w // 3, x + w // 2, y), c); self.ell((x + w // 2, y - w // 3, x + w, y), c)
        self.ell((x + w // 5, y - w // 2, x + 4 * w // 5, y - w // 8), c); self.rect((x + w // 6, y - w // 6, x + 5 * w // 6, y), c)


def cloud(p):
    p.puff(6, 24, 36)


def raindrop(p):
    p.poly([(24, 3), (32, 18), (16, 18)], '#6fb7f2')                    # the drop's point
    p.ell((15, 11, 33, 29), '#6fb7f2')                                   # its round bottom
    p.ell((19, 15, 23, 20), WHT)                                         # shine
    for (x, y) in ((6, 8), (40, 12), (10, 22), (42, 24)): p.line([(x, y), (x - 1, y + 3)], '#a9d2f7')  # other raindrops


def snowflake(p):
    cx, cy = 24, 16
    for k in range(6):                                                   # six arms with little branches
        a = math.radians(k * 60)
        ex, ey = cx + 13 * math.cos(a), cy + 13 * math.sin(a)
        p.line([(cx, cy), (ex, ey)], WHT, 2)
        for t, l in ((0.5, 4), (0.8, 3)):
            bx, by = cx + 13 * t * math.cos(a), cy + 13 * t * math.sin(a)
            for s in (-1, 1):
                b = a + s * math.radians(50)
                p.line([(bx, by), (bx + l * math.cos(b), by + l * math.sin(b))], WHT)
    p.ell((cx - 2, cy - 2, cx + 2, cy + 2), '#9ec9ff')


def crescent_moon(p):
    p.ell((12, 3, 36, 27), YEL)                                          # the moon
    p.ell((19, 0, 43, 24), NIGHT)                                        # the shadow that makes the crescent
    for (x, y) in ((40, 26), (44, 8), (6, 6), (30, 29)): p.rect((x, y, x, y), WHT)  # stars
    p.ell((14, 12, 17, 15), '#e0b000')                                   # a crater


def lightning(p):
    p.puff(4, 12, 40, GRY)                                               # the storm cloud
    p.poly([(26, 10), (18, 22), (24, 22), (18, 32), (32, 18), (25, 18), (30, 10)], YEL)  # the bolt
    for (x, y) in ((8, 16), (12, 22), (38, 18), (42, 25)): p.line([(x, y), (x - 1, y + 3)], '#a9d2f7')  # rain


def kite(p):
    p.poly([(30, 2), (40, 12), (30, 24), (20, 12)], RED)                 # the kite
    p.poly([(30, 2), (40, 12), (30, 12)], YEL); p.poly([(30, 12), (30, 24), (20, 12)], YEL)
    p.line([(30, 2), (30, 24)], INK); p.line([(20, 12), (40, 12)], INK)  # the frame
    p.line([(30, 24), (24, 28), (18, 26), (10, 31)], INK)                # the string... running to the ground
    for (x, y) in ((25, 27), (19, 27)): p.poly([(x, y - 1), (x + 2, y + 1), (x - 2, y + 1)], BLU)  # tail bows
    p.puff(2, 10, 14)


def birds(p):
    for (x, y, s) in ((10, 8, 4), (20, 4, 3), (30, 10, 4), (38, 5, 3), (24, 16, 5), (14, 20, 3)):  # a flock of Vs
        p.line([(x - s, y - s // 2), (x, y), (x + s, y - s // 2)], INK, 2 if s > 3 else 1)
    p.ell((36, 16, 46, 26), YEL)                                         # the sun, low
    p.puff(2, 30, 16)


def umbrella(p):
    for (x, y) in ((4, 4), (10, 14), (40, 6), (44, 18), (6, 26), (42, 28), (14, 2), (36, 2)):
        p.line([(x, y), (x - 1, y + 3)], '#a9d2f7')                     # rain
    p.d.chord((8, 6, 40, 26), 180, 360, fill=rgb(RED))                   # the canopy
    for x in (16, 24, 32): p.d.chord((x - 8, 14, x, 20), 0, 180, fill=rgb(STORM))  # its scalloped edge
    p.line([(24, 6), (24, 29)], INK, 2)                                  # the handle
    p.d.arc((20, 25, 25, 31), 0, 180, fill=rgb(INK), width=2)
    p.ell((22, 3, 26, 7), YEL)                                           # the tip


def tornado(p):
    p.puff(2, 8, 44, GRY)                                                # the storm cloud
    for k, y in enumerate(range(8, 30, 3)):                              # the twisting funnel, narrowing
        half = 12 - k * 1.4
        x = 24 + (3 if k % 2 else -3) * (k / 7)
        p.ell((x - half, y, x + half, y + 4), '#9aa6b8' if k % 2 else WHT)
    for (x, y) in ((8, 26), (38, 22), (12, 18)): p.rect((x, y, x + 1, y + 1), INK)  # flying debris


def weather_vane(p):
    p.rect((22, 12, 24, 31), INK)                                        # the pole
    p.rect((14, 18, 32, 19), INK); p.rect((22, 10, 24, 28), INK)         # the cross arms
    for (x, y, ch) in ((11, 16, 'W'), (33, 16, 'E')): p.rect((x, y, x + 2, y + 4), INK)  # end caps
    p.poly([(10, 6), (20, 2), (34, 6), (36, 2), (38, 10), (20, 10)], INK)  # the rooster's body and tail
    p.ell((8, 2, 14, 8), INK); p.poly([(8, 4), (4, 6), (8, 6)], ORG)    # head and beak
    p.ell((9, 1, 12, 3), RED)                                            # comb
    p.puff(30, 28, 16)
    p.ell((38, 14, 46, 22), YEL)                                         # the sun


def constellation(p):
    stars = [(6, 8), (12, 10), (18, 9), (24, 12), (28, 20), (38, 20), (40, 12)]  # a dipper
    p.line(stars[:5], '#5d6fa8'); p.line([stars[4], stars[5], stars[6], stars[3]], '#5d6fa8')
    for (x, y) in stars: p.poly([(x, y - 2), (x + 2, y), (x, y + 2), (x - 2, y)], YEL); p.rect((x, y, x, y), WHT)
    for (x, y) in ((44, 4), (30, 4), (8, 24), (20, 26), (44, 28), (34, 28)): p.rect((x, y, x, y), WHT)  # far stars
    p.ell((40, 0, 46, 6), '#f2e6b0')                                     # a small moon


def aurora(p):
    for (y0, c) in ((6, '#3ddc84'), (11, '#22b8cf'), (15, '#b45cff')):   # curtains of light
        pts = [(x, y0 + 4 * math.sin(x / 6)) for x in range(0, W, 2)]
        for dy in range(4): p.line([(x, y + dy) for (x, y) in pts], c)
    for (x, y) in ((4, 2), (20, 1), (36, 3), (44, 1), (12, 26), (40, 24)): p.rect((x, y, x, y), WHT)  # stars
    for (x, h) in ((6, 8), (14, 10), (36, 9), (44, 7)):                  # pines on the hill
        p.poly([(x, 31 - h), (x - 3, 31), (x + 3, 31)], '#0f2a1e')


DRAW = {n: globals()[n.replace('-', '_')] for n in ORDER}


# The sky sights added later.
MOON, PALE, GRN, PUR = '#f2e6b0', '#dde7f2', '#4cd68a', '#8e5bd6'


def sunbeams(p):
    for k in range(7):                                                 # beams fanning down through a gap
        a = math.radians(57 + k * 11)
        p.poly([(24, 6), (24 + 40 * math.cos(a - 0.03), 6 + 40 * math.sin(a - 0.03)),
                (24 + 40 * math.cos(a + 0.03), 6 + 40 * math.sin(a + 0.03))], YEL)
    for (x, y, r) in ((8, 6, 8), (18, 3, 7), (32, 4, 8), (42, 7, 7)): p.ell((x - r, y - r, x + r, y + r), WHT)  # clouds


def thundercloud(p):
    for (x, y, r) in ((14, 12, 8), (24, 8, 10), (34, 12, 8), (24, 15, 9)): p.ell((x - r, y - r, x + r, y + r), GRY)
    p.rect((8, 16, 40, 20), GRY)
    p.poly([(22, 20), (26, 20), (24, 25), (28, 25), (20, 33), (22, 26), (19, 26)], YEL)  # a bolt


def contrail(p):
    sun = YEL
    p.ell((2, 2, 12, 12), sun)                                         # the sun
    p.line([(0, 30), (34, 8)], WHT, 3)                                 # the white trail
    p.line([(0, 26), (30, 7)], PALE, 1)
    p.line([(47, 20), (20, 2)], WHT, 2)                                # a second trail crossing it
    p.poly([(34, 6), (42, 4), (40, 7), (34, 9)], GRY)                  # the tiny plane
    p.poly([(36, 7), (38, 11), (39, 7)], GRY)
    p.poly([(18, 1), (22, 0), (21, 3)], RED)                           # the other plane
    for (x, y, w) in ((4, 18, 10), (30, 22, 14), (12, 25, 8)): p.ell((x, y, x + w, y + w // 3), GRY)  # wisps of cloud
    for (x, y) in ((40, 14), (44, 12)): p.line([(x - 1, y - 1), (x, y), (x + 1, y - 1)], INK)  # birds
    p.ell((26, 27, 44, 36), HILL); p.ell((-4, 28, 14, 38), HILL)       # hills


def night_sky(p):
    for (x, y) in ((4, 4), (12, 9), (20, 3), (28, 12), (36, 5), (44, 10), (8, 18), (40, 20), (24, 22), (16, 26), (32, 25)):
        p.rect((x, y, x, y), WHT)                                      # stars
    for (x, y) in ((12, 9), (36, 5), (24, 22)): p.rect((x - 1, y, x + 1, y), WHT); p.rect((x, y - 1, x, y + 1), WHT)
    p.ell((38, 14, 46, 22), MOON)                                      # a full moon
    p.line([(2, 16), (10, 12)], YEL)                                   # a shooting star


def sun_halo(p):
    p.d.ellipse((6, 1, 42, 37), outline=rgb(ORG), width=1)            # the ring of light
    p.d.ellipse((8, 3, 40, 35), outline=rgb(PALE), width=2)
    p.ell((19, 14, 29, 24), YEL); p.ell((21, 16, 27, 22), WHT)         # the sun
    for x in (6, 41): p.rect((x, 18, x + 1, 19), WHT)                  # sun dogs


def moonrise(p):
    p.ell((14, 9, 34, 29), ORG)                                        # the big moon rising
    p.ell((18, 13, 22, 17), '#c9601a'); p.ell((26, 19, 29, 22), '#c9601a')
    for x in range(0, 48, 6): p.poly([(x, 31), (x + 3, 24), (x + 6, 31)], HILL)  # treetops in front
    for (x, y) in ((5, 5), (40, 4), (30, 9)): p.rect((x, y, x, y), WHT)


def mackerel_sky(p):
    for y in range(3, 26, 5):                                          # rows of little clouds
        for x in range(1 + (y // 5 % 2) * 4, 48, 8):
            p.ell((x, y, x + 6, y + 3), WHT)
            p.rect((x + 1, y + 3, x + 5, y + 3), GRY)


def rain_shower(p):
    for (x, y, r) in ((14, 8, 7), (24, 5, 8), (34, 8, 7)): p.ell((x - r, y - r, x + r, y + r), GRY)
    p.rect((8, 8, 40, 13), GRY)
    for x in range(8, 40, 4):                                          # streaks of rain
        for y in (16, 22, 27): p.line([(x + (y % 3), y), (x + (y % 3) - 1, y + 3)], BLU)
    p.ell((30, 31, 46, 34), BLU)                                       # a puddle


def lantern(p):
    for (x, y, s) in ((10, 18, 1), (38, 10, 1), (30, 24, 1)): p.rect((x, y, x + 1, y + 2), ORG)  # far lanterns
    p.poly([(16, 6), (32, 6), (29, 26), (19, 26)], ORG)                # the paper lantern
    p.poly([(19, 9), (29, 9), (27, 23), (21, 23)], YEL)                # its glow
    p.rect((20, 26, 28, 27), RED); p.ell((22, 23, 26, 27), WHT)        # the flame below
    for (x, y) in ((4, 4), (44, 3), (40, 30), (6, 28)): p.rect((x, y, x, y), WHT)


def double_rainbow(p):
    for k, c in enumerate((RED, ORG, YEL, GRN, BLU, PUR)):             # the bright bow
        p.d.arc((4 + k, 8 + k, 44 - k, 48 - k), 180, 360, fill=rgb(c), width=1)
    for k, c in enumerate((PUR, BLU, GRN, YEL, ORG, RED)):             # the faint second bow, colours reversed
        p.d.arc((-4 + k, 1 + k, 52 - k, 55 - k), 180, 360, fill=rgb(c), width=1)
    for (x, y, r) in ((6, 28, 5), (42, 28, 5)): p.ell((x - r, y - r, x + r, y + r), WHT)


def half_moon(p):
    p.ell((14, 4, 34, 24), MOON)
    p.rect((14, 4, 23, 24), NIGHT)                                     # its dark half
    for (x, y, r) in ((28, 9, 2), (30, 17, 2), (26, 20, 1)): p.ell((x - r, y - r, x + r, y + r), '#cdbf86')  # craters
    for (x, y) in ((4, 4), (8, 14), (42, 6), (44, 16), (18, 2), (38, 2), (2, 22)): p.rect((x, y, x, y), WHT)  # stars
    p.ell((-6, 22, 22, 40), GRASS); p.ell((18, 24, 54, 42), WET)        # the dark hills
    p.rect((34, 21, 42, 28), '#7a4e2d'); p.poly([(33, 21), (38, 17), (43, 21)], RED)  # a cottage
    p.rect((36, 23, 37, 24), YEL); p.rect((39, 23, 40, 24), YEL)       # its lit windows
    for x in (6, 12): p.poly([(x - 3, 28), (x, 20), (x + 3, 28)], '#082f24')  # pine trees
    p.ell((40, 8, 46, 11), GRY)                                        # a thin cloud


def storm_front(p):
    p.rect((0, 0, 47, 12), INK)                                        # the dark wall of cloud
    for x in range(0, 48, 8): p.ell((x - 2, 8, x + 8, 17), INK)
    p.rect((26, 13, 47, 30), '#8090a8')                                # rain falling under it
    for x in range(27, 47, 3): p.line([(x, 14), (x - 2, 30)], BLU)
    p.poly([(18, 14), (21, 14), (19, 19), (22, 19), (16, 26), (17, 20), (15, 20)], YEL)  # lightning


ORDER += ['sunbeams', 'thundercloud', 'contrail', 'night-sky', 'sun-halo', 'moonrise', 'mackerel-sky', 'rain-shower',
          'lantern', 'double-rainbow', 'half-moon', 'storm-front']
NAMES.update({n: ' '.join(w.capitalize() for w in n.split('-')) for n in ORDER[12:]})
NAMES['lantern'] = 'Sky Lantern'
SKY.update({'sunbeams': DAY, 'thundercloud': STORM, 'contrail': DAY, 'night-sky': NIGHT, 'sun-halo': DAY,
            'moonrise': NIGHT, 'mackerel-sky': DAY, 'rain-shower': STORM, 'lantern': NIGHT, 'double-rainbow': DAY,
            'half-moon': NIGHT, 'storm-front': STORM})
DRAW.update({n: globals()[n.replace('-', '_')] for n in ORDER[12:]})


if __name__ == '__main__':
    out = sys.argv[1]
    os.makedirs(out, exist_ok=True)
    worst = []
    for name in ORDER:
        p = Pic(SKY[name])
        DRAW[name](p)
        cols = list({c[:3] for c in p.im.get_flattened_data()})
        d, a, b = min((sum((x - y) ** 2 for x, y in zip(a, b)) ** 0.5, a, b) for a, b in itertools.combinations(cols, 2))
        if d < MIN_DISTANCE: worst.append(f'{name}: #%02x%02x%02x and #%02x%02x%02x are {d:.0f} apart' % (a + b))
        p.im.save(os.path.join(out, f'sky-{name}.png'))
        print(f'sky-{name}: {NAMES[name]}, {len(cols)} colours, nearest pair {d:.0f}')
    if worst: sys.exit('colours too close: ' + '; '.join(worst))

"""Draws the Sky theme's levels (LevelSources/sky), one pixel per cube.

Twelve things in the sky, each on a 48 x 36 board of a day, stormy or night sky over the ground: cloud, raindrop,
snowflake, crescent moon, lightning, kite, birds, umbrella in the rain, tornado, weather vane, constellation and
aurora, from the plainest to the busiest. None of them is a level of Space, Planets, Aircraft or Nature (its rainbow and
sunset). Drawn from simple shapes only (no outside artwork).

Colours too close together merge into one when a picture is made into a level, so the script stops if any two colours
of a picture are nearer than MIN_DISTANCE (RGB).

    python3 Tools/level-art/draw_sky.py LevelSources/sky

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

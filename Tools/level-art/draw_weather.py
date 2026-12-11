"""Draws the Weather theme's levels (LevelSources/weather), one pixel per cube.

Twelve kinds of weather, each on a 48 x 36 board of its own sky over its own ground: sunny day, partly cloudy,
thermometer, windsock, rain boots, hail, icicles, fog, hurricane, blizzard, heat wave and weather map, from the plainest
to the busiest. None of them is a level of Sky (its cloud, raindrop, snowflake, lightning, umbrella, tornado and weather
vane), Nature (rainbow, sunset), Planets (the Sun) or New Year (the snowman). Drawn from simple shapes only (no outside
artwork).

Twelve more were added later (Overcast, Drizzle, Frost, Rainbow After Rain, Sleet, Thunderstorm, Rain Gauge, Weather
Balloon, Dust Storm, Windy Day, Weather Station and Barometer), placed among the first ones by difficulty, so that the
theme is 24.

Colours too close together merge into one when a picture is made into a level, so the script stops if any two colours
of a picture are nearer than MIN_DISTANCE (RGB).

    python3 Tools/level-art/draw_weather.py LevelSources/weather

The pictures are drawn 48 x 36; those whose top row and bottom row are each one colour were then made 48 x 48
by Tools/level-art/pad_to_48x48.py (six rows more above and below): run it again after drawing them.

Needs Pillow.
"""
import itertools, math, os, sys
from PIL import Image, ImageDraw

W, H = 48, 36
MIN_DISTANCE = 40
DAY, GREY, STORM, WINTER, HOT = '#7cc6f2', '#a7b1c2', '#55617a', '#c3d0e6', '#ffc46b'
GRASS, DULL, DARK, SNOW, SAND = '#5aa64a', '#4d7a4a', '#2f4a36', '#f7f9fc', '#c98d4f'
GROUND = {DAY: GRASS, GREY: DULL, STORM: DARK, WINTER: SNOW, HOT: SAND}
WHT, INK, YEL, ORG, RED, BLU, CLOUD = '#ffffff', '#1d2333', '#ffd23f', '#ff8c2b', '#e63946', '#2f6fd1', '#5d6677'
ORDER = ['sunny-day', 'partly-cloudy', 'thermometer', 'windsock', 'rain-boots', 'hail', 'icicles', 'fog', 'hurricane',
         'blizzard', 'heat-wave', 'weather-map']
NAMES = {'sunny-day': 'Sunny Day', 'partly-cloudy': 'Partly Cloudy', 'thermometer': 'Thermometer',
         'windsock': 'Windsock', 'rain-boots': 'Rain Boots', 'hail': 'Hail', 'icicles': 'Icicles', 'fog': 'Fog',
         'hurricane': 'Hurricane', 'blizzard': 'Blizzard', 'heat-wave': 'Heat Wave', 'weather-map': 'Weather Map'}
SKY = {'sunny-day': DAY, 'partly-cloudy': DAY, 'thermometer': DAY, 'windsock': DAY, 'rain-boots': GREY, 'hail': GREY,
       'icicles': WINTER, 'fog': GREY, 'hurricane': STORM, 'blizzard': WINTER, 'heat-wave': HOT, 'weather-map': DAY}


def rgb(h): return tuple(int(h[i:i + 2], 16) for i in (1, 3, 5)) + (255,)


class Pic:
    def __init__(self, sky, ground=31):
        self.sky = sky
        self.im = Image.new('RGBA', (W, H), rgb(sky))
        self.d = ImageDraw.Draw(self.im)
        self.rect((0, ground, W - 1, H - 1), GROUND[sky])
    def ell(self, box, c): self.d.ellipse(box, fill=rgb(c))
    def rect(self, box, c): self.d.rectangle(box, fill=rgb(c))
    def poly(self, pts, c): self.d.polygon(pts, fill=rgb(c))
    def line(self, pts, c, w=1): self.d.line(pts, fill=rgb(c), width=w)
    def dot(self, x, y, c): self.d.point((x, y), fill=rgb(c))
    def puff(self, x, y, w, c=WHT):
        """A cloud w wide, its bottom at y."""
        self.ell((x, y - w // 3, x + w // 2, y), c); self.ell((x + w // 2, y - w // 3, x + w, y), c)
        self.ell((x + w // 5, y - w // 2, x + 4 * w // 5, y - w // 8), c); self.rect((x + w // 6, y - w // 6, x + 5 * w // 6, y), c)


def sun(p, cx, cy, r, c=YEL, rays=ORG, n=12, gap=2, length=4):
    for k in range(n):
        a = 2 * math.pi * k / n
        p.line([(cx + (r + gap) * math.cos(a), cy + (r + gap) * math.sin(a)),
                (cx + (r + gap + length) * math.cos(a), cy + (r + gap + length) * math.sin(a))], rays, 2)
    p.ell((cx - r, cy - r, cx + r, cy + r), c)


def sunny_day(p):
    sun(p, 24, 15, 9)
    p.rect((16, 11, 22, 15), INK); p.rect((26, 11, 32, 15), INK); p.rect((22, 12, 26, 12), INK)  # sunglasses
    p.d.arc((19, 13, 29, 21), 30, 150, fill=rgb(INK), width=1)           # a smile


def partly_cloudy(p):
    sun(p, 15, 12, 8)
    p.puff(14, 26, 30)                                                   # the cloud in front of the sun
    p.ell((18, 20, 30, 26), '#d4dde8')                                   # its shaded bottom
    p.rect((20, 24, 40, 26), '#d4dde8')


def thermometer(p):
    sun(p, 40, 7, 4, n=8, gap=1, length=2)
    p.d.rounded_rectangle((19, 2, 29, 26), radius=5, fill=rgb(WHT))     # the glass
    p.ell((16, 20, 32, 34), WHT)                                         # its bulb
    p.ell((19, 23, 29, 31), RED); p.rect((22, 8, 26, 25), RED)           # the hot red liquid, high up
    for y in range(5, 24, 3): p.line([(30, y), (33 if y % 2 else 32, y)], INK)  # the scale


def windsock(p):
    p.rect((8, 4, 9, 31), INK)                                           # the pole
    p.ell((6, 2, 11, 6), RED)                                            # the ball on top
    for k, c in enumerate((RED, WHT, RED, WHT, RED)):                    # the sock, striped, blown flat
        x0 = 10 + k * 7; top = 5 + k; bot = 15 - k
        p.poly([(x0, top), (x0 + 7, top + 1), (x0 + 7, bot - 1), (x0, bot)], c)
    for (x, y, l) in ((14, 20, 10), (24, 24, 14), (30, 18, 12), (6, 26, 8)): p.line([(x, y), (x + l, y)], WHT)  # wind
    for (x, y) in ((40, 22), (44, 26), (36, 27)): p.ell((x, y, x + 2, y + 1), GRASS)  # blowing leaves


def rain_boots(p):
    p.puff(4, 9, 40, CLOUD)                                              # the rain cloud
    for (x, y) in ((6, 12), (14, 16), (22, 11), (30, 15), (38, 12), (44, 17), (10, 22), (40, 23)):
        p.line([(x, y), (x - 1, y + 3)], '#e3ecf7')                      # rain
    p.ell((4, 27, 44, 35), '#4a7fc1')                                    # the puddle
    for x0 in (11, 25):                                                  # two yellow rain boots
        p.rect((x0, 15, x0 + 7, 31), YEL)
        p.rect((x0, 27, x0 + 12, 31), YEL)
        p.rect((x0, 15, x0 + 7, 16), ORG)                                # the rim
        p.rect((x0, 31, x0 + 12, 32), INK)                               # the sole
    for (x, y) in ((8, 26), (40, 25)): p.line([(x, y), (x - 2, y - 2)], '#e3ecf7'); p.line([(x + 2, y), (x + 4, y - 2)], '#e3ecf7')  # splashes


def hail(p):
    p.puff(2, 12, 44, CLOUD)                                             # the hail cloud
    for (x, y, r) in ((8, 16, 1), (16, 21, 2), (25, 15, 1), (33, 19, 2), (42, 15, 1), (12, 26, 1), (38, 26, 1), (22, 24, 1)):
        p.ell((x - r, y - r, x + r, y + r), WHT)                         # falling hailstones
    for x in range(2, 46, 5): p.ell((x, 31, x + 2, 33), WHT)            # hailstones on the grass
    p.rect((28, 27, 36, 31), RED); p.poly([(27, 27), (32, 23), (37, 27)], '#8a5a2b')  # a little shed


def icicles(p):
    p.rect((6, 14, 42, 31), '#d98a5f')                                   # the house wall
    p.poly([(2, 15), (24, 3), (46, 15)], '#7a4e3a')                      # the roof
    p.poly([(2, 15), (24, 3), (46, 15), (42, 15), (24, 6), (6, 15)], SNOW)  # snow along it
    p.rect((2, 14, 46, 15), SNOW)
    for k, x in enumerate(range(5, 46, 3)): p.poly([(x, 16), (x + 2, 16), (x + 1, 19 + (k * 7) % 5)], '#7fd0f0')  # icicles
    p.rect((20, 22, 27, 31), INK); p.rect((10, 20, 16, 25), YEL); p.rect((32, 20, 38, 25), YEL)  # door and lit windows


def fog(p):
    for (x, h) in ((6, 14), (14, 18), (36, 16), (44, 12)):               # trees in the fog
        p.poly([(x, 31 - h), (x - 4, 31), (x + 4, 31)], '#3c4a44')
    p.rect((23, 8, 24, 31), INK); p.rect((20, 6, 27, 8), INK)            # a street lamp
    p.ell((19, 8, 28, 14), YEL); p.rect((21, 9, 26, 10), INK)
    for (y, x0, x1) in ((12, 0, 18), (18, 26, 47), (23, 0, 30), (27, 14, 47), (6, 30, 47)):
        p.d.rounded_rectangle((x0, y, x1, y + 2), radius=1, fill=rgb('#dfe3ea'))  # drifting bands of fog


def hurricane(p):
    cx, cy = 34, 10                                                      # the spiral of cloud
    pts = [(cx + (0.6 + t * 0.9) * math.cos(t), cy + (0.6 + t * 0.6) * math.sin(t)) for t in [i / 5 for i in range(0, 60)]]
    p.line(pts, '#c9d1de', 2)
    for (x, y) in ((4, 4), (12, 10), (20, 3), (6, 18), (16, 22), (44, 22), (28, 20), (40, 26)):
        p.line([(x, y), (x + 3, y + 3)], '#8fb3e0')                      # rain blown sideways
    p.line([(10, 31), (13, 22), (18, 15)], '#8a5a2b', 2)                 # a palm tree bent by the wind
    for (dx, dy) in ((9, 0), (8, 4), (6, -3), (2, 6)): p.line([(18, 15), (18 + dx, 15 + dy)], GRASS, 2)
    p.ell((32, 26, 35, 28), GRASS); p.ell((38, 20, 41, 22), GRASS)       # leaves flying off


def blizzard(p):
    p.rect((14, 18, 34, 31), '#b5533c')                                  # a cabin, half snowed in
    p.poly([(10, 19), (24, 9), (38, 19)], '#6b3a2a'); p.poly([(10, 19), (24, 9), (38, 19), (24, 12)], SNOW)
    p.rect((21, 22, 27, 27), YEL); p.line([(24, 22), (24, 27)], INK); p.line([(21, 24), (27, 24)], INK)  # its lit window
    p.ell((8, 27, 26, 36), SNOW); p.ell((26, 26, 46, 36), SNOW)          # snowdrifts
    p.poly([(42, 6), (36, 22), (48, 22)], '#2f5d45')                     # a pine
    for k in range(26):                                                  # snow blown across
        x, y = (k * 17) % 46 + 1, (k * 11) % 26 + 1
        p.line([(x, y), (x + 2, y + 1)], SNOW)


def heat_wave(p):
    sun(p, 24, 9, 7, '#ff5a1f', '#ff8c2b', n=16)
    p.poly([(20, 31), (28, 31), (40, 36), (8, 36)], '#4a4a52')           # the road into the distance
    p.rect((23, 32, 25, 32), YEL); p.rect((23, 34, 25, 35), YEL)
    for (y, x0) in ((19, 4), (22, 26), (25, 8), (19, 32)):               # shimmering heat
        p.line([(x0 + i, y + (1 if i % 4 < 2 else 0)) for i in range(12)], WHT)
    p.rect((40, 20, 42, 31), '#3f8f4a'); p.rect((37, 23, 39, 26), '#3f8f4a'); p.rect((43, 22, 45, 25), '#3f8f4a')  # a cactus
    p.rect((37, 26, 40, 27), '#3f8f4a'); p.rect((42, 25, 45, 26), '#3f8f4a')


def weather_map(p):
    p.rect((3, 2, 44, 29), INK)                                          # the screen
    p.rect((5, 4, 42, 27), '#2f6fd1')                                    # the sea
    p.poly([(8, 8), (20, 5), (30, 9), (38, 8), (40, 18), (32, 24), (20, 25), (12, 20), (7, 14)], '#8fd16a')  # the land
    sun(p, 14, 10, 2, n=8, gap=1, length=1)                              # sun in the west
    p.puff(24, 14, 10); p.puff(30, 21, 10, '#c9d1de')                     # clouds
    for x in (32, 35, 38): p.line([(x, 22), (x - 1, 25)], '#a9e1ff')     # rain in the east
    p.poly([(17, 19), (20, 19), (18, 22), (21, 22), (16, 26), (17, 23), (15, 23)], YEL)  # a storm in the south
    p.rect((20, 29, 27, 31), INK)                                        # its stand


DRAW = {n: globals()[n.replace('-', '_')] for n in ORDER}


# The weather added later.
DROP, RAINBOW = '#e3ecf7', ('#e63946', '#ff8c2b', '#ffd23f', '#5aa64a', '#2f6fd1', '#7b4fc9')


def overcast(p):
    p.puff(-4, 12, 30, '#d4dde8'); p.puff(20, 10, 32, '#d4dde8')         # a sky full of grey cloud
    p.puff(4, 20, 26, CLOUD); p.puff(24, 22, 26, CLOUD)
    p.rect((0, 24, 47, 30), GREY)                                        # the dull light below
    for x in (8, 38): p.rect((x, 24, x + 1, 31), INK); p.ell((x - 4, 18, x + 5, 27), '#3c4a44')  # two trees


def drizzle(p):
    p.puff(4, 10, 40, CLOUD)                                             # a low grey cloud
    p.rect((2, 20, 14, 31), '#d98a5f'); p.poly([(0, 20), (8, 14), (16, 20)], '#7a4e3a')  # a house
    p.rect((5, 23, 8, 26), YEL); p.rect((10, 25, 12, 31), INK)
    for k in range(18):                                                  # fine light rain
        x, y = 5 + (k * 7) % 38, 12 + (k * 5) % 14
        p.dot(x, y, DROP); p.dot(x, y + 1, DROP)
    p.rect((30, 22, 31, 31), INK); p.poly([(24, 23), (31, 17), (38, 23)], RED)  # an umbrella left open
    p.ell((18, 30, 28, 33), '#4a7fc1')                                   # a puddle
    p.rect((42, 18, 43, 31), INK); p.ell((38, 12, 47, 21), DULL)         # a tree


def thunderstorm(p):
    p.puff(-2, 13, 52, GREY)                                             # the storm cloud
    p.poly([(22, 13), (30, 13), (25, 21), (31, 21), (18, 33), (22, 23), (16, 23)], YEL)  # a lightning bolt
    for (x, y) in ((6, 16), (10, 22), (40, 16), (36, 24), (44, 21), (4, 27), (14, 15), (34, 15)): p.line([(x, y), (x - 1, y + 3)], DROP)  # rain
    for (x, h) in ((0, 8), (6, 12), (34, 10)): p.rect((x, 31 - h, x + 5, 31), INK)  # the town in the dark
    for (x, y) in ((2, 25), (8, 21), (8, 26), (36, 24), (36, 28)): p.rect((x, y, x + 1, y + 1), ORG)  # lit windows
    p.rect((40, 26, 46, 31), '#7a5a3a'); p.poly([(39, 26), (43, 22), (47, 26)], RED)  # a hut with a red roof
    p.line([(12, 31), (14, 24)], '#c98d4f', 2); p.line([(14, 24), (18, 22)], GRASS, 2)  # a tree bent in the wind


def rainbow_after_rain(p):
    for k, c in enumerate(RAINBOW):                                      # the rainbow
        p.d.arc((4 + 2 * k, 6 + 2 * k, 44 - 2 * k, 46 - 2 * k), 180, 360, fill=rgb(c), width=2)
    p.puff(0, 30, 14); p.puff(34, 30, 14)                                # clouds at its feet
    sun(p, 42, 4, 3, n=8, gap=1, length=1)


def frost(p):
    for (x, y) in ((8, 8), (24, 4), (38, 12), (16, 20), (32, 24)):        # frost crystals on a window
        for a in range(0, 180, 60):
            dx, dy = round(6 * math.cos(math.radians(a))), round(6 * math.sin(math.radians(a)))
            p.line([(x - dx, y - dy), (x + dx, y + dy)], '#7fd0f0')
    p.rect((0, 0, 47, 1), '#7a4e3a'); p.rect((0, 0, 1, 31), '#7a4e3a'); p.rect((46, 0, 47, 31), '#7a4e3a')  # the frame
    p.rect((23, 0, 24, 31), '#7a4e3a')


def sleet(p):
    p.puff(2, 12, 44, CLOUD)                                             # the cloud
    for k in range(10):                                                  # rain and snow together
        x, y = 4 + (k * 9) % 40, 15 + (k * 7) % 13
        if k % 2: p.line([(x, y), (x - 1, y + 3)], BLU)
        else: p.ell((x - 1, y - 1, x + 1, y + 1), WHT)
    p.ell((6, 30, 22, 34), '#7fd0f0'); p.ell((28, 29, 42, 33), WHT)      # a slushy puddle and a patch of snow


def dust_storm(p):
    p.rect((0, 6, 47, 30), '#a86a32')                                    # the wall of dust
    p.ell((-6, 2, 20, 16), '#a86a32'); p.ell((16, 0, 40, 14), '#a86a32'); p.ell((34, 3, 54, 15), '#a86a32')
    for (y, x0, x1) in ((12, 2, 20), (18, 18, 40), (24, 4, 28)): p.line([(x0, y), (x1, y)], '#e8c090', 2)  # streaks of sand
    p.rect((38, 22, 40, 31), '#3f8f4a'); p.rect((35, 24, 37, 27), '#3f8f4a')  # a cactus
    p.ell((6, 26, 12, 31), '#7a4e3a')                                    # a tumbleweed


def windy_day(p):
    p.line([(10, 31), (12, 18)], '#8a5a2b', 2)                           # a tree leaning in the wind
    p.ell((10, 8, 26, 20), GRASS); p.ell((6, 10, 16, 18), '#2f6b3a')
    for (x, y, l) in ((24, 8, 16), (28, 14, 14), (2, 4, 12), (30, 22, 12)): p.line([(x, y), (x + l, y)], WHT)  # gusts
    p.poly([(38, 2), (42, 0), (44, 4), (40, 7)], RED)                    # a kite flying away
    p.line([(40, 7), (30, 26)], INK)
    for (x, y) in ((30, 10), (20, 24), (44, 18)): p.ell((x, y, x + 2, y + 1), YEL)  # flying leaves


def rain_gauge(p):
    p.rect((22, 20, 25, 31), '#8a5a2b')                                  # the post
    p.rect((17, 2, 30, 22), WHT)                                         # the glass tube
    p.rect((19, 12, 28, 20), BLU)                                        # rain collected inside
    for y in range(4, 21, 3): p.line([(17, y), (20, y)], INK)            # the scale
    p.poly([(14, 0), (33, 0), (30, 3), (17, 3)], RED)                    # the funnel
    for (x, y) in ((8, 4), (40, 6), (6, 14), (38, 16)): p.line([(x, y), (x - 1, y + 3)], BLU)  # rain


def barometer(p):
    p.ell((8, 2, 40, 34), '#8a5a2b')                                     # the wooden case
    p.ell((12, 6, 36, 30), WHT)                                          # the dial
    for k in range(9):                                                   # its marks
        a = math.radians(150 + k * 30)
        p.line([(24 + 9 * math.cos(a), 18 + 9 * math.sin(a)), (24 + 11 * math.cos(a), 18 + 11 * math.sin(a))], INK)
    p.d.arc((14, 8, 34, 28), 150, 210, fill=rgb(BLU), width=2)           # rain on one side, fair on the other
    p.d.arc((14, 8, 34, 28), 330, 30, fill=rgb(YEL), width=2)
    p.line([(24, 18), (31, 12)], RED, 2); p.ell((22, 16, 26, 20), INK)   # the needle


def balloon(p):
    for k, c in enumerate((GRASS, '#c9b458', DULL, '#c98d4f')):           # fields far below
        p.rect((k * 12, 28, k * 12 + 11, 31), c)
    p.ell((14, 0, 34, 20), WHT)                                          # the big white balloon
    p.poly([(21, 19), (27, 19), (24, 22)], WHT)
    p.line([(24, 22), (24, 28)], INK)                                    # the string
    p.rect((21, 25, 27, 29), ORG)                                        # the box of instruments
    p.rect((23, 26, 25, 27), INK)
    p.puff(0, 24, 14); p.puff(36, 20, 12)                                # clouds below
    sun(p, 42, 5, 3, n=8, gap=1, length=1)
    p.ell((4, 4, 9, 9), RED); p.line([(6, 9), (6, 12)], INK)             # a small red balloon far off
    for (x, y) in ((34, 10), (38, 12)): p.line([(x - 1, y - 1), (x, y), (x + 1, y - 1)], INK)  # birds


def station(p):
    p.rect((6, 16, 18, 28), WHT); p.poly([(4, 16), (12, 10), (20, 16)], WHT)  # the white box on legs
    for y in (19, 22, 25): p.line([(7, y), (17, y)], GREY)               # its slats
    p.rect((7, 28, 8, 31), INK); p.rect((16, 28, 17, 31), INK)
    p.rect((32, 4, 33, 31), INK)                                         # a mast
    for (x, y) in ((26, 6), (38, 6)): p.line([(33, 6), (x + 1, y)], INK); p.ell((x - 1, y - 1, x + 2, y + 2), RED)  # wind cups
    p.poly([(34, 12), (44, 14), (34, 16)], ORG)                          # a little windsock
    p.rect((26, 22, 31, 25), BLU); p.line([(28, 25), (32, 25)], INK)     # a solar panel
    p.puff(20, 8, 12)


SKY.update({'overcast': GREY, 'drizzle': GREY, 'thunderstorm': STORM, 'rainbow-after-rain': DAY, 'frost': WINTER,
            'sleet': GREY, 'dust-storm': HOT, 'windy-day': DAY, 'rain-gauge': GREY, 'barometer': DAY,
            'balloon': DAY, 'station': DAY})
ORDER += ['overcast', 'drizzle', 'frost', 'rainbow-after-rain', 'windy-day', 'sleet', 'thunderstorm', 'rain-gauge',
          'dust-storm', 'balloon', 'barometer', 'station']
NAMES.update({n: ' '.join(w.capitalize() for w in n.split('-')) for n in ORDER[12:]})
NAMES.update({'balloon': 'Weather Balloon', 'station': 'Weather Station'})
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
        p.im.save(os.path.join(out, f'weather-{name}.png'))
        print(f'weather-{name}: {NAMES[name]}, {len(cols)} colours, nearest pair {d:.0f}')
    if worst: sys.exit('colours too close: ' + '; '.join(worst))

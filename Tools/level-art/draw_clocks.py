"""Draws the Clocks theme's levels (LevelSources/clocks), one pixel per cube.

Twelve clocks and ways of telling the time, each on a 48 x 36 board, indoors on a warm wall over a wooden floor or
outdoors under the sky over grass: wall clock, hourglass, alarm clock, wristwatch, stopwatch, digital clock, pocket
watch, sundial, cuckoo clock, grandfather clock, clock tower and clock shop, from the plainest to the busiest. Drawn
from simple shapes only (no outside artwork).

Colours too close together merge into one when a picture is made into a level, so the script stops if any two colours
of a picture are nearer than MIN_DISTANCE (RGB).

    python3 Tools/level-art/draw_clocks.py LevelSources/clocks

Needs Pillow.
"""
import itertools, math, os, sys
from PIL import Image, ImageDraw

W, H = 48, 36
MIN_DISTANCE = 40
WALL, FLOOR, SKY, GRASS = '#f2e3c6', '#9c6b3e', '#9fd4f5', '#5aa64a'
GROUND = {WALL: FLOOR, SKY: GRASS}
FACE, INK, RED, GOLD, BRASS, WOOD, DWOOD, GREY, BLU, GRN = ('#ffffff', '#1d2333', '#e63946', '#f2b134', '#b8862b',
                                                           '#7a4a26', '#4a2c17', '#8d96a8', '#2f6fd1', '#2e9e4f')
ORDER = ['wall-clock', 'hourglass', 'alarm-clock', 'wristwatch', 'stopwatch', 'digital-clock', 'pocket-watch', 'sundial',
         'cuckoo-clock', 'grandfather-clock', 'clock-tower', 'clock-shop']
NAMES = {'wall-clock': 'Wall Clock', 'hourglass': 'Hourglass', 'alarm-clock': 'Alarm Clock', 'wristwatch': 'Wristwatch',
         'stopwatch': 'Stopwatch', 'digital-clock': 'Digital Clock', 'pocket-watch': 'Pocket Watch', 'sundial': 'Sundial',
         'cuckoo-clock': 'Cuckoo Clock', 'grandfather-clock': 'Grandfather Clock', 'clock-tower': 'Clock Tower',
         'clock-shop': 'Clock Shop'}
OUTDOORS = {'sundial', 'clock-tower'}


def rgb(h): return tuple(int(h[i:i + 2], 16) for i in (1, 3, 5)) + (255,)


class Pic:
    def __init__(self, back, ground=31):
        self.im = Image.new('RGBA', (W, H), rgb(back))
        self.d = ImageDraw.Draw(self.im)
        self.rect((0, ground, W - 1, H - 1), GROUND[back])
    def ell(self, box, c): self.d.ellipse(box, fill=rgb(c))
    def rect(self, box, c): self.d.rectangle(box, fill=rgb(c))
    def poly(self, pts, c): self.d.polygon(pts, fill=rgb(c))
    def line(self, pts, c, w=1): self.d.line(pts, fill=rgb(c), width=w)
    def dot(self, x, y, c): self.d.point((x, y), fill=rgb(c))
    def dial(self, cx, cy, r, hour, minute, rim=INK, face=FACE, hand=INK, ticks=True, rim_w=2):
        """A round clock face showing hour:minute."""
        self.ell((cx - r, cy - r, cx + r, cy + r), rim)
        self.ell((cx - r + rim_w, cy - r + rim_w, cx + r - rim_w, cy + r - rim_w), face)
        if ticks and r >= 6:
            for k in range(0, 12, 3):
                a = math.radians(k * 30)
                x, y = cx + (r - rim_w - 1) * math.sin(a), cy - (r - rim_w - 1) * math.cos(a)
                self.dot(round(x), round(y), hand)
        am = math.radians(minute * 6); ah = math.radians((hour % 12) * 30 + minute / 2)
        self.line([(cx, cy), (cx + (r - rim_w - 1) * math.sin(am), cy - (r - rim_w - 1) * math.cos(am))], hand)
        self.line([(cx, cy), (cx + (r - rim_w) * 0.55 * math.sin(ah), cy - (r - rim_w) * 0.55 * math.cos(ah))], hand, 2 if r >= 8 else 1)


def wall_clock(p):
    p.dial(24, 15, 13, 3, 0, rim=RED, rim_w=3)                           # a big red wall clock at three o'clock


def hourglass(p):
    p.rect((14, 2, 34, 5), WOOD); p.rect((14, 27, 34, 30), WOOD)         # top and bottom
    p.rect((15, 5, 16, 27), WOOD); p.rect((32, 5, 33, 27), WOOD)         # posts
    p.poly([(18, 6), (30, 6), (25, 16), (23, 16)], '#d7ecf5')            # the glass, top half
    p.poly([(23, 16), (25, 16), (30, 26), (18, 26)], '#d7ecf5')          # bottom half
    p.poly([(21, 10), (27, 10), (25, 15), (23, 15)], GOLD)               # sand left on top
    p.poly([(19, 26), (29, 26), (26, 21), (22, 21)], GOLD)               # sand fallen below
    p.line([(24, 15), (24, 21)], GOLD)                                   # the falling stream


def alarm_clock(p):
    p.ell((9, 1, 19, 10), GOLD); p.ell((29, 1, 39, 10), GOLD)            # the bells
    p.rect((23, 1, 25, 4), INK)                                          # the hammer
    p.line([(12, 30), (15, 25)], INK, 2); p.line([(36, 30), (33, 25)], INK, 2)  # legs
    p.dial(24, 17, 12, 7, 0, rim=BLU, rim_w=3)                           # seven o'clock: time to get up
    for (x, y) in ((4, 12), (44, 12), (3, 18), (45, 18)): p.line([(x, y), (x + (2 if x < 24 else -2), y - 2)], INK)  # ringing


def wristwatch(p):
    p.rect((18, 0, 30, 8), WOOD); p.rect((18, 28, 30, 35), WOOD)         # the leather strap
    for y in (2, 5): p.rect((23, y, 25, y), DWOOD)                       # its holes
    p.d.rounded_rectangle((15, 7, 33, 29), radius=5, fill=rgb(GREY))     # the case
    p.dial(24, 18, 8, 10, 10, rim=GREY, rim_w=1)                         # ten past ten
    p.rect((33, 16, 35, 19), GREY)                                       # the crown


def stopwatch(p):
    p.rect((22, 2, 26, 5), GREY); p.rect((20, 1, 28, 2), RED)            # the button
    p.line([(33, 7), (36, 4)], GREY, 2)                                  # the side button
    p.dial(24, 19, 13, 0, 0, rim=GREY, ticks=False)
    for k in range(12):                                                  # the seconds marks
        a = math.radians(k * 30)
        p.line([(24 + 8 * math.sin(a), 19 - 8 * math.cos(a)), (24 + 10 * math.sin(a), 19 - 10 * math.cos(a))], INK)
    p.line([(24, 19), (31, 13)], RED)                                    # the red second hand
    p.ell((22, 17, 26, 21), RED)


def digital_clock(p):
    p.d.rounded_rectangle((3, 7, 44, 29), radius=3, fill=rgb(INK))       # the case
    p.rect((6, 10, 41, 26), '#3a4152')                                   # the dark screen
    segs = {'1': 'bc', '2': 'abged', '3': 'abgcd', '0': 'abcdef', '7': 'abc', '4': 'fgbc'}
    def digit(x, ch):                                                    # a seven-segment digit 6 wide, 12 high
        s = segs[ch]; c = '#ff5a3c'
        if 'a' in s: p.rect((x + 1, 11, x + 5, 12), c)
        if 'g' in s: p.rect((x + 1, 17, x + 5, 18), c)
        if 'd' in s: p.rect((x + 1, 23, x + 5, 24), c)
        if 'f' in s: p.rect((x, 12, x + 1, 17), c)
        if 'b' in s: p.rect((x + 5, 12, x + 6, 17), c)
        if 'e' in s: p.rect((x, 18, x + 1, 23), c)
        if 'c' in s: p.rect((x + 5, 18, x + 6, 23), c)
    for x, ch in ((8, '0'), (16, '7'), (27, '3'), (35, '0')): digit(x, ch)  # 07:30
    p.rect((24, 14, 25, 15), '#ff5a3c'); p.rect((24, 20, 25, 21), '#ff5a3c')
    p.rect((8, 29, 12, 31), INK); p.rect((35, 29, 39, 31), INK)          # feet


def pocket_watch(p):
    p.line([(4, 2), (10, 6), (16, 4), (22, 8), (24, 9)], GOLD, 2)        # the chain
    p.ell((22, 8, 26, 12), GOLD)                                         # the ring
    p.rect((23, 11, 25, 13), BRASS)
    p.dial(24, 23, 11, 4, 20, rim=GOLD, rim_w=2)
    p.ell((26, 26, 29, 29), BRASS)                                       # the small seconds dial
    p.d.arc((14, 13, 34, 33), 200, 250, fill=rgb(BRASS))                 # a gleam on the case


def sundial(p):
    p.ell((36, 1, 46, 11), GOLD)                                         # the sun
    p.rect((20, 20, 28, 31), '#a39b8c')                                  # the stone pillar
    p.rect((18, 29, 30, 31), '#7d7668')
    p.ell((8, 13, 40, 25), '#a39b8c')                                    # the dial plate
    p.ell((10, 14, 38, 23), '#d8cfa8')
    for k in range(-4, 5, 2):                                            # the hour lines
        a = math.radians(k * 18)
        p.line([(24, 19), (24 + 12 * math.sin(a), 19 - 4 * math.cos(a))], WOOD)
    p.poly([(24, 19), (24, 10), (30, 19)], INK)                          # the pointer
    p.poly([(24, 19), (14, 22), (15, 23)], '#5c574d')                    # its shadow, telling the time


def cuckoo_clock(p):
    p.poly([(9, 10), (24, 0), (39, 10)], DWOOD)                          # the roof
    p.rect((12, 9, 36, 28), WOOD)                                        # the house
    for x in (14, 18, 22, 26, 30, 34): p.poly([(x - 2, 10), (x, 13), (x + 2, 10)], GRN)  # carved leaves
    p.rect((21, 3, 27, 8), INK); p.ell((22, 4, 26, 8), '#e0a96d')        # the little door, the cuckoo out
    p.poly([(26, 6), (29, 6), (26, 7)], ORANGE)
    p.dial(24, 19, 7, 12, 0, rim=GOLD, rim_w=1)                          # noon
    p.line([(19, 28), (19, 33)], GOLD); p.line([(29, 28), (29, 31)], GOLD)  # the chains
    p.poly([(17, 33), (21, 33), (19, 35)], GOLD); p.poly([(27, 31), (31, 31), (29, 34)], GOLD)  # pine-cone weights


def grandfather_clock(p):
    p.poly([(14, 4), (24, 0), (34, 4)], DWOOD)                           # the crown on top
    p.rect((14, 4, 34, 16), WOOD)                                        # the hood
    p.dial(24, 10, 6, 9, 45, rim=GOLD, rim_w=1)
    p.rect((16, 16, 32, 30), WOOD)                                       # the long case
    p.rect((19, 17, 29, 28), '#d7ecf5')                                  # its glass door
    p.line([(24, 17), (21, 25)], GOLD); p.ell((19, 24, 23, 28), GOLD)    # the swinging pendulum
    p.rect((13, 29, 35, 31), DWOOD)                                      # the base
    p.rect((4, 14, 9, 25), '#c08a5a'); p.rect((38, 18, 44, 22), '#c08a5a')  # pictures on the wall


def clock_tower(p):
    for (x, w, h) in ((2, 8, 10), (38, 9, 12)): p.rect((x, 31 - h, x + w, 31), '#d7a77a')  # houses beside it
    for (x, w, h) in ((2, 8, 10), (38, 9, 12)): p.poly([(x - 1, 31 - h), (x + w // 2, 31 - h - 4), (x + w + 1, 31 - h)], RED)
    p.rect((17, 10, 31, 31), '#c9c2b4')                                  # the tower
    p.poly([(15, 10), (24, 0), (33, 10)], BLU)                           # its spire
    p.dial(24, 16, 5, 2, 0, rim=GOLD, rim_w=1, ticks=False)
    p.rect((22, 25, 26, 31), INK)                                        # the door
    for y in (12, 21): p.rect((18, y, 19, y + 2), INK); p.rect((29, y, 30, y + 2), INK)  # windows
    p.ell((6, 3, 14, 8), FACE)                                           # a cloud


def clock_shop(p):
    p.rect((0, 26, W - 1, 30), DWOOD)                                    # the counter
    p.rect((0, 25, W - 1, 26), WOOD)
    p.dial(9, 8, 6, 3, 0, rim=RED, rim_w=1)                              # clocks all over the wall
    p.dial(24, 7, 6, 6, 0, rim=BLU, rim_w=1)
    p.dial(39, 9, 7, 9, 0, rim=GRN, rim_w=1)
    p.dial(16, 19, 5, 12, 0, rim=GOLD, rim_w=1, ticks=False)
    p.dial(32, 19, 5, 1, 30, rim=GREY, rim_w=1, ticks=False)
    p.rect((3, 16, 9, 24), WOOD); p.dial(6, 19, 2, 4, 0, rim=GOLD, rim_w=1, ticks=False)  # a little mantel clock
    p.ell((40, 18, 46, 24), GOLD); p.ell((41, 19, 45, 23), FACE)         # a hanging pocket watch
    p.line([(43, 14), (43, 18)], GOLD)
    p.poly([(20, 25), (24, 21), (28, 25)], '#d7ecf5'); p.line([(24, 22), (24, 25)], GOLD)  # an hourglass on the counter


ORANGE = '#ff8c2b'
DRAW = {n: globals()[n.replace('-', '_')] for n in ORDER}

if __name__ == '__main__':
    out = sys.argv[1]
    os.makedirs(out, exist_ok=True)
    worst = []
    for name in ORDER:
        p = Pic(SKY if name in OUTDOORS else WALL)
        DRAW[name](p)
        cols = list({c[:3] for c in p.im.get_flattened_data()})
        d, a, b = min((sum((x - y) ** 2 for x, y in zip(a, b)) ** 0.5, a, b) for a, b in itertools.combinations(cols, 2))
        if d < MIN_DISTANCE: worst.append(f'{name}: #%02x%02x%02x and #%02x%02x%02x are {d:.0f} apart' % (a + b))
        p.im.save(os.path.join(out, f'clock-{name}.png'))
        print(f'clock-{name}: {NAMES[name]}, {len(cols)} colours, nearest pair {d:.0f}')
    if worst: sys.exit('colours too close: ' + '; '.join(worst))

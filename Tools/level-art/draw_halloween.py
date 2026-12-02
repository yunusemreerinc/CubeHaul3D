"""Draws the Halloween theme's levels (LevelSources/halloween), one pixel per cube.

Twelve Halloween sights, each on a 48 x 36 board of a purple night over dark ground: candy, ghost, bat, witch hat,
jack-o'-lantern, spider web, candle, cauldron, black cat, broomstick, owl and haunted house, from the plainest to the
busiest. Drawn from simple shapes only (no outside artwork). The colours are kept well apart so that none of them
merges into another when the picture is made into a level.

    python3 Tools/level-art/draw_halloween.py LevelSources/halloween

Needs Pillow.
"""
import math, os, sys
from PIL import Image, ImageDraw

W, H = 48, 36
SKY, GROUND, STAR = '#3b2a5c', '#1f3a33', '#b9a6e0'
ORG, DORG, GRN, PUR, WHT, INK, YEL, MOON, BRN, RED, GRY = ('#ff8c1a', '#b8520a', '#5cc45c', '#9b4fd6', '#ffffff',
                                                          '#121018', '#ffd23f', '#f2e6b0', '#8a5a2b', '#e63946',
                                                          '#8f8aa3')
ORDER = ['candy', 'ghost', 'bat', 'witch-hat', 'jack-o-lantern', 'spider-web', 'candle', 'cauldron', 'black-cat',
         'broomstick', 'owl', 'haunted-house']
NAMES = {'candy': 'Candy', 'ghost': 'Ghost', 'bat': 'Bat', 'witch-hat': 'Witch Hat', 'jack-o-lantern': "Jack-o'-Lantern",
         'spider-web': 'Spider Web', 'candle': 'Candle', 'cauldron': 'Cauldron', 'black-cat': 'Black Cat',
         'broomstick': 'Broomstick', 'owl': 'Owl', 'haunted-house': 'Haunted House'}
STARS = ((3, 3), (44, 4), (8, 14), (40, 15), (20, 2), (30, 9))


def rgb(h): return tuple(int(h[i:i + 2], 16) for i in (1, 3, 5)) + (255,)


class Pic:
    def __init__(self, ground=31, stars=STARS):
        self.im = Image.new('RGBA', (W, H), rgb(SKY))
        self.d = ImageDraw.Draw(self.im)
        for (x, y) in stars: self.im.putpixel((x, y), rgb(STAR))
        self.ell((-8, ground - 2, 22, ground + 6), GROUND); self.ell((18, ground - 1, 56, ground + 7), GROUND)
        self.rect((0, ground + 2, W - 1, H - 1), GROUND)                 # a dark hill
    def ell(self, box, c): self.d.ellipse(box, fill=rgb(c))
    def rect(self, box, c): self.d.rectangle(box, fill=rgb(c))
    def poly(self, pts, c): self.d.polygon(pts, fill=rgb(c))
    def line(self, pts, c, w=1): self.d.line(pts, fill=rgb(c), width=w)


def candy(p):
    p.ell((16, 10, 32, 24), ORG)                                         # the sweet
    p.poly([(16, 17), (6, 10), (6, 24)], PUR); p.poly([(32, 17), (42, 10), (42, 24)], PUR)  # the twisted wrapper ends
    for x in (20, 24, 28): p.line([(x, 11), (x - 2, 23)], WHT)           # stripes
    p.ell((18, 12, 21, 15), YEL)


def ghost(p):
    p.ell((12, 3, 36, 26), WHT)                                          # the head
    p.rect((12, 14, 36, 27), WHT)                                        # the sheet
    for x in (12, 20, 28): p.poly([(x, 27), (x + 4, 31), (x + 8, 27)], WHT)  # the wavy hem
    p.ell((18, 11, 22, 16), INK); p.ell((26, 11, 30, 16), INK)           # eyes
    p.ell((22, 18, 26, 23), INK)                                         # mouth


def bat(p):
    p.ell((30, 3, 42, 15), MOON)                                         # the moon behind
    p.ell((20, 13, 28, 22), INK)                                         # body
    p.poly([(20, 16), (4, 8), (8, 14), (6, 20), (12, 18), (14, 22), (20, 20)], INK)  # wings
    p.poly([(28, 16), (44, 8), (40, 14), (42, 20), (36, 18), (34, 22), (28, 20)], INK)
    p.poly([(21, 13), (22, 9), (24, 13)], INK); p.poly([(24, 13), (26, 9), (27, 13)], INK)  # ears
    p.rect((22, 16, 22, 16), YEL); p.rect((26, 16, 26, 16), YEL)         # eyes


def witch_hat(p):
    p.poly([(16, 26), (32, 26), (28, 10), (22, 2), (19, 4), (22, 8)], PUR)  # the bent cone
    p.ell((4, 24, 44, 31), PUR)                                          # the brim
    p.rect((16, 21, 32, 24), GRN)                                        # the band
    p.rect((22, 20, 26, 25), YEL); p.rect((23, 21, 25, 24), GRN)         # the buckle


def jack_o_lantern(p):
    for (x0, x1, c) in ((6, 22, DORG), (26, 42, DORG), (10, 38, ORG)):  # the ribs
        p.ell((x0, 8, x1, 31), c)
    p.rect((22, 3, 26, 9), GRN)                                          # stem
    p.poly([(14, 14), (20, 14), (17, 19)], YEL); p.poly([(28, 14), (34, 14), (31, 19)], YEL)  # glowing eyes
    p.poly([(22, 19), (26, 19), (24, 22)], YEL)                          # nose
    p.poly([(13, 23), (35, 23), (31, 28), (17, 28)], YEL)                # the grin
    for x in (19, 25): p.rect((x, 23, x + 2, 24), ORG)                   # teeth


def spider_web(p):
    cx, cy = 24, 14
    for k in range(8):                                                   # spokes
        a = k * math.pi / 4
        p.line([(cx, cy), (cx + 20 * math.cos(a), cy + 16 * math.sin(a))], GRY)
    for r in (4, 8, 12, 16):                                             # rings
        pts = [(cx + r * math.cos(k * math.pi / 4) * 1.25, cy + r * math.sin(k * math.pi / 4)) for k in range(9)]
        p.line(pts, GRY)
    p.line([(36, 0), (36, 18)], WHT)                                     # the spider's thread
    p.ell((33, 18, 39, 24), INK)                                         # the spider
    for dy in (19, 21, 23): p.line([(31, dy), (41, dy)], INK)            # its legs
    p.rect((35, 20, 35, 20), RED); p.rect((37, 20, 37, 20), RED)


def candle(p):
    p.rect((18, 12, 30, 30), MOON)                                       # the candle
    p.poly([(18, 12), (30, 12), (30, 16), (27, 14), (24, 17), (21, 14), (18, 16)], WHT)  # dripping wax
    p.rect((14, 29, 34, 31), BRN); p.ell((32, 27, 38, 31), BRN)          # the holder and handle
    p.line([(24, 12), (24, 9)], INK)                                     # wick
    p.ell((21, 1, 27, 10), YEL); p.ell((23, 4, 25, 9), ORG)              # the flame


def cauldron(p):
    for x in (14, 20, 26, 32): p.poly([(x, 31), (x + 3, 24), (x + 6, 31)], ORG)  # the fire
    p.ell((8, 10, 40, 30), INK)                                          # the pot
    p.rect((6, 10, 42, 13), GRY)                                         # its rim
    p.ell((10, 8, 38, 14), GRN)                                          # the bubbling brew
    for (x, y, r) in ((16, 4, 2), (24, 2, 3), (32, 5, 2), (20, 0, 1)): p.ell((x - r, y - r, x + r, y + r), GRN)  # bubbles


def black_cat(p):
    p.ell((32, 2, 44, 14), MOON)                                         # the moon
    p.ell((10, 14, 30, 31), INK)                                         # body
    p.ell((14, 4, 26, 16), INK)                                          # head
    p.poly([(14, 8), (15, 1), (19, 6)], INK); p.poly([(26, 8), (25, 1), (21, 6)], INK)  # ears
    p.ell((16, 8, 19, 11), GRN); p.ell((21, 8, 24, 11), GRN)             # eyes
    p.rect((17, 9, 17, 10), INK); p.rect((22, 9, 22, 10), INK)           # pupils
    p.d.arc((26, 10, 40, 30), 270, 90, fill=rgb(INK), width=3)           # the curling tail


def broomstick(p):
    p.ell((4, 3, 18, 17), MOON)                                          # the moon
    p.line([(10, 26), (40, 8)], BRN, 2)                                  # the handle
    p.poly([(6, 22), (14, 25), (10, 33), (2, 30)], YEL)                  # the bristles
    for x in (5, 8, 11): p.line([(x + 2, 24), (x, 31)], '#c9a227')
    p.rect((9, 24, 12, 26), RED)                                         # the binding
    p.poly([(26, 6), (32, 6), (30, 0)], PUR); p.rect((24, 6, 34, 7), PUR)  # a witch hat left on it
    for (x, y) in ((40, 20), (44, 24), (36, 28)): p.rect((x, y, x + 1, y + 1), YEL)  # sparkles


def owl(p):
    p.line([(0, 28), (47, 25)], '#4a3020', 3)                            # the branch
    p.ell((14, 6, 34, 30), '#7a5a3a')                                    # body
    p.ell((18, 16, 30, 29), '#b08a5a')                                   # breast
    p.poly([(14, 8), (18, 2), (20, 8)], '#7a5a3a'); p.poly([(34, 8), (30, 2), (28, 8)], '#7a5a3a')  # ear tufts
    p.ell((16, 8, 23, 15), WHT); p.ell((25, 8, 32, 15), WHT)            # eyes
    p.ell((18, 10, 21, 13), INK); p.ell((27, 10, 30, 13), INK)
    p.poly([(23, 14), (25, 14), (24, 17)], ORG)                          # beak
    for x in (20, 26): p.line([(x, 28), (x, 30)], ORG)                   # feet
    p.ell((38, 2, 46, 10), MOON)


def haunted_house(p):
    p.ell((36, 1, 46, 11), MOON)
    p.rect((10, 14, 36, 31), '#6b5a8a')                                  # the house
    p.poly([(6, 15), (23, 3), (40, 15)], INK)                            # roof
    p.rect((30, 5, 33, 12), INK)                                         # chimney
    p.rect((20, 22, 26, 31), INK); p.ell((24, 26, 25, 27), YEL)          # door and knob
    for (x, y) in ((13, 17), (29, 17), (13, 24), (29, 24)): p.rect((x, y, x + 4, y + 3), YEL)  # lit windows
    p.ell((20, 8, 26, 13), YEL); p.line([(23, 8), (23, 13)], INK); p.line([(20, 10), (26, 10)], INK)  # attic window
    for (x, y) in ((4, 6), (42, 16), (8, 20)):                           # bats round it
        p.poly([(x, y), (x - 3, y - 2), (x - 1, y + 1)], INK); p.poly([(x, y), (x + 3, y - 2), (x + 1, y + 1)], INK)
    p.line([(42, 31), (42, 22)], INK); p.line([(42, 25), (45, 22)], INK); p.line([(42, 27), (39, 24)], INK)  # a bare tree


DRAW = {n: globals()[n.replace('-', '_')] for n in ORDER}

if __name__ == '__main__':
    out = sys.argv[1]
    os.makedirs(out, exist_ok=True)
    for name in ORDER:
        p = Pic()
        DRAW[name](p)
        p.im.save(os.path.join(out, f'halloween-{name}.png'))
        print(f'halloween-{name}: {NAMES[name]}, {len(set(p.im.get_flattened_data()))} colours')

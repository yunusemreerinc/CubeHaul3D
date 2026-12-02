"""Draws the Instruments theme's levels (LevelSources/instruments), one pixel per cube.

Twelve musical instruments, each on a 48 x 36 board of a lavender wall over a wooden stage: triangle, maracas,
tambourine, drum, trumpet, xylophone, guitar, violin, saxophone, harp, accordion and piano, from the plainest to the
busiest. Drawn from simple shapes only (no outside artwork).

    python3 Tools/level-art/draw_instruments.py LevelSources/instruments

Needs Pillow.
"""
import os, sys
from PIL import Image, ImageDraw

W, H = 48, 36
WALL, STAGE, STAGE_DK = '#efe6ff', '#c8935a', '#9c6b3a'
RED, YEL, BLU, ORG, GRN, WHT, INK, GRY, BRN, GOLD, PUR = ('#e63946', '#ffd23f', '#3a86ff', '#ff8c2b', '#2a9d8f', '#ffffff',
                                                         '#2b2d3a', '#b8c0d0', '#7a4a2a', '#e0a800', '#8e5bd6')
ORDER = ['triangle', 'maracas', 'tambourine', 'drum', 'trumpet', 'xylophone', 'guitar', 'violin', 'saxophone', 'harp',
         'accordion', 'piano']
NAMES = {n: n.capitalize() for n in ORDER}
NAMES['triangle'] = 'Music Triangle'  # the shape Triangle is a Geometry level; every level's name is its own


def rgb(h): return tuple(int(h[i:i + 2], 16) for i in (1, 3, 5)) + (255,)


class Pic:
    def __init__(self, stage=31):
        self.im = Image.new('RGBA', (W, H), rgb(WALL))
        self.d = ImageDraw.Draw(self.im)
        self.rect((0, stage, W - 1, H - 1), STAGE)
        for x in range(0, W, 8): self.rect((x, stage + 1, x, H - 1), STAGE_DK)  # floorboards
    def ell(self, box, c): self.d.ellipse(box, fill=rgb(c))
    def rect(self, box, c): self.d.rectangle(box, fill=rgb(c))
    def poly(self, pts, c): self.d.polygon(pts, fill=rgb(c))
    def line(self, pts, c, w=1): self.d.line(pts, fill=rgb(c), width=w)
    def note(self, x, y, c=PUR):
        """A little eighth note, its head at (x, y)."""
        self.ell((x, y, x + 2, y + 2), c); self.line([(x + 2, y + 1), (x + 2, y - 5)], c); self.line([(x + 2, y - 5), (x + 4, y - 3)], c)


def triangle(p):
    p.d.polygon([(24, 3), (40, 29), (8, 29)], outline=rgb(GRY), width=3)  # the triangle
    p.rect((22, 0, 26, 1), RED); p.line([(24, 1), (24, 3)], RED)          # the hanging cord
    p.line([(40, 10), (30, 20)], GRY, 2)                                 # the beater


def maracas(p):
    for (x, c, d) in ((14, RED, YEL), (32, ORG, GRN)):
        p.ell((x - 8, 3, x + 8, 19), c)                                  # the heads
        p.rect((x - 8, 10, x + 8, 11), d)                                # a painted band
        p.rect((x - 2, 19, x + 2, 30), BRN)                              # handles
    p.note(23, 10)


def tambourine(p):
    p.ell((6, 4, 42, 30), BRN)                                           # the frame
    p.ell((9, 7, 39, 27), '#f7e7c4')                                     # the skin
    for (x, y) in ((6, 15), (42, 15), (24, 3), (24, 29), (11, 7), (37, 7), (11, 25), (37, 25)):
        p.ell((x - 2, y - 2, x + 2, y + 2), GOLD)                        # jingles
    p.ell((20, 13, 28, 19), RED)                                         # a painted star-ish spot


def drum(p):
    p.rect((8, 10, 40, 27), RED)                                         # the shell
    p.ell((8, 5, 40, 15), WHT); p.ell((8, 22, 40, 32), RED)              # top skin and bottom rim
    for x in range(10, 40, 6): p.line([(x, 12), (x + 3, 27)], GOLD)      # lacing
    p.line([(12, 4), (22, 0)], BRN, 2); p.line([(36, 4), (28, 0)], BRN, 2)  # drumsticks
    p.ell((21, 0, 24, 2), WHT); p.ell((26, 0, 29, 2), WHT)


def trumpet(p):
    p.rect((4, 15, 30, 17), GOLD)                                        # the lead pipe
    p.poly([(30, 13), (44, 6), (44, 26), (30, 19)], GOLD)                # the bell
    p.ell((40, 6, 46, 26), YEL)
    p.d.rounded_rectangle((10, 18, 30, 23), radius=2, outline=rgb(GOLD), width=2)  # the tubing loop
    for x in (17, 21, 25): p.rect((x, 10, x + 2, 15), GRY); p.rect((x - 1, 9, x + 3, 9), WHT)  # valves
    p.rect((2, 14, 4, 18), GRY)                                          # mouthpiece
    p.note(8, 6)


def xylophone(p):
    for k in range(8):                                                   # the bars, shorter to the right
        x = 4 + k * 5
        h = 22 - k * 2
        c = (RED, ORG, YEL, GRN, '#2ec4b6', BLU, PUR, '#ff6fb5')[k]
        p.rect((x, 8 + (22 - h) // 2, x + 3, 8 + (22 - h) // 2 + h), c)
    p.rect((2, 12, 45, 12), BRN); p.rect((2, 26, 45, 26), BRN)           # the frame rails
    p.line([(30, 0), (22, 10)], BRN); p.ell((20, 9, 24, 13), WHT)        # mallets
    p.line([(40, 0), (34, 8)], BRN); p.ell((32, 7, 36, 11), WHT)


def guitar(p):
    p.ell((6, 14, 26, 32), ORG); p.ell((10, 6, 24, 20), ORG)             # the body
    p.ell((13, 16, 19, 22), INK)                                         # sound hole
    p.rect((12, 25, 20, 27), BRN)                                        # bridge
    p.line([(17, 19), (42, 2)], BRN, 3)                                  # the neck
    p.poly([(40, 0), (46, 0), (46, 4), (42, 5)], BRN)                    # the head
    for k in range(3): p.line([(16 + k, 26), (42 + k // 2, 3)], WHT)     # strings


def violin(p):
    p.ell((14, 14, 34, 31), BRN); p.ell((16, 4, 32, 18), BRN)            # the body
    p.rect((14, 15, 15, 17), WALL); p.rect((33, 15, 34, 17), WALL)       # the waist
    p.rect((23, 0, 25, 24), INK)                                         # fingerboard
    for x in (19, 29): p.line([(x, 18), (x + (1 if x < 24 else -1), 24)], INK)  # f-holes
    p.rect((20, 25, 28, 26), YEL)                                        # bridge
    p.line([(4, 30), (44, 6)], GRY); p.line([(4, 31), (44, 7)], BRN)     # the bow
    p.note(38, 22)


def saxophone(p):
    p.d.arc((14, 12, 34, 34), 0, 180, fill=rgb(GOLD), width=5)          # the U bend
    p.line([(16, 23), (18, 4)], GOLD, 5)                                 # the body going up
    p.poly([(30, 22), (40, 6), (46, 10), (34, 24)], GOLD)                # the bell going up
    p.ell((38, 4, 47, 11), YEL)
    p.line([(18, 4), (24, 0)], GOLD, 2); p.rect((24, 0, 27, 1), INK)     # neck and mouthpiece
    for y in range(8, 24, 4): p.ell((15, y, 19, y + 3), WHT)            # keys
    p.note(4, 12); p.note(8, 22)


def harp(p):
    def board_y(x): return 30 - (x - 10) * 24 // 28                    # the soundboard, from the base up to the right
    for x in range(14, 37, 3):                                           # strings, from the neck down to the soundboard
        p.line([(x, 6 + (x - 10) // 14), (x, board_y(x))], RED if x in (20, 32) else WHT)
    p.line([(10, 30), (38, 6)], BRN, 3)                                  # the soundboard
    p.line([(10, 31), (10, 3)], GOLD, 3)                                 # the pillar
    p.line([(10, 4), (24, 6), (38, 5)], GOLD, 2)                         # the neck
    p.ell((36, 2, 42, 8), GOLD)                                          # the scroll
    p.rect((5, 29, 17, 31), BRN)                                         # the base


def accordion(p):
    p.rect((4, 8, 12, 28), RED)                                          # left box
    p.rect((36, 8, 44, 28), RED)                                         # right box
    for x in range(12, 36, 3):                                           # the bellows
        p.rect((x, 9, x + 1, 27), WHT if (x // 3) % 2 else PUR)
    for y in range(10, 27, 2): p.rect((38, y, 42, y), WHT)              # piano keys
    for (x, y) in ((6, 12), (9, 15), (6, 18), (9, 21), (6, 24)): p.ell((x, y, x + 2, y + 2), GOLD)  # buttons
    p.line([(4, 8), (44, 8)], INK); p.line([(4, 28), (44, 28)], INK)    # straps
    p.note(22, 4)


def piano(p):
    p.rect((4, 4, 44, 20), '#5a3a22')                                    # the upright case, dark wood
    p.rect((6, 6, 42, 9), BRN)                                           # the music desk
    p.rect((8, 12, 40, 18), '#b07a45')                                   # a lighter front panel
    for x in (16, 24, 32): p.rect((x, 12, x, 18), '#5a3a22')             # its carving
    p.rect((14, 6, 20, 9), WHT); p.rect((28, 6, 34, 9), WHT)             # sheet music
    p.rect((4, 20, 44, 24), WHT)                                         # the keys
    for x in range(6, 44, 3): p.line([(x, 20), (x, 24)], GRY)
    for i, x in enumerate(range(8, 43, 3)):                              # black keys, in twos and threes
        if i % 7 not in (2, 6): p.rect((x, 20, x, 22), INK)
    p.rect((6, 24, 8, 30), '#5a3a22'); p.rect((40, 24, 42, 30), '#5a3a22')  # legs
    p.rect((14, 27, 34, 29), BRN)                                        # the stool
    p.rect((16, 29, 17, 30), BRN); p.rect((31, 29, 32, 30), BRN)
    p.ell((22, 28, 25, 30), GOLD)                                        # a pedal


DRAW = {n: globals()[n] for n in ORDER}

if __name__ == '__main__':
    out = sys.argv[1]
    os.makedirs(out, exist_ok=True)
    for name in ORDER:
        p = Pic()
        DRAW[name](p)
        p.im.save(os.path.join(out, f'music-{name}.png'))
        print(f'music-{name}: {NAMES[name]}, {len(set(p.im.get_flattened_data()))} colours')

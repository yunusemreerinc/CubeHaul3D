"""Draws the Instruments theme's levels (LevelSources/instruments), one pixel per cube.

Twelve musical instruments, each on a 48 x 36 board of a lavender wall over a wooden stage: triangle, maracas,
tambourine, drum, trumpet, xylophone, guitar, violin, saxophone, harp, accordion and piano, from the plainest to the
busiest. Drawn from simple shapes only (no outside artwork).

Twelve more were added later (Harmonica, French Horn, Cymbals, Clarinet, Tuba, Ukulele, Oboe, Cello, Double Bass, Bongo
Drums, Bagpipes and Pipe Organ), placed among the first ones by difficulty, so that the theme is 24.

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


# The instruments added later.
SILVER, BLACK = '#8f99ab', '#1a1a22'


def harmonica(p):
    p.rect((6, 13, 41, 22), SILVER); p.rect((6, 13, 41, 14), GRY); p.rect((6, 21, 41, 22), GRY)  # the metal covers
    for x in range(8, 40, 3): p.rect((x, 16, x + 1, 19), INK)          # the holes
    p.note(10, 6); p.note(32, 4)


def cymbals(p):
    p.rect((23, 12, 24, 31), INK); p.line([(23, 31), (15, 31)], INK); p.line([(24, 31), (32, 31)], INK)  # the stand
    p.ell((8, 6, 39, 14), GOLD); p.ell((21, 7, 26, 11), YEL)           # the top cymbal
    p.ell((8, 15, 39, 22), GOLD); p.ell((21, 16, 26, 20), YEL)         # the lower one
    p.line([(36, 2), (30, 8)], BRN, 2)                                 # a stick


def ukulele(p):
    p.ell((8, 14, 22, 28), ORG); p.ell((16, 12, 28, 24), ORG)          # the small body
    p.ell((14, 17, 19, 22), INK)                                       # sound hole
    p.line([(26, 16), (42, 4)], BRN, 3)                                # the neck
    p.rect((41, 1, 45, 5), BRN)                                        # the head
    p.line([(12, 25), (18, 23)], BRN, 2)                               # the bridge
    for k in range(2): p.line([(16 + k, 20 + k), (42 + k, 3 + k)], GRY)  # strings


def clarinet(p):
    p.line([(37, 15), (37, 30)], GRY); p.line([(33, 31), (37, 27), (41, 31)], GRY)  # a music stand
    p.rect((29, 3, 45, 15), WHT)                                       # the sheet music on it
    for y in (5, 7, 9, 11, 13): p.line([(30, y), (44, y)], INK)
    for (x, y) in ((32, 8), (35, 6), (38, 10), (42, 7)): p.rect((x, y, x + 1, y + 1), RED)
    p.line([(9, 26), (21, 4)], BLACK, 4)                               # the long black body, leaning
    p.poly([(6, 25), (13, 27), (12, 31), (4, 30)], BLACK)              # the bell
    p.line([(21, 4), (23, 0)], GRY, 2)                                 # the mouthpiece
    for k in range(5): p.rect((11 + k * 2, 21 - k * 4, 12 + k * 2, 21 - k * 4), SILVER)  # keys
    p.note(2, 8); p.note(24, 18)


def oboe(p):
    p.rect((22, 3, 25, 27), BRN)                                       # the wooden body
    p.poly([(22, 27), (25, 27), (27, 31), (20, 31)], BRN)
    p.rect((23, 0, 24, 3), ORG)                                        # the reed
    for y in range(7, 25, 3): p.rect((21, y, 26, y), SILVER)           # rings of keys
    for y in (9, 15, 21): p.rect((26, y, 27, y + 1), GRY)
    p.note(9, 12, RED); p.note(34, 18, RED)


def french_horn(p):
    p.d.ellipse((10, 6, 34, 30), outline=rgb(GOLD), width=4)           # the coiled tube
    p.d.ellipse((16, 12, 28, 24), outline=rgb(GOLD), width=2)
    p.poly([(30, 22), (44, 26), (44, 34), (36, 32)], GOLD)             # the wide bell
    p.ell((38, 26, 44, 34), BRN)                                       # inside it
    p.line([(14, 10), (6, 4)], GOLD, 2); p.rect((4, 2, 6, 4), SILVER)  # the mouthpiece
    for x in (19, 22, 25): p.rect((x, 4, x + 1, 7), SILVER)            # valves


def tuba(p):
    p.ell((12, 10, 34, 30), GOLD)                                      # the big body
    p.ell((17, 15, 29, 25), YEL)
    p.poly([(22, 10), (16, 0), (38, 0), (30, 10)], GOLD)               # the bell, upward
    p.ell((18, -2, 36, 3), BRN)
    p.rect((32, 14, 38, 16), GOLD); p.rect((38, 12, 40, 16), SILVER)   # the mouthpiece pipe
    for x in (20, 23, 26): p.rect((x, 6, x + 1, 10), SILVER)           # valves
    p.rect((14, 28, 32, 30), STAGE_DK)


def bongo_drums(p):
    for (x0, x1, top) in ((6, 22, 12), (24, 42, 10)):                  # two drums joined
        p.rect((x0, top + 2, x1, 30), RED)
        for x in range(x0 + 2, x1, 4): p.rect((x, top + 3, x, 29), YEL)  # stripes
        p.ell((x0, top, x1, top + 4), '#f4d9a8')                       # the skins
        p.rect((x0, top + 6, x1, top + 6), SILVER); p.rect((x0, 27, x1, 27), SILVER)  # rims
    p.rect((22, 18, 24, 22), BRN)                                      # the bar between them


def cello(p):
    p.rect((23, 28, 24, 31), INK)                                      # the endpin
    p.ell((13, 14, 34, 30), BRN); p.ell((15, 6, 32, 20), BRN)          # the body
    p.rect((13, 17, 15, 20), WALL); p.rect((32, 17, 34, 20), WALL)     # the waist
    p.rect((22, 0, 25, 12), INK)                                       # the neck
    p.rect((19, 11, 20, 18), INK); p.rect((27, 11, 28, 18), INK)       # f-holes
    p.rect((20, 22, 27, 23), ORG)                                      # the bridge
    p.line([(23, 1), (23, 27)], GRY); p.line([(24, 1), (24, 27)], GRY)  # strings
    p.line([(4, 26), (44, 16)], BRN, 1); p.line([(4, 27), (44, 17)], GRY)  # the bow


def double_bass(p):
    p.rect((26, 30, 27, 31), INK)
    p.ell((14, 15, 40, 31), ORG); p.ell((17, 5, 37, 21), ORG)          # the tall body
    p.rect((14, 18, 17, 21), WALL); p.rect((37, 18, 40, 21), WALL)
    p.rect((25, 0, 29, 10), INK); p.d.arc((26, -2, 32, 4), 270, 90, fill=rgb(INK))  # neck and scroll
    p.rect((21, 12, 22, 19), INK); p.rect((32, 12, 33, 19), INK)
    p.rect((22, 23, 32, 24), BRN)
    for x in (25, 26, 28, 29): p.line([(x, 1), (x, 28)], GRY)
    p.rect((4, 6, 8, 31), STAGE_DK); p.ell((2, 2, 10, 8), INK)         # a player's stool and cap


def bagpipes(p):
    p.ell((10, 12, 34, 30), RED)                                       # the bag
    for (x, y) in ((14, 16), (22, 18), (28, 22), (18, 24)): p.rect((x, y, x + 3, y), GRN)  # tartan lines
    for (x, y) in ((16, 13), (24, 15)): p.rect((x, y, x, y + 12), GRN)
    for (x0, top) in ((14, 0), (20, 2), (26, 4)): p.rect((x0, top, x0 + 1, 13), BLACK); p.rect((x0 - 1, top, x0 + 2, top + 1), SILVER)  # the drones
    p.line([(32, 16), (42, 8)], BLACK, 2)                              # the blowpipe
    p.rect((20, 30, 23, 31), BLACK); p.line([(21, 29), (21, 33)], BLACK, 2)  # the chanter
    p.note(38, 22)


def pipe_organ(p):
    p.rect((4, 20, 43, 31), BRN)                                       # the case
    for k, x in enumerate(range(6, 42, 4)):                            # the pipes, tall in the middle
        top = 2 + abs(k - 4) * 3
        p.rect((x, top, x + 2, 20), SILVER); p.rect((x, top, x + 2, top), GRY)
        p.rect((x + 1, 16, x + 1, 17), INK)                            # their mouths
    p.rect((10, 22, 37, 24), '#f4d9a8')                                # keys
    for x in range(11, 37, 3): p.rect((x, 22, x + 1, 22), INK)
    p.rect((14, 26, 33, 29), STAGE_DK)                                 # the bench
    p.rect((4, 19, 43, 19), GOLD)


ORDER += ['clarinet', 'oboe', 'french-horn', 'tuba', 'cello', 'ukulele', 'harmonica', 'bagpipes', 'cymbals',
          'bongo-drums', 'double-bass', 'pipe-organ']
NAMES.update({n: ' '.join(w.capitalize() for w in n.split('-')) for n in ORDER[12:]})
DRAW.update({n: globals()[n.replace('-', '_')] for n in ORDER[12:]})


if __name__ == '__main__':
    out = sys.argv[1]
    os.makedirs(out, exist_ok=True)
    for name in ORDER:
        p = Pic()
        DRAW[name](p)
        p.im.save(os.path.join(out, f'music-{name}.png'))
        print(f'music-{name}: {NAMES[name]}, {len(set(p.im.get_flattened_data()))} colours')

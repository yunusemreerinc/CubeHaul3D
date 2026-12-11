"""Draws the Buildings theme's levels (LevelSources/buildings), one pixel per cube.

Eleven kinds of building, each on a 48 x 36 board under the sky: igloo, tent, log cabin, lighthouse, windmill,
skyscraper, treehouse, castle, pagoda, suspension bridge and stadium, from the plainest to the busiest. None of
them is a level of Halloween (its haunted house), Clocks (the clock tower), Geometry (the pyramid) or Amusement Park
(the circus tent). Drawn from simple shapes only (no outside artwork).

Thirteen more were added later (Bungalow, Barn, Apartment Block, Clinic, Museum, Greenhouse, Library, Schoolhouse,
Thatched Cottage, Train Station, Fire Station, Workshop and Shopping Mall), placed among the first ones by difficulty,
so that the theme is 24.

Colours too close together merge into one when a picture is made into a level, so the script stops if any two colours
of a picture are nearer than MIN_DISTANCE (RGB).

    python3 Tools/level-art/draw_buildings.py LevelSources/buildings

The pictures are drawn 48 x 36; those whose top row and bottom row are each one colour were then made 48 x 48
by Tools/level-art/pad_to_48x48.py (six rows more above and below): run it again after drawing them.

Needs Pillow.
"""
import itertools, math, os, sys
from PIL import Image, ImageDraw

W, H = 48, 36
MIN_DISTANCE = 40
SKY, GRASS, SNOW, SEA, ROOF = '#9fd4f5', '#5aa64a', '#c9d9ee', '#2f6fd1', '#a8322a'
WHT, INK, YEL, ORG, RED, GREY, DGREY, BRN, DBRN, GRN = ('#ffffff', '#1d2333', '#ffd23f', '#ff8c2b', '#e63946', '#a3adbd',
                                                       '#5f6878', '#a0693a', '#5a3820', '#2e7d32')
ORDER = ['igloo', 'tent', 'log-cabin', 'lighthouse', 'windmill', 'skyscraper', 'treehouse', 'castle', 'pagoda',
         'suspension-bridge', 'stadium']
NAMES = {'igloo': 'Igloo', 'tent': 'Tent', 'log-cabin': 'Log Cabin', 'lighthouse': 'Lighthouse', 'windmill': 'Windmill',
         'skyscraper': 'Skyscraper', 'treehouse': 'Treehouse', 'castle': 'Castle', 'pagoda': 'Pagoda',
         'suspension-bridge': 'Suspension Bridge', 'stadium': 'Stadium'}
GROUND = {'igloo': SNOW, 'lighthouse': SEA, 'suspension-bridge': SEA}


def rgb(h): return tuple(int(h[i:i + 2], 16) for i in (1, 3, 5)) + (255,)


class Pic:
    def __init__(self, ground_colour, ground=31):
        self.im = Image.new('RGBA', (W, H), rgb(SKY))
        self.d = ImageDraw.Draw(self.im)
        self.rect((0, ground, W - 1, H - 1), ground_colour)
    def ell(self, box, c): self.d.ellipse(box, fill=rgb(c))
    def rect(self, box, c): self.d.rectangle(box, fill=rgb(c))
    def poly(self, pts, c): self.d.polygon(pts, fill=rgb(c))
    def line(self, pts, c, w=1): self.d.line(pts, fill=rgb(c), width=w)
    def dot(self, x, y, c): self.d.point((x, y), fill=rgb(c))


def igloo(p):
    p.d.chord((6, 10, 42, 52), 180, 360, fill=rgb(WHT))                  # the dome of snow blocks
    for y in (17, 23): p.line([(9 if y == 23 else 13, y), (39 if y == 23 else 35, y)], '#8fa6c8')  # rows of blocks
    for (x, y0, y1) in ((18, 12, 17), (30, 12, 17), (12, 17, 23), (24, 17, 23), (36, 17, 23), (18, 23, 30), (30, 23, 30)):
        p.line([(x, y0), (x, y1)], '#8fa6c8')
    p.d.chord((19, 22, 29, 40), 180, 360, fill=rgb(INK))                 # the door


def tent(p):
    p.poly([(6, 31), (22, 6), (38, 31)], ORG)                            # the tent
    p.poly([(22, 6), (38, 31), (42, 31), (26, 6)], '#c8641a')            # its shaded side
    p.poly([(18, 31), (22, 18), (26, 31)], INK)                          # the open door
    p.line([(22, 6), (22, 2)], DBRN)                                     # the pole
    p.line([(6, 31), (2, 34)], DBRN); p.line([(42, 31), (46, 34)], DBRN)  # guy ropes
    for (x, h) in ((4, 8), (44, 10)): p.poly([(x, 31 - h), (x - 3, 31), (x + 3, 31)], GRN)  # pines


def log_cabin(p):
    p.rect((8, 14, 40, 31), BRN)                                         # the walls of logs
    for y in range(15, 31, 3): p.line([(8, y), (40, y)], DBRN)
    p.poly([(4, 15), (24, 3), (44, 15)], ROOF)                      # the roof
    p.rect((32, 4, 35, 10), DGREY)                                       # the chimney
    p.rect((20, 21, 27, 31), DBRN)                                       # the door
    p.rect((11, 18, 16, 23), YEL); p.rect((32, 18, 37, 23), YEL)         # windows


def lighthouse(p):
    p.poly([(14, 31), (34, 31), (31, 26), (17, 26)], DGREY)              # the rocks
    p.poly([(18, 26), (30, 26), (28, 8), (20, 8)], WHT)                  # the tower
    for y in (12, 20): p.poly([(18 + (26 - y) * 0.11 - 0.5, y + 3), (30 - (26 - y) * 0.11 + 0.5, y + 3), (30 - (26 - y) * 0.11, y), (18 + (26 - y) * 0.11, y)], RED)  # stripes
    p.rect((19, 4, 29, 8), INK); p.rect((21, 5, 27, 7), YEL)             # the lamp room
    p.poly([(19, 4), (24, 0), (29, 4)], RED)
    p.poly([(29, 5), (47, 1), (47, 9)], '#fff2a8')                       # the beam


def windmill(p):
    p.poly([(16, 31), (19, 12), (29, 12), (32, 31)], '#e9d9b6')          # the tower
    p.d.chord((18, 6, 30, 18), 180, 360, fill=rgb(ROOF))            # its cap
    p.rect((22, 24, 26, 31), DBRN)                                       # the door
    cx, cy = 24, 11
    for a in (45, 135, 225, 315):                                        # four sails
        r = math.radians(a)
        ex, ey = cx + 15 * math.cos(r), cy - 15 * math.sin(r)
        p.line([(cx, cy), (ex, ey)], DBRN, 2)
        nx, ny = -math.sin(r) * 3, -math.cos(r) * 3
        p.poly([(cx + (ex - cx) * 0.3, cy + (ey - cy) * 0.3), (ex, ey), (ex + nx, ey + ny), (cx + (ex - cx) * 0.3 + nx, cy + (ey - cy) * 0.3 + ny)], WHT)
    p.ell((22, 9, 26, 13), INK)
    for x in range(2, 46, 5): p.line([(x, 33), (x + 2, 33)], RED)        # tulips


def skyscraper(p):
    p.rect((16, 3, 32, 31), '#5c7fa8')                                   # the tower of glass
    p.rect((20, 0, 28, 3), '#5c7fa8'); p.line([(24, 0), (24, -3)], DGREY)
    for y in range(5, 30, 3):
        for x in range(18, 31, 3): p.rect((x, y, x + 1, y + 1), '#e8f4ff')  # windows
    p.rect((4, 18, 13, 31), GREY); p.rect((35, 14, 44, 31), GREY)        # smaller buildings
    for y in range(20, 30, 3):
        for x in (6, 9): p.dot(x, y, YEL)
    for y in range(16, 30, 3):
        for x in (37, 40): p.dot(x, y, YEL)
    p.rect((22, 27, 26, 31), INK)                                        # the entrance


def treehouse(p):
    p.rect((20, 14, 26, 31), DBRN)                                       # the trunk
    p.ell((4, 0, 44, 18), GRN); p.ell((10, -4, 38, 10), '#7cc95a')       # the leaves
    p.rect((10, 12, 32, 22), BRN)                                        # the house
    p.poly([(8, 13), (21, 5), (34, 13)], RED)                            # its roof
    p.rect((14, 15, 18, 19), YEL); p.rect((24, 15, 28, 22), DBRN)        # window and door
    p.rect((9, 22, 33, 23), DBRN)                                       # the platform
    for y in range(24, 31, 2): p.line([(34, y), (38, y)], ORG)           # the rope ladder
    p.line([(34, 23), (34, 31)], ORG); p.line([(38, 23), (38, 31)], ORG)


def castle(p):
    p.rect((10, 12, 38, 31), GREY)                                       # the walls
    for x in range(10, 38, 4): p.rect((x, 10, x + 1, 12), GREY)          # battlements
    for x0 in (4, 36):                                                   # two towers
        p.rect((x0, 6, x0 + 8, 31), DGREY)
        p.poly([(x0 - 1, 6), (x0 + 4, 0), (x0 + 9, 6)], RED)
        p.rect((x0 + 3, 12, x0 + 5, 15), INK)
    p.d.chord((19, 18, 29, 38), 180, 360, fill=rgb(DBRN))                # the gate
    for x in (21, 24, 27): p.line([(x, 20), (x, 31)], INK)               # its portcullis
    p.line([(24, 12), (24, 4)], INK); p.poly([(24, 4), (30, 6), (24, 8)], YEL)  # a flag


def pagoda(p):
    for k in range(4):                                                   # four storeys, widening downwards
        w = 10 + k * 4; y = 5 + k * 6
        p.rect((24 - w + 4, y + 1, 24 + w - 4, y + 5), '#c0392b')        # the storey
        p.rect((24 - w + 7, y + 2, 24 + w - 7, y + 4), YEL)              # its windows
        p.poly([(24 - w - 2, y + 1), (24, y - 3), (24 + w + 2, y + 1), (24 + w, y + 2), (24 - w, y + 2)], '#2f4a3c')  # its curved roof
    p.rect((14, 29, 34, 31), '#c0392b')
    p.line([(24, 2), (24, -3)], YEL)                                     # the spire
    p.ell((40, 2, 46, 8), WHT)


def suspension_bridge(p):
    p.rect((0, 24, W - 1, 25), DGREY)                                    # the road deck
    p.rect((0, 26, W - 1, 31), SEA)
    for x in (12, 36):                                                   # two towers
        p.rect((x - 2, 2, x + 2, 31), RED); p.rect((x - 1, 8, x + 1, 11), SKY)
    for x0, x1 in ((-12, 12), (12, 36), (36, 60)):                       # the main cables, sagging
        pts = [(x, 3 + (16 * (1 - ((2 * (x - x0) / (x1 - x0)) - 1) ** 2)) * -1 + 19) for x in range(x0, x1 + 1, 2)]
        p.line(pts, RED)
    for x in range(2, 47, 3):                                            # the hangers
        x0 = 12 if 12 <= x <= 36 else (-12 if x < 12 else 36)
        x1 = x0 + 24
        y = 3 + (16 * (1 - ((2 * (x - x0) / (x1 - x0)) - 1) ** 2)) * -1 + 19
        p.line([(x, y), (x, 23)], '#e9a0a0')
    for x in (6, 30): p.rect((x, 22, x + 4, 23), YEL)                    # cars
    for y in (28, 32): p.line([(0, y), (47, y)], '#6fa8e8')              # ripples


def stadium(p):
    p.d.chord((2, 8, 46, 34), 0, 360, fill=rgb(DGREY))                   # the stands
    for y in (12, 16, 20):
        for x in range(6, 44, 2): p.dot(x, y, (RED, YEL, WHT, '#3f8fd1')[(x // 2 + y) % 4])  # the crowd
    p.ell((8, 14, 40, 31), GRASS)                                        # the pitch
    p.rect((10, 21, 38, 22), WHT); p.ell((20, 18, 28, 26), WHT); p.ell((21, 19, 27, 25), GRASS)  # its lines
    p.line([(24, 14), (24, 30)], WHT)
    for x in (4, 44): p.rect((x - 1, 0, x + 1, 12), GREY); p.rect((x - 3, 0, x + 3, 2), YEL)  # floodlights


DRAW = {n: globals()[n.replace('-', '_')] for n in ORDER}


# The buildings added later.
WALL, CREAM, STRAW, GLASS, BRICK, ROAD, STONE = '#f2e3c6', '#fff4d6', '#e3b95a', '#cdeeff', '#b5523b', '#3f4654', '#d7d0c0'


def windows(p, x0, y0, cols, rows, dx, dy, c=GLASS, w=2, h=2):
    for i in range(cols):
        for j in range(rows): p.rect((x0 + i * dx, y0 + j * dy, x0 + i * dx + w - 1, y0 + j * dy + h - 1), c)


def bungalow(p):
    p.rect((8, 18, 40, 31), CREAM)                                       # a low wide house
    p.poly([(4, 19), (14, 11), (34, 11), (44, 19)], ROOF)               # its low roof
    p.rect((21, 23, 26, 31), DBRN)                                       # the door
    windows(p, 11, 22, 2, 1, 5, 0, GLASS, 3, 3); windows(p, 30, 22, 2, 1, 5, 0, GLASS, 3, 3)


def barn(p):
    p.rect((8, 14, 40, 31), RED)                                         # the red barn
    p.poly([(6, 15), (14, 5), (34, 5), (42, 15)], DGREY)                 # the roof
    p.rect((18, 19, 30, 31), WHT); p.rect((19, 20, 29, 31), RED)         # the big doors
    p.line([(19, 20), (29, 31)], WHT); p.line([(29, 20), (19, 31)], WHT)
    p.rect((21, 9, 27, 13), WHT); p.rect((22, 10, 26, 12), DBRN)         # the hay loft
    p.ell((42, 22, 47, 31), YEL)                                         # a hay bale


def thatched_cottage(p):
    p.rect((10, 17, 38, 31), WHT)                                        # whitewashed walls
    p.ell((6, 5, 42, 23), STRAW)                                         # the thick straw roof
    p.rect((6, 14, 42, 19), STRAW)
    for x in range(10, 40, 5): p.line([(x, 8), (x - 2, 18)], '#b88a3a')  # straw lines
    p.rect((21, 22, 26, 31), DBRN)                                       # the door
    p.rect((13, 22, 17, 26), GLASS); p.rect((30, 22, 34, 26), GLASS)
    p.rect((32, 4, 35, 9), BRICK)                                        # the chimney
    for x in (4, 44): p.ell((x - 3, 26, x + 3, 31), GRN)                 # bushes with roses
    p.dot(3, 27, RED); p.dot(45, 28, RED)


def apartment_block(p):
    p.rect((10, 3, 38, 31), '#d9a066')                                   # the tall block
    p.rect((10, 3, 38, 4), DGREY)
    windows(p, 13, 6, 5, 6, 5, 4, GLASS, 3, 2)                          # rows of windows
    for j in range(6): p.rect((12, 8 + j * 4, 36, 8 + j * 4), DGREY)    # balconies
    p.rect((21, 28, 27, 31), INK)                                        # the entrance
    for x in (3, 44): p.rect((x, 24, x, 31), DBRN); p.ell((x - 3, 18, x + 3, 25), GRN)  # trees


def schoolhouse(p):
    p.rect((8, 14, 40, 31), RED)                                         # the red school
    p.poly([(6, 15), (24, 5), (42, 15)], DGREY)                          # its roof
    p.rect((21, 2, 27, 8), WHT); p.poly([(20, 3), (24, 0), (28, 3)], DGREY)  # the bell tower
    p.rect((23, 4, 25, 6), YEL)                                          # the bell
    p.rect((21, 22, 27, 31), WHT); p.rect((22, 23, 26, 31), DBRN)         # the door
    windows(p, 11, 18, 2, 2, 5, 6, GLASS, 3, 3); windows(p, 30, 18, 2, 2, 5, 6, GLASS, 3, 3)
    p.rect((2, 10, 2, 31), GREY); p.rect((3, 10, 7, 13), BLU_FLAG)       # a flag


def clinic(p):
    p.rect((6, 10, 42, 31), WHT)                                         # the white clinic
    p.rect((6, 10, 42, 12), '#4aa3df')                                   # a blue band
    p.rect((20, 2, 28, 10), WHT); p.rect((23, 3, 25, 9), RED); p.rect((21, 5, 27, 7), RED)  # the red cross sign
    p.rect((19, 22, 29, 31), GLASS); p.line([(24, 22), (24, 31)], DGREY)  # glass doors
    windows(p, 9, 15, 2, 2, 5, 6, GLASS, 3, 3); windows(p, 32, 15, 2, 2, 5, 6, GLASS, 3, 3)
    p.d.rounded_rectangle((34, 24, 47, 31), radius=1, fill=rgb(WHT)); p.rect((40, 25, 41, 28), RED)  # an ambulance
    p.ell((35, 29, 38, 32), INK); p.ell((43, 29, 46, 32), INK)


def library(p):
    p.rect((6, 12, 42, 31), STONE)                                       # the stone library
    p.poly([(4, 13), (24, 3), (44, 13)], '#8f8a7a')                      # the pediment
    for x in range(9, 41, 6): p.rect((x, 14, x + 2, 28), WHT)            # columns
    p.rect((4, 28, 44, 31), '#8f8a7a')                                   # steps
    p.rect((20, 18, 28, 28), DBRN)                                       # the door
    for k, c in enumerate((RED, BLU_FLAG, YEL, GRN)): p.rect((21 + k * 2, 19, 21 + k * 2, 23), c)  # books seen inside


def museum(p):
    p.rect((4, 12, 44, 31), WALL)                                        # the museum
    p.poly([(2, 13), (24, 2), (46, 13)], DGREY)                          # its roof
    for x in range(7, 43, 5): p.rect((x, 14, x + 1, 27), WHT)            # columns
    p.rect((2, 27, 46, 31), DGREY)                                       # steps
    p.rect((18, 6, 30, 10), WALL); p.rect((19, 7, 29, 9), DBRN)          # the name stone
    p.rect((20, 18, 28, 27), INK); p.ell((22, 19, 26, 23), STRAW)        # the door, a statue inside
    p.rect((2, 2, 8, 6), RED); p.line([(2, 6), (2, 12)], INK)            # a banner


def train_station(p):
    p.rect((0, 27, W - 1, 31), ROAD)                                     # the platform
    p.line([(0, 30), (47, 30)], INK)                                     # the rails
    p.rect((6, 10, 42, 27), BRICK)                                       # the station
    p.poly([(4, 11), (24, 2), (44, 11)], DGREY)                          # its roof
    p.ell((20, 4, 28, 10), WHT); p.line([(24, 7), (24, 5)], INK); p.line([(24, 7), (26, 7)], INK)  # the clock
    p.d.chord((10, 14, 18, 30), 180, 360, fill=rgb(GLASS)); p.d.chord((30, 14, 38, 30), 180, 360, fill=rgb(GLASS))  # arched windows
    p.rect((20, 16, 28, 27), DBRN)                                       # the doors
    p.rect((42, 20, 47, 27), GRN); p.rect((43, 21, 46, 23), GLASS)       # a train arriving


def fire_station(p):
    p.rect((4, 8, 44, 31), BRICK)                                        # the fire station
    p.rect((4, 6, 44, 8), DGREY)
    for x in (7, 26): p.rect((x, 16, x + 15, 31), '#c9ced8')             # two garage doors
    p.rect((8, 20, 21, 31), RED)                                         # a fire engine in one
    p.rect((9, 22, 13, 25), GLASS); p.ell((9, 28, 12, 31), INK); p.ell((17, 28, 20, 31), INK)
    for y in range(18, 31, 3): p.line([(27, y), (40, y)], GREY)          # the other door shut
    p.rect((20, 10, 28, 14), WHT); p.rect((22, 11, 26, 13), RED)         # the sign
    p.rect((42, 0, 46, 8), DGREY); p.rect((43, 1, 45, 3), YEL)           # the tower with its bell


def greenhouse(p):
    p.rect((6, 14, 42, 31), GLASS)                                       # the glass walls
    p.poly([(4, 15), (24, 4), (44, 15)], GLASS)                          # the glass roof
    for x in range(6, 43, 6): p.line([(x, 14), (x, 31)], WHT)            # the white frame
    p.line([(4, 15), (24, 4), (44, 15)], WHT); p.line([(24, 4), (24, 31)], WHT); p.line([(4, 15), (44, 15)], WHT)
    for (x, c) in ((9, RED), (15, YEL), (27, ORG), (33, RED), (39, YEL)): p.rect((x, 26, x + 2, 31), GRN); p.ell((x - 1, 22, x + 3, 26), c)  # plants inside
    p.rect((20, 22, 28, 31), '#7a4e2d')                                  # pots on a bench


def shopping_mall(p):
    p.rect((6, 10, 41, 30), '#f2d7a8')                                   # the mall
    p.rect((6, 10, 41, 13), '#8e5bd6')                                   # its purple band
    p.rect((16, 5, 31, 10), '#8e5bd6'); p.rect((18, 6, 29, 8), WHT)      # the sign on top
    windows(p, 8, 16, 4, 1, 9, 0, GLASS, 6, 5)                           # shop windows
    for (x, c) in ((8, RED), (17, YEL), (26, RED), (35, YEL)): p.rect((x, 14, x + 5, 15), c)  # awnings
    p.rect((20, 23, 27, 30), GLASS); p.line([(23, 23), (23, 30)], DGREY)  # sliding doors
    p.rect((2, 31, 7, 34), RED); p.rect((40, 31, 45, 34), YEL)           # cars parked in front
    p.rect((12, 32, 17, 35), ROAD)


def workshop(p):
    p.rect((6, 12, 42, 31), '#7d8fa8')                                   # the metal shed
    p.poly([(4, 13), (24, 4), (44, 13)], DGREY)
    for x in range(8, 42, 3): p.line([(x, 13), (x, 31)], DGREY)          # its ribs
    p.rect((16, 18, 32, 31), INK)                                        # the open door
    p.rect((18, 26, 30, 28), BRN); p.rect((19, 28, 20, 31), BRN); p.rect((28, 28, 29, 31), BRN)  # a workbench inside
    p.rect((20, 21, 22, 25), RED); p.rect((25, 20, 26, 25), GREY); p.ell((27, 22, 30, 25), YEL)  # tools on the wall
    p.ell((36, 4, 44, 9), WHT)                                           # a cloud
    p.rect((44, 24, 46, 31), BRN)                                        # a ladder against it
    for y in (25, 27, 29): p.line([(44, y), (46, y)], DBRN)


BLU_FLAG = '#2f6fd1'
ORDER += ['bungalow', 'barn', 'thatched-cottage', 'apartment-block', 'schoolhouse', 'clinic', 'library', 'museum',
          'greenhouse', 'train-station', 'fire-station', 'workshop', 'shopping-mall']
NAMES.update({n: ' '.join(w.capitalize() for w in n.split('-')) for n in ORDER[11:]})
DRAW.update({n: globals()[n.replace('-', '_')] for n in ORDER[11:]})


if __name__ == '__main__':
    out = sys.argv[1]
    os.makedirs(out, exist_ok=True)
    worst = []
    for name in ORDER:
        p = Pic(GROUND.get(name, GRASS))
        DRAW[name](p)
        cols = list({c[:3] for c in p.im.get_flattened_data()})
        d, a, b = min((sum((x - y) ** 2 for x, y in zip(a, b)) ** 0.5, a, b) for a, b in itertools.combinations(cols, 2))
        if d < MIN_DISTANCE: worst.append(f'{name}: #%02x%02x%02x and #%02x%02x%02x are {d:.0f} apart' % (a + b))
        p.im.save(os.path.join(out, f'building-{name}.png'))
        print(f'building-{name}: {NAMES[name]}, {len(cols)} colours, nearest pair {d:.0f}')
    if worst: sys.exit('colours too close: ' + '; '.join(worst))

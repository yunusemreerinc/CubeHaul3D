"""Draws the Zoo theme's levels (LevelSources/zoo), one pixel per cube.

Twelve zoo animals, each on a 48 x 36 board of sky over grass: flamingo, panda, elephant, hippo, lion, monkey, giraffe,
zebra, koala, kangaroo, crocodile and tiger, from the plainest to the busiest. None of them is in the Animals or Sea Life
themes. Drawn from simple shapes only (no outside artwork).

Twelve more were added later (Cheetah, Tapir, Gazelle, Warthog, Ostrich, Okapi, Komodo Dragon, Hyena, Lynx, Pangolin,
Snow Leopard and Capybara), placed among the first ones by difficulty, so that the theme is 24.

Colours too close together merge into one when a picture is made into a level, so the script stops if any two colours
of a picture are nearer than MIN_DISTANCE (RGB).

    python3 Tools/level-art/draw_zoo.py LevelSources/zoo

The pictures are drawn 48 x 36; those whose top row and bottom row are each one colour were then made 48 x 48
by Tools/level-art/pad_to_48x48.py (six rows more above and below): run it again after drawing them.

Needs Pillow.
"""
import itertools, os, sys
from PIL import Image, ImageDraw

W, H = 48, 36
MIN_DISTANCE = 40
SKY, GRASS = '#bfe3f5', '#6cbf4a'
WHT, INK, WATER, LEAF, BARK = '#ffffff', '#1d2333', '#3f8fd1', '#2f7d32', '#5a3a22'
ORDER = ['flamingo', 'panda', 'elephant', 'hippo', 'lion', 'monkey', 'giraffe', 'zebra', 'koala', 'kangaroo', 'crocodile',
         'tiger']
NAMES = {n: n.capitalize() for n in ORDER}


def rgb(h): return tuple(int(h[i:i + 2], 16) for i in (1, 3, 5)) + (255,)


class Pic:
    def __init__(self, grass=28):
        self.im = Image.new('RGBA', (W, H), rgb(SKY))
        self.d = ImageDraw.Draw(self.im)
        self.rect((0, grass, W - 1, H - 1), GRASS)
    def ell(self, box, c): self.d.ellipse(box, fill=rgb(c))
    def rect(self, box, c): self.d.rectangle(box, fill=rgb(c))
    def poly(self, pts, c): self.d.polygon(pts, fill=rgb(c))
    def line(self, pts, c, w=1): self.d.line(pts, fill=rgb(c), width=w)
    def eye(self, x, y): self.ell((x - 1, y - 1, x + 1, y + 1), WHT); self.im.putpixel((x, y), rgb(INK))


def flamingo(p):
    pink, dark = '#ff8fb1', '#c9446c'
    p.ell((12, 10, 30, 22), pink)                                        # body
    p.poly([(12, 14), (6, 12), (10, 18)], dark)                          # tail feathers
    p.line([(27, 13), (30, 4)], pink, 3)                                 # neck
    p.ell((28, 1, 35, 7), pink)                                          # head
    p.poly([(34, 3), (40, 6), (34, 7)], WHT); p.poly([(37, 5), (40, 6), (37, 7)], INK)  # beak
    p.im.putpixel((31, 3), rgb(INK))                                     # eye
    p.line([(20, 22), (20, 32)], dark); p.line([(23, 22), (25, 27), (21, 28)], dark)  # one leg tucked up


def panda(p):
    p.line([(40, 0), (40, 28)], LEAF, 2); p.poly([(41, 8), (46, 5), (42, 11)], LEAF)  # bamboo
    p.ell((10, 14, 34, 32), WHT)                                         # body
    p.rect((10, 22, 34, 25), INK)                                        # black band
    p.ell((12, 2, 32, 18), WHT)                                          # head
    p.ell((11, 0, 17, 6), INK); p.ell((27, 0, 33, 6), INK)               # ears
    p.ell((15, 7, 20, 12), INK); p.ell((24, 7, 29, 12), INK)             # eye patches
    p.im.putpixel((18, 9), rgb(WHT)); p.im.putpixel((26, 9), rgb(WHT))
    p.ell((20, 12, 24, 15), INK)                                         # nose
    p.ell((8, 26, 16, 32), INK); p.ell((28, 26, 36, 32), INK)            # paws


def elephant(p):
    grey, dark = '#9aa3b5', '#5f6880'
    p.ell((6, 8, 34, 28), grey)                                          # body
    for x in (9, 15, 24, 30): p.rect((x, 24, x + 4, 31), grey)           # legs
    p.ell((28, 3, 44, 19), grey)                                         # head
    p.ell((24, 4, 34, 18), dark)                                         # ear
    p.line([(42, 15), (44, 22), (41, 28)], grey, 3)                      # trunk
    p.line([(38, 17), (41, 20)], WHT, 2)                                 # tusk
    p.eye(38, 9)
    p.line([(6, 14), (3, 20)], dark)                                     # tail


def hippo(p):
    body, mouth = '#8e7aa6', '#f2a0b0'
    p.rect((0, 24, W - 1, H - 1), WATER)                                 # the pool
    p.ell((4, 12, 34, 30), body)                                         # body in the water
    p.ell((26, 6, 46, 22), body)                                         # head
    p.ell((32, 14, 46, 24), mouth)                                       # open mouth
    p.rect((35, 15, 36, 18), WHT); p.rect((42, 15, 43, 18), WHT)         # teeth
    p.ell((28, 3, 32, 8), body); p.ell((36, 3, 40, 8), body)             # ears
    p.eye(31, 10); p.eye(38, 10)
    p.rect((0, 24, W - 1, 24), WHT)                                      # the waterline


def lion(p):
    body, mane = '#e8a23a', '#a85a1a'
    p.ell((14, 14, 42, 30), body)                                        # body
    for x in (18, 24, 34, 38): p.rect((x, 26, x + 3, 31), body)          # legs
    p.ell((2, 2, 24, 24), mane)                                          # mane
    p.ell((6, 6, 20, 20), body)                                          # face
    p.eye(10, 11); p.eye(16, 11)
    p.poly([(12, 15), (14, 15), (13, 17)], INK)                          # nose
    p.line([(42, 22), (46, 14)], body); p.ell((44, 11, 47, 15), mane)    # tail and its tuft


def monkey(p):
    fur, face = '#8a5a2b', '#e8c39a'
    p.line([(0, 6), (47, 4)], BARK, 3)                                   # the branch
    p.poly([(40, 2), (46, 0), (44, 6)], LEAF)
    p.line([(22, 14), (16, 5)], fur, 3); p.line([(26, 14), (30, 5)], fur, 3)  # arms up to the branch
    p.ell((16, 14, 32, 30), fur)                                         # body
    p.ell((19, 18, 29, 28), face)                                        # belly
    p.ell((14, 6, 34, 20), fur)                                          # head... behind the arms
    p.ell((17, 9, 31, 19), face)                                         # face
    p.ell((11, 9, 16, 14), face); p.ell((32, 9, 37, 14), face)           # ears
    p.eye(21, 12); p.eye(27, 12)
    p.line([(22, 16), (26, 16)], INK)                                    # smile
    p.line([(30, 28), (38, 31), (40, 24)], fur, 2)                       # tail


def giraffe(p):
    coat, spot = '#f2c14e', '#a0602a'
    p.ell((6, 14, 28, 24), coat)                                         # body
    for x in (8, 12, 22, 26): p.rect((x, 22, x + 2, 31), coat)           # legs
    p.poly([(22, 16), (28, 16), (36, 4), (32, 2)], coat)                 # long neck
    p.ell((31, 0, 42, 7), coat)                                          # head
    p.rect((33, 0, 33, 1), spot); p.rect((36, 0, 36, 1), spot)           # ossicones
    for (x, y) in ((10, 16), (16, 18), (22, 16), (13, 20), (28, 12), (31, 8), (19, 21)):
        p.ell((x - 1, y - 1, x + 2, y + 1), spot)                        # spots
    p.eye(37, 3)
    p.line([(6, 17), (2, 24)], spot)                                     # tail
    p.ell((40, 2, 46, 8), LEAF)                                          # a leaf to munch


def zebra(p):
    p.ell((8, 12, 32, 26), WHT)                                          # body
    for x in (10, 15, 24, 29): p.rect((x, 23, x + 2, 31), WHT)           # legs
    p.poly([(26, 14), (32, 14), (40, 4), (35, 2)], WHT)                  # neck
    p.ell((34, 1, 46, 10), WHT)                                          # head
    p.ell((41, 5, 47, 10), INK)                                          # muzzle
    for x in range(10, 32, 3): p.line([(x, 13), (x + 2, 24)], INK)       # stripes
    for x in (10, 15, 24, 29):                                           # leg stripes, on each leg
        for y in (26, 29): p.rect((x, y, x + 2, y), INK)
    p.line([(28, 13), (36, 1)], INK, 2)                                  # mane
    p.eye(38, 4)
    p.line([(8, 16), (4, 22)], INK)                                      # tail


def koala(p):
    fur, nose = '#a7aab6', INK
    p.line([(38, 0), (38, 35)], BARK, 4)                                 # the tree
    for (x, y) in ((42, 6), (42, 16), (33, 22)): p.ell((x - 3, y - 2, x + 3, y + 2), LEAF)  # eucalyptus
    p.ell((14, 14, 36, 32), fur)                                         # body hugging the tree
    p.ell((12, 2, 34, 22), fur)                                          # head
    p.ell((6, 0, 18, 12), fur); p.ell((28, 0, 40, 12), fur)              # big ears
    p.ell((9, 3, 15, 9), WHT); p.ell((31, 3, 37, 9), WHT)                # ear fluff
    p.ell((19, 10, 27, 19), nose)                                        # the big nose
    p.eye(17, 9); p.eye(29, 9)
    p.line([(34, 20), (38, 22)], fur, 2)                                 # an arm round the tree


def kangaroo(p):
    fur, joey = '#c98a4b', '#e9be86'
    p.line([(12, 27), (2, 34)], fur, 4)                                  # the tail
    p.ell((10, 9, 28, 30), fur)                                          # body
    p.rect((20, 7, 26, 13), fur)                                         # neck
    p.ell((18, 0, 31, 11), fur)                                          # head
    p.poly([(20, 2), (19, -3), (23, 1)], fur); p.poly([(26, 1), (28, -3), (29, 3)], fur)  # ears
    p.eye(26, 4); p.im.putpixel((30, 7), rgb(INK))                       # eye and nose
    p.ell((15, 18, 26, 28), joey)                                        # the pouch
    p.ell((17, 15, 23, 21), joey); p.eye(20, 17)                         # a joey peeking out
    p.rect((18, 28, 32, 31), fur)                                        # big feet
    p.line([(26, 14), (31, 18)], fur, 2)                                 # little arms


def crocodile(p):
    body, belly = '#4f8a3a', '#b7d98a'
    p.rect((0, 22, W - 1, 27), WATER)                                    # the river
    p.poly([(2, 20), (30, 16), (46, 18), (46, 22), (30, 24), (2, 22)], body)  # body and snout
    p.poly([(30, 22), (46, 22), (46, 25), (30, 24)], belly)              # the lower jaw
    for x in range(32, 46, 3): p.poly([(x, 21), (x + 1, 23), (x + 2, 21)], WHT)  # teeth
    for x in range(6, 30, 4): p.poly([(x, 18), (x + 2, 15), (x + 4, 18)], body)  # back ridges
    p.ell((28, 13, 33, 18), body); p.eye(30, 15)                         # the eye bump
    for x in (10, 22): p.rect((x, 22, x + 3, 26), body)                  # legs in the water


def tiger(p):
    coat, muzzle = '#f08a24', '#fff1d6'
    p.ell((14, 12, 44, 28), coat)                                        # body
    for x in (18, 24, 36, 40): p.rect((x, 24, x + 3, 31), coat)          # legs
    for x in range(18, 42, 4): p.line([(x, 13), (x + 2, 22)], INK, 2)    # stripes
    p.ell((2, 4, 22, 22), coat)                                          # head
    p.ell((3, 1, 9, 7), coat); p.ell((15, 1, 21, 7), coat)               # ears
    p.ell((6, 12, 18, 21), muzzle)                                       # muzzle
    p.eye(8, 10); p.eye(16, 10)
    p.poly([(11, 14), (13, 14), (12, 16)], '#e0607a')                    # nose
    for (x0, x1) in ((3, 6), (18, 21)): p.line([(x0, 8), (x1, 9)], INK)  # face stripes
    p.line([(44, 18), (47, 10)], coat, 2); p.rect((46, 9, 47, 11), INK)  # tail


DRAW = {n: globals()[n] for n in ORDER}


# The animals added later.

def four_legs(p, xs, top, bottom, c):
    for x in xs: p.rect((x, top, x + 2, bottom), c)


def cheetah(p):
    coat = '#e8b04a'
    four_legs(p, (14, 19, 34, 39), 20, 31, coat)
    p.ell((12, 12, 42, 24), coat)                                      # the slim body
    p.ell((2, 8, 16, 20), coat); p.ell((3, 6, 7, 10), coat); p.ell((11, 6, 15, 10), coat)  # head and ears
    for (x, y) in ((16, 14), (21, 17), (26, 14), (31, 18), (36, 15), (24, 20), (33, 21), (18, 19)):
        p.ell((x, y, x + 1, y + 1), INK)                               # spots
    p.line([(6, 13), (6, 18)], INK); p.line([(12, 13), (12, 18)], INK)  # tear marks
    p.eye(6, 12); p.eye(12, 12)
    p.line([(42, 18), (47, 26)], coat, 2); p.rect((46, 25, 47, 27), INK)  # tail


def ostrich(p):
    p.ell((14, 8, 36, 22), INK)                                        # the black feathers
    p.ell((10, 10, 20, 18), WHT); p.ell((30, 9, 38, 15), WHT)          # white plumes
    p.line([(32, 10), (36, 0)], '#f2b8a0', 2)                          # the long neck
    p.ell((34, -2, 40, 3), '#f2b8a0'); p.poly([(40, 0), (45, 1), (40, 2)], '#e09a3a')  # head and beak
    p.eye(37, 0)
    p.line([(22, 21), (20, 32)], '#f2b8a0', 2); p.line([(28, 21), (30, 32)], '#f2b8a0', 2)  # legs


def tapir(p):
    p.ell((8, 10, 40, 26), INK)                                        # the dark body
    p.ell((18, 11, 34, 25), '#d0d0d0')                                 # the pale saddle
    four_legs(p, (10, 15, 32, 37), 22, 31, INK)
    p.ell((0, 10, 12, 22), INK); p.poly([(1, 18), (-2, 24), (3, 22)], INK)  # head and short trunk
    p.ell((6, 8, 9, 11), '#d0d0d0')                                    # ear tip
    p.eye(5, 14)


def snow_leopard(p):
    coat, spot = '#e6e2d8', '#6b6b78'
    four_legs(p, (14, 19, 32, 37), 20, 31, coat)
    p.ell((12, 12, 40, 24), coat)
    p.ell((2, 8, 16, 21), coat); p.ell((3, 6, 7, 10), coat); p.ell((11, 6, 15, 10), coat)
    p.d.arc((34, 6, 47, 30), 300, 90, fill=rgb(coat), width=4)         # the thick tail
    for (x, y) in ((16, 14), (21, 17), (27, 14), (32, 18), (36, 15), (24, 20), (43, 14), (44, 22)):
        p.d.ellipse((x, y, x + 2, y + 2), outline=rgb(spot))           # ringed spots
    p.eye(6, 13); p.eye(12, 13); p.rect((8, 16, 10, 17), '#e0607a')


def gazelle(p):
    coat = '#c98a4b'
    four_legs(p, (16, 20, 32, 36), 20, 31, coat)
    p.ell((14, 12, 38, 22), coat); p.rect((16, 18, 36, 19), INK)       # body and its dark side stripe
    p.ell((15, 19, 37, 23), WHT)                                       # white belly
    p.line([(34, 14), (38, 6)], coat, 3); p.ell((36, 3, 44, 9), coat)  # neck and head
    p.line([(38, 3), (36, -2)], INK); p.line([(41, 3), (40, -2)], INK)  # horns
    p.eye(41, 5)


def okapi(p):
    coat = '#5a2e1e'
    p.ell((10, 10, 34, 22), coat)
    for x in (12, 16, 28, 32): p.rect((x, 20, x + 2, 31), WHT)         # striped legs
    for x in (12, 16, 28, 32):
        for y in (22, 25, 28): p.rect((x, y, x + 2, y), INK)
    for y in (14, 17): p.rect((10, y, 16, y), WHT)                     # stripes on its back end
    p.line([(32, 12), (38, 2)], coat, 3)                               # neck
    p.ell((34, 0, 44, 8), '#d9c2a8'); p.ell((40, 3, 46, 8), coat)      # pale face, dark nose
    p.eye(38, 3)


def warthog(p):
    coat = '#8a6a5a'
    p.ell((14, 12, 40, 26), coat)
    four_legs(p, (16, 22, 32, 37), 22, 31, coat)
    p.ell((4, 12, 20, 26), coat); p.ell((2, 18, 8, 24), '#c98a7a')     # head and snout
    p.poly([(6, 18), (2, 12), (8, 17)], WHT); p.poly([(10, 19), (8, 13), (12, 18)], WHT)  # tusks
    for x in range(18, 34, 3): p.rect((x, 10, x, 13), INK)             # the bristly mane
    p.eye(12, 16)
    p.line([(40, 17), (44, 12)], coat); p.rect((44, 10, 45, 12), INK)  # thin tail


def capybara(p):
    coat = '#a0703c'
    p.rect((0, 26, 47, 30), WATER)                                     # a pond
    p.ell((10, 10, 38, 28), coat)                                      # the barrel body
    p.ell((28, 8, 44, 22), coat); p.d.rounded_rectangle((36, 12, 46, 22), radius=3, fill=rgb(coat))  # the blunt head
    p.ell((31, 7, 35, 11), '#7a5229')                                  # ear
    p.eye(38, 13); p.rect((44, 15, 45, 16), INK)
    p.ell((22, 2, 28, 8), '#f2d34a')                                   # a little bird on its back
    p.rect((28, 4, 29, 5), '#e09a3a')


def komodo_dragon(p):
    skin, scale, belly, rock, dry = '#7a7458', INK, '#b8b088', '#9a9aa6', '#e8c35a'
    p.ell((30, 4, 46, 12), WHT)                                        # a cloud
    p.rect((2, 6, 4, 28), BARK); p.ell((-4, 0, 12, 10), LEAF)           # a tree on the island
    p.ell((32, 22, 47, 32), rock); p.ell((36, 20, 44, 26), rock)        # rocks
    p.poly([(4, 22), (16, 16), (34, 16), (40, 24), (34, 26), (14, 26)], skin)  # the long low body
    p.poly([(14, 23), (34, 23), (32, 26), (16, 26)], belly)
    p.ell((28, 13, 42, 22), skin)                                      # head
    p.line([(4, 22), (0, 28)], skin, 3)                                # tail
    for x in (12, 26): p.line([(x, 25), (x - 3, 31)], skin, 3); p.line([(x + 4, 25), (x + 6, 31)], skin, 3)  # legs
    for x in range(10, 30, 3): p.rect((x, 18, x + 1, 19), scale); p.rect((x + 1, 21, x + 2, 21), scale)  # scales
    p.eye(36, 16)
    p.line([(42, 19), (44, 20)], '#e0607a'); p.rect((45, 19, 45, 21), '#e0607a')  # forked tongue
    for x in (6, 18, 24, 30): p.line([(x, 34), (x + 1, 30)], dry); p.line([(x + 2, 34), (x + 3, 31)], dry)  # dry grass


def hyena(p):
    coat, spot = '#b89a6a', '#4f3d2a'
    p.poly([(12, 12), (36, 16), (36, 24), (12, 24)], coat)             # sloping back
    four_legs(p, (13, 18, 30, 34), 22, 31, coat)
    p.ell((2, 8, 16, 20), coat); p.ell((3, 4, 8, 10), coat); p.ell((10, 4, 15, 10), coat)  # head, round ears
    p.ell((1, 14, 7, 19), spot)                                        # dark muzzle
    for (x, y) in ((16, 15), (21, 18), (26, 16), (31, 20), (19, 21), (28, 22)): p.ell((x, y, x + 2, y + 2), spot)
    for x in range(14, 30, 3): p.rect((x, 11, x, 13), spot)            # the mane
    p.eye(8, 11)


def lynx(p):
    coat = '#c9a57a'
    four_legs(p, (14, 19, 30, 35), 20, 31, coat)
    p.ell((12, 12, 38, 24), coat); p.rect((37, 14, 40, 18), coat); p.rect((40, 14, 41, 16), INK)  # body, stubby tail
    p.ell((2, 6, 18, 21), coat)                                        # head
    p.poly([(3, 9), (4, 1), (8, 7)], coat); p.poly([(17, 9), (16, 1), (12, 7)], coat)  # pointed ears
    p.rect((4, 0, 4, 2), INK); p.rect((16, 0, 16, 2), INK)             # ear tufts
    p.poly([(2, 16), (0, 22), (5, 19)], WHT); p.poly([(18, 16), (20, 22), (15, 19)], WHT)  # cheek ruffs
    for (x, y) in ((18, 15), (25, 18), (31, 15)): p.rect((x, y, x + 1, y + 1), '#8a6a4a')
    p.eye(7, 12); p.eye(13, 12); p.rect((9, 15, 11, 16), '#e0607a')


def pangolin(p):
    scale, dk = '#a8865a', '#6e5536'
    p.ell((10, 8, 38, 28), scale)                                      # the armoured body
    for y in range(10, 28, 4):                                         # rows of overlapping scales
        for x in range(12 + (y // 4 % 2) * 2, 36, 4): p.d.arc((x, y, x + 4, y + 4), 0, 180, fill=rgb(dk))
    p.poly([(10, 18), (0, 26), (2, 30), (12, 24)], scale)              # tail
    p.ell((34, 16, 46, 24), '#d9b88a'); p.eye(40, 19)                   # the small head
    for x in (16, 30): p.rect((x, 27, x + 2, 30), '#d9b88a')           # feet


ORDER += ['cheetah', 'ostrich', 'tapir', 'snow-leopard', 'gazelle', 'okapi', 'warthog', 'capybara', 'komodo-dragon',
          'hyena', 'lynx', 'pangolin']
NAMES.update({n: ' '.join(w.capitalize() for w in n.split('-')) for n in ORDER[12:]})
DRAW.update({n: globals()[n.replace('-', '_')] for n in ORDER[12:]})


if __name__ == '__main__':
    out = sys.argv[1]
    os.makedirs(out, exist_ok=True)
    worst = []
    for name in ORDER:
        p = Pic()
        DRAW[name](p)
        cols = list({c[:3] for c in p.im.get_flattened_data()})
        d, a, b = min((sum((x - y) ** 2 for x, y in zip(a, b)) ** 0.5, a, b) for a, b in itertools.combinations(cols, 2))
        if d < MIN_DISTANCE: worst.append(f'{name}: #%02x%02x%02x and #%02x%02x%02x are {d:.0f} apart' % (a + b))
        p.im.save(os.path.join(out, f'zoo-{name}.png'))
        print(f'zoo-{name}: {NAMES[name]}, {len(cols)} colours, nearest pair {d:.0f}')
    if worst: sys.exit('colours too close: ' + '; '.join(worst))

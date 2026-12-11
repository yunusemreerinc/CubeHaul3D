"""Draws the Mythical Creatures theme's levels (LevelSources/mythical-creatures), one pixel per cube.

Twenty-four creatures of old myths and folk tales, each on a 48 x 36 board over a pale olive: griffin, pegasus,
centaur, minotaur, kraken, cyclops, hydra, medusa, sphinx, chimera, cerberus, basilisk, harpy, sea serpent, yeti,
kitsune, roc, golem, shahmaran, qilin, kappa, baku, satyr and werewolf. All of them come from myths and folklore that
belong to no one; each is drawn from simple shapes only, after no film's, game's or book's design (no outside artwork,
no brand or logo); the levels are played by measured difficulty, not in this order. The dragon, the unicorn, the
mermaid, the phoenix, the genie, the fairy, the vampire, the zombie, the troll, the ogre, the goblin and the elf are
emojis already and the ghost a Halloween thing: level names stay unique.

Colours too close together merge into one when a picture is made into a level, so the script stops if any two colours
of a picture are nearer than MIN_DISTANCE (RGB).

    python3 Tools/level-art/draw_mythical_creatures.py LevelSources/mythical-creatures

The pictures are drawn 48 x 36; those whose top row and bottom row are each one colour were then made 48 x 48
by Tools/level-art/pad_to_48x48.py (six rows more above and below): run it again after drawing them.

Needs Pillow.
"""
import itertools, math, os, sys
from PIL import Image, ImageDraw

W, H = 48, 36
MIN_DISTANCE = 40
BG = '#e3e6c6'                                                             # a pale olive
WOOD, DWOOD, LWOOD = '#a0673a', '#5e3a1e', '#d8a86b'
RED, ORG, YEL, GOLD = '#c0392b', '#e9822f', '#f2c230', '#d4a017'
BLUE, LBLUE, NAVY, TEAL = '#2f6db5', '#8fbfe8', '#22325e', '#2a9d8f'
GRN, DGRN, PURP, SKIN = '#3f9a52', '#1f5e33', '#7a4cc2', '#f0c39a'
GREY, DGREY, INK, WHT, CREAM = '#8f98a6', '#4f5664', '#262a33', '#ffffff', '#fbe4a0'
ORDER = ['griffin', 'pegasus', 'centaur', 'minotaur', 'kraken', 'cyclops', 'hydra', 'medusa', 'sphinx', 'chimera',
         'cerberus', 'basilisk', 'harpy', 'sea-serpent', 'yeti', 'kitsune', 'roc', 'golem', 'shahmaran', 'qilin',
         'kappa', 'baku', 'satyr', 'werewolf']
NAMES = {s: ' '.join(w.capitalize() for w in s.split('-')) for s in ORDER}


def rgb(h): return tuple(int(h[i:i + 2], 16) for i in (1, 3, 5)) + (255,)


class Pic:
    def __init__(self):
        self.im = Image.new('RGBA', (W, H), rgb(BG))
        self.d = ImageDraw.Draw(self.im)
    def ell(self, box, c): self.d.ellipse(box, fill=rgb(c))
    def ring(self, box, c, w=1): self.d.ellipse(box, outline=rgb(c), width=w)
    def rect(self, box, c): self.d.rectangle(box, fill=rgb(c))
    def rrect(self, box, r, c): self.d.rounded_rectangle(box, r, fill=rgb(c))
    def poly(self, pts, c): self.d.polygon(pts, fill=rgb(c))
    def line(self, pts, c, w=1): self.d.line(pts, fill=rgb(c), width=w)
    def arc(self, box, a, b, c, w=1): self.d.arc(box, a, b, fill=rgb(c), width=w)
    def dot(self, x, y, c): self.d.point((x, y), fill=rgb(c))
    def circle(self, x, y, r, c): self.ell((x - r, y - r, x + r, y + r), c)


def legs(p, xs, y0, y1, c, w=2):
    for x in xs: p.rect((x, y0, x + w - 1, y1), c)


def griffin(p):
    p.line([(10, 21), (5, 16), (3, 12)], GOLD, 2); p.circle(3, 11, 2, WOOD)  # the lion's tail
    legs(p, (12, 17), 25, 33, GOLD)                                        # the lion's hind legs
    p.ell((9, 16, 34, 28), GOLD)                                           # the lion's body
    legs(p, (28, 32), 25, 33, YEL)                                         # the eagle's legs, with talons
    for x in (28, 32): p.line([(x - 1, 34), (x + 2, 34)], YEL)
    p.poly([(15, 19), (19, 3), (25, 1), (31, 5), (29, 19)], WOOD)          # the wing
    for x in (20, 24, 27): p.line([(x, 5), (x - 1, 17)], GOLD)
    p.poly([(31, 19), (34, 9), (40, 9), (39, 23)], WHT)                    # the eagle's neck and head
    p.circle(37, 9, 4, WHT)
    p.poly([(40, 7), (46, 10), (41, 12)], YEL)                             # the hooked beak
    p.dot(38, 8, INK)


def pegasus(p):
    p.line([(10, 18), (6, 24), (4, 30)], LBLUE, 2)                         # the tail
    legs(p, (12, 16, 27, 31), 24, 32, WHT)
    for x in (12, 16, 27, 31): p.rect((x, 33, x + 1, 34), GREY)            # hooves
    p.ell((9, 15, 35, 27), WHT)                                            # the horse's body
    p.poly([(29, 20), (32, 7), (37, 6), (37, 20)], WHT)                    # the neck
    p.poly([(33, 4), (44, 9), (44, 12), (35, 11)], WHT)                    # the head
    p.line([(32, 6), (29, 18)], LBLUE, 2); p.poly([(33, 2), (34, 5), (32, 5)], WHT)   # the mane, an ear
    p.dot(38, 8, INK)
    p.poly([(15, 18), (9, 1), (16, 5), (21, 1), (25, 6), (27, 18)], LBLUE)  # the feathered wing
    for x in (13, 18, 23): p.line([(x + 1, 6), (x + 3, 16)], WHT)


def centaur(p):
    p.line([(4, 20), (2, 26), (1, 32)], DWOOD, 2)                          # the tail
    legs(p, (6, 11, 20, 25), 25, 34, WOOD)
    p.ell((3, 17, 29, 28), WOOD)                                           # the horse's body
    p.rect((23, 8, 30, 20), SKIN)                                          # the man's body
    p.circle(26, 5, 3, SKIN); p.rect((23, 1, 29, 3), DWOOD); p.rect((23, 2, 23, 6), DWOOD)  # his head, his hair
    p.line([(30, 10), (38, 10)], SKIN, 2)                                  # his arm, holding the bow
    p.arc((33, 0, 43, 22), 280, 80, GOLD, 2)                               # the bow
    p.line([(39, 1), (39, 21)], DWOOD)                                     # the bowstring
    p.line([(28, 11), (46, 11)], DWOOD); p.poly([(44, 9), (47, 11), (44, 13)], DWOOD)   # the arrow


def minotaur(p):
    p.line([(39, 3), (39, 34)], WOOD, 2)                                   # the axe's handle
    p.poly([(40, 4), (46, 1), (46, 13), (40, 10)], GREY)                   # its blade
    legs(p, (18, 26), 26, 34, DWOOD, 4)                                    # the legs
    p.poly([(14, 12), (34, 12), (30, 27), (18, 27)], DWOOD)                # the strong body
    p.rect((10, 13, 13, 24), DWOOD); p.rect((34, 13, 38, 18), DWOOD)       # the arms
    p.rect((18, 24, 30, 28), RED)                                          # the kilt
    p.poly([(16, 6), (11, 4), (15, 9)], DWOOD); p.poly([(32, 6), (37, 4), (33, 9)], DWOOD)   # the ears
    p.line([(18, 5), (13, 3), (11, 0)], CREAM, 2); p.line([(30, 5), (35, 3), (37, 0)], CREAM, 2)   # the horns
    p.ell((17, 2, 31, 14), DWOOD)                                          # the bull's head
    p.ell((19, 9, 29, 17), WOOD)                                           # its broad muzzle
    p.dot(22, 13, DWOOD); p.dot(26, 13, DWOOD)                             # nostrils
    p.dot(20, 6, RED); p.dot(28, 6, RED)                                   # fierce eyes


def kraken(p):
    p.rect((0, 25, 47, 35), BLUE)                                          # the sea
    p.poly([(2, 21), (16, 21), (14, 26), (4, 26)], WOOD)                   # a little ship
    p.line([(9, 4), (9, 21)], WOOD); p.poly([(10, 5), (16, 18), (10, 18)], WHT)   # its mast and sail
    p.ell((24, 12, 42, 31), RED)                                           # the kraken's head, rising
    p.circle(29, 20, 1, YEL); p.circle(37, 20, 1, YEL)                     # its eyes
    p.arc((10, 8, 26, 30), 180, 300, RED, 2)                               # tentacles: one round the ship
    p.arc((40, 6, 50, 26), 180, 290, RED, 2)
    p.arc((18, 18, 30, 34), 90, 200, RED, 2)
    p.arc((36, 20, 46, 34), 0, 120, RED, 2)
    for x in range(0, 48, 6): p.line([(x, 25), (x + 2, 25)], WHT)          # the waves


def cyclops(p):
    p.poly([(37, 4), (42, 2), (43, 7), (37, 26), (35, 25)], DWOOD)         # the club
    legs(p, (16, 27), 29, 35, SKIN, 5)                                     # the legs
    p.rect((13, 15, 34, 30), WOOD)                                         # the tunic
    p.rect((8, 16, 12, 28), SKIN); p.rect((35, 16, 38, 25), SKIN)          # the arms
    p.ell((14, 1, 33, 18), SKIN)                                           # the big head
    p.arc((14, 0, 33, 14), 190, 350, DWOOD, 2)                             # the hair
    p.ell((19, 5, 28, 12), WHT); p.circle(23, 8, 2, INK)                   # the one eye
    p.line([(19, 4), (28, 4)], DWOOD)                                      # its brow
    p.line([(19, 14), (28, 14)], INK)                                      # the mouth
    p.dot(21, 15, WHT); p.dot(26, 15, WHT)                                 # two teeth


def hydra(p):
    p.line([(10, 29), (4, 32), (0, 30)], GRN, 3)                           # the tail
    heads = [(6, 7), (14, 3), (24, 2), (34, 3), (42, 7)]
    for (hx, hy), bx in zip(heads, (15, 19, 24, 29, 33)):                  # five necks
        p.line([(bx, 25), ((bx + hx) // 2 + 2, (25 + hy) // 2), (hx, hy + 2)], GRN, 3)
    p.ell((9, 21, 38, 35), GRN)                                            # the body
    p.ell((14, 27, 33, 35), CREAM)                                         # its belly
    for hx, hy in heads:
        p.ell((hx - 3, hy - 1, hx + 3, hy + 3), GRN)                       # a head
        p.dot(hx, hy, YEL)                                                 # its eye
        p.line([(hx + 3, hy + 2), (hx + 5, hy + 3)], RED)                  # its tongue
    for x, y in ((14, 24), (20, 23), (27, 23), (33, 25)): p.dot(x, y, DGRN)   # scales


def medusa(p):
    for k in range(9):                                                     # the snakes for hair
        a = math.pi * (0.95 + k * 1.1 / 8)
        x0, y0 = 23.5 + 8 * math.cos(a), 18 + 9 * math.sin(a)
        x1, y1 = 23.5 + 15 * math.cos(a), 18 + 15 * math.sin(a)
        mx, my = (x0 + x1) / 2 + 2 * math.sin(a), (y0 + y1) / 2 - 2 * math.cos(a)
        p.line([(x0, y0), (mx, my), (x1, y1)], GRN, 2)
        p.circle(round(x1), round(y1), 1, GRN); p.dot(round(x1), round(y1), INK)
    p.rect((21, 29, 26, 35), SKIN)                                         # the neck
    p.ell((16, 9, 31, 31), SKIN)                                           # the face
    p.ell((18, 17, 22, 20), YEL); p.ell((25, 17, 29, 20), YEL)             # the staring eyes
    p.dot(20, 18, INK); p.dot(27, 18, INK)
    p.line([(23, 21), (23, 24)], INK)                                      # the nose
    p.line([(21, 26), (26, 26)], RED)                                      # the mouth


def sphinx(p):
    p.ell((3, 17, 17, 31), LWOOD)                                          # the lion's haunch
    p.rect((8, 22, 38, 31), LWOOD)                                         # the lying body
    p.rect((30, 28, 46, 31), LWOOD); p.line([(36, 30), (46, 30)], WOOD)    # the front paws
    p.line([(3, 32), (46, 32)], WOOD)                                      # its shadow
    p.line([(4, 26), (1, 31), (4, 31)], LWOOD)                             # the tail
    p.poly([(28, 6), (40, 6), (44, 24), (24, 24)], BLUE)                   # the striped headdress
    for y in (10, 14, 18, 22): p.line([(25 + (24 - y) // 5, y), (43 - (24 - y) // 5, y)], GOLD)
    p.rect((31, 7, 37, 19), LWOOD)                                         # the face
    p.dot(32, 11, INK); p.dot(36, 11, INK); p.line([(33, 16), (35, 16)], WOOD)
    p.rect((33, 20, 35, 25), BLUE)                                         # the beard


def chimera(p):
    p.line([(9, 20), (4, 14), (5, 8), (8, 5)], GRN, 2)                     # the snake for a tail
    p.circle(9, 5, 1, GRN)
    legs(p, (11, 16, 25, 29), 24, 33, GOLD)
    p.ell((8, 14, 33, 27), GOLD)                                           # the lion's body
    p.line([(19, 15), (19, 8)], GREY, 2)                                   # the goat's neck, on its back
    p.ell((15, 4, 22, 9), GREY); p.line([(17, 4), (15, 1), (12, 1)], GREY)  # its head, its horn
    p.circle(36, 14, 8, WOOD)                                              # the lion's mane
    p.circle(37, 14, 5, GOLD); p.dot(38, 12, WOOD)                         # its face
    p.poly([(41, 15), (47, 11), (45, 15), (47, 19)], RED)                  # breathing fire


def cerberus(p):
    p.line([(7, 18), (2, 12)], DGREY, 2)                                   # the tail
    legs(p, (9, 14, 22, 26), 25, 34, DGREY, 3)
    p.ell((6, 15, 30, 28), DGREY)                                          # the dog's body
    for hx, hy in ((29, 6), (37, 12), (30, 21)):                           # three heads
        p.line([(24, 20), (hx - 2, hy + 1)], DGREY, 4)
        p.circle(hx, hy, 4, DGREY)
        p.poly([(hx + 2, hy - 1), (hx + 9, hy + 1), (hx + 8, hy + 3), (hx + 2, hy + 3)], DGREY)   # its snout
        p.poly([(hx - 3, hy - 3), (hx - 1, hy - 7), (hx + 1, hy - 3)], DGREY)   # its ear
        p.dot(hx + 1, hy - 1, RED)                                         # its red eye
        p.line([(hx + 3, hy + 3), (hx + 7, hy + 3)], INK)                  # its mouth
        p.line([(hx - 3, hy + 2), (hx - 1, hy + 4)], GOLD)                 # its collar


def basilisk(p):
    p.ell((5, 19, 31, 35), TEAL); p.ell((10, 23, 26, 31), BG)              # the coiled body
    p.line([(26, 25), (30, 18), (33, 11)], TEAL, 5)                        # rising up
    p.ell((29, 4, 42, 13), TEAL)                                           # the head
    p.poly([(31, 5), (32, 0), (34, 3), (36, 0), (38, 3), (40, 0), (40, 5)], GOLD)   # the crown
    p.ell((36, 6, 39, 9), YEL); p.line([(37, 6), (37, 9)], NAVY)           # the eye
    p.line([(42, 10), (45, 11), (47, 10)], RED); p.line([(45, 11), (47, 13)], RED)   # the forked tongue
    for x, y in ((8, 25), (14, 32), (22, 33), (28, 28), (16, 21), (24, 21), (31, 18)):
        p.dot(x, y, NAVY); p.dot(x + 1, y, NAVY)                           # its markings


def harpy(p):
    p.poly([(2, 5), (14, 12), (22, 15), (26, 15), (34, 12), (46, 5), (40, 17), (28, 22), (20, 22), (8, 17)], WOOD)  # the wings
    for x0, x1 in ((6, 15), (10, 18), (42, 33), (38, 30)): p.line([(x0, 9 + abs(x0 - 24) // 6), (x1, 18)], DWOOD)
    p.ell((18, 13, 30, 29), WOOD)                                          # the bird's body
    for y in (19, 23): p.arc((20, y - 2, 28, y + 2), 20, 160, DWOOD)       # breast feathers
    p.line([(21, 28), (21, 33)], YEL); p.line([(27, 28), (27, 33)], YEL)   # the legs
    for x in (21, 27): p.line([(x - 2, 34), (x + 2, 34)], YEL)             # the talons
    p.ell((19, 2, 29, 13), DWOOD)                                          # the hair
    p.ell((21, 4, 27, 12), SKIN)                                           # the woman's face
    p.dot(22, 7, INK); p.dot(26, 7, INK); p.line([(23, 10), (25, 10)], INK)


def sea_serpent(p):
    p.rect((0, 22, 47, 35), BLUE)                                          # the sea
    for x0 in (2, 12):                                                     # humps of the serpent's back
        p.arc((x0, 15, x0 + 9, 31), 180, 360, GRN, 3)
    p.line([(26, 24), (29, 14), (33, 7)], GRN, 3)                          # the neck
    p.ell((31, 3, 42, 10), GRN)                                            # the head
    p.poly([(30, 3), (33, 0), (35, 4)], YEL); p.poly([(33, 7), (30, 9), (32, 11)], YEL)   # its fins
    p.dot(38, 5, YEL)                                                      # its eye
    p.line([(40, 9), (45, 9)], WHT)                                        # its teeth
    for x in (1, 10, 11, 20, 21, 25, 28): p.line([(x, 23), (x + 1, 23)], WHT)   # the foam
    for x in range(2, 46, 7): p.line([(x, 29), (x + 3, 29)], LBLUE)        # waves


def yeti(p):
    p.poly([(0, 30), (8, 12), (14, 22), (20, 8), (30, 24), (40, 10), (47, 22), (47, 30)], LBLUE)   # snowy peaks
    p.rect((0, 30, 47, 35), LBLUE)
    p.ell((7, 13, 16, 31), WHT); p.ell((31, 13, 40, 31), WHT)              # the long arms
    p.ell((13, 9, 34, 33), WHT)                                            # the shaggy body
    p.rect((15, 30, 21, 35), WHT); p.rect((26, 30, 32, 35), WHT)           # the feet
    p.ell((16, 1, 31, 16), WHT)                                            # the head
    p.ell((19, 5, 28, 14), GREY)                                           # the face
    p.dot(21, 8, INK); p.dot(26, 8, INK); p.line([(21, 12), (26, 12)], INK)
    for x, y in ((17, 20), (29, 22), (22, 26), (11, 20), (36, 24)): p.line([(x, y), (x + 1, y + 2)], LBLUE)   # fur


def kitsune(p):
    for k in range(9):                                                     # nine tails, fanned out
        a = math.radians(k * 15)
        x, y = 29 + 17 * math.cos(a), 29 - 17 * math.sin(a)
        p.line([(29, 29), (x, y)], ORG, 2)
        p.circle(round(x), round(y), 1, WHT)
    p.ell((12, 15, 28, 34), ORG)                                           # the sitting fox
    p.ell((15, 19, 22, 33), WHT)                                           # its chest
    p.poly([(8, 9), (14, 4), (23, 9), (20, 15), (13, 16)], ORG)            # the head
    p.poly([(12, 5), (12, 0), (16, 4)], ORG); p.poly([(18, 5), (21, 0), (22, 7)], ORG)   # the ears
    p.poly([(4, 12), (10, 10), (11, 14)], WHT); p.dot(4, 12, INK)          # the muzzle, the nose
    p.dot(14, 9, INK); p.line([(15, 7), (17, 6)], RED)                     # the eye, a red marking


def roc(p):
    p.poly([(0, 8), (14, 10), (22, 14), (26, 14), (34, 10), (47, 6), (40, 16), (28, 20), (20, 20), (6, 16)], WOOD)  # the huge wings
    for x in (5, 10, 37, 42): p.line([(x, 9 + abs(x - 24) // 8), (x + (3 if x < 24 else -3), 16)], DWOOD)
    p.ell((18, 10, 30, 23), WOOD)                                          # the body
    p.circle(24, 7, 4, DWOOD)                                              # the head
    p.poly([(23, 10), (25, 10), (24, 14)], YEL); p.dot(23, 6, YEL); p.dot(25, 6, YEL)   # beak and eyes
    p.line([(21, 22), (20, 26)], YEL); p.line([(27, 22), (28, 26)], YEL)   # the talons
    p.ell((14, 25, 30, 34), GREY)                                          # an elephant, carried off
    p.circle(32, 27, 3, GREY); p.line([(34, 29), (35, 34)], GREY, 2)       # its head, its trunk
    for x in (16, 19, 25, 28): p.line([(x, 33), (x, 35)], GREY, 2)         # its legs dangling


def golem(p):
    p.rect((15, 26, 21, 35), LWOOD); p.rect((26, 26, 32, 35), LWOOD)       # the legs
    p.rect((12, 11, 35, 27), LWOOD)                                        # the clay body
    p.rect((6, 11, 11, 26), LWOOD); p.rect((36, 11, 41, 26), LWOOD)        # the arms
    p.rect((5, 27, 12, 31), WOOD); p.rect((35, 27, 42, 31), WOOD)          # the big fists
    p.rect((18, 2, 29, 10), LWOOD)                                         # the head
    p.rect((20, 5, 22, 6), YEL); p.rect((25, 5, 27, 6), YEL)               # glowing eyes
    p.line([(21, 8), (26, 8)], DWOOD)                                      # the mouth
    for pts in (((15, 14), (18, 18), (16, 22)), ((30, 13), (28, 17), (31, 21)), ((8, 15), (9, 19)),
                ((22, 20), (25, 23))):
        p.line(list(pts), WOOD)                                            # cracks in the clay
    p.line([(12, 26), (35, 26)], WOOD)


def shahmaran(p):
    p.ell((3, 20, 41, 35), YEL); p.ell((10, 24, 34, 31), BG)               # the coiled snake body
    p.line([(36, 26), (33, 18), (27, 14)], YEL, 5)                         # rising up to
    p.ell((19, 3, 31, 16), INK)                                            # the hair
    p.ell((21, 5, 29, 15), SKIN)                                           # the woman's face
    p.poly([(20, 4), (21, 0), (23, 2), (25, 0), (27, 2), (29, 0), (30, 4)], RED)   # the crown
    p.dot(23, 9, INK); p.dot(27, 9, INK); p.line([(24, 12), (26, 12)], RED)
    for x, y in ((6, 26), (9, 31), (16, 33), (24, 33), (32, 32), (37, 29), (12, 22), (20, 21), (28, 22), (34, 21)):
        p.rect((x, y, x + 1, y + 1), WOOD)                                 # the patterns on her scales


def qilin(p):
    for x in (11, 17, 26, 31):                                             # flames round its hooves
        p.poly([(x - 2, 35), (x, 29), (x + 2, 31), (x + 4, 27), (x + 4, 35)], ORG)
    legs(p, (12, 17, 26, 31), 23, 32, GOLD)
    for x in (12, 17, 26, 31): p.rect((x, 33, x + 1, 34), INK)             # hooves
    p.ell((9, 14, 36, 26), GOLD)                                           # the body
    for x in range(13, 33, 4):
        for y in (17, 21): p.arc((x, y - 1, x + 3, y + 2), 0, 180, GRN)    # scales
    p.poly([(30, 17), (34, 6), (39, 6), (38, 18)], GOLD)                   # the neck
    p.poly([(34, 3), (45, 7), (44, 10), (36, 9)], GOLD)                    # the head
    p.line([(36, 3), (34, 0)], INK)                                        # its single horn
    p.line([(33, 5), (30, 15)], RED, 2); p.line([(9, 17), (4, 13), (3, 18)], RED, 2)   # the mane, the tail
    p.dot(39, 5, INK)


def kappa(p):
    p.ell((10, 15, 38, 33), DGRN)                                          # the shell on its back
    p.rect((15, 30, 19, 35), GRN); p.rect((29, 30, 33, 35), GRN)           # the legs
    for x in (14, 29): p.line([(x, 35), (x + 5, 35)], GRN)                 # webbed feet
    p.ell((14, 15, 34, 33), GRN)                                           # the body
    p.ell((17, 20, 31, 31), YEL)                                           # the pale belly
    p.line([(11, 18), (7, 26)], GRN, 3); p.line([(37, 18), (41, 26)], GRN, 3)   # the arms
    p.ell((14, 2, 34, 18), GRN)                                            # the head
    p.ell((15, 2, 33, 7), DGRN)                                            # the fringe of hair
    p.ell((19, 0, 29, 5), LBLUE)                                           # the dish of water on its head
    p.poly([(21, 12), (27, 12), (24, 16)], YEL)                            # the beak
    p.dot(19, 9, INK); p.dot(29, 9, INK)


def baku(p):
    p.circle(6, 6, 4, YEL); p.circle(8, 5, 3, BG)                          # the moon: it comes at night
    for x in (12, 18, 26, 32):                                             # a tiger's legs
        p.rect((x, 22, x + 2, 33), ORG)
        for y in (25, 29): p.line([(x, y), (x + 2, y)], INK)
    p.line([(10, 17), (5, 20), (4, 25)], GREY)                             # the tail
    p.ell((9, 11, 36, 25), GREY)                                           # the body
    p.ell((30, 7, 42, 19), GREY)                                           # the head
    p.line([(40, 15), (44, 20), (45, 26), (43, 29)], GREY, 2)              # the trunk
    p.line([(38, 18), (41, 22)], CREAM)                                    # a tusk
    p.dot(37, 11, INK)
    p.poly([(31, 8), (29, 3), (34, 7)], GREY)                              # an ear


def satyr(p):
    p.line([(18, 22), (14, 28), (18, 33)], WOOD, 4); p.line([(27, 22), (31, 28), (27, 33)], WOOD, 4)   # the goat's legs
    p.rect((16, 33, 19, 35), DWOOD); p.rect((25, 33, 28, 35), DWOOD)       # hooves
    p.ell((14, 18, 31, 27), WOOD)                                          # shaggy hips
    p.poly([(16, 9), (29, 9), (28, 21), (17, 21)], SKIN)                   # the man's body
    p.line([(17, 11), (12, 18)], SKIN, 2)                                  # an arm
    p.line([(28, 11), (32, 6)], SKIN, 2)                                   # the arm holding the pipes
    p.circle(22, 4, 4, SKIN)                                               # the head
    p.ell((18, 6, 26, 12), DWOOD); p.ell((19, 4, 25, 9), SKIN)             # the beard
    p.line([(19, 0), (16, 0), (15, 3)], LWOOD); p.line([(25, 0), (28, 0), (29, 3)], LWOOD)   # little horns
    p.dot(21, 4, DWOOD); p.dot(24, 4, DWOOD)
    for k, n in enumerate((9, 8, 7, 6, 5)): p.rect((30 + k * 2, 2, 30 + k * 2, 2 + n), GOLD)   # the reed pipes


def werewolf(p):
    p.circle(33, 12, 11, YEL)                                              # the full moon
    p.rect((14, 24, 19, 35), BLUE); p.rect((23, 24, 28, 35), BLUE)         # torn trousers
    p.line([(14, 35), (16, 33), (19, 35)], BG)
    p.poly([(12, 12), (28, 12), (30, 26), (12, 26)], DGREY)                # the hairy body
    p.line([(13, 14), (6, 22), (5, 26)], DGREY, 3); p.line([(28, 14), (34, 20), (38, 18)], DGREY, 3)   # the arms
    for x, y in ((4, 27), (6, 28), (38, 16), (40, 17)): p.dot(x, y, WHT)   # claws
    p.poly([(15, 13), (17, 3), (21, 0), (25, 5), (26, 13)], DGREY)         # the head, howling at the moon
    p.poly([(21, 1), (25, -2), (29, 2), (25, 5)], DGREY)                   # the long snout, pointed up
    p.poly([(16, 4), (15, -1), (19, 2)], DGREY)                            # an ear
    p.dot(21, 4, YEL); p.line([(26, 1), (28, 3)], WHT)                     # an eye, the teeth
    for x in (14, 20, 26): p.line([(x, 15), (x + 1, 18)], INK)             # fur


DRAW = {s: globals()[s.replace('-', '_')] for s in ORDER}


if __name__ == '__main__':
    out = sys.argv[1]
    os.makedirs(out, exist_ok=True)
    for slug in ORDER:
        p = Pic(); DRAW[slug](p); im = p.im
        cols = sorted({c[:3] for c in im.get_flattened_data()})
        near = min(((math.dist(a, b), a, b) for a, b in itertools.combinations(cols, 2)), default=(999, None, None))
        if near[0] < MIN_DISTANCE: sys.exit(f'{slug}: colours {near[1]} and {near[2]} are only {near[0]:.0f} apart')
        im.convert('RGB').save(os.path.join(out, f'myt-{slug}.png'))
        print(f'myt-{slug}: {NAMES[slug]}, {len(cols)} colours, nearest pair {near[0]:.0f}')

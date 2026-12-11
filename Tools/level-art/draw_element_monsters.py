"""Draws the Element Monsters theme's levels (LevelSources/element-monsters), one pixel per cube.

Twenty-four made-up monsters of six elements, each on a 48 x 36 board over a pale sand. Fire: ember imp, lava crab,
flame moth, magma snail. Water: bubble jelly, wave ray, fountain seal, clam guard. Earth: pebble beetle, mud hippo,
crystal hedgehog, stone owl. Air: cloud whale, whirlwind spirit, gale hawk, dandelion puff. Lightning: spark orb, volt
eel, zap firefly, lightning lizard. Ice: frost yak, icicle bat, glacier walrus, snowflake sprite.

All of them are this project's own: drawn from simple shapes only, after no game's, cartoon's or film's creatures (no
outside artwork, no brand, logo or character, and no well-known creature's look such as an electric mouse, a lizard with
a burning tail or a toad with a plant bulb); the levels are played by measured difficulty, not in this order. The
plain crab, snail, seal, clam, beetle, hippo, hedgehog, owl, whale, eel, lizard, bat, walrus and snowflake are other
themes' levels already, so each monster's name says its element: level names stay unique.

Colours too close together merge into one when a picture is made into a level, so the script stops if any two colours
of a picture are nearer than MIN_DISTANCE (RGB).

    python3 Tools/level-art/draw_element_monsters.py LevelSources/element-monsters

The pictures are drawn 48 x 36; those whose top row and bottom row are each one colour were then made 48 x 48
by Tools/level-art/pad_to_48x48.py (six rows more above and below): run it again after drawing them.

Needs Pillow.
"""
import itertools, math, os, sys
from PIL import Image, ImageDraw

W, H = 48, 36
MIN_DISTANCE = 40
BG = '#e9e2cf'                                                             # a pale sand
WOOD, DWOOD, LWOOD = '#a0673a', '#5e3a1e', '#d8a86b'
RED, ORG, YEL, GOLD = '#c0392b', '#e9822f', '#f2c230', '#d4a017'
BLUE, LBLUE, NAVY, TEAL = '#2f6db5', '#8fbfe8', '#22325e', '#2a9d8f'
GRN, DGRN, PURP, PINK = '#3f9a52', '#1f5e33', '#7a4cc2', '#ef8fb5'
GREY, DGREY, INK, WHT, ICE = '#8f98a6', '#4f5664', '#262a33', '#ffffff', '#cfeaf7'
ORDER = ['ember-imp', 'lava-crab', 'flame-moth', 'magma-snail', 'bubble-jelly', 'wave-ray', 'fountain-seal',
         'clam-guard', 'pebble-beetle', 'mud-hippo', 'crystal-hedgehog', 'stone-owl', 'cloud-whale',
         'whirlwind-spirit', 'gale-hawk', 'dandelion-puff', 'spark-orb', 'volt-eel', 'zap-firefly', 'lightning-lizard',
         'frost-yak', 'icicle-bat', 'glacier-walrus', 'snowflake-sprite']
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
    def eye(self, x, y, white=WHT, pupil=INK):                             # a round eye, 4 x 4, looking ahead
        self.ell((x - 2, y - 2, x + 1, y + 1), white); self.rect((x - 1, y - 1, x, y), pupil)


def bolt(p, x, y, s, c):                                                   # a little zigzag of lightning
    p.line([(x, y), (x - s, y + s), (x, y + s), (x - s, y + 2 * s)], c)


# --- fire ---------------------------------------------------------------------------------------------------------
def ember_imp(p):
    p.poly([(15, 13), (17, 3), (20, 8), (24, 0), (28, 8), (31, 3), (33, 13)], ORG)   # flames for hair
    p.poly([(19, 13), (21, 7), (24, 4), (27, 7), (29, 13)], YEL)
    p.rect((17, 30, 21, 34), RED); p.rect((27, 30, 31, 34), RED)           # little feet
    p.line([(14, 20), (8, 16)], RED, 2); p.line([(34, 20), (40, 16)], RED, 2)   # waving arms
    p.circle(8, 15, 2, ORG); p.circle(40, 15, 2, ORG)                      # a spark in each hand
    p.ell((13, 9, 35, 32), RED)                                            # the round body
    p.eye(20, 18); p.eye(29, 18)
    p.arc((19, 19, 29, 27), 20, 160, INK); p.dot(26, 25, WHT)              # a grin with one fang


def lava_crab(p):
    for x0, x1 in ((12, 5), (15, 8), (33, 40), (36, 43)):                  # legs
        p.line([(x0, 24), (x1, 29), (x1, 33)], DGREY, 2)
    p.line([(13, 18), (7, 13)], DGREY, 2); p.line([(35, 18), (41, 13)], DGREY, 2)   # arms
    for cx in (6, 42):                                                     # the big claws, glowing inside
        p.circle(cx, 9, 5, DGREY); p.poly([(cx - 1, 9), (cx - 3, 3), (cx + 3, 3), (cx + 1, 9)], BG)
        p.circle(cx, 11, 1, ORG)
    p.ell((10, 13, 38, 30), DGREY)                                         # the rocky shell
    for pts in (((15, 18), (19, 22), (17, 26)), ((24, 15), (24, 20), (28, 24)), ((33, 18), (30, 23))):
        p.line(list(pts), ORG)                                             # lava in its cracks
    p.line([(20, 14), (19, 6)], DGREY); p.line([(28, 14), (29, 6)], DGREY)  # eye stalks
    p.circle(19, 5, 2, YEL); p.dot(19, 5, INK); p.circle(29, 5, 2, YEL); p.dot(29, 5, INK)


def flame_moth(p):
    for s in (-1, 1):                                                      # wings like flames
        cx = 24 + s * 2
        p.poly([(cx, 10), (cx + s * 14, 1), (cx + s * 21, 6), (cx + s * 17, 12), (cx + s * 22, 17), (cx, 18)], ORG)
        p.poly([(cx, 18), (cx + s * 18, 20), (cx + s * 20, 30), (cx + s * 12, 27), (cx + s * 8, 33), (cx, 24)], RED)
        p.poly([(cx + s * 2, 12), (cx + s * 12, 6), (cx + s * 14, 12), (cx + s * 4, 16)], YEL)
    p.ell((21, 7, 27, 33), DWOOD)                                          # the furry body
    for y in (16, 21, 26): p.line([(22, y), (26, y)], WOOD)
    p.line([(22, 8), (18, 1)], DWOOD); p.line([(26, 8), (30, 1)], DWOOD)   # feathery antennae
    p.dot(22, 10, YEL); p.dot(25, 10, YEL)                                 # glowing eyes


def magma_snail(p):
    for x, y in ((31, 3), (35, 1), (28, 0)): p.circle(x, y, 2, GREY)      # smoke
    p.ell((2, 26, 44, 35), GREY)                                           # the slimy grey foot
    p.line([(8, 27), (6, 20)], GREY); p.line([(12, 27), (12, 20)], GREY)   # eye stalks
    p.circle(6, 19, 2, GREY); p.dot(6, 19, INK); p.circle(12, 19, 2, GREY); p.dot(12, 19, INK)
    p.poly([(16, 29), (26, 7), (36, 7), (44, 29)], WOOD)                   # a volcano for a shell
    p.poly([(26, 7), (36, 7), (34, 10), (28, 10)], RED)                    # its crater
    for pts in (((29, 10), (27, 18), (29, 24)), ((33, 10), (36, 17), (35, 26))):
        p.line(list(pts), ORG, 2)                                          # lava running down
    p.dot(14, 30, INK); p.line([(13, 32), (16, 32)], INK)                  # a sleepy smile


# --- water --------------------------------------------------------------------------------------------------------
def bubble_jelly(p):
    for k, x in enumerate(range(13, 36, 5)):                               # wavy tentacles
        p.line([(x, 20), (x + (1 if k % 2 else -1), 25), (x, 30), (x + (1 if k % 2 else -1), 34)], BLUE, 2)
    p.ell((10, 2, 38, 26), LBLUE)                                          # the bell
    p.rect((10, 19, 38, 22), BLUE)                                         # its frilly rim
    for x in range(11, 38, 4): p.dot(x, 23, BLUE)
    p.eye(19, 12); p.eye(29, 12)
    p.ell((15, 15, 17, 16), PINK); p.ell((31, 15, 33, 16), PINK)           # rosy cheeks
    p.line([(23, 16), (25, 16)], INK)
    for x, y, r in ((5, 8, 2), (42, 4, 1), (43, 14, 2), (4, 22, 1)): p.ring((x - r, y - r, x + r, y + r), WHT)   # bubbles
    p.dot(15, 6, WHT); p.dot(16, 5, WHT)                                   # a shine


def wave_ray(p):
    p.poly([(24, 6), (46, 18), (38, 24), (24, 22), (10, 24), (2, 18)], TEAL)   # the wide wings
    p.line([(24, 22), (24, 30), (26, 35)], TEAL)                           # the long tail
    for x0 in (6, 30):                                                     # wave crests on its back
        p.arc((x0, 13, x0 + 6, 19), 180, 360, WHT); p.arc((x0 + 6, 13, x0 + 12, 19), 180, 360, WHT)
    p.poly([(20, 8), (22, 3), (24, 6)], TEAL); p.poly([(28, 8), (26, 3), (24, 6)], TEAL)   # head fins
    p.ell((19, 8, 29, 16), NAVY)                                           # its back
    p.eye(22, 11); p.eye(27, 11)
    for x in (10, 38): p.dot(x, 22, NAVY)


def fountain_seal(p):
    p.poly([(4, 24), (0, 18), (2, 25), (0, 32)], TEAL)                     # the tail flippers
    p.ell((2, 17, 36, 31), TEAL)                                           # the long body, lying down
    p.ell((8, 24, 34, 31), LBLUE)                                          # its pale belly
    p.poly([(18, 28), (14, 35), (22, 31)], TEAL); p.poly([(28, 28), (32, 35), (34, 29)], TEAL)   # front flippers
    p.circle(37, 18, 8, TEAL)                                              # the head
    p.eye(36, 16); p.eye(41, 16)
    p.ell((41, 19, 45, 22), PINK)                                          # the nose
    for y in (21, 23): p.line([(35, y), (39, y)], WHT); p.line([(46, y), (47, y)], WHT)   # whiskers
    p.rect((36, 2, 37, 10), LBLUE)                                         # a fountain from the top of its head
    p.arc((26, 0, 37, 12), 180, 270, LBLUE, 2); p.arc((36, 0, 47, 12), 270, 360, LBLUE, 2)
    for x, y in ((26, 9), (47, 9), (30, 3), (44, 2), (24, 13)): p.dot(x, y, WHT)   # drops


def clam_guard(p):
    p.ell((6, 2, 42, 22), PINK)                                            # the top shell, open
    for x in range(10, 40, 5): p.line([(24, 20), (x, 4 + abs(x - 24) // 3)], PURP)
    p.ell((6, 18, 42, 34), PINK)                                           # the bottom shell
    for x in range(10, 40, 5): p.line([(24, 20), (x, 32 - abs(x - 24) // 3)], PURP)
    p.ell((9, 15, 39, 25), PURP)                                           # dark inside
    p.circle(24, 20, 6, WHT)                                               # the pearl: its one big eye
    p.circle(25, 20, 3, TEAL); p.circle(25, 20, 1, INK)
    p.dot(21, 17, WHT)
    for x in (12, 36): p.line([(x, 33), (x, 35)], PURP)                    # stubby feet


# --- earth --------------------------------------------------------------------------------------------------------
def pebble_beetle(p):
    for k, x in enumerate((14, 22, 30)):                                   # legs
        p.line([(x, 26), (x - 4, 31), (x - 4, 34)], INK); p.line([(x + 4, 26), (x + 8, 31), (x + 8, 34)], INK)
    p.ell((8, 6, 42, 30), DGREY)                                           # the shell
    for x, y, r in ((15, 12, 3), (24, 10, 4), (33, 13, 3), (13, 21, 3), (21, 19, 3), (29, 21, 4), (37, 21, 2),
                    (20, 26, 2), (30, 27, 2)):
        p.circle(x, y, r, GREY)                                            # pebbles stuck all over it
    for x, y in ((26, 8), (16, 18), (35, 15)): p.dot(x, y, GRN); p.dot(x + 1, y, GRN)   # moss
    p.ell((2, 14, 12, 24), INK)                                            # the head
    p.line([(4, 15), (1, 8), (4, 5)], INK, 2)                              # its horn
    p.dot(5, 18, WHT); p.dot(9, 18, WHT)


def mud_hippo(p):
    p.ell((3, 8, 39, 32), WOOD)                                            # the big muddy body
    p.rect((7, 28, 12, 35), WOOD); p.rect((29, 28, 34, 35), WOOD)          # legs
    for x, y in ((14, 9), (22, 8), (30, 10)): p.circle(x, y, 2, DWOOD)    # rocks on its back
    for x in (10, 18, 26, 33): p.line([(x, 28), (x, 32)], DWOOD, 2)        # mud dripping
    p.ell((28, 12, 46, 30), WOOD)                                          # the head
    p.ell((36, 18, 47, 30), LWOOD)                                         # the broad snout
    p.dot(40, 21, DWOOD); p.dot(44, 21, DWOOD)                             # nostrils
    p.rect((38, 27, 39, 29), WHT); p.rect((43, 27, 44, 29), WHT)           # teeth
    p.eye(33, 15)
    p.poly([(30, 11), (31, 8), (33, 11)], WOOD)                            # an ear


def crystal_hedgehog(p):
    for k in range(9):                                                     # crystal spines
        a = math.radians(160 - k * 17)
        x0, y0 = 24 + 12 * math.cos(a), 24 - 12 * math.sin(a)
        x1, y1 = 24 + 22 * math.cos(a), 24 - 20 * math.sin(a)
        nx, ny = -math.sin(a) * 2.5, -math.cos(a) * 2.5
        p.poly([(x0 + nx, y0 + ny), (x1, y1), (x0 - nx, y0 - ny)], PURP if k % 2 else LBLUE)
    p.ell((8, 12, 40, 34), WOOD)                                           # the body
    p.rect((12, 32, 15, 35), WOOD); p.rect((32, 32, 35, 35), WOOD)         # feet
    p.ell((14, 18, 34, 34), LWOOD)                                         # its pale face and belly
    p.rect((19, 22, 20, 23), INK); p.rect((28, 22, 29, 23), INK)          # its little eyes
    p.ell((23, 26, 25, 28), INK)                                           # the little nose


def stone_owl(p):
    p.rect((8, 33, 39, 35), DGREY)                                         # the stone it sits on
    p.poly([(11, 4), (14, 0), (17, 4)], DGREY); p.poly([(31, 4), (34, 0), (37, 4)], DGREY)   # ear tufts
    p.rect((11, 4, 37, 33), GREY)                                          # a body of stone blocks
    for y in (11, 19, 26): p.line([(11, y), (37, y)], DGREY)
    for x, y0, y1 in ((24, 4, 11), (18, 11, 19), (30, 11, 19), (24, 19, 26), (17, 26, 33), (31, 26, 33)):
        p.line([(x, y0), (x, y1)], DGREY)
    for cx in (18, 30): p.circle(cx, 11, 5, DGREY); p.circle(cx, 11, 3, YEL); p.dot(cx, 11, INK)   # glowing eyes
    p.poly([(22, 15), (26, 15), (24, 19)], DGREY)                          # the beak
    for x, y in ((12, 5), (13, 5), (35, 20), (36, 20), (36, 21), (14, 30), (15, 30)): p.dot(x, y, GRN)   # moss


# --- air ----------------------------------------------------------------------------------------------------------
def cloud_whale(p):
    for x, y, r in ((12, 18, 8), (20, 13, 8), (30, 13, 8), (37, 18, 7), (24, 21, 10)):
        p.circle(x, y, r, WHT)                                             # a whale made of cloud
    p.ell((6, 20, 42, 30), LBLUE)                                          # its shaded belly
    p.poly([(4, 16), (0, 9), (3, 17), (0, 23)], WHT)                       # the tail flukes
    p.poly([(4, 15), (8, 14), (8, 22), (4, 21)], WHT)
    p.eye(36, 17)
    p.ell((38, 21, 40, 22), PINK)
    p.line([(29, 4), (29, 1)], LBLUE); p.line([(27, 2), (25, 0)], LBLUE); p.line([(31, 2), (33, 0)], LBLUE)   # a puff of air
    for y in (32, 34): p.line([(10 + (y - 32) * 3, y), (22 + (y - 32) * 3, y)], LBLUE)   # breezes


def whirlwind_spirit(p):
    for k, (y, w) in enumerate(((6, 16), (11, 13), (16, 10), (21, 7), (26, 5), (31, 3))):   # a funnel of wind
        cx = 24 + (k % 2) * 2 - 1
        p.ell((cx - w, y - 3, cx + w, y + 3), LBLUE if k % 2 else GREY)
    p.line([(24, 34), (23, 35)], GREY)
    p.eye(20, 7, WHT); p.eye(28, 7, WHT)                                   # a face in the top of the funnel
    p.arc((21, 7, 27, 11), 20, 160, INK)
    for x, y in ((5, 6), (43, 13), (6, 24), (41, 28)):                     # leaves caught in the wind
        p.ell((x - 2, y - 1, x + 2, y + 1), GRN)


def gale_hawk(p):
    p.poly([(24, 14), (2, 4), (6, 10), (2, 12), (8, 16), (4, 20), (22, 22)], NAVY)   # the wings
    p.poly([(24, 14), (46, 4), (42, 10), (46, 12), (40, 16), (44, 20), (26, 22)], NAVY)
    for x0, s in ((8, 1), (40, -1)):                                       # wind swirls on its feathers
        p.arc((x0 - 3, 9, x0 + 3, 15), 0, 270, WHT) if s > 0 else p.arc((x0 - 3, 9, x0 + 3, 15), 270, 180, WHT)
    p.ell((19, 12, 29, 30), NAVY)                                          # the body
    p.ell((21, 17, 27, 28), LBLUE)                                         # its pale breast
    p.poly([(20, 30), (24, 35), (28, 30)], NAVY)                           # the tail
    p.circle(24, 10, 5, NAVY)                                              # the head
    p.poly([(23, 12), (25, 12), (24, 16)], YEL)                            # the beak
    p.eye(22, 9, YEL); p.eye(27, 9, YEL)


def dandelion_puff(p):
    for k in range(16):                                                    # the fluffy seed head
        a = k * math.pi / 8
        p.line([(24, 14), (24 + 11 * math.cos(a), 14 + 11 * math.sin(a))], GREY)
    p.circle(24, 14, 8, WHT)
    for k in range(16):
        a = k * math.pi / 8; p.circle(round(24 + 12 * math.cos(a)), round(14 + 12 * math.sin(a)), 1, WHT)
    p.eye(21, 13); p.eye(28, 13)
    p.ell((18, 16, 19, 17), PINK); p.ell((29, 16, 30, 17), PINK)
    p.line([(21, 25), (19, 34)], GRN, 2); p.line([(27, 25), (29, 34)], GRN, 2)   # stalks for legs
    p.ell((15, 32, 21, 35), GRN); p.ell((27, 32, 33, 35), GRN)            # leaf feet
    for x, y in ((41, 3), (44, 8), (5, 26), (40, 24)):                     # seeds blowing away
        p.line([(x, y), (x + 1, y + 2)], GREY); p.dot(x, y, WHT)


# --- lightning ----------------------------------------------------------------------------------------------------
def spark_orb(p):
    for k in range(8):                                                     # bolts sparking all round
        a = k * math.pi / 4 + 0.3
        x0, y0 = 24 + 11 * math.cos(a), 18 + 11 * math.sin(a)
        x1, y1 = 24 + 17 * math.cos(a), 18 + 16 * math.sin(a)
        mx, my = (x0 + x1) / 2 + 2 * math.sin(a), (y0 + y1) / 2 - 2 * math.cos(a)
        p.line([(x0, y0), (mx, my), (x1, y1)], GOLD, 2)
    p.circle(24, 18, 11, GOLD)                                             # the floating orb
    p.circle(24, 18, 9, YEL)
    p.eye(21, 16); p.eye(28, 16)
    p.arc((20, 17, 28, 24), 20, 160, INK)
    p.ell((17, 10, 20, 12), WHT)                                           # a shine


def volt_eel(p):
    pts = [(2, 26), (8, 30), (14, 28), (20, 22), (26, 18), (32, 20), (36, 14)]   # the long wriggling body
    p.line(pts, NAVY, 7)
    for (x0, y0), (x1, y1) in zip(pts, pts[1:]):                            # a zigzag of lightning along it
        p.line([(x0, y0), ((x0 + x1) // 2, (y0 + y1) // 2 - 2), (x1, y1)], YEL)
    p.ell((32, 4, 46, 16), NAVY)                                           # the head
    p.poly([(36, 4), (38, 0), (41, 4)], YEL)                               # a fin like a bolt
    p.eye(41, 9)
    p.line([(42, 13), (45, 13)], WHT)                                      # its grin
    bolt(p, 10, 6, 3, YEL); bolt(p, 20, 4, 3, YEL); bolt(p, 30, 26, 3, YEL)   # sparks in the water
    p.ring((3, 3, 7, 7), LBLUE); p.ring((14, 30, 17, 33), LBLUE)          # bubbles


def zap_firefly(p):
    for x, y in ((6, 6), (40, 4), (4, 28), (43, 30)): bolt(p, x, y, 2, YEL)    # little zaps
    p.ell((8, 6, 24, 16), LBLUE); p.ell((24, 6, 40, 16), LBLUE)            # the see-through wings
    p.line([(16, 9), (22, 13)], WHT); p.line([(32, 9), (26, 13)], WHT)
    p.ell((18, 10, 30, 30), DGREY)                                         # the body
    p.ell((17, 20, 31, 34), YEL)                                           # its glowing tail
    p.ell((20, 23, 28, 31), WHT)
    p.circle(24, 9, 5, DGREY)                                              # the head
    p.line([(22, 4), (18, 0)], DGREY); p.line([(26, 4), (30, 0)], DGREY)   # antennae
    p.dot(18, 0, YEL); p.dot(30, 0, YEL)
    p.eye(22, 9, YEL); p.eye(27, 9, YEL)


def lightning_lizard(p):
    p.line([(10, 24), (6, 20), (8, 16), (3, 12)], TEAL, 3)                # a tail bent like a bolt
    p.poly([(2, 12), (5, 6), (6, 13)], YEL)
    p.rect((14, 28, 17, 34), TEAL); p.rect((26, 28, 29, 34), TEAL)         # legs
    p.ell((10, 18, 34, 30), TEAL)                                          # the body
    for x in (15, 21, 27): p.poly([(x, 19), (x + 2, 15), (x + 4, 19)], YEL)   # spikes down its back
    p.poly([(30, 6), (36, 2), (35, 7), (44, 4), (40, 10), (46, 14), (39, 16), (42, 22), (34, 19), (30, 22)], YEL)   # the zigzag frill
    p.ell((30, 9, 44, 21), TEAL)                                           # the head
    p.eye(38, 13)
    p.line([(39, 18), (43, 18)], INK)
    p.line([(44, 16), (47, 15)], WHT)                                      # a crackle from its mouth


# --- ice ----------------------------------------------------------------------------------------------------------
def frost_yak(p):
    p.ell((6, 8, 40, 32), WHT)                                             # the shaggy white coat
    for x in range(9, 39, 4): p.line([(x, 28), (x + 1, 33)], WHT, 2)       # long fur hanging down
    for x in (12, 20, 28, 35): p.poly([(x - 1, 30), (x + 1, 30), (x, 35)], LBLUE)   # icicles in its fur
    p.ell((28, 8, 44, 26), ICE)                                            # the head
    p.ell((26, 6, 40, 14), WHT)                                            # its fringe
    p.line([(28, 9), (24, 4), (26, 0)], GREY, 2); p.line([(40, 10), (45, 6), (44, 1)], GREY, 2)   # the horns
    p.eye(36, 16, WHT, NAVY)
    p.ell((38, 21, 43, 25), LBLUE); p.dot(39, 23, NAVY); p.dot(42, 23, NAVY)   # its frosty nose
    for x, y in ((4, 4), (18, 2), (46, 30), (2, 30)): p.dot(x, y, LBLUE)  # snowflakes


def icicle_bat(p):
    for s in (-1, 1):                                                      # the wings, edged with icicles
        p.poly([(24, 10), (24 + s * 22, 3), (24 + s * 23, 14), (24 + s * 18, 18), (24 + s * 12, 16), (24 + s * 6, 20)], LBLUE)
        for k, x in enumerate((8, 13, 19)):
            xx = 24 + s * (24 - x)
            p.poly([(xx - 1, 16 + k % 2), (xx + 1, 16 + k % 2), (xx, 26 - k * 2)], ICE)
    p.ell((18, 8, 30, 26), NAVY)                                           # the body
    p.poly([(19, 10), (19, 3), (23, 8)], NAVY); p.poly([(29, 10), (29, 3), (25, 8)], NAVY)   # pointed ears
    p.eye(22, 13); p.eye(27, 13)
    p.dot(23, 18, WHT); p.dot(25, 18, WHT)                                 # little fangs
    for x in (21, 27): p.line([(x, 26), (x, 29)], NAVY)                    # feet
    for x in (8, 36, 24): p.poly([(x - 1, 31), (x + 1, 31), (x, 35)], ICE) # icicles dripping below


def glacier_walrus(p):
    p.poly([(4, 34), (6, 20), (14, 10), (28, 6), (40, 12), (44, 24), (42, 34)], ICE)   # a body like a block of ice
    p.line([(14, 10), (18, 34)], LBLUE); p.line([(28, 6), (30, 18)], LBLUE); p.line([(40, 12), (36, 24)], LBLUE)  # facets
    p.poly([(2, 34), (8, 28), (10, 34)], LBLUE); p.poly([(46, 34), (40, 28), (38, 34)], LBLUE)   # flippers
    p.eye(20, 15); p.eye(32, 15)
    p.ell((20, 18, 32, 25), LBLUE)                                         # the whiskered muzzle
    for y in (20, 22): p.line([(16, y), (21, y)], GREY); p.line([(31, y), (36, y)], GREY)
    p.rect((22, 24, 23, 32), WHT); p.rect((29, 24, 30, 32), WHT)           # long tusks
    p.dot(26, 19, INK)


def snowflake_sprite(p):
    for k in range(6):                                                     # six arms of a snowflake
        a = k * math.pi / 3 + math.pi / 6
        x1, y1 = 24 + 17 * math.cos(a), 18 + 16 * math.sin(a)
        p.line([(24, 18), (x1, y1)], LBLUE, 2)
        for t in (0.55, 0.8):                                              # with little branches
            bx, by = 24 + 17 * t * math.cos(a), 18 + 16 * t * math.sin(a)
            for da in (0.6, -0.6):
                p.line([(bx, by), (bx + 4 * math.cos(a + da), by + 4 * math.sin(a + da))], LBLUE)
        p.circle(round(x1), round(y1), 1, WHT)
    p.circle(24, 18, 8, WHT)                                               # the round face in the middle
    p.eye(21, 17, LBLUE); p.eye(28, 17, LBLUE)
    p.ell((18, 20, 19, 21), PINK); p.ell((29, 20, 30, 21), PINK)
    p.arc((22, 19, 26, 23), 20, 160, INK)


DRAW = {s: globals()[s.replace('-', '_')] for s in ORDER}


if __name__ == '__main__':
    out = sys.argv[1]
    os.makedirs(out, exist_ok=True)
    for slug in ORDER:
        p = Pic(); DRAW[slug](p); im = p.im
        cols = sorted({c[:3] for c in im.get_flattened_data()})
        near = min(((math.dist(a, b), a, b) for a, b in itertools.combinations(cols, 2)), default=(999, None, None))
        if near[0] < MIN_DISTANCE: sys.exit(f'{slug}: colours {near[1]} and {near[2]} are only {near[0]:.0f} apart')
        im.convert('RGB').save(os.path.join(out, f'elm-{slug}.png'))
        print(f'elm-{slug}: {NAMES[slug]}, {len(cols)} colours, nearest pair {near[0]:.0f}')

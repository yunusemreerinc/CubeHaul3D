"""Draws the Halloween theme's levels (LevelSources/halloween), one pixel per cube.

Twelve Halloween sights, each on a 48 x 36 board of a purple night over dark ground: candy, ghost, bat, witch hat,
jack-o'-lantern, spider web, candle, cauldron, black cat, broomstick, owl and haunted house, from the plainest to the
busiest. Drawn from simple shapes only (no outside artwork). The colours are kept well apart so that none of them
merges into another when the picture is made into a level.

Twelve more were added later (Skeleton, Candy Corn, Tombstone, Mummy, Magic Potion, Pumpkin Patch, Vampire Cape, Raven,
Scarecrow, Monster Mask, Spell Book and Treat Bag), placed among the first ones by difficulty, so that the theme is 24.

    python3 Tools/level-art/draw_halloween.py LevelSources/halloween

The pictures are drawn 48 x 36; those whose top row and bottom row are each one colour were then made 48 x 48
by Tools/level-art/pad_to_48x48.py (six rows more above and below): run it again after drawing them.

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


# The Halloween sights added later.
BONE, BANDAGE, STONE, STRAW, TEAL = '#ece6d2', '#d8cfb4', '#8f8aa3', '#e8c35a', '#2ec4b6'


def candy_corn(p):
    p.poly([(24, 4), (36, 30), (12, 30)], WHT)                         # the white tip
    p.poly([(18.5, 16), (29.5, 16), (34, 26), (14, 26)], ORG)          # the orange middle
    p.poly([(14, 26), (34, 26), (36, 30), (12, 30)], YEL)              # the yellow base
    p.d.pieslice((12, 26, 36, 34), 0, 180, fill=rgb(YEL))


def tombstone(p):
    p.d.rounded_rectangle((14, 6, 34, 33), radius=8, fill=rgb(STONE))  # the stone
    p.rect((20, 12, 28, 13), INK); p.rect((23, 9, 24, 18), INK)        # a cross carved on it
    for y in (22, 25): p.rect((18, y, 30, y), INK)                     # words
    p.ell((8, 28, 16, 33), GRN); p.ell((32, 29, 40, 33), GRN)          # grass tufts


def magic_potion(p):
    p.rect((21, 4, 26, 12), PUR); p.rect((20, 2, 27, 4), BRN)          # the neck and cork
    p.ell((11, 11, 36, 34), PUR)                                       # the round bottle
    p.d.chord((13, 13, 34, 32), 0, 180, fill=rgb(GRN))                 # the glowing potion
    for (x, y) in ((18, 25), (26, 27), (22, 22)): p.ell((x, y, x + 2, y + 2), WHT)  # bubbles
    p.ell((15, 14, 18, 18), WHT)                                       # a shine


def treat_bag(p):
    p.poly([(12, 12), (36, 12), (38, 33), (10, 33)], ORG)              # the bag
    p.d.arc((16, 2, 32, 20), 180, 360, fill=rgb(BRN), width=2)         # its handle
    p.poly([(18, 20), (22, 20), (20, 24)], INK); p.poly([(26, 20), (30, 20), (28, 24)], INK)  # a pumpkin face
    p.poly([(17, 27), (31, 27), (28, 30), (20, 30)], INK)
    for (x, c) in ((14, RED), (22, YEL), (30, GRN)): p.ell((x, 8, x + 4, 13), c)  # sweets on top


def raven(p):
    p.ell((-6, 2, 18, 26), MOON)                                       # the moon
    p.rect((4, 27, 44, 28), BRN)                                       # a branch
    p.ell((16, 10, 34, 26), INK)                                       # the bird
    p.ell((28, 6, 38, 15), INK)                                        # head
    p.poly([(37, 10), (44, 12), (37, 13)], STONE)                      # beak
    p.poly([(16, 18), (8, 24), (18, 24)], INK)                         # tail
    p.rect((33, 9, 34, 10), YEL)                                       # eye
    p.rect((22, 26, 23, 27), YEL); p.rect((27, 26, 28, 27), YEL)       # feet


def skeleton(p):
    p.ell((18, 2, 30, 12), BONE)                                       # skull
    p.rect((20, 6, 22, 8), INK); p.rect((26, 6, 28, 8), INK); p.rect((22, 10, 26, 10), INK)
    p.rect((23, 12, 24, 22), BONE)                                     # spine
    for y in (14, 17, 20): p.rect((18, y, 29, y), BONE)                # ribs
    p.line([(18, 14), (12, 22)], BONE, 2); p.line([(29, 14), (36, 8)], BONE, 2)  # arms, one waving
    p.rect((19, 22, 28, 24), BONE)                                     # hips
    p.line([(20, 24), (18, 33)], BONE, 2); p.line([(27, 24), (30, 33)], BONE, 2)  # legs


def mummy(p):
    p.d.rounded_rectangle((15, 4, 33, 33), radius=6, fill=rgb(BANDAGE))
    for y in range(7, 33, 4): p.line([(15, y), (33, y + 2)], BONE)     # the wrappings
    p.rect((19, 11, 29, 14), INK)                                      # the eye slit
    p.rect((20, 12, 21, 13), YEL); p.rect((26, 12, 27, 13), YEL)       # glowing eyes
    p.line([(15, 16), (6, 14)], BANDAGE, 3); p.line([(33, 16), (42, 14)], BANDAGE, 3)  # arms out
    p.line([(33, 28), (38, 34)], BONE)                                 # a loose bandage


def scarecrow(p):
    p.rect((23, 8, 24, 33), BRN); p.rect((8, 13, 40, 14), BRN)         # the cross of poles
    p.rect((16, 12, 32, 24), RED)                                      # the shirt
    for x in (19, 27): p.rect((x, 12, x, 24), DORG)                    # plaid
    p.rect((16, 18, 32, 18), DORG)
    p.ell((18, 3, 29, 13), STRAW)                                      # the sack head
    p.rect((21, 7, 22, 8), INK); p.rect((25, 7, 26, 8), INK); p.rect((21, 10, 26, 10), INK)
    p.poly([(15, 4), (32, 4), (28, 0), (19, 0)], BRN)                  # the hat
    for x in (10, 13, 35, 38): p.rect((x, 15, x, 17), STRAW)           # straw from the sleeves
    p.rect((17, 25, 30, 27), STRAW)


def pumpkin_patch(p):
    for (x, y, r) in ((4, 24, 5), (16, 22, 7), (32, 23, 6), (42, 26, 4)):  # pumpkins on the hill
        p.ell((x - r - 2, y - r + 2, x + r + 2, y + r + 2), ORG)
        p.line([(x, y - r + 3), (x, y + r + 1)], DORG)
        p.rect((x - 1, y - r, x, y - r + 2), GRN)
    p.d.arc((20, 6, 40, 22), 200, 330, fill=rgb(GRN), width=1)         # curly vines
    p.d.arc((0, 8, 14, 22), 220, 340, fill=rgb(GRN), width=1)
    p.ell((36, 3, 44, 11), MOON)


def vampire_cape(p):
    p.poly([(24, 4), (6, 34), (42, 34)], INK)                          # the black cape
    p.poly([(24, 8), (13, 33), (35, 33)], RED)                         # its red lining
    p.poly([(14, 4), (24, 10), (34, 4), (30, 12), (18, 12)], INK)      # the high collar
    p.ell((21, 9, 27, 13), STONE)                                      # the clasp
    p.rect((23, 10, 24, 11), YEL)


def spell_book(p):
    p.poly([(6, 10), (24, 14), (24, 34), (6, 30)], PUR)                # the open book
    p.poly([(42, 10), (24, 14), (24, 34), (42, 30)], PUR)
    p.poly([(8, 11), (23, 15), (23, 32), (8, 28)], BONE); p.poly([(40, 11), (25, 15), (25, 32), (40, 28)], BONE)  # pages
    for y in (18, 22, 26): p.line([(10, y - 2), (21, y + 1)], STONE); p.line([(27, y + 1), (38, y - 2)], STONE)  # spells
    p.poly([(32, 18), (35, 18), (33.5, 15)], GRN)                      # a rune
    for (x, y) in ((14, 4), (24, 2), (34, 5), (20, 8), (29, 9)): p.rect((x, y, x, y + 1), YEL)  # magic sparks
    p.rect((23, 14, 25, 34), INK)                                      # the spine


def monster_mask(p):
    p.d.rounded_rectangle((12, 4, 36, 32), radius=5, fill=rgb(GRN))    # the green face
    p.rect((12, 4, 36, 9), INK)                                        # flat black hair
    for x in range(13, 36, 4): p.rect((x, 9, x + 1, 11), INK)
    p.rect((16, 14, 21, 18), WHT); p.rect((27, 14, 32, 18), WHT)       # eyes
    p.rect((18, 15, 19, 17), INK); p.rect((29, 15, 30, 17), INK)
    p.rect((17, 25, 31, 26), INK)                                      # the stitched mouth
    for x in range(18, 31, 3): p.rect((x, 24, x, 27), INK)
    p.rect((8, 18, 11, 22), STONE); p.rect((37, 18, 40, 22), STONE)    # the bolts
    p.rect((23, 19, 25, 22), TEAL)                                     # a scar


ORDER += ['skeleton', 'mummy', 'tombstone', 'scarecrow', 'candy-corn', 'magic-potion', 'treat-bag', 'raven',
          'pumpkin-patch', 'vampire-cape', 'spell-book', 'monster-mask']
NAMES.update({n: ' '.join(w.capitalize() for w in n.split('-')) for n in ORDER[12:]})
DRAW.update({n: globals()[n.replace('-', '_')] for n in ORDER[12:]})


if __name__ == '__main__':
    out = sys.argv[1]
    os.makedirs(out, exist_ok=True)
    for name in ORDER:
        p = Pic()
        DRAW[name](p)
        p.im.save(os.path.join(out, f'halloween-{name}.png'))
        print(f'halloween-{name}: {NAMES[name]}, {len(set(p.im.get_flattened_data()))} colours')

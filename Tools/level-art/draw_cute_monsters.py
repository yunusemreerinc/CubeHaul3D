"""Draws the Cute Monsters theme's levels (LevelSources/cute-monsters), one pixel per cube.

Twenty-four friendly made-up monsters, each on a 48 x 36 board over a pale lime: a fuzzy one, a gumdrop, a buck-toothed
one, a three-eyed one, a little horned one, a striped one, a polka-dot one, a noodle-armed one, an antenna one, a pom-pom
one, a tiny-winged one, a sock, one under the bed, one in the closet, a puddle, a lanky one, one hugging a heart, a
grumpy one, a sleepy one, a bubblegum one, one with a flower crown, a shy one, a spiky one and a patchwork one.

All of them are this project's own: drawn from simple shapes only, after no game's, cartoon's, film's or toy's monsters
(no outside artwork, no brand, logo or character, and no well-known monster's look such as a green one-eyed ball, a blue
furry cookie eater, a big blue spotted one, a box with a jagged mouth or a grey forest spirit with a leaf); the levels
are played by measured difficulty, not in this order. The emojis' alien monster and Halloween's monster mask are other
levels already, so every name here says what kind of monster it is: level names stay unique.

Colours too close together merge into one when a picture is made into a level, so the script stops if any two colours
of a picture are nearer than MIN_DISTANCE (RGB).

    python3 Tools/level-art/draw_cute_monsters.py LevelSources/cute-monsters

The pictures are drawn 48 x 36; those whose top row and bottom row are each one colour were then made 48 x 48
by Tools/level-art/pad_to_48x48.py (six rows more above and below): run it again after drawing them.

Needs Pillow.
"""
import itertools, math, os, sys
from PIL import Image, ImageDraw

W, H = 48, 36
MIN_DISTANCE = 40
BG = '#ecf6c8'                                                             # a pale lime
WOOD, DWOOD = '#a0673a', '#5e3a1e'
RED, CORAL, ORG, YEL = '#d9483b', '#f07a6a', '#f08a32', '#f5c938'
BLUE, LBLUE, NAVY, SLATE = '#3d7fd0', '#96c8f0', '#26335e', '#7b8db5'
TEAL, DTEAL, GRN, DGRN, LGRN = '#2fa69a', '#1d6b63', '#4aa84f', '#2a6b35', '#9fd88a'
PURP, LPURP, PINK, DPINK = '#8a4fd0', '#c39be8', '#ef7fb0', '#c2457e'
INK, WHT = '#262a33', '#ffffff'
ORDER = ['fuzzy-monster', 'gumdrop-monster', 'buck-toothed-monster', 'three-eyed-monster', 'little-horned-monster',
         'striped-monster', 'polka-dot-monster', 'noodle-armed-monster', 'antenna-monster', 'pom-pom-monster',
         'tiny-winged-monster', 'sock-monster', 'under-the-bed-monster', 'closet-monster', 'puddle-monster',
         'lanky-monster', 'heart-hugging-monster', 'grumpy-monster', 'sleepy-monster', 'bubblegum-monster',
         'flower-crown-monster', 'shy-monster', 'spiky-monster', 'patchwork-monster']
NAMES = {'fuzzy-monster': 'Fuzzy Monster', 'gumdrop-monster': 'Gumdrop Monster',
         'buck-toothed-monster': 'Buck-Toothed Monster', 'three-eyed-monster': 'Three-Eyed Monster',
         'little-horned-monster': 'Little Horned Monster', 'striped-monster': 'Striped Monster',
         'polka-dot-monster': 'Polka-Dot Monster', 'noodle-armed-monster': 'Noodle-Armed Monster',
         'antenna-monster': 'Antenna Monster', 'pom-pom-monster': 'Pom-Pom Monster',
         'tiny-winged-monster': 'Tiny-Winged Monster', 'sock-monster': 'Sock Monster',
         'under-the-bed-monster': 'Under-the-Bed Monster', 'closet-monster': 'Closet Monster',
         'puddle-monster': 'Puddle Monster', 'lanky-monster': 'Lanky Monster',
         'heart-hugging-monster': 'Heart-Hugging Monster', 'grumpy-monster': 'Grumpy Monster',
         'sleepy-monster': 'Sleepy Monster', 'bubblegum-monster': 'Bubblegum Monster',
         'flower-crown-monster': 'Flower-Crown Monster', 'shy-monster': 'Shy Monster',
         'spiky-monster': 'Spiky Monster', 'patchwork-monster': 'Patchwork Monster'}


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
    def chord(self, box, a, b, c): self.d.chord(box, a, b, fill=rgb(c))
    def dot(self, x, y, c): self.d.point((x, y), fill=rgb(c))
    def circle(self, x, y, r, c): self.ell((x - r, y - r, x + r, y + r), c)
    def eye(self, x, y, white=WHT, pupil=INK):                             # a round eye, 4 x 4, looking ahead
        self.ell((x - 2, y - 2, x + 1, y + 1), white); self.rect((x - 1, y - 1, x, y), pupil)
    def big_eye(self, x, y, r=3):                                          # a big round eye with a shine
        self.circle(x, y, r, WHT); self.circle(x, y + 1, max(1, r // 2), INK); self.dot(x - 1, y, WHT)
    def smile(self, x0, y0, x1, y1, c=INK): self.arc((x0, y0, x1, y1), 20, 160, c)


def star(p, cx, cy, rx, ry, n, d, c):                                      # a ring of points: fur or soft spikes
    pts = []
    for i in range(2 * n):
        a = i * math.pi / n
        k = 0 if i % 2 == 0 else d
        pts.append((cx + (rx - k) * math.cos(a), cy + (ry - k) * math.sin(a)))
    p.poly(pts, c)


def fur(p, cx, cy, rx, ry, c): star(p, cx, cy, rx, ry, 22, 2, c)


def zed(p, x, y, s, c):                                                    # a letter Z, for snoring
    p.line([(x, y), (x + s, y), (x, y + s), (x + s, y + s)], c)


def fuzzy_monster(p):
    p.ell((16, 29, 22, 35), LPURP); p.ell((26, 29, 32, 35), LPURP)         # feet
    p.poly([(15, 9), (12, 1), (19, 5)], LPURP); p.poly([(33, 9), (36, 1), (29, 5)], LPURP)   # little horns
    p.line([(11, 19), (4, 13)], PURP, 2); p.line([(37, 19), (44, 13)], PURP, 2)   # waving arms
    fur(p, 24, 18, 15, 14, PURP)                                           # the fuzzy body
    p.ell((18, 23, 30, 31), LPURP)                                         # its belly
    p.big_eye(24, 11, 5)                                                   # one big eye
    p.smile(19, 15, 29, 23)


def gumdrop_monster(p):
    p.ell((9, 3, 39, 49), GRN)                                             # a soft green dome
    p.ell((3, 27, 45, 35), GRN)                                            # sitting in its own puddle
    p.ell((13, 7, 18, 14), LGRN)                                           # a shine
    for x, y in ((31, 9), (35, 17), (12, 22), (38, 28)): p.circle(x, y, 1, LGRN)   # sugar
    p.big_eye(19, 16); p.big_eye(29, 16)
    p.smile(19, 18, 29, 26)
    p.ell((23, 24, 26, 27), PINK)                                          # a little tongue


def buck_toothed_monster(p):
    p.poly([(16, 8), (14, 1), (20, 6)], YEL); p.poly([(32, 8), (34, 1), (28, 6)], YEL)   # nubby horns
    p.ell((15, 30, 22, 35), ORG); p.ell((26, 30, 33, 35), ORG)             # feet
    p.line([(13, 20), (7, 26)], ORG, 2); p.line([(35, 20), (41, 26)], ORG, 2)   # arms
    p.ell((12, 4, 36, 33), ORG)                                            # the egg-shaped body
    for x, y, r in ((16, 25, 2), (33, 12, 1), (31, 27, 2), (15, 14, 1)): p.circle(x, y, r, YEL)   # spots
    p.eye(20, 13); p.eye(29, 13)
    p.smile(17, 14, 31, 22)
    p.rect((22, 21, 23, 24), WHT); p.rect((25, 21, 26, 24), WHT)           # two big front teeth


def three_eyed_monster(p):
    p.line([(12, 21), (5, 13), (4, 8)], BLUE, 2); p.line([(36, 21), (43, 13), (44, 8)], BLUE, 2)   # arms up
    p.circle(4, 7, 2, BLUE); p.circle(44, 7, 2, BLUE)
    p.ell((10, 13, 38, 37), BLUE)                                          # a pear-shaped body
    p.ell((13, 2, 35, 24), BLUE)
    p.ell((17, 23, 31, 35), LBLUE)                                         # its belly
    for x in (17, 24, 31): p.circle(x, 10, 3, WHT); p.rect((x - 1, 10, x, 11), INK)   # three eyes in a row
    p.smile(19, 13, 29, 20)


def little_horned_monster(p):
    p.line([(34, 26), (41, 24), (43, 18)], CORAL, 2); p.circle(43, 16, 2, RED)   # a tufted tail
    p.ell((15, 30, 21, 35), RED); p.ell((27, 30, 33, 35), RED)             # feet
    p.ell((11, 6, 37, 32), CORAL)                                          # the round body
    p.poly([(15, 10), (12, 2), (19, 7)], WHT); p.poly([(33, 10), (36, 2), (29, 7)], WHT)   # two little horns
    p.eye(19, 16); p.eye(29, 16)
    p.ell((14, 19, 16, 20), RED); p.ell((32, 19, 34, 20), RED)             # rosy cheeks
    p.smile(19, 18, 29, 25)
    p.dot(21, 24, WHT); p.dot(21, 25, WHT)                                 # one tiny fang


def striped_monster(p):
    p.line([(17, 12), (9, 20), (8, 30)], YEL, 2); p.line([(31, 12), (39, 20), (40, 30)], YEL, 2)   # long arms
    p.circle(8, 31, 2, ORG); p.circle(40, 31, 2, ORG)
    p.rect((19, 30, 21, 35), ORG); p.rect((27, 30, 29, 35), ORG)           # legs
    p.rrect((16, 2, 32, 31), 7, YEL)                                       # a tall body
    p.rect((16, 18, 32, 19), ORG); p.rect((16, 22, 32, 23), ORG); p.rect((18, 26, 30, 27), ORG)   # stripes
    p.eye(21, 8); p.eye(28, 8)
    p.rrect((19, 11, 29, 15), 2, INK)                                      # a wide open grin
    p.rect((21, 11, 22, 12), WHT); p.rect((26, 11, 27, 12), WHT)


def polka_dot_monster(p):
    p.circle(13, 9, 4, DPINK); p.circle(35, 9, 4, DPINK)                   # round ears
    p.ell((14, 30, 21, 35), DPINK); p.ell((27, 30, 34, 35), DPINK)         # feet
    p.ell((10, 6, 38, 33), PINK)                                           # the round body
    for x, y, r in ((14, 22, 2), (34, 23, 2), (29, 29, 1), (18, 29, 1), (35, 15, 1), (13, 15, 1)):
        p.circle(x, y, r, DPINK)                                           # polka dots
    p.eye(20, 15); p.eye(29, 15)
    p.smile(19, 16, 29, 24)


def noodle_armed_monster(p):
    for s in (-1, 1):                                                      # two long wavy arms
        pts = [(24 + s * (8 + t), 20 - t * 0.5 + 2.5 * math.sin(t * 0.9)) for t in range(0, 15)]
        p.line(pts, TEAL, 2)
        p.circle(round(pts[-1][0]), round(pts[-1][1]), 2, TEAL)
    p.ell((17, 30, 22, 35), DTEAL); p.ell((26, 30, 31, 35), DTEAL)         # feet
    p.line([(24, 9), (21, 3)], DTEAL); p.line([(24, 9), (27, 3)], DTEAL)   # a tuft of hair
    p.ell((14, 8, 34, 32), TEAL)                                           # the round body
    p.circle(20, 16, 3, WHT); p.rect((20, 16, 21, 17), INK)
    p.circle(28, 16, 3, WHT); p.rect((28, 16, 29, 17), INK)
    p.ell((22, 22, 26, 26), DTEAL)                                         # a little "oh" of a mouth


def antenna_monster(p):
    for x in (13, 19, 28, 34): p.rect((x, 30, x + 1, 35), DGRN)            # four short legs
    p.line([(18, 11), (14, 3)], DGRN); p.line([(30, 11), (34, 3)], DGRN)   # antennae
    p.circle(14, 2, 2, YEL); p.circle(34, 2, 2, YEL)                       # glowing at the tips
    p.rrect((10, 10, 38, 32), 7, GRN)                                      # a boxy body
    p.circle(19, 18, 4, WHT); p.circle(20, 19, 2, INK)
    p.circle(29, 18, 4, WHT); p.circle(30, 19, 2, INK)
    p.smile(20, 22, 28, 29)


def pom_pom_monster(p):
    fur(p, 24, 21, 14, 12, ORG)                                            # a fuzzy ball
    p.ell((14, 30, 21, 35), BLUE); p.ell((27, 30, 34, 35), BLUE)           # boots
    p.chord((13, 3, 35, 23), 180, 360, BLUE)                               # a knitted hat
    p.rect((13, 11, 35, 13), WHT)                                          # its brim
    p.circle(24, 2, 2, WHT)                                                # and its pom-pom
    p.eye(20, 18); p.eye(29, 18)
    p.smile(20, 19, 28, 26)


def tiny_winged_monster(p):
    for s in (-1, 1):                                                      # two tiny wings, flapping
        p.poly([(24 + s * 10, 14), (24 + s * 19, 6), (24 + s * 17, 12), (24 + s * 21, 14), (24 + s * 16, 17),
                (24 + s * 19, 21), (24 + s * 10, 20)], PURP)
    p.line([(20, 27), (20, 32)], PURP, 2); p.line([(28, 27), (28, 32)], PURP, 2)   # little legs
    p.ell((14, 6, 34, 28), LPURP)                                          # the round body
    p.arc((21, 2, 27, 8), 180, 360, PURP)                                  # a curl of hair
    p.eye(21, 15); p.eye(28, 15)
    p.smile(20, 16, 28, 23)
    for x in (5, 43): p.line([(x, 27), (x, 31)], PURP)                     # whoosh


def sock_monster(p):
    p.rrect((12, 1, 26, 29), 3, RED)                                       # the leg of a sock
    p.rrect((12, 16, 42, 30), 6, RED)                                      # and its foot
    p.rect((12, 1, 26, 3), WHT); p.rect((12, 6, 26, 7), WHT)               # a striped cuff
    p.chord((30, 16, 42, 30), 270, 90, YEL)                                # a darned toe
    p.rrect((12, 25, 18, 30), 3, YEL)                                      # and heel
    for x in (20, 28): p.circle(x, 20, 2, NAVY); p.dot(x, 20, WHT)         # button eyes
    p.arc((30, 19, 40, 27), 30, 150, NAVY)                                 # a smile at the toe


def under_the_bed_monster(p):
    p.rect((5, 18, 42, 32), NAVY)                                          # the dark under the bed
    p.rect((1, 2, 5, 34), WOOD); p.rect((42, 9, 46, 34), WOOD)             # head and foot boards
    p.rect((5, 15, 42, 18), WOOD)                                          # the frame
    p.rect((5, 11, 42, 15), WHT)                                           # the mattress
    p.rrect((6, 6, 14, 11), 2, WHT)                                        # a pillow
    p.rect((14, 8, 42, 13), BLUE)                                          # the blanket
    p.ell((15, 21, 20, 26), YEL); p.ell((25, 21, 30, 26), YEL)             # two eyes peeking out
    p.rect((17, 23, 18, 24), NAVY); p.rect((27, 23, 28, 24), NAVY)
    p.smile(16, 23, 30, 30, WHT)                                           # and a friendly grin


def closet_monster(p):
    p.rect((8, 1, 40, 35), WOOD)                                           # a wardrobe
    p.rect((9, 3, 23, 34), DWOOD)                                          # its left door open, dark inside
    p.poly([(8, 1), (2, 4), (2, 32), (8, 35)], WOOD)                       # the open door
    p.line([(24, 1), (24, 35)], DWOOD); p.rect((8, 1, 40, 2), DWOOD)
    p.ell((11, 9, 24, 25), ORG)                                            # a monster peeking out
    p.eye(15, 14); p.eye(20, 14); p.smile(13, 15, 21, 22)
    for y in (17, 20, 23): p.rect((23, y, 25, y + 1), ORG)                 # fingers round the door
    p.dot(27, 13, WHT); p.dot(27, 14, WHT)                                 # the knob


def puddle_monster(p):
    for x, y in ((6, 3), (14, 7), (36, 2), (42, 9), (30, 5), (4, 14)):     # rain
        p.line([(x, y), (x - 1, y + 2)], LBLUE)
    p.ell((3, 25, 45, 35), BLUE)                                           # a puddle
    p.ell((13, 10, 35, 33), BLUE)                                          # rising up out of it
    p.ell((16, 13, 19, 18), LBLUE)                                         # a shine
    p.arc((5, 28, 13, 34), 180, 360, LBLUE); p.arc((35, 28, 43, 34), 180, 360, LBLUE)   # ripples
    p.eye(20, 19); p.eye(28, 19)
    p.smile(20, 20, 28, 27)


def lanky_monster(p):
    p.rect((20, 26, 21, 35), PURP); p.rect((27, 26, 28, 35), PURP)         # long legs
    p.rect((17, 34, 21, 35), PURP); p.rect((27, 34, 31, 35), PURP)
    p.line([(19, 10), (14, 18), (13, 28)], PURP, 2); p.line([(29, 10), (34, 18), (35, 28)], PURP, 2)   # long arms
    p.circle(13, 29, 1, PURP); p.circle(35, 29, 1, PURP)
    p.rrect((18, 4, 30, 28), 5, PURP)                                      # a tall thin body
    p.poly([(20, 5), (22, 0), (24, 3), (26, 0), (28, 5)], YEL)             # a tuft of hair
    p.eye(22, 10); p.eye(27, 10)
    p.smile(19, 9, 29, 17)
    for x, y in ((21, 21), (26, 24), (23, 18), (27, 19)): p.dot(x, y, YEL)


def heart_hugging_monster(p):
    p.ell((15, 30, 21, 35), PURP); p.ell((27, 30, 33, 35), PURP)           # feet
    fur(p, 24, 19, 15, 14, LPURP)                                          # a fuzzy body
    p.arc((17, 10, 22, 15), 200, 340, INK); p.arc((26, 10, 31, 15), 200, 340, INK)   # happy closed eyes
    p.ell((13, 14, 16, 15), PINK); p.ell((32, 14, 35, 15), PINK)           # cheeks
    p.smile(22, 14, 26, 18)
    p.circle(21, 22, 3, RED); p.circle(27, 22, 3, RED); p.poly([(18, 23), (30, 23), (24, 30)], RED)   # a heart
    p.line([(11, 20), (18, 25)], PURP, 2); p.line([(37, 20), (30, 25)], PURP, 2)   # hugging it


def grumpy_monster(p):
    p.ell((13, 31, 20, 35), NAVY); p.ell((28, 31, 35, 35), NAVY)           # feet
    p.ell((8, 6, 40, 34), SLATE)                                           # a lumpy body
    p.line([(14, 12), (21, 14)], INK, 2); p.line([(34, 12), (27, 14)], INK, 2)   # bushy frowning brows
    p.eye(19, 17); p.eye(29, 17)
    p.arc((19, 22, 29, 30), 200, 340, INK)                                 # a pout
    p.line([(11, 26), (31, 30)], NAVY, 3); p.line([(37, 26), (17, 30)], NAVY, 3)   # crossed arms


def sleepy_monster(p):
    p.ell((6, 14, 42, 37), BLUE)                                           # a sleepy blob, lying down
    p.poly([(14, 18), (34, 18), (40, 6)], RED)                             # a nightcap
    p.rect((13, 16, 34, 19), WHT); p.circle(40, 5, 2, WHT)
    p.arc((16, 21, 21, 26), 20, 160, INK); p.arc((27, 21, 32, 26), 20, 160, INK)   # closed eyes
    p.ell((23, 28, 25, 30), INK)                                           # a little snore
    zed(p, 4, 6, 4, INK); zed(p, 10, 2, 3, INK)


def bubblegum_monster(p):
    p.circle(8, 10, 3, PURP); p.circle(26, 10, 3, PURP)                    # ears
    p.ell((8, 31, 14, 35), PURP); p.ell((18, 31, 24, 35), PURP)            # feet
    p.ell((4, 8, 30, 34), PURP)                                            # the round body
    p.eye(12, 17); p.eye(20, 17)
    p.circle(35, 20, 11, PINK)                                             # blowing a big bubble
    p.arc((27, 12, 37, 22), 190, 260, WHT); p.dot(39, 14, WHT)             # with a shine


def flower_crown_monster(p):
    p.ell((10, 8, 38, 34), LBLUE)                                          # the round body
    for x, y in ((11, 10), (17, 6), (31, 6), (37, 10), (24, 4)):           # leaves of the crown
        p.ell((x - 2, y - 1, x + 2, y + 1), GRN)
    for x, y in ((14, 8), (20, 5), (28, 5), (34, 8)):                      # and its flowers
        p.circle(x, y, 2, PINK); p.dot(x, y, YEL)
    p.rect((19, 18, 20, 19), INK); p.rect((28, 18, 29, 19), INK)           # dot eyes
    p.ell((14, 22, 17, 23), PINK); p.ell((31, 22, 34, 23), PINK)           # cheeks
    p.smile(20, 20, 28, 27)


def shy_monster(p):
    p.ell((15, 31, 21, 35), ORG); p.ell((27, 31, 33, 35), ORG)             # feet
    p.ell((10, 6, 38, 34), YEL)                                            # the round body
    p.poly([(14, 8), (13, 2), (18, 6)], YEL); p.poly([(34, 8), (35, 2), (30, 6)], YEL)   # little ears
    p.ell((13, 12, 23, 21), ORG); p.ell((25, 12, 35, 21), ORG)             # paws over its eyes
    p.line([(18, 12), (18, 21)], YEL); p.line([(30, 12), (30, 21)], YEL)   # peeking between the fingers
    p.dot(18, 16, INK); p.dot(18, 17, INK); p.dot(30, 16, INK); p.dot(30, 17, INK)
    p.ell((12, 23, 15, 25), PINK); p.ell((33, 23, 36, 25), PINK)           # blushing
    p.line([(21, 27), (23, 26), (25, 27), (27, 26)], INK)                  # a wobbly smile


def spiky_monster(p):
    p.ell((16, 31, 22, 35), PURP); p.ell((26, 31, 32, 35), PURP)           # feet
    star(p, 24, 18, 17, 16, 14, 5, PURP)                                   # soft spikes all round
    p.ell((17, 19, 31, 31), LPURP)                                         # its belly
    p.big_eye(19, 13); p.big_eye(29, 13)
    p.smile(20, 16, 28, 23)


def patchwork_monster(p):
    p.poly([(12, 8), (11, 1), (17, 5)], RED); p.poly([(36, 8), (37, 1), (31, 5)], BLUE)   # odd ears
    mask = Image.new('L', (W, H), 0)
    ImageDraw.Draw(mask).rounded_rectangle((10, 4, 38, 33), 8, fill=255)   # a soft toy of a body
    patches = Image.new('RGBA', (W, H), rgb(RED))
    d = ImageDraw.Draw(patches)
    d.polygon([(25, 0), (40, 0), (40, 19), (23, 21)], fill=rgb(BLUE))      # sewn from patches
    d.polygon([(0, 23), (19, 20), (23, 36), (0, 36)], fill=rgb(YEL))
    p.im.paste(patches, (0, 0), mask)
    for k in range(0, 10, 2):                                              # stitches along the seams
        p.dot(25 - k * 0.2, 4 + k * 1.7, INK); p.dot(14 + k * 0.5, 21 - k * 0.3, INK)
        p.dot(20 + k * 0.3, 24 + k, INK)
    p.circle(19, 13, 3, WHT); p.line([(18, 12), (20, 14)], INK); p.line([(20, 12), (18, 14)], INK)   # a button eye
    p.big_eye(30, 13)
    p.smile(18, 17, 30, 26)
    for x in (21, 24, 27): p.line([(x, 24), (x, 26)], INK)                 # a stitched smile


DRAW = {s: globals()[s.replace('-', '_')] for s in ORDER}


if __name__ == '__main__':
    out = sys.argv[1]
    os.makedirs(out, exist_ok=True)
    for slug in ORDER:
        p = Pic(); DRAW[slug](p); im = p.im
        cols = sorted({c[:3] for c in im.get_flattened_data()})
        near = min(((math.dist(a, b), a, b) for a, b in itertools.combinations(cols, 2)), default=(999, None, None))
        if near[0] < MIN_DISTANCE: sys.exit(f'{slug}: colours {near[1]} and {near[2]} are only {near[0]:.0f} apart')
        im.convert('RGB').save(os.path.join(out, f'cmo-{slug}.png'))
        print(f'cmo-{slug}: {NAMES[slug]}, {len(cols)} colours, nearest pair {near[0]:.0f}')

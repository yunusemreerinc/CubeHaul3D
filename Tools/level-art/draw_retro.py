"""Draws the Retro theme's levels (LevelSources/retro), one pixel per cube.

Twelve things from the days before smartphones, each on a 48 x 36 board of a teal wall over an orange wooden floor:
floppy disk, cassette tape, lava lamp, rotary phone, film camera, retro TV, joystick, typewriter, record player,
boombox, arcade machine and jukebox, from the plainest to the busiest. None of them is a level of Land Vehicles (its
skateboard) or Sports (the roller skate). Drawn from simple shapes only (no outside artwork).

Colours too close together merge into one when a picture is made into a level, so the script stops if any two colours
of a picture are nearer than MIN_DISTANCE (RGB).

    python3 Tools/level-art/draw_retro.py LevelSources/retro

Needs Pillow.
"""
import itertools, math, os, sys
from PIL import Image, ImageDraw

W, H = 48, 36
MIN_DISTANCE = 40
WALL, FLOOR = '#8fd0c8', '#c9773e'
WHT, INK, YEL, RED, GREY, DGREY, BRN, PINK, PURP, BLU = ('#ffffff', '#1d2333', '#ffd23f', '#e63946', '#b8bfcc',
                                                        '#5f6878', '#6b4220', '#ff8fc7', '#8a5cc7', '#2f6fd1')
ORDER = ['floppy-disk', 'cassette-tape', 'lava-lamp', 'rotary-phone', 'film-camera', 'retro-tv', 'joystick',
         'typewriter', 'record-player', 'boombox', 'arcade-machine', 'jukebox']
NAMES = {'floppy-disk': 'Floppy Disk', 'cassette-tape': 'Cassette Tape', 'lava-lamp': 'Lava Lamp',
         'rotary-phone': 'Rotary Phone', 'film-camera': 'Film Camera', 'retro-tv': 'Retro TV', 'joystick': 'Joystick',
         'typewriter': 'Typewriter', 'record-player': 'Record Player', 'boombox': 'Boombox',
         'arcade-machine': 'Arcade Machine', 'jukebox': 'Jukebox'}


def rgb(h): return tuple(int(h[i:i + 2], 16) for i in (1, 3, 5)) + (255,)


class Pic:
    def __init__(self, floor=30):
        self.im = Image.new('RGBA', (W, H), rgb(WALL))
        self.d = ImageDraw.Draw(self.im)
        self.rect((0, floor, W - 1, H - 1), FLOOR)
        for x in range(0, W, 8): self.line([(x, floor), (x, H - 1)], '#9c5a2c')  # floorboards
    def ell(self, box, c): self.d.ellipse(box, fill=rgb(c))
    def rect(self, box, c): self.d.rectangle(box, fill=rgb(c))
    def poly(self, pts, c): self.d.polygon(pts, fill=rgb(c))
    def line(self, pts, c, w=1): self.d.line(pts, fill=rgb(c), width=w)
    def dot(self, x, y, c): self.d.point((x, y), fill=rgb(c))
    def rrect(self, box, c, r=2): self.d.rounded_rectangle(box, radius=r, fill=rgb(c))


def floppy_disk(p):
    p.rrect((10, 2, 38, 29), BLU, 2)                                     # the disk
    p.rect((16, 2, 32, 10), GREY); p.rect((27, 3, 30, 9), BLU)           # the metal shutter
    p.rect((14, 15, 34, 28), WHT)                                        # the label
    for y in (18, 21, 24): p.line([(16, y), (32, y)], RED)               # lines on it


def cassette_tape(p):
    p.rrect((5, 6, 43, 29), INK, 3)                                      # the case
    p.rect((8, 9, 40, 18), YEL)                                          # the label
    p.rect((14, 11, 34, 16), WHT)                                        # its window
    for x in (19, 29): p.ell((x - 3, 10, x + 3, 16), BRN); p.ell((x - 1, 12, x + 1, 14), WHT)  # the reels
    p.poly([(13, 29), (16, 22), (32, 22), (35, 29)], DGREY)              # the bottom
    for x in (17, 22, 26, 31): p.dot(x, 26, INK)


def lava_lamp(p):
    p.poly([(16, 30), (20, 22), (28, 22), (32, 30)], GREY)               # the base
    p.poly([(20, 22), (17, 8), (31, 8), (28, 22)], PURP)                 # the glass
    p.poly([(20, 8), (22, 2), (26, 2), (28, 8)], GREY)                   # the cap
    for (x, y, r) in ((22, 18, 3), (26, 12, 2), (24, 15, 1), (21, 10, 1)): p.ell((x - r, y - r, x + r, y + r), PINK)  # blobs of lava


def rotary_phone(p):
    p.rrect((8, 14, 40, 29), RED, 4)                                     # the body
    p.poly([(4, 12), (12, 6), (36, 6), (44, 12), (40, 14), (8, 14)], RED)  # the handset resting on top
    p.rect((4, 10, 10, 14), '#a8202d'); p.rect((38, 10, 44, 14), '#a8202d')
    p.ell((16, 15, 32, 29), WHT)                                         # the dial
    for k in range(10):                                                  # its finger holes
        a = math.radians(-60 + k * 30)
        p.dot(round(24 + 6 * math.cos(a)), round(22 + 6 * math.sin(a)), INK)
    p.ell((22, 20, 26, 24), YEL)
    p.line([(40, 24), (45, 27), (46, 30)], INK)                          # the cord


def film_camera(p):
    p.rrect((6, 10, 42, 28), INK, 2)                                     # the body
    p.rect((6, 14, 42, 24), BRN)                                         # its leather band
    p.rect((10, 6, 18, 10), DGREY)                                       # the viewfinder hump
    p.ell((16, 11, 32, 27), GREY); p.ell((19, 14, 29, 24), INK); p.ell((21, 16, 25, 20), BLU)  # the lens
    p.rect((34, 7, 38, 10), RED)                                         # the shutter button
    p.rect((35, 12, 40, 15), WHT)                                        # the flash


def retro_tv(p):
    p.line([(22, 8), (14, 0)], DGREY); p.line([(26, 8), (34, 0)], DGREY)  # rabbit-ear antennae
    p.rrect((4, 8, 44, 28), '#d9a066', 3)                                # the wooden cabinet
    p.rrect((7, 11, 33, 26), INK, 3)                                     # the screen
    p.rrect((9, 13, 31, 24), '#5fb0e0', 3)                               # the picture
    p.ell((14, 16, 20, 22), YEL)
    for y in (13, 19): p.ell((36, y, 41, y + 5), GREY)                   # the knobs
    p.rect((8, 28, 10, 30), INK); p.rect((38, 28, 40, 30), INK)          # legs


def joystick(p):
    p.rrect((6, 18, 42, 29), INK, 3)                                     # the base
    p.rect((8, 20, 40, 27), DGREY)
    p.rect((14, 8, 16, 22), GREY)                                        # the stick
    p.ell((10, 3, 20, 12), RED)                                          # its ball
    for (x, c) in ((28, RED), (35, YEL)): p.ell((x - 3, 20, x + 3, 26), c)  # buttons
    p.line([(42, 22), (46, 18), (47, 10)], INK)                          # the cable


def typewriter(p):
    p.rect((4, 4, 44, 6), GREY); p.ell((2, 3, 6, 7), DGREY); p.ell((42, 3, 46, 7), DGREY)  # the roller
    p.rect((12, 0, 36, 7), WHT)                                          # the paper
    for y in (2, 4): p.line([(14, y), (30 - (y - 2) * 3, y)], INK)       # typed lines
    p.poly([(2, 30), (6, 7), (42, 7), (46, 30)], '#2f7d6b')             # the body
    for row, y in enumerate((14, 18, 22)):                               # three rows of keys
        for x in range(9 + row * 2, 40 - row * 2, 4): p.ell((x, y, x + 2, y + 2), WHT)
    p.rect((14, 26, 34, 27), WHT)                                        # the space bar


def record_player(p):
    p.rect((2, 14, 46, 29), BRN)                                         # the wooden box
    p.rect((4, 16, 44, 27), '#d9a066')
    p.ell((6, 10, 32, 24), INK)                                          # the record on top
    for r in (10, 7): p.d.ellipse((19 - r, 17 - r * 0.55, 19 + r, 17 + r * 0.55), outline=rgb(DGREY))  # its grooves
    p.ell((16, 15, 22, 19), RED)                                         # the label
    p.line([(42, 8), (38, 16), (28, 16)], GREY, 2)                       # the tone arm
    p.ell((40, 6, 44, 10), DGREY)
    for x in (36, 41): p.ell((x - 2, 22, x + 2, 26), YEL)                # knobs


def boombox(p):
    p.line([(10, 8), (16, 2), (32, 2), (38, 8)], DGREY, 2)               # the handle
    p.rrect((2, 8, 46, 30), DGREY, 3)                                    # the body
    for cx in (11, 37):                                                  # two speakers
        p.ell((cx - 8, 13, cx + 8, 29), INK); p.ell((cx - 5, 16, cx + 5, 26), GREY); p.ell((cx - 2, 19, cx + 2, 23), INK)
    p.rect((20, 13, 28, 20), INK); p.rect((21, 14, 27, 19), '#5fb0e0')  # the tape deck
    for x in (20, 23, 26): p.rect((x, 23, x + 1, 25), RED)              # buttons
    p.rect((18, 10, 30, 11), YEL)                                        # the radio dial


def arcade_machine(p):
    p.poly([(12, 30), (12, 2), (36, 2), (36, 30)], PURP)                 # the cabinet
    p.rect((12, 2, 36, 7), INK); p.rect((14, 3, 34, 6), YEL)             # the marquee
    p.rect((15, 8, 33, 19), INK)                                         # the screen
    for (x, y) in ((18, 10), (22, 10), (26, 10), (30, 10)): p.rect((x, y, x + 1, y + 1), '#3ddc84')  # aliens
    for (x, y) in ((20, 13), (24, 13), (28, 13)): p.rect((x, y, x + 1, y + 1), PINK)
    p.rect((23, 17, 25, 18), WHT)                                        # the player's ship
    p.poly([(12, 20), (36, 20), (40, 24), (8, 24)], DGREY)               # the control panel
    p.line([(17, 22), (17, 19)], INK); p.dot(17, 18, RED)                # its stick
    for x in (27, 31): p.ell((x - 1, 21, x + 1, 23), RED)
    p.rect((21, 26, 27, 28), INK); p.rect((23, 27, 25, 27), YEL)         # the coin slot


def jukebox(p):
    p.d.chord((8, 0, 40, 30), 180, 360, fill=rgb(RED))                   # the arched top
    p.rect((8, 15, 40, 30), RED)
    p.d.chord((12, 4, 36, 26), 180, 360, fill=rgb(YEL))                  # the glowing arch
    p.d.chord((15, 7, 33, 23), 180, 360, fill=rgb('#5a2a4a'))            # the record window
    p.ell((19, 10, 29, 18), INK); p.ell((22, 12, 26, 16), RED)           # a record inside
    p.rect((12, 16, 36, 22), WHT)                                        # the song list
    for y in (17, 19, 21): p.line([(14, y), (34, y)], BLU)
    p.rect((14, 24, 34, 29), DGREY)                                      # the speaker grille
    for x in range(15, 34, 2): p.line([(x, 24), (x, 29)], INK)
    for (x, c) in ((10, PINK), (37, '#3ddc84')): p.rect((x, 16, x + 1, 29), c)  # coloured tubes


DRAW = {n: globals()[n.replace('-', '_')] for n in ORDER}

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
        p.im.save(os.path.join(out, f'retro-{name}.png'))
        print(f'retro-{name}: {NAMES[name]}, {len(cols)} colours, nearest pair {d:.0f}')
    if worst: sys.exit('colours too close: ' + '; '.join(worst))

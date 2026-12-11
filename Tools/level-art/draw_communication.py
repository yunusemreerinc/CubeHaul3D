"""Draws the Communication theme's levels (LevelSources/communication), one pixel per cube.

Twenty-four ways of sending a message, old and new, each on a 48 x 36 board over a pale blue backdrop with the ground
it stands on below (a desk, grass, the sea, sand or a pavement): tin can phone, smoke signal, carrier pigeon, signal
flags, telegraph key, signal lamp, walkie-talkie, smartphone, smartwatch, ham radio, switchboard, payphone, cordless
phone, satellite dish, radio tower, webcam, headset, intercom, message in a bottle, flip phone, answering machine,
Wi-Fi router, talking drum and baby monitor. None of them is a level of another theme (the emojis' telephone, mobile
phone, pager, fax machine, satellite antenna, radio, megaphone and envelopes, Retro's rotary phone). Drawn from simple
shapes only (no outside artwork); the levels are played by measured difficulty, not in the order above.

Colours too close together merge into one when a picture is made into a level, so the script stops if any two colours
of a picture are nearer than MIN_DISTANCE (RGB).

    python3 Tools/level-art/draw_communication.py LevelSources/communication

The pictures are drawn 48 x 36; those whose top row and bottom row are each one colour were then made 48 x 48
by Tools/level-art/pad_to_48x48.py (six rows more above and below): run it again after drawing them.

Needs Pillow.
"""
import itertools, math, os, sys
from PIL import Image, ImageDraw

W, H = 48, 36
MIN_DISTANCE = 40
BG = '#cfe0f0'
DESK, GRASS, SEA, SAND, PAVE, EARTH = '#b98a5e', '#7cc46a', '#2a7fb0', '#ecd28f', '#a39a8c', '#a8743f'
RED, BLU, YEL, GRN, ORG, PUR = '#e63946', '#2f6fe0', '#ffd23f', '#2e9e4f', '#ff8c2b', '#8e5bd0'
WHT, INK, GREY, SILV, DGREY, BRASS, SKIN = '#ffffff', '#24262e', '#7d8590', '#b4bcc6', '#4a5058', '#d4a536', '#ffcfa0'
SCREEN, LIME = '#59c3f0', '#9be15d'
ORDER = ['tin-can-phone', 'smoke-signal', 'carrier-pigeon', 'signal-flags', 'telegraph-key', 'signal-lamp',
         'walkie-talkie', 'smartphone', 'smartwatch', 'ham-radio', 'switchboard', 'payphone', 'cordless-phone',
         'satellite-dish', 'radio-tower', 'webcam', 'headset', 'intercom', 'message-in-a-bottle', 'flip-phone',
         'answering-machine', 'wi-fi-router', 'talking-drum', 'baby-monitor']
SPELLING = {'walkie-talkie': 'Walkie-Talkie', 'message-in-a-bottle': 'Message in a Bottle', 'wi-fi-router': 'Wi-Fi Router'}
NAMES = {s: SPELLING.get(s, ' '.join(w.capitalize() for w in s.split('-'))) for s in ORDER}


def rgb(h): return tuple(int(h[i:i + 2], 16) for i in (1, 3, 5)) + (255,)


class Pic:
    def __init__(self, ground=DESK, top=30):
        self.im = Image.new('RGBA', (W, H), rgb(BG))
        self.d = ImageDraw.Draw(self.im)
        if ground: self.rect((0, top, W - 1, H - 1), ground)
    def ell(self, box, c): self.d.ellipse(box, fill=rgb(c))
    def rect(self, box, c): self.d.rectangle(box, fill=rgb(c))
    def rrect(self, box, c, r=2): self.d.rounded_rectangle(box, r, fill=rgb(c))
    def poly(self, pts, c): self.d.polygon(pts, fill=rgb(c))
    def line(self, pts, c, w=1): self.d.line(pts, fill=rgb(c), width=w)
    def arc(self, box, a, b, c, w=1): self.d.arc(box, a, b, fill=rgb(c), width=w)
    def chord(self, box, a, b, c): self.d.chord(box, a, b, fill=rgb(c))
    def dot(self, x, y, c): self.d.point((x, y), fill=rgb(c))
    def circle(self, x, y, r, c): self.ell((x - r, y - r, x + r, y + r), c)
    def waves(self, x, y, c, n=3, a=-50, b=-10, w=2):                    # radio waves fanning out from a point
        for k in range(n):
            r = 4 + 4 * k
            self.arc((x - r, y - r, x + r, y + r), a, b, c, w)
    def grid(self, x0, y0, cols, rows, dx, dy, c, w=1, h=1):
        for i in range(cols):
            for j in range(rows): self.rect((x0 + i * dx, y0 + j * dy, x0 + i * dx + w - 1, y0 + j * dy + h - 1), c)


def tin_can_phone(p):
    for x in (4, 36):                                                      # two cans, open ends facing
        p.rect((x, 14, x + 8, 28), SILV); p.rect((x, 14, x + 8, 15), GREY); p.rect((x, 27, x + 8, 28), GREY)
        p.rect((x, 19, x + 8, 23), RED)
    p.line([(12, 18), (24, 22), (36, 18)], DESK)                           # the string between them


def smoke_signal(p):
    p.rect((0, 30, 47, 35), GRASS)
    p.poly([(16, 30), (24, 22), (32, 30)], ORG); p.poly([(20, 30), (24, 25), (28, 30)], YEL)  # the fire
    p.line([(14, 31), (34, 28)], EARTH, 2); p.line([(14, 28), (34, 31)], EARTH, 2)  # the logs
    for (x, y, r) in ((24, 16, 4), (20, 9, 3), (27, 4, 3), (32, 10, 2)): p.circle(x, y, r, GREY)  # the puffs


def carrier_pigeon(p):
    p.rect((0, 31, 47, 35), GRASS)
    p.ell((10, 12, 34, 24), GREY)                                          # the body
    p.poly([(16, 14), (26, 2), (30, 4), (26, 16)], DGREY)                  # the raised wing
    p.circle(34, 12, 5, GREY); p.chord((29, 12, 39, 20), 0, 180, PUR)      # head and its shiny neck
    p.poly([(39, 11), (44, 13), (39, 14)], ORG); p.rect((35, 10, 36, 11), INK)
    p.poly([(10, 16), (2, 12), (2, 22), (10, 20)], DGREY)                  # the tail
    p.line([(20, 24), (20, 28)], RED); p.line([(26, 24), (26, 28)], RED)   # the legs
    p.rect((17, 26, 23, 28), WHT)                                          # the rolled message on one leg


def signal_flags(p):
    p.rect((0, 29, 47, 35), SEA)
    p.rect((4, 2, 6, 29), DESK)                                            # the mast
    p.line([(6, 3), (46, 26)], INK)                                        # the line of flags
    pattern = ((RED, YEL), (BLU, WHT), (YEL, BLU), (WHT, RED), (GRN, YEL))
    for k, (a, b) in enumerate(pattern):
        x = 9 + 7 * k; y = 5 + 4 * k
        p.rect((x, y, x + 5, y + 5), a); p.poly([(x, y + 5), (x + 5, y), (x + 5, y + 5)], b)


def telegraph_key(p):
    p.rect((6, 22, 42, 29), DESK); p.rect((6, 22, 42, 23), EARTH)          # the wooden base
    p.rect((12, 18, 36, 20), BRASS)                                        # the brass lever
    p.rect((34, 14, 40, 18), INK)                                          # the knob
    p.rect((14, 20, 16, 22), BRASS); p.rect((26, 20, 28, 22), BRASS)
    p.rect((0, 31, 47, 33), WHT)                                           # the paper tape: dots and dashes
    for x, w in ((2, 1), (5, 4), (11, 1), (14, 1), (17, 4), (24, 4), (31, 1), (34, 4), (41, 1), (44, 1)):
        p.rect((x, 32, x + w - 1, 32), INK)
    p.line([(6, 26), (0, 12)], RED)                                        # the wire


def signal_lamp(p):
    p.rect((0, 30, 47, 35), SEA)
    p.rect((6, 22, 12, 29), DGREY); p.rect((4, 28, 14, 29), DGREY)         # the stand
    p.rect((2, 12, 16, 22), INK); p.rect((16, 11, 18, 23), DGREY)          # the lamp
    p.rect((4, 13, 7, 21), GREY)                                           # the shutter slats
    p.rect((10, 13, 13, 21), GREY)
    for k, (a, b) in enumerate(((20, 24), (28, 33), (37, 39), (42, 46))):  # the flashes of light, long and short
        p.poly([(a, 15), (b, 14 - k), (b, 20 + k), (a, 19)], YEL)


def walkie_talkie(p):
    p.rect((30, 1, 32, 10), INK)                                           # the antenna
    p.rrect((14, 8, 34, 31), YEL, 3)                                       # the body
    p.rect((17, 11, 31, 16), INK); p.rect((18, 12, 30, 15), LIME)          # the display
    for y in range(19, 27, 2): p.line([(17, y), (31, y)], DGREY)           # the speaker grille
    p.rect((10, 13, 13, 22), RED)                                          # the talk button


def smartphone(p):
    p.rrect((14, 1, 34, 31), INK, 3)
    p.rect((16, 4, 32, 27), SCREEN)
    cols = (RED, GRN, YEL, ORG, PUR, WHT, BLU, LIME, ORG, RED, YEL, GRN)
    for k, c in enumerate(cols): x = 17 + 4 * (k % 4); y = 6 + 5 * (k // 4); p.rect((x, y, x + 2, y + 2), c)  # app icons
    p.rect((21, 29, 27, 29), GREY)                                         # the home bar


def smartwatch(p):
    p.rect((19, 0, 29, 9), PUR); p.rect((19, 25, 29, 35), PUR)             # the strap
    for y in (3, 6, 28, 31): p.rect((23, y, 25, y), DGREY)                 # strap holes
    p.rrect((15, 8, 33, 26), INK, 4); p.rect((35, 15, 36, 19), SILV)       # the face and its crown
    p.rect((18, 11, 30, 23), DGREY)
    p.circle(21, 15, 1, RED); p.circle(23, 15, 1, RED); p.poly([(19, 16), (25, 16), (22, 19)], RED)  # a heart
    p.rect((26, 14, 29, 15), LIME); p.rect((26, 18, 29, 19), SCREEN)       # the readings


def ham_radio(p):
    p.rect((2, 12, 34, 29), DGREY); p.rect((2, 12, 34, 13), GREY)          # the set
    p.rect((5, 15, 20, 19), INK); p.rect((6, 16, 19, 18), ORG)             # the frequency display
    p.circle(27, 18, 4, INK); p.circle(27, 18, 2, SILV)                    # the big tuning dial
    for x in (7, 13, 19, 25, 31): p.circle(x, 25, 1, SILV)                 # small knobs
    p.rect((38, 18, 44, 29), INK); p.circle(41, 15, 3, INK)                # the desk microphone
    p.line([(38, 27), (34, 24)], INK)
    p.rect((6, 5, 7, 12), INK); p.waves(7, 6, RED, 2, -45, 15)             # the aerial and its signal


def switchboard(p):
    p.rect((4, 2, 44, 29), DESK); p.rect((6, 4, 42, 18), EARTH)            # the wooden panel
    p.grid(8, 6, 9, 3, 4, 4, INK, 2, 2)                                    # the jacks
    p.grid(9, 20, 8, 1, 4, 1, YEL, 2, 1)                                   # the lamps
    for (a, b, c) in (((9, 11), (14, 27), RED), ((21, 7), (22, 27), BLU), ((33, 15), (30, 27), GRN), ((41, 11), (38, 27), RED)):
        p.line([a, b], c)                                                  # cords plugged in
    p.rect((4, 26, 44, 29), DGREY)


def payphone(p):
    p.rect((0, 31, 47, 35), PAVE)
    p.rect((20, 18, 24, 31), DGREY)                                        # the post
    p.rect((12, 2, 34, 20), SILV); p.rect((12, 2, 34, 4), BLU)             # the box and its sign
    p.rect((24, 7, 32, 15), DGREY); p.grid(25, 8, 3, 3, 3, 3, SILV, 1, 1)  # the keypad
    p.rect((14, 6, 18, 18), INK); p.rect((14, 6, 20, 8), INK)              # the handset on its hook
    p.line([(16, 18), (18, 23), (24, 18)], INK)                            # the cord
    p.rect((28, 17, 31, 17), INK)                                          # the coin slot


def cordless_phone(p):
    p.rect((6, 22, 30, 29), WHT); p.rect((8, 20, 28, 22), WHT)             # the base
    p.rect((12, 25, 24, 26), GREY); p.circle(27, 25, 1, GRN)
    p.rrect((34, 4, 42, 29), DGREY, 2); p.rect((40, 0, 41, 4), DGREY)      # the handset standing up, its aerial
    p.rect((35, 7, 41, 11), SCREEN); p.grid(35, 14, 3, 4, 2, 3, SILV, 1, 1)


def satellite_dish(p):
    p.rect((0, 30, 47, 35), GRASS)
    p.rect((18, 22, 22, 30), GREY); p.rect((12, 28, 28, 30), GREY)         # the mount
    p.chord((4, 2, 34, 32), 135, 315, WHT)                                 # the dish, tipped up
    p.line([(9, 7), (26, 18)], GREY); p.line([(29, 27), (26, 18)], GREY)   # the arm
    p.circle(26, 18, 2, DGREY)                                             # the receiver
    p.waves(26, 18, RED, 3, -75, -35)                                      # the signal it catches


def radio_tower(p):
    p.rect((0, 30, 47, 35), GRASS)
    for k in range(6):                                                     # red and white sections, narrowing
        y0, y1 = 6 + 4 * k, 10 + 4 * k; hw0, hw1 = 1 + k, 2 + k
        p.poly([(24 - hw0, y0), (24 + hw0, y0), (24 + hw1, y1), (24 - hw1, y1)], RED if k % 2 == 0 else WHT)
    p.line([(17, 30), (24, 6), (31, 30)], DGREY)                           # the frame
    p.rect((23, 2, 25, 6), DGREY); p.circle(24, 2, 1, YEL)                 # the mast and its beacon
    p.waves(24, 9, BLU, 3, -30, 30); p.waves(24, 9, BLU, 3, 150, 210)     # the broadcast, both ways


def webcam(p):
    p.rect((10, 22, 38, 29), INK); p.rect((12, 23, 36, 27), SCREEN)        # the top of a monitor
    p.circle(24, 12, 9, SILV)                                              # the camera ball
    p.circle(24, 12, 5, INK); p.circle(24, 12, 2, BLU); p.dot(23, 11, WHT)  # the lens
    p.circle(31, 6, 1, GRN)                                                # the light that says it is on
    p.rect((20, 20, 28, 22), DGREY)                                        # the clip


def headset(p):
    p.arc((10, 2, 38, 30), 180, 360, DGREY, 3)                             # the headband
    for x in (6, 34):                                                      # the ear cups
        p.rrect((x, 14, x + 8, 26), INK, 3); p.rrect((x + 2, 16, x + 6, 24), RED, 2)
    p.line([(12, 25), (18, 30), (26, 30)], DGREY, 2)                       # the microphone boom
    p.circle(28, 30, 2, INK)


def intercom(p):
    p.rect((0, 31, 47, 35), PAVE)
    p.rect((12, 1, 36, 30), SILV); p.rect((12, 1, 36, 2), GREY)            # the panel on the wall
    p.circle(24, 6, 2, INK); p.dot(24, 6, BLU)                             # its camera
    for y in range(10, 15, 2): p.line([(16, 10 + (y - 10)), (32, 10 + (y - 10))], DGREY)  # the speaker grille
    for k in range(4):                                                     # buttons with name cards
        y = 17 + 3 * k
        p.rect((15, y, 27, y + 1), WHT); p.rect((30, y, 32, y + 1), (GRN, YEL, ORG, RED)[k])


def message_in_a_bottle(p):
    p.rect((0, 26, 47, 30), SEA); p.rect((0, 31, 47, 35), SAND)            # a wave washing up on the sand
    for x in range(0, 48, 8): p.line([(x, 26), (x + 4, 25)], WHT)
    p.poly([(6, 23), (30, 14), (34, 24), (10, 31)], GRN)                   # the glass bottle, lying tilted
    p.poly([(30, 14), (40, 11), (42, 17), (34, 24)], GRN)
    p.rect((41, 11, 44, 16), DESK)                                         # the cork
    p.poly([(12, 23), (26, 18), (28, 22), (14, 27)], WHT)                  # the rolled letter
    p.line([(18, 21), (20, 25)], RED)


def flip_phone(p):
    p.rrect((14, 1, 34, 16), SILV, 3); p.rect((17, 3, 31, 13), SCREEN)     # the open lid and its screen
    p.rect((18, 5, 24, 6), WHT); p.rect((18, 9, 28, 10), WHT)
    p.rect((16, 16, 32, 17), DGREY)                                        # the hinge
    p.rrect((14, 17, 34, 31), SILV, 3)
    p.grid(17, 22, 3, 3, 5, 3, DGREY, 4, 2)                                # the keypad
    p.rect((18, 19, 21, 20), GRN); p.rect((27, 19, 30, 20), RED)           # call and hang-up keys


def answering_machine(p):
    p.rect((4, 14, 44, 29), INK); p.rect((4, 14, 44, 15), DGREY)           # the machine
    p.rect((8, 17, 24, 25), DGREY); p.circle(13, 21, 2, SILV); p.circle(19, 21, 2, SILV)  # the tape window
    p.rect((28, 17, 34, 22), RED); p.rect((29, 18, 33, 21), ORG)           # the message counter
    p.circle(39, 19, 2, RED)                                               # the blinking light
    p.grid(28, 25, 4, 1, 4, 1, GREY, 3, 2)                                 # the buttons
    p.rect((6, 6, 20, 13), DGREY); p.rect((8, 4, 18, 6), DGREY)            # the handset resting on top


def wi_fi_router(p):
    for x in (12, 36): p.rect((x, 6, x + 1, 20), INK)                      # the aerials
    p.rect((6, 20, 42, 29), WHT); p.rect((6, 27, 42, 29), GREY)            # the box
    for k, c in enumerate((GRN, GRN, YEL, GRN, BLU)): p.rect((12 + 6 * k, 23, 13 + 6 * k, 24), c)  # its lights
    for k in range(3):                                                     # the Wi-Fi arcs
        r = 4 + 4 * k
        p.arc((24 - r, 16 - r, 24 + r, 16 + r), 225, 315, BLU, 2)
    p.circle(24, 15, 1, BLU)


def talking_drum(p):
    p.rect((0, 30, 47, 35), EARTH)
    p.poly([(10, 6), (38, 6), (28, 18), (38, 30), (10, 30), (20, 18)], DESK)  # the hourglass body
    p.ell((10, 3, 38, 9), SKIN); p.ell((10, 27, 38, 33), SKIN)              # the two heads
    for x in (14, 20, 28, 34): p.line([(x, 7), (24 + (x - 24) // 3, 18), (x, 29)], RED)  # the tension cords
    p.line([(40, 2), (46, 16)], DGREY, 2)                                   # the curved stick
    p.line([(40, 2), (36, 4)], DGREY, 2)


def baby_monitor(p):
    p.rect((32, 4, 33, 10), DGREY)                                         # the aerial
    p.rrect((12, 8, 36, 29), WHT, 4)                                       # the parent unit
    p.rect((15, 11, 33, 21), INK); p.rect((16, 12, 32, 20), BLU)           # its screen: a sleeping baby
    p.circle(24, 16, 3, SKIN); p.chord((17, 14, 31, 26), 180, 360, YEL)
    p.line([(22, 16), (23, 16)], INK); p.line([(25, 16), (26, 16)], INK)
    p.dot(30, 13, YEL)                                                     # a moon
    for k, c in enumerate((GRN, GRN, YEL, ORG)): p.rect((15 + 4 * k, 24, 17 + 4 * k, 25), c)  # the sound bars
    p.waves(33, 6, PUR, 2, -35, 25)


DRAW = {s: globals()[s.replace('-', '_')] for s in ORDER}
GROUND = {'smoke-signal': None, 'carrier-pigeon': None, 'signal-flags': None, 'signal-lamp': None, 'payphone': None,
          'satellite-dish': None, 'radio-tower': None, 'intercom': None, 'message-in-a-bottle': None,
          'talking-drum': None, 'tin-can-phone': GRASS}


if __name__ == '__main__':
    out = sys.argv[1]
    os.makedirs(out, exist_ok=True)
    for slug in ORDER:
        p = Pic(GROUND.get(slug, DESK)); DRAW[slug](p); im = p.im
        cols = sorted({c[:3] for c in im.get_flattened_data()})
        near = min(((math.dist(a, b), a, b) for a, b in itertools.combinations(cols, 2)), default=(999, None, None))
        if near[0] < MIN_DISTANCE: sys.exit(f'{slug}: colours {near[1]} and {near[2]} are only {near[0]:.0f} apart')
        im.convert('RGB').save(os.path.join(out, f'comm-{slug}.png'))
        print(f'comm-{slug}: {NAMES[slug]}, {len(cols)} colours, nearest pair {near[0]:.0f}')

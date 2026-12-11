"""Draws the Computers theme's levels (LevelSources/computers), one pixel per cube.

Twenty-four computers and the parts inside them, each on a 48 x 36 board over a lavender backdrop with a desk below:
punch card, USB stick, RAM stick, CPU chip, cooling fan, hard drive, solid state drive, graphics card, motherboard,
power supply, computer case, computer monitor, mechanical keyboard, graphics tablet, tablet computer, e-reader,
server rack, mainframe, network switch, Ethernet cable, VR headset, 3D printer, flatbed scanner and all-in-one PC.
None of them is a level of another theme (the emojis' desktop computer, laptop, keyboard, computer mouse, printer and
computer disk, Retro's floppy disk, Communication's webcam and Wi-Fi router). Drawn from simple shapes only (no outside
artwork, no brands); the levels are played by measured difficulty, not in the order above.

Colours too close together merge into one when a picture is made into a level, so the script stops if any two colours
of a picture are nearer than MIN_DISTANCE (RGB).

    python3 Tools/level-art/draw_computers.py LevelSources/computers

The pictures are drawn 48 x 36; those whose top row and bottom row are each one colour were then made 48 x 48
by Tools/level-art/pad_to_48x48.py (six rows more above and below): run it again after drawing them.

Needs Pillow.
"""
import itertools, math, os, sys
from PIL import Image, ImageDraw

W, H = 48, 36
MIN_DISTANCE = 40
BG, DESK = '#ddd6f3', '#a07850'
RED, BLU, YEL, GRN, ORG, PUR = '#e63946', '#2f6fe0', '#ffd23f', '#2e9e4f', '#ff8c2b', '#8e5bd0'
WHT, INK, GREY, SILV, DGREY, GOLD = '#ffffff', '#24262e', '#7d8590', '#b4bcc6', '#4a5058', '#e0a82e'
PCB, SCREEN, CARD, CYAN, PINK = '#1f7a4a', '#59c3f0', '#f4e3b0', '#3fe0d0', '#ff6fb5'
ORDER = ['punch-card', 'usb-stick', 'ram-stick', 'cpu-chip', 'cooling-fan', 'hard-drive', 'solid-state-drive',
         'graphics-card', 'motherboard', 'power-supply', 'computer-case', 'computer-monitor', 'mechanical-keyboard',
         'graphics-tablet', 'tablet-computer', 'e-reader', 'server-rack', 'mainframe', 'network-switch',
         'ethernet-cable', 'vr-headset', '3d-printer', 'flatbed-scanner', 'all-in-one-pc']
SPELLING = {'usb-stick': 'USB Stick', 'ram-stick': 'RAM Stick', 'cpu-chip': 'CPU Chip', 'e-reader': 'E-Reader',
            'ethernet-cable': 'Ethernet Cable', 'vr-headset': 'VR Headset', '3d-printer': '3D Printer',
            'all-in-one-pc': 'All-in-One PC'}
NAMES = {s: SPELLING.get(s, ' '.join(w.capitalize() for w in s.split('-'))) for s in ORDER}


def rgb(h): return tuple(int(h[i:i + 2], 16) for i in (1, 3, 5)) + (255,)


class Pic:
    def __init__(self, top=30):
        self.im = Image.new('RGBA', (W, H), rgb(BG))
        self.d = ImageDraw.Draw(self.im)
        self.rect((0, top, W - 1, H - 1), DESK)
    def ell(self, box, c): self.d.ellipse(box, fill=rgb(c))
    def rect(self, box, c): self.d.rectangle(box, fill=rgb(c))
    def rrect(self, box, c, r=2): self.d.rounded_rectangle(box, r, fill=rgb(c))
    def poly(self, pts, c): self.d.polygon(pts, fill=rgb(c))
    def line(self, pts, c, w=1): self.d.line(pts, fill=rgb(c), width=w)
    def arc(self, box, a, b, c, w=1): self.d.arc(box, a, b, fill=rgb(c), width=w)
    def dot(self, x, y, c): self.d.point((x, y), fill=rgb(c))
    def circle(self, x, y, r, c): self.ell((x - r, y - r, x + r, y + r), c)
    def grid(self, x0, y0, cols, rows, dx, dy, c, w=1, h=1):
        for i in range(cols):
            for j in range(rows): self.rect((x0 + i * dx, y0 + j * dy, x0 + i * dx + w - 1, y0 + j * dy + h - 1), c)
    def fan(self, x, y, r, blade, hub=DGREY, n=5):                         # a round fan seen from the front
        for k in range(n):
            a = 2 * math.pi * k / n
            b = a + 0.55 * 2 * math.pi / n                                # each blade leaves a gap to the next
            pts = [(x, y), (x + r * math.cos(a), y + r * math.sin(a)), (x + r * math.cos(b), y + r * math.sin(b))]
            self.poly(pts, blade)
        self.circle(x, y, max(1, r // 3), hub)


def punch_card(p):
    p.poly([(4, 8), (8, 4), (44, 4), (44, 28), (4, 28)], CARD)              # the card, one corner cut off
    p.rect((4, 7, 44, 7), RED)
    for c in range(19):                                                    # the punched holes, a few per column
        for r in range(6):
            if (c * 7 + r * 3) % 5 == 0: p.rect((6 + 2 * c, 10 + 3 * r, 6 + 2 * c, 11 + 3 * r), INK)


def usb_stick(p):
    p.arc((2, 14, 10, 22), 0, 360, DGREY, 2)                               # the loop for a key ring
    p.rrect((8, 12, 32, 24), BLU, 3)                                       # the body
    p.rect((14, 16, 26, 20), WHT)                                          # its label
    p.rect((32, 13, 44, 23), SILV)                                         # the metal plug
    p.rect((36, 15, 38, 17), INK); p.rect((36, 19, 38, 21), INK)
    p.dot(11, 18, GRN)                                                     # the light


def ram_stick(p):
    p.rect((3, 10, 44, 25), PCB)                                           # the board
    for k in range(8): p.rect((5 + k * 5, 13, 8 + k * 5, 20), INK)         # the memory chips
    p.rect((14, 21, 30, 23), WHT)                                          # the sticker
    for x in range(4, 44, 2):                                              # the gold contacts, with a notch
        if not 22 <= x <= 24: p.rect((x, 26, x, 28), GOLD)
    p.rect((3, 26, 44, 26), PCB)


def cpu_chip(p):
    p.rect((10, 2, 38, 29), PCB)                                           # the green carrier
    for k in range(13):                                                    # gold pads round the edge
        p.dot(11 + 2 * k, 3, GOLD); p.dot(11 + 2 * k, 28, GOLD)
        if k < 12: p.dot(11, 5 + 2 * k, GOLD); p.dot(37, 5 + 2 * k, GOLD)
    p.rect((15, 7, 33, 24), SILV)                                          # the metal lid
    p.rect((18, 12, 30, 13), DGREY); p.rect((18, 16, 26, 17), DGREY)       # its printing
    p.poly([(15, 7), (18, 7), (15, 10)], GOLD)                             # the corner mark


def cooling_fan(p):
    p.rrect((8, 1, 40, 29), DGREY, 3)                                      # the square frame
    p.circle(24, 15, 13, INK)
    for (x, y) in ((11, 4), (37, 4), (11, 26), (37, 26)): p.circle(x, y, 1, SILV)  # screw holes
    p.fan(24, 15, 12, BLU, GREY, 7)


def hard_drive(p):
    p.rect((6, 2, 42, 29), SILV)                                           # the open case
    p.circle(20, 15, 11, '#8fa3b8')                                        # the platter
    p.circle(20, 15, 3, SILV); p.circle(20, 15, 1, INK)
    p.line([(37, 25), (24, 12)], DGREY, 2); p.circle(37, 25, 3, DGREY)      # the read arm
    p.rect((34, 4, 40, 10), GOLD)                                          # the magnet
    for (x, y) in ((8, 4), (40, 27), (8, 27)): p.dot(x, y, INK)


def solid_state_drive(p):
    p.rect((4, 6, 40, 28), INK)                                            # the slim case
    p.rect((8, 10, 32, 24), WHT)                                           # the big label
    p.rect((8, 10, 32, 13), ORG)
    p.rect((10, 16, 26, 17), GREY); p.rect((10, 20, 22, 21), GREY)
    p.rect((40, 10, 44, 24), GOLD)                                         # the connector


def graphics_card(p):
    p.rect((2, 8, 6, 28), SILV)                                            # the bracket and its ports
    p.rect((3, 11, 5, 13), INK); p.rect((3, 16, 5, 18), INK); p.rect((3, 21, 5, 24), INK)
    p.rect((6, 6, 46, 24), INK)                                            # the cooler
    p.rect((6, 22, 46, 24), RED)
    for x in (16, 36): p.circle(x, 14, 7, DGREY); p.fan(x, 14, 6, GREY, RED, 7)  # two fans
    p.rect((6, 25, 46, 26), PCB)
    for x in range(10, 34, 2): p.rect((x, 27, x, 28), GOLD)                # the slot contacts


def motherboard(p):
    p.rect((4, 1, 44, 29), PCB)                                            # the board
    p.rect((6, 3, 12, 12), SILV)                                           # the back ports
    p.rect((16, 5, 26, 15), SILV); p.rect((18, 7, 24, 13), DGREY)          # the processor socket
    for x in (30, 33): p.rect((x, 3, x + 1, 20), INK)                      # memory slots
    for y in (19, 24): p.rect((8, y, 28, y + 1), INK)                      # expansion slots
    for (x, y) in ((14, 18), (28, 18), (14, 4), (38, 26)): p.circle(x, y, 1, GOLD)  # capacitors
    p.circle(37, 10, 2, SILV)                                              # the clock battery
    p.rect((34, 22, 41, 27), DGREY)                                        # the chipset


def power_supply(p):
    p.rect((4, 6, 34, 29), DGREY)                                          # the box
    p.circle(17, 17, 9, INK)
    for k in range(-8, 9, 3): p.line([(17 + k, 9), (17 + k, 25)], GREY)    # the fan grille
    p.rect((26, 8, 32, 12), YEL); p.poly([(28, 11), (29, 9), (30, 11)], INK)  # the warning sticker
    p.rect((27, 24, 31, 27), RED)                                          # the switch
    for k, c in enumerate((RED, YEL, INK, ORG)):                           # the bundle of cables
        p.line([(34, 12 + 3 * k), (40, 14 + 3 * k), (44, 26 + k)], c, 2)


def computer_case(p):
    p.rect((10, 1, 38, 29), INK)                                           # the tower
    p.rect((14, 4, 30, 26), '#3a3f8f')                                     # the glass side panel
    p.arc((16, 6, 28, 18), 0, 360, PINK, 2); p.circle(22, 12, 2, GREY)     # a glowing fan inside
    p.rect((17, 21, 28, 23), PCB)                                          # a card inside
    p.rect((32, 4, 36, 26), DGREY)                                         # the front
    p.circle(34, 7, 1, CYAN)                                               # the power button
    for y in (12, 16, 20): p.rect((33, y, 35, y), GREY)
    p.rect((12, 29, 14, 29), DGREY); p.rect((34, 29, 36, 29), DGREY)


def computer_monitor(p):
    p.rect((4, 1, 44, 24), INK)                                            # the frame
    p.rect((6, 3, 42, 21), BLU)                                            # the desktop
    p.rect((10, 6, 26, 15), WHT); p.rect((10, 6, 26, 7), GREY)             # a window
    p.rect((29, 9, 39, 18), YEL); p.rect((29, 9, 39, 10), GREY)            # another
    p.rect((6, 20, 42, 21), DGREY)                                         # the task bar
    p.rect((22, 24, 26, 28), SILV); p.rect((14, 28, 34, 29), SILV)         # the stand


def mechanical_keyboard(p):
    p.rect((2, 9, 45, 28), DGREY)                                          # the case
    p.rect((2, 27, 45, 28), CYAN)                                          # its light strip
    for r in range(4):                                                     # the keys
        for c in range(13): p.rect((4 + c * 3, 11 + r * 3, 5 + c * 3, 12 + r * 3), SILV)
    p.rect((4, 11, 5, 12), RED)                                            # escape
    p.rect((13, 23, 32, 24), SILV)                                         # the space bar
    p.rect((4, 23, 9, 24), GREY); p.rect((36, 23, 43, 24), GREY)
    p.line([(24, 9), (24, 4), (32, 1)], INK)                               # the cable


def graphics_tablet(p):
    p.rrect((2, 8, 40, 29), INK, 3)                                        # the tablet
    p.rect((12, 11, 37, 26), DGREY)                                        # the drawing area
    p.line([(14, 22), (20, 15), (26, 19), (33, 13)], CYAN)                 # a stroke drawn on it
    for y in (12, 16, 20, 24): p.rect((5, y, 8, y + 2), GREY)              # the shortcut keys
    p.line([(28, 22), (46, 4)], SILV, 2); p.line([(26, 24), (28, 22)], INK, 2)  # the pen


def tablet_computer(p):
    p.rrect((4, 2, 44, 29), INK, 3)                                        # the tablet, sideways
    p.rect((7, 5, 41, 26), SCREEN)                                         # its picture: hills under a sun
    p.ell((4, 18, 26, 34), '#9be15d'); p.ell((20, 16, 46, 36), PCB)
    p.rect((45, 0, 47, 29), BG); p.rect((0, 30, 47, 35), DESK)             # trim the hills to the screen
    p.rect((4, 2, 6, 29), INK); p.rect((41, 2, 44, 29), INK); p.rect((4, 27, 44, 29), INK)
    p.circle(34, 10, 3, YEL)
    p.dot(42, 15, GREY)                                                    # the camera


def e_reader(p):
    p.rrect((12, 1, 36, 30), DGREY, 3)                                     # the reader
    p.rect((15, 4, 33, 24), WHT)                                           # the paper-like screen
    for y in range(6, 23, 2): p.rect((16, y, 32 - (3 if y % 6 == 0 else 0), y), GREY)  # lines of text
    p.rect((16, 6, 26, 6), INK)                                            # the chapter title
    p.rect((21, 26, 27, 28), INK)                                          # the button


def server_rack(p):
    p.rect((10, 0, 38, 29), INK)                                           # the cabinet
    for k in range(7):                                                     # one server per shelf
        y = 2 + 4 * k
        p.rect((12, y, 36, y + 2), DGREY)
        p.dot(14, y + 1, GRN); p.dot(16, y + 1, GRN if k % 3 else ORG)
        p.rect((20, y + 1, 33, y + 1), GREY)
    p.rect((12, 29, 14, 29), DGREY); p.rect((34, 29, 36, 29), DGREY)


def mainframe(p):
    for x in (2, 17, 32):                                                  # three tall cabinets
        p.rect((x, 2, x + 13, 29), '#cbb68a')
        p.rect((x, 2, x + 13, 4), DGREY)
    for x in (5, 20):                                                      # tape reels
        p.circle(x + 4, 11, 4, INK); p.circle(x + 4, 11, 1, SILV)
        p.circle(x + 4, 21, 4, INK); p.circle(x + 4, 21, 1, SILV)
    p.rect((34, 7, 43, 17), DGREY)                                         # the control panel
    p.grid(35, 8, 4, 4, 2, 2, RED); p.grid(36, 9, 4, 4, 2, 2, YEL)
    p.rect((34, 20, 43, 21), INK)


def network_switch(p):
    p.rect((2, 10, 45, 20), SILV)                                          # the box
    for k in range(12):                                                    # its ports and lights
        x = 4 + k * 3 + (2 if k >= 6 else 0)
        p.rect((x, 13, x + 1, 15), INK); p.dot(x, 17, GRN if k % 4 else ORG)
    for k, (x, c) in enumerate(((4, BLU), (10, YEL), (19, BLU), (28, RED), (37, PUR))):  # cables plugged in
        p.line([(x + 1, 15), (x + 1, 21), (x + 5 - 2 * k, 29)], c, 2)


def ethernet_cable(p):
    p.line([(2, 28), (10, 20), (18, 26), (24, 18)], BLU, 3)                # the cable
    p.rect((22, 10, 38, 20), SILV)                                         # the plug, big
    p.rect((24, 12, 36, 14), WHT)
    for x in range(25, 37, 2): p.rect((x, 10, x, 12), GOLD)                # its contacts
    p.poly([(26, 20), (34, 20), (32, 25), (28, 25)], BLU)                  # the boot
    p.rect((28, 6, 32, 10), GREY)                                          # the clip
    for k, c in enumerate((ORG, GRN, BLU, '#8a5a2b')): p.rect((25 + 3 * k, 16, 26 + 3 * k, 18), c)  # the coloured wires


def vr_headset(p):
    p.rect((0, 13, 47, 17), GREY)                                          # the strap
    p.rrect((8, 6, 40, 26), WHT, 6)                                        # the goggles
    p.rrect((11, 9, 37, 23), INK, 4)                                       # the front panel
    for x in (17, 31): p.circle(x, 13, 1, CYAN)                            # the tracking cameras
    p.circle(17, 20, 1, CYAN); p.circle(31, 20, 1, CYAN)
    p.poly([(20, 26), (28, 26), (26, 22), (22, 22)], DGREY)                # the nose gap


def three_d_printer(p):
    p.rect((4, 1, 6, 29), INK); p.rect((42, 1, 44, 29), INK)               # the frame
    p.rect((4, 1, 44, 3), INK)
    p.rect((6, 9, 42, 10), SILV)                                           # the gantry
    p.rect((24, 7, 30, 13), DGREY); p.poly([(26, 13), (28, 13), (27, 16)], GOLD)  # the print head and nozzle
    p.rect((8, 26, 40, 28), GREY)                                          # the bed
    p.poly([(18, 26), (20, 18), (34, 18), (36, 26)], ORG)                  # the half-printed vase
    p.rect((20, 17, 34, 18), YEL)
    p.circle(38, 6, 4, PUR); p.circle(38, 6, 1, INK)                       # the spool of filament
    p.line([(36, 9), (30, 8)], PUR)


def flatbed_scanner(p):
    p.poly([(4, 20), (12, 2), (44, 2), (40, 20)], DGREY)                   # the lid, lifted
    p.poly([(8, 18), (14, 5), (41, 5), (38, 18)], GREY)
    p.rect((2, 20, 46, 29), SILV)                                          # the base
    p.rect((5, 21, 43, 26), CYAN)                                          # the glass
    p.rect((22, 21, 24, 26), WHT)                                          # the light bar
    p.rect((38, 27, 42, 28), GRN)


def all_in_one_pc(p):
    p.rect((6, 0, 42, 20), INK)                                            # the screen
    p.rect((8, 2, 40, 18), DGREY)                                          # code on a dark editor
    for k, (w, c) in enumerate(((14, PINK), (20, CYAN), (10, YEL), (24, GRN), (16, CYAN), (8, PINK))):
        y = 4 + 2 * k; p.rect((10 + (2 if k % 2 else 0), y, 10 + w, y), c)
    p.rect((6, 20, 42, 23), SILV)                                          # the chin
    p.rect((22, 23, 26, 27), SILV)                                         # the stand
    p.rect((8, 29, 34, 31), WHT)                                           # the keyboard
    p.ell((37, 28, 42, 32), WHT)                                           # the mouse


DRAW = {s: globals()[('three_d_printer' if s == '3d-printer' else s.replace('-', '_'))] for s in ORDER}


if __name__ == '__main__':
    out = sys.argv[1]
    os.makedirs(out, exist_ok=True)
    for slug in ORDER:
        p = Pic(); DRAW[slug](p); im = p.im
        cols = sorted({c[:3] for c in im.get_flattened_data()})
        near = min(((math.dist(a, b), a, b) for a, b in itertools.combinations(cols, 2)), default=(999, None, None))
        if near[0] < MIN_DISTANCE: sys.exit(f'{slug}: colours {near[1]} and {near[2]} are only {near[0]:.0f} apart')
        im.convert('RGB').save(os.path.join(out, f'pc-{slug}.png'))
        print(f'pc-{slug}: {NAMES[slug]}, {len(cols)} colours, nearest pair {near[0]:.0f}')

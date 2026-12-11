"""Draws the Hospital theme's levels (LevelSources/hospital), one pixel per cube.

Twenty-four things of a hospital, each on a 48 x 36 board over a pale hospital mint: hospital bed, wheelchair,
stretcher, drip stand, heart monitor, first aid kit, medicine bottle, scalpel, surgical mask, medical gloves, operating
lamp, blood bag, plaster cast, arm sling, defibrillator, oxygen tank, eye chart, reflex hammer, blood pressure cuff,
walking frame, baby incubator, MRI scanner, helipad and hospital gown. Drawn from simple shapes only (no outside
artwork, and no red cross: the first aid kit wears the white cross on green); the levels are played by measured
difficulty, not in this order. The stethoscope, syringe, pill, X-ray, crutch, microscope and the hospital itself are
emoji levels already, the ambulance a land vehicle, the nurse and the doctor professions: level names stay unique.

Colours too close together merge into one when a picture is made into a level, so the script stops if any two colours
of a picture are nearer than MIN_DISTANCE (RGB).

    python3 Tools/level-art/draw_hospital.py LevelSources/hospital

The pictures are drawn 48 x 36; those whose top row and bottom row are each one colour were then made 48 x 48
by Tools/level-art/pad_to_48x48.py (six rows more above and below): run it again after drawing them.

Needs Pillow.
"""
import itertools, math, os, sys
from PIL import Image, ImageDraw

W, H = 48, 36
MIN_DISTANCE = 40
BG = '#d3ece2'                                                             # the pale mint of the wards
RED, DRED, PINK = '#e0353f', '#8f1f28', '#f4a3a8'
TEAL, DTEAL, GRN, DGRN = '#2a9d8f', '#17635a', '#3fa34d', '#1f6b2e'
BLUE, LBLUE, NAVY = '#3d7bd6', '#9cc7f0', '#22325e'
GREY, LGREY, DGREY, INK, WHT = '#8f98a6', '#bcc3ce', '#4f5664', '#262a33', '#ffffff'
YEL, ORG, DORG, SKIN = '#f5c83b', '#e07a1f', '#94470f', '#f2c39a'
ORDER = ['hospital-bed', 'wheelchair', 'stretcher', 'drip-stand', 'heart-monitor', 'first-aid-kit', 'medicine-bottle',
         'scalpel', 'surgical-mask', 'medical-gloves', 'operating-lamp', 'blood-bag', 'plaster-cast', 'arm-sling',
         'defibrillator', 'oxygen-tank', 'eye-chart', 'reflex-hammer', 'blood-pressure-cuff', 'walking-frame',
         'baby-incubator', 'mri-scanner', 'helipad', 'hospital-gown']
NAMES = {s: ' '.join(w.capitalize() for w in s.split('-')) for s in ORDER}
NAMES['mri-scanner'] = 'MRI Scanner'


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


def hospital_bed(p):
    p.rect((4, 8, 7, 30), GREY); p.rect((40, 13, 43, 30), GREY)           # head and foot boards
    p.rect((4, 21, 43, 23), GREY)                                          # the frame
    p.rect((7, 16, 40, 20), WHT)                                           # the mattress
    p.ell((8, 12, 17, 18), LBLUE)                                          # the pillow
    p.rect((17, 14, 40, 20), TEAL); p.line([(17, 14), (40, 14)], WHT)      # the blanket, turned down
    for x in (8, 39): p.line([(x, 23), (x, 30)], GREY, 2); p.circle(x, 32, 2, INK)  # legs on wheels


def wheelchair(p):
    p.ring((6, 10, 30, 34), INK, 3)                                        # the big wheel
    for a in range(0, 180, 45):
        dx, dy = 10 * math.cos(math.radians(a)), 10 * math.sin(math.radians(a))
        p.line([(18 - dx, 22 - dy), (18 + dx, 22 + dy)], GREY)            # its spokes
    p.rect((14, 14, 35, 17), BLUE); p.rect((31, 2, 34, 17), BLUE)          # the seat and the back
    p.line([(33, 2), (40, 2)], INK, 2)                                     # the push handle
    p.line([(15, 17), (9, 28)], GREY, 2); p.rect((4, 27, 10, 28), GREY)    # the footrest
    p.line([(35, 17), (38, 30)], GREY, 2); p.circle(38, 32, 2, INK)        # the little front wheel


def stretcher(p):
    p.line([(2, 14), (45, 14)], GREY, 2); p.line([(2, 21), (45, 21)], GREY, 2)  # the poles
    p.rect((6, 15, 41, 20), ORG)                                           # the canvas
    p.ell((7, 13, 15, 18), WHT)                                            # the pillow
    for x in (20, 31): p.rect((x, 14, x + 1, 21), YEL)                     # the straps
    for x in (8, 30):                                                      # the folding legs on wheels
        p.line([(x, 22), (x + 10, 30)], GREY, 2); p.line([(x + 10, 22), (x, 30)], GREY, 2)
        p.circle(x, 32, 2, INK); p.circle(x + 10, 32, 2, INK)


def drip_stand(p):
    p.line([(23, 1), (23, 31)], GREY, 2)                                   # the pole
    p.line([(15, 2), (32, 2)], GREY, 2)                                    # the hooks
    p.rrect((12, 4, 21, 16), 2, LBLUE); p.rect((14, 7, 19, 10), WHT)       # the bag and its label
    p.rect((16, 17, 17, 19), WHT)                                          # the drip chamber
    p.line([(16, 20), (12, 28), (20, 32), (36, 30), (42, 22)], LGREY)      # the tube
    for dx in (-9, -4, 5, 10): p.line([(23, 31), (23 + dx, 33)], GREY, 2); p.circle(23 + dx, 34, 1, INK)  # the base


def heart_monitor(p):
    p.rrect((4, 2, 43, 28), 2, DGREY)                                      # the monitor
    p.rect((7, 5, 40, 22), INK)                                            # the screen
    p.line([(8, 15), (16, 15), (18, 12), (20, 15), (22, 15), (24, 7), (26, 20), (28, 15), (39, 15)], GRN)  # a heartbeat
    p.circle(35, 8, 1, RED); p.circle(37, 8, 1, RED); p.poly([(34, 9), (38, 9), (36, 11)], RED)  # a little heart
    for x in (9, 14, 19): p.circle(x, 25, 1, LGREY)                        # the knobs
    p.rect((21, 29, 26, 32), DGREY); p.rect((13, 33, 34, 35), DGREY)      # the stand


def first_aid_kit(p):
    p.arc((16, 2, 31, 14), 180, 360, DGRN, 3)                              # the handle
    p.rrect((5, 8, 42, 33), 3, GRN)                                        # the box
    p.line([(5, 13), (42, 13)], DGRN)                                      # the lid
    p.rect((20, 16, 27, 31), WHT); p.rect((15, 20, 32, 27), WHT)           # the white cross
    p.rect((9, 11, 12, 15), YEL); p.rect((35, 11, 38, 15), YEL)            # the catches


def medicine_bottle(p):
    p.rect((10, 2, 27, 8), WHT)                                            # the cap
    for x in range(11, 27, 3): p.line([(x, 2), (x, 8)], LGREY)
    p.rect((12, 9, 25, 10), DORG)                                          # the neck
    p.rrect((8, 11, 29, 34), 3, ORG)                                       # the brown glass
    p.rect((10, 17, 27, 28), WHT)                                          # the label
    for y in (20, 23, 26): p.line([(12, y), (25 if y < 26 else 19, y)], LGREY)
    for (x, y) in ((35, 30), (41, 27), (38, 33)):                          # a few tablets beside it
        p.ell((x - 3, y - 2, x + 3, y + 2), WHT); p.line([(x, y - 2), (x, y + 2)], LGREY)


def scalpel(p):
    p.rect((2, 7, 45, 28), LBLUE)                                          # the blue surgical cloth
    p.rrect((4, 16, 29, 20), 1, GREY)                                      # the handle
    for x in range(8, 24, 3): p.line([(x, 17), (x, 19)], DGREY)            # its grip
    p.poly([(29, 16), (37, 15), (44, 18), (37, 20), (29, 20)], LGREY)      # the blade
    p.line([(30, 20), (37, 20), (44, 18)], WHT)                            # its sharp edge


def surgical_mask(p):
    p.arc((0, 8, 14, 28), 90, 270, WHT, 2); p.arc((33, 8, 47, 28), 270, 90, WHT, 2)  # the ear loops
    p.rrect((7, 8, 40, 28), 4, LBLUE)                                      # the mask
    for y in (13, 18, 23): p.line([(8, y), (39, y)], BLUE)                 # its pleats
    p.line([(17, 9), (30, 9)], GREY, 2)                                    # the nose wire


def medical_gloves(p):
    for x0 in (3, 26):                                                     # two blue gloves, fingers up
        p.rect((x0 + 2, 16, x0 + 15, 28), BLUE)                            # the palm
        for k, top in enumerate((5, 3, 4, 7)): p.rrect((x0 + 2 + k * 3, top, x0 + 4 + k * 3, 17), 1, BLUE)  # the fingers
        p.poly([(x0 + 15, 20), (x0 + 19, 13), (x0 + 21, 14), (x0 + 17, 24)], BLUE)  # the thumb
        p.rect((x0 + 1, 28, x0 + 16, 34), LBLUE)                           # the cuff
        for k in range(1, 4): p.line([(x0 + 2 + k * 3 + 2, 6), (x0 + 2 + k * 3 + 2, 16)], NAVY)


def operating_lamp(p):
    p.rect((22, 0, 25, 6), DGREY); p.line([(23, 6), (23, 9)], DGREY, 3)    # the ceiling arm
    p.ell((4, 8, 43, 32), LGREY); p.ell((6, 10, 41, 30), WHT)              # the lamp head
    for (x, y) in ((23, 20), (14, 16), (32, 16), (14, 24), (32, 24), (23, 13), (23, 27)):
        p.circle(x, y, 3, YEL)                                             # its bulbs


def blood_bag(p):
    p.rect((14, 2, 33, 6), WHT); p.ell((21, 3, 26, 6), BG)                 # the top with its hanging hole
    p.rrect((12, 5, 35, 30), 3, RED)                                       # the bag
    p.rect((16, 10, 31, 20), WHT)                                          # the label
    for y in (13, 16): p.line([(18, y), (29, y)], GREY)
    p.rect((22, 31, 25, 33), DRED); p.line([(23, 34), (40, 34)], DRED)     # the port and the tube


def plaster_cast(p):
    p.rect((0, 12, 6, 24), SKIN)                                           # the knee
    p.rrect((5, 11, 40, 25), 3, WHT)                                       # the white cast round the leg
    p.poly([(34, 11), (44, 6), (46, 10), (40, 25)], WHT)                   # round the foot
    for x in range(10, 38, 5): p.line([(x, 11), (x + 3, 25)], LGREY)       # the bandage turns
    p.rect((42, 2, 46, 7), SKIN)                                           # the toes
    p.line([(13, 16), (16, 19), (19, 16)], BLUE); p.line([(24, 15), (29, 20)], RED)  # get-well scribbles
    p.circle(31, 21, 1, BLUE)


def arm_sling(p):
    p.circle(24, 0, 6, SKIN)                                               # the chin, at the top
    p.rect((6, 6, 41, 35), LBLUE)                                          # the shirt
    p.line([(18, 6), (12, 20)], TEAL, 3); p.line([(30, 6), (36, 24)], TEAL, 3)  # the strap round the neck
    p.rect((10, 19, 36, 26), WHT)                                          # the arm in its cast
    p.poly([(9, 18), (38, 22), (34, 31), (12, 29)], TEAL)                  # the sling holding it
    p.rect((36, 19, 42, 25), SKIN)                                         # the hand
    p.line([(12, 29), (34, 31)], DTEAL)


def defibrillator(p):
    p.rrect((5, 5, 42, 33), 3, YEL)                                        # the box
    p.rect((9, 9, 22, 18), INK)                                            # the screen
    p.line([(10, 14), (13, 14), (15, 11), (17, 16), (21, 14)], WHT)
    p.circle(15, 26, 3, RED)                                               # the shock button
    p.circle(31, 11, 3, RED); p.circle(36, 11, 3, RED); p.poly([(28, 12), (39, 12), (33, 19)], RED)  # the heart
    p.line([(34, 10), (32, 14), (35, 14), (33, 18)], WHT)                  # with its bolt
    p.rect((26, 24, 30, 30), DGREY); p.rect((33, 24, 37, 30), DGREY)       # the two pads


def oxygen_tank(p):
    p.rect((18, 0, 23, 5), GREY); p.rect((15, 3, 26, 5), GREY)             # the valve
    p.ell((26, 0, 32, 6), WHT); p.line([(29, 3), (30, 1)], INK)            # the gauge
    p.ell((12, 5, 29, 14), GRN); p.rect((12, 9, 29, 34), GRN)              # the green cylinder
    p.rect((14, 18, 27, 24), WHT)                                          # its label
    p.line([(25, 2), (34, 8), (38, 18)], LBLUE, 2)                         # the tube
    p.poly([(34, 18), (42, 18), (44, 26), (32, 26)], LBLUE)                # the mask


def eye_chart(p):
    p.rect((9, 1, 38, 34), WHT)                                            # the chart
    def e(x, y, s, way):                                                   # a tumbling E, s pixels a stroke
        L = 5 * s
        bars = [(0, 0), (0, 2 * s), (0, 4 * s)]
        for (dx, dy) in bars:
            box = (x + dx, y + dy, x + dx + L - 1, y + dy + s - 1) if way == 'r' else (x + dy, y + dx, x + dy + s - 1, y + dx + L - 1)
            p.rect(box, INK)
        spine = (x, y, x + s - 1, y + L - 1) if way == 'r' else (x, y, x + L - 1, y + s - 1)
        p.rect(spine, INK)
    e(19, 3, 2, 'r')                                                       # the big one, then smaller rows
    e(14, 16, 1, 'r'); e(21, 16, 1, 'r'); e(28, 16, 1, 'r')
    p.line([(12, 23), (35, 23)], RED)                                      # the line you should read
    for x in range(13, 35, 4): p.rect((x, 26, x + 2, 28), INK)
    for x in range(14, 34, 3): p.rect((x, 31, x + 1, 32), INK)


def reflex_hammer(p):
    p.line([(6, 32), (30, 12)], GREY, 3)                                   # the handle
    p.line([(8, 30), (14, 25)], DGREY, 3)                                  # the grip
    p.poly([(23, 5), (41, 3), (36, 20)], RED)                              # the triangular rubber head
    p.line([(23, 5), (36, 20)], DRED, 2)


def blood_pressure_cuff(p):
    p.rrect((3, 4, 30, 18), 2, NAVY)                                       # the cuff
    p.line([(4, 11), (29, 11)], DGREY)
    p.line([(16, 19), (16, 26), (26, 30)], DGREY, 2); p.ell((25, 26, 35, 34), DGREY)  # the tube and the pump
    p.line([(28, 9), (36, 9)], DGREY, 2)
    p.ell((34, 2, 46, 16), DGREY); p.ell((35, 3, 45, 15), WHT)             # the dial
    p.line([(40, 9), (43, 5)], RED, 2)


def walking_frame(p):
    p.line([(8, 6), (40, 6)], GREY, 3)                                     # the top bar
    for x in (9, 39): p.line([(x, 6), (x - 3, 31)], GREY, 3)              # the legs
    for x in (16, 32): p.line([(x, 6), (x - 2, 31)], GREY, 2)
    p.line([(7, 18), (40, 18)], GREY, 2)                                   # the cross bar
    p.rect((10, 3, 16, 8), BLUE); p.rect((32, 3, 38, 8), BLUE)            # the hand grips
    for x in (6, 36): p.circle(x, 32, 2, INK)                              # the wheels
    for x in (14, 30): p.rect((x - 1, 31, x + 1, 34), INK)                 # the rubber feet


def baby_incubator(p):
    p.rrect((7, 4, 40, 22), 4, LBLUE); p.d.rounded_rectangle((7, 4, 40, 22), 4, outline=rgb(WHT))  # the clear hood
    p.circle(12, 15, 2, WHT); p.circle(35, 15, 2, WHT)                     # the arm holes
    p.ell((14, 14, 34, 21), YEL)                                           # the blanket
    p.circle(17, 15, 3, SKIN)                                              # the baby's head
    p.rect((9, 23, 38, 30), GREY)                                          # the cabinet
    for x in (11, 36): p.circle(x, 32, 2, GREY)


def mri_scanner(p):
    p.rrect((5, 2, 42, 30), 4, WHT)                                        # the housing
    p.line([(5, 26), (42, 26)], TEAL, 2)                                   # its stripe
    p.ell((13, 5, 34, 24), LGREY); p.ell((16, 8, 31, 21), DGREY)           # the bore
    p.rect((21, 16, 47, 19), LBLUE)                                        # the bed sliding in
    p.rect((32, 20, 34, 33), LGREY); p.rect((27, 33, 40, 34), LGREY)       # its stand


def helipad(p):
    p.ell((5, 1, 42, 35), DGREY)                                           # the pad on the roof
    p.ring((8, 4, 39, 32), YEL, 2)                                         # its painted ring
    p.rect((16, 10, 19, 26), WHT); p.rect((28, 10, 31, 26), WHT); p.rect((16, 16, 31, 19), WHT)  # the H
    for (x, y) in ((24, 1), (24, 34), (5, 18), (42, 18), (11, 5), (37, 5), (11, 31), (37, 31)):
        p.dot(x, y, YEL)                                                   # the edge lights


def hospital_gown(p):
    p.poly([(14, 2), (33, 2), (44, 12), (38, 17), (34, 13), (37, 35), (10, 35), (13, 13), (9, 17), (3, 12)], LBLUE)  # the gown
    p.ell((18, 0, 29, 7), BG)                                              # the neck
    for y in range(9, 34, 5):                                              # its little pattern
        for x in range(14 + (y % 2) * 2, 34, 5): p.dot(x, y, BLUE); p.dot(x + 1, y, BLUE)
    p.line([(10, 24), (4, 28)], WHT, 2); p.line([(37, 24), (43, 28)], WHT, 2)  # the ties


DRAW = {s: globals()[s.replace('-', '_')] for s in ORDER}


if __name__ == '__main__':
    out = sys.argv[1]
    os.makedirs(out, exist_ok=True)
    for slug in ORDER:
        p = Pic(); DRAW[slug](p); im = p.im
        cols = sorted({c[:3] for c in im.get_flattened_data()})
        near = min(((math.dist(a, b), a, b) for a, b in itertools.combinations(cols, 2)), default=(999, None, None))
        if near[0] < MIN_DISTANCE: sys.exit(f'{slug}: colours {near[1]} and {near[2]} are only {near[0]:.0f} apart')
        im.convert('RGB').save(os.path.join(out, f'hosp-{slug}.png'))
        print(f'hosp-{slug}: {NAMES[slug]}, {len(cols)} colours, nearest pair {near[0]:.0f}')

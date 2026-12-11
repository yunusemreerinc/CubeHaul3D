"""Draws the Organs theme's levels (LevelSources/organs), one pixel per cube.

Twenty-four organs of the human body as in a school anatomy chart, each on a 48 x 36 board over a pale clinic blue:
heart, brain, lungs and windpipe, liver, stomach, kidneys, small intestine, large intestine, pancreas, spleen,
gallbladder, bladder, eye, inner ear, molar, skin, biceps, thyroid, oesophagus, appendix, diaphragm, spinal cord,
voice box and tonsils. Drawn from simple shapes only (no outside artwork); the levels are played by measured
difficulty, not in this order.

Colours too close together merge into one when a picture is made into a level, so the script stops if any two colours
of a picture are nearer than MIN_DISTANCE (RGB).

    python3 Tools/level-art/draw_organs.py LevelSources/organs

The pictures are drawn 48 x 36; those whose top row and bottom row are each one colour were then made 48 x 48
by Tools/level-art/pad_to_48x48.py (six rows more above and below): run it again after drawing them.

Needs Pillow.
"""
import itertools, math, os, sys
from PIL import Image, ImageDraw

W, H = 48, 36
MIN_DISTANCE = 40
BG = '#d8ecf2'                                                             # the chart's pale clinic blue
RED, DRED, PINK, DPINK = '#d63a44', '#86202b', '#f4a3a8', '#d9707c'        # blood, muscle and soft tissue
LIVER, SPL = '#a2452f', '#7d3566'                                          # liver and kidney, spleen
GALL, DGALL = '#8cbf3f', '#4c7a1f'                                         # bile green
TAN, DTAN = '#e8b07a', '#b97a45'                                           # the gut and cartilage
YEL, CREAM, WHT = '#f2c94c', '#f6ecd2', '#ffffff'                          # nerves and fat, bone, enamel
BLUE, LBLUE, GREY, INK = '#3d6fd1', '#93bde8', '#8b93a0', '#2b2d36'        # veins, fluid, rings, shadow
ORDER = ['heart', 'brain', 'lungs', 'liver', 'stomach', 'kidneys', 'small-intestine', 'large-intestine', 'pancreas',
         'spleen', 'gallbladder', 'bladder', 'eye', 'inner-ear', 'molar', 'skin', 'biceps', 'thyroid', 'oesophagus',
         'appendix', 'diaphragm', 'spinal-cord', 'voice-box', 'tonsils']
# Brain, Lungs and Eye are emoji names already; level names stay unique across the themes.
NAMES = {s: ' '.join(w.capitalize() for w in s.split('-')) for s in ORDER}
NAMES.update({'brain': 'Human Brain', 'lungs': 'Lungs and Windpipe', 'eye': 'Human Eye'})


def rgb(h): return tuple(int(h[i:i + 2], 16) for i in (1, 3, 5)) + (255,)


class Pic:
    def __init__(self):
        self.im = Image.new('RGBA', (W, H), rgb(BG))
        self.d = ImageDraw.Draw(self.im)
    def ell(self, box, c): self.d.ellipse(box, fill=rgb(c))
    def ring(self, box, c, w=1): self.d.ellipse(box, outline=rgb(c), width=w)
    def rect(self, box, c): self.d.rectangle(box, fill=rgb(c))
    def poly(self, pts, c): self.d.polygon(pts, fill=rgb(c))
    def line(self, pts, c, w=1): self.d.line(pts, fill=rgb(c), width=w)
    def arc(self, box, a, b, c, w=1): self.d.arc(box, a, b, fill=rgb(c), width=w)
    def dot(self, x, y, c): self.d.point((x, y), fill=rgb(c))
    def circle(self, x, y, r, c): self.ell((x - r, y - r, x + r, y + r), c)
    def wave(self, x0, x1, y, amp, period, c, w=1):
        self.line([(x, y + amp * math.sin((x - x0) * 2 * math.pi / period)) for x in range(x0, x1 + 1)], c, w)


def heart(p):
    p.rect((13, 1, 17, 14), BLUE)                                          # the great vein
    p.arc((19, 1, 35, 17), 180, 360, RED, 4); p.rect((31, 8, 34, 14), RED)  # the arch of the aorta
    p.ell((11, 10, 37, 30), RED); p.poly([(12, 22), (36, 22), (22, 35)], RED)  # the heart
    p.rect((22, 6, 26, 14), BLUE)                                          # the lung artery
    p.line([(26, 13), (21, 21), (22, 33)], DRED, 2)                        # the groove between the chambers
    p.line([(15, 16), (19, 24)], DRED); p.line([(31, 15), (29, 24)], DRED)


def brain(p):
    p.ell((5, 4, 40, 28), PINK)                                            # the big brain, side on
    for (y, ph) in ((9, 0), (14, 4), (19, 8), (24, 2)):                    # its folds
        p.wave(8 if y > 8 else 12, 37 if y < 24 else 30, y, 1.5, 8 + ph % 3, DPINK)
    p.line([(13, 6), (19, 26)], DPINK)
    p.ell((26, 21, 41, 31), DPINK)                                         # the little brain
    for y in (24, 27): p.line([(29, y), (39, y)], PINK)
    p.rect((22, 25, 27, 35), TAN)                                          # the brain stem


def lungs(p):
    p.rect((21, 0, 26, 13), CREAM)                                         # the windpipe
    for y in range(1, 13, 3): p.line([(21, y), (26, y)], GREY)
    p.ell((5, 8, 22, 34), PINK); p.ell((26, 8, 43, 34), PINK)              # the two lungs
    p.ell((18, 22, 28, 34), BG)                                            # room for the heart
    p.line([(23, 13), (15, 19)], DPINK, 2); p.line([(24, 13), (32, 19)], DPINK, 2)  # the bronchi and their twigs
    for (a, b) in (((15, 19), (10, 15)), ((15, 19), (11, 26)), ((15, 19), (16, 29)), ((32, 19), (37, 14)),
                   ((32, 19), (37, 26)), ((32, 19), (31, 29))):
        p.line([a, b], DPINK)


def liver(p):
    p.poly([(3, 9), (14, 4), (32, 3), (44, 6), (45, 12), (34, 21), (20, 27), (8, 25), (3, 18)], LIVER)  # the two lobes
    p.line([(26, 4), (24, 22)], DRED)                                      # the ligament between them
    p.ell((13, 21, 21, 32), GALL); p.ell((15, 23, 19, 28), DGALL)          # the gallbladder beneath
    p.line([(18, 21), (20, 15), (27, 15)], BLUE, 2)                        # the portal vein
    p.line([(20, 13), (28, 13)], DGALL)


def stomach(p):
    p.rect((9, 0, 14, 10), TAN)                                            # the oesophagus coming in
    p.ell((8, 6, 30, 30), PINK); p.ell((16, 16, 38, 33), PINK)             # the bag of the stomach
    p.rect((34, 18, 44, 24), PINK); p.rect((40, 18, 44, 34), PINK)         # into the duodenum
    for (x0, y0, x1, y1) in ((12, 13, 24, 15), (13, 19, 30, 21), (17, 25, 34, 27)):  # the folds inside
        p.wave(x0, x1, (y0 + y1) // 2, 1, 6, DPINK)
    p.rect((33, 19, 35, 23), DPINK)                                        # the closing ring


def kidneys(p):
    p.rect((22, 0, 24, 35), RED); p.rect((25, 0, 27, 35), BLUE)            # the aorta and the great vein
    for cx in (11, 37):                                                    # a kidney each side
        p.ell((cx - 8, 5, cx + 8, 27), LIVER)
        inner = cx + 5 if cx < 24 else cx - 5
        p.ell((inner - 4, 12, inner + 4, 20), BG)                          # the dip of the bean
        p.ell((inner - 3, 13, inner + 2 if cx < 24 else inner + 3, 19), CREAM)  # the pelvis
        p.line([(cx + 2 if cx < 24 else cx - 2, 19), (cx + 2 if cx < 24 else cx - 2, 35)], CREAM, 2)  # the ureter
        p.line([(inner, 14), (24 if cx < 24 else 25, 14)], RED if cx < 24 else BLUE, 2)


def small_intestine(p):
    for k, y in enumerate(range(5, 32, 6)):                                # the coiled tube, back and forth
        p.line([(8, y), (39, y)], PINK, 4)
        x = 39 if k % 2 == 0 else 8
        if y + 6 < 32: p.arc((x - 3, y, x + 3, y + 6), 270 if k % 2 == 0 else 90, 90 if k % 2 == 0 else 270, PINK, 4)
    for y in range(5, 32, 6): p.line([(10, y), (37, y)], DPINK)
    p.line([(4, 5), (8, 5)], PINK, 4); p.line([(39, 29), (44, 29)], PINK, 4)
    p.ell((0, 0, 7, 10), TAN); p.ell((41, 24, 47, 35), TAN)                # from the stomach to the large gut


def large_intestine(p):
    p.rect((5, 4, 12, 31), TAN); p.rect((5, 4, 42, 11), TAN); p.rect((35, 4, 42, 27), TAN)  # up, across, down
    p.line([(42, 27), (30, 33), (26, 35)], TAN, 6)                         # the sigmoid bend
    for y in range(8, 31, 4): p.line([(5, y), (12, y)], DTAN)              # the pouches
    for x in range(9, 40, 4): p.line([(x, 4), (x, 11)], DTAN)
    for y in range(15, 27, 4): p.line([(35, y), (42, y)], DTAN)
    p.line([(8, 31), (8, 35)], PINK, 2)                                    # the appendix
    for y in (16, 22): p.wave(15, 31, y, 2, 7, PINK, 3)                    # the small gut inside


def pancreas(p):
    p.arc((2, 6, 22, 32), 60, 300, PINK, 5)                                # the duodenum curls round the head
    p.ell((9, 13, 21, 27), TAN)                                            # the head
    p.poly([(18, 14), (34, 11), (44, 9), (45, 14), (34, 19), (19, 24)], TAN)  # the body and tail
    for (x, y) in ((12, 18), (16, 23), (23, 17), (29, 15), (36, 13), (41, 12), (26, 20)):  # its lobules
        p.circle(x, y, 1, DTAN)
    p.line([(13, 20), (30, 16), (43, 12)], YEL)                            # the duct
    p.line([(14, 2), (14, 18)], GALL, 2)                                   # the bile duct joining it


def spleen(p):
    p.ell((8, 3, 40, 33), SPL); p.ell((22, 9, 46, 27), BG)                # a crescent
    p.ell((16, 12, 26, 24), SPL)
    p.line([(22, 14), (33, 14)], RED, 2); p.line([(22, 19), (34, 19)], BLUE, 2)  # vessels at the dip
    p.line([(33, 14), (40, 8)], RED, 2); p.line([(34, 19), (41, 24)], BLUE, 2)
    for (x, y) in ((12, 10), (13, 24), (18, 29), (17, 6)): p.dot(x, y, DRED)


def gallbladder(p):
    p.poly([(0, 0), (47, 0), (47, 8), (30, 12), (12, 11), (0, 9)], LIVER)  # the liver above
    p.ell((14, 12, 34, 33), GALL); p.ell((18, 10, 30, 22), GALL)           # the pear-shaped bag
    p.ell((18, 18, 30, 30), DGALL)                                         # the bile inside
    p.line([(30, 14), (38, 18), (38, 35)], DGALL, 2)                       # the duct down to the gut


def bladder(p):
    p.line([(6, 0), (16, 13)], DPINK, 2); p.line([(41, 0), (31, 13)], DPINK, 2)  # the two ureters
    p.ell((11, 8, 36, 31), DPINK); p.ell((13, 10, 34, 29), YEL)            # the bladder and the water inside
    p.rect((21, 29, 26, 35), DPINK)                                        # the way out
    p.wave(14, 33, 15, 1, 8, PINK)


def eye(p):
    p.rect((34, 14, 46, 21), YEL)                                          # the optic nerve
    p.ell((8, 3, 38, 33), WHT); p.ell((10, 5, 36, 31), RED); p.ell((11, 6, 35, 30), LBLUE)  # white, retina, jelly
    p.ell((3, 10, 13, 26), LBLUE)                                          # the clear cornea
    p.rect((10, 9, 12, 14), BLUE); p.rect((10, 22, 12, 27), BLUE)          # the iris
    p.ell((11, 13, 17, 23), WHT)                                           # the lens
    p.circle(34, 18, 1, YEL)


def inner_ear(p):
    for r in (9, 6, 3):                                                    # the snail of the cochlea
        p.arc((14 - r, 22 - r, 14 + r, 22 + r), 0, 300, TAN, 3)
    p.ring((25, 2, 37, 14), TAN, 3); p.ring((33, 9, 45, 21), TAN, 3); p.ring((22, 10, 32, 22), TAN, 3)  # the canals
    p.ell((20, 15, 30, 25), DTAN)                                          # the hall between them
    p.line([(30, 24), (40, 30), (47, 30)], YEL, 3)                         # the hearing nerve
    p.line([(22, 22), (16, 22)], DTAN, 2)


def molar(p):
    p.rect((0, 22, 47, 35), DPINK)                                         # the gum
    p.poly([(12, 4), (18, 2), (24, 5), (30, 2), (36, 4), (37, 16), (34, 22), (33, 34), (27, 34), (25, 24), (23, 24),
            (21, 34), (15, 34), (14, 22), (11, 16)], CREAM)                # dentine, crown and two roots
    p.line([(12, 4), (18, 2), (24, 5), (30, 2), (36, 4)], WHT, 3)          # the enamel cap
    p.rect((11, 4, 13, 16), WHT); p.rect((35, 4, 37, 16), WHT)
    p.ell((18, 9, 30, 19), PINK); p.rect((18, 16, 20, 31), PINK); p.rect((28, 16, 30, 31), PINK)  # the pulp
    p.line([(19, 17), (19, 31)], RED); p.line([(29, 17), (29, 31)], RED)


def skin(p):
    p.rect((0, 6, 47, 9), TAN)                                             # the outer layer
    p.rect((0, 10, 47, 24), PINK)                                          # the dermis
    p.rect((0, 25, 47, 35), YEL)                                           # the fat beneath
    for x in range(3, 47, 6): p.ring((x - 2, 27, x + 2, 32), TAN)           # its fat cells
    p.line([(14, 0), (14, 20)], INK, 2); p.ell((12, 18, 16, 23), TAN)     # a hair and its root
    p.wave(0, 47, 21, 1, 12, RED)                                          # a blood vessel
    for k in range(4): p.ring((32, 14 + k * 2, 36, 17 + k * 2), TAN)       # a sweat gland
    p.line([(34, 14), (34, 6)], TAN)


def biceps(p):
    p.rect((1, 4, 46, 7), CREAM)                                           # the upper arm bone above
    p.line([(4, 9), (10, 19)], WHT, 2); p.line([(44, 9), (38, 19)], WHT, 2)  # the tendons
    p.ell((8, 12, 40, 30), RED)                                            # the muscle belly
    for y in (17, 21, 25): p.line([(12, y), (36, y)], DRED)                # its fibres
    p.rect((1, 31, 46, 34), CREAM)


def thyroid(p):
    p.rect((18, 0, 29, 35), CREAM)                                         # the windpipe
    for y in range(2, 36, 4): p.line([(18, y), (29, y)], GREY)
    p.ell((6, 8, 21, 32), DPINK); p.ell((26, 8, 41, 32), DPINK)            # the two wings of the butterfly
    p.rect((18, 19, 29, 25), DPINK)                                        # the bridge between them
    p.line([(13, 11), (13, 29)], RED); p.line([(34, 11), (34, 29)], RED)


def oesophagus(p):
    p.rect((0, 20, 47, 22), RED)                                           # the diaphragm it passes
    p.ell((14, 0, 34, 8), PINK)                                            # the throat
    p.line([(24, 4), (24, 22), (21, 28)], PINK, 8)                         # the tube
    for y in range(8, 20, 3): p.line([(21, y), (27, y)], DPINK)            # its muscle rings
    p.ell((12, 23, 34, 35), PINK); p.ell((25, 27, 45, 35), PINK)           # into the stomach
    p.wave(17, 38, 30, 1, 6, DPINK)


def appendix(p):
    p.rect((14, 0, 32, 25), TAN)                                           # the start of the large gut
    for y in (5, 11, 17, 23): p.line([(14, y), (32, y)], DTAN)
    p.line([(32, 14), (47, 14)], PINK, 5)                                  # the small gut joins it
    p.ell((14, 20, 32, 30), TAN)
    p.line([(18, 29), (14, 33), (6, 34), (3, 31)], PINK, 3)                # the little worm of the appendix


def diaphragm(p):
    for y in (2, 7, 12): p.arc((2, y, 45, y + 30), 190, 350, CREAM, 2)    # the ribs
    p.ell((6, 8, 22, 27), PINK); p.ell((26, 8, 42, 27), PINK)              # the lungs
    p.ell((2, 20, 45, 46), RED); p.ell((5, 23, 42, 46), BG)                # the dome of muscle
    p.arc((16, 20, 31, 30), 200, 340, WHT, 2)                              # the tendon at its top


def spinal_cord(p):
    for y in range(0, 36, 6):                                              # the bones and the discs
        p.rect((10, y, 21, y + 4), CREAM); p.rect((10, y + 5, 21, y + 5), LBLUE)
    p.rect((24, 0, 28, 35), YEL)                                           # the cord behind them
    for y in range(3, 36, 6):                                              # nerves out on both sides
        p.line([(28, y), (38, y + 2), (47, y + 2)], YEL); p.line([(24, y), (22, y + 2)], YEL)
    for y in range(0, 36, 6): p.rect((22, y, 23, y + 4), CREAM)


def voice_box(p):
    p.ell((6, 2, 41, 34), PINK)                                            # the voice box seen from above
    p.arc((14, 0, 33, 12), 0, 180, DPINK, 3)                               # the lid
    p.poly([(23, 9), (13, 31), (34, 31)], INK)                             # the way down
    p.line([(23, 10), (15, 30)], WHT, 2); p.line([(24, 10), (32, 30)], WHT, 2)  # the vocal cords
    p.ell((9, 28, 17, 33), DPINK); p.ell((30, 28, 38, 33), DPINK)


def tonsils(p):
    p.ell((3, 1, 44, 35), RED)                                             # the lips
    p.ell((6, 4, 41, 32), DRED)                                            # the mouth
    p.rect((10, 4, 37, 7), WHT)                                            # the top teeth
    for x in range(14, 37, 5): p.line([(x, 4), (x, 7)], DRED)
    p.rect((22, 8, 25, 15), PINK); p.circle(23, 15, 2, PINK)               # the uvula
    p.ell((9, 11, 17, 22), DPINK); p.ell((30, 11, 38, 22), DPINK)          # the two tonsils
    p.ell((10, 20, 37, 33), PINK)                                          # the tongue
    p.line([(23, 22), (23, 30)], DPINK)


DRAW = {s: globals()[s.replace('-', '_')] for s in ORDER}


if __name__ == '__main__':
    out = sys.argv[1]
    os.makedirs(out, exist_ok=True)
    for slug in ORDER:
        p = Pic(); DRAW[slug](p); im = p.im
        cols = sorted({c[:3] for c in im.get_flattened_data()})
        near = min(((math.dist(a, b), a, b) for a, b in itertools.combinations(cols, 2)), default=(999, None, None))
        if near[0] < MIN_DISTANCE: sys.exit(f'{slug}: colours {near[1]} and {near[2]} are only {near[0]:.0f} apart')
        im.convert('RGB').save(os.path.join(out, f'organ-{slug}.png'))
        print(f'organ-{slug}: {NAMES[slug]}, {len(cols)} colours, nearest pair {near[0]:.0f}')

"""Draws the Professions theme's levels (LevelSources/professions), one pixel per cube.

Twelve jobs, each a person from the waist up in the hat, clothes and with the tools of the job, on a 48 x 36 board of
the place they work: chef, doctor, builder, police officer, firefighter, farmer, painter, mail carrier, pilot, teacher,
scientist and librarian, from the plainest to the busiest. Four people each have a light, a medium and a dark skin. None of
them is a level of Space (its astronaut). Drawn from simple shapes only (no outside artwork).

Colours too close together merge into one when a picture is made into a level, so the script stops if any two colours
of a picture are nearer than MIN_DISTANCE (RGB).

    python3 Tools/level-art/draw_professions.py LevelSources/professions

Needs Pillow.
"""
import itertools, math, os, sys
from PIL import Image, ImageDraw

W, H = 48, 36
MIN_DISTANCE = 40
LIGHT, MEDIUM, DARK = '#f3cfa6', '#c68642', '#8d5524'
HAIR, INK, WHT, RED, YEL, BLU, NAVY, GRN, GOLD, GREY = ('#4a2f1d', '#1d2333', '#ffffff', '#e63946', '#ffd23f',
                                                       '#2f6fd1', '#1f2f5a', '#2e9e4f', '#e0a800', '#9aa3b2')
ORDER = ['chef', 'doctor', 'builder', 'police-officer', 'firefighter', 'farmer', 'painter', 'mail-carrier', 'pilot',
         'teacher', 'scientist', 'librarian']
NAMES = {'chef': 'Chef', 'doctor': 'Doctor', 'builder': 'Builder', 'police-officer': 'Police Officer',
         'firefighter': 'Firefighter', 'farmer': 'Farmer', 'painter': 'Painter', 'mail-carrier': 'Mail Carrier',
         'pilot': 'Pilot', 'teacher': 'Teacher', 'scientist': 'Scientist', 'librarian': 'Librarian'}
SKIN = {'chef': DARK, 'doctor': MEDIUM, 'builder': MEDIUM, 'police-officer': DARK, 'firefighter': DARK,
        'farmer': LIGHT, 'painter': MEDIUM, 'mail-carrier': LIGHT, 'pilot': DARK, 'teacher': LIGHT, 'scientist': MEDIUM,
        'librarian': LIGHT}
BACK = {'chef': '#bfe3ef', 'doctor': '#cdeedd', 'builder': '#9fd4f5', 'police-officer': '#dfe3ea',
        'firefighter': '#ffd9b0', 'farmer': '#9fd4f5', 'painter': '#f4ead7', 'mail-carrier': '#d9e4ec',
        'pilot': '#8ec9f0', 'teacher': '#dbe8d0', 'scientist': '#c9d6e6', 'librarian': '#c9b38a'}


def rgb(h): return tuple(int(h[i:i + 2], 16) for i in (1, 3, 5)) + (255,)


class Pic:
    def __init__(self, back):
        self.im = Image.new('RGBA', (W, H), rgb(back))
        self.d = ImageDraw.Draw(self.im)
    def ell(self, box, c): self.d.ellipse(box, fill=rgb(c))
    def rect(self, box, c): self.d.rectangle(box, fill=rgb(c))
    def poly(self, pts, c): self.d.polygon(pts, fill=rgb(c))
    def line(self, pts, c, w=1): self.d.line(pts, fill=rgb(c), width=w)
    def dot(self, x, y, c): self.d.point((x, y), fill=rgb(c))
    def rrect(self, box, c, r=4): self.d.rounded_rectangle(box, radius=r, fill=rgb(c))
    def person(self, skin, shirt, cx=24, top=6, hair=HAIR):
        """Someone from the waist up: the body to the bottom of the board, a head with eyes and a smile."""
        self.rrect((cx - 12, top + 16, cx + 12, H + 4), shirt, 5)
        self.rect((cx - 2, top + 12, cx + 2, top + 17), skin)
        self.ell((cx - 7, top, cx + 7, top + 14), skin)
        if hair: self.d.chord((cx - 7, top - 1, cx + 7, top + 9), 180, 360, fill=rgb(hair))
        self.dot(cx - 3, top + 7, INK); self.dot(cx + 3, top + 7, INK)
        self.d.arc((cx - 3, top + 8, cx + 3, top + 12), 20, 160, fill=rgb(INK))


def chef(p, skin):
    p.person(skin, WHT, hair=None)
    p.rect((17, 0, 31, 6), WHT)                                          # the tall hat
    for x in (15, 21, 27): p.ell((x, -4, x + 8, 4), WHT)
    p.rect((17, 6, 31, 7), GREY)                                         # its band
    p.poly([(20, 22), (28, 22), (24, 27)], RED)                          # the neckerchief
    for y in (27, 31): p.dot(20, y, GREY); p.dot(28, y, GREY)            # two rows of buttons


def doctor(p, skin):
    p.person(skin, WHT)
    p.poly([(20, 22), (28, 22), (24, 30)], '#6cb4e8')                    # the shirt under the white coat
    p.d.arc((17, 18, 31, 32), 0, 180, fill=rgb(INK), width=1)            # the stethoscope
    p.ell((22, 30, 26, 34), GREY)
    p.rect((29, 26, 33, 29), RED); p.rect((30, 25, 32, 30), RED)         # a red cross on the pocket
    p.rect((30, 27, 32, 27), WHT); p.rect((31, 26, 31, 29), WHT)


def builder(p, skin):
    p.rect((0, 30, W - 1, H - 1), '#c9b38a')                             # the site
    p.person(skin, BLU)
    p.rrect((13, 22, 35, H + 4), '#ff8c2b', 4)                           # the hi-vis vest
    p.rect((13, 28, 35, 29), '#d9dde4'); p.rect((22, 22, 26, 35), BLU)
    p.d.chord((15, 0, 33, 14), 180, 360, fill=rgb(YEL)); p.rect((14, 6, 34, 7), YEL)  # the hard hat
    p.line([(40, 34), (42, 20)], '#8a5a2b', 2); p.rect((38, 17, 46, 21), GREY)  # a hammer


def police_officer(p, skin):
    p.person(skin, NAVY)
    p.poly([(20, 22), (28, 22), (24, 26)], '#8fc1f0')                    # the collar
    p.line([(24, 25), (24, 33)], INK, 2)                                 # the tie
    p.rect((15, 2, 33, 7), NAVY); p.rect((13, 7, 35, 9), INK)            # the cap and its peak
    p.ell((22, 3, 26, 7), GOLD)                                          # the badge on it
    p.poly([(29, 26), (33, 26), (33, 30), (31, 32), (29, 30)], GOLD)     # the badge on the chest
    p.rect((14, 24, 17, 26), '#4d6aa8')                                  # a shoulder patch


def firefighter(p, skin):
    for (x, h) in ((2, 10), (8, 14), (40, 12), (45, 9)):                 # flames behind
        p.poly([(x - 4, 36), (x, 36 - h), (x + 4, 36)], '#ff6a1f')
        p.poly([(x - 2, 36), (x, 36 - h // 2), (x + 2, 36)], YEL)
    p.person(skin, '#3d3d46')
    for y in (27, 31): p.rect((12, y, 36, y), YEL)                       # the reflective stripes
    p.d.chord((13, -2, 35, 14), 180, 360, fill=rgb(RED)); p.rect((10, 6, 38, 8), RED)  # the helmet and its brim
    p.rrect((21, 0, 27, 6), YEL, 1)                                      # its front shield


def farmer(p, skin):
    p.rect((0, 24, W - 1, H - 1), '#7ccc5a')                             # the field
    for x in range(2, 46, 6): p.line([(x, 24), (x + 2, 35)], '#5aa64a')  # its rows
    p.person(skin, RED)
    for x in range(13, 36, 4): p.line([(x, 22), (x, 35)], '#a8202d')     # the check shirt
    p.rect((17, 26, 31, 35), BLU); p.rect((17, 22, 19, 26), BLU); p.rect((29, 22, 31, 26), BLU)  # overalls
    p.ell((8, 3, 40, 10), '#e9c46a'); p.ell((15, -2, 33, 8), '#e9c46a')  # the straw hat
    p.rect((15, 4, 33, 5), '#1f6b35')
    p.line([(42, 35), (42, 12)], '#8a5a2b'); p.line([(39, 12), (45, 12)], GREY)  # the pitchfork
    for x in (39, 42, 45): p.line([(x, 12), (x, 8)], GREY)


def painter(p, skin):
    p.rect((34, 6, 46, 20), WHT); p.rect((35, 7, 45, 19), '#9fd4f5')     # the canvas on the easel
    p.ell((36, 13, 42, 19), YEL); p.rect((35, 17, 45, 19), '#7ccc5a')
    p.line([(36, 20), (34, 35)], '#8a5a2b'); p.line([(44, 20), (46, 35)], '#8a5a2b')
    p.person(skin, WHT, cx=20)
    for y in range(23, 36, 3): p.rect((8, y, 32, y), NAVY)               # the striped shirt
    p.ell((12, 3, 28, 8), RED); p.rect((19, 1, 21, 3), RED)              # the beret
    p.ell((2, 24, 14, 33), '#d9b380')                                    # the palette
    for (x, y, c) in ((5, 26, RED), (8, 25, BLU), (11, 27, YEL), (6, 30, GRN)): p.ell((x - 1, y - 1, x + 1, y + 1), c)
    p.line([(27, 30), (34, 22)], '#8a5a2b'); p.dot(34, 21, RED)          # the brush


def mail_carrier(p, skin):
    p.rect((38, 14, 46, 35), BLU); p.d.chord((38, 10, 46, 18), 180, 360, fill=rgb(BLU))  # a mailbox
    p.rect((40, 18, 44, 19), INK)
    p.person(skin, '#6b9be0', cx=21)
    p.rect((12, 2, 30, 7), NAVY); p.rect((12, 7, 33, 8), INK)            # the cap
    p.line([(10, 22), (32, 35)], '#8a5a2b', 3)                           # the bag strap
    p.rect((2, 27, 13, 35), '#8a5a2b'); p.rect((2, 27, 13, 29), NAVY)  # the bag
    p.rect((30, 20, 38, 26), WHT); p.line([(30, 20), (34, 23), (38, 20)], GREY)  # a letter in hand
    p.rect((36, 21, 37, 22), RED)                                        # its stamp


def pilot(p, skin):
    p.ell((2, 3, 12, 7), WHT); p.ell((36, 1, 46, 5), WHT)                # clouds
    p.poly([(34, 10), (46, 9), (46, 11)], GREY); p.poly([(40, 10), (37, 6), (39, 10)], GREY)  # a plane far away
    p.person(skin, NAVY)
    p.poly([(19, 22), (29, 22), (24, 30)], WHT); p.line([(24, 24), (24, 31)], INK)  # shirt and tie
    p.rect((12, 23, 16, 24), GOLD); p.rect((32, 23, 36, 24), GOLD)       # epaulettes
    p.rect((15, 2, 33, 7), WHT); p.rect((14, 7, 34, 8), INK)             # the white cap
    p.line([(20, 4), (28, 4)], GOLD); p.ell((23, 3, 25, 5), GOLD)        # its wings
    p.line([(29, 27), (33, 27)], GOLD)                                   # wings on the chest


def teacher(p, skin):
    p.rect((2, 2, 45, 22), '#c97a3a'); p.rect((3, 3, 44, 21), '#2f5d45')  # the blackboard
    font = {'A': ['010', '101', '111', '101', '101'], 'B': ['110', '101', '110', '101', '110'],
            'C': ['011', '100', '100', '100', '011']}
    for i, ch in enumerate('ABC'):                                       # ABC on it
        for r, row in enumerate(font[ch]):
            for c, bit in enumerate(row):
                if bit == '1': p.dot(5 + i * 4 + c, 5 + r, WHT)
    for k, x in enumerate((34, 38, 42)): p.rect((x - 1, 6, x, 7 + k * 2), WHT)  # a little chart
    p.person(skin, '#8a5cc7', cx=24, top=10)
    p.poly([(20, 26), (28, 26), (24, 31)], WHT)                          # the shirt collar
    p.line([(32, 31), (42, 16)], '#c97a3a', 2)                           # the pointer
    p.rect((6, 23, 18, 25), '#c97a3a'); p.rect((8, 22, 10, 22), WHT)     # the chalk ledge and chalk


def scientist(p, skin):
    p.rect((0, 9, W - 1, 10), '#8a5a2b'); p.rect((0, 20, 11, 21), '#8a5a2b'); p.rect((37, 20, W - 1, 21), '#8a5a2b')  # shelves
    for (x, y, c) in ((3, 4, GRN), (8, 5, BLU), (38, 4, RED), (43, 5, YEL), (2, 15, '#b45cff'), (41, 15, GRN)):
        p.rect((x, y, x + 2, y + 4), c); p.rect((x, y - 1, x + 2, y - 1), GREY)  # bottles
    p.person(skin, WHT, hair=GREY)
    p.rect((16, 11, 32, 14), '#6cb4e8'); p.rect((24, 11, 24, 14), INK)   # goggles
    p.poly([(19, 22), (29, 22), (24, 28)], '#8fd16a')                    # the shirt under the coat
    p.rect((33, 22, 35, 25), '#a9e1ff'); p.poly([(31, 25), (37, 25), (39, 33), (29, 33)], '#a9e1ff')  # a flask
    p.poly([(30, 29), (38, 29), (39, 33), (29, 33)], '#3ddc84')          # bubbling green
    for (x, y) in ((33, 18), (35, 15), (32, 13)): p.dot(x, y, '#3ddc84')


def librarian(p, skin):
    for (y0, y1) in ((1, 11), (12, 22), (23, 33)):                       # shelves full of books
        p.rect((0, y1, W - 1, y1 + 1), '#8a5a2b')
        x = 0
        for k in range(16):
            c = (RED, BLU, GRN, YEL, '#8a5cc7', '#ff8c2b', NAVY)[(k * 3 + y0) % 7]
            w = 2 + (k + y0) % 2
            h = (y1 - y0) - (k * 5 + y0) % 3
            p.rect((x, y1 - h, x + w - 1, y1 - 1), c)
            x += w + 1
            if x >= W: break
    p.person(skin, '#3f8f8a', top=8)
    p.rect((17, 14, 22, 17), INK); p.rect((26, 14, 31, 17), INK); p.rect((22, 15, 26, 15), INK)  # glasses
    p.rect((18, 15, 21, 16), skin); p.rect((27, 15, 30, 16), skin)
    p.dot(20, 15, INK); p.dot(28, 15, INK)
    p.rect((17, 28, 31, 35), RED); p.rect((24, 28, 24, 35), WHT)         # an open book held up


DRAW = {n: globals()[n.replace('-', '_')] for n in ORDER}

if __name__ == '__main__':
    out = sys.argv[1]
    os.makedirs(out, exist_ok=True)
    worst = []
    for name in ORDER:
        p = Pic(BACK[name])
        DRAW[name](p, SKIN[name])
        cols = list({c[:3] for c in p.im.get_flattened_data()})
        d, a, b = min((sum((x - y) ** 2 for x, y in zip(a, b)) ** 0.5, a, b) for a, b in itertools.combinations(cols, 2))
        if d < MIN_DISTANCE: worst.append(f'{name}: #%02x%02x%02x and #%02x%02x%02x are {d:.0f} apart' % (a + b))
        p.im.save(os.path.join(out, f'job-{name}.png'))
        print(f'job-{name}: {NAMES[name]}, {len(cols)} colours, nearest pair {d:.0f}')
    if worst: sys.exit('colours too close: ' + '; '.join(worst))

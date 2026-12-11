"""Draws the Cells theme's levels (LevelSources/cells), one pixel per cube.

Twenty-four living cells and cell parts as seen under a microscope, each on a 48 x 36 board over a pale cream field
of light: animal cell, plant cell, bacterium, red blood cell, white blood cell, platelets, neuron, muscle cell, fat
cell, bone cell, skin cells, egg cell, ciliated cell, yeast cell, amoeba, paramecium, euglena, diatom, guard cells,
root hair cell, stem cell, cell division, mitochondrion and chloroplast. Drawn from simple shapes only (no outside
artwork), in the bright colours of a stained slide; the levels are played by measured difficulty, not in this order.

Colours too close together merge into one when a picture is made into a level, so the script stops if any two colours
of a picture are nearer than MIN_DISTANCE (RGB).

    python3 Tools/level-art/draw_cells.py LevelSources/cells

The pictures are drawn 48 x 36; those whose top row and bottom row are each one colour were then made 48 x 48
by Tools/level-art/pad_to_48x48.py (six rows more above and below): run it again after drawing them.

Needs Pillow.
"""
import itertools, math, os, sys
from PIL import Image, ImageDraw

W, H = 48, 36
MIN_DISTANCE = 40
BG = '#f3efdc'                                                             # the microscope's field of light
MEM, CYTO, NUC, NUCL = '#c2477e', '#f6b8cf', '#6a3d9a', '#2b1a4f'          # membrane, cytoplasm, nucleus, nucleolus
GRN, DGRN, LGRN = '#3fa34d', '#1f6b2e', '#a8dc8a'
RED, DRED, PINKRED = '#d62839', '#8c1424', '#f0707c'
BLUE, LBLUE, NAVY = '#3a7bd5', '#9cc9f0', '#1f2f6b'
YEL, ORG, DORG, PEACH = '#ffd23f', '#f08c1e', '#a8520f', '#ffd9a8'
BROWN, TAN, INK, WHT = '#8a5a2b', '#e0b878', '#24262e', '#ffffff'
LILAC, LAV, TEAL = '#9d7fd6', '#d9c2f2', '#2a9d8f'
ORDER = ['animal-cell', 'plant-cell', 'bacterium', 'red-blood-cell', 'white-blood-cell', 'platelets', 'neuron',
         'muscle-cell', 'fat-cell', 'bone-cell', 'skin-cells', 'egg-cell', 'ciliated-cell', 'yeast-cell', 'amoeba',
         'paramecium', 'euglena', 'diatom', 'guard-cells', 'root-hair-cell', 'stem-cell', 'cell-division',
         'mitochondrion', 'chloroplast']
NAMES = {s: ' '.join(w.capitalize() for w in s.split('-')) for s in ORDER}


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
    def capsule(self, x0, y0, x1, y1, c):
        """A rod with round ends, x0..x1 long and y0..y1 thick."""
        h = y1 - y0
        self.ell((x0, y0, x0 + h, y1), c); self.ell((x1 - h, y0, x1, y1), c); self.rect((x0 + h // 2, y0, x1 - h // 2, y1), c)
    def wave(self, x0, x1, y, amp, period, c, w=1):
        self.line([(x, y + amp * math.sin((x - x0) * 2 * math.pi / period)) for x in range(x0, x1 + 1)], c, w)


def blob(cx, cy, r, bumps, k=0.25, phase=0.0, n=48):
    """The outline of a round blob with a few bumps (an amoeba, a platelet)."""
    return [(cx + r * (1 + k * math.sin(bumps * a + phase)) * math.cos(a), cy + r * (1 + k * math.sin(bumps * a + phase)) * 0.8 * math.sin(a))
            for a in (2 * math.pi * i / n for i in range(n))]


def animal_cell(p):
    p.ell((6, 3, 41, 32), MEM); p.ell((8, 5, 39, 30), CYTO)              # membrane and cytoplasm
    p.ell((18, 11, 30, 23), NUC); p.ell((22, 15, 26, 19), NUCL)           # the nucleus and its nucleolus
    p.ell((11, 9, 17, 12), ORG); p.ell((30, 22, 36, 25), ORG)             # two mitochondria
    for (x, y) in ((13, 20), (16, 25), (33, 11), (35, 16), (27, 27), (12, 15)): p.circle(x, y, 1, NUCL)  # ribosomes


def plant_cell(p):
    p.rect((7, 3, 40, 32), DGRN)                                           # the wall
    p.rect((9, 5, 38, 30), LGRN)                                           # the cytoplasm
    p.rect((17, 9, 35, 26), LBLUE)                                         # the big vacuole
    p.ell((10, 12, 16, 19), NUC); p.circle(13, 15, 1, NUCL)                # the nucleus, pushed to the side
    for (x, y) in ((11, 6), (21, 6), (30, 6), (11, 23), (19, 28), (29, 28), (37, 15), (37, 22)):
        p.ell((x - 2, y - 1, x + 1, y + 1), GRN)                           # chloroplasts round the edge


def bacterium(p):
    p.capsule(7, 11, 37, 24, TEAL)                                         # the rod
    p.capsule(9, 13, 35, 22, '#7fd1c7')                                    # its inside
    p.wave(13, 31, 17, 2, 7, NAVY)                                         # the loop of DNA
    p.wave(37, 46, 17, 2, 6, INK)                                          # the flagellum
    for x in (12, 18, 24, 30): p.line([(x, 11), (x - 1, 8)], INK); p.line([(x, 24), (x - 1, 27)], INK)  # pili


def red_blood_cell(p):
    p.ell((5, 4, 32, 31), RED); p.ell((12, 11, 25, 24), PINKRED)           # face on: a dimpled disc
    p.capsule(32, 21, 44, 30, RED); p.ell((36, 24, 40, 27), DRED)          # side on, its waist pinched
    p.capsule(33, 6, 43, 14, RED); p.ell((36, 9, 40, 11), PINKRED)         # and one more tilted


def white_blood_cell(p):
    p.ell((10, 5, 37, 30), LILAC); p.ell((12, 7, 35, 28), LAV)             # the cell
    p.line([(16, 18), (23, 14), (31, 19)], NUC)                             # its nucleus: three lobes on threads
    for (x, y) in ((16, 18), (23, 14), (31, 19)): p.circle(x, y, 3, NUC)
    for (x, y) in ((16, 23), (28, 24), (22, 10), (32, 21), (15, 11)): p.dot(x, y, NUCL)  # granules
    p.ell((2, 24, 10, 32), RED); p.ell((38, 3, 46, 11), RED)               # red cells drifting by
    p.ell((5, 27, 7, 29), PINKRED); p.ell((41, 6, 43, 8), PINKRED)


def platelets(p):
    for (cx, cy, r, b, ph) in ((12, 10, 5, 5, 0.3), (30, 8, 4, 4, 1.0), (20, 22, 5, 6, 2.0), (36, 24, 4, 5, 0.7), (9, 27, 3, 4, 1.5)):
        p.poly(blob(cx, cy, r, b, 0.3, ph), LILAC)                         # small ragged pieces of cell
        p.circle(cx, cy, 1, NUC); p.dot(cx + 2, cy - 1, NUC)               # their granules
    p.ell((24, 1, 34, 11), RED); p.ell((27, 4, 31, 8), PINKRED)            # beside a red cell
    p.ell((37, 14, 45, 22), RED)


def neuron(p):
    p.ell((6, 11, 18, 23), ORG); p.ell((10, 15, 14, 19), NUC)              # the cell body and nucleus
    for (a, b, c) in (((9, 12), (5, 5), (2, 4)), ((13, 11), (14, 3), (11, 1)), ((8, 21), (3, 27), (1, 31)), ((13, 23), (12, 31), (15, 34))):
        p.line([a, b], ORG, 2); p.line([b, c], ORG)                         # branching dendrites
    p.line([(5, 5), (8, 2)], ORG); p.line([(3, 27), (6, 32)], ORG)
    p.line([(18, 17), (40, 17)], ORG, 2)                                   # the axon
    for x in (20, 26, 32): p.rect((x, 15, x + 4, 19), LBLUE)               # its myelin sheath
    for (dx, dy) in ((5, -6), (6, 0), (5, 6)): p.line([(40, 17), (40 + dx, 17 + dy)], ORG); p.circle(40 + dx, 17 + dy, 1, DORG)  # terminals


def muscle_cell(p):
    p.poly([(4, 18), (12, 10), (36, 10), (43, 18), (36, 26), (12, 26)], RED)  # a long fibre
    for x in range(9, 40, 3): p.line([(x, 11), (x, 25)], DRED)              # its stripes
    for (x, y) in ((15, 12), (29, 22)): p.ell((x, y, x + 6, y + 2), NUC)    # nuclei along its side


def fat_cell(p):
    for (box, nuc) in (((12, 4, 37, 31), (27, 25, 33, 29)), ((1, 10, 13, 24), (3, 20, 7, 22)), ((36, 6, 46, 20), (41, 16, 44, 18))):
        p.ell(box, ORG)                                                    # each cell's thin rim
        x0, y0, x1, y1 = box; p.ell((x0 + 1, y0 + 1, x1 - 1, y1 - 1), YEL)  # filled with one big drop of fat
        p.ell(nuc, NUC)                                                    # its nucleus squashed to the edge


def bone_cell(p):
    for k in range(14):                                                    # the fine channels out to its neighbours
        a = 2 * math.pi * k / 14 + 0.2
        r = 15 if k % 2 else 11
        p.line([(23.5 + 6 * math.cos(a), 17 + 4 * math.sin(a)), (23.5 + r * math.cos(a), 17 + r * 0.8 * math.sin(a))], BROWN)
    p.ell((15, 11, 32, 23), TAN)                                           # the cell in its hollow
    p.ell((19, 14, 28, 20), NUC)                                           # its nucleus


def skin_cells(p):
    p.rect((4, 4, 43, 31), MEM)                                            # the cell walls between them
    for (y0, y1, w, cols) in ((5, 7, 9, CYTO), (9, 12, 7, CYTO), (14, 19, 6, PEACH), (21, 30, 5, PEACH)):
        off = 0 if y0 % 2 else 3
        for x in range(5 - off, 43, w):                                    # flatter towards the top, as they age
            p.rect((max(5, x), y0, min(42, x + w - 2), y1), cols)
            if y0 >= 14 and x + w // 2 - 1 <= 41 and x + w // 2 - 1 >= 6: p.ell((x + w // 2 - 2, (y0 + y1) // 2 - 1, x + w // 2, (y0 + y1) // 2 + 1), NUC)


def egg_cell(p):
    for k in range(18):                                                    # the small cells round it
        a = 2 * math.pi * k / 18
        p.circle(23.5 + 16 * math.cos(a), 17.5 + 15 * math.sin(a), 2, TAN)
    p.ell((9, 4, 38, 31), LBLUE)                                           # its clear coat
    p.ell((11, 6, 36, 29), '#fbe6a2')                                      # the big cell
    p.ell((19, 13, 27, 21), NUC); p.circle(23, 17, 1, NUCL)


def ciliated_cell(p):
    for x0 in (8, 19, 30):                                                 # three tall cells side by side
        p.rect((x0, 12, x0 + 9, 32), MEM); p.rect((x0 + 1, 13, x0 + 8, 31), CYTO)
        p.ell((x0 + 2, 24, x0 + 7, 29), NUC)
        for x in range(x0 + 1, x0 + 9, 2): p.line([(x, 11), (x + 1, 5)], INK)  # the cilia, all beating one way


def yeast_cell(p):
    p.ell((6, 7, 27, 28), TAN); p.ell((24, 4, 36, 15), TAN)               # a cell and the bud growing on it
    p.ell((8, 9, 25, 26), '#f3dcae'); p.ell((26, 6, 34, 13), '#f3dcae')
    p.ell((12, 13, 18, 19), LBLUE); p.ell((19, 18, 23, 22), NUC)          # vacuole and nucleus
    p.ell((30, 18, 44, 32), TAN); p.ell((32, 20, 42, 30), '#f3dcae'); p.ell((35, 23, 38, 26), NUC)  # another cell


def amoeba(p):
    p.poly(blob(23.5, 18, 14, 5, 0.38, 0.6), LBLUE)                       # the body, its false feet out
    p.poly(blob(23.5, 18, 9, 5, 0.3, 0.6), '#c9e2f7')
    p.ell((19, 14, 26, 21), NUC); p.ell((28, 19, 32, 23), GRN)             # nucleus and a swallowed meal
    p.ell((14, 20, 18, 24), WHT)                                           # the water vacuole


def paramecium(p):
    pts = [(6 + i, 17 + 9 * math.sin(math.pi * i / 36) * (0.85 + 0.15 * math.cos(math.pi * i / 18))) for i in range(37)]
    pts += [(42 - i, 17 - 9 * math.sin(math.pi * i / 36)) for i in range(37)]
    for (x, y) in pts[::2]:                                                 # the cilia all round
        p.line([(x, y), (x + (x - 24) * 0.12, y + (y - 17) * 0.35)], INK)
    p.poly(pts, LAV)                                                       # the slipper-shaped cell
    p.ell((18, 13, 28, 20), NUC); p.ell((27, 15, 29, 17), MEM)             # its two nuclei
    p.poly([(24, 24), (30, 21), (31, 24)], LILAC)                          # the oral groove
    for cx in (12, 36): p.circle(cx, 17, 2, LBLUE)                         # the star-shaped vacuoles


def euglena(p):
    p.poly([(6, 18), (14, 12), (30, 11), (38, 15), (40, 18), (38, 21), (30, 25), (14, 24)], GRN)  # the spindle body
    for (x, y) in ((13, 17), (18, 14), (24, 20), (29, 14), (19, 21)): p.ell((x, y, x + 3, y + 1), DGRN)  # chloroplasts
    p.ell((22, 15, 27, 19), NUC)                                           # the nucleus
    p.circle(36, 16, 1, RED)                                               # the eyespot
    p.wave(40, 46, 18, 3, 6, INK)                                          # the whip-like flagellum


def diatom(p):
    p.ell((3, 5, 25, 27), DORG); p.ell((5, 7, 23, 25), TAN)               # a round glass shell
    for k in range(12):
        a = 2 * math.pi * k / 12
        p.line([(14 + 3 * math.cos(a), 16 + 3 * math.sin(a)), (14 + 8 * math.cos(a), 16 + 8 * math.sin(a))], DORG)
    p.circle(14, 16, 2, DORG)
    p.capsule(27, 14, 45, 22, DORG); p.capsule(28, 15, 44, 21, YEL)        # a long one beside it
    for x in range(30, 44, 2): p.line([(x, 15), (x, 21)], DORG)
    p.line([(29, 18), (43, 18)], DORG)


def guard_cells(p):
    p.rect((5, 2, 42, 33), DGRN)                                           # the leaf's skin: cells fitted together
    for (y0, y1, xs) in ((3, 10, (6, 15, 27, 35, 42)), (12, 23, (6, 13, 35, 42)), (25, 32, (6, 12, 22, 31, 42))):
        for x0, x1 in zip(xs, xs[1:]): p.rect((x0, y0, x1 - 2, y1), LGRN)
    p.ell((12, 8, 25, 29), GRN); p.ell((22, 8, 35, 29), GRN)               # the two guard cells
    p.ell((20, 12, 27, 25), INK)                                           # the open pore between them
    for (x, y) in ((15, 13), (15, 22), (31, 13), (31, 22), (16, 18), (30, 18)): p.circle(x, y, 1, DGRN)  # chloroplasts


def root_hair_cell(p):
    for (x, y) in ((40, 4), (31, 6), (44, 13), (36, 27), (28, 31), (44, 31), (6, 31), (20, 3)): p.circle(x, y, 2, BROWN)  # soil
    p.rect((3, 18, 18, 30), DORG); p.rect((4, 19, 17, 29), TAN)            # the cell at the root's edge
    p.poly([(14, 19), (18, 19), (40, 12), (41, 16), (18, 24)], TAN)        # its long hair into the soil
    p.line([(18, 19), (40, 12)], DORG); p.line([(18, 24), (41, 16)], DORG)
    p.ell((6, 21, 11, 26), NUC); p.rect((12, 20, 16, 28), LBLUE)           # nucleus and vacuole


def stem_cell(p):
    p.ell((17, 10, 30, 25), MEM); p.ell((18, 11, 29, 24), CYTO); p.ell((21, 14, 26, 21), NUC)  # the stem cell
    for (a, b) in (((17, 13), (11, 8)), ((30, 13), (36, 8)), ((23, 25), (23, 30))):
        p.line([a, b], MEM)                                                # what it can become:
    p.ell((3, 2, 12, 9), RED); p.ell((6, 4, 9, 7), CYTO)                  # a red blood cell,
    p.ell((36, 2, 44, 9), NUC); p.line([(44, 5), (46, 5)], NUC); p.line([(38, 2), (37, 0)], NUC); p.circle(40, 5, 1, CYTO)  # a nerve cell
    p.poly([(14, 31), (18, 29), (30, 29), (34, 31), (30, 33), (18, 33)], RED); p.ell((21, 30, 25, 32), NUC)  # and a muscle cell


def cell_division(p):
    p.ell((4, 6, 26, 29), MEM); p.ell((21, 6, 43, 29), MEM)               # one cell pinching into two
    p.ell((6, 8, 24, 27), CYTO); p.ell((23, 8, 41, 27), CYTO); p.rect((22, 13, 25, 22), CYTO)
    for cx in (14, 33):                                                    # each half with its chromosomes
        for (x, y) in ((cx - 4, 13), (cx + 1, 12), (cx - 3, 19), (cx + 2, 18)):
            p.line([(x, y), (x + 3, y + 4)], NUC, 2); p.line([(x + 3, y), (x, y + 4)], NUC, 2)


def mitochondrion(p):
    p.ell((4, 7, 43, 28), DORG); p.ell((6, 9, 41, 26), ORG)               # the outer and inner skins
    p.ell((8, 11, 39, 24), PEACH)                                          # the matrix
    for x in range(11, 37, 5):                                             # the folded inner membrane
        top = x % 2 == 1
        p.rect((x, 11 if top else 16, x + 1, 19 if top else 24), ORG)
    p.circle(25, 21, 1, DORG); p.circle(16, 14, 1, DORG)


def chloroplast(p):
    p.ell((4, 6, 43, 29), DGRN); p.ell((6, 8, 41, 27), LGRN)              # the double skin
    for (x, y) in ((10, 13), (19, 17), (28, 12), (34, 18), (14, 21)):      # stacks of thylakoids
        for k in range(3): p.rect((x, y + k * 2, x + 4, y + k * 2), GRN)
    p.line([(14, 15), (19, 19)], GRN); p.line([(23, 19), (28, 14)], GRN); p.line([(32, 14), (34, 20)], GRN)
    p.line([(18, 23), (19, 21)], GRN)
    p.circle(24, 24, 1, YEL)                                               # a starch grain


DRAW = {s: globals()[s.replace('-', '_')] for s in ORDER}


if __name__ == '__main__':
    out = sys.argv[1]
    os.makedirs(out, exist_ok=True)
    for slug in ORDER:
        p = Pic(); DRAW[slug](p); im = p.im
        cols = sorted({c[:3] for c in im.get_flattened_data()})
        near = min(((math.dist(a, b), a, b) for a, b in itertools.combinations(cols, 2)), default=(999, None, None))
        if near[0] < MIN_DISTANCE: sys.exit(f'{slug}: colours {near[1]} and {near[2]} are only {near[0]:.0f} apart')
        im.convert('RGB').save(os.path.join(out, f'cell-{slug}.png'))
        print(f'cell-{slug}: {NAMES[slug]}, {len(cols)} colours, nearest pair {near[0]:.0f}')

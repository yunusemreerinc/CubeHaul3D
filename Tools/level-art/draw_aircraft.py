"""Draws the Aircraft theme's levels (LevelSources/aircraft), one pixel per cube.

Twelve things that fly, each on a 48 x 36 board of sky with a few clouds: paper plane, hot air balloon, blimp, glider,
biplane, propeller plane, seaplane, helicopter, drone, fighter jet, cargo plane and airliner, from the plainest to the
busiest. Drawn from simple shapes only (no outside artwork).

    python3 Tools/level-art/draw_aircraft.py LevelSources/aircraft

Needs Pillow.
"""
import os, sys
from PIL import Image, ImageDraw

W, H = 48, 36
SKY, CLOUD = '#a9d8ff', '#ffffff'
RED, YEL, BLU, ORG, GRN, INK, GRY, DGR, NAVY, WIN, WATER = ('#e63946', '#ffd23f', '#3a86ff', '#ff8c2b', '#2a9d8f',
                                                           '#2b2d3a', '#c3cad6', '#6b7489', '#1d3557', '#7fc8ff',
                                                           '#2f7fc1')
ORDER = ['paper-plane', 'hot-air-balloon', 'blimp', 'glider', 'biplane', 'propeller-plane', 'seaplane', 'helicopter',
         'drone', 'fighter-jet', 'cargo-plane', 'airliner']
NAMES = {'paper-plane': 'Paper Plane', 'hot-air-balloon': 'Hot Air Balloon', 'blimp': 'Blimp', 'glider': 'Glider',
         'biplane': 'Biplane', 'propeller-plane': 'Propeller Plane', 'seaplane': 'Seaplane', 'helicopter': 'Helicopter',
         'drone': 'Drone', 'fighter-jet': 'Fighter Jet', 'cargo-plane': 'Cargo Plane', 'airliner': 'Airliner'}


def rgb(h): return tuple(int(h[i:i + 2], 16) for i in (1, 3, 5)) + (255,)


class Pic:
    def __init__(self, clouds=((2, 27, 12), (36, 3, 10))):
        self.im = Image.new('RGBA', (W, H), rgb(SKY))
        self.d = ImageDraw.Draw(self.im)
        for (x, y, w) in clouds:                                         # a few clouds
            self.ell((x, y + 1, x + w, y + 5), CLOUD); self.ell((x + w // 4, y - 1, x + 3 * w // 4, y + 4), CLOUD)
    def ell(self, box, c): self.d.ellipse(box, fill=rgb(c))
    def rect(self, box, c): self.d.rectangle(box, fill=rgb(c))
    def poly(self, pts, c): self.d.polygon(pts, fill=rgb(c))
    def line(self, pts, c, w=1): self.d.line(pts, fill=rgb(c), width=w)


def paper_plane(p):
    p.poly([(6, 22), (42, 8), (18, 20)], CLOUD)                          # the top wing
    p.poly([(18, 20), (42, 8), (22, 28)], GRY)                           # the fold underneath
    p.poly([(6, 22), (18, 20), (16, 24)], DGR)
    for x in range(1, 6, 2): p.rect((x, 24 + (5 - x) // 2, x, 24 + (5 - x) // 2), DGR)  # a dotted trail


def hot_air_balloon(p):
    p.ell((12, 1, 36, 26), RED)                                          # the envelope
    for (x0, x1, c) in ((17, 22, YEL), (26, 31, YEL)): p.ell((x0, 1, x1, 26), c)  # stripes
    p.poly([(16, 21), (32, 21), (27, 28), (21, 28)], RED)                # the throat
    p.line([(21, 28), (21, 31)], DGR); p.line([(27, 28), (27, 31)], DGR)  # ropes
    p.rect((20, 31, 28, 35), '#8a5a2b')                                  # the basket


def blimp(p):
    p.ell((4, 8, 40, 26), GRY)                                           # the envelope
    p.ell((8, 10, 30, 16), '#e4e8ef')                                    # shine
    p.poly([(4, 17), (0, 10), (6, 14)], RED); p.poly([(4, 17), (0, 24), (6, 20)], RED)  # tail fins
    p.rect((14, 16, 34, 18), RED)                                        # a band with no name on it
    p.d.rounded_rectangle((18, 26, 28, 30), radius=2, fill=rgb(DGR))     # the gondola
    for x in (20, 23, 26): p.rect((x, 27, x + 1, 28), WIN)


def glider(p):
    p.poly([(1, 16), (46, 13), (46, 17), (1, 20)], YEL)                  # long wings
    p.d.rounded_rectangle((8, 15, 42, 21), radius=3, fill=rgb(CLOUD))    # fuselage
    p.ell((30, 14, 39, 19), WIN)                                         # canopy
    p.poly([(8, 18), (4, 7), (9, 7), (14, 16)], RED)                     # tail fin
    p.rect((8, 19, 42, 19), RED)                                         # a stripe along the fuselage


def biplane(p):
    p.rect((8, 9, 36, 11), YEL); p.rect((8, 20, 36, 22), YEL)            # two wings
    for x in (12, 32): p.line([(x, 11), (x, 20)], DGR)                   # struts
    p.d.rounded_rectangle((4, 13, 38, 19), radius=3, fill=rgb(RED))      # fuselage
    p.poly([(4, 16), (1, 9), (6, 13)], RED)                              # tail
    p.ell((18, 11, 23, 14), INK)                                         # the open cockpit
    p.rect((39, 11, 40, 21), DGR)                                        # propeller
    p.ell((14, 22, 18, 26), INK); p.ell((26, 22, 30, 26), INK)           # wheels


def propeller_plane(p):
    p.d.rounded_rectangle((6, 14, 40, 21), radius=3, fill=rgb(CLOUD))    # fuselage
    p.poly([(16, 17), (28, 17), (22, 30), (16, 30)], BLU)                # the near wing
    p.poly([(18, 17), (26, 17), (22, 8), (19, 8)], '#2a6fd1')            # the far wing
    p.poly([(6, 17), (2, 8), (8, 8), (12, 15)], BLU)                     # tail
    for x in range(14, 36, 4): p.rect((x, 15, x + 1, 16), WIN)           # windows
    p.rect((40, 13, 41, 22), DGR); p.ell((39, 16, 42, 19), INK)          # propeller and spinner


def seaplane(p):
    p.rect((0, 31, W - 1, H - 1), WATER)                                 # the water it lands on
    p.d.rounded_rectangle((8, 11, 38, 17), radius=3, fill=rgb(ORG))      # fuselage
    p.rect((14, 8, 34, 9), ORG)                                          # a high wing
    p.line([(18, 9), (18, 11)], DGR); p.line([(30, 9), (30, 11)], DGR)
    p.poly([(8, 14), (4, 6), (10, 6), (12, 12)], ORG)                    # tail
    p.ell((30, 12, 35, 15), WIN)
    p.rect((39, 10, 40, 18), DGR)                                        # propeller
    for x in (14, 28): p.line([(x, 17), (x, 23)], DGR)                   # float legs
    p.d.rounded_rectangle((8, 23, 38, 27), radius=2, fill=rgb(GRY))      # the float
    p.rect((4, 31, 12, 31), CLOUD); p.rect((34, 31, 44, 31), CLOUD)      # splashes


def helicopter(p):
    p.ell((14, 11, 34, 27), RED)                                         # the cabin
    p.ell((24, 13, 33, 21), WIN)                                         # the windscreen
    p.rect((2, 16, 16, 18), RED)                                         # tail boom
    p.rect((1, 12, 3, 19), DGR); p.ell((0, 13, 4, 17), GRY)              # tail rotor
    p.rect((23, 7, 25, 11), DGR)                                         # mast
    p.rect((6, 6, 44, 7), DGR)                                           # main rotor
    p.line([(18, 27), (16, 30)], DGR); p.line([(30, 27), (32, 30)], DGR)
    p.rect((12, 30, 36, 31), DGR)                                        # skids


def drone(p):
    for (x, y) in ((8, 8), (40, 8), (8, 24), (40, 24)):
        p.line([(24, 18), (x, y + 2)], DGR, 2)                           # arms
        p.rect((x - 1, y, x + 1, y + 2), DGR)                            # motor
        p.ell((x - 7, y - 2, x + 7, y + 1), GRY)                         # spinning propeller
    p.d.rounded_rectangle((17, 13, 31, 23), radius=3, fill=rgb(INK))     # the body, over the arms
    p.ell((22, 16, 26, 20), RED)                                         # a light
    p.rect((22, 22, 26, 26), DGR); p.ell((22, 25, 26, 29), BLU)          # the camera


def fighter_jet(p):
    p.poly([(2, 18), (36, 15), (46, 18), (36, 21)], DGR)                 # fuselage and nose
    p.poly([(14, 18), (28, 18), (12, 31)], GRY)                          # near wing
    p.poly([(16, 17), (26, 17), (14, 7)], '#9aa3b5')                     # far wing
    p.poly([(4, 17), (2, 8), (8, 8), (10, 16)], GRY)                     # tail fin
    p.ell((30, 14, 38, 18), YEL)                                         # canopy
    p.poly([(2, 17), (0, 15), (0, 21), (2, 19)], ORG)                    # afterburner


def cargo_plane(p):
    p.d.rounded_rectangle((4, 12, 42, 23), radius=5, fill=rgb(GRN))      # the wide fuselage
    p.rect((14, 9, 34, 11), GRN)                                         # high wing
    for x in (18, 28): p.ell((x - 3, 11, x + 3, 15), DGR)                # engines under the wing
    for x in (16, 26): p.line([(x, 8), (x, 16)], INK)                    # propellers
    p.poly([(4, 17), (0, 4), (7, 4), (12, 13)], GRN)                     # tall tail
    p.rect((38, 14, 41, 16), WIN)                                        # cockpit
    p.ell((14, 22, 18, 26), INK); p.ell((30, 22, 34, 26), INK)           # wheels


def airliner(p):
    p.d.rounded_rectangle((2, 14, 44, 21), radius=3, fill=rgb(CLOUD))    # fuselage
    p.rect((2, 19, 44, 21), NAVY)                                        # belly
    p.poly([(16, 18), (28, 18), (18, 31), (14, 31)], GRY)                # near wing
    p.ell((18, 24, 24, 28), DGR)                                         # an engine
    p.poly([(18, 15), (26, 15), (17, 7), (15, 7)], '#9aa3b5')            # far wing
    p.poly([(3, 15), (1, 5), (6, 5), (10, 14)], NAVY)                    # tail fin
    p.rect((2, 6, 5, 7), RED)
    for x in range(10, 38, 3): p.rect((x, 16, x + 1, 17), WIN)           # windows
    p.poly([(40, 15), (44, 16), (44, 17), (40, 17)], INK)                # cockpit window


DRAW = {n: globals()[n.replace('-', '_')] for n in ORDER}

if __name__ == '__main__':
    out = sys.argv[1]
    os.makedirs(out, exist_ok=True)
    for name in ORDER:
        p = Pic()
        DRAW[name](p)
        p.im.save(os.path.join(out, f'air-{name}.png'))
        print(f'air-{name}: {NAMES[name]}, {len(set(p.im.get_flattened_data()))} colours')

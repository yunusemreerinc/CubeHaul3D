"""Draws the Aircraft theme's levels (LevelSources/aircraft), one pixel per cube.

Twelve things that fly, each on a 48 x 36 board of sky with a few clouds: paper plane, hot air balloon, blimp, glider,
biplane, propeller plane, seaplane, helicopter, drone, fighter jet, cargo plane and airliner, from the plainest to the
busiest. Drawn from simple shapes only (no outside artwork).

Twelve more were added later (Supersonic Jet, Business Jet, Air Ambulance, Gyrocopter, Paraglider, Tiltrotor, Hang
Glider, Crop Duster, Stunt Plane, Water Bomber, Control Tower and Airport), placed among the first ones by difficulty,
so that the theme is 24.

    python3 Tools/level-art/draw_aircraft.py LevelSources/aircraft

The pictures are drawn 48 x 36; those whose top row and bottom row are each one colour were then made 48 x 48
by Tools/level-art/pad_to_48x48.py (six rows more above and below): run it again after drawing them.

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


# The aircraft added later.
FIELD, ROAD = '#7cc95a', '#4a5266'


def paraglider(p):
    p.d.chord((6, 2, 42, 18), 180, 360, fill=rgb(ORG))                 # the canopy
    for x in range(10, 40, 8): p.rect((x, 2, x + 3, 9), YEL)           # its cells
    p.d.chord((6, 6, 42, 14), 180, 360, fill=rgb(SKY))                 # (a thin arc)
    for x in (8, 16, 32, 40): p.line([(x, 8), (24, 26)], INK)          # the lines
    p.ell((22, 23, 26, 27), YEL); p.rect((21, 27, 27, 31), RED)        # the pilot


def hang_glider(p):
    p.poly([(4, 16), (24, 6), (44, 16), (24, 12)], RED)                # the wing
    p.poly([(24, 6), (44, 16), (24, 12)], YEL)
    p.line([(24, 12), (18, 24)], INK); p.line([(24, 12), (30, 24)], INK)  # the frame
    p.line([(16, 24), (32, 24)], INK)                                  # the bar
    p.ell((22, 18, 25, 21), ORG); p.rect((25, 20, 34, 22), BLU)        # the pilot, lying flat


def gyrocopter(p):
    p.line([(4, 6), (44, 9)], INK, 1)                                  # the free-spinning rotor
    p.rect((23, 7, 24, 15), DGR)                                       # its mast
    p.ell((14, 14, 32, 24), YEL); p.poly([(30, 15), (38, 18), (30, 22)], YEL)  # the open body
    p.ell((17, 12, 21, 16), RED)                                       # the pilot's helmet
    p.rect((10, 13, 12, 24), DGR)                                      # the pusher propeller
    p.line([(14, 20), (4, 18)], DGR); p.rect((2, 14, 4, 20), RED)      # the tail
    p.ell((18, 25, 21, 28), INK); p.ell((28, 25, 31, 28), INK)         # wheels


def crop_duster(p):
    p.rect((0, 28, W - 1, H - 1), FIELD)                               # the field
    for x in range(2, 48, 6): p.rect((x, 30, x + 3, 30), GRN)          # rows of crops
    p.ell((18, 8, 42, 16), YEL); p.poly([(40, 10), (45, 12), (40, 14)], YEL)  # the plane
    p.rect((14, 13, 36, 15), YEL); p.rect((20, 6, 23, 9), INK)         # wing and cockpit
    p.poly([(18, 12), (12, 5), (16, 12)], YEL)                         # tail
    p.rect((45, 9, 45, 15), INK)                                       # propeller
    for k in range(5): p.line([(16 + 4 * k, 16), (10 + 4 * k, 26)], GRY)  # the spray


def stunt_plane(p):
    p.d.ellipse((4, 4, 26, 26), outline=rgb(GRY), width=3)             # the smoke loop
    p.line([(26, 15), (32, 15)], GRY, 3)
    p.ell((30, 12, 46, 18), RED); p.rect((34, 9, 38, 21), RED)         # the plane
    for x in (35, 37): p.rect((x, 10, x, 20), YEL)                     # stripes on the wing
    p.ell((38, 11, 41, 14), WIN)                                       # canopy
    p.poly([(31, 12), (29, 8), (32, 12)], RED)                         # tail
    p.rect((46, 13, 46, 17), INK)


def water_bomber(p):
    p.rect((0, 30, W - 1, H - 1), WATER)
    p.ell((6, 6, 40, 15), YEL); p.ell((8, 11, 40, 16), RED)            # the boat-shaped body
    p.rect((14, 4, 32, 6), YEL)                                        # high wing
    for x in (17, 27): p.ell((x, 1, x + 4, 9), DGR)                    # engines
    p.poly([(8, 9), (2, 2), (6, 10)], YEL)                             # tail
    for x in range(14, 32, 3): p.rect((x, 9, x + 1, 10), WIN)          # windows
    for (x, y) in ((16, 19), (20, 22), (24, 20), (18, 25), (22, 27), (26, 24), (21, 17)):
        p.ell((x, y, x + 2, y + 2), BLU)                               # the water falling


def business_jet(p):
    p.ell((6, 14, 44, 21), CLOUD); p.poly([(42, 15), (47, 18), (42, 20)], CLOUD)  # the sleek body
    p.rect((8, 18, 42, 18), NAVY)                                      # its stripe
    for x in range(18, 38, 4): p.rect((x, 16, x + 1, 16), WIN)         # round windows
    p.poly([(20, 19), (14, 28), (18, 28), (28, 19)], GRY)              # the swept wing
    p.poly([(8, 15), (3, 6), (6, 6), (12, 15)], NAVY)                  # the T-tail
    p.rect((2, 5, 8, 6), NAVY)
    p.ell((9, 13, 16, 17), GRY)                                        # an engine at the back


def tiltrotor(p):
    p.ell((8, 16, 40, 24), DGR); p.poly([(38, 17), (45, 20), (38, 23)], DGR)  # the body
    p.poly([(10, 18), (4, 9), (8, 9), (14, 18)], DGR)                  # tail
    p.rect((14, 15, 34, 16), GRY)                                      # the wing
    for x in (13, 33):                                                 # the tilting engines, pointing up
        p.rect((x, 8, x + 3, 16), GRY)
        p.line([(x - 6, 7), (x + 9, 7)], INK, 2)                       # their big rotors
    for x in range(22, 36, 4): p.rect((x, 18, x + 1, 19), WIN)
    p.rect((38, 18, 41, 19), WIN)


def supersonic_jet(p):
    p.poly([(4, 15), (40, 15), (47, 19), (40, 21), (4, 20)], CLOUD)    # the long needle body
    p.poly([(12, 18), (30, 17), (12, 27)], GRY)                        # the delta wing
    p.poly([(6, 18), (3, 9), (8, 9), (12, 18)], CLOUD)                 # tail fin
    p.rect((16, 21, 26, 22), DGR)                                      # engines
    p.rect((14, 17, 38, 17), NAVY)                                     # a stripe
    p.rect((40, 17, 42, 18), WIN)                                      # cockpit
    for x in (6, 10, 14): p.rect((x, 26 + x // 6, x + 2, 26 + x // 6), WIN)  # its shock-cone haze


def ambulance(p):
    p.line([(4, 6), (42, 6)], INK, 2); p.rect((22, 6, 24, 11), INK)    # rotor and mast
    p.ell((14, 10, 38, 26), RED)                                       # the body
    p.ell((28, 12, 37, 20), WIN)                                       # the windscreen
    p.poly([(16, 16), (2, 15), (2, 19), (16, 21)], RED)                # the tail boom
    p.rect((0, 11, 3, 19), RED); p.line([(0, 13), (6, 13)], INK)       # tail rotor
    p.rect((18, 15, 26, 21), CLOUD); p.rect((21, 14, 23, 22), CLOUD)   # white cross panel
    p.rect((21, 17, 23, 19), RED); p.rect((19, 18, 25, 18), RED); p.rect((22, 16, 22, 20), RED)
    p.line([(14, 28), (36, 28)], INK); p.line([(18, 25), (18, 28)], INK); p.line([(32, 25), (32, 28)], INK)  # skids


def control_tower(p):
    p.rect((0, 30, W - 1, H - 1), FIELD); p.rect((0, 32, W - 1, 34), ROAD)  # the runway
    for x in range(2, 48, 6): p.rect((x, 33, x + 2, 33), CLOUD)
    p.poly([(18, 30), (30, 30), (28, 12), (20, 12)], GRY)              # the tower
    p.poly([(14, 6), (34, 6), (32, 12), (16, 12)], WIN)                # its glass cab
    for x in (19, 24, 29): p.rect((x, 6, x, 12), INK)
    p.rect((14, 4, 34, 6), DGR)                                        # the roof
    p.rect((23, 0, 24, 4), INK); p.rect((22, 0, 25, 0), RED)           # antenna and light
    p.rect((34, 18, 44, 30), CLOUD); p.rect((36, 20, 42, 23), WIN)     # a building at its foot
    p.poly([(36, 26), (44, 25), (42, 27)], YEL)                        # a windsock


def airport(p):
    p.rect((0, 26, W - 1, H - 1), FIELD); p.rect((0, 30, W - 1, 34), ROAD)  # the runway
    for x in range(2, 48, 6): p.rect((x, 32, x + 2, 32), CLOUD)
    p.rect((2, 16, 30, 26), GRY); p.rect((2, 16, 30, 17), DGR)         # the terminal
    for x in range(4, 30, 4): p.rect((x, 19, x + 2, 23), WIN)
    p.rect((6, 7, 9, 16), GRY); p.rect((4, 4, 11, 7), WIN); p.rect((4, 3, 11, 3), DGR)  # its tower
    p.ell((30, 17, 46, 22), CLOUD); p.poly([(32, 18), (29, 12), (32, 12), (35, 18)], RED)  # a plane waiting
    p.rect((36, 21, 40, 24), GRY); p.rect((38, 18, 42, 18), WIN)
    p.poly([(16, 10), (26, 9), (28, 10), (18, 11)], NAVY)              # one landing
    p.rect((30, 25, 32, 29), YEL); p.rect((35, 26, 38, 29), ORG)       # little trucks


ORDER += ['paraglider', 'gyrocopter', 'hang-glider', 'crop-duster', 'stunt-plane', 'water-bomber', 'business-jet',
          'tiltrotor', 'supersonic-jet', 'ambulance', 'control-tower', 'airport']
NAMES.update({'paraglider': 'Paraglider', 'gyrocopter': 'Gyrocopter', 'hang-glider': 'Hang Glider',
              'crop-duster': 'Crop Duster', 'stunt-plane': 'Stunt Plane', 'water-bomber': 'Water Bomber',
              'business-jet': 'Business Jet', 'tiltrotor': 'Tiltrotor', 'supersonic-jet': 'Supersonic Jet',
              'ambulance': 'Air Ambulance', 'control-tower': 'Control Tower', 'airport': 'Airport'})
DRAW.update({n: globals()[n.replace('-', '_')] for n in ORDER[12:]})


if __name__ == '__main__':
    out = sys.argv[1]
    os.makedirs(out, exist_ok=True)
    for name in ORDER:
        p = Pic()
        DRAW[name](p)
        p.im.save(os.path.join(out, f'air-{name}.png'))
        print(f'air-{name}: {NAMES[name]}, {len(set(p.im.get_flattened_data()))} colours')

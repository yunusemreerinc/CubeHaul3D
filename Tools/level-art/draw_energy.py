"""Draws the Energy theme's levels (LevelSources/energy), one pixel per cube.

Twelve kinds of energy and the things that make, store or carry it, each on a 48 x 36 board under the sky: battery,
solar panel, wind turbine, oil pump, charging station, hydro dam, nuclear plant, geothermal plant, wave energy, coal
plant, biogas and power grid, from the plainest to the busiest. Drawn from simple shapes only (no outside artwork).

Twelve more were added later (Power Plug, Fuel Tank, Electric Pylon, Wind Farm, Electric Meter, Solar Farm, Generator,
Power Bank, Tidal Turbine, Transformer, Water Wheel and Gas Station), placed among the first ones by difficulty, so that
the theme is 24.

Colours too close together merge into one when a picture is made into a level, so the script stops if any two colours
of a picture are nearer than MIN_DISTANCE (RGB).

    python3 Tools/level-art/draw_energy.py LevelSources/energy

The pictures are drawn 48 x 36; those whose top row and bottom row are each one colour were then made 48 x 48
by Tools/level-art/pad_to_48x48.py (six rows more above and below): run it again after drawing them.

Needs Pillow.
"""
import itertools, math, os, sys
from PIL import Image, ImageDraw

W, H = 48, 36
MIN_DISTANCE = 40
SKY, GRASS, SAND, SEA = '#9fd4f5', '#5aa64a', '#e0c07a', '#2f6fd1'
WHT, INK, YEL, ORG, RED, GREY, DGREY, GRN, BLU, BRN = ('#ffffff', '#1d2333', '#ffd23f', '#ff8c2b', '#e63946', '#a3adbd',
                                                      '#5f6878', '#2e9e4f', '#3a86ff', '#8a5a2b')
ORDER = ['battery', 'solar-panel', 'wind-turbine', 'oil-pump', 'charging-station', 'hydro-dam', 'nuclear-plant',
         'geothermal', 'wave-energy', 'coal-plant', 'biogas', 'power-grid']
NAMES = {'battery': 'Battery', 'solar-panel': 'Solar Panel', 'wind-turbine': 'Wind Turbine', 'oil-pump': 'Oil Pump',
         'charging-station': 'Charging Station', 'hydro-dam': 'Hydro Dam', 'nuclear-plant': 'Nuclear Plant',
         'geothermal': 'Geothermal Plant', 'wave-energy': 'Wave Energy', 'coal-plant': 'Coal Plant', 'biogas': 'Biogas',
         'power-grid': 'Power Grid'}
GROUND = {'oil-pump': SAND, 'wave-energy': SEA}


def rgb(h): return tuple(int(h[i:i + 2], 16) for i in (1, 3, 5)) + (255,)


class Pic:
    def __init__(self, ground_colour, ground=31):
        self.im = Image.new('RGBA', (W, H), rgb(SKY))
        self.d = ImageDraw.Draw(self.im)
        self.rect((0, ground, W - 1, H - 1), ground_colour)
    def ell(self, box, c): self.d.ellipse(box, fill=rgb(c))
    def rect(self, box, c): self.d.rectangle(box, fill=rgb(c))
    def poly(self, pts, c): self.d.polygon(pts, fill=rgb(c))
    def line(self, pts, c, w=1): self.d.line(pts, fill=rgb(c), width=w)
    def dot(self, x, y, c): self.d.point((x, y), fill=rgb(c))
    def bolt(self, x, y, s, c=YEL):
        """A lightning bolt, the sign of electricity, s tall from (x, y)."""
        self.poly([(x + s * 0.5, y), (x, y + s * 0.55), (x + s * 0.35, y + s * 0.55), (x + s * 0.15, y + s),
                   (x + s * 0.65, y + s * 0.4), (x + s * 0.3, y + s * 0.4)], c)


def battery(p):
    p.d.rounded_rectangle((6, 9, 40, 29), radius=3, fill=rgb(INK))       # the battery
    p.rect((40, 15, 43, 23), ORG)                                        # its terminal
    for k in range(4): p.rect((9 + k * 7, 12, 14 + k * 7, 26), '#3ddc84')  # four bars of charge
    p.bolt(18, 10, 18)


def solar_panel(p):
    p.ell((2, 1, 12, 11), YEL)                                           # the sun
    p.poly([(8, 14), (40, 10), (44, 24), (4, 28)], GREY)                 # the frame, tilted to the sun
    p.poly([(9, 15), (39, 11), (42, 23), (6, 27)], '#1f3f8a')            # the cells
    for t in (0.25, 0.5, 0.75):                                          # the grid between them
        p.line([(9 + 30 * t, 15 - 4 * t), (6 + 36 * t, 27 - 4 * t)], '#8fb3e0')
    p.line([(8, 21), (41, 17)], '#8fb3e0')
    p.rect((12, 27, 13, 31), DGREY); p.rect((36, 24, 37, 31), DGREY)     # its legs


def wind_turbine(p):
    p.ell((-8, 27, 24, 38), '#4c9a3e'); p.ell((20, 28, 56, 40), '#4c9a3e')  # hills
    p.poly([(22, 31), (26, 31), (25, 12), (23, 12)], WHT)                # the tower
    p.rect((21, 9, 27, 12), WHT)                                         # the nacelle
    cx, cy = 24, 10
    for a in (90, 210, 330):                                             # three blades
        r = math.radians(a)
        p.line([(cx, cy), (cx + 13 * math.cos(r), cy - 13 * math.sin(r))], WHT, 2)
    p.ell((22, 8, 26, 12), GREY)                                         # the hub
    p.poly([(39, 31), (40, 31), (40, 22), (39, 22)], GREY)               # a smaller one far away
    for a in (100, 220, 340):
        r = math.radians(a); p.line([(40, 21), (40 + 5 * math.cos(r), 21 - 5 * math.sin(r))], GREY)


def oil_pump(p):
    p.poly([(14, 31), (20, 14), (22, 14), (28, 31)], DGREY)              # the A-frame
    p.line([(6, 12), (38, 18)], INK, 3)                                  # the walking beam
    p.poly([(2, 8), (8, 9), (8, 18), (4, 20)], ORG)                      # the horse head
    p.line([(4, 20), (4, 31)], INK)                                      # the rod into the well
    p.rect((34, 17, 40, 25), RED); p.ell((33, 21, 41, 29), RED)          # the counterweight
    p.rect((32, 26, 42, 31), DGREY)                                      # the motor
    p.ell((0, 30, 10, 33), INK)                                          # a little oil at the well
    p.ell((38, 2, 46, 8), YEL)                                           # the desert sun


def charging_station(p):
    p.d.rounded_rectangle((4, 6, 14, 31), radius=2, fill=rgb(GRN))       # the charger
    p.rect((6, 9, 12, 14), INK); p.rect((7, 10, 9, 13), '#3ddc84')       # its screen, charging
    p.bolt(7, 17, 6, WHT)
    p.line([(14, 20), (18, 26), (24, 24)], INK, 2)                       # the cable to the car
    p.d.rounded_rectangle((20, 18, 44, 28), radius=3, fill=rgb(BLU))     # the electric car
    p.poly([(25, 18), (29, 12), (38, 12), (41, 18)], BLU)
    p.poly([(27, 18), (30, 14), (33, 14), (33, 18)], '#d7ecf5'); p.poly([(35, 18), (35, 14), (37, 14), (39, 18)], '#d7ecf5')
    for x in (24, 38): p.ell((x - 3, 25, x + 3, 31), INK); p.ell((x - 1, 27, x + 1, 29), GREY)
    p.rect((0, 31, W - 1, 31), DGREY)                                    # the parking bay line


def hydro_dam(p):
    p.poly([(0, 31), (0, 4), (12, 10), (16, 31)], '#8d6e4f')             # the valley's sides
    p.poly([(47, 31), (47, 6), (34, 12), (32, 31)], '#8d6e4f')
    p.rect((12, 6, 35, 13), SEA)                                         # the lake behind the dam
    p.poly([(12, 13), (35, 13), (32, 31), (16, 31)], GREY)               # the concrete wall
    for x in (19, 24, 29): p.rect((x, 20, x + 1, 31), WHT)               # water rushing out
    p.rect((16, 31, 32, 35), '#6cb4e8')                                  # the river below
    p.line([(36, 4), (36, 0)], DGREY); p.line([(42, 5), (42, 0)], DGREY); p.line([(36, 1), (47, 1)], INK)  # power lines


def nuclear_plant(p):
    for x0 in (4, 18):                                                   # two cooling towers
        p.poly([(x0, 31), (x0 + 3, 20), (x0 + 2, 12), (x0 + 12, 12), (x0 + 11, 20), (x0 + 14, 31)], '#d4d9e2')
        p.rect((x0 + 2, 26, x0 + 12, 27), DGREY)
        p.ell((x0 + 1, 4, x0 + 9, 12), WHT); p.ell((x0 + 5, 2, x0 + 14, 10), WHT)  # steam
    p.ell((34, 16, 46, 28), GREY); p.rect((34, 22, 46, 31), GREY)        # the reactor dome
    p.rect((38, 25, 42, 31), INK)
    p.ell((37, 18, 43, 24), YEL); p.dot(40, 21, INK)                     # the sign
    for a in (90, 210, 330):
        r = math.radians(a); p.line([(40, 21), (40 + 2 * math.cos(r), 21 - 2 * math.sin(r))], INK)


def geothermal(p):
    p.poly([(26, 31), (36, 8), (40, 8), (48, 31)], '#8d6e4f')            # a volcano in the distance
    p.ell((34, 2, 42, 9), WHT)
    p.rect((4, 18, 22, 31), '#d4d9e2'); p.rect((8, 22, 12, 26), SEA); p.rect((15, 22, 19, 26), SEA)  # the plant
    p.rect((16, 8, 19, 18), DGREY)                                       # its chimney, steaming
    p.ell((12, 1, 22, 9), WHT); p.ell((18, 0, 26, 6), WHT)
    p.line([(22, 27), (30, 27), (30, 31)], ORG, 2)                       # the hot pipes from the ground
    p.ell((26, 30, 40, 35), '#5fb8e8')                                   # a hot spring
    for x in (29, 33, 37): p.line([(x, 29), (x + 1, 25)], WHT)           # its steam


def wave_energy(p):
    p.rect((0, 20, W - 1, H - 1), SEA)                                   # the sea
    for y in (22, 26, 30, 34):
        for x in range(0, W, 8): p.d.arc((x, y - 2, x + 8, y + 2), 200, 340, fill=rgb(WHT))  # waves
    p.poly([(36, 20), (48, 12), (48, 20)], '#8d6e4f'); p.rect((42, 6, 44, 16), WHT)  # the shore, a lighthouse
    p.rect((42, 4, 44, 6), RED)
    for k in range(5):                                                   # a wave snake, its joints bending
        x = 4 + k * 6; y = 21 + (2 if k % 2 else 0)
        p.d.rounded_rectangle((x, y, x + 5, y + 3), radius=1, fill=rgb(RED if k % 2 else YEL))
    p.line([(34, 23), (40, 26), (44, 20)], INK)                          # the cable to the shore
    p.ell((6, 4, 16, 9), WHT); p.ell((20, 2, 28, 6), WHT)                # clouds


def coal_plant(p):
    p.ell((6, 0, 18, 7), '#8a909c'); p.ell((14, 2, 26, 9), '#8a909c')   # smoke
    for x in (10, 18): p.rect((x, 6, x + 3, 18), '#b5533c'); p.rect((x, 6, x + 3, 7), WHT)  # chimneys
    p.rect((4, 16, 30, 31), '#d4d9e2')                                   # the plant
    for x in (7, 13, 19, 25): p.rect((x, 20, x + 3, 23), YEL)            # lit windows
    p.poly([(32, 31), (39, 22), (46, 31)], INK)                          # the coal heap
    p.line([(30, 20), (38, 26)], DGREY, 2)                               # the conveyor
    p.rect((34, 32, 46, 34), BRN); p.ell((35, 33, 38, 36), INK); p.ell((42, 33, 45, 36), INK)  # a coal wagon
    p.rect((35, 31, 45, 31), INK)


def biogas(p):
    p.rect((2, 14, 16, 31), RED); p.poly([(0, 15), (9, 7), (18, 15)], '#8a2b2b')  # the barn
    p.rect((6, 22, 12, 31), WHT); p.line([(6, 22), (12, 31)], RED); p.line([(12, 22), (6, 31)], RED)
    p.d.chord((20, 14, 36, 34), 180, 360, fill=rgb(GRN)); p.rect((20, 24, 36, 31), GRN)  # the green gas dome
    p.line([(36, 26), (44, 26), (44, 18)], GREY, 2)                      # the gas pipe
    p.poly([(42, 18), (44, 12), (46, 18)], BLU); p.poly([(43, 18), (44, 15), (45, 18)], YEL)  # its blue flame
    p.ell((26, 28, 36, 34), WHT); p.ell((33, 26, 38, 30), WHT)           # a cow beside it
    p.ell((28, 29, 31, 31), INK); p.dot(36, 27, INK)
    for x in (28, 34): p.line([(x, 33), (x, 35)], WHT)
    p.ell((36, 2, 44, 9), YEL)


def power_grid(p):
    for (x, w, h) in ((2, 7, 14), (10, 6, 20), (17, 8, 11)):             # the town
        p.rect((x, 31 - h, x + w, 31), '#7a8599')
        for wy in range(31 - h + 2, 30, 3):
            for wx in range(x + 1, x + w, 2): p.dot(wx, wy, YEL)
    for x in (30, 42):                                                   # two pylons
        p.poly([(x - 3, 31), (x, 6), (x + 3, 31)], DGREY)
        p.rect((x - 5, 9, x + 5, 9), DGREY); p.rect((x - 4, 14, x + 4, 14), DGREY)
    for y in (9, 14): p.line([(25, y + 2), (30, y), (42, y), (47, y + 1)], INK)  # the lines
    p.line([(18, 20), (25, 11)], INK)
    p.poly([(36, 31), (37, 20), (38, 31)], WHT)                          # a wind turbine far off
    for a in (90, 210, 330):
        r = math.radians(a); p.line([(37, 19), (37 + 4 * math.cos(r), 19 - 4 * math.sin(r))], WHT)
    p.poly([(2, 17), (9, 15), (9, 17)], '#1f3f8a')                       # solar panels on a roof
    p.ell((40, 0, 47, 5), YEL)


DRAW = {n: globals()[n.replace('-', '_')] for n in ORDER}


# The kinds of energy added later.
LCD, WOOD, WATER, FOAM, PANEL, TANK = '#3ddc84', '#a0703a', '#5ab4e6', '#e3f4ff', '#1f3f8a', '#e0e4ea'


def power_plug(p):
    p.line([(0, 22), (10, 24), (18, 20)], INK, 2)                        # the cable
    p.d.rounded_rectangle((16, 10, 32, 28), radius=4, fill=rgb(WHT))     # the plug
    p.rect((32, 14, 40, 16), GREY); p.rect((32, 22, 40, 24), GREY)       # its two pins
    p.bolt(20, 13, 12)


def electric_meter(p):
    p.rect((10, 2, 38, 30), DGREY)                                       # the box on the wall
    p.rect((13, 5, 35, 15), INK); p.rect((15, 7, 33, 13), LCD)           # the counter
    for x in range(16, 33, 4): p.rect((x, 8, x + 2, 12), INK)            # its digits
    p.ell((18, 18, 30, 28), WHT); p.line([(24, 23), (28, 20)], RED, 1)   # the dial
    p.line([(24, 30), (24, 31)], INK); p.line([(20, 30), (18, 31)], INK)


def power_bank(p):
    p.d.rounded_rectangle((8, 8, 30, 30), radius=3, fill=rgb(BLU))       # the power bank
    for k in range(4): p.rect((12, 25 - k * 4, 14, 27 - k * 4), LCD if k < 3 else DGREY)  # its charge lights
    p.bolt(17, 11, 14, WHT)
    p.line([(30, 20), (36, 20), (36, 12)], INK, 1)                       # the cable to a phone
    p.d.rounded_rectangle((33, 2, 45, 22), radius=2, fill=rgb(INK)); p.rect((35, 4, 43, 19), '#d0f0ff')
    p.rect((37, 9, 41, 14), LCD)


def generator(p):
    p.rect((6, 12, 40, 28), RED)                                         # the generator on its frame
    p.rect((4, 10, 42, 12), INK); p.rect((4, 28, 42, 30), INK); p.rect((4, 10, 6, 30), INK); p.rect((40, 10, 42, 30), INK)
    p.ell((10, 15, 22, 27), DGREY); p.ell((13, 18, 19, 24), GREY)        # the engine
    p.rect((26, 16, 36, 20), YEL); p.rect((27, 22, 30, 25), WHT); p.rect((32, 22, 35, 25), WHT)  # its sockets
    p.ell((40, 4, 46, 9), GREY); p.ell((42, 1, 47, 5), GREY)             # a puff of smoke


def fuel_tank(p):
    p.ell((6, 8, 18, 26), TANK); p.ell((30, 8, 42, 26), TANK)            # the round ends
    p.rect((12, 8, 36, 26), TANK)                                        # the long white tank
    p.rect((6, 15, 42, 18), RED)                                         # its red stripe
    for x in (12, 34): p.rect((x, 26, x + 2, 31), DGREY)                 # legs
    p.rect((22, 4, 26, 8), DGREY); p.rect((20, 3, 28, 4), INK)           # the filler cap
    p.rect((38, 26, 46, 28), INK); p.rect((44, 28, 46, 31), INK)         # a pipe out


def water_wheel(p):
    p.rect((0, 27, W - 1, 31), WATER)                                    # the stream
    p.rect((26, 6, 47, 31), '#c9b48e'); p.poly([(24, 6), (36, 0), (48, 6)], RED)  # the mill
    p.rect((38, 14, 42, 20), INK)
    cx, cy, r = 18, 18, 12
    p.d.ellipse((cx - r, cy - r, cx + r, cy + r), outline=rgb(WOOD), width=2)  # the wheel
    for k in range(8):
        a = math.radians(k * 45)
        p.line([(cx, cy), (cx + r * math.cos(a), cy + r * math.sin(a))], WOOD, 1)
        p.rect((round(cx + r * math.cos(a)) - 1, round(cy + r * math.sin(a)) - 1, round(cx + r * math.cos(a)) + 1, round(cy + r * math.sin(a)) + 1), DGREY)  # paddles
    p.ell((cx - 2, cy - 2, cx + 2, cy + 2), INK)
    for x in (4, 10, 24): p.line([(x, 29), (x + 3, 29)], FOAM)          # splashes


def electric_pylon(p):
    p.poly([(16, 31), (22, 2), (26, 2), (32, 31)], DGREY)                # the steel tower
    p.poly([(19, 31), (23, 10), (25, 10), (29, 31)], SKY)                # its open middle
    for y in (12, 18, 24): p.line([(18, y), (30, y)], DGREY)            # braces
    p.line([(20, 20), (28, 28)], DGREY); p.line([(28, 20), (20, 28)], DGREY)
    for y in (4, 9): p.rect((10, y, 38, y + 1), DGREY)                   # the cross arms
    for (x, y) in ((11, 6), (37, 6), (11, 11), (37, 11)): p.rect((x, y, x, y + 1), WHT)  # insulators
    for y in (7, 12): p.line([(0, y + 2), (11, y)], INK); p.line([(37, y), (47, y + 2)], INK)  # wires
    p.ell((2, 20, 10, 31), GRN); p.ell((38, 22, 46, 31), GRN)            # bushes


def tidal_turbine(p):
    p.rect((0, 0, W - 1, 7), SKY)                                        # the sky over the sea
    p.rect((0, 7, W - 1, H - 1), SEA)                                    # under the water
    p.rect((0, 31, W - 1, H - 1), SAND)                                  # the sea floor
    p.rect((22, 2, 26, 31), DGREY)                                       # the tower from the surface down
    p.rect((14, 15, 32, 20), YEL); p.ell((30, 15, 35, 20), YEL)          # the turbine
    p.poly([(14, 17), (8, 6), (10, 6)], GREY); p.poly([(14, 18), (8, 29), (10, 29)], GREY)  # its blades
    for (x, y) in ((38, 10), (42, 22), (36, 26), (4, 12)): p.line([(x, y), (x + 4, y)], FOAM)  # the current
    p.ell((40, 14, 44, 16), ORG); p.poly([(44, 15), (46, 13), (46, 17)], ORG)  # a fish


def solar_farm(p):
    p.ell((38, 1, 46, 9), YEL)                                           # the sun
    for (x, y) in ((2, 14), (18, 14), (34, 14), (6, 23), (22, 23), (38, 23)):  # rows of panels
        p.poly([(x, y + 6), (x + 3, y), (x + 13, y), (x + 10, y + 6)], PANEL)
        p.line([(x + 1, y + 3), (x + 11, y + 3)], '#d0f0ff'); p.line([(x + 6, y), (x + 5, y + 6)], '#d0f0ff')
        p.rect((x + 5, y + 6, x + 6, y + 8), DGREY)
    p.ell((14, 2, 24, 7), WHT)


def wind_farm(p):
    p.ell((0, 22, 30, 40), '#2f6b3a'); p.ell((20, 24, 56, 42), '#2f6b3a')  # hills
    for (x, top, s) in ((8, 12, 1.0), (24, 6, 1.4), (40, 14, 0.9)):       # three turbines
        p.rect((x, top, x + 1, 30), WHT)
        for a in (90, 210, 330):
            r = math.radians(a); p.line([(x, top), (x + 8 * s * math.cos(r), top - 8 * s * math.sin(r))], WHT, 1)
        p.rect((x - 1, top - 1, x + 2, top + 1), GREY)
    p.ell((30, 2, 40, 6), WHT)                                           # a cloud
    for (x, y) in ((14, 4), (18, 6)): p.line([(x - 1, y - 1), (x, y), (x + 1, y - 1)], INK)  # birds


def gas_station(p):
    p.rect((0, 26, W - 1, 31), DGREY)                                    # the forecourt
    p.rect((2, 4, 46, 8), RED); p.rect((4, 8, 6, 26), GREY); p.rect((42, 8, 44, 26), GREY)  # the canopy
    for x in (12, 28): p.rect((x, 14, x + 7, 26), WHT); p.rect((x + 1, 16, x + 6, 19), INK); p.rect((x + 2, 17, x + 5, 18), LCD)  # pumps
    for x in (19, 35): p.line([(x, 18), (x + 2, 24)], INK)               # hoses
    p.d.rounded_rectangle((30, 20, 46, 28), radius=2, fill=rgb(BLU)); p.ell((32, 26, 36, 30), INK); p.ell((40, 26, 44, 30), INK)  # a car
    p.rect((33, 21, 40, 23), '#d0f0ff')
    p.rect((10, 1, 22, 4), YEL)                                          # the price sign


def transformer(p):
    p.rect((0, 24, W - 1, 31), '#c9c2b4')                                # a gravel yard
    p.rect((10, 12, 36, 28), GREY)                                       # the big transformer
    for x in range(12, 35, 3): p.rect((x, 14, x + 1, 26), DGREY)         # its cooling fins
    for x in (14, 23, 32): p.rect((x, 6, x + 1, 12), '#b5651d'); p.rect((x - 1, 4, x + 2, 6), '#b5651d')  # bushings
    p.line([(0, 3), (14, 5)], INK); p.line([(23, 5), (32, 5)], INK); p.line([(32, 5), (47, 3)], INK)  # wires
    p.rect((38, 16, 46, 22), YEL); p.bolt(40, 16, 6, INK)                # a danger sign
    p.line([(0, 24), (47, 24)], INK)                                     # the fence
    for x in range(2, 48, 6): p.rect((x, 20, x, 24), INK)


ORDER += ['power-plug', 'electric-meter', 'power-bank', 'generator', 'fuel-tank', 'electric-pylon', 'water-wheel',
          'tidal-turbine', 'transformer', 'solar-farm', 'wind-farm', 'gas-station']
NAMES.update({n: ' '.join(w.capitalize() for w in n.split('-')) for n in ORDER[12:]})
DRAW.update({n: globals()[n.replace('-', '_')] for n in ORDER[12:]})


if __name__ == '__main__':
    out = sys.argv[1]
    os.makedirs(out, exist_ok=True)
    worst = []
    for name in ORDER:
        p = Pic(GROUND.get(name, GRASS))
        DRAW[name](p)
        cols = list({c[:3] for c in p.im.get_flattened_data()})
        d, a, b = min((sum((x - y) ** 2 for x, y in zip(a, b)) ** 0.5, a, b) for a, b in itertools.combinations(cols, 2))
        if d < MIN_DISTANCE: worst.append(f'{name}: #%02x%02x%02x and #%02x%02x%02x are {d:.0f} apart' % (a + b))
        p.im.save(os.path.join(out, f'energy-{name}.png'))
        print(f'energy-{name}: {NAMES[name]}, {len(cols)} colours, nearest pair {d:.0f}')
    if worst: sys.exit('colours too close: ' + '; '.join(worst))

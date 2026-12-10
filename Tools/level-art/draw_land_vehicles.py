"""Draws the Land Vehicles theme's levels (LevelSources/land-vehicles), one pixel per cube.

Twelve vehicles on land, each on a 48 x 36 board of sky over a road: skateboard, bicycle, motorcycle, go-kart, delivery
van, ambulance, police car, camper van, garbage truck, monster truck, tram and steam train, from the plainest to the
busiest. None of them is in the Cars or Construction themes. Drawn from simple shapes only (no outside artwork).

Twelve more were added later (Minivan, Armored Truck, Unicycle, Cable Car, Tandem Bicycle, Snowplow, Horse Carriage,
Subway Train, Rickshaw, Funicular, Food Truck and Freight Train), placed among the first ones by difficulty, so that the
theme is 24.

    python3 Tools/level-art/draw_land_vehicles.py LevelSources/land-vehicles

The pictures are drawn 48 x 36; those whose top row and bottom row are each one colour were then made 48 x 48
by Tools/level-art/pad_to_48x48.py (six rows more above and below): run it again after drawing them.

Needs Pillow.
"""
import os, sys
from PIL import Image, ImageDraw

W, H = 48, 36
SKY, ROAD, LINE = '#cde9fb', '#7d8597', '#f4f4f4'
RED, YEL, BLU, ORG, GRN, WHT, INK, GRY, DGR, BRN, WIN = ('#e63946', '#ffd23f', '#3a86ff', '#ff8c2b', '#2a9d8f', '#ffffff',
                                                        '#2b2d3a', '#c3cad6', '#4a5266', '#8a5a2b', '#a8dcff')
ORDER = ['skateboard', 'bicycle', 'motorcycle', 'go-kart', 'delivery-van', 'ambulance', 'police-car', 'camper-van',
         'garbage-truck', 'monster-truck', 'tram', 'steam-train']
NAMES = {'skateboard': 'Skateboard', 'bicycle': 'Bicycle', 'motorcycle': 'Motorcycle', 'go-kart': 'Go-Kart',
         'delivery-van': 'Delivery Van', 'ambulance': 'Ambulance', 'police-car': 'Police Car', 'camper-van': 'Camper Van',
         'garbage-truck': 'Garbage Truck', 'monster-truck': 'Monster Truck', 'tram': 'Tram', 'steam-train': 'Steam Train'}


def rgb(h): return tuple(int(h[i:i + 2], 16) for i in (1, 3, 5)) + (255,)


class Pic:
    def __init__(self, road=30, dashes=True):
        self.im = Image.new('RGBA', (W, H), rgb(SKY))
        self.d = ImageDraw.Draw(self.im)
        self.rect((0, road, W - 1, H - 1), ROAD)
        if dashes:
            for x in range(1, W, 8): self.rect((x, road + 3, x + 3, road + 3), LINE)  # lane markings
    def ell(self, box, c): self.d.ellipse(box, fill=rgb(c))
    def rect(self, box, c): self.d.rectangle(box, fill=rgb(c))
    def poly(self, pts, c): self.d.polygon(pts, fill=rgb(c))
    def line(self, pts, c, w=1): self.d.line(pts, fill=rgb(c), width=w)
    def wheel(self, cx, cy, r, hub=GRY):
        self.ell((cx - r, cy - r, cx + r, cy + r), INK)
        h = max(1, r // 2)
        self.ell((cx - h, cy - h, cx + h, cy + h), hub)


def skateboard(p):
    p.d.rounded_rectangle((6, 21, 42, 24), radius=2, fill=rgb(ORG))      # the deck
    p.poly([(4, 19), (8, 21), (8, 24), (4, 22)], ORG); p.poly([(44, 19), (40, 21), (40, 24), (44, 22)], ORG)  # kicktails
    p.rect((12, 25, 16, 25), GRY); p.rect((32, 25, 36, 25), GRY)         # trucks
    p.wheel(12, 27, 2, YEL); p.wheel(16, 27, 2, YEL); p.wheel(32, 27, 2, YEL); p.wheel(36, 27, 2, YEL)
    p.rect((18, 22, 30, 22), YEL)                                        # a stripe


def bicycle(p):
    p.wheel(12, 23, 7, SKY); p.wheel(36, 23, 7, SKY)                     # wheels with spokes showing the sky
    p.d.ellipse((5, 16, 19, 30), outline=rgb(INK), width=2); p.d.ellipse((29, 16, 43, 30), outline=rgb(INK), width=2)
    p.line([(12, 23), (20, 12), (32, 12), (36, 23)], RED, 2)             # frame
    p.line([(20, 12), (24, 23), (12, 23)], RED, 2); p.line([(24, 23), (32, 12)], RED, 2)
    p.rect((17, 9, 23, 10), INK)                                         # saddle
    p.line([(32, 12), (31, 7)], DGR, 2); p.line([(29, 7), (35, 7)], DGR, 2)  # handlebar


def motorcycle(p):
    p.wheel(10, 24, 6); p.wheel(38, 24, 6)
    p.poly([(14, 16), (32, 14), (36, 20), (28, 24), (16, 24)], RED)      # tank and body
    p.rect((14, 13, 24, 15), INK)                                        # seat
    p.line([(32, 14), (38, 24)], DGR, 2); p.line([(30, 9), (36, 9)], DGR, 2); p.line([(33, 9), (32, 14)], DGR, 2)
    p.ell((35, 11, 39, 15), YEL)                                         # headlight
    p.rect((4, 21, 12, 22), GRY)                                         # exhaust


def go_kart(p):
    p.wheel(9, 25, 4); p.wheel(39, 25, 4)
    p.poly([(4, 22), (44, 22), (42, 26), (6, 26)], GRN)                  # the low chassis
    p.rect((12, 17, 22, 22), INK)                                        # seat
    p.ell((14, 7, 22, 15), YEL); p.rect((15, 11, 21, 12), INK)           # helmet and visor
    p.line([(22, 17), (28, 14)], DGR, 2); p.line([(27, 12), (29, 16)], INK, 2)  # steering
    p.rect((40, 19, 45, 21), GRN)                                        # front bumper
    p.rect((2, 18, 5, 20), INK)                                          # rear spoiler


def delivery_van(p):
    p.d.rounded_rectangle((4, 9, 34, 26), radius=2, fill=rgb(WHT))       # the box
    p.poly([(34, 13), (40, 13), (44, 20), (44, 26), (34, 26)], WHT)      # cab
    p.poly([(35, 14), (39, 14), (42, 19), (35, 19)], WIN)
    p.rect((8, 14, 28, 19), ORG)                                         # a parcel picture on the side
    p.line([(18, 14), (18, 19)], BRN); p.line([(8, 16), (28, 16)], BRN)
    p.wheel(12, 27, 3); p.wheel(37, 27, 3)


def ambulance(p):
    p.d.rounded_rectangle((3, 9, 33, 26), radius=2, fill=rgb(WHT))
    p.poly([(33, 13), (40, 13), (45, 20), (45, 26), (33, 26)], WHT)
    p.poly([(34, 14), (39, 14), (43, 19), (34, 19)], WIN)
    p.rect((3, 20, 45, 21), RED)                                         # the stripe
    p.rect((15, 12, 21, 18), RED); p.rect((12, 14, 24, 16), RED)         # a red cross
    p.rect((14, 6, 18, 8), BLU); p.rect((20, 6, 24, 8), RED)             # lights
    p.wheel(11, 27, 3); p.wheel(37, 27, 3)


def police_car(p):
    p.poly([(4, 18), (12, 18), (16, 11), (32, 11), (36, 18), (44, 18), (44, 26), (4, 26)], WHT)
    p.rect((4, 21, 44, 26), INK)                                         # dark lower half
    p.poly([(18, 12), (24, 12), (24, 17), (14, 17)], WIN); p.poly([(26, 12), (31, 12), (34, 17), (26, 17)], WIN)
    p.rect((20, 8, 23, 10), BLU); p.rect((25, 8, 28, 10), RED)           # the light bar
    p.rect((14, 22, 34, 23), WHT)                                        # a stripe on the door
    p.wheel(12, 27, 3); p.wheel(36, 27, 3)


def camper_van(p):
    p.d.rounded_rectangle((3, 8, 43, 26), radius=4, fill=rgb('#7fd1b9'))  # the body
    p.rect((3, 17, 43, 26), WHT)                                         # two-tone
    p.rect((8, 11, 16, 15), WIN); p.rect((20, 11, 28, 15), WIN)          # side windows
    p.poly([(34, 10), (41, 10), (42, 16), (34, 16)], WIN)                # windscreen
    p.rect((14, 4, 32, 7), ORG)                                          # a canoe on the roof rack
    p.rect((14, 7, 32, 7), DGR)
    p.wheel(12, 27, 3); p.wheel(35, 27, 3)


def garbage_truck(p):
    p.rect((3, 10, 30, 26), GRN)                                         # the compactor body
    for x in range(6, 30, 6): p.line([(x, 11), (x, 25)], '#1f7a6f')
    p.poly([(0, 12), (3, 10), (3, 26), (0, 24)], DGR)                    # the rear loader
    p.rect((31, 13, 44, 26), WHT); p.rect((33, 15, 42, 19), WIN)         # cab
    p.rect((31, 22, 44, 23), GRN)
    p.rect((38, 7, 41, 12), YEL)                                         # warning light
    for x in (9, 19, 39): p.wheel(x, 27, 3)


def monster_truck(p):
    p.wheel(11, 24, 7, RED); p.wheel(37, 24, 7, RED)                     # giant tyres
    p.rect((12, 15, 36, 17), DGR)                                        # suspension
    for x in (14, 22, 30): p.line([(x, 17), (x + 2, 21)], YEL)           # springs
    p.poly([(6, 8), (18, 8), (22, 3), (32, 3), (36, 8), (42, 8), (42, 15), (6, 15)], BLU)  # the body, lifted high
    p.poly([(23, 4), (31, 4), (34, 8), (21, 8)], WIN)
    p.poly([(8, 10), (20, 10), (16, 14), (8, 14)], ORG)                  # a flame decal


def tram(p):
    p.line([(0, 2), (47, 2)], DGR)                                       # the overhead wire
    p.line([(22, 2), (26, 7)], DGR); p.line([(30, 2), (26, 7)], DGR)    # pantograph
    p.d.rounded_rectangle((2, 7, 46, 27), radius=4, fill=rgb(RED))
    p.rect((2, 20, 46, 22), WHT)                                         # a stripe
    for x in range(6, 42, 7): p.rect((x, 10, x + 4, 16), WIN)            # windows
    p.rect((20, 17, 25, 26), INK)                                        # a door
    p.rect((0, 29, W - 1, 29), INK)                                      # the rail
    for x in (10, 38): p.wheel(x, 27, 3)


def steam_train(p):
    p.rect((0, 29, W - 1, 29), BRN)                                      # sleepers and rail
    p.rect((4, 10, 16, 24), RED); p.rect((6, 12, 14, 16), WIN)           # the cab
    p.rect((2, 8, 18, 10), INK)                                          # cab roof
    p.d.rounded_rectangle((16, 13, 40, 24), radius=4, fill=rgb(INK))     # the boiler
    p.rect((16, 16, 40, 17), YEL)                                        # a brass band
    p.rect((32, 6, 36, 13), INK); p.rect((31, 5, 37, 6), DGR)            # the chimney
    p.ell((34, 0, 42, 5), GRY); p.ell((40, 2, 46, 6), WHT)               # steam
    p.poly([(40, 22), (46, 26), (40, 26)], RED)                          # cow catcher
    p.wheel(10, 26, 3); p.wheel(22, 26, 3, RED); p.wheel(31, 26, 3, RED); p.wheel(39, 27, 2)
    p.line([(22, 26), (31, 26)], GRY, 1)                                 # the coupling rod


DRAW = {n: globals()[n.replace('-', '_')] for n in ORDER}


# The vehicles added later.
SKIN, HILL, RAIL = '#f2c09b', '#6fbf73', '#5a3d2b'


def unicycle(p):
    p.wheel(24, 25, 5)
    p.rect((23, 16, 24, 20), DGR); p.rect((20, 15, 27, 16), INK)       # post and saddle
    p.line([(22, 16), (20, 23)], BLU, 2); p.line([(26, 16), (28, 23)], BLU, 2)  # the rider's legs
    p.rect((20, 8, 27, 14), RED)                                       # body
    p.ell((21, 2, 26, 7), SKIN)                                        # head
    p.line([(20, 9), (13, 5)], RED, 2); p.line([(27, 9), (34, 5)], RED, 2)  # arms out for balance


def tandem_bicycle(p):
    p.wheel(9, 25, 5); p.wheel(38, 25, 5)
    p.line([(9, 25), (16, 16), (31, 16), (38, 25)], RED, 2)            # the long frame
    p.line([(16, 16), (20, 25), (28, 16)], RED, 2)
    for (x, c) in ((15, BLU), (29, ORG)):                              # two riders
        p.rect((x - 1, 8, x + 3, 14), c); p.ell((x, 3, x + 3, 7), SKIN)
        p.line([(x + 1, 14), (x + 4, 21)], INK, 2)
    p.line([(34, 9), (38, 12)], INK, 2)                                # handlebars


def rickshaw(p):
    p.wheel(10, 26, 4); p.wheel(30, 24, 6)
    p.rect((18, 15, 36, 21), RED)                                      # the seat box
    p.rect((20, 4, 36, 6), YEL); p.rect((20, 6, 21, 15), YEL); p.rect((35, 6, 36, 15), YEL)  # the canopy
    p.rect((20, 12, 34, 14), BRN)                                      # the seat
    p.line([(10, 26), (18, 18)], DGR, 2)                               # the front frame
    p.rect((7, 12, 11, 18), GRN); p.ell((7, 7, 11, 11), SKIN)          # the rider pedalling
    p.line([(9, 18), (11, 24)], INK, 2); p.line([(10, 12), (14, 13)], INK)


def horse_carriage(p):
    p.ell((2, 12, 16, 21), BRN)                                        # the horse
    p.poly([(2, 15), (0, 6), (5, 5), (6, 13)], BRN); p.rect((0, 6, 1, 8), INK)  # neck and head
    for x in (3, 6, 11, 14): p.rect((x, 21, x + 1, 29), BRN)           # legs
    p.rect((4, 11, 8, 12), INK)                                        # mane
    p.line([(16, 17), (24, 19)], INK)                                  # the shafts
    p.d.rounded_rectangle((22, 8, 42, 22), radius=3, fill=rgb(BLU))    # the carriage
    p.rect((26, 11, 32, 16), WIN); p.rect((34, 11, 38, 16), WIN)
    p.rect((22, 6, 42, 7), YEL)
    p.wheel(26, 25, 4); p.wheel(39, 24, 5)


def food_truck(p):
    p.rect((4, 8, 36, 26), ORG); p.rect((36, 13, 44, 26), ORG)         # the van and its cab
    p.rect((37, 15, 42, 19), WIN)
    p.rect((10, 13, 30, 20), INK)                                      # the serving window
    for x in range(8, 34, 4): p.poly([(x, 9), (x + 4, 9), (x + 4, 12), (x, 12)], (RED, YEL)[x // 4 % 2])  # striped awning
    p.ell((14, 14, 18, 18), SKIN); p.rect((13, 18, 19, 20), RED)       # the cook
    p.rect((22, 15, 28, 17), YEL)                                      # a menu
    p.rect((10, 21, 30, 22), BRN)                                      # the counter
    p.wheel(11, 27, 3); p.wheel(38, 27, 3)


def armored_truck(p):
    p.rect((4, 8, 32, 26), DGR)                                        # the strong box
    p.rect((32, 12, 43, 26), DGR); p.rect((34, 14, 40, 17), WIN)       # the cab with a small window
    for (x, y) in ((6, 10), (30, 10), (6, 24), (30, 24)): p.rect((x, y, x, y), GRY)  # rivets
    p.rect((14, 14, 22, 20), GRY); p.ell((17, 16, 19, 18), YEL)        # the safe door and its lock
    p.rect((4, 22, 43, 23), GRN)
    p.wheel(10, 27, 3); p.wheel(26, 27, 3); p.wheel(38, 27, 3)


def snowplow(p):
    for (x0, x1) in ((0, 10), (34, 47)): p.ell((x0, 25, x1, 35), LINE)   # snow piled up
    p.rect((12, 12, 34, 26), ORG); p.rect((24, 6, 34, 16), ORG)        # the truck
    p.rect((26, 8, 32, 12), WIN)
    p.rect((28, 3, 30, 5), YEL)                                        # its flashing light
    p.poly([(36, 18), (44, 14), (44, 29), (36, 27)], YEL)              # the plough blade
    p.rect((34, 21, 36, 23), INK)
    p.wheel(16, 27, 3); p.wheel(29, 27, 3)
    for (x, y) in ((42, 10), (46, 12), (39, 9)): p.rect((x, y, x + 1, y + 1), LINE)  # flying snow


def minivan(p):
    p.d.rounded_rectangle((4, 12, 42, 26), radius=4, fill=rgb(BLU))    # the body
    p.poly([(12, 12), (16, 6), (38, 6), (42, 14)], BLU)                # the tall roof
    for x0 in (16, 24, 32): p.rect((x0, 8, x0 + 6, 13), WIN)           # windows
    p.rect((4, 19, 42, 19), DGR); p.rect((22, 14, 22, 25), DGR)        # sliding door
    p.rect((41, 18, 43, 20), YEL)                                      # headlight
    p.rect((14, 3, 36, 4), INK)                                        # roof rack
    p.wheel(12, 27, 3); p.wheel(35, 27, 3)


def cable_car(p):
    p.poly([(0, 30), (14, 10), (26, 30)], HILL); p.poly([(20, 30), (36, 6), (47, 22), (47, 30)], HILL)  # mountains
    p.poly([(36, 6), (40, 12), (32, 12)], LINE)                        # snowy peak
    p.line([(0, 4), (47, 14)], INK)                                    # the cable
    p.rect((22, 9, 23, 14), INK)                                       # the hanger
    p.d.rounded_rectangle((15, 14, 31, 26), radius=2, fill=rgb(RED))   # the cabin
    p.rect((17, 16, 29, 20), WIN); p.rect((22, 16, 23, 20), RED)
    p.rect((15, 23, 31, 23), YEL)


def subway_train(p):
    p.rect((0, 0, W - 1, 6), DGR)                                      # the tunnel roof
    p.rect((0, 27, W - 1, 29), BRN)                                    # the platform edge
    p.d.rounded_rectangle((2, 9, 46, 27), radius=3, fill=rgb(GRY))     # the silver train
    p.rect((2, 20, 46, 21), BLU)                                       # its stripe
    for x in range(6, 44, 9): p.rect((x, 11, x + 5, 17), WIN)          # windows
    for x in (14, 32): p.rect((x, 11, x + 2, 26), DGR)                 # doors
    p.rect((42, 23, 44, 24), YEL)                                      # headlight
    p.rect((0, 31, W - 1, 31), INK)                                    # the rail


def freight_train(p):
    p.rect((0, 29, W - 1, 30), RAIL)                                   # the track
    p.rect((34, 14, 46, 26), RED); p.rect((36, 9, 44, 14), RED); p.rect((38, 10, 42, 13), WIN)  # the engine
    for (x0, c) in ((1, BLU), (12, ORG), (23, GRN)):                   # containers
        p.rect((x0, 15, x0 + 9, 26), c)
        for x in range(x0 + 1, x0 + 9, 2): p.rect((x, 16, x, 25), DGR)
    p.rect((0, 26, 46, 27), INK)
    for x in (3, 9, 14, 20, 25, 31, 37, 43): p.ell((x - 2, 26, x + 2, 30), INK)


def funicular(p):
    p.poly([(0, 30), (47, 2), (47, 30)], HILL)                         # the steep hill
    p.line([(0, 31), (47, 3)], RAIL, 2)                                # the track up it
    for k in range(6): p.rect((4 + 8 * k, 27 - 5 * k, 5 + 8 * k, 29 - 5 * k), INK)  # sleepers
    p.poly([(14, 17), (30, 8), (30, 18), (14, 26)], RED)               # the sloping car
    p.poly([(17, 17), (21, 15), (21, 20), (17, 22)], WIN); p.poly([(23, 14), (27, 12), (27, 17), (23, 19)], WIN)
    p.rect((44, 0, 47, 4), DGR); p.rect((38, 2, 44, 3), BRN)           # the station at the top
    p.ell((6, 6, 12, 12), YEL)                                         # the sun


ORDER += ['unicycle', 'tandem-bicycle', 'rickshaw', 'horse-carriage', 'food-truck', 'armored-truck', 'snowplow',
          'minivan', 'cable-car', 'subway-train', 'freight-train', 'funicular']
NAMES.update({'unicycle': 'Unicycle', 'tandem-bicycle': 'Tandem Bicycle', 'rickshaw': 'Rickshaw',
              'horse-carriage': 'Horse Carriage', 'food-truck': 'Food Truck', 'armored-truck': 'Armored Truck',
              'snowplow': 'Snowplow', 'minivan': 'Minivan', 'cable-car': 'Cable Car', 'subway-train': 'Subway Train',
              'freight-train': 'Freight Train', 'funicular': 'Funicular'})
DRAW.update({n: globals()[n.replace('-', '_')] for n in ORDER[12:]})


if __name__ == '__main__':
    out = sys.argv[1]
    os.makedirs(out, exist_ok=True)
    for name in ORDER:
        p = Pic()
        DRAW[name](p)
        p.im.save(os.path.join(out, f'land-{name}.png'))
        print(f'land-{name}: {NAMES[name]}, {len(set(p.im.get_flattened_data()))} colours')

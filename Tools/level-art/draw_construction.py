"""Draws the Construction theme's levels (LevelSources/construction), one pixel per cube.

Twelve construction machines on a building site, each on a 48 x 36 board of sky over dirt: dump truck, bulldozer,
road roller, forklift, cement mixer, wheel loader, excavator, backhoe loader, skid steer, asphalt paver, mobile crane
and tower crane, from the plainest to the busiest. Drawn from simple shapes only (no outside artwork).

Twelve more were added later (Hard Hat, Jackhammer, Scissor Lift, Motor Grader, Pile Driver, Trencher, Telehandler,
Concrete Pump, Drill Rig, Wrecking Ball, Cherry Picker and Scaffolding), placed among the first ones by difficulty, so
that the theme is 24.

    python3 Tools/level-art/draw_construction.py LevelSources/construction

The pictures are drawn 48 x 36; those whose top row and bottom row are each one colour were then made 48 x 48
by Tools/level-art/pad_to_48x48.py (six rows more above and below): run it again after drawing them.

Needs Pillow.
"""
import os, sys
from PIL import Image, ImageDraw

W, H = 48, 36
SKY, DIRT, EDGE = '#cdeefd', '#c8a27a', '#9c7a55'
YEL, YDK, BLK, GRY, GLASS, ORG, RED, WHT = '#f4b400', '#c98d00', '#2b2d3a', '#9aa3b5', '#e8f7ff', '#ff7a1a', '#d7263d', '#ffffff'
ORDER = ['dump-truck', 'bulldozer', 'road-roller', 'forklift', 'cement-mixer', 'wheel-loader', 'excavator',
         'backhoe-loader', 'skid-steer', 'asphalt-paver', 'mobile-crane', 'tower-crane']
NAMES = {'dump-truck': 'Dump Truck', 'bulldozer': 'Bulldozer', 'road-roller': 'Road Roller', 'forklift': 'Forklift',
         'cement-mixer': 'Cement Mixer', 'wheel-loader': 'Wheel Loader', 'excavator': 'Excavator',
         'backhoe-loader': 'Backhoe Loader', 'skid-steer': 'Skid Steer', 'asphalt-paver': 'Asphalt Paver',
         'mobile-crane': 'Mobile Crane', 'tower-crane': 'Tower Crane'}


def rgb(h): return tuple(int(h[i:i + 2], 16) for i in (1, 3, 5)) + (255,)


class Pic:
    def __init__(self):
        self.im = Image.new('RGBA', (W, H), rgb(SKY))
        self.d = ImageDraw.Draw(self.im)
        self.rect((0, 30, W - 1, H - 1), DIRT)
        self.rect((0, 30, W - 1, 30), EDGE)
    def rect(self, box, c): self.d.rectangle(box, fill=rgb(c))
    def ell(self, box, c): self.d.ellipse(box, fill=rgb(c))
    def poly(self, pts, c): self.d.polygon(pts, fill=rgb(c))
    def line(self, pts, c, w=1): self.d.line(pts, fill=rgb(c), width=w)
    def wheel(self, cx, cy, r, hub=GRY):
        self.ell((cx - r, cy - r, cx + r, cy + r), BLK)
        h = max(1, r // 2)
        self.ell((cx - h, cy - h, cx + h, cy + h), hub)
    def track(self, x0, x1, y0, y1):
        self.d.rounded_rectangle((x0, y0, x1, y1), radius=(y1 - y0) // 2, fill=rgb(BLK))
        for x in range(x0 + 3, x1 - 1, 4): self.rect((x, y0 + 2, x + 1, y1 - 2), GRY)
    def cab(self, x0, y0, x1, y1, body=YEL):
        self.rect((x0, y0, x1, y1), body)
        self.rect((x0 + 2, y0 + 2, x1 - 2, y0 + (y1 - y0) // 2 + 1), GLASS)


def dump_truck(p):
    p.poly([(4, 10), (28, 10), (30, 23), (6, 23)], YEL)           # the tipper body
    p.rect((4, 10, 28, 11), YDK)
    p.cab(31, 12, 42, 23)
    p.rect((4, 23, 43, 25), BLK)                                    # chassis
    p.wheel(11, 27, 3); p.wheel(19, 27, 3); p.wheel(37, 27, 3)


def bulldozer(p):
    p.track(8, 34, 24, 30)
    p.rect((10, 16, 32, 23), YEL)
    p.cab(14, 7, 26, 16)
    p.rect((29, 11, 30, 15), BLK)                                   # exhaust
    p.poly([(36, 13), (41, 13), (43, 29), (36, 29)], YDK)          # blade
    p.line([(32, 20), (37, 24)], BLK, 2)


def road_roller(p):
    p.ell((28, 17, 43, 30), GRY); p.ell((31, 20, 40, 27), BLK)     # front drum
    p.rect((8, 16, 30, 24), YEL)
    p.cab(10, 6, 22, 16)
    p.rect((6, 13, 24, 14), YDK)                                    # roof edge
    p.wheel(13, 26, 4)


def forklift(p):
    p.rect((33, 4, 34, 29), BLK); p.rect((37, 4, 38, 29), BLK)     # mast
    p.rect((35, 27, 44, 28), GRY)                                   # forks
    p.rect((36, 20, 46, 26), ORG); p.rect((36, 22, 46, 22), YDK)   # a pallet of boxes
    p.rect((8, 16, 32, 25), YEL)
    p.line([(14, 6), (14, 16)], BLK, 2); p.line([(28, 6), (28, 16)], BLK, 2); p.rect((12, 5, 30, 6), BLK)  # overhead guard
    p.rect((18, 12, 21, 15), BLK)                                   # seat
    p.wheel(13, 27, 3); p.wheel(28, 27, 3)


def cement_mixer(p):
    p.cab(33, 11, 44, 24, RED)
    p.rect((3, 23, 44, 25), BLK)
    p.ell((4, 8, 30, 23), GRY)                                       # drum
    for x in range(8, 28, 6): p.line([(x, 9), (x + 4, 22)], ORG, 2)  # stripes on the drum
    p.poly([(28, 12), (33, 15), (33, 18), (28, 17)], BLK)            # chute
    p.wheel(9, 27, 3); p.wheel(17, 27, 3); p.wheel(38, 27, 3)


def wheel_loader(p):
    p.rect((12, 16, 34, 25), YEL)
    p.cab(15, 5, 27, 16)
    p.line([(32, 19), (38, 13)], YDK, 2)                             # lift arm
    p.poly([(36, 9), (45, 9), (45, 22), (38, 17)], GRY)              # bucket
    p.rect((36, 9, 45, 10), BLK)
    p.wheel(17, 26, 4); p.wheel(31, 26, 4)


def excavator(p):
    p.track(4, 26, 25, 30)
    p.rect((4, 17, 24, 24), YEL); p.rect((4, 19, 8, 24), YDK)       # house and counterweight
    p.cab(15, 9, 24, 17)
    p.line([(22, 18), (33, 5)], YEL, 3)                              # boom
    p.line([(33, 5), (40, 18)], YEL, 2)                              # stick
    p.poly([(37, 18), (44, 18), (40, 25), (36, 22)], GRY)           # bucket
    p.line([(37, 25), (44, 25)], BLK)


def backhoe_loader(p):
    p.rect((12, 17, 34, 24), YEL)
    p.cab(16, 7, 27, 17)
    p.poly([(34, 15), (44, 15), (44, 24), (37, 21)], GRY)           # front loader bucket
    p.line([(12, 18), (6, 8)], YEL, 2); p.line([(6, 8), (2, 18)], YEL, 2)  # rear backhoe arm
    p.poly([(1, 18), (6, 18), (4, 23)], GRY)
    p.wheel(18, 26, 4); p.wheel(31, 27, 3)


def skid_steer(p):
    p.rect((12, 12, 30, 25), YEL)
    p.rect((16, 6, 28, 12), YEL); p.rect((18, 7, 26, 15), GLASS)    # cab
    p.rect((17, 8, 25, 8), BLK)
    p.line([(13, 13), (33, 17)], BLK, 2)                             # arm
    p.poly([(32, 14), (40, 14), (40, 26), (33, 23)], GRY)           # bucket
    for x in range(33, 40, 2): p.rect((x, 26, x, 27), BLK)          # teeth
    p.wheel(16, 26, 4); p.wheel(27, 26, 4)


def asphalt_paver(p):
    p.rect((0, 27, 13, 29), BLK)                                     # fresh asphalt behind it
    p.track(14, 38, 25, 30)
    p.rect((14, 15, 40, 24), YEL); p.rect((14, 19, 40, 20), YDK)
    p.rect((38, 12, 46, 24), GRY); p.rect((38, 12, 46, 13), BLK)    # hopper
    p.cab(18, 5, 28, 15)
    p.rect((9, 22, 14, 26), GRY)                                     # screed
    for x in range(1, 13, 4): p.rect((x, 28, x + 1, 28), YEL)       # road marking


def mobile_crane(p):
    p.rect((4, 21, 42, 25), RED)
    p.cab(34, 13, 44, 25, RED)
    p.rect((10, 17, 22, 21), RED)                                    # turntable
    p.line([(14, 18), (36, 2)], YEL, 3)                              # boom
    p.line([(36, 2), (36, 14)], BLK)                                 # hook line
    p.rect((35, 14, 37, 16), BLK)
    p.wheel(9, 27, 3); p.wheel(17, 27, 3); p.wheel(30, 27, 3); p.wheel(38, 27, 3)


def tower_crane(p):
    p.rect((20, 4, 23, 29), YEL)                                     # mast
    for y in range(5, 29, 3): p.line([(20, y), (23, y + 2)], YDK)    # lattice
    p.rect((2, 3, 45, 5), YEL)                                       # jib
    for x in range(3, 45, 3): p.line([(x, 3), (x + 2, 5)], YDK)
    p.rect((3, 6, 9, 10), GRY)                                       # counterweight
    p.rect((22, 6, 27, 10), YDK); p.rect((24, 7, 26, 9), GLASS)      # operator's cab
    p.line([(38, 5), (38, 18)], BLK)                                 # hook line
    p.rect((34, 18, 42, 22), ORG)                                    # the load
    p.rect((14, 26, 29, 29), GRY)                                    # base


DRAW = {'dump-truck': dump_truck, 'bulldozer': bulldozer, 'road-roller': road_roller, 'forklift': forklift,
        'cement-mixer': cement_mixer, 'wheel-loader': wheel_loader, 'excavator': excavator,
        'backhoe-loader': backhoe_loader, 'skid-steer': skid_steer, 'asphalt-paver': asphalt_paver,
        'mobile-crane': mobile_crane, 'tower-crane': tower_crane}


# The machines and site things added later.

def hard_hat(p):
    p.ell((10, 8, 37, 40), YEL)                                        # the dome
    p.rect((10, 24, 37, 29), SKY)                                      # (only its top half)
    p.rect((5, 24, 42, 28), YDK)                                       # the brim
    p.rect((21, 8, 26, 24), YDK)                                       # the ridge
    p.rect((15, 15, 19, 17), WHT)                                      # a shine


def jackhammer(p):
    p.rect((14, 4, 33, 6), BLK); p.rect((14, 4, 16, 10), BLK); p.rect((31, 4, 33, 10), BLK)  # the handles
    p.rect((18, 7, 29, 20), RED); p.rect((18, 11, 29, 12), BLK)       # the body
    p.rect((21, 20, 26, 23), GRY)                                      # the chuck
    p.rect((23, 24, 24, 31), GRY)                                      # the bit
    p.rect((0, 31, W - 1, H - 1), GRY)                                 # the slab of concrete
    p.line([(23, 32), (18, 35)], BLK); p.line([(24, 32), (30, 35)], BLK); p.line([(24, 33), (25, 35)], BLK)  # cracks
    for (x, y) in ((16, 28), (31, 27), (13, 30), (34, 30)): p.rect((x, y, x + 1, y + 1), DIRT)  # flying chips


def scissor_lift(p):
    p.rect((8, 25, 40, 27), YEL)                                       # the base
    p.wheel(12, 28, 2); p.wheel(36, 28, 2)
    for y in (13, 19):                                                 # two stages of scissors
        p.line([(10, y), (38, y + 6)], BLK, 2); p.line([(10, y + 6), (38, y)], BLK, 2)
    p.rect((6, 10, 42, 12), YEL)                                       # the platform
    p.rect((6, 4, 7, 10), GRY); p.rect((41, 4, 42, 10), GRY); p.rect((6, 4, 42, 5), GRY)  # its rail


def pile_driver(p):
    p.track(6, 30, 25, 30)
    p.rect((8, 17, 26, 24), YEL); p.cab(10, 10, 18, 17)
    p.rect((31, 1, 34, 30), YEL)                                       # the leader
    for y in range(2, 29, 3): p.line([(31, y), (34, y + 2)], YDK)
    p.line([(26, 18), (31, 8)], BLK, 2)                                # its brace
    p.rect((35, 6, 41, 13), RED)                                       # the hammer
    p.rect((37, 14, 39, 35), GRY)                                      # the pile going in


def trencher(p):
    p.track(6, 26, 25, 30)
    p.rect((6, 17, 26, 24), ORG); p.cab(9, 8, 19, 17, ORG)
    p.line([(26, 20), (42, 34)], BLK, 4)                               # the digging chain
    for k in range(5): p.rect((28 + 3 * k, 21 + 3 * k, 29 + 3 * k, 22 + 3 * k), GRY)  # its teeth
    p.poly([(36, 30), (44, 22), (47, 30)], EDGE)                       # the spoil heap
    p.rect((0, 31, 47, 31), BLK)                                       # (the trench line)


def motor_grader(p):
    p.rect((4, 18, 44, 21), YEL)                                       # the long frame
    p.rect((4, 15, 16, 22), YEL); p.cab(6, 6, 15, 15)
    p.rect((40, 14, 45, 21), YDK)                                      # the front
    p.poly([(18, 25), (32, 23), (32, 26), (18, 28)], GRY)              # the blade
    p.line([(22, 21), (24, 24)], BLK, 2); p.line([(30, 21), (28, 24)], BLK, 2)
    p.wheel(8, 27, 3); p.wheel(15, 27, 3); p.wheel(41, 27, 3)


def telehandler(p):
    p.rect((8, 19, 34, 25), ORG)
    p.cab(10, 9, 19, 19, ORG)
    p.line([(30, 20), (40, 8)], GRY, 3)                                # the telescopic boom
    p.line([(32, 18), (36, 13)], BLK, 1)
    p.rect((40, 6, 41, 14), BLK); p.rect((40, 14, 47, 15), BLK)        # the forks
    p.rect((41, 9, 47, 13), YDK); p.rect((41, 11, 47, 11), DIRT)       # a pallet of bricks
    p.wheel(13, 27, 3); p.wheel(30, 27, 3)


def drill_rig(p):
    p.track(4, 28, 25, 30)
    p.rect((6, 17, 24, 24), RED); p.cab(8, 9, 17, 17, RED)
    p.rect((26, 1, 29, 25), GRY)                                       # the mast
    for y in range(2, 24, 3): p.line([(26, y), (29, y + 2)], BLK)
    p.rect((30, 3, 34, 8), YEL)                                        # the drive head
    p.rect((31, 9, 33, 35), BLK)                                       # the auger
    for y in range(10, 35, 3): p.line([(30, y), (34, y + 2)], YDK)     # its flight
    p.poly([(36, 30), (44, 30), (40, 26)], EDGE)


def concrete_pump(p):
    p.cab(36, 13, 46, 24, YEL)
    p.rect((3, 18, 35, 23), GRY)                                       # the pump body
    p.rect((3, 23, 46, 25), BLK)
    p.line([(10, 17), (18, 4)], ORG, 3)                                # the folded boom
    p.line([(18, 4), (34, 9)], ORG, 3)
    p.line([(34, 9), (40, 2)], ORG, 2)
    p.line([(40, 2), (45, 8)], BLK, 1)                                 # the hose
    p.rect((4, 16, 9, 17), YEL); p.rect((24, 16, 32, 17), YEL)         # outriggers
    p.wheel(9, 27, 3); p.wheel(18, 27, 3); p.wheel(41, 27, 3)


def cherry_picker(p):
    p.cab(35, 14, 45, 24, RED)
    p.rect((2, 19, 34, 24), RED); p.rect((2, 24, 45, 25), BLK)
    p.rect((8, 15, 14, 19), GRY)                                       # the turret
    p.line([(11, 16), (22, 6)], YEL, 2)                                # the lower arm
    p.line([(22, 6), (30, 11)], YEL, 2)                                # the upper arm
    p.rect((27, 3, 34, 9), ORG)                                        # the bucket
    p.ell((29, 0, 32, 3), YDK)                                         # the worker's hat
    p.line([(4, 22), (4, 29)], BLK); p.rect((2, 29, 6, 29), BLK)       # an outrigger
    p.wheel(9, 27, 3); p.wheel(18, 27, 3); p.wheel(40, 27, 3)


def wrecking_ball(p):
    for y in range(8, 30, 4):                                          # a brick wall, half knocked down
        for x in range(30 + (y // 4 % 2) * 3, 47, 6): p.rect((x, y, x + 4, y + 2), RED)
    p.poly([(30, 8), (38, 8), (30, 18)], SKY)
    p.track(2, 22, 25, 30)
    p.rect((4, 18, 20, 24), YEL); p.cab(6, 11, 14, 18)
    p.line([(16, 19), (26, 1)], YEL, 2)                                # the boom
    p.line([(26, 1), (27, 14)], BLK)                                   # the chain
    p.ell((23, 14, 31, 22), BLK); p.ell((25, 15, 27, 17), GRY)         # the ball
    for (x, y) in ((33, 26), (37, 28), (41, 27)): p.rect((x, y, x + 2, y + 1), RED)  # loose bricks


def scaffolding(p):
    p.rect((14, 2, 40, 29), DIRT); p.rect((14, 2, 40, 3), EDGE)        # the building going up
    for (x0, y0) in ((18, 7), (28, 7), (18, 17), (28, 17)): p.rect((x0, y0, x0 + 5, y0 + 5), GLASS)  # windows
    for x in (6, 22, 38, 46): p.rect((x, 4, x, 29), GRY)               # the poles
    for y in (10, 20): p.rect((5, y, 46, y + 1), YDK)                  # the planks
    for y in (6, 16, 26): p.line([(6, y + 4), (22, y)], GRY)           # the braces
    p.ell((9, 14, 11, 16), YEL); p.rect((9, 17, 11, 19), ORG)          # a worker on the boards
    p.rect((41, 7, 44, 9), RED)                                        # a bucket
    p.rect((2, 24, 10, 29), ORG); p.rect((3, 25, 9, 27), BLK)          # a wheelbarrow
    p.wheel(6, 30, 1)


ORDER += ['concrete-pump', 'pile-driver', 'trencher', 'motor-grader', 'telehandler', 'scissor-lift', 'cherry-picker',
          'wrecking-ball', 'drill-rig', 'scaffolding', 'jackhammer', 'hard-hat']
NAMES.update({'concrete-pump': 'Concrete Pump', 'pile-driver': 'Pile Driver', 'trencher': 'Trencher',
              'motor-grader': 'Motor Grader', 'telehandler': 'Telehandler', 'scissor-lift': 'Scissor Lift',
              'cherry-picker': 'Cherry Picker', 'wrecking-ball': 'Wrecking Ball', 'drill-rig': 'Drill Rig',
              'scaffolding': 'Scaffolding', 'jackhammer': 'Jackhammer', 'hard-hat': 'Hard Hat'})
DRAW.update({'concrete-pump': concrete_pump, 'pile-driver': pile_driver, 'trencher': trencher,
             'motor-grader': motor_grader, 'telehandler': telehandler, 'scissor-lift': scissor_lift,
             'cherry-picker': cherry_picker, 'wrecking-ball': wrecking_ball, 'drill-rig': drill_rig,
             'scaffolding': scaffolding, 'jackhammer': jackhammer, 'hard-hat': hard_hat})


if __name__ == '__main__':
    out = sys.argv[1]
    os.makedirs(out, exist_ok=True)
    for name in ORDER:
        p = Pic()
        DRAW[name](p)
        p.im.save(os.path.join(out, f'construction-{name}.png'))
        print(f'construction-{name}: {NAMES[name]}, {len(set(p.im.get_flattened_data()))} colours')

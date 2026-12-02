"""Draws the Robots theme's levels (LevelSources/robots), one pixel per cube.

Twelve robots, each on a 48 x 36 board of a pale workshop wall over a dark floor: robot head, wheel bot, vacuum robot,
wind-up robot, robot dog, robot arm, spider bot, helper bot, chef bot, jetpack bot, mech and robot factory, from the
plainest to the busiest. Drawn from simple shapes only (no outside artwork).

Colours too close together merge into one when a picture is made into a level, so the script stops if any two colours
of a picture are nearer than MIN_DISTANCE (RGB).

    python3 Tools/level-art/draw_robots.py LevelSources/robots

Needs Pillow.
"""
import itertools, os, sys
from PIL import Image, ImageDraw

W, H = 48, 36
MIN_DISTANCE = 40
WALL, FLOOR = '#dfe6ee', '#4a5263'
METAL, DARK, INK, WHT = '#a3adbd', '#6b7489', '#1d2333', '#ffffff'
BLU, RED, YEL, GRN, ORG, CYAN = '#3a86ff', '#e63946', '#ffd23f', '#3ddc84', '#ff8c2b', '#7fe8ff'
ORDER = ['robot-head', 'wheel-bot', 'vacuum-robot', 'wind-up-robot', 'robot-dog', 'robot-arm', 'spider-bot', 'helper-bot',
         'chef-bot', 'jetpack-bot', 'mech', 'robot-factory']
NAMES = {'robot-head': 'Robot Head', 'wheel-bot': 'Wheel Bot', 'vacuum-robot': 'Vacuum Robot',
         'wind-up-robot': 'Wind-Up Robot', 'robot-dog': 'Robot Dog', 'robot-arm': 'Robot Arm', 'spider-bot': 'Spider Bot',
         'helper-bot': 'Helper Bot', 'chef-bot': 'Chef Bot', 'jetpack-bot': 'Jetpack Bot', 'mech': 'Mech',
         'robot-factory': 'Robot Factory'}


def rgb(h): return tuple(int(h[i:i + 2], 16) for i in (1, 3, 5)) + (255,)


class Pic:
    def __init__(self, floor=30):
        self.im = Image.new('RGBA', (W, H), rgb(WALL))
        self.d = ImageDraw.Draw(self.im)
        self.rect((0, floor, W - 1, H - 1), FLOOR)
    def ell(self, box, c): self.d.ellipse(box, fill=rgb(c))
    def rect(self, box, c): self.d.rectangle(box, fill=rgb(c))
    def poly(self, pts, c): self.d.polygon(pts, fill=rgb(c))
    def line(self, pts, c, w=1): self.d.line(pts, fill=rgb(c), width=w)
    def rrect(self, box, c, r=2): self.d.rounded_rectangle(box, radius=r, fill=rgb(c))


def robot_head(p):
    p.rrect((12, 6, 36, 28), METAL, 3)                                   # the head
    p.line([(24, 6), (24, 1)], DARK); p.ell((22, 0, 26, 3), RED)         # antenna
    p.ell((15, 11, 21, 17), CYAN); p.ell((27, 11, 33, 17), CYAN)         # eyes
    p.rect((17, 21, 31, 24), INK)                                        # mouth grille
    for x in (20, 24, 28): p.rect((x, 21, x, 24), METAL)
    p.rect((9, 13, 11, 19), DARK); p.rect((37, 13, 39, 19), DARK)        # ear bolts


def wheel_bot(p):
    p.ell((14, 22, 30, 36), INK); p.ell((19, 25, 25, 31), DARK)          # the wheel
    p.rrect((12, 8, 32, 24), BLU, 4)                                     # the body
    p.rrect((15, 11, 29, 19), INK, 2)                                    # the face screen
    p.rect((17, 13, 19, 15), GRN); p.rect((25, 13, 27, 15), GRN)         # eyes on it
    p.line([(32, 14), (40, 10)], DARK, 2); p.ell((39, 7, 44, 12), METAL)  # a waving arm


def vacuum_robot(p):
    p.ell((6, 20, 42, 32), DARK)                                         # the disk, seen from the side
    p.ell((6, 17, 42, 29), METAL)                                        # its top
    p.ell((18, 20, 30, 26), INK); p.ell((22, 22, 26, 24), GRN)           # the sensor and its light
    for x in range(2, 47, 6): p.rect((x, 31, x + 1, 31), WALL)           # a clean stripe behind it
    p.rect((0, 31, 4, 32), '#8a7a62')                                    # dust in front


def wind_up_robot(p):
    p.rect((16, 26, 22, 30), DARK); p.rect((26, 26, 32, 30), DARK)       # feet
    p.rect((17, 20, 21, 26), METAL); p.rect((27, 20, 31, 26), METAL)     # legs
    p.rrect((14, 10, 34, 21), RED, 2)                                    # body
    p.rect((20, 13, 28, 17), YEL)                                        # chest plate
    p.rrect((16, 2, 32, 11), METAL, 2)                                   # head
    p.rect((19, 5, 21, 7), INK); p.rect((27, 5, 29, 7), INK)             # eyes
    p.line([(34, 14), (40, 14)], DARK, 2); p.poly([(40, 10), (44, 14), (40, 18)], YEL)  # the wind-up key
    p.line([(14, 14), (8, 18)], METAL, 2)                                # arm


def robot_dog(p):
    p.rrect((10, 12, 34, 22), METAL, 3)                                  # body
    for x in (12, 18, 26, 31): p.rect((x, 22, x + 2, 29), DARK); p.rect((x - 1, 29, x + 3, 30), INK)  # legs and paws
    p.rrect((32, 5, 44, 15), METAL, 2)                                   # head
    p.poly([(33, 5), (35, 0), (38, 5)], DARK)                            # ear
    p.rect((39, 8, 41, 10), CYAN)                                        # eye
    p.rect((42, 12, 44, 13), INK)                                        # nose
    p.line([(10, 14), (4, 8)], DARK, 2)                                  # tail
    p.rect((16, 14, 28, 16), BLU)                                        # a stripe


def robot_arm(p):
    p.rect((4, 26, 16, 30), DARK)                                        # the base
    p.ell((6, 20, 14, 28), ORG)                                          # the shoulder joint
    p.line([(10, 24), (20, 8)], ORG, 4)                                  # upper arm
    p.ell((17, 5, 23, 11), DARK)                                         # elbow
    p.line([(20, 8), (34, 14)], ORG, 4)                                  # forearm
    p.ell((32, 12, 37, 17), DARK)                                        # wrist
    p.line([(36, 15), (40, 13)], METAL, 2); p.line([(36, 15), (40, 19)], METAL, 2)  # the gripper
    p.rect((38, 22, 46, 30), YEL)                                        # a box to pick up


def spider_bot(p):
    p.ell((14, 8, 34, 22), DARK)                                         # the body
    p.ell((18, 10, 30, 18), METAL)
    for (x, s) in ((16, -1), (20, -1), (28, 1), (32, 1)):                # eight legs, four a side
        p.line([(x, 16), (x + 8 * s, 10), (x + 12 * s, 29)], INK, 2)
        p.line([(x, 18), (x + 6 * s, 22), (x + 8 * s, 29)], INK)
    for x in (20, 24, 28): p.ell((x - 1, 12, x + 1, 14), RED)            # three red eyes


def helper_bot(p):
    p.ell((14, 26, 34, 31), DARK)                                        # the hover base
    p.rrect((15, 12, 33, 27), WHT, 4)                                    # body
    p.rrect((12, 2, 36, 14), WHT, 4)                                     # head
    p.rrect((15, 4, 33, 12), INK, 3)                                     # face screen
    p.d.arc((18, 5, 24, 10), 200, 340, fill=rgb(CYAN)); p.d.arc((24, 5, 30, 10), 200, 340, fill=rgb(CYAN))  # smiling eyes
    p.rect((21, 17, 27, 21), CYAN)                                       # chest light
    p.line([(15, 16), (8, 22)], WHT, 3); p.line([(33, 16), (40, 10)], WHT, 3)  # arms, one waving
    p.ell((40, 6, 45, 11), BLU)                                          # a ball it holds


def chef_bot(p):
    p.rect((2, 24, 46, 30), '#b07a45'); p.rect((2, 23, 46, 24), '#7a4f2a')  # the wooden counter
    p.rrect((16, 11, 32, 24), METAL, 3)                                  # body
    p.rrect((18, 4, 30, 12), METAL, 2)                                   # head
    p.rect((19, 2, 29, 4), WHT); p.ell((18, 0, 30, 4), WHT)              # chef's hat
    p.rect((21, 7, 23, 9), INK); p.rect((25, 7, 27, 9), INK)             # eyes
    p.line([(32, 15), (37, 19)], METAL, 2)                               # arm to the pan
    p.rect((36, 19, 44, 21), INK); p.line([(36, 20), (32, 20)], INK)     # the pan
    p.ell((38, 16, 42, 19), YEL)                                         # an egg in it
    p.ell((4, 17, 12, 23), RED); p.rect((7, 14, 9, 17), GRN)             # a tomato on the counter


def jetpack_bot(p):
    for (x0, x1) in ((14, 20), (28, 34)): p.poly([(x0, 26), (x1, 26), ((x0 + x1) // 2, 33)], ORG)  # flames
    for (x0, x1) in ((15, 19), (29, 33)): p.poly([(x0, 26), (x1, 26), ((x0 + x1) // 2, 30)], YEL)
    p.rect((14, 14, 20, 26), DARK); p.rect((28, 14, 34, 26), DARK)       # jet tanks
    p.rrect((18, 10, 30, 26), BLU, 3)                                    # body
    p.rrect((17, 1, 31, 11), METAL, 3)                                   # helmet
    p.rrect((19, 3, 29, 9), CYAN, 2)                                     # visor
    p.line([(18, 14), (10, 8)], BLU, 2); p.line([(30, 14), (38, 8)], BLU, 2)  # arms up
    for (x, y) in ((4, 4), (42, 18), (6, 20)): p.rect((x, y, x + 1, y + 1), YEL)  # sparks


def mech(p):
    for (x, s) in ((16, -1), (30, 1)):                                   # big legs
        p.line([(x, 18), (x + 4 * s, 24), (x, 29)], DARK, 4)
        p.rect((x - 4, 28, x + 4, 30), INK)
    p.rrect((10, 6, 36, 20), GRN, 3)                                     # the armoured body
    p.rrect((18, 8, 28, 14), CYAN, 2)                                    # cockpit window
    p.rect((4, 10, 10, 13), DARK); p.rect((36, 10, 42, 13), DARK)        # shoulder cannons
    p.rect((0, 10, 4, 12), INK); p.rect((42, 10, 46, 12), INK)
    p.rect((14, 4, 32, 6), DARK)                                         # top plate
    p.rect((22, 0, 24, 4), DARK); p.ell((21, -1, 25, 2), RED)            # antenna
    p.rect((12, 16, 16, 18), YEL); p.rect((30, 16, 34, 18), YEL)         # hazard stripes


def robot_factory(p):
    p.rect((0, 24, W - 1, 27), INK)                                      # the conveyor belt
    for x in range(1, 47, 4): p.ell((x, 26, x + 3, 29), DARK)            # its rollers
    for (x, c) in ((4, RED), (20, BLU), (36, GRN)):                      # little robots riding it
        p.rrect((x, 14, x + 8, 24), c, 2); p.rrect((x + 1, 8, x + 7, 14), METAL, 1)
        p.rect((x + 2, 10, x + 3, 11), INK); p.rect((x + 5, 10, x + 6, 11), INK)
    p.line([(30, 0), (30, 4), (26, 8)], ORG, 2); p.line([(30, 4), (34, 8)], ORG, 2)  # an arm putting a head on
    p.rect((40, 0, 47, 6), YEL); p.rect((42, 2, 45, 4), INK)             # a warning sign
    for x in (14, 30): p.rect((x, 20, x + 1, 23), YEL)                   # sparks of welding


DRAW = {n: globals()[n.replace('-', '_')] for n in ORDER}

if __name__ == '__main__':
    out = sys.argv[1]
    os.makedirs(out, exist_ok=True)
    worst = []
    for name in ORDER:
        p = Pic()
        DRAW[name](p)
        cols = list({c[:3] for c in p.im.get_flattened_data()})
        d, a, b = min((sum((x - y) ** 2 for x, y in zip(a, b)) ** 0.5, a, b) for a, b in itertools.combinations(cols, 2))
        if d < MIN_DISTANCE: worst.append(f'{name}: #%02x%02x%02x and #%02x%02x%02x are {d:.0f} apart' % (a + b))
        p.im.save(os.path.join(out, f'robot-{name}.png'))
        print(f'robot-{name}: {NAMES[name]}, {len(cols)} colours, nearest pair {d:.0f}')
    if worst: sys.exit('colours too close: ' + '; '.join(worst))

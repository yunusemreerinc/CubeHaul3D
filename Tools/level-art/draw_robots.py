"""Draws the Robots theme's levels (LevelSources/robots), one pixel per cube.

Twelve robots, each on a 48 x 36 board of a pale workshop wall over a dark floor: robot head, wheel bot, vacuum robot,
wind-up robot, robot dog, robot arm, spider bot, helper bot, chef bot, jetpack bot, mech and robot factory, from the
plainest to the busiest. Drawn from simple shapes only (no outside artwork).

Twelve more were added later (Toy Robot, Robot Cat, Drone Bot, Robot Butler, Delivery Bot, Underwater Robot, Space
Robot, Gardener Bot, Robot Bird, Giant Robot, Robot Band and Robot Lab), placed among the first ones by difficulty, so
that the theme is 24.

Colours too close together merge into one when a picture is made into a level, so the script stops if any two colours
of a picture are nearer than MIN_DISTANCE (RGB).

    python3 Tools/level-art/draw_robots.py LevelSources/robots

The pictures are drawn 48 x 36; those whose top row and bottom row are each one colour were then made 48 x 48
by Tools/level-art/pad_to_48x48.py (six rows more above and below): run it again after drawing them.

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


# The robots added later.
WATER, SOIL, LEAF, PUR, PNK = '#3f8fd1', '#8a5a2b', '#2f9e44', '#8e5bd6', '#ff8fc7'


def toy_robot(p):
    p.rect((16, 26, 21, 29), RED); p.rect((27, 26, 32, 29), RED)       # feet
    p.rect((18, 20, 20, 26), DARK); p.rect((28, 20, 30, 26), DARK)     # legs
    p.rect((14, 10, 34, 21), RED)                                      # the tin body
    p.rect((18, 2, 30, 10), RED); p.rect((20, 4, 22, 6), YEL); p.rect((26, 4, 28, 6), YEL)  # head and eyes
    p.rect((20, 13, 28, 18), YEL)                                      # the chest panel
    p.rect((10, 11, 13, 19), DARK); p.rect((35, 11, 38, 19), DARK)     # arms
    p.rect((34, 14, 40, 15), METAL)                                    # a little flag on a pole
    p.rect((40, 10, 44, 13), YEL)


def cat(p):
    p.rrect((10, 14, 34, 26), METAL, 4)                                # the body
    for x in (12, 17, 27, 32): p.rect((x, 25, x + 2, 29), DARK)        # legs
    p.rrect((28, 6, 42, 18), METAL, 3)                                 # head
    p.poly([(29, 7), (30, 1), (34, 6)], METAL); p.poly([(41, 7), (40, 1), (36, 6)], METAL)  # ears
    p.rect((31, 10, 33, 12), GRN); p.rect((37, 10, 39, 12), GRN)       # eyes
    for y in (14, 16): p.line([(42, y), (46, y - 1)], DARK)            # whiskers
    p.line([(10, 18), (4, 8)], DARK, 2); p.ell((2, 5, 6, 9), ORG)      # the tail with a light


def drone_bot(p):
    p.rrect((14, 14, 34, 22), DARK, 3)                                 # the body
    for x in (8, 40):
        p.rect((x - 1, 10, x + 1, 15), INK); p.line([(x - 6, 9), (x + 6, 9)], INK, 2)  # rotors
    p.line([(9, 14), (14, 17)], INK, 2); p.line([(39, 14), (34, 17)], INK, 2)
    p.ell((21, 15, 27, 21), CYAN)                                      # the camera eye
    p.ell((22, 16, 24, 18), WHT)
    p.rect((20, 22, 21, 26), INK); p.rect((27, 22, 28, 26), INK)       # landing legs
    p.rect((18, 26, 30, 29), ORG)                                      # a parcel it is carrying


def underwater_robot(p):
    p.rect((0, 0, 47, 29), WATER)                                      # under the sea
    p.rrect((10, 10, 34, 24), YEL, 4)                                  # the body
    p.ell((30, 12, 40, 22), INK); p.ell((32, 14, 38, 20), CYAN)        # the round window
    p.rect((4, 14, 9, 19), DARK); p.line([(3, 12), (3, 21)], METAL, 2)  # propeller
    p.line([(20, 24), (24, 30)], DARK, 2); p.line([(24, 30), (28, 30)], DARK, 2)  # a grabber arm
    for (x, y) in ((42, 6), (44, 2), (40, 10)): p.ell((x, y, x + 2, y + 2), WHT)  # bubbles


def space_robot(p):
    p.rect((0, 0, 47, 29), INK)                                        # the night sky
    for (x, y) in ((4, 3), (40, 5), (10, 20), (44, 22), (30, 2)): p.rect((x, y, x, y), WHT)
    p.rect((0, 30, 47, 35), '#9a9aa6')                                 # the grey ground
    p.rrect((16, 10, 32, 24), WHT, 3)                                  # the body
    p.ell((18, 2, 30, 12), WHT); p.ell((20, 4, 28, 10), CYAN)          # the glass dome head
    for x in (14, 34): p.ell((x - 4, 22, x + 4, 30), DARK)             # rover wheels
    p.rect((20, 14, 28, 18), RED)                                      # a panel
    p.rect((33, 12, 42, 14), BLU); p.rect((6, 12, 15, 14), BLU)        # solar wings


def gardener_bot(p):
    p.rect((0, 26, 47, 29), SOIL)                                      # a flower bed
    for x in (4, 10, 40, 45): p.rect((x, 22, x, 26), LEAF); p.ell((x - 2, 19, x + 2, 23), (PNK, YEL)[x % 2])  # flowers
    p.rrect((16, 10, 30, 24), GRN, 3)                                  # the body
    p.rrect((18, 2, 28, 10), GRN, 2); p.rect((20, 5, 22, 7), INK); p.rect((24, 5, 26, 7), INK)  # head
    p.rect((14, 24, 32, 26), DARK)                                     # tracks
    p.line([(30, 14), (38, 10)], DARK, 2)                              # the arm with a watering can
    p.rect((36, 8, 42, 14), BLU); p.line([(42, 10), (46, 6)], BLU)
    for (x, y) in ((44, 12), (45, 16), (43, 19)): p.rect((x, y, x, y + 1), CYAN)  # water drops


def delivery_bot(p):
    p.rrect((10, 12, 38, 26), WHT, 3)                                  # the box on wheels
    p.rect((10, 16, 38, 17), ORG)                                      # its stripe
    for x in (14, 24, 34): p.ell((x - 3, 24, x + 3, 30), INK)          # six wheels (three seen)
    p.rect((14, 8, 34, 12), DARK)                                      # the lid
    p.line([(36, 8), (40, 0)], DARK); p.rect((39, 0, 42, 2), ORG)      # its flag
    p.rect((30, 19, 36, 22), INK); p.rect((31, 20, 32, 21), CYAN); p.rect((34, 20, 35, 21), CYAN)  # face


def butler(p):
    p.rect((18, 24, 20, 30), DARK); p.rect((26, 24, 28, 30), DARK)     # legs
    p.rrect((15, 10, 31, 25), INK, 2)                                  # the black suit
    p.poly([(21, 10), (25, 10), (23, 18)], WHT)                        # the shirt
    p.rect((22, 10, 24, 11), RED)                                      # bow tie
    p.rrect((17, 1, 29, 10), METAL, 2); p.rect((19, 4, 21, 6), CYAN); p.rect((25, 4, 27, 6), CYAN)  # head
    p.line([(31, 13), (38, 13)], METAL, 2)                             # the arm holding a tray
    p.rect((34, 11, 44, 12), METAL)
    p.rect((36, 7, 38, 11), ORG); p.rect((40, 8, 42, 11), WHT)         # a cup and a glass


def bird(p):
    p.line([(0, 28), (47, 26)], SOIL, 2)                               # a branch
    p.ell((14, 12, 32, 26), METAL)                                     # body
    p.ell((26, 6, 38, 16), METAL)                                      # head
    p.poly([(37, 10), (45, 12), (37, 13)], ORG)                        # beak
    p.ell((31, 9, 34, 12), CYAN)                                       # eye
    p.poly([(14, 16), (2, 10), (6, 20)], BLU)                          # the tail fan
    p.poly([(18, 16), (26, 16), (22, 22)], BLU)                        # wing
    for x in (20, 26): p.rect((x, 25, x, 27), DARK)                    # legs
    p.rect((28, 4, 29, 6), DARK); p.ell((27, 1, 30, 4), RED)           # a little antenna


def band(p):
    for (x, c) in ((4, RED), (19, BLU), (34, GRN)):                    # three bots
        p.rrect((x, 14, x + 10, 26), c, 2); p.rrect((x + 1, 6, x + 9, 14), METAL, 2)
        p.rect((x + 3, 9, x + 4, 10), INK); p.rect((x + 6, 9, x + 7, 10), INK)
        p.rect((x + 2, 26, x + 3, 30), DARK); p.rect((x + 7, 26, x + 8, 30), DARK)
    p.ell((14, 18, 18, 26), YEL); p.line([(16, 18), (12, 10)], YEL)    # a guitar
    p.ell((26, 22, 34, 30), WHT); p.rect((26, 22, 34, 23), RED)        # a drum
    p.rect((44, 10, 45, 30), DARK); p.ell((42, 6, 46, 10), DARK)       # a microphone
    for (x, y) in ((10, 2), (24, 1), (38, 3)): p.ell((x, y, x + 2, y + 2), PUR); p.line([(x + 2, y + 1), (x + 2, y - 3)], PUR)  # notes


def giant_robot(p):
    for x in range(2, 48, 9): p.rect((x, 20, x + 6, 29), DARK); p.rect((x + 1, 22, x + 2, 24), YEL)  # a little city
    p.rect((16, 18, 21, 29), BLU); p.rect((27, 18, 32, 29), BLU)       # the huge legs
    p.rect((12, 4, 36, 19), BLU)                                       # the body
    p.rect((18, 0, 30, 4), METAL); p.rect((20, 1, 28, 2), RED)         # the head, visor glowing
    p.rect((20, 8, 28, 14), YEL)                                       # chest light
    p.rect((6, 4, 11, 16), BLU); p.rect((37, 4, 42, 16), BLU)          # arms
    p.ell((5, 15, 12, 20), METAL); p.ell((36, 15, 43, 20), METAL)      # fists


def lab(p):
    p.rect((0, 22, 47, 23), METAL); p.rect((2, 23, 4, 29), DARK); p.rect((43, 23, 45, 29), DARK)  # a workbench
    p.rrect((18, 6, 30, 22), METAL, 2)                                 # a robot being built
    p.rect((20, 9, 22, 11), CYAN); p.rect((26, 9, 28, 11), CYAN)
    p.rect((20, 15, 28, 17), INK)
    p.line([(30, 10), (40, 4)], DARK, 2); p.rect((38, 2, 42, 5), YEL)  # a tool arm welding
    for (x, y) in ((36, 7), (35, 9), (37, 10)): p.rect((x, y, x, y), ORG)  # sparks
    p.rect((4, 4, 14, 12), INK); p.line([(5, 9), (8, 6), (10, 10), (13, 5)], GRN)  # a screen with a graph
    p.ell((6, 16, 10, 22), PUR); p.rect((7, 13, 9, 16), PUR)           # a flask
    p.rect((34, 16, 40, 22), RED); p.rect((34, 18, 40, 18), INK)       # a toolbox


ORDER += ['cat', 'drone-bot', 'underwater-robot', 'gardener-bot', 'butler', 'toy-robot', 'space-robot',
          'delivery-bot', 'band', 'bird', 'giant-robot', 'lab']
NAMES.update({'cat': 'Robot Cat', 'drone-bot': 'Drone Bot', 'underwater-robot': 'Underwater Robot', 'gardener-bot': 'Gardener Bot',
              'butler': 'Robot Butler', 'toy-robot': 'Toy Robot', 'space-robot': 'Space Robot', 'delivery-bot': 'Delivery Bot',
              'band': 'Robot Band', 'bird': 'Robot Bird', 'giant-robot': 'Giant Robot', 'lab': 'Robot Lab'})
DRAW.update({n: globals()[n.replace('-', '_')] for n in ORDER[12:]})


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

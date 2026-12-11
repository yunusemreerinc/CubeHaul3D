"""Draws the Sports theme's levels (LevelSources/sports), one pixel per cube.

Twelve pieces of sports equipment, each on a 48 x 36 board of a pale gym wall over a wooden court: dumbbell, soccer
ball, basketball, shuttlecock, baseball, tennis, ping-pong, golf, bowling, boxing glove, hockey and roller skate, from
the plainest to the busiest; and eight sports in their places, each a whole 48 x 36 scene: table tennis, tennis court,
soccer goal, basketball hoop, soccer field, beach volleyball, swimming pool and ski slope. Drawn from simple shapes only
(no outside artwork).

Four more were added later (Rugby Ball, Cricket Bat, Surfboard and Archery Target), placed among the first ones by
difficulty, so that the theme is 24.

    python3 Tools/level-art/draw_sports.py LevelSources/sports

The pictures are drawn 48 x 36; those whose top row and bottom row are each one colour were then made 48 x 48
by Tools/level-art/pad_to_48x48.py (six rows more above and below): run it again after drawing them.

Needs Pillow.
"""
import os, sys
from PIL import Image, ImageDraw

W, H = 48, 36
WALL, COURT, LINE = '#e6eef6', '#d7a46b', '#ffffff'
RED, YEL, BLU, ORG, GRN, WHT, INK, GRY, BRN, DGR = ('#e63946', '#ffd23f', '#3a86ff', '#f3722c', '#2a9d8f', '#ffffff',
                                                   '#2b2d3a', '#b8c0d0', '#8a5a2b', '#5a6275')
ORDER = ['dumbbell', 'soccer-ball', 'basketball', 'shuttlecock', 'baseball', 'tennis', 'ping-pong', 'golf', 'bowling',
         'boxing-glove', 'hockey', 'roller-skate',
         'table-tennis', 'tennis-court', 'soccer-goal', 'basketball-hoop', 'soccer-field', 'beach-volleyball',
         'swimming-pool', 'ski-slope']
NAMES = {'dumbbell': 'Dumbbell', 'soccer-ball': 'Soccer Ball', 'basketball': 'Basketball', 'shuttlecock': 'Shuttlecock',
         'baseball': 'Baseball', 'tennis': 'Tennis', 'ping-pong': 'Ping-Pong', 'golf': 'Golf', 'bowling': 'Bowling',
         'boxing-glove': 'Boxing Glove', 'hockey': 'Hockey', 'roller-skate': 'Roller Skate',
         'table-tennis': 'Table Tennis', 'tennis-court': 'Tennis Court', 'soccer-goal': 'Soccer Goal',
         'basketball-hoop': 'Basketball Hoop', 'soccer-field': 'Soccer Field', 'beach-volleyball': 'Beach Volleyball',
         'swimming-pool': 'Swimming Pool', 'ski-slope': 'Ski Slope'}
GRASS, GRASS2, SKY, SAND, SEA, SNOW = '#4caf50', '#43a047', '#bfe3f5', '#f2d49b', '#2f8fd1', '#f4f8ff'


def rgb(h): return tuple(int(h[i:i + 2], 16) for i in (1, 3, 5)) + (255,)


class Pic:
    def __init__(self, court=30):
        self.im = Image.new('RGBA', (W, H), rgb(WALL))
        self.d = ImageDraw.Draw(self.im)
        self.rect((0, court, W - 1, H - 1), COURT)
        self.rect((0, court + 3, W - 1, court + 3), LINE)                # a court line
    def ell(self, box, c): self.d.ellipse(box, fill=rgb(c))
    def rect(self, box, c): self.d.rectangle(box, fill=rgb(c))
    def poly(self, pts, c): self.d.polygon(pts, fill=rgb(c))
    def line(self, pts, c, w=1): self.d.line(pts, fill=rgb(c), width=w)


def dumbbell(p):
    p.rect((14, 17, 34, 20), GRY)                                        # the bar
    for x0 in (5, 35):                                                   # the weights
        p.d.rounded_rectangle((x0, 9, x0 + 8, 28), radius=2, fill=rgb(INK))
        p.rect((x0 + 2, 11, x0 + 3, 26), DGR)


def soccer_ball(p):
    p.ell((10, 2, 38, 29), WHT)
    p.poly([(24, 10), (29, 14), (27, 20), (21, 20), (19, 14)], INK)      # the middle patch
    for (x, y) in ((24, 3), (35, 12), (31, 26), (16, 26), (12, 12)):
        p.ell((x - 3, y - 2, x + 3, y + 2), INK)                         # patches at the edge
    p.line([(24, 10), (24, 5)], GRY); p.line([(29, 14), (33, 12)], GRY); p.line([(19, 14), (14, 12)], GRY)
    p.line([(27, 20), (30, 24)], GRY); p.line([(21, 20), (18, 24)], GRY)


def basketball(p):
    p.ell((10, 2, 38, 29), ORG)
    p.line([(24, 2), (24, 29)], INK); p.line([(10, 15), (38, 15)], INK)  # seams
    p.d.arc((4, 2, 20, 29), 300, 60, fill=rgb(INK)); p.d.arc((28, 2, 44, 29), 120, 240, fill=rgb(INK))
    p.ell((14, 6, 18, 10), '#f8a66b')                                    # shine


def shuttlecock(p):
    p.poly([(16, 2), (32, 2), (27, 20), (21, 20)], WHT)                  # the feather skirt
    for x in (19, 24, 29): p.line([(x, 2), (x - (x - 24) * 2 // 5, 20)], GRY)  # feather shafts
    p.rect((16, 2, 32, 3), GRY)                                          # feather tips
    p.rect((20, 13, 28, 14), RED)                                        # a band
    p.ell((19, 19, 29, 28), ORG)                                         # the cork
    p.d.chord((19, 19, 29, 28), 0, 180, fill=rgb('#c75a1e'))
    p.ell((32, 26, 44, 29), '#c9b28c')                                   # a shadow, as it falls


def baseball(p):
    p.line([(4, 28), (32, 4)], BRN, 4)                                   # the bat
    p.line([(4, 28), (10, 23)], INK, 4)                                  # its grip
    p.ell((28, 14, 42, 28), WHT)                                         # the ball
    p.d.arc((24, 14, 34, 28), 300, 60, fill=rgb(RED)); p.d.arc((36, 14, 46, 28), 120, 240, fill=rgb(RED))  # stitches
    p.ell((30, 26, 40, 29), '#c9b28c')                                   # its shadow


def tennis(p):
    p.ell((8, 2, 30, 24), INK); p.ell((10, 4, 28, 22), WALL)              # the racket frame
    for x in range(12, 28, 3): p.line([(x, 4), (x, 22)], GRY)          # strings
    for y in range(6, 22, 3): p.line([(10, y), (28, y)], GRY)
    p.d.ellipse((8, 2, 30, 24), outline=rgb(INK), width=2)
    p.line([(19, 24), (19, 30)], INK, 3); p.rect((17, 26, 21, 30), RED)  # handle
    p.ell((32, 18, 42, 28), '#d7f25a'); p.d.arc((30, 18, 38, 28), 300, 60, fill=rgb(WHT))  # the ball


def ping_pong(p):
    p.rect((0, 22, 47, 24), GRN); p.rect((0, 22, 47, 22), WHT)           # the table edge
    p.rect((23, 16, 24, 22), WHT); p.rect((22, 15, 25, 16), INK)         # the net
    for (cx, c) in ((10, RED), (38, BLU)):                               # two paddles
        p.ell((cx - 6, 4, cx + 6, 16), c)
        p.rect((cx - 1, 16, cx + 1, 21), BRN)
    p.ell((22, 6, 26, 10), ORG)                                          # the ball


def golf(p):
    p.ell((22, 27, 34, 30), '#3a7d44')                                   # the green
    p.rect((27, 22, 28, 27), WHT)                                        # tee
    p.ell((24, 17, 31, 23), WHT)                                         # ball
    for (x, y) in ((26, 19), (29, 20)): p.rect((x, y, x, y), GRY)        # dimples
    p.line([(6, 2), (18, 24)], GRY, 2)                                   # the club shaft
    p.poly([(16, 22), (24, 24), (24, 27), (15, 26)], DGR)                # club head
    p.rect((5, 2, 8, 7), INK)                                            # grip
    p.line([(40, 6), (40, 28)], INK); p.poly([(41, 6), (46, 8), (41, 10)], RED)  # the flag


def bowling(p):
    for (x, h) in ((22, 0), (28, 2), (34, 0), (40, 2)):                  # pins
        p.ell((x - 3, 6 + h, x + 3, 28), WHT)
        p.ell((x - 2, 2 + h, x + 2, 8 + h), WHT)
        p.rect((x - 2, 10 + h, x + 2, 11 + h), RED)
    p.ell((2, 14, 18, 30), BLU)                                          # the ball
    for (x, y) in ((8, 18), (12, 18), (10, 21)): p.ell((x - 1, y - 1, x + 1, y + 1), INK)  # finger holes


def boxing_glove(p):
    p.ell((10, 4, 38, 26), RED)                                          # the fist
    p.ell((6, 10, 18, 22), RED)                                          # the thumb
    p.ell((16, 7, 24, 13), '#ff8a90')                                    # shine
    p.rect((14, 24, 34, 30), WHT)                                        # the cuff
    p.line([(18, 26), (30, 26)], RED); p.line([(18, 28), (30, 28)], RED)  # lacing
    p.line([(10, 16), (16, 13)], '#a81d2a')


def hockey(p):
    p.line([(36, 2), (22, 26)], BRN, 3)                                  # the stick
    p.poly([(20, 24), (24, 26), (12, 29), (8, 27)], BRN)                 # the blade
    p.rect((34, 2, 38, 8), INK)                                          # tape at the top
    p.line([(12, 27), (20, 25)], INK, 2)                                 # tape on the blade
    p.ell((28, 25, 38, 29), INK)                                         # the puck
    p.rect((0, 29, W - 1, 29), '#cfe8ff')                                # a strip of ice


def roller_skate(p):
    p.poly([(10, 4), (22, 4), (22, 14), (36, 16), (40, 20), (40, 24), (8, 24)], PURPLE := '#b65cd6')  # the boot
    p.rect((10, 4, 22, 6), WHT)                                          # the collar
    for y in (9, 12, 15): p.line([(18, y), (26, y + 1)], WHT)            # laces
    p.rect((8, 24, 40, 26), INK)                                         # the plate
    p.ell((38, 20, 42, 26), RED)                                         # toe stop
    for x in (12, 20, 28, 36): p.ell((x - 3, 25, x + 3, 31), YEL); p.ell((x - 1, 27, x + 1, 29), INK)  # wheels


# ---- The sports in their places: each scene paints its whole board. ----

def table_tennis(p):
    p.rect((0, 0, W - 1, H - 1), '#c98b52')                              # the hall floor
    p.rect((5, 5, 42, 30), '#1f6fbf'); p.d.rectangle((5, 5, 42, 30), outline=rgb(WHT))  # the table, from above
    p.rect((6, 17, 41, 17), WHT)                                         # the centre line
    p.rect((23, 3, 24, 32), INK)                                         # the net
    p.ell((8, 7, 15, 14), RED); p.rect((10, 14, 12, 18), BRN)            # paddles
    p.ell((33, 21, 40, 28), INK); p.rect((35, 18, 37, 21), BRN)
    p.ell((29, 10, 31, 12), ORG)                                         # the ball


def tennis_court(p):
    p.rect((0, 0, W - 1, H - 1), GRASS)                                  # grass round the court
    p.rect((3, 4, 44, 31), '#3a7dc9')                                    # the court, from above
    p.d.rectangle((3, 4, 44, 31), outline=rgb(WHT))
    p.rect((3, 8, 44, 8), WHT); p.rect((3, 27, 44, 27), WHT)             # doubles alleys
    p.rect((13, 8, 13, 27), WHT); p.rect((34, 8, 34, 27), WHT)           # service lines
    p.rect((13, 17, 34, 17), WHT)                                        # centre service line
    p.rect((23, 2, 24, 33), INK); p.rect((23, 2, 24, 3), GRY); p.rect((23, 32, 24, 33), GRY)  # the net and posts
    p.ell((37, 12, 39, 14), '#d7f25a')                                   # the ball


def soccer_goal(p):
    p.rect((0, 0, W - 1, H - 1), SKY)
    p.rect((0, 24, W - 1, H - 1), GRASS); p.rect((0, 30, W - 1, H - 1), GRASS2)
    for x in range(6, 43, 3): p.line([(x, 6), (x, 24)], GRY)             # the net
    for y in range(8, 25, 3): p.line([(6, y), (42, y)], GRY)
    p.rect((4, 4, 43, 5), WHT); p.rect((4, 4, 5, 25), WHT); p.rect((42, 4, 43, 25), WHT)  # posts and crossbar
    p.ell((28, 15, 36, 23), WHT); p.poly([(32, 17), (34, 19), (33, 21), (31, 21), (30, 19)], INK)  # the ball in the net
    p.rect((0, 26, W - 1, 26), WHT)                                      # the goal line


def basketball_hoop(p):
    p.rect((0, 0, W - 1, H - 1), SKY)
    p.rect((0, 30, W - 1, H - 1), '#d7a46b'); p.rect((0, 32, W - 1, 32), WHT)  # the court
    p.rect((38, 6, 40, 30), GRY)                                         # the pole
    p.rect((16, 2, 38, 16), WHT); p.d.rectangle((16, 2, 38, 16), outline=rgb(INK))  # the backboard
    p.d.rectangle((23, 7, 31, 13), outline=rgb(RED))
    p.rect((20, 15, 34, 16), ORG)                                        # the rim
    for x in range(21, 34, 3): p.line([(x, 17), (x + 1, 24)], WHT)       # the net
    p.line([(21, 20), (33, 20)], WHT)
    p.ell((4, 6, 14, 16), ORG); p.line([(9, 6), (9, 16)], INK); p.line([(4, 11), (14, 11)], INK)  # the ball, flying


def soccer_field(p):
    for x in range(0, W, 6): p.rect((x, 0, x + 2, H - 1), GRASS); p.rect((x + 3, 0, x + 5, H - 1), GRASS2)  # mown stripes
    p.d.rectangle((2, 2, 45, 33), outline=rgb(WHT))                      # touchlines
    p.rect((23, 2, 24, 33), WHT)                                         # the halfway line
    p.d.ellipse((17, 11, 30, 24), outline=rgb(WHT))                      # centre circle
    p.d.rectangle((2, 10, 9, 25), outline=rgb(WHT)); p.d.rectangle((38, 10, 45, 25), outline=rgb(WHT))  # penalty boxes
    p.rect((0, 14, 1, 21), WHT); p.rect((46, 14, 47, 21), WHT)           # goals
    p.ell((22, 16, 25, 19), INK); p.rect((23, 17, 24, 18), WHT)          # the ball on the spot
    for (x, y, c) in ((12, 8, RED), (14, 26, RED), (34, 9, BLU), (31, 26, BLU)):
        p.ell((x - 1, y - 1, x + 1, y + 1), c)                           # players, from above


def beach_volleyball(p):
    p.rect((0, 0, W - 1, H - 1), SKY)
    p.ell((38, 1, 46, 9), YEL)                                           # the sun
    p.rect((0, 18, W - 1, 22), SEA); p.rect((4, 19, 8, 19), WHT); p.rect((30, 20, 35, 20), WHT)  # the sea
    p.rect((0, 23, W - 1, H - 1), SAND)
    p.rect((10, 8, 11, 31), DGR); p.rect((36, 8, 37, 31), DGR)           # posts
    p.rect((11, 9, 36, 15), WHT)                                         # the net
    for x in range(13, 36, 3): p.line([(x, 9), (x, 15)], GRY)
    for y in (11, 13): p.line([(11, y), (36, y)], GRY)
    p.rect((11, 8, 36, 8), INK)                                          # its top band
    p.ell((20, 1, 27, 8), YEL); p.d.arc((20, 1, 27, 8), 200, 340, fill=rgb(BLU), width=2)  # the ball, over the net
    p.ell((2, 26, 10, 29), '#e0b878')                                    # footprints in the sand
    p.ell((38, 28, 46, 31), '#e0b878')


def swimming_pool(p):
    p.rect((0, 0, W - 1, H - 1), '#dfe9f2')                              # the tiled edge
    p.rect((3, 3, 44, 32), '#3fa7e0')                                    # the water, from above
    for y in (10, 17, 24):                                               # lane ropes
        for x in range(3, 45, 2): p.rect((x, y, x, y), RED if (x // 2) % 2 else WHT)
    for y in (5, 12, 19, 26): p.rect((0, y, 2, y + 3), BLU)               # starting blocks
    p.ell((26, 12, 30, 16), '#f2c98a'); p.rect((26, 12, 30, 13), RED)    # a swimmer's head and cap
    p.line([(22, 14), (25, 14)], '#f2c98a', 2); p.line([(31, 13), (35, 11)], '#f2c98a', 2)  # arms
    for x in (19, 21): p.rect((x, 13, x, 15), WHT)                       # splashes
    p.rect((44, 3, 46, 32), '#9fb6c8')                                   # the far wall


def ski_slope(p):
    p.rect((0, 0, W - 1, H - 1), SKY)
    p.poly([(0, 18), (12, 4), (22, 16), (32, 2), (47, 18), (47, 35), (0, 35)], '#8fa8c0')  # mountains
    p.poly([(12, 4), (8, 9), (16, 9)], SNOW); p.poly([(32, 2), (27, 8), (37, 8)], SNOW)  # snowy peaks
    p.poly([(0, 10), (47, 24), (47, 35), (0, 35)], SNOW)                 # the slope
    for (x, y) in ((5, 20), (42, 33), (12, 31)):                         # pines
        p.poly([(x, y - 7), (x - 3, y), (x + 3, y)], '#2e7d32'); p.rect((x, y, x, y + 1), BRN)
    for (x, y, c) in ((33, 28, RED), (40, 31, BLU)):                     # gates
        p.line([(x, y), (x, y - 5)], DGR); p.poly([(x, y - 5), (x + 3, y - 4), (x, y - 3)], c)
    p.ell((21, 13, 24, 16), '#f2c98a'); p.rect((20, 16, 25, 21), RED)    # the skier, on the snow
    p.line([(20, 18), (16, 23)], DGR); p.line([(25, 18), (29, 23)], DGR)  # poles
    p.line([(15, 23), (28, 26)], INK, 1); p.line([(16, 24), (29, 27)], INK, 1)  # skis


DRAW = {n: globals()[n.replace('-', '_')] for n in ORDER}


# The sports things added later.

def rugby_ball(p):
    p.ell((8, 9, 40, 27), BRN)                                         # the oval ball
    p.ell((13, 11, 22, 15), '#b07a45')                                 # a shine
    p.rect((16, 17, 32, 18), LINE)                                     # the seam
    for x in range(18, 31, 3): p.rect((x, 16, x, 19), LINE)            # its laces


def cricket_bat(p):
    p.poly([(10, 26), (30, 6), (35, 11), (15, 31)], '#e8c48a')         # the flat willow blade
    p.poly([(10, 26), (30, 6), (31, 7), (11, 27)], '#a8743a')          # its edge
    p.line([(33, 8), (42, 0)], INK, 3)                                 # the handle grip
    p.line([(31, 9), (33, 7)], RED, 3)
    p.ell((36, 22, 42, 28), RED); p.line([(37, 25), (41, 25)], LINE)   # a red ball
    for (x, y) in ((4, 20), (4, 23), (6, 20)): p.rect((x, y, x, y + 7), '#e8c48a')  # the stumps
    p.rect((3, 19, 7, 19), BRN)


def archery_target(p):
    p.line([(14, 30), (20, 18)], BRN, 2); p.line([(34, 30), (28, 18)], BRN, 2)  # the stand
    for k, c in enumerate((LINE, INK, BLU, RED, YEL)):                 # the rings
        p.ell((10 + 3 * k, 3 + 3 * k, 38 - 3 * k, 31 - 3 * k), c)
    p.line([(26, 15), (40, 5)], BRN, 1)                                # an arrow in the gold
    p.poly([(40, 5), (44, 3), (42, 7)], GRN); p.poly([(39, 3), (43, 1), (42, 4)], GRN)  # its feathers


def surfboard(p):
    p.rect((0, 22, W - 1, H - 1), SEA)                                 # the sea
    p.d.chord((10, 6, 48, 32), 90, 230, fill=rgb(SEA))                 # a curling wave
    p.d.arc((12, 8, 46, 30), 140, 230, fill=rgb(LINE), width=2)        # its foam
    p.poly([(6, 23), (26, 16), (42, 16), (24, 24)], YEL)               # the board, riding it
    p.line([(10, 22), (40, 16)], RED, 1)                               # its stripe
    p.ell((22, 6, 26, 10), '#f2c09b'); p.rect((22, 10, 26, 15), ORG)   # the surfer
    p.line([(22, 11), (16, 9)], ORG); p.line([(26, 11), (32, 8)], ORG)
    p.rect((22, 15, 23, 18), BLU); p.rect((25, 15, 26, 17), BLU)


ORDER += ['rugby-ball', 'archery-target', 'cricket-bat', 'surfboard']
NAMES.update({'rugby-ball': 'Rugby Ball', 'archery-target': 'Archery Target', 'cricket-bat': 'Cricket Bat',
              'surfboard': 'Surfboard'})
DRAW.update({n: globals()[n.replace('-', '_')] for n in ORDER[20:]})


if __name__ == '__main__':
    out = sys.argv[1]
    os.makedirs(out, exist_ok=True)
    for name in ORDER:
        p = Pic()
        DRAW[name](p)
        p.im.save(os.path.join(out, f'sport-{name}.png'))
        print(f'sport-{name}: {NAMES[name]}, {len(set(p.im.get_flattened_data()))} colours')

"""Draws the Sports theme's levels (LevelSources/sports), one pixel per cube.

Twelve pieces of sports equipment, each on a 48 x 36 board of a pale gym wall over a wooden court: dumbbell, soccer
ball, basketball, shuttlecock, baseball, tennis, ping-pong, golf, bowling, boxing glove, hockey and roller skate, from
the plainest to the busiest. Drawn from simple shapes only (no outside artwork).

    python3 Tools/level-art/draw_sports.py LevelSources/sports

Needs Pillow.
"""
import os, sys
from PIL import Image, ImageDraw

W, H = 48, 36
WALL, COURT, LINE = '#e6eef6', '#d7a46b', '#ffffff'
RED, YEL, BLU, ORG, GRN, WHT, INK, GRY, BRN, DGR = ('#e63946', '#ffd23f', '#3a86ff', '#f3722c', '#2a9d8f', '#ffffff',
                                                   '#2b2d3a', '#b8c0d0', '#8a5a2b', '#5a6275')
ORDER = ['dumbbell', 'soccer-ball', 'basketball', 'shuttlecock', 'baseball', 'tennis', 'ping-pong', 'golf', 'bowling',
         'boxing-glove', 'hockey', 'roller-skate']
NAMES = {'dumbbell': 'Dumbbell', 'soccer-ball': 'Soccer Ball', 'basketball': 'Basketball', 'shuttlecock': 'Shuttlecock',
         'baseball': 'Baseball', 'tennis': 'Tennis', 'ping-pong': 'Ping-Pong', 'golf': 'Golf', 'bowling': 'Bowling',
         'boxing-glove': 'Boxing Glove', 'hockey': 'Hockey', 'roller-skate': 'Roller Skate'}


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


DRAW = {n: globals()[n.replace('-', '_')] for n in ORDER}

if __name__ == '__main__':
    out = sys.argv[1]
    os.makedirs(out, exist_ok=True)
    for name in ORDER:
        p = Pic()
        DRAW[name](p)
        p.im.save(os.path.join(out, f'sport-{name}.png'))
        print(f'sport-{name}: {NAMES[name]}, {len(set(p.im.get_flattened_data()))} colours')

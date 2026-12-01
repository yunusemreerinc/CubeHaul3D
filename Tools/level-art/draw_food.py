"""Draws the Food theme's new levels (LevelSources/food), one pixel per cube.

Eleven dishes, each on a 36 x 36 board of warm peach with a soft shadow under it: cookie, donut, fries, cupcake,
sandwich, hot dog, burger, pizza, taco, pancakes and sushi. The theme also plays cube-hunt's Ice Cream, moved from
Nature (its file is cube-hunt's, unchanged; themes.json places it). Drawn from simple shapes only (no outside artwork).

    python3 Tools/level-art/draw_food.py LevelSources/food

Needs Pillow.
"""
import math, os, sys
from PIL import Image, ImageDraw

W = H = 36
BG, SHADOW = '#fde8d7', '#f0cdb4'
BREAD, BREAD_DK, RED, YEL, GRN, BRN, WHT, PNK, INK = ('#e8b46a', '#c98a3c', '#e63946', '#ffd23f', '#52b043', '#7a4a2a',
                                                      '#ffffff', '#ff8fc7', '#2b2d3a')
ORDER = ['cookie', 'donut', 'fries', 'cupcake', 'sandwich', 'hot-dog', 'burger', 'pizza', 'taco', 'pancakes', 'sushi']
NAMES = {'cookie': 'Cookie', 'donut': 'Donut', 'fries': 'Fries', 'cupcake': 'Cupcake', 'sandwich': 'Sandwich',
         'hot-dog': 'Hot Dog', 'burger': 'Burger', 'pizza': 'Pizza', 'taco': 'Taco', 'pancakes': 'Pancakes', 'sushi': 'Sushi'}


def rgb(h): return tuple(int(h[i:i + 2], 16) for i in (1, 3, 5)) + (255,)


class Pic:
    def __init__(self, shadow=(6, 29, 30, 34)):
        self.im = Image.new('RGBA', (W, H), rgb(BG))
        self.d = ImageDraw.Draw(self.im)
        if shadow: self.ell(shadow, SHADOW)
    def ell(self, box, c): self.d.ellipse(box, fill=rgb(c))
    def rect(self, box, c): self.d.rectangle(box, fill=rgb(c))
    def poly(self, pts, c): self.d.polygon(pts, fill=rgb(c))
    def line(self, pts, c, w=1): self.d.line(pts, fill=rgb(c), width=w)


def cookie(p):
    p.ell((5, 5, 31, 31), BREAD)
    p.ell((8, 8, 14, 13), '#f2c98a')                                     # shine
    for (x, y) in ((12, 17), (19, 10), (24, 18), (17, 23), (22, 26), (11, 24), (26, 12)):
        p.rect((x, y, x + 2, y + 1), BRN)                                # chocolate chips


def donut(p):
    p.ell((4, 6, 32, 32), BREAD)
    p.ell((6, 7, 30, 28), PNK)                                           # the icing
    p.ell((14, 14, 22, 21), BG)                                          # the hole
    for (x, y, c) in ((10, 11, YEL), (24, 10, WHT), (27, 19, YEL), (9, 21, WHT), (18, 9, '#3a86ff'), (21, 24, '#3a86ff')):
        p.rect((x, y, x + 1, y), c)                                      # sprinkles


def fries(p):
    for (x, h) in ((11, 6), (14, 3), (17, 1), (20, 4), (23, 2), (26, 6)):
        p.rect((x, h, x + 2, 18), YEL)                                   # the fries
        p.rect((x, h, x + 2, h), '#e0a800')
    p.poly([(8, 14), (30, 14), (27, 33), (11, 33)], RED)                 # the box
    p.ell((15, 19, 23, 26), YEL); p.ell((17, 21, 21, 24), RED)           # a logo


def cupcake(p):
    p.poly([(9, 20), (27, 20), (24, 33), (12, 33)], '#3a86ff')           # the cup
    for x in (12, 16, 20, 24): p.line([(x, 21), (x - 1 + (x - 18) // 6, 32)], '#2a6fd1')
    for (x, y, r) in ((18, 12, 8), (12, 17, 5), (24, 17, 5), (18, 6, 5)):
        p.ell((x - r, y - r, x + r, y + r), PNK)                         # the frosting
    p.ell((16, 0, 21, 5), RED)                                           # a cherry
    p.ell((13, 10, 16, 13), '#ffc4e1')


def sandwich(p):
    p.d.rounded_rectangle((3, 20, 33, 29), radius=3, fill=rgb(BREAD_DK))  # the bottom slice
    p.d.rounded_rectangle((5, 21, 31, 27), radius=2, fill=rgb('#f7dca8'))
    p.rect((3, 18, 33, 19), YEL)                                         # cheese
    p.rect((4, 15, 32, 17), RED)                                         # tomato
    for x in range(2, 34, 4): p.ell((x, 12, x + 4, 15), GRN)             # lettuce
    p.d.rounded_rectangle((3, 3, 33, 12), radius=4, fill=rgb(BREAD_DK))   # the top slice
    p.d.rounded_rectangle((5, 5, 31, 11), radius=3, fill=rgb('#f7dca8'))


def hot_dog(p):
    p.d.rounded_rectangle((2, 15, 34, 27), radius=6, fill=rgb(BREAD))    # the bun
    p.d.rounded_rectangle((0, 13, 35, 20), radius=4, fill=rgb('#b5452c'))  # the sausage
    for x in range(4, 33, 4): p.line([(x, 15), (x + 2, 17)], YEL)       # mustard zigzag
    p.d.rounded_rectangle((3, 19, 33, 25), radius=4, fill=rgb(BREAD_DK))


def burger(p):
    p.d.chord((4, 3, 32, 25), 180, 360, fill=rgb(BREAD))                 # the top bun
    for (x, y) in ((11, 7), (17, 5), (23, 7), (14, 10), (21, 10)): p.rect((x, y, x + 1, y), '#fff3c4')  # seeds
    p.rect((3, 14, 33, 16), GRN)                                         # lettuce
    p.rect((4, 17, 32, 18), YEL)                                         # cheese
    p.rect((4, 19, 32, 23), BRN)                                         # the patty
    p.d.rounded_rectangle((4, 24, 32, 30), radius=3, fill=rgb(BREAD))    # the bottom bun


def pizza(p):
    p.poly([(18, 33), (3, 6), (33, 6)], YEL)                             # cheese
    p.d.rounded_rectangle((2, 3, 34, 8), radius=2, fill=rgb(BREAD_DK))   # the crust
    for (x, y) in ((12, 12), (22, 11), (17, 19), (15, 26), (22, 22)):
        p.ell((x - 2, y - 2, x + 2, y + 2), RED)                         # pepperoni
    for (x, y) in ((9, 16), (26, 15), (19, 14)): p.rect((x, y, x + 1, y + 1), GRN)  # basil


def taco(p):
    p.d.chord((3, 6, 33, 38), 180, 360, fill=rgb(GRN))                   # lettuce peeking out
    for (x, y) in ((9, 10), (15, 7), (21, 7), (27, 10)): p.ell((x - 2, y - 2, x + 2, y + 2), RED)  # tomatoes
    p.rect((6, 13, 30, 15), BRN)                                         # the filling
    p.d.chord((3, 12, 33, 44), 180, 360, fill=rgb(YEL))                  # the shell
    p.d.arc((3, 12, 33, 44), 180, 360, fill=rgb('#e0a800'), width=1)
    for (x, y) in ((10, 22), (16, 19), (22, 21), (27, 25)): p.rect((x, y, x + 1, y), '#e0a800')


def pancakes(p):
    for y in (24, 19, 14, 9):                                            # the stack
        p.d.rounded_rectangle((5, y, 31, y + 6), radius=3, fill=rgb(BREAD))
        p.line([(7, y + 5), (29, y + 5)], BREAD_DK)
    p.poly([(7, 10), (29, 10), (27, 16), (24, 13), (20, 18), (16, 13), (12, 17), (9, 13)], '#a0522d')  # syrup
    p.rect((15, 5, 21, 9), '#fff3a0')                                    # butter
    p.ell((26, 1, 31, 6), RED)                                           # a strawberry on top


def sushi(p):
    p.ell((1, 12, 17, 28), INK); p.ell((3, 14, 15, 26), WHT); p.ell((6, 17, 12, 23), '#ff8c5a')  # a maki roll
    p.d.rounded_rectangle((18, 18, 34, 27), radius=4, fill=rgb(WHT))     # nigiri rice
    p.d.rounded_rectangle((17, 12, 35, 20), radius=4, fill=rgb('#ff8c5a'))  # salmon
    for x in (21, 26, 31): p.line([(x, 13), (x - 2, 19)], '#ffc4a3')
    p.rect((24, 12, 27, 27), INK)                                        # nori band
    p.line([(4, 6), (24, 2)], BRN, 1); p.line([(6, 8), (26, 4)], BRN, 1)  # chopsticks


DRAW = {n: globals()[n.replace('-', '_')] for n in ORDER}

if __name__ == '__main__':
    out = sys.argv[1]
    os.makedirs(out, exist_ok=True)
    for name in ORDER:
        p = Pic()
        DRAW[name](p)
        p.im.save(os.path.join(out, f'food-{name}.png'))
        print(f'food-{name}: {NAMES[name]}, {len(set(p.im.get_flattened_data()))} colours')

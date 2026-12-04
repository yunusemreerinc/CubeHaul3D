"""Draws the Food theme's new levels (LevelSources/food), one pixel per cube.

Twenty-three dishes, each on a 36 x 36 board of warm peach with a soft shadow under it: cookie, donut, fries, cupcake,
sandwich, hot dog, burger, pizza, taco, pancakes and sushi, then lasagna, muffin, macaron, brownie, cheesecake, nachos,
kebab, omelette, onion rings, cinnamon roll, milkshake and simit (added later; the theme places every dish by its
measured difficulty). The theme also plays cube-hunt's Ice Cream, moved from Nature (its file is cube-hunt's,
unchanged; themes.json places it). Drawn from simple shapes only (no outside artwork).

    python3 Tools/level-art/draw_food.py LevelSources/food

Needs Pillow.
"""
import math, os, sys
from PIL import Image, ImageDraw

W = H = 36
BG, SHADOW = '#fde8d7', '#f0cdb4'
BREAD, BREAD_DK, RED, YEL, GRN, BRN, WHT, PNK, INK = ('#e8b46a', '#c98a3c', '#e63946', '#ffd23f', '#52b043', '#7a4a2a',
                                                      '#ffffff', '#ff8fc7', '#2b2d3a')
ORDER = ['cookie', 'donut', 'fries', 'cupcake', 'sandwich', 'hot-dog', 'burger', 'pizza', 'taco', 'pancakes', 'sushi',
         'lasagna', 'muffin', 'macaron', 'brownie', 'cheesecake', 'nachos', 'kebab', 'omelette', 'onion-rings',
         'cinnamon-roll', 'milkshake', 'simit']
NAMES = {'cookie': 'Cookie', 'donut': 'Donut', 'fries': 'Fries', 'cupcake': 'Cupcake', 'sandwich': 'Sandwich',
         'hot-dog': 'Hot Dog', 'burger': 'Burger', 'pizza': 'Pizza', 'taco': 'Taco', 'pancakes': 'Pancakes', 'sushi': 'Sushi'}
NAMES.update({n: ' '.join(w.capitalize() for w in n.split('-')) for n in ORDER[11:]})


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


def lasagna(p):
    for k, (y, c) in enumerate(((12, BREAD), (15, RED), (18, BREAD), (21, RED), (24, BREAD))):
        p.rect((6, y, 29, y + 2), c)                                     # layers of pasta and sauce
    for x in range(7, 29, 4): p.rect((x, 16, x + 1, 16), BRN); p.rect((x + 2, 22, x + 3, 22), BRN)  # the meat
    p.d.rounded_rectangle((5, 8, 30, 12), radius=2, fill=rgb(YEL))      # melted cheese on top
    for x in (9, 16, 23): p.rect((x, 12, x + 1, 14), YEL)                # dripping down
    p.rect((6, 27, 29, 28), BREAD_DK)                                    # the crisp base
    p.poly([(16, 8), (19, 4), (21, 8)], GRN)                             # a basil leaf


def muffin(p):
    p.poly([(9, 18), (27, 18), (25, 31), (11, 31)], '#3a86ff')           # the paper cup
    for x in (12, 16, 20, 24): p.line([(x, 18), (x - (1 if x < 18 else -1), 31)], '#1d4fa8')
    p.ell((6, 6, 30, 22), BREAD_DK)                                      # the domed top
    p.ell((10, 8, 17, 12), BREAD)
    for (x, y) in ((13, 14), (19, 10), (24, 15), (17, 17), (22, 19), (10, 18)): p.rect((x, y, x + 1, y + 1), BRN)  # chocolate chips


def macaron(p):
    for (y, c) in ((22, '#ff8fc7'), (14, '#9be38a'), (6, '#c9a0ff')):    # a stack of three
        p.d.rounded_rectangle((8, y, 28, y + 3), radius=2, fill=rgb(c))
        p.rect((9, y + 4, 27, y + 4), WHT)                               # the cream filling
        p.d.rounded_rectangle((8, y + 5, 28, y + 8), radius=2, fill=rgb(c))
    p.rect((6, 31, 30, 31), BREAD)


def brownie(p):
    p.ell((3, 24, 33, 33), WHT)                                          # a plate
    p.rect((7, 12, 29, 27), '#3e2418')                                   # the brownie
    p.rect((7, 12, 29, 14), BRN)                                         # its crackly top
    for (x, y) in ((10, 13), (17, 12), (24, 13)): p.line([(x, y), (x + 3, y + 1)], '#3e2418')
    for (x, y) in ((11, 18), (19, 20), (25, 17), (14, 24)): p.ell((x - 1, y - 1, x + 2, y + 1), BREAD_DK)  # walnuts
    for (x, y) in ((9, 11), (14, 10), (20, 11), (26, 10), (12, 9)): p.im.putpixel((x, y), rgb(WHT))  # sugar


def cheesecake(p):
    p.poly([(4, 28), (32, 28), (32, 16), (12, 12)], '#ffe08a')           # a wedge, the point at the back
    p.rect((4, 26, 32, 29), BREAD_DK)                                    # the biscuit base
    p.poly([(12, 12), (32, 16), (32, 18), (11, 14)], RED)                # strawberry sauce on top
    for x in (16, 22, 28): p.rect((x, 16, x + 1, 19 + (x % 3)), RED)    # dripping down the side
    p.ell((18, 6, 26, 14), RED); p.poly([(20, 6), (22, 3), (24, 6)], GRN)  # a strawberry


def nachos(p):
    p.ell((3, 20, 33, 33), '#2a6fd1')                                    # a bowl
    for (pts) in ([(6, 22), (12, 8), (16, 22)], [(13, 22), (19, 5), (24, 21)], [(20, 22), (27, 9), (31, 23)],
                  [(9, 22), (6, 12), (14, 16)], [(23, 20), (31, 14), (30, 22)]):
        p.poly(pts, '#e8a33d')                                           # tortilla chips
    for (x, y) in ((12, 15), (19, 12), (25, 15), (16, 19)): p.ell((x - 2, y - 1, x + 2, y + 2), '#ffe066')  # cheese
    for (x, y) in ((10, 19), (22, 17), (27, 19)): p.rect((x, y, x + 1, y + 1), RED)  # salsa
    for (x, y) in ((15, 13), (24, 11)): p.rect((x, y, x + 1, y), GRN)     # jalapeno


def kebab(p):
    for (y0, off) in ((8, 0), (20, 2)):                                  # two skewers
        p.line([(2, y0 + 6), (34, y0 - 2)], '#8a929c', 1)
        for k, c in enumerate((BRN, RED, BRN, GRN, BRN, '#ff8c42', BRN)):
            x = 6 + 4 * k + off
            y = y0 + 5 - k
            p.d.rounded_rectangle((x - 2, y - 3, x + 2, y + 3), radius=1, fill=rgb(c))


def omelette(p):
    p.ell((2, 8, 34, 32), WHT); p.d.ellipse((2, 8, 34, 32), outline=rgb('#b9c4d0'))  # a plate
    p.d.chord((7, 6, 29, 30), 0, 180, fill=rgb(YEL))                      # the folded omelette
    for (x, y) in ((11, 21), (17, 25), (23, 22), (20, 20)): p.ell((x - 1, y - 1, x + 1, y + 1), '#e8a33d')  # browned spots
    for (x, y) in ((13, 23), (21, 26), (25, 20)): p.im.putpixel((x, y), rgb(GRN))  # herbs
    p.ell((24, 11, 30, 16), RED); p.ell((26, 12, 28, 14), '#ff8f8f')      # a tomato


def onion_rings(p):
    for (cx, cy, r) in ((12, 22, 8), (23, 20, 8), (17, 12, 7)):         # a stack of rings
        p.ell((cx - r, cy - r, cx + r, cy + r), BREAD)
        for k in range(8):
            a = k * math.pi / 4
            p.im.putpixel((int(cx + (r - 1) * math.cos(a)), int(cy + (r - 1) * math.sin(a))), rgb(BREAD_DK))  # crumbs
        p.ell((cx - r + 4, cy - r + 4, cx + r - 4, cy + r - 4), BG)
    p.ell((26, 26, 34, 33), WHT); p.ell((27, 27, 33, 31), RED)            # a dip of ketchup


def cinnamon_roll(p):
    p.ell((5, 5, 31, 31), BREAD)                                         # the roll from above
    pts = [(18 + (1.2 * t) * math.cos(t), 18 + (1.2 * t) * math.sin(t)) for t in [k / 4 for k in range(0, 46)]]
    p.line(pts, '#9c5a2c', 2)                                            # the cinnamon swirl
    for (a, b) in (((9, 10), (16, 13)), ((20, 8), (26, 14)), ((8, 22), (14, 20)), ((19, 24), (27, 22))):
        p.line([a, b], WHT)                                              # icing


def milkshake(p):
    p.line([(20, 12), (32, 1)], RED, 2)                                  # a striped straw
    for (x, y) in ((26, 6), (29, 3)): p.rect((x, y, x + 1, y + 1), WHT)
    p.poly([(10, 12), (26, 12), (23, 32), (13, 32)], '#cfe8ff')          # the glass
    p.poly([(11, 15), (25, 15), (23, 31), (13, 31)], PNK)                # the shake
    p.ell((9, 6, 27, 15), WHT)                                           # whipped cream
    p.ell((14, 2, 19, 7), RED)                                           # a cherry


def simit(p):
    p.ell((3, 9, 27, 31), '#b5652c')                                     # the ring of bread
    p.ell((6, 12, 24, 28), '#d9893f')
    p.ell((11, 16, 19, 24), BG)                                          # the hole
    for k in range(14):                                                  # sesame seeds
        a = k * math.pi / 7
        p.im.putpixel((int(15 + 9 * math.cos(a)), int(20 + 8 * math.sin(a))), rgb('#ffd98a'))
        p.im.putpixel((int(15 + 6.5 * math.cos(a + 0.2)), int(20 + 6 * math.sin(a + 0.2))), rgb('#ffd98a'))
    p.poly([(26, 14), (34, 14), (32, 22), (33, 30), (27, 30), (28, 22)], '#e0eef8')  # a tulip glass of tea
    p.poly([(27, 18), (33, 18), (32, 22), (32, 29), (28, 29), (28, 22)], '#b23a1f')


DRAW = {n: globals()[n.replace('-', '_')] for n in ORDER}

if __name__ == '__main__':
    out = sys.argv[1]
    os.makedirs(out, exist_ok=True)
    for name in ORDER:
        p = Pic()
        DRAW[name](p)
        p.im.save(os.path.join(out, f'food-{name}.png'))
        print(f'food-{name}: {NAMES[name]}, {len(set(p.im.get_flattened_data()))} colours')

"""Draws the Amusement Park theme's levels (LevelSources/amusement-park), one pixel per cube.

Twelve fairground sights, each on a 48 x 36 board of sky over grass: balloons, cotton candy, popcorn, ticket, circus
tent, bumper car, swing ride, drop tower, pirate ship, carousel, Ferris wheel and roller coaster, from the plainest to
the busiest. Drawn from simple shapes only (no outside artwork).

Twelve more were added later (Log Flume, Bounce House, Candy Apple, Ring Toss, Mini Train, Pendulum Ride, Hall of
Mirrors, Teacup Ride, Ticket Booth, Water Slide, Hook-a-Duck and Sky Ride), placed among the first ones by difficulty,
so that the theme is 24.

    python3 Tools/level-art/draw_amusement_park.py LevelSources/amusement-park

The pictures are drawn 48 x 36; those whose top row and bottom row are each one colour were then made 48 x 48
by Tools/level-art/pad_to_48x48.py (six rows more above and below): run it again after drawing them.

Needs Pillow.
"""
import math, os, sys
from PIL import Image, ImageDraw

W, H = 48, 36
SKY, GRASS = '#bde4ff', '#7cc95a'
RED, YEL, BLU, WHT, PNK, PUR, ORG, GRN, GRY, DGR, BRN = ('#e63946', '#ffd23f', '#3a86ff', '#ffffff', '#ff8fc7', '#8e5bd6',
                                                         '#ff8c2b', '#2a9d8f', '#9aa3b5', '#4a5266', '#8a5a2b')
ORDER = ['balloons', 'cotton-candy', 'popcorn', 'ticket', 'circus-tent', 'bumper-car', 'swing-ride', 'drop-tower',
         'pirate-ship', 'carousel', 'ferris-wheel', 'roller-coaster']
NAMES = {'balloons': 'Balloons', 'cotton-candy': 'Cotton Candy', 'popcorn': 'Popcorn', 'ticket': 'Ticket',
         'circus-tent': 'Circus Tent', 'bumper-car': 'Bumper Car', 'swing-ride': 'Swing Ride', 'drop-tower': 'Drop Tower',
         'pirate-ship': 'Pirate Ship', 'carousel': 'Carousel', 'ferris-wheel': 'Ferris Wheel',
         'roller-coaster': 'Roller Coaster'}


def rgb(h): return tuple(int(h[i:i + 2], 16) for i in (1, 3, 5)) + (255,)


class Pic:
    def __init__(self, grass=31):
        self.im = Image.new('RGBA', (W, H), rgb(SKY))
        self.d = ImageDraw.Draw(self.im)
        self.rect((0, grass, W - 1, H - 1), GRASS)
    def ell(self, box, c): self.d.ellipse(box, fill=rgb(c))
    def rect(self, box, c): self.d.rectangle(box, fill=rgb(c))
    def poly(self, pts, c): self.d.polygon(pts, fill=rgb(c))
    def line(self, pts, c, w=1): self.d.line(pts, fill=rgb(c), width=w)


def balloons(p):
    for (x, y, c) in ((14, 9, RED), (24, 6, YEL), (34, 10, BLU)):
        p.line([(x, y + 7), (24, 31)], DGR)                              # strings
        p.ell((x - 6, y - 6, x + 6, y + 8), c)
        p.poly([(x - 1, y + 8), (x + 1, y + 8), (x, y + 10)], c)          # the knot


def cotton_candy(p):
    p.poly([(21, 18), (27, 18), (24, 34)], WHT)                          # the paper cone
    p.line([(22, 21), (26, 21)], BLU); p.line([(23, 26), (25, 26)], BLU)
    for (x, y, r) in ((24, 10, 9), (17, 13, 6), (31, 13, 6), (20, 5, 5), (28, 5, 5)):
        p.ell((x - r, y - r, x + r, y + r), PNK)                         # the candy
    p.ell((18, 6, 22, 10), '#ffc4e1')


def popcorn(p):
    for (x, y, r) in ((17, 9, 5), (24, 6, 5), (31, 9, 5), (20, 4, 4), (28, 4, 4), (24, 11, 4)):
        p.ell((x - r, y - r, x + r, y + r), '#fff3c4')                   # the popcorn
    for (x, y) in ((19, 8), (26, 5), (30, 10), (23, 10)): p.rect((x, y, x + 1, y + 1), YEL)
    p.poly([(13, 12), (35, 12), (31, 34), (17, 34)], WHT)                # the box
    for x in (15, 21, 27): p.poly([(x, 12), (x + 3, 12), (x + 2 + (x - 24) // 6, 34), (x + (x - 24) // 6, 34)], RED)  # stripes


def ticket(p):
    p.rect((6, 9, 41, 27), YEL)                                          # the ticket
    for y in (9, 27): p.ell((3, y - 3, 9, y + 3), SKY); p.ell((38, y - 3, 44, y + 3), SKY)  # notched corners
    p.rect((10, 12, 37, 24), ORG)
    p.rect((12, 14, 35, 22), YEL)
    for (x, y) in ((16, 16), (16, 19), (22, 16), (22, 19), (28, 16), (28, 19)): p.rect((x, y, x + 2, y + 1), RED)  # print
    for y in range(11, 26, 2): p.im.putpixel((31, y), rgb(ORG))         # the tear line


def circus_tent(p):
    p.poly([(24, 3), (42, 16), (6, 16)], RED)                            # roof
    for k in range(4): p.poly([(24, 3), (10 + k * 8, 16), (14 + k * 8, 16)], WHT)  # stripes on the roof
    p.rect((8, 16, 40, 31), WHT)                                         # walls
    for x in range(8, 40, 8): p.rect((x, 16, x + 3, 31), RED)
    p.poly([(20, 31), (24, 20), (28, 31)], DGR)                          # the door
    p.line([(24, 3), (24, 0)], DGR); p.poly([(24, 0), (29, 1), (24, 2)], YEL)  # the flag


def bumper_car(p):
    p.rect((4, 29, 43, 31), GRY)                                         # the floor
    p.d.rounded_rectangle((7, 16, 40, 28), radius=4, fill=rgb(DGR))       # the rubber bumper
    p.d.rounded_rectangle((9, 13, 38, 26), radius=4, fill=rgb(RED))
    p.rect((16, 9, 30, 16), RED); p.rect((18, 10, 28, 15), '#ffe3e6')     # the seat back
    p.line([(30, 15), (34, 10)], DGR, 2); p.ell((32, 7, 37, 11), DGR)    # steering wheel
    p.line([(24, 9), (24, 0)], DGR)                                      # the pole to the ceiling
    p.ell((22, 0, 26, 2), YEL)                                           # spark


def swing_ride(p):
    p.rect((22, 8, 25, 31), GRY)                                         # the mast
    p.d.chord((8, 1, 40, 15), 180, 360, fill=rgb(PUR))                   # the canopy
    p.rect((8, 8, 40, 9), YEL)
    for (x0, x1, c) in ((10, 4, RED), (16, 12, BLU), (32, 36, YEL), (38, 44, GRN)):
        p.line([(x0, 9), (x1, 22)], DGR)                                 # chains swung out
        p.rect((x1 - 2, 22, x1 + 1, 24), c)                              # seats


def drop_tower(p):
    p.rect((20, 2, 27, 31), GRY)                                         # the tower
    for y in range(4, 31, 4): p.line([(20, y), (27, y + 3)], DGR)        # the lattice
    p.rect((14, 0, 33, 2), RED)                                          # the top
    p.rect((14, 14, 33, 19), YEL)                                        # the ring of seats, halfway down
    for x in range(15, 33, 3): p.rect((x, 19, x + 1, 22), BLU)           # dangling legs
    p.rect((16, 28, 31, 31), DGR)                                        # base


def pirate_ship(p):
    p.line([(24, 2), (14, 19)], GRY); p.line([(24, 2), (34, 19)], GRY)   # arms down to the ship
    p.d.chord((9, 8, 39, 29), 0, 180, fill=rgb(BRN))                     # the boat
    p.rect((9, 18, 39, 19), '#c08a50')                                   # its rail
    for x in (14, 20, 26, 32): p.ell((x, 21, x + 2, 23), YEL)            # portholes
    p.line([(24, 18), (24, 7)], DGR); p.poly([(25, 8), (32, 11), (25, 15)], WHT)  # mast and sail
    p.line([(24, 2), (6, 31)], DGR, 2); p.line([(24, 2), (42, 31)], DGR, 2)  # the A-frame, in front
    p.ell((22, 0, 26, 4), YEL)                                           # the pivot


def carousel(p):
    p.poly([(24, 0), (44, 9), (4, 9)], RED)                              # the roof
    for k in range(5): p.poly([(24, 0), (6 + k * 8, 9), (10 + k * 8, 9)], YEL)
    p.rect((4, 9, 44, 11), PUR)                                          # the rim
    for x in range(6, 44, 4): p.im.putpixel((x, 10), rgb(YEL))          # lights
    p.rect((23, 11, 25, 28), YEL)                                        # the centre pole
    for (x, y, c) in ((9, 17, WHT), (34, 19, BRN)):                      # two horses on poles
        p.line([(x + 5, 11), (x + 5, 28)], YEL)
        p.ell((x, y, x + 10, y + 5), c); p.rect((x + 8, y - 3, x + 11, y + 1), c)  # body and head
        p.line([(x + 2, y + 5), (x + 1, y + 8)], c); p.line([(x + 8, y + 5), (x + 9, y + 8)], c)
    p.rect((4, 28, 44, 31), PUR)                                         # the platform


def ferris_wheel(p):
    cx, cy, r = 24, 15, 13
    p.line([(cx, cy), (14, 31)], DGR, 2); p.line([(cx, cy), (34, 31)], DGR, 2)  # the stand
    p.d.ellipse((cx - r, cy - r, cx + r, cy + r), outline=rgb(GRY), width=2)
    for k in range(8):                                                   # spokes and gondolas
        a = math.radians(k * 45)
        x, y = cx + r * math.cos(a), cy + r * math.sin(a)
        p.line([(cx, cy), (x, y)], GRY)
        c = (RED, YEL, BLU, GRN)[k % 4]
        p.rect((x - 2, y, x + 2, y + 3), c)
    p.ell((cx - 2, cy - 2, cx + 2, cy + 2), PUR)


def roller_coaster(p):
    track = [(0, 26), (6, 26), (12, 6), (18, 6), (24, 22), (30, 22), (36, 12), (42, 12), (47, 24)]
    for (x, y) in track[1:-1]: p.line([(x, y), (x, 31)], BRN)            # the supports
    for x in range(3, 47, 5):                                            # cross braces
        p.line([(x, 31), (x + 3, 24)], '#c08a50')
    p.line(track, RED, 2)                                                # the track
    for (x, c) in ((13, YEL), (17, BLU)):                                # cars at the top of the first hill
        p.rect((x - 2, 2, x + 2, 5), c); p.ell((x - 1, 0, x + 1, 2), PNK)  # car and a rider
    p.d.rounded_rectangle((26, 26, 34, 31), radius=1, fill=rgb(PUR))    # the station


DRAW = {n: globals()[n.replace('-', '_')] for n in ORDER}


# The sights added later.
WATER = '#1f6fd1'


def candy_apple(p):
    p.rect((23, 2, 24, 14), BRN)                                       # the stick
    p.ell((12, 10, 36, 32), RED)                                       # the apple in red candy
    p.ell((16, 14, 21, 19), WHT)                                       # a shine
    p.ell((14, 28, 34, 34), '#b02a35')                                 # the candy pooled at the bottom


def ring_toss(p):
    p.rect((4, 22, 43, 30), RED); p.rect((4, 22, 43, 23), WHT)         # the stall's counter
    for x in (10, 18, 26, 34): p.rect((x, 12, x + 2, 21), GRN)         # bottles
    for x in (10, 18, 26, 34): p.rect((x + 1, 9, x + 1, 11), GRN)
    p.d.ellipse((16, 15, 22, 19), outline=rgb(YEL), width=2)           # a ring landed
    p.d.ellipse((30, 2, 38, 7), outline=rgb(YEL), width=2)             # one in the air


def bounce_house(p):
    p.rect((6, 14, 41, 31), RED)                                       # the castle
    for x in (6, 34): p.rect((x, 6, x + 7, 14), BLU)                   # towers
    for x in (6, 10, 34, 38): p.rect((x, 4, x + 3, 6), YEL)            # their tops
    p.d.pieslice((17, 16, 30, 40), 180, 360, fill=rgb(YEL))            # the door
    for x in range(8, 40, 6): p.rect((x, 12, x + 3, 14), BLU)          # battlements
    p.rect((4, 29, 43, 31), BLU)                                       # the puffy base


def teacup_ride(p):
    p.ell((4, 26, 43, 34), PUR)                                        # the spinning floor
    for (x, y, c) in ((8, 16, PNK), (20, 12, YEL), (32, 16, BLU)):     # three cups
        p.d.chord((x, y - 6, x + 11, y + 10), 0, 180, fill=rgb(c))
        p.rect((x, y + 1, x + 11, y + 2), WHT)
        p.d.arc((x + 9, y + 2, x + 14, y + 8), 270, 90, fill=rgb(c), width=2)  # handle
        p.rect((x + 4, y + 10, x + 7, 27), GRY)


def hook_a_duck(p):
    p.rect((2, 22, 45, 31), BLU); p.rect((2, 22, 45, 23), WHT)         # the pool's rim
    p.rect((3, 24, 44, 30), WATER)
    for x in (7, 17, 27, 37):                                          # ducks bobbing
        p.ell((x, 18, x + 7, 25), YEL); p.ell((x + 4, 14, x + 9, 19), YEL)
        p.rect((x + 9, 16, x + 10, 17), ORG); p.rect((x + 6, 15, x + 6, 15), DGR)
    p.line([(30, 1), (22, 9)], BRN, 2)                                 # the fishing pole
    p.line([(22, 9), (22, 15)], DGR); p.rect((21, 15, 23, 16), DGR)    # its hook


def ticket_booth(p):
    p.rect((10, 12, 37, 31), RED)                                      # the booth
    for x in range(10, 38, 6): p.rect((x, 12, x + 2, 31), WHT)         # stripes
    p.poly([(6, 12), (23.5, 2), (41, 12)], YEL)                        # the roof
    p.rect((15, 15, 32, 23), SKY); p.rect((15, 15, 32, 16), DGR)       # the window
    p.rect((13, 24, 34, 26), BRN)                                      # the counter
    p.rect((20, 6, 27, 9), WHT); p.rect((22, 7, 25, 8), RED)           # the sign
    p.ell((26, 18, 29, 21), PNK)                                       # the seller


def mini_train(p):
    p.rect((0, 30, 47, 31), BRN)                                       # the track
    p.rect((30, 16, 43, 27), RED); p.rect((33, 9, 42, 16), RED)        # the engine
    p.rect((35, 11, 40, 14), SKY)
    p.rect((32, 10, 33, 15), DGR); p.rect((30, 8, 34, 9), DGR)         # the funnel
    for x0, c in ((3, BLU), (16, YEL)):                                # carriages
        p.rect((x0, 19, x0 + 11, 27), c); p.rect((x0 + 2, 15, x0 + 4, 18), PNK); p.rect((x0 + 7, 15, x0 + 9, 18), PNK)  # riders
    for x in (6, 12, 19, 25, 33, 40): p.ell((x - 2, 26, x + 2, 30), DGR)


def log_flume(p):
    p.poly([(0, 6), (20, 6), (40, 28), (47, 28), (47, 33), (36, 33), (16, 11), (0, 11)], BRN)  # the flume, going down
    p.poly([(0, 7), (20, 7), (39, 30), (47, 30), (47, 31), (38, 31), (18, 9), (0, 9)], WATER)
    p.ell((20, 8, 32, 18), BRN); p.ell((22, 9, 30, 13), '#c08a4f')     # the log boat on its way
    p.ell((23, 6, 26, 9), PNK); p.ell((27, 6, 30, 9), YEL)              # riders
    for (x, y) in ((38, 24), (42, 22), (45, 25), (40, 20)): p.rect((x, y, x + 1, y + 1), WHT)  # splash


def water_slide(p):
    p.rect((32, 4, 35, 31), GRY); p.rect((40, 4, 43, 31), GRY)         # the tower
    p.rect((30, 3, 45, 5), RED)
    p.line([(32, 6), (8, 12), (30, 18), (6, 26)], YEL, 5)              # the winding slide
    p.line([(32, 6), (8, 12), (30, 18), (6, 26)], BLU, 1)
    p.rect((0, 27, 20, 31), WATER)                                     # the pool
    for (x, y) in ((3, 25), (8, 24), (13, 25)): p.rect((x, y, x, y), WHT)


def pendulum_ride(p):
    p.poly([(10, 31), (23, 4), (25, 4), (14, 31)], GRY); p.poly([(37, 31), (24, 4), (22, 4), (33, 31)], GRY)  # the A-frame
    p.ell((20, 1, 27, 8), RED)                                         # the pivot
    p.line([(23.5, 4), (38, 22)], DGR, 3)                              # the swinging arm
    p.ell((31, 18, 45, 32), PUR)                                       # the ring of seats
    for k in range(6):
        a = math.radians(k * 60)
        p.ell((37 + 5 * math.cos(a), 24 + 5 * math.sin(a), 39 + 5 * math.cos(a), 26 + 5 * math.sin(a)), YEL)


def sky_ride(p):
    p.rect((2, 8, 5, 31), GRY); p.rect((42, 8, 45, 31), GRY)           # the towers
    p.line([(4, 8), (44, 12)], DGR)                                    # the cable
    for (x, c) in ((12, RED), (24, BLU), (36, YEL)):                   # chairs hanging from it
        y = 9 + (x - 4) // 10
        p.line([(x, y), (x, y + 8)], DGR)
        p.rect((x - 3, y + 8, x + 3, y + 10), c); p.rect((x - 3, y + 5, x - 2, y + 8), c)
        p.ell((x - 1, y + 4, x + 2, y + 7), PNK)                       # a rider
    for x in range(8, 40, 8): p.ell((x, 24, x + 8, 32), GRN)           # tree tops below


def hall_of_mirrors(p):
    p.rect((4, 10, 43, 31), PUR)                                       # the building
    p.poly([(2, 10), (23.5, 1), (45, 10)], PNK)                        # the roof
    for x in (8, 19, 30):                                              # the funny mirrors
        p.rect((x, 14, x + 8, 27), YEL)
        p.ell((x + 1, 15, x + 7, 26), SKY)
    p.ell((10, 18, 15, 25), ORG); p.ell((22, 16, 24, 26), ORG); p.ell((31, 20, 38, 24), ORG)  # a stretched, a thin, a squashed reflection
    for x in range(6, 42, 5): p.rect((x, 9, x + 1, 9), WHT)            # lights


ORDER += ['log-flume', 'teacup-ride', 'water-slide', 'hall-of-mirrors', 'ring-toss', 'hook-a-duck', 'mini-train',
          'bounce-house', 'pendulum-ride', 'sky-ride', 'ticket-booth', 'candy-apple']
NAMES.update({'log-flume': 'Log Flume', 'teacup-ride': 'Teacup Ride', 'water-slide': 'Water Slide',
              'hall-of-mirrors': 'Hall of Mirrors', 'ring-toss': 'Ring Toss', 'hook-a-duck': 'Hook-a-Duck',
              'mini-train': 'Mini Train', 'bounce-house': 'Bounce House', 'pendulum-ride': 'Pendulum Ride',
              'sky-ride': 'Sky Ride', 'ticket-booth': 'Ticket Booth', 'candy-apple': 'Candy Apple'})
DRAW.update({n: globals()[n.replace('-', '_')] for n in ORDER[12:]})


if __name__ == '__main__':
    out = sys.argv[1]
    os.makedirs(out, exist_ok=True)
    for name in ORDER:
        p = Pic()
        DRAW[name](p)
        p.im.save(os.path.join(out, f'park-{name}.png'))
        print(f'park-{name}: {NAMES[name]}, {len(set(p.im.get_flattened_data()))} colours')

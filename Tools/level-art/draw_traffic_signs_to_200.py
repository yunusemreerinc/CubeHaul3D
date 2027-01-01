"""Draws the thirteen road signs that bring the Traffic Signs theme to two hundred levels (LevelSources/traffic-signs), one pixel per cube.

Turn left only, eight more warnings (kangaroos, camels, penguins, ducks, hedgehogs, a playground, elderly people, a traffic
queue), no scooters, no drones, the airport and a picnic area: the plain signs of draw_traffic_signs.py, each on its post
against the same sky in the same colours, on a 48 x 48 board.

Drawn from simple shapes only (no outside artwork); the designs follow the common shapes and colours of road signs,
simplified to the grid. The theme places every picture by its measured difficulty, not in this order.

    python3 Tools/level-art/draw_traffic_signs_to_200.py LevelSources/traffic-signs

The sky is every picture's first colour, as in the theme's other signs. Needs Pillow.
"""
import math, os, sys

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from picture_kit import *

SKY, POST, RED, WHITE, BLUE, BLACK, YELLOW, GREEN = '#bfe3f5', '#8a94a6', '#d7263d', '#ffffff', '#1f5fbf', '#1d2333', '#ffd23f', '#3fae5a'


def post(p): p.rect((22, 34, 25, 47), POST)
def triangle(p): post(p); p.poly([(23.5, 0), (47, 40), (0, 40)], RED); p.poly([(23.5, 8), (40, 36), (7, 36)], WHITE)        # red rim, white face
def diamond(p): post(p); p.poly([(23.5, -1), (45, 20), (23.5, 42), (2, 20)], BLACK); p.poly([(23.5, 2), (42, 20), (23.5, 39), (5, 20)], YELLOW)
def ban(p): post(p); p.circle(23.5, 20, 19, RED); p.circle(23.5, 20, 14.5, WHITE)
def slash(p): p.line([(13, 10), (34, 30)], RED, 4)
def board(p): post(p); p.rect((4, 2, 43, 39), WHITE); p.rect((6, 4, 41, 37), BLUE)


@art('turn-left-only', 'Turn Left Only', SKY)
def _(p): post(p); p.circle(23.5, 20, 19, BLUE); p.rect((17, 17, 30, 21), WHITE); p.rect((26, 17, 30, 31), WHITE); p.poly([(18, 10), (18, 28), (8, 19)], WHITE)


@art('kangaroo-crossing', 'Kangaroo Crossing', SKY)
def _(p):
    diamond(p); p.ell((17, 17, 27, 30), BLACK); p.poly([(20, 21), (25, 13), (28, 15), (26, 23)], BLACK); p.ell((24, 11, 32, 16), BLACK); p.poly([(24, 12), (23, 7), (27, 11)], BLACK); p.line([(19, 27), (12, 25), (9, 21)], BLACK, 2); p.line([(21, 29), (20, 32), (28, 32)], BLACK, 2); p.line([(25, 19), (30, 21)], BLACK, 1); p.rect((29, 13, 29, 13), YELLOW)
    p.ell((22, 23, 26, 27), YELLOW)


@art('camel-crossing', 'Camel Crossing', SKY)
def _(p):
    diamond(p); p.ell((17, 17, 33, 26), BLACK); p.ell((18, 12, 24, 22), BLACK); p.ell((26, 12, 32, 22), BLACK); p.line([(18, 22), (14, 21), (14, 15)], BLACK, 2); p.rect((10, 13, 15, 16), BLACK)
    for x in (18, 21, 27, 30): p.rect((x, 24, x + 1, 31 - abs(x - 24) // 6), BLACK)
    p.rect((12, 14, 12, 14), WHITE)


@art('penguin-crossing', 'Penguin Crossing', SKY)
def _(p):
    diamond(p)
    for x, y, k in ((18, 12, 1), (30, 18, 0)): h = 20 if k else 14; p.ell((x - 5 + (1 - k), y, x + 5 - (1 - k), y + h), BLACK); p.ell((x - 2, y + 6, x + 2, y + h - 1), WHITE); p.rect((x + 3, y + 3, x + 6, y + 4), BLACK); p.rect((x + 1, y + 2, x + 1, y + 2), WHITE); p.rect((x - 3, y + h, x - 1, y + h), BLACK); p.rect((x + 1, y + h, x + 3, y + h), BLACK)


@art('duck-family-crossing', 'Duck Family Crossing', SKY)
def _(p):
    triangle(p); p.ell((12, 22, 25, 32), BLACK); p.circle(14, 20, 3, BLACK); p.poly([(11, 19), (8, 21), (12, 22)], BLACK); p.rect((16, 32, 17, 34), BLACK); p.rect((20, 32, 21, 34), BLACK); p.poly([(22, 26), (28, 22), (25, 29)], BLACK); p.rect((13, 19, 13, 19), WHITE)
    for x in (28, 35): p.ell((x - 1, 29, x + 3, 33), BLACK); p.rect((x - 2, 27, x, 30), BLACK); p.rect((x + 1, 33, x + 1, 34), BLACK)


@art('hedgehog-crossing', 'Hedgehog Crossing', SKY)
def _(p):
    diamond(p); p.chord((15, 14, 35, 38), 180, 360, BLACK); p.poly([(18, 19), (9, 24), (18, 27)], BLACK)
    for a in range(200, 361, 20): x, y = math.cos(math.radians(a)), math.sin(math.radians(a)); p.line([(25 + 9 * x, 26 + 11 * y), (25 + 12 * x, 26 + 14 * y)], BLACK, 2)
    p.rect((14, 22, 15, 23), WHITE); p.spots(((20, 19), (24, 17), (28, 19), (22, 22), (27, 23), (31, 22)), YELLOW, 1, 2); p.rect((18, 27, 20, 28), BLACK); p.rect((29, 27, 31, 28), BLACK)


@art('playground-ahead', 'Playground Ahead', SKY)
def _(p):
    triangle(p); p.line([(12, 34), (34, 28)], BLACK, 2); p.poly([(23, 30), (19, 35), (27, 35)], BLACK)
    for x, y in ((15, 25), (32, 21)): p.circle(x, y, 2, BLACK); p.line([(x, y + 3), (x, y + 8)], BLACK, 2); p.line([(x, y + 4), (x + (4 if x < 24 else -4), y + 6)], BLACK, 1)
    p.circle(23, 17, 2, RED)


@art('elderly-crossing', 'Elderly Crossing', SKY)
def _(p):
    triangle(p)
    for x, y in ((18, 17), (28, 15)): p.circle(x, y, 2, BLACK); p.line([(x + 1, y + 3), (x + 2, y + 10)], BLACK, 3); p.line([(x + 1, y + 10), (x - 2, 34)], BLACK, 2); p.line([(x + 2, y + 10), (x + 4, 34)], BLACK, 2); p.line([(x, y + 5), (x - 4, y + 9)], BLACK, 1); p.line([(x - 4, y + 8), (x - 5, 34)], BLACK, 1)


@art('traffic-queue', 'Traffic Queue Ahead', SKY)
def _(p):
    triangle(p)
    for x, y, w in ((24, 15, 3), (22, 22, 4), (24, 29, 5)):
        p.rect((x - w, y + 1, x + w, y + 4), BLACK); p.rect((x - w + 1, y - 1, x + w - 1, y), BLACK); p.rect((x - w, y + 5, x - w + 1, y + 5), BLACK); p.rect((x + w - 1, y + 5, x + w, y + 5), BLACK); p.rect((x - w, y + 2, x - w + 1, y + 3), RED); p.rect((x + w - 1, y + 2, x + w, y + 3), RED)


@art('no-scooters', 'No Scooters', SKY)
def _(p):
    ban(p); p.circle(15, 28, 2, BLACK); p.circle(32, 28, 2, BLACK); p.line([(15, 27), (28, 27), (27, 11)], BLACK, 2); p.line([(28, 24), (32, 27)], BLACK, 2); p.line([(23, 12), (29, 10)], BLACK, 2); slash(p)


@art('airport-sign', 'Airport Sign', SKY)
def _(p): board(p); p.poly([(23.5, 6), (26, 9), (26, 16), (39, 24), (39, 27), (26, 23), (25, 30), (30, 34), (30, 36), (23.5, 34), (17, 36), (17, 34), (22, 30), (21, 23), (8, 27), (8, 24), (21, 16), (21, 9)], WHITE)


@art('picnic-area', 'Picnic Area', SKY)
def _(p):
    board(p); p.rect((9, 7, 38, 34), WHITE); p.rect((11, 24, 28, 25), BLACK); p.rect((9, 28, 14, 29), BLACK); p.rect((25, 28, 30, 29), BLACK); p.line([(16, 25), (12, 33)], BLACK, 2); p.line([(23, 25), (27, 33)], BLACK, 2); p.rect((32, 20, 33, 33), BLACK); p.poly([(32.5, 8), (38, 16), (27, 16)], GREEN); p.poly([(32.5, 12), (38, 22), (26, 22)], GREEN)


@art('no-drones', 'No Drones', SKY)
def _(p):
    ban(p); p.rrect((19, 16, 28, 23), 2, BLACK); p.line([(20, 18), (14, 13)], BLACK, 2); p.line([(27, 18), (33, 13)], BLACK, 2); p.line([(20, 22), (16, 28)], BLACK, 2); p.line([(27, 22), (31, 28)], BLACK, 2); p.rect((11, 12, 18, 13), BLACK); p.rect((29, 12, 36, 13), BLACK); slash(p)


if __name__ == '__main__': run('sign-', sys.argv[1] if len(sys.argv) > 1 else 'LevelSources/traffic-signs')

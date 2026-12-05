"""Draws the Traffic Signs theme's levels (LevelSources/traffic-signs), one pixel per cube.

Twelve well-known road signs, each on its post against the sky on a 40 x 40 board: stop, yield, no entry, parking,
pedestrian crossing, speed limit 50, no left turn, no U-turn, school crossing, slippery road, road works and traffic
lights, from the plainest to the busiest. Drawn from simple shapes and the small pixel fonts below only (no outside
artwork); the designs follow the common Vienna-convention shapes and colours, simplified to the grid.

Twelve more were added later (One Way, Dead End, No Parking, Narrow Road, Two-Way Traffic, Roundabout, Steep Hill,
Railroad Crossing, Bicycle Lane, No Overtaking, Falling Rocks and Deer Crossing), placed among the first ones by
difficulty, so that the theme is 24.

    python3 Tools/level-art/draw_traffic_signs.py LevelSources/traffic-signs

Needs Pillow.
"""
import math, os, sys
from PIL import Image, ImageDraw

W = H = 40
SKY, POST = '#bfe3f5', '#8a94a6'
RED, WHITE, BLUE, BLACK, YELLOW, GREEN = '#d7263d', '#ffffff', '#1f5fbf', '#1d2333', '#ffd23f', '#3fae5a'
ORDER = ['stop', 'yield', 'no-entry', 'parking', 'pedestrian-crossing', 'speed-limit-50', 'no-left-turn', 'no-u-turn',
         'school-crossing', 'slippery-road', 'road-works', 'traffic-lights',
         'roundabout', 'one-way', 'no-parking', 'bicycle-lane', 'railroad-crossing', 'falling-rocks', 'deer-crossing',
         'narrow-road', 'steep-hill', 'two-way-traffic', 'no-overtaking', 'dead-end']
NAMES = {'stop': 'Stop', 'yield': 'Yield', 'no-entry': 'No Entry', 'parking': 'Parking',
         'pedestrian-crossing': 'Pedestrian Crossing', 'speed-limit-50': 'Speed Limit 50', 'no-left-turn': 'No Left Turn',
         'no-u-turn': 'No U-Turn', 'school-crossing': 'School Crossing', 'slippery-road': 'Slippery Road',
         'road-works': 'Road Works', 'traffic-lights': 'Traffic Lights', 'roundabout': 'Roundabout', 'one-way': 'One Way',
         'no-parking': 'No Parking', 'bicycle-lane': 'Bicycle Lane', 'railroad-crossing': 'Railroad Crossing',
         'falling-rocks': 'Falling Rocks', 'deer-crossing': 'Deer Crossing', 'narrow-road': 'Narrow Road',
         'steep-hill': 'Steep Hill', 'two-way-traffic': 'Two-Way Traffic', 'no-overtaking': 'No Overtaking',
         'dead-end': 'Dead End'}

FONT = {  # 3 x 5
    'S': ["###", "#..", "###", "..#", "###"], 'T': ["###", ".#.", ".#.", ".#.", ".#."],
    'O': ["###", "#.#", "#.#", "#.#", "###"], 'P': ["###", "#.#", "###", "#..", "#.."],
    '5': ["###", "#..", "###", "..#", "###"], '0': ["###", "#.#", "#.#", "#.#", "###"],
    '1': [".#.", "##.", ".#.", ".#.", "###"], '%': ["#.#", "..#", ".#.", "#..", "#.#"],
}


def rgb(h): return tuple(int(h[i:i + 2], 16) for i in (1, 3, 5)) + (255,)


class Pic:
    def __init__(self):
        self.im = Image.new('RGBA', (W, H), rgb(SKY))
        self.d = ImageDraw.Draw(self.im)
        self.d.rectangle((18, 30, 21, 39), fill=rgb(POST))  # the post
    def ell(self, box, c): self.d.ellipse(box, fill=rgb(c))
    def rect(self, box, c): self.d.rectangle(box, fill=rgb(c))
    def poly(self, pts, c): self.d.polygon(pts, fill=rgb(c))
    def line(self, pts, c, w=1): self.d.line(pts, fill=rgb(c), width=w)
    def text(self, s, x, y, scale, c):
        for ch in s:
            for r, row in enumerate(FONT[ch]):
                for k, p in enumerate(row):
                    if p == '#': self.rect((x + k * scale, y + r * scale, x + k * scale + scale - 1, y + r * scale + scale - 1), c)
            x += 4 * scale


def octagon(cx, cy, r):
    return [(cx + r * math.cos(math.radians(22.5 + 45 * k)), cy + r * math.sin(math.radians(22.5 + 45 * k))) for k in range(8)]


def round_sign(p, ring=RED, face=WHITE):
    p.ell((4, 1, 35, 32), ring)
    p.ell((8, 5, 31, 28), face)


def warning(p):
    """A warning triangle: red rim, white face; returns nothing (the symbol goes in 12..27 x 13..27)."""
    p.poly([(19.5, 0), (38, 32), (1, 32)], RED)
    p.poly([(19.5, 6), (33, 29), (6, 29)], WHITE)


def stop(p):
    p.poly(octagon(19.5, 16.5, 17), WHITE)
    p.poly(octagon(19.5, 16.5, 15.5), RED)
    p.text('STOP', 5, 12, 2, WHITE)


def yield_(p):
    p.poly([(2, 1), (37, 1), (19.5, 32)], RED)
    p.poly([(8, 4), (31, 4), (19.5, 24)], WHITE)


def no_entry(p):
    p.ell((4, 1, 35, 32), RED)
    p.rect((8, 14, 31, 19), WHITE)


def parking(p):
    p.rect((4, 1, 35, 31), WHITE)
    p.rect((6, 3, 33, 29), BLUE)
    for r, row in enumerate(["####.", "#...#", "#...#", "####.", "#....", "#....", "#...."]):
        for k, c in enumerate(row):
            if c == '#': p.rect((12 + k * 3, 6 + r * 3, 14 + k * 3, 8 + r * 3), WHITE)


def pedestrian_crossing(p):
    p.rect((4, 1, 35, 31), BLUE)
    p.poly([(19.5, 4), (33, 28), (6, 28)], WHITE)
    for x in range(10, 30, 4): p.rect((x, 25, x + 1, 27), BLACK)          # zebra stripes
    p.ell((18, 9, 21, 12), BLACK)                                         # head
    p.line([(19, 13), (18, 19)], BLACK, 2)                                # body
    p.line([(18, 19), (15, 24)], BLACK, 2); p.line([(18, 19), (22, 24)], BLACK, 2)  # legs
    p.line([(19, 14), (15, 17)], BLACK); p.line([(19, 14), (23, 17)], BLACK)        # arms


def speed_limit_50(p):
    round_sign(p)
    p.text('50', 10, 9, 3, BLACK)


def no_left_turn(p):
    round_sign(p)
    p.line([(22, 25), (22, 13), (14, 13)], BLACK, 3)                      # arrow up then left
    p.poly([(15, 8), (15, 18), (10, 13)], BLACK)
    p.line([(10, 7), (29, 26)], RED, 3)                                   # the slash


def no_u_turn(p):
    round_sign(p)
    p.line([(23, 25), (23, 13)], BLACK, 3); p.line([(15, 13), (15, 20)], BLACK, 3)
    p.d.arc((15, 8, 24, 17), 180, 360, fill=rgb(BLACK), width=3)          # the U
    p.poly([(11, 19), (19, 19), (15, 24)], BLACK)
    p.line([(10, 7), (29, 26)], RED, 3)


def school_crossing(p):
    warning(p)
    for (x, h) in ((15, 13), (22, 15)):                                    # two children, the second taller
        p.ell((x - 1, 28 - h - 3, x + 1, 28 - h - 1), BLACK)
        p.line([(x, 28 - h), (x, 28 - h + 6)], BLACK, 2)
        p.line([(x, 28 - h + 6), (x - 2, 27)], BLACK); p.line([(x, 28 - h + 6), (x + 2, 27)], BLACK)
    p.line([(16, 18), (21, 18)], BLACK)                                    # holding hands


def slippery_road(p):
    warning(p)
    p.rect((14, 13, 25, 17), BLACK); p.rect((16, 11, 23, 12), BLACK)      # car
    p.rect((14, 18, 15, 19), BLACK); p.rect((24, 18, 25, 19), BLACK)      # wheels
    for x0 in (13, 20):                                                     # skid marks
        for k in range(4): p.rect((x0 + (k % 2) * 2, 21 + k * 2, x0 + (k % 2) * 2 + 1, 21 + k * 2), BLACK)


def road_works(p):
    warning(p)
    p.ell((14, 11, 17, 14), BLACK)                                         # head
    p.line([(15, 15), (17, 21)], BLACK, 2)                                 # body
    p.line([(17, 21), (14, 27)], BLACK, 2); p.line([(17, 21), (19, 27)], BLACK, 2)
    p.line([(16, 17), (23, 20)], BLACK); p.line([(23, 17), (23, 26)], BLACK)  # arms and the shovel
    p.poly([(20, 27), (25, 22), (29, 27)], BLACK)                          # the pile


def traffic_lights(p):
    warning(p)
    p.rect((16, 10, 23, 28), BLACK)
    for (y, c) in ((11, RED), (17, YELLOW), (23, GREEN)):
        p.ell((17, y, 22, y + 4), c)


# The signs added later.

def arrow_up(p, x, y0, y1, c, w=3):
    """A straight arrow from y1 up to y0, centred on x, its head 7 wide."""
    p.rect((x - w // 2, y0 + 3, x - w // 2 + w - 1, y1), c)
    p.poly([(x - 3.5, y0 + 4), (x + 3.5, y0 + 4), (x, y0)], c)


def roundabout(p):
    p.ell((4, 1, 35, 32), BLUE)
    for k in range(3):  # three arrows chasing each other round the ring
        a0 = 90 + 120 * k
        p.d.arc((10, 7, 29, 26), a0, a0 + 80, fill=rgb(WHITE), width=3)
        a = math.radians(a0 + 80)
        tx, ty = 19.5 + 9.5 * math.cos(a), 16.5 + 9.5 * math.sin(a)
        n = math.radians(a0 + 80 + 90)
        p.poly([(tx + 3.5 * math.cos(a), ty + 3.5 * math.sin(a)), (tx - 3.5 * math.cos(a), ty - 3.5 * math.sin(a)),
                (tx + 4 * math.cos(n), ty + 4 * math.sin(n))], WHITE)


def one_way(p):
    p.rect((2, 6, 37, 27), WHITE)
    p.rect((4, 8, 35, 25), BLUE)
    p.rect((7, 14, 26, 19), WHITE)  # the arrow's shaft
    p.poly([(25, 10), (25, 23), (33, 16.5)], WHITE)


def no_parking(p):
    p.ell((4, 1, 35, 32), RED)
    p.ell((8, 5, 31, 28), BLUE)
    p.line([(10, 7), (29, 26)], RED, 4)


def bicycle_lane(p):
    p.ell((4, 1, 35, 32), BLUE)
    for cx in (12, 27):  # the wheels
        p.d.ellipse((cx - 5, 17, cx + 5, 27), outline=rgb(WHITE), width=2)
    p.line([(12, 22), (17, 22), (23, 14), (14, 14), (12, 22)], WHITE, 2)  # the frame
    p.line([(17, 22), (14, 14)], WHITE, 2)
    p.line([(23, 14), (27, 22)], WHITE, 2)  # the front fork
    p.line([(21, 11), (25, 11)], WHITE, 2); p.line([(12, 12), (16, 12)], WHITE, 2)  # handlebar and seat


def railroad_crossing(p):
    for (a, b) in (((4, 3), (35, 26)), ((35, 3), (4, 26))):  # the crossbuck: two crossed boards
        p.line([a, b], RED, 7)
    for (a, b) in (((4, 3), (35, 26)), ((35, 3), (4, 26))):
        p.line([a, b], WHITE, 3)
    p.ell((17, 12, 22, 17), BLACK)  # the bolt


def falling_rocks(p):
    warning(p)
    p.poly([(12, 14), (21, 27), (12, 27)], BLACK)  # the cliff
    for (x, y, r) in ((20, 13, 2), (25, 18, 2), (22, 23, 1), (27, 24, 2)):
        p.ell((x - r, y - r, x + r, y + r), BLACK)  # the falling rocks


def deer_crossing(p):
    warning(p)
    p.poly([(11, 21), (14, 17), (23, 16), (25, 14), (27, 13), (29, 15), (26, 18), (24, 21), (14, 22)], BLACK)  # body
    p.line([(13, 21), (10, 26)], BLACK, 2); p.line([(16, 21), (14, 27)], BLACK, 2)  # back legs
    p.line([(22, 20), (25, 26)], BLACK, 2); p.line([(24, 20), (28, 24)], BLACK, 2)  # front legs
    p.line([(26, 13), (24, 9)], BLACK); p.line([(27, 13), (30, 9)], BLACK)  # antlers
    p.line([(25, 11), (23, 10)], BLACK); p.line([(29, 11), (31, 11)], BLACK)


def narrow_road(p):
    warning(p)
    p.line([(13, 27), (16, 20), (16, 12)], BLACK, 2)
    p.line([(26, 27), (23, 20), (23, 12)], BLACK, 2)


def steep_hill(p):
    warning(p)
    p.poly([(9, 27), (30, 27), (30, 20)], BLACK)  # the slope
    p.text('1', 13, 16, 1, BLACK); p.text('0', 16, 16, 1, BLACK); p.text('%', 20, 16, 1, BLACK)


def two_way_traffic(p):
    warning(p)
    arrow_up(p, 16, 11, 27, BLACK)
    p.rect((22, 11, 24, 23), BLACK)  # the down arrow
    p.poly([(19.5, 23), (26.5, 23), (23, 27)], BLACK)


def no_overtaking(p):
    round_sign(p)
    for (x, c) in ((10, RED), (21, BLACK)):  # two cars, side by side from behind
        p.rect((x, 13, x + 8, 19), c); p.rect((x + 1, 10, x + 7, 12), c)
        p.rect((x + 2, 11, x + 6, 12), WHITE)  # the rear window
        p.rect((x, 20, x + 1, 21), c); p.rect((x + 7, 20, x + 8, 21), c)  # wheels


def dead_end(p):
    p.rect((4, 1, 35, 31), WHITE)
    p.rect((6, 3, 33, 29), BLUE)
    p.rect((17, 12, 22, 27), WHITE)  # the road
    p.rect((11, 7, 28, 11), RED)  # where it ends


DRAW = {'stop': stop, 'yield': yield_, 'no-entry': no_entry, 'parking': parking, 'pedestrian-crossing': pedestrian_crossing,
        'speed-limit-50': speed_limit_50, 'no-left-turn': no_left_turn, 'no-u-turn': no_u_turn,
        'school-crossing': school_crossing, 'slippery-road': slippery_road, 'road-works': road_works,
        'traffic-lights': traffic_lights, 'roundabout': roundabout, 'one-way': one_way, 'no-parking': no_parking,
        'bicycle-lane': bicycle_lane, 'railroad-crossing': railroad_crossing, 'falling-rocks': falling_rocks,
        'deer-crossing': deer_crossing, 'narrow-road': narrow_road, 'steep-hill': steep_hill,
        'two-way-traffic': two_way_traffic, 'no-overtaking': no_overtaking, 'dead-end': dead_end}

if __name__ == '__main__':
    out = sys.argv[1]
    os.makedirs(out, exist_ok=True)
    for sign in ORDER:
        p = Pic()
        DRAW[sign](p)
        p.im.save(os.path.join(out, f'sign-{sign}.png'))
        print(f'sign-{sign}: {NAMES[sign]}, {len(set(p.im.get_flattened_data()))} colours')

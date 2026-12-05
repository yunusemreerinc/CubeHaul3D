"""Draws the Traffic Signs theme's levels (LevelSources/traffic-signs), one pixel per cube.

Twelve well-known road signs, each on its post against the sky on a 40 x 40 board: stop, yield, no entry, parking,
pedestrian crossing, speed limit 50, no left turn, no U-turn, school crossing, slippery road, road works and traffic
lights, from the plainest to the busiest. Drawn from simple shapes and the small pixel fonts below only (no outside
artwork); the designs follow the common Vienna-convention shapes and colours, simplified to the grid.

Twelve more were added later (One Way, Dead End, No Parking, Narrow Road, Two-Way Traffic, Roundabout, Steep Hill,
Railroad Crossing, Bicycle Lane, No Overtaking, Falling Rocks and Deer Crossing), placed among the first ones by
difficulty, so that the theme is 24.

Seventy-three more were added last, the rest of the common road signs that read on this grid: warning triangles
(bends, junctions, the road, animals, trams, ice, wind, bridges, tunnels, aircraft, the quayside), priority signs,
prohibitions and limits (vehicles, weights and sizes, turns, overtaking, speed, horns, the ends of restrictions),
mandatory blue discs, stopping and disabled parking, and the blue service signs (hospital, first aid, fuel, repairs,
telephone, food, beds, camping, buses, trams, taxis, the motorway and tourist information). The left-hand twins of
the new ones (turn left, keep left, bend left, ...) and the lettered direction boards were left out. They were placed among the others by difficulty (NEW below).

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


# The signs added last: the rest of the common road signs that read at this size (no left/right twins, no lettered
# direction or place-name boards). Warning triangles, priority signs, prohibitions and limits, mandatory blue discs,
# stopping and parking, and the blue service signs (a white panel with a black symbol).
ORANGE, GREEN2 = '#f08c1e', '#1e7b45'
FONT.update({
    '2': ["###", "..#", "###", "#..", "###"], '3': ["###", "..#", "###", "..#", "###"],
    '4': ["#.#", "#.#", "###", "..#", "..#"], '8': ["###", "#.#", "###", "#.#", "###"],
    't': [".#.", "###", ".#.", ".#.", ".##"],
})


def slash(p, c=RED, w=3):
    p.line([(10, 7), (29, 26)], c, w)


def blue_disc(p):
    p.ell((4, 1, 35, 32), BLUE)


def blue_square(p, face=BLUE):
    p.rect((4, 1, 35, 31), WHITE)
    p.rect((6, 3, 33, 29), face)


def service(p):
    """A blue service sign: the symbol goes on the white panel, 10..29 x 5..24."""
    blue_square(p)
    p.rect((9, 5, 30, 25), WHITE)


def arrow(p, pts, c, w=3, head=4):
    """A polyline arrow; the head points along its last segment."""
    p.line(pts, c, w)
    (x0, y0), (x1, y1) = pts[-2], pts[-1]
    a = math.atan2(y1 - y0, x1 - x0); n = a + math.pi / 2
    tip = (x1 + head * math.cos(a), y1 + head * math.sin(a))
    p.poly([tip, (x1 + head * math.cos(n), y1 + head * math.sin(n)), (x1 - head * math.cos(n), y1 - head * math.sin(n))], c)


def car_side(p, x, y, c, w=17):
    """A car seen from the side, its body from (x, y) w wide."""
    p.rect((x, y + 3, x + w, y + 7), c); p.rect((x + 3, y, x + w - 4, y + 2), c)
    p.ell((x + 2, y + 6, x + 6, y + 10), c); p.ell((x + w - 6, y + 6, x + w - 2, y + 10), c)


def truck_side(p, x, y, c):
    p.rect((x, y, x + 12, y + 8), c)  # the box
    p.rect((x + 13, y + 3, x + 18, y + 8), c); p.rect((x + 13, y + 3, x + 16, y + 5), WHITE)  # the cab and its window
    for wx in (x + 2, x + 7, x + 14): p.ell((wx, y + 8, wx + 4, y + 12), c)


def person(p, x, y, c):
    """A walking person, head at (x, y), 19 tall."""
    p.ell((x - 2, y, x + 2, y + 4), c)
    p.line([(x, y + 5), (x - 1, y + 12)], c, 3)
    p.line([(x - 1, y + 12), (x - 5, y + 19)], c, 2); p.line([(x - 1, y + 12), (x + 3, y + 19)], c, 2)
    p.line([(x, y + 6), (x - 4, y + 11)], c, 2); p.line([(x, y + 6), (x + 4, y + 10)], c, 2)


def bicycle(p, x, y, c, r=4):
    """A bicycle (the Bicycle Lane's, scaled to wheels of radius r), its back wheel centred at (x, y)."""
    k = r / 5; w = 2 if r >= 4 else 1
    for cx in (x, x + 15 * k):
        p.d.ellipse((cx - r, y - r, cx + r, y + r), outline=rgb(c), width=w)
    pedal, head, top = (x + 5 * k, y), (x + 11 * k, y - 8 * k), (x + 2 * k, y - 8 * k)
    p.line([(x, y), pedal, head, top, (x, y)], c, w); p.line([pedal, top], c, w)
    p.line([head, (x + 15 * k, y)], c, w)
    p.line([(x + 9 * k, y - 11 * k), (x + 13 * k, y - 11 * k)], c, 2); p.line([(x, y - 10 * k), (x + 4 * k, y - 10 * k)], c, 2)


def diagonals(p, box, c, every=4, band=None):
    """Thin lines from upper right to lower left over the disc in box (or, with band, only near its centre line)."""
    x0, y0, x1, y1 = box; cx, cy, rx, ry = (x0 + x1) / 2, (y0 + y1) / 2, (x1 - x0) / 2, (y1 - y0) / 2
    for y in range(y0, y1 + 1):
        for x in range(x0, x1 + 1):
            if ((x - cx) / rx) ** 2 + ((y - cy) / ry) ** 2 > 1: continue
            if (x + y) % every > 1: continue
            if band is not None and abs((x + y) - (cx + cy)) > band: continue
            p.im.putpixel((x, y), rgb(c))


# warning triangles
def dangerous_bend(p):
    warning(p)
    arrow(p, [(17, 27), (17, 21), (23, 15)], BLACK)


def double_bend(p):
    warning(p)
    arrow(p, [(15, 27), (15, 24), (22, 19), (22, 17), (18, 14)], BLACK)


def speed_bump(p):
    warning(p)
    p.rect((10, 25, 29, 27), BLACK)
    p.d.pieslice((11, 19, 19, 31), 180, 360, fill=rgb(BLACK)); p.d.pieslice((20, 19, 28, 31), 180, 360, fill=rgb(BLACK))


def soft_verge(p):
    warning(p)
    p.rect((9, 25, 19, 27), BLACK)  # the road
    for (x, y) in ((22, 26), (25, 27), (27, 25)): p.rect((x, y, x + 1, y + 1), BLACK)  # the loose verge
    car_side(p, 11, 14, BLACK, 13); p.rect((15, 15, 19, 16), WHITE)  # the car, its front wheel near the edge


def loose_gravel(p):
    warning(p)
    car_side(p, 9, 17, BLACK, 13); p.rect((13, 18, 17, 19), WHITE)  # the car and its windows
    for (x, y) in ((24, 16), (26, 20), (24, 23), (28, 24), (22, 19)): p.rect((x, y, x + 1, y + 1), BLACK)


def crossroads(p):
    warning(p)
    p.rect((18, 11, 21, 27), BLACK); p.rect((11, 18, 28, 21), BLACK)


def side_road(p):
    warning(p)
    p.rect((16, 11, 20, 27), BLACK); p.rect((20, 18, 27, 20), BLACK)


def t_junction(p):
    warning(p)
    p.rect((11, 18, 28, 21), BLACK); p.rect((18, 21, 21, 27), BLACK)


def road_narrows_right(p):
    warning(p)
    p.line([(14, 27), (14, 12)], BLACK, 2)
    p.line([(25, 27), (21, 20), (21, 12)], BLACK, 2)


def cattle_crossing(p):
    warning(p)
    p.rect((11, 17, 24, 22), BLACK)  # the body
    p.ell((23, 14, 28, 19), BLACK)  # the head
    p.line([(24, 14), (23, 12)], BLACK); p.line([(27, 14), (28, 12)], BLACK)  # the horns
    for x in (12, 15, 20, 23): p.rect((x, 23, x + 1, 27), BLACK)  # legs
    p.line([(11, 18), (9, 23)], BLACK)  # the tail


def cycle_crossing(p):
    warning(p)
    bicycle(p, 14, 24, BLACK, 3)


def tram_crossing(p):
    warning(p)
    p.rect((14, 16, 25, 26), BLACK)
    p.rect((16, 18, 18, 20), WHITE); p.rect((21, 18, 23, 20), WHITE)  # windows
    p.line([(19, 16), (17, 12), (22, 12)], BLACK)  # the pantograph
    p.rect((13, 27, 26, 27), BLACK)  # the rail


def icy_road(p):
    warning(p)
    cx, cy = 19.5, 20
    for k in range(3):
        a = math.radians(90 + 60 * k)
        dx, dy = 7 * math.cos(a), 7 * math.sin(a)
        p.line([(cx - dx, cy - dy), (cx + dx, cy + dy)], BLACK, 2)
    p.ell((17, 18, 22, 22), BLACK)


def crosswind(p):
    warning(p)
    p.rect((11, 15, 12, 27), BLACK)  # the pole
    p.poly([(13, 17), (27, 20), (27, 23), (13, 25)], BLACK)  # the windsock, blown straight out


def opening_bridge(p):
    warning(p)
    p.poly([(9, 23), (18, 23), (16, 13), (14, 13)], BLACK)  # the two raised halves
    p.poly([(21, 23), (30, 23), (25, 13), (23, 13)], BLACK)
    for x in range(9, 30, 4): p.rect((x, 26, x + 1, 26), BLACK); p.rect((x + 2, 27, x + 3, 27), BLACK)  # water


def tunnel(p):
    warning(p)
    p.d.pieslice((9, 12, 30, 42), 180, 360, fill=rgb(BLACK))
    p.d.pieslice((14, 17, 25, 37), 180, 360, fill=rgb(WHITE))  # the mouth
    p.rect((9, 26, 30, 27), BLACK)


def low_flying_aircraft(p):
    warning(p)
    p.rect((18, 11, 21, 27), BLACK)  # the fuselage
    p.poly([(19.5, 15), (29, 21), (10, 21)], BLACK)  # the wings
    p.rect((15, 25, 24, 26), BLACK)  # the tail


def quayside(p):
    warning(p)
    p.rect((8, 20, 15, 27), BLACK)  # the quay
    car_side(p, 14, 11, BLACK, 13); p.rect((18, 12, 22, 13), WHITE)  # the car, driving off the edge
    for x in range(17, 30, 4): p.rect((x, 26, x + 1, 26), BLACK); p.rect((x + 2, 27, x + 3, 27), BLACK)  # water


def general_danger(p):
    warning(p)
    p.rect((18, 11, 21, 22), BLACK); p.rect((18, 24, 21, 27), BLACK)


def gated_crossing(p):
    warning(p)
    p.rect((10, 17, 29, 18), BLACK); p.rect((10, 22, 29, 23), BLACK)  # the rails of the gate
    for x in (11, 18, 26): p.rect((x, 15, x + 2, 27), BLACK)  # its posts


def crossing_countdown(p):
    p.rect((13, 0, 26, 30), RED)
    p.rect((14, 1, 25, 29), WHITE)
    for y0 in (3, 12, 21):  # three red bars, rising to the right
        p.poly([(14, y0 + 6), (25, y0), (25, y0 + 3), (14, y0 + 9)], RED)


# priority
def priority_road(p):
    p.poly([(19.5, 0), (38, 17), (19.5, 34), (1, 17)], WHITE)
    p.poly([(19.5, 5), (33, 17), (19.5, 29), (6, 17)], YELLOW)


def end_of_priority_road(p):
    priority_road(p)
    for k in (-3, 0, 3): p.line([(28 + k, 8 + k), (11 + k, 25 + k)], BLACK)


def give_way_to_oncoming(p):
    round_sign(p)
    arrow(p, [(23, 26), (23, 11)], RED)  # ours, up and red: give way
    arrow(p, [(15, 8), (15, 22)], BLACK)  # theirs, down


def priority_over_oncoming(p):
    blue_square(p)
    arrow(p, [(24, 26), (24, 10)], WHITE)  # ours, up and white: go first
    arrow(p, [(14, 8), (14, 21)], RED, 2, 3)


# prohibitions and limits
def no_vehicles(p):
    round_sign(p)


def no_motor_vehicles(p):
    round_sign(p)
    car_side(p, 11, 11, BLACK)


def no_trucks(p):
    round_sign(p)
    truck_side(p, 10, 10, BLACK)


def no_buses(p):
    round_sign(p)
    p.rect((9, 11, 30, 20), BLACK)
    for x in range(11, 28, 4): p.rect((x, 13, x + 2, 15), WHITE)  # the windows
    p.ell((11, 19, 15, 23), BLACK); p.ell((24, 19, 28, 23), BLACK)


def no_motorcycles(p):
    round_sign(p)
    for cx in (13, 26): p.d.ellipse((cx - 3, 17, cx + 3, 23), outline=rgb(BLACK), width=2)
    p.poly([(13, 20), (17, 15), (23, 15), (26, 20)], BLACK)  # the body
    p.line([(24, 15), (25, 11)], BLACK, 2); p.rect((16, 13, 21, 14), BLACK)  # the fork and the seat


def no_tractors(p):
    round_sign(p)
    p.ell((10, 14, 20, 24), BLACK); p.ell((13, 17, 17, 21), WHITE)  # the big wheel
    p.ell((24, 18, 29, 23), BLACK)  # the small one
    p.rect((14, 9, 18, 15), BLACK); p.rect((15, 10, 17, 12), WHITE)  # the cab
    p.rect((18, 14, 28, 18), BLACK); p.rect((25, 10, 26, 14), BLACK)  # the bonnet and exhaust


def no_bicycles(p):
    round_sign(p)
    bicycle(p, 13, 21, BLACK, 4)


def no_pedestrians(p):
    round_sign(p)
    person(p, 19, 7, BLACK)
    slash(p)


def no_handcarts(p):
    round_sign(p)
    p.rect((11, 12, 24, 19), BLACK)  # the box
    p.ell((14, 18, 20, 24), BLACK); p.ell((16, 20, 18, 22), WHITE)  # the wheel
    p.line([(24, 13), (29, 10)], BLACK, 2)  # the handles


def no_dangerous_goods(p):
    round_sign(p)
    truck_side(p, 10, 10, BLACK)
    p.rect((12, 12, 20, 16), ORANGE)  # the hazard plate


def height_limit(p):
    round_sign(p)
    p.poly([(15, 7), (24, 7), (19.5, 10)], BLACK); p.poly([(15, 26), (24, 26), (19.5, 23)], BLACK)
    p.text('4', 15, 11, 2, BLACK)


def width_limit(p):
    round_sign(p)
    p.poly([(10, 12), (10, 21), (13, 16.5)], BLACK); p.poly([(29, 12), (29, 21), (26, 16.5)], BLACK)
    p.text('2', 17, 12, 2, BLACK)


def length_limit(p):
    round_sign(p)
    p.text('10', 12, 8, 2, BLACK)
    arrow(p, [(19, 22), (12, 22)], BLACK, 2, 3); arrow(p, [(19, 22), (27, 22)], BLACK, 2, 3)


def weight_limit(p):
    round_sign(p)
    p.text('10', 11, 12, 2, BLACK); p.text('t', 26, 17, 1, BLACK)


def axle_weight_limit(p):
    round_sign(p)
    p.text('8t', 12, 8, 2, BLACK)
    p.rect((13, 22, 26, 23), BLACK)  # the axle
    p.ell((11, 20, 15, 25), BLACK); p.ell((24, 20, 28, 25), BLACK)


def no_right_turn(p):
    round_sign(p)
    p.line([(17, 25), (17, 13), (25, 13)], BLACK, 3)
    p.poly([(24, 8), (24, 18), (29, 13)], BLACK)
    slash(p)


def no_overtaking_trucks(p):
    round_sign(p)
    p.rect((9, 10, 18, 19), RED); p.rect((10, 20, 11, 21), RED); p.rect((16, 20, 17, 21), RED)  # the truck, from behind
    x = 21; c = BLACK  # the car beside it
    p.rect((x, 13, x + 8, 19), c); p.rect((x + 1, 10, x + 7, 12), c)
    p.rect((x + 2, 11, x + 6, 12), WHITE)
    p.rect((x, 20, x + 1, 21), c); p.rect((x + 7, 20, x + 8, 21), c)


def speed_limit_30(p):
    round_sign(p)
    p.text('30', 10, 9, 3, BLACK)


def minimum_speed(p):
    blue_disc(p)
    p.text('30', 10, 9, 3, WHITE)


def no_horns(p):
    round_sign(p)
    p.poly([(11, 14), (17, 14), (27, 9), (27, 24), (17, 19), (11, 19)], BLACK)  # the horn
    slash(p)


def end_of_restrictions(p):
    p.ell((4, 1, 35, 32), BLACK)
    p.ell((5, 2, 34, 31), WHITE)
    diagonals(p, (5, 2, 34, 31), BLACK, 4, 9)


def end_of_speed_limit(p):
    p.ell((4, 1, 35, 32), BLACK)
    p.ell((5, 2, 34, 31), WHITE)
    p.text('50', 10, 9, 3, POST)
    diagonals(p, (5, 2, 34, 31), BLACK, 4, 5)


def no_stopping(p):
    p.ell((4, 1, 35, 32), RED)
    p.ell((8, 5, 31, 28), BLUE)
    p.line([(10, 7), (29, 26)], RED, 4); p.line([(29, 7), (10, 26)], RED, 4)


# mandatory
def straight_ahead_only(p):
    blue_disc(p)
    arrow(p, [(19.5, 28), (19.5, 10)], WHITE, 4, 6)


def turn_right_only(p):
    blue_disc(p)
    arrow(p, [(15, 28), (15, 15), (24, 15)], WHITE, 4, 6)


def ahead_or_right(p):
    blue_disc(p)
    arrow(p, [(15, 28), (15, 10)], WHITE, 4, 5)
    arrow(p, [(15, 20), (25, 20)], WHITE, 3, 5)


def keep_right(p):
    blue_disc(p)
    arrow(p, [(12, 9), (24, 21)], WHITE, 4, 6)


def pass_either_side(p):
    blue_disc(p)
    p.line([(19.5, 7), (19.5, 15)], WHITE, 3)
    arrow(p, [(19.5, 15), (12, 22)], WHITE, 3, 5); arrow(p, [(19.5, 15), (27, 22)], WHITE, 3, 5)


def pedestrian_path(p):
    blue_disc(p)
    person(p, 19, 7, WHITE)


def bridleway(p):
    blue_disc(p)
    p.rect((11, 17, 24, 21), WHITE)  # the horse
    p.poly([(23, 17), (27, 12), (29, 14), (26, 19)], WHITE)  # its neck and head
    for x in (12, 15, 20, 23): p.rect((x, 22, x + 1, 27), WHITE)
    p.line([(11, 18), (9, 23)], WHITE)
    p.ell((15, 6, 19, 10), WHITE); p.line([(17, 11), (17, 17)], WHITE, 3)  # the rider
    p.line([(17, 12), (22, 15)], WHITE, 2)


def snow_chains(p):
    blue_disc(p)
    p.d.ellipse((10, 7, 29, 26), outline=rgb(WHITE), width=4)  # the tyre
    p.ell((16, 13, 23, 20), WHITE)  # the hub
    for k in range(6):  # the chains across it
        a = math.radians(30 + 60 * k)
        p.line([(19.5 + 6 * math.cos(a), 16.5 + 6 * math.sin(a)), (19.5 + 10 * math.cos(a), 16.5 + 10 * math.sin(a))], BLUE, 2)


# parking and service signs
def disabled_parking(p):
    blue_square(p)
    p.ell((17, 6, 21, 10), WHITE)  # the head
    p.rect((17, 11, 19, 19), WHITE); p.rect((19, 18, 25, 19), WHITE); p.rect((24, 19, 25, 24), WHITE)
    p.d.arc((9, 13, 23, 27), 90, 300, fill=rgb(WHITE), width=2)  # the wheel


def hospital(p):
    blue_square(p)
    p.rect((11, 7, 15, 25), WHITE); p.rect((24, 7, 28, 25), WHITE); p.rect((15, 14, 24, 17), WHITE)


def first_aid(p):
    service(p)
    p.rect((17, 7, 22, 23), RED); p.rect((11, 12, 28, 17), RED)


def filling_station(p):
    service(p)
    p.rect((12, 8, 21, 23), BLACK); p.rect((14, 10, 19, 13), WHITE)  # the pump and its window
    p.line([(22, 11), (25, 13), (25, 21), (27, 21), (27, 12)], BLACK, 2)  # the hose


def repair_shop(p):
    service(p)
    p.line([(13, 21), (24, 10)], BLACK, 3)  # the spanner
    p.ell((21, 6, 28, 13), BLACK); p.rect((24, 6, 26, 9), WHITE)  # its open jaw
    p.ell((11, 19, 16, 24), BLACK)


def telephone(p):
    service(p)
    p.d.arc((11, 7, 28, 24), 180, 360, fill=rgb(BLACK), width=4)  # the handset
    p.rect((10, 13, 15, 18), BLACK); p.rect((24, 13, 29, 18), BLACK)


def restaurant(p):
    service(p)
    p.rect((14, 7, 15, 23), BLACK); p.rect((12, 7, 12, 12), BLACK); p.rect((17, 7, 17, 12), BLACK)
    p.rect((12, 12, 17, 14), BLACK)  # the fork
    p.rect((23, 13, 24, 23), BLACK); p.poly([(23, 7), (26, 9), (26, 14), (23, 14)], BLACK)  # the knife


def cafeteria(p):
    service(p)
    p.rect((12, 12, 24, 21), BLACK)  # the cup
    p.d.arc((21, 13, 28, 20), 270, 90, fill=rgb(BLACK), width=2)  # its handle
    p.rect((10, 22, 28, 23), BLACK)  # the saucer
    p.line([(15, 7), (16, 10)], BLACK); p.line([(19, 7), (20, 10)], BLACK)  # the steam


def hotel(p):
    service(p)
    p.rect((11, 16, 28, 20), BLACK)  # the mattress
    p.rect((11, 11, 12, 23), BLACK); p.rect((27, 14, 28, 23), BLACK)  # the ends
    p.ell((13, 12, 17, 15), BLACK)  # the pillow (a sleeper's head)


def camping(p):
    service(p)
    p.poly([(19.5, 7), (29, 23), (10, 23)], BLACK)  # the tent
    p.poly([(19.5, 13), (23, 23), (16, 23)], WHITE)  # its door


def caravan_site(p):
    service(p)
    p.rect((10, 9, 26, 20), BLACK); p.rect((12, 11, 16, 14), WHITE)  # the caravan and its window
    p.ell((14, 18, 19, 23), BLACK); p.rect((26, 18, 29, 19), BLACK)  # the wheel and the towbar


def bus_stop(p):
    service(p)
    p.rect((11, 7, 28, 21), BLACK)  # the bus from the front
    p.rect((13, 9, 26, 14), WHITE)  # the windscreen
    p.rect((13, 22, 15, 24), BLACK); p.rect((24, 22, 26, 24), BLACK)  # wheels
    p.rect((13, 17, 14, 18), WHITE); p.rect((25, 17, 26, 18), WHITE)  # lights


def tram_stop(p):
    service(p)
    p.rect((12, 10, 27, 22), BLACK); p.rect((14, 12, 25, 16), WHITE)  # the tram from the front
    p.line([(19, 10), (16, 6), (23, 6)], BLACK)  # its pantograph
    p.rect((10, 24, 29, 24), BLACK)  # the rail


def taxi_stand(p):
    service(p)
    p.rect((17, 6, 22, 8), YELLOW)  # the roof light
    p.poly([(13, 10), (26, 10), (29, 16), (10, 16)], BLACK); p.poly([(14, 11), (25, 11), (27, 15), (12, 15)], WHITE)  # cabin
    p.rect((9, 16, 30, 21), BLACK); p.rect((10, 22, 13, 24), BLACK); p.rect((26, 22, 29, 24), BLACK)  # body, wheels
    p.rect((11, 17, 13, 18), YELLOW); p.rect((26, 17, 28, 18), YELLOW)


def motorway(p):
    blue_square(p, GREEN2)
    p.rect((8, 7, 31, 9), WHITE)  # the bridge
    p.rect((10, 10, 11, 12), WHITE); p.rect((28, 10, 29, 12), WHITE)
    p.poly([(15, 13), (18, 13), (14, 27), (8, 27)], WHITE)  # the two carriageways, wide apart
    p.poly([(21, 13), (24, 13), (31, 27), (25, 27)], WHITE)


def end_of_motorway(p):
    motorway(p)
    p.line([(7, 28), (32, 4)], RED, 3)


def information(p):
    service(p)
    p.rect((18, 7, 21, 10), BLACK); p.rect((18, 12, 21, 23), BLACK); p.rect((16, 12, 18, 13), BLACK); p.rect((16, 22, 23, 23), BLACK)


NEW = {'dangerous-bend': ('Dangerous Bend', dangerous_bend), 'double-bend': ('Double Bend', double_bend),
       'speed-bump': ('Speed Bump', speed_bump), 'soft-verge': ('Soft Verge', soft_verge),
       'loose-gravel': ('Loose Gravel', loose_gravel), 'crossroads': ('Crossroads', crossroads),
       'side-road': ('Side Road', side_road), 't-junction': ('T-Junction', t_junction),
       'road-narrows-right': ('Road Narrows Right', road_narrows_right), 'cattle-crossing': ('Cattle Crossing', cattle_crossing),
       'cycle-crossing': ('Cycle Crossing', cycle_crossing), 'tram-crossing': ('Tram Crossing', tram_crossing),
       'icy-road': ('Icy Road', icy_road), 'crosswind': ('Crosswind', crosswind), 'opening-bridge': ('Opening Bridge', opening_bridge),
       'tunnel': ('Tunnel', tunnel), 'low-flying-aircraft': ('Low-Flying Aircraft', low_flying_aircraft),
       'quayside': ('Quayside', quayside), 'general-danger': ('General Danger', general_danger),
       'gated-crossing': ('Gated Crossing', gated_crossing), 'crossing-countdown': ('Crossing Countdown', crossing_countdown),
       'priority-road': ('Priority Road', priority_road), 'end-of-priority-road': ('End of Priority Road', end_of_priority_road),
       'give-way-to-oncoming': ('Give Way to Oncoming', give_way_to_oncoming),
       'priority-over-oncoming': ('Priority over Oncoming', priority_over_oncoming),
       'no-vehicles': ('No Vehicles', no_vehicles), 'no-motor-vehicles': ('No Motor Vehicles', no_motor_vehicles),
       'no-trucks': ('No Trucks', no_trucks), 'no-buses': ('No Buses', no_buses), 'no-motorcycles': ('No Motorcycles', no_motorcycles),
       'no-tractors': ('No Tractors', no_tractors), 'no-bicycles': ('No Cycling', no_bicycles),
       'no-pedestrians': ('No Pedestrian Access', no_pedestrians), 'no-handcarts': ('No Handcarts', no_handcarts),
       'no-dangerous-goods': ('No Dangerous Goods', no_dangerous_goods), 'height-limit': ('Height Limit', height_limit),
       'width-limit': ('Width Limit', width_limit), 'length-limit': ('Length Limit', length_limit),
       'weight-limit': ('Weight Limit', weight_limit), 'axle-weight-limit': ('Axle Weight Limit', axle_weight_limit),
       'no-right-turn': ('No Right Turn', no_right_turn), 'no-overtaking-trucks': ('No Overtaking for Trucks', no_overtaking_trucks),
       'speed-limit-30': ('Speed Limit 30', speed_limit_30), 'minimum-speed': ('Minimum Speed', minimum_speed),
       'no-horns': ('No Horns', no_horns), 'end-of-restrictions': ('End of Restrictions', end_of_restrictions),
       'end-of-speed-limit': ('End of Speed Limit', end_of_speed_limit), 'no-stopping': ('No Stopping', no_stopping),
       'straight-ahead-only': ('Straight Ahead Only', straight_ahead_only), 'turn-right-only': ('Turn Right Only', turn_right_only),
       'ahead-or-right': ('Ahead or Right', ahead_or_right), 'keep-right': ('Keep Right', keep_right),
       'pass-either-side': ('Pass Either Side', pass_either_side), 'pedestrian-path': ('Pedestrian Path', pedestrian_path),
       'bridleway': ('Bridleway', bridleway), 'snow-chains': ('Snow Chains', snow_chains),
       'disabled-parking': ('Disabled Parking', disabled_parking), 'hospital': ('Hospital Sign', hospital),
       'first-aid': ('First Aid', first_aid), 'filling-station': ('Filling Station', filling_station),
       'repair-shop': ('Repair Shop', repair_shop), 'telephone': ('Telephone Sign', telephone), 'restaurant': ('Restaurant', restaurant),
       'cafeteria': ('Cafeteria', cafeteria), 'hotel': ('Hotel Sign', hotel), 'camping': ('Campsite', camping),
       'caravan-site': ('Caravan Site', caravan_site), 'bus-stop': ('Bus Stop Sign', bus_stop), 'tram-stop': ('Tram Stop', tram_stop),
       'taxi-stand': ('Taxi Stand', taxi_stand), 'motorway': ('Motorway Start', motorway), 'end-of-motorway': ('End of Motorway', end_of_motorway),
       'information': ('Tourist Information', information)}


DRAW = {'stop': stop, 'yield': yield_, 'no-entry': no_entry, 'parking': parking, 'pedestrian-crossing': pedestrian_crossing,
        'speed-limit-50': speed_limit_50, 'no-left-turn': no_left_turn, 'no-u-turn': no_u_turn,
        'school-crossing': school_crossing, 'slippery-road': slippery_road, 'road-works': road_works,
        'traffic-lights': traffic_lights, 'roundabout': roundabout, 'one-way': one_way, 'no-parking': no_parking,
        'bicycle-lane': bicycle_lane, 'railroad-crossing': railroad_crossing, 'falling-rocks': falling_rocks,
        'deer-crossing': deer_crossing, 'narrow-road': narrow_road, 'steep-hill': steep_hill,
        'two-way-traffic': two_way_traffic, 'no-overtaking': no_overtaking, 'dead-end': dead_end}

for _k, (_n, _f) in NEW.items():
    ORDER.append(_k); NAMES[_k] = _n; DRAW[_k] = _f

if __name__ == '__main__':
    out = sys.argv[1]
    os.makedirs(out, exist_ok=True)
    for sign in ORDER:
        p = Pic()
        DRAW[sign](p)
        p.im.save(os.path.join(out, f'sign-{sign}.png'))
        print(f'sign-{sign}: {NAMES[sign]}, {len(set(p.im.get_flattened_data()))} colours')

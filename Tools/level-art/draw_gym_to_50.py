"""Draws the twenty-six pictures that bring the Gym theme to fifty levels (LevelSources/gym), one pixel per cube.

The machines and the free weights the first twenty-four left out, the lockers, the scale, the sauna, the timer on the wall
and what is carried in the bag. All of them are this project's own drawings (no outside artwork, no brand or logo; the
people are nobody in particular); the theme places them by measured difficulty.

    python3 Tools/level-art/draw_gym_to_50.py LevelSources/gym

Needs Pillow.
"""
from fifty import *

P = 'gym-'
NAMES = {P + k: v for k, v in {
    'rowing-machine': 'Rowing Machine', 'heavy-bag': 'Heavy Bag', 'speed-bag': 'Speed Bag', 'dumbbell-rack': 'Dumbbell Rack', 'deadlift': 'Deadlift',
    'stair-climber': 'Stair Climber', 'lat-pulldown': 'Lat Pulldown', 'hand-gripper': 'Hand Gripper', 'plyo-box': 'Jump onto the Box', 'balance-board': 'Balance Board',
    'gym-lockers': 'Gym Lockers', 'weigh-in': 'Weigh-In', 'sauna': 'Sauna', 'pulse-watch': 'Pulse Watch', 'tire-flip': 'Tire Flip', 'sled-push': 'Sled Push',
    'ankle-weights': 'Ankle Weights', 'workout-plan': 'Workout Plan', 'waist-tape': 'Measuring the Waist', 'training-gloves': 'Training Gloves',
    'weight-stack': 'Weight Stack Pin', 'interval-timer': 'Interval Timer', 'plank': 'Plank', 'sandbag-carry': 'Sandbag Carry', 'flexing': 'Flexing at the Mirror',
    'sweat-towel': 'Towel and Bottle'}.items()}


def mat(p, y, c=NAVY, d=BLUE):                                             # a rubber floor with flecks
    p.rect((0, y, 47, 47), c)
    for i in range(14): p.rect(((i * 17) % 46, y + 2 + (i * 7) % max(1, 46 - y), (i * 17) % 46 + 1, y + 2 + (i * 7) % max(1, 46 - y)), d)
def bell(p, x, y, w, c, bar=LGREY, h=5):                                   # a dumbbell, its middle at (x, y)
    p.rect((x - w, y - 1, x + w, y + 1), bar); [p.rrect((x + s * w - 2, y - h, x + s * w + 2, y + h), 1, c) for s in (-1, 1)]; [p.rect((x + s * (w + 3) - (s < 0), y - h + 2, x + s * (w + 3) + (s > 0), y + h - 2), c) for s in (-1, 1)]


def rowing_machine(p):
    mat(p, 38); p.rect((0, 6, 47, 8), ORG)
    p.line([(2, 38), (46, 34)], GREY, 3); p.rect((1, 36, 4, 42), INK); p.rect((42, 34, 45, 42), INK)
    p.circle(39, 28, 7, INK); p.circle(39, 28, 5, GREY); p.circle(39, 28, 2, RED); p.rect((38, 13, 44, 20), INK); p.rect((39, 14, 43, 18), LGRN); p.line([(41, 20), (41, 24)], INK, 2)
    p.rrect((8, 32, 18, 35), 1, RED); p.circle(13, 9, 5, SKIN); p.chord((7, 3, 18, 13), 180, 330, BRN); p.dot(16, 9, INK)   # she leans back
    p.poly([(9, 14), (16, 14), (17, 32), (9, 32)], TEAL); p.tube([(14, 18), (22, 22), (30, 23)], SKIN, 3); p.line([(30, 23), (38, 25)], WHT, 1); p.rect((29, 20, 31, 26), INK)
    p.tube([(13, 31), (25, 27), (33, 34)], NAVY, 5); p.rect((32, 32, 36, 36), WHT)


def heavy_bag(p):
    bricks(p, (0, 0, 47, 39), RUST, DBRN); mat(p, 40, DGREY, GREY); p.rect((0, 0, 47, 3), INK)
    for x in (19, 28): p.line([(23.5, 3), (x, 11)], LGREY, 1)
    p.rrect((15, 10, 32, 39), 4, RED); p.rect((15, 15, 32, 17), INK); p.rect((15, 32, 32, 34), INK); p.rect((18, 19, 19, 30), PINK); p.star(21, 22, WHT)
    for s, x in ((-1, 5), (1, 42)): p.tube([(x + s * 6, 33), (x, 26)], SKIN, 5); p.circle(x - s * 2, 24, 5, BLUE); p.rect((min(x, x + s * 3), 27, max(x, x + s * 3), 30), WHT)


def speed_bag(p):
    p.rect((0, 0, 47, 7), BRN); p.rect((0, 7, 47, 9), DBRN); p.rect((21, 8, 26, 12), GREY)
    p.poly([(20, 12), (27, 12), (36, 27), (31, 37), (16, 37), (11, 27)], RED); p.ell((11, 20, 36, 42), RED); p.line([(23, 13), (23, 41)], DRED, 2); p.line([(16, 24), (19, 19)], PINK, 2)
    for a, b in ((38, 300), (41, 300)): p.arc((a - 30, 14, a + 6, 44), 320, 40, WHT, 1)
    p.arc((6, 14, 26, 44), 140, 220, WHT, 1)
    p.tube([(47, 47), (41, 40)], SKIN, 7); p.circle(38, 37, 5, NAVY); p.tube([(0, 47), (6, 41)], SKIN, 7); p.circle(8, 39, 5, NAVY); p.sparks(((5, 15), (43, 16), (4, 26), (43, 26)), YEL)


def dumbbell_rack(p):
    p.rect((0, 0, 47, 47), SKY); mat(p, 42)
    for x in (4, 41): p.rect((x, 4, x + 2, 44), INK)
    for j, (y, c) in enumerate(((10, RED), (23, GOLD), (36, GRN))):
        p.rect((2, y + 5, 45, y + 6), GREY)
        for x in (14, 33): bell(p, x, y, 4, c, WHT, 4)


def deadlift(p):
    mat(p, 41); p.rect((0, 0, 47, 4), RED); p.rect((0, 5, 47, 5), WHT)
    p.rect((14, 27, 17, 42), SKIN); p.rect((30, 27, 33, 42), SKIN); p.rect((14, 26, 33, 31), INK); p.rect((13, 40, 18, 42), RED); p.rect((29, 40, 34, 42), RED)
    p.rrect((14, 15, 33, 27), 3, YEL); p.rect((14, 24, 33, 26), BRN); p.rect((22, 24, 25, 26), GOLD); head(p, 23, 11, 5, SKIN, BRN, 'beard')
    for s in (-1, 1): p.tube([(23.5 + s * 9, 18), (23.5 + s * 12, 26), (23.5 + s * 11, 31)], SKIN, 4)
    p.rect((0, 32, 47, 33), LGREY)
    for x in (2, 41): p.rrect((x, 24, x + 4, 42), 1, INK); p.rect((x + 1, 29, x + 3, 36), GREY)
    p.rect((7, 27, 8, 39), RED); p.rect((39, 27, 40, 39), RED)


def stair_climber(p):
    p.rect((0, 0, 47, 47), LPURP); mat(p, 43); p.poly([(4, 43), (4, 38), (12, 38), (12, 32), (20, 32), (20, 26), (28, 26), (28, 43)], INK)
    for i in range(3): p.rect((4 + i * 8, 38 - i * 6, 12 + i * 8, 39 - i * 6), YEL)
    p.rect((28, 24, 44, 43), GREY); p.rect((38, 6, 41, 25), GREY); p.rrect((34, 3, 45, 13), 1, INK); p.rect((36, 5, 43, 9), LGRN); p.spots(((36, 11), (39, 11), (42, 11)), RED, 2)
    p.line([(40, 17), (27, 17), (24, 30)], LGREY, 2)
    p.circle(17, 7, 4, SKIN); p.chord((12, 1, 22, 11), 180, 350, INK); p.ell((9, 4, 13, 12), INK); p.poly([(13, 11), (20, 11), (20, 22), (12, 22)], CORAL); p.tube([(18, 13), (23, 18), (28, 17)], SKIN, 2)
    p.tube([(16, 23), (24, 20), (24, 25)], TEAL, 4); p.tube([(14, 23), (12, 30)], TEAL, 4); p.rect((9, 29, 14, 31), WHT); p.rect((22, 24, 28, 25), WHT)


def lat_pulldown(p):
    mat(p, 42); p.rect((2, 2, 5, 43), INK); p.rect((42, 2, 45, 43), INK); p.rect((2, 2, 45, 5), INK); p.circle(23, 6, 3, GREY)
    p.line([(23, 6), (23, 15)], WHT, 1); p.tube([(8, 20), (14, 16), (33, 16), (39, 20)], LGREY, 3)
    p.rrect((15, 33, 32, 37), 1, RED); p.rect((21, 37, 26, 43), INK); p.rrect((16, 24, 31, 34), 2, BLUE); head(p, 23, 20, 4, TAN, INK, 'back'); p.rect((21, 23, 25, 25), TAN)
    for s in (-1, 1): p.tube([(23.5 + s * 7, 26), (23.5 + s * 13, 25), (23.5 + s * 12, 18)], TAN, 3); p.rect((23 + s * 5 - 2, 37, 23 + s * 5 + 3, 43), NAVY)
    for y in range(26, 42, 3): p.rect((6, y, 11, y + 1), GREY); p.rect((36, y, 41, y + 1), GREY)


def hand_gripper(p):
    p.poly([(0, 0), (47, 0), (47, 12), (0, 24)], YEL)
    for k in range(3): p.ell((16, 1 + k * 3, 31, 9 + k * 3), GREY); p.ell((18, 3 + k * 3, 29, 7 + k * 3), YEL if k < 2 else LGREY)   # the spring
    p.line([(17, 9), (11, 24)], GREY, 3); p.line([(30, 9), (36, 24)], GREY, 3); p.tube([(10, 23), (7, 42)], RED, 7); p.tube([(37, 23), (40, 42)], RED, 7); p.line([(9, 25), (6, 41)], PINK, 1)
    p.rrect((12, 27, 47, 47), 4, SKIN)
    for y in (27, 32, 37, 42): p.rrect((9, y, 25, y + 4), 2, SKIN); p.rect((10, y + 4, 28, y + 4), TAN); p.rect((9, y + 1, 10, y + 2), CREAM)
    p.tube([(47, 30), (38, 26), (34, 34)], SKIN, 6)


def plyo_box(p):
    mat(p, 40); p.rect((0, 0, 47, 3), TEAL)
    p.poly([(18, 26), (42, 26), (45, 43), (15, 43)], GOLD); p.rect((17, 24, 43, 27), BRN); p.txt(22, 31, '60', DBRN, 2); p.rect((20, 30, 20, 40), BRN); p.rect((40, 30, 40, 40), BRN)
    person(p, 30, 7, 3, SKIN, ORG, RED, NAVY, 'pony', hands=((-3, 0), (3, 0)), shoes=WHT)
    p.tube([(4, 38), (8, 20), (18, 9)], WHT, 1); p.poly([(17, 6), (22, 8), (17, 12)], WHT); p.sparks(((6, 10), (43, 15), (12, 30)), YEL)


def balance_board(p):
    mat(p, 42, TEAL, DGRN); p.circle(23, 37, 5, RED); p.circle(23, 37, 2, WHT); p.line([(4, 34), (43, 29)], GOLD, 3); p.line([(4, 36), (43, 31)], BRN, 1)
    p.tube([(21, 20), (16, 25), (14, 31)], NAVY, 4); p.tube([(26, 20), (32, 24), (34, 28)], NAVY, 4); p.rect((11, 30, 17, 32), WHT); p.rect((32, 27, 38, 29), WHT)
    p.rrect((18, 11, 29, 22), 2, YEL); head(p, 23, 6, 4, BRN, INK, 'curly'); p.tube([(19, 14), (11, 13), (4, 9)], BRN, 3); p.tube([(28, 14), (36, 12), (43, 15)], BRN, 3)
    for x in (2, 43): p.arc((x - 4, 22, x + 4, 32), 90 if x < 9 else 270, 270 if x < 9 else 90, WHT, 1)


def gym_lockers(p):
    mat(p, 42, GREY, LGREY)
    for i, x in enumerate((0, 12, 24, 36)):
        c = (BLUE, BLUE, NAVY, BLUE)[i]; p.rect((x, 2, x + 11, 41), c); p.rect((x + 11, 2, x + 11, 41), LBLUE)
        if i != 2: [p.rect((x + 3, y, x + 7, y), LBLUE) for y in (6, 8, 10)]; p.rect((x + 8, 21, x + 9, 24), GOLD); p.txt(x + 4, 13, str(7 + i) if i < 3 else '9', WHT)
    p.rect((25, 2, 34, 12), NAVY); p.rect((24, 12, 35, 13), LBLUE); p.poly([(27, 14), (32, 14), (34, 30), (26, 30)], RED); p.rect((29, 13, 30, 15), LGREY); p.rect((25, 36, 29, 39), WHT); p.rect((30, 36, 34, 39), WHT); p.rect((26, 7, 33, 11), YEL)
    p.rect((1, 38, 21, 40), GOLD); p.rect((3, 40, 5, 45), BRN); p.rect((17, 40, 19, 45), BRN)


def weigh_in(p):
    tiles(p, (0, 0, 47, 47), 12, MINT, WHT); p.rrect((3, 2, 44, 42), 4, INK); p.rrect((5, 4, 42, 40), 3, TEAL)
    p.rrect((13, 6, 34, 15), 1, WHT); p.txt(16, 8, '68', RED); p.rect((25, 12, 25, 12), RED); p.txt(27, 8, '5', RED)
    for x, s in ((9, 1), (28, -1)):                                        # two bare feet, seen from above
        p.rrect((x, 21, x + 10, 40), 4, SKIN); p.rect((x + 1, 36, x + 9, 47), PURP); p.rect((x + 1, 36, x + 9, 37), LPURP)
        for k in range(5): h = k if s < 0 else 4 - k; p.rrect((x + k * 2, 18 + (4 - h) // 2, x + k * 2 + 1, 24), 0, SKIN); p.dot(x + k * 2, 18 + (4 - h) // 2, WHT)
        p.rect((x + (9 if s < 0 else 1), 26, x + (9 if s < 0 else 1), 31), TAN)


def sauna(p):
    for y in range(0, 48, 6): p.rect((0, y, 47, y + 4), GOLD); p.rect((0, y + 5, 47, y + 5), BRN)
    p.rect((0, 30, 34, 33), BRN); p.rect((2, 34, 4, 47), BRN); p.rect((28, 34, 30, 47), BRN)
    head(p, 14, 12, 5, SKIN, WHT, 'scarf'); p.rrect((7, 18, 21, 30), 3, SKIN); p.rect((6, 27, 22, 36), WHT); p.rect((8, 36, 12, 45), SKIN); p.rect((16, 36, 20, 45), SKIN); p.tube([(8, 20), (4, 27)], SKIN, 3); p.tube([(20, 20), (25, 28)], SKIN, 3)
    p.rect((35, 29, 46, 45), INK); p.rect((37, 36, 44, 41), ORG); p.rect((38, 38, 43, 41), YEL); [p.circle(x, y, 2, GREY) for x, y in ((37, 27), (41, 26), (45, 28))]
    steam(p, (36, 41, 45), 23, 18, WHT); p.rrect((28, 4, 34, 15), 1, WHT); p.rect((30, 7, 31, 13), RED)


def pulse_watch(p):
    p.poly([(0, 15), (47, 7), (47, 41), (0, 34)], SKIN); p.rect((15, 0, 32, 47), INK); p.rect((18, 0, 19, 47), RED); p.rect((28, 0, 29, 47), RED)
    p.rrect((9, 9, 38, 38), 5, DGREY); p.rrect((11, 11, 36, 36), 3, NAVY); p.heart(13, 14, RED); p.txt(22, 14, '142', WHT); p.rect((39, 19, 41, 26), GREY)
    p.line([(12, 29), (17, 29), (19, 23), (22, 34), (25, 26), (27, 29), (35, 29)], LGRN, 1); p.rect((13, 34, 30, 34), ORG)


def tire_flip(p):
    p.rect((0, 30, 47, 47), LGRN); p.rect((0, 30, 47, 31), GRN); cloud(p, 37, 11, WHT); sun(p, 8, 6, 4, YEL)
    p.circle(33, 27, 14, INK); p.circle(33, 27, 8, GREY); p.circle(33, 27, 5, SKY)
    for a in range(0, 360, 24): x, y = at(33, 27, a, 13); p.rect((round(x) - 1, round(y) - 1, round(x), round(y)), DGREY)
    p.circle(12, 15, 4, SKIN); p.chord((7, 9, 16, 19), 180, 350, BRN); p.poly([(5, 21), (13, 19), (17, 29), (7, 32)], RED); p.tube([(13, 22), (20, 26), (24, 35)], SKIN, 3); p.tube([(8, 31), (14, 35), (10, 42)], NAVY, 5); p.tube([(8, 31), (4, 37), (3, 42)], NAVY, 4); p.rect((8, 42, 15, 44), WHT); p.rect((1, 42, 6, 44), WHT); p.dot(14, 15, INK)


def sled_push(p):
    mat(p, 36, GRN, LGRN); p.rect((0, 41, 47, 41), WHT)
    p.rect((26, 37, 45, 39), INK); p.rect((29, 13, 30, 37), LGREY); p.rect((42, 13, 43, 37), LGREY); p.rect((27, 35, 47, 37), GREY)
    for i, c in enumerate((RED, YEL, RED)): p.rect((32, 31 - i * 4, 41, 34 - i * 4), c); p.rect((36, 31 - i * 4, 37, 34 - i * 4), INK)
    p.circle(19, 14, 4, TAN); p.chord((14, 8, 23, 18), 170, 350, INK); p.poly([(12, 18), (19, 17), (15, 30), (6, 28)], WHT); p.rect((9, 23, 13, 24), BLUE); p.tube([(17, 20), (23, 22), (29, 19)], TAN, 3); p.tube([(9, 28), (17, 31), (13, 37)], NAVY, 5); p.tube([(8, 28), (4, 36)], NAVY, 5); p.rect((11, 37, 17, 39), RED); p.rect((0, 37, 5, 39), RED); p.dot(21, 14, INK)
    p.line([(1, 12), (8, 12)], WHT, 1); p.line([(0, 18), (5, 18)], WHT, 1); p.line([(2, 6), (11, 6)], WHT, 1)


def ankle_weights(p):
    mat(p, 41); p.rect((0, 39, 47, 41), WHT)
    for x, c in ((5, SKIN), (27, SKIN)):
        p.rect((x + 2, 0, x + 12, 34), c); p.poly([(x + 1, 32), (x + 13, 32), (x + 16, 41), (x - 2, 41)], RED); p.rect((x - 2, 41, x + 16, 43), WHT); p.rect((x + 4, 34, x + 10, 35), WHT); p.rect((x + 4, 37, x + 10, 38), WHT); p.rect((x + 2, 28, x + 12, 32), WHT)
        p.rrect((x - 1, 13, x + 15, 26), 3, PURP); p.rect((x - 1, 18, x + 15, 20), INK); p.rect((x + 5, 16, x + 9, 22), GREY); p.rect((x + 1, 15, x + 1, 24), LPURP); p.rect((x + 13, 15, x + 13, 24), LPURP)
    p.rect((0, 4, 3, 30), ORG); p.rect((44, 4, 47, 30), ORG)


def workout_plan(p):
    p.rect((0, 0, 47, 47), TEAL); p.rrect((6, 4, 41, 45), 2, BRN); p.rect((9, 8, 38, 42), WHT); p.rrect((17, 2, 30, 9), 1, GREY); p.rect((21, 4, 26, 5), INK)
    for i, (d, n) in enumerate((('M', 7), ('T', 4), ('W', 6), ('T', 3), ('F', 5))):
        y = 11 + i * 6; p.txt(11, y, d, RED); [p.rect((17 + k * 2, y + 1, 17 + k * 2, y + 3), BLUE) for k in range(n)]; p.line([(32, y + 2), (33, y + 4), (36, y)], GRN, 1) if i < 3 else p.rect((32, y, 36, y + 4), LGREY)
    p.line([(47, 30), (38, 40)], YEL, 3); p.rect((36, 40, 37, 41), INK)


def waist_tape(p):
    p.poly([(11, 0), (36, 0), (33, 20), (39, 47), (8, 47), (14, 20)], SKIN); p.rect((11, 0, 36, 8), PINK); p.poly([(11, 32), (36, 32), (39, 47), (8, 47)], PURP); p.rect((11, 31, 36, 33), LPURP); p.rect((23, 26, 24, 28), TAN)
    p.poly([(13, 18), (34, 18), (34, 24), (13, 24)], YEL); [p.rect((x, 18, x, 20 + (x % 6 == 2) * 2), INK) for x in range(14, 34, 3)]
    p.poly([(24, 18), (30, 18), (27, 38), (21, 38)], YEL); [p.rect((22, y, 24, y), INK) for y in range(26, 38, 3)]
    arm(p, 9, 21, 'l', SKIN, TEAL, 5, l=6); arm(p, 37, 22, 'r', SKIN, TEAL, 5, l=6)


def training_gloves(p):
    for x, s in ((3, 1), (26, -1)):
        p.rrect((x, 13, x + 18, 36), 4, INK); p.rect((x + 1, 36, x + 17, 43), RED); p.rect((x + 3, 38, x + 15, 39), WHT)
        for k in range(4): p.rect((x + 1 + k * 5, 8, x + 3 + k * 5, 15), INK); p.rect((x + 1 + k * 5, 3 + (k in (0, 3)) * 2, x + 3 + k * 5, 8), SKIN)
        p.rect((x + 4, 18, x + 14, 27), GREY); [p.rect((x + 4, y, x + 14, y), INK) for y in (20, 23)]; t = x + (19 if s > 0 else -1); p.tube([(t - s * 3, 30), (t, 22)], INK, 4); p.circle(t, 19, 1, SKIN)
    p.rect((0, 45, 47, 47), ORG)


def weight_stack(p):
    p.rect((0, 0, 47, 47), LBLUE); p.rect((5, 0, 7, 47), GREY); p.rect((40, 0, 42, 47), GREY); p.rect((22, 0, 25, 8), LGREY); p.rect((19, 5, 28, 8), GREY)
    for i in range(7):
        y = 9 + i * 5; p.rect((9, y, 38, y + 3), INK if i > 3 else DGREY); p.rect((9, y + 4, 38, y + 4), WHT); p.rect((11, y + 1, 13, y + 2), YEL); p.circle(24, y + 1, 1, WHT)
    p.rect((24, 24, 40, 26), YEL); p.rrect((37, 20, 47, 30), 3, RED); p.rect((39, 22, 41, 23), PINK); p.rect((0, 44, 47, 47), NAVY)
    p.poly([(1, 20), (5, 25), (1, 30)], GRN)


def interval_timer(p):
    bricks(p, (0, 0, 47, 47), TEAL, DGRN); p.rrect((3, 7, 44, 33), 2, INK); p.rect((5, 9, 42, 31), NAVY)
    p.txt(9, 12, '00', RED, 2); p.rect((24, 14, 25, 15), RED); p.rect((24, 18, 25, 19), RED); p.txt(28, 12, '20', RED, 2); p.txt(8, 25, 'WORK', LGRN); p.txt(28, 25, '4/8', YEL)
    for x in (12, 34): p.rect((x, 0, x + 1, 7), GREY)
    p.rect((0, 41, 47, 47), ORG); bell(p, 23, 40, 7, INK, LGREY, 5)


def plank(p):
    p.rect((0, 0, 47, 47), SKY); window(p, (26, 3, 43, 17), WHT, LGRN); p.rect((0, 34, 47, 47), GOLD); p.rect((1, 36, 46, 41), PURP); p.rect((1, 41, 46, 42), DPURP)
    p.tube([(13, 24), (28, 27), (42, 33)], NAVY, 6); p.poly([(10, 20), (26, 23), (25, 31), (11, 29)], CORAL); p.circle(7, 20, 5, SKIN); p.chord((1, 14, 12, 25), 190, 360, BRN); p.ell((9, 12, 15, 17), BRN); p.dot(4, 21, INK)
    p.tube([(13, 27), (12, 35), (3, 36)], SKIN, 4); p.rect((41, 31, 44, 36), WHT); drop(p, 5, 29, 1, WHT)
    p.rrect((3, 2, 17, 10), 1, INK); p.txt(5, 4, '60', RED); p.rect((13, 5, 15, 6), RED)


def sandbag_carry(p):
    mat(p, 41); p.rect((0, 9, 47, 11), ORG)
    p.rect((16, 30, 21, 42), NAVY); p.rect((26, 30, 31, 42), NAVY); p.rect((14, 41, 21, 43), YEL); p.rect((26, 41, 33, 43), YEL); p.rrect((15, 19, 32, 32), 3, WHT)
    p.rrect((7, 20, 40, 32), 5, GRN); p.rect((7, 23, 40, 24), DGRN); p.rect((12, 20, 14, 32), INK); p.rect((33, 20, 35, 32), INK); p.txt(18, 26, '30', CREAM); p.rect((26, 26, 27, 27), CREAM)
    head(p, 23, 12, 6, TAN, INK, 'short'); p.tube([(15, 22), (11, 30), (20, 33)], TAN, 4); p.tube([(32, 22), (37, 30), (28, 33)], TAN, 4); drop(p, 35, 8, 1, WHT); drop(p, 12, 7, 1, WHT)


def flexing(p):
    p.rect((0, 42, 47, 47), BRN); p.rrect((3, 2, 44, 42), 2, GOLD); p.rect((6, 5, 41, 41), LBLUE); p.line([(8, 15), (16, 7)], WHT, 2)
    p.rrect((15, 21, 32, 41), 4, RED); p.rect((20, 18, 27, 24), SKIN); p.rect((16, 21, 19, 30), SKIN); p.rect((28, 21, 31, 30), SKIN); head(p, 23, 13, 6, SKIN, ORG, 'short')
    for s in (-1, 1): p.tube([(23.5 + s * 9, 24), (23.5 + s * 15, 24)], SKIN, 6); p.tube([(23.5 + s * 15, 23), (23.5 + s * 13, 13)], SKIN, 4); p.circle(round(23.5 + s * 12), 21, 3, SKIN); p.rect((round(23.5 + s * 12) - 1, 11, round(23.5 + s * 12) + 2, 14), SKIN); p.line([(23.5 + s * 11, 22), (23.5 + s * 13, 22)], TAN, 1)


def sweat_towel(p):
    p.rect((0, 30, 47, 47), INK); p.rect((0, 30, 47, 33), RED); p.rect((4, 34, 6, 47), GREY); p.rect((41, 34, 43, 47), GREY)   # over a bench
    p.poly([(4, 21), (24, 20), (25, 42), (3, 43)], WHT); p.rect((4, 35, 24, 37), BLUE); p.rect((4, 39, 24, 39), BLUE); p.line([(10, 24), (11, 33)], LGREY, 1); p.line([(17, 23), (17, 33)], LGREY, 1)
    p.rrect((29, 13, 40, 31), 2, LBLUE); p.rect((30, 18, 39, 30), BLUE); p.rect((30, 21, 33, 27), WHT); p.rect((31, 8, 38, 13), ORG); p.rect((33, 4, 36, 8), ORG); p.rect((34, 2, 35, 4), WHT)
    p.sparks(((6, 7), (16, 11), (24, 5), (44, 20)), WHT)


BACK = {'rowing-machine': LPURP, 'heavy-bag': RUST, 'speed-bag': TEAL, 'dumbbell-rack': SKY, 'deadlift': SKY, 'stair-climber': LPURP, 'lat-pulldown': SKY,
        'hand-gripper': SKY, 'plyo-box': SKY, 'balance-board': SKY, 'gym-lockers': SKY, 'weigh-in': MINT, 'sauna': GOLD, 'pulse-watch': LGRN, 'tire-flip': SKY,
        'sled-push': SKY, 'ankle-weights': SKY, 'workout-plan': TEAL, 'waist-tape': MINT, 'training-gloves': YEL, 'weight-stack': LBLUE, 'interval-timer': TEAL,
        'plank': SKY, 'sandbag-carry': LPURP, 'flexing': TEAL, 'sweat-towel': TEAL}

if __name__ == '__main__': run(NAMES, BACK, globals(), 'gym', P)

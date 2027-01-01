"""Draws the twenty-six pictures that bring the Chores theme to fifty levels (LevelSources/chores), one pixel per cube.

The rest of the week's work at home: the vacuum under the sofa, the mop, the windows, the cobweb in the corner, the ironing,
the beds, the compost, the kettle full of lime, the light bulb, the gutters and the lawn. All of them are this project's own
drawings (no icon set, no outside artwork, no brand); people are nobody in particular. Each picture is kept to what the work
looks like rather than a tool by itself; the theme places them by measured difficulty.

    python3 Tools/level-art/draw_chores_to_50.py LevelSources/chores

Needs Pillow.
"""
from fifty import *

P = 'cho-'
NAMES = {P + k: v for k, v in {
    'vacuuming': 'Vacuuming the Rug', 'mopping': 'Mopping the Floor', 'window-cleaning': 'Cleaning the Windows', 'cobweb': 'Cobweb in the Corner', 'ironing': 'Ironing a Shirt', 'making-bed': 'Making the Bed Neatly', 'watering': 'Watering the Houseplants',
    'light-bulb': 'Changing a Light Bulb', 'dusting': 'Dusting the Shelf', 'mowing': 'Mowing the Lawn', 'raking': 'Raking the Yard', 'compost': 'Filling the Compost', 'sorting-recycling': 'Sorting the Recycling', 'fridge-shelf': 'Wiping Out the Fridge',
    'scrubbing-bath': 'Scrubbing the Bathtub', 'polishing-mirror': 'Polishing the Mirror', 'sweeping-steps': 'Sweeping the Steps', 'loading-dishwasher': 'Loading the Dishwasher', 'beating-rug': 'Beating the Rug', 'litter-box': 'Cleaning the Litter Box', 'descaling': 'Descaling the Kettle',
    'hanging-picture': 'Hanging a Picture', 'painting-wall': 'Painting the Wall', 'pairing-socks': 'Pairing the Socks', 'washing-machine': 'Starting the Washing', 'chore-chart': 'Chore Chart'}.items()}


def vacuuming(p):
    p.rect((0, 0, 47, 27), SKY); p.rect((0, 28, 47, 47), TAN); p.rrect((-4, 12, 18, 26), 3, TEAL); p.rect((-2, 22, 18, 28), DGRN); p.rect((14, 28, 16, 31), BRN); p.ell((6, 33, 47, 47), RED); p.ell((10, 35, 43, 45), CREAM); p.ell((15, 37, 38, 43), RED)
    p.line([(18, 41), (38, 12)], GREY, 2); p.rect((10, 39, 24, 43), INK); p.rrect((32, 24, 46, 37), 4, PURP); p.circle(36, 37, 3, INK); p.circle(44, 37, 3, INK); p.tube([(42, 25), (45, 14), (38, 11)], INK, 2); p.rect((37, 28, 42, 30), YEL); p.dots(((6, 40), (7, 43), (4, 37), (5, 44)), BRN)


def mopping(p):
    p.rect((0, 0, 47, 19), LGRN); p.rect((0, 18, 47, 20), WHT); tiles(p, (0, 21, 47, 47), 9, LBLUE, SKY); p.line([(38, 0), (22, 32)], ORG, 3); p.poly([(18, 30), (26, 32), (30, 43), (10, 43)], WHT); [p.line([(x + 3, 33), (x, 43)], GREY, 1) for x in (13, 18, 23)]; p.ell((27, 41, 36, 45), WHT)
    p.poly([(32, 24), (46, 24), (44, 40), (34, 40)], RED); p.rect((32, 23, 46, 26), DRED); p.ell((34, 21, 44, 25), BLUE); p.circle(36, 20, 2, WHT); p.circle(41, 20, 2, WHT); p.sparks(((6, 27), (12, 37), (7, 44)), WHT)


def window_cleaning(p):
    p.rect((0, 0, 47, 47), ORG); p.rect((4, 3, 43, 40), WHT); p.rect((7, 6, 22, 37), SKY); p.rect((25, 6, 40, 37), SKY); p.ell((7, 28, 40, 48), GRN); p.rect((7, 38, 40, 40), WHT); p.rect((23, 6, 24, 37), WHT); sun(p, 14, 12, 3, YEL)
    p.poly([(25, 6), (40, 6), (40, 21), (25, 15)], LGREY); p.line([(25, 16), (40, 22)], INK, 2); p.line([(33, 20), (30, 30)], RED, 2); arm(p, 30, 31, 'b', SKIN, TEAL, 5, WHT, 6); p.rect((2, 41, 45, 44), BRN); p.dots(((28, 9), (33, 12), (37, 9), (36, 15)), WHT); p.rect((4, 33, 12, 41), BLUE); p.rect((4, 33, 12, 34), NAVY)


def cobweb(p):
    p.rect((0, 0, 47, 47), LPURP); p.rect((0, 40, 47, 47), PURP)
    for a in (0, 22, 45, 68, 90): p.line([(0, 0), at(0, 0, a, 30)], WHT, 1)
    for r in (9, 16, 23): p.line([at(0, 0, a, r - (a % 45 != 0)) for a in (0, 22, 45, 68, 90)], WHT, 1)
    p.line([(26, 0), (26, 9)], WHT, 1); p.circle(26, 12, 3, INK); p.dots(((25, 12), (27, 12)), RED); [p.line([(26, 12), (26 + s * 6, 12 + d)], INK, 1) for s in (-1, 1) for d in (-3, 1, 5)]
    p.line([(21, 21), (44, 47)], BRN, 3); [p.line([(20, 20), at(20, 20, a, 10)], c, 3) for a, c in ((150, YEL), (185, ORG), (220, YEL), (255, ORG), (290, YEL), (115, ORG))]; p.circle(20, 20, 4, RED); p.rect((32, 24, 34, 25), SKY)


def ironing(p):
    p.rect((0, 0, 47, 47), CORAL); p.line([(12, 32), (34, 47)], GREY, 2); p.line([(34, 32), (12, 47)], GREY, 2); p.rrect((1, 27, 46, 33), 2, YEL); p.rect((3, 32, 44, 33), ORG); p.poly([(5, 27), (9, 19), (26, 19), (30, 27)], WHT); p.poly([(9, 19), (16, 19), (13, 23)], SKY); [p.dot(19, y, BLUE) for y in (21, 24)]
    p.poly([(24, 26), (30, 15), (42, 15), (44, 26)], BLUE); p.rect((24, 25, 44, 27), GREY); p.tube([(30, 15), (32, 10), (42, 10), (42, 15)], INK, 2); p.circle(36, 20, 2, RED); steam(p, (18, 24), 16, 8, WHT); p.tube([(43, 13), (46, 6), (44, -1)], INK, 1); p.rect((4, 2, 15, 14), TEAL); p.poly([(7, 2), (12, 2), (10, 6)], CREAM)


def making_bed(p):
    p.rect((0, 0, 47, 30), LGRN); p.rect((0, 31, 47, 47), BRN); p.rrect((2, 9, 45, 26), 3, DBRN); p.rect((4, 21, 43, 40), WHT); p.rrect((6, 16, 21, 24), 3, SKY); p.rrect((26, 16, 41, 24), 3, SKY); p.poly([(4, 31), (43, 25), (43, 43), (4, 43)], RED); p.poly([(4, 31), (43, 25), (43, 28), (4, 34)], PINK); [p.rect((x, y, x + 2, y + 2), YEL) for x, y in ((9, 37), (19, 36), (29, 34), (37, 32), (14, 41), (25, 40), (35, 38))]; p.rect((3, 43, 5, 47), DBRN); p.rect((42, 43, 44, 47), DBRN)
    p.tube([(48, 20), (41, 27)], ORG, 5); p.circle(39, 28, 2, SKIN); p.rect((18, 2, 29, 7), YEL)


def watering(p):
    p.rect((0, 0, 47, 47), LBLUE); window(p, (2, 2, 25, 33), WHT, SKY, None); p.rect((0, 38, 47, 41), BRN); p.rect((0, 42, 47, 47), ORG); plant(p, 9, 38, RED, GRN, 12); plant(p, 22, 38, YEL, DGRN, 10); p.circle(22, 24, 2, PINK); p.circle(17, 27, 2, PINK); p.rect((31, 31, 40, 38), PURP); p.rrect((32, 20, 39, 31), 3, GRN); p.dots(((34, 23), (37, 26), (34, 28)), WHT)
    p.poly([(33, 5), (44, 5), (45, 16), (34, 16)], RED); p.line([(34, 13), (25, 9)], RED, 3); p.poly([(25, 5), (26, 12), (22, 11)], DRED); p.arc((38, 2, 48, 14), 270, 90, DRED, 2); [p.line([(x, y), (x - 1, y + 2)], BLUE, 1) for x, y in ((22, 13), (19, 15), (22, 18), (18, 20))]


def light_bulb(p):
    p.rect((0, 0, 47, 47), NAVY); p.rect((22, 0, 25, 6), GREY); p.poly([(17, 6), (30, 6), (36, 13), (11, 13)], TEAL); p.rect((20, 13, 27, 17), GREY); p.rect((20, 15, 27, 15), INK); p.circle(23, 24, 8, YEL); p.circle(21, 22, 2, WHT); p.rect((21, 16, 26, 18), YEL)
    [p.line([at(23, 24, a, 11), at(23, 24, a, 15)], ORG, 2) for a in (150, 180, 0, 30)]; arm(p, 24, 35, 'b', SKIN, RED, 7, WHT, 8); [p.rrect((17 + k * 4, 28, 20 + k * 4, 36), 1, SKIN) for k in range(4)]; p.poly([(3, 47), (7, 26), (9, 26), (6, 47)], BRN); p.rect((4, 33, 12, 34), BRN); p.rect((3, 40, 13, 41), BRN); p.poly([(12, 47), (9, 26), (11, 26), (15, 47)], BRN); p.ell((38, 38, 45, 46), LGREY); p.rect((40, 35, 43, 39), GREY)


def dusting(p):
    p.rect((0, 0, 47, 47), TEAL); p.rect((0, 21, 47, 24), BRN); p.rect((0, 44, 47, 47), BRN); [p.rect((2 + i * 4, 21 - h, 5 + i * 4, 20), c) for i, (h, c) in enumerate(((13, RED), (11, YEL), (14, NAVY), (12, WHT)))]; p.ell((21, 10, 31, 20), ORG); p.rect((24, 7, 28, 11), ORG); p.line([(25, 11), (25, 19)], YEL, 1)
    p.rrect((4, 30, 18, 43), 1, GOLD); p.rect((6, 32, 16, 41), SKY); p.circle(11, 36, 3, WHT); p.rrect((22, 33, 30, 43), 2, CREAM); p.line([(47, 33), (38, 22)], BRN, 2); [p.circle(round(x), round(y), 4, c) for x, y, c in ((38, 20, PINK), (34, 17, PURP), (39, 14, PINK), (34, 11, PINK), (39, 8, PURP))]; p.sparks(((31, 4), (45, 4), (22, 3)), WHT); p.dots(((30, 27), (34, 29), (28, 30), (37, 32)), LGREY)


def mowing(p):
    p.rect((0, 0, 47, 18), SKY); cloud(p, 11, 10, WHT); p.rect((0, 14, 47, 20), WHT); [p.rect((x, 12, x + 1, 21), LGREY) for x in range(2, 48, 6)]; p.stripes((0, 21, 47, 47), 8, GRN, LGRN); p.rect((28, 21, 47, 47), DGRN); [p.poly([(x, 44 - x % 7), (x + 2, 36 - x % 7), (x + 4, 44 - x % 7)], GRN) for x in range(28, 46, 5)]
    p.poly([(14, 30), (30, 30), (34, 39), (12, 39)], RED); p.rect((17, 26, 26, 30), INK); p.circle(15, 40, 4, INK); p.circle(15, 40, 1, WHT); p.circle(31, 40, 4, INK); p.circle(31, 40, 1, WHT); p.line([(14, 31), (3, 17)], GREY, 2); p.rect((1, 15, 7, 17), ORG); p.dots(((36, 29), (40, 26), (38, 32), (44, 28)), LGRN)


def raking(p):
    p.rect((0, 0, 47, 15), LBLUE); p.rect((0, 16, 47, 47), LGRN); tree(p, 9, 20, 18, ORG, BRN, YEL); p.chord((18, 26, 48, 56), 180, 360, ORG); [p.ell((x, y, x + 4, y + 3), c) for x, y, c in ((23, 34, RED), (30, 30, YEL), (37, 35, RED), (28, 38, GOLD), (41, 41, YEL), (34, 41, RED), (23, 41, YEL), (6, 30, RED), (3, 40, ORG), (12, 36, YEL), (40, 20, RED))]
    p.line([(46, 4), (23, 27)], BRN, 2); p.poly([(25, 23), (28, 27), (20, 32), (17, 28)], GREY); [p.line([(18 + k * 2, 29 + k), (13 + k * 2, 32 + k)], INK, 1) for k in (0, 1, 2, 3)]


def compost(p):
    p.rect((0, 0, 47, 47), LGRN); p.rect((0, 38, 47, 47), BRN); p.rect((6, 17, 35, 43), GRN); [p.rect((6, y, 35, y + 1), DGRN) for y in (22, 28, 34, 40)]; p.ell((5, 11, 36, 22), DBRN); p.poly([(5, 15), (2, 3), (28, 0), (30, 4)], DGRN)
    p.chord((10, 11, 20, 20), 0, 180, YEL); p.poly([(22, 12), (30, 10), (29, 15)], ORG); p.circle(21, 17, 2, RED); p.ell((13, 14, 18, 17), WHT); p.poly([(36, 6), (47, 2), (47, 12), (40, 14)], RED); p.poly([(33, 10), (37, 14), (28, 18)], ORG); p.dots(((31, 20), (26, 19)), LGRN); p.tube([(38, 40), (41, 37), (44, 40), (47, 38)], PINK, 2)


def sorting_recycling(p):
    p.rect((0, 0, 47, 47), CREAM); p.rect((0, 41, 47, 47), GREY)
    for x, c, d in ((1, BLUE, NAVY), (17, GRN, DGRN), (33, YEL, GOLD)): p.poly([(x, 20), (x + 13, 20), (x + 12, 43), (x + 1, 43)], c); p.rect((x, 18, x + 13, 21), d); p.circle(x + 6, 32, 4, WHT)
    p.rect((4, 31, 10, 33), BLUE); p.rect((21, 31, 25, 33), GRN); p.rect((37, 30, 41, 34), GOLD); p.poly([(3, 6), (11, 4), (13, 15), (5, 17)], WHT); p.line([(6, 8), (10, 7)], INK, 1); p.line([(6, 11), (11, 10)], INK, 1); bottle(p, 24, 17, 6, 14, DGRN, RED); p.rrect((36, 6, 43, 17), 1, RED); p.rect((36, 6, 43, 7), LGREY); p.rect((36, 16, 43, 17), LGREY)


def fridge_shelf(p):
    p.rect((0, 0, 47, 47), GREY); p.rect((3, 2, 44, 45), WHT); p.rect((6, 5, 41, 42), LBLUE); [p.rect((6, y, 41, y + 1), SKY) for y in (17, 30)]; p.rect((8, 8, 13, 16), WHT); p.rect((8, 8, 13, 10), BLUE); p.ell((16, 11, 22, 16), RED); p.ell((21, 11, 27, 16), GRN); p.poly([(31, 16), (40, 16), (40, 11)], YEL); bottle(p, 36, 29, 6, 10, ORG, RED); p.rrect((7, 34, 40, 42), 1, TEAL); p.rect((20, 36, 27, 37), WHT)
    arm(p, 21, 25, 'l', SKIN, PURP, 6, YEL, 8); p.rrect((18, 21, 30, 30), 1, PINK); p.line([(20, 24), (28, 24)], WHT, 1); p.sparks(((33, 21), (30, 9)), WHT)


def scrubbing_bath(p):
    tiles(p, (0, 0, 47, 28), 8, SKY, WHT); p.rect((0, 29, 47, 47), BLUE); p.rrect((3, 22, 44, 41), 5, WHT); p.rect((1, 21, 46, 24), LGREY); p.rect((7, 41, 11, 45), GOLD); p.rect((36, 41, 40, 45), GOLD); p.tube([(41, 21), (41, 12), (35, 12), (35, 15)], GREY, 2); [p.circle(x, y, r, WHT) for x, y, r in ((9, 19, 3), (15, 18, 4), (22, 19, 3), (28, 19, 3))]
    arm(p, 20, 12, 't', YEL, RED, 6, None, 6); p.rrect((13, 13, 28, 17), 1, ORG); p.rect((13, 17, 28, 19), BRN); p.ell((39, 3, 46, 10), YEL); p.poly([(37, 5), (40, 7), (37, 9)], ORG); p.dots(((43, 5),), INK)


def polishing_mirror(p):
    p.rect((0, 0, 47, 47), CORAL); p.ell((4, 1, 43, 46), GOLD); p.ell((7, 4, 40, 43), LBLUE); head(p, 21, 25, 9, SKIN, BRN, 'bun'); p.chord((9, 33, 33, 58), 180, 360, TEAL)
    for y in range(44, 48):
        for x in range(8, 40):
            if ((x - 23.5) / 19.5) ** 2 + ((y - 23.5) / 22.5) ** 2 > 1: p.dot(x, y, CORAL)
    p.line([(11, 14), (17, 8)], WHT, 2); p.line([(12, 19), (22, 9)], WHT, 1); arm(p, 35, 16, 'r', SKIN, TEAL, 6, WHT, 6); p.poly([(28, 10), (38, 8), (40, 18), (30, 20)], YEL); p.sparks(((5, 5), (43, 41), (5, 41)), WHT)


def sweeping_steps(p):
    p.rect((0, 0, 47, 47), SKY); bricks(p, (26, 0, 47, 24), RED, DRED); p.rect((32, 2, 43, 22), GRN); p.circle(41, 13, 1, YEL); [(p.rect((x, y, 47, y + 7), LGREY), p.rect((x, y, 47, y + 1), WHT)) for x, y in ((26, 22), (17, 30), (8, 38))]; p.rect((0, 46, 47, 47), GREY)
    person(p, 11, 10, 4, TAN, INK, PURP, NAVY, hands=((1.2, 2.4), (2.4, 1.6))); p.line([(17, 12), (21, 32)], BRN, 2); p.poly([(18, 30), (23, 29), (26, 37), (17, 37)], YEL); [p.ell((x, y, x + 3, y + 2), ORG) for x, y in ((28, 35), (32, 26), (4, 42), (37, 34))]; p.dots(((30, 33), (33, 35)), BRN)


def loading_dishwasher(p):
    p.rect((0, 0, 47, 47), YEL); p.rect((2, 2, 45, 31), LGREY); p.rect((5, 7, 42, 29), INK); p.rect((2, 2, 45, 5), GREY); p.circle(8, 4, 1, LGRN); p.rect((36, 3, 42, 4), RED); p.rect((7, 15, 40, 16), SKY); [p.ell((x, 9, x + 6, 15), c) for x, c in ((9, ORG), (18, TEAL), (27, ORG))]; p.rect((34, 10, 38, 15), TEAL)
    p.poly([(2, 30), (45, 30), (47, 44), (0, 44)], GREY); p.poly([(5, 31), (42, 31), (44, 41), (3, 41)], SKY); [p.ell((7 + k * 6, 20, 17 + k * 6, 36), WHT) for k in range(4)]; [p.ell((9 + k * 6, 23, 15 + k * 6, 33), LBLUE if k % 2 else PINK) for k in range(4)]; p.rect((36, 27, 41, 37), BLUE); p.line([(37, 20), (37, 28)], LGREY, 1); p.line([(40, 21), (40, 28)], LGREY, 1)


def beating_rug(p):
    p.rect((0, 0, 47, 47), LBLUE); p.ell((-10, 38, 57, 60), GRN); p.rect((0, 8, 47, 10), BRN); p.rect((2, 8, 4, 44), BRN); p.rect((8, 7, 29, 36), RED); p.rect((10, 12, 27, 33), YEL); p.rect((12, 14, 25, 31), BLUE); p.poly([(18, 15), (24, 22), (18, 30), (13, 22)], ORG); [p.rect((x, 37, x, 39), WHT) for x in range(8, 30, 2)]
    arm(p, 44, 30, 'r', SKIN, PURP, 5, None, 1); p.line([(44, 29), (37, 20)], BRN, 2); [ring(p, x, y, 3, BRN, 1) for x, y in ((34, 17), (37, 13), (31, 13))]; [p.circle(x, y, 2, LGREY) for x, y in ((33, 24), (35, 32), (33, 38), (41, 9 + 13))]; p.sparks(((32, 28), (40, 5), (34, 4)), WHT)


def litter_box(p):
    p.rect((0, 0, 47, 33), LPURP); p.rect((0, 34, 47, 47), TEAL); p.poly([(1, 29), (33, 29), (30, 43), (4, 43)], BLUE); p.ell((3, 25, 31, 33), CREAM); p.dots(((8, 28), (13, 30), (20, 28), (24, 31), (17, 27), (27, 29)), BRN); p.line([(25, 27), (38, 8)], RED, 3); p.poly([(18, 25), (26, 22), (29, 29), (20, 31)], RED); [p.line([(20 + k * 3, 25), (22 + k * 3, 30)], DRED, 1) for k in range(3)]
    p.ell((32, 26, 46, 44), ORG); p.circle(39, 21, 6, ORG); p.poly([(33, 18), (34, 11), (38, 16)], ORG); p.poly([(45, 18), (44, 11), (40, 16)], ORG); p.dots(((37, 20), (41, 20)), INK); p.rect((38, 23, 40, 24), PINK); p.ell((35, 32, 43, 43), WHT); p.tube([(45, 41), (47, 34)], ORG, 2); p.rect((4, 5, 17, 17), WHT); p.art(7, 8, ('#.#.#', '.....', '.###.', '#####', '.###.'), BRN)


def descaling(p):
    p.rect((0, 0, 47, 47), ORG); p.rect((0, 37, 47, 47), BRN); p.rrect((8, 12, 31, 41), 5, LGREY); p.rect((8, 12, 31, 16), INK); p.rect((16, 8, 23, 12), INK); p.poly([(8, 16), (1, 20), (8, 25)], LGREY); p.tube([(31, 17), (38, 18), (37, 33), (31, 34)], INK, 3); p.rrect((13, 19, 26, 36), 2, SKY); [p.rect((x, y, x + 1, y + 1), WHT) for x, y in ((14, 33), (17, 34), (21, 33), (24, 34), (16, 30), (22, 29), (19, 26))]; p.rect((8, 41, 31, 43), INK)
    p.poly([(36, 2), (45, 4), (43, 11), (34, 9)], YEL); p.circle(39, 6, 2, WHT); [drop(p, x, y, 1, YEL) for x, y in ((32, 12), (29, 7))]; p.chord((36, 34, 46, 46), 0, 180, YEL); p.rect((36, 39, 46, 40), WHT); [p.circle(x, y, 1, WHT) for x, y in ((5, 8), (9, 4), (4, 14))]


def hanging_picture(p):
    bands = p.stripes; bands((0, 0, 47, 47), 6, LBLUE, WHT); p.rect((0, 42, 47, 47), BRN); p.line([(23, 7), (11, 18)], INK, 1); p.line([(24, 7), (36, 18)], INK, 1); p.rect((8, 17, 39, 39), GOLD); p.rect((11, 20, 36, 36), SKY); p.circle(17, 25, 2, YEL); p.poly([(11, 36), (20, 27), (29, 36)], GRN); p.poly([(23, 36), (30, 29), (36, 35), (36, 36)], DGRN); p.circle(23, 6, 1, GREY)
    p.line([(45, 16), (32, 7)], BRN, 3); p.poly([(29, 1), (36, 6), (32, 12), (25, 8)], GREY); arm(p, 44, 15, 'r', SKIN, RED, 5, None, 1); p.sparks(((19, 3), (17, 9)), ORG); p.rect((2, 36, 6, 42), RED)


def painting_wall(p):
    p.rect((0, 0, 47, 47), CREAM); p.rect((0, 0, 21, 38), TEAL); p.rect((22, 0, 29, 29), TEAL); p.rect((30, 8, 36, 16), TEAL); p.rect((0, 39, 47, 47), LGREY); p.rrect((21, 11, 42, 20), 2, ORG); p.rect((21, 11, 42, 13), TEAL); p.tube([(42, 15), (46, 15), (46, 25), (34, 25), (34, 30)], GREY, 1); p.rect((32, 29, 36, 42), RED); p.poly([(5, 31), (19, 31), (18, 44), (6, 44)], GREY); p.ell((5, 28, 19, 34), TEAL); p.arc((5, 20, 19, 40), 180, 360, INK, 1)
    p.rect((11, 34, 12, 39), TEAL); [p.line([(x, 21), (x, 24)], TEAL, 1) for x in (24, 31, 38)]; p.dots(((24, 42), (27, 44), (39, 43), (3, 42)), TEAL); p.rect((41, 30, 47, 38), YEL)


def pairing_socks(p):
    p.rect((0, 0, 47, 47), PURP); p.rect((0, 24, 47, 47), LPURP)
    for x, y, c, d in ((2, 2, RED, WHT), (17, 2, RED, WHT), (33, 2, YEL, BLUE), (2, 26, GRN, YEL), (17, 26, GRN, YEL), (33, 26, YEL, BLUE)): p.rect((x, y, x + 6, y + 13), c); p.rrect((x, y + 11, x + 12, y + 19), 3, c); p.rect((x, y, x + 6, y + 4), d)


def washing_machine(p):
    p.rect((0, 0, 47, 47), SKY); p.rect((0, 41, 47, 47), TAN); p.rrect((5, 4, 36, 43), 2, WHT); p.rect((5, 4, 36, 11), LGREY); p.circle(30, 8, 2, INK); p.rect((8, 6, 17, 9), BLUE); p.rect((21, 7, 22, 8), RED); p.rect((24, 7, 25, 8), YEL); p.circle(20, 27, 13, GREY); p.circle(20, 27, 10, NAVY); p.chord((10, 17, 30, 37), 0, 180, TEAL); p.circle(16, 26, 4, RED); p.circle(24, 28, 4, YEL); p.circle(19, 32, 4, PINK); [p.circle(x, y, 1, WHT) for x, y in ((14, 21), (22, 20), (26, 23))]
    p.rect((38, 15, 46, 29), YEL); p.rect((38, 15, 46, 17), RED); p.rect((40, 21, 44, 25), WHT); p.poly([(37, 34), (47, 34), (46, 45), (38, 45)], PURP); p.ell((38, 30, 46, 36), PINK)


def chore_chart(p):
    p.rect((0, 0, 47, 47), ORG); p.rrect((3, 3, 44, 44), 1, WHT); p.rect((3, 3, 44, 10), BLUE); p.txt(8, 5, 'CHORES'[:6], WHT)
    for i, c in enumerate((RED, PURP, GRN, BRN)): y = 14 + i * 8; p.rect((6, y, 12, y + 5), c); p.rect((3, y + 7, 44, y + 7), LGREY)
    [p.rect((x, 11, x, 44), LGREY) for x in (15, 22, 29, 36)]; [p.star(16 + i * 7 + 1, 14 + j * 8, c) for i, j, c in ((0, 0, GOLD), (1, 0, GOLD), (2, 0, GOLD), (0, 1, GOLD), (1, 2, GOLD), (2, 1, GOLD), (3, 2, GOLD), (0, 3, GOLD), (3, 0, GOLD))]; p.rect((7, 15, 11, 16), WHT); p.circle(9, 24, 1, WHT); p.rect((8, 31, 9, 34), WHT); p.rect((7, 39, 11, 40), WHT); p.circle(23, 2, 2, RED)


BACK = {k[len(P):]: CREAM for k in NAMES}

if __name__ == '__main__': run(NAMES, BACK, globals(), 'chores', P)

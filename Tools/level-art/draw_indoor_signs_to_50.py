"""Draws the twenty-six pictures that bring the Indoor Signs theme to fifty levels (LevelSources/indoor-signs), one pixel per cube.

The other plates of a building's walls and doors: the lift and the toilets, the extinguisher and the hose, quiet and phones
off, the cloakroom, the till, the third floor and the bell on the desk. All of them are this project's own drawings (no sign
set, no outside artwork, no brand); the theme places them by measured difficulty.

    python3 Tools/level-art/draw_indoor_signs_to_50.py LevelSources/indoor-signs

Needs Pillow.
"""
from fifty import *

P = 'ins-'
NAMES = {P + k: v for k, v in {
    'lift': 'Lift', 'toilets': 'Toilets', 'extinguisher-sign': 'Fire Extinguisher Sign', 'first-aid-point': 'First Aid Point', 'fire-hose': 'Fire Hose Reel', 'no-smoking': 'No Smoking Indoors',
    'phones-off': 'Phones Off', 'quiet-please': 'Quiet Please', 'step-free-route': 'Step-Free Route', 'lost-and-found': 'Lost and Found', 'information-desk': 'Information Desk', 'cloakroom': 'Cloakroom',
    'baby-changing': 'Baby Changing', 'drinking-water': 'Drinking Water', 'shock-risk': 'Electric Shock Risk', 'fitting-rooms': 'Fitting Rooms', 'pay-here': 'Pay Here', 'meeting-in-progress': 'Meeting in Progress',
    'no-running': 'No Running', 'watch-your-head': 'Watch Your Head', 'keep-door-shut': 'Keep the Door Shut', 'third-floor': 'Third Floor', 'showers-sign': 'Showers This Way', 'ring-the-bell': 'Ring the Bell',
    'reserved': 'Reserved', 'guide-dogs': 'Guide Dogs Welcome'}.items()}


def plate(p, c, d, box=(2, 4, 45, 43), edge=WHT):                          # a plate with its rim and a thin line inside
    x0, y0, x1, y1 = box; p.rrect(box, 3, d); p.rrect((x0 + 2, y0 + 2, x1 - 2, y1 - 2), 2, c)
    if edge: p.spots(((x0 + 3, y0 + 3), (x1 - 3, y0 + 3), (x0 + 3, y1 - 3), (x1 - 3, y1 - 3)), edge)
def ban(p, r=21): ring(p, 23, 23, r, RED, 4); p.line([(23 - r * .68, 23 - r * .68), (23 + r * .68, 23 + r * .68)], RED, 4)
def figure(p, x, y, c, skirt=False):                                       # the little person of signs; its head's middle
    p.circle(x, y, 3, c); p.rrect((x - 4, y + 5, x + 4, y + 16), 1, c)
    if skirt: p.poly([(x - 3, y + 9), (x + 3, y + 9), (x + 7, y + 20), (x - 7, y + 20)], c)
    p.rect((x - 3, y + 15, x - 1, y + 28), c); p.rect((x + 1, y + 15, x + 3, y + 28), c)


def lift(p):
    plate(p, BLUE, NAVY); p.rect((8, 16, 31, 40), WHT)
    for x in (14, 25): p.circle(x, 20, 2, NAVY); p.rrect((x - 3, 24, x + 3, 32), 1, NAVY); p.rect((x - 2, 32, x - 1, 40), NAVY); p.rect((x + 1, 32, x + 2, 40), NAVY)
    p.poly([(11, 13), (15, 8), (19, 13)], YEL); p.poly([(20, 8), (28, 8), (24, 13)], YEL); p.circle(37, 21, 4, GRN); p.circle(37, 32, 4, RED); p.poly([(34, 22), (37, 19), (40, 22)], WHT); p.poly([(34, 31), (40, 31), (37, 34)], WHT)


def toilets(p):
    plate(p, TEAL, DGRN); figure(p, 13, 10, WHT); figure(p, 34, 10, WHT, True); p.rect((23, 9, 24, 38), YEL); p.rect((8, 39, 39, 40), YEL)


def extinguisher_sign(p):
    plate(p, RED, DRED); p.rrect((8, 15, 22, 40), 4, WHT); p.rect((12, 10, 18, 16), WHT); p.rect((10, 8, 22, 10), WHT); p.line([(13, 7), (22, 4)], WHT, 2); p.tube([(18, 11), (26, 14), (26, 26)], WHT, 2); p.rect((8, 22, 22, 32), YEL); p.rect((11, 25, 19, 26), RED); p.rect((11, 29, 17, 30), RED)
    p.poly([(36, 12), (41, 24), (39, 34), (30, 34), (28, 26), (32, 22), (32, 17)], ORG); p.poly([(35, 23), (38, 29), (36, 34), (32, 34), (31, 29)], YEL); p.rect((28, 37, 41, 39), WHT)


def first_aid_point(p):
    plate(p, GRN, DGRN); p.rrect((8, 15, 31, 37), 2, WHT); p.rrect((14, 10, 25, 16), 1, WHT); p.rect((16, 12, 23, 16), GRN); p.rect((17, 19, 22, 33), RED); p.rect((13, 23, 26, 28), RED); p.poly([(33, 19), (42, 25), (33, 31)], YEL); p.rect((8, 39, 39, 40), YEL)


def fire_hose(p):
    plate(p, RED, DRED); p.circle(20, 24, 15, WHT); p.circle(20, 24, 13, RED); p.circle(20, 24, 11, WHT); p.circle(20, 24, 9, RED); p.circle(20, 24, 7, WHT); p.circle(20, 24, 4, GREY); p.circle(20, 24, 1, INK); p.tube([(33, 27), (36, 36), (28, 40)], WHT, 3); p.poly([(29, 37), (19, 39), (19, 41), (29, 42)], YEL)
    p.poly([(38, 9), (42, 16), (40, 22), (34, 22), (34, 16)], YEL); p.poly([(38, 15), (40, 19), (38, 22), (36, 19)], ORG)


def no_smoking(p):
    p.circle(23, 23, 20, WHT); p.rect((8, 23, 32, 28), CREAM); p.rect((8, 23, 15, 28), ORG); p.rect((33, 23, 36, 28), INK); p.rect((37, 23, 38, 28), RED); p.line([(37, 20), (34, 16), (38, 13), (35, 9)], GREY, 2); p.line([(31, 20), (28, 16), (31, 12)], GREY, 2); ban(p)


def phones_off(p):
    p.circle(23, 23, 20, WHT); p.rrect((15, 8, 31, 38), 2, INK); p.rect((17, 11, 29, 33), BLUE); p.rect((21, 35, 25, 36), GREY); p.circle(20, 15, 1, YEL); p.rect((18, 20, 27, 21), WHT); p.rect((18, 24, 25, 25), WHT); p.arc((5, 13, 17, 31), 130, 230, ORG, 2); p.arc((29, 13, 41, 31), 310, 50, ORG, 2); ban(p)


def quiet_please(p):
    plate(p, PURP, DPURP); p.circle(24, 20, 13, SKIN); p.chord((11, 6, 37, 26), 180, 360, ORG); p.rect((17, 19, 19, 20), INK); p.rect((29, 19, 31, 20), INK); p.rect((19, 27, 29, 29), RED)
    p.rrect((22, 20, 26, 36), 1, INK); p.rect((23, 21, 25, 37), SKIN); p.rrect((18, 32, 31, 40), 3, INK); p.rrect((19, 33, 30, 39), 2, SKIN); p.rect((23, 30, 25, 34), SKIN); p.rect((19, 39, 30, 41), WHT); p.txt(6, 31, 'SH', YEL); p.txt(37, 31, 'H', YEL); p.rect((6, 38, 13, 39), YEL)


def step_free_route(p):
    plate(p, BLUE, NAVY); p.circle(20, 11, 3, WHT); p.line([(20, 15), (21, 25), (29, 25), (33, 34)], WHT, 4); p.line([(21, 19), (28, 19)], WHT, 2); p.arc((10, 20, 28, 39), 20, 260, WHT, 3); p.poly([(5, 41), (42, 41), (42, 36)], YEL); p.poly([(33, 10), (41, 15), (33, 20)], YEL); p.rect((28, 14, 34, 16), YEL)


def lost_and_found(p):
    plate(p, GOLD, BRN); p.tube([(13, 15), (17, 9), (22, 15)], INK, 2); p.rrect((8, 14, 27, 27), 2, RED); p.rect((8, 18, 27, 19), DRED); p.rect((16, 17, 19, 21), WHT); p.tube([(33, 9), (33, 27)], BRN, 1); p.chord((26, 8, 41, 23), 180, 360, BLUE); p.rect((33, 15, 34, 28), INK); p.arc((31, 25, 36, 31), 0, 180, INK, 2)
    p.ell((9, 30, 15, 36), INK); p.ell((11, 32, 13, 34), GOLD); p.rect((15, 32, 23, 33), INK); p.rect((21, 33, 22, 36), INK); p.txt(29, 33, '?', WHT); p.txt(35, 33, '!', WHT); p.rect((8, 38, 26, 39), WHT)


def information_desk(p):
    p.circle(23, 15, 14, NAVY); p.circle(23, 15, 12, BLUE); p.rect((21, 7, 25, 10), WHT); p.rect((21, 13, 25, 22), WHT); p.rect((19, 21, 27, 23), WHT); p.rect((19, 13, 22, 14), WHT); p.rect((3, 32, 44, 46), BRN); p.rect((1, 30, 46, 33), GOLD); p.rect((6, 36, 41, 43), ORG); p.rect((16, 38, 31, 41), WHT)
    p.rect((36, 24, 43, 30), INK); p.rect((37, 25, 42, 28), SKY); p.ell((3, 25, 9, 30), YEL); p.rect((5, 23, 6, 25), GREY)


def cloakroom(p):
    plate(p, DPINK, DPURP); p.tube([(23, 13), (23, 9), (27, 8)], WHT, 2); p.line([(23, 13), (8, 21)], WHT, 3); p.line([(24, 13), (39, 21)], WHT, 3); p.rect((8, 20, 39, 22), WHT); p.poly([(13, 22), (34, 22), (37, 40), (10, 40)], NAVY); p.poly([(19, 22), (28, 22), (24, 31)], WHT); p.rect((23, 30, 24, 40), BLUE); p.spots(((26, 32), (26, 36)), YEL, 2, 2); p.rrect((34, 28, 41, 37), 1, YEL); p.txt(36, 30, '7', RED)


def baby_changing(p):
    plate(p, PINK, DPINK); p.circle(14, 15, 6, WHT); p.rect((11, 14, 12, 15), DPINK); p.rect((16, 14, 17, 15), DPINK); p.rrect((8, 21, 20, 32), 3, WHT); p.tube([(8, 23), (5, 29)], WHT, 3); p.tube([(20, 23), (24, 28)], WHT, 3); p.tube([(11, 32), (9, 38)], WHT, 4); p.tube([(17, 32), (20, 38)], WHT, 4); p.poly([(8, 29), (20, 29), (16, 35), (12, 35)], SKY)
    p.rrect((28, 12, 41, 26), 2, SKY); p.poly([(28, 12), (41, 12), (35, 24)], WHT); p.circle(35, 15, 1, YEL); p.rrect((29, 30, 40, 39), 1, YEL); p.rect((29, 33, 40, 34), ORG)


def drinking_water(p):
    plate(p, BLUE, NAVY); p.rect((8, 9, 13, 24), WHT); p.rect((8, 11, 26, 16), WHT); p.rect((22, 11, 26, 20), WHT); p.rect((16, 7, 20, 12), WHT); p.rect((14, 6, 22, 8), YEL); drop(p, 24, 25, 1, SKY); p.poly([(17, 27), (32, 27), (30, 41), (19, 41)], WHT); p.poly([(19, 32), (30, 32), (29, 39), (20, 39)], SKY); p.line([(34, 22), (37, 26), (43, 15)], LGRN, 3)


def shock_risk(p):
    p.poly([(23, 1), (47, 43), (0, 43)], INK); p.poly([(23, 6), (43, 41), (4, 41)], YEL); p.poly([(26, 13), (17, 28), (23, 28), (20, 39), (31, 24), (25, 24), (29, 15)], RED); p.rect((6, 44, 41, 47), RED); p.rect((11, 45, 36, 46), WHT)


def fitting_rooms(p):
    p.rect((2, 2, 45, 5), BRN); p.rect((2, 5, 4, 46), BRN); p.rect((43, 5, 45, 46), BRN); p.rect((23, 5, 24, 46), BRN); p.rect((5, 6, 22, 46), NAVY)
    for x in range(5, 23, 6): p.rect((x, 7, x + 3, 42), RED); p.rect((x + 4, 7, x + 5, 42), DRED)
    p.rect((7, 42, 11, 45), SKIN); p.rect((14, 42, 18, 45), SKIN); p.rect((25, 6, 42, 46), WHT); p.rect((28, 9, 39, 36), SKY); p.line([(30, 18), (36, 11)], WHT, 2); p.rect((29, 37, 38, 39), GOLD); p.tube([(33, 15), (33, 13)], INK, 1); p.poly([(29, 18), (38, 18), (36, 22), (37, 31), (30, 31), (31, 22)], TEAL); p.rect((40, 16, 42, 17), GREY); p.rect((25, 43, 42, 46), ORG); p.rect((5, 6, 22, 7), GOLD)


def pay_here(p):
    plate(p, GRN, DGRN); p.rrect((7, 9, 32, 24), 2, WHT); p.rect((7, 12, 32, 15), INK); p.rect((10, 19, 17, 21), GOLD); p.circle(35, 20, 6, YEL); p.circle(35, 20, 4, GOLD); p.circle(31, 27, 6, YEL); p.circle(31, 27, 4, GOLD); p.txt(8, 31, 'PAY', WHT); p.poly([(23, 35), (30, 35), (30, 32), (37, 37), (30, 41), (30, 38), (23, 38)], WHT)


def meeting_in_progress(p):
    plate(p, ORG, BRN); p.ell((9, 20, 38, 34), WHT); p.ell((12, 22, 35, 31), CREAM)
    for x, y, c in ((23, 13, NAVY), (11, 17, RED), (36, 17, TEAL), (10, 33, PURP), (37, 33, GRN), (23, 37, BLUE)): p.circle(x, y, 3, SKIN); p.chord((x - 5, y + 2, x + 5, y + 11), 180, 360, c)
    p.rect((20, 25, 27, 28), BLUE); p.rect((7, 7, 15, 9), WHT); p.circle(40, 9, 2, RED)


def no_running(p):
    p.circle(23, 23, 20, WHT); p.circle(28, 11, 3, INK); p.line([(26, 15), (20, 25)], INK, 5); p.line([(26, 16), (33, 20), (37, 17)], INK, 2); p.line([(24, 16), (16, 17), (13, 22)], INK, 2); p.line([(21, 25), (29, 29), (27, 38)], INK, 3); p.line([(20, 25), (15, 32), (8, 30)], INK, 3); [p.line([(7, y), (12, y)], SKY, 1) for y in (14, 18, 26)]; ban(p)


def watch_your_head(p):
    plate(p, YEL, INK, edge=INK); p.rect((4, 38, 43, 41), ORG); p.rect((29, 20, 31, 20), WHT); p.rect((4, 6, 43, 13), INK); [p.poly([(x, 6), (x + 4, 6), (x, 13), (x - 4, 13)], YEL) for x in range(10, 46, 9)]; p.circle(20, 19, 5, INK); p.rrect((15, 26, 25, 36), 2, INK); p.line([(17, 35), (14, 41)], INK, 3); p.line([(23, 35), (27, 41)], INK, 3); p.line([(16, 28), (11, 24), (14, 17)], INK, 2)
    [p.line([a, b], RED, 2) for a, b in (((27, 15), (31, 15)), ((26, 19), (31, 21)), ((12, 15), (8, 15)))]; p.poly([(33, 26), (41, 26), (37, 20)], RED); p.rect((36, 26, 38, 38), RED)


def keep_door_shut(p):
    p.rect((3, 1, 32, 47), BRN); p.rect((6, 4, 29, 47), WHT); p.rrect((9, 7, 26, 21), 1, SKY); p.rrect((9, 30, 26, 44), 1, CREAM); p.circle(26, 26, 2, GOLD); p.rect((3, 45, 32, 47), DBRN); p.rrect((8, 14, 46, 34), 2, NAVY); p.rrect((10, 16, 44, 32), 1, BLUE); p.rect((14, 22, 24, 30), YEL); p.arc((15, 17, 23, 27), 180, 360, YEL, 2); p.rect((18, 25, 20, 27), NAVY); p.rect((28, 20, 41, 21), WHT); p.rect((28, 24, 38, 25), WHT); p.rect((28, 28, 41, 29), WHT)


def third_floor(p):
    bricks(p, (0, 0, 47, 47), CREAM, TAN); p.rect((6, 3, 41, 40), TEAL); p.big(15, 8, ('#####', '....#', '....#', '.####', '....#', '....#', '#####'), WHT, 4); p.rect((9, 37, 38, 38), YEL); p.rect((0, 43, 47, 47), GOLD); p.poly([(8, 9), (11, 5), (14, 9)], YEL); p.poly([(33, 31), (39, 31), (36, 35)], YEL)


def showers_sign(p):
    plate(p, SKY, BLUE); p.rect((9, 8, 11, 30), WHT); p.rect((9, 8, 23, 10), WHT); p.poly([(19, 11), (27, 11), (31, 16), (15, 16)], WHT)
    for i, x in enumerate((16, 20, 24, 28)): [p.line([(x, y), (x - 1, y + 2)], BLUE, 1) for y in range(19 + i % 2 * 2, 40, 5)]
    p.poly([(33, 22), (38, 22), (38, 18), (43, 25), (38, 32), (38, 28), (33, 28)], YEL); p.rect((8, 39, 32, 41), WHT)


def ring_the_bell(p):
    p.rect((0, 34, 47, 47), BRN); p.rect((0, 34, 47, 35), GOLD); p.chord((7, 15, 40, 48), 180, 360, GOLD); p.chord((11, 18, 36, 46), 190, 260, YEL); p.rect((5, 31, 42, 35), INK); p.rect((21, 11, 26, 16), INK); p.rrect((18, 9, 29, 12), 1, GREY); p.tube([(37, -2), (27, 6)], SKIN, 5); p.rect((36, 0, 47, 4), RED); [p.line([a, b], RED, 2) for a, b in (((6, 13), (3, 9)), ((12, 9), (10, 5)), ((40, 15), (43, 12)))]; p.rrect((14, 38, 33, 45), 1, WHT); p.txt(16, 39, 'RING', RED)


def reserved(p):
    p.rect((0, 32, 47, 47), DRED); p.rect((0, 32, 47, 33), WHT); p.poly([(8, 15), (39, 15), (43, 38), (4, 38)], BRN); p.poly([(10, 17), (37, 17), (40, 36), (7, 36)], CREAM); p.txt(15, 20, 'TABLE', BRN); p.rect((12, 27, 35, 28), RED); p.rect((11, 31, 36, 32), GREY); p.line([(41, 30), (41, 14)], GRN, 1); p.circle(41, 11, 4, RED); p.circle(41, 11, 2, DRED); leaf(p, 41, 24, 6, -5, GRN)
    p.rect((6, 22, 7, 32), GREY); p.poly([(2, 10), (11, 10), (10, 18), (6, 23), (3, 18)], SKY); p.poly([(3, 14), (10, 14), (9, 18), (6, 21), (4, 18)], PURP); p.rect((5, 41, 12, 44), WHT); p.rect((35, 41, 42, 44), WHT)


def guide_dogs(p):
    plate(p, BLUE, NAVY); p.poly([(7, 22), (11, 19), (28, 19), (31, 28), (29, 30), (10, 30)], WHT); p.poly([(25, 20), (30, 11), (38, 11), (42, 16), (41, 19), (35, 20), (31, 27)], WHT); p.poly([(30, 12), (27, 12), (27, 19), (31, 17)], GOLD); p.rect((35, 14, 36, 15), INK); p.rect((41, 15, 42, 16), INK)
    [p.rect((x, 29, x + 3, 40), WHT) for x in (9, 15, 25)]; p.line([(7, 22), (5, 14)], WHT, 2); p.rect((17, 18, 20, 30), YEL); p.line([(18, 18), (13, 8)], YEL, 2); p.line([(13, 8), (9, 8)], YEL, 2); p.line([(25, 20), (28, 27)], RED, 2)


GROUND = '#d6ebe0'                                                         # the theme's pale green
BACK = {k[len(P):]: GROUND for k in NAMES}

if __name__ == '__main__': run(NAMES, BACK, globals(), 'indoor-signs', P)

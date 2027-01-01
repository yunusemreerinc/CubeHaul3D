"""Draws the twenty-six pictures that bring the Barbershop theme to fifty levels (LevelSources/barbershop), one pixel per cube.

Rollers, brushes, irons and clips, the jar of combs, the hand mirror, cologne and alum, the mohawk, the afro and the fade,
tea for the one who waits, and the shop's own window. All of them are this project's own drawings (no outside artwork, no
brand, logo or character; the people are nobody in particular); the theme places them by measured difficulty.

    python3 Tools/level-art/draw_barbershop_to_50.py LevelSources/barbershop

Needs Pillow.
"""
from fifty import *
from draw_barbershop import pole

NAMES = {'hair-rollers': 'Hair Rollers', 'water-spray': 'Water Spray Bottle', 'round-brush': 'Round Brush', 'curling-iron': 'Curling Iron',
         'hair-straightener': 'Hair Straightener', 'back-mirror': 'Look at the Back', 'mohawk': 'Mohawk', 'afro-pick': 'Afro Pick',
         'hair-wax-tin': 'Hair Wax Tin', 'lemon-cologne': 'Lemon Cologne', 'thinning-scissors': 'Thinning Scissors', 'sweeping-hair': 'Sweeping Up the Hair',
         'tea-while-waiting': 'Tea While You Wait', 'waiting-chairs': 'Waiting Chairs', 'dreadlocks': 'Dreadlocks', 'ponytail': 'Ponytail',
         'section-clips': 'Sectioning Clips', 'alum-block': 'Alum Block', 'brush-stand': 'Shaving Brush Stand', 'comb-jar': 'Jar of Combs',
         'handlebar-mustache': 'Handlebar Mustache', 'first-haircut': 'First Haircut', 'fade-cut': 'Fade Cut', 'barber-tool-belt': "Barber's Tool Belt",
         'appointment-book': 'Appointment Book', 'barbershop-window': 'Barbershop Window'}


def hair_rollers(p):
    p.rect((0, 0, 5, 47), LPURP); p.rect((42, 0, 47, 47), LPURP)
    p.rrect((8, 38, 39, 50), 5, GRN); p.rect((19, 33, 28, 40), SKIN); p.circle(23, 22, 14, BRN); p.ell((12, 14, 35, 37), SKIN)
    for i, (x, y) in enumerate(((6, 17), (11, 7), (20, 2), (29, 7), (34, 17), (15, 13), (25, 13))):   # the rollers
        c = (PINK, TEAL, YEL)[i % 3]; p.rrect((x, y, x + 8, y + 6), 2, c); p.rect((x + 2, y + 1, x + 2, y + 5), WHT); p.rect((x + 5, y + 1, x + 5, y + 5), WHT)
    p.rect((17, 24, 19, 26), INK); p.rect((28, 24, 30, 26), INK); p.rect((21, 32, 26, 33), RED); p.rect((23, 27, 24, 29), BRN)
    p.rect((16, 42, 31, 43), YEL)


def water_spray(p):
    p.rect((0, 38, 47, 47), BRN); p.rect((0, 38, 47, 39), DBRN)
    p.rrect((20, 20, 40, 43), 4, TEAL); p.rect((23, 28, 37, 38), WHT); p.rect((27, 12, 33, 21), TEAL); p.rect((25, 14, 35, 18), INK)
    p.poly([(18, 5), (36, 5), (40, 9), (36, 13), (18, 11)], RED); p.rect((15, 6, 18, 10), INK); p.poly([(20, 11), (25, 11), (22, 19), (19, 18)], RED)
    drop(p, 30, 34, 3, BLUE)
    for x, y in ((11, 8), (7, 4), (7, 12), (3, 1), (2, 8), (3, 15), (9, 16), (5, 20), (12, 2), (1, 24)): p.rect((x, y, x + 1, y + 1), WHT)
    p.rrect((3, 30, 14, 35), 2, GOLD); [p.rect((x, 34, x, 41), GOLD) for x in range(4, 15, 2)]


def round_brush(p):
    p.poly([(0, 30), (0, 47), (22, 47)], GOLD); p.poly([(47, 16), (47, 0), (26, 0)], GOLD)
    for k in range(13): a, b = at(28, 20, 135 + 90, 11), at(28, 20, 45, 11)
    for i in range(0, 20, 2):                                              # bristles all round the barrel
        x, y = 20 + i, 27 - i; p.line([(x - 8, y - 8), (x + 8, y + 8)], INK, 1)
    p.tube([(19, 28), (38, 9)], PURP, 9); [p.line([(x - 3, 47 - x - 3), (x + 3, 47 - x + 3)], LPURP, 1) for x in (22, 27, 32, 37)]
    p.tube([(4, 43), (17, 30)], RED, 5); p.line([(5, 41), (14, 32)], PINK, 1); p.circle(4, 43, 2, GOLD)
    for x, y in ((9, 10), (40, 38)): p.arc((x - 6, y - 6, x + 6, y + 6), 20, 300, BRN, 2); p.arc((x - 3, y - 3, x + 3, y + 3), 0, 220, BRN, 1)


def curling_iron(p):
    p.rect((0, 0, 47, 9), PURP); p.rect((0, 9, 47, 10), YEL)
    p.line([(10, 38), (40, 10)], GREY, 6); p.line([(12, 33), (38, 9)], LGREY, 2); p.circle(40, 10, 3, INK)
    p.line([(3, 45), (16, 32)], INK, 9); p.line([(5, 42), (13, 34)], RED, 2); p.line([(18, 26), (21, 31)], RED, 3)
    for k in range(4): x, y = 22 + 5 * k, 29 - 5 * k; p.line([(x - 5, y - 6), (x + 5, y + 4)], BRN, 4); p.line([(x - 4, y - 5), (x + 4, y + 3)], GOLD, 1)
    p.tube([(41, 17), (45, 22), (38, 26), (45, 31), (38, 36), (45, 41), (39, 46)], BRN, 4); p.line([(41, 17), (45, 22), (38, 26), (45, 31), (38, 36), (45, 41)], GOLD, 1)
    steam(p, (22, 31), 46, 9, WHT)


def hair_straightener(p):
    for i, x in enumerate((1, 7, 13)):                                     # wavy above, straight below
        p.tube([(x + 2, 0), (x + 5, 5), (x, 10), (x + 5, 15), (x + 3, 20)], BRN, 4); p.rect((x + 1, 20, x + 5, 47), BRN); p.rect((x + 3, 22, x + 3, 47), ORG)
    p.rrect((0, 17, 29, 21), 2, PINK); p.rrect((0, 24, 29, 28), 2, PINK); p.rect((1, 21, 26, 22), INK); p.rect((1, 23, 26, 24), INK)
    p.poly([(27, 17), (47, 8), (47, 15), (31, 23)], DPINK); p.poly([(27, 28), (47, 37), (47, 30), (31, 22)], DPINK)
    p.rect((36, 15, 39, 16), YEL); p.rect((36, 29, 39, 30), YEL); steam(p, (23, 28), 14, 11, WHT); p.sparks(((40, 4), (32, 42), (43, 43), (26, 36)), WHT, YEL)


def back_mirror(p):
    p.rect((0, 0, 47, 4), BRN); p.rect((0, 41, 47, 47), BRN)
    p.circle(24, 20, 17, GOLD); p.circle(24, 20, 14, LBLUE)
    p.rrect((13, 29, 35, 38), 4, NAVY); p.circle(24, 20, 14, LBLUE); p.chord((10, 6, 38, 34), 20, 160, NAVY); p.rect((20, 22, 28, 27), SKIN); p.circle(24, 16, 7, BRN); p.rect((18, 19, 30, 20), ORG)
    p.rect((15, 15, 16, 19), SKIN); p.rect((32, 15, 33, 19), SKIN)
    p.rect((22, 36, 26, 47), GOLD); p.rrect((15, 39, 33, 47), 3, SKIN); [p.rect((x, 40, x, 46), TAN) for x in (19, 24, 29)]
    p.line([(13, 14), (18, 9)], WHT, 2); p.sparks(((5, 10), (43, 10), (4, 33), (44, 33)), YEL)


def mohawk(p):
    p.rect((0, 40, 47, 47), INK); p.poly([(10, 47), (16, 38), (32, 38), (38, 47)], INK); p.rect((18, 33, 30, 42), SKIN)
    for i, a in enumerate(range(200, 345, 18)): x, y = at(24, 21, a, 22); p.poly([at(24, 22, a - 10, 10), (x, y), at(24, 22, a + 10, 10)], (RED, ORG, YEL)[i % 3])
    p.circle(24, 24, 12, SKIN); p.rect((11, 22, 13, 28), SKIN); p.rect((35, 22, 37, 28), SKIN); p.dots(((11, 28), (37, 28)), GOLD)
    p.rect((17, 23, 20, 24), INK); p.rect((28, 23, 31, 24), INK); p.rect((18, 20, 20, 20), BRN); p.rect((28, 20, 30, 20), BRN); p.rect((20, 31, 28, 32), DRED); p.rect((23, 26, 25, 28), TAN)
    for x in range(12, 38, 5): p.rect((x, 42, x + 1, 43), LGREY)


def afro_pick(p):
    p.rect((0, 42, 47, 47), ORG)
    for x, y, r in ((18, 18, 15), (9, 26, 8), (28, 26, 8), (10, 12, 8), (26, 11, 8)): p.circle(x, y, r, DBRN)
    p.ell((9, 18, 28, 40), BRN); p.rect((14, 37, 23, 44), BRN); p.rrect((4, 42, 33, 50), 3, YEL)
    p.rect((13, 26, 14, 28), INK); p.rect((22, 26, 23, 28), INK); p.rect((15, 34, 21, 35), RED)
    for x in range(30, 45, 3): p.rect((x, 6, x, 24), RED)                  # the pick
    p.rect((30, 22, 42, 27), RED); p.rect((34, 27, 38, 39), RED); p.rrect((32, 37, 40, 42), 2, INK); p.rect((35, 24, 37, 25), YEL)


def hair_wax_tin(p):
    p.rect((0, 33, 47, 47), TEAL); p.rect((0, 33, 47, 34), WHT)
    p.ell((3, 26, 32, 44), INK); p.rect((3, 24, 32, 35), INK); p.ell((3, 16, 32, 33), LGREY); p.ell((6, 18, 29, 31), ORG)
    p.chord((9, 20, 24, 29), 90, 300, GOLD); p.rect((14, 23, 20, 25), YEL)
    p.circle(35, 13, 10, RED); p.circle(35, 13, 7, GOLD); p.ell((28, 12, 35, 16), INK); p.ell((35, 12, 42, 16), INK)   # the lid, a mustache on it
    p.tube([(47, 40), (38, 35), (29, 26)], SKIN, 5); p.circle(28, 25, 2, GOLD); p.tube([(47, 46), (40, 42), (36, 42)], SKIN, 5)


def lemon_cologne(p):
    p.rect((0, 40, 47, 47), GRN); p.rect((0, 40, 47, 41), LGRN)
    p.rect((15, 4, 24, 9), GOLD); p.rect((17, 9, 22, 14), LBLUE); p.rrect((8, 13, 31, 43), 4, LBLUE); p.rect((10, 20, 29, 41), YEL); p.rect((8, 22, 31, 36), WHT)
    p.ell((12, 25, 26, 33), YEL); p.rect((11, 28, 12, 30), YEL); p.poly([(20, 25), (27, 22), (26, 27)], GRN)
    p.circle(39, 34, 7, YEL); p.circle(39, 34, 5, WHT); [p.line([(39, 34), at(39, 34, a, 5)], YEL, 1) for a in range(0, 360, 60)]
    for x, y in ((38, 20), (42, 12), (36, 7), (4, 9), (4, 30)): drop(p, x, y, 1, WHT)
    p.ell((1, 35, 9, 41), YEL); p.rect((0, 37, 1, 39), YEL)


def thinning_scissors(p):
    p.poly([(0, 0), (20, 0), (0, 20)], PINK); p.poly([(47, 47), (27, 47), (47, 27)], PINK)
    p.poly([(5, 3), (9, 1), (28, 27), (24, 30)], LGREY); p.poly([(40, 1), (44, 3), (25, 30), (20, 27)], GREY)
    for k in range(7): x, y = 41 - k * 2.4, 6 + k * 3.3; p.line([(x - 5, y - 2), (x - 1, y)], GREY, 1)   # one blade has teeth
    p.circle(24, 27, 2, GOLD); p.line([(25, 29), (32, 36)], INK, 3); p.line([(23, 29), (16, 36)], INK, 3)
    ring(p, 13, 40, 6, INK, 3); ring(p, 35, 40, 6, INK, 3); p.line([(40, 44), (44, 46)], INK, 2)
    for x, y in ((6, 30), (40, 24), (24, 42), (24, 8), (10, 25)): p.arc((x - 3, y - 3, x + 3, y + 3), 200, 20, BRN, 2)


def sweeping_hair(p):
    p.check((0, 24, 47, 47), 8, WHT, TEAL); pole(p, 38, 3, 19)
    p.rect((20, 0, 23, 27), GOLD); p.rect((13, 26, 30, 30), RED); [p.rect((x, 31, x + 1, 39), ORG) for x in range(12, 32, 2)]; p.rect((12, 31, 31, 33), ORG)
    for x, y, r in ((35, 38, 4), (40, 41, 5), (38, 34, 3), (44, 37, 3), (33, 43, 3)): p.circle(x, y, r, BRN)
    for x, y in ((6, 30), (4, 41), (17, 44), (26, 43)): p.arc((x - 3, y - 2, x + 3, y + 4), 190, 350, BRN, 2)
    p.rrect((2, 4, 15, 20), 1, GOLD); p.rect((4, 6, 13, 18), LBLUE); p.line([(5, 14), (11, 8)], WHT, 1)
    p.arc((36, 33, 43, 40), 120, 300, ORG, 1)


def tea_while_waiting(p):
    p.rect((0, 30, 47, 47), BRN); p.rect((0, 30, 47, 31), GOLD)
    p.ell((3, 37, 33, 46), WHT); p.ell((9, 39, 27, 44), RED)
    p.poly([(10, 14), (26, 14), (23, 24), (25, 34), (22, 41), (14, 41), (11, 34), (13, 24)], LBLUE); p.poly([(11, 19), (25, 19), (22, 25), (24, 34), (21, 39), (15, 39), (12, 34), (14, 25)], DRED); p.rect((15, 22, 16, 35), RED)
    steam(p, (14, 21), 11, 10, WHT); p.rect((28, 38, 31, 41), WHT); p.line([(27, 36), (33, 30)], LGREY, 1)
    p.rrect((34, 20, 46, 44), 1, WHT); p.rect((36, 23, 44, 25), INK); p.rect((36, 27, 44, 34), BLUE); [p.rect((36, y, 44, y), INK) for y in (37, 39, 41)]   # the newspaper
    pole(p, 37, 3, 15); p.rect((0, 4, 6, 20), GOLD); p.rect((0, 6, 4, 18), LPURP)


def waiting_chairs(p):
    boards(p, 37, BRN, DBRN); p.rect((0, 12, 47, 13), GOLD)
    for x, c in ((0, RED), (16, TEAL), (32, RED)):
        p.rrect((x + 2, 16, x + 13, 30), 3, c); p.rect((x + 7, 18, x + 8, 28), WHT); p.rrect((x + 1, 30, x + 14, 34), 1, c); p.rect((x, 25, x + 1, 42), INK); p.rect((x + 14, 25, x + 15, 42), INK); p.rect((x, 24, x + 2, 25), INK); p.rect((x + 13, 24, x + 15, 25), INK)
    p.poly([(18, 31), (24, 28), (29, 31), (29, 35), (18, 35)], WHT); p.rect((20, 31, 23, 33), BLUE)   # a magazine left on the middle one
    p.rect((4, 2, 14, 10), WHT); p.rect((6, 4, 12, 8), NAVY); p.circle(24, 6, 5, WHT); p.line([(24, 6), (24, 3)], INK); p.line([(24, 6), (26, 7)], INK)
    plant(p, 41, 12, ORG, GRN, 8)


def dreadlocks(p):
    p.rrect((6, 39, 41, 50), 5, ORG); p.rect((18, 33, 29, 41), BRN)
    for x, l in ((9, 38), (13, 42), (34, 42), (38, 38), (6, 32), (41, 32)): p.tube([(24, 8), (x, 18), (x, l)], INK, 3)
    p.circle(23, 15, 12, INK); p.rect((15, 15, 32, 20), INK); p.ell((14, 14, 33, 37), BRN)
    for x in (15, 19, 23, 27, 31): p.rect((x, 11, x + 2, 18 - abs(23 - x) // 4), INK)
    p.rect((11, 8, 36, 10), GOLD); p.rect((11, 9, 36, 9), RED)
    for x, y in ((9, 30), (38, 30), (13, 36), (34, 36), (6, 25), (41, 25)): p.rect((x - 1, y, x + 1, y + 1), GOLD)   # beads
    p.rect((18, 23, 19, 25), WHT); p.rect((28, 23, 29, 25), WHT); p.rect((19, 23, 19, 25), DBRN); p.rect((28, 23, 28, 25), DBRN); p.rect((20, 32, 27, 33), RED)


def ponytail(p):
    p.rect((0, 0, 47, 7), PINK); p.rect((0, 7, 47, 8), WHT)
    p.rrect((2, 40, 32, 50), 6, BLUE); p.rect((12, 33, 22, 42), SKIN); p.circle(17, 24, 12, SKIN); p.chord((4, 10, 31, 38), 170, 350, GOLD); p.poly([(5, 22), (20, 12), (31, 20), (30, 27), (26, 24), (18, 20), (6, 26)], GOLD)
    p.rrect((27, 15, 32, 21), 1, RED); p.poly([(31, 15), (41, 14), (46, 24), (44, 36), (38, 44), (38, 33), (33, 22)], GOLD)   # seen from the side
    p.line([(34, 18), (40, 22), (41, 34)], ORG, 1); p.line([(33, 17), (42, 19), (44, 30)], ORG, 1); p.line([(9, 18), (18, 14), (26, 16)], ORG, 1)
    p.rect((8, 25, 9, 27), INK); p.rect((5, 32, 8, 33), RED); p.rect((3, 28, 5, 29), SKIN); p.rect((23, 25, 25, 29), TAN); p.dot(24, 31, WHT)


def section_clips(p):
    p.rect((0, 0, 47, 4), TEAL)
    for x in range(7, 40, 6): p.tube([(x, 0), (x + 2, 12), (23 + (x - 23) // 2, 24), (x + 1, 36), (x - 1, 47)], BRN, 6)   # a lock held up
    for x in (10, 18, 28, 36): p.line([(x, 0), (x + 1, 12), (23 + (x - 23) // 2, 24), (x, 36), (x - 1, 47)], ORG, 1)
    p.poly([(2, 18), (38, 20), (38, 25), (2, 23)], RED); p.poly([(2, 29), (38, 24), (38, 29), (2, 33)], DRED); p.line([(6, 20), (28, 22)], PINK, 1)   # a clip's two jaws
    p.poly([(36, 18), (46, 12), (47, 18), (40, 25)], RED); p.poly([(36, 30), (46, 36), (47, 30), (40, 24)], DRED); p.circle(38, 24, 3, GOLD)
    for k in range(5, 32, 4): p.rect((k, 24, k + 1, 26), GOLD)
    p.sparks(((3, 10), (44, 7), (4, 41), (44, 43)), WHT, YEL)


def alum_block(p):
    p.rect((0, 36, 47, 47), GREY); p.rect((0, 36, 47, 37), LGREY)
    p.ell((3, 33, 44, 46), BLUE); p.ell((7, 34, 40, 43), WHT)
    p.poly([(10, 22), (31, 18), (38, 24), (38, 36), (17, 40), (10, 34)], LBLUE); p.poly([(10, 22), (31, 18), (38, 24), (17, 28)], WHT); p.line([(17, 28), (17, 40)], SKY, 2); p.line([(21, 31), (34, 28)], WHT, 1)
    p.rrect((2, 3, 17, 16), 2, RED); p.txt(4, 5, 'CUT', WHT); p.rect((4, 12, 15, 13), YEL)
    drop(p, 30, 11, 3, RED); p.line([(37, 4), (44, 11)], GREY, 3); p.line([(37, 11), (44, 4)], GREY, 3); p.sparks(((24, 24), (34, 33), (13, 30)), WHT)


def brush_stand(p):
    p.rect((0, 41, 47, 47), DBRN); p.rect((0, 0, 47, 5), DBRN)
    p.ell((6, 36, 41, 46), GOLD); p.rect((11, 8, 14, 40), GOLD); p.rect((11, 7, 37, 10), GOLD); p.circle(12, 6, 3, GOLD); p.rect((34, 32, 36, 40), GOLD)
    p.rect((16, 9, 28, 11), GOLD); p.rect((17, 12, 27, 18), INK); p.rect((19, 4, 25, 12), INK); p.rect((20, 5, 21, 16), LGREY); p.poly([(18, 19), (26, 19), (29, 34), (22, 37), (15, 34)], CREAM); [p.line([(22, 20), (x, 34)], TAN, 1) for x in (17, 20, 24, 27)]
    p.rect((32, 10, 38, 13), LGREY); p.rect((34, 12, 36, 32), RED); p.rect((31, 8, 40, 10), LGREY)    # the razor beside it
    p.ell((1, 28, 9, 36), WHT); p.ell((3, 24, 8, 30), WHT); p.ell((40, 30, 47, 38), WHT)


def comb_jar(p):
    p.rect((0, 39, 47, 47), WHT); p.rect((0, 39, 47, 40), GREY)
    for x, c, y in ((14, RED, 2), (21, INK, 5), (28, GOLD, 3)): p.rect((x, y, x + 2, 38), c); [p.rect((x + 3, k, x + 5, k), c) for k in range(y + 1, 38, 2)]
    p.rrect((8, 14, 39, 43), 3, LBLUE); p.rect((10, 20, 37, 41), BLUE)
    for x, c in ((14, RED), (21, INK), (28, GOLD)): p.rect((x, 14, x + 2, 36), c); [p.rect((x + 3, k, x + 5, k), c) for k in range(15, 36, 2)]
    p.rect((6, 12, 41, 15), GREY); p.rect((11, 22, 11, 36), WHT); p.sparks(((35, 25), (34, 33), (18, 39), (28, 39)), LBLUE)
    p.circle(4, 32, 4, GRN); p.circle(44, 31, 4, GRN)


def handlebar_mustache(p):
    p.rrect((3, 2, 44, 45), 6, GOLD); p.ell((6, 4, 41, 43), SKY)           # a portrait in a gold frame
    p.poly([(6, 43), (15, 37), (32, 37), (41, 43)], DRED); p.ell((12, 6, 35, 39), SKIN); p.chord((11, 4, 36, 24), 180, 360, INK); p.rect((23, 4, 24, 12), SKIN)
    p.rect((17, 17, 19, 19), INK); p.rect((28, 17, 30, 19), INK); p.poly([(22, 20), (25, 20), (26, 26), (21, 26)], TAN)
    for s in (-1, 1): p.tube([(23.5 + s * 2, 28), (23.5 + s * 7, 30), (23.5 + s * 12, 28), (23.5 + s * 14, 23)], INK, 4); p.circle(round(23.5 + s * 13), 22, 2, INK)
    p.rect((21, 33, 26, 34), RED); p.bow(23, 40, 5, RED, WHT)


def first_haircut(p):
    p.rect((0, 40, 47, 47), LPURP); p.rect((0, 0, 47, 3), LPURP)
    p.rrect((7, 34, 36, 47), 5, YEL); [p.star(x, y, RED) for x, y in ((11, 38), (20, 41), (29, 38))]
    p.circle(21, 21, 13, SKIN); p.rect((6, 20, 9, 25), SKIN); p.rect((33, 20, 36, 25), SKIN); p.chord((9, 6, 33, 26), 190, 350, ORG); p.tube([(20, 8), (23, 4), (19, 3)], ORG, 2)
    p.circle(15, 22, 2, INK); p.circle(27, 22, 2, INK); p.dots(((15, 21), (27, 21)), WHT); p.rect((18, 29, 24, 31), RED); p.ell((10, 26, 13, 28), PINK); p.ell((29, 26, 32, 28), PINK)
    p.line([(47, 4), (33, 13)], GREY, 2); p.line([(47, 15), (33, 10)], LGREY, 2); p.circle(39, 11, 1, INK); ring(p, 46, 2, 3, BLUE, 2); ring(p, 46, 17, 3, BLUE, 2)
    for x, y in ((38, 20), (41, 27), (38, 32)): p.rect((x, y, x + 2, y), ORG)
    p.circle(4, 10, 3, RED); p.rect((4, 13, 4, 33), WHT)


def fade_cut(p):
    p.rect((34, 0, 47, 47), TEAL); p.rect((34, 0, 35, 47), WHT)
    p.poly([(4, 47), (12, 39), (28, 39), (36, 47)], INK); p.rect((15, 32, 27, 42), TAN)
    p.ell((8, 8, 33, 37), TAN); p.poly([(8, 20), (3, 27), (8, 28)], TAN)
    p.chord((7, 3, 34, 30), 185, 360, INK); p.rect((20, 12, 33, 16), INK); p.rect((19, 17, 33, 20), DBRN); p.rect((20, 21, 32, 23), BRN); p.rect((21, 24, 32, 26), ORG)   # dark to light
    p.ell((18, 20, 23, 28), TAN); p.rect((20, 23, 21, 25), BRN); p.rect((9, 20, 11, 22), INK); p.rect((8, 17, 12, 18), INK); p.rect((6, 31, 10, 32), RED)
    p.rrect((36, 18, 46, 24), 2, RED); p.rect((32, 18, 36, 24), LGREY); p.rect((39, 20, 43, 21), WHT); p.line([(46, 21), (44, 34), (47, 44)], INK, 2)


def barber_tool_belt(p):
    p.rect((0, 11, 47, 18), BRN); p.rect((0, 11, 47, 12), DBRN); p.rrect((19, 9, 28, 20), 1, GOLD); p.rect((21, 12, 26, 17), BRN)
    for x, c in ((3, GOLD), (5, GOLD)): p.rect((x, 2, x, 24), c)
    p.rect((1, 2, 8, 5), GOLD); [p.rect((x, 5, x, 13), GOLD) for x in (1, 3, 5, 7)]
    ring(p, 15, 6, 3, LGREY, 2); ring(p, 32, 6, 3, LGREY, 2); p.line([(16, 9), (24, 22)], LGREY, 2)
    p.rect((38, 1, 44, 12), RED); p.rect((39, 0, 43, 3), LGREY)
    for x0, x1 in ((0, 9), (12, 35), (38, 47)): p.rrect((x0, 20, x1, 43), 2, DBRN); p.rect((x0 + 1, 22, x1 - 1, 23), ORG); p.rect((x0 + 1, 40, x1 - 1, 41), ORG)
    p.rect((22, 26, 25, 37), ORG); p.rect((16, 19, 31, 21), DBRN); p.circle(4, 32, 2, GOLD); p.circle(43, 32, 2, GOLD)


def appointment_book(p):
    p.rect((0, 0, 47, 47), BRN); p.rrect((2, 6, 45, 43), 2, RED); p.rect((4, 8, 23, 41), WHT); p.rect((25, 8, 43, 41), WHT); p.rect((23, 8, 24, 41), LGREY)
    for i, h in enumerate(('9', '10', '11', '12')): p.txt(5, 11 + 8 * i, h, INK); p.rect((14, 13 + 8 * i, 21, 14 + 8 * i), (BLUE, GRN, BLUE, ORG)[i])
    for i, h in enumerate(('1', '2', '3', '4')): p.txt(26, 11 + 8 * i, h, INK); p.rect((31, 13 + 8 * i, 41, 14 + 8 * i), (GRN, BLUE, RED, GRN)[i])
    p.line([(46, 22), (32, 36)], YEL, 3); p.line([(33, 35), (31, 37)], INK, 2); p.rect((18, 0, 29, 6), RED); p.rect((21, 2, 26, 3), WHT)


def barbershop_window(p):
    bricks(p, (0, 0, 47, 47), CORAL, RUST); p.rect((3, 2, 44, 11), NAVY); p.txt(8, 4, 'BARBER', YEL); p.rect((36, 4, 40, 8), YEL); p.rect((37, 5, 39, 7), NAVY)
    p.stripes((2, 12, 45, 16), 4, RED, WHT); p.rect((11, 18, 45, 42), WHT); p.rect((13, 20, 43, 40), SKY)
    p.rect((26, 25, 34, 35), RED); p.rect((24, 31, 36, 34), RED); p.rect((28, 21, 32, 25), RED); p.rect((29, 35, 31, 40), GREY); p.rect((16, 22, 21, 30), GOLD); p.rect((17, 23, 20, 29), LBLUE)
    p.line([(37, 22), (42, 22)], WHT, 1); p.line([(37, 24), (40, 24)], WHT, 1); pole(p, 2, 20, 38); p.rect((0, 43, 47, 47), GREY)


BACK = {'hair-rollers': SKY, 'water-spray': SKY, 'round-brush': MINT, 'curling-iron': LBLUE, 'hair-straightener': LPURP, 'back-mirror': TEAL, 'mohawk': TEAL,
        'afro-pick': SKY, 'hair-wax-tin': CREAM, 'lemon-cologne': SKY, 'thinning-scissors': TEAL, 'sweeping-hair': LPURP, 'tea-while-waiting': TEAL,
        'waiting-chairs': SKY, 'dreadlocks': LGRN, 'ponytail': MINT, 'section-clips': SKY, 'alum-block': CREAM, 'brush-stand': TEAL, 'comb-jar': YEL,
        'handlebar-mustache': GRN, 'first-haircut': SKY, 'fade-cut': SKY, 'barber-tool-belt': TEAL, 'appointment-book': BRN, 'barbershop-window': CORAL}

if __name__ == '__main__': run(NAMES, BACK, globals(), None, 'barbershop')

"""Draws the twenty-six pictures that bring the Father's Day theme to fifty levels (LevelSources/fathers-day), one pixel per cube.

More of dads: an elephant spraying its calf, a gorilla, a fox and an eagle with their young, a tie tied for the first time,
asleep on the sofa with the cat, the chess game, the toolbox, the record player, the old car, the rowing boat, the grill
apron, the swimming lesson, the sandcastle and the super dad. All of them are this project's own drawings (no icon set, no outside artwork, no brand);
people are nobody in particular. The theme places them by measured difficulty.

    python3 Tools/level-art/draw_fathers_day_to_50.py LevelSources/fathers-day

Needs Pillow.
"""
from fifty import *

P = 'dad-'
NAMES = {P + k: v for k, v in {
    'elephant-shower': 'Elephant Shower with Dad', 'gorilla-and-son': 'Gorilla and Little One', 'fox-and-kit': 'Fox and His Kit', 'eagle-and-chick': 'Eagle Father and Eaglet', 'dad-asleep': 'Dad Asleep on the Sofa', 'first-tie': 'First Tie', 'chess-with-dad': 'Chess with Dad', 'dads-tool-box': 'Dad\'s Toolbox',
    'dads-records': 'Dad\'s Record Player', 'old-car': 'Dad\'s Old Car', 'rowing-boat': 'Rowing with Dad', 'grill-apron': 'Grill Apron', 'super-dad': 'Super Dad', 'swimming-lesson': 'Swimming Lesson', 'sandcastle': 'Sandcastle with Dad', 'football-with-dad': 'Football with Dad',
    'dad-cap': 'Dad\'s Favourite Cap', 'glasses-and-book': 'Dad\'s Reading Glasses', 'bow-ties': 'Drawer of Bow Ties', 'number-one-medal': 'Number One Dad Medal', 'mowing-lawn': 'Mowing with Dad\'s Machine', 'train-set': 'Train Set on the Floor', 'snowman-with-dad': 'Snowman with Dad', 'hat-and-moustache': 'Grandpa\'s Hat and Moustache',
    'dad-socks': 'Striped Socks for Dad', 'high-five': 'High Five'}.items()}


def elephant_shower(p):
    p.rect((0, 0, 47, 47), LGRN); p.rect((0, 0, 47, 26), SKY); p.ell((1, 12, 24, 38), BLUE); p.circle(26, 17, 9, BLUE); p.ell((14, 9, 26, 27), NAVY); p.ell((16, 11, 24, 25), LPURP); p.tube([(33, 20), (39, 17), (39, 8), (34, 5)], BLUE, 4); [p.rect((x, 33, x + 5, 43), BLUE) for x in (3, 16)]; p.rect((28, 14, 29, 16), INK); p.poly([(29, 23), (35, 25), (29, 26)], WHT)
    p.ell((26, 32, 43, 43), LPURP); p.circle(40, 33, 5, LPURP); p.ell((32, 28, 39, 37), PINK); p.rect((28, 41, 31, 45), LPURP); p.rect((37, 41, 40, 45), LPURP); p.tube([(44, 34), (46, 38)], LPURP, 2); p.rect((42, 32, 42, 33), INK); [p.rect((x, y, x, y + 1), WHT) for x, y in ((31, 8), (28, 5), (34, 10), (44, 12), (46, 19), (43, 24), (36, 23), (46, 27), (31, 2), (38, 2))]


def gorilla_and_son(p):
    p.rect((0, 0, 47, 47), GRN); [leaf(p, x, y, a, b, LGRN) for x, y, a, b in ((0, 0, 12, 6), (47, 0, -12, 6), (0, 16, 8, 8), (47, 18, -8, 8))]; p.rrect((7, 18, 40, 47), 10, INK); p.circle(23, 14, 11, INK); p.ell((15, 9, 32, 24), GREY); p.ell((17, 15, 30, 25), LGREY); p.rect((18, 11, 20, 13), WHT); p.rect((27, 11, 29, 13), WHT); p.rect((19, 12, 20, 13), INK); p.rect((27, 12, 28, 13), INK); p.dots(((22, 18), (25, 18)), INK); p.rect((20, 21, 27, 21), INK)
    p.ell((14, 28, 33, 46), GREY); p.circle(23, 33, 6, BRN); p.ell((19, 30, 27, 38), TAN); p.dots(((21, 33), (25, 33)), INK); p.rect((22, 36, 24, 36), INK); p.ell((16, 38, 30, 47), BRN); p.tube([(9, 30), (11, 41), (20, 43)], INK, 6); p.tube([(38, 30), (36, 41), (27, 43)], INK, 6)


def fox_and_kit(p):
    p.rect((0, 0, 47, 47), TEAL); p.rect((0, 37, 47, 47), DGRN); p.ell((3, 20, 29, 45), ORG); p.tube([(5, 40), (1, 30), (4, 23)], ORG, 5); p.circle(4, 22, 2, WHT); p.poly([(10, 13), (34, 13), (22, 31)], ORG); p.poly([(10, 14), (10, 2), (18, 11)], ORG); p.poly([(34, 14), (34, 2), (26, 11)], ORG); p.poly([(12, 11), (12, 6), (15, 10)], INK); p.poly([(32, 11), (32, 6), (29, 10)], INK); p.poly([(11, 15), (20, 22), (22, 30)], WHT); p.poly([(33, 15), (24, 22), (22, 30)], WHT); p.rect((16, 15, 18, 17), INK); p.rect((26, 15, 28, 17), INK); p.circle(22, 30, 2, INK); p.ell((16, 32, 25, 45), WHT)
    p.ell((29, 33, 43, 46), RUST); p.poly([(28, 27), (45, 27), (37, 38)], RUST); p.poly([(28, 28), (28, 20), (34, 26)], RUST); p.poly([(45, 28), (45, 20), (39, 26)], RUST); p.rect((32, 28, 33, 29), INK); p.rect((40, 28, 41, 29), INK); p.circle(37, 37, 1, INK); p.ell((33, 40, 40, 46), WHT); p.sparks(((42, 7), (5, 7)), YEL)


def eagle_and_chick(p):
    p.rect((0, 0, 47, 47), SKY); cloud(p, 38, 9, WHT); p.rect((0, 38, 47, 47), BRN); [p.line([(x, 47), (x + 5, 38)], DBRN, 1) for x in range(-2, 48, 7)]; p.ell((2, 36, 45, 43), GOLD); [p.line([(x, 41), (x + 7, 37)], BRN, 1) for x in range(4, 42, 6)]; p.ell((5, 14, 27, 39), DBRN); p.poly([(5, 24), (1, 40), (13, 37)], DBRN); p.circle(21, 11, 8, WHT); p.poly([(13, 12), (29, 12), (30, 20), (11, 21)], WHT); p.poly([(27, 9), (36, 12), (34, 17), (28, 14)], YEL); p.rect((22, 9, 24, 11), INK); p.line([(20, 7), (26, 9)], INK, 1); p.ell((8, 22, 18, 37), BRN)
    p.ell((31, 26, 43, 39), LGREY); p.circle(35, 25, 5, LGREY); p.poly([(31, 21), (28, 25), (31, 27)], YEL); p.rect((33, 24, 34, 25), INK); p.rect((19, 37, 23, 39), YEL); p.rect((34, 20, 36, 20), WHT)


def dad_asleep(p):
    p.rect((0, 0, 47, 47), LBLUE); p.rect((0, 41, 47, 47), BRN); p.rrect((1, 17, 46, 39), 5, RED); p.rrect((0, 25, 8, 42), 3, DRED); p.rrect((39, 25, 47, 42), 3, DRED); p.rect((8, 31, 39, 38), DRED); head(p, 12, 23, 6, SKIN, INK, 'beard', mouth=None); p.rect((8, 22, 16, 23), SKIN); p.arc((7, 20, 11, 24), 0, 180, INK, 1); p.arc((13, 20, 17, 24), 0, 180, INK, 1); p.rrect((17, 25, 32, 34), 3, BLUE); p.rect((30, 27, 42, 33), NAVY); p.rect((42, 23, 45, 31), YEL); p.ell((19, 20, 31, 28), ORG); p.circle(20, 20, 3, ORG); p.poly([(17, 19), (17, 15), (20, 18)], ORG); p.poly([(23, 19), (23, 15), (20, 18)], ORG)
    [p.art(x, y, ('###', '..#', '.#.', '#..', '###') if k else ('##', '.#', '#.', '##'), PURP) for x, y, k in ((18, 8, 0), (24, 3, 1))]; p.rect((33, 3, 44, 12), WHT); p.rect((35, 5, 42, 10), LGRN)


def first_tie(p):
    p.rect((0, 0, 47, 47), LGRN); head(p, 11, 12, 6, SKIN, BRN, 'beard'); p.rrect((2, 19, 19, 50), 4, BLUE); p.poly([(8, 19), (14, 19), (11, 24)], WHT); p.poly([(10, 22), (12, 22), (14, 35), (11, 39), (8, 35)], RED); head(p, 36, 19, 6, SKIN, BRN); p.rrect((27, 26, 45, 50), 4, WHT); p.poly([(33, 26), (39, 26), (37, 30), (35, 30)], YEL); p.poly([(35, 30), (37, 30), (40, 43), (36, 47), (32, 43)], YEL); [p.line([(32, y + 3), (39, y)], ORG, 2) for y in (34, 40)]; p.line([(16, 25), (31, 30)], BLUE, 5); p.circle(32, 30, 2, SKIN); p.heart(21, 4, RED)


def chess_with_dad(p):
    p.rect((0, 0, 47, 47), TEAL); head(p, 9, 11, 5, SKIN, INK, 'beard'); p.rrect((1, 18, 17, 32), 3, PURP); head(p, 38, 14, 5, SKIN, INK); p.rrect((31, 20, 46, 32), 3, ORG); p.poly([(7, 30), (40, 30), (47, 43), (0, 43)], BRN)
    for j in range(4):
        for i in range(8): x0 = lambda v, k: 23.5 + (v - 4) * (3.6 + k * .45); y = 31 + j * 3; p.poly([(x0(i, j), y), (x0(i + 1, j), y), (x0(i + 1, j + 1), y + 3), (x0(i, j + 1), y + 3)], WHT if (i + j) % 2 else DBRN)
    for x, y, c in ((13, 31, INK), (21, 29, INK), (28, 35, CREAM), (36, 32, CREAM), (17, 37, INK)): p.rect((x - 1, y - 4, x + 1, y + 2), c); p.circle(x, y - 6, 1, c); p.rect((x - 2, y + 2, x + 2, y + 3), c)
    p.rect((0, 43, 47, 47), DBRN); p.line([(15, 22), (21, 23)], PURP, 3); p.rect((21, 22, 22, 24), SKIN)


def dads_tool_box(p):
    p.rect((0, 0, 47, 47), YEL); p.rect((0, 42, 47, 47), BRN); p.line([(10, 21), (10, 7)], BRN, 2); p.rect((5, 4, 15, 8), GREY); p.line([(20, 22), (20, 12)], LGREY, 2); p.rrect((18, 2, 22, 12), 1, ORG); p.line([(29, 22), (29, 9)], GREY, 3); ring(p, 29, 6, 4, GREY, 2); p.rect((28, 1, 30, 4), YEL); p.poly([(36, 21), (44, 7), (41, 5), (34, 19)], LGREY); p.rrect((34, 14, 40, 22), 1, GRN); p.rrect((3, 20, 44, 43), 2, RED); p.rect((3, 20, 44, 24), DRED); p.rect((16, 27, 31, 30), LGREY); p.rect((19, 24, 28, 27), LGREY); p.rect((21, 25, 26, 27), RED); p.txt(17, 33, 'DAD', WHT); p.rect((6, 26, 9, 30), GREY); p.rect((38, 26, 41, 30), GREY)


def dads_records(p):
    p.rect((0, 0, 47, 47), ORG); p.rrect((2, 11, 45, 43), 2, BRN); p.rect((2, 39, 45, 43), DBRN); p.circle(19, 25, 13, INK); [p.arc((19 - k, 25 - k, 19 + k, 25 + k), 20, 70, GREY, 1) for k in (7, 10)]; [p.arc((19 - k, 25 - k, 19 + k, 25 + k), 200, 250, GREY, 1) for k in (7, 10)]; p.circle(19, 25, 4, RED); p.circle(19, 25, 1, WHT); p.circle(39, 16, 3, LGREY); p.tube([(39, 16), (39, 29), (29, 33)], LGREY, 2); p.rect((26, 31, 30, 35), WHT); p.circle(40, 35, 2, GOLD); p.rect((5, 43, 9, 46), INK); p.rect((38, 43, 42, 46), INK); [p.art(x, y, ('.##', '.#.', '##.', '##.'), TEAL) for x, y in ((6, 3), (40, 4))]; p.art(22, 2, ('.###', '.#.#', '.#.#', '##.#', '##.#'), TEAL)


def old_car(p):
    p.rect((0, 0, 47, 47), SKY); sun(p, 40, 7, 4, YEL); p.ell((-10, 21, 30, 60), LGRN); p.ell((20, 25, 60, 60), GRN); p.rect((0, 37, 47, 47), GREY); [p.rect((x, 43, x + 5, 44), WHT) for x in range(1, 48, 11)]; p.poly([(12, 24), (16, 13), (32, 13), (35, 24)], RED); p.rect((11, 12, 33, 14), CREAM); p.rect((17, 16, 23, 23), LBLUE); p.rect((26, 16, 32, 23), LBLUE); p.rrect((3, 24, 45, 36), 4, RED); p.rect((4, 30, 45, 31), CREAM); p.circle(43, 27, 2, YEL); p.circle(19, 20, 2, SKIN); p.circle(28, 21, 2, SKIN); p.rect((17, 17, 21, 18), BRN); p.rect((26, 18, 30, 19), BRN)
    for x in (12, 35): p.circle(x, 36, 6, INK); p.circle(x, 36, 3, CREAM); p.circle(x, 36, 1, RED)


def rowing_boat(p):
    p.rect((0, 0, 47, 47), LBLUE); p.poly([(0, 21), (12, 7), (24, 21)], GRN); p.poly([(16, 21), (33, 4), (47, 20), (47, 22)], DGRN); p.rect((0, 21, 47, 47), TEAL); head(p, 15, 15, 4, SKIN, BRN, 'beard', hat=YEL); p.rrect((10, 20, 20, 30), 2, RED); head(p, 32, 19, 3, SKIN, BRN); p.rrect((28, 23, 36, 30), 2, ORG); p.line([(4, 41), (19, 24)], BRN, 2); p.poly([(1, 39), (6, 42), (2, 46)], BRN); p.line([(14, 23), (19, 25)], RED, 2); p.poly([(3, 29), (45, 29), (38, 39), (11, 39)], WHT); p.rect((3, 29, 45, 31), NAVY); p.line([(28, 31), (43, 43)], BRN, 2); p.poly([(40, 40), (46, 43), (43, 46)], BRN); [p.rect((x, y, x + 6, y), SKY) for x, y in ((12, 43), (24, 45), (40, 25), (1, 25), (26, 41))]


def grill_apron(p):
    p.rect((0, 0, 47, 47), LGRN); p.rect((0, 3, 47, 5), BRN); p.tube([(17, 15), (18, 5), (29, 5), (30, 15)], WHT, 1); p.poly([(15, 13), (32, 13), (33, 23), (41, 27), (39, 46), (8, 46), (6, 27), (14, 23)], NAVY); p.rect((15, 13, 32, 15), WHT); p.line([(7, 28), (1, 34)], WHT, 1); p.line([(40, 28), (46, 34)], WHT, 1); p.txt(18, 18, 'DAD', YEL); p.rect((13, 32, 34, 43), RED); p.rect((13, 32, 34, 33), WHT); p.line([(20, 34), (20, 24)], LGREY, 2); p.rect((17, 23, 23, 29), LGREY); p.rect((19, 24, 19, 28), NAVY); p.rect((21, 24, 21, 28), NAVY); p.line([(28, 34), (28, 26)], LGREY, 1); [p.rect((x, 24, x, 28), LGREY) for x in (26, 28, 30)]; p.rect((26, 28, 30, 29), LGREY); drop(p, 23, 38, 2, YEL)


def super_dad(p):
    p.rect((0, 0, 47, 47), SKY); [p.rect((x, y, x + 7, 47), PURP) for x, y in ((0, 33), (16, 36), (32, 31), (40, 37))]; [p.rect((x, y, x + 8, 47), DPURP) for x, y in ((8, 38), (24, 40))]; [p.rect((x, y, x + 1, y + 1), YEL) for x, y in ((2, 36), (5, 40), (18, 39), (35, 35), (35, 41), (43, 41), (11, 42), (27, 43))]; p.poly([(18, 15), (29, 18), (6, 37), (0, 27), (8, 24)], RED); p.line([(27, 18), (12, 31)], BLUE, 8); p.line([(14, 29), (6, 39)], BLUE, 4); p.line([(17, 32), (10, 42)], BLUE, 4); p.line([(8, 36), (5, 40)], RED, 4); p.line([(12, 39), (9, 43)], RED, 4); head(p, 32, 13, 5, SKIN, INK, 'beard'); p.line([(28, 18), (41, 8)], BLUE, 4); p.circle(43, 6, 2, SKIN); p.rect((28, 12, 36, 13), RED); p.rect((30, 12, 30, 13), WHT); p.rect((34, 12, 34, 13), WHT); p.circle(23, 22, 2, YEL); cloud(p, 9, 10, WHT)


def swimming_lesson(p):
    p.rect((0, 0, 47, 47), SKY); p.rect((0, 0, 47, 12), CREAM); [p.rect((x, 0, x, 12), TAN) for x in range(5, 48, 8)]; p.rect((0, 12, 47, 14), BLUE); [p.arc((x, y, x + 9, y + 5), 180, 360, WHT, 1) for y, o in ((38, 0), (43, 5)) for x in range(-4 + o, 48, 12)]; head(p, 14, 14, 6, TAN, INK, 'beard'); p.rrect((5, 21, 22, 36), 4, TAN); p.line([(20, 24), (30, 30)], TAN, 4); head(p, 37, 20, 5, TAN, INK); p.rect((32, 15, 42, 18), RED); p.ell((27, 26, 47, 34), ORG); p.ell((31, 27, 43, 32), TAN); [p.rect((x, 26, x + 2, 33), WHT) for x in (28, 44)]; p.rect((0, 34, 47, 36), LBLUE); p.rect((0, 36, 24, 37), LBLUE)


def sandcastle(p):
    p.rect((0, 0, 47, 47), SKY); p.rect((0, 17, 47, 24), BLUE); p.rect((0, 24, 47, 47), YEL); sun(p, 7, 7, 4, ORG); [p.rect((x, 21, x + 4, 21), WHT) for x in (3, 18, 40)]; p.rect((15, 27, 34, 42), GOLD); [p.rect((a, y, a + 7, 42), GOLD) for a, y in ((11, 21), (30, 21), (20, 15))]; [p.rect((a + k, y - 2, a + k + 1, y), GOLD) for a, y in ((11, 21), (30, 21), (20, 15)) for k in (0, 3, 6)]; p.chord((20, 32, 28, 50), 180, 360, BRN); p.rect((20, 41, 28, 42), BRN); p.rect((23, 20, 24, 23), BRN); p.line([(24, 13), (24, 5)], BRN, 1); p.poly([(25, 5), (32, 7), (25, 10)], RED)
    head(p, 5, 30, 4, SKIN, INK, 'beard'); p.rrect((0, 35, 10, 46), 2, TEAL); head(p, 42, 33, 3, SKIN, INK, hat=RED); p.rrect((37, 37, 47, 46), 2, PURP); p.rect((15, 43, 20, 47), RED); p.rect((28, 44, 35, 45), GREY)


def football_with_dad(p):
    p.rect((0, 0, 47, 47), SKY); p.rect((0, 27, 47, 47), LGRN); p.rect((27, 7, 47, 8), WHT); p.rect((27, 7, 28, 30), WHT); [p.line([(x, 9), (x, 30)], LBLUE, 1) for x in range(31, 48, 4)]; [p.line([(29, y), (47, y)], LBLUE, 1) for y in range(12, 30, 4)]; head(p, 37, 14, 5, SKIN, BRN, 'beard'); p.rrect((31, 20, 43, 31), 2, ORG); p.line([(32, 22), (28, 15)], ORG, 3); p.line([(42, 22), (46, 15)], ORG, 3); p.rect((33, 31, 36, 38), NAVY); p.rect((38, 31, 41, 38), NAVY); head(p, 10, 20, 4, SKIN, BRN); p.rrect((5, 25, 15, 34), 2, RED); p.line([(8, 34), (6, 43)], NAVY, 3); p.line([(12, 34), (18, 40)], NAVY, 3); p.circle(23, 39, 4, WHT); p.circle(23, 39, 1, INK); p.dots(((20, 37), (26, 37), (21, 42), (25, 42)), INK); p.rect((0, 45, 47, 47), GRN)


def dad_cap(p):
    p.rect((0, 0, 47, 47), ORG); p.rect((0, 34, 47, 47), BRN); p.rect((0, 34, 47, 35), DBRN); p.chord((7, 7, 37, 47), 180, 360, BLUE); p.rect((7, 26, 37, 31), BLUE); p.poly([(28, 26), (37, 26), (46, 31), (45, 34), (27, 32)], NAVY); p.ell((20, 26, 46, 34), NAVY); p.rect((7, 30, 26, 32), NAVY); p.line([(22, 7), (22, 26)], NAVY, 1); p.circle(22, 7, 2, YEL); p.rect((13, 14, 30, 25), WHT); p.txt(16, 17, 'DAD', RED); p.ell((8, 38, 24, 46), GOLD); p.ell((11, 40, 21, 45), YEL); p.rect((31, 40, 43, 42), GREY); p.circle(31, 41, 3, GREY); p.circle(31, 41, 1, BRN)


def glasses_and_book(p):
    p.rect((0, 0, 47, 47), DGRN); p.poly([(2, 10), (22, 7), (24, 9), (26, 7), (45, 10), (45, 42), (24, 44), (2, 42)], RED); p.poly([(4, 9), (22, 7), (24, 10), (24, 41), (4, 40)], CREAM); p.poly([(26, 7), (43, 9), (43, 40), (24, 41), (24, 10)], WHT); [p.rect((7, y, 20, y), TAN) for y in range(12, 38, 4)]; [p.rect((28, y, 40, y), GREY) for y in range(12, 38, 4)]; ring(p, 15, 28, 8, INK, 2); ring(p, 33, 28, 8, INK, 2); p.circle(15, 28, 6, LBLUE); p.circle(33, 28, 6, LBLUE); p.rect((22, 26, 26, 28), INK); p.line([(7, 26), (2, 19)], INK, 2); p.line([(41, 26), (46, 19)], INK, 2); [p.line([(x, 30), (x + 5, 25)], WHT, 2) for x in (12, 30)]; p.rect((37, 3, 40, 10), YEL)


def bow_ties(p):
    p.rect((0, 0, 47, 47), BRN); p.rect((2, 2, 45, 45), DBRN); cs = ((RED, WHT), (BLUE, YEL), (GRN, CREAM), (PURP, ORG), (YEL, RED), (TEAL, WHT))
    for k, (c, d) in enumerate(cs): x, y = 3 + k % 2 * 22, 3 + k // 2 * 14; p.rect((x, y, x + 19, y + 12), TAN); cx, cy = x + 9, y + 6; p.poly([(cx, cy), (x + 1, y + 1), (x + 1, y + 11)], c); p.poly([(cx + 1, cy), (x + 18, y + 1), (x + 18, y + 11)], c); p.rect((cx - 1, cy - 2, cx + 2, cy + 2), d); [p.dot(a, b, d) for a, b in ((x + 3, cy - 2), (x + 3, cy + 2), (x + 5, cy), (x + 16, cy - 2), (x + 16, cy + 2), (x + 14, cy))]


def number_one_medal(p):
    p.rect((0, 0, 47, 47), TEAL); p.poly([(8, 0), (19, 0), (27, 20), (19, 22)], RED); p.poly([(39, 0), (28, 0), (20, 20), (28, 22)], BLUE); p.poly([(11, 0), (15, 0), (23, 20), (20, 21)], WHT); p.poly([(36, 0), (32, 0), (24, 20), (27, 21)], WHT); p.circle(23, 31, 14, GOLD); p.circle(23, 31, 11, YEL); p.rect((22, 22, 25, 33), RED); p.rect((20, 24, 22, 25), RED); p.rect((20, 32, 27, 33), RED); p.txt(18, 35, 'DAD', RED); p.sparks(((5, 17), (42, 17), (5, 42), (42, 42)), WHT)


def mowing_lawn(p):
    p.rect((0, 0, 47, 47), SKY); cloud(p, 37, 7, WHT); p.rect((0, 21, 47, 47), LGRN); [p.poly([(x, 33), (x + 2, 25), (x + 4, 33)], GRN) for x in range(31, 48, 4)]; p.rect((31, 31, 47, 36), GRN); [p.rect((x, 12, x + 4, 24), WHT) for x in range(0, 48, 7)]; p.rect((0, 16, 47, 17), WHT); head(p, 9, 12, 4, SKIN, BRN, 'beard', hat=ORG); p.rrect((4, 17, 14, 29), 2, RED); p.rect((5, 29, 8, 39), BLUE); p.rect((10, 29, 13, 39), BLUE); p.rect((4, 38, 8, 40), INK); p.rect((10, 38, 14, 40), INK); p.line([(12, 20), (19, 24)], RED, 2); p.line([(18, 23), (25, 35)], INK, 1); p.rrect((21, 31, 34, 38), 1, YEL); p.rect((25, 28, 30, 31), INK); p.circle(23, 39, 3, INK); p.circle(33, 39, 2, INK); p.circle(23, 39, 1, WHT); p.dots(((37, 27), (40, 22), (36, 20)), GRN)


def train_set(p):
    p.rect((0, 0, 47, 47), ORG); boards(p, 0, TAN, BRN, 8); p.ell((2, 6, 45, 42), BRN); p.ell((7, 11, 40, 37), TAN); [p.line([at(23.5, 24, a, 17, .84), at(23.5, 24, a, 21, .84)], GREY, 1) for a in range(0, 360, 15)]; p.arc((4, 8, 43, 40), 0, 360, GREY, 1)
    for x, y, c, d in ((14, 7, RED, YEL), (24, 6, BLUE, WHT), (34, 9, GRN, YEL)): p.rrect((x - 4, y - 4, x + 4, y + 4), 1, c); p.rect((x - 2, y - 2, x + 2, y), d); p.circle(x - 2, y + 5, 1, INK); p.circle(x + 2, y + 5, 1, INK)
    tree(p, 15, 31, 12, GRN, BRN); p.rect((25, 23, 33, 31), WHT); p.poly([(23, 23), (35, 23), (29, 16)], RED); p.rect((28, 26, 30, 31), BLUE); p.rect((8, 2, 10, 5), INK)


def snowman_with_dad(p):
    p.rect((0, 0, 47, 47), BLUE); [p.dot(x, y, WHT) for x, y in ((4, 5), (13, 3), (34, 4), (43, 9), (3, 17), (44, 20), (37, 13), (10, 12), (16, 18))]; p.rect((0, 38, 47, 47), WHT); p.circle(24, 34, 9, WHT); p.circle(24, 21, 7, WHT); p.rect((19, 7, 29, 15), INK); p.rect((16, 14, 32, 15), INK); p.rect((19, 12, 29, 13), RED); p.dots(((21, 19), (27, 19)), INK); p.rect((21, 19, 22, 20), INK); p.rect((26, 19, 27, 20), INK); p.poly([(24, 21), (24, 23), (30, 23)], ORG); p.rect((18, 26, 30, 28), RED); [p.rect((24, y, 25, y + 1), INK) for y in (31, 35)]
    head(p, 7, 24, 4, SKIN, BRN, 'beard', hat=GRN); p.rrect((2, 29, 12, 39), 2, ORG); p.rect((3, 39, 5, 44), NAVY); p.rect((9, 39, 11, 44), NAVY); p.line([(11, 31), (16, 28)], ORG, 2); head(p, 41, 29, 3, SKIN, BRN, hat=YEL); p.rrect((37, 33, 45, 41), 2, PURP); p.rect((38, 41, 40, 44), NAVY); p.rect((42, 41, 44, 44), NAVY); p.line([(38, 35), (33, 33)], PURP, 2)


def hat_and_moustache(p):
    p.rect((0, 0, 47, 47), CREAM); [p.rect((x, 0, x + 3, 47), YEL) for x in range(0, 48, 8)]; p.ell((2, 17, 45, 26), BRN); p.poly([(12, 21), (14, 5), (22, 7), (33, 5), (36, 21)], BRN); p.rect((12, 16, 36, 20), RED); ring(p, 15, 31, 5, INK, 1); ring(p, 32, 31, 5, INK, 1); p.circle(15, 31, 3, LBLUE); p.circle(32, 31, 3, LBLUE); p.rect((20, 30, 27, 31), INK); p.ell((11, 37, 24, 44), GREY); p.ell((23, 37, 36, 44), GREY); p.poly([(12, 40), (5, 36), (8, 43), (15, 44)], GREY); p.poly([(35, 40), (42, 36), (39, 43), (32, 44)], GREY)


def dad_socks(p):
    p.rect((0, 0, 47, 47), LGREY); p.rrect((2, 2, 45, 45), 3, NAVY)
    for x in (6, 25):
        for k in range(10): p.rect((x, 5 + k * 3, x + 8, 7 + k * 3), (RED, WHT, TEAL, WHT)[k % 4])
        p.rrect((x, 29, x + 16, 41), 4, RED); p.rect((x, 29, x + 8, 34), RED); p.rect((x, 5, x + 8, 9), YEL); p.rrect((x + 12, 30, x + 16, 41), 2, YEL); p.rect((x, 35, x + 2, 39), YEL)


def high_five(p):
    p.rect((0, 0, 47, 47), YEL); [p.poly([(23, 20), at(23, 20, a - 5, 45), at(23, 20, a + 5, 45)], ORG) for a in range(15, 375, 30)]; p.poly([(0, 47), (0, 33), (10, 27), (17, 37), (8, 47)], BLUE); p.rrect((7, 13, 21, 34), 4, TAN); [p.rrect((x, y, x + 3, 24), 1, TAN) for x, y in ((6, 6), (10, 3), (14, 3), (18, 6))]; [p.line([(x, 8), (x, 18)], BRN, 1) for x in (10, 14, 18)]; p.line([(7, 28), (4, 20)], TAN, 4)
    p.poly([(47, 47), (47, 38), (40, 33), (33, 39), (39, 47)], RED); p.rrect((27, 21, 38, 37), 3, SKIN); [p.rrect((x, y, x + 2, 28), 1, SKIN) for x, y in ((26, 16), (29, 14), (32, 14), (35, 17))]; [p.line([(x, 18), (x, 25)], BRN, 1) for x in (29, 32, 35)]; p.line([(38, 33), (41, 26)], SKIN, 3); p.line([(23, 1), (23, 8)], RED, 2); p.line([(30, 3), (27, 9)], RED, 2); p.line([(24, 40), (24, 46)], RED, 2)


BACK = {k[len(P):]: SKY for k in NAMES}

if __name__ == '__main__': run(NAMES, BACK, globals(), 'fathers-day', P)

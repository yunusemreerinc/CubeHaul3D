"""Draws the Commute theme's levels (LevelSources/commute), one pixel per cube.

Twenty-four things of public transport, each on a 48 x 48 board: a turnstile, a transit card, a hand strap, an escalator, a
metro map, a ferry pier, a stop button, passing the fare in a shared taxi, someone asleep by the window and the like.

All of them are this project's own: drawn from simple shapes only (no outside artwork, no brand, logo or real line's
name); the levels are played by measured difficulty, not in this order.

Colours too close together merge into one when a picture is made into a level, so the script stops if any two colours
of a picture are nearer than MIN_DISTANCE (RGB). The drawing tools are the Mother's Day and Street themes'.

    python3 Tools/level-art/draw_commute.py LevelSources/commute

Needs Pillow.
"""
import math, os, sys

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from draw_mothers_day import Pic, CREAM, close_pairs
from draw_birthday import (RED, DRED, PINK, GOLD, YEL, GRN, DGRN, LGRN, BRN, DBRN, TAN, SKY, BLUE, NAVY, LBLUE, PURP,
                           LPURP, TEAL, GREY, DGREY, LGREY, INK, WHT, ORG)
from draw_street import FONT, text, ground, skyline

NAMES = {'turnstile': 'Turnstile', 'transit-card': 'Transit Card', 'card-top-up-machine': 'Card Top-Up Machine', 'hand-strap': 'Hand Strap',
         'escalator': 'Escalator', 'train-platform': 'Train Platform', 'metro-map': 'Metro Map', 'pier': 'Pier', 'transit-token': 'Transit Token',
         'bike-share-dock': 'Bike Share Dock', 'priority-seat': 'Priority Seat', 'stop-request-button': 'Stop Request Button',
         'route-number-sign': 'Route Number Sign', 'platform-screen-door': 'Platform Screen Door', 'tactile-paving': 'Tactile Paving',
         'emergency-brake-handle': 'Emergency Brake Handle', 'emergency-hammer': 'Emergency Hammer', 'door-open-button': 'Door Open Button',
         'passing-the-fare': 'Passing the Fare', 'standing-passengers': 'Standing Passengers', 'sleeping-passenger': 'Sleeping Passenger',
         'timetable': 'Timetable', 'bus-luggage-hold': 'Bus Luggage Hold', 'bus-host-service': 'Bus Host Service'}
ORDER = list(NAMES)
FONT.update({'C': ('###', '#..', '#..', '#..', '###'), 'L': ('#..', '#..', '#..', '#..', '###'), 'U': ('#.#', '#.#', '#.#', '#.#', '###'),
             'Z': ('###', '..#', '.#.', '#..', '###'), '0': ('###', '#.#', '#.#', '#.#', '###'), '2': ('###', '..#', '###', '#..', '###'),
             '3': ('###', '..#', '.##', '..#', '###'), '4': ('#.#', '#.#', '###', '..#', '..#'), '5': ('###', '#..', '###', '..#', '###'),
             '7': ('###', '..#', '..#', '.#.', '.#.'), '8': ('###', '#.#', '###', '#.#', '###')})
BUS = ('.#########.', '###########', '#..#..#..##', '#..#..#..##', '###########', '###########', '.##.....##.')
WALKER = ('.##.', '.##.', '....', '####', '####', '####', '.##.', '.##.', '.##.')


def face(p, x, y, skin, hair, r=4, eyes=INK):                              # a head from the front, hair on it
    p.circle(x, y, r, skin); p.chord((x - r - 1, y - r - 1, x + r + 1, y + r), 180, 360, hair)
    if eyes: p.dot(x - 2, y + 1, eyes); p.dot(x + 2, y + 1, eyes)


def bag(p, x, y, w, h, c, band):                                           # a suitcase, its foot at y
    p.rrect((x, y - h, x + w, y), 1, c); p.rect((x + w // 2 - 1, y - h - 2, x + w // 2 + 1, y - h - 1), INK)
    p.rect((x + 2, y - h, x + 2, y), band); p.rect((x + w - 2, y - h, x + w - 2, y), band)


def turnstile(p):
    for y in range(6, 36, 7): p.rect((0, y, 47, y), SKY)
    for x in range(5, 48, 12): p.rect((x, 0, x, 36), SKY)
    p.rect((0, 37, 47, 47), LGREY); p.rect((0, 37, 47, 37), GREY)
    p.rect((23, 0, 24, 2), DGREY); p.rrect((15, 3, 32, 14), 2, BLUE); p.big(21, 6, FONT['M'], WHT, 1); p.rect((17, 8, 19, 8), WHT); p.rect((27, 8, 30, 8), WHT)
    for x in (0, 33):
        p.rrect((x, 19, x + 14, 45), 2, DGREY); p.rect((x + 1, 19, x + 13, 21), GREY); p.rect((x, 44, x + 14, 46), INK)
    p.rect((3, 24, 11, 32), INK); p.big(4, 25, ('...#...', '...##..', '######.', '#######', '######.', '...##..', '...#...'), GRN, 1)
    p.rect((36, 24, 44, 32), INK); p.big(37, 25, ('##...##', '###.###', '.#####.', '..###..', '.#####.', '###.###', '##...##'), RED, 1)
    p.rect((3, 36, 11, 40), YEL); p.rect((36, 36, 44, 40), YEL)
    p.line([(17, 28), (31, 28)], WHT, 3); p.line([(17, 28), (24, 41)], WHT, 3); p.line([(17, 28), (20, 17)], WHT, 3); p.circle(17, 28, 3, ORG)   # the three arms


def transit_card(p):
    p.poly([(12, 4), (45, 10), (41, 32), (8, 26)], ORG); p.poly([(12, 7), (45, 13), (44, 17), (11, 11)], INK)   # a second card behind
    p.rrect((3, 15, 42, 42), 3, BLUE); p.poly([(3, 34), (14, 29), (28, 35), (42, 28), (42, 39), (39, 42), (6, 42), (3, 39)], SKY); p.poly([(3, 38), (15, 34), (28, 39), (42, 34), (42, 39), (39, 42), (6, 42), (3, 39)], WHT)
    p.big(6, 18, BUS, WHT, 1)
    for r in (3, 6, 9): p.arc((31 - r, 23 - r, 31 + r, 23 + r), 310, 50, WHT)
    p.rect((22, 19, 29, 25), GOLD); p.rect((25, 19, 25, 25), BRN); p.rect((22, 22, 29, 22), BRN)
    text(p, 6, 27, '34', YEL)


def card_top_up_machine(p):
    p.rect((0, 41, 47, 47), LGREY)
    p.rect((8, 9, 39, 47), TEAL); p.rect((8, 42, 39, 47), NAVY); p.rect((6, 0, 41, 10), YEL); p.rrect((12, 2, 21, 8), 1, BLUE); p.rect((13, 4, 20, 5), WHT); p.rect((29, 2, 30, 8), NAVY); p.rect((26, 4, 33, 6), NAVY)
    p.rect((10, 13, 30, 26), WHT); text(p, 12, 15, '20', NAVY); p.rect((22, 17, 26, 17), GRN); p.rect((24, 15, 24, 19), GRN)
    p.rect((12, 22, 18, 24), GRN); p.rect((22, 22, 28, 24), RED)
    p.rect((33, 13, 37, 18), YEL); p.rect((34, 22, 36, 26), NAVY)         # coins go here
    p.rect((10, 30, 23, 32), NAVY); p.rect((12, 32, 21, 37), GRN); p.circle(17, 35, 1, WHT)   # a note goes in
    p.rect((26, 30, 37, 32), NAVY); p.rrect((28, 32, 35, 38), 1, BLUE); p.rect((28, 34, 35, 34), WHT)   # and here waits the card


def hand_strap(p):
    p.rrect((3, 14, 44, 41), 3, LBLUE); skyline(p, 41, LPURP, WHT, ((3, 12), (12, 18), (20, 9), (28, 15), (37, 11))); p.rect((45, 14, 47, 47), LGREY); p.rect((0, 42, 47, 47), LGREY)
    p.rect((0, 3, 47, 6), YEL); p.rect((0, 6, 47, 6), GOLD)
    for x in (8, 24, 40):
        p.rect((x - 2, 2, x + 2, 8), DGREY); p.rect((x - 1, 9, x + 1, 17), INK)
        p.poly([(x, 16), (x - 7, 29), (x + 7, 29)], ORG if x != 24 else RED); p.poly([(x, 20), (x - 3, 26), (x + 3, 26)], LBLUE)
    p.poly([(19, 32), (29, 32), (32, 47), (18, 47)], BLUE); p.rect((18, 40, 31, 41), WHT)   # an arm reaches up
    p.rrect((17, 24, 31, 34), 3, TAN)
    for x in (20, 24, 28): p.rect((x, 24, x, 30), BRN)
    p.line([(17, 31), (21, 34)], BRN)


def escalator(p):
    p.poly([(0, 40), (47, 4), (47, 0), (0, 0)], CREAM)
    for x in range(4, 48, 9): p.line([(x, 0), (x, max(0, 36 - round(x * .77)))], TAN)
    p.poly([(0, 47), (0, 40), (8, 40), (40, 14), (47, 14), (47, 47)], DGREY)
    for i in range(8):                                                     # the steps
        x, y = 4 + i * 5, 40 - i * 4
        p.rect((x, y - 1, x + 5, y + 3), GREY); p.rect((x, y - 1, x + 5, y - 1), YEL)
    p.poly([(0, 47), (0, 44), (10, 44), (42, 19), (47, 19), (47, 47)], LGREY)
    p.line([(0, 43), (10, 43), (42, 18), (47, 18)], INK, 3)
    p.rrect((17, 14, 24, 25), 1, TEAL); p.rect((18, 25, 23, 31), NAVY); face(p, 21, 10, TAN, DBRN); p.line([(18, 17), (15, 25)], TEAL, 2)   # one stands
    p.rrect((31, 6, 37, 16), 1, RED); p.rect((32, 16, 36, 20), BLUE); face(p, 34, 3, BRN, INK, 3)
    p.circle(34, 39, 6, GRN); p.poly([(34, 34), (30, 39), (38, 39)], WHT); p.rect((33, 39, 35, 43), WHT)   # going up


def train_platform(p):
    p.rect((0, 0, 47, 6), DGREY); p.rect((0, 5, 47, 6), GREY); p.rect((3, 6, 5, 8), DGREY)
    p.rect((0, 38, 30, 47), BRN)
    for x in (2, 8, 14, 20, 26): p.poly([(x, 40), (x + 2, 40), (x + 2, 47), (x - 1, 47)], DBRN)
    p.line([(7, 38), (4, 47)], LGREY, 2); p.line([(22, 38), (25, 47)], LGREY, 2)
    p.rrect((2, 9, 27, 39), 4, RED); p.rrect((5, 13, 24, 24), 2, INK); p.poly([(7, 22), (13, 14), (17, 14), (11, 22)], SKY); p.rect((10, 10, 19, 11), YEL)   # the train comes in
    p.rect((2, 27, 27, 30), WHT); p.circle(6, 34, 2, YEL); p.circle(23, 34, 2, YEL); p.rect((11, 33, 18, 38), DGREY); p.rect((2, 38, 27, 39), INK)
    p.poly([(30, 34), (47, 34), (47, 47), (30, 47)], LGREY); p.rect((30, 34, 47, 36), YEL); p.rect((30, 37, 31, 47), GREY)
    p.rrect((36, 21, 42, 31), 1, BLUE); p.rect((36, 31, 38, 39), NAVY); p.rect((40, 31, 42, 39), NAVY); face(p, 39, 17, TAN, DBRN); bag(p, 43, 40, 4, 7, ORG, YEL)
    p.rect((38, 6, 39, 7), DGREY); p.rect((31, 7, 46, 11), BLUE); p.rect((33, 9, 40, 9), WHT); p.poly([(42, 8), (44, 9), (42, 10)], WHT)


def metro_map(p):
    p.rect((0, 0, 47, 47), DGREY); p.rect((2, 2, 45, 45), WHT)
    p.poly([(2, 30), (14, 26), (24, 33), (36, 28), (45, 31), (45, 37), (36, 34), (24, 39), (14, 32), (2, 36)], SKY)   # the river
    for pts, c in (([(6, 7), (16, 7), (30, 21), (30, 41)], RED), ([(41, 7), (34, 7), (12, 29), (12, 41)], BLUE), ([(5, 18), (42, 18)], GRN), ([(5, 40), (20, 40), (40, 20), (40, 12)], ORG)): p.line(pts, c, 3)
    for x, y in ((7, 7), (16, 7), (30, 28), (30, 40), (40, 7), (12, 40), (12, 31), (6, 18), (41, 27), (15, 18), (35, 25)):
        if (x, y) not in ((41, 27), (15, 18)): p.circle(x, y, 1, INK); p.dot(x, y, WHT)
    for x, y in ((23, 18), (27, 18), (40, 18), (30, 30)): p.rrect((x - 2, y - 2, x + 2, y + 2), 1, INK); p.rect((x - 1, y - 1, x + 1, y + 1), WHT)
    p.rect((33, 36, 44, 44), YEL)
    for y, c in ((38, RED), (40, BLUE), (42, GRN)): p.rect((35, y, 37, y), c); p.rect((39, y, 42, y), INK)
    p.poly([(19, 9), (27, 9), (23, 15)], PURP); p.circle(23, 8, 3, PURP); p.dot(23, 8, WHT); p.rect((23, 7, 23, 8), WHT)   # you are here


def pier(p):
    p.circle(8, 7, 4, YEL); skyline(p, 20, LPURP, None, ((0, 4), (9, 7), (15, 3), (28, 6), (36, 9), (42, 5)))
    p.rect((0, 21, 47, 47), BLUE)
    for x, y in ((2, 25), (30, 33), (38, 38), (3, 44), (34, 45), (42, 27)): p.rect((x, y, x + 5, y), SKY)
    p.poly([(16, 23), (47, 23), (47, 31), (21, 31)], WHT); p.poly([(18, 28), (47, 28), (47, 31), (21, 31)], RED); p.rect((23, 17, 47, 22), WHT); p.rect((29, 12, 41, 16), WHT); p.rect((36, 5, 41, 11), ORG); p.rect((36, 5, 41, 6), INK)   # the ferry
    for x in range(25, 47, 5): p.rect((x, 18, x + 2, 20), INK)
    p.rect((31, 13, 34, 14), INK); p.line([(42, 3), (47, 1)], LGREY, 2)
    p.poly([(0, 35), (24, 35), (31, 42), (0, 42)], TAN); p.rect((0, 42, 31, 43), BRN)
    for x in range(3, 24, 5): p.line([(x, 35), (x + 2, 42)], BRN)
    for x in (2, 13, 24): p.rect((x, 43, x + 2, 47), DBRN)
    p.rect((22, 30, 24, 36), DBRN); p.rect((22, 29, 24, 30), YEL)
    p.rect((1, 22, 14, 35), TEAL); p.poly([(-1, 22), (3, 16), (12, 16), (16, 22)], DGRN); p.rect((3, 26, 6, 30), YEL); p.rect((9, 26, 12, 35), DBRN)   # the ticket house
    p.line([(17, 9), (20, 11), (23, 9)], INK); p.line([(24, 4), (26, 6), (28, 4)], INK)


def transit_token(p):
    for x, y, r in ((9, 37, 8), (40, 9, 7)): p.circle(x, y, r, BRN); p.circle(x, y, r - 1, ORG); p.circle(x, y, r - 4, BRN)
    p.circle(25, 25, 20, BRN); p.circle(24, 23, 20, YEL); p.circle(24, 23, 18, GOLD); p.circle(24, 23, 15, BRN); p.circle(24, 23, 14, GOLD)
    for i in range(8):
        a = i * math.pi / 4 + .39; x, y = round(24 + 16.5 * math.cos(a)), round(23 + 16.5 * math.sin(a)); p.rect((x, y, x + 1, y + 1), YEL)
    p.big(13, 13, BUS, BRN, 2); p.rect((13, 27, 34, 28), YEL); p.rect((17, 31, 30, 32), BRN)
    p.line([(8, 16), (12, 10), (17, 6)], WHT, 2)
    for x, y in ((4, 5), (43, 41), (4, 22), (31, 46)): p.big(x - 1, y - 1, ('.#.', '###', '.#.'), WHT, 1)


def bike_share_dock(p):
    skyline(p, 34, LBLUE); p.circle(44, 28, 7, GRN); ground(p, 35)
    p.rrect((1, 3, 13, 42), 1, BLUE); p.rect((3, 5, 11, 14), WHT); p.circle(5, 11, 1, BLUE); p.circle(9, 11, 1, BLUE); p.rect((5, 8, 9, 8), BLUE); p.rect((9, 6, 9, 8), BLUE); p.rect((3, 17, 11, 25), INK); p.rect((4, 18, 10, 21), LGRN); p.rect((4, 23, 10, 24), YEL); p.rect((0, 41, 14, 43), DGREY)   # the kiosk
    p.rect((14, 43, 47, 45), DGREY)
    for x in (22, 38): p.circle(x, 37, 7, INK); p.circle(x, 37, 5, LGREY); p.rect((x, 32, x, 42), GREY); p.rect((x - 5, 37, x + 5, 37), GREY)
    p.line([(22, 37), (27, 26), (35, 26), (38, 37)], ORG, 3); p.line([(27, 27), (30, 37), (35, 27)], ORG, 3); p.line([(22, 37), (30, 37)], ORG, 2); p.circle(30, 37, 2, INK)
    p.rect((26, 21, 27, 26), DGREY); p.rect((23, 20, 30, 21), INK); p.line([(35, 27), (34, 18)], DGREY, 2); p.line([(31, 17), (36, 17)], INK, 2)
    p.rect((36, 17, 44, 23), ORG); p.rect((38, 19, 42, 20), WHT)           # its basket
    p.rrect((42, 29, 47, 43), 1, BLUE); p.rect((43, 31, 46, 33), LGRN)


def priority_seat(p):
    p.rrect((-3, 18, 11, 34), 3, SKY); p.rrect((36, 18, 50, 34), 3, SKY); p.rect((0, 42, 47, 47), GREY)
    p.rrect((4, 1, 43, 15), 2, BLUE)                                       # who sits here first
    for x in (7, 18, 29): p.rect((x + 2, 3, x + 3, 4), WHT)
    p.rect((8, 6, 11, 10), WHT); p.rect((12, 7, 12, 9), WHT); p.rect((8, 11, 8, 13), WHT); p.rect((10, 11, 10, 13), WHT)   # expecting
    p.rect((19, 6, 22, 10), WHT); p.rect((19, 11, 19, 13), WHT); p.rect((21, 11, 21, 13), WHT); p.line([(23, 7), (25, 8)], WHT); p.rect((25, 8, 25, 13), WHT)   # with a cane
    p.rect((30, 6, 33, 10), WHT); p.rect((30, 11, 30, 13), WHT); p.rect((33, 11, 33, 13), WHT); p.rect((35, 7, 38, 9), YEL); p.rect((34, 8, 34, 8), WHT)   # a child in arms
    p.rrect((14, 17, 33, 36), 4, RED); p.rrect((17, 20, 30, 32), 2, DRED); p.big(21, 23, ('.##.##.', '#######', '#######', '.#####.', '..###..', '...#...'), YEL, 1)
    p.rrect((11, 33, 36, 40), 2, RED); p.rect((13, 38, 34, 40), DRED); p.rect((15, 41, 17, 46), INK); p.rect((30, 41, 32, 46), INK)
    p.rect((9, 28, 12, 30), INK); p.rect((35, 28, 38, 30), INK); p.rect((42, 15, 44, 47), YEL)


def stop_request_button(p):
    p.rect((0, 0, 47, 11), NAVY); text(p, 16, 3, 'STOP', YEL); p.rect((0, 3, 8, 7), RED); p.rect((39, 3, 47, 7), RED)
    p.rect((14, 13, 19, 47), YEL)                                          # the pole
    p.rrect((-4, 16, 32, 44), 3, BLUE); p.circle(18, 27, 8, WHT); p.circle(18, 27, 6, RED); p.rect((15, 24, 16, 25), WHT); text(p, 11, 37, 'STOP', WHT)
    p.poly([(22, 27), (25, 24), (47, 32), (47, 41), (35, 40)], TAN); p.rect((21, 25, 25, 29), TAN); p.rect((43, 30, 47, 43), PURP)   # a finger


def route_number_sign(p):
    p.rect((0, 42, 47, 47), DGREY); p.rrect((3, 1, 44, 43), 4, GRN); p.rect((0, 17, 2, 26), INK); p.rect((45, 17, 47, 26), INK)
    p.rect((5, 3, 42, 17), INK); text(p, 7, 5, '34', ORG, 2); text(p, 23, 5, 'PIER', YEL); p.rect((23, 12, 39, 13), ORG)
    p.rrect((5, 19, 42, 33), 1, SKY); p.rect((23, 19, 24, 33), INK); p.poly([(8, 32), (16, 20), (20, 20), (12, 32)], WHT); face(p, 34, 27, TAN, NAVY); p.rect((29, 31, 39, 33), BLUE); p.arc((28, 30, 38, 40), 180, 360, INK, 1)   # the driver
    p.rect((3, 35, 44, 36), WHT); p.circle(9, 39, 2, YEL); p.circle(38, 39, 2, YEL); p.rect((17, 38, 30, 41), WHT); p.rect((19, 39, 28, 40), NAVY)
    p.rect((6, 43, 12, 46), INK); p.rect((35, 43, 41, 46), INK)


def platform_screen_door(p):
    p.rect((0, 0, 47, 9), NAVY); p.circle(7, 4, 3, RED); text(p, 6, 2, '3', WHT); text(p, 13, 2, 'METRO', WHT); p.rect((37, 4, 43, 5), YEL); p.poly([(42, 2), (46, 4), (42, 7)], YEL)
    p.rect((0, 10, 47, 39), LGREY); p.rect((0, 12, 21, 39), ORG); p.rect((26, 12, 47, 39), ORG); p.rect((0, 30, 21, 32), WHT); p.rect((26, 30, 47, 32), WHT)
    for x in (6, 27): p.rrect((x, 14, x + 14, 27), 1, SKY)
    face(p, 13, 22, TAN, DBRN, 3, NAVY); p.rect((9, 25, 17, 27), RED); face(p, 34, 22, TAN, DBRN, 3, NAVY); p.rect((30, 25, 38, 27), GRN)   # the train behind, its people
    p.rect((23, 10, 24, 39), NAVY)
    p.poly([(9, 36), (12, 34), (12, 38)], NAVY); p.rect((12, 36, 16, 36), NAVY); p.poly([(38, 36), (35, 34), (35, 38)], NAVY); p.rect((31, 36, 35, 36), NAVY)
    p.rect((0, 40, 47, 47), LGREY); p.rect((0, 42, 47, 46), YEL)
    for x in range(1, 47, 4): p.rect((x, 43, x + 1, 43), ORG); p.rect((x + 2, 45, x + 3, 45), ORG)


def tactile_paving(p):
    for v in range(0, 48, 12): p.rect((v, 0, v, 47), GREY); p.rect((0, v, 47, v), GREY)
    p.rect((13, 13, 29, 47), YEL); p.rect((13, 5, 47, 21), YEL)            # it runs up, then turns
    for x in (15, 19, 23, 27): p.rect((x, 24, x, 45), GOLD); p.rect((x + 1, 24, x + 1, 45), ORG)
    for y in (7, 11, 15, 19): p.rect((32, y, 46, y), GOLD); p.rect((32, y + 1, 46, y + 1), ORG)
    for y in (7, 11, 15, 19):
        for x in (15, 19, 23, 27): p.rect((x, y, x + 1, y + 1), ORG)
    p.rect((30, 5, 30, 21), GREY); p.rect((13, 22, 29, 22), GREY)
    for x in (14, 23): p.ell((x, 34, x + 6, 47), NAVY); p.rect((x + 1, 40, x + 5, 47), BLUE); p.rect((x + 2, 38, x + 4, 38), WHT)   # two shoes on it
    p.line([(40, 47), (30, 25)], WHT, 3); p.line([(33, 32), (30, 25)], RED, 3); p.circle(29, 23, 1, INK)   # and a white cane
    p.rect((3, 28, 5, 29), GRN); p.rect((5, 30, 7, 31), GRN); p.rect((38, 26, 40, 27), GRN)


def emergency_brake_handle(p):
    p.rect((0, 0, 3, 47), LGREY); p.rect((44, 0, 47, 47), LGREY)
    for y in (4, 22, 42): p.rect((1, y, 2, y + 1), DGREY); p.rect((45, y, 46, y + 1), DGREY)
    p.rrect((7, 2, 40, 45), 2, WHT); p.rrect((9, 4, 38, 43), 1, RED); p.rect((11, 6, 36, 14), YEL); p.poly([(16, 7), (20, 13), (12, 13)], RED); p.rect((16, 9, 16, 11), WHT); text(p, 22, 8, 'PULL', INK)
    p.rrect((13, 17, 34, 38), 2, INK); p.rect((15, 19, 32, 36), DGREY)
    p.rect((22, 17, 25, 28), LGREY); p.rrect((16, 27, 31, 33), 2, ORG); p.rect((18, 28, 29, 28), YEL)   # the handle
    for x in (11, 36): p.rect((x, 20, x, 32), WHT); p.rect((x - 1, 30, x + 1, 31), WHT)   # pull it down
    p.rect((14, 40, 33, 41), WHT)


def emergency_hammer(p):
    p.rect((0, 0, 47, 5), LGREY); p.rect((0, 42, 47, 47), LGREY); p.rect((0, 0, 4, 47), LGREY); p.rect((0, 5, 47, 6), DGREY); p.rect((0, 41, 47, 42), DGREY); p.rect((4, 5, 5, 42), DGREY)
    p.rect((6, 32, 47, 40), GRN); p.poly([(6, 34), (18, 26), (32, 34)], DGRN); p.poly([(24, 34), (40, 24), (52, 34)], DGRN); p.rect((38, 9, 44, 11), WHT)
    for dx, dy in ((-9, -7), (-3, -11), (7, -9), (11, 1), (8, 9), (-1, 12), (-9, 8)): p.line([(16, 19), (16 + dx, 19 + dy)], WHT)
    p.line([(9, 15), (13, 11), (21, 12), (25, 18), (22, 26), (15, 28), (9, 24), (9, 15)], WHT)   # the pane gives way
    p.line([(24, 24), (43, 43)], RED, 6); p.line([(25, 23), (43, 41)], ORG, 2)
    p.line([(15, 28), (29, 14)], INK, 7); p.poly([(26, 11), (32, 17), (33, 10)], YEL); p.poly([(11, 26), (17, 32), (10, 33)], YEL)
    p.rect((12, 1, 35, 4), RED); p.rect((14, 2, 33, 3), WHT)


def door_open_button(p):
    p.rect((0, 0, 8, 47), SKY); p.rect((39, 0, 47, 47), SKY); p.rect((8, 0, 9, 47), INK); p.rect((38, 0, 39, 47), INK)
    for x in (2, 41): p.poly([(x, 40), (x + 3, 20), (x + 5, 20), (x + 2, 40)], WHT)
    p.rrect((11, 2, 36, 45), 3, DGREY); p.circle(24, 16, 11, YEL); p.circle(24, 16, 9, DGRN); p.circle(24, 16, 8, GRN)
    p.rect((23, 11, 24, 21), WHT); p.poly([(21, 12), (21, 20), (17, 16)], WHT); p.poly([(26, 12), (26, 20), (30, 16)], WHT)
    p.circle(24, 36, 7, INK); p.circle(24, 36, 5, RED); p.big(20, 34, ('#...#...#', '##..#..##', '###.#.###', '##..#..##', '#...#...#'), WHT, 1)
    p.poly([(29, 21), (33, 18), (47, 32), (47, 44), (40, 39)], TAN); p.line([(36, 29), (40, 33)], BRN); p.poly([(43, 47), (43, 40), (47, 36), (47, 47)], ORG)   # a finger on its way


def passing_the_fare(p):
    p.rrect((3, 3, 44, 22), 3, SKY); skyline(p, 22, LPURP, None, ((3, 6), (12, 10), (20, 5), (29, 9), (38, 6))); p.rect((22, 3, 24, 22), NAVY)
    p.rect((0, 23, 47, 47), TEAL); p.rrect((3, 30, 17, 50), 3, NAVY); p.rrect((31, 30, 45, 50), 3, NAVY)   # the seats
    p.line([(34, 3), (34, 7)], NAVY); p.circle(34, 10, 3, BLUE); p.circle(34, 10, 1, WHT)    # a blue bead for luck
    p.poly([(47, 12), (47, 24), (33, 26), (33, 17)], RED); p.rect((32, 17, 34, 26), WHT); p.poly([(33, 18), (24, 17), (20, 21), (24, 23), (22, 25), (27, 27), (33, 25)], BRN)   # from behind
    p.poly([(0, 34), (0, 46), (13, 42), (13, 34)], ORG); p.rect((12, 33, 14, 43), WHT); p.poly([(14, 35), (22, 34), (32, 34), (33, 37), (25, 39), (22, 42), (14, 42)], TAN); p.line([(24, 37), (31, 36)], BRN)   # to the front
    p.poly([(14, 21), (24, 19), (25, 24), (15, 27)], LGRN); p.rect((18, 22, 21, 24), DGRN)   # a note
    for x, y in ((24, 30), (29, 31), (18, 31)): p.circle(x, y, 2, GOLD); p.dot(x, y, YEL)


def rider(p, x, y, skin, hair, top, legs, arm):                            # someone standing, a hand up on the bar; the head's middle at (x, y)
    p.line([(x + arm * 5, y + 9), (x + arm * 6, 5)], top, 3); p.rect((x + arm * 6 - 1, 3, x + arm * 6 + 1, 7), skin)
    p.rrect((x - 5, y + 5, x + 5, y + 19), 2, top); p.rect((x - 4, y + 19, x - 1, 45), legs); p.rect((x + 1, y + 19, x + 4, 45), legs)
    face(p, x, y, skin, hair); p.rect((x - 5, 45, x - 1, 46), INK); p.rect((x + 1, 45, x + 5, 46), INK)


def standing_passengers(p):
    for x in (0, 17, 34): p.rrect((x, 9, x + 13, 27), 2, SKY); p.rect((x + 2, 21, x + 11, 27), GRN)
    p.rect((0, 43, 47, 47), GREY); p.rect((0, 3, 47, 5), YEL)
    rider(p, 8, 16, TAN, DBRN, RED, NAVY, 1); rider(p, 24, 13, BRN, INK, PURP, NAVY, 1); rider(p, 40, 17, TAN, ORG, GRN, BLUE, -1)
    p.rect((21, 25, 27, 31), ORG); p.rect((22, 27, 26, 27), WHT)           # a book in hand


def sleeping_passenger(p):
    p.rrect((14, 2, 45, 30), 3, NAVY); p.circle(38, 9, 4, YEL); p.circle(40, 8, 3, NAVY); p.dots([(18, 6), (25, 9), (31, 5), (42, 17)], WHT)
    skyline(p, 30, BLUE, YEL, ((26, 6), (31, 11), (38, 8))); p.rect((14, 30, 45, 31), LGREY); p.rect((45, 2, 47, 31), TEAL)
    p.rrect((0, 12, 12, 47), 4, RED); p.rect((0, 36, 47, 47), DRED); p.rect((0, 40, 47, 47), RED)   # the seat
    p.rrect((8, 25, 29, 44), 5, GRN); p.poly([(11, 28), (24, 28), (30, 42), (12, 42)], GRN)
    p.circle(22, 19, 7, TAN); p.chord((14, 11, 30, 27), 170, 350, DBRN); p.rect((15, 19, 17, 24), DBRN); p.rect((19, 20, 21, 20), INK); p.rect((25, 20, 27, 20), INK); p.rect((22, 23, 24, 24), DRED)   # fast asleep
    p.rect((14, 26, 28, 29), YEL); p.rect((24, 29, 27, 36), YEL)           # a scarf
    p.rrect((25, 33, 42, 47), 3, ORG); p.rect((28, 40, 39, 44), BRN); p.rect((31, 31, 36, 33), BRN); p.circle(26, 38, 2, TAN)   # the bag on the lap
    text(p, 30, 13, 'Z', WHT); text(p, 31, 21, 'Z', WHT)


def timetable(p):
    p.circle(4, 40, 8, GRN); p.circle(44, 42, 7, GRN); ground(p, 43)
    p.rect((22, 0, 25, 47), DGREY); p.rrect((5, 2, 42, 39), 2, BLUE); p.big(8, 4, BUS, WHT, 1); text(p, 23, 5, '28', YEL); p.circle(37, 7, 3, WHT); p.rect((37, 5, 37, 7), INK); p.rect((37, 7, 38, 7), INK)
    p.rect((7, 13, 40, 37), WHT)
    for i, y in enumerate((14, 20, 26, 32)):
        p.rect((7, y, 40, y + 4), WHT if i % 2 else LBLUE)
        p.rect((9, y + 1, 12, y + 3), RED if i != 2 else GRN)
        for x in (15, 22, 29): p.rect((x, y + 1, x, y + 3), INK); p.rect((x + 2, y + 1, x + 3, y + 3), INK)
        p.rect((36, y + 1, 38, y + 3), ORG if i == 1 else GREY)


def bus_luggage_hold(p):
    p.rect((0, 40, 47, 47), DGREY); p.rect((0, 44, 47, 44), YEL)
    p.rect((0, 5, 47, 41), WHT); p.rect((0, 3, 47, 5), ORG); p.rect((0, 17, 47, 18), ORG)
    for x in (0, 16, 32): p.rect((x, 8, x + 13, 15), NAVY); p.poly([(x + 2, 15), (x + 7, 8), (x + 9, 8), (x + 4, 15)], SKY)
    p.poly([(5, 24), (42, 24), (46, 19), (1, 19)], LGREY); p.rect((1, 19, 46, 19), GREY)   # the hatch is up
    p.rect((5, 25, 42, 40), INK); p.rect((5, 39, 42, 40), GREY)
    bag(p, 7, 38, 9, 10, RED, YEL); bag(p, 18, 38, 7, 8, BLUE, SKY); p.rrect((27, 32, 40, 38), 2, GRN); p.rect((31, 29, 36, 30), GRN); p.rect((31, 32, 32, 38), LGRN); p.rect((36, 32, 37, 38), LGRN)
    p.circle(-1, 40, 5, INK); p.circle(49, 40, 5, INK)


def bus_host_service(p):
    for x in (0, 36): p.rrect((x, 4, x + 11, 19), 2, SKY)
    p.rect((14, 0, 33, 1), YEL); p.rrect((-6, 20, 9, 52), 4, BLUE); p.rrect((38, 20, 53, 52), 4, BLUE); p.rect((0, 22, 8, 27), WHT); p.rect((39, 22, 47, 27), WHT)   # the seats, white covers on them
    p.rrect((13, 17, 34, 47), 4, WHT); p.poly([(13, 21), (19, 17), (21, 47), (13, 47)], DRED); p.poly([(34, 21), (28, 17), (26, 47), (34, 47)], DRED)
    face(p, 24, 10, TAN, DBRN, 6); p.rect((21, 11, 22, 12), INK); p.rect((26, 11, 27, 12), INK); p.rect((22, 14, 26, 14), RED); p.poly([(20, 17), (20, 21), (24, 19)], INK); p.poly([(28, 17), (28, 21), (24, 19)], INK)
    p.rect((7, 38, 41, 40), GREY); p.rect((9, 40, 39, 41), DGREY); p.circle(9, 39, 2, TAN); p.circle(39, 39, 2, TAN)   # the tray
    p.rect((12, 31, 17, 37), RED); p.rect((12, 31, 17, 31), DBRN); p.rect((12, 34, 17, 34), YEL)
    p.rrect((20, 33, 27, 37), 1, ORG); p.rect((20, 32, 27, 33), DBRN)       # a cake
    p.rect((31, 28, 34, 37), LGRN); p.rect((32, 26, 33, 27), GRN)          # and cologne


BACK = {'turnstile': LBLUE, 'transit-card': PURP, 'card-top-up-machine': LPURP, 'hand-strap': TEAL, 'escalator': CREAM, 'train-platform': LBLUE,
        'metro-map': WHT, 'pier': LBLUE, 'transit-token': TEAL, 'bike-share-dock': SKY, 'priority-seat': LGRN, 'stop-request-button': SKY,
        'route-number-sign': LBLUE, 'platform-screen-door': NAVY, 'tactile-paving': LGREY, 'emergency-brake-handle': TEAL,
        'emergency-hammer': SKY, 'door-open-button': LGREY, 'passing-the-fare': CREAM, 'standing-passengers': CREAM,
        'sleeping-passenger': TEAL, 'timetable': SKY, 'bus-luggage-hold': SKY, 'bus-host-service': LPURP}
DRAW = {k: globals()[k.replace('-', '_')] for k in ORDER}


def main(out):
    os.makedirs(out, exist_ok=True)
    bad = []
    for key in ORDER:
        p = Pic(BACK[key])
        DRAW[key](p)
        bad += [f'{key}: {a} and {b} are too close' for a, b in close_pairs(p.im)]
        p.im.save(os.path.join(out, f'{key}.png'))
    if bad: sys.exit('\n'.join(bad))
    print(f'{len(ORDER)} pictures in {out}')


if __name__ == '__main__': main(sys.argv[1] if len(sys.argv) > 1 else 'LevelSources/commute')

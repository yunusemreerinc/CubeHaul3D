"""Draws the seventy-four pictures that bring the Cars theme to two hundred levels (LevelSources/cars), one pixel per cube.

Twelve cars of every age, eleven racers and oddities, two cars of tomorrow, four motorcycles, fifteen working vehicles,
sixteen scenes of the road and fourteen parts, each on a 48 x 48 board.

All of them are this project's own: drawn from simple shapes only (no outside artwork, no maker's badge and no flag); the
theme places every picture by its measured difficulty, not in this order. None of them is in another theme: the land
vehicles', the construction site's, the toys' and the emojis' on the shelf are other vehicles.

Colours too close together merge into one when a picture is made into a level, so the script stops if any two colours
of a picture are nearer than MIN_DISTANCE (RGB). The drawing tools are the animals' (draw_animals_to_200.py).

    python3 Tools/level-art/draw_cars_to_200.py LevelSources/cars

Needs Pillow.
"""
import math, os, sys

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from draw_mothers_day import Pic as Board, CREAM, CORAL, close_pairs
from draw_birthday import (RED, DRED, PINK, DPINK, LPINK, GOLD, DGOLD, YEL, GRN, DGRN, LGRN, MINT, BRN, DBRN, TAN, SKY, BLUE, NAVY, LBLUE,
                           PURP, DPURP, LPURP, TEAL, GREY, DGREY, LGREY, INK, WHT, ORG)
from draw_animals_more import RUST, ROSE, OLIVE, both, waves
from draw_animals_to_200 import leaf, thick, hills, fir

NAMES = {'steam-car': 'Steam Car', 'first-motorcar': 'The First Motorcar', 'brass-tourer': 'Brass-Era Tourer', 'art-deco-coupe': 'Art Deco Coupe',
         'thirties-sedan': 'Thirties Sedan at Night', 'lowrider': 'Lowrider', 'flame-hot-rod': 'Hot Rod in Flames', 'muscle-car': 'Muscle Car',
         'surf-wagon': 'Wooden Wagon and Surfboards', 'wedge-supercar': 'Supercar, Doors Up', 'roof-tent-camp': 'Roof Tent Camp', 'safari-car': 'Safari Car',
         'dragster': 'Dragster', 'stock-car': 'Stock Car on the Banking', 'drift-car': 'Drift from Above', 'rally-jump': 'Rally Jump',
         'endurance-racer': 'Endurance Racer at Dusk', 'soapbox-racer': 'Soapbox Racer', 'solar-racer': 'Solar Racer', 'jet-car': 'Jet Record Car',
         'rock-crawler': 'Rock Crawler', 'demolition-derby': 'Demolition Derby', 'pedal-car': 'Pedal Car',
         'flying-car': 'Flying Car', 'driverless-taxi': 'Driverless Taxi',
         'chopper': 'Chopper', 'motocross-jump': 'Motocross Jump', 'racing-motorcycle': 'Racing Motorcycle', 'pizza-moped': 'Pizza Moped',
         'dolmus': 'Dolmuş', 'black-cab': 'Black Cab', 'log-truck': 'Log Truck', 'watermelon-truck': 'Watermelon Truck', 'moving-truck': 'Moving Day Truck',
         'road-train': 'Desert Road Train', 'painted-truck': 'Painted Truck', 'milk-truck': 'Milk Truck', 'open-top-bus': 'Open-Top Bus',
         'flower-van': 'Flower Van', 'horse-box': 'Horse Box', 'snow-groomer': 'Snow Groomer', 'mining-truck': 'Giant Mining Truck',
         'lifeguard-truck': 'Lifeguard Truck', 'news-van': 'News Van',
         'car-under-snow': 'Car Under the Snow', 'car-wash': 'Car Wash', 'drive-in-cinema': 'Drive-In Cinema', 'car-on-a-lift': 'Car on a Lift',
         'mountain-hairpins': 'Mountain Hairpins', 'cloverleaf': 'Cloverleaf Junction', 'traffic-jam': 'Traffic Jam', 'fog-headlights': 'Headlights in the Fog',
         'light-trails': 'Light Trails', 'rainy-windshield': 'Rain on the Windshield', 'tree-on-the-roof': 'Tree on the Roof',
         'holiday-luggage': 'Packed for the Holidays', 'dog-in-the-window': 'Dog in the Car Window', 'scrapyard': 'Scrapyard',
         'car-tower': 'Car Tower', 'crash-test': 'Crash Test',
         'steering-wheel': 'Steering Wheel', 'speedometer': 'Speedometer', 'v8-engine': 'V8 Engine', 'piston': 'Piston', 'spark-plug': 'Spark Plug',
         'gear-stick': 'Gear Stick', 'alloy-wheel': 'Alloy Wheel', 'snow-chains': 'Winter Tyre in Chains', 'car-battery': 'Car Battery', 'car-key': 'Car Key',
         'brake-disc': 'Brake Disc', 'air-freshener': 'Air Freshener', 'fuzzy-dice': 'Fuzzy Dice', 'child-seat': 'Child Car Seat'}
ORDER = list(NAMES)
BACK = {'steam-car': LBLUE, 'first-motorcar': MINT, 'brass-tourer': SKY, 'art-deco-coupe': ORG, 'thirties-sedan': NAVY, 'lowrider': CORAL,
        'flame-hot-rod': TEAL, 'muscle-car': SKY, 'surf-wagon': SKY, 'wedge-supercar': DPURP, 'roof-tent-camp': NAVY, 'safari-car': YEL,
        'dragster': SKY, 'stock-car': SKY, 'drift-car': DGREY, 'rally-jump': LGRN, 'endurance-racer': PURP, 'soapbox-racer': SKY, 'solar-racer': SKY,
        'jet-car': SKY, 'rock-crawler': SKY, 'demolition-derby': SKY, 'pedal-car': LBLUE, 'flying-car': SKY, 'driverless-taxi': LPURP,
        'chopper': CORAL, 'motocross-jump': SKY, 'racing-motorcycle': GRN, 'pizza-moped': DPURP, 'dolmus': SKY, 'black-cab': LGREY,
        'log-truck': LBLUE, 'watermelon-truck': SKY, 'moving-truck': LBLUE, 'road-train': ORG, 'painted-truck': SKY, 'milk-truck': LBLUE,
        'open-top-bus': SKY, 'flower-van': CREAM, 'horse-box': SKY, 'snow-groomer': NAVY, 'mining-truck': CREAM, 'lifeguard-truck': SKY,
        'news-van': NAVY, 'car-under-snow': LPURP, 'car-wash': TEAL, 'drive-in-cinema': NAVY, 'car-on-a-lift': LPURP, 'mountain-hairpins': SKY,
        'cloverleaf': GRN, 'traffic-jam': DGREY, 'fog-headlights': LGREY, 'light-trails': NAVY, 'rainy-windshield': NAVY, 'tree-on-the-roof': LBLUE,
        'holiday-luggage': SKY, 'dog-in-the-window': SKY, 'scrapyard': LBLUE, 'car-tower': SKY, 'crash-test': CREAM, 'steering-wheel': SKY,
        'speedometer': DRED, 'v8-engine': TEAL, 'piston': LPURP, 'spark-plug': NAVY, 'gear-stick': DRED, 'alloy-wheel': CORAL, 'snow-chains': LBLUE,
        'car-battery': LGRN, 'car-key': YEL, 'brake-disc': SKY, 'air-freshener': SKY, 'fuzzy-dice': SKY, 'child-seat': SKY}


class Pic(Board):
    def circle(self, x, y, r, c):                                          # the smallest one is a square, never a little cross
        if r == 1: self.rect((x - 1, y - 1, x + 1, y + 1), c)
        else: super().circle(x, y, r, c)


def at(x, y, a, r): return (x + r * math.cos(math.radians(a)), y + r * math.sin(math.radians(a)))   # r from (x, y) towards the angle a
def turn(pts, x, y, a): return [at(x, y, a + math.degrees(math.atan2(v - y, u - x)), math.hypot(u - x, v - y)) for u, v in pts]   # turned by a round (x, y)
def box(x0, y0, x1, y1): return [(x0, y0), (x1, y0), (x1, y1), (x0, y1)]
def tyre(p, x, y, r, hub=LGREY, k=INK, h=None): p.circle(x, y, r, k); p.circle(x, y, h or max(1, r // 2), hub)
def spoked(p, x, y, r, rim, disc, spoke, n=8):                             # an old wheel: a rim, spokes and a hub
    p.circle(x, y, r, rim); p.circle(x, y, r - 2, disc)
    for i in range(n): p.line([(x, y), at(x, y, i * 360 / n, r - 2)], spoke)
    p.circle(x, y, 1, spoke)
def road(p, y, c=DGREY, dash=WHT, at_y=None):                              # a road down to the board's foot and its dashes
    p.rect((0, y, 47, 47), c)
    if dash:
        for x in range(1, 48, 12): p.rect((x, at_y or y + 5, x + 6, (at_y or y + 5) + 1), dash)
def cloud(p, x, y, c=WHT): p.ell((x, y, x + 8, y + 5), c); p.ell((x + 4, y - 3, x + 12, y + 5), c); p.rect((x + 3, y + 2, x + 13, y + 5), c)
def spots(p, pts, c, w=1, h=1):
    for x, y in pts: p.rect((x, y, x + w - 1, y + h - 1), c)
DIGITS = {'1': ('.#.', '##.', '.#.', '.#.', '###'), '2': ('##.', '..#', '.#.', '#..', '###'), '4': ('#.#', '#.#', '###', '..#', '..#'),
          '7': ('###', '..#', '.#.', '.#.', '.#.'), '8': ('###', '#.#', '###', '#.#', '###'), '0': ('###', '#.#', '#.#', '#.#', '###')}


# ---- cars of every age ----
def steam_car(p):
    p.rect((0, 40, 47, 47), LGRN); p.rect((0, 42, 47, 44), TAN)
    for x, y, r in ((5, 8, 4), (13, 5, 5), (23, 4, 4), (29, 3, 3)): p.circle(x, y, r, WHT)
    p.rect((33, 5, 36, 16), INK); p.rect((31, 3, 38, 5), INK)               # the chimney
    p.rrect((27, 14, 42, 30), 3, RUST); p.rect((27, 17, 42, 18), GOLD); p.rect((27, 25, 42, 26), GOLD); p.circle(35, 21, 2, WHT)   # the boiler and its gauge
    p.rect((6, 29, 43, 32), DBRN)
    p.rrect((5, 15, 9, 30), 2, RED); p.rrect((5, 24, 22, 30), 2, RED)
    p.rrect((11, 14, 17, 25), 2, NAVY); p.rect((13, 22, 22, 25), NAVY); p.line([(16, 17), (23, 19)], NAVY, 3); p.circle(14, 11, 3, CREAM); p.rect((10, 8, 18, 9), INK); p.rect((12, 3, 16, 8), INK)   # the driver in a tall hat
    p.line([(24, 29), (24, 18)], GOLD, 2)
    spoked(p, 13, 35, 9, DRED, CREAM, DRED, 12); spoked(p, 37, 37, 7, DRED, CREAM, DRED)


def first_motorcar(p):
    p.ell((-14, 22, 22, 50), GRN); p.ell((22, 26, 62, 50), GRN); p.rect((0, 38, 47, 47), TAN); spots(p, ((3, 43), (16, 45), (29, 43), (42, 45)), BRN, 4)
    p.line([(8, 30), (40, 30)], DGRN, 3); p.line([(40, 30), (41, 20)], DGRN, 2)
    p.ell((4, 26, 20, 31), GOLD)                                            # the flywheel
    p.poly([(9, 12), (13, 11), (16, 22), (28, 22), (28, 28), (12, 28)], DRED); p.rect((27, 22, 29, 30), DBRN)   # the bench
    p.poly([(16, 12), (23, 12), (25, 24), (34, 25), (34, 29), (15, 28)], PURP); p.line([(21, 15), (30, 19)], PURP, 3)   # a lady at the tiller
    p.circle(20, 8, 3, CREAM); p.ell((12, 3, 28, 7), WHT); p.ell((16, 0, 24, 5), WHT); p.rect((16, 4, 24, 4), PURP)
    p.line([(31, 19), (40, 19)], INK, 2); p.rect((30, 17, 31, 21), INK)
    spoked(p, 13, 34, 10, INK, WHT, INK, 12); spoked(p, 40, 37, 7, INK, WHT, INK)


def brass_tourer(p):
    p.rect((0, 34, 47, 47), LGRN); p.poly([(12, 34), (35, 34), (47, 47), (0, 47)], TAN)
    for x in (4, 43): p.rect((x - 1, 24, x + 1, 34), BRN); p.circle(x, 17, 8, DGRN)
    p.rrect((10, 2, 37, 7), 2, BRN); p.rect((11, 7, 12, 20), GOLD); p.rect((35, 7, 36, 20), GOLD); p.rect((13, 8, 34, 19), LBLUE)     # the canvas top and the glass
    both(p, lambda m, s: p.circle(m(5), 14, 2, CREAM)); both(p, lambda m, s: p.rect((min(m(2), m(8)), 11, max(m(2), m(8)), 12), DBRN)); p.rect((14, 17, 33, 20), DBRN)
    p.rrect((13, 19, 34, 40), 3, RED); p.rrect((16, 20, 31, 38), 3, GOLD); p.rect((18, 23, 29, 36), INK)
    for x in range(20, 29, 3): p.rect((x, 23, x, 36), GOLD)
    both(p, lambda m, s: (p.rrect((min(m(14), m(18)), 30, max(m(14), m(18)), 45), 2, INK), p.poly([(m(9), 27), (m(20), 25), (m(22), 32), (m(19), 30), (m(12), 31), (m(10), 38)], DRED)))
    both(p, lambda m, s: (p.circle(m(13), 23, 4, GOLD), p.circle(m(13), 23, 2, WHT)))
    p.rect((14, 39, 33, 40), DBRN); p.line([(23, 40), (23, 43), (27, 43)], GOLD, 2)


def art_deco_coupe(p):
    for i in range(0, 12): p.poly([(24, 34), at(24, 34, 180 + i * 15 + 3, 60), at(24, 34, 180 + i * 15 + 10, 60)], YEL)
    p.circle(24, 34, 11, CREAM)
    for x, w, y in ((0, 6, 14), (1, 4, 9), (8, 5, 21), (35, 5, 20), (41, 7, 12), (43, 3, 6)): p.rect((x, y, x + w - 1, 34), DPURP)
    p.rect((0, 33, 47, 47), NAVY); p.rect((0, 43, 47, 44), ORG)
    p.poly([(1, 39), (3, 31), (10, 23), (19, 19), (26, 20), (31, 26), (43, 29), (46, 34), (46, 40), (2, 40)], TEAL)
    p.poly([(12, 27), (19, 22), (25, 23), (27, 27)], INK); p.rect((19, 22, 20, 27), TEAL)
    p.ell((1, 28, 19, 46), TEAL); p.rect((0, 42, 20, 47), NAVY); p.ell((29, 27, 46, 45), TEAL); p.rect((28, 42, 47, 47), NAVY)   # the full fenders
    p.rect((0, 43, 47, 44), ORG); p.line([(6, 33), (16, 30), (28, 30), (43, 32)], WHT); p.line([(8, 36), (28, 36)], WHT); p.line([(4, 40), (44, 40)], WHT)
    tyre(p, 37, 40, 5, WHT); p.chord((5, 34, 17, 46), 0, 180, INK); p.circle(45, 33, 1, YEL)


def thirties_sedan(p):
    p.rect((0, 37, 47, 47), DPURP); p.poly([(8, 7), (0, 37), (20, 37)], GOLD); p.rect((7, 8, 9, 40), INK); p.rrect((4, 2, 12, 8), 2, YEL); p.rect((3, 1, 13, 2), INK)   # a street lamp
    p.poly([(44, 28), (48, 24), (48, 36), (44, 32)], YEL)
    p.poly([(9, 38), (10, 19), (13, 14), (28, 14), (31, 24), (43, 25), (45, 30), (45, 38)], DRED); p.rect((11, 13, 29, 15), INK)
    p.rect((13, 18, 19, 24), SKY); p.rect((22, 18, 28, 24), SKY); p.rect((20, 17, 20, 36), INK); p.rect((32, 27, 40, 28), INK); p.rect((32, 31, 40, 32), INK)
    p.ell((6, 27, 22, 43), RED); p.ell((31, 27, 47, 43), RED); p.rect((18, 38, 36, 40), LGREY)
    for x in (14, 39): p.circle(x, 38, 6, INK); p.circle(x, 38, 4, WHT); p.circle(x, 38, 2, RED)
    p.circle(43, 28, 2, YEL); spots(p, ((20, 4), (30, 8), (38, 3), (44, 14), (35, 17), (25, 9)), SKY, 1, 3); p.rect((3, 45, 18, 45), GOLD); p.rect((28, 45, 41, 45), RED)


def lowrider(p):
    p.circle(36, 14, 9, YEL); p.rect((0, 30, 47, 33), PURP)
    for x in (4, 41): p.line([(x, 33), (x + 2, 12)], DPURP, 2); [leaf(p, x + 2, 12, dx, dy, DPURP) for dx, dy in ((-9, 2), (-7, -6), (1, -9), (8, -5), (9, 3))]
    p.rect((0, 34, 47, 47), DGREY)
    T = lambda pts: turn(pts, 9, 38, -13)
    p.poly(T([(-1, 31), (3, 27), (14, 27), (19, 20), (30, 20), (35, 27), (49, 28), (50, 38), (-1, 38)]), DPINK)
    p.poly(T([(17, 27), (21, 22), (29, 22), (33, 27)]), INK); p.poly(T(box(24, 21, 25, 27)), DPINK)
    p.poly(T([(2, 30), (20, 29), (46, 31), (20, 33)]), GOLD); p.line(T([(0, 36), (49, 36)]), WHT)
    for (x, y), b in ((T([(10, 39)])[0], 0), (T([(41, 39)])[0], 1)):
        p.circle(x, y, 5, INK); p.circle(x, y, 3, WHT); p.circle(x, y, 1, GOLD)
        if b: p.line([(x, y + 7), (x, 42)], WHT, 2)                         # it hops on its springs
    p.ell((6, 43, 46, 46), INK)


def flame_hot_rod(p):
    for y in range(36, 48, 4):
        for x in range(-4, 48, 8): p.rect((x + (y // 4 % 2) * 4, y, x + (y // 4 % 2) * 4 + 3, y + 3), WHT); p.rect((x + 4 + (y // 4 % 2) * 4, y, x + 7 + (y // 4 % 2) * 4, y + 3), DGREY)
    p.poly([(2, 38), (2, 24), (6, 20), (10, 9), (20, 9), (24, 19), (45, 21), (47, 37)], INK); p.poly([(12, 12), (18, 12), (21, 19), (10, 19)], LBLUE)
    for y, l in ((22, 27), (26, 34), (30, 26), (34, 21)): p.poly([(46, y - 2), (46, y + 3), (46 - l // 2, y + 2), (46 - l, y)], ORG)      # flames lick back from the nose
    p.rect((38, 21, 46, 36), ORG)
    for y, l in ((24, 17), (29, 21), (33, 13)): p.poly([(46, y - 2), (46, y + 2), (46 - l, y)], YEL)
    p.rect((42, 23, 46, 34), YEL)
    p.rect((28, 13, 38, 19), LGREY); p.rect((27, 11, 39, 13), RED); p.rect((30, 6, 36, 11), RED); [p.rect((x, 15, x + 1, 19), DGREY) for x in (30, 34)]   # the bare engine
    tyre(p, 11, 37, 8, WHT); p.circle(11, 37, 2, RED); tyre(p, 39, 39, 6, WHT); p.circle(39, 39, 1, RED)


def muscle_car(p):
    p.poly([(0, 22), (10, 8), (19, 20), (28, 11), (38, 21), (48, 13), (48, 28), (0, 28)], LPURP); p.rect((0, 26, 47, 47), DGREY)
    p.poly([(19, 26), (28, 26), (36, 48), (11, 48)], GREY)
    both(p, lambda m, s: p.rect((min(m(13), m(20)), 34, max(m(13), m(20)), 45), INK))
    p.poly([(12, 21), (16, 10), (31, 10), (35, 21)], ORG); p.poly([(15, 20), (18, 12), (29, 12), (32, 20)], NAVY)
    p.poly([(5, 24), (9, 20), (38, 20), (42, 24), (44, 32), (44, 40), (3, 40), (3, 32)], ORG)
    for x in (17, 26): p.rect((x, 20, x + 4, 30), WHT)                       # two stripes
    p.rect((20, 21, 27, 25), DRED); p.rect((21, 22, 26, 24), INK)           # the scoop
    p.rect((5, 31, 42, 37), INK)
    for x in (9, 15, 32, 38): p.circle(x, 34, 2, YEL)
    p.rect((2, 38, 45, 40), LGREY); p.rect((20, 38, 27, 42), WHT)


def surf_wagon(p):
    p.rect((0, 24, 47, 30), BLUE); p.rect((0, 30, 47, 47), CREAM); p.circle(41, 7, 5, YEL); waves(p, ((2, 26), (40, 27)))
    for y, c, k in ((11, RED, WHT), (8, YEL, ORG), (5, TEAL, WHT)): p.ell((5, y - 2, 38, y + 2), c); p.rect((12, y, 32, y), k)
    p.rect((11, 13, 12, 16), INK); p.rect((31, 13, 32, 16), INK)
    p.poly([(4, 37), (4, 26), (6, 16), (30, 16), (35, 25), (45, 27), (46, 37)], TEAL)
    for x0, x1 in ((7, 13), (15, 21), (23, 29)): p.rect((x0, 18, x1, 24), LBLUE)
    p.poly([(30, 18), (34, 25), (30, 25)], LBLUE)
    p.rect((4, 26, 31, 36), TAN)
    for a, b in ((6, 12), (15, 21), (24, 30)): p.rect((a, 28, b, 34), BRN)    # wooden panels
    p.rect((3, 36, 47, 38), LGREY); p.circle(44, 30, 1, YEL)
    tyre(p, 13, 38, 6, WHT); tyre(p, 38, 38, 6, WHT)


def wedge_supercar(p):
    p.circle(33, 17, 14, ORG); [p.rect((18, y, 47, y + 1), DPURP) for y in (12, 17, 22)]; p.rect((0, 29, 47, 47), NAVY)
    for y in (29, 33, 38, 44): p.rect((0, y, 47, y), DPINK)
    for a, b in ((20, 2), (24, 24), (28, 46), (12, -24), (36, 72)): p.line([(a, 29), (b, 47)], DPINK)
    p.rect((0, 20, 8, 22), YEL); p.rect((3, 22, 5, 27), INK)                # the wing
    p.poly([(1, 39), (1, 28), (5, 25), (13, 18), (24, 17), (36, 26), (46, 33), (47, 39)], YEL); p.poly([(7, 26), (14, 20), (16, 20), (15, 27)], INK)
    p.poly([(17, 19), (24, 19), (34, 27), (32, 37), (19, 37)], INK); p.rect((20, 27, 24, 36), RED); p.rect((20, 32, 30, 36), RED)      # a seat in the open side
    p.poly([(34, 29), (28, 27), (16, 8), (20, 2), (27, 4), (36, 22)], YEL); p.poly([(20, 9), (22, 5), (26, 6), (31, 17), (27, 19)], SKY); p.line([(22, 14), (30, 26)], GOLD)   # the door stands on its hinge
    p.poly([(38, 30), (44, 33), (39, 33)], WHT); p.rect((1, 30, 3, 32), RED); p.rect((1, 38, 47, 39), INK); tyre(p, 10, 38, 6, GREY); tyre(p, 38, 39, 5, GREY)


def roof_tent_camp(p):
    p.circle(8, 8, 4, YEL); spots(p, ((18, 4), (29, 3), (42, 5), (3, 19), (45, 15)), WHT)
    p.poly([(0, 36), (10, 20), (20, 33), (34, 17), (48, 32), (48, 38), (0, 38)], DPURP); p.rect((0, 37, 47, 47), DGRN)
    p.poly([(5, 20), (19, 5), (33, 20)], ORG); p.poly([(13, 20), (19, 8), (25, 20)], YEL); p.poly([(18, 20), (19, 12), (21, 20)], ORG); p.rect((4, 20, 34, 21), INK)   # the tent, lit from inside
    p.poly([(3, 38), (3, 25), (29, 25), (32, 30), (37, 31), (38, 38)], RED); p.rect((4, 23, 29, 25), RED)
    p.rect((6, 25, 14, 30), SKY); p.rect((17, 25, 27, 30), SKY); p.poly([(27, 25), (28, 25), (31, 30), (27, 30)], SKY); p.rect((3, 35, 38, 36), DRED)
    for x in (33, 38): p.rect((x, 21, x, 42), TAN)
    for y in (24, 28, 32, 36, 40): p.rect((33, y, 38, y), TAN)
    tyre(p, 9, 39, 5); tyre(p, 26, 39, 5)
    p.line([(39, 45), (47, 43)], BRN, 2); p.line([(39, 43), (47, 45)], BRN, 2); p.poly([(40, 43), (41, 36), (43, 39), (45, 34), (46, 43)], ORG); p.poly([(42, 43), (43, 39), (45, 43)], YEL)


def safari_car(p):
    p.circle(39, 8, 5, ORG); p.rect((0, 34, 47, 47), GOLD); p.ell((26, 20, 54, 28), DGRN); p.line([(42, 27), (41, 36)], BRN, 2)
    p.line([(3, 34), (8, 12)], TAN, 6); p.poly([(5, 9), (13, 7), (19, 11), (18, 14), (9, 15)], TAN); p.rect((8, 3, 9, 8), BRN); spots(p, ((6, 14), (3, 19), (6, 23), (2, 27), (11, 10)), BRN, 3, 3); p.rect((12, 9, 13, 10), INK)   # a giraffe looks in
    p.rect((22, 15, 29, 24), OLIVE); p.circle(25, 11, 3, CREAM); p.ell((19, 7, 31, 10), BRN); p.ell((22, 4, 28, 9), BRN); p.rect((27, 11, 31, 13), INK)      # a guide looks out
    p.rect((11, 21, 33, 22), WHT); p.poly([(7, 39), (7, 28), (11, 22), (33, 22), (37, 29), (45, 30), (46, 39)], WHT)
    p.poly([(14, 23), (20, 23), (20, 28), (11, 28)], SKY); p.rect((23, 23, 31, 28), SKY)
    for x in (8, 15, 22, 29, 37, 43): p.poly([(x, 30), (x + 3, 30), (x + 1, 38), (x - 1, 38)], INK)   # a zebra's coat
    p.rect((6, 38, 47, 39), INK); tyre(p, 15, 40, 6, LGREY); tyre(p, 38, 40, 6, LGREY)


# ---- racers and oddities ----
def dragster(p):
    p.rect((0, 19, 47, 27), DPURP); p.bits([(x, 20 + (x // 3) % 2 * 4) for x in range(1, 47, 4)], (RED, SKY, YEL)); p.rect((0, 28, 47, 31), BLUE); p.rect((0, 32, 47, 47), DGREY)
    p.rect((38, 2, 45, 24), INK)                                            # the starting lights
    for y, c in ((4, YEL), (9, YEL), (14, GRN), (19, RED)): p.rect((39, y, 41, y + 2), c); p.rect((43, y, 44, y + 2), c)
    p.poly([(4, 39), (12, 27), (26, 29), (47, 37), (47, 41), (4, 41)], PINK); p.poly([(20, 35), (47, 39), (47, 41), (14, 41)], WHT)
    p.rect((14, 21, 23, 29), LGREY); p.rect((13, 18, 24, 21), GOLD)
    for x in (12, 18): p.poly([(x + 3, 26), (x - 2, 23), (x - 5, 11), (x, 15), (x + 1, 9), (x + 5, 24)], ORG); p.poly([(x + 2, 25), (x - 1, 17), (x + 3, 23)], YEL)   # fire from the pipes
    p.circle(28, 27, 4, WHT); p.rect((29, 26, 32, 28), INK)
    p.rect((0, 6, 7, 9), PINK); p.line([(3, 9), (6, 30)], INK, 2)
    tyre(p, 9, 36, 9, GOLD); p.circle(9, 36, 1, INK); tyre(p, 42, 41, 4, GOLD)
    for x, y, r in ((1, 43, 5), (9, 46, 3)): p.circle(x, y, r, LGREY)


def stock_car(p):
    p.poly([(0, 2), (48, 0), (48, 10), (0, 20)], DPURP); p.bits([(x, 5 + (x * 7) % 9 - x // 8) for x in range(1, 47, 4)] + [(x, 12 + (x * 5) % 4 - x // 6) for x in range(3, 40, 5)], (YEL, CORAL, WHT))   # the stand
    p.poly([(0, 20), (48, 10), (48, 14), (0, 24)], WHT); p.poly([(0, 24), (48, 14), (48, 48), (0, 48)], GREY); p.line([(0, 46), (48, 36)], YEL, 2)
    T = lambda pts: turn(pts, 24, 32, -12)
    p.poly(T([(2, 27), (12, 26), (17, 19), (30, 19), (36, 26), (46, 28), (47, 37), (2, 37)]), BLUE); p.poly(T([(1, 23), (8, 23), (8, 25), (1, 25)]), RED)
    p.poly(T([(15, 26), (18, 21), (23, 21), (23, 26)]), INK); p.poly(T([(25, 21), (29, 21), (33, 26), (25, 26)]), INK)
    p.poly(T([(2, 32), (47, 32), (47, 36), (2, 36)]), RED); p.poly(T(box(17, 27, 29, 36)), WHT)
    x, y = map(round, T([(20, 28)])[0]); p.art(x - 1, y + 1, DIGITS['4'], INK); p.art(x + 3, y, DIGITS['7'], INK)
    for q in ((10, 37), (38, 37)): x, y = map(round, T([q])[0]); tyre(p, x, y, 5, YEL)


def drift_car(p):
    p.ell((-26, 24, 18, 68), GRN); p.poly([(30, 0), (48, 0), (48, 14)], GRN)
    for i in range(7): a = -84 + i * 15; p.poly([at(-4, 46, a, 22), at(-4, 46, a + 15, 22), at(-4, 46, a + 15, 26), at(-4, 46, a, 26)], (RED, WHT)[i % 2])   # the kerb
    for r in (31, 37): p.arc((-4 - r, 46 - r, -4 + r, 46 + r), -100, -40, INK, 2)
    for x, y, r in ((7, 14, 6), (4, 7, 5), (13, 9, 6), (17, 16, 4), (2, 17, 4)): p.circle(x, y, r, WHT)     # smoke off the back wheels
    for x, y, r in ((10, 12, 3), (4, 9, 2), (15, 15, 2)): p.circle(x, y, r, LGREY)
    T = lambda pts: turn(pts, 29, 22, 62)
    for b in (box(17, 12, 23, 14), box(17, 30, 23, 32)): p.poly(T(b), INK)
    for x, y in ((37, 12), (37, 32)): p.poly(T(turn(box(x - 3, y - 2, x + 3, y + 1), x, y, -30)), INK)
    p.poly(T([(13, 14), (40, 14), (45, 17), (45, 27), (40, 30), (13, 30)]), ORG); p.poly(T(box(11, 13, 14, 31)), INK)
    p.poly(T(box(19, 17, 31, 27)), INK); p.poly(T(box(21, 17, 27, 27)), ORG); p.poly(T(box(33, 20, 44, 24)), WHT); p.poly(T(box(21, 20, 27, 24)), WHT)
    for b in (box(43, 16, 45, 18), box(43, 26, 45, 28)): p.poly(T(b), YEL)


def rally_jump(p):
    for x in (3, 12, 34, 44): p.rect((x - 1, 0, x + 1, 30), BRN)
    for x in (0, 9, 18, 30, 40, 48): p.circle(x, 1, 7, DGRN)
    p.poly([(0, 30), (16, 34), (48, 44), (48, 48), (0, 48)], TAN); p.rect((0, 46, 47, 47), TAN)
    for x, y, r in ((3, 31, 6), (10, 35, 5), (2, 38, 5), (17, 39, 3)): p.circle(x, y, r, CREAM)
    T = lambda pts: turn(pts, 26, 26, -14)
    for q in ((15, 32), (38, 32)): x, y = map(round, T([q])[0]); tyre(p, x, y, 5, YEL)
    p.poly(T([(5, 31), (5, 22), (10, 20), (14, 13), (28, 13), (34, 20), (45, 22), (46, 31)]), BLUE); p.poly(T([(5, 27), (46, 27), (46, 31), (5, 31)]), WHT)
    p.poly(T([(13, 20), (16, 15), (21, 15), (21, 20)]), INK); p.poly(T([(23, 15), (27, 15), (32, 20), (23, 20)]), INK); p.poly(T(box(3, 16, 10, 17)), RED); p.poly(T(box(15, 11, 27, 13)), RED)
    p.poly(T(box(17, 22, 26, 30)), WHT); x, y = map(round, T([(21, 23)])[0]); p.art(x - 1, y + 1, DIGITS['8'], INK)
    for q in ((45, 21), (46, 25)): x, y = map(round, T([q])[0]); p.circle(x, y, 2, YEL)
    for q in ((15, 32), (38, 32)): x, y = map(round, T([q])[0]); tyre(p, x, y, 5, YEL)


def endurance_racer(p):
    p.rect((0, 12, 47, 18), DPINK); p.rect((0, 19, 47, 25), ORG); p.circle(39, 19, 6, YEL); p.poly([(0, 26), (8, 22), (20, 25), (34, 21), (48, 25), (48, 32), (0, 32)], DPURP)
    p.rect((0, 31, 47, 47), DGREY); p.poly([(44, 35), (48, 32), (48, 42), (44, 38)], YEL); [p.rect((x, 45, x + 5, 47), (RED, WHT)[x // 6 % 2]) for x in range(0, 48, 6)]
    p.poly([(2, 30), (10, 29), (18, 20), (27, 19), (34, 26), (44, 31), (46, 40), (2, 40)], LBLUE); p.poly([(4, 30), (17, 20), (20, 20), (14, 30)], NAVY)           # the tail fin
    p.rect((0, 19, 8, 21), NAVY); p.rect((3, 21, 5, 31), NAVY); p.poly([(20, 27), (22, 21), (27, 21), (32, 27)], INK); p.poly([(2, 35), (26, 30), (46, 37), (46, 40), (2, 40)], RED)
    p.circle(27, 33, 4, WHT); p.art(26, 31, DIGITS['1'], INK); p.rect((41, 33, 45, 35), YEL); tyre(p, 11, 38, 6, GOLD); tyre(p, 37, 38, 6, GOLD)
    spots(p, ((8, 3), (22, 6), (35, 2), (44, 8)), WHT)


def soapbox_racer(p):
    cloud(p, 30, 7); p.poly([(0, 21), (48, 40), (48, 48), (0, 48)], GRN); p.line([(0, 22), (48, 41)], LGRN, 2)
    T = lambda pts: turn(pts, 22, 26, 21)
    p.poly(T([(3, 16), (26, 16), (43, 23), (43, 27), (3, 27)]), TAN); p.poly(T([(3, 21), (40, 21), (43, 23), (3, 23)]), BRN); p.poly(T(box(3, 13, 6, 27)), BRN)   # a crate on pram wheels
    x, y = map(round, T([(16, 10)])[0]); p.poly(T(box(11, 12, 21, 18)), BLUE); p.circle(x, y, 5, CREAM); p.chord((x - 6, y - 7, x + 6, y + 5), 190, 20, RED); p.line([(x - 6, y - 2), (x + 6, y + 1)], RED, 2); p.rect((x + 2, y + 1, x + 3, y + 2), INK)
    p.line(T([(21, 15), (27, 12)]), BLUE, 3); p.line(T([(27, 18), (28, 9)]), INK, 2)
    p.line([(x - 5, y + 5), (x - 13, y + 1)], RED, 3)                        # a scarf
    for q in ((9, 29), (36, 29)): x, y = map(round, T([q])[0]); spoked(p, x, y, 6, INK, WHT, INK, 6)
    for x, y in ((3, 41), (12, 44)): p.rect((x, y - 3, x + 7, y + 3), GOLD); p.rect((x, y, x + 7, y), DGOLD)


def solar_racer(p):
    p.circle(8, 8, 6, YEL); [p.line([at(8, 8, a, 8), at(8, 8, a, 11)], YEL, 2) for a in range(0, 360, 45)]
    p.poly([(0, 26), (14, 20), (26, 26), (40, 19), (48, 24), (48, 30), (0, 30)], RUST); p.rect((0, 29, 47, 47), ORG); p.poly([(18, 29), (30, 29), (48, 46), (48, 48), (0, 48), (0, 44)], DGREY)
    p.poly([(4, 30), (14, 20), (44, 20), (46, 31), (44, 35), (4, 35)], WHT)
    p.poly([(5, 30), (15, 21), (43, 21), (45, 30)], NAVY)                   # the whole deck is cells
    for i in range(1, 5): p.line([(15 + i * 28 / 5, 21), (5 + i * 8, 30)], BLUE)
    for y in (24, 27): p.line([(15 - (y - 21) * 1.1, y), (44, y)], BLUE)
    p.ell((22, 12, 34, 25), LBLUE); p.rect((22, 21, 34, 25), NAVY); p.circle(28, 18, 3, RED); p.rect((25, 18, 31, 19), INK)
    p.rect((4, 31, 46, 32), ORG); p.rect((4, 31, 45, 35), WHT); p.rect((8, 33, 42, 33), RED)
    for x in (12, 37): p.chord((x - 4, 32, x + 4, 40), 0, 180, INK)


def jet_car(p):
    p.poly([(0, 24), (9, 16), (18, 23), (29, 14), (40, 22), (48, 18), (48, 28), (0, 28)], LPURP); p.rect((0, 27, 47, 47), WHT); [p.line([(x, 40 + i % 3 * 3), (x + 8, 40 + i % 3 * 3)], LGREY) for i, x in enumerate(range(0, 48, 7))]
    p.poly([(0, 27), (10, 25), (10, 36), (0, 34)], ORG); p.poly([(3, 30), (10, 27), (10, 34)], YEL)
    p.poly([(10, 24), (28, 22), (47, 32), (47, 34), (28, 37), (10, 37)], BLUE); p.poly([(10, 24), (6, 8), (13, 8), (22, 24)], RED); p.rect((8, 23, 11, 38), INK)        # the fin and the nozzle
    p.poly([(12, 30), (47, 32), (47, 34), (12, 33)], YEL); p.poly([(27, 24), (30, 20), (36, 24), (37, 27)], INK); p.ell((16, 23, 25, 29), LGREY); p.ell((20, 23, 25, 29), INK)
    tyre(p, 17, 38, 4, GREY); tyre(p, 37, 37, 3, GREY, h=1); p.rect((0, 42, 47, 42), LGREY)


def rock_crawler(p):
    p.poly([(0, 0), (12, 0), (8, 16), (0, 24)], RUST); p.poly([(48, 0), (39, 0), (43, 12), (48, 16)], RUST)
    for x, y, a, b in ((-8, 36, 22, 54), (14, 40, 36, 56), (28, 27, 56, 56)): p.ell((x, y, a, b), GREY)
    for x, y in ((2, 40), (18, 43), (36, 31), (41, 38), (31, 42)): p.rect((x, y, x + 5, y + 1), LGREY)
    T = lambda pts: turn(pts, 24, 26, -22)
    p.line(T([(13, 21), (16, 9), (27, 9), (33, 20)]), INK, 2); p.line(T([(21, 9), (22, 21)]), INK, 2); p.poly(T(box(15, 6, 28, 8)), YEL)
    x, y = map(round, T([(25, 15)])[0]); p.circle(x, y, 3, RED); p.rect((x + 1, y, x + 3, y + 1), INK)
    p.poly(T([(8, 20), (33, 19), (43, 22), (43, 28), (8, 28)]), LGRN); p.poly(T([(8, 24), (43, 25), (43, 28), (8, 28)]), DGRN); p.circle(*map(round, T([(42, 22)])[0]), 1, YEL)
    for q in ((9, 32), (40, 32)):
        x, y = map(round, T([q])[0]); [p.circle(*map(round, at(x, y, a, 7)), 1, INK) for a in range(0, 360, 30)]; p.circle(x, y, 7, INK); p.circle(x, y, 4, ORG); p.circle(x, y, 2, INK)


def demolition_derby(p):
    p.rect((0, 8, 47, 20), DPURP); p.bits([(x, 10 + (x * 5) % 8) for x in range(1, 47, 3)], (YEL, CORAL, LBLUE)); [(p.circle(x, 23, 3, INK), p.circle(x, 23, 1, GREY)) for x in range(3, 48, 7)]
    p.rect((0, 26, 47, 47), BRN); spots(p, ((2, 44), (18, 46), (33, 45), (42, 43), (10, 41)), DBRN, 5, 2)
    p.poly([at(24, 24, a * 18 - 90, 16 if a % 2 == 0 else 8) for a in range(20)], YEL); p.poly([at(24, 24, a * 18 - 90, 9 if a % 2 == 0 else 5) for a in range(20)], WHT)
    p.poly([(0, 38), (0, 27), (3, 20), (12, 20), (15, 27), (21, 30), (18, 33), (22, 35), (20, 38)], RED); p.rect((2, 22, 6, 27), INK); p.poly([(8, 22), (11, 22), (13, 27), (8, 27)], INK)
    p.poly([(47, 38), (47, 28), (44, 21), (36, 21), (33, 28), (27, 29), (30, 33), (26, 35), (28, 38)], BLUE); p.rect((42, 23, 45, 28), INK); p.poly([(40, 23), (37, 23), (35, 28), (40, 28)], INK)
    p.art(5, 30, DIGITS['1'], WHT); p.art(9, 30, DIGITS['7'], WHT); p.art(37, 30, DIGITS['8'], WHT); p.art(41, 30, DIGITS['0'], WHT)
    for x in (5, 16, 32, 43): tyre(p, x, 39, 4, LGREY)
    for x, y, r in ((17, 15, 3), (20, 10, 2), (31, 15, 3), (28, 9, 2)): p.circle(x, y, r, LGREY)


def pedal_car(p):
    p.ell((-8, 14, 20, 44), GRN); p.ell((30, 18, 58, 46), GRN); p.rect((0, 36, 47, 47), TAN); p.rect((0, 36, 47, 37), LGRN); [(p.rect((x, 30, x, 36), DGRN), p.daisy(x, 28, WHT, GOLD)) for x in (3, 44)]
    p.rect((14, 18, 22, 30), TEAL); p.circle(19, 12, 6, CREAM); p.chord((12, 4, 26, 18), 180, 360, BRN); p.rect((12, 10, 15, 14), BRN); p.rect((22, 12, 23, 13), INK); p.rect((22, 16, 24, 16), RED)
    p.line([(20, 21), (28, 22)], TEAL, 3); p.line([(28, 27), (31, 18)], INK, 2)
    p.poly([(4, 37), (4, 29), (8, 24), (13, 27), (27, 27), (32, 26), (43, 28), (45, 32), (45, 37)], RED); p.rect((6, 33, 44, 34), WHT); p.rect((43, 28, 46, 36), LGREY); p.circle(41, 27, 2, YEL)
    for x in (12, 37): p.circle(x, 38, 6, INK); p.circle(x, 38, 4, WHT); p.circle(x, 38, 2, RED)


# ---- cars of tomorrow and motorcycles ----
def flying_car(p):
    p.circle(8, 8, 5, YEL)
    for x, y, r in ((2, 43, 7), (12, 45, 7), (24, 46, 6), (35, 45, 7), (46, 43, 8), (40, 11, 3), (44, 12, 4)): p.circle(x, y, r, WHT)
    both(p, lambda m, s: p.poly([(m(8), 20), (m(19), 15), (m(19), 19), (m(8), 27)], DRED))                     # wings out of its sides
    both(p, lambda m, s: (p.circle(m(17), 18, 7, INK), p.circle(m(17), 18, 5, LGREY), [p.line([(m(17), 18), at(m(17), 18, a, 5)], DGREY, 2) for a in (-90, 30, 150)], p.circle(m(17), 18, 2, ORG)))
    both(p, lambda m, s: p.rect((min(m(6), m(10)), 34, max(m(6), m(10)), 40), INK))
    p.poly([(13, 23), (16, 12), (31, 12), (34, 23)], RED); p.poly([(16, 22), (18, 14), (29, 14), (31, 22)], NAVY); p.rrect((11, 22, 36, 36), 3, RED); p.rect((18, 26, 29, 32), INK)
    both(p, lambda m, s: p.rrect((min(m(8), m(11)), 26, max(m(8), m(11)), 30), 1, YEL)); p.rect((11, 33, 36, 34), WHT); p.circle(20, 18, 2, CREAM); p.circle(27, 18, 2, CREAM)


def driverless_taxi(p):
    for x, w, y in ((0, 8, 12), (10, 5, 20), (36, 5, 17), (42, 6, 8)): p.rect((x, y, x + w - 1, 34), PURP); spots(p, [(x + 1, v) for v in range(y + 2, 32, 5)], YEL, 2, 2)
    p.rect((0, 34, 47, 47), DGREY); p.rect((22, 42, 25, 47), WHT)
    for r in (10, 15): p.arc((24 - r, 6 - r, 23 + r, 6 + r), -28, 28, WHT, 2); p.arc((24 - r, 6 - r, 23 + r, 6 + r), 152, 208, WHT, 2)          # it looks all around
    p.rect((20, 7, 27, 11), INK); p.rect((22, 3, 25, 7), TEAL)
    both(p, lambda m, s: p.rect((min(m(11), m(16)), 36, max(m(11), m(16)), 43), INK))
    p.rrect((6, 11, 41, 40), 6, YEL); p.rrect((10, 14, 37, 26), 3, NAVY)
    both(p, lambda m, s: p.rrect((min(m(3), m(10)), 18, max(m(3), m(10)), 26), 2, LGREY))    # two empty seats
    p.rect((10, 25, 37, 26), NAVY); both(p, lambda m, s: p.rrect((min(m(7), m(14)), 29, max(m(7), m(14)), 33), 1, WHT)); both(p, lambda m, s: p.rect((min(m(10), m(12)), 30, max(m(10), m(12)), 32), TEAL))
    p.rrect((15, 35, 32, 38), 1, INK); [p.rect((x, 36, x + 1, 37), WHT) for x in range(17, 32, 4)]


def chopper(p):
    p.circle(10, 15, 9, YEL); p.poly([(0, 30), (0, 21), (12, 21), (15, 30)], DRED); p.poly([(30, 30), (32, 17), (43, 17), (45, 30)], DRED); p.rect((0, 29, 47, 37), TAN); p.rect((0, 37, 47, 47), DGREY); p.rect((2, 44, 14, 45), YEL); p.rect((24, 44, 36, 45), YEL)
    p.line([(26, 17), (40, 36)], LGREY, 3); p.line([(26, 18), (24, 7)], LGREY, 2); p.line([(24, 7), (18, 9)], INK, 3)        # a long fork and high bars
    p.poly([(4, 22), (8, 22), (15, 26), (28, 22), (30, 27), (26, 34), (11, 36)], INK)
    p.poly([(15, 24), (20, 18), (28, 18), (30, 22), (26, 27), (17, 27)], PURP); p.poly([(20, 24), (28, 19), (29, 22), (25, 25)], ORG)
    p.poly([(4, 19), (7, 18), (10, 24), (17, 24), (16, 28), (8, 28)], BRN)
    p.circle(21, 32, 5, LGREY); p.circle(21, 32, 2, INK); p.line([(21, 36), (4, 38)], LGREY, 3); p.circle(30, 20, 2, WHT)
    for x, y, r in ((9, 36, 8), (40, 37, 7)): p.circle(x, y, r, INK); p.circle(x, y, r - 3, LGREY); p.circle(x, y, 1, INK)
    p.line([(13, 36), (4, 39)], LGREY, 1)


def motocross_jump(p):
    p.poly([(0, 36), (10, 30), (26, 33), (38, 26), (48, 30), (48, 48), (0, 48)], GRN); p.poly([(0, 48), (0, 41), (10, 38), (20, 42), (34, 47), (34, 48)], BRN); p.poly([(34, 48), (44, 41), (48, 40), (48, 48)], BRN)
    for x, y, r in ((3, 36, 4), (9, 33, 3), (1, 30, 2)): p.circle(x, y, r, TAN)
    T = lambda pts: turn(pts, 24, 27, -24)
    for q in ((12, 34), (39, 33)): x, y = map(round, T([q])[0]); [p.circle(*map(round, at(x, y, a, 6)), 1, INK) for a in range(0, 360, 36)]; p.circle(x, y, 6, INK); p.circle(x, y, 4, WHT); p.circle(x, y, 1, GREY)
    p.line(T([(12, 34), (22, 29)]), GREY, 3); p.line(T([(32, 18), (39, 33)]), GOLD, 3)
    p.poly(T([(7, 20), (22, 22), (30, 19), (34, 23), (27, 33), (19, 32), (18, 26)]), ORG); p.poly(T([(33, 23), (44, 23), (38, 26)]), ORG); p.poly(T(box(20, 27, 27, 32)), INK)
    p.poly(T([(16, 20), (19, 8), (26, 6), (29, 11), (24, 20)]), BLUE); p.line(T([(25, 10), (31, 14), (34, 16)]), BLUE, 3); p.line(T([(30, 16), (35, 15)]), INK, 2)
    p.line(T([(18, 20), (26, 21), (25, 29)]), WHT, 4); p.line(T([(25, 29), (29, 29)]), INK, 3)
    x, y = map(round, T([(27, 4)])[0]); p.circle(x, y, 5, RED); p.rect((x + 1, y - 1, x + 5, y + 1), INK); p.line([(x + 1, y - 4), (x + 7, y - 4)], WHT, 2)


def racing_motorcycle(p):
    p.rect((0, 10, 47, 15), DGRN); p.rect((0, 30, 47, 33), WHT); [p.rect((x, 30, x + 5, 33), RED) for x in range(0, 48, 12)]; p.rect((0, 34, 47, 47), DGREY)
    for x, y, l in ((0, 5, 12), (0, 19, 7), (0, 24, 5), (36, 20, 11), (40, 5, 7)): p.rect((x, y, x + l, y + 1), LGRN)       # it goes by in a blur
    for x in (10, 38): p.circle(x, 36, 8, INK); p.circle(x, 36, 5, YEL); p.circle(x, 36, 2, INK)
    p.poly([(4, 21), (12, 20), (20, 26), (16, 31), (10, 27)], BLUE); p.line([(10, 36), (21, 33)], LGREY, 3); p.line([(34, 22), (38, 36)], LGREY, 3)
    p.poly([(17, 24), (30, 19), (36, 17), (42, 24), (36, 29), (32, 38), (19, 38), (16, 31)], BLUE); p.poly([(33, 17), (36, 11), (42, 20), (41, 24)], LBLUE); p.poly([(18, 34), (34, 34), (32, 38), (19, 38)], WHT); p.circle(40, 24, 1, YEL)
    p.circle(26, 29, 5, WHT); p.art(25, 27, DIGITS['2'], INK)
    p.poly([(8, 20), (12, 12), (22, 9), (30, 13), (28, 18), (16, 22)], RED); p.line([(26, 14), (33, 21)], RED, 3); p.line([(13, 19), (22, 22), (16, 30)], RED, 4); p.rect((13, 29, 18, 31), INK)     # a rider lying low
    p.circle(32, 10, 5, YEL); p.rect((33, 8, 37, 11), INK)


def pizza_moped(p):
    for x, w, y in ((0, 9, 14), (10, 7, 8), (30, 8, 11), (39, 9, 5)): p.rect((x, y, x + w - 1, 36), NAVY); spots(p, [(x + 2, v) for v in range(y + 2, 32, 6)] + [(x + 5, v) for v in range(y + 5, 32, 6)], GOLD, 2, 2)
    p.rect((0, 36, 47, 47), DGREY); p.rect((2, 44, 12, 45), WHT); p.rect((26, 44, 36, 45), WHT)
    p.rect((1, 10, 18, 26), RED); p.rect((1, 10, 18, 11), WHT); p.poly([(4, 14), (15, 14), (9, 25)], YEL); p.rect((4, 13, 15, 14), BRN); spots(p, ((7, 16), (11, 16), (9, 20)), RED, 2, 2)   # the box and its slice
    p.poly([(4, 29), (22, 27), (26, 33), (35, 34), (38, 20), (41, 20), (41, 38), (6, 38)], TEAL); p.rect((8, 26, 24, 29), BRN); p.line([(36, 19), (40, 16)], INK, 2)
    p.poly([(18, 28), (19, 15), (26, 14), (29, 20), (26, 28)], ORG); p.line([(25, 17), (36, 19)], ORG, 3); p.poly([(20, 25), (31, 25), (33, 35), (29, 35), (27, 29), (20, 29)], NAVY); p.rect((28, 34, 34, 36), WHT)
    p.circle(24, 9, 5, WHT); p.rect((25, 8, 30, 11), CREAM); p.rect((19, 7, 29, 7), RED); p.poly([(42, 22), (48, 18), (48, 30), (42, 26)], YEL); p.circle(41, 24, 2, YEL)
    tyre(p, 10, 39, 6, LGREY); tyre(p, 39, 39, 6, LGREY)


# ---- working vehicles ----
def dolmus(p):
    p.rect((0, 27, 47, 35), BLUE); waves(p, ((3, 31), (42, 30)))
    for x in (4, 42): p.rect((x, 5, x + 2, 30), RED)                        # the bridge behind
    p.arc((5, -24, 43, 19), 0, 180, WHT, 1); p.rect((0, 21, 47, 22), LGREY)
    p.rect((0, 34, 47, 47), DGREY); p.rect((2, 45, 11, 46), WHT); p.rect((26, 45, 35, 46), WHT)
    p.poly([(3, 40), (3, 14), (6, 11), (35, 11), (41, 24), (46, 27), (46, 40)], YEL); p.rrect((14, 6, 29, 12), 1, WHT); p.rect((16, 8, 27, 10), BLUE)    # the sign on its roof
    for i, x in enumerate((6, 14)): p.rect((x, 15, x + 6, 23), NAVY); p.circle(x + 3, 20, 2, (CREAM, BRN)[i]); p.rect((x + 1, 22, x + 5, 23), (RED, WHT)[i])
    p.rect((22, 14, 29, 38), ORG); p.rect((23, 15, 28, 23), NAVY); p.circle(26, 20, 2, CREAM); p.rect((24, 22, 28, 23), TEAL)
    p.poly([(31, 15), (34, 15), (38, 24), (31, 24)], LBLUE); p.rect((3, 28, 21, 30), BLUE); p.rect((30, 28, 46, 30), BLUE); p.rect((44, 31, 46, 34), WHT)
    tyre(p, 12, 40, 5); tyre(p, 37, 40, 5)


def black_cab(p):
    for i, x in enumerate((0, 16, 32)):                                      # a terrace
        p.rect((x, 4, x + 14, 35), (RUST, CREAM, RUST)[i]); [p.rect((x + a, y, x + a + 3, y + 6), SKY) for a in (2, 9) for y in (8, 19)]; p.rect((x, 2, x + 14, 4), DBRN)
    p.rect((0, 34, 47, 47), GREY); p.rect((0, 34, 47, 35), WHT)
    p.poly([(2, 41), (2, 27), (6, 24), (9, 14), (14, 12), (28, 12), (32, 15), (35, 25), (44, 27), (46, 32), (46, 41)], INK)
    p.poly([(9, 24), (12, 15), (19, 15), (19, 24)], LBLUE); p.poly([(22, 15), (29, 15), (32, 24), (22, 24)], LBLUE)
    p.rrect((16, 8, 25, 12), 1, ORG); p.circle(15, 21, 2, TAN); p.rect((12, 22, 18, 24), RED)
    p.rect((3, 31, 45, 32), DGREY); p.rect((20, 15, 20, 39), DGREY); p.circle(44, 30, 2, YEL); p.rect((1, 38, 47, 39), WHT); p.rect((2, 29, 3, 32), RED)
    for x in (12, 37): p.circle(x, 40, 6, INK); p.circle(x, 40, 3, WHT)


def log_truck(p):
    for x, h in ((3, 26), (12, 20), (22, 27), (33, 21), (44, 27)): fir(p, x, 34, h, DGRN)
    p.rect((0, 33, 47, 47), LGRN); p.rect((0, 40, 47, 47), DGREY)
    for x, y in ((6, 28), (14, 28), (22, 28), (10, 21), (18, 21), (14, 14)): p.circle(x, y, 4, BRN); p.circle(x, y, 3, TAN); p.circle(x, y, 1, BRN)
    p.rect((0, 12, 1, 35), INK); p.rect((27, 12, 28, 35), INK); p.rect((0, 33, 46, 37), INK)
    p.poly([(30, 36), (30, 15), (38, 15), (41, 24), (46, 25), (47, 37), (30, 37)], RED); p.poly([(33, 18), (37, 18), (39, 25), (33, 25)], LBLUE); p.rect((30, 6, 31, 15), LGREY); p.rect((30, 28, 46, 29), WHT); p.rect((45, 30, 47, 33), YEL)
    for x in (6, 16, 40): tyre(p, x, 39, 5)


def watermelon_truck(p):
    p.ell((-10, 22, 24, 44), LGRN); p.ell((20, 20, 58, 44), LGRN); p.rect((0, 35, 47, 47), TAN); p.circle(42, 7, 4, YEL)
    for x, y in ((4, 20), (12, 21), (20, 20), (8, 13), (16, 13), (12, 6)):  # a heap of them
        p.circle(x, y, 5, DGRN); p.circle(x, y, 4, GRN); p.rect((x - 2, y - 3, x - 2, y + 3), DGRN); p.rect((x + 2, y - 3, x + 2, y + 3), DGRN)
    p.rect((0, 23, 26, 35), BLUE); p.rect((0, 23, 26, 24), WHT); p.rect((0, 29, 26, 29), WHT)
    p.poly([(27, 36), (27, 13), (36, 13), (41, 23), (46, 25), (46, 36)], BLUE); p.poly([(30, 16), (35, 16), (38, 23), (30, 23)], LBLUE); p.rect((0, 35, 47, 37), INK); p.circle(44, 28, 2, YEL)
    tyre(p, 9, 38, 5, WHT); tyre(p, 37, 38, 5, WHT)
    p.chord((16, 32, 30, 46), 0, 180, DGRN); p.chord((17, 33, 29, 45), 0, 180, WHT); p.chord((18, 34, 28, 44), 0, 180, RED); spots(p, ((21, 41), (24, 42), (26, 40)), INK)   # and one cut open


def moving_truck(p):
    p.rect((30, 12, 47, 34), LGRN); p.poly([(28, 13), (39, 3), (48, 11), (48, 13)], RED); p.rect((33, 17, 37, 22), YEL); p.rect((41, 20, 46, 34), DBRN)
    p.rect((0, 34, 47, 47), GREY); p.rrect((1, 5, 29, 38), 1, ORG); p.rect((4, 9, 26, 35), DBRN)   # the open back
    p.rrect((5, 25, 20, 34), 2, TEAL); p.rect((7, 21, 18, 28), TEAL); p.rect((12, 22, 12, 30), INK)                      # a sofa, boxes, a lamp, a plant
    p.rect((20, 27, 26, 34), TAN); p.rect((23, 27, 23, 30), RED); p.rect((19, 20, 25, 26), TAN); p.rect((22, 20, 22, 23), RED)
    p.poly([(6, 17), (8, 11), (12, 11), (14, 17)], YEL); p.rect((10, 17, 10, 21), YEL); p.rect((20, 15, 24, 19), RED); [leaf(p, 22, 16, dx, dy, LGRN) for dx, dy in ((-4, -6), (0, -7), (4, -5))]
    p.rect((2, 36, 28, 39), INK); tyre(p, 6, 41, 4); tyre(p, 24, 41, 4)
    p.poly([(28, 36), (30, 36), (46, 45), (42, 46)], INK)
    p.circle(38, 24, 3, CREAM); p.rect((35, 20, 41, 22), BLUE); p.rect((35, 28, 41, 36), BLUE); p.rect((35, 36, 36, 42), INK); p.rect((39, 36, 40, 42), INK); p.rect((29, 27, 36, 33), TAN); p.rect((32, 27, 33, 30), RED)   # one box more


def road_train(p):
    p.circle(9, 11, 6, YEL); p.poly([(0, 24), (0, 19), (20, 17), (34, 19), (36, 24)], DPURP); p.rect((0, 23, 47, 47), RUST); p.poly([(8, 23), (11, 23), (46, 48), (8, 48)], DGREY)
    for i, (x, y, w, h) in enumerate(((9, 15, 7, 8), (12, 12, 11, 14), (16, 8, 15, 21))): p.rect((x, y, x + w, y + h), (TEAL, WHT, TEAL)[i]); p.rect((x, y + h, x + w, y + h + 1), INK)   # trailer after trailer
    for x in (20, 24, 28): p.rect((x, 9, x, 28), WHT)
    p.rrect((20, 8, 43, 40), 2, WHT); p.rect((20, 22, 43, 24), PURP); p.rrect((23, 12, 40, 20), 1, NAVY); [p.rect((x, 6, x + 1, 8), ORG) for x in (22, 27, 32, 37, 41)]; p.rect((17, 3, 18, 26), LGREY); p.rect((45, 3, 46, 26), LGREY)
    p.rect((25, 25, 38, 35), PURP); [p.rect((26, y, 37, y), WHT) for y in (27, 29, 31, 33)]; p.circle(22, 30, 2, YEL); p.circle(41, 30, 2, YEL)
    p.rect((20, 40, 25, 46), INK); p.rect((38, 40, 43, 46), INK); p.rect((18, 33, 45, 34), LGREY); p.rect((18, 38, 45, 39), LGREY); [p.rect((x, 27, x + 1, 40), LGREY) for x in (19, 27, 35, 43)]   # the bull bar
    for x, y, r in ((3, 32, 3), (1, 42, 4), (9, 46, 3), (46, 46, 3)): p.chord((x - r, y - r, x + r, y + r), 180, 360, OLIVE)


def painted_truck(p):
    p.poly([(0, 30), (12, 16), (22, 26), (36, 12), (48, 24), (48, 34), (0, 34)], LPURP); p.rect((0, 32, 47, 47), TAN)
    p.rect((1, 12, 30, 37), RED); p.poly([(1, 12), (1, 8), (8, 5), (15, 8), (22, 5), (30, 8), (30, 12)], GOLD)
    for i, x in enumerate((3, 12, 21)): p.rect((x, 14, x + 7, 24), (TEAL, YEL, TEAL)[i])
    for x in (7, 25): p.daisy(x, 19, WHT, RED)
    p.daisy(16, 19, RED, WHT)
    for i, x in enumerate(range(2, 30, 4)): p.poly([(x, 26), (x + 4, 26), (x + 2, 30)], (YEL, WHT)[i % 2]); p.circle(x + 2, 33, 1, (GOLD, TEAL)[i % 2])
    p.poly([(30, 38), (30, 8), (33, 1), (46, 1), (44, 8), (44, 20), (47, 24), (47, 38)], BLUE); p.poly([(33, 3), (43, 3), (41, 8), (33, 8)], GOLD); [p.rect((x, 4, x + 1, 6), RED) for x in (34, 38, 41)]   # its high crown
    p.rect((33, 11, 42, 19), NAVY); p.rect((33, 11, 42, 12), WHT); [p.circle(x, 24, 1, YEL) for x in (33, 38, 43)]; p.rect((31, 28, 46, 30), GOLD); p.rect((31, 33, 46, 34), RED); p.rect((0, 37, 47, 39), INK)
    for x in range(1, 47, 4): p.rect((x, 39, x, 42), GREY)                  # chains that jingle
    for x in (9, 20, 39): tyre(p, x, 41, 5, YEL)


def milk_truck(p):
    p.rect((0, 6, 12, 34), RUST); p.rect((3, 14, 9, 34), TEAL); p.rect((7, 24, 8, 25), YEL); p.rect((0, 34, 47, 47), GREY); p.rect((0, 34, 12, 36), LGREY)     # a front door
    p.poly([(1, 42), (1, 30), (28, 30), (28, 42)], WHT); p.rect((11, 9, 47, 12), BLUE); p.rect((12, 12, 13, 31), BLUE)
    p.rect((14, 13, 27, 29), NAVY)
    for y in (14, 22):                                                      # crates of bottles
        for x in (15, 19, 23): p.rect((x, y + 1, x + 2, y + 5), WHT); p.rect((x, y, x + 2, y), GOLD)
        p.rect((14, y + 4, 27, y + 7), RED)
    p.poly([(28, 41), (28, 12), (42, 12), (46, 26), (46, 41)], WHT); p.poly([(31, 15), (40, 15), (43, 25), (31, 25)], NAVY); p.circle(36, 20, 3, CREAM); p.rect((32, 23, 40, 25), LGREY); p.rect((33, 16, 39, 17), LGREY)
    p.rect((1, 34, 46, 36), BLUE); p.circle(44, 31, 1, YEL); tyre(p, 11, 41, 5, LGREY); tyre(p, 37, 41, 5, LGREY)


def open_top_bus(p):
    p.rect((3, 8, 9, 34), TAN); p.poly([(2, 8), (6, 0), (10, 8)], TEAL); p.circle(6, 13, 2, WHT); p.rect((6, 12, 6, 13), INK); p.chord((32, 8, 52, 34), 180, 360, TAN); p.rect((30, 21, 47, 34), TAN)     # sights of the town
    p.rect((0, 34, 47, 47), DGREY); p.rect((2, 45, 10, 46), WHT); p.rect((24, 45, 32, 46), WHT)
    for i, (x, h, b, k) in enumerate(((6, CREAM, TEAL, RED), (13, BRN, YEL, INK), (20, CREAM, WHT, BLUE), (28, TAN, BLUE, INK), (36, CREAM, TEAL, YEL))): p.circle(x, 13, 2, h); p.rect((x - 2, 10, x + 2, 11), k); p.rect((x - 2, 16, x + 2, 20), b)
    p.line([(22, 16), (26, 11)], CREAM, 1); p.rect((26, 8, 28, 10), INK)      # someone takes a picture
    p.rrect((2, 18, 45, 41), 2, RED); p.rect((2, 20, 45, 21), WHT); p.rect((2, 34, 45, 35), WHT)
    for x in (5, 12, 19, 26): p.rect((x, 24, x + 5, 31), LBLUE)
    p.rect((33, 24, 37, 39), INK); p.rect((34, 25, 36, 38), LBLUE); p.rect((40, 24, 45, 32), LBLUE); p.rect((44, 36, 45, 38), YEL); tyre(p, 11, 41, 4); tyre(p, 29, 41, 4)


def flower_van(p):
    p.rect((0, 37, 47, 47), LGREY); p.rect((0, 37, 47, 38), WHT)
    p.poly([(2, 40), (2, 13), (6, 9), (35, 9), (41, 21), (46, 25), (46, 40)], PINK); p.poly([(37, 13), (38, 13), (41, 21), (34, 21), (34, 13)], LBLUE); p.rect((2, 29, 46, 30), WHT)
    p.rect((5, 15, 30, 34), DBRN); p.poly([(3, 7), (33, 7), (35, 15), (1, 15)], WHT); [p.poly([(x, 7), (x + 3, 7), (x + 3, 15), (x, 15)], RED) for x in range(4, 33, 6)]   # the shop in its side
    for i, x in enumerate((8, 14, 20, 26)):
        p.rect((x - 2, 21, x + 2, 24), (TEAL, GREY, TEAL, GREY)[i]); p.circle(x, 18, 2, (YEL, RED, WHT, PURP)[i]); p.rect((x - 2, 31, x + 2, 34), (GREY, TEAL, GREY, TEAL)[i]); p.circle(x, 28, 2, (PURP, WHT, YEL, RED)[i])
    p.circle(44, 28, 2, YEL); tyre(p, 11, 40, 5, WHT); tyre(p, 38, 40, 5, WHT)
    for x, c in ((19, YEL), (25, RED), (31, PURP)): p.rect((x - 2, 41, x + 2, 46), TEAL); p.circle(x, 39, 2, c); p.circle(x - 2, 38, 1, c); p.circle(x + 2, 37, 1, c)


def horse_box(p):
    p.rect((0, 30, 47, 47), GRN); [(p.rect((x, 24, x + 1, 36), WHT)) for x in (1, 45)]; p.rect((0, 26, 47, 27), WHT); p.rect((0, 31, 47, 32), WHT); p.rect((0, 39, 47, 47), TAN); cloud(p, 33, 5)
    p.rrect((1, 9, 31, 39), 2, DRED); p.rect((1, 30, 31, 32), GOLD)
    for x, c, m in ((4, BRN, INK), (18, LGREY, GREY)):                      # two passengers look out
        p.rect((x, 12, x + 10, 24), DBRN); p.poly([(x + 1, 24), (x + 2, 15), (x + 5, 12), (x + 9, 18), (x + 12, 21), (x + 11, 25), (x + 7, 24), (x + 6, 27), (x + 1, 27)], c); p.poly([(x + 1, 24), (x + 1, 14), (x + 4, 11), (x + 4, 18)], m); p.rect((x + 6, 17, x + 6, 18), INK if c != BRN else WHT); p.rect((x, 26, x + 10, 27), DBRN)
    p.poly([(31, 39), (31, 15), (39, 15), (43, 25), (47, 27), (47, 39)], WHT); p.poly([(33, 18), (38, 18), (41, 25), (33, 25)], SKY); p.rect((31, 30, 47, 32), GOLD); p.circle(45, 29, 1, YEL); p.rect((0, 38, 47, 39), INK)
    tyre(p, 9, 40, 5); tyre(p, 39, 40, 5)


def snow_groomer(p):
    p.circle(39, 8, 5, CREAM); spots(p, ((5, 4), (16, 8), (27, 3), (46, 18), (3, 14)), WHT); p.poly([(0, 22), (14, 11), (26, 22), (34, 17), (48, 26), (48, 32), (0, 32)], PURP); p.poly([(10, 14), (14, 11), (18, 14), (14, 16)], WHT)
    p.rect((0, 29, 47, 47), WHT); [p.rect((0, y, 12, y), SKY) for y in range(34, 48, 3)]                                   # it combs the slope
    p.poly([(40, 21), (48, 15), (48, 33), (40, 27)], YEL)
    p.poly([(12, 32), (12, 23), (18, 22), (19, 12), (32, 12), (36, 22), (38, 24), (38, 32)], RED); p.rect((22, 15, 25, 22), SKY); p.poly([(27, 15), (31, 15), (34, 22), (27, 22)], SKY); p.rect((18, 10, 33, 12), INK); [p.rect((x, 8, x + 1, 9), ORG) for x in (20, 26, 31)]; p.circle(38, 24, 2, YEL)
    p.rrect((9, 31, 38, 41), 5, INK); [tyre(p, x, 36, 3, GREY, GREY) for x in (14, 20, 26, 33)]
    p.poly([(40, 30), (45, 30), (42, 36), (46, 43), (41, 43), (38, 36)], ORG); p.poly([(1, 32), (9, 32), (9, 36), (3, 38)], ORG)


def mining_truck(p):
    p.poly([(0, 20), (48, 12), (48, 48), (0, 48)], TAN); [p.poly([(0, y), (48, y - 8), (48, y - 6), (0, y + 2)], RUST) for y in (24, 32)]; p.rect((0, 41, 47, 47), BRN)
    p.ell((8, 0, 39, 16), DGREY); p.circle(17, 3, 4, GREY); p.circle(30, 4, 4, GREY); p.poly([(3, 6), (44, 6), (40, 17), (7, 17)], GOLD); p.rect((3, 6, 44, 8), YEL)   # a full bed
    both(p, lambda m, s: (p.rrect((min(m(10), m(20)), 22, max(m(10), m(20)), 45), 4, INK), p.rect((min(m(13), m(17)), 26, max(m(13), m(17)), 41), DGREY)))
    p.rect((11, 16, 36, 36), YEL); p.rect((8, 20, 39, 22), GOLD); p.rect((13, 12, 23, 20), YEL); p.rect((14, 13, 22, 19), SKY); p.rect((16, 25, 31, 34), INK); [p.rect((17, y, 30, y), GREY) for y in (27, 30, 33)]
    p.rect((11, 35, 36, 38), GOLD); p.rect((12, 24, 14, 26), WHT); p.rect((33, 24, 35, 26), WHT); p.line([(14, 38), (11, 46)], WHT); p.line([(17, 38), (14, 46)], WHT); [p.line([(13 - i, 40 + i * 2), (16 - i, 40 + i * 2)], WHT) for i in range(3)]   # its ladder
    p.rect((21, 41, 29, 45), RED); p.rect((22, 39, 26, 41), RED); p.rect((23, 40, 25, 41), SKY); p.circle(23, 45, 1, INK); p.circle(28, 45, 1, INK)   # a car beside it, to show how big


def lifeguard_truck(p):
    p.rect((0, 21, 47, 29), BLUE); waves(p, ((2, 24), (20, 26), (41, 24))); p.rect((0, 29, 47, 47), CREAM)
    p.rect((2, 11, 14, 20), WHT); p.poly([(0, 11), (8, 4), (16, 11)], RED); p.rect((5, 13, 11, 18), TEAL); p.line([(3, 20), (1, 34)], BRN, 2); p.line([(13, 20), (15, 34)], BRN, 2)    # the watchtower
    p.rect((17, 16, 42, 17), INK); p.ell((16, 9, 46, 14), WHT); p.rect((24, 10, 27, 13), RED); p.rect((35, 10, 38, 13), RED)      # the rescue board
    p.poly([(3, 40), (3, 27), (17, 27), (20, 18), (33, 18), (38, 27), (46, 29), (46, 40)], YEL); p.rect((22, 20, 27, 26), LBLUE); p.poly([(29, 20), (32, 20), (35, 26), (29, 26)], LBLUE); p.rect((3, 32, 46, 34), RED)
    p.circle(10, 25, 4, ORG) ; p.circle(10, 25, 2, WHT); p.rect((3, 27, 17, 31), YEL); p.circle(44, 30, 1, WHT); p.rect((26, 16, 29, 18), RED); tyre(p, 12, 40, 6); tyre(p, 37, 40, 6)


def news_van(p):
    for x, w, y in ((0, 7, 18), (30, 8, 14), (39, 9, 20)): p.rect((x, y, x + w - 1, 36), DPURP); spots(p, [(x + 1, v) for v in range(y + 2, 34, 5)] + [(x + 4, v) for v in range(y + 4, 34, 5)], GOLD, 2, 2)
    p.rect((0, 36, 47, 47), DGREY); p.rect((14, 9, 15, 17), LGREY)
    p.chord((7, -1, 23, 15), 90, 270, WHT); p.rect((15, 6, 21, 7), LGREY); p.rect((21, 5, 23, 8), RED); [p.arc((22 - r, 6 - r, 22 + r, 7 + r), -38, 38, YEL, 2) for r in (6, 11)]   # the dish and its waves
    p.poly([(2, 41), (2, 18), (5, 16), (25, 16), (31, 27), (35, 30), (35, 41)], WHT); p.poly([(21, 19), (24, 19), (28, 27), (21, 27)], SKY); p.rect((5, 20, 17, 28), RED); p.art(6, 22, ('##### #...#', '..#.. #...#', '..#.. #...#', '..#.. .#.#.', '..#.. ..#..'), WHT); p.rect((2, 32, 35, 34), BLUE)
    tyre(p, 9, 41, 5); tyre(p, 28, 41, 5)
    p.circle(42, 25, 3, CREAM); p.chord((38, 20, 46, 28), 180, 360, ORG); p.rect((39, 29, 45, 38), TEAL); p.rect((39, 38, 41, 46), INK); p.rect((43, 38, 45, 46), INK); p.line([(40, 32), (37, 29)], TEAL, 2); p.rect((36, 26, 38, 29), INK)   # live from the street


# ---- scenes of the road ----
def topcar(p, x, y, c, glass=NAVY, up=True, h=12):                          # a car from above, its middle at (x, y)
    p.rrect((x - 3, y - h // 2, x + 3, y + h // 2), 2, c); p.rect((x - 2, y - 2, x + 2, y + 2), glass); p.rect((x - 2, y - (0 if up else 1), x + 2, y + (1 if up else 0)), c)
    f = y - h // 2 if up else y + h // 2; p.rect((x - 3, f, x - 2, f), YEL); p.rect((x + 2, f, x + 3, f), YEL)


def car_under_snow(p):
    for x, h in ((-4, 14), (40, 15)): p.rect((x, h, x + 12, 34), PURP); p.poly([(x - 2, h), (x + 6, h - 7), (x + 14, h)], WHT); p.rect((x + 3, h + 5, x + 8, h + 10), YEL)   # houses
    p.rect((0, 32, 47, 47), WHT)
    p.poly([(3, 43), (3, 31), (13, 27), (17, 19), (33, 19), (38, 28), (45, 32), (45, 43)], BLUE); p.poly([(17, 27), (19, 22), (24, 22), (24, 27)], NAVY); p.poly([(27, 22), (32, 22), (35, 27), (27, 27)], NAVY)
    p.ell((13, 12, 36, 23), WHT); p.ell((1, 24, 16, 34), WHT); p.ell((34, 25, 47, 35), WHT); p.rect((18, 24, 24, 24), WHT); p.rect((27, 25, 35, 26), WHT)     # a thick white blanket
    for x in (12, 36): p.circle(x, 42, 5, INK); p.circle(x, 42, 2, LGREY)
    p.rect((0, 43, 47, 47), WHT); p.circle(43, 38, 1, YEL); p.rect((23, 27, 24, 41), BRN); p.rect((21, 26, 26, 27), BRN); p.rect((20, 38, 27, 46), RED)                     # the shovel waits
    spots(p, ((5, 3), (14, 6), (26, 2), (31, 8), (44, 4), (7, 16), (38, 15)), WHT, 2, 2)


def car_wash(p):
    p.rect((0, 0, 47, 6), YEL); [p.rect((x, 0, x + 3, 6), RED) for x in range(2, 48, 8)]; p.rect((0, 38, 47, 47), GREY)
    for x0, c, k in ((0, RED, CORAL), (38, BLUE, SKY)): p.rect((x0, 7, x0 + 9, 43), c); [p.line([(x0, y), (x0 + 9, y + 4)], k, 2) for y in range(6, 42, 6)]   # two tall brushes
    p.rect((11, 9, 36, 13), BLUE); [p.line([(x, 9), (x + 2, 13)], SKY, 2) for x in range(12, 36, 5)]
    both(p, lambda m, s: p.rect((min(m(6), m(11)), 37, max(m(6), m(11)), 43), INK))
    p.poly([(13, 27), (16, 16), (31, 16), (34, 27)], ORG); p.poly([(16, 26), (18, 18), (29, 18), (31, 26)], NAVY); p.rrect((11, 26, 36, 40), 3, ORG); p.rect((18, 30, 29, 35), INK); p.rect((11, 37, 36, 38), LGREY)
    both(p, lambda m, s: p.circle(m(9), 32, 2, YEL))
    for x, y, r in ((12, 19, 3), (17, 14, 3), (34, 22, 4), (11, 26, 2), (30, 15, 2), (22, 28, 2), (12, 42, 3), (20, 43, 4), (29, 44, 3), (36, 41, 3)): p.circle(x, y, r, WHT)


def drive_in_cinema(p):
    spots(p, ((2, 3), (45, 5), (3, 20), (44, 22)), WHT)
    p.rect((5, 2, 42, 27), INK); p.rect((7, 4, 40, 25), CORAL); p.rect((9, 27, 11, 34), INK); p.rect((36, 27, 38, 34), INK)
    p.poly([(7, 25), (7, 19), (15, 15), (24, 20), (34, 14), (40, 18), (40, 25)], PURP); p.circle(15, 11, 4, YEL)
    p.poly([(23, 25), (23, 14), (25, 8), (33, 8), (35, 14), (35, 25)], LGRN); p.rect((26, 11, 28, 13), WHT); p.rect((31, 11, 33, 13), WHT); p.rect((27, 12, 28, 13), INK); p.rect((31, 12, 32, 13), INK); p.rect((26, 17, 33, 19), INK); [p.rect((x, 17, x, 17), WHT) for x in (27, 29, 31, 33)]; p.rect((20, 14, 22, 17), LGRN); p.rect((36, 14, 38, 17), LGRN)   # a monster film
    p.rect((0, 33, 47, 47), DGRN)
    for x, c in ((8, RED), (24, YEL), (40, TEAL)): p.poly([(x - 5, 37), (x - 3, 31), (x + 3, 31), (x + 5, 37)], c); p.rect((x - 3, 33, x + 3, 36), NAVY); p.rrect((x - 7, 37, x + 7, 44), 2, c); p.rect((x - 6, 44, x - 4, 46), INK); p.rect((x + 4, 44, x + 6, 46), INK); p.rect((x - 6, 39, x - 4, 40), ORG); p.rect((x + 4, 39, x + 6, 40), ORG); p.rect((x - 2, 40, x + 2, 42), WHT)


def car_on_a_lift(p):
    p.rect((0, 40, 47, 47), GREY); [p.rect((x, 3, x + 9, 12), BLUE) for x in (3, 34)]; p.rect((6, 5, 7, 10), LGREY); p.rect((10, 5, 10, 10), LGREY); p.rect((36, 5, 41, 6), LGREY); p.rect((36, 9, 41, 10), LGREY)
    p.rect((3, 14, 6, 42), DGREY); p.rect((41, 14, 44, 42), DGREY); p.rect((1, 41, 8, 43), INK); p.rect((39, 41, 46, 43), INK); p.rect((6, 23, 41, 25), YEL)   # two posts and the arms
    p.poly([(6, 21), (6, 13), (13, 11), (18, 4), (29, 4), (35, 11), (42, 14), (42, 21)], RED); p.poly([(16, 11), (19, 6), (23, 6), (23, 11)], SKY); p.poly([(25, 6), (28, 6), (32, 11), (25, 11)], SKY)
    tyre(p, 13, 22, 4); tyre(p, 35, 22, 4); p.rect((19, 21, 29, 22), INK)
    p.circle(24, 30, 3, CREAM); p.rect((20, 26, 28, 28), ORG); p.rect((20, 33, 28, 40), BLUE); p.rect((20, 40, 22, 46), BLUE); p.rect((26, 40, 28, 46), BLUE); p.line([(28, 34), (33, 29)], BLUE, 3); p.line([(33, 30), (35, 25)], LGREY, 2)   # the mechanic under it
    p.rect((9, 36, 16, 42), RED); p.rect((9, 38, 16, 38), INK); p.rect((11, 34, 14, 35), INK)


def mountain_hairpins(p):
    p.poly([(28, 9), (38, 0), (48, 8), (48, 20), (28, 20)], LPURP); p.poly([(34, 4), (38, 0), (42, 4), (38, 6)], WHT); cloud(p, 2, 4)
    p.poly([(0, 48), (0, 26), (10, 12), (22, 9), (34, 14), (48, 24), (48, 48)], GRN); p.poly([(0, 26), (10, 12), (22, 9), (16, 20), (4, 34), (0, 36)], LGRN)
    R = [(22, 11), (30, 15), (12, 20), (10, 23), (38, 28), (40, 31), (6, 36), (5, 40), (48, 45)]
    for w, c in ((6, WHT), (4, DGREY)): thick(p, R, c, w)                   # the road winds down
    for x, y, c in ((26, 18, RED), (20, 24, YEL), (26, 34, ORG), (20, 40, BLUE)): p.rect((x, y - 3, x + 5, y), c); p.rect((x + 1, y - 4, x + 4, y - 3), c); p.rect((x + 1, y + 1, x + 1, y + 1), INK); p.rect((x + 4, y + 1, x + 4, y + 1), INK)
    for x, y in ((44, 28), (2, 30), (43, 39), (34, 24), (3, 47), (14, 47)): fir(p, x, y, 8, DGRN)


def cloverleaf(p):
    for x, y in ((3, 3), (44, 4), (4, 44), (43, 43), (24, 2)): p.circle(x, y, 2, DGRN)
    for x in (13, 34):                                                      # four loops
        for y in (13, 34): p.ell((x - 10, y - 10, x + 10, y + 10), LGREY); p.ell((x - 6, y - 6, x + 6, y + 6), LGRN); p.circle(x, y, 2, DGRN)
    p.rect((0, 19, 47, 28), DGREY); p.rect((0, 23, 47, 24), YEL); p.rect((18, 0, 29, 47), WHT); p.rect((19, 0, 28, 47), DGREY); p.rect((23, 0, 24, 47), YEL)     # and the bridge over the middle
    for x, y, c in ((20, 6, RED), (20, 35, BLUE), (26, 14, WHT), (26, 42, ORG)): p.rect((x, y, x + 1, y + 4), c)
    for x, y, c in ((5, 20, BLUE), (36, 20, ORG), (11, 26, RED), (40, 26, WHT)): p.rect((x, y, x + 4, y + 1), c)


def traffic_jam(p):
    for x in (11, 35): [p.rect((x, y, x + 1, y + 4), WHT) for y in range(1, 48, 9)]
    p.rect((23, 0, 24, 47), YEL)
    for x, ys in ((5, (4, 18, 33, 47)), (17, (-1, 13, 27, 41)), (30, (6, 20, 34, 48)), (42, (1, 15, 29, 43))):
        for i, y in enumerate(ys): topcar(p, x, y, (RED, SKY, ORG, GRN, WHT, PURP)[(i * 5 + x) % 6], INK, x > 24)
    topcar(p, 30, 27, YEL, INK, True, 24); p.rect((27, 15, 33, 39), YEL); p.rect((28, 18, 32, 19), INK); [p.rect((28, y, 32, y + 1), ORG) for y in (23, 29, 35)]   # a school bus in the middle of it


def fog_headlights(p):
    for x, h in ((5, 30), (14, 23), (36, 25), (44, 33)): fir(p, x, 33, h, GREY)
    p.ell((-12, 16, 24, 26), WHT); p.ell((26, 10, 60, 19), WHT); p.rect((0, 32, 47, 47), GREY); p.poly([(18, 32), (29, 32), (44, 48), (3, 48)], DGREY)
    both(p, lambda m, s: p.poly([(m(8), 29), (m(30), 38), (m(24), 48), (m(4), 48), (m(6), 32)], CREAM))         # two beams
    both(p, lambda m, s: p.rect((min(m(7), m(11)), 34, max(m(7), m(11)), 39), INK))
    p.poly([(14, 24), (17, 14), (30, 14), (33, 24)], NAVY); p.poly([(17, 23), (19, 16), (28, 16), (30, 23)], GREY); p.rrect((11, 23, 36, 36), 3, NAVY); p.rect((18, 28, 29, 32), INK)
    both(p, lambda m, s: (p.circle(m(8), 29, 4, WHT), p.circle(m(8), 29, 3, YEL)))
    p.ell((-10, 40, 12, 52), WHT); p.ell((34, 41, 58, 53), WHT)


def light_trails(p):
    p.circle(8, 7, 4, CREAM)
    for x, w, y, c in ((0, 6, 20, PURP), (7, 7, 13, DPURP), (15, 6, 22, PURP), (22, 7, 8, DPURP), (30, 7, 17, PURP), (38, 10, 11, DPURP)): p.rect((x, y, x + w - 1, 32), c); spots(p, [(x + 1, v) for v in range(y + 2, 28, 5)] + [(x + 4, v) for v in range(y + 4, 28, 5)], GOLD, 1, 2)
    p.rect((0, 27, 47, 47), INK)
    for i, (c, w) in enumerate(((RED, 2), (ORG, 2), (RED, 2))): p.line([(25, 28), (18 - i * 4, 34), (9 - i * 7, 41), (-4 - i * 12, 48)], c, w)
    for i, (c, w) in enumerate(((YEL, 2), (WHT, 2), (YEL, 2))): p.line([(28, 28), (32 + i * 4, 34), (38 + i * 7, 41), (48 + i * 12, 48)], c, w)
    p.line([(26, 28), (22, 35), (17, 48)], RED, 2); p.line([(27, 28), (28, 35), (32, 48)], WHT, 2)


def rainy_windshield(p):
    for x, y, r, c in ((7, 10, 5, RED), (20, 7, 4, ORG), (35, 9, 6, RED), (43, 20, 4, YEL), (14, 21, 4, YEL), (27, 19, 5, GRN)): p.circle(x, y, r, c)   # lights, blurred
    for x, y in ((3, 3), (13, 4), (28, 4), (42, 3), (2, 19), (20, 15), (35, 20), (9, 28), (22, 27), (34, 28), (45, 29), (15, 13), (40, 13), (29, 11), (6, 24), (46, 9)): p.rect((x, y, x + 1, y + 2), SKY); p.rect((x, y + 2, x + 1, y + 2), WHT)
    p.line([(20, 36), (8, 15)], INK, 2); p.line([(42, 36), (30, 15)], INK, 2)
    p.ell((-6, 33, 54, 60), DBRN); p.rect((0, 40, 47, 47), DBRN); p.rrect((3, 38, 27, 47), 3, INK); p.circle(10, 43, 4, WHT); p.circle(20, 43, 4, WHT); p.line([(10, 43), (12, 40)], RED, 1); p.line([(20, 43), (17, 41)], RED, 1)
    p.rect((32, 41, 44, 45), INK); [p.rect((x, 42, x + 1, 44), ORG) for x in (34, 38, 42)]
    p.rect((19, 0, 28, 3), INK); p.rect((20, 0, 27, 2), LGREY)
    p.arc((0, 35, 30, 65), 180, 360, BRN, 3)


def tree_on_the_roof(p):
    p.ell((-12, 24, 22, 44), WHT); p.ell((20, 22, 62, 44), WHT); p.rect((0, 34, 47, 47), WHT); p.rect((0, 43, 47, 47), LGREY)
    p.poly([(1, 10), (14, 2), (13, 6), (26, 2), (25, 6), (38, 5), (37, 8), (46, 11), (37, 14), (38, 17), (25, 15), (26, 18), (13, 16), (14, 19)], DGRN); p.rect((0, 9, 3, 12), BRN); p.line([(5, 10), (40, 11)], GRN, 2)   # a fir, tied down
    for x in (15, 29): p.rect((x, 3, x + 1, 20), RED)
    p.poly([(3, 40), (3, 28), (12, 26), (15, 19), (31, 19), (37, 27), (45, 29), (46, 40)], RED); p.poly([(14, 26), (17, 21), (22, 21), (22, 26)], NAVY); p.poly([(25, 21), (30, 21), (34, 26), (25, 26)], NAVY); p.rect((3, 33, 46, 34), DRED); p.circle(44, 31, 1, YEL)
    p.circle(29, 25, 1, TAN); tyre(p, 12, 40, 5); tyre(p, 37, 40, 5); spots(p, ((4, 2), (42, 3), (3, 22), (44, 20), (9, 24), (40, 24), (47, 8)), WHT, 2, 2)


def holiday_luggage(p):
    p.circle(42, 7, 5, YEL); p.ell((-12, 24, 26, 44), LGRN); p.ell((22, 27, 60, 46), LGRN); road(p, 38)
    for b, c, k in (((11, 15, 23, 21), ORG, WHT), ((24, 14, 35, 21), RED, WHT), ((13, 8, 22, 14), TEAL, WHT), ((23, 7, 33, 13), YEL, RED), ((16, 2, 27, 7), PURP, WHT)): p.rrect(b, 1, c); p.rect((b[0] + 2, b[1], b[0] + 3, b[3]), k); p.rect((b[2] - 3, b[1], b[2] - 2, b[3]), k)   # case upon case
    p.line([(10, 22), (16, 2)], INK, 1); p.line([(36, 22), (28, 2)], INK, 1); p.circle(8, 18, 3, RED); p.circle(8, 18, 1, WHT)
    p.poly([(3, 41), (3, 30), (9, 28), (12, 21), (33, 21), (38, 29), (45, 31), (46, 41)], BLUE); p.poly([(11, 29), (14, 23), (21, 23), (21, 29)], INK); p.poly([(24, 23), (32, 23), (35, 29), (24, 29)], INK)
    p.circle(17, 27, 2, CREAM); p.circle(29, 26, 2, CREAM); p.rect((3, 35, 46, 36), WHT); p.circle(44, 33, 1, YEL); tyre(p, 12, 41, 5); tyre(p, 37, 41, 5)


def dog_in_the_window(p):
    p.ell((-8, 12, 12, 30), LGRN); p.rect((0, 26, 47, 47), TEAL); p.poly([(8, 26), (14, 2), (48, 2), (48, 26)], TEAL); p.poly([(14, 26), (19, 6), (48, 6), (48, 26)], NAVY)     # the side of a car
    p.rect((0, 26, 47, 27), INK); p.rect((34, 32, 43, 34), LGREY); p.rect((28, 28, 29, 47), INK); p.rect((0, 42, 47, 44), WHT)
    p.poly([(27, 28), (28, 16), (40, 14), (44, 28)], GOLD); p.ell((21, 7, 38, 23), GOLD); p.ell((12, 13, 28, 23), CREAM); p.rect((11, 13, 15, 16), INK); p.rect((23, 11, 25, 14), INK)
    p.poly([(33, 8), (41, 6), (46, 11), (43, 17), (36, 15)], BRN); p.poly([(28, 8), (33, 3), (39, 4), (34, 10)], BRN); p.line([(14, 21), (24, 21)], INK, 1)   # ears in the wind
    p.poly([(16, 22), (22, 22), (21, 30), (18, 31), (15, 28)], DPINK); p.rect((25, 24, 36, 26), RED); p.circle(28, 27, 1, YEL)
    p.ell((30, 24, 38, 31), GOLD); p.rect((33, 28, 33, 31), BRN); p.rect((36, 28, 36, 30), BRN)
    p.rrect((0, 17, 7, 27), 2, INK); p.rect((0, 19, 5, 25), LGREY)
    waves(p, ((1, 5), (2, 10), (0, 34), (8, 38)))


def scrapyard(p):
    p.rect((0, 38, 47, 47), BRN); p.rect((0, 38, 47, 39), DBRN); p.line([(38, 0), (38, 9)], INK, 2); p.rrect((30, 8, 46, 12), 1, DGREY)   # the magnet
    def flat(x, y, c, g=NAVY):                                              # a flattened car
        p.poly([(x, y + 7), (x, y + 3), (x + 4, y + 2), (x + 6, y), (x + 14, y), (x + 17, y + 2), (x + 20, y + 3), (x + 20, y + 7)], c); p.rect((x + 6, y + 1, x + 9, y + 2), g); p.rect((x + 11, y + 1, x + 14, y + 2), g); p.circle(x + 4, y + 7, 2, INK); p.circle(x + 16, y + 7, 2, INK); p.rect((x + 19, y + 4, x + 20, y + 5), YEL)
    for x, y, c in ((2, 35, RED), (25, 35, GRN), (4, 26, ORG), (1, 17, SKY), (3, 8, PURP), (26, 26, YEL)): flat(x, y, c)
    p.poly([(29, 20), (28, 15), (33, 12), (43, 12), (47, 16), (46, 20)], RED); p.rect((33, 14, 36, 16), NAVY); p.rect((39, 14, 42, 16), NAVY); p.circle(32, 20, 2, INK); p.circle(43, 20, 2, INK)
    p.circle(23, 43, 3, INK); p.circle(23, 43, 1, GREY)


def car_tower(p):
    p.ell((-10, 34, 20, 54), GRN); p.ell((28, 34, 60, 54), GRN); p.rect((0, 43, 47, 47), GREY); p.rect((4, 3, 43, 44), LGREY); p.rect((4, 1, 43, 3), INK)
    cs = (RED, YEL, BLUE, TEAL, ORG, None, WHT, TEAL, RED, BLUE, None, YEL)
    for i, c in enumerate(cs):
        x, y = 6 + i % 3 * 12, 5 + i // 3 * 10; p.rect((x, y, x + 10, y + 7), NAVY)
        if c: p.rect((x + 1, y + 4, x + 9, y + 6), c); p.rect((x + 3, y + 2, x + 7, y + 4), c); p.rect((x + 4, y + 3, x + 6, y + 3), SKY); p.rect((x + 2, y + 6, x + 3, y + 7), INK); p.rect((x + 7, y + 6, x + 8, y + 7), INK)
    p.rect((16, 44, 31, 47), INK); p.rect((18, 40, 29, 43), GRN); p.rect((20, 38, 27, 40), GRN)


def crash_test(p):
    for x in range(0, 48, 8): p.rect((x, 0, x, 33), TAN)
    for y in range(2, 34, 8): p.rect((0, y, 47, y), TAN)
    p.rect((0, 38, 47, 47), GREY); p.rect((40, 6, 47, 42), DGREY); [p.poly([(40, y), (47, y - 5), (47, y), (40, y + 5)], YEL) for y in (11, 21, 31)]   # the wall
    p.poly([(2, 39), (2, 26), (7, 24), (11, 13), (26, 13), (31, 24), (34, 23), (36, 27), (40, 26), (40, 39)], RED); p.poly([(9, 24), (13, 15), (25, 15), (28, 25), (26, 33), (9, 33)], NAVY)
    p.circle(25, 23, 4, WHT); p.rect((11, 21, 13, 33), BRN); p.rect((11, 29, 20, 33), BRN)                                    # the airbag holds
    p.circle(17, 19, 5, ORG); p.rect((17, 19, 21, 22), INK); p.rect((13, 15, 16, 18), INK); p.rect((13, 24, 17, 30), ORG); p.line([(16, 25), (21, 27)], ORG, 2)
    p.rect((4, 34, 30, 35), WHT); p.circle(6, 29, 2, YEL); p.poly([(32, 20), (35, 14), (36, 19), (40, 16), (38, 22)], ORG) ; tyre(p, 10, 39, 5, YEL); tyre(p, 32, 39, 5, YEL)
    spots(p, ((36, 9), (33, 5), (37, 2), (30, 10)), LGREY, 2, 2)


# ---- parts ----
def steering_wheel(p):
    p.poly([(0, 20), (16, 6), (30, 14), (48, 4), (48, 24), (0, 24)], LGRN); p.rect((0, 22, 47, 47), DRED); p.rect((0, 22, 47, 24), RED)
    for x in (4, 42): p.circle(x, 31, 3, INK); p.rect((x - 1, 30, x + 1, 32), GREY)
    p.circle(24, 25, 20, INK); p.circle(24, 25, 15, DRED); p.chord((9, 10, 39, 40), 190, 350, SKY); p.rect((10, 21, 38, 23), RED)
    for a in (0, 90, 180): p.line([(24, 25), at(24, 25, a, 17)], LGREY, 5)
    p.circle(24, 25, 7, INK); p.circle(24, 25, 5, BRN); p.line([(22, 24), (26, 24)], GOLD, 1); p.line([(22, 26), (26, 26)], GOLD, 1)
    p.ell((1, 17, 10, 27), CREAM); p.ell((37, 17, 46, 27), CREAM); p.rect((1, 20, 3, 24), BLUE); p.rect((44, 20, 47, 24), BLUE)      # two hands on it


def speedometer(p):
    p.circle(24, 25, 22, LGREY); p.circle(24, 25, 20, INK); p.arc((7, 8, 41, 42), 140, 340, WHT, 3); p.arc((7, 8, 41, 42), 340, 40, RED, 3)
    for i in range(0, 11): a = 140 + i * 26; p.line([at(24, 25, a, 11), at(24, 25, a, 14)], (WHT, YEL)[i % 2], 2)
    p.line([at(24, 25, 130, 5), at(24, 25, 310, 14)], ORG, 3); p.circle(24, 25, 4, GREY)
    p.rrect((15, 34, 32, 41), 1, TEAL); [p.art(x, 35, DIGITS[c], INK) for x, c in ((17, '1'), (22, '2'), (27, '0'))]


def v8_engine(p):
    p.rect((0, 42, 47, 47), DGREY); both(p, lambda m, s: p.poly([(m(3), 20), (m(13), 9), (m(20), 15), (m(10), 28)], RED)); both(p, lambda m, s: [p.line([(m(7 + i * 3), 17 + i * 2 - i * 4), (m(12 + i * 3), 21 - i * 2)], CORAL, 1) for i in range(3)])  # two banks in a V
    p.poly([(12, 24), (35, 24), (38, 32), (34, 40), (13, 40), (9, 32)], LGREY); p.rect((15, 40, 32, 43), INK)
    p.rrect((13, 2, 34, 9), 2, YEL); p.rect((13, 5, 34, 6), ORG); p.rect((18, 9, 29, 17), GREY); p.poly([(15, 17), (32, 17), (29, 25), (18, 25)], GREY)                                    # the air filter
    both(p, lambda m, s: [p.line([(m(15), y), (m(20), y + 4), (m(20), 38)], TAN, 2) for y in (21,)]); both(p, lambda m, s: p.rect((min(m(18), m(22)), 36, max(m(18), m(22)), 41), BRN))
    p.circle(24, 31, 6, INK); p.circle(24, 31, 4, BLUE); p.circle(24, 31, 1, WHT); p.circle(13, 35, 3, INK); p.circle(13, 35, 1, WHT); p.circle(34, 35, 3, INK); p.circle(34, 35, 1, WHT)


def piston(p):
    p.rect((3, 0, 9, 47), DGREY); p.rect((38, 0, 44, 47), DGREY); [p.rect((x, y, x + 2, y + 2), LGREY) for x in (0, 45) for y in range(2, 48, 6)]; p.rect((10, 0, 37, 47), INK)     # the cylinder
    p.poly([(12, 1), (35, 1), (31, 9), (27, 6), (24, 11), (20, 6), (15, 9)], ORG); p.poly([(18, 1), (29, 1), (26, 5), (24, 7), (21, 4)], YEL)
    p.rect((10, 12, 37, 31), LGREY); [p.rect((10, y, 37, y), GREY) for y in (15, 18, 21)]; p.rect((10, 12, 37, 12), WHT); p.ell((15, 27, 32, 38), INK)
    p.poly([(21, 27), (26, 27), (31, 48), (20, 48)], TEAL); p.circle(24, 27, 5, TEAL); p.circle(24, 27, 2, WHT); p.ell((18, 40, 33, 55), TEAL); p.ell((21, 43, 30, 52), GOLD)


def spark_plug(p):
    for i, a in enumerate(range(0, 360, 30)): p.poly([at(24, 42, a - 7, 6), at(24, 42, a, 17 if i % 2 else 12), at(24, 42, a + 7, 6)], BLUE)
    p.rect((22, 1, 25, 6), LGREY); p.rect((21, 2, 26, 3), LGREY); p.rrect((19, 6, 28, 19), 2, WHT); [p.rect((18, y, 29, y + 1), SKY) for y in (8, 12, 16)]
    p.rect((16, 19, 31, 21), LGREY); p.poly([(14, 21), (33, 21), (33, 27), (14, 27)], GREY); p.rect((20, 21, 21, 27), DGREY); p.rect((27, 21, 28, 27), DGREY); p.rect((18, 28, 29, 38), LGREY); [p.rect((18, y, 29, y), DGREY) for y in (30, 33, 36)]
    p.rect((22, 39, 25, 41), GOLD); p.rect((29, 38, 31, 46), LGREY); p.rect((22, 45, 31, 46), LGREY); p.poly([(20, 42), (24, 40), (23, 43), (28, 42), (23, 46), (24, 44)], YEL)   # the spark


def gear_stick(p):
    p.rect((0, 0, 4, 47), TAN); p.rect((43, 0, 47, 47), TAN); p.rrect((9, 22, 38, 47), 4, INK); p.poly([(12, 46), (18, 25), (29, 25), (35, 46)], BRN); [p.line([(24 + d, 26), (24 + d * 3, 46)], DBRN, 1) for d in (-3, 0, 3)]; p.rect((9, 44, 38, 47), LGREY)
    p.rect((22, 16, 25, 28), LGREY); p.circle(24, 11, 10, INK); p.circle(24, 11, 8, WHT)
    p.rect((18, 11, 30, 11), RED); [p.rect((x, 7, x, 15), RED) for x in (18, 24, 30)]           # the gate's pattern
    p.rect((6, 30, 7, 44), GOLD); p.rect((40, 30, 41, 44), GOLD)


def alloy_wheel(p):
    p.ell((6, 41, 41, 47), PURP); p.circle(24, 23, 21, INK); p.circle(24, 23, 16, LGREY); p.circle(24, 23, 14, NAVY); p.circle(24, 23, 10, GREY); p.poly([(33, 13), (38, 18), (38, 28), (33, 33)], RED)   # the brake behind it
    for i in range(5): a = -90 + i * 72; p.poly([at(24, 23, a - 20, 5), at(24, 23, a - 9, 15), at(24, 23, a + 9, 15), at(24, 23, a + 20, 5)], LGREY); p.line([(24, 23), at(24, 23, a, 13)], WHT, 1)
    p.circle(24, 23, 5, WHT); p.circle(24, 23, 2, RED)


def snow_chains(p):
    p.rect((0, 37, 47, 47), WHT); p.ell((-4, 33, 20, 45), WHT); p.ell((30, 34, 54, 46), WHT); p.poly([(0, 0), (48, 0), (48, 8), (40, 14), (8, 14), (0, 8)], RED); p.rect((0, 0, 47, 3), DRED)   # under the wheel arch
    p.circle(24, 24, 19, INK); p.circle(24, 24, 11, LGREY); p.circle(24, 24, 9, DGREY); [p.poly([at(24, 24, i * 60 - 12, 3), at(24, 24, i * 60 - 8, 9), at(24, 24, i * 60 + 8, 9), at(24, 24, i * 60 + 12, 3)], LGREY) for i in range(6)]
    p.circle(24, 24, 3, INK)
    for i in range(8): x, y = at(24, 24, i * 45 + 22, 15); u, v = at(24, 24, i * 45 + 22, 19); w, z = at(24, 24, i * 45 + 22, 12); p.line([(w, z), (u, v)], GOLD, 3)
    p.arc((11, 11, 37, 37), 0, 360, GOLD, 1); p.rect((0, 42, 47, 47), WHT); spots(p, ((3, 20), (43, 22), (5, 28), (42, 30), (2, 14)), WHT, 2, 2)


def car_battery(p):
    p.rect((0, 40, 47, 47), GRN); p.line([(13, 11), (6, 3), (0, 4)], RED, 4); p.line([(34, 11), (41, 3), (48, 4)], INK, 4)
    p.rect((10, 9, 16, 14), GOLD); p.rect((31, 9, 37, 14), GOLD); p.rrect((3, 14, 44, 43), 2, INK); p.rect((3, 14, 44, 19), DGREY); [p.circle(x, 16, 1, YEL) for x in (21, 26)]
    p.rect((7, 23, 40, 39), BLUE); p.poly([(25, 24), (17, 32), (22, 32), (20, 38), (30, 29), (25, 29)], YEL)
    p.rect((9, 27, 14, 28), WHT); p.rect((11, 25, 12, 30), WHT); p.rect((33, 27, 38, 28), WHT)


def car_key(p):
    p.circle(13, 13, 11, GREY); p.circle(13, 13, 8, YEL)
    T = lambda pts: turn(pts, 24, 24, 45)
    p.poly(T(box(30, 20, 54, 27)), LGREY); p.poly(T([(36, 27), (39, 30), (42, 27), (45, 30), (48, 27), (52, 27), (54, 24), (54, 20), (30, 20), (30, 27)]), LGREY); p.line(T([(32, 23), (52, 23)]), DGREY, 1)   # the blade
    p.poly(T([(8, 18), (11, 15), (31, 15), (34, 18), (34, 29), (31, 32), (11, 32), (8, 29)]), INK); x, y = map(round, T([(12, 24)])[0]); p.circle(x, y, 2, YEL)
    for q, c in (((17, 24), RED), ((23, 24), GRN), ((29, 24), BLUE)): p.poly(T(box(q[0] - 2, 19, q[0] + 2, 28)), c)   # lock, unlock, boot
    p.line([(8, 23), (7, 30)], GREY, 2); p.poly([(2, 42), (2, 36), (5, 35), (7, 31), (13, 31), (16, 35), (19, 36), (19, 42)], RED); p.rect((7, 33, 12, 35), WHT); p.circle(6, 42, 2, INK); p.circle(15, 42, 2, INK)   # a little car on its ring


def brake_disc(p):
    p.rect((0, 42, 47, 47), GREY); p.circle(22, 23, 20, LGREY); p.circle(22, 23, 19, LGREY)
    for i in range(12):
        for r in (17, 14): x, y = map(round, at(22, 23, i * 30 + (17 - r) * 5, r)); p.rect((x, y, x + 1, y + 1), INK)     # holes to cool it
    p.circle(22, 23, 10, DGREY); p.circle(22, 23, 8, GREY); [p.circle(*map(round, at(22, 23, i * 72 - 90, 6)), 1, INK) for i in range(5)]; p.circle(22, 23, 3, INK)
    p.poly([(30, 4), (38, 5), (46, 16), (46, 31), (38, 42), (30, 42), (33, 34), (36, 28), (36, 18), (33, 11)], RED); p.rect((41, 18, 43, 29), WHT); p.circle(37, 9, 1, DRED); p.circle(37, 37, 1, DRED)     # the caliper


def air_freshener(p):
    p.rect((0, 0, 47, 9), INK); p.rrect((8, 2, 39, 12), 3, INK); p.rrect((10, 3, 37, 10), 2, LGREY)      # it hangs from the mirror
    p.poly([(0, 30), (14, 24), (30, 29), (48, 22), (48, 38), (0, 38)], LGRN); p.rect((0, 37, 47, 47), DBRN)
    p.rect((23, 11, 24, 16), WHT); p.circle(24, 30, 15, ORG); p.circle(24, 30, 13, CREAM)                # a slice of orange
    for i in range(6): a = i * 60; p.poly([at(24, 30, a + 30, 3), at(24, 30, a + 8, 11), at(24, 30, a + 30, 12), at(24, 30, a + 52, 11)], ORG)
    p.rect((22, 15, 25, 18), RED); leaf(p, 26, 15, 9, -2, GRN)


def fuzzy_dice(p):
    p.poly([(0, 30), (12, 22), (30, 28), (48, 20), (48, 36), (0, 36)], LGRN); p.rect((0, 38, 47, 47), DPURP); p.rect((0, 37, 47, 38), PURP); p.rrect((12, 0, 36, 6), 2, INK); p.rrect((14, 0, 34, 4), 1, LGREY)
    p.line([(23, 5), (14, 17)], WHT, 1); p.line([(24, 5), (34, 22)], WHT, 1)
    for x, y, c, k, a in ((14, 25, RED, WHT, -12), (34, 30, WHT, INK, 14)):
        T = lambda pts: turn(pts, x, y, a)
        for i in range(-8, 9, 4): p.circle(*map(round, T([(x + i, y - 8)])[0]), 1, c); p.circle(*map(round, T([(x + i, y + 8)])[0]), 1, c); p.circle(*map(round, T([(x - 8, y + i)])[0]), 1, c); p.circle(*map(round, T([(x + 8, y + i)])[0]), 1, c)
        p.poly(T(box(x - 8, y - 8, x + 8, y + 8)), c)
        for dx, dy in ((-5, -5), (5, 5), (-5, 5), (5, -5), (0, 0))[:5 if c == RED else 4]: u, v = map(round, T([(x + dx, y + dy)])[0]); p.rect((u - 1, v - 1, u + 1, v + 1), k)


def child_seat(p):
    p.rect((0, 34, 47, 47), GREY); p.rrect((3, 2, 44, 40), 5, LGREY); p.rrect((9, 3, 38, 44), 7, PURP); p.rrect((13, 7, 34, 36), 5, YEL); p.rrect((5, 17, 12, 32), 3, PURP); p.rrect((35, 17, 42, 32), 3, PURP)    # its sides
    p.ell((8, 31, 39, 46), PURP); p.ell((13, 29, 34, 42), YEL)
    p.line([(19, 20), (22, 28)], INK, 2); p.line([(28, 20), (25, 28)], INK, 2); p.line([(14, 34), (22, 29)], INK, 2); p.line([(33, 34), (25, 29)], INK, 2); p.rect((21, 26, 26, 31), RED)
    p.circle(24, 15, 5, BRN); p.circle(19, 10, 2, BRN); p.circle(28, 10, 2, BRN); p.ell((21, 15, 26, 19), CREAM); p.rect((22, 13, 22, 14), INK); p.rect((25, 13, 25, 14), INK); p.rect((23, 16, 24, 16), INK)   # a bear rides along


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


if __name__ == '__main__': main(sys.argv[1] if len(sys.argv) > 1 else 'LevelSources/cars')

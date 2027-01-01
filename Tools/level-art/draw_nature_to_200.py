"""Draws the seventy-four pictures that bring the Nature theme to two hundred levels (LevelSources/nature), one pixel per cube.

Eight mushrooms, nine leaves, seeds and twigs, nine trees, eight homes and traces of animals, two lights of the night,
eight finds of the shore, eleven minerals and nineteen landscapes, each on a 48 x 48 board.

All of them are this project's own: drawn from simple shapes only (no outside artwork); the theme places every picture by
its measured difficulty, not in this order. None of them is in another theme: the theme's own Mushroom, Acorn, Geode, Hot
Spring and Cocoon are other pictures, and so are the plants', the flowers' and the sky's on the shelf.

Colours too close together merge into one when a picture is made into a level, so the script stops if any two colours
of a picture are nearer than MIN_DISTANCE (RGB). The drawing tools are the animals' (draw_animals_to_200.py).

    python3 Tools/level-art/draw_nature_to_200.py LevelSources/nature

Needs Pillow.
"""
import math, os, random, sys

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from draw_mothers_day import Pic, CREAM, CORAL, close_pairs
from draw_birthday import (RED, DRED, PINK, DPINK, LPINK, GOLD, DGOLD, YEL, GRN, DGRN, LGRN, MINT, BRN, DBRN, TAN, SKY, BLUE, NAVY, LBLUE,
                           PURP, DPURP, LPURP, TEAL, GREY, DGREY, LGREY, INK, WHT, ORG)
from draw_animals_more import RUST, OLIVE, waves
from draw_animals_to_200 import leaf, thick, hills, fir

NAMES = {'porcini': 'Porcini', 'chanterelles': 'Chanterelles', 'morel': 'Morel', 'ink-caps': 'Ink Caps', 'bracket-fungus': 'Bracket Fungus',
         'fairy-ring': 'Fairy Ring', 'coral-fungus': 'Coral Fungus', 'indigo-milk-cap': 'Indigo Milk Cap',
         'oak-leaf': 'Oak Leaf', 'rose-hips': 'Rose Hips', 'rowan-berries': 'Rowan Berries', 'milkweed-pod': 'Milkweed Pod',
         'pussy-willow': 'Pussy Willow', 'hazel-catkins': 'Hazel Catkins', 'teasel': 'Teasel', 'larch-cones': 'Larch Cones',
         'sprouting-acorn': 'Sprouting Acorn',
         'dragon-blood-tree': "Dragon's Blood Tree", 'birch-grove': 'Birch Grove', 'wisteria': 'Wisteria', 'hollow-tree': 'Hollow Tree',
         'oak-roots': 'Roots Under an Oak', 'windswept-tree': 'Windswept Tree', 'four-seasons-tree': 'One Tree, Four Seasons',
         'joshua-tree': 'Joshua Tree', 'forest-path': 'Forest Path',
         'anthill': 'Inside an Anthill', 'termite-mound': 'Termite Mound', 'wasp-nest': 'Paper Wasp Nest', 'weaver-nest': "Weaver Bird's Nest",
         'rabbit-burrow': 'Rabbit Burrow', 'frogspawn': 'Frogspawn', 'shed-antler': 'Shed Antler', 'monarch-chrysalis': 'Monarch Chrysalis',
         'firefly-meadow': 'Firefly Meadow', 'glow-worm-cave': 'Glow-Worm Cave',
         'scallop-shell': 'Scallop Shell', 'queen-conch': 'Queen Conch', 'cowries': 'Cowrie Shells', 'sea-glass': 'Sea Glass',
         'driftwood': 'Driftwood', 'mermaids-purse': "Mermaid's Purse", 'whirlpool': 'Whirlpool', 'glowing-bay': 'Glowing Bay',
         'amethyst-cluster': 'Amethyst Cluster', 'pyrite-cubes': 'Pyrite Cubes', 'malachite': 'Malachite', 'agate-slice': 'Agate Slice',
         'gypsum-rose': 'Gypsum Rose', 'watermelon-tourmaline': 'Watermelon Tourmaline', 'fire-opal': 'Fire Opal', 'fluorite': 'Fluorite',
         'amber-mosquito': 'Mosquito in Amber', 'gold-in-quartz': 'Gold in Quartz', 'crystal-cave': 'Cave of Crystals',
         'fjord': 'Fjord', 'alpine-lake': 'Alpine Lake', 'savanna': 'Savanna at Sunset', 'lavender-rows': 'Lavender Rows',
         'poppy-field': 'Poppy Field', 'rice-terraces': 'Rice Terraces', 'crater-lake': 'Crater Lake', 'lava-into-the-sea': 'Lava Into the Sea',
         'black-smoker': 'Black Smoker', 'frozen-waterfall': 'Frozen Waterfall', 'karst-towers': 'Karst Towers',
         'rainbow-mountains': 'Rainbow Mountains', 'balanced-rock': 'Balanced Rock', 'prismatic-spring': 'Prismatic Spring',
         'misty-firs': 'Misty Firs', 'stepping-stones': 'Stepping Stones', 'ice-bubbles': 'Ice Bubbles', 'above-the-clouds': 'Above the Clouds',
         'desert-buttes': 'Desert Buttes'}
ORDER = list(NAMES)


def at(x, y, a, r): return (x + r * math.cos(math.radians(a)), y + r * math.sin(math.radians(a)))   # r from (x, y) towards the angle a
def spots(p, pts, c, w=1, h=1):
    for x, y in pts: p.rect((x, y, x + w - 1, y + h - 1), c)
def grass(p, xs, y, h, c):                                                 # blades from the line y
    for i, x in enumerate(xs): p.poly([(x - 1, y), (x + (i % 3 - 1) * 2, y - h + i % 2 * 2), (x + 1, y)], c)


# ---- mushrooms ----
def porcini(p):
    p.rect((3, 0, 9, 40), GRN); p.rect((39, 0, 43, 40), GRN); p.rect((20, 0, 22, 10), GRN)   # trunks behind
    hills(p, 37, DGRN, ((6, 16, 3), (40, 18, 4)))
    p.ell((13, 24, 32, 45), CREAM); p.rect((17, 18, 28, 32), CREAM)
    for x, y in ((18, 27), (22, 29), (26, 27), (16, 32), (20, 34), (24, 33), (28, 32), (18, 38), (23, 39), (27, 37)): p.line([(x, y), (x + 1, y + 2)], TAN)
    p.ell((4, 14, 41, 26), GOLD); p.chord((3, 2, 42, 37), 180, 360, BRN); p.ell((3, 15, 42, 22), BRN)   # the cap and its pores
    p.ell((9, 5, 23, 11), RUST); p.ell((11, 6, 16, 8), TAN)
    p.rect((38, 34, 42, 43), CREAM); p.chord((33, 27, 47, 41), 180, 360, BRN); p.rect((33, 34, 47, 35), GOLD)   # a young one
    leaf(p, 2, 46, 12, -5, RUST, TAN); leaf(p, 44, 47, -12, -1, RUST, TAN)


def chanterelles(p):
    p.ell((-12, -14, 20, 12), DGRN); p.ell((26, -12, 60, 10), DGRN)
    hills(p, 38, BRN, ((10, 18, 3), (38, 16, 4))); hills(p, 43, LGRN, ((4, 12, 3), (30, 14, 2)))
    for x, y, w, h in ((35, 16, 11, 25), (12, 20, 10, 22), (23, 10, 14, 34)):     # funnels with a wavy rim
        p.poly([(x - w, y), (x + w, y), (x + w // 3, y + h * 3 // 5), (x + 3, y + h), (x - 3, y + h), (x - w // 3, y + h * 3 // 5)], GOLD)
        for k in (-3, -1, 1, 3): p.line([(x + k * w // 4, y + 3), (x + k, y + h * 3 // 5)], ORG)
        p.ell((x - w, y - 4, x + w, y + 3), YEL); p.ell((x - w // 2, y - 2, x + w // 2, y + 1), ORG)
        for k in (-2, 0, 2): p.ell((x + k * w // 3 - 2, y + 1, x + k * w // 3 + 2, y + 4), YEL)
    grass(p, (3, 6, 42, 45, 31), 46, 9, DGRN)


def morel(p):
    p.circle(40, 8, 5, YEL); p.ell((-10, 18, 20, 44), LGRN); p.ell((26, 20, 60, 46), LGRN)
    hills(p, 38, GRN, ((8, 18, 3), (40, 16, 3)))
    p.rrect((18, 30, 29, 45), 3, CREAM); p.line([(21, 33), (21, 43)], TAN); p.line([(26, 33), (26, 43)], TAN)
    p.ell((11, 2, 36, 34), TAN); p.poly([(13, 14), (24, 1), (34, 14)], TAN)
    for j, y in enumerate((5, 10, 15, 20, 25, 29)):                        # the honeycomb of its cap
        n = (1, 3, 4, 4, 4, 3)[j]
        for i in range(n): x = 24 + (i - (n - 1) / 2) * 5.6; p.rect((round(x) - 1, y - 1, round(x) + 1, y + 2), DBRN)
    grass(p, (4, 8, 12, 35, 39, 44), 46, 11, DGRN)
    p.rect((38, 38, 40, 44), CREAM); p.ell((35, 29, 43, 40), TAN); spots(p, ((37, 32), (40, 32), (38, 35), (41, 35)), DBRN, 2, 2)


def ink_caps(p):
    p.ell((-8, 22, 24, 50), GRN); p.ell((20, 24, 60, 50), GRN); p.rect((0, 40, 47, 47), DGRN)
    for x, y, w, h, b in ((7, 23, 4, 13, 44), (40, 20, 4, 14, 44), (23, 4, 8, 28, 46)):
        p.rect((x - 2, y + h - 3, x + 2, b), WHT); p.rect((x + 2, y + h - 3, x + 2, b), LGREY); p.rect((x - 3, y + h + 5, x + 3, y + h + 6), LGREY)
        p.ell((x - w, y, x + w, y + w * 2 + 2), WHT); p.poly([(x - w, y + w), (x + w, y + w), (x + w + 2, y + h), (x - w - 2, y + h)], WHT)
        p.rect((x - w - 2, y + h - 3, x + w + 2, y + h - 1), DGREY); p.rect((x - w - 2, y + h, x + w + 2, y + h), INK)   # the hem turns to ink
        for i, k in enumerate(range(-w - 1, w + 2, 3)): p.rect((x + k, y + h, x + k, y + h + 2 + i % 2 * 2), INK)
        p.rect((x - 1, y, x + 1, y + 2), TAN)
        for i, yy in enumerate(range(y + 6, y + h - 4, 4)):                # its shaggy scales
            for k in range(-w + 2 + i % 2 * 2, w, 5 if w > 4 else 4): p.rect((x + k, yy, x + k + 1, yy + 1), TAN)


def bracket_fungus(p):
    p.rect((0, 30, 47, 47), DGRN); p.ell((-12, 10, 12, 40), GRN); p.ell((38, 6, 62, 40), GRN)
    p.poly([(9, 0), (33, 0), (34, 36), (38, 47), (5, 47), (9, 36)], BRN)
    for pts in ([(14, 0), (13, 14), (15, 26)], [(28, 0), (29, 9)], [(13, 32), (12, 47)], [(30, 36), (32, 47)], [(21, 0), (22, 5)]): p.line(pts, DBRN, 2)
    for x, y, r in ((31, 9, 11), (15, 20, 11), (33, 28, 12), (17, 38, 11)):         # shelves, ring in ring
        for k, c in ((0, CREAM), (2, ORG), (5, RUST), (7, CREAM), (9, TAN)): p.chord((x - r + k, y - r * 3 // 4 + k * 3 // 4, x + r - k, y + r * 3 // 4 - k * 3 // 4), 0, 180, c)
        p.rect((x - r, y - 1, x + r, y), DBRN)


def fairy_ring(p):
    for x, h in ((4, 15), (13, 11), (34, 12), (44, 16)): fir(p, x, 14, h, TEAL)
    p.rect((0, 13, 47, 47), LGRN); p.ell((3, 17, 44, 44), DGRN); p.ell((8, 20, 39, 40), GRN)   # the darker ring in the grass
    grass(p, (17, 24, 31), 33, 5, LGRN)
    ring = sorted([(24 + 18.5 * math.cos(math.radians(a)), 29 + 11.5 * math.sin(math.radians(a))) for a in range(10, 370, 30)], key=lambda q: q[1])
    for x, y in ring:
        x, y = round(x), round(y); w = 3 if y < 27 else 4
        p.rect((x - 1, y, x, y + w + 1), CREAM); p.chord((x - w, y - w, x + w - 1, y + w), 180, 360, RED); p.rect((x - w, y, x + w - 1, y), RED)
        p.dots([(x - 2, y - 1), (x + 1, y - 1), (x, y - w + 1)], WHT)


def coral_fungus(p):
    p.ell((-8, -10, 22, 16), TEAL); p.ell((24, -8, 58, 14), TEAL)
    hills(p, 38, BRN, ((8, 16, 4), (38, 18, 3)))
    for s in (-1, 1):                                                      # branches that fork and fork again
        x = lambda v: 23.5 + s * v
        for pts, tips in (([(3, 40), (5, 27), (4, 17)], ((1, 9), (6, 8))), ([(5, 40), (11, 30), (12, 21)], ((10, 13), (15, 12))), ([(6, 42), (17, 35), (19, 27)], ((17, 19), (22, 20)))):
            thick(p, [(x(a), b) for a, b in pts], ORG, 4)
            for a, b in tips: p.line([(x(pts[-1][0]), pts[-1][1]), (x(a), b)], CORAL, 3); p.ell((round(x(a)) - 1, b - 3, round(x(a)) + 1, b + 1), YEL)
    p.ell((15, 36, 32, 47), ORG); p.rect((20, 41, 27, 47), CREAM)
    leaf(p, 1, 44, 12, 1, GOLD, DBRN); leaf(p, 46, 46, -12, -2, RUST, DBRN)


def indigo_milk_cap(p):
    for k in range(9): x = (k * 19) % 46; y = 26 + (k * 7) % 20; p.line([(x - 4, y), (x + 5, y + 3)], BRN)
    p.ell((-10, 30, 16, 60), DGRN); p.ell((32, 32, 62, 60), DGRN)
    p.poly([(19, 24), (29, 24), (28, 44), (20, 44)], SKY); p.rect((20, 30, 21, 40), BLUE)
    p.ell((3, 4, 44, 30), NAVY)                                            # the gills below the rim
    for a in range(200, 345, 9): x, y = 24 + 20 * math.cos(math.radians(a)), 18 - 11 * math.sin(math.radians(a)); p.line([(24, 24), (x, y)], BLUE)
    p.ell((3, 2, 44, 21), SKY); p.ell((8, 4, 39, 18), BLUE); p.ell((13, 6, 34, 15), SKY); p.ell((18, 8, 29, 13), NAVY)
    p.rect((40, 37, 43, 44), SKY); p.chord((35, 30, 47, 42), 180, 360, BLUE); p.rect((38, 33, 41, 34), SKY)
    p.line([(8, 40), (2, 46)], LGRN, 2); p.line([(8, 40), (13, 46)], LGRN, 2); p.line([(8, 40), (8, 47)], LGRN, 2)


# ---- leaves, seeds and twigs ----
def oak_leaf(p):
    spots(p, ((4, 6), (39, 40), (5, 33), (43, 8)), WHT, 3, 2)
    p.line([(24, 47), (24, 38)], BRN, 3)
    lobes = ((36, 8, -4), (28, 14, -6), (18, 16, -6), (9, 10, -5))
    for y, l, up in lobes:                                                 # round lobes in pairs
        for s in (-1, 1): thick(p, [(24, y + 1), (24 + s * (l - 4), y + up)], ORG, 7)
    p.ell((19, 1, 29, 41), ORG); p.ell((19, 0, 29, 10), ORG)
    for y, l, up in lobes:
        for s in (-1, 1): p.line([(24, y + 1), (24 + s * (l - 3), y + up)], RUST)
        spots(p, ((24 + l - 3, y + up - 1), (23 - l + 3, y + up - 1)), GOLD, 2, 2)
    p.line([(24, 40), (24, 3)], RUST, 2); spots(p, ((18, 23), (31, 12), (29, 32), (34, 22)), RUST, 2, 2)


def rose_hips(p):
    thick(p, [(-2, 34), (12, 20), (26, 11), (48, 4)], DGRN, 2)
    for x, y in ((6, 27), (18, 16), (33, 9), (43, 6)): p.poly([(x - 1, y), (x + 1, y - 4), (x + 2, y)], BRN)   # thorns
    for x, y, dx, dy in ((8, 24, -4, -15), (24, 12, -11, -9), (3, 30, 5, 15), (30, 10, 11, 13)): leaf(p, x, y, dx, dy, GRN, LGRN)
    for (x, y), (a, b) in (((15, 18), (17, 29)), ((27, 11), (28, 22)), ((43, 6), (42, 26))):
        p.line([(x, y), (a, b)], DGRN)
        p.ell((a - 5, b - 2, a + 5, b + 11), RED); p.ell((a - 3, b, a - 1, b + 4), PINK); p.chord((a - 5, b - 2, a + 5, b + 11), 20, 110, DRED)
        p.poly([(a - 3, b + 15), (a - 1, b + 10), (a, b + 15), (a + 1, b + 10), (a + 3, b + 15)], DBRN)


def rowan_berries(p):
    thick(p, [(0, 5), (18, 8), (48, 2)], BRN, 3)
    for x, y, a in ((10, 7, 115), (38, 5, 62)):                            # feathered leaves
        x2, y2 = at(x, y, a, 34); p.line([(x, y), (x2, y2)], DGRN)
        for k in range(1, 6):
            bx, by = at(x, y, a, k * 6)
            for s in (-62, 62): dx, dy = at(0, 0, a + s, 9); leaf(p, bx, by, dx, dy, GRN if s > 0 else DGRN)
        dx, dy = at(0, 0, a, 9); leaf(p, x2, y2, dx, dy, GRN)
    for x in (17, 24, 31): p.line([(24, 8), (x, 24)], BRN)
    for i, (x, y) in enumerate(((16, 22), (22, 20), (28, 21), (33, 24), (13, 27), (19, 27), (25, 26), (31, 29), (16, 33), (22, 33), (28, 34), (33, 34), (19, 39), (25, 40), (30, 39), (22, 44))):
        p.circle(x, y, 3, RED if i % 3 else ORG); p.dot(x - 1, y - 1, WHT); p.dot(x, y + 2, INK)


def milkweed_pod(p):
    p.rect((0, 42, 47, 47), LGRN); p.ell((-6, 38, 20, 52), LGRN); p.ell((22, 36, 60, 54), LGRN)
    thick(p, [(18, 48), (17, 38), (14, 30)], GRN, 2); leaf(p, 17, 41, 16, 4, DGRN, LGRN); leaf(p, 17, 43, -15, 2, DGRN, LGRN)
    p.poly([(15, 34), (5, 27), (3, 16), (9, 4), (15, 14), (20, 26)], OLIVE); p.poly([(15, 34), (21, 30), (24, 20), (20, 8), (14, 12), (12, 24)], GRN)
    spots(p, ((6, 18), (8, 23), (11, 28), (7, 13)), LGRN, 2, 2)
    p.poly([(14, 31), (10, 20), (13, 8), (18, 12), (21, 21), (18, 29)], WHT)    # the open pod, packed with silk
    for y in range(12, 29, 4): p.rect((12, y, 15, y + 1), BRN); p.rect((16, y + 2, 19, y + 3), BRN)
    for x, y in ((29, 24), (37, 13), (27, 8), (42, 27), (42, 5), (34, 33)):       # seeds on the wind
        for a in (-150, -120, -90, -60, -30): p.line([(x, y), at(x, y, a, 5)], WHT)
        p.rect((x, y + 1, x + 1, y + 3), DBRN)


def pussy_willow(p):
    p.circle(38, 38, 7, YEL)
    for pts in ([(8, 48), (16, 30), (22, 0)], [(24, 48), (32, 26), (44, 4)], [(12, 40), (4, 24), (3, 6)]): thick(p, pts, BRN, 2)
    for x, y, a in ((14, 35, -45), (17, 26, -125), (19, 17, -50), (21, 8, -120), (29, 34, -125), (32, 25, -40), (37, 16, -125), (41, 9, -30), (7, 30, -40), (4, 21, -50), (4, 11, -60), (26, 42, -35)):
        x2, y2 = at(x, y, a, 4); x2, y2 = round(x2), round(y2)
        p.circle(x, y, 1, RUST); p.ell((x2 - 3, y2 - 4, x2 + 3, y2 + 3), LGREY); p.ell((x2 - 2, y2 - 4, x2 + 1, y2), WHT); p.dot(x2 + 2, y2 + 2, GREY)
        p.rect((x2 - 1, y2 + 3, x2 + 1, y2 + 3), RUST)


def hazel_catkins(p):
    p.ell((-10, 34, 24, 60), LGRN); p.ell((18, 36, 60, 64), LGRN)
    thick(p, [(0, 12), (14, 8), (30, 9), (48, 3)], BRN, 3); thick(p, [(22, 9), (30, 3), (34, -2)], BRN, 2); thick(p, [(8, 10), (4, 2)], BRN, 2)
    for x, y, h in ((7, 11, 22), (12, 10, 16), (20, 10, 27), (25, 10, 21), (34, 9, 25), (39, 7, 18), (44, 5, 23)):
        p.rect((x, y, x, y + 2), BRN); p.rrect((x - 2, y + 2, x + 2, y + h), 2, GOLD)
        for k in range(y + 4, y + h, 3): p.rect((x - 2, k, x - 1, k), DGOLD); p.rect((x + 1, k + 1, x + 2, k + 1), YEL)
    for x, y in ((16, 6), (29, 7), (36, 5)): p.ell((x - 1, y - 2, x + 2, y + 2), GRN); p.line([(x, y - 2), (x - 1, y - 4)], RED); p.line([(x + 1, y - 2), (x + 2, y - 4)], RED)   # tiny red flowers


def teasel(p):
    p.circle(36, 30, 8, YEL); p.rect((0, 41, 47, 47), DPURP); p.ell((-10, 37, 26, 55), DPURP)
    for x, y, w, h, top in ((11, 20, 5, 8, 9), (38, 15, 5, 8, 4), (24, 18, 8, 13, 2)):
        p.line([(x, y + h), (x, 47)], OLIVE, 2)
        for s in (-1, 1): p.line([(x, y + h), (x + s * (w + 1), y + h + 1), (x + s * (w + 4), y + h - 7)], OLIVE)   # the bracts below
        for a in range(0, 360, 24): p.line([at(x, y, a, w - 2), (x + (w + 2) * math.cos(math.radians(a)), y + (h + 2) * math.sin(math.radians(a)))], BRN)
        p.ell((x - w, y - h, x + w, y + h), BRN); p.ell((x - w, y - 2, x + w, y + 2), LPURP)   # a ring of flowers
        for j in range(-h + 2, h, 3):
            for i in range(-w + 1 + j % 2, w, 3):
                if (i / w) ** 2 + (j / h) ** 2 < .8: p.dot(x + i, y + j, PURP if abs(j) <= 2 else TAN)
    p.poly([(24, 47), (14, 38), (11, 40)], OLIVE); p.poly([(24, 47), (35, 39), (37, 42)], OLIVE)


def larch_cones(p):
    thick(p, [(0, 44), (18, 30), (34, 16), (48, 9)], BRN, 3); thick(p, [(18, 30), (20, 16), (17, 4)], BRN, 2); thick(p, [(30, 20), (40, 30), (46, 42)], BRN, 2)
    for x, y in ((6, 39), (14, 33), (26, 23), (37, 14), (45, 10), (20, 17), (18, 8), (36, 25), (44, 38)):
        for a in range(0, 360, 30): p.line([(x, y), at(x, y, a, 6)], GOLD if a % 60 else YEL)   # tufts of golden needles
        p.rect((x - 1, y - 1, x, y), DBRN)
    for x, y in ((27, 9), (9, 22), (31, 38), (18, 40)):                    # little upright cones
        p.ell((x - 5, y - 6, x + 5, y + 6), RUST)
        for j, w in ((-4, 2), (-1, 4), (2, 4), (5, 2)):
            for i in range(-w, w + 1, 2): p.dot(x + i, y + j, CREAM)
            p.rect((x - w, y + j + 1, x + w, y + j + 1), DBRN)


def sprouting_acorn(p):
    p.rect((0, 20, 47, 47), BRN); p.rect((0, 20, 47, 22), GRN); p.rect((0, 38, 47, 47), DBRN)
    spots(p, ((4, 27), (40, 25), (43, 33), (8, 36), (36, 41), (12, 43), (3, 44)), TAN, 3, 2)
    thick(p, [(23, 30), (25, 22), (24, 12)], LGRN, 2)                      # the shoot
    leaf(p, 24, 14, -15, -9, GRN, DGRN); leaf(p, 24, 13, 15, -10, GRN, DGRN); leaf(p, 24, 12, 1, -12, LGRN, DGRN)
    thick(p, [(27, 32), (34, 34), (35, 40), (31, 47)], CREAM, 3); p.line([(35, 38), (41, 42)], CREAM); p.line([(34, 42), (27, 44)], CREAM); p.line([(35, 35), (40, 34)], CREAM)   # and the root
    p.ell((9, 26, 29, 38), GOLD); p.ell((13, 27, 22, 30), YEL); p.poly([(28, 31), (32, 32), (28, 34)], GOLD); p.line([(27, 29), (22, 33), (28, 36)], RUST)
    p.ell((6, 24, 16, 40), RUST); p.rect((3, 31, 7, 33), RUST)
    for x, y in ((8, 28), (11, 26), (11, 31), (8, 34), (13, 35), (11, 37), (14, 29)): p.dot(x, y, TAN)


# ---- trees ----
def dragon_blood_tree(p):
    p.circle(8, 9, 5, YEL); p.ell((26, 27, 60, 44), GREY); p.poly([(-4, 38), (8, 26), (22, 38)], GREY)
    p.rect((0, 37, 47, 47), TAN); spots(p, ((4, 41), (38, 40), (43, 45), (12, 45), (33, 44)), BRN, 3, 2)
    p.chord((4, 2, 45, 32), 180, 360, DGRN); p.ell((4, 12, 45, 19), DGRN)    # the umbrella
    for x, y in ((8, 11), (15, 7), (23, 5), (31, 6), (38, 10), (12, 14), (20, 11), (28, 11), (35, 14), (42, 15)): p.ell((x - 2, y - 1, x + 2, y + 1), GRN)
    for x in (7, 12, 18, 30, 36, 41): p.line([(24, 28), (x, 19)], BRN, 2)   # branches like ribs
    p.line([(24, 26), (24, 17)], BRN, 2)
    p.poly([(21, 27), (28, 27), (28, 36), (31, 42), (18, 42), (21, 36)], BRN); p.rect((26, 28, 27, 41), DBRN); p.rect((22, 31, 23, 35), RED); p.rect((22, 36, 22, 37), RED)   # its red resin


def birch_grove(p):
    for x, y, r in ((4, 6, 9), (18, 3, 8), (33, 4, 10), (45, 8, 7), (11, 13, 5), (27, 11, 5), (40, 15, 5)): p.circle(x, y, r, GOLD)
    for x, y, r in ((8, 4, 3), (24, 5, 3), (37, 8, 3), (45, 3, 3), (14, 11, 2)): p.circle(x, y, r, YEL)
    p.rect((0, 38, 47, 47), ORG); p.ell((-10, 34, 24, 46), ORG); p.ell((26, 35, 60, 48), ORG)
    for x, w, b in ((15, 3, 40), (31, 3, 39), (5, 5, 44), (22, 6, 46), (39, 5, 43)):
        p.rect((x, 0, x + w - 1, b), WHT); p.rect((x + w - 1, 0, x + w - 1, b), LGREY)
        for k, y in enumerate(range(4 + x % 5, b - 2, 7)): p.rect((x + (k % 2) * (w // 2), y, x + (k % 2) * (w // 2) + w // 2, y + k % 2), INK)
    spots(p, ((2, 46), (12, 43), (17, 46), (33, 44), (36, 47), (45, 45), (29, 41)), GOLD, 2, 1); spots(p, ((11, 24), (35, 27), (19, 29), (29, 19), (45, 24)), GOLD, 2, 2)


def wisteria(p):
    p.rect((0, 42, 47, 47), LGRN)
    thick(p, [(7, 48), (9, 34), (5, 22), (10, 10), (24, 6), (48, 8)], BRN, 4); p.line([(6, 46), (8, 34), (4, 23)], DBRN)
    for x, y in ((3, 6), (13, 4), (21, 3), (30, 4), (38, 3), (45, 5), (26, 9), (35, 9), (16, 9), (43, 10)): p.ell((x - 4, y - 2, x + 4, y + 2), GRN)
    for i, (x, y, h) in enumerate(((15, 11, 22), (24, 10, 31), (33, 11, 25), (42, 10, 30), (3, 9, 12))):
        for k in range(h):                                                 # long hanging clusters
            w = max(0, round(4.2 * (1 - k / h) ** .7)); p.rect((x - w, y + k, x + w, y + k), PURP if (k // 3) % 2 else LPURP)
        for k in range(1, h - 4, 6): p.rect((x - 1, y + k, x, y + k + 1), WHT)
    spots(p, ((18, 44), (28, 45), (37, 44), (42, 46), (13, 46)), LPURP, 2, 1)


def hollow_tree(p):
    p.ell((-14, 6, 14, 40), GRN); p.ell((34, 2, 64, 40), GRN); p.rect((0, 38, 47, 47), DGRN)
    p.poly([(9, 0), (38, 0), (37, 30), (41, 40), (47, 46), (34, 44), (24, 47), (13, 44), (0, 46), (7, 39), (10, 29)], BRN)
    for pts in ([(13, 0), (12, 14), (13, 30), (8, 42)], [(34, 0), (35, 15), (34, 30), (38, 42)], [(20, 0), (19, 6)], [(28, 0), (29, 6)], [(21, 40), (20, 45)], [(28, 40), (29, 45)]): p.line(pts, DBRN, 2)
    p.ell((13, 7, 34, 41), TAN); p.ell((15, 9, 32, 39), INK)               # the hollow
    p.ell((16, 18, 31, 40), LGREY); p.poly([(16, 13), (22, 18), (17, 24)], LGREY); p.poly([(31, 13), (25, 18), (30, 24)], LGREY); p.ell((16, 16, 31, 29), LGREY)   # an owl looks out
    p.ell((17, 19, 22, 25), YEL); p.ell((25, 19, 30, 25), YEL); p.rect((19, 21, 20, 23), INK); p.rect((27, 21, 28, 23), INK); p.poly([(22, 24), (25, 24), (24, 28), (23, 28)], ORG)
    spots(p, ((20, 30), (26, 30), (23, 33), (19, 35), (27, 35), (22, 37)), GREY, 2, 1); p.ell((13, 36, 34, 41), TAN)
    spots(p, ((3, 43), (42, 42), (8, 46)), LGRN, 3, 2); p.ell((37, 20, 42, 23), LGRN); p.ell((5, 29, 11, 32), LGRN)


def oak_roots(p):
    p.ell((8, -8, 39, 15), GRN); p.ell((2, -4, 20, 11), GRN); p.ell((27, -4, 45, 11), GRN); spots(p, ((8, 4), (17, 2), (26, 4), (35, 2), (22, 9), (13, 9), (34, 9)), LGRN, 3, 2)
    p.rect((0, 20, 47, 47), BRN); p.rect((0, 19, 47, 20), LGRN); p.rect((0, 35, 47, 47), DBRN)
    spots(p, ((4, 24), (40, 27), (14, 31), (2, 40), (43, 44)), GREY, 4, 3)
    thick(p, [(24, 9), (24, 22)], TAN, 5)
    for pts, w in (([(24, 21), (24, 32), (22, 47)], 3), ([(23, 21), (14, 25), (8, 32), (3, 34)], 3), ([(25, 21), (34, 25), (40, 33), (46, 35)], 3), ([(23, 22), (17, 30), (13, 40), (9, 45)], 2),
                   ([(25, 22), (31, 31), (34, 41), (39, 46)], 2), ([(8, 32), (5, 41)], 1), ([(40, 33), (42, 41)], 1), ([(24, 31), (29, 40), (28, 46)], 1), ([(14, 26), (9, 26)], 1), ([(34, 25), (39, 24)], 1), ([(14, 38), (19, 43)], 1), ([(33, 38), (37, 39)], 1)):
        thick(p, pts, TAN, w) if w > 1 else p.line(pts, TAN)
    p.line([(30, 29), (33, 27), (36, 30), (39, 29)], PINK, 2); p.ell((15, 33, 19, 35), PINK)   # an earthworm, a grub


def windswept_tree(p):
    p.ell((3, 4, 16, 8), WHT); p.ell((30, 9, 46, 12), WHT); p.rect((0, 30, 47, 47), BLUE); waves(p, ((36, 34), (42, 39), (38, 44), (31, 37)), WHT)
    p.poly([(0, 31), (20, 30), (28, 34), (30, 40), (35, 47), (0, 47)], GREY); p.poly([(0, 30), (20, 29), (28, 33), (20, 34), (0, 35)], LGRN)
    p.line([(8, 39), (14, 47)], DGREY, 2); p.line([(20, 37), (24, 47)], DGREY, 2); p.line([(2, 38), (4, 47)], DGREY, 2)
    thick(p, [(9, 32), (11, 24), (17, 18), (27, 15)], BRN, 3); thick(p, [(12, 24), (22, 22), (32, 21)], BRN, 2)
    for x0, x1, y in ((14, 40, 12), (18, 46, 15), (20, 42, 18), (24, 47, 21), (27, 41, 24)): p.ell((x0, y - 3, x1, y + 2), DGRN)   # all its leaves downwind
    for x0, x1, y in ((18, 32, 11), (26, 40, 15), (29, 41, 20)): p.rect((x0, y, x1, y), LGRN)
    for y, x in ((6, 20), (9, 3), (22, 0)): p.line([(x, y), (x + 9, y), (x + 11, y - 2)], LBLUE)
    spots(p, ((44, 9), (45, 27), (40, 28)), DGRN, 2, 1)


def four_seasons_tree(p):
    for x, y, sky, ground in ((0, 0, LBLUE, LGRN), (24, 0, SKY, GRN), (0, 24, CREAM, GOLD), (24, 24, PURP, WHT)):
        p.rect((x, y, x + 23, y + 23), sky); p.rect((x, y + 19, x + 23, y + 23), ground)
        p.rect((x + 11, y + 11, x + 12, y + 20), DBRN)
        p.line([(x + 11, y + 14), (x + 6, y + 9)], DBRN); p.line([(x + 12, y + 13), (x + 17, y + 8)], DBRN); p.line([(x + 11, y + 11), (x + 9, y + 5)], DBRN); p.line([(x + 12, y + 11), (x + 14, y + 4)], DBRN)
        c = {0: PINK, 24: GRN}[x] if y == 0 else (ORG if x == 0 else None)
        if c:
            for a, b, r in ((7, 9, 4), (16, 9, 4), (11, 6, 5), (12, 10, 4)): p.circle(x + a, y + b, r, c)
    spots(p, ((5, 8), (10, 4), (15, 9), (9, 11), (13, 6)), WHT, 2, 1); spots(p, ((4, 21), (17, 20)), PINK, 2, 1)   # blossom
    spots(p, ((29, 9), (35, 5), (40, 9), (36, 11)), RED, 2, 2)             # fruit
    spots(p, ((6, 34), (11, 29), (16, 33)), RED, 2, 2); spots(p, ((3, 45), (8, 44), (16, 46), (20, 44), (20, 37), (3, 38)), ORG, 2, 1)   # falling leaves
    spots(p, ((28, 27), (41, 28), (44, 34), (26, 36), (34, 26), (37, 38), (31, 39)), WHT); spots(p, ((29, 32), (40, 31), (32, 28), (37, 27)), WHT, 3, 1)   # snow
    p.rect((23, 0, 24, 47), WHT); p.rect((0, 23, 47, 24), WHT)


def joshua_tree(p):
    p.circle(34, 29, 7, YEL); p.rect((0, 20, 47, 28), ORG); p.circle(34, 29, 7, YEL)
    p.poly([(0, 37), (0, 30), (8, 28), (15, 33), (26, 31), (38, 34), (48, 30), (48, 37)], PURP); p.rect((0, 36, 47, 47), TAN)
    spots(p, ((6, 42), (40, 40), (35, 45), (10, 46)), BRN, 3, 1)
    for pts in ([(23, 44), (23, 30), (22, 24)], [(23, 31), (14, 26), (11, 18)], [(22, 25), (18, 16), (20, 9)], [(23, 27), (32, 22), (35, 14)], [(14, 26), (6, 25)], [(33, 21), (41, 20)]): thick(p, pts, DBRN, 3)
    for x, y in ((11, 16), (20, 7), (35, 12), (5, 23), (42, 18), (28, 14)):
        for a in range(0, 360, 30): p.line([(x, y), at(x, y, a, 5)], OLIVE if a % 60 else DGRN)   # spiky crowns
        p.circle(x, y, 2, DGRN)
    p.line([(28, 15), (30, 22)], DBRN, 2)
    for x in (4, 38): grass(p, (x, x + 3, x + 6), 42, 6, OLIVE)


def forest_path(p):
    p.rect((16, 0, 31, 20), YEL); p.ell((12, 8, 36, 26), YEL); p.ell((18, 9, 29, 22), WHT)     # light at the end
    p.rect((0, 25, 47, 47), GRN); p.poly([(21, 23), (27, 23), (30, 30), (26, 37), (40, 48), (8, 48), (18, 36), (23, 30)], TAN)
    for x, w, b in ((12, 2, 25), (34, 2, 25), (17, 1, 23), (30, 1, 23), (6, 3, 31), (39, 3, 30), (-1, 5, 40), (44, 5, 40)): p.rect((x, 0, x + w - 1, b), BRN if w < 4 else DBRN); p.rect((x - 1, b, x + w, b), BRN if w < 4 else DBRN)
    for x, y, r in ((2, 2, 9), (14, -1, 7), (33, -2, 8), (45, 3, 9), (24, -4, 7)): p.circle(x, y, r, DGRN)
    for x, y in ((3, 4), (10, 2), (19, 1), (29, 2), (38, 3), (44, 7), (1, 9)): p.ell((x - 2, y - 1, x + 2, y + 1), LGRN)
    for x, y in ((7, 38), (12, 42), (40, 38), (4, 45), (44, 45), (36, 35)):
        for s in (-1, 1): p.line([(x, y), (x + 4 * s, y - 4)], LGRN); p.line([(x, y), (x + 5 * s, y - 1)], LGRN)
    spots(p, ((24, 27), (22, 34), (20, 41), (28, 43), (15, 45)), BRN, 2, 1)


# ---- homes and traces of animals ----
def anthill(p):
    p.poly([(6, 20), (18, 7), (27, 6), (41, 20)], TAN); p.rect((0, 19, 47, 47), BRN); p.rect((0, 18, 7, 20), GRN); p.rect((40, 18, 47, 20), GRN)
    p.poly([(8, 21), (18, 9), (27, 8), (39, 21)], TAN)
    T = CREAM
    thick(p, [(23, 7), (22, 16), (27, 22), (22, 29), (26, 37), (24, 42)], T, 3)
    for pts, (x, y, rx, ry) in (([(25, 20), (14, 23)], (10, 24, 6, 3)), ([(26, 23), (36, 25)], (39, 26, 6, 3)), ([(23, 29), (12, 34)], (9, 35, 6, 3)), ([(25, 35), (36, 36)], (39, 37, 6, 4)), ([(24, 41), (24, 43)], (23, 43, 9, 3))):
        thick(p, pts, T, 3); p.ell((x - rx, y - ry, x + rx, y + ry), T)
    spots(p, ((6, 25), (9, 25), (12, 25), (8, 22), (11, 22)), WHT, 2, 2)   # eggs, seeds, the queen
    spots(p, ((35, 27), (38, 27), (41, 27), (37, 24), (40, 24)), GRN, 2, 2)
    p.ell((18, 41, 24, 45), DBRN); p.circle(26, 43, 1, DBRN); p.rect((28, 42, 29, 44), DBRN); p.rect((26, 40, 28, 40), GOLD)
    for x, y in ((21, 12), (26, 22), (16, 23), (23, 30), (14, 33), (32, 24), (26, 36), (33, 36), (8, 35), (39, 38), (12, 17), (34, 16)): p.rect((x, y, x + 2, y), DBRN); p.dot(x + 1, y - 1, DBRN) if y % 2 else p.dot(x, y + 1, DBRN)
    spots(p, ((3, 29), (44, 32), (17, 37), (31, 31), (4, 42), (44, 45)), GREY, 2, 2)


def termite_mound(p):
    p.circle(39, 10, 6, YEL); p.rect((0, 34, 47, 47), GOLD)
    p.rect((4, 21, 5, 34), DBRN); p.ell((-8, 15, 16, 23), DGRN)           # an acacia far off
    p.poly([(9, 44), (13, 30), (14, 18), (19, 16), (20, 5), (24, 1), (28, 6), (29, 15), (33, 12), (36, 17), (35, 28), (40, 44)], RUST)
    for pts in ([(20, 18), (18, 32), (15, 43)], [(26, 8), (26, 22), (28, 42)], [(33, 17), (32, 30), (35, 43)]): p.line(pts, DBRN, 2)
    for pts in ([(22, 6), (22, 20), (21, 36)], [(16, 21), (15, 30)], [(30, 18), (30, 28)]): p.line(pts, ORG, 2)
    spots(p, ((23, 27), (17, 37), (31, 34), (24, 13), (32, 22)), INK, 2, 3)
    grass(p, (3, 7, 11, 37, 41, 45), 47, 11, OLIVE); grass(p, (5, 43), 46, 8, BRN)


def wasp_nest(p):
    leaf(p, 2, 14, 12, 8, GRN, DGRN); leaf(p, 46, 13, -10, 11, GRN, DGRN); leaf(p, 34, 3, 12, -5, GRN, DGRN); leaf(p, 8, 3, -9, 8, GRN, DGRN)
    thick(p, [(-2, 6), (20, 5), (48, 9)], BRN, 4); p.rect((22, 6, 25, 11), BRN)
    p.ell((8, 9, 39, 42), LGREY)
    for j, (x0, x1, y0, y1) in enumerate(((11, 36, 9, 20), (8, 39, 14, 27), (8, 39, 20, 33), (10, 37, 26, 39))): p.arc((x0, y0, x1, y1), 15, 165, GREY if j % 2 else DGREY, 2)   # paper, layer on layer
    for x, y in ((15, 16), (29, 14), (13, 26), (32, 24), (22, 21), (24, 31)): p.line([(x, y), (x + 4, y + 1)], WHT)
    p.ell((18, 35, 28, 43), INK); p.ell((20, 37, 26, 41), DBRN)
    for x, y, s in ((38, 35, 1), (8, 38, -1), (42, 23, 1), (28, 45, 1)):   # the wasps
        p.ell((x - 2, y - 4, x + 1, y - 1), WHT); p.rect((x - 3, y, x + 3, y + 1), YEL); p.rect((x - 1, y, x - 1, y + 1), INK); p.rect((x + 1, y, x + 1, y + 1), INK); p.rect((x + 3 * s - (s < 0), y, x + 3 * s + (s > 0), y + 1), INK)


def weaver_nest(p):
    p.ell((30, 9, 45, 14), WHT); thick(p, [(-2, 3), (22, 5), (48, 2)], BRN, 3)
    for x, y, dx, dy in ((3, 4, -3, 13), (37, 4, 9, 6), (28, 4, 3, 9)): leaf(p, x, y, dx, dy, GRN)
    p.line([(17, 5), (18, 12)], OLIVE, 3); p.ell((4, 10, 32, 34), GOLD); p.poly([(5, 24), (5, 41), (16, 41), (18, 31)], GOLD)   # the woven flask and its tube
    for y in range(10, 42):
        for x in range(4, 33):
            if p.im.getpixel((x, y))[:3] == (240, 180, 41): p.dot(x, y, OLIVE if (x + 2 * y) % 8 < 2 else TAN if (x - 2 * y) % 8 < 2 else GOLD)
    p.ell((5, 38, 16, 43), DBRN)
    p.rect((20, 44, 47, 46), BRN); p.ell((27, 31, 40, 43), YEL); p.circle(28, 30, 5, YEL); p.poly([(33, 34), (46, 40), (36, 41)], OLIVE)   # its weaver
    p.poly([(23, 28), (30, 27), (30, 33), (25, 34)], INK); p.poly([(24, 29), (18, 32), (24, 33)], INK); p.rect((27, 29, 28, 30), RED); p.line([(39, 40), (46, 44)], OLIVE, 2)
    p.line([(31, 42), (31, 44)], DBRN); p.line([(35, 42), (35, 44)], DBRN)


def rabbit_burrow(p):
    p.ell((28, 2, 44, 7), WHT); p.rect((0, 15, 47, 47), BRN); p.rect((0, 13, 47, 16), GRN); grass(p, (2, 20, 25, 38, 43, 46), 14, 6, GRN)
    spots(p, ((3, 21), (27, 20), (43, 22), (22, 43), (44, 44)), TAN, 4, 2)
    thick(p, [(10, 15), (14, 24), (12, 31)], DBRN, 7); thick(p, [(15, 25), (28, 26), (36, 24)], DBRN, 6); thick(p, [(36, 14), (36, 25)], DBRN, 5)
    p.ell((2, 27, 24, 42), DBRN); p.ell((27, 29, 46, 42), DBRN); thick(p, [(33, 26), (36, 32)], DBRN, 6)
    p.ell((4, 37, 22, 42), GOLD); p.ell((29, 38, 44, 42), GOLD)            # beds of hay
    p.ell((8, 30, 20, 40), LGREY); p.circle(8, 32, 3, LGREY); p.rect((9, 23, 10, 31), LGREY); p.rect((6, 23, 7, 31), LGREY); p.rect((6, 24, 6, 28), PINK); p.rect((6, 31, 7, 32), INK); p.ell((18, 34, 21, 37), WHT)   # the mother
    for x in (31, 36, 41): p.rect((x - 1, 35, x + 2, 39), LGREY); p.rect((x - 1, 33, x - 1, 35), PINK); p.rect((x + 1, 33, x + 1, 35), PINK); p.dot(x - 1, 36, INK)   # her young
    p.ell((8, 9, 13, 16), LGREY); p.rect((8, 3, 9, 9), LGREY); p.rect((12, 3, 13, 9), LGREY); p.rect((8, 4, 8, 8), PINK); p.rect((13, 4, 13, 8), PINK); p.dots([(9, 11), (12, 11)], INK); p.rect((10, 13, 11, 13), PINK)   # and one at the door


def frogspawn(p):
    for x, y, r in ((9, 9, 8), (41, 41, 9)): p.circle(x, y, r, GRN); p.poly([(x, y), (x + r + 1, y - 3), (x + r + 1, y + 3)], TEAL); p.line([(x, y), (x - r + 2, y + 2)], LGRN)   # lily pads
    for x in (39, 43): p.line([(x, 0), (x - 1, 20)], DGRN, 2)
    eggs = [(24 + dx * 7 + (dy % 2) * 3.5, 26 + dy * 6) for dy in range(-3, 4) for dx in range(-3, 4)]
    eggs = [(round(x), round(y)) for x, y in eggs if ((x - 24) / 19) ** 2 + ((y - 27) / 16) ** 2 < 1]
    for x, y in eggs: p.ell((x - 4, y - 4, x + 4, y + 4), LBLUE)
    for x, y in eggs: p.ell((x - 3, y - 3, x + 2, y + 2), WHT); p.ell((x - 2, y - 2, x + 1, y + 1), INK)   # a dark dot in each
    for x, y, s in ((10, 41, 1), (38, 7, -1), (21, 45, 1)): p.ell((x - 2, y - 1, x + 2, y + 2), INK); p.line([(x + 2 * s, y), (x + 5 * s, y + 1), (x + 7 * s, y - 1)], INK)   # the first tadpoles


def shed_antler(p):
    p.ell((-6, -8, 20, 10), DGRN); p.ell((24, -8, 56, 8), DGRN); p.rect((0, 36, 47, 47), BRN); p.ell((-8, 30, 26, 46), DGRN); p.ell((22, 32, 56, 46), DGRN); p.rect((0, 41, 47, 47), BRN)
    thick(p, [(6, 38), (16, 36), (28, 30), (37, 20), (39, 7)], CREAM, 4)   # the beam and its tines
    for pts in ([(13, 36), (9, 28), (10, 20)], [(21, 34), (19, 23), (22, 14)], [(30, 28), (28, 18), (31, 9)], [(37, 20), (43, 15), (45, 9)]): thick(p, pts, CREAM, 3)
    for x, y in ((10, 19), (22, 13), (31, 8), (39, 5), (45, 8)): p.rect((x, y - 1, x, y + 1), WHT)
    p.line([(9, 39), (18, 37), (29, 32), (38, 22)], TAN, 2); p.ell((2, 34, 8, 42), TAN); p.ell((3, 36, 6, 40), BRN)
    for x, y, c in ((16, 44, ORG), (34, 43, GOLD), (42, 45, ORG), (26, 46, GOLD), (44, 40, GOLD)): p.ell((x - 3, y - 1, x + 3, y + 1), c)
    for x, y in ((3, 46), (22, 40)): p.rect((x, y - 1, x, y + 1), CREAM); p.ell((x - 2, y - 4, x + 2, y - 2), RED)


def monarch_chrysalis(p):
    p.ell((-16, 24, 18, 60), GRN); p.ell((28, 30, 66, 64), GRN)
    thick(p, [(0, 2), (48, 6)], BRN, 3); leaf(p, 4, 3, 13, 12, GRN, LGRN); leaf(p, 44, 6, -11, 12, GRN, LGRN)
    p.rect((23, 5, 24, 10), INK)
    p.ell((15, 9, 32, 30), TEAL); p.poly([(15, 19), (32, 19), (30, 32), (25, 42), (22, 42), (17, 32)], TEAL)   # jade green
    p.rect((16, 16, 31, 17), INK); p.rect((16, 18, 31, 18), GOLD); p.rect((18, 14, 29, 14), GOLD)             # a band of gold
    p.ell((18, 20, 21, 31), WHT); p.line([(24, 20), (24, 40)], DGRN); p.line([(28, 20), (26, 38)], DGRN)
    for x, y in ((20, 34), (27, 33), (23, 38), (29, 26)): p.rect((x, y, x + 1, y + 1), GOLD)
    for s in (-1, 1):                                                      # and one that is out already
        x = lambda v: 39 + s * v
        p.poly([(x(0), 31), (x(7), 24), (x(8), 32), (x(1), 36)], ORG); p.poly([(x(0), 36), (x(6), 35), (x(5), 42), (x(1), 40)], ORG)
        p.line([(x(0), 31), (x(7), 24), (x(8), 32), (x(1), 36)], INK); p.line([(x(1), 36), (x(6), 35), (x(5), 42), (x(1), 40)], INK)
    p.rect((39, 29, 39, 41), INK); p.dots([(31, 27), (47, 27), (32, 31), (46, 31), (34, 40), (44, 40)], WHT)


# ---- lights of the night ----
def firefly_meadow(p):
    p.circle(38, 8, 5, CREAM); p.circle(36, 7, 4, NAVY); p.ell((-10, 22, 26, 44), DPURP); p.ell((18, 24, 60, 46), DPURP)
    for x, y, h in ((4, 30, 18), (43, 31, 20), (35, 30, 12)): fir(p, x, y, h, INK)
    p.rect((0, 34, 47, 47), DGRN); grass(p, range(1, 48, 4), 46, 13, GRN); grass(p, range(3, 48, 6), 47, 9, LGRN)
    for x, y, r in ((12, 12, 2), (22, 20, 3), (31, 25, 2), (9, 27, 3), (18, 32, 2), (39, 34, 3), (27, 37, 2), (26, 8, 2), (6, 39, 2), (45, 20, 2), (15, 21, 1)):
        p.circle(x, y, r, OLIVE); p.circle(x, y, max(0, r - 1), YEL); p.dot(x, y, WHT)   # each with its glow


def glow_worm_cave(p):
    p.poly([(0, 0), (48, 0), (48, 47), (43, 30), (38, 18), (30, 10), (22, 8), (12, 14), (5, 28), (0, 40)], INK)
    for x, l in ((15, 9), (21, 5), (27, 7), (33, 11), (38, 6), (10, 8)): p.poly([(x - 2, 9), (x + 2, 9), (x, 11 + l)], INK)
    for i, (x, y) in enumerate(((3, 4), (8, 8), (12, 3), (17, 6), (22, 2), (26, 6), (31, 3), (36, 7), (41, 3), (45, 9), (3, 13), (40, 14), (45, 20), (4, 22), (20, 1), (30, 9), (43, 27), (8, 15), (13, 11), (35, 12))):
        p.rect((x, y, x + i % 2, y + 1), TEAL if i % 3 else MINT); p.rect((x, y + 2, x, y + 3 + i % 4), MINT) if i % 3 == 0 else None   # blue-green lights, silk threads
    p.rect((0, 34, 47, 47), BLUE); p.poly([(0, 30), (6, 35), (0, 40)], INK); p.poly([(48, 29), (41, 34), (48, 40)], INK)
    for x, y in ((8, 38), (18, 41), (28, 37), (37, 43), (12, 45), (24, 45), (33, 40), (43, 39)): p.rect((x, y, x + 2, y), TEAL)
    p.poly([(14, 38), (34, 38), (30, 43), (18, 43)], RUST); p.rect((14, 38, 34, 38), ORG)   # a boat below
    for x, c in ((20, RED), (27, YEL)): p.rect((x - 1, 33, x + 2, 38), c); p.rect((x, 30, x + 1, 32), TAN)


# ---- finds of the shore ----
def scallop_shell(p):
    p.rect((0, 0, 47, 9), BLUE); p.ell((-8, 4, 20, 12), BLUE); p.ell((14, 3, 40, 11), BLUE); p.ell((34, 5, 60, 12), BLUE)
    for x0, x1, y in ((-6, 20, 11), (16, 38, 10), (34, 52, 12)): p.arc((x0, y - 6, x1, y + 2), 0, 180, WHT, 2)
    spots(p, ((3, 20), (42, 19), (5, 36), (41, 41), (9, 44), (44, 30)), BRN, 2, 1)
    p.poly([(14, 39), (34, 39), (33, 45), (15, 45)], CORAL); p.rect((15, 41, 33, 41), LPINK)
    n = 9
    for k in range(n):                                                     # ribs like a fan
        a = -152 + k * 124 / (n - 1); x, y = at(24, 41, a, 22); p.poly([(23, 42), at(24, 41, a - 8, 23), at(24, 41, a + 8, 23), (25, 42)], CORAL if k % 2 else LPINK); p.ell((round(x) - 3, round(y) - 3, round(x) + 3, round(y) + 3), CORAL if k % 2 else LPINK)
    for r in (11, 18): p.arc((24 - r, 41 - r, 24 + r, 41 + r), 206, 334, RED)


def queen_conch(p):
    p.rect((0, 34, 47, 47), TEAL); p.rect((0, 32, 47, 34), WHT); spots(p, ((4, 38), (36, 42), (20, 45), (43, 37), (8, 43)), SKY, 4, 1)
    p.rect((0, 0, 47, 31), SKY); p.ell((3, 4, 15, 8), WHT); p.ell((-10, 26, 60, 46), TAN); p.rect((0, 38, 47, 47), TAN); spots(p, ((3, 41), (40, 42), (20, 45), (44, 37), (8, 46)), BRN, 2, 1)
    p.poly([(4, 24), (13, 14), (24, 8), (37, 9), (44, 20), (43, 32), (33, 40), (21, 39), (10, 32)], CREAM)
    for x, y, a in ((13, 14, -130), (20, 10, -110), (28, 8, -90), (36, 9, -60), (42, 16, -30)): x2, y2 = at(x, y, a, 7); p.poly([(x - 3, y + 2), (x2, y2), (x + 3, y + 1)], CREAM)   # its horns
    for pts in ([(13, 16), (19, 20), (15, 27)], [(20, 12), (25, 17), (22, 21)], [(28, 11), (32, 15)], [(8, 22), (11, 26)]): p.line(pts, ORG, 2)
    p.poly([(19, 27), (28, 19), (40, 17), (46, 23), (44, 34), (34, 41), (24, 39)], PINK); p.poly([(23, 29), (30, 23), (39, 21), (41, 26), (35, 34), (27, 35)], DPINK); p.poly([(26, 30), (34, 26), (37, 28), (31, 33)], DRED)   # the pink mouth


def cowries(p):
    spots(p, ((4, 4), (41, 22), (22, 24), (3, 30), (26, 3), (44, 44), (20, 45)), BRN, 2, 1)
    def cowrie(x, y, rx, ry, c, d, top):
        p.ell((x - rx, y - ry, x + rx, y + ry), c)
        if top:
            p.ell((x - rx + 2, y - ry + 2, x + rx - 2, y + ry - 2), d)
            for i, (dx, dy) in enumerate(((-.5, -.4), (0, -.55), (.5, -.4), (-.25, 0), (.3, 0), (-.5, .4), (0, .5), (.5, .4))): p.ell((round(x + dx * rx) - 1, round(y + dy * ry) - 1, round(x + dx * rx) + 1, round(y + dy * ry)), c)
        else:
            p.rect((x - 1, y - ry + 3, x + 1, y + ry - 3), DBRN)
            for yy in range(y - ry + 4, y + ry - 3, 3): p.rect((x - 4, yy, x - 2, yy), DBRN); p.rect((x + 2, yy, x + 4, yy), DBRN)   # toothed below
    cowrie(13, 14, 9, 11, WHT, RUST, True); cowrie(34, 13, 9, 11, CREAM, None, False); cowrie(14, 36, 8, 9, GOLD, None, False); cowrie(34, 36, 10, 9, LPINK, PURP, True)
    p.circle(23, 24, 0, BRN)


def sea_glass(p):
    p.rect((0, 0, 47, 8), TEAL); p.ell((-6, 2, 26, 12), TEAL); p.ell((20, 1, 54, 11), TEAL); p.arc((-6, 2, 26, 13), 0, 180, WHT, 2); p.arc((20, 1, 54, 12), 0, 180, WHT, 2)
    spots(p, ((2, 18), (44, 16), (23, 20), (3, 34), (44, 33), (24, 45), (12, 45)), BRN, 2, 1)
    for pts, c, l in (([(5, 18), (14, 15), (19, 21), (14, 28), (6, 26)], GRN, LGRN), ([(26, 15), (37, 16), (41, 23), (34, 28), (25, 24)], BLUE, SKY), ([(8, 32), (18, 31), (21, 39), (13, 43), (5, 40)], BRN, ORG),
                      ([(26, 31), (34, 30), (36, 38), (29, 42), (23, 37)], WHT, LBLUE), ([(39, 35), (45, 37), (44, 44), (37, 44)], RED, PINK)):
        p.poly(pts, c); x, y = pts[0]; p.poly([(x + 3, y + 3), (x + 9, y + 2), (x + 7, y + 6), (x + 4, y + 7)], l)   # worn smooth, a light in each
        p.line(pts + [pts[0]], c, 2)


def driftwood(p):
    p.ell((28, 4, 44, 9), WHT); p.ell((4, 8, 16, 12), WHT); p.rect((0, 17, 47, 25), BLUE); waves(p, ((3, 20), (20, 22), (36, 19), (41, 23)), WHT); p.rect((0, 26, 47, 27), WHT); p.rect((0, 28, 47, 47), TAN)
    spots(p, ((4, 44), (20, 45), (40, 44), (44, 38), (3, 33)), BRN, 2, 1)
    thick(p, [(3, 39), (14, 36), (28, 35), (42, 28)], LGREY, 7)            # a bleached trunk
    for pts, w in (([(26, 34), (24, 24), (28, 14)], 4), ([(25, 25), (18, 17)], 3), ([(36, 31), (38, 19), (44, 13)], 3), ([(28, 16), (33, 11)], 2), ([(12, 36), (9, 27)], 3), ([(41, 29), (47, 28)], 3)): thick(p, pts, LGREY, w)
    for pts in ([(5, 40), (16, 37), (29, 36), (41, 30)], [(8, 37), (17, 35)], [(26, 31), (25, 24)], [(37, 27), (38, 21)]): p.line(pts, GREY)
    p.ell((1, 36, 6, 43), GREY); p.ell((2, 38, 4, 41), DGREY); p.ell((20, 34, 24, 37), DGREY)
    p.ell((30, 39, 39, 45), RED); p.line([(31, 38), (29, 36)], RED); p.line([(38, 38), (41, 36)], RED); p.line([(30, 43), (27, 45)], RED, 2); p.line([(39, 43), (42, 45)], RED, 2); p.rect((32, 40, 33, 41), WHT); p.rect((36, 40, 37, 41), WHT); p.dots([(33, 41), (36, 41)], INK)   # a crab


def mermaids_purse(p):
    p.ell((-10, 36, 22, 56), TAN); p.ell((16, 38, 60, 58), TAN); spots(p, ((6, 42), (40, 43), (22, 45)), BRN, 2, 1)
    for x, h in ((4, 40), (43, 44)):                                       # weed it hangs on
        for k in range(h): p.rect((x + round(1.6 * math.sin(k / 3)), 44 - k, x + 1 + round(1.6 * math.sin(k / 3)), 44 - k), GRN)
        for k in range(6, h - 2, 8): p.ell((x - 3 + (k // 8 % 2) * 4, 41 - k, x + 1 + (k // 8 % 2) * 4, 44 - k), LGRN)
    for s in (-1, 1):                                                      # four curling horns
        x = lambda v: 23.5 + s * v
        p.line([(x(9), 12), (x(13), 7), (x(12), 2), (x(8), 2)], DBRN, 2); p.line([(x(9), 34), (x(13), 39), (x(11), 44), (x(7), 44)], DBRN, 2)
    p.rrect((13, 10, 34, 37), 4, DBRN); p.rrect((15, 12, 32, 35), 3, BRN); p.ell((16, 13, 31, 34), ORG)   # the light shines through
    p.poly([(23, 15), (30, 22), (24, 27), (17, 22)], GREY); p.line([(23, 26), (25, 31), (21, 33)], GREY, 2); p.rect((21, 19, 21, 20), INK); p.rect((25, 19, 25, 20), INK); p.ell((19, 27, 22, 30), YEL)   # the skate inside, its yolk
    spots(p, ((9, 8), (37, 14), (38, 30), (10, 26), (36, 4)), WHT, 2, 2)


def whirlpool(p):
    for r, c in ((31, BLUE), (23, TEAL), (16, BLUE), (10, NAVY), (4, INK)): p.ell((24 - r, 25 - r * 3 // 4, 24 + r, 25 + r * 3 // 4), c)
    for arm in range(3):                                                   # three arms of foam wind in
        pts = []
        for k in range(40):
            a = arm * 120 + k * 11; r = 29 - k * .68; pts.append((24 + r * math.cos(math.radians(a)), 25 + r * .75 * math.sin(math.radians(a))))
        p.line(pts[:26], WHT, 2); p.line(pts[25:], SKY)
    spots(p, ((3, 3), (42, 5), (5, 44), (41, 43)), WHT, 4, 1)


def glowing_bay(p):
    spots(p, ((5, 4), (14, 9), (25, 3), (33, 8), (20, 13), (44, 12), (8, 14)), WHT); p.circle(40, 5, 3, CREAM)
    p.poly([(0, 20), (0, 14), (8, 11), (18, 18), (30, 15), (48, 20)], DPURP); p.rect((0, 20, 47, 33), BLUE); p.rect((0, 20, 47, 23), NAVY)
    for y, x0 in ((26, 2), (30, 14), (24, 28)): p.rect((x0, y, x0 + 13, y), TEAL)
    p.poly([(0, 33), (10, 29), (22, 33), (34, 30), (47, 34), (48, 48), (0, 48)], TAN)
    for off, c, w in ((0, TEAL, 5), (2, SKY, 3), (4, WHT, 1)): p.line([(0, 30 + off), (10, 26 + off), (22, 31 + off), (34, 27 + off), (48, 32 + off)], c, w)   # the shining surf
    for i, (x, y) in enumerate(((6, 43), (11, 40), (17, 43), (22, 39), (28, 42), (33, 38))): p.rect((x, y, x + 1, y + 2), SKY)   # steps that glow
    thick(p, [(41, 48), (42, 34), (40, 20)], INK, 3)
    for pts in ([(40, 19), (34, 14), (27, 15), (23, 20)], [(40, 19), (36, 9), (30, 6)], [(40, 19), (33, 21), (29, 27)], [(40, 19), (45, 13), (50, 13)], [(40, 19), (45, 21), (48, 28)]): thick(p, pts, INK, 3)   # a palm


# ---- minerals ----
def crystal(p, x, y, a, l, w, c, d, tip):                                  # a six-sided prism from (x, y) towards a
    ux, uy = math.cos(math.radians(a)), math.sin(math.radians(a)); q = lambda t, s: (x + ux * t - uy * s, y + uy * t + ux * s)
    p.poly([q(0, -w), q(l, -w), q(l + w * 1.5, 0), q(l, w), q(0, w)], c); p.poly([q(0, w / 3), q(l, w / 3), q(l + w * 1.5, 0), q(l, w), q(0, w)], d); p.poly([q(l, -w), q(l + w * 1.5, 0), q(l, w / 3)], tip)


def amethyst_cluster(p):
    p.ell((-8, 38, 56, 58), DGREY); p.ell((3, 35, 44, 50), GREY)
    for x, y, a, l, w in ((12, 40, -145, 13, 4), (36, 40, -35, 13, 4), (14, 39, -118, 22, 4), (34, 39, -62, 21, 4), (21, 40, -98, 29, 5), (29, 41, -80, 22, 4), (18, 43, -125, 10, 4), (33, 44, -60, 9, 3), (25, 44, -92, 12, 4)): crystal(p, x, y, a, l, w, LPURP, PURP, WHT)
    p.ell((6, 41, 41, 52), DPURP); spots(p, ((10, 45), (20, 44), (30, 46), (37, 44), (15, 46)), LPURP, 2, 1)


def pyrite_cubes(p):
    p.poly([(0, 48), (0, 30), (10, 22), (24, 28), (36, 20), (48, 28), (48, 48)], DGREY); p.poly([(0, 48), (0, 38), (12, 34), (28, 42), (48, 36), (48, 48)], GREY)
    spots(p, ((5, 42), (30, 45), (43, 41), (14, 46), (22, 44)), WHT, 2, 1)
    def cube(x, y, s):                                                     # top, left, right, and the lines in its faces
        h = s // 2
        p.poly([(x, y - h), (x + s, y), (x, y + h), (x - s, y)], YEL); p.poly([(x - s, y), (x, y + h), (x, y + h + s), (x - s, y + s)], GOLD); p.poly([(x + s, y), (x, y + h), (x, y + h + s), (x + s, y + s)], DGOLD)
        for k in range(3, s, 4): p.line([(x - s, y + k), (x, y + h + k)], YEL); p.line([(x + k, y + h - k // 2), (x + k, y + h + s - k // 2)], GOLD)
    cube(24, 9, 12); cube(11, 25, 9); cube(37, 26, 8); cube(25, 32, 6)


def malachite(p):
    p.rect((0, 38, 47, 47), DBRN); p.rect((0, 37, 47, 38), BRN)
    p.poly([(6, 42), (2, 28), (8, 12), (20, 4), (34, 5), (44, 16), (45, 32), (38, 43), (20, 45)], DGRN)
    inside = lambda x, y: p.im.getpixel((x, y))[:3] == (43, 102, 54)
    eyes = ((15, 18), (33, 15), (28, 35), (9, 36), (43, 34))
    for y in range(3, 46):
        for x in range(1, 47):
            if inside(x, y):
                d = min(math.dist((x, y), e) for e in eyes) + 1e-3; p.dot(x, y, (DGRN, TEAL, LGRN, GRN, DGRN, INK, GRN, TEAL, LGRN, DGRN, GRN)[int(d / 1.55) % 11])   # bands round the eyes


def agate_slice(p):
    p.ell((1, 3, 46, 45), BRN)
    def ring(k, c):                                                        # a wobbly ring, k in from the rim
        pts = []
        for a in range(0, 360, 12): r = 1 + .07 * math.sin(math.radians(a * 3 + k * 8)) + .05 * math.cos(math.radians(a * 2)); pts.append((23.5 + (22 - k) * r * math.cos(math.radians(a)), 24 + (20.5 - k) * r * math.sin(math.radians(a))))
        p.poly(pts, c)
    for k, c in ((1.5, CREAM), (3, ORG), (5, WHT), (6.5, RUST), (9, CREAM), (10.5, TEAL), (13, WHT)): ring(k, c)
    p.ell((16, 17, 31, 31), LPURP)
    for a in range(15, 375, 30): p.line([at(23.5, 24, a, 3), at(23.5, 24, a, 7)], WHT)   # crystals in the middle
    p.ell((21, 22, 26, 26), NAVY)


def gypsum_rose(p):
    p.ell((-12, 32, 30, 56), ORG); p.ell((18, 34, 62, 60), ORG); p.circle(41, 7, 4, YEL)
    p.ell((10, 14, 38, 42), TAN)
    for x, y, a, l, w in ((24, 20, -90, 17, 9), (16, 22, -140, 16, 8), (33, 21, -42, 16, 8), (12, 31, 175, 11, 7), (36, 31, 8, 11, 7), (17, 37, 130, 10, 7), (31, 37, 52, 10, 7), (24, 30, -115, 12, 8), (28, 31, -62, 12, 7), (20, 34, -165, 9, 6), (29, 36, 15, 8, 6), (24, 36, 92, 8, 7)):
        x2, y2 = at(x, y, a, l); nx, ny = math.cos(math.radians(a + 90)), math.sin(math.radians(a + 90)); at2 = lambda t, s: (x + (x2 - x) * t + nx * w * s, y + (y2 - y) * t + ny * w * s)
        blade = [(x, y), at2(.45, 1), at2(.9, .7), at2(1, 0), at2(.9, -.7), at2(.45, -1)]; p.poly(blade, TAN); p.poly([(x, y), at2(.45, -1), at2(.9, -.7), at2(1, 0), at2(.5, 0)], CREAM); p.line(blade[1:], BRN)   # blades like petals
    p.ell((21, 28, 28, 34), RUST)


def watermelon_tourmaline(p):
    for x, y, h, top in ((8, 8, 36, 0), (40, 12, 33, 0)):                  # two standing crystals
        p.rect((x - 5, y, x + 5, y + h), GRN); p.rect((x - 2, y, x + 1, y + h), PINK); p.rect((x + 4, y, x + 5, y + h), DGRN); p.poly([(x - 5, y), (x, y - 6), (x + 5, y)], LGRN)
        for yy in range(y + 5, y + h, 9): p.rect((x - 5, yy, x - 3, yy), LGRN)
    p.rect((0, 42, 47, 47), LGREY); p.rect((0, 42, 47, 42), WHT)
    for k, c in ((0, DGRN), (2, GRN), (4, LGRN), (5, WHT), (7, PINK), (11, DPINK)): r = 18 - k; p.poly([at(24, 23, a, r) for a in range(-90, 270, 60)], c)   # a slice: green rind, pink heart
    for a in range(-90, 270, 60): p.line([at(24, 23, a, 3), at(24, 23, a, 9)], LPINK)


def fire_opal(p):
    for k, c in ((0, DGOLD), (2, GOLD), (4, DGOLD)): p.ell((4 + k, 3 + k, 43 - k, 44 - k), c)   # its gold setting
    for x, y in ((24, 3), (24, 44), (4, 24), (43, 24), (10, 9), (37, 9), (10, 38), (37, 38)): p.circle(x, y, 2, YEL)
    p.ell((9, 8, 38, 39), TEAL)
    cs = (ORG, TEAL, RED, BLUE, LGRN, TEAL, GOLD, PURP, PINK, BLUE)
    R = random.Random(5); cells = [(R.uniform(8, 39), R.uniform(8, 39), cs[i % 10]) for i in range(34)]
    for y in range(8, 40):
        for x in range(9, 39):
            if p.im.getpixel((x, y))[:3] == (47, 163, 154) and ((x - 23.5) / 14.5) ** 2 + ((y - 23.5) / 15.5) ** 2 <= 1: p.dot(x, y, min(cells, key=lambda c: math.dist(c[:2], (x, y)))[2])   # patches of every colour
    p.ell((14, 12, 20, 16), WHT)


def fluorite(p):
    p.rect((0, 40, 47, 47), DGREY); p.rect((0, 40, 47, 40), GREY)
    def octa(x, y, r, l, m, d, k):                                         # two pyramids, base to base
        p.poly([(x, y - r), (x - r, y), (x - r // 4, y + r // 4)], m); p.poly([(x, y - r), (x + r, y), (x - r // 4, y + r // 4)], l)
        p.poly([(x, y + r), (x - r, y), (x - r // 4, y + r // 4)], d); p.poly([(x, y + r), (x + r, y), (x - r // 4, y + r // 4)], k)
    octa(32, 16, 14, LPURP, PURP, DPURP, PURP); octa(14, 27, 13, LGRN, TEAL, DGRN, TEAL); octa(34, 36, 10, WHT, SKY, BLUE, SKY)
    spots(p, ((5, 6), (12, 11), (44, 4), (45, 28), (3, 16)), WHT, 2, 2)


def amber_mosquito(p):
    p.rect((0, 39, 47, 47), DBRN); p.rect((0, 38, 47, 39), BRN)
    p.poly([(8, 42), (2, 29), (6, 13), (18, 4), (33, 4), (43, 14), (46, 28), (39, 42), (24, 45)], ORG); p.poly([(10, 38), (6, 28), (9, 15), (19, 8), (32, 8), (39, 16), (42, 28), (36, 38), (24, 41)], GOLD)
    p.poly([(11, 18), (19, 11), (24, 11), (15, 19), (12, 25)], YEL); p.ell((31, 31, 36, 35), YEL); p.ell((12, 31, 14, 33), YEL); p.ell((34, 15, 36, 17), YEL)   # light and bubbles
    p.ell((17, 15, 24, 30), CREAM); p.ell((24, 15, 31, 30), CREAM)         # wings
    p.line([(24, 19), (25, 35)], DBRN, 3); p.ell((21, 15, 27, 22), DBRN); p.circle(24, 13, 2, DBRN); p.line([(24, 11), (23, 6)], DBRN)
    for s in (-1, 1):
        for y, a, b in ((18, 12, 8), (20, 13, 22), (22, 11, 36)): p.line([(24, y), (24 + s * 7, (y + b) // 2 - 2), (24 + s * a, b + 4)], DBRN)
    p.rect((24, 26, 26, 26), TAN); p.rect((24, 30, 26, 30), TAN)


def gold_in_quartz(p):
    p.rect((0, 38, 47, 47), DPURP)
    p.poly([(4, 43), (1, 28), (9, 12), (19, 4), (31, 7), (41, 13), (46, 29), (43, 42), (24, 45)], WHT)
    p.poly([(4, 43), (1, 28), (9, 30), (16, 44)], LGREY); p.poly([(31, 7), (41, 13), (46, 29), (38, 24)], LGREY); p.poly([(24, 45), (30, 36), (43, 42)], GREY); p.poly([(9, 12), (19, 4), (18, 13), (12, 20)], LGREY)
    for pts, w in (([(13, 42), (17, 32), (14, 24), (22, 17), (21, 9)], 4), ([(17, 31), (27, 30), (33, 20), (40, 18)], 4), ([(27, 30), (32, 37), (42, 36)], 3), ([(22, 18), (29, 14)], 2)): thick(p, pts, GOLD, w)   # the vein
    for x, y, r in ((17, 31, 4), (28, 29, 4), (22, 17, 3), (34, 20, 3)): p.circle(x, y, r, GOLD); p.rect((x - 2, y - 2, x, y), YEL)
    for pts in ([(14, 40), (18, 33)], [(20, 32), (27, 32)], [(30, 26), (34, 22)], [(33, 38), (41, 37)]): p.line(pts, DGOLD)


def crystal_cave(p):
    p.poly([(0, 0), (47, 0), (47, 12), (38, 6), (26, 10), (14, 5), (0, 14)], DBRN); p.poly([(0, 47), (0, 37), (12, 41), (26, 38), (38, 42), (47, 36), (47, 47)], DBRN)
    for x, y, a, l, w in ((50, 40, -142, 40, 3), (-1, 44, -43, 44, 4), (4, 50, -100, 13, 3), (40, 50, -78, 12, 3), (47, 50, -100, 15, 3)):   # beams as big as trees
        crystal(p, x, y, a, l + 1, w + 1.5, DBRN, DBRN, DBRN); crystal(p, x, y, a, l, w, WHT, SKY, WHT)
    p.rect((26, 36, 28, 40), RED); p.rect((26, 41, 26, 44), NAVY); p.rect((28, 41, 28, 44), NAVY); p.rect((26, 33, 28, 35), YEL)   # somebody, to see how big


# ---- landscapes ----
def fjord(p):
    p.ell((18, 2, 30, 6), WHT); p.poly([(10, 26), (22, 10), (34, 26)], LPURP); p.poly([(18, 15), (22, 10), (26, 15), (22, 17)], WHT)
    p.rect((0, 26, 47, 47), BLUE)
    p.poly([(0, 2), (6, 0), (12, 8), (17, 22), (21, 30), (0, 40)], GREY); p.poly([(47, 0), (40, 2), (33, 10), (30, 21), (26, 30), (47, 41)], GREY)   # the steep walls
    p.poly([(0, 2), (6, 0), (10, 6), (5, 8), (0, 9)], WHT); p.poly([(47, 0), (40, 2), (36, 7), (42, 8), (47, 10)], WHT)
    p.poly([(0, 20), (8, 18), (15, 23), (21, 30), (0, 40)], DGRN); p.poly([(47, 19), (38, 20), (31, 24), (26, 30), (47, 41)], DGRN); p.poly([(0, 30), (9, 29), (16, 32), (0, 40)], GRN); p.poly([(47, 30), (40, 29), (33, 33), (47, 41)], GRN)
    p.line([(40, 9), (38, 18), (40, 26), (38, 35)], WHT, 2); p.line([(7, 9), (9, 17), (7, 24)], WHT)   # waterfalls
    waves(p, ((22, 34), (14, 40), (29, 38), (4, 44), (38, 45), (24, 44)), SKY)
    p.poly([(18, 37), (29, 37), (27, 41), (20, 41)], RED); p.rect((21, 34, 26, 36), WHT); p.dots([(22, 35), (24, 35)], INK); p.rect((24, 31, 24, 33), INK)   # the ferry


def alpine_lake(p):
    peaks = (((-4, 24), (9, 9), (22, 24)), ((12, 24), (26, 2), (40, 24)), ((30, 24), (42, 11), (54, 24)))
    p.rect((0, 24, 47, 47), TEAL)
    for m in (1, -1):                                                      # the mountains, and the same upside down
        y = lambda v: v if m > 0 else 49 - v
        for (a, t, b), c in zip(peaks, (GREY, DGREY, GREY)):
            p.poly([(a[0], y(a[1])), (t[0], y(t[1])), (b[0], y(b[1]))], c if m > 0 else BLUE if c == GREY else NAVY)
            h = (a[1] - t[1]) // 3; p.poly([(t[0], y(t[1])), (t[0] - h, y(t[1] + h + 1)), (t[0] - 1, y(t[1] + h - 1)), (t[0] + 2, y(t[1] + h + 3)), (t[0] + h, y(t[1] + h + 1))], WHT if m > 0 else SKY)
    p.rect((0, 23, 47, 25), DGRN)
    for x, h in ((3, 13), (9, 9), (15, 6), (35, 7), (40, 11), (45, 14)): fir(p, x, 24, h, DGRN); p.poly([(x, 25 + h), (x - h // 3, 25), (x + h // 3, 25)], DGRN)
    for y, x in ((31, 20), (36, 4), (38, 30), (42, 14)): p.rect((x, y, x + 10, y), TEAL)
    p.ell((-8, 42, 18, 54), GRN); p.ell((32, 43, 58, 54), GRN); spots(p, ((3, 44), (9, 45), (39, 45), (44, 44)), YEL, 2, 1)


def savanna(p):
    p.rect((0, 0, 47, 7), DRED); p.rect((0, 8, 47, 15), RED); p.rect((0, 24, 47, 32), GOLD); p.circle(19, 21, 12, YEL)
    p.rect((0, 33, 47, 47), RUST); p.rect((0, 33, 47, 34), INK)
    p.rect((34, 14, 36, 36), INK); p.line([(35, 24), (28, 14)], INK, 2); p.line([(35, 21), (43, 12)], INK, 2)   # an acacia, flat-topped
    p.ell((20, 7, 50, 14), INK); p.ell((27, 4, 46, 11), INK)
    p.ell((14, 21, 25, 27), INK); p.poly([(14, 25), (11, 12), (13, 12), (18, 22)], INK); p.rect((8, 12, 13, 14), INK); p.rect((12, 9, 12, 12), INK)   # a giraffe walks home
    for x in (15, 18, 22, 25): p.rect((x, 24, x, 34), INK)
    p.line([(25, 22), (27, 27)], INK)
    grass(p, (4, 9, 24, 29, 41, 45), 47, 10, INK); grass(p, (6, 27, 43), 47, 6, DRED)
    for x, y in ((4, 4), (10, 2), (16, 5)): p.line([(x - 2, y - 1), (x, y), (x + 2, y - 1)], INK)


def lavender_rows(p):
    p.circle(37, 7, 5, YEL); p.ell((-10, 13, 24, 30), LGRN); p.ell((16, 14, 62, 32), LGRN); p.rect((0, 21, 47, 47), GRN)
    p.rect((8, 12, 17, 20), CREAM); p.poly([(6, 12), (12, 7), (19, 12)], RUST); p.rect((10, 15, 11, 17), BRN); p.rect((14, 15, 15, 20), BRN)   # the farmhouse
    for x, h in ((3, 13), (22, 11), (25, 8)): p.ell((x - 1, 20 - h, x + 1, 21), DGRN)
    for k in range(-5, 6):                                                 # rows that meet far away
        x0, x1 = 24 + k * 3.2, 24 + k * 13.5; p.poly([(x0 - .8, 21), (x0 + .8, 21), (x1 + 4.5, 48), (x1 - 4.5, 48)], PURP)
        for t in (.12, .3, .5, .7, .9): x, y = x0 + (x1 - x0) * t, 21 + 27 * t; w = round(t * 3); p.ell((round(x) - w, round(y) - w // 2, round(x) + w, round(y) + w // 2), LPURP)


def poppy_field(p):
    p.ell((4, 4, 19, 9), WHT); p.ell((28, 7, 44, 12), WHT); p.ell((-10, 16, 28, 34), LGRN); p.ell((16, 14, 62, 34), LGRN); p.rect((0, 24, 47, 47), GRN)
    for i, (x, y) in enumerate(((3, 26), (9, 25), (15, 27), (21, 25), (27, 27), (33, 25), (39, 27), (45, 25), (6, 30), (19, 30), (31, 31), (43, 30), (25, 34), (37, 35))): p.rect((x, y, x + 1 + i // 8, y + 1), RED)
    for x, y, r, h in ((9, 33, 6, 47), (25, 40, 5, 47), (39, 37, 7, 47), (18, 21, 4, 40)):
        p.line([(x, y), (x - 1, h)], DGRN, 2); p.ell((x - r, y - r + 1, x + r, y + r - 1), RED); p.chord((x - r, y - r + 1, x + r, y + r - 1), 20, 160, DRED)
        p.line([(x - r // 2, y - r + 2), (x - 1, y)], DRED); p.line([(x + r // 2, y - r + 2), (x + 1, y)], DRED); p.ell((x - r // 3, y - r // 3, x + r // 3, y + r // 3), INK)
    p.line([(31, 47), (32, 38)], DGRN); p.ell((30, 33, 33, 38), DGRN); p.line([(2, 47), (2, 41)], DGRN); p.ell((1, 37, 4, 41), DGRN)   # buds


def rice_terraces(p):
    p.poly([(-4, 18), (10, 4), (24, 16)], LPURP); p.poly([(18, 16), (35, 2), (52, 18)], LPURP)
    for k, (y, r, c) in enumerate(((12, 26, GRN), (16, 30, LBLUE), (20, 28, LGRN), (25, 32, SKY), (30, 30, GRN), (35, 34, LBLUE), (40, 30, LGRN), (45, 36, SKY))):   # step under step, water and rice
        x = (10, 34, 8, 36, 14, 34, 10, 30)[k]; pts = [(u, y + round(3 * math.sin((u - x) / 8) + 1.5 * math.cos(u / 5 + k))) for u in range(-2, 52, 2)]
        p.poly(pts + [(50, 50), (-2, 50)], c); p.line(pts, DGRN, 1 if k < 3 else 2)
    for x, y in ((6, 30), (14, 33), (22, 32), (38, 31), (4, 42), (12, 44), (20, 45)): p.rect((x, y, x, y + 1), DGRN)
    p.rect((34, 20, 41, 26), BRN); p.poly([(31, 21), (37, 14), (44, 21)], GOLD); p.rect((37, 22, 38, 26), DBRN)   # a hut
    p.rect((20, 24, 21, 27), RED); p.poly([(18, 24), (20, 21), (21, 21), (23, 24)], GOLD)   # somebody planting


def crater_lake(p):
    p.ell((3, 3, 17, 7), WHT); p.poly([(0, 20), (10, 11), (20, 15), (30, 10), (40, 14), (48, 20)], GREY); p.ell((-6, 11, 53, 46), GREY); p.rect((0, 36, 47, 47), DGRN); p.ell((-6, 11, 53, 45), GREY)
    p.ell((-2, 13, 49, 41), BRN); p.ell((1, 17, 46, 40), TAN); p.ell((3, 19, 44, 39), BLUE); p.ell((9, 23, 38, 37), NAVY)   # the rim, its inner wall, the deep lake
    spots(p, ((1, 15), (10, 12), (22, 11), (34, 12), (43, 15)), WHT, 5, 2); spots(p, ((6, 17), (39, 17)), WHT, 4, 1)
    p.poly([(12, 31), (17, 24), (19, 25), (23, 31), (20, 33), (14, 33)], DGRN); p.poly([(15, 27), (17, 24), (19, 25), (20, 27), (17, 29)], BRN)   # an island with a cone
    waves(p, ((27, 27), (32, 32), (25, 35), (8, 35), (34, 23)), SKY)
    for x, h in ((3, 12), (10, 9), (18, 10), (27, 8), (36, 11), (44, 14)): fir(p, x, 47, h, GRN)


def lava_into_the_sea(p):
    spots(p, ((4, 4), (12, 9), (22, 3), (9, 16), (30, 7)), WHT)
    p.rect((0, 32, 47, 47), NAVY)
    p.poly([(47, 8), (38, 11), (27, 15), (20, 17), (21, 24), (18, 33), (22, 38), (47, 40)], INK); p.line([(30, 18), (28, 34)], DGREY); p.line([(40, 15), (38, 36)], DGREY); p.line([(45, 14), (44, 38)], DGREY)
    thick(p, [(48, 9), (38, 13), (29, 15), (24, 18), (23, 26), (23, 35)], RED, 5); thick(p, [(48, 9), (38, 13), (29, 15), (24, 18), (23, 26), (23, 35)], ORG, 3); p.line([(47, 9), (38, 13), (29, 15), (24, 18), (23, 26), (23, 35)], YEL)
    thick(p, [(34, 14), (33, 22), (34, 34)], RED, 3); p.line([(34, 15), (33, 22), (34, 34)], YEL)
    for x, y, r in ((18, 36, 5), (12, 31, 6), (24, 38, 5), (8, 24, 6), (31, 38, 4), (37, 38, 3), (4, 16, 5)): p.circle(x, y, r, LPURP)   # steam
    for x, y, r in ((17, 35, 3), (11, 30, 3), (24, 37, 2), (7, 23, 3)): p.circle(x, y, r, WHT)
    for x, y in ((14, 42), (24, 44), (33, 43), (6, 45), (40, 45)): p.rect((x, y, x + 5, y), ORG)   # its light on the water
    waves(p, ((2, 38), (41, 42), (18, 47)), BLUE)


def black_smoker(p):
    for x, y, r in ((18, 12, 6), (22, 5, 8), (14, 3, 7), (34, 17, 4), (37, 11, 5), (33, 5, 6), (41, 4, 6)): p.circle(x, y, r, INK)
    for x, y, r in ((20, 7, 3), (16, 2, 3), (36, 9, 2), (40, 3, 3)): p.circle(x, y, r, DGREY)
    p.ell((-10, 38, 58, 60), BRN)
    p.poly([(12, 44), (15, 30), (14, 20), (17, 16), (21, 16), (23, 22), (22, 32), (27, 44)], RUST); p.poly([(28, 44), (31, 32), (31, 22), (36, 20), (38, 30), (41, 44)], RUST)   # chimneys
    for x, y in ((16, 24), (19, 29), (17, 36), (22, 40), (33, 26), (35, 32), (33, 38), (38, 42)): p.rect((x, y, x + 2, y + 1), GOLD)
    p.rect((17, 15, 21, 16), ORG); p.rect((32, 19, 36, 20), ORG)
    for x, h in ((3, 13), (6, 17), (9, 11), (43, 15), (46, 11)): p.rect((x - 1, 46 - h, x, 46), WHT); p.ell((x - 2, 42 - h, x + 1, 47 - h), RED)   # tube worms
    p.ell((24, 39, 31, 44), CORAL); p.line([(25, 43), (22, 46)], CORAL); p.line([(30, 43), (33, 46)], CORAL); p.line([(24, 40), (21, 38)], CORAL); p.line([(31, 40), (34, 38)], CORAL)   # a pale crab
    p.ell((3, 18, 10, 22), SKY); p.poly([(9, 20), (13, 17), (13, 23)], SKY); p.dot(5, 19, INK); spots(p, ((26, 26), (44, 22), (28, 14), (8, 9)), SKY)


def frozen_waterfall(p):
    p.poly([(0, 0), (12, 0), (14, 20), (10, 40), (0, 42)], DGREY); p.poly([(47, 0), (35, 0), (34, 18), (38, 40), (47, 42)], DGREY); p.rect((0, 0, 10, 3), WHT); p.rect((37, 0, 47, 3), WHT)
    for pts in ([(3, 8), (7, 14), (5, 24)], [(9, 24), (6, 34)], [(44, 9), (40, 16), (43, 27)], [(39, 28), (43, 37)]): p.line(pts, GREY, 2)
    p.rect((12, 0, 36, 8), SKY); cs = (WHT, LBLUE, SKY, WHT, BLUE, SKY, LBLUE, WHT, SKY, WHT, BLUE, LBLUE)
    for i, (x, h) in enumerate(((12, 27), (14, 34), (16, 40), (18, 42), (20, 36), (22, 42), (24, 42), (26, 39), (28, 42), (30, 42), (32, 37), (34, 30))): p.rect((x, 2, x + 1, h), SKY if cs[i] == LBLUE else cs[i]); p.dot(x, h + 1, WHT)   # columns of ice
    for x, y, h in ((8, 12, 7), (38, 14, 8), (11, 20, 6), (36, 24, 6)): p.poly([(x - 1, y), (x + 1, y), (x, y + h)], WHT)
    p.ell((-8, 38, 24, 56), WHT); p.ell((20, 39, 58, 58), WHT); p.ell((14, 41, 34, 47), BLUE); p.ell((16, 42, 32, 46), SKY)
    p.rect((25, 20, 27, 24), RED); p.rect((25, 25, 25, 28), INK); p.rect((27, 25, 27, 29), INK); p.rect((25, 17, 27, 19), YEL); p.line([(24, 21), (22, 17)], RED); p.line([(28, 21), (30, 16)], RED); p.line([(26, 0), (26, 16)], ORG)   # a climber


def karst_towers(p):
    p.circle(36, 7, 4, CORAL)
    for x, w, t, c in ((6, 5, 14, LPURP), (17, 4, 18, LPURP), (30, 5, 13, LPURP), (43, 5, 17, LPURP), (11, 6, 6, TEAL), (38, 6, 10, TEAL), (24, 5, 10, TEAL), (1, 7, 9, DGRN), (46, 7, 4, DGRN)):   # tower behind tower
        p.poly([(x - w, 32), (x - w + 1, t + 6), (x - w // 2, t), (x + w // 2, t), (x + w - 1, t + 7), (x + w + 1, 32)], c); p.ell((x - w // 2 - 1, t - 2, x + w // 2 + 1, t + 5), c)
    p.ell((-6, 24, 20, 29), WHT); p.ell((26, 26, 52, 30), WHT)             # mist at their feet
    p.rect((0, 31, 47, 47), SKY); p.rect((0, 30, 47, 31), GRN)
    for x, w, c in ((11, 5, TEAL), (24, 4, TEAL), (38, 5, TEAL)): p.poly([(x - w, 32), (x + w, 32), (x + 1, 39), (x - 1, 39)], c)
    waves(p, ((3, 36), (28, 41), (40, 44), (6, 45), (30, 35)), WHT)
    p.poly([(10, 41), (33, 41), (35, 43), (8, 43)], BRN); p.rect((20, 34, 23, 40), NAVY); p.poly([(17, 34), (21, 30), (22, 30), (26, 34)], GOLD); p.line([(26, 31), (29, 46)], BRN); p.line([(23, 36), (27, 36)], NAVY); p.rect((13, 38, 16, 40), ORG)   # a bamboo raft


def rainbow_mountains(p):
    p.ell((26, 3, 41, 7), WHT); cs = (RED, CREAM, TEAL, GOLD, PURP, CORAL, LGRN, RUST)
    def slope(x, t, base, w, o):                                           # stripes that run down with the slope
        for y in range(t, base + 1):
            half = (y - t) * w
            for xx in range(max(0, math.ceil(x - half)), min(47, math.floor(x + half)) + 1): p.dot(xx, y, cs[int((abs(xx - x) * .55 + (y - t) * .5 + math.sin(y / 3)) / 3.2 + o) % 8])
        p.line([(x - (base - t) * w, base), (x, t), (x + (base - t) * w, base)], DBRN)
    slope(9, 12, 47, 1.0, 3); slope(40, 9, 47, .95, 5); slope(24, 18, 47, 1.05, 0)
    p.poly([(0, 47), (0, 44), (14, 42), (30, 44), (47, 41), (47, 47)], DBRN)
    p.ell((20, 36, 27, 41), WHT); p.rect((26, 31, 28, 38), WHT); p.rect((26, 30, 29, 32), WHT); p.rect((21, 40, 21, 44), WHT); p.rect((26, 40, 26, 44), WHT); p.dot(28, 31, DBRN)   # an alpaca goes by


def balanced_rock(p):
    p.circle(9, 10, 6, YEL); p.rect((0, 27, 47, 33), PURP); p.poly([(0, 28), (6, 22), (16, 22), (19, 28)], PURP); p.poly([(33, 28), (36, 20), (47, 20), (47, 28)], PURP)
    p.rect((0, 33, 47, 47), ORG); p.poly([(10, 44), (17, 34), (21, 25), (29, 25), (32, 34), (39, 44)], RUST)
    for pts in ([(16, 37), (33, 37)], [(13, 41), (36, 41)], [(20, 30), (30, 30)]): p.line(pts, DBRN)
    p.ell((9, 3, 42, 25), RUST); p.ell((12, 4, 36, 15), BRN); p.ell((15, 5, 28, 10), TAN); p.line([(10, 17), (41, 17)], DBRN); p.line([(14, 21), (37, 21)], DBRN); p.line([(33, 7), (36, 16)], DBRN)   # the boulder on its thin neck
    for x, y in ((4, 42), (43, 40), (42, 46)): p.ell((x - 3, y - 2, x + 3, y + 2), OLIVE)
    p.rect((6, 45, 9, 46), DBRN); p.line([(27, 2), (25, 0)], INK); p.line([(27, 2), (29, 0)], INK)


def prismatic_spring(p):
    spots(p, ((3, 3), (40, 2), (2, 42), (44, 44), (24, 2), (45, 24)), BRN, 2, 1)
    def blob(k, c, rays):                                                  # a pool, k in from its rim; the outer rings run out in tongues
        pts = []
        for a in range(0, 360, 6):
            r = 1 + .05 * math.sin(math.radians(a * 3)) + (.14 * max(0, math.sin(math.radians(a * 9))) if rays else 0); pts.append((24 + (20 - k) * r * math.cos(math.radians(a)), 25 + (17.5 - k * .9) * r * math.sin(math.radians(a))))
        p.poly(pts, c)
    for k, c, r in ((-1, RUST, 1), (1.5, ORG, 1), (4, GOLD, 1), (6, YEL, 0), (7.5, GRN, 0), (9, TEAL, 0), (11, SKY, 0), (13, BLUE, 0), (16.5, NAVY, 0)): blob(k, c, r)
    p.line([(0, 41), (14, 46), (47, 40)], DBRN, 2)                         # the boardwalk
    for x, c in ((8, RED), (11, BLUE), (38, RED)): y = 42 if x < 20 else 40; p.rect((x, y - 3, x + 1, y), c)
    for x, y in ((18, 19), (27, 15), (30, 24)): p.ell((x - 3, y - 1, x + 3, y + 1), WHT)


def misty_firs(p):
    p.circle(34, 8, 5, WHT)
    for y, h, c, xs in ((22, 16, SKY, (3, 10, 18, 27, 36, 45)), (33, 20, TEAL, (-1, 8, 15, 24, 31, 41, 47)), (47, 26, DGRN, (3, 13, 36, 45)), (47, 17, DGRN, (22, 29))):   # row before row, darker and darker
        for i, x in enumerate(xs): fir(p, x, y + 2, h - i % 2 * 4, c)
        p.rect((0, y, 47, y + 3), c)
        if y < 40: p.ell((-10 + y % 7, y - 2, 24, y + 4), WHT); p.ell((20, y, 56, y + 5), WHT)   # mist between them
    p.line([(8, 6), (10, 8), (12, 6)], DGRN); p.line([(15, 10), (17, 12), (19, 10)], DGRN)


def stepping_stones(p):
    p.poly([(0, 0), (47, 0), (47, 10), (34, 13), (20, 10), (0, 14)], GRN); p.poly([(0, 47), (0, 37), (14, 40), (30, 36), (47, 39), (47, 47)], GRN)
    p.line([(0, 14), (20, 10), (34, 13), (47, 10)], TAN, 2); p.line([(0, 37), (14, 40), (30, 36), (47, 39)], TAN, 2)
    for y, x, w in ((17, 3, 9), (21, 34, 11), (26, 0, 7), (31, 36, 10), (34, 4, 8), (18, 22, 7), (29, 20, 5)): p.rect((x, y, x + w, y), SKY)
    for x, y, rx, ry in ((22, 40, 7, 4), (15, 32, 6, 4), (27, 27, 7, 4), (17, 21, 6, 4), (29, 15, 6, 3), (22, 8, 5, 3)):   # stones from bank to bank
        p.ell((x - rx - 1, y - ry + 2, x + rx + 1, y + ry + 2), WHT); p.ell((x - rx, y - ry + 1, x + rx, y + ry + 1), DGREY); p.ell((x - rx, y - ry, x + rx, y + ry - 1), LGREY)
    for x, y, c in ((5, 5, RED), (12, 3, YEL), (38, 5, YEL), (44, 4, RED), (4, 44, YEL), (37, 44, RED), (44, 43, YEL), (10, 45, RED)): p.daisy(x, y, c, INK)
    p.ell((36, 23, 42, 27), ORG); p.poly([(37, 25), (33, 22), (33, 28)], ORG); p.dot(40, 24, INK)   # a fish


def ice_bubbles(p):
    p.poly([(-4, 15), (9, 4), (20, 15)], LPURP); p.poly([(14, 15), (30, 2), (46, 15)], LPURP); p.poly([(36, 15), (46, 7), (52, 15)], LPURP); p.poly([(26, 5), (30, 2), (34, 5), (30, 8)], WHT); p.poly([(6, 7), (9, 4), (12, 7)], WHT)
    p.rect((0, 15, 47, 47), BLUE); p.rect((0, 15, 47, 16), WHT); p.ell((-10, 28, 30, 50), NAVY); p.ell((26, 22, 60, 40), NAVY)
    for pts in ([(0, 24), (14, 21), (22, 27), (36, 20), (47, 23)], [(22, 27), (26, 38), (22, 47)], [(36, 20), (42, 32), (38, 47)], [(14, 21), (8, 34), (0, 38)]): p.line(pts, SKY)   # cracks
    for x, y, n, r in ((10, 43, 4, 7), (31, 43, 5, 7), (17, 29, 3, 4), (3, 30, 1, 3), (44, 30, 3, 4), (28, 21, 1, 3), (11, 19, 1, 3), (44, 44, 2, 4)):   # flat bubbles frozen in stacks
        for k in range(n): w = r - k; p.rect((x - w + 1, y - k * 4, x + w - 1, y - k * 4 + 2), WHT); p.rect((x - w, y - k * 4 + 1, x + w, y - k * 4 + 1), WHT)


def above_the_clouds(p):
    p.rect((0, 0, 47, 7), PURP); p.rect((0, 16, 47, 30), GOLD); p.circle(33, 18, 7, YEL)
    p.poly([(-6, 34), (8, 12), (22, 34)], DPURP); p.poly([(14, 36), (26, 20), (40, 36)], DPURP); p.poly([(34, 34), (44, 17), (56, 34)], DPURP)
    p.poly([(4, 18), (8, 12), (12, 18), (9, 21), (7, 19)], WHT); p.poly([(23, 24), (26, 20), (29, 24), (26, 26)], WHT); p.poly([(41, 22), (44, 17), (47, 21), (44, 24)], WHT)
    for x, y, r in ((2, 34, 6), (12, 35, 6), (22, 37, 6), (33, 35, 6), (43, 34, 6)): p.circle(x, y, r, LPINK)   # the sea of clouds
    p.rect((0, 36, 47, 47), LPINK)
    for x, y, r in ((6, 42, 5), (17, 43, 6), (29, 42, 6), (41, 42, 6)): p.circle(x, y, r, WHT)
    p.rect((0, 44, 47, 47), WHT)
    for x0, x1, y in ((2, 9, 46), (20, 28, 46), (36, 43, 45)): p.rect((x0, y, x1, y), LPINK)
    for x, y in ((18, 9), (23, 12), (14, 13)): p.line([(x - 2, y - 1), (x, y), (x + 2, y - 1)], INK)


def desert_buttes(p):
    p.ell((3, 4, 18, 8), WHT); p.ell((28, 2, 44, 6), WHT); p.rect((0, 29, 47, 47), ORG)
    for x0, x1, t, b in ((2, 13, 12, 30), (20, 28, 15, 30), (33, 46, 10, 31)):
        p.poly([(x0 - 3, b + 3), (x0, b - 7), (x1, b - 7), (x1 + 3, b + 3)], RUST); p.rect((x0, t, x1, b - 6), RUST)
        for x in range(x0 + 2, x1, 3): p.rect((x, t + 2, x, b - 7), DRED)
        p.rect((x0, t, x1, t + 1), CORAL); p.rect((x0 - 1, b - 6, x1 + 1, b - 6), DRED); p.rect((x0 - 2, b - 2, x1 + 2, b - 2), DRED)
    p.poly([(0, 38), (16, 36), (30, 39), (47, 36), (47, 47), (0, 47)], GOLD)
    for x, y in ((5, 41), (15, 44), (26, 42), (35, 45), (43, 41), (10, 36), (38, 36)): p.ell((x - 2, y - 2, x + 2, y + 1), OLIVE); p.rect((x - 1, y + 2, x + 2, y + 2), RUST)


BACK = {'porcini': LGRN, 'chanterelles': GRN, 'morel': SKY, 'ink-caps': LPURP, 'bracket-fungus': LGRN, 'fairy-ring': SKY,
        'coral-fungus': DGRN, 'indigo-milk-cap': TAN, 'oak-leaf': SKY, 'rose-hips': SKY, 'rowan-berries': LBLUE, 'milkweed-pod': BLUE,
        'pussy-willow': LPURP, 'hazel-catkins': SKY, 'teasel': CORAL, 'larch-cones': BLUE, 'sprouting-acorn': SKY,
        'dragon-blood-tree': SKY, 'birch-grove': LBLUE, 'wisteria': LBLUE, 'hollow-tree': LGRN, 'oak-roots': SKY, 'windswept-tree': SKY,
        'four-seasons-tree': SKY, 'joshua-tree': CORAL, 'forest-path': DGRN, 'anthill': SKY, 'termite-mound': SKY, 'wasp-nest': SKY,
        'weaver-nest': SKY, 'rabbit-burrow': SKY, 'frogspawn': TEAL, 'shed-antler': GRN, 'monarch-chrysalis': LBLUE, 'firefly-meadow': NAVY,
        'glow-worm-cave': NAVY,
        'scallop-shell': TAN, 'queen-conch': SKY, 'cowries': TAN, 'sea-glass': TAN, 'driftwood': SKY, 'mermaids-purse': TEAL, 'whirlpool': BLUE,
        'glowing-bay': NAVY, 'amethyst-cluster': SKY, 'pyrite-cubes': BLUE, 'malachite': CREAM, 'agate-slice': LBLUE, 'gypsum-rose': SKY,
        'watermelon-tourmaline': NAVY, 'fire-opal': NAVY, 'fluorite': NAVY, 'amber-mosquito': LBLUE, 'gold-in-quartz': PURP, 'crystal-cave': RUST,
        'fjord': SKY, 'alpine-lake': LBLUE, 'savanna': ORG, 'lavender-rows': SKY, 'poppy-field': SKY, 'rice-terraces': CREAM, 'crater-lake': SKY,
        'lava-into-the-sea': DPURP, 'black-smoker': BLUE, 'frozen-waterfall': LBLUE, 'karst-towers': CREAM, 'rainbow-mountains': SKY,
        'balanced-rock': CORAL, 'prismatic-spring': TAN, 'misty-firs': LBLUE, 'stepping-stones': BLUE, 'ice-bubbles': LBLUE,
        'above-the-clouds': CORAL, 'desert-buttes': SKY}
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


if __name__ == '__main__': main(sys.argv[1] if len(sys.argv) > 1 else 'LevelSources/nature')

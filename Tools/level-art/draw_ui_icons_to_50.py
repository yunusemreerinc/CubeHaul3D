"""Draws the twenty-six pictures that bring the UI Icons theme to fifty levels (LevelSources/ui-icons), one pixel per cube.

The signs of a screen the first twenty-four left out, each as a small picture of what it does: search, settings, sound, the
map pin, print and save, zoom and crop, the eye, the dropper, the layers, the fingerprint. All of them are this project's own
drawings (no icon set, no outside artwork, no brand or logo); the theme places them by measured difficulty.

    python3 Tools/level-art/draw_ui_icons_to_50.py LevelSources/ui-icons

Needs Pillow.
"""
from fifty import *

P = 'ui-'
NAMES = {P + k: v for k, v in {
    'search': 'Search', 'settings': 'Settings', 'delete': 'Delete', 'volume-up': 'Volume Up', 'mute': 'Mute', 'airplane-mode': 'Airplane Mode', 'wifi': 'Wi-Fi Signal',
    'location': 'Location', 'home-screen': 'Home Screen', 'print-page': 'Print the Page', 'save': 'Save', 'zoom-in': 'Zoom In', 'crop': 'Crop', 'filter-list': 'Filter the List', 'link': 'Copy the Link',
    'bookmark-page': 'Bookmark This Page', 'show-password': 'Show Password', 'color-picker': 'Color Picker', 'equalizer': 'Equalizer', 'do-not-disturb': 'Do Not Disturb',
    'layers': 'Layers', 'torch': 'Torch On', 'brightness': 'Brightness', 'voice-input': 'Voice Input', 'fingerprint': 'Fingerprint Unlock', 'drag-and-drop': 'Drag and Drop'}.items()}


def dots(p, cs=(RED, GOLD, TEAL)):                                         # a window's three buttons
    for i, c in enumerate(cs): p.rect((2 + i * 4, 2, 4 + i * 4, 4), c)


def search(p):
    p.rect((0, 0, 47, 7), NAVY); dots(p); p.rrect((15, 2, 45, 5), 1, WHT); [p.rect((4, y, 43, y + 1), LPURP) for y in range(12, 46, 6)]; [p.rect((4, y + 2, 30, y + 2), LPURP) for y in range(12, 46, 6)]
    p.line([(30, 33), (43, 45)], INK, 8); p.line([(32, 35), (43, 45)], ORG, 4); p.circle(20, 24, 15, INK); p.circle(20, 24, 12, SKY); p.circle(20, 24, 10, LBLUE); p.rect((13, 23, 28, 24), ORG); p.rect((13, 28, 24, 29), ORG); p.line([(13, 20), (18, 15)], WHT, 2)


def settings(p):
    for a in range(0, 360, 45): p.line([(19, 22), at(19, 22, a, 20)], NAVY, 8)
    p.circle(19, 22, 15, NAVY); p.circle(19, 22, 12, BLUE); p.circle(19, 22, 6, NAVY); p.circle(19, 22, 4, YEL)
    for a in range(0, 360, 60): p.line([(38, 38), at(38, 38, a, 11)], DRED, 5)
    p.circle(38, 38, 8, DRED); p.circle(38, 38, 6, RED); p.circle(38, 38, 2, WHT); p.arc((8, 11, 30, 33), 190, 270, SKY, 2); p.sparks(((42, 7), (5, 43)), WHT)


def delete(p):
    p.rect((0, 36, 47, 47), PURP); p.poly([(10, 15), (37, 15), (34, 45), (13, 45)], INK); p.poly([(12, 17), (35, 17), (32, 43), (15, 43)], TEAL); [p.line([(x, 20), (x + (23 - x) // 6, 40)], DGRN, 2) for x in (17, 23, 30)]
    p.line([(8, 12), (38, 7)], INK, 5); p.line([(9, 12), (37, 7)], GRN, 2); p.rect((20, 4, 27, 7), INK); p.poly([(1, 22), (8, 20), (10, 28), (3, 30)], WHT); p.line([(3, 24), (8, 23)], ORG, 1); p.poly([(40, 24), (46, 22), (47, 31), (42, 32)], WHT); p.line([(41, 26), (45, 25)], BLUE, 1); p.circle(5, 7, 3, YEL); p.circle(43, 12, 2, YEL)


def volume_up(p):
    p.rrect((2, 2, 45, 45), 8, NAVY); p.rect((6, 18, 14, 29), WHT); p.poly([(13, 18), (24, 8), (24, 39), (13, 29)], WHT); p.rect((6, 27, 14, 29), LGREY); p.poly([(13, 27), (24, 36), (24, 39), (13, 29)], LGREY)
    for r, c in ((6, YEL), (12, ORG), (18, RED)): p.arc((24 - r, 23 - r, 24 + r, 23 + r), 310, 50, c, 3)


def mute(p):
    p.rrect((2, 2, 45, 45), 8, DRED); p.rect((8, 18, 16, 29), WHT); p.poly([(15, 18), (26, 8), (26, 39), (15, 29)], WHT); p.rect((8, 27, 16, 29), LGREY); p.poly([(15, 27), (26, 36), (26, 39), (15, 29)], LGREY)
    p.line([(31, 18), (41, 29)], YEL, 3); p.line([(41, 18), (31, 29)], YEL, 3); p.txt(33, 36, 'ZZ', PINK)


def airplane_mode(p):
    cloud(p, 9, 42, WHT); cloud(p, 39, 12, WHT); p.poly([(24, 1), (28, 8), (28, 18), (46, 30), (46, 34), (28, 28), (27, 38), (33, 43), (33, 46), (24, 43), (15, 46), (15, 43), (21, 38), (20, 28), (2, 34), (2, 30), (20, 18), (20, 8)], ORG)
    p.poly([(24, 1), (28, 8), (28, 18), (46, 30), (46, 34), (28, 28), (27, 38), (33, 43), (33, 46), (24, 43)], RED); p.rect((23, 6, 25, 9), INK); p.rect((23, 14, 24, 15), WHT); p.rect((23, 19, 24, 20), WHT); p.rect((23, 24, 24, 25), WHT)


def wifi(p):
    p.ell((-8, 36, 55, 62), GRN); p.poly([(8, 42), (8, 33), (14, 28), (20, 33), (20, 42)], RED); p.rect((10, 35, 18, 42), WHT); p.rect((13, 37, 15, 42), BRN); p.rect((31, 32, 40, 42), YEL); p.rect((33, 35, 38, 39), NAVY)
    for r, c in ((26, PURP), (18, BLUE), (10, TEAL)): p.chord((24 - r, 31 - r, 24 + r, 31 + r), 222, 318, c); p.poly([(24, 31), at(24, 31, 222, r), at(24, 31, 318, r)], c); p.chord((24 - r + 4, 31 - r + 4, 24 + r - 4, 31 + r - 4), 222, 318, CREAM); p.poly([(24, 31), at(24, 31, 220, r - 4), at(24, 31, 320, r - 4)], CREAM)
    p.circle(24, 29, 3, RED); p.rect((24, 32, 24, 42), INK)


def location(p):
    p.poly([(0, 27), (20, 18), (47, 30), (47, 47), (0, 47)], LGRN); p.line([(0, 40), (20, 30), (47, 42)], YEL, 4); p.line([(10, 22), (30, 47)], WHT, 3); p.poly([(30, 22), (47, 29), (47, 35), (34, 30)], BLUE)
    p.ell((14, 36, 33, 42), DGRN); p.poly([(10, 19), (37, 19), (24, 40)], INK); p.circle(24, 15, 14, INK); p.poly([(13, 21), (34, 21), (24, 37)], RED); p.circle(24, 15, 12, RED); p.circle(24, 15, 5, WHT); p.arc((15, 6, 33, 24), 180, 260, PINK, 2)


def home_screen(p):
    p.rrect((6, 1, 41, 46), 5, INK); p.rect((9, 4, 38, 40), SKY); p.rect((9, 28, 38, 40), LGRN); p.poly([(24, 8), (37, 21), (10, 21)], RED); p.rect((13, 20, 34, 34), WHT); p.rect((21, 25, 26, 34), BRN); p.rect((15, 23, 18, 26), YEL); p.rect((29, 23, 32, 26), YEL); p.rect((30, 9, 33, 15), RED)
    for i, c in enumerate((PURP, ORG, TEAL, BLUE)): p.rrect((10 + i * 7, 36, 15 + i * 7, 39), 1, c)
    p.circle(24, 43, 1, WHT); p.rect((0, 10, 3, 37), ORG); p.rect((44, 10, 47, 37), ORG)


def print_page(p):
    p.rect((0, 39, 47, 47), BRN); p.rect((12, 2, 35, 18), WHT); [p.rect((15, y, 32 - y % 5, y), SKY) for y in (5, 8, 11)]; p.rrect((3, 15, 44, 36), 3, INK); p.rrect((5, 17, 42, 34), 2, GREY); p.rect((5, 17, 42, 20), LGREY); p.circle(37, 23, 1, LGRN); p.circle(33, 23, 1, RED); p.rect((9, 27, 38, 30), INK)
    p.rect((11, 29, 36, 46), WHT); p.circle(18, 35, 3, YEL); p.poly([(11, 44), (20, 37), (26, 42), (30, 38), (36, 44)], GRN); p.rect((11, 44, 36, 46), WHT)


def save(p):
    p.poly([(4, 4), (37, 4), (44, 11), (44, 44), (4, 44)], INK); p.poly([(6, 6), (36, 6), (42, 12), (42, 42), (6, 42)], BLUE); p.rect((13, 6, 33, 17), LGREY); p.rect((26, 8, 30, 15), NAVY); p.rect((10, 23, 38, 42), WHT); p.rect((10, 23, 38, 26), RED); [p.rect((13, y, 35, y), SKY) for y in (30, 34, 38)]; p.rect((7, 7, 7, 40), SKY)


def zoom_in(p):
    p.rect((3, 3, 44, 44), WHT); p.rect((5, 5, 42, 42), LGRN); p.rect((5, 5, 42, 22), LBLUE); p.poly([(5, 30), (16, 15), (27, 30)], TEAL); p.line([(30, 31), (45, 46)], INK, 7); p.line([(33, 34), (45, 46)], RED, 3)
    p.circle(23, 23, 14, INK); p.circle(23, 23, 11, YEL); p.rect((17, 21, 29, 25), RED); p.rect((21, 17, 25, 29), RED); p.circle(37, 10, 3, ORG); p.arc((14, 14, 32, 32), 190, 250, WHT, 2)


def crop(p):
    p.rect((10, 10, 37, 37), SKY); p.circle(30, 16, 4, YEL); p.poly([(10, 37), (20, 22), (30, 37)], GRN); p.poly([(22, 37), (30, 27), (37, 35), (37, 37)], DGRN)
    for box in ((7, 1, 11, 40), (7, 36, 46, 40), (36, 7, 40, 46), (1, 7, 40, 11)): p.rect(box, INK)
    for box in ((8, 2, 10, 39), (8, 37, 45, 39), (37, 8, 39, 45), (2, 8, 39, 10)): p.rect(box, WHT)
    p.rect((42, 2, 45, 5), RED); p.rect((2, 42, 5, 45), RED); [p.line([(x, 47), (x + 6, 41)], LPURP, 1) for x in (12, 20, 28)]; [p.line([(41, x), (47, x - 6)], LPURP, 1) for x in (18, 26, 34)]


def filter_list(p):
    for i, (x, y, c) in enumerate(((8, 3, RED), (16, 2, YEL), (24, 4, BLUE), (32, 2, RED), (39, 4, GRN), (12, 8, GRN), (21, 9, RED), (30, 8, YEL), (37, 10, BLUE))): p.circle(x, y, 2, c)
    p.poly([(4, 12), (43, 12), (28, 28), (28, 42), (19, 46), (19, 28)], INK); p.poly([(8, 14), (39, 14), (26, 27), (26, 40), (21, 43), (21, 27)], ORG); p.poly([(8, 14), (39, 14), (36, 17), (11, 17)], GOLD)
    p.circle(35, 39, 3, RED); p.circle(42, 43, 3, RED); p.circle(34, 46, 2, RED); p.rect((3, 31, 14, 33), WHT); p.rect((3, 37, 14, 39), WHT); p.rect((3, 43, 10, 45), WHT)


def link(p):
    for (x, y), c, d in (((15, 32), TEAL, LBLUE), ((32, 15), ORG, YEL)):
        q = [(x - 7, y + 7), (x + 7, y - 7)]; p.tube(q, INK, 21); p.tube(q, c, 17); p.line([(x - 12, y + 5), (x + 4, y - 11)], d, 2); p.tube(q, INK, 9); p.tube(q, PURP, 5)
    p.tube([(18, 29), (29, 18)], INK, 9); p.tube([(18, 29), (29, 18)], WHT, 5); p.sparks(((8, 8), (40, 40), (4, 16), (44, 31)), YEL, WHT)


def bookmark_page(p):
    p.rect((0, 0, 47, 7), TEAL); dots(p, (RED, YEL, WHT)); p.rrect((15, 2, 38, 5), 1, WHT); p.rect((3, 11, 44, 47), WHT); p.rect((6, 14, 22, 27), SKY); p.circle(11, 18, 2, YEL); p.poly([(6, 27), (15, 19), (22, 27)], GRN); [p.rect((6, y, 24 - y % 7, y + 1), LGREY) for y in (31, 35, 39, 43)]
    p.poly([(26, 7), (42, 7), (42, 42), (34, 34), (26, 42)], DRED); p.poly([(28, 7), (40, 7), (40, 37), (34, 31), (28, 37)], RED); p.star(32, 14, YEL); p.rect((41, 2, 45, 5), ORG)


def show_password(p):
    p.ell((3, 5, 44, 31), INK); p.poly([(1, 18), (10, 9), (37, 9), (46, 18), (37, 27), (10, 27)], INK); p.ell((7, 8, 40, 28), WHT); p.circle(24, 18, 9, TEAL); p.circle(24, 18, 5, INK); p.rect((25, 14, 27, 16), WHT); [p.line([(x, 7), (x + (x - 24) // 5, 2)], INK, 2) for x in (12, 24, 36)]
    p.rrect((2, 34, 45, 45), 2, NAVY); p.txt(6, 37, '1234', YEL); [p.circle(x, 39, 1, WHT) for x in (26, 31, 36, 41)]


def color_picker(p):
    C = (RED, ORG, YEL, LGRN, TEAL, SKY, BLUE, PURP)
    for i in range(8): p.poly([(20, 27), at(20, 27, i * 45 - 90, 27), at(20, 27, i * 45 - 67, 27), at(20, 27, i * 45 - 44, 27)], C[i])
    im = p.im.load(); g = im[47, 0]
    for y in range(48):
        for x in range(48):
            if math.hypot(x - 20, y - 27) > 19.5: im[x, y] = g
    p.circle(20, 27, 7, WHT); p.line([(45, 2), (28, 19)], INK, 9); p.line([(44, 3), (37, 10)], RED, 5); p.line([(33, 7), (40, 14)], INK, 4); p.line([(34, 13), (26, 21)], WHT, 3); drop(p, 23, 28, 2, INK)


def equalizer(p):
    p.rrect((2, 2, 45, 45), 4, INK)
    for i, (h, k) in enumerate(((3, 5), (5, 2), (7, 4), (4, 6), (6, 1))):
        x = 5 + i * 8
        for j in range(h): p.rect((x, 31 - j * 4, x + 5, 33 - j * 4), GRN if j < 3 else (YEL if j < 5 else RED))
        p.rect((x + 2, 36, x + 3, 43), GREY); p.rect((x, 36 + k, x + 5, 37 + k), WHT)


def do_not_disturb(p):
    p.circle(38, 9, 7, YEL); p.circle(35, 7, 6, NAVY); p.sparks(((6, 7), (16, 4), (44, 26), (4, 24)), WHT); p.circle(22, 28, 18, WHT); p.circle(22, 28, 16, RED); p.rrect((11, 24, 33, 32), 2, WHT); p.txt(33, 20, 'Z', LBLUE); p.txt(38, 15, 'Z', LBLUE)
    p.rect((0, 44, 47, 47), PURP); p.arc((8, 14, 36, 42), 190, 250, PINK, 2)


def layers(p):
    for y, c, d in ((32, DRED, RED), (24, DGOLD, YEL), (16, DGRN, TEAL)):
        p.poly([(24, y - 12), (46, y), (24, y + 13), (2, y)], INK); p.poly([(24, y - 9), (42, y), (24, y + 10), (6, y)], c); p.poly([(24, y - 10), (42, y - 1), (24, y + 7), (6, y - 1)], d)
    p.circle(24, 14, 4, WHT); p.poly([(20, 13), (28, 13), (24, 8)], WHT)


def torch(p):
    p.poly([(14, 19), (33, 19), (47, 0), (0, 0)], YEL); p.poly([(19, 19), (28, 19), (34, 0), (13, 0)], WHT); p.rrect((10, 17, 37, 25), 1, INK); p.rect((12, 19, 35, 22), RED); p.poly([(13, 25), (34, 25), (30, 31), (17, 31)], INK); p.poly([(15, 26), (32, 26), (29, 30), (18, 30)], ORG); p.rect((16, 30, 31, 47), INK); p.rect((18, 31, 29, 47), ORG); p.rrect((21, 34, 26, 40), 1, INK); p.rect((22, 35, 25, 37), LGRN); p.rect((18, 43, 29, 44), RED)
    p.sparks(((5, 28), (42, 30), (8, 40), (40, 42)), LBLUE)


def brightness(p):
    for i in range(8): p.line([at(24, 19, i * 45, 13), at(24, 19, i * 45, 17)], ORG, 4)
    p.circle(24, 19, 10, INK); p.circle(24, 19, 8, YEL); p.chord((16, 11, 32, 27), 90, 270, GOLD); p.rrect((3, 39, 44, 45), 3, INK); p.rrect((5, 41, 30, 43), 1, GOLD); p.rect((30, 41, 42, 43), WHT); p.circle(30, 42, 4, RED); p.circle(30, 42, 1, WHT)


def voice_input(p):
    p.rect((0, 0, 47, 7), NAVY); dots(p); p.rrect((15, 3, 32, 28), 8, INK); p.rrect((17, 5, 30, 26), 6, RED); [p.rect((17, y, 30, y), DRED) for y in (10, 14, 18)]; p.rect((19, 7, 20, 22), PINK); p.arc((10, 11, 37, 36), 0, 180, INK, 3); p.rect((22, 35, 25, 41), INK); p.rect((15, 41, 32, 43), INK)
    for s in (-1, 1):
        for k, h in ((17, 5), (20, 9), (23, 4)): p.rect((round(23.5 + s * k) - (s < 0), 22 - h, round(23.5 + s * k) + (s > 0), 22 + h), (BLUE, PURP, TEAL)[(k - 17) // 3])


def fingerprint(p):
    for x, y, dx, dy in ((1, 1, 1, 1), (46, 1, -1, 1), (1, 46, 1, -1), (46, 46, -1, -1)): p.rect((min(x, x + dx * 9), min(y, y + dy * 2), max(x, x + dx * 9), max(y, y + dy * 2)), LGRN); p.rect((min(x, x + dx * 2), min(y, y + dy * 9), max(x, x + dx * 2), max(y, y + dy * 9)), LGRN)
    for i, (w, h) in enumerate(((16, 19), (12, 15), (8, 11), (4, 7))): c = (TEAL, SKY, TEAL, SKY)[i]; p.ell((23 - w, 23 - h, 24 + w, 23 + h + 1), c); p.ell((25 - w, 25 - h, 22 + w, 21 + h + 1), NAVY)
    p.rect((23, 20, 24, 29), SKY); p.line([(7, 30), (40, 30)], NAVY, 1); p.rect((5, 23, 42, 24), YEL); p.poly([(8, 42), (23, 35), (40, 42), (40, 47), (8, 47)], NAVY); p.rect((18, 43, 29, 44), LGRN)


def drag_and_drop(p):
    for k in range(6): p.rect((4 + k * 7, 20, 7 + k * 7, 21), WHT); p.rect((4 + k * 7, 43, 7 + k * 7, 44), WHT)
    for k in range(4): p.rect((3, 20 + k * 7, 4, 23 + k * 7), WHT); p.rect((43, 20 + k * 7, 44, 23 + k * 7), WHT)
    p.poly([(9, 30), (18, 30), (21, 33), (36, 33), (36, 41), (9, 41)], GOLD); p.rect((15, 3, 32, 25), INK); p.rect((17, 5, 30, 23), WHT); p.circle(22, 9, 2, ORG); p.poly([(17, 21), (23, 13), (30, 21)], GRN); p.rect((17, 21, 30, 23), LGRN)
    p.poly([(29, 17), (29, 33), (33, 30), (36, 36), (39, 34), (36, 29), (41, 28)], INK); p.poly([(31, 21), (31, 28), (37, 27)], WHT); p.rect((3, 5, 9, 6), YEL); p.rect((2, 11, 9, 12), YEL); p.rect((4, 16, 9, 17), YEL)


BACK = {'search': CREAM, 'settings': CREAM, 'delete': LPURP, 'volume-up': SKY, 'mute': CORAL, 'airplane-mode': SKY, 'wifi': CREAM, 'location': LBLUE, 'home-screen': YEL, 'print-page': TEAL,
        'save': GOLD, 'zoom-in': PURP, 'crop': PURP, 'filter-list': SKY, 'link': PURP, 'bookmark-page': LPURP, 'show-password': LPURP, 'color-picker': NAVY, 'equalizer': TEAL,
        'do-not-disturb': NAVY, 'layers': SKY, 'torch': NAVY, 'brightness': SKY, 'voice-input': CREAM, 'fingerprint': NAVY, 'drag-and-drop': PURP}

if __name__ == '__main__': run(NAMES, BACK, globals(), 'ui-icons', P)

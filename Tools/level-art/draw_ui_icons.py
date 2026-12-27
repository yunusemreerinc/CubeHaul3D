"""Draws the UI Icons theme's levels (LevelSources/ui-icons), one pixel per cube.

Twenty-four signs of a screen, each on a 48 x 48 board: Bluetooth, a battery that charges, a loading ring, a cursor, a QR
code, download and upload, the hamburger menu, copy and paste, undo and redo, share, a toggle switch, the power button and
the like.

All of them are this project's own drawings, made from simple shapes only (no outside artwork, no program's or maker's
own icon). The QR code is a pattern that says nothing: it cannot be read. The levels are played by measured difficulty,
not in this order.

Colours too close together merge into one when a picture is made into a level, so the script stops if any two colours
of a picture are nearer than MIN_DISTANCE (RGB). The drawing tools are the Mother's Day and Street themes'.

    python3 Tools/level-art/draw_ui_icons.py LevelSources/ui-icons

Needs Pillow.
"""
import math, os, sys

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from draw_mothers_day import Pic, CREAM, CORAL, close_pairs
from draw_birthday import (RED, DRED, PINK, GOLD, YEL, GRN, DGRN, LGRN, BRN, DBRN, TAN, SKY, BLUE, NAVY, LBLUE, PURP, DPURP, LPURP,
                           TEAL, GREY, DGREY, LGREY, INK, WHT, ORG)
from draw_street import FONT, text

NAMES = {'bluetooth': 'Bluetooth', 'charging-icon': 'Charging', 'loading-spinner': 'Loading Spinner', 'cursor': 'Cursor', 'qr-code': 'QR Code',
         'download': 'Download', 'upload': 'Upload', 'hamburger-menu': 'Hamburger Menu', 'copy': 'Copy', 'paste': 'Paste', 'undo': 'Undo',
         'redo': 'Redo', 'share': 'Share', 'screen-record': 'Screen Record', 'face-id': 'Face Recognition', 'dark-mode': 'Dark Mode',
         'screen-rotation': 'Screen Rotation', 'nfc': 'NFC', 'hotspot': 'Hotspot', 'fullscreen': 'Fullscreen', 'cloud-sync': 'Cloud Sync',
         'screenshot': 'Screenshot', 'toggle-switch': 'Toggle Switch', 'power-button': 'Power Button'}
ORDER = list(NAMES)
FONT.update({'C': ('###', '#..', '#..', '#..', '###'), 'F': ('###', '#..', '##.', '#..', '#..'), '0': ('###', '#.#', '#.#', '#.#', '###'),
             '2': ('###', '..#', '###', '#..', '###'), '4': ('#.#', '#.#', '###', '..#', '..#'), ':': ('.', '#', '.', '#', '.')})


def ring(p, x, y, r0, r1, a0, a1, c):                                      # a part of a ring; degrees go clockwise from the right
    for j in range(48):
        for i in range(48):
            r, a = math.hypot(i - x, j - y), math.degrees(math.atan2(j - y, i - x)) % 360
            if r0 <= r <= r1 and (a - a0) % 360 <= (a1 - a0): p.dot(i, j, c)


def window(p, x0, y0, x1, y1, bar, body):                                  # a program's window with its three buttons
    p.rrect((x0, y0, x1, y1), 2, body); p.rrect((x0, y0, x1, y0 + 6), 2, bar); p.rect((x0, y0 + 4, x1, y0 + 6), bar)
    for i, c in enumerate((RED, YEL, GRN)): p.rect((x0 + 3 + i * 4, y0 + 2, x0 + 4 + i * 4, y0 + 3), c)


def cloud(p, x, y, c):                                                     # its foot from x to x + 35 at y
    p.rrect((x, y - 12, x + 35, y), 6, c); p.circle(x + 12, y - 13, 8, c); p.circle(x + 23, y - 11, 7, c)


def smiley(p, x, y, r, c, ink=INK):
    p.circle(x, y, r, c); p.dot(x - 2, y - 1, ink); p.dot(x + 2, y - 1, ink); p.rect((x - 1, y + 3, x + 1, y + 3), ink); p.dot(x - 2, y + 2, ink); p.dot(x + 2, y + 2, ink)


def bluetooth(p):
    p.rect((0, 0, 47, 7), NAVY); p.rect((0, 40, 47, 47), NAVY)
    ring(p, 23.5, 23.5, 21, 23, 325, 395, YEL); ring(p, 23.5, 23.5, 21, 23, 145, 215, YEL); ring(p, 23.5, 23.5, 17, 19, 325, 395, ORG); ring(p, 23.5, 23.5, 17, 19, 145, 215, ORG)
    p.rrect((11, 3, 36, 44), 12, BLUE)
    p.rect((23, 8, 25, 39), WHT); p.line([(24, 8), (31, 15), (17, 30)], WHT, 3); p.line([(24, 39), (31, 32), (17, 17)], WHT, 3)
    p.rrect((1, 1, 9, 5), 1, GRN); p.rrect((38, 42, 46, 46), 1, RED); p.rrect((38, 1, 46, 5), 1, TEAL); p.rrect((1, 42, 9, 46), 1, PINK)


def charging_icon(p):
    p.rect((0, 35, 47, 47), PURP)
    p.rrect((2, 7, 41, 31), 4, INK); p.rrect((4, 9, 39, 29), 3, WHT); p.rect((42, 14, 45, 24), INK)
    for x, c in ((6, RED), (13, ORG), (20, YEL), (27, GRN)): p.rect((x, 11, x + 5, 27), c)
    p.rect((34, 11, 37, 27), LGREY)
    p.poly([(26, 3), (12, 21), (21, 21), (17, 36), (33, 16), (24, 16), (28, 3)], INK); p.poly([(25, 6), (15, 19), (23, 19), (20, 30), (30, 18), (22, 18)], YEL)
    p.line([(0, 42), (20, 42)], TEAL, 3); p.rrect((20, 38, 31, 46), 2, TEAL); p.rect((32, 39, 36, 40), LGREY); p.rect((32, 44, 36, 45), LGREY)   # the plug
    p.rect((41, 38, 47, 46), DPURP); p.rect((43, 40, 47, 41), INK); p.rect((43, 43, 47, 44), INK)


def loading_spinner(p):
    window(p, 0, 0, 47, 47, DGREY, WHT)
    for i, c in enumerate((BLUE, SKY, TEAL, GRN, YEL, ORG, RED, PURP)):
        a = math.radians(i * 45 - 90); p.circle(round(23.5 + 12 * math.cos(a)), round(23 + 12 * math.sin(a)), 4 if i % 2 == 0 else 3, c)
    p.circle(24, 23, 3, LGREY)
    p.rrect((5, 41, 42, 44), 1, LGREY); p.rect((6, 42, 29, 43), BLUE)


def cursor(p):
    window(p, 0, 0, 47, 47, PURP, SKY); p.rect((0, 40, 47, 47), LPURP)
    p.rrect((27, 10, 44, 22), 2, WHT); p.rect((30, 13, 41, 14), GREY); p.rect((30, 17, 37, 18), GREY)
    p.rrect((27, 26, 44, 34), 3, ORG); p.rect((31, 29, 40, 31), WHT)       # a button to press
    for x, y in ((2, 11), (4, 9)): p.rect((x, y, x + 1, y + 1), YEL)
    big = [(7, 9), (7, 38), (14, 32), (19, 43), (24, 40), (19, 30), (28, 29)]
    p.poly(big, INK); p.line(big + big[:1], INK, 2); p.poly([(9, 14), (9, 33), (14, 28), (20, 40), (21, 39), (16, 28), (23, 27)], WHT); p.rect((9, 14, 10, 32), YEL)


def qr_code(p):
    p.rect((3, 3, 44, 44), WHT)
    for j, row in enumerate(('......#.##......', '.......##.#.....', '......##........', '......#..##.....', '......###.#.....', '.......#.#......', '##.##..##.##.#.#',
                             '.###.#..###..##.', '#..##.##..#.##..', '##..#.#.##..#.##', '......##.#.##..#', '.......#.###.##.', '......#..#.##.#.', '......###....#.#')):
        for i, ch in enumerate(row[:14]):
            if ch == '#': p.rect((3 + i * 3, 3 + j * 3, 5 + i * 3, 5 + j * 3), INK)
    for x, y, c in ((3, 3, BLUE), (30, 3, RED), (3, 30, GRN)): p.rect((x, y, x + 14, y + 14), c); p.rect((x + 3, y + 3, x + 11, y + 11), WHT); p.rect((x + 5, y + 5, x + 9, y + 9), c)
    for x, y, dx, dy in ((0, 0, 1, 1), (47, 0, -1, 1), (0, 47, 1, -1), (47, 47, -1, -1)): p.rect((min(x, x + 9 * dx), min(y, y + dy), max(x, x + 9 * dx), max(y, y + dy)), YEL); p.rect((min(x, x + dx), min(y, y + 9 * dy), max(x, x + dx), max(y, y + 9 * dy)), YEL)
    p.rect((0, 23, 47, 24), ORG)                                          # the reader's ray


def download(p):
    p.rect((0, 36, 47, 47), NAVY); p.circle(23, 21, 21, SKY); p.circle(23, 21, 18, WHT)
    p.rect((18, 3, 29, 20), GRN); p.poly([(10, 19), (37, 19), (24, 34), (23, 34)], GRN); p.rect((18, 3, 20, 20), LGRN); p.line([(12, 20), (23, 32)], LGRN, 2)
    p.poly([(3, 29), (9, 29), (9, 37), (38, 37), (38, 29), (44, 29), (44, 44), (3, 44)], ORG); p.rect((3, 41, 44, 44), BRN); p.rect((36, 39, 41, 40), YEL); p.rect((3, 29, 9, 30), YEL); p.rect((38, 29, 44, 30), YEL)


def upload(p):
    for x, y in ((4, 8), (39, 5), (42, 19), (2, 22)): p.big(x, y, ('.#.', '###', '.#.'), WHT, 1)
    p.poly([(3, 24), (18, 24), (21, 28), (44, 28), (44, 45), (3, 45)], GOLD)   # a folder
    p.rect((9, 22, 38, 38), WHT); p.rect((9, 22, 38, 23), LGREY)
    p.poly([(23, 1), (24, 1), (38, 16), (9, 16)], RED); p.rect((17, 16, 30, 33), RED); p.rect((17, 16, 19, 33), PINK); p.line([(12, 15), (23, 4)], PINK, 2)
    p.poly([(0, 32), (47, 32), (43, 47), (4, 47)], YEL); p.rect((9, 38, 24, 40), ORG); p.rect((9, 43, 18, 44), ORG); p.circle(37, 40, 4, GRN); p.line([(35, 40), (37, 42), (40, 38)], WHT)


def hamburger_menu(p):
    p.rrect((1, 1, 46, 46), 5, TEAL); p.rrect((3, 3, 44, 44), 4, CREAM)
    p.rrect((7, 7, 40, 19), 6, ORG); p.rect((7, 15, 40, 19), ORG)          # the first line, a bun
    for x, y in ((14, 11), (21, 9), (28, 11), (34, 13), (20, 14)): p.rect((x, y, x + 1, y), WHT)
    p.rrect((7, 22, 40, 29), 2, BRN); p.rect((5, 21, 42, 22), GRN)         # the second, what is in it
    for x in range(6, 42, 6): p.rect((x, 23, x + 2, 23), GRN)
    p.rect((12, 26, 35, 27), DBRN); p.poly([(26, 24), (38, 24), (32, 28)], YEL); p.rect((7, 30, 40, 31), RED)
    p.rrect((7, 34, 40, 41), 3, ORG); p.rect((7, 34, 40, 36), ORG); p.rect((9, 39, 38, 40), GOLD)   # and the third


def sheet(p, x, y, w, h, c, lines, fold):
    p.rect((x, y, x + w, y + h), c); p.poly([(x + w - 7, y), (x + w, y), (x + w, y + 7)], fold)
    for i in range(3): p.rect((x + 4, y + 11 + i * 5, x + w - 4 - (i == 2) * 7, y + 12 + i * 5), lines)


def copy(p):
    p.rect((0, 40, 47, 47), DPURP); p.rrect((4, 2, 31, 34), 2, INK); sheet(p, 6, 4, 23, 28, SKY, BLUE, WHT)
    p.rrect((15, 12, 43, 45), 2, INK); sheet(p, 17, 14, 24, 29, WHT, ORG, YEL); p.rect((21, 18, 28, 21), RED)
    p.circle(9, 40, 7, GRN); p.rect((8, 36, 10, 44), WHT); p.rect((5, 39, 13, 41), WHT)


def paste(p):
    p.rect((0, 0, 47, 12), CORAL)
    p.rrect((5, 5, 42, 46), 3, BRN); p.rect((9, 10, 38, 43), TAN); p.rrect((14, 2, 33, 10), 2, GREY); p.rrect((20, 0, 27, 5), 2, LGREY); p.rect((16, 8, 31, 8), DGREY)
    p.rect((12, 14, 35, 40), WHT)
    for y, c in ((17, BLUE), (22, RED), (27, GRN)): p.rect((15, y, 18, y + 2), c); p.rect((21, y, 32, y + 1), GREY)
    p.rrect((24, 30, 45, 46), 3, PURP); p.rect((33, 32, 36, 39), WHT); p.poly([(28, 38), (41, 38), (35, 44), (34, 44)], WHT)


def turn(p, c, edge, flip):                                                # an arrow that turns back (or, flipped, on)
    q = Pic(WHT); m = (lambda x: 47 - x) if flip else (lambda x: x)
    ring(p, m(25), 26, 9, 18, *((270, 450) if not flip else (90, 270)), edge); p.rect((min(m(14), m(25)), 8, max(m(14), m(25)), 17), edge); p.poly([(m(1), 12), (m(16), 0), (m(16), 25)], edge)
    p.rect((min(m(8), m(25)), 35, max(m(8), m(25)), 44), edge)
    ring(p, m(25), 26, 11, 16, *((270, 450) if not flip else (90, 270)), c); p.rect((min(m(14), m(25)), 10, max(m(14), m(25)), 15), c); p.poly([(m(4), 12), (m(14), 4), (m(14), 21)], c)
    p.rect((min(m(10), m(25)), 37, max(m(10), m(25)), 42), c)


def undo(p):
    p.rect((0, 24, 47, 47), LPURP); turn(p, ORG, INK, False); p.rect((14, 10, 25, 11), YEL); p.rect((10, 37, 25, 38), YEL)
    p.rrect((8, 24, 20, 31), 1, WHT); p.rect((10, 26, 18, 26), RED); p.rect((10, 28, 15, 29), RED)
    for x, y, c in ((43, 3, BLUE), (39, 42, GRN), (44, 42, BLUE), (38, 3, GRN)): p.rect((x, y, x + 2, y + 2), c)


def redo(p):
    p.poly([(0, 0), (47, 0), (0, 47)], LBLUE); turn(p, GRN, WHT, True); p.rect((22, 14, 33, 15), DGRN); p.rect((22, 41, 37, 42), DGRN)
    p.circle(33, 28, 4, YEL); p.circle(33, 28, 2, ORG)
    for x, y, c in ((2, 2, RED), (6, 2, PURP), (2, 6, PURP), (43, 43, RED), (39, 43, NAVY), (43, 39, NAVY)): p.rect((x, y, x + 2, y + 2), c)


def share(p):
    for r, c in ((23, LPURP), (17, CREAM)): p.circle(23, 23, r, c)
    for b in ((38, 8), (38, 39)): p.line([(9, 23), b], NAVY, 5)
    p.circle(9, 23, 12, NAVY); p.circle(38, 8, 11, NAVY); p.circle(38, 39, 11, NAVY)
    smiley(p, 9, 23, 10, YEL, NAVY); smiley(p, 38, 8, 9, PINK, NAVY); smiley(p, 38, 39, 9, SKY, NAVY)
    for x, y, c in ((0, 0, GRN), (0, 44, RED), (19, 44, ORG), (18, 0, ORG)): p.rect((x, y, x + 3, y + 3), c)


def screen_record(p):
    p.rect((0, 38, 47, 47), BRN); p.rrect((1, 3, 46, 36), 3, INK); p.rect((3, 5, 44, 34), SKY)
    p.circle(37, 11, 3, YEL); p.poly([(3, 34), (3, 26), (13, 17), (24, 29), (31, 23), (44, 33), (44, 34)], GRN); p.poly([(9, 21), (13, 17), (17, 21), (13, 23)], WHT)
    p.circle(23, 21, 11, WHT); p.circle(23, 21, 9, RED); p.circle(23, 21, 4, DRED); p.rect((18, 15, 20, 16), PINK)
    p.rect((20, 37, 27, 41), DGREY); p.rect((13, 41, 34, 43), DGREY)
    p.rrect((3, 38, 12, 46), 1, INK); text(p, 4, 40, 'ON', GRN); p.rrect((36, 38, 46, 46), 1, INK); p.circle(41, 42, 2, RED)


def face_id(p):
    p.rrect((4, 4, 43, 43), 8, DPURP)
    for x, y, dx, dy in ((1, 1, 1, 1), (46, 1, -1, 1), (1, 46, 1, -1), (46, 46, -1, -1)):
        p.rect((min(x, x + 12 * dx), min(y, y + 2 * dy), max(x, x + 12 * dx), max(y, y + 2 * dy)), GRN); p.rect((min(x, x + 2 * dx), min(y, y + 12 * dy), max(x, x + 2 * dx), max(y, y + 12 * dy)), GRN)
    p.ell((11, 8, 36, 40), TAN); p.chord((10, 6, 37, 30), 180, 360, DBRN); p.rect((10, 17, 12, 24), DBRN); p.rect((35, 17, 37, 24), DBRN)
    p.rect((16, 20, 18, 23), INK); p.rect((29, 20, 31, 23), INK); p.rect((23, 22, 24, 28), BRN); p.rect((22, 28, 24, 28), BRN); p.line([(17, 31), (20, 34), (27, 34), (30, 31)], RED, 2)
    p.rect((0, 26, 47, 26), YEL)
    for x, y in ((14, 14), (23, 14), (33, 14), (13, 29), (34, 29), (23, 38)): p.rect((x, y, x + 1, y + 1), SKY)


def dark_mode(p):
    p.rect((0, 0, 23, 47), SKY); p.rect((24, 0, 47, 47), NAVY)
    for a in range(120, 241, 30):
        c, s = math.cos(math.radians(a)), math.sin(math.radians(a)); p.line([(round(23 + 16 * c), round(23 + 16 * s)), (round(23 + 21 * c), round(23 + 21 * s))], ORG, 3)
    p.circle(23, 23, 13, YEL); p.rect((24, 0, 47, 47), NAVY); ring(p, 23.5, 23, 0, 13.4, 270, 450, LGREY)
    for x, y, r in ((29, 17, 2), (31, 27, 3), (26, 32, 1)): p.circle(x, y, r, GREY)
    for x, y in ((40, 6), (30, 4), (43, 20), (41, 38), (31, 40)): p.big(x - 1, y - 1, ('.#.', '###', '.#.'), WHT, 1)
    p.poly([(0, 47), (0, 40), (10, 37), (23, 42), (23, 47)], GRN); p.poly([(24, 47), (24, 42), (36, 45), (47, 41), (47, 47)], PURP)


def screen_rotation(p):
    p.circle(23, 23, 22, CREAM)
    ring(p, 23.5, 23.5, 18, 21, 275, 350, BLUE); p.poly([(37, 20), (47, 20), (43, 28), (42, 28)], BLUE)
    ring(p, 23.5, 23.5, 18, 21, 95, 170, RED); p.poly([(0, 27), (10, 27), (5, 19), (4, 19)], RED)
    p.poly([(17, 6), (41, 30), (30, 41), (6, 17)], INK)
    p.poly([(17, 9), (38, 30), (30, 38), (9, 17)], SKY); p.poly([(9, 17), (17, 9), (20, 12), (12, 20)], TEAL); p.poly([(27, 35), (35, 27), (38, 30), (30, 38)], TEAL)
    p.circle(24, 23, 5, YEL); p.line([(22, 23), (24, 25), (27, 21)], ORG, 2); p.rect((33, 32, 34, 33), WHT)


def nfc(p):
    p.rrect((-4, 26, 30, 50), 4, DGREY); p.rrect((1, 30, 25, 50), 2, TEAL); text(p, 7, 36, 'NFC', WHT); p.rect((5, 43, 21, 44), LGRN)   # the reader
    for r, c in ((8, RED), (13, ORG), (18, YEL)): ring(p, 13, 27, r, r + 2, 200, 340, c)
    p.rrect((29, 2, 45, 35), 2, INK)
    p.rect((31, 5, 43, 31), BLUE); p.rrect((33, 8, 41, 14), 1, YEL); p.rect((33, 10, 41, 11), INK); p.circle(37, 22, 5, GRN); p.line([(35, 22), (37, 24), (40, 20)], WHT, 2); p.rect((35, 33, 39, 33), WHT)
    p.poly([(47, 20), (44, 20), (41, 26), (41, 36), (47, 40)], TAN); p.rect((36, 36, 47, 47), PURP); p.rect((27, 14, 28, 17), TAN); p.rect((27, 20, 28, 23), TAN); p.rect((27, 26, 28, 29), TAN)


def hotspot(p):
    p.rect((0, 34, 47, 47), DGRN)
    for r, c in ((22, SKY), (16, BLUE), (10, ORG)): ring(p, 23.5, 22, r - 3, r, 135, 405, c)
    p.circle(23, 22, 4, RED); p.circle(23, 22, 1, WHT); p.poly([(23, 26), (24, 26), (30, 42), (17, 42)], INK); p.rect((21, 34, 26, 35), LGREY)
    p.rrect((1, 36, 10, 47), 1, INK); p.rect((3, 38, 8, 44), YEL); p.rrect((34, 36, 46, 43), 1, INK); p.rect((36, 38, 44, 41), YEL); p.rect((32, 44, 47, 45), LGREY)


def fullscreen(p):
    p.rect((12, 14, 35, 33), SKY); p.circle(29, 19, 3, YEL); p.poly([(12, 33), (12, 28), (19, 21), (25, 28), (29, 25), (35, 31), (35, 33)], GRN)
    for x, y, dx, dy, c in ((0, 0, 1, 1, RED), (47, 0, -1, 1, ORG), (0, 47, 1, -1, PURP), (47, 47, -1, -1, TEAL)):
        p.poly([(x, y), (x + 15 * dx, y), (x, y + 15 * dy)], c); p.line([(x + 4 * dx, y + 4 * dy), (x + 14 * dx, y + 14 * dy)], c, 5)
    p.rect((21, 0, 26, 3), WHT); p.rect((21, 44, 26, 47), WHT); p.rect((0, 21, 3, 26), WHT); p.rect((44, 21, 47, 26), WHT)


def cloud_sync(p):
    p.circle(39, 8, 7, YEL); cloud(p, 6, 41, BLUE); cloud(p, 6, 38, WHT); p.rect((0, 43, 47, 47), GRN)
    ring(p, 23.5, 27, 6, 9, 190, 320, ORG); p.poly([(27, 24), (36, 24), (32, 30), (31, 30)], ORG)
    ring(p, 23.5, 27, 6, 9, 10, 140, TEAL); p.poly([(11, 30), (20, 30), (15, 24), (16, 24)], TEAL)
    for x, c in ((3, RED), (13, PURP), (33, RED), (43, PURP)): p.rect((x, 44, x + 2, 46), c)
    p.line([(3, 7), (5, 9), (8, 7)], INK); p.line([(12, 4), (14, 6), (17, 4)], INK)


def screenshot(p):
    p.rrect((5, 5, 42, 42), 2, WHT); p.rect((8, 8, 39, 39), LBLUE); p.circle(16, 15, 4, ORG)
    p.poly([(8, 39), (8, 33), (19, 22), (27, 31), (32, 26), (39, 33), (39, 39)], TEAL); p.poly([(15, 26), (19, 22), (23, 26), (19, 28)], WHT); p.rect((8, 36, 39, 39), GRN)
    for x in range(0, 48, 6): p.rect((x, 2, x + 3, 3), RED); p.rect((x, 44, x + 3, 45), RED)
    for y in range(3, 45, 6): p.rect((2, y, 3, y + 3), RED); p.rect((44, y, 45, y + 3), RED)
    p.rrect((24, 28, 46, 45), 3, INK); p.rect((29, 26, 36, 28), INK); p.circle(35, 36, 6, GREY); p.circle(35, 36, 4, NAVY); p.rect((33, 34, 34, 35), WHT); p.rect((42, 30, 44, 32), YEL)   # a camera


def switch(p, y, on, c):
    p.rrect((10, y, 45, y + 17), 8, INK); p.rrect((12, y + 2, 43, y + 15), 6, c)
    x = 37 if on else 18
    p.circle(x, y + 8, 7, INK); p.circle(x, y + 8, 5, WHT)


def toggle_switch(p):
    p.rect((0, 24, 47, 47), LPURP); switch(p, 3, True, GRN); switch(p, 27, False, RED)
    p.rect((16, 8, 17, 15), WHT); p.circle(36, 35, 3, WHT); p.circle(36, 35, 1, RED)
    p.circle(4, 12, 3, ORG); p.rect((4, 6, 4, 18), ORG); p.rect((0, 12, 8, 12), ORG)   # a sun by the one, a moon by the other
    p.circle(4, 36, 4, NAVY); p.circle(6, 34, 3, LPURP); p.rect((0, 23, 47, 24), BLUE)


def power_button(p):
    p.circle(23, 23, 23, DGREY); p.circle(23, 23, 21, LGREY); p.circle(23, 23, 18, INK); p.circle(23, 23, 16, RED)
    ring(p, 23.5, 24, 8, 11.5, 305, 595, WHT); p.rect((22, 9, 25, 23), WHT); ring(p, 23.5, 23.5, 14, 15.6, 200, 250, PINK)
    for x, y, c in ((1, 1, GRN), (42, 1, ORG), (1, 42, BLUE), (42, 42, YEL)): p.rrect((x, y, x + 4, y + 4), 1, c)


BACK = {'bluetooth': LBLUE, 'charging-icon': LPURP, 'loading-spinner': WHT, 'cursor': SKY, 'qr-code': TEAL, 'download': PURP, 'upload': SKY,
        'hamburger-menu': NAVY, 'copy': LPURP, 'paste': LPURP, 'undo': CREAM, 'redo': TEAL, 'share': TEAL, 'screen-record': CREAM,
        'face-id': NAVY, 'dark-mode': SKY, 'screen-rotation': PURP, 'nfc': LBLUE, 'hotspot': CREAM, 'fullscreen': NAVY, 'cloud-sync': SKY,
        'screenshot': PURP, 'toggle-switch': SKY, 'power-button': TEAL}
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


if __name__ == '__main__': main(sys.argv[1] if len(sys.argv) > 1 else 'LevelSources/ui-icons')

"""Draws the Symbols theme's levels (LevelSources/symbols), one pixel per cube.

Seventy-two keys of a keyboard, each on a 48 x 48 board of pale blue: the characters (at sign, lira, brackets, comma ...)
one to a big key cap, and the keys that do something (Enter, Shift, Tab, the arrows ...) with their icon or their word.
The digits are the Numbers theme's and the letters the Letters theme's, so they are not here. The characters and words are
set in the game's own font, Nunito Black (Assets/_CubeHaul/Art/Fonts, SIL Open Font License); the caps and icons are drawn
from simple shapes. No brand's key (no Windows or Apple logo). The levels are played by measured difficulty, not in this order.

Colours too close together merge into one when a picture is made into a level, so the script stops if any two colours
of a picture are nearer than MIN_DISTANCE (RGB), and if a picture has more than MAX_COLOURS colours.

    python3 Tools/level-art/draw_symbols.py LevelSources/symbols

Needs Pillow.
"""
import itertools, math, os, sys
from PIL import Image, ImageDraw, ImageFont

W = H = 48
MIN_DISTANCE = 40
MAX_COLOURS = 8
BG = '#d9e2f5'                                                             # pale blue
INK, WHT = '#262a45', '#ffffff'
FONT = os.path.join(os.path.dirname(os.path.abspath(__file__)), '../../Assets/_CubeHaul/Art/Fonts/Resources/Nunito-Black.ttf')

# A key cap's colours: its top, its side, the light on its edge.
CAPS = {
    'coral': ('#ff6b5e', '#a82f38', '#ffb3a3'), 'mint': ('#3fc79a', '#17735c', '#a5efd2'),
    'sky': ('#3f9bf5', '#1b559f', '#a3d2ff'), 'yellow': ('#ffc933', '#b97a10', '#fff0a8'),
    'purple': ('#8a63ea', '#4b2d9c', '#c9b2ff'), 'pink': ('#ff85bb', '#b83e7c', '#ffcfe4'),
    'dark': ('#50587d', '#262a45', '#8088ad'), 'orange': ('#ff9238', '#b04f0e', '#ffcb94'),
    'white': ('#ffffff', '#8b95b5', '#f7e3b0'), 'lime': ('#9bd13f', '#54801a', '#dcf5a2'),
}
# What is written on it: the character's colour, and its lower part's.
MARKS = {
    'coral': (WHT, '#ffe27a'), 'mint': (INK, WHT), 'sky': (WHT, '#ffd84d'), 'yellow': (INK, '#d2402f'),
    'purple': (WHT, '#6fe3c1'), 'pink': (INK, '#6a35b8'), 'dark': ('#ffd84d', '#ff7d5c'), 'orange': (INK, WHT),
    'white': ('#2f6fd6', '#e2456a'), 'lime': (INK, '#8a35a8'),
}

# slug: (what is written, the cap's colour)
CHARS = {
    'at-sign': ('@', 'sky'), 'ampersand': ('&', 'coral'), 'lira-sign': ('₺', 'mint'), 'section-sign': ('§', 'purple'),
    'pilcrow': ('¶', 'orange'), 'caret': ('^', 'yellow'), 'vertical-bar': ('|', 'pink'), 'backslash': ('\\', 'dark'),
    'degree-sign': ('°', 'white'), 'inverted-question-mark': ('¿', 'lime'), 'inverted-exclamation-mark': ('¡', 'coral'),
    'underscore': ('_', 'sky'), 'curly-braces': ('{}', 'yellow'), 'square-brackets': ('[]', 'purple'),
    'slash': ('/', 'mint'), 'rupee-sign': ('₹', 'orange'), 'ellipsis': ('…', 'pink'), 'guillemets': ('«»', 'dark'),
    'hash-sign': ('#', 'white'), 'dollar-sign': ('$', 'lime'), 'euro-sign': ('€', 'sky'), 'pound-sign': ('£', 'purple'),
    'yen-sign': ('¥', 'coral'), 'percent-sign': ('%', 'yellow'), 'plus-sign': ('+', 'mint'), 'hyphen': ('-', 'orange'),
    'equals-sign': ('=', 'pink'), 'asterisk': ('*', 'dark'), 'round-brackets': ('()', 'white'), 'angle-brackets': ('<>', 'lime'),
    'question-mark': ('?', 'coral'), 'exclamation-mark': ('!', 'sky'), 'colon': (':', 'purple'), 'semicolon': (';', 'yellow'),
    'comma': (',', 'mint'), 'period': ('.', 'orange'), 'apostrophe': ("'", 'pink'), 'quotation-marks': ('"', 'white'),
    'backtick': ('`', 'lime'), 'tilde': ('~', 'dark'), 'acute-accent': ('´', 'coral'), 'diaeresis': ('¨', 'mint'),
    'one-half-sign': ('½', 'sky'), 'e-acute': ('é', 'purple'),
}
HAND = ('#', '*', '«»', '<>', '₺', '.', ':', '_')
KEYS = ['escape-key', 'tab-key', 'caps-lock-key', 'shift-key', 'control-key', 'alt-key', 'alt-gr-key', 'fn-key', 'menu-key',
        'space-bar', 'enter-key', 'backspace-key', 'delete-key', 'insert-key', 'home-key', 'end-key', 'page-up-key',
        'page-down-key', 'up-arrow-key', 'down-arrow-key', 'left-arrow-key', 'right-arrow-key', 'print-screen-key',
        'scroll-lock-key', 'pause-key', 'num-lock-key', 'function-keys', 'media-keys']
ORDER = list(CHARS) + KEYS
NAMES = {s: ' '.join(w.capitalize() for w in s.split('-')) for s in ORDER}


def rgb(h): return tuple(int(h[i:i + 2], 16) for i in (1, 3, 5)) + (255,)


class Pic:
    def __init__(self):
        self.im = Image.new('RGBA', (W, H), rgb(BG))
        self.d = ImageDraw.Draw(self.im)
        self.d.fontmode = '1'
    def rect(self, box, c): self.d.rectangle(box, fill=rgb(c))
    def frame(self, box, c, w=1): self.d.rectangle(box, outline=rgb(c), width=w)
    def rrect(self, box, r, c): self.d.rounded_rectangle(box, r, fill=rgb(c))
    def poly(self, pts, c): self.d.polygon(pts, fill=rgb(c))
    def line(self, pts, c, w=1): self.d.line(pts, fill=rgb(c), width=w)
    def ell(self, box, c): self.d.ellipse(box, fill=rgb(c))
    def ring(self, box, c, w=1): self.d.ellipse(box, outline=rgb(c), width=w)
    def dot(self, x, y, c): self.d.point((x, y), fill=rgb(c))


def cap(p, cap_, box=(2, 1, 45, 45), light=True):                          # a key: its side, its top and the light on it
    top, side, shine = CAPS[cap_]; x0, y0, x1, y1 = box; small = x1 - x0 < 30
    e, b, r = (1, 3, 2) if small else (3, 7, 5)
    p.rrect(box, r, side); p.rrect((x0 + e, y0 + e // 2, x1 - e, y1 - b), max(1, r - 1), top)
    if light: p.rect((x0 + 7, y0 + 3, x0 + 17, y0 + 4), shine); p.rect((x0 + 20, y0 + 3, x0 + 22, y0 + 4), shine)


def by_hand(text):                                                        # the characters the font leaves muddy at this size
    w, h = {'#': (28, 28), '*': (27, 27), '«»': (31, 21), '<>': (31, 25), '₺': (26, 28), '.': (10, 10), ':': (10, 27), '_': (30, 28)}[text]
    im = Image.new('1', (w, h)); d = ImageDraw.Draw(im); w, h = w - 1, h - 1
    if text == '#':
        for x in (7, 17): d.polygon([(x, 0), (x + 4, 0), (x + 2, h), (x - 2, h)], 1)
        for y in (7, 17): d.rectangle((0, y, w, y + 3), 1)
    elif text == '*':
        for a in range(0, 180, 60):
            x, y = 13 * math.sin(math.radians(a)), 13 * math.cos(math.radians(a)); d.line([(13 - x, 13 - y), (13 + x, 13 + y)], 1, 5)
    elif text in ('«»', '<>'):
        for x in ((0, 6) if text == '«»' else (0,)):
            r, t = (4, 3) if text == '«»' else (8, 5)
            for y in range(h + 1):
                a = x + abs(y - h // 2) * r // (h // 2)
                for k in range(t): im.putpixel((a + k, y), 1); im.putpixel((w - a - k, y), 1)
    elif text == '₺':
        d.rectangle((8, 0, 12, h), 1); d.arc((-1, 2, w, h), 0, 92, 1, 5)
        for y in (13, 20): d.polygon([(1, y - 3), (19, y - 10), (19, y - 7), (1, y)], 1)
    elif text == '_': d.rectangle((0, h - 4, w, h), 1)
    else:
        for y in {0, h - 9}: d.ellipse((0, y, 9, y + 9), 1)
    return im


def mask(text, w, h, biggest):                                             # the text as large as fits w x h, one bit a pixel
    if text in HAND: return by_hand(text)
    for size in range(biggest, 5, -1):
        f = ImageFont.truetype(FONT, size); im = Image.new('1', (200, 200)); d = ImageDraw.Draw(im); d.fontmode = '1'
        x = 40
        for ch in text: d.text((x, 20), ch, 1, font=f); x += math.ceil(d.textlength(ch, font=f)) + (1 if ch != ' ' else 0)
        b = im.getbbox()
        if b and b[2] - b[0] <= w and b[3] - b[1] <= h: return im.crop(b)
    raise ValueError(text)


def write(p, text, box, c, c2=None, biggest=60):                           # centred in the box; c2: its lower part's colour
    x0, y0, x1, y1 = box; m = mask(text, x1 - x0 + 1, y1 - y0 + 1, biggest)
    ox, oy = x0 + (x1 - x0 + 1 - m.width) // 2, y0 + (y1 - y0 + 1 - m.height) // 2
    for y in range(m.height):
        for x in range(m.width):
            if m.getpixel((x, y)): p.dot(ox + x, oy + y, c2 if c2 and y * 5 >= m.height * 3 else c)


def char(text, colour):
    def draw(p):
        cap(p, colour); a, b = MARKS[colour]
        write(p, text, (8, 8, 39, 35), a, b)
    return draw


def arrow(p, x, y, d, c, n=6, stem=3, w=3):                                # its tip at x, y, pointing d (u d l r)
    dx, dy = {'u': (0, -1), 'd': (0, 1), 'l': (-1, 0), 'r': (1, 0)}[d]
    for i in range(n + stem + 1):
        k = i if i <= n else w // 2
        for j in range(-k, k + 1): p.dot(x - dx * i + dy * j, y - dy * i + dx * j, c)


def escape_key(p):
    cap(p, 'coral'); write(p, 'esc', (7, 8, 40, 27), WHT, biggest=28)
    p.rect((9, 30, 38, 34), '#ffe27a'); p.rect((11, 32, 36, 32), CAPS['coral'][1])


def tab_key(p):
    cap(p, 'mint'); write(p, 'tab', (8, 7, 39, 19), INK, biggest=18)
    p.rect((8, 21, 9, 27), WHT); arrow(p, 11, 24, 'l', WHT, 3, 22, 3)
    p.rect((38, 29, 39, 35), INK); arrow(p, 36, 32, 'r', INK, 3, 22, 3)


def caps_lock_key(p):
    cap(p, 'dark'); write(p, 'caps', (8, 28, 39, 37), WHT, biggest=15)
    arrow(p, 20, 7, 'u', '#ffd84d', 8, 4, 9); p.rect((16, 21, 24, 23), '#ffd84d')
    p.ell((33, 7, 38, 12), '#5fe08a')                                      # its light is on


def shift_key(p):
    cap(p, 'sky'); arrow(p, 23, 6, 'u', WHT, 10, 8, 9); arrow(p, 23, 9, 'u', '#ffd84d', 7, 6, 5)
    write(p, 'shift', (8, 27, 39, 37), WHT, biggest=14)


def control_key(p):
    cap(p, 'purple'); write(p, 'ctrl', (7, 9, 40, 24), WHT, '#6fe3c1', biggest=24)
    p.rect((9, 28, 38, 30), CAPS['purple'][1]); p.rect((9, 32, 28, 34), CAPS['purple'][1])


def alt_key(p):
    cap(p, 'yellow'); write(p, 'alt', (7, 8, 40, 27), INK, biggest=30)
    arrow(p, 8, 32, 'l', '#d2402f', 3, 9, 3); arrow(p, 39, 34, 'r', '#d2402f', 3, 9, 3)


def alt_gr_key(p):
    cap(p, 'orange'); write(p, 'alt', (7, 6, 40, 20), INK, biggest=21); write(p, 'gr', (7, 22, 40, 37), WHT, biggest=20)


def fn_key(p):
    cap(p, 'lime'); write(p, 'fn', (8, 9, 28, 28), INK, biggest=26)
    p.ring((29, 8, 40, 19), '#8a35a8', 2); p.rect((34, 9, 35, 18), '#8a35a8'); p.rect((30, 13, 39, 14), '#8a35a8')  # a globe
    p.rect((9, 32, 38, 34), WHT)


def menu_key(p):
    cap(p, 'pink'); p.rrect((9, 8, 32, 36), 2, INK); p.rect((11, 10, 30, 34), WHT)
    for y in (12, 17, 27, 32): p.rect((13, y, 27, y + 1), '#6a35b8')
    p.rect((11, 20, 30, 24), '#6a35b8'); p.rect((13, 22, 27, 22), WHT)
    p.poly([(27, 21), (27, 36), (31, 33), (34, 38), (37, 36), (34, 31), (39, 31)], INK)


def space_bar(p):
    for r, y in enumerate((-2, 9, 20)):                                    # the rows of plain keys above it
        for i in range(-1, 4): cap(p, 'white', (i * 12 + r * 4 + 1, y, i * 12 + r * 4 + 11, y + 9), light=False)
    cap(p, 'sky', (3, 31, 44, 46), light=False); p.rect((13, 39, 34, 40), WHT); p.rect((13, 35, 14, 40), WHT); p.rect((33, 35, 34, 40), WHT)


def enter_key(p):
    top, side, shine = CAPS['mint']
    for x, y in ((0, 2), (0, 18), (0, 34)): cap(p, 'white', (x - 3, y, x + 8, y + 13), light=False)
    p.rrect((10, 1, 46, 26), 4, side); p.rrect((18, 1, 46, 46), 4, side)   # the tall key with a foot to the left at the top
    p.rrect((12, 2, 44, 20), 3, top); p.rrect((20, 2, 44, 40), 3, top); p.rect((15, 4, 25, 5), shine)
    p.rect((36, 10, 39, 29), WHT); p.rect((29, 26, 39, 29), WHT); arrow(p, 21, 27, 'l', WHT, 7, 2, 4)
    for i in range(3): p.rect((24 + i * 6, 34, 26 + i * 6, 36), INK)


def backspace_key(p):
    cap(p, 'coral', (0, 6, 47, 41)); p.poly([(6, 21), (16, 12), (41, 12), (41, 31), (16, 31)], WHT)
    for k in (-1, 0, 1): p.line([(22 + k, 16), (33 + k, 27)], '#a82f38'); p.line([(33 + k, 16), (22 + k, 27)], '#a82f38')
    p.rect((0, 0, 47, 3), CAPS['white'][1]); p.rect((0, 44, 47, 47), CAPS['white'][1])


def delete_key(p):
    cap(p, 'white'); write(p, 'del', (8, 7, 39, 20), '#e2456a', biggest=20)
    p.poly([(39, 29), (31, 22), (10, 22), (10, 36), (31, 36)], '#2f6fd6')
    for k in (0, 1): p.line([(16 + k, 25), (24 + k, 33)], WHT); p.line([(24 + k, 25), (16 + k, 33)], WHT)


def insert_key(p):
    cap(p, 'yellow'); write(p, 'ins', (8, 7, 39, 20), INK, biggest=20)
    p.rect((8, 28, 17, 35), INK); p.rect((30, 28, 39, 35), INK); arrow(p, 23, 34, 'd', '#d2402f', 4, 7, 3)


def home_key(p):
    cap(p, 'orange'); p.poly([(8, 21), (23, 7), (24, 7), (39, 21)], INK); p.rect((12, 21, 35, 35), WHT)  # a house
    p.rect((21, 26, 26, 35), INK); p.rect((14, 23, 18, 27), INK); p.rect((29, 23, 33, 27), INK); p.rect((31, 7, 34, 13), INK)


def end_key(p):
    cap(p, 'purple'); write(p, 'end', (7, 7, 40, 21), WHT, biggest=22)
    arrow(p, 34, 30, 'r', '#6fe3c1', 6, 18, 5); p.rect((36, 24, 38, 36), '#6fe3c1')


def page(p, colour, d):
    a, b = MARKS[colour]; cap(p, colour)
    p.rect((9, 7, 27, 37), WHT if a != WHT else INK); q = CAPS[colour][1]
    for y in range(11, 35, 4): p.rect((12, y, 24 - (y // 4) % 3 * 2, y + 1), q)
    if d == 'u': arrow(p, 34, 9, 'u', a, 5, 18, 5)
    else: arrow(p, 34, 35, 'd', a, 5, 18, 5)
    for k in (0, 1): p.rect((30, (24 if d == 'u' else 16) + 4 * k, 38, (24 if d == 'u' else 16) + 4 * k), b)


def page_up_key(p): page(p, 'lime', 'u')


def page_down_key(p): page(p, 'pink', 'd')


def arrows(p, on, colour, rest):                                           # the four arrow keys, one of them pressed
    at = {'u': (16, 3), 'l': (0, 25), 'd': (16, 25), 'r': (32, 25)}
    for d, (x, y) in at.items():
        c = colour if d == on else rest; cap(p, c, (x, y, x + 15, y + 20), light=False); m = MARKS[c][0]
        cx, cy = x + 7, y + 9; t = {'u': (cx, cy - 5), 'd': (cx, cy + 5), 'l': (cx - 4, cy), 'r': (cx + 4, cy)}[d]
        arrow(p, *t, d, m, 4, 4 if d in 'lr' else 6, 3)


def up_arrow_key(p): arrows(p, 'u', 'yellow', 'pink')


def down_arrow_key(p): arrows(p, 'd', 'coral', 'white')


def left_arrow_key(p): arrows(p, 'l', 'mint', 'purple')


def right_arrow_key(p): arrows(p, 'r', 'orange', 'sky')


def print_screen_key(p):
    cap(p, 'dark', light=False); p.rect((10, 7, 37, 23), '#5bb8ff')        # a screen, with no frame that would shut it in
    p.poly([(12, 23), (20, 13), (25, 19), (29, 15), (36, 23)], WHT); p.ell((30, 9, 34, 13), '#ffd84d')
    write(p, 'prt sc', (8, 27, 39, 37), WHT, biggest=12)


def scroll_lock_key(p):
    cap(p, 'sky'); p.rrect((9, 18, 27, 35), 2, '#ffd84d'); p.ring((11, 7, 25, 23), WHT, 3); p.rect((9, 18, 27, 35), '#ffd84d')  # a padlock
    p.ell((16, 22, 20, 26), INK); p.rect((17, 25, 19, 31), INK)
    arrow(p, 34, 8, 'u', WHT, 4, 6, 3); arrow(p, 34, 35, 'd', WHT, 4, 6, 3); p.rect((30, 21, 38, 22), WHT)


def pause_key(p):
    cap(p, 'pink'); p.rrect((11, 9, 20, 34), 2, INK); p.rrect((27, 9, 36, 34), 2, INK); p.rect((13, 11, 14, 30), '#6a35b8'); p.rect((29, 11, 30, 30), '#6a35b8')


def num_lock_key(p):
    cap(p, 'white'); write(p, 'num', (7, 7, 32, 17), '#2f6fd6', biggest=15); p.ell((35, 8, 40, 13), '#e2456a')
    for r in range(3):                                                     # the number pad
        for c in range(4): p.rect((9 + c * 8, 20 + r * 6, 14 + c * 8, 23 + r * 6), '#e2456a' if c == 3 else '#2f6fd6')


def function_keys(p):
    for i, (x, y, c) in enumerate(((0, 0, 'purple'), (24, 0, 'mint'), (0, 24, 'mint'), (24, 24, 'purple')), 1):
        cap(p, c, (x + 1, y + 1, x + 22, y + 22), light=False); write(p, f'f{i}', (x + 3, y + 4, x + 20, y + 16), WHT, biggest=17)


def media_keys(p):
    for x, y, c in ((0, 0, 'dark'), (24, 0, 'orange'), (0, 24, 'orange'), (24, 24, 'dark')): cap(p, c, (x + 1, y + 1, x + 22, y + 22), light=False)
    p.poly([(7, 5), (7, 15), (12, 10)], WHT); p.rect((14, 5, 15, 15), WHT); p.rect((17, 5, 18, 15), WHT)  # play and pause
    for x, y, m in ((24, 0, '+'), (0, 24, '-'), (24, 24, 'x')):            # louder, quieter, silent
        p.rect((x + 4, y + 8, x + 6, y + 12), WHT); p.poly([(x + 6, y + 8), (x + 10, y + 4), (x + 10, y + 16), (x + 6, y + 12)], WHT)
        if m != 'x': p.rect((x + 13, y + 10, x + 19, y + 11), WHT)
        if m == '+': p.rect((x + 15, y + 7, x + 17, y + 14), WHT)
        if m == 'x':
            for k in (0, 1): p.line([(x + 13 + k, y + 7), (x + 18 + k, y + 13)], WHT); p.line([(x + 18 + k, y + 7), (x + 13 + k, y + 13)], WHT)


DRAW = {s: char(*CHARS[s]) for s in CHARS}
DRAW.update({s: globals()[s.replace('-', '_')] for s in KEYS})


def main():
    for s in ORDER:
        p = Pic(); DRAW[s](p)
        cols = {c for _, c in p.im.getcolors()}
        near = min((math.dist(a[:3], b[:3]), a, b) for a, b in itertools.combinations(cols, 2))
        if len(cols) > MAX_COLOURS or near[0] < MIN_DISTANCE: sys.exit(f'{s}: {len(cols)} colours, nearest {near}')
        p.im.save(f'{sys.argv[1]}/sym-{s}.png')


if __name__ == '__main__':
    main()

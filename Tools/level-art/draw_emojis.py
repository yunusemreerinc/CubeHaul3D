"""Draws the Emojis theme's levels (LevelSources/emojis), one pixel per cube.

Emojis of Unicode (Emoji 17.0), in Unicode's order, each on a 48 x 36 board of soft lilac: all 171 of the Smileys &
Emotion group (the faces, the cat and monkey faces, the hearts, kiss mark, hundred points, speech balloons, zzz…), the
39 hand gestures of People & Body (all but the middle finger) and all 224 of the Symbols group (signs, arrows,
religious and zodiac signs, media buttons, keycaps, letter and Japanese buttons, coloured shapes). Our own drawings
from simple shapes, after what each emoji is (none of any vendor's emoji designs); letters, digits and the symbols
that are characters come from fonts on the system (DejaVu Sans and Serif, FreeFont, WenQuanYi Zen Hei for the
Japanese buttons). Where another theme has a level of the same name, the emoji's name says Emoji (Ghost Emoji, Alien
Emoji, Plus Emoji, No Entry Emoji…).

Colours too close together merge into one when a picture is made into a level, so the script stops if any two colours
of a picture are nearer than MIN_DISTANCE (RGB).

    python3 Tools/level-art/draw_emojis.py LevelSources/emojis

Needs Pillow and those fonts (fonts-dejavu, fonts-freefont-ttf, fonts-wqy-zenhei on Debian and Ubuntu).
"""
import itertools, math, os, sys
from PIL import Image, ImageDraw, ImageFont, ImageOps

W, H = 48, 36
CX, CY, R = 24, 18, 15
MIN_DISTANCE = 40
BG = '#d6cdea'
YEL, RIM, INK, MOUTH, TONGUE, WHT = '#ffc83d', '#e0961a', '#4a2a14', '#8a2433', '#ff6b8a', '#ffffff'
TEAR, BLUSH, RED, GREY, ORG, GRN, BLU, PUR, BRN = ('#4fb3f0', '#ff9e7a', '#e8283c', '#8d96a8', '#ff8c2b', '#3fae4a',
                                                  '#2f6fd1', '#8e5bd0', '#8a5a2b')
HOT, COLD, SICK = '#ff5a36', '#8fd0f5', '#9ad66a'
FIRE = '#ff6a1f'                                                      # far enough from the face's rim


def rgb(h): return tuple(int(h[i:i + 2], 16) for i in (1, 3, 5)) + (255,)


class Pic:
    """Draws on a clear layer that can be turned before it goes onto the background."""
    def __init__(self):
        self.im = Image.new('RGBA', (W, H), (0, 0, 0, 0))
        self.d = ImageDraw.Draw(self.im)
        self.turn = 0
        self.mirror = self.flip = False
        self.after = []                                                  # lines drawn once the layer is turned
    def ell(self, box, c): self.d.ellipse(box, fill=rgb(c))
    def rect(self, box, c): self.d.rectangle(box, fill=rgb(c))
    def poly(self, pts, c): self.d.polygon(pts, fill=rgb(c))
    def line(self, pts, c, w=1): self.d.line(pts, fill=rgb(c), width=w)
    def arc(self, box, a0, a1, c=INK, w=2): self.d.arc(box, a0, a1, fill=rgb(c), width=w)
    def chord(self, box, a0, a1, c): self.d.chord(box, a0, a1, fill=rgb(c))
    def dot(self, x, y, c): self.d.point((x, y), fill=rgb(c))
    def rrect(self, box, c, r=2): self.d.rounded_rectangle(box, radius=r, fill=rgb(c))
    def done(self):
        layer = ImageOps.mirror(self.im) if self.mirror else self.im
        layer = ImageOps.flip(layer) if self.flip else layer
        layer = layer.rotate(self.turn, resample=Image.NEAREST) if self.turn else layer
        out = Image.new('RGBA', (W, H), rgb(BG))
        out.alpha_composite(layer)
        d = ImageDraw.Draw(out)
        for (pts, c, w) in self.after: d.line(pts, fill=rgb(c), width=w)
        return out


# ---- the parts of a face -----------------------------------------------------------------------------------------

def face(p, col=YEL, rim=RIM, cx=CX, cy=CY, r=R):
    p.ell((cx - r, cy - r, cx + r, cy + r), rim)
    p.ell((cx - r + 1, cy - r + 1, cx + r - 1, cy + r - 1), col)


def eye(p, kind, x, y, s, c=INK):
    """One eye at (x, y); s is -1 for the left eye, 1 for the right."""
    if kind == 'dot': p.ell((x - 1, y - 3, x + 1, y + 2), c)
    elif kind == 'big': p.ell((x - 2, y - 3, x + 2, y + 3), c)
    elif kind == 'happy': p.arc((x - 3, y - 2, x + 3, y + 4), 200, 340, c)
    elif kind == 'closed': p.arc((x - 3, y - 4, x + 3, y + 1), 20, 160, c)
    elif kind == 'squint': p.line([(x + 2 * s, y - 3), (x - 2 * s, y), (x + 2 * s, y + 3)], c, 2)
    elif kind == 'flat': p.line([(x - 3, y), (x + 3, y)], c, 2); p.dot(x - s, y + 1, c)
    elif kind == 'line': p.line([(x - 3, y), (x + 3, y)], c, 2)
    elif kind == 'wide': p.ell((x - 3, y - 4, x + 3, y + 3), WHT); p.ell((x - 1, y - 2, x + 1, y + 1), c)
    elif kind == 'roll': p.ell((x - 3, y - 4, x + 3, y + 3), WHT); p.ell((x - 1, y - 4, x + 1, y - 2), c)
    elif kind == 'small': p.rect((x - 1, y - 1, x, y), c)
    elif kind == 'x': p.line([(x - 2, y - 2), (x + 2, y + 2)], c, 2); p.line([(x - 2, y + 2), (x + 2, y - 2)], c, 2)
    elif kind == 'spiral':
        p.line([(x + 0.8 * t * math.cos(t * 1.6) / 2, y + 0.8 * t * math.sin(t * 1.6) / 2) for t in [i / 2 for i in range(0, 9)]], c)
    elif kind == 'heart': heart(p, x, y - 1, 3, RED)
    elif kind == 'star': star(p, x, y - 1, 4, FIRE)
    elif kind == 'plead':
        p.ell((x - 3, y - 3, x + 3, y + 4), WHT); p.ell((x - 2, y - 2, x + 2, y + 3), c); p.dot(x - 1, y - 1, WHT)
    elif kind == 'sad': p.ell((x - 1, y - 2, x + 1, y + 2), c); p.line([(x - 3 * s, y - 6), (x + 2 * s, y - 4)], c)
    elif kind == 'angry': p.ell((x - 1, y - 2, x + 1, y + 2), c); p.line([(x - 3 * s, y - 4), (x + 3 * s, y - 2)], c, 2)
    elif kind == 'worried': p.ell((x - 1, y - 2, x + 1, y + 2), c); p.line([(x - 3 * s, y - 5), (x + 3 * s, y - 7)], c, 2)
    elif kind == 'dollar':
        p.line([(x - 2, y - 3), (x + 2, y - 3), (x - 2, y), (x + 2, y), (x - 2, y + 3)], GRN, 1); p.line([(x, y - 4), (x, y + 4)], GRN)
    elif kind == 'none': pass


def eyes(p, kind, right=None, cx=CX, cy=CY, c=INK):
    eye(p, kind, cx - 6, cy - 4, -1, c)
    eye(p, right or kind, cx + 6, cy - 4, 1, c)


def mouth(p, kind, cx=CX, cy=CY):
    y = cy + 6
    if kind == 'smile': p.arc((cx - 7, y - 7, cx + 7, y + 4), 25, 155)
    elif kind == 'slight': p.arc((cx - 5, y - 5, cx + 5, y + 2), 30, 150, w=1)
    elif kind == 'grin':
        p.chord((cx - 8, y - 4, cx + 8, y + 8), 0, 180, MOUTH); p.rect((cx - 7, y + 2, cx + 7, y + 3), WHT)
    elif kind == 'laugh':
        p.chord((cx - 9, y - 5, cx + 9, y + 9), 0, 180, MOUTH); p.rect((cx - 8, y + 2, cx + 8, y + 3), WHT)
        p.ell((cx - 3, y + 5, cx + 3, y + 8), TONGUE)
    elif kind == 'open': p.ell((cx - 3, y - 1, cx + 3, y + 5), MOUTH)
    elif kind == 'o': p.ell((cx - 2, y, cx + 2, y + 3), MOUTH)
    elif kind == 'O': p.ell((cx - 4, y - 2, cx + 4, y + 7), MOUTH)
    elif kind == 'scream': p.ell((cx - 3, y - 2, cx + 3, y + 8), MOUTH)
    elif kind == 'flat': p.line([(cx - 5, y + 1), (cx + 5, y + 1)], INK, 2)
    elif kind == 'frown': p.arc((cx - 6, y, cx + 6, y + 10), 205, 335)
    elif kind == 'sadopen': p.chord((cx - 6, y, cx + 6, y + 10), 180, 360, MOUTH)
    elif kind == 'wavy': p.line([(cx - 6, y + 2), (cx - 3, y), (cx, y + 2), (cx + 3, y), (cx + 6, y + 2)], INK, 2)
    elif kind == 'tongue':
        p.arc((cx - 7, y - 7, cx + 7, y + 4), 25, 155); p.ell((cx - 3, y + 1, cx + 3, y + 8), TONGUE)
        p.line([(cx, y + 3), (cx, y + 6)], MOUTH)
    elif kind == 'kiss': p.arc((cx - 1, y - 2, cx + 3, y + 2), 270, 90); p.arc((cx - 1, y + 1, cx + 3, y + 5), 270, 90)
    elif kind == 'grimace':
        p.rect((cx - 8, y - 1, cx + 8, y + 5), INK); p.rect((cx - 7, y, cx + 7, y + 4), WHT)
        for x in range(cx - 5, cx + 6, 3): p.line([(x, y), (x, y + 4)], INK)
        p.line([(cx - 7, y + 2), (cx + 7, y + 2)], INK)
    elif kind == 'diag': p.line([(cx - 5, y + 3), (cx + 5, y - 1)], INK, 2)
    elif kind == 'smirk': p.arc((cx - 3, y - 5, cx + 8, y + 3), 20, 110)
    elif kind == 'zip':
        p.line([(cx - 7, y + 1), (cx + 7, y + 1)], GREY, 3)
        for x in range(cx - 6, cx + 7, 2): p.dot(x, y + 1, INK)
        p.rect((cx + 7, y, cx + 9, y + 3), GREY)
    elif kind == 'none': pass


def heart(p, x, y, s, c):
    """A heart about 2s wide, its middle at (x, y)."""
    p.ell((x - s, y - s, x + 1, y + 1), c); p.ell((x - 1, y - s, x + s, y + 1), c)
    p.rect((x - s + 1, y - s // 2, x + s - 1, y), c)
    p.poly([(x - s, y - 1), (x + s, y - 1), (x, y + s + 1)], c)


def star(p, x, y, r, c):
    pts = []
    for k in range(10):
        a = math.radians(-90 + k * 36); rr = r if k % 2 == 0 else r * 0.45
        pts.append((x + rr * math.cos(a), y + rr * math.sin(a)))
    p.poly(pts, c)


def tear(p, x, y, c=TEAR):
    p.poly([(x, y - 3), (x - 2, y + 1), (x + 2, y + 1)], c); p.ell((x - 2, y - 1, x + 2, y + 3), c)


def blush(p, cx=CX, cy=CY):
    for s in (-1, 1): p.ell((cx + 9 * s - 2, cy + 1, cx + 9 * s + 2, cy + 3), BLUSH)


def hand(p, x, y, w=8, h=6, col=YEL, rim=RIM):
    """A round hand, its fingers along the top."""
    p.rrect((x, y, x + w, y + h), rim, 2); p.rrect((x + 1, y + 1, x + w - 1, y + h - 1), col, 2)
    for k in range(1, w // 2): p.line([(x + 2 * k, y + 1), (x + 2 * k, y + 3)], rim)


def simple(eyes_kind, mouth_kind, right=None, extra=None, col=YEL, rim=RIM):
    def f(p):
        face(p, col, rim); eyes(p, eyes_kind, right); mouth(p, mouth_kind)
        if extra: extra(p)
    return f


# ---- the faces ---------------------------------------------------------------------------------------------------

def rolling_on_the_floor_laughing(p):
    face(p); eyes(p, 'squint'); mouth(p, 'laugh'); tear(p, CX - 12, CY + 1); tear(p, CX + 12, CY + 1); p.turn = 30

def upside_down_face(p):
    face(p); eyes(p, 'dot'); mouth(p, 'smile'); p.turn = 180

def melting_face(p):
    p.ell((CX - R, CY - R, CX + R, CY + R), RIM); p.ell((CX - R + 1, CY - R + 1, CX + R - 1, CY + R - 1), YEL)
    p.rect((CX - R, CY + 4, CX + R, CY + R + 2), BG)                     # the bottom has melted away…
    p.ell((CX - 20, CY + 10, CX + 22, CY + 17), RIM); p.ell((CX - 19, CY + 11, CX + 21, CY + 16), YEL)  # …into a puddle
    p.rect((CX - R + 1, CY + 2, CX + R - 1, CY + 12), YEL); p.line([(CX - R, CY + 2), (CX - R, CY + 10)], RIM); p.line([(CX + R, CY + 2), (CX + R, CY + 10)], RIM)
    eyes(p, 'dot'); p.arc((CX - 7, CY - 1, CX + 7, CY + 8), 25, 155); tear(p, CX + 11, CY + 4, RIM)

def smiling_face_with_halo(p):
    face(p, cy=CY + 2, r=14); eyes(p, 'happy', cy=CY + 2); mouth(p, 'smile', cy=CY + 2)
    p.d.ellipse((CX - 11, 0, CX + 11, 5), outline=rgb(TEAR), width=2)

def smiling_face_with_hearts(p):
    face(p); eyes(p, 'happy'); mouth(p, 'smile'); blush(p)
    for (x, y) in ((CX - 18, CY - 10), (CX + 18, CY - 8), (CX + 17, CY + 10)): heart(p, x, y, 3, RED)

def face_blowing_a_kiss(p):
    face(p); eyes(p, 'dot', 'happy'); mouth(p, 'kiss'); heart(p, CX + 12, CY + 8, 3, RED)

def kissing_face(p): face(p); eyes(p, 'dot'); mouth(p, 'kiss')

def smiling_face(p): face(p); eyes(p, 'happy'); mouth(p, 'smile'); blush(p)

def smiling_face_with_tear(p): face(p); eyes(p, 'happy'); mouth(p, 'smile'); tear(p, CX + 7, CY + 2)

def face_savoring_food(p):
    face(p); eyes(p, 'happy'); mouth(p, 'smile'); p.ell((CX + 1, CY + 6, CX + 7, CY + 11), TONGUE)

def zany_face(p):
    face(p); eye(p, 'big', CX - 6, CY - 4, -1); eye(p, 'wide', CX + 6, CY - 6, 1); mouth(p, 'tongue')

def smiling_face_with_open_hands(p):
    face(p); eyes(p, 'happy'); mouth(p, 'grin'); hand(p, CX - 20, CY + 8); hand(p, CX + 12, CY + 8)

def face_with_hand_over_mouth(p):
    face(p); eyes(p, 'happy'); hand(p, CX - 4, CY + 4, 10, 7)

def face_with_open_eyes_and_hand_over_mouth(p):
    face(p); eyes(p, 'wide'); hand(p, CX - 4, CY + 4, 10, 7)

def face_with_peeking_eye(p):
    face(p); eye(p, 'big', CX + 6, CY - 4, 1)
    for x0 in (CX - 13, CX - 2): hand(p, x0, CY - 9, 9, 14)              # fingers spread over the face
    mouth(p, 'o')

def shushing_face(p):
    face(p); eyes(p, 'dot'); mouth(p, 'kiss'); p.rrect((CX - 2, CY + 1, CX + 1, CY + 13), RIM, 1); p.rrect((CX - 1, CY + 2, CX, CY + 12), YEL, 1)

def thinking_face(p):
    face(p); eyes(p, 'dot'); eye(p, 'none', 0, 0, 1); p.line([(CX - 9, CY - 10), (CX - 3, CY - 11)], INK, 2)
    mouth(p, 'diag'); hand(p, CX - 3, CY + 8, 9, 6); p.rect((CX + 4, CY + 3, CX + 6, CY + 8), RIM)

def saluting_face(p):
    face(p); eyes(p, 'dot'); mouth(p, 'smile'); hand(p, CX - 14, CY - 14, 12, 5); p.line([(CX - 14, CY - 9), (CX - 18, CY + 2)], RIM, 3)

def face_with_raised_eyebrow(p):
    face(p); eyes(p, 'dot'); p.line([(CX - 9, CY - 11), (CX - 3, CY - 9)], INK, 2); p.arc((CX + 2, CY - 13, CX + 10, CY - 7), 200, 340)
    mouth(p, 'flat')

def face_without_mouth(p): face(p); eyes(p, 'dot')

def dotted_line_face(p):
    for k in range(24):                                                  # only the outline, in dashes
        a = 2 * math.pi * k / 24
        if k % 2 == 0: p.line([(CX + R * math.cos(a), CY + R * math.sin(a)), (CX + R * math.cos(a + 0.2), CY + R * math.sin(a + 0.2))], RIM, 2)
    p.ell((CX - 7, CY - 7, CX - 5, CY - 2), RIM); p.ell((CX + 5, CY - 7, CX + 7, CY - 2), RIM)
    p.line([(CX - 6, CY + 7), (CX - 3, CY + 7)], RIM); p.line([(CX + 3, CY + 7), (CX + 6, CY + 7)], RIM)

def face_in_clouds(p):
    face(p); eyes(p, 'line'); mouth(p, 'flat')
    for (x, y, r) in ((CX - 12, CY + 2, 7), (CX + 10, CY - 6, 7), (CX, CY + 10, 8), (CX + 14, CY + 8, 6), (CX - 8, CY - 10, 6)):
        p.ell((x - r, y - r // 2, x + r, y + r // 2 + 2), WHT)

def smirking_face(p): face(p); eyes(p, 'flat'); mouth(p, 'smirk')

def face_with_rolling_eyes(p): face(p); eyes(p, 'roll'); mouth(p, 'flat')

def face_exhaling(p):
    face(p); eyes(p, 'closed'); mouth(p, 'o')
    for (x, y, r) in ((CX - 12, CY + 9, 3), (CX - 17, CY + 11, 4)): p.ell((x - r, y - r, x + r, y + r), WHT)

def lying_face(p):
    face(p); eyes(p, 'dot'); p.arc((CX - 7, CY + 1, CX + 5, CY + 10), 25, 155)
    p.rect((CX - 1, CY - 1, CX + 20, CY + 1), RIM); p.rect((CX, CY, CX + 19, CY), YEL)  # the long nose

def shaking_face(p):
    face(p); eyes(p, 'wide'); mouth(p, 'O')
    for s in (-1, 1):
        for y in (CY - 6, CY, CY + 6): p.line([(CX + 17 * s, y - 2), (CX + 19 * s, y + 2)], RIM, 2)

def head_shaking_horizontally(p):
    face(p, cx=CX - 1); eyes(p, 'dot', cx=CX - 1); mouth(p, 'flat', cx=CX - 1)
    for s in (-1, 1): p.arc((CX + 15 * s - 3, CY - 6, CX + 15 * s + 3, CY + 6), 90 - 90 * s, 270 - 90 * s, GREY)

def head_shaking_vertically(p):
    face(p, cy=CY + 1); eyes(p, 'dot', cy=CY + 1); mouth(p, 'smile', cy=CY + 1)
    for s in (-1, 1): p.arc((CX - 6, CY + 15 * s - 3, CX + 6, CY + 15 * s + 3), 180 if s < 0 else 0, 360 if s < 0 else 180, GREY)

def relieved_face(p): face(p); eyes(p, 'closed'); mouth(p, 'slight'); blush(p)

def pensive_face(p):
    face(p); eyes(p, 'closed'); mouth(p, 'frown')
    for s in (-1, 1): p.line([(CX + 4 * s, CY - 9), (CX + 9 * s, CY - 11)], INK, 2)

def sleepy_face(p): face(p); eyes(p, 'closed'); mouth(p, 'flat'); tear(p, CX + 3, CY + 2, TEAR)

def drooling_face(p): face(p); eyes(p, 'closed'); mouth(p, 'smile'); tear(p, CX - 6, CY + 12, TEAR)

def sleeping_face(p):
    face(p); eyes(p, 'closed'); mouth(p, 'o')
    for (x, y, s) in ((CX + 14, CY - 10, 3), (CX + 19, CY - 15, 2)): p.line([(x - s, y - s), (x + s, y - s), (x - s, y + s), (x + s, y + s)], BLU, 2)

def face_with_bags_under_eyes(p):
    face(p); eyes(p, 'dot'); mouth(p, 'flat')
    for s in (-1, 1): p.arc((CX + 6 * s - 3, CY - 2, CX + 6 * s + 3, CY + 3), 20, 160, PUR)

def face_with_medical_mask(p):
    face(p); eyes(p, 'dot'); p.rrect((CX - 9, CY + 1, CX + 9, CY + 12), WHT, 3)
    for s in (-1, 1): p.line([(CX + 9 * s, CY + 3), (CX + 14 * s, CY - 1)], WHT)
    p.line([(CX - 6, CY + 6), (CX + 6, CY + 6)], GREY)

def face_with_thermometer(p):
    face(p); eyes(p, 'sad'); mouth(p, 'frown'); p.line([(CX - 4, CY + 7), (CX - 14, CY + 13)], WHT, 2); p.ell((CX - 16, CY + 12, CX - 13, CY + 15), RED)

def face_with_head_bandage(p):
    face(p); eyes(p, 'sad'); mouth(p, 'frown'); p.d.chord((CX - R, CY - R, CX + R, CY + R), 180, 360, fill=rgb(WHT))
    p.rect((CX - R, CY - 8, CX + R, CY - 6), YEL); p.rect((CX + 4, CY - 14, CX + 8, CY - 10), RED)
    eyes(p, 'sad')

def nauseated_face(p): face(p, SICK, '#5fa040'); eyes(p, 'closed'); mouth(p, 'wavy')

def face_vomiting(p):
    face(p); eyes(p, 'x'); p.ell((CX - 6, CY + 3, CX + 6, CY + 10), MOUTH)
    p.poly([(CX - 6, CY + 8), (CX + 6, CY + 8), (CX + 9, CY + 18), (CX - 9, CY + 18)], GRN)

def sneezing_face(p):
    face(p); eyes(p, 'squint'); mouth(p, 'O'); p.rrect((CX + 6, CY + 2, CX + 16, CY + 10), WHT, 3)

def hot_face(p):
    face(p, HOT, '#c43a20'); eyes(p, 'dot'); mouth(p, 'tongue')
    for x in (CX - 8, CX + 9): tear(p, x, CY - 10, TEAR)

def cold_face(p):
    face(p, COLD, '#4f8fc8'); eyes(p, 'dot'); mouth(p, 'grimace')
    for x in (CX - 11, CX - 7, CX + 7, CX + 11): p.poly([(x - 1, CY + R - 3), (x + 1, CY + R - 3), (x, CY + R + 1)], WHT)

def woozy_face(p):
    face(p); eye(p, 'flat', CX - 6, CY - 4, -1); eye(p, 'closed', CX + 6, CY - 4, 1); mouth(p, 'wavy'); blush(p)

def face_with_crossed_out_eyes(p): face(p); eyes(p, 'x'); mouth(p, 'O')

def face_with_spiral_eyes(p): face(p); eyes(p, 'spiral'); mouth(p, 'wavy')

def exploding_head(p):
    face(p, cy=CY + 4, r=13); eyes(p, 'wide', cy=CY + 4); mouth(p, 'O', cy=CY + 3)
    p.rect((CX - 10, CY - 8, CX + 10, CY - 6), BG)
    for (x, y, r) in ((CX - 8, CY - 12, 5), (CX + 2, CY - 14, 6), (CX + 10, CY - 11, 5)): p.ell((x - r, y - r, x + r, y + r), GREY)
    p.ell((CX - 3, CY - 13, CX + 5, CY - 7), FIRE)

def cowboy_hat_face(p):
    face(p, cy=CY + 3, r=13); eyes(p, 'dot', cy=CY + 4); mouth(p, 'grin', cy=CY + 3)
    p.ell((CX - 20, CY - 9, CX + 20, CY - 3), BRN); p.rrect((CX - 9, CY - 17, CX + 9, CY - 6), BRN, 3)
    p.rect((CX - 9, CY - 9, CX + 9, CY - 8), RED)

def partying_face(p):
    face(p, cy=CY + 2, r=14); eyes(p, 'happy', cy=CY + 2); mouth(p, 'smile', cy=CY + 2)
    p.poly([(CX + 2, CY - 9), (CX + 12, CY - 17), (CX + 13, CY - 5)], PUR); p.dot(CX + 12, CY - 17, YEL)
    p.line([(CX - 2, CY + 9), (CX - 12, CY + 13)], FIRE, 2)
    for (x, y, c) in ((CX - 18, CY - 12, RED), (CX - 14, CY - 16, BLU), (CX + 18, CY + 6, GRN), (CX - 19, CY + 2, FIRE)): p.rect((x, y, x + 1, y + 1), c)

def disguised_face(p):
    face(p); eyes(p, 'dot'); mouth(p, 'smile')
    for s in (-1, 1): p.d.ellipse((CX + 6 * s - 4, CY - 8, CX + 6 * s + 4, CY), outline=rgb(INK), width=1)
    p.ell((CX - 3, CY - 1, CX + 3, CY + 5), '#f2a07a'); p.rect((CX - 7, CY + 4, CX + 7, CY + 6), INK)  # nose and moustache

def smiling_face_with_sunglasses(p):
    face(p); mouth(p, 'smile')
    for s in (-1, 1): p.chord((CX + 7 * s - 6, CY - 10, CX + 7 * s + 6, CY + 2), 0, 180, INK)
    p.rect((CX - 13, CY - 5, CX + 13, CY - 4), INK)

def nerd_face(p):
    face(p); mouth(p, 'grin')
    for s in (-1, 1): p.ell((CX + 6 * s - 5, CY - 9, CX + 6 * s + 5, CY + 1), INK); p.ell((CX + 6 * s - 3, CY - 7, CX + 6 * s + 3, CY - 1), WHT); p.ell((CX + 6 * s - 1, CY - 5, CX + 6 * s + 1, CY - 3), INK)
    p.rect((CX - 1, CY - 2, CX + 1, CY + 5), WHT)                        # buck teeth

def face_with_monocle(p):
    face(p); eye(p, 'dot', CX - 6, CY - 4, -1); mouth(p, 'flat')
    p.d.ellipse((CX + 1, CY - 10, CX + 11, CY), outline=rgb(INK), width=2); p.dot(CX + 6, CY - 5, INK)
    p.line([(CX + 10, CY - 1), (CX + 13, CY + 12)], INK)

def confused_face(p): face(p); eyes(p, 'dot'); mouth(p, 'diag')

def face_with_diagonal_mouth(p): face(p); eyes(p, 'dot'); p.line([(CX - 7, CY + 9), (CX + 7, CY + 4)], INK, 2)

def worried_face(p): face(p); eyes(p, 'worried'); mouth(p, 'frown')

def frowning_face(p): face(p); eyes(p, 'dot'); mouth(p, 'frown')

def flushed_face(p): face(p); eyes(p, 'wide'); mouth(p, 'o'); blush(p)

def distorted_face(p):
    face(p); eye(p, 'wide', CX - 6, CY - 6, -1); eye(p, 'dot', CX + 7, CY - 1, 1)
    p.line([(CX - 8, CY + 4), (CX - 2, CY + 10), (CX + 4, CY + 6), (CX + 9, CY + 11)], INK, 2)

def face_holding_back_tears(p):
    face(p); eyes(p, 'plead'); mouth(p, 'frown')
    for s in (-1, 1): p.arc((CX + 6 * s - 3, CY - 2, CX + 6 * s + 3, CY + 2), 20, 160, TEAR)

def anxious_face_with_sweat(p): face(p); eyes(p, 'worried'); mouth(p, 'sadopen'); tear(p, CX + 11, CY - 9)

def sad_but_relieved_face(p): face(p); eyes(p, 'sad'); mouth(p, 'sadopen'); tear(p, CX + 11, CY - 9)

def crying_face(p): face(p); eyes(p, 'sad'); mouth(p, 'frown'); tear(p, CX + 7, CY + 3)

def loudly_crying_face(p):
    face(p); eyes(p, 'closed'); mouth(p, 'scream')
    for s in (-1, 1): p.rect((CX + 6 * s - 1, CY - 2, CX + 6 * s + 1, CY + R), TEAR)

def face_screaming_in_fear(p):
    face(p, '#a9c4f0', '#6f86b8'); eyes(p, 'wide'); mouth(p, 'scream')
    for s in (-1, 1): hand(p, CX + 13 * s - (8 if s > 0 else 0) + (0 if s > 0 else 0), CY + 2, 8, 10)

def confounded_face(p): face(p); eyes(p, 'squint'); mouth(p, 'wavy')

def persevering_face(p): face(p); eyes(p, 'squint'); mouth(p, 'frown')

def disappointed_face(p): face(p); eyes(p, 'closed'); mouth(p, 'frown')

def downcast_face_with_sweat(p): face(p); eyes(p, 'closed'); mouth(p, 'frown'); tear(p, CX - 11, CY - 9)

def weary_face(p): face(p); eyes(p, 'squint'); mouth(p, 'sadopen')

def tired_face(p): face(p); eyes(p, 'squint'); mouth(p, 'grimace')

def yawning_face(p): face(p); eyes(p, 'closed'); mouth(p, 'O'); hand(p, CX + 2, CY + 7, 9, 6)

def face_with_steam_from_nose(p):
    face(p); eyes(p, 'angry'); mouth(p, 'flat')
    for s in (-1, 1): p.ell((CX + 14 * s - 4, CY + 6, CX + 14 * s + 4, CY + 12), WHT)

def enraged_face(p): face(p, HOT, '#c43a20'); eyes(p, 'angry'); mouth(p, 'frown')

def angry_face(p): face(p); eyes(p, 'angry'); mouth(p, 'frown')

def face_with_symbols_on_mouth(p):
    face(p, HOT, '#c43a20'); eyes(p, 'angry'); p.rect((CX - 8, CY + 4, CX + 8, CY + 10), INK)
    for (x, c) in ((CX - 6, YEL), (CX - 2, WHT), (CX + 2, YEL), (CX + 6, WHT)): p.rect((x - 1, CY + 6, x, CY + 8), c)

def horned(p, happy):
    face(p, PUR, '#5e3596'); p.poly([(CX - 13, CY - 7), (CX - 15, CY - 17), (CX - 7, CY - 13)], PUR)
    p.poly([(CX + 13, CY - 7), (CX + 15, CY - 17), (CX + 7, CY - 13)], PUR)
    eyes(p, 'angry', c=INK); mouth(p, 'grin' if happy else 'frown')

def smiling_face_with_horns(p): horned(p, True)

def angry_face_with_horns(p): horned(p, False)


# ---- skulls, monsters and the rest of the faces -------------------------------------------------------------------

def skull(p):
    p.ell((CX - 12, CY - 15, CX + 12, CY + 7), WHT); p.rect((CX - 7, CY + 4, CX + 7, CY + 13), WHT)
    for s in (-1, 1): p.ell((CX + 5 * s - 4, CY - 6, CX + 5 * s + 4, CY + 2), INK)
    p.poly([(CX, CY + 2), (CX - 2, CY + 6), (CX + 2, CY + 6)], INK)
    for x in (CX - 4, CX, CX + 4): p.line([(x, CY + 9), (x, CY + 13)], INK)

def skull_and_crossbones(p):
    for (a, b) in (((CX - 16, CY - 2), (CX + 16, CY + 16)), ((CX - 16, CY + 16), (CX + 16, CY - 2))):
        p.line([a, b], WHT, 3)
        for (x, y) in (a, b): p.ell((x - 2, y - 2, x + 2, y + 2), WHT)
    p.ell((CX - 10, CY - 16, CX + 10, CY + 3), WHT); p.rect((CX - 6, CY, CX + 6, CY + 7), WHT)
    for s in (-1, 1): p.ell((CX + 4 * s - 3, CY - 9, CX + 4 * s + 3, CY - 3), INK)
    p.dot(CX, CY - 1, INK)

def pile_of_poo(p):
    for (y, w) in ((CY + 6, 15), (CY - 1, 11), (CY - 7, 7)): p.ell((CX - w, y - 5, CX + w, y + 6), BRN)
    p.poly([(CX - 3, CY - 11), (CX + 3, CY - 18), (CX + 3, CY - 10)], BRN)
    for s in (-1, 1): p.ell((CX + 5 * s - 2, CY - 3, CX + 5 * s + 2, CY + 2), WHT); p.dot(CX + 5 * s, CY, INK)
    p.chord((CX - 6, CY + 2, CX + 6, CY + 10), 0, 180, INK)

def clown_face(p):
    face(p, WHT, GREY); eyes(p, 'dot'); mouth(p, 'grin')
    for s in (-1, 1): p.ell((CX + 15 * s - 6, CY - 14, CX + 15 * s + 6, CY - 2), BLU)
    p.ell((CX - 3, CY - 2, CX + 3, CY + 4), RED)
    for s in (-1, 1): p.line([(CX + 6 * s, CY - 11), (CX + 6 * s, CY - 9)], BLU, 2)

def ogre(p):
    face(p, '#d9352a', '#8a1f18'); eyes(p, 'angry', c=YEL)
    for s in (-1, 1): p.poly([(CX + 9 * s, CY - 12), (CX + 13 * s, CY - 20), (CX + 13 * s, CY - 9)], WHT)
    p.chord((CX - 9, CY + 1, CX + 9, CY + 13), 0, 180, INK)
    for s in (-1, 1): p.poly([(CX + 6 * s, CY + 7), (CX + 4 * s, CY + 12), (CX + 8 * s, CY + 12)], WHT)

def goblin(p):
    face(p, '#d9352a', '#8a1f18'); eyes(p, 'angry', c=INK)
    p.poly([(CX - 1, CY - 2), (CX + 1, CY - 2), (CX + 5, CY + 12), (CX + 2, CY + 13)], '#ff6f5e')  # the long nose
    for s in (-1, 1): p.line([(CX + 4 * s, CY - 11), (CX + 10 * s, CY - 9)], WHT, 2)
    p.line([(CX - 9, CY + 8), (CX - 3, CY + 10)], WHT, 2)

def ghost(p):
    p.ell((CX - 11, CY - 16, CX + 11, CY + 6), WHT); p.rect((CX - 11, CY - 5, CX + 11, CY + 12), WHT)
    for x in (CX - 11, CX - 4, CX + 3): p.poly([(x, CY + 12), (x + 4, CY + 17), (x + 8, CY + 12)], WHT)
    p.ell((CX - 7, CY - 8, CX - 3, CY - 2), INK); p.ell((CX + 3, CY - 8, CX + 7, CY - 2), INK); p.ell((CX - 2, CY, CX + 2, CY + 5), INK)
    hand(p, CX + 10, CY - 2, 6, 5, WHT, GREY)

def alien(p):
    p.ell((CX - 12, CY - 16, CX + 12, CY + 8), '#9fb0c8'); p.poly([(CX - 9, CY + 2), (CX + 9, CY + 2), (CX, CY + 16)], '#9fb0c8')
    for s in (-1, 1): p.poly([(CX + 2 * s, CY - 2), (CX + 10 * s, CY - 8), (CX + 9 * s, CY + 1)], INK)
    p.line([(CX - 2, CY + 8), (CX + 2, CY + 8)], INK)

def alien_monster(p):
    rows = ['  X     X  ', '   X   X   ', '  XXXXXXX  ', ' XX XXX XX ', 'XXXXXXXXXXX', 'X XXXXXXX X', 'X X     X X', '   XX XX   ']
    for r, row in enumerate(rows):                                       # a blocky space invader
        for c, ch in enumerate(row):
            if ch == 'X': p.rect((CX - 16 + c * 3, CY - 12 + r * 3, CX - 14 + c * 3, CY - 10 + r * 3), PUR)

def robot(p):
    p.line([(CX, CY - 12), (CX, CY - 17)], GREY); p.ell((CX - 2, CY - 19, CX + 2, CY - 15), RED)
    p.rrect((CX - 13, CY - 12, CX + 13, CY + 12), '#a9b4c6', 4); p.rect((CX - 16, CY - 3, CX - 13, CY + 3), GREY); p.rect((CX + 13, CY - 3, CX + 16, CY + 3), GREY)
    for s in (-1, 1): p.ell((CX + 6 * s - 3, CY - 7, CX + 6 * s + 3, CY - 1), TEAR)
    p.rect((CX - 8, CY + 4, CX + 8, CY + 8), INK)
    for x in (CX - 4, CX, CX + 4): p.line([(x, CY + 4), (x, CY + 8)], '#a9b4c6')


# ---- cats and monkeys ----------------------------------------------------------------------------------------------

CAT, CATRIM = '#ffb347', '#d4782a'

def cat(p, e, m, right=None, extra=None):
    for s in (-1, 1): p.poly([(CX + 13 * s, CY - 4), (CX + 13 * s, CY - 18), (CX + 4 * s, CY - 11)], CATRIM)
    face(p, CAT, CATRIM, cy=CY + 1, r=14); eyes(p, e, right, cy=CY + 1); mouth(p, m, cy=CY)
    for s in (-1, 1):                                                    # whiskers
        for dy in (0, 3): p.line([(CX + 10 * s, CY + 4 + dy), (CX + 16 * s, CY + 3 + 2 * dy)], INK)
    if extra: extra(p)

def grinning_cat(p): cat(p, 'big', 'grin')
def grinning_cat_with_smiling_eyes(p): cat(p, 'happy', 'grin')
def cat_with_tears_of_joy(p): cat(p, 'happy', 'laugh', extra=lambda p: (tear(p, CX - 12, CY - 1), tear(p, CX + 12, CY - 1)))
def smiling_cat_with_heart_eyes(p): cat(p, 'heart', 'smile')
def cat_with_wry_smile(p): cat(p, 'flat', 'smirk')
def kissing_cat(p): cat(p, 'closed', 'kiss')
def weary_cat(p): cat(p, 'squint', 'O')
def crying_cat(p): cat(p, 'sad', 'frown', extra=lambda p: tear(p, CX + 7, CY + 4))
def pouting_cat(p): cat(p, 'angry', 'frown')

MONK, MONKFACE = '#8a5a2b', '#f2c79a'

def monkey(p, cover):
    p.ell((CX - 17, CY - 7, CX - 9, CY + 3), MONK); p.ell((CX + 9, CY - 7, CX + 17, CY + 3), MONK)  # ears
    p.ell((CX - 12, CY - 15, CX + 12, CY + 13), MONK); p.ell((CX - 9, CY - 8, CX + 9, CY + 11), MONKFACE)
    eyes(p, 'dot', cy=CY - 1); p.arc((CX - 5, CY + 1, CX + 5, CY + 8), 25, 155)
    if cover == 'eyes': hand(p, CX - 12, CY - 8, 10, 7, MONK, INK); hand(p, CX + 2, CY - 8, 10, 7, MONK, INK)
    if cover == 'ears':
        for x0 in (CX - 20, CX + 12): hand(p, x0, CY - 8, 8, 11, MONK, INK)
    if cover == 'mouth': hand(p, CX - 7, CY + 3, 14, 7, MONK, INK)

def see_no_evil_monkey(p): monkey(p, 'eyes')
def hear_no_evil_monkey(p): monkey(p, 'ears')
def speak_no_evil_monkey(p): monkey(p, 'mouth')


# ---- hearts ---------------------------------------------------------------------------------------------------------

def big_heart(p, c, cx=CX, cy=CY, s=12):
    heart(p, cx, cy - 2, s, c)

def love_letter(p):
    p.rect((CX - 15, CY - 9, CX + 15, CY + 11), WHT); p.line([(CX - 15, CY - 9), (CX, CY + 2), (CX + 15, CY - 9)], GREY)
    heart(p, CX, CY + 1, 4, RED)

def heart_with_arrow(p):
    big_heart(p, RED); p.line([(CX - 18, CY + 10), (CX + 17, CY - 12)], BRN, 2)
    p.poly([(CX + 19, CY - 14), (CX + 13, CY - 13), (CX + 17, CY - 9)], GREY); p.line([(CX - 18, CY + 10), (CX - 21, CY + 9)], WHT, 2)

def heart_with_ribbon(p):
    big_heart(p, TONGUE); p.rect((CX - 2, CY - 13, CX + 2, CY + 11), YEL); p.rect((CX - 13, CY - 4, CX + 13, CY - 1), YEL)
    p.poly([(CX, CY - 12), (CX - 7, CY - 17), (CX - 7, CY - 9)], YEL); p.poly([(CX, CY - 12), (CX + 7, CY - 17), (CX + 7, CY - 9)], YEL)

def sparkling_heart(p):
    big_heart(p, TONGUE)
    for (x, y, r) in ((CX - 16, CY - 12, 3), (CX + 17, CY - 8, 4), (CX + 14, CY + 12, 3)): star(p, x, y, r, YEL)

def growing_heart(p):
    big_heart(p, TONGUE, s=14); big_heart(p, '#ffb3cc', s=9); big_heart(p, TONGUE, s=5)

def beating_heart(p):
    big_heart(p, TONGUE, s=11)
    for s in (-1, 1):
        for dy in (-6, 0, 6): p.line([(CX + 16 * s, CY + dy), (CX + 19 * s, CY + dy)], TONGUE)

def revolving_hearts(p):
    p.d.ellipse((CX - 18, CY - 8, CX + 18, CY + 10), outline=rgb('#ffb3cc'), width=1)
    heart(p, CX - 9, CY - 4, 6, TONGUE); heart(p, CX + 10, CY + 4, 5, TONGUE)

def two_hearts(p): heart(p, CX - 6, CY - 2, 9, TONGUE); heart(p, CX + 10, CY + 6, 6, TONGUE)

def heart_decoration(p):
    p.rrect((CX - 15, CY - 15, CX + 15, CY + 15), PUR, 4); heart(p, CX, CY - 2, 9, WHT)

def heart_exclamation(p):
    heart(p, CX, CY - 7, 11, RED); p.ell((CX - 4, CY + 9, CX + 4, CY + 17), RED)

def broken_heart(p):
    big_heart(p, RED); p.poly([(CX - 1, CY - 14), (CX + 3, CY - 6), (CX - 3, CY + 1), (CX + 2, CY + 8), (CX, CY + 12), (CX - 4, CY + 7), (CX + 1, CY + 1), (CX - 4, CY - 6)], BG)

def heart_on_fire(p):
    for (x, h) in ((CX - 8, 14), (CX, 18), (CX + 8, 14)): p.poly([(x - 6, CY), (x, CY - h), (x + 6, CY)], ORG)
    p.poly([(CX - 3, CY - 2), (CX, CY - 12), (CX + 3, CY - 2)], YEL)
    heart(p, CX, CY + 4, 10, RED)

def mending_heart(p):
    big_heart(p, RED); p.poly([(CX - 12, CY - 3), (CX + 10, CY - 9), (CX + 12, CY - 4), (CX - 10, CY + 2)], WHT)
    for x in (CX - 3, CX + 1): p.dot(x, CY - 3, GREY)

def colour_heart(c):
    def f(p): big_heart(p, c)
    return f


# ---- the other signs ------------------------------------------------------------------------------------------------

def kiss_mark(p):
    p.ell((CX - 15, CY - 8, CX + 1, CY + 6), RED); p.ell((CX - 1, CY - 8, CX + 15, CY + 6), RED)
    p.ell((CX - 14, CY - 2, CX + 14, CY + 12), RED); p.line([(CX - 14, CY + 2), (CX + 14, CY + 2)], MOUTH, 2)

def hundred_points(p):
    for (x, w) in ((CX - 16, 3), (CX - 8, 0), (CX + 4, 0)):
        if w: p.rect((x + 2, CY - 12, x + 4, CY + 6), RED)
        else: p.d.ellipse((x, CY - 12, x + 9, CY + 6), outline=rgb(RED), width=3)
    p.line([(CX - 17, CY + 10), (CX + 15, CY + 9)], RED, 2); p.line([(CX - 15, CY + 14), (CX + 13, CY + 13)], RED, 2)

def anger_symbol(p):
    for (sx, sy) in ((-1, -1), (1, -1), (-1, 1), (1, 1)):                # four curved corners
        x0, y0 = CX + 3 * sx, CY + 3 * sy
        p.line([(x0 + 10 * sx, y0), (x0 + 4 * sx, y0), (x0, y0 + 4 * sy), (x0, y0 + 10 * sy)], RED, 3)

def fight_cloud(p):
    for (x, y, r) in ((CX - 9, CY + 2, 9), (CX + 9, CY + 2, 9), (CX, CY - 5, 10), (CX, CY + 7, 9)): p.ell((x - r, y - r, x + r, y + r), '#e6d6b8')
    for (x, y) in ((CX - 8, CY - 4), (CX + 7, CY + 5)): star(p, x, y, 4, YEL)
    p.line([(CX - 3, CY + 3), (CX + 2, CY - 2)], INK, 2); p.line([(CX + 12, CY - 9), (CX + 17, CY - 12)], INK, 2)

def collision(p):
    pts = []
    for k in range(16):
        a = math.radians(k * 22.5); r = 17 if k % 2 == 0 else 8
        pts.append((CX + r * math.cos(a), CY + r * math.sin(a)))
    p.poly(pts, ORG)
    pts = [(CX + (9 if k % 2 == 0 else 4) * math.cos(math.radians(k * 22.5 + 11)), CY + (9 if k % 2 == 0 else 4) * math.sin(math.radians(k * 22.5 + 11))) for k in range(16)]
    p.poly(pts, YEL)

def dizzy(p):
    star(p, CX + 8, CY - 6, 9, YEL); p.arc((CX - 18, CY - 8, CX + 8, CY + 16), 100, 250, ORG, 2); p.arc((CX - 12, CY - 2, CX + 4, CY + 14), 110, 240, ORG, 2)

def sweat_droplets(p):
    for (x, y) in ((CX - 7, CY - 4), (CX + 6, CY - 10), (CX + 5, CY + 6)):
        p.poly([(x + 6, y - 8), (x - 4, y), (x + 2, y + 4)], TEAR); p.ell((x - 5, y - 3, x + 3, y + 5), TEAR)

def dashing_away(p):
    for (x, y, r) in ((CX - 12, CY + 2, 6), (CX - 2, CY - 2, 7), (CX + 9, CY - 6, 8)): p.ell((x - r, y - r, x + r, y + r), WHT)
    for y in (CY + 6, CY + 10): p.line([(CX - 20, y), (CX - 6, y)], WHT, 2)

def hole(p): p.ell((CX - 17, CY - 6, CX + 17, CY + 8), INK)

def bubble(p, c=WHT, tail='left'):
    p.rrect((CX - 17, CY - 13, CX + 17, CY + 7), c, 6)
    if tail == 'left': p.poly([(CX - 10, CY + 6), (CX - 14, CY + 15), (CX - 3, CY + 6)], c)
    else: p.poly([(CX + 10, CY + 6), (CX + 14, CY + 15), (CX + 3, CY + 6)], c)

def speech_balloon(p):
    bubble(p, tail='left')
    for x in (CX - 8, CX, CX + 8): p.ell((x - 2, CY - 5, x + 2, CY - 1), GREY)

def eye_in_speech_bubble(p):
    bubble(p, WHT, 'left'); p.ell((CX - 11, CY - 9, CX + 11, CY + 3), INK); p.ell((CX - 9, CY - 7, CX + 9, CY + 1), WHT)
    p.ell((CX - 4, CY - 7, CX + 4, CY + 1), BLU); p.ell((CX - 2, CY - 5, CX + 2, CY - 1), INK)

def left_speech_bubble(p): bubble(p, WHT, 'left'); p.line([(CX - 10, CY - 4), (CX + 10, CY - 4)], GREY, 2)

def right_anger_bubble(p):
    pts = []
    for k in range(20):                                                  # a spiky bubble
        a = 2 * math.pi * k / 20; r = 17 if k % 2 == 0 else 13
        pts.append((CX + r * math.cos(a), CY - 3 + r * 0.75 * math.sin(a)))
    p.poly(pts, WHT); p.poly([(CX + 6, CY + 7), (CX + 14, CY + 16), (CX + 12, CY + 6)], WHT)
    for (sx, sy) in ((-1, -1), (1, -1), (-1, 1), (1, 1)): p.line([(CX + 6 * sx, CY - 3 + 2 * sy), (CX + 2 * sx, CY - 3 + 2 * sy), (CX + 2 * sx, CY - 3 + 5 * sy)], RED, 2)

def thought_balloon(p):
    for (x, y, r) in ((CX - 8, CY - 6, 9), (CX + 6, CY - 8, 9), (CX + 12, CY - 2, 7), (CX - 12, CY, 7), (CX, CY - 1, 9)): p.ell((x - r, y - r, x + r, y + r), WHT)
    for (x, y, r) in ((CX - 14, CY + 10, 3), (CX - 18, CY + 15, 2)): p.ell((x - r, y - r, x + r, y + r), WHT)

def zzz(p):
    for (x, y, s) in ((CX - 12, CY + 6, 6), (CX + 1, CY - 2, 5), (CX + 12, CY - 10, 4)):
        p.line([(x - s, y - s), (x + s, y - s), (x - s, y + s), (x + s, y + s)], BLU, 3)


# ---- hands --------------------------------------------------------------------------------------------------------
# A hand is a set of parts (round-ended fingers, the palm…), drawn first all a pixel larger in the rim colour, then all
# in the hand's own colour, so they join into one outlined shape; the lines between fingers and the nails come last.

NAIL = '#ffe9a8'
TIPS = {'i': (19, 5), 'm': (23, 3), 'r': (27, 5), 'p': (31, 9)}         # where each finger's tip is, straight up
BASE = 19                                                               # where the fingers leave the palm


class Hand:
    def __init__(self): self.parts, self.marks = [], []
    def cap(self, a, b, w=3): self.parts.append(('cap', a, b, w)); return self
    def box(self, box, r=3): self.parts.append(('box', box, r)); return self
    def oval(self, box): self.parts.append(('oval', box)); return self
    def mark(self, pts, c=RIM, w=1): self.marks.append((pts, c, w)); return self
    def nail(self, x, y): self.marks.append(([(x - 1, y), (x + 1, y)], NAIL, 1)); return self
    def finger(self, f, length=1.0, angle=0):
        """One of i, m, r, p: straight up (length 1), shorter, or turned by angle degrees (clockwise)."""
        x, tip = TIPS[f]; l = (BASE - tip) * length; a = math.radians(angle)
        return self.cap((x, BASE + 1), (x + l * math.sin(a), BASE - l * math.cos(a)))
    def thumb(self, kind='out'):
        if kind == 'out': return self.cap((17, 27), (10, 18), 4)
        if kind == 'up': return self.cap((17, 26), (14, 14), 4)
        if kind == 'across': return self.cap((16, 25), (27, 22), 4)
        if kind == 'in': return self.cap((17, 27), (15, 21), 4)
        return self
    def palm(self): return self.box((16, 17, 33, 32), 4)
    def draw(self, p, col=YEL, rim=RIM):
        for grow, c in ((1, rim), (0, col)):
            for part in self.parts:
                if part[0] == 'cap':
                    _, a, b, w = part; ww = w + 2 * grow; r = (ww - 1) / 2
                    p.line([a, b], c, ww)
                    for (x, y) in (a, b): p.ell((x - r, y - r, x + r, y + r), c)
                elif part[0] == 'box':
                    _, (x0, y0, x1, y1), r = part; p.rrect((x0 - grow, y0 - grow, x1 + grow, y1 + grow), c, r)
                else:
                    _, (x0, y0, x1, y1) = part; p.ell((x0 - grow, y0 - grow, x1 + grow, y1 + grow), c)
        for pts, c, w in self.marks: p.line(pts, c if c != RIM else rim, w)


def open_palm(spread=0, back=False, together=False):
    h = Hand().palm()
    for f, a in (('i', -2 * spread), ('m', 0), ('r', spread), ('p', 2 * spread)): h.finger(f, angle=a)
    h.thumb('out')
    if back:
        for f in 'imrp': x, tip = TIPS[f]; h.nail(x, tip + 1 if not spread else tip + 2)
    else: h.mark([(20, 27), (25, 29), (30, 26)])                          # a crease of the palm
    return h


def motion(p, side, ys=(10, 18, 26), c=GREY):
    for y in ys: p.line([(24 + 19 * side, y), (24 + 22 * side, y - 2)], c, 2)


def waving_hand(p):
    open_palm(4).draw(p); p.turn = 20
    for (a, b) in (((4, 10), (7, 4)), ((2, 18), (5, 12)), ((40, 4), (44, 9)), ((42, 12), (46, 17))): p.after.append(([a, b], GREY, 2))
def raised_back_of_hand(p): open_palm(back=True).draw(p)
def hand_with_fingers_splayed(p): open_palm(9).draw(p)
def raised_hand(p): open_palm().draw(p)

def vulcan_salute(p):
    h = Hand().palm().finger('i', angle=-6).finger('m', angle=-6).finger('r', angle=8).finger('p', angle=8).thumb('out')
    h.draw(p)

def rightwards_hand(p): open_palm().draw(p); p.turn = -90
def leftwards_hand(p): open_palm().draw(p); p.mirror = True; p.turn = 90
def palm_down_hand(p): open_palm(back=True).draw(p); p.turn = -90
def palm_up_hand(p): open_palm().draw(p); p.flip = True; p.turn = 90

def pushing(p, side):
    open_palm().draw(p); p.turn = -90 * side
    if side < 0: p.mirror = True
    for y in (10, 18, 26): p.after.append(([(1 if side > 0 else 41, y), (6 if side > 0 else 46, y)], GREY, 2))

def leftwards_pushing_hand(p): pushing(p, -1)
def rightwards_pushing_hand(p): pushing(p, 1)

def curled(h, fingers):
    for f in fingers: h.finger(f, 0.25)
    return h

def ok_hand(p):
    h = Hand().palm().finger('m').finger('r').finger('p')
    h.cap((19, 20), (13, 12), 3).cap((17, 27), (11, 15), 4)              # index and thumb meet…
    h.draw(p); p.d.ellipse((10, 10, 17, 19), fill=rgb(BG))               # …round a hole
    p.d.ellipse((9, 9, 18, 20), outline=rgb(RIM))

def pinched_fingers(p):
    h = Hand().box((17, 20, 31, 34), 4)
    for (x0, x1) in ((18, 22), (21, 23), (25, 24), (29, 26)): h.cap((x0, 21), (x1, 4), 3)  # all the tips together
    h.cap((17, 28), (21, 6), 4).mark([(22, 5), (25, 5)])
    h.draw(p)

def pinching_hand(p):
    h = curled(Hand().palm(), 'mrp').cap((19, 20), (12, 9), 3).cap((17, 27), (10, 16), 4)
    h.draw(p); p.line([(10, 12), (12, 13)], BG)                          # the little gap between them

def victory_hand(p): curled(Hand().palm(), 'rp').finger('i', angle=-14).finger('m', angle=10).thumb('across').draw(p)

def crossed_fingers(p):
    curled(Hand().palm(), 'rp').finger('m', angle=-12).finger('i', angle=14).thumb('across').draw(p)

def hand_with_index_finger_and_thumb_crossed(p):
    h = curled(Hand().palm(), 'mrp').cap((19, 20), (16, 9), 3).cap((17, 27), (21, 11), 4)
    h.draw(p); heart(p, 19, 4, 3, RED)

def love_you_gesture(p): curled(Hand().palm(), 'mr').finger('i').finger('p').thumb('out').draw(p)
def sign_of_the_horns(p): curled(Hand().palm(), 'mr').finger('i').finger('p').thumb('across').draw(p)

def call_me_hand(p):
    curled(Hand().palm(), 'imr').finger('p', angle=30).thumb('out').draw(p); p.turn = -30

def fist_side():
    """A fist seen from the side, its curled fingers stacked on the right, the back of the hand to the left."""
    h = Hand().box((12, 15, 30, 32), 5)
    for y in (17, 21, 25, 29): h.cap((24, y), (32, y), 3)
    for y in (19, 23, 27): h.mark([(26, y), (33, y)])
    return h

def pointing(p, dirn):
    h = fist_side().cap((20, 17), (20, 2), 3).nail(20, 4)               # the index straight up, its nail showing
    h.draw(p); p.turn = {'up': 0, 'left': 90, 'down': 180, 'right': -90}[dirn]

def backhand_index_pointing_left(p): pointing(p, 'left')
def backhand_index_pointing_right(p): pointing(p, 'right')
def backhand_index_pointing_up(p): pointing(p, 'up')
def backhand_index_pointing_down(p): pointing(p, 'down')

def index_pointing_up(p): curled(Hand().palm(), 'mrp').finger('i').thumb('across').draw(p)

def index_pointing_at_the_viewer(p):
    h = Hand().box((12, 10, 36, 32), 6).oval((17, 12, 31, 26))
    for y in (27, 30): h.mark([(14, y), (34, y)])
    h.draw(p); p.ell((21, 16, 27, 22), NAIL)                             # the fingertip, nail and all, coming at you

def thumbs_up(p): fist_side().cap((15, 16), (15, 2), 5).draw(p)
def thumbs_down(p): fist_side().cap((15, 16), (15, 2), 5).draw(p); p.flip = True

def raised_fist(p):
    h = Hand().box((14, 14, 34, 33), 5)
    for x in (17, 22, 27, 31): h.cap((x, 16), (x, 11), 4)               # the knuckles on top
    h.cap((13, 24), (28, 22), 4)                                         # the thumb across
    for x in (20, 25, 29): h.mark([(x, 11), (x, 20)])
    h.draw(p)

def oncoming_fist(p):
    h = Hand().box((10, 8, 38, 30), 6)
    for y in (12, 17, 22): h.mark([(13, y), (35, y)])
    h.cap((9, 27), (30, 27), 5)
    h.draw(p)

def facing_fist(p, side):
    h = Hand().box((14, 10, 36, 28), 6)
    for x in (31, 27, 23): h.mark([(x, 11), (x, 20)])
    h.cap((16, 24), (32, 24), 4); h.draw(p)
    for y in (12, 19, 26): p.line([(2, y), (9, y)], GREY, 2)
    p.mirror = side < 0

def left_facing_fist(p): facing_fist(p, -1)
def right_facing_fist(p): facing_fist(p, 1)

def small_hand(dx, tilt):
    h = Hand().box((dx + 2, 17, dx + 14, 31), 4)
    for k in range(4): x = dx + 3 + k * 3; h.cap((x, 18), (x + tilt, 6 + (2 if k in (0, 3) else 0)), 3)
    return h.cap((dx + 2, 26), (dx - 3, 19), 3)

def clapping_hands(p):
    small_hand(8, 3).draw(p); h = small_hand(24, -3); h.draw(p)
    for (a, b) in (((22, 2), (22, 6)), ((18, 4), (16, 1)), ((26, 4), (28, 1))): p.line([a, b], YEL, 2)

def raising_hands(p):
    small_hand(2, -2).draw(p); small_hand(30, 2).draw(p)
    for x in (3, 12, 35, 44): p.line([(x, 3), (x, 0)], YEL, 2)

def heart_hands(p):
    p.line([(24, 31), (10, 16), (14, 6), (24, 12), (34, 6), (38, 16), (24, 31)], RIM, 7)  # two hands bent into a heart
    p.line([(24, 31), (10, 16), (14, 6), (24, 12), (34, 6), (38, 16), (24, 31)], YEL, 5)
    for (x, y) in ((10, 16), (14, 6), (24, 12), (34, 6), (38, 16), (24, 31)): p.ell((x - 2, y - 2, x + 2, y + 2), YEL)
    p.line([(24, 13), (24, 30)], RIM)

def open_hands(p):
    small_hand(2, -3).draw(p); small_hand(30, 3).draw(p)

def palms_up_together(p):
    for x0 in (6, 24):
        h = Hand().box((x0, 18, x0 + 17, 30), 6)
        for x in range(x0 + 2, x0 + 16, 4): h.cap((x, 18), (x, 12), 3)
        h.mark([(x0 + 3, 24), (x0 + 14, 26)]); h.draw(p)

def handshake(p):
    h = Hand().box((4, 14, 26, 28), 5).box((22, 12, 44, 26), 5)
    for y in (16, 20, 24): h.cap((18, y), (30, y), 3)
    h.cap((14, 14), (26, 10), 4)
    h.draw(p); p.rect((0, 16, 4, 26), BLU); p.rect((44, 14, 47, 24), RED)  # the two sleeves

def folded_hands(p):
    h = Hand().cap((24, 4), (24, 26), 9).box((15, 18, 33, 33), 4)
    h.draw(p); p.line([(24, 2), (24, 33)], RIM)
    for y in (10, 14): p.line([(20, y), (28, y)], RIM)
    for (x, y) in ((10, 6), (38, 6), (8, 14), (40, 14)): p.line([(x, y), (x + (2 if x < 24 else -2), y - 2)], YEL, 2)


# ---- symbols ------------------------------------------------------------------------------------------------------
# Most symbols are a sign on a rounded tile, as emojis show them. Letters, digits and the signs that are characters
# (arrows, the zodiac, religious signs…) come from fonts on the system, made into pixels at the size that fits:
# DejaVu Sans, FreeFont and, for the Japanese buttons, WenQuanYi Zen Hei. Pictures (people, suitcases, the media
# buttons, shapes…) are drawn here.

FONTS = {'bold': '/usr/share/fonts/truetype/dejavu/DejaVuSans-Bold.ttf', 'sans': '/usr/share/fonts/truetype/dejavu/DejaVuSans.ttf',
         'free': '/usr/share/fonts/truetype/freefont/FreeSansBold.ttf', 'serif': '/usr/share/fonts/truetype/freefont/FreeSerifBold.ttf',
         'freer': '/usr/share/fonts/truetype/freefont/FreeSans.ttf', 'dserif': '/usr/share/fonts/truetype/dejavu/DejaVuSerif-Bold.ttf',
         'cjk': '/usr/share/fonts/truetype/wqy/wqy-zenhei.ttc'}
TBLUE, TPURP, TGREY, TRED, TORG, TGREEN, BLACK = '#3a7bd5', '#8e5bd0', '#8d96a8', '#e8283c', '#ff8c2b', '#3fae4a', '#1d1d24'
GOLD = '#d9a400'
TILE = (8, 2, 39, 33)


def glyph(p, text, c, box=(12, 6, 35, 29), font='bold'):
    """The text in the font, as large as fits the box, centred in it, in one colour."""
    x0, y0, x1, y1 = box; bw, bh = x1 - x0 + 1, y1 - y0 + 1
    for size in range(64, 4, -1):
        f = ImageFont.truetype(FONTS[font], size)
        m = Image.new('L', (220, 140), 0); ImageDraw.Draw(m).text((30, 20), text, font=f, fill=255)
        m = m.point(lambda v: 255 if v >= 128 else 0)
        bb = m.getbbox()
        if bb and bb[2] - bb[0] <= bw and bb[3] - bb[1] <= bh: break
    m = m.crop(bb)
    p.im.paste(Image.new('RGBA', m.size, rgb(c)), (x0 + (bw - m.width) // 2, y0 + (bh - m.height) // 2), m)


def tile(p, c=TBLUE, box=TILE, r=5): p.rrect(box, c, r)

def tiled(text, c=TBLUE, font='bold', fg=WHT, box=(12, 6, 35, 29)):
    def f(p): tile(p, c); glyph(p, text, fg, box, font)
    return f

def bare(text, c, font='bold', box=(10, 3, 37, 32)):
    def f(p): glyph(p, text, c, box, font)
    return f


def person(p, x, y, c=WHT, dress=False):
    """A restroom-sign person, 22 tall, its head's top at (x, y)."""
    p.ell((x - 2, y, x + 2, y + 4), c)
    if dress: p.poly([(x, y + 5), (x - 5, y + 16), (x + 5, y + 16)], c)
    else: p.rect((x - 3, y + 5, x + 3, y + 14), c)
    p.rect((x - 3, y + 14, x - 1, y + 22), c); p.rect((x + 1, y + 14, x + 3, y + 22), c)

def suitcase(p, x0, y0, c=WHT, w=14, h=10):
    p.rect((x0 + w // 2 - 3, y0 - 3, x0 + w // 2 + 3, y0), c); p.rect((x0 + w // 2 - 1, y0 - 2, x0 + w // 2 + 1, y0 - 1), TBLUE)
    p.rrect((x0, y0, x0 + w, y0 + h), c, 2)


def atm_sign(p): tile(p); glyph(p, 'ATM', WHT, (11, 10, 36, 25))

def litter_in_bin_sign(p):
    tile(p); person(p, 18, 7); p.line([(21, 14), (27, 18)], WHT, 2); p.rect((27, 18, 28, 19), WHT)
    p.poly([(26, 22), (34, 22), (33, 30), (27, 30)], WHT)

def potable_water(p):
    tile(p); p.rect((14, 9, 26, 12), WHT); p.rect((24, 12, 26, 16), WHT)   # the tap
    p.line([(25, 18), (25, 21)], WHT); p.poly([(20, 22), (31, 22), (30, 30), (21, 30)], WHT)  # water into a glass

def men_s_room(p): tile(p); person(p, 24, 6)
def women_s_room(p): tile(p, '#e85d9a'); person(p, 24, 6, dress=True)
def restroom(p): tile(p); person(p, 17, 6); p.line([(24, 6), (24, 29)], WHT); person(p, 31, 6, dress=True)

def baby_symbol(p):
    tile(p, TORG); p.ell((17, 7, 31, 21), WHT); p.ell((21, 12, 23, 14), TORG); p.ell((25, 12, 27, 14), TORG)
    p.ell((22, 16, 26, 19), TORG); p.rect((19, 21, 29, 29), WHT)

def water_closet(p): tile(p); glyph(p, 'WC', WHT, (12, 9, 35, 26))

def passport_control(p):
    tile(p); p.rrect((15, 7, 33, 29), WHT, 2); p.d.ellipse((19, 11, 29, 21), outline=rgb(TBLUE), width=2)
    p.line([(24, 11), (24, 21)], TBLUE); p.line([(19, 16), (29, 16)], TBLUE); p.rect((18, 24, 30, 25), TBLUE)

def customs(p): tile(p); suitcase(p, 14, 13, w=20, h=13); p.line([(20, 19), (23, 22), (29, 15)], TBLUE, 2)
def baggage_claim(p): tile(p); suitcase(p, 15, 11, w=18, h=11); p.rect((11, 26, 36, 28), WHT); p.ell((12, 28, 15, 31), WHT); p.ell((32, 28, 35, 31), WHT)

def left_luggage(p):
    tile(p); suitcase(p, 12, 13, w=16, h=13); p.ell((28, 10, 34, 16), WHT); p.ell((30, 12, 32, 14), TBLUE)
    p.rect((30, 16, 32, 27), WHT); p.rect((32, 22, 34, 23), WHT); p.rect((32, 25, 34, 26), WHT)  # a key

def warning(p):
    p.poly([(24, 2), (44, 33), (4, 33)], YEL); p.line([(24, 2), (44, 33), (4, 33), (24, 2)], BLACK)
    glyph(p, '!', BLACK, (19, 12, 29, 30))

def children_crossing(p):
    p.poly([(24, 1), (44, 33), (4, 33)], YEL)
    for (x, s) in ((19, 0), (28, 2)):                                    # two children walking
        p.ell((x - 2, 12 + s, x + 2, 16 + s), BLACK); p.rect((x - 2, 17 + s, x + 2, 24 + s), BLACK)
        p.line([(x - 1, 24 + s), (x - 3, 30)], BLACK, 2); p.line([(x + 1, 24 + s), (x + 3, 30)], BLACK, 2)

def no_entry(p): p.ell((7, 1, 41, 35), TRED); p.rect((13, 15, 35, 21), WHT)

def prohibit(p):
    p.d.ellipse((7, 1, 41, 35), outline=rgb(TRED), width=4); p.line([(12, 6), (36, 30)], TRED, 4)

def prohibited(p): prohibit(p)

def bicycle(p, c=BLACK):
    for x in (15, 33): p.d.ellipse((x - 5, 17, x + 5, 27), outline=rgb(c), width=2)
    p.line([(15, 22), (21, 13), (30, 13), (33, 22)], c, 2); p.line([(21, 13), (24, 22), (30, 13)], c, 2); p.line([(19, 11), (23, 11)], c, 2)

def no_bicycles(p): bicycle(p); prohibit(p)
def no_smoking(p): p.rect((11, 18, 33, 22), BLACK); p.rect((33, 18, 37, 22), ORG); p.arc((32, 8, 38, 16), 90, 270, GREY); prohibit(p)
def no_littering(p): person(p, 20, 7, BLACK); p.line([(23, 14), (29, 18)], BLACK, 2); p.rect((29, 20, 31, 22), BLACK); prohibit(p)
def non_potable_water(p): p.rect((14, 9, 26, 12), BLACK); p.rect((24, 12, 26, 16), BLACK); p.poly([(20, 22), (31, 22), (30, 30), (21, 30)], BLACK); prohibit(p)
def no_pedestrians(p): person(p, 24, 6, BLACK); prohibit(p)
def no_mobile_phones(p): p.rrect((18, 6, 30, 30), BLACK, 2); p.rect((20, 9, 28, 25), WHT); prohibit(p)
def no_one_under_eighteen(p): glyph(p, '18', BLACK, (13, 9, 35, 27)); prohibit(p)

def radioactive(p): p.ell((7, 1, 41, 35), YEL); glyph(p, '☢', BLACK, (9, 3, 39, 33), 'sans')
def biohazard(p): p.ell((7, 1, 41, 35), YEL); glyph(p, '☣', BLACK, (10, 4, 38, 32), 'sans')

def turning(p, clockwise):
    tile(p)
    for (a0, a1) in ((200, 340), (20, 160)): p.arc((14, 8, 34, 28), a0, a1, WHT, 3)
    if clockwise: p.poly([(33, 13), (37, 19), (29, 19)], WHT); p.poly([(15, 23), (11, 17), (19, 17)], WHT)
    else: p.poly([(15, 13), (11, 19), (19, 19)], WHT); p.poly([(33, 23), (37, 17), (29, 17)], WHT)

def clockwise_vertical_arrows(p): turning(p, True)
def counterclockwise_arrows_button(p): turning(p, False)

def word_arrow(word, arrow):
    def f(p):
        glyph(p, arrow, BLACK, (10, 2, 37, 14), 'sans'); glyph(p, word, BLACK, (6, 18, 41, 31))
    return f

def place_of_worship(p):
    tile(p, TPURP); p.ell((15, 9, 20, 14), WHT)                          # someone kneeling to pray
    p.poly([(17, 15), (27, 18), (31, 28), (16, 28)], WHT); p.line([(20, 17), (27, 11)], WHT, 2)

def menorah(p):
    tile(p, TPURP); p.rect((23, 26, 25, 30), WHT); p.rect((17, 30, 31, 31), WHT)
    for k in range(-3, 4):
        x = 24 + 3 * k; p.line([(x, 25), (x, 15 if k else 12)], WHT); p.dot(x, (13 if k else 10), YEL)
    p.arc((15, 15, 33, 30), 0, 180, WHT, 1)

def dotted_six_pointed_star(p): tile(p, TPURP); glyph(p, '✡', WHT, (12, 5, 35, 30), 'sans'); p.ell((22, 16, 26, 20), YEL)

def khanda(p):
    tile(p, TPURP); p.d.ellipse((16, 12, 32, 28), outline=rgb(WHT), width=2)
    p.poly([(24, 4), (26, 8), (25, 30), (23, 30), (22, 8)], WHT)
    for s in (-1, 1): p.arc((24 + 2 * s - 12, 10, 24 + 2 * s + 12, 34), 180 if s > 0 else 270, 270 if s > 0 else 360, WHT, 2)

def ophiuchus(p):
    tile(p, TPURP); p.line([(13, 10), (17, 7), (21, 10), (25, 7), (29, 10), (33, 7)], WHT, 2)  # the serpent over…
    p.arc((14, 12, 34, 34), 180, 360, WHT, 3); p.line([(16, 23), (16, 29)], WHT, 3); p.line([(32, 23), (32, 29)], WHT, 3)

def media(*shapes):
    """A blue tile with media-button shapes: ('tri', x, dir), ('bar', x), ('dot',), ('sq',)."""
    def f(p):
        tile(p)
        for sh in shapes:
            k = sh[0]
            if k == 'tri':
                x, d = sh[1], sh[2]; o = sh[3] if len(sh) > 3 else 0   # o: how far an up/down triangle is moved
                if d == 'r': p.poly([(x, 9), (x + 10, 18), (x, 27)], WHT)
                elif d == 'l': p.poly([(x + 10, 9), (x, 18), (x + 10, 27)], WHT)
                elif d == 'u': p.poly([(x, 4 + o), (x + 9, 13 + o), (x - 9, 13 + o)], WHT)
                elif d == 'd': p.poly([(x, 32 - o), (x + 9, 23 - o), (x - 9, 23 - o)], WHT)
            elif k == 'bar': p.rect((sh[1], 9, sh[1] + 2, 27), WHT)
            elif k == 'dot': p.ell((15, 9, 33, 27), WHT)
            elif k == 'sq': p.rect((15, 9, 33, 27), WHT)
    return f

def looped(p, single=False):
    tile(p); p.d.rounded_rectangle((13, 11, 35, 25), radius=5, outline=rgb(WHT), width=2)
    p.poly([(26, 8), (31, 11), (26, 14)], TBLUE); p.poly([(28, 8), (33, 11), (28, 14)], WHT)
    p.poly([(22, 22), (17, 25), (22, 28)], TBLUE); p.poly([(20, 22), (15, 25), (20, 28)], WHT)
    if single: glyph(p, '1', WHT, (21, 14, 27, 22))

def shuffle_tracks_button(p):
    tile(p); p.line([(12, 12), (20, 12), (28, 24), (33, 24)], WHT, 2); p.line([(12, 24), (20, 24), (28, 12), (33, 12)], WHT, 2)
    p.poly([(33, 9), (37, 12), (33, 15)], WHT); p.poly([(33, 21), (37, 24), (33, 27)], WHT)

def repeat_button(p): looped(p)
def repeat_single_button(p): looped(p, True)

def eject_button(p): tile(p); p.poly([(24, 8), (34, 20), (14, 20)], WHT); p.rect((14, 23, 34, 26), WHT)

def cinema(p):
    tile(p); p.rrect((12, 14, 30, 27), WHT, 2); p.poly([(30, 18), (37, 14), (37, 27), (30, 23)], WHT)
    p.ell((13, 6, 20, 13), WHT); p.ell((21, 6, 28, 13), WHT)

def sun_button(p, rays):
    tile(p, TORG); p.ell((19, 13, 29, 23), WHT)
    for k in range(8):
        a = math.radians(k * 45)
        p.line([(24 + 7 * math.cos(a), 18 + 7 * math.sin(a)), (24 + (7 + rays) * math.cos(a), 18 + (7 + rays) * math.sin(a))], WHT, 2)

def dim_button(p): sun_button(p, 2)
def bright_button(p): sun_button(p, 6)

def antenna_bars(p):
    tile(p)
    for k in range(4): p.rect((14 + 5 * k, 26 - 5 * k, 17 + 5 * k, 28), WHT)

def wireless(p):
    tile(p)
    for r in (12, 8, 4): p.arc((24 - r, 25 - r, 24 + r, 25 + r), 225, 315, WHT, 2)
    p.ell((22, 24, 26, 28), WHT)

def phone_tile(p, c, extra):
    tile(p, c); p.rrect((19, 7, 29, 29), WHT, 2); p.rect((21, 10, 27, 24), c); extra(p)

def vibration_mode(p):
    phone_tile(p, TORG, lambda p: [p.line([(x, 12), (x + 2 * s, 18), (x, 24)], WHT) for (x, s) in ((15, -1), (33, 1))])

def mobile_phone_off(p): phone_tile(p, TORG, lambda p: p.line([(14, 8), (34, 28)], WHT, 2))

def plus_sign(p, c=BLACK): p.rect((21, 6, 27, 30), c); p.rect((12, 15, 36, 21), c)
def plus(p): plus_sign(p)
def minus(p): p.rect((12, 15, 36, 21), BLACK)
def divide(p): p.rect((12, 15, 36, 20), BLACK); p.ell((21, 5, 27, 11), BLACK); p.ell((21, 24, 27, 30), BLACK)
def multiply(p): p.line([(14, 8), (34, 28)], BLACK, 6); p.line([(14, 28), (34, 8)], BLACK, 6)
def heavy_equals_sign(p): p.rect((12, 11, 36, 16), BLACK); p.rect((12, 20, 36, 25), BLACK)

def wavy_dash(p): p.line([(6 + k * 3, 18 + round(5 * math.sin(k * 0.9))) for k in range(13)], BLACK, 3)

def currency_exchange(p): glyph(p, '$', TGREEN, (8, 4, 22, 31)); glyph(p, '¥', TGREEN, (26, 6, 40, 30))

def trident_emblem(p):
    p.rect((23, 10, 25, 33), GOLD); p.rect((14, 14, 34, 16), GOLD)
    for x in (14, 24, 34): p.poly([(x, 2), (x + 3, 10), (x - 3, 10)], GOLD); p.rect((x - 1, 10, x + 1, 15), GOLD)

def name_badge(p):
    p.poly([(9, 30), (9, 12), (16, 6), (20, 12), (24, 4), (28, 12), (32, 6), (39, 12), (39, 30)], TORG)
    p.rect((13, 16, 35, 26), WHT)

def japanese_symbol_for_beginner(p):
    p.poly([(24, 12), (14, 4), (14, 26), (24, 34)], YEL); p.poly([(24, 12), (34, 4), (34, 26), (24, 34)], TGREEN)

def hollow_red_circle(p): p.d.ellipse((7, 1, 41, 35), outline=rgb(TRED), width=6)

def check_box_with_check(p):
    p.rrect((9, 3, 39, 33), GREY, 3); p.rect((12, 6, 36, 30), WHT); glyph(p, '✔', BLACK, (13, 7, 35, 29), 'sans')

def cross_mark(p): p.line([(12, 6), (36, 30)], TRED, 7); p.line([(12, 30), (36, 6)], TRED, 7)
def cross_mark_button(p): tile(p, TGREEN); p.line([(15, 9), (33, 27)], WHT, 4); p.line([(15, 27), (33, 9)], WHT, 4)

def part_alternation_mark(p): p.line([(8, 22), (16, 8), (22, 26), (30, 12), (34, 20), (40, 6)], TORG, 3)

def splatter(p):
    p.ell((13, 9, 35, 29), TPURP)
    for (x, y, r) in ((9, 8, 3), (39, 10, 2), (37, 30, 3), (10, 29, 2), (24, 3, 2), (41, 20, 2), (6, 19, 2)): p.ell((x - r, y - r, x + r, y + r), TPURP)
    for (x, y) in ((13, 14), (34, 24), (26, 29), (17, 26)): p.ell((x - 3, y - 3, x + 3, y + 3), TPURP)

def keycap(text):
    def f(p):
        p.rrect(TILE, '#5f6878', 5); p.rrect((10, 3, 37, 30), TGREY, 4); glyph(p, text, WHT, (13, 6, 34, 27))
    return f

def circled_m(p): p.ell((7, 1, 41, 35), TBLUE); glyph(p, 'M', WHT, (14, 8, 34, 28))
def o_button(p): tile(p, TRED); glyph(p, 'O', WHT, (13, 7, 34, 28))

JP_RED, JP_ORG, JP_BLUE, JP_GREEN = TRED, TORG, TBLUE, TGREEN

def jp(chars, c, round_=False):
    def f(p):
        if round_: p.ell((7, 1, 41, 35), c)
        else: tile(p, c)
        glyph(p, chars, WHT, (12, 6, 35, 29) if len(chars) == 1 else (10, 9, 37, 27), 'cjk')
    return f

def circle_of(c, ring=None):
    def f(p):
        p.ell((7, 1, 41, 35), ring or c)
        if ring: p.ell((9, 3, 39, 33), c)
    return f

def square_of(c, size, ring=None):
    def f(p):
        h = size // 2; box = (24 - h, 18 - h, 24 + h - 1, 18 + h - 1)
        p.rect(box, ring or c)
        if ring: p.rect((box[0] + 1, box[1] + 1, box[2] - 1, box[3] - 1), c)
    return f

def diamond_of(c, r):
    def f(p): p.poly([(24, 18 - r), (24 + r, 18), (24, 18 + r), (24 - r, 18)], c)
    return f

def red_triangle_pointed_up(p): p.poly([(24, 6), (36, 28), (12, 28)], TRED)
def red_triangle_pointed_down(p): p.poly([(24, 30), (36, 8), (12, 8)], TRED)

def diamond_with_a_dot(p):
    p.poly([(24, 1), (41, 18), (24, 35), (7, 18)], TBLUE); p.poly([(24, 7), (35, 18), (24, 29), (13, 18)], '#7fd0f7')
    p.ell((21, 15, 27, 21), TBLUE)

def radio_button(p): p.ell((9, 3, 39, 33), TGREY); p.ell((12, 6, 36, 30), WHT); p.ell((17, 11, 31, 25), BLACK)
def white_square_button(p): p.rect((9, 3, 38, 32), GREY); p.rect((11, 5, 36, 30), WHT); p.rect((14, 8, 33, 27), BLACK)
def black_square_button(p): p.rect((9, 3, 38, 32), BLACK); p.rect((12, 6, 35, 29), GREY); p.rect((14, 8, 33, 27), BLACK)


# ---- the list -------------------------------------------------------------------------------------------------------

SPEC = [
    ('grinning_face', simple('big', 'grin')),
    ('grinning_face_with_big_eyes', simple('wide', 'grin')),
    ('grinning_face_with_smiling_eyes', simple('happy', 'grin')),
    ('beaming_face_with_smiling_eyes', simple('happy', 'grimace')),
    ('grinning_squinting_face', simple('squint', 'laugh')),
    ('grinning_face_with_sweat', simple('happy', 'grin', extra=lambda p: tear(p, CX + 11, CY - 9))),
    ('rolling_on_the_floor_laughing', rolling_on_the_floor_laughing),
    ('face_with_tears_of_joy', simple('happy', 'laugh', extra=lambda p: (tear(p, CX - 12, CY + 1), tear(p, CX + 12, CY + 1)))),
    ('slightly_smiling_face', simple('dot', 'slight')),
    ('upside_down_face', upside_down_face),
    ('melting_face', melting_face),
    ('winking_face', simple('dot', 'smile', right='happy')),
    ('smiling_face_with_smiling_eyes', simple('happy', 'smile', extra=blush)),
    ('smiling_face_with_halo', smiling_face_with_halo),
    ('smiling_face_with_hearts', smiling_face_with_hearts),
    ('smiling_face_with_heart_eyes', simple('heart', 'grin')),
    ('star_struck', simple('star', 'grin')),
    ('face_blowing_a_kiss', face_blowing_a_kiss),
    ('kissing_face', kissing_face),
    ('smiling_face', smiling_face),
    ('kissing_face_with_closed_eyes', simple('closed', 'kiss', extra=blush)),
    ('kissing_face_with_smiling_eyes', simple('happy', 'kiss')),
    ('smiling_face_with_tear', smiling_face_with_tear),
    ('face_savoring_food', face_savoring_food),
    ('face_with_tongue', simple('dot', 'tongue')),
    ('winking_face_with_tongue', simple('dot', 'tongue', right='happy')),
    ('zany_face', zany_face),
    ('squinting_face_with_tongue', simple('squint', 'tongue')),
    ('money_mouth_face', simple('dollar', 'tongue')),
    ('smiling_face_with_open_hands', smiling_face_with_open_hands),
    ('face_with_hand_over_mouth', face_with_hand_over_mouth),
    ('face_with_open_eyes_and_hand_over_mouth', face_with_open_eyes_and_hand_over_mouth),
    ('face_with_peeking_eye', face_with_peeking_eye),
    ('shushing_face', shushing_face),
    ('thinking_face', thinking_face),
    ('saluting_face', saluting_face),
    ('zipper_mouth_face', simple('dot', 'zip')),
    ('face_with_raised_eyebrow', face_with_raised_eyebrow),
    ('neutral_face', simple('dot', 'flat')),
    ('expressionless_face', simple('line', 'flat')),
    ('face_without_mouth', face_without_mouth),
    ('dotted_line_face', dotted_line_face),
    ('face_in_clouds', face_in_clouds),
    ('smirking_face', smirking_face),
    ('unamused_face', simple('flat', 'frown')),
    ('face_with_rolling_eyes', face_with_rolling_eyes),
    ('grimacing_face', simple('wide', 'grimace')),
    ('face_exhaling', face_exhaling),
    ('lying_face', lying_face),
    ('shaking_face', shaking_face),
    ('head_shaking_horizontally', head_shaking_horizontally),
    ('head_shaking_vertically', head_shaking_vertically),
    ('relieved_face', relieved_face),
    ('pensive_face', pensive_face),
    ('sleepy_face', sleepy_face),
    ('drooling_face', drooling_face),
    ('sleeping_face', sleeping_face),
    ('face_with_bags_under_eyes', face_with_bags_under_eyes),
    ('face_with_medical_mask', face_with_medical_mask),
    ('face_with_thermometer', face_with_thermometer),
    ('face_with_head_bandage', face_with_head_bandage),
    ('nauseated_face', nauseated_face),
    ('face_vomiting', face_vomiting),
    ('sneezing_face', sneezing_face),
    ('hot_face', hot_face),
    ('cold_face', cold_face),
    ('woozy_face', woozy_face),
    ('face_with_crossed_out_eyes', face_with_crossed_out_eyes),
    ('face_with_spiral_eyes', face_with_spiral_eyes),
    ('exploding_head', exploding_head),
    ('cowboy_hat_face', cowboy_hat_face),
    ('partying_face', partying_face),
    ('disguised_face', disguised_face),
    ('smiling_face_with_sunglasses', smiling_face_with_sunglasses),
    ('nerd_face', nerd_face),
    ('face_with_monocle', face_with_monocle),
    ('confused_face', confused_face),
    ('face_with_diagonal_mouth', face_with_diagonal_mouth),
    ('worried_face', worried_face),
    ('slightly_frowning_face', simple('dot', 'frown')),
    ('frowning_face', frowning_face),
    ('face_with_open_mouth', simple('dot', 'open')),
    ('hushed_face', simple('big', 'o')),
    ('astonished_face', simple('wide', 'O')),
    ('flushed_face', flushed_face),
    ('distorted_face', distorted_face),
    ('pleading_face', simple('plead', 'frown')),
    ('face_holding_back_tears', face_holding_back_tears),
    ('frowning_face_with_open_mouth', simple('dot', 'sadopen')),
    ('anguished_face', simple('worried', 'sadopen')),
    ('fearful_face', simple('wide', 'sadopen', extra=lambda p: p.rect((CX - 10, CY - R + 2, CX + 10, CY - 11), '#9aa8c8'))),
    ('anxious_face_with_sweat', anxious_face_with_sweat),
    ('sad_but_relieved_face', sad_but_relieved_face),
    ('crying_face', crying_face),
    ('loudly_crying_face', loudly_crying_face),
    ('face_screaming_in_fear', face_screaming_in_fear),
    ('confounded_face', confounded_face),
    ('persevering_face', persevering_face),
    ('disappointed_face', disappointed_face),
    ('downcast_face_with_sweat', downcast_face_with_sweat),
    ('weary_face', weary_face),
    ('tired_face', tired_face),
    ('yawning_face', yawning_face),
    ('face_with_steam_from_nose', face_with_steam_from_nose),
    ('enraged_face', enraged_face),
    ('angry_face', angry_face),
    ('face_with_symbols_on_mouth', face_with_symbols_on_mouth),
    ('smiling_face_with_horns', smiling_face_with_horns),
    ('angry_face_with_horns', angry_face_with_horns),
    ('skull', skull),
    ('skull_and_crossbones', skull_and_crossbones),
    ('pile_of_poo', pile_of_poo),
    ('clown_face', clown_face),
    ('ogre', ogre),
    ('goblin', goblin),
    ('ghost', ghost),
    ('alien', alien),
    ('alien_monster', alien_monster),
    ('robot', robot),
    ('grinning_cat', grinning_cat),
    ('grinning_cat_with_smiling_eyes', grinning_cat_with_smiling_eyes),
    ('cat_with_tears_of_joy', cat_with_tears_of_joy),
    ('smiling_cat_with_heart_eyes', smiling_cat_with_heart_eyes),
    ('cat_with_wry_smile', cat_with_wry_smile),
    ('kissing_cat', kissing_cat),
    ('weary_cat', weary_cat),
    ('crying_cat', crying_cat),
    ('pouting_cat', pouting_cat),
    ('see_no_evil_monkey', see_no_evil_monkey),
    ('hear_no_evil_monkey', hear_no_evil_monkey),
    ('speak_no_evil_monkey', speak_no_evil_monkey),
    ('love_letter', love_letter),
    ('heart_with_arrow', heart_with_arrow),
    ('heart_with_ribbon', heart_with_ribbon),
    ('sparkling_heart', sparkling_heart),
    ('growing_heart', growing_heart),
    ('beating_heart', beating_heart),
    ('revolving_hearts', revolving_hearts),
    ('two_hearts', two_hearts),
    ('heart_decoration', heart_decoration),
    ('heart_exclamation', heart_exclamation),
    ('broken_heart', broken_heart),
    ('heart_on_fire', heart_on_fire),
    ('mending_heart', mending_heart),
    ('red_heart', colour_heart(RED)),
    ('pink_heart', colour_heart('#ff9cc8')),
    ('orange_heart', colour_heart(ORG)),
    ('yellow_heart', colour_heart(YEL)),
    ('green_heart', colour_heart(GRN)),
    ('blue_heart', colour_heart(BLU)),
    ('light_blue_heart', colour_heart('#7fd0f7')),
    ('purple_heart', colour_heart(PUR)),
    ('brown_heart', colour_heart(BRN)),
    ('black_heart', colour_heart('#1d1d24')),
    ('grey_heart', colour_heart(GREY)),
    ('white_heart', colour_heart(WHT)),
    ('kiss_mark', kiss_mark),
    ('hundred_points', hundred_points),
    ('anger_symbol', anger_symbol),
    ('fight_cloud', fight_cloud),
    ('collision', collision),
    ('dizzy', dizzy),
    ('sweat_droplets', sweat_droplets),
    ('dashing_away', dashing_away),
    ('hole', hole),
    ('speech_balloon', speech_balloon),
    ('eye_in_speech_bubble', eye_in_speech_bubble),
    ('left_speech_bubble', left_speech_bubble),
    ('right_anger_bubble', right_anger_bubble),
    ('thought_balloon', thought_balloon),
    ('zzz', zzz),
    # People & Body: the hand gestures (all but the middle finger)
    ('waving_hand', waving_hand), ('raised_back_of_hand', raised_back_of_hand),
    ('hand_with_fingers_splayed', hand_with_fingers_splayed), ('raised_hand', raised_hand), ('vulcan_salute', vulcan_salute),
    ('rightwards_hand', rightwards_hand), ('leftwards_hand', leftwards_hand), ('palm_down_hand', palm_down_hand),
    ('palm_up_hand', palm_up_hand), ('leftwards_pushing_hand', leftwards_pushing_hand),
    ('rightwards_pushing_hand', rightwards_pushing_hand), ('ok_hand', ok_hand), ('pinched_fingers', pinched_fingers),
    ('pinching_hand', pinching_hand), ('victory_hand', victory_hand), ('crossed_fingers', crossed_fingers),
    ('hand_with_index_finger_and_thumb_crossed', hand_with_index_finger_and_thumb_crossed),
    ('love_you_gesture', love_you_gesture), ('sign_of_the_horns', sign_of_the_horns), ('call_me_hand', call_me_hand),
    ('backhand_index_pointing_left', backhand_index_pointing_left),
    ('backhand_index_pointing_right', backhand_index_pointing_right),
    ('backhand_index_pointing_up', backhand_index_pointing_up),
    ('backhand_index_pointing_down', backhand_index_pointing_down), ('index_pointing_up', index_pointing_up),
    ('index_pointing_at_the_viewer', index_pointing_at_the_viewer), ('thumbs_up', thumbs_up), ('thumbs_down', thumbs_down),
    ('raised_fist', raised_fist), ('oncoming_fist', oncoming_fist), ('left_facing_fist', left_facing_fist),
    ('right_facing_fist', right_facing_fist), ('clapping_hands', clapping_hands), ('raising_hands', raising_hands),
    ('heart_hands', heart_hands), ('open_hands', open_hands), ('palms_up_together', palms_up_together),
    ('handshake', handshake), ('folded_hands', folded_hands),
    # Symbols
    ('atm_sign', atm_sign), ('litter_in_bin_sign', litter_in_bin_sign), ('potable_water', potable_water),
    ('wheelchair_symbol', tiled('♿', font='sans')), ('men_s_room', men_s_room), ('women_s_room', women_s_room),
    ('restroom', restroom), ('baby_symbol', baby_symbol), ('water_closet', water_closet), ('passport_control', passport_control),
    ('customs', customs), ('baggage_claim', baggage_claim), ('left_luggage', left_luggage), ('warning', warning),
    ('children_crossing', children_crossing), ('no_entry', no_entry), ('prohibited', prohibited), ('no_bicycles', no_bicycles),
    ('no_smoking', no_smoking), ('no_littering', no_littering), ('non_potable_water', non_potable_water),
    ('no_pedestrians', no_pedestrians), ('no_mobile_phones', no_mobile_phones), ('no_one_under_eighteen', no_one_under_eighteen),
    ('radioactive', radioactive), ('biohazard', biohazard),
    ('up_arrow', tiled('⬆', font='sans')), ('up_right_arrow', tiled('↗', font='sans')), ('right_arrow', tiled('➡', font='sans')),
    ('down_right_arrow', tiled('↘', font='sans')), ('down_arrow', tiled('⬇', font='sans')), ('down_left_arrow', tiled('↙', font='sans')),
    ('left_arrow', tiled('⬅', font='sans')), ('up_left_arrow', tiled('↖', font='sans')), ('up_down_arrow', tiled('↕', font='sans')),
    ('left_right_arrow', tiled('↔', font='sans')), ('right_arrow_curving_left', tiled('↩', font='sans')),
    ('left_arrow_curving_right', tiled('↪', font='sans')), ('right_arrow_curving_up', tiled('⤴', font='dserif')),
    ('right_arrow_curving_down', tiled('⤵', font='dserif')), ('clockwise_vertical_arrows', clockwise_vertical_arrows),
    ('counterclockwise_arrows_button', counterclockwise_arrows_button), ('back_arrow', word_arrow('BACK', '←')),
    ('end_arrow', word_arrow('END', '←')), ('on_arrow', word_arrow('ON!', '↔')), ('soon_arrow', word_arrow('SOON', '→')),
    ('top_arrow', word_arrow('TOP', '↑')), ('place_of_worship', place_of_worship),
    ('atom_symbol', tiled('⚛', TPURP, 'sans')), ('om', tiled('ॐ', TPURP, 'free')), ('star_of_david', tiled('✡', TPURP, 'sans')),
    ('wheel_of_dharma', tiled('☸', TPURP, 'sans')), ('yin_yang', tiled('☯', TPURP, 'sans')), ('latin_cross', tiled('✝', TPURP, 'sans')),
    ('orthodox_cross', tiled('☦', TPURP, 'sans')), ('star_and_crescent', tiled('☪', TPURP, 'sans')),
    ('peace_symbol', tiled('☮', TPURP, 'sans')), ('menorah', menorah), ('dotted_six_pointed_star', dotted_six_pointed_star),
    ('khanda', khanda),
    ('aries', tiled('♈', TPURP, 'sans')), ('taurus', tiled('♉', TPURP, 'sans')), ('gemini', tiled('♊', TPURP, 'sans')),
    ('cancer', tiled('♋', TPURP, 'sans')), ('leo', tiled('♌', TPURP, 'sans')), ('virgo', tiled('♍', TPURP, 'sans')),
    ('libra', tiled('♎', TPURP, 'sans')), ('scorpio', tiled('♏', TPURP, 'sans')), ('sagittarius', tiled('♐', TPURP, 'sans')),
    ('capricorn', tiled('♑', TPURP, 'sans')), ('aquarius', tiled('♒', TPURP, 'sans')), ('pisces', tiled('♓', TPURP, 'sans')),
    ('ophiuchus', ophiuchus),
    ('shuffle_tracks_button', shuffle_tracks_button), ('repeat_button', repeat_button), ('repeat_single_button', repeat_single_button),
    ('play_button', media(('tri', 19, 'r'))), ('fast_forward_button', media(('tri', 13, 'r'), ('tri', 23, 'r'))),
    ('next_track_button', media(('tri', 11, 'r'), ('tri', 20, 'r'), ('bar', 31))),
    ('play_or_pause_button', media(('tri', 12, 'r'), ('bar', 26), ('bar', 31))), ('reverse_button', media(('tri', 19, 'l'))),
    ('fast_reverse_button', media(('tri', 15, 'l'), ('tri', 25, 'l'))), ('last_track_button', media(('bar', 15), ('tri', 18, 'l'), ('tri', 27, 'l'))),
    ('upwards_button', media(('tri', 24, 'u', 4))), ('fast_up_button', media(('tri', 24, 'u', -1), ('tri', 24, 'u', 8))),
    ('downwards_button', media(('tri', 24, 'd', 4))), ('fast_down_button', media(('tri', 24, 'd', -1), ('tri', 24, 'd', 8))),
    ('pause_button', media(('bar', 18), ('bar', 27))), ('stop_button', media(('sq',))), ('record_button', media(('dot',))),
    ('eject_button', eject_button), ('cinema', cinema), ('dim_button', dim_button), ('bright_button', bright_button),
    ('antenna_bars', antenna_bars), ('wireless', wireless), ('vibration_mode', vibration_mode), ('mobile_phone_off', mobile_phone_off),
    ('female_sign', tiled('♀', TPURP, 'sans')), ('male_sign', tiled('♂', TPURP, 'sans')), ('transgender_symbol', tiled('⚧', TPURP, 'sans')),
    ('multiply', multiply), ('plus', plus), ('minus', minus), ('divide', divide), ('heavy_equals_sign', heavy_equals_sign),
    ('infinity', bare('∞', BLACK, 'sans', (8, 8, 39, 28))),
    ('double_exclamation_mark', bare('!!', TRED)), ('exclamation_question_mark', bare('!?', TRED)), ('red_question_mark', bare('?', TRED)),
    ('white_question_mark', bare('?', WHT)), ('white_exclamation_mark', bare('!', WHT)), ('red_exclamation_mark', bare('!', TRED)),
    ('wavy_dash', wavy_dash), ('currency_exchange', currency_exchange), ('heavy_dollar_sign', bare('$', TGREEN)),
    ('medical_symbol', bare('⚕', '#2a9d8f', 'sans')), ('recycling_symbol', bare('♻', TGREEN, 'sans')),
    ('fleur_de_lis', bare('⚜', GOLD, 'sans')), ('trident_emblem', trident_emblem), ('name_badge', name_badge),
    ('japanese_symbol_for_beginner', japanese_symbol_for_beginner), ('hollow_red_circle', hollow_red_circle),
    ('check_mark_button', tiled('✔', TGREEN, 'sans')), ('check_box_with_check', check_box_with_check),
    ('check_mark', bare('✔', BLACK, 'sans')), ('cross_mark', cross_mark), ('cross_mark_button', cross_mark_button),
    ('curly_loop', bare('➰', BLACK, 'freer')), ('double_curly_loop', bare('➿', BLACK, 'freer')),
    ('part_alternation_mark', part_alternation_mark), ('eight_spoked_asterisk', tiled('✳', TGREEN, 'sans')),
    ('eight_pointed_star', bare('✴', TORG, 'sans')), ('sparkle', tiled('❇', TGREEN, 'sans')),
    ('copyright', bare('©', BLACK, 'sans')), ('registered', bare('®', BLACK, 'sans')), ('trade_mark', bare('™', BLACK, 'sans', (6, 8, 41, 26))),
    ('splatter', splatter),
    ('keycap_number_sign', keycap('#')), ('keycap_asterisk', keycap('*')), ('keycap_0', keycap('0')), ('keycap_1', keycap('1')),
    ('keycap_2', keycap('2')), ('keycap_3', keycap('3')), ('keycap_4', keycap('4')), ('keycap_5', keycap('5')), ('keycap_6', keycap('6')),
    ('keycap_7', keycap('7')), ('keycap_8', keycap('8')), ('keycap_9', keycap('9')), ('keycap_10', keycap('10')),
    ('input_latin_uppercase', tiled('ABCD', box=(10, 10, 37, 25))), ('input_latin_lowercase', tiled('abcd', box=(10, 9, 37, 26))),
    ('input_numbers', tiled('1234', box=(10, 10, 37, 25))), ('input_symbols', tiled('♪&%', font='sans', box=(10, 9, 37, 26))),
    ('input_latin_letters', tiled('abc', box=(11, 9, 36, 26))),
    ('a_button', tiled('A', TRED)), ('ab_button', tiled('AB', TRED, box=(11, 9, 36, 26))), ('b_button', tiled('B', TRED)),
    ('cl_button', tiled('CL', TRED, box=(11, 9, 36, 26))), ('cool_button', tiled('COOL', box=(10, 11, 37, 24))),
    ('free_button', tiled('FREE', box=(10, 11, 37, 24))), ('information', tiled('i', box=(18, 6, 29, 29), font='serif')),
    ('id_button', tiled('ID', TPURP, box=(11, 9, 36, 26))), ('circled_m', circled_m), ('new_button', tiled('NEW', box=(10, 10, 37, 25))),
    ('ng_button', tiled('NG', box=(11, 9, 36, 26))), ('o_button', o_button), ('ok_button', tiled('OK', box=(11, 9, 36, 26))),
    ('p_button', tiled('P')), ('sos_button', tiled('SOS', TRED, box=(10, 10, 37, 25))), ('up_button', tiled('UP!', box=(10, 9, 37, 26))),
    ('vs_button', tiled('VS', TORG, box=(11, 9, 36, 26))),
    ('japanese_here_button', jp('ココ', JP_BLUE)), ('japanese_service_charge_button', jp('サ', JP_BLUE)),
    ('japanese_monthly_amount_button', jp('月', JP_ORG)), ('japanese_not_free_of_charge_button', jp('有', JP_ORG)),
    ('japanese_reserved_button', jp('指', JP_GREEN)), ('japanese_bargain_button', jp('得', JP_RED, True)),
    ('japanese_discount_button', jp('割', JP_RED)), ('japanese_free_of_charge_button', jp('無', JP_ORG)),
    ('japanese_prohibited_button', jp('禁', JP_RED)), ('japanese_acceptable_button', jp('可', JP_ORG, True)),
    ('japanese_application_button', jp('申', JP_ORG)), ('japanese_passing_grade_button', jp('合', JP_RED)),
    ('japanese_vacancy_button', jp('空', JP_BLUE)), ('japanese_congratulations_button', jp('祝', JP_RED, True)),
    ('japanese_secret_button', jp('秘', JP_RED, True)), ('japanese_open_for_business_button', jp('営', JP_ORG)),
    ('japanese_no_vacancy_button', jp('満', JP_RED)),
    ('red_circle', circle_of(TRED)), ('orange_circle', circle_of(TORG)), ('yellow_circle', circle_of(YEL)), ('green_circle', circle_of(TGREEN)),
    ('blue_circle', circle_of(TBLUE)), ('purple_circle', circle_of(TPURP)), ('brown_circle', circle_of(BRN)), ('black_circle', circle_of(BLACK)),
    ('white_circle', circle_of(WHT, GREY)),
    ('red_square', square_of(TRED, 30)), ('orange_square', square_of(TORG, 30)), ('yellow_square', square_of(YEL, 30)),
    ('green_square', square_of(TGREEN, 30)), ('blue_square', square_of(TBLUE, 30)), ('purple_square', square_of(TPURP, 30)),
    ('brown_square', square_of(BRN, 30)), ('black_large_square', square_of(BLACK, 32)), ('white_large_square', square_of(WHT, 32, GREY)),
    ('black_medium_square', square_of(BLACK, 22)), ('white_medium_square', square_of(WHT, 22, GREY)),
    ('black_medium_small_square', square_of(BLACK, 16)), ('white_medium_small_square', square_of(WHT, 16, GREY)),
    ('black_small_square', square_of(BLACK, 10)), ('white_small_square', square_of(WHT, 10, GREY)),
    ('large_orange_diamond', diamond_of(TORG, 16)), ('large_blue_diamond', diamond_of(TBLUE, 16)),
    ('small_orange_diamond', diamond_of(TORG, 8)), ('small_blue_diamond', diamond_of(TBLUE, 8)),
    ('red_triangle_pointed_up', red_triangle_pointed_up), ('red_triangle_pointed_down', red_triangle_pointed_down),
    ('diamond_with_a_dot', diamond_with_a_dot), ('radio_button', radio_button), ('white_square_button', white_square_button),
    ('black_square_button', black_square_button),
]
ORDER = [s.replace('_', '-') for s, _ in SPEC]
SMALL = {'with', 'of', 'a', 'and', 'on', 'in', 'the', 'from', 'over', 'out', 'but', 'under', 'no', 'at'}
RENAMED = {'ghost': 'Ghost Emoji', 'alien': 'Alien Emoji', 'zzz': 'ZZZ',  # Halloween has a Ghost, Space an Alien
           'ok_hand': 'OK Hand', 'love_you_gesture': 'Love-You Gesture',
           'left_facing_fist': 'Left-Facing Fist', 'right_facing_fist': 'Right-Facing Fist',
           # Symbols: Unicode's spelling, and " Emoji" where another theme has a level of the name (Math's Plus,
           # Minus, Divide and Infinity, Traffic Signs' No Entry)
           'atm_sign': 'ATM Sign', 'men_s_room': "Men's Room", 'women_s_room': "Women's Room",
           'back_arrow': 'BACK Arrow', 'end_arrow': 'END Arrow', 'on_arrow': 'ON! Arrow', 'soon_arrow': 'SOON Arrow',
           'top_arrow': 'TOP Arrow', 'om': 'Om', 'ab_button': 'AB Button', 'cl_button': 'CL Button',
           'cool_button': 'COOL Button', 'free_button': 'FREE Button', 'id_button': 'ID Button', 'new_button': 'NEW Button',
           'ng_button': 'NG Button', 'ok_button': 'OK Button', 'sos_button': 'SOS Button', 'up_button': 'UP! Button',
           'vs_button': 'VS Button', 'a_button': 'A Button', 'b_button': 'B Button', 'o_button': 'O Button',
           'p_button': 'P Button', 'circled_m': 'Circled M', 'keycap_number_sign': 'Keycap #', 'keycap_asterisk': 'Keycap *',
           'trade_mark': 'Trade Mark', 'plus': 'Plus Emoji', 'minus': 'Minus Emoji', 'divide': 'Divide Emoji',
           'infinity': 'Infinity Emoji', 'no_entry': 'No Entry Emoji',
           'no_one_under_eighteen': 'No One Under Eighteen', 'non_potable_water': 'Non-Potable Water',
           'up_right_arrow': 'Up-Right Arrow', 'down_right_arrow': 'Down-Right Arrow', 'down_left_arrow': 'Down-Left Arrow',
           'up_left_arrow': 'Up-Left Arrow', 'up_down_arrow': 'Up-Down Arrow', 'left_right_arrow': 'Left-Right Arrow',
           'dotted_six_pointed_star': 'Dotted Six-Pointed Star', 'eight_spoked_asterisk': 'Eight-Spoked Asterisk',
           'eight_pointed_star': 'Eight-Pointed Star', 'fleur_de_lis': 'Fleur-de-lis', 'play_or_pause_button': 'Play or Pause Button',
           'japanese_symbol_for_beginner': 'Japanese Symbol for Beginner',
           'japanese_open_for_business_button': 'Japanese Open for Business Button',
           'japanese_no_vacancy_button': 'Japanese No Vacancy Button'}


def title(slug):
    if slug in RENAMED: return RENAMED[slug]
    words = slug.replace('_', ' ').split()
    return ' '.join(w if (k and w in SMALL) else '-'.join(x.capitalize() for x in w.split('-')) for k, w in enumerate(words)).replace('See No Evil', 'See-No-Evil').replace('Hear No Evil', 'Hear-No-Evil').replace('Speak No Evil', 'Speak-No-Evil').replace('Star Struck', 'Star-Struck').replace('Upside Down', 'Upside-Down').replace('Money Mouth', 'Money-Mouth').replace('Zipper Mouth', 'Zipper-Mouth').replace('Crossed Out', 'Crossed-Out')


NAMES = {s.replace('_', '-'): title(s) for s, _ in SPEC}

if __name__ == '__main__':
    out = sys.argv[1]
    os.makedirs(out, exist_ok=True)
    worst = []
    assert len(SPEC) == 434 and len(set(ORDER)) == 434
    for slug, draw in SPEC:
        p = Pic()
        draw(p)
        im = p.done()
        cols = list({c[:3] for c in im.get_flattened_data()})
        d, a, b = min((sum((x - y) ** 2 for x, y in zip(a, b)) ** 0.5, a, b) for a, b in itertools.combinations(cols, 2))
        name = slug.replace('_', '-')
        if d < MIN_DISTANCE: worst.append(f'{name}: #%02x%02x%02x and #%02x%02x%02x are {d:.0f} apart' % (a + b))
        im.save(os.path.join(out, f'emoji-{name}.png'))
        print(f'emoji-{name}: {NAMES[name]}, {len(cols)} colours, nearest pair {d:.0f}')
    if worst: sys.exit('colours too close: ' + '; '.join(worst))

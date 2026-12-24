"""Draws the Emojis theme's levels (LevelSources/emojis), one pixel per cube.

Emojis of Unicode (Emoji 17.0), in Unicode's order, each on a 48 x 36 board of soft lilac: all 171 of the Smileys &
Emotion group (the faces, the cat and monkey faces, the hearts, kiss mark, hundred points, speech balloons, zzz…),
all of the People & Body group but the middle finger (the 39 hand gestures, the body parts, people, gestures, roles
and jobs, fantasy people, walking, running and sports, couples and families: 387), all 160 of the Animals & Nature
group (the animal faces and animals, birds, reptiles, sea creatures, bugs, flowers and plants), all 131 of the Food
& Drink group (fruit, vegetables, bread and meals, Asian food, sweets, drinks and the dishes), all 219 of the Travel
& Places group (the globes and maps, land and buildings, views, trains, cars, boats and aircraft, clocks at every
hour and half hour, the moon, sun, stars and weather), all 85 of the Activities group (the celebrations, medals,
sports, games, cards and the arts and crafts), all 266 of the Objects group (clothing, sound and music, phones and
computers, lights, books and paper, money, mail, office things, locks, tools, science and medicine, the household
and the rest) and all 224 of the Symbols group (signs, arrows, religious and zodiac signs, media buttons, keycaps,
letter and Japanese buttons, coloured shapes). Our own drawings from simple shapes, after what each emoji is (none
of any vendor's emoji designs); letters, digits and the symbols that are characters come from fonts on the system
(DejaVu Sans and Serif, FreeFont, WenQuanYi Zen Hei for the Japanese buttons). Where another theme has a level of
the same name, the emoji's name says Emoji (Ghost Emoji, Alien Emoji, Lion Emoji, Whale Emoji, Pizza Emoji, Rocket
Emoji, Kite Emoji, Guitar Emoji, Teacher Emoji, Plus Emoji, No Entry Emoji…).

Colours too close together merge into one when a picture is made into a level, so the script stops if any two colours
of a picture are nearer than MIN_DISTANCE (RGB).

    python3 Tools/level-art/draw_emojis.py LevelSources/emojis

The pictures are drawn 48 x 36; those whose top row and bottom row are each one colour were then made 48 x 48
by Tools/level-art/pad_to_48x48.py (six rows more above and below): run it again after drawing them.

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
# Skin that has a tone (hands, body parts, people) is painted in three colours of its own, a shade off the yellow ones,
# so it can be told from what is just yellow (sparks, a hard hat, a star). TONE says what each becomes when a picture is
# done: the emojis' yellow here, a skin tone in draw_emoji_skin_tones.py.
SKN, SKNRIM, SKNNAIL = '#ffc83e', '#e0961b', '#ffe9a9'
TONE = {SKN: YEL, SKNRIM: RIM, SKNNAIL: '#ffe9a8'}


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
        tone = {rgb(skin): rgb(c) for skin, c in TONE.items()}
        out.putdata([tone.get(c, c) for c in out.get_flattened_data()])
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

TIPS = {'i': (19, 5), 'm': (23, 3), 'r': (27, 5), 'p': (31, 9)}         # where each finger's tip is, straight up
BASE = 19                                                               # where the fingers leave the palm


class Hand:
    def __init__(self): self.parts, self.marks = [], []
    def cap(self, a, b, w=3): self.parts.append(('cap', a, b, w)); return self
    def box(self, box, r=3): self.parts.append(('box', box, r)); return self
    def oval(self, box): self.parts.append(('oval', box)); return self
    def mark(self, pts, c=SKNRIM, w=1): self.marks.append((pts, c, w)); return self
    def nail(self, x, y): self.marks.append(([(x - 1, y), (x + 1, y)], SKNNAIL, 1)); return self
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
    def draw(self, p, col=SKN, rim=SKNRIM):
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
        for pts, c, w in self.marks: p.line(pts, c if c != SKNRIM else rim, w)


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
    p.d.ellipse((9, 9, 18, 20), outline=rgb(SKNRIM))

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
    h.draw(p); p.ell((21, 16, 27, 22), SKNNAIL)                             # the fingertip, nail and all, coming at you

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
    p.line([(24, 31), (10, 16), (14, 6), (24, 12), (34, 6), (38, 16), (24, 31)], SKNRIM, 7)  # two hands bent into a heart
    p.line([(24, 31), (10, 16), (14, 6), (24, 12), (34, 6), (38, 16), (24, 31)], SKN, 5)
    for (x, y) in ((10, 16), (14, 6), (24, 12), (34, 6), (38, 16), (24, 31)): p.ell((x - 2, y - 2, x + 2, y + 2), SKN)
    p.line([(24, 13), (24, 30)], SKNRIM)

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
    h.draw(p); p.line([(24, 2), (24, 33)], SKNRIM)
    for y in (10, 14): p.line([(20, y), (28, y)], SKNRIM)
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


# ---- animals and nature --------------------------------------------------------------------------------------------

FUR, TAN, CREAM, DBRN, DGREY = '#c98a4b', '#e8b87a', '#f6e3bd', '#5a3820', '#5f6878'
PINKA, PINKD, LGRN, DGRN, SEA = '#ffa3b8', '#e0708c', '#9bd65a', '#2e7d32', '#5fb8e8'
DORG, PLUM, TEAL = '#c05a1a', '#9a8fb0', '#2a9d8f'


def oval(p, cx, cy, rx, ry, c): p.ell((cx - rx, cy - ry, cx + rx, cy + ry), c)
def dot2(p, x, y, c=BLACK): p.rect((x, y, x + 1, y + 1), c)
def legs(p, xs, y0, y1, c, w=3):
    for x in xs: p.rect((x, y0, x + w - 1, y1), c)

def quad(p, c, body, head, xs, y0, y1, lw=3, neck=None, tail=None, tw=2):
    """A four-legged animal side on, facing left."""
    if tail: p.line(tail, c, tw)
    if neck: p.poly(neck, c)
    legs(p, xs, y0, y1, c, lw); p.ell(body, c); p.ell(head, c)

def leaf(p, x0, y0, x1, y1, w, c):
    """A pointed leaf from (x0, y0) to (x1, y1), w at its widest."""
    dx, dy = x1 - x0, y1 - y0; n = math.hypot(dx, dy); nx, ny = -dy / n, dx / n
    side = [(t / 12, w * math.sin(math.pi * t / 12)) for t in range(13)]
    p.poly([(x0 + dx * t + nx * s, y0 + dy * t + ny * s) for t, s in side] +
           [(x0 + dx * t - nx * s, y0 + dy * t - ny * s) for t, s in reversed(side)], c)

def petals(p, cx, cy, n, r, pr, c, a0=-90):
    for k in range(n):
        a = math.radians(a0 + k * 360 / n); oval(p, cx + r * math.cos(a), cy + r * math.sin(a), pr, pr, c)

def spiral(p, cx, cy, r, turns, c, w=1, a0=0):
    p.line([(cx + r * t / (turns * 24) * math.cos(a0 + t * math.pi / 12), cy + r * t / (turns * 24) * math.sin(a0 + t * math.pi / 12))
            for t in range(turns * 24 + 1)], c, w)

def heart_leaf(p, cx, cy, ang, r, c):
    """One heart-shaped leaf of a clover, its point at (cx, cy), ang where it points out to."""
    a = math.radians(ang); ux, uy = math.cos(a), math.sin(a); vx, vy = -uy, ux
    for s in (-1, 1): oval(p, cx + ux * 1.7 * r + vx * s * 0.75 * r, cy + uy * 1.7 * r + vy * s * 0.75 * r, r, r, c)
    p.poly([(cx, cy), (cx + ux * 1.9 * r + vx * 1.6 * r, cy + uy * 1.9 * r + vy * 1.6 * r),
            (cx + ux * 1.9 * r - vx * 1.6 * r, cy + uy * 1.9 * r - vy * 1.6 * r)], c)


# the animal faces, front on

def n_monkey_face(p): monkey(p, None)

def n_monkey(p):
    spiral(p, 38, 14, 8, 1, MONK, 2, 0); p.line([(30, 26), (38, 22)], MONK, 2)
    p.ell((18, 14, 34, 32), MONK); p.ell((21, 18, 31, 31), MONKFACE)
    p.line([(20, 18), (12, 26), (14, 30)], MONK, 3); p.line([(30, 20), (34, 28)], MONK, 3)
    legs(p, (19, 28), 29, 34, MONK, 3)
    oval(p, 11, 9, 3, 3, MONK); oval(p, 27, 9, 3, 3, MONK); p.ell((11, 1, 27, 18), MONK); p.ell((14, 5, 24, 17), MONKFACE)
    dot2(p, 16, 9); dot2(p, 21, 9); p.arc((16, 11, 22, 15), 20, 160, INK, 1)

def n_gorilla(p):
    p.ell((6, 12, 42, 36), BLACK); p.ell((16, 16, 32, 32), DGREY)
    p.line([(10, 16), (6, 34)], BLACK, 6); p.line([(38, 16), (42, 34)], BLACK, 6)
    p.ell((14, 1, 34, 22), BLACK); p.ell((17, 7, 31, 21), DGREY)
    p.rect((18, 8, 30, 10), BLACK); dot2(p, 20, 11, WHT); dot2(p, 27, 11, WHT)
    oval(p, 22, 15, 1, 1, BLACK); oval(p, 26, 15, 1, 1, BLACK); p.line([(21, 18), (27, 18)], BLACK)

def n_orangutan(p):
    p.ell((6, 12, 42, 36), DORG); p.line([(10, 16), (4, 34)], DORG, 6); p.line([(38, 16), (44, 34)], DORG, 6)
    for x in range(8, 41, 4): p.line([(x, 26), (x - 1, 35)], BRN)
    p.ell((10, 4, 38, 24), TAN); p.ell((14, 1, 34, 22), DORG); p.ell((16, 6, 32, 22), TAN)
    dot2(p, 20, 10); dot2(p, 27, 10); oval(p, 22, 14, 1, 1, BRN); oval(p, 26, 14, 1, 1, BRN); p.arc((19, 14, 29, 20), 20, 160, BRN, 1)

def n_dog_face(p):
    p.ell((6, 6, 16, 28), DBRN); p.ell((32, 6, 42, 28), DBRN)           # floppy ears
    p.ell((11, 4, 37, 32), TAN); p.ell((16, 18, 32, 33), CREAM)        # head and muzzle
    oval(p, 18, 14, 2, 2, BLACK); oval(p, 30, 14, 2, 2, BLACK)
    p.ell((26 - 2, 27, 26 + 2, 33), PINKA)                              # the tongue
    p.ell((20, 17, 28, 22), BLACK); p.line([(24, 22), (24, 25)], BLACK)
    p.arc((18, 21, 24, 27), 0, 180, BLACK, 1); p.arc((24, 21, 30, 27), 0, 180, BLACK, 1)

def n_cat_face(p):
    def extra(p):
        p.poly([(22, 20), (26, 20), (24, 22)], PINKA)
        p.arc((19, 19, 24, 25), 0, 180, INK, 1); p.arc((24, 19, 29, 25), 0, 180, INK, 1)
        for x in (21, 24, 27): p.line([(x, 7), (x, 10)], CATRIM)
    cat(p, 'dot', 'none', extra=extra)

def n_tiger_face(p):
    for x in (12, 36): oval(p, x, 8, 5, 5, ORG); oval(p, x, 8, 2, 2, BLACK)
    p.ell((9, 4, 39, 34), ORG); p.ell((13, 19, 24, 32), WHT); p.ell((24, 19, 35, 32), WHT)
    for (a, b) in (((24, 5), (24, 10)), ((20, 6), (21, 10)), ((28, 6), (27, 10)), ((9, 16), (14, 17)), ((9, 21), (13, 21)),
                   ((39, 16), (34, 17)), ((39, 21), (35, 21))): p.line([a, b], BLACK, 2)
    oval(p, 18, 15, 2, 2, BLACK); oval(p, 30, 15, 2, 2, BLACK)
    p.poly([(21, 20), (27, 20), (24, 24)], PINKA); p.line([(24, 24), (24, 27)], BLACK)
    p.arc((19, 23, 24, 29), 0, 180, BLACK, 1); p.arc((24, 23, 29, 29), 0, 180, BLACK, 1)

def n_horse_face(p):
    p.poly([(14, 9), (16, 0), (21, 7)], FUR); p.poly([(34, 9), (32, 0), (27, 7)], FUR)
    p.ell((14, 3, 34, 24), FUR); p.ell((16, 12, 32, 35), FUR); p.ell((17, 22, 31, 35), TAN)
    p.ell((18, 1, 30, 10), DBRN)                                        # the forelock
    p.poly([(22, 11), (26, 11), (24, 20)], WHT)                         # the blaze
    oval(p, 17, 14, 2, 2, BLACK); oval(p, 31, 14, 2, 2, BLACK)
    oval(p, 21, 30, 1, 2, DBRN); oval(p, 27, 30, 1, 2, DBRN)

def n_cow_face(p):
    p.poly([(15, 8), (11, 0), (19, 5)], CREAM); p.poly([(33, 8), (37, 0), (29, 5)], CREAM)
    p.ell((3, 8, 15, 16), WHT); p.ell((33, 8, 45, 16), WHT); p.ell((5, 10, 12, 14), PINKA); p.ell((36, 10, 43, 14), PINKA)
    p.ell((12, 3, 36, 30), WHT); p.ell((11, 2, 23, 17), BLACK); p.ell((29, 6, 35, 13), BLACK)
    oval(p, 18, 13, 2, 2, WHT); oval(p, 18, 13, 1, 1, BLACK); oval(p, 30, 13, 1, 1, BLACK)
    p.ell((13, 19, 35, 34), PINKA); oval(p, 19, 26, 2, 3, PINKD); oval(p, 29, 26, 2, 3, PINKD)

def n_pig_face(p):
    p.poly([(11, 11), (9, 1), (19, 6)], PINKD); p.poly([(37, 11), (39, 1), (29, 6)], PINKD)
    p.ell((9, 3, 39, 33), PINKA); oval(p, 17, 14, 2, 2, BLACK); oval(p, 31, 14, 2, 2, BLACK)
    p.ell((16, 18, 32, 29), PINKD); oval(p, 21, 23, 1, 2, MOUTH); oval(p, 27, 23, 1, 2, MOUTH)

def n_mouse_face(p):
    for x in (11, 37): oval(p, x, 10, 9, 9, GREY); oval(p, x, 10, 5, 5, PINKA)
    p.ell((12, 8, 36, 33), GREY); oval(p, 19, 19, 2, 2, BLACK); oval(p, 29, 19, 2, 2, BLACK)
    for s in (-1, 1):
        for dy in (-1, 2): p.line([(24 + 4 * s, 27), (24 + 15 * s, 27 + 2 * dy)], DGREY)
    oval(p, 24, 26, 2, 2, PINKA)

def n_rabbit_face(p):
    for x in (18, 30): p.ell((x - 5, 0, x + 4, 21), WHT); p.ell((x - 3, 3, x + 2, 18), PINKA)
    p.ell((11, 12, 37, 35), WHT); oval(p, 18, 22, 2, 2, BLACK); oval(p, 30, 22, 2, 2, BLACK)
    p.poly([(22, 26), (26, 26), (24, 28)], PINKD); p.line([(24, 28), (24, 30)], GREY)
    for s in (-1, 1): p.line([(24 + 5 * s, 28), (24 + 14 * s, 26)], GREY); p.line([(24 + 5 * s, 30), (24 + 14 * s, 31)], GREY)

def pointed_face(p, c, inner, cheek, tip=None):
    p.poly([(10, 15), (11, 1), (21, 8)], c); p.poly([(38, 15), (37, 1), (27, 8)], c)
    p.poly([(13, 11), (13, 5), (18, 9)], inner); p.poly([(35, 11), (35, 5), (30, 9)], inner)
    if tip: p.poly([(11, 1), (10, 6), (14, 4)], tip); p.poly([(37, 1), (38, 6), (34, 4)], tip)
    p.ell((8, 6, 40, 28), c)
    p.poly([(8, 17), (24, 20), (40, 17), (31, 32), (17, 32)], cheek)
    p.poly([(19, 20), (29, 20), (27, 32), (21, 32)], cheek)
    oval(p, 17, 15, 2, 2, BLACK); oval(p, 31, 15, 2, 2, BLACK); p.ell((21, 27, 27, 32), BLACK)

def n_wolf(p): pointed_face(p, GREY, DGREY, WHT)
def n_fox(p): pointed_face(p, ORG, BLACK, WHT, BLACK)

def n_raccoon(p):
    for x in (13, 35): oval(p, x, 8, 6, 6, GREY); oval(p, x, 8, 3, 3, WHT)
    p.ell((8, 5, 40, 32), GREY); p.ell((13, 12, 35, 33), WHT)
    p.poly([(9, 14), (39, 14), (37, 23), (28, 20), (20, 20), (11, 23)], BLACK)
    p.poly([(22, 6), (26, 6), (25, 15), (23, 15)], GREY)
    oval(p, 18, 17, 1, 1, WHT); oval(p, 30, 17, 1, 1, WHT); p.ell((21, 25, 27, 30), BLACK)

def n_lion(p):
    for k in range(14):
        a = math.radians(k * 360 / 14); oval(p, 24 + 15 * math.cos(a), 19 + 14 * math.sin(a), 5, 5, DORG)
    oval(p, 24, 19, 16, 15, DORG)
    oval(p, 14, 10, 4, 4, YEL); oval(p, 34, 10, 4, 4, YEL); oval(p, 24, 20, 11, 11, YEL)
    p.ell((17, 21, 31, 31), CREAM); oval(p, 19, 17, 2, 2, BLACK); oval(p, 29, 17, 2, 2, BLACK)
    p.poly([(21, 21), (27, 21), (24, 25)], INK); p.arc((19, 23, 24, 28), 0, 180, INK, 1); p.arc((24, 23, 29, 28), 0, 180, INK, 1)

def bear_face(p, c, inner, muzzle, rim=None):
    for x in (12, 36):
        if rim: oval(p, x, 8, 7, 7, rim)
        oval(p, x, 8, 6, 6, c); oval(p, x, 8, 3, 3, inner)
    if rim: p.ell((7, 4, 41, 34), rim)
    p.ell((8, 5, 40, 33), c); p.ell((16, 18, 32, 32), muzzle)
    oval(p, 17, 15, 2, 2, BLACK); oval(p, 31, 15, 2, 2, BLACK)
    p.ell((20, 19, 28, 24), BLACK); p.line([(24, 24), (24, 27)], BLACK)
    p.arc((19, 23, 24, 29), 0, 180, BLACK, 1); p.arc((24, 23, 29, 29), 0, 180, BLACK, 1)

def n_bear(p): bear_face(p, BRN, TAN, TAN)
def n_polar_bear(p): bear_face(p, WHT, GREY, WHT, GREY)

def n_koala(p):
    for x in (9, 39): oval(p, x, 12, 9, 9, GREY); oval(p, x, 12, 5, 5, WHT)
    p.ell((10, 5, 38, 33), GREY); oval(p, 17, 15, 2, 2, BLACK); oval(p, 31, 15, 2, 2, BLACK)
    p.ell((19, 14, 29, 28), BLACK)

def n_panda(p):
    oval(p, 12, 8, 6, 6, BLACK); oval(p, 36, 8, 6, 6, BLACK); p.ell((8, 5, 40, 33), WHT)
    for s in (-1, 1):
        p.poly([(24 + 3 * s, 15), (24 + 11 * s, 11), (24 + 12 * s, 19), (24 + 6 * s, 22)], BLACK)
        oval(p, 24 + 8 * s, 16, 1, 1, WHT)
    p.ell((21, 22, 27, 26), BLACK); p.arc((19, 24, 24, 30), 0, 180, BLACK, 1); p.arc((24, 24, 29, 30), 0, 180, BLACK, 1)

def n_hamster(p):
    oval(p, 12, 9, 5, 5, TAN); oval(p, 36, 9, 5, 5, TAN); oval(p, 12, 9, 2, 2, PINKA); oval(p, 36, 9, 2, 2, PINKA)
    p.ell((6, 5, 42, 34), TAN); p.ell((6, 17, 22, 34), CREAM); p.ell((26, 17, 42, 34), CREAM); p.ell((17, 22, 31, 34), CREAM)
    oval(p, 17, 15, 2, 2, BLACK); oval(p, 31, 15, 2, 2, BLACK); oval(p, 24, 21, 2, 1, PINKD)
    p.arc((20, 20, 24, 25), 0, 180, INK, 1); p.arc((24, 20, 28, 25), 0, 180, INK, 1)

def n_frog(p):
    oval(p, 14, 10, 7, 7, GRN); oval(p, 34, 10, 7, 7, GRN); p.ell((5, 11, 43, 34), GRN)
    for x in (14, 34): oval(p, x, 10, 5, 5, WHT); oval(p, x, 10, 2, 3, BLACK)
    p.chord((9, 16, 39, 34), 20, 160, LGRN); p.arc((9, 12, 39, 30), 20, 160, DGRN, 2)
    oval(p, 10, 25, 3, 2, PINKA); oval(p, 38, 25, 3, 2, PINKA); dot2(p, 21, 19, DGRN); dot2(p, 26, 19, DGRN)

def n_dragon_face(p):
    for s in (-1, 1): p.poly([(24 + 8 * s, 8), (24 + 17 * s, 0), (24 + 13 * s, 10)], CREAM)
    for x in (18, 24, 30): p.poly([(x - 3, 6), (x, 0), (x + 3, 6)], RED)
    p.ell((10, 4, 38, 26), GRN); p.ell((12, 16, 36, 34), LGRN)
    for s in (-1, 1): oval(p, 24 + 8 * s, 12, 3, 3, YEL); p.rect((24 + 8 * s, 10, 24 + 8 * s, 14), BLACK)
    oval(p, 20, 21, 2, 2, DGRN); oval(p, 28, 21, 2, 2, DGRN)
    p.line([(16, 29), (32, 29)], DGRN, 2)
    for x in (18, 30): p.poly([(x - 1, 29), (x + 1, 29), (x, 32)], WHT)

def n_unicorn(p):
    p.poly([(28, 4), (40, 8), (47, 35), (36, 35), (32, 14)], PUR)          # the mane
    p.poly([(31, 6), (37, 9), (42, 35), (39, 35), (33, 14)], PINKA)
    p.poly([(22, 14), (33, 10), (38, 35), (22, 35)], WHT)                  # the neck
    p.ell((13, 5, 33, 22), WHT); p.ell((3, 12, 19, 26), WHT)               # head and muzzle
    p.poly([(27, 7), (31, 0), (32, 9)], WHT)                               # the ear
    p.poly([(17, 7), (22, 5), (12, 0)], GOLD); p.line([(15, 4), (18, 3)], WHT); p.line([(17, 6), (20, 4)], WHT)
    oval(p, 20, 12, 1, 2, BLACK); oval(p, 7, 20, 1, 1, GREY)

def n_moose(p):
    for s in (-1, 1):
        cx = 24 + 13 * s
        oval(p, cx, 7, 9, 4, TAN)
        for k in range(4): p.poly([(cx - 8 + k * 5, 6), (cx - 7 + k * 5, 0), (cx - 4 + k * 5, 5)], TAN)
    p.poly([(16, 10), (11, 7), (16, 13)], BRN); p.poly([(32, 10), (37, 7), (32, 13)], BRN)
    p.ell((16, 6, 32, 22), BRN); p.ell((15, 15, 33, 35), BRN); p.ell((17, 25, 31, 35), DBRN)
    oval(p, 19, 14, 2, 2, BLACK); oval(p, 29, 14, 2, 2, BLACK); oval(p, 21, 30, 1, 2, BLACK); oval(p, 27, 30, 1, 2, BLACK)

def n_donkey(p):
    for s in (-1, 1): p.poly([(24 + 4 * s, 9), (24 + 12 * s, 0), (24 + 15 * s, 2), (24 + 9 * s, 12)], GREY)
    for s in (-1, 1): p.poly([(24 + 6 * s, 9), (24 + 12 * s, 2), (24 + 13 * s, 4), (24 + 9 * s, 10)], DGREY)
    p.ell((14, 6, 34, 26), GREY); p.ell((16, 16, 32, 35), GREY); p.ell((17, 24, 31, 35), WHT)
    p.ell((19, 3, 29, 11), DGREY)
    oval(p, 18, 15, 2, 2, BLACK); oval(p, 30, 15, 2, 2, BLACK); oval(p, 21, 30, 1, 2, DGREY); oval(p, 27, 30, 1, 2, DGREY)

def n_boar(p):
    p.poly([(11, 12), (9, 1), (19, 7)], DBRN); p.poly([(37, 12), (39, 1), (29, 7)], DBRN)
    for x in range(16, 33, 3): p.poly([(x - 2, 6), (x, 0), (x + 2, 6)], DBRN)
    p.ell((8, 4, 40, 33), BRN); oval(p, 17, 14, 2, 2, BLACK); oval(p, 31, 14, 2, 2, BLACK)
    p.ell((16, 18, 32, 29), TAN); oval(p, 21, 23, 1, 2, BLACK); oval(p, 27, 23, 1, 2, BLACK)
    p.poly([(15, 27), (17, 26), (13, 19)], WHT); p.poly([(33, 27), (31, 26), (35, 19)], WHT)

def n_pig_nose(p):
    p.ell((6, 4, 42, 32), PINKD); p.ell((9, 7, 39, 29), PINKA)
    p.ell((14, 11, 21, 25), MOUTH); p.ell((27, 11, 34, 25), MOUTH)


# animals side on, facing left

def dog_body(p, c, ear=DBRN):
    quad(p, c, (14, 13, 38, 24), (5, 4, 18, 16), (15, 20, 30, 35), 20, 32, neck=[(11, 9), (21, 13), (19, 21), (10, 16)],
         tail=[(37, 16), (42, 10), (43, 6)])
    p.ell((1, 9, 11, 16), c); oval(p, 2, 11, 1, 1, BLACK)
    p.poly([(11, 4), (16, 5), (16, 15), (12, 13)], ear); dot2(p, 8, 8)

def n_dog(p): dog_body(p, FUR)

def n_guide_dog(p):
    dog_body(p, TAN, FUR)
    p.line([(20, 13), (20, 23)], RED, 2); p.line([(28, 13), (28, 23)], RED, 2); p.line([(20, 15), (28, 15)], RED, 2)
    p.line([(24, 14), (28, 4), (34, 4), (36, 8)], BLACK, 2)

def n_service_dog(p):
    dog_body(p, FUR); p.rrect((19, 12, 33, 22), RED, 2); p.rect((22, 16, 30, 18), WHT); p.rect((25, 13, 27, 21), WHT)

def n_poodle(p):
    legs(p, (16, 21, 31, 35), 19, 30, GREY, 2)
    for x in (16, 21, 31, 35): oval(p, x + 1, 31, 2, 2, GREY)
    p.rect((16, 14, 36, 20), GREY); p.ell((9, 9, 23, 22), GREY); p.ell((29, 10, 41, 21), GREY)
    p.line([(40, 13), (43, 6)], GREY, 2); oval(p, 44, 5, 3, 3, GREY)
    p.ell((6, 0, 17, 9), GREY); p.ell((6, 4, 16, 13), GREY); p.ell((1, 7, 10, 12), GREY)
    p.ell((12, 4, 17, 15), DGREY); dot2(p, 8, 7); oval(p, 2, 9, 1, 1, BLACK)

def cat_body(p, c, mark, eye=BLACK):
    quad(p, c, (14, 15, 37, 25), (4, 6, 17, 18), (15, 20, 30, 34), 22, 32)
    p.line([(36, 18), (41, 12), (41, 6), (44, 3)], c, 3)
    p.poly([(5, 9), (6, 1), (11, 7)], c); p.poly([(10, 7), (15, 1), (16, 10)], c)
    dot2(p, 8, 10, eye); dot2(p, 13, 10, eye); oval(p, 10, 14, 1, 1, PINKA)
    for s in (-1, 1): p.line([(7, 15), (1, 15 + 2 * s)], mark); p.line([(13, 15), (19, 15 + 2 * s)], mark)

def n_cat(p):
    cat_body(p, CAT, CATRIM)
    for x in (21, 25, 29): p.line([(x, 15), (x + 1, 19)], CATRIM, 2)

def n_black_cat(p): cat_body(p, BLACK, GREY, YEL)

def big_cat(p, c, belly):
    quad(p, c, (13, 12, 39, 25), (3, 6, 17, 19), (15, 20, 31, 36), 21, 32, tail=[(38, 17), (43, 22), (45, 30), (47, 31)], tw=3)
    p.ell((16, 19, 36, 25), belly); oval(p, 6, 7, 3, 3, c); oval(p, 13, 7, 3, 3, c)
    dot2(p, 7, 11); dot2(p, 12, 11); p.ell((5, 13, 14, 19), belly); oval(p, 9, 14, 1, 1, BLACK)

def n_tiger(p):
    big_cat(p, ORG, WHT)
    for x in (18, 23, 28, 33): p.line([(x, 12), (x + 2, 19)], BLACK, 2)
    for x in (16, 32): p.line([(x, 24), (x + 2, 26)], BLACK)
    p.line([(42, 21), (44, 20)], BLACK, 2); p.line([(45, 27), (47, 27)], BLACK, 2)

def n_leopard(p):
    big_cat(p, TAN, CREAM)
    for (x, y) in ((18, 15), (24, 13), (30, 15), (35, 17), (21, 20), (27, 19), (33, 21), (8, 9), (16, 28), (33, 28)):
        p.rect((x, y, x + 1, y + 1), DBRN)

def hoofed(p, c, body=(14, 10, 38, 23), legs_at=(15, 20, 30, 35), legtop=18, head=(2, 3, 14, 13), neck=None, tail=None,
           hoof=DBRN, lw=3):
    quad(p, c, body, head, legs_at, legtop, 33, lw, neck, tail)
    for x in legs_at: p.rect((x, 32, x + lw - 1, 33), hoof)

def n_horse(p):
    p.line([(37, 13), (42, 18), (46, 26)], DBRN, 3)
    p.poly([(15, 12), (6, 16), (3, 13)], FUR); p.poly([(33, 18), (43, 25), (44, 28), (31, 22)], FUR)   # legs flying
    p.poly([(17, 18), (13, 28), (10, 30), (15, 18)], FUR); p.poly([(31, 18), (27, 28), (24, 31), (29, 18)], FUR)
    p.ell((13, 9, 39, 22), FUR); p.poly([(12, 13), (8, 3), (14, 0), (21, 11)], FUR); p.ell((1, 1, 13, 9), FUR)
    p.poly([(10, 1), (14, 0), (21, 11), (17, 12)], DBRN); p.poly([(10, 0), (12, -3), (13, 1)], FUR); dot2(p, 6, 3)
    for (x, y) in ((3, 15), (10, 30), (24, 31), (44, 27)): p.rect((x - 1, y - 1, x + 1, y), DBRN)

def n_zebra(p):
    hoofed(p, WHT, neck=[(4, 9), (12, 4), (22, 12), (13, 18)], hoof=BLACK, tail=[(37, 14), (42, 22)])
    p.line([(11, 3), (20, 11)], BLACK, 2); p.rect((1, 9, 5, 13), BLACK); dot2(p, 7, 6)
    for x in (18, 22, 26, 30, 34): p.line([(x, 11), (x - 2, 21)], BLACK, 2)
    for x in (9, 13): p.line([(x, 8), (x + 2, 14)], BLACK, 2)
    for x in (15, 20, 30, 35): p.line([(x, 25), (x + 2, 25)], BLACK); p.line([(x, 28), (x + 2, 28)], BLACK)

def n_deer(p):
    hoofed(p, FUR, neck=[(4, 11), (11, 7), (20, 13), (13, 19)], head=(2, 6, 13, 15), tail=[(38, 13), (41, 12)])
    p.ell((1, 9, 6, 14), FUR); dot2(p, 1, 10, BLACK); dot2(p, 8, 8)
    for s in (0, 1):
        x = 6 + s * 5; p.line([(x, 6), (x - 2 + s * 5, 0)], DBRN, 2); p.line([(x - 1 + s * 3, 3), (x - 4 + s * 7, 2)], DBRN)
    for (x, y) in ((20, 13), (25, 12), (30, 13), (23, 16), (28, 16)): dot2(p, x, y, CREAM)
    p.poly([(9, 7), (13, 4), (13, 8)], FUR)

def n_bison(p):
    hoofed(p, DBRN, body=(13, 9, 40, 25), head=(3, 12, 17, 27), legs_at=(15, 20, 31, 36), legtop=22, hoof=BLACK)
    oval(p, 20, 11, 9, 7, BRN); p.ell((5, 21, 13, 31), BLACK); p.ell((10, 10, 22, 26), BRN)
    p.line([(8, 13), (5, 9), (7, 7)], CREAM, 2); dot2(p, 8, 16, BLACK); p.line([(40, 15), (43, 22)], DBRN, 2)

def horned_beast(p, c):
    hoofed(p, c, body=(14, 9, 40, 23), head=(2, 8, 15, 20), neck=[(8, 9), (16, 9), (18, 18), (10, 18)], legs_at=(16, 21, 31, 36),
           tail=[(39, 13), (42, 21)])
    oval(p, 5, 16, 4, 3, c); dot2(p, 7, 12)

def n_ox(p):
    horned_beast(p, FUR); p.ell((1, 13, 9, 20), TAN); oval(p, 3, 16, 1, 1, DBRN)
    p.line([(6, 8), (2, 4), (1, 0)], CREAM, 2); p.line([(11, 8), (15, 4), (16, 0)], CREAM, 2)

def n_water_buffalo(p):
    horned_beast(p, DGREY); oval(p, 3, 16, 1, 1, BLACK)
    p.arc((0, 2, 12, 12), 180, 330, CREAM, 2); p.arc((6, 2, 18, 12), 210, 360, CREAM, 2)

def n_cow(p):
    horned_beast(p, WHT)
    for b in ((18, 10, 26, 16), (30, 12, 37, 19), (21, 17, 27, 22), (3, 8, 9, 13)): p.ell(b, BLACK)
    p.ell((1, 13, 9, 20), PINKA); oval(p, 3, 16, 1, 1, PINKD); p.ell((26, 21, 32, 26), PINKA)
    p.line([(6, 8), (5, 5)], CREAM, 2); p.line([(11, 8), (12, 5)], CREAM, 2); dot2(p, 7, 12, BLACK)

def n_pig(p):
    quad(p, PINKA, (12, 9, 40, 27), (3, 9, 17, 23), (16, 21, 31, 35), 24, 32, lw=3)
    p.ell((1, 13, 7, 20), PINKD); dot2(p, 2, 15, MOUTH); dot2(p, 2, 18, MOUTH)
    p.poly([(10, 10), (14, 3), (16, 11)], PINKD); dot2(p, 9, 13)
    spiral(p, 42, 13, 4, 1, PINKD, 2, math.pi)

def woolly(p, c, at):
    for (x, y) in at: oval(p, x, y, 4, 4, c)

def n_ram(p):
    legs(p, (16, 21, 31, 36), 20, 33, DGREY)
    woolly(p, WHT, [(x, y) for x in range(16, 41, 5) for y in (11, 16, 21)]); p.ell((14, 9, 41, 24), WHT)
    p.ell((2, 9, 14, 21), CREAM); p.ell((0, 14, 8, 21), CREAM); dot2(p, 4, 12); oval(p, 1, 17, 1, 1, DBRN)
    oval(p, 11, 11, 5, 5, BRN); spiral(p, 11, 11, 4, 2, TAN, 1)

def n_ewe(p):
    legs(p, (16, 21, 31, 36), 20, 33, BLACK)
    woolly(p, WHT, [(x, y) for x in range(16, 41, 5) for y in (11, 16, 21)]); p.ell((14, 9, 41, 24), WHT)
    oval(p, 10, 10, 6, 5, WHT); p.ell((1, 9, 12, 21), BLACK); p.poly([(9, 11), (15, 13), (10, 15)], BLACK)
    dot2(p, 5, 13, WHT)

def n_goat(p):
    hoofed(p, WHT, body=(15, 11, 39, 23), head=(3, 5, 14, 15), neck=[(6, 8), (13, 7), (20, 15), (13, 18)], hoof=GREY,
           tail=[(38, 13), (41, 9)])
    p.ell((1, 9, 8, 16), WHT); p.poly([(3, 15), (7, 15), (5, 22)], GREY)
    p.arc((7, 0, 19, 12), 180, 320, GREY, 2); dot2(p, 7, 8); p.poly([(11, 7), (16, 7), (15, 10)], GREY)

def camel(p, humps):
    legs(p, (16, 21, 31, 36), 20, 33, TAN, 3)
    p.ell((13, 12, 41, 24), TAN)
    for x in humps: oval(p, x, 12, 6, 7, TAN)
    p.line([(15, 17), (8, 13), (7, 6)], TAN, 4); p.ell((1, 3, 11, 10), TAN); dot2(p, 4, 5); oval(p, 9, 3, 1, 1, TAN)
    p.line([(40, 16), (43, 23)], TAN, 2)
    for x in (16, 21, 31, 36): p.rect((x, 32, x + 2, 33), FUR)

def n_camel(p): camel(p, (27,))
def n_two_hump_camel(p): camel(p, (22, 34))

def n_llama(p):
    legs(p, (16, 21, 31, 36), 20, 33, CREAM, 3); p.ell((14, 13, 41, 25), CREAM); oval(p, 41, 16, 2, 3, CREAM)
    p.rect((11, 5, 17, 20), CREAM); p.ell((4, 1, 18, 10), CREAM); p.ell((2, 4, 9, 10), CREAM)
    p.poly([(12, 2), (13, -4), (16, 2)], CREAM); dot2(p, 8, 4); dot2(p, 3, 7, DBRN)
    p.rect((11, 14, 17, 16), RED); p.rect((11, 17, 17, 18), BLU)

def n_giraffe(p):
    quad(p, YEL, (18, 18, 40, 27), (4, 1, 15, 9), (19, 24, 33, 37), 24, 35, lw=2, neck=[(9, 5), (15, 4), (26, 21), (19, 22)],
         tail=[(40, 20), (43, 26)])
    p.ell((1, 4, 8, 9), YEL); dot2(p, 8, 3)
    for x in (8, 12): p.line([(x, 1), (x, -2)], BRN, 2)
    for (x, y) in ((22, 20), (28, 19), (34, 20), (25, 24), (31, 24), (37, 23), (13, 9), (16, 14), (20, 17), (11, 5)): p.ell((x - 1, y - 1, x + 1, y + 1), BRN)

def n_elephant(p):
    quad(p, GREY, (14, 7, 42, 27), (4, 3, 22, 19), (16, 22, 32, 37), 22, 33, lw=4, tail=[(41, 13), (44, 20)])
    p.line([(6, 14), (3, 22), (3, 29), (6, 31)], GREY, 4); p.ell((13, 4, 25, 20), DGREY); dot2(p, 9, 9)
    p.line([(9, 16), (6, 20)], WHT, 2)

def n_mammoth(p):
    quad(p, BRN, (14, 5, 42, 26), (4, 1, 22, 18), (16, 22, 32, 37), 22, 33, lw=4, tail=[(41, 12), (44, 19)])
    p.line([(6, 12), (3, 20), (3, 28), (6, 31)], BRN, 4); oval(p, 18, 4, 6, 4, BRN)
    for x in range(18, 42, 4): p.line([(x, 21), (x - 1, 27)], DBRN)
    p.arc((5, 10, 21, 26), 60, 200, CREAM, 2); dot2(p, 9, 7)

def n_rhinoceros(p):
    hoofed(p, GREY, body=(13, 9, 41, 26), head=(2, 10, 18, 23), legs_at=(15, 21, 31, 37), legtop=22, hoof=DGREY, lw=4,
           tail=[(40, 14), (43, 20)])
    p.poly([(2, 13), (3, 3), (8, 12)], CREAM); p.poly([(8, 11), (9, 6), (11, 11)], CREAM)
    p.poly([(13, 10), (15, 5), (17, 11)], GREY); dot2(p, 11, 14); p.line([(16, 12), (18, 24)], DGREY)

def n_hippopotamus(p):
    quad(p, PLUM, (12, 9, 42, 29), (1, 8, 21, 28), (16, 22, 32, 37), 24, 33, lw=4)
    oval(p, 15, 8, 2, 2, PLUM); dot2(p, 12, 11); dot2(p, 3, 13, DGREY); p.line([(2, 22), (13, 23)], DGREY)
    p.rect((4, 22, 5, 24), WHT); p.rect((9, 23, 10, 25), WHT)

def n_mouse(p):
    p.line([(36, 24), (42, 26), (46, 22)], PINKA, 1); legs(p, (15, 28), 26, 29, PINKA, 2)
    p.poly([(4, 21), (20, 12), (38, 18), (38, 27), (12, 27)], GREY); oval(p, 26, 20, 12, 8, GREY)
    oval(p, 15, 12, 4, 4, GREY); oval(p, 15, 12, 2, 2, PINKA); dot2(p, 10, 17); oval(p, 4, 21, 1, 1, PINKA)

def n_rat(p):
    p.line([(37, 23), (43, 26), (47, 22)], PINKA, 2); legs(p, (13, 30), 25, 30, PINKA, 2)
    p.poly([(1, 21), (17, 10), (38, 15), (39, 27), (10, 27)], DGREY); oval(p, 27, 19, 12, 9, DGREY)
    oval(p, 15, 10, 4, 4, DGREY); oval(p, 15, 10, 2, 2, PINKA); dot2(p, 8, 15); oval(p, 1, 21, 1, 1, PINKA)

def n_rabbit(p):
    p.ell((14, 14, 38, 32), GREY); p.ell((30, 24, 40, 33), GREY); oval(p, 39, 20, 3, 3, WHT)
    p.ell((6, 8, 21, 21), GREY); p.ell((3, 13, 12, 21), GREY); p.rect((14, 28, 20, 32), GREY)
    leaf(p, 15, 10, 22, -2, 3, GREY); leaf(p, 16, 9, 21, 1, 1, PINKA)
    dot2(p, 10, 13); oval(p, 4, 17, 1, 1, PINKA)
def n_chipmunk(p):
    p.ell((28, 2, 44, 30), FUR); p.ell((31, 6, 41, 26), TAN)              # the bushy tail
    p.ell((14, 12, 32, 33), FUR); p.ell((8, 3, 24, 18), FUR); p.ell((4, 9, 14, 17), FUR)
    p.ell((18, 18, 28, 32), CREAM); oval(p, 20, 4, 3, 3, FUR)
    for (a, b) in (((10, 8), (21, 10)), ((24, 15), (30, 28))): p.line([a, b], DBRN, 2)
    p.line([(10, 11), (20, 13)], WHT); dot2(p, 13, 8); oval(p, 4, 13, 1, 1, DBRN)
    p.ell((13, 18, 19, 24), DBRN); legs(p, (16, 26), 31, 33, FUR, 4)

def n_beaver(p):
    p.ell((32, 20, 47, 30), DBRN)
    for x in (36, 40, 44): p.line([(x, 21), (x, 29)], BLACK)
    p.ell((10, 10, 38, 30), BRN); p.ell((2, 8, 18, 22), BRN); oval(p, 14, 8, 2, 2, BRN)
    dot2(p, 8, 12); oval(p, 3, 15, 2, 1, BLACK); p.rect((4, 19, 7, 23), WHT)
    legs(p, (14, 28), 28, 32, DBRN, 5)

def n_hedgehog(p):
    for k in range(11):
        a = math.radians(180 + k * 18); x, y = 26 + 19 * math.cos(a), 25 + 17 * math.sin(a)
        p.poly([(26 + 13 * math.cos(a - 0.2), 25 + 12 * math.sin(a - 0.2)), (x, y), (26 + 13 * math.cos(a + 0.2), 25 + 12 * math.sin(a + 0.2))], DBRN)
    p.ell((8, 9, 44, 33), DBRN); p.ell((12, 13, 40, 31), BRN)
    p.ell((3, 18, 18, 32), TAN); p.ell((0, 23, 7, 29), TAN); oval(p, 1, 26, 1, 1, BLACK); dot2(p, 8, 22)
    legs(p, (12, 30), 31, 33, TAN, 3)

def n_bat(p):
    for s in (-1, 1):
        p.poly([(24, 12), (24 + 23 * s, 6), (24 + 21 * s, 17), (24 + 17 * s, 14), (24 + 14 * s, 21), (24 + 9 * s, 17), (24 + 5 * s, 24)], PUR)
    p.ell((18, 9, 30, 28), PUR); p.poly([(19, 11), (19, 3), (23, 9)], PUR); p.poly([(29, 11), (29, 3), (25, 9)], PUR)
    oval(p, 21, 14, 1, 1, WHT); oval(p, 27, 14, 1, 1, WHT); p.rect((21, 19, 22, 21), WHT); p.rect((26, 19, 27, 21), WHT)

def n_sloth(p):
    p.rect((0, 3, 47, 6), BRN)
    p.line([(17, 18), (13, 6)], TAN, 4); p.line([(31, 18), (35, 6)], TAN, 4)
    p.ell((12, 13, 36, 34), TAN); p.ell((15, 14, 33, 30), CREAM)
    for s in (-1, 1): p.poly([(24 + 2 * s, 21), (24 + 8 * s, 18), (24 + 9 * s, 21), (24 + 4 * s, 23)], DBRN)
    oval(p, 24, 22, 2, 1, BLACK); p.arc((21, 22, 27, 27), 20, 160, BLACK, 1)
    for x in (11, 13, 15, 33, 35, 37): p.line([(x, 3), (x, 7)], DBRN)

def n_otter(p):
    p.rect((0, 24, 47, 35), SEA); p.line([(2, 28), (8, 27), (14, 28)], WHT); p.line([(34, 31), (40, 30), (46, 31)], WHT)
    p.ell((10, 15, 44, 27), BRN); p.ell((1, 9, 17, 24), BRN); p.ell((4, 15, 14, 24), TAN)
    oval(p, 6, 10, 2, 2, BRN); dot2(p, 5, 14); dot2(p, 11, 14); oval(p, 9, 18, 1, 1, BLACK)
    oval(p, 21, 15, 4, 3, CREAM); oval(p, 18, 16, 2, 2, BRN); oval(p, 25, 16, 2, 2, BRN)

def n_skunk(p):
    p.ell((26, 0, 46, 22), BLACK); p.ell((31, 3, 40, 18), WHT); p.ell((33, 6, 38, 16), BLACK)
    p.ell((8, 14, 38, 31), BLACK); p.poly([(10, 15), (34, 15), (34, 18), (10, 18)], WHT)
    p.ell((1, 14, 15, 27), BLACK); p.line([(6, 14), (12, 17)], WHT, 2); dot2(p, 5, 19, WHT); oval(p, 1, 22, 1, 1, PINKA)
    legs(p, (12, 30), 29, 33, BLACK, 3)

def n_kangaroo(p):
    p.line([(24, 30), (34, 33), (46, 34)], FUR, 4)
    p.ell((14, 10, 30, 32), FUR); p.ell((18, 16, 27, 29), TAN)
    p.ell((18, 22, 34, 34), FUR); p.rect((10, 32, 28, 34), FUR)
    p.ell((8, 0, 22, 12), FUR); p.ell((3, 5, 12, 11), FUR)
    p.poly([(15, 2), (16, -6), (20, 2)], FUR); p.poly([(18, 3), (21, -5), (23, 3)], FUR)
    dot2(p, 12, 4); oval(p, 3, 8, 1, 1, BLACK)
    p.line([(16, 15), (11, 20), (9, 19)], FUR, 2)
def n_badger(p):
    quad(p, GREY, (12, 13, 42, 28), (1, 13, 18, 27), (15, 22, 33, 38), 25, 32, lw=4, tail=[(41, 19), (45, 22)])
    p.ell((1, 13, 18, 27), WHT); p.poly([(4, 15), (16, 15), (16, 21), (6, 19)], BLACK); p.poly([(5, 22), (12, 24), (16, 22), (16, 26), (6, 26)], BLACK)
    p.line([(3, 19), (17, 17)], WHT); oval(p, 2, 20, 1, 1, BLACK); dot2(p, 10, 18, WHT)

def n_paw_prints(p):
    for (x, y) in ((14, 24), (32, 12)):
        p.ell((x - 5, y - 3, x + 5, y + 5), INK)
        for (dx, dy) in ((-6, -4), (-2, -8), (3, -8), (7, -4)): oval(p, x + dx, y + dy, 2, 2, INK)


# birds

def n_turkey(p):
    for (r, c) in ((18, RED), (15, ORG), (12, YEL), (9, DBRN)): p.chord((26 - r, 18 - r, 26 + r, 18 + r), 180, 360, c)
    for k in range(7): a = math.radians(190 + k * 26.6); p.line([(26, 18), (26 + 18 * math.cos(a), 18 + 18 * math.sin(a))], DBRN)
    p.ell((14, 13, 36, 31), BRN); legs(p, (21, 28), 30, 34, ORG, 2)
    p.line([(17, 17), (12, 8)], GREY, 3); oval(p, 11, 7, 3, 3, GREY); p.poly([(8, 7), (5, 8), (8, 9)], YEL)
    p.ell((9, 9, 12, 15), RED); dot2(p, 11, 6)

def bird_side(p, body, wing, beak, legc=ORG, tailc=None, head=None):
    p.poly([(34, 18), (46, 14), (46, 22)], tailc or body)
    legs(p, (20, 26), 27, 33, legc, 2); p.rect((18, 32, 22, 33), legc); p.rect((24, 32, 28, 33), legc)
    p.ell((12, 10, 38, 30), body); p.ell((5, 2, 21, 18), head or body)
    p.poly([(6, 8), (0, 11), (6, 13)], beak); dot2(p, 10, 8)
    p.ell((20, 14, 36, 25), wing)

def n_chicken(p):
    for x in (9, 12, 15): oval(p, x, 2, 2, 2, RED)
    bird_side(p, WHT, GREY, YEL, YEL); p.ell((4, 11, 8, 17), RED)

def n_rooster(p):
    for (r, c) in ((13, BLACK), (9, GRN)): p.chord((36 - r, 18 - r, 36 + r, 18 + r), 250, 420, c)
    for x in (8, 11, 14, 17): oval(p, x, 1, 2, 2, RED)
    bird_side(p, ORG, DORG, YEL, YEL, head=ORG); p.ell((4, 11, 8, 18), RED); p.rect((10, 12, 20, 20), YEL)

def n_hatching_chick(p):
    p.ell((14, 4, 34, 22), YEL); oval(p, 20, 11, 1, 1, BLACK); oval(p, 28, 11, 1, 1, BLACK); p.poly([(22, 14), (26, 14), (24, 17)], ORG)
    p.poly([(9, 18), (14, 22), (18, 17), (22, 22), (26, 17), (30, 22), (34, 17), (39, 18), (39, 22), (37, 33), (11, 33), (9, 22)], WHT)

def n_baby_chick(p):
    legs(p, (22, 27), 28, 33, ORG, 2); p.ell((14, 12, 40, 31), YEL); p.ell((6, 3, 24, 20), YEL)
    p.poly([(7, 10), (1, 12), (7, 14)], ORG); dot2(p, 11, 9); p.ell((24, 16, 36, 25), GOLD)

def n_front_facing_baby_chick(p):
    for x in (18, 28): p.rect((x - 1, 30, x + 1, 34), ORG); p.rect((x - 3, 33, x + 3, 34), ORG)
    p.ell((6, 10, 18, 26), GOLD); p.ell((30, 10, 42, 26), GOLD); p.ell((10, 2, 38, 32), YEL)
    oval(p, 18, 13, 2, 2, BLACK); oval(p, 30, 13, 2, 2, BLACK); p.poly([(20, 17), (28, 17), (24, 23)], ORG)

def n_bird(p): bird_side(p, SEA, TBLUE, YEL, ORG)

def n_penguin(p):
    for x in (17, 31): p.ell((x - 5, 30, x + 5, 35), ORG)
    p.ell((10, 2, 38, 34), BLACK); p.ell((14, 10, 34, 33), WHT); p.ell((6, 12, 13, 28), BLACK); p.ell((35, 12, 42, 28), BLACK)
    oval(p, 19, 9, 1, 1, WHT); oval(p, 29, 9, 1, 1, WHT); p.poly([(20, 12), (28, 12), (24, 17)], ORG)

def n_dove(p):
    p.line([(1, 19), (7, 16)], DGRN); leaf(p, 2, 18, 4, 23, 2, GRN); leaf(p, 5, 17, 9, 21, 2, GRN)
    p.poly([(36, 18), (46, 12), (47, 22)], WHT); p.ell((10, 12, 40, 27), WHT); p.ell((5, 7, 18, 19), WHT)
    p.poly([(16, 14), (22, 1), (36, 0), (32, 14)], WHT); p.line([(22, 4), (33, 4)], GREY); p.line([(20, 9), (32, 9)], GREY)
    p.poly([(6, 12), (1, 14), (6, 16)], ORG); dot2(p, 10, 11)

def n_eagle(p):
    for s in (-1, 1):
        p.poly([(24, 14), (24 + 23 * s, 6), (24 + 22 * s, 11), (24 + 19 * s, 12), (24 + 18 * s, 16), (24 + 14 * s, 17), (24 + 11 * s, 22)], BRN)
    p.ell((16, 12, 32, 32), BRN); p.poly([(19, 30), (29, 30), (27, 35), (21, 35)], WHT)
    p.ell((17, 2, 31, 15), WHT); p.poly([(21, 9), (27, 9), (24, 15)], YEL); dot2(p, 20, 6); dot2(p, 27, 6)
    for x in (20, 27): p.rect((x, 32, x + 1, 35), YEL)

def n_duck(p):
    p.poly([(36, 16), (46, 10), (44, 20)], GREY); p.ell((12, 13, 42, 31), GREY); p.ell((10, 15, 28, 31), BRN)
    p.ell((6, 2, 20, 16), GRN); p.rect((10, 15, 18, 16), WHT)
    p.poly([(7, 8), (0, 11), (0, 13), (7, 12)], YEL); dot2(p, 12, 6); p.ell((26, 17, 40, 25), DGREY)

def n_swan(p):
    p.rect((0, 30, 47, 35), SEA)
    p.ell((12, 16, 44, 32), WHT); p.poly([(34, 18), (47, 12), (44, 24)], WHT)
    p.line([(15, 20), (10, 12), (10, 6), (14, 3)], WHT, 4); p.ell((9, 1, 18, 8), WHT)
    p.poly([(9, 3), (4, 6), (9, 6)], ORG); dot2(p, 12, 3, BLACK); p.ell((20, 18, 38, 27), CREAM)

def n_owl(p):
    p.poly([(10, 2), (14, 9), (8, 9)], BRN); p.poly([(38, 2), (34, 9), (40, 9)], BRN)
    p.ell((8, 4, 40, 35), BRN); p.ell((14, 18, 34, 34), TAN)
    for x in (17, 31): oval(p, x, 13, 6, 6, CREAM); oval(p, x, 13, 3, 3, BLACK); dot2(p, x - 1, 12, WHT)
    p.poly([(22, 17), (26, 17), (24, 22)], ORG)
    for (x, y) in ((19, 25), (24, 27), (29, 25), (21, 30), (27, 30)): p.line([(x - 1, y), (x, y + 1), (x + 1, y)], BRN)

def n_dodo(p):
    p.poly([(36, 15), (46, 10), (45, 20)], WHT); legs(p, (21, 28), 28, 34, YEL, 2)
    p.ell((14, 10, 42, 31), GREY); p.ell((6, 2, 22, 18), GREY); p.ell((22, 13, 34, 23), DGREY)
    p.poly([(8, 7), (0, 10), (1, 15), (8, 13)], YEL); p.line([(1, 14), (3, 16)], YEL); dot2(p, 11, 7)

def n_feather(p):
    leaf(p, 8, 32, 42, 2, 9, TBLUE); p.line([(4, 35), (42, 2)], WHT, 1)
    for k in range(4): x = 16 + k * 6; p.line([(x, 24 - k * 5), (x + 4, 27 - k * 5)], WHT)

def n_flamingo(p):
    p.line([(26, 26), (26, 35)], PINKD); p.line([(26, 30), (31, 27)], PINKD)
    p.ell((18, 14, 40, 27), PINKA); p.poly([(36, 17), (47, 14), (44, 22)], PINKA)
    p.line([(20, 18), (13, 11), (15, 4), (11, 1)], PINKA, 3); oval(p, 10, 3, 3, 3, PINKA)
    p.poly([(7, 3), (4, 5), (5, 10), (7, 6)], WHT); p.poly([(4, 8), (5, 10), (6, 8)], BLACK); dot2(p, 10, 2)

def n_peacock(p):
    for k in range(9):
        a = math.radians(195 + k * 18.75); x, y = 26 + 17 * math.cos(a), 26 + 16 * math.sin(a)
        p.line([(26, 26), (x, y)], GRN, 4); oval(p, x, y, 3, 3, GRN); oval(p, x, y, 2, 2, BLU); dot2(p, round(x), round(y), YEL)
    p.ell((18, 16, 32, 34), BLU); p.line([(22, 18), (20, 8)], BLU, 3); oval(p, 20, 7, 3, 3, BLU)
    p.poly([(17, 7), (14, 8), (17, 9)], YEL); dot2(p, 19, 6, WHT)
    for x in (19, 21, 23): p.line([(x, 3), (x - 1, 0)], BLU)

def n_parrot(p):
    p.rect((4, 31, 44, 33), BRN); p.poly([(26, 26), (32, 26), (34, 36), (28, 36)], BLU)
    p.ell((14, 8, 34, 31), RED); p.ell((12, 2, 28, 16), RED); p.ell((22, 13, 34, 28), YEL); p.ell((24, 16, 34, 29), BLU)
    p.ell((16, 6, 22, 11), WHT); dot2(p, 18, 8)
    p.poly([(12, 8), (5, 10), (6, 16), (12, 13)], DGREY)
    for x in (20, 26): p.rect((x, 30, x + 1, 32), DGREY)

def n_wing(p):
    for row in range(3):
        for k in range(6 - row):
            bx, by = 10 + k * 6 + row * 4, 8 + row * 5 - k
            tx, ty = bx - 4 - (2 - row) * 3, by + 14 + (2 - row) * 6
            leaf(p, bx, by, tx, ty, 4, GREY); leaf(p, bx, by, tx, ty, 3, WHT)
    p.ell((8, 1, 46, 14), GREY); p.ell((9, 2, 45, 13), WHT)
def n_black_bird(p): bird_side(p, BLACK, DGREY, ORG, ORG)

def n_goose(p):
    p.poly([(36, 18), (46, 14), (45, 23)], GREY); legs(p, (22, 28), 29, 34, ORG, 2)
    p.ell((14, 14, 42, 31), WHT); p.ell((22, 17, 40, 27), GREY)
    p.line([(17, 20), (12, 12), (12, 6)], WHT, 4); p.ell((7, 1, 17, 9), WHT)
    p.poly([(8, 4), (1, 6), (1, 8), (8, 7)], ORG); dot2(p, 11, 4)

def n_phoenix(p):
    for (pts, c) in (([(30, 18), (47, 8), (40, 18), (47, 26), (38, 24), (42, 35), (28, 26)], FIRE),
                     ([(30, 20), (44, 13), (38, 20), (44, 30), (30, 24)], YEL)):
        p.poly(pts, c)
    p.poly([(16, 14), (14, 0), (24, 8), (30, 0), (32, 14)], FIRE); p.poly([(20, 13), (19, 4), (25, 10), (29, 5), (29, 13)], YEL)
    p.ell((12, 10, 36, 28), RED); p.ell((5, 4, 18, 16), RED); p.poly([(6, 9), (0, 11), (6, 13)], YEL); dot2(p, 10, 8, YEL)
    for x in (8, 11, 14): p.poly([(x - 1, 5), (x, 0), (x + 2, 5)], FIRE)


# reptiles and dinosaurs

def n_crocodile(p):
    legs(p, (12, 34), 22, 28, GRN, 4); legs(p, (14, 36), 27, 29, DGRN, 4)
    p.poly([(30, 14), (47, 18), (47, 20), (30, 24)], GRN)
    p.ell((8, 12, 38, 26), GRN); p.poly([(0, 16), (12, 12), (12, 22), (0, 21)], GRN)
    for x in range(3, 12, 3): p.poly([(x, 21), (x + 1, 23), (x + 2, 21)], WHT)
    oval(p, 11, 12, 3, 3, GRN); dot2(p, 11, 11, YEL)
    for x in range(16, 44, 4): p.poly([(x - 1, 13 + (x > 36) * 2), (x + 1, 10 + (x > 36) * 3), (x + 3, 13 + (x > 36) * 2)], DGRN)
    p.line([(0, 19), (12, 19)], DGRN)

def n_turtle(p):
    for (x, y) in ((12, 26), (34, 26)): p.ell((x - 4, y - 2, x + 4, y + 6), LGRN)
    p.ell((1, 13, 13, 24), LGRN); dot2(p, 4, 16); p.poly([(40, 20), (46, 22), (40, 24)], LGRN)
    p.chord((8, 4, 42, 38), 180, 360, GRN); p.rect((8, 20, 42, 23), DGRN)
    for (x, y) in ((25, 12), (17, 16), (33, 16)): p.poly([(x - 4, y), (x - 2, y - 4), (x + 2, y - 4), (x + 4, y), (x + 2, y + 3), (x - 2, y + 3)], DGRN)

def n_lizard(p):
    p.line([(28, 22), (36, 26), (42, 22), (44, 14), (40, 10)], GRN, 3)
    for (a, b) in (((14, 13), (9, 7)), ((16, 17), (11, 24)), ((25, 16), (30, 10)), ((26, 20), (31, 27))): p.line([a, b], GRN, 2)
    p.ell((12, 12, 30, 22), GRN); p.ell((2, 10, 16, 20), GRN); dot2(p, 9, 12, BLACK); dot2(p, 9, 17, BLACK)
    for x in (16, 20, 24): dot2(p, x, 16, LGRN)

def n_snake(p):
    p.ell((8, 20, 42, 34), GRN); p.ell((14, 23, 36, 31), DGRN); p.ell((12, 14, 36, 28), GRN); p.ell((18, 18, 30, 24), DGRN)
    p.line([(24, 21), (20, 12), (18, 6)], GRN, 5); p.ell((12, 1, 26, 10), GRN); dot2(p, 16, 4, BLACK)
    p.line([(13, 6), (8, 6)], RED); p.line([(8, 6), (6, 4)], RED); p.line([(8, 6), (6, 8)], RED)
    for x in (16, 24, 32): dot2(p, x, 27, LGRN)

def n_dragon(p):
    p.line([(8, 18), (16, 22), (26, 20), (34, 24), (42, 22), (46, 16)], GRN, 7)
    for (x, y) in ((14, 18), (20, 17), (26, 16), (32, 19), (38, 18)): p.poly([(x - 2, y), (x, y - 5), (x + 2, y)], RED)
    p.poly([(44, 14), (47, 10), (47, 18)], RED)
    for x in (13, 21, 31, 37): p.line([(x, 24), (x - 1, 31)], GRN, 3); p.line([(x - 3, 31), (x + 1, 31)], CREAM)
    p.ell((0, 9, 14, 21), GRN); p.ell((0, 14, 7, 21), LGRN); p.poly([(8, 11), (12, 2), (12, 11)], CREAM); p.poly([(4, 10), (6, 3), (8, 10)], CREAM)
    dot2(p, 7, 13, YEL); dot2(p, 1, 16, BLACK)
def n_sauropod(p):
    p.line([(36, 22), (44, 26), (47, 32)], TEAL, 4)
    legs(p, (16, 22, 30, 36), 20, 33, TEAL, 4); p.ell((12, 12, 42, 28), TEAL)
    p.line([(16, 16), (10, 8), (8, 3)], TEAL, 5); p.ell((1, 0, 13, 7), TEAL); dot2(p, 5, 2)
    for x in (20, 26, 32): p.ell((x - 2, 16, x + 2, 20), LGRN)

def n_t_rex(p):
    p.line([(30, 18), (40, 24), (47, 33)], GRN, 5); legs(p, (24, 31), 24, 33, GRN, 4); p.rect((20, 32, 34, 34), GRN)
    p.ell((18, 10, 38, 28), GRN); p.poly([(18, 14), (16, 6), (24, 8), (24, 16)], GRN)
    p.ell((4, 0, 24, 13), GRN); p.poly([(4, 8), (18, 8), (18, 13), (6, 14)], GRN); p.line([(4, 9), (16, 9)], DGRN)
    for x in range(6, 16, 3): p.poly([(x, 9), (x + 1, 11), (x + 2, 9)], WHT)
    dot2(p, 13, 3, BLACK); p.line([(20, 16), (16, 20), (14, 19)], GRN, 2)
    for x in (22, 28, 34): p.line([(x, 12), (x + 1, 16)], DGRN)


# the sea

def whale_body(p, c, belly):
    p.poly([(36, 20), (47, 11), (44, 20), (47, 29)], c)
    p.ell((2, 12, 42, 33), c); p.chord((2, 12, 42, 33), 30, 150, belly)
    dot2(p, 10, 21, BLACK); p.arc((3, 21, 13, 28), 20, 120, BLACK, 1)
    p.poly([(16, 28), (24, 28), (18, 34)], c)

def n_spouting_whale(p):
    whale_body(p, TBLUE, WHT)
    for (a, b) in (((18, 12), (18, 4)), ((18, 6), (13, 1)), ((18, 6), (23, 1))): p.line([a, b], SEA, 2)
    oval(p, 12, 2, 2, 2, SEA); oval(p, 24, 2, 2, 2, SEA)

def n_whale(p):
    p.poly([(34, 18), (47, 10), (44, 18), (47, 27)], TBLUE)
    p.ell((1, 9, 40, 30), TBLUE); p.ell((3, 20, 36, 32), CREAM); p.ell((1, 9, 40, 25), TBLUE)
    for x in range(8, 32, 4): p.line([(x, 26), (x + 2, 30)], TBLUE)
    dot2(p, 9, 18, BLACK); p.poly([(16, 26), (24, 26), (16, 33)], TBLUE)

def n_dolphin(p):
    p.line([(4, 30), (14, 18), (26, 12), (38, 14), (44, 22)], SEA, 7)
    p.poly([(42, 20), (47, 18), (46, 26), (40, 27)], SEA); p.poly([(24, 11), (30, 4), (31, 12)], SEA)
    p.poly([(0, 31), (4, 27), (7, 31)], SEA); p.line([(8, 30), (16, 22), (26, 18)], WHT, 2)
    dot2(p, 9, 24, BLACK); p.poly([(24, 18), (20, 25), (28, 18)], SEA)

def n_orca(p):
    p.poly([(36, 20), (47, 12), (44, 20), (47, 29)], BLACK)
    p.ell((2, 12, 42, 32), BLACK); p.chord((2, 12, 42, 32), 20, 160, WHT); p.ell((10, 15, 18, 19), WHT)
    p.poly([(20, 13), (24, 0), (28, 13)], BLACK); p.poly([(16, 28), (24, 28), (18, 34)], BLACK); p.ell((26, 13, 36, 18), GREY)

def n_seal(p):
    p.poly([(34, 26), (47, 22), (46, 32)], GREY)
    p.ell((8, 14, 40, 32), GREY); p.ell((4, 5, 22, 22), GREY); p.ell((10, 22, 22, 28), DGREY)
    oval(p, 10, 12, 2, 2, BLACK); oval(p, 17, 12, 2, 2, BLACK); oval(p, 6, 16, 2, 1, BLACK)
    for dy in (-1, 1): p.line([(5, 17), (0, 17 + 2 * dy)], DGREY)

def fish_body(p, c, fin, eye=BLACK):
    p.poly([(34, 18), (46, 9), (46, 27)], fin); p.poly([(16, 8), (28, 4), (30, 10)], fin); p.poly([(18, 26), (26, 32), (28, 26)], fin)
    p.ell((4, 7, 38, 29), c); oval(p, 12, 15, 3, 3, WHT); oval(p, 12, 15, 1, 1, eye); p.arc((16, 9, 24, 27), 300, 60, fin, 1)

def n_fish(p): fish_body(p, SEA, TBLUE)

def n_tropical_fish(p):
    fish_body(p, YEL, TBLUE)
    for x in (18, 26): p.rect((x, 9, x + 3, 27), TBLUE)
    for x in (18, 26): p.line([(x, 9), (x, 27)], BLACK)
    oval(p, 12, 15, 3, 3, WHT); oval(p, 12, 15, 1, 1, BLACK)

def n_blowfish(p):
    for k in range(16):
        a = math.radians(k * 22.5); x, y = 23 + 16 * math.cos(a), 18 + 15 * math.sin(a)
        p.poly([(23 + 12 * math.cos(a - 0.2), 18 + 12 * math.sin(a - 0.2)), (x, y), (23 + 12 * math.cos(a + 0.2), 18 + 12 * math.sin(a + 0.2))], BRN)
    p.poly([(36, 18), (45, 12), (45, 24)], ORG); oval(p, 23, 18, 13, 13, YEL); p.chord((10, 5, 36, 31), 20, 160, CREAM)
    oval(p, 15, 14, 3, 3, WHT); oval(p, 15, 14, 1, 1, BLACK); oval(p, 11, 21, 2, 2, ORG)

def n_shark(p):
    p.poly([(34, 18), (47, 6), (44, 18), (47, 30)], GREY)
    p.poly([(1, 20), (10, 12), (30, 11), (40, 18), (30, 27), (10, 27)], GREY); p.poly([(2, 21), (12, 22), (30, 24), (28, 27), (10, 27)], WHT)
    p.poly([(18, 12), (24, 1), (28, 12)], GREY); p.poly([(18, 25), (24, 32), (26, 25)], GREY)
    dot2(p, 9, 16, BLACK); p.line([(3, 22), (12, 22)], BLACK)
    for x in range(4, 12, 2): p.poly([(x, 22), (x + 1, 24), (x + 2, 22)], WHT)
    for x in (14, 16, 18): p.line([(x, 16), (x - 1, 20)], DGREY)

def n_octopus(p):
    for k in range(6):
        x = 9 + k * 6; d = 1 if k % 2 else -1
        p.line([(x + 1, 18), (x, 26), (x + 3 * d, 30), (x + 1, 34)], PINKD, 3)
    p.ell((10, 1, 38, 26), PINKD); p.ell((12, 3, 36, 24), PINKA)
    oval(p, 19, 14, 2, 3, BLACK); oval(p, 29, 14, 2, 3, BLACK); dot2(p, 18, 12, WHT); dot2(p, 28, 12, WHT)
    p.ell((21, 19, 27, 23), PINKD)

def n_spiral_shell(p):
    p.poly([(4, 30), (12, 22), (40, 22), (44, 30), (30, 33)], CREAM)
    p.ell((10, 2, 44, 32), TAN); spiral(p, 28, 16, 15, 3, BRN, 2, 0)

def n_coral(p):
    c = '#ff6f61'
    for pts in ([(24, 35), (24, 20), (18, 12), (16, 3)], [(24, 22), (30, 13), (31, 5)], [(20, 16), (12, 12), (10, 5)],
                [(29, 15), (37, 12), (40, 6)], [(24, 30), (34, 26), (40, 19)], [(24, 28), (12, 24), (7, 18)]):
        p.line(pts, c, 4)
    for (x, y) in ((16, 3), (31, 5), (10, 5), (40, 6), (40, 19), (7, 18)): oval(p, x, y, 3, 3, c)
    for (x, y) in ((18, 12), (30, 13), (23, 24)): dot2(p, x, y, CREAM)

def n_jellyfish(p):
    for x in range(12, 37, 5): p.line([(x, 18), (x - 2, 24), (x + 1, 29), (x - 1, 35)], PUR, 2)
    p.chord((8, 1, 40, 33), 180, 360, PINKA); p.chord((12, 6, 36, 30), 180, 360, PUR)
    for x in range(10, 40, 4): oval(p, x, 17, 2, 2, PINKA)
    oval(p, 19, 12, 1, 2, BLACK); oval(p, 29, 12, 1, 2, BLACK)

def n_crab(p):
    for s in (-1, 1):
        for k in range(3): p.line([(24 + 8 * s, 22 + k * 2), (24 + 18 * s, 26 + k * 3)], RED, 2)
        p.line([(24 + 9 * s, 15), (24 + 15 * s, 8)], RED, 2); oval(p, 24 + 17 * s, 6, 5, 5, RED)
        p.poly([(24 + 17 * s, 6), (24 + 22 * s, 0), (24 + 14 * s, 1)], BG)
        p.line([(24 + 4 * s, 13), (24 + 5 * s, 6)], RED); oval(p, 24 + 5 * s, 5, 2, 2, WHT); dot2(p, 24 + 5 * s, 5, BLACK)
    p.ell((10, 12, 38, 30), RED); p.arc((16, 16, 32, 28), 20, 160, WHT, 1)

def n_lobster(p):
    for s in (-1, 1):
        p.line([(24 + 4 * s, 10), (24 + 12 * s, 6)], RED, 2); oval(p, 24 + 14 * s, 5, 4, 5, RED)
        p.poly([(24 + 14 * s, 3), (24 + 15 * s, -2), (24 + 11 * s, -1)], BG)
        p.line([(24 + 2 * s, 6), (24 + 10 * s, 0)], RED)
        for k in range(3): p.line([(24 + 3 * s, 14 + 3 * k), (24 + 9 * s, 17 + 3 * k)], RED)
    p.ell((18, 6, 30, 22), RED)
    for k in range(4): p.ell((19 + k // 2, 20 + k * 3, 29 - k // 2, 25 + k * 3), RED); p.line([(20, 22 + k * 3), (28, 22 + k * 3)], DORG)
    p.poly([(24, 31), (17, 35), (31, 35)], RED); dot2(p, 21, 8, BLACK); dot2(p, 26, 8, BLACK)

def n_shrimp(p):
    p.arc((6, 4, 42, 40), 190, 350, ORG, 9)
    for k in range(6): a = math.radians(200 + k * 25); p.line([(24 + 13 * math.cos(a), 22 + 13 * math.sin(a)), (24 + 19 * math.cos(a), 22 + 19 * math.sin(a))], DORG)
    p.poly([(40, 18), (47, 28), (40, 27), (36, 32)], ORG); p.ell((2, 15, 12, 25), ORG); dot2(p, 5, 17, BLACK)
    p.line([(3, 17), (0, 6)], DORG); p.line([(5, 16), (6, 2)], DORG)
    for x in (12, 18, 24): p.line([(x, 20), (x - 2, 26)], DORG)

def n_squid(p):
    for x in range(14, 35, 4): p.line([(x, 22), (x + (x - 24) // 3, 30), (x, 35)], PINKD, 2)
    p.line([(18, 22), (12, 34)], PINKD, 2); p.line([(30, 22), (36, 34)], PINKD, 2)
    p.ell((14, 2, 34, 26), PINKA); p.poly([(14, 6), (24, 0), (34, 6)], PINKA)
    p.poly([(14, 8), (8, 14), (15, 15)], PINKA); p.poly([(34, 8), (40, 14), (33, 15)], PINKA)
    oval(p, 19, 18, 2, 2, BLACK); oval(p, 29, 18, 2, 2, BLACK)
    for (x, y) in ((22, 7), (26, 10), (20, 12)): dot2(p, x, y, PINKD)

def n_oyster(p):
    p.ell((6, 4, 42, 22), GREY); p.ell((9, 7, 39, 20), PINKA)
    for x in range(12, 38, 6): p.line([(x, 5 + abs(24 - x) // 5), (24, 21)], GREY)
    p.chord((4, 6, 44, 36), 0, 180, GREY); p.chord((7, 9, 41, 33), 0, 180, PINKA)
    for x in range(12, 38, 6): p.line([(x, 33 - abs(24 - x) // 5), (24, 23)], GREY)
    oval(p, 24, 24, 5, 5, WHT); dot2(p, 22, 21, GREY)

# bugs

def n_snail(p):
    p.poly([(2, 31), (6, 24), (14, 24), (14, 6), (17, 6), (17, 24), (40, 26), (44, 32)], TAN)
    p.line([(8, 25), (5, 18)], TAN); p.line([(11, 25), (12, 18)], TAN); dot2(p, 4, 17, BLACK); dot2(p, 12, 17, BLACK)
    oval(p, 28, 16, 13, 12, BRN); spiral(p, 28, 16, 11, 2, CREAM, 2, 0)
    p.rect((14, 6, 17, 24), TAN)

def n_butterfly(p):
    for s in (-1, 1):
        oval(p, 24 + 11 * s, 10, 11, 9, BLACK); oval(p, 24 + 11 * s, 10, 9, 7, TBLUE)
        oval(p, 24 + 9 * s, 25, 8, 7, BLACK); oval(p, 24 + 9 * s, 25, 6, 5, TBLUE)
        dot2(p, 24 + 15 * s - (s < 0), 8, WHT); dot2(p, 24 + 12 * s - (s < 0), 26, WHT)
    p.ell((22, 6, 26, 32), BLACK); p.line([(23, 7), (19, 1)], BLACK); p.line([(25, 7), (29, 1)], BLACK)

def n_bug(p):
    for (k, x) in enumerate((38, 32, 26, 20, 14)):
        oval(p, x, 22 - (k == 2) * 4 - (k in (1, 3)) * 2, 5, 5, GRN); dot2(p, x, 21 - (k == 2) * 4 - (k in (1, 3)) * 2, YEL)
        p.line([(x, 26 - (k == 2) * 4 - (k in (1, 3)) * 2), (x, 31)], DGRN)
    oval(p, 8, 20, 6, 6, LGRN); dot2(p, 5, 18, BLACK); p.line([(6, 15), (3, 9)], DGRN); p.line([(9, 14), (11, 8)], DGRN)

def insect_legs(p, c, xs, y0):
    for x in xs: p.line([(x, y0), (x - 4, y0 - 6), (x - 7, y0 - 4)], c); p.line([(x, y0), (x - 4, y0 + 6), (x - 7, y0 + 9)], c)

def n_ant(p):
    for x in (17, 21, 25): p.line([(x, 18), (x - 5, 9), (x - 8, 9)], BLACK); p.line([(x, 18), (x - 4, 28), (x - 7, 30)], BLACK)
    oval(p, 35, 18, 9, 6, DBRN); oval(p, 22, 18, 5, 3, DBRN); oval(p, 11, 16, 5, 5, DBRN)
    p.line([(8, 12), (3, 4)], DBRN); p.line([(11, 11), (9, 2)], DBRN); dot2(p, 9, 15, WHT)

def n_honeybee(p):
    leaf(p, 22, 14, 14, 0, 5, WHT); leaf(p, 26, 14, 34, 0, 5, WHT)
    p.poly([(38, 22), (46, 22), (40, 25)], BLACK)
    oval(p, 26, 22, 13, 9, YEL)
    for x in (22, 28, 34): p.rect((x, 13, x + 2, 31), BLACK)
    p.ell((4, 15, 16, 28), BLACK); dot2(p, 8, 19, WHT); p.line([(8, 16), (5, 10)], BLACK); p.line([(11, 15), (12, 9)], BLACK)

def beetle(p, shell, head, spots=(), line=True):
    for y in (12, 18, 24): p.line([(24, y), (6, y - 4)], BLACK); p.line([(24, y), (42, y - 4)], BLACK)
    p.line([(20, 6), (16, 0)], BLACK); p.line([(28, 6), (32, 0)], BLACK)
    p.ell((17, 3, 31, 12), head); p.ell((11, 8, 37, 35), shell)
    if line: p.line([(24, 9), (24, 35)], BLACK)
    for (x, y) in spots: oval(p, x, y, 2, 2, BLACK)

def n_beetle(p): beetle(p, '#2a8c7a', BLACK); oval(p, 18, 16, 2, 3, '#7fd4c0')
def n_lady_beetle(p): beetle(p, RED, BLACK, ((18, 16), (30, 16), (17, 26), (31, 26), (20, 31), (28, 31)))

def n_cricket(p):
    p.line([(30, 20), (38, 8), (46, 30)], GRN, 2); p.line([(26, 22), (32, 12), (38, 32)], GRN, 2)
    for x in (16, 20): p.line([(x, 22), (x - 2, 30)], GRN)
    p.ell((12, 14, 42, 24), GRN); p.poly([(18, 14), (44, 16), (40, 20)], LGRN)
    p.ell((4, 12, 16, 24), GRN); dot2(p, 8, 15, BLACK); p.line([(6, 13), (0, 0)], DGRN); p.line([(8, 12), (14, 0)], DGRN)

def n_cockroach(p):
    for y in (14, 20, 26): p.line([(24, y), (8, y - 6)], DBRN); p.line([(24, y), (40, y - 6)], DBRN)
    p.line([(21, 6), (10, 0)], DBRN); p.line([(27, 6), (38, 0)], DBRN)
    p.ell((18, 4, 30, 12), DBRN); p.ell((13, 9, 35, 35), BRN); p.line([(24, 11), (24, 35)], DBRN); p.ell((19, 9, 29, 13), TAN)

def n_spider(p):
    for s in (-1, 1):
        for k, dy in enumerate((-8, -3, 3, 8)): p.line([(24, 18), (24 + 11 * s, 18 + dy - 5), (24 + 20 * s, 18 + dy * 2)], BLACK, 2)
    oval(p, 24, 22, 8, 8, BLACK); oval(p, 24, 12, 5, 5, BLACK)
    for x in (22, 26): dot2(p, x - 1 + (x > 24), 11, WHT)

def n_spider_web(p):
    cx, cy = 24, 18
    for k in range(8): a = math.radians(k * 45 + 22); p.line([(cx, cy), (cx + 24 * math.cos(a), cy + 22 * math.sin(a))], GREY)
    for r in (4, 8, 12, 16):
        p.line([(cx + r * 1.2 * math.cos(math.radians(k * 45 + 22)), cy + r * math.sin(math.radians(k * 45 + 22))) for k in range(9)], GREY)

def n_scorpion(p):
    p.line([(28, 24), (38, 26), (44, 20), (42, 10), (36, 8)], BRN, 3); p.poly([(36, 8), (32, 10), (36, 12)], DBRN)
    for x in (16, 20, 24): p.line([(x, 22), (x - 4, 30)], BRN); p.line([(x, 22), (x + 2, 31)], BRN)
    p.ell((10, 17, 32, 27), BRN); p.ell((5, 17, 14, 25), BRN)
    for s in (-1, 1): p.line([(7, 21 + 2 * s), (2, 21 + 8 * s)], BRN, 2); oval(p, 2, 21 + 9 * s, 2, 2, BRN)
    for x in (16, 21, 26): p.line([(x, 18), (x, 26)], DBRN)

def n_mosquito(p):
    leaf(p, 22, 14, 16, 1, 4, WHT); leaf(p, 26, 14, 34, 1, 4, WHT)
    for (a, b, c) in (((22, 20), (14, 26), (6, 35)), ((24, 20), (22, 28), (18, 35)), ((28, 20), (34, 28), (40, 35)),
                      ((26, 20), (30, 12), (40, 6)), ((22, 18), (14, 12), (6, 10))): p.line([a, b, c], DGREY)
    p.ell((24, 16, 44, 23), DGREY); p.ell((16, 14, 27, 22), DGREY); oval(p, 13, 17, 3, 3, DGREY)
    p.line([(11, 18), (2, 24)], BLACK); dot2(p, 12, 16, RED)

def n_fly(p):
    leaf(p, 22, 16, 12, 1, 6, WHT); leaf(p, 26, 16, 36, 1, 6, WHT)
    for s in (-1, 1):
        for dy in (0, 5): p.line([(24, 20 + dy), (24 + 9 * s, 24 + dy), (24 + 12 * s, 30 + dy)], BLACK)
    oval(p, 24, 24, 6, 9, DGREY); oval(p, 24, 12, 6, 4, BLACK); oval(p, 20, 11, 3, 3, RED); oval(p, 28, 11, 3, 3, RED)

def n_worm(p):
    p.line([(4, 26), (10, 18), (17, 24), (24, 30), (31, 24), (37, 16), (42, 18)], PINKA, 6)
    oval(p, 42, 17, 3, 3, PINKA); dot2(p, 42, 15, BLACK)
    for (x, y) in ((10, 19), (24, 29), (34, 20)): p.line([(x - 2, y - 2), (x + 2, y + 2)], PINKD, 2)

def n_microbe(p):
    for k in range(14):
        a = math.radians(k * 360 / 14); p.line([(24 + 14 * math.cos(a), 18 + 12 * math.sin(a)), (24 + 19 * math.cos(a), 18 + 16 * math.sin(a))], GRN, 2)
    p.ell((9, 5, 39, 31), GRN); p.ell((13, 9, 35, 27), LGRN)
    for (x, y, r) in ((19, 15, 3), (28, 20, 4), (26, 12, 2), (18, 22, 2)): oval(p, x, y, r, r, GRN)


# flowers and plants

def stem(p, x0, y0, x1, y1, c=GRN, w=2): p.line([(x0, y0), (x1, y1)], c, w)

def n_bouquet(p):
    stem(p, 24, 26, 14, 10); stem(p, 24, 26, 34, 10); stem(p, 24, 26, 24, 6)
    leaf(p, 20, 18, 8, 16, 3, GRN); leaf(p, 28, 18, 40, 16, 3, GRN)
    for (x, y, c) in ((14, 9, RED), (24, 5, YEL), (34, 9, PUR), (19, 14, PINKA), (29, 14, RED)):
        petals(p, x, y, 5, 3, 3, c); oval(p, x, y, 1, 1, WHT if c != YEL else ORG)
    p.poly([(12, 18), (36, 18), (27, 35), (21, 35)], PINKA); p.rect((20, 25, 28, 28), RED); p.poly([(20, 26), (15, 31), (19, 31)], RED); p.poly([(28, 26), (33, 31), (29, 31)], RED)
def n_cherry_blossom(p):
    for k in range(5):
        a = math.radians(-90 + k * 72); cx, cy = 24 + 9 * math.cos(a), 18 + 9 * math.sin(a)
        oval(p, cx, cy, 7, 7, PINKA); p.poly([(cx + 6 * math.cos(a), cy + 6 * math.sin(a)), (cx + 8 * math.cos(a + 0.4), cy + 8 * math.sin(a + 0.4)),
                                             (cx + 8 * math.cos(a - 0.4), cy + 8 * math.sin(a - 0.4))], BG)
    oval(p, 24, 18, 4, 4, PINKD)
    for k in range(5): a = math.radians(-54 + k * 72); dot2(p, round(24 + 6 * math.cos(a)), round(18 + 6 * math.sin(a)), YEL)

def n_white_flower(p):
    petals(p, 24, 18, 8, 10, 7, RED); petals(p, 24, 18, 8, 10, 5, WHT); oval(p, 24, 18, 10, 10, WHT)
    spiral(p, 24, 18, 7, 2, RED, 1)

def n_lotus(p):
    leaf(p, 24, 32, 24, 4, 7, PINKA)
    leaf(p, 22, 32, 8, 12, 6, PINKA); leaf(p, 26, 32, 40, 12, 6, PINKA)
    leaf(p, 21, 33, 2, 24, 5, PINKD); leaf(p, 27, 33, 46, 24, 5, PINKD)
    p.line([(24, 8), (24, 30)], PINKD); p.ell((10, 31, 38, 35), GRN)

def n_rosette(p):
    leaf(p, 24, 24, 12, 35, 4, GRN); leaf(p, 24, 24, 36, 35, 4, GRN)
    petals(p, 24, 16, 10, 11, 5, ORG); petals(p, 24, 16, 8, 7, 4, YEL); oval(p, 24, 16, 5, 5, ORG); oval(p, 24, 16, 2, 2, YEL)

def n_rose(p):
    stem(p, 24, 18, 24, 35, DGRN, 2); leaf(p, 24, 28, 12, 22, 4, GRN); leaf(p, 24, 32, 36, 26, 4, GRN)
    p.poly([(14, 4), (19, 9), (24, 3), (29, 9), (34, 4), (33, 14), (24, 22), (15, 14)], RED)
    p.ell((15, 4, 33, 21), RED); spiral(p, 24, 11, 7, 2, MOUTH, 1)
    leaf(p, 24, 21, 16, 17, 2, GRN); leaf(p, 24, 21, 32, 17, 2, GRN)

def n_wilted_flower(p):
    p.line([(30, 35), (30, 16), (26, 8), (18, 8), (14, 14)], '#7a8a3a', 2); leaf(p, 30, 26, 38, 32, 3, '#7a8a3a')
    p.poly([(8, 14), (20, 13), (18, 24), (14, 28), (10, 24)], DORG); p.line([(12, 16), (13, 26)], MOUTH); p.line([(16, 15), (16, 25)], MOUTH)
    p.poly([(9, 32), (11, 30), (13, 33)], DORG)

def n_hibiscus(p):
    petals(p, 24, 18, 5, 9, 9, '#ff4f6d'); oval(p, 24, 18, 5, 5, MOUTH)
    p.line([(24, 18), (35, 6)], YEL, 2)
    for (x, y) in ((33, 5), (36, 7), (34, 9)): dot2(p, x, y, ORG)

def n_sunflower(p):
    stem(p, 24, 24, 24, 35, GRN, 3); leaf(p, 24, 31, 12, 27, 4, GRN); leaf(p, 24, 31, 36, 27, 4, GRN)
    petals(p, 24, 14, 14, 10, 4, YEL); oval(p, 24, 14, 8, 8, BRN)
    for (x, y) in ((21, 11), (26, 12), (23, 16), (28, 16), (20, 15)): dot2(p, x, y, DBRN)

def n_blossom(p):
    petals(p, 24, 18, 10, 10, 5, YEL); oval(p, 24, 18, 6, 6, ORG); dot2(p, 22, 16, YEL)

def n_tulip(p):
    stem(p, 24, 20, 24, 35, GRN, 2); leaf(p, 24, 34, 13, 18, 4, GRN); leaf(p, 24, 34, 34, 20, 3, GRN)
    p.ell((15, 4, 33, 23), '#ff4f6d'); p.poly([(15, 12), (15, 1), (21, 8), (24, 0), (27, 8), (33, 1), (33, 12)], '#ff4f6d')
    p.line([(21, 9), (21, 21)], RED); p.line([(27, 9), (27, 21)], RED)

def n_hyacinth(p):
    leaf(p, 24, 35, 12, 14, 3, GRN); leaf(p, 24, 35, 36, 14, 3, GRN); stem(p, 24, 20, 24, 35, GRN, 2)
    for (k, y) in enumerate(range(3, 24, 4)):
        for x in range(24 - (2 + k // 2) * 3, 25 + (2 + k // 2) * 3, 4): oval(p, x + (k % 2) * 2, y, 2, 2, PUR)
    for (x, y) in ((22, 7), (26, 15), (20, 19)): dot2(p, x, y, '#c7a3ff')

def n_seedling(p):
    p.ell((8, 28, 40, 38), BRN); stem(p, 24, 30, 24, 16, GRN, 2)
    leaf(p, 24, 17, 8, 8, 6, LGRN); leaf(p, 24, 17, 40, 8, 6, LGRN)
    p.line([(24, 17), (13, 10)], GRN); p.line([(24, 17), (35, 10)], GRN)

def n_potted_plant(p):
    for (x1, y1) in ((10, 4), (18, 0), (30, 0), (38, 4), (6, 14), (42, 14)): leaf(p, 24, 22, x1, y1, 4, GRN)
    leaf(p, 24, 22, 24, 2, 4, LGRN)
    p.poly([(13, 21), (35, 21), (32, 35), (16, 35)], DORG); p.rect((11, 20, 37, 24), DORG); p.rect((11, 24, 37, 25), BRN)

def n_evergreen_tree(p):
    p.rect((22, 29, 26, 35), BRN)
    for (y, w) in ((0, 7), (8, 12), (16, 17)): p.poly([(24, y), (24 - w, y + 14), (24 + w, y + 14)], DGRN)

def n_deciduous_tree(p):
    p.poly([(21, 35), (22, 20), (26, 20), (27, 35)], BRN); p.line([(24, 24), (31, 17)], BRN, 2)
    for (x, y, r) in ((15, 14, 8), (24, 9, 9), (33, 14, 8), (19, 20, 7), (29, 20, 7)): oval(p, x, y, r, r, GRN)
    for (x, y) in ((16, 11), (25, 6), (32, 12)): dot2(p, x, y, LGRN)

def n_palm_tree(p):
    p.line([(26, 35), (25, 24), (22, 14), (21, 10)], BRN, 4)
    for y in (17, 22, 27, 31): p.line([(22 + (y > 20), y), (27 + (y > 20), y)], DBRN)
    for (x1, y1) in ((4, 14), (8, 3), (22, 0), (36, 3), (42, 14), (31, 16)): leaf(p, 22, 9, x1, y1, 4, GRN)
    oval(p, 20, 12, 2, 2, DBRN); oval(p, 24, 12, 2, 2, DBRN)

def n_cactus(p):
    p.rrect((19, 2, 29, 32), GRN, 5); p.rrect((8, 10, 15, 22), GRN, 3); p.rect((10, 18, 20, 22), GRN)
    p.rrect((33, 6, 40, 18), GRN, 3); p.rect((28, 14, 38, 18), GRN)
    for x in (22, 26): p.line([(x, 6), (x, 30)], DGRN)
    p.rect((12, 30, 36, 35), DORG); p.rect((10, 29, 38, 31), DORG)
    oval(p, 24, 2, 2, 2, PINKA)

def n_sheaf_of_rice(p):
    for (x1, y1) in ((6, 12), (12, 4), (24, 1), (36, 4), (42, 12)):
        p.line([(24, 35), (24, 20), (x1, y1)], GOLD, 1)
        for k in range(4):
            t = 0.35 + k * 0.2; x, y = 24 + (x1 - 24) * t, 20 + (y1 - 20) * t
            oval(p, x - 1, y, 1, 2, YEL); oval(p, x + 2, y + 1, 1, 2, YEL)
    p.rect((20, 22, 28, 25), BRN)
def n_herb(p):
    stem(p, 24, 35, 24, 4, GRN, 2)
    for (y, s) in ((8, -1), (12, 1), (17, -1), (21, 1), (26, -1), (30, 1)): leaf(p, 24, y, 24 + 13 * s, y - 5, 4, GRN)
    leaf(p, 24, 6, 24, 0, 2, LGRN)

def clover(p, n, c):
    p.line([(24, 18), (28, 35)], c, 2)
    for k in range(n): heart_leaf(p, 24, 18, -90 + k * 360 / n + (45 if n == 4 else 0), 5, c)
    for k in range(n): a = math.radians(-90 + k * 360 / n + (45 if n == 4 else 0)); p.line([(24, 18), (24 + 12 * math.cos(a), 18 + 12 * math.sin(a))], LGRN)

def n_shamrock(p): clover(p, 3, GRN)
def n_four_leaf_clover(p): clover(p, 4, GRN)

def n_maple_leaf(p):
    pts = [(24, 0), (27, 8), (31, 5), (31, 13), (39, 9), (37, 15), (45, 15), (37, 22), (40, 26), (27, 24), (26, 32),
           (22, 32), (21, 24), (8, 26), (11, 22), (3, 15), (11, 15), (9, 9), (17, 13), (17, 5), (21, 8)]
    p.poly(pts, RED); p.line([(24, 35), (24, 6)], DORG); p.line([(24, 22), (13, 14)], DORG); p.line([(24, 22), (35, 14)], DORG)

def n_fallen_leaf(p):
    leaf(p, 6, 30, 40, 4, 10, ORG); p.line([(3, 34), (38, 6)], DORG)
    for t in (0.3, 0.5, 0.7): x, y = 6 + 34 * t, 30 - 26 * t; p.line([(x, y), (x - 4, y - 7)], DORG); p.line([(x, y), (x + 6, y + 4)], DORG)

def n_leaf_fluttering_in_wind(p):
    leaf(p, 6, 14, 24, 4, 6, GRN); leaf(p, 22, 30, 42, 18, 6, LGRN); p.line([(6, 14), (24, 4)], DGRN); p.line([(22, 30), (42, 18)], GRN)
    for (y, x0, x1) in ((22, 2, 18), (26, 6, 16), (10, 30, 46), (6, 34, 44)): p.line([(x0, y), (x1, y - 2)], WHT, 2)

def nest(p):
    p.chord((4, 6, 44, 36), 0, 180, BRN); p.ell((7, 17, 41, 25), DBRN)
    for k in range(9): x = 6 + k * 4; p.line([(x, 22), (x + 6, 34)], DBRN); p.line([(x + 4, 22), (x - 2, 32)], TAN)
    for (a, b) in (((2, 20), (12, 24)), ((36, 24), (46, 19)), ((10, 27), (38, 27))): p.line([a, b], TAN)

def n_empty_nest(p): nest(p)

def n_nest_with_eggs(p):
    nest(p)
    for (x, y) in ((17, 16), (24, 14), (31, 16)): p.ell((x - 4, y - 6, x + 4, y + 5), '#8fd0f5'); dot2(p, x - 2, y - 3, WHT)

def n_mushroom(p):
    p.rrect((18, 18, 30, 34), CREAM, 3); p.chord((4, 2, 44, 40), 180, 360, RED)
    for (x, y, r) in ((14, 13, 3), (24, 7, 3), (34, 13, 3), (20, 16, 1), (30, 16, 1), (8, 19, 1), (40, 19, 1)): oval(p, x, y, r, r, WHT)

def n_leafless_tree(p):
    p.poly([(20, 35), (22, 18), (26, 18), (28, 35)], BRN)
    for pts in ([(24, 20), (14, 10), (8, 8)], [(24, 20), (34, 10), (42, 8)], [(24, 19), (24, 2)], [(14, 10), (12, 2)],
                [(34, 10), (36, 1)], [(24, 10), (18, 4)], [(24, 8), (30, 2)], [(18, 15), (6, 16)], [(30, 15), (44, 17)]):
        p.line(pts, BRN, 2)


# ---- food and drink ------------------------------------------------------------------------------------------------

PEAR, OLIVE, ICE, BEAN, CRUST = '#c8d84a', '#7a8a3a', '#a8e0f8', '#a0402a', '#a8642a'


def stalk(p, x, y, h=5, c=BRN): p.line([(x, y), (x + 1, y - h)], c, 2)

def plate(p, y=30, c=WHT, rim=GREY, x0=2, x1=45):
    p.ell((x0, y - 5, x1, y + 5), rim); p.ell((x0 + 2, y - 4, x1 - 2, y + 3), c)

def bowl(p, c=WHT, x0=6, x1=42, y=18, depth=16, band=None):
    p.chord((x0, y - depth, x1, y + depth), 0, 180, c)
    if band: p.chord((x0 + 2, y - depth + 4, x1 - 2, y + depth - 3), 30, 150, band)

def steam(p, xs, y0=1, y1=9, c=GREY):
    for x in xs: p.line([(x, y1), (x - 2, y1 - 3), (x, y1 - 5), (x - 2, y0)], c)

def outline(p, pts, c=GREY, w=1): p.line(pts + [pts[0]], c, w)


# fruit

def f_grapes(p):
    p.line([(24, 8), (28, 1)], BRN, 2); leaf(p, 26, 5, 38, 2, 4, GRN)
    for (x, y) in ((16, 10), (23, 10), (30, 10), (13, 16), (20, 16), (27, 16), (34, 16), (17, 22), (24, 22), (31, 22), (20, 28), (27, 28), (24, 33)):
        oval(p, x, y, 4, 4, PUR); dot2(p, x - 2, y - 2, '#c7a3ff')

def f_melon(p):
    oval(p, 24, 19, 17, 15, LGRN)
    for x in (14, 19, 24, 29, 34): p.line([(x, 5 + abs(24 - x) // 3), (x, 33 - abs(24 - x) // 3)], CREAM)
    for y in (10, 16, 22, 28): p.line([(9 + abs(19 - y) // 2, y), (39 - abs(19 - y) // 2, y)], CREAM)
    p.line([(24, 4), (25, 0)], BRN, 2)

def f_watermelon(p):
    p.chord((2, -18, 46, 34), 0, 180, GRN); p.chord((4, -16, 44, 31), 0, 180, WHT); p.chord((6, -14, 42, 29), 0, 180, RED)
    for (x, y) in ((14, 20), (20, 24), (24, 18), (28, 24), (34, 20), (17, 14), (31, 14)): p.rect((x, y, x + 1, y + 2), BLACK)

def citrus(p, c, hi, rx=15, ry=14, pointed=False):
    oval(p, 24, 20, rx, ry, c)
    if pointed: p.poly([(24 - rx - 4, 20), (24 - rx + 2, 16), (24 - rx + 2, 24)], c); p.poly([(24 + rx + 4, 20), (24 + rx - 2, 16), (24 + rx - 2, 24)], c)
    oval(p, 17, 14, 3, 2, hi); leaf(p, 24, 6, 36, 1, 3, GRN); stalk(p, 24, 7, 3)

def f_tangerine(p): citrus(p, ORG, YEL)
def f_lemon(p): citrus(p, YEL, CREAM, 14, 12, True)
def f_lime(p): citrus(p, GRN, LGRN, 14, 12, True)

def f_banana(p):
    p.chord((2, -20, 44, 32), 20, 160, YEL); p.chord((6, -22, 42, 24), 20, 160, BG)
    p.rect((38, 13, 41, 17), BRN); p.rect((4, 13, 7, 17), BRN); p.arc((6, -14, 40, 28), 40, 140, GOLD, 1)

def f_pineapple(p):
    for (x1, y1) in ((16, 0), (24, 0), (32, 0), (12, 6), (36, 6)): leaf(p, 24, 12, x1, y1, 3, GRN)
    oval(p, 24, 23, 11, 12, YEL)
    for y in range(14, 35, 5):
        for x in range(14 + (y // 5) % 2 * 3, 36, 6):
            if ((x - 24) / 10) ** 2 + ((y - 23) / 11) ** 2 < 0.85: p.line([(x - 2, y - 2), (x, y), (x + 2, y - 2)], GOLD)

def f_mango(p):
    p.ell((8, 8, 40, 34), ORG); p.chord((8, 8, 40, 34), 180, 290, RED); oval(p, 30, 26, 4, 3, YEL)
    leaf(p, 22, 8, 36, 2, 3, GRN); stalk(p, 21, 9, 3)

def apple(p, c, hi):
    oval(p, 18, 20, 11, 13, c); oval(p, 30, 20, 11, 13, c); p.rect((18, 22, 30, 33), c)
    stalk(p, 24, 9, 6); leaf(p, 25, 5, 36, 3, 3, GRN); oval(p, 15, 15, 2, 3, hi)

def f_red_apple(p): apple(p, RED, PINKA)
def f_green_apple(p): apple(p, LGRN, WHT)

def f_pear(p):
    oval(p, 24, 24, 13, 11, PEAR); oval(p, 24, 13, 8, 9, PEAR); stalk(p, 24, 5, 4); leaf(p, 25, 3, 35, 2, 3, GRN); oval(p, 19, 22, 2, 3, CREAM)

def f_peach(p):
    oval(p, 24, 21, 15, 13, '#ffb08a'); p.chord((9, 8, 39, 34), 300, 420, PINKD); p.arc((14, 6, 30, 34), 300, 420, PINKD, 1)
    leaf(p, 24, 8, 36, 2, 4, GRN); leaf(p, 24, 8, 13, 3, 3, GRN)

def f_cherries(p):
    p.line([(14, 24), (24, 6), (32, 2)], GRN, 2); p.line([(32, 26), (26, 8)], GRN, 2); leaf(p, 26, 5, 38, 4, 3, GRN)
    for x in (14, 32): oval(p, x, 27, 7, 7, RED); dot2(p, x - 3, 24, PINKA)

def f_strawberry(p):
    p.poly([(8, 12), (40, 12), (24, 35)], RED); oval(p, 16, 14, 8, 8, RED); oval(p, 32, 14, 8, 8, RED)
    for (x, y) in ((14, 16), (22, 15), (30, 16), (18, 22), (26, 21), (34, 18), (22, 28), (28, 26)): dot2(p, x, y, YEL)
    for (x1, y1) in ((12, 6), (20, 2), (28, 2), (36, 6)): leaf(p, 24, 8, x1, y1, 2, GRN)

def f_blueberries(p):
    for (x, y) in ((15, 14), (30, 12), (22, 25), (35, 25), (10, 26)):
        oval(p, x, y, 7, 7, BLU); oval(p, x - 2, y - 2, 2, 2, '#a8c8f8'); p.rect((x - 1, y - 1, x + 1, y + 1), '#1b3f8a')

def f_kiwi_fruit(p):
    oval(p, 24, 18, 18, 16, BRN); oval(p, 24, 18, 16, 14, GRN); oval(p, 24, 18, 6, 5, CREAM)
    for k in range(12): a = math.radians(k * 30); dot2(p, round(24 + 9 * math.cos(a)), round(18 + 8 * math.sin(a)), BLACK)


# vegetables

def f_tomato(p):
    oval(p, 24, 21, 17, 13, RED); oval(p, 16, 16, 3, 2, PINKA)
    for a in (-150, -110, -70, -30): r = math.radians(a); leaf(p, 24, 9, 24 + 9 * math.cos(r), 9 + 7 * math.sin(r) + 4, 2, GRN)
    stalk(p, 24, 9, 4, GRN)

def f_olive(p):
    p.line([(4, 6), (44, 14)], BRN, 2); leaf(p, 12, 8, 6, 18, 3, DGRN); leaf(p, 34, 12, 42, 2, 3, DGRN); leaf(p, 22, 10, 26, 0, 3, DGRN)
    for (x, y) in ((18, 20), (31, 24)): p.line([(x, y - 7), (x, y - 10)], BRN); p.ell((x - 6, y - 8, x + 6, y + 8), OLIVE); dot2(p, x - 3, y - 4, PEAR)

def f_coconut(p):
    p.chord((4, 4, 44, 44), 180, 360, BRN); p.chord((7, 7, 41, 41), 180, 360, WHT); p.rect((4, 24, 44, 26), BRN)
    p.ell((4, 22, 44, 34), BRN); p.ell((7, 22, 41, 30), WHT); p.ell((12, 24, 36, 28), CREAM)

def f_avocado(p):
    p.ell((12, 10, 38, 35), DGRN); oval(p, 25, 10, 8, 9, DGRN)
    p.ell((14, 12, 36, 33), LGRN); oval(p, 25, 11, 6, 7, LGRN); oval(p, 25, 24, 7, 7, BRN); dot2(p, 22, 21, FUR)

def f_eggplant(p):
    p.line([(10, 28), (20, 22), (30, 12), (36, 8)], PUR, 12); oval(p, 9, 28, 6, 6, PUR); dot2(p, 14, 22, '#c7a3ff'); dot2(p, 20, 17, '#c7a3ff')
    for (x1, y1) in ((30, 6), (34, 16), (40, 12)): leaf(p, 38, 6, x1, y1, 3, GRN)
    stalk(p, 39, 6, 5, GRN)

def f_potato(p):
    p.ell((5, 8, 43, 32), TAN); p.ell((5, 8, 43, 32), TAN)
    for (x, y) in ((14, 14), (26, 12), (34, 20), (18, 25), (28, 26)): p.line([(x, y), (x + 2, y + 1)], FUR)
    oval(p, 12, 18, 2, 1, CREAM)

def f_carrot(p):
    p.poly([(6, 34), (34, 10), (40, 18)], ORG)
    for (x1, y1) in ((36, 0), (44, 2), (46, 10)): leaf(p, 37, 13, x1, y1, 3, GRN)
    for t in (0.3, 0.5, 0.7): x, y = 6 + 30 * t, 34 - 22 * t; p.line([(x, y - 2), (x + 3, y + 1)], DORG)

def f_ear_of_corn(p):
    leaf(p, 6, 34, 38, 0, 6, YEL)
    for t in range(2, 10):
        x, y = 6 + 32 * t / 11, 34 - 34 * t / 11
        for d in (-3, 0, 3): dot2(p, round(x + d * 0.7), round(y + d * 0.65), GOLD)
    leaf(p, 4, 35, 22, 10, 4, GRN); leaf(p, 4, 35, 30, 26, 4, GRN); leaf(p, 4, 35, 14, 8, 3, LGRN)

def f_hot_pepper(p):
    p.line([(6, 30), (14, 30), (24, 26), (32, 18), (36, 10)], RED, 7); oval(p, 6, 31, 3, 3, RED)
    p.poly([(32, 8), (42, 6), (40, 14)], GRN); p.line([(40, 8), (44, 2)], GRN, 2); p.line([(12, 27), (22, 23)], PINKA)

def f_bell_pepper(p):
    for x in (15, 24, 33): p.ell((x - 9, 8, x + 9, 34), GRN)
    p.line([(19, 10), (19, 32)], DGRN); p.line([(29, 10), (29, 32)], DGRN); p.rect((20, 4, 28, 9), DGRN); stalk(p, 24, 5, 4, DGRN)
    oval(p, 12, 16, 2, 4, LGRN)

def f_cucumber(p):
    p.line([(6, 28), (40, 8)], GRN, 11); oval(p, 6, 28, 5, 5, GRN); oval(p, 40, 8, 5, 5, LGRN); oval(p, 40, 8, 3, 3, CREAM)
    for t in (0.2, 0.4, 0.6, 0.8): x, y = 6 + 34 * t, 28 - 20 * t; dot2(p, round(x - 2), round(y - 3), DGRN); dot2(p, round(x + 2), round(y + 2), DGRN)

def f_leafy_green(p):
    for (x1, y1, c) in ((8, 4, GRN), (40, 4, GRN), (24, 0, LGRN), (4, 18, DGRN), (44, 18, DGRN)): leaf(p, 24, 34, x1, y1, 7, c)
    for (x1, y1) in ((24, 4), (10, 8), (38, 8)): p.line([(24, 34), (x1, y1)], WHT)

def f_broccoli(p):
    p.poly([(20, 20), (28, 20), (30, 35), (18, 35)], LGRN)
    for (x, y, r) in ((14, 14, 7), (24, 10, 8), (34, 14, 7), (19, 19, 6), (29, 19, 6)): oval(p, x, y, r, r, GRN)
    for (x, y) in ((12, 11), (22, 6), (27, 9), (35, 11), (18, 17), (30, 17)): oval(p, x, y, 1, 1, DGRN)

def f_garlic(p):
    oval(p, 24, 21, 14, 12, WHT); p.poly([(19, 11), (24, 0), (29, 11)], WHT)
    p.line([(19, 11), (14, 20), (17, 32)], GREY); p.line([(29, 11), (34, 20), (31, 32)], GREY); p.line([(24, 8), (24, 33)], GREY)
    for x in range(19, 31, 3): p.line([(x, 33), (x - 1, 35)], TAN)
    oval(p, 15, 23, 2, 4, PINKA)

def f_onion(p):
    oval(p, 24, 22, 15, 12, FUR); p.poly([(18, 13), (24, 2), (30, 13)], FUR); p.line([(24, 3), (26, 0)], BRN, 2)
    for x in (16, 32): p.arc((x - 8, 10, x + 8, 34), 270 if x < 24 else 90, 90 if x < 24 else 270, BRN, 1)
    p.line([(24, 8), (24, 33)], BRN); oval(p, 16, 18, 2, 3, TAN)

def f_peanuts(p):
    for (cx, cy, s) in ((16, 18, 1), (32, 18, -1)):
        oval(p, cx, cy - 7, 6, 7, TAN); oval(p, cx, cy + 7, 6, 7, TAN); p.rect((cx - 4, cy - 3, cx + 4, cy + 3), TAN)
        for dy in (-9, -4, 5, 10): p.line([(cx - 3, cy + dy), (cx + 3, cy + dy)], FUR)

def f_beans(p):
    for (x, y) in ((14, 12), (32, 14), (22, 26)):
        p.ell((x - 9, y - 6, x + 9, y + 6), BEAN); p.ell((x - 3, y - 7, x + 3, y - 3), BG); dot2(p, x - 5, y, '#d0705a')

def f_chestnut(p):
    p.poly([(24, 2), (40, 20), (38, 30), (10, 30), (8, 20)], BRN); p.ell((8, 24, 40, 34), CREAM); oval(p, 24, 4, 2, 2, TAN)
    oval(p, 18, 14, 3, 5, '#b07a45')

def f_ginger_root(p):
    for (x, y, rx, ry) in ((12, 22, 8, 7), (24, 18, 9, 8), (36, 22, 8, 7), (20, 10, 5, 6), (33, 11, 4, 5), (28, 28, 6, 5)): oval(p, x, y, rx, ry, TAN)
    for (x, y) in ((12, 22), (24, 16), (36, 22), (20, 9)): p.line([(x - 2, y), (x + 2, y)], FUR)

def f_pea_pod(p):
    p.chord((2, -6, 46, 34), 15, 165, GRN); p.chord((6, -4, 42, 28), 15, 165, DGRN)
    for x in (13, 20, 27, 34): oval(p, x, 22 - abs(24 - x) // 5, 4, 4, LGRN)
    p.line([(42, 22), (46, 16)], GRN, 2)

def f_brown_mushroom(p):
    p.rrect((18, 18, 30, 34), CREAM, 3); p.chord((5, 2, 43, 38), 180, 360, BRN); p.chord((5, 2, 43, 38), 180, 240, '#b07a45')
    for x in range(10, 40, 4): p.line([(x, 20), (24, 23)], TAN)

def f_root_vegetable(p):
    for (x1, y1) in ((14, 0), (24, 0), (34, 2)): leaf(p, 24, 14, x1, y1, 3, GRN)
    p.line([(24, 13), (24, 4)], '#c0306a', 2)
    oval(p, 24, 22, 11, 10, '#a3185a'); p.poly([(16, 26), (32, 26), (24, 35)], '#a3185a'); oval(p, 19, 18, 2, 3, PINKD)


# bread and meals

def f_bread(p):
    p.rrect((5, 14, 43, 32), FUR, 4); oval(p, 13, 15, 9, 8, FUR); oval(p, 24, 13, 10, 9, FUR); oval(p, 35, 15, 9, 8, FUR)
    for x in (12, 22, 32): p.line([(x, 10), (x + 5, 16)], TAN, 2)
    p.rect((7, 26, 41, 30), CRUST)

def f_croissant(p):
    for (x, y, r, c) in ((8, 24, 5, CRUST), (40, 24, 5, CRUST), (14, 19, 7, FUR), (34, 19, 7, FUR), (24, 16, 9, TAN)): oval(p, x, y, r, r, c)
    for x in (17, 31): p.line([(x, 12), (x + (2 if x > 24 else -2), 25)], CRUST)

def f_baguette_bread(p):
    p.line([(5, 32), (43, 4)], FUR, 10); oval(p, 5, 32, 5, 5, FUR); oval(p, 43, 4, 5, 4, FUR)
    for t in (0.25, 0.45, 0.65, 0.85): x, y = 5 + 38 * t, 32 - 28 * t; p.line([(x - 4, y - 1), (x + 1, y + 3)], CREAM, 2)

def f_flatbread(p):
    p.ell((3, 6, 45, 32), TAN); p.ell((6, 9, 42, 29), CREAM)
    for (x, y) in ((14, 14), (24, 12), (33, 15), (18, 22), (29, 23), (38, 21), (10, 20)): p.ell((x - 2, y - 1, x + 2, y + 2), FUR)

def f_pretzel(p):
    p.arc((4, 4, 26, 30), 0, 360, CRUST, 5); p.arc((22, 4, 44, 30), 0, 360, CRUST, 5)
    p.line([(10, 32), (24, 18), (38, 32)], CRUST, 5)
    for (x, y) in ((8, 10), (15, 5), (33, 5), (40, 11), (24, 13), (12, 26), (36, 26)): p.rect((x, y, x + 1, y), WHT)

def f_bagel(p):
    oval(p, 24, 18, 19, 15, FUR); oval(p, 24, 16, 17, 12, TAN); oval(p, 24, 18, 6, 4, BG)
    for (x, y) in ((14, 10), (22, 7), (31, 9), (36, 16), (12, 19), (30, 25), (18, 25)): p.rect((x, y, x + 1, y), CREAM)

def f_pancakes(p):
    plate(p, 31)
    for y in (26, 21, 16, 11): p.ell((8, y - 4, 40, y + 4), CRUST); p.ell((8, y - 5, 40, y + 2), TAN)
    p.ell((8, 3, 40, 12), DBRN); p.rect((20, 4, 28, 8), YEL); p.line([(34, 9), (34, 18)], DBRN, 2)

def f_waffle(p):
    p.rrect((7, 3, 41, 33), GOLD, 4); p.rrect((9, 5, 39, 31), TAN, 3)
    for k in range(1, 5): p.line([(9 + k * 6, 5), (9 + k * 6, 31)], GOLD, 2); p.line([(9, 5 + k * 5 + 1), (39, 5 + k * 5 + 1)], GOLD, 2)

def f_cheese_wedge(p):
    p.poly([(4, 18), (40, 6), (44, 14), (44, 32), (4, 32)], YEL); p.poly([(4, 18), (40, 6), (44, 14), (8, 20)], '#ffe07a')
    for (x, y, r) in ((14, 26, 3), (26, 22, 2), (34, 27, 3), (38, 18, 2), (20, 29, 1)): oval(p, x, y, r, r, GOLD)

def f_meat_on_bone(p):
    p.line([(8, 28), (38, 8)], WHT, 4)
    for (x, y) in ((6, 30), (40, 6)): oval(p, x - 2, y, 3, 3, WHT); oval(p, x + 2, y, 3, 3, WHT)
    p.ell((12, 8, 36, 30), BRN); p.ell((14, 10, 30, 22), FUR)

def f_poultry_leg(p):
    p.line([(28, 22), (40, 32)], WHT, 4); oval(p, 42, 31, 3, 3, WHT); oval(p, 39, 34, 3, 3, WHT)
    p.ell((4, 2, 32, 28), FUR); oval(p, 13, 10, 5, 4, TAN); dot2(p, 22, 18, CRUST); dot2(p, 10, 20, CRUST)

def f_cut_of_meat(p):
    p.ell((4, 6, 44, 32), WHT); p.ell((6, 8, 42, 30), RED); oval(p, 30, 15, 5, 4, WHT); oval(p, 30, 15, 2, 2, PINKA)
    for (a, b) in (((10, 22), (22, 26)), ((14, 14), (22, 18))): p.line([a, b], PINKA)

def f_bacon(p):
    for y0 in (6, 20):
        pts = [(4 + k * 4, y0 + round(3 * math.sin(k * 0.9))) for k in range(11)]
        p.line(pts, RED, 9); p.line([(x, y + 1) for x, y in pts], PINKA, 2); p.line([(x, y - 3) for x, y in pts], WHT, 1)

def f_hamburger(p):
    p.chord((6, 0, 42, 24), 180, 360, FUR)
    for (x, y) in ((16, 5), (24, 3), (32, 5), (20, 8), (28, 8)): p.rect((x, y, x + 1, y), CREAM)
    p.line([(5, 13), (11, 15), (17, 13), (23, 15), (29, 13), (35, 15), (43, 13)], GRN, 3)
    p.poly([(7, 16), (41, 16), (36, 21), (12, 21)], YEL); p.rrect((5, 19, 43, 25), DBRN, 3); p.rrect((7, 26, 41, 32), FUR, 3)

def f_french_fries(p):
    for (k, x) in enumerate(range(13, 36, 4)): p.rect((x, 3 + (k % 3) * 3, x + 2, 20), YEL)
    p.poly([(9, 14), (39, 14), (35, 34), (13, 34)], RED); p.chord((14, 10, 34, 22), 0, 180, YEL)
    p.ell((20, 20, 28, 27), YEL); p.ell((22, 22, 26, 25), RED)

def f_pizza(p):
    p.poly([(4, 4), (44, 4), (24, 35)], YEL); p.rect((4, 1, 44, 5), CRUST)
    for (x, y) in ((16, 10), (30, 10), (24, 20), (23, 27)): oval(p, x, y, 3, 3, RED)
    for (x, y) in ((22, 11), (31, 17), (17, 16)): dot2(p, x, y, GRN)

def f_hot_dog(p):
    p.line([(6, 26), (40, 10)], FUR, 12); p.line([(4, 22), (44, 6)], '#b3402a', 5); p.line([(10, 21), (14, 17), (18, 19), (22, 15), (26, 17), (30, 13), (34, 15), (38, 11)], YEL, 2)
    p.line([(8, 29), (42, 13)], FUR, 4)

def f_sandwich(p):
    p.poly([(4, 30), (40, 4), (44, 30)], TAN); p.poly([(4, 30), (40, 4), (44, 30)], TAN)
    p.line([(4, 30), (40, 4)], FUR, 2); p.rect((4, 26, 44, 30), FUR)
    p.line([(8, 24), (14, 22), (20, 24), (26, 22), (32, 24), (38, 22), (44, 24)], GRN, 2)
    p.poly([(14, 22), (44, 22), (44, 18), (20, 18)], RED); p.rect((4, 31, 44, 33), FUR)

def f_taco(p):
    for (x, y, c) in ((14, 12, GRN), (20, 9, RED), (28, 8, GRN), (34, 11, DBRN), (24, 12, YEL), (38, 14, GRN)): oval(p, x, y, 4, 3, c)
    p.chord((4, 6, 44, 46), 180, 360, GOLD); p.chord((6, 10, 42, 46), 180, 360, YEL)
    for (x, y) in ((12, 22), (20, 18), (30, 19), (36, 24)): dot2(p, x, y, GOLD)

def f_burrito(p):
    p.line([(6, 30), (36, 10)], CREAM, 14); oval(p, 6, 30, 7, 7, CREAM)
    oval(p, 38, 9, 7, 7, TAN); oval(p, 38, 9, 5, 5, DBRN); dot2(p, 36, 7, RED); dot2(p, 39, 10, GRN); dot2(p, 40, 6, YEL)
    p.poly([(2, 24), (20, 13), (26, 22), (8, 34)], GREY); p.line([(4, 26), (20, 16)], WHT)

def f_tamale(p):
    p.poly([(4, 20), (16, 8), (32, 8), (44, 20), (32, 32), (16, 32)], '#d8c080')
    p.ell((14, 13, 34, 27), YEL); p.ell((18, 16, 30, 24), RED)
    p.line([(16, 8), (16, 32)], '#a89050', 2); p.line([(32, 8), (32, 32)], '#a89050', 2)

def f_stuffed_flatbread(p):
    p.chord((4, -4, 44, 36), 20, 160, CREAM)
    for (x, y, c) in ((14, 18, GRN), (20, 15, RED), (27, 16, GRN), (33, 18, BRN), (24, 19, YEL), (17, 21, BRN)): oval(p, x, y, 4, 3, c)
    p.poly([(6, 22), (42, 22), (36, 32), (12, 32)], TAN); p.line([(6, 22), (42, 22)], FUR)

def f_falafel(p):
    bowl(p, WHT, 4, 44, 20, 14)
    for (x, y) in ((16, 15), (32, 15), (24, 10)): oval(p, x, y, 7, 6, BRN); dot2(p, x - 2, y - 2, FUR); dot2(p, x + 2, y + 1, DBRN)
    leaf(p, 8, 16, 2, 8, 2, GRN)

def f_egg(p): p.ell((13, 2, 35, 34), WHT); p.ell((13, 10, 35, 34), WHT); p.ell((16, 10, 20, 18), CREAM)

def f_cooking(p):
    p.line([(34, 24), (46, 32)], BLACK, 4); oval(p, 20, 20, 18, 14, BLACK); oval(p, 20, 20, 15, 11, DGREY)
    p.ell((8, 11, 30, 29), WHT); oval(p, 19, 19, 5, 5, YEL); dot2(p, 17, 17, WHT)

def f_shallow_pan_of_food(p):
    for x in (2, 44): p.rect((x - 2, 14, x + 2, 20), BLACK)
    oval(p, 24, 18, 21, 14, BLACK); oval(p, 24, 17, 19, 12, GOLD)
    for (x, y, c) in ((14, 14, RED), (28, 12, GRN), (34, 20, RED), (20, 22, GRN), (24, 16, '#ff9e7a'), (32, 14, '#ff9e7a'), (12, 20, BLACK)): oval(p, x, y, 2, 2, c)

def f_pot_of_food(p):
    steam(p, (18, 26, 34), 0, 9)
    p.rect((4, 14, 44, 17), GREY); p.rrect((8, 15, 40, 34), DGREY, 4); p.rect((2, 18, 8, 21), DGREY); p.rect((40, 18, 46, 21), DGREY)
    p.ell((8, 11, 40, 19), DORG); oval(p, 16, 14, 2, 2, GRN); oval(p, 28, 15, 2, 2, ORG); oval(p, 33, 13, 2, 2, GRN)

def f_fondue(p):
    p.line([(28, 18), (40, 0)], GREY, 1); p.rect((38, 0, 44, 5), TAN)
    p.ell((6, 10, 42, 20), YEL); p.chord((6, 0, 42, 36), 0, 180, RED); p.ell((6, 12, 42, 18), YEL)
    p.rect((10, 28, 38, 32), BLACK); p.rect((14, 32, 16, 35), BLACK); p.rect((32, 32, 34, 35), BLACK)
    p.ell((18, 31, 30, 34), ORG)

def f_bowl_with_spoon(p):
    p.line([(28, 14), (44, 0)], GREY, 2); p.ell((26, 10, 32, 16), GREY)
    p.ell((6, 12, 42, 20), CREAM)
    for (x, y) in ((14, 15), (20, 14), (26, 16), (33, 14), (18, 17)): oval(p, x, y, 2, 1, GOLD)
    bowl(p, TBLUE, 6, 42, 16, 18)

def f_green_salad(p):
    for (x, y, r, c) in ((14, 14, 7, GRN), (24, 10, 8, LGRN), (34, 14, 7, GRN), (20, 14, 5, DGRN)): oval(p, x, y, r, r, c)
    oval(p, 30, 12, 3, 3, RED); oval(p, 16, 10, 3, 3, RED)
    bowl(p, WHT, 4, 44, 16, 18, TBLUE)

def f_popcorn(p):
    for (x, y) in ((14, 9), (20, 5), (26, 6), (32, 9), (17, 13), (24, 11), (31, 13), (38, 13), (10, 13)): oval(p, x, y, 4, 4, WHT); dot2(p, x, y, CREAM)
    p.poly([(9, 14), (39, 14), (35, 35), (13, 35)], WHT)
    for x in (13, 21, 29): p.poly([(x, 14), (x + 4, 14), (x + 3, 35), (x + 1, 35)], RED)
    p.poly([(37, 14), (39, 14), (35, 35), (34, 35)], RED)

def f_butter(p):
    plate(p, 28)
    p.poly([(10, 14), (30, 10), (38, 16), (38, 26), (18, 30), (10, 24)], YEL); p.poly([(10, 14), (30, 10), (38, 16), (18, 20)], '#ffe07a')
    p.line([(18, 20), (18, 30)], GOLD)

def f_salt(p):
    p.chord((14, 2, 34, 20), 180, 360, GREY); p.rect((14, 10, 34, 12), GREY)
    for (x, y) in ((20, 6), (24, 4), (28, 6)): dot2(p, x, y, BLACK)
    p.poly([(14, 12), (34, 12), (36, 34), (12, 34)], WHT); p.rect((14, 18, 34, 26), TBLUE); glyph(p, 'S', WHT, (19, 18, 29, 26))

def f_canned_food(p):
    p.rect((10, 6, 38, 32), GREY); p.ell((10, 2, 38, 10), GREY); p.ell((12, 3, 36, 9), WHT); p.ell((10, 28, 38, 35), GREY)
    p.rect((10, 12, 38, 26), RED); p.ell((18, 14, 30, 24), WHT); oval(p, 24, 19, 3, 3, ORG)
    p.line([(10, 12), (38, 12)], DGREY); p.line([(10, 26), (38, 26)], DGREY)

def f_bento_box(p):
    p.rect((3, 4, 45, 33), BLACK); p.rect((5, 6, 25, 31), WHT); p.rect((27, 6, 43, 17), GRN); p.rect((27, 19, 43, 31), ORG)
    oval(p, 15, 18, 3, 3, RED); p.rect((29, 8, 33, 15), LGRN); p.rect((35, 21, 41, 25), YEL)

def f_rice_cracker(p):
    oval(p, 24, 18, 18, 16, FUR); oval(p, 24, 18, 16, 14, TAN); p.chord((6, 2, 42, 34), 300, 420, BLACK)
    for (x, y) in ((14, 12), (20, 24), (26, 10)): dot2(p, x, y, FUR)

def f_rice_ball(p):
    p.poly([(24, 2), (44, 32), (4, 32)], WHT); oval(p, 24, 6, 4, 4, WHT); p.ell((4, 26, 44, 34), WHT)
    p.rect((16, 20, 32, 34), BLACK); p.rect((18, 22, 30, 22), DGRN)

def f_cooked_rice(p):
    for (x, y) in ((14, 14), (20, 10), (27, 10), (33, 14), (24, 14)): oval(p, x, y, 6, 5, WHT)
    for (x, y) in ((16, 12), (24, 8), (30, 12), (21, 15)): dot2(p, x, y, CREAM)
    bowl(p, TBLUE, 4, 44, 16, 18, WHT)

def f_curry_rice(p):
    plate(p, 26, WHT, GREY, 1, 46)
    p.ell((6, 16, 26, 30), WHT); p.ell((22, 16, 42, 30), '#c47a1a'); oval(p, 30, 22, 3, 2, ORG); oval(p, 36, 24, 2, 2, ORG); oval(p, 28, 26, 2, 2, BRN)
    p.line([(30, 20), (44, 6)], GREY, 2); p.ell((27, 17, 33, 22), GREY)

def f_steaming_bowl(p):
    steam(p, (16, 22), 0, 8); p.line([(28, 0), (40, 16)], BRN, 2); p.line([(34, 0), (42, 14)], BRN, 2)
    p.ell((6, 12, 42, 20), YEL); p.line([(10, 15), (38, 15)], GOLD); oval(p, 30, 15, 3, 2, WHT); oval(p, 30, 15, 1, 1, PINKA); leaf(p, 12, 15, 20, 14, 2, GRN)
    bowl(p, RED, 6, 42, 16, 18, '#ffcf6a')

def f_spaghetti(p):
    plate(p, 26, WHT, GREY, 1, 46)
    for k in range(5): p.arc((8 + k * 2, 14 + k, 40 - k * 2, 32 - k), 0, 360, YEL, 2)
    p.ell((14, 14, 34, 26), YEL); p.ell((18, 15, 30, 22), RED); oval(p, 24, 17, 3, 3, BRN); leaf(p, 20, 15, 16, 12, 2, GRN)

def f_roasted_sweet_potato(p):
    p.line([(8, 26), (40, 12)], '#8a2a4a', 13); oval(p, 7, 27, 6, 6, '#8a2a4a'); oval(p, 41, 11, 6, 6, '#8a2a4a')
    p.poly([(18, 14), (32, 8), (36, 18), (22, 24)], YEL); p.line([(20, 18), (32, 13)], GOLD)

def f_oden(p):
    p.line([(4, 35), (40, 0)], TAN, 2)
    p.poly([(10, 20), (20, 20), (15, 30)], GREY); oval(p, 22, 15, 6, 6, YEL); p.rrect((26, 2, 36, 12), CREAM, 2)
    p.line([(28, 5), (34, 9)], BRN)

def f_sushi(p):
    p.rrect((6, 18, 42, 32), WHT, 5)
    p.rrect((4, 8, 44, 22), '#ff8a65', 5)
    for x in (14, 22, 30, 38): p.line([(x, 9), (x - 4, 21)], '#ffd0b8', 2)
    p.rect((20, 8, 26, 32), BLACK)

def f_fried_shrimp(p):
    p.line([(6, 30), (14, 22), (24, 14), (34, 10)], GOLD, 11)
    for (x, y) in ((10, 25), (16, 20), (22, 16), (28, 12)): dot2(p, x, y, CRUST)
    p.poly([(34, 8), (46, 0), (44, 8), (46, 14)], RED); oval(p, 6, 30, 5, 5, GOLD)

def f_fish_cake_with_swirl(p):
    for k in range(20): a = math.radians(k * 18); oval(p, 24 + 16 * math.cos(a), 18 + 15 * math.sin(a), 3, 3, WHT)
    oval(p, 24, 18, 16, 15, WHT); spiral(p, 24, 18, 11, 2, PINKD, 2)

def f_moon_cake(p):
    for k in range(12): a = math.radians(k * 30); oval(p, 24 + 15 * math.cos(a), 18 + 14 * math.sin(a), 4, 4, CRUST)
    oval(p, 24, 18, 15, 14, CRUST); oval(p, 24, 18, 12, 11, GOLD); oval(p, 24, 18, 5, 5, CRUST); star(p, 24, 18, 4, YEL)

def f_dango(p):
    p.line([(24, 2), (24, 35)], TAN, 2)
    for (y, c) in ((8, PINKA), (18, WHT), (28, LGRN)): oval(p, 24, y, 7, 5, c)

def f_dumpling(p):
    p.chord((4, 4, 44, 40), 180, 360, CREAM); p.rect((4, 22, 44, 26), CREAM)
    for x in range(10, 40, 5): p.line([(x, 6 + abs(24 - x) // 3), (x + 2, 13 + abs(24 - x) // 4)], TAN)
    p.ell((8, 22, 40, 30), TAN)

def f_fortune_cookie(p):
    p.ell((3, 8, 45, 34), GOLD); p.poly([(16, 6), (24, 20), (32, 6)], BG); p.line([(24, 20), (24, 32)], CRUST, 2)
    p.arc((6, 10, 22, 32), 200, 300, CRUST, 1); p.arc((26, 10, 42, 32), 240, 340, CRUST, 1)
    p.poly([(26, 20), (44, 14), (46, 18), (28, 24)], WHT); p.line([(32, 20), (42, 17)], RED)

def f_takeout_box(p):
    p.arc((14, 0, 34, 20), 180, 360, RED, 2)
    p.poly([(10, 10), (38, 10), (34, 34), (14, 34)], WHT); p.poly([(10, 10), (24, 16), (38, 10), (24, 4)], CREAM)
    p.poly([(16, 18), (32, 18), (30, 28), (18, 28)], RED); glyph(p, '福', WHT, (19, 19, 29, 27), 'cjk')


# sweets

def f_soft_ice_cream(p):
    p.poly([(15, 16), (33, 16), (24, 35)], TAN)
    for (a, b) in (((18, 18), (27, 30)), ((30, 18), (21, 30))): p.line([a, b], FUR)
    for (y, w) in ((14, 12), (9, 9), (4, 6)): p.ell((24 - w, y - 4, 24 + w, y + 4), WHT)
    p.poly([(22, 1), (24, -3), (27, 1)], WHT); p.line([(14, 13), (34, 13)], CREAM); p.line([(17, 8), (31, 8)], CREAM)

def f_shaved_ice(p):
    p.chord((8, 0, 40, 30), 180, 360, WHT); p.chord((8, 0, 40, 30), 200, 300, RED)
    p.ell((14, 4, 22, 12), RED)
    p.line([(28, 6), (36, 2)], GREY, 2)
    bowl(p, TBLUE, 6, 42, 15, 18, WHT); p.rect((20, 32, 28, 35), TBLUE)

def f_ice_cream(p):
    for (x, y, c) in ((16, 12, PINKA), (32, 12, BRN), (24, 6, CREAM)): oval(p, x, y, 8, 7, c)
    oval(p, 24, 0, 2, 2, RED)
    bowl(p, GREY, 6, 42, 16, 16, WHT); p.rect((20, 31, 28, 35), GREY)

def f_doughnut(p):
    oval(p, 24, 18, 19, 16, TAN); oval(p, 24, 17, 17, 13, PINKA); oval(p, 24, 18, 6, 5, TAN); oval(p, 24, 18, 4, 3, BG)
    for (x, y, c) in ((14, 10, BLU), (22, 7, YEL), (32, 9, WHT), (36, 17, GRN), (12, 20, YEL), (30, 25, BLU), (18, 26, WHT), (36, 23, RED)):
        p.line([(x, y), (x + 2, y + 1)], c, 1)

def f_cookie(p):
    oval(p, 24, 18, 18, 16, FUR); oval(p, 20, 14, 12, 10, TAN)
    for (x, y) in ((14, 12), (24, 9), (32, 14), (18, 22), (28, 24), (36, 22), (22, 16)): p.rect((x, y, x + 2, y + 2), DBRN)

def f_birthday_cake(p):
    for x in (16, 24, 32): p.rect((x - 1, 1, x, 8), WHT); oval(p, x - 0.5, 0, 1, 1, ORG)
    p.rrect((10, 8, 38, 18), PINKA, 2); p.rrect((4, 18, 44, 33), PINKA, 2)
    p.line([(10, 10), (14, 13), (18, 10), (22, 13), (26, 10), (30, 13), (34, 10), (38, 13)], WHT, 2)
    p.line([(4, 20), (9, 24), (14, 20), (19, 24), (24, 20), (29, 24), (34, 20), (39, 24), (44, 20)], WHT, 2)
    p.rect((2, 32, 46, 34), GREY)

def f_shortcake(p):
    p.poly([(4, 18), (34, 8), (44, 14), (44, 32), (4, 32)], CREAM)
    p.rect((4, 22, 44, 24), RED); p.rect((4, 27, 44, 28), PINKA)
    p.poly([(4, 18), (34, 8), (44, 14), (14, 22)], WHT); p.poly([(30, 4), (36, 4), (33, 12)], RED); oval(p, 33, 6, 3, 3, RED)
    for (x, y) in ((8, 20), (20, 16), (26, 15)): oval(p, x, y, 2, 2, WHT)

def f_cupcake(p):
    oval(p, 24, 2, 3, 3, RED)
    for (y, w) in ((15, 15), (10, 12), (6, 8)): p.ell((24 - w, y - 5, 24 + w, y + 5), PINKA)
    p.poly([(9, 18), (39, 18), (35, 35), (13, 35)], TBLUE)
    for x in (15, 21, 27, 33): p.line([(x, 18), (x + (24 - x) // 6, 35)], WHT)
    for (x, y) in ((16, 12), (24, 9), (31, 13), (20, 5)): p.line([(x, y), (x + 2, y)], WHT)

def f_pie(p):
    p.poly([(4, 16), (36, 4), (44, 12), (44, 30), (4, 30)], CRUST); p.poly([(6, 18), (36, 8), (42, 13), (42, 22), (6, 22)], RED)
    p.poly([(4, 16), (36, 4), (44, 12), (12, 20)], TAN)
    for (a, b) in (((12, 14), (20, 17)), ((22, 10), (30, 13)), ((16, 12), (32, 6))): p.line([a, b], CRUST)
    p.rect((4, 22, 44, 30), TAN)

def f_chocolate_bar(p):
    p.poly([(4, 14), (30, 2), (44, 22), (18, 34)], DBRN)
    for t in (0.33, 0.66): p.line([(4 + 26 * t, 14 - 12 * t), (18 + 26 * t, 34 - 12 * t)], BRN, 1); p.line([(4 + 14 * t, 14 + 20 * t), (30 + 14 * t, 2 + 20 * t)], BRN, 1)
    p.poly([(17, 34), (11, 25), (37, 13), (44, 22)], RED); p.line([(12, 26), (38, 14)], GOLD, 2)

def f_candy(p):
    p.poly([(4, 8), (14, 14), (14, 22), (4, 28)], RED); p.poly([(44, 8), (34, 14), (34, 22), (44, 28)], RED)
    oval(p, 24, 18, 11, 9, RED)
    for x in (18, 24, 30): p.line([(x - 3, 10), (x + 3, 26)], WHT, 2)

def f_lollipop(p):
    p.line([(24, 22), (24, 35)], WHT, 2); oval(p, 24, 13, 12, 12, PINKA); spiral(p, 24, 13, 11, 3, RED, 2)

def f_custard(p):
    plate(p, 29)
    p.poly([(14, 8), (34, 8), (40, 28), (8, 28)], YEL); p.ell((14, 4, 34, 12), BRN); p.poly([(14, 8), (34, 8), (33, 12), (15, 12)], BRN)
    p.line([(20, 12), (19, 18)], BRN, 2); p.line([(30, 12), (31, 16)], BRN, 2); oval(p, 24, 4, 2, 2, RED)

def f_honey_pot(p):
    p.ell((8, 8, 40, 35), ORG); p.rect((14, 4, 34, 10), ORG); p.ell((14, 2, 34, 8), YEL)
    p.line([(17, 6), (17, 14)], YEL, 3); p.line([(30, 6), (30, 12)], YEL, 3)
    p.rect((14, 18, 34, 28), CREAM); glyph(p, 'HONEY', BRN, (15, 20, 33, 26))


# drinks

def f_baby_bottle(p):
    p.poly([(21, 1), (27, 1), (28, 7), (20, 7)], TAN); p.rect((17, 7, 31, 11), TBLUE)
    p.rrect((16, 11, 32, 34), WHT, 3)
    p.rect((17, 18, 31, 33), CREAM)
    for y in (16, 22, 28): p.line([(16, y), (20, y)], TBLUE)

def f_glass_of_milk(p):
    p.poly([(14, 10), (34, 10), (32, 33), (16, 33)], WHT); p.line([(13, 4), (15, 34), (33, 34), (35, 4)], GREY)
    p.line([(13, 4), (35, 4)], GREY); p.line([(15, 12), (33, 12)], CREAM)

def f_hot_beverage(p):
    steam(p, (19, 25, 31), 0, 8); plate(p, 31, WHT, GREY, 4, 44)
    p.arc((32, 14, 44, 26), 270, 450, WHT, 3); p.chord((8, 0, 38, 34), 0, 180, WHT); p.rect((8, 12, 38, 17), WHT)
    p.ell((10, 10, 36, 16), BRN)

def f_teapot(p):
    p.line([(36, 14), (42, 8), (46, 6)], GRN, 4); p.arc((2, 12, 14, 26), 90, 270, GRN, 3)
    p.ell((8, 8, 40, 34), GRN); p.chord((14, 2, 34, 16), 180, 360, LGRN); oval(p, 24, 3, 2, 2, LGRN)
    p.ell((14, 16, 26, 26), WHT); oval(p, 20, 21, 2, 2, PINKA)

def f_teacup_without_handle(p):
    steam(p, (20, 28), 0, 8); p.poly([(10, 10), (38, 10), (34, 34), (14, 34)], GRN); p.ell((10, 7, 38, 13), DGRN); p.ell((12, 8, 36, 12), '#d8e8a0')
    p.rect((10, 18, 38, 20), LGRN)

def f_sake(p):
    p.poly([(14, 34), (14, 16), (19, 6), (19, 1), (25, 1), (25, 6), (30, 16), (30, 34)], WHT); p.rect((14, 18, 30, 26), TBLUE); oval(p, 22, 22, 3, 3, WHT)
    p.rect((32, 26, 44, 34), WHT); p.rect((34, 26, 42, 28), CREAM)

def f_bottle_with_popping_cork(p):
    p.line([(8, 34), (28, 14)], DGRN, 12); p.line([(28, 14), (34, 8)], DGRN, 5); p.line([(14, 30), (22, 22)], GOLD, 5)
    p.rect((38, 0, 43, 5), TAN)
    for (x, y) in ((36, 10), (40, 12), (34, 4), (44, 10), (38, 16)): oval(p, x, y, 1, 1, WHT)

def f_wine_glass(p):
    p.chord((12, -6, 36, 22), 0, 180, RED); p.arc((12, -6, 36, 22), 0, 180, GREY, 1); p.line([(12, 0), (12, 8)], GREY); p.line([(36, 0), (36, 8)], GREY)
    p.line([(24, 22), (24, 32)], GREY, 2); p.ell((15, 31, 33, 35), GREY)

def f_cocktail_glass(p):
    p.poly([(8, 4), (40, 4), (24, 20)], ICE); outline(p, [(6, 2), (42, 2), (24, 21)], GREY)
    p.line([(24, 20), (24, 32)], GREY, 2); p.ell((15, 31, 33, 35), GREY)
    p.line([(30, 0), (20, 12)], BRN); oval(p, 21, 10, 3, 3, OLIVE); dot2(p, 21, 10, RED)

def f_tropical_drink(p):
    p.poly([(12, 10), (36, 10), (32, 34), (16, 34)], ORG); p.poly([(14, 22), (34, 22), (32, 34), (16, 34)], RED)
    outline(p, [(12, 10), (36, 10), (32, 34), (16, 34)], GREY)
    p.line([(30, 10), (40, 0)], WHT, 2); p.chord((2, 0, 26, 18), 180, 360, PINKA); p.line([(14, 9), (18, 14)], TAN); p.line([(14, 0), (14, 9)], PINKD)
    oval(p, 36, 10, 3, 3, YEL)

def mug(p, x0, top=8, beer=YEL):
    p.arc((x0 + 14, top + 6, x0 + 24, top + 18), 270, 450, WHT, 3)
    p.rect((x0, top + 3, x0 + 17, top + 25), beer); outline(p, [(x0, top), (x0 + 17, top), (x0 + 17, top + 25), (x0, top + 25)], GREY)
    for k in range(4): oval(p, x0 + 2 + k * 4, top + 1, 3, 3, WHT)
    for x in (x0 + 5, x0 + 11): p.line([(x, top + 8), (x, top + 22)], GOLD)

def f_beer_mug(p): mug(p, 12, 6)

def f_clinking_beer_mugs(p):
    mug(p, 2, 8); mug(p, 24, 4)
    for (a, b) in (((22, 0), (22, 3)), ((19, 1), (17, -1)), ((25, 1), (27, -1))): p.line([a, b], YEL)

def flute(p, x, tilt):
    p.poly([(x - 4 + tilt, 2), (x + 4 + tilt, 2), (x + 3, 20), (x - 3, 20)], YEL); outline(p, [(x - 4 + tilt, 2), (x + 4 + tilt, 2), (x + 3, 20), (x - 3, 20)], GREY)
    p.line([(x, 20), (x, 31)], GREY, 2); p.line([(x - 5, 32), (x + 5, 32)], GREY, 2)
    for (dx, dy) in ((-1, 10), (1, 14), (0, 6)): dot2(p, x + dx, dy, WHT)

def f_clinking_glasses(p):
    flute(p, 16, 4); flute(p, 32, -4)
    for (a, b) in (((24, 0), (24, 3)), ((21, 1), (19, -1)), ((27, 1), (29, -1))): p.line([a, b], YEL)

def f_tumbler_glass(p):
    p.rect((12, 16, 36, 33), GOLD); p.rect((16, 18, 22, 24), ICE); p.rect((25, 17, 31, 23), ICE)
    outline(p, [(10, 6), (38, 6), (37, 34), (11, 34)], GREY, 2)

def f_pouring_liquid(p):
    p.poly([(4, 6), (24, 2), (28, 14), (10, 22)], ICE); outline(p, [(2, 4), (24, 0), (30, 16), (8, 24)], GREY, 2)
    p.line([(28, 6), (34, 14), (36, 24), (36, 32)], SEA, 3); p.ell((26, 30, 46, 35), SEA)

def f_cup_with_straw(p):
    p.line([(28, 0), (24, 8)], WHT, 2); p.line([(28, 0), (34, 0)], WHT, 2)
    p.rect((12, 6, 36, 10), WHT); p.poly([(13, 10), (35, 10), (32, 34), (16, 34)], RED); p.rect((15, 18, 33, 22), WHT)

def f_bubble_tea(p):
    p.line([(26, 0), (22, 30)], PINKA, 3)
    p.poly([(12, 8), (36, 8), (32, 34), (16, 34)], '#c8905a'); p.ell((12, 4, 36, 12), WHT); p.ell((14, 5, 34, 11), CREAM)
    for (x, y) in ((18, 30), (24, 31), (30, 30), (21, 25), (27, 26)): oval(p, x, y, 2, 2, BLACK)
    outline(p, [(12, 8), (36, 8), (32, 34), (16, 34)], GREY)

def f_beverage_box(p):
    p.line([(30, 6), (34, 0), (40, 0)], WHT, 2)
    p.poly([(12, 6), (32, 6), (36, 10), (36, 34), (16, 34), (12, 30)], ORG); p.poly([(32, 6), (36, 10), (36, 34), (32, 30)], DORG)
    p.rect((12, 6, 32, 30), ORG); oval(p, 22, 18, 6, 6, YEL); leaf(p, 22, 12, 28, 9, 2, GRN)

def f_mate(p):
    p.line([(26, 14), (34, 0)], GREY, 2); p.rect((32, 0, 36, 2), GREY)
    oval(p, 24, 22, 14, 13, BRN); p.rect((14, 10, 34, 14), DBRN); p.ell((14, 8, 34, 14), GRN)
    for x in (16, 24, 32): p.line([(x, 14), (x, 33)], DBRN)

def f_ice(p):
    for (x0, y0) in ((6, 14), (24, 6), (22, 20)):
        p.poly([(x0, y0 + 4), (x0 + 10, y0), (x0 + 18, y0 + 4), (x0 + 18, y0 + 14), (x0 + 8, y0 + 18), (x0, y0 + 14)], ICE)
        p.poly([(x0, y0 + 4), (x0 + 10, y0), (x0 + 18, y0 + 4), (x0 + 8, y0 + 8)], WHT); p.line([(x0 + 8, y0 + 8), (x0 + 8, y0 + 18)], SEA)


# dishes and tools

def f_chopsticks(p): p.line([(4, 34), (40, 0)], RED, 3); p.line([(10, 35), (46, 6)], BRN, 3); p.line([(32, 8), (40, 0)], CREAM, 3)

def fork(p, x, y0, y1):
    p.rect((x - 4, y0, x + 4, y0 + 6), GREY); p.rect((x - 1, y0 + 6, x + 1, y1), GREY)
    for dx in (-3, 0, 3): p.line([(x + dx, y0 - 5), (x + dx, y0)], GREY)

def knife(p, x, y0, y1):
    p.poly([(x - 2, y0), (x + 2, y0 - 2), (x + 2, y0 + 12), (x - 2, y0 + 12)], GREY); p.rect((x - 1, y0 + 12, x + 1, y1), DGREY)

def f_fork_and_knife_with_plate(p):
    p.ell((10, 2, 38, 34), WHT); p.ell((13, 5, 35, 31), GREY); p.ell((15, 7, 33, 29), WHT)
    fork(p, 5, 9, 33); knife(p, 43, 6, 33)

def f_fork_and_knife(p):
    fork(p, 18, 7, 34); knife(p, 30, 4, 34)

def f_spoon(p): p.ell((17, 1, 31, 16), GREY); p.ell((19, 3, 29, 13), '#b8bfcc'); p.rect((23, 16, 25, 35), GREY)

def f_kitchen_knife(p):
    p.poly([(2, 8), (30, 8), (30, 18), (14, 18)], GREY); p.line([(4, 9), (29, 9)], WHT); p.rect((30, 9, 46, 17), BRN)
    for x in (35, 41): dot2(p, x, 12, CREAM)

def f_jar(p):
    p.rect((14, 2, 34, 8), GREY); p.rrect((10, 8, 38, 34), WHT, 5); p.rrect((12, 10, 36, 32), ICE, 4); p.rect((15, 12, 19, 28), WHT)

def f_amphora(p):
    p.arc((6, 6, 18, 20), 90, 270, DORG, 3); p.arc((30, 6, 42, 20), 270, 450, DORG, 3)
    p.rect((19, 1, 29, 4), DORG); p.poly([(20, 4), (28, 4), (30, 10), (18, 10)], DORG)
    p.ell((10, 8, 38, 30), DORG); p.poly([(18, 28), (30, 28), (26, 34), (22, 34)], DORG); p.rect((19, 33, 29, 35), DORG)
    p.rect((11, 16, 37, 18), BLACK); p.line([(14, 22), (18, 26), (22, 22), (26, 26), (30, 22), (34, 26)], BLACK)


# ---- travel and places --------------------------------------------------------------------------------------------

NIGHT, SKY, SAND, STONE, ROAD, DUSK, MOON, DBLU = ('#26305e', '#86c8f0', '#f2d38a', '#c9c2b2', '#454a57', '#f2945a',
                                                  '#f7e48a', '#1f4a8a')


def ring(p, box, c, w=2): p.d.ellipse(box, outline=rgb(c), width=w)

def scene(p, sky, box=(3, 0, 44, 35)): p.rrect(box, sky, 4)

def peak(p, x0, x1, top_x, top_y, c, base=35, snow=None, snow_h=6):
    p.poly([(x0, base), (top_x, top_y), (x1, base)], c)
    if snow:
        k = snow_h / (base - top_y)
        lx, rx = top_x - (top_x - x0) * k, top_x + (x1 - top_x) * k
        p.poly([(top_x, top_y), (rx, top_y + snow_h), (top_x + 2, top_y + snow_h - 2), (top_x - 1, top_y + snow_h),
                (lx + 2, top_y + snow_h - 2), (lx, top_y + snow_h)], snow)

def pine(p, x, y, h, c=DGRN):
    p.rect((x - 1, y + h - 3, x + 1, y + h), BRN); p.poly([(x, y), (x - h // 3, y + h - 3), (x + h // 3, y + h - 3)], c)

def palm(p, x, y, h):
    p.line([(x, y + h), (x + 2, y + h // 2), (x, y)], BRN, 3)
    for (dx, dy) in ((-10, 4), (10, 4), (-8, -4), (8, -5), (0, -7)): leaf(p, x, y, x + dx, y + dy, 2, GRN)

def windows(p, x0, y0, x1, y1, cols, rows, c, w=2, h=2):
    for i in range(cols):
        for j in range(rows):
            x = x0 + (x1 - x0 - w) * i // max(cols - 1, 1); y = y0 + (y1 - y0 - h) * j // max(rows - 1, 1)
            p.rect((x, y, x + w - 1, y + h - 1), c)

def house_shape(p, x0, y0, x1, y1, wall, roof, door=BRN, win=SEA):
    p.rect((x0, y0, x1, y1), wall); p.poly([(x0 - 3, y0 + 1), ((x0 + x1) / 2, y0 - (x1 - x0) // 2), (x1 + 3, y0 + 1)], roof)
    m = (x0 + x1) // 2; p.rect((m - 2, y1 - 7, m + 2, y1), door)
    if x1 - x0 > 12: p.rect((x0 + 2, y0 + 3, x0 + 5, y0 + 6), win); p.rect((x1 - 5, y0 + 3, x1 - 2, y0 + 6), win)

def block(p, x0, y0, x1, y1, wall, win, cols, rows):
    p.rect((x0, y0, x1, y1), wall); windows(p, x0 + 2, y0 + 2, x1 - 2, y1 - 3, cols, rows, win)

def sign_building(p, wall, sign, glyph_text=None, glyph_c=WHT, roof=None, win=SEA, font='bold'):
    p.rect((6, 10, 42, 35), wall); p.rect((4, 8, 44, 11), roof or GREY)
    windows(p, 9, 21, 39, 25, 5, 1, win, 3, 3); p.rect((21, 28, 27, 35), BRN)
    p.rect((16, 12, 32, 19), sign)
    if glyph_text: glyph(p, glyph_text, glyph_c, (17, 13, 31, 18), font)


# the earth and the land

def globe_of(blobs):
    def f(p):
        oval(p, 24, 18, 16, 16, BLU)
        for (x, y, rx, ry) in blobs: oval(p, x, y, rx, ry, GRN)
        p.arc((8, 2, 40, 34), 0, 360, DBLU, 1)
    return f

t_globe_showing_europe_africa = globe_of([(21, 8, 6, 3), (16, 10, 3, 2), (24, 16, 8, 4), (26, 23, 5, 7), (34, 26, 1, 2)])
t_globe_showing_americas = globe_of([(19, 9, 8, 5), (26, 7, 3, 2), (23, 15, 2, 3), (27, 23, 5, 7), (25, 30, 2, 2)])
t_globe_showing_asia_australia = globe_of([(22, 9, 11, 5), (17, 15, 4, 3), (28, 15, 3, 3), (31, 26, 6, 4), (22, 21, 2, 1)])

def t_globe_with_meridians(p):
    oval(p, 24, 18, 16, 16, BLU)
    ring(p, (17, 2, 31, 34), WHT, 1); p.line([(24, 2), (24, 34)], WHT); p.line([(8, 18), (40, 18)], WHT)
    p.line([(11, 10), (37, 10)], WHT); p.line([(11, 26), (37, 26)], WHT); ring(p, (8, 2, 40, 34), DBLU, 1)

def t_world_map(p):
    p.poly([(2, 6), (16, 3), (32, 7), (46, 3), (46, 31), (32, 35), (16, 31), (2, 35)], SEA)
    for (x, y, rx, ry) in ((10, 12, 5, 4), (13, 25, 3, 5), (24, 12, 3, 3), (26, 23, 4, 6), (36, 14, 7, 4), (40, 27, 3, 2)): oval(p, x, y, rx, ry, GRN)
    p.line([(16, 3), (16, 31)], BLU); p.line([(32, 7), (32, 35)], BLU)

def t_map_of_japan(p):
    p.rrect((3, 1, 44, 35), SEA, 3)
    p.line([(36, 4), (34, 9)], RED, 4); oval(p, 36, 6, 4, 3, RED)
    p.line([(33, 12), (30, 18), (24, 23), (16, 26), (10, 27)], RED, 4); oval(p, 13, 31, 3, 2, RED); oval(p, 19, 30, 2, 2, RED)

def t_compass(p):
    oval(p, 24, 18, 17, 17, GOLD); oval(p, 24, 18, 14, 14, WHT)
    for a in range(0, 360, 90): r = math.radians(a); p.line([(24 + 11 * math.cos(r), 18 + 11 * math.sin(r)), (24 + 13 * math.cos(r), 18 + 13 * math.sin(r))], BLACK)
    p.poly([(24, 5), (21, 18), (27, 18)], RED); p.poly([(24, 31), (21, 18), (27, 18)], GREY); oval(p, 24, 18, 2, 2, BLACK)

def t_snow_capped_mountain(p):
    peak(p, 2, 32, 17, 4, GREY, snow=WHT, snow_h=9); peak(p, 18, 46, 33, 10, DGREY, snow=WHT, snow_h=7)

def t_mountain(p):
    peak(p, 2, 30, 16, 6, BRN); peak(p, 16, 46, 32, 2, FUR)
    p.poly([(2, 35), (2, 28), (14, 24), (28, 27), (46, 23), (46, 35)], GRN)

def t_landslide(p):
    p.poly([(2, 4), (14, 4), (46, 30), (46, 35), (2, 35)], BRN); p.poly([(2, 4), (14, 4), (24, 13), (2, 13)], GRN)
    for (x, y, r) in ((26, 18, 3), (32, 24, 4), (38, 22, 2), (22, 22, 2), (40, 30, 3)): oval(p, x, y, r, r, GREY)
    p.poly([(14, 4), (30, 18), (20, 18)], FUR)

def t_volcano(p):
    for (x, y, r) in ((24, 7, 4), (29, 4, 4), (34, 3, 3)): oval(p, x, y, r, r, GREY)
    p.poly([(2, 35), (18, 12), (30, 12), (46, 35)], BRN); p.poly([(18, 12), (30, 12), (28, 16), (25, 14), (22, 20), (20, 15)], RED)
    p.line([(24, 13), (22, 26)], ORG, 2)

def t_mount_fuji(p):
    scene(p, SKY); oval(p, 35, 8, 4, 4, RED)
    p.poly([(3, 35), (18, 10), (30, 10), (44, 35)], BLU)
    p.poly([(18, 10), (30, 10), (34, 17), (29, 15), (26, 19), (23, 15), (19, 19), (14, 17)], WHT)

def t_camping(p):
    scene(p, NIGHT); oval(p, 36, 7, 3, 3, MOON); dot2(p, 10, 5, WHT); dot2(p, 22, 3, WHT)
    p.rect((3, 28, 44, 35), DGRN); pine(p, 37, 12, 18, GRN)
    p.poly([(8, 30), (18, 12), (28, 30)], ORG); p.poly([(16, 30), (18, 20), (20, 30)], DORG)

def t_beach_with_umbrella(p):
    p.poly([(2, 26), (46, 22), (46, 35), (2, 35)], SAND); p.poly([(2, 18), (46, 14), (46, 22), (2, 26)], SEA)
    p.line([(26, 33), (20, 8)], GREY, 2)
    p.chord((6, 2, 34, 26), 180, 360, RED); p.chord((14, 2, 26, 26), 180, 360, WHT)
    p.rect((30, 28, 40, 30), BLU)

def t_desert(p):
    oval(p, 37, 7, 5, 5, YEL)
    p.chord((-10, 18, 30, 50), 180, 360, SAND); p.chord((16, 22, 58, 50), 180, 360, FUR)
    p.rrect((13, 8, 17, 28), GRN, 2); p.rrect((8, 13, 11, 20), GRN, 1); p.rect((9, 19, 13, 21), GRN); p.rrect((19, 10, 22, 17), GRN, 1); p.rect((17, 16, 21, 18), GRN)

def t_desert_island(p):
    p.ell((2, 20, 46, 35), SEA); p.ell((8, 22, 40, 32), SAND); palm(p, 24, 6, 20)

def t_national_park(p):
    scene(p, SKY); peak(p, 3, 30, 15, 6, GREY, snow=WHT); peak(p, 18, 44, 32, 10, DGREY, snow=WHT)
    p.rect((3, 24, 44, 35), GRN); p.poly([(20, 35), (24, 24), (26, 24), (30, 35)], TEAR)
    pine(p, 9, 18, 14); pine(p, 38, 18, 14)

def t_stadium(p):
    p.ell((2, 6, 46, 34), GREY); p.ell((6, 10, 42, 30), DGREY); p.ell((10, 13, 38, 27), GRN)
    p.line([(24, 13), (24, 27)], WHT); ring(p, (20, 16, 28, 24), WHT, 1)
    for x in range(6, 43, 6): p.rect((x, 3, x + 1, 6), RED)

def t_classical_building(p):
    p.poly([(4, 12), (24, 2), (44, 12)], STONE); p.rect((4, 12, 44, 14), STONE); p.rect((2, 31, 46, 35), STONE)
    for x in range(7, 42, 7): p.rect((x, 15, x + 3, 30), WHT)

def t_building_construction(p):
    for x in (6, 16, 26): p.rect((x, 12, x + 1, 35), BRN)
    for y in (12, 20, 28): p.rect((6, y, 27, y + 1), BRN)
    p.line([(6, 20), (16, 12)], BRN); p.line([(16, 28), (26, 20)], BRN)
    p.rect((36, 4, 38, 35), YEL); p.rect((14, 3, 46, 5), YEL); p.line([(20, 5), (20, 12)], BLACK); p.rect((18, 12, 22, 14), GREY)
    p.rect((40, 6, 44, 10), DGREY)

def t_brick(p):
    p.rect((4, 4, 44, 32), CREAM)
    for j, y in enumerate(range(5, 30, 5)):
        for x in range(4 - (j % 2) * 5, 44, 10): p.rect((max(x + 1, 5), y, min(x + 9, 43), y + 3), RED)

def t_rock(p):
    p.poly([(4, 32), (8, 18), (18, 8), (30, 6), (40, 14), (44, 32)], GREY); p.poly([(30, 6), (40, 14), (44, 32), (30, 32), (28, 18)], DGREY)
    p.line([(18, 8), (22, 20), (16, 32)], DGREY)

def t_wood(p):
    for (x, y) in ((14, 26), (34, 26), (24, 12)):
        oval(p, x, y, 9, 9, BRN); oval(p, x, y, 7, 7, TAN); ring(p, (x - 4, y - 4, x + 4, y + 4), FUR, 1); dot2(p, x, y, FUR)

def t_hut(p):
    p.rect((10, 20, 38, 34), FUR); p.rect((21, 25, 27, 34), DBRN)
    p.poly([(4, 22), (24, 2), (44, 22)], TAN)
    for x in range(8, 42, 5): p.line([(x, 21), (24, 4)], GOLD)

def t_houses(p):
    house_shape(p, 24, 16, 44, 34, CREAM, RED); house_shape(p, 4, 12, 22, 34, WHT, BLU)

def t_derelict_house(p):
    house_shape(p, 8, 14, 40, 34, STONE, DGREY, DBRN, BLACK)
    p.line([(10, 22), (18, 26)], BRN, 2); p.line([(30, 22), (38, 18)], BRN, 2); p.poly([(22, 4), (26, 4), (24, 9)], BG)
    p.line([(36, 34), (34, 26), (38, 22)], DGRN)

def t_house(p): house_shape(p, 8, 14, 40, 34, CREAM, RED)

def t_house_with_garden(p):
    p.rect((2, 30, 46, 35), GRN); house_shape(p, 6, 14, 30, 31, CREAM, RED)
    p.rect((38, 22, 40, 31), BRN); oval(p, 39, 17, 6, 7, DGRN); oval(p, 37, 15, 2, 2, LGRN)
    for x in (4, 12, 30, 44): oval(p, x, 31, 2, 2, PINKA)

def t_office_building(p):
    p.rect((12, 2, 36, 35), SEA)
    for y in range(5, 33, 4): p.rect((14, y, 34, y + 1), DBLU)
    p.rect((20, 30, 28, 35), DBLU)

def t_japanese_post_office(p):
    sign_building(p, CREAM, RED, roof=RED)
    p.rect((19, 13, 29, 13), WHT); p.rect((19, 15, 29, 15), WHT); p.rect((23, 15, 25, 18), WHT)

def t_post_office(p):
    sign_building(p, CREAM, WHT, roof=TBLUE)
    p.line([(17, 13), (24, 17), (31, 13)], TBLUE); p.rect((16, 12, 32, 12), TBLUE)

def t_hospital(p):
    p.rect((6, 8, 42, 35), WHT); p.rect((4, 6, 44, 9), GREY); windows(p, 9, 22, 39, 30, 5, 2, SEA, 3, 3)
    p.rect((20, 30, 28, 35), SEA); p.rect((21, 10, 27, 20), RED); p.rect((19, 12, 29, 18), RED)
    p.rect((22, 11, 26, 19), WHT); p.rect((20, 13, 28, 17), WHT); p.rect((23, 12, 25, 18), RED); p.rect((21, 14, 27, 16), RED)

def t_bank(p):
    p.poly([(4, 10), (24, 1), (44, 10)], GREY); p.rect((4, 10, 44, 12), GREY); p.rect((2, 32, 46, 35), GREY)
    for x in range(7, 42, 7): p.rect((x, 13, x + 3, 31), WHT)
    oval(p, 24, 6, 3, 3, GOLD); glyph(p, '$', BLACK, (22, 4, 26, 8))

def t_hotel(p):
    p.rect((10, 2, 38, 35), PUR); windows(p, 13, 12, 33, 30, 4, 4, YEL, 3, 2); p.rect((20, 30, 28, 35), DBLU)
    p.rect((14, 3, 34, 10), WHT); glyph(p, 'H', PUR, (16, 4, 32, 9))

def t_love_hotel(p):
    p.rect((10, 4, 38, 35), PINKA); windows(p, 13, 18, 33, 29, 4, 3, WHT, 3, 2); p.rect((20, 30, 28, 35), PINKD)
    heart(p, 24, 9, 5, RED)

def t_convenience_store(p):
    p.rect((4, 13, 44, 35), WHT); p.rect((4, 2, 44, 11), GRN); p.rect((4, 11, 44, 13), ORG)
    glyph(p, '24', WHT, (16, 3, 32, 10)); p.rect((8, 17, 30, 28), SEA); p.rect((33, 17, 40, 35), SEA); p.rect((4, 29, 30, 35), GREY)

def t_school(p):
    p.rect((4, 14, 44, 35), CREAM); p.poly([(18, 14), (24, 2), (30, 14)], RED); p.rect((18, 10, 30, 22), CREAM)
    oval(p, 24, 16, 4, 4, WHT); p.line([(24, 13), (24, 16), (26, 16)], BLACK)
    windows(p, 7, 18, 15, 26, 2, 2, SEA, 3, 3); windows(p, 33, 18, 41, 26, 2, 2, SEA, 3, 3); p.rect((21, 28, 27, 35), BRN)
    p.rect((4, 13, 18, 14), RED); p.rect((30, 13, 44, 14), RED)

def t_department_store(p):
    p.rect((4, 8, 44, 35), CREAM); p.rect((2, 5, 46, 9), RED)
    for y in (13, 21): windows(p, 7, y, 41, y + 4, 6, 1, SEA, 4, 4)
    p.rect((18, 28, 30, 35), SEA)
    for x in range(4, 44, 6): p.chord((x, 26, x + 6, 30), 0, 180, RED)

def t_factory(p):
    for (x, y, r) in ((14, 3, 3), (19, 2, 2), (34, 6, 3)): oval(p, x, y, r, r, GREY)
    p.rect((10, 6, 14, 22), RED); p.rect((30, 10, 34, 22), RED)
    p.poly([(4, 35), (4, 20), (14, 14), (14, 20), (24, 14), (24, 20), (34, 14), (34, 20), (44, 14), (44, 35)], DGREY)
    windows(p, 8, 25, 40, 28, 5, 1, YEL, 3, 3)

def t_japanese_castle(p):
    p.poly([(4, 35), (8, 26), (40, 26), (44, 35)], GREY)
    for (y, w, h) in ((20, 16, 6), (13, 12, 6), (6, 8, 6)):
        p.rect((24 - w + 3, y, 24 + w - 3, y + h), WHT); p.poly([(24 - w - 2, y + 2), (24 - w + 4, y - 3), (24 + w - 4, y - 3), (24 + w + 2, y + 2)], DGREY)
    oval(p, 24, 2, 2, 2, GOLD); windows(p, 15, 22, 33, 24, 4, 1, BLACK)

def t_castle(p):
    p.rect((10, 14, 38, 35), STONE)
    for x0 in (4, 34): p.rect((x0, 8, x0 + 10, 35), GREY)
    for x in (4, 8, 12, 34, 38, 42): p.rect((x, 5, x + 2, 8), GREY)
    for x in (14, 20, 26, 32): p.rect((x, 11, x + 2, 14), STONE)
    p.chord((19, 22, 29, 34), 180, 360, DBRN); p.rect((19, 28, 29, 35), DBRN)
    p.line([(9, 8), (9, 0)], BLACK); p.poly([(9, 0), (15, 2), (9, 4)], RED)
    p.rect((7, 14, 10, 18), BLACK); p.rect((37, 14, 40, 18), BLACK)

def t_wedding(p):
    p.rect((12, 14, 36, 35), WHT); p.poly([(8, 15), (24, 4), (40, 15)], PINKA); p.rect((22, 0, 26, 6), PINKA)
    heart(p, 24, 20, 4, RED); p.chord((19, 26, 29, 36), 180, 360, PINKD); p.rect((19, 31, 29, 35), PINKD)
    oval(p, 24, 3, 1, 1, GOLD)

def t_tokyo_tower(p):
    p.line([(24, 0), (24, 6)], RED, 2)
    p.poly([(21, 6), (27, 6), (31, 18), (17, 18)], RED); p.rect((16, 12, 32, 14), WHT)
    p.poly([(17, 18), (31, 18), (40, 35), (8, 35)], RED); p.poly([(20, 21), (28, 21), (33, 35), (15, 35)], BG)
    p.rect((12, 23, 36, 26), WHT)
    for (a, b) in (((20, 21), (30, 30)), ((28, 21), (18, 30))): p.line([a, b], RED)

def t_statue_of_liberty(p):
    p.rect((16, 30, 32, 35), STONE); p.poly([(18, 30), (20, 14), (28, 14), (30, 30)], TEAL)
    oval(p, 24, 11, 4, 4, TEAL); p.line([(28, 14), (31, 4)], TEAL, 3); oval(p, 31, 2, 2, 2, YEL)
    for a in (-60, -90, -120, -30, -150): r = math.radians(a); p.line([(24 + 3 * math.cos(r), 9 + 3 * math.sin(r)), (24 + 6 * math.cos(r), 9 + 6 * math.sin(r))], TEAL)
    p.rect((17, 18, 21, 22), CREAM); p.line([(22, 16), (24, 28)], DGRN)

def t_church(p):
    p.rect((14, 14, 34, 35), WHT); p.poly([(10, 16), (24, 6), (38, 16)], RED); p.rect((20, 6, 28, 14), WHT); p.poly([(19, 7), (24, 1), (29, 7)], RED)
    p.chord((20, 24, 28, 34), 180, 360, BRN); p.rect((20, 29, 28, 35), BRN); oval(p, 24, 19, 2, 2, SEA)
    p.rect((23, -3, 24, 1), GOLD)

def t_mosque(p):
    for x in (6, 40): p.rect((x - 2, 6, x + 2, 35), WHT); p.poly([(x - 2, 6), (x, 1), (x + 2, 6)], GRN)
    p.rect((11, 20, 37, 35), WHT); p.chord((12, 6, 36, 34), 180, 360, GRN)
    p.line([(24, 6), (24, 3)], GOLD); p.chord((21, 0, 25, 4), 90, 270, GOLD)
    p.chord((20, 26, 28, 36), 180, 360, DGRN); p.rect((20, 31, 28, 35), DGRN)

def t_hindu_temple(p):
    for k, (w, y) in enumerate(((18, 28), (15, 22), (12, 16), (9, 10), (6, 5))): p.rect((24 - w, y, 24 + w, y + 6 if k else 35), ORG if k % 2 else DORG)
    p.rect((22, 1, 26, 5), GOLD); p.chord((20, 26, 28, 36), 180, 360, BRN); p.rect((20, 31, 28, 35), BRN)
    p.line([(24, 1), (24, -2)], RED)

def t_synagogue(p):
    p.rect((8, 14, 40, 35), STONE); p.chord((8, 2, 40, 26), 180, 360, BLU)
    p.poly([(24, 3), (29, 12), (19, 12)], GOLD); p.poly([(24, 15), (19, 6), (29, 6)], GOLD); oval(p, 24, 9, 2, 2, BLU)
    p.chord((19, 22, 29, 34), 180, 360, BRN); p.rect((19, 28, 29, 35), BRN); windows(p, 11, 20, 37, 24, 2, 1, SEA, 4, 5)

def t_shinto_shrine(p):
    p.poly([(2, 6), (46, 6), (42, 2), (6, 2)], RED); p.rect((4, 6, 44, 8), BLACK); p.rect((8, 12, 40, 14), RED)
    for x in (12, 34): p.rect((x, 8, x + 3, 35), RED)
    p.rect((22, 9, 25, 12), RED)

def t_kaaba(p):
    p.poly([(4, 12), (24, 6), (44, 12), (44, 32), (24, 35), (4, 32)], BLACK); p.line([(24, 9), (24, 35)], DGREY)
    p.poly([(4, 15), (24, 10), (44, 15), (44, 18), (24, 14), (4, 18)], GOLD); p.rect((30, 22, 34, 30), GOLD)

def t_fountain(p):
    p.line([(24, 4), (16, 2), (10, 8)], SEA, 2); p.line([(24, 4), (32, 2), (38, 8)], SEA, 2); p.line([(24, 18), (24, 2)], SEA, 2)
    p.ell((14, 14, 34, 20), STONE); p.ell((16, 15, 32, 18), SEA); p.rect((22, 19, 26, 28), STONE)
    p.ell((4, 26, 44, 34), STONE); p.ell((7, 27, 41, 32), SEA)
    p.line([(10, 8), (8, 26)], SEA); p.line([(38, 8), (40, 26)], SEA)

def t_tent(p):
    p.poly([(2, 33), (20, 4), (28, 4), (46, 33)], ORG); p.poly([(20, 4), (28, 4), (46, 33), (24, 33)], DORG)
    p.poly([(14, 33), (21, 14), (24, 33)], BRN); p.rect((0, 33, 47, 34), BRN)


# views

def t_foggy(p):
    scene(p, STONE); p.rect((3, 24, 44, 35), GREY)
    for x in (12, 34): p.rect((x, 6, x + 2, 26), RED)
    p.line([(3, 18), (12, 8), (24, 20), (34, 8), (44, 18)], RED); p.rect((3, 20, 44, 22), RED)
    for y in (10, 16, 28, 32): p.line([(6, y), (16, y), (20, y - 1), (40, y - 1)], WHT, 2)

def t_night_with_stars(p):
    scene(p, NIGHT)
    for (x, y, r) in ((10, 6, 2), (20, 10, 3), (34, 5, 2), (38, 14, 3), (14, 16, 1), (28, 3, 1)): star(p, x, y, r + 1, YEL)
    p.chord((-6, 24, 30, 50), 180, 360, DBLU); p.chord((20, 22, 56, 50), 180, 360, BLACK)

def city(p, c, win, base=35):
    for (x0, y0, x1) in ((4, 16, 11), (12, 10, 19), (20, 20, 25), (26, 6, 33), (34, 14, 43)):
        p.rect((x0, y0, x1, base), c); windows(p, x0 + 2, y0 + 3, x1 - 2, base - 3, 2, (base - y0) // 6, win)

def t_cityscape(p): scene(p, SKY); city(p, DGREY, WHT)

def t_sunrise_over_mountains(p):
    scene(p, DUSK); oval(p, 24, 16, 8, 8, YEL)
    peak(p, 3, 30, 14, 10, PUR); peak(p, 18, 44, 34, 12, PLUM); p.rect((3, 30, 44, 35), DGRN)

def t_sunrise(p):
    scene(p, DUSK); p.chord((14, 10, 34, 30), 180, 360, YEL)
    for a in (-160, -130, -90, -50, -20): r = math.radians(a); p.line([(24 + 13 * math.cos(r), 20 + 13 * math.sin(r)), (24 + 18 * math.cos(r), 20 + 18 * math.sin(r))], YEL, 2)
    p.rect((3, 20, 44, 35), BLU)
    for (x, y) in ((10, 24), (30, 27), (18, 31)): p.line([(x, y), (x + 8, y)], SEA, 2)

def t_cityscape_at_dusk(p): scene(p, DUSK); oval(p, 30, 10, 5, 5, YEL); city(p, PUR, YEL)

def t_sunset(p):
    scene(p, ORG); p.rect((3, 18, 44, 35), RED); oval(p, 24, 18, 8, 8, YEL)
    city(p, BLACK, ORG)

def t_bridge_at_night(p):
    scene(p, NIGHT); p.rect((3, 26, 44, 35), DBLU)
    p.arc((6, 6, 42, 46), 180, 360, YEL, 2); p.rect((3, 22, 44, 24), YEL)
    for x in (12, 18, 24, 30, 36): p.line([(x, 22), (x, 11 if 18 <= x <= 30 else 15)], YEL)
    for x in (8, 18, 28, 38): p.line([(x, 28), (x + 3, 28)], YEL)
    star(p, 38, 5, 2, WHT)

def t_hot_springs(p):
    p.ell((6, 18, 42, 34), RED); p.ell((12, 21, 36, 30), BG)
    for x in (16, 24, 32): p.line([(x, 22), (x - 3, 16), (x, 10), (x - 3, 4)], RED, 3)

def t_carousel_horse(p):
    p.line([(24, 0), (24, 35)], GOLD, 2)
    p.ell((10, 14, 36, 24), WHT); p.poly([(32, 16), (40, 6), (44, 9), (38, 18)], WHT); oval(p, 42, 8, 3, 3, WHT)
    p.line([(14, 22), (8, 30)], WHT, 3); p.line([(20, 23), (22, 32)], WHT, 3); p.line([(30, 23), (36, 30)], WHT, 3)
    p.rect((20, 12, 28, 16), RED); p.line([(10, 16), (4, 22)], PINKD, 3); p.line([(38, 5), (34, 10)], PINKD, 2); dot2(p, 42, 7, BLACK)

def t_playground_slide(p):
    p.line([(30, 4), (30, 35)], RED, 2); p.line([(40, 4), (40, 35)], RED, 2)
    for y in range(8, 34, 5): p.line([(30, y), (40, y)], RED)
    p.rect((26, 4, 42, 6), BLU); p.poly([(28, 6), (30, 10), (4, 33), (0, 33)], YEL); p.line([(1, 30), (28, 6)], ORG)

def t_ferris_wheel(p):
    ring(p, (8, 1, 40, 33), GREY); p.line([(24, 17), (14, 35)], DGREY, 2); p.line([(24, 17), (34, 35)], DGREY, 2)
    for k in range(8):
        a = math.radians(k * 45); x, y = 24 + 16 * math.cos(a), 17 + 16 * math.sin(a)
        p.line([(24, 17), (x, y)], GREY); p.rrect((x - 3, y, x + 3, y + 4), (RED, YEL, BLU, GRN)[k % 4], 1)
    oval(p, 24, 17, 2, 2, DGREY)

def t_roller_coaster(p):
    ring(p, (16, 4, 38, 28), RED, 3); p.line([(0, 30), (16, 26), (27, 28)], RED, 3); p.line([(27, 28), (36, 24), (47, 30)], RED, 3)
    for x in (8, 27, 42): p.line([(x, 30), (x, 35)], GREY, 2)
    p.line([(27, 28), (27, 35)], GREY, 2)
    p.poly([(4, 22), (14, 20), (15, 26), (5, 28)], BLU); oval(p, 9, 21, 2, 2, YEL); oval(p, 13, 20, 2, 2, YEL)

def t_barber_pole(p):
    p.rrect((18, 0, 30, 5), GREY, 2); p.rrect((18, 31, 30, 35), GREY, 2); p.rect((19, 5, 29, 31), WHT)
    for k, y in enumerate(range(0, 34, 4)): p.poly([(19, y + 5), (29, y + 1), (29, y + 3), (19, y + 7)], RED if k % 2 else BLU)
    p.rect((16, 5, 18, 31), BG); p.rect((30, 5, 32, 31), BG)

def t_circus_tent(p):
    p.line([(24, 1), (24, 6)], BLACK); p.poly([(24, 1), (30, 3), (24, 5)], RED)
    p.poly([(4, 18), (24, 5), (44, 18)], RED)
    for x in (10, 18, 26, 34): p.poly([(x, 18), (24, 5), (x + 4, 18)], WHT)
    p.rect((6, 18, 42, 34), RED)
    for x in range(6, 42, 8): p.rect((x, 18, x + 3, 34), WHT)
    p.poly([(18, 34), (24, 22), (30, 34)], NIGHT)

# trains, cars and the road

def tyre(p, x, y, r=4, hub=GREY):
    oval(p, x, y, r, r, BLACK); oval(p, x, y, r // 2, r // 2, hub)

def car_side(p, body, win=SEA, x0=4, x1=44, y=26, roof=(14, 32), top=12, tall=False):
    p.rrect((x0, y - 9, x1, y), body, 3)
    a, b = roof; t = top - (4 if tall else 0)
    p.poly([(a - 5, y - 8), (a, t), (b, t), (b + 6, y - 8)], body)
    p.poly([(a - 2, y - 9), (a + 1, t + 2), ((a + b) // 2 - 1, t + 2), ((a + b) // 2 - 1, y - 9)], win)
    p.poly([((a + b) // 2 + 1, y - 9), ((a + b) // 2 + 1, t + 2), (b - 1, t + 2), (b + 3, y - 9)], win)
    tyre(p, x0 + 8, y); tyre(p, x1 - 8, y); p.rect((x1 - 2, y - 7, x1, y - 5), YEL)

def car_front(p, body, win=SEA, light=YEL):
    p.poly([(12, 16), (16, 5), (32, 5), (36, 16)], body); p.poly([(15, 15), (18, 8), (30, 8), (33, 15)], win)
    p.rrect((6, 14, 42, 28), body, 4); p.rect((4, 16, 8, 18), body); p.rect((40, 16, 44, 18), body)
    oval(p, 12, 20, 3, 2, light); oval(p, 36, 20, 3, 2, light); p.rect((18, 21, 30, 24), DGREY)
    p.rect((8, 28, 14, 33), BLACK); p.rect((34, 28, 40, 33), BLACK)

def bus_side(p, body, stripe=WHT, x1=45):
    p.rrect((2, 6, x1, 28), body, 4); windows(p, 5, 9, x1 - 8, 15, 5, 1, SEA, 5, 6)
    p.rect((x1 - 6, 9, x1 - 2, 22), SEA); p.rect((2, 19, x1, 21), stripe); tyre(p, 10, 28); tyre(p, x1 - 10, 28)

def bus_front(p, body):
    p.rrect((8, 2, 40, 31), body, 5); p.rect((11, 6, 37, 18), SEA); p.rect((14, 3, 34, 5), BLACK)
    oval(p, 13, 24, 2, 2, YEL); oval(p, 35, 24, 2, 2, YEL); p.rect((19, 23, 29, 26), BLACK)
    p.rect((10, 31, 15, 35), BLACK); p.rect((33, 31, 38, 35), BLACK); p.rect((5, 8, 8, 12), body)

def train_front(p, body, win=SEA, top=None):
    p.rrect((10, 4, 38, 30), body, 6); p.rect((13, 8, 35, 17), win)
    oval(p, 15, 23, 2, 2, YEL); oval(p, 33, 23, 2, 2, YEL); p.rect((12, 30, 36, 32), DGREY)
    p.line([(10, 35), (16, 32)], GREY, 2); p.line([(38, 35), (32, 32)], GREY, 2)
    if top: top(p)

def pantograph(p, y=4): p.line([(18, y), (24, y - 4), (30, y)], BLACK); p.line([(16, 0), (32, 0)], BLACK)

def carriage(p, body, x0=2, x1=45, y0=8, y1=26, stripe=None):
    p.rrect((x0, y0, x1, y1), body, 3); windows(p, x0 + 3, y0 + 3, x1 - 3, y0 + 8, 5, 1, SEA, 4, 5)
    if stripe: p.rect((x0, y1 - 6, x1, y1 - 4), stripe)
    for x in (x0 + 6, x0 + 12, x1 - 12, x1 - 6): tyre(p, x, y1 + 2, 3)
    p.rect((0, y1 + 5, 47, y1 + 6), DGREY)

def t_locomotive(p):
    for (x, y, r) in ((14, 4, 3), (8, 2, 2)): oval(p, x, y, r, r, GREY)
    p.rect((4, 14, 32, 26), BLACK); p.rect((12, 7, 16, 14), BLACK); p.rect((30, 6, 44, 26), RED); p.rect((28, 4, 46, 7), BLACK)
    p.rect((34, 10, 40, 15), YEL); p.poly([(2, 30), (6, 26), (6, 30)], GREY)
    for x in (10, 20): tyre(p, x, 28, 4, RED)
    tyre(p, 38, 29, 3, RED); p.line([(10, 28), (20, 28)], GREY, 2)

def t_railway_car(p): carriage(p, GRN, stripe=YEL)

def t_high_speed_train(p):
    p.poly([(2, 10), (30, 10), (46, 22), (46, 26), (2, 26)], WHT); p.poly([(30, 10), (38, 16), (32, 16)], SEA)
    windows(p, 5, 13, 26, 16, 5, 1, SEA, 3, 3); p.rect((2, 20, 46, 22), BLU)
    for x in (8, 16, 30): tyre(p, x, 28, 3)
    p.rect((0, 31, 47, 32), DGREY)

def t_bullet_train(p):
    p.ell((2, 6, 46, 46), WHT); p.rect((2, 26, 46, 30), WHT); p.ell((10, 10, 38, 22), NIGHT)
    p.rect((2, 22, 46, 25), BLU); oval(p, 9, 28, 2, 1, YEL); oval(p, 39, 28, 2, 1, YEL); p.rect((0, 31, 47, 35), DGREY)

def t_train(p): train_front(p, GREY, top=lambda p: p.rect((22, 4, 26, 6), RED))

def t_metro(p):
    train_front(p, BLU)
    oval(p, 24, 3, 3, 3, WHT); glyph(p, 'M', BLU, (22, 1, 26, 5))

def t_light_rail(p): train_front(p, GRN, top=lambda p: pantograph(p, 4))

def t_station(p):
    p.poly([(2, 6), (24, 0), (46, 6)], RED); p.rect((4, 6, 44, 8), RED); p.rect((6, 8, 8, 30), GREY); p.rect((40, 8, 42, 30), GREY)
    p.rrect((14, 11, 34, 31), GRN, 4); p.rect((17, 14, 31, 21), SEA); oval(p, 18, 26, 1, 1, YEL); oval(p, 30, 26, 1, 1, YEL)
    p.rect((2, 31, 46, 35), STONE)

def t_tram(p): train_front(p, YEL, top=lambda p: pantograph(p, 4))

def t_monorail(p):
    p.rect((0, 26, 47, 30), GREY); p.rect((22, 30, 26, 35), GREY)
    p.rrect((2, 10, 46, 26), RED, 6); windows(p, 6, 14, 40, 18, 6, 1, SEA, 4, 4); p.rect((2, 21, 46, 22), WHT)

def t_mountain_railway(p):
    p.line([(0, 34), (47, 12)], DGREY, 2); p.line([(0, 36), (47, 14)], GREY, 1)
    p.poly([(6, 28), (40, 12), (42, 4), (8, 20)], RED); p.poly([(12, 21), (36, 10), (37, 7), (13, 18)], SEA)
    p.line([(20, 15), (22, 8)], BLACK); tyre(p, 14, 29, 3); tyre(p, 34, 20, 3)

def t_tram_car(p):
    carriage(p, YEL, 4, 43, 8, 26, RED); p.line([(18, 8), (24, 2), (30, 8)], BLACK); p.line([(14, 2), (34, 2)], BLACK)

def t_bus(p): bus_side(p, ORG)
def t_oncoming_bus(p): bus_front(p, ORG)

def t_trolleybus(p):
    bus_side(p, BLU, YEL); p.line([(16, 6), (28, 0)], BLACK); p.line([(20, 6), (32, 0)], BLACK)

def t_minibus(p):
    p.rrect((3, 8, 44, 27), TEAL, 5); p.poly([(36, 8), (44, 16), (44, 27), (36, 27)], TEAL)
    windows(p, 6, 11, 30, 16, 4, 1, SEA, 5, 6); p.poly([(34, 11), (38, 11), (42, 17), (34, 17)], SEA)
    p.rect((3, 20, 44, 21), WHT); tyre(p, 12, 27); tyre(p, 36, 27)

def t_ambulance(p):
    p.rect((2, 6, 30, 27), WHT); p.poly([(30, 12), (40, 12), (46, 20), (46, 27), (30, 27)], WHT); p.poly([(32, 14), (39, 14), (43, 20), (32, 20)], SEA)
    p.rect((2, 20, 46, 22), RED); p.rect((13, 9, 17, 19), RED); p.rect((10, 12, 20, 16), RED); p.rect((14, 3, 20, 6), RED)
    tyre(p, 10, 28); tyre(p, 37, 28)

def t_fire_engine(p):
    p.rect((2, 12, 34, 27), RED); p.poly([(34, 10), (42, 10), (46, 18), (46, 27), (34, 27)], RED); p.poly([(36, 12), (41, 12), (44, 18), (36, 18)], SEA)
    p.line([(2, 8), (34, 8)], GREY, 2); p.line([(2, 11), (34, 11)], GREY, 2)
    for x in range(4, 34, 5): p.line([(x, 8), (x, 11)], GREY)
    p.rect((4, 16, 30, 18), WHT); p.rect((38, 7, 41, 9), BLU); tyre(p, 10, 28); tyre(p, 38, 28)

def t_police_car(p):
    car_side(p, WHT); p.rect((4, 21, 44, 23), BLU); p.rect((20, 8, 22, 11), RED); p.rect((23, 8, 25, 11), BLU)

def t_oncoming_police_car(p):
    car_front(p, WHT); p.rect((6, 25, 42, 27), BLU); p.rect((18, 1, 23, 4), RED); p.rect((25, 1, 30, 4), BLU)

def t_taxi(p):
    car_side(p, YEL); p.rect((19, 7, 27, 11), BLACK); p.rect((4, 21, 44, 22), BLACK)
    for x in range(6, 44, 4): p.rect((x, 21, x + 1, 22), WHT)

def t_oncoming_taxi(p):
    car_front(p, YEL, light=WHT); p.rect((19, 1, 29, 4), BLACK)
    for x in range(8, 41, 4): p.rect((x, 26, x + 1, 27), BLACK)

def t_automobile(p): car_side(p, RED)
def t_oncoming_automobile(p): car_front(p, RED)

def t_sport_utility_vehicle(p):
    p.rrect((3, 10, 45, 26), BLU, 3); windows(p, 7, 13, 36, 18, 3, 1, SEA, 8, 6); p.rect((40, 13, 44, 18), SEA)
    p.rect((8, 7, 36, 9), DGREY); tyre(p, 12, 27, 5); tyre(p, 36, 27, 5)

def t_pickup_truck(p):
    p.rect((2, 16, 46, 26), ORG); p.poly([(24, 16), (28, 7), (40, 7), (44, 16)], ORG); p.poly([(30, 9), (38, 9), (41, 15), (28, 15)], SEA)
    p.rect((4, 14, 22, 16), DORG); tyre(p, 11, 27, 5); tyre(p, 37, 27, 5)

def t_delivery_truck(p):
    p.rect((2, 4, 30, 26), WHT); p.rect((4, 8, 28, 18), RED)
    p.poly([(31, 10), (40, 10), (46, 18), (46, 26), (31, 26)], RED); p.poly([(33, 12), (39, 12), (43, 18), (33, 18)], SEA)
    tyre(p, 10, 27); tyre(p, 38, 27)

def t_articulated_lorry(p):
    p.rect((1, 8, 32, 25), STONE); p.rect((1, 25, 32, 27), DGREY)
    p.poly([(34, 6), (41, 6), (46, 14), (46, 27), (34, 27)], BLU); p.poly([(36, 8), (40, 8), (43, 14), (36, 14)], SEA)
    for x in (6, 13, 26): tyre(p, x, 29, 3)
    tyre(p, 40, 29, 3)

def t_tractor(p):
    p.rect((14, 14, 40, 24), GRN); p.rect((14, 4, 26, 16), GRN); p.rect((16, 6, 24, 12), SEA); p.rect((34, 8, 36, 14), BLACK)
    tyre(p, 18, 26, 9, YEL); tyre(p, 38, 29, 5, YEL)

def t_racing_car(p):
    p.poly([(2, 24), (6, 16), (24, 16), (30, 12), (34, 16), (46, 20), (46, 26), (2, 26)], RED)
    p.rect((2, 10, 8, 13), RED); p.rect((4, 13, 6, 18), BLACK); oval(p, 30, 14, 3, 3, YEL)
    oval(p, 18, 20, 4, 4, WHT); glyph(p, '1', BLACK, (16, 17, 20, 23)); tyre(p, 10, 27, 5); tyre(p, 38, 27, 5)

def t_motorcycle(p):
    for x in (10, 38): ring(p, (x - 7, 18, x + 7, 32), BLACK, 3); oval(p, x, 25, 1, 1, GREY)
    p.poly([(14, 20), (22, 14), (34, 14), (38, 22), (30, 24), (18, 24)], RED); p.rect((18, 12, 28, 14), BLACK)
    p.line([(36, 14), (38, 24)], GREY, 2); p.line([(34, 8), (36, 14)], GREY, 2); p.line([(32, 8), (38, 8)], BLACK, 2)

def t_motor_scooter(p):
    for x in (10, 36): tyre(p, x, 28, 5)
    p.poly([(4, 26), (6, 18), (20, 16), (24, 22), (32, 22), (36, 10), (40, 10), (40, 26)], SEA); p.rect((8, 14, 20, 17), BLACK)
    p.line([(34, 6), (42, 6)], BLACK, 2); p.line([(38, 6), (38, 10)], GREY, 2)

def wheelchair(p, motor=False):
    ring(p, (6, 14, 28, 35), DGREY, 3); oval(p, 17, 24, 2, 2, GREY)
    p.line([(10, 4), (14, 20), (34, 20), (38, 30)], BLU, 3); p.line([(14, 20), (12, 4)], BLU, 3)
    oval(p, 38, 32, 3, 3, BLACK)
    if motor: p.rect((26, 22, 34, 28), DGREY); p.line([(32, 20), (36, 10), (40, 10)], BLU, 2)

def t_manual_wheelchair(p): wheelchair(p)
def t_motorized_wheelchair(p): wheelchair(p, True)

def t_auto_rickshaw(p):
    p.chord((6, 2, 40, 30), 180, 360, BLACK); p.rect((6, 16, 40, 28), GRN); p.rect((10, 16, 24, 24), SEA)
    p.poly([(30, 16), (40, 16), (44, 28), (30, 28)], YEL); p.rect((36, 18, 40, 22), SEA)
    tyre(p, 12, 30); tyre(p, 40, 30)

def t_bicycle(p):
    for x in (12, 36): ring(p, (x - 9, 15, x + 9, 33), BLACK, 2); oval(p, x, 24, 1, 1, GREY)
    p.line([(12, 24), (20, 12), (33, 12), (36, 24)], RED, 2); p.line([(20, 12), (24, 24), (33, 12)], RED, 2)
    p.rect((17, 9, 23, 11), BLACK); p.line([(31, 8), (34, 8), (33, 12)], GREY, 2)

def t_kick_scooter(p):
    p.line([(36, 2), (34, 30)], GREY, 2); p.line([(30, 2), (42, 2)], BLACK, 2); p.rect((8, 28, 36, 30), RED)
    tyre(p, 10, 31, 3); tyre(p, 34, 31, 3)

def t_skateboard(p):
    p.rrect((2, 16, 46, 22), ORG, 3); p.rect((6, 16, 42, 17), BLACK)
    for x in (12, 36): tyre(p, x, 26, 4, WHT)

def t_roller_skate(p):
    p.poly([(10, 4), (24, 4), (26, 18), (40, 20), (42, 26), (8, 26)], PINKA); p.rect((10, 4, 24, 7), WHT)
    for y in (10, 14, 18): p.line([(16, y), (24, y)], WHT)
    p.rect((8, 26, 42, 28), GREY)
    for x in (12, 21, 30, 39): tyre(p, x, 31, 3, YEL)

def t_bus_stop(p):
    p.rect((23, 14, 25, 35), GREY); p.rect((16, 32, 32, 35), DGREY); p.rrect((12, 0, 36, 16), RED, 4)
    p.rrect((16, 3, 32, 12), WHT, 2); p.rect((18, 5, 30, 8), SEA); oval(p, 19, 12, 1, 1, BLACK); oval(p, 29, 12, 1, 1, BLACK)

def t_motorway(p):
    p.poly([(2, 35), (20, 2), (28, 2), (46, 35)], ROAD); p.poly([(2, 35), (20, 2), (0, 2)], GRN); p.poly([(46, 35), (28, 2), (48, 2)], GRN)
    for (y0, y1) in ((4, 7), (11, 16), (21, 28)): p.line([(24, y0), (24, y1)], WHT, 1 + (y0 > 10))
    p.line([(4, 35), (21, 3)], WHT); p.line([(44, 35), (27, 3)], WHT)

def t_railway_track(p):
    for k in range(9): y = 4 + k * k * 0.4 + k * 0.6; w = 6 + k * 3; p.rect((24 - w, y, 24 + w, y + 1 + k // 3), BRN)
    p.line([(20, 0), (8, 35)], GREY, 2); p.line([(28, 0), (40, 35)], GREY, 2)

def t_oil_drum(p):
    p.rect((12, 4, 36, 32), BLU); p.ell((12, 1, 36, 7), SEA); p.ell((12, 29, 36, 35), BLU)
    for y in (12, 22): p.rect((12, y, 36, y + 1), DBLU)
    oval(p, 30, 4, 2, 1, DGREY)

def t_fuel_pump(p):
    p.rrect((8, 4, 30, 35), RED, 3); p.rect((11, 8, 27, 16), WHT); p.rect((13, 10, 25, 14), DGREY)
    p.line([(30, 10), (38, 10), (40, 26), (36, 30)], BLACK, 2); p.rect((34, 6, 40, 10), BLACK); p.rect((4, 33, 34, 35), DGREY)

def t_wheel(p):
    oval(p, 24, 18, 17, 17, BLACK); oval(p, 24, 18, 10, 10, GREY); oval(p, 24, 18, 3, 3, DGREY)
    for k in range(5): a = math.radians(k * 72 - 90); p.line([(24, 18), (24 + 9 * math.cos(a), 18 + 9 * math.sin(a))], DGREY, 2)

def t_police_car_light(p):
    p.rect((8, 26, 40, 33), DGREY); p.chord((12, 8, 36, 40), 180, 360, RED); p.rect((12, 22, 36, 26), RED)
    oval(p, 20, 15, 2, 3, PINKA)
    for (a, b) in (((4, 10), (9, 14)), ((44, 10), (39, 14)), ((24, 1), (24, 5)), ((10, 3), (13, 7)), ((38, 3), (35, 7))): p.line([a, b], RED, 2)

def lights(p, horizontal):
    if horizontal:
        p.rrect((3, 10, 45, 26), BLACK, 4)
        for (x, c) in ((12, RED), (24, YEL), (36, GRN)): oval(p, x, 18, 5, 5, c)
    else:
        p.rrect((15, 1, 33, 35), BLACK, 4)
        for (y, c) in ((7, RED), (18, YEL), (29, GRN)): oval(p, 24, y, 5, 5, c)

def t_horizontal_traffic_light(p): lights(p, True)
def t_vertical_traffic_light(p): lights(p, False)

def t_stop_sign(p):
    pts = [(24 + 17 * math.cos(math.radians(22.5 + 45 * k)), 18 + 17 * math.sin(math.radians(22.5 + 45 * k))) for k in range(8)]
    p.poly(pts, RED); glyph(p, 'STOP', WHT, (11, 13, 37, 23))

def t_construction(p):
    for x in (10, 36): p.rect((x, 20, x + 2, 35), GREY)
    p.rect((4, 8, 44, 20), WHT)
    for x in range(-2, 44, 8): p.poly([(max(x, 4), 20), (min(x + 4, 44), 20), (min(x + 16, 44), 8), (min(x + 12, 44), 8)], ORG)
    p.rect((4, 8, 44, 8), BLACK); oval(p, 8, 5, 3, 3, YEL); oval(p, 40, 5, 3, 3, YEL)


# boats

def hull(p, c, x0=4, x1=44, y=24, h=8, bow=6):
    p.poly([(x0, y), (x1, y), (x1 - bow, y + h), (x0 + 3, y + h)], c)

def t_anchor(p):
    oval(p, 24, 5, 4, 4, DBLU); oval(p, 24, 5, 2, 2, BG); p.rect((22, 9, 26, 32), DBLU); p.rect((14, 12, 34, 15), DBLU)
    p.arc((6, 6, 42, 34), 20, 160, DBLU, 4); p.poly([(4, 22), (10, 20), (6, 26)], DBLU); p.poly([(44, 22), (38, 20), (42, 26)], DBLU)

def t_ring_buoy(p):
    oval(p, 24, 18, 17, 17, WHT); oval(p, 24, 18, 8, 8, BG)
    for a0 in (0, 180): p.d.pieslice((7, 1, 41, 35), a0 + 20, a0 + 70, fill=rgb(RED)); p.d.pieslice((7, 1, 41, 35), a0 + 110, a0 + 160, fill=rgb(RED))
    oval(p, 24, 18, 8, 8, BG)

def t_sailboat(p):
    hull(p, BRN, 6, 44, 26, 7); p.line([(24, 2), (24, 26)], BRN, 2)
    p.poly([(22, 4), (8, 24), (22, 24)], WHT); p.poly([(26, 2), (42, 24), (26, 24)], RED); p.rect((0, 33, 47, 35), SEA)

def t_canoe(p):
    p.chord((2, 4, 46, 34), 10, 170, RED)
    p.line([(4, 20), (44, 20)], DORG, 2); p.line([(30, 2), (16, 34)], BRN, 2); p.ell((12, 28, 18, 35), BRN)

def t_speedboat(p):
    p.poly([(2, 18), (40, 18), (46, 14), (44, 24), (8, 26)], WHT); p.rect((2, 22, 44, 24), RED)
    p.poly([(16, 18), (22, 10), (30, 10), (32, 18)], SEA); p.line([(22, 10), (16, 18)], DGREY)
    for (y, x) in ((28, 4), (31, 12), (34, 2)): p.line([(x, y), (x + 20, y)], SEA, 2)

def t_passenger_ship(p):
    hull(p, NIGHT, 2, 46, 24, 9, 8); p.rect((6, 16, 42, 24), WHT); p.rect((12, 10, 36, 16), WHT)
    windows(p, 8, 19, 40, 21, 8, 1, SEA); windows(p, 14, 12, 34, 13, 5, 1, SEA)
    for x in (18, 28): p.rect((x, 3, x + 4, 10), RED); p.rect((x, 3, x + 4, 4), BLACK)

def t_ferry(p):
    hull(p, BLU, 2, 46, 22, 9, 6); p.rect((4, 12, 44, 22), WHT); p.rect((8, 16, 40, 20), DGREY)
    for x in (10, 20, 30): p.rect((x, 17, x + 6, 19), (RED, YEL, GRN)[x // 10 - 1])
    p.rect((30, 6, 40, 12), WHT); p.rect((32, 8, 38, 10), SEA); p.rect((14, 6, 17, 12), RED)

def t_motor_boat(p):
    hull(p, WHT, 4, 40, 20, 8, 6); p.rect((4, 18, 40, 20), BLU); p.poly([(18, 20), (24, 10), (32, 10), (34, 20)], WHT); p.rect((24, 12, 31, 17), SEA)
    p.rect((40, 16, 44, 30), DGREY); p.rect((42, 14, 46, 18), BLACK)
    for (y, x) in ((31, 6), (34, 14)): p.line([(x, y), (x + 22, y)], SEA, 2)

def t_ship(p):
    hull(p, BLACK, 2, 46, 20, 10, 8); p.poly([(5, 26), (40, 26), (38, 30), (6, 30)], RED)
    p.rect((10, 12, 38, 20), WHT); windows(p, 12, 15, 36, 16, 6, 1, NIGHT)
    for x in (16, 28): p.rect((x, 2, x + 5, 12), ORG); p.rect((x, 2, x + 5, 4), BLACK)


# the air

def plane(p, c=GREY, win=SEA):
    p.line([(4, 18), (44, 18)], c, 6); oval(p, 44, 18, 3, 3, c); p.poly([(20, 16), (30, 16), (22, 2), (18, 2)], c)
    p.poly([(20, 20), (30, 20), (22, 34), (18, 34)], c); p.poly([(2, 15), (8, 15), (5, 8), (2, 8)], c); p.poly([(2, 21), (8, 21), (5, 28), (2, 28)], c)
    windows(p, 12, 17, 40, 18, 7, 1, win)

def t_airplane(p): plane(p); p.turn = 30

def t_small_airplane(p):
    p.ell((8, 12, 40, 22), YEL); p.rect((2, 10, 6, 18), YEL); p.rect((14, 4, 26, 30), RED)
    p.rect((26, 14, 32, 17), SEA); p.line([(42, 8), (42, 26)], BLACK, 2); oval(p, 41, 17, 2, 2, DGREY)

def plane_at(p, cx, cy, ang, c=GREY):
    a = math.radians(ang)
    def tf(pts): return [(cx + x * math.cos(a) - y * math.sin(a), cy + x * math.sin(a) + y * math.cos(a)) for x, y in pts]
    for pts in ([(-18, -2), (16, -2), (21, 0), (16, 2), (-18, 2)], [(-2, -2), (5, -2), (-4, -14), (-8, -14)], [(-2, 2), (5, 2), (-4, 14), (-8, 14)],
                [(-18, -2), (-13, -2), (-16, -7), (-19, -7)], [(-18, 2), (-13, 2), (-16, 7), (-19, 7)]):
        p.poly(tf(pts), c)
    for x in range(-12, 15, 5): p.dot(*map(round, tf([(x, 0)])[0]), SEA)

def t_airplane_departure(p): p.rect((0, 32, 47, 35), DGREY); plane_at(p, 24, 17, -25)

def t_airplane_arrival(p): p.rect((0, 32, 47, 35), DGREY); plane_at(p, 24, 15, 22)

def t_parachute(p):
    p.chord((4, 0, 44, 28), 180, 360, RED)
    for x in (14, 24, 34): p.chord((x - 5, 0, x + 5, 28), 180, 360, WHT if x != 24 else YEL)
    for x in (5, 14, 24, 34, 43): p.line([(x, 14), (24, 28)], DGREY)
    oval(p, 24, 28, 2, 2, BLACK); p.rect((22, 30, 26, 35), BLU)

def t_seat(p):
    p.rrect((12, 2, 30, 26), BLU, 4); p.rrect((10, 22, 40, 30), BLU, 3); p.rect((14, 4, 28, 9), WHT)
    p.rect((32, 16, 40, 18), DGREY); p.rect((18, 30, 20, 35), DGREY); p.rect((32, 30, 34, 35), DGREY)

def t_helicopter(p):
    p.line([(4, 3), (44, 3)], BLACK, 2); p.rect((23, 3, 25, 8), BLACK)
    p.ell((16, 8, 42, 26), RED); p.chord((28, 9, 42, 25), 270, 90, SEA); p.line([(2, 14), (18, 16)], RED, 4)
    p.line([(2, 8), (2, 20)], BLACK, 2); p.line([(20, 26), (18, 31)], DGREY); p.line([(36, 26), (38, 31)], DGREY); p.line([(14, 31), (42, 31)], DGREY, 2)

def t_suspension_railway(p):
    p.rect((0, 2, 47, 5), DGREY); p.rect((22, 5, 26, 12), GREY)
    p.rrect((4, 12, 44, 30), ORG, 6); windows(p, 8, 16, 40, 21, 5, 1, SEA, 5, 5); p.rect((4, 25, 44, 26), WHT)

def cable_car(p, c):
    p.line([(0, 2), (47, 14)], BLACK, 1); p.line([(24, 8), (24, 14)], DGREY, 2)
    p.rrect((12, 14, 36, 32), c, 4); p.rect((15, 17, 33, 24), SEA)

def t_mountain_cableway(p):
    peak(p, 0, 30, 10, 14, GRN); cable_car(p, RED)

def t_aerial_tramway(p):
    p.line([(0, 6), (47, 0)], BLACK); cable_car(p, YEL)

def t_satellite(p):
    for (x0, x1) in ((2, 16), (32, 46)):
        p.rect((x0, 12, x1, 24), BLU)
        for x in range(x0 + 4, x1, 4): p.line([(x, 12), (x, 24)], DBLU)
    p.line([(16, 18), (32, 18)], GREY, 2); p.rrect((18, 10, 30, 26), GOLD, 2)
    p.chord((26, 2, 36, 12), 270, 450, WHT); p.line([(28, 10), (31, 7)], GREY)

def t_rocket(p):
    p.poly([(14, 22), (10, 32), (18, 28)], RED); p.poly([(34, 22), (38, 32), (30, 28)], RED)
    p.ell((14, 0, 34, 32), WHT); p.rect((16, 18, 32, 30), WHT); p.chord((14, -2, 34, 18), 180, 360, RED)
    oval(p, 24, 15, 4, 4, SEA); p.poly([(18, 30), (30, 30), (24, 36)], ORG); p.poly([(21, 30), (27, 30), (24, 34)], YEL)
    p.rect((22, 22, 26, 31), RED)

def t_flying_saucer(p):
    for (a, b) in (((14, 26), (8, 35)), ((34, 26), (40, 35))): p.line([a, b], LGRN)
    p.poly([(16, 26), (32, 26), (42, 35), (6, 35)], LGRN)
    p.chord((14, 2, 34, 22), 180, 360, SEA); p.ell((2, 10, 46, 26), GREY); p.ell((8, 12, 40, 20), DGREY)
    for x in (10, 18, 30, 38): oval(p, x, 21, 1, 1, YEL)
    oval(p, 24, 22, 2, 1, YEL)


# luggage and time

def t_bellhop_bell(p):
    p.rect((4, 30, 44, 34), BRN); p.chord((8, 6, 40, 40), 180, 360, GOLD); p.rect((6, 23, 42, 27), GOLD)
    p.rect((22, 4, 26, 8), DGREY); oval(p, 24, 3, 3, 2, DGREY); oval(p, 16, 14, 2, 3, YEL)

def t_luggage(p):
    p.rrect((18, 2, 30, 8), DBRN, 2); p.rect((21, 4, 27, 8), BG)
    p.rrect((4, 8, 44, 34), BRN, 4); p.rect((12, 8, 15, 34), DBRN); p.rect((33, 8, 36, 34), DBRN)
    p.rect((4, 19, 44, 21), DBRN); p.rect((22, 17, 26, 23), GOLD); oval(p, 9, 13, 2, 2, YEL)

def hourglass(p, done):
    p.rect((12, 1, 36, 4), BRN); p.rect((12, 32, 36, 35), BRN)
    p.poly([(15, 4), (33, 4), (25, 18), (33, 32), (15, 32), (23, 18)], ICE)
    if done: p.poly([(16, 32), (32, 32), (28, 25), (20, 25)], SAND); p.poly([(20, 25), (28, 25), (24, 21)], SAND)
    else:
        p.poly([(17, 6), (31, 6), (25, 16), (23, 16)], SAND); p.line([(24, 17), (24, 31)], SAND)
        p.poly([(20, 32), (28, 32), (24, 28)], SAND)

def t_hourglass_done(p): hourglass(p, True)
def t_hourglass_not_done(p): hourglass(p, False)

def hands(p, h, m, cx=24, cy=18, r=13, c=BLACK):
    a = math.radians(m * 6 - 90); p.line([(cx, cy), (cx + r * 0.9 * math.cos(a), cy + r * 0.9 * math.sin(a))], c, 2)
    a = math.radians((h % 12) * 30 + m * 0.5 - 90); p.line([(cx, cy), (cx + r * 0.6 * math.cos(a), cy + r * 0.6 * math.sin(a))], c, 3)
    oval(p, cx, cy, 1, 1, RED)

def dial(p, cx=24, cy=18, r=16, rim=GREY, face_c=WHT):
    oval(p, cx, cy, r, r, rim); oval(p, cx, cy, r - 2, r - 2, face_c)
    for k in range(12):
        a = math.radians(k * 30); p.dot(round(cx + (r - 4) * math.cos(a)), round(cy + (r - 4) * math.sin(a)), DGREY)

def clock_at(h, m):
    def f(p): dial(p); hands(p, h, m)
    return f

def t_watch(p):
    p.rect((18, 0, 30, 35), BRN); dial(p, 24, 18, 10, GOLD); hands(p, 10, 10, 24, 18, 7); p.rect((35, 16, 36, 20), GOLD)

def t_alarm_clock(p):
    for x in (10, 38): p.chord((x - 7, 0, x + 7, 14), 180, 360, RED)
    dial(p, 24, 19, 15, RED); hands(p, 8, 0, 24, 19, 11); p.line([(14, 32), (10, 35)], RED, 2); p.line([(34, 32), (38, 35)], RED, 2)

def t_stopwatch(p):
    p.rect((21, 0, 27, 3), DGREY); p.rect((23, 3, 25, 6), DGREY); p.line([(35, 6), (38, 3)], DGREY, 2)
    dial(p, 24, 20, 15, DGREY); hands(p, 12, 10, 24, 20, 11)

def t_timer_clock(p):
    p.rect((20, 0, 28, 3), GOLD); dial(p, 24, 19, 16, GOLD); p.d.pieslice((12, 7, 36, 31), -90, 20, fill=rgb(PINKA)); hands(p, 0, 0, 24, 19, 11)
    p.line([(24, 19), (35, 23)], BLACK, 2)

def t_mantelpiece_clock(p):
    p.rect((6, 28, 42, 34), BRN); p.chord((6, 2, 42, 50), 180, 360, BRN); p.rect((6, 22, 42, 28), BRN)
    dial(p, 24, 18, 10, GOLD); hands(p, 4, 0, 24, 18, 7)

for _k, _w in enumerate(('twelve', 'one', 'two', 'three', 'four', 'five', 'six', 'seven', 'eight', 'nine', 'ten', 'eleven')):
    globals()[f't_{_w}_o_clock'] = clock_at(_k, 0); globals()[f't_{_w}_thirty'] = clock_at(_k, 30)


# the moon, the sun and the stars

def moon_phase(lit):
    """lit: how much of the disc is lit, -1 (new) .. 1 (full); waxing lights the right side, waning the left."""
    def f(p, waxing=True):
        oval(p, 24, 18, 16, 16, DGREY)
        if lit == 0: p.chord((8, 2, 40, 34), 270, 90, MOON) if waxing else p.chord((8, 2, 40, 34), 90, 270, MOON)
        elif lit > 0:
            p.chord((8, 2, 40, 34), 270, 90, MOON) if waxing else p.chord((8, 2, 40, 34), 90, 270, MOON)
            oval(p, 24, 18, round(16 * lit), 16, MOON)
        elif lit > -1:
            p.chord((8, 2, 40, 34), 270, 90, MOON) if waxing else p.chord((8, 2, 40, 34), 90, 270, MOON)
            oval(p, 24, 18, round(16 * -lit), 16, DGREY)
    return f

def phase(lit, waxing):
    def f(p): moon_phase(lit)(p, waxing)
    return f

t_new_moon = phase(-1, True)
t_waxing_crescent_moon = phase(-0.55, True)
t_first_quarter_moon = phase(0, True)
t_waxing_gibbous_moon = phase(0.55, True)
t_waning_gibbous_moon = phase(0.55, False)
t_last_quarter_moon = phase(0, False)
t_waning_crescent_moon = phase(-0.55, False)

def t_full_moon(p):
    oval(p, 24, 18, 16, 16, MOON)
    for (x, y, r) in ((18, 12, 3), (30, 22, 3), (20, 26, 2), (31, 10, 2)): oval(p, x, y, r, r, GOLD)

def crescent(p, c=MOON, cx=24, r=16, cut=9, cy=18):
    q_box = (cx - r, cy - r, cx + r, cy + r); p.ell(q_box, c); p.ell((cx - r + cut, cy - r - 2, cx + r + cut, cy + r - 2), BG)

def t_crescent_moon(p): crescent(p, YEL, 22, 16, 10)

def t_new_moon_face(p):
    oval(p, 24, 18, 16, 16, DGREY); eyes(p, 'dot', c=BLACK); p.arc((17, 18, 31, 28), 25, 155, BLACK, 2)

def moon_face(p, right):
    s = 1 if right else -1
    p.chord((8, 2, 40, 34), 270, 90, MOON) if right else p.chord((8, 2, 40, 34), 90, 270, MOON)
    p.poly([(24, 13), (24 - 4 * s, 18), (24, 20)], MOON)
    oval(p, 24 + 6 * s, 12, 1, 2, INK); p.line([(24 + 2 * s, 25), (24 + 6 * s, 27), (24 + 9 * s, 25)], INK)

def t_first_quarter_moon_face(p): moon_face(p, True)
def t_last_quarter_moon_face(p): moon_face(p, False)

def t_thermometer(p):
    p.rrect((19, 1, 29, 28), WHT, 5); oval(p, 24, 28, 7, 7, WHT); oval(p, 24, 28, 5, 5, RED); p.rect((22, 8, 26, 26), RED)
    for y in (6, 11, 16, 21): p.line([(30, y), (33, y)], DGREY)

def sun_rays(p, cx, cy, r0, r1, c, n=8, w=3):
    for k in range(n):
        a = math.radians(k * 360 / n); p.line([(cx + r0 * math.cos(a), cy + r0 * math.sin(a)), (cx + r1 * math.cos(a), cy + r1 * math.sin(a))], c, w)

def t_sun(p): sun_rays(p, 24, 18, 12, 17, ORG); oval(p, 24, 18, 10, 10, YEL)

def t_full_moon_face(p):
    oval(p, 24, 18, 16, 16, MOON); oval(p, 33, 10, 3, 2, GOLD); oval(p, 13, 26, 2, 2, GOLD)
    eyes(p, 'happy'); mouth(p, 'slight')

def t_sun_with_face(p):
    sun_rays(p, 24, 18, 13, 18, ORG, 12, 2); oval(p, 24, 18, 12, 12, YEL); eyes(p, 'dot', cy=19); mouth(p, 'smile', cy=17)
    for s in (-1, 1): oval(p, 24 + 8 * s, 22, 2, 1, BLUSH)

def t_ringed_planet(p):
    oval(p, 24, 18, 13, 13, PUR); p.chord((11, 5, 37, 31), 200, 340, '#b48ae8')
    p.d.ellipse((1, 12, 47, 26), outline=rgb(ORG), width=3); p.chord((11, 5, 37, 31), 180, 360, PUR)

def t_star(p): star(p, 24, 19, 18, YEL)

def t_glowing_star(p):
    star(p, 24, 19, 18, ORG); star(p, 24, 19, 13, YEL)
    for (x, y) in ((6, 6), (42, 8), (8, 30), (40, 30)): p.line([(x - 2, y), (x + 2, y)], YEL); p.line([(x, y - 2), (x, y + 2)], YEL)

def t_shooting_star(p):
    for (y, c) in ((14, RED), (20, ORG), (26, YEL)): p.line([(2, y - 10), (28, y + 2)], c, 3)
    star(p, 33, 25, 11, YEL)

def t_milky_way(p):
    scene(p, NIGHT); p.poly([(3, 30), (3, 22), (44, 4), (44, 14)], PUR); p.poly([(3, 27), (3, 25), (44, 8), (44, 10)], PINKA)
    for (x, y) in ((8, 6), (14, 30), (30, 26), (38, 22), (20, 4), (26, 14), (12, 20), (36, 9)): dot2(p, x, y, WHT)
    p.rect((3, 31, 44, 35), BLACK)


# clouds and the weather

def cloud_at(p, x, y, s=1.0, c=WHT):
    for (dx, dy, r) in ((-9, 2, 6), (-2, -3, 8), (8, 0, 7), (13, 3, 5)): oval(p, round(x + dx * s), round(y + dy * s), round(r * s), round(r * s), c)
    p.rect((round(x - 9 * s), round(y + 2 * s), round(x + 13 * s), round(y + 8 * s)), c)

def sun_at(p, x, y, r=9): sun_rays(p, x, y, r + 1, r + 5, ORG, 8, 2); oval(p, x, y, r, r, YEL)

def bolt(p, x, y, s=1.0, c=YEL):
    p.poly([(x + 3 * s, y), (x - 4 * s, y + 10 * s), (x, y + 10 * s), (x - 3 * s, y + 19 * s), (x + 6 * s, y + 7 * s), (x + 2 * s, y + 7 * s), (x + 6 * s, y)], c)

def drops(p, xs, y, c=TEAR):
    for k, x in enumerate(xs): p.line([(x, y + (k % 2) * 3), (x - 2, y + 5 + (k % 2) * 3)], c, 2)

def flakes(p, pts, c=WHT):
    for (x, y) in pts: p.line([(x - 2, y), (x + 2, y)], c); p.line([(x, y - 2), (x, y + 2)], c); p.line([(x - 1, y - 1), (x + 1, y + 1)], c)

def t_cloud(p): cloud_at(p, 22, 14, 1.4)
def t_sun_behind_cloud(p): sun_at(p, 30, 12, 9); cloud_at(p, 18, 20, 1.1)

def t_cloud_with_lightning_and_rain(p):
    cloud_at(p, 22, 8, 1.1, GREY); bolt(p, 22, 16, 0.9); drops(p, (10, 32, 38), 22)

def t_sun_behind_small_cloud(p): sun_at(p, 22, 15, 11); cloud_at(p, 32, 25, 0.7)
def t_sun_behind_large_cloud(p): sun_at(p, 34, 9, 7); cloud_at(p, 20, 18, 1.3)
def t_sun_behind_rain_cloud(p): sun_at(p, 32, 9, 7); cloud_at(p, 18, 12, 1.0); drops(p, (12, 19, 26, 33), 24)
def t_cloud_with_rain(p): cloud_at(p, 22, 8, 1.2); drops(p, (12, 19, 26, 33, 40), 22)
def t_cloud_with_snow(p): cloud_at(p, 22, 8, 1.2, GREY); flakes(p, ((12, 26), (20, 30), (28, 26), (36, 30)))
def t_cloud_with_lightning(p): cloud_at(p, 22, 8, 1.2, GREY); bolt(p, 22, 15, 1.0)

def t_tornado(p):
    for k, y in enumerate(range(2, 34, 5)):
        w = 20 - k * 2.6; x = 24 + (k % 2) * 2 - k
        p.line([(x - w, y), (x + w, y)], GREY, 3)

def t_fog(p):
    for k, y in enumerate(range(6, 33, 6)):
        p.line([(4 + (k % 2) * 4, y), (14, y - 2), (24, y), (34, y - 2), (44 - (k % 2) * 4, y)], GREY, 3)

def t_wind_face(p):
    cloud_at(p, 18, 14, 1.3); dot2(p, 14, 12, INK); dot2(p, 22, 12, INK); oval(p, 30, 17, 2, 2, MOUTH)
    for y in (12, 18, 24): p.line([(34, y), (46, y - 1)], GREY, 2)

def t_cyclone(p): spiral(p, 24, 18, 17, 3, BLU, 3)

def t_rainbow(p):
    for k, c in enumerate((RED, ORG, YEL, GRN, BLU, PUR)): p.arc((2 + k * 3, 6 + k * 3, 46 - k * 3, 50 - k * 3), 180, 360, c, 3)
    cloud_at(p, 8, 30, 0.6); cloud_at(p, 38, 30, 0.6)

def umbrella_top(p, x0=4, x1=44, y=4, c=PUR, d=14):
    p.chord((x0, y, x1, y + 2 * d), 180, 360, c)
    for x in range(x0, x1, (x1 - x0) // 4): p.chord((x, y + d - 3, x + (x1 - x0) // 4, y + d + 3), 0, 180, BG)

def t_closed_umbrella(p):
    p.poly([(24, 2), (30, 26), (18, 26)], PUR); p.line([(24, 2), (24, 30)], DGREY, 2); p.arc((24, 26, 32, 35), 0, 180, DGREY, 2)
    p.rect((22, 26, 26, 27), RED); p.line([(24, 6), (27, 24)], '#b48ae8')

def t_umbrella(p): umbrella_top(p); p.line([(24, 18), (24, 31)], DGREY, 2); p.arc((24, 27, 32, 35), 0, 180, DGREY, 2)

def t_umbrella_with_rain_drops(p):
    umbrella_top(p, 8, 40, 10, BLU, 11); p.line([(24, 21), (24, 31)], DGREY, 2); p.arc((24, 27, 32, 35), 0, 180, DGREY, 2)
    drops(p, (8, 18, 30, 40), 0)

def t_umbrella_on_ground(p):
    p.rect((0, 32, 47, 35), SAND); p.line([(20, 34), (28, 8)], DGREY, 2)
    q = (6, 2, 44, 26); p.chord(q, 180, 360, ORG); p.chord((16, 2, 34, 26), 180, 360, YEL)

def t_high_voltage(p): bolt(p, 24, 0, 1.8, YEL)

def t_snowflake(p):
    for k in range(6):
        a = math.radians(k * 60 - 90); x1, y1 = 24 + 16 * math.cos(a), 18 + 16 * math.sin(a); p.line([(24, 18), (x1, y1)], SEA, 3)
        for t in (0.55, 0.8):
            xm, ym = 24 + 16 * t * math.cos(a), 18 + 16 * t * math.sin(a)
            for s in (-1, 1): b = a + s * 0.8; p.line([(xm, ym), (xm + 4 * math.cos(b), ym + 4 * math.sin(b))], SEA, 2)

def snowman(p):
    oval(p, 24, 26, 10, 9, WHT); oval(p, 24, 12, 7, 7, WHT); p.rect((17, 4, 31, 6), BLACK); p.rect((19, -2, 29, 5), BLACK)
    dot2(p, 21, 10, BLACK); dot2(p, 26, 10, BLACK); p.poly([(24, 13), (30, 14), (24, 15)], ORG)
    p.rect((17, 18, 31, 20), RED); p.rect((27, 20, 30, 25), RED)
    for y in (24, 28): dot2(p, 24, y, BLACK)
    p.line([(14, 22), (6, 16)], BRN, 2); p.line([(34, 22), (42, 16)], BRN, 2)

def t_snowman(p): snowman(p); flakes(p, ((6, 4), (40, 6), (4, 30), (44, 28)), SEA)
def t_snowman_without_snow(p): snowman(p)

def t_comet(p):
    for (y, c, w) in ((0, SEA, 6), (6, WHT, 4), (-6, BLU, 3)): p.line([(2, 2 + y), (30, 22)], c, w)
    oval(p, 33, 24, 8, 8, ICE); oval(p, 31, 22, 3, 3, WHT)

def t_fire(p):
    p.poly([(24, 0), (36, 14), (40, 26), (34, 34), (14, 34), (8, 26), (10, 16), (16, 20), (18, 10)], RED)
    p.poly([(24, 10), (32, 20), (32, 30), (16, 30), (16, 22), (20, 24)], ORG); p.poly([(24, 20), (28, 26), (26, 31), (21, 31), (20, 26)], YEL)

def t_droplet(p):
    p.poly([(24, 0), (36, 20), (12, 20)], TEAR); oval(p, 24, 22, 12, 12, TEAR); oval(p, 19, 22, 2, 4, WHT)

def t_water_wave(p):
    p.rect((2, 26, 46, 34), BLU); p.chord((2, 4, 40, 48), 180, 360, BLU); p.chord((14, 8, 38, 32), 180, 360, BG)
    p.poly([(14, 20), (38, 20), (38, 26), (14, 26)], BLU)
    p.ell((26, 8, 40, 20), WHT); p.ell((28, 12, 40, 24), BG)
    for x in (8, 20, 32): p.arc((x, 28, x + 10, 36), 180, 360, WHT, 2)


# ---- activities ---------------------------------------------------------------------------------------------------

SILVER, BRONZE, SKIN = '#aab2c0', '#c27a3e', '#ffd2a8'


def burst(p, cx, cy, r, c, n=12, w=1, r0=2):
    for k in range(n):
        a = math.radians(k * 360 / n); p.line([(cx + r0 * math.cos(a), cy + r0 * math.sin(a)), (cx + r * math.cos(a), cy + r * math.sin(a))], c, w)

def sparkle(p, x, y, r, c):
    p.poly([(x, y - r), (x + r // 4 + 1, y - r // 4 - 1), (x + r, y), (x + r // 4 + 1, y + r // 4 + 1), (x, y + r),
            (x - r // 4 - 1, y + r // 4 + 1), (x - r, y), (x - r // 4 - 1, y - r // 4 - 1)], c)

def confetti(p, pts):
    for k, (x, y) in enumerate(pts): p.rect((x, y, x + 1, y + 1), (RED, YEL, BLU, GRN, PUR, PINKA)[k % 6])

def ribbon_tails(p, x, y, c, l=10):
    p.poly([(x - 2, y), (x - 8, y + l), (x - 4, y + l - 2), (x - 1, y + l + 1), (x + 1, y)], c)
    p.poly([(x + 2, y), (x + 8, y + l), (x + 4, y + l - 2), (x + 1, y + l + 1), (x - 1, y)], c)

def medal(p, disc, ribbon, text=None, tc=BLACK):
    p.poly([(14, 0), (22, 0), (28, 16), (20, 16)], ribbon); p.poly([(34, 0), (26, 0), (20, 16), (28, 16)], ribbon)
    p.poly([(26, 0), (34, 0), (30, 10)], BLU) if text else None
    oval(p, 24, 23, 11, 11, disc); ring(p, (16, 15, 32, 31), BRN if disc != SILVER else GREY, 1)
    if text: glyph(p, text, tc, (19, 17, 29, 29))
    else: star(p, 24, 23, 7, YEL if disc != GOLD else ORG)

def ball(p, c, r=16): oval(p, 24, 18, r, r, c)

def stick(p, pts, c=BRN, w=3): p.line(pts, c, w)


# events and celebrations

def a_jack_o_lantern(p):
    p.rect((22, 0, 26, 6), DGRN); leaf(p, 26, 3, 34, 1, 2, GRN)
    for (x, rx) in ((14, 10), (34, 10), (24, 12)): p.ell((x - rx, 5, x + rx, 34), ORG)
    for x in (16, 32): p.line([(x, 8), (x, 32)], DORG)
    p.poly([(13, 14), (19, 14), (16, 9)], BLACK); p.poly([(29, 14), (35, 14), (32, 9)], BLACK); p.poly([(22, 18), (26, 18), (24, 15)], BLACK)
    p.poly([(10, 22), (38, 22), (34, 29), (14, 29)], BLACK); p.rect((18, 22, 21, 25), ORG); p.rect((27, 26, 30, 29), ORG)

def a_christmas_tree(p):
    p.rect((21, 30, 27, 35), BRN)
    for (y, w) in ((26, 18), (18, 14), (10, 10)): p.poly([(24, y - 12), (24 - w, y + 5), (24 + w, y + 5)], GRN)
    star(p, 24, 3, 5, YEL)
    for (x, y, c) in ((18, 14, RED), (30, 18, BLU), (14, 28, YEL), (26, 26, RED), (36, 29, PUR), (22, 21, YEL)): oval(p, x, y, 1, 1, c)

def a_fireworks(p):
    for (x, y, r, c) in ((14, 12, 11, RED), (34, 10, 9, YEL), (30, 26, 9, BLU), (12, 28, 6, GRN)):
        burst(p, x, y, r, c, 12, 1, 3); oval(p, x, y, 1, 1, c)

def a_sparkler(p):
    p.line([(6, 34), (26, 14)], GREY, 2); burst(p, 30, 10, 12, YEL, 12, 1, 2); burst(p, 30, 10, 6, ORG, 8, 1, 1)
    oval(p, 30, 10, 2, 2, WHT)

def a_firecracker(p):
    p.poly([(10, 28), (30, 8), (38, 16), (18, 36)], RED); p.poly([(30, 8), (38, 16), (36, 18), (28, 10)], DORG)
    p.line([(14, 26), (30, 12)], YEL); p.line([(34, 12), (40, 4)], BRN); burst(p, 41, 3, 5, YEL, 8, 1, 1)

def a_sparkles(p): sparkle(p, 22, 18, 14, YEL); sparkle(p, 38, 8, 7, YEL); sparkle(p, 38, 28, 5, YEL)

def a_balloon(p):
    p.ell((10, 0, 38, 30), RED); p.poly([(22, 29), (26, 29), (24, 32)], RED); oval(p, 17, 8, 3, 4, PINKA)
    p.line([(24, 32), (22, 34), (26, 35)], DGREY)

def a_party_popper(p):
    p.poly([(4, 34), (16, 12), (28, 24)], YEL)
    for (a, b) in (((7, 28), (20, 21)), ((10, 22), (19, 17))): p.line([a, b], RED, 2)
    for pts in ([(20, 12), (24, 4), (22, 0)], [(26, 18), (36, 10), (44, 12)], [(24, 14), (34, 2)]): p.line(pts, (BLU, GRN, PUR)[len(pts) % 3], 2)
    confetti(p, ((30, 6), (40, 4), (38, 20), (44, 24), (28, 2), (34, 16), (42, 16), (18, 4)))

def a_confetti_ball(p):
    confetti(p, ((6, 28), (10, 22), (40, 26), (36, 32), (14, 34), (30, 30), (44, 20), (4, 18), (22, 32), (8, 34)))
    p.chord((10, 2, 38, 30), 180, 360, ORG)
    p.poly([(10, 16), (38, 16), (36, 20), (12, 20)], GOLD)
    for (x0, x1) in ((14, 22), (26, 34)): p.poly([(x0, 20), (x0 + 2, 34), (x0 + 4, 20)], (RED, BLU)[x0 > 20])

def a_tanabata_tree(p):
    p.line([(24, 35), (24, 2)], GRN, 3)
    for (y, d) in ((6, -1), (12, 1), (18, -1), (24, 1)): leaf(p, 24, y, 24 + 14 * d, y - 4, 3, GRN)
    for (x, y, c) in ((14, 8, RED), (32, 12, YEL), (12, 20, BLU), (34, 24, PINKA), (18, 26, PUR)): p.rect((x, y, x + 3, y + 7), c)

def a_pine_decoration(p):
    for (x, y) in ((16, 6), (24, 2), (32, 8)): p.rect((x - 3, y, x + 3, 30), GRN); p.poly([(x - 3, y + 3), (x + 3, y), (x + 3, y + 3)], LGRN)
    for x in (8, 40): pine(p, x, 12, 18)
    p.rect((8, 26, 40, 35), TAN); p.rect((8, 28, 40, 30), RED)

def doll(p, x, robe, sash, crown=False):
    p.poly([(x, 12), (x - 10, 34), (x + 10, 34)], robe); p.rect((x - 6, 22, x + 6, 24), sash)
    oval(p, x, 10, 5, 5, WHT); p.chord((x - 5, 4, x + 5, 14), 180, 360, BLACK); dot2(p, x - 2, 10); dot2(p, x + 2, 10)
    if crown: p.rect((x - 3, 2, x + 3, 4), GOLD)

def a_japanese_dolls(p): doll(p, 13, BLU, GOLD, True); doll(p, 35, RED, GOLD)

def carp(p, y, c):
    p.poly([(8, y - 4), (36, y - 3), (42, y - 7), (40, y), (42, y + 7), (36, y + 3), (8, y + 4)], c)
    oval(p, 12, y - 1, 2, 2, WHT); dot2(p, 12, y - 1, BLACK)

def a_carp_streamer(p):
    p.line([(4, 0), (4, 35)], BRN, 2); oval(p, 4, 1, 2, 2, GOLD)
    carp(p, 8, BLACK); carp(p, 18, RED); carp(p, 28, BLU)

def a_wind_chime(p):
    p.line([(24, 0), (24, 4)], DGREY); p.chord((12, 4, 36, 30), 180, 360, ICE); p.rect((12, 16, 36, 18), ICE)
    oval(p, 18, 10, 2, 2, RED); oval(p, 28, 12, 2, 2, BLU); p.line([(24, 18), (24, 22)], DGREY); p.rect((20, 22, 28, 35), RED)

def a_moon_viewing_ceremony(p):
    scene(p, NIGHT); oval(p, 30, 10, 7, 7, MOON)
    for x in (8, 12, 16, 38): p.line([(x, 35), (x + 2, 18)], GOLD); p.line([(x + 2, 18), (x + 4, 15)], CREAM)
    p.rect((18, 30, 32, 35), BRN)
    for (x, y) in ((25, 26), (21, 28), (29, 28)): oval(p, x, y, 3, 3, WHT)

def a_red_envelope(p):
    p.rrect((10, 2, 38, 34), RED, 2); p.chord((10, -8, 38, 14), 0, 180, '#b81c2c'); oval(p, 24, 13, 4, 4, GOLD)
    glyph(p, '福', GOLD, (18, 20, 30, 31), 'cjk')

def a_ribbon(p):
    p.poly([(24, 14), (4, 4), (4, 24)], PINKD); p.poly([(24, 14), (44, 4), (44, 24)], PINKD)
    p.poly([(24, 14), (8, 8), (8, 20)], PINKA); p.poly([(24, 14), (40, 8), (40, 20)], PINKA)
    ribbon_tails(p, 24, 16, PINKD, 16); oval(p, 24, 14, 4, 4, PINKD)

def a_wrapped_gift(p):
    p.rect((6, 14, 42, 34), RED); p.rect((4, 10, 44, 16), RED); p.rect((21, 10, 27, 34), YEL); p.rect((4, 12, 44, 13), '#b81c2c')
    p.ell((10, 2, 24, 12), YEL); p.ell((24, 2, 38, 12), YEL); p.ell((14, 5, 21, 9), RED); p.ell((27, 5, 34, 9), RED)

def a_reminder_ribbon(p):
    p.line([(24, 14), (12, 34)], YEL, 6); p.line([(24, 14), (36, 34)], YEL, 6)
    ring(p, (14, 0, 34, 24), YEL, 6); p.line([(30, 20), (36, 34)], YEL, 6); p.line([(20, 12), (24, 16)], GOLD, 2)

def ticket(p, x0, y0, x1, y1, c, text=None):
    p.rect((x0, y0, x1, y1), c)
    for x in (x0, x1): oval(p, x, (y0 + y1) // 2, 3, 3, BG)
    p.line([(x1 - 8, y0), (x1 - 8, y1)], WHT)
    if text: glyph(p, text, WHT, (x0 + 5, y0 + 3, x1 - 12, y1 - 3))

def a_admission_tickets(p):
    ticket(p, 2, 2, 34, 18, ORG); star(p, 15, 10, 5, YEL); ticket(p, 12, 18, 46, 34, RED); star(p, 25, 26, 5, YEL)

def a_ticket(p): ticket(p, 3, 8, 45, 28, PUR); star(p, 18, 18, 7, YEL)

def a_military_medal(p):
    p.rect((16, 0, 32, 12), BLU); p.rect((22, 0, 26, 12), RED); p.rect((14, 12, 34, 14), GOLD)
    p.poly([(24, 14), (36, 26), (24, 36), (12, 26)], GOLD); star(p, 24, 25, 7, ORG)

def a_trophy(p):
    p.arc((4, 4, 20, 20), 90, 270, GOLD, 3); p.arc((28, 4, 44, 20), 270, 90, GOLD, 3)
    p.chord((10, -10, 38, 24), 0, 180, GOLD); p.rect((10, 1, 38, 6), GOLD)
    p.rect((21, 23, 27, 28), GOLD); p.rect((14, 28, 34, 35), BRN); p.rect((18, 30, 30, 32), YEL); oval(p, 17, 10, 2, 4, YEL)

def a_sports_medal(p): medal(p, GOLD, RED)
def a_1st_place_medal(p): medal(p, GOLD, RED, '1')
def a_2nd_place_medal(p): medal(p, SILVER, RED, '2')
def a_3rd_place_medal(p): medal(p, BRONZE, RED, '3')


# sport

def a_soccer_ball(p):
    ball(p, WHT); p.poly([(24, 12), (30, 16), (28, 23), (20, 23), (18, 16)], BLACK)
    for (x, y) in ((24, 3), (37, 13), (33, 30), (15, 30), (11, 13)): oval(p, x, y, 3, 3, BLACK)
    for (a, b) in (((24, 12), (24, 5)), ((30, 16), (35, 14)), ((28, 23), (32, 28)), ((20, 23), (16, 28)), ((18, 16), (13, 14))): p.line([a, b], BLACK)

def stitches(p, box, a0, a1, c=RED):
    p.arc(box, a0, a1, c, 1)
    x0, y0, x1, y1 = box; cx, cy, rx, ry = (x0 + x1) / 2, (y0 + y1) / 2, (x1 - x0) / 2, (y1 - y0) / 2
    for a in range(a0 + 8, a1, 16):
        r = math.radians(a); x, y = cx + rx * math.cos(r), cy + ry * math.sin(r); p.line([(x - 2, y), (x + 2, y)], c)

def a_baseball(p): ball(p, WHT); stitches(p, (-8, 2, 16, 34), -60, 60); stitches(p, (32, 2, 56, 34), 120, 240)
def a_softball(p): ball(p, YEL); stitches(p, (-8, 2, 16, 34), -60, 60); stitches(p, (32, 2, 56, 34), 120, 240)

def a_basketball(p):
    ball(p, ORG); p.line([(24, 2), (24, 34)], BLACK); p.line([(8, 18), (40, 18)], BLACK)
    p.arc((-2, 4, 18, 32), -70, 70, BLACK, 1); p.arc((30, 4, 50, 32), 110, 250, BLACK, 1)

def a_volleyball(p):
    ball(p, WHT); p.arc((8, 2, 40, 34), 0, 360, GREY, 1)
    p.arc((-6, -14, 30, 22), 10, 90, BLU, 3); p.arc((22, -2, 58, 34), 120, 210, YEL, 3); p.arc((4, 18, 40, 54), 230, 330, BLU, 3)

def a_american_football(p):
    p.ell((2, 6, 46, 30), BRN); p.line([(12, 18), (36, 18)], WHT)
    for x in range(16, 34, 4): p.line([(x, 15), (x, 21)], WHT)
    p.arc((6, 6, 16, 30), 120, 240, WHT, 2); p.arc((32, 6, 42, 30), 300, 60, WHT, 2)

def a_rugby_football(p):
    p.ell((2, 6, 46, 30), WHT)
    for x in (12, 36): p.arc((x - 6, 6, x + 6, 30), 270 if x > 24 else 90, 90 if x > 24 else 270, RED, 3)
    p.line([(20, 18), (28, 18)], DGREY)
    for x in range(20, 29, 3): p.line([(x, 16), (x, 20)], DGREY)

def a_tennis(p): ball(p, '#d4e83a'); p.arc((-8, -2, 18, 38), -60, 60, WHT, 2); p.arc((30, -2, 56, 38), 120, 240, WHT, 2)

def a_flying_disc(p):
    p.ell((2, 8, 46, 30), DBLU); p.ell((6, 10, 42, 24), TBLUE); p.ell((14, 12, 34, 20), SEA)
    for (x, y) in ((40, 6), (44, 10)): p.line([(x, y), (x + 3, y - 2)], GREY)

def a_bowling(p):
    p.ell((14, 2, 24, 12), WHT); p.ell((12, 12, 26, 34), WHT); p.rect((15, 10, 23, 14), WHT); p.rect((14, 12, 24, 14), RED); p.rect((14, 16, 24, 17), RED)
    oval(p, 33, 25, 10, 10, BLU); oval(p, 30, 21, 1, 1, BLACK); oval(p, 35, 20, 1, 1, BLACK); oval(p, 33, 25, 1, 1, BLACK)

def a_cricket_game(p):
    p.line([(10, 30), (34, 6)], TAN, 7); p.line([(36, 4), (42, -2)], DBRN, 3); p.line([(8, 32), (14, 26)], GOLD, 1)
    oval(p, 12, 10, 5, 5, RED); p.arc((7, 5, 17, 15), 300, 60, WHT, 1)

def a_field_hockey(p):
    p.line([(32, 2), (20, 28)], BRN, 3); p.line([(20, 28), (18, 32), (12, 32)], BRN, 3)
    oval(p, 34, 30, 4, 4, WHT)

def a_ice_hockey(p):
    p.line([(36, 0), (22, 28)], BRN, 3); p.line([(22, 28), (6, 30)], BRN, 4)
    p.ell((28, 26, 44, 34), BLACK); p.ell((28, 25, 44, 31), DGREY)

def a_lacrosse(p):
    p.line([(8, 34), (28, 10)], BRN, 3); p.ell((24, 0, 44, 18), WHT); p.ell((27, 3, 41, 15), BG)
    for x in (30, 34, 38): p.line([(x, 3), (x - 2, 15)], WHT)
    oval(p, 14, 12, 4, 4, ORG)

def a_ping_pong(p):
    oval(p, 18, 16, 13, 13, RED); p.rect((24, 24, 30, 30), BRN); p.line([(28, 28), (36, 35)], BRN, 5)
    oval(p, 38, 8, 5, 5, WHT)

def a_badminton(p):
    ring(p, (4, 0, 22, 20), DGREY, 2); p.line([(13, 20), (13, 34)], BLACK, 2)
    for x in range(8, 20, 3): p.line([(x, 2), (x, 18)], GREY)
    for y in range(4, 18, 3): p.line([(6, y), (20, y)], GREY)
    p.poly([(30, 8), (44, 2), (42, 18)], WHT); oval(p, 31, 15, 5, 5, RED)

def a_boxing_glove(p):
    p.ell((8, 4, 40, 30), RED); oval(p, 12, 18, 7, 9, RED); p.rect((18, 28, 36, 35), WHT); p.line([(18, 31), (36, 31)], GREY)
    oval(p, 18, 10, 3, 3, PINKA); p.line([(14, 14), (20, 24)], '#b81c2c', 2)

def a_martial_arts_uniform(p):
    p.poly([(14, 2), (34, 2), (44, 12), (38, 18), (34, 14), (34, 35), (14, 35), (14, 14), (10, 18), (4, 12)], WHT)
    p.poly([(18, 2), (24, 14), (30, 2)], BG); p.line([(18, 2), (28, 20)], GREY, 2); p.line([(30, 2), (24, 12)], GREY, 2)
    p.rect((14, 20, 34, 23), BLACK); ribbon_tails(p, 26, 23, BLACK, 8)

def a_goal_net(p):
    p.rect((4, 6, 44, 35), WHT); p.rect((7, 9, 41, 35), BG)
    for x in range(9, 41, 4): p.line([(x, 9), (x, 35)], GREY)
    for y in range(11, 35, 4): p.line([(7, y), (41, y)], GREY)
    p.rect((4, 6, 44, 8), WHT); p.rect((4, 6, 6, 35), WHT); p.rect((42, 6, 44, 35), WHT)

def a_flag_in_hole(p):
    p.ell((2, 24, 46, 35), GRN); p.ell((22, 28, 32, 32), BLACK); p.line([(26, 30), (26, 2)], WHT, 2)
    p.poly([(27, 2), (42, 7), (27, 12)], RED); oval(p, 12, 28, 2, 2, WHT)

def a_ice_skate(p):
    p.poly([(14, 2), (26, 2), (28, 18), (40, 20), (42, 26), (10, 26)], WHT); p.rect((14, 2, 26, 5), SEA)
    for y in (9, 13, 17): p.line([(18, y), (26, y)], SEA)
    p.line([(14, 28), (16, 26)], GREY); p.line([(38, 28), (36, 26)], GREY); p.line([(6, 30), (44, 30)], GREY, 2); p.line([(44, 30), (46, 27)], GREY, 2)

def a_fishing_pole(p):
    p.line([(4, 34), (36, 2)], BRN, 2); p.rect((10, 26, 14, 30), DGREY); p.line([(36, 2), (40, 16)], GREY)
    p.poly([(30, 22), (40, 18), (46, 24), (40, 30)], SEA); p.poly([(30, 22), (24, 18), (26, 24), (24, 30)], SEA); dot2(p, 41, 22, BLACK)

def a_diving_mask(p):
    p.rrect((4, 10, 40, 30), DGREY, 8); p.rrect((7, 13, 21, 26), ICE, 5); p.rrect((23, 13, 37, 26), ICE, 5)
    p.line([(42, 32), (42, 2), (46, 2)], YEL, 3); p.line([(38, 30), (42, 32)], YEL, 3)

def a_running_shirt(p):
    p.poly([(12, 2), (18, 2), (24, 8), (30, 2), (36, 2), (36, 12), (40, 18), (40, 35), (8, 35), (8, 18), (12, 12)], SEA)
    p.poly([(12, 2), (18, 2), (40, 30), (40, 35), (36, 35)], RED)

def a_skis(p):
    for dx in (0, 10):
        p.line([(6 + dx, 34), (30 + dx, 6)], RED, 4); p.line([(30 + dx, 6), (34 + dx, 3), (37 + dx, 4)], RED, 3)
        p.line([(17 + dx, 18), (23 + dx, 24)], BLACK, 3)

def a_sled(p):
    p.rect((6, 14, 40, 20), RED)
    for x in (12, 34): p.line([(x, 20), (x, 28)], GREY, 2)
    p.line([(2, 28), (40, 28)], GREY, 2); p.line([(40, 28), (44, 24), (44, 20)], GREY, 2)
    p.line([(6, 14), (2, 10)], BRN, 2)

def a_curling_stone(p):
    p.line([(18, 10), (18, 4), (32, 4)], RED, 4); p.rect((16, 10, 22, 14), RED)
    p.ell((4, 12, 44, 34), DGREY); p.ell((4, 12, 44, 28), GREY); p.rect((4, 22, 44, 24), RED)

def a_bullseye(p):
    for k, c in enumerate((RED, WHT, RED, WHT, RED)): oval(p, 22, 20, 15 - k * 3, 15 - k * 3, c)
    p.line([(22, 20), (42, 2)], BLACK, 2); p.poly([(40, 2), (46, 0), (44, 6)], BLU)


# games

def a_yo_yo(p):
    p.line([(24, 0), (24, 10)], DGREY); p.line([(22, 0), (26, 0)], DGREY)
    oval(p, 24, 22, 13, 13, BLU); oval(p, 24, 22, 8, 8, SEA); oval(p, 24, 22, 2, 2, DBLU)

def a_kite(p):
    p.poly([(28, 0), (44, 12), (28, 24), (14, 10)], RED); p.poly([(28, 0), (44, 12), (28, 12)], YEL); p.poly([(14, 10), (28, 12), (28, 24)], BLU)
    p.line([(28, 24), (20, 30), (24, 32), (14, 36)], DGREY)
    for (x, y) in ((22, 29), (18, 33)): p.poly([(x - 2, y - 2), (x + 2, y + 2), (x + 2, y - 2), (x - 2, y + 2)], RED)

def a_water_pistol(p):
    p.rrect((10, 8, 42, 18), GRN, 4); p.rect((4, 10, 12, 14), GRN); p.poly([(28, 16), (38, 16), (42, 32), (32, 32)], GRN)
    p.rect((24, 4, 34, 9), ORG); p.arc((20, 14, 30, 24), 0, 180, ORG, 2); oval(p, 2, 12, 1, 1, SEA)

def a_pool_8_ball(p): ball(p, BLACK); oval(p, 22, 15, 7, 7, WHT); glyph(p, '8', BLACK, (19, 10, 25, 20))

def a_crystal_ball(p):
    p.poly([(12, 34), (16, 26), (32, 26), (36, 34)], GOLD); oval(p, 24, 15, 14, 14, PUR); oval(p, 24, 15, 10, 10, '#b48ae8')
    oval(p, 19, 10, 3, 3, WHT); sparkle(p, 29, 18, 4, WHT)

def a_magic_wand(p):
    p.line([(6, 34), (28, 12)], BLACK, 3); p.line([(6, 34), (9, 31)], WHT, 3); sparkle(p, 34, 8, 8, YEL)
    sparkle(p, 20, 6, 3, YEL); sparkle(p, 42, 22, 3, YEL)

def a_video_game(p):
    p.rrect((4, 10, 44, 28), DGREY, 8); oval(p, 10, 26, 6, 6, DGREY); oval(p, 38, 26, 6, 6, DGREY)
    p.rect((10, 17, 18, 19), BLACK); p.rect((13, 14, 15, 22), BLACK)
    for (x, y, c) in ((34, 15, RED), (38, 19, BLU), (30, 19, GRN), (34, 23, YEL)): oval(p, x, y, 2, 2, c)

def a_joystick(p):
    p.rrect((6, 22, 42, 34), BLACK); p.line([(24, 24), (24, 8)], GREY, 3); oval(p, 24, 7, 6, 6, RED); oval(p, 22, 5, 2, 2, PINKA)
    oval(p, 36, 24, 3, 2, RED)

def a_slot_machine(p):
    p.rrect((6, 4, 38, 35), RED, 3); p.rect((10, 10, 34, 22), WHT)
    for x in (12, 20, 28): glyph(p, '7', RED, (x, 11, x + 5, 21))
    p.line([(40, 18), (44, 8)], GREY, 2); oval(p, 44, 7, 2, 2, BLACK); p.rect((14, 26, 30, 30), GOLD); p.rect((10, 4, 34, 7), YEL)

def a_game_die(p):
    p.poly([(4, 10), (24, 2), (44, 10), (24, 18)], WHT); p.poly([(4, 10), (24, 18), (24, 35), (4, 27)], SILVER); p.poly([(44, 10), (24, 18), (24, 35), (44, 27)], GREY)
    oval(p, 24, 10, 2, 1, RED)
    for (x, y) in ((9, 16), (14, 21), (19, 26)): oval(p, x, y, 1, 1, BLACK)
    for (x, y) in ((30, 19), (38, 17), (30, 28), (38, 26)): oval(p, x, y, 1, 1, BLACK)

def a_puzzle_piece(p):
    p.rect((8, 8, 36, 32), GRN); oval(p, 22, 6, 5, 5, GRN); oval(p, 38, 20, 5, 5, GRN); oval(p, 8, 20, 4, 4, BG)

def a_teddy_bear(p):
    for x in (14, 34): oval(p, x, 5, 4, 4, FUR); oval(p, x, 5, 2, 2, TAN)
    oval(p, 24, 24, 11, 11, FUR); oval(p, 24, 11, 10, 9, FUR); oval(p, 24, 14, 4, 3, TAN); dot2(p, 23, 12, BLACK)
    dot2(p, 20, 8, BLACK); dot2(p, 27, 8, BLACK); oval(p, 24, 26, 6, 6, TAN)
    for x in (12, 36): oval(p, x, 22, 4, 5, FUR)
    for x in (16, 32): oval(p, x, 32, 5, 4, FUR)

def a_pinata(p):
    p.rect((10, 12, 34, 24), PINKA)
    for (y, c) in ((14, YEL), (17, BLU), (20, GRN)): p.rect((10, y, 34, y + 1), c)
    p.rect((30, 2, 38, 14), PINKA); p.poly([(30, 2), (32, -2), (34, 2)], YEL); p.rect((36, 8, 42, 13), PINKA); dot2(p, 34, 6, BLACK)
    for x in (12, 18, 26, 32): p.rect((x, 24, x + 3, 34), PINKA)
    p.poly([(10, 14), (4, 22), (8, 22)], ORG)

def a_mirror_ball(p):
    p.line([(24, 0), (24, 4)], DGREY); ball(p, SILVER, 14)
    for y in range(6, 32, 4): p.line([(10, y), (38, y)], GREY)
    for x in range(12, 38, 4): p.line([(x, 4), (x, 32)], GREY)
    for (x, y) in ((18, 10), (22, 14), (30, 22)): p.rect((x, y, x + 2, y + 2), WHT)

def nest_doll(p, x, h, c):
    w = h // 3; oval(p, x, 35 - h + w, w, w, c); p.rect((x - w, 35 - h + w, x + w, 34), c); p.ell((x - w - 1, 35 - h // 2, x + w + 1, 35), c)
    oval(p, x, 35 - h + w, w - 2, w - 3, SKIN); dot2(p, x - 2, 35 - h + w - 1, BLACK); dot2(p, x + 1, 35 - h + w - 1, BLACK)
    oval(p, x, 35 - h // 3, w // 2, w // 2, YEL)

def a_nesting_dolls(p): nest_doll(p, 13, 30, RED); nest_doll(p, 34, 20, BLU)

def suit(text, c): return bare(text, c, 'sans', (8, 1, 39, 34))

a_spade_suit = suit('♠', BLACK)
a_heart_suit = suit('♥', RED)
a_diamond_suit = suit('♦', RED)
a_club_suit = suit('♣', BLACK)

def a_chess_pawn(p):
    oval(p, 24, 7, 6, 6, BLACK); p.rect((18, 13, 30, 15), BLACK); p.poly([(20, 15), (28, 15), (32, 28), (16, 28)], BLACK)
    p.rect((12, 28, 36, 34), BLACK); oval(p, 22, 5, 1, 2, DGREY)

def a_joker(p):
    p.rrect((8, 1, 40, 35), WHT, 3); p.rect((8, 1, 40, 1), GREY)
    p.poly([(14, 16), (12, 6), (20, 12), (24, 4), (28, 12), (36, 6), (34, 16)], RED)
    for (x, y, c) in ((12, 6, YEL), (24, 4, YEL), (36, 6, YEL)): oval(p, x, y, 2, 2, c)
    oval(p, 24, 22, 8, 8, SKIN); dot2(p, 21, 20, BLACK); dot2(p, 26, 20, BLACK); p.arc((19, 18, 29, 28), 30, 150, RED, 1)
    oval(p, 24, 24, 1, 1, RED); p.rect((14, 30, 34, 34), PUR)

def a_mahjong_red_dragon(p):
    p.rrect((10, 0, 38, 35), GRN, 4); p.rrect((10, 0, 38, 31), WHT, 4); glyph(p, '中', RED, (13, 4, 35, 27), 'cjk')

def a_flower_playing_cards(p):
    p.rect((4, 6, 24, 34), BLACK); p.rect((24, 2, 44, 30), WHT); p.rect((26, 4, 42, 28), RED)
    oval(p, 34, 14, 5, 5, WHT); oval(p, 34, 14, 2, 2, YEL); p.rect((26, 22, 42, 28), DGRN)
    p.rect((6, 8, 22, 32), RED); oval(p, 14, 18, 5, 5, PINKA)

def a_performing_arts(p):
    p.chord((2, 2, 26, 34), 180, 360, YEL); p.rect((2, 17, 26, 22), YEL); p.chord((2, 10, 26, 30), 0, 180, YEL)
    p.chord((22, 6, 46, 38), 180, 360, BLU); p.rect((22, 21, 46, 26), BLU); p.chord((22, 14, 46, 34), 0, 180, BLU)
    p.poly([(8, 12), (12, 10), (12, 14)], BLACK); p.poly([(20, 12), (16, 10), (16, 14)], BLACK); p.arc((7, 16, 21, 28), 20, 160, BLACK, 2)
    p.poly([(28, 16), (32, 18), (28, 18)], BLACK); p.poly([(40, 16), (36, 18), (40, 18)], BLACK); p.arc((27, 26, 41, 36), 200, 340, BLACK, 2)

def a_framed_picture(p):
    p.rect((3, 3, 45, 33), GOLD); p.rect((7, 7, 41, 29), SKY); p.rect((7, 22, 41, 29), GRN)
    peak(p, 10, 34, 22, 12, PUR, base=24); oval(p, 34, 12, 3, 3, YEL)

def a_artist_palette(p):
    p.ell((2, 4, 46, 34), TAN); oval(p, 30, 24, 5, 4, BG)
    for (x, y, c) in ((12, 14, RED), (20, 9, YEL), (30, 9, BLU), (38, 15, GRN), (12, 24, PUR)): oval(p, x, y, 3, 3, c)
    p.line([(36, 34), (46, 22)], BRN, 2)

def a_thread(p):
    p.rect((12, 2, 36, 6), TAN); p.rect((12, 30, 36, 34), TAN); p.rect((14, 6, 34, 30), RED)
    for y in range(8, 30, 3): p.line([(14, y), (34, y + 1)], '#b81c2c')
    p.line([(34, 18), (44, 26), (40, 34)], RED)

def a_sewing_needle(p):
    p.line([(6, 34), (40, 4)], SILVER, 3); ring(p, (36, 0, 44, 8), SILVER, 2)
    p.line([(40, 4), (44, 10), (30, 20), (20, 16), (10, 26)], RED)

def a_yarn(p):
    ball(p, PUR, 15)
    for d in (-9, -4, 1, 6, 11):
        h = (13 * 13 - d * d) ** 0.5; cx, cy = 24 + d * 0.707, 18 + d * 0.707
        p.line([(cx - h * 0.707, cy + h * 0.707), (cx + h * 0.707, cy - h * 0.707)], '#b48ae8')
    p.line([(10, 22), (26, 6)], '#b48ae8'); p.line([(24, 32), (30, 35), (46, 33)], PUR, 2)

def a_knot(p):
    p.line([(2, 20), (14, 14), (24, 22), (34, 14), (46, 20)], ORG, 4); ring(p, (14, 6, 34, 28), ORG, 4)
    p.line([(18, 24), (30, 12)], DORG, 2)


# ---- objects ------------------------------------------------------------------------------------------------------

def pie(p, box, a0, a1, c): p.d.pieslice(box, a0, a1, fill=rgb(c))


DENIM, KHAKI, LEATHER = '#4a72b0', '#8a9a5b', '#6b3f1f'


def shirt(p, c, x0=6, x1=42, y0=4, y1=34, sleeve=8):
    m = (x0 + x1) // 2
    p.poly([(x0 + 8, y0), (m - 5, y0), (m, y0 + 4), (m + 5, y0), (x1 - 8, y0), (x1, y0 + sleeve), (x1 - 5, y0 + sleeve + 5),
            (x1 - 8, y0 + sleeve + 2), (x1 - 8, y1), (x0 + 8, y1), (x0 + 8, y0 + sleeve + 2), (x0 + 5, y0 + sleeve + 5), (x0, y0 + sleeve)], c)

def lens_pair(p, fill, frame=BLACK, y0=12, y1=26, w=2):
    for (a, b) in ((4, 21), (27, 44)): p.ell((a, y0, b, y1), fill); ring(p, (a, y0, b, y1), frame, w)
    p.line([(21, y0 + 4), (27, y0 + 4)], frame, 2)

def o_glasses(p):
    lens_pair(p, ICE); p.line([(4, 16), (1, 10)], BLACK, 2); p.line([(44, 16), (47, 10)], BLACK, 2)

def o_sunglasses(p):
    p.rect((2, 11, 46, 13), BLACK)
    for (a, b) in ((4, 22), (26, 44)): p.chord((a, 2, b, 26), 0, 180, BLACK); p.line([(a + 4, 16), (a + 8, 14)], DGREY, 2)

def o_goggles(p):
    p.rect((0, 16, 48, 21), ORG); p.rrect((5, 10, 22, 27), SEA, 7); p.rrect((26, 10, 43, 27), SEA, 7)
    p.rrect((8, 13, 19, 24), ICE, 5); p.rrect((29, 13, 40, 24), ICE, 5)

def o_lab_coat(p):
    shirt(p, WHT, 4, 44, 2, 35, 10); p.poly([(18, 2), (24, 14), (30, 2)], SEA); p.line([(18, 2), (24, 20), (30, 2)], GREY, 2)
    p.line([(24, 20), (24, 35)], GREY); p.rect((28, 22, 34, 23), GREY); p.line([(30, 18), (30, 23)], BLU, 2)
    for y in (24, 30): oval(p, 21, y, 1, 1, GREY)

def o_safety_vest(p):
    p.poly([(10, 2), (18, 2), (18, 14), (24, 22), (30, 14), (30, 2), (38, 2), (42, 12), (42, 35), (6, 35), (6, 12)], ORG)
    for y in (22, 28): p.rect((6, y, 42, y + 2), YEL)
    p.rect((12, 2, 15, 35), YEL); p.rect((33, 2, 36, 35), YEL)

def o_necktie(p):
    p.poly([(18, 0), (30, 0), (27, 6), (21, 6)], BLU); p.poly([(21, 6), (27, 6), (32, 28), (24, 35), (16, 28)], BLU)
    for y in (10, 16, 22): p.line([(19, y + 4), (30, y - 1)], YEL, 2)

def o_t_shirt(p): shirt(p, TBLUE); p.ell((19, 2, 29, 8), BG); p.arc((18, 0, 30, 9), 0, 180, DBLU, 2)

def o_jeans(p):
    p.poly([(12, 0), (36, 0), (40, 35), (28, 35), (24, 12), (20, 35), (8, 35)], DENIM); p.rect((12, 0, 36, 4), DBLU)
    p.line([(24, 4), (24, 12)], DBLU); p.arc((14, 2, 22, 10), 0, 90, SKY, 1); p.arc((26, 2, 34, 10), 90, 180, SKY, 1)
    oval(p, 24, 2, 1, 1, GOLD)

def o_scarf(p):
    p.rrect((4, 4, 44, 14), RED, 4); p.rect((26, 12, 36, 32), RED)
    for y in (18, 24): p.rect((26, y, 36, y + 2), WHT)
    for x in range(26, 37, 3): p.line([(x, 32), (x, 35)], RED)
    for x in (12, 20): p.rect((x, 4, x + 2, 14), WHT)

def glove(p, x, c, cuff, left):
    p.rrect((x, 10, x + 14, 28), c, 4)
    for k in range(4): p.rrect((x + k * 4, 2 + abs(k - 1.5) * 2, x + k * 4 + 2, 14), c, 1)
    p.line([(x + 14, 22), (x + 19, 14)] if left else [(x, 22), (x - 5, 14)], c, 4)
    p.rect((x, 27, x + 14, 34), cuff)

def o_gloves(p): glove(p, 6, GRN, DGRN, True); glove(p, 30, GRN, DGRN, False)

def o_coat(p):
    shirt(p, BRN, 4, 44, 2, 35, 10); p.poly([(18, 2), (24, 12), (30, 2)], BG); p.poly([(18, 2), (14, 4), (22, 16), (24, 12)], FUR)
    p.poly([(30, 2), (34, 4), (26, 16), (24, 12)], FUR); p.line([(24, 12), (24, 35)], DBRN)
    for y in (18, 24, 30): oval(p, 27, y, 1, 1, BLACK)

def sock(p, x, c, top):
    p.rect((x, 2, x + 9, 24), c); p.ell((x, 18, x + 9, 28), c); p.ell((x - 8, 22, x + 9, 34), c); p.rect((x, 2, x + 9, 6), top)

def o_socks(p): sock(p, 14, RED, WHT); sock(p, 34, RED, WHT); p.rect((14, 10, 23, 12), WHT); p.rect((34, 10, 43, 12), WHT)

def o_dress(p):
    p.poly([(18, 0), (30, 0), (32, 14), (42, 35), (6, 35), (16, 14)], SEA); p.rect((16, 13, 32, 16), DBLU)
    p.line([(18, 0), (18, 4)], SEA, 2); p.chord((19, -4, 29, 6), 0, 180, BG)

def o_kimono(p):
    shirt(p, PINKA, 2, 46, 2, 35, 14); p.poly([(18, 2), (24, 16), (30, 2)], WHT); p.poly([(21, 2), (24, 12), (27, 2)], PINKD)
    p.rect((10, 18, 38, 24), RED); p.rect((10, 20, 38, 21), GOLD)
    for (x, y) in ((14, 30), (32, 10), (36, 30)): oval(p, x, y, 2, 2, WHT)

def o_sari(p):
    p.poly([(16, 4), (32, 4), (36, 35), (12, 35)], ORG); p.poly([(28, 4), (36, 4), (44, 34), (30, 34), (20, 14)], DORG)
    for y in (30, 33): p.line([(12, y), (36, y)], GOLD)
    p.line([(28, 4), (40, 34)], GOLD, 2); oval(p, 24, 3, 4, 2, SKIN)

def o_one_piece_swimsuit(p):
    p.poly([(14, 0), (18, 0), (24, 10), (30, 0), (34, 0), (34, 22), (28, 34), (20, 34), (14, 22)], SEA)
    for y in (16, 21): p.line([(15, y), (33, y)], DBLU, 2)

def o_briefs(p):
    p.poly([(4, 8), (44, 8), (42, 18), (28, 30), (20, 30), (6, 18)], BLU); p.rect((4, 8, 44, 12), WHT); p.line([(24, 14), (24, 24)], DBLU)

def o_shorts(p):
    p.poly([(8, 4), (40, 4), (44, 32), (28, 32), (24, 18), (20, 32), (4, 32)], TBLUE); p.rect((8, 4, 40, 8), DBLU)
    for x in (14, 20, 28, 34): p.line([(x, 4), (x, 8)], WHT)

def o_bikini(p):
    p.line([(4, 2), (44, 2)], PINKD); p.ell((8, 4, 22, 16), PINKD); p.ell((26, 4, 40, 16), PINKD); p.line([(8, 10), (2, 12)], PINKD)
    p.line([(40, 10), (46, 12)], PINKD); p.poly([(10, 22), (38, 22), (28, 34), (20, 34)], PINKD)
    for (x, y) in ((14, 10), (32, 10), (24, 26)): oval(p, x, y, 1, 1, WHT)

def o_woman_s_clothes(p):
    shirt(p, PUR, 4, 44, 4, 35, 8); p.ell((18, 0, 30, 10), BG); p.rect((10, 22, 38, 25), PINKA)
    for (x, y) in ((16, 15), (32, 15), (24, 30)): oval(p, x, y, 2, 2, PINKA)

def o_folding_hand_fan(p):
    pie(p, (2, 2, 46, 46), 200, 340, RED)
    for a in range(205, 340, 15):
        r = math.radians(a); p.line([(24, 24), (24 + 22 * math.cos(r), 24 + 22 * math.sin(r))], DORG)
    pie(p, (14, 14, 34, 34), 200, 340, BG); p.line([(24, 24), (24, 34)], BRN, 2); oval(p, 24, 24, 2, 2, GOLD)

def o_purse(p):
    p.arc((16, 2, 32, 18), 180, 360, GOLD, 2); p.chord((6, 4, 42, 40), 180, 360, PINKD); p.rect((6, 22, 42, 34), PINKD)
    p.rrect((6, 14, 42, 34), PINKD, 6); p.rect((8, 13, 40, 15), GOLD); oval(p, 22, 12, 2, 2, GOLD); oval(p, 26, 12, 2, 2, GOLD)

def o_handbag(p):
    p.arc((12, 0, 36, 24), 180, 360, BRN, 3); p.poly([(8, 12), (40, 12), (44, 34), (4, 34)], RED); p.rect((8, 12, 40, 16), '#b81c2c')
    p.rect((21, 15, 27, 19), GOLD)

def o_clutch_bag(p):
    p.rrect((4, 10, 44, 32), PUR, 3); p.poly([(4, 10), (44, 10), (24, 24)], '#6a3fa8'); p.rect((22, 21, 26, 25), GOLD)

def o_shopping_bags(p):
    for (x0, x1, c, h) in ((4, 26, ORG, YEL), (20, 44, TEAL, PINKA)):
        p.arc((x0 + 5, 2, x1 - 5, 18), 180, 360, DGREY, 2); p.rect((x0, 10, x1, 35), c); p.rect((x0 + 4, 18, x1 - 4, 22), h)

def o_backpack(p):
    p.arc((18, 0, 30, 10), 180, 360, DGREY, 2); p.rrect((10, 4, 38, 35), RED, 8); p.rrect((14, 20, 34, 33), '#b81c2c', 4)
    p.rect((14, 23, 34, 24), GOLD)

def o_thong_sandal(p):
    p.ell((8, 2, 40, 34), YEL); p.ell((11, 5, 37, 31), ORG); p.line([(24, 8), (14, 22)], BLU, 3); p.line([(24, 8), (34, 22)], BLU, 3)
    oval(p, 24, 8, 2, 2, BLU)

def shoe(p, c, sole, heel=False, toe=None):
    p.poly([(4, 18), (20, 14), (30, 8), (36, 8), (42, 16), (46, 26), (46, 30), (2, 30), (2, 22)], c)
    p.rect((2, 30, 46, 33), sole)
    if toe: p.chord((2, 16, 20, 34), 90, 270, toe)

def o_man_s_shoe(p):
    shoe(p, LEATHER, BLACK); p.line([(26, 12), (32, 18)], TAN); p.line([(24, 14), (30, 20)], TAN); oval(p, 12, 22, 4, 2, BRN)

def o_running_shoe(p):
    shoe(p, TBLUE, WHT); p.line([(8, 24), (20, 18), (34, 22)], WHT, 2); p.rect((36, 8, 42, 18), TBLUE)
    for x in (26, 30): p.line([(x, 11), (x + 3, 15)], WHT)

def o_hiking_boot(p):
    p.poly([(26, 0), (40, 0), (42, 18), (46, 26), (46, 30), (2, 30), (2, 22), (8, 18), (24, 16)], BRN); p.rect((2, 30, 46, 34), BLACK)
    for y in (4, 8, 12, 16): p.line([(26, y), (34, y + 2)], RED, 2)
    p.rect((26, 0, 40, 3), DBRN)

def o_flat_shoe(p):
    p.ell((2, 10, 46, 32), BLU); p.ell((12, 12, 40, 24), BG); p.rect((2, 28, 46, 32), DBLU); oval(p, 10, 16, 3, 2, YEL)

def o_high_heeled_shoe(p):
    p.poly([(2, 30), (10, 22), (20, 18), (32, 10), (40, 6), (46, 8), (46, 16), (40, 18), (38, 32), (34, 32), (34, 20), (20, 28), (8, 32)], RED)
    p.poly([(36, 8), (44, 8), (42, 12)], '#b81c2c')

def o_woman_s_sandal(p):
    p.poly([(2, 30), (32, 30), (36, 24), (46, 22), (46, 28), (40, 30), (40, 34), (36, 34), (36, 32), (2, 34)], TAN)
    for x in (10, 18): p.arc((x - 6, 18, x + 6, 34), 180, 360, PINKD, 3)
    p.arc((32, 14, 46, 30), 180, 360, PINKD, 3); oval(p, 14, 24, 2, 2, YEL)

def o_ballet_shoes(p):
    for x in (6, 26):
        p.ell((x, 6, x + 16, 34), PINKA); p.ell((x + 3, 12, x + 13, 26), PINKD)
    p.line([(14, 12), (8, 0)], PINKD, 2); p.line([(14, 12), (22, 2)], PINKD, 2); p.line([(34, 12), (30, 2)], PINKD, 2); p.line([(34, 12), (42, 0)], PINKD, 2)

def o_woman_s_boot(p):
    p.poly([(18, 0), (32, 0), (32, 22), (42, 26), (44, 32), (14, 32), (16, 24)], PUR); p.rect((14, 32, 44, 35), BLACK)
    p.rect((16, 24, 20, 35), BLACK); p.rect((18, 0, 32, 4), PINKA)

def o_hair_pick(p):
    p.rect((10, 2, 38, 12), BLACK)
    for x in range(12, 38, 4): p.rect((x, 12, x + 1, 35), BLACK)
    oval(p, 24, 7, 3, 3, RED)

def o_crown(p):
    p.poly([(4, 30), (4, 8), (14, 18), (24, 4), (34, 18), (44, 8), (44, 30)], GOLD); p.rect((4, 26, 44, 33), GOLD)
    p.rect((4, 25, 44, 26), ORG)
    for (x, c) in ((12, RED), (24, BLU), (36, GRN)): oval(p, x, 29, 2, 2, c)
    for (x, y) in ((4, 8), (24, 4), (44, 8)): oval(p, x, y, 2, 2, RED)

def o_woman_s_hat(p):
    p.ell((0, 20, 48, 34), PINKA); p.chord((12, 4, 36, 40), 180, 360, PINKA); p.rect((12, 17, 36, 21), PUR)
    oval(p, 33, 18, 4, 4, WHT); oval(p, 33, 18, 1, 1, YEL)

def o_top_hat(p): p.rect((12, 2, 36, 28), BLACK); p.rrect((2, 26, 46, 33), BLACK, 3); p.rect((12, 20, 36, 25), RED)

def o_graduation_cap(p):
    p.chord((10, 6, 38, 34), 0, 180, BLACK); p.poly([(24, 4), (46, 12), (24, 20), (2, 12)], BLACK); p.poly([(24, 6), (40, 12), (24, 18), (8, 12)], DGREY)
    p.line([(24, 12), (40, 18), (40, 28)], YEL, 1); p.rect((38, 28, 42, 34), YEL)

def o_billed_cap(p):
    p.chord((6, 4, 38, 36), 180, 360, TBLUE); p.rect((6, 19, 38, 21), TBLUE); p.ell((24, 16, 47, 26), DBLU); oval(p, 22, 5, 2, 2, DBLU)
    p.line([(22, 6), (22, 20)], DBLU)

def o_military_helmet(p):
    p.chord((4, 4, 44, 44), 180, 360, OLIVE); p.rrect((0, 22, 48, 28), OLIVE, 3); p.line([(8, 16), (40, 16)], KHAKI, 2)
    for x in (14, 24, 34): oval(p, x, 10, 1, 1, KHAKI)

def o_rescue_worker_s_helmet(p):
    p.chord((6, 4, 42, 44), 180, 360, WHT); p.rrect((2, 22, 46, 28), WHT, 3); p.rect((21, 8, 27, 20), RED); p.rect((18, 11, 30, 17), RED)
    p.line([(2, 25), (46, 25)], GREY)

def o_prayer_beads(p):
    for k in range(18):
        a = math.radians(k * 20 - 90); oval(p, 24 + 12 * math.cos(a), 14 + 11 * math.sin(a), 2, 2, BRN)
    p.line([(24, 25), (24, 29)], RED, 2); p.poly([(21, 29), (27, 29), (29, 35), (19, 35)], RED)

def o_lipstick(p):
    p.poly([(18, 2), (30, 8), (30, 16), (18, 16)], RED); p.rect((16, 16, 32, 20), GOLD); p.rect((14, 20, 34, 35), BLACK)
    p.rect((14, 20, 34, 22), GOLD)

def o_ring(p):
    ring(p, (10, 12, 38, 35), GOLD, 4); p.poly([(18, 6), (30, 6), (33, 10), (24, 18), (15, 10)], ICE); p.poly([(18, 6), (24, 6), (21, 10), (15, 10)], WHT)
    p.rect((20, 14, 28, 16), GOLD)

def o_gem_stone(p):
    p.poly([(12, 4), (36, 4), (46, 14), (24, 34), (2, 14)], TBLUE); p.poly([(12, 4), (36, 4), (32, 14), (16, 14)], SEA)
    p.poly([(2, 14), (16, 14), (24, 34)], DBLU); p.poly([(32, 14), (46, 14), (24, 34)], DBLU)


# sound

def speaker(p, c=GREY):
    p.rect((4, 12, 14, 24), c); p.poly([(14, 12), (24, 3), (24, 33), (14, 24)], c)

def waves(p, n, c=BLACK):
    for k in range(n): p.arc((16 - k * 5, 8 - k * 5, 32 + k * 5, 28 + k * 5), -45, 45, c, 2)

def o_muted_speaker(p): speaker(p); p.line([(30, 10), (44, 26)], RED, 3); p.line([(44, 10), (30, 26)], RED, 3)
def o_speaker_low_volume(p): speaker(p); oval(p, 31, 18, 2, 2, BLACK)
def o_speaker_medium_volume(p): speaker(p); waves(p, 1, BLACK)
def o_speaker_high_volume(p): speaker(p); waves(p, 3, BLACK)

def o_loudspeaker(p):
    p.poly([(4, 14), (14, 14), (40, 2), (40, 34), (14, 22), (4, 22)], GREY); p.ell((36, 2, 44, 34), DGREY)
    p.rect((10, 22, 16, 32), DGREY)

def o_megaphone(p):
    p.poly([(6, 14), (36, 2), (36, 34), (6, 22)], RED); p.ell((32, 2, 40, 34), '#b81c2c'); p.rect((2, 13, 8, 23), WHT)
    p.rect((14, 22, 18, 32), DGREY)

def o_postal_horn(p):
    ring(p, (6, 6, 30, 30), GOLD, 3); p.line([(18, 6), (40, 10)], GOLD, 3); p.poly([(38, 4), (46, 0), (46, 22), (38, 16)], GOLD)
    p.line([(2, 18), (8, 18)], GOLD, 2)

def bell_shape(p, c=GOLD):
    oval(p, 24, 3, 2, 2, c); p.chord((10, 4, 38, 40), 180, 360, c); p.poly([(10, 22), (38, 22), (44, 30), (4, 30)], c)
    oval(p, 24, 32, 3, 3, ORG); oval(p, 17, 12, 2, 4, YEL)

def o_bell(p): bell_shape(p)
def o_bell_with_slash(p): bell_shape(p); p.line([(6, 2), (42, 34)], RED, 3)


# music

def note(p, x, y, c=BLACK, flag=True):
    p.ell((x - 4, y - 3, x + 2, y + 2), c); p.line([(x + 1, y), (x + 1, y - 14)], c, 2)
    if flag: p.line([(x + 1, y - 14), (x + 6, y - 9), (x + 5, y - 5)], c, 2)

def o_musical_score(p):
    p.rect((2, 2, 46, 34), WHT)
    for y in range(8, 30, 5): p.line([(4, y), (44, y)], GREY)
    p.line([(10, 4), (10, 30)], BLACK, 2)
    note(p, 22, 23, BLACK); note(p, 34, 18, BLACK)

o_musical_note = bare('♪', BLACK, 'sans', (12, 2, 36, 34))
o_musical_notes = bare('♫', BLACK, 'sans', (8, 2, 40, 34))

def o_studio_microphone(p):
    p.rrect((16, 0, 32, 20), GREY, 8)
    for y in (5, 9, 13): p.line([(18, y), (30, y)], DGREY)
    p.arc((10, 4, 38, 26), 0, 180, DGREY, 2); p.line([(24, 26), (24, 32)], DGREY, 2); p.rect((14, 32, 34, 35), DGREY)

def o_level_slider(p):
    p.rrect((4, 2, 44, 34), DGREY, 3)
    for (x, y) in ((14, 22), (24, 12), (34, 18)): p.line([(x, 6), (x, 30)], BLACK, 2); p.rect((x - 4, y - 2, x + 4, y + 2), ORG)

def o_control_knobs(p):
    p.rrect((2, 8, 46, 30), DGREY, 3)
    for (x, a) in ((10, 30), (24, 150), (38, 270)):
        oval(p, x, 19, 6, 6, GREY); r = math.radians(a); p.line([(x, 19), (x + 5 * math.cos(r), 19 - 5 * math.sin(r))], ORG, 2)

def o_microphone(p):
    p.line([(30, 14), (12, 34)], BLACK, 5); oval(p, 33, 10, 9, 9, GREY)
    p.line([(26, 4), (40, 16)], DGREY)

def o_headphone(p):
    p.arc((6, 2, 42, 38), 180, 360, BLACK, 4); p.rrect((2, 18, 12, 33), RED, 3); p.rrect((36, 18, 46, 33), RED, 3)
    p.rect((6, 18, 8, 33), BLACK); p.rect((40, 18, 42, 33), BLACK)

def o_radio(p):
    p.line([(10, 10), (34, 0)], GREY, 2); p.rrect((2, 10, 46, 34), ORG, 4); oval(p, 15, 22, 8, 8, DGREY)
    for y in (17, 21, 25): p.line([(9, y), (21, y)], GREY)
    p.rect((28, 15, 42, 21), CREAM); p.line([(34, 15), (34, 21)], RED); oval(p, 31, 28, 2, 2, BLACK); oval(p, 39, 28, 2, 2, BLACK)

def o_saxophone(p):
    p.line([(24, 2), (16, 6)], DGREY, 2); p.line([(26, 4), (28, 26)], GOLD, 5); p.arc((16, 18, 34, 34), 0, 180, GOLD, 5)
    p.poly([(16, 26), (10, 12), (20, 12), (20, 26)], GOLD); p.ell((9, 9, 21, 14), ORG)
    for y in (10, 16, 22): oval(p, 28, y, 1, 1, ORG)

def o_trumpet(p):
    p.rect((4, 16, 34, 19), GOLD); p.poly([(32, 17), (46, 6), (46, 30)], GOLD); p.ell((42, 6, 47, 30), ORG)
    p.arc((10, 14, 30, 26), 0, 180, GOLD, 3)
    for x in (16, 20, 24): p.rect((x, 10, x + 2, 16), GOLD)
    p.rect((2, 15, 5, 20), DGREY)

def o_trombone(p):
    p.rect((2, 12, 34, 14), GOLD); p.rect((2, 22, 34, 24), GOLD); p.arc((-2, 12, 8, 24), 90, 270, GOLD, 2)
    p.arc((28, 12, 38, 24), 270, 90, GOLD, 2); p.poly([(34, 22), (46, 14), (46, 34)], GOLD); p.ell((43, 14, 47, 34), ORG)
    p.rect((14, 10, 16, 26), DGREY)

def o_accordion(p):
    p.rect((2, 6, 12, 32), RED); p.rect((36, 6, 46, 32), RED)
    for k in range(6): p.poly([(12 + k * 4, 8), (14 + k * 4, 4), (16 + k * 4, 8), (16 + k * 4, 30), (14 + k * 4, 34), (12 + k * 4, 30)], (DGREY, GREY)[k % 2])
    for y in range(9, 30, 4): p.rect((4, y, 10, y + 1), WHT)
    for y in range(10, 30, 5): oval(p, 41, y, 1, 1, WHT)

def o_guitar(p):
    p.line([(26, 18), (44, 0)], BRN, 3); p.rect((42, 0, 47, 4), DBRN); oval(p, 14, 26, 10, 9, ORG); oval(p, 24, 18, 8, 7, ORG)
    oval(p, 18, 22, 3, 3, DBRN); p.line([(10, 30), (16, 24)], DBRN, 2)

def o_musical_keyboard(p):
    p.rect((2, 8, 46, 32), WHT); p.rect((2, 6, 46, 10), BLACK)
    for x in range(8, 46, 6): p.line([(x, 10), (x, 32)], GREY)
    for x in (6, 12, 24, 30, 36): p.rect((x, 10, x + 3, 22), BLACK)

def o_violin(p):
    p.line([(28, 14), (42, 0)], DBRN, 3); oval(p, 14, 26, 9, 8, BRN); oval(p, 24, 16, 8, 7, BRN); p.ell((16, 20, 20, 24), DBRN)
    p.line([(12, 28), (32, 8)], BLACK); p.line([(2, 10), (40, 34)], TAN, 1); p.rect((44, 0, 47, 3), DBRN)

def o_banjo(p):
    p.line([(24, 20), (44, 0)], BRN, 3); oval(p, 16, 24, 11, 11, GREY); oval(p, 16, 24, 9, 9, CREAM); p.line([(10, 30), (26, 14)], DGREY)

def drum_body(p, c, x0=6, x1=42, y0=10, y1=32):
    p.rect((x0, y0 + 4, x1, y1), c); p.ell((x0, y1 - 4, x1, y1 + 4), c); p.ell((x0, y0, x1, y0 + 8), CREAM)
    for k in range(5): x = x0 + 4 + k * (x1 - x0 - 8) // 4; p.line([(x, y0 + 6), (x + 3, y1 + 2)], WHT)

def o_drum(p):
    drum_body(p, RED); p.line([(26, 12), (40, 0)], BRN, 2); p.line([(22, 12), (8, 0)], BRN, 2); oval(p, 40, 0, 1, 1, TAN); oval(p, 8, 0, 1, 1, TAN)

def o_long_drum(p):
    p.rect((14, 2, 34, 34), BRN); p.ell((10, 0, 38, 6), CREAM); p.ell((10, 30, 38, 36), CREAM)
    for y in (4, 31): p.line([(10, y), (38, y)], BLACK)
    for x in (18, 24, 30): p.line([(x, 4), (x - 2, 31)], TAN)

def o_maracas(p):
    for (x, a, c) in ((16, 1, RED), (32, -1, YEL)):
        p.line([(x, 22), (x - a * 6, 35)], BRN, 3); oval(p, x, 12, 8, 11, c)
        for (dx, dy) in ((-3, 8), (2, 14), (3, 6)): oval(p, x + dx, dy, 1, 1, GRN)

def o_flute(p):
    p.line([(2, 32), (46, 4)], SILVER, 4)
    for k in range(5): x = 14 + k * 6; oval(p, x, 32 - (x - 2) * 28 // 44, 1, 1, BLACK)

def o_harp(p):
    p.line([(10, 34), (10, 4)], BRN, 3); p.line([(10, 4), (24, 2), (40, 10), (40, 34)], GOLD, 3); p.line([(10, 34), (40, 34)], BRN, 3)
    for x in range(14, 40, 4): p.line([(x, 4 + (x - 10) // 3), (x, 33)], CREAM)
# phone and computer

SCREEN, PAPER, MONEY = '#2a3a5a', '#f4f0e4', '#8fcf8a'


def arrow_to(p, x0, y0, x1, y1, c, w=3, head=5):
    a = math.atan2(y1 - y0, x1 - x0); p.line([(x0, y0), (x1 - head * math.cos(a), y1 - head * math.sin(a))], c, w)
    p.poly([(x1, y1), (x1 - head * 2 * math.cos(a) + head * math.sin(a), y1 - head * 2 * math.sin(a) - head * math.cos(a)),
            (x1 - head * 2 * math.cos(a) - head * math.sin(a), y1 - head * 2 * math.sin(a) + head * math.cos(a))], c)

def phone(p, x0=14, x1=34):
    p.rrect((x0, 0, x1, 35), BLACK, 4); p.rect((x0 + 2, 4, x1 - 2, 29), SKY); oval(p, (x0 + x1) // 2, 32, 1, 1, DGREY)
    for k in range(3): p.rect((x0 + 4 + k * 5, 8, x0 + 7 + k * 5, 11), (RED, YEL, GRN)[k])

def o_mobile_phone(p): phone(p)
def o_mobile_phone_with_arrow(p): phone(p, 22, 42); arrow_to(p, 2, 18, 20, 18, BLU)

def receiver(p, c, x0=6, x1=42, y=4):
    p.rrect((x0, y, x1, y + 6), c, 3); p.rrect((x0, y, x0 + 8, y + 12), c, 3); p.rrect((x1 - 8, y, x1, y + 12), c, 3)

def o_telephone(p):
    receiver(p, RED, 4, 44, 2); p.poly([(12, 16), (36, 16), (44, 34), (4, 34)], RED); p.rect((16, 10, 32, 16), RED)
    oval(p, 24, 25, 6, 6, CREAM); oval(p, 24, 25, 2, 2, RED)

def o_telephone_receiver(p):
    p.line([(10, 8), (14, 22), (26, 30), (38, 32)], BLACK, 6); p.rrect((4, 2, 14, 12), BLACK, 3); p.rrect((34, 26, 46, 35), BLACK, 3)

def o_pager(p):
    p.rrect((4, 6, 44, 30), DGREY, 4); p.rect((8, 10, 32, 20), LGRN); p.line([(10, 14), (28, 14)], DGRN); p.line([(10, 17), (22, 17)], DGRN)
    for x in (12, 20, 28): p.rect((x - 2, 23, x + 2, 26), GREY)
    p.rect((36, 10, 40, 26), GREY)

def o_fax_machine(p):
    p.rect((10, 0, 34, 10), WHT); p.line([(14, 4), (30, 4)], GREY); p.line([(14, 7), (26, 7)], GREY)
    p.rrect((2, 10, 46, 34), GREY, 3); p.rect((6, 14, 22, 24), DGREY); p.rect((6, 15, 22, 18), LGRN)
    receiver(p, DGREY, 26, 44, 13)
    for x in (28, 34, 40): p.rect((x, 26, x + 3, 29), WHT)

def battery(p, fill, n):
    p.rect((44, 12, 47, 24), DGREY); p.rrect((2, 6, 44, 30), DGREY, 3); p.rect((5, 9, 41, 27), WHT)
    for k in range(n): p.rect((7 + k * 9, 11, 13 + k * 9, 25), fill)

def o_battery(p): battery(p, GRN, 4)
def o_low_battery(p): battery(p, RED, 1)

def o_electric_plug(p):
    p.line([(2, 34), (10, 24), (16, 26)], BLACK, 3); p.rrect((14, 12, 32, 34), DGREY, 4); p.rect((18, 6, 30, 14), DGREY)
    p.rect((20, 0, 22, 6), SILVER); p.rect((26, 0, 28, 6), SILVER)

def o_laptop(p):
    p.rrect((8, 2, 40, 24), DGREY, 2); p.rect((11, 5, 37, 21), SKY); p.poly([(8, 24), (40, 24), (46, 32), (2, 32)], GREY)
    p.rect((18, 28, 30, 30), DGREY)

def o_desktop_computer(p):
    p.rrect((4, 0, 44, 26), DGREY, 2); p.rect((7, 3, 41, 23), SKY); p.rect((20, 26, 28, 31), GREY); p.rect((12, 31, 36, 34), GREY)

def o_printer(p):
    p.rect((12, 0, 36, 10), WHT); p.rrect((2, 8, 46, 28), GREY, 3); p.rect((10, 22, 38, 35), WHT)
    for y in (26, 30): p.line([(14, y), (34, y)], GREY)
    oval(p, 40, 13, 1, 1, GRN)

def o_keyboard(p):
    p.rrect((0, 8, 47, 30), GREY, 3)
    for y in (11, 16, 21):
        for x in range(3, 44, 5): p.rect((x, y, x + 3, y + 3), WHT)
    p.rect((12, 26, 36, 28), WHT)

def o_computer_mouse(p):
    p.line([(24, 8), (24, 2), (40, 2)], DGREY, 2); p.rrect((12, 8, 36, 35), WHT, 11); p.line([(24, 8), (24, 20)], GREY)
    p.line([(12, 20), (36, 20)], GREY); p.rect((23, 12, 25, 16), DGREY)

def o_trackball(p):
    p.rrect((2, 14, 46, 34), DGREY, 6); oval(p, 24, 16, 13, 13, RED); oval(p, 19, 11, 3, 3, PINKA)

def disk(p, c, label):
    p.rect((4, 2, 44, 34), c); p.rect((14, 2, 34, 12), SILVER); p.rect((28, 4, 31, 10), c); p.rect((10, 18, 38, 34), label)

def o_computer_disk(p):
    p.rrect((6, 2, 42, 34), BLACK, 3); oval(p, 24, 18, 6, 6, DGREY); p.rect((22, 26, 26, 34), SILVER); oval(p, 24, 18, 2, 2, SILVER)

def o_floppy_disk(p): disk(p, TBLUE, WHT); p.line([(14, 23), (34, 23)], GREY); p.line([(14, 28), (30, 28)], GREY)

def cd(p, shine):
    oval(p, 24, 18, 17, 17, SILVER); pie(p, (7, 1, 41, 35), 200, 250, shine); pie(p, (7, 1, 41, 35), 20, 70, shine)
    oval(p, 24, 18, 5, 5, WHT); oval(p, 24, 18, 2, 2, BG)

def o_optical_disk(p): cd(p, SKY)
def o_dvd(p): cd(p, GOLD)

def o_abacus(p):
    p.rect((4, 2, 44, 34), BRN); p.rect((8, 6, 40, 30), BG)
    for (k, y) in enumerate(range(9, 30, 5)):
        p.line([(8, y), (40, y)], DBRN)
        for j in range(4): oval(p, 11 + j * 4 + (k % 3) * 6, y, 2, 2, (RED, YEL, BLU, GRN, PUR)[k])

def o_movie_camera(p):
    oval(p, 14, 7, 7, 7, DGREY); oval(p, 30, 7, 7, 7, DGREY); oval(p, 14, 7, 2, 2, GREY); oval(p, 30, 7, 2, 2, GREY)
    p.rrect((6, 14, 34, 32), BLACK, 3); p.poly([(34, 20), (46, 14), (46, 32), (34, 26)], DGREY)

def o_film_frames(p):
    p.rect((0, 6, 47, 30), BLACK)
    for x in range(2, 47, 5): p.rect((x, 8, x + 2, 10), WHT); p.rect((x, 26, x + 2, 28), WHT)
    for x in (3, 19, 35): p.rect((x, 12, x + 11, 24), SKY)
    peak(p, 3, 14, 9, 15, GRN, base=24); oval(p, 25, 17, 3, 3, YEL); p.rect((19, 21, 30, 24), SEA); cloud_at(p, 40, 16, 0.4)

def o_film_projector(p):
    oval(p, 14, 8, 7, 7, DGREY); oval(p, 30, 8, 7, 7, DGREY); p.rrect((6, 14, 38, 30), GREY, 3); p.rect((38, 18, 46, 26), DGREY)
    p.rect((10, 30, 14, 35), DGREY); p.rect((30, 30, 34, 35), DGREY); oval(p, 14, 8, 2, 2, GREY); oval(p, 30, 8, 2, 2, GREY)

def o_clapper_board(p):
    p.rect((4, 14, 44, 34), BLACK); p.poly([(4, 12), (40, 2), (42, 8), (6, 18)], BLACK)
    for k in range(4): x = 8 + k * 9; p.poly([(x, 10 - k * 2), (x + 4, 9 - k * 2), (x + 6, 14 - k * 2), (x + 2, 15 - k * 2)], WHT)
    for y in (20, 26): p.line([(8, y), (40, y)], WHT)

def o_television(p):
    p.line([(18, 0), (24, 6), (32, 0)], DGREY, 2); p.rrect((2, 6, 46, 32), BRN, 3); p.rect((6, 10, 34, 28), SKY)
    oval(p, 40, 14, 2, 2, DGREY); oval(p, 40, 21, 2, 2, DGREY); p.rect((8, 32, 12, 35), BRN); p.rect((36, 32, 40, 35), BRN)

def camera_body(p, c=DGREY):
    p.rect((12, 4, 22, 9), c); p.rrect((2, 8, 46, 32), c, 4); oval(p, 24, 20, 10, 10, BLACK); oval(p, 24, 20, 6, 6, SEA)
    oval(p, 22, 18, 2, 2, WHT); p.rect((36, 11, 42, 14), GREY)

def o_camera(p): camera_body(p)
def o_camera_with_flash(p): camera_body(p); burst(p, 9, 3, 8, YEL, 8, 2, 2)

def o_video_camera(p):
    p.rrect((2, 10, 32, 30), DGREY, 4); p.poly([(32, 16), (46, 10), (46, 30), (32, 24)], DGREY); p.rect((8, 4, 20, 10), DGREY)
    oval(p, 10, 20, 4, 4, RED)

def o_videocassette(p):
    p.rect((2, 6, 46, 32), BLACK); p.rect((10, 10, 38, 22), WHT); oval(p, 17, 16, 4, 4, DGREY); oval(p, 31, 16, 4, 4, DGREY)
    p.rect((14, 26, 34, 32), DGREY)

def magnifier(p, left):
    x, hx = (18, 40) if left else (30, 8)
    p.line([(x, 14), (hx, 32)], BLACK, 5); oval(p, x, 14, 12, 12, DGREY); oval(p, x, 14, 9, 9, ICE); oval(p, x - 3, 10, 3, 3, WHT)

def o_magnifying_glass_tilted_left(p): magnifier(p, True)
def o_magnifying_glass_tilted_right(p): magnifier(p, False)


# light and video

def flame(p, x, y, s=1.0):
    p.ell((x - 4 * s, y - 2 * s, x + 4 * s, y + 6 * s), ORG); p.poly([(x - 4 * s, y + 2 * s), (x, y - 10 * s), (x + 4 * s, y + 2 * s)], ORG)
    p.ell((x - 2 * s, y + 1 * s, x + 2 * s, y + 5 * s), YEL)

def o_candle(p):
    flame(p, 24, 8); p.line([(24, 13), (24, 16)], BLACK); p.rect((16, 16, 32, 35), CREAM); p.ell((16, 14, 32, 19), WHT)
    p.rect((26, 18, 28, 26), WHT)

def o_light_bulb(p):
    oval(p, 24, 13, 13, 13, YEL); p.rect((18, 22, 30, 28), YEL); p.rect((18, 26, 30, 34), GREY)
    for y in (28, 31): p.line([(18, y), (30, y)], DGREY)
    p.line([(20, 20), (22, 12), (26, 12), (28, 20)], ORG); oval(p, 18, 8, 3, 3, WHT)

def o_flashlight(p):
    p.poly([(26, 14), (46, 2), (46, 34), (26, 22)], '#fff2a8'); p.rect((4, 13, 20, 23), DGREY); p.poly([(20, 10), (28, 10), (28, 26), (20, 26)], GREY)
    p.rect((10, 15, 14, 17), RED)

def o_red_paper_lantern(p):
    p.rect((20, 0, 28, 4), BLACK); oval(p, 24, 17, 16, 13, RED); p.rect((20, 29, 28, 33), BLACK); p.line([(24, 33), (24, 35)], GOLD)
    for x in (16, 24, 32): p.arc((x - 9 + (x - 24) // 2, 4, x + 9 + (x - 24) // 2, 30), 90 if x > 24 else 270, 270 if x > 24 else 90, '#b81c2c', 1) if x != 24 else p.line([(24, 4), (24, 30)], '#b81c2c')
    glyph(p, '祭', GOLD, (17, 10, 31, 25), 'cjk')

def o_diya_lamp(p):
    flame(p, 34, 10, 1.2); p.chord((4, 4, 44, 36), 0, 180, ORG); p.poly([(36, 20), (46, 18), (40, 24)], ORG)
    for x in (12, 20, 28): oval(p, x, 26, 2, 2, YEL)
    p.line([(4, 20), (44, 20)], DORG, 2)


# books and paper

def book(p, cover, pages=PAPER, x0=8, x1=40, y0=2, y1=34):
    p.rect((x0 + 3, y0 + 2, x1, y1), pages); p.rect((x0, y0, x1 - 3, y1 - 2), cover); p.rect((x0, y0, x0 + 3, y1 - 2), BLACK)

def o_notebook_with_decorative_cover(p):
    book(p, GOLD); p.rect((14, 6, 34, 28), CREAM); petals(p, 24, 17, 6, 5, 3, PINKD); oval(p, 24, 17, 2, 2, YEL)

def o_closed_book(p): book(p, RED); p.rect((16, 8, 32, 12), GOLD)
def o_green_book(p): book(p, GRN); p.rect((16, 8, 32, 12), GOLD)
def o_blue_book(p): book(p, TBLUE); p.rect((16, 8, 32, 12), GOLD)
def o_orange_book(p): book(p, ORG); p.rect((16, 8, 32, 12), DBRN)

def o_open_book(p):
    p.poly([(2, 6), (24, 10), (46, 6), (46, 32), (24, 34), (2, 32)], TBLUE); p.poly([(4, 4), (23, 8), (23, 30), (4, 28)], WHT)
    p.poly([(25, 8), (44, 4), (44, 28), (25, 30)], WHT)
    for y in (12, 16, 20, 24): p.line([(7, y - 3), (20, y)], GREY); p.line([(28, y), (41, y - 3)], GREY)

def o_books(p):
    for (y, c, x0) in ((26, RED, 4), (18, GRN, 8), (10, TBLUE, 2), (2, ORG, 6)):
        p.rect((x0, y, x0 + 38, y + 7), c); p.rect((x0 + 34, y + 1, x0 + 38, y + 6), PAPER)

def o_notebook(p):
    p.rect((8, 2, 40, 34), YEL)
    p.rect((12, 2, 40, 34), CREAM)
    for y in range(8, 32, 5): p.line([(14, y), (38, y)], SKY)
    for y in range(5, 34, 5): p.rect((6, y, 10, y + 1), DGREY)

def o_ledger(p):
    p.rect((4, 4, 44, 32), YEL); p.rect((6, 6, 42, 30), WHT)
    for y in range(10, 30, 5): p.line([(6, y), (42, y)], SKY)
    p.line([(24, 6), (24, 30)], GREY); p.line([(12, 6), (12, 30)], RED)

def page(p, c=WHT, x0=10, x1=38, curl=True):
    p.rect((x0, 2, x1, 34), c)
    if curl: p.poly([(x1 - 8, 34), (x1, 26), (x1, 34)], BG); p.poly([(x1 - 8, 34), (x1, 26), (x1 - 8, 26)], GREY)
    for y in range(8, 28, 4): p.line([(x0 + 4, y), (x1 - 4, y)], GREY)

def o_page_with_curl(p): page(p)
def o_page_facing_up(p): page(p, WHT, 10, 38, False); p.poly([(30, 2), (38, 2), (38, 10)], BG); p.poly([(30, 2), (30, 10), (38, 10)], GREY)

def o_scroll(p):
    p.rect((10, 6, 36, 30), CREAM); p.ell((4, 2, 16, 10), TAN); p.ell((30, 26, 42, 34), TAN); p.rect((10, 2, 38, 6), CREAM)
    for y in range(11, 26, 4): p.line([(14, y), (32, y)], BRN)

def o_newspaper(p):
    p.rect((4, 2, 44, 34), WHT); p.rect((8, 5, 40, 9), BLACK); p.rect((8, 12, 22, 24), GREY)
    for y in range(13, 32, 3): p.line([(26, y), (40, y)], DGREY)
    for y in (27, 30): p.line([(8, y), (22, y)], DGREY)

def o_rolled_up_newspaper(p):
    p.poly([(4, 20), (36, 4), (44, 14), (12, 30)], WHT); p.ell((34, 2, 46, 16), GREY); p.ell((37, 5, 43, 13), WHT)
    for k in range(3): p.line([(8 + k * 8, 22 - k * 4), (14 + k * 8, 26 - k * 4)], DGREY)
    p.line([(18, 12), (24, 22)], RED, 3)

def o_bookmark_tabs(p):
    for (x, c) in ((10, RED), (18, YEL), (26, GRN), (34, BLU)): p.rect((x, 2, x + 5, 12), c)
    p.rect((6, 8, 42, 34), WHT)
    for y in range(14, 32, 4): p.line([(10, y), (38, y)], GREY)

def o_bookmark(p): p.poly([(16, 0), (32, 0), (32, 34), (24, 26), (16, 34)], RED); oval(p, 24, 8, 3, 3, GOLD)

def o_label(p):
    p.poly([(2, 18), (14, 6), (44, 6), (44, 30), (14, 30)], GOLD); oval(p, 12, 18, 2, 2, BG); p.line([(0, 6), (12, 18)], BRN)


# money

def o_coin(p):
    oval(p, 24, 18, 16, 16, GOLD); oval(p, 24, 18, 12, 12, YEL); star(p, 24, 18, 7, GOLD)

def o_money_bag(p):
    p.poly([(16, 2), (32, 2), (28, 8), (20, 8)], TAN); p.rect((18, 8, 30, 11), BRN); p.ell((6, 8, 42, 35), TAN)
    glyph(p, '$', DGRN, (16, 14, 32, 32))

def o_treasure_chest(p):
    p.chord((4, 2, 44, 26), 180, 360, BRN); p.rect((4, 14, 44, 34), BRN); p.rect((4, 13, 44, 16), GOLD)
    for x in (10, 36): p.rect((x, 2, x + 3, 34), GOLD)
    p.rect((21, 16, 27, 22), GOLD); oval(p, 24, 19, 1, 1, BLACK); p.rect((4, 10, 44, 13), YEL)

def banknote(p, c, sym, ink=DGRN):
    p.rect((2, 6, 46, 30), c); ring(p, (16, 9, 32, 27), ink, 1)
    p.rect((2, 6, 46, 7), ink); p.rect((2, 29, 46, 30), ink); glyph(p, sym, ink, (19, 11, 29, 25))
    for x in (6, 40): oval(p, x + 1, 18, 2, 2, ink)

def o_yen_banknote(p): banknote(p, '#d8c8a0', '¥', BRN)
def o_dollar_banknote(p): banknote(p, MONEY, '$', DGRN)
def o_euro_banknote(p): banknote(p, ICE, '€', DBLU)
def o_pound_banknote(p): banknote(p, PINKA, '£', PUR)

def o_money_with_wings(p):
    p.rect((14, 12, 34, 26), MONEY); ring(p, (20, 13, 28, 25), DGRN, 1); glyph(p, '$', DGRN, (21, 14, 27, 24))
    for (x, d) in ((14, -1), (34, 1)):
        p.poly([(x, 14), (x + d * 12, 4), (x + d * 14, 10), (x + d * 10, 14), (x + d * 13, 18), (x, 20)], WHT)

def o_credit_card(p):
    p.rrect((2, 6, 46, 32), TBLUE, 3); p.rect((2, 11, 46, 15), BLACK); p.rect((6, 19, 13, 24), GOLD)
    for x in (6, 16, 26): p.rect((x, 27, x + 7, 28), WHT)

def o_receipt(p):
    p.poly([(10, 0), (38, 0), (38, 32), (35, 35), (31, 32), (27, 35), (24, 32), (21, 35), (17, 32), (13, 35), (10, 32)], WHT)
    for y in range(5, 26, 4): p.line([(14, y), (30, y)], GREY); p.line([(32, y), (34, y)], DGREY)

def chart(p, pts, c, bg=WHT):
    p.rect((4, 2, 44, 34), bg)
    for x in range(8, 44, 6): p.line([(x, 2), (x, 34)], ICE)
    for y in range(6, 34, 6): p.line([(4, y), (44, y)], ICE)
    p.line(pts, c, 3)

def o_chart_increasing_with_yen(p):
    p.rect((4, 2, 44, 34), WHT); glyph(p, '¥', GRN, (8, 6, 20, 22)); p.line([(10, 30), (20, 26), (28, 28), (40, 8)], RED, 3)
    p.poly([(36, 8), (42, 4), (42, 12)], RED)


# mail

def envelope(p, c=WHT, flap=GREY, x0=4, y0=8, x1=44, y1=32):
    p.rect((x0, y0, x1, y1), c); p.line([(x0, y0), ((x0 + x1) // 2, (y0 + y1) // 2 + 2), (x1, y0)], flap, 2)
    p.line([(x0, y1), (x0 + 14, y0 + 10)], flap); p.line([(x1, y1), (x1 - 14, y0 + 10)], flap)

def o_envelope(p): envelope(p)
def o_e_mail(p): envelope(p, WHT, GREY, 4, 12, 44, 34); glyph(p, 'e', TBLUE, (18, 0, 30, 12))

def o_incoming_envelope(p):
    p.poly([(6, 20), (40, 6), (46, 22), (12, 36)], WHT); p.line([(6, 20), (28, 22), (40, 6)], GREY, 2)
    for y in (6, 12, 18): p.line([(0, y), (8, y)], TBLUE, 2)

def o_envelope_with_arrow(p): envelope(p, WHT, GREY, 4, 14, 44, 34); arrow_to(p, 24, 0, 24, 14, RED, 3, 4)

def tray(p, c=GREY):
    p.poly([(2, 20), (46, 20), (42, 34), (6, 34)], c); p.rect((8, 20, 40, 24), DGREY)

def o_outbox_tray(p): tray(p); p.rect((14, 12, 34, 22), WHT); arrow_to(p, 24, 16, 24, 0, GRN, 4, 5)
def o_inbox_tray(p): tray(p); p.rect((14, 12, 34, 22), WHT); arrow_to(p, 24, 0, 24, 18, BLU, 4, 5)

def o_package(p):
    p.poly([(4, 10), (24, 2), (44, 10), (24, 18)], TAN); p.poly([(4, 10), (24, 18), (24, 35), (4, 27)], FUR)
    p.poly([(44, 10), (24, 18), (24, 35), (44, 27)], BRN); p.line([(14, 6), (34, 14)], CREAM, 3); p.line([(34, 14), (34, 31)], CREAM, 3)

def mailbox(p, open_, flag_up):
    p.rect((22, 22, 26, 35), BRN); p.chord((6, 4, 42, 24), 180, 360, TBLUE); p.rect((6, 14, 42, 24), TBLUE)
    if open_:
        p.chord((4, 4, 12, 24), 90, 270, DBLU); p.rect((8, 8, 12, 22), BLACK); p.poly([(2, 22), (10, 22), (6, 34)], DBLU)
        p.rect((8, 12, 16, 20), WHT)
    else: p.chord((4, 4, 12, 24), 90, 270, DBLU)
    if flag_up: p.rect((34, 2, 36, 14), BLACK); p.rect((36, 2, 44, 7), RED)
    else: p.rect((36, 16, 46, 18), RED)

def o_closed_mailbox_with_raised_flag(p): mailbox(p, False, True)
def o_closed_mailbox_with_lowered_flag(p): mailbox(p, False, False)
def o_open_mailbox_with_raised_flag(p): mailbox(p, True, True)
def o_open_mailbox_with_lowered_flag(p): mailbox(p, True, False)

def o_postbox(p):
    p.chord((12, 0, 36, 16), 180, 360, RED); p.rect((12, 8, 36, 32), RED); p.rect((10, 30, 38, 35), '#b81c2c')
    p.rect((16, 12, 32, 15), BLACK); p.rect((18, 19, 30, 25), GOLD)

def o_ballot_box_with_ballot(p):
    p.rect((14, 0, 32, 14), WHT); p.line([(18, 6), (22, 10), (28, 2)], RED, 2); p.rect((4, 12, 44, 35), TBLUE)
    p.rect((12, 12, 36, 15), DBLU)
# writing and office

WOOD, STEEL = '#c48a52', '#7d8794'


def diag(p, x0, y0, x1, y1, c, w):
    p.line([(x0, y0), (x1, y1)], c, w)

def o_pencil(p):
    diag(p, 8, 30, 36, 6, YEL, 7); diag(p, 36, 6, 41, 2, PINKA, 7); diag(p, 34, 8, 37, 5, SILVER, 7)
    p.poly([(4, 34), (6, 26), (12, 32)], TAN); p.poly([(3, 35), (4, 32), (6, 34)], BLACK)

def nib(p, c, x=24, y=4):
    p.poly([(x, y + 30), (x - 10, y + 12), (x - 6, y), (x + 6, y), (x + 10, y + 12)], c); p.line([(x, y + 14), (x, y + 30)], BG, 1)
    oval(p, x, y + 13, 2, 2, BG)

def o_black_nib(p): nib(p, BLACK)

def o_fountain_pen(p):
    diag(p, 20, 18, 42, 0, BLACK, 7); diag(p, 18, 20, 22, 16, GOLD, 7); p.poly([(4, 34), (10, 22), (20, 16), (22, 22), (16, 28)], SILVER)
    p.line([(6, 32), (16, 22)], DGREY)

def o_pen(p):
    diag(p, 10, 28, 40, 4, TBLUE, 5); diag(p, 30, 12, 38, 6, DBLU, 6); p.poly([(4, 34), (8, 26), (12, 30)], SILVER); p.line([(34, 4), (42, 0)], SILVER, 2)

def o_paintbrush(p):
    diag(p, 20, 18, 44, 0, BRN, 4); diag(p, 14, 22, 20, 18, SILVER, 6); p.poly([(2, 34), (8, 22), (16, 26)], RED)

def o_crayon(p):
    diag(p, 12, 26, 38, 6, RED, 8); p.poly([(4, 34), (8, 24), (14, 30)], RED); diag(p, 18, 21, 22, 18, '#b81c2c', 8)
    diag(p, 30, 12, 34, 9, '#b81c2c', 8)

def o_memo(p):
    p.rect((6, 4, 38, 34), WHT)
    for y in range(10, 32, 5): p.line([(10, y), (34, y)], SKY)
    diag(p, 22, 24, 42, 4, YEL, 5); p.poly([(18, 30), (20, 22), (25, 27)], TAN); diag(p, 40, 6, 44, 2, PINKA, 5)

def o_briefcase(p):
    p.rrect((16, 4, 32, 12), BRN, 3); p.rect((19, 7, 29, 12), BG); p.rrect((2, 10, 46, 34), BRN, 3); p.rect((2, 18, 46, 20), DBRN)
    p.rect((20, 16, 28, 22), GOLD)

def folder(p, c, front, open_=False):
    p.poly([(4, 4), (18, 4), (22, 8), (44, 8), (44, 34), (4, 34)], c)
    if open_:
        p.rect((10, 12, 40, 30), WHT); p.poly([(2, 18), (40, 18), (46, 34), (8, 34)], front)
    else: p.rect((4, 12, 44, 34), front)

def o_file_folder(p): folder(p, GOLD, YEL)
def o_open_file_folder(p): folder(p, GOLD, YEL, True)

def o_card_index_dividers(p):
    for (k, c) in enumerate((RED, BLU, GRN)): p.rect((8 + k * 10, 4 + k * 4, 16 + k * 10, 12 + k * 4), c); p.rect((4, 8 + k * 4, 44, 34), c)
    p.rect((4, 20, 44, 34), WHT); p.line([(8, 26), (40, 26)], GREY)

def cal_page(p, top=RED, rings=True):
    p.rect((4, 4, 44, 34), WHT); p.rect((4, 4, 44, 12), top)
    if rings:
        for x in (12, 24, 36): p.rect((x - 1, 1, x + 1, 7), DGREY)

def o_calendar(p):
    cal_page(p)
    for y in range(16, 33, 5):
        for x in range(8, 42, 6): p.rect((x, y, x + 3, y + 2), GREY)
    p.rect((26, 21, 29, 23), RED)

def o_tear_off_calendar(p):
    cal_page(p, RED, False); glyph(p, '17', BLACK, (14, 15, 34, 32)); p.poly([(36, 34), (44, 26), (44, 34)], BG); p.poly([(36, 34), (44, 26), (36, 26)], GREY)

def spiral_top(p, x0=6, x1=42):
    for x in range(x0 + 2, x1, 5): p.arc((x - 2, 0, x + 2, 8), 180, 90, DGREY, 1)

def o_spiral_notepad(p):
    p.rect((6, 4, 42, 34), WHT); spiral_top(p)
    for y in range(12, 32, 5): p.line([(10, y), (38, y)], SKY)

def o_spiral_calendar(p):
    cal_page(p, BLU, False); spiral_top(p)
    for y in range(16, 33, 5):
        for x in range(8, 42, 6): p.rect((x, y, x + 3, y + 2), GREY)

def o_card_index(p):
    p.rect((2, 8, 46, 30), WHT); p.rect((2, 8, 46, 12), RED)
    for y in (16, 20, 24): p.line([(6, y), (42, y)], SKY)
    oval(p, 6, 26, 2, 2, BG); oval(p, 42, 26, 2, 2, BG)

def o_chart_increasing(p): chart(p, [(6, 30), (16, 24), (24, 26), (34, 14), (42, 6)], RED)
def o_chart_decreasing(p): chart(p, [(6, 6), (16, 12), (24, 10), (34, 22), (42, 30)], BLU)

def o_bar_chart(p):
    p.rect((4, 2, 44, 34), WHT)
    for (x, h, c) in ((8, 14, RED), (18, 24, GRN), (28, 10, BLU), (36, 20, YEL)): p.rect((x, 32 - h, x + 6, 32), c)

def o_clipboard(p):
    p.rrect((6, 4, 42, 35), BRN, 2); p.rect((10, 8, 38, 33), WHT); p.rect((16, 2, 32, 9), SILVER)
    for y in range(14, 32, 5): p.line([(14, y), (34, y)], GREY)

def o_pushpin(p):
    p.line([(20, 20), (8, 34)], GREY, 2); p.poly([(18, 10), (30, 22), (20, 26), (14, 20)], RED); p.poly([(22, 4), (38, 18), (32, 22), (18, 10)], RED)
    p.line([(18, 10), (32, 22)], '#b81c2c', 2)

def o_round_pushpin(p): p.line([(24, 22), (24, 35)], GREY, 2); oval(p, 24, 12, 11, 11, RED); oval(p, 20, 8, 3, 3, PINKA)

def clip(p, x0, y0, x1, y1, c=SILVER, w=2):
    p.rrect((x0, y0, x1, y1), c, (x1 - x0) // 2); p.rrect((x0 + w, y0 + w, x1 - w, y1 - w), BG, (x1 - x0) // 2 - w)
    p.rrect((x0 + 4, y0 + 6, x1 - 4, y1 - 2), c, (x1 - x0) // 2 - 4); p.rrect((x0 + 4 + w, y0 + 6 + w, x1 - 4 - w, y1 - 2 - w), BG, 1)

def o_paperclip(p): clip(p, 14, 0, 34, 35, GREY)

def o_linked_paperclips(p): clip(p, 2, 4, 20, 32, GREY); clip(p, 28, 4, 46, 32, GREY); p.line([(18, 18), (30, 18)], GREY, 2)

def o_straight_ruler(p):
    diag(p, 4, 32, 40, 4, YEL, 9)
    for k in range(1, 9): x, y = 4 + k * 4, 32 - k * 3.1; p.line([(x, y), (x - 2, y - 2)], BRN)

def o_triangular_ruler(p):
    p.poly([(4, 34), (4, 2), (44, 34)], YEL); p.poly([(10, 28), (10, 16), (24, 28)], BG)
    for y in range(6, 32, 4): p.line([(4, y), (7, y)], BRN)

def o_scissors(p):
    p.line([(10, 4), (32, 26)], SILVER, 3); p.line([(38, 4), (16, 26)], SILVER, 3)
    for x in (12, 36): ring(p, (x - 7, 22, x + 7, 35), RED, 3)
    oval(p, 24, 15, 1, 1, BLACK)

def o_card_file_box(p):
    p.rect((10, 2, 38, 14), WHT); p.rect((14, 4, 34, 6), SKY); p.poly([(4, 10), (44, 10), (40, 34), (8, 34)], GREY); p.rect((18, 20, 30, 24), DGREY)

def o_file_cabinet(p):
    p.rect((8, 0, 40, 35), GREY)
    for y in (2, 13, 24): p.rect((10, y, 38, y + 9), SILVER); p.rect((20, y + 3, 28, y + 5), DGREY)

def o_wastebasket(p):
    p.poly([(8, 6), (40, 6), (36, 34), (12, 34)], GREY); p.rect((6, 4, 42, 8), DGREY)
    for x in (16, 24, 32): p.line([(x, 10), (x - (x - 24) // 6, 31)], DGREY)


# locks and tools

def lock(p, open_, c=GOLD):
    p.arc((13, 0, 35, 26), 180, 360, SILVER, 4); p.rect((13, 12, 16, 16), SILVER); p.rect((32, 12, 35, 16), SILVER)
    p.rrect((8, 14, 40, 35), c, 3); oval(p, 24, 22, 3, 3, BLACK); p.rect((23, 22, 25, 29), BLACK)

def o_locked(p): lock(p, False)
def o_unlocked(p):
    p.arc((4, 0, 26, 26), 180, 360, SILVER, 4); p.rect((4, 12, 7, 14), SILVER)
    p.rrect((14, 14, 44, 35), GOLD, 3); oval(p, 29, 22, 3, 3, BLACK); p.rect((28, 22, 30, 29), BLACK)

def o_locked_with_pen(p):
    lock(p, False); diag(p, 30, 30, 44, 14, TBLUE, 5); p.poly([(26, 35), (28, 28), (32, 32)], SILVER)

def key_shape(p, x, y, c, ang=0, s=1.0):
    oval(p, x, y, 7 * s, 7 * s, c); oval(p, x, y, 3 * s, 3 * s, BG)
    ex, ey = x + 26 * s * math.cos(ang), y + 26 * s * math.sin(ang); p.line([(x + 6 * s * math.cos(ang), y + 6 * s * math.sin(ang)), (ex, ey)], c, 4)
    for t in (0.75, 0.95):
        bx, by = x + 26 * s * t * math.cos(ang), y + 26 * s * t * math.sin(ang)
        p.line([(bx, by), (bx - 5 * s * math.sin(ang), by + 5 * s * math.cos(ang))], c, 3)

def o_locked_with_key(p):
    p.arc((10, 0, 32, 26), 180, 360, SILVER, 4); p.rect((10, 12, 13, 16), SILVER); p.rect((29, 12, 32, 16), SILVER)
    p.rrect((6, 14, 36, 35), GOLD, 3); key_shape(p, 38, 8, ORG, math.radians(120), 0.8)

def o_key(p): key_shape(p, 10, 12, GOLD, math.radians(15))

def o_old_key(p):
    ring(p, (2, 6, 18, 22), BRN, 3); p.line([(17, 14), (44, 14)], BRN, 4); p.rect((36, 14, 39, 24), BRN); p.rect((42, 14, 45, 21), BRN)
    p.line([(4, 8), (16, 20)], BRN)

def hammer_head(p, x, y, ang, c=STEEL):
    d = (math.cos(ang), math.sin(ang)); n = (-d[1], d[0])
    p.poly([(x - 9 * n[0] - 3 * d[0], y - 9 * n[1] - 3 * d[1]), (x + 9 * n[0] - 3 * d[0], y + 9 * n[1] - 3 * d[1]),
            (x + 9 * n[0] + 3 * d[0], y + 9 * n[1] + 3 * d[1]), (x - 9 * n[0] + 3 * d[0], y - 9 * n[1] + 3 * d[1])], c)

def o_hammer(p):
    diag(p, 8, 34, 30, 8, BRN, 4); p.poly([(20, 6), (30, -2), (44, 14), (36, 20), (32, 14), (26, 14)], STEEL)

def o_axe(p):
    diag(p, 10, 34, 32, 4, BRN, 4); p.poly([(24, 6), (32, 0), (44, 6), (44, 22), (36, 18), (28, 12)], STEEL); p.line([(44, 6), (44, 22)], SILVER, 2)

def o_pick(p): diag(p, 10, 34, 30, 8, BRN, 4); p.arc((4, 2, 48, 30), 200, 340, STEEL, 4)

def o_hammer_and_pick(p):
    diag(p, 8, 34, 34, 6, BRN, 3); p.arc((14, 0, 50, 24), 200, 320, STEEL, 4)
    diag(p, 40, 34, 14, 8, BRN, 3); p.poly([(8, 2), (20, 0), (22, 12), (10, 14)], STEEL)

def wrench_shape(p, x0, y0, x1, y1, c=STEEL):
    p.line([(x0, y0), (x1, y1)], c, 4); oval(p, x1, y1, 6, 6, c); oval(p, x1 + 2, y1 - 2, 3, 3, BG); oval(p, x0, y0, 4, 4, c)

def o_hammer_and_wrench(p):
    wrench_shape(p, 8, 32, 36, 6); diag(p, 40, 34, 14, 8, BRN, 3); p.poly([(4, 8), (12, -2), (22, 8), (14, 16)], STEEL)

def o_dagger(p):
    p.poly([(10, 30), (36, 4), (40, 2), (38, 6), (12, 32)], SILVER); diag(p, 8, 26, 16, 34, GOLD, 4); diag(p, 2, 35, 12, 30, BRN, 4)
    p.line([(14, 28), (36, 6)], WHT)

def o_crossed_swords(p):
    for (a, b) in (((4, 34), (42, 2)), ((44, 34), (6, 2))):
        p.line([a, b], SILVER, 3)
    p.line([(6, 24), (14, 32)], GOLD, 3); p.line([(42, 24), (34, 32)], GOLD, 3)
    oval(p, 4, 34, 2, 2, BRN); oval(p, 44, 34, 2, 2, BRN)

def o_bomb(p):
    oval(p, 20, 21, 14, 14, BLACK); p.rect((26, 4, 34, 10), DGREY); p.line([(32, 4), (38, 0)], BRN, 2); burst(p, 40, 2, 5, ORG, 8, 1, 1)
    oval(p, 14, 15, 3, 3, DGREY)

def o_boomerang(p): p.line([(4, 30), (24, 6), (44, 30)], BRN, 7); p.line([(8, 28), (24, 10), (40, 28)], FUR, 2)

def o_bow_and_arrow(p):
    p.arc((2, -14, 34, 34), 330, 120, BRN, 3); p.line([(30, 2), (10, 32)], WHT); arrow_to(p, 2, 34, 44, 2, DGREY, 2, 4)
    p.line([(2, 34), (6, 30)], RED, 3)

def o_shield(p):
    p.poly([(6, 2), (42, 2), (42, 16), (24, 35), (6, 16)], TBLUE); p.poly([(10, 6), (38, 6), (38, 15), (24, 30), (10, 15)], SILVER)
    p.rect((22, 6, 26, 28), RED); p.rect((12, 12, 36, 16), RED)

def o_carpentry_saw(p):
    p.poly([(14, 10), (46, 4), (46, 14), (14, 30)], SILVER)
    for x in range(16, 46, 4): p.poly([(x, 30 - (x - 14) * 16 // 32), (x + 2, 33 - (x - 14) * 16 // 32), (x + 4, 30 - (x - 14) * 16 // 32)], SILVER)
    p.rrect((2, 8, 16, 30), RED, 4); p.rrect((6, 14, 12, 24), BG, 2)

def o_wrench(p): wrench_shape(p, 8, 32, 36, 6)

def o_screwdriver(p):
    diag(p, 24, 12, 44, 0, SILVER, 3); diag(p, 4, 32, 22, 14, RED, 8)

def o_nut_and_bolt(p):
    p.rect((8, 10, 14, 30), SILVER); p.rect((4, 4, 18, 12), STEEL)
    for y in range(14, 30, 3): p.line([(8, y), (14, y + 1)], STEEL)
    p.poly([(28, 12), (40, 12), (46, 20), (40, 28), (28, 28), (22, 20)], STEEL); oval(p, 34, 20, 4, 4, BG)

def o_gear(p):
    for k in range(8):
        a = math.radians(k * 45); x, y = 24 + 14 * math.cos(a), 18 + 14 * math.sin(a); oval(p, x, y, 4, 4, STEEL)
    oval(p, 24, 18, 13, 13, STEEL); oval(p, 24, 18, 5, 5, BG)

def o_clamp(p):
    p.line([(10, 4), (10, 32)], STEEL, 4); p.line([(10, 4), (32, 4)], STEEL, 4); p.line([(10, 32), (32, 32)], STEEL, 4)
    p.line([(28, 4), (28, 24)], SILVER, 3); p.rect((22, 24, 34, 26), SILVER); p.line([(20, 0), (36, 0)], RED, 3)

def o_balance_scale(p):
    p.line([(24, 4), (24, 32)], GOLD, 3); p.rect((14, 32, 34, 35), GOLD); p.line([(4, 8), (44, 8)], GOLD, 2)
    for x in (8, 40): p.line([(x, 8), (x - 6, 20)], GOLD); p.line([(x, 8), (x + 6, 20)], GOLD); p.chord((x - 8, 14, x + 8, 28), 0, 180, GOLD)
    oval(p, 24, 4, 2, 2, YEL)

def o_white_cane(p): p.line([(36, 2), (12, 34)], WHT, 3); p.arc((30, 0, 42, 10), 180, 360, WHT, 3); p.line([(15, 30), (12, 34)], RED, 3)

def link_piece(p, x0, y0, x1, y1, c, w=3): p.rrect((x0, y0, x1, y1), c, (y1 - y0) // 2); p.rrect((x0 + w, y0 + w, x1 - w, y1 - w), BG, (y1 - y0) // 2 - w)

def o_link(p): link_piece(p, 2, 10, 26, 24, SILVER); link_piece(p, 22, 12, 46, 26, GREY)

def o_broken_chain(p):
    link_piece(p, 0, 12, 18, 24, GREY); link_piece(p, 30, 12, 48, 24, GREY); p.rect((14, 10, 18, 26), BG); p.rect((30, 10, 34, 26), BG)
    for (x, y) in ((22, 8), (26, 18), (22, 28)): p.line([(x, y), (x + 3, y - 3)], ORG, 2)

def o_chains(p):
    for k in range(5):
        y = k * 7
        if k % 2: p.rect((21, y - 1, 27, y + 9), GREY); p.rect((23, y + 1, 25, y + 7), BG)
        else: link_piece(p, 16, y, 32, y + 8, GREY, 2)

def o_hook(p): p.line([(24, 0), (24, 20)], STEEL, 3); p.arc((12, 12, 32, 32), 0, 200, STEEL, 3); p.poly([(10, 20), (14, 16), (16, 22)], STEEL)

def o_toolbox(p):
    p.arc((16, 2, 32, 16), 180, 360, DGREY, 3); p.rect((2, 10, 46, 34), RED); p.rect((2, 10, 46, 16), '#b81c2c'); p.rect((20, 14, 28, 20), SILVER)

def o_magnet(p):
    p.arc((8, 2, 40, 34), 180, 360, RED, 9); p.rect((8, 18, 16, 34), RED); p.rect((32, 18, 40, 34), RED)
    p.rect((8, 28, 16, 34), SILVER); p.rect((32, 28, 40, 34), SILVER)

def o_ladder(p):
    p.line([(14, 0), (10, 35)], BRN, 3); p.line([(34, 0), (38, 35)], BRN, 3)
    for y in range(4, 34, 6): p.line([(13 - y // 9, y), (35 + y // 9, y)], FUR, 2)

def o_shovel(p): diag(p, 34, 2, 20, 22, BRN, 3); p.rect((30, 0, 40, 3), BRN); p.poly([(14, 18), (26, 26), (14, 36), (6, 30)], STEEL)


# science and medicine

def o_alembic(p):
    oval(p, 14, 22, 11, 11, ICE); p.rect((12, 4, 16, 12), ICE); p.line([(16, 6), (40, 16), (40, 34)], ICE, 3)
    p.chord((4, 16, 24, 34), 0, 180, PUR); oval(p, 12, 26, 1, 1, WHT)

def o_test_tube(p):
    p.rrect((18, 0, 30, 35), ICE, 6); p.rrect((19, 16, 29, 34), RED, 5); p.rect((16, 0, 32, 3), SILVER); p.line([(21, 4), (21, 14)], WHT)

def o_petri_dish(p):
    p.ell((2, 8, 46, 32), ICE); p.ell((6, 10, 42, 28), SKY)
    for (x, y, c) in ((16, 16, GRN), (28, 22, PUR), (32, 14, YEL), (20, 22, GRN)): oval(p, x, y, 2, 2, c)

def o_dna(p):
    for y in range(0, 36, 2):
        s = math.sin(y / 5.0) * 10
        if y % 6 == 0: p.line([(24 - s, y), (24 + s, y)], GREY)
        oval(p, 24 + s, y, 1, 1, BLU); oval(p, 24 - s, y, 1, 1, RED)

def o_microscope(p):
    diag(p, 16, 4, 26, 22, STEEL, 6); p.rect((12, 0, 20, 4), BLACK); p.arc((16, 8, 44, 36), 270, 90, DGREY, 4)
    p.rect((18, 24, 34, 26), DGREY); p.rect((8, 31, 40, 35), DGREY)

def o_telescope(p):
    p.line([(6, 22), (38, 6)], TBLUE, 7); p.line([(36, 7), (44, 3)], DBLU, 9); p.line([(24, 14), (14, 34)], DGREY, 2); p.line([(24, 14), (32, 34)], DGREY, 2)

def o_satellite_antenna(p):
    p.chord((4, -6, 36, 26), 30, 210, GREY); p.line([(20, 10), (34, 2)], DGREY, 2); oval(p, 34, 2, 2, 2, RED)
    p.line([(20, 16), (20, 32)], DGREY, 3); p.rect((10, 32, 30, 35), DGREY)

def o_syringe(p):
    p.line([(4, 34), (12, 26)], SILVER, 1); diag(p, 12, 26, 34, 4, ICE, 8); diag(p, 14, 24, 24, 14, RED, 6)
    diag(p, 34, 4, 40, -2, STEEL, 3); p.line([(32, 2), (38, 8)], STEEL, 2); p.line([(42, -4), (46, 0)], STEEL, 2)

def o_drop_of_blood(p): p.poly([(24, 0), (36, 18), (12, 18)], RED); oval(p, 24, 22, 12, 12, RED); oval(p, 19, 22, 2, 4, PINKA)

def o_pill(p): diag(p, 12, 26, 24, 14, RED, 14); diag(p, 24, 14, 36, 4, WHT, 14); oval(p, 12, 26, 7, 7, RED); oval(p, 36, 6, 7, 7, WHT)

def o_adhesive_bandage(p):
    diag(p, 8, 30, 40, 6, TAN, 12); p.poly([(16, 14), (24, 8), (32, 18), (24, 24)], CREAM)
    for (x, y) in ((22, 14), (26, 17), (24, 12), (28, 15)): oval(p, x, y, 0, 0, FUR)

def o_crutch(p):
    p.line([(18, 2), (30, 2)], BLACK, 4); p.line([(20, 2), (22, 26)], STEEL, 2); p.line([(28, 2), (26, 26)], STEEL, 2); p.rect((20, 14, 28, 16), BLACK)
    p.line([(24, 26), (24, 35)], STEEL, 3)

def o_stethoscope(p):
    p.arc((8, -4, 32, 26), 0, 180, DGREY, 3); p.line([(8, 0), (8, 10)], DGREY, 3); p.line([(32, 0), (32, 10)], DGREY, 3)
    p.line([(20, 26), (24, 32), (36, 28)], DGREY, 3); oval(p, 38, 26, 6, 6, SILVER); oval(p, 38, 26, 3, 3, DGREY)

def o_x_ray(p):
    p.rect((4, 0, 44, 35), BLACK); p.line([(24, 4), (24, 31)], WHT, 2)
    for k in range(4): y = 10 + k * 5; p.arc((10, y - 4, 24, y + 4), 180, 270, WHT, 1); p.arc((24, y - 4, 38, y + 4), 270, 360, WHT, 1)


# household

def o_door(p): p.rect((10, 0, 38, 35), BRN); p.rect((14, 4, 34, 16), FUR); p.rect((14, 20, 34, 32), FUR); oval(p, 33, 18, 2, 2, GOLD)

def o_elevator(p):
    p.rect((4, 0, 44, 35), SILVER); p.rect((8, 8, 23, 35), GREY); p.rect((25, 8, 40, 35), GREY); p.line([(24, 8), (24, 35)], DGREY)
    p.poly([(20, 6), (24, 2), (28, 6)], ORG); oval(p, 24, 5, 0, 0, ORG)

def o_mirror(p): p.rect((22, 30, 26, 35), BRN); p.ell((10, 0, 38, 34), GOLD); p.ell((13, 3, 35, 31), ICE); p.line([(18, 8), (24, 4)], WHT, 2)

def o_window(p):
    p.rect((6, 2, 42, 34), WHT); p.rect((9, 5, 22, 17), SKY); p.rect((26, 5, 39, 17), SKY); p.rect((9, 20, 22, 31), SKY); p.rect((26, 20, 39, 31), SKY)
    cloud_at(p, 15, 10, 0.4); p.rect((2, 32, 46, 35), WHT)

def o_bed(p):
    p.rect((2, 6, 6, 34), BRN); p.rect((42, 16, 46, 34), BRN); p.rect((6, 18, 42, 28), WHT)
    p.rrect((7, 12, 17, 19), ICE, 3); p.rect((16, 16, 42, 26), TBLUE)

def o_couch_and_lamp(p):
    p.rrect((2, 18, 32, 32), RED, 3); p.rect((6, 14, 28, 24), '#b81c2c'); p.rect((4, 32, 6, 35), BRN); p.rect((28, 32, 30, 35), BRN)
    p.poly([(34, 2), (44, 2), (46, 10), (32, 10)], YEL); p.line([(39, 10), (39, 34)], DGREY, 2); p.rect((35, 33, 43, 35), DGREY)

def o_chair(p):
    p.rect((14, 0, 34, 18), BRN); p.rect((10, 18, 38, 22), FUR); p.line([(12, 22), (12, 35)], BRN, 3); p.line([(36, 22), (36, 35)], BRN, 3)
    p.rect((18, 4, 30, 14), FUR)

def o_toilet(p):
    p.rect((26, 0, 42, 16), WHT); p.rect((26, 2, 42, 3), GREY); p.ell((4, 12, 34, 22), WHT); p.ell((8, 14, 30, 20), ICE)
    p.poly([(8, 18), (30, 18), (26, 30), (12, 30)], WHT); p.rect((10, 30, 28, 34), WHT); p.line([(10, 30), (28, 30)], GREY)

def o_plunger(p): p.line([(24, 0), (24, 20)], BRN, 3); p.chord((10, 16, 38, 44), 180, 360, RED); p.rect((10, 29, 38, 31), '#b81c2c')

def o_shower(p):
    p.line([(10, 35), (10, 8), (20, 4), (28, 6)], SILVER, 3); p.poly([(22, 6), (34, 4), (40, 12), (24, 14)], SILVER)
    for (x, y) in ((26, 18), (32, 20), (38, 18), (28, 26), (36, 28), (42, 24), (32, 33)): p.line([(x, y), (x + 1, y + 3)], TEAR, 2)

def o_bathtub(p):
    p.line([(8, 16), (8, 4), (16, 4)], SILVER, 2); p.rect((2, 16, 46, 18), WHT); p.chord((2, 2, 46, 34), 0, 180, WHT)
    p.rect((4, 14, 44, 16), ICE)
    for (x, y) in ((12, 11), (20, 9), (30, 11), (38, 10)): oval(p, x, y, 4, 4, WHT)
    p.line([(10, 32), (8, 35)], SILVER, 2); p.line([(38, 32), (40, 35)], SILVER, 2)

def o_mouse_trap(p):
    p.poly([(2, 24), (34, 16), (46, 22), (14, 32)], WOOD); p.poly([(2, 24), (14, 32), (14, 35), (2, 27)], BRN)
    p.poly([(14, 32), (46, 22), (46, 25), (14, 35)], BRN); p.line([(10, 22), (30, 16)], SILVER, 2); p.poly([(30, 18), (38, 16), (36, 22)], YEL)

def o_razor(p): diag(p, 8, 34, 22, 14, TBLUE, 4); p.poly([(14, 10), (30, 2), (36, 10), (20, 18)], SILVER); p.line([(15, 12), (32, 4)], WHT)

def o_lotion_bottle(p):
    p.rect((22, 0, 34, 3), DGREY); p.rect((26, 3, 30, 8), DGREY); p.rrect((14, 8, 34, 35), SEA, 5); p.rect((18, 16, 30, 26), WHT)
    p.line([(20, 20), (28, 20)], SEA)

def o_safety_pin(p):
    p.line([(8, 30), (40, 8)], SILVER, 2); p.line([(8, 30), (36, 4)], SILVER, 2); ring(p, (2, 26, 12, 35), SILVER, 2)
    p.rrect((34, 0, 46, 12), STEEL, 3)

def o_broom(p):
    diag(p, 40, 0, 22, 20, BRN, 3); p.poly([(18, 16), (28, 24), (16, 36), (2, 30)], YEL)
    for x in (6, 10, 14): p.line([(x + 4, 24), (x, 34)], GOLD); p.line([(16, 18), (26, 26)], RED, 3)

def o_basket(p):
    p.arc((6, 0, 42, 32), 180, 360, BRN, 3); p.poly([(4, 14), (44, 14), (40, 34), (8, 34)], WOOD)
    for y in (19, 25, 30): p.line([(6, y), (42, y)], BRN)
    for x in range(10, 40, 6): p.line([(x, 14), (x + 1, 34)], BRN)

def o_roll_of_paper(p):
    p.rect((10, 6, 36, 30), WHT); p.ell((30, 6, 42, 30), WHT); p.ell((33, 13, 39, 23), GREY); p.ell((4, 6, 16, 30), WHT)
    p.poly([(10, 30), (10, 35), (26, 35), (26, 30)], WHT); p.line([(10, 30), (26, 30)], GREY)

def o_bucket(p): p.arc((10, 0, 38, 24), 180, 360, DGREY, 2); p.poly([(8, 10), (40, 10), (36, 34), (12, 34)], TBLUE); p.ell((8, 8, 40, 14), DBLU)

def o_soap(p):
    p.rrect((6, 14, 42, 32), PINKA, 6); p.rrect((10, 16, 38, 26), '#ffc4d2', 4)
    for (x, y, r) in ((14, 8, 4), (24, 6, 3), (34, 9, 4), (20, 12, 2)): ring(p, (x - r, y - r, x + r, y + r), SEA, 1)

def o_bubbles(p):
    for (x, y, r) in ((16, 22, 11), (34, 12, 8), (36, 30, 5), (8, 6, 4)):
        ring(p, (x - r, y - r, x + r, y + r), SEA, 2); p.arc((x - r + 3, y - r + 3, x + r - 3, y + r - 3), 200, 250, WHT, 2)

def o_toothbrush(p):
    p.line([(4, 32), (40, 14)], TBLUE, 4)
    for k in range(6): x = 26 + k * 3; y = 21 - k * 1.5; p.line([(x, y - 2), (x, y - 10)], WHT, 2)
    p.line([(26, 11), (42, 3)], SEA, 2)

def o_sponge(p):
    p.rrect((4, 8, 44, 30), YEL, 3); p.rect((4, 8, 44, 14), GRN)
    for (x, y) in ((10, 20), (18, 24), (28, 19), (36, 25), (14, 27), (38, 18)): oval(p, x, y, 1, 1, GOLD)

def o_fire_extinguisher(p):
    p.rrect((14, 10, 32, 35), RED, 6); p.rect((19, 4, 27, 10), BLACK); p.line([(22, 4), (34, 2)], BLACK, 2); p.line([(26, 6), (40, 14), (40, 22)], BLACK, 2)
    p.rect((16, 18, 30, 24), WHT)

def o_shopping_cart(p):
    p.line([(0, 4), (8, 4), (14, 26), (40, 26)], DGREY, 2); p.poly([(10, 8), (46, 8), (42, 22), (13, 22)], SILVER)
    for x in range(16, 44, 6): p.line([(x, 8), (x - 1, 22)], DGREY)
    oval(p, 18, 31, 3, 3, BLACK); oval(p, 36, 31, 3, 3, BLACK)

def o_cigarette(p):
    p.rect((4, 22, 34, 28), WHT); p.rect((4, 22, 12, 28), ORG); p.rect((34, 22, 38, 28), GREY); p.rect((37, 22, 39, 28), RED)
    p.arc((32, 4, 44, 20), 180, 90, GREY, 2); p.arc((30, 0, 40, 10), 0, 180, GREY, 2)

def o_coffin(p): p.poly([(16, 0), (32, 0), (40, 10), (34, 35), (14, 35), (8, 10)], BRN); p.rect((22, 8, 26, 24), GOLD); p.rect((18, 12, 30, 15), GOLD)

def o_headstone(p):
    p.chord((10, 0, 38, 24), 180, 360, GREY); p.rect((10, 12, 38, 32), GREY); p.rect((4, 32, 44, 35), GRN)
    for y in (14, 19, 24): p.line([(16, y), (32, y)], DGREY)

def o_funeral_urn(p):
    p.rect((20, 0, 28, 3), BRN); p.rect((18, 3, 30, 6), WOOD); oval(p, 24, 18, 13, 12, WOOD); p.rect((18, 28, 30, 31), WOOD)
    p.rect((14, 31, 34, 35), BRN); p.rect((11, 15, 37, 17), BRN); p.arc((6, 6, 16, 18), 90, 270, WOOD, 2); p.arc((32, 6, 42, 18), 270, 90, WOOD, 2)

def o_nazar_amulet(p):
    oval(p, 24, 18, 17, 17, DBLU); oval(p, 24, 18, 12, 12, WHT); oval(p, 24, 18, 8, 8, SEA); oval(p, 24, 18, 4, 4, BLACK)

def o_hamsa(p):
    p.rrect((10, 8, 38, 35), TBLUE, 8)
    for k in range(3): p.rrect((15 + k * 6, 0, 20 + k * 6, 14), TBLUE, 2)
    p.rrect((4, 10, 12, 26), TBLUE, 3); p.rrect((36, 10, 44, 26), TBLUE, 3)
    p.ell((16, 18, 32, 28), WHT); oval(p, 24, 23, 4, 4, SEA); oval(p, 24, 23, 1, 1, BLACK)

def o_moai(p):
    p.poly([(14, 0), (34, 0), (36, 30), (12, 30)], STONE); p.rect((12, 30, 36, 35), GREY); p.rect((14, 8, 34, 12), GREY)
    p.poly([(23, 12), (26, 12), (30, 22), (22, 22)], GREY); p.rect((18, 25, 30, 27), DGREY)

def o_placard(p): p.rect((22, 22, 26, 35), BRN); p.rect((4, 2, 44, 24), WHT); p.rect((4, 2, 44, 3), GREY); p.rect((4, 23, 44, 24), GREY)

def o_identification_card(p):
    p.rrect((2, 4, 46, 32), WHT, 3); p.rect((2, 4, 46, 10), TBLUE); p.rect((6, 13, 18, 28), ICE); oval(p, 12, 18, 3, 3, BRN)
    p.chord((6, 21, 18, 33), 180, 360, BRN)
    for y in (15, 20, 25): p.line([(22, y), (42, y)], GREY)


# ---- people and body ----------------------------------------------------------------------------------------------

HAIR, REDHAIR, BLOND, PANTS = DBRN, '#c8502a', '#f7e08a', DBLU
SHIRT = {'person': TEAL, 'man': TBLUE, 'woman': PUR, 'boy': GRN, 'girl': PINKD, 'child': ORG, 'baby': WHT, 'adult': TEAL}
STYLE = {'person': 'medium', 'man': 'short', 'woman': 'long', 'boy': 'short', 'girl': 'bunches', 'child': 'medium',
         'baby': 'tuft', 'adult': 'medium'}
WHO = ('person', 'man', 'woman')


def head(p, cx, cy, r, style='short', hair=HAIR, skin=SKN, face=True, look='smile', beard=None):
    """A head; the hair's back part comes first, the cap over the forehead after the face."""
    if style == 'long': p.rrect((cx - r - 2, cy - r - 1, cx + r + 2, cy + r + r // 2 + 2), hair, max(2, r // 2))
    if style == 'bunches':
        for s in (-1, 1): oval(p, cx + s * (r + 1), cy + 1, max(2, r // 3 + 1), max(2, r // 3 + 1), hair)
    oval(p, cx, cy, r, r, skin)
    if style in ('short', 'medium', 'long', 'bunches', 'curly'):
        p.chord((cx - r - 1, cy - r - 2, cx + r + 1, cy + r // 2), 180, 360, hair)
    if style in ('medium', 'long'):
        for s in (-1, 1): p.rect((cx + s * r - (2 if s > 0 else 0), cy - r // 3, cx + s * r + (0 if s > 0 else 2), cy + r // 2), hair)
    if style == 'curly':
        for k in range(7):
            a = math.radians(180 + k * 30); oval(p, cx + (r + 1) * math.cos(a), cy - 1 + (r + 1) * math.sin(a), max(2, r // 3), max(2, r // 3), hair)
    if style == 'tuft': p.arc((cx - 2, cy - r - 3, cx + 3, cy - r + 2), 90, 360, hair, 1)
    if beard: p.chord((cx - r, cy - r // 2, cx + r, cy + r + 1), 0, 180, beard)
    if face and r >= 4:
        e = max(1, r // 8); ey = cy + r // 6
        for s in (-1, 1): p.rect((cx + s * (r // 3) - e // 2, ey - e, cx + s * (r // 3) + (e + 1) // 2, ey + e // 2), BLACK)
        mx, my = cx, cy + r // 2
        if look == 'smile': p.arc((cx - r // 3, my - r // 4, cx + r // 3, my + r // 6), 20, 160, BLACK, 1)
        elif look == 'frown': p.arc((cx - r // 3, my, cx + r // 3, my + r // 3), 200, 340, BLACK, 1)
        elif look == 'flat': p.line([(cx - r // 4, my), (cx + r // 4, my)], BLACK)
        elif look == 'pout':
            p.ell((cx - 1, my - 1, cx + 1, my + 1), BLACK)
            for s in (-1, 1): p.line([(cx + s * (r // 3) - 2, ey - e - 2), (cx + s * (r // 3) + 2, ey - e - 2 - s)], BLACK)
        elif look == 'open': p.ell((cx - 2, my - 1, cx + 2, my + 2), BLACK)

def shoulders(p, cx, cy, r, c):
    p.chord((cx - 2 * r + 2, cy + r - 2, cx + 2 * r - 2, cy + 4 * r), 180, 360, c)

def bust(p, who='person', cx=24, cy=13, r=9, style=None, hair=HAIR, shirt=None, look='smile', beard=None, face=True, skin=SKN):
    st = style or STYLE.get(who, 'short')
    if st == 'long': p.rrect((cx - r - 2, cy - r - 1, cx + r + 2, cy + r + r // 2 + 2), hair, max(2, r // 2))
    shoulders(p, cx, cy, r, shirt or SHIRT.get(who, TEAL))
    head(p, cx, cy, r, 'long-front' if st == 'long' else st, hair, skin, face, look, beard)
    if st == 'long':
        p.chord((cx - r - 1, cy - r - 2, cx + r + 1, cy + r // 2), 180, 360, hair)
        for s in (-1, 1): p.rect((cx + s * r - (2 if s > 0 else 0), cy - r // 3, cx + s * r + (0 if s > 0 else 2), cy + r + 1), hair)

def hand_at(p, x, y, r=3, c=SKN): oval(p, x, y, r, r, c)

def arm(p, pts, shirt, hand=True, hr=3, w=4):
    p.line(pts, shirt, w)
    if hand: hand_at(p, *pts[-1], hr)


# body parts

def b_writing_hand(p):
    diag_line(p, 6, 32, 30, 8, BLACK, 3); p.poly([(4, 34), (6, 30), (8, 33)], BLACK)
    p.rrect((18, 10, 40, 28), SKN, 6); p.rrect((10, 20, 24, 26), SKN, 3); p.rrect((12, 14, 26, 20), SKN, 3)
    p.line([(20, 22), (28, 22)], SKNRIM); p.line([(22, 16), (30, 16)], SKNRIM); p.rect((38, 14, 46, 28), TBLUE); p.rect((8, 33, 40, 35), DGREY)

def diag_line(p, x0, y0, x1, y1, c, w): p.line([(x0, y0), (x1, y1)], c, w)

def b_nail_polish(p):
    for (x, h) in ((8, 20), (16, 26), (24, 24), (32, 18)): p.rrect((x, 34 - h, x + 7, 35), SKN, 3); p.rrect((x + 1, 35 - h, x + 6, 41 - h), RED, 2)
    p.rect((38, 14, 46, 32), PINKD); p.rect((40, 6, 44, 14), BLACK)

def b_selfie(p):
    p.rrect((24, 2, 42, 34), BLACK, 3); p.rect((26, 6, 40, 30), SKY); head(p, 33, 18, 5, 'short'); p.rect((28, 25, 38, 30), TBLUE)
    p.rrect((14, 14, 30, 32), SKN, 5); p.rrect((24, 6, 30, 16), SKN, 3); p.line([(16, 20), (28, 20)], SKNRIM)

def b_flexed_biceps(p):
    p.poly([(4, 34), (4, 22), (20, 20), (24, 12), (20, 4), (28, 2), (32, 10), (30, 22), (22, 30), (12, 34)], SKN)
    oval(p, 18, 24, 8, 6, SKN); p.arc((10, 18, 26, 30), 200, 320, SKNRIM, 2); p.line([(26, 6), (28, 10)], SKNRIM)

def b_mechanical_arm(p):
    p.rect((2, 22, 20, 30), SILVER); oval(p, 20, 26, 4, 4, DGREY); p.line([(20, 26), (32, 12)], SILVER, 7)
    oval(p, 32, 12, 4, 4, DGREY); p.rrect((32, 2, 42, 14), STEEL, 3)
    for x in (34, 38): p.rect((x, 0, x + 2, 4), STEEL)

def b_mechanical_leg(p):
    p.rect((16, 0, 26, 14), SILVER); oval(p, 21, 16, 4, 4, DGREY); p.line([(21, 18), (21, 30)], SILVER, 6); p.rrect((14, 29, 36, 35), STEEL, 2)

def b_leg(p):
    p.poly([(14, 0), (26, 0), (26, 16), (28, 24), (26, 30), (38, 30), (42, 34), (20, 35), (18, 26), (14, 16)], SKN)
    p.line([(20, 16), (24, 18)], SKNRIM)

def b_foot(p):
    p.poly([(14, 0), (26, 0), (28, 18), (40, 24), (44, 30), (40, 34), (14, 34), (12, 22)], SKN)
    for x in (32, 36, 40): oval(p, x, 31, 2, 2, SKN)
    p.line([(18, 28), (30, 28)], SKNRIM)

def ear_shape(p):
    p.ell((12, 2, 36, 34), SKN); p.arc((16, 6, 32, 28), 200, 60, SKNRIM, 3); p.arc((20, 12, 28, 24), 220, 90, SKNRIM, 2); p.rect((12, 22, 18, 30), BG)

def b_ear(p): ear_shape(p)
def b_ear_with_hearing_aid(p): ear_shape(p); p.rrect((30, 4, 38, 20), GREY, 3); p.line([(30, 16), (24, 20)], GREY, 2)

def b_nose(p):
    p.poly([(20, 2), (28, 2), (32, 22), (40, 28), (34, 34), (14, 34), (8, 28), (16, 22)], SKN)
    oval(p, 17, 29, 3, 2, SKNRIM); oval(p, 31, 29, 3, 2, SKNRIM)

def b_brain(p):
    oval(p, 24, 17, 20, 15, PINKA)
    for pts in ([(10, 10), (16, 14), (12, 20)], [(22, 4), (24, 12), (20, 18), (26, 24)], [(34, 8), (30, 14), (36, 20)], [(14, 26), (22, 28)], [(30, 26), (38, 24)]):
        p.line(pts, PINKD, 2)

def b_anatomical_heart(p):
    oval(p, 22, 21, 14, 13, RED); p.rect((16, 0, 22, 12), '#b81c2c'); p.rect((24, 2, 29, 12), BLU); p.rect((31, 6, 36, 12), '#b81c2c')
    p.line([(18, 18), (26, 32)], '#b81c2c', 2)

def b_lungs(p):
    p.line([(24, 0), (24, 12), (16, 18)], STONE, 3); p.line([(24, 12), (32, 18)], STONE, 3)
    for s in (-1, 1): p.ell((24 + s * 3 if s > 0 else 4, 6, 44 if s > 0 else 24 - 3, 35), PINKA)
    p.line([(24, 0), (24, 12)], STONE, 3); p.line([(24, 12), (14, 20)], PINKD, 2); p.line([(24, 12), (34, 20)], PINKD, 2)

def b_tooth(p): p.poly([(10, 4), (38, 4), (38, 18), (34, 34), (28, 34), (24, 22), (20, 34), (14, 34), (10, 18)], WHT); p.line([(16, 8), (22, 8)], ICE, 2)

def b_bone(p):
    p.line([(10, 28), (38, 8)], CREAM, 7)
    for (x, y) in ((6, 26), (12, 32), (36, 4), (42, 10)): oval(p, x, y, 5, 5, CREAM)

def eye_shape(p, cx, cy, w=10, h=7):
    p.ell((cx - w, cy - h, cx + w, cy + h), WHT); oval(p, cx, cy, h - 1, h - 1, BRN); oval(p, cx, cy, 2, 2, BLACK); dot2(p, cx + 1, cy - 3, WHT)

def b_eyes(p): eye_shape(p, 13, 18, 10, 12); eye_shape(p, 35, 18, 10, 12)
def b_eye(p): eye_shape(p, 24, 18, 20, 13); p.arc((2, 0, 46, 32), 200, 340, BLACK, 2)

def b_tongue(p):
    p.chord((4, -6, 44, 22), 0, 180, MOUTH); p.rrect((14, 8, 34, 34), TONGUE, 9); p.line([(24, 14), (24, 26)], '#b81c2c', 2)

def lips(p, open_=True):
    p.ell((4, 8, 44, 30), RED)
    if open_: p.ell((10, 15, 38, 23), MOUTH); p.rect((14, 15, 34, 17), WHT)
    p.line([(4, 19), (44, 19)], '#b81c2c', 1)

def b_mouth(p): lips(p, True)
def b_biting_lip(p): lips(p, False); p.rect((14, 13, 34, 19), WHT); p.line([(19, 13), (19, 19)], GREY); p.line([(24, 13), (24, 19)], GREY); p.line([(29, 13), (29, 19)], GREY)


# people

def b_baby(p): bust(p, 'baby', r=11, cy=15)
def b_child(p): bust(p, 'child', r=10, cy=14)
def b_boy(p): bust(p, 'boy', r=10, cy=14)
def b_girl(p): bust(p, 'girl', r=10, cy=14)

HAIRS = {'red_hair': ('curlyless', REDHAIR), 'curly_hair': ('curly', HAIR), 'white_hair': (None, WHT), 'bald': ('bald', HAIR),
         'blond_hair': (None, BLOND)}

def people_fn(who, style=None, hair=HAIR, beard=None, look='smile', extra=None, shirt=None, cy=13, r=9):
    def f(p):
        bust(p, who, cy=cy, r=r, style=style, hair=hair, beard=beard, look=look, shirt=shirt)
        if extra: extra(p, who)
    return f

for w in WHO: globals()['b_' + w] = people_fn(w)
b_person_beard = people_fn('person', beard=HAIR)
b_man_beard = people_fn('man', beard=HAIR)
b_woman_beard = people_fn('woman', beard=HAIR)
for kind, (st, hc) in HAIRS.items():
    for w in WHO:
        s = None if st in (None, 'curlyless') else st
        globals()[f'b_{w}_{kind}'] = people_fn(w, s, hc)
b_person_blond_hair = people_fn('person', None, BLOND)

def wrinkles(p, who): p.line([(18, 7), (21, 7)], SKNRIM); p.line([(27, 7), (30, 7)], SKNRIM)
b_older_person = people_fn('person', 'medium', WHT, extra=wrinkles)
b_old_man = people_fn('man', 'bald', WHT, beard=WHT, extra=wrinkles)
b_old_woman = people_fn('woman', 'long', WHT, extra=wrinkles)


# gestures

def g_no(p, who):
    for (a, b) in (((10, 36), (34, 20)), ((38, 36), (14, 20))): p.line([a, b], SKN, 5)
    p.line([(10, 36), (34, 20)], SKNRIM, 1)

def g_ok(p, who):
    s = SHIRT[who]; p.line([(12, 30), (6, 14)], s, 4); p.line([(36, 30), (42, 14)], s, 4); p.arc((5, 1, 43, 30), 190, 350, SKN, 4)

def g_tipping(p, who): arm(p, [(36, 30), (42, 22)], SHIRT[who]); p.poly([(36, 20), (46, 20), (44, 23), (38, 23)], SKN)

def g_raising(p, who): arm(p, [(36, 28), (42, 4)], SHIRT[who], False); p.rrect((38, 0, 46, 8), SKN, 3)

def g_facepalm(p, who): arm(p, [(10, 34), (18, 22)], SHIRT[who], False); p.rrect((15, 8, 30, 20), SKN, 4); p.rect((15, 8, 30, 9), SKNRIM) ; p.line([(16, 12), (28, 12)], SKNRIM)

def g_shrug(p, who):
    s = SHIRT[who]
    for sgn in (-1, 1): p.line([(24 + sgn * 12, 30), (24 + sgn * 18, 24), (24 + sgn * 20, 16)], s, 4); p.poly([(24 + sgn * 17, 14), (24 + sgn * 23, 14), (24 + sgn * 22, 17)], SKN)

def g_deaf(p, who): arm(p, [(38, 34), (38, 16)], SHIRT[who], False); p.rrect((34, 6, 40, 16), SKN, 2); p.line([(37, 6), (34, 10)], SKNRIM)

GESTURES = {'frowning': ('frown', None), 'pouting': ('pout', None), 'gesturing_no': ('flat', g_no), 'gesturing_ok': ('smile', g_ok),
            'tipping_hand': ('smile', g_tipping), 'raising_hand': ('smile', g_raising), 'facepalming': ('flat', g_facepalm),
            'shrugging': ('flat', g_shrug)}
for g, (look, ex) in GESTURES.items():
    for w in WHO: globals()[f'b_{w}_{g}'] = people_fn(w, look=look, extra=ex, cy=18 if g == 'gesturing_ok' else 13, r=8 if g == 'gesturing_ok' else 9)
for w in WHO: globals()[f'b_deaf_{w}'] = people_fn(w, extra=g_deaf)

def bow_fn(who):
    def f(p):
        st = STYLE[who]; sh = SHIRT[who]
        p.chord((4, 20, 44, 52), 180, 360, sh)
        if st == 'long': p.rrect((12, 4, 36, 30), HAIR, 6)
        oval(p, 24, 14, 10, 9, SKN); p.chord((13, 3, 35, 28), 180, 360, HAIR)
        for x in (10, 38): hand_at(p, x, 32, 4)
        if who == 'man': p.rect((14, 12, 34, 14), HAIR)
        p.line([(20, 18), (22, 18)], BLACK); p.line([(26, 18), (28, 18)], BLACK)
        for x in (8, 40): p.line([(x, 4), (x, 10)], GREY, 2)
    return f
for w in WHO: globals()[f'b_{w}_bowing'] = bow_fn(w)
# roles: a bust with a hat, clothes or a thing in hand

def three(name, fn, person_prefix=''):
    """Defines b_<name> for the person (or b_person_<name>), b_man_<name> and b_woman_<name>."""
    for w in WHO: globals()[f"b_{(person_prefix if w == 'person' else w + '_')}{name}"] = fn(w)

def role(back=None, front=None, shirt=None, style=None, hair=None, beard=None, look='smile', skin=SKN, cy=13, r=9):
    def make(who):
        def f(p):
            if back: back(p, who)
            bust(p, who, cy=cy, r=r, style=style(who) if callable(style) else style, hair=hair or HAIR,
                 shirt=shirt(who) if callable(shirt) else shirt, beard=beard(who) if callable(beard) else beard, look=look, skin=skin)
            if front: front(p, who)
        return f
    return make

def hard_hat(c, brim=None):
    def f(p, who): p.chord((12, -3, 36, 19), 180, 360, c); p.rect((10, 6, 38, 8), brim or c); p.rect((23, 0, 25, 6), brim or c)
    return f

def peaked_cap(c, badge=GOLD, band=None):
    def f(p, who):
        p.chord((13, -3, 35, 17), 180, 360, c); p.rect((13, 4, 35, 7), band or c); p.chord((20, 4, 38, 11), 0, 180, BLACK)
        oval(p, 24, 3, 2, 2, badge)
    return f

def collar(p, who, c=WHT): p.poly([(18, 21), (24, 28), (30, 21)], c)

def stethoscope(p, who): collar(p, who, SKY); p.arc((14, 20, 34, 36), 0, 180, DGREY, 2); oval(p, 33, 31, 2, 2, SILVER)
def grad_cap(p, who): p.poly([(24, -1), (42, 4), (24, 9), (6, 4)], BLACK); p.line([(36, 4), (38, 12)], YEL, 1); p.rect((37, 12, 39, 15), YEL)
def board(p, who): p.rect((0, 0, 14, 18), GRN); p.rect((0, 0, 14, 1), BRN); p.line([(3, 6), (10, 6)], WHT); p.line([(3, 11), (8, 11)], WHT)
def pointer(p, who): p.line([(36, 34), (46, 18)], BRN, 2)
def gavel(p, who): p.line([(36, 34), (44, 24)], BRN, 2); p.rrect((38, 18, 48, 24), BRN, 2) ; collar(p, who, WHT)
def straw_hat(p, who): p.ell((6, 2, 42, 9), TAN); p.chord((14, -6, 34, 12), 180, 360, TAN); p.rect((14, 2, 34, 3), RED)
def sprig(p, who): p.line([(40, 34), (40, 22)], GRN, 2); leaf(p, 40, 26, 46, 20, 2, LGRN); leaf(p, 40, 28, 34, 22, 2, LGRN)
def chef_hat(p, who):
    for x in (17, 24, 31): oval(p, x, 0, 5, 5, WHT)
    p.rect((15, 0, 33, 6), WHT); p.line([(15, 6), (33, 6)], GREY)
def pan(p, who): oval(p, 38, 30, 6, 4, BLACK); p.line([(32, 30), (26, 34)], BLACK, 2); oval(p, 38, 29, 2, 2, YEL)
def wrench_hand(p, who): p.line([(34, 34), (42, 22)], STEEL, 3); oval(p, 42, 21, 3, 3, STEEL); oval(p, 43, 20, 1, 1, BG)
def welder(p, who):
    p.rrect((14, 2, 34, 22), GREY, 3); p.rect((17, 9, 31, 13), BLACK)
    for (x, y) in ((40, 30), (44, 26), (38, 24)): p.line([(x, y), (x + 2, y - 2)], ORG, 1)
def suit_tie(p, who): p.poly([(18, 21), (24, 27), (30, 21)], WHT); p.poly([(23, 22), (25, 22), (26, 32), (24, 34), (22, 32)], RED)
def goggles_flask(p, who):
    for x in (19, 29): oval(p, x, 14, 4, 3, ICE)
    p.line([(23, 14), (25, 14)], BLACK); p.line([(38, 24), (38, 28)], ICE, 2); p.poly([(35, 28), (41, 28), (44, 35), (32, 35)], GRN)
def laptop(p, who): p.poly([(8, 24), (40, 24), (44, 35), (4, 35)], GREY); oval(p, 24, 29, 2, 2, WHT)
def mic_hand(p, who): p.line([(30, 34), (32, 24)], BLACK, 2); oval(p, 32, 22, 3, 3, DGREY); hand_at(p, 31, 30)
def beret(p, who): p.ell((12, 0, 34, 8), RED); p.rect((22, -1, 24, 1), RED)
def palette_hand(p, who): p.ell((32, 22, 47, 33), TAN); oval(p, 36, 26, 1, 1, RED); oval(p, 40, 25, 1, 1, ORG); oval(p, 43, 28, 1, 1, GRN)
def pilot(p, who): peaked_cap(DBLU, GOLD)(p, who); p.poly([(18, 21), (24, 27), (30, 21)], WHT); p.rect((14, 30, 20, 31), GOLD); p.rect((28, 30, 34, 31), GOLD)
def astro_back(p, who): oval(p, 24, 13, 13, 13, WHT)
def astro_front(p, who): ring(p, (11, 0, 37, 26), GREY, 2); p.rect((20, 28, 28, 32), RED); p.line([(14, 5), (18, 3)], WHT, 2)
def fire_helmet(p, who):
    p.chord((11, -4, 37, 18), 180, 360, RED); p.ell((6, 5, 42, 10), RED); p.rrect((20, 0, 28, 7), GOLD, 1)
def fire_coat(p, who): p.rect((10, 30, 38, 32), YEL)
def police(p, who): peaked_cap(DBLU, GOLD, BLACK)(p, who); p.poly([(30, 27), (34, 27), (32, 31)], GOLD)
def sleuth(p, who):
    p.ell((8, 2, 40, 9), BRN); p.chord((14, -6, 34, 14), 180, 360, BRN); p.rect((14, 2, 34, 4), DBRN)
    oval(p, 40, 26, 4, 4, DGREY); oval(p, 40, 26, 2, 2, ICE); p.line([(37, 29), (33, 34)], DGREY, 2)
def bearskin(p, who): p.rrect((13, -4, 35, 11), BLACK, 8); p.line([(15, 10), (16, 18)], GOLD) ; p.line([(33, 10), (32, 18)], GOLD)
def red_coat(p, who): p.rect((22, 24, 26, 36), GOLD)
def builder(p, who): hard_hat(YEL, ORG)(p, who); p.rect((12, 28, 36, 30), YEL)

ROLES = {
    'health_worker': role(front=stethoscope, shirt=WHT),
    'student': role(front=grad_cap),
    'teacher': role(back=board, front=pointer),
    'judge': role(front=gavel, shirt=BLACK),
    'farmer': role(front=lambda p, w: (straw_hat(p, w), sprig(p, w))),
    'cook': role(front=lambda p, w: (chef_hat(p, w), pan(p, w)), shirt=WHT),
    'mechanic': role(front=lambda p, w: (peaked_cap(DGREY, ORG)(p, w), wrench_hand(p, w)), shirt=DBLU),
    'factory_worker': role(front=welder, shirt=DGREY),
    'office_worker': role(front=suit_tie, shirt=DGREY),
    'scientist': role(front=goggles_flask, shirt=WHT),
    'technologist': role(front=laptop),
    'singer': role(front=mic_hand, look='open'),
    'artist': role(front=lambda p, w: (beret(p, w), palette_hand(p, w))),
    'pilot': role(front=pilot, shirt=DBLU),
    'astronaut': role(back=astro_back, front=astro_front, shirt=WHT),
    'firefighter': role(front=lambda p, w: (fire_helmet(p, w), fire_coat(p, w)), shirt=DORG),
    'police_officer': role(front=police, shirt=DBLU),
    'detective': role(front=sleuth, shirt=BRN),
    'guard': role(front=lambda p, w: (bearskin(p, w), red_coat(p, w)), shirt=RED),
    'construction_worker': role(front=builder, shirt=ORG),
}
for name, mk in ROLES.items(): three(name, mk)

def b_ninja(p):
    shoulders(p, 24, 13, 9, BLACK); oval(p, 24, 13, 10, 10, BLACK); p.rect((15, 10, 33, 15), SKN)
    p.rect((18, 12, 20, 13), BLACK); p.rect((28, 12, 30, 13), BLACK); p.line([(33, 6), (42, 2)], BLACK, 2); p.line([(33, 8), (44, 8)], BLACK, 2)

def crown_on(p, cx=24, y=-1, w=9, c=GOLD):
    p.poly([(cx - w, y + 7), (cx - w, y), (cx - w // 2, y + 4), (cx, y - 1), (cx + w // 2, y + 4), (cx + w, y), (cx + w, y + 7)], c)
    oval(p, cx, y + 4, 1, 1, RED)

def tiara(p, cx=24, y=3): p.poly([(cx - 8, y + 3), (cx - 4, y), (cx, y - 3), (cx + 4, y), (cx + 8, y + 3)], GOLD); oval(p, cx, y, 1, 1, PINKA)

def b_person_with_crown(p): bust(p, 'person'); crown_on(p)
def b_prince(p): bust(p, 'man'); crown_on(p); p.rect((10, 30, 38, 32), GOLD)
def b_princess(p): bust(p, 'woman'); tiara(p); p.rect((10, 30, 38, 32), GOLD)

def turban(p, who):
    p.chord((12, -6, 36, 16), 180, 360, ORG); p.line([(14, 2), (34, -2)], DORG, 2); p.line([(14, 5), (34, 1)], DORG, 1); oval(p, 24, 3, 2, 2, RED)
three('wearing_turban', role(front=turban), 'person_')

def b_person_with_skullcap(p): bust(p, 'person'); p.chord((16, 2, 32, 12), 180, 360, BLACK)

def b_woman_with_headscarf(p):
    p.chord((6, 4, 42, 40), 180, 360, TEAL); oval(p, 24, 13, 12, 12, TEAL); shoulders(p, 24, 13, 9, TEAL)
    oval(p, 24, 14, 8, 8, SKN); p.rect((20, 14, 22, 15), BLACK); p.rect((26, 14, 28, 15), BLACK); p.arc((20, 15, 28, 20), 20, 160, BLACK, 1)

def tux(p, who):
    p.poly([(18, 21), (24, 30), (30, 21)], WHT); p.poly([(20, 23), (24, 25), (20, 27)], BLACK); p.poly([(28, 23), (24, 25), (28, 27)], BLACK)
three('in_tuxedo', role(front=tux, shirt=BLACK), 'person_')

def veil_back(p, who): p.rrect((8, 0, 40, 36), WHT, 8)
def veil_front(p, who): oval(p, 24, 1, 3, 3, PINKA); p.poly([(18, 22), (24, 30), (30, 22)], WHT)
three('with_veil', role(back=veil_back, front=veil_front, shirt=WHT), 'person_')


# whole bodies, side on, facing left; a pose is where the joints are

def figure(p, who, pose, style=None, hair=HAIR, shirt=None, pants=PANTS, skirt=False, hr=4, belly=False):
    J = pose; sh = shirt or SHIRT.get(who, TEAL); st = style or STYLE.get(who, 'short')
    for leg in ('bl', 'fl'):
        if leg in J: p.line([J['hip']] + J[leg], pants, 4); oval(p, J[leg][-1][0] - 1, J[leg][-1][1], 2, 1, BLACK)
    if J.get('ba'): arm(p, [J['neck']] + J['ba'], sh, True, 2, 3)
    p.line([J['neck'], J['hip']], sh, 7)
    if belly: oval(p, J['hip'][0] - 4, J['hip'][1] - 5, 5, 5, sh)
    if skirt:
        hx, hy = J['hip']; p.poly([(hx - 4, hy - 3), (hx + 4, hy - 3), (hx + 6, hy + 6), (hx - 6, hy + 6)], sh)
    hx, hy = J['head']
    if st == 'long': p.rrect((hx - 1, hy - hr - 1, hx + hr + 2, hy + hr + 4), hair, 2)
    oval(p, hx, hy, hr, hr, SKN)
    if st in ('short', 'medium', 'long', 'curly', 'bunches'): p.chord((hx - hr - 1, hy - hr - 1, hx + hr + 1, hy + hr - 2), 180, 360, hair); p.rect((hx + 1, hy - 2, hx + hr + 1, hy + (2 if st != 'short' else 0)), hair)
    p.rect((hx - 2, hy - 1, hx - 1, hy), BLACK)
    if J.get('fa'): arm(p, [J['neck']] + J['fa'], sh, True, 2, 3)

POSES = {
    'walking': dict(head=(21, 5), neck=(22, 11), hip=(24, 22), fl=[(21, 28), (16, 34)], bl=[(26, 28), (30, 34)], fa=[(19, 16), (18, 21)], ba=[(26, 16), (29, 20)]),
    'standing': dict(head=(24, 5), neck=(24, 11), hip=(24, 22), fl=[(23, 28), (22, 34)], bl=[(25, 28), (26, 34)], fa=[(22, 16), (22, 22)], ba=None),
    'kneeling': dict(head=(22, 9), neck=(23, 15), hip=(24, 25), fl=[(17, 26), (17, 34)], bl=[(26, 34), (34, 34)], fa=[(20, 20), (17, 24)], ba=None),
    'running': dict(head=(17, 6), neck=(20, 11), hip=(26, 20), fl=[(19, 23), (16, 31)], bl=[(30, 27), (38, 30)], fa=[(16, 14), (12, 18)], ba=[(26, 14), (30, 18)]),
}

def pose_fn(who, pose, mirror=False, extra=None, back=None, **kw):
    def f(p):
        if back: back(p, who)
        figure(p, who, POSES[pose] if isinstance(pose, str) else pose, **kw)
        if extra: extra(p, who)
        p.mirror = mirror
    return f

for act in ('walking', 'standing', 'kneeling', 'running'):
    for w in WHO: globals()[f'b_{w}_{act}'] = pose_fn(w, act, skirt=(w == 'woman'))
for act in ('walking', 'kneeling', 'running'):
    for w in WHO: globals()[f'b_{w}_{act}_facing_right'] = pose_fn(w, act, True, skirt=(w == 'woman'))

def cane(p, who): p.line([(18, 21), (10, 34)], WHT, 2); p.line([(11, 32), (10, 34)], RED, 2)
for w in WHO:
    globals()[f'b_{w}_with_white_cane'] = pose_fn(w, 'walking', extra=cane, skirt=(w == 'woman'))
    globals()[f'b_{w}_with_white_cane_facing_right'] = pose_fn(w, 'walking', True, extra=cane, skirt=(w == 'woman'))

SEATED = dict(head=(20, 6), neck=(21, 12), hip=(24, 22), fl=[(14, 22), (14, 31)], bl=[(14, 22), (14, 31)], fa=[(17, 18), (12, 20)], ba=None)
def chair_wheels(motor):
    def f(p, who):
        ring(p, (16, 16, 36, 35), DGREY, 3); oval(p, 26, 26, 2, 2, GREY); p.line([(28, 8), (30, 22), (16, 22)], GREY, 2)
        oval(p, 12, 33, 2, 2, BLACK)
        if motor: p.rect((30, 22, 40, 30), DGREY); p.line([(14, 16), (10, 14)], BLACK, 2)
    return f
for motor, kind in ((True, 'motorized'), (False, 'manual')):
    for w in WHO:
        globals()[f'b_{w}_in_{kind}_wheelchair'] = pose_fn(w, SEATED, back=chair_wheels(motor))
        globals()[f'b_{w}_in_{kind}_wheelchair_facing_right'] = pose_fn(w, SEATED, True, back=chair_wheels(motor))


# mothers and babies, holidays, fantasy

def preg(who): return pose_fn(who, 'standing', belly=True, skirt=(who == 'woman'))
b_pregnant_woman, b_pregnant_man, b_pregnant_person = preg('woman'), preg('man'), preg('person')

def baby_in_arms(p, who, bottle=False):
    oval(p, 30, 28, 8, 5, WHT); head(p, 22, 27, 5, 'tuft'); arm(p, [(36, 34), (38, 28), (34, 24)], SHIRT.get(who, TEAL))
    if bottle: p.line([(14, 24), (20, 26)], WHT, 3); p.rect((12, 22, 14, 24), ORG)

def feeding(who, bottle):
    def f(p): bust(p, who, cy=10, r=8); baby_in_arms(p, who, bottle)
    return f
b_breast_feeding = feeding('woman', False)
b_woman_feeding_baby, b_man_feeding_baby, b_person_feeding_baby = feeding('woman', True), feeding('man', True), feeding('person', True)

def b_baby_angel(p):
    for s in (-1, 1): p.ell((24 + s * 18 - 8, 14, 24 + s * 18 + 8, 30), WHT)
    bust(p, 'baby', r=10, cy=16, shirt=WHT); ring(p, (16, 0, 32, 5), GOLD, 2)

def santa_hat(p, who): p.poly([(13, 6), (24, -4), (40, 2), (35, 6)], RED); oval(p, 40, 3, 3, 3, WHT); p.rect((12, 4, 36, 8), WHT)
b_santa_claus = role(front=santa_hat, shirt=RED, beard=lambda w: WHT, hair=WHT)('man')
b_mrs_claus = role(front=santa_hat, shirt=RED, hair=WHT)('woman')
b_mx_claus = role(front=santa_hat, shirt=RED, hair=WHT)('person')

def mask(c): return lambda p, w: (p.rect((15, 11, 33, 15), c), p.rect((18, 12, 20, 13), WHT), p.rect((28, 12, 30, 13), WHT))
def cape(c): return lambda p, w: p.poly([(4, 36), (12, 22), (36, 22), (44, 36)], c)
def emblem(c): return lambda p, w: star(p, 24, 30, 4, c)
three('superhero', role(back=cape(RED), front=lambda p, w: (mask(DBLU)(p, w), emblem(YEL)(p, w)), shirt=TBLUE))
three('supervillain', role(back=cape(BLACK), front=lambda p, w: (mask(BLACK)(p, w), emblem(RED)(p, w)), shirt=PUR, look='frown'))

def wizard_hat(p, who): p.poly([(12, 6), (26, -6), (36, 6)], PUR); p.ell((8, 3, 40, 9), PUR); star(p, 24, 1, 3, YEL)
three('mage', role(front=lambda p, w: (wizard_hat(p, w), p.line([(40, 36), (44, 14)], BRN, 2)), shirt=PUR, beard=lambda w: WHT if w != 'woman' else None, hair=WHT))

def wings(c):
    def f(p, who):
        for s in (-1, 1): p.ell((24 + s * 16 - 8, 14, 24 + s * 16 + 8, 32), c); p.ell((24 + s * 18 - 5, 4, 24 + s * 18 + 5, 18), c)
    return f
three('fairy', role(back=wings(ICE), front=lambda p, w: sparkle(p, 40, 30, 4, YEL), shirt=PINKA))

def vamp_collar(p, who):
    p.poly([(8, 36), (10, 20), (18, 24), (24, 36)], BLACK); p.poly([(40, 36), (38, 20), (30, 24), (24, 36)], BLACK)
    p.poly([(21, 19), (22, 21), (23, 19)], WHT); p.poly([(25, 19), (26, 21), (27, 19)], WHT)
three('vampire', role(front=vamp_collar, shirt=RED, hair=BLACK, look='flat'))

def tail(c):
    def f(p, who): p.poly([(8, 36), (14, 26), (34, 26), (40, 36)], c); p.poly([(38, 30), (46, 24), (46, 36)], c)
    return f
b_merperson = role(front=tail(TEAL), shirt=TEAL)('person')
b_merman = role(front=tail(TEAL), shirt=TEAL)('man')
b_mermaid = role(front=lambda p, w: (tail(TEAL)(p, w), oval(p, 18, 26, 3, 2, PINKA), oval(p, 30, 26, 3, 2, PINKA)), shirt=TEAL)('woman')

def elf_ears(p, who):
    for s in (-1, 1): p.poly([(24 + s * 9, 10), (24 + s * 16, 4), (24 + s * 9, 16)], SKN)
three('elf', role(back=elf_ears, shirt=GRN, hair=BLOND))

def genie_tail(p, who): p.poly([(12, 22), (36, 22), (30, 36), (20, 32)], SEA); oval(p, 24, 3, 2, 2, RED)
three('genie', role(front=genie_tail, shirt=SEA, style=lambda w: 'bald' if w == 'man' else None))

three('zombie', role(skin=SICK, shirt=DGREY, hair=DGRN, look='frown',
                     front=lambda p, w: (p.line([(4, 34), (10, 26)], SICK, 4), p.line([(44, 34), (38, 26)], SICK, 4))))

def b_troll(p):
    bust(p, 'person', skin=LGRN, shirt=BRN, style='bald', look='open')
    for x in (16, 20, 24, 28, 32): p.line([(x, 4), (x + (x - 24) // 3, -2)], ORG, 2)
    oval(p, 24, 16, 3, 2, DGRN)

def b_hairy_creature(p):
    p.ell((8, 2, 40, 36), BRN)
    for x in range(10, 40, 4): p.line([(x, 4 + abs(24 - x) // 3), (x - 1, 0 + abs(24 - x) // 3)], BRN, 2)
    p.ell((14, 8, 34, 24), FUR); p.rect((18, 13, 20, 15), BLACK); p.rect((28, 13, 30, 15), BLACK); p.arc((20, 16, 28, 22), 20, 160, BLACK, 1)

def massage(who):
    def f(p):
        p.rect((0, 26, 48, 36), WHT); head(p, 24, 20, 9, STYLE[who] if STYLE[who] != 'long' else 'medium', look='flat')
        for x in (12, 36): p.rrect((x - 5, 6, x + 5, 16), SKN, 4)
    return f
for w in WHO: globals()[f'b_{w}_getting_massage'] = massage(w)

def haircut(who):
    def f(p):
        bust(p, who, shirt=WHT); p.line([(34, 4), (42, 12)], SILVER, 2); p.line([(34, 12), (42, 4)], SILVER, 2)
        for y in (2, 14): ring(p, (42, y - 2, 46, y + 2), RED, 1)
    return f
for w in WHO: globals()[f'b_{w}_getting_haircut'] = haircut(w)
# dancing, resting and sport: whole figures in a pose, with a thing or a place around them

WATER = SEA

def fig(who, J, mirror=False, back=None, extra=None, flip=False, **kw):
    def f(p):
        if back: back(p, who)
        figure(p, who, J, **kw)
        if extra: extra(p, who)
        p.mirror, p.flip = mirror, flip
    return f

def each(name, make, prefix='person_'):
    for w in WHO: globals()[f"b_{prefix if w == 'person' else w + '_'}{name}"] = make(w)

def b_ballet_dancer(p):
    figure(p, 'person', dict(head=(24, 9), neck=(24, 14), hip=(24, 22), fl=[(24, 28), (24, 34)], bl=[(30, 24), (37, 20)],
                             fa=[(18, 8), (21, 2)], ba=[(30, 8), (27, 2)]), shirt=PINKA, pants=PINKA)
    p.ell((14, 18, 34, 23), PINKA)

def b_woman_dancing(p):
    figure(p, 'woman', dict(head=(22, 6), neck=(23, 12), hip=(25, 21), fl=[(23, 28), (22, 34)], bl=[(30, 26), (37, 30)],
                            fa=[(18, 8), (14, 2)], ba=[(29, 15), (33, 19)]), shirt=RED, skirt=True)
    p.poly([(21, 18), (29, 18), (36, 28), (16, 28)], RED)

def b_man_dancing(p):
    figure(p, 'man', dict(head=(24, 6), neck=(24, 12), hip=(24, 21), fl=[(19, 27), (16, 34)], bl=[(29, 27), (32, 34)],
                          fa=[(19, 10), (14, 4)], ba=[(29, 15), (31, 20)]), shirt=WHT, pants=BLACK)

def b_person_in_suit_levitating(p):
    p.ell((14, 31, 34, 35), DGREY)
    figure(p, 'man', dict(head=(24, 6), neck=(24, 11), hip=(24, 19), fl=[(23, 24), (22, 28)], bl=[(25, 24), (26, 28)],
                          fa=[(21, 14), (20, 19)]), shirt=BLACK, pants=BLACK)
    p.rect((18, 1, 30, 2), BLACK); p.rect((20, -2, 28, 1), BLACK)

def bunny(who):
    def f(p):
        for cx in (13, 35):
            for dx in (-3, 3): p.ell((cx + dx - 2, -6, cx + dx + 2, 8), BLACK); p.ell((cx + dx - 1, -4, cx + dx + 1, 6), PINKA)
            bust(p, who, cx=cx, cy=15, r=7, shirt=BLACK)
    return f
b_people_with_bunny_ears, b_men_with_bunny_ears, b_women_with_bunny_ears = bunny('person'), bunny('man'), bunny('woman')

def steamy(p, who):
    for x in (6, 42):
        for y in (8, 20): p.arc((x - 3, y - 4, x + 3, y + 4), 90, 270, WHT, 2) if x < 24 else p.arc((x - 3, y - 4, x + 3, y + 4), 270, 450, WHT, 2)
    p.chord((14, 0, 34, 14), 180, 360, WHT)
each('in_steamy_room', lambda w: people_fn(w, shirt=YEL, look='flat', extra=steamy), 'person_')

def wall(p, who):
    p.rect((34, 0, 48, 36), STONE)
    for (x, y, c) in ((38, 6, RED), (44, 14, GRN), (37, 22, ORG), (43, 30, RED)): oval(p, x, y, 1, 1, c)
CLIMB = dict(head=(26, 8), neck=(26, 14), hip=(24, 24), fa=[(30, 9), (34, 5)], ba=[(29, 17), (34, 15)],
             fl=[(30, 26), (33, 31)], bl=[(21, 30), (24, 35)])
each('climbing', lambda w: fig(w, CLIMB, back=wall, skirt=False), 'person_')

def b_person_fencing(p):
    figure(p, 'person', dict(head=(28, 7), neck=(27, 13), hip=(28, 22), fl=[(22, 27), (18, 34)], bl=[(33, 28), (38, 34)],
                             fa=[(22, 15), (16, 14)], ba=[(32, 12), (36, 8)]), shirt=WHT, pants=WHT, hair=DGREY)
    p.line([(16, 14), (2, 11)], SILVER, 1); p.rect((15, 12, 16, 16), DGREY); oval(p, 26, 7, 4, 4, DGREY)

def b_horse_racing(p):
    p.ell((10, 14, 36, 26), BRN)
    for (x0, x1) in ((12, 10), (18, 17), (28, 31), (33, 38)): p.line([(x0, 23), (x1, 34)], BRN, 3)
    p.poly([(10, 18), (4, 8), (0, 10), (6, 22)], BRN); p.line([(36, 18), (42, 24)], DBRN, 3); p.poly([(5, 8), (11, 12), (9, 16)], DBRN)
    p.line([(24, 14), (20, 6)], RED, 4); p.line([(24, 15), (22, 20)], WHT, 3); oval(p, 19, 4, 3, 3, SKN); p.chord((15, 0, 23, 6), 180, 360, GRN)
    p.line([(19, 9), (12, 12)], RED, 2)

def b_skier(p):
    p.poly([(0, 36), (48, 22), (48, 36)], WHT)
    figure(p, 'person', dict(head=(20, 8), neck=(22, 13), hip=(28, 20), fl=[(22, 24), (24, 30)], bl=[(30, 25), (31, 29)],
                             fa=[(18, 18), (14, 20)], ba=None), shirt=RED, pants=DBLU, style='bald')
    p.chord((15, 3, 25, 11), 180, 360, ORG)
    p.line([(10, 34), (40, 26)], DGREY, 2); p.line([(14, 20), (10, 30)], BLACK, 1)

def b_snowboarder(p):
    p.poly([(0, 36), (48, 24), (48, 36)], WHT)
    figure(p, 'person', dict(head=(24, 6), neck=(24, 12), hip=(25, 21), fl=[(21, 25), (20, 30)], bl=[(29, 25), (31, 28)],
                             fa=[(18, 14), (12, 14)], ba=[(30, 14), (36, 14)]), shirt=GRN, pants=DGREY, style='bald')
    p.chord((19, 1, 29, 9), 180, 360, BLACK); p.line([(13, 32), (38, 26)], ORG, 3)

def golf(p, who):
    p.line([(17, 20), (8, 32)], SILVER, 1); p.rect((6, 32, 10, 33), SILVER); oval(p, 12, 33, 1, 1, WHT)
    p.rect((0, 34, 48, 36), GRN)
GOLF = dict(head=(22, 7), neck=(24, 13), hip=(26, 22), fl=[(24, 28), (22, 34)], bl=[(29, 28), (30, 34)], fa=[(20, 17), (17, 20)])
each('golfing', lambda w: fig(w, GOLF, extra=golf, skirt=(w == 'woman')), 'person_')

def surf(p, who):
    p.rect((0, 30, 48, 36), WATER); p.chord((26, 10, 60, 50), 180, 270, WATER); p.chord((30, 14, 60, 50), 180, 270, WHT)
    p.line([(8, 30), (34, 28)], ORG, 3)
SURF = dict(head=(20, 6), neck=(21, 12), hip=(22, 20), fl=[(17, 24), (16, 28)], bl=[(27, 24), (28, 27)],
            fa=[(16, 13), (10, 12)], ba=[(26, 13), (31, 10)])
each('surfing', lambda w: fig(w, SURF, extra=surf), 'person_')

def rowing(who):
    def f(p):
        bust(p, who, cx=24, cy=11, r=7)
        p.line([(6, 12), (40, 36)], BRN, 2); hand_at(p, 18, 21, 2)
        p.poly([(0, 24), (48, 24), (42, 32), (6, 32)], RED); p.rect((0, 32, 48, 36), WATER)
    return f
each('rowing_boat', rowing)

def swim(who):
    def f(p):
        p.rect((0, 18, 48, 36), WATER)
        head(p, 20, 18, 7, STYLE.get(who, 'short') if STYLE.get(who) != 'long' else 'medium', look='flat')
        p.rect((0, 20, 48, 36), WATER); p.line([(28, 18), (34, 8), (42, 14)], SHIRT.get(who, TEAL), 3); hand_at(p, 42, 15, 2)
        for x in (4, 30): p.arc((x, 22, x + 10, 28), 200, 340, WHT, 1)
    return f
each('swimming', swim)

def bounce(p, who): oval(p, 16, 28, 4, 4, ORG); p.line([(12, 28), (20, 28)], DORG, 1)
BOUNCE = dict(head=(26, 6), neck=(26, 12), hip=(26, 21), fl=[(23, 27), (22, 34)], bl=[(29, 27), (31, 34)], fa=[(20, 16), (17, 22)])
each('bouncing_ball', lambda w: fig(w, BOUNCE, extra=bounce, skirt=(w == 'woman')), 'person_')

def lift(who):
    def f(p):
        bust(p, who, cy=17, r=8)
        for s in (-1, 1): arm(p, [(24 + s * 12, 26), (24 + s * 15, 14), (24 + s * 14, 6)], SHIRT.get(who, TEAL), True, 2)
        p.line([(2, 5), (46, 5)], DGREY, 2)
        for x in (4, 44): p.rect((x - 2, 0, x + 2, 10), BLACK)
    return f
each('lifting_weights', lift)

def bike(mountain):
    def f(p, who):
        for x in (10, 38): ring(p, (x - 8, 22, x + 8, 36), BLACK, 2)
        p.line([(10, 29), (20, 20), (32, 20), (38, 29)], RED, 2); p.line([(24, 29), (20, 20)], RED, 2); p.line([(30, 16), (33, 20)], DGREY, 2)
        if mountain: p.chord((15, -2, 27, 8), 180, 360, LGRN)
    return f
BIKE = dict(head=(20, 6), neck=(23, 11), hip=(30, 16), fl=[(26, 22), (24, 29)], bl=[(30, 24), (24, 29)], fa=[(28, 14), (32, 16)])
BIKE2 = dict(head=(21, 3), neck=(24, 8), hip=(30, 14), fl=[(26, 20), (24, 28)], bl=[(30, 22), (24, 28)], fa=[(28, 12), (32, 16)])
each('biking', lambda w: fig(w, BIKE, back=bike(False)), 'person_')
each('mountain_biking', lambda w: fig(w, BIKE2, extra=bike(True)), 'person_')

CART = dict(head=(24, 7), neck=(24, 13), hip=(24, 22), fl=[(18, 28), (12, 34)], bl=[(30, 28), (36, 34)], fa=[(16, 10), (10, 6)], ba=[(32, 10), (38, 6)])
each('cartwheeling', lambda w: fig(w, CART, flip=True, style='bald'), 'person_')

def wrestle(a, b):
    def f(p):
        figure(p, a, dict(head=(14, 8), neck=(15, 14), hip=(14, 24), fl=[(12, 29), (8, 35)], bl=[(17, 29), (18, 35)], fa=[(22, 14), (26, 18)]), skirt=False)
        figure(p, b, dict(head=(34, 8), neck=(33, 14), hip=(34, 24), fl=[(36, 29), (40, 35)], bl=[(31, 29), (30, 35)], fa=[(26, 13), (22, 18)]),
               shirt=ORG if a == b else None, skirt=False)
        p.mirror = False
    return f
b_people_wrestling, b_men_wrestling, b_women_wrestling = wrestle('person', 'person'), wrestle('man', 'man'), wrestle('woman', 'woman')

def polo(who):
    def f(p):
        p.rect((0, 20, 48, 36), WATER); head(p, 20, 18, 7, 'bald', look='flat'); p.chord((12, 9, 28, 21), 180, 360, SHIRT.get(who, TEAL))
        p.rect((0, 21, 48, 36), WATER); p.line([(26, 20), (34, 12), (36, 6)], SKN, 3); oval(p, 38, 4, 4, 4, WHT); p.line([(34, 4), (42, 4)], RED, 1)
        p.arc((6, 23, 34, 29), 200, 340, WHT, 1)
    return f
each('playing_water_polo', polo)

def handball(p, who): oval(p, 37, 4, 3, 3, ORG)
HAND = dict(head=(22, 8), neck=(23, 14), hip=(22, 23), fl=[(16, 26), (14, 32)], bl=[(26, 28), (28, 33)], fa=[(18, 19), (15, 23)], ba=[(29, 10), (34, 6)])
each('playing_handball', lambda w: fig(w, HAND, extra=handball, skirt=False))

def juggle(p, who):
    for (x, y, c) in ((14, 4, RED), (24, 1, GRN), (34, 4, PUR)): oval(p, x, y, 2, 2, c)
JUGGLE = dict(head=(24, 11), neck=(24, 17), hip=(24, 26), fl=[(22, 31), (20, 36)], bl=[(26, 31), (28, 36)], fa=[(18, 20), (14, 14)], ba=[(30, 20), (34, 14)])
each('juggling', lambda w: fig(w, JUGGLE, extra=juggle, skirt=(w == 'woman')))

def lotus(who):
    def f(p):
        sh = SHIRT.get(who, TEAL)
        p.ell((8, 26, 40, 34), PANTS)
        figure(p, who, dict(head=(24, 6), neck=(24, 12), hip=(24, 24)), style=STYLE.get(who) if STYLE.get(who) != 'long' else 'medium')
        for s in (-1, 1): arm(p, [(24 + s * 3, 14), (24 + s * 9, 20), (24 + s * 12, 27)], sh, True, 2, 3)
        p.mirror = False
    return f
each('in_lotus_position', lotus)

def b_person_taking_bath(p):
    head(p, 18, 16, 7, 'short', look='flat')
    for (x, y) in ((26, 16), (32, 12), (40, 15), (10, 20), (36, 20)): oval(p, x, y, 3, 3, WHT)
    p.rrect((2, 20, 46, 32), WHT, 3); p.rect((2, 20, 46, 22), GREY); p.rect((8, 32, 10, 36), GREY); p.rect((38, 32, 40, 36), GREY)
    p.rect((42, 6, 44, 20), SILVER); p.rect((38, 6, 44, 8), SILVER)

def b_person_in_bed(p):
    p.rect((2, 10, 6, 36), BRN); p.rect((42, 18, 46, 36), BRN); p.rect((6, 22, 42, 28), WHT)
    p.rrect((8, 14, 20, 22), WHT, 3); head(p, 14, 17, 5, 'short', face=False); p.line([(11, 18), (13, 18)], BLACK); p.line([(15, 18), (17, 18)], BLACK)
    p.rrect((16, 18, 44, 30), TBLUE, 2); p.rect((6, 30, 42, 32), BRN)


# couples and families

def holding(a, b):
    def f(p):
        figure(p, a, dict(head=(13, 6), neck=(13, 12), hip=(13, 22), fl=[(12, 28), (11, 34)], bl=[(14, 28), (15, 34)], fa=[(17, 18), (22, 22)]),
               skirt=(a == 'woman'))
        figure(p, b, dict(head=(35, 6), neck=(35, 12), hip=(35, 22), fl=[(34, 28), (33, 34)], bl=[(36, 28), (37, 34)], fa=[(31, 18), (26, 22)]),
               skirt=(b == 'woman'), shirt=ORG if a == b else None)
    return f
b_people_holding_hands, b_women_holding_hands = holding('person', 'person'), holding('woman', 'woman')
b_woman_and_man_holding_hands, b_men_holding_hands = holding('woman', 'man'), holding('man', 'man')

def couple(a, b, kiss):
    def f(p):
        sa, sb = SHIRT[a], (ORG if a == b else SHIRT[b])
        if kiss:
            bust(p, a, cx=13, cy=17, r=8, shirt=sa, face=False); bust(p, b, cx=35, cy=17, r=8, shirt=sb, face=False)
            for (x, d) in ((17, 1), (31, -1)): p.rect((x - 1, 15, x, 16), BLACK)
            heart(p, 24, 3, 5, RED); p.ell((21, 18, 27, 22), RED)
        else:
            bust(p, a, cx=12, cy=17, r=8, shirt=sa); bust(p, b, cx=36, cy=17, r=8, shirt=sb); heart(p, 24, 4, 6, RED)
    return f
b_kiss, b_kiss_woman_man, b_kiss_man_man, b_kiss_woman_woman = (couple('person', 'person', 1), couple('woman', 'man', 1),
                                                                couple('man', 'man', 1), couple('woman', 'woman', 1))
b_couple_with_heart, b_couple_with_heart_woman_man, b_couple_with_heart_man_man, b_couple_with_heart_woman_woman = (
    couple('person', 'person', 0), couple('woman', 'man', 0), couple('man', 'man', 0), couple('woman', 'woman', 0))

ALT = {'man': DBLU, 'woman': PLUM, 'boy': DGRN, 'girl': PINKA, 'adult': DGREY, 'child': GREY}

def family(*members, grey=False):
    adults = [m for m in members if m in ('man', 'woman', 'adult')]; kids = [m for m in members if m not in adults]
    def f(p):
        seen = set()
        def colour(m):
            c = ALT[m] if m in seen else SHIRT.get(m, TEAL); seen.add(m); return c
        ax = [24] if len(adults) == 1 else [13, 35]
        if len(adults) == 1: ax = [14]
        kx = {1: [24] if len(adults) == 2 else [36], 2: [16, 32] if len(adults) == 2 else [30, 42]}[len(kids)]
        greys = [DGREY, GREY], [SILVER, DGREY if len(adults) == 2 else GREY]
        for i, (m, x) in enumerate(zip(adults, ax)):
            if grey: silhouette(p, x, 10, 7, greys[0][i])
            else: bust(p, m, cx=x, cy=10, r=7, shirt=colour(m))
        for i, (m, x) in enumerate(zip(kids, kx)):
            if grey: silhouette(p, x, 24, 5, greys[1][i])
            else: bust(p, m, cx=x, cy=24, r=5, shirt=colour(m))
    return f

for combo in ('man_woman_boy', 'man_woman_girl', 'man_woman_girl_boy', 'man_woman_boy_boy', 'man_woman_girl_girl',
              'man_man_boy', 'man_man_girl', 'man_man_girl_boy', 'man_man_boy_boy', 'man_man_girl_girl',
              'woman_woman_boy', 'woman_woman_girl', 'woman_woman_girl_boy', 'woman_woman_boy_boy', 'woman_woman_girl_girl',
              'man_boy', 'man_boy_boy', 'man_girl', 'man_girl_boy', 'man_girl_girl',
              'woman_boy', 'woman_boy_boy', 'woman_girl', 'woman_girl_boy', 'woman_girl_girl'):
    globals()['b_family_' + combo] = family(*combo.split('_'))
b_family = family('man', 'woman', 'boy')
b_family_adult_adult_child = family('adult', 'adult', 'child', grey=True)
b_family_adult_adult_child_child = family('adult', 'adult', 'child', 'child', grey=True)
b_family_adult_child = family('adult', 'child', grey=True)
b_family_adult_child_child = family('adult', 'child', 'child', grey=True)

def silhouette(p, cx, cy, r, c): shoulders(p, cx, cy, r, c); oval(p, cx, cy, r, r, c)

def b_speaking_head(p):
    p.poly([(22, 36), (22, 26), (16, 22), (18, 16), (16, 12), (20, 4), (30, 0), (40, 4), (42, 14), (40, 24), (42, 36)], DGREY)
    for r in (4, 8, 12): p.arc((14 - r, 18 - r, 14 + r, 18 + r), 140, 220, BLACK, 2)

def b_bust_in_silhouette(p): silhouette(p, 24, 13, 9, DGREY)
def b_busts_in_silhouette(p): silhouette(p, 32, 11, 8, GREY); silhouette(p, 18, 15, 8, DGREY)

def b_people_hugging(p):
    silhouette(p, 31, 12, 7, ORG); silhouette(p, 17, 13, 7, TBLUE)
    p.line([(20, 25), (34, 22)], TBLUE, 3); p.line([(30, 30), (14, 27)], ORG, 3)

def foot(p, x, y, c):
    p.ell((x - 4, y, x + 4, y + 14), c)
    for (dx, dy) in ((-4, -3), (-1, -4), (2, -3), (5, -1)): p.rect((x + dx - 1, y + dy - 1, x + dx + 1, y + dy + 1), c)
def b_footprints(p): foot(p, 16, 18, BLACK); foot(p, 32, 8, BLACK)

def b_fingerprint(p):
    for r in (3, 6, 9, 12, 15): p.arc((24 - r, 18 - r, 24 + r, 18 + r + 4), 190, 350 + (0 if r % 2 else 120), PUR, 2)
    for r in (6, 12): p.arc((24 - r, 18 - r, 24 + r, 18 + r + 4), 20, 160, PUR, 2)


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
    # People & Body: the body parts, people, roles, fantasy people, activities, sports, couples and families
    ('writing_hand', b_writing_hand), ('nail_polish', b_nail_polish), ('selfie', b_selfie),
    ('flexed_biceps', b_flexed_biceps), ('mechanical_arm', b_mechanical_arm), ('mechanical_leg', b_mechanical_leg),
    ('leg', b_leg), ('foot', b_foot), ('ear', b_ear), ('ear_with_hearing_aid', b_ear_with_hearing_aid),
    ('nose', b_nose), ('brain', b_brain), ('anatomical_heart', b_anatomical_heart), ('lungs', b_lungs),
    ('tooth', b_tooth), ('bone', b_bone), ('eyes', b_eyes), ('eye', b_eye), ('tongue', b_tongue), ('mouth', b_mouth),
    ('biting_lip', b_biting_lip), ('baby', b_baby), ('child', b_child), ('boy', b_boy), ('girl', b_girl),
    ('person', b_person), ('person_blond_hair', b_person_blond_hair), ('man', b_man),
    ('person_beard', b_person_beard), ('man_beard', b_man_beard), ('woman_beard', b_woman_beard),
    ('man_red_hair', b_man_red_hair), ('man_curly_hair', b_man_curly_hair), ('man_white_hair', b_man_white_hair),
    ('man_bald', b_man_bald), ('woman', b_woman), ('woman_red_hair', b_woman_red_hair),
    ('person_red_hair', b_person_red_hair), ('woman_curly_hair', b_woman_curly_hair),
    ('person_curly_hair', b_person_curly_hair), ('woman_white_hair', b_woman_white_hair),
    ('person_white_hair', b_person_white_hair), ('woman_bald', b_woman_bald), ('person_bald', b_person_bald),
    ('woman_blond_hair', b_woman_blond_hair), ('man_blond_hair', b_man_blond_hair), ('older_person', b_older_person),
    ('old_man', b_old_man), ('old_woman', b_old_woman), ('person_frowning', b_person_frowning),
    ('man_frowning', b_man_frowning), ('woman_frowning', b_woman_frowning), ('person_pouting', b_person_pouting),
    ('man_pouting', b_man_pouting), ('woman_pouting', b_woman_pouting),
    ('person_gesturing_no', b_person_gesturing_no), ('man_gesturing_no', b_man_gesturing_no),
    ('woman_gesturing_no', b_woman_gesturing_no), ('person_gesturing_ok', b_person_gesturing_ok),
    ('man_gesturing_ok', b_man_gesturing_ok), ('woman_gesturing_ok', b_woman_gesturing_ok),
    ('person_tipping_hand', b_person_tipping_hand), ('man_tipping_hand', b_man_tipping_hand),
    ('woman_tipping_hand', b_woman_tipping_hand), ('person_raising_hand', b_person_raising_hand),
    ('man_raising_hand', b_man_raising_hand), ('woman_raising_hand', b_woman_raising_hand),
    ('deaf_person', b_deaf_person), ('deaf_man', b_deaf_man), ('deaf_woman', b_deaf_woman),
    ('person_bowing', b_person_bowing), ('man_bowing', b_man_bowing), ('woman_bowing', b_woman_bowing),
    ('person_facepalming', b_person_facepalming), ('man_facepalming', b_man_facepalming),
    ('woman_facepalming', b_woman_facepalming), ('person_shrugging', b_person_shrugging),
    ('man_shrugging', b_man_shrugging), ('woman_shrugging', b_woman_shrugging), ('health_worker', b_health_worker),
    ('man_health_worker', b_man_health_worker), ('woman_health_worker', b_woman_health_worker),
    ('student', b_student), ('man_student', b_man_student), ('woman_student', b_woman_student),
    ('teacher', b_teacher), ('man_teacher', b_man_teacher), ('woman_teacher', b_woman_teacher), ('judge', b_judge),
    ('man_judge', b_man_judge), ('woman_judge', b_woman_judge), ('farmer', b_farmer), ('man_farmer', b_man_farmer),
    ('woman_farmer', b_woman_farmer), ('cook', b_cook), ('man_cook', b_man_cook), ('woman_cook', b_woman_cook),
    ('mechanic', b_mechanic), ('man_mechanic', b_man_mechanic), ('woman_mechanic', b_woman_mechanic),
    ('factory_worker', b_factory_worker), ('man_factory_worker', b_man_factory_worker),
    ('woman_factory_worker', b_woman_factory_worker), ('office_worker', b_office_worker),
    ('man_office_worker', b_man_office_worker), ('woman_office_worker', b_woman_office_worker),
    ('scientist', b_scientist), ('man_scientist', b_man_scientist), ('woman_scientist', b_woman_scientist),
    ('technologist', b_technologist), ('man_technologist', b_man_technologist),
    ('woman_technologist', b_woman_technologist), ('singer', b_singer), ('man_singer', b_man_singer),
    ('woman_singer', b_woman_singer), ('artist', b_artist), ('man_artist', b_man_artist),
    ('woman_artist', b_woman_artist), ('pilot', b_pilot), ('man_pilot', b_man_pilot), ('woman_pilot', b_woman_pilot),
    ('astronaut', b_astronaut), ('man_astronaut', b_man_astronaut), ('woman_astronaut', b_woman_astronaut),
    ('firefighter', b_firefighter), ('man_firefighter', b_man_firefighter),
    ('woman_firefighter', b_woman_firefighter), ('police_officer', b_police_officer),
    ('man_police_officer', b_man_police_officer), ('woman_police_officer', b_woman_police_officer),
    ('detective', b_detective), ('man_detective', b_man_detective), ('woman_detective', b_woman_detective),
    ('guard', b_guard), ('man_guard', b_man_guard), ('woman_guard', b_woman_guard), ('ninja', b_ninja),
    ('construction_worker', b_construction_worker), ('man_construction_worker', b_man_construction_worker),
    ('woman_construction_worker', b_woman_construction_worker), ('person_with_crown', b_person_with_crown),
    ('prince', b_prince), ('princess', b_princess), ('person_wearing_turban', b_person_wearing_turban),
    ('man_wearing_turban', b_man_wearing_turban), ('woman_wearing_turban', b_woman_wearing_turban),
    ('person_with_skullcap', b_person_with_skullcap), ('woman_with_headscarf', b_woman_with_headscarf),
    ('person_in_tuxedo', b_person_in_tuxedo), ('man_in_tuxedo', b_man_in_tuxedo),
    ('woman_in_tuxedo', b_woman_in_tuxedo), ('person_with_veil', b_person_with_veil),
    ('man_with_veil', b_man_with_veil), ('woman_with_veil', b_woman_with_veil), ('pregnant_woman', b_pregnant_woman),
    ('pregnant_man', b_pregnant_man), ('pregnant_person', b_pregnant_person), ('breast_feeding', b_breast_feeding),
    ('woman_feeding_baby', b_woman_feeding_baby), ('man_feeding_baby', b_man_feeding_baby),
    ('person_feeding_baby', b_person_feeding_baby), ('baby_angel', b_baby_angel), ('santa_claus', b_santa_claus),
    ('mrs_claus', b_mrs_claus), ('mx_claus', b_mx_claus), ('superhero', b_superhero),
    ('man_superhero', b_man_superhero), ('woman_superhero', b_woman_superhero), ('supervillain', b_supervillain),
    ('man_supervillain', b_man_supervillain), ('woman_supervillain', b_woman_supervillain), ('mage', b_mage),
    ('man_mage', b_man_mage), ('woman_mage', b_woman_mage), ('fairy', b_fairy), ('man_fairy', b_man_fairy),
    ('woman_fairy', b_woman_fairy), ('vampire', b_vampire), ('man_vampire', b_man_vampire),
    ('woman_vampire', b_woman_vampire), ('merperson', b_merperson), ('merman', b_merman), ('mermaid', b_mermaid),
    ('elf', b_elf), ('man_elf', b_man_elf), ('woman_elf', b_woman_elf), ('genie', b_genie),
    ('man_genie', b_man_genie), ('woman_genie', b_woman_genie), ('zombie', b_zombie), ('man_zombie', b_man_zombie),
    ('woman_zombie', b_woman_zombie), ('troll', b_troll), ('hairy_creature', b_hairy_creature),
    ('person_getting_massage', b_person_getting_massage), ('man_getting_massage', b_man_getting_massage),
    ('woman_getting_massage', b_woman_getting_massage), ('person_getting_haircut', b_person_getting_haircut),
    ('man_getting_haircut', b_man_getting_haircut), ('woman_getting_haircut', b_woman_getting_haircut),
    ('person_walking', b_person_walking), ('man_walking', b_man_walking), ('woman_walking', b_woman_walking),
    ('person_walking_facing_right', b_person_walking_facing_right),
    ('woman_walking_facing_right', b_woman_walking_facing_right),
    ('man_walking_facing_right', b_man_walking_facing_right), ('person_standing', b_person_standing),
    ('man_standing', b_man_standing), ('woman_standing', b_woman_standing), ('person_kneeling', b_person_kneeling),
    ('man_kneeling', b_man_kneeling), ('woman_kneeling', b_woman_kneeling),
    ('person_kneeling_facing_right', b_person_kneeling_facing_right),
    ('woman_kneeling_facing_right', b_woman_kneeling_facing_right),
    ('man_kneeling_facing_right', b_man_kneeling_facing_right), ('person_with_white_cane', b_person_with_white_cane),
    ('person_with_white_cane_facing_right', b_person_with_white_cane_facing_right),
    ('man_with_white_cane', b_man_with_white_cane),
    ('man_with_white_cane_facing_right', b_man_with_white_cane_facing_right),
    ('woman_with_white_cane', b_woman_with_white_cane),
    ('woman_with_white_cane_facing_right', b_woman_with_white_cane_facing_right),
    ('person_in_motorized_wheelchair', b_person_in_motorized_wheelchair),
    ('person_in_motorized_wheelchair_facing_right', b_person_in_motorized_wheelchair_facing_right),
    ('man_in_motorized_wheelchair', b_man_in_motorized_wheelchair),
    ('man_in_motorized_wheelchair_facing_right', b_man_in_motorized_wheelchair_facing_right),
    ('woman_in_motorized_wheelchair', b_woman_in_motorized_wheelchair),
    ('woman_in_motorized_wheelchair_facing_right', b_woman_in_motorized_wheelchair_facing_right),
    ('person_in_manual_wheelchair', b_person_in_manual_wheelchair),
    ('person_in_manual_wheelchair_facing_right', b_person_in_manual_wheelchair_facing_right),
    ('man_in_manual_wheelchair', b_man_in_manual_wheelchair),
    ('man_in_manual_wheelchair_facing_right', b_man_in_manual_wheelchair_facing_right),
    ('woman_in_manual_wheelchair', b_woman_in_manual_wheelchair),
    ('woman_in_manual_wheelchair_facing_right', b_woman_in_manual_wheelchair_facing_right),
    ('person_running', b_person_running), ('man_running', b_man_running), ('woman_running', b_woman_running),
    ('person_running_facing_right', b_person_running_facing_right),
    ('woman_running_facing_right', b_woman_running_facing_right),
    ('man_running_facing_right', b_man_running_facing_right), ('ballet_dancer', b_ballet_dancer),
    ('woman_dancing', b_woman_dancing), ('man_dancing', b_man_dancing),
    ('person_in_suit_levitating', b_person_in_suit_levitating), ('people_with_bunny_ears', b_people_with_bunny_ears),
    ('men_with_bunny_ears', b_men_with_bunny_ears), ('women_with_bunny_ears', b_women_with_bunny_ears),
    ('person_in_steamy_room', b_person_in_steamy_room), ('man_in_steamy_room', b_man_in_steamy_room),
    ('woman_in_steamy_room', b_woman_in_steamy_room), ('person_climbing', b_person_climbing),
    ('man_climbing', b_man_climbing), ('woman_climbing', b_woman_climbing), ('person_fencing', b_person_fencing),
    ('horse_racing', b_horse_racing), ('skier', b_skier), ('snowboarder', b_snowboarder),
    ('person_golfing', b_person_golfing), ('man_golfing', b_man_golfing), ('woman_golfing', b_woman_golfing),
    ('person_surfing', b_person_surfing), ('man_surfing', b_man_surfing), ('woman_surfing', b_woman_surfing),
    ('person_rowing_boat', b_person_rowing_boat), ('man_rowing_boat', b_man_rowing_boat),
    ('woman_rowing_boat', b_woman_rowing_boat), ('person_swimming', b_person_swimming),
    ('man_swimming', b_man_swimming), ('woman_swimming', b_woman_swimming),
    ('person_bouncing_ball', b_person_bouncing_ball), ('man_bouncing_ball', b_man_bouncing_ball),
    ('woman_bouncing_ball', b_woman_bouncing_ball), ('person_lifting_weights', b_person_lifting_weights),
    ('man_lifting_weights', b_man_lifting_weights), ('woman_lifting_weights', b_woman_lifting_weights),
    ('person_biking', b_person_biking), ('man_biking', b_man_biking), ('woman_biking', b_woman_biking),
    ('person_mountain_biking', b_person_mountain_biking), ('man_mountain_biking', b_man_mountain_biking),
    ('woman_mountain_biking', b_woman_mountain_biking), ('person_cartwheeling', b_person_cartwheeling),
    ('man_cartwheeling', b_man_cartwheeling), ('woman_cartwheeling', b_woman_cartwheeling),
    ('people_wrestling', b_people_wrestling), ('men_wrestling', b_men_wrestling),
    ('women_wrestling', b_women_wrestling), ('person_playing_water_polo', b_person_playing_water_polo),
    ('man_playing_water_polo', b_man_playing_water_polo), ('woman_playing_water_polo', b_woman_playing_water_polo),
    ('person_playing_handball', b_person_playing_handball), ('man_playing_handball', b_man_playing_handball),
    ('woman_playing_handball', b_woman_playing_handball), ('person_juggling', b_person_juggling),
    ('man_juggling', b_man_juggling), ('woman_juggling', b_woman_juggling),
    ('person_in_lotus_position', b_person_in_lotus_position), ('man_in_lotus_position', b_man_in_lotus_position),
    ('woman_in_lotus_position', b_woman_in_lotus_position), ('person_taking_bath', b_person_taking_bath),
    ('person_in_bed', b_person_in_bed), ('people_holding_hands', b_people_holding_hands),
    ('women_holding_hands', b_women_holding_hands), ('woman_and_man_holding_hands', b_woman_and_man_holding_hands),
    ('men_holding_hands', b_men_holding_hands), ('kiss', b_kiss), ('kiss_woman_man', b_kiss_woman_man),
    ('kiss_man_man', b_kiss_man_man), ('kiss_woman_woman', b_kiss_woman_woman),
    ('couple_with_heart', b_couple_with_heart), ('couple_with_heart_woman_man', b_couple_with_heart_woman_man),
    ('couple_with_heart_man_man', b_couple_with_heart_man_man),
    ('couple_with_heart_woman_woman', b_couple_with_heart_woman_woman),
    ('family_man_woman_boy', b_family_man_woman_boy), ('family_man_woman_girl', b_family_man_woman_girl),
    ('family_man_woman_girl_boy', b_family_man_woman_girl_boy),
    ('family_man_woman_boy_boy', b_family_man_woman_boy_boy),
    ('family_man_woman_girl_girl', b_family_man_woman_girl_girl), ('family_man_man_boy', b_family_man_man_boy),
    ('family_man_man_girl', b_family_man_man_girl), ('family_man_man_girl_boy', b_family_man_man_girl_boy),
    ('family_man_man_boy_boy', b_family_man_man_boy_boy), ('family_man_man_girl_girl', b_family_man_man_girl_girl),
    ('family_woman_woman_boy', b_family_woman_woman_boy), ('family_woman_woman_girl', b_family_woman_woman_girl),
    ('family_woman_woman_girl_boy', b_family_woman_woman_girl_boy),
    ('family_woman_woman_boy_boy', b_family_woman_woman_boy_boy),
    ('family_woman_woman_girl_girl', b_family_woman_woman_girl_girl), ('family_man_boy', b_family_man_boy),
    ('family_man_boy_boy', b_family_man_boy_boy), ('family_man_girl', b_family_man_girl),
    ('family_man_girl_boy', b_family_man_girl_boy), ('family_man_girl_girl', b_family_man_girl_girl),
    ('family_woman_boy', b_family_woman_boy), ('family_woman_boy_boy', b_family_woman_boy_boy),
    ('family_woman_girl', b_family_woman_girl), ('family_woman_girl_boy', b_family_woman_girl_boy),
    ('family_woman_girl_girl', b_family_woman_girl_girl), ('speaking_head', b_speaking_head),
    ('bust_in_silhouette', b_bust_in_silhouette), ('busts_in_silhouette', b_busts_in_silhouette),
    ('people_hugging', b_people_hugging), ('family', b_family),
    ('family_adult_adult_child', b_family_adult_adult_child),
    ('family_adult_adult_child_child', b_family_adult_adult_child_child),
    ('family_adult_child', b_family_adult_child), ('family_adult_child_child', b_family_adult_child_child),
    ('footprints', b_footprints), ('fingerprint', b_fingerprint),
    # Animals & Nature
    ('monkey_face', n_monkey_face), ('monkey', n_monkey), ('gorilla', n_gorilla), ('orangutan', n_orangutan),
    ('dog_face', n_dog_face), ('dog', n_dog), ('guide_dog', n_guide_dog), ('service_dog', n_service_dog),
    ('poodle', n_poodle), ('wolf', n_wolf), ('fox', n_fox), ('raccoon', n_raccoon), ('cat_face', n_cat_face),
    ('cat', n_cat), ('black_cat', n_black_cat), ('lion', n_lion), ('tiger_face', n_tiger_face), ('tiger', n_tiger),
    ('leopard', n_leopard), ('horse_face', n_horse_face), ('moose', n_moose), ('donkey', n_donkey),
    ('horse', n_horse), ('unicorn', n_unicorn), ('zebra', n_zebra), ('deer', n_deer), ('bison', n_bison),
    ('cow_face', n_cow_face), ('ox', n_ox), ('water_buffalo', n_water_buffalo), ('cow', n_cow),
    ('pig_face', n_pig_face), ('pig', n_pig), ('boar', n_boar), ('pig_nose', n_pig_nose), ('ram', n_ram),
    ('ewe', n_ewe), ('goat', n_goat), ('camel', n_camel), ('two_hump_camel', n_two_hump_camel), ('llama', n_llama),
    ('giraffe', n_giraffe), ('elephant', n_elephant), ('mammoth', n_mammoth), ('rhinoceros', n_rhinoceros),
    ('hippopotamus', n_hippopotamus), ('mouse_face', n_mouse_face), ('mouse', n_mouse), ('rat', n_rat),
    ('hamster', n_hamster), ('rabbit_face', n_rabbit_face), ('rabbit', n_rabbit), ('chipmunk', n_chipmunk),
    ('beaver', n_beaver), ('hedgehog', n_hedgehog), ('bat', n_bat), ('bear', n_bear), ('polar_bear', n_polar_bear),
    ('koala', n_koala), ('panda', n_panda), ('sloth', n_sloth), ('otter', n_otter), ('skunk', n_skunk),
    ('kangaroo', n_kangaroo), ('badger', n_badger), ('paw_prints', n_paw_prints), ('turkey', n_turkey),
    ('chicken', n_chicken), ('rooster', n_rooster), ('hatching_chick', n_hatching_chick),
    ('baby_chick', n_baby_chick), ('front_facing_baby_chick', n_front_facing_baby_chick), ('bird', n_bird),
    ('penguin', n_penguin), ('dove', n_dove), ('eagle', n_eagle), ('duck', n_duck), ('swan', n_swan), ('owl', n_owl),
    ('dodo', n_dodo), ('feather', n_feather), ('flamingo', n_flamingo), ('peacock', n_peacock), ('parrot', n_parrot),
    ('wing', n_wing), ('black_bird', n_black_bird), ('goose', n_goose), ('phoenix', n_phoenix), ('frog', n_frog),
    ('crocodile', n_crocodile), ('turtle', n_turtle), ('lizard', n_lizard), ('snake', n_snake),
    ('dragon_face', n_dragon_face), ('dragon', n_dragon), ('sauropod', n_sauropod), ('t_rex', n_t_rex),
    ('spouting_whale', n_spouting_whale), ('whale', n_whale), ('dolphin', n_dolphin), ('orca', n_orca),
    ('seal', n_seal), ('fish', n_fish), ('tropical_fish', n_tropical_fish), ('blowfish', n_blowfish),
    ('shark', n_shark), ('octopus', n_octopus), ('spiral_shell', n_spiral_shell), ('coral', n_coral),
    ('jellyfish', n_jellyfish), ('crab', n_crab), ('lobster', n_lobster), ('shrimp', n_shrimp), ('squid', n_squid),
    ('oyster', n_oyster), ('snail', n_snail), ('butterfly', n_butterfly), ('bug', n_bug), ('ant', n_ant),
    ('honeybee', n_honeybee), ('beetle', n_beetle), ('lady_beetle', n_lady_beetle), ('cricket', n_cricket),
    ('cockroach', n_cockroach), ('spider', n_spider), ('spider_web', n_spider_web), ('scorpion', n_scorpion),
    ('mosquito', n_mosquito), ('fly', n_fly), ('worm', n_worm), ('microbe', n_microbe), ('bouquet', n_bouquet),
    ('cherry_blossom', n_cherry_blossom), ('white_flower', n_white_flower), ('lotus', n_lotus),
    ('rosette', n_rosette), ('rose', n_rose), ('wilted_flower', n_wilted_flower), ('hibiscus', n_hibiscus),
    ('sunflower', n_sunflower), ('blossom', n_blossom), ('tulip', n_tulip), ('hyacinth', n_hyacinth),
    ('seedling', n_seedling), ('potted_plant', n_potted_plant), ('evergreen_tree', n_evergreen_tree),
    ('deciduous_tree', n_deciduous_tree), ('palm_tree', n_palm_tree), ('cactus', n_cactus),
    ('sheaf_of_rice', n_sheaf_of_rice), ('herb', n_herb), ('shamrock', n_shamrock),
    ('four_leaf_clover', n_four_leaf_clover), ('maple_leaf', n_maple_leaf), ('fallen_leaf', n_fallen_leaf),
    ('leaf_fluttering_in_wind', n_leaf_fluttering_in_wind), ('empty_nest', n_empty_nest),
    ('nest_with_eggs', n_nest_with_eggs), ('mushroom', n_mushroom), ('leafless_tree', n_leafless_tree),
    # Food & Drink
    ('grapes', f_grapes), ('melon', f_melon), ('watermelon', f_watermelon), ('tangerine', f_tangerine),
    ('lemon', f_lemon), ('lime', f_lime), ('banana', f_banana), ('pineapple', f_pineapple), ('mango', f_mango),
    ('red_apple', f_red_apple), ('green_apple', f_green_apple), ('pear', f_pear), ('peach', f_peach),
    ('cherries', f_cherries), ('strawberry', f_strawberry), ('blueberries', f_blueberries),
    ('kiwi_fruit', f_kiwi_fruit), ('tomato', f_tomato), ('olive', f_olive), ('coconut', f_coconut),
    ('avocado', f_avocado), ('eggplant', f_eggplant), ('potato', f_potato), ('carrot', f_carrot),
    ('ear_of_corn', f_ear_of_corn), ('hot_pepper', f_hot_pepper), ('bell_pepper', f_bell_pepper),
    ('cucumber', f_cucumber), ('leafy_green', f_leafy_green), ('broccoli', f_broccoli), ('garlic', f_garlic),
    ('onion', f_onion), ('peanuts', f_peanuts), ('beans', f_beans), ('chestnut', f_chestnut),
    ('ginger_root', f_ginger_root), ('pea_pod', f_pea_pod), ('brown_mushroom', f_brown_mushroom),
    ('root_vegetable', f_root_vegetable), ('bread', f_bread), ('croissant', f_croissant),
    ('baguette_bread', f_baguette_bread), ('flatbread', f_flatbread), ('pretzel', f_pretzel), ('bagel', f_bagel),
    ('pancakes', f_pancakes), ('waffle', f_waffle), ('cheese_wedge', f_cheese_wedge), ('meat_on_bone', f_meat_on_bone),
    ('poultry_leg', f_poultry_leg), ('cut_of_meat', f_cut_of_meat), ('bacon', f_bacon), ('hamburger', f_hamburger),
    ('french_fries', f_french_fries), ('pizza', f_pizza), ('hot_dog', f_hot_dog), ('sandwich', f_sandwich),
    ('taco', f_taco), ('burrito', f_burrito), ('tamale', f_tamale), ('stuffed_flatbread', f_stuffed_flatbread),
    ('falafel', f_falafel), ('egg', f_egg), ('cooking', f_cooking), ('shallow_pan_of_food', f_shallow_pan_of_food),
    ('pot_of_food', f_pot_of_food), ('fondue', f_fondue), ('bowl_with_spoon', f_bowl_with_spoon),
    ('green_salad', f_green_salad), ('popcorn', f_popcorn), ('butter', f_butter), ('salt', f_salt),
    ('canned_food', f_canned_food), ('bento_box', f_bento_box), ('rice_cracker', f_rice_cracker),
    ('rice_ball', f_rice_ball), ('cooked_rice', f_cooked_rice), ('curry_rice', f_curry_rice),
    ('steaming_bowl', f_steaming_bowl), ('spaghetti', f_spaghetti), ('roasted_sweet_potato', f_roasted_sweet_potato),
    ('oden', f_oden), ('sushi', f_sushi), ('fried_shrimp', f_fried_shrimp),
    ('fish_cake_with_swirl', f_fish_cake_with_swirl), ('moon_cake', f_moon_cake), ('dango', f_dango),
    ('dumpling', f_dumpling), ('fortune_cookie', f_fortune_cookie), ('takeout_box', f_takeout_box),
    ('soft_ice_cream', f_soft_ice_cream), ('shaved_ice', f_shaved_ice), ('ice_cream', f_ice_cream),
    ('doughnut', f_doughnut), ('cookie', f_cookie), ('birthday_cake', f_birthday_cake), ('shortcake', f_shortcake),
    ('cupcake', f_cupcake), ('pie', f_pie), ('chocolate_bar', f_chocolate_bar), ('candy', f_candy),
    ('lollipop', f_lollipop), ('custard', f_custard), ('honey_pot', f_honey_pot), ('baby_bottle', f_baby_bottle),
    ('glass_of_milk', f_glass_of_milk), ('hot_beverage', f_hot_beverage), ('teapot', f_teapot),
    ('teacup_without_handle', f_teacup_without_handle), ('sake', f_sake),
    ('bottle_with_popping_cork', f_bottle_with_popping_cork), ('wine_glass', f_wine_glass),
    ('cocktail_glass', f_cocktail_glass), ('tropical_drink', f_tropical_drink), ('beer_mug', f_beer_mug),
    ('clinking_beer_mugs', f_clinking_beer_mugs), ('clinking_glasses', f_clinking_glasses),
    ('tumbler_glass', f_tumbler_glass), ('pouring_liquid', f_pouring_liquid), ('cup_with_straw', f_cup_with_straw),
    ('bubble_tea', f_bubble_tea), ('beverage_box', f_beverage_box), ('mate', f_mate), ('ice', f_ice),
    ('chopsticks', f_chopsticks), ('fork_and_knife_with_plate', f_fork_and_knife_with_plate),
    ('fork_and_knife', f_fork_and_knife), ('spoon', f_spoon), ('kitchen_knife', f_kitchen_knife), ('jar', f_jar),
    ('amphora', f_amphora),
    # Travel & Places
    ('globe_showing_europe_africa', t_globe_showing_europe_africa),
    ('globe_showing_americas', t_globe_showing_americas),
    ('globe_showing_asia_australia', t_globe_showing_asia_australia), ('globe_with_meridians', t_globe_with_meridians),
    ('world_map', t_world_map), ('map_of_japan', t_map_of_japan), ('compass', t_compass),
    ('snow_capped_mountain', t_snow_capped_mountain), ('mountain', t_mountain), ('landslide', t_landslide),
    ('volcano', t_volcano), ('mount_fuji', t_mount_fuji), ('camping', t_camping),
    ('beach_with_umbrella', t_beach_with_umbrella), ('desert', t_desert), ('desert_island', t_desert_island),
    ('national_park', t_national_park), ('stadium', t_stadium), ('classical_building', t_classical_building),
    ('building_construction', t_building_construction), ('brick', t_brick), ('rock', t_rock), ('wood', t_wood),
    ('hut', t_hut), ('houses', t_houses), ('derelict_house', t_derelict_house), ('house', t_house),
    ('house_with_garden', t_house_with_garden), ('office_building', t_office_building),
    ('japanese_post_office', t_japanese_post_office), ('post_office', t_post_office), ('hospital', t_hospital),
    ('bank', t_bank), ('hotel', t_hotel), ('love_hotel', t_love_hotel), ('convenience_store', t_convenience_store),
    ('school', t_school), ('department_store', t_department_store), ('factory', t_factory),
    ('japanese_castle', t_japanese_castle), ('castle', t_castle), ('wedding', t_wedding),
    ('tokyo_tower', t_tokyo_tower), ('statue_of_liberty', t_statue_of_liberty), ('church', t_church),
    ('mosque', t_mosque), ('hindu_temple', t_hindu_temple), ('synagogue', t_synagogue),
    ('shinto_shrine', t_shinto_shrine), ('kaaba', t_kaaba), ('fountain', t_fountain), ('tent', t_tent),
    ('foggy', t_foggy), ('night_with_stars', t_night_with_stars), ('cityscape', t_cityscape),
    ('sunrise_over_mountains', t_sunrise_over_mountains), ('sunrise', t_sunrise),
    ('cityscape_at_dusk', t_cityscape_at_dusk), ('sunset', t_sunset), ('bridge_at_night', t_bridge_at_night),
    ('hot_springs', t_hot_springs), ('carousel_horse', t_carousel_horse), ('playground_slide', t_playground_slide),
    ('ferris_wheel', t_ferris_wheel), ('roller_coaster', t_roller_coaster), ('barber_pole', t_barber_pole),
    ('circus_tent', t_circus_tent), ('locomotive', t_locomotive), ('railway_car', t_railway_car),
    ('high_speed_train', t_high_speed_train), ('bullet_train', t_bullet_train), ('train', t_train), ('metro', t_metro),
    ('light_rail', t_light_rail), ('station', t_station), ('tram', t_tram), ('monorail', t_monorail),
    ('mountain_railway', t_mountain_railway), ('tram_car', t_tram_car), ('bus', t_bus),
    ('oncoming_bus', t_oncoming_bus), ('trolleybus', t_trolleybus), ('minibus', t_minibus), ('ambulance', t_ambulance),
    ('fire_engine', t_fire_engine), ('police_car', t_police_car), ('oncoming_police_car', t_oncoming_police_car),
    ('taxi', t_taxi), ('oncoming_taxi', t_oncoming_taxi), ('automobile', t_automobile),
    ('oncoming_automobile', t_oncoming_automobile), ('sport_utility_vehicle', t_sport_utility_vehicle),
    ('pickup_truck', t_pickup_truck), ('delivery_truck', t_delivery_truck), ('articulated_lorry', t_articulated_lorry),
    ('tractor', t_tractor), ('racing_car', t_racing_car), ('motorcycle', t_motorcycle),
    ('motor_scooter', t_motor_scooter), ('manual_wheelchair', t_manual_wheelchair),
    ('motorized_wheelchair', t_motorized_wheelchair), ('auto_rickshaw', t_auto_rickshaw), ('bicycle', t_bicycle),
    ('kick_scooter', t_kick_scooter), ('skateboard', t_skateboard), ('roller_skate', t_roller_skate),
    ('bus_stop', t_bus_stop), ('motorway', t_motorway), ('railway_track', t_railway_track), ('oil_drum', t_oil_drum),
    ('fuel_pump', t_fuel_pump), ('wheel', t_wheel), ('police_car_light', t_police_car_light),
    ('horizontal_traffic_light', t_horizontal_traffic_light), ('vertical_traffic_light', t_vertical_traffic_light),
    ('stop_sign', t_stop_sign), ('construction', t_construction), ('anchor', t_anchor), ('ring_buoy', t_ring_buoy),
    ('sailboat', t_sailboat), ('canoe', t_canoe), ('speedboat', t_speedboat), ('passenger_ship', t_passenger_ship),
    ('ferry', t_ferry), ('motor_boat', t_motor_boat), ('ship', t_ship), ('airplane', t_airplane),
    ('small_airplane', t_small_airplane), ('airplane_departure', t_airplane_departure),
    ('airplane_arrival', t_airplane_arrival), ('parachute', t_parachute), ('seat', t_seat),
    ('helicopter', t_helicopter), ('suspension_railway', t_suspension_railway),
    ('mountain_cableway', t_mountain_cableway), ('aerial_tramway', t_aerial_tramway), ('satellite', t_satellite),
    ('rocket', t_rocket), ('flying_saucer', t_flying_saucer), ('bellhop_bell', t_bellhop_bell), ('luggage', t_luggage),
    ('hourglass_done', t_hourglass_done), ('hourglass_not_done', t_hourglass_not_done), ('watch', t_watch),
    ('alarm_clock', t_alarm_clock), ('stopwatch', t_stopwatch), ('timer_clock', t_timer_clock),
    ('mantelpiece_clock', t_mantelpiece_clock), ('twelve_o_clock', t_twelve_o_clock),
    ('twelve_thirty', t_twelve_thirty), ('one_o_clock', t_one_o_clock), ('one_thirty', t_one_thirty),
    ('two_o_clock', t_two_o_clock), ('two_thirty', t_two_thirty), ('three_o_clock', t_three_o_clock),
    ('three_thirty', t_three_thirty), ('four_o_clock', t_four_o_clock), ('four_thirty', t_four_thirty),
    ('five_o_clock', t_five_o_clock), ('five_thirty', t_five_thirty), ('six_o_clock', t_six_o_clock),
    ('six_thirty', t_six_thirty), ('seven_o_clock', t_seven_o_clock), ('seven_thirty', t_seven_thirty),
    ('eight_o_clock', t_eight_o_clock), ('eight_thirty', t_eight_thirty), ('nine_o_clock', t_nine_o_clock),
    ('nine_thirty', t_nine_thirty), ('ten_o_clock', t_ten_o_clock), ('ten_thirty', t_ten_thirty),
    ('eleven_o_clock', t_eleven_o_clock), ('eleven_thirty', t_eleven_thirty), ('new_moon', t_new_moon),
    ('waxing_crescent_moon', t_waxing_crescent_moon), ('first_quarter_moon', t_first_quarter_moon),
    ('waxing_gibbous_moon', t_waxing_gibbous_moon), ('full_moon', t_full_moon),
    ('waning_gibbous_moon', t_waning_gibbous_moon), ('last_quarter_moon', t_last_quarter_moon),
    ('waning_crescent_moon', t_waning_crescent_moon), ('crescent_moon', t_crescent_moon),
    ('new_moon_face', t_new_moon_face), ('first_quarter_moon_face', t_first_quarter_moon_face),
    ('last_quarter_moon_face', t_last_quarter_moon_face), ('thermometer', t_thermometer), ('sun', t_sun),
    ('full_moon_face', t_full_moon_face), ('sun_with_face', t_sun_with_face), ('ringed_planet', t_ringed_planet),
    ('star', t_star), ('glowing_star', t_glowing_star), ('shooting_star', t_shooting_star), ('milky_way', t_milky_way),
    ('cloud', t_cloud), ('sun_behind_cloud', t_sun_behind_cloud),
    ('cloud_with_lightning_and_rain', t_cloud_with_lightning_and_rain),
    ('sun_behind_small_cloud', t_sun_behind_small_cloud), ('sun_behind_large_cloud', t_sun_behind_large_cloud),
    ('sun_behind_rain_cloud', t_sun_behind_rain_cloud), ('cloud_with_rain', t_cloud_with_rain),
    ('cloud_with_snow', t_cloud_with_snow), ('cloud_with_lightning', t_cloud_with_lightning), ('tornado', t_tornado),
    ('fog', t_fog), ('wind_face', t_wind_face), ('cyclone', t_cyclone), ('rainbow', t_rainbow),
    ('closed_umbrella', t_closed_umbrella), ('umbrella', t_umbrella),
    ('umbrella_with_rain_drops', t_umbrella_with_rain_drops), ('umbrella_on_ground', t_umbrella_on_ground),
    ('high_voltage', t_high_voltage), ('snowflake', t_snowflake), ('snowman', t_snowman),
    ('snowman_without_snow', t_snowman_without_snow), ('comet', t_comet), ('fire', t_fire), ('droplet', t_droplet),
    ('water_wave', t_water_wave),
    # Activities
    ('jack_o_lantern', a_jack_o_lantern), ('christmas_tree', a_christmas_tree), ('fireworks', a_fireworks),
    ('sparkler', a_sparkler), ('firecracker', a_firecracker), ('sparkles', a_sparkles), ('balloon', a_balloon),
    ('party_popper', a_party_popper), ('confetti_ball', a_confetti_ball), ('tanabata_tree', a_tanabata_tree),
    ('pine_decoration', a_pine_decoration), ('japanese_dolls', a_japanese_dolls), ('carp_streamer', a_carp_streamer),
    ('wind_chime', a_wind_chime), ('moon_viewing_ceremony', a_moon_viewing_ceremony),
    ('red_envelope', a_red_envelope), ('ribbon', a_ribbon), ('wrapped_gift', a_wrapped_gift),
    ('reminder_ribbon', a_reminder_ribbon), ('admission_tickets', a_admission_tickets), ('ticket', a_ticket),
    ('military_medal', a_military_medal), ('trophy', a_trophy), ('sports_medal', a_sports_medal),
    ('1st_place_medal', a_1st_place_medal), ('2nd_place_medal', a_2nd_place_medal),
    ('3rd_place_medal', a_3rd_place_medal), ('soccer_ball', a_soccer_ball), ('baseball', a_baseball),
    ('softball', a_softball), ('basketball', a_basketball), ('volleyball', a_volleyball),
    ('american_football', a_american_football), ('rugby_football', a_rugby_football), ('tennis', a_tennis),
    ('flying_disc', a_flying_disc), ('bowling', a_bowling), ('cricket_game', a_cricket_game),
    ('field_hockey', a_field_hockey), ('ice_hockey', a_ice_hockey), ('lacrosse', a_lacrosse),
    ('ping_pong', a_ping_pong), ('badminton', a_badminton), ('boxing_glove', a_boxing_glove),
    ('martial_arts_uniform', a_martial_arts_uniform), ('goal_net', a_goal_net), ('flag_in_hole', a_flag_in_hole),
    ('ice_skate', a_ice_skate), ('fishing_pole', a_fishing_pole), ('diving_mask', a_diving_mask),
    ('running_shirt', a_running_shirt), ('skis', a_skis), ('sled', a_sled), ('curling_stone', a_curling_stone),
    ('bullseye', a_bullseye), ('yo_yo', a_yo_yo), ('kite', a_kite), ('water_pistol', a_water_pistol),
    ('pool_8_ball', a_pool_8_ball), ('crystal_ball', a_crystal_ball), ('magic_wand', a_magic_wand),
    ('video_game', a_video_game), ('joystick', a_joystick), ('slot_machine', a_slot_machine),
    ('game_die', a_game_die), ('puzzle_piece', a_puzzle_piece), ('teddy_bear', a_teddy_bear), ('pinata', a_pinata),
    ('mirror_ball', a_mirror_ball), ('nesting_dolls', a_nesting_dolls), ('spade_suit', a_spade_suit),
    ('heart_suit', a_heart_suit), ('diamond_suit', a_diamond_suit), ('club_suit', a_club_suit),
    ('chess_pawn', a_chess_pawn), ('joker', a_joker), ('mahjong_red_dragon', a_mahjong_red_dragon),
    ('flower_playing_cards', a_flower_playing_cards), ('performing_arts', a_performing_arts),
    ('framed_picture', a_framed_picture), ('artist_palette', a_artist_palette), ('thread', a_thread),
    ('sewing_needle', a_sewing_needle), ('yarn', a_yarn), ('knot', a_knot),
    # Objects
    ('glasses', o_glasses), ('sunglasses', o_sunglasses), ('goggles', o_goggles), ('lab_coat', o_lab_coat),
    ('safety_vest', o_safety_vest), ('necktie', o_necktie), ('t_shirt', o_t_shirt), ('jeans', o_jeans),
    ('scarf', o_scarf), ('gloves', o_gloves), ('coat', o_coat), ('socks', o_socks), ('dress', o_dress),
    ('kimono', o_kimono), ('sari', o_sari), ('one_piece_swimsuit', o_one_piece_swimsuit), ('briefs', o_briefs),
    ('shorts', o_shorts), ('bikini', o_bikini), ('woman_s_clothes', o_woman_s_clothes),
    ('folding_hand_fan', o_folding_hand_fan), ('purse', o_purse), ('handbag', o_handbag),
    ('clutch_bag', o_clutch_bag), ('shopping_bags', o_shopping_bags), ('backpack', o_backpack),
    ('thong_sandal', o_thong_sandal), ('man_s_shoe', o_man_s_shoe), ('running_shoe', o_running_shoe),
    ('hiking_boot', o_hiking_boot), ('flat_shoe', o_flat_shoe), ('high_heeled_shoe', o_high_heeled_shoe),
    ('woman_s_sandal', o_woman_s_sandal), ('ballet_shoes', o_ballet_shoes), ('woman_s_boot', o_woman_s_boot),
    ('hair_pick', o_hair_pick), ('crown', o_crown), ('woman_s_hat', o_woman_s_hat), ('top_hat', o_top_hat),
    ('graduation_cap', o_graduation_cap), ('billed_cap', o_billed_cap), ('military_helmet', o_military_helmet),
    ('rescue_worker_s_helmet', o_rescue_worker_s_helmet), ('prayer_beads', o_prayer_beads), ('lipstick', o_lipstick),
    ('ring', o_ring), ('gem_stone', o_gem_stone), ('muted_speaker', o_muted_speaker),
    ('speaker_low_volume', o_speaker_low_volume), ('speaker_medium_volume', o_speaker_medium_volume),
    ('speaker_high_volume', o_speaker_high_volume), ('loudspeaker', o_loudspeaker), ('megaphone', o_megaphone),
    ('postal_horn', o_postal_horn), ('bell', o_bell), ('bell_with_slash', o_bell_with_slash),
    ('musical_score', o_musical_score), ('musical_note', o_musical_note), ('musical_notes', o_musical_notes),
    ('studio_microphone', o_studio_microphone), ('level_slider', o_level_slider), ('control_knobs', o_control_knobs),
    ('microphone', o_microphone), ('headphone', o_headphone), ('radio', o_radio), ('saxophone', o_saxophone),
    ('trumpet', o_trumpet), ('trombone', o_trombone), ('accordion', o_accordion), ('guitar', o_guitar),
    ('musical_keyboard', o_musical_keyboard), ('violin', o_violin), ('banjo', o_banjo), ('drum', o_drum),
    ('long_drum', o_long_drum), ('maracas', o_maracas), ('flute', o_flute), ('harp', o_harp),
    ('mobile_phone', o_mobile_phone), ('mobile_phone_with_arrow', o_mobile_phone_with_arrow),
    ('telephone', o_telephone), ('telephone_receiver', o_telephone_receiver), ('pager', o_pager),
    ('fax_machine', o_fax_machine), ('battery', o_battery), ('low_battery', o_low_battery),
    ('electric_plug', o_electric_plug), ('laptop', o_laptop), ('desktop_computer', o_desktop_computer),
    ('printer', o_printer), ('keyboard', o_keyboard), ('computer_mouse', o_computer_mouse),
    ('trackball', o_trackball), ('computer_disk', o_computer_disk), ('floppy_disk', o_floppy_disk),
    ('optical_disk', o_optical_disk), ('dvd', o_dvd), ('abacus', o_abacus), ('movie_camera', o_movie_camera),
    ('film_frames', o_film_frames), ('film_projector', o_film_projector), ('clapper_board', o_clapper_board),
    ('television', o_television), ('camera', o_camera), ('camera_with_flash', o_camera_with_flash),
    ('video_camera', o_video_camera), ('videocassette', o_videocassette),
    ('magnifying_glass_tilted_left', o_magnifying_glass_tilted_left),
    ('magnifying_glass_tilted_right', o_magnifying_glass_tilted_right), ('candle', o_candle),
    ('light_bulb', o_light_bulb), ('flashlight', o_flashlight), ('red_paper_lantern', o_red_paper_lantern),
    ('diya_lamp', o_diya_lamp), ('notebook_with_decorative_cover', o_notebook_with_decorative_cover),
    ('closed_book', o_closed_book), ('open_book', o_open_book), ('green_book', o_green_book),
    ('blue_book', o_blue_book), ('orange_book', o_orange_book), ('books', o_books), ('notebook', o_notebook),
    ('ledger', o_ledger), ('page_with_curl', o_page_with_curl), ('scroll', o_scroll),
    ('page_facing_up', o_page_facing_up), ('newspaper', o_newspaper), ('rolled_up_newspaper', o_rolled_up_newspaper),
    ('bookmark_tabs', o_bookmark_tabs), ('bookmark', o_bookmark), ('label', o_label), ('coin', o_coin),
    ('money_bag', o_money_bag), ('treasure_chest', o_treasure_chest), ('yen_banknote', o_yen_banknote),
    ('dollar_banknote', o_dollar_banknote), ('euro_banknote', o_euro_banknote), ('pound_banknote', o_pound_banknote),
    ('money_with_wings', o_money_with_wings), ('credit_card', o_credit_card), ('receipt', o_receipt),
    ('chart_increasing_with_yen', o_chart_increasing_with_yen), ('envelope', o_envelope), ('e_mail', o_e_mail),
    ('incoming_envelope', o_incoming_envelope), ('envelope_with_arrow', o_envelope_with_arrow),
    ('outbox_tray', o_outbox_tray), ('inbox_tray', o_inbox_tray), ('package', o_package),
    ('closed_mailbox_with_raised_flag', o_closed_mailbox_with_raised_flag),
    ('closed_mailbox_with_lowered_flag', o_closed_mailbox_with_lowered_flag),
    ('open_mailbox_with_raised_flag', o_open_mailbox_with_raised_flag),
    ('open_mailbox_with_lowered_flag', o_open_mailbox_with_lowered_flag), ('postbox', o_postbox),
    ('ballot_box_with_ballot', o_ballot_box_with_ballot), ('pencil', o_pencil), ('black_nib', o_black_nib),
    ('fountain_pen', o_fountain_pen), ('pen', o_pen), ('paintbrush', o_paintbrush), ('crayon', o_crayon),
    ('memo', o_memo), ('briefcase', o_briefcase), ('file_folder', o_file_folder),
    ('open_file_folder', o_open_file_folder), ('card_index_dividers', o_card_index_dividers),
    ('calendar', o_calendar), ('tear_off_calendar', o_tear_off_calendar), ('spiral_notepad', o_spiral_notepad),
    ('spiral_calendar', o_spiral_calendar), ('card_index', o_card_index), ('chart_increasing', o_chart_increasing),
    ('chart_decreasing', o_chart_decreasing), ('bar_chart', o_bar_chart), ('clipboard', o_clipboard),
    ('pushpin', o_pushpin), ('round_pushpin', o_round_pushpin), ('paperclip', o_paperclip),
    ('linked_paperclips', o_linked_paperclips), ('straight_ruler', o_straight_ruler),
    ('triangular_ruler', o_triangular_ruler), ('scissors', o_scissors), ('card_file_box', o_card_file_box),
    ('file_cabinet', o_file_cabinet), ('wastebasket', o_wastebasket), ('locked', o_locked), ('unlocked', o_unlocked),
    ('locked_with_pen', o_locked_with_pen), ('locked_with_key', o_locked_with_key), ('key', o_key),
    ('old_key', o_old_key), ('hammer', o_hammer), ('axe', o_axe), ('pick', o_pick),
    ('hammer_and_pick', o_hammer_and_pick), ('hammer_and_wrench', o_hammer_and_wrench), ('dagger', o_dagger),
    ('crossed_swords', o_crossed_swords), ('bomb', o_bomb), ('boomerang', o_boomerang),
    ('bow_and_arrow', o_bow_and_arrow), ('shield', o_shield), ('carpentry_saw', o_carpentry_saw),
    ('wrench', o_wrench), ('screwdriver', o_screwdriver), ('nut_and_bolt', o_nut_and_bolt), ('gear', o_gear),
    ('clamp', o_clamp), ('balance_scale', o_balance_scale), ('white_cane', o_white_cane), ('link', o_link),
    ('broken_chain', o_broken_chain), ('chains', o_chains), ('hook', o_hook), ('toolbox', o_toolbox),
    ('magnet', o_magnet), ('ladder', o_ladder), ('shovel', o_shovel), ('alembic', o_alembic),
    ('test_tube', o_test_tube), ('petri_dish', o_petri_dish), ('dna', o_dna), ('microscope', o_microscope),
    ('telescope', o_telescope), ('satellite_antenna', o_satellite_antenna), ('syringe', o_syringe),
    ('drop_of_blood', o_drop_of_blood), ('pill', o_pill), ('adhesive_bandage', o_adhesive_bandage),
    ('crutch', o_crutch), ('stethoscope', o_stethoscope), ('x_ray', o_x_ray), ('door', o_door),
    ('elevator', o_elevator), ('mirror', o_mirror), ('window', o_window), ('bed', o_bed),
    ('couch_and_lamp', o_couch_and_lamp), ('chair', o_chair), ('toilet', o_toilet), ('plunger', o_plunger),
    ('shower', o_shower), ('bathtub', o_bathtub), ('mouse_trap', o_mouse_trap), ('razor', o_razor),
    ('lotion_bottle', o_lotion_bottle), ('safety_pin', o_safety_pin), ('broom', o_broom), ('basket', o_basket),
    ('roll_of_paper', o_roll_of_paper), ('bucket', o_bucket), ('soap', o_soap), ('bubbles', o_bubbles),
    ('toothbrush', o_toothbrush), ('sponge', o_sponge), ('fire_extinguisher', o_fire_extinguisher),
    ('shopping_cart', o_shopping_cart), ('cigarette', o_cigarette), ('coffin', o_coffin), ('headstone', o_headstone),
    ('funeral_urn', o_funeral_urn), ('nazar_amulet', o_nazar_amulet), ('hamsa', o_hamsa), ('moai', o_moai),
    ('placard', o_placard), ('identification_card', o_identification_card),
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
           'japanese_no_vacancy_button': 'Japanese No Vacancy Button',
           # Animals & Nature: Unicode's spelling, and " Emoji" where another theme has a level of the name (Animals,
           # Zoo, Sea Life, Halloween, Nature…)
           'two_hump_camel': 'Two-Hump Camel', 'front_facing_baby_chick': 'Front-Facing Baby Chick', 't_rex': 'T-Rex',
           'monkey': 'Monkey Emoji', 'fox': 'Fox Emoji', 'cat': 'Cat Emoji', 'black_cat': 'Black Cat Emoji',
           'lion': 'Lion Emoji', 'tiger': 'Tiger Emoji', 'zebra': 'Zebra Emoji', 'giraffe': 'Giraffe Emoji',
           'elephant': 'Elephant Emoji', 'bat': 'Bat Emoji', 'koala': 'Koala Emoji', 'panda': 'Panda Emoji',
           'kangaroo': 'Kangaroo Emoji', 'penguin': 'Penguin Emoji', 'owl': 'Owl Emoji', 'flamingo': 'Flamingo Emoji',
           'frog': 'Frog Emoji', 'crocodile': 'Crocodile Emoji', 'turtle': 'Turtle Emoji', 'whale': 'Whale Emoji',
           'dolphin': 'Dolphin Emoji', 'fish': 'Fish Emoji', 'shark': 'Shark Emoji', 'octopus': 'Octopus Emoji',
           'jellyfish': 'Jellyfish Emoji', 'crab': 'Crab Emoji', 'lobster': 'Lobster Emoji', 'squid': 'Squid Emoji',
           'spider_web': 'Spider Web Emoji', 'sunflower': 'Sunflower Emoji', 'tulip': 'Tulip Emoji',
           'cactus': 'Cactus Emoji', 'mushroom': 'Mushroom Emoji',
           # Food & Drink: " Emoji" where another level has the name (Fruits, Vegetables, Food, Halloween, the first levels…)
           'grapes': 'Grapes Emoji', 'watermelon': 'Watermelon Emoji', 'lemon': 'Lemon Emoji',
           'banana': 'Banana Emoji', 'pineapple': 'Pineapple Emoji', 'pear': 'Pear Emoji', 'peach': 'Peach Emoji',
           'strawberry': 'Strawberry Emoji', 'tomato': 'Tomato Emoji', 'eggplant': 'Eggplant Emoji',
           'potato': 'Potato Emoji', 'carrot': 'Carrot Emoji', 'cucumber': 'Cucumber Emoji',
           'broccoli': 'Broccoli Emoji', 'onion': 'Onion Emoji', 'pancakes': 'Pancakes Emoji', 'pizza': 'Pizza Emoji',
           'hot_dog': 'Hot Dog Emoji', 'sandwich': 'Sandwich Emoji', 'taco': 'Taco Emoji', 'popcorn': 'Popcorn Emoji',
           'sushi': 'Sushi Emoji', 'ice_cream': 'Ice Cream Emoji', 'cookie': 'Cookie Emoji',
           'cupcake': 'Cupcake Emoji', 'candy': 'Candy Emoji',
           # Travel & Places: Unicode's spelling, and " Emoji" where another level has the name (Continents, Buildings,
           # Amusement Park, Land Vehicles, Boats, Aircraft, Space, Clocks, Sky, Weather, Nature, the first levels…)
           'globe_showing_europe_africa': 'Globe Showing Europe-Africa',
           'globe_showing_asia_australia': 'Globe Showing Asia-Australia',
           'snow_capped_mountain': 'Snow-Capped Mountain', 'high_speed_train': 'High-Speed Train',
           'twelve_o_clock': "Twelve O'Clock", 'twelve_thirty': 'Twelve-Thirty', 'one_o_clock': "One O'Clock",
           'one_thirty': 'One-Thirty', 'two_o_clock': "Two O'Clock", 'two_thirty': 'Two-Thirty',
           'three_o_clock': "Three O'Clock", 'three_thirty': 'Three-Thirty', 'four_o_clock': "Four O'Clock",
           'four_thirty': 'Four-Thirty', 'five_o_clock': "Five O'Clock", 'five_thirty': 'Five-Thirty',
           'six_o_clock': "Six O'Clock", 'six_thirty': 'Six-Thirty', 'seven_o_clock': "Seven O'Clock",
           'seven_thirty': 'Seven-Thirty', 'eight_o_clock': "Eight O'Clock", 'eight_thirty': 'Eight-Thirty',
           'nine_o_clock': "Nine O'Clock", 'nine_thirty': 'Nine-Thirty', 'ten_o_clock': "Ten O'Clock",
           'ten_thirty': 'Ten-Thirty', 'eleven_o_clock': "Eleven O'Clock", 'eleven_thirty': 'Eleven-Thirty',
           'world_map': 'World Map Emoji', 'volcano': 'Volcano Emoji', 'stadium': 'Stadium Emoji',
           'castle': 'Castle Emoji', 'tent': 'Tent Emoji', 'sunset': 'Sunset Emoji',
           'ferris_wheel': 'Ferris Wheel Emoji', 'roller_coaster': 'Roller Coaster Emoji',
           'circus_tent': 'Circus Tent Emoji', 'tram': 'Tram Emoji', 'bus': 'Bus Emoji',
           'ambulance': 'Ambulance Emoji', 'police_car': 'Police Car Emoji', 'taxi': 'Taxi Emoji',
           'tractor': 'Tractor Emoji', 'motorcycle': 'Motorcycle Emoji', 'bicycle': 'Bicycle Emoji',
           'skateboard': 'Skateboard Emoji', 'roller_skate': 'Roller Skate Emoji', 'sailboat': 'Sailboat Emoji',
           'canoe': 'Canoe Emoji', 'speedboat': 'Speedboat Emoji', 'ferry': 'Ferry Emoji',
           'helicopter': 'Helicopter Emoji', 'satellite': 'Satellite Emoji', 'rocket': 'Rocket Emoji',
           'alarm_clock': 'Alarm Clock Emoji', 'stopwatch': 'Stopwatch Emoji', 'crescent_moon': 'Crescent Moon Emoji',
           'thermometer': 'Thermometer Emoji', 'sun': 'Sun Emoji', 'ringed_planet': 'Ringed Planet Emoji',
           'star': 'Star Emoji', 'shooting_star': 'Shooting Star Emoji', 'cloud': 'Cloud Emoji',
           'tornado': 'Tornado Emoji', 'fog': 'Fog Emoji', 'rainbow': 'Rainbow Emoji', 'umbrella': 'Umbrella Emoji',
           'snowflake': 'Snowflake Emoji', 'snowman': 'Snowman Emoji', 'comet': 'Comet Emoji',
           # Activities: Unicode's spelling, and " Emoji" where another level has the name (New Year, Amusement Park,
           # Sports, Sky, Retro)
           'jack_o_lantern': 'Jack-O-Lantern', 'yo_yo': 'Yo-Yo', 'pinata': 'Piñata',
           'fireworks': 'Fireworks Emoji', 'ticket': 'Ticket Emoji', 'soccer_ball': 'Soccer Ball Emoji',
           'baseball': 'Baseball Emoji', 'basketball': 'Basketball Emoji', 'tennis': 'Tennis Emoji',
           'bowling': 'Bowling Emoji', 'boxing_glove': 'Boxing Glove Emoji', 'kite': 'Kite Emoji',
           'joystick': 'Joystick Emoji',
           # Objects: Unicode's spelling, and " Emoji" where another level has the name (Instruments, New Year, Energy,
           # Retro, Halloween, Space)
           't_shirt': 'T-Shirt', 'one_piece_swimsuit': 'One-Piece Swimsuit', 'woman_s_clothes': "Woman's Clothes",
           'man_s_shoe': "Man's Shoe", 'high_heeled_shoe': 'High-Heeled Shoe', 'woman_s_sandal': "Woman's Sandal",
           'woman_s_boot': "Woman's Boot", 'woman_s_hat': "Woman's Hat",
           'rescue_worker_s_helmet': "Rescue Worker's Helmet", 'dvd': 'DVD',
           'rolled_up_newspaper': 'Rolled-Up Newspaper', 'e_mail': 'E-Mail', 'tear_off_calendar': 'Tear-Off Calendar',
           'dna': 'DNA', 'x_ray': 'X-Ray', 'bell': 'Bell Emoji', 'saxophone': 'Saxophone Emoji',
           'trumpet': 'Trumpet Emoji', 'accordion': 'Accordion Emoji', 'guitar': 'Guitar Emoji',
           'violin': 'Violin Emoji', 'drum': 'Drum Emoji', 'maracas': 'Maracas Emoji', 'harp': 'Harp Emoji',
           'battery': 'Battery Emoji', 'floppy_disk': 'Floppy Disk Emoji', 'candle': 'Candle Emoji',
           'telescope': 'Telescope Emoji',
           # People & Body: Unicode's spelling and punctuation, and " Emoji" where another level has the name
           # (Professions, Space)
           'person_gesturing_no': 'Person Gesturing No', 'man_gesturing_no': 'Man Gesturing No',
           'woman_gesturing_no': 'Woman Gesturing No', 'teacher': 'Teacher Emoji', 'farmer': 'Farmer Emoji',
           'scientist': 'Scientist Emoji', 'pilot': 'Pilot Emoji', 'astronaut': 'Astronaut Emoji',
           'firefighter': 'Firefighter Emoji', 'police_officer': 'Police Officer Emoji',
           'breast_feeding': 'Breast-Feeding', 'mrs_claus': 'Mrs. Claus', 'kiss_woman_man': 'Kiss: Woman, Man',
           'kiss_man_man': 'Kiss: Man, Man', 'kiss_woman_woman': 'Kiss: Woman, Woman',
           'couple_with_heart_woman_man': 'Couple with Heart: Woman, Man',
           'couple_with_heart_man_man': 'Couple with Heart: Man, Man',
           'couple_with_heart_woman_woman': 'Couple with Heart: Woman, Woman',
           'family_man_woman_boy': 'Family: Man, Woman, Boy', 'family_man_woman_girl': 'Family: Man, Woman, Girl',
           'family_man_woman_girl_boy': 'Family: Man, Woman, Girl, Boy',
           'family_man_woman_boy_boy': 'Family: Man, Woman, Boy, Boy',
           'family_man_woman_girl_girl': 'Family: Man, Woman, Girl, Girl',
           'family_man_man_boy': 'Family: Man, Man, Boy', 'family_man_man_girl': 'Family: Man, Man, Girl',
           'family_man_man_girl_boy': 'Family: Man, Man, Girl, Boy',
           'family_man_man_boy_boy': 'Family: Man, Man, Boy, Boy',
           'family_man_man_girl_girl': 'Family: Man, Man, Girl, Girl',
           'family_woman_woman_boy': 'Family: Woman, Woman, Boy',
           'family_woman_woman_girl': 'Family: Woman, Woman, Girl',
           'family_woman_woman_girl_boy': 'Family: Woman, Woman, Girl, Boy',
           'family_woman_woman_boy_boy': 'Family: Woman, Woman, Boy, Boy',
           'family_woman_woman_girl_girl': 'Family: Woman, Woman, Girl, Girl', 'family_man_boy': 'Family: Man, Boy',
           'family_man_boy_boy': 'Family: Man, Boy, Boy', 'family_man_girl': 'Family: Man, Girl',
           'family_man_girl_boy': 'Family: Man, Girl, Boy', 'family_man_girl_girl': 'Family: Man, Girl, Girl',
           'family_woman_boy': 'Family: Woman, Boy', 'family_woman_boy_boy': 'Family: Woman, Boy, Boy',
           'family_woman_girl': 'Family: Woman, Girl', 'family_woman_girl_boy': 'Family: Woman, Girl, Boy',
           'family_woman_girl_girl': 'Family: Woman, Girl, Girl',
           'family_adult_adult_child': 'Family: Adult, Adult, Child',
           'family_adult_adult_child_child': 'Family: Adult, Adult, Child, Child',
           'family_adult_child': 'Family: Adult, Child', 'family_adult_child_child': 'Family: Adult, Child, Child'}


def title(slug):
    if slug in RENAMED: return RENAMED[slug]
    words = slug.replace('_', ' ').split()
    return ' '.join(w if (k and w in SMALL) else '-'.join(x.capitalize() for x in w.split('-')) for k, w in enumerate(words)).replace('See No Evil', 'See-No-Evil').replace('Hear No Evil', 'Hear-No-Evil').replace('Speak No Evil', 'Speak-No-Evil').replace('Star Struck', 'Star-Struck').replace('Upside Down', 'Upside-Down').replace('Money Mouth', 'Money-Mouth').replace('Zipper Mouth', 'Zipper-Mouth').replace('Crossed Out', 'Crossed-Out')


NAMES = {s.replace('_', '-'): title(s) for s, _ in SPEC}

if __name__ == '__main__':
    out = sys.argv[1]
    os.makedirs(out, exist_ok=True)
    worst = []
    assert len(SPEC) == 1643 and len(set(ORDER)) == 1643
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

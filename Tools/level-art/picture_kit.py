"""The drawing kit of the pictures that bring four shelf themes to two hundred levels, one pixel per cube on a 48 x 48 board.

draw_cute_monsters_to_200.py, draw_element_monsters_to_200.py and draw_puzzles_to_200.py register their pictures with @art
and share these tools: faces, mirrored halves, grounds and skies. The colours are the birthday's (draw_birthday.py).

Colours too close together merge into one when a picture is made into a level, so run() stops if any two colours of a
picture are nearer than MIN_DISTANCE (RGB).

Needs Pillow.
"""
import json, math, os, sys

from PIL import Image, ImageColor, ImageDraw
from draw_mothers_day import Pic, CREAM, CORAL, close_pairs
from draw_birthday import (RED, DRED, PINK, DPINK, LPINK, GOLD, DGOLD, YEL, GRN, DGRN, LGRN, MINT, BRN, DBRN, TAN, SKY, BLUE, NAVY, LBLUE,
                           PURP, DPURP, LPURP, TEAL, GREY, DGREY, LGREY, INK, WHT, ORG, rgb)
from draw_animals_more import RUST, ROSE, OLIVE, waves
from draw_animals_to_200 import Both, leaf, thick, hills, fir

ARTS = []                                                                  # (key, name, ground, drawing), in the script's order
M = 23.5                                                                   # the middle of the board


def art(key, name, back):                                                  # registers a picture
    def add(f): ARTS.append((key, name, back, f)); return f
    return add


class Kit(Pic):
    def __init__(self, bg): super().__init__(bg); self.b = Both(self)
    # ---- faces ----
    def eyes(self, x, y, g, r=3, w=WHT, c=INK, look=(0, 0)):               # two round eyes g from the middle x (one when g is 0)
        for ex in ([x] if not g else [x - g, x + g]):
            ex = round(ex); self.circle(ex, y, r, w); px, py = ex + look[0], y + look[1]; q = max(1, r // 2)
            if r < 3: self.rect((px - 1, py - 1, px, py), c)
            elif r == 3: self.rect((px - 1, py - 1, px + 1, py + 1), c)
            else: self.circle(px, py, q, c)
            if r > 2: self.rect((px - q, py - q, px - q + (r > 5), py - q + (r > 5)), w)
    def shut(self, x, y, g, c=INK, up=1):                                  # two shut eyes: smiling (up 1) or asleep (-1)
        for ex in (x - g, x + g): ex = round(ex); self.line([(ex - 2, y), (ex - 1, y - up), (ex + 1, y - up), (ex + 2, y)], c)
    def smile(self, x, y, w, c=INK, d=2): self.line([(round(x - w), y), (round(x - w + d), y + d), (round(x + w - d), y + d), (round(x + w), y)], c)
    def grin(self, x, y, w, h, teeth=True, tongue=PINK, c=DRED):           # an open laughing mouth, its upper lip at y
        self.chord((x - w, y - h, x + w, y + h), 0, 180, c)
        if tongue: self.ell((x - w // 2, y + h // 2, x + w // 2, y + h), tongue)
        if teeth: self.rect((round(x - w + 2), y, round(x + w - 2), y + 1), WHT)
    def cheeks(self, x, y, g, c=PINK):
        for ex in (x - g, x + g): self.rect((round(ex) - 1, y, round(ex) + 1, y + 1), c)
    def fangs(self, x, y, g, c=WHT):
        for ex in (x - g, x + g): ex = round(ex); self.poly([(ex - 1, y), (ex + 1, y), (ex, y + 2)], c)
    # ---- shapes ----
    def spots(self, pts, c, w=2, h=2):
        for x, y in pts: self.rect((x, y, x + w - 1, y + h - 1), c)
    def shag(self, x, y, rx, ry, n, d, c):                                 # a round body with a shaggy edge, d deep
        pts = []
        for i in range(2 * n):
            a = i * math.pi / n; k = d * (i % 2); pts.append((x + (rx - k) * math.cos(a), y + (ry - k) * math.sin(a)))
        self.poly(pts, c)
    def star(self, x, y, r, c, n=5, k=.45, turn=-90):
        self.poly([(x + r * (k if i % 2 else 1) * math.cos(math.radians(turn + i * 180 / n)), y + r * (k if i % 2 else 1) * math.sin(math.radians(turn + i * 180 / n)))
                   for i in range(2 * n)], c)
    def cloud(self, x, y, c=WHT, k=1): self.ell((x - 7 * k, y - 2 * k, x + 7 * k, y + 3 * k), c); self.ell((x - 4 * k, y - 5 * k, x + 3 * k, y + 2 * k), c)
    def sun(self, x, y, r, c=YEL): self.circle(x, y, r, c)
    def floor(self, y, c, seam=None, every=8):                             # a floor of boards or tiles
        self.rect((0, y, 47, 47), c)
        if seam:
            self.rect((0, y, 47, y), seam)
            for x in range(every // 2, 48, every): self.rect((x, y, x, 47), seam)
    def heart(self, x, y, r, c): self.circle(x - r // 2 - 1, y, r // 2 + 1, c); self.circle(x + r // 2 + 1, y, r // 2 + 1, c); self.poly([(x - r - 1, y + 1), (x + r + 1, y + 1), (x, y + r + 2)], c)


def run(prefix, out):
    os.makedirs(out, exist_ok=True)
    bad = []
    # A level has at most ten colors. A picture drawn with more takes the ones its level came out with, so that the picture
    # and the level stay the same cell for cell.
    merged = json.load(open(os.path.join(os.path.dirname(os.path.abspath(__file__)), 'to_200_merged_colors.json')))
    for key, name, back, draw in ARTS:
        p = Kit(back); draw(p)
        to = {ImageColor.getrgb(a): ImageColor.getrgb(b) for a, b in merged.get(prefix + key, {}).items()}
        if to: p.im.putdata([to.get(c[:3], c[:3]) + c[3:] for c in p.im.getdata()])
        if len(p.im.getcolors()) > 10: bad.append(f'{key}: {len(p.im.getcolors())} colors, a level has ten')
        bad += [f'{key}: {a} and {b} are too close' for a, b in close_pairs(p.im)]
        p.im.save(os.path.join(out, f'{prefix}{key}.png'))
    if bad: sys.exit('\n'.join(bad))
    print(f'{len(ARTS)} pictures in {out}')

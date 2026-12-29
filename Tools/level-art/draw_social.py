"""Draws the Social Media theme's levels (LevelSources/social), one pixel per cube.

Twenty-four things seen on a phone every day, each on a 48 x 36 board of pale periwinkle: the notification badge, a live
stream, the story ring, the follow button, a profile picture, a voice message, a video call, a photo filter, the post
grid, a poll, an emoji reaction, a photo carousel, the typing indicator, read receipts, a group chat, a sticker, a GIF,
the trending arrow, floating hearts, a verification code, a spoiler blur, the timeline, an audio room and last seen.
Drawn from simple shapes only. They are ideas every such app shares, not any app's screen: no logo, no app's name, no
app's own colours or icons (the story ring is teal and yellow, the read ticks are yellow), no writing but the digits of
the badge and of the made-up code. The levels are played by measured difficulty, not in this order.

Colours too close together merge into one when a picture is made into a level, so the script stops if any two colours
of a picture are nearer than MIN_DISTANCE (RGB), and if a picture has more than MAX_COLOURS colours.

    python3 Tools/level-art/draw_social.py LevelSources/social

The pictures are drawn 48 x 36; those whose top row and bottom row are each one colour were then made 48 x 48
by Tools/level-art/pad_to_48x48.py (six rows more above and below): run it again after drawing them.

Needs Pillow.
"""
import itertools, math, os, sys
from PIL import Image, ImageDraw

W, H = 48, 36
MIN_DISTANCE = 40
MAX_COLOURS = 6
BG = '#d9e1fa'                                                             # pale periwinkle
INK, SLATE, GREY, WHT = '#252a3d', '#5c6480', '#a3abc2', '#ffffff'
RED, PINK, ORG, YEL = '#e0394a', '#f07fb0', '#f08a34', '#f7c62f'
PURP, LILAC, BLUE, NAVY, SKY = '#7a45c9', '#b093e6', '#2f74e0', '#1d3f8f', '#7cc0f2'
TEAL, GRN, SKIN, BRN = '#17a398', '#3cae5a', '#eab088', '#7c4a2d'

ORDER = ['notification-badge', 'live-stream', 'story-ring', 'follow-button', 'profile-picture', 'voice-message',
         'video-call', 'photo-filter', 'post-grid', 'poll', 'emoji-reaction', 'photo-carousel', 'typing-indicator',
         'read-receipts', 'group-chat', 'sticker', 'gif', 'trending-arrow', 'floating-hearts', 'verification-code',
         'spoiler-blur', 'timeline', 'audio-room', 'last-seen']
NAMES = {s: 'GIF' if s == 'gif' else ' '.join(w.capitalize() for w in s.split('-')) for s in ORDER}


def rgb(h): return tuple(int(h[i:i + 2], 16) for i in (1, 3, 5)) + (255,)


class Pic:
    def __init__(self):
        self.im = Image.new('RGBA', (W, H), rgb(BG))
        self.d = ImageDraw.Draw(self.im)
    def ell(self, box, c): self.d.ellipse(box, fill=rgb(c))
    def ring(self, box, c, w=1): self.d.ellipse(box, outline=rgb(c), width=w)
    def rect(self, box, c): self.d.rectangle(box, fill=rgb(c))
    def frame(self, box, c, w=1): self.d.rectangle(box, outline=rgb(c), width=w)
    def rrect(self, box, r, c): self.d.rounded_rectangle(box, r, fill=rgb(c))
    def poly(self, pts, c): self.d.polygon(pts, fill=rgb(c))
    def line(self, pts, c, w=1): self.d.line(pts, fill=rgb(c), width=w)
    def arc(self, box, a, b, c, w=1): self.d.arc(box, a, b, fill=rgb(c), width=w)
    def chord(self, box, a, b, c): self.d.chord(box, a, b, fill=rgb(c))
    def pie(self, box, a, b, c): self.d.pieslice(box, a, b, fill=rgb(c))
    def dot(self, x, y, c): self.d.point((x, y), fill=rgb(c))
    def circle(self, x, y, r, c): self.ell((x - r, y - r, x + r, y + r), c)


DIGITS = {'2': ('111', '001', '111', '100', '111'), '3': ('111', '001', '111', '001', '111'),
          '4': ('101', '101', '111', '001', '001'), '7': ('111', '001', '010', '010', '010')}
HEART = ('0110110', '1111111', '1111111', '0111110', '0011100', '0001000')


def bits(p, x, y, rows, c, s=1):                                           # a small bitmap, each bit s cubes wide
    for j, row in enumerate(rows):
        for i, b in enumerate(row):
            if b == '1': p.rect((x + i * s, y + j * s, x + i * s + s - 1, y + j * s + s - 1), c)


def person(p, cx, cy, r, skin, hair, shirt):                               # head, hair and shoulders, r the head's radius
    p.chord((cx - 2 * r, cy + r, cx + 2 * r, cy + 5 * r), 180, 360, shirt)
    p.circle(cx, cy, r, skin)
    p.chord((cx - r, cy - r - 1, cx + r, cy + r - 1), 180, 360, hair)
    eyes = INK if hair in (RED, YEL) else hair
    if r > 3: p.dot(cx - r // 2, cy + 1, eyes); p.dot(cx + r // 2, cy + 1, eyes)


def avatar(p, cx, cy, R, back, skin, hair, shirt):                         # a person cut to a circle
    q = Pic(); q.rect((0, 0, W, H), back)
    person(q, cx, cy - R // 4, max(2, round(R * 0.42)), skin, hair, shirt)
    m = Image.new('L', (W, H), 0); ImageDraw.Draw(m).ellipse((cx - R, cy - R, cx + R, cy + R), fill=255)
    p.im.paste(q.im, (0, 0), m)


def notification_badge(p):
    p.rect((20, 3, 23, 6), ORG)                                            # the bell
    p.ell((11, 5, 32, 26), YEL); p.rect((11, 15, 32, 25), YEL)
    p.poly([(11, 24), (32, 24), (37, 29), (6, 29)], YEL)
    p.rect((14, 13, 15, 23), WHT)                                          # its shine
    p.rect((6, 28, 37, 29), ORG); p.chord((17, 26, 26, 34), 0, 180, ORG)   # rim and clapper
    p.arc((2, 9, 18, 29), 150, 230, INK, 2)                                # ringing
    p.circle(35, 10, 8, RED); bits(p, 33, 5, DIGITS['3'], WHT, 2)          # three unread


def live_stream(p):
    p.rrect((2, 2, 45, 33), 3, INK); p.rect((4, 4, 43, 27), PURP)          # the screen
    person(p, 24, 14, 5, SKIN, INK, WHT); p.rect((4, 28, 43, 31), INK)
    for r in (9, 13): p.arc((24 - r, 14 - r, 24 + r, 14 + r), 150, 210, WHT); p.arc((24 - r, 14 - r, 24 + r, 14 + r), -30, 30, WHT)
    p.rrect((6, 6, 14, 10), 2, RED); p.rect((8, 7, 9, 9), WHT)             # the live light
    p.rect((6, 29, 34, 30), RED); p.rect((35, 29, 41, 30), WHT)            # the broadcast so far
    p.rect((28, 21, 30, 27), INK); p.circle(29, 20, 2, RED)                # a microphone


def story_ring(p):
    for k in range(6):                                                     # six stories, four not seen yet
        p.arc((7, 1, 40, 34), k * 60 - 85, k * 60 - 35, TEAL if k % 2 else YEL, 4)
    p.circle(23, 17, 12, WHT)
    avatar(p, 23, 17, 11, TEAL, SKIN, INK, WHT)
    p.circle(37, 30, 4, INK); p.rect((36, 28, 37, 32), WHT); p.rect((35, 29, 39, 30), WHT)  # add one


def follow_button(p):
    p.rrect((2, 7, 45, 26), 8, NAVY); p.rrect((2, 5, 45, 23), 8, BLUE)     # the button
    p.circle(13, 11, 3, WHT); p.chord((7, 15, 19, 27), 180, 360, WHT)      # a person
    p.rect((26, 12, 36, 14), WHT); p.rect((30, 8, 32, 18), WHT)            # and a plus
    p.poly([(33, 17), (33, 32), (37, 29), (40, 34), (42, 33), (40, 28), (44, 28)], INK)  # the pointer
    for a, b in (((25, 28), (29, 25)), ((23, 32), (29, 30)), ((45, 20), (47, 17))): p.line([a, b], YEL, 2)


def profile_picture(p):
    p.circle(22, 17, 16, WHT)
    avatar(p, 22, 17, 14, ORG, SKIN, BRN, TEAL)
    p.frame((16, 13, 20, 16), BRN); p.frame((23, 13, 27, 16), BRN); p.line([(20, 14), (23, 14)], BRN)  # glasses
    p.line([(20, 18), (24, 18)], WHT)
    p.circle(37, 27, 7, TEAL)                                              # change it: a camera
    p.rect((33, 25, 41, 30), WHT); p.rect((35, 23, 38, 24), WHT); p.circle(37, 27, 1, TEAL)


def voice_message(p):
    p.rrect((2, 4, 45, 25), 6, PURP); p.poly([(5, 20), (15, 25), (4, 31)], PURP)
    p.circle(11, 14, 6, WHT); p.poly([(9, 10), (9, 18), (15, 14)], INK)    # play
    for k, h in enumerate((2, 5, 3, 7, 5, 8, 4, 6, 3, 5, 2)):              # the wave, half of it heard
        x = 20 + 2 * k
        p.line([(x, 14 - h), (x, 14 + h)], YEL if k < 5 else LILAC)
    p.circle(29, 14, 2, WHT)
    p.rrect((30, 26, 34, 31), 2, INK); p.arc((28, 25, 36, 33), 0, 180, INK); p.line([(32, 33), (32, 34)], INK)  # a mic


def video_call(p):
    p.rrect((1, 1, 46, 34), 3, YEL); p.rrect((1, 1, 30, 34), 3, SKY); p.rect((25, 1, 34, 34), YEL)   # two callers side by side,
    p.rect((23, 1, 24, 25), INK)                                           # to the edge: a frame would shut them in
    person(p, 13, 12, 5, SKIN, INK, RED); person(p, 34, 12, 5, SKIN, RED, SKY)
    p.rect((1, 26, 46, 31), INK); p.rrect((1, 27, 46, 34), 3, INK)
    p.rect((4, 5, 6, 9), YEL); p.rect((39, 4, 42, 7), SKY)                 # a lamp, a window
    p.rrect((19, 27, 28, 32), 2, RED); p.rect((21, 29, 26, 30), SKIN)      # hang up
    p.circle(10, 29, 2, SKY); p.circle(37, 29, 2, YEL)                     # mute, camera


def photo_filter(p):
    p.rect((2, 1, 45, 34), WHT)
    p.rect((4, 3, 23, 30), SKY); p.rect((24, 3, 43, 30), YEL)              # one view, before and after
    p.circle(24, 11, 6, YEL); p.d.pieslice((18, 5, 30, 17), -90, 90, fill=rgb(WHT))
    p.poly([(4, 24), (12, 15), (20, 23), (23, 21), (23, 30), (4, 30)], GRN)
    p.poly([(24, 20), (32, 13), (43, 24), (43, 30), (24, 30)], PURP)
    p.rect((23, 1, 24, 32), WHT); p.circle(24, 25, 3, WHT); p.rect((22, 25, 25, 25), PURP)  # the slider
    for k, c in enumerate((SKY, GRN, YEL, PURP)): p.rect((12 + 6 * k, 32, 15 + 6 * k, 33), c)


def post_grid(p):
    back = (SKY, YEL, RED, GRN, WHT, SKY, YEL, RED, GRN)
    at = [(1 + 16 * (k % 3), 1 + 12 * (k // 3)) for k in range(9)]
    for (x, y), c in zip(at, back): p.rect((x, y, x + 13, y + 9), c)
    def o(k): return at[k]
    x, y = o(0); p.poly([(x, y + 9), (x + 5, y + 3), (x + 10, y + 9)], GRN); p.circle(x + 11, y + 2, 1, YEL)
    x, y = o(1); p.circle(x + 6, y + 5, 3, RED); p.dot(x + 6, y + 1, GRN); p.dot(x + 7, y, GRN)
    x, y = o(2); bits(p, x + 3, y + 2, HEART, WHT)
    x, y = o(3); p.circle(x + 6, y + 4, 3, WHT); p.circle(x + 6, y + 4, 1, YEL)
    x, y = o(4); p.rect((x + 3, y + 3, x + 8, y + 8), RED); p.frame((x + 8, y + 4, x + 10, y + 6), RED); p.line([(x + 5, y + 1), (x + 5, y + 2)], SKY)
    x, y = o(5); p.poly([(x + 6, y + 1), (x + 6, y + 6), (x + 11, y + 6)], WHT); p.rect((x + 3, y + 7, x + 10, y + 8), RED)
    x, y = o(6); p.rect((x + 2, y + 4, x + 11, y + 9), WHT); p.poly([(x + 1, y + 4), (x + 6, y), (x + 12, y + 4)], RED); p.rect((x + 5, y + 6, x + 7, y + 9), SKY)
    x, y = o(7); p.circle(x + 6, y + 5, 3, YEL); p.dot(x + 5, y + 4, RED); p.dot(x + 7, y + 4, RED); p.line([(x + 5, y + 6), (x + 7, y + 6)], RED)
    x, y = o(8); p.ell((x + 3, y + 3, x + 9, y + 7), SKY); p.poly([(x + 9, y + 5), (x + 12, y + 2), (x + 12, y + 8)], SKY); p.dot(x + 5, y + 4, WHT)


def poll(p):
    p.rrect((2, 1, 45, 34), 3, WHT)
    p.rect((6, 4, 30, 5), GREY); p.rect((6, 7, 22, 7), GREY)               # the question
    for y, w, c in ((10, 30, BLUE), (18, 18, ORG), (26, 10, PINK)):        # three answers and their share
        p.rect((12, y, 42, y + 5), BG); p.rect((12, y, 12 + w, y + 5), c)
        p.circle(7, y + 2, 2, c if c == BLUE else GREY)
        if c != BLUE: p.dot(7, y + 2, WHT)
    p.line([(35, 12), (37, 14)], WHT, 2); p.line([(37, 14), (41, 10)], WHT, 2)  # the one you chose


def emoji_reaction(p):
    p.rrect((2, 12, 45, 31), 5, SLATE); p.poly([(36, 28), (45, 24), (45, 34)], SLATE)  # a message
    for y, x in ((21, 38), (24, 32), (27, 22)): p.rect((7, y, x, y), WHT)
    p.rrect((5, 1, 42, 17), 8, INK); p.rrect((6, 2, 41, 16), 7, WHT)       # the reactions to choose from
    bits(p, 9, 6, HEART, RED)
    p.circle(24, 9, 5, YEL); p.line([(21, 7), (22, 7)], INK); p.line([(26, 7), (27, 7)], INK); p.chord((21, 6, 27, 13), 0, 180, INK); p.line([(23, 12), (25, 12)], RED)
    p.circle(36, 9, 4, YEL); p.dot(34, 8, INK); p.dot(38, 8, INK); p.circle(36, 11, 1, INK)


def photo_carousel(p):
    p.rect((0, 7, 8, 25), ORG); p.rect((39, 7, 47, 25), ORG)               # the photos before and after
    p.poly([(0, 25), (0, 16), (8, 25)], INK); p.circle(44, 13, 2, WHT)
    p.rect((10, 2, 37, 28), WHT); p.rect((12, 4, 35, 26), SKY)             # the one shown
    p.poly([(12, 26), (20, 13), (27, 22), (30, 18), (35, 26)], GRN); p.poly([(18, 16), (20, 13), (22, 16)], WHT)
    p.circle(30, 9, 3, ORG)
    p.circle(8, 15, 3, INK); p.line([(9, 13), (7, 15), (9, 17)], WHT); p.circle(39, 15, 3, INK); p.line([(38, 13), (40, 15), (38, 17)], WHT)
    for k in range(5): p.rect((14 + 4 * k, 31, 15 + 4 * k, 32), INK if k == 2 else WHT)  # where you are


def typing_indicator(p):
    p.rrect((8, 3, 46, 27), 9, SLATE); p.rrect((9, 4, 45, 26), 8, WHT)     # an empty bubble
    p.poly([(10, 20), (20, 26), (7, 31)], WHT)
    for x, y, c in ((18, 17, PURP), (27, 12, LILAC), (36, 15, PURP)): p.circle(x, y, 3, c)  # the three dots, bouncing
    p.circle(4, 30, 3, SLATE)


def read_receipts(p):
    p.rrect((2, 3, 45, 29), 6, PURP); p.poly([(34, 26), (45, 22), (46, 34)], PURP)  # a message sent
    for y, x in ((8, 38), (12, 30), (16, 22)): p.rect((8, y, x, y + 1), LILAC)
    for x in (22, 29): p.line([(x, 21), (x + 3, 25), (x + 10, 15)], YEL, 2)  # two ticks: read


def group_chat(p):
    p.rrect((3, 1, 17, 9), 3, YEL); p.poly([(8, 8), (12, 8), (9, 12)], YEL)
    p.rrect((30, 1, 44, 9), 3, BLUE); p.poly([(35, 8), (39, 8), (38, 12)], BLUE)
    for x in (7, 10, 13): p.rect((x - 1, 5, x, 5), INK)
    for y in (4, 6): p.rect((33, y, 41, y), YEL)
    person(p, 9, 19, 5, SKIN, INK, RED); person(p, 39, 19, 5, SKIN, RED, YEL)
    person(p, 24, 15, 6, SKIN, YEL, BLUE)
    p.line([(22, 19), (26, 19)], RED)
    p.rect((0, 34, 47, 35), BG)


def sticker(p):
    p.poly([(9, 1), (20, 6), (28, 6), (39, 1), (42, 18), (38, 30), (24, 34), (10, 30), (6, 18)], WHT)  # the cut edge
    p.poly([(11, 4), (19, 9), (12, 14)], ORG); p.poly([(37, 4), (29, 9), (36, 14)], ORG)  # a cat's ears
    p.poly([(13, 7), (17, 9), (13, 12)], PINK); p.poly([(35, 7), (31, 9), (35, 12)], PINK)
    p.ell((9, 8, 39, 31), ORG)
    for x in (22, 24, 26): p.line([(x, 8), (x, 12)], INK)                  # stripes
    for x in (17, 30): p.rect((x, 16, x + 1, 19), INK); p.dot(x, 16, WHT)
    p.circle(14, 22, 2, PINK); p.circle(34, 22, 2, PINK)
    p.poly([(22, 21), (26, 21), (24, 23)], INK); p.arc((19, 21, 24, 26), 0, 180, INK); p.arc((24, 21, 29, 26), 0, 180, INK)
    p.poly([(30, 33), (42, 20), (32, 23)], GREY)                           # one corner peeling


def gif(p):
    p.rect((1, 10, 46, 33), INK)                                           # three frames of a film
    for x in range(3, 46, 4): p.rect((x, 11, x + 1, 12), WHT); p.rect((x, 31, x + 1, 32), WHT)
    for k, x in enumerate((3, 18, 33)):
        w = 12 if k < 2 else 11
        p.rect((x, 14, x + w, 29), YEL); p.rect((x, 28, x + w, 29), TEAL)
        p.circle(x + 6, (24, 18, 24)[k], 3, RED); p.dot(x + 5, (23, 17, 23)[k], WHT)  # a ball bouncing
    p.arc((14, 1, 33, 13), 180, 350, TEAL, 2); p.poly([(29, 5), (37, 5), (33, 9)], TEAL)  # over and over


def trending_arrow(p):
    for k, h in enumerate((6, 10, 8, 15, 20)):                             # bars going up
        x = 6 + 8 * k
        p.rect((x, 32 - h, x + 5, 32), SKY); p.rect((x + 4, 32 - h, x + 5, 32), BLUE)
    p.line([(3, 22), (14, 14), (21, 18), (38, 5)], RED, 3)
    p.poly([(32, 2), (44, 1), (42, 13)], RED)
    p.rect((3, 33, 45, 34), INK)


def floating_hearts(p):
    p.rrect((2, 7, 19, 34), 3, INK); p.rect((4, 10, 17, 30), PURP); p.rect((9, 32, 12, 32), WHT)  # a phone
    bits(p, 7, 17, HEART, PINK)
    for x, y, s, c in ((22, 22, 1, PINK), (28, 12, 2, RED), (22, 6, 1, PURP), (36, 27, 1, RED), (31, 2, 1, PINK),
                       (40, 3, 1, PURP), (39, 19, 1, PINK), (27, 28, 1, PURP)):  # rising out of it
        bits(p, x, y, HEART, c, s); p.dot(x + s, y + s, WHT)


def verification_code(p):
    p.arc((18, 1, 29, 15), 180, 360, INK, 2); p.rect((18, 7, 19, 10), INK); p.rect((28, 7, 29, 10), INK)  # a padlock
    p.rrect((15, 9, 32, 19), 2, YEL); p.rect((22, 11, 25, 13), INK); p.rect((23, 14, 24, 16), INK)
    for k, x in enumerate((1, 13, 25, 37)):                                # a made-up code, the last digit to come
        p.rect((x, 21, x + 9, 34), BLUE if k < 3 else GRN); p.rect((x + 1, 22, x + 8, 33), WHT)
        if k < 3: bits(p, x + 2, 23, DIGITS['724'[k]], INK, 2)
        else: p.rect((x + 4, 24, x + 5, 31), GRN)


def spoiler_blur(p):
    tones = (PURP, LILAC, PINK)
    for j in range(8):                                                     # a photo gone to big soft squares
        for i in range(11):
            p.rect((2 + 4 * i, 2 + 4 * j, 5 + 4 * i, 5 + 4 * j), tones[(i * i + 2 * j + i * j) % 3])
    p.circle(23, 17, 10, INK)
    p.ell((15, 12, 31, 22), WHT); p.circle(23, 17, 3, PURP); p.dot(22, 16, WHT)  # an eye
    p.line([(16, 24), (30, 10)], INK, 3); p.line([(17, 24), (31, 10)], WHT)  # crossed out


def timeline(p):
    p.rect((22, 1, 24, 34), SLATE)                                         # the line of days
    for k, (y, c) in enumerate(((2, RED), (13, YEL), (24, TEAL))):
        x = 27 if k % 2 == 0 else 1
        p.rect((x, y, x + 18, y + 9), WHT); p.rect((x + 1, y + 1, x + 7, y + 8), c)  # a post
        p.rect((x + 9, y + 2, x + 16, y + 2), SLATE); p.rect((x + 9, y + 4, x + 14, y + 4), SLATE); bits(p, x + 9, y + 6, ('101', '111', '010'), RED)
        p.circle(23, y + 4, 3, c); p.dot(23, y + 4, WHT)
        o = 5 if k % 2 == 0 else 29                                        # its hour, across the line
        p.rect((o, y + 3, o + 12, y + 5), c)


def audio_room(p):
    p.rrect((1, 1, 46, 34), 5, PURP)
    for k, (x, y) in enumerate(((10, 10), (24, 10), (38, 10), (10, 25), (38, 25))):  # listeners round the room
        if k == 1: p.circle(x, y, 8, GRN)                                   # the one talking
        avatar(p, x, y, 6, WHT, SKIN, INK, GRN if k % 2 else INK)
    p.rrect((21, 19, 26, 27), 2, WHT); p.rect((21, 22, 26, 22), INK); p.rect((21, 24, 26, 24), INK)  # the microphone
    p.arc((18, 18, 29, 29), 10, 170, INK); p.rect((23, 30, 24, 31), INK); p.rect((20, 32, 27, 32), INK)


def last_seen(p):
    avatar(p, 18, 17, 15, SLATE, GREY, INK, WHT)                            # someone gone grey
    p.circle(36, 25, 9, INK); p.circle(36, 25, 7, WHT)                     # and how long ago
    p.line([(36, 25), (36, 20)], ORG, 2); p.line([(36, 25), (40, 27)], ORG, 2)
    for x, y in ((36, 19), (42, 25), (36, 31), (30, 25)): p.dot(x, y, INK)


DRAW = {s: globals()[s.replace('-', '_')] for s in ORDER}


if __name__ == '__main__':
    out = sys.argv[1]
    os.makedirs(out, exist_ok=True)
    for slug in ORDER:
        p = Pic(); DRAW[slug](p); im = p.im
        cols = sorted({c[:3] for c in im.get_flattened_data()})
        if len(cols) > MAX_COLOURS: sys.exit(f'{slug}: {len(cols)} colours, more than {MAX_COLOURS}')
        near = min(((math.dist(a, b), a, b) for a, b in itertools.combinations(cols, 2)), default=(999, None, None))
        if near[0] < MIN_DISTANCE: sys.exit(f'{slug}: colours {near[1]} and {near[2]} are only {near[0]:.0f} apart')
        im.convert('RGB').save(os.path.join(out, f'soc-{slug}.png'))
        print(f'soc-{slug}: {NAMES[slug]}, {len(cols)} colours, nearest pair {near[0]:.0f}')

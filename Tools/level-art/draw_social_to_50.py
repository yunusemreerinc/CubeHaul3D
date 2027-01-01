"""Draws the twenty-six pictures that bring the Social Media theme to fifty levels (LevelSources/social), one pixel per cube.

More of what happens on a phone full of friends: hearts doubled, things pinned, saved and shared, a story with a selfie
stick, an unboxing, the missed call, memories, the muted friend and the break from it all. All of them are this project's own
drawings (no app's screen, no outside artwork, no brand or logo); the theme places them by measured difficulty.

    python3 Tools/level-art/draw_social_to_50.py LevelSources/social

Needs Pillow.
"""
from fifty import *

P = 'soc-'
NAMES = {P + k: v for k, v in {
    'double-tap': 'Double Tap', 'selfie-stick': 'Selfie Stick', 'hashtag': 'Hashtag', 'mention': 'Mention', 'share-post': 'Share the Post', 'saved-posts': 'Saved Posts', 'pinned-message': 'Pinned Message',
    'missed-call': 'Missed Call', 'muted-chat': 'Muted Chat', 'friend-request': 'Friend Request', 'check-in': 'Check In Here', 'birthday-reminder': 'Birthday Reminder', 'verified-badge': 'Verified Badge', 'comment-thread': 'Comment Thread',
    'dance-video': 'Dance Video', 'food-photo': 'Photo Before Eating', 'memories': 'Memories', 'blocked-user': 'Blocked User', 'event-invite': 'Event Invite', 'online-friends': 'Friends Online', 'link-in-bio': 'Link in the Bio',
    'ring-light': 'Ring Light', 'screen-time': 'Screen Time', 'new-followers': 'New Followers', 'vanishing-photo': 'Vanishing Photo', 'face-filter': 'Cat-Ear Filter'}.items()}


def phone(p, x0=11, y0=1, x1=36, y1=46, screen=WHT, c=INK):                # a phone upright; what it shows goes on it
    p.rrect((x0, y0, x1, y1), 3, c); p.rect((x0 + 2, y0 + 4, x1 - 2, y1 - 5), screen); m = (x0 + x1) // 2; p.rect((m - 2, y0 + 2, m + 3, y0 + 2), GREY); p.rect((m - 1, y1 - 3, m + 2, y1 - 2), GREY)
def bubble(p, x0, y0, x1, y1, c, left=True):
    p.rrect((x0, y0, x1, y1), 3, c); p.poly([(x0 + 3, y1 - 1), (x0 + 10, y1 - 1), (x0 + 1, y1 + 6)] if left else [(x1 - 3, y1 - 1), (x1 - 10, y1 - 1), (x1 - 1, y1 + 6)], c)
def face(p, x, y, r, hair, skin=SKIN, shirt=None):
    if shirt: p.chord((x - r - 2, y + r - 1, x + r + 2, y + r * 3), 180, 360, shirt)
    p.circle(x, y, r, skin); p.chord((x - r, y - r, x + r, y + r - 1), 180, 360, hair); p.dot(x - r // 2, y + 1, INK); p.dot(x + r // 2, y + 1, INK)


def double_tap(p):
    phone(p, screen=LPURP); p.rect((13, 9, 34, 31), SKY); p.circle(29, 14, 3, YEL); p.poly([(13, 31), (20, 20), (28, 31)], GRN); p.poly([(23, 31), (29, 24), (34, 31)], TEAL); p.poly([(23, 29), (14, 20), (14, 15), (18, 12), (23, 16), (28, 12), (32, 15), (32, 20)], WHT); p.poly([(23, 27), (16, 20), (16, 16), (18, 14), (23, 19), (28, 14), (30, 16), (30, 20)], RED)
    p.heart(15, 34, RED); p.rect((22, 35, 31, 36), PURP); p.tube([(44, 47), (40, 37), (35, 29)], SKIN, 5); ring(p, 35, 28, 6, ORG, 1); p.rect((38, 43, 47, 47), BLUE)


def selfie_stick(p):
    p.ell((-8, 36, 55, 62), GRN); p.poly([(0, 38), (10, 24), (20, 38)], TEAL); face(p, 19, 23, 6, BRN, shirt=RED); face(p, 33, 25, 6, YEL, TAN, BLUE); face(p, 7, 27, 5, INK, shirt=PURP); p.line([(38, 34), (41, 12)], GREY, 2); p.rrect((31, 2, 46, 11), 1, INK); p.rect((33, 4, 44, 9), PINK); p.circle(38, 6, 1, WHT); p.sparks(((27, 5), (24, 11)), YEL); p.rect((17, 26, 21, 27), WHT); p.rect((31, 28, 35, 29), WHT); cloud(p, 9, 7, WHT)


def hashtag(p):
    p.rrect((2, 2, 45, 45), 7, PURP); p.line([(20, 7), (14, 40)], WHT, 5); p.line([(34, 7), (28, 40)], WHT, 5); p.rect((7, 15, 40, 19), WHT); p.rect((6, 28, 39, 32), WHT); p.line([(20, 7), (14, 40)], YEL, 2); p.line([(34, 7), (28, 40)], YEL, 2); p.circle(40, 40, 7, RED); p.txt(37, 37, '12', WHT)


def mention(p):
    bubble(p, 2, 3, 45, 38, TEAL); ring(p, 21, 20, 13, WHT, 3); p.circle(21, 20, 6, WHT); p.circle(21, 20, 3, TEAL); p.rect((26, 14, 28, 25), WHT); p.rect((28, 23, 33, 25), WHT); p.rect((28, 26, 34, 30), TEAL); p.rect((31, 17, 33, 25), WHT); p.circle(40, 7, 6, RED); p.txt(39, 4, '1', WHT); p.rect((15, 42, 43, 44), GOLD)


def share_post(p):
    p.rrect((2, 8, 30, 40), 2, WHT); face(p, 9, 15, 4, BRN); p.rect((16, 12, 26, 13), NAVY); p.rect((16, 16, 23, 17), LGREY); p.rect((5, 21, 27, 34), SKY); p.poly([(5, 34), (13, 25), (21, 34)], GRN); p.circle(22, 25, 2, YEL); p.heart(5, 36, RED); p.rect((2, 40, 30, 41), LGREY)
    p.poly([(31, 10), (46, 22), (31, 34), (31, 27), (24, 28), (19, 37), (20, 25), (25, 18), (31, 17)], INK); p.poly([(33, 14), (43, 22), (33, 30), (33, 24), (25, 25), (22, 29), (23, 24), (27, 20), (33, 20)], ORG)


def saved_posts(p):
    p.poly([(3, 12), (18, 12), (21, 16), (44, 16), (44, 44), (3, 44)], GOLD); p.rrect((8, 6, 24, 30), 1, WHT); p.rect((10, 8, 22, 22), RED); p.heart(13, 12, WHT); p.rrect((22, 3, 39, 28), 1, WHT); p.rect((24, 5, 37, 20), TEAL); p.circle(30, 12, 4, YEL); p.rect((3, 22, 44, 44), YEL); p.rect((3, 22, 44, 23), GOLD); p.poly([(18, 24), (30, 24), (30, 41), (24, 35), (18, 41)], NAVY); p.poly([(20, 24), (28, 24), (28, 37), (24, 33), (20, 37)], BLUE)


def pinned_message(p):
    bubble(p, 3, 14, 40, 37, YEL); p.rect((8, 20, 30, 21), BRN); p.rect((8, 25, 35, 26), BRN); p.rect((8, 30, 25, 31), BRN); p.line([(33, 20), (27, 26)], GREY, 2); p.poly([(30, 15), (37, 22), (40, 18), (44, 10), (42, 8), (34, 12)], DRED); p.poly([(37, 2), (46, 11), (44, 13), (35, 4)], RED); p.poly([(36, 9), (39, 6), (42, 9), (39, 14)], RED); p.rect((20, 42, 44, 44), PURP)


def missed_call(p):
    phone(p, 9, 1, 38, 46, NAVY); face(p, 23, 15, 6, BRN, shirt=ORG); p.rect((11, 27, 36, 41), NAVY); p.tube([(13, 36), (16, 31), (31, 31), (34, 36)], RED, 4); p.rect((11, 35, 16, 38), RED); p.rect((31, 35, 36, 38), RED); p.rect((18, 39, 29, 40), WHT)
    p.circle(37, 8, 7, RED); p.txt(36, 5, '3', WHT); [p.arc((a, 12, a + 12, 34), s, e, YEL, 2) for a, s, e in ((0, 130, 230), (36, 310, 50))]


def muted_chat(p):
    bubble(p, 2, 4, 45, 37, GREY); p.chord((12, 9, 30, 40), 180, 360, YEL); p.rect((12, 24, 30, 27), YEL); p.rect((10, 27, 32, 29), GOLD); p.circle(21, 31, 2, GOLD); p.circle(21, 9, 2, GOLD); p.line([(9, 8), (34, 33)], INK, 5); p.line([(9, 8), (34, 33)], RED, 3); p.txt(33, 20, 'Z', WHT); p.txt(37, 14, 'Z', WHT); p.txt(41, 8, 'Z', WHT); p.rect((14, 42, 40, 44), LPURP)


def friend_request(p):
    p.rrect((2, 4, 45, 43), 3, WHT); p.circle(15, 17, 9, SKY); face(p, 15, 15, 5, RUST, shirt=GRN); p.rect((28, 11, 41, 13), NAVY); p.rect((28, 17, 37, 18), LGREY); p.rect((2, 27, 45, 28), LPURP); p.rrect((5, 31, 22, 39), 2, BLUE); p.rrect((26, 31, 42, 39), 2, CORAL); p.line([(9, 35), (12, 38), (18, 32)], WHT, 2); p.line([(31, 32), (37, 38)], WHT, 2); p.line([(37, 32), (31, 38)], WHT, 2); p.circle(41, 6, 5, RED); p.rect((40, 4, 41, 8), WHT); p.rect((39, 5, 43, 6), WHT)


def check_in(p):
    p.ell((-10, 34, 58, 62), LGRN); p.rect((4, 22, 19, 42), CREAM); p.rect((3, 19, 20, 22), RED); p.rect((7, 30, 12, 42), BRN); p.rect((14, 27, 17, 31), SKY); tree(p, 41, 30, 7, GRN, BRN); p.poly([(18, 18), (36, 18), (27, 37)], DPURP); p.circle(27, 15, 11, DPURP); p.circle(27, 15, 9, PURP); p.poly([(20, 20), (34, 20), (27, 33)], PURP); p.circle(27, 14, 5, WHT); p.line([(25, 14), (26, 16), (30, 12)], GRN, 2); p.ell((21, 37, 33, 41), GRN); p.sparks(((6, 8), (12, 13), (42, 6)), YEL)


def birthday_reminder(p):
    phone(p, screen=SKY); p.rrect((3, 9, 44, 27), 2, WHT); p.rect((7, 19, 19, 24), PINK); p.rect((7, 17, 19, 19), YEL); p.rect((12, 13, 13, 17), TEAL); p.dot(12, 12, RED); p.dot(13, 11, RED); p.rect((23, 13, 40, 14), NAVY); p.rect((23, 18, 36, 19), LGREY); p.rect((23, 22, 31, 23), LGREY); p.rect((3, 27, 44, 28), LPURP)
    [(p.circle(x, y, 3, c), p.line([(x, y + 4), (x + 1, y + 7)], WHT, 1)) for x, y, c in ((18, 33, RED), (24, 31, YEL), (30, 33, GRN))]; gift(p, (1, 35, 11, 46), TEAL, YEL); p.sparks(((42, 34), (44, 42), (5, 4), (42, 4)), PINK, TEAL)


def verified_badge(p):
    p.poly([at(23.5, 22, i * 22.5, 21 if i % 2 else 17) for i in range(16)], BLUE); p.circle(23, 22, 14, SKY); p.line([(15, 22), (21, 28), (33, 15)], INK, 7); p.line([(15, 22), (21, 28), (33, 15)], WHT, 4); p.poly([(13, 36), (20, 39), (17, 47), (8, 44)], RED); p.poly([(34, 36), (27, 39), (30, 47), (39, 44)], RED); p.sparks(((5, 5), (43, 8), (43, 40)), GOLD)


def comment_thread(p):
    p.rrect((1, 1, 46, 46), 3, WHT); p.rect((7, 9, 8, 38), LPURP)
    for x, y, h, c, s, w in ((8, 9, BRN, BLUE, SKIN, 20), (15, 24, YEL, TEAL, TAN, 16), (15, 38, INK, ORG, SKIN, 14)): p.rect((7, y, x, y + 1), LPURP); face(p, x, y, 5, h, s); p.rrect((x + 8, y - 5, 43, y + 6), 2, c); p.rect((x + 11, y - 2, x + 9 + w, y - 1), WHT); p.rect((x + 11, y + 2, x + 18, y + 3), WHT)
    p.heart(37, 12, RED)


def dance_video(p):
    phone(p, 5, 1, 42, 46, PURP); p.rect((7, 33, 40, 41), DPURP); p.poly([(7, 5), (14, 5), (30, 33), (16, 33)], LPURP); p.circle(23, 12, 3, TAN); p.chord((19, 7, 27, 15), 180, 360, INK); p.rect((21, 16, 26, 24), YEL); p.tube([(21, 17), (15, 14), (15, 8)], TAN, 2); p.tube([(26, 17), (32, 20), (35, 15)], TAN, 2); p.line([(22, 25), (18, 31), (21, 37)], BLUE, 3); p.line([(25, 25), (30, 30), (29, 37)], BLUE, 3); p.rect((20, 37, 24, 38), WHT); p.rect((28, 37, 32, 38), WHT)
    p.heart(34, 24, RED); p.art(9, 21, ('.##', '.#.', '.#.', '##.', '##.'), WHT); p.art(33, 7, ('.##', '.#.', '##.', '##.'), WHT)


def food_photo(p):
    p.rect((0, 0, 47, 47), TEAL); [p.rect((x, 0, x + 1, 47), DGRN) for x in range(5, 48, 11)]; p.circle(23, 30, 17, WHT); p.circle(23, 30, 13, LGREY); p.circle(23, 30, 12, WHT); p.ell((13, 24, 27, 37), YEL); p.circle(19, 30, 3, ORG); p.ell((25, 20, 34, 30), RED); p.ell((27, 30, 34, 38), GRN)
    p.rrect((8, 1, 39, 20), 2, INK); p.rect((11, 3, 36, 18), LBLUE); p.ell((16, 6, 31, 16), WHT); p.ell((18, 8, 25, 14), YEL); p.circle(21, 11, 1, ORG); p.rect((26, 8, 29, 11), RED); p.rect((26, 12, 28, 13), GRN); p.poly([(0, 10), (8, 8), (11, 13), (8, 17), (0, 19)], SKIN); p.poly([(47, 10), (39, 8), (36, 13), (39, 17), (47, 19)], SKIN)


def memories(p):
    p.rrect((3, 2, 32, 34), 1, WHT); p.rect((6, 5, 29, 26), ORG); p.circle(17, 16, 5, YEL); p.rect((6, 20, 29, 26), BLUE); p.poly([(12, 21), (22, 21), (20, 24), (14, 24)], BRN); p.poly([(17, 20), (17, 11), (22, 20)], WHT); p.rect((8, 29, 22, 30), LGREY)
    p.circle(32, 32, 14, INK); p.circle(32, 32, 12, CREAM); p.arc((23, 23, 41, 41), 60, 330, PURP, 3); p.poly([(36, 21), (44, 23), (38, 30)], PURP); p.line([(32, 25), (32, 32), (36, 35)], RED, 2)


def blocked_user(p):
    p.circle(23, 23, 22, LGREY); p.chord((7, 27, 39, 60), 180, 360, NAVY)
    p.circle(23, 18, 8, GREY); p.chord((15, 9, 31, 22), 180, 360, INK); p.rect((20, 19, 21, 20), INK); p.rect((26, 19, 27, 20), INK)
    for y in range(48):
        for x in range(48):
            if math.hypot(x - 23.5, y - 23.5) > 22: p.dot(x, y, GROUND)
    ring(p, 23, 23, 22, RED, 4); p.line([(9, 9), (38, 38)], RED, 4); p.rrect((28, 34, 46, 46), 2, INK); p.rrect((29, 35, 45, 45), 1, YEL); p.rect((32, 39, 42, 41), INK)


def event_invite(p):
    p.rrect((5, 6, 42, 44), 2, WHT); p.rect((5, 6, 42, 15), RED); [p.rect((x, 2, x + 2, 9), INK) for x in (12, 33)]; [p.rect((9 + i % 6 * 5, 19 + i // 6 * 5, 11 + i % 6 * 5, 21 + i // 6 * 5), LGREY) for i in range(30) if 19 + i // 6 * 5 < 42]; p.circle(20, 30, 7, ORG); p.star(17, 27, WHT); p.rrect((26, 33, 46, 45), 2, GRN); p.line([(30, 38), (34, 42), (42, 35)], WHT, 2); p.txt(18, 8, 'FRI', WHT)


def online_friends(p):
    p.rrect((3, 2, 44, 45), 3, WHT); p.rect((3, 2, 44, 9), BLUE); p.rect((7, 5, 22, 6), WHT)
    for i, (h, s, c, w) in enumerate(((RUST, SKIN, LGRN, 15), (INK, TAN, LGRN, 19), (YEL, SKIN, GREY, 12))): y = 16 + i * 12; face(p, 11, y, 5, h, s); p.circle(16, y + 4, 2, c); p.rect((21, y - 3, 21 + w, y - 2), NAVY); p.rect((21, y + 2, 21 + w - 5, y + 2), LGREY); p.rect((6, y + 7, 41, y + 7), LPURP)
    p.circle(38, 5, 2, LGRN)


def link_in_bio(p):
    phone(p, 7, 1, 40, 46, PINK); face(p, 23, 13, 6, BRN, shirt=None); [p.rrect((11, y, 36, y + 5), 1, c) for y, c in ((23, WHT), (30, YEL), (37, WHT))]; p.rect((13, 32, 15, 34), TEAL); p.rect((23, 25, 32, 26), LPURP); p.rect((23, 32, 32, 33), RED); p.poly([(33, 31), (33, 43), (36, 41), (39, 46), (41, 45), (38, 40), (42, 40)], INK); p.poly([(35, 35), (35, 39), (38, 38)], WHT); p.sparks(((3, 8), (44, 12)), ORG)


def ring_light(p):
    p.rect((0, 0, 47, 47), DPURP); ring(p, 23, 18, 17, WHT, 5); ring(p, 23, 18, 15, YEL, 1); p.line([(23, 36), (23, 47)], GREY, 2); p.line([(23, 40), (13, 47)], GREY, 2); p.line([(23, 40), (34, 47)], GREY, 2); p.rrect((17, 7, 30, 29), 1, INK); p.rect((19, 9, 28, 26), SKY); face(p, 23, 16, 4, RUST, shirt=RED); p.rect((17, 27, 30, 29), INK); p.circle(21, 11, 1, RED); p.sparks(((4, 6), (43, 5), (5, 36), (42, 34)), LPURP)


def screen_time(p):
    phone(p, screen=WHT); p.poly([(16, 9), (31, 9), (25, 17), (25, 19), (31, 27), (16, 27), (22, 19), (22, 17)], ORG); p.poly([(18, 11), (29, 11), (24, 17)], WHT); p.poly([(19, 26), (28, 26), (24, 21)], YEL); p.poly([(20, 13), (27, 13), (24, 17)], YEL); p.rect((15, 7, 32, 9), BRN); p.rect((15, 27, 32, 29), BRN)
    for i, (h, c) in enumerate(((5, GRN), (8, BLUE), (4, GRN), (9, RED), (6, BLUE))): p.rect((15 + i * 4, 40 - h, 17 + i * 4, 40), c)
    p.circle(39, 10, 6, TEAL); p.line([(39, 7), (39, 10), (42, 10)], WHT, 1); p.circle(7, 38, 5, LPURP); p.line([(7, 35), (7, 38)], INK, 1)


def new_followers(p):
    for x, h, c, y, s in ((7, INK, TEAL, 23, TAN), (40, YEL, PURP, 23, SKIN), (15, RUST, GRN, 27, SKIN), (32, INK, ORG, 27, TAN), (23, BRN, RED, 31, SKIN)): face(p, x, y, 5, h, s, c)
    p.rrect((8, 2, 39, 16), 3, NAVY); p.poly([(20, 15), (27, 15), (23, 20)], NAVY); p.txt(11, 6, '+100', YEL, 1); p.heart(29, 6, RED); p.rect((0, 41, 47, 47), BLUE); p.rect((18, 39, 29, 42), RED); p.rect((5, 43, 42, 44), NAVY)


def vanishing_photo(p):
    p.rrect((4, 4, 34, 41), 1, WHT); p.rect((7, 7, 31, 31), SKY); p.circle(14, 14, 3, YEL); p.poly([(7, 31), (16, 19), (26, 31)], GRN); p.rect((7, 28, 31, 31), DGRN)
    for x, y in ((31, 5), (33, 10), (29, 9), (32, 15), (34, 20), (30, 21), (33, 27), (27, 5), (31, 33), (34, 37)): p.rect((x - 1, y, x + 2, y + 2), GROUND); p.rect((x + 6, y - 1, x + 8, y + 1), SKY if y % 2 else PURP)
    p.circle(35, 38, 8, INK); p.circle(35, 38, 6, ORG); p.txt(34, 35, '5', WHT); p.rect((34, 28, 36, 30), INK)


def face_filter(p):
    phone(p, 5, 1, 42, 46, SKY); p.chord((10, 32, 37, 58), 180, 360, RED); p.rect((7, 42, 40, 43), INK); p.rect((5, 42, 42, 46), INK); p.poly([(11, 20), (12, 6), (21, 13)], BRN); p.poly([(36, 20), (35, 6), (26, 13)], BRN); p.poly([(13, 15), (14, 9), (18, 13)], PINK); p.poly([(34, 15), (33, 9), (29, 13)], PINK); p.circle(23, 24, 11, SKIN); p.chord((12, 12, 35, 30), 180, 360, BRN)
    p.rect((17, 23, 19, 25), INK); p.rect((28, 23, 30, 25), INK); p.poly([(21, 27), (26, 27), (23, 30)], PINK); p.rect((21, 31, 26, 32), RED); [p.line([(a, b), (c, d)], INK, 1) for a, b, c, d in ((17, 28, 9, 27), (17, 30, 9, 32), (30, 28, 38, 27), (30, 30, 38, 32))]; p.circle(24, 43, 1, WHT)


GROUND = '#d9e1fa'                                                         # the theme's pale periwinkle
BACK = {k[len(P):]: GROUND for k in NAMES}

if __name__ == '__main__': run(NAMES, BACK, globals(), 'social', P)

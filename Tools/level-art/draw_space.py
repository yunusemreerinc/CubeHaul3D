"""Draws the Space theme's levels (LevelSources/space), one pixel per cube.

Twelve things out in space, each on a 48 x 36 board of night sky with a few stars: shooting star, comet, rocket, UFO,
satellite, alien, telescope, astronaut, rover, space shuttle, space station and galaxy, from the plainest to the
busiest. Drawn from simple shapes only (no outside artwork). The planets have a theme of their own (Planets).

Twelve more were added later (Asteroid, Black Hole, Solar Eclipse, Nebula, Pulsar, Supernova, Wormhole, Star Cluster,
Space Helmet, Radio Telescope, Exoplanet and Moon Base), placed among the first ones by difficulty, so that the theme is
24.

    python3 Tools/level-art/draw_space.py LevelSources/space

Needs Pillow.
"""
import math, os, sys
from PIL import Image, ImageDraw

W, H = 48, 36
SKY, STAR = '#141a3a', '#fff6c8'
WHT, GRY, DGR, RED, ORG, YEL, BLU, GRN, INK = ('#ffffff', '#b8c0d0', '#6b7489', '#e63946', '#ff8c2b', '#ffd23f',
                                               '#4cc9f0', '#7bd389', '#1d2333')
LUNAR, LUNAR_DK = '#9a9aa6', '#74747f'
ORDER = ['shooting-star', 'comet', 'rocket', 'ufo', 'satellite', 'alien', 'telescope', 'astronaut', 'rover',
         'shuttle', 'station', 'galaxy']
NAMES = {'shooting-star': 'Shooting Star', 'comet': 'Comet', 'rocket': 'Space Rocket', 'ufo': 'UFO', 'satellite': 'Satellite',
         'alien': 'Alien', 'telescope': 'Telescope', 'astronaut': 'Astronaut', 'rover': 'Rover',
         'shuttle': 'Space Shuttle', 'station': 'Space Station', 'galaxy': 'Galaxy'}
STARS = ((3, 3), (11, 30), (44, 3), (40, 31), (2, 18), (45, 19), (30, 1), (16, 2))


def rgb(h): return tuple(int(h[i:i + 2], 16) for i in (1, 3, 5)) + (255,)


class Pic:
    def __init__(self, stars=STARS):
        self.im = Image.new('RGBA', (W, H), rgb(SKY))
        self.d = ImageDraw.Draw(self.im)
        for (x, y) in stars: self.im.putpixel((x, y), rgb(STAR))
    def ell(self, box, c): self.d.ellipse(box, fill=rgb(c))
    def rect(self, box, c): self.d.rectangle(box, fill=rgb(c))
    def poly(self, pts, c): self.d.polygon(pts, fill=rgb(c))
    def line(self, pts, c, w=1): self.d.line(pts, fill=rgb(c), width=w)
    def ground(self, y=29):
        self.rect((0, y, W - 1, H - 1), LUNAR)
        for (x, yy) in ((6, y + 3), (20, y + 4), (37, y + 2)): self.ell((x - 2, yy - 1, x + 2, yy + 1), LUNAR_DK)


def star(cx, cy, r1, r2, n=5, rot=-90):
    return [(cx + (r1 if k % 2 == 0 else r2) * math.cos(math.radians(rot + 180 * k / n)),
             cy + (r1 if k % 2 == 0 else r2) * math.sin(math.radians(rot + 180 * k / n))) for k in range(2 * n)]


def shooting_star(p):
    for k, c in enumerate((ORG, YEL)):                                  # the trail
        p.line([(4, 32 - k * 2), (26, 20 - k * 2)], c, 3)
    p.poly(star(32, 14, 11, 4.5), YEL)


def comet(p):
    p.poly([(6, 4), (30, 17), (22, 25)], BLU)                          # the tail
    p.poly([(10, 9), (29, 19), (24, 23)], '#a8e6ff')
    p.ell((24, 15, 37, 28), WHT)                                       # the head
    p.ell((27, 18, 34, 25), '#d9f3ff')


def rocket(p):
    p.poly([(23.5, 2), (30, 11), (17, 11)], RED)                       # nose
    p.rect((17, 11, 30, 26), WHT)                                      # body
    p.ell((20, 13, 27, 20), BLU); p.ell((22, 15, 25, 18), '#a8e6ff')   # window
    p.poly([(17, 19), (10, 28), (17, 26)], RED); p.poly([(30, 19), (37, 28), (30, 26)], RED)  # fins
    p.rect((21, 26, 26, 27), DGR)                                      # nozzle
    p.poly([(20, 28), (27, 28), (23.5, 35)], ORG); p.poly([(22, 28), (25, 28), (23.5, 32)], YEL)  # flame


def ufo(p):
    p.poly([(14, 26), (33, 26), (40, 34), (7, 34)], '#fff3a0')         # the beam
    p.ell((17, 6, 30, 17), '#a8e6ff')                                  # dome
    p.ell((5, 13, 42, 24), GRY)                                        # saucer
    p.ell((9, 17, 38, 22), DGR)
    for x in (12, 18, 24, 30, 35): p.ell((x - 1, 18, x + 1, 20), YEL)  # lights
    p.ell((20, 9, 26, 15), GRN)                                         # a little pilot


def satellite(p):
    for x0 in (2, 31):                                                 # solar panels
        p.rect((x0, 11, x0 + 14, 22), BLU)
        for x in range(x0 + 3, x0 + 14, 4): p.line([(x, 11), (x, 22)], '#2a6fd1')
        p.line([(x0, 16), (x0 + 14, 16)], '#2a6fd1')
    p.rect((17, 15, 30, 17), DGR)                                      # arms
    p.rect((19, 9, 28, 24), YEL); p.rect((19, 9, 28, 11), ORG)         # body (gold foil)
    p.line([(23, 9), (23, 3)], GRY); p.ell((20, 1, 26, 5), WHT)       # dish


def alien(p):
    p.ell((12, 3, 35, 24), GRN)                                        # head
    p.rect((19, 22, 28, 33), GRN)                                      # neck and body
    p.line([(17, 4), (13, 0)], GRN); p.line([(30, 4), (34, 0)], GRN)   # antennae
    p.ell((11, 0, 14, 2), YEL); p.ell((33, 0, 36, 2), YEL)
    p.ell((14, 9, 22, 17), INK); p.ell((25, 9, 33, 17), INK)           # big eyes
    p.ell((16, 10, 18, 12), WHT); p.ell((27, 10, 29, 12), WHT)
    p.line([(20, 20), (27, 20)], '#3c8a4a')                            # mouth
    p.line([(19, 26), (13, 31)], GRN, 2); p.line([(28, 26), (34, 31)], GRN, 2)  # arms


def telescope(p):
    p.ground(30)
    p.line([(18, 18), (12, 30)], DGR, 2); p.line([(18, 18), (24, 30)], DGR, 2); p.line([(18, 18), (18, 30)], DGR)  # tripod
    p.line([(8, 24), (38, 8)], WHT, 6)                                 # the tube
    p.line([(34, 10), (41, 6)], BLU, 7)                                # the end
    p.line([(10, 23), (14, 21)], RED, 6)                               # eyepiece end
    p.rect((16, 15, 20, 19), DGR)                                      # mount
    p.ell((38, 1, 44, 7), YEL)                                         # what it looks at


def astronaut(p):
    p.rect((11, 12, 18, 26), GRY)                                      # backpack
    p.ell((14, 2, 33, 19), WHT)                                        # helmet
    p.ell((17, 5, 30, 15), '#ffb347'); p.ell((20, 7, 24, 10), '#ffe0b0')  # gold visor
    p.rect((16, 17, 31, 29), WHT)                                      # suit
    p.rect((20, 20, 27, 24), BLU); p.rect((21, 21, 22, 22), RED); p.rect((25, 21, 26, 22), YEL)  # chest panel
    p.line([(16, 19), (10, 27)], WHT, 3); p.line([(31, 19), (37, 12)], WHT, 3)  # arms, one waving
    p.rect((17, 29, 22, 34), WHT); p.rect((25, 29, 30, 34), WHT)       # legs
    p.rect((17, 33, 22, 34), DGR); p.rect((25, 33, 30, 34), DGR)       # boots


def rover(p):
    p.ground(28)
    p.rect((9, 16, 38, 23), WHT); p.rect((9, 16, 38, 17), GRY)         # body
    p.rect((6, 13, 20, 15), BLU)                                       # solar deck
    p.line([(30, 16), (30, 7)], DGR); p.rect((27, 4, 34, 8), GRY); p.rect((29, 5, 30, 6), INK)  # mast and camera
    p.line([(38, 19), (44, 14)], DGR, 2)                               # arm
    for x in (12, 23, 35):                                             # wheels
        p.line([(x, 23), (x, 25)], DGR)
        p.ell((x - 3, 24, x + 3, 30), INK); p.ell((x - 1, 26, x + 1, 28), GRY)


def shuttle(p):
    p.poly([(4, 19), (14, 10), (40, 12), (46, 17), (40, 22), (14, 24)], WHT)  # fuselage
    p.poly([(38, 13), (46, 17), (40, 21)], INK)                        # black nose
    p.poly([(16, 22), (34, 22), (12, 33)], WHT); p.poly([(16, 22), (24, 22), (12, 33)], GRY)  # wing
    p.poly([(6, 18), (6, 4), (14, 11)], WHT)                           # tail fin
    p.rect((34, 14, 37, 15), INK)                                      # cockpit windows
    p.line([(16, 17), (36, 17)], RED)                                  # stripe
    p.rect((1, 15, 4, 21), DGR)                                        # engines
    p.poly([(1, 16), (-4, 18), (1, 20)], ORG)


def station(p):
    for (x0, y0) in ((1, 4), (1, 22), (35, 4), (35, 22)):              # four solar wings
        p.rect((x0, y0, x0 + 11, y0 + 9), BLU)
        p.line([(x0 + 6, y0), (x0 + 6, y0 + 9)], '#2a6fd1'); p.line([(x0, y0 + 4), (x0 + 11, y0 + 4)], '#2a6fd1')
    p.rect((6, 13, 41, 21), DGR)                                       # the truss
    p.line([(6, 17), (41, 17)], GRY)
    for x in range(8, 40, 4): p.line([(x, 14), (x + 2, 20)], GRY)
    p.rect((18, 10, 29, 24), WHT); p.rect((18, 16, 29, 18), GRY)       # modules
    p.ell((21, 6, 26, 11), WHT); p.ell((21, 23, 26, 28), WHT)
    p.rect((22, 12, 25, 14), YEL)                                      # a lit window
    p.rect((23, 28, 24, 31), RED)                                      # a docked capsule


def galaxy(p):
    p.ell((8, 6, 39, 29), '#2a2f6a')                                   # the halo
    for arm in range(2):                                               # two spiral arms
        for k in range(60):
            t = k / 59 * 3.4
            r = 2 + t * 4.6
            a = t + arm * math.pi
            x, y = 23.5 + r * math.cos(a), 17.5 + r * math.sin(a) * 0.7
            c = WHT if k < 15 else ('#c9b6ff' if k < 35 else '#8c7cff')
            p.ell((x - 1, y - 1, x + 1, y + 1), c)
    p.ell((20, 15, 27, 20), YEL); p.ell((22, 16, 25, 19), WHT)         # bright centre
    for (x, y) in ((12, 10), (35, 25), (30, 8)): p.im.putpixel((x, y), rgb('#ff9ecf'))  # pink nebulae


DRAW = {n: globals()[n.replace('-', '_')] for n in ORDER}


# The things added later.
BLACK, PINK, PURPLE = '#000000', '#ff9ecf', '#9b5de5'


def asteroid(p):
    p.poly([(8, 16), (14, 7), (26, 5), (37, 9), (41, 19), (36, 29), (22, 31), (11, 27)], LUNAR)
    p.poly([(14, 7), (26, 5), (37, 9), (30, 12), (18, 12)], GRY)       # its sunlit top
    for (x, y, r) in ((18, 18, 3), (30, 21, 4), (24, 26, 2), (35, 14, 2)):
        p.ell((x - r, y - r, x + r, y + r), LUNAR_DK)                  # craters


def black_hole(p):
    p.ell((4, 11, 43, 25), ORG)                                        # the glowing disc
    p.ell((9, 13, 38, 23), YEL)
    p.ell((15, 8, 32, 28), BLACK)                                      # the hole
    p.rect((9, 17, 38, 19), ORG)                                       # the disc in front
    p.rect((15, 18, 32, 18), YEL)


def solar_eclipse(p):
    p.ell((9, 3, 38, 32), '#a8e6ff')                                   # the corona
    p.ell((12, 6, 35, 29), YEL)
    p.ell((13, 7, 34, 28), BLACK)                                      # the Moon in front of the Sun
    p.ell((28, 6, 34, 12), WHT)                                        # the diamond ring


def pulsar(p):
    p.poly([(23.5, 18), (8, 0), (17, 0)], BLU); p.poly([(23.5, 18), (39, 35), (30, 35)], BLU)  # its two beams
    p.d.ellipse((13, 11, 34, 25), outline=rgb(PURPLE), width=2)        # the field around it
    p.ell((19, 14, 28, 22), WHT)                                       # the spinning star
    p.ell((21, 16, 26, 20), PINK)


def helmet(p):
    p.rect((12, 29, 35, 35), GRY); p.rect((12, 29, 35, 30), DGR)       # the neck ring
    p.ell((8, 2, 39, 33), WHT)                                         # the helmet
    p.ell((12, 8, 35, 27), ORG)                                        # the gold visor
    p.ell((14, 10, 24, 18), YEL)                                       # its shine
    p.rect((37, 13, 40, 19), RED)                                      # a lamp


def wormhole(p):
    for k, c in enumerate((PURPLE, BLU, PINK, PURPLE, BLU)):           # the tunnel, ring after ring
        p.ell((4 + 4 * k, 2 + 3 * k, 43 - 4 * k, 33 - 3 * k), c)
        p.ell((5 + 4 * k, 3 + 3 * k, 42 - 4 * k, 32 - 3 * k), SKY)
    p.ell((22, 16, 25, 19), WHT)                                       # light at the far end


def supernova(p):
    for k in range(16):                                                # the blast
        a = math.radians(k * 22.5)
        r = 17 if k % 2 else 12
        p.line([(23.5, 17.5), (23.5 + r * math.cos(a), 17.5 + r * 0.9 * math.sin(a))], RED if k % 2 else ORG, 2)
    p.d.ellipse((11, 6, 36, 29), outline=rgb(ORG), width=1)            # the shell of gas
    p.poly(star(23.5, 17.5, 8, 3.5, 4, -90), YEL)
    p.ell((21, 15, 26, 20), WHT)


def nebula(p):
    for (box, c) in (((2, 6, 26, 26), PURPLE), ((18, 2, 44, 22), PINK), ((14, 16, 40, 34), BLU), ((10, 10, 30, 26), PINK),
                     ((24, 10, 36, 24), PURPLE)):
        p.ell(box, c)                                                  # clouds of glowing gas
    for (x, y) in ((12, 14), (30, 8), (22, 26), (34, 18), (18, 20)):
        p.rect((x, y, x, y), WHT)                                      # young stars inside
    p.ell((20, 15, 23, 18), WHT)


def exoplanet(p):
    p.ell((-10, -10, 12, 12), RED); p.ell((-6, -6, 8, 8), ORG)        # its red star
    p.d.arc((4, 4, 46, 34), 20, 160, fill=rgb(DGR))                    # its orbit
    p.ell((18, 10, 38, 30), GRN)                                       # the planet
    p.ell((21, 14, 28, 20), BLU); p.ell((29, 21, 35, 26), BLU)         # seas
    p.ell((22, 11, 33, 15), WHT)                                       # clouds
    p.line([(12, 22), (44, 17)], YEL, 2)                               # a thin ring


def star_cluster(p):
    p.ell((6, 3, 42, 33), '#2c3570')                                   # the glow of a thousand stars
    p.ell((14, 9, 34, 27), '#3d4a8f')
    for k in range(40):                                                # the stars, thicker in the middle
        a, r = k * 2.4, 3 + (k * 7) % 15
        x, y = 23.5 + r * math.cos(a), 18 + r * 0.8 * math.sin(a)
        p.rect((x, y, x, y), (WHT, YEL, BLU, STAR)[k % 4])
    p.ell((21, 15, 26, 20), WHT)


def radio_telescope(p):
    p.rect((0, 29, W - 1, H - 1), GRN)                                 # a field on Earth
    p.rect((18, 22, 29, 30), DGR); p.poly([(20, 22), (27, 22), (25, 14), (22, 14)], GRY)  # the mount
    p.d.chord((6, -2, 40, 30), 120, 300, fill=rgb(WHT))                # the dish, tilted to the sky
    p.line([(11, 23), (35, 3)], GRY, 2)
    p.line([(23, 13), (30, 6)], DGR); p.rect((29, 4, 31, 6), RED)      # the receiver
    for k in range(3): p.d.arc((32 + 3 * k, -8 + 3 * k, 46, 6), 120, 200, fill=rgb(YEL))  # signals coming in


def moon_base(p):
    p.ground(26)
    p.ell((36, 2, 45, 11), BLU); p.ell((38, 4, 42, 8), GRN)            # the Earth in the sky
    p.d.pieslice((3, 14, 21, 38), 180, 360, fill=rgb(WHT))             # domes
    p.d.pieslice((26, 18, 38, 34), 180, 360, fill=rgb(WHT))
    p.rect((20, 23, 27, 25), GRY)                                      # the tunnel between them
    for (x, y) in ((8, 20), (14, 20), (31, 22)): p.rect((x, y, x + 2, y + 1), BLU)  # windows
    p.rect((41, 13, 41, 26), WHT); p.rect((40, 12, 42, 12), RED)      # an antenna
    p.d.pieslice((6, 5, 14, 13), 0, 180, fill=rgb(GRY)); p.rect((10, 9, 10, 14), GRY)  # a dish on the roof


ORDER += ['black-hole', 'nebula', 'asteroid', 'supernova', 'pulsar', 'wormhole', 'star-cluster', 'exoplanet',
          'radio-telescope', 'helmet', 'moon-base', 'solar-eclipse']
NAMES.update({'black-hole': 'Black Hole', 'nebula': 'Nebula', 'asteroid': 'Asteroid', 'supernova': 'Supernova',
              'pulsar': 'Pulsar', 'wormhole': 'Wormhole', 'star-cluster': 'Star Cluster', 'exoplanet': 'Exoplanet',
              'radio-telescope': 'Radio Telescope', 'helmet': 'Space Helmet', 'moon-base': 'Moon Base',
              'solar-eclipse': 'Solar Eclipse'})
DRAW.update({n: globals()[n.replace('-', '_')] for n in ORDER[12:]})


if __name__ == '__main__':
    out = sys.argv[1]
    os.makedirs(out, exist_ok=True)
    for name in ORDER:
        p = Pic()
        DRAW[name](p)
        p.im.save(os.path.join(out, f'space-{name}.png'))
        print(f'space-{name}: {NAMES[name]}, {len(set(p.im.get_flattened_data()))} colours')

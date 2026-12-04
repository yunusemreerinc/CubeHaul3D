"""Draws the Planets theme's levels (LevelSources/planets), one pixel per cube.

The Sun, the eight planets, the Moon and Pluto, in their order out from the Sun (the Moon after the Earth): each a
disc on a 44 x 44 board of night sky with a few stars, drawn from simple shapes (no photographs or outside artwork):
the Sun's spots and glow, Mercury's and the Moon's craters, Venus's clouds, the Earth's seas, land, clouds and ice
caps, Mars's dark plains and polar cap, Jupiter's belts and Great Red Spot, Saturn's bands and rings, Uranus's pale
band and upright ring, Neptune's dark spot and white cloud, Pluto's bright heart.

Thirteen more were added later (Eris, Haumea, Makemake, Charon, Callisto, Phobos, Europa, Ceres, Io, Titan, Triton,
Ganymede and Enceladus), placed among the first ones by difficulty, so that the theme is 24.

    python3 Tools/level-art/draw_planets.py LevelSources/planets

Needs Pillow.
"""
import math, os, random, sys
from PIL import Image, ImageDraw

W = H = 44
SKY, STAR = '#0f1530', '#fff6d5'
ORDER = ['sun', 'mercury', 'venus', 'earth', 'moon', 'mars', 'jupiter', 'saturn', 'uranus', 'neptune', 'pluto',
         'ceres', 'eris', 'haumea', 'makemake', 'io', 'europa', 'ganymede', 'callisto', 'titan', 'enceladus', 'triton',
         'phobos', 'charon']
NAMES = {'sun': 'Sun', 'mercury': 'Mercury', 'venus': 'Venus', 'earth': 'Earth', 'moon': 'Moon', 'mars': 'Mars',
         'jupiter': 'Jupiter', 'saturn': 'Saturn', 'uranus': 'Uranus', 'neptune': 'Neptune', 'pluto': 'Pluto',
         'ceres': 'Ceres', 'eris': 'Eris', 'haumea': 'Haumea', 'makemake': 'Makemake', 'io': 'Io', 'europa': 'Europa',
         'ganymede': 'Ganymede', 'callisto': 'Callisto', 'titan': 'Titan', 'enceladus': 'Enceladus', 'triton': 'Triton',
         'phobos': 'Phobos', 'charon': 'Charon'}


def rgb(h): return tuple(int(h[i:i + 2], 16) for i in (1, 3, 5)) + (255,)


class Pic:
    def __init__(self, name):
        self.im = Image.new('RGBA', (W, H), rgb(SKY))
        rnd = random.Random(name)  # the same stars every time
        for _ in range(14):
            x, y = rnd.randrange(W), rnd.randrange(H)
            self.im.putpixel((x, y), rgb(STAR))
        self.layer = Image.new('RGBA', (W, H), (0, 0, 0, 0))
        self.d = ImageDraw.Draw(self.layer)

    def disc(self, box, colour):
        """The planet's disc; what is drawn on the layer afterwards is kept inside it (see clip)."""
        self.box, self.outline = box, None
        self.d.ellipse(box, fill=rgb(colour))

    def lump(self, pts, colour):
        """An irregular body (a polygon) in place of the disc; clip keeps the layer inside it."""
        self.outline = pts
        self.d.polygon(pts, fill=rgb(colour))

    def clip(self):
        """Pastes the layer, kept inside the disc (or the lump), onto the sky."""
        mask = Image.new('L', (W, H), 0)
        if self.outline: ImageDraw.Draw(mask).polygon(self.outline, fill=255)
        else: ImageDraw.Draw(mask).ellipse(self.box, fill=255)
        self.im.paste(self.layer, (0, 0), mask)
        self.layer = Image.new('RGBA', (W, H), (0, 0, 0, 0))
        self.d = ImageDraw.Draw(self.layer)

    def ell(self, box, c): self.d.ellipse(box, fill=rgb(c))
    def rect(self, box, c): self.d.rectangle(box, fill=rgb(c))
    def poly(self, pts, c): self.d.polygon(pts, fill=rgb(c))


def sun(p):
    d = ImageDraw.Draw(p.im)
    for k in range(16):  # rays
        a = math.radians(k * 22.5)
        d.line([(21.5 + 17 * math.cos(a), 21.5 + 17 * math.sin(a)), (21.5 + 21 * math.cos(a), 21.5 + 21 * math.sin(a))], fill=rgb('#ffb347'), width=2)
    d.ellipse((4, 4, 39, 39), fill=rgb('#ffb347'))  # glow
    p.disc((7, 7, 36, 36), '#ffd23f')
    p.ell((12, 10, 26, 18), '#ffe680')  # bright patch
    for (x, y, r) in ((25, 24, 2), (15, 27, 1), (28, 15, 1)):
        p.ell((x - r, y - r, x + r, y + r), '#f08c00')  # spots
    p.clip()


def cratered(p, base, dark, light, craters):
    p.disc((5, 5, 38, 38), base)
    p.ell((8, 7, 24, 18), light)
    for (x, y, r) in craters:
        p.ell((x - r, y - r, x + r, y + r), dark)
        p.ell((x - r + 1, y - r + 1, x + r - 1, y + r - 1), base) if r >= 3 else None
    p.clip()


def mercury(p): cratered(p, '#9e9a96', '#6b6763', '#c4c0bb', [(14, 25, 4), (27, 14, 3), (29, 29, 5), (19, 33, 2), (33, 21, 2), (11, 15, 2)])
def moon(p): cratered(p, '#d6d6d6', '#9a9a9a', '#f2f2f2', [(16, 16, 5), (28, 26, 6), (13, 30, 3), (30, 12, 2), (22, 34, 2), (33, 33, 2)])


def venus(p):
    p.disc((5, 5, 38, 38), '#e8c87a')
    for (y, c) in ((9, '#f3dca0'), (16, '#d9a85b'), (22, '#f3dca0'), (28, '#d9a85b'), (33, '#f3dca0')):
        p.poly([(0, y), (44, y - 4), (44, y + 1), (0, y + 4)], c)
    p.clip()


def earth(p):
    p.disc((5, 5, 38, 38), '#2f7de1')
    p.poly([(10, 12), (18, 9), (21, 15), (17, 22), (19, 28), (14, 31), (11, 24), (8, 18)], '#4caf50')  # the Americas
    p.poly([(24, 10), (31, 11), (34, 17), (30, 21), (32, 27), (27, 31), (25, 24), (23, 17)], '#4caf50')  # Africa and Europe
    p.ell((26, 13, 30, 16), '#c9a66b')  # desert
    p.rect((5, 5, 38, 7), '#ffffff'); p.rect((5, 36, 38, 38), '#ffffff')  # ice caps
    for (x, y, w) in ((12, 34, 8), (27, 7, 7), (20, 19, 6)):
        p.ell((x, y - 1, x + w, y + 1), '#ffffff')  # clouds
    p.clip()


def mars(p):
    p.disc((5, 5, 38, 38), '#d8572a')
    p.ell((9, 17, 22, 25), '#9c3a1b'); p.ell((24, 25, 34, 31), '#9c3a1b'); p.ell((22, 11, 30, 16), '#e98a5c')
    p.rect((14, 5, 29, 7), '#ffffff')  # polar cap
    p.clip()


def jupiter(p):
    p.disc((3, 3, 40, 40), '#e9d6b3')
    for (y0, y1, c) in ((7, 10, '#c9935f'), (14, 17, '#b5703f'), (22, 24, '#d8b48a'), (27, 30, '#b5703f'), (34, 36, '#c9935f')):
        p.rect((0, y0, 43, y1), c)
    p.ell((24, 25, 32, 30), '#c0392b')  # the Great Red Spot
    p.clip()


def saturn(p):
    d = ImageDraw.Draw(p.im)
    d.ellipse((1, 15, 42, 28), fill=rgb('#c9b27c'))  # the rings behind
    d.ellipse((6, 18, 37, 25), fill=rgb(SKY))
    p.disc((10, 8, 33, 33), '#e8d08f')
    for (y0, y1, c) in ((12, 14, '#d4b56a'), (19, 21, '#f2e2b0'), (26, 28, '#d4b56a')):
        p.rect((0, y0, 43, y1), c)
    p.clip()
    # The rings in front: their lower half over the planet.
    ring = Image.new('L', (W, H), 0)
    rd = ImageDraw.Draw(ring)
    rd.ellipse((1, 15, 42, 28), fill=255)
    rd.ellipse((6, 18, 37, 25), fill=0)
    rd.rectangle((0, 0, 43, 21), fill=0)
    p.im.paste(Image.new('RGBA', (W, H), rgb('#c9b27c')), (0, 0), ring)
    gap = Image.new('L', (W, H), 0)
    gd = ImageDraw.Draw(gap)
    gd.ellipse((3, 16, 40, 27), outline=255)
    gd.rectangle((0, 0, 43, 21), fill=0)
    p.im.paste(Image.new('RGBA', (W, H), rgb('#8f7a4e')), (0, 0), gap)


def uranus(p):
    d = ImageDraw.Draw(p.im)
    d.ellipse((17, 1, 26, 42), outline=rgb('#bfe9ef'))  # upright ring, behind
    p.disc((6, 6, 37, 37), '#7fd6e0')
    p.rect((0, 19, 43, 23), '#a8e6ec')
    p.clip()
    ring = Image.new('L', (W, H), 0)
    ImageDraw.Draw(ring).ellipse((17, 1, 26, 42), outline=255)
    ImageDraw.Draw(ring).rectangle((0, 0, 21, 43), fill=0)  # only its right half crosses the front
    p.im.paste(Image.new('RGBA', (W, H), rgb('#bfe9ef')), (0, 0), ring)


def neptune(p):
    p.disc((6, 6, 37, 37), '#3f63d6')
    p.rect((0, 13, 43, 15), '#2c47a8'); p.rect((0, 28, 43, 30), '#2c47a8')
    p.ell((13, 18, 21, 23), '#1d2f78')  # the Great Dark Spot
    p.ell((24, 24, 32, 26), '#e8f0ff')  # a white cloud
    p.clip()


def pluto(p):
    p.disc((8, 8, 35, 35), '#c9a27e')
    p.ell((10, 11, 19, 22), '#8a6a4d')
    p.ell((19, 19, 25, 25), '#f1e3cf'); p.ell((23, 19, 29, 25), '#f1e3cf')  # the heart
    p.poly([(19, 22), (29, 22), (24, 30)], '#f1e3cf')
    p.clip()


# The dwarf planets and the larger moons, added later.

def dots(p, spots, c):
    for (x, y, r) in spots: p.ell((x - r, y - r, x + r, y + r), c)


def ceres(p):
    cratered(p, '#8d8478', '#5e574e', '#b0a89c', [(15, 27, 4), (28, 15, 3), (29, 30, 4), (12, 16, 2), (34, 22, 2)])


def ceres_spots(p):  # the bright salt spots in Occator crater, drawn after the craters
    d = ImageDraw.Draw(p.im)
    d.rectangle((20, 20, 21, 21), fill=rgb('#ffffff')); d.point((24, 22), fill=rgb('#ffffff'))


def eris(p):
    p.disc((9, 9, 34, 34), '#dcd8cf')
    p.ell((17, 6, 44, 40), '#9d998f')  # the night side
    p.ell((12, 12, 20, 18), '#ffffff')  # a bright frost patch
    p.clip()


def haumea(p):
    p.disc((3, 13, 40, 30), '#d8d2c6')  # the egg-shaped dwarf planet
    p.ell((3, 21, 40, 34), '#9f988b')  # shade on its lower side
    p.ell((24, 16, 31, 21), '#9c3b3b')  # the dark red spot
    p.clip()


def makemake(p):
    p.disc((7, 7, 36, 36), '#c0805a')
    p.ell((10, 10, 24, 20), '#e3aa82'); p.ell((22, 25, 33, 32), '#e3aa82')
    p.ell((24, 12, 31, 18), '#8a4f32'); p.ell((11, 25, 18, 30), '#8a4f32')
    p.clip()


def io(p):
    p.disc((6, 6, 37, 37), '#e8d34a')
    p.ell((9, 9, 22, 17), '#f4ec9c')  # pale sulphur frost
    dots(p, [(14, 25, 3), (27, 14, 2), (30, 28, 3), (21, 33, 2)], '#d9822b')  # lava flows
    dots(p, [(14, 25, 1), (30, 28, 1), (27, 14, 1)], '#3a2a1a')  # the volcanoes
    p.clip()


def europa(p):
    p.disc((6, 6, 37, 37), '#e3d2bb')
    p.ell((20, 18, 36, 34), '#c7b59b')  # a darker plain
    for pts in (((6, 14), (38, 26)), ((12, 6), (24, 38)), ((6, 28), (34, 8)), ((18, 6), (38, 20))):
        p.d.line(pts, fill=rgb('#a5653a'), width=1)  # the cracks in the ice
    p.clip()


def ganymede(p):
    p.disc((5, 5, 38, 38), '#968a7c')
    p.ell((8, 9, 22, 22), '#6e6257'); p.ell((24, 24, 36, 34), '#6e6257')  # old dark regions
    for y in (24, 28, 32): p.d.line(((8, y), (22, y - 4)), fill=rgb('#c3b8a8'), width=1)  # bright grooves
    for y in (10, 14, 18): p.d.line(((24, y), (37, y + 3)), fill=rgb('#c3b8a8'), width=1)
    p.ell((26, 13, 29, 16), '#ffffff')  # a fresh crater
    p.clip()


def callisto(p):
    p.disc((5, 5, 38, 38), '#4f463e')
    p.ell((13, 13, 25, 25), '#7a6f63')  # the great ringed basin
    p.ell((16, 16, 22, 22), '#c9c0b2')
    dots(p, [(10, 30, 1), (29, 9, 1), (33, 26, 1), (26, 33, 1), (9, 18, 1), (31, 17, 0), (20, 31, 0), (15, 9, 0),
             (35, 20, 0), (24, 28, 0)], '#c9c0b2')
    p.clip()


def titan(p):
    d = ImageDraw.Draw(p.im)
    d.ellipse((4, 4, 39, 39), fill=rgb('#7d8fb3'))  # the hazy blue edge of its air
    p.disc((6, 6, 37, 37), '#e0a040')
    p.rect((0, 6, 43, 11), '#f0c878')  # the bright upper haze
    p.rect((0, 20, 43, 24), '#b97a2c'); p.ell((14, 26, 24, 30), '#b97a2c')  # dark dune belts
    p.clip()


def enceladus(p):
    d = ImageDraw.Draw(p.im)
    d.polygon([(18, 30), (25, 30), (31, 43), (12, 43)], fill=rgb('#7fc3e6'))  # the icy plume from its south pole
    p.disc((8, 5, 35, 32), '#d2e6f0')
    p.ell((8, 5, 22, 19), '#ffffff')
    for y in (24, 27, 30): p.d.line(((12, y), (31, y - 3)), fill=rgb('#5fa3c7'), width=1)  # the tiger stripes
    dots(p, [(26, 11, 2), (15, 21, 1)], '#b4cdd9')
    p.clip()


def triton(p):
    p.disc((6, 6, 37, 37), '#c99a88')
    p.ell((2, 22, 41, 48), '#ffffff')  # the bright southern cap
    p.ell((6, 8, 37, 20), '#9fb7b0')  # the wrinkled northern ground
    for x in (14, 20, 26): p.d.line(((x, 25), (x + 2, 30)), fill=rgb('#7d5f55'), width=1)  # dark streaks
    p.clip()


def phobos(p):
    p.lump([(5, 18), (9, 11), (17, 8), (29, 9), (37, 14), (39, 22), (35, 30), (25, 34), (14, 33), (7, 27)], '#8a7a6a')
    p.ell((8, 15, 18, 25), '#5c5046')  # Stickney crater
    p.ell((10, 17, 16, 23), '#8a7a6a')
    p.ell((18, 10, 33, 16), '#a89887')  # the sunlit top
    for y in (22, 26, 30): p.d.line(((20, y), (36, y - 3)), fill=rgb('#5c5046'), width=1)  # grooves
    p.clip()


def charon(p):
    p.disc((7, 7, 36, 36), '#a8a39d')
    p.ell((7, 1, 36, 15), '#8b4a3a')  # the red north polar patch
    p.rect((0, 22, 43, 24), '#78736d')  # the canyon belt
    dots(p, [(15, 29, 2), (28, 30, 1), (30, 18, 1)], '#78736d')
    p.clip()


DRAW = {'sun': sun, 'mercury': mercury, 'venus': venus, 'earth': earth, 'moon': moon, 'mars': mars, 'jupiter': jupiter,
        'saturn': saturn, 'uranus': uranus, 'neptune': neptune, 'pluto': pluto, 'ceres': ceres, 'eris': eris,
        'haumea': haumea, 'makemake': makemake, 'io': io, 'europa': europa, 'ganymede': ganymede, 'callisto': callisto,
        'titan': titan, 'enceladus': enceladus, 'triton': triton, 'phobos': phobos, 'charon': charon}
AFTER = {'ceres': ceres_spots}  # details drawn on top once the body is pasted

if __name__ == '__main__':
    out = sys.argv[1]
    os.makedirs(out, exist_ok=True)
    for body in ORDER:
        p = Pic(body)
        DRAW[body](p)
        if body in AFTER: AFTER[body](p)
        p.im.save(os.path.join(out, f'planet-{body}.png'))
        n = len({c for c in p.im.get_flattened_data()})
        print(f'planet-{body}: {NAMES[body]}, {n} colours')

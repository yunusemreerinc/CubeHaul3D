"""Draws the Continents theme's levels (LevelSources/continents), one pixel per cube.

The seven continents, each on a 48 x 36 board of the blue sea with a few lines of latitude and longitude, and then the
world map with all of them: Australia, Antarctica, Africa, South America, Europe, North America, Asia and the world
map, from the plainest to the busiest. Each continent is filled with its land: deserts, forests, mountains and ice
where they roughly are. The outlines are drawn here from rough coordinates (longitude, latitude in degrees), one
point every few hundred kilometres, and projected onto the board (no outside artwork).

Sixteen more were added later (Pacific Ocean, Indian Ocean, Mediterranean Sea, Caribbean Sea, Atlantic Ocean,
Madagascar, Greenland, Iceland, Pacific Islands, Southern Ocean, Arctic Ocean, Scandinavia, Iberian Peninsula, Borneo,
Arabian Peninsula and Globe), placed among the first ones by difficulty, so that the theme is 24.

Colours too close together merge into one when a picture is made into a level, so the script stops if any two colours
of a picture are nearer than MIN_DISTANCE (RGB).

    python3 Tools/level-art/draw_continents.py LevelSources/continents

The pictures are drawn 48 x 36; those whose top row and bottom row are each one colour were then made 48 x 48
by Tools/level-art/pad_to_48x48.py (six rows more above and below): run it again after drawing them.

Needs Pillow.
"""
import itertools, math, os, sys
from PIL import Image, ImageDraw

W, H = 48, 36
MIN_DISTANCE = 40
SEA, GRID = '#2f7fd1', '#5aa0e6'
GREEN, FOREST, SAND, DESERT, ROCK, ICE, SNOWCAP, RIVER = ('#5cb85c', '#2e7d32', '#f0d58c', '#e07b39', '#8d6e4f',
                                                         '#f4f8ff', '#c9d6e6', '#1f4fa0')
ORDER = ['australia', 'antarctica', 'africa', 'south-america', 'europe', 'north-america', 'asia', 'world-map']
NAMES = {'australia': 'Australia', 'antarctica': 'Antarctica', 'africa': 'Africa', 'south-america': 'South America',
         'europe': 'Europe', 'north-america': 'North America', 'asia': 'Asia', 'world-map': 'World Map'}

# Outlines, (longitude, latitude), going round each coast.
AFRICA = [(-6, 36), (10, 37), (11, 33), (20, 31), (25, 32), (32, 31), (34, 28), (38, 22), (43, 12), (51, 12), (44, 2),
          (40, -5), (40, -11), (35, -20), (33, -26), (27, -34), (20, -35), (18, -29), (12, -17), (13, -6), (9, -1),
          (9, 4), (5, 6), (-4, 5), (-8, 4), (-13, 8), (-17, 14), (-17, 21), (-13, 27), (-10, 30)]
MADAGASCAR = [(44, -25), (47, -25), (50, -15), (49, -12), (44, -16)]
SOUTH_AMERICA = [(-77, 8), (-72, 12), (-62, 11), (-52, 5), (-50, 0), (-44, -2), (-35, -5), (-35, -9), (-39, -13),
                 (-41, -22), (-48, -26), (-53, -34), (-58, -38), (-62, -39), (-65, -45), (-68, -50), (-69, -55),
                 (-72, -53), (-74, -47), (-73, -37), (-71, -30), (-70, -18), (-76, -14), (-81, -5), (-80, 0), (-78, 2)]
AUSTRALIA = [(114, -22), (114, -34), (118, -35), (124, -33), (131, -31), (135, -35), (138, -35), (140, -38), (146, -39),
             (150, -37), (153, -30), (153, -25), (146, -19), (145, -15), (142, -11), (141, -17), (136, -15), (137, -12),
             (131, -11), (126, -14), (122, -18)]
TASMANIA = [(145, -41), (148, -41), (148, -43), (146, -44)]
EUROPE = [(-9, 37), (-9, 43), (-2, 43.5), (-1.5, 46), (-4.5, 48), (-1, 49.5), (2, 51), (4.5, 52.5), (8, 54), (8.5, 57),
          (10.5, 57.5), (10, 54.5), (14, 54), (19, 54.5), (21, 57), (24, 58.5), (24, 60), (22, 60.5), (21.5, 63),
          (25, 65), (25, 66), (29, 69.5), (33, 69.5), (41, 67), (44, 68), (60, 69), (60, 45), (51, 47), (49, 46.5),
          (47, 43), (41, 41.5), (36, 45), (33, 44.5), (30, 45), (29, 41), (26, 40.5), (23, 40), (24, 38), (22, 36.5),
          (20, 40), (19, 42), (15, 45), (13.5, 45.7), (7, 44), (5, 43.3), (3, 43), (3, 42), (0, 40), (-0.5, 38.5),
          (-2, 36.7), (-5.5, 36)]
ITALY = [(7.5, 44), (10, 44), (12.5, 44), (14, 42), (16, 41.5), (18.5, 40), (16, 38), (15.6, 38.1), (15.8, 40),
         (12.5, 41.8), (10.5, 43), (8, 44.5)]
SICILY = [(12.5, 38), (15.6, 38.2), (15, 36.7)]
SCANDINAVIA = [(5, 58), (5, 62), (10, 64), (14, 68), (20, 70), (28, 71), (31, 70), (29, 69), (24, 66), (21, 64),
               (18, 62), (18, 59), (16, 56), (13, 55.5), (11, 58), (8, 58)]
BRITAIN = [(-5, 50), (1.5, 51), (1.5, 53), (-0.5, 54.5), (-2, 56), (-2, 57.7), (-3, 58.6), (-5, 58.6), (-6, 57),
           (-5, 55), (-3, 54.5), (-4.5, 53.5), (-5, 52), (-4, 51.5), (-5.5, 50)]
IRELAND = [(-10, 52), (-6, 52), (-6, 54), (-8, 55.2), (-10, 54)]
ICELAND = [(-24, 64), (-22, 66), (-16, 66.5), (-13, 65), (-18, 63.5)]
NORTH_AMERICA = [(-168, 66), (-163, 69), (-156, 71), (-141, 70), (-128, 70), (-115, 68.5), (-100, 68), (-94, 69),
                 (-87, 68), (-82, 66), (-92, 62), (-94, 59), (-92, 57), (-85, 55), (-80, 52), (-79, 55), (-77, 60),
                 (-78, 62.5), (-72, 61), (-65, 60), (-62, 57), (-56, 52), (-60, 50), (-65, 49), (-64, 46), (-60, 46),
                 (-66, 44), (-70, 42), (-74, 40), (-76, 37), (-75.5, 35), (-81, 31), (-80, 27), (-80.5, 25), (-82, 27),
                 (-83, 30), (-88, 30), (-90, 29), (-94, 29.5), (-97, 26), (-97, 21), (-94, 18.5), (-91, 19),
                 (-90, 21.5), (-87, 21.5), (-88, 16), (-84, 15.5), (-83, 11), (-77.5, 8.5), (-80, 7.5), (-85, 10),
                 (-87, 13), (-92, 14.5), (-96, 15.7), (-105, 20), (-106, 23), (-112, 29), (-114.5, 31), (-110, 23),
                 (-112, 24.5), (-115, 28), (-117, 32.5), (-120.5, 34.5), (-124, 40), (-124, 46), (-124.5, 48.5),
                 (-127, 50), (-131, 54), (-135, 57.5), (-140, 60), (-146, 60.5), (-152, 59), (-156, 57), (-162, 55),
                 (-158, 58.5), (-162, 60), (-165, 62.5)]
GREENLAND = [(-73, 78), (-60, 82), (-30, 83), (-20, 81), (-18, 76), (-22, 70), (-32, 68), (-40, 65), (-44, 60),
             (-50, 63), (-54, 67), (-55, 70), (-58, 75), (-68, 76.5)]
BAFFIN = [(-90, 72), (-80, 73.5), (-70, 70.5), (-62, 66.5), (-65, 62.5), (-74, 64.5), (-80, 64), (-86, 68)]
ASIA = [(41, 41.5), (36, 41.8), (29, 41), (26, 40), (27, 37), (30, 36.3), (36, 36.5), (35, 33), (34, 31.3),
        (35, 29.5), (39, 22), (43, 13), (45, 13), (52, 16), (56, 18), (59.5, 22.5), (56.5, 24), (56, 26.5), (51.5, 24),
        (50, 26), (48, 29.5), (50, 30), (56, 27), (61.5, 25), (67, 24.5), (68, 23), (70, 21), (73, 16), (76, 9),
        (77.5, 8), (80, 10), (80, 15.5), (82, 17), (86.5, 20), (89, 22), (91.5, 22.5), (94, 16), (97.5, 16.5),
        (98.5, 13), (99, 10), (100, 6), (103, 1.5), (104, 1.5), (103.5, 4), (102, 6), (100.5, 13), (102, 12.5),
        (105, 8.6), (109, 11.5), (108.5, 15), (106, 18.5), (108, 21.5), (111, 21.5), (114, 22.5), (117, 23),
        (120, 26.5), (121.5, 31), (120, 34), (119, 35), (122.5, 37), (121, 38), (118, 38.5), (118, 39.5), (121, 40.5),
        (122, 39), (125, 40), (126.5, 37.5), (126.5, 34.5), (129, 35), (129.5, 37), (128, 40), (130, 42.5),
        (133, 42.8), (135.5, 43.5), (140, 48), (141, 52), (137, 54), (135.5, 54.5), (141, 59), (149, 59.5),
        (155, 59.5), (160, 61.5), (156.5, 57.5), (156, 51), (160, 53), (163, 56), (162, 58), (166, 60), (172, 61),
        (178, 62.5), (180, 65), (180, 69), (170, 70), (160, 69.5), (150, 71.5), (140, 72.5), (130, 71), (120, 73),
        (113, 73.5), (105, 77.5), (100, 76), (88, 75.5), (80, 73), (73, 68), (69, 73), (66, 69), (60, 69), (60, 45),
        (51, 47), (49, 46.5), (47, 43)]
JAPAN = [(130, 31), (131, 34), (135, 34), (140, 35), (141, 38), (141.5, 41.5), (145, 43.5), (141.5, 45.5), (140, 42),
         (139.5, 40), (137, 37), (133, 35.5), (130, 33.5)]
SRI_LANKA = [(79.8, 6), (81.8, 6.5), (81, 9.8), (79.8, 9.5)]
SUMATRA = [(95, 5.5), (98, 4), (104, -2), (106, -6), (102, -4), (97, 1)]
BORNEO = [(109, 1.5), (117, 7), (119, 5), (116, -4), (111, -3), (109, -1)]
JAVA = [(105.5, -6), (114.5, -7.5), (114, -8.7), (106, -7)]
PHILIPPINES = [(120, 18.5), (122.5, 18), (124, 13), (126, 7), (122, 7), (120, 14)]
NEW_GUINEA = [(131, -1), (141, -2.5), (150, -6), (150, -10.5), (143, -9), (138, -8), (134, -4)]
NEW_ZEALAND = [(172.5, -34.5), (178.5, -37.5), (175, -41.5), (171, -44.5), (167, -46.5), (170, -42), (174, -39)]
# Antarctica's coast as (longitude, latitude), seen from above the South Pole.
ANTARCTICA = [(0, -70), (30, -69), (60, -67), (90, -66), (120, -66), (150, -69), (165, -72), (180, -78), (-165, -78),
              (-150, -76), (-120, -73), (-90, -72), (-75, -70), (-63, -64), (-58, -63), (-62, -68), (-60, -75),
              (-45, -78), (-30, -75), (-15, -71)]


def rgb(h): return tuple(int(h[i:i + 2], 16) for i in (1, 3, 5)) + (255,)


class Map:
    """The sea, a few grid lines and a projection of (longitude, latitude) onto the board for one box of the world."""
    def __init__(self, lon0, lon1, lat0, lat1, margin=1.5, stretch=None):
        self.im = Image.new('RGBA', (W, H), rgb(SEA))
        self.d = ImageDraw.Draw(self.im)
        k = stretch if stretch is not None else math.cos(math.radians((lat0 + lat1) / 2))
        w, h = (lon1 - lon0) * k, lat1 - lat0
        s = min((W - 2 * margin) / w, (H - 2 * margin) / h)
        self.k, self.s = k, s
        self.ox = (W - w * s) / 2 - lon0 * k * s
        self.oy = (H - h * s) / 2 + lat1 * s
    def xy(self, lon, lat): return (self.ox + lon * self.k * self.s, self.oy - lat * self.s)
    def land(self, pts, c): self.d.polygon([self.xy(*p) for p in pts], fill=rgb(c))
    def path(self, pts, c, w=1): self.d.line([self.xy(*p) for p in pts], fill=rgb(c), width=w)
    def grid(self, lons=(), lats=()):
        for lon in lons: self.d.line([self.xy(lon, 89), self.xy(lon, -89)], fill=rgb(GRID))
        for lat in lats: self.d.line([self.xy(-180, lat), self.xy(180, lat)], fill=rgb(GRID))


def australia():
    m = Map(110, 156, -46, -8)
    m.grid(lats=(-23.4,))                                                # the Tropic of Capricorn
    m.land(AUSTRALIA, GREEN); m.land(TASMANIA, GREEN)
    m.land([(119, -22), (128, -19), (138, -21), (142, -26), (137, -30), (127, -29), (120, -27)], DESERT)  # the outback
    m.land([(130, -24), (134, -24), (133, -26)], ROCK)                   # the big red rock in the middle
    return m


def antarctica():
    m = Map(-1, 1, -1, 1, margin=1, stretch=1)
    m.xy = lambda lon, lat: (W / 2 + (90 + lat) * 0.62 * math.sin(math.radians(lon)), H / 2 + 0.5 + (90 + lat) * 0.62 * math.cos(math.radians(lon)) * -1)
    for r in (8, 16):                                                    # circles of latitude round the pole
        m.d.ellipse((W / 2 - r * 1.1, H / 2 - r + 0.5, W / 2 + r * 1.1, H / 2 + r + 0.5), outline=rgb(GRID))
    m.land(ANTARCTICA, ICE)
    m.path([(-60, -75), (-120, -85), (165, -80)], SNOWCAP, 2)            # the mountains across it
    m.d.point((W / 2, H / 2 + 0.5), fill=rgb('#e63946'))                 # the South Pole
    return m


def africa():
    m = Map(-20, 53, -37, 39)
    m.grid(lats=(0,))                                                    # the equator
    m.land(AFRICA, GREEN); m.land(MADAGASCAR, GREEN)
    m.land([(-15, 18), (-12, 28), (-6, 32), (10, 31), (20, 30), (31, 30), (34, 24), (36, 18), (20, 16), (5, 15), (-15, 15)], SAND)  # the Sahara
    m.land([(14, -20), (24, -18), (26, -26), (20, -30), (15, -27)], SAND)  # the Kalahari
    m.land([(10, 3), (28, 4), (30, -4), (24, -8), (13, -5)], FOREST)     # the rainforest
    m.path([(31, 31), (32, 22), (33, 12), (32, 3)], RIVER)               # the Nile
    return m


def south_america():
    m = Map(-84, -32, -57, 13)
    m.grid(lats=(0, -23.4))
    m.land(SOUTH_AMERICA, GREEN)
    m.land([(-76, -1), (-70, 4), (-60, 5), (-51, 0), (-50, -5), (-60, -11), (-72, -10)], FOREST)  # the Amazon rainforest
    m.path([(-74, -4), (-65, -3), (-55, -2), (-50, -0.5)], RIVER)        # the Amazon
    m.path([(-75, 8), (-77, 0), (-76, -12), (-70, -18), (-69, -30), (-71, -40), (-73, -50)], ROCK, 2)  # the Andes
    m.path([(-69, -28), (-70, -38)], SNOWCAP)
    return m


def europe():
    m = Map(-25, 61, 34, 72)
    m.grid(lons=(0,))                                                    # the prime meridian
    for pts in (EUROPE, ITALY, SICILY, SCANDINAVIA, BRITAIN, IRELAND, ICELAND): m.land(pts, GREEN)
    m.land([(6, 45.5), (10, 47.5), (14, 47), (11, 46), (7, 44.5)], SNOWCAP)  # the Alps
    m.land([(8, 60), (12, 65), (17, 68.5), (14, 63), (10, 60)], ROCK)    # the Scandinavian mountains
    m.land([(30, 58), (50, 62), (58, 58), (45, 54), (32, 55)], FOREST)   # the Russian forest
    return m


def north_america():
    m = Map(-170, -12, 6, 84, stretch=0.55)
    m.grid(lats=(23.4, 66.6))
    for pts in (NORTH_AMERICA, BAFFIN): m.land(pts, GREEN)
    m.land(GREENLAND, ICE)
    m.land([(-160, 63), (-140, 66), (-110, 64), (-97, 60), (-96, 53), (-112, 54), (-130, 58), (-150, 61)], FOREST)  # the northern forest
    m.land([(-117, 32), (-104, 30), (-105, 36), (-114, 38)], SAND)       # the deserts
    m.path([(-140, 62), (-132, 58), (-123, 52), (-114, 45), (-108, 38), (-106, 30), (-102, 22)], ROCK, 2)  # the Rockies
    m.path([(-90, 47), (-91, 38), (-90, 30)], RIVER)                     # the Mississippi
    return m


def asia():
    m = Map(26, 181, -10, 78)
    m.grid(lats=(23.4,))
    for pts in (ASIA, JAPAN, SRI_LANKA, SUMATRA, BORNEO, JAVA, PHILIPPINES): m.land(pts, GREEN)
    m.land([(62, 60), (90, 62), (120, 64), (150, 64), (140, 56), (110, 54), (80, 55), (65, 56)], FOREST)  # Siberia's forest
    m.land([(36, 30), (48, 28), (56, 18), (45, 15), (40, 21)], SAND)     # the Arabian desert
    m.land([(90, 42), (110, 44), (115, 40), (100, 38), (92, 39)], SAND)  # the Gobi
    m.land([(72, 36), (82, 31), (92, 28), (98, 28), (90, 31), (80, 35)], ROCK)  # the Himalayas
    m.land([(80, 33), (86, 29.5), (88, 30), (82, 33.5)], SNOWCAP)
    m.path([(97, 34), (104, 30), (112, 31), (121, 31.5)], RIVER)         # the Yangtze
    return m


def world_map():
    m = Map(-170, 180, -84, 84, margin=0, stretch=0.52)
    m.grid(lats=(0,))                                                    # the equator
    m.land(NORTH_AMERICA, '#4cb963'); m.land(BAFFIN, '#4cb963'); m.land(GREENLAND, '#4cb963')
    m.land(SOUTH_AMERICA, '#b7e36b')
    for pts in (EUROPE, ITALY, SCANDINAVIA, BRITAIN, IRELAND, ICELAND): m.land(pts, '#8a5cc7')
    m.land(AFRICA, '#f2b134'); m.land(MADAGASCAR, '#f2b134')
    for pts in (ASIA, JAPAN, SRI_LANKA, SUMATRA, BORNEO, JAVA, PHILIPPINES): m.land(pts, '#e8604c')
    for pts in (AUSTRALIA, TASMANIA, NEW_GUINEA, NEW_ZEALAND): m.land(pts, '#ff8fc7')
    m.d.rectangle((0, m.xy(0, -70)[1], W - 1, H - 1), fill=rgb(ICE))    # Antarctica along the bottom
    return m


DRAW = {n: globals()[n.replace('-', '_')] for n in ORDER}


# The oceans, seas, islands and peninsulas added later, and a globe.
SHALLOW, RED, WOOD, WALL = '#3fc9c9', '#e63946', '#8d5524', '#f3e3c3'
MADAGASCAR_COAST = [(49.3, -12), (50.4, -15.5), (49.8, -17), (48.8, -20), (47.6, -24), (47.1, -25), (45.2, -25.6), (44, -24.8),
                    (43.6, -23.3), (43.3, -21.5), (44.4, -19.8), (44.2, -17.8), (44.4, -16.2), (46.3, -15.7), (47.9, -14), (49, -12.2)]
ICELAND_COAST = [(-22.6, 63.9), (-21, 63.8), (-18.5, 63.4), (-16, 64), (-14.5, 64.4), (-13.6, 65.1), (-14.6, 66.2), (-16, 66.5),
                 (-17.6, 66.1), (-19.5, 65.8), (-21, 65.9), (-22.4, 66.4), (-23.8, 66), (-24, 65.5), (-22, 65.3), (-24, 64.9),
                 (-22.5, 64.6), (-21.8, 64.2)]
BORNEO_COAST = [(109, 1.8), (110, 1.7), (111, 2.6), (113, 3.2), (114, 4.6), (115.5, 5.2), (116.8, 6.9), (117.5, 6.5), (118.5, 5.6),
                (119.2, 5.2), (118, 4.3), (117.7, 3.1), (118, 1), (117.5, 0), (116.6, -1.5), (116.3, -3.5), (114.6, -4), (113, -3.2),
                (111.8, -3.5), (110.3, -2.9), (110, -1.5), (109.1, -0.5), (109, 0.8)]
SULAWESI = [(119.5, -0.5), (120.5, 1), (124.5, 1.5), (121, 0.5), (122.5, -1), (121.5, -2), (123, -5.5), (120.5, -3), (119.5, -5.5)]
CUBA = [(-85, 21.9), (-84, 22.7), (-81, 23.2), (-77.5, 22.2), (-74.2, 20.2), (-77.5, 19.8), (-78, 21), (-81, 21.8), (-84.5, 21.7)]
HISPANIOLA = [(-74.4, 19.8), (-72, 19.9), (-69.5, 19.6), (-68.4, 18.5), (-71, 17.6), (-74.4, 18.4)]
JAMAICA = [(-78.4, 18.5), (-76.2, 18.3), (-76.6, 17.7), (-78.4, 18.1)]
PUERTO_RICO = [(-67.3, 18.6), (-65.5, 18.5), (-65.5, 17.9), (-67.3, 17.9)]
SARDINIA = [(8.2, 41), (9.6, 41), (9.6, 39), (8.4, 38.9)]
CORSICA = [(8.6, 42.9), (9.5, 43), (9.4, 41.4), (8.7, 41.6)]
CRETE = [(23.5, 35.6), (26.3, 35.3), (26, 34.9), (23.6, 35.2)]
CYPRUS = [(32.3, 35.1), (34.6, 35.7), (33.9, 34.6), (32.6, 34.6)]


def shift(pts, d=360): return [(lon + d, lat) for lon, lat in pts]


def polar(m, north, f):
    """Seen from above a pole: the latitude makes the distance from the middle of the board."""
    def xy(lon, lat):
        r = (90 - lat if north else 90 + lat) * f
        a = math.radians(lon)
        return (W / 2 + r * math.sin(a), H / 2 + (r * math.cos(a) if north else -r * math.cos(a)))
    m.xy = xy


def ring(m, r, c=GRID):
    m.d.ellipse((W / 2 - r, H / 2 - r, W / 2 + r, H / 2 + r), outline=rgb(c))


def pacific_ocean():
    m = Map(100, 295, -58, 66, stretch=0.62)
    m.grid(lats=(0,))
    for pts in (ASIA, JAPAN, PHILIPPINES, BORNEO, SUMATRA, JAVA, NEW_GUINEA, AUSTRALIA, NEW_ZEALAND): m.land(pts, GREEN)
    for pts in (NORTH_AMERICA, SOUTH_AMERICA): m.land(shift(pts), GREEN)
    for (lon, lat) in ((205, 20), (210, -17), (190, -14), (178, -18), (166, -21), (172, 2), (160, 7), (220, -10)):
        x, y = m.xy(lon, lat); m.d.point((x, y), fill=rgb(SAND))     # the islands far out in the ocean
    return m


def atlantic_ocean():
    m = Map(-100, 30, -56, 72, stretch=0.7)
    m.grid(lats=(0,))
    for pts in (NORTH_AMERICA, SOUTH_AMERICA, BAFFIN, EUROPE, ITALY, SCANDINAVIA, BRITAIN, IRELAND, ICELAND, AFRICA): m.land(pts, GREEN)
    m.land(GREENLAND, ICE)
    m.path([(-30, 60), (-28, 45), (-38, 30), (-30, 15), (-18, 0), (-14, -20), (-15, -40), (-10, -52)], SHALLOW)  # the ridge down the middle of the ocean floor
    m.land([(-16, 30), (10, 32), (30, 30), (30, 18), (12, 14), (-16, 18)], SAND)  # the Sahara
    m.land([(-74, 2), (-52, 2), (-44, -4), (-56, -10), (-72, -10)], FOREST)  # the Amazon
    m.land([(-95, 60), (-75, 60), (-65, 50), (-85, 48), (-100, 52)], FOREST)  # the northern forests
    for (lon, lat) in ((-25, 38), (-17, 28), (-24, 15), (-14, -8)): x, y = m.xy(lon, lat); m.d.point((x, y), fill=rgb(SAND))  # islands
    for (lon, lat) in ((-50, 40), (-30, 22)):                            # ships crossing
        x, y = m.xy(lon, lat); m.d.rectangle((x - 1, y, x + 1, y), fill=rgb(RED))
    return m


def indian_ocean():
    m = Map(22, 125, -48, 30)
    m.grid(lats=(0,))
    for pts in (AFRICA, MADAGASCAR, ASIA, SRI_LANKA, SUMATRA, JAVA, BORNEO, AUSTRALIA): m.land(pts, GREEN)
    m.land([(36, 30), (48, 28), (56, 18), (45, 15), (40, 21)], SAND)     # Arabia
    for (lon, lat) in ((55.5, -4.6), (57.5, -20.3), (73.5, 3.5), (72.5, -7)): x, y = m.xy(lon, lat); m.d.point((x, y), fill=rgb(SAND))  # small islands
    return m


def arctic_ocean():
    m = Map(-1, 1, -1, 1, margin=1, stretch=1)
    polar(m, True, 0.42)
    for r in (8, 17): ring(m, r)
    for pts in (NORTH_AMERICA, BAFFIN, EUROPE, SCANDINAVIA, ICELAND, ASIA): m.land(pts, GREEN)
    m.land(GREENLAND, SNOWCAP)
    m.d.ellipse((W / 2 - 6, H / 2 - 5, W / 2 + 6, H / 2 + 5), fill=rgb(ICE))  # the sea ice round the North Pole
    m.d.point((W / 2, H / 2), fill=rgb(RED))
    return m


def southern_ocean():
    m = Map(-1, 1, -1, 1, margin=1, stretch=1)
    polar(m, False, 0.36)
    for r in (12, 17): ring(m, r)
    for pts in (SOUTH_AMERICA, AFRICA, AUSTRALIA, TASMANIA, NEW_ZEALAND, MADAGASCAR): m.land(pts, GREEN)
    m.land(ANTARCTICA, ICE)
    for (lon, lat) in ((-30, -58), (60, -55), (140, -60), (-120, -62)):  # icebergs drifting
        x, y = m.xy(lon, lat); m.d.rectangle((x, y, x + 1, y), fill=rgb(SNOWCAP))
    return m


def greenland():
    m = Map(-75, -10, 58, 84)
    m.grid(lats=(66.6,))                                                 # the Arctic Circle
    m.land(GREENLAND, ROCK); m.land(BAFFIN, GREEN); m.land(ICELAND, GREEN)
    cx, cy = -42, 73
    m.land([(cx + (lon - cx) * 0.8, cy + (lat - cy) * 0.82) for lon, lat in GREENLAND], ICE)  # the ice sheet
    m.land([(-50, 64), (-52, 66), (-50, 68), (-48, 66)], GREEN)          # green along the west coast
    return m


def madagascar():
    m = Map(38, 56, -27, -10)
    m.land([(41, -10), (40, -16), (35, -24), (33, -27), (30, -27), (30, -10)], GREEN)  # Africa's coast
    m.land(MADAGASCAR_COAST, SAND)
    m.land([(49.3, -12.5), (50.2, -15.5), (49, -20), (47.6, -24), (46.8, -23), (48.2, -18), (49, -14)], FOREST)  # the eastern rainforest
    m.land([(45, -17), (47.5, -16), (47.5, -20), (46, -22), (45, -20)], GREEN)  # the highlands
    m.path([(47, -18), (47.2, -19.5)], ROCK, 2)
    m.land([(44.2, -18), (45, -17), (45, -22), (44, -23)], DESERT)       # the dry west
    m.path([(44.3, -16), (46.5, -18.5)], RIVER); m.path([(44.2, -21.5), (46, -21.5)], RIVER)  # rivers
    m.path([(43.5, -15), (43.4, -20), (43.6, -24)], SHALLOW)             # the reef along the west coast
    for (lon, lat) in ((43.3, -11.7), (44.4, -12.2), (45.2, -12.8), (55.5, -21), (50, -11.5)):  # the Comoros, Réunion and others
        x, y = m.xy(lon, lat); m.d.rectangle((x, y, x + 1, y + 1), fill=rgb(SAND))
    x, y = m.xy(47.5, -18.9); m.d.rectangle((x, y, x + 1, y + 1), fill=rgb(RED))  # the capital
    return m


def iceland():
    m = Map(-25, -13, 63, 67)
    m.land(ICELAND_COAST, GREEN)
    m.land([(-20, 65.3), (-16.5, 65.2), (-15, 64.7), (-17, 64.2), (-20, 64.4)], ROCK)  # the highlands
    m.land([(-18, 64.6), (-15.5, 64.6), (-15.3, 64.2), (-17, 64.1)], ICE)  # the great glacier
    m.land([(-20.5, 64.8), (-19.5, 64.85), (-19.6, 64.5)], ICE)
    m.land([(-19.8, 63.95), (-19.5, 64.05), (-19.2, 63.9)], RED)         # a volcano
    return m


def arabian_peninsula():
    m = Map(30, 62, 10, 34)
    m.land(AFRICA, GREEN); m.land(ASIA, SAND)
    m.land([(44, 22), (52, 23), (55, 20), (50, 17.5), (45, 18)], DESERT)  # the Empty Quarter
    m.land([(39, 28), (42, 29), (44, 27), (41, 26)], DESERT)
    m.land([(43, 13.5), (45, 13.5), (44, 16)], ROCK); m.land([(56, 23), (58, 22.5), (59, 23)], ROCK)  # mountains
    m.path([(46, 33), (48, 30.5)], RIVER)                                # the rivers of the north
    m.path([(43, 34), (47, 31), (48, 30.5)], RIVER); m.path([(31, 10), (32.5, 20), (31, 26), (31.2, 31)], RIVER)  # the Euphrates and the Nile
    m.land([(30.5, 31.5), (32, 30), (31.5, 29), (30, 30.5)], FOREST)     # the Nile delta
    m.land([(35, 31), (36.5, 33.5), (35.8, 34.5), (34.8, 32)], FOREST)   # the green coast of the Levant
    m.path([(48.5, 29.8), (50.5, 27), (52, 24.8), (55, 24.5)], SHALLOW)  # the shallow Gulf shore
    m.path([(37.5, 26), (40, 21), (42.5, 15.5)], ROCK)                   # the western mountains
    for (lon, lat) in ((50.5, 26.1), (54, 24.3), (39.8, 21.4), (46.7, 24.7), (58.4, 23.6)):  # cities
        x, y = m.xy(lon, lat); m.d.rectangle((x, y, x + 1, y + 1), fill=rgb(RED))
    for (lon, lat) in ((44, 25.5), (49.5, 25.4), (40.5, 24)):            # oases
        x, y = m.xy(lon, lat); m.d.point((x, y), fill=rgb(GREEN))
    return m


def scandinavia():
    m = Map(3, 33, 54, 72)
    m.grid(lats=(66.6,))
    for pts in (EUROPE, SCANDINAVIA): m.land(pts, GREEN)
    m.land([(12, 60), (17, 62), (22, 66), (26, 66), (28, 62), (29, 60), (24, 60.5), (20, 63), (16, 60)], FOREST)  # forests
    m.land([(5.5, 59), (8, 62), (14, 67), (19, 69.5), (16, 68), (11, 63), (7, 60)], ROCK)  # the mountains
    m.land([(7, 60.5), (8, 61.3), (9, 61)], ICE)
    for (lon, lat) in ((25, 61.5), (27, 62.5), (14.5, 59), (13.5, 58.5)): x, y = m.xy(lon, lat); m.d.point((x, y), fill=rgb(SEA))  # lakes
    return m


def iberian_peninsula():
    m = Map(-11, 5, 34.5, 45)
    m.land(EUROPE, GREEN); m.land(AFRICA, SAND)
    m.land([(-5, 39), (-2, 39), (-1.5, 40.8), (-3, 41.5), (-5, 41)], SAND)  # the dry plateau in the middle
    m.path([(-1.8, 43.1), (1, 42.6), (3, 42.4)], ROCK, 2)                # the Pyrenees
    m.land([(-4, 37.1), (-2.8, 37.2), (-3.2, 36.9)], SNOWCAP)
    m.land([(2.4, 39.6), (3.4, 39.9), (3.3, 39.3)], GREEN)               # the Balearic Islands
    m.path([(-8.6, 41.1), (-4, 41.5), (-2, 41.8)], RIVER)                # a river
    return m


def caribbean_sea():
    m = Map(-90, -58, 7, 26)
    m.d.rectangle((0, 0, W - 1, H - 1), fill=rgb(SHALLOW))               # the warm shallow sea
    m.land(NORTH_AMERICA, GREEN); m.land(SOUTH_AMERICA, GREEN)
    for pts in (CUBA, HISPANIOLA, JAMAICA, PUERTO_RICO): m.land(pts, FOREST)
    for (lon, lat) in ((-61.7, 17), (-61.3, 15.4), (-61, 14), (-61.5, 12.1), (-61, 10.6), (-62.8, 17.3)):
        x, y = m.xy(lon, lat); m.d.point((x, y), fill=rgb(SAND))     # the small islands
    m.d.rectangle((m.xy(-79, 24.5)[0], m.xy(-79, 24.5)[1], m.xy(-76, 23.5)[0], m.xy(-76, 23.5)[1]), fill=rgb(SAND))  # sandbanks
    return m


def mediterranean_sea():
    m = Map(-8, 38, 29, 47)
    for pts in (EUROPE, ITALY, SICILY, SARDINIA, CORSICA, CRETE, CYPRUS): m.land(pts, GREEN)
    m.land(AFRICA, SAND); m.land(ASIA, SAND)
    m.land([(6, 45.5), (10, 47.5), (14, 47), (11, 46), (7, 44.5)], SNOWCAP)  # the Alps
    m.path([(31, 29), (31.2, 31)], RIVER)                                # the Nile reaching the sea
    return m


def borneo():
    m = Map(107, 121, -5, 8)
    m.grid(lats=(0,))
    m.land(BORNEO_COAST, GREEN); m.land(SULAWESI, GREEN); m.land(JAVA, GREEN)
    m.land([(110.5, 1.2), (113.5, 2.5), (116, 4.5), (117.5, 2.5), (116, -1), (114, -2.5), (111, -1.5)], FOREST)  # the rainforest
    m.land([(116.2, 6.3), (116.8, 6.3), (116.5, 5.6)], ROCK)             # the high mountain
    m.path([(110.4, -0.5), (112, 0), (113.5, 0.8)], RIVER); m.path([(114.3, -3.3), (114.6, -1), (115, 0.5)], RIVER)
    return m


def pacific_islands():
    m = Map(150, 215, -26, 24, stretch=1)
    m.grid(lats=(0,))
    for (lon, lat, r) in ((178, -18, 2), (168, -16, 1.5), (166, -21.5, 1.5), (186, -13.8, 1), (188, -14.3, 1), (210, -17.6, 1.2),
                          (204, 20, 1.5), (201, 21.4, 1), (173, 1.4, 1), (171, 7, 1), (160, 6.9, 1), (192, -21, 1), (200, -21.2, 1)):
        x, y = m.xy(lon, lat); r *= 1.4
        m.d.ellipse((x - r - 1, y - r - 1, x + r + 1, y + r + 1), fill=rgb(SHALLOW))  # the reef
        m.d.ellipse((x - r, y - r, x + r, y + r), fill=rgb(SAND))       # the beach
        m.d.ellipse((x - r + 1, y - r + 1, x + r - 1, y + r - 1), fill=rgb(GREEN))  # the island
    return m


def globe():
    m = Map(-1, 1, -1, 1, margin=1, stretch=1)
    m.d.rectangle((0, 0, W - 1, H - 1), fill=rgb(WALL))                  # a desk globe in a room
    lon0, lat0, R, cx, cy = math.radians(-20), math.radians(20), 14, W / 2, 15
    def xy(lon, lat):
        lo, la = math.radians(lon) - lon0, math.radians(lat)
        x = math.cos(la) * math.sin(lo)
        y = math.cos(lat0) * math.sin(la) - math.sin(lat0) * math.cos(la) * math.cos(lo)
        z = math.sin(lat0) * math.sin(la) + math.cos(lat0) * math.cos(la) * math.cos(lo)
        if z < 0: n = math.hypot(x, y) or 1; x, y = x / n, y / n         # the far side: onto the rim
        return (cx + R * x, cy - R * y)
    m.d.rectangle((cx - 6, 32, cx + 6, 34), fill=rgb(WOOD)); m.d.rectangle((cx - 1, 29, cx, 32), fill=rgb(WOOD))  # the stand
    m.d.arc((cx - R - 2, cy - R - 2, cx + R + 2, cy + R + 2), 90, 300, fill=rgb(WOOD), width=1)  # the meridian ring
    m.d.ellipse((cx - R, cy - R, cx + R, cy + R), fill=rgb(SEA))
    m.xy = xy
    for lat in (-30, 0, 30): m.path([(lon, lat) for lon in range(-110, 71, 5)], GRID)
    for pts in (NORTH_AMERICA, SOUTH_AMERICA, EUROPE, AFRICA, BRITAIN, SCANDINAVIA, ITALY): m.land(pts, GREEN)
    m.land(GREENLAND, ICE)
    m.land([(-15, 18), (-12, 28), (-6, 32), (10, 31), (20, 30), (31, 30), (34, 24), (36, 18), (20, 16), (5, 15), (-15, 15)], SAND)
    return m


ORDER += ['madagascar', 'iceland', 'greenland', 'borneo', 'iberian-peninsula', 'arabian-peninsula', 'scandinavia',
          'pacific-islands', 'caribbean-sea', 'mediterranean-sea', 'southern-ocean', 'arctic-ocean', 'indian-ocean',
          'atlantic-ocean', 'pacific-ocean', 'globe']
NAMES.update({n: ' '.join(w.capitalize() for w in n.split('-')) for n in ORDER[8:]})
DRAW.update({n: globals()[n.replace('-', '_')] for n in ORDER[8:]})


if __name__ == '__main__':
    out = sys.argv[1]
    os.makedirs(out, exist_ok=True)
    worst = []
    for name in ORDER:
        m = DRAW[name]()
        cols = list({c[:3] for c in m.im.get_flattened_data()})
        d, a, b = min((sum((x - y) ** 2 for x, y in zip(a, b)) ** 0.5, a, b) for a, b in itertools.combinations(cols, 2))
        if d < MIN_DISTANCE: worst.append(f'{name}: #%02x%02x%02x and #%02x%02x%02x are {d:.0f} apart' % (a + b))
        m.im.save(os.path.join(out, f'continent-{name}.png'))
        print(f'continent-{name}: {NAMES[name]}, {len(cols)} colours, nearest pair {d:.0f}')
    if worst: sys.exit('colours too close: ' + '; '.join(worst))

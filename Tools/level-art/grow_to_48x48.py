"""Makes every classic picture of the game 48 x 48 without drawing it again: the scene goes on past its edges.

    python3 Tools/level-art/grow_to_48x48.py LevelSources/animals [id ...]

Grows every source PNG in the folder that is smaller (or only the levels named: their file name without .png); a picture
already 48 x 48 is skipped, so running it again changes nothing. Nothing of the old picture is lost but one column of
background on each side of the two that were 50 wide (Fire Truck, Race Car). No colour is added (FLOORS changes one in two
small letters). How an edge goes on:

- PLAIN: its last row or column is repeated (sky, ground, sea). Taken when nothing of the object is cut at the edge.
- GOES_ON: something does cross the edge, and should: a branch, a trunk, a river, layers of rock. Repeated as well.
- otherwise the object ends there: only the background goes on, and the object stands in the middle.
- OWN: neither fits the whole edge. What to leave out of it: a colour, or the run that starts at that index.
- DRAWN: a slanting or round thing meets the edge, so a rule draws the rest of it (Sunset, the small letters' SCENES).
  Wind-Sculpted Dunes gets two streaks of blown sand there.

The levels are then built again at their old win rate with the pack tool's `repaint`, and their difficulties with
`tiers --redo` (docs/LEVEL_PACK.md 1.6). The scripts that draw these pictures draw the old size: after one of them, run this
again. Needs Pillow.
"""
import os, sys
from collections import Counter
from PIL import Image

SIDE = 48

GOES_ON = set("""
    animal-praying-mantis animal-flying-squirrel animal-wombat an5-striped-tenrec an7-silky-anteater-curled-tail
    animal-dragonfly an3-marmoset-ear-tufts an3-flying-fox-wing-cape an3-leaf-insect-veins an4-draco-fanned-patagium
    animal-chameleon animal-toucan nature-basalt-columns nature-ice-cave nature-avalanche-fan
    nature-living-root-bridge nature-inclined-shale na3-solifluction-terraces na3-freshwater-tufa
    na3-polygonal-mudcracks na4-layered-lava-tube na4-striped-slot-canyon na5-tidal-sand-ridges
    na5-stalactite-stalagmite-column na5-medial-moraine-confluence na6-lagoon-flood-tide-delta
    na6-anticline-syncline-strata na7-alluvial-fan-three-branches na7-sharp-arete-two-valleys na7-sunlit-penitentes
    na7-paired-barchan-dunes na7-salt-pressure-ridge na7-pingo-split-crest na7-flood-imbricated-pebbles
    na8-dark-lava-dike-crosscut na8-submarine-canyon-shelf-edge nature-glacier nature-canyon nature-sea-arch
    nature-salt-flat nature-wind-sculpted-dunes nature-glacial-striations nature-limestone-pavement
    nature-subsidence-lake na3-ring-moraine na3-travertine-terraces na3-cliff-debris-cone
    na4-snow-crescent-behind-rock na4-oxbow-lake-cutoff na5-tombolo-sand-link na5-braided-river-bars
    na5-desert-stone-pavement na6-sea-stack-foam-ring na6-esker-gravel-snake na6-marsh-channel-natural-levees
    na7-lake-parallel-wave-ridges na8-wind-eroded-mushroom-rock na8-landslide-scar-and-debris-tongue
    na9-basalt-column-three-hexagonal-tops na9-travertine-overflow-terraces na9-river-meander-two-pale-scrolls
    na3-sandstone-tafoni na9-wind-carved-snow-cornice cactus rainbow ca3-tandem-two-seat-car taxi tractor small-l
    small-t
    fr3-jabuticaba-tree fr3-rose-apple fr5-blue-sausage-pods food-tres-leches-slices
""".split())

OWN = {
    'animal-kingfisher': dict(r=['#282538']),
    'animal-pelican': dict(up=12, left=2, r=['#ffd23f']),
    'rubber-duck': dict(l=['#ffffff']),
    'animal-narwhal': dict(l=['#f6deb0']),
    'animal-woodpecker': dict(b=['#2b2340']),
    'nature-geyser': dict(up=6, t=['#ffffff']),
    'na3-sinking-stream': dict(b=['#9b6b47']),
    'nature-tide-pool': dict(up=6, t=['#a3e7d8']),
    'nature-meander': dict(t=['#345d50']),
    'nature-hoodoo-spires': dict(up=6, l=['#483542', '#78434b', '#e69c5e'], b=['#e69c5e']),
    'nature-tundra-stone-polygons': dict(t=['#649350']),
    'na3-rock-glacier-tongue': dict(t=[11]),
    'na6-karst-spring-fan': dict(t=[33]),
    'nature-pinecone': dict(up=0, r=['#2e7d4f']),
    'nature-cocoon': dict(up=6, t=['#6cbf4a']),
    'nature-pebbles': dict(up=6, t=['#d9a066']),
    'nature-honeycomb': dict(up=6, b=['#f4a300']),
    'small-q': dict(left=8, r=['#17101f']),
    'fo3-omurice-ketchup': dict(up=6, b=['#563943']),
}


def rgb(h): return tuple(int(h[k:k + 2], 16) for k in (1, 3, 5))


def runs(line):
    """[colour, from, to) of each run of one colour."""
    out = []
    for n, v in enumerate(line):
        if out and out[-1][0] == v: out[-1][2] = n + 1
        else: out.append([v, n, n + 1])
    return out


def flat(line): return [Counter(line).most_common(1)[0][0]] * len(line)


def without(line, drop):
    """The line with these runs given to the one before them (the first ones: to the first that stays)."""
    rs = runs(line)
    stays = lambda r: r[0] not in drop and r[1] not in drop
    out, last = [], next(r[0] for r in rs if stays(r))
    for r in rs:
        if stays(r): last = r[0]
        out += [last] * (r[2] - r[1])
    return out


def background(line):
    """A side column with only the colours at its two ends: what stands between them is the object's."""
    ends = {line[0], line[-1]}
    return without(line, {v for v in line if v not in ends})


def column(g, x): return [r[x] for r in g]


def grow(g, up=None, left=None, top=list, bottom=list, side_l=list, side_r=list):
    w = len(g[0])
    if w > SIDE: g = [r[(w - SIDE) // 2:(w - SIDE) // 2 + SIDE] for r in g]
    n = SIDE - len(g)
    up = n // 2 if up is None else up
    g = [top(g[0])] * up + g + [bottom(g[-1])] * (n - up)
    n = SIDE - len(g[0])
    left = n // 2 if left is None else left
    l, r = side_l(column(g, 0)), side_r(column(g, -1))
    return [[l[y]] * left + row + [r[y]] * (n - left) for y, row in enumerate(g)]


def repeated(g):
    """Every edge repeated; all of it on one side when only that side is plain."""
    kw = {}
    a, b = len(runs(g[0])) == 1, len(runs(g[-1])) == 1
    if a != b: kw['up'] = SIDE - len(g) if a else 0
    a, b = len(runs(column(g, 0))) <= 3, len(runs(column(g, -1))) <= 3
    if a != b: kw['left'] = SIDE - len(g[0]) if a else 0
    return grow(g, **kw)


def plain(g):
    if len(g) < SIDE and (len(runs(g[0])) > 1 or len(runs(g[-1])) > 1): return False
    if len(g[0]) >= SIDE: return len(g[0]) == SIDE
    sides = [runs(column(g, x)) for x in (0, -1)]
    crossed = any(rs[k - 1][0] == rs[k + 1][0] for rs in sides for k in range(1, len(rs) - 1))
    return not crossed and any(len(rs) <= 3 for rs in sides)


def sunset(g):
    """Sunset: its slanting clouds and waves stop where they did, only sky and sea go on above and below."""
    g = grow(g, up=6)
    return [flat(g[6])] * 6 + g[6:-6] + [flat(g[-7])] * 6


def dust(g):
    """Wind-Sculpted Dunes: two streaks of blown sand in the new sky, without which its Easy was a walkover."""
    g = repeated(g)
    for y, x0, x1 in ((5, 5, 19), (6, 2, 15), (10, 14, 27), (11, 10, 23)): g[y][x0:x1] = [rgb('#d8a180')] * (x1 - x0)
    return g


def waves(g):
    """Small w: the waves under it go on, mirrored at both sides."""
    up, side = (SIDE - len(g)) // 2, (SIDE - len(g[0])) // 2
    out = grow(g, bottom=lambda r: without(r, {rgb('#ffffff')}))
    for y in range(31, len(g)):
        r = g[y]
        out[y + up] = r[side:0:-1] + r + r[-2:-2 - side:-1]
    return out


def stripes(g):
    """Small c with a cedilla: its slanting stripes go on."""
    white, pink = rgb('#ffffff'), rgb('#ff9ec4')
    h, w = len(g), len(g[0])

    def at(x, y):
        v = g[y][x] if 0 <= y < h and 0 <= x < w else pink
        return v if v not in (white, pink) else white if (x + y) % 12 in (9, 10, 11, 0, 1) else pink
    return [[at(x - (SIDE - w) // 2, y - (SIDE - h) // 2) for x in range(SIDE)] for y in range(SIDE)]


def oval(x, y, x0, y0, x1, y1):
    """In the oval that fits these corners (as PIL draws it)."""
    return ((x - (x0 + x1) / 2) / ((x1 - x0) / 2)) ** 2 + ((y - (y0 + y1) / 2) / ((y1 - y0) / 2)) ** 2 <= 1


def hill(x, y, left, top_x, top, right):
    return left + (top_x - left) * (34 - y) / (34 - top) <= x <= right - (right - top_x) * (34 - y) / (34 - top)


def arch(x, y, inset):
    """A band of the rainbow, three cubes wide."""
    y = min(y, 31)
    return oval(x, y, inset - 6, inset + 2, 37 - inset, 60) and not oval(x, y, inset - 3, inset + 5, 34 - inset, 57)


def ray(x, y):
    """Between the sun's rays: the four wedges from its middle."""
    dx, dy = x - 16, y - 20
    return any(ax * dy - ay * dx >= 0 and dx * by - dy * bx >= 0 for (ax, ay), (bx, by) in
               (((-16, -20), (-4, -20)), ((4, -20), (15, -20)), ((15, -12), (15, 2)), ((-16, 2), (-16, -12))))


def ripple(x, y): return any(0 <= w + 1 - y <= 1 for w in (r - round(3 * (1 - abs(x % 16 - 7.5) / 7.5)) for r in (6, 16, 26)))


# The small letters stand before a scene drawn by a rule (Tools/level-art/draw_letters.py): the floor's first row and its
# colour, then what is behind the letter at a cell of the 32 x 40 picture. It goes on past the picture's edges.
SCENES = {
    'small-m': (34, '#1fa38a', lambda x, y: '#c4a3e8' if hill(x, y, -4, 8, 12, 20) or hill(x, y, 12, 25, 8, 38) else '#f6deb0'),
    'small-o': (36, '#2a93b8', lambda x, y: '#ffd23f' if oval(x, y, -2, 2, 33, 37) else '#bfe6f7'),
    'small-r': (35, '#6cbf4a', lambda x, y: '#ffd23f' if arch(x, y, 0) else '#ffffff' if arch(x, y, 4) else '#bfe6f7'),
    'small-s': (34, '#e8c98a', lambda x, y: '#bfe6f7' if ripple(x, y) else '#2a93b8'),
    'small-u': (34, '#7b4bb3', lambda x, y: '#ff9ec4' if x / 31 + y / 39 <= 1 else '#ffd23f'),
    'small-v': (34, '#2f7d4a', lambda x, y: '#f6deb0' if x % 8 < 4 else '#cde6c8'),
    'small-x': (36, '#2f6fe0', lambda x, y: '#d9a066' if (x // 8 + y // 8) % 2 else '#e8c98a'),
    'small-y': (36, '#b5471b', lambda x, y: '#f6deb0' if ray(x, y) and not oval(x, y, 5, 9, 26, 30) else '#ffd23f'),
    'small-g-breve': (37, '#2f6fe0', lambda x, y: '#ff9ec4' if oval(x, y, 0, 6, 31, 34) else '#f6deb0'),
    'small-dotless-i': (34, '#7a4a21', lambda x, y: '#ffffff' if y <= 7 and x % 8 < 4 else '#e0394a' if y <= 5 else '#bfe6f7'),
    'small-u-umlaut': (36, '#e0394a', lambda x, y: '#bfe6f7' if oval(x, y, 1, 8, 30, 37) else '#2a93b8' if oval(x, y, -4, 3, 35, 42) else '#2f6fe0'),
}


def scene(level_id):
    floor, ground, behind = SCENES[level_id]

    def draw(g):
        h, w = len(g), len(g[0])
        up, left = (SIDE - h) // 2, (SIDE - w) // 2
        at = lambda x, y: g[y][x] if 0 <= y < h and 0 <= x < w else rgb(ground if y >= floor else behind(x, y))
        return [[at(x - left, y - up) for x in range(SIDE)] for y in range(SIDE)]
    return draw


DRAWN = {'sunset': sunset, 'nature-wind-sculpted-dunes': dust, 'small-w': waves, 'small-c-cedilla': stripes, **{i: scene(i) for i in SCENES}}


# With so much of them now, these floors made the letters look like other levels (PictureAudit): another colour.
FLOORS = {'small-l': ('#6cbf4a', '#2f6fe0'), 'small-n': ('#7b4bb3', '#6cbf4a')}


def grown(level_id, g):
    if level_id in FLOORS:
        a, b = map(rgb, FLOORS[level_id])
        g = [[b if v == a else v for v in r] for r in g]
    if level_id in DRAWN: return DRAWN[level_id](g)
    if level_id in OWN:
        own = OWN[level_id]
        leave = lambda k: (lambda line: without(line, {v if isinstance(v, int) else rgb(v) for v in own.get(k, ())}))
        return grow(g, own.get('up'), own.get('left'), leave('t'), leave('b'), leave('l'), leave('r'))
    if level_id in GOES_ON or plain(g): return repeated(g)
    return grow(g, top=flat, bottom=flat, side_l=background, side_r=background)


def grow_file(path):
    im = Image.open(path).convert('RGB')
    if im.size == (SIDE, SIDE): return 'already 48 x 48'
    px = list(im.getdata())
    g = grown(os.path.basename(path)[:-4], [px[y * im.width:(y + 1) * im.width] for y in range(im.height)])
    out = Image.new('RGB', (SIDE, SIDE))
    out.putdata([v for r in g for v in r])
    out.save(path, optimize=True)
    return f'{im.width} x {im.height} -> 48 x 48'


if __name__ == '__main__':
    folder, only = sys.argv[1], set(sys.argv[2:])
    for name in sorted(os.listdir(folder)):
        if not name.endswith('.png') or (only and name[:-4] not in only): continue
        print(f'{name[:-4]}: {grow_file(os.path.join(folder, name))}')

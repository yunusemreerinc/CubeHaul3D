"""Makes the shelf's pictures of any other size 48 x 48 without drawing them again (docs/LEVEL_PACK.md 1.2). The game's
pictures have a tool of their own, grow_to_48x48.py.

The drawing stays as it is, pixel for pixel; only what is round it (sky, ground, a wall, a table) goes on. No colour is
added. A picture already 48 x 48 is left alone, so running it again changes nothing.

    python3 Tools/level-art/grow_shelf_to_48x48.py LevelSources/space [id ...] [--dry]

Grows every source PNG in the folder, or only the levels named (their file name without .png), and sets their "gridSize"
in the folder's pack.json to 48. The levels are then rebuilt with the pack tool's `repaint`, `tiers --redo` and
`previews` (--shelf). --dry writes nothing and only says what each picture would get. Needs Pillow.

How each edge goes on:
- Specks on the edge (a star, a glint, a ripple) do not go on; what is round them does.
- An object that only touches the edge, narrowing towards it (a ball, a hat), is closed: the background goes on. So is
  every object of an emoji that is at most half as wide as the board: it stands alone on an empty background.
- An edge that is one colour then, or whose last rows are the same all along (planks, a chest, a rope from above), goes on.
- When a drawing stands on the bottom edge (feet, wheels) or meets an edge in a way that would leave streaks, that edge
  stays where it is and all the new rows go on the other side.
- When neither edge can go on, both do, each object as it meets the edge.
Pictures narrower than 48 go on to the left and the right in the same way, half on each side.

Two kinds of the Numbers theme are laid out again instead, from their own pixels: the numbers 10-99 (56 wide) lose 4 of the
6 empty columns on each side, and the Roman numerals' cards (30-57 wide) are set again in a 48 x 48 frame.
"""
import json, os, re, sys
from collections import Counter
from PIL import Image

SIZE = 48
SPECK = 8          # a patch on the edge of at most this many cells, or
SPECK_DEPTH = 2    # this shallow and at most a quarter of the edge long, does not go on
DEEP = 5           # rows that have to be the same for an edge to go on as it is
# The ground shows in the corners only, or an object ends in one: a cloud, a round hangar, a loaf across the board.
CORNERS = {'sky-sunbeams', 'apt-hangar', 'emoji-baguette-bread'}
ALONE = {'pzl-nonogram', 'mus-suit-of-armor'}  # closed as the emojis are: a digit and a plume end at the top edge


# ---- A picture as rows of colours; every edge is looked at as the top one ----

def rows_of(im):
    im = im.convert('RGB')
    px = list(im.get_flattened_data() if hasattr(im, 'get_flattened_data') else im.getdata())
    return [px[y * im.width:(y + 1) * im.width] for y in range(im.height)]


def image_of(rows):
    im = Image.new('RGB', (len(rows[0]), len(rows)))
    im.putdata([c for r in rows for c in r])
    return im


def turned(rows): return [list(c) for c in zip(*rows)]


def without_specks(rows, corners=False):
    """The first rows, the small patches that touch the edge painted over with what is round them. corners: what is in
    both corners is the ground, however small."""
    top = [list(r) for r in rows[:DEEP + 3]]
    w, h = len(top[0]), len(top)
    ends = top[0][0] if corners and top[0][0] == top[0][-1] else None
    for _ in range(4):
        seen, changed = set(), False
        for x in range(w):
            if (x, 0) in seen: continue
            colour, patch, todo, round_it = top[0][x], [], [(x, 0)], Counter()
            seen.add((x, 0))
            while todo:
                cx, cy = todo.pop()
                patch.append((cx, cy))
                for nx, ny in ((cx - 1, cy), (cx + 1, cy), (cx, cy - 1), (cx, cy + 1)):
                    if not (0 <= nx < w and 0 <= ny < h): continue
                    if top[ny][nx] != colour: round_it[top[ny][nx]] += 1
                    elif (nx, ny) not in seen:
                        seen.add((nx, ny))
                        todo.append((nx, ny))
            if colour == ends: continue
            deep = max(y for _, y in patch) + 1
            wide = max(x for x, _ in patch) - min(x for x, _ in patch) + 1
            if deep >= h or not round_it: continue
            if len(patch) <= SPECK or (deep <= SPECK_DEPTH and wide <= w // 4):
                # What lies on the edge beside it, or else what is round it most.
                beside = Counter({c: n for c, n in round_it.items() if c in top[0]})
                fill = max((beside or round_it).items(), key=lambda t: (t[1], t[0]))[0]
                for cx, cy in patch: top[cy][cx] = fill
                changed = True
        if not changed: break
    return top


def objects_on(row, ground):
    """The stretches of the row that are not the ground's colour."""
    out, start = [], None
    for x, c in enumerate(row + [ground]):
        if c != ground and start is None: start = x
        elif c == ground and start is not None:
            out.append((start, x - 1))
            start = None
    return out


def edge(rows, alone, corners=False):
    """(the row that goes on, how it goes on): 'plain', 'same' (all along, mostly covered), 'stands' (the same, but only
    objects on a ground) or 'busy'. alone: things on an empty background (emojis), whole when they end at the edge.
    corners: see CORNERS."""
    top = without_specks(rows, corners)
    row, w = list(top[0]), len(top[0])
    ground, n = Counter(row).most_common(1)[0]
    # The ground is what most of the edge is; an edge all of drawing (a wide chest) has its ground in its corners.
    if row[0] == row[-1] and row[0] != ground and row.count(row[0]) >= 4: ground = row[0]
    objects = objects_on(row, ground)
    for a, b in objects:
        inner = [(p, q) for p, q in objects_on(top[3], ground) if q >= a and p <= b]
        wide, within = b - a + 1, max((q for _, q in inner), default=0) - min((p for p, _ in inner), default=0) + 1
        # A lone object closes when it narrows at all (a card with round corners), one of several when it clearly does.
        closes = not inner or wide < (within if len(objects) == 1 else 0.8 * within) or (alone and wide <= w // 2)
        if closes and (corners or a > 0 and b < w - 1):
            for x in range(a, b + 1): row[x] = ground
    if len(set(row)) == 1: return row, 'plain'
    same = sum(all(top[y][x] == top[0][x] for y in range(1, DEEP)) or row[x] != top[0][x] for x in range(w))
    if same < w - 2: return row, 'busy'
    covered = sum(b - a + 1 for a, b in objects_on(row, ground))
    return row, 'same' if covered >= w / 2 else 'stands'


def taller(rows, height, poles, alone, corners):
    more = height - len(rows)
    if more == 0: return rows, 'as it is'
    (above, top), (below, bottom) = edge(rows, alone, corners), edge(rows[::-1], alone, corners)
    up = more // 2
    if bottom == 'stands' and not poles: bottom = 'busy'
    how = 'both'
    if top == 'busy' and bottom != 'busy': up, how = 0, 'below'
    elif bottom == 'busy' and top != 'busy': up, how = more, 'above'
    elif top == 'busy': how = 'both, each object as it is'
    return [list(above) for _ in range(up)] + rows + [list(below) for _ in range(more - up)], how


def wider(rows, width):
    more = width - len(rows[0])
    if more == 0: return rows
    turn = turned(rows)
    left, right = edge(turn, False)[0], edge(turn[::-1], False)[0]
    return turned([list(left) for _ in range(more // 2)] + turn + [list(right) for _ in range(more - more // 2)])


def narrower(rows, width):
    """Empty columns off both sides."""
    less = len(rows[0]) - width
    a = less // 2
    ground = rows[0][0]
    if any(c != ground for r in rows for c in r[:a] + r[len(r) - (less - a):]): raise ValueError('drawn up to its sides')
    return [r[a:len(r) - (less - a)] for r in rows]


# ---- The Roman numerals' cards: a frame, the numeral in two shades, a line, the number ----

NARROW = {
    'X': ['##.##', '##.##', '##.##', '.###.', '.###.', '.###.', '##.##', '##.##', '##.##'],
    'V': ['##.##', '##.##', '##.##', '##.##', '##.##', '.###.', '.###.', '..#..', '..#..'],
}


def crop(rows, ground):
    ys = [y for y, r in enumerate(rows) if any(c != ground for c in r)]
    xs = [x for x in range(len(rows[0])) if any(r[x] != ground for r in rows)]
    return [r[xs[0]:xs[-1] + 1] for r in rows[ys[0]:ys[-1] + 1]]


def scaled(rows, sx, sy): return [[c for c in r for _ in range(sx)] for r in rows for _ in range(sy)]


def roman(rows, numeral):
    w, h = len(rows[0]), len(rows)
    ground, frame = rows[0][0], rows[1][2]
    line = next(y for y in range(3, h - 3) if rows[y][4] == frame and rows[y][w - 5] == frame and rows[y].count(frame) > w - 10)
    ends = rows[line][3]
    sign, number = crop([r[2:-2] for r in rows[2:line]], ground), crop([r[2:-2] for r in rows[line + 1:h - 2]], ground)
    if len(sign) == 9:
        if len(sign[0]) > 42:
            # Too long for the frame: the same letters with a narrow X and V.
            light, dark = sign[0][0], sign[-1][0] if sign[-1][0] != ground else sign[-1][1]
            letters, x = [], 0
            for k, letter in enumerate(numeral):
                wide = {'I': 3, 'V': 7, 'X': 7, 'L': 5, 'C': 5}[letter]
                own = [r[x:x + wide] for r in sign]
                x += wide + 1
                if letter in NARROW: own = [[ground if p == '.' else light if y < 4 else dark for p in s] for y, s in enumerate(NARROW[letter])]
                letters.append(own)
            if x - 1 != len(sign[0]): raise ValueError(f'{numeral}: letters {x - 1} wide, drawn {len(sign[0])}')
            sign = [[c for k, l in enumerate(letters) for c in ([ground] if k else []) + l[y]] for y in range(9)]
        sign = scaled(sign, 2 if 2 * len(sign[0]) <= 42 else 1, 2)
    number = scaled(number, 2, 2)
    out = [[ground] * SIZE for _ in range(SIZE)]
    for k in range(2, SIZE - 2): out[1][k] = out[SIZE - 2][k] = out[k][1] = out[k][SIZE - 2] = frame

    def put(what, y):
        x = (SIZE - len(what[0])) // 2
        for dy, r in enumerate(what): out[y + dy][x:x + len(r)] = r
    put(sign, 6)
    put([[ends] + [frame] * (SIZE - 8) + [ends]], 28)
    put(number, 33)
    return out


# ---- A folder ----

def grow(im, level_id, name, theme):
    """(the 48 x 48 picture, what was done)."""
    if im.size == (SIZE, SIZE): return im, 'already 48 x 48'
    if im.convert('RGBA').getextrema()[3][0] < 255: raise ValueError('see-through cells')
    rows = rows_of(im)
    if level_id.startswith('number-roman-'): return image_of(roman(rows, re.match(r'Roman ([IVXLC]+) ', name).group(1))), 'set again'
    how = ''
    if im.width > SIZE: rows, how = narrower(rows, SIZE), 'sides cut, '
    if im.height > SIZE or im.width < SIZE and im.height < 30: raise ValueError(f'{im.width} x {im.height}')
    rows, up = taller(rows, SIZE, level_id.startswith('sign-'), theme == 'emojis' or level_id in ALONE, level_id in CORNERS)
    return image_of(wider(rows, SIZE)), how + up


if __name__ == '__main__':
    args = [a for a in sys.argv[1:] if a != '--dry']
    dry, folder, only = '--dry' in sys.argv, args[0], set(args[1:])
    pack = os.path.join(folder, 'pack.json')
    text = open(pack, encoding='utf-8', newline='').read()
    for e in json.loads(text)['levels']:
        path = os.path.join(folder, e['image'])
        if only and e['levelId'] not in only: continue
        im = Image.open(path)
        made, how = grow(im, e['levelId'], e['name'], e['themeId'])
        print(f"{e['levelId']}: {how}")
        if dry: continue
        if made is not im: made.save(path)
        text, n = re.subn(r'(\{"levelId": "' + re.escape(e['levelId']) + r'",[^{}]*"gridSize": )\d+', r'\g<1>48', text)
        if n != 1: raise ValueError(f"{e['levelId']}: no gridSize in {pack}")
    if not dry: open(pack, 'w', encoding='utf-8', newline='').write(text)

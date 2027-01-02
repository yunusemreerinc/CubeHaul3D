"""Draws the thirty-six pictures each that bring the shelf's 114-level themes to one hundred and fifty levels.

The pictures of a theme are in to_150/<theme>.py, drawn with to_150/kit.py on a 48 x 48 board, one pixel per cube. All of
them are this project's own: simple shapes only (no outside artwork); the theme places each by its measured difficulty.

Colours too close together merge into one when a picture is made into a level, so the script stops if any two colours of a
picture are nearer than MIN_DISTANCE (RGB), and if a theme has not its thirty-six pictures or two share a name.

    python3 Tools/level-art/draw_to_150.py [theme ...]          (all when none is named; into LevelSources/<theme>)

Needs Pillow.
"""
import glob, importlib, itertools, math, os, sys

HERE = os.path.dirname(os.path.abspath(__file__))
sys.path.insert(0, os.path.join(HERE, 'to_150'))
import kit

MIN_DISTANCE, EACH = 40, 36
FILES = {'math': 'mathematics'}                                            # a math.py there would hide Python's own
THEMES = {f: t for t, f in FILES.items()}
ALL = sorted(THEMES.get(os.path.basename(f)[:-3], os.path.basename(f)[:-3]).replace('_', '-') for f in glob.glob(os.path.join(HERE, 'to_150', '*.py')) if not f.endswith('kit.py'))


def read(theme): return importlib.import_module(FILES.get(theme, theme.replace('-', '_'))).X


def problems(im):
    cs = sorted({c[1][:3] for c in im.getcolors(kit.SIZE ** 2)})
    bad = [f'{a} and {b} are too close' for a, b in itertools.combinations(cs, 2) if math.dist(a, b) < MIN_DISTANCE]
    return bad + ([f'{len(cs)} colours'] if not 4 <= len(cs) <= 14 else [])


def main(themes, read=read, each=EACH):
    bad = []
    for theme in themes or ALL:
        x = read(theme)
        names = [i[1] for i in x.items]
        if len(names) != each or len(set(names)) != each: bad.append(f'{theme}: {len(names)} pictures, {len(set(names))} names')
        for item in x.items:
            im = x.paint(item)
            bad += [f'{item[0]}: {b}' for b in problems(im)]
            im.save(os.path.join(HERE, '../../LevelSources', theme, item[0] + '.png'))
        print(f'{theme}: {len(names)} pictures')
    if bad: sys.exit('\n'.join(bad))


if __name__ == '__main__': main(sys.argv[1:])

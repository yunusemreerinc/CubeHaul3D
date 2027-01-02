"""Draws the fifty pictures each that bring the shelf's forty-seven 150-level themes to two hundred levels.

As draw_to_150.py, which has the rules and the checks: the pictures of a theme are in to_200/<theme>.py, drawn with
to_150/kit.py, one pixel per cube, all of them this project's own.

    python3 Tools/level-art/draw_to_200.py [theme ...]          (all when none is named; into LevelSources/<theme>)
"""
import importlib.util, os, sys

import draw_to_150 as first
from draw_to_150 import FILES, problems

EACH = 50
FOLDER = os.path.join(os.path.dirname(os.path.abspath(__file__)), 'to_200')
ALL = [t for t in first.ALL if os.path.exists(os.path.join(FOLDER, FILES.get(t, t.replace('-', '_')) + '.py'))]


def read(theme):
    f = FILES.get(theme, theme.replace('-', '_'))
    spec = importlib.util.spec_from_file_location('to_200_' + f, os.path.join(FOLDER, f + '.py'))
    m = importlib.util.module_from_spec(spec); spec.loader.exec_module(m)
    return m.X


if __name__ == '__main__': first.main(sys.argv[1:] or ALL, read, EACH)

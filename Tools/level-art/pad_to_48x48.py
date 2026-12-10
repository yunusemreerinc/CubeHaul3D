"""Turns 48 x 36 level pictures into 48 x 48 without drawing them again: six rows above, six below.

Only a picture whose top row is one colour and whose bottom row is one colour is padded (sky over the sea, a road, the
ground): the top row is repeated six times above it and the bottom row six times below, so the scene goes on and the
picture keeps its colours. Any other picture (one with detail on its top or bottom edge) is left as it is and listed.
A picture already 48 x 48 is skipped, so running it again changes nothing.

    python3 Tools/level-art/pad_to_48x48.py LevelSources/boats [id ...]

Pads every source PNG in the folder, or only the levels named (their file name without .png). The levels are then
tuned again and rebuilt with the pack tool's `build --replace` (docs/LEVEL_PACK.md). Needs Pillow.
"""
import os, sys
from PIL import Image

W, FROM, TO = 48, 36, 48
PAD = (TO - FROM) // 2


def one_colour(im, y): return len({im.getpixel((x, y)) for x in range(im.width)}) == 1


def pad(path):
    im = Image.open(path).convert('RGB')
    if im.size == (W, TO): return 'already 48 x 48'
    if im.size != (W, FROM): return f'{im.width} x {im.height}, left as it is'
    if not (one_colour(im, 0) and one_colour(im, FROM - 1)): return 'detail on its top or bottom edge, left as it is'
    out = Image.new('RGB', (W, TO))
    out.paste(im, (0, PAD))
    out.paste(im.crop((0, 0, W, 1)).resize((W, PAD)), (0, 0))
    out.paste(im.crop((0, FROM - 1, W, FROM)).resize((W, PAD)), (0, PAD + FROM))
    out.save(path)
    return 'padded'


if __name__ == '__main__':
    folder, only = sys.argv[1], set(sys.argv[2:])
    for name in sorted(os.listdir(folder)):
        if not name.endswith('.png') or (only and name[:-4] not in only): continue
        print(f'{name[:-4]}: {pad(os.path.join(folder, name))}')

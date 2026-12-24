"""Draws the skin tones of the Emojis theme's hands, body parts and people (LevelSources/emojis), one pixel per cube.

Every emoji of the theme that Unicode gives skin tones (329: the hand gestures, the body parts, people, gestures, roles,
fantasy people, activities, sports and couples) in each of the five tones: light, medium-light, medium, medium-dark and
dark. The drawings are draw_emojis.py's own, with its skin colours (SKN, SKNRIM, SKNNAIL) in the tone's; sparks, hard
hats, stars and the like stay yellow. Two people in one picture have the same tone (Unicode's mixed couples are not
drawn). What has no tone in Unicode has none here: the faces, families, genies, zombies, the troll, the skier, the
fencer. The middle finger is left out, as in draw_emojis.py.

Hair is black with the two darker tones (dark brown would be lost on them). Any other colour too close to the skin
(a brown hat, a straw hat, a horse) is made darker or lighter until it stands apart. The script stops if any two colours
of a picture are nearer than draw_emojis.py's MIN_DISTANCE (RGB).

    python3 Tools/level-art/draw_emoji_skin_tones.py LevelSources/emojis [emoji ...]

Draws all of them, or only the emojis named (thumbs-up, man-farmer…). As with draw_emojis.py, the pictures are 48 x 36;
run pad_to_48x48.py after it. Needs Pillow.
"""
import itertools, os, sys
from PIL import Image
import draw_emojis as E

# name: skin, the line round it, nails, hair
TONES = {
    'light': ('#fbdcc4', '#d9a07c', '#fff6f2', E.HAIR),
    'medium-light': ('#edbf94', '#b97f4c', '#fbe3cc', E.HAIR),
    'medium': ('#cf9a66', '#96643a', '#f0cda8', E.HAIR),
    'medium-dark': ('#a86c42', '#6f4226', '#dba988', E.BLACK),
    'dark': ('#7a4a32', '#45271b', '#b98567', E.BLACK),
}
BLOND = '#f8dc4c'                                                       # blond hair where the usual is lost on the skin
APART = 48                                                              # how far the other colours are kept from the skin

# With skin in the drawing, but no tone in Unicode.
NO_TONE = {'genie', 'man_genie', 'woman_genie', 'person_fencing', 'skier'}
# Nothing of the face shows behind the welding mask: the hand at work does.
FACTORY = {'factory_worker', 'man_factory_worker', 'woman_factory_worker'}
SKIN = [E.SKN, E.SKNRIM, E.SKNNAIL]


def distance(a, b): return sum((x - y) ** 2 for x, y in zip(a, b)) ** 0.5


def drawing(slug, draw):
    p = E.Pic()
    draw(p)
    if slug in FACTORY: E.hand_at(p, 35, 30, 4)
    return p


def pixels(slug, draw, tone):
    """The picture with its skin in these colours (skin, rim, nail)."""
    E.TONE = dict(zip(SKIN, tone))
    im = drawing(slug, draw).done().convert('RGB')
    return im


def has_tones(slug, draw):
    if slug in NO_TONE or slug.startswith('family'): return False
    used = set(pixels(slug, draw, SKIN).get_flattened_data())
    return any(E.rgb(c)[:3] in used for c in SKIN)


def apart(colour, others):
    """The colour, made darker or lighter by as little as it takes to be APART from all the others."""
    for k in range(1, 16):
        for end in (0, 255):
            c = tuple(round(v + (end - v) * k * 0.05) for v in colour)
            if all(distance(c, o) >= APART for o in others): return c
    return colour


def in_tone(slug, draw, tone):
    skin, rim, nail, hair = tone
    im = pixels(slug, draw, SKIN)                                       # the skin still in its own marker colours
    used = set(im.get_flattened_data())
    marks = {E.rgb(m)[:3]: E.rgb(c)[:3] for m, c in zip(SKIN, (skin, rim, nail))}
    new = {c: marks.get(c, c) for c in used}
    if E.rgb(E.HAIR)[:3] in used: new[E.rgb(E.HAIR)[:3]] = E.rgb(hair)[:3]
    skins = [new[m] for m in marks if m in used]
    for c in sorted(used):
        if c in marks or new[c] != c: continue
        if min(distance(c, s) for s in skins) < E.MIN_DISTANCE:
            new[c] = E.rgb(BLOND)[:3] if c == E.rgb(E.BLOND)[:3] else apart(c, [v for k, v in new.items() if k != c])
    im.putdata([new[c] for c in im.get_flattened_data()])
    return im


def name(slug, tone):
    title = E.title(slug)
    if title.endswith(' Emoji'): title = title[:-len(' Emoji')]         # with a tone it is no other theme's name
    return f"{title}{',' if ':' in title else ':'} {'-'.join(w.capitalize() for w in tone.split('-'))} Skin"


def level_id(slug, tone):
    """emoji-thumbs-up-t1 (light) … -t5 (dark): a level id and its difficulty (-very-easy) must fit in 64 characters."""
    return f"emoji-{slug.replace('_', '-')}-t{list(TONES).index(tone) + 1}"


def ids():
    """(id, name, base id, tone) of every picture, in draw_emojis.py's order, each emoji's tones from light to dark."""
    for slug, draw in E.SPEC:
        if not has_tones(slug, draw): continue
        for tone in TONES: yield level_id(slug, tone), name(slug, tone), 'emoji-' + slug.replace('_', '-'), tone


if __name__ == '__main__':
    out, only = sys.argv[1], {a.replace('-', '_') for a in sys.argv[2:]}
    os.makedirs(out, exist_ok=True)
    close, n = [], 0
    for slug, draw in E.SPEC:
        if only and slug not in only or not has_tones(slug, draw): continue
        for tone, colours in TONES.items():
            im = in_tone(slug, draw, colours)
            cols = list(set(im.get_flattened_data()))
            d, a, b = min((distance(a, b), a, b) for a, b in itertools.combinations(cols, 2))
            level = level_id(slug, tone)
            if d < E.MIN_DISTANCE: close.append(f'{level}: #%02x%02x%02x and #%02x%02x%02x are {d:.0f} apart' % (a + b))
            im.save(os.path.join(out, level + '.png'))
            print(f'{level}: {name(slug, tone)}, {len(cols)} colours, nearest pair {d:.0f}')
            n += 1
    if close: sys.exit('colours too close: ' + '; '.join(close))
    assert only or n == 329 * 5, n

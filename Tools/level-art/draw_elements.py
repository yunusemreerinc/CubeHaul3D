"""Draws the Elements theme's levels (LevelSources/elements): the 118 elements of the periodic table, one level each.

Each level is an element's square as a periodic table shows it: a 40 x 40 board, a dark background (palette color 0),
the square in its group's color with a darker one-cube rim, the atomic number small in its top left corner and the
symbol large in the middle, both in the background's ink. The symbol's letters are 5 x 7 glyphs drawn three cubes to
a glyph pixel: the capitals are the letter levels' (Tools/level-art/draw_letters.py, cube-hunt's design), the small
letters are drawn here in the same style; the atomic number is a 3 x 5 digit font. Colors by group: alkali metals,
alkaline earth metals, transition metals, post-transition metals, metalloids, other nonmetals, halogens, noble gases,
lanthanides and actinides.

    python3 Tools/level-art/draw_elements.py LevelSources/elements

Writes element-<symbol>.png for each and prints one line per element (number, symbol, name, group). Needs Pillow.
"""
import ast, os, sys
from PIL import Image

HERE = os.path.dirname(os.path.abspath(__file__))

ELEMENTS = """H Hydrogen nonmetal|He Helium noble|Li Lithium alkali|Be Beryllium alkaline|B Boron metalloid|C Carbon nonmetal
N Nitrogen nonmetal|O Oxygen nonmetal|F Fluorine halogen|Ne Neon noble|Na Sodium alkali|Mg Magnesium alkaline
Al Aluminium post|Si Silicon metalloid|P Phosphorus nonmetal|S Sulfur nonmetal|Cl Chlorine halogen|Ar Argon noble
K Potassium alkali|Ca Calcium alkaline|Sc Scandium transition|Ti Titanium transition|V Vanadium transition
Cr Chromium transition|Mn Manganese transition|Fe Iron transition|Co Cobalt transition|Ni Nickel transition
Cu Copper transition|Zn Zinc transition|Ga Gallium post|Ge Germanium metalloid|As Arsenic metalloid|Se Selenium nonmetal
Br Bromine halogen|Kr Krypton noble|Rb Rubidium alkali|Sr Strontium alkaline|Y Yttrium transition|Zr Zirconium transition
Nb Niobium transition|Mo Molybdenum transition|Tc Technetium transition|Ru Ruthenium transition|Rh Rhodium transition
Pd Palladium transition|Ag Silver transition|Cd Cadmium transition|In Indium post|Sn Tin post|Sb Antimony metalloid
Te Tellurium metalloid|I Iodine halogen|Xe Xenon noble|Cs Caesium alkali|Ba Barium alkaline|La Lanthanum lanthanide
Ce Cerium lanthanide|Pr Praseodymium lanthanide|Nd Neodymium lanthanide|Pm Promethium lanthanide|Sm Samarium lanthanide
Eu Europium lanthanide|Gd Gadolinium lanthanide|Tb Terbium lanthanide|Dy Dysprosium lanthanide|Ho Holmium lanthanide
Er Erbium lanthanide|Tm Thulium lanthanide|Yb Ytterbium lanthanide|Lu Lutetium lanthanide|Hf Hafnium transition
Ta Tantalum transition|W Tungsten transition|Re Rhenium transition|Os Osmium transition|Ir Iridium transition
Pt Platinum transition|Au Gold transition|Hg Mercury transition|Tl Thallium post|Pb Lead post|Bi Bismuth post
Po Polonium post|At Astatine halogen|Rn Radon noble|Fr Francium alkali|Ra Radium alkaline|Ac Actinium actinide
Th Thorium actinide|Pa Protactinium actinide|U Uranium actinide|Np Neptunium actinide|Pu Plutonium actinide
Am Americium actinide|Cm Curium actinide|Bk Berkelium actinide|Cf Californium actinide|Es Einsteinium actinide
Fm Fermium actinide|Md Mendelevium actinide|No Nobelium actinide|Lr Lawrencium actinide|Rf Rutherfordium transition
Db Dubnium transition|Sg Seaborgium transition|Bh Bohrium transition|Hs Hassium transition|Mt Meitnerium transition
Ds Darmstadtium transition|Rg Roentgenium transition|Cn Copernicium transition|Nh Nihonium post|Fl Flerovium post
Mc Moscovium post|Lv Livermorium post|Ts Tennessine halogen|Og Oganesson noble"""
TABLE = [tuple(e.split()) for e in ELEMENTS.replace('\n', '|').split('|')]

GROUPS = {  # fill, rim
    'alkali': ('#ff6b6b', '#c94a4a'), 'alkaline': ('#ffa94d', '#c9792b'), 'transition': ('#ffd43b', '#c9a21b'),
    'post': ('#8ce99a', '#4fb361'), 'metalloid': ('#63e6be', '#2fae88'), 'nonmetal': ('#74c0fc', '#3e8ccc'),
    'halogen': ('#b197fc', '#7e63cc'), 'noble': ('#f783ac', '#c4507b'), 'lanthanide': ('#e599f7', '#b166c6'),
    'actinide': ('#ffa8a8', '#cc7070'),
}
INK = '#1d2333'


def capitals():
    """The letter levels' 5 x 7 capitals, read from draw_letters.py (its LETTERS list), so both stay one design."""
    tree = ast.parse(open(os.path.join(HERE, 'draw_letters.py')).read())
    for node in tree.body:
        if isinstance(node, ast.Assign) and getattr(node.targets[0], 'id', None) == 'LETTERS':
            return dict(ast.literal_eval(node.value))
    raise SystemExit('no LETTERS in draw_letters.py')


SMALL = {
    'a': [".....", ".....", ".###.", "....#", ".####", "#...#", ".####"],
    'b': ["#....", "#....", "####.", "#...#", "#...#", "#...#", "####."],
    'c': [".....", ".....", ".####", "#....", "#....", "#....", ".####"],
    'd': ["....#", "....#", ".####", "#...#", "#...#", "#...#", ".####"],
    'e': [".....", ".....", ".###.", "#...#", "#####", "#....", ".###."],
    'f': ["..##.", ".#...", ".#...", "####.", ".#...", ".#...", ".#..."],
    'g': [".....", ".####", "#...#", "#...#", ".####", "....#", ".###."],
    'h': ["#....", "#....", "####.", "#...#", "#...#", "#...#", "#...#"],
    'i': ["..#..", ".....", ".##..", "..#..", "..#..", "..#..", ".###."],
    'k': ["#....", "#....", "#..#.", "#.#..", "##...", "#.#..", "#..#."],
    'l': [".##..", "..#..", "..#..", "..#..", "..#..", "..#..", ".###."],
    'm': [".....", ".....", "##.#.", "#.#.#", "#.#.#", "#.#.#", "#.#.#"],
    'n': [".....", ".....", "####.", "#...#", "#...#", "#...#", "#...#"],
    'o': [".....", ".....", ".###.", "#...#", "#...#", "#...#", ".###."],
    'p': [".....", "####.", "#...#", "#...#", "####.", "#....", "#...."],
    'r': [".....", ".....", "#.##.", "##..#", "#....", "#....", "#...."],
    's': [".....", ".....", ".####", "#....", ".###.", "....#", "####."],
    't': [".#...", ".#...", "####.", ".#...", ".#...", ".#..#", "..##."],
    'u': [".....", ".....", "#...#", "#...#", "#...#", "#..##", ".##.#"],
    'v': [".....", ".....", "#...#", "#...#", "#...#", ".#.#.", "..#.."],
    'y': [".....", "#...#", "#...#", "#...#", ".####", "....#", ".###."],
}

DIGITS = ["###|#.#|#.#|#.#|###", ".#.|##.|.#.|.#.|###", "###|..#|###|#..|###", "###|..#|###|..#|###",
          "#.#|#.#|###|..#|..#", "###|#..|###|..#|###", "###|#..|###|#.#|###", "###|..#|..#|..#|..#",
          "###|#.#|###|#.#|###", "###|#.#|###|..#|###"]

W = H = 40
SCALE = 3


def rgb(h): return tuple(int(h[i:i + 2], 16) for i in (1, 3, 5)) + (255,)


def draw(number, symbol, group, caps):
    fill, rim = GROUPS[group]
    im = Image.new('RGBA', (W, H), rgb(INK))
    for y in range(3, 37):
        for x in range(3, 37):
            im.putpixel((x, y), rgb(rim if x in (3, 36) or y in (3, 36) else fill))
    # The atomic number, top left.
    x = 6
    for ch in str(number):
        for r, row in enumerate(DIGITS[int(ch)].split('|')):
            for c, p in enumerate(row):
                if p == '#': im.putpixel((x + c, 6 + r), rgb(INK))
        x += 4
    # The symbol, centered, its glyph pixels 3 x 3 cubes, two cubes between letters.
    glyphs = [caps[symbol[0]]] + [SMALL[ch] for ch in symbol[1:]]
    width = len(glyphs) * 5 * SCALE + (len(glyphs) - 1) * 2
    x0 = (W - width) // 2
    for g in glyphs:
        for r, row in enumerate(g):
            for c, p in enumerate(row):
                if p != '#': continue
                for dy in range(SCALE):
                    for dx in range(SCALE):
                        im.putpixel((x0 + c * SCALE + dx, 13 + r * SCALE + dy), rgb(INK))
        x0 += 5 * SCALE + 2
    return im


if __name__ == '__main__':
    assert len(TABLE) == 118, len(TABLE)
    assert len({s for s, _, _ in TABLE}) == 118
    caps = capitals()
    out = sys.argv[1]
    os.makedirs(out, exist_ok=True)
    for n, (symbol, name, group) in enumerate(TABLE, 1):
        draw(n, symbol, group, caps).save(os.path.join(out, f'element-{symbol.lower()}.png'))
        print(f'{n}\t{symbol}\t{name}\t{group}')

"""Draws one sheet per theme (docs/theme-sheets): every level of the game's themes and of the shelf's, in play order,
each drawn cube by cube from its level file (the plain picture, no difficulty), plus 00-butun-temalar.png with one
cover per theme. The sheets are not checked by any test; draw them again after a theme is added, moved or shelved:

    python3 Tools/level-art/draw_theme_sheets.py

Needs Pillow. Uses the Inter font when it is installed, else DejaVu Sans, else Pillow's own.
"""
import glob, json, math, os, sys
from PIL import Image, ImageDraw, ImageFont

ROOT = os.path.abspath(os.path.join(os.path.dirname(__file__), '..', '..'))
OUT = sys.argv[1] if len(sys.argv) > 1 else os.path.join(ROOT, 'docs', 'theme-sheets')
os.makedirs(OUT, exist_ok=True)
for old in glob.glob(os.path.join(OUT, '*.png')): os.remove(old)
BG, PANEL, TXT, DIM = (35, 44, 61), (46, 57, 78), (240, 242, 247), (160, 170, 190)
FONTS = {w: ['/usr/share/fonts/opentype/inter/Inter-' + w + '.otf', 'Inter-' + w + '.otf',
             '/usr/share/fonts/truetype/dejavu/DejaVuSans' + ('' if w == 'Regular' else '-Bold') + '.ttf',
             'DejaVuSans' + ('' if w == 'Regular' else '-Bold') + '.ttf'] for w in ('Bold', 'Regular', 'SemiBold')}


def font(w, s):
    for f in FONTS[w]:
        try: return ImageFont.truetype(f, s)
        except OSError: pass
    return ImageFont.load_default()



TITLE, SUB, LBL, NUM = font('Bold', 44), font('Regular', 22), font('SemiBold', 18), font('Bold', 15)


def hexrgb(h): return tuple(int(h[i:i + 2], 16) for i in (1, 3, 5))


def levels(folder):
    out = {}
    for f in glob.glob(os.path.join(ROOT, folder, '*.level.json')):
        d = json.load(open(f))
        out[d['levelId']] = d
    return out


def board(d, color, cell):
    p = d['picture']; w, h = p['width'], p['height']
    pal = [hexrgb(c) for c in p['palette']]
    im = Image.new('RGB', (w * cell, h * cell), color)
    dr = ImageDraw.Draw(im)
    for i, c in enumerate(p['cells']):
        if c < 0: continue
        x, y = (i % w) * cell, (i // w) * cell
        r, g, b = pal[c]
        dr.rectangle((x, y, x + cell - 1, y + cell - 1), fill=(r, g, b))
        if cell >= 4:  # a cube edge so it reads as cubes
            dr.line((x, y + cell - 1, x + cell - 1, y + cell - 1), fill=(int(r * .78), int(g * .78), int(b * .78)))
            dr.line((x + cell - 1, y, x + cell - 1, y + cell - 1), fill=(int(r * .78), int(g * .78), int(b * .78)))
    return im


def sheet(theme, lv, where, index, total):
    ids = theme['levels']; vis = theme['visual']
    n = len(ids); cols = 6 if n > 12 else (4 if n <= 8 else 6)
    if n > 40: cols = 10
    if n > 2000: cols = 20                                              # the Emojis: wide, or the sheet is too tall to open
    tile, pad, lab = (220 if cols <= 6 else 170), 18, 44
    rows = math.ceil(n / cols)
    W = cols * (tile + pad) + pad
    head = 120
    H = head + rows * (tile + lab + pad) + pad
    im = Image.new('RGB', (W, H), BG); dr = ImageDraw.Draw(im)
    card = hexrgb(vis['cardColor'])
    dr.rectangle((0, 0, W, 10), fill=card)
    dr.text((pad, 26), theme['name'], font=TITLE, fill=TXT)
    tw = dr.textlength(theme['name'], font=TITLE)
    tag = 'OYUNDA' if where == 'game' else 'RAFTA'
    tc = (76, 185, 99) if where == 'game' else (232, 162, 60)
    bx = pad + tw + 20
    dr.rounded_rectangle((bx, 38, bx + dr.textlength(tag, font=NUM) + 20, 66), 8, fill=tc)
    dr.text((bx + 10, 43), tag, font=NUM, fill=(255, 255, 255))
    dr.text((pad, 82), f'Tema {index}/{total} · {n} bölüm · themeId: {theme["themeId"]}', font=SUB, fill=DIM)
    boardc = hexrgb(vis['boardColor'])
    for k, lid in enumerate(ids):
        d = lv[lid]
        x0 = pad + (k % cols) * (tile + pad); y0 = head + (k // cols) * (tile + lab + pad)
        dr.rounded_rectangle((x0, y0, x0 + tile, y0 + tile + lab), 10, fill=PANEL)
        p = d['picture']; inner = tile - 16
        cell = max(1, inner // max(p['width'], p['height']))
        b = board(d, boardc, cell)
        im.paste(b, (x0 + (tile - b.width) // 2, y0 + 8 + (inner - b.height) // 2))
        num = f'{k + 1}.'
        dr.text((x0 + 10, y0 + tile + 10), num, font=NUM, fill=DIM)
        name = d['name']; maxw = tile - 20 - dr.textlength(num + ' ', font=NUM)
        while dr.textlength(name, font=LBL) > maxw and len(name) > 3: name = name[:-2] + '…'
        dr.text((x0 + 12 + dr.textlength(num + ' ', font=NUM), y0 + tile + 8), name, font=LBL, fill=TXT)
    return im


game = json.load(open(os.path.join(ROOT, 'Assets/_CubeHaul/Levels/themes.json')))['themes']
shelf = json.load(open(os.path.join(ROOT, 'LevelShelf/themes.json')))['themes']
lv = {**levels('Assets/_CubeHaul/Levels/Content'), **levels('LevelShelf/Content')}
allt = [(t, 'game') for t in game] + [(t, 'shelf') for t in shelf]
covers = []
for i, (t, where) in enumerate(allt, 1):
    im = sheet(t, lv, where, i, len(allt))
    name = f'{i:02d}-{"oyun" if where == "game" else "raf"}-{t["themeId"]}.png'
    im.save(os.path.join(OUT, name), optimize=True)
    covers.append((t, where))
    print(name, im.size, len(t['levels']))

# overview: one cover per theme
cols, tile, pad, lab = 7, 200, 18, 62
rows = math.ceil(len(allt) / cols)
W = cols * (tile + pad) + pad; H = 130 + rows * (tile + lab + pad) + pad
im = Image.new('RGB', (W, H), BG); dr = ImageDraw.Draw(im)
ng = sum(len(t['levels']) for t in game); ns = sum(len(t['levels']) for t in shelf)
dr.text((pad, 24), 'CubeHaul3D · Bütün temalar', font=TITLE, fill=TXT)
dr.text((pad, 84), f'Oyunda {len(game)} tema / {ng} bölüm · Rafta {len(shelf)} tema / {ns} bölüm · Toplam {ng + ns}',
        font=SUB, fill=DIM)
for k, (t, where) in enumerate(allt):
    x0 = pad + (k % cols) * (tile + pad); y0 = 130 + (k // cols) * (tile + lab + pad)
    card = hexrgb(t['visual']['cardColor'])
    dr.rounded_rectangle((x0, y0, x0 + tile, y0 + tile + lab), 10, fill=PANEL)
    dr.rounded_rectangle((x0, y0, x0 + tile, y0 + 8), 4, fill=card)
    d = lv[t['visual'].get('cover') or t['levels'][0]] if (t['visual'].get('cover') in lv) else lv[t['levels'][0]]
    p = d['picture']; inner = tile - 24; cell = max(1, inner // max(p['width'], p['height']))
    b = board(d, hexrgb(t['visual']['boardColor']), cell)
    im.paste(b, (x0 + (tile - b.width) // 2, y0 + 14 + (inner - b.height) // 2))
    dr.text((x0 + 10, y0 + tile + 4), f'{k + 1}. {t["name"]}', font=LBL, fill=TXT)
    tag = 'OYUNDA' if where == 'game' else 'RAFTA'
    dr.text((x0 + 10, y0 + tile + 30), f'{tag} · {len(t["levels"])} bölüm', font=NUM,
            fill=(76, 185, 99) if where == 'game' else (232, 162, 60))
im.save(os.path.join(OUT, '00-butun-temalar.png'), optimize=True)
print('overview', im.size)

# README.md: the sheets in order, for browsing on GitHub
md = ['# Tema sayfaları', '',
      f'Her temanın bütün bölümleri, oyundaki sırasıyla: oyunda {len(game)} tema / {ng} bölüm, rafta {len(shelf)} tema / '
      f'{ns} bölüm, toplam {ng + ns}. Resimler bölüm dosyalarından küp küp çiziliyor (zorluksuz hali); bir bölümün beş '
      'zorluğu `docs/levels` ve `LevelShelf/docs/levels` klasörlerinde.', '',
      'Yeniden çizmek için (tema eklenince, taşınınca ya da rafa kaldırılınca):', '', '```bash',
      'python3 Tools/level-art/draw_theme_sheets.py', '```', '', '![Bütün temalar](00-butun-temalar.png)', '']
for i, (t, where) in enumerate(allt, 1):
    name = f'{i:02d}-{"oyun" if where == "game" else "raf"}-{t["themeId"]}.png'
    md += [f'## {i}. {t["name"]} ({"oyunda" if where == "game" else "rafta"}, {len(t["levels"])} bölüm)', '',
           f'![{t["name"]}]({name})', '']
open(os.path.join(OUT, 'README.md'), 'w').write('\n'.join(md))

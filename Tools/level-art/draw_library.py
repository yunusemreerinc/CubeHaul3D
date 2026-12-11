"""Draws the Library theme's levels (LevelSources/library), one pixel per cube.

Twenty-four things of a library, each on a 48 x 36 board over a pale sage green: bookshelf, bookends, library card,
book drop, quill and inkwell, atlas, date stamp, book cart, dictionary, reading chair, comic book, study carrel, quiet
sign, circulation desk, barcode scanner, magazine rack, microfilm reader, pop-up book, bookworm, rare book, illuminated
manuscript, bean bag, self-checkout and card catalog. Drawn from simple shapes only (no outside artwork, no publisher's
or library's name, logo or emblem); the levels are played by measured difficulty, not in this order. The books, the open
book, the bookmark, the scroll, the glasses, the newspaper and the card index are emoji levels already, the library a
building, the desk lamp a university thing and the typewriter a retro thing: level names stay unique.

Colours too close together merge into one when a picture is made into a level, so the script stops if any two colours
of a picture are nearer than MIN_DISTANCE (RGB).

    python3 Tools/level-art/draw_library.py LevelSources/library

The pictures are drawn 48 x 36; those whose top row and bottom row are each one colour were then made 48 x 48
by Tools/level-art/pad_to_48x48.py (six rows more above and below): run it again after drawing them.

Needs Pillow.
"""
import itertools, math, os, sys
from PIL import Image, ImageDraw

W, H = 48, 36
MIN_DISTANCE = 40
BG = '#d5e3cf'                                                             # a pale sage green
WOOD, DWOOD, LWOOD = '#a0673a', '#5e3a1e', '#d8a86b'
RED, DRED, ORG, DORG, YEL = '#c0392b', '#7a1f17', '#e9822f', '#a8501a', '#f2c230'
BLUE, LBLUE, NAVY, TEAL = '#2f6db5', '#8fbfe8', '#22325e', '#2a9d8f'
GRN, DGRN, PINK, PURP = '#3f9a52', '#1b4d33', '#ef8fb5', '#7a4fc0'
GREY, DGREY, INK, WHT, CREAM = '#8f98a6', '#4f5664', '#262a33', '#ffffff', '#fbe4a0'
ORDER = ['bookshelf', 'bookends', 'library-card', 'book-drop', 'quill-and-inkwell', 'atlas', 'date-stamp', 'book-cart',
         'dictionary', 'reading-chair', 'comic-book', 'study-carrel', 'quiet-sign', 'circulation-desk', 'barcode-scanner',
         'magazine-rack', 'microfilm-reader', 'pop-up-book', 'bookworm', 'rare-book', 'illuminated-manuscript', 'bean-bag',
         'self-checkout', 'card-catalog']
NAMES = {s: ' '.join(w.capitalize() for w in s.split('-')) for s in ORDER}
NAMES.update({'quill-and-inkwell': 'Quill and Inkwell', 'pop-up-book': 'Pop-Up Book', 'self-checkout': 'Self-Checkout'})


def rgb(h): return tuple(int(h[i:i + 2], 16) for i in (1, 3, 5)) + (255,)


class Pic:
    def __init__(self):
        self.im = Image.new('RGBA', (W, H), rgb(BG))
        self.d = ImageDraw.Draw(self.im)
    def ell(self, box, c): self.d.ellipse(box, fill=rgb(c))
    def ring(self, box, c, w=1): self.d.ellipse(box, outline=rgb(c), width=w)
    def rect(self, box, c): self.d.rectangle(box, fill=rgb(c))
    def frame(self, box, c, w=1): self.d.rectangle(box, outline=rgb(c), width=w)
    def rrect(self, box, r, c): self.d.rounded_rectangle(box, r, fill=rgb(c))
    def poly(self, pts, c): self.d.polygon(pts, fill=rgb(c))
    def line(self, pts, c, w=1): self.d.line(pts, fill=rgb(c), width=w)
    def arc(self, box, a, b, c, w=1): self.d.arc(box, a, b, fill=rgb(c), width=w)
    def dot(self, x, y, c): self.d.point((x, y), fill=rgb(c))
    def circle(self, x, y, r, c): self.ell((x - r, y - r, x + r, y + r), c)


def books(p, x0, x1, base, colours, tall=8):                                # a row of upright books standing on base
    x, k = x0, 0
    while x + 2 <= x1:
        w = 2 + (k % 3 == 1)
        h = tall - (k * 5) % 4
        p.rect((x, base - h, min(x + w - 1, x1), base), colours[k % len(colours)])
        x += w + 1 if k % 4 == 3 else w
        k += 1


def bookshelf(p):
    p.rect((6, 1, 41, 35), WOOD); p.rect((8, 3, 39, 33), DWOOD)            # the case and its back
    for y in (12, 23): p.rect((8, y, 39, y + 1), WOOD)                     # two shelves
    books(p, 9, 38, 11, [RED, BLUE, YEL])
    books(p, 9, 34, 22, [BLUE, YEL, RED])
    books(p, 13, 38, 33, [YEL, RED, BLUE])


def bookends(p):
    p.rect((0, 28, 47, 35), WOOD)                                          # the table
    p.rect((7, 10, 11, 27), DGREY); p.rect((7, 24, 17, 27), DGREY)         # the left bookend
    p.rect((36, 10, 40, 27), DGREY); p.rect((30, 24, 40, 27), DGREY)       # the right one
    books(p, 12, 35, 23, [RED, BLUE, GRN], tall=13)


def library_card(p):
    p.rrect((5, 6, 42, 30), 2, WHT)                                        # the card
    p.rrect((5, 6, 42, 12), 2, GRN); p.rect((5, 10, 42, 12), GRN)          # its band
    for y in (15, 18, 21): p.line([(8, y), (30 - (y % 4) * 3, y)], GREY)   # name, number, valid until
    for x in (8, 9, 11, 14, 15, 17, 19, 20, 23, 25, 26, 28): p.line([(x, 24), (x, 28)], INK)  # the barcode
    p.rect((33, 15, 39, 21), GREY)                                         # the photo square, blank


def book_drop(p):
    p.rrect((12, 4, 35, 28), 4, BLUE)                                      # the return box
    p.rect((16, 9, 31, 11), INK)                                           # its slot
    p.rect((20, 4, 27, 10), RED)                                           # a book going in
    p.rect((19, 15, 28, 22), WHT); p.line([(23, 15), (23, 22)], BLUE)      # an open-book sign on the front
    p.rect((14, 28, 16, 34), DGREY); p.rect((31, 28, 33, 34), DGREY)       # the legs


def quill_and_inkwell(p):
    p.poly([(2, 30), (44, 26), (46, 34), (4, 35)], CREAM)                  # a sheet of paper
    p.rect((8, 18, 21, 30), INK); p.rect((11, 14, 18, 18), INK)            # the inkwell
    p.rect((10, 13, 19, 14), GREY)                                         # its rim
    p.poly([(15, 14), (36, 0), (41, 2), (38, 7), (17, 15)], WHT)           # the feather
    p.line([(15, 14), (40, 1)], GREY)                                      # its shaft
    p.line([(26, 31), (40, 29)], BLUE); p.line([(28, 33), (37, 32)], BLUE)  # a line written


def atlas(p):
    p.rect((3, 5, 44, 32), RED)                                            # the cover
    p.rect((5, 6, 23, 30), CREAM); p.rect((24, 6, 42, 30), CREAM)          # the pages
    p.rect((7, 9, 21, 27), LBLUE); p.rect((26, 9, 40, 27), LBLUE)          # the sea
    p.poly([(9, 11), (16, 10), (18, 15), (13, 20), (10, 17)], GRN)         # lands
    p.poly([(12, 21), (16, 22), (15, 26), (12, 25)], GRN)
    p.poly([(28, 12), (36, 11), (38, 14), (33, 17), (29, 16)], GRN)
    p.poly([(31, 19), (37, 19), (35, 25), (32, 24)], GRN)
    p.line([(23, 6), (23, 30)], RED)                                       # the fold


def date_stamp(p):
    p.rect((4, 28, 43, 33), WHT)                                           # a card being stamped
    p.rect((30, 29, 41, 32), RED)                                          # the date, stamped
    p.rect((4, 18, 22, 26), DGREY); p.rect((6, 19, 20, 22), RED)           # the ink pad
    p.ell((28, 2, 38, 10), WOOD); p.rect((31, 9, 35, 18), WOOD)            # the stamp's handle
    p.rect((27, 18, 39, 23), DGREY); p.rect((28, 23, 38, 25), RED)         # its foot and inked dates


def book_cart(p):
    p.rect((6, 7, 41, 9), DGREY); p.rect((6, 19, 41, 21), DGREY)           # two shelves
    p.rect((6, 7, 8, 30), DGREY); p.rect((39, 7, 41, 30), DGREY)           # the sides
    p.rect((6, 29, 41, 30), DGREY)
    books(p, 10, 38, 18, [RED, BLUE, YEL], tall=10)
    books(p, 10, 34, 28, [YEL, RED, BLUE], tall=7)
    for x in (9, 38): p.circle(x, 33, 2, INK)                              # the wheels


def dictionary(p):
    p.rect((9, 3, 34, 33), BLUE)                                           # the front cover
    p.rect((34, 4, 40, 33), CREAM)                                         # the thick page edge
    for y in (7, 12, 17, 22, 27): p.ell((36, y, 41, y + 3), INK)           # the thumb index
    p.rect((9, 3, 11, 33), NAVY)                                           # the spine side
    p.rect((15, 9, 29, 11), YEL); p.rect((17, 14, 27, 15), YEL)            # the gold title
    p.rect((14, 27, 30, 28), YEL)


def reading_chair(p):
    p.rrect((8, 2, 39, 22), 5, GRN)                                        # the back
    p.rrect((4, 14, 13, 30), 3, DGRN); p.rrect((34, 14, 43, 30), 3, DGRN)  # the arms
    p.rect((13, 20, 34, 28), GRN)                                          # the seat
    p.rect((7, 30, 9, 34), DWOOD); p.rect((38, 30, 40, 34), DWOOD)         # the legs
    p.rect((17, 19, 30, 22), RED); p.line([(23, 19), (23, 22)], DGRN)      # a book left open


def comic_book(p):
    p.rect((9, 1, 38, 34), INK)                                            # the cover's frame
    p.rect((11, 3, 36, 9), RED)                                            # the title band
    p.rect((11, 11, 23, 21), LBLUE); p.rect((25, 11, 36, 21), YEL)         # the panels
    p.rect((11, 23, 36, 32), LBLUE)
    p.poly([(23, 23), (26, 26), (30, 23), (29, 27), (34, 28), (29, 29), (30, 32), (26, 30), (22, 32), (23, 29),
            (17, 28), (22, 27)], YEL)                                      # a burst
    p.rect((14, 5, 33, 7), WHT)                                            # the title
    p.ell((14, 13, 20, 19), WHT); p.ell((28, 13, 34, 19), WHT)             # two speech bubbles


def study_carrel(p):
    p.rect((4, 4, 7, 26), LWOOD); p.rect((40, 4, 43, 26), LWOOD)           # the side partitions
    p.rect((7, 4, 40, 7), LWOOD)                                           # the shelf
    p.rect((7, 8, 40, 20), DWOOD)                                          # the back panel
    p.rect((4, 20, 43, 23), WOOD)                                          # the desk
    p.rect((6, 23, 8, 34), WOOD); p.rect((39, 23, 41, 34), WOOD)           # its legs
    p.rect((14, 16, 32, 20), WHT); p.line([(23, 16), (23, 20)], LWOOD)     # an open book
    books(p, 26, 38, 7, [WHT, WOOD], tall=3)


def quiet_sign(p):
    p.rect((22, 28, 25, 34), DGREY); p.rect((16, 33, 31, 35), DGREY)       # the stand
    p.rrect((7, 2, 40, 29), 3, WHT)                                        # the sign
    p.rrect((14, 8, 33, 20), 4, GREY); p.poly([(17, 19), (16, 25), (22, 19)], GREY)  # a speech bubble
    p.ring((12, 4, 35, 27), RED, 2)                                        # crossed out
    p.line([(15, 7), (32, 24)], RED, 2)


def circulation_desk(p):
    p.rect((1, 20, 46, 35), WOOD); p.rect((0, 17, 47, 20), DWOOD)          # the counter and its top
    for x in (12, 24, 36): p.line([(x, 21), (x, 35)], DWOOD)               # its panels
    p.rect((26, 3, 41, 13), DGREY); p.rect((28, 5, 39, 11), LBLUE)         # the computer
    p.rect((32, 13, 35, 16), DGREY); p.rect((28, 16, 39, 16), DGREY)
    p.rect((5, 13, 17, 16), RED); p.rect((6, 9, 16, 12), DWOOD)            # returned books
    p.rect((7, 6, 15, 8), RED)


def barcode_scanner(p):
    p.rect((26, 22, 45, 33), BLUE); p.rect((28, 22, 45, 24), WHT)          # a book lying down, its pages
    p.rect((32, 26, 42, 31), WHT)                                          # the barcode label
    for x in (33, 34, 36, 38, 39, 41): p.line([(x, 27), (x, 30)], INK)
    p.poly([(3, 4), (20, 2), (22, 10), (5, 12)], DGREY)                    # the scanner's head
    p.poly([(9, 11), (15, 10), (13, 26), (8, 26)], DGREY)                  # its handle
    p.rect((11, 14, 13, 17), INK)                                          # the trigger
    p.poly([(20, 4), (21, 9), (37, 28), (36, 27)], RED)                    # the beam


def magazine_rack(p):
    p.rect((5, 3, 7, 34), DWOOD); p.rect((40, 3, 42, 34), DWOOD)           # the frame
    for k, (y, cs) in enumerate(((4, (PINK, LBLUE, YEL)), (14, (YEL, PINK, LBLUE)), (24, (LBLUE, YEL, PINK)))):
        p.poly([(7, y + 9), (40, y + 9), (40, y + 10), (7, y + 10)], WOOD)  # the slanted ledge
        for j, c in enumerate(cs):
            x = 9 + j * 11
            p.rect((x, y, x + 8, y + 8), c)                                # a magazine
            p.rect((x + 1, y + 1, x + 7, y + 2), WOOD if c != YEL else PINK)  # its title


def microfilm_reader(p):
    p.rect((8, 2, 39, 24), GREY)                                           # the hood
    p.rect((11, 4, 36, 20), TEAL)                                          # the screen
    for y in (7, 10, 13, 16): p.line([(14, y), (33 - (y % 3) * 2, y)], WHT)  # the film's page
    p.rect((4, 24, 43, 31), DGREY)                                         # the base
    for x in (13, 34): p.circle(x, 27, 3, INK)                             # the reels
    p.rect((17, 26, 30, 28), INK)                                          # the film
    p.rect((6, 31, 10, 34), DGREY); p.rect((37, 31, 41, 34), DGREY)        # the feet


def pop_up_book(p):
    p.rect((1, 27, 46, 35), RED)                                           # the open covers
    p.rect((3, 25, 22, 32), WHT); p.rect((25, 25, 44, 32), WHT)            # the pages
    p.rect((14, 12, 31, 26), YEL)                                          # a little house standing up
    p.poly([(12, 13), (22, 3), (33, 13)], RED)                             # its roof
    p.rect((20, 18, 24, 26), WOOD)                                         # the door
    p.rect((26, 16, 29, 19), WHT)                                          # a window
    p.poly([(35, 25), (39, 10), (43, 25)], GRN); p.rect((38, 25, 40, 27), WOOD)  # a tree
    p.poly([(4, 25), (8, 13), (12, 25)], GRN); p.rect((7, 25, 9, 27), WOOD)


def bookworm(p):
    p.rect((4, 20, 40, 33), GRN)                                           # a book lying down
    p.rect((6, 20, 40, 24), CREAM)                                         # its pages
    p.rect((4, 20, 6, 33), DGRN)                                           # its spine
    p.ell((20, 19, 28, 25), DGRN)                                          # the hole in it
    for k, (x, y) in enumerate(((24, 17), (26, 13), (29, 10), (33, 9))):  # the worm coming out
        p.circle(x, y, 3, PINK)
    p.circle(37, 8, 4, PINK)                                               # its head
    p.dot(38, 7, DGRN); p.dot(39, 7, DGRN)                                   # its eye
    p.line([(37, 11), (40, 10)], DGRN)                                     # its smile


def rare_book(p):
    p.rect((10, 26, 37, 35), WOOD); p.rect((8, 24, 39, 26), DWOOD)         # the pedestal
    p.rect((10, 3, 37, 23), LBLUE)                                         # the glass case
    p.frame((10, 3, 37, 23), DWOOD)
    p.rect((16, 11, 31, 22), NAVY)                                         # the old book
    for (x, y) in ((16, 11), (29, 11), (16, 20), (29, 20)): p.rect((x, y, x + 2, y + 2), YEL)  # its gold corners
    p.rect((21, 14, 26, 18), YEL)                                          # its clasp


def illuminated_manuscript(p):
    p.rect((7, 1, 40, 34), CREAM)                                          # the page
    p.frame((8, 2, 39, 33), GRN)                                           # the vine border
    for y in range(4, 33, 4): p.dot(8, y, RED); p.dot(39, y, RED)          # its flowers
    p.rect((11, 5, 21, 15), YEL); p.rect((12, 6, 20, 14), RED)             # the great initial
    p.rect((14, 8, 15, 12), YEL); p.rect((14, 8, 18, 9), YEL); p.rect((14, 10, 17, 10), YEL)  # an F in gold
    for y in range(6, 15, 3): p.line([(24, y), (36, y)], INK)              # the text beside it
    for y in range(18, 31, 3): p.line([(11, y), (36 - (y % 2) * 4, y)], INK)


def bean_bag(p):
    p.ell((3, 12, 44, 35), ORG)                                            # the bag
    p.ell((8, 4, 38, 26), ORG)                                             # its top, slumped
    p.ell((12, 16, 34, 30), DORG)                                          # the dent of a seat
    p.poly([(14, 21), (23, 18), (23, 26), (15, 28)], WHT); p.poly([(32, 21), (23, 18), (23, 26), (31, 28)], WHT)  # a book
    p.line([(23, 18), (23, 26)], BLUE); p.line([(14, 21), (15, 28)], BLUE); p.line([(32, 21), (31, 28)], BLUE)


def self_checkout(p):
    p.rect((13, 18, 34, 34), DGREY)                                        # the stand
    p.rect((10, 2, 37, 18), DGREY); p.rect((12, 4, 35, 15), LBLUE)           # the screen
    p.rrect((16, 9, 31, 13), 1, GRN)                                       # its button
    p.rect((16, 5, 31, 6), WHT)                                            # its message
    p.rect((8, 19, 39, 22), INK)                                          # the pad books go on
    p.rect((20, 19, 27, 20), GRN)                                          # the reader's light


def card_catalog(p):
    p.rect((5, 2, 42, 30), WOOD)                                           # the cabinet
    for x in range(5, 43, 6): p.line([(x, 2), (x, 30)], DWOOD)             # its drawers
    for y in range(2, 31, 7): p.line([(5, y), (42, y)], DWOOD)
    for x in range(8, 42, 6):
        for y in range(4, 30, 7):
            p.rect((x - 1, y, x + 1, y), WHT)                              # the label holders
            p.dot(x, y + 3, YEL)                                           # the brass pulls
    p.rect((7, 30, 9, 35), DWOOD); p.rect((38, 30, 40, 35), DWOOD)         # the legs


DRAW = {s: globals()[s.replace('-', '_')] for s in ORDER}


if __name__ == '__main__':
    out = sys.argv[1]
    os.makedirs(out, exist_ok=True)
    for slug in ORDER:
        p = Pic(); DRAW[slug](p); im = p.im
        cols = sorted({c[:3] for c in im.get_flattened_data()})
        near = min(((math.dist(a, b), a, b) for a, b in itertools.combinations(cols, 2)), default=(999, None, None))
        if near[0] < MIN_DISTANCE: sys.exit(f'{slug}: colours {near[1]} and {near[2]} are only {near[0]:.0f} apart')
        im.convert('RGB').save(os.path.join(out, f'lib-{slug}.png'))
        print(f'lib-{slug}: {NAMES[slug]}, {len(cols)} colours, nearest pair {near[0]:.0f}')

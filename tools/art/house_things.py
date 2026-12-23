"""
The big things in The Empty House's rooms (DarkWorld/Tiles/House/*.png): the furniture of the real room, a good deal
bigger than the player, pushed up against the back. One pixel is one map pixel, like Deltarune's rooms, saved at 2x.

A room keeps to two families of colour: violet for the house, lamplight for what's still awake in it.
Each piece that stands in a room is two pictures side by side: as it is when the real room has one, and only its lines when it
doesn't (there's a space for it, it was never bought).

  python3 tools/art/house_things.py [preview.png]
"""
import os, sys
from darkart import *

K = INK
FLOOR = '#7c5ccb'
V0, V1, V2, V3, V4 = '#d9c8ff', '#a98af2', '#7c5ccb', '#4f3799', '#2b1c5e'      # violet, light to dark
G0, G1, G2 = '#ffe68a', '#ffb13d', '#b5602f'                                     # lamplight
W = '#fff6ff'
LINE, FAINT = '#b79cff', '#4a3a86'                                             # what's only drawn: lines on the black
GHOST = '#a98af2'
OUT = os.path.join(os.path.dirname(__file__), '../../DarkWorld/Tiles/House')


def box(p, x, y, w, h, fill, lit=None, dark=None):
    """A panel with a line round it, lit along the top, dark along the foot."""
    p.rect(x, y, w, h, K)
    p.rect(x + 1, y + 1, w - 2, h - 2, fill)
    if lit:
        p.rect(x + 1, y + 1, w - 2, 1, lit)
    if dark:
        p.rect(x + 1, y + h - 2, w - 2, 1, dark)


def clip(p, *corners):
    """Takes single pixels off, to round things."""
    for x, y in corners:
        p.im.putpixel((x, y), CLEAR)


def rounded(p, x, y, w, h):
    clip(p, (x, y), (x + w - 1, y), (x, y + h - 1), (x + w - 1, y + h - 1))


def bed():
    p = Pix(52, 78)
    # headboard, with the posts carved like the house's roof
    for x in (0, 42):
        box(p, x, 6, 10, 26, V1, V0)
        p.rect(x + 2, 8, 2, 22, V0)
        p.ell(x + 1, 0, 8, 8, K); p.ell(x + 2, 1, 6, 6, G1); p.rect(x + 3, 2, 2, 2, G0)
    p.poly([(9, 14), (25, 3), (26, 3), (42, 14), (42, 30), (9, 30)], K)
    p.poly([(10, 15), (25, 5), (26, 5), (41, 15), (41, 29), (10, 29)], V1)
    p.line([(11, 14), (25, 5)], V0); p.line([(26, 5), (40, 14)], V0)
    p.art(21, 11, ['.kk.kk..', 'kggkggk.', 'kgggggk.', 'kgggggk.', '.kgggk..', '..kgk...', '...k....'], {'k': K, 'g': G1})
    # mattress and quilt
    box(p, 2, 24, 48, 46, V0)
    p.rect(3, 66, 46, 3, V1)
    p.rect(3, 40, 46, 26, V1)
    for i in range(6):
        for j in range(3):
            if (i + j) % 2:
                p.rect(3 + i * 8 - (i > 5), 42 + j * 8, 8 if i < 5 else 6, 8, V0)
    for i, j in ((1, 0), (4, 1), (3, 0)):
        p.art(4 + i * 8, 43 + j * 8, ['aa.aa', 'aaaaa', 'aaaaa', '.aaa.', '..a..'], {'a': G1})
    p.rect(3, 37, 46, 5, W); p.rect(3, 41, 46, 1, V1); p.rect(3, 42, 46, 1, K)
    # pillow, nobody's dented it
    p.rect(13, 24, 26, 11, K); p.rect(14, 25, 24, 9, W); p.rect(14, 32, 24, 2, V0); p.rect(12, 26, 1, 7, K); p.rect(39, 26, 1, 7, K); p.rect(13, 26, 1, 7, W); p.rect(38, 26, 1, 7, V0)
    p.rect(20, 28, 4, 1, V1); p.rect(27, 28, 4, 1, V1); p.rect(24, 30, 3, 1, V1)
    # footboard
    for x in (0, 42):
        box(p, x, 58, 10, 19, V1, V0); p.rect(x + 2, 60, 2, 14, V0)
        rounded(p, x, 58, 10, 19)
    box(p, 9, 62, 34, 13, V1, V0, V2); p.rect(13, 66, 26, 1, V2); p.rect(13, 70, 26, 1, V2)
    return p


def clock():
    """Its clock has gone out. (He's downstairs, being Old Tock.)"""
    p = Pix(38, 104)
    p.poly([(4, 14), (18, 0), (19, 0), (33, 14)], K); p.poly([(7, 13), (18, 2), (19, 2), (30, 13)], V1); p.poly([(11, 13), (18, 6), (19, 6), (26, 13)], V3)
    p.ell(15, 0, 8, 8, K); p.ell(16, 1, 6, 6, G1); p.rect(17, 2, 2, 2, G0)
    box(p, 2, 13, 34, 32, V2, V1, V3)
    p.rect(3, 14, 2, 30, V1)
    p.ell(6, 16, 26, 26, K); p.ell(7, 17, 24, 24, G1); p.ell(8, 17, 21, 21, G0); p.ell(9, 19, 20, 20, G2); p.ell(10, 20, 18, 18, K)
    p.art(15, 25, ['a...a', '.a.a.', '..a..', '.a.a.', 'a...a'], {'a': V3})
    # the case, its door hanging open
    box(p, 6, 44, 26, 46, V2, None, V3); p.rect(7, 45, 2, 44, V1)
    p.rect(10, 48, 18, 38, K)
    p.rect(18, 48, 1, 12, G2); p.rect(17, 60, 3, 2, G1)
    p.rect(12, 80, 8, 4, V4); p.rect(22, 82, 4, 2, V4)
    p.poly([(28, 46), (37, 50), (37, 92), (28, 86)], K); p.poly([(29, 48), (36, 51), (36, 90), (29, 85)], V1); p.poly([(31, 53), (34, 54), (34, 83), (31, 81)], V3)
    p.rect(34, 68, 2, 3, G1)
    box(p, 2, 89, 32, 14, V2, V1, V3); p.rect(5, 93, 26, 6, V3); p.rect(6, 94, 24, 4, V2)
    return p


def bookcase():
    p = Pix(50, 74)
    p.poly([(1, 10), (10, 2), (40, 2), (49, 10)], K); p.poly([(4, 9), (11, 3), (39, 3), (46, 9)], V1)
    box(p, 0, 8, 50, 66, V2, V1, V3)
    p.rect(1, 9, 2, 63, V1)
    tall = [[(4, 13, 'v'), (4, 11, 'g'), (5, 13, 'w'), (3, 12, 'v'), (5, 10, 'd'), (4, 13, 'g'), (6, 12, 'v'), (4, 9, 'w')],
            [(5, 12, 'd'), (3, 13, 'w'), (4, 13, 'v'), (6, 11, 'v'), (4, 13, 'g')],
            [(4, 11, 'v'), (5, 13, 'v'), (4, 12, 'g'), (4, 9, 'd'), (5, 13, 'w'), (4, 11, 'v'), (3, 13, 'd'), (5, 12, 'g')]]
    tone = {'v': (V1, V0), 'g': (G1, G0), 'w': (V0, W), 'd': (V3, V2)}
    for s, books in enumerate(tall):
        y = 12 + s * 19
        p.rect(4, y, 42, 17, K)
        x = 5
        for w, h, t in books:
            if x + w > 45:
                break
            a, b = tone[t]
            p.rect(x, y + 16 - h, w, h, a); p.rect(x, y + 16 - h, 1, h, b)
            if h > 11:
                p.rect(x, y + 19 - h, w, 1, K)
            x += w + 1
        p.rect(3, y + 16, 44, 1, V1); p.rect(3, y + 17, 44, 1, V3)
    # one that leans, and a skull somebody left on the middle shelf
    y = 31
    p.poly([(30, y + 15), (33, y + 15), (39, y + 5), (36, y + 4)], V1)
    p.rect(3, 69, 44, 3, V3)
    return p


def table():
    """Laid for one."""
    p = Pix(62, 50)
    for x in (6, 48):
        box(p, x, 28, 8, 21, V3, None, V4); p.rect(x + 1, 28, 2, 19, V2)
    box(p, 13, 31, 36, 9, V3, None, V4); p.rect(27, 34, 8, 2, G1)
    box(p, 0, 14, 62, 15, V1, V0); rounded(p, 0, 14, 62, 15)
    p.rect(1, 24, 60, 4, V2); p.rect(1, 23, 60, 1, K)
    # plate, knife and fork, a candle that won't burn down
    p.ell(19, 14, 22, 8, K); p.ell(20, 15, 20, 6, W); p.ell(24, 16, 12, 3, V0)
    p.rect(15, 16, 1, 5, K); p.rect(44, 16, 1, 5, K)
    p.rect(50, 7, 6, 12, K); p.rect(51, 8, 4, 10, V0); p.rect(51, 8, 1, 10, W); p.rect(48, 18, 10, 3, K); p.rect(49, 18, 8, 2, G2)
    p.art(50, 0, ['...k..', '..kgk.', '.kggk.', '.kgwgk', '.kgwgk', '..kgk.', '...k..'], {'k': K, 'g': G1, 'w': G0})
    p.art(4, 6, ['.kkkkk.', 'kvvvvvk', 'kvwvvvk', '.kvvvk.', '..kvk..', '..kvk..', '..kvk..', '.kvvvk.', 'kkkkkkk'], {'k': K, 'v': V0, 'w': W})
    return p


def chest():
    p = Pix(56, 44)
    p.rect(1, 6, 54, 38, K); p.rect(4, 1, 48, 6, K); p.rect(2, 3, 52, 6, K)
    p.rect(5, 2, 46, 5, V1); p.rect(3, 4, 50, 13, V1); p.rect(5, 2, 46, 2, V0)
    p.rect(3, 12, 50, 5, V2); p.rect(2, 18, 52, 24, V2); p.rect(2, 36, 52, 6, V3)
    for y in (25, 32):
        p.rect(2, y, 52, 1, V3)
    p.rect(2, 17, 52, 2, K)
    for x in (2, 47):
        p.rect(x, 5, 7, 37, G1); p.rect(x, 5, 2, 37, G0); p.rect(x + 6, 5, 1, 37, G2); p.rect(x, 17, 7, 2, K)
        for y in (9, 23, 37):
            p.rect(x + 3, y, 2, 2, G2)
    p.rect(9, 17, 38, 1, G2)
    # the lock: it's bigger than your head, and it's looking at you
    p.rect(20, 11, 16, 18, K); p.rect(21, 12, 14, 16, G1); p.rect(21, 12, 14, 2, G0); p.rect(21, 26, 14, 2, G2); rounded(p, 20, 11, 16, 18)
    p.rect(20, 11, 1, 1, K)
    p.ell(25, 15, 6, 6, K); p.rect(27, 20, 2, 5, K); p.rect(26, 16, 2, 2, W)
    # what wouldn't fit
    for x, y in ((38, 40), (43, 39), (46, 41)):
        p.ell(x, y - 2, 6, 5, K); p.rect(x + 1, y - 1, 4, 3, G1); p.rect(x + 1, y - 1, 2, 1, G0)
    return p


def bench():
    """A workbench and the anvil on it: the things every house starts with."""
    p = Pix(66, 46)
    for x in (4, 52):
        box(p, x, 28, 10, 18, V3, None, V4); p.rect(x + 1, 28, 2, 16, V2)
    box(p, 0, 16, 66, 14, V1, V0); rounded(p, 0, 16, 66, 14)
    p.rect(1, 25, 64, 4, V2); p.rect(1, 24, 64, 1, K)
    for x in (12, 39):
        p.rect(x, 19, 6, 1, V2)
    # anvil
    p.art(6, 6, ['.kkkkkkkkkkkkkkkkkkkk..', 'kwwwwwwwwwwwwwwwwwwwwkk', 'kvvvvvvvvvvvvvvvvvvvvvk', '.kkdvvvvvvvvvvvvvvvdkk.', '...kkdvvvvvvvvvvdkkk...', '.....kddvvvvvvdk.......',
                 '......kdvvvvvdk........', '......kdvvvvvdk........', '.....kdvvvvvvvdk.......', '...kkvvvvvvvvvvvkk.....', '..kdvvvvvvvvvvvvvdk....', '..kddddddddddddddddk...', '..kkkkkkkkkkkkkkkkk....'],
          {'k': K, 'w': W, 'v': V2, 'd': V3})
    # hammer
    p.rect(38, 13, 20, 4, K); p.rect(39, 14, 18, 2, G2); p.rect(54, 5, 9, 14, K); p.rect(55, 6, 7, 12, G1); p.rect(55, 6, 7, 2, G0); p.rect(55, 16, 7, 2, G2)
    return p


def pot():
    """A sunflower with nothing to turn to."""
    p = Pix(34, 58)
    p.rect(15, 18, 4, 24, K); p.rect(16, 18, 2, 24, V1)
    p.poly([(17, 34), (28, 25), (32, 27), (26, 35), (18, 38)], K); p.poly([(19, 34), (28, 27), (30, 28), (25, 33)], V1)
    p.poly([(16, 38), (5, 29), (1, 31), (7, 39), (15, 42)], K); p.poly([(14, 38), (5, 31), (3, 32), (8, 37)], V1)
    for x, y in ((12, 0), (21, 3), (24, 11), (19, 18), (9, 18), (3, 11), (4, 3)):
        p.ell(x - 1, y - 1, 11 - (x == 12), 10, K)
    for x, y in ((12, 0), (21, 3), (24, 11), (19, 18), (9, 18), (3, 11), (4, 3)):
        p.ell(x, y, 8, 8, G1); p.rect(x + 2, y + 1, 3, 2, G0)
    p.ell(9, 5, 16, 16, K); p.ell(10, 6, 14, 14, G2)
    p.rect(13, 11, 3, 1, K); p.rect(18, 11, 3, 1, K); p.rect(15, 15, 4, 1, K)
    box(p, 4, 40, 26, 6, V1, V0); p.poly([(6, 45), (27, 45), (24, 57), (9, 57)], K); p.poly([(8, 46), (25, 46), (23, 56), (10, 56)], V2); p.poly([(8, 46), (11, 46), (12, 56), (10, 56)], V1)
    return p


# ---------------------------------------------------------------- flat on the floor, or on a wall that isn't there

def rug():
    p = Pix(76, 44)
    p.rect(0, 0, 76, 44, V3); p.rect(2, 2, 72, 40, V1); p.rect(3, 3, 70, 38, V3)
    # the house, asleep, between two keys
    p.poly([(38, 6), (53, 19), (50, 19), (50, 33), (26, 33), (26, 19), (23, 19)], V0)
    p.rect(30, 22, 5, 1, V3); p.rect(41, 22, 5, 1, V3); p.rect(35, 26, 6, 7, V3); p.rect(39, 29, 1, 1, G1)
    p.rect(45, 7, 4, 8, V0)
    for s in (0, 1):
        q = Pix(76, 44)
        q.ell(6, 15, 8, 8, G1); q.ell(8, 17, 4, 4, V3); q.rect(13, 18, 8, 2, G1); q.rect(17, 20, 2, 3, G1); q.rect(20, 20, 1, 3, G1)
        if s:
            q.im = q.im.transpose(0)
        p.paste(q)
    p.rect(20, 37, 36, 1, V1)
    return p


def lines(w, h, draw, col=LINE):
    p = Pix(w, h)
    draw(p, col)
    return p


def window():
    """The moon, and the tree outside. It's always this time."""
    p = Pix(56, 60)
    p.rect(6, 4, 44, 48, LINE); p.rect(7, 5, 42, 46, '#000000'); p.rect(9, 7, 38, 42, LINE); p.rect(10, 8, 36, 40, '#000000')
    p.ell(27, 10, 15, 15, G1); p.ell(28, 11, 13, 13, G0); p.rect(32, 14, 3, 2, G1); p.rect(36, 18, 2, 2, G1); p.rect(31, 19, 2, 2, G1)
    # tree
    p.ell(11, 21, 18, 15, LINE); p.ell(12, 22, 16, 13, '#000000'); p.rect(16, 25, 3, 1, LINE); p.rect(21, 29, 3, 1, LINE); p.rect(15, 31, 2, 1, LINE)
    p.rect(17, 35, 1, 12, LINE); p.rect(22, 35, 1, 12, LINE); p.rect(18, 34, 4, 13, '#000000'); p.rect(19, 39, 2, 1, LINE)
    p.rect(10, 46, 36, 1, LINE); p.rect(33, 43, 1, 3, LINE); p.rect(35, 42, 1, 4, LINE); p.rect(38, 44, 1, 2, LINE)
    p.rect(27, 8, 2, 40, LINE); p.rect(10, 27, 36, 2, LINE)
    p.rect(2, 51, 52, 5, LINE); p.rect(3, 52, 50, 3, '#000000')
    # the curtain rod, and what's left of the curtains
    p.rect(1, 1, 54, 3, LINE); p.rect(0, 0, 3, 5, LINE); p.rect(53, 0, 3, 5, LINE)
    p.line([(4, 4), (3, 18), (6, 26), (2, 36)], LINE); p.line([(9, 4), (10, 12), (7, 22), (8, 30), (2, 36)], LINE)
    p.line([(51, 4), (52, 18), (49, 26), (53, 36)], LINE); p.line([(46, 4), (45, 12), (48, 22), (47, 30), (53, 36)], LINE)
    return p


def shelf():
    p = Pix(58, 40)
    for y in (17, 35):
        p.rect(0, y, 58, 4, K); p.rect(1, y, 56, 2, V1); p.rect(1, y + 2, 56, 1, V3)
        p.rect(7, y + 3, 5, 2, V3); p.rect(46, y + 3, 5, 2, V3)
    # potions, a pot, a heart in a jar, a slime somebody kept
    bottle = ['..kkk..', '..kdk..', '..kwk..', '.kwvvk.', 'kwvvvvk', 'kvvvvvk', 'kvvvvvk', '.kkkkk.']
    p.art(3, 9, bottle, {'k': K, 'd': G2, 'w': W, 'v': V1}); p.art(11, 9, bottle, {'k': K, 'd': G2, 'w': G0, 'v': G1})
    p.art(22, 4, ['..kkkkkk..', '.kwwwwwwk.', '..kkkkkk..', '.kvvvvvvk.', 'kvwvvvvvvk', 'kvwvvvvvdk', 'kvvkvvkvdk', 'kvvvvvvvdk', 'kvvvkkvvdk', '.kvvvvvdk.', '..kvvvdk..', '..kvvvdk..', '..kkkkkk..'], {'k': K, 'w': V0, 'v': V1, 'd': V3})
    p.art(38, 7, ['..kkkkkk..', '.kwvvvvvk.', 'kwvvvvvvvk', 'kvvkvvkvvk', 'kvvkvvkvvk', 'kvvvvvvvvk', 'kvvvvvvvvk', 'kdvvvvvvdk', 'kddddddddk', '.kkkkkkkk.'], {'k': K, 'w': W, 'v': V0, 'd': V1})
    p.art(5, 22, ['.kkkkkkkkk.', 'kwvvvvvvvvk', '.kkkkkkkkk.', 'kv..gg.gg.k', 'kv.gwggggGk', 'kv.ggggggGk', 'kv..ggggG.k', 'kv...ggG..k', 'kv....G...k', 'kv........k', 'kvvvvvvvvvk', '.kkkkkkkkk.'], {'k': K, 'w': W, 'v': V1, 'g': G1, 'G': G2})
    for i, (w, h, a, b) in enumerate(((4, 11, V1, V0), (4, 9, G1, G0), (5, 12, V0, W), (4, 10, V3, V2))):
        x = 27 + i * 6
        p.rect(x - 1, 34 - h, w + 2, h + 1, K); p.rect(x, 35 - h, w, h, a); p.rect(x, 35 - h, 1, h, b)
    return p


def picture():
    """The Owner. The face isn't finished."""
    p = Pix(34, 40)
    p.rect(0, 0, 34, 40, LINE); p.rect(1, 1, 32, 38, '#000000'); p.rect(4, 4, 26, 32, LINE); p.rect(5, 5, 24, 30, '#000000')
    p.ell(10, 9, 14, 14, LINE); p.ell(11, 10, 12, 12, '#000000')
    p.poly([(7, 34), (10, 26), (24, 26), (27, 34)], LINE); p.poly([(9, 34), (11, 27), (23, 27), (25, 34)], '#000000')
    p.line([(9, 12), (13, 7), (18, 9), (23, 7), (25, 13)], LINE); p.rect(15, 15, 1, 1, LINE); p.rect(16, 14, 2, 1, LINE); p.rect(18, 15, 1, 1, LINE); p.rect(17, 16, 1, 1, LINE); p.rect(16, 18, 1, 1, LINE)
    return p


def star(r):
    import math
    n = r * 2 + 1
    p = Pix(n, n)
    pts = [(r + (r if i % 2 == 0 else r * .45) * math.sin(i * math.pi / 5 + .25), r - (r if i % 2 == 0 else r * .45) * math.cos(i * math.pi / 5 + .25)) for i in range(11)]
    p.line([(round(x), round(y)) for x, y in pts], LINE if r > 4 else V2)
    return p


def lantern():
    """On a chain from a ceiling nobody can see."""
    p = Pix(18, 92)
    for y in range(0, 66, 6):
        p.rect(8, y, 2, 4, FAINT); p.rect(7, y + 1, 4, 2, FAINT); p.rect(8, y + 1, 2, 2, '#000000')
    p.poly([(2, 72), (7, 65), (10, 65), (15, 72)], K); p.poly([(4, 72), (8, 66), (9, 66), (13, 72)], V1)
    box(p, 2, 71, 14, 17, G1); p.rect(4, 73, 10, 12, G0); p.rect(8, 72, 2, 15, K); p.rect(7, 78, 4, 5, W); p.rect(3, 72, 1, 15, G2)
    box(p, 1, 86, 16, 4, V2, V1)
    return p


def boards(w, h, seed):
    """The rest of the floor, only its lines: the boards go on in the dark for a bit, then don't."""
    import random
    r = random.Random(seed)
    p = Pix(w, h)
    for j in range(0, h - 1, 10):
        n = int(w * (.35 + .65 * r.random()))
        x = 0
        while x < n:
            m = r.randint(8, 22)
            p.rect(x, j, min(m, n - x), 1, FAINT)
            if r.random() < .55 and j + 10 < h:
                p.rect(min(x + m, n - 1), j, 1, 10, FAINT)
            x += m + r.randint(0, 9)
    return p


THINGS = dict(Bed=bed, Clock=clock, Bookcase=bookcase, Table=table, Chest=chest, Bench=bench, Pot=pot)
FLAT = dict(Rug=rug, Window=window, Shelf=shelf, Picture=picture, Lantern=lantern, Star=lambda: star(7), StarSmall=lambda: star(4),
            BoardsLeft=lambda: boards(64, 91, 4), BoardsRight=lambda: boards(64, 91, 9))


def ghost(p):
    """Only the lines of a thing."""
    q = Pix(p.w, p.h)
    ink = c(K)
    dark = lambda x, y: p.on(x, y) and p.im.getpixel((x, y)) == ink
    for y in range(p.h):
        for x in range(p.w):
            # (Where it's solid ink, only the edge of it)
            if dark(x, y) and not all(dark(x + a, y + b) for a, b in ((1, 0), (-1, 0), (0, 1), (0, -1))):
                q.dot(x, y, GHOST)
    return q


def make():
    done = {}
    for name, f in THINGS.items():
        p = f()
        two = Pix(p.w * 2, p.h)
        two.paste(p); two.paste(ghost(p), p.w)
        done[name] = two
    for name, f in FLAT.items():
        done[name] = f()
    done['BoardsLeft'].im = done['BoardsLeft'].im.transpose(0)
    return done


if __name__ == '__main__':
    os.makedirs(OUT, exist_ok=True)
    art = make()
    for name, p in art.items():
        assert len(colours(p.im)) <= 13, f'{name}: {len(colours(p.im))} colours'
        p.im.resize((p.w * 2, p.h * 2), 0).save(f'{OUT}/{name}.png')
    if len(sys.argv) > 1:
        out = Image.new('RGBA', (560, 330), (0, 0, 0, 255)); x = y = 4; tall = 0
        for p in art.values():
            if x + p.w > 556:
                x, y, tall = 4, y + tall + 6, 0
            out.alpha_composite(p.im, (x, y)); x += p.w + 6; tall = max(tall, p.h)
        out.resize((1680, 990), 0).save(sys.argv[1])

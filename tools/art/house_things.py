"""
The big things in The Empty House's rooms (DarkWorld/Tiles/House/*.png): the furniture of the real room, a good deal
bigger than the player, pushed up against the back. One pixel is one map pixel, like Deltarune's rooms, saved at 2x.

How it's drawn (measured on the real rooms by the judge, see docs/dark-chapters.md):
- two tones to a material: the light one is a top surface, the other the front. A shadow is one hard-edged shape.
- things on things: every piece has something lying on it, under it or leaning against it.
- nothing is ruler straight or symmetrical for long; a curve's steps change length gradually.
- a room keeps to one family of colour and one second one (violet and dusty rose), with one small warm spot.

Each piece that stands in a room is two pictures side by side: as it is when the real room has one, and only its lines when
it doesn't.

  python3 tools/art/house_things.py [preview.png]
"""
import math, os, random, sys
from darkart import *

FLOOR = '#7f77ad'                                       # greyer than anything that stands on it
W, L, M, D, X = '#f0e8ff', '#c7b3fb', '#9b7fe8', '#65519f', '#40346f'   # violet: white, light, middle, dark, darkest
R, RD = '#d88cc4', '#96588f'                            # the second family: dusty rose
G, GD = '#e3b28c', '#8f6470'                            # the warm spot
O, K = '#2c2152', '#0f0a1c'                             # lines: where light falls, and at the foot
LINE, FAINT, FAINT2 = '#a794e0', '#4b3f7d', '#36305c'   # what's only drawn, on the black
GHOST = '#6b5ba6'
OUT = os.path.join(os.path.dirname(__file__), '../../DarkWorld/Tiles/House')


def shape(p, pts, fill, line=O, smooth=False, foot=K, clipto=None):
    """A piece of one tone with a line round it, darker underneath."""
    q = Pix(p.w, p.h)
    q.poly(curve(list(pts) + [pts[0]], 8) if smooth else pts, fill)
    if line:
        src = q.im.copy()
        on = lambda x, y: 0 <= x < p.w and 0 <= y < p.h and src.getpixel((x, y))[3] > 0
        for y in range(p.h):
            for x in range(p.w):
                if on(x, y):
                    continue
                if on(x, y - 1):
                    q.dot(x, y, foot)
                elif on(x + 1, y) or on(x - 1, y) or on(x, y + 1):
                    q.dot(x, y, line)
    p.im.alpha_composite(q.im)


def slab(p, x, y, w, h, fill, line=O, foot=K, r=1):
    """A rectangle that has been used: its corners are off."""
    q = Pix(p.w, p.h)
    q.rect(x, y, w, h, line); q.rect(x, y + h - 1, w, 1, foot)
    q.rect(x + 1, y + 1, w - 2, h - 2, fill)
    for i in range(r):
        for cx, cy in ((x, y), (x + w - 1, y), (x, y + h - 1), (x + w - 1, y + h - 1)):
            if 0 <= cx < p.w and 0 <= cy < p.h:
                q.im.putpixel((cx, cy), CLEAR)
    p.im.alpha_composite(q.im)


def dots(p, col, *at):
    for x, y in at:
        p.dot(x, y, col)


def runs(p, col, *at):
    """(x, y, length) of single lines."""
    for x, y, n in at:
        p.rect(x, y, n, 1, col)


def bed():
    p = Pix(56, 86)
    # the headboard is an arch between two posts, one of them a bit shorter
    shape(p, [(6, 40), (6, 17), (11, 15), (15, 11), (21, 9), (35, 9), (41, 11), (45, 15), (49, 17), (49, 40)], M)
    p.poly([(13, 16), (17, 13), (22, 11), (34, 11), (39, 13), (43, 16), (43, 18), (38, 15), (33, 13), (22, 13), (17, 15), (13, 18)], L)
    p.poly([(14, 40), (14, 21), (19, 18), (36, 18), (41, 21), (41, 40)], D)
    runs(p, X, (17, 23, 8), (30, 22, 7), (16, 28, 4)); dots(p, X, (26, 20), (29, 20), (25, 21), (30, 21), (26, 22), (28, 22), (27, 23))
    for x, y in ((3, 9), (45, 11)):
        slab(p, x, y + 3, 8, 34, M); p.rect(x + 5, y + 6, 2, 26, D); runs(p, X, (x + 1, y + 11, 6), (x + 1, y + 13, 4))
        shape(p, [(x + 1, y + 4), (x, y + 2), (x + 2, y), (x + 5, y), (x + 7, y + 2), (x + 6, y + 4)], L); p.rect(x + 2, y + 1, 2, 1, W)
    # mattress, and the blanket: uneven stripes that sag in the middle
    shape(p, [(5, 33), (50, 33), (51, 70), (4, 70)], L)
    p.rect(6, 34, 44, 7, W); runs(p, L, (6, 40, 14), (27, 39, 6), (38, 40, 12))
    stripes = [(R, 5), (L, 2), (R, 1), (M, 5), (L, 3), (R, 4), (M, 2), (R, 1), (L, 4), (M, 4), (R, 3), (L, 2)]
    for x in range(5, 51):
        y = 43 + (1 if 14 < x < 33 else 0) + (1 if x in range(19, 27) else 0) - (1 if x > 45 else 0)
        for col, n in stripes:
            for _ in range(n):
                if y < 71:
                    p.dot(x, y, col)
                y += 1
        p.dot(x, 42 + (1 if 14 < x < 33 else 0), O)
    # folds and the corner that's been turned down for somebody
    for pts in ([(9, 47), (8, 52), (9, 57)], [(46, 45), (47, 51), (46, 60), (47, 65)], [(31, 60), (33, 64), (32, 69)]):
        p.line(pts, D)
    shape(p, [(36, 43), (50, 43), (50, 55), (45, 51)], W); p.line([(40, 45), (47, 51)], L); runs(p, L, (44, 45, 5))
    # pillow: dented, with a tuft at each corner, over the headboard. A mint on it.
    shape(p, [(14, 28), (20, 26), (34, 27), (41, 26), (42, 31), (41, 37), (35, 39), (21, 38), (15, 39), (13, 33)], W)
    p.poly([(16, 36), (24, 35), (35, 36), (40, 33), (40, 36), (35, 38), (21, 37)], L)
    dots(p, O, (13, 26), (43, 25), (13, 40), (43, 38)); dots(p, W, (12, 25), (44, 24), (12, 41), (44, 39))
    p.line([(18, 29), (21, 30)], L); p.line([(37, 29), (34, 30)], L); p.rect(26, 30, 5, 3, RD); p.rect(26, 30, 4, 2, R); dots(p, O, (25, 31), (31, 31))
    # footboard, and what's under the bed
    p.rect(8, 78, 40, 7, K); runs(p, X, (10, 83, 9), (30, 84, 12)); p.rect(33, 79, 9, 4, X); runs(p, D, (33, 79, 9)); dots(p, W, (17, 80), (18, 80), (22, 80), (23, 80)); dots(p, M, (17, 81), (23, 81))
    shape(p, [(8, 80), (8, 68), (13, 66), (18, 64), (37, 64), (42, 66), (47, 68), (47, 80), (43, 78), (38, 76), (17, 76), (12, 78)], M)
    p.poly([(10, 69), (14, 67), (19, 65), (36, 65), (41, 67), (45, 69), (45, 70), (36, 67), (19, 67), (10, 71)], L)
    p.poly([(16, 71), (39, 71), (39, 74), (16, 74)], D); runs(p, X, (19, 72, 6), (33, 73, 4))
    for x, y in ((3, 63), (45, 64)):
        slab(p, x, y + 3, 8, 85 - y - 3, M); p.rect(x + 5, y + 5, 2, 13, D); runs(p, X, (x + 1, y + 9, 5))
        shape(p, [(x + 1, y + 4), (x, y + 2), (x + 2, y), (x + 5, y), (x + 7, y + 2), (x + 6, y + 4)], L); p.rect(x + 2, y + 1, 2, 1, W)
    return p


def clock():
    """Its clock has gone out, and left the door open."""
    p = Pix(50, 110)
    # the hood: two swan necks and a knob between them
    shape(p, [(6, 42), (6, 17), (9, 13), (14, 12), (18, 8), (19, 4), (23, 6), (22, 12), (26, 12), (25, 6), (29, 4), (30, 8), (34, 12), (39, 13), (42, 17), (42, 42)], M)
    p.line([(9, 15), (14, 14), (19, 9), (20, 6)], L); p.line([(39, 15), (34, 14), (29, 9), (28, 6)], L)
    shape(p, [(22, 5), (21, 3), (23, 1), (25, 1), (27, 3), (26, 5), (25, 8), (23, 8)], L); dots(p, W, (23, 2), (24, 2))
    slab(p, 3, 40, 43, 6, L); runs(p, M, (5, 43, 39)); runs(p, D, (4, 44, 41))
    for x in (8, 38):
        p.rect(x, 18, 3, 21, L); p.rect(x + 2, 18, 1, 21, D); runs(p, D, (x, 24, 3), (x, 33, 3))
    # where he looked out: an empty hole, a dull ring, the marks of the hours
    shape(p, [(14, 23), (18, 17), (24, 15), (31, 17), (35, 23), (35, 31), (31, 37), (24, 39), (17, 37), (13, 31)], G, smooth=True)
    shape(p, [(15, 25), (19, 19), (24, 18), (30, 19), (33, 24), (33, 31), (29, 35), (24, 37), (18, 35), (15, 30)], K, line=GD, foot=GD, smooth=True)
    p.poly([(17, 28), (19, 22), (23, 20), (20, 25), (19, 32)], X); dots(p, G, (24, 21), (31, 27), (17, 28), (24, 34)); dots(p, GD, (28, 22), (30, 31), (20, 32), (19, 23))
    p.line([(26, 31), (28, 29), (27, 33), (30, 35)], D)
    # a narrow waist, the inside of it, and the weights he runs on
    shape(p, [(10, 47), (39, 47), (37, 51), (37, 86), (40, 90), (9, 90), (12, 86), (12, 51)], M)
    p.rect(13, 51, 2, 35, L); p.rect(16, 50, 18, 38, K); p.rect(16, 50, 18, 3, X); p.rect(16, 50, 2, 38, X)
    p.line([(21, 51), (21, 66)], GD); p.line([(29, 51), (29, 74)], GD); p.line([(25, 51), (26, 60), (25, 69)], D)
    shape(p, [(19, 66), (23, 66), (23, 74), (19, 74)], GD, line=K); p.rect(20, 67, 1, 6, G)
    shape(p, [(27, 74), (31, 74), (31, 83), (27, 83)], GD, line=K); p.rect(28, 75, 1, 7, G)
    p.ell(22, 69, 7, 7, GD); p.ell(23, 70, 4, 4, G)
    # his slippers aren't there. His umbrella is.
    p.line([(18, 87), (20, 80), (19, 77)], D); runs(p, X, (22, 86, 9))
    # the door, hanging open on one hinge
    shape(p, [(35, 51), (46, 55), (47, 93), (35, 87)], L); p.poly([(37, 55), (43, 58), (44, 87), (37, 83)], D); p.poly([(39, 58), (42, 60), (43, 80), (39, 78)], X)
    p.line([(39, 62), (42, 66)], M); dots(p, M, (39, 65), (40, 66)); dots(p, G, (45, 72), (45, 73)); dots(p, K, (35, 51), (34, 52))
    # the base is wider than all of it
    shape(p, [(8, 91), (41, 91), (44, 95), (44, 108), (38, 108), (35, 105), (14, 105), (11, 108), (5, 108), (5, 95)], M)
    p.poly([(9, 92), (40, 92), (42, 95), (7, 95)], L); shape(p, [(11, 98), (38, 98), (38, 103), (11, 103)], D, line=X, foot=X); runs(p, X, (15, 100, 9), (28, 101, 6)); p.rect(15, 106, 20, 3, K)
    return p


def bookcase():
    p = Pix(58, 84)
    # a cornice with things on it: rolled maps, and a plant that has started down the side
    shape(p, [(8, 14), (10, 9), (27, 7), (29, 11), (27, 14)], L, smooth=False); p.line([(11, 11), (26, 9)], W); shape(p, [(24, 13), (24, 8), (28, 7), (30, 10), (28, 13)], D); dots(p, W, (27, 10))
    shape(p, [(4, 15), (54, 15), (56, 18), (53, 21), (5, 21), (2, 18)], L); runs(p, M, (5, 19, 48)); runs(p, D, (7, 20, 44))
    slab(p, 4, 20, 50, 60, M); p.rect(6, 22, 1, 56, L); p.rect(50, 22, 3, 56, D)
    shape(p, [(40, 14), (39, 9), (49, 9), (48, 14)], RD); runs(p, R, (40, 10, 8))
    random.seed(5)
    for y, sag in ((23, 0), (41, 1), (59, 0)):
        p.rect(8, y, 42, 16, K); p.rect(8, y, 42, 2, X); p.rect(8, y, 1, 16, X)
        for x in range(8, 50):
            s = sag if 16 < x < 42 else 0
            p.dot(x, y + 15 + s, L); p.dot(x, y + 16 + s, D)
    def book(x, foot, w, h, a, b, label=None):
        p.rect(x, foot - h, w, h, a); p.rect(x + w - 1, foot - h + 1, 1, h - 1, b); p.rect(x, foot - h, w, 1, b if h % 2 else W)
        if label == 'bands':
            runs(p, b, (x, foot - h + 3, w), (x, foot - 3, w))
        elif label == 'tag':
            p.rect(x + 1, foot - h + 3, max(1, w - 2), 3, W)
        elif label == 'line':
            p.rect(x + w // 2, foot - h + 3, 1, h - 6, b)
    x = 9
    for w, h, a, b, t in ((5, 12, M, D, 'tag'), (3, 10, RD, X, None), (4, 13, L, M, 'bands'), (4, 11, D, X, 'line'), (6, 12, R, RD, 'bands')):
        book(x, 38, w, h, a, b, t); x += w + (w % 2)
    p.poly([(36, 38), (39, 38), (44, 27), (41, 26)], M); p.line([(39, 37), (44, 27)], D); p.line([(37, 35), (40, 36)], L)
    p.rect(45, 34, 4, 4, D); runs(p, L, (44, 33, 6))
    # the middle shelf: a skull keeps the place, and three lying flat with a cup on them
    book(9, 57, 4, 12, R, RD, 'line'); book(14, 57, 5, 13, L, M, 'tag'); book(20, 57, 3, 10, D, X)
    p.art(24, 49, ['..wwww..', '.wwwwwl.', 'wwwwwwwl', 'wkkwkkwl', 'wkkwkkll', '.wwkwwl.', '..wlwl..', '..k.k...'], {'w': W, 'l': L, 'k': K})
    p.rect(34, 55, 15, 3, M); p.rect(35, 52, 12, 3, RD); p.rect(34, 50, 14, 2, L); runs(p, D, (34, 57, 15)); runs(p, X, (35, 54, 12)); p.rect(39, 46, 5, 4, W); p.rect(43, 46, 1, 4, L); dots(p, W, (45, 47), (45, 48)); dots(p, LINE, (40, 43), (41, 42), (40, 41))
    # the bottom one: big ones, a gap, a bottle in the gap
    x = 9
    for w, h, a, b, t in ((7, 13, D, X, 'bands'), (5, 11, M, D, 'line'), (6, 13, RD, X, 'tag')):
        book(x, 74, w, h, a, b, t); x += w + 1
    p.art(32, 65, ['..kk..', '..ll..', '.lwwm.', 'lwrrrm', 'lrrrrm', '.mmmm.'], {'k': D, 'l': L, 'w': W, 'r': R, 'm': M})
    p.poly([(41, 74), (45, 74), (42, 61), (38, 62)], L); p.line([(45, 73), (42, 61)], M); p.line([(40, 66), (43, 65)], D)
    # foot, cut out
    p.rect(14, 77, 30, 5, K); shape(p, [(4, 76), (53, 76), (55, 82), (46, 82), (43, 79), (15, 79), (12, 82), (3, 82)], M); runs(p, L, (5, 76, 47)); runs(p, X, (16, 81, 12))
    # leaves
    for pts in ([(47, 9), (52, 11), (54, 18), (53, 25), (56, 32), (54, 40)], [(43, 9), (41, 5), (38, 4)], [(45, 9), (47, 4)]):
        p.line(pts, D)
    for x, y in ((36, 3), (39, 5), (45, 1), (48, 4), (51, 8), (54, 14), (51, 20), (55, 27), (52, 33), (55, 38)):
        p.art(x - 1, y, ['.ll', 'llm', '.m.'] if (x + y) % 2 else ['ll.', 'mll', '.m.'], {'l': L, 'm': M})
    return p


def table():
    """Laid for one."""
    p = Pix(66, 62)
    # legs and front: stepped in, two drawers, the foot an arch
    shape(p, [(7, 33), (58, 33), (57, 38), (57, 60), (48, 60), (46, 55), (41, 52), (24, 52), (19, 55), (17, 60), (8, 60), (8, 38)], D)
    p.rect(9, 35, 48, 3, X); p.rect(9, 40, 2, 18, M)
    for x, w in ((14, 16), (34, 18)):
        shape(p, [(x, 40), (x + w, 40), (x + w, 48), (x, 48)], M, line=X, foot=X); runs(p, L, (x + 1, 40, w - 3)); p.line([(x + w // 2 - 3, 44), (x + w // 2 - 2, 45), (x + w // 2 + 2, 45), (x + w // 2 + 3, 44)], K)
    p.line([(48, 48), (51, 47)], W); dots(p, W, (52, 48), (52, 49), (51, 50))
    # the top hangs over
    shape(p, [(5, 18), (60, 18), (64, 23), (64, 31), (61, 33), (4, 33), (1, 31), (1, 23)], L)
    p.poly([(2, 28), (63, 28), (63, 31), (60, 32), (5, 32), (2, 31)], M); runs(p, D, (7, 30, 9), (40, 31, 12)); runs(p, M, (8, 21, 6), (47, 25, 7))
    # cloth down the middle, longer on one side, with a hem
    shape(p, [(18, 18), (47, 18), (49, 24), (49, 39), (45, 41), (41, 38), (36, 40), (31, 38), (27, 41), (22, 38), (18, 39), (16, 24)], W)
    p.poly([(17, 28), (48, 28), (48, 38), (45, 40), (41, 37), (36, 39), (31, 37), (27, 40), (22, 37), (18, 38)], L)
    for x, y in ((21, 35), (26, 38), (31, 35), (36, 37), (41, 35), (45, 38)):
        p.dot(x, y, R); p.dot(x + 1, y - 1, R)
    p.line([(27, 29), (28, 34)], M); p.line([(40, 29), (39, 33)], M)
    # plate under a lid that's been polished, fork, knife, a card with a name
    shape(p, [(21, 25), (24, 23), (41, 23), (44, 25), (41, 28), (24, 28)], L); runs(p, W, (25, 27, 12))
    shape(p, [(25, 24), (25, 19), (28, 15), (32, 13), (36, 14), (39, 18), (40, 24)], M); p.poly([(27, 21), (28, 17), (32, 15), (30, 19), (29, 23)], W); p.line([(37, 17), (38, 22)], D)
    shape(p, [(31, 12), (31, 10), (34, 10), (34, 12)], L)
    p.line([(19, 20), (19, 26)], D); dots(p, D, (18, 20), (18, 21), (20, 20), (20, 21)); p.line([(46, 20), (46, 26)], D); dots(p, D, (47, 20), (47, 21), (47, 22))
    shape(p, [(51, 20), (57, 19), (58, 24), (52, 25)], W); runs(p, D, (53, 22, 3))
    # a candle that has been waiting: most of it is on the table
    shape(p, [(6, 25), (8, 21), (14, 21), (16, 25), (12, 27), (8, 27)], D); shape(p, [(8, 23), (8, 11), (11, 9), (14, 10), (14, 23)], W); p.line([(13, 12), (13, 22)], L); dots(p, W, (7, 15), (7, 16), (7, 17), (15, 18), (15, 19)); p.rect(10, 7, 1, 3, K)
    p.art(8, 0, ['..r..', '..r..', '.rwr.', '.www.', 'rwwwr', '.rwr.', '..r..'], {'r': R, 'w': W})
    return p


def chest():
    p = Pix(64, 58)
    # leaning on it: a sword nobody's used in a while
    p.line([(57, 50), (60, 22)], L); p.line([(58, 50), (61, 22)], M); p.line([(55, 24), (64 - 1, 26)], D); p.line([(55, 23), (63, 25)], GD); p.rect(60, 15, 2, 8, RD); p.rect(59, 13, 4, 3, D)
    # the lid is a barrel: boards run along it, and it doesn't quite shut
    shape(p, [(3, 31), (3, 23), (6, 17), (12, 14), (44, 14), (50, 17), (53, 23), (53, 31)], M)
    p.poly([(7, 19), (13, 15), (43, 15), (48, 18), (44, 19), (12, 20)], L); runs(p, D, (4, 25, 48)); runs(p, X, (10, 26, 12), (34, 25, 9)); p.line([(15, 22), (22, 22)], D)
    # the box
    shape(p, [(3, 32), (53, 32), (52, 56), (4, 56)], D); p.rect(4, 33, 48, 3, K)
    p.rect(5, 37, 46, 7, M); runs(p, X, (5, 44, 46)); runs(p, D, (12, 40, 8), (31, 42, 6), (40, 39, 5)); p.rect(5, 46, 46, 8, M); p.poly([(5, 50), (51, 48), (51, 54), (5, 54)], D); runs(p, X, (14, 51, 7), (34, 52, 9))
    # straps
    for x in (8, 42):
        shape(p, [(x, 18), (x + 2, 16), (x + 6, 16), (x + 6, 55), (x, 55)], L); p.rect(x + 5, 19, 1, 36, M); p.rect(x, 32, 7, 3, K)
        for y in (21, 28, 39, 49):
            p.dot(x + 2, y, D); p.dot(x + 3, y + 1, X)
    # a sleeve got caught in it
    shape(p, [(15, 33), (23, 33), (24, 42), (21, 46), (19, 43), (16, 45), (14, 40)], RD); p.poly([(16, 34), (20, 34), (18, 42), (16, 41)], R); dots(p, W, (17, 45), (21, 46))
    # lock: a plate, a hasp, a keyhole with a light behind it
    shape(p, [(24, 27), (28, 24), (34, 25), (36, 29), (35, 39), (30, 43), (25, 39)], L); p.poly([(33, 27), (35, 30), (34, 38), (30, 41), (32, 36)], M)
    p.ell(27, 30, 6, 6, K); p.rect(29, 34, 2, 4, K); dots(p, G, (29, 32), (30, 32))
    # on top: a helmet with a dent
    shape(p, [(17, 15), (16, 9), (19, 4), (25, 2), (31, 4), (34, 9), (33, 15), (28, 14), (27, 10), (23, 10), (22, 14)], L); p.poly([(28, 5), (32, 9), (32, 14), (29, 13), (29, 9)], M); p.line([(20, 7), (23, 4)], W); p.poly([(23, 10), (27, 10), (27, 15), (23, 15)], K)
    p.line([(30, 5), (34, 6), (36, 9)], R); p.line([(33, 8), (36, 11)], RD)
    # and at its foot, what fell out
    p.art(47, 50, ['..ll...', '.lwwm..', '.mmmml.', 'lwwlmwm', 'mmmmmmm'], {'l': L, 'w': W, 'm': GD})
    return p


def bench():
    """A workbench and the anvil on it: the things every house starts with."""
    p = Pix(72, 58)
    # under it: a bucket, and logs
    p.rect(12, 37, 48, 18, K)
    for x, y in ((43, 49), (50, 50), (47, 44)):
        shape(p, [(x, y), (x + 2, y - 2), (x + 5, y - 2), (x + 7, y), (x + 7, y + 3), (x + 5, y + 5), (x + 2, y + 5), (x, y + 3)], D); p.ell(x + 2, y, 4, 4, X); p.dot(x + 3, y + 1, M)
    shape(p, [(18, 44), (30, 44), (28, 55), (20, 55)], M); runs(p, L, (19, 44, 10)); runs(p, D, (19, 48, 10), (20, 52, 8)); p.line([(18, 43), (21, 38), (27, 38), (30, 43)], D)
    for x in (4, 57):
        shape(p, [(x, 33), (x + 9, 33), (x + 9, 56), (x + 1, 56)], D); p.rect(x + 1, 35, 2, 20, M); runs(p, X, (x + 4, 40, 4), (x + 5, 47, 3))
    shape(p, [(13, 49), (57, 47), (57, 50), (13, 52)], D, line=K)
    # the top, sawn and scratched
    shape(p, [(4, 22), (66, 21), (70, 26), (70, 33), (67, 35), (3, 35), (1, 32), (1, 26)], L)
    p.poly([(2, 30), (69, 30), (69, 33), (66, 34), (4, 34), (2, 32)], M); runs(p, D, (8, 32, 12), (30, 33, 7), (50, 32, 11)); runs(p, M, (5, 25, 7), (35, 24, 5), (44, 27, 8), (58, 24, 6)); dots(p, D, (32, 26), (33, 27))
    p.poly([(60, 34), (64, 34), (62, 37)], K)
    # anvil: horn to the left, a waist, a foot; worn bright on top
    shape(p, [(4, 11), (10, 9), (13, 7), (31, 7), (32, 12), (28, 14), (23, 16), (22, 20), (26, 23), (28, 26), (10, 26), (12, 23), (16, 20), (15, 16), (9, 14)], D)
    p.poly([(6, 11), (13, 8), (30, 8), (31, 10), (13, 11), (9, 12)], W); p.poly([(17, 13), (21, 13), (20, 21), (18, 21)], M); runs(p, L, (13, 24, 12)); dots(p, X, (27, 10), (15, 25), (24, 25))
    # hammer, lying across a glove
    shape(p, [(38, 26), (39, 21), (43, 20), (49, 22), (50, 26), (44, 28)], RD); p.line([(41, 22), (40, 26)], X); p.line([(44, 22), (43, 27)], X); p.line([(40, 21), (45, 21)], R)
    p.line([(42, 24), (56, 17)], O, 4); p.line([(42, 24), (56, 17)], M, 2); shape(p, [(53, 11), (57, 9), (63, 18), (59, 20)], D); p.poly([(54, 11), (57, 10), (59, 13), (56, 14)], L); p.line([(60, 18), (62, 17)], L)
    # shavings, a nail
    for x, y in ((34, 20), (36, 21)):
        p.art(x - 1, y - 1, ['.l.', 'l.l', '.ll'], {'l': W})
    dots(p, D, (65, 24), (66, 23), (67, 22))
    return p


def dresser():
    """Drawers, one of them open, and a mirror that doesn't show anybody."""
    p = Pix(54, 88)
    shape(p, [(9, 44), (9, 14), (13, 7), (20, 3), (32, 2), (40, 6), (44, 13), (44, 44)], M)
    shape(p, [(13, 42), (13, 16), (16, 10), (22, 7), (31, 6), (37, 9), (40, 15), (40, 42)], X, foot=O)
    p.poly([(14, 34), (32, 8), (37, 11), (14, 42)], D); p.line([(35, 41), (39, 34)], D); p.line([(18, 38), (28, 23)], M); p.line([(17, 13), (15, 18)], LINE)
    p.line([(10, 42), (10, 15), (14, 8)], L); shape(p, [(23, 3), (24, 0), (29, 0), (30, 3), (27, 5)], L)
    shape(p, [(3, 42), (50, 42), (53, 46), (53, 50), (1, 50), (1, 46)], L); p.rect(2, 48, 51, 2, M)
    shape(p, [(4, 50), (50, 50), (50, 84), (4, 84)], M); p.rect(5, 51, 45, 2, D); p.rect(46, 52, 3, 31, D)
    slab(p, 7, 54, 37, 9, L, line=D, foot=X); p.rect(8, 60, 35, 2, M); p.ell(16, 57, 4, 4, X); p.ell(32, 57, 4, 4, X); dots(p, G, (17, 58), (33, 58))
    # the open one, and a stocking that nearly made it
    p.rect(8, 65, 35, 5, K); slab(p, 5, 67, 41, 8, L, line=O, foot=K); p.rect(6, 72, 39, 2, M); p.ell(16, 69, 4, 4, X); p.ell(32, 69, 4, 4, X); dots(p, G, (17, 70), (33, 70))
    shape(p, [(23, 64), (28, 64), (29, 75), (27, 79), (21, 80), (20, 77), (24, 75)], R); runs(p, W, (24, 67, 4), (25, 71, 4)); p.line([(28, 66), (28, 75)], RD)
    slab(p, 8, 77, 36, 6, M, line=D, foot=X); p.dot(17, 80, G); p.dot(33, 80, G)
    p.rect(5, 85, 7, 3, D); p.rect(43, 85, 7, 3, D); runs(p, K, (5, 87, 7), (43, 87, 7))
    # a brush, a bottle, a glove left holding nothing
    p.art(5, 34, ['..rr.', '..rr.', '.dddd', 'lrrrm', 'lrrrm', 'lrrrm', '.mmm.'], {'r': R, 'd': D, 'l': L, 'm': RD}); shape(p, [(36, 44), (38, 39), (41, 41), (43, 37), (45, 42), (48, 40), (48, 46), (38, 47)], W); p.line([(41, 43), (40, 46)], L); p.line([(44, 43), (44, 46)], L)
    return p


def stove():
    """A cooking pot nobody has taken off since the evening stopped."""
    p = Pix(58, 92)
    # the pipe goes up, round a corner that wasn't needed
    p.rect(36, 0, 9, 47, O); p.rect(37, 0, 4, 47, M); p.rect(41, 0, 3, 47, D); slab(p, 34, 12, 13, 5, L); slab(p, 34, 30, 13, 4, L); p.line([(38, 0), (38, 11)], L)
    # pot
    shape(p, [(7, 30), (27, 30), (28, 41), (24, 46), (10, 46), (6, 41)], D); p.poly([(8, 31), (12, 31), (11, 42), (13, 45), (9, 43)], M); shape(p, [(4, 27), (30, 27), (30, 31), (4, 31)], M); runs(p, L, (6, 28, 14)); shape(p, [(9, 26), (13, 22), (22, 22), (26, 26)], M); p.poly([(11, 25), (14, 23), (19, 23), (14, 26)], L); shape(p, [(15, 21), (15, 19), (19, 19), (19, 21)], RD)
    p.line(curve([(24, 21), (27, 16), (23, 11), (27, 5)]), FAINT); p.line(curve([(12, 19), (9, 14), (13, 9)]), FAINT); p.rect(1, 33, 5, 3, D); p.rect(29, 33, 4, 3, D)
    shape(p, [(2, 45), (55, 45), (57, 49), (57, 53), (0, 53), (0, 49)], L); p.rect(1, 51, 56, 2, M); runs(p, M, (30, 47, 10), (44, 48, 7))
    shape(p, [(4, 53), (53, 53), (53, 82), (50, 86), (7, 86), (4, 82)], M); p.rect(47, 54, 5, 29, D); p.rect(5, 54, 47, 2, D)
    # the door: a grin with a low fire in it
    shape(p, [(9, 62), (13, 58), (32, 58), (36, 62), (36, 76), (32, 80), (13, 80), (9, 76)], D, line=X, foot=X)
    shape(p, [(13, 65), (17, 62), (28, 62), (32, 65), (32, 73), (13, 73)], K, line=L, foot=M)
    p.poly([(14, 73), (16, 68), (18, 71), (21, 66), (24, 71), (27, 68), (31, 73)], GD); p.poly([(18, 73), (21, 69), (24, 73)], G); p.rect(14, 73, 18, 1, K)
    for x in (18, 23, 28):
        p.rect(x, 62, 1, 11, X)
    p.rect(35, 67, 6, 2, L); p.dot(41, 68, W)
    p.ell(41, 60, 5, 5, X); p.ell(41, 71, 5, 5, X); dots(p, L, (42, 61), (42, 72), (43, 74))
    for x in (7, 43):
        shape(p, [(x, 86), (x + 7, 86), (x + 6, 91), (x + 1, 91)], D)
    p.rect(15, 88, 27, 3, K)
    # tongs, on a hook
    p.line([(50, 57), (50, 74)], L); p.line([(52, 57), (53, 74)], L); p.dot(51, 56, W); p.dot(51, 76, L)
    # (the pipe goes on up into the dark)
    q = Pix(58, 122); q.rect(36, 0, 9, 32, O); q.rect(37, 0, 4, 32, M); q.rect(41, 0, 3, 32, D); q.rect(38, 0, 1, 32, L); q.im.paste(p.im, (0, 30), p.im)
    return q


def boxes():
    """Everything that never got unpacked. A lamp on top, in case."""
    p = Pix(56, 80)
    # the big one, taped, and the one it's crushing
    shape(p, [(4, 50), (36, 48), (37, 76), (5, 78)], M); p.poly([(28, 49), (36, 48), (36, 76), (28, 77)], D); p.rect(17, 49, 5, 28, L); runs(p, D, (6, 64, 9), (7, 70, 6)); p.line([(4, 57), (28, 55)], D)
    p.art(8, 60, ['x.x.xxx', 'xxx..x.', 'x.x..x.'], {'x': X}); shape(p, [(4, 50), (0, 45), (12, 43), (16, 49)], L); shape(p, [(36, 48), (43, 45), (30, 42), (24, 48)], M)
    # what's looking out of it: a fishing rod, a rolled-up rug, a bear
    p.line([(29, 47), (41, 6)], L); p.line(curve([(41, 6), (47, 14), (46, 26)]), FAINT); p.rect(45, 26, 3, 3, R)
    shape(p, [(4, 46), (1, 20), (8, 18), (12, 45)], RD); p.line([(4, 22), (7, 44)], R); p.ell(1, 17, 8, 5, R); p.ell(3, 18, 4, 3, X)
    p.art(12, 33, ['.ll....ll.', 'lwwllllwwl', 'lwllllllwl', '.lllllllm.', '.lkllllkm.', '.llwwwwlm.', '..lwkkwm..', '..mwwwwm..', '.mllllllm.', 'mllmmmmllm', 'mll....llm'], {'l': M, 'w': L, 'k': K, 'm': D})
    # the small ones beside it
    shape(p, [(33, 58), (54, 57), (55, 78), (34, 79)], L); p.poly([(48, 58), (54, 57), (55, 77), (49, 78)], M); p.rect(41, 58, 3, 20, RD); runs(p, RD, (34, 67, 14)); runs(p, X, (49, 66, 6)); p.line([(42, 58), (37, 53), (40, 52), (43, 57)], R); p.line([(43, 58), (48, 52), (50, 54), (44, 58)], R)
    p.art(20, 68, ['.ddddd', 'dlllld'], {'d': X, 'l': M})
    return p


def statue():
    """Armour with nobody in it, standing as straight as it can."""
    p = Pix(42, 100)
    shape(p, [(5, 90), (37, 90), (39, 94), (39, 99), (3, 99), (3, 94)], M); p.poly([(6, 91), (36, 91), (38, 94), (4, 94)], L); runs(p, D, (6, 97, 9), (23, 97, 11))
    for x in (12, 22):
        shape(p, [(x, 60), (x + 8, 60), (x + 7, 74), (x + 8, 88), (x - 2, 90), (x - 1, 85), (x + 1, 74)], M); p.rect(x + 5, 62, 2, 25, D); p.ell(x + 1, 71, 6, 5, L); p.line([(x, 80), (x + 1, 86)], L)
    # the halberd, leaning on him more than he's holding it
    p.line([(36, 90), (33, 8)], O, 3); p.line([(36, 90), (33, 8)], D); shape(p, [(32, 8), (32, 1), (35, 5), (35, 22), (32, 22)], L); shape(p, [(35, 9), (41, 6), (41, 19), (35, 16)], M); p.line([(40, 8), (40, 17)], W)
    shape(p, [(9, 36), (14, 32), (28, 32), (33, 36), (31, 50), (28, 60), (30, 67), (21, 64), (12, 67), (13, 60), (10, 49)], M); p.poly([(12, 36), (16, 33), (20, 34), (19, 52), (14, 50)], L); p.poly([(27, 34), (32, 37), (30, 50), (27, 59), (25, 52)], D); p.line([(13, 55), (29, 55)], X); p.line([(13, 60), (28, 60)], D); p.rect(20, 53, 3, 4, G)
    shape(p, [(5, 38), (8, 33), (13, 34), (13, 41), (8, 43)], L); shape(p, [(5, 43), (9, 43), (10, 54), (13, 59), (10, 62), (6, 58)], M); p.line([(6, 44), (7, 56)], L)
    shape(p, [(28, 34), (34, 34), (37, 39), (35, 43), (29, 41)], M); shape(p, [(32, 43), (36, 43), (37, 52), (32, 54)], D); shape(p, [(31, 51), (38, 50), (38, 56), (32, 57)], L)
    shape(p, [(12, 30), (12, 18), (15, 13), (21, 11), (27, 13), (30, 18), (30, 30), (25, 33), (17, 33)], M); p.poly([(13, 28), (13, 19), (16, 14), (20, 13), (18, 20), (17, 31)], L); p.rect(13, 21, 16, 3, K); dots(p, W, (17, 22), (24, 22)); p.line([(21, 24), (21, 32)], X); dots(p, X, (24, 27), (26, 27), (24, 29), (26, 29), (18, 27), (18, 29))
    # a moth lives in the plume
    shape(p, [(20, 11), (18, 5), (23, 1), (31, 2), (36, 8), (37, 17), (33, 13), (28, 9), (24, 11)], RD); p.poly([(21, 9), (20, 5), (24, 2), (30, 4), (26, 6)], R); p.art(4, 11, ['l.l', 'lwl', '.m.'], {'l': L, 'w': W, 'm': M})
    return p


def pot():
    """A sunflower with nothing to turn to."""
    p = Pix(38, 62)
    p.line([(18, 44), (17, 36), (20, 28), (19, 20)], O, 4); p.line([(18, 44), (17, 36), (20, 28), (19, 20)], M, 2)
    shape(p, [(18, 38), (26, 29), (33, 28), (35, 31), (29, 37), (20, 41)], M); p.line([(21, 38), (31, 31)], D)
    shape(p, [(17, 42), (9, 32), (3, 32), (2, 36), (8, 42), (16, 45)], M); p.line([(15, 42), (5, 35)], D)
    for x, y, r in ((13, 1, 9), (22, 2, 8), (27, 9, 9), (24, 17, 8), (15, 20, 9), (6, 17, 8), (3, 8, 8), (6, 2, 8)):
        shape(p, [(x, y + r // 2), (x + 2, y), (x + r - 2, y + 1), (x + r, y + r // 2), (x + r - 2, y + r), (x + 2, y + r - 1)], R); p.line([(x + 2, y + 2), (x + r - 3, y + 2)], L)
    shape(p, [(11, 13), (14, 8), (20, 7), (25, 11), (26, 17), (22, 21), (15, 21), (11, 18)], D, smooth=True)
    p.line([(14, 14), (17, 15)], K); p.line([(20, 15), (23, 13)], K); p.line([(16, 18), (19, 17), (21, 18)], K); dots(p, X, (14, 10), (18, 9), (22, 11), (13, 17), (24, 17))
    shape(p, [(6, 42), (31, 42), (32, 47), (29, 48), (27, 60), (10, 60), (8, 48), (5, 47)], M); p.poly([(7, 43), (30, 43), (31, 45), (6, 45)], L); p.poly([(20, 49), (28, 49), (26, 59), (18, 59)], D); p.line([(12, 50), (14, 54), (12, 57)], X)
    return p


# ---------------------------------------------------------------- flat on the floor, or on a wall that isn't there

def rug():
    p = Pix(78, 46)
    p.rect(1, 1, 76, 44, D); p.rect(3, 3, 72, 40, M); p.rect(4, 4, 70, 38, D)
    for x in range(1, 77, 3):
        dots(p, D, (x, 0)) if x % 2 else None; dots(p, D, (x + 1, 45)) if x % 4 else None
    # the house, asleep, between two keys
    p.poly([(39, 7), (45, 12), (45, 9), (49, 9), (49, 16), (54, 20), (51, 21), (51, 35), (27, 35), (27, 21), (24, 20), (32, 13)], L)
    p.poly([(39, 7), (54, 20), (51, 21), (39, 11), (27, 21), (24, 20)], W); runs(p, D, (31, 25, 5), (42, 25, 5)); dots(p, D, (30, 24), (36, 24), (41, 24), (47, 24))
    p.poly([(36, 35), (36, 30), (38, 28), (41, 28), (42, 30), (42, 35)], D); p.dot(40, 32, W); runs(p, M, (28, 33, 6), (44, 34, 6), (45, 30, 4))
    for s in (0, 1):
        q = Pix(78, 46)
        q.ell(6, 16, 9, 8, M); q.ell(9, 18, 3, 4, D); q.rect(14, 19, 8, 2, M); q.rect(17, 21, 2, 3, M); q.rect(20, 21, 2, 2, M); q.line([(7, 18), (9, 16)], L)
        if s:
            q.im = q.im.transpose(0)
        p.paste(q, 0, s)
    runs(p, M, (22, 39, 14), (39, 39, 5), (47, 39, 9))
    return p


def wob(p, pts, col, seed, faint=None, stray=1):
    """A long line drawn by hand: it strays a pixel now and then, never for long, and goes thin in places."""
    r = random.Random(seed)
    for (x0, y0), (x1, y1) in zip(pts, pts[1:]):
        n = max(abs(x1 - x0), abs(y1 - y0), 1)
        flat = abs(x1 - x0) >= abs(y1 - y0)
        off, hold, tone = 0, r.randint(7, 20), col
        for i in range(n + 1):
            hold -= 1
            if hold <= 0:
                off = 0 if off else r.choice((-stray, stray)) if 4 < i < n - 5 else 0
                hold = r.randint(6, 14) if off else r.randint(14, 30)
                tone = faint if faint and r.random() < .3 else col
            x, y = round(x0 + (x1 - x0) * i / n), round(y0 + (y1 - y0) * i / n)
            p.dot(x + (0 if flat else off), y + (off if flat else 0), tone)


def window():
    """The moon, and the tree outside. It's always this time."""
    p = Pix(80, 72)
    # moon: not quite full, blotched, with a scrap of cloud over it
    p.poly(curve([(43, 24), (45, 18), (51, 15), (57, 17), (60, 23), (58, 30), (52, 33), (46, 31), (43, 27), (43, 24)], 6), '#cfc3ee')
    p.poly([(57, 17), (60, 23), (58, 30), (52, 33), (48, 32), (54, 30), (57, 25)], '#a99bd3'); p.poly([(46, 20), (49, 18), (50, 21), (47, 23)], '#b9aadf'); p.rect(52, 22, 3, 2, '#b9aadf'); dots(p, '#b9aadf', (48, 27), (49, 28), (50, 28), (54, 19), (46, 25))
    p.line([(40, 27), (46, 27), (49, 28), (55, 28)], '#000000'); p.line([(41, 28), (45, 28), (49, 29)], FAINT)
    # what's left of a tree: it leans, it's bare on one side, and one clump hasn't noticed
    trunk = lambda pts, w: p.line(pts, FAINT, w)
    trunk([(24, 60), (25, 50), (28, 42), (28, 35), (32, 28)], 5); trunk([(32, 28), (36, 22), (37, 17)], 3); trunk([(35, 23), (42, 20), (47, 21)], 2); trunk([(42, 20), (44, 16)], 1)
    trunk([(28, 37), (23, 31), (22, 25)], 3); trunk([(22, 27), (19, 22)], 1); trunk([(22, 26), (25, 20), (24, 16)], 1); trunk([(27, 45), (33, 42), (37, 43)], 2)
    p.poly([(20, 60), (23, 56), (28, 56), (32, 60)], FAINT)
    p.line([(28, 58), (28, 51), (31, 43), (31, 36), (34, 30), (38, 23), (38, 18)], LINE); p.line([(38, 21), (43, 19), (47, 20)], LINE); p.line([(25, 33), (24, 30), (24, 26)], LINE); p.line([(32, 41), (36, 42)], LINE)
    dots(p, FAINT2, (25, 55), (26, 48), (27, 47), (29, 40), (28, 39), (31, 32), (26, 52))
    p.poly([(33, 46), (34, 41), (38, 39), (41, 40), (45, 39), (48, 43), (46, 47), (42, 47), (40, 50), (36, 49)], FAINT); p.line([(36, 40), (38, 38), (41, 39), (45, 38), (48, 41), (49, 44), (47, 47)], LINE); runs(p, FAINT2, (37, 46, 4), (42, 44, 3), (38, 42, 2)); dots(p, LINE, (40, 43), (44, 41), (43, 53), (47, 57))
    # the ground, and grass that isn't cut
    p.line([(13, 60), (19, 59)], LINE); p.line([(33, 59), (44, 60), (52, 58), (65, 59)], LINE); p.line([(54, 58), (53, 54)], LINE); p.line([(56, 58), (58, 55)], LINE); p.line([(16, 59), (15, 56)], LINE)
    # frame, and the bars, which stop where there's something better to look at
    wob(p, [(11, 10), (68, 9), (69, 63), (10, 64), (11, 10)], LINE, 1, GHOST); wob(p, [(14, 13), (65, 12), (66, 60)], LINE, 2, GHOST); wob(p, [(14, 13), (13, 60)], LINE, 2)
    p.line([(50, 13), (50, 15)], LINE); p.line([(50, 33), (50, 39)], LINE); p.line([(50, 48), (51, 59)], LINE); p.line([(49, 36), (65, 37)], LINE); p.line([(51, 38), (65, 39)], FAINT); p.line([(14, 37), (22, 37)], LINE)
    # sill
    wob(p, [(6, 65), (73, 65), (75, 69), (4, 70), (6, 65)], LINE, 3, GHOST); p.line([(9, 67), (31, 67)], FAINT); p.ell(60, 62, 6, 4, LINE); p.dot(62, 63, '#000000')
    # the rod, and what the moths have left of the curtains
    wob(p, [(2, 4), (77, 4)], LINE, 9); p.ell(0, 2, 4, 5, LINE); p.ell(76, 1, 4, 5, LINE)
    left = curve([(3, 5), (5, 20), (8, 31), (3, 42), (5, 50), (1, 57)]); right = curve([(16, 5), (17, 14), (12, 25), (14, 35), (9, 43), (6, 53), (1, 57)])
    p.poly(left + right[::-1], '#000000'); p.poly(left + right[::-1], FAINT2); p.line(left, LINE); p.line(right, LINE); p.line(curve([(9, 5), (11, 16), (9, 27), (7, 38)]), GHOST); p.line([(7, 45), (4, 52)], GHOST)
    left = curve([(64, 5), (63, 13), (67, 22), (65, 29), (70, 37), (76, 42)]); right = curve([(77, 5), (76, 17), (79, 27), (74, 35), (76, 42)])
    p.poly(left + right[::-1], '#000000'); p.poly(left + right[::-1], FAINT2); p.line(left, LINE); p.line(right, LINE); p.line(curve([(71, 5), (70, 15), (73, 25)]), GHOST); p.ell(69, 28, 3, 3, '#000000')
    return p


def shelf():
    p = Pix(64, 48)
    for x0, y, w in ((1, 20, 60), (4, 42, 57)):
        shape(p, [(x0 + 3, y - 3), (x0 + w - 4, y - 3), (x0 + w, y + 1), (x0 + w, y + 3), (x0, y + 3), (x0, y + 1)], L); p.poly([(x0, y + 1), (x0 + w, y + 1), (x0 + w, y + 2), (x0, y + 2)], M)
        for x in (x0 + 8, x0 + w - 14):
            shape(p, [(x, y + 4), (x + 6, y + 4), (x + 4, y + 6), (x, y + 6)], D)
    # what somebody kept: a potion, a clay pot with a crack, a slime in a jar, a crown that's too small
    p.art(6, 6, ['...kk...', '..kddk..', '..kllk..', '..klwk..', '.klwwmk.', 'klwrrrmk', 'krrrrrmk', 'krrdrrmk', 'krrrrmmk', '.krmmmk.', '..kkkk..'], {'k': O, 'd': D, 'l': L, 'w': W, 'r': R, 'm': RD})
    shape(p, [(19, 9), (18, 6), (30, 6), (29, 9), (32, 13), (30, 18), (19, 18), (16, 13)], M); p.poly([(27, 10), (31, 13), (29, 17), (25, 17)], D); runs(p, L, (19, 7, 10)); p.line([(20, 11), (22, 13), (21, 15), (23, 17)], X); p.line([(18, 12), (19, 11)], W)
    p.line([(18, 5), (15, 3), (14, 6)], D)
    shape(p, [(36, 18), (36, 8), (38, 6), (48, 6), (50, 8), (50, 18)], X, line=LINE, foot=O); p.rect(38, 4, 10, 3, D); shape(p, [(38, 17), (39, 13), (42, 11), (46, 12), (48, 17)], M, line=None); dots(p, K, (41, 14), (45, 14)); p.line([(41, 12), (43, 12)], W); p.line([(38, 9), (38, 13)], LINE)
    p.art(53, 12, ['l..l..l', 'll.l.ll', 'lwlllml', 'mmmmmmm'], {'l': L, 'w': W, 'm': D})
    # below: a heart in a jar, books, a frame turned to the wall, string
    p.art(9, 27, ['..kkkkkk..', '.kddddddk.', '..kkkkkk..', '.k......k.', 'k..rr.rr.k', 'k.rwrrrrrk', 'k.rrrrrdrk', 'k..rrrrd.k', 'k...rrd..k', 'k....d...k', '.kkkkkkkk.'], {'k': LINE, 'd': D, 'r': R, 'w': W})
    for x, w, h, a, b in ((24, 4, 11, M, D), (29, 3, 9, RD, X), (33, 5, 12, L, M)):
        slab(p, x - 1, 39 - h, w + 2, h + 1, a, r=0); p.rect(x + w - 1, 41 - h, 1, h - 2, b); runs(p, b, (x, 43 - h, w))
    shape(p, [(41, 39), (45, 28), (55, 30), (54, 39)], D); p.line([(46, 31), (52, 38)], X); p.line([(52, 32), (45, 37)], X)
    p.line(curve([(57, 38), (59, 42), (57, 46), (60, 47)]), LINE)
    return p


def picture():
    """The Owner. Whoever painted it never got a good look."""
    p = Pix(40, 46)
    wob(p, [(2, 2), (37, 1), (38, 43), (1, 44), (2, 2)], LINE, 4, FAINT); wob(p, [(6, 6), (33, 5), (34, 39), (5, 40), (6, 6)], LINE, 5, FAINT)
    p.line(curve([(13, 21), (12, 14), (17, 10), (24, 10), (28, 15), (27, 22), (22, 27), (17, 26), (13, 21)], 5), LINE); p.line(curve([(8, 39), (10, 31), (17, 28), (23, 28), (30, 32), (32, 38)], 5), LINE)
    p.line([(12, 15), (14, 8), (19, 11), (23, 6), (25, 11), (30, 11), (27, 16)], LINE); p.line([(16, 18), (24, 18)], FAINT); p.line([(15, 20), (25, 21)], FAINT); p.line([(17, 22), (23, 23)], FAINT)
    p.line([(17, 32), (20, 36), (24, 31)], LINE)
    return p


def star(r, seed):
    """Scratched in: no two points the same, and the ends cross."""
    q = random.Random(seed)
    n = r * 2 + 3
    p = Pix(n, n)
    m = r + 1
    turn = q.uniform(-.3, .3)
    pts = [(m + (r * q.uniform(.8, 1.08)) * math.sin(i * 4 * math.pi / 5 + turn), m - (r * q.uniform(.8, 1.08)) * math.cos(i * 4 * math.pi / 5 + turn)) for i in range(5)]
    pts = [(round(x), round(y)) for x, y in pts]
    p.line(pts + [pts[0]], LINE if r > 4 else FAINT)
    if r > 5:
        a, b = pts[q.randrange(5)], pts[q.randrange(5)]
        p.dot(a[0], a[1], W); p.dot(b[0], b[1], L)
    return p


def lantern():
    """On a chain from a ceiling nobody can see. It's the one warm thing in the room."""
    p = Pix(22, 96)
    for i, y in enumerate(range(0, 66, 5)):
        x = 10 + (1 if i in (4, 5, 6) else 0)
        if i % 2:
            p.rect(x, y, 1, 5, FAINT)
        else:
            p.rect(x - 1, y, 3, 5, FAINT); p.rect(x, y + 1, 1, 3, '#000000')
    p.line([(7, 71), (8, 66), (11, 64), (14, 67), (14, 71)], D)
    shape(p, [(3, 74), (7, 70), (15, 70), (19, 74), (17, 76), (5, 76)], M); p.line([(7, 71), (13, 71)], L)
    shape(p, [(5, 77), (17, 77), (18, 88), (15, 90), (7, 90), (4, 88)], GD); p.poly([(7, 78), (15, 78), (16, 87), (14, 89), (8, 89), (6, 87)], G); p.poly([(9, 88), (9, 84), (11, 79), (13, 84), (13, 88)], W)
    p.line([(8, 77), (7, 89)], D); p.line([(15, 77), (15, 89)], D)
    shape(p, [(5, 90), (17, 90), (19, 93), (3, 93)], M); runs(p, L, (6, 90, 9)); dots(p, D, (11, 94), (11, 95))
    return p


def boards(w, h, seed):
    """The wall behind it all, where it still shows: a few courses of brick, brighter in the middle of each, not joined up."""
    r = random.Random(seed)
    p = Pix(w, h)
    y = 0
    while y < h - 2:
        reach = int(w * (.45 + .5 * r.random()))
        x = r.randint(0, 5)
        while x < reach:
            n = r.randint(6, 19)
            p.rect(x, y, min(n, reach - x), 1, FAINT2)
            if n > 9:
                p.rect(x + 2 + n % 3, y, min(n - 5, reach - x - 4), 1, FAINT)
            if r.random() < .4:
                p.rect(min(x + n - 1, reach), y, 1, r.randint(4, 6), FAINT2 if r.random() < .5 else FAINT)
            x += n + r.choice((0, 0, 2, 5, 9))
        y += r.choice((6, 6, 7))
    return p


# ------------------------------------------------------------------ the rest of the house

def door():
    """One of too many. The mat's been wiped on, the bell pull's been pulled off."""
    p = Pix(50, 92)
    shape(p, [(2, 90), (2, 14), (6, 7), (16, 2), (32, 3), (42, 8), (47, 15), (47, 90), (40, 90), (40, 18), (9, 18), (9, 90)], M); p.line([(4, 88), (4, 15), (9, 8), (17, 4), (30, 5)], L); p.line([(45, 88), (45, 17)], D)
    shape(p, [(20, 4), (22, 0), (27, 0), (29, 4), (26, 9), (23, 9)], L); p.dot(24, 3, X); p.dot(25, 3, X)
    shape(p, [(9, 18), (40, 18), (40, 89), (9, 89)], D); p.rect(10, 19, 2, 69, M)
    for y, h in ((23, 24), (52, 30)):
        for x in (14, 27):
            slab(p, x, y, 10, h, X, line=K, foot=M); p.rect(x + 2, y + 2, 6, h - 5, D); p.rect(x + 2, y + 2, 1, h - 5, M); runs(p, X, (x + 3, y + h // 2, 3))
    p.ell(34, 52, 5, 5, GD); dots(p, G, (35, 53), (36, 53), (35, 54)); p.dot(36, 59, K); p.dot(36, 60, K)
    p.line([(22, 43), (25, 47), (23, 51)], X); p.rect(12, 86, 27, 2, X); runs(p, G, (15, 88, 21)); dots(p, GD, (13, 88), (37, 88))
    p.line([(44, 30), (45, 41), (44, 47)], R); p.art(42, 47, ['.r.', 'rrr', 'r.r'], {'r': RD})
    return p


def cupboard():
    """The good plates. There's one that's been glued, turned to the wall."""
    p = Pix(60, 94)
    shape(p, [(4, 12), (10, 6), (22, 5), (29, 1), (36, 5), (48, 6), (55, 12), (55, 16), (4, 16)], L); runs(p, M, (6, 14, 47)); p.line([(12, 9), (24, 8)], W)
    slab(p, 5, 15, 49, 42, M); p.rect(9, 18, 41, 37, K); p.rect(9, 18, 41, 2, X); p.rect(9, 18, 2, 37, X)
    for y in (35, 54):
        p.rect(9, y, 41, 2, L); p.rect(9, y + 2, 41, 1, D)
    for x, y, r, a, b in ((17, 27, 7, W, L), (31, 28, 6, R, RD), (43, 27, 7, L, M), (18, 47, 6, L, M)):
        p.ell(x - r, y - r, r * 2 + 1, r * 2 + 1, a); p.ell(x - r + 3, y - r + 3, r * 2 - 5, r * 2 - 5, b); p.line([(x - 3, y + r - 1), (x + 3, y + r - 1)], b)
    p.line([(40, 22), (43, 27), (41, 32)], K); p.line([(43, 27), (47, 28)], K)
    for i, x in enumerate((29, 36, 43)):
        shape(p, [(x, 46 + i % 2), (x + 5, 46 + i % 2), (x + 4, 53), (x + 1, 53)], W, line=D, foot=D); p.dot(x + 6, 49, L); p.dot(x + 3, 49, R)
    shape(p, [(2, 57), (57, 57), (59, 60), (59, 64), (0, 64), (0, 60)], L); p.rect(1, 62, 58, 2, M)
    shape(p, [(4, 64), (55, 64), (55, 88), (52, 93), (46, 90), (13, 90), (7, 93), (4, 88)], M)
    for x in (8, 32):
        slab(p, x, 67, 20, 19, D, line=X, foot=L); p.ell(x + 5, 70, 10, 12, M); p.ell(x + 7, 72, 7, 8, D); p.dot(x + (17 if x < 20 else 2), 76, G)
    p.poly([(26, 66), (32, 66), (33, 80), (30, 77), (27, 82)], W); p.line([(31, 67), (31, 77)], L); runs(p, R, (27, 72, 5), (27, 75, 5))
    return p


def barrel():
    p = Pix(40, 50)
    shape(p, [(6, 12), (31, 12), (35, 22), (35, 36), (31, 47), (6, 47), (2, 36), (2, 22)], M); p.poly([(26, 13), (31, 13), (34, 22), (34, 36), (30, 46), (25, 46), (28, 30)], D); p.line([(8, 14), (5, 24), (5, 35), (8, 45)], L)
    for x in (13, 20):
        p.line([(x, 14), (x - 1, 30), (x, 45)], D)
    for y in (18, 38):
        shape(p, [(3, y), (34, y), (35, y + 4), (2, y + 4)], X); runs(p, L, (5, y + 1, 9)); dots(p, L, (22, y + 2), (30, y + 2))
    shape(p, [(5, 11), (10, 8), (27, 8), (32, 11), (27, 14), (10, 14)], L); p.line([(10, 11), (27, 11)], M)
    # a tap, what it's dripped, and a mug left to catch it
    p.rect(15, 29, 6, 3, GD); p.rect(13, 30, 3, 5, GD); p.rect(17, 26, 2, 4, G); p.dot(14, 37, R)
    shape(p, [(9, 41), (17, 41), (16, 48), (10, 48)], L); dots(p, D, (18, 43), (19, 44), (18, 46)); runs(p, R, (10, 41, 7))
    p.art(20, 1, ['..www..', '.wllkw.', 'wwlkkww', 'wwwwwww', '.lllll.'], {'w': W, 'l': L, 'k': K})
    return p


def sofa():
    """Somebody has slept on it, and folded the blanket."""
    p = Pix(84, 50)
    shape(p, [(8, 34), (7, 14), (12, 7), (24, 4), (34, 7), (42, 3), (52, 6), (62, 4), (72, 8), (76, 15), (75, 34)], R); p.poly([(10, 34), (10, 20), (74, 18), (74, 34)], RD); p.line([(13, 9), (24, 6), (33, 9)], W)
    for x, y in ((22, 14), (35, 16), (49, 14), (62, 15)):
        p.dot(x, y, K); p.line([(x - 3, y - 4), (x, y), (x + 4, y - 3)], RD); p.line([(x - 2, y + 4), (x, y + 1), (x + 3, y + 5)], X)
    shape(p, [(13, 27), (40, 26), (42, 31), (41, 38), (13, 38)], R); shape(p, [(42, 27), (70, 26), (71, 38), (42, 38)], R); p.rect(14, 34, 27, 3, RD); p.rect(43, 34, 27, 3, RD); p.line([(50, 29), (56, 31), (62, 29)], RD)
    for x in (1, 69):
        shape(p, [(x, 25), (x + 3, 19), (x + 10, 19), (x + 13, 25), (x + 12, 43), (x + 1, 43)], M); p.ell(x + 3, 21, 8, 8, L); p.ell(x + 5, 23, 4, 4, D); p.rect(x + 9, 30, 2, 12, D)
    shape(p, [(12, 38), (71, 38), (71, 44), (12, 44)], M); runs(p, D, (14, 42, 55)); runs(p, L, (15, 39, 20))
    for x in (4, 22, 58, 75):
        p.rect(x, 44, 4, 5, X); p.dot(x + 1, 45, D)
    shape(p, [(47, 20), (66, 21), (67, 29), (46, 28)], W); p.line([(47, 24), (66, 25)], L); p.line([(52, 21), (51, 28)], M); p.line([(60, 21), (60, 28)], M)
    shape(p, [(15, 19), (24, 16), (29, 24), (20, 28)], L); p.line([(18, 20), (25, 24)], M); p.line([(20, 27), (24, 18)], M)
    dots(p, W, (31, 45), (33, 46), (32, 47), (37, 46))
    return p


def coats():
    """Coats of everyone who's ever visited. They're all the same coat."""
    p = Pix(38, 88)
    p.rect(17, 6, 5, 78, O); p.rect(18, 6, 2, 78, M); p.rect(20, 6, 1, 78, D); shape(p, [(17, 5), (16, 2), (19, 0), (22, 2), (21, 5)], L)
    for pts in ([(18, 12), (10, 11), (7, 7)], [(20, 12), (28, 11), (31, 6)], [(18, 20), (11, 21), (8, 17)], [(20, 20), (29, 21), (32, 17)]):
        p.line(pts, O, 3); p.line(pts, M)
    shape(p, [(9, 9), (15, 14), (17, 30), (16, 56), (11, 54), (6, 57), (2, 53), (3, 30), (5, 16)], RD); p.poly([(5, 17), (9, 11), (10, 30), (8, 54), (4, 52), (4, 30)], R); p.line([(12, 16), (13, 52)], X); dots(p, G, (11, 24), (11, 31), (11, 38))
    shape(p, [(28, 13), (33, 18), (36, 34), (35, 62), (30, 59), (25, 63), (21, 59), (22, 36), (24, 18)], D); p.poly([(24, 20), (28, 15), (28, 36), (26, 60), (22, 58), (23, 36)], M); p.line([(31, 20), (32, 57)], X); shape(p, [(25, 36), (31, 36), (31, 42), (25, 42)], M, line=X, foot=X); p.art(26, 32, ['w.w', '.w.', 'www', 'www'], {'w': W})
    shape(p, [(24, 9), (25, 3), (34, 3), (35, 9)], X); shape(p, [(20, 9), (38, 9), (37, 12), (21, 12)], X); runs(p, R, (25, 8, 10))
    for pts in ([(18, 80), (9, 86), (6, 85)], [(20, 80), (30, 86), (33, 85)], [(19, 80), (19, 87)]):
        p.line(pts, O, 4); p.line(pts, M, 2)
    p.line([(33, 62), (34, 84)], L); p.line([(34, 62), (33, 58), (30, 58)], L)
    return p


def globe():
    p = Pix(40, 58)
    p.line([(3, 26), (5, 38), (13, 45), (24, 46)], O, 4); p.line([(3, 26), (5, 38), (13, 45), (24, 46)], GD, 2); p.line([(3, 14), (3, 26)], GD, 2)
    p.ell(5, 5, 32, 32, O); p.ell(6, 6, 30, 30, M); p.poly([(33, 14), (35, 22), (31, 31), (23, 35), (14, 34), (24, 30), (30, 22)], D); p.ell(11, 9, 5, 3, W)
    shape(p, [(12, 14), (19, 11), (22, 15), (19, 19), (21, 24), (17, 28), (14, 22), (11, 19)], R, line=RD, foot=RD); shape(p, [(26, 14), (31, 17), (31, 23), (27, 22)], R, line=RD, foot=RD); p.line([(23, 29), (28, 27)], R); dots(p, W, (17, 17)); p.line([(16, 16), (18, 18)], W); p.line([(18, 16), (16, 18)], W)
    p.line([(18, 3), (21, 0), (23, 3)], G); shape(p, [(17, 45), (23, 45), (22, 50), (30, 53), (32, 57), (8, 57), (10, 53), (18, 50)], M); runs(p, L, (12, 53, 14)); runs(p, D, (10, 56, 20))
    return p


def candles():
    """Five arms. The second one bent when somebody hung a hat on it."""
    p = Pix(36, 66)
    p.rect(16, 18, 4, 40, O); p.rect(17, 18, 1, 40, L); p.rect(18, 18, 1, 40, D); p.ell(14, 30, 8, 6, O); p.ell(15, 31, 6, 4, M); p.ell(15, 46, 6, 5, O); p.ell(16, 47, 4, 3, M)
    for pts in ([(17, 34), (8, 33), (4, 26)], [(17, 30), (12, 28), (10, 23)], [(19, 34), (28, 33), (32, 27)], [(19, 30), (24, 28), (26, 20)]):
        q = curve(pts, 6); p.line(q, O, 3); p.line(q, M)
    for x, y, h in ((2, 25, 9), (9, 22, 6), (16, 18, 11), (25, 19, 7), (30, 26, 10)):
        shape(p, [(x - 1, y), (x + 5, y), (x + 4, y + 2), (x, y + 2)], M); p.rect(x, y - h, 4, h, W); p.rect(x + 3, y - h + 1, 1, h - 1, L); p.dot(x - 1, y - 2, W)
        p.art(x, y - h - 6, ['..g.', '.gg.', '.wg.', 'gwwg', '.wg.', '.k..'], {'g': G, 'w': W, 'k': K})
    shape(p, [(16, 57), (20, 57), (22, 60), (30, 62), (31, 65), (5, 65), (6, 62), (14, 60)], M); runs(p, L, (9, 62, 12)); runs(p, D, (8, 64, 20))
    return p


def seat():
    """A dining chair, from behind the one who'll sit in it."""
    p = Pix(28, 38)
    shape(p, [(5, 24), (5, 6), (8, 2), (13, 0), (18, 2), (21, 6), (21, 24)], M); shape(p, [(8, 20), (8, 8), (11, 4), (15, 4), (18, 8), (18, 20)], RD, line=X, foot=X); p.poly([(9, 18), (9, 9), (12, 5), (14, 5), (11, 12), (11, 19)], R); dots(p, G, (13, 11), (13, 1)); p.line([(6, 7), (9, 3)], L)
    shape(p, [(3, 23), (23, 23), (25, 28), (24, 31), (2, 31), (1, 28)], R); p.rect(3, 28, 21, 2, RD); runs(p, W, (6, 24, 7))
    for x in (3, 20):
        shape(p, [(x, 31), (x + 4, 31), (x + 3, 37), (x + 1, 37)], D)
    return p


def longtable():
    """It was made for more people than have ever come."""
    p = Pix(276, 58)
    for x in (14, 92, 176, 254):
        shape(p, [(x, 34), (x + 9, 34), (x + 7, 44), (x + 9, 57), (x, 57), (x + 2, 44)], D)
    shape(p, [(6, 12), (270, 11), (275, 17), (275, 27), (270, 31), (5, 31), (0, 27), (0, 17)], W)
    q = random.Random(8)
    hem = [(1, 26)]
    for x in range(8, 274, 9):
        hem.append((x, 38 + q.randint(0, 5) - (3 if x % 27 < 9 else 0)))
    shape(p, hem + [(274, 26)], L); p.poly([(1, 26), (274, 26), (270, 30), (5, 30)], W)
    for i, x in enumerate(range(14, 270, 18)):
        p.line([(x, 31), (x + (i % 3 - 1), 38)], M); dots(p, R, (x + 8, 34), (x + 9, 33), (x + 10, 34), (x + 9, 35))
    # places for everyone, a different amount of care taken over each
    for i, x in enumerate((18, 58, 98, 138, 178, 218, 258)):
        shape(p, [(x - 9, 22), (x - 5, 19), (x + 5, 19), (x + 9, 22), (x + 5, 25), (x - 5, 25)], L, line=M, foot=M); runs(p, W, (x - 5, 21, 8 + i % 3))
        p.line([(x - 12, 19), (x - 12 + i % 2, 25)], D); p.line([(x + 12, 19), (x + 12 - i % 3, 25)], D)
    for x in (38, 198):
        shape(p, [(x - 2, 16), (x - 2, 6), (x + 2, 6), (x + 2, 16)], W, line=L, foot=L); p.art(x - 1, 0, ['.g.', 'ggg', 'gwg', '.g.', '.k.'], {'g': G, 'w': W, 'k': K}); shape(p, [(x - 6, 15), (x + 6, 15), (x + 3, 18), (x - 3, 18)], M)
    # a bird that's been carved down to the wing, a pudding, a bowl of plums
    shape(p, [(72, 17), (75, 10), (83, 7), (92, 9), (96, 14), (102, 11), (104, 13), (98, 18)], GD, smooth=False); p.poly([(76, 13), (82, 8), (89, 9), (82, 12)], G); shape(p, [(68, 17), (104, 17), (100, 20), (72, 20)], L)
    shape(p, [(120, 16), (122, 8), (128, 4), (136, 5), (140, 10), (141, 16)], R); p.poly([(120, 9), (127, 3), (137, 4), (141, 10), (137, 9), (134, 12), (130, 9), (126, 12), (123, 9)], W); p.ell(128, 1, 4, 4, RD); runs(p, L, (117, 17, 28))
    shape(p, [(210, 11), (228, 11), (225, 18), (213, 18)], M); [p.ell(x, y, 6, 6, a) for x, y, a in ((211, 6, RD), (217, 5, D), (222, 7, RD), (216, 2, RD))]; dots(p, W, (212, 7), (218, 3), (223, 8))
    return p


def roundtable():
    p = Pix(76, 46)
    shape(p, [(33, 26), (43, 26), (42, 36), (52, 41), (53, 45), (23, 45), (24, 41), (34, 36)], D); p.rect(35, 28, 2, 9, M)
    q = Pix(76, 46); q.ell(1, 4, 74, 28, O); q.ell(2, 5, 72, 26, L); p.im.alpha_composite(q.im); p.line(curve([(3, 21), (18, 29), (38, 31), (58, 29), (73, 21)]), M, 2)
    q = Pix(76, 46); q.ell(14, 8, 48, 17, D); q.ell(15, 8, 46, 16, R); q.ell(19, 10, 38, 11, W); p.im.alpha_composite(q.im); dots(p, RD, (22, 21), (31, 23), (41, 23), (52, 21))
    shape(p, [(32, 8), (33, 3), (41, 3), (43, 8), (41, 15), (34, 15)], M); p.line([(43, 6), (47, 4), (47, 2)], M); p.line([(32, 6), (29, 7), (32, 12)], M); runs(p, L, (34, 4, 6)); p.dot(37, 1, G); p.rect(36, 2, 3, 1, D)
    for x, y in ((21, 14), (50, 13)):
        shape(p, [(x, y), (x + 6, y), (x + 5, y + 4), (x + 1, y + 4)], W, line=M, foot=M); p.dot(x + 7, y + 2, M)
    p.line(curve([(38, 0), (36, -4)]), FAINT)
    return p


def gate():
    """Double doors, and a bar across them that's really a spoon."""
    p = Pix(48, 66)
    shape(p, [(1, 65), (1, 16), (6, 7), (16, 2), (24, 0), (32, 2), (42, 7), (46, 16), (46, 65)], M); p.line([(3, 62), (3, 17), (8, 9), (17, 4)], L)
    shape(p, [(6, 64), (6, 18), (11, 11), (23, 7), (23, 64)], D, line=X); shape(p, [(24, 64), (24, 7), (36, 11), (41, 18), (41, 64)], D, line=X)
    for x in (9, 27):
        slab(p, x, 22, 11, 16, X, line=K, foot=M); slab(p, x, 43, 11, 17, X, line=K, foot=M); p.rect(x + 2, 24, 7, 11, D); p.rect(x + 2, 45, 7, 12, D); p.rect(x + 2, 24, 1, 11, M); p.rect(x + 2, 45, 1, 12, M)
    for x in (20, 26):
        p.ell(x - 1, 39, 4, 4, G)
    p.line([(5, 41), (34, 39)], K, 4); p.line([(5, 41), (34, 39)], L, 2); p.ell(33, 35, 11, 8, K); p.ell(34, 36, 9, 6, W); p.ell(36, 37, 6, 4, L)
    return p


def smallchest(shut=True):
    p = Pix(28, 26)
    if shut:
        shape(p, [(2, 13), (3, 7), (8, 4), (19, 4), (24, 7), (25, 13)], M); p.line([(5, 8), (9, 5), (18, 5)], L)
    else:
        shape(p, [(2, 11), (3, 3), (8, 0), (19, 0), (24, 3), (25, 11)], D); p.poly([(5, 10), (6, 4), (9, 2), (18, 2), (21, 4), (22, 10)], K); p.line([(4, 10), (5, 4), (9, 1)], M)
    shape(p, [(2, 13), (25, 13), (24, 25), (3, 25)], D if shut else M); p.rect(4, 15, 20, 4, M)
    for x in (5, 19):
        p.rect(x, 5 if shut else 13, 3, 20 if shut else 12, L); p.rect(x + 2, 6 if shut else 14, 1, 18 if shut else 10, M)
    if shut:
        shape(p, [(11, 11), (16, 11), (16, 17), (11, 17)], G, line=K); p.rect(13, 13, 1, 3, K)
    else:
        p.rect(4, 13, 20, 2, K); dots(p, G, (8, 14))
    return p


def portrait(state):
    """The watchman, painted by himself: it's nearly all eye. 0 shut, 1 on its way, 2 open, 3 with a cloth over it."""
    p = Pix(52, 46)
    shape(p, [(4, 5), (15, 2), (36, 3), (48, 5), (50, 22), (48, 40), (36, 43), (15, 43), (3, 40), (1, 22)], GD, line=O); shape(p, [(8, 9), (16, 6), (35, 7), (44, 9), (46, 22), (44, 36), (35, 39), (16, 39), (7, 36), (5, 22)], X, line=G, foot=GD)
    for x, y in ((6, 6), (44, 6), (5, 37), (44, 37)):
        p.ell(x - 2, y - 2, 6, 6, O); p.ell(x - 1, y - 1, 4, 4, G)
    if state == 3:
        shape(p, [(3, 1), (25, 4), (49, 0), (50, 32), (46, 45), (39, 39), (31, 44), (22, 38), (13, 44), (5, 41), (1, 30)], W); p.poly([(30, 5), (48, 2), (49, 32), (45, 43), (39, 38), (33, 41)], L)
        for pts in ([(12, 5), (10, 22), (13, 38)], [(24, 6), (26, 20), (22, 35)], [(38, 5), (37, 22), (40, 36)]):
            p.line(curve(pts), M)
        return p
    p.line([(9, 34), (17, 28), (34, 28), (43, 34)], D)
    if state == 0:
        shape(p, [(9, 21), (16, 14), (26, 12), (36, 14), (43, 21), (36, 27), (26, 29), (16, 27)], M, line=K); p.line(curve([(10, 22), (18, 26), (26, 27), (34, 26), (42, 22)]), K, 2)
        for x, y in ((13, 27), (20, 30), (27, 31), (33, 30), (39, 27)):
            p.line([(x, y - 2), (x - (1 if x < 26 else -1), y + 1)], K)
        p.line([(16, 17), (25, 14)], L)
    else:
        shape(p, [(9, 21), (16, 13), (26, 10), (36, 13), (43, 21), (36, 28), (26, 31), (16, 28)], W, line=K); p.poly([(12, 23), (18, 27), (26, 29), (34, 27), (40, 23), (35, 25), (26, 27), (17, 25)], L)
        p.line([(12, 20), (16, 19), (18, 16)], R); p.line([(40, 20), (36, 21), (34, 24)], R)
        if state == 1:
            p.poly([(9, 20), (16, 12), (26, 9), (36, 12), (43, 20), (34, 19), (26, 20), (17, 19)], M); p.line(curve([(10, 21), (18, 20), (26, 21), (34, 20), (42, 21)]), K, 2)
    return p


def iris():
    """Laid over it, and it follows you."""
    p = Pix(15, 15)
    p.ell(0, 0, 15, 15, K); p.ell(1, 1, 13, 13, RD); p.ell(1, 1, 11, 11, R); p.ell(4, 4, 7, 7, K); p.dot(5, 4, W); p.dot(6, 4, W); p.dot(5, 5, W)
    return p


def cushion():
    """On a hook. It leaks."""
    p = Pix(30, 34)
    p.line([(15, 0), (15, 6)], FAINT); p.line([(9, 9), (15, 5), (21, 9)], D)
    shape(p, [(2, 8), (9, 10), (20, 9), (27, 7), (26, 17), (28, 28), (19, 26), (9, 27), (2, 29), (4, 18)], R); p.poly([(22, 10), (26, 9), (25, 17), (27, 26), (19, 25), (9, 26), (5, 27), (18, 21)], RD); p.line([(6, 11), (10, 12), (15, 11)], W)
    p.dot(15, 17, K); p.line([(11, 14), (15, 17), (20, 14)], RD); p.line([(12, 21), (15, 18), (18, 21)], X)
    p.poly([(22, 20), (26, 19), (25, 23), (28, 25), (23, 25)], W); dots(p, L, (24, 22), (26, 24)); dots(p, W, (27, 29), (24, 31), (25, 32), (20, 30))
    for x, y in ((1, 7), (27, 6), (1, 29), (28, 28)):
        p.dot(x, y, G)
    return p


def feather(i):
    p = Pix(9, 7)
    p.art(0, 0, [['.....ww..', '...wwwl..', '..wwwl...', '.wwll....', '.wl......', 'l........', '.........'], ['..ww.....', '..wwww...', '...lwww..', '....llww.', '......ll.', '........l', '.........']][i], {'w': W, 'l': L})
    return p


def feet(on):
    """Two footprints that somebody's still standing in."""
    p = Pix(24, 16)
    q = Pix(24, 16); q.ell(0, 0, 24, 15, W if on else M); q.ell(1, 1, 22, 13, D if not on else L); p.im.alpha_composite(q.im)
    for x in (6, 13):
        p.ell(x, 3, 5, 6, W if not on else X); p.ell(x + (1 if x < 9 else 0), 9, 4, 3, W if not on else X)
    return p


def glass():
    """What's between the two halves: only seen by what shines in it."""
    p = Pix(16, 240)
    q = random.Random(3)
    p.rect(3, 0, 1, 240, FAINT); p.rect(12, 0, 1, 240, FAINT)
    y = 4
    while y < 230:
        n = q.randint(7, 26)
        p.line([(4, y + 8), (11, y)], LINE if q.random() < .45 else FAINT)
        if q.random() < .4:
            p.line([(4, y + 11), (11, y + 3)], FAINT)
        for x in (3, 12):
            if q.random() < .6:
                p.rect(x, y, 1, n // 2, LINE)
        y += n
    return p


def leftovers():
    """Half a staircase, most of a chandelier, and every spoon but one."""
    p = Pix(76, 46)
    shape(p, [(2, 45), (5, 36), (14, 30), (20, 21), (31, 18), (40, 22), (50, 19), (58, 27), (68, 32), (74, 45)], D); p.poly([(6, 38), (15, 31), (22, 23), (31, 20), (28, 27), (18, 35), (10, 41)], M)
    shape(p, [(22, 24), (25, 7), (30, 5), (31, 10), (36, 10), (36, 15), (41, 16), (42, 21), (47, 22), (46, 28)], L); p.line([(27, 9), (25, 22)], W); dots(p, K, (30, 6), (31, 5), (29, 4))
    p.line([(52, 25), (60, 4)], L, 2); p.ell(57, 0, 8, 7, W); p.ell(59, 1, 5, 4, L); p.line([(14, 32), (8, 17)], L); p.ell(5, 12, 6, 7, L); p.line([(63, 32), (71, 20)], M); p.ell(68, 15, 7, 6, L)
    for x, y in ((12, 38), (33, 33), (50, 37), (62, 40)):
        shape(p, [(x, y), (x + 9, y - 2), (x + 10, y + 2), (x + 1, y + 4)], W, line=X); p.dot(x + 4, y + 1, L)
    p.art(39, 26, ['..kk..', '.wwww.', 'wkwwkw', 'wwwwww', '.wkkw.'], {'w': W, 'k': K}); p.line([(20, 40), (27, 44)], GD); p.ell(26, 38, 5, 5, G); dots(p, R, (45, 41), (46, 40), (47, 41), (8, 43), (57, 33))
    return p


def easel():
    """LOT 9. It's covered up. It moves."""
    p = Pix(42, 74)
    p.line([(14, 24), (4, 72)], O, 4); p.line([(14, 24), (4, 72)], M, 2); p.line([(28, 24), (38, 72)], O, 4); p.line([(28, 24), (38, 72)], M, 2); p.line([(21, 4), (21, 62)], O, 3); p.line([(21, 4), (21, 62)], D)
    shape(p, [(2, 14), (12, 9), (30, 10), (40, 15), (40, 52), (36, 58), (29, 53), (22, 59), (14, 54), (6, 58), (2, 51)], RD); p.poly([(4, 15), (12, 11), (16, 12), (13, 30), (15, 52), (7, 55), (4, 50)], R)
    for pts in ([(20, 12), (22, 32), (21, 55)], [(30, 12), (28, 30), (31, 52)], [(36, 15), (35, 36), (36, 54)]):
        p.line(curve(pts), X)
    slab(p, 9, 60, 25, 12, W, line=O, foot=K); p.art(12, 63, ['x..xxx.xxx..xxx', 'x..x.x..x...x.x', 'x..x.x..x...xxx', 'x..x.x..x.....x', 'xx.xxx..x...xx.'], {'x': X})
    return p


def pillar():
    """A bedpost, big as a tree."""
    p = Pix(28, 92)
    shape(p, [(3, 91), (3, 84), (7, 80), (7, 20), (4, 16), (4, 10), (22, 10), (22, 16), (19, 20), (19, 80), (23, 84), (23, 91)], M); p.rect(9, 21, 2, 58, L); p.rect(16, 21, 2, 58, D); runs(p, L, (5, 11, 12)); runs(p, D, (5, 86, 17))
    for y in (34, 52, 66):
        p.ell(5, y, 17, 8, O); p.ell(6, y + 1, 15, 6, M); runs(p, L, (8, y + 2, 5))
    shape(p, [(8, 10), (6, 5), (10, 1), (16, 1), (20, 5), (18, 10)], L); dots(p, W, (10, 3), (11, 3)); p.line([(13, 24), (17, 40), (10, 58), (15, 76)], RD); p.art(14, 70, ['r.r', 'rrr', '.r.'], {'r': R})
    return p


THINGS = dict(Bed=bed, Clock=clock, Bookcase=bookcase, Table=table, Chest=chest, Bench=bench, Pot=pot, Dresser=dresser, Stove=stove, Boxes=boxes, Statue=statue,
              Door=door, Cupboard=cupboard, Barrel=barrel, Sofa=sofa, Coats=coats, Globe=globe, Candles=candles, Seat=seat, LongTable=longtable, RoundTable=roundtable, Leftovers=leftovers, Easel=easel, Pillar=pillar)
FLAT = dict(Rug=rug, Window=window, Shelf=shelf, Picture=picture, Lantern=lantern, BoardsLeft=lambda: boards(64, 96, 4), BoardsRight=lambda: boards(64, 96, 9),
            Gate=gate, SmallChest=smallchest, SmallChestOpen=lambda: smallchest(False), Eye0=lambda: portrait(0), Eye1=lambda: portrait(1), Eye2=lambda: portrait(2), EyeCloth=lambda: portrait(3), Iris=iris,
            Cushion=cushion, Feather0=lambda: feather(0), Feather1=lambda: feather(1), Feet0=lambda: feet(False), Feet1=lambda: feet(True), Glass=glass)
for i in range(3):
    FLAT[f'Star{i}'] = lambda i=i: star(7 + i % 2, 11 + i)
    FLAT[f'Spark{i}'] = lambda i=i: star(4, 31 + i)


def ghost(p):
    """Only the lines of a thing."""
    q = Pix(p.w, p.h)
    ink = (c(K), c(O))
    dark = lambda x, y: p.on(x, y) and p.im.getpixel((x, y)) in ink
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
        assert len(colours(p.im)) <= 14, f'{name}: {len(colours(p.im))} colours'
        p.im.resize((p.w * 2, p.h * 2), 0).save(f'{OUT}/{name}.png')
    if len(sys.argv) > 1:
        out = Image.new('RGBA', (640, 760), (0, 0, 0, 255)); x = y = 4; tall = 0
        for name, p in art.items():
            im = p.im.crop((0, 0, p.w // 2, p.h)) if name in THINGS else p.im
            if x + im.width > 636:
                x, y, tall = 4, y + tall + 6, 0
            if name in THINGS:
                ImageDraw.Draw(out).rectangle([x, y + im.height - 14, x + im.width, y + im.height + 2], fill=c(FLOOR))
            out.alpha_composite(im, (x, y)); x += im.width + 8; tall = max(tall, im.height)
        out.resize((1920, 2280), 0).save(sys.argv[1])

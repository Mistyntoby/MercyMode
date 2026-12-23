"""
The big things in Bone Choir's rooms (DarkWorld/Tiles/BoneChoir/<Blue, Green, Pink>/*.png), drawn like house_things.py:
one pixel is one map pixel, two tones to a material, things on things. Saved at 2x.

A Dungeon is blue, green or pink. It's drawn in blue; the other two are the same pictures with the cold colours turned.
The floor is a theatre's carpet, so it has a hue of its own beside the furniture's.

  python3 tools/art/bone_choir_rooms.py [preview.png]
"""
import colorsys, math, os, random, sys
import house_things as ht
from darkart import *
from house_things import dots, runs, wob

FLOOR, WEAVE = '#7d6fa6', '#75679d'                     # the carpet, and its pattern
W, L, M, D, X = '#e9f1ff', '#a9c0f8', '#6d8be2', '#43579f', '#2a3668'   # bone and blue paint
V, VD = '#a58be0', '#66519c'                            # cloth
R, RD = '#d490b4', '#8d5684'                            # dusty rose, a little of it
G, GD = '#e6b993', '#94686a'                            # the warm spot
O, K = '#1f2650', '#0b0c1c'
LINE, FAINT, FAINT2 = '#7f9bea', '#3a4a86', '#283360'
OUT = os.path.join(os.path.dirname(__file__), '../../DarkWorld/Tiles/BoneChoir')


def shape(p, pts, fill, line=O, smooth=False, foot=K):
    ht.shape(p, pts, fill, line, smooth, foot)


def slab(p, x, y, w, h, fill, line=O, foot=K, r=1):
    ht.slab(p, x, y, w, h, fill, line, foot, r)


SKULL = ['..wwwww..', '.wwwwwwl.', 'wwwwwwwwl', 'wkkkwkkkl', 'wkkkwkkkl', 'wwkwwwkwl', '.wwwkwwl.', '..wlwlw..', '..wlwlw..']
SMALL = ['.wwwl.', 'wwwwwl', 'wkkwkk', 'wkkwkl', '.wwwl.', '.wlwl.']
BONE = {'w': W, 'l': L, 'k': K, 'm': M}


def skull(p, x, y, art=SKULL):
    q = Pix(p.w, p.h)
    q.art(x, y, art, BONE)
    q.outline(O)
    p.im.alpha_composite(q.im)


def spine(p, x, top, foot, wide=9):
    """A column out of somebody's back: the bones get bigger downwards, and one has slipped."""
    y, i = top, 0
    while y < foot - 3:
        h = 5 + (y - top) * 3 // max(1, foot - top)
        s = 1 if i in (3, 8) else 0
        w = wide - 2 + (y - top) * 3 // max(1, foot - top)
        x0 = x - w // 2 + s
        p.rect(x - 2, y, 4, h + 1, D)
        shape(p, [(x0, y + 1), (x0 + 1, y), (x0 + w - 2, y), (x0 + w - 1, y + 1), (x0 + w - 2, y + h - 3), (x0 + 1, y + h - 3)], L)
        runs(p, W, (x0 + 1, y, w - 4))
        if i % 2:
            dots(p, M, (x0 + w - 2, y + 1), (x0 + w - 3, y + h - 3))
        y += h
        i += 1


def door(open_):
    """The stage door. Two spines for posts, a choir of three over it, and curtains someone has tied back in a hurry."""
    p = Pix(116, 112)
    # behind it: nothing yet, or the way in
    shape(p, [(23, 110), (23, 46), (28, 36), (38, 29), (50, 26), (66, 26), (78, 29), (88, 36), (93, 46), (93, 110)], M if not open_ else K)
    if open_:
        p.poly([(27, 110), (27, 48), (31, 39), (40, 32), (51, 29), (65, 29), (76, 32), (85, 39), (89, 48), (89, 110)], K)
        # footlights, a long way in
        for x, y in ((46, 88), (54, 90), (63, 90), (71, 88)):
            p.rect(x, y, 3, 2, GD); p.rect(x, y - 1, 2, 1, G)
        p.line([(41, 91), (52, 94), (66, 94), (76, 91)], FAINT)
        p.poly([(34, 110), (47, 95), (70, 95), (83, 110)], X)
        # the leaves, swung in
        for s in (0, 1):
            q = Pix(116, 112)
            shape(q, [(27, 109), (27, 47), (31, 40), (36, 38), (37, 101)], D); q.line([(30, 47), (30, 102)], M); q.poly([(32, 54), (35, 53), (35, 70), (32, 71)], X); q.poly([(32, 77), (35, 76), (35, 95), (32, 98)], X)
            p.im.alpha_composite(q.im.transpose(0) if s else q.im)
    else:
        p.poly([(27, 110), (27, 48), (31, 39), (40, 32), (51, 29), (65, 29), (76, 32), (85, 39), (89, 48), (89, 110)], D)
        p.rect(57, 28, 2, 82, K); p.rect(56, 30, 1, 80, M); p.line([(28, 48), (32, 40), (41, 33), (52, 30)], M)
        # panels: a stave runs over both doors, with the tune on it, up to where it stops
        shape(p, [(31, 66), (31, 49), (35, 42), (43, 37), (53, 35), (53, 66)], X, line=K); shape(p, [(62, 66), (62, 35), (73, 37), (81, 42), (85, 49), (85, 66)], X, line=K)
        for i, y in enumerate((46, 50, 54, 58, 62)):
            a = 35 if i == 0 else 32
            runs(p, M, (a, y, 53 - a)); runs(p, M, (63, y, 13 + (i * 5) % 9))
        for x, y, h in ((36, 57, -9), (42, 53, -9), (48, 49, 9), (66, 53, -9)):
            p.art(x - 2, y - 1, ['.ww.', 'wwwl', '.ll.'], BONE); p.rect(x + 1 if h < 0 else x - 2, y + (h if h < 0 else 1), 1, 9, W)
        p.line([(38, 48), (44, 44)], W); p.line([(38, 49), (44, 45)], L); p.line([(67, 44), (70, 46), (70, 49)], W)
        for x in (31, 62):
            slab(p, x, 73, 23, 30, M, line=K); p.rect(x + 2, 75, 19, 26, D); p.poly([(x + 2, 101), (x + 2, 95), (x + 8, 88), (x + 14, 91), (x + 20, 84), (x + 20, 101)], X)
        p.line([(35, 80), (40, 78), (44, 80)], M); p.line([(68, 78), (74, 79)], M)
        # knockers: two skulls that bite a ring. One has dropped his
        for x in (50, 60):
            skull(p, x, 69, SMALL)
        p.ell(50, 74, 6, 7, L); p.ell(51, 74, 4, 5, D); dots(p, L, (50, 76), (55, 77))
        p.line([(61, 106), (65, 107)], L); dots(p, L, (60, 107), (66, 108), (61, 108), (62, 109), (64, 109))
        # kicked, over the years
        runs(p, X, (30, 107, 12), (45, 108, 7), (70, 106, 9)); p.line([(47, 98), (50, 92)], X); p.line([(78, 99), (75, 94)], X)
    # posts, and what they stand on
    for x, t in ((17, 44), (99, 42)):
        spine(p, x, t, 101); slab(p, x - 8, 101, 17, 10, M); p.rect(x - 7, 102, 15, 3, L); runs(p, D, (x - 5, 108, 7))
    # the beam over it
    shape(p, [(8, 45), (9, 38), (14, 33), (20, 28), (30, 22), (42, 18), (74, 18), (86, 21), (96, 27), (103, 33), (107, 38), (108, 45), (98, 45), (94, 39), (87, 33), (76, 28), (64, 26), (52, 26), (40, 28), (29, 33), (22, 39), (18, 45)], M)
    p.line([(10, 39), (15, 34), (21, 29), (31, 23), (43, 19), (74, 19), (86, 22), (96, 28), (103, 34)], L); p.line([(12, 43), (20, 34), (31, 28)], D); p.line([(85, 28), (96, 34), (103, 43)], D)
    # three who sing: the middle one is the biggest and knows it
    shape(p, [(40, 21), (37, 14), (41, 11), (47, 12), (50, 5), (57, 3), (66, 5), (69, 12), (75, 11), (79, 14), (76, 21)], VD); p.line([(41, 13), (46, 14)], V); p.line([(70, 14), (75, 13)], V)
    skull(p, 39, 12, ['.wwwl.', 'wwwwwl', 'wkkwkk', 'wkkwkl', '.wwwl.', '.kkkk.', '.wlwl.']); skull(p, 72, 11, ['.wwwl.', 'wwwwwl', 'kkwkkl', 'wkwwkl', '.wwwl.', '.wkkl.', '..wl..'])
    skull(p, 53, 4, ['..wwwwww..', '.wwwwwwwl.', 'wwwwwwwwwl', 'wkkkwwkkkl', 'wkkkwwkkkl', 'wwkwwwwkwl', '.wwwkkwwl.', '.wlwlwlwl.', '..kkkkkk..', '..kkkkkk..', '..wlwlwl..', '...wwww...'])
    # curtains: over the beam on a rail, tied back at different heights. One of them has come down a bit
    left = [(4, 24), (14, 20), (25, 19), (31, 22), (29, 31), (24, 42), (17, 52), (9, 61), (6, 66), (12, 78), (14, 92), (12, 108), (2, 109), (1, 90), (3, 74), (3, 62), (1, 48), (2, 34)]
    shape(p, left, V); p.poly([(11, 22), (17, 21), (16, 34), (10, 48), (5, 60), (4, 60), (7, 44)], VD); p.poly([(26, 20), (31, 22), (29, 31), (24, 42), (17, 52), (12, 57), (20, 43), (25, 31)], VD); p.poly([(6, 70), (9, 74), (9, 108), (6, 108)], VD); p.line([(3, 72), (4, 90), (3, 106)], L)
    slab(p, 1, 61, 12, 5, R); runs(p, RD, (3, 64, 8)); p.line([(12, 65), (15, 70), (14, 76)], R); dots(p, RD, (13, 77), (15, 77), (14, 78))
    right = [(112, 21), (101, 17), (90, 18), (84, 21), (88, 29), (95, 39), (102, 51), (107, 60), (108, 70), (103, 84), (101, 99), (103, 109), (114, 108), (114, 86), (113, 70), (115, 54), (113, 36)]
    shape(p, right, V); p.poly([(104, 19), (99, 18), (102, 32), (107, 47), (110, 62), (112, 62), (111, 44)], VD); p.poly([(88, 19), (84, 21), (88, 29), (95, 39), (102, 51), (104, 53), (98, 38), (92, 28)], VD); p.poly([(110, 74), (107, 82), (106, 108), (109, 108), (111, 90)], VD); p.line([(112, 76), (113, 90), (112, 104)], L)
    slab(p, 103, 66, 12, 5, R); runs(p, RD, (105, 69, 8))
    dots(p, L, (3, 22), (4, 21), (112, 18), (113, 19), (114, 18))
    return p


def cloakroom():
    """Everybody's coat is still here."""
    p = Pix(124, 88)
    # the rail, and the wall of pegs behind it
    p.rect(8, 14, 108, 50, K)
    for x in (4, 114):
        slab(p, x, 6, 7, 78, M); p.rect(x + 1, 7, 2, 76, L); runs(p, D, (x + 1, 30, 5), (x + 2, 55, 4))
        skull(p, x, 0, SMALL)
    slab(p, 9, 12, 107, 4, L); runs(p, M, (11, 14, 100))
    def hook(x):
        p.line([(x, 14), (x, 18)], W); p.line([(x - 6, 21), (x, 18), (x + 6, 21)], GD)
    # coats, seen from the front: every one different, some of them not coats
    hook(20); shape(p, [(14, 22), (19, 19), (25, 21), (30, 26), (29, 44), (27, 62), (13, 62), (11, 44), (10, 27)], V); p.poly([(21, 22), (25, 21), (30, 26), (29, 44), (27, 62), (22, 62), (23, 42)], VD); p.line([(20, 22), (19, 40), (20, 60)], O); dots(p, W, (18, 30), (18, 37), (18, 44)); p.poly([(15, 21), (20, 27), (25, 21), (20, 23)], R); p.rect(24, 48, 4, 1, O)
    # a ribcage, on a hanger, like it's nothing
    hook(41); p.rect(40, 21, 3, 32, W); p.rect(42, 22, 1, 31, M)
    for i, (w, y) in enumerate(((7, 23), (9, 28), (9, 33), (8, 38), (6, 43))):
        for s in (-1, 1):
            p.line([(41 + s * 2, y), (41 + s * w, y + 1), (41 + s * (w + 1), y + 4), (41 + s * (w - 2), y + 5)], W if s < 0 else L)
    p.rect(39, 50, 6, 3, L)
    p.line([(33, 24), (31, 36), (33, 48)], L); p.line([(34, 24), (32, 36), (34, 48)], M); dots(p, W, (32, 49), (34, 50), (33, 51), (35, 49))
    # a robe with its hood up. Nobody's asked
    hook(61); shape(p, [(55, 26), (56, 20), (61, 17), (66, 20), (67, 26), (71, 33), (72, 61), (68, 63), (64, 61), (60, 63), (56, 61), (52, 63), (51, 34)], D); p.poly([(58, 26), (59, 22), (61, 20), (64, 22), (64, 27), (61, 30)], K); dots(p, W, (60, 25), (63, 25)); p.line([(55, 34), (54, 58)], M); p.line([(60, 40), (59, 60)], X); p.line([(66, 35), (68, 58)], X); p.line([(57, 31), (61, 34), (66, 30)], M)
    # a suit of rusty mail, very small, and a scarf that's much too long
    hook(80); shape(p, [(74, 23), (86, 23), (89, 30), (85, 31), (86, 45), (74, 45), (75, 31), (71, 30)], M)
    for y in range(25, 45, 3):
        for x in range(75 + (y % 2), 86, 3):
            p.dot(x, y, D); p.dot(x + 1, y + 1, L)
    p.line([(76, 22), (80, 26), (85, 22)], O)
    p.line([(92, 16), (91, 34), (93, 52), (91, 68)], O, 6); p.line([(92, 16), (91, 34), (93, 52), (91, 68)], R, 4)
    for y in (22, 29, 36, 44, 52):
        p.rect(90 + (y > 40), y, 4, 2, RD)
    hook(105); shape(p, [(99, 22), (104, 19), (111, 23), (113, 34), (112, 52), (106, 57), (98, 52), (97, 34)], M); p.poly([(107, 21), (111, 23), (113, 34), (112, 52), (107, 56), (108, 38)], D); p.line([(104, 22), (103, 50)], O); shape(p, [(98, 23), (104, 19), (111, 23), (109, 28), (104, 25), (100, 28)], W); dots(p, L, (102, 25), (107, 24), (109, 26))
    # hats, on top, and one box
    shape(p, [(24, 11), (26, 9), (27, 2), (36, 1), (37, 9), (40, 11)], D); runs(p, R, (27, 8, 10)); runs(p, M, (28, 2, 7))
    shape(p, [(50, 11), (50, 7), (54, 3), (61, 2), (67, 5), (69, 9), (74, 11)], VD); p.line([(53, 5), (60, 3)], V); p.line([(65, 5), (71, 0), (73, 3)], W)
    shape(p, [(86, 11), (86, 3), (104, 3), (104, 11)], M); shape(p, [(84, 4), (84, 1), (106, 1), (106, 4)], L); p.rect(93, 2, 3, 9, RD)
    # the counter
    shape(p, [(6, 63), (118, 63), (117, 86), (7, 86)], D); p.rect(8, 65, 108, 3, X)
    for x, w in ((11, 30), (45, 32), (81, 32)):
        slab(p, x, 69, w, 14, M, line=X, foot=X); p.rect(x + 2, 71, w - 4, 10, D); p.line([(x + w // 2 - 6, 78), (x + w // 2, 73), (x + w // 2 + 6, 78)], M); p.dot(x + w // 2, 77, L)
    shape(p, [(3, 55), (121, 55), (124, 60), (123, 64), (1, 64), (0, 60)], L); p.poly([(1, 61), (123, 61), (122, 63), (2, 63)], M); runs(p, M, (10, 57, 9), (70, 58, 12), (98, 57, 5)); runs(p, D, (24, 62, 10), (77, 62, 14))
    # on it: a bell, tickets on a spike, the book everybody signed on the way in, and a ledger of dust
    p.art(14, 48, ['....k....', '...kwk...', '..kGGGk..', '.kGGGgGk.', '.kGGggGk.', 'kkkkkkkkk'], {'k': O, 'G': G, 'g': GD, 'w': W})
    p.rect(32, 44, 1, 12, W)
    for i, (x, y) in enumerate(((28, 54), (29, 52), (27, 50), (29, 48))):
        p.rect(x, y, 9, 2, (W, R, L, W)[i]); p.dot(x + 8, y + 1, M)
    shape(p, [(46, 58), (48, 50), (58, 51), (68, 49), (71, 57), (59, 59)], W); p.line([(58, 51), (59, 58)], M); 
    for i in range(3):
        p.line([(50, 53 + i * 2), (56, 53 + i * 2)], M); p.line([(61, 53 + i * 2), (67 - i, 52 + i * 2)], M)
    p.line([(70, 52), (75, 43)], O, 2); p.line([(74, 46), (77, 40)], L); p.line([(75, 47), (78, 42)], W)
    # somebody's arm, left behind the counter, waiting for a tip
    p.line([(103, 57), (108, 56)], O, 4); shape(p, [(100, 55), (106, 53), (108, 56), (102, 58)], W); p.line([(108, 55), (114, 54)], W); p.line([(108, 57), (114, 58)], L); dots(p, W, (115, 53), (116, 53), (115, 56), (116, 56), (115, 59))
    return p


def booth():
    """Where the tickets came from. Shut, with the lamp still on."""
    p = Pix(56, 108)
    shape(p, [(4, 30), (6, 22), (13, 15), (22, 11), (33, 11), (42, 15), (49, 22), (52, 30)], M, smooth=False); p.poly([(8, 23), (14, 17), (22, 13), (30, 13), (20, 19), (13, 28), (7, 28)], L)
    for x0, x1 in ((22, 18), (33, 37)):
        p.line([(28, 12), (x0, 20), (x1, 30)], D)
    skull(p, 23, 2)
    shape(p, [(1, 30), (54, 30), (55, 35), (52, 37), (3, 37), (0, 35)], L); runs(p, M, (2, 34, 52)); 
    slab(p, 5, 37, 46, 70, D)
    for i in range(6):
        shape(p, [(5 + i * 8, 37), (12 + i * 8, 37), (12 + i * 8, 41), (9 + i * 8, 44 - i % 2), (5 + i * 8, 41)], V if i % 2 else R if i == 2 else VD)
    p.rect(6, 45, 2, 61, M)
    # window, with a grille of ribs, a lamp and a stool behind it
    shape(p, [(11, 74), (11, 54), (16, 49), (27, 47), (39, 49), (45, 54), (45, 74)], K, line=L, foot=L)
    p.poly([(28, 74), (22, 74), (27, 57), (36, 57), (41, 74)], GD); p.poly([(28, 74), (30, 61), (34, 61), (38, 74)], G); shape(p, [(26, 57), (29, 52), (34, 52), (37, 57)], RD, line=K)
    for x, t in ((17, 49), (23, 48), (40, 50)):
        p.rect(x, t, 1, 26, L)
    # the card: a clock face with no hands
    slab(p, 12, 60, 15, 12, W); p.ell(16, 62, 7, 7, M); p.ell(17, 63, 5, 5, W); p.dot(19, 65, D); p.line([(19, 59), (15, 55)], L); p.line([(19, 59), (24, 54)], L)
    shape(p, [(7, 74), (49, 74), (52, 78), (51, 81), (5, 81), (4, 78)], L); runs(p, M, (6, 80, 45)); p.ell(24, 75, 9, 4, D); dots(p, G, (27, 76), (28, 76), (30, 77))
    # front: the price list, scratched out
    slab(p, 13, 86, 29, 17, M, line=X, foot=X); p.rect(15, 88, 25, 13, X); runs(p, L, (17, 90, 9), (17, 93, 12), (17, 96, 7), (33, 90, 4), (33, 96, 5)); p.line([(16, 98), (38, 89)], R); p.line([(17, 99), (37, 90)], RD)
    # a string of tickets nobody tore off
    p.line([(47, 80), (50, 88), (48, 97), (52, 105)], O, 5); p.line([(47, 80), (50, 88), (48, 97), (52, 105)], W, 3); dots(p, M, (48, 84), (49, 84), (49, 91), (50, 91), (48, 98), (49, 98))
    return p


def palm():
    """Every foyer has one. This one's ribs."""
    p = Pix(58, 84)
    def frond(pts, tone, n):
        line = curve(pts, 9)
        p.line([(x, y) for x, y in line], O, 4)
        p.line([(x, y) for x, y in line], tone, 2)
        for i in range(5, len(line) - 1, 4):
            x, y = line[i]; x0, y0 = line[i - 2]
            s = 1 if x > 28 else -1
            q = 9 - 5 * i // len(line)
            p.line([(x, y), (x + s, y + q), (x - s, y + q + 2)], O, 3); p.line([(x, y), (x + s, y + q), (x - s, y + q + 2)], tone)
    frond([(28, 42), (18, 26), (6, 26), (2, 38)], M, 0); frond([(29, 42), (42, 27), (52, 30), (55, 42)], M, 0)
    frond([(28, 42), (20, 14), (12, 8), (4, 14)], L, 0); frond([(29, 42), (38, 16), (47, 11), (54, 20)], L, 0); frond([(28, 42), (30, 18), (27, 8), (21, 3)], W, 0)
    spine(p, 28, 38, 64, 6)
    # pot: a drum, with somebody's sticks in the earth
    shape(p, [(14, 62), (43, 62), (42, 81), (39, 83), (18, 83), (15, 81)], V); p.poly([(32, 64), (42, 64), (41, 81), (38, 82), (31, 82)], VD)
    for x in range(16, 41, 6):
        p.line([(x, 67), (x + 3, 77), (x + 6, 67)], W if x < 30 else L)
    shape(p, [(12, 60), (45, 60), (46, 64), (44, 66), (13, 66), (11, 64)], L); runs(p, M, (13, 65, 31)); p.ell(16, 58, 25, 5, X); shape(p, [(15, 78), (42, 78), (42, 81), (15, 81)], L); runs(p, M, (16, 81, 26))
    p.line([(37, 60), (44, 46)], O, 3); p.line([(37, 60), (44, 46)], R); p.ell(43, 43, 4, 4, R)
    spine(p, 28, 50, 63, 7)
    return p


def stand():
    """Umbrellas, and what else people lean in a corner."""
    p = Pix(40, 66)
    p.line([(13, 50), (9, 14)], O, 5); p.line([(13, 50), (9, 14)], W, 3); p.line([(14, 50), (10, 14)], L); shape(p, [(5, 13), (4, 9), (7, 7), (9, 9), (11, 6), (14, 8), (13, 13)], W); dots(p, L, (12, 10), (12, 11))
    shape(p, [(18, 50), (17, 20), (19, 14), (21, 20), (24, 50)], VD); p.line([(19, 19), (20, 48)], V); p.line([(19, 14), (19, 7), (22, 4), (25, 6), (25, 9)], O, 3); p.line([(19, 14), (19, 7), (22, 4), (25, 6), (25, 9)], G)
    shape(p, [(25, 50), (25, 10), (32, 10), (32, 50)], M); p.rect(26, 11, 2, 38, L); p.ell(26, 8, 7, 4, L); p.rect(27, 9, 4, 2, K); shape(p, [(26, 26), (31, 26), (30, 31), (27, 31)], K, line=D)
    p.line([(33, 50), (37, 18)], RD, 2); p.line([(35, 50), (39, 18)], W)
    shape(p, [(5, 42), (34, 42), (33, 61), (30, 64), (9, 64), (6, 61)], D); shape(p, [(4, 40), (35, 40), (36, 44), (3, 44)], L); runs(p, M, (5, 43, 30)); p.rect(8, 46, 2, 15, M)
    skull(p, 15, 48)
    return p


def settee():
    """For people who came early."""
    p = Pix(86, 54)
    for x in (8, 72):
        shape(p, [(x, 44), (x + 7, 44), (x + 6, 52), (x + 1, 52)], L)
    shape(p, [(9, 34), (9, 16), (14, 9), (23, 6), (34, 7), (43, 3), (52, 7), (63, 6), (72, 9), (77, 16), (77, 34)], L); shape(p, [(13, 34), (13, 18), (17, 12), (24, 10), (35, 11), (43, 7), (51, 11), (62, 10), (69, 12), (73, 18), (73, 34)], V)
    p.poly([(13, 26), (73, 26), (73, 34), (13, 34)], VD)
    for x, y in ((24, 17), (36, 18), (50, 18), (62, 17), (30, 24), (43, 25), (56, 24)):
        p.dot(x, y, W); p.line([(x - 2, y - 2), (x, y), (x + 2, y - 2)], VD)
    shape(p, [(10, 31), (76, 31), (79, 36), (78, 41), (8, 41), (7, 36)], V); p.poly([(8, 38), (78, 38), (77, 41), (9, 41)], VD); p.line([(46, 32), (47, 38)], VD)
    shape(p, [(9, 41), (77, 41), (77, 45), (70, 48), (50, 46), (36, 46), (16, 48), (9, 45)], M); runs(p, L, (10, 41, 66))
    for x in (3, 73):
        shape(p, [(x, 27), (x + 2, 23), (x + 7, 23), (x + 10, 27), (x + 9, 45), (x + 1, 45)], L); p.rect(x + 6, 28, 2, 16, M); p.ell(x + 2, 24, 6, 5, W); dots(p, M, (x + 4, 26), (x + 5, 27))
    # a pile of programmes, one of them being a hat for the arm of it. A glove that's fallen asleep
    for i, (x, y, w) in enumerate(((20, 31, 17), (21, 29, 16), (19, 27, 17), (21, 25, 15))):
        slab(p, x, y - 1, w, 4, (W, L, W, R)[i], r=0)
    runs(p, RD, (24, 26, 8)); shape(p, [(55, 33), (61, 30), (66, 31), (70, 29), (71, 32), (66, 35), (57, 36)], W); p.line([(66, 32), (70, 31)], L); p.line([(66, 34), (69, 33)], L)
    p.rect(30, 48, 24, 4, K); p.art(38, 48, ['.www..', 'wwwwww'], BONE)
    return p


# ---------------------------------------------------------------- flat

def chandelier():
    """Ribs, and three candles that are left."""
    p = Pix(92, 78)
    for i, y in enumerate(range(0, 26, 5)):
        p.rect(46 + (i == 3), y, 1 if i % 2 else 3, 5, FAINT); p.dot(47 + (i == 3), y + 2, '#000000') if not i % 2 else None
    shape(p, [(43, 26), (45, 23), (49, 23), (51, 26), (50, 40), (52, 47), (47, 52), (42, 47), (44, 40)], L); p.poly([(48, 25), (50, 27), (49, 40), (51, 47), (47, 51), (47, 40)], M)
    for i, (w, y, dip) in enumerate(((42, 34, 16), (31, 38, 17), (18, 42, 14))):
        for s in (-1, 1):
            k = w - (3 if s > 0 and i == 0 else 0)
            pts = curve([(47 + s * 3, y - 4), (47 + s * k * .6, y + dip * .8), (47 + s * k, y + dip * .5), (47 + s * (k + 1), y + dip * .1)], 8)
            p.line(pts, O, 4); p.line(pts, (M, L, W)[i], 2)
    for x, y, h in ((4, 24, 11), (17, 27, 8), (78, 26, 10)):
        shape(p, [(x - 3, y + h), (x + 5, y + h), (x + 3, y + h + 3), (x - 1, y + h + 3)], L); p.rect(x, y + 4, 3, h - 4, W); p.rect(x + 2, y + 5, 1, h - 5, L)
        p.art(x - 1, y - 4, ['..g..', '..G..', '.GWG.', '.GWG.', '.gGg.'], {'g': GD, 'G': G, 'W': W})
    shape(p, [(86, 35), (92, 35), (90, 38), (87, 38)], M)
    # what drips off it: beads, teeth
    for x, y in ((12, 53), (23, 58), (34, 59), (47, 54), (59, 59), (72, 57), (81, 51)):
        n = 3 + x % 3
        for i in range(n):
            p.dot(x, y + i * 2, L if i % 2 else W); 
        p.rect(x - 1, y + n * 2 - 1, 3, 2, (M, R, M)[x % 3])
    return p


def poster(which):
    """Tonight: him. And who used to be on the bill."""
    p = Pix(48, 62) if which == 0 else Pix(40, 34)
    if which == 0:
        wob(p, [(3, 3), (44, 2), (45, 58), (2, 59), (3, 3)], LINE, 4, FAINT); wob(p, [(7, 7), (40, 6), (41, 45), (6, 46), (7, 7)], FAINT, 5, FAINT2)
        # a tall man with his arms out, all hands
        p.line(curve([(20, 15), (21, 10), (25, 9), (28, 12), (28, 17), (25, 21), (22, 20), (20, 15)], 5), LINE); p.dot(23, 15, LINE); p.dot(26, 15, LINE); runs(p, LINE, (22, 18, 4))
        p.line(curve([(21, 21), (17, 28), (15, 38), (14, 45)], 5), LINE); p.line(curve([(27, 21), (31, 29), (32, 38), (34, 45)], 5), LINE); p.line([(24, 22), (24, 31), (22, 45)], FAINT)
        p.line([(18, 25), (12, 22), (10, 14)], LINE); p.line([(30, 25), (35, 20), (37, 12)], LINE)
        for x, y in ((10, 13), (37, 11)):
            p.line([(x - 2, y - 3), (x, y), (x, y - 4)], LINE); p.line([(x + 3, y - 3), (x, y)], LINE)
        p.line([(38, 12), (40, 3)], W)
        runs(p, LINE, (9, 50, 13), (25, 50, 13)); runs(p, FAINT, (12, 54, 22)); p.line([(28, 57), (37, 51)], FAINT)
    else:
        wob(p, [(2, 3), (37, 1), (38, 31), (1, 32), (2, 3)], LINE, 8, FAINT)
        for x, y in ((9, 13), (19, 10), (29, 14)):
            p.line(curve([(x - 4, y), (x - 2, y - 5), (x + 3, y - 4), (x + 4, y + 1), (x + 2, y + 5), (x - 2, y + 5), (x - 4, y)], 4), LINE if x != 19 else FAINT)
            p.line([(x - 6, 30), (x - 4, y + 9), (x + 4, y + 9), (x + 6, 30)], FAINT)
            dots(p, LINE, (x - 1, y), (x + 2, y)); p.line([(x - 1, y + 3), (x + 1, y + 3)], LINE)
        p.line([(14, 6), (24, 15)], R); p.line([(24, 5), (15, 15)], R)
    return p


def staves(w, h, seed, rows=2):
    """The wall, where it still shows: a tune that goes off into the dark, and not all of it gets there."""
    r = random.Random(seed)
    p = Pix(w, h)
    for n in range(rows):
        top = 6 + n * (h - 12) // rows
        lean, sag = r.uniform(-.05, .05), r.uniform(2, 4)
        at = lambda x, i: round(top + i * 5 + lean * x + sag * math.sin(x / 23 + seed + n))
        for i in range(5):
            end = int(w * r.uniform(.5, .97)); x = r.randint(0, 9)
            tone, hold = FAINT, 0
            while x < end:
                hold -= 1
                if hold < 0:
                    hold = r.randint(7, 26); tone = r.choice((FAINT, FAINT, FAINT2, None)) if x > w * .35 else r.choice((FAINT, FAINT, LINE, FAINT2))
                if tone:
                    p.dot(x, at(x, i), tone)
                x += 1
        x = r.randint(8, 14)
        while x < w * .8:
            i = r.randint(0, 7); y = round((at(x, i // 2) + at(x, (i + 1) // 2)) / 2); up = i > 3
            tone = LINE if x < w * .45 else FAINT
            if r.random() < .3:
                p.art(x - 2, y - 2, ['.aaa.', 'aaaaa', 'a.a.a', 'aaaaa', '.a.a.'], {'a': tone})
            else:
                p.art(x - 2, y - 1, ['.aaa', 'aaaa', 'aaa.'], {'a': tone})
            p.rect(x + 1 if up else x - 2, y - 12 if up else y + 1, 1, 12, tone)
            if r.random() < .5:
                s = 1 if up else -1
                p.line([(x + 1 if up else x - 2, y - 12 * s), (x + 5 if up else x + 2, y - 8 * s), (x + 4 if up else x + 1, y - 5 * s)], tone)
            x += r.choice((13, 17, 22, 31))
    return p


def ghost(p):
    q = Pix(p.w, p.h)
    ink = (c(K), c(O))
    dark = lambda x, y: p.on(x, y) and p.im.getpixel((x, y)) in ink
    for y in range(p.h):
        for x in range(p.w):
            if dark(x, y) and not all(dark(x + a, y + b) for a, b in ((1, 0), (-1, 0), (0, 1), (0, -1))):
                q.dot(x, y, LINE)
    return q


# Two pictures side by side: the door shut and open; the others as they are, and only their lines
STANDS = dict(Cloakroom=cloakroom, Booth=booth, Palm=palm, Stand=stand, Settee=settee)
FLAT = dict(Chandelier=chandelier, Poster0=lambda: poster(0), Poster1=lambda: poster(1), Staves0=lambda: staves(116, 74, 3), Staves1=lambda: staves(92, 40, 8, 1), Staves2=lambda: staves(70, 70, 12))
HUES = dict(Blue=0, Green=-66, Pink=92)


def turned(im, by):
    """The same picture in another Dungeon: cold colours go round, what's warm and the bones stay."""
    if not by:
        return im
    im = im.copy(); px = im.load(); done = {}
    for y in range(im.height):
        for x in range(im.width):
            q = px[x, y]
            if q[3] and q not in done:
                h, l, s = colorsys.rgb_to_hls(*(v / 255 for v in q[:3]))
                deg = h * 360
                if 190 < deg < 275 and l < .97:
                    # (Green is brighter than blue at the same lightness)
                    r, g, b = colorsys.hls_to_rgb((deg + by) % 360 / 360, l * (.93 if by < 0 else 1), s * (.62 if by < 0 else .74))
                    done[q] = (round(r * 255), round(g * 255), round(b * 255), 255)
                else:
                    done[q] = q
            if q[3]:
                px[x, y] = done[q]
    return im


def make():
    art = {}
    d = Pix(232, 112); d.paste(door(False)); d.paste(door(True), 116); art['StageDoor'] = d
    for name, f in STANDS.items():
        p = f(); two = Pix(p.w * 2, p.h); two.paste(p); two.paste(ghost(p), p.w); art[name] = two
    for name, f in FLAT.items():
        art[name] = f()
    return art


if __name__ == '__main__':
    art = make()
    for hue, by in HUES.items():
        os.makedirs(f'{OUT}/{hue}', exist_ok=True)
        for name, p in art.items():
            turned(p.im, by).resize((p.w * 2, p.h * 2), 0).save(f'{OUT}/{hue}/{name}.png')
    print({n: len(colours(p.im)) for n, p in art.items()})
    if len(sys.argv) > 1:
        out = Image.new('RGBA', (500, 420), (0, 0, 0, 255)); x = y = 4; tall = 0
        for name, p in art.items():
            im = p.im if name not in STANDS else p.im.crop((0, 0, p.w // 2, p.h))
            if x + im.width > 496:
                x, y, tall = 4, y + tall + 6, 0
            if name in STANDS or name == 'StageDoor':
                ImageDraw.Draw(out).rectangle([x, y + im.height - 14, x + im.width, y + im.height + 2], fill=c(FLOOR))
            out.alpha_composite(im, (x, y)); x += im.width + 8; tall = max(tall, im.height)
        out.resize((2000, 1680), 0).save(sys.argv[1])

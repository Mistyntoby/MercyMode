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
GHOST = '#5b70b4'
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
    # leaves: a bent spine each, with ribs hanging off its lower side, and a dark one behind every light one
    def leaf(pts, tones, longest):
        line = [(round(x), round(y)) for x, y in curve(pts, 10)]
        n = len(line); under = []
        for i, (x, y) in enumerate(line):
            t = i / (n - 1)
            hang = longest * math.sin(math.pi * min(1, .18 + t * .82)) * (1 if i % 4 < 2 else .45)
            under.append((x, round(y + max(1, hang))))
        shape(p, line + under[::-1], tones[1], line=O, foot=O)
        for (a, b) in zip(line, line[1:]):
            p.line([a, b], tones[0], 2)
        for i in range(6, n - 3, 5):
            p.line([line[i], (line[i][0], line[i][1] + round(longest * .5))], tones[0])
    leaf([(28, 44), (20, 30), (10, 28), (3, 40)], (M, D), 9); leaf([(29, 44), (39, 31), (49, 32), (55, 45)], (M, D), 9)
    leaf([(28, 42), (22, 20), (12, 12), (4, 20)], (L, M), 10); leaf([(29, 42), (37, 20), (46, 15), (54, 25)], (L, M), 10); leaf([(28, 42), (30, 20), (27, 8), (18, 4)], (W, L), 7)
    spine(p, 28, 38, 64, 7)
    # pot: a drum, with somebody's sticks in the earth
    shape(p, [(14, 62), (43, 62), (42, 81), (39, 83), (18, 83), (15, 81)], V); p.poly([(32, 64), (42, 64), (41, 81), (38, 82), (31, 82)], VD)
    for x in range(16, 41, 6):
        p.line([(x, 67), (x + 3, 77), (x + 6, 67)], W if x < 30 else L)
    shape(p, [(12, 60), (45, 60), (46, 64), (44, 66), (13, 66), (11, 64)], L); runs(p, M, (13, 65, 31)); p.ell(16, 58, 25, 5, X); shape(p, [(15, 78), (42, 78), (42, 81), (15, 81)], L); runs(p, M, (16, 81, 26))
    p.line([(37, 60), (44, 46)], O, 3); p.line([(37, 60), (44, 46)], R); p.ell(43, 43, 4, 4, R)
    spine(p, 28, 52, 63, 7)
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
    # paper, older than the wall
    p.poly([(3, 3), (44, 2), (45, 52), (39, 59), (2, 59)] if which == 0 else [(2, 3), (37, 1), (38, 31), (1, 32)], '#34437f')
    if which == 0:
        p.poly([(45, 52), (39, 59), (39, 53)], L); p.rect(23, 4, 2, 2, R)
        wob(p, [(3, 3), (44, 2), (45, 52), (39, 59), (2, 59), (3, 3)], LINE, 4, GHOST); wob(p, [(7, 7), (40, 6), (41, 45), (6, 46), (7, 7)], GHOST, 5, GHOST)
        # a tall man with his arms out, all hands
        p.line(curve([(20, 15), (21, 10), (25, 9), (28, 12), (28, 17), (25, 21), (22, 20), (20, 15)], 5), LINE); p.dot(23, 15, LINE); p.dot(26, 15, LINE); runs(p, LINE, (22, 18, 4))
        p.line(curve([(21, 21), (17, 28), (15, 38), (14, 45)], 5), LINE); p.line(curve([(27, 21), (31, 29), (32, 38), (34, 45)], 5), LINE); p.line([(24, 22), (24, 31), (22, 45)], GHOST)
        p.line([(18, 25), (12, 22), (10, 14)], LINE); p.line([(30, 25), (35, 20), (37, 12)], LINE)
        for x, y in ((10, 13), (37, 11)):
            p.line([(x - 2, y - 3), (x, y), (x, y - 4)], LINE); p.line([(x + 3, y - 3), (x, y)], LINE)
        p.line([(38, 12), (40, 3)], W)
        runs(p, LINE, (9, 50, 13), (25, 50, 13)); runs(p, GHOST, (12, 54, 22)); p.line([(28, 57), (37, 51)], GHOST)
    else:
        wob(p, [(2, 3), (37, 1), (38, 31), (1, 32), (2, 3)], LINE, 8, GHOST)
        for x, y in ((9, 13), (19, 10), (29, 14)):
            p.line(curve([(x - 4, y), (x - 2, y - 5), (x + 3, y - 4), (x + 4, y + 1), (x + 2, y + 5), (x - 2, y + 5), (x - 4, y)], 4), LINE if x != 19 else GHOST)
            p.line([(x - 6, 30), (x - 4, y + 9), (x + 4, y + 9), (x + 6, 30)], GHOST)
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


# ---------------------------------------------------------------- the skull corridor

def alcove(which):
    """A niche as tall as two people. Somebody ought to be standing in every one."""
    p = Pix(56, 104)
    top = (0, 3, 1)[which]
    shape(p, [(3, 103), (3, 32 + top), (7, 20 + top), (15, 10 + top), (24, 5 + top), (32, 5 + top), (41, 10 + top), (49, 20 + top), (53, 32 + top), (53, 103)], D)
    p.line([(5, 100), (5, 33 + top), (9, 21 + top), (16, 12 + top), (25, 7 + top)], M); p.line([(26, 7 + top), (32, 7 + top), (39, 12 + top)], L)
    shape(p, [(11, 103), (11, 36 + top), (14, 26 + top), (20, 18 + top), (27, 15 + top), (35, 18 + top), (42, 26 + top), (45, 36 + top), (45, 103)], K, line=X, foot=X)
    # stones of the arch, not all the same size, and one's loose
    for a, b in (((8, 46), (11, 46)), ((4, 62), (11, 62)), ((4, 79), (11, 78)), ((45, 52), (52, 53)), ((45, 70), (52, 70)), ((45, 88), (52, 87)), ((9, 24), (14, 28)), ((18, 11), (21, 17)), ((38, 11), (35, 17)), ((48, 26), (43, 29))):
        p.line([(a[0], a[1] + top // 2), (b[0], b[1] + top // 2)], X)
    skull(p, 23, 1 + top, SMALL)
    if which == 0:
        # a robe, standing by itself, with a hymn book
        shape(p, [(20, 97), (18, 74), (20, 56), (22, 48), (25, 42), (31, 42), (34, 48), (37, 56), (38, 74), (37, 97), (31, 95), (25, 98)], VD); p.poly([(20, 74), (22, 56), (25, 46), (26, 60), (24, 94), (21, 95)], V)
        shape(p, [(23, 50), (22, 39), (28, 34), (34, 39), (33, 50), (28, 53)], V); p.poly([(25, 49), (24, 41), (28, 37), (32, 41), (31, 49), (28, 51)], K); dots(p, M, (26, 44), (30, 44))
        shape(p, [(20, 64), (28, 66), (36, 63), (36, 71), (28, 74), (20, 72)], W); p.line([(28, 66), (28, 73)], M); runs(p, L, (22, 67, 4), (22, 69, 4), (31, 67, 4), (31, 69, 3))
    elif which == 1:
        # this one went to look for the page. Hat's still here
        slab(p, 17, 90, 23, 12, M); p.rect(18, 91, 21, 3, L); shape(p, [(20, 90), (22, 87), (23, 80), (32, 79), (33, 87), (37, 90)], X, line=M); runs(p, R, (24, 86, 9)); p.line([(24, 56), (32, 55)], X); p.line([(26, 60), (31, 60)], X)
    else:
        # a skeleton at its post, asleep on its feet
        spine(p, 28, 54, 78, 5)
        for i, y in enumerate((55, 59, 63, 67)):
            w = (8, 9, 8, 6)[i]
            p.line([(28 - w, y + 3), (26, y)], W); p.line([(30, y), (28 + w, y + 3)], L)
        p.line([(19, 56), (17, 68), (20, 78)], W); p.line([(37, 56), (40, 68), (37, 80)], L); p.line([(23, 78), (33, 78)], W, 2); p.line([(25, 80), (24, 90), (25, 99)], W, 2); p.line([(32, 80), (33, 90), (32, 99)], L, 2)
        runs(p, W, (21, 100, 5), (31, 100, 5)); skull(p, 25, 43); p.rect(27, 46, 6, 3, W); runs(p, K, (26, 48, 3), (30, 49, 3))
    slab(p, 0, 98, 9, 6, M); slab(p, 47, 98, 9, 6, M); runs(p, L, (1, 99, 7), (48, 99, 7))
    return p


def singer(frame):
    """One of the front row, on a rail post. 0 and 1: in full voice. 2: not."""
    p = Pix(30, 50)
    x = 15
    # the post is a thigh bone on a brass foot
    shape(p, [(x - 7, 48), (x - 5, 44), (x + 5, 44), (x + 7, 48)], M); runs(p, L, (x - 4, 44, 8))
    p.rect(x - 3, 28, 6, 16, O); p.rect(x - 2, 28, 4, 16, W); p.rect(x + 1, 28, 1, 16, L); shape(p, [(x - 5, 42), (x - 3, 40), (x, 41), (x + 3, 40), (x + 5, 42), (x + 3, 45), (x - 3, 45)], W)
    # a collar, the way choirs wear them
    y = 0 if frame == 0 else 1 if frame == 1 else 3
    shape(p, [(x - 9, 29), (x - 7, 25), (x + 7, 25), (x + 9, 29), (x + 6, 32), (x + 3, 30), (x, 33), (x - 3, 30), (x - 6, 32)], V); runs(p, VD, (x - 6, 29, 4), (x + 3, 29, 4))
    if frame < 2:
        head = [(x - 8, 14 - y), (x - 7, 8 - y), (x - 3, 5 - y), (x + 4, 5 - y), (x + 8, 9 - y), (x + 8, 15 - y), (x + 5, 18 - y), (x - 5, 18 - y)]
        shape(p, [(a, b + 1) for a, b in head], W); p.poly([(x + 4, 7 - y), (x + 7, 10 - y), (x + 7, 15 - y), (x + 4, 18 - y)], L)
        # mouth: all of it
        shape(p, [(x - 5, 18 - y), (x + 5, 18 - y), (x + 5, 26), (x + 3, 28), (x - 3, 28), (x - 5, 26)], K); shape(p, [(x - 5, 25), (x + 5, 25), (x + 4, 28), (x - 4, 28)], L)
        for i in (-4, -1, 2):
            p.rect(x + i, 19 - y, 2, 2, W)
        p.poly([(x - 1, 27), (x + 2, 27), (x + 1, 24), (x, 24)], R)
        for e in (-6, 1):
            p.rect(x + e, 11 - y, 4, 4, K); p.rect(x + e + 1, 10 - y, 3, 1, K)
        dots(p, K, (x - 1, 16 - y), (x, 16 - y))
    else:
        shape(p, [(x - 8, 19), (x - 7, 13), (x - 3, 10), (x + 4, 10), (x + 8, 14), (x + 8, 20), (x + 5, 24), (x + 4, 27), (x - 4, 27), (x - 5, 24)], W); p.poly([(x + 4, 12), (x + 7, 15), (x + 7, 20), (x + 4, 25)], L)
        p.line([(x - 6, 18), (x - 5, 19), (x - 3, 19), (x - 2, 18)], K); p.line([(x + 1, 18), (x + 2, 19), (x + 4, 19), (x + 5, 18)], K); dots(p, K, (x - 1, 21), (x, 21)); runs(p, K, (x - 3, 24, 7)); dots(p, L, (x - 2, 23), (x, 25), (x + 2, 25))
    return p


def singers():
    s = Pix(90, 50)
    for i in range(3):
        s.paste(singer(i), i * 30)
    return s


def ribs():
    """What bars the way while they sing: ribs, up out of the carpet, and what's left to see when they're down."""
    p = Pix(48, 44)
    for x, h, b in ((4, 34, 3), (13, 39, -2), (19, 31, -3)):
        pts = [(x - 3, 42), (x - 2, 42 - h * .55), (x + b, 42 - h), (x + 2, 42 - h * .5), (x + 3, 42)]
        shape(p, pts, W); p.poly([(x + 1, 42), (x + 1, 42 - h * .5), (x + b, 45 - h), (x + 2, 42 - h * .5), (x + 2, 42)], L)
    shape(p, [(0, 43), (1, 40), (23, 40), (24, 43)], D)
    for x in (28, 37, 43):
        shape(p, [(x - 2, 42), (x, 38), (x + 2, 42)], L)
    shape(p, [(24, 43), (25, 41), (46, 41), (47, 43)], D)
    return p


# ---------------------------------------------------------------- practice rooms: small things that stand about

def lectern():
    p = Pix(26, 44)
    shape(p, [(5, 43), (10, 38), (16, 38), (21, 43), (16, 41), (10, 41)], D); p.rect(12, 20, 3, 19, O); p.rect(13, 20, 1, 19, M)
    shape(p, [(2, 22), (4, 6), (22, 4), (24, 20)], M); shape(p, [(5, 18), (6, 5), (13, 6), (20, 3), (21, 16), (13, 19)], W); p.line([(13, 7), (13, 18)], L)
    for y in (8, 11, 14):
        p.line([(7, y + 1), (11, y + 1)], M); p.line([(15, y), (19, y - 1)], M)
    dots(p, R, (17, 6), (18, 6), (17, 7)); runs(p, L, (3, 21, 20))
    return p


def crate():
    p = Pix(32, 36)
    for x, h, lean in ((8, 18, -2), (14, 22, 1), (20, 17, 3), (25, 13, 2)):
        p.line([(x, 20), (x + lean, 20 - h * .4)], O, 3); p.line([(x, 20), (x + lean, 20 - h * .4)], L)
        for s in (-2, 2):
            p.line([(x + lean, 21 - h * .4), (x + lean + s, 18 - h * .4), (x + lean + s, 20 - h * .85)], W if s < 0 else L)
    shape(p, [(2, 17), (29, 17), (30, 34), (3, 34)], D); p.rect(4, 18, 24, 3, K); p.rect(3, 22, 26, 5, M); p.rect(3, 28, 26, 5, M); runs(p, D, (8, 24, 7), (17, 30, 9)); p.rect(5, 18, 3, 16, L); p.rect(25, 18, 3, 16, L); dots(p, D, (6, 24), (6, 30), (26, 24), (26, 30))
    p.line([(12, 24), (18, 27), (13, 30)], R)
    return p


def pages():
    """Page one, and page one, and page one."""
    p = Pix(32, 34)
    r = random.Random(6)
    y = 32
    while y > 9:
        w = r.randint(17, 24); x = 15 - w // 2 + r.randint(-3, 4)
        slab(p, x, y - 4, w, 5, r.choice((W, W, L, W, V)), r=0); runs(p, M, (x + 2, y - 2, r.randint(4, w - 6)))
        y -= 3
    shape(p, [(6, 8), (20, 3), (25, 9), (11, 13)], W); p.line([(10, 8), (18, 5)], M); p.line([(12, 10), (20, 7)], M)
    return p


def candles():
    p = Pix(28, 58)
    shape(p, [(8, 57), (11, 52), (16, 52), (20, 57)], M); p.rect(12, 24, 4, 29, O); p.rect(13, 24, 2, 29, L); shape(p, [(11, 38), (13, 36), (16, 37), (17, 40), (14, 42), (11, 41)], M)
    p.line(curve([(4, 18), (5, 26), (13, 30), (22, 25), (24, 16)], 6), O, 4); p.line(curve([(4, 18), (5, 26), (13, 30), (22, 25), (24, 16)], 6), M, 2)
    for x, y, h in ((4, 17, 8), (13, 22, 12), (23, 15, 6)):
        p.rect(x - 2, y, 5, 2, L); p.rect(x - 1, y - h, 3, h, W); p.rect(x + 1, y - h + 1, 1, h, L)
        if x != 23:
            p.art(x - 1, y - h - 4, ['.G.', 'GWG', 'GWG', 'gGg'], {'G': G, 'W': W, 'g': GD})
        else:
            dots(p, FAINT, (x, y - h - 2), (x + 1, y - h - 4))
    return p


def pipe():
    """Out of the organ. It still breathes."""
    p = Pix(24, 62)
    shape(p, [(4, 60), (4, 10), (18, 10), (18, 60)], M); p.rect(6, 11, 3, 48, L); p.rect(15, 11, 2, 48, D); shape(p, [(3, 10), (5, 6), (17, 5), (20, 9), (17, 13), (5, 13)], L); p.ell(6, 7, 11, 4, K)
    shape(p, [(7, 38), (16, 38), (15, 46), (11, 49), (8, 46)], K, line=O); p.line([(8, 38), (15, 38)], W); p.line([(13, 20), (15, 24), (13, 28)], D); runs(p, R, (4, 54, 14)); runs(p, RD, (4, 55, 14)); p.line([(17, 54), (21, 52), (22, 57)], R)
    return p


def closet(which):
    """The door of a practice room, on a wall that isn't there. Somebody's behind every one."""
    p = Pix(44, 80)
    q = (1, 0, 2)[which]
    p.poly([(3, 79), (3, 6 + q), (40, 4), (41, 79)], M); p.line([(5, 78), (5, 8 + q), (38, 6)], L); p.poly([(8, 79), (8, 11 + q), (35, 10), (36, 79)], D if which != 2 else K)
    wob(p, [(3, 79), (3, 6 + q), (40, 4), (41, 79)], O, 20 + which); wob(p, [(8, 79), (8, 11 + q), (35, 10), (36, 79)], X, 30 + which)
    if which == 0:
        shape(p, [(13, 17), (30, 16), (31, 40), (12, 41)], GD, line=X, foot=X); p.poly([(14, 18), (29, 17), (22, 28), (14, 32)], G)
        p.line(curve([(16, 40), (17, 33), (19, 26), (24, 25), (27, 30), (27, 40)], 4), K, 2); p.poly(curve([(16, 40), (17, 33), (19, 26), (24, 25), (27, 30), (27, 40)], 4), K); dots(p, G, (20, 31), (24, 31))
        slab(p, 12, 48, 21, 24, M, line=X, foot=X); p.rect(14, 50, 17, 20, D); dots(p, LINE, (31, 58), (32, 58), (31, 59))
    elif which == 1:
        # a notice on it, and light under it
        shape(p, [(14, 22), (29, 24), (28, 38), (13, 36)], W); p.line([(17, 28), (25, 29)], M); slab(p, 12, 46, 21, 26, M, line=X, foot=X); p.rect(14, 48, 17, 22, D); p.line([(17, 31), (23, 32)], R); runs(p, G, (11, 78, 9)); runs(p, GD, (20, 78, 13)); dots(p, LINE, (12, 57), (12, 58), (11, 57))
    else:
        # off its hinge
        shape(p, [(12, 79), (18, 16), (38, 20), (34, 79)], M); p.poly([(16, 74), (20, 22), (34, 25), (31, 74)], D); dots(p, LINE, (31, 52), (32, 53)); p.line([(4, 20), (9, 22)], LINE)
        p.art(24, 40, SMALL, BONE)
    return p


# ---------------------------------------------------------------- the gallery

def portrait(which):
    """Conductors, all of them the same man."""
    w, h = ((46, 60), (58, 44), (38, 48))[which]
    p = Pix(w, h)
    slab(p, 0, 2, w, h - 2, M, r=2); p.rect(2, 4, w - 4, 2, L); p.rect(2, 4, 1, h - 8, L); slab(p, 5, 7, w - 10, h - 12, X, line=D)
    for x, y in ((2, 4), (w - 5, 4), (2, h - 5), (w - 5, h - 5)):
        p.rect(x, y, 3, 3, R)
    if which == 0:
        shape(p, [(10, 53), (12, 42), (18, 36), (28, 36), (34, 41), (36, 53)], K, line=D); p.poly([(20, 37), (27, 37), (24, 47)], W); shape(p, [(20, 40), (23, 41), (26, 39), (26, 42), (23, 42), (20, 43)], R, line=None)
        skull(p, 18, 20, ['..wwwwww..', '.wwwwwwwl.', 'wwwwwwwwwl', 'wkkkwwkkkl', 'wkkwwwwkkl', 'wwwwkwwwwl', '.wwwkwwwl.', '..wkwkwl..', '..wwwwl...', '...wwl....']); p.line([(17, 17), (16, 23)], VD, 2); p.line([(30, 17), (31, 24)], VD, 2); p.line([(19, 17), (28, 17)], VD, 3)
    elif which == 1:
        # only his hands: the painter ran out of wall
        for x, s in ((14, 1), (43, -1)):
            p.line([(x, 38), (x + s * 2, 28)], O, 7); p.line([(x, 38), (x + s * 2, 28)], K, 5); p.rect(x + s * 2 - 3, 25, 7, 3, W)
            for i, (dx, dy) in enumerate(((-4, -9), (-1, -13), (2, -12), (5, -8))):
                p.line([(x + s * 2 + dx // 2, 25), (x + s * 2 + dx, 25 + dy)], W if i % 2 else L, 2 if i in (1, 2) else 1)
        p.line([(18, 14), (30, 10)], R)
    else:
        # turned to the wall
        p.rect(7, 9, w - 14, h - 16, D); p.line([(8, 10), (w - 9, h - 9)], X); p.line([(w - 9, 10), (8, h - 9)], X); p.line([(12, 9), (19, 3), (26, 9)], L); p.rect(13, 20, 12, 8, W); p.line([(15, 23), (22, 23)], M); p.line([(15, 25), (19, 25)], M)
    return p


def rail():
    """The gallery's edge: bones on end, with a cushion for elbows. One's been leaned through."""
    p = Pix(120, 34)
    for i, x in enumerate(range(8, 118, 13)):
        if i == 5:
            p.line([(x, 32), (x + 6, 14)], O, 4); p.line([(x, 32), (x + 6, 14)], L, 2); continue
        p.rect(x - 2, 9, 5, 22, O); p.rect(x - 1, 9, 3, 22, W if i % 3 else L); shape(p, [(x - 4, 11), (x - 2, 8), (x, 10), (x + 2, 8), (x + 4, 11), (x + 2, 13), (x - 2, 13)], W); shape(p, [(x - 3, 27), (x, 25), (x + 3, 27), (x + 3, 30), (x - 3, 30)], L)
    shape(p, [(1, 7), (3, 2), (116, 2), (119, 7), (117, 10), (3, 10)], V); p.rect(3, 7, 114, 2, VD); runs(p, L, (6, 3, 21), (48, 3, 13), (91, 3, 17)); shape(p, [(0, 30), (119, 30), (119, 33), (0, 33)], M)
    return p


# ---------------------------------------------------------------- Mezza's dressing room

def vanity():
    """Half the bulbs, all of the flowers."""
    p = Pix(86, 92)
    shape(p, [(12, 54), (11, 14), (16, 6), (28, 2), (56, 2), (68, 6), (74, 14), (73, 54)], M); shape(p, [(20, 52), (19, 17), (24, 11), (32, 9), (54, 9), (62, 12), (66, 18), (65, 52)], X, line=D, foot=D)
    p.poly([(26, 48), (24, 30), (38, 12), (48, 12), (30, 48)], D); p.poly([(40, 48), (58, 16), (61, 20), (48, 48)], D)
    p.line([(57, 12), (52, 20), (56, 25), (51, 33)], L); p.line([(52, 20), (46, 22)], L)
    for i, (x, y) in enumerate(((13, 46), (13, 34), (13, 22), (18, 10), (30, 4), (43, 3), (55, 4), (67, 10), (70, 22), (70, 34), (70, 46))):
        lit = i in (1, 3, 4, 8, 9)
        p.ell(x - 1, y, 5, 5, O); p.ell(x, y, 3, 3, G if lit else D); p.dot(x + 1, y, W if lit else M)
    # a note stuck in the frame, a wig, pots and one brush for a face that's mostly gaps
    slab(p, 58, 34, 12, 9, W); runs(p, M, (60, 36, 7), (60, 38, 5)); dots(p, R, (66, 40), (67, 40))
    shape(p, [(2, 56), (84, 56), (86, 61), (85, 64), (1, 64), (0, 61)], L); runs(p, M, (2, 63, 82), (30, 59, 14))
    shape(p, [(5, 64), (81, 64), (79, 90), (72, 90), (70, 74), (54, 72), (32, 72), (16, 74), (14, 90), (7, 90)], D); p.rect(20, 66, 46, 4, X); p.rect(8, 66, 2, 23, M)
    for x in (9, 62):
        slab(p, x, 66, 14, 9, M, line=X, foot=X); p.dot(x + 7, 70, W)
    shape(p, [(14, 57), (12, 48), (15, 41), (22, 39), (28, 43), (29, 52), (27, 57)], V); p.line([(17, 44), (16, 55)], VD); p.line([(22, 42), (22, 55)], VD); p.line([(26, 46), (26, 55)], VD); shape(p, [(18, 57), (18, 51), (24, 51), (24, 57)], W)
    for x, y, w, col in ((35, 52, 7, W), (43, 54, 5, R), (49, 50, 5, L)):
        slab(p, x, y, w, 58 - y, col); runs(p, M, (x + 1, y + 2, w - 2))
    p.line([(52, 50), (55, 42)], W); p.rect(54, 39, 3, 4, R)
    return p


def flowers():
    """From an admirer. The admirer has her handwriting."""
    p = Pix(44, 60)
    for x, y, b in ((11, 14, 20), (22, 7, 21), (32, 13, 23), (17, 22, 20), (28, 22, 23), (7, 25, 18), (37, 24, 25)):
        p.line([(x, y + 4), (b, 40)], O, 3); p.line([(x, y + 4), (b, 40)], M)
    for x, y, a, b in ((11, 14, R, RD), (22, 7, W, L), (32, 13, R, RD), (17, 22, V, VD), (28, 22, W, L), (7, 25, W, L), (37, 24, V, VD)):
        shape(p, [(x - 5, y), (x - 4, y - 4), (x, y - 5), (x + 4, y - 4), (x + 5, y), (x + 3, y + 4), (x - 3, y + 4)], a); p.line([(x - 3, y), (x, y + 2), (x + 3, y - 1)], b); p.line([(x - 1, y - 2), (x + 1, y - 1)], b)
    for a, b in ((14, 33), (31, 34)):
        shape(p, [(a - 5, b), (a, b - 3), (a + 5, b), (a, b + 3)], M)
    shape(p, [(13, 38), (31, 38), (29, 44), (34, 50), (32, 57), (28, 59), (16, 59), (12, 57), (10, 50), (15, 44)], L); p.poly([(24, 39), (30, 39), (28, 44), (33, 50), (31, 56), (27, 58), (22, 58), (27, 50)], M); p.line([(14, 50), (17, 48), (20, 51), (23, 48)], D)
    slab(p, 28, 34, 13, 8, W); runs(p, M, (30, 36, 8), (30, 38, 5))
    return p


def screen():
    """To change behind. A gown over the top, and shoes for no feet."""
    p = Pix(72, 76)
    for i, (x, w, y, t) in enumerate(((2, 21, 8, M), (24, 22, 4, D), (47, 22, 9, M))):
        shape(p, [(x, 70), (x, y + 4), (x + 5, y), (x + w - 5, y), (x + w, y + 4), (x + w, 70)], t); shape(p, [(x + 4, 62), (x + 4, y + 8), (x + 8, y + 5), (x + w - 8, y + 5), (x + w - 4, y + 8), (x + w - 4, 62)], V if i != 1 else VD, line=X, foot=X)
        p.rect(x + 1, 71, 2, 4, D); p.rect(x + w - 2, 71, 2, 4, D)
    # one long tune runs over all three panels
    for x, y in ((9, 46), (15, 40), (30, 34), (39, 42), (54, 30), (62, 38)):
        p.art(x - 2, y, ['.aa', 'aaa', 'aa.'], {'a': L}); p.rect(x + 1, y - 9, 1, 10, L)
    p.line([(10, 37), (16, 31)], L); p.line([(31, 25), (40, 33)], L)
    shape(p, [(42, 3), (52, 6), (66, 4), (69, 14), (66, 30), (68, 44), (60, 48), (52, 45), (46, 47), (45, 28), (41, 14)], R); p.poly([(56, 8), (66, 6), (67, 14), (64, 30), (66, 43), (60, 46), (58, 26)], RD); p.line([(48, 8), (50, 24), (49, 44)], RD); dots(p, W, (45, 45), (50, 44), (55, 45), (60, 47), (65, 44))
    shape(p, [(8, 74), (9, 69), (14, 71), (19, 74)], R); shape(p, [(20, 75), (21, 70), (26, 72), (31, 75)], R)
    return p


# ---------------------------------------------------------------- the organ

def organ():
    """It fills the wall. The pipes are somebody's, the mouths are somebody else's."""
    p = Pix(212, 128)
    # pipes: three towers and two dips between them, none of them quite level
    r = random.Random(4)
    for x in range(12, 200, 11):
        t = abs(x - 104)
        top = 16 + int(12 * math.sin(t / 21.0 + 2.2) + t * .18) + r.randint(-2, 2)
        w = 10
        shape(p, [(x, 88), (x, top + 4), (x + w, top + 4), (x + w, 88)], M); p.rect(x + 2, top + 5, 2, 82 - top, L); p.rect(x + w - 2, top + 5, 2, 82 - top, D)
        shape(p, [(x - 1, top + 3), (x + 1, top), (x + w - 1, top), (x + w + 1, top + 3), (x + w - 1, top + 6), (x + 1, top + 6)], L); p.rect(x + 2, top + 1, w - 4, 3, K)
        y = 62 + (x * 7) % 9
        shape(p, [(x + 2, y), (x + w - 2, y), (x + w - 3, y + 7), (x + w // 2, y + 10), (x + 3, y + 7)], K, line=O); runs(p, W, (x + 3, y, w - 5))
    # a beam of long bones across them, and one that sits where it shouldn't
    for a, b, y in ((6, 74, 50), (72, 140, 46), (138, 206, 51)):
        shape(p, [(a, y + 1), (a + 3, y - 2), (a + 6, y), (b - 6, y), (b - 3, y - 2), (b, y + 1), (b - 1, y + 5), (b - 4, y + 6), (b - 7, y + 4), (a + 7, y + 4), (a + 4, y + 6), (a + 1, y + 5)], W); runs(p, L, (a + 7, y + 3, b - a - 14))
    # the case
    shape(p, [(4, 86), (208, 86), (211, 92), (209, 127), (3, 127), (1, 92)], D); p.rect(5, 87, 202, 3, L); p.rect(5, 90, 202, 2, M)
    for x, w in ((8, 38), (50, 20), (142, 20), (166, 38)):
        slab(p, x, 96, w, 26, M, line=X, foot=X); p.rect(x + 3, 99, w - 6, 20, D)
    for x in (27, 185):
        skull(p, x - 4, 103)
        p.line([(x - 13, 116), (x - 8, 104), (x - 13, 101)], L); p.line([(x + 13, 116), (x + 8, 104), (x + 13, 101)], L)
    # stops: some of them pulled out, one of them a tooth
    for i in range(6):
        x = 52 + (i % 3) * 6; y = 101 + (i // 3) * 8
        p.ell(x, y, 4, 4, W if i != 4 else R); p.ell(x + 92, y + (i == 1), 4, 4, W if i != 3 else GD)
    # three rows of keys, stepped, a few gone
    for k in range(3):
        y = 92 + k * 9; x0 = 78 - k * 2; n = 56 + k * 4
        shape(p, [(x0, y), (x0 + n, y), (x0 + n + 2, y + 8), (x0 - 2, y + 8)], W); 
        for x in range(x0 + 3, x0 + n, 4):
            p.rect(x, y + 1, 1, 7, M)
        for i, x in enumerate(range(x0 + 2, x0 + n - 2, 4)):
            if i % 7 not in (2, 6) and (i, k) != (5, 1):
                p.rect(x, y + 1, 2, 4, K)
        if k == 1:
            p.rect(x0 + 32, y + 1, 7, 7, K)
    shape(p, [(72, 119), (140, 119), (143, 127), (69, 127)], X)
    # a candle on the end of it, and wax down the side
    for x, h in ((66, 12), (146, 8)):
        p.rect(x - 2, 86 - h, 5, h, O); p.rect(x - 1, 87 - h, 3, h - 1, W); p.art(x - 1, 82 - h, ['.G.', 'GWG', 'GWG', 'gGg'], {'G': G, 'W': W, 'g': GD}); p.rect(x, 86, 1, 5, W)
    return p


def bigpipe(n):
    """One to play: 0 the short one, 2 the tall. Beside it, ringing."""
    h = (34, 50, 68)[n]
    two = Pix(56, 74)
    for ring in (0, 1):
        p = Pix(28, 74); y = 72 - h
        shape(p, [(7, 66), (7, y + 4), (20, y + 4), (20, 66)], L if ring else M); p.rect(9, y + 5, 3, 60 - y, W if ring else L); p.rect(17, y + 5, 2, 60 - y, M if ring else D)
        shape(p, [(5, y + 4), (8, y), (19, y), (22, y + 4), (19, y + 7), (8, y + 7)], W if ring else L); p.rect(9, y + 1, 9, 4, K)
        m = 66 - (13, 17, 20)[n]
        shape(p, [(9, m), (18, m), (17, m + (9 if ring else 5)), (13, m + (12 if ring else 7)), (10, m + (9 if ring else 5))], K, line=O); runs(p, W, (10, m, 8))
        if ring:
            p.poly([(12, m + 9), (15, m + 9), (14, m + 6)], R); p.line([(2, y + 2), (1, y + 6)], W); p.line([(25, y + 1), (26, y + 5)], W); p.line([(24, y - 3), (26, y - 2)], L)
        shape(p, [(3, 73), (4, 66), (23, 66), (24, 73)], D); runs(p, M, (5, 67, 17)); 
        two.paste(p, ring * 28)
    return two


# ---------------------------------------------------------------- the library

def shelves(which):
    p = Pix(74, 104)
    shape(p, [(2, 10), (5, 5), (69, 5), (72, 10), (70, 14), (4, 14)], L); runs(p, M, (5, 13, 64)); slab(p, 4, 13, 66, 90, M); p.rect(6, 15, 2, 86, L); p.rect(65, 15, 4, 86, D)
    r = random.Random(20 + which)
    for k, (y, h) in enumerate(((16, 19), (37, 19), (58, 19), (79, 17))):
        p.rect(9, y, 55, h, K); p.rect(9, y, 55, 2, X); runs(p, L, (8, y + h, 57)); runs(p, D, (8, y + h + 1, 57))
        x = 10; gap = r.randint(20, 44)
        while x < 58:
            if abs(x - gap) < 5 and k != 3:
                kind = (k + which) % 4
                if kind == 0:
                    skull(p, x, y + h - 9); x += 12
                elif kind == 1:
                    p.poly([(x, y + h), (x + 4, y + h), (x + 11, y + 6), (x + 7, y + 5)], V); p.line([(x + 4, y + h - 1), (x + 11, y + 6)], VD); x += 13
                elif kind == 2:
                    p.rect(x + 2, y + h - 7, 2, 7, W); p.art(x + 1, y + h - 11, ['.G.', 'GWG', 'gGg'], {'G': G, 'W': W, 'g': GD}); runs(p, L, (x, y + h - 1, 7)); x += 10
                else:
                    for i, col in enumerate((R, W, D)):
                        slab(p, x, y + h - 4 - i * 4, 13 - i, 4, col, r=0)
                    x += 15
                gap = -99; continue
            w = r.choice((3, 4, 4, 5, 6)); t = r.randint(10, 15); a, b = r.choice(((M, D), (L, M), (D, X), (V, VD), (W, L), (D, X), (RD, X)))
            if r.random() < .08:
                x += w; continue
            p.rect(x, y + h - t, w, t, a); p.rect(x + w - 1, y + h - t, 1, t, b)
            if w > 3:
                runs(p, b, (x, y + h - t + 3, w), (x, y + h - 3, w)) if t % 2 else p.rect(x + 1, y + h - t + 3, w - 3, 3, W if a != W else M)
            x += w
    # on top, and hanging out
    if which == 0:
        for i, (x, w) in enumerate(((12, 22), (14, 19), (11, 21))):
            slab(p, x, 1 + (2 - i) * 1, w, 3, (V, W, D)[i], r=0)
        shape(p, [(44, 6), (43, 1), (47, 0), (58, 0), (62, 2), (60, 6)], M)
        p.line([(30, 57), (29, 66), (33, 70)], W); p.line([(31, 57), (31, 64)], L)
    else:
        spine(p, 58, 0, 7, 7); slab(p, 20, 1, 15, 5, L); runs(p, D, (22, 3, 9))
    return p


def ladder():
    p = Pix(34, 108)
    for a, b in (((4, 106), (16, 2)), ((22, 106), (30, 2))):
        p.line([a, b], O, 5); p.line([a, b], L, 3); p.line([(a[0] + 1, a[1]), (b[0] + 1, b[1])], M)
    for i in range(9):
        y = 96 - i * 11
        if i != 5:
            x0 = 5 + (106 - y) * 12 // 104; x1 = 22 + (106 - y) * 8 // 104
            p.rect(x0, y - 1, x1 - x0, 4, O); p.rect(x0, y, x1 - x0, 2, W if i % 3 else L)
    p.line([(6, 45), (3, 58), (6, 70)], R, 2); p.line([(3, 58), (0, 66)], RD, 2)
    return p


def desk():
    """Paige's. The stamp says what it says."""
    p = Pix(84, 58)
    shape(p, [(6, 32), (78, 32), (76, 57), (66, 57), (64, 44), (22, 44), (20, 57), (8, 57)], D); p.rect(9, 33, 66, 3, X); p.rect(9, 37, 2, 19, M)
    for x in (10, 63):
        slab(p, x, 38, 11, 7, M, line=X, foot=X); p.dot(x + 5, 41, W)
    shape(p, [(2, 24), (82, 24), (84, 29), (83, 32), (1, 32), (0, 29)], L); runs(p, M, (2, 31, 80), (36, 27, 12))
    # books both ends, lamp, a page she's covering
    for i, (x, w, col) in enumerate(((6, 24, V), (8, 21, W), (5, 23, D), (9, 18, R))):
        slab(p, x, 21 - i * 4, w, 5, col, r=0); runs(p, VD if col in (V, R) else M, (x + 2, 23 - i * 4, w - 8))
    shape(p, [(62, 25), (64, 22), (74, 22), (76, 25)], M); p.rect(68, 10, 2, 12, L); shape(p, [(60, 12), (64, 3), (74, 3), (78, 12)], RD); p.poly([(64, 11), (66, 4), (70, 4), (69, 11)], R); p.rect(62, 12, 15, 2, G)
    shape(p, [(38, 28), (41, 21), (55, 21), (57, 28)], W); p.line([(42, 24), (54, 24)], L); p.line([(48, 18), (51, 12)], O, 3); p.line([(48, 18), (51, 12)], L)
    shape(p, [(33, 25), (33, 18), (36, 15), (38, 18), (38, 25)], M)
    return p


# ---------------------------------------------------------------- the interval bar

def barback():
    """Every bottle is full."""
    p = Pix(150, 58)
    # shelves of bottles, every one full
    slab(p, 14, 4, 122, 50, D); p.rect(16, 6, 118, 46, K); p.rect(16, 6, 118, 2, X)
    r = random.Random(9)
    for y in (27, 48):
        runs(p, L, (16, y, 118)); runs(p, M, (16, y + 1, 118)); x = 19
        while x < 128:
            w = r.choice((5, 6, 7)); t = r.randint(10, 16); a, b = r.choice(((M, D), (L, M), (V, VD), (D, X), (W, L), (M, D), (R, RD)))
            if r.random() < .14 and x < 120:
                skull(p, x, y - 9); x += 13; continue
            p.rect(x, y - t + 5, w, t - 5, a); p.rect(x + w - 1, y - t + 5, 1, t - 5, b); p.rect(x + w // 2 - 1, y - t, 2, 6, a); p.dot(x + w // 2 - 1, y - t, W); p.rect(x + 1, y - 7, w - 2, 4, W if a != W else M)
            x += w + r.choice((1, 1, 2, 4))
    for x in (12, 132):
        slab(p, x, 2, 6, 54, M); p.rect(x + 1, 3, 2, 52, L)
    # a bell on a bracket, for when it starts
    shape(p, [(72, 14), (74, 8), (77, 6), (80, 8), (82, 14), (84, 16), (70, 16)], G); p.poly([(78, 8), (80, 9), (81, 15), (77, 15)], GD); p.rect(76, 16, 3, 2, W)
    return p


def bar():
    """Open in the interval."""
    p = Pix(150, 96)
    # the counter, padded, with a rail for feet
    shape(p, [(3, 66), (147, 66), (145, 94), (5, 94)], V)
    for x in range(6, 144, 17):
        p.line([(x, 70), (x + 8, 79), (x, 88)], VD); p.line([(x + 17, 70), (x + 9, 79), (x + 17, 88)], VD); p.dot(x + 8, 79, W)
    p.rect(5, 67, 140, 3, X); shape(p, [(0, 58), (150, 58), (150, 64), (148, 67), (2, 67), (0, 64)], L); runs(p, M, (1, 65, 148), (12, 61, 14), (88, 61, 21)); p.rect(4, 90, 142, 2, G); runs(p, GD, (4, 91, 142))
    # one glass, polished to a point; a bowl of teeth
    p.art(38, 47, ['w.....l', 'w.....l', 'wl...ll', '.wlll..', '...w...', '...w...', '...w...', '...w...', '.wwwww.'], {'w': W, 'l': L})
    shape(p, [(104, 52), (120, 52), (117, 59), (107, 59)], M); p.art(105, 48, ['..ww.ww.ww....', '.wwlwwlwwlww..', 'wwlwwlwwlwwlw.', 'wlwwlwwlwwlwww'], {'w': W, 'l': L})
    slab(p, 58, 51, 17, 8, W); runs(p, R, (60, 53, 12)); runs(p, M, (60, 55, 8))
    p.im = p.im.crop((0, 44, 150, 96)); p.h = 52
    return p


def stool():
    p = Pix(22, 34)
    p.line([(8, 14), (4, 32)], O, 4); p.line([(8, 14), (4, 32)], L, 2); p.line([(14, 14), (18, 32)], O, 4); p.line([(14, 14), (18, 32)], M, 2); p.line([(6, 25), (16, 25)], M)
    shape(p, [(2, 10), (3, 6), (8, 4), (15, 4), (19, 6), (20, 10), (17, 13), (5, 13)], R); p.poly([(3, 10), (19, 10), (17, 12), (5, 12)], RD); p.line([(6, 6), (12, 5)], W)
    return p


# ---------------------------------------------------------------- the house: stalls, wings, stage

def seats(n):
    """A bit of a row. Folded, all of them, except the one somebody was sitting in."""
    p = Pix(24 * n + 4, 34)
    for i in range(n):
        x = 2 + i * 24; up = i != 1
        shape(p, [(x + 2, 30), (x + 1, 8), (x + 5, 3), (x + 12, 1), (x + 18, 3), (x + 22, 8), (x + 21, 30)], V); p.poly([(x + 4, 28), (x + 4, 9), (x + 8, 5), (x + 15, 5), (x + 19, 9), (x + 19, 28)], VD); p.line([(x + 6, 8), (x + 10, 5), (x + 14, 5)], V)
        if up:
            shape(p, [(x + 3, 18), (x + 20, 18), (x + 20, 29), (x + 3, 29)], V); p.rect(x + 5, 20, 13, 1, VD); p.ell(x + 10, 22, 4, 4, L)
        else:
            shape(p, [(x + 3, 20), (x + 20, 20), (x + 21, 26), (x + 2, 26)], V); slab(p, x + 7, 17, 10, 5, W); runs(p, R, (x + 9, 19, 5))
    for i in range(n + 1):
        x = 1 + i * 24
        shape(p, [(x, 33), (x, 15), (x + 3, 13), (x + 4, 15), (x + 4, 33)], L if i % 2 == 0 else M); 
    return p


def lastdoor(open_):
    """No handle, no keyhole. Four lamps, which the game lights."""
    p = Pix(92, 116)
    shape(p, [(6, 115), (6, 42), (12, 28), (24, 17), (38, 11), (54, 11), (68, 17), (80, 28), (86, 42), (86, 115)], M); p.line([(9, 112), (9, 43), (15, 30), (26, 20), (39, 14), (54, 14)], L)
    shape(p, [(17, 115), (17, 46), (22, 35), (31, 27), (41, 23), (51, 23), (61, 27), (70, 35), (75, 46), (75, 115)], K if open_ else D, line=X, foot=X)
    if not open_:
        # a face, asleep, as big as the door: two lids, and a mouth that's shut
        for x in (24, 50):
            shape(p, [(x, 60), (x + 3, 52), (x + 9, 49), (x + 15, 52), (x + 18, 60), (x + 9, 65)], M, line=X, foot=K); p.line([(x + 1, 61), (x + 9, 65), (x + 17, 61)], K, 2); runs(p, L, (x + 5, 52, 7))
        p.poly([(46, 66), (42, 76), (50, 76)], X); p.line([(27, 90), (65, 90)], K, 2)
        for i, x in enumerate(range(30, 64, 6)):
            p.rect(x, 86 - (i % 2), 5, 9 + i % 2, X); p.rect(x + 1, 86, 3, 8, L if i != 3 else K)
        p.line([(24, 88), (27, 90), (24, 93)], X); p.line([(68, 88), (65, 90), (68, 93)], X); p.line([(46, 28), (46, 44)], X); p.line([(33, 104), (59, 104)], X); p.line([(36, 108), (56, 108)], X)
    else:
        p.poly([(30, 115), (40, 84), (52, 84), (62, 115)], X); p.poly([(40, 115), (44, 84), (48, 84), (52, 115)], D)
    # hands for hinges
    for x, s in ((3, 1), (89, -1)):
        for y in (52, 88):
            for i in range(4):
                p.line([(x, y + i * 4), (x + s * (13 - i % 2 * 2), y + i * 4 + 1)], O, 3); p.line([(x, y + i * 4), (x + s * (13 - i % 2 * 2), y + i * 4 + 1)], W if i < 2 else L)
    slab(p, 0, 106, 17, 10, M); slab(p, 75, 106, 17, 10, M); runs(p, L, (1, 107, 15), (76, 107, 15))
    return p


def lamp():
    """Off, and on."""
    two = Pix(32, 26)
    for on in (0, 1):
        p = Pix(16, 26)
        p.rect(7, 0, 2, 6, D); shape(p, [(3, 9), (5, 5), (11, 5), (13, 9)], M); shape(p, [(4, 10), (12, 10), (13, 18), (10, 22), (6, 22), (3, 18)], G if on else X, line=O if on else D); 
        if on:
            p.poly([(6, 19), (6, 15), (8, 11), (10, 15), (10, 19)], W); p.line([(12, 11), (12, 18), (10, 21)], GD)
        else:
            p.line([(6, 12), (5, 17)], M)
        shape(p, [(6, 22), (10, 22), (9, 25), (7, 25)], M); two.paste(p, on * 16)
    return two


def drape(side):
    """What hangs at the side of a stage, floor to where it stops being seen."""
    p = Pix(64, 170)
    shape(p, [(2, 0), (60, 0), (58, 30), (50, 62), (36, 92), (30, 100), (36, 124), (40, 150), (38, 168), (3, 168)], V)
    for pts in ([(12, 0), (21, 0), (20, 50), (14, 92), (10, 92), (13, 48)], [(32, 0), (44, 0), (40, 40), (28, 80), (22, 94), (18, 94), (30, 44)], [(52, 0), (59, 0), (57, 30), (49, 62), (36, 90), (31, 94), (46, 52)], [(8, 104), (13, 104), (14, 167), (7, 167)], [(20, 104), (26, 104), (31, 140), (29, 167), (22, 167), (24, 138)]):
        p.poly(pts, VD)
    p.line([(6, 2), (5, 90)], L); p.line([(5, 108), (5, 160)], L); p.line([(27, 2), (24, 44)], L)
    shape(p, [(2, 92), (32, 94), (32, 104), (2, 102)], R); runs(p, RD, (4, 100, 27)); p.line([(28, 102), (34, 112), (32, 124)], O, 4); p.line([(28, 102), (34, 112), (32, 124)], R, 2); shape(p, [(29, 122), (35, 122), (37, 134), (28, 134)], R); p.line([(31, 125), (31, 133)], RD); p.line([(34, 125), (34, 133)], RD)
    for x in range(4, 38, 4):
        p.dot(x, 169, G)
    if side:
        p.im = p.im.transpose(0)
    return p


def sandbag():
    p = Pix(34, 96)
    p.line([(16, 0), (17, 60)], FAINT, 2); p.line([(16, 0), (17, 60)], L)
    shape(p, [(12, 60), (22, 60), (24, 66), (29, 76), (30, 88), (25, 94), (9, 94), (4, 88), (5, 76), (10, 66)], M); p.poly([(18, 67), (22, 66), (28, 77), (29, 87), (24, 93), (15, 93), (21, 82)], D); shape(p, [(11, 61), (23, 61), (22, 65), (12, 65)], R); p.art(8, 78, ['w..w', '.ww.', 'w..w'], {'w': W}); p.line([(24, 88), (26, 93), (25, 95)], L)
    return p


def moon():
    """Painted on a board, on two strings. It's been up there so long it has a cobweb."""
    p = Pix(62, 92)
    p.line([(18, 0), (19, 34)], GHOST); p.line([(44, 0), (43, 32)], GHOST)
    shape(p, [(30, 28), (40, 30), (49, 37), (54, 48), (53, 60), (46, 71), (36, 76), (24, 75), (14, 69), (22, 66), (29, 58), (31, 48), (29, 38), (23, 31)], W); p.poly([(40, 31), (48, 38), (53, 48), (52, 59), (45, 70), (36, 75), (27, 74), (38, 68), (44, 57), (45, 45)], L)
    p.line([(35, 44), (38, 45), (40, 43)], M); p.line([(33, 55), (30, 58), (34, 59)], M); p.line([(33, 65), (37, 64)], M); p.ell(44, 50, 4, 5, L); dots(p, M, (45, 52), (40, 36), (47, 62)); p.line([(23, 31), (28, 46), (22, 66)], GHOST); p.line([(25, 38), (29, 38)], GHOST); p.line([(27, 46), (31, 48)], GHOST)
    slab(p, 16, 33, 7, 3, D); slab(p, 40, 31, 7, 3, D)
    return p


def sidedoor(open_):
    p = Pix(64, 92)
    shape(p, [(4, 91), (4, 20), (9, 11), (17, 6), (45, 6), (54, 11), (59, 20), (59, 91)], M); p.line([(6, 88), (6, 21), (11, 13), (18, 8), (44, 8)], L)
    shape(p, [(11, 91), (11, 24), (15, 17), (21, 14), (41, 14), (48, 17), (52, 24), (52, 91)], K if open_ else D, line=X, foot=X)
    if open_:
        p.poly([(20, 91), (26, 74), (38, 74), (44, 91)], X); shape(p, [(11, 90), (11, 25), (15, 21), (18, 24), (18, 84)], D)
    else:
        shape(p, [(16, 52), (16, 27), (20, 20), (43, 20), (47, 27), (47, 52)], X, line=K); p.rect(31, 20, 2, 32, K)
        for y in (27, 34, 41):
            runs(p, D, (18, y, 12), (34, y, 11))
        slab(p, 16, 57, 32, 27, M, line=K); p.rect(19, 60, 26, 21, D); p.ell(43, 53, 5, 5, G); p.dot(45, 54, W); p.line([(24, 75), (31, 66), (39, 74)], M)
    skull(p, 28, 1, SMALL); slab(p, 1, 82, 12, 10, M); slab(p, 51, 82, 12, 10, M); runs(p, L, (2, 83, 10), (52, 83, 10))
    return p


def sign():
    """A brass board on two chains. What's on it, the game draws."""
    p = Pix(76, 60)
    p.line([(14, 0), (12, 14)], M); p.line([(60, 0), (63, 13)], M)
    shape(p, [(4, 14), (72, 12), (73, 57), (3, 58)], M); p.poly([(7, 17), (69, 15), (70, 53), (6, 54)], X); p.line([(5, 15), (71, 13)], L); dots(p, W, (8, 19), (67, 17), (8, 52), (68, 51))
    for y in (30, 36, 42):
        p.line([(10, y), (66, y - 1)], D)
    return p


def minipipes():
    p = Pix(36, 34)
    for i, h in enumerate((14, 22, 30)):
        x = i * 12 + 2
        p.rect(x, 33 - h, 8, h, L); p.rect(x + 1, 34 - h, 2, h - 2, W); p.rect(x + 6, 34 - h, 2, h - 1, M); p.rect(x + 2, 27, 4, 3, K); p.rect(x - 1, 32 - h, 10, 2, W)
    return p


def case():
    """For a violin, and whatever else fits. Shut, and open."""
    two = Pix(72, 34)
    for open_ in (0, 1):
        p = Pix(36, 34)
        if open_:
            shape(p, [(4, 20), (3, 10), (7, 5), (14, 5), (18, 8), (23, 6), (30, 6), (33, 11), (32, 20)], D); p.poly([(7, 18), (6, 11), (9, 8), (14, 8), (18, 11), (24, 9), (29, 9), (30, 13), (29, 18)], RD)
            shape(p, [(2, 20), (34, 20), (33, 31), (3, 31)], M); p.rect(4, 21, 28, 4, K); runs(p, L, (3, 26, 30))
        else:
            shape(p, [(2, 31), (2, 18), (6, 13), (13, 13), (18, 16), (24, 14), (31, 14), (34, 19), (34, 31)], M); p.line([(4, 18), (7, 15), (13, 15), (18, 18), (24, 16), (30, 16)], L); runs(p, D, (3, 23, 31)); p.rect(3, 26, 31, 5, D); slab(p, 9, 21, 5, 5, G); slab(p, 23, 21, 5, 5, G); p.line([(15, 13), (17, 9), (21, 10), (22, 13)], L)
        two.paste(p, open_ * 36)
    return two


def footlights():
    p = Pix(180, 14)
    shape(p, [(1, 9), (178, 9), (179, 13), (0, 13)], D); r = random.Random(3)
    for i, x in enumerate(range(8, 172, 15)):
        out = i in (3, 8)
        shape(p, [(x, 9), (x + 1, 4), (x + 5, 2), (x + 9, 4), (x + 10, 9)], M); p.rect(x + 3, 5, 5, 4, X if out else G); p.dot(x + 5, 6, M if out else W)
    return p


def barman():
    """Only the top half: he's never been seen from the other side."""
    s = Pix(52, 60 * 4)
    for f in range(4):
        p = Pix(52, 60); y = f % 2; angry = f > 1
        shape(p, [(12, 59), (11, 38 + y), (15, 30 + y), (22, 27 + y), (31, 27 + y), (38, 30 + y), (42, 38 + y), (41, 59)], D); p.poly([(31, 28 + y), (38, 31 + y), (41, 38 + y), (40, 58), (33, 58), (35, 44 + y)], X)
        shape(p, [(20, 28 + y), (32, 28 + y), (31, 44 + y), (33, 59), (19, 59), (21, 44 + y)], W); p.rect(27, 46 + y, 1, 12, L); p.poly([(20, 29 + y), (26, 33 + y), (20, 36 + y)], R); p.poly([(32, 29 + y), (26, 33 + y), (32, 36 + y)], R); p.rect(25, 32 + y, 3, 3, RD)
        q = Pix(52, 60)
        q.art(18, 13 + y, ['...wwwwwwww....', '..wwwwwwwwwl...', '.wwwwwwwwwwwl..', 'wwwwwwwwwwwwwl.', 'wwkkkwwwkkkwwl.', 'wwkkkkwkkkkwwl.', 'wwkkkkwkkkkwwl.', '.wwkkwwwkkwwl..', '..wwwwkkwwwwl..', '..wwwwwwwwwl...', '...kwkwkwkl....', '...wkwkwkwl....', '...wwwwwwwl....', '....wwwwwl.....'], BONE); q.outline(O); p.im.alpha_composite(q.im)
        # parting and moustache: what a barman needs
        p.poly([(18, 17 + y), (20, 14 + y), (25, 12 + y), (24, 15 + y)], VD); p.poly([(26, 15 + y), (26, 12 + y), (31, 14 + y), (32, 18 + y)], VD)
        p.art(18, 22 + y, ['..vvvv.vvvv..', '.vvvvvvvvvvv.', 'v..vvv.vvv..v'], {'v': VD})
        if angry:
            p.line([(20, 16 + y), (24, 18 + y)], O); p.line([(32, 16 + y), (28, 18 + y)], O)
        # a glass, and the cloth that has been round it since the last interval
        shape(p, [(13, 36 + y), (17, 34 + y), (19, 42 + y), (22, 46 + y), (18, 51 + y), (11, 47 + y)], D); shape(p, [(39, 34 + y), (42, 38 + y), (38, 50 + y), (31, 52 + y), (30, 47 + y), (35, 44 + y)], D)
        g = 1 - y
        p.art(21, 38 + g, ['w.....l', 'w.....l', 'w....ll', '.wlll..', '...w...', '...w...', '.wwwww.'], BONE); shape(p, [(18, 44 + y), (23, 42 + y), (24, 47 + y), (19, 49 + y)], W); shape(p, [(27, 41 + g), (32, 40 + g), (36, 44 + y), (32, 50 + y), (27, 47 + y)], R); p.line([(30, 43 + g), (31, 48 + y)], RD); shape(p, [(29, 45 + y), (33, 44 + y), (34, 48 + y), (30, 49 + y)], W)
        s.paste(p, 0, f * 60)
    return s


def note():
    p = Pix(9, 12)
    p.art(0, 0, ['....kkk..', '....kwwk.', '....kwkwk', '....kwkkk', '....kwk..', '....kwk..', '.kkkkwk..', 'kwwwwwk..', 'kwwwwwk..', 'kwwwwk...', '.kkkk....'], {'k': O, 'w': W})
    return p


def fold():
    """A corner of the carpet that's been turned over, and never back."""
    p = Pix(27, 27)
    p.poly([(26, 2), (26, 26), (2, 26)], '#3b4272'); p.rect(0, 26, 27, 1, '#2b3973')
    p.poly([(26, 2), (26, 8), (8, 26), (2, 26)], '#1b1430')
    # its back, a bit bent, with the trim showing through on two sides
    p.poly([(26, 1), (14, 2), (3, 4), (2, 15), (1, 26)], '#2c0c1c'); p.poly([(24, 2), (14, 3), (4, 5), (3, 15), (2, 24)], '#96665f')
    p.line([(23, 3), (14, 4), (5, 6), (4, 15), (3, 23)], '#bb8470'); p.poly([(20, 5), (15, 6), (7, 8), (6, 14), (5, 20)], '#84504f')
    p.line([(24, 3), (2, 25)], '#2c0c1c'); p.line([(11, 10), (13, 12)], '#96665f'); p.line([(8, 14), (9, 15)], '#96665f')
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
STANDS = dict(Cloakroom=cloakroom, Booth=booth, Palm=palm, Stand=stand, Settee=settee,
              Lectern=lectern, Crate=crate, Pages=pages, Candles=candles, Pipe=pipe,
              Vanity=vanity, Flowers=flowers, Screen=screen, Organ=organ, Shelves0=lambda: shelves(0), Shelves1=lambda: shelves(1), Ladder=ladder, Desk=desk,
              Bar=bar, Stool=stool, Rail=rail, Seats2=lambda: seats(2), Seats3=lambda: seats(3))
FLAT = dict(Chandelier=chandelier, Poster0=lambda: poster(0), Poster1=lambda: poster(1), Staves0=lambda: staves(116, 74, 3), Staves1=lambda: staves(92, 40, 8, 1), Staves2=lambda: staves(70, 70, 12), Singers=singers, Ribs=ribs, Fold=fold, Note=note, BarBack=barback, Sign=sign, MiniPipes=minipipes, Case=case, Footlights=footlights, Barman=barman, Lamp=lamp, Sandbag=sandbag, Moon=moon, DrapeLeft=lambda: drape(0), DrapeRight=lambda: drape(1))
for i in range(3):
    FLAT[f'Alcove{i}'] = lambda i=i: alcove(i)
    FLAT[f'Closet{i}'] = lambda i=i: closet(i)
    FLAT[f'Portrait{i}'] = lambda i=i: portrait(i)
    FLAT[f'BigPipe{i}'] = lambda i=i: bigpipe(i)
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
    d = Pix(184, 116); d.paste(lastdoor(False)); d.paste(lastdoor(True), 92); art['LastDoor'] = d
    d = Pix(128, 92); d.paste(sidedoor(False)); d.paste(sidedoor(True), 64); art['SideDoor'] = d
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
        out = Image.new('RGBA', (720, 560), (0, 0, 0, 255)); x = y = 4; tall = 0
        only = sys.argv[2].split(',') if len(sys.argv) > 2 else art
        for name, p in [(n, art[n]) for n in only]:
            im = p.im if name not in STANDS else p.im.crop((0, 0, p.w // 2, p.h))
            if x + im.width > 716:
                x, y, tall = 4, y + tall + 6, 0
            if name in STANDS or name == 'StageDoor':
                ImageDraw.Draw(out).rectangle([x, y + im.height - 14, x + im.width, y + im.height + 2], fill=c(FLOOR))
            out.alpha_composite(im, (x, y)); x += im.width + 8; tall = max(tall, im.height)
        out.resize((1440, 1120), 0).save(sys.argv[1])

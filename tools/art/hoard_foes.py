"""The people of The Hoard (DarkWorld/Foes/Hoard/*.png). The look is the one of house_foes.py's chair and slime."""
import math, os, sys
from darkart import *

WOOD = ('#d68a4e', '#9c5a32', '#643420')
GOLD = ('#ffe27a', '#f2a922', '#a8621c')
COPPER = ('#f09a62', '#c4623a', '#7c3426')
SILVER = ('#ffffff', '#b8c0dc', '#6c7098')
BLACK = ('#2a1c40', INK, INK)
LIN = ('#ffffff', '#ffffff', '#b8b0dc')
SUIT = ('#3cc08c', '#1c8468', '#12504c')
TAN = ('#f0cc8c', '#c89a5a', '#86603c')
RED = '#ff4a5e'


def blob(pts, k=6): return lambda q: q.poly(curve(pts + [pts[0]], k), '#ffffff')
def tube(pts, w, e=None): return lambda q: limb(q, pts, w, '#ffffff', e)
def poly(pts): return lambda q: q.poly(pts, '#ffffff')
def glove(p, x, y): layer(p, rows(x, y, ['.aaa.', 'aaaaa', 'aaaaa', '.aaa.']), LIN)


def turned(pts, at, deg):
    """Points turned round one of them, for a body that leans."""
    a = math.radians(deg); s, k = math.sin(a), math.cos(a)
    return [(at[0] + (x - at[0]) * k - (y - at[1]) * s, at[1] + (x - at[0]) * s + (y - at[1]) * k) for x, y in pts]


def topper(p, x, y):
    layer(p, rows(x + 2, y, ['aaaaaaa'] * 6), BLACK); p.rect(x + 2, y + 4, 7, 2, RED); layer(p, rows(x, y + 6, ['aaaaaaaaaaa', '.aaaaaaaaa.']), BLACK)


def brimful(riled, k=0):
    """
    A fat banker with a chest for a belly and its lid for a hood: nothing under it but the dark. Riled, the hood is a jaw.
    The key somebody left is still in his back.
    """
    p = Pix(70, 72)
    lean = 6 if riled else -7
    hip = (38, 50)
    at = lambda *pts: turned(list(pts), hip, lean)
    # the key, in his back
    a, b = at((53, 42), (62, 41))
    layer(p, tube([a, b], 3), GOLD)
    x, y = int(b[0]), int(b[1])
    layer(p, rows(x - 1, y - 4, ['..aaaa..', '.aa..aa.', 'aa....aa', 'aa....aa', '.aa..aa.', '..aaaa..']), GOLD)
    # legs, thin ones, on tiptoe
    layer(p, tube([(44, 50), (50, 57), (46, 66)], 4, 3), SUIT); layer(p, rows(39, 66, ['....aaa', '.aaaaaa', 'aaaaa.a']), BLACK)
    if riled:
        layer(p, tube([(32, 51), (21, 54), (23, 66)], 5, 3), SUIT); layer(p, rows(16, 66, ['....aaa', '.aaaaaa', 'aaaaa.a']), BLACK)
        layer(p, tube([*at((26, 48)), (14, 58), (7, 52 + k)], 4, 3), SUIT); glove(p, 3, 48 + k)
        # the jaw: dark, and teeth
        layer(p, poly(at((20, 39), (15, 18), (46, 10), (54, 38))), BLACK)
    else:
        layer(p, tube([(33, 51), (39, 58), (31, 66)], 5, 3), SUIT); layer(p, rows(24, 66, ['....aaa', '.aaaaaa', 'aaaaa.a']), BLACK)
        # the lid, up behind him and over his head
        layer(p, poly(at((55, 38), (59, 26), (57, 12), (48, 3), (36, 0), (24, 3), (19, 11), (25, 13), (34, 11), (43, 15), (47, 25), (46, 38))), WOOD)
        for q in (((23, 4), (25, 12)), ((40, 1), (37, 11)), ((57, 12), (46, 20))):
            layer(p, tube(at(*q), 3), GOLD, False)
        # him
        layer(p, blob(at((22, 20), (27, 15), (36, 15), (43, 20), (44, 30), (40, 38), (26, 38), (22, 31), (20, 26))), BLACK)
        x, y = [int(v) for v in at((23, 22))[0]]
        p.art(x, y, ['eeee..eeee', '.ee....ee.', '..........', '..........', '.e......e.', '..eeeeee..'], {'e': GOLD[0]})
        layer(p, rows(x + 5, y - 2, ['.aaaa.', 'a....a', 'a....a', '.aaaa.']), GOLD, False)
        layer(p, tube([(x + 11, y + 1), (x + 13, y + 6), (x + 12, y + 12)], 1), GOLD, False)
    # the box: he's big, and it bulges
    layer(p, poly(at((19, 38), (55, 38), (56, 46), (50, 56), (25, 56), (18, 46))), WOOD)
    for x, d in ((25, 2), (46, -2)):
        layer(p, poly(at((x, 38), (x + 3, 38), (x + 3 + d, 56), (x + d, 56))), GOLD, False)
    layer(p, poly(at((17, 36), (57, 36), (57, 40), (17, 40))), GOLD)
    if riled:
        layer(p, poly(at((54, 37), (49, 25), (33, 13), (14, 11), (17, 3), (35, 1), (53, 9), (62, 24), (60, 37))), WOOD)
        for q in (((17, 12), (19, 3)), ((39, 16), (44, 4)), ((52, 27), (61, 20))):
            layer(p, tube(at(*q), 3), GOLD, False)
        for i in range(5):
            (x, y), = at((21 + i * 7, 33)); p.art(int(x), int(y), ['.w..', '.ww.', 'wwww', 'wwww'], {'w': '#ffffff'})
        for i, dy in enumerate((0, 1, 4, 9)):
            (x, y), = at((17 + i * 7, 13 + dy)); p.art(int(x), int(y), ['wwww', 'wwww', '.ww.', '..w.'], {'w': '#ffffff'})
        x, y = [int(v) for v in at((23, 23))[0]]
        p.art(x, y, ['rr.......rr', 'rrr.....rrr', '.rrr...rrr.', '..rr...rr..'], {'r': RED})
        layer(p, tube([*at((22, 48)), (13, 44), (6, 33 - k)], 5, 3), SUIT); glove(p, 3, 29 - k)
    else:
        # a collar over the rim; one hand on his cane, one holding himself shut
        x, y = [int(v) for v in at((23, 34))[0]]
        layer(p, rows(x, y, ['.aa.aa.aa.aa.aa.', 'aaaaaaaaaaaaaaaa', '.aa.aa.aa.aa.aa.']), LIN)
        layer(p, tube([*at((52, 44)), (48, 58), (36, 51)], 5, 3), SUIT); glove(p, 31, 47)
        layer(p, tube([*at((21, 45)), (13, 48), (9, 41 + k)], 4, 3), SUIT)
        layer(p, rows(6, 42 + k, ['aa'] * (27 - k)), GOLD); glove(p, 5, 39 + k)
    # his hat, with room above for it; it comes off when he gapes
    q = Pix(p.w + 2, p.h + 8)
    if riled:
        topper(q, 54, 2 - k)
    q.paste(p, 0, 8)
    if not riled:
        topper(q, 21, 0)
    return q


def coin(p, x, y, mat=COPPER, w=11):
    x, y = int(round(x)), int(round(y))
    layer(p, rows(x - w // 2, y, ['a' * w, 'a' * w]), mat)


def trilby(p, x, y):
    layer(p, poly([(x + 5, y + 2), (x + 7, y - 5), (x + 15, y - 3), (x + 16, y + 4)]), BLACK)
    layer(p, tube([(x + 1, y + 2), (x + 10, y + 3), (x + 21, y + 6)], 2), BLACK)


def silver(riled, k=0):
    """Ninety-nine coppers, a coat, and one of them painted. They've nearly got the hang of standing."""
    p = Pix(54, 76)
    s = -k
    # legs: two stacks, one shorter, on tiptoe
    for i in range(5):
        coin(p, 30 + (1, 0, 1, 2, 2)[i], 71 - i * 3, w=9)
    for i in range(4):
        coin(p, 17 + (0, 1, 1, 2)[i], (68 if riled else 71) - i * 3, w=9)
    # far arm
    if riled:
        layer(p, tube([(31, 41), (40, 38), (44, 29)], 5, 4), TAN); coin(p, 44, 25 + k, w=5); coin(p, 45, 22 + k, w=5)
    # the coat, blown about, the body bending under it
    layer(p, blob([(18, 38), (29, 36), (36, 43), (37, 52), (42, 61), (34, 60), (30, 64), (23, 60), (14, 63), (15, 53), (14, 45)]), TAN)
    if riled:
        layer(p, blob([(20, 40), (27, 39), (28, 48), (30, 59), (24, 58), (18, 60), (18, 49)]), BLACK)
        for i in range(5):
            coin(p, 23 + (0, 1, 1, 0, 0)[i], 42 + i * 4, w=7)
        for x, y in ((22, 43), (22, 47), (22, 55)): p.art(x, y, ['r.r'], {'r': RED})
    else:
        layer(p, tube([(24, 40), (25, 50), (23, 60)], 1), (TAN[2],) * 3, False)
        layer(p, rows(15, 50, ['a' * 21, 'a' * 21]), (TAN[2],) * 3, False); p.rect(23, 49, 4, 4, GOLD[1])
        for y in (44, 56): p.rect(27, y, 2, 2, GOLD[0])
    # neck: more of them, sliding out to the left
    for i, dx in enumerate((23, 21, 18, 16, 15)):
        coin(p, dx + s, 35 - i * 3, w=9)
    layer(p, poly([(16, 40), (14, 33), (22, 39), (31, 32), (32, 40), (24, 43)]), TAN)
    # the head: the painted one, with its rim, and the paint coming off
    x, y = 5 + s, 6
    layer(p, rows(x, y, ['.....aaaaaa.....', '...aaaaaaaaaa...', '..aaaaaaaaaaaa..', '.aaaaaaaaaaaaaa.', '.aaaaaaaaaaaaaa.'] + ['a' * 16] * 6 + ['.aaaaaaaaaaaaaa.', '.aaaaaaaaaaaaaa.', '..aaaaaaaaaaaa..', '...aaaaaaaaaa...', '.....aaaaaa.....']), SILVER)
    p.art(x + 2, y + 2, ['....dddd....', '..dd........', '.d..........', '.d..........', 'd...........', 'd...........', 'd...........', 'd...........', '.d........cc', '.d.......ccc', '..dd...cccc.', '....dddcc...'], {'d': SILVER[2], 'c': COPPER[1]})
    if riled: p.art(x + 4, y + 6, ['k.....k', 'kk...kk', '.k...k.', '.......', '.kkkkk.', '.wkwkw.', '.kkkkk.'], {'k': INK, 'w': '#ffffff'})
    else: p.art(x + 4, y + 6, ['kk...kk', '.k...k.', '.......', '.......', '.kkkk..', '.....k.'], {'k': INK})
    if not riled:
        trilby(p, x, y)
    # near arm
    if riled:
        layer(p, tube([(18, 42), (9, 45), (4, 38)], 5, 4), TAN); coin(p, 4, 34 - k, w=5); coin(p, 4, 31 - k, w=5)
    else:
        layer(p, tube([(18, 43), (9, 49), (6, 42)], 5, 4), TAN); coin(p, 6, 38, w=5)
        layer(p, tube([(33, 42), (43, 34), (31, 18)], 5, 4), TAN); coin(p, 28, 14, w=5)
    q = Pix(p.w, p.h + 6)
    if riled:
        trilby(q, x + 1, y + 3 - k)
    q.paste(p, 0, 6)
    return q


PIG = ('#ffc4d0', '#f08aa4', '#b04a72')
NAVY = ('#6f8ae0', '#40539c', '#283264')
GLASS = ('#ffffff', '#a8d8f0', '#5c8cc0')
CHERRY = ('#ff9aa8', '#f0384c', '#a01838')
CORK = ('#f0cc8c', '#c89a5a', '#86603c')


def snout(riled, k=0):
    """A piggy bank on guard duty, all chest: one coin showing in the slot in her back. Riled, she puts her head down."""
    p = Pix(62, 60)
    if riled:
        # far legs, galloping
        layer(p, tube([(42, 38), (51, 42), (56, 50 - k)], 6, 4), NAVY); layer(p, rows(53, 49 - k, ['.aaaa', 'aaaaa', 'aa.aa']), BLACK)
        layer(p, tube([(24, 40), (17, 47), (8, 47 + k)], 6, 4), NAVY); layer(p, rows(3, 45 + k, ['aaaa.', 'aaaaa', 'aa.aa']), BLACK)
        # her coin, on its way out
        layer(p, rows(37, 3 + k, ['..aaa..', '.aaaaa.', 'aaaaaaa', 'aaaaaaa', 'aaaaaaa', '.aaaaa.', '..aaa..']), GOLD); p.rect(40, 5 + k, 1, 3, GOLD[2])
        # tail, then the barrel of her, uphill
        layer(p, tube([(53, 24), (58, 21), (56, 17), (60, 14)], 2), PIG)
        layer(p, blob([(18, 34), (20, 23), (30, 15), (43, 14), (53, 22), (54, 34), (47, 43), (33, 45), (22, 42)]), NAVY)
        p.line([(35, 15), (43, 15)], INK, 2)
        for x, y in ((29, 36), (34, 39), (40, 40)): p.rect(x, y, 2, 2, GOLD[0])
        # near legs
        layer(p, tube([(46, 40), (45, 48), (52, 55)], 6, 4), NAVY); layer(p, rows(50, 53, ['.aaaa', 'aaaaa', 'aa.aa']), BLACK)
        layer(p, tube([(28, 42), (22, 51), (14, 54)], 6, 4), NAVY); layer(p, rows(9, 52, ['.aaaa', 'aaaaa', 'aa.aa']), BLACK)
        hx, hy = 3, 22
    else:
        # legs: one planted, one kicked up in a march
        layer(p, tube([(38, 44), (41, 51), (39, 56)], 6, 4), NAVY); layer(p, rows(34, 55, ['..aaaa', '.aaaaa', 'aaa.aa']), BLACK)
        layer(p, tube([(30, 44), (20, 45 - k), (11, 41 - k)], 6, 4), NAVY); layer(p, rows(6, 37 - k, ['aaa.', 'aaaa', '.aaa', 'aaaa', 'aaa.']), BLACK)
        layer(p, tube([(52, 38), (57, 36), (55, 32), (59, 30)], 2), PIG)
        # a chest like a barrel, held so high she's bent backwards; the coin she's guarding shows
        layer(p, rows(44, 15, ['..aaa..', '.aaaaa.', 'aaaaaaa', 'aaaaaaa', 'aaaaaaa', '.aaaaa.', '..aaa..']), GOLD); p.rect(47, 17, 1, 3, GOLD[2])
        layer(p, blob([(22, 34), (23, 24), (32, 19), (44, 19), (53, 27), (53, 38), (46, 47), (34, 48), (25, 43)]), NAVY)
        p.line([(43, 20), (50, 23)], INK, 2)
        for x, y in ((26, 28), (25, 33), (27, 38)): p.rect(x, y, 2, 2, GOLD[0])
        layer(p, rows(40, 27, ['a.a.a', 'aaaaa', '.aaa.']), GOLD, False)
        hx, hy = 8, 4
    # head: ear, cheeks, a great big snout, a cap pulled down
    x, y = hx, hy
    layer(p, blob([(x + 6, y + 10), (x + 11, y + 5), (x + 20, y + 5), (x + 25, y + 11), (x + 24, y + 19), (x + 17, y + 23), (x + 9, y + 21), (x + 6, y + 16)]), PIG)
    layer(p, rows(x + 20, y + 7, ['.aaaa', 'aaaaa', 'aaaaa', '.aaaa', '..aaa', '...aa']), PIG)
    layer(p, rows(x + 1, y + 11, ['.aaaaaaa', 'aaaaaaaa', 'aaaaaaaa', 'aaaaaaaa', 'aaaaaaaa', '.aaaaaaa']), PIG)
    p.rect(x + 2, y + 13, 1, 2, PIG[2]); p.rect(x + 5, y + 13, 1, 2, PIG[2])
    if riled:
        p.art(x + 10, y + 9, ['kk...', 'rrkk.', 'rrr..'], {'k': INK, 'r': RED})
        p.art(x + 5, y + 18, ['kkkkkkk', 'wkwkwkw', 'kkkkkkk'], {'k': INK, 'w': '#ffffff'})
    else:
        p.art(x + 10, y + 10, ['kkkkk', '.wk..'], {'k': INK, 'w': '#ffffff'})
        p.art(x + 6, y + 19, ['kkkkkk'], {'k': INK})
    # a crack somebody glued
    p.art(x + 17, y + 12, ['k..', '.k.', 'k..', '.kk'], {'k': PIG[2]})
    layer(p, rows(x + 7, y, ['...aaaaaaaaa..', '.aaaaaaaaaaaaa', 'aaaaaaaaaaaaaa', '.aaaaaaaaaaaa.']), NAVY); p.rect(x + 12, y + 1, 3, 2, GOLD[0])
    layer(p, rows(x + 3, y + 4, ['aaaaaaaaaaaaaa', '.aaaaaaaaaaa..']), BLACK)
    if not riled:
        # a salute, so hard her elbow points at the ceiling
        layer(p, tube([(34, 26), (40, 14), (31, 9)], 5, 4), NAVY); layer(p, rows(26, 7, ['aaaa', 'aaaa', 'aaaa']), BLACK)
    return p


def sip(riled, k=0):
    """The potion that's always about to be used: on its marks, in its bottle. Riled, the cork's gone and there's no stopping it."""
    p = Pix(62, 64)
    if riled:
        # the fizz
        layer(p, blob([(28, 18), (20, 12 - k), (22, 4), (29, 7 + k), (34, 2), (40, 7 - k), (47, 5), (46, 13), (39, 19)]), CHERRY)
        for x, y in ((14, 6 + k), (52, 10 - k), (17, 16 - k)): layer(p, rows(x, y, ['.a.', 'aaa', '.a.']), CHERRY)
        layer(p, rows(51, 1 + k, ['aaaa', 'aaaa', 'aaa.']), CORK)
        # leaping: arms and legs flung out
        layer(p, tube([(40, 47), (50, 47), (56, 56 - k)], 5, 4), CHERRY); layer(p, rows(53, 55 - k, ['.aaaa.', 'aaaaaa', '.aaaaa']), LIN)
        layer(p, tube([(41, 33), (50, 31), (55, 23)], 4, 3), CHERRY); layer(p, rows(53, 19, ['aa.a', 'aaaa', '.aaa']), CHERRY)
        neck = [(27, 27), (28, 17), (39, 17), (40, 27)]
        body = [(20, 39), (23, 31), (30, 27), (38, 27), (45, 32), (47, 41), (43, 49), (33, 52), (24, 49)]
        full = 31
    else:
        # back leg stretched out behind, front knee under the chin
        layer(p, tube([(43, 43), (50, 49), (56, 57)], 5, 4), CHERRY); layer(p, rows(55, 53, ['..aa', '.aaa', 'aaaa', 'aaaa', '.aaa', '..aa', '...a']), LIN)
        layer(p, tube([(26, 42), (16, 47), (14, 58)], 4, 3), CHERRY)
        neck = [(17, 30), (10, 22), (18, 15), (26, 24)]
        body = [(19, 40), (18, 32), (25, 25), (36, 23), (46, 27), (51, 36), (48, 45), (38, 49), (27, 48)]
        full = 33
    # the bottle: glass, and what's in it lies level however it leans
    layer(p, blob(body), GLASS)
    q = Pix(p.w, p.h); blob([(x + (1.8 if x < 33 else -1.8), y + (1.8 if y < 38 else -1.8)) for x, y in body])(q)
    for y in range(p.h):
        for x in range(p.w):
            if q.im.getpixel((x, y))[3] and y >= full + (k and x % 6 < 3):
                p.dot(x, y, CHERRY[0] if y == full + (k and x % 6 < 3) else CHERRY[1])
    layer(p, poly(neck), GLASS)
    if riled:
        layer(p, rows(26, 15, ['a' * 16, 'a' * 16, 'a' * 16]), GLASS)
        p.art(24, 35, ['kk......kk', 'wwkk..kkww', 'wkww..wwkw', '.ww....ww.', '..........', '.kkkkkkkk.', '.kwwwwwwk.', '..kCCCCk..', '...kkkk...'], {'k': INK, 'w': '#ffffff', 'C': CHERRY[2]})
        layer(p, tube([(25, 34), (14, 35), (7, 27 + k)], 4, 3), CHERRY); layer(p, rows(4, 23 + k, ['a.aa', 'aaaa', 'aaa.']), CHERRY)
        layer(p, tube([(28, 49), (19, 53), (10, 50 + k)], 5, 4), CHERRY); layer(p, rows(4, 47 + k, ['.aa..', 'aaaa.', 'aaaaa', '.aaaa', '..aa.']), LIN)
    else:
        layer(p, poly([(9, 24), (6, 20), (15, 11), (20, 16)]), GLASS)
        layer(p, poly([(6, 18), (3, 14), (9, 8), (13, 12)]), CORK)
        p.art(23, 33, ['ww...ww', 'wk...wk', 'wk...wk', '.......', '..kkk..'], {'k': INK, 'w': '#ffffff'})
        # near leg, bent under it, and near hand on the line
        layer(p, tube([(36, 46), (24, 48), (31, 57)], 5, 4), CHERRY); layer(p, rows(24, 57, ['..aaaaa', 'aaaaaaa', 'aaaaaaa']), LIN)
        layer(p, tube([(23, 41), (13, 46 + k), (8, 58)], 4, 3), CHERRY); layer(p, rows(5, 57, ['.aaa', 'aaaa', 'a.aa']), CHERRY)
    for x, y in ((39, 28), (41, 30)) if not riled else ((38, 30), (40, 32)):
        p.rect(x, y, 2, 2, '#ffffff')
    # the string and tag it's had on since the shelf
    if riled: layer(p, rows(41, 20, ['aa...', '.aaaa', '..aaa', '..aaa']), CORK)
    else: layer(p, rows(17, 24, ['a...', '.aaa', '.aaa', '.aaa']), CORK)
    return p


def turnkey(riled, k=0):
    """A golden key in a doorman's coat. The key's his spine, his head's the ring, and its teeth are what he's biting back."""
    p = Pix(60, 66)
    if riled:
        # stiff as a key, thrown back, both hands up against the lock
        layer(p, tube([(34, 47), (44, 52), (41, 61)], 4, 3), NAVY); layer(p, rows(36, 60, ['..aaaa', 'aaaaaa', 'aaaaaa']), GOLD)
        layer(p, tube([(30, 47), (24, 54), (21, 61)], 4, 3), NAVY); layer(p, rows(16, 60, ['..aaaa', 'aaaaaa', 'aaaaaa']), GOLD)
        layer(p, tube([(35, 28), (23, 24), (11, 22 + k)], 4, 3), NAVY); glove(p, 6, 19 + k)
        layer(p, poly([(33, 23), (41, 24), (43, 35), (52, 43), (50, 50), (45, 47), (42, 53), (37, 48), (32, 52), (26, 48), (30, 36)]), NAVY)
        layer(p, tube([(43, 12), (38, 26), (33, 40)], 4), GOLD)
        for i in (0, 1): layer(p, rows(38 - i * 2, 31 + i * 6, ['aaaa', 'aaaa', 'a.a.']), GOLD)
        layer(p, tube([(34, 31), (22, 36), (10, 36 - k)], 5, 3), NAVY); glove(p, 5, 33 - k)
        x, y = 32, 1
    else:
        # knees together, toes in, bent over double and wringing his hands
        layer(p, tube([(39, 47), (31, 53), (38, 61)], 4, 3), NAVY); layer(p, rows(33, 60, ['..aaaa', 'aaaaaa', 'aaaaaa']), GOLD)
        layer(p, tube([(33, 47), (29, 53), (23, 61)], 4, 3), NAVY); layer(p, rows(20, 60, ['aaaa..', 'aaaaaa', 'aaaaaa']), GOLD)
        layer(p, poly([(28, 22), (37, 20), (46, 27), (49, 38), (54, 51), (48, 48), (45, 54), (40, 48), (34, 52), (28, 47), (33, 36), (27, 28)]), NAVY)
        layer(p, tube([(18, 17), (28, 18), (38, 24), (42, 35), (41, 45)], 4), GOLD)
        for a, b in ((44, 27), (46, 34)): layer(p, rows(a, b, ['aaaa', 'aaaa', '.a.a']), GOLD)
        layer(p, tube([(35, 28), (31, 38), (20, 36)], 5, 3), NAVY); layer(p, tube([(29, 25), (24, 31), (17, 33)], 4, 3), NAVY)
        glove(p, 14 - k, 31); glove(p, 15 + k, 34)
        x, y = 4, 6
    # the ring, with a face in the hole of it
    layer(p, rows(x, y, ['......aaaa......', '....aaaaaaaa....', '.aaaaaaaaaaaaaa.', 'aaaaaaaaaaaaaaaa', 'aaaaaaaaaaaaaaaa', '.aaaaaaaaaaaaaa.', '..aaaaaaaaaaaa..', '..aaaaaaaaaaaa..', '.aaaaaaaaaaaaaa.', 'aaaaaaaaaaaaaaaa', 'aaaaaaaaaaaaaaaa', '.aaaaaaaaaaaaaa.', '....aaaaaaaa....', '......aaaa......']), GOLD)
    p.art(x + 3, y + 3, ['..kkkkkk..', '.kkkkkkkk.', '.kkkkkkkk.', '.kkkkkkkk.', '.kkkkkkkk.', '.kkkkkkkk.', '.kkkkkkkk.', '..kkkkkk..'], {'k': INK})
    if riled: p.art(x + 5, y + 4, ['r...r', '.r.r.', '.....', 'wwwww', 'w.w.w'], {'r': RED, 'w': '#ffffff'})
    else:
        p.art(x + 4, y + 5, ['ww..ww', 'w...w.', '......', '.wwww.'], {'w': '#ffffff'})
    if not riled: p.art(x + 17, y - 2 + k, ['.s', 'ss', 'ss'], {'s': GLASS[1]})
    else:
        for a, b in ((-5, 2 - k), (-3, 9 + k), (19, 3 + k)): p.art(x + a, y + b, ['.s', 'ss', 'ss'], {'s': GLASS[1]})
    return p


HERE = os.path.dirname(os.path.abspath(__file__))
CAST = {'Brimful': brimful, 'Silver': silver, 'Snout': snout, 'Sip': sip, 'Turnkey': turnkey}


def frames(f):
    """The four of its sheet, without the empty edge they share. Battles draw up to 78 high at full size."""
    four = [f(False), f(False, 1), f(True), f(True, 1)]
    boxes = [q.im.getbbox() for q in four]
    box = (min(b[0] for b in boxes), min(b[1] for b in boxes), max(b[2] for b in boxes), max(b[3] for b in boxes))
    out = []
    for q in four:
        n = Pix(box[2] - box[0], box[3] - box[1]); n.im = q.im.crop(box); out.append(n)
    assert out[0].h <= 78 and out[0].w <= 76, (f.__name__, out[0].w, out[0].h)
    return out


def look(path, zoom=5):
    """Calm and riled side by side."""
    w = sum(f(False).w * zoom * 2 + 60 for f in CAST.values()); h = max(f(False).h for f in CAST.values()) * zoom + 40
    out = Image.new('RGBA', (w, h), (60, 50, 90, 255)); x = 20
    for name, f in CAST.items():
        for r in (False, True):
            q = f(r); print(name, r, len(colours(q.im)))
            out.alpha_composite(q.im.resize((q.w * zoom, q.h * zoom), 0), (x, h - 20 - q.h * zoom)); x += q.w * zoom + 20
    out.save(path)


if __name__ == '__main__':
    out = os.path.join(HERE, '../../DarkWorld/Foes/Hoard'); os.makedirs(out, exist_ok=True)
    for name, f in CAST.items():
        if name == 'Silver':
            continue  # drawn again in hoard_silver.py
        sheet(frames(f), os.path.join(out, name + '.png'), 18, times=3)
    if len(sys.argv) > 1:
        look(sys.argv[1])

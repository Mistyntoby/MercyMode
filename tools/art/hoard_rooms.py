"""
The big things in The Hoard's rooms (DarkWorld/Tiles/Hoard/*.png): the walls of the bank and what stands against them.
One pixel is one map pixel, saved at 2x. A room keeps to banknote green; the one other colour is a tired peach, and little of it.
Pieces that stand in a room are two pictures side by side, the second only its lines (ChapterMap.Stand).

  python3 tools/art/hoard_rooms.py [preview.png]
"""
import math, os, random, sys
from darkart import *

K = INK
P, L, F, M, D, B = '#dcecc0', '#9ccb98', '#5f9a78', '#437562', '#2c5450', '#1a3338'      # pale to nearly black, all one family
A, AD = '#e0b088', '#9a6a5c'                                                             # peach
OUT = os.path.join(os.path.dirname(__file__), '../../DarkWorld/Tiles/Hoard')
PAL = dict(k=K, p=P, l=L, f=F, m=M, d=D, b=B, a=A, A=AD)


def nib(p, x, y, w, h, n=1):
    """Takes the corners off."""
    for i in range(n):
        for j in range(n - i):
            for a, b in ((x + i, y + j), (x + w - 1 - i, y + j), (x + i, y + h - 1 - j), (x + w - 1 - i, y + h - 1 - j)):
                p.im.putpixel((a, b), CLEAR)


def slab(p, x, y, w, h, top, front, lip=3, line=K, foot=None):
    """A thing with a top you can see and a front in its own shade."""
    p.rect(x, y, w, h, line)
    p.rect(x + 1, y + 1, w - 2, lip, top)
    p.rect(x + 1, y + 1 + lip, w - 2, h - 2 - lip, front)
    if foot:
        p.rect(x + 1, y + h - 3, w - 2, 2, foot)


def boxes(p, x, y, w, h, seed, ajar=(), sizes=(13, 16, 13, 19, 15)):
    """Safe deposit boxes. No two rows line up, and a few didn't shut."""
    r = random.Random(seed)
    p.rect(x, y, w, h, B)
    p.rect(x, y, w, 2, L); p.rect(x, y + 2, w, 1, K); p.rect(x, y + h - 2, w, 2, D)
    n, yy = 0, y + 4
    while yy + 9 < y + h:
        tall = r.choice((9, 11, 11, 13))
        if y + h - 3 - (yy + tall) < 9:
            tall = y + h - 3 - yy
        xx = x + 2
        while xx < x + w - 3:
            wide = r.choice(sizes)
            if x + w - 2 - (xx + wide) < 10:
                wide = x + w - 2 - xx
            face = M if r.random() < .8 else D
            if n in ajar:
                p.rect(xx, yy, wide - 1, tall - 1, K)
                inside(p, xx, yy, wide - 1, tall - 1, ajar.index(n))
                p.poly([(xx, yy), (xx + 4, yy + 2), (xx + 4, yy + tall), (xx, yy + tall - 2)], F); p.rect(xx + 4, yy + 3, 1, tall - 4, B)
            else:
                p.rect(xx, yy, wide - 1, tall - 1, face)
                p.rect(xx, yy, wide - 2, 1, F if face == M else M)
                p.rect(xx + wide - 2, yy + 1, 1, tall - 2, D if face == M else B)
                # its card, and a keyhole: not always in the same place
                if r.random() < .8:
                    p.rect(xx + 2, yy + 3, 4 + r.randint(0, 2), 2, L if r.random() < .75 else F)
                p.dot(xx + wide - 5, yy + tall // 2, K); p.dot(xx + wide - 5, yy + tall // 2 + 1, K)
            xx += wide; n += 1
        yy += tall


def inside(p, x, y, w, h, which):
    """What somebody was saving."""
    if which % 3 == 0:      # somebody's eyes
        p.rect(x + 7, y + 3, 2, 3, P); p.rect(x + 10, y + 3, 1, 3, P); p.dot(x + 8, y + 4, K)
    elif which % 3 == 1:    # a sock, hanging out
        p.art(x + 6, y + 3, ['kaak', 'kaak', 'kAAk', 'kaak', 'kaaak', 'kaaaak', '.kAAk.'], PAL)
    else:                   # too much paper
        p.poly([(x + 5, y + h - 1), (x + 6, y + 2), (x + w + 2, y + 4), (x + w + 1, y + h)], P); p.line([(x + 8, y + 5), (x + w, y + 6)], M); p.line([(x + 7, y + 7), (x + w - 2, y + 8)], M)


def papered(w, h, seed, rail=24):
    """A wall: paper with odd little coins on it, panels below, a cornice that's lost some teeth."""
    r = random.Random(seed)
    p = Pix(w, h)
    p.rect(0, 0, w, h, D)
    # stripes, a touch lighter, no two gaps alike
    x = r.randint(3, 9)
    while x < w:
        p.rect(x, 9, r.choice((5, 7, 7, 8)), h - rail - 9, '#305b54')
        x += r.randint(15, 21)
    for _ in range(w * (h - rail) // 330):
        x, y = r.randint(3, w - 9), r.randint(13, h - rail - 9)
        p.art(x, y, r.choice((['.mm.', 'mddm', 'mdmm', '.mm.'], ['.mm.', 'mmdm', 'mddm', '.m..'], ['.m.', 'mdm', '.m.'])), PAL)
    # cornice
    p.rect(0, 0, w, 3, L); p.rect(0, 3, w, 2, F); p.rect(0, 5, w, 1, K); p.rect(0, 9, w, 1, B)
    x = 1
    while x < w - 4:
        t = r.choice((4, 5, 5, 6))
        if r.random() > .07:
            p.rect(x, 6, t, 3 if r.random() < .85 else 2, M); p.rect(x, 6, t, 1, F)
        x += t + 2
    # rail and panels
    y = h - rail
    p.rect(0, y, w, 2, F); p.rect(0, y + 2, w, 1, K); p.rect(0, y + 3, w, rail - 3, M)
    x = 4
    while x < w - 12:
        t = min(r.choice((23, 27, 31, 36)), w - 4 - x)
        p.rect(x, y + 6, t, rail - 13, D); p.rect(x + 1, y + 7, t - 1, rail - 14, '#3a695c'); p.rect(x, y + rail - 8, t, 1, F)
        if r.random() < .4:
            p.line([(x + 4, y + 9), (x + 7, y + 9), (x + 8, y + 10)], D)
        x += t + 5
    p.rect(0, h - 5, w, 5, D); p.rect(0, h - 5, w, 1, F); p.rect(0, h - 1, w, 1, K)
    return p


def vault_door(p, cx, cy, r=43):
    """The one thing in the bank anybody looks at. It's got a wheel, nine bolts and a very small dent."""
    def disc(q, col, sx=0, sy=0, squash=0):
        pts = [(cx + sx + (q + (1 if i % 7 == 3 else 0)) * math.cos(i * math.tau / 64), cy + sy + (q - squash) * math.sin(i * math.tau / 64)) for i in range(64)]
        p.poly(pts, col)
    disc(r + 5, K); disc(r + 4, F); disc(r + 4, M, 1, 2); disc(r, K)
    disc(r - 1, L); disc(r - 1, F, 1, 2); disc(r - 1, F, 0, 1)
    # shade: one odd shape, low on the right
    s = Pix(p.w, p.h); s.poly([(cx + 34, cy - 24), (cx + 60, cy - 10), (cx + 50, cy + 60), (cx - 26, cy + 50), (cx + 2, cy + 33), (cx + 24, cy + 14)], M)
    for y in range(max(0, cy - r), min(p.h, cy + r)):
        for x in range(cx - r, cx + r):
            if s.im.getpixel((x, y))[3] and (x - cx) ** 2 + (y - cy) ** 2 < (r - 2) ** 2:
                p.dot(x, y, M)
    disc(r - 9, D); disc(r - 10, F); disc(r - 10, M, 1, 1)
    for i in range(9):
        a = i * math.tau / 9 + .2
        x, y = round(cx + (r - 5) * math.cos(a)), round(cy + (r - 5) * math.sin(a))
        p.art(x - 2, y - 2, ['.kk.', 'kplk', 'klmk', '.kk.'], PAL)
    disc(r - 21, D); disc(r - 22, B); disc(r - 23, M, 0, 0)
    # wheel: five spokes with knobs on the end
    for i in range(5):
        a = i * math.tau / 5 - 1.2
        x, y = cx + 25 * math.cos(a), cy + 25 * math.sin(a)
        p.line([(cx, cy), (x, y)], K, 5); p.line([(cx, cy), (x, y)], L, 3); p.line([(cx + 1, cy + 1), (x + 1, y + 1)], F, 1)
        p.ell(round(x) - 4, round(y) - 4, 8, 8, K); p.ell(round(x) - 3, round(y) - 3, 6, 6, L); p.rect(round(x) - 2, round(y) - 2, 2, 1, P); p.rect(round(x), round(y) + 1, 2, 1, M)
    p.ell(cx - 9, cy - 9, 18, 18, K); p.ell(cx - 8, cy - 8, 16, 16, F); p.ell(cx - 7, cy - 7, 12, 12, L); p.art(cx - 3, cy - 4, ['.kkkk.', 'kkkkkk', 'kkkkkk', '.kkkk.', '..kk..', '..kk..', '.kkkk.'], PAL)
    # the dent
    p.line([(cx - 30, cy + 12), (cx - 27, cy + 16), (cx - 23, cy + 17)], D); p.dot(cx - 28, cy + 13, L)
    # hinges
    for y in (cy - 18, cy + 10):
        slab(p, cx - r - 13, y, 17, 11, L, F, 3); p.rect(cx - r - 9, y + 5, 2, 2, K); p.rect(cx - r - 2, y + 5, 2, 2, K)


def arch_window(p, x, y, w, h, seed):
    """Night, tall. The curtains gave up at different times."""
    r = random.Random(seed)
    p.poly([(x, y + h), (x, y + 13), (x + 3, y + 6), (x + w // 2 - 2, y), (x + w // 2 + 3, y), (x + w - 4, y + 6), (x + w - 1, y + 13), (x + w - 1, y + h)], K)
    p.poly([(x + 1, y + h - 1), (x + 1, y + 13), (x + 4, y + 7), (x + w // 2 - 2, y + 1), (x + w // 2 + 3, y + 1), (x + w - 5, y + 7), (x + w - 2, y + 13), (x + w - 2, y + h - 1)], F)
    p.poly([(x + 4, y + h - 3), (x + 4, y + 14), (x + 7, y + 9), (x + w // 2 - 1, y + 4), (x + w // 2 + 2, y + 4), (x + w - 8, y + 9), (x + w - 5, y + 14), (x + w - 5, y + h - 3)], K)
    for _ in range(5):
        a, b = r.randint(x + 7, x + w - 9), r.randint(y + 14, y + h - 20)
        p.art(a, b, r.choice((['.l.', 'lpl', '.l.'], ['m'], ['l'], ['.m', 'm.'])), PAL)
    # roofs outside, only their edges
    p.line([(x + 5, y + h - 9), (x + 11, y + h - 15), (x + 16, y + h - 10), (x + 20, y + h - 10), (x + 20, y + h - 17), (x + w - 6, y + h - 17)], M)
    p.dot(x + 23, y + h - 12, A)
    p.rect(x + w // 2, y + 4, 2, h - 7, F); p.rect(x + 4, y + h // 2 - 2, w - 9, 2, F); p.rect(x + w // 2 + 1, y + 6, 1, h - 9, M)
    p.poly([(x - 3, y + 5), (x + 7, y + 7), (x + 8, y + 24), (x + 3, y + 38), (x - 2, y + 45), (x - 4, y + 43)], K); p.poly([(x - 2, y + 6), (x + 5, y + 8), (x + 6, y + 23), (x + 1, y + 37), (x - 2, y + 43)], L); p.line([(x + 1, y + 9), (x + 2, y + 22), (x - 1, y + 38)], F); p.rect(x - 3, y + 35, 6, 2, M)
    p.poly([(x + w - 7, y + 7), (x + w + 2, y + 5), (x + w + 3, y + h - 1), (x + w - 5, y + h - 2), (x + w - 9, y + 30)], K); p.poly([(x + w - 5, y + 8), (x + w + 1, y + 6), (x + w + 1, y + h - 2), (x + w - 4, y + h - 4), (x + w - 7, y + 30)], L); p.line([(x + w - 2, y + 10), (x + w - 4, y + 28), (x + w - 1, y + h - 5)], F)
    p.line([(x - 6, y + 5), (x + 8, y + 4), (x + w - 8, y + 5), (x + w + 5, y + 3)], K, 3); p.line([(x - 5, y + 5), (x + 8, y + 4), (x + w - 8, y + 5), (x + w + 4, y + 3)], P)


def portrait(p, x, y):
    """Mr. Brimful, by somebody he was standing behind."""
    p.ell(x, y, 36, 45, K); p.ell(x + 1, y + 1, 34, 43, L); p.ell(x + 2, y + 2, 33, 42, F); p.ell(x + 4, y + 4, 28, 37, K); p.ell(x + 5, y + 5, 26, 35, M)
    p.poly([(x + 7, y + 38), (x + 11, y + 29), (x + 25, y + 29), (x + 29, y + 36), (x + 22, y + 39), (x + 12, y + 39)], B); p.poly([(x + 15, y + 29), (x + 18, y + 36), (x + 21, y + 29)], P)
    p.art(x + 7, y + 17, ['.....aaaaaaaaaaA...', '....aaaaaaaaaaaAaa.', '....akkkaaaakkaAaAk', '....kpkpkaaapkaaaAk', '..aakppkakaapaaaAk.', '.aaaakkaaaaaaaaaA..', '.aaaaaaaaaaaaaaaA..', '..kaaaaaaaaaaaaA...',
                         'pp.ppppAppppp..pp..', '.ppppppppppppppp...', '..pppp.kk.pppp.....', '......aaaaaA.......'], PAL)
    p.poly([(x + 9, y + 17), (x + 10, y + 10), (x + 14, y + 7), (x + 23, y + 7), (x + 27, y + 11), (x + 27, y + 17)], K); p.poly([(x + 11, y + 15), (x + 12, y + 10), (x + 15, y + 8), (x + 22, y + 8), (x + 25, y + 11), (x + 25, y + 15)], F)
    p.rect(x + 14, y + 8, 2, 8, L); p.rect(x + 21, y + 8, 2, 8, L); p.rect(x + 6, y + 15, 24, 3, K); p.rect(x + 8, y + 16, 20, 1, L)
    # its little brass plate
    p.rect(x + 9, y + 44, 18, 6, K); p.rect(x + 10, y + 45, 16, 4, L); p.rect(x + 12, y + 46, 5, 1, M); p.rect(x + 18, y + 47, 6, 1, M)


SMALL = dict(N='kkk kbk kbk kbk kbk', O='kkk kbk kbk kbk kkk', W='kbk kbk kbk kkk kkk', S='kkk kbb kkk bbk kkk', E='kkk kbb kkb kbb kkk', R='kkb kbk kkb kbk kbk', V='kbk kbk kbk kbk bkb', I='k k k k k', G='kkk kbb kbk kbk kkk')


def small(p, text, x, y, col):
    """Sign painter's letters, three by five."""
    for ch in text:
        rows = SMALL.get(ch, 'bb').split()
        for j, row in enumerate(rows):
            for i, q in enumerate(row):
                if q == 'k':
                    p.dot(x + i, y + j, col)
        x += len(rows[0]) + 1


def board(p, x, y):
    """NOW SERVING. The number's put in by the game."""
    p.line([(x + 6, y), (x + 8, y - 9)], K); p.line([(x + 47, y + 1), (x + 45, y - 9)], K); p.rect(x + 7, y - 6, 1, 2, F); p.rect(x + 46, y - 4, 1, 2, F)
    slab(p, x, y, 54, 31, L, F, 2); nib(p, x, y, 54, 31)
    p.rect(x + 3, y + 13, 48, 15, K); p.rect(x + 4, y + 27, 47, 1, L)
    small(p, 'NOW SERVING', x + 6, y + 5, P)


def clock(p, x, y):
    """Banks have to have one. The hands are in a box somewhere."""
    p.ell(x, y, 22, 21, K); p.ell(x + 1, y + 1, 20, 19, L); p.ell(x + 3, y + 3, 16, 15, P)
    for a, b in ((10, 4), (15, 9), (10, 15), (5, 10)): p.rect(x + a, y + b, 1, 2, D)
    p.dot(x + 14, y + 6, F); p.dot(x + 6, y + 14, F); p.rect(x + 10, y + 9, 2, 2, K); p.ell(x + 13, y + 13, 5, 4, L)


def framed(p, x, y):
    """The withdrawal form, under glass."""
    p.rect(x, y, 23, 29, K); p.rect(x + 1, y + 1, 21, 27, L); p.rect(x + 1, y + 26, 21, 2, F); p.rect(x + 3, y + 3, 17, 22, K); p.rect(x + 4, y + 4, 15, 20, P)
    for i, w in enumerate((9, 11, 6, 11, 8, 4)): p.rect(x + 6, y + 6 + i * 3, w, 1, M if i else D)
    p.line([(x + 14, y + 5), (x + 18, y + 9)], L); p.rect(x + 14, y + 18, 3, 3, F)


def lobby():
    p = papered(400, 92, 5)
    boxes(p, 9, 26, 92, 61, 3, (4, 13, 21))
    # on top of the boxes, what didn't fit in them
    p.art(15, 16, ['...kkkkkk.....', '..kllllllkk...', '.kllkkkkllfk..', '.kkkkkkkkkkkk.', '.kffffffffmk..', '.kfmmfffffmk..', '.kffffffffmkk.', '.kffffmmffmffk', '.kffffffffmkk.', '.kkkkkkkkkkk..'], PAL)
    p.rect(44, 21, 26, 5, K); p.rect(45, 22, 24, 1, P); p.rect(45, 24, 24, 1, L); p.rect(49, 17, 19, 4, K); p.rect(50, 18, 17, 1, P); p.rect(50, 19, 17, 1, L); p.poly([(76, 26), (79, 12), (82, 12), (84, 26)], K); p.poly([(77, 25), (80, 13), (81, 13), (82, 25)], F)
    arch_window(p, 113, 15, 31, 66, 2)
    vault_door(p, 205, 48, 40)
    board(p, 263, 18)
    portrait(p, 326, 12)
    clock(p, 371, 13)
    framed(p, 370, 38)
    return p


# ---------------------------------------------------------------- what stands on the floor

def counter():
    """Where they take things in. A grille, a bell nobody answers, and a pile of forms that's older than the bank."""
    p = Pix(148, 52)
    slab(p, 0, 16, 148, 36, L, M, 5); nib(p, 0, 16, 148, 36, 2)
    p.rect(3, 22, 142, 1, K); p.rect(4, 23, 140, 3, D)
    p.rect(1, 21, 146, 1, F)
    for x, w in ((6, 30), (39, 37), (79, 34), (116, 26)):
        p.rect(x, 28, w, 18, D); p.rect(x + 1, 29, w - 1, 17, F); p.rect(x + 3, 31, w - 6, 12, D); p.rect(x + 4, 32, w - 7, 11, M)
    # coins somebody carved, worn down in the middle
    for x, y in ((21, 37), (57, 37), (96, 37), (129, 37)):
        p.ell(x - 5, y - 5, 10, 10, D); p.ell(x - 4, y - 4, 8, 8, F); p.rect(x - 1, y - 2, 2, 4, D)
    p.rect(1, 47, 146, 2, B); p.rect(1, 49, 146, 2, D)
    # a leg's worth of notice, hanging crooked
    p.poly([(41, 24), (72, 26), (71, 38), (40, 35)], K); p.poly([(42, 25), (71, 27), (70, 37), (41, 34)], P)
    p.line([(45, 28), (55, 29)], D); p.line([(58, 29), (67, 30)], D); p.line([(45, 31), (63, 33)], M)
    # forms
    for i, (dx, w) in enumerate(((0, 26), (2, 25), (-1, 26), (1, 24), (3, 25), (0, 23))):
        p.rect(8 + dx, 15 - i * 3, w, 4, K); p.rect(9 + dx, 16 - i * 3, w - 2, 2, P if i % 2 == 0 else L)
    p.line([(12, 1), (31, 1)], K)
    # bell
    p.art(108, 8, ['.....kk.....', '....kppk....', '...kkkkkk...', '..kppalaak..', '.kpaaaaaAAk.', '.kaaaaaaAAk.', 'kkkkkkkkkkkk', 'kfffffffffmk', '.kkkkkkkkkk.'], PAL)
    # an ink pot with a feather in it
    p.line([(133, 14), (137, 6), (143, 1)], K, 3); p.line([(133, 14), (137, 6), (142, 1)], P)
    p.rect(129, 11, 9, 8, K); p.rect(130, 13, 7, 5, D); p.rect(131, 12, 5, 1, F); p.rect(131, 14, 1, 2, L)
    # a coffee mug
    p.art(88, 9, ['.kkkkkk..', 'klppplkk.', 'kLLLLLkfk'.replace('L', 'f'), 'kffffmk.k', 'kfaafmkfk', 'kffffmkk.', '.kkkkkk..'], PAL)
    return p


def machine():
    """Tickets. It's very proud of the big numbers."""
    p = Pix(26, 47)
    p.poly([(3, 42), (22, 42), (25, 46), (0, 46)], K); p.rect(3, 43, 20, 2, M)
    p.rect(9, 26, 8, 17, K); p.rect(10, 26, 6, 16, M); p.rect(10, 26, 2, 16, F)
    p.poly([(1, 5), (4, 1), (21, 1), (24, 5), (24, 27), (21, 30), (4, 30), (1, 27)], K)
    p.poly([(2, 6), (5, 2), (20, 2), (23, 6), (23, 26), (20, 29), (5, 29), (2, 26)], F); p.rect(5, 2, 15, 3, L); p.poly([(19, 6), (23, 6), (23, 26), (20, 29), (17, 29)], M)
    p.rect(5, 8, 13, 7, K); p.rect(6, 9, 11, 5, D); p.rect(8, 11, 2, 1, L); p.rect(13, 11, 2, 1, L); p.dot(7, 10, L); p.dot(15, 10, L)
    p.rect(4, 18, 15, 3, K); p.poly([(6, 20), (16, 20), (18, 27), (16, 34), (8, 33), (7, 27)], K); p.poly([(7, 20), (15, 20), (17, 27), (15, 33), (9, 32), (8, 27)], P); p.line([(10, 24), (14, 24)], AD); p.line([(10, 27), (15, 28)], L)
    p.rect(20, 11, 3, 3, K); p.rect(20, 11, 2, 2, A)
    return p


def rope():
    """It's a queue. There's nothing holding it up but manners."""
    p = Pix(84, 34)
    for x in (0, 37, 73):
        p.ell(x, 28, 11, 6, K); p.ell(x + 1, 29, 9, 3, F); p.rect(x + 4, 6, 3, 24, K); p.rect(x + 4, 7, 2, 22, L); p.rect(x + 5, 12, 1, 17, F)
        p.ell(x + 2, 0, 7, 7, K); p.ell(x + 3, 1, 5, 5, L); p.rect(x + 4, 1, 2, 2, P)
    for a, b, dip in ((7, 41, 22), (44, 77, 17)):
        c0 = [(int(x), int(y)) for x, y in curve([(a, 8), (a + 8, dip - 3), ((a + b) // 2 + 1, dip), (b - 8, dip - 4), (b, 8)], 6)]
        p.line(c0, K, 5); p.line(c0, A, 3); p.line([(x, y + 1) for x, y in c0[4:-2]], AD)
    return p


def barrier():
    """The rope they take down when it's your turn."""
    p = Pix(48, 30)
    for x in (0, 37):
        p.ell(x, 24, 11, 6, K); p.ell(x + 1, 25, 9, 3, F); p.rect(x + 4, 6, 3, 20, K); p.rect(x + 4, 7, 2, 18, L); p.rect(x + 5, 12, 1, 13, F)
        p.ell(x + 2, 0, 7, 7, K); p.ell(x + 3, 1, 5, 5, L); p.rect(x + 4, 1, 2, 2, P)
    c0 = [(int(x), int(y)) for x, y in curve([(7, 8), (15, 16), (25, 18), (34, 14), (41, 8)], 6)]
    p.line(c0, K, 5); p.line(c0, A, 3); p.line([(x, y + 1) for x, y in c0[4:-2]], AD)
    return p


def plant():
    """A money tree. It took one look at the place and stopped."""
    p = Pix(44, 78)
    p.poly([(12, 60), (34, 60), (31, 77), (15, 77)], K); p.poly([(14, 62), (32, 62), (30, 76), (16, 76)], F); p.poly([(26, 62), (32, 62), (30, 76), (25, 76)], M)
    p.rect(9, 55, 27, 7, K); p.rect(10, 56, 25, 3, L); p.rect(10, 59, 25, 2, F)
    t = [(int(x), int(y)) for x, y in curve([(22, 56), (19, 44), (24, 33), (21, 20), (25, 12)], 6)]
    p.line(t, K, 5); p.line(t, M, 3); p.line([(x - 1, y) for x, y in t], F)
    for pts in ([(22, 30), (12, 24), (3, 27), (1, 34), (9, 31), (16, 32)], [(23, 24), (33, 17), (42, 20), (43, 28), (35, 25), (28, 29)], [(22, 16), (12, 8), (4, 10), (2, 17), (11, 15), (17, 19)], [(25, 13), (30, 3), (38, 1), (42, 6), (34, 8), (30, 15)], [(24, 12), (20, 4), (13, 0), (17, 9)],
                [(22, 41), (32, 36), (40, 40), (42, 47), (34, 44), (27, 46)]):
        p.poly(pts, K)
        cx, cy = sum(x for x, _ in pts) / len(pts), sum(y for _, y in pts) / len(pts)
        q = [(x + (1.5 if x < cx else -1.5), y + (1.2 if y < cy else -1.2)) for x, y in pts]
        p.poly(q, L); p.line([q[0], (cx, cy + 1), q[3]], F); p.line([(cx, cy + 1), q[-2]], F)
    # one coin came up, once
    p.ell(7, 34, 9, 9, K); p.ell(8, 35, 7, 7, A); p.rect(11, 37, 1, 3, AD); p.line([(11, 33), (12, 30)], K)
    p.art(33, 73, ['.kkkk', 'klffk', 'kkkk.'], PAL)
    return p


def bench():
    """For waiting on. Whoever was here left the bag."""
    p = Pix(78, 42)
    p.rect(0, 9, 78, 14, K); p.rect(1, 10, 76, 3, L); p.rect(1, 13, 76, 9, F); nib(p, 0, 9, 78, 14, 2)
    for x in (13, 31, 47, 63): p.line([(x, 13), (x + 1, 21)], M)
    p.rect(2, 23, 74, 8, K); p.rect(3, 23, 72, 4, L); p.rect(3, 27, 72, 3, M); p.line([(20, 24), (29, 25), (38, 24)], F)
    for x in (5, 66): p.poly([(x, 30), (x + 8, 30), (x + 7, 41), (x + 1, 41)], K); p.rect(x + 2, 31, 3, 9, F); p.rect(x + 5, 31, 1, 9, D)
    p.rect(11, 32, 56, 2, B)
    # the bag
    p.poly([(48, 13), (52, 7), (62, 6), (67, 12), (68, 24), (63, 27), (50, 27), (46, 23)], K); p.poly([(49, 14), (53, 8), (61, 7), (65, 13), (66, 23), (62, 26), (51, 26), (48, 22)], P); p.poly([(60, 9), (65, 13), (66, 23), (62, 26), (57, 26), (61, 18)], L)
    p.rect(52, 4, 10, 4, K); p.rect(53, 5, 8, 1, P); p.line([(51, 9), (63, 9)], M, 2); p.ell(52, 13, 9, 9, M); p.ell(53, 14, 7, 7, P); p.rect(56, 16, 1, 3, M)
    return p


def rug():
    """The bank's coat of arms: a chest, shut, and two keys nobody's to use."""
    p = Pix(82, 44)
    p.rect(0, 0, 82, 44, D); p.rect(2, 2, 78, 40, L); p.rect(3, 3, 76, 38, D); p.rect(5, 5, 72, 34, '#305b54')
    p.poly([(28, 20), (29, 13), (34, 9), (48, 9), (53, 13), (54, 20)], L); p.rect(27, 22, 28, 13, L); p.rect(33, 9, 2, 11, D); p.rect(47, 9, 2, 11, D); p.rect(33, 22, 2, 13, D); p.rect(47, 22, 2, 13, D)
    p.rect(37, 18, 8, 8, D); p.rect(38, 19, 6, 6, A); p.rect(40, 21, 2, 3, D)
    for s in (0, 1):
        q = Pix(82, 44)
        # a key, bow down, teeth to the wall
        q.ell(8, 24, 12, 11, F); q.ell(11, 27, 6, 5, '#305b54'); q.rect(13, 9, 3, 16, F); q.rect(16, 10, 5, 2, F); q.rect(16, 14, 3, 2, F); q.rect(12, 21, 5, 1, L)
        if s: q.im = q.im.transpose(0)
        p.paste(q)
    for x in range(1, 82, 5): p.rect(x, 43, 2, 1, L)
    p.line([(60, 41), (66, 38), (72, 41)], L)
    return p


THINGS = dict(Counter=counter, Machine=machine, Rope=rope, Plant=plant, Seat=bench)
FLAT = dict(Lobby=lobby, Rug=rug, Barrier=barrier)


def ghost(p):
    q = Pix(p.w, p.h); ink = c(K)
    dark = lambda x, y: p.on(x, y) and p.im.getpixel((x, y)) == ink
    for y in range(p.h):
        for x in range(p.w):
            if dark(x, y) and not all(dark(x + a, y + b) for a, b in ((1, 0), (-1, 0), (0, 1), (0, -1))):
                q.dot(x, y, M)
    return q


def make():
    done = {}
    for name, f in THINGS.items():
        p = f(); two = Pix(p.w * 2, p.h); two.paste(p); two.paste(ghost(p), p.w); done[name] = two
    for name, f in FLAT.items():
        done[name] = f()
    return done


if __name__ == '__main__':
    os.makedirs(OUT, exist_ok=True)
    for name, p in make().items():
        n = len(colours(p.im))
        assert n <= 12, f'{name}: {n} colours'
        p.im.resize((p.w * 2, p.h * 2), 0).save(f'{OUT}/{name}.png')

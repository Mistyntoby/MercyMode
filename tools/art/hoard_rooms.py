"""
The big things in The Hoard's rooms (DarkWorld/Tiles/Hoard/*.png): the walls of the bank and what stands against them.
One pixel is one map pixel, saved at 2x. A room keeps to banknote green; the one other colour is a tired peach, and little of it.
Pieces that stand in a room are two pictures side by side, the second only its lines (ChapterMap.Stand).

  python3 tools/art/hoard_rooms.py [preview.png]
"""
import math, os, random, sys
from darkart import *

K = INK
# An area has its own hue: paper, light, front, shade, wall, nearly black; two in between for the wall; steel in three; the accent in two
HUES = dict(
    lobby=('#efe8bc', '#b4cc90', '#74a57c', '#4c7d72', '#355d63', '#213a4a', '#3b666a', '#436f6c', '#86a5a3', '#c0d2c4', '#5b7f84', '#e0b088', '#9a6a5c'),
    hall=('#f0e2c4', '#dcb294', '#b48074', '#875c64', '#604558', '#38294a', '#684a5b', '#745260', '#a8969c', '#d6c6bc', '#7d6b7c', '#a8c890', '#5c8a74'),
    vaults=('#f2e4a8', '#d8b878', '#ac8654', '#7f6046', '#594642', '#332b3c', '#614d46', '#6c5549', '#ac9c80', '#d8ccac', '#807264', '#a4b4d0', '#64749c'),
    waiting=('#efe6c0', '#cbbd80', '#a39660', '#7a7250', '#5b5842', '#33332f', '#646049', '#706a4d', '#a8a184', '#d6cfae', '#827c62', '#e88c98', '#a05878'),
    last=('#dce8ec', '#a0bccc', '#6f8ea8', '#506c8c', '#3a506e', '#202c48', '#415977', '#4a6280', '#8498ac', '#bccad4', '#5e728c', '#f0c878', '#a88058'),
)


def hue(name):
    global P, L, F, M, D, B, E, E2, S, SL, SD, A, AD, PAL
    P, L, F, M, D, B, E, E2, S, SL, SD, A, AD = HUES[name]
    PAL = dict(k=K, p=P, l=L, f=F, m=M, d=D, b=B, a=A, A=AD, s=S, S=SD, e=SL)


hue('lobby')
OUT = os.path.join(os.path.dirname(__file__), '../../DarkWorld/Tiles/Hoard')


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
        p.rect(x, 9, r.choice((5, 7, 7, 8)), h - rail - 9, E)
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
        p.rect(x, y + 6, t, rail - 13, D); p.rect(x + 1, y + 7, t - 1, rail - 14, E2); p.rect(x, y + rail - 8, t, 1, F)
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
    disc(r + 5, K); disc(r + 4, S); disc(r + 4, SD, 1, 2); disc(r, K)
    disc(r - 1, SL); disc(r - 1, S, 1, 2); disc(r - 1, S, 0, 1)
    # shade: one odd shape, low on the right
    s = Pix(p.w, p.h); s.poly([(cx + 34, cy - 24), (cx + 60, cy - 10), (cx + 50, cy + 60), (cx - 26, cy + 50), (cx + 2, cy + 33), (cx + 24, cy + 14)], SD)
    for y in range(max(0, cy - r), min(p.h, cy + r)):
        for x in range(cx - r, cx + r):
            if s.im.getpixel((x, y))[3] and (x - cx) ** 2 + (y - cy) ** 2 < (r - 2) ** 2:
                p.dot(x, y, SD)
    disc(r - 9, D); disc(r - 10, S); disc(r - 10, SD, 1, 1)
    for i in range(9):
        a = i * math.tau / 9 + .2
        x, y = round(cx + (r - 5) * math.cos(a)), round(cy + (r - 5) * math.sin(a))
        p.art(x - 2, y - 2, ['.kk.', 'kpek', 'keSk', '.kk.'], PAL)
    disc(r - 21, D); disc(r - 22, B); disc(r - 23, D, 0, 0)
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
        slab(p, cx - r - 13, y, 17, 11, SL, S, 3); p.rect(cx - r - 9, y + 5, 2, 2, K); p.rect(cx - r - 2, y + 5, 2, 2, K)


def portrait(p, x, y):
    """The founder. A chest, shut, in his good moustache; he's hung a bit low on one side."""
    q = Pix(48, 56)
    q.poly([(5, 0), (35, 0), (40, 6), (40, 43), (35, 49), (5, 49), (0, 43), (0, 6)], K); q.poly([(6, 1), (34, 1), (39, 6), (39, 43), (34, 48), (6, 48), (1, 43), (1, 6)], L)
    q.poly([(7, 3), (34, 3), (38, 7), (38, 43), (34, 47), (6, 47), (3, 43), (3, 7)], F); q.poly([(9, 6), (31, 6), (34, 9), (34, 40), (31, 43), (9, 43), (6, 40), (6, 9)], K); q.poly([(10, 7), (30, 7), (33, 10), (33, 39), (30, 42), (10, 42), (7, 39), (7, 10)], D)
    q.poly([(8, 9), (17, 7), (9, 20)], E2)
    # lid, front, bands, the lock for a nose
    q.poly([(10, 22), (11, 15), (15, 12), (27, 12), (30, 16), (31, 22)], K); q.poly([(11, 21), (12, 16), (16, 13), (26, 13), (29, 17), (30, 21)], F); q.poly([(12, 16), (16, 13), (26, 13), (28, 15)], L)
    q.rect(10, 23, 22, 15, K); q.rect(11, 24, 20, 13, M); q.rect(11, 24, 20, 2, F)
    for a in (14, 25): q.rect(a, 13, 2, 8, P if a == 14 else L); q.rect(a, 24, 2, 13, L)
    q.rect(18, 19, 6, 7, K); q.rect(19, 20, 4, 5, P); q.rect(20, 22, 2, 2, K)
    q.art(8, 27, ['...pppppp.pppppp...', 'pppppppppppppppppp.', '.pppppp.k.ppppppppp', '...pp.......ppp....'], PAL)
    q.art(17, 37, ['kk...kk', 'kdkkkdk', 'kdkdkdk', 'kk...kk'], PAL)
    q.rect(11, 48, 19, 6, K); q.rect(12, 49, 17, 4, P); q.rect(14, 50, 6, 1, M); q.rect(21, 51, 5, 1, M)
    # (a row at a time, a pixel over every so often)
    for j in range(q.h):
        p.im.alpha_composite(q.im.crop((0, j, q.w, j + 1)), (x + 5 - j // 11, y + j))
    p.line([(x + 14, y - 7), (x + 24, y - 1)], K); p.line([(x + 14, y - 7), (x + 8, y)], K); p.rect(x + 13, y - 9, 3, 3, K)


SMALL = dict(N='k...k kk..k k.k.k k..kk k...k', O='.kk. k..k k..k k..k .kk.', W='k...k k...k k.k.k kk.kk k...k', S='.kkk k... .kk. ...k kkk.', E='kkk k.. kk. k.. kkk', R='kkk. k..k kkk. k.k. k..k', V='k..k k..k k..k .kk. .kk.', I='k k k k k', G='.kkk k... k.kk k..k .kkk')


def small(p, text, x, y, col):
    """Sign painter's letters, three by five."""
    for ch in text:
        rows = SMALL.get(ch, '...').split()
        for j, row in enumerate(rows):
            for i, q in enumerate(row):
                if q == 'k':
                    p.dot(x + i, y + j, col)
        x += len(rows[0]) + 1


def board(p, x, y):
    """NOW SERVING. The number's put in by the game."""
    p.line([(x + 6, y), (x + 8, y - 9)], K); p.line([(x + 54, y + 1), (x + 52, y - 9)], K); p.rect(x + 7, y - 6, 1, 2, F); p.rect(x + 53, y - 4, 1, 2, F)
    slab(p, x, y, 62, 31, L, F, 2); nib(p, x, y, 62, 31)
    p.rect(x + 4, y + 13, 54, 15, K); p.rect(x + 5, y + 27, 53, 1, L)
    small(p, 'NOW SERVING', x + 4, y + 5, P)


def clock(p, x, y):
    """Banks have to have one. The hands are in a box somewhere."""
    p.ell(x, y, 22, 21, K); p.ell(x + 1, y + 1, 20, 19, L); p.ell(x + 3, y + 3, 16, 15, P)
    for a, b in ((10, 4), (15, 9), (10, 15), (5, 10)): p.rect(x + a, y + b, 1, 2, D)
    p.dot(x + 14, y + 6, F); p.dot(x + 6, y + 14, F); p.rect(x + 10, y + 9, 2, 2, K); p.ell(x + 13, y + 13, 5, 4, L)


def lobby():
    p = papered(400, 92, 5)
    boxes(p, 9, 26, 92, 61, 3, (4, 13, 21))
    # on top of them, what didn't fit
    p.art(15, 16, ['...kkkkkk.....', '..kllllllkk...', '.kllkkkkllfk..', '.kkkkkkkkkkkk.', '.kffffffffmk..', '.kfmmfffffmk..', '.kffffffffmkk.', '.kffffmmffmffk', '.kffffffffmkk.', '.kkkkkkkkkkk..'], PAL)
    p.rect(44, 21, 26, 5, K); p.rect(45, 22, 24, 1, P); p.rect(45, 24, 24, 1, L); p.rect(49, 17, 19, 4, K); p.rect(50, 18, 17, 1, P); p.rect(50, 19, 17, 1, L)
    p.poly([(76, 26), (79, 12), (82, 12), (84, 26)], K); p.poly([(77, 25), (80, 13), (81, 13), (82, 25)], F)
    vault_door(p, 169, 48, 40)
    board(p, 233, 17)
    clock(p, 300, 12)
    portrait(p, 336, 23)
    # paper that's had enough
    p.poly([(383, 9), (396, 9), (394, 22), (389, 18), (386, 25)], B); p.poly([(386, 25), (389, 18), (394, 22), (393, 31), (388, 32)], L); p.line([(389, 20), (390, 30)], F)
    nib(p, 0, 0, 400, 92, 4); p.poly([(0, 88), (4, 91), (0, 91)], D); p.poly([(399, 88), (395, 91), (399, 91)], D)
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
    # a coffee mug, cold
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
    # its card: one, and a line through it
    p.poly([(16, 15), (31, 16), (30, 27), (15, 26)], K); p.poly([(17, 16), (30, 17), (29, 26), (16, 25)], P)
    p.art(20, 18, ['.dd...', '..d.mm', '..d.dd', '..d...', '.ddd.m'], PAL)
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


def coin():
    """A coin set in the floor, big as a table. You can't make out who it was: everybody's walked on them."""
    p = Pix(104, 50)
    def disc(cx, cy, a, b, col, n=72):
        p.poly([(cx + (a + (.8 if i % 11 == 4 else 0)) * math.cos(i * math.tau / n), cy + b * math.sin(i * math.tau / n)) for i in range(n)], col)
    disc(51, 26, 50, 23, D); disc(51, 24, 50, 23, SL); disc(51, 24.5, 48, 21, S); disc(51, 24.5, 43, 18, SD); disc(51.5, 25, 42, 17.4, S)
    # the edge was milled; it's only left where nobody treads
    for i in range(56):
        a = i * math.tau / 56
        if .4 < a < 2.2: continue
        x, y = 51 + 46 * math.cos(a), 24.5 + 19.6 * math.sin(a)
        p.rect(round(x), round(y), 1, 2, SD if i % 5 else D)
    # a chest, the founder most likely. One side of him is trodden flat
    p.poly([(33, 24), (34, 16), (40, 11), (60, 11), (66, 16), (67, 24)], SD); p.poly([(35, 22), (36, 17), (41, 13), (59, 13), (64, 17), (65, 22)], SL); p.poly([(37, 21), (38, 18), (42, 15), (58, 15), (62, 18), (63, 21)], S)
    p.rect(33, 25, 35, 14, SD); p.rect(35, 26, 31, 12, SL); p.rect(37, 28, 27, 9, S)
    for a in (41, 57): p.rect(a, 13, 3, 9, SL); p.rect(a, 26, 3, 12, SL); p.rect(a + 3, 14, 1, 8, SD); p.rect(a + 3, 27, 1, 10, SD)
    p.rect(46, 20, 10, 11, SD); p.rect(47, 21, 8, 9, SL); p.ell(49, 22, 4, 4, D); p.rect(50, 25, 2, 3, D)
    p.poly([(53, 40), (58, 31), (70, 21), (80, 12), (88, 18), (78, 29), (66, 38)], S); p.line([(60, 34), (70, 25), (78, 18)], SL); p.line([(65, 36), (73, 29)], SL)
    return p


# ---------------------------------------------------------------- the hall: windows, one after another, all shut

def stretch(seed):
    """Wall for the hall, to go on for as long as it takes."""
    return papered(240, 104, seed, 28)


def teller(p, x, y, n, kind):
    """Window <n>. kind 0 is shut, 1 has a hand pointing on, 2 half open on nobody, 3 is where somebody gave up."""
    w, h = 76, 74
    p.poly([(x, y + h), (x, y + 20), (x + 5, y + 9), (x + 17, y + 2), (x + 31, y), (x + 45, y), (x + 60, y + 3), (x + 71, y + 10), (x + w - 1, y + 21), (x + w - 1, y + h)], K)
    p.poly([(x + 1, y + h), (x + 1, y + 21), (x + 6, y + 10), (x + 18, y + 3), (x + 31, y + 1), (x + 45, y + 1), (x + 59, y + 4), (x + 70, y + 11), (x + w - 2, y + 22), (x + w - 2, y + h)], F)
    p.line([(x + 3, y + 20), (x + 8, y + 11), (x + 19, y + 5), (x + 31, y + 3), (x + 45, y + 3)], L)
    p.poly([(x + 7, y + h - 14), (x + 7, y + 24), (x + 12, y + 15), (x + 22, y + 9), (x + 32, y + 7), (x + 44, y + 7), (x + 56, y + 10), (x + 65, y + 16), (x + 69, y + 25), (x + 69, y + h - 14)], K)
    lid = y + (h - 16 if kind in (0, 1) else 34)
    # what's behind
    p.poly([(x + 9, y + h - 15), (x + 9, y + 25), (x + 14, y + 17), (x + 23, y + 11), (x + 33, y + 9), (x + 43, y + 9), (x + 55, y + 12), (x + 63, y + 18), (x + 67, y + 26), (x + 67, y + h - 15)], B)
    if kind == 2:      # a chair, turned away, and a hat on it
        p.art(x + 26, y + 36, ['.....kkkkkkk....', '....kmmmmmmmk...', '..kkkkkkkkkkkkk.', '..kddddddddddddk', '...kkkkkkkkkkkk.', '....kddddddddk..', '....kdmmmmmmdk..', '....kdmddddmdk..', '....kdmddddmdk..', '....kdmmmmmmdk..', '....kddddddddk..', '....kkkkkkkkkk..', '......kddk......', '......kddk......', '...kkkkkkkkkk...', '...kddddddddk...', '...kk.kkkk.kk...'], PAL)
    if kind == 3:      # bricks, up to where they ran out
        r = random.Random(n)
        for j in range(5):
            xx = x + 10 - (j % 2) * 6
            while xx < x + 66:
                t = r.choice((11, 13, 14)); a, b = max(xx, x + 10), min(xx + t - 1, x + 67)
                if b > a and not (j == 4 and r.random() < .45) and not (j == 3 and xx > x + 50):
                    p.rect(a, y + h - 22 - j * 8, b - a, 7, r.choice((M, M, D))); p.rect(a, y + h - 22 - j * 8, b - a, 1, F)
                xx += t
        p.art(x + 47, y + 17, ['p........p', '.p..p...p.', '..pp.p.pp.', '...ppppp..', '..p.pp..pp', 'pp...p....'], dict(p=M))
    # the shutter
    if kind == 4:      # come down on one side only, and stuck there
        for j in range(8):
            a, b = y + 12 + j * 5, y + 11 + round(j * 3.1)
            t = 0 if j > 2 else (3 - j) * 5
            p.poly([(x + 9 + t, a), (x + 67 - t, b), (x + 67 - t, b + 4), (x + 9 + t, a + 4)], M); p.line([(x + 9 + t, a), (x + 67 - t, b)], F); p.line([(x + 9 + t, a + 4), (x + 67 - t, b + 4)], D)
        p.poly([(x + 9, y + 51), (x + 67, y + 36), (x + 67, y + 39), (x + 9, y + 54)], K); p.line([(x + 10, y + 52), (x + 66, y + 37)], L)
        # the broom somebody tried it with
        p.line([(x + 50, y + 58), (x + 40, y + 22)], K, 4); p.line([(x + 50, y + 58), (x + 40, y + 23)], L, 2); p.poly([(x + 45, y + 52), (x + 53, y + 50), (x + 58, y + 60), (x + 46, y + 60)], K); p.poly([(x + 47, y + 53), (x + 52, y + 52), (x + 56, y + 59), (x + 47, y + 59)], A)
    if kind < 3:
        for j, yy in enumerate(range(y + 10, lid, 5)):
            t = 0 if yy > y + 24 else (y + 25 - yy) * 1.1
            a, b = round(x + 9 + t), round(x + 67 - t)
            p.rect(a, yy, b - a, 4, M); p.rect(a, yy, b - a, 1, F); p.rect(a, yy + 4, b - a, 1, D)
        p.rect(x + 9, lid, 58, 3, K); p.rect(x + 10, lid, 56, 1, L); p.rect(x + 34, lid + 2, 9, 3, K); p.rect(x + 35, lid + 2, 7, 1, L)
    # the sill, with a dip in it where hands go, and a green lamp that's still on
    p.rect(x - 4, y + h - 14, w + 8, 14, K); p.rect(x - 3, y + h - 13, w + 6, 4, L); p.rect(x - 3, y + h - 9, w + 6, 6, F); p.rect(x - 3, y + h - 4, w + 6, 3, M); p.poly([(x + 30, y + h - 13), (x + 46, y + h - 13), (x + 43, y + h - 11), (x + 33, y + h - 11)], D)
    if kind != 3:
        lx = x + (56 if n % 2 else 6)
        p.art(lx, y + h - 27, ['...kkkkkkkk...', '..kpaaaaaaAk..', '.kpaaaaaaaAAk.', '.kaaaaaaaaAAk.', '.kkkkkkkkkkkk.', '..pppppppppp..', '......kk......', '......kk......', '......kk......', '......kk......', '......kk......', '....kkkkkk....', '...kllllllk...', '...kkkkkkkk...'], PAL)
    if kind == 1:      # next window, please
        p.poly([(x + 17, y + 30), (x + 57, y + 28), (x + 58, y + 45), (x + 18, y + 47)], K); p.poly([(x + 18, y + 31), (x + 56, y + 29), (x + 57, y + 44), (x + 19, y + 46)], P)
        p.art(x + 23, y + 33, ['......mmmmm..............', '..mmmmm...mmmmmmmmmmmm...', '.m.m..................m..', '.m.m......mmmmmmmmmmmm...', '.m.m........m............', '.m.m......mmm............', '.m.m........m............', '..mmm.....mm.............', '.....mmmmm...............'], dict(m=D))
    # its number, screwed on
    p.ell(x + 29, y - 6, 18, 17, K); p.ell(x + 30, y - 5, 16, 15, L); p.ell(x + 32, y - 3, 12, 11, P)
    t = str(n); num(p, t, x + 38 - (len(t) * 4 - 1) // 2 - (len(t) == 1), y - 1, K)


FIGURES = ['75557', '26227', '71747', '71717', '55711', '74717', '74757', '71122', '75757', '75717']


def num(p, text, x, y, col, z=1):
    for ch in text:
        for j, row in enumerate(FIGURES[int(ch)]):
            for i in range(3):
                if int(row) >> (2 - i) & 1:
                    p.rect(x + i * z, y + j * z, z, z, col)
        x += 4 * z


def window(n, kind):
    p = Pix(88, 86)
    teller(p, 6, 8, n, kind)
    return p


def door9():
    """The last window is a door. The board's over it."""
    p = Pix(72, 90)
    p.poly([(0, 90), (0, 24), (6, 13), (19, 6), (34, 4), (51, 6), (65, 13), (71, 25), (71, 90)], K)
    p.poly([(1, 90), (1, 24), (7, 14), (19, 7), (34, 5), (51, 7), (64, 14), (70, 25), (70, 90)], F); p.line([(3, 24), (8, 15), (20, 9), (34, 7)], L); p.line([(3, 24), (3, 89)], L)
    p.poly([(9, 90), (9, 28), (14, 19), (24, 14), (35, 12), (47, 14), (57, 19), (62, 28), (62, 90)], K)
    p.poly([(12, 90), (12, 30), (17, 21), (26, 17), (36, 15), (46, 17), (54, 21), (59, 30), (59, 90)], B)
    p.poly([(19, 90), (24, 74), (48, 74), (54, 90)], D)
    return p


def shutter():
    """What's down in it until the number's up."""
    p = Pix(54, 64)
    r = random.Random(4)
    for y in range(0, 60, 6):
        p.rect(0, y, 54, 5, M); p.rect(0, y, 54, 1, F); p.rect(0, y + 5, 54, 1, D)
        for _ in range(2): p.rect(r.randint(2, 45), y + 2, r.randint(3, 6), 1, D)
    p.rect(0, 58, 54, 6, K); p.rect(1, 59, 52, 2, L); p.rect(1, 61, 52, 2, F)
    p.rect(19, 60, 16, 4, K); p.rect(20, 60, 14, 2, P)
    # a hoof mark, about shin high
    p.ell(8, 40, 8, 8, D); p.rect(11, 40, 2, 5, M); p.ell(18, 43, 7, 7, D); p.rect(21, 43, 1, 4, M)
    return p


def board_alone():
    p = Pix(62, 40); board(p, 0, 9); return p


def runner():
    """The carpet for the queue. It was red once. It's gone through where people have stood longest."""
    w = 790
    p = Pix(w, 34); r = random.Random(17)
    up = [2 + round(1.3 * math.sin(x * .017) + .8 * math.sin(x * .053 + 1)) for x in range(w)]
    for x in range(w):
        a, b = up[x], up[x] + 28
        p.rect(x, a, 1, b - a, M); p.rect(x, a, 1, 1, D); p.rect(x, b, 1, 2, D); p.rect(x, a + 3, 1, 1, F); p.rect(x, b - 4, 1, 1, F)
        if x % 3: p.rect(x, a + 1, 1, 1, F)
    # a figure in the weave, lost here and there
    x = 14
    while x < w - 20:
        if r.random() < .8: p.art(x, up[x] + 11, ['...ff...', '.ffddff.', 'fdd..ddf', '.ffddff.', '...ff...'], dict(f=F, d=D))
        x += r.choice((22, 25, 29))
    # worn: to the thread, then to the floor
    for cx, wide in ((153, 30), (392, 38), (531, 17), (641, 34)):
        cy = up[cx] + 15 + r.randint(-3, 3)
        for q, col in ((1, '#9a7074'), (.55, S)):
            p.poly([(cx + wide * q * math.cos(t) * (1 + .16 * math.sin(3 * t + cx)), cy + 9 * q * math.sin(t) * (1 + .2 * math.sin(2 * t + cx))) for t in (i * math.tau / 40 for i in range(40))], col)
        for _ in range(5): a = cx + r.randint(-wide, wide); p.line([(a, cy + r.randint(-6, 6)), (a + r.randint(3, 6), cy + r.randint(-6, 6))], F)
    # ends
    for y in range(34):
        n = r.randint(0, 4)
        for x in range(n): p.im.putpixel((x, y), CLEAR); p.im.putpixel((w - 1 - x, y), CLEAR)
    return p


def door9():
    """The last window is a door. The board's over it."""
    p = Pix(72, 90)
    p.poly([(0, 90), (0, 24), (6, 13), (19, 6), (34, 4), (51, 6), (65, 13), (71, 25), (71, 90)], K)
    p.poly([(1, 90), (1, 24), (7, 14), (19, 7), (34, 5), (51, 7), (64, 14), (70, 25), (70, 90)], F); p.line([(3, 24), (8, 15), (20, 9), (34, 7)], L); p.line([(3, 24), (3, 89)], L)
    p.poly([(9, 90), (9, 28), (14, 19), (24, 14), (35, 12), (47, 14), (57, 19), (62, 28), (62, 90)], K)
    p.poly([(12, 90), (12, 30), (17, 21), (26, 17), (36, 15), (46, 17), (54, 21), (59, 30), (59, 90)], B)
    p.poly([(19, 90), (24, 74), (48, 74), (54, 90)], D)
    return p


def shutter():
    """What's down in it until the number's up."""
    p = Pix(54, 64)
    r = random.Random(4)
    for y in range(0, 60, 6):
        p.rect(0, y, 54, 5, M); p.rect(0, y, 54, 1, F); p.rect(0, y + 5, 54, 1, D)
        for _ in range(2): p.rect(r.randint(2, 45), y + 2, r.randint(3, 6), 1, D)
    p.rect(0, 58, 54, 6, K); p.rect(1, 59, 52, 2, L); p.rect(1, 61, 52, 2, F)
    p.rect(19, 60, 16, 4, K); p.rect(20, 60, 14, 2, P)
    # a hoof mark, about shin high
    p.ell(8, 40, 8, 8, D); p.rect(11, 40, 2, 5, M); p.ell(18, 43, 7, 7, D); p.rect(21, 43, 1, 4, M)
    return p


def board_alone():
    p = Pix(62, 40); board(p, 0, 9); return p


def spot():
    """Where to stand, painted on the floor: two feet, a bit too close together."""
    p = Pix(34, 18)
    p.ell(0, 0, 34, 18, D); p.ell(1, 1, 32, 16, S); p.ell(3, 2, 28, 14, '#8f7f8a')
    p.art(9, 5, ['.llll..llll..', 'lllll..lllll.', 'llll....llll.', '.............', '.ll......ll..', '.ll......ll..'], dict(l=SL))
    return p


# ---------------------------------------------------------------- the vaults: everything twice, just in case

def boat(p):
    """For the flood."""
    p.rect(122, 30, 116, 46, B)
    p.poly([(124, 44), (131, 41), (229, 41), (237, 38), (231, 57), (219, 68), (144, 69), (131, 59)], K); p.poly([(127, 46), (229, 44), (234, 42), (229, 56), (218, 66), (145, 67), (133, 58)], F)
    p.poly([(127, 45), (132, 43), (229, 43), (234, 41), (232, 47), (129, 49)], L); p.line([(131, 54), (231, 53)], M); p.line([(136, 60), (225, 60)], M); p.poly([(212, 48), (232, 47), (228, 57), (218, 66), (204, 66)], M)
    p.line([(149, 36), (212, 62)], K, 4); p.line([(149, 36), (212, 62)], L, 2); p.poly([(206, 56), (222, 62), (218, 70), (203, 64)], K); p.poly([(208, 58), (219, 63), (216, 68), (206, 63)], L)
    p.rect(121, 73, 118, 3, F); p.rect(121, 73, 118, 1, L); p.rect(121, 76, 118, 1, K)
    p.line([(145, 7), (145, 42)], K, 3); p.line([(145, 7), (145, 42)], L); p.line([(217, 7), (217, 42)], K, 3); p.line([(217, 7), (217, 42)], L)


def cheese(p):
    """A whole one. It's older than the bank."""
    p.rect(176, 32, 76, 44, B)
    p.poly([(180, 72), (180, 46), (190, 39), (226, 39), (246, 45), (246, 66), (232, 74), (190, 75)], K)
    p.poly([(182, 47), (191, 41), (226, 41), (243, 46), (229, 54), (192, 55)], P); p.poly([(182, 49), (192, 56), (228, 56), (244, 48), (244, 65), (231, 72), (191, 73), (182, 70)], L); p.poly([(228, 56), (244, 48), (244, 65), (231, 72)], F)
    for x, y, a in ((190, 60, 7), (206, 64, 5), (216, 59, 4), (236, 58, 4)): p.ell(x, y, a, a, K); p.ell(x, y + 1, a - 1, a - 1, M)
    p.poly([(205, 41), (226, 41), (216, 55), (203, 55)], M); p.poly([(203, 55), (216, 55), (217, 72), (203, 73)], D)
    p.rect(175, 75, 78, 3, F); p.rect(175, 75, 78, 1, L); p.rect(175, 78, 78, 1, K)


def bear(p):
    """Won at a fair. It was going to be a present."""
    p.rect(116, 8, 78, 66, B)
    p.ell(124, 34, 58, 44, K); p.ell(126, 36, 54, 40, F); p.ell(138, 44, 30, 30, L)
    for x in (128, 164): p.ell(x, 9, 15, 15, K); p.ell(x + 2, 11, 11, 11, F); p.ell(x + 4, 13, 7, 7, L)
    p.ell(127, 12, 52, 36, K); p.ell(129, 14, 48, 32, F); p.ell(141, 27, 24, 18, L); p.rect(150, 29, 6, 4, K); p.line([(153, 33), (153, 37)], K); p.line([(147, 38), (153, 37), (159, 38)], K)
    p.rect(140, 23, 3, 4, K); p.rect(163, 23, 3, 4, K); p.dot(141, 23, P); p.dot(164, 23, P)
    for x in (119, 167): p.ell(x, 58, 24, 19, K); p.ell(x + 2, 60, 20, 15, F); p.ell(x + 6, 63, 11, 9, L)
    p.poly([(139, 45), (153, 50), (167, 45), (167, 54), (153, 52), (139, 54)], K); p.poly([(141, 47), (152, 51), (141, 52)], A); p.poly([(165, 47), (154, 51), (165, 52)], A)
    p.rect(115, 75, 80, 3, F); p.rect(115, 75, 80, 1, L); p.rect(115, 78, 80, 1, K)


def shelfwall(w, seed, big):
    """The back of the vaults: shelves to the ceiling, jars and tins and rolls, a gap where the ladder was."""
    r = random.Random(seed)
    p = Pix(w, 104); p.rect(0, 0, w, 104, D); p.rect(0, 0, w, 3, L); p.rect(0, 3, w, 2, F); p.rect(0, 5, w, 1, K)
    y = 6
    for tall in (21, 24, 20, 27):
        p.rect(0, y, w, tall, B)
        x = r.randint(0, 6)
        while x < w - 14:
            t = r.random(); foot = y + tall
            if t < .3:       # tins, stacked
                for i in range(r.randint(2, 4)):
                    c = r.choice((M, M, F))
                    for j in range(r.randint(1, 2)):
                        if x + 9 < w: p.rect(x, foot - 8 - j * 8, 8, 8, K); p.rect(x + 1, foot - 7 - j * 8, 6, 6, c); p.rect(x + 1, foot - 5 - j * 8, 6, 2, D if c == M else L)
                    x += 8
                x += 3
            elif t < .52:    # jars
                for i in range(r.randint(2, 3)):
                    if x + 10 < w: p.art(x, foot - 13, ['..kkkkk..', '..kffffk.'[:9], '.kkkkkkk.', '.kdddddk.', 'kdfdddmdk', 'kdfdmmddk', 'kmmmmmmdk', 'kmfmmmmmk', 'kmmmmmmmk', 'kmmmmmmmk', 'kmmmmmmdk', '.kmmmmdk.', '..kkkkk..'], PAL)
                    x += 10
                x += r.randint(1, 5)
            elif t < .72:    # a crate on its side, straw coming out
                q = r.randint(20, 27)
                if x + q < w: p.rect(x, foot - 15, q, 15, K); p.rect(x + 1, foot - 14, q - 2, 13, M); p.rect(x + 1, foot - 14, q - 2, 1, F); p.rect(x + 1, foot - 9, q - 2, 1, D); p.rect(x + 1, foot - 5, q - 2, 1, D); p.rect(x + 3, foot - 14, 2, 13, F); p.rect(x + q - 5, foot - 14, 2, 13, D)
                x += q + 2
            elif t < .86:    # rolls of something
                for i in range(3):
                    if x + 9 < w: p.ell(x, foot - 9, 9, 9, K); p.ell(x + 1, foot - 8, 7, 7, F if i != 1 else M); p.rect(x + 3, foot - 6, 3, 3, D)
                    x += 9
                if x < w: p.ell(x - 23, foot - 17, 9, 9, K); p.ell(x - 22, foot - 16, 7, 7, M); p.rect(x - 20, foot - 14, 3, 3, D)
                x += 4
            else: x += r.randint(9, 17)
        p.rect(0, y + tall, w, 1, K); p.rect(0, y + tall - 1, w, 0, K)
        y += tall
        if y < 98: p.rect(0, y, w, 1, L); p.rect(0, y + 1, w, 2, F); p.rect(0, y + 3, w, 1, K); y += 0
    # uprights
    x = r.randint(48, 60)
    while x < w - 10:
        p.rect(x, 6, 6, 98, K); p.rect(x + 1, 6, 4, 97, F); p.rect(x + 1, 6, 1, 97, L); p.rect(x + 4, 6, 1, 97, M)
        x += r.choice((84, 91, 97))
    big(p)
    p.rect(0, 98, w, 6, K); p.rect(0, 98, w, 1, L); p.rect(0, 99, w, 3, F); p.rect(0, 102, w, 1, D)
    return p


def tag(p, x, y, text='999'):
    """How many. It's always how many."""
    p.line([(x + 2, y - 5), (x + 6, y)], K)
    w = len(text) * 8 + 7
    p.poly([(x, y + 4), (x + 4, y), (x + w, y + 1), (x + w, y + 15), (x + 3, y + 15), (x, y + 11)], K); p.poly([(x + 1, y + 5), (x + 4, y + 1), (x + w - 1, y + 2), (x + w - 1, y + 14), (x + 4, y + 14), (x + 1, y + 11)], P)
    p.dot(x + 3, y + 7, K); num(p, text, x + 6, y + 3, D, 2)


def pallet(p, x, w):
    foot = p.h
    p.rect(x, foot - 8, w, 8, K); p.rect(x + 1, foot - 7, w - 2, 2, L); p.rect(x + 1, foot - 5, w - 2, 1, F)
    for i in range(3): p.rect(x + 2 + i * ((w - 13) // 2), foot - 4, 9, 3, M)


def pile(seed, rows, block, label='999', lean=0., loose=(), out=()):
    """A tower of one thing on a pallet. <lean>: how far a row is over the one below; <loose>: what's come off, by where it lies; <out>: what's missing."""
    r = random.Random(seed)
    s, wide = 17, max(n for n, _ in rows) * 17
    top = max(1, round(lean * len(rows)))
    w = max([wide + 34 + top] + [x + 22 for x, _ in loose])
    p = Pix(w, len(rows) * 14 + 26)
    foot, x0 = p.h, 8
    pallet(p, x0 - 5, wide + 12)
    for j, (n, off) in enumerate(rows):
        y = foot - 8 - (j + 1) * 14
        for i in range(n):
            if (j, i) in out: continue
            x = x0 + off + i * s + (j * 5 + i * 3) % 2 + round(lean * j * (1 + j * .12))
            block(p, x, y, r, j == len(rows) - 1 or i >= rows[j + 1][0] + (rows[j + 1][1] - off) // s or (j + 1, i) in out)
    for x, up in loose: block(p, x, foot - 15 - up, r, True)
    tag(p, min(w - 32, wide - 2), foot - 40, label)
    return p


def dirt(p, x, y, r, top):
    p.rect(x, y - 4, 18, 19, K); nib(p, x, y - 4, 18, 19)
    p.rect(x + 1, y - 3, 16, 4, L if top else F); p.rect(x + 1, y + 1, 16, 13, F if r.random() < .6 else M)
    for _ in range(3): a, b = r.randint(2, 11), r.randint(3, 11); p.rect(x + a, y + b, r.randint(2, 4), 2, M if r.random() < .7 else D)
    p.rect(x + 1, y + 13, 16, 1, D)
    if r.random() < .35: p.art(x + 5, y + 4, ['.ll.', 'lddl', '.ll.'], PAL)


def wood(p, x, y, r, top):
    p.rect(x, y, 18, 15, K); p.ell(x + 1, y + 1, 16, 13, F); p.ell(x + 3, y + 2, 12, 10, L); p.ell(x + 5, y + 4, 8, 6, F); p.rect(x + 8, y + 6, 2, 2, D)
    if r.random() < .5: p.line([(x + 9, y + 7), (x + 13, y + 4)], M)


def bar(p, x, y, r, top):
    p.poly([(x, y + 14), (x + 3, y), (x + 15, y), (x + 18, y + 14)], K); p.poly([(x + 2, y + 13), (x + 4, y + 4), (x + 14, y + 4), (x + 16, y + 13)], S); p.poly([(x + 4, y + 3), (x + 4, y + 1), (x + 14, y + 1), (x + 14, y + 3)], SL); p.line([(x + 5, y + 6), (x + 4, y + 11)], SL); p.line([(x + 13, y + 6), (x + 14, y + 12)], SD, 2)


def chairs(p, x, y):
    p.art(x, y, ['.kkkkkkkkk..........', '.kLffffffk..........', '.kkkkkkkkk..........', '.kfk...kfk..........', '.kfk...kfk..........', '.kkkkkkkkkkkkkkkkk..', '.kLLLLLLLLLLLLLLLk..', '.kffffffffffffffmk..', '.kkkkkkkkkkkkkkkkk..', '.kfk..........kmk...', '.kfk..........kmk...', '.kk............kk...'], dict(PAL, L=L))


def chair_pile():
    """Seating for the opening. There wasn't one."""
    p = Pix(66, 112); pallet(p, 2, 50)
    x = 12
    for j in range(9):
        chairs(p, x + (0, 1, 3, 3, 6, 9, 11, 16, 20)[j], 92 - j * 10)
    tag(p, 34, 70)
    return p


def dirt_pile(): return pile(2, [(6, 0), (6, 0), (5, 4), (4, 6), (2, 9)], dirt, loose=((97, 17), (106, 2), (126, 1)), out=((1, 5), (2, 4)))
def neat_pile(): return pile(11, [(5, 0), (5, 1), (5, 0), (5, 2), (5, 0), (3, 1)], dirt, out=((4, 4),))
def wood_pile(): return pile(5, [(5, 0), (5, 1), (4, 9), (3, 17), (2, 26)], wood, lean=3.4)
def rolled_pile(): return pile(8, [(5, 0), (3, 0), (1, 6)], wood, loose=((94, 0), (113, 0), (100, 13)), out=())
def bar_pile(): return pile(7, [(5, 0), (4, 8), (3, 17), (2, 26), (1, 35)], bar, '998', out=((4, 0), (3, 1)))


def strongbox(isopen):
    """The one box in here that's for spending."""
    p = Pix(26, 26)
    p.rect(1, 12, 24, 14, K); p.rect(2, 13, 22, 12, A); p.rect(17, 13, 7, 12, AD); p.rect(2, 13, 22, 1, P); p.rect(5, 13, 2, 12, P); p.rect(19, 13, 2, 12, A)
    if isopen:
        p.poly([(2, 12), (3, 2), (6, 0), (20, 0), (23, 2), (24, 12)], K); p.poly([(4, 11), (5, 3), (7, 1), (19, 1), (21, 3), (22, 11)], AD); p.rect(4, 9, 18, 3, K)
    else:
        p.poly([(1, 13), (1, 8), (5, 4), (21, 4), (25, 8), (25, 13)], K); p.poly([(2, 12), (2, 9), (6, 5), (20, 5), (24, 9), (24, 12)], A); p.line([(5, 6), (19, 6)], P); p.poly([(18, 6), (20, 5), (24, 9), (24, 12), (18, 12)], AD); p.rect(11, 10, 5, 7, K); p.rect(12, 11, 3, 5, P); p.dot(13, 13, K)
    return p


# ---------------------------------------------------------------- the waiting room: it's nice, it's got magazines

def hooks():
    """Hats and coats. They'll be right back."""
    p = Pix(58, 62)
    slab(p, 0, 4, 58, 9, L, F, 2)
    for x in (7, 22, 37, 50): p.rect(x, 13, 3, 4, K); p.rect(x + 1, 13, 1, 3, P)
    p.poly([(2, 18), (8, 15), (15, 18), (19, 45), (13, 48), (7, 47), (0, 49)], K); p.poly([(3, 19), (8, 16), (14, 19), (17, 44), (13, 46), (7, 45), (2, 47)], M); p.poly([(10, 17), (14, 19), (17, 44), (13, 46)], D); p.line([(8, 18), (7, 44)], K)
    p.art(18, 14, ['...kkkkk...', '..kaaaaAk..', '..kaaaaAk..', '..kAAAAAk..', 'kkkkkkkkkkk', 'kaaaaaaaaAk', '.kkkkkkkkk.'], PAL)
    p.poly([(34, 17), (39, 15), (46, 18), (47, 58), (41, 61), (33, 59)], K); p.poly([(35, 18), (39, 16), (45, 19), (45, 57), (41, 59), (35, 58)], F); p.poly([(42, 18), (45, 19), (45, 57), (41, 59)], M); p.line([(39, 19), (39, 57)], M)
    p.line([(50, 16), (49, 26), (52, 33)], K, 3); p.line([(50, 16), (49, 26), (52, 33)], L)
    return p


def hatch(p, x, y):
    """Where somebody will be with you shortly."""
    p.poly([(x, y + 58), (x, y + 8), (x + 5, y + 2), (x + 13, y), (x + 63, y), (x + 71, y + 2), (x + 75, y + 9), (x + 75, y + 58)], K)
    p.poly([(x + 1, y + 58), (x + 1, y + 8), (x + 6, y + 3), (x + 13, y + 1), (x + 63, y + 1), (x + 70, y + 3), (x + 74, y + 9), (x + 74, y + 58)], L); p.rect(x + 5, y + 6, 66, 50, F); p.rect(x + 7, y + 8, 62, 46, K); p.rect(x + 8, y + 9, 60, 44, B)
    # curtain, drawn, a gap in it with nobody there
    for i, w in enumerate((8, 7, 9, 6)):
        a = x + 8 + sum((8, 7, 9, 6)[:i]) - 0
        p.poly([(a, y + 9), (a + w, y + 9), (a + w - 2, y + 51), (a, y + 53)], M if i % 2 else F); p.line([(a + 1, y + 10), (a, y + 50)], L if i % 2 == 0 else F)
    for i, w in enumerate((6, 8, 7)):
        a = x + 45 + sum((6, 8, 7)[:i]) + 2
        p.poly([(a, y + 9), (a + w, y + 9), (a + w, y + 53), (a + 1, y + 51)], F if i % 2 else M); p.line([(a + 1, y + 10), (a + 1, y + 50)], L if i % 2 else F)
    p.rect(x + 8, y + 8, 60, 3, K); p.rect(x + 8, y + 9, 60, 1, L)
    p.rect(x - 5, y + 54, 86, 9, K); p.rect(x - 4, y + 55, 84, 3, L); p.rect(x - 4, y + 58, 84, 4, F)
    p.art(x + 12, y + 45, ['.....kk.....', '....kppk....', '...kkkkkk...', '..kppllffk..', '.kplllllffk.', 'kkkkkkkkkkkk'], PAL)


def lounge():
    """The back wall of the waiting room."""
    p = papered(360, 96, 21, 26)
    # letterboxes, hats
    p.paste(hooks(), 100, 24)
    hatch(p, 172, 27)
    # the chart: a line that never went anywhere
    p.poly([(294, 24), (345, 26), (344, 62), (293, 60)], K); p.poly([(295, 25), (344, 27), (343, 61), (294, 59)], P); p.poly([(299, 30), (340, 31), (339, 53), (298, 52)], L)
    p.line([(302, 33), (302, 50), (337, 51)], D); p.line([(303, 49), (312, 49), (320, 50), (336, 50)], A, 2); p.rect(334, 47, 3, 3, AD)
    p.line([(310, 57), (326, 57)], D); p.line([(296, 23), (319, 14), (343, 25)], K); p.rect(318, 12, 3, 3, K)
    nib(p, 0, 0, 360, 96, 4)
    return p


def turnstile(shut):
    """It clicks, but only when somebody goes through it."""
    p = Pix(48, 34)
    for x in (0, 37):
        slab(p, x, 6, 11, 28, L, F, 3); p.rect(x + 7, 11, 3, 22, M); p.rect(x + 2, 14, 4, 2, D); p.rect(x + 3, 19, 2, 9, M)
    if shut:
        for y, a in ((13, 0), (21, 2)): p.line([(10, y + a), (24, y + 3), (38, y)], K, 4); p.line([(10, y + a), (24, y + 3), (38, y)], L, 2)
        p.ell(20, 12, 9, 17, K); p.ell(21, 13, 7, 15, A); p.rect(24, 16, 2, 9, AD)
    return p


def sofa():
    """It takes you in. It doesn't give you back."""
    p = Pix(126, 52)
    p.poly([(8, 34), (9, 9), (15, 3), (32, 1), (62, 3), (94, 0), (111, 3), (117, 9), (118, 34)], K); p.poly([(10, 34), (11, 10), (16, 5), (32, 3), (62, 5), (94, 2), (110, 5), (115, 10), (116, 34)], M)
    p.line([(13, 11), (17, 7), (33, 5), (61, 7), (94, 4), (109, 7)], F, 2)
    for x, y in ((30, 15), (47, 17), (79, 16), (97, 14)): p.rect(x, y, 2, 2, D); p.line([(x - 5, y - 3), (x, y)], D); p.line([(x + 6, y - 3), (x + 1, y)], D)
    p.line([(63, 7), (62, 31)], D)
    # seats, and the dent
    p.poly([(12, 27), (62, 25), (62, 40), (12, 41)], K); p.poly([(13, 28), (30, 27), (38, 30), (48, 27), (61, 26), (61, 33), (13, 34)], L); p.rect(13, 34, 49, 6, F)
    p.poly([(63, 25), (114, 27), (114, 41), (63, 40)], K); p.poly([(64, 26), (113, 28), (113, 34), (64, 33)], L); p.rect(64, 34, 50, 6, F)
    p.rect(8, 40, 110, 8, K); p.rect(9, 41, 108, 5, D); p.rect(12, 47, 6, 5, K); p.rect(108, 47, 6, 5, K)
    for x, f in ((0, 0), (108, 1)):
        p.poly([(x, 46), (x, 22), (x + 4, 17), (x + 13, 17), (x + 17, 22), (x + 17, 46)], K); p.poly([(x + 1, 45), (x + 1, 23), (x + 5, 18), (x + 12, 18), (x + 16, 23), (x + 16, 45)], F); p.ell(x + 3, 20, 11, 9, L); p.ell(x + 5, 22, 7, 5, F); p.rect(x + 13, 27, 3, 18, M)
    # a cushion, and half a newspaper
    p.poly([(88, 13), (104, 11), (107, 26), (91, 29)], K); p.poly([(90, 14), (103, 13), (105, 25), (92, 27)], A); p.poly([(98, 26), (104, 18), (105, 25)], AD)
    p.poly([(22, 28), (39, 24), (44, 31), (27, 35)], K); p.poly([(24, 28), (38, 25), (42, 31), (27, 34)], P); p.line([(28, 29), (37, 27)], M); p.line([(30, 31), (38, 29)], M)
    return p


def table():
    """Magazines. The newest is about the invention of the door."""
    p = Pix(62, 34)
    p.ell(0, 6, 62, 20, K); p.ell(1, 7, 60, 17, L); p.ell(4, 8, 54, 13, F); p.ell(1, 7, 60, 13, L)
    p.rect(27, 24, 8, 7, K); p.rect(28, 23, 4, 8, F); p.rect(32, 23, 2, 8, M); p.ell(18, 28, 26, 6, K); p.ell(19, 28, 24, 4, F)
    for x, y, c in ((10, 11, P), (13, 8, M), (9, 5, P)): p.poly([(x, y), (x + 17, y - 1), (x + 20, y + 5), (x + 3, y + 7)], K); p.poly([(x + 1, y + 1), (x + 16, y), (x + 18, y + 4), (x + 3, y + 5)], c)
    p.rect(17, 6, 4, 3, D); p.line([(12, 7), (15, 7)], M)
    p.poly([(37, 12), (52, 10), (56, 16), (41, 18)], K); p.poly([(39, 12), (51, 11), (54, 15), (41, 17)], P); p.line([(46, 11), (48, 16)], M)
    return p


def fern():
    """Plastic. It's dying anyway."""
    p = Pix(46, 62)
    p.poly([(13, 42), (34, 42), (32, 61), (15, 61)], K); p.poly([(14, 43), (33, 43), (31, 60), (16, 60)], F); p.poly([(27, 43), (33, 43), (31, 60), (26, 60)], M); p.rect(12, 40, 23, 5, K); p.rect(13, 41, 21, 2, L)
    for pts in ([(23, 40), (16, 22), (6, 14), (1, 20)], [(23, 40), (21, 17), (15, 3), (9, 3)], [(24, 40), (27, 15), (34, 3), (40, 5)], [(24, 40), (32, 23), (41, 18), (45, 27)], [(23, 40), (11, 31), (3, 33), (0, 41)], [(24, 40), (35, 33), (42, 36), (44, 45)]):
        c0 = [(int(x), int(y)) for x, y in curve(pts, 7)]
        p.line(c0, K, 5)
        for x, y in c0[3::2]: p.line([(x - 4, y + 3), (x, y), (x + 4, y + 3)], K, 3)
        p.line(c0, L, 1)
        for x, y in c0[3::2]: p.line([(x - 3, y + 2), (x, y), (x + 3, y + 2)], L if x < 24 else F)
    return p


# ---------------------------------------------------------------- the last door, and what's behind it

def drums():
    """The wall with the lock in it. The four holes are where the game puts the numbers."""
    p = Pix(370, 112)
    r = random.Random(12)
    # plates, bolted on over each other
    p.rect(0, 0, 370, 112, D)
    x = 0
    for w in (47, 38, 61, 52, 58, 41, 46, 27):
        p.rect(x, 0, w, 112, r.choice((D, E, E))); p.rect(x, 0, 1, 112, B); p.rect(x + 1, 0, 1, 110, M)
        for y in range(9, 100, 23): p.rect(x + 4, y + r.randint(0, 2), 2, 2, F); p.rect(x + w - 6, y + r.randint(0, 2), 2, 2, F)
        x += w
    p.rect(0, 0, 370, 3, L); p.rect(0, 3, 370, 3, F); p.rect(0, 6, 370, 1, K); p.rect(0, 104, 370, 8, M); p.rect(0, 104, 370, 1, F); p.rect(0, 111, 370, 1, K)
    # the housing
    p.poly([(26, 104), (26, 30), (33, 22), (201, 22), (208, 30), (208, 104)], K); p.poly([(27, 104), (27, 30), (34, 23), (200, 23), (207, 30), (207, 104)], F); p.poly([(29, 32), (36, 25), (198, 25), (201, 28), (38, 28), (32, 34), (32, 103), (29, 103)], L); p.rect(27, 98, 181, 6, M); p.rect(203, 32, 4, 70, M)
    for i in range(4):
        x = 38 + i * 41
        p.rect(x, 44, 37, 50, K); p.rect(x + 1, 45, 35, 48, SD); nib(p, x, 44, 37, 50, 2)
    # over each, what it's counting: a little chest, open, and nothing in it. The third has had time for a web
    for i in range(4):
        x, y = 42 + i * 41, 10 + (0, 1, 0, 2)[i]
        p.poly([(x + 1, y + 13), (x + 2, y + 3), (x + 6, y), (x + 22, y), (x + 26, y + 3), (x + 27, y + 13)], K); p.poly([(x + 3, y + 12), (x + 4, y + 4), (x + 7, y + 1), (x + 21, y + 1), (x + 24, y + 4), (x + 25, y + 12)], A); p.poly([(x + 6, y + 12), (x + 7, y + 5), (x + 21, y + 5), (x + 22, y + 12)], AD)
        p.poly([(x + 1, y + 13), (x + 27, y + 13), (x + 28, y + 20), (x, y + 20)], K)
        p.rect(x, y + 19, 29, 11, K); p.rect(x + 1, y + 20, 27, 9, A); p.rect(x + 21, y + 20, 7, 9, AD); p.rect(x + 1, y + 20, 27, 1, P); p.rect(x + 12, y + 19, 5, 6, K); p.rect(x + 13, y + 20, 3, 4, P)
        if i == 2:
            for t in (3, 10, 17, 25): p.line([(x + 25, y + 13), (x + t, y + 19)], P)
            p.line([(x + 14, y + 14), (x + 17, y + 18)], P); p.line([(x + 20, y + 14), (x + 21, y + 18)], P)
    # the way through
    p.poly([(238, 112), (238, 41), (244, 33), (286, 33), (292, 41), (292, 112)], K); p.poly([(239, 112), (239, 41), (245, 34), (285, 34), (291, 41), (291, 112)], S); p.line([(241, 110), (241, 42), (246, 36), (284, 36)], SL); p.rect(287, 44, 3, 68, SD)
    p.poly([(246, 112), (246, 46), (250, 41), (280, 41), (284, 46), (284, 112)], K); p.poly([(251, 112), (255, 98), (275, 98), (280, 112)], B)
    nib(p, 0, 0, 370, 112, 3)
    return p


def bolts():
    """Shut."""
    p = Pix(38, 70)
    p.poly([(0, 70), (0, 5), (4, 0), (34, 0), (38, 5), (38, 70)], M); p.line([(1, 69), (1, 6), (5, 1), (33, 1)], F); p.rect(34, 8, 3, 62, D)
    for y in (12, 33, 54): p.rect(0, y, 38, 9, K); p.rect(0, y + 1, 38, 3, SL); p.rect(0, y + 4, 38, 3, S); p.rect(16, y - 1, 7, 11, K); p.rect(17, y, 5, 9, L); p.rect(18, y + 3, 3, 3, D)
    return p


def apse():
    """The grand vault. Every box there is, and every one of them open."""
    p = Pix(400, 150)
    r = random.Random(31)
    ax, ay = 200, 150
    def arch(d):
        return [(ax + (200 - d) * math.copysign(abs(math.cos(t)) ** .8, math.cos(t)), ay - (148 - d) * math.sin(t) ** .75) for t in (i * math.pi / 90 for i in range(91))]
    p.poly(arch(0), K); p.poly(arch(1.5), M); p.line([(int(x), int(y)) for x, y in arch(4)[22:84]], F, 2); p.poly(arch(11), D)
    # boxes: they lean in as the wall comes round
    cols = 25
    for i in range(cols):
        t0, t1 = -1 + 2 * i / cols, -1 + 2 * (i + 1) / cols
        x0, x1 = 200 + 182 * math.sin(t0 * 1.36) / math.sin(1.36), 200 + 182 * math.sin(t1 * 1.36) / math.sin(1.36)
        def top(x): return 150 - 130 * (max(0, 1 - ((x - 200) / 200) ** 2)) ** .5
        a, b = top(x0) + 9, top(x1) + 9
        n = 9 if abs(t0 + t1) < 1.3 else 7
        for j in range(n):
            y0a, y1a = a + (143 - a) * j / n, a + (143 - a) * (j + 1) / n
            y0b, y1b = b + (143 - b) * j / n, b + (143 - b) * (j + 1) / n
            if x1 - x0 < 4: continue
            q = r.random()
            hole = [(x0 + 1, y0a + 1), (x1 - 1, y0b + 1), (x1 - 1, y1b - 1), (x0 + 1, y1a - 1)]
            p.poly(hole, K if q < .8 else B); p.line([(x0 + 1, y1a - 1), (x1 - 1, y1b - 1)], F)
            if q < .62 and x1 - x0 > 7:      # its door, hanging
                d = (x1 - x0) * r.uniform(.25, .5) * (1 if t0 < 0 else -1); xa, ya, yb = (x0, y0a, y1a) if t0 < 0 else (x1, y0b, y1b)
                p.poly([(xa, ya + 1), (xa + d, ya + 3), (xa + d, yb + 2), (xa, yb - 1)], L if r.random() < .3 else F); p.line([(xa + d, ya + 3), (xa + d, yb + 2)], D)
    # the way out the back
    p.poly([(174, 150), (174, 98), (181, 89), (219, 89), (226, 98), (226, 150)], K); p.poly([(175, 150), (175, 98), (182, 90), (218, 90), (225, 98), (225, 150)], S); p.line([(177, 149), (177, 99), (183, 92), (217, 92)], SL)
    p.poly([(180, 150), (180, 102), (185, 96), (215, 96), (220, 102), (220, 150)], K); p.poly([(184, 150), (189, 134), (211, 134), (216, 150)], B)
    # and all the way at the top, what they've got
    p.poly([(158, 30), (242, 30), (239, 52), (161, 52)], K); p.poly([(159, 31), (241, 31), (238, 51), (162, 51)], L); p.rect(166, 35, 68, 13, K)
    num(p, '0000', 186, 37, A, 2)
    p.rect(0, 143, 400, 7, K); p.rect(3, 144, 394, 2, L); p.rect(3, 146, 394, 3, F)
    return p


def dropped():
    """One. It's not his."""
    p = Pix(9, 6); p.ell(0, 0, 9, 6, K); p.ell(1, 1, 7, 4, A); p.rect(3, 1, 3, 1, P)
    return p


def chair():
    """The manager's. Somebody has worn it down on one side only."""
    p = Pix(56, 66)
    p.poly([(9, 48), (8, 12), (13, 4), (27, 0), (43, 4), (48, 12), (47, 48)], K); p.poly([(11, 47), (10, 13), (15, 6), (27, 2), (41, 6), (46, 13), (45, 47)], F); p.poly([(15, 45), (15, 15), (19, 10), (28, 7), (37, 10), (41, 15), (41, 45)], A); p.poly([(33, 9), (37, 10), (41, 15), (41, 45), (31, 45), (36, 28)], AD); p.line([(12, 14), (16, 8), (27, 4)], L, 2)
    for x, y in ((22, 17), (33, 18), (27, 27)): p.rect(x, y, 2, 2, AD)
    p.poly([(7, 44), (49, 41), (50, 53), (7, 54)], K); p.poly([(9, 45), (48, 43), (48, 48), (9, 50)], A); p.rect(9, 50, 39, 3, AD)
    for x in (1, 45): p.poly([(x, 56), (x, 33), (x + 4, 30), (x + 9, 33), (x + 9, 56)], K); p.poly([(x + 1, 55), (x + 1, 34), (x + 4, 31), (x + 8, 34), (x + 8, 55)], F); p.rect(x + 1, 34, 3, 20, L)
    p.rect(2, 55, 7, 11, K); p.rect(46, 55, 7, 11, K); p.rect(4, 55, 3, 9, F); p.rect(48, 55, 3, 9, F)
    return p


THINGS = dict(lobby=dict(Counter=counter, Machine=machine, Rope=rope, Plant=plant, Seat=bench), vaults=dict(Dirt=dirt_pile, Neat=neat_pile, Wood=wood_pile, Rolled=rolled_pile, Bars=bar_pile, Chairs=chair_pile),
              waiting=dict(Sofa=sofa, Table=table, Fern=fern), last=dict(Chair=chair))
FLAT = dict(lobby=dict(Lobby=lobby, Coin=coin, Barrier=barrier),
            hall=dict(Wall0=lambda: stretch(11), Wall1=lambda: stretch(12), Runner=runner, Door=door9, Shutter=shutter, Board=board_alone, **{f'Window{n}': lambda n=n, k=k: window(n, k) for n, k in ((2, 1), (3, 2), (4, 1), (5, 3), (6, 1), (7, 4), (8, 1))}),
            vaults=dict(Shelves0=lambda: shelfwall(300, 3, boat), Shelves1=lambda: shelfwall(300, 9, cheese), Shelves2=lambda: shelfwall(300, 14, bear), Chest0=lambda: strongbox(False), Chest1=lambda: strongbox(True)), waiting=dict(Lounge=lounge, Board0=board_alone, Stile0=lambda: turnstile(False), Stile1=lambda: turnstile(True)),
            last=dict(Drums=drums, Bolts=bolts, Apse=apse, Dropped=dropped))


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
    for area, things in THINGS.items():
        hue(area)
        for name, f in things.items():
            p = f(); two = Pix(p.w * 2, p.h); two.paste(p); two.paste(ghost(p), p.w); done[name] = two
    for area, things in FLAT.items():
        hue(area)
        for name, f in things.items():
            done[name] = f()
    hue('lobby')
    return done


if __name__ == '__main__':
    os.makedirs(OUT, exist_ok=True)
    for name, p in make().items():
        n = len(colours(p.im))
        assert n <= 15, f'{name}: {n} colours'
        p.im.resize((p.w * 2, p.h * 2), 0).save(f'{OUT}/{name}.png')

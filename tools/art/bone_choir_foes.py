"""
Bone Choir's people. Each is one of the Dungeon's own, and what they do in the choir has grown into their shape.
A pixel here is a map pixel. Flat colours, one hard shadow to a shape, and the detail is in what they wear.
"""
import os, sys
from darkart import *

OUT = os.path.join(os.path.dirname(os.path.abspath(__file__)), '..', '..', 'DarkWorld', 'Foes', 'BoneChoir')
K = INK
B, b = '#f6e8c4', '#b48c7c'      # bone
O, o = '#ec7c3c', '#94344a'      # the tenor's coat
S, s = '#a4b0dc', '#545c94'      # helmet
G = '#ffcc58'                    # brass
W, w = '#2c7468', '#183c48'      # piano: green lacquer
I, i = '#fff6dc', '#b4a4b8'      # keys
R, r = '#e8345c', '#84204c'      # velvet, roses
C, c_ = '#3c84f4', '#263c9c'     # the book's covers
P, q_ = '#fff8ea', '#a8b8ec'     # pages
H, h = '#5a4894', '#30245c'      # her bob
N, n_ = '#dcd8fa', '#8078c0'     # the maestro's mane
A, a = '#4a62b8', '#28346c'      # his tails
L, l_ = '#ece0fc', '#a48ccc'     # a paler skull
F, f_, E = '#a450f4', '#5a22a4', '#dcacff'  # her fire
PAL = dict(k=K, B=B, b=b, O=O, o=o, S=S, s=s, G=G, W=W, w=w, I=I, i=i, R=R, r=r, C=C, c=c_, P=P, q=q_, H=H, h=h, N=N, n=n_, A=A, a=a, L=L, l=l_, F=F, f=f_, E=E)


class Room(Pix):
    """A canvas with a margin, so a hand can go left of nothing. It's cut to size at the end."""
    X, Y = 46, 36

    def __init__(self, w=170, h=160):
        super().__init__(w, h)

    def rect(self, x, y, w, h, col): super().rect(x + self.X, y + self.Y, w, h, col)
    def dot(self, x, y, col): super().dot(round(x) + self.X, round(y) + self.Y, col)
    def poly(self, pts, col): super().poly([(x + self.X, y + self.Y) for x, y in pts], col)
    def line(self, pts, col, width=1): super().line([(x + self.X, y + self.Y) for x, y in pts], col, width)


def piece(p, pts, col, on=(), line=K, smooth=True, soft=None):
    """
    A flat shape with a line round it. <on>: (points, colour) drawn on it, kept inside; ('l', points, colour) for a line.
    <soft>: the two tones of a cloth. Where the shape lies on that, its line is only a fold, so that a sleeve grows out of a
    shoulder. The dark line is for the outside of somebody.
    """
    m = Room()
    m.poly(curve(pts + [pts[0]], 8) if smooth else pts, col)
    mask = m.im.getchannel('A')
    for it in on:
        t = Room()
        if it[0] == 'l':
            t.line(curve(it[1], 6), it[2])
        else:
            t.poly(it[0], it[1])
        m.im.paste(t.im, (0, 0), Image.composite(t.im.getchannel('A'), Image.new('L', t.im.size, 0), mask))
    if line:
        shape = m.im.copy().load()
        m.outline(line)
        if soft:
            cloth = {c(soft[0]), c(soft[1])}
            for y in range(m.h):
                for x in range(m.w):
                    if m.im.getpixel((x, y))[3] and not shape[x, y][3] and p.im.getpixel((x, y)) in cloth:
                        m.im.putpixel((x, y), p.im.getpixel((x, y)) if p.im.getpixel((x, y)) == c(soft[1]) else c(soft[1]) if (x + y) % 5 else c(soft[0]))
    p.im.alpha_composite(m.im)


def art(p, x, y, rows):
    p.art(x, y, rows, PAL)


def mirror(rows):
    wide = max(map(len, rows))
    return [row.ljust(wide, '.')[::-1] for row in rows]


def bones(p, x0, y0, x1, y1, col=(B, b)):
    """A long bone: a thin shaft and two knobs at each end."""
    m = Room()
    m.line([(x0, y0), (x1, y1)], col[0]); m.line([(x0 + 1, y0), (x1 + 1, y1)], col[1])
    for x, y in ((x0, y0), (x1, y1)):
        m.rect(x - 1, y - 1, 4, 3, col[0]); m.dot(x + 2, y + 1, col[1]); m.dot(x + 1, y + 1, col[1])
    m.outline(K)
    p.im.alpha_composite(m.im)


OPEN = ['...kk.kk....',
        '.kkBkkBkkk..',
        'kBkBbkBkBk..',
        'kBbkBkBkBk..',
        '.kBkBbBkBkkk',
        '.kbBBBBBbkBk',
        '..kBBbBBBBbk',
        '..kBBBbBBbk.',
        '...kbBBBbk..',
        '....kkkkk...']


# ------------------------------------------------------------------ Angry Bones, the tenor: four hundred years of deep
# breaths. All of him has gone to chest, and what was left over is legs
HELMET = [
    '.........kkkkkkk......',
    '......kkkSSSSSSSkk....',
    '....kkSSSSkSSSSssSk...',
    '...kBBkkSSSkSSSsssSk..',
    '..kBBBBBkkSSkSSSsssk..',
    '..kBBBBBBBkSSkSSssssk.',
    '.kBkkkBkkkkkSSksGssk..',
    '.kBkGkBkGkkBkSSkssssk.',
    '.kBkkkBkkkkBbkSSkssk..',
    '.kBBkBBBkkBBbbkSSkssk.',
    '..kBkkBBBBBbkbbkSSkk..',
    '..kBBBBBBBBbkkbbkkk...']
CALM_JAW = [
    '.kBkBkBkBkBBbkbk......',
    '.kbkbkbkbkkkbbbk......',
    '..kkkkkkkkkkkbbk......',
    '...kRRRkkkkkbbk.......',
    '..kBkBkBkBkBbbk.......',
    '..kBBBBBBBBbbk........',
    '...kkbbbbbbkk.........',
    '.....kkkkkk...........']
LOUD_JAW = [
    '.kBkBkBkBkBBbkbk......',
    '.kbkbkbkbkkkbbbk......',
    '..kkkkkkkkkkkbbk......',
    '..kkkkkkkkkkkbbk......',
    '.kkkkkRRkkkkkbbk......',
    'kBkkkRRRRkkkbbk.......',
    'kBkBkBrRkkkBbbk.......',
    '.kBBkBkBkBBbbk........',
    '..kbBBBBBBbbk.........',
    '...kkbbbbbkk..........',
    '.....kkkkk............']


def barrel(p, cx, cy, rx, ry, y0):
    """His ribs: a rounded cage, each rib a little longer than it was."""
    m = Room()
    m.poly(curve([(cx - rx, cy), (cx - rx * .8, cy - ry * .75), (cx, cy - ry), (cx + rx * .8, cy - ry * .7), (cx + rx, cy), (cx + rx * .7, cy + ry * .8), (cx, cy + ry), (cx - rx * .7, cy + ry * .75), (cx - rx, cy)], 8), K)
    mask = m.im.copy()
    for y in range(-ry, ry + 3):
        for x in range(-rx - 1, rx + 1):
            if not mask.getpixel((round(cx + x) + m.X, round(cy + y) + m.Y))[3]:
                continue
            t = x / rx
            # down off the breastbone, and up again round his side
            k = (y + ry + (2.6 * (t + .45) ** 2 - .5) * 2.2) % 5
            col = B if k < 2 else b if k < 3 else K
            if col == B and t > .45:
                col = b
            m.dot(cx + x, cy + y, col)
    # breastbone
    x = cx - rx * .45
    for y in range(-ry + 4, ry - 9):
        m.dot(x - 1 + (y % 5 == 0), cy + y, K); m.dot(x, cy + y, B); m.dot(x + 1, cy + y, B if y % 5 else b); m.dot(x + 2, cy + y, b); m.dot(x + 3, cy + y, K)
    m.outline(K)
    p.im.alpha_composite(m.im)


CUFF = ['.kkkkkk.', 'kGGOGGok', 'kOOOOook']
EPAULETTE = ['..GGGG...', '.GGGGGGG.', 'GGoGGGoGG', '.GoGoGoG.', '.o.G.G.o.']


def tibias(loud, u):
    p = Room()
    big = 2 if loud else 0
    # legs, far too thin for this, and good shoes
    bones(p, 24, 47, 21, 54); bones(p, 21, 54, 24, 62)
    bones(p, 34, 46, 37, 54); bones(p, 37, 54, 33, 62)
    for x in (13, 24):
        art(p, x, 62, ['.......kkkk...', '...kkkkOOok...', '.kkOOGGOOook..', 'kOOOOGGoooook.', 'kkkkkkkkkkkokk', '.........kkkk.'])
    y = u
    # tails of his coat, blowing back
    piece(p, [(34, 36 + y), (43, 37 + y), (49, 45 + y), (57, 53 - big + y), (50, 53 + y), (51, 58 + y), (43, 53 + y), (39, 57 + y), (32, 48 + y)], O, [
        ([(40, 43 + y), (57, 54 - big + y), (50, 53 + y), (52, 59 + y), (43, 53 + y), (38, 45 + y)], o), ('l', [(38, 41 + y), (42, 47 + y), (45, 51 + y)], K), ('l', [(44, 39 + y), (47, 45 + y)], o)])
    # the far arm: out from behind his collar, and up to the back row
    if loud:
        far, wrist = [(20, 18 + y), (12, 19 + y), (7, 23 + y), (5, 15 + y), (0, 16 + y), (0, 26 + y), (5, 32 + y), (14, 31 + y), (20, 28 + y)], (1, 9 + y)
    else:
        far, wrist = [(20, 18 + y), (12, 19 + y), (5, 23 + y), (2, 16 + y), (-3, 18 + y), (-1, 27 + y), (5, 32 + y), (14, 31 + y), (20, 28 + y)], (-2, 11 + y)
    piece(p, far, O, [([(20, 25 + y), (12, 26 + y), (5, 28 + y), (far[4][0] + 1, 20 + y), (far[4][0] - 2, 20 + y), (-3, 28 + y), (5, 34 + y), (20, 32 + y)], o), ('l', [(far[2][0] - 1, far[2][1]), (far[2][0] - 2, far[2][1] + 3)], K)])
    bones(p, wrist[0] - 1, wrist[1] - 1, wrist[0], wrist[1] + 5)
    art(p, wrist[0] - 4, wrist[1] + 3, CUFF)
    art(p, wrist[0] - 7, wrist[1] - 10, OPEN)
    # chest
    barrel(p, 24, 34 + y, 14 + big, 15, 0)
    # the coat: it hasn't met in the middle for years
    piece(p, [(21, 18 + y), (14, 19 + y), (9 - big, 25 + y), (7 - big, 33 + y), (11 - big, 30 + y), (15, 24 + y)], O, [([(21, 19 + y), (15, 24 + y), (11 - big, 31 + y), (12, 25 + y)], o)], soft=(O, o))
    piece(p, [(27, 18 + y), (34, 17 + y), (41, 21 + y), (44, 29 + y), (43, 39 + y), (39, 47 + y), (33, 51 + y), (28, 52 + y), (31, 44 + y), (32, 34 + y), (30, 24 + y)], O, [
        ([(41, 24 + y), (45, 31 + y), (44, 41 + y), (39, 49 + y), (33, 53 + y), (36, 45 + y), (39, 36 + y)], o),
        ([(27, 18 + y), (31, 18 + y), (35, 27 + y), (34, 33 + y), (30, 25 + y)], o), ('l', [(31, 19 + y), (35, 27 + y), (33, 33 + y)], K), ('l', [(34, 46 + y), (40, 43 + y)], K)])
    for k, x in enumerate((35, 35, 34)):
        p.dot(x, 36 + k * 4 + y, G); p.dot(x, 37 + k * 4 + y, o)
    # ruff: two rows, and it's been through the wash
    art(p, 15, 14 + y, ['...kkk.kkkk.kkk.....', '.kkSSkkSSSkkSSskk...', 'kSSskSSskSSskSssSk..', 'kSkSSkSSskSSkSSsskk.', '.kSSskSSkSSSskSskk..', '..kkk.kk.kkk.kkk....'])
    # head tipped back to reach the gallery
    art(p, 13 - big // 2, -4 + y - big, HELMET)
    art(p, 13 - big // 2, 8 + y - big, LOUD_JAW if loud else CALM_JAW)
    # the near arm: shoulder at the collar, elbow well out behind
    if loud:
        piece(p, [(33, 18 + y), (40, 19 + y), (46, 24 + y), (51, 23 + y), (53, 13 + y), (59, 14 + y), (59, 26 + y), (54, 32 + y), (45, 32 + y), (36, 28 + y)], O, [
            ([(36, 26 + y), (46, 29 + y), (54, 27 + y), (57, 15 + y), (61, 15 + y), (60, 28 + y), (54, 34 + y), (44, 34 + y)], o), ('l', [(50, 23 + y), (53, 26 + y)], K)], soft=(O, o))
        bones(p, 56, 6 + y, 55, 12 + y)
        art(p, 52, 11 + y, CUFF)
        art(p, 51, -3 + y, mirror(OPEN))
    else:
        # and in that hand, the music. He's never looked at it
        piece(p, [(5, 27 + y), (16, 24 + y), (19, 27 + y), (21, 41 + y), (17, 43 + y), (8, 44 + y)], R, [([(15, 24 + y), (22, 26 + y), (23, 44 + y), (17, 44 + y)], r), ('l', [(16, 25 + y), (18, 43 + y)], K)], smooth=False)
        art(p, 8, 29 + y, ['.GGG.', 'G.G.G', 'G.GG.', '.GG..', '.G.G.', '..G..'])
        p.line([(6, 45 + y), (17, 44 + y)], B); p.line([(7, 46 + y), (18, 45 + y)], K)
        piece(p, [(33, 18 + y), (40, 19 + y), (46, 27 + y), (50, 37 + y), (45, 42 + y), (34, 43 + y), (24, 42 + y), (24, 36 + y), (38, 36 + y), (40, 33 + y), (36, 27 + y)], O, [
            ([(42, 22 + y), (47, 28 + y), (52, 38 + y), (46, 44 + y), (23, 44 + y), (24, 40 + y), (43, 38 + y), (44, 32 + y)], o), ('l', [(38, 36 + y), (42, 34 + y)], K)], soft=(O, o))
        art(p, 22, 35 + y, ['kkk', 'kGO', 'kGO', 'kOO', 'kGo', 'kGo', 'kkk'])
        art(p, 13, 34 + y, ['....kkkkk.', '.kkkBBBBbk', 'kBBkkBBBBb', '.kkkBBBbBb', 'kBBkkBBBBb', '.kkkBBBbbk', '..kBBbbbk.', '...kkkkk..'])
    art(p, 34, 18 + y, EPAULETTE)
    return p


# ------------------------------------------------------------------ the piano: a fencing master with a back like a wall.
# His head is the piano, in green lacquer: candle holders for eyes, the music stand for a frown, and the keys for a mouth
GRIP = ['...kkkkk.', '.kkIIIIik', 'kIIkIIIik', 'kkkIIIiik', 'kIIkIIiik', 'kkkIIiik.', '.kIIkiik.', '..kkkkk..']
SHOE = ['.......kkkkkk.', '..kkkkkGGGGGk.', '.kGGGGGGGkGWk.', 'kGGGWWWWWkWWk.', 'kkkkkkkkkkkkk.']
KEYS = ['..kkkkkkkkkkkkkkkkkkkkkk', '.kIkkIkkIIkkIkkIkkIIkkIk', '.kIkkIkkIIkkIkkIkkIIkkIk', 'kIIkkIkkIIkkIkkIkkIIkkIk', 'kIIkIIkIIkIIkIIkIIkIIkik', 'kIIkIIkIIkIIkIIkIIkIIkik', 'kiikiikiikiikiikiikiikik', 'kkkkkkkkkkkkkkkkkkkkkkkk']


def upright(angry, u):
    p = Room()
    y = u
    # legs, in good hose
    if angry:
        # the back one's nearer, and straight; the front one takes the lunge
        piece(p, [(20, 55), (28, 54), (27, 60), (20, 63), (17, 70), (12, 70), (12, 60)], I, [([(28, 58), (20, 62), (18, 71), (15, 71), (16, 62), (22, 57)], i)])
        art(p, 3, 69, SHOE)
        piece(p, [(29, 54), (38, 53), (45, 60), (55, 68), (51, 71), (42, 66), (32, 61)], I, [([(38, 57), (47, 64), (56, 69), (51, 73), (42, 67), (31, 62)], i)])
        art(p, 47, 69, ['..kkkkkk......', '.kGGGGGGkkkk..', '.kGWkGGGGGGGk.', '.kWWkWWWWWWWGk', '.kkkkkkkkkkkkk'])
    else:
        for x in (20, 29):
            piece(p, [(x, 55), (x + 7, 55), (x + 7, 62), (x + 5, 71), (x + 1, 71), (x, 62)], I, [([(x + 5, 54), (x + 9, 54), (x + 8, 62), (x + 6, 72), (x + 3, 72), (x + 5, 63)], i), ('l', [(x + 3, 58), (x + 2, 66)], G)])
            art(p, x - 7, 69, SHOE)
    # tails
    k = -5 if angry else 0
    piece(p, [(32, 48 + y), (41, 49 + y), (47, 57 + k + y), (56, 61 + k * 2 + y) if angry else (48, 65), (47, 63 + k + y) if angry else (43, 63), (44, 68 + k) if angry else (41, 67), (37, 60), (31, 58)], R, [
        ([(38, 50 + y), (43, 56 + k // 2 + y), (57, 61 + k * 2 + y) if angry else (50, 66), (44, 70 + k), (35, 61)], r), ('l', [(38, 52 + y), (42, 58 + k // 2), (44, 63 + k)], K)])
    # the far arm: the one with the tuning fork. It comes out under his chin
    if angry:
        art(p, -26, 28 + y, ['.kkkkkkkkkkk.....', 'kIIIIIIIIIIIk....', '.kkkkkkkkkkIik...', '..........kIikkkk', '..........kIIGGGG', '..........kIikkkk', '.kkkkkkkkkkiik...', 'kiiiiiiiiiiik....', '.kkkkkkkkkkk.....'])
        piece(p, [(24, 41 + y), (17, 42 + y), (9, 45 + y), (2, 36 + y), (-3, 32 + y), (-5, 37 + y), (0, 44 + y), (7, 52 + y), (15, 52 + y), (24, 50 + y)], R, [([(24, 47 + y), (14, 48 + y), (7, 48 + y), (-1, 39 + y), (-6, 36 + y), (0, 46 + y), (7, 54 + y), (24, 53 + y)], r), ('l', [(9, 45 + y), (9, 48 + y)], K)])
        art(p, -7, 31 + y, ['...kkkk', '.kkIIkI', 'kIIkIIk', 'kIkIIkk', 'kIIkIk.', 'kikIik.', '.kkkk..'])
        art(p, -13, 28 + y, GRIP)
    else:
        art(p, -13, 6 + y, ['.k.....k.', 'kIk...kIk'] + ['kIk...kik'] * 14 + ['kIIk.kiik', '.kIIkiik.', '..kIIik..'] + ['...kGk...'] * 16 + ['....k....'])
        piece(p, [(24, 41 + y), (17, 43 + y), (9, 47 + y), (-2, 41 + y), (-5, 46 + y), (2, 52 + y), (9, 54 + y), (18, 52 + y), (24, 50 + y)], R, [([(24, 48 + y), (16, 49 + y), (8, 50 + y), (-4, 45 + y), (-6, 47 + y), (3, 55 + y), (12, 56 + y), (24, 53 + y)], r), ('l', [(10, 47 + y), (10, 50 + y)], K)])
        art(p, -7, 39 + y, ['..kkk..', '.kIIIkk', 'kIkIIIk', 'kIIkIik', '.kIikk.', '..kk...'])
        art(p, -14, 35 + y, GRIP)
    # the coat: felt, buttoned up to where a neck would be, and not a crease in the back
    piece(p, [(20, 38 + y), (30, 36 + y), (39, 38 + y), (42, 43 + y), (41, 50 + y), (40, 58), (35, 60), (27, 58), (20, 60), (18, 52 + y), (17, 44 + y)], R, [
        ([(36, 36 + y), (44, 42 + y), (42, 60), (34, 62), (36, 50 + y)], r), ([(16, 36 + y), (40, 36 + y), (38, 40 + y), (18, 41 + y)], r), ('l', [(25, 41 + y), (24, 50 + y), (26, 59)], K), ('l', [(18, 53 + y), (28, 55 + y), (40, 53 + y)], r)], soft=(R, r))
    for v in (45, 49, 53):
        p.dot(21, v + y, G); p.dot(28, v + y, G); p.rect(22, v + y, 6, 1, G if v == 49 else r)
    # jabot
    art(p, 18, 37 + y, ['kkkkkkkkkkkk', 'kIIkIIkIIIik', '.kIiIIiIIik.', '..kIiIIiik..', '...kIikik...', '....kIik....', '.....kk.....'])
    # head: the top half of an upright piano. The side of it, then the front, with a line of gold let in
    j = 5 if angry else 0
    t = y - j
    piece(p, [(14, 7 + t), (36, 5 + t), (43, 6 + t), (43, 37 + y), (36, 39 + y), (14, 39 + y)], W, [
        ([(36, 4 + t), (45, 4 + t), (45, 41 + y), (36, 41 + y)], w), ([(13, 7 + t), (36, 5 + t), (36, 10 + t), (13, 11 + t)], w), ('l', [(36, 6 + t), (36, 41 + y)], K), ('l', [(40, 11 + t), (40, 20 + t), (40, 29 + t)], W)], smooth=False)
    p.line([(33, 12 + t), (33, 23 + t)], G); p.line([(27, 12 + t), (33, 12 + t)], G); p.dot(32, 13 + t, G); p.dot(31, 22 + t, w)
    # the music stand, for a brow, and two candle holders to look at you with
    lamp = ['..GGG..', '.GkkkG.', 'GkkIkkG', 'GkIIIkG', 'GkkIkkG', '.GkkkG.', '..GGG..'] if not angry else ['..GGG..', '.GkkRG.', 'GkRkRkG', 'GkRRIkG', 'GkRIIRG', '.GkRRG.', '..GGG..']
    for x in (13, 23):
        art(p, x, 14 + t, lamp); art(p, x + 2, 21 + t, ['kGk', '.G.'])
    if angry:
        piece(p, [(9, 9 + t), (20, 15 + t), (31, 10 + t), (31, 14 + t), (20, 19 + t), (9, 13 + t)], w, [('l', [(10, 10 + t), (20, 16 + t), (31, 11 + t)], G)], smooth=False)
    else:
        piece(p, [(9, 11 + t), (31, 10 + t), (32, 13 + t), (31, 15 + t), (9, 16 + t), (8, 14 + t)], w, [('l', [(9, 12 + t), (31, 11 + t)], G)], smooth=False)
        art(p, 17, 12 + t, ['G.GG.G', '.G..G.'])
    if angry:
        # the works: strings, and hammers all coming down at once
        p.rect(3, 31 + t, 33, 13, K)
        for n, x in enumerate(range(6, 35, 4)):
            p.rect(x, 32 + t, 1, 10, G if n % 3 else i)
            p.rect(x - 1, 34 + t + n * 5 % 4, 3, 3, R); p.rect(x - 1, 36 + t + n * 5 % 4, 3, 1, r)
        art(p, 3, 34 + y, ['.k.kk.kk.kk.kk.kk.kk.kk.', 'kIkIIkIIkIIkIIkIIkIIkIIk', 'kIkIIkIIkIIkIIkIIkIIkIik', 'kikiikiikiikiikiikiikiik', 'kkkkkkkkkkkkkkkkkkkkkkkk'])
    else:
        # the shelf they're on: a straight board, and its bracket
        piece(p, [(0, 32 + y), (26, 32 + y), (26, 35 + y), (0, 35 + y)], w, [([(0, 32 + y), (27, 32 + y), (27, 33 + y), (0, 33 + y)], G)], smooth=False)
        piece(p, [(12, 36 + y), (17, 36 + y), (17, 40 + y)], w, smooth=False)
    art(p, 0, 24 + t, KEYS)
    art(p, -2, 22 + t, ['.kkkkkkkkkkkkkkkkkkkkkkkkkk', 'kGGGGGGGGGGGGGGGGGGGGGGGGGk', '.kkkkkkkkkkkkkkkkkkkkkkkkkk'])
    # the lid, worn like a hat, with somebody's drink on it
    if angry:
        piece(p, [(43, 5 + t), (38, 6 + t), (10, -6 + t), (12, -10 + t), (18, -11 + t), (43, -1 + t)], W, [([(44, 6 + t), (37, 6 + t), (9, -6 + t), (10, -8 + t), (38, 2 + t), (45, 1 + t)], w), ('l', [(18, -9 + t), (28, -5 + t)], G)], smooth=False)
        art(p, 24, -21 + t - 2 * u, ['.k...k.....', 'kRk.kRkkk..', '.k..kkIIIk.', '.kRkkRRIIk.', '..k.kRRkiik', '.....kk.kik', '........kIk', '.......kIik', '........kk.'])
    else:
        piece(p, [(11, 6 + t), (13, 3 + t), (19, 0 + t), (41, -2 + t), (44, 0 + t), (44, 6 + t), (12, 9 + t)], W, [([(10, 5 + t), (38, 2 + t), (46, -1 + t), (46, 9 + t), (10, 10 + t)], w), ('l', [(11, 5 + t), (38, 2 + t), (44, 0 + t)], K), ('l', [(18, 2 + t), (26, 1 + t)], G)], smooth=False)
        art(p, 28, -10 + t, ['kkkkkkk', 'kiIIIik', 'kRRRRik', 'kRRRrk.', '.kkkkk.', '..kik..', '.kkIkk.', 'kIIIiik', '.kkkkk.'])
    # the near arm: fist on his hip, or up behind him for balance
    if angry:
        piece(p, [(33, 38 + y), (40, 38 + y), (47, 41 + y), (51, 34 + y), (55, 26 + y), (60, 28 + y), (58, 38 + y), (54, 47 + y), (47, 50 + y), (37, 48 + y)], R, [([(37, 46 + y), (47, 46 + y), (53, 39 + y), (58, 27 + y), (62, 28 + y), (59, 41 + y), (54, 49 + y), (46, 52 + y), (36, 50 + y)], r), ('l', [(46, 41 + y), (49, 44 + y)], K)], soft=(R, r))
        art(p, 52, 22 + y, ['.kkkkkkk.', 'kIIkIIkik', 'kikIIkiik', '.kkkkkkk.'])
        art(p, 52, 13 + y, ['.kk.kk....', 'kIIkIIkkk.', 'kIIkIIkIIk', '.kIIIIkIIk', 'kkIIIIIIik', 'kIIkIIIIk.', '.kkkIIIik.', '...kIIik..', '...kIIik..'])
    else:
        piece(p, [(33, 38 + y), (40, 38 + y), (47, 43 + y), (52, 49 + y), (49, 55 + y), (42, 59 + y), (38, 55 + y), (43, 51 + y), (41, 48 + y), (35, 47 + y)], R, [([(42, 41 + y), (48, 44 + y), (54, 50 + y), (50, 57 + y), (42, 61 + y), (40, 57 + y), (46, 53 + y), (47, 49 + y)], r), ('l', [(43, 51 + y), (46, 50 + y)], K)], soft=(R, r))
        art(p, 36, 53 + y, ['..kkk...', '.kIIIkk.', 'kIkIIIk.', 'kIIkIikk', '.kiIikk.', '..kkk...'])
        art(p, 30, 54 + y, ['..kkkkk.', '.kIIIIIk', 'kIkIIIIk', 'kIkIkIik', 'kIkikik.', '.kkkkk..'])
    art(p, 33, 37 + y, ['..GGGG...', '.GGGGGGG.', 'GGrGGGrGG', '.GrGrGrG.', '.r.G.G.r.'])
    return p


# ------------------------------------------------------------------ Water Bolt, the page turner: her covers are a cloak she
# can shut herself up in. A finger to her lips, and the last page behind her back
BOB = [
    '..........kkkkkkk.........',
    '.......kkkhHHHHhhkkk......',
    '.....kkhHHHHHHhhhhhhk.....',
    '....khHHHHHHhhHHhhhhhk....',
    '...khHHHhHHhHHHhhhhhhhk...',
    '..khHHHhHHhHHHhhhhhhkhhk..',
    '..kHHHhHHhHHhhhhhhhhkhhk..',
    '.khHHhHHkhHhhhhhhhhhhkhhk.',
    '.kHhkhHkkHhhkhhhhhhhhkhhk.',
    '.khkPkkPPkhkqkhhhhhhhhkhk.']
SHUSH = [
    '.kkkkkkPkkkkkkkhhhkhhhkhhk',
    '.kPPPkkkPPPPkqkkhhkhhhkhhk',
    '.kPkkkPkPkkPkqqkhkhhhhkhhk',
    '.kPkkkPkPkkPkqPkkhhhhhkhhk',
    '..kkkkPkkkkkkPPqkhhhkhkhhk',
    '..kPPPPPPPPRPPqqkhhhkhkhk.',
    '..kPPPPPPPPPPPqkhhhkhhkhk.',
    '...kPkkPPPPPPqqkhhkhhkhk..',
    '....kPPPPPPqqqkhhkhkhkk...',
    '.....kkqqqqqkkhhkkhkhk....',
    '.......kkkkk.kkk..kkk.....']
CROSS = [
    '.kkkPPPPPPkkqkkhhhkhhhkhhk',
    '.kPkkkPkkkkPkqkhhkhhhhkhhk',
    '.kkPPkkkPPPkkqqkhkhhhhkhhk',
    '.kkRRkPkRRPkPqPkkhhhhhkhhk',
    '..kkkkPkkkkkPPPqkhhhkhkhhk',
    '..kPPPPPPPPPPPqqkhhhkhkhk.',
    '..kPkkkkkPPPPPqkhhhkhhkhk.',
    '...kkRRkPkPPPqqkhhkhhkhk..',
    '....kPPPPPPqqqkhhkhkhkk...',
    '.....kkqqqqqkkhhkkhkhk....',
    '.......kkkkk.kkk..kkk.....']


def shoe(p, x, y):
    art(p, x, y, ['...kPqk.', '...kCck.', '..kkCkk.', 'kkCCkGkk', 'kCCCcckk', 'kkkkkkk.'])


def skirt(p, y):
    """Pages, a great many, all of them in the middle of being read."""
    piece(p, [(15, 36 + y), (25, 36 + y), (30, 44 + y), (36, 52), (31, 55), (28, 53), (24, 57), (20, 54), (15, 57), (12, 54), (6, 55), (9, 47), (12, 42 + y)], P, [
        ([(23, 36 + y), (27, 45), (28, 53), (31, 55), (37, 52), (30, 43 + y), (25, 36 + y)], q_), ([(19, 40 + y), (20, 54), (17, 56)], q_), ([(15, 41 + y), (12, 54), (9, 55)], q_), ([(23, 42 + y), (24, 57), (21, 55)], q_),
        ('l', [(16, 38 + y), (12, 46), (11, 55)], K), ('l', [(20, 43 + y), (20, 54)], K), ('l', [(23, 39 + y), (27, 47), (28, 54)], K)], smooth=False)
    for x, yy, n in ((13, 47, 3), (13, 49, 4), (13, 51, 3), (21, 48, 2), (21, 50, 3), (8, 51, 2), (29, 48, 2), (30, 50, 3)):
        p.rect(x, yy, n, 1, q_ if x < 28 else c_)


def paige(cross, u):
    p = Room()
    y = u
    if cross:
        # thrown open: the far cover seen nearly from its edge, the near one all the way out
        for far in (True, False):
            X = (lambda v: 17 - v * .5) if far else (lambda v: 23 + v * 1.1)
            t = 1 - u if far else 2 * u
            pt = lambda *v: [(X(a_), b_ + t) for a_, b_ in v]
            piece(p, pt((0, 22), (10, 8), (17, 2), (27, -2), (30, 12), (29, 32), (18, 38), (9, 46), (0, 44)), C, [(pt((25, -4), (33, -4), (33, 36), (18, 40), (9, 48), (0, 46), (9, 42), (18, 35), (26, 29)), c_)], smooth=False)
            piece(p, pt((0, 24), (10, 12), (17, 6), (24, 3), (26, 13), (25, 28), (17, 33), (8, 41), (0, 40)), P, [(pt((0, 20), (6, 15), (9, 39), (0, 42)), q_), (pt((17, 31), (26, 25), (26, 31), (8, 43), (8, 39)), q_)], smooth=False)
            for v, n in ((13, 12), (16, 14), (19, 10), (24, 13), (27, 9)) if not far else ():
                for g in range(n):
                    if (g * 3 + v) % 7:
                        p.dot(X(11 + g), v + 2 - g // 4 + t, c_ if v == 19 else q_)
            for v in ((25, 0), (26, -1), (27, -1), (28, 1), (28, 3), (27, 31), (26, 32), (28, 29)):
                p.dot(X(v[0]), v[1] + t, G)
    for x in (11, 21):
        shoe(p, x, 54)
    skirt(p, y)
    # a bodice with a spine down it, and its lacing
    piece(p, [(16, 26 + y), (25, 25 + y), (27, 32 + y), (26, 38 + y), (17, 38 + y), (18, 32 + y)], H, [([(22, 24 + y), (28, 24 + y), (28, 39 + y), (21, 39 + y)], h)], smooth=False)
    if cross:
        piece(p, [(15, 25 + y), (27, 25 + y), (26, 31 + y), (25, 37 + y), (16, 37 + y), (16, 31 + y)], C, [([(23, 24 + y), (29, 24 + y), (28, 39 + y), (22, 39 + y)], c_), ([(18, 24 + y), (24, 24 + y), (21, 31 + y)], P)], smooth=False)
    art(p, 19 if cross else 16, 28 + y + (3 if cross else 0), ['G.G', '.G.', 'G.G', '.G.', 'G.G', '.G.'])
    art(p, 15, 35 + y, ['kkkkkkkkkkkkk', 'kGcGcGcGcGcGk', 'kkkkkkkkkkkkk'])
    if not cross:
        # shut, down her back like a beetle's
        piece(p, [(24, 22 + y), (31, 21 + y), (38, 27 + y), (42, 38 + y), (43, 49), (40, 55), (36, 53), (31, 44 + y), (26, 33 + y)], C, [
            ([(35, 24 + y), (39, 28 + y), (44, 38 + y), (45, 50), (40, 57), (37, 52), (38, 42 + y), (34, 31 + y)], c_), ('l', [(28, 25 + y), (33, 35 + y), (36, 45 + y), (38, 53)], G), ('l', [(31, 24 + y), (36, 33 + y), (39, 44 + y)], K)])
        piece(p, [(40, 32 + y), (44, 40 + y), (46, 50), (42, 55), (41, 52), (42, 44 + y)], P, [('l', [(42, 38 + y), (44, 46 + y), (43, 54)], q_)])
        art(p, 32, 30 + y, ['.GGG.', 'G.GcG', 'GcGGG', '.GGG.'])
        # what she isn't telling you, and the hand that has it
        piece(p, [(38, 27 + y), (50, 23 + y), (54, 36 + y), (43, 41 + y)], P, [([(41, 39 + y), (54, 33 + y), (55, 38 + y), (43, 43 + y)], q_), ('l', [(41, 30 + y), (50, 27 + y)], q_), ('l', [(42, 33 + y), (51, 30 + y)], q_), ('l', [(43, 36 + y), (52, 33 + y)], q_)], smooth=False)
        art(p, 45, 27 + y, ['k..', '.k.', '.kk', 'kk.', '.k.', '..k', '.k.'])
        art(p, 36, 34 + y, ['.kkkkk.', 'kPPkPPk', 'kkkPPqk', 'kPPkPqk', 'kkkPqk.', '..kkk..'])
    # head, bent over
    face = CROSS if cross else SHUSH
    art(p, 7, 4 + y, BOB)
    art(p, 7, 14 + y, face)
    # the ribbon that marks her place
    piece(p, [(23, 5 + y), (26, 4 + y), (31, 8 + y), (33, 15 + y), (32, 22 + y), (36, 27 + y + u), (31, 27 + y), (29, 30 + y + u), (28, 22 + y), (30, 15 + y), (27, 9 + y)], R, [([(30, 8 + y), (34, 15 + y), (33, 22 + y), (31, 27 + y), (30, 21 + y), (31, 15 + y)], r)])
    art(p, 20, 2 + y, ['.kkk.kkk.', 'kRRRkRRRk', 'kRrkRkrRk', '.kkRRRkk.', '..kkkkk..'])
    lace = ['.kkkkkk.', 'kPqPPqPk', '.kqPkqk.']
    if cross:
        # one arm forward, and what was in that hand is on its way to you
        piece(p, [(18, 25 + y), (13, 26 + y), (5, 28 + y), (-3, 25 + y), (-8, 25 + y), (-8, 29 + y), (-2, 31 + y), (5, 33 + y), (12, 32 + y), (18, 31 + y)], H, [([(18, 29 + y), (12, 30 + y), (5, 31 + y), (-9, 27 + y), (-9, 31 + y), (5, 35 + y), (18, 34 + y)], h), ('l', [(4, 28 + y), (4, 30 + y)], K)], soft=(H, h))
        art(p, -14, 22 + y, ['..kkk...', '.kPqPkk.', 'kqPkPqPk', '.kPqkPk.', '..kPqk..', '...kk...'])
        art(p, -23, 17 + y, ['.kk.........', 'kPPkkkk.....', '.kPPPPPkk...', 'kkkkPPPPPk..', 'PPPPkPPPPqk.', 'kkkkPPPPqqk.', '.kPPPkPqqk..', 'kPPkkPPqk...', '.kk..kkk....'])
        art(p, -33 - 2 * u, 9 + y, ['...kkkkkk......', '..kCCCCCCkkk...', '.kCPPCCCcccckk.', 'kCPPCCCCccckCCk', 'kCPCCCCcccckkk.', 'kCCCCCccccckCk.', '.kCCCccccckk.k.', '..kkkccckk.....', '.....kkk.......'])
        # the other has hold of her cover, by the edge
        piece(p, [(24, 25 + y), (29, 27 + y), (35, 31 + y), (43, 25 + y), (50, 18 + y), (54, 21 + y), (47, 29 + y), (39, 36 + y), (33, 36 + y), (27, 33 + y), (23, 31 + y)], H, [([(24, 30 + y), (33, 33 + y), (39, 32 + y), (52, 19 + y), (56, 21 + y), (47, 31 + y), (39, 38 + y), (32, 38 + y), (22, 34 + y)], h), ('l', [(35, 31 + y), (36, 33 + y)], K)], soft=(H, h))
        art(p, 49, 15 + y, lace)
        art(p, 50, 6 + 2 * u, ['.kkkkkk..', 'kPPkPPPk.', '.kkkPPPqk', 'kPPkPPPqk', '.kkkPPqqk', 'kPPkPPqk.', '.kkkPqqk.', '..kPPqk..', '..kPqk...'])
    else:
        # shhh. The arm comes round from her shoulder, under the edge of the cape
        piece(p, [(22, 24 + y), (26, 28 + y), (22, 36 + y), (15, 41 + y), (9, 38 + y), (3, 31 + y), (8, 29 + y), (12, 34 + y), (16, 31 + y), (18, 26 + y)], H, [([(27, 28 + y), (24, 37 + y), (15, 43 + y), (8, 40 + y), (3, 33 + y), (10, 36 + y), (14, 38 + y), (20, 33 + y)], h), ('l', [(12, 34 + y), (13, 37 + y)], K)], soft=(H, h))
        art(p, 2, 28 + y, lace)
        art(p, 2, 18 + y, ['....kk..', '...kPqk.', '...kPqk.', '...kPqk.', '.kkkPqk.', 'kPkPPqkk', 'kkPkPqPk', 'kPkPPqqk', 'kkPkPqk.', '.kkkkk..'])
    return p


def drop(p, x, y):
    art(p, x, y, ['....k....', '...kCk...', '..kCPck..', '.kCPCcck.', 'kCPPCCcck', 'kCPCCCcck', 'kCCCCccck', '.kCCccck.', '..kkkkk..'])


# ------------------------------------------------------------------ Skeletron, conducting: a great skull with a maestro's
# mane, his spine curled up into a clef, and two hands that were never joined on
def vertebra(p, x, y, big):
    art(p, x - 4, y - 3, ['..kkkk...', '.kBBBbkk.', 'kBBkBBbBk', 'kBBBBbbbk', '.kkBbbkk.', '...kkk...'] if big else ['.kkkk.', 'kBBBbk', 'kBkBbk', '.kbbk.', '..kk..'])


CLAWED = ['.kkk...............',
          'kBBkkkk............',
          '.kkBBBBkk..kkkk....',
          '...kkkbBBkkBBBbk...',
          'kkkkk..kkBBBBBBbk..',
          'kBBBBkkkBBkBBbBBbk.',
          '.kkkbBBBBkBBBBbBbk.',
          '....kkkkBBBBbBBbbk.',
          '.kkkkkkkkBkBBBbBbk.',
          'kBBBbbBBBkBBBBBbbk.',
          '.kkkkkkkBBBBbBbbk..',
          '...kkkkbBBkBBbbk...',
          '..kBBBBBkkkBbbk....',
          '.kBbkkkk..kkkk.....',
          '..kk...............']
FIST = ['....kkkkkk.....',
        '..kkBBkBBBkk...',
        '.kBBBkBBBBBbk..',
        'kkkkkBBBkBBBbk.',
        'kBBBbkBBBBkBbk.',
        'kkkkkkBBBBBBbk.',
        'kBBBbkBBBkBBbk.',
        'kkkkkBBBBBBbbk.',
        '.kBBbkBBBkbbk..',
        '..kkkkBBBbbk...',
        '.....kBBbbk....',
        '....kkkkkkkk...',
        '...kNNnNNnNnk..',
        '...kNkNnkNnnk..',
        '..kkkkkkkkkkkk.',
        '..kAAGAAAAaaak.',
        '..kAAAAAGaaaak.',
        '...kkkkkkkkkk..']
PALM = ['....kk..kkk.......',
        '...kBBkkBBbk.kk...',
        '...kBbkkBBbkkBBk..',
        '.kkkBBkkBBkkkBbk..',
        'kBBkBBbkBBbkBBbk..',
        'kBbkkBBkBBkkBBk...',
        '.kBBkBBkBBkBBbk...',
        '.kbBkbBkBBkBbk.kk.',
        '..kBBkBBkBBBbkkBBk',
        '..kBBBBBBBBBbkBBbk',
        '..kBBkBBBkBBBBBbk.',
        '...kBBBBBBBBkBbk..',
        '...kBBbBBbBBbbk...',
        '....kbBBBBbbbk....',
        '.....kbBBbbkk.....',
        '....kkkkkkkkk.....',
        '...kNNnNNnNnnk....',
        '...kNkNnkNnkn k...'.replace(' ', ''),
        '..kkkkkkkkkkkkk...',
        '..kAAGAAAAAaaak...',
        '..kAAAAAGAaaaak...',
        '...kkkkkkkkkkk....']


def mori(wild, u):
    p = Room()
    y = u
    # the clef: out from under the coat, round and in on itself
    path = [(48, 72), (45, 78), (45, 85), (49, 91), (56, 94), (63, 92), (67, 86), (66, 79), (60, 76), (55, 80), (57, 85)]
    line, beads = curve(path, 12), []
    for x, v in line:
        if not beads or (x - beads[-1][0]) ** 2 + (v - beads[-1][1]) ** 2 >= 20:
            beads.append((round(x), round(v)))
    for k, (x, v) in reversed(list(enumerate(beads))):
        vertebra(p, x, v, k < 7)
    t = -7 if wild else 0
    # tails, flying, with their lining
    piece(p, [(52, 56 + y), (62, 58 + y), (72, 54 + t + y), (82, 43 + t + y), (81, 57 + t + y), (76, 62 + t + y), (77, 67 + t + y), (64, 70 + y), (50, 72 + y)], A, [
        ([(56, 63 + y), (72, 60 + t + y), (84, 44 + t + y), (82, 60 + t + y), (75, 62 + t + y), (77, 69 + t + y), (62, 73 + y), (50, 73 + y)], a), ('l', [(58, 60 + y), (68, 60 + t + y), (77, 52 + t + y)], K), ('l', [(66, 64 + y), (72, 64 + t + y)], A)])
    piece(p, [(50, 62 + y), (62, 66 + y), (70, 70 + t // 2 + y), (80, 67 + t // 2 + y), (75, 75 + t // 2 + y), (70, 75 + t // 2 + y), (68, 80 + t // 2 + y), (58, 76 + y), (48, 74 + y)], A, [
        ([(54, 70 + y), (70, 74 + t // 2 + y), (82, 67 + t // 2 + y), (76, 78 + t // 2 + y), (68, 82 + t // 2 + y), (50, 77 + y)], a), ('l', [(56, 68 + y), (66, 73 + t // 2 + y)], K)])
    # the coat: bent over the stand, waist in
    piece(p, [(37, 49 + y), (45, 44 + y), (57, 45 + y), (63, 52 + y), (62, 60 + y), (57, 67 + y), (55, 74 + y), (44, 75 + y), (43, 65 + y)], A, [
        ([(56, 44 + y), (65, 52 + y), (63, 62 + y), (58, 68 + y), (56, 76 + y), (49, 76 + y), (51, 65 + y), (57, 56 + y)], a), ('l', [(55, 52 + y), (57, 58 + y), (54, 65 + y)], K), ('l', [(52, 69 + y), (57, 70 + y)], K)])
    # shirt front, all frills
    piece(p, [(38, 50 + y), (45, 48 + y), (48, 56 + y), (47, 66 + y), (45, 73 + y), (42, 64 + y), (41, 57 + y)], N, [
        ('l', [(40, 54 + y), (43, 56 + y), (47, 54 + y)], n_), ('l', [(41, 58 + y), (44, 60 + y), (48, 58 + y)], n_), ('l', [(42, 62 + y), (45, 64 + y), (48, 62 + y)], n_), ('l', [(43, 66 + y), (45, 68 + y), (48, 66 + y)], n_)])
    p.dot(43, 57 + y, K); p.dot(44, 61 + y, K); p.dot(45, 65 + y, K)
    # lapel, with a flower that has had it
    piece(p, [(46, 45 + y), (53, 45 + y), (55, 51 + y), (51, 54 + y), (53, 57 + y), (47, 72 + y), (48, 58 + y)], A, [([(52, 57 + y), (47, 73 + y), (49, 60 + y), (51, 55 + y)], a), ('l', [(47, 47 + y), (50, 55 + y)], a)], smooth=False)
    art(p, 51, 47 + y, ['.kRk.', 'kRRrk', '.krk.', '..kr.', '...k.'])
    # mane, blown back in clumps
    v = 2 * u if wild else u
    piece(p, [(24, 4 + y), (35, -3 + y), (49, -4 + y), (63, -8 + v + y), (59, 0 + y), (74, 0 + v + y), (65, 7 + y), (79, 12 + v + y), (67, 16 + y), (77, 27 + v + y), (63, 26 + y), (68, 38 + v + y), (57, 35 + y), (56, 45 + v + y), (48, 38 + y), (42, 26 + y)], N, [
        ([(58, 8 + y), (80, 13 + v + y), (66, 16 + y), (54, 14 + y)], n_), ([(56, 20 + y), (78, 28 + v + y), (62, 27 + y), (54, 25 + y)], n_), ([(52, 29 + y), (70, 40 + v + y), (57, 36 + y), (56, 47 + v + y), (47, 38 + y)], n_), ([(48, 3 + y), (75, 0 + v + y), (63, 6 + y), (50, 7 + y)], n_),
        ('l', [(43, 2 + y), (52, 0 + y), (60, -5 + v + y)], n_), ('l', [(49, 7 + y), (58, 6 + y), (66, 3 + v + y)], K), ('l', [(52, 16 + y), (62, 16 + y), (70, 14 + v + y)], K), ('l', [(51, 25 + y), (60, 26 + y), (68, 26 + v + y)], K), ('l', [(50, 33 + y), (56, 35 + y)], K)], smooth=False)
    # jaw
    j = 6 if wild else 1
    piece(p, [(17, 34 + j + y), (21, 37 + j + y), (38, 36 + j + y), (42, 28 + y), (47, 32 + y), (44, 41 + j + y), (36, 45 + j + y), (22, 45 + j + y), (17, 41 + j + y)], B, [
        ([(40, 38 + j + y), (48, 31 + y), (45, 43 + j + y), (36, 47 + j + y), (20, 47 + j + y), (24, 43 + j + y), (35, 42 + j + y)], b), ('l', [(25, 45 + j + y), (26, 42 + j + y)], K), ('l', [(43, 34 + y), (42, 39 + j + y)], K)])
    if wild:
        p.rect(20, 34 + y, 21, 8, K)
        art(p, 27, 39 + y, ['.RRRRr..', 'RRRRRrr.'])
    # skull
    piece(p, [(12, 20 + y), (14, 10 + y), (22, 3 + y), (35, 1 + y), (46, 6 + y), (51, 16 + y), (49, 26 + y), (42, 32 + y), (39, 36 + y), (24, 37 + y), (17, 34 + y), (13, 28 + y)], B, [
        ([(47, 6 + y), (53, 17 + y), (50, 28 + y), (42, 34 + y), (39, 38 + y), (31, 38 + y), (38, 32 + y), (44, 25 + y), (46, 15 + y)], b), ([(38, 27 + y), (45, 25 + y), (42, 30 + y), (37, 30 + y)], b), ([(20, 6 + y), (24, 4 + y), (22, 7 + y)], N), ('l', [(39, 2 + y), (37, 6 + y), (41, 9 + y), (39, 12 + y), (42, 15 + y)], K), ('l', [(41, 9 + y), (45, 8 + y)], K), ('l', [(22, 8 + y), (28, 6 + y), (33, 7 + y)], b), ('l', [(24, 10 + y), (29, 9 + y)], b)])
    # teeth, none of them straight
    art(p, 18, 32 + y, ['.kkkkkkkkkkkkkkkkkkkk.', 'kBkBBkBkBBkBkBBkBBkbbk', 'kBkBBkBkBBkBkBbkBbkbk.', '.kkBbkBkBBkbkBbkkkkk..', '...kk.k.kk.k.kk.......'])
    art(p, 19, 36 + j + y, ['..kk.kkk.kk.kkk.kk....', '.kBBkBBkBBkBBbkBbk....', '.kBBkBBkBBkBBbkBbk....', '..kkkkkkkkkkkkkkk.....'])
    # sockets
    piece(p, [(14, 20 + y), (18, 16 + y), (24, 19 + y), (24, 26 + y), (19, 28 + y), (14, 25 + y)], K)
    piece(p, [(29, 19 + y), (35, 15 + y), (42, 18 + y), (43, 25 + y), (37, 29 + y), (30, 27 + y)], K)
    art(p, 24, 26 + y, ['..k..', '.kbk.', 'kkbkk', 'k...k'])
    if wild:
        art(p, 16, 20 + y, ['RR....', 'RRRR..', '.RRRr.', '..Rr..']); art(p, 32, 19 + y, ['.....RR', '...RRRR', '.RRRRr.', '..RRr..'])
        piece(p, [(12, 13 + y), (24, 18 + y), (24, 21 + y), (13, 17 + y)], B, [([(13, 16 + y), (25, 20 + y), (25, 23 + y), (13, 19 + y)], b)], smooth=False)
        piece(p, [(29, 17 + y), (43, 11 + y), (44, 15 + y), (30, 21 + y)], B, [([(29, 20 + y), (44, 13 + y), (45, 17 + y), (30, 23 + y)], b)], smooth=False)
    else:
        art(p, 17, 21 + y, ['.GGG', 'GGNG', 'GGGG', '.GG.']); art(p, 32, 21 + y, ['.GGG.', 'GGNGG', 'GGGGG', '.GGG.'])
        # worried, and rather hoping it doesn't show
        p.line([(13, 16 + y), (17, 13 + y), (22, 12 + y)], K, 2); p.line([(31, 11 + y), (37, 12 + y), (43, 16 + y)], K, 2)
        p.line([(15, 28 + y), (19, 30 + y)], b); p.line([(32, 31 + y), (38, 30 + y)], b)
    # bow tie, crooked
    art(p, 36, 45 + y, ['.kkk.....kkk.', 'kRRRkkkkkRRRk', 'kRrRRkRRkRRrk', 'kRRrRkRrkRrRk', 'kRRRRkrrkrrrk', '.krrkkkkk.kk.', '..kk.........'])
    # hands
    if wild:
        stick(p, 0, 14 - u, 6, -9 - u)
        art(p, -8, 7 - u, FIST)
        art(p, 0, 48 + 2 * u, CLAWED)
        art(p, 15, 50 + 2 * u, ['.kkkkkkk.', 'kNNkAAaak', 'knnkAAaak', 'kNNkAGaak', 'kNnkAAaak', 'knnkAAaak', 'kNNkAGaak', 'kNnkAAaak', 'knnkAaaak', '.kkkkkkk.'])
    else:
        stick(p, 2, 56 - u, -7, 34 - u)
        art(p, -4, 52 - u, FIST)
        art(p, 16, 61 + 2 * u, PALM)
    return p


def stick(p, x0, y0, x1, y1):
    m = Room()
    m.line([(x0, y0), (x1, y1)], N); m.line([(x0 + 1, y0), (x1 + 1, y1)], b)
    m.outline(K)
    p.im.alpha_composite(m.im)


# ------------------------------------------------------------------ the Cursed Skull, a diva: a skull with her head thrown
# back, her fire done up on top, and the rest of it draped where a body would have been
def feathers(p, pts, wide=3):
    """A boa: tufts either side of a line, no two the same."""
    line, last, m = curve(pts, 14), None, Room()
    spots = []
    for x, y in line:
        if last is None or (x - last[0]) ** 2 + (y - last[1]) ** 2 >= 5:
            spots.append((x, y)); last = (x, y)
    for k, (x, y) in enumerate(spots):
        s_ = wide - (k % 3 == 1)
        m.poly([(x - s_, y - 1), (x - 1, y - s_ - (k % 2)), (x + s_, y - (k % 3 == 0)), (x + s_ - 1, y + s_ - 1), (x - 1, y + s_ + (k % 3 == 2)), (x - s_ + 1, y + 1)], R)
    for k, (x, y) in enumerate(spots):
        m.dot(x, y + 2, r); m.dot(x + 1, y + 1, r); m.dot(x + 2, y + 1, r)
        if k % 2:
            m.dot(x - 1, y + 2, r); m.dot(x + 1, y + 2, K)
        if k % 3 == 0:
            m.dot(x - 1, y - 1, E)
    m.outline(K)
    p.im.alpha_composite(m.im)


DIVA = [
    '.......kkkkkkkkk........',
    '....kkkLLLLLLLLLkk......',
    '...kLLLLLLLLLLLLLlk.....',
    '..kLLLLLLLLLLLLLLllk....',
    '.kLLLLLLLLLkkLLLLLllk...',
    '.kLLLLLLLLLLLkLLLLllk...',
    'kLFFFFLLLFFFFFFLLLlllk..',
    'kFEEEEFLFEEEEEEFLLlllk..',
    'kkkkkkkLkkkkkkkkkLlllk..',
    'kLkLkLkLkLkLkLkkLLlllk..',
    'kLLLLLLLLLLLLLLLLllllk..',
    '.kLkLLLLLLLRRLLLllllk...',
    '.kkLkLLLLLRLLLLllllk....',
    '..kLLLLLLLLLLLllkkk.....',
    '..kkkkkkkkkkkkllk.......']
SING = [
    '.......kkkkkkkkk........',
    '....kkkLLLLLLLLLkk......',
    '...kLLLLLLLLLLLLLlk.....',
    '..kLLLLLLLLLLLLLLllk....',
    '.kLkkkLLLLLLkkkLLLllk...',
    '.kLLLkkLLLkkkLLLLLllk...',
    'kLkkkkkLLkkkkkkLLLlllk..',
    'kLkRRkkLLkkRRRkkLLlllk..',
    'kLkRkkkLLkkRRkkkLLlllk..',
    'kLLkkkLLLLkkkkkLLLlllk..',
    'kLLLLLLLLLLLLLLLLllllk..',
    '.kLkLLLLLLLRRLLLllllk...',
    '.kkLkLLLLLRLLLLllllk....',
    '..kLLLLLLLLLLLllkkk.....',
    '..kkkkkkkkkkkkllk.......']


def mezza(sing, u):
    p = Room()
    y = u
    v = 1 if u else -1
    up = 0
    if sing:
        return strike(p, y, v)
    # her hair: the flame, piled high and tipped back
    piece(p, [(22, 14 + y), (24, 4 + y), (32, -4 + y), (35, 0 + v + y), (43, -8 + v + y), (43, 0 + y), (53, -3 + v + y), (48, 5 + y), (59, 7 + v + y), (49, 12 + y), (55, 19 + v + y), (45, 19 + y), (46, 27 + v + y), (37, 23 + y), (28, 24 + y)], F, [
        ([(40, 10 + y), (60, 7 + v + y), (49, 13 + y), (56, 20 + v + y), (45, 19 + y), (47, 28 + v + y), (30, 26 + y), (36, 18 + y)], f_), ('l', [(27, 10 + y), (30, 3 + y), (36, 1 + y), (41, -4 + v + y)], E), ('l', [(31, 13 + y), (35, 7 + y), (42, 4 + y), (48, 0 + v + y)], E), ('l', [(34, 17 + y), (41, 11 + y), (51, 8 + v + y)], K), ('l', [(36, 21 + y), (42, 17 + y), (49, 17 + v + y)], K), ('l', [(29, 6 + y), (32, 10 + y)], f_)], smooth=False)
    # a comb of somebody's ribs, holding it up
    art(p, 27, -1 + y, ['kk.kk.kk.', 'LkkLkkLkk', 'kLkkLkkLk', '.kLkLkLlk', '.kLLLLlk.', '..kkkkk..'])
    feathers(p, [(24, 34 + y), (32, 31 + y), (38, 35 + y), (45, 33 + up // 2 + y), (50, 26 + up + v + y), (54, 24 + up + v + y)])
    # the gown: fire in the shape of someone with her hip out, nobody in it. The train goes on for a while
    piece(p, [(18, 32 + y), (26, 31 + y), (27, 37 + y), (24, 42 + y), (31, 48 + y), (33, 56), (40, 62), (49, 63), (57, 58 + v), (54, 67), (43, 70), (13, 70), (3, 69), (10, 63), (15, 56), (15, 48 + y), (18, 42 + y), (16, 37 + y)], F, [
        ([(24, 42 + y), (32, 48 + y), (34, 57), (41, 63), (50, 64), (58, 57 + v), (55, 69), (42, 72), (26, 72), (31, 65), (28, 55), (22, 45 + y)], f_), ([(16, 56), (12, 63), (4, 70), (12, 71), (18, 64), (19, 57)], f_), ([(23, 58), (21, 65), (15, 71), (24, 71), (27, 63)], E),
        ('l', [(20, 45 + y), (22, 52 + y), (18, 61), (10, 69)], K), ('l', [(26, 48 + y), (28, 57), (24, 68)], K), ('l', [(32, 58), (36, 65), (46, 68)], K), ('l', [(18, 34 + y), (20, 40 + y)], E)])
    # beads, a great many
    for k, (x, yy) in enumerate(((20, 47), (22, 49), (24, 51), (27, 52), (30, 52), (18, 50), (17, 54), (20, 53), (23, 55), (25, 57))):
        p.dot(x, yy + y, G if k % 3 == 0 else E)
    # hem, scalloped
    for x in range(8, 50, 5):
        p.rect(x, 69, 3, 1, E if x < 26 else F)
    # neck, all four bones of it, and pearls
    art(p, 18, 21 + y, ['.kkkkkk.', 'kLLLLllk', '.kkkkkk.', 'kLLLLllk', '.kkkkkk.', 'kLLLLllk', '.kkkkkk.', 'kLLLLllk', '.kkkkkk.'])
    # and where the boa comes round the front
    feathers(p, [(25, 34 + y), (16, 33 + y), (9, 37 + y), (9, 43 + y), (18, 46 + y), (29, 47 + y), (37, 52), (45, 49 + up // 2), (49, 42 + up + v)])
    art(p, 19, 31 + y, ['.kkkkk.', 'kGGLGGk', 'kGRRrGk', 'kGRrrGk', 'kkGGGkk', '.k.G.k.', '...k...'])
    # head, thrown back
    if sing:
        piece(p, [(4, 15 + y), (18, 15 + y), (20, 24 + y), (8, 27 + y), (5, 22 + y)], K)
        art(p, 9, 21 + y, ['.RRRR..', 'RRRRrr.', '.RRrr..'])
        piece(p, [(4, 24 + y), (8, 26 + y), (16, 25 + y), (19, 17 + y), (23, 15 + y), (23, 21 + y), (18, 29 + y), (8, 30 + y), (4, 28 + y)], L, [([(18, 24 + y), (24, 15 + y), (24, 22 + y), (18, 31 + y), (8, 31 + y), (14, 28 + y)], l_), ('l', [(20, 18 + y), (20, 22 + y)], K)])
        art(p, 5, 23 + y, ['kLkLkk.....', 'kLkLkLkLkk.', '.kkkkkkkkk.'])
        art(p, 2, 0 + y, SING)
        art(p, 4, 14 + y, ['kLkLkLLkLkk', 'kLkLkLlkLk.', '.kkkkkkkk..'])
    else:
        piece(p, [(5, 16 + y), (20, 16 + y), (24, 12 + y), (24, 17 + y), (18, 22 + y), (13, 23 + y), (8, 22 + y)], L, [([(17, 19 + y), (25, 13 + y), (24, 19 + y), (17, 24 + y), (12, 24 + y)], l_), ('l', [(21, 15 + y), (20, 18 + y)], K)])
        art(p, 2, 0 + y, DIVA)
        art(p, 4, 14 + y, ['kLkLkLLkLLkk', 'kLkLkLlkLlk.', '.kkkkkkkkkk.', 'kLkLLkLkLkk.', '.kkkkkkkkk..'])
    # an earring that's worth more than she was, and a rose
    art(p, 21, 15 + y, ['..kkk..', '.kLGGk.', '.kGGGk.', '..kkk..', '..kRk..', '.kRLrk.', '..krk..', '...k...'])
    art(p, 20, 5 + y, ['..kkkkk..', '.kRRkRRk.', 'kRRkRRkRk', 'kRkRrkRrk', 'kRRkkRRrk', '.kRRRrrk.', '..kkkkk..'])
    return p


def strike(p, y, v):
    """She's heard enough. It all goes up: the hair, the train, and both ends of the boa."""
    piece(p, [(20, 16 + y), (17, 4 + y), (26, -7 + y), (30, -1 + y), (36, -20 + v + y), (41, -5 + y), (53, -17 + v + y), (50, -1 + y), (66, -7 + v + y), (55, 7 + y), (67, 14 + v + y), (51, 17 + y), (54, 29 + v + y), (40, 23 + y), (28, 26 + y)], F, [
        ([(42, 9 + y), (67, -8 + v + y), (56, 7 + y), (69, 14 + v + y), (51, 17 + y), (55, 31 + v + y), (30, 28 + y), (36, 18 + y)], f_), ('l', [(24, 8 + y), (28, 2 + y), (32, -6 + y), (35, -14 + v + y)], E), ('l', [(31, 12 + y), (39, 4 + y), (45, -4 + y), (50, -12 + v + y)], E), ('l', [(36, 17 + y), (46, 7 + y), (57, 0 + v + y)], K), ('l', [(38, 21 + y), (47, 16 + y), (58, 14 + v + y)], K), ('l', [(32, 3 + y), (37, -8 + y)], K), ('l', [(46, 24 + y), (42, 20 + y)], K)], smooth=False)
    art(p, 25, -5 + y, ['kk.kk.kk.', 'LkkLkkLkk', 'kLkkLkkLk', '.kLkLkLlk', '.kLLLLlk.', '..kkkkk..'])
    # one end straight up behind her
    feathers(p, [(24, 34 + y), (33, 33 + y), (43, 33 + y), (51, 27 + y), (52, 16 + y), (47, 7 + y), (50, -3 + v + y), (58, -9 + v + y)])
    # the gown, leaning into it, and the train coming round like a whip
    piece(p, [(16, 32 + y), (25, 31 + y), (27, 37 + y), (25, 42 + y), (33, 48 + y), (37, 55), (44, 59), (53, 56), (60, 47 + v), (66, 39 + v), (65, 51 + v), (58, 62), (47, 68), (38, 70), (14, 70), (6, 69), (12, 63), (17, 56), (16, 48 + y), (18, 42 + y), (15, 37 + y)], F, [
        ([(25, 42 + y), (34, 48 + y), (38, 56), (45, 60), (54, 57), (67, 38 + v), (68, 52 + v), (58, 65), (44, 72), (27, 72), (33, 65), (30, 55), (23, 45 + y)], f_), ([(17, 56), (13, 63), (6, 70), (14, 71), (20, 64), (21, 57)], f_), ([(24, 58), (22, 65), (17, 71), (25, 71), (28, 63)], E),
        ('l', [(20, 45 + y), (23, 52 + y), (19, 61), (12, 69)], K), ('l', [(27, 48 + y), (29, 57), (26, 68)], K), ('l', [(35, 57), (40, 64), (50, 62), (58, 53)], K), ('l', [(17, 34 + y), (19, 40 + y)], E)])
    for k, (x, yy) in enumerate(((20, 47), (22, 49), (24, 51), (27, 52), (30, 52), (18, 50), (18, 54), (21, 53), (24, 55), (26, 57))):
        p.dot(x, yy + y, G if k % 3 == 0 else E)
    for x in range(11, 45, 5):
        p.rect(x, 69, 3, 1, E if x < 28 else F)
    art(p, 15, 21 + y, ['.kkkkkk.', 'kLLLLllk', '.kkkkkk.', 'kLLLLllk', '.kkkkkk.', 'kLLLLllk', '.kkkkkk.', 'kLLLLllk', '.kkkkkk.'])
    # the other round her waist and out at whoever wasn't clapping
    feathers(p, [(24, 34 + y), (31, 38 + y), (30, 44 + y), (21, 46 + y), (10, 44 + y), (0, 38 + y), (-10, 37 + y), (-17, 42 + y), (-24, 39 + v + y), (-28, 31 + v + y)])
    feathers(p, [(24, 34 + y), (18, 33 + y), (12, 36 + y)])
    art(p, 17, 31 + y, ['.kkkkk.', 'kGGLGGk', 'kGRRrGk', 'kGRrrGk', 'kkGGGkk', '.k.G.k.', '...k...'])
    # head right forward, and that's not a yawn
    X = -5
    piece(p, [(4 + X, 15 + y), (18 + X, 15 + y), (20 + X, 24 + y), (8 + X, 27 + y), (5 + X, 22 + y)], K)
    art(p, 9 + X, 21 + y, ['.RRRR..', 'RRRRrr.', '.RRrr..'])
    piece(p, [(3 + X, 24 + y), (8 + X, 26 + y), (16 + X, 25 + y), (19 + X, 17 + y), (23 + X, 15 + y), (23 + X, 21 + y), (18 + X, 28 + y), (8 + X, 30 + y), (3 + X, 28 + y)], L, [([(18 + X, 24 + y), (24 + X, 15 + y), (24 + X, 22 + y), (18 + X, 31 + y), (8 + X, 31 + y), (14 + X, 28 + y)], l_), ('l', [(20 + X, 18 + y), (20 + X, 22 + y)], K)])
    art(p, 4 + X, 23 + y, ['kLkLkk.....', 'kLkLkLkLkk.', '.kkkkkkkkk.'])
    art(p, 2 + X, 0 + y, SING)
    art(p, 4 + X, 14 + y, ['kLkLkLLkLkk', 'kLkLkLlkLk.', '.kkkkkkkk..'])
    art(p, 20 + X, 15 + y, ['..kkk..', '.kLGGk.', '.kGGGk.', '..kkk..', '.kRk...', 'kRLrk..', '.krk...', '..k....'])
    art(p, 20 + X, 5 + y, ['..kkkkk..', '.kRRkRRk.', 'kRRkRRkRk', 'kRkRrkRrk', 'kRRkkRRrk', '.kRRRrrk.', '..kkkkk..'])
    return p


# (who, and the middle of their feet, which is the middle of the sheet: the game stands them on it)
FOES = {'Mori': (mori, 40), 'Mezza': (mezza, 24), 'Tibias': (tibias, 27), 'Upright': (upright, 31), 'Paige': (paige, 21)}


def frames(draw, middle):
    """Calm, calm, riled, riled, cut to size, the same in all four."""
    four = [draw(False, 0), draw(False, 1), draw(True, 0), draw(True, 1)]
    boxes = [m.im.getbbox() for m in four]
    box = (min(v[0] for v in boxes), min(v[1] for v in boxes), max(v[2] for v in boxes), max(v[3] for v in boxes))
    half = max(middle + Room.X - box[0], box[2] - middle - Room.X)
    assert half * 2 <= 115, f'{draw.__name__}: {half * 2} wide, the battle has room for 115'
    box = (middle + Room.X - half, box[1], middle + Room.X + half, box[3])
    for m in four:
        m.im = m.im.crop(box); m.w, m.h = m.im.size
    return four


if __name__ == '__main__':
    os.makedirs(OUT, exist_ok=True)
    made = []
    for name, who in FOES.items():
        four = frames(*who)
        made.append(os.path.join(OUT, name + '.png'))
        print(name, four[0].w, four[0].h, [len(colours(m.im)) for m in four], [m.im.getbbox() for m in four[::2]])
        sheet(four, made[-1], most=14, times=2)
    if len(sys.argv) > 1:
        contact(made, sys.argv[1], 2, (60, 50, 90, 255))

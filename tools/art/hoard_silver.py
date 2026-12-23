"""Mr. Silver, by the drawing guide: a pixel here is a map pixel, flat colours, detail in the things he wears."""
from darkart import *

K, T, D = INK, '#dcac64', '#925c40'          # line and black cloth; the coat and its shadow
C, R = '#f0905a', '#9c402e'                  # coppers and their edges
W, S = '#f4f6ff', '#8e98c8'                  # the paint job
H = '#46346e'                                # the hat, where light gets to it
PAL = dict(k=K, t=T, d=D, c=C, r=R, w=W, s=S, h=H)


class Room(Pix):
    """A canvas with a margin, so a hand can go left of nothing."""
    X, Y = 6, 8

    def __init__(self, w, h):
        super().__init__(w, h)

    def rect(self, x, y, w, h, col): super().rect(x + self.X, y + self.Y, w, h, col)
    def dot(self, x, y, col): super().dot(x + self.X, y + self.Y, col)
    def poly(self, pts, col): super().poly([(x + self.X, y + self.Y) for x, y in pts], col)
    def line(self, pts, col, width=1): super().line([(x + self.X, y + self.Y) for x, y in pts], col, width)


def piece(p, pts, col, on=(), line=K, smooth=True):
    """A flat shape with a line round it. <on>: (points, colour) drawn on it, kept inside."""
    q = Room(p.w, p.h)
    q.poly(curve(pts + [pts[0]], 8) if smooth else pts, col)
    mask = q.im.getchannel('A')
    for shape, tone in on:
        o = Room(p.w, p.h)
        o.line(shape, tone) if len(shape) == 2 else o.poly(shape, tone)
        q.im.paste(o.im, (0, 0), Image.composite(o.im.getchannel('A'), Image.new('L', o.im.size, 0), mask))
    if line:
        q.outline(line)
    p.im.alpha_composite(q.im)


def copper(p, x, y, w):
    """One of them, seen from the edge."""
    p.rect(x - 1, y, w + 2, 2, K); p.rect(x, y - 1, w, 4, K)
    p.rect(x, y, w, 1, C); p.rect(x, y + 1, w, 1, R)
    p.rect(x + w - 2, y, 1, 1, R); p.dot(x + 1, y + 1, C)


def stack(p, coins, y):
    """From the bottom up: (x, width) each."""
    for x, w in coins:
        copper(p, x, y, w); y -= 3


# A copper seen half from the side, for a foot on its toes
TOE = ['..kkkk..', '.krcccck', 'krrkccck', 'krcckcck', 'kcccccrk', '.kcccrk.', '..kkkk..']
HAT = [
        '.............kkkk...........',
        '.........kkkkhhhhkkk........',
        '........khhhhkkhhhhhkk......',
        '.......khhhhkkkkhhhkkkk.....',
        '.......khhkkkkkkkkkkkkk.....',
        '......kccccckkkkkkkkkkkk....',
        '......krccccccccccrrrkkk....',
        '..kkkkkkrrrcccccrrrrkkkkkkk.',
        '.khhhhhkkkkkkkkkkkkkkkkkkkhk',
        'khhkkkkhhhhhhhhhkkkkkkkhhkk.',
        '.kkkkkkkkkkkkkkhhhhhhhhkk...',
        '........kkkkkkkkkkkkkkk.....']
FACES = [
    ['..kkkkk..', '.kcccccr.', 'kcwkcwkrk', 'kcwkcwkrk', 'kcccccrrk', 'kcckkcrrk', '.krrrrrk.', '..kkkkk..'],
    ['..kkkkk..', '.kckcckr.', 'kcckckcrk', 'kccccccrk', 'kckkkkcrk', 'kckwwkrrk', '.krrrrrk.', '..kkkkk..'],
    ['..kkkkk..', '.kcccccr.', 'kkkckkcrk', 'kccccccrk', 'kccccccrk', 'kckkkkrrk', '.krrrrrk.', '..kkkkk..'],
]
CLAW = ['..kk..kk.....', '.kcck.kcck...', '.krrk.krrkkk.', '.kcck.kcckcck', '.krrkkkrrkrrk', 'kkcckkcckkcck', 'cckrrkrrkcrrk', 'rrkccccccccrk', 'kcccckcccrrk.', '.krccckcrrk..', '..kkrrrrkk...', '....kkkk.....']


def calm(k=0):
    p = Room(66, 80)
    # legs
    # legs: one bends, the other's on tiptoe behind, and one of them is slipping
    stack(p, [(35, 8), (32, 9), (31, 8), (32, 9)], 62)
    p.art(37, 61, TOE, PAL)
    stack(p, [(12, 12), (14 - k, 9), (15 - k, 10), (18, 9), (19, 9)], 65)
    # the coat, its tail blown out behind
    piece(p, [(20, 34), (30, 32), (38, 35), (40, 42), (39, 47), (43, 52), (51, 55), (44, 57), (41, 59), (36, 56), (32, 60), (26, 56), (21, 58), (15, 57), (18, 50), (19, 45), (18, 39)], T, [
        ([(39, 48), (42, 53), (51, 56), (44, 58), (38, 55)], D),            # inside of the tail
        ([(18, 34), (40, 34), (39, 39), (30, 41), (24, 38), (18, 39)], D),  # under the collar
        ([(33, 50), (36, 58), (33, 60)], D), ([(29, 53), (29, 62), (27, 62)], D), ([(20, 50), (20, 58), (18, 62), (17, 56)], D),
        ([(24, 38), (23, 61)], K),
    ])
    # belt, knotted, ends hanging
    p.art(18, 46, ['kkkkkkkkkkkkkkkkkkkkkk', 'dddddddddddddddddddddk', 'dtdddddddddddddddddddk', 'kkkkkkkkkkkkkkkkkkkkkk'], PAL)
    p.art(23, 45, ['.kkkkkk', 'kttkdtk', 'ktdkttk', '.kkkkkk', '.ktkdk.', 'ktdkkdk', 'ktk.kdk', 'kdk.kdk', '.k...k.'], PAL)
    # a pocket with somebody looking out
    p.art(31, 48, ['..kkkk...', '.kcccckk.', 'kcwkcwkck', 'kcwkcwkrk', 'kkkkkkkkk', 'kttttttdk', 'kdttttddk', '.kdddddk.', '..kkkkk..'], PAL)
    p.dot(26, 53, W); p.dot(26, 54, S)
    # neck
    stack(p, [(23, 11), (21, 10), (22, 12), (18 - k, 10), (19 - k, 11), (16 - k, 10)], 36)
    # collar, up
    piece(p, [(32, 40), (30, 34), (33, 27), (39, 29), (40, 36)], T, [([(33, 27), (36, 34), (32, 41), (28, 36)], D)], smooth=False)
    piece(p, [(23, 42), (17, 38), (14, 30), (18, 29), (22, 35), (26, 38)], T, [([(18, 28), (22, 35), (26, 38), (24, 40), (19, 35)], D)], smooth=False)
    piece(p, [(26, 38), (33, 36), (37, 37), (31, 45), (28, 43), (28, 41)], T, [([(37, 37), (31, 45), (31, 42)], D)], smooth=False)
    # the arm that's selling you something
    piece(p, [(20, 37), (24, 41), (23, 48), (17, 52), (10, 51), (8, 47), (14, 46), (17, 41)], T, [
        ([(24, 41), (23, 49), (17, 53), (9, 52), (12, 49), (18, 48)], D), ([(17, 45), (20, 47)], K), ([(18, 43), (21, 44)], D)])
    piece(p, [(11, 44), (13, 50), (10, 53), (7, 47)], T, [([(12, 48), (10, 53), (8, 51)], D)], smooth=False)
    p.art(0, 40 - k, ['.kk..kk..', 'kcckkcck.', 'krrkkrrk.', 'kcck.kcck', '.krrkkrrk', 'kkcccccck', 'ckkrccccr', 'rcrkccccr', '.kkkrrrrk', '....kkkk.'], PAL)
    # head: a copper with a coat of paint
    x, y = 9 - k, 11 + k
    p.art(x, y, [
        '......kkkkkk......',
        '....kkwwwwwwkk....',
        '...kwwwwwwwwwsk...',
        '..kwwsssssssswsk..',
        '.kwwswwwwwwwwswsk.',
        '.kwswwwwwwwwwwssk.',
        'kwwkkwwwwkkwwwswsk',
        'kwwkkwwwwkkswwwssk',
        'kwwkkwwwwkkswwwssk',
        'kwwkkwwwwkkswwwsrk',
        'kwswwwwwwwwwwwwsck',
        'kwwkkwwkkwwkwwscrk',
        '.kwswkkwwkkwwwccrk',
        '.kwwswwwwwwwscrck.',
        '..kwwsssswwcccrk..',
        '...kswwwwsccrrk...',
        '....kksssrrrkk....',
        '......kkkkkk......'], PAL)
    # the arm holding the hat on
    piece(p, [(33, 36), (37, 42), (43, 40), (45, 33), (41, 24), (36, 17), (31, 20), (34, 27), (36, 32)], T, [
        ([(37, 43), (44, 40), (46, 33), (41, 23), (39, 25), (41, 32), (39, 37), (34, 38)], D), ([(35, 31), (39, 33)], K), ([(35, 28), (40, 28)], D), ([(35, 35), (38, 36)], K)])
    # hat
    p.art(3 - k, 3 + k, HAT, PAL)
    piece(p, [(29, 18), (36, 15), (41, 22), (33, 25)], T, [([(41, 22), (33, 25), (35, 22), (38, 17)], D)], smooth=False)
    p.art(23 - k, 9 + k, ['..kkkkk..kk.', '.kcrccrckcck', '.kkkkkkcckrk', 'kcrcrccrkcck', '.kkkkkkcccrk', 'kcrcrccrccrk', '.kkkkkkccrk.', '..kcrccrrk..', '...kkkkkk...'], PAL)
    return p


def riled(k=0):
    p = Room(66, 80)
    stack(p, [(38, 12), (39, 9), (36, 10), (36, 8), (33, 9)], 65)
    stack(p, [(6, 12), (9, 9), (9, 10), (13, 8), (14, 9)], 65)
    # the coat's open, and there's everybody
    piece(p, [(22, 34), (30, 32), (37, 34), (42, 41), (44, 49), (53, 53), (55, 57), (46, 59), (41, 57), (12, 57), (4, 59), (8, 53), (13, 48), (16, 40)], D, [
        ([(42, 42), (45, 50), (55, 54), (55, 60), (41, 60)], T), ([(15, 42), (12, 49), (3, 60), (15, 60)], T),
        ([(43, 49), (47, 56), (46, 60), (42, 60)], D), ([(12, 52), (10, 59), (13, 59)], D)])
    piece(p, [(23, 36), (35, 36), (40, 44), (41, 57), (34, 60), (27, 58), (20, 60), (14, 57), (17, 45)], K)
    for n, (x, y) in enumerate([(20, 49), (28, 51), (35, 47), (17, 42), (26, 43), (33, 39), (24, 35)]):
        p.art(x, y + (n + k) % 2, FACES[n % 3], PAL)
    piece(p, [(39, 38), (45, 47), (45, 58), (40, 59), (40, 48), (35, 40)], T, [([(39, 42), (42, 49), (42, 60), (39, 60)], D)], smooth=False)
    piece(p, [(18, 38), (12, 47), (12, 58), (16, 59), (17, 48), (23, 40)], T, [([(20, 42), (16, 49), (15, 60), (19, 60)], D)], smooth=False)
    stack(p, [(24, 11), (22, 10), (24, 11), (20, 11), (21, 10), (17, 10), (18, 9)], 36)
    piece(p, [(31, 41), (31, 35), (35, 29), (41, 32), (41, 38)], T, [([(35, 29), (37, 36), (32, 42), (29, 37)], D)], smooth=False)
    piece(p, [(25, 41), (18, 39), (13, 32), (18, 30), (23, 35)], T, [([(18, 29), (23, 35), (26, 41), (19, 36)], D)], smooth=False)
    # head: more paint off, jaw open
    p.art(8, 9 - k, [
        '......kkkkkk......', '....kkwwwwwwkk....', '...kwwwwwwwwcrk...', '..kwwsssssssccrk..', '.kwkkwwwwwwkkccrk.', '.kwskkwwwwkkwcwsk.',
        'kwwwskkwwkkwwwswsk', 'kwswwkkwwkkwwwwssk', 'kwswwwwwwwwwwwwssk', 'kwkkkkkkkkkkkwwsrk', 'kckwkwwkwkwwkwwsck', 'kckkkkkkkkkkkwcsck',
        '.kckrrrrrrrkwwccrk', '.kckkwkwwkkkwscrk.', '..kcckkkkkccccrk..', '...kcccccsccrrk...', '....kkccrrrrkk....', '......kkkkkk......'], PAL)
    # arms up, coppers for claws
    piece(p, [(35, 37), (40, 41), (46, 38), (50, 31), (50, 24), (44, 23), (43, 30), (39, 33)], T, [
        ([(40, 42), (46, 39), (51, 31), (51, 23), (47, 23), (47, 31), (42, 37), (36, 38)], D), ([(43, 31), (46, 33)], K), ([(41, 34), (44, 36)], K)])
    piece(p, [(42, 26), (43, 20), (53, 21), (52, 28)], T, [([(48, 20), (53, 21), (52, 29), (46, 27)], D)], smooth=False)
    p.art(42, 9 + k, CLAW, PAL)
    piece(p, [(20, 37), (17, 44), (8, 45), (1, 41), (-1, 34), (4, 33), (8, 38)], T, [
        ([(20, 39), (17, 45), (8, 46), (0, 41), (6, 42), (13, 41)], D), ([(5, 40), (8, 38)], K)])
    piece(p, [(-4, 35), (-3, 29), (7, 29), (6, 36)], T, [([(3, 28), (7, 29), (6, 36), (1, 36)], D)], smooth=False)
    p.art(-5, 18 + (1 - k), [r[::-1] for r in CLAW], PAL)
    p.art(5, -6 + 2 * k, HAT, PAL)
    return p


def frames():
    """Calm, calm, riled, riled, without the empty edge they share."""
    four = [calm(), calm(1), riled(), riled(1)]
    boxes = [q.im.getbbox() for q in four]
    box = (min(b[0] for b in boxes), min(b[1] for b in boxes), max(b[2] for b in boxes), max(b[3] for b in boxes))
    for q in four:
        q.im = q.im.crop(box); q.w, q.h = q.im.size
    return four


if __name__ == '__main__':
    import os
    sheet(frames(), os.path.join(os.path.dirname(os.path.abspath(__file__)), '../../DarkWorld/Foes/Hoard/Silver.png'), 9, times=2)

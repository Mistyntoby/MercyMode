"""Mr. Silver, by the drawing guide: a pixel here is a map pixel, flat colours, detail in the things he wears."""
from darkart import *

K, T, D = INK, '#dcac64', '#925c40'          # line and black cloth; the coat and its shadow
C, R = '#f0905a', '#9c402e'                  # coppers and their edges
W, S = '#f4f6ff', '#8e98c8'                  # the paint job
H = '#46346e'                                # the hat, where light gets to it
PAL = dict(k=K, t=T, d=D, c=C, r=R, w=W, s=S, h=H)


class Room(Pix):
    """A canvas with a margin, so a hand can go left of nothing."""
    X, Y = 18, 8

    def __init__(self, w, h):
        super().__init__(w, h)

    def rect(self, x, y, w, h, col): super().rect(x + self.X, y + self.Y, w, h, col)
    def dot(self, x, y, col): super().dot(x + self.X, y + self.Y, col)
    def poly(self, pts, col): super().poly([(x + self.X, y + self.Y) for x, y in pts], col)
    def line(self, pts, col, width=1): super().line([(x + self.X, y + self.Y) for x, y in pts], col, width)


def piece(p, pts, col, on=(), line=K, smooth=True, soft=True):
    """A flat shape with a line round it. <on>: (points, colour) drawn on it, kept inside.
    <soft>: where it lies on the same cloth its line is only a fold, so a sleeve grows out of a shoulder. The dark line is
    for the outside of him, and for where a limb crosses something that isn't coat."""
    q = Room(p.w, p.h)
    q.poly(curve(pts + [pts[0]], 8) if smooth else pts, col)
    mask = q.im.getchannel('A')
    for shape, tone in on:
        o = Room(p.w, p.h)
        o.line(shape, tone) if len(shape) == 2 else o.poly(shape, tone)
        q.im.paste(o.im, (0, 0), Image.composite(o.im.getchannel('A'), Image.new('L', o.im.size, 0), mask))
    if line:
        edge = q.im.copy()
        q.outline(line)
        if soft:
            cloth = {c(T), c(D)}
            for y in range(p.h):
                for x in range(p.w):
                    if q.im.getpixel((x, y))[3] and not edge.getpixel((x, y))[3] and p.im.getpixel((x, y)) in cloth:
                        q.im.putpixel((x, y), c(D))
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


def dip(r):
    """The hat with the front of its brim a pixel lower."""
    return [(r[j - 1][:8] if j > 7 else r[j][:8]) + r[j][8:] for j in range(len(r))] + [r[-1][:8] + '.' * (len(r[0]) - 8)]


def calm(k=0):
    p = Room(84, 80)
    # the far arm goes behind him: shoulder, elbow out to the side, palm up. That's the one that's selling you something
    piece(p, [(23, 32), (15, 34), (10, 38), (5, 42), (0, 38), (-2, 42), (5, 49), (8, 49), (14, 44), (22, 44)], T, [
        ([(23, 36), (15, 39), (9, 45), (6, 45), (-2, 41), (-2, 44), (6, 51), (23, 47)], D), ([(4, 43), (6, 46)], K), ([(17, 34), (22, 37), (17, 44)], D)])
    piece(p, [(1, 36), (-4, 42), (0, 45), (5, 40)], T, [([(3, 38), (-2, 44), (1, 46), (6, 40)], D)], smooth=False)
    p.art(-10, 33 - k, ['.kk.kk....', 'kcckcck...', 'krrkrrk.k.', '.kcckcckck', '.krrkrrkck', 'kkkcccccrk', 'cckkccccrk', 'krcccccrk.', '.kkrrrrk..', '...kkkk...'], PAL)
    # legs: one bends, the other's on tiptoe behind, and one of them is slipping
    stack(p, [(12, 12), (14 - k, 9), (15 - k, 10), (18, 9), (19, 9)], 65)
    stack(p, [(35, 8), (32, 9), (31, 8), (32, 9)], 62)
    p.art(37, 61, TOE, PAL)
    # the coat, its tail blown out behind
    piece(p, [(20, 34), (30, 32), (38, 35), (40, 42), (39, 47), (43, 52), (51, 55), (44, 57), (41, 59), (36, 56), (32, 60), (26, 56), (21, 58), (15, 57), (18, 50), (19, 45), (18, 39)], T, [
        ([(39, 48), (42, 53), (51, 56), (44, 58), (38, 55)], D),            # inside of the tail
        ([(18, 34), (40, 34), (39, 39), (30, 41), (24, 38), (18, 39)], D),  # under the collar
        ([(33, 50), (36, 58), (33, 60)], D), ([(29, 53), (29, 62), (27, 62)], D), ([(20, 50), (20, 58), (18, 62), (17, 56)], D),
    ])
    # one lapel, all the way down, and a belt under it
    p.rect(19, 46, 21, 2, D); p.rect(19, 48, 21, 1, K)
    p.line([(28, 43), (25, 49), (24, 58)], K); p.line([(27, 44), (24, 49), (23, 56)], D)
    # a pocket with somebody looking out
    p.art(31, 48, ['..kkkk...', '.kcccckk.', 'kcwkcwkck', 'kcwkcwkrk', 'kkkkkkkkk', 'kttttttdk', 'kdttttddk', '.kdddddk.', '..kkkkk..'], PAL)
    p.dot(21, 51, W); p.dot(21, 52, S)
    # neck
    stack(p, [(23, 11), (21, 10), (22 + 2 * k, 12), (18 - k, 10), (19 - k, 11), (16 - k, 10)], 36)
    # collar, up
    piece(p, [(32, 40), (30, 34), (33, 27), (39, 29), (40, 36)], T, [([(33, 27), (36, 34), (32, 41), (28, 36)], D)], smooth=False)
    piece(p, [(23, 42), (17, 38), (14, 30), (18, 29), (22, 35), (26, 38)], T, [([(18, 28), (22, 35), (26, 38), (24, 40), (19, 35)], D)], smooth=False)
    piece(p, [(26, 38), (33, 36), (37, 37), (31, 45), (28, 43), (28, 41)], T, [([(37, 37), (31, 45), (31, 42)], D)], smooth=False)
    # head: a copper with a coat of paint
    x, y = 9 - k, 11 + k
    p.art(x, y, [
        '.....kkkkkk.......',
        '...kkwwwwwwkkk....',
        '..kwwwwwwwwwssk...',
        '.kwwssssssswwssk..',
        '.kwswwwwwwwwswssk.',
        'kwwswwwwwwwwwsssk.',
        'kwwkkwwwwkkwwsswk.',
        'kwwkkwwwwkkswwsssk',
        'kwskkwwwwkkswwsssk',
        '.kwkkwwwwkkswwssrk',
        'kwswwwwwwwwwwsssck',
        'kwwkkwwkkwwkwsscrk',
        'kwwswkkwwkkwwsccrk',
        '.kswwwwwwwwsscrck.',
        '..kswsssswscccrk..',
        '...ksswsssccrrk...',
        '....kkkkkkkkkk....'], PAL)
    # the near arm, holding the hat on: up to a sharp elbow, and back
    piece(p, [(31, 37), (35, 42), (41, 40), (47, 35), (53, 28), (52, 26), (46, 20), (41, 15), (37, 19), (42, 25), (44, 28), (39, 31), (34, 33)], T, [
        ([(35, 43), (41, 41), (47, 36), (54, 28), (47, 20), (45, 22), (49, 28), (44, 33), (38, 37), (32, 38)], D), ([(43, 28), (46, 30)], K), ([(45, 25), (48, 26)], K)])
    # hat
    p.art(3 - k, 3 + k, dip(HAT) if k else HAT, PAL)
    piece(p, [(31, 18), (37, 12), (43, 17), (37, 24)], T, [([(43, 17), (37, 24), (36, 20), (41, 15)], D)], smooth=False)
    p.art(24 - k, 9 + k, ['..kkkkk..kk.', '.kcrccrckcck', '.kkkkkkcckrk', 'kcrcrccrkcck', '.kkkkkkcccrk', 'kcrcrccrccrk', '.kkkkkkccrk.', '..kcrccrrk..', '...kkkkkk...'], PAL)
    return p


def riled(k=0):
    p = Room(84, 80)
    # the far arm first
    piece(p, [(24, 33), (17, 34), (9, 37), (6, 33), (3, 26), (-2, 28), (0, 36), (3, 43), (6, 45), (14, 43), (24, 43)], T, [
        ([(24, 37), (14, 39), (7, 41), (4, 37), (0, 29), (-3, 28), (0, 37), (5, 47), (25, 46)], D), ([(5, 38), (8, 36)], K), ([(5, 41), (8, 40)], K)])
    piece(p, [(-4, 24), (4, 22), (6, 28), (-2, 30)], T, [([(1, 22), (5, 22), (7, 28), (2, 30)], D)], smooth=False)
    p.art(-7, 13 + (1 - k), [r[::-1] for r in CLAW], PAL)
    stack(p, [(6, 12), (9, 9), (9, 10), (13, 8), (14, 9)], 65)
    stack(p, [(38, 12), (39, 9), (36, 10), (36, 8), (33, 9)], 65)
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
        '.....kkkkkk.......', '...kkwwwwwwkkk....', '..kwwwwwwwwscck...', '.kwwsssssswsccrk..', '.kwkkwwwwwwkkccrk.', '.kwskkwwwwkkwcwsk.',
        'kwwwskkwwkkwwwswsk', 'kwswwkkwwkkwwwwssk', 'kwswwwwwwwwwwwwssk', 'kwkkkkkkkkkkkwwsrk', 'kckwkwwkwkwwkwwsck', 'kckkkkkkkkkkkwcsck',
        '.kckrrrrrrrkwwccrk', '.kckkwkwwkkkwscrk.', '..kcckkkkkccccrk..', '...kcccccsccrrk...', '....kkccrrrrkk....', '......kkkkkk......'], PAL)
    # arms up, coppers for claws
    piece(p, [(35, 33), (41, 34), (47, 36), (49, 31), (50, 23), (55, 24), (55, 33), (53, 41), (51, 43), (44, 43), (35, 41)], T, [
        ([(35, 40), (44, 40), (50, 39), (52, 32), (53, 23), (57, 24), (56, 35), (52, 45), (35, 45)], D), ([(48, 36), (51, 38)], K), ([(46, 39), (49, 40)], K)])
    piece(p, [(48, 25), (49, 19), (57, 20), (57, 27)], T, [([(54, 19), (58, 20), (58, 27), (53, 27)], D)], smooth=False)
    p.art(46, 8 + k, CLAW, PAL)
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

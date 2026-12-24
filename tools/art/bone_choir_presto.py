"""
Presto, the metronome: the wooden wedge itself, with its scale down the front and the rod swinging in it. The weight on the rod is
its head, one of the Dungeon's spiked balls. It marches on the spot, and winds itself up with one hand.
  python3 -B tools/art/bone_choir_presto.py [preview.png]
"""
import os, sys
from small import *

INK, IVORY, RED, REDD = '#120c22', '#e9dfc6', '#cf3754', '#8e2448'
WOOD, WOOD2, WOOD3, GRAIN, WLINE = '#a5653f', '#85492f', '#643426', '#b47249', '#3a1c1c'
IRON, IRON2, IRON3, ILINE = '#7d86a6', '#5f6786', '#454b68', '#1d2036'
GOLD, GOLD2, GLINE = '#d9a848', '#a0702f', '#4a2c18'
HAND, HAND2 = '#e6d8bc', '#b7a48e'


def part(p, draw, line):
    """One stuff with its own dark round it: draw paints on a clean sheet."""
    q = Draw(p.w, p.h); draw(q); q.p.outline(line); p.p.im.alpha_composite(q.p.im)


def hand(p, x, y):
    part(p, lambda q: (q.box(x, y, 4, 4, HAND), q.box(x + 3, y + 1, 1, 3, HAND2), q.box(x, y + 3, 4, 1, HAND2)), '#3b2a36')


def presto(f):
    riled, u = f >= 2, f % 2
    p = Draw(46, 57)
    # the key in its side, going round
    ky = 28 + (u if not riled else -u)
    part(p, lambda q: (q.box(33, 30, 6, 2, GOLD2), q.box(39, ky - 3, 3, 4, GOLD), q.box(39, ky + 3, 3, 4, GOLD2), q.box(39, ky + 1, 2, 2, GOLD)), GLINE)
    # stubby feet: one down, one up, as on parade
    lift = (3, 0) if f in (0, 3) else (0, 3)
    for x, up in zip((13, 25), lift):
        part(p, lambda q: (q.box(x + 1, 44 - up, 4, 4, WOOD2), q.box(x - 2, 48 - up, 8, 3, WOOD3)), WLINE)
    # the drumstick, then the wedge with both arms in one piece
    sy = 21 if riled else 31 + u
    part(p, lambda q: q.path([(2, sy - 7), (8, sy + 2)], GOLD), GLINE); part(p, lambda q: q.box(1, sy - 9, 3, 3, HAND), GLINE)

    def body(q):
        q.fill([(17, 15), (27, 15), (35, 44), (9, 44)], WOOD)
        # (its shadow side, and a foot to stand on)
        q.fill([(25, 15), (27, 15), (35, 44), (30, 44)], WOOD2); q.box(8, 41, 28, 4, WOOD2); q.box(30, 41, 6, 4, WOOD3)
        near = [(14, 28), (9, 31 if not riled else 29), (8, sy + 2)]
        for pts, col in ((near, WOOD), ([(30, 27), (35, 28), (38, ky + 5)], WOOD2)):
            for (x0, y0), (x1, y1) in zip(pts, pts[1:]):
                n = max(abs(x1 - x0), abs(y1 - y0))
                for i in range(n + 1): q.box(round(x0 + (x1 - x0) * i / n) - 1, round(y0 + (y1 - y0) * i / n) - 1, 3, 3, col)
        q.path([(18, 17), (15, 26)], GRAIN); q.path([(12, 34), (11, 39)], WOOD2); q.path([(31, 33), (32, 38)], WOOD3)
    part(p, body, WLINE)
    # under the near arm, where it lies on the wood
    p.path([(12, 31), (15, 30)], WOOD3); p.path([(8, 41), (35, 41)], WLINE)
    # the slot down its front, with the marks it goes by, and the rod in it
    p.fill([(20, 18), (25, 18), (28, 39), (17, 39)], WLINE); p.fill([(21, 19), (24, 19), (26, 38), (18, 38)], IVORY)
    for i, y in enumerate(range(21, 38, 3)): p.box(20 - i // 3, y, 2, 1, WLINE); p.box(24 + i // 3, y, 2, 1, WLINE)
    hx, hy = ((29 + u, 7 + u) if riled else (16 - u, 7 + u))
    for d, col in ((-1, ILINE), (0, IRON), (1, IRON3), (2, ILINE)): p.path([(22 + d, 37), (hx + d, hy + 4)], col)
    part(p, lambda q: q.box(21, 36, 4, 3, GOLD), GLINE)
    hand(p, 6, sy); hand(p, 37, ky + 4)

    # the weight: short spikes, then the face (it's higher than the rest)
    q = Draw(46, 62); q.p.im.alpha_composite(p.p.im, (0, 5)); p, hy = q, hy + 5
    def ball(q):
        for dx, dy in ((0, -1), (1, -1), (1, 0), (1, 1), (-1, 1), (-1, 0), (-1, -1)):
            for r, wide in ((5, 1), (6, 1), (7, 1), (8, 0), (9, 0)):
                r = r + (dy == 0) if dx * dy == 0 else r - 1
                q.box(hx + dx * r - wide, hy + dy * r - wide, 1 + 2 * wide, 1 + 2 * wide, IRON3 if dx > 0 or dy > 0 else IRON2)
        for y in range(-7, 8):
            for x in range(-8, 9):
                if x * x / 60 + y * y / 44 <= 1: q.dots(IRON3 if x + y > 7 else IRON2 if x + y > 2 else IRON, (hx + x, hy + y))
    part(p, ball, ILINE)
    ey = hy - 3
    for x, w in ((hx - 6, 4), (hx + 1, 5)):
        p.box(x, ey - 1, w, 1, ILINE); p.box(x, ey, w, 3, '#e2def2'); p.box(x + w // 2 - 1, ey + (0 if riled else 1), 2, 2, RED if riled else INK)
    if riled:
        p.path([(hx - 7, ey - 2), (hx - 3, ey)], ILINE); p.path([(hx + 6, ey - 2), (hx + 1, ey)], ILINE)
        p.box(hx - 5, hy + 2, 9, 4, INK); p.box(hx - 4, hy + 2, 7, 1, IVORY); p.box(hx - 4, hy + 5, 7, 1, IVORY); p.box(hx - 2, hy + 4, 4, 1, REDD)
    else:
        p.box(hx - 4, hy + 2, 8, 3, INK); p.box(hx - 3, hy + 3, 6, 1, IVORY); p.dots(INK, (hx - 1, hy + 3), (hx + 1, hy + 3))
    return p


if __name__ == '__main__':
    here = os.path.dirname(os.path.abspath(__file__)); ims = [presto(f).p.im for f in range(4)]; w, h = ims[0].size
    low = max(i.getbbox()[3] for i in ims); s = Image.new('RGBA', (w * 3, h * 12), (0, 0, 0, 0)); show = Image.new('RGBA', (w * 4 + 90, h + 4), c('#5c5880'))
    for i, im in enumerate(ims):
        t = Image.new('RGBA', (w, h), (0, 0, 0, 0)); t.alpha_composite(im.crop((0, 0, w, low)), (0, h - low)); s.paste(t.resize((w * 3, h * 3), 0), (0, i * h * 3)); show.alpha_composite(t, (2 + i * w, 2))
    s.save(f'{here}/../../DarkWorld/Foes/BoneChoir/Presto.png')
    b = ims[0].getbbox(); print('map px', (b[2] - b[0]) * 1.5, (b[3] - b[1]) * 1.5, 'colours', len({q for q in ims[0].getdata() if q[3]}))
    if len(sys.argv) > 1:
        x = w * 4 + 6
        for n in ("Mori", "Tibias"):
            m = Image.open(f'{here}/../../DarkWorld/Foes/BoneChoir/{n}.png').convert('RGBA'); m = m.crop((0, 0, m.width, m.height // 4)); m = m.resize((m.width // 3, m.height // 3), 0); show.alpha_composite(m, (x, h + 2 - m.height)); x += m.width + 2
        show.resize((show.width * 5, show.height * 5), 0).save(sys.argv[1])

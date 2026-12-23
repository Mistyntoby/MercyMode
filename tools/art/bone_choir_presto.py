"""
Presto, the metronome: a case worn like a coat, open down the front, and for a neck the arm, with one of the Dungeon's spiked
balls on the end of it. It marches on the spot, and winds itself up with one hand.
  python3 -B tools/art/bone_choir_presto.py [preview.png]
"""
import os, sys
from small import *

WOOD = ['#1c1430', '#5d2f36', '#8c4a40', '#bb6f4c', '#e39b63', '#ffdf86']
IRON = ['#120c22', '#363d5c', '#59638a', '#8793b6', '#b9c4de', '#fffbec']
TEAL = ['#120c22', '#1a4a54', '#2a7274', '#46a294', '#8adcc0']
GOLD = ['#5d2f36', '#a06a30', '#dca244', '#ffdf86']
BOOT = ['#120c22', '#1c1430', '#4a4374', '#7a72ae']
INK, IVORY, RED, REDD = '#120c22', '#f4ead2', '#e23a58', '#8e2448'


GLOVE = [INK, IRON[4], IVORY, '#fffbec']


def blob(p, pts, ramp, **k):
    lit(p, lambda q: q.fill(pts, '#ffffff'), ramp, **k)


def tube(p, pts, w0, w1, ramp):
    lit(p, lambda q: q.limb(pts, w0, w1, ('#ffffff', '#ffffff'), line=None), ramp, flat=.8)


def presto(f):
    riled, u = f >= 2, f % 2
    p = Draw(48, 62); body = p; p = Draw(48, 54)
    # the key in its back, and the arm that's at it
    ky = 26 + (u if not riled else -u)
    p.box(36, 28, 5, 2, INK); p.box(36, 28, 4, 1, GOLD[2])
    blob(p, [(41, ky), (44, ky - 1), (45, ky + 3), (42, ky + 4)], GOLD); blob(p, [(41, ky + 5), (44, ky + 5), (45, ky + 9), (42, ky + 9)], GOLD); p.dots(INK, (43, ky + 2), (43, ky + 7))
    # legs: one down, one up at the knee, as on parade
    a, b = ((18, 46), (28, 43)) if (f in (0, 3)) else ((18, 43), (28, 46))
    for (x, foot) in (a, b):
        tube(p, [(x, 40), (x - (3 if foot < 45 else 0), 43 if foot < 45 else 44), (x, foot + 1)], 4, 3.6, TEAL)
        blob(p, [(x - 6, foot + 4), (x - 5, foot + 2), (x - 2, foot), (x + 2, foot), (x + 3, foot + 4), (x + 2, foot + 5), (x - 6, foot + 5)], BOOT)
    # the case, its hem swinging
    s = 1 if u else -1
    hem = [(9 + s, 42), (18 + s, 18), (30 - (1 if riled else 0), 18), (38 + s, 41), (31, 43), (24, 42), (16, 43)]
    blob(p, hem, WOOD, ball=(20, 26, 20, 22))
    # open down the front: red, then dark, with the marks it goes by
    p.fill([(21, 20), (26, 20), (31 + s, 41), (24, 41), (16 + s, 41)], REDD); p.fill([(22, 21), (25, 21), (29 + s, 41), (18 + s, 41)], '#1c1430')
    for i, y in enumerate((25, 29, 33, 37)): p.box(22 - i // 2, y, 3 + i // 2 * 2, 1, (GOLD[2], IVORY)[i % 2])
    p.path([(18 + s, 19), (11 + s, 40)], WOOD[5]); p.box(12 + s, 39, 3, 1, GOLD[3]); p.box(33, 39, 3, 1, GOLD[2])
    # its neck: the arm, from down inside the case
    hx, hy = ((35, 10 + u) if riled else (11 + u, 11 + u))
    for dx, col in ((-2, INK), (-1, IRON[4]), (0, IRON[3]), (1, IRON[2]), (2, INK)):
        p.path([(24 + dx, 38), (24 + dx, 17), (hx + 2 + dx, hy - 5)], col)
    # a collar on the top of the case
    blob(p, [(17, 19), (19, 16), (29, 16), (32, 19), (30, 21), (19, 21)], GOLD, ball=(22, 17, 9, 5))
    # sleeves: behind it to the key, and in front with a drumstick
    tube(p, [(31, 23), (36, 25), (40, ky + 4)], 5.4, 4, TEAL); blob(p, [(39, ky + 3), (42, ky + 2), (43, ky + 5), (40, ky + 6)], GLOVE)
    sy = 20 if riled else 29 + u
    p.path([(3, sy - 6), (9, sy + 2)], INK); p.path([(4, sy - 6), (10, sy + 2)], GOLD[3]); blob(p, [(2, sy - 8), (4, sy - 9), (5, sy - 7), (3, sy - 6)], GLOVE)
    tube(p, [(17, 23), (13, 28 if not riled else 26), (10, sy + 2)], 5.4, 4, TEAL); blob(p, [(7, sy + 1), (10, sy), (12, sy + 2), (10, sy + 4), (8, sy + 4)], GLOVE)
    body.p.im.alpha_composite(p.p.im, (0, 8)); p = body
    # the ball: spikes first
    for x, y, dx, dy in ((0, -9, 0, -1), (7, -6, 1, -1), (9, 0, 1, 0), (6, 7, 1, 1), (-6, 7, -1, 1), (-9, 1, -1, 0), (-7, -6, -1, -1)):
        x0, y0 = hx + x, hy + y
        n = (-dy, dx)
        blob(p, [(x0 - dx * 3 + n[0] * 2, y0 - dy * 3 + n[1] * 2), (x0 + dx * 2, y0 + dy * 2), (x0 - dx * 3 - n[0] * 2, y0 - dy * 3 - n[1] * 2)], IRON[:1] + IRON[2:])
    blob(p, [(hx + round(8 * math.cos(k / 24 * 2 * math.pi)), hy + round(8 * math.sin(k / 24 * 2 * math.pi))) for k in range(24)], IRON, ball=(hx - 1, hy - 1, 9.5, 9.5))
    # eyes wide open, never blinks; it's counting between its teeth
    ey = hy - 3
    for x, w in ((hx - 6, 4), (hx + 1, 5)):
        p.box(x - 1, ey - 1, w + 2, 5, INK); p.box(x, ey, w, 3, '#fffbec'); p.box(x + (0 if not riled else 1), ey + 1, 2, 2, INK if not riled else RED)
    if riled:
        p.fill([(hx - 7, ey - 2), (hx - 2, ey), (hx - 2, ey - 1), (hx - 6, ey - 3)], INK); p.fill([(hx + 6, ey - 2), (hx, ey), (hx, ey - 1), (hx + 5, ey - 3)], INK)
        p.box(hx - 5, hy + 2, 9, 4, INK); p.box(hx - 4, hy + 2, 7, 1, IVORY); p.box(hx - 4, hy + 5, 7, 1, IVORY); p.box(hx - 2, hy + 4, 4, 1, REDD)
    else:
        p.box(hx - 5, hy + 3, 8, 3, INK); p.box(hx - 4, hy + 4, 6, 1, IVORY); p.dots(INK, (hx - 2, hy + 4), (hx, hy + 4))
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
        for n, by in (('Mori', 48), ('Tibias', 30)):
            m = Image.open(f'{here}/../../DarkWorld/Foes/BoneChoir/{n}.png').convert('RGBA'); m = m.crop((0, 0, m.width, m.height // 4)); m = m.resize((m.width // 3, m.height // 3), 0); show.alpha_composite(m, (x, h + 2 - m.height)); x += m.width + 2
        show.resize((show.width * 5, show.height * 5), 0).save(sys.argv[1])

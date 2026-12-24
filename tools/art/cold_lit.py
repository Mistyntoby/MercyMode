"""
How Cold Storage's people are shaded: every stuff has five tones, light comes from above and in front (they look left), and the
lightest one is a single soft patch. Parts are laid over each other; a line only goes round the outside and under what overlaps.
"""
from darkart import *

# line, dark, shade, main, light
STUFF = dict(
    fur=('#43202c', '#8a4436', '#b8653f', '#de8d54', '#eda269'), cream=('#7a4a3c', '#b98663', '#d5a87d', '#ebcb9f', '#f5dab2'),
    wool=('#451028', '#82203e', '#b43049', '#d64559', '#e15c69'), snow=('#2f4678', '#7f8fc2', '#afbde4', '#dbe4f7', '#edf2fc'),
    carrot=('#5b3a3b', '#ae4f2c', '#d06c34', '#ea8f45', '#f6a75c'), wood=('#2c1b2a', '#5b3a3b', '#785043', '#94674f', '#94674f'),
    iron=('#1b1f3e', '#3b426a', '#545e8a', '#6f7aa5', '#6f7aa5'), steel=('#282d50', '#4f5785', '#707aa7', '#929dc4', '#929dc4'), ice=('#2f4678', '#4c86bd', '#70aed8', '#94d0ea', '#aee0f2'),
    bone=('#4a2f36', '#927d6b', '#b8a487', '#d5c5a3', '#d5c5a3'), navy=('#161938', '#283060', '#38437f', '#4c5b9e', '#4c5b9e'),
    pink=('#46133f', '#7d2867', '#b03f86', '#d9589c', '#e570ab'), beard=('#4a2f36', '#97402c', '#bf5b32', '#dc7c3e', '#e99251'),
    hide=('#2c1b2a', '#4a2f36', '#64423f', '#7e5649', '#7e5649'),
    dark=('#120c22', '#120c22', '#120c22', '#120c22', '#120c22'))


class Lit:
    def __init__(s, w, h):
        s.w, s.h, s.p = w, h, Pix(w, h)
        s.of = {}

    def _mask(s, pts, bend):
        q = Pix(s.w, s.h); q.poly([(int(x), int(y)) for x, y in (curve(list(pts) + [pts[0]], 8) if bend else pts)], '#ffffff')
        a = q.im.load(); return {(x, y) for y in range(s.h) for x in range(s.w) if a[x, y][3]}

    def part(s, pts, stuff, join=False, bend=False, less=0., line=True):
        """join: it grows out of what's under it, so there's no line between them, only a shadow underneath."""
        s.lay(s._mask(pts, bend), stuff, join, less, line)

    def lay(s, on, stuff, join=False, less=0., line=True):
        if not on:
            return
        t = STUFF[stuff]
        ys = [y for _, y in on]; top, bot = min(ys), max(ys)
        rows = {y: (min(x for x, j in on if j == y), max(x for x, j in on if j == y)) for y in set(ys)}
        n = object()
        for (x, y) in on:
            a, b = rows[y]
            v = (x - a + .5) / (b - a + 1) * .55 + (y - top + .5) / (bot - top + 1) * .5 + less
            tone = 4 if v < .24 and (x > a and y > top) else 3 if v < .58 else 2 if v < .82 else 1
            s._put(x, y, t[tone], n, stuff)
        # the outside of it
        if line:
            for (x, y) in on:
                for i, j in ((0, 1), (1, 0), (-1, 0), (0, -1)):
                    q = (x + i, y + j)
                    if q in on or not (0 <= q[0] < s.w and 0 <= q[1] < s.h):
                        continue
                    if q not in s.of:
                        s._put(*q, t[0], None, 'line')
                    elif s.of[q][1] != 'line' and (not join or (i, j) == (0, 1)):
                        # over something: a line in that stuff's dark, only underneath if it's grown together
                        under = s.of[q][1]
                        s._put(*q, STUFF[under][0 if not join else 1], None, 'line')

    def _put(s, x, y, col, n, stuff):
        s.p.dot(x, y, col); s.of[(x, y)] = (n, stuff)

    def arm(s, pts, w0, w1, stuff, join=True, less=0.):
        on = set(); c0 = curve(pts, 12)
        for i, (x, y) in enumerate(c0):
            r = (w0 + (w1 - w0) * i / max(1, len(c0) - 1)) / 2
            for j in range(int(y - r - 1), int(y + r + 2)):
                for k in range(int(x - r - 1), int(x + r + 2)):
                    if (k - x) ** 2 + (j - y) ** 2 <= r * r:
                        on.add((k, j))
        s.lay({q for q in on if 0 <= q[0] < s.w and 0 <= q[1] < s.h}, stuff, join, less)

    def box(s, x, y, w, h, stuff, tone):
        for j in range(y, y + h):
            for i in range(x, x + w):
                s._put(i, j, STUFF[stuff][tone] if not isinstance(tone, str) else tone, None, stuff)

    def rim(s, col):
        """A darker line round the outside of all of it, for somebody who has to stand out."""
        a = s.p.im.load(); at = lambda x, y: 0 <= x < s.w and 0 <= y < s.h and a[x, y][3] > 0
        for x, y in [(x, y) for y in range(s.h) for x in range(s.w) if at(x, y) and not (at(x - 1, y) and at(x + 1, y) and at(x, y - 1) and at(x, y + 1))]:
            s.p.dot(x, y, col)

    def dots(s, stuff, tone, *at):
        for x, y in at:
            s.box(x, y, 1, 1, stuff, tone)

    def path(s, pts, stuff, tone):
        for (x0, y0), (x1, y1) in zip(pts, pts[1:]):
            n = max(abs(x1 - x0), abs(y1 - y0), 1)
            for i in range(n + 1):
                s.box(round(x0 + (x1 - x0) * i / n), round(y0 + (y1 - y0) * i / n), 1, 1, stuff, tone)

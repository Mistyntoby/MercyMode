"""The brush Cold Storage is drawn with: a picture in the player's own pixels."""
import math
from darkart import *
K = '#120c22'


class Draw:
    """A picture in the player's pixels, at k times as many."""
    def __init__(s, w, h, k):
        s.k, s.w, s.h = k, w, h
        s.p = Pix(math.ceil(w * k), math.ceil(h * k))

    def q(s, v):
        return int(math.floor(v * s.k + .5))

    def pts(s, pts):
        return [(int(math.floor((x + .5) * s.k)), int(math.floor((y + .5) * s.k))) for x, y in pts] if s.k > 1 else [(int(x), int(y)) for x, y in pts]

    def box(s, x, y, w, h, col):
        x0, y0 = s.q(x), s.q(y)
        s.p.rect(x0, y0, max(1, s.q(x + w) - x0), max(1, s.q(y + h) - y0), col)

    def fill(s, pts, col, bend=False):
        s.p.poly(s.pts(curve(list(pts) + [pts[0]], 8) if bend else pts), col)

    def shape(s, pts, col, line=K, top=None, bend=False):
        """One tone with a line round it; the line is lighter where light falls."""
        q = Pix(s.p.w, s.p.h)
        q.poly(s.pts(curve(list(pts) + [pts[0]], 8)) if bend else s.pts(pts), col)
        src = q.im.copy()
        on = lambda x, y: 0 <= x < q.w and 0 <= y < q.h and src.getpixel((x, y))[3] > 0
        if line:
            for y in range(q.h):
                for x in range(q.w):
                    if not on(x, y):
                        if on(x, y - 1) or on(x + 1, y) or on(x - 1, y):
                            q.dot(x, y, line)
                        elif on(x, y + 1):
                            q.dot(x, y, top or line)
        s.p.im.alpha_composite(q.im)

    def slab(s, x, y, w, h, col, line=K, top=None):
        s.shape([(x + 1, y + 1), (x + w - 2, y + 1), (x + w - 2, y + h - 2), (x + 1, y + h - 2)], col, line, top) if s.k == 1 else s._slab(x, y, w, h, col, line, top)

    def _slab(s, x, y, w, h, col, line, top):
        x0, y0, x1, y1 = s.q(x), s.q(y), s.q(x + w), s.q(y + h)
        s.p.rect(x0 + 1, y0, x1 - x0 - 2, 1, top or line); s.p.rect(x0 + 1, y1 - 1, x1 - x0 - 2, 1, line)
        s.p.rect(x0, y0 + 1, 1, y1 - y0 - 2, line); s.p.rect(x1 - 1, y0 + 1, 1, y1 - y0 - 2, line)
        s.p.rect(x0 + 1, y0 + 1, x1 - x0 - 2, y1 - y0 - 2, col)

    def dots(s, col, *at):
        for x, y in at:
            s.box(x, y, 1, 1, col)

    def path(s, pts, col, bend=False):
        s.p.line(s.pts(curve(pts, 8) if bend else pts), col)

    def limb(s, pts, w0, w1, cloth, line=K, dark=None):
        """A bent tube, light on its upper left, one hard shadow under it."""
        mask = Pix(s.p.w, s.p.h)
        c0 = [((x + .5) * s.k, (y + .5) * s.k) for x, y in curve(pts, 10)]
        def run(p, off, col, less=0):
            for i, (x, y) in enumerate(c0):
                r = (w0 + (w1 - w0) * i / max(1, len(c0) - 1)) * s.k / 2 - less
                for yy in range(int(y - r - 1), int(y + r + 2)):
                    for xx in range(int(x - r - 1), int(x + r + 2)):
                        if (xx + .5 - x - off[0]) ** 2 + (yy + .5 - y - off[1]) ** 2 <= r * r:
                            p.dot(xx, yy, col)
        run(mask, (0, 0), cloth[1])
        inner = Pix(s.p.w, s.p.h); run(inner, (-.9 * s.k, -1.1 * s.k), cloth[0])
        for y in range(mask.h):
            for x in range(mask.w):
                if mask.im.getpixel((x, y))[3] and inner.im.getpixel((x, y))[3]:
                    mask.im.putpixel((x, y), inner.im.getpixel((x, y)))
        if line:
            mask.outline(line)
        s.p.im.alpha_composite(mask.im)

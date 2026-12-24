"""
The kit for drawing in the player's own pixels, 1.5 map pixels each: what nick picked for every Dark World. A picture is saved
at three times its size, since the game draws them all at half. Sizes and rules: docs/dark-chapters.md.
"""
import math, os
from darkart import *

W, L, M, D, X = '#efe6ff', '#c3b0f7', '#957ae0', '#604c99', '#3a2f62'   # violet: white, light, middle, dark, darkest
R, RD = '#d08cc0', '#8d5588'                                            # the second family: dusty rose
G, GD = '#e6b890', '#94687a'                                            # the one warm spot
K = '#120c22'
LINE, FAINT, FAR = '#7f6cbb', '#40356c', '#171229'                      # only drawn, on the black; and far away
TIMES = 3


class Draw:
    """A picture. Anything with a line round it needs a pixel to spare."""
    def __init__(s, w, h):
        s.w, s.h, s.p = w, h, Pix(w, h)

    @staticmethod
    def pts(pts, bend=False):
        return [(int(math.floor(x + .001)), int(math.floor(y + .001))) for x, y in (curve(list(pts), 8) if bend else pts)]

    def box(s, x, y, w, h, col):
        s.p.rect(round(x), round(y), max(1, round(w)), max(1, round(h)), col)

    def fill(s, pts, col, bend=False):
        s.p.poly(s.pts(list(pts) + [pts[0]], bend), col)

    def shape(s, pts, col, line=K, top=None, bend=False):
        """One tone with a line round it; the line can be lighter where light falls."""
        q = Pix(s.w, s.h)
        q.poly(s.pts(list(pts) + [pts[0]], bend), col)
        s._lined(q, line, top)

    def oval(s, x, y, w, h, col, line=K, top=None):
        q = Pix(s.w, s.h)
        for j in range(h):
            for i in range(w):
                if ((i + .5 - w / 2) / (w / 2)) ** 2 + ((j + .5 - h / 2) / (h / 2)) ** 2 <= 1.02:
                    q.dot(x + i, y + j, col)
        s._lined(q, line, top)

    def _lined(s, q, line, top):
        src = q.im.copy()
        on = lambda x, y: 0 <= x < q.w and 0 <= y < q.h and src.getpixel((x, y))[3] > 0
        for y in range(q.h if line else 0):
            for x in range(q.w):
                if not on(x, y):
                    if on(x, y - 1) or on(x + 1, y) or on(x - 1, y):
                        q.dot(x, y, line)
                    elif on(x, y + 1):
                        q.dot(x, y, top or line)
        s.p.im.alpha_composite(q.im)

    def slab(s, x, y, w, h, col, line=K, top=None):
        """A rectangle with its corners off, line and all inside its size."""
        s.shape([(x + 1, y + 1), (x + w - 2, y + 1), (x + w - 2, y + h - 2), (x + 1, y + h - 2)], col, line, top)

    def dots(s, col, *at):
        for x, y in at:
            s.p.dot(round(x), round(y), col)

    def path(s, pts, col, bend=False):
        s.p.line(s.pts(pts, bend), col)

    def art(s, x, y, rows, pal):
        s.p.art(x, y, rows, pal)

    def limb(s, pts, w0, w1, cloth, line=K):
        """A bent tube, light on its upper left, one hard shadow under it."""
        mask, inner = Pix(s.w, s.h), Pix(s.w, s.h)
        mid = [(x + .5, y + .5) for x, y in curve(pts, 10)]
        def run(p, off, col):
            for i, (x, y) in enumerate(mid):
                r = (w0 + (w1 - w0) * i / max(1, len(mid) - 1)) / 2
                for yy in range(int(y - r - 1), int(y + r + 2)):
                    for xx in range(int(x - r - 1), int(x + r + 2)):
                        if (xx + .5 - x - off[0]) ** 2 + (yy + .5 - y - off[1]) ** 2 <= r * r:
                            p.dot(xx, yy, col)
        run(mask, (0, 0), cloth[1]); run(inner, (-.9, -1.1), cloth[0])
        for y in range(mask.h):
            for x in range(mask.w):
                if mask.on(x, y) and inner.on(x, y):
                    mask.im.putpixel((x, y), inner.im.getpixel((x, y)))
        if line:
            mask.outline(line)
        s.p.im.alpha_composite(mask.im)


LIGHT = (-.48, -.62, .62)               # from the upper front: everybody looks to the left


def lit(p, draw, ramp, ball=None, line=True, soft=0., flat=1.):
    """
    One stuff, rounded: what draw(q) paints, in the tones of ramp (dark to light, the first one its own line). The light falls
    on it as on a ball in the middle of it, or the given one (x, y, half its width, half its height); flat: less than a ball.
    """
    q = Draw(p.w, p.h); draw(q)
    on = [(x, y) for y in range(p.h) for x in range(p.w) if q.p.on(x, y)]
    x0, x1, y0, y1 = min(x for x, _ in on), max(x for x, _ in on), min(y for _, y in on), max(y for _, y in on)
    cx, cy, rx, ry = ball or ((x0 + x1) / 2, (y0 + y1) / 2, (x1 - x0) / 2 + 1.2, (y1 - y0) / 2 + 1.2)
    for x, y in on:
        nx, ny = (x - cx) / rx * flat, (y - cy) / ry * flat
        far = min(.98, nx * nx + ny * ny)
        t = nx * LIGHT[0] + ny * LIGHT[1] + math.sqrt(1 - far) * LIGHT[2] + soft
        q.p.dot(x, y, ramp[1 + max(0, min(len(ramp) - 2, int((t + .12) / 1.0 * (len(ramp) - 1))))])
    if line:
        q.p.outline(ramp[0])
    p.p.im.alpha_composite(q.p.im)


def arm(p, pts, w0, w1, ramp, over=.4):
    """
    An arm that grows out of the shoulder (pts[0], the same spot in every frame): the coat's own stuff, no line where it
    joins. Past the shoulder there's one under it, and all round it where there's nothing behind. ramp: line, shadow, main, light.
    """
    q = Draw(p.w, p.h); q.limb(pts, w0, w1, (ramp[2], ramp[1]), line=None)
    mid = [(x + .5, y + .5) for x, y in curve(pts, 10)]
    along = lambda x, y: min(range(len(mid)), key=lambda i: (mid[i][0] - x - .5) ** 2 + (mid[i][1] - y - .5) ** 2) / len(mid)
    behind = p.p.im.copy()
    for y in range(p.h):
        for x in range(p.w):
            if q.p.on(x, y):
                continue
            up, side = y > 0 and q.p.on(x, y - 1), any(0 <= i < p.w and 0 <= j < p.h and q.p.on(i, j) for i, j in ((x + 1, y), (x - 1, y), (x, y + 1)))
            if not (up or side):
                continue
            if behind.getpixel((x, y))[3] == 0:
                p.dots(ramp[0], (x, y))
            elif along(x, y) > over:
                p.dots(ramp[0] if up else ramp[1], (x, y))
    p.p.im.alpha_composite(q.p.im)
    # one patch of light, on the shoulder
    x, y = q.pts(pts[:1])[0]
    p.dots(ramp[3], *[(i, j) for i, j in ((x, y - 1), (x - 1, y - 1), (x - 1, y), (x, y), (x - 1, y + 1)) if q.p.on(i, j)])


def lines(p, col='#6b5ba6', ink=(K, X)):
    """Only the lines of a thing, for where one would stand."""
    q, ink = Draw(p.w, p.h), [c(i) for i in ink]
    dark = lambda x, y: p.p.on(x, y) and p.p.im.getpixel((x, y)) in ink
    for y in range(p.h):
        for x in range(p.w):
            # (Where it's solid ink, only the edge of it)
            if dark(x, y) and not all(dark(x + a, y + b) for a, b in ((1, 0), (-1, 0), (0, 1), (0, -1))):
                q.dots(col, (x, y))
    return q


def big(im):
    return im.resize((im.width * TIMES, im.height * TIMES), 0)


def sheet(frames):
    """Under each other: calm, calm, angry, angry."""
    ims = [big(f.p.im) for f in frames]
    out = Image.new('RGBA', (ims[0].width, sum(i.height for i in ims)), CLEAR)
    for i, im in enumerate(ims):
        out.paste(im, (0, i * im.height))
    return out

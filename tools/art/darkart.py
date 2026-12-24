"""
Pixel art helpers for the Dark World's enemies and tilesets. Everything is drawn here, by code; nothing is copied from
Terraria or Deltarune. One pixel here is one map pixel (Deltarune's size); PNGs are saved at double size, like Terraria's.

An enemy sheet is four frames top to bottom: calm, calm, riled, riled. It faces left.

The look (nick's pick): materials in three tones, light from the top left, a dark line round each piece, big pixels. An
enemy is about 30 x 36 of them and each is drawn one and a half map pixels wide, the size of the pixels on the player's
own character. Deltarune's enemies have 3 to 6 colours and its rooms 8 to 11; ours stay under 18, and no gradients or glow.
Every enemy is somebody the object turned into, with a pose and a trade. Never a face stuck on furniture.
"""
from PIL import Image, ImageDraw

CLEAR = (0, 0, 0, 0)


def c(h, a=255):
    h = h.lstrip('#')
    return (int(h[0:2], 16), int(h[2:4], 16), int(h[4:6], 16), a)


class Pix:
    def __init__(self, w, h):
        self.im = Image.new('RGBA', (w, h), CLEAR)
        self.d = ImageDraw.Draw(self.im)
        self.w, self.h = w, h

    def rect(self, x, y, w, h, col):
        if w > 0 and h > 0:
            self.d.rectangle([x, y, x + w - 1, y + h - 1], fill=c(col))

    def dot(self, x, y, col):
        if 0 <= x < self.w and 0 <= y < self.h:
            self.im.putpixel((int(x), int(y)), c(col))

    def poly(self, pts, col):
        self.d.polygon(pts, fill=c(col))

    def ell(self, x, y, w, h, col):
        self.d.ellipse([x, y, x + w - 1, y + h - 1], fill=c(col))

    def line(self, pts, col, width=1):
        self.d.line(pts, fill=c(col), width=width)

    def art(self, x, y, rows, pal):
        """Rows of letters, a letter a pixel; '.' leaves what's there."""
        for j, row in enumerate(rows):
            for i, ch in enumerate(row):
                if ch not in '. ':
                    self.dot(x + i, y + j, pal[ch])

    def on(self, x, y):
        return 0 <= x < self.w and 0 <= y < self.h and self.im.getpixel((x, y))[3] > 0

    def shade(self, x0, y0, w, h, frm, to):
        """Recolours one colour inside a box (for shadows that follow a shape)."""
        f, t = c(frm), c(to)
        for y in range(max(0, y0), min(self.h, y0 + h)):
            for x in range(max(0, x0), min(self.w, x0 + w)):
                if self.im.getpixel((x, y)) == f:
                    self.im.putpixel((x, y), t)

    def outline(self, col):
        """A one pixel line around everything drawn so far."""
        src = self.im.copy()
        for y in range(self.h):
            for x in range(self.w):
                if src.getpixel((x, y))[3]:
                    continue
                for dx, dy in ((1, 0), (-1, 0), (0, 1), (0, -1)):
                    if 0 <= x + dx < self.w and 0 <= y + dy < self.h and src.getpixel((x + dx, y + dy))[3]:
                        self.im.putpixel((x, y), c(col))
                        break
        return self

    def paste(self, other, x=0, y=0):
        self.im.alpha_composite(other.im, (int(x), int(y))) if x >= 0 and y >= 0 else self.im.paste(other.im, (int(x), int(y)), other.im)
        return self


def curve(pts, steps=10):
    """A smooth line through points."""
    q = [pts[0]] + list(pts) + [pts[-1]]
    out = []
    for i in range(1, len(q) - 2):
        a, b, d, e = q[i - 1], q[i], q[i + 1], q[i + 2]
        for s in range(steps):
            t = s / steps
            out.append(tuple(.5 * (2 * b[k] + (d[k] - a[k]) * t + (2 * a[k] - 5 * b[k] + 4 * d[k] - e[k]) * t * t + (3 * b[k] - a[k] - 3 * d[k] + e[k]) * t ** 3) for k in (0, 1)))
    return out + [tuple(pts[-1])]


def limb(p, pts, wide, col, end=None):
    """A bent arm, leg, neck or tail: <wide> pixels at the start, <end> at the end. Hard edges."""
    line = curve(pts)
    end = wide if end is None else end
    for i, (x, y) in enumerate(line):
        w = wide + (end - wide) * i / max(1, len(line) - 1)
        for yy in range(int(y - w), int(y + w) + 2):
            for xx in range(int(x - w), int(x + w) + 2):
                if (xx + .5 - x) ** 2 + (yy + .5 - y) ** 2 <= (w / 2) ** 2 + .1:
                    p.dot(xx, yy, col)


def part(p, draw, line='#000000'):
    """Draws a piece on its own, with a black line round it, on top of what's there."""
    q = Pix(p.w, p.h)
    draw(q)
    q.outline(line)
    p.im.alpha_composite(q.im)


def colours(im):
    return {q for _, q in im.getcolors(1 << 20) if q[3]}


INK = '#120a1e'


def layer(p, draw, mat, line=True):
    """
    A piece of one material: <draw> gives its shape, and it's toned by itself, <mat> being (light, mid, dark): lit along its
    top and left, dark along its foot and right. Then a line round it, and on top of what's there.
    """
    q = Pix(p.w, p.h)
    draw(q)
    shape = q.im.copy().load()
    on = lambda x, y: 0 <= x < p.w and 0 <= y < p.h and shape[x, y][3] > 0
    for y in range(p.h):
        for x in range(p.w):
            if not on(x, y):
                continue
            up, dn, lf, rt = on(x, y - 1), on(x, y + 1), on(x - 1, y), on(x + 1, y)
            t = 1
            if not dn or (not rt and lf):
                t = 2
            if not up or (not lf and rt):
                t = 0
            if not up and not dn or (not lf and not rt and up and dn):
                t = 1
            q.im.putpixel((x, y), c(mat[t]))
    if line:
        q.outline(INK)
    p.im.alpha_composite(q.im)


def rows(x, y, r):
    """A shape for layer(), typed out: 'a' is a pixel of it."""
    return lambda q: q.art(x, y, r, {'a': '#ffffff'})


def sheet(frames, path, most=14, times=3):
    """Saves an enemy. <times> 3: a pixel is 1.5 on the map; 2: one."""
    for f in frames:
        n = len(colours(f.im))
        assert n <= most, f'{path}: {n} colours in a frame, the most is {most}'
    w, h = frames[0].w * times, frames[0].h * times
    out = Image.new('RGBA', (w, h * len(frames)), CLEAR)
    for i, f in enumerate(frames):
        out.paste(f.im.resize((w, h), 0), (0, i * h))
    out.save(path)


def tileset(p, path, most=12):
    n = len(colours(p.im))
    assert n <= most, f'{path}: {n} colours, the most is {most}'
    p.im.resize((p.w * 2, p.h * 2), 0).save(path)


def contact(sheets, path, zoom=2, bg=(24, 20, 44, 255)):
    """Sheets side by side, their four frames across: to look at."""
    ims = [Image.open(s).convert('RGBA') for s in sheets]
    rows = [(i, i.height // 4) for i in ims]
    W = max(i.width * 4 for i, _ in rows) * zoom + 40
    out = Image.new('RGBA', (W, sum(h * zoom + 16 for _, h in rows)), bg)
    y = 8
    for i, h in rows:
        for f in range(4):
            j = i.crop((0, f * h, i.width, (f + 1) * h)).resize((i.width * zoom, h * zoom), 0)
            out.paste(j, (f * (i.width * zoom + 8), y), j)
        y += h * zoom + 16
    out.save(path)


# ------------------------------------------------------------------ people, a drawn pixel to a map pixel
# (Two tones to a material. A limb grows out of the body: no line where it's joined, only a fold where it lies on its own cloth.)

def body(p, draw, cloth, on=None, line=INK, join=None, folds=()):
    """
    A piece of somebody. <draw> gives its shape, <cloth> is (light, dark) of what it's made of, and <on> draws on it, kept
    inside. <join>: (x, y, r) of a shoulder or hip, round which there's no line. <folds>: more (light, dark)s that it only
    folds against.
    """
    q = Pix(p.w, p.h)
    draw(q)
    mask = q.im.getchannel('A')
    q.im.paste(Image.new('RGBA', q.im.size, c(cloth[0])), (0, 0), mask)
    if on:
        o = Pix(p.w, p.h)
        on(o)
        q.im.paste(o.im, (0, 0), Image.composite(o.im.getchannel('A'), Image.new('L', o.im.size, 0), mask))
    if line:
        bare = q.im.copy()
        q.outline(line)
        fold = {c(t): c(b) for a, b in [cloth, *folds] for t in (a, b)}
        for y in range(p.h):
            for x in range(p.w):
                if not q.im.getpixel((x, y))[3] or bare.getpixel((x, y))[3]:
                    continue
                under = p.im.getpixel((x, y))
                if join and under[3] and (x - join[0]) ** 2 + (y - join[1]) ** 2 <= join[2] ** 2:
                    q.im.putpixel((x, y), CLEAR)
                elif under in fold:
                    q.im.putpixel((x, y), fold[under])
    p.im.alpha_composite(q.im)


def tube(p, pts, wide, end, cloth, line=INK, join=0, light=(-1, -1), folds=(), on=None):
    """A sleeve, a leg or a piece of bent wood: dark underneath, lit from the side <light>. <join>: how far from its start there's no line."""
    def lit(o):
        limb(o, [(x + light[0], y + light[1]) for x, y in pts], max(1.6, wide - 1.5), cloth[0], max(1.4, end - 1.5))
        if on:
            on(o)
    body(p, lambda q: limb(q, pts, wide, cloth[1], end), (cloth[1], cloth[1]), lit, line, (*pts[0], join) if join else None, (cloth, *folds))

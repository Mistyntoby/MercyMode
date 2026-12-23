"""
Pixel art helpers for the Dark World's enemies and tilesets. Everything is drawn here, by code; nothing is copied from
Terraria or Deltarune. One pixel here is one map pixel (Deltarune's size); PNGs are saved at double size, like Terraria's.

An enemy sheet is four frames top to bottom: calm, calm, riled, riled. It faces left.

The look, measured on Deltarune's own sprites: an enemy has 3 to 6 colours counting black, a room 8 to 11, and three flat
colours cover most of a room. No shading, no highlights, no glow: a flat shape, a black line, white, and one or two strong
colours. sheet() and tileset() refuse anything past that.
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


def colours(im):
    return {q for _, q in im.getcolors(1 << 20) if q[3]}


def sheet(frames, path, most=5):
    """Saves an enemy; <most> is 5 colours in any one frame, 6 for a boss."""
    for f in frames:
        n = len(colours(f.im))
        assert n <= most, f'{path}: {n} colours in a frame, the most is {most}'
    w, h = frames[0].w, frames[0].h
    out = Image.new('RGBA', (w * 2, h * 2 * len(frames)), CLEAR)
    for i, f in enumerate(frames):
        out.paste(f.im.resize((w * 2, h * 2), 0), (0, i * h * 2))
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

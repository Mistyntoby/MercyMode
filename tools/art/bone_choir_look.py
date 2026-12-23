"""
Bone Choir's rooms as the game draws them (TheatreSkin in BoneChoir.cs), without the game: to look at a room while it's
being made. Everything in the player's pixels, 1.5 map pixels each; positions are in map pixels.
"""
import os
from PIL import Image
import bone_choir_things as R
T, A, H = 20, 1.5, 50
h = lambda s: tuple(int(s[i:i+2], 16) for i in (1, 3, 5)) + (255,)
WALL = dict(paper='#33439a', print='#3b4ca8', rail='#7f97e2', railD='#27357c', panel='#2d3b8a', groove='#27357c', skirt='#1d2860')
FLOOR = dict(Blue=('#6f8bd6', '#6a85d0'), Green=('#63ad95', '#5ea68e'), Pink=('#b97cc6', '#b276c0'))
CROWN = ['.#.#.', '#####', '.###.']


def hash_(a, b): return (a * 7349 + b * 9151 + a * b * 31) % 997


CORNER = (4, 2, 1, 1)


def tall(x, left, right):
    """How far up the wall goes there. Round at one end; at the other the corner never came: it runs out into the dark."""
    wide = right - left; end = x - left if round(wide * A / T) % 2 else right - 1 - x; other = wide - 1 - end
    if wide > 100 and end < 40: return H - int((40 - end) ** 2 / 50 + .5) - x // 3 * 7 % 5 // 3
    return H - next((n for i, n in enumerate(CORNER) if min(end, other) == i), 0)


def render(rows, hue, bare=False, pools=()):
    by = R.HUES[hue]; pal = {}
    for k, v in WALL.items():
        t = Image.new('RGBA', (1, 1), h(v)); pal[k] = R.turned(t, 62 if by == 92 else by).getpixel((0, 0))
    floor_, faint = map(h, FLOOR[hue])
    w = max(map(len, rows)); n = len(rows); at = lambda x, y: rows[min(max(y, 0), n - 1)][min(max(x, 0), w - 1)]
    tile = lambda v: int((v + .5) * A) // T if v >= 0 else -1
    floor = lambda x, y: at(tile(x), tile(y)) != '#'
    W_, H_ = int(w * T / A + .999), int(n * T / A + .999)
    im = Image.new('RGBA', (W_, H_), (0, 0, 0, 0)); px = im.load()
    top = [next((y for y in range(n) if rows[y][x] != '#'), None) for x in range(w)]
    foot = list(top)
    for x in range(1, w - 2):
        if top[x] is not None and top[x - 1] and top[x] < top[x - 1]:
            e = x
            while e < w and top[e] is not None and top[e] < top[x - 1]: e += 1
            if e - x <= 4:
                for i in range(x, e): foot[i] = top[x - 1]
    if not bare:
        for x in range(W_):
            c = tile(x)
            if foot[c] is None: continue
            a = b = c
            while a > 0 and foot[a - 1] == foot[c]: a -= 1
            while b < w - 1 and foot[b + 1] == foot[c]: b += 1
            left, right = int(a * T / A), int((b + 1) * T / A)
            # (A way out at the side has no wall over it)
            if b - a < 3 and (a == 0 or b == w - 1): continue
            f, high = int(foot[c] * T / A + .5), tall(x, left, right)
            for y in range(max(0, f - high), f):
                u = f - 1 - y; q = (x - left) % 28
                if u < 2: k = 'skirt'
                elif u < 16: k = 'groove' if q == 0 or (q in (4, 24) and 5 <= u <= 13 or u in (5, 13) and 4 <= q <= 24) else 'panel'
                elif u < 20: k = 'rail' if u == 18 else 'railD'
                else:
                    r = (u - 20) // 13; gx = (x + (9 if r % 2 else 0)) % 18; gy = (u - 20) % 13 - 5
                    k = 'print' if 0 <= gy < 3 and gx < 5 and CROWN[2 - gy][gx] == '#' else 'paper'
                px[x, y] = pal[k]
    def cut(x, y):
        """The room's corners are round: a tile's own corner goes where there's nothing on either side of it."""
        a, b = tile(x), tile(y); out = lambda a, b: at(a, b) == '#' and not (not bare and b < n - 1 and foot[min(max(a, 0), w - 1)] == b + 1)
        l, r_, t, d = x - int(a * T / A + .5), int((a + 1) * T / A + .5) - 1 - x, y - int(b * T / A + .5), int((b + 1) * T / A + .5) - 1 - y
        return any(out(a + i, b) and out(a, b + j) and 0 <= v < 4 and u < CORNER[v] for i, u in ((-1, l), (1, r_)) for j, v in ((-1, t), (1, d)))
    for y in range(H_):
        for x in range(W_):
            if not floor(x, y) or cut(x, y): continue
            # one colour, and a weave in it you only see when you look for it
            q = faint if (x + y) % 18 < 2 or (x - y) % 18 < 2 else floor_
            s = max([g((x + .5) * A, (y + .5) * A) for g in pools] + [0], key=abs)
            if s: q = tuple(int(v + ((255, 214, 190)[i] - v) * s) if s > 0 else int(v * (1 + s)) for i, v in enumerate(q[:3])) + (255,)
            px[x, y] = q
    return im


def small(p): m = Image.open(p).convert('RGBA'); return m.resize((m.width // 3, m.height // 3), 0)


class Room:
    def __init__(s, rows, hue, bare=False, pools=()):
        s.floor = render(rows, hue, bare, pools); s.im = Image.new('RGBA', s.floor.size, (0, 0, 0, 255)); s.P = f'{R.OUT}/{hue}/'; s.laid = False
    def put(s, m, x, b, under=False):
        if not under and not s.laid: s.im.alpha_composite(s.floor); s.laid = True
        s.im.paste(m, (round(x / A - m.width / 2), round(b / A - m.height)), m)
    def hang(s, n, x, b, under=False): s.put(small(s.P + n + '.png'), x, b, under)
    def stand(s, n, x, b, k=0, of=1): m = small(s.P + n + '.png'); w = m.width // of; s.put(m.crop((k * w, 0, k * w + w, m.height)), x, b)
    def foe(s, n, x, b, flip=False, frame=0):
        m = small(f'{R.OUT}/../../Foes/BoneChoir/{n}.png'); q = m.height // 4; m = m.crop((0, q * frame, m.width, q * frame + q)); s.put(m.transpose(0) if flip else m, x, b)
    def save(s, p, times=6): s.im.convert('RGB').resize((s.im.width * times, s.im.height * times), 0).save(p)

"""
Pictures of a chapter's rooms without the game: what the lab wrote down about them, put together here.
  MERCYMODE_PICTURES="EmptyHouse 3" tools/lab/lab.sh test dark-pictures
  python3 tools/art/room_preview.py ~/mercylab/pictures.txt out_dir [only]
The player is a plain figure of their size, the room's own things that come from the player's game are grey boxes, and the frame is
what one screen shows.
"""
import base64, math, os, sys
from PIL import Image, ImageDraw

ROOT = os.path.join(os.path.dirname(os.path.abspath(__file__)), '..', '..')
Z = 2                                                   # picture pixels to a map pixel: half as many again as a drawn pixel needs
art = {}


def load(path):
    if path not in art:
        im = Image.open(os.path.join(ROOT, path + '.png')).convert('RGBA')
        art[path] = im
    return art[path]


def colour(packed):
    v = int(packed)
    return v & 255, v >> 8 & 255, v >> 16 & 255, v >> 24 & 255


def put(im, a, x, y):
    im.alpha_composite(a, (max(0, x), max(0, y)), (max(0, -x), max(0, -y))) if x < im.width and y < im.height and x + a.width > 0 and y + a.height > 0 else None


def scaled(a):
    return a.resize((a.width * Z // 2, a.height * Z // 2), 0)


def bar(im, x, y, w, h, col):
    x0, y0, x1, y1 = round(x * Z), round(y * Z), round((x + w) * Z), round((y + h) * Z)
    if x1 > x0 and y1 > y0 and x1 > 0 and y1 > 0:
        # (The game's colours are already multiplied by how solid they are)
        r, g, b, a = col
        k = 255 / a if a else 0
        put(im, Image.new('RGBA', (x1 - x0, y1 - y0), (min(255, int(r * k)), min(255, int(g * k)), min(255, int(b * k)), a)), x0, y0)


def person(im, x, y):
    for px, py, w, h, col in ((-10, -36, 20, 14, '#e8b48c'), (-11, -38, 22, 9, '#b06a3c'), (-8, -22, 16, 13, '#c0c4d0'), (-7, -9, 6, 9, '#8088a0'), (1, -9, 6, 9, '#8088a0')):
        ImageDraw.Draw(im).rectangle([(x + px) * Z, (y + py) * Z, (x + px + w) * Z - 1, (y + py + h) * Z - 1], fill=col)


def rooms(path):
    now = None
    for line in open(path):
        k = line.split()
        if k[0] == 'room':
            if now:
                yield now
            now = (k[1], *map(float, k[2:]), [])
        else:
            now[-1].append(k)
    if now:
        yield now


def picture(w, h, start, todo):
    im = Image.new('RGBA', (round(w * Z), round(h * Z)), (0, 0, 0, 255)); sheet = '-'
    for k in todo:
        if k[0] == 'floor':
            g, fw, fh = float(k[1]), int(k[2]), int(k[3])
            f = Image.frombytes('RGBA', (fw, fh), base64.b64decode(k[4]))
            put(im, f.resize((round(fw * g * Z), round(fh * g * Z)), 0), 0, 0)
        elif k[0] == 'piece':
            a, x, y, lines, until = load('DarkWorld/Tiles/' + k[1]), float(k[2]), float(k[3]), k[4] == 'True', float(k[5].replace('E+', 'e+'))
            if k[7] == 'True':
                a = a.crop((a.width // 2, 0, a.width, a.height) if lines else (0, 0, a.width // 2, a.height))
            tall = int(min(a.height, (until - y) * 2 + a.height)); a0 = a
            a = a.crop((0, 0, a.width, max(1, tall)))
            if k[6] == 'True':
                r, g, b, q = a.split(); a = Image.merge('RGBA', (b, g, r.point(lambda v: int(v * .92)), q))
            t = colour(k[8])
            if t != (255,) * 4:
                r, g, b, q = a.split(); a = Image.merge('RGBA', [c.point(lambda v, m=m: v * m // 255) for c, m in zip((r, g, b), t)] + [q])
            put(im, scaled(a), round(round(x - a.width / 4) * Z), round((y - a0.height / 2) * Z))
        elif k[0] == 'strip':
            a, x, y = load('DarkWorld/Tiles/' + k[1]), float(k[2]), float(k[3]); w0 = a.width // int(k[5])
            a = a.crop((int(k[4]) * w0, 0, int(k[4]) * w0 + w0, a.height)); put(im, scaled(a), round((x - w0 / 4) * Z), round((y - a.height / 2) * Z))
        elif k[0] == 'rect':
            bar(im, *map(float, k[1:5]), colour(k[5]))
        elif k[0] == 'bottle':
            a = load('DarkWorld/SaveBottle'); n = int(k[3]); a = a.crop((n % 8 * 128, n // 8 * 124, n % 8 * 128 + 128, n // 8 * 124 + 124))
            put(im, a.resize((96 * Z, 93 * Z), 0), round((float(k[1]) - 39) * Z), round((float(k[2]) - 90) * Z))
        elif k[0] == 'line':
            x0, y0, x1, y1, t = map(float, k[1:6]); ImageDraw.Draw(im).line([x0 * Z, y0 * Z, x1 * Z, y1 * Z], fill=colour(k[6]), width=max(1, round(t * Z)))
        elif k[0] == 'sheet':
            sheet = k[1]
        elif k[0] in ('who', 'foe'):
            x, y = float(k[1]), float(k[2])
            if k[0] == 'foe' or sheet == '-':
                bar(im, x - 13, y - (40 if k[0] == 'foe' else 26), 26, 40 if k[0] == 'foe' else 26, (120, 120, 120, 255))
                continue
            a = load(sheet.replace('MercyMode/', '')); h4 = a.height // 4; a = a.crop((0, int(k[3]) * h4, a.width, int(k[3]) * h4 + h4))
            if k[4] == 'True':
                a = a.transpose(0)
            put(im, scaled(a), round((x - a.width / 4) * Z), round((y - h4 / 2) * Z))
    if start != (0, 0):
        person(im, *start)
    return im


if __name__ == '__main__':
    src, out = sys.argv[1:3]; only = sys.argv[3] if len(sys.argv) > 3 else ''
    os.makedirs(out, exist_ok=True)
    for name, w, h, x, y, todo in rooms(src):
        if only in name:
            picture(w, h, (x, y), todo).convert('RGB').save(f'{out}/{name}.png')

"""Nền khu vườn lớn: tranh gốc được nối dài, thêm đường đất, đá lát, quảng trường và bờ luống.

Mọi tọa độ dưới đây là đơn vị Unity, khớp GardenMap.cs.
"""
import math
import random

import numpy as np

from pixel import Canvas, grid, ramp
from plants import C, G, daisy
from props import STONE, tufts
from widen import HEIGHT, WIDTH, blur, widen

UNIT, LEFT, TOP = 104.5, 14.125, 8.
CELL = (1.6, 1.32)
BEDS = ((-5, -3, -1, 1), (-5, -3, -3, -3), (-1, -1, -1, 1), (-1, 1, -3, -3), (3, 5, -3, -3), (6, 6, -1, 1), (-7, -7, -1, 1), (4, 4, -1, 1))
ROADS = (
    ((-11.35, 4.35), (-10.9, 3.4), (-9.4, 2.72), (-6, 2.62), (-3.2, 2.66), (0, 2.6), (3, 2.62), (6, 2.6), (9, 2.66), (10.9, 2.5)),
    ((-9.6, 2.7), (-9.55, .8), (-9.65, -1.2), (-9.6, -2.66)), ((-3.2, 2.6), (-3.15, .4), (-3.25, -2), (-3.2, -4.2), (-3.5, -5.5)),
    ((-10.9, -3.1), (-9.6, -2.66), (-6.4, -2.6), (-3.2, -2.66), (0, -2.62), (3.2, -2.68), (6.4, -2.6), (8, -2.62), (10.2, -2.9)),
    ((8, 2.6), (7.95, .6), (8.05, -1.2), (8, -2.62)), ((11.05, 2.5), (11.15, .4), (11.05, -1.4), (10.6, -3)),
    ((3.2, -2.6), (3.25, -4.2), (3.1, -5.8), (2.5, -7), (2.3, -8.2)), ((-3.5, -5.5), (-4.9, -5.75), (-6.2, -6.3), (-6.5, -8.2)),
    ((-3.5, -5.5), (-1, -5.6), (1.4, -5.5), (3.1, -5.6)), ((2.4, 3.2), (2.4, 2.2), (2.4, 1.2)),
)
PLAZA = (2.4, 0., 2.42, 1.9)


def px(x):
    return (x + LEFT) * UNIT


def py(y):
    return (TOP - y) * UNIT


def noise(shape, size, rng):
    n = blur(rng.standard_normal((shape[0] // size + 9, shape[1] // size + 9)).astype(np.float32), 1)
    n = n.repeat(size, 0).repeat(size, 1)[:shape[0], :shape[1]]
    return n / n.std()


def curve(points):
    p = np.array(points, np.float32)
    k = np.vstack([2 * p[0] - p[1], p, 2 * p[-1] - p[-2]])
    out = []
    for i in range(len(p) - 1):
        a, b, c, d = k[i:i + 4]
        for f in np.linspace(0, 1, 40, endpoint=False):
            out.append(.5 * (2 * b + (c - a) * f + (2 * a - 5 * b + 4 * c - d) * f ** 2 + (3 * b - a - 3 * c + d) * f ** 3))
    return np.array(out + [p[-1]])


def stamp(area, picture, x, y):
    """Dán ảnh RGBA, (x, y) là tâm tính bằng điểm ảnh."""
    h, w = picture.shape[:2]
    x, y = int(x - w / 2), int(y - h / 2)
    x0, y0, x1, y1 = max(0, x), max(0, y), min(area.shape[1], x + w), min(area.shape[0], y + h)
    if x0 >= x1 or y0 >= y1:
        return
    p = picture[y0 - y:y1 - y, x0 - x:x1 - x].astype(np.float32)
    a = p[..., 3:] / 255
    area[y0:y1, x0:x1] = area[y0:y1, x0:x1] * (1 - a) + p[..., :3] * a


def shade(area, x, y, rx, ry, strength):
    """Bóng mềm dưới chân đồ vật."""
    x0, x1, y0, y1 = int(max(0, x - rx)), int(min(area.shape[1], x + rx)), int(max(0, y - ry)), int(min(area.shape[0], y + ry))
    Y, X = np.mgrid[y0:y1, x0:x1]
    d = ((X - x) / rx) ** 2 + ((Y - y) / ry) ** 2
    a = np.floor(np.clip(1 - d, 0, 1) * 6) / 6 * strength
    area[y0:y1, x0:x1] *= (1 - a[..., None] * np.array([.62, .50, .30]))


def slab(seed, r):
    """Một viên đá lát dẹt, bốn đến bảy cạnh."""
    rng = random.Random(seed)
    w, h = int(r * 2 + 8), int(r * 1.5 + 8)
    c = Canvas(seed, w, h)
    n, cx, cy = rng.randint(6, 8), w / 2, h / 2 - 1
    turn = rng.uniform(0, 6)
    ring = [(cx + math.cos(turn + 6.283 * k / n) * r * rng.uniform(.86, 1.02), cy + math.sin(turn + 6.283 * k / n) * r * .60 * rng.uniform(.88, 1.03))
            for k in range(n)]
    c.facet([(x, y + 2) for x, y in ring], .22, STONE)
    c.facet(ring, .66 + rng.uniform(-.05, .05), STONE, None, .16)
    for _ in range(3):
        x, y = cx + rng.uniform(-.5, .5) * r, cy + rng.uniform(-.25, .25) * r
        c.dots([(x, y), (x + 1, y)], STONE, 2)
    return c.image()


def pebble(seed, r=5.):
    c = Canvas(seed, 18, 16)
    rng = random.Random(seed)
    c.ball(9, 8, r * rng.uniform(.88, 1.12), r * rng.uniform(.66, .82), ('9A9AA2', 'A7A29A', '8B8E9A')[seed % 3], gloss=False)
    if seed % 5 == 0:
        c.ball(8, 6, 3, 1.6, G['lime'], gloss=False, line=None)
    return c.image()


def plaza():
    """Quảng trường lát đá theo vòng, giữa là thái cực."""
    x, y, rx, ry = PLAZA
    w, h = int(rx * UNIT) + 12, int(ry * UNIT) + 12          # Nửa độ phân giải vì mỗi điểm vẽ là 2 px
    c = Canvas(5, w, h)
    X, Y = (c.x - w / 2) / (rx * UNIT / 2), (c.y - h / 2) / (ry * UNIT / 2)
    d, a = np.hypot(X, Y), np.mod(np.arctan2(Y, X), 2 * np.pi)
    rng = np.random.default_rng(8)
    c.part(d <= 1, np.full(d.shape, .2, np.float32), STONE)
    rings = ((.30, .44, 12), (.44, .60, 18), (.60, .77, 24), (.77, .97, 30))
    for i, (r0, r1, n) in enumerate(rings):
        turn = i * .13
        k = np.floor((a / (2 * np.pi) + turn) * n).astype(int) % n
        edge = np.abs(np.mod((a / (2 * np.pi) + turn) * n, 1) - .5) * 2
        seam = .010 / np.maximum(d, .1) * n * .16
        tones = rng.uniform(.50, .70, n)
        mask = (d > r0 + .012) & (d < r1 - .006) & (edge < 1 - seam)
        lit = tones[k] + .10 * ((d - r0) / (r1 - r0) < .2) * np.sign(Y) - .10 * ((d - r0) / (r1 - r0) > .82) * np.sign(Y)
        c.part(mask, lit.astype(np.float32), 'B4AE9E' if i % 2 else '9D9FA6', None)
    for k in range(8):                                       # Tám quẻ
        q = 2 * math.pi * k / 8 + math.pi / 8
        for j in range(3):
            r = .815 + j * .045
            ux, uy = math.cos(q), math.sin(q)
            whole = (k >> j) & 1
            for s in ((-1, 1),) if whole else ((-1, -.25), (.25, 1)):
                p0, p1 = ((ux * r - uy * t * .075, uy * r + ux * t * .075) for t in s)
                c.lines([((p0[0] * rx * UNIT / 2 + w / 2, p0[1] * ry * UNIT / 2 + h / 2), (p1[0] * rx * UNIT / 2 + w / 2, p1[1] * ry * UNIT / 2 + h / 2))],
                        '35555A', 2)
    inside = d < .285
    c.part(d < .30, np.full(d.shape, .55, np.float32), C['gold'], None)
    dark = (X > .1425 * np.sin(Y / .285 * np.pi)) & inside
    c.part(inside & ~dark, np.full(d.shape, .75, np.float32), 'E9E3D2', None)
    c.part(dark, np.full(d.shape, .45, np.float32), '34424E', None)
    for s, tint in ((-1, 'E9E3D2'), (1, '34424E')):
        c.part(np.hypot(X, Y - s * .1425) < .042, np.full(d.shape, .6, np.float32), tint, None)
    return c.image()


def build(path):
    art, _ = widen(path)
    art = art.astype(np.float32)
    rng, dice = np.random.default_rng(21), random.Random(4)
    H, W = art.shape[:2]
    rough = noise((H, W), 6, rng) * .6 + noise((H, W), 14, rng) * .7
    Y, X = np.mgrid[0:H, 0:W].astype(np.float32)
    # Khoảng cách tới đường gần nhất, tính trên lưới thưa rồi phóng lại
    step = 4
    gx, gy = X[::step, ::step], Y[::step, ::step]
    near = np.full(gx.shape, 1e9, np.float32)
    routes = [np.column_stack([px(c[:, 0]), py(c[:, 1])]) for c in map(curve, ROADS)]
    for r in routes:
        for x, y in r[::3]:
            near = np.minimum(near, (gx - x) ** 2 + ((gy - y) * 1.12) ** 2)
    near = np.sqrt(near)
    from PIL import Image
    near = np.asarray(Image.fromarray(near).resize((gx.shape[1] * step, gx.shape[0] * step), Image.BILINEAR))[:H, :W]
    block = lambda m: m[::2, ::2].repeat(2, 0).repeat(2, 1)[:H, :W]
    width = 47 + rough * 7
    road = block(near < width)
    beds = np.zeros((H, W), bool)
    for x0, x1, y0, y1 in BEDS:
        a, b = px((x0 - .5) * CELL[0]) - 13, px((x1 + .5) * CELL[0]) + 13
        c, d = py((y1 + .5) * CELL[1]) - 13, py((y0 - .5) * CELL[1]) + 13
        beds |= block((X > a + rough * 4) & (X < b + rough * 4) & (Y > c + rough * 4) & (Y < d + rough * 4))
    light = art.mean(2, keepdims=True) / art[700:1000, 900:1200].mean()
    dirt = np.array([201, 170, 106], np.float32) * (.62 + .38 * light) + noise((H, W), 2, rng)[..., None] * 4.5 + rough[..., None] * 4
    south = Y > H - 30
    lawn = (art[..., 1] > art[..., 0]) & (art[..., 0] - art[..., 2] > 60) & (art[..., 1] > 120)
    paint = (road | beds) & (lawn | (Y < py(-6.6)))
    rim = paint & ~(np.roll(paint, 3, 0) & np.roll(paint, -3, 0) & np.roll(paint, 3, 1) & np.roll(paint, -3, 1))
    art[paint] = dirt[paint]
    art[rim] = art[rim] * .45 + np.array([112, 118, 48], np.float32) * .55
    inner = block(near < width - 26) & paint & ~beds
    art[inner] = art[inner] * .72 + np.array([222, 196, 134], np.float32) * .28
    # Đá lát dọc đường
    slabs = [slab(k, r) for k, r in enumerate((14, 12, 15, 11, 13, 12, 10, 14))]
    cx, cy = px(PLAZA[0]), py(PLAZA[1])
    laid = []
    for r in routes:
        gone, last = 0., r[0]
        for k, (x, y) in enumerate(r):
            gone += math.hypot(x - last[0], y - last[1])
            last = (x, y)
            if gone < 58:
                continue
            gone = 0
            x, y = x + dice.uniform(-13, 13), y + dice.uniform(-9, 9)
            if ((x - cx) / (PLAZA[2] * UNIT + 24)) ** 2 + ((y - cy) / (PLAZA[3] * UNIT + 18)) ** 2 < 1 or beds[int(min(H - 1, y)), int(x)]:
                continue
            if y > H - 20 or any((x - a) ** 2 + (y - b) ** 2 < 44 ** 2 for a, b in laid):
                continue
            laid.append((x, y))
            stamp(art, slabs[dice.randrange(len(slabs))], x, y)
    shade(art, cx, cy + 6, PLAZA[2] * UNIT + 20, PLAZA[3] * UNIT + 18, .5)
    stamp(art, plaza(), cx, cy)
    # Bờ luống bằng cuội
    pebbles = [pebble(k) for k in range(15)]
    for x0, x1, y0, y1 in BEDS:
        a, b = px((x0 - .5) * CELL[0]) - 9, px((x1 + .5) * CELL[0]) + 9
        c, d = py((y1 + .5) * CELL[1]) - 8, py((y0 - .5) * CELL[1]) + 8
        n, m = round((b - a) / 23), round((d - c) / 20)
        ring = [(a + (b - a) * k / n, c) for k in range(n + 1)] + [(p, c + (d - c) * k / m) for k in range(1, m) for p in (a, b)] + \
               [(a + (b - a) * k / n, d) for k in range(n + 1)]
        for x, y in ring:
            stamp(art, pebbles[dice.randrange(15)], x + dice.uniform(-2, 2), y + dice.uniform(-2, 2))
    # Cỏ và hoa dại rải trên bãi trống
    kinds = []
    for k in range(18):
        c = Canvas(k, 30, 26)
        tufts(c, ((10, 21), (19, 22)) if k % 3 else ((15, 22),), '6FA53A' if k % 2 else '86B02F', 8 + k % 4)
        if k % 3 == 0:
            for x, y in ((9, 12), (20, 10), (15, 17))[:1 + k % 4]:
                daisy(c, x, y, 4.6, ('white', 'pink', 'sky', 'lemon', 'violet', 'cream')[k // 3 % 6], 'gold', 5, .46)
        kinds.append(c.image())
    placed = 0
    for _ in range(4000):
        x, y = dice.uniform(230, W - 330), dice.uniform(250, H - 140)
        i, j = int(y), int(x)
        spot = paint[max(0, i - 26):i + 26, max(0, j - 30):j + 30].any() or not lawn[max(0, i - 22):i + 22, max(0, j - 26):j + 26].mean() > .93
        if spot or ((x - cx) / (PLAZA[2] * UNIT + 40)) ** 2 + ((y - cy) / (PLAZA[3] * UNIT + 40)) ** 2 < 1:
            continue
        stamp(art, kinds[dice.randrange(18)], x, y)
        placed += 1
        if placed == 90:
            break
    return np.clip(art, 0, 255).astype(np.uint8)


if __name__ == '__main__':
    import sys
    from PIL import Image
    Image.fromarray(build(sys.argv[1])).save(sys.argv[2], optimize=False)

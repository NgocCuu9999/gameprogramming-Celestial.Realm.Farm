"""Tế đàn độ kiếp: đỉnh núi lơ lửng giữa biển mây, trên đầu là mắt bão.

Vẽ hoàn toàn bằng mã, cùng khổ với tranh khu vườn. Một điểm vẽ là 2 px, 52.25 điểm là một đơn vị Unity.
Tâm tranh là (60, 0.8) trong cảnh, khớp Landscape.Summit và Tribulation.cs.
"""
import math
import random

import numpy as np

from pixel import Canvas, ramp
from plants import C, G
from props import STONE, SLATE, tufts
from widen import blur

W, H, UNIT = 1476, 836, 52.25
CX, CY = W / 2, H / 2 + .8 * UNIT           # tâm tế đàn
WIDE, DEEP = 4.34, 2.42                     # nửa trục của mặt đá
EYE = (W / 2, H / 2 - 3.85 * UNIT)          # mắt bão, ngay dưới dải báo sự kiện
HORIZON = H * .365


def hexed(c):
    return np.array([int(c[i:i + 2], 16) for i in (0, 2, 4)], np.float32)


def mix(stops, t):
    """Dải màu qua nhiều mốc, t trong 0..1."""
    t = np.clip(t, 0, 1) * (len(stops) - 1)
    i = np.minimum(t.astype(int), len(stops) - 2)
    f = (t - i)[..., None]
    p = np.stack([hexed(s) for s in stops])
    return p[i] * (1 - f) + p[i + 1] * f


def fbm(shape, size, rng, octaves=4):
    """Nhiễu mây mịn, trung bình 0 và độ lệch 1."""
    out, gain = np.zeros(shape, np.float32), 1.
    for _ in range(octaves):
        h, w = int(shape[0] / size) + 3, int(shape[1] / size) + 3
        n = rng.standard_normal((h, w)).astype(np.float32)
        y, x = np.arange(shape[0]) / size, np.arange(shape[1]) / size
        i, j = y.astype(int), x.astype(int)
        u, v = (y - i)[:, None], (x - j)[None]
        u, v = u * u * (3 - 2 * u), v * v * (3 - 2 * v)
        out += gain * ((n[np.ix_(i, j)] * (1 - v) + n[np.ix_(i, j + 1)] * v) * (1 - u) + (n[np.ix_(i + 1, j)] * (1 - v) + n[np.ix_(i + 1, j + 1)] * v) * u)
        size, gain = size / 2, gain * .5
    return (out - out.mean()) / out.std()


def dither(t, steps):
    """Chia bậc màu với hạt so le, để tranh giữ nét pixel."""
    h, w = t.shape
    bayer = np.tile(np.array([[0, 2], [3, 1]], np.float32) / 4 - .375, (h // 2 + 1, w // 2 + 1))[:h, :w]
    return np.clip(np.floor(t * steps + bayer + .5) / steps, 0, 1)


def over(area, colour, mask):
    a = np.clip(mask, 0, 1)[..., None]
    area[:] = area * (1 - a) + colour * a


def sky(X, Y, rng):
    t = Y / (HORIZON + 24) + .05 * fbm(X.shape, 210, rng)
    area = mix(('14122E', '1D1941', '2E2662', '4A3C88', '7C5CA6', 'C98DAA', 'F7CFA4'), dither(t, 30))
    low = Y > HORIZON + 24                  # khe giữa các cuộn mây là bóng mây, không phải trời
    area[low] = mix(('9A84BC', '6A6CB0', '4A5296', '353B7C'), dither((Y - HORIZON) / (H - HORIZON), 20))[low]
    # Xoáy mây quanh mắt bão, dẹt theo phối cảnh: ba cánh tay mây cuốn vào giữa, càng gần mắt càng sáng.
    dx, dy = (X - EYE[0]) / 2.5, Y - EYE[1]
    d, a = np.hypot(dx, dy), np.arctan2(dy, dx)
    rough, fine = fbm(X.shape, 64, rng), fbm(X.shape, 20, rng, 3)
    arm = np.sin(3 * a + 7.4 * np.log(d + 30) + .42 * rough) + .34 * rough + .16 * fine
    near = np.clip(1 - (d - 16) / 205, 0, 1)
    reach = np.clip((d - 13) / 12, 0, 1) * np.clip(near * 1.9, 0, 1) * np.clip((HORIZON + 30 - Y) / 110, 0, 1)
    tone = dither(np.clip(.20 + .24 * arm + .58 * near ** 1.5, 0, 1), 12)
    cloud = mix(('17132F', '2A2358', '463D86', '6F69B6', 'A9B0E8', 'E4EAFF', 'FFFFFF'), tone)
    over(area, cloud, np.clip(.72 + .40 * arm, .10, 1) * reach)
    over(area, hexed('CFE0FF'), dither(np.clip(1 - d / 46, 0, 1) ** 1.3, 10))
    over(area, hexed('FFFFFF'), np.clip((17 - d) / 5, 0, 1))
    return area


def ridge(area, X, Y, base, height, tint, seed, step, mist):
    """Dãy núi xa mờ trong sương."""
    rng = np.random.default_rng(seed)
    line = fbm((1, W), step, rng, 5)[0]
    top = base - height * (.55 + .34 * np.clip(line, -1.4, 3.5))
    m = (Y > top[None]) & (Y < base + 60)
    depth = np.clip((Y - top[None]) / (height * 1.2), 0, 1)
    face = fbm(X.shape, 15, rng, 3)
    tone = dither(np.clip(.42 - .22 * depth + .12 * face + .26 * (Y - top[None] < 3), 0, 1), 7)
    colour = mix((tint[0], tint[1], tint[2]), tone)
    fog = hexed(mist)
    colour = colour * (1 - depth[..., None] * .8) + fog * depth[..., None] * .8
    area[m] = colour[m]


def puff(area, cx, cy, rx, ry, tint, seed, grain):
    """Một cuộn mây: viền bông gồ ghề, đỉnh hứng sáng, bụng tối và tan dần."""
    x0, x1, y0, y1 = int(max(0, cx - rx * 1.2)), int(min(W, cx + rx * 1.2)), int(max(0, cy - ry * 1.25)), int(min(H, cy + ry * 1.25))
    if x0 >= x1 or y0 >= y1:
        return
    Y, X = np.mgrid[y0:y1, x0:x1].astype(np.float32)
    u, v = (X - cx) / rx, (Y - cy) / ry
    n = grain[(Y.astype(int) * 2 + seed * 37) % H, (X.astype(int) + seed * 91) % W]
    a = np.arctan2(v, u)
    lobes = .085 * np.abs(np.sin(a * 5.5 + seed)) + .05 * np.abs(np.sin(a * 11 + 2 * seed))
    d = np.hypot(u, v) - lobes + .07 * n + .06
    light = .56 - .50 * v - .12 * u + .13 * n + .20 * (d > .80) * (v < -.05)
    solid = np.clip((1 - d) * ry * .55, 0, 1) * np.clip((1.02 - v) * 1.15, 0, 1)
    over(area[y0:y1, x0:x1], mix(tint, dither(np.clip(light, 0, 1), 9)), solid)


def clouds(area, y0, y1, rows, count, size, near, far, seed, grain, gap=None):
    """Biển mây từ xa tới gần: cuộn sau thấp và nhỏ, cuộn trước lớn và xanh hơn. gap(x, y) là nơi để trống."""
    dice = random.Random(seed)
    for r in range(rows):
        t = r / max(1, rows - 1)
        y = y0 + (y1 - y0) * t ** 1.25
        ry = size[0] + (size[1] - size[0]) * t
        n = max(5, int(count * (1 - .45 * t)))
        tint = ['%02X%02X%02X' % tuple(int(round(p)) for p in hexed(a) * (1 - t) + hexed(b) * t) for a, b in zip(far, near)]
        order = list(range(n + 1))
        dice.shuffle(order)
        for k in order:
            x = W * (k + dice.uniform(-.38, .38)) / n
            big = ry * dice.uniform(.72, 1.18)
            cy = y + dice.uniform(-.5, .5) * ry
            if gap and gap(x, cy):
                continue
            puff(area, x, cy + big * .35, big * dice.uniform(2.3, 3.3), big, tint, dice.randrange(1000), grain)
            for _ in range(3):
                puff(area, x + dice.uniform(-1.5, 1.5) * big, cy - dice.uniform(.05, .55) * big, big * dice.uniform(.85, 1.3), big * dice.uniform(.5, .75), tint, dice.randrange(1000), grain)


def paste(area, picture, x, y):
    """Dán ảnh RGBA cỡ điểm vẽ, (x, y) là giữa cạnh dưới."""
    h, w = picture.shape[:2]
    x, y = int(round(x - w / 2)), int(round(y - h))
    x0, y0, x1, y1 = max(0, x), max(0, y), min(W, x + w), min(H, y + h)
    if x0 >= x1 or y0 >= y1:
        return
    p = picture[y0 - y:y1 - y, x0 - x:x1 - x].astype(np.float32)
    a = p[..., 3:] / 255
    area[y0:y1, x0:x1] = area[y0:y1, x0:x1] * (1 - a) + p[..., :3] * a


def crag(c, cx, top, half, drop, colour, seed, columns=9, arc=None):
    """Vách đá dưới một mặt phẳng tròn: những cột đá dài ngắn khác nhau, chụm dần xuống dưới."""
    dice = random.Random(seed)
    arc = half * .22 if arc is None else arc
    for layer, tone in ((1, -.13), (0, 0)):
        spans = sorted(range(columns - layer), key=lambda k: -abs(k - (columns - layer - 1) / 2))
        for k in spans:
            u = (k + .5) / (columns - layer) * 2 - 1
            w = half * 2 / columns * dice.uniform(1.15, 1.45)
            x = cx + u * half * .95
            n = drop * (1 - .66 * abs(u) ** 1.6) * dice.uniform(.74, 1.05) * (.86 if layer else 1)
            y = top + arc * math.sqrt(max(0, 1 - u * u)) - 3
            lean = -u * w * .9
            t = .50 - .17 * u + dice.uniform(-.05, .05) + tone
            c.facet([(x - w / 2, y), (x + w / 2, y), (x + w * .38 + lean, y + n * .60), (x + w * .10 + lean * 1.7, y + n), (x - w * .16 + lean * 1.7, y + n * .97), (x - w * .42 + lean, y + n * .56)],
                    t, colour, 'soft', .26)
            c.facet([(x - w / 2, y), (x - w * .10, y), (x - w * .08 + lean, y + n * .54), (x - w * .42 + lean, y + n * .56)], min(.86, t + .18), colour, None, .2)
            for j in range(4):
                q = y + n * (.12 + .15 * j + dice.uniform(-.04, .04))
                s = lean * (q - y) / (n * .6)
                c.lines([((x - w * .34 + s, q), (x + w * .28 + s, q + dice.uniform(-3, 5)))], colour, 1)


def finished(c):
    rgba = np.zeros((c.h, c.w, 4), np.uint8)
    rgba[..., :3], rgba[..., 3] = c.rgb, c.alpha * 255
    return rgba


def island(seed, half, drop, trees):
    """Đảo đá nhỏ có cây, treo giữa trời."""
    w, h = int(half * 2 + 60), int(drop + 130)
    c = Canvas(seed, w, h)
    cx, top = w / 2, 92
    crag(c, cx, top, half, drop, '6E6A92', seed, 7)
    c.ball(cx, top, half, half * .24, '6F9A4A', gloss=False, flat=.35)
    dice = random.Random(seed)
    for k in range(int(half / 3.6)):
        a = dice.uniform(0, 6.28)
        c.ball(cx + math.cos(a) * half * .9, top + 2 + math.sin(a) * half * .2, dice.uniform(4, 7), dice.uniform(2.6, 4), '5B8A3F', gloss=False, line='soft')
    picture = finished(c).astype(np.float32)
    from props import PROPS
    for name, dx, dy in trees:
        pw, ph, draw = PROPS[name]
        t = Canvas(len(name) + seed, pw, ph)
        draw(t)
        q = finished(t)
        y1, x1 = int(top + dy), int(cx + dx - pw / 2)
        for i in range(ph):
            for j in range(pw):
                if q[i, j, 3] and 0 <= y1 - ph + i + 8 < h and 0 <= x1 + j < w:
                    picture[y1 - ph + i + 8, x1 + j] = q[i, j]
    return picture.astype(np.uint8)


def terrace():
    """Mặt tế đàn: vành chữ triện, tám quẻ, vòng đá và bệ thái cực ở giữa."""
    rx, ry = WIDE * UNIT, DEEP * UNIT
    w, h = int(rx * 2) + 60, int(ry * 2) + 250
    c = Canvas(9, w, h)
    cx, cy = w / 2, ry + 12
    crag(c, cx, cy + 14, rx * .95, 168, '5E5A86', 4, 13, ry)
    X, Y = (c.x - cx) / rx, (c.y - cy) / ry
    rng = np.random.default_rng(5)
    # Thành đá dày quanh mặt sân.
    for lift, r, tone, tint in ((20, 1., .30, SLATE), (13, 1., .46, STONE), (9, .985, .28, SLATE)):
        d = np.hypot(X, (c.y - cy - lift) / ry)
        c.part(d <= r, np.full(d.shape, tone, np.float32) - .12 * X, tint)
    for k in range(-15, 16):
        x = cx + rx * math.sin(k * math.pi / 32)
        y = cy + ry * math.cos(k * math.pi / 32)
        c.lines([((x, y + 9), (x, y + 20))], SLATE, 1)
    d, a = np.hypot(X, Y), np.mod(np.arctan2(Y, X), 2 * np.pi)
    c.part(d <= 1, np.full(d.shape, .20, np.float32), SLATE)
    rings = ((.30, .46, 16, '8E93AE'), (.46, .62, 24, 'A3A3B4'), (.78, .97, 40, '8E93AE'))
    for i, (r0, r1, n, tint) in enumerate(rings):
        turn = i * .11
        k = np.floor((a / (2 * np.pi) + turn) * n).astype(int) % n
        edge = np.abs(np.mod((a / (2 * np.pi) + turn) * n, 1) - .5) * 2
        seam = .007 / np.maximum(d, .1) * n * .16
        tones = rng.uniform(.52, .72, n)
        m = (d > r0 + .008) & (d < r1 - .004) & (edge < 1 - seam)
        side = (d - r0) / (r1 - r0)
        c.part(m, (tones[k] + .10 * (side < .16) * np.sign(Y) - .10 * (side > .86) * np.sign(Y)).astype(np.float32), tint, None)
    # Vành lam thẫm mang tám quẻ bằng vàng.
    c.part((d > .625) & (d < .775), (.42 + .05 * rng.standard_normal(d.shape)).astype(np.float32), '2C2F63', None)
    for r in (.628, .772):
        c.part(np.abs(d - r) < .0075, np.full(d.shape, .66, np.float32), C['gold'], None)
    for k in range(8):
        q = math.pi * k / 4 + math.pi / 8
        for j in range(3):
            r = .664 + j * .036
            ux, uy = math.cos(q), math.sin(q)
            for lo, hi in ((-1, 1),) if (k >> j) & 1 else ((-1, -.24), (.24, 1)):
                p = [(cx + (ux * r - uy * t * .066) * rx, cy + (uy * r + ux * t * .066) * ry) for t in (lo, hi)]
                c.stroke(p, 1.35, C['lemon'], 'even', line=None)
    for k in range(40):                                     # chữ triện trên vành ngoài
        q = 2 * math.pi * (k + .5) / 40
        x, y = cx + math.cos(q) * rx * .875, cy + math.sin(q) * ry * .875
        if k % 5 == 0:
            c.ball(x, y, 5.4, 3.4, '4F8FE0', gloss=False, line='soft', tone=.2)
        elif k % 5 in (2, 3):
            c.lines([((x - 3, y), (x + 3, y)), ((x, y - 2), (x, y + 2))], '5C6088', 1)
    # Bệ giữa cao hơn một bậc.
    for lift, r, tone in ((0, .305, .22), (-5, .30, .44)):
        e = np.hypot(X, (c.y - cy - lift) / ry)
        c.part(e <= r, np.full(d.shape, tone, np.float32) - .1 * X, SLATE)
    e, v = np.hypot(X, (c.y - cy + 9) / ry), (c.y - cy + 9) / ry
    c.part(e <= .288, np.full(d.shape, .66, np.float32), 'A9AABC')
    c.part(np.abs(e - .262) < .010, np.full(d.shape, .70, np.float32), C['gold'], None)
    half = .205
    inside = e < half
    dark = (X > half / 2 * np.sin(v / half * np.pi)) & inside
    c.part(inside & ~dark, np.full(d.shape, .76, np.float32), 'E6E4EC', None)
    c.part(dark, np.full(d.shape, .46, np.float32), '30345E', None)
    for s, tint in ((-1, 'E6E4EC'), (1, '30345E')):
        c.part(np.hypot(X, v - s * half / 2) < .030, np.full(d.shape, .62, np.float32), tint, None)
    for x, y, r in ((-.86, .44, 9), (.80, .52, 8), (-.62, .74, 7), (.93, .30, 7), (-.97, .10, 6)):
        c.ball(cx + x * rx, cy + y * ry + 6, r, r * .5, '5F8F52', gloss=False, line='soft')
    return finished(c), cy


def build():
    rng = np.random.default_rng(31)
    Y, X = np.mgrid[0:H, 0:W].astype(np.float32)
    grain = fbm((H, W), 22, rng, 4)
    area = sky(X, Y, rng)
    far, mid, near, front = (('9A84BC', 'C9A6C8', 'F0C8C4', 'FFEBD0'), ('7C76B4', 'A89CD0', 'CFC0E4', 'FBEAF2'),
                             ('535896', '7C83C4', 'A9B2E6', 'EEF2FF'), ('353B7C', '5660A8', '8691D6', 'DCE6FF'))
    ridge(area, X, Y, HORIZON + 18, 84, ('5A4C8A', '7C68A6', 'B79AC0'), 3, 120, 'D9B2C0')
    clouds(area, HORIZON + 10, HORIZON + 34, 3, 24, (9, 13), far, far, 2, grain)
    ridge(area, X, Y, HORIZON + 66, 70, ('3C3A74', '565596', '8484BC'), 8, 84, 'B3A2CE')
    clouds(area, HORIZON + 50, HORIZON + 112, 5, 20, (13, 22), mid, far, 5, grain)
    for x, y, seed, half, drop, trees in ((330, 300, 8, 44, 62, (('CayTung', 2, 2),)), (1150, 286, 9, 40, 56, (('CayDao', 0, 2),)),
                                          (262, 436, 3, 86, 110, (('CayTung', -30, 4), ('CayDao', 26, 6))), (1226, 414, 6, 78, 104, (('CayTung', 22, 4), ('CayPhong', -26, 6)))):
        paste(area, island(seed, half, drop, trees), x, y + drop * .7)
    clouds(area, HORIZON + 130, HORIZON + 330, 8, 17, (22, 40), near, mid, 11, grain)
    stand, cy = terrace()
    paste(area, stand, CX, CY + stand.shape[0] - cy)
    # Mây dâng quanh chân núi, che phần đá phía dưới nhưng không lấn lên mặt tế đàn.
    clear = lambda x, y: ((x - CX) / (WIDE * UNIT + 150)) ** 2 + ((y - CY - 10) / (DEEP * UNIT + 118)) ** 2 < 1
    clouds(area, H * .80, H * 1.02, 5, 13, (36, 52), front, near, 23, grain, clear)
    # Cột sáng mờ từ mắt bão rọi xuống tế đàn.
    u = (X - W / 2) / (34 + 62 * np.clip((Y - EYE[1]) / (CY - EYE[1]), 0, 1))
    shaft = np.clip(1 - np.abs(u), 0, 1) ** 1.4 * (Y > EYE[1]) * np.clip((CY + 30 - Y) / 90, 0, 1)
    over(area, hexed('DCE6FF'), dither(shaft * .30, 22))
    out = np.clip(area, 0, 255).astype(np.uint8)
    return out.repeat(2, 0).repeat(2, 1)


if __name__ == '__main__':
    import sys
    from PIL import Image
    Image.fromarray(build()).save(sys.argv[1], optimize=True)

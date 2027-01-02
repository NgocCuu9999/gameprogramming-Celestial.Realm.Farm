"""Đồ vật dựng trong vườn. Khoảng 52 điểm ảnh gốc cho một đơn vị Unity, khớp cỡ hạt của tranh nền."""
import numpy as np

from plants import *

STONE, SLATE, WOODY, RED, BRONZE, ROOF = '9A9AA2', '6C6E7E', '9A6638', 'B2392F', 'A9793A', '2F7A6A'


def np_sel(cond, a, b):
    return np.where(cond, a, b)


def box(c, x0, y0, x1, y1, depth, colour, tone=.42, top=.74):
    """Khối hộp nhìn từ trước: mặt trên cao depth điểm ảnh, mặt trước bên dưới."""
    c.facet([(x0, y0), (x1, y0), (x1, y1), (x0, y1)], tone, colour)
    if depth:
        c.facet([(x0, y0), (x1, y0), (x1, y0 + depth), (x0, y0 + depth)], top, colour, None)


def post(c, x, y0, y1, w, colour):
    c.stroke([(x, y1), (x, (y0 + y1) / 2), (x, y0)], w, colour, 'even')


def roof(c, cx, top, eave, half, colour=ROOF, trim=C['gold'], lift=9, crown=.14, rows=5):
    """Mái cong đầu đao."""
    X, Y = c.x, c.y
    u = (X - cx) / half
    low = eave - lift * np.abs(u) ** 3
    t = np.clip((Y - top) / (eave - top), 0, 1)
    w = crown + (1 - crown) * t ** 1.55
    mask = (Y >= top) & (Y <= low) & (np.abs(u) <= w)
    fan = u / np.maximum(w, .05)
    shade = .50 - .16 * fan - .10 * t + np_sel(np.mod(fan * 8.5 + 40, 1) < .24, -.20, .06) + np_sel(np.mod(t * rows, 1) < .13, .12, 0)
    c.part(mask, shade, colour)
    points = [(cx + half * k / 12, eave - lift * abs(k / 12) ** 3 - .5) for k in range(-12, 13)]
    c.stroke(points, 1.9, trim, 'even', .05)
    for s in (-1, 1):
        c.stroke([(cx + s * half * .93, eave - lift * .86), (cx + s * half * 1.02, eave - lift * 1.15), (cx + s * half * 1.05, eave - lift * 1.9)], 2.4, trim,
                 'stem', .06)
        c.stroke([(cx + s * half * crown, top + 1), (cx + s * half * .40, top + (eave - top) * .47), (cx + s * half * .95, eave - lift * .9)], 1.5, colour,
                 'even', .22)
    c.stroke([(cx - half * crown, top), (cx, top - 1), (cx + half * crown, top)], 2.2, trim, 'even', .08)


def tufts(c, spots, colour=G['fresh'], size=9):
    for x, y in spots:
        for a in (-52, -18, 16, 50):
            c.leaf(x + a * .05, y, a + c.vary(6), size + c.vary(1.5), 1.9, colour, .3, .02, 0)


def blossoms(c, spots, colour, r=4.2, heart='gold', n=5):
    for x, y in spots:
        daisy(c, x, y, r, colour, heart, n, .46)


# ---- khu chức năng
def furnace(c):             # Lò Luyện Đan, 124 x 132
    c.ball(62, 121, 50, 9, STONE, gloss=False)
    c.ball(62, 118, 46, 7, STONE, gloss=False, line=None, tone=.12)
    flame(c, 46, 116, 9, 26, 'orange', 'lemon')
    flame(c, 78, 116, 9, 26, 'orange', 'lemon')
    flame(c, 62, 118, 12, 32, 'red', 'gold')
    for s in (-1, 1):
        c.stroke([(62 + s * 27, 84), (62 + s * 36, 100), (62 + s * 30, 120)], 6, BRONZE, 'stem')
        c.ball(62 + s * 30, 119, 7.4, 4.4, BRONZE, gloss=False)
        c.ball(62 + s * 43, 62, 8, 9.4, BRONZE, gloss=False)
        c.ball(62 + s * 43, 62, 4, 5, '3A2A1A', gloss=False, line=None)
    c.ball(62, 72, 41, 27, BRONZE, pattern=lambda u, v, z: -.16 * ((abs(v + .05) < .04) | (abs(v - .42) < .04)))
    for k in range(-3, 4):
        x = 62 + k * 11
        c.ball(x, 76 - abs(k) * .5, 3.4, None, C['jade'] if k % 2 == 0 else C['red'], gloss=False, line='soft')
    c.ball(62, 48, 34, 8, BRONZE, gloss=False)
    c.ball(62, 46, 28, 5, '3A2A1A', gloss=False, line=None)
    c.ball(62, 39, 27, 11, BRONZE)
    c.ball(62, 33, 13, 6, BRONZE, gloss=False)
    c.ball(62, 23, 7, 8, C['gold'])
    c.stroke([(62, 16), (62, 10), (62, 5)], 2.4, C['gold'], 'stem')
    for x in (46, 78):
        c.ball(x, 39, 3, 2.2, '3A2A1A', gloss=False, line=None)


def pavilion(c):            # Đình Tọa Thiền, 216 x 196
    cx = 108
    c.facet([(14, 158), (202, 158), (202, 167), (186, 186), (30, 186), (14, 167)], .34, STONE)
    c.facet([(14, 158), (36, 146), (180, 146), (202, 158), (186, 176), (30, 176)], .74, STONE, None)
    c.facet([(32, 158), (48, 150), (168, 150), (184, 158), (172, 170), (44, 170)], .62, WOODY, 'soft')
    for x in range(56, 172, 14):
        c.lines([((x, 151), (x - 3, 169))], WOODY, 1)
    box(c, 84, 178, 132, 186, 3, STONE, .44, .8)
    box(c, 78, 186, 138, 194, 3, STONE, .40, .78)
    for x in (62, 154):
        post(c, x, 74, 154, 3.4, RED)
    c.stroke([(62, 128), (108, 128), (154, 128)], 1.8, RED, 'even')
    c.stroke([(62, 138), (108, 138), (154, 138)], 1.6, RED, 'even')
    for x in range(72, 152, 9):
        c.stroke([(x, 128), (x, 138)], 1.1, RED, 'even', 0, 0, 'soft')
    c.ball(cx, 161, 19, 6, C['gold'], gloss=False)
    c.ball(cx, 159, 17, 4.6, C['amber'], gloss=False, line=None, tone=.1)
    for s in (-1, 1):
        c.ball(cx + s * 34, 156, 4.6, 6, BRONZE, gloss=False)
        c.lines([((cx + s * 34, 150), (cx + s * 34 + 1, 143)), ((cx + s * 34 + 1, 143), (cx + s * 34 - 2, 136))], C['silver'], -4)
    for x in (36, 180):
        post(c, x, 72, 168, 4.6, RED)
        c.ball(x, 169, 7.4, 4, STONE, gloss=False)
    c.stroke([(32, 84), (108, 82), (184, 84)], 3.4, RED, 'even')
    c.stroke([(34, 92), (108, 90), (182, 92)], 1.6, C['gold'], 'even')
    for x in range(48, 176, 12):
        c.stroke([(x, 85), (x, 91)], 1.6, C['jade'], 'even', 0, 0, 'soft')
    roof(c, cx, 40, 84, 104, lift=15)
    c.facet([(76, 26), (140, 26), (146, 42), (70, 42)], .42, RED)
    for x in range(82, 140, 11):
        c.facet([(x, 29), (x + 6, 29), (x + 6, 39), (x, 39)], .86, 'F3D79A', 'soft')
    roof(c, cx, 7, 31, 60, lift=10, rows=3)
    c.ball(cx, 6, 5, 5, C['gold'])
    for x in (20, 196):
        c.lines([((x, 74), (x, 84))], '3A2A1A', -1)
        c.ball(x, 90, 6.4, 7, C['red'])
        c.lines([((x, 97), (x, 103))], C['gold'], -4)


def board(c):               # Bảng Đơn Hàng, 104 x 108
    for x in (18, 86):
        post(c, x, 26, 104, 4, WOODY)
    box(c, 13, 34, 91, 84, 0, 'B98549', .5)
    for y in (46, 59, 72):
        c.lines([((15, y), (89, y))], 'B98549', 1)
    for x, y, w, h, tint in ((19, 39, 17, 20, 'F4E7C3'), (41, 38, 22, 26, 'F8EFD6'), (68, 41, 17, 18, 'F0DDB0'), (22, 63, 21, 16, 'F6EACB'), (65, 63, 19, 17, 'F4E7C3')):
        c.facet([(x, y), (x + w, y + 1), (x + w - 1, y + h), (x + 1, y + h)], .72, tint, 'soft')
        for k in range(3, h - 3, 4):
            c.lines([((x + 4, y + k + 1), (x + w - 4 - (k % 3) * 2, y + k + 1))], '8A6A48', 2)
        c.ball(x + w / 2, y + 1, 1.8, None, C['red'], gloss=False, line='soft')
    c.ball(51, 57, 4, None, C['red'], gloss=False, line=None)
    c.facet([(43, 68), (61, 68), (61, 80), (43, 80)], .6, C['red'], 'soft')
    c.lines([((47, 71), (57, 71)), ((47, 74), (57, 74)), ((47, 77), (54, 77))], C['lemon'], 4)
    roof(c, 52, 9, 33, 50, 'A8452F', lift=8, rows=3)
    tufts(c, ((14, 104), (90, 104), (24, 105)))


def armillary(c):           # Nhật Quỹ, 84 x 104
    c.ball(42, 97, 30, 6, STONE, gloss=False)
    c.facet([(22, 94), (28, 76), (56, 76), (62, 94)], .48, STONE)
    c.facet([(28, 76), (56, 76), (54, 82), (30, 82)], .8, STONE, None)
    c.ball(42, 73, 19, 5, STONE, gloss=False, tone=.1)
    c.stroke([(42, 72), (42, 64)], 4, BRONZE, 'even')
    for rx, ry, turn, tint in ((30, 30, 0, BRONZE), (30, 11, -24, C['gold']), (12, 30, 18, BRONZE)):
        a = [(42 + rx * math.cos(q) * math.cos(math.radians(turn)) - ry * math.sin(q) * math.sin(math.radians(turn)),
              36 + rx * math.cos(q) * math.sin(math.radians(turn)) + ry * math.sin(q) * math.cos(math.radians(turn))) for q in
             [2 * math.pi * k / 20 for k in range(21)]]
        c.stroke(a, 2.1, tint, 'even')
    c.ball(42, 36, 8.4, None, C['cyan'])
    c.ball(64, 20, 4, None, C['lemon'])
    c.ball(20, 50, 3.2, None, C['silver'])


def dummy(c):               # Mộc Nhân, 72 x 96
    c.ball(36, 90, 22, 5, WOODY, gloss=False)
    post(c, 36, 20, 88, 7.6, 'B98549')
    for y, s, d in ((40, -1, 0), (40, 1, 0), (58, 1, 3), (72, -1, 4)):
        c.stroke([(36 + s * 5, y + d), (36 + s * 18, y - 1), (36 + s * 29, y - 4)], 3.1, WOODY, 'even')
    c.ball(36, 15, 12, 12, 'C99656', gloss=False)
    for y in (33, 50, 65):
        c.stroke([(28, y), (36, y + 1), (44, y)], 2, C['red'], 'even', .05, 0, 'soft')
    c.lines([((30, 13), (33, 14)), ((39, 14), (42, 13)), ((33, 19), (39, 19))], '3A2A1A', 0)


def rack(c):                # Giàn phơi thuốc, 132 x 88
    for x in (12, 120):
        c.stroke([(x - 6, 84), (x, 44), (x + 5, 6)], 2.8, WOODY, 'even')
        c.stroke([(x + 6, 84), (x, 44), (x - 5, 6)], 2.8, WOODY, 'even')
    for y in (18, 48):
        c.stroke([(8, y), (66, y - 1), (124, y)], 2, 'B98549', 'even')
    for k, (x, tint) in enumerate(((22, 'lime'), (36, 'wine'), (50, 'gold'), (64, 'fresh'), (78, 'rose'), (92, 'olive'), (106, 'violet'))):
        c.lines([((x, 18), (x, 23))], C['cream'], -3)
        for a in (160, 180, 200):
            c.leaf(x, 22, a, 17, 3.2, G_(tint) if k % 2 == 0 else C_(tint), 0, .02, .08)
    for x, tint in ((30, 'B9432F'), (66, 'D9A63A'), (101, '7D9A3C')):
        c.ball(x, 57, 17, 6, 'C99656', gloss=False)
        c.ball(x, 55.6, 14, 4, tint, gloss=False, line=None, pattern=lambda u, v, z: .16 * ((np.floor(u * 6) + np.floor(v * 4)) % 2))


def spring(c):              # Linh Tuyền, 116 x 84
    for x, y, rx, ry in ((20, 56, 15, 12), (38, 44, 14, 10), (60, 40, 15, 10), (82, 44, 14, 10), (98, 56, 14, 12)):
        c.ball(x, y, rx, ry, STONE, gloss=False)
    c.ball(58, 60, 38, 17, '2E9FB0', gloss=False, flat=.7,
           pattern=lambda u, v, z: .16 * ((((u * u + (v * 1.05) ** 2) ** .5 * 4.2) % 1) < .22) + .10)
    for x, y, rx, ry in ((14, 68, 12, 9), (30, 76, 14, 8), (52, 79, 15, 7), (76, 78, 14, 8), (100, 70, 13, 9)):
        c.ball(x, y, rx, ry, STONE, gloss=False)
    for x, y in ((22, 50), (84, 38), (42, 38), (104, 64), (30, 70)):
        c.ball(x, y, 6, 3, G['lime'], gloss=False, line='soft')
    c.ball(58, 56, 6, 8, C['cyan'], line='soft')
    for dx, h in ((-7, 14), (7, 14), (0, 22)):
        c.stroke([(58 + dx * .4, 57), (58 + dx, 57 - h), (58 + dx * 2.2, 50)], 1.7, 'BDF1F2', 'even', .1, 0, 'soft')
    blossoms(c, ((92, 73), (24, 62)), 'pink', 5)


def stele(c):               # Bia Cảnh Giới, 72 x 104
    c.ball(36, 97, 32, 6, SLATE, gloss=False)
    box(c, 10, 82, 62, 97, 6, STONE)
    c.facet([(16, 84), (15, 24), (22, 10), (50, 10), (57, 24), (56, 84)], .50, SLATE)
    c.facet([(16, 84), (15, 24), (22, 10), (26, 12), (21, 26), (21, 84)], .80, SLATE, None)
    c.facet([(23, 26), (49, 26), (49, 76), (23, 76)], .24, SLATE, 'soft')
    c.ball(36, 38, 8, None, C['cyan'], gloss=False, line=None)
    c.ball(36, 34, 4, None, C['cyan'], gloss=False, line=None, tone=.3)
    c.ball(36, 42, 4, None, '1E3E50', gloss=False, line=None, tone=-.2)
    for y in (52, 58, 64, 70):
        c.lines([((28 + (y % 4), y), (44 - (y % 3), y))], C['cyan'], 4)
    for x, y in ((18, 20), (52, 14), (56, 60)):
        c.ball(x, y, 5, 3, G['lime'], gloss=False, line='soft')
    tufts(c, ((10, 100), (62, 100)))


def rift(c):                # Khe Yêu Khí: nền đất nứt, 132 x 92
    ground = '4A3560'
    c.ball(66, 54, 60, 32, ground, gloss=False, flat=.5)
    c.ball(66, 54, 46, 23, '2A1B3E', gloss=False, line=None, flat=.6)
    for a in (12, 58, 104, 150, 196, 242, 288, 334):
        r = math.radians(a)
        c.lines([((66 + math.cos(r) * 44, 54 + math.sin(r) * 22), (66 + math.cos(r + .1) * 58, 54 + math.sin(r + .1) * 30))], C['magenta'], 4)
    for x, y, a, h in ((14, 60, -24, 26), (30, 76, -14, 30), (104, 74, 16, 32), (120, 58, 26, 25), (24, 36, -30, 18), (108, 34, 28, 18)):
        r = math.radians(a)
        tip = (x + math.sin(r) * h, y - math.cos(r) * h)
        c.facet([(x - 6, y), (tip[0], tip[1]), (x + 6, y + 1)], .5, '6A4A8E')
        c.facet([(x - 6, y), (tip[0], tip[1]), (x - .5, y + 1)], .8, '6A4A8E', None)


def swirl(c):               # Xoáy yêu khí, 96 x 96, quay bằng mã
    X, Y = c.x - 48, c.y - 48
    d, a = np.hypot(X, Y), np.arctan2(Y, X)
    arm = np.sin(a * 3 + d * .26)
    for tint, low, tone in (('6A2EA0', -.2, .45), ('B045D8', .35, .6), ('F0A0FF', .8, .9)):
        c.part((d < 44) & (d > 5) & (arm > low + d / 44 * .35), np.full(d.shape, tone, np.float32), tint, None)
    c.ball(48, 48, 7, None, '1A0E28', gloss=False, line=None, tone=-.3)


# ---- đồ trang trí
def stone_lantern(c):       # 52 x 84
    c.ball(26, 79, 17, 4.6, STONE, gloss=False)
    box(c, 15, 68, 37, 78, 3, STONE)
    post(c, 26, 46, 68, 5.4, STONE)
    box(c, 12, 42, 40, 48, 2, STONE)
    box(c, 15, 28, 37, 43, 0, STONE, .5)
    c.facet([(19, 31), (33, 31), (33, 41), (19, 41)], .9, C['lemon'], 'soft')
    c.lines([((26, 31), (26, 41))], STONE, 1)
    c.facet([(6, 28), (18, 15), (34, 15), (46, 28)], .56, STONE)
    c.facet([(6, 28), (18, 15), (25, 15), (17, 28)], .82, STONE, None)
    c.ball(26, 11, 5, 5.4, STONE, gloss=False)
    c.ball(13, 27, 5, 2.4, G['lime'], gloss=False, line='soft')
    tufts(c, ((11, 81), (42, 81)))


def lamp(c):                # Đèn lồng, 52 x 104
    post(c, 16, 10, 100, 3, WOODY)
    c.stroke([(14, 14), (26, 10), (40, 13)], 2.4, WOODY, 'even')
    c.ball(16, 100, 9, 3.6, STONE, gloss=False)
    c.lines([((37, 14), (37, 21))], '3A2A1A', -1)
    c.ball(37, 33, 11, 12, C['red'], pattern=lambda u, v, z: -.10 * ((((u / (z + .3)) * 2.2) % 1) < .2))
    box(c, 31, 20, 43, 24, 0, C['gold'], .6)
    box(c, 31, 43, 43, 46, 0, C['gold'], .5)
    c.lines([((x, 47), (x, 55)) for x in (34, 37, 40)], C['gold'], -4)
    tufts(c, ((9, 101), (24, 102)))


def scarecrow(c):           # 92 x 108
    post(c, 46, 40, 104, 3, WOODY)
    c.stroke([(8, 52), (46, 49), (84, 52)], 2.8, WOODY, 'even')
    robe = '4F79B0'
    c.facet([(30, 44), (62, 44), (70, 88), (22, 88)], .5, robe)
    c.facet([(30, 44), (46, 44), (42, 88), (22, 88)], .72, robe, None)
    for s in (-1, 1):
        c.facet([(46 + s * 14, 44), (46 + s * 34, 47), (46 + s * 35, 62), (46 + s * 15, 60)], .55 - .12 * s, robe)
        for a in (-30, -8, 14):
            c.leaf(46 + s * 35, 54, s * (90 + a), 11, 1.6, C['gold'], 0, .05, 0)
    c.stroke([(28, 66), (46, 68), (64, 66)], 2.4, C['red'], 'even')
    for x in range(26, 68, 6):
        c.leaf(x, 86, 180 + c.vary(12), 11, 1.7, C['gold'], 0, .02, 0)
    c.ball(46, 32, 13, 12.5, 'E8C98C', gloss=False)
    c.lines([((40, 30), (42, 32)), ((42, 30), (40, 32)), ((50, 30), (52, 32)), ((52, 30), (50, 32)), ((41, 38), (51, 38))], '4A2E1A', 0)
    c.facet([(18, 27), (46, 4), (74, 27), (46, 31)], .52, 'D9A64A')
    c.facet([(18, 27), (46, 4), (44, 30)], .78, 'D9A64A', None)
    for k in range(1, 4):
        c.lines([((46 - 7 * k, 4 + 5.7 * k), (46 + 7 * k, 4 + 5.7 * k))], 'D9A64A', 1)


def beehive(c):             # 60 x 72
    for x in (14, 46):
        post(c, x, 52, 69, 2.6, WOODY)
    box(c, 6, 50, 54, 56, 3, WOODY)
    for y, r in ((44, 21), (35, 20), (26, 17), (18, 12)):
        c.ball(30, y, r, 7.4, 'E0B050', gloss=False)
    c.ball(30, 42, 6, 6, '3A2412', gloss=False, line='soft')
    for x, y in ((8, 26), (50, 14), (54, 36)):
        c.ball(x, y, 2.6, 1.9, C['lemon'], gloss=False, line='soft')
        c.ball(x + 1, y - 2.4, 2, 1.3, C['white'], gloss=False, line=None)
        c.dots([(x, y)], '20182A', 0)


def bench(c):               # 96 x 56
    for x in (16, 80):
        box(c, x - 7, 32, x + 7, 52, 0, STONE, .4)
    box(c, 4, 22, 92, 34, 7, STONE, .42, .76)
    c.ball(48, 23, 7, 4, BRONZE, gloss=False)
    c.ball(48, 17, 6.4, 5.4, C['jade'])
    c.stroke([(54, 17), (59, 13)], 1.7, C['jade'], 'even')
    for x in (32, 64):
        c.ball(x, 25, 4, 2.6, C['white'], gloss=False)


def barrow(c):              # Xe cút kít, 108 x 68
    for s in (0, 1):
        c.stroke([(62, 44 + s * 6), (84, 38 + s * 6), (104, 32 + s * 6)], 2.4, WOODY, 'even')
    c.facet([(14, 26), (74, 26), (64, 50), (28, 50)], .5, 'B98549')
    c.ball(44, 25, 29, 9, '6A4A30', gloss=False, pattern=lambda u, v, z: .14 * ((np.floor(u * 9) + np.floor(v * 5)) % 2))
    for x, tint in ((26, 'fresh'), (42, 'lime'), (58, 'fresh')):
        for a in (-40, 0, 40):
            c.leaf(x, 23, a, 15, 3.4, G[tint], .2)
    c.ball(24, 54, 12, 12, WOODY, gloss=False)
    c.ball(24, 54, 7.4, 7.4, 'D2A15E', gloss=False, line='soft')
    c.ball(24, 54, 2.6, None, '3A2A1A', gloss=False, line=None)
    post(c, 70, 46, 65, 2.4, WOODY)


def barrel(c):              # 52 x 64
    c.stroke([(26, 60), (26, 34), (26, 14)], 20, WOODY, 'even')
    c.ball(26, 14, 19.6, 6, '3E8FB4', gloss=False, flat=.5)
    for y in (24, 48):
        c.stroke([(7, y), (26, y + 4), (45, y)], 2, SLATE, 'even')
    for x in (15, 22, 30, 37):
        c.lines([((x, 22), (x, 58))], WOODY, 1)


def jar(c):                 # 52 x 60
    c.ball(26, 36, 20, 20, '8A5A3A')
    c.ball(26, 16, 12, 4.4, '8A5A3A', gloss=False)
    c.ball(26, 13, 13.4, 5, C['red'], gloss=False)
    c.stroke([(14, 18), (26, 21), (38, 18)], 1.5, C['gold'], 'even')
    c.facet([(18, 30), (34, 30), (34, 44), (18, 44)], .75, 'F0DDB0', 'soft')
    c.lines([((22, 33), (30, 33)), ((26, 33), (26, 41)), ((21, 38), (31, 38))], C['red'], 1)


def sign(c):                # Biển gỗ, 60 x 72
    post(c, 30, 22, 68, 3.2, WOODY)
    c.facet([(6, 12), (52, 10), (58, 22), (52, 34), (7, 36)], .55, 'C08A4C')
    c.lines([((13, 18), (45, 17)), ((13, 23), (49, 22)), ((13, 28), (43, 28))], 'C08A4C', 0)
    tufts(c, ((20, 69), (40, 69)))


def rock(c, k=0):           # 76 x 56
    if k == 0:
        c.facet([(8, 50), (12, 28), (28, 12), (48, 10), (66, 26), (70, 50)], .46, STONE)
        c.facet([(12, 28), (28, 12), (48, 10), (44, 24), (24, 32)], .82, STONE, None)
        c.facet([(44, 24), (48, 10), (66, 26), (70, 50), (52, 50)], .28, STONE, None)
        moss = ((26, 14), (36, 10), (18, 24))
    elif k == 1:
        c.facet([(30, 50), (34, 22), (44, 6), (58, 16), (64, 50)], .46, SLATE)
        c.facet([(34, 22), (44, 6), (48, 24), (42, 50), (30, 50)], .74, SLATE, None)
        c.facet([(8, 52), (12, 36), (26, 30), (38, 40), (40, 52)], .50, STONE)
        c.facet([(12, 36), (26, 30), (30, 40), (16, 44)], .84, STONE, None)
        moss = ((44, 9), (20, 34), (52, 16))
    else:
        for x, y, rx, ry in ((20, 40, 14, 10), (42, 34, 17, 14), (61, 43, 11, 8)):
            c.ball(x, y, rx, ry, STONE, gloss=False)
        moss = ((40, 23), (18, 32))
    for x, y in moss:
        c.ball(x, y, 6.4, 3.2, G['lime'], gloss=False, line='soft')
    tufts(c, ((10, 53), (38, 54), (68, 53)))


def patch(c, colours, seed=0):      # Cụm hoa sát đất, 76 x 52
    tufts(c, [(12 + 13 * k, 44 + (k % 2) * 4) for k in range(5)], G['fresh'], 14)
    for k in range(9):
        x, y = 10 + k * 7 + c.vary(2), 22 + (k * 7 % 17) + c.vary(2)
        c.lines([((x, y), (x + c.vary(2), 44))], G['fresh'], -2)
        daisy(c, x, y, 6.4 + c.vary(.8), colours[k % len(colours)], 'gold' if colours[k % len(colours)] != 'gold' else 'amber', 6, .42)


def shrub(c, colour=G['fresh'], bloom=None):        # 80 x 60
    foliage(c, 40, 34, 33, 21, colour, 40, 6.4)
    if bloom:
        blossoms(c, ((22, 34), (36, 22), (52, 26), (60, 40), (40, 42), (28, 46)), bloom, 5.4)
    tufts(c, ((14, 55), (40, 57), (66, 55)))


def pier(c):                # Cầu gỗ ra hồ, 128 x 64
    for x in (18, 62, 108):
        for y in (14, 58):
            post(c, x, y - 12, y + 4, 3.4, '6E4526')
    box(c, 4, 14, 124, 52, 0, 'B07A42', .55)
    for k, x in enumerate(range(4, 124, 10)):
        c.facet([(x, 14), (x + 9, 14), (x + 9, 51), (x, 51)], (.60, .52, .66)[k % 3], 'B07A42', None)
        c.dots([(x + 4, 18), (x + 4, 47)], '6E4526', 0)
    c.lines([((4, 15), (123, 15))], 'B07A42', 5)


def banner(c, tint='B2392F'):       # Đạo kỳ, 52 x 108
    post(c, 12, 6, 104, 2.4, WOODY)
    c.ball(12, 6, 3.4, None, C['gold'], gloss=False)
    c.facet([(14, 12), (44, 14), (42, 62), (30, 54), (14, 62)], .50, tint)
    c.facet([(14, 12), (26, 13), (22, 58), (14, 62)], .70, tint, None)
    c.ball(28, 34, 9.4, None, C['cream'], gloss=False, line='soft', flat=.6)
    c.part((np.hypot(c.x - 28, c.y - 34) < 9) & (c.x > 28 + 4.4 * np.sin((c.y - 34) / 9 * math.pi)), np.full(c.alpha.shape, .1, np.float32), '2A2434', None)
    c.dots([(28, 29), (28, 30)], '2A2434', 0)
    c.dots([(28, 38), (28, 39)], C['cream'], 5)
    tufts(c, ((8, 105), (20, 105)))


def weapons(c):             # Giá binh khí, 92 x 84
    for x in (12, 80):
        post(c, x, 24, 80, 3, WOODY)
    for y in (38, 64):
        c.stroke([(8, y), (46, y), (84, y)], 2.4, WOODY, 'even')
    for x, kind in ((26, 0), (40, 1), (54, 2), (68, 0)):
        if kind == 0:
            c.stroke([(x, 70), (x, 40), (x, 10)], 2.5, C['silver'], 'even')
            c.stroke([(x - 5, 56), (x + 5, 56)], 1.7, C['gold'], 'even')
            c.stroke([(x, 58), (x, 72)], 1.9, C['red'], 'even')
        elif kind == 1:
            post(c, x, 14, 74, 1.7, WOODY)
            c.facet([(x - 5, 16), (x, 3), (x + 5, 16), (x, 20)], .75, C['silver'])
            c.stroke([(x, 21), (x - 2, 28)], 3, C['red'], 'flame')
        else:
            post(c, x, 12, 74, 1.9, 'B98549')
            c.ball(x, 12, 6, None, C['jade'])


def censer(c):              # Lư hương, 44 x 60
    for x in (13, 31):
        c.stroke([(x, 44), (x + (x - 22) * .2, 56)], 2.7, BRONZE, 'even')
    c.ball(22, 40, 16, 11, BRONZE)
    c.ball(22, 31, 14, 3.6, '5A4024', gloss=False)
    for x in (17, 22, 27):
        c.lines([((x, 31), (x, 18))], C['red'], -2)
        c.dots([(x, 17), (x, 16)], C['orange'], -5)
    c.stroke([(22, 15), (26, 9), (20, 3)], 1.5, C['silver'], 'flame', .2, 0, None)


def weeds(c, k=0):          # Cỏ dại trên đất chưa khai khẩn, 76 x 56
    tufts(c, ((14, 46), (34, 50), (56, 46), (66, 51), (24, 36), (48, 35)), (G['olive'], G['moss'], G['fresh'])[k % 3], 15)
    if k % 3 == 0:
        c.ball(52, 44, 10, 7, STONE, gloss=False)
        c.facet([(43, 43), (50, 37), (57, 38), (52, 43)], .84, STONE, None)
    elif k % 3 == 1:
        blossoms(c, ((22, 26), (46, 22), (60, 34)), 'lemon', 4.6)
    else:
        c.stroke([(16, 42), (36, 38), (58, 40)], 4, WOODY, 'even')
        c.ball(58, 40, 4, 4.4, 'D2A15E', gloss=False)


def altar(c):               # Tế Đàn Hồi Sinh, 92 x 108
    c.ball(46, 97, 43, 10, SLATE, gloss=False)
    c.ball(46, 92, 41, 9, STONE, gloss=False)
    c.ball(46, 90, 37, 7.4, STONE, gloss=False, line=None, tone=.14)
    for a in range(12):                 # vòng chữ khắc phát sáng
        q = math.pi * a / 6
        c.ball(46 + 31 * math.cos(q), 90 + 5.6 * math.sin(q), 2, 1.2, C['cyan'], gloss=False, line=None, tone=.2)
    c.ball(46, 82, 24, 6.4, STONE, gloss=False)
    c.ball(46, 80.5, 20, 4.6, '2E9FB0', gloss=False, line=None, flat=.7, tone=.1)
    for s in (-1, 1):                   # hai sừng đá ôm lấy viên hồn châu
        c.stroke([(46 + s * 27, 88), (46 + s * 35, 62), (46 + s * 29, 36), (46 + s * 15, 20)], 6.4, SLATE, 'stem')
        c.stroke([(46 + s * 26, 84), (46 + s * 32, 62), (46 + s * 27, 40)], 1.6, C['cyan'], 'leaf', .2, 0, None)
        c.ball(46 + s * 15, 19, 4.6, None, C['gold'])
        c.ball(46 + s * 28, 89, 8, 4.4, STONE, gloss=False)
        flame(c, 46 + s * 37, 90, 4.4, 13, 'cyan', 'white')
    c.stroke([(46, 80), (45, 66), (48, 54), (46, 44)], 9, 'BDF1F2', 'flame', .1, 0, None)
    c.ball(46, 44, 12.4, None, C['cyan'])
    c.ball(46, 44, 7, None, 'E8FFF8', gloss=False, line=None, tone=.3)
    c.stroke([(46, 31), (46, 22), (46, 13)], 3, C['cyan'], 'flame', .2, 0, 'soft')
    tufts(c, ((6, 100), (86, 101), (22, 105)))


def ruined_furnace(c):      # Lò đan vỡ, cùng khổ với Lò Luyện Đan
    c.ball(62, 121, 50, 9, STONE, gloss=False)
    c.ball(62, 118, 46, 7, '5A4A48', gloss=False, line=None, tone=.05)
    for x, y, r in ((40, 117, 9), (58, 120, 12), (80, 118, 10)):        # tro nguội
        c.ball(x, y, r, 4, '4A4046', gloss=False, line='soft')
    for s, lean in ((-1, 0), (1, 5)):
        c.stroke([(62 + s * 27, 88), (62 + s * 36 + lean, 102), (62 + s * 30 + lean, 120)], 6, BRONZE, 'stem')
        c.ball(62 + s * 30 + lean, 119, 7.4, 4.4, BRONZE, gloss=False)
    c.ball(18, 74, 8, 9.4, BRONZE, gloss=False)
    c.ball(18, 74, 4, 5, '3A2A1A', gloss=False, line=None)
    # Thành lò phía sau cháy đen, thành phía trước vỡ răng cưa.
    c.ball(62, 74, 37, 23, '3A2422', gloss=False, flat=.5)
    c.ball(62, 82, 27, 12, 'B8481E', gloss=False, line=None, flat=.5)
    c.ball(62, 84, 19, 8, C['orange'], gloss=False, line=None, flat=.6, tone=.1)
    front = Canvas(7, c.w, c.h)
    front.ball(62, 78, 41, 27, BRONZE, pattern=lambda u, v, z: -.16 * ((abs(v + .05) < .04) | (abs(v - .42) < .04)))
    for k in range(-3, 4):
        front.ball(62 + k * 11, 84 - abs(k) * .5, 3.4, None, C['jade'] if k % 2 == 0 else C['red'], gloss=False, line='soft')
    edge = np.interp(c.x[0], (18, 26, 33, 41, 47, 56, 62, 70, 77, 85, 92, 100, 106), (58, 66, 60, 74, 68, 84, 76, 88, 72, 76, 62, 68, 60))
    keep = c.y > edge[None, :]
    mask = front.alpha & keep
    c.rgb[mask], c.alpha = front.rgb[mask], c.alpha | mask
    rim = mask & ~np.roll(keep, 2, 0)
    c.rgb[rim] = ramp(BRONZE).tones[5]
    for pts in ([(56, 84), (52, 91), (57, 97), (53, 104)], [(70, 88), (74, 94), (70, 101)], [(41, 74), (37, 82), (41, 88)], [(85, 76), (89, 84), (85, 90)]):
        c.lines(list(zip(pts, pts[1:])), '3A2A1A', 0)
        c.lines([((x0 + 1, y0), (x1 + 1, y1)) for (x0, y0), (x1, y1) in zip(pts, pts[1:])], BRONZE, 5)
    # Nắp lò văng xuống đất.
    c.ball(103, 113, 19, 8.6, BRONZE, turn=-16, gloss=False)
    c.ball(101, 107, 12, 6, BRONZE, turn=-16)
    c.ball(99, 99, 5, 5.6, C['gold'])
    for x, y, r in ((14, 112, 7), (28, 124, 6), (74, 125, 7), (50, 127, 5)):
        c.facet([(x - r, y + r * .5), (x - r * .4, y - r * .7), (x + r * .6, y - r * .6), (x + r, y + r * .5)], .5, BRONZE)
        c.facet([(x - r, y + r * .5), (x - r * .4, y - r * .7), (x + r * .1, y + r * .1)], .78, BRONZE, None)


def _hole(c, x, y, r):
    """Khoét một lỗ tròn: cổng chỉ có khung, xoáy sét là một hình riêng đặt phía sau."""
    out = np.hypot(c.x - x, c.y - y) < r
    c.alpha &= ~out
    c.rgb[out] = 0


GATE = (72, 74, 37)         # tâm và bán kính của vòng cổng


def gate(c):                # Cổng Độ Kiếp, 144 x 144
    x, y, r = GATE
    box(c, 6, 128, 138, 141, 5, SLATE, .40, .70)
    box(c, 20, 120, 124, 131, 5, STONE, .44, .78)
    for s in (-1, 1):                   # hai trụ đá hai bên
        box(c, x + s * 50 - 9, 46, x + s * 50 + 9, 124, 0, SLATE, .46)
        c.facet([(x + s * 50 - 9, 46), (x + s * 50 - 3, 46), (x + s * 50 - 3, 124), (x + s * 50 - 9, 124)], .72, SLATE, None)
        for k, tint in ((60, 'cyan'), (78, 'violet'), (96, 'cyan')):
            c.facet([(x + s * 50, k - 7), (x + s * 50 + 5, k), (x + s * 50, k + 7), (x + s * 50 - 5, k)], .62, C[tint], 'soft')
        c.ball(x + s * 50, 122, 13, 6, STONE, gloss=False)
    c.facet([(28, 40), (116, 40), (116, 124), (28, 124)], .50, STONE)
    rng = np.random.default_rng(3)
    for row in range(7):                # tường đá xếp so le
        for k in range(-1, 6):
            x0, y0 = 29 + k * 16 + (row % 2) * 8, 41 + row * 12
            a, b = max(29, x0 + .6), min(115, x0 + 15.2)
            if b - a > 3:
                c.facet([(a, y0), (b, y0), (b, y0 + 10.6), (a, y0 + 10.6)], .50 + rng.uniform(-.09, .10), STONE, None, .10)
    c.ball(x, y, r + 11, None, SLATE, gloss=False, flat=.35)
    c.ball(x, y, r + 8.4, None, BRONZE, gloss=False, flat=.55, line='soft')
    for k in range(16):                 # chữ triện phát sáng quanh vòng cổng
        q = math.pi * k / 8 + math.pi / 16
        ux, uy = math.cos(q), math.sin(q)
        p = [(x + ux * (r + 5.4) - uy * t, y + uy * (r + 5.4) + ux * t) for t in (-3.2, 3.2)]
        c.stroke(p, 1.3, C['cyan'] if k % 2 else C['lemon'], 'even', line='soft')
    c.ball(x, y, r + 2.4, None, '2A2346', gloss=False, line='soft', flat=.8)
    _hole(c, x, y, r)
    # Bậc thềm che phần dưới của vòng cổng.
    box(c, 44, 112, 100, 122, 4, STONE, .46, .80)
    box(c, 36, 120, 108, 132, 5, STONE, .42, .78)
    c.ball(x, 34, 12, 7, C['gold'], gloss=False)
    roof(c, x, 14, 44, 68, '4B5FA8', lift=13, rows=4)
    c.ball(x, 11, 6, None, C['cyan'])
    for s in (-1, 1):                   # dây xích treo chuông
        c.lines([((x + s * 62, 34), (x + s * 62, 44))], '3A2A1A', -1)
        c.ball(x + s * 62, 50, 5.4, 6, C['gold'])
        c.lines([((x + s * 62, 56), (x + s * 62, 61))], C['red'], -3)
    tufts(c, ((10, 140), (134, 140)))


def storm_swirl(c):         # Xoáy sét trong cổng, 96 x 96, quay bằng mã
    X, Y = c.x - 48, c.y - 48
    d, a = np.hypot(X, Y), np.arctan2(Y, X)
    c.part(d < 46, .10 + .30 * (1 - d / 46), '3B3C8E', None)
    arm = np.sin(a * 3 - d * .17 + 1.2 * np.sin(d * .09))
    for tint, low, tone in (('4F57C4', -.25, .45), ('5E8EE8', .30, .58), ('9FD8FF', .74, .78), ('F4FBFF', .945, .9)):
        c.part((d < 45) & (d > 3) & (arm > low + .18 * d / 45), np.full(d.shape, tone, np.float32), tint, None)
    c.ball(48, 48, 7, None, 'E6F6FF', gloss=False, line=None, tone=.3, flat=.6)
    c.dots([(48 + r * math.cos(q), 48 + r * math.sin(q)) for q, r in ((.3, 37), (1.2, 21), (2.1, 40), (2.9, 27), (3.8, 36), (4.6, 18), (5.5, 31))], 'FFF3B0', 5)


def storm_pillar(c):        # Lôi trụ, 52 x 128
    c.ball(26, 120, 23, 6.4, SLATE, gloss=False)
    box(c, 7, 106, 45, 119, 5, STONE, .42, .76)
    c.facet([(13, 38), (39, 38), (41, 108), (11, 108)], .46, SLATE)
    c.facet([(13, 38), (20, 38), (19, 108), (11, 108)], .74, SLATE, None)
    for y0 in (52, 70, 88):             # rồng vàng quấn quanh trụ
        c.stroke([(11, y0 + 9), (22, y0 + 7), (33, y0 + 1), (41, y0 - 6)], 3, C['gold'], 'even')
        c.dots([(16 + 6 * k, y0 + 7 - 2.4 * k) for k in range(4)], C['amber'], 1)
    c.stroke([(41, 46), (36, 40), (28, 42)], 3.4, C['gold'], 'stem')
    c.ball(26, 43, 4.6, 3.6, C['gold'])
    box(c, 9, 28, 43, 39, 4, STONE, .46, .80)
    c.facet([(14, 28), (26, 31), (38, 28), (34, 23), (18, 23)], .5, BRONZE)
    c.facet([(18, 20), (26, 3), (34, 20), (26, 28)], .55, C['sky'])
    c.facet([(18, 20), (26, 3), (26, 28)], .86, C['sky'], None)
    c.dots([(23, 14), (23, 15), (24, 12)], C['white'], 5)


PROPS = dict(
    LoLuyenDan=(124, 132, furnace), DinhToaThien=(216, 196, pavilion), BangDonHang=(104, 108, board), NhatQuy=(84, 104, armillary),
    MocNhan=(72, 96, dummy), GianPhoi=(132, 88, rack), LinhTuyen=(116, 84, spring), BiaCanhGioi=(72, 104, stele), KheYeuKhi=(132, 92, rift),
    XoayYeuKhi=(96, 96, swirl), DenDa=(52, 84, stone_lantern), DenLong=(52, 104, lamp), BuNhin=(92, 108, scarecrow), ToOng=(60, 72, beehive),
    BanDa=(96, 56, bench), XeCutKit=(108, 68, barrow), ThungNuoc=(52, 64, barrel), VoRuou=(52, 60, jar), BienGo=(60, 72, sign),
    Da1=(76, 56, lambda c: rock(c, 0)), Da2=(76, 56, lambda c: rock(c, 1)), Da3=(76, 56, lambda c: rock(c, 2)),
    HoaHong=(76, 52, lambda c: patch(c, ('pink', 'rose', 'white'))), HoaTim=(76, 52, lambda c: patch(c, ('violet', 'sky', 'white'))),
    HoaVang=(76, 52, lambda c: patch(c, ('gold', 'orange', 'cream'))), HoaDo=(76, 52, lambda c: patch(c, ('red', 'coral', 'lemon'))),
    BuiXanh=(80, 60, lambda c: shrub(c)), BuiHoa=(80, 60, lambda c: shrub(c, G['deep'], 'pink')), BuiTrang=(80, 60, lambda c: shrub(c, G['sea'], 'white')),
    CauGo=(128, 64, pier), CoDao=(52, 108, banner), CoXanh=(52, 108, lambda c: banner(c, '2E6E9E')), GiaBinhKhi=(92, 84, weapons), LuHuong=(44, 60, censer),
    CoDai1=(76, 56, lambda c: weeds(c, 0)), CoDai2=(76, 56, lambda c: weeds(c, 1)), CoDai3=(76, 56, lambda c: weeds(c, 2)),
    CayDao=(96, 96, lambda c: tree(c, 'fresh', None, 'round', flower='pink', r=6, n=11)), CayTung=(96, 96, lambda c: tree(c, 'pine', None, 'pine')),
    CayPhong=(96, 96, lambda c: tree(c, 'E0762F', None, 'cloud')), CayQua=(96, 96, lambda c: tree(c, 'fresh', 'red', 'round', r=4.4, n=9)),
    LinhThach=(96, 96, lambda c: crystal(c, 'cyan', second='jade')), TeDan=(92, 108, altar), LoDanVo=(124, 132, ruined_furnace),
    CongDoKiep=(144, 144, gate), XoayLoiKiep=(96, 96, storm_swirl), LoiTru=(52, 128, storm_pillar),
)

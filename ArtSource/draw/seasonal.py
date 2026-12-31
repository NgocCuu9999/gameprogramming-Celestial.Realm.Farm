"""Bản thử phép đổi màu theo mùa, giống hệt Assets/Resources/Shaders/Seasonal.shader."""
import numpy as np


def smooth(a, b, x):
    t = np.clip((x - a) / (b - a), 0, 1)
    return t * t * (3 - 2 * t)


def hsv(c):
    mx, mn = c.max(-1), c.min(-1)
    d = mx - mn
    r, g, b = c[..., 0], c[..., 1], c[..., 2]
    e = np.maximum(d, 1e-5)
    h = np.where(mx == r, ((g - b) / e) % 6, np.where(mx == g, (b - r) / e + 2, (r - g) / e + 4)) / 6
    return h, d / np.maximum(mx, 1e-5), mx


def rgb(h, s, v):
    k = lambda n: (n + h * 6) % 6
    f = lambda n: v - v * s * np.clip(np.minimum(k(n), 4 - k(n)), 0, 1)
    return np.stack([f(5), f(3), f(1)], -1)


def season(c, summer=0., autumn=0., winter=0.):
    c = c.astype(np.float32) / 255
    h, s, v = hsv(c)
    leaf = smooth(.15, .20, h) * (1 - smooth(.42, .47, h)) * smooth(.18, .34, s)       # lá và cỏ
    pink = np.maximum(smooth(.87, .91, h), 1 - smooth(.005, .02, h)) * smooth(.14, .24, s) * smooth(.62, .74, v) * (1 - smooth(.62, .74, s))
    water = smooth(.46, .49, h) * (1 - smooth(.555, .60, h)) * smooth(.30, .45, s)
    soil = smooth(.07, .09, h) * (1 - smooth(.135, .15, h)) * smooth(.52, .66, v) * smooth(.22, .32, s) * (1 - smooth(.60, .72, s))
    # Hạ: lá đậm và mát hơn, hoa đào thành lá
    a = rgb(h + leaf * .028 + pink * (.30 - h + (h > .5)), np.clip(s * (1 + .10 * leaf + .25 * pink), 0, 1), v * (1 - .07 * leaf - .30 * pink))
    out = c + (a - c) * summer
    # Thu: tán lá đỏ cam, bãi cỏ chỉ ngả vàng
    tree = smooth(.225, .29, h)
    tone = .150 + (.022 + .080 * smooth(.40, .90, v) - .150) * tree
    a = rgb(h + leaf * (tone - h) * (.80 + .16 * tree) + pink * (.045 - h + (h > .5)), np.clip(s * (1 + .02 * leaf) + pink * .30, 0, 1), v * (1 + .03 * leaf - .10 * pink))
    out = out + (a - out) * autumn
    # Đông: phần sáng phủ tuyết, phần tối giữ xanh lạnh, nước đóng băng
    lum = c @ np.array([.30, .59, .11], np.float32)
    snow = np.stack([.70 + .30 * lum, .78 + .24 * lum, .90 + .12 * lum], -1)
    cold = np.stack([lum * .62, lum * .80, lum * .92], -1)
    cover = np.clip(leaf * smooth(.40, .66, v) + pink * .85 + soil * .55, 0, 1)[..., None]
    a = c + (cold - c) * (leaf * .55)[..., None]
    a = a + (snow - a) * cover
    ice = np.stack([.62 + .36 * lum, .80 + .22 * lum, .90 + .12 * lum], -1)
    a = a + (ice - a) * (water * .62)[..., None]
    out = out + (a - out) * winter
    return (np.clip(out, 0, 1) * 255).astype(np.uint8)

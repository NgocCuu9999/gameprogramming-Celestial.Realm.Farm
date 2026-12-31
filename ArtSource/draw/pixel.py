"""Bộ vẽ pixel nhỏ của dự án: mọi hình được dựng từ nét cong, khối cầu và mặt phẳng, không dùng ảnh có sẵn.

A picture is a 96 x 96 grid, y grows downwards and plants stand on y = 88. Every shape is shaded from the same
upper-left light, reduced to six tones and given a dark rim, so all sprites share the look of the first three herbs.
"""
from __future__ import annotations

import math
import random
from functools import lru_cache

import numpy as np

SIZE = 96
LIGHT = (-.50, -.66, .56)


@lru_cache(None)
def grid(w, h):
    y, x = np.mgrid[0:h, 0:w].astype(np.float32) + .5
    grain = np.tile(np.array([[-.030, .012], [.028, -.012]], np.float32), (h // 2 + 1, w // 2 + 1))[:h, :w]
    return x, y, grain


def _oklab(rgb):
    c = np.where(rgb <= .04045, rgb / 12.92, ((rgb + .055) / 1.055) ** 2.4)
    l, m, s = (np.cbrt(np.dot(k, c)) for k in ((.4122214708, .5363325363, .0514459929),
                                               (.2119034982, .6806995451, .1073969566),
                                               (.0883024619, .2817188376, .6299787005)))
    return (.2104542553 * l + .7936177850 * m - .0040720468 * s,
            1.9779984951 * l - 2.4285922050 * m + .4505937099 * s,
            .0259040371 * l + .7827717662 * m - .8086757660 * s)


def _rgb(L, a, b):
    l, m, s = (v ** 3 for v in (L + .3963377774 * a + .2158037573 * b, L - .1055613458 * a - .0638541728 * b,
                                L - .0894841775 * a - 1.2914855480 * b))
    c = np.clip([4.0767416621 * l - 3.3077115913 * m + .2309699292 * s,
                 -1.2684380046 * l + 2.6097574011 * m - .3413193965 * s,
                 -.0041960863 * l - .7034186147 * m + 1.7076147010 * s], 0, 1)
    return np.where(c <= .0031308, c * 12.92, 1.055 * c ** (1 / 2.4) - .055)


def _toward(h, goal, step):
    turn = (goal - h + math.pi) % (2 * math.pi) - math.pi
    return h + max(-step, min(step, turn))


class Ramp:
    """Six tones around one colour. Shadows lean to violet and highlights to yellow, like painted pixel art."""

    def __init__(self, colour, spread=1.):
        value = np.array([int(colour[i:i + 2], 16) for i in (0, 2, 4)]) / 255
        L, a, b = _oklab(value)
        C, h = math.hypot(a, b), math.atan2(b, a)
        tones = []
        for k in (-2.55, -1.55, -.6, .3, 1.2, 2.15):
            tone = min(.975, max(.13, L + .083 * spread * k))
            hue = _toward(h, math.radians(285), -.075 * k) if k < 0 else _toward(h, math.radians(100), .075 * k)
            chroma = C * (1 - .045 * abs(k)) * min(1, (1.03 - tone) / .16)
            tones.append(_rgb(tone, chroma * math.cos(hue), chroma * math.sin(hue)))
        self.tones = (np.array(tones) * 255).round().astype(np.uint8)
        dark = _toward(h, math.radians(285), .3)
        self.line = (np.array(_rgb(.155, min(.038, C * .4) * math.cos(dark), min(.038, C * .4) * math.sin(dark))) * 255
                     ).round().astype(np.uint8)
        self.mid = (value * 255).astype(np.uint8)


@lru_cache(None)
def ramp(colour, spread=1.):
    return colour if isinstance(colour, Ramp) else Ramp(colour, spread)


def grow(mask):
    out = mask.copy()
    out[1:] |= mask[:-1]
    out[:-1] |= mask[1:]
    out[:, 1:] |= mask[:, :-1]
    out[:, :-1] |= mask[:, 1:]
    return out


PROFILES = dict(
    leaf=lambda t: np.sin(np.pi * np.clip(t, 0, 1) ** .78) ** .85,
    petal=lambda t: np.sin(np.pi * np.clip(t, 0, 1) ** 1.45) ** .62,
    round=lambda t: np.sqrt(np.clip(1 - (2 * np.clip(t, 0, 1) ** 1.25 - 1) ** 2, 0, 1)),
    blade=lambda t: np.clip(1 - np.clip(t, 0, 1) ** 1.7, 0, 1) * (.72 + .28 * np.sin(np.pi * np.clip(t, 0, 1) ** .5)),
    stem=lambda t: 1 - .4 * np.clip(t, 0, 1),
    even=lambda t: np.clip(1 - np.abs(2 * np.clip(t, 0, 1) - 1) ** 9, 0, 1) ** .5,
    flame=lambda t: np.sin(np.pi * np.clip(t, 0, 1) ** .55) ** 1.05,
    bell=lambda t: .34 + .42 * np.sqrt(np.clip(t, 0, 1)) + .30 * np.clip(t, 0, 1) ** 6,
    root=lambda t: (1 - np.clip(t, 0, 1)) ** .62 * (.75 + .25 * np.sin(np.clip(t, 0, 1) * 9) ** 2),
)


class Canvas:
    def __init__(self, seed=0, w=SIZE, h=SIZE):
        self.w, self.h = w, h
        self.x, self.y, self.grain = grid(w, h)
        self.rgb = np.zeros((h, w, 3), np.uint8)
        self.alpha = np.zeros((h, w), bool)
        self.rng = random.Random(seed)
        self.stack = []

    def vary(self, amount):
        return self.rng.uniform(-amount, amount)

    # ---- painting
    def part(self, mask, shade, colour, line='hard'):
        """line: 'hard' draws the dark rim, 'soft' the darkest tone, None leaves the edge to the group."""
        if not mask.any():
            return
        r = ramp(colour)
        if line:
            rim = grow(mask) & ~mask
            self.rgb[rim] = r.line if line == 'hard' else r.tones[0]
            self.alpha |= rim
            if self.stack:
                self.stack[-1][0] |= rim
        tone = np.clip((np.broadcast_to(shade, mask.shape) + self.grain) * 6, 0, 5.99).astype(int)
        self.rgb[mask] = r.tones[tone[mask]]
        self.alpha |= mask
        if self.stack:
            self.stack[-1][0] |= mask

    def group(self, colour='2A3A2A'):
        """Shapes painted inside share one dark rim."""
        return _Group(self, colour)

    # ---- shapes
    def stroke(self, points, width, colour, profile='leaf', tone=0., vein=0., line='hard', bend=.24, cut=0., tip=0.):
        p = np.array(points, np.float32)
        if len(p) == 2:
            p = np.array([p[0], (p[0] + p[1]) / 2, p[1]])
        t = np.linspace(0, 1, 44, dtype=np.float32)
        # Catmull-Rom through all points
        knots = np.vstack([2 * p[0] - p[1], p, 2 * p[-1] - p[-2]])
        u = t * (len(p) - 1)
        i = np.minimum(u.astype(int), len(p) - 2)
        f = (u - i)[:, None]
        a, b, c, d = knots[i], knots[i + 1], knots[i + 2], knots[i + 3]
        path = .5 * (2 * b + (c - a) * f + (2 * a - 5 * b + 4 * c - d) * f ** 2 + (3 * b - a - 3 * c + d) * f ** 3)
        along = np.gradient(path, axis=0)
        length = np.maximum(np.hypot(*along.T), 1e-4)
        along /= length[:, None]
        reach = width + 2
        x0, x1 = int(max(0, path[:, 0].min() - reach)), int(min(self.w, path[:, 0].max() + reach + 1))
        y0, y1 = int(max(0, path[:, 1].min() - reach)), int(min(self.h, path[:, 1].max() + reach + 1))
        if x0 >= x1 or y0 >= y1:
            return
        gx, gy = self.x[y0:y1, x0:x1], self.y[y0:y1, x0:x1]
        dx, dy = gx[..., None] - path[:, 0], gy[..., None] - path[:, 1]
        near = np.argmin(dx * dx + dy * dy, -1)
        dx, dy = gx - path[near, 0], gy - path[near, 1]
        ahead = dx * along[near, 0] + dy * along[near, 1]
        side = -dx * along[near, 1] + dy * along[near, 0]
        s = t[near] + ahead / (length[near] * 43)
        half = np.maximum(PROFILES[profile](s) * width, .01)
        inside = (np.abs(side) <= half) & (s >= -.02) & (s <= 1.02)
        v = np.clip(side / half, -1, 1)
        if cut:
            inside &= ~((np.abs(v) > .55) & (np.sin(s * cut * np.pi) < -.55))
        facing = -along[near, 1] * LIGHT[0] + along[near, 0] * LIGHT[1]
        shade = .47 + tone + bend * facing * np.sign(v) * np.abs(v) ** .45 - .10 * np.abs(v) ** 3 + (.10 + tip) * (s - .45)
        if vein:
            shade = np.where((np.abs(side) < .62) & (s < .86) & (half > 1.6), shade + vein, shade)
        mask = np.zeros_like(self.alpha)
        full = np.zeros((self.h, self.w), np.float32)
        mask[y0:y1, x0:x1], full[y0:y1, x0:x1] = inside, shade
        self.part(mask, full, colour, line)

    def leaf(self, x, y, angle, length, width, colour, droop=.3, tone=0., vein=.17, profile='leaf', line='hard', cut=0., tip=0.):
        """angle: degrees from upright, positive to the right. droop bends the tip down."""
        a = math.radians(angle)
        dx, dy = math.sin(a), -math.cos(a)
        self.stroke([(x, y), (x + dx * length * .52, y + dy * length * .52 - droop * length * .16),
                     (x + dx * length, y + dy * length + droop * length * .38)], width, colour, profile, tone, vein, line,
                    cut=cut, tip=tip)

    def ball(self, x, y, rx, ry=None, colour='FFFFFF', turn=0., tone=0., gloss=True, line='hard', pattern=None, flat=0.):
        ry = ry or rx
        a = math.radians(turn)
        X, Y = self.x, self.y
        u = ((X - x) * math.cos(a) + (Y - y) * math.sin(a)) / rx
        v = (-(X - x) * math.sin(a) + (Y - y) * math.cos(a)) / ry
        d = u * u + v * v
        mask = d <= 1
        z = np.sqrt(np.clip(1 - d, 0, 1))
        nx, ny = u * math.cos(a) - v * math.sin(a), u * math.sin(a) + v * math.cos(a)
        lit = nx * LIGHT[0] + ny * LIGHT[1] + z * LIGHT[2]
        shade = .20 + tone + .58 * np.clip(lit, 0, 1) * (1 - flat) + flat * .36 + .07 * np.clip(-lit, 0, 1)
        if pattern is not None:
            shade = shade + pattern(u, v, z)
        if gloss and min(rx, ry) >= 2.2:
            g = ((X - (x - rx * .36)) / max(1, rx * .24)) ** 2 + ((Y - (y - ry * .42)) / max(.8, ry * .17)) ** 2
            shade = np.where(g <= 1, 1, shade)
        self.part(mask, shade, colour, line)

    def facet(self, points, tone, colour, line='hard', slope=.0):
        """A flat convex face, for crystals and rocks."""
        p = np.array(points, np.float32)
        q = np.roll(p, -1, 0)
        X, Y = self.x, self.y
        turn = np.sign(np.sum(p[:, 0] * q[:, 1] - q[:, 0] * p[:, 1]))
        mask = np.ones_like(self.alpha)
        for (ax, ay), (bx, by) in zip(p, q):
            mask &= turn * ((bx - ax) * (Y - ay) - (by - ay) * (X - ax)) >= -.05
        top, bottom = p[:, 1].min(), p[:, 1].max()
        self.part(mask, tone + slope * (.5 - (Y - top) / max(1, bottom - top)), colour, line)

    def dots(self, spots, colour, tone=5):
        """Single bright pixels, only where something is painted already or anywhere when tone is negative."""
        r = ramp(colour)
        for x, y in spots:
            i, j = int(y), int(x)
            if 0 <= i < self.h and 0 <= j < self.w and (self.alpha[i, j] or tone < 0):
                self.rgb[i, j] = r.tones[abs(tone)]
                self.alpha[i, j] = True

    def lines(self, pairs, colour, tone=5):
        for (x0, y0), (x1, y1) in pairs:
            n = int(max(abs(x1 - x0), abs(y1 - y0))) + 1
            self.dots([(x0 + (x1 - x0) * k / n, y0 + (y1 - y0) * k / n) for k in range(n + 1)], colour, tone)

    # ---- finish
    def image(self, glow=None, strength=.5, stars=0, star='FFF3C4', reach=5):
        """Returns RGBA at twice the size. Rare herbs get a soft light around them and a few sparkles."""
        a = self.alpha
        X, Y = self.x, self.y
        rgba = np.zeros((self.h, self.w, 4), np.uint8)
        rgba[..., :3] = self.rgb
        rgba[..., 3] = a * 255
        if glow:
            soft = a.astype(np.float32)
            kernel = np.exp(-.5 * (np.arange(-14, 15) / reach) ** 2)
            kernel /= kernel.sum()
            for axis in (0, 1):
                soft = np.apply_along_axis(lambda m: np.convolve(m, kernel, 'same'), axis, soft)
            edge = np.clip(np.minimum(np.minimum(X, self.w - X), np.minimum(Y, self.h - Y)) / 5, 0, 1)
            light = np.clip(soft * 1.35, 0, 1) * strength * edge
            light = np.floor(light * 9) / 9
            rgba[~a, :3] = ramp(glow).tones[4]
            rgba[~a, 3] = (light[~a] * 255).astype(np.uint8)
        for k in range(stars):
            for _ in range(40):
                x, y = self.rng.randint(7, self.w - 8), self.rng.randint(6, self.h - 26)
                if not a[max(0, y - 3):y + 4, max(0, x - 3):x + 4].all():
                    break
            size = 3 if k % 2 == 0 else 2
            tones = ramp(star).tones
            for d in range(-size, size + 1):
                for px, py in ((x + d, y), (x, y + d)):
                    if 0 <= px < self.w and 0 <= py < self.h:
                        rgba[py, px] = (*tones[5 if abs(d) < size else 3], 255)
        return rgba.repeat(2, 0).repeat(2, 1)


class _Group:
    def __init__(self, canvas, colour):
        self.canvas, self.colour = canvas, colour

    def __enter__(self):
        self.canvas.stack.append([np.zeros((self.canvas.h, self.canvas.w), bool)])

    def __exit__(self, *_):
        c = self.canvas
        mask = c.stack.pop()[0]
        rim = grow(mask) & ~mask
        c.rgb[rim] = ramp(self.colour).line
        c.alpha |= rim
        if c.stack:
            c.stack[-1][0] |= mask | rim

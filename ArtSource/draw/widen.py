"""Mở rộng tranh vườn gốc từ một màn hình thành khu vườn lớn, chỉ dùng chính các mảng của tranh đó.

The four corners stay as painted. The skyline and fences continue as mirrored repeats, and the lawn between them is
quilted from small pieces of the original lawn, so no tile pattern shows.
"""
import sys
from pathlib import Path

import numpy as np
from PIL import Image

WIDTH, HEIGHT = 2952, 1672
LAWN = (430, 1380, 290, 800)
KOI = (((1498, 1576, 308, 360), (6, 50)), ((1540, 1616, 402, 454), (-22, -46)))


def blur(a, r):
    k = np.exp(-.5 * (np.arange(-3 * r, 3 * r + 1) / r) ** 2)
    k /= k.sum()
    for axis in (0, 1):
        pad = [(3 * r, 3 * r) if i == axis else (0, 0) for i in range(a.ndim)]
        a = np.apply_along_axis(lambda m: np.convolve(m, k, 'valid'), axis, np.pad(a, pad, 'edge'))
    return a


def reach(seed, allowed):
    """Flood fill by repeated sweeps, enough for a few large regions."""
    out = seed & allowed
    while True:
        before = out.sum()
        for axis, back in ((0, False), (0, True), (1, False), (1, True)):
            o = np.flip(out, axis) if back else out
            m = np.flip(allowed, axis) if back else allowed
            o, m = (o, m) if axis == 0 else (o.T, m.T)
            o = o.copy()
            for i in range(1, len(o)):
                o[i] |= o[i - 1] & m[i]
            o = o if axis == 0 else o.T
            out = np.flip(o, axis) if back else o
        if out.sum() == before:
            return out


def scenery(picture):
    """True for the painted frame around the lawn, False for the lawn with its small tufts and flowers."""
    f = picture.astype(np.float32)
    lawn = f[LAWN[2]:LAWN[3], LAWN[0]:LAWN[1]].reshape(-1, 3)
    base = np.median(lawn, 0)
    r, g, b = f[..., 0], f[..., 1], f[..., 2]
    grass = (np.abs(r - base[0]) < 46) & (np.abs(g - base[1]) < 42) & (np.abs(b - base[2]) < 44) & (g > r) & (r - b > 42)
    centre = np.zeros(grass.shape, bool)
    centre[LAWN[2] + 60:LAWN[3] - 60, LAWN[0] + 60:LAWN[1] - 60] = True
    inside = reach(centre, grass | centre)
    edge = np.zeros(grass.shape, bool)
    edge[0], edge[-1, :655], edge[-1, 1005:], edge[:, 0], edge[:, -1] = True, True, True, True, True
    return reach(edge, ~inside)


def quilt(source, width, height, rng, block=112, lap=36):
    """Image quilting (Efros and Freeman 2001): pieces overlap and are cut along the least visible seam."""
    step = block - lap
    out = np.zeros((height + block, width + block, 3), np.float32)
    h, w = source.shape[:2]
    for y in range(0, height, step):
        for x in range(0, width, step):
            best = None
            for _ in range(14):
                sy, sx = rng.integers(0, h - block), rng.integers(0, w - block)
                piece = source[sy:sy + block, sx:sx + block]
                cost = 0.
                if x:
                    cost += ((piece[:, :lap] - out[y:y + block, x:x + lap]) ** 2).mean()
                if y:
                    cost += ((piece[:lap] - out[y:y + lap, x:x + block]) ** 2).mean()
                if best is None or cost < best[0]:
                    best = cost, piece
            piece, mask = best[1], np.ones((block, block), bool)
            for vertical in (True, False):
                if not (x if vertical else y):
                    continue
                old = out[y:y + block, x:x + lap] if vertical else out[y:y + lap, x:x + block].transpose(1, 0, 2)
                new = piece[:, :lap] if vertical else piece[:lap].transpose(1, 0, 2)
                e = ((old - new) ** 2).sum(-1)
                for i in range(1, block):
                    left, right = np.roll(e[i - 1], 1), np.roll(e[i - 1], -1)
                    left[0] = right[-1] = np.inf
                    e[i] += np.minimum(np.minimum(left, right), e[i - 1])
                cut = int(e[-1].argmin())
                for i in range(block - 1, -1, -1):
                    if i < block - 1:
                        a, b = max(0, cut - 1), min(lap, cut + 2)
                        cut = a + int(e[i, a:b].argmin())
                    if vertical:
                        mask[i, :cut] = False
                    else:
                        mask[:cut, i] = False
            area = out[y:y + block, x:x + block]
            area[mask] = piece[mask]
    return out[:height, :width]


def widen(path):
    art = np.asarray(Image.open(path).convert('RGB')).copy()
    h, w = art.shape[:2]
    for (x0, x1, y0, y1), (dx, dy) in KOI:                  # The fish swim on their own in the game
        clean = art[y0 + dy:y1 + dy, x0 + dx:x1 + dx].astype(np.float32)
        m = np.zeros((y1 - y0, x1 - x0), np.float32)
        m[5:-5, 5:-5] = 1
        m = blur(m, 3)[..., None]
        art[y0:y1, x0:x1] = art[y0:y1, x0:x1] * (1 - m) + clean * m
    frame = scenery(art)
    rng = np.random.default_rng(12)
    lawn = art[LAWN[2]:LAWN[3], LAWN[0]:LAWN[1]].astype(np.float32)
    lawn = lawn / blur(lawn, 60) * lawn.mean((0, 1))        # Even light, so distant pieces fit together
    wide = quilt(lawn, WIDTH, HEIGHT, rng)
    weight = np.clip(blur(frame.astype(np.float32), 9) * 2.2, 0, 1)
    weight[frame] = 1

    def paste(x0, x1, y0, y1, to_x, to_y, flip=False, fade_in=0, fade_out=0, fade_left=0, skip=()):
        """skip: rectangles (x0, x1, y0, y1) of the original that are left out."""
        piece, m = art[y0:y1, x0:x1].astype(np.float32), weight[y0:y1, x0:x1].copy()
        for a, b, c, d in skip:
            m[max(0, c - y0):max(0, d - y0), max(0, a - x0):max(0, b - x0)] = 0
        if fade_left:
            m *= np.clip(np.arange(x1 - x0, dtype=np.float32) / fade_left, 0, 1)[None]
        if flip:
            piece, m = piece[:, ::-1], m[:, ::-1]
        row = np.arange(y1 - y0, dtype=np.float32)
        if fade_in:
            m *= np.clip(row / fade_in, 0, 1)[:, None]
        if fade_out:
            m *= np.clip((y1 - y0 - 1 - row) / fade_out, 0, 1)[:, None]
        area = wide[to_y:to_y + y1 - y0, to_x:to_x + x1 - x0]
        m = m[:area.shape[0], :area.shape[1], None]
        area[:] = area * (1 - m) + piece[:area.shape[0], :area.shape[1]] * m

    low, side = HEIGHT - h, WIDTH - w
    # Skyline: the stretch without the sun three times, every second one mirrored
    for k in range(3):
        paste(440, 1080, 0, 300, 440 + 640 * k, 0, flip=k == 1)
    paste(1080, 1260, 0, 300, 440 + 1920, 0)
    # West side: house, then the bamboo grove going south. Nearer pieces are pasted later and stand in front.
    paste(0, 440, 0, 634, 0, 0, fade_out=10)
    for y in (590, 860, 1040):
        paste(0, 206, 268, 634, 0, y, fade_in=8, fade_out=10, skip=[(84, 206, 0, 324)])
    # East side: the pond goes on behind its rocks
    paste(1260, w, 0, 590, side + 1260, 0, fade_out=20)
    for y in (536, 768, 1000):
        paste(1398, w, 306, 590, side + 1398, y, fade_in=30, fade_out=20)
    # South fence with its gate, then mirrored
    leaf = [(1232, 1262, 800, 836)]
    paste(380, 1262, 800, h, 380, low + 800, skip=leaf)
    paste(306, 1262, 800, h, 1262, low + 800, flip=True, fade_left=12, skip=leaf)
    paste(0, 380, 596, h, 0, low + 596, fade_in=10)
    paste(985, w, 512, h, side + 985, low + 512, fade_in=20)
    return np.clip(wide, 0, 255).astype(np.uint8), frame


if __name__ == '__main__':
    out, mask = widen(sys.argv[1])
    Image.fromarray(out).save(sys.argv[2])
    if len(sys.argv) > 3:
        Image.fromarray((mask * 255).astype(np.uint8)).save(sys.argv[3])

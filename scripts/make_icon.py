#!/usr/bin/env python3
"""Draw the mod icon (256x256 RGBA PNG) with the standard library only."""
import math
import struct
import sys
import zlib
from pathlib import Path

N = 256


def pixel(x, y):
    # Dark space background with a vertical gradient.
    t = y / (N - 1)
    r, g, b = int(10 + 14 * t), int(14 + 18 * t), int(36 + 40 * t)
    # Deterministic stars.
    h = (x * 73856093) ^ (y * 19349663)
    if h % 331 == 0:
        r, g, b = 220, 225, 255
    cx = cy = 128.0
    dx, dy = x + 0.5 - cx, y + 0.5 - cy
    d = math.hypot(dx, dy)
    # Planet.
    if d <= 62:
        k = 0.5 + 0.5 * (-dx - dy) / (62 * 1.5)
        r, g, b = int(40 + 70 * k), int(90 + 80 * k), int(170 + 60 * k)
    # Orbit ring (ellipse, tilted), drawn as a thin band.
    a = math.radians(-20)
    ex = dx * math.cos(a) - dy * math.sin(a)
    ey = dx * math.sin(a) + dy * math.cos(a)
    e = math.hypot(ex / 112.0, ey / 40.0)
    if abs(e - 1.0) < 0.035:
        front = ey > 0 or d > 62
        if front:
            r, g, b = 240, 170, 60
    # Green check mark (the "keep").
    for (x0, y0, x1, y1) in ((100, 130, 122, 154), (122, 154, 160, 102)):
        vx, vy = x1 - x0, y1 - y0
        L2 = vx * vx + vy * vy
        u = max(0.0, min(1.0, ((x - x0) * vx + (y - y0) * vy) / L2))
        if math.hypot(x - (x0 + u * vx), y - (y0 + u * vy)) <= 7:
            r, g, b = 80, 220, 110
    return r, g, b, 255


def chunk(tag, data):
    c = struct.pack(">I", len(data)) + tag + data
    return c + struct.pack(">I", zlib.crc32(tag + data) & 0xFFFFFFFF)


def build():
    raw = bytearray()
    for y in range(N):
        raw.append(0)
        for x in range(N):
            raw += bytes(pixel(x, y))
    ihdr = struct.pack(">IIBBBBB", N, N, 8, 6, 0, 0, 0)
    return (b"\x89PNG\r\n\x1a\n" + chunk(b"IHDR", ihdr)
            + chunk(b"IDAT", zlib.compress(bytes(raw), 9)) + chunk(b"IEND", b""))


if __name__ == "__main__":
    out = Path(sys.argv[1]) if len(sys.argv) > 1 else Path(__file__).resolve().parent.parent / "icon.png"
    out.write_bytes(build())
    print(f"wrote {out}")

"""Tinted MK2/MK3 icons for Laser Cannon.

No PIL on this machine, so the PNG is decoded/encoded with zlib + struct (same reader as AlienRifle).
The upstream icon is a warm orange/yellow beam; the two variants remap the warm pixels to cyan and
magenta at the same brightness, leaving everything else untouched. Run with --sample first to eyeball
the colour histogram, then run normally to write the two PNGs.
"""
import struct
import sys
import zlib
from pathlib import Path

ROOT = Path(__file__).resolve().parents[1]
ASSETS = ROOT / "src" / "LaserCannon" / "Assets"


def _paeth(a, b, c):
    p = a + b - c
    pa, pb, pc = abs(p - a), abs(p - b), abs(p - c)
    if pa <= pb and pa <= pc:
        return a
    return b if pb <= pc else c


def read_png(path):
    data = Path(path).read_bytes()
    assert data[:8] == b"\x89PNG\r\n\x1a\n", "not a PNG"
    pos, ihdr, idat, palette = 8, None, b"", None
    while pos < len(data):
        length, ctype = struct.unpack(">I4s", data[pos:pos + 8])
        body = data[pos + 8:pos + 8 + length]
        if ctype == b"IHDR":
            ihdr = struct.unpack(">IIBBBBB", body)
        elif ctype == b"IDAT":
            idat += body
        elif ctype == b"PLTE":
            palette = body
        pos += 12 + length
        if ctype == b"IEND":
            break
    w, h, depth, ctype_, comp, filt, inter = ihdr
    assert depth == 8 and inter == 0, "only 8-bit non-interlaced PNG supported"
    bpp = {0: 1, 2: 3, 3: 1, 4: 2, 6: 4}[ctype_]
    stride = w * bpp
    raw = zlib.decompress(idat)
    rows, prev = [], bytearray(stride)
    p = 0
    for _ in range(h):
        f = raw[p]
        p += 1
        line = bytearray(raw[p:p + stride])
        p += stride
        if f == 1:
            for i in range(bpp, stride):
                line[i] = (line[i] + line[i - bpp]) & 255
        elif f == 2:
            for i in range(stride):
                line[i] = (line[i] + prev[i]) & 255
        elif f == 3:
            for i in range(stride):
                line[i] = (line[i] + ((line[i - bpp] if i >= bpp else 0) + prev[i]) // 2) & 255
        elif f == 4:
            for i in range(stride):
                line[i] = (line[i] + _paeth(line[i - bpp] if i >= bpp else 0, prev[i],
                                            prev[i - bpp] if i >= bpp else 0)) & 255
        rows.append(line)
        prev = line
    out = []
    for line in rows:
        px = []
        for x in range(w):
            if ctype_ == 6:
                px.append(tuple(line[x * 4:x * 4 + 4]))
            elif ctype_ == 2:
                px.append((line[x * 3], line[x * 3 + 1], line[x * 3 + 2], 255))
            elif ctype_ == 0:
                v = line[x]
                px.append((v, v, v, 255))
            elif ctype_ == 4:
                v, a = line[x * 2], line[x * 2 + 1]
                px.append((v, v, v, a))
            else:
                idx = line[x]
                px.append((palette[idx * 3], palette[idx * 3 + 1], palette[idx * 3 + 2], 255))
        out.append(px)
    return w, h, out


def write_png(path, w, h, px):
    raw = bytearray()
    for y in range(h):
        raw.append(0)
        for x in range(w):
            raw.extend(px[y][x])

    def chunk(t, body):
        return struct.pack(">I", len(body)) + t + body + struct.pack(">I", zlib.crc32(t + body) & 0xFFFFFFFF)

    png = b"\x89PNG\r\n\x1a\n"
    png += chunk(b"IHDR", struct.pack(">IIBBBBB", w, h, 8, 6, 0, 0, 0))
    png += chunk(b"IDAT", zlib.compress(bytes(raw), 9))
    png += chunk(b"IEND", b"")
    Path(path).write_bytes(png)


def is_warm(r, g, b):
    # Yellow -> orange -> red band of the upstream beam, well away from the dark scanlines and any white.
    return r >= 110 and g >= 40 and r > b + 50 and g >= b


def sample():
    w, h, px = read_png(ASSETS / "LaserCannon.png")
    print(f"size: {w}x{h}")
    hist = {}
    warm = 0
    total = 0
    for y in range(h):
        for x in range(w):
            r, g, b, a = px[y][x]
            if a == 0:
                continue
            total += 1
            key = (r // 32 * 32, g // 32 * 32, b // 32 * 32)
            hist[key] = hist.get(key, 0) + 1
            if is_warm(r, g, b):
                warm += 1
    print(f"opaque: {total}, warm: {warm}")
    for (r, g, b), n in sorted(hist.items(), key=lambda kv: -kv[1])[:14]:
        print(f"  rgb({r:3d},{g:3d},{b:3d})  x{n}")


def gen():
    w, h, px = read_png(ASSETS / "LaserCannon.png")

    # The beam runs yellow (bright apex) -> orange -> red (darker base), so a plain "r/255" would flatten
    # the gradient. Scale by the perceptual luminance, normalised so the apex maps to the full colour.
    max_lum = 0.0
    for y in range(h):
        for x in range(w):
            r, g, b, a = px[y][x]
            if a and is_warm(r, g, b):
                lum = (0.299 * r + 0.587 * g + 0.114 * b) / 255.0
                if lum > max_lum:
                    max_lum = lum

    variants = {
        "LaserCannon_MK2.png": (0x26, 0xBF, 0xFF),  # ion cyan
        "LaserCannon_MK3.png": (0xFF, 0x40, 0xD9),  # kyanite magenta
    }
    for name, (tr, tg, tb) in variants.items():
        out = [[None] * w for _ in range(h)]
        for y in range(h):
            for x in range(w):
                r, g, b, a = px[y][x]
                if a and is_warm(r, g, b):
                    lum = (0.299 * r + 0.587 * g + 0.114 * b) / 255.0
                    k = min(1.0, lum / max_lum)
                    out[y][x] = (int(tr * k), int(tg * k), int(tb * k), a)
                else:
                    out[y][x] = (r, g, b, a)
        write_png(ASSETS / name, w, h, out)
        print("wrote", ASSETS / name)


if __name__ == "__main__":
    if "--sample" in sys.argv:
        sample()
    else:
        gen()

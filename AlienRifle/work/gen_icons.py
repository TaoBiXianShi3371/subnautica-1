"""Minimal PNG reader/writer plus the MK2/MK3 icon generator for Alien Rifle.

No PIL on this machine, so PNG decoding (filters 0-4) and encoding are done with zlib directly.
The generator replaces the orange body colour of the upstream icon with the variant's colour while
keeping each pixel's brightness, and stamps a small MK2/MK3 badge in the empty lower-left corner.
"""
import struct
import zlib
from pathlib import Path

ROOT = Path(__file__).resolve().parents[1]
ASSETS = ROOT / "src" / "AlienRifle" / "assets"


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
    assert depth == 8 and inter == 0, "only 8-bit non-interlaced PNG is supported"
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
    # Normalise to RGBA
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


FONT_5x7 = {
    "M": ["10001", "11011", "10101", "10001", "10001", "10001", "10001"],
    "K": ["10001", "10010", "10100", "11000", "10100", "10010", "10001"],
    "2": ["01110", "10001", "00001", "00010", "00100", "01000", "11111"],
    "3": ["11110", "00001", "00001", "01110", "00001", "00001", "11110"],
}


def stamp(px, text, x0, y0, scale, colour):
    x = x0
    for ch in text:
        glyph = FONT_5x7[ch]
        for gy, row in enumerate(glyph):
            for gx, bit in enumerate(row):
                if bit == "1":
                    for dy in range(scale):
                        for dx in range(scale):
                            yy, xx = y0 + gy * scale + dy, x + gx * scale + dx
                            if 0 <= yy < len(px) and 0 <= xx < len(px[0]):
                                px[yy][xx] = colour
        x += 6 * scale


def badge(px, text, x0, y0, scale, colour):
    """Dark pill with bright text so the label reads on any PDA background."""
    tw, th = (len(text) * 6 - 1) * scale, 7 * scale
    pad = scale * 2
    plate = (14, 22, 30, 224)
    for y in range(y0 - pad, y0 + th + pad):
        for x in range(x0 - pad, x0 + tw + pad):
            if 0 <= y < len(px) and 0 <= x < len(px[0]):
                px[y][x] = plate
    stamp(px, text, x0, y0, scale, colour)


def is_orange(r, g, b):
    return r >= 120 and r - b >= 60 and g > b


def main():
    w, h, px = read_png(ASSETS / "alienrifle.png")
    samples = {}
    for (x, y) in [(5, 5), (60, 60), (100, 80), (150, 150), (330, 250), (325, 265), (30, 370), (380, 380), (230, 300)]:
        samples[(x, y)] = px[y][x]
    print("samples:", samples)

    orange, total = 0, 0
    for y in range(h):
        for x in range(w):
            r, g, b, a = px[y][x]
            if a > 0:
                total += 1
                if is_orange(r, g, b):
                    orange += 1
    print(f"orange pixels: {orange}/{total}")

    variants = {
        "alienrifle_mk2.png": ("MK2", (0x26, 0xBF, 0xFF)),
        "alienrifle_mk3.png": ("MK3", (0xFF, 0x40, 0xD9)),
    }
    for name, (label, target) in variants.items():
        out = [[None] * w for _ in range(h)]
        for y in range(h):
            for x in range(w):
                r, g, b, a = px[y][x]
                if a and is_orange(r, g, b):
                    lum = r / 255.0
                    out[y][x] = (int(target[0] * lum), int(target[1] * lum), int(target[2] * lum), a)
                else:
                    out[y][x] = (r, g, b, a)
        # Badge in the empty lower-left corner: bright variant colour on a dark pill.
        scale = 9
        badge(out, label, 18, h - 18 - 7 * scale, scale, target + (255,))
        write_png(ASSETS / name, w, h, out)
        print("wrote", ASSETS / name)


if __name__ == "__main__":
    main()

"""Generate the Seamoth drill arm MK2 icon from the wiki reference image.

Reads the official Exosuit Drill Arm icon (128x128 RGBA), shifts the light metal parts
toward purple so the whole icon reads clearly as an upgrade, and stamps a small "MK2" label
in the lower-left corner (same 5x7 font as the Alien Rifle MK2).

The reference is downloaded on demand (nocookie serves webp by default; &format=original
returns the real PNG), so the script is self-contained.
"""
import struct
import tempfile
import zlib
from pathlib import Path

ROOT = Path(r"D:/CODE/deepseek workspace/subnautica/subnautica-1/SeamothArms")
REF_URL = (
    "https://static.wikia.nocookie.net/subnautica/images/6/6b/Exosuit_Drill_Arm.png"
    "/revision/latest?cb=20190425041806&format=original"
)
# The reference is a game sprite, so it is cached outside the repo (never committed).
REF = Path(tempfile.gettempdir()) / "seamoth_drill_arm_ref.png"
OUT = ROOT / "src" / "SeamothArms" / "Assets" / "seamothdrillarm_mk2.png"


def ensure_ref():
    if REF.exists():
        return REF
    import urllib.request
    req = urllib.request.Request(REF_URL, headers={"User-Agent": "Mozilla/5.0"})
    with urllib.request.urlopen(req, timeout=60) as resp:
        REF.write_bytes(resp.read())
    print("downloaded reference:", REF)
    return REF


def read_png(path):
    data = Path(path).read_bytes()
    pos, ihdr, idat = 8, None, b""
    while pos < len(data):
        length, ctype = struct.unpack(">I4s", data[pos:pos + 8])
        body = data[pos + 8:pos + 8 + length]
        if ctype == b"IHDR":
            ihdr = struct.unpack(">IIBBBBB", body)
        elif ctype == b"IDAT":
            idat += body
        pos += 12 + length
        if ctype == b"IEND":
            break
    w, h, depth, ctype_, comp, filt, inter = ihdr
    assert depth == 8 and ctype_ == 6 and inter == 0
    bpp = 4
    stride = w * bpp
    raw = zlib.decompress(idat)

    def paeth(a, b, c):
        p = a + b - c
        pa, pb, pc = abs(p - a), abs(p - b), abs(p - c)
        if pa <= pb and pa <= pc:
            return a
        return b if pb <= pc else c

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
                line[i] = (line[i] + paeth(line[i - bpp] if i >= bpp else 0, prev[i], prev[i - bpp] if i >= bpp else 0)) & 255
        rows.append(line)
        prev = line

    px = []
    for line in rows:
        rowpx = []
        for x in range(w):
            rowpx.append(list(line[x * 4:x * 4 + 4]))
        px.append(rowpx)
    return w, h, px


def is_blue(r, g, b, a):
    """Blue-dominant pixels (b > g > r) that are not the near-black drill bit: these are the arm metal."""
    if a < 30:
        return False
    return b > g and r < g


w, h, px = read_png(ensure_ref())

# Shift every blue-dominant pixel toward purple: pull red up toward blue, reduce green.
for y in range(h):
    for x in range(w):
        r, g, b, a = px[y][x]
        if is_blue(r, g, b, a):
            nr = min(255, (r + b) // 2)
            ng = int(g * 0.75)
            px[y][x] = [nr, ng, b, a]

# MK2 badge (dark pill + bright purple text) in the lower-left corner.
FONT = {
    "M": ["10001", "11011", "10101", "10001", "10001", "10001", "10001"],
    "K": ["10001", "10010", "10100", "11000", "10100", "10010", "10001"],
    "2": ["01110", "10001", "00001", "00010", "00100", "01000", "11111"],
}
scale = 3
margin = scale * 2
glyph_h = 7 * scale
advance = 6 * scale
text = "MK2"
text_w = len(text) * advance - scale
bx = margin
by = h - margin - glyph_h


def blend(x, y, color):
    r, g, b, a = color
    if not (0 <= x < w and 0 <= y < h):
        return
    r0, g0, b0, a0 = px[y][x]
    if a >= 255 or a0 == 0:
        px[y][x] = [r, g, b, a]
        return
    na = a + a0 * (255 - a) // 255
    if na <= 0:
        return
    px[y][x] = [
        (r * a + r0 * a0 * (255 - a) // 255) // na,
        (g * a + g0 * a0 * (255 - a) // 255) // na,
        (b * a + b0 * a0 * (255 - a) // 255) // na,
        na,
    ]


# pill
for y in range(by - margin, by + glyph_h + margin):
    for x in range(bx - margin, bx + text_w + margin):
        blend(x, y, (15, 23, 33, 230))
# text
cx = bx
for ch in text:
    glyph = FONT[ch]
    for gy, row in enumerate(glyph):
        for gx, bit in enumerate(row):
            if bit == "1":
                for dy in range(scale):
                    for dx in range(scale):
                        blend(cx + gx * scale + dx, by + gy * scale + dy, (235, 205, 255, 255))
    cx += advance


def write_png(path):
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
    print("wrote", path)


write_png(OUT)

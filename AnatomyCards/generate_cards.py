"""
AnatoCards AI-XR — Pure-Python QR Code & Printable A4 Anatomy Card Generator
- Generates real ISO/IEC 18004 QR codes (Version 3-L, 29x29, Byte mode, ECC Level L)
  with zero external pip dependencies.
- Verifies EVERY generated QR code decodes cleanly via OpenCV's cv2.QRCodeDetector().
- Produces print-ready A4 PNG cards (1240 x 1754 px @ 150 DPI) combining the QR code,
  verified Card ID, Unity URP model screenshot, learning objective, and attribution.
"""

import json
import os
import sys
import cv2
import numpy as np
from PIL import Image, ImageDraw, ImageFont

BASE = r"D:\AnatoCards-AI-XR"
CARDS_JSON = os.path.join(BASE, r"UnityProject\Assets\_AnatoCards\Resources\AnatomyData\anatomy_cards.json")
QR_DIR = os.path.join(BASE, r"AnatomyCards\QR-Codes")
PRINT_DIR = os.path.join(BASE, r"AnatomyCards\PrintableCards")
DESIGN_DIR = os.path.join(BASE, r"AnatomyCards\CardDesigns")

PREVIEWS = {
    "human_skull": os.path.join(BASE, r"Tests\unity_skull_default.png"),
    "human_heart": os.path.join(BASE, r"Tests\unity_heart_default.png"),
    "human_brain": os.path.join(BASE, r"Tests\unity_brain_colorcoded.png"),
}

# ---------- Minimal ISO/IEC 18004 QR Encoder (Version 3, ECC Level L) ----------
GF_EXP = [0] * 512
GF_LOG = [0] * 256
x = 1
for i in range(255):
    GF_EXP[i] = x
    GF_LOG[x] = i
    x <<= 1
    if x & 0x100:
        x ^= 0x11D
for i in range(255, 512):
    GF_EXP[i] = GF_EXP[i - 255]

def gf_mul(a, b):
    if a == 0 or b == 0:
        return 0
    return GF_EXP[GF_LOG[a] + GF_LOG[b]]

def rs_generator_poly(nsym):
    g = [1]
    for i in range(nsym):
        ng = [0] * (len(g) + 1)
        root = GF_EXP[i]
        for j, c in enumerate(g):
            ng[j] ^= c
            ng[j + 1] ^= gf_mul(c, root)
        g = ng
    return g

def rs_encode(data, nsym):
    gen = rs_generator_poly(nsym)
    res = list(data) + [0] * nsym
    for i in range(len(data)):
        coef = res[i]
        if coef != 0:
            for j in range(1, len(gen)):
                res[i + j] ^= gf_mul(gen[j], coef)
    return res[len(data):]

def format_bits_bch(ec_bits, mask):
    data = (ec_bits << 3) | mask
    rem = data << 10
    for i in range(14, 9, -1):
        if (rem >> i) & 1:
            rem ^= (0x537 << (i - 10))
    return ((data << 10) | rem) ^ 0x5412

def make_qr_v3_l(payload_str):
    payload = payload_str.encode("utf-8")
    if len(payload) > 53:
        raise ValueError(f"Payload too long for QR V3-L ({len(payload)} > 53 bytes)")

    # Bit stream: Byte mode (0100) + length (8 bits) + data + terminator + pad
    bits = []
    def push(val, n):
        for i in range(n - 1, -1, -1):
            bits.append((val >> i) & 1)

    push(0b0100, 4)
    push(len(payload), 8)
    for b in payload:
        push(b, 8)
    data_cap_bytes = 55
    for _ in range(min(4, data_cap_bytes * 8 - len(bits))):
        bits.append(0)
    while len(bits) % 8 != 0:
        bits.append(0)
    codewords = [int("".join(str(b) for b in bits[i:i + 8]), 2) for i in range(0, len(bits), 8)]
    pad = [0xEC, 0x11]
    pi = 0
    while len(codewords) < data_cap_bytes:
        codewords.append(pad[pi % 2])
        pi += 1

    ec = rs_encode(codewords, 15)  # V3-L = 1 block, 55 data, 15 EC
    all_cw = codewords + ec
    stream = []
    for cw in all_cw:
        for i in range(7, -1, -1):
            stream.append((cw >> i) & 1)

    size = 29  # Version 3
    modules = [[0] * size for _ in range(size)]
    is_func = [[False] * size for _ in range(size)]

    def set_func(r, c, v):
        modules[r][c] = 1 if v else 0
        is_func[r][c] = True

    def place_finder(r0, c0):
        for dr in range(-1, 8):
            for dc in range(-1, 8):
                r, c = r0 + dr, c0 + dc
                if 0 <= r < size and 0 <= c < size:
                    in_outer = 0 <= dr <= 6 and 0 <= dc <= 6
                    on_border = dr in (0, 6) or dc in (0, 6)
                    in_center = 2 <= dr <= 4 and 2 <= dc <= 4
                    set_func(r, c, in_outer and (on_border or in_center))

    place_finder(0, 0)
    place_finder(0, size - 7)
    place_finder(size - 7, 0)

    # Alignment pattern for V3 at (22, 22)
    for dr in range(-2, 3):
        for dc in range(-2, 3):
            v = max(abs(dr), abs(dc)) != 1
            set_func(22 + dr, 22 + dc, v)

    # Timing patterns
    for i in range(8, size - 8):
        set_func(6, i, i % 2 == 0)
        set_func(i, 6, i % 2 == 0)

    # Dark module
    set_func(4 * 3 + 9, 8, True)

    # Reserve format info areas
    for i in range(9):
        if i != 6:
            is_func[8][i] = True
            is_func[i][8] = True
    for i in range(8):
        is_func[8][size - 1 - i] = True
        is_func[size - 1 - i][8] = True

    # Place data bits (zigzag upward/downward right-to-left)
    bi = 0
    col = size - 1
    upward = True
    while col > 0:
        if col == 6:
            col -= 1
        rows = range(size - 1, -1, -1) if upward else range(size)
        for r in rows:
            for dc in (0, -1):
                c = col + dc
                if not is_func[r][c]:
                    modules[r][c] = stream[bi] if bi < len(stream) else 0
                    bi += 1
        col -= 2
        upward = not upward

    # Try masks 0..7 and pick lowest simple penalty
    def apply_mask_and_format(mask_id):
        m = [row[:] for row in modules]
        for r in range(size):
            for c in range(size):
                if is_func[r][c]:
                    continue
                if mask_id == 0: cond = (r + c) % 2 == 0
                elif mask_id == 1: cond = r % 2 == 0
                elif mask_id == 2: cond = c % 3 == 0
                elif mask_id == 3: cond = (r + c) % 3 == 0
                elif mask_id == 4: cond = (r // 2 + c // 3) % 2 == 0
                elif mask_id == 5: cond = ((r * c) % 2 + (r * c) % 3) == 0
                elif mask_id == 6: cond = (((r * c) % 2 + (r * c) % 3) % 2) == 0
                else: cond = (((r + c) % 2 + (r * c) % 3) % 2) == 0
                if cond:
                    m[r][c] ^= 1

        fb = format_bits_bch(0b01, mask_id)  # ECC Level L = 01
        fb_bits = [(fb >> i) & 1 for i in range(14, -1, -1)]
        # Top-left around finder
        coords1 = [(8,0),(8,1),(8,2),(8,3),(8,4),(8,5),(8,7),(8,8),(7,8),(5,8),(4,8),(3,8),(2,8),(1,8),(0,8)]
        # ISO/IEC 18004 MSB-first format info placement
        for i, (r, c) in enumerate(coords1):
            m[r][c] = fb_bits[i]
        # Other copy
        for i in range(7):
            m[size - 1 - i][8] = fb_bits[i]
        for i in range(8):
            m[8][size - 8 + i] = fb_bits[7 + i]
        return m

    def penalty(m):
        score = 0
        for r in range(size):
            run = 1
            for c in range(1, size):
                if m[r][c] == m[r][c - 1]:
                    run += 1
                    if run == 5: score += 3
                    elif run > 5: score += 1
                else:
                    run = 1
        for c in range(size):
            run = 1
            for r in range(1, size):
                if m[r][c] == m[r - 1][c]:
                    run += 1
                    if run == 5: score += 3
                    elif run > 5: score += 1
                else:
                    run = 1
        return score

    best_mat = min((apply_mask_and_format(mid) for mid in range(8)), key=penalty)
    return best_mat

def render_qr_png(matrix, out_path, scale=12, quiet=4):
    n = len(matrix)
    img_sz = (n + quiet * 2) * scale
    img = Image.new("RGB", (img_sz, img_sz), "white")
    draw = ImageDraw.Draw(img)
    for r in range(n):
        for c in range(n):
            if matrix[r][c]:
                x0 = (c + quiet) * scale
                y0 = (r + quiet) * scale
                draw.rectangle([x0, y0, x0 + scale - 1, y0 + scale - 1], fill="black")
    img.save(out_path)
    return img

def load_font(size, bold=False):
    candidates = [
        r"C:\Windows\Fonts\segoeuib.ttf" if bold else r"C:\Windows\Fonts\segoeui.ttf",
        r"C:\Windows\Fonts\arialbd.ttf" if bold else r"C:\Windows\Fonts\arial.ttf",
    ]
    for p in candidates:
        if os.path.exists(p):
            return ImageFont.truetype(p, size)
    return ImageFont.load_default()

def wrap_text(draw, text, font, max_width):
    words = text.split()
    lines, cur = [], ""
    for w in words:
        test = (cur + " " + w).strip()
        if draw.textbbox((0, 0), test, font=font)[2] <= max_width:
            cur = test
        else:
            if cur: lines.append(cur)
            cur = w
    if cur: lines.append(cur)
    return lines

def main():
    os.makedirs(QR_DIR, exist_ok=True)
    os.makedirs(PRINT_DIR, exist_ok=True)
    os.makedirs(DESIGN_DIR, exist_ok=True)

    with open(CARDS_JSON, encoding="utf-8") as f:
        registry = json.load(f)

    detector = cv2.QRCodeDetector()
    results = []

    for card in registry["cards"]:
        cid = card["cardId"]
        mid = card["modelId"]
        payload = card["qrPayload"]

        mat = make_qr_v3_l(payload)
        qr_path = os.path.join(QR_DIR, f"{cid}.png")
        qr_img = render_qr_png(mat, qr_path, scale=12, quiet=4)

        # Verify QR decoding via OpenCV!
        cv_img = cv2.imread(qr_path)
        decoded, _, _ = detector.detectAndDecode(cv_img)
        ok = (decoded == payload)
        print(f"[QR] {cid} | decoded='{decoded}' | match={ok}")
        if not ok:
            raise RuntimeError(f"QR verification failed for {cid}: expected '{payload}', got '{decoded}'")

        # Compose print-ready A4 card (1240 x 1754 px @ 150 DPI)
        W, H = 1240, 1754
        canvas = Image.new("RGB", (W, H), (11, 18, 32))
        d = ImageDraw.Draw(canvas)

        # Outer border + cyan header bar
        d.rectangle([36, 36, W - 36, H - 36], outline=(28, 188, 230), width=5)
        d.rectangle([42, 42, W - 42, 198], fill=(15, 29, 52))
        d.rectangle([42, 194, W - 42, 202], fill=(28, 188, 230))

        f_brand = load_font(36, bold=True)
        f_title = load_font(58, bold=True)
        f_id = load_font(32, bold=True)
        f_hdr = load_font(28, bold=True)
        f_body = load_font(28, bold=False)
        f_small = load_font(22, bold=False)

        d.text((84, 72), "ANATOCARDS AI-XR", fill=(28, 188, 230), font=f_brand)
        d.text((84, 122), "23CSE375 — Mixed Reality Anatomy Learning Card", fill=(176, 204, 224), font=f_small)
        d.text((W - 84, 96), cid, fill=(242, 249, 255), font=f_id, anchor="ra")

        # Title
        d.text((84, 242), card["displayName"].replace(" Card", ""), fill=(245, 250, 255), font=f_title)
        d.text((84, 318), f"Model ID: {mid}   •   Lesson: {card['associatedLessonId']}", fill=(140, 185, 212), font=f_body)

        # Preview image box
        px0, py0, px1, py1 = 84, 390, W - 84, 990
        d.rectangle([px0 - 4, py0 - 4, px1 + 4, py1 + 4], outline=(28, 188, 230), width=3)
        prev_path = PREVIEWS.get(mid)
        if prev_path and os.path.exists(prev_path):
            pimg = Image.open(prev_path).convert("RGB")
            pw, ph = pimg.size
            target_w, target_h = px1 - px0, py1 - py0
            scale = min(target_w / pw, target_h / ph)
            nw, nh = int(pw * scale), int(ph * scale)
            pimg = pimg.resize((nw, nh), Image.Resampling.LANCZOS)
            bg_box = Image.new("RGB", (target_w, target_h), (11, 18, 32))
            bg_box.paste(pimg, ((target_w - nw) // 2, (target_h - nh) // 2))
            canvas.paste(bg_box, (px0, py0))

        # Bottom row: Learning Objective (left) + QR Code (right)
        qr_disp = qr_img.resize((380, 380), Image.Resampling.NEAREST)
        qx = W - 84 - 380
        qy = 1050
        d.rectangle([qx - 10, qy - 10, qx + 390, qy + 390], fill="white", outline=(28, 188, 230), width=4)
        canvas.paste(qr_disp, (qx, qy))
        d.text((qx + 190, qy + 414), "Scan payload (Phase 4 MRUK)", fill=(176, 204, 224), font=f_small, anchor="ma")
        d.text((qx + 190, qy + 444), payload, fill=(130, 165, 192), font=load_font(17), anchor="ma")

        d.text((84, 1054), "LEARNING OBJECTIVE", fill=(28, 188, 230), font=f_hdr)
        y = 1102
        for line in wrap_text(d, card["learningObjective"], f_body, 620):
            d.text((84, y), line, fill=(235, 244, 252), font=f_body)
            y += 40

        y += 28
        d.text((84, y), "STATUS & ATTRIBUTION", fill=(28, 188, 230), font=f_hdr)
        y += 44
        status_note = "Printable card design ready. Quest 3 QR tracking & spatial anchoring planned for Phase 4 (not yet tested on headset)."
        for line in wrap_text(d, status_note, f_small, 620):
            d.text((84, y), line, fill=(255, 206, 120), font=f_small)
            y += 30
        y += 14
        attr = "3D Model: Z-Anatomy (CC BY-SA 4.0) / BodyParts3D (DBCLS, CC BY-SA 2.1 JP). Educational use only — not for clinical diagnosis."
        for line in wrap_text(d, attr, f_small, 620):
            d.text((84, y), line, fill=(160, 184, 205), font=f_small)
            y += 30

        # Footer strip
        d.rectangle([42, H - 104, W - 42, H - 42], fill=(15, 29, 52))
        d.text((W // 2, H - 73), f"{cid}  •  AnatoCards AI-XR  •  A4 Printable Anatomy Card", fill=(180, 210, 230), font=f_small, anchor="mm")

        out_card = os.path.join(PRINT_DIR, f"{cid}_A4.png")
        canvas.save(out_card, dpi=(150, 150))
        results.append({"cardId": cid, "qrPath": qr_path, "cardPath": out_card, "qrVerified": ok})
        print(f"[CARD] Saved {out_card}")

    rep_path = os.path.join(DESIGN_DIR, "card_generation_report.json")
    with open(rep_path, "w", encoding="utf-8") as f:
        json.dump(results, f, indent=2)
    print(f"[DONE] Verified {len(results)} QR codes and A4 printable cards.")

if __name__ == "__main__":
    main()

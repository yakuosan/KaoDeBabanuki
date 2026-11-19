#!/usr/bin/env python3
"""カオでババぬき 画面モック生成スクリプト（v2：夜の公民館・勝負番組スタイル）

SPEC.md の 6章（レイアウト）と 7章（アート）の数値をそのまま使って SVG を書き出す。
使い方:  python3 Docs/mockups/make_mockups.py
出力:    Docs/mockups/0X_*.svg
PNG化:   CODEX_HANDOFF.md 4章の Chrome ヘッドレスのコマンド
旧版（子ども向けの明るいスタイル）は v1_kids/ に保管。
"""
import math
import os

OUT = os.path.dirname(os.path.abspath(__file__))

# ---- パレット（SPEC 7-2） ----
SUMI, KINARI, SHU, AI, KIN, KARASHI, MATCHA = "#1E1B18", "#F3E9D2", "#D2462F", "#1F3557", "#C9A24A", "#E0B232", "#7E9A5C"
WALL, FUSUMA, FUSUMA_PAT, TATAMI, TATAMI_EDGE = "#CFC2A6", "#E6DCC4", "#B9A98A", "#BFAE7C", "#3F4F35"
TABLE, TABLE_EDGE, FUTON, MIKAN, HETA = "#7A4B2A", "#5A3520", "#A8382A", "#E8892A", "#4F7A3A"
SWEAT, BLUSH, PAPER, WIPE_BG = "#9FD3F0", "#D2462F", "#FBF6EA", "#5D6B73"
GOTHIC = "'Zen Kaku Gothic New','Hiragino Sans','Hiragino Kaku Gothic ProN',sans-serif"
HEAVY = "'Dela Gothic One','Hiragino Sans','Hiragino Kaku Gothic ProN',sans-serif"
MINCHO = "'Shippori Mincho B1','Hiragino Mincho ProN','Yu Mincho',serif"
OUTLINE = 3.5  # 墨の輪郭線（px、1080p基準）

# ---- キャラ（SPEC 7-4） ----
CHARS = {
    "kaoru": dict(skin="#F2CDAE", hair="#2A2420", cloth="#E7E3D6"),
    "haru": dict(skin="#F6D6BC", hair="#4A3424", cloth="#D9B54A"),
    "takumi": dict(skin="#E9C19E", hair="#1E1B18", cloth="#2B2B30"),
    "tome": dict(skin="#E8C6A8", hair="#D9D6CF", cloth="#F3F1EA"),
    "misaki": dict(skin="#F0CBAE", hair="#3A2622", cloth="#7A6A58"),
    "gen": dict(skin="#D9A982", hair="#4A3A2C", cloth="#A8875A"),
}
ADULT = {"kaoru", "takumi", "tome", "misaki", "gen", "mirror"}
_uid = [0]


def uid(prefix):
    _uid[0] += 1
    return f"{prefix}{_uid[0]}"


def darker(hex_color, f=0.88):
    h = hex_color.lstrip("#")
    r, g, b = (int(h[i:i + 2], 16) for i in (0, 2, 4))
    return "#%02X%02X%02X" % (min(255, int(r * f)), min(255, int(g * f)), min(255, int(b * f)))


def ol(w=OUTLINE):
    return f'stroke="{SUMI}" stroke-width="{w}" stroke-linejoin="round"'


def defs():
    return f"""<defs>
<filter id="hard" x="-20%" y="-20%" width="140%" height="140%">
 <feOffset in="SourceAlpha" dx="6" dy="8" result="o"/>
 <feFlood flood-color="{SUMI}" flood-opacity="0.32"/><feComposite in2="o" operator="in" result="sh"/>
 <feMerge><feMergeNode in="sh"/><feMergeNode in="SourceGraphic"/></feMerge>
</filter>
<filter id="dim"><feColorMatrix type="matrix" values="0.62 0 0 0 0 0 0.62 0 0 0 0 0 0.66 0 0 0 0 0 1 0"/></filter>
<pattern id="halftone" width="12" height="12" patternUnits="userSpaceOnUse">
 <circle cx="3" cy="3" r="2.1" fill="{SUMI}"/><circle cx="9" cy="9" r="2.1" fill="{SUMI}"/>
</pattern>
<pattern id="asanoha" width="64" height="64" patternUnits="userSpaceOnUse">
 <rect width="64" height="64" fill="{AI}"/>
 <path d="M0,0 L64,64 M64,0 L0,64 M32,0 L32,64 M0,32 L64,32 M0,0 L32,32 L64,0 M0,64 L32,32 L64,64" stroke="{KIN}" stroke-width="1.6" opacity="0.55" fill="none"/>
</pattern>
<pattern id="koshi" width="90" height="90" patternUnits="userSpaceOnUse">
 <rect width="90" height="90" fill="{FUTON}"/>
 <path d="M0,0 H90 M0,45 H90 M0,0 V90 M45,0 V90" stroke="{KINARI}" stroke-width="4" opacity="0.35"/>
 <path d="M0,22 H90 M22,0 V90 M0,67 H90 M67,0 V90" stroke="{SUMI}" stroke-width="2" opacity="0.25"/>
</pattern>
<radialGradient id="spot" cx="52%" cy="62%" r="62%">
 <stop offset="0%" stop-color="#FFF4D6" stop-opacity="0.16"/>
 <stop offset="45%" stop-color="#000" stop-opacity="0"/>
 <stop offset="100%" stop-color="#000" stop-opacity="0.6"/>
</radialGradient>
<radialGradient id="spotTitle" cx="50%" cy="58%" r="60%">
 <stop offset="0%" stop-color="#FFF4D6" stop-opacity="0.12"/>
 <stop offset="40%" stop-color="#000" stop-opacity="0.15"/>
 <stop offset="100%" stop-color="#000" stop-opacity="0.78"/>
</radialGradient>
</defs>"""


def text(x, y, s, size=44, fill=SUMI, anchor="middle", weight=700, family=GOTHIC, stroke=None, sw=0, extra=""):
    st = f' stroke="{stroke}" stroke-width="{sw}" paint-order="stroke" stroke-linejoin="round"' if stroke else ""
    return (f'<text x="{x}" y="{y}" font-family="{family}" font-size="{size}" font-weight="{weight}" '
            f'fill="{fill}" text-anchor="{anchor}"{st} {extra}>{s}</text>')


# ---------------------------------------------------------------- 顔（SPEC 7-3）
def face(cx, cy, R, who, st=None, body=True):
    base = dict(gx=0, gy=0, brow=0, mouth=0, open=0, sweat=0, blush=0, nostril=0)
    base.update(st or {})
    st = base
    c = CHARS["kaoru" if who == "mirror" else who]
    skin, hair, cloth = c["skin"], c["hair"], c["cloth"]
    if who == "mirror":
        skin, hair, cloth = "#BFD0E6", "#5E7499", "#BFD0E6"
    RY = 1.1  # 頭は縦長の楕円

    def P(x, y):
        return cx + x * R, cy - y * R

    def hp(seq):
        """[(x,y), "C", (x,y)...] を path 文字列に（座標は顔の正規化座標）。"""
        out = []
        for i, t in enumerate(seq):
            if isinstance(t, str):
                out.append(t)
            else:
                x, y = P(*t)
                out.append(("M" if i == 0 else "") + f"{x:.1f},{y:.1f}")
        d = " ".join(out)
        return d if d.endswith("Z") else d + " Z"

    g = []
    # ---- 体（肩） ----
    if body:
        bx, by = P(0, -1.75)
        b = [f'<path d="M{bx-R*1.55},{by+R*0.95} Q{bx-R*1.5},{by-R*0.7} {bx-R*0.55},{by-R*0.78} L{bx+R*0.55},{by-R*0.78} Q{bx+R*1.5},{by-R*0.7} {bx+R*1.55},{by+R*0.95}Z" fill="{cloth}" {ol()}/>']
        nx, ny = P(0, -0.95)
        b.append(f'<rect x="{nx-R*0.28}" y="{ny}" width="{R*0.56}" height="{R*0.45}" fill="{darker(skin)}" {ol()}/>')
        if who in ("kaoru", "mirror"):  # 白シャツの襟＋ゆるんだ朱ネクタイ
            b.append(f'<path d="M{bx-R*0.42},{by-R*0.8} L{bx-R*0.05},{by-R*0.38} L{bx-R*0.12},{by-R*0.82}Z M{bx+R*0.42},{by-R*0.8} L{bx+R*0.05},{by-R*0.38} L{bx+R*0.12},{by-R*0.82}Z" fill="#FFFFFF" {ol()}/>')
            if who == "kaoru":
                b.append(f'<path d="M{bx-R*0.09},{by-R*0.52} L{bx+R*0.11},{by-R*0.5} L{bx+R*0.2},{by+R*0.55} L{bx+R*0.02},{by+R*0.68} L{bx-R*0.07},{by+R*0.5}Z" fill="{SHU}" {ol()} transform="rotate(16 {bx} {by-R*0.5})"/>')
        if who == "takumi":  # タートルネック
            b.append(f'<rect x="{bx-R*0.4}" y="{by-R*0.98}" width="{R*0.8}" height="{R*0.32}" rx="{R*0.1}" fill="{cloth}" {ol()}/>')
        if who == "tome":  # 割烹着＋えんじの襟
            b.append(f'<path d="M{bx-R*0.45},{by-R*0.78} L{bx},{by-R*0.2} L{bx+R*0.45},{by-R*0.78}" fill="none" stroke="#7E2E3A" stroke-width="{R*0.13}"/>')
        if who == "misaki":  # カーディガンのボタン
            for i in range(3):
                b.append(f'<circle cx="{bx}" cy="{by-R*0.45+i*R*0.32}" r="{R*0.05}" fill="{KINARI}" {ol()}/>')
        if who == "haru":  # スモックの襟
            b.append(f'<path d="M{bx-R*0.5},{by-R*0.78} Q{bx-R*0.25},{by-R*0.35} {bx},{by-R*0.7} Q{bx+R*0.25},{by-R*0.35} {bx+R*0.5},{by-R*0.78}" fill="{KINARI}" {ol()}/>')
        if who == "gen":  # トレンチの襟
            b.append(f'<path d="M{bx-R*0.6},{by-R*0.75} L{bx-R*0.15},{by-R*0.1} L{bx-R*0.1},{by-R*0.75}Z M{bx+R*0.6},{by-R*0.75} L{bx+R*0.15},{by-R*0.1} L{bx+R*0.1},{by-R*0.75}Z" fill="{darker(cloth)}" {ol()}/>')
        g.append('<g filter="url(#hard)">' + "".join(b) + "</g>")

    head = []
    # ---- 後ろ髪・耳 ----
    if who == "haru":
        x, y = P(0, 0.15)
        head.append(f'<circle cx="{x}" cy="{y}" r="{R*1.12}" fill="{hair}" {ol()}/>')
    if who == "tome":
        x, y = P(0, 1.2)
        head.append(f'<circle cx="{x}" cy="{y}" r="{R*0.36}" fill="{hair}" {ol()}/>')
    if who == "misaki":
        x, y = P(0.2, 1.1)
        head.append(f'<ellipse cx="{x}" cy="{y}" rx="{R*0.42}" ry="{R*0.3}" fill="{hair}" {ol()}/>')
    for side in (-1, 1):
        x, y = P(side * 0.98, 0)
        head.append(f'<ellipse cx="{x}" cy="{y}" rx="{R*0.16}" ry="{R*0.22}" fill="{skin}" {ol()}/>')
    head.append(f'<ellipse cx="{cx}" cy="{cy}" rx="{R}" ry="{R*RY}" fill="{skin}" {ol()}/>')

    # ---- 前髪・帽子 ----
    def cap_path(y_edge, top=1.16, bulge=0.0):
        x0, y0 = P(-1.0, y_edge)
        x1, y1 = P(1.0, y_edge)
        _, yt = P(0, top)
        _, yb = P(0, y_edge - bulge)
        return f'M{x0},{y0} C{x0},{yt} {x1},{yt} {x1},{y1} Q{cx},{yb} {x0},{y0}Z'

    if who in ("kaoru", "mirror"):
        head.append(f'<path d="{hp([(-1.0,0.25),"C",(-1.05,1.42),(1.05,1.42),(1.0,0.3),"Q",(0.85,0.58),(0.5,0.62),"Q",(-0.05,0.74),(-0.5,0.52),"Q",(-0.82,0.42),(-1.0,0.25)])}" fill="{hair}" {ol()}/>')
        head.append(f'<path d="{hp([(-0.35,1.12),"Q",(0.15,0.85),(0.7,0.62)])}" fill="none" stroke="#6A5A50" stroke-width="{R*0.03}" opacity="0.7"/>')
        x, y = P(0.12, 1.2)  # アホ毛1本（バカゲー担当）
        head.append(f'<path d="M{x},{y} C{x+R*0.05},{y-R*0.5} {x+R*0.5},{y-R*0.45} {x+R*0.32},{y-R*0.16}" fill="none" stroke="{SUMI}" stroke-width="{R*0.07+OUTLINE}" stroke-linecap="round"/>'
                    f'<path d="M{x},{y} C{x+R*0.05},{y-R*0.5} {x+R*0.5},{y-R*0.45} {x+R*0.32},{y-R*0.16}" fill="none" stroke="{hair}" stroke-width="{R*0.07}" stroke-linecap="round"/>')
    if who == "haru":
        head.append(f'<path d="{cap_path(0.58, 1.4, -0.02)}" fill="{hair}" {ol()}/>')
        x, y = P(0, 1.02)
        head.append(f'<ellipse cx="{x}" cy="{y+R*0.06}" rx="{R*1.02}" ry="{R*0.13}" fill="{AI}" {ol()}/>')
        head.append(f'<path d="M{cx-R*0.72},{y} A{R*0.72} {R*0.55} 0 0 1 {cx+R*0.72},{y} Z" fill="#D9B54A" {ol()}/>')
    if who == "takumi":
        head.append(f'<path d="{hp([(-0.98,0.3),"C",(-1.02,1.45),(1.02,1.45),(0.98,0.3),"Q",(0.82,0.72),(0.3,0.76),"L",(0,0.64),"L",(-0.3,0.76),"Q",(-0.82,0.72),(-0.98,0.3)])}" fill="{hair}" {ol()}/>')
        head.append(f'<path d="{hp([(0.0,0.66),"Q",(0.1,1.0),(0.0,1.22)])} M{P(-0.4,0.8)[0]},{P(-0.4,0.8)[1]} Q{P(-0.5,1.05)[0]},{P(-0.5,1.05)[1]} {P(-0.35,1.2)[0]},{P(-0.35,1.2)[1]}" fill="none" stroke="#4A4650" stroke-width="{R*0.03}"/>')
    if who == "tome":
        head.append(f'<path d="{hp([(-0.95,0.4),"C",(-1.0,1.38),(1.0,1.38),(0.95,0.4),"Q",(0.0,0.82),(-0.95,0.4)])}" fill="{hair}" {ol()}/>')
    if who == "misaki":
        head.append(f'<path d="{hp([(-1.04,-0.15),"C",(-1.12,1.45),(1.12,1.45),(1.04,-0.15),"L",(0.86,-0.1),"Q",(0.84,0.56),(0.06,0.7),"Q",(-0.84,0.56),(-0.86,-0.1),"Z"])}" fill="{hair}" {ol()}/>')
    if who == "gen":
        x, y = P(0, 0.62)
        head.append(f'<path d="M{cx-R*1.0},{y} C{cx-R*1.0},{cy-R*1.75} {cx+R*1.0},{cy-R*1.75} {cx+R*1.0},{y}Z" fill="#7A5E40" {ol()}/>')
        for i in range(-3, 4):
            head.append(f'<line x1="{cx+i*R*0.24}" y1="{y-R*0.04}" x2="{cx+i*R*0.18}" y2="{y-R*0.8}" stroke="#5A4430" stroke-width="{R*0.05}"/>')
        head.append(f'<path d="M{cx-R*1.15},{y} Q{cx},{y+R*0.2} {cx+R*1.15},{y} Q{cx},{y-R*0.06} {cx-R*1.15},{y}Z" fill="#5A4430" {ol()}/>')
    g.append('<g filter="url(#hard)">' + "".join(head) + "</g>")

    # ---- 顔パーツ ----
    f = []
    part = "#3E5478" if who == "mirror" else SUMI
    # 赤面：斜線（マンガの照れ）
    op = min(1.0, st["blush"] + (0.45 if who == "haru" else 0))
    if op > 0.05:
        for side in (-1, 1):
            x, y = P(side * 0.6, -0.2)
            for k in range(4):
                xx = x - R * 0.15 + k * R * 0.09
                f.append(f'<line x1="{xx}" y1="{y+R*0.08}" x2="{xx+R*0.07}" y2="{y-R*0.08}" stroke="{BLUSH}" stroke-width="{R*0.035}" stroke-linecap="round" opacity="{op:.2f}"/>')
    # 目（大人は半目ぎみ。眉を上げると見開く）
    lid = 0.35 if who in ADULT else 0.08
    lid = max(0.0, min(0.7, lid - st["brow"] * 0.3))
    if who == "tome":
        lid = 0.55
    for side in (-1, 1):
        ex, ey = P(side * 0.36, 0.12)
        rx, ry = R * 0.22, R * 0.17
        cid = uid("eye")
        f.append(f'<clipPath id="{cid}"><ellipse cx="{ex}" cy="{ey}" rx="{rx}" ry="{ry}"/></clipPath>')
        f.append(f'<ellipse cx="{ex}" cy="{ey}" rx="{rx}" ry="{ry}" fill="#FFFDF6"/>')
        px, py = ex + st["gx"] * 0.12 * R, ey - st["gy"] * 0.09 * R
        f.append(f'<g clip-path="url(#{cid})"><circle cx="{px}" cy="{py}" r="{R*0.085}" fill="{part}"/>')
        if who != "mirror":
            f.append(f'<circle cx="{px+R*0.03}" cy="{py-R*0.03}" r="{R*0.022}" fill="#FFFFFF"/>')
        f.append(f'<rect x="{ex-rx}" y="{ey-ry}" width="{rx*2}" height="{ry*2*lid}" fill="{skin}"/></g>')
        ly = ey - ry + ry * 2 * lid
        f.append(f'<path d="M{ex-rx*1.08},{ly+ry*0.25*(1-lid)} Q{ex},{ly-ry*0.35*(1-lid)} {ex+rx*1.08},{ly+ry*0.25*(1-lid)}" fill="none" stroke="{part}" stroke-width="{R*0.045}" stroke-linecap="round"/>')
        if who == "misaki":
            f.append(f'<ellipse cx="{ex}" cy="{ey}" rx="{R*0.29}" ry="{R*0.22}" fill="none" stroke="{SHU}" stroke-width="{R*0.035}"/>')
        if who == "takumi":
            f.append(f'<rect x="{ex-R*0.3}" y="{ey-R*0.2}" width="{R*0.6}" height="{R*0.36}" rx="{R*0.05}" fill="none" stroke="{SUMI}" stroke-width="{R*0.035}"/>')
    if who in ("misaki", "takumi"):
        a, b = P(-0.07, 0.14)
        f.append(f'<line x1="{a}" y1="{b}" x2="{cx+R*0.07}" y2="{b}" stroke="{SHU if who=="misaki" else SUMI}" stroke-width="{R*0.035}"/>')
    # 眉（太い筆の形）
    for side in (-1, 1):
        bx, by = P(side * 0.36, 0.5 + st["brow"] * 0.14)
        ang = st["brow"] * 18 * (1 if side < 0 else -1)
        bc = part if who == "mirror" else ("#A9A49A" if who == "tome" else hair)
        f.append(f'<path d="M{bx-R*0.21},{by+R*0.03} Q{bx},{by-R*0.07} {bx+R*0.21},{by+R*0.01} L{bx+R*0.2},{by+R*0.07} Q{bx},{by-R*0.01} {bx-R*0.21},{by+R*0.08}Z" fill="{bc}" transform="rotate({-ang} {bx} {by})"/>')
    # 鼻（線＋小鼻）
    nx, ny = P(0.0, -0.12)
    f.append(f'<path d="M{nx-R*0.02},{ny-R*0.28} Q{nx+R*0.1},{ny-R*0.02} {nx+R*0.02},{ny+R*0.05}" fill="none" stroke="{darker(skin,0.72)}" stroke-width="{R*0.03}" stroke-linecap="round"/>')
    for side in (-1, 1):
        x, y = P(side * 0.065, -0.17)
        rr = R * (0.022 + st["nostril"] * 0.03)
        f.append(f'<ellipse cx="{x}" cy="{y}" rx="{rr}" ry="{rr*0.8}" fill="{part}"/>')
    if st["nostril"] > 0.5:  # 小鼻のふくらみ線
        for side in (-1, 1):
            x, y = P(side * 0.15, -0.12)
            f.append(f'<path d="M{x},{y-R*0.04} q{side*R*0.05},{R*0.05} 0,{R*0.1}" fill="none" stroke="{part}" stroke-width="{R*0.022}"/>')
    # ほうれい線と目尻のしわ
    if who in ("tome", "gen"):
        for side in (-1, 1):
            x, y = P(side * 0.2, -0.22)
            f.append(f'<path d="M{x},{y} q{side*R*0.12},{R*0.18} {side*R*0.05},{R*0.3}" fill="none" stroke="{darker(skin,0.75)}" stroke-width="{R*0.025}"/>')
            x, y = P(side * 0.64, 0.12)
            f.append(f'<path d="M{x},{y} l{side*R*0.12},{-R*0.04} M{x},{y+R*0.05} l{side*R*0.12},{R*0.02}" stroke="{darker(skin,0.75)}" stroke-width="{R*0.022}"/>')
    # 口（太い1本線。開くと歯が見える）
    mx, my = P(0, -0.5)
    if st["open"] > 0.05:
        w, h = R * 0.26 * (0.6 + 0.4 * st["open"]), R * 0.2 * st["open"]
        f.append(f'<path d="M{mx-w},{my} Q{mx},{my-h*0.5} {mx+w},{my} Q{mx},{my+h*1.6} {mx-w},{my}Z" fill="#5A1E1E" stroke="{part}" stroke-width="{R*0.04}"/>')
        f.append(f'<rect x="{mx-w*0.7}" y="{my-h*0.2}" width="{w*1.4}" height="{h*0.35}" fill="#FFFDF6"/>')
    else:
        w = R * 0.3
        d = st["mouth"] * R * 0.16
        f.append(f'<path d="M{mx-w},{my-d*0.4} Q{mx},{my+d*1.2} {mx+w},{my-d*0.4}" fill="none" stroke="{part}" stroke-width="{R*0.055}" stroke-linecap="round"/>')
    if who == "gen":  # 無精ひげとパイプ
        for i in range(18):
            a = math.pi * (1.05 + 0.9 * i / 17)
            x, y = P(0.42 * math.cos(a), -0.62 + 0.3 * math.sin(a))
            f.append(f'<circle cx="{x}" cy="{y}" r="{R*0.018}" fill="{hair}" opacity="0.75"/>')
        px0, py0 = P(0.26, -0.52)
        f.append(f'<path d="M{px0},{py0} l{R*0.38},{R*0.12}" stroke="{SUMI}" stroke-width="{R*0.06}" stroke-linecap="round"/>')
        f.append(f'<circle cx="{px0+R*0.46}" cy="{py0+R*0.12}" r="{R*0.1}" fill="none" stroke="{SUMI}" stroke-width="{R*0.04}"/>')
    # 汗：大粒＋額の縦線（冷や汗）
    for (sx, sy), th in zip(((0.9, 0.42), (-0.94, 0.28), (0.74, 0.86)), (0.15, 0.45, 0.75)):
        if st["sweat"] > th:
            x, y = P(sx, sy)
            h = R * 0.27
            f.append(f'<path d="M{x},{y-h/2} C{x+h*0.48},{y} {x+h*0.38},{y+h/2} {x},{y+h/2} C{x-h*0.38},{y+h/2} {x-h*0.48},{y} {x},{y-h/2}Z" fill="{SWEAT}" stroke="{SUMI}" stroke-width="{max(2, R*0.02)}"/>')
            f.append(f'<ellipse cx="{x-h*0.1}" cy="{y+h*0.05}" rx="{h*0.07}" ry="{h*0.13}" fill="#FFFFFF" opacity="0.9"/>')
    if st["sweat"] > 0.6:
        for k in range(5):
            x, y = P(-0.3 + k * 0.15, 0.4)
            f.append(f'<line x1="{x}" y1="{y-R*0.35}" x2="{x}" y2="{y-R*(0.35-0.25-0.06*(k%2))}" stroke="#4E7FB0" stroke-width="{R*0.022}" opacity="0.8"/>')
    g.append("".join(f))
    if who == "mirror":
        g.insert(0, f'<ellipse cx="{cx}" cy="{cy+R*0.35}" rx="{R*1.85}" ry="{R*2.15}" fill="#DCE6F2" stroke="{KIN}" stroke-width="{R*0.12}"/>')
    return "<g>" + "".join(g) + "</g>"


# ---------------------------------------------------------------- 背景（SPEC 7-5）
def background(kotatsu=True, banner=True):
    s = [f'<rect width="1920" height="1080" fill="{TATAMI}"/>',
         f'<rect width="1920" height="594" fill="{WALL}"/>',
         f'<rect y="70" width="1920" height="34" fill="{TABLE}"/>']
    for i in range(4):  # ふすま（渋い山並みの柄）
        x = 180 + i * 400
        s.append(f'<rect x="{x}" y="128" width="380" height="466" fill="{FUSUMA}" stroke="{TABLE_EDGE}" stroke-width="10"/>')
        y0 = 470 + (i % 2) * 20
        s.append(f'<path d="M{x+5},{y0} Q{x+90},{y0-90} {x+190},{y0-20} T{x+375},{y0-50} L{x+375},{y0+119} L{x+5},{y0+119}Z" fill="{FUSUMA_PAT}" opacity="0.55"/>')
        s.append(f'<circle cx="{x+(340 if i%2==0 else 40)}" cy="380" r="13" fill="none" stroke="{TABLE_EDGE}" stroke-width="5"/>')
    # 柱時計
    s.append(f'<g filter="url(#hard)"><rect x="1790" y="150" width="90" height="190" rx="8" fill="{TABLE}" {ol()}/>'
             f'<circle cx="1835" cy="205" r="34" fill="{KINARI}" {ol()}/>'
             f'<line x1="1835" y1="205" x2="1835" y2="182" stroke="{SUMI}" stroke-width="4"/><line x1="1835" y1="205" x2="1852" y2="212" stroke="{SUMI}" stroke-width="4"/></g>')
    if banner:
        s.append(f'<g filter="url(#hard)"><rect x="560" y="150" width="800" height="90" fill="{KINARI}" {ol()}/></g>')
        for i in range(20):
            s.append(f'<rect x="{560+i*40}" y="128" width="20" height="22" fill="{SHU}"/>')
        s.append(text(960, 210, "第三十八回　町内年忘れ　顔ババ抜き大会", 36, SUMI, family=MINCHO, weight=800))
    for y in (700, 900):
        s.append(f'<rect y="{y}" width="1920" height="10" fill="{TATAMI_EDGE}"/>')
    s.append(f'<rect x="950" y="594" width="10" height="486" fill="{TATAMI_EDGE}" opacity="0.6"/>')
    # 業務用テレビカメラ
    s.append(f'<g filter="url(#hard)"><line x1="120" y1="560" x2="62" y2="770" stroke="{SUMI}" stroke-width="9"/>'
             f'<line x1="120" y1="560" x2="178" y2="770" stroke="{SUMI}" stroke-width="9"/>'
             f'<rect x="50" y="462" width="170" height="104" rx="10" fill="#3A3A3E" {ol()}/><rect x="220" y="488" width="44" height="54" fill="#2A2A2E" {ol()}/>'
             f'<circle cx="74" cy="484" r="9" fill="{SHU}"/>' + text(140, 530, "KTV", 26, KINARI, family=HEAVY, weight=400) + "</g>")
    if kotatsu:
        s.append(kotatsu_front())
    return "".join(s)


def kotatsu_front():
    s = [f'<path d="M520,740 L1540,740 L1700,1080 L360,1080Z" fill="url(#koshi)" {ol()}/>',
         f'<rect x="545" y="642" width="970" height="136" rx="10" fill="{TABLE_EDGE}" {ol()}/>',
         f'<rect x="560" y="628" width="940" height="128" rx="10" fill="{TABLE}" {ol()}/>',
         f'<path d="M600,646 H1460" stroke="#FFFFFF" stroke-width="6" opacity="0.12"/>',
         f'<g filter="url(#hard)"><path d="M612,602 L618,650 Q640,662 662,650 L668,602Z" fill="#6E7F6A" {ol()}/><ellipse cx="640" cy="602" rx="28" ry="7" fill="#4E5E4A" {ol()}/></g>',
         f'<g filter="url(#hard)"><ellipse cx="1420" cy="662" rx="74" ry="24" fill="#8A6A44" {ol()}/>']
    for (x, y) in ((1395, 642), (1442, 640), (1418, 619)):
        s.append(f'<circle cx="{x}" cy="{y}" r="24" fill="{MIKAN}" {ol()}/><path d="M{x-6},{y-22} q6,-6 12,0" fill="{HETA}" {ol()}/>')
    s.append("</g>")
    return "".join(s)


def lighting(kind="spot"):
    return (f'<rect width="1920" height="1080" fill="url(#{kind})"/>'
            f'<rect width="1920" height="1080" fill="url(#halftone)" opacity="0.05"/>')


# ---------------------------------------------------------------- カード（SPEC 7-6）
def card(cx, cy, kind, w=170, h=240, rot=0, lifted=False):
    s = [f'<g transform="rotate({rot} {cx} {cy})" filter="url(#hard)">']
    x, y = cx - w / 2, cy - h / 2
    if lifted:
        s.append(f'<rect x="{x-14}" y="{y-14}" width="{w+28}" height="{h+28}" rx="14" fill="none" stroke="{KARASHI}" stroke-width="8"/>')
    if kind == "back":
        s.append(f'<rect x="{x}" y="{y}" width="{w}" height="{h}" rx="10" fill="url(#asanoha)" {ol()}/>')
        s.append(f'<rect x="{x+9}" y="{y+9}" width="{w-18}" height="{h-18}" rx="6" fill="none" stroke="{KIN}" stroke-width="2.5"/>')
        s.append(f'<rect x="{cx-w*0.2}" y="{cy-w*0.2}" width="{w*0.4}" height="{w*0.4}" fill="{SHU}" {ol()}/>')
        s.append(text(cx, cy + w * 0.11, "顔", w * 0.3, KINARI, family=MINCHO, weight=800))
    else:
        s.append(f'<rect x="{x}" y="{y}" width="{w}" height="{h}" rx="10" fill="{PAPER}" {ol()}/>')
        s.append(f'<rect x="{x+9}" y="{y+9}" width="{w-18}" height="{h-18}" rx="6" fill="none" stroke="{KIN}" stroke-width="2"/>')
        if kind == "heart7":
            s.append(text(x + 26, y + 48, "7", 36, SHU, family=MINCHO, weight=800) + text(x + 26, y + 76, "♥", 24, SHU))
            s.append(f'<g transform="rotate(180 {x+w-26} {y+h-40})">' + text(x + w - 26, y + h - 26, "7", 36, SHU, family=MINCHO, weight=800) + "</g>")
            r = w * 0.2
            s.append(f'<path d="M{cx},{cy+r*1.2} C{cx-r*2},{cy} {cx-r*1.2},{cy-r*1.4} {cx},{cy-r*0.5} C{cx+r*1.2},{cy-r*1.4} {cx+r*2},{cy} {cx},{cy+r*1.2}Z" fill="{SHU}" {ol()}/>')
        else:  # JOKER＝ババ札（おかめ面のおばけ）
            s.append(text(cx, y + 42, "JOKER", 24, SUMI, family=HEAVY, weight=400))
            gx, gy, r = cx, cy + 10, w * 0.3
            s.append(f'<path d="M{gx-r},{gy+r*1.05} L{gx-r},{gy} A{r} {r*1.05} 0 0 1 {gx+r},{gy} L{gx+r},{gy+r*1.05} l{-r/2},{-r/3} l{-r/2},{r/3} l{-r/2},{-r/3}Z" fill="#F6EFE2" {ol()}/>')
            for sd in (-1, 1):
                s.append(f'<path d="M{gx+sd*r*0.6},{gy-r*0.15} q{-sd*r*0.15},{-r*0.14} {-sd*r*0.32},0" fill="none" stroke="{SUMI}" stroke-width="3" stroke-linecap="round"/>')
                s.append(f'<circle cx="{gx+sd*r*0.55}" cy="{gy+r*0.2}" r="{r*0.15}" fill="{SHU}" opacity="0.55"/>')
                s.append(f'<ellipse cx="{gx+sd*r*0.25}" cy="{gy-r*0.62}" rx="{r*0.1}" ry="{r*0.06}" fill="{SUMI}"/>')
            s.append(f'<path d="M{gx-r*0.22},{gy+r*0.38} Q{gx},{gy+r*0.62} {gx+r*0.22},{gy+r*0.38}" fill="#B02A2A" {ol(2.5)}/>')
            s.append(text(cx, y + h - 18, "ババ", 22, SHU, family=MINCHO, weight=800))
    s.append("</g>")
    return "".join(s)


# ---------------------------------------------------------------- UI 部品（SPEC 7-7）
def telop(cx, cy, label, s, color):
    """左に漢字1字の札（明朝）、右に墨の帯の見出し（極太ゴシック、芥子色）。"""
    w, h = 900, 104
    x0 = cx - w / 2
    k = math.tan(math.radians(8)) * h / 2
    return "".join([
        '<g filter="url(#hard)">',
        f'<polygon points="{x0+120+k},{cy-h/2} {x0+w+k},{cy-h/2} {x0+w-k},{cy+h/2} {x0+120-k},{cy+h/2}" fill="{SUMI}" {ol()}/>',
        f'<rect x="{x0}" y="{cy-h/2-14}" width="130" height="{h+28}" fill="{color}" {ol()}/></g>',
        text(x0 + 65, cy + 30, label, 86, KINARI, family=MINCHO, weight=800),
        text(x0 + 120 + (w - 120) / 2, cy + 22, s, 58, KARASHI, family=HEAVY, weight=400)])


def button(cx, cy, s, w=340, h=92, hover=False, locked=False):
    fill = "#8E877A" if locked else (KARASHI if hover else KINARI)
    x, y = cx - w / 2, cy - h / 2
    out = f'<g filter="url(#hard)"><rect x="{x}" y="{y}" width="{w}" height="{h}" rx="6" fill="{fill}" {ol(4)}/></g>'
    label = ("🔒 " if locked else "") + s
    return out + text(cx, cy + 14, label, 38, "#3A362F" if locked else SUMI, weight=900)


def bubble(x0, y0, x1, y1, lines, tail_to=None, size=40):
    out = ['<g filter="url(#hard)">']
    bx = x0 + 40
    if tail_to:
        tx, ty = tail_to
        out.append(f'<polygon points="{bx},{y1-4} {bx+60},{y1-4} {tx},{ty}" fill="{KINARI}" {ol()}/>')
    out.append(f'<rect x="{x0}" y="{y0}" width="{x1-x0}" height="{y1-y0}" rx="14" fill="{KINARI}" {ol()}/>')
    if tail_to:
        out.append(f'<polygon points="{bx+3},{y1-6} {bx+57},{y1-6} {bx+30},{y1+6}" fill="{KINARI}"/>')
    out.append("</g>")
    ty0 = y0 + (y1 - y0) / 2 - (len(lines) - 1) * size * 0.65 + size * 0.35
    for i, line in enumerate(lines):
        out.append(text((x0 + x1) / 2, ty0 + i * size * 1.3, line, size, weight=900))
    return "".join(out)


def ktv_logo(x=40, y=30):
    return (f'<g filter="url(#hard)"><rect x="{x}" y="{y}" width="250" height="74" fill="{SUMI}" {ol()}/>'
            f'<rect x="{x}" y="{y}" width="74" height="74" fill="{SHU}" {ol()}/></g>'
            + text(x + 37, y + 52, "生", 46, KINARI, family=MINCHO, weight=800)
            + text(x + 160, y + 50, "こたつTV", 32, KINARI, family=HEAVY, weight=400))


def wipe(st):
    s = [f'<g filter="url(#hard)"><rect x="30" y="470" width="570" height="580" fill="{SUMI}" {ol()}/></g>',
         f'<rect x="42" y="482" width="546" height="556" fill="{WIPE_BG}"/>',
         f'<rect x="42" y="482" width="546" height="556" fill="url(#halftone)" opacity="0.08"/>',
         '<clipPath id="wipeclip"><rect x="42" y="482" width="546" height="556"/></clipPath>',
         '<g clip-path="url(#wipeclip)">' + face(315, 760, 205, "kaoru", st, body=True) + "</g>",
         f'<g filter="url(#hard)"><rect x="30" y="436" width="462" height="56" fill="{SHU}" {ol()}/></g>',
         text(261, 474, "あなたの顔（相手に見えています）", 26, KINARI, weight=900),
         f'<rect x="508" y="448" width="82" height="32" fill="{SUMI}"/>' + text(549, 472, "WIPE", 20, KARASHI, family=HEAVY, weight=400)]
    nv = st.get("nervous", 0.6)
    s.append(f'<rect x="60" y="1004" width="510" height="26" fill="{SUMI}" {ol()}/>')
    s.append(f'<rect x="100" y="1008" width="{466*nv-36}" height="18" fill="{SHU}"/>')
    s.append(text(80, 1027, "♥", 24, SHU))
    return "".join(s)


def svg(body):
    return (f'<svg xmlns="http://www.w3.org/2000/svg" width="1920" height="1080" viewBox="0 0 1920 1080">'
            f'{defs()}{body}</svg>')


def arm(x0, y0, x1, y1, skin, sleeve):
    def seg(ax, ay, bx_, by_, col, wdt):
        return (f'<line x1="{ax}" y1="{ay}" x2="{bx_}" y2="{by_}" stroke="{SUMI}" stroke-width="{wdt+OUTLINE*2}" stroke-linecap="round"/>'
                f'<line x1="{ax}" y1="{ay}" x2="{bx_}" y2="{by_}" stroke="{col}" stroke-width="{wdt}" stroke-linecap="round"/>')
    mx, my = x0 + (x1 - x0) * 0.55, y0 + (y1 - y0) * 0.55
    return ('<g filter="url(#hard)">' + seg(x0, y0, x1, y1 - 30, sleeve, 64) + seg(mx, my, x1, y1 - 26, skin, 48)
            + seg(x1, y1 - 30, x1, y1, skin, 22) + "</g>")


def hint(s="マウス：目線　ホイール：口　右ドラッグ：眉　スペース：深呼吸"):
    return (f'<rect x="1060" y="1028" width="860" height="52" fill="{SUMI}" opacity="0.8"/>'
            + text(1890, 1063, s, 25, KINARI, anchor="end", weight=700))


def nameplate(x, y, s, laugh=None):
    out = [f'<g filter="url(#hard)"><rect x="{x}" y="{y}" width="380" height="62" fill="{SUMI}" {ol()}/>'
           f'<rect x="{x}" y="{y}" width="14" height="62" fill="{KARASHI}"/></g>',
           text(x + 197, y + 44, s, 36, KINARI, weight=900)]
    if laugh is not None:
        out.append(f'<rect x="{x}" y="{y+74}" width="300" height="20" fill="{SUMI}" {ol()}/>')
        out.append(f'<rect x="{x+3}" y="{y+77}" width="{294*laugh}" height="14" fill="{KARASHI}"/>')
        out.append(text(x + 310, y + 92, "笑い", 22, KINARI, anchor="start", weight=900, stroke=SUMI, sw=4))
    return "".join(out)


def score(s):
    return (f'<rect x="1440" y="22" width="450" height="52" fill="{SUMI}" opacity="0.85"/>'
            + text(1870, 58, s, 28, KINARI, anchor="end", weight=900))


# ---------------------------------------------------------------- 画面
def screen_title():
    b = [background(kotatsu=True, banner=False), lighting("spotTitle"), ktv_logo()]
    b.append(text(520, 330, "カオで", 150, KINARI, family=HEAVY, weight=400, stroke=SUMI, sw=16))
    b.append(text(1180, 350, "ババ抜き", 200, SHU, family=MINCHO, weight=800, stroke=SUMI, sw=16))
    b.append(f'<g filter="url(#hard)" transform="rotate(6 1690 330)"><rect x="1635" y="275" width="110" height="110" fill="{SHU}" {ol()}/></g>')
    b.append(f'<g transform="rotate(6 1690 330)">' + text(1690, 362, "顔", 84, KINARI, family=MINCHO, weight=800) + "</g>")
    b.append(text(960, 455, "その顔、読まれてますよ。", 50, KINARI, family=MINCHO, weight=800, stroke=SUMI, sw=8))
    b.append(face(960, 685, 140, "kaoru", dict(gx=0.7, gy=0.1, mouth=0.6, brow=-0.3, sweat=0.2), body=True))
    labels = [("大会に出る", False, True), ("フリー対戦", False, False), ("本日の相手", True, False), ("設定", False, False)]
    for i, (s, locked, hov) in enumerate(labels):
        b.append(button(960 + (i - 1.5) * 370, 925, s, hover=hov, locked=locked))
    b.append(hint("マウス：目線　ホイール：口　右ドラッグ：眉"))
    return svg("".join(b))


def screen_story():
    b = [background(kotatsu=False), lighting("spot")]
    b.append(f'<g filter="url(#dim)">{face(480, 520, 190, "kaoru", dict(gx=0.6, mouth=-0.3, brow=0.5, sweat=0.3), body=True)}</g>')
    b.append(face(1440, 520, 190, "takumi", dict(gx=-0.7, mouth=0.35, brow=-0.6), body=True))
    b.append(f'<g filter="url(#hard)"><rect x="110" y="790" width="1700" height="240" fill="{KINARI}" {ol(5)}/></g>')
    b.append(f'<rect x="112" y="792" width="18" height="236" fill="{SHU}"/>')
    b.append(f'<g filter="url(#hard)"><rect x="150" y="742" width="290" height="66" fill="{SUMI}" {ol()}/></g>')
    b.append(text(295, 788, "タクミ", 38, KINARI, weight=900))
    b.append(text(180, 892, "お前の目は、いつもジョーカーを見てる。", 50, anchor="start", weight=900))
    b.append(text(180, 966, "十年分の観察結果だ。", 50, anchor="start", weight=900))
    b.append(f'<polygon points="1735,990 1765,990 1750,1010" fill="{SUMI}"/>')
    b.append(ktv_logo())
    return svg("".join(b))


def screen_defense():
    b = [background(kotatsu=False, banner=False)]
    b.append(face(1180, 375, 140, "takumi", dict(gx=-0.8, gy=-0.7, brow=-0.5, mouth=0.1), body=True))
    b.append(kotatsu_front())
    b.append(card(840, 905, "joker", rot=-6))
    b.append(card(1080, 905, "heart7", rot=6))
    b.append(arm(1090, 540, 852, 765, CHARS["takumi"]["skin"], CHARS["takumi"]["cloth"]))
    b.append(lighting("spot"))
    b.append(wipe(dict(gx=0.9, gy=-0.3, mouth=0.75, brow=0.25, sweat=0.7, blush=0.7, nostril=0, nervous=0.66)))
    b.append(telop(960, 92, "守", "ジョーカーを引かせろ", SHU))
    b.append(bubble(1410, 150, 1890, 320, ["…今、目が動いたな？"], tail_to=(1330, 365)))
    b.append(nameplate(1400, 560, "タクミ", laugh=0.35))
    b.append(score("第2試合　引かせた 1／引いた 0"))
    b.append(ktv_logo())
    b.append(hint())
    return svg("".join(b))


def screen_attack():
    b = [background(kotatsu=False, banner=False)]
    b.append(face(1180, 360, 140, "tome", dict(gx=-0.3, gy=-0.5, mouth=0.25), body=True))
    b.append(kotatsu_front())
    b.append(card(1060, 572, "back", 150, 212, lifted=True))
    b.append(card(1300, 600, "back", 150, 212))
    b.append(card(960, 905, "heart7", rot=0))
    b.append(f'<g filter="url(#hard)" transform="translate(1075 640)"><ellipse cx="0" cy="40" rx="34" ry="40" fill="{CHARS["kaoru"]["skin"]}" {ol()}/>'
             f'<rect x="-10" y="-12" width="20" height="52" rx="10" fill="{CHARS["kaoru"]["skin"]}" {ol()}/></g>')
    b.append(lighting("spot"))
    b.append(text(1310, 445, "カチッ", 46, KINARI, family=HEAVY, weight=400, stroke=SUMI, sw=9, extra='transform="rotate(-8 1310 445)"'))
    b.append(wipe(dict(gx=0.8, gy=0.3, mouth=-0.1, brow=0.6, nervous=0.2)))
    b.append(telop(960, 92, "攻", "安全なカードを引け", AI))
    b.append(bubble(1410, 150, 1890, 320, ["ゆっくりお選び。"], tail_to=(1330, 350)))
    b.append(nameplate(1400, 560, "トメばあちゃん"))
    b.append(score("第3試合　引かせた 2／引いた 1"))
    b.append(ktv_logo())
    b.append(hint("クリック：カードを引く"))
    return svg("".join(b))


def screen_result():
    b = [background(kotatsu=True, banner=False), lighting("spotTitle"), f'<rect width="1920" height="1080" fill="{SUMI}" opacity="0.35"/>']
    b.append(f'<g filter="url(#hard)"><rect x="240" y="80" width="1440" height="820" fill="{PAPER}" {ol(6)}/></g>')
    b.append(f'<rect x="243" y="83" width="1434" height="16" fill="{SHU}"/>')
    b.append(f'<g filter="url(#hard)" transform="rotate(-8 390 225)"><rect x="300" y="135" width="180" height="180" fill="{SHU}" {ol()}/></g>')
    b.append(f'<g transform="rotate(-8 390 225)">' + text(390, 275, "勝", 140, KINARI, family=MINCHO, weight=800) + "</g>")
    b.append(text(540, 190, "対　トメばあちゃん（大会十二連覇）", 40, SUMI, anchor="start", family=MINCHO, weight=800))
    b.append(f'<g filter="url(#hard)"><rect x="530" y="216" width="800" height="90" fill="{SUMI}" {ol()}/></g>')
    b.append(text(930, 278, "称号『何度もだました顔』", 52, KARASHI, family=HEAVY, weight=400))
    b.append(face(1530, 225, 90, "tome", dict(gx=0.2, gy=0.3, mouth=-0.7, brow=0.9, sweat=0.5), body=False))
    b.append(text(1530, 370, "参ったねぇ", 30, SUMI, family=MINCHO, weight=800))
    states = [dict(gx=0.9, mouth=0.8, brow=0.5, sweat=0.2), dict(gx=-0.9, mouth=-0.5, brow=-0.8, sweat=0.8, blush=0.7, nostril=1),
              dict(gx=0, gy=0.9, mouth=-1, brow=1, sweat=0.7, blush=0.4), dict(gx=0.2, mouth=0.1, brow=-0.2, nostril=1)]
    caps = ["一回目　JOKER", "二回目　JOKER", "三回目　JOKER", "四回目　♥7"]
    b.append(text(330, 385, "証拠写真", 30, SHU, anchor="start", family=MINCHO, weight=800))
    for i, (st, cap) in enumerate(zip(states, caps)):
        x = 330 + i * 250
        cid = uid("ph")
        b.append(f'<g transform="rotate({(-3, 2, -2, 3)[i]} {x+110} 520)" filter="url(#hard)"><rect x="{x}" y="400" width="220" height="250" fill="#FFFFFF" {ol()}/>'
                 f'<clipPath id="{cid}"><rect x="{x+12}" y="412" width="196" height="184"/></clipPath>'
                 f'<rect x="{x+12}" y="412" width="196" height="184" fill="{WIPE_BG}"/><g clip-path="url(#{cid})">{face(x+110, 505, 64, "kaoru", st, body=True)}</g>'
                 + text(x + 110, 632, cap, 24, weight=900)
                 + f'<rect x="{x+80}" y="388" width="60" height="22" fill="{KARASHI}" opacity="0.85"/></g>')
    b.append(f'<g filter="url(#hard)"><rect x="330" y="680" width="1260" height="190" fill="#FFFDF2" {ol()}/></g>')
    for i in range(3):
        b.append(f'<line x1="350" y1="{750+i*40}" x2="1570" y2="{750+i*40}" stroke="#B9C6CF" stroke-width="2"/>')
    b.append(text(355, 724, "トメばあちゃんの手帳", 32, SHU, anchor="start", family=MINCHO, weight=800))
    memo = ["一回目：右で汗 → 左を引いた（外れ）", "二回目：左で鼻がふくらんだ → 右を引いた（外れ）", "三回目：勘 → 右を引いた（外れ）"]
    for i, m in enumerate(memo):
        b.append(text(370, 780 + i * 40, m, 28, SUMI, anchor="start", weight=900))
    for i, (s, hov) in enumerate([("次へ", True), ("もう一度", False), ("画像を保存", False), ("Xに投稿", False)]):
        b.append(button(960 + (i - 1.5) * 370, 985, s, hover=hov))
    return svg("".join(b))


if __name__ == "__main__":
    screens = {"01_title": screen_title, "02_story": screen_story, "03_defense": screen_defense,
               "04_attack": screen_attack, "05_result": screen_result}
    for name, fn in screens.items():
        with open(os.path.join(OUT, name + ".svg"), "w", encoding="utf-8") as fp:
            fp.write(fn())
        print("wrote", name)

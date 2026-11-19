#!/usr/bin/env python3
"""カオでババぬき 画面モック生成スクリプト。

SPEC.md の 6章（レイアウト）と 7章（アート）の数値をそのまま使って SVG を書き出す。
使い方:  python3 Docs/mockups/make_mockups.py
出力:    Docs/mockups/0X_*.svg
"""
import math
import os

OUT = os.path.dirname(os.path.abspath(__file__))

# ---- パレット（SPEC 7-2） ----
SHU, AI, CREAM, YAMABUKI, MINT, KOGE = "#E8644A", "#2F4A7A", "#FFF4DC", "#FFD447", "#7FD1B9", "#3B2A20"
TATAMI, TATAMI_EDGE, WALL, FUSUMA, FUSUMA_PAT = "#E9D9A6", "#6E8B5A", "#F6EBD2", "#FFF7E6", "#F2B8A0"
TABLE, TABLE_EDGE, MIKAN, HETA = "#B07A4A", "#8A5A33", "#FF9A1F", "#5E9B3E"
SWEAT, BLUSH = "#8FD3FF", "#FF7A8A"
FONT = "'M PLUS Rounded 1c','Hiragino Maru Gothic ProN','Hiragino Sans',sans-serif"

# ---- キャラ（SPEC 7-4） ----
CHARS = {
    "kaoru": dict(skin="#FFD9B8", hair="#3B2A20", cloth="#FF9A1F"),
    "haru": dict(skin="#FFE1C7", hair="#6B4A2E", cloth="#9FD8F0"),
    "takumi": dict(skin="#F7CBA4", hair="#2B2B3A", cloth="#FFFFFF"),
    "tome": dict(skin="#F4D2B5", hair="#E6E6E6", cloth="#FFFFFF"),
    "misaki": dict(skin="#FFDCC2", hair="#4A2E2E", cloth="#2F3F66"),
    "gen": dict(skin="#E9B98F", hair="#5A4636", cloth="#C9A46A"),
}


def darker(hex_color, f=0.9):
    h = hex_color.lstrip("#")
    r, g, b = (int(h[i:i + 2], 16) for i in (0, 2, 4))
    return "#%02X%02X%02X" % (int(r * f), int(g * f), int(b * f))


def defs():
    return f"""<defs>
<filter id="sticker" x="-25%" y="-25%" width="150%" height="150%">
 <feMorphology in="SourceAlpha" operator="dilate" radius="8" result="d"/>
 <feOffset in="d" dy="6" result="so"/>
 <feFlood flood-color="{KOGE}" flood-opacity="0.18"/><feComposite in2="so" operator="in" result="shadow"/>
 <feFlood flood-color="#FFFFFF"/><feComposite in2="d" operator="in" result="outline"/>
 <feMerge><feMergeNode in="shadow"/><feMergeNode in="outline"/><feMergeNode in="SourceGraphic"/></feMerge>
</filter>
<filter id="sticker_s" x="-25%" y="-25%" width="150%" height="150%">
 <feMorphology in="SourceAlpha" operator="dilate" radius="5" result="d"/>
 <feOffset in="d" dy="4" result="so"/>
 <feFlood flood-color="{KOGE}" flood-opacity="0.18"/><feComposite in2="so" operator="in" result="shadow"/>
 <feFlood flood-color="#FFFFFF"/><feComposite in2="d" operator="in" result="outline"/>
 <feMerge><feMergeNode in="shadow"/><feMergeNode in="outline"/><feMergeNode in="SourceGraphic"/></feMerge>
</filter>
<filter id="dim"><feColorMatrix type="matrix" values="0.8 0 0 0 0 0 0.8 0 0 0 0 0 0.8 0 0 0 0 0 1 0"/></filter>
<pattern id="seigaiha" width="60" height="30" patternUnits="userSpaceOnUse">
 <rect width="60" height="30" fill="{AI}"/>
 <circle cx="30" cy="30" r="26" fill="none" stroke="{CREAM}" stroke-width="3" opacity="0.55"/>
 <circle cx="30" cy="30" r="16" fill="none" stroke="{CREAM}" stroke-width="3" opacity="0.55"/>
 <circle cx="0" cy="15" r="26" fill="none" stroke="{CREAM}" stroke-width="3" opacity="0.35"/>
 <circle cx="60" cy="15" r="26" fill="none" stroke="{CREAM}" stroke-width="3" opacity="0.35"/>
</pattern>
<pattern id="futon" width="120" height="120" patternUnits="userSpaceOnUse">
 <rect width="120" height="120" fill="{SHU}"/><circle cx="30" cy="30" r="24" fill="#FFFFFF" opacity="0.9"/>
 <circle cx="90" cy="90" r="24" fill="#FFFFFF" opacity="0.9"/>
</pattern>
<pattern id="cork" width="40" height="40" patternUnits="userSpaceOnUse">
 <rect width="40" height="40" fill="#C99A6B"/><circle cx="8" cy="10" r="2" fill="#B8865A"/><circle cx="28" cy="30" r="2.5" fill="#B8865A"/>
</pattern>
</defs>"""


def text(x, y, s, size=44, fill=KOGE, anchor="middle", weight=800, stroke=None, sw=0, extra=""):
    st = f' stroke="{stroke}" stroke-width="{sw}" paint-order="stroke" stroke-linejoin="round"' if stroke else ""
    return (f'<text x="{x}" y="{y}" font-family="{FONT}" font-size="{size}" font-weight="{weight}" '
            f'fill="{fill}" text-anchor="{anchor}"{st} {extra}>{s}</text>')


# ---------------------------------------------------------------- 顔（SPEC 7-3）
def face(cx, cy, R, who, st=None, body=True, mirror=False):
    """頭の半径 R の顔を (cx, cy) に描く。st は表情の状態。"""
    base = dict(gx=0, gy=0, brow=0, mouth=0, open=0, sweat=0, blush=0, nostril=0, laugh_eyes=False)
    base.update(st or {})
    st = base
    c = CHARS["kaoru" if who == "mirror" else who]
    skin, hair = c["skin"], c["hair"]
    part = KOGE
    if mirror:
        skin, hair, part = "#CFE3FF", "#9FB6DA", "#6F86B0"

    def P(x, y):  # 正規化座標 → px（+y が上）
        return cx + x * R, cy - y * R

    g = []
    # 体（肩）
    if body:
        bx, by = P(0, -1.55)
        cloth = "#CFE3FF" if mirror else c["cloth"]
        g.append(f'<g filter="url(#sticker)"><ellipse cx="{bx}" cy="{by}" rx="{R*1.45}" ry="{R*0.85}" fill="{cloth}"/>')
        if who == "takumi" and not mirror:
            cid = f"bodyclip{int(cx)}{int(cy)}"
            g.append(f'<clipPath id="{cid}"><ellipse cx="{bx}" cy="{by}" rx="{R*1.45}" ry="{R*0.85}"/></clipPath><g clip-path="url(#{cid})">')
            for i in range(4):
                yy = by - R * 0.55 + i * R * 0.28
                g.append(f'<rect x="{bx-R*1.5}" y="{yy}" width="{R*3.0}" height="{R*0.12}" fill="{AI}" opacity="0.9"/>')
            g.append("</g>")
        if who == "tome" and not mirror:
            g.append(f'<path d="M{bx-R*0.5},{by-R*0.8} L{bx},{by-R*0.2} L{bx+R*0.5},{by-R*0.8}" fill="none" stroke="#9E3B4A" stroke-width="{R*0.14}"/>')
        if who == "kaoru" and not mirror:
            g.append(f'<line x1="{bx-R*0.25}" y1="{by-R*0.75}" x2="{bx-R*0.3}" y2="{by-R*0.3}" stroke="#FFFFFF" stroke-width="{R*0.06}" stroke-linecap="round"/>')
            g.append(f'<line x1="{bx+R*0.25}" y1="{by-R*0.75}" x2="{bx+R*0.3}" y2="{by-R*0.3}" stroke="#FFFFFF" stroke-width="{R*0.06}" stroke-linecap="round"/>')
        if who == "misaki" and not mirror:
            g.append(f'<path d="M{bx-R*0.2},{by-R*0.7} l{R*0.2},{R*0.15} l{R*0.2},{-R*0.15} l0,{R*0.25} l{-R*0.2},{-R*0.12} l{-R*0.2},{R*0.12}z" fill="{SHU}"/>')
        g.append("</g>")

    head = []
    # 後ろ髪・耳
    if who == "haru":
        x, y = P(0, 0.12)
        head.append(f'<circle cx="{x}" cy="{y}" r="{R*1.08}" fill="{hair}"/>')
    if who == "tome":
        x, y = P(0, 1.05)
        head.append(f'<circle cx="{x}" cy="{y}" r="{R*0.38}" fill="{hair}"/>')
    if who == "misaki":
        for side in (-1, 1):
            for i in range(5):
                x, y = P(side * 0.95, -0.15 - i * 0.24)
                head.append(f'<circle cx="{x}" cy="{y}" r="{R*0.16}" fill="{hair}"/>')
    for side in (-1, 1):
        x, y = P(side * 0.98, 0)
        head.append(f'<circle cx="{x}" cy="{y}" r="{R*0.18}" fill="{skin}"/>')
    head.append(f'<circle cx="{cx}" cy="{cy}" r="{R}" fill="{skin}"/>')
    # 前髪・帽子
    if who in ("kaoru", "mirror"):
        for xi in (-0.7, -0.35, 0, 0.35, 0.7):
            x0, y0 = P(xi - 0.25, 0.78)
            x1, y1 = P(xi + 0.25, 0.78)
            xt, yt = P(xi * 1.1, 1.25)
            head.append(f'<path d="M{x0},{y0} L{xt},{yt} L{x1},{y1}z" fill="{hair}"/>')
        for xi in (-0.45, 0, 0.45):
            x, y = P(xi, 0.8)
            head.append(f'<circle cx="{x}" cy="{y}" r="{R*0.32}" fill="{hair}"/>')
    if who == "haru":
        x0, y0 = P(-0.95, 0.62)
        head.append(f'<path d="M{x0},{y0} A{R} {R} 0 0 1 {cx+R*0.95},{y0} Z" fill="{hair}"/>')
        x, y = P(0, 0.98)
        head.append(f'<ellipse cx="{x}" cy="{y+R*0.05}" rx="{R*0.95}" ry="{R*0.14}" fill="{AI}"/>')
        head.append(f'<path d="M{cx-R*0.7},{y} A{R*0.7} {R*0.55} 0 0 1 {cx+R*0.7},{y} Z" fill="{YAMABUKI}"/>')
    if who == "takumi":
        x0, y0 = P(-0.98, 0.35)
        head.append(f'<path d="M{x0},{y0} A{R} {R} 0 0 1 {cx+R*0.98},{y0} Z" fill="{hair}"/>')
        x, y = P(0, 0.78)
        head.append(f'<path d="M{cx-R*0.85},{y} A{R*0.85} {R*0.55} 0 0 1 {cx+R*0.85},{y} Z" fill="{AI}"/>')
        head.append(f'<ellipse cx="{cx+R*0.95}" cy="{y-R*0.02}" rx="{R*0.35}" ry="{R*0.1}" fill="{AI}"/>')
    if who == "tome":
        x0, y0 = P(-0.9, 0.5)
        head.append(f'<path d="M{x0},{y0} A{R} {R} 0 0 1 {cx+R*0.9},{y0} Q{cx},{cy-R*0.62} {x0},{y0}Z" fill="{hair}"/>')
    if who == "misaki":
        x0, y0 = P(-0.98, 0.3)
        head.append(f'<path d="M{x0},{y0} A{R} {R} 0 0 1 {cx+R*0.98},{y0} Q{cx+R*0.3},{cy-R*0.5} {cx},{cy-R*0.55} Q{cx-R*0.3},{cy-R*0.5} {x0},{y0}Z" fill="{hair}"/>')
    if who == "gen":
        x, y = P(0, 0.62)
        head.append(f'<path d="M{cx-R*0.95},{y} A{R*0.95} {R*0.75} 0 0 1 {cx+R*0.95},{y} Z" fill="#8A6A4A"/>')
        for i in range(-3, 4):
            head.append(f'<line x1="{cx+i*R*0.25}" y1="{y}" x2="{cx+i*R*0.2}" y2="{y-R*0.65}" stroke="#6E523A" stroke-width="{R*0.05}"/>')
        head.append(f'<ellipse cx="{cx}" cy="{y}" rx="{R*1.05}" ry="{R*0.1}" fill="#6E523A"/>')
    g.append(f'<g filter="url(#sticker)">' + "".join(head) + "</g>")

    # 顔パーツ
    f = []
    for side in (-1, 1):  # 赤面
        x, y = P(side * 0.6, -0.22)
        op = st["blush"] * 0.8 + (0.5 if who == "haru" else 0)
        if op > 0.01:
            f.append(f'<ellipse cx="{x}" cy="{y}" rx="{R*0.175}" ry="{R*0.1}" fill="{BLUSH}" opacity="{min(op,0.8):.2f}"/>')
    for side in (-1, 1):  # 目
        ex, ey = P(side * 0.38, 0.12)
        if st["laugh_eyes"]:
            d = R * 0.12
            f.append(f'<path d="M{ex-d},{ey-d} L{ex+d*0.6*side*-1+ (d*0.6 if side<0 else -d*0.6)},{ey} L{ex-d},{ey+d}" fill="none" stroke="{part}" stroke-width="{R*0.07}" stroke-linecap="round" stroke-linejoin="round" transform="{"" if side<0 else f"rotate(180 {ex} {ey})"}"/>')
            continue
        eh = 0.6 if who == "tome" else 1.0
        f.append(f'<ellipse cx="{ex}" cy="{ey}" rx="{R*0.25}" ry="{R*0.28*eh}" fill="#FFFFFF"/>')
        px, py = ex + st["gx"] * 0.13 * R, ey - st["gy"] * 0.15 * R
        f.append(f'<circle cx="{px}" cy="{py}" r="{R*0.11}" fill="{part}"/>')
        if not mirror:
            f.append(f'<circle cx="{px+R*0.04}" cy="{py-R*0.04}" r="{R*0.035}" fill="#FFFFFF"/>')
        if who == "misaki":
            f.append(f'<ellipse cx="{ex}" cy="{ey}" rx="{R*0.31}" ry="{R*0.33}" fill="none" stroke="{SHU}" stroke-width="{R*0.04}"/>')
    if who == "misaki":
        a, b = P(-0.07, 0.14)
        f.append(f'<line x1="{a}" y1="{b}" x2="{cx+R*0.07}" y2="{b}" stroke="{SHU}" stroke-width="{R*0.04}"/>')
    for side in (-1, 1):  # 眉
        bx, by = P(side * 0.38, 0.52 + st["brow"] * 0.15)
        ang = st["brow"] * 15 * (1 if side < 0 else -1)
        f.append(f'<rect x="{bx-R*0.19}" y="{by-R*0.04}" width="{R*0.38}" height="{R*0.08}" rx="{R*0.04}" fill="{part if mirror else hair if who!="tome" else "#BDBDBD"}" transform="rotate({-ang} {bx} {by})"/>')
    nx, ny = P(0, -0.12)  # 鼻
    f.append(f'<ellipse cx="{nx}" cy="{ny}" rx="{R*0.09}" ry="{R*0.065}" fill="{darker(skin)}"/>')
    for side in (-1, 1):
        x, y = P(side * 0.05, -0.15)
        f.append(f'<circle cx="{x}" cy="{y}" r="{R*(0.02+st["nostril"]*0.025)}" fill="{part}"/>')
    if st["open"] > 0.05:  # 口
        mx, my = P(0, -0.55)
        f.append(f'<ellipse cx="{mx}" cy="{my}" rx="{R*0.2*st["open"]}" ry="{R*0.15*st["open"]}" fill="#8A2E2E"/>')
        f.append(f'<ellipse cx="{mx}" cy="{my+R*0.07*st["open"]}" rx="{R*0.12*st["open"]}" ry="{R*0.06*st["open"]}" fill="#FF8A8A"/>')
    else:
        for i in range(15):
            x = -0.35 + 0.7 * i / 14
            y = -0.48 - st["mouth"] * 0.22 * (1 - (x / 0.35) ** 2)
            px, py = P(x, y)
            f.append(f'<circle cx="{px}" cy="{py}" r="{R*0.035}" fill="{part}"/>')
    if who == "tome":
        for side in (-1, 1):
            x, y = P(side * 0.66, 0.1)
            f.append(f'<line x1="{x}" y1="{y}" x2="{x+side*R*0.12}" y2="{y-R*0.04}" stroke="{darker(skin,0.8)}" stroke-width="{R*0.03}" stroke-linecap="round"/>')
    if who == "gen":
        for i in range(14):
            a = math.pi * (1.1 + 0.8 * i / 13)
            x, y = P(0.45 * math.cos(a), -0.55 + 0.32 * math.sin(a) * -1 - 0.1)
            f.append(f'<circle cx="{x}" cy="{y}" r="{R*0.02}" fill="{hair}" opacity="0.7"/>')
        px0, py0 = P(0.3, -0.55)
        f.append(f'<path d="M{px0},{py0} l{R*0.35},{R*0.1}" stroke="#E8644A" stroke-width="{R*0.06}" stroke-linecap="round"/>')
        f.append(f'<circle cx="{px0+R*0.42}" cy="{py0+R*0.1}" r="{R*0.09}" fill="none" stroke="#E8644A" stroke-width="{R*0.04}"/>')
    # 汗（しきい値 0.15 / 0.45 / 0.75）
    for (sx, sy), th in zip(((0.88, 0.45), (-0.92, 0.30), (0.72, 0.85)), (0.15, 0.45, 0.75)):
        if st["sweat"] > th:
            x, y = P(sx, sy)
            h = R * 0.22
            f.append(f'<path d="M{x},{y-h/2} C{x+h*0.45},{y} {x+h*0.35},{y+h/2} {x},{y+h/2} C{x-h*0.35},{y+h/2} {x-h*0.45},{y} {x},{y-h/2}Z" fill="{SWEAT}" stroke="#FFFFFF" stroke-width="{max(2,R*0.02)}"/>')
            f.append(f'<ellipse cx="{x-h*0.08}" cy="{y+h*0.05}" rx="{h*0.07}" ry="{h*0.12}" fill="#FFFFFF" opacity="0.8"/>')
    g.append("".join(f))
    if mirror:
        g.insert(0, f'<ellipse cx="{cx}" cy="{cy+R*0.3}" rx="{R*1.75}" ry="{R*2.0}" fill="#EAF3FF" stroke="#D9B45A" stroke-width="{R*0.12}"/>')
    return "<g>" + "".join(g) + "</g>"


# ---------------------------------------------------------------- 背景（SPEC 7-5）
def background(kotatsu=True, dim=0.0, banner=True):
    s = [f'<rect width="1920" height="1080" fill="{TATAMI}"/>',
         f'<rect width="1920" height="594" fill="{WALL}"/>',
         f'<rect y="70" width="1920" height="36" fill="{TABLE}"/>']
    for i in range(4):  # ふすま
        x = 180 + i * 400
        s.append(f'<rect x="{x}" y="130" width="380" height="464" fill="{FUSUMA}" stroke="{TABLE}" stroke-width="10"/>')
        for (u, v) in ((0.3, 0.3), (0.7, 0.55), (0.35, 0.8)):
            px, py = x + u * 380, 130 + v * 464
            for k in range(5):
                a = k * 2 * math.pi / 5
                s.append(f'<circle cx="{px+14*math.cos(a)}" cy="{py+14*math.sin(a)}" r="11" fill="{FUSUMA_PAT}" opacity="0.8"/>')
        s.append(f'<circle cx="{x+(340 if i%2==0 else 40)}" cy="380" r="14" fill="none" stroke="{TABLE_EDGE}" stroke-width="5"/>')
    # 横断幕と紅白幕
    if banner:
      s.append(f'<rect x="560" y="150" width="800" height="90" fill="#FFFFFF" stroke="{SHU}" stroke-width="6" rx="8"/>')
      for i in range(20):
        s.append(f'<rect x="{560+i*40}" y="130" width="20" height="22" fill="{SHU}"/>')
      s.append(text(960, 213, "年忘れ 顔ババぬき大会", 52, SHU))
    # 畳の縁
    for y in (700, 900):
        s.append(f'<rect y="{y}" width="1920" height="10" fill="{TATAMI_EDGE}"/>')
    s.append(f'<rect x="950" y="594" width="10" height="486" fill="{TATAMI_EDGE}" opacity="0.6"/>')
    # 三脚カメラ
    s.append(f'<g opacity="0.95"><line x1="120" y1="560" x2="70" y2="760" stroke="#7A7A7A" stroke-width="10"/>'
             f'<line x1="120" y1="560" x2="170" y2="760" stroke="#7A7A7A" stroke-width="10"/>'
             f'<rect x="60" y="470" width="140" height="95" rx="14" fill="#8C8C8C"/><circle cx="200" cy="517" r="30" fill="#5A5A5A"/>'
             f'<circle cx="85" cy="490" r="9" fill="{SHU}"/></g>')
    if kotatsu:
        s.append(kotatsu_front())
    if dim > 0:
        s.append(f'<rect width="1920" height="1080" fill="#000000" opacity="{dim}"/>')
    return "".join(s)


def kotatsu_front():
    s = []
    if True:
        s.append(f'<path d="M520,740 L1540,740 L1700,1080 L360,1080Z" fill="url(#futon)"/>')
        s.append(f'<rect x="545" y="640" width="970" height="138" rx="24" fill="{TABLE_EDGE}"/>')
        s.append(f'<rect x="560" y="628" width="940" height="132" rx="22" fill="{TABLE}"/>')
        s.append(f'<ellipse cx="1030" cy="650" rx="380" ry="10" fill="#FFFFFF" opacity="0.25"/>')
        # みかんかご
        s.append(f'<ellipse cx="1420" cy="660" rx="70" ry="26" fill="#C9A46A"/>')
        for (x, y) in ((1395, 640), (1440, 638), (1418, 618)):
            s.append(f'<circle cx="{x}" cy="{y}" r="24" fill="{MIKAN}"/><ellipse cx="{x}" cy="{y-20}" rx="7" ry="4" fill="{HETA}"/>')
    return "".join(s)


# ---------------------------------------------------------------- カード（SPEC 7-6）
def card(cx, cy, kind, w=170, h=240, rot=0, lifted=False):
    s = [f'<g transform="rotate({rot} {cx} {cy})" filter="url(#sticker_s)">']
    x, y = cx - w / 2, cy - h / 2
    if lifted:
        s.append(f'<rect x="{x-12}" y="{y-12}" width="{w+24}" height="{h+24}" rx="28" fill="{YAMABUKI}" opacity="0.6"/>')
    if kind == "back":
        s.append(f'<rect x="{x}" y="{y}" width="{w}" height="{h}" rx="20" fill="url(#seigaiha)"/>')
        s.append(f'<circle cx="{cx}" cy="{cy}" r="{w*0.24}" fill="{CREAM}"/>')
        s.append(text(cx, cy + w * 0.11, "福", w * 0.28, AI))
    else:
        s.append(f'<rect x="{x}" y="{y}" width="{w}" height="{h}" rx="20" fill="#FFFDF6"/>')
        s.append(f'<rect x="{x+10}" y="{y+10}" width="{w-20}" height="{h-20}" rx="12" fill="none" stroke="{AI}" stroke-width="2"/>')
        if kind == "heart7":
            s.append(text(x + 28, y + 50, "7", 36, SHU) + text(x + 28, y + 80, "♥", 26, SHU))
            s.append(text(x + w - 28, y + h - 30, "7", 36, SHU))
            r = w * 0.2
            s.append(f'<path d="M{cx},{cy+r*1.2} C{cx-r*2},{cy} {cx-r*1.2},{cy-r*1.4} {cx},{cy-r*0.5} C{cx+r*1.2},{cy-r*1.4} {cx+r*2},{cy} {cx},{cy+r*1.2}Z" fill="{SHU}"/>')
            s.append(text(cx, cy + 16, "7", 40, "#FFFFFF"))
        else:  # joker
            s.append(text(cx, y + 48, "JOKER", 28, AI))
            gx, gy, r = cx, cy + 18, w * 0.28
            s.append(f'<path d="M{gx-r},{gy+r} L{gx-r},{gy} A{r} {r} 0 0 1 {gx+r},{gy} L{gx+r},{gy+r} l{-r/2},{-r/3} l{-r/2},{r/3} l{-r/2},{-r/3}Z" fill="#8E6BC9"/>')
            for sd in (-1, 1):
                s.append(f'<circle cx="{gx+sd*r*0.38}" cy="{gy-r*0.1}" r="{r*0.18}" fill="#FFFFFF"/><circle cx="{gx+sd*r*0.38}" cy="{gy-r*0.05}" r="{r*0.08}" fill="{KOGE}"/>')
            s.append(f'<ellipse cx="{gx}" cy="{gy+r*0.38}" rx="{r*0.16}" ry="{r*0.22}" fill="#FF8A8A"/>')
            for (u, v) in ((x + 24, y + h - 26), (x + w - 24, y + h - 26)):
                s.append(f'<circle cx="{u}" cy="{v}" r="10" fill="#8E6BC9"/>')
    s.append("</g>")
    return "".join(s)


# ---------------------------------------------------------------- UI 部品（SPEC 7-7）
def telop(cx, cy, w, h, s, color, size=56):
    k = math.tan(math.radians(8)) * h
    pts = f"{cx-w/2+k},{cy-h/2} {cx+w/2+k},{cy-h/2} {cx+w/2-k},{cy+h/2} {cx-w/2-k},{cy+h/2}"
    return (f'<g filter="url(#sticker)"><polygon points="{pts}" fill="{color}"/></g>'
            + text(cx, cy + size * 0.36, s, size, CREAM, stroke=color, sw=6))


def button(cx, cy, s, w=340, h=96, hover=False, locked=False):
    fill = "#D8D2C4" if locked else (MINT if hover else CREAM)
    edge = "#9A9486" if locked else AI
    x, y = cx - w / 2, cy - h / 2
    out = (f'<rect x="{x}" y="{y+8}" width="{w}" height="{h}" rx="28" fill="{edge}"/>'
           f'<rect x="{x}" y="{y}" width="{w}" height="{h}" rx="28" fill="{fill}" stroke="{edge}" stroke-width="5"/>')
    label = ("🔒 " if locked else "") + s
    return f'<g filter="url(#sticker_s)">{out}</g>' + text(cx, cy + 15, label, 40, "#7A7468" if locked else KOGE)


def bubble(x0, y0, x1, y1, s_lines, tail_to=None, edge=AI, size=40):
    out = [f'<g filter="url(#sticker_s)">']
    if tail_to:
        tx, ty = tail_to
        bx = x0 + 40
        out.append(f'<polygon points="{bx},{y1-4} {bx+70},{y1-4} {tx},{ty}" fill="{CREAM}" stroke="{edge}" stroke-width="4"/>')
    out.append(f'<rect x="{x0}" y="{y0}" width="{x1-x0}" height="{y1-y0}" rx="36" fill="{CREAM}" stroke="{edge}" stroke-width="4"/>')
    if tail_to:
        out.append(f'<polygon points="{bx+3},{y1-6} {bx+67},{y1-6} {bx+40},{y1+8}" fill="{CREAM}"/>')
    out.append("</g>")
    ty0 = y0 + (y1 - y0) / 2 - (len(s_lines) - 1) * size * 0.65 + size * 0.35
    for i, line in enumerate(s_lines):
        out.append(text((x0 + x1) / 2, ty0 + i * size * 1.3, line, size))
    return "".join(out)


def kotatsu_logo(x=40, y=30):
    return (f'<g filter="url(#sticker_s)"><rect x="{x}" y="{y}" width="260" height="80" rx="18" fill="{AI}"/></g>'
            + text(x + 110, y + 54, "こたつTV", 40, CREAM)
            + f'<circle cx="{x+225}" cy="{y+40}" r="13" fill="{SHU}"/>' + text(x + 225, y + 72, "LIVE", 14, CREAM))


def wipe(st, opp_label=True):
    s = [f'<g filter="url(#sticker)"><rect x="30" y="470" width="570" height="580" rx="32" fill="#DDEFF7" stroke="{AI}" stroke-width="8"/></g>',
         f'<rect x="38" y="478" width="554" height="564" rx="26" fill="#EAF6FB"/>']
    s.append('<clipPath id="wipeclip"><rect x="38" y="478" width="554" height="564" rx="26"/></clipPath>')
    s.append('<g clip-path="url(#wipeclip)">' + face(315, 775, 220, "kaoru", st, body=True) + "</g>")
    s.append(f'<rect x="30" y="470" width="570" height="580" rx="32" fill="none" stroke="{AI}" stroke-width="8"/>')
    if opp_label:
        s.append(f'<g filter="url(#sticker_s)"><rect x="70" y="440" width="490" height="62" rx="20" fill="{AI}"/></g>')
        s.append(text(315, 483, "キミの顔（あいてに 見えてる）", 32, CREAM))
    # ゲージ
    s.append(f'<rect x="60" y="1006" width="510" height="28" rx="14" fill="#FFFFFF" stroke="{AI}" stroke-width="3"/>')
    s.append(f'<rect x="96" y="1010" width="{474*st.get("nervous",0.6)-40}" height="20" rx="10" fill="{SHU}"/>')
    s.append(text(78, 1031, "♥", 30, SHU))
    return "".join(s)


def svg(body):
    return (f'<svg xmlns="http://www.w3.org/2000/svg" width="1920" height="1080" viewBox="0 0 1920 1080">'
            f'{defs()}{body}</svg>')


def arm(x0, y0, x1, y1, skin, sleeve):
    return (f'<g filter="url(#sticker)"><line x1="{x0}" y1="{y0}" x2="{x1}" y2="{y1-30}" stroke="{sleeve}" stroke-width="64" stroke-linecap="round"/>'
            f'<line x1="{x0 + (x1-x0)*0.55}" y1="{y0 + (y1-y0)*0.55}" x2="{x1}" y2="{y1-26}" stroke="{skin}" stroke-width="50" stroke-linecap="round"/>'
            f'<line x1="{x1}" y1="{y1-30}" x2="{x1}" y2="{y1}" stroke="{skin}" stroke-width="22" stroke-linecap="round"/></g>')


def hint():
    return text(1880, 1060, "マウス：目　ホイール：口　みぎドラッグ：眉　スペース：深呼吸", 26, KOGE, anchor="end", weight=700)


# ---------------------------------------------------------------- 画面
def screen_title():
    b = [background(kotatsu=True, dim=0.12, banner=False), kotatsu_logo()]
    b.append('<radialGradient id="vg" cx="50%" cy="50%" r="70%"><stop offset="60%" stop-color="#000" stop-opacity="0"/><stop offset="100%" stop-color="#000" stop-opacity="0.35"/></radialGradient>')
    b.append('<rect width="1920" height="1080" fill="url(#vg)"/>')
    title = [("カ", AI, -4), ("オ", AI, 3), ("で", AI, -2), ("バ", SHU, 4), ("バ", SHU, -3), ("ぬ", SHU, 2), ("き", SHU, -4)]
    x = 960 - 6 * 150 / 2 - 40
    for i, (ch, col, r) in enumerate(title):
        xx = x + i * 150 + (40 if i >= 3 else 0)
        b.append(f'<g transform="rotate({r} {xx} 300)">' + text(xx, 350, ch, 190, col, stroke="#FFFFFF", sw=24) + "</g>")
    b.append(text(960, 450, "かおで だませ！ ジョーカーを ひかせろ！", 52, KOGE, stroke="#FFFFFF", sw=10))
    b.append(face(960, 650, 150, "kaoru", dict(gx=0.6, gy=0.2, mouth=0.9, brow=0.4), body=True))
    labels = [("たいかいに でる", False, True), ("フリーたいせん", False, False), ("きょうの あいて", True, False), ("せってい", False, False)]
    for i, (s, locked, hov) in enumerate(labels):
        b.append(button(960 + (i - 1.5) * 370, 900, s, w=340, hover=hov, locked=locked))
    b.append(text(1880, 1060, "マウス：目　ホイール：口　みぎドラッグ：眉", 26, "#FFFFFF", anchor="end", weight=700, stroke=KOGE, sw=5))
    return svg("".join(b))


def screen_story():
    b = [background(kotatsu=False)]
    b.append(f'<g filter="url(#dim)">{face(480, 520, 200, "kaoru", dict(gx=0.5, mouth=-0.2, brow=0.6), body=True)}</g>')
    b.append(face(1440, 520, 200, "takumi", dict(gx=-0.6, mouth=0.3, brow=-0.5), body=True))
    b.append(f'<g filter="url(#sticker)"><rect x="120" y="790" width="1680" height="240" rx="28" fill="{CREAM}" stroke="{AI}" stroke-width="6"/></g>')
    b.append(f'<g filter="url(#sticker_s)"><rect x="150" y="745" width="300" height="70" rx="20" fill="{AI}"/></g>')
    b.append(text(300, 793, "タクミくん", 40, CREAM))
    b.append(text(180, 890, "キミの目は、いつも ジョーカーを 見てる。", 48, anchor="start"))
    b.append(text(180, 960, "かんさつの けっかだ", 48, anchor="start"))
    b.append(f'<polygon points="1735,990 1765,990 1750,1010" fill="{AI}"/>')
    b.append(kotatsu_logo())
    return svg("".join(b))


def screen_defense():
    b = [background(kotatsu=False, banner=False)]
    b.append(face(1180, 380, 150, "takumi", dict(gx=-0.7, gy=-0.6, brow=-0.3, mouth=0.15), body=True))
    b.append(kotatsu_front())
    b.append(card(840, 905, "joker", rot=-6))
    b.append(card(1080, 905, "heart7", rot=6))
    b.append(arm(1080, 520, 852, 765, CHARS["takumi"]["skin"], "#FFFFFF"))
    b.append(wipe(dict(gx=0.9, gy=-0.3, mouth=0.9, brow=0.2, sweat=0.55, blush=0.5, nostril=0, nervous=0.62)))
    b.append(telop(960, 90, 820, 110, "まもり：ジョーカーを ひかせろ！", SHU))
    b.append(bubble(1400, 140, 1880, 330, ["目、うごいたな？"], tail_to=(1335, 375)))
    b.append(f'<g filter="url(#sticker_s)"><rect x="1360" y="560" width="360" height="64" rx="20" fill="{AI}"/></g>')
    b.append(text(1540, 604, "タクミくん", 38, CREAM))
    b.append(f'<rect x="1360" y="638" width="360" height="22" rx="11" fill="#FFFFFF" stroke="{AI}" stroke-width="3"/>')
    b.append(f'<rect x="1364" y="642" width="120" height="14" rx="7" fill="{YAMABUKI}"/>')
    b.append(text(1730, 657, "わらい", 22, KOGE, anchor="start"))
    b.append(text(1880, 50, "第2試合　ひかせた 1 / ひいた 0", 30, KOGE, anchor="end", stroke="#FFFFFF", sw=6))
    b.append(kotatsu_logo(40, 330 - 300))
    b.append(hint())
    return svg("".join(b))


def screen_attack():
    b = [background(kotatsu=False, banner=False)]
    b.append(face(1180, 360, 150, "tome", dict(gx=-0.3, gy=-0.5, mouth=0.2), body=True))
    b.append(kotatsu_front())
    b.append(card(1060, 572, "back", 150, 212, lifted=True))
    b.append(card(1300, 600, "back", 150, 212))
    b.append(text(1290, 455, "カチッ", 40, "#FFFFFF", stroke=KOGE, sw=8))
    for (x, y) in ((1350, 470), (1225, 445)):
        b.append(f'<polygon points="{x},{y-12} {x+4},{y-4} {x+12},{y} {x+4},{y+4} {x},{y+12} {x-4},{y+4} {x-12},{y} {x-4},{y-4}" fill="{YAMABUKI}"/>')
    b.append(card(960, 905, "heart7", rot=0))
    # 手カーソル
    b.append(f'<g filter="url(#sticker_s)" transform="translate(1075 640)"><ellipse cx="0" cy="40" rx="34" ry="40" fill="{CHARS["kaoru"]["skin"]}"/>'
             f'<rect x="-10" y="-10" width="20" height="50" rx="10" fill="{CHARS["kaoru"]["skin"]}"/></g>')
    b.append(wipe(dict(gx=0.8, gy=0.3, mouth=0.1, brow=0.5, sweat=0.0, blush=0.1, nervous=0.2)))
    b.append(telop(960, 90, 860, 110, "せめ：あんぜんな カードを ひけ！", AI))
    b.append(bubble(1400, 140, 1880, 330, ["ゆっくり えらびな"], tail_to=(1335, 360)))
    b.append(f'<g filter="url(#sticker_s)"><rect x="1360" y="560" width="360" height="64" rx="20" fill="{AI}"/></g>')
    b.append(text(1540, 604, "トメばあちゃん", 36, CREAM))
    b.append(text(1880, 50, "第3試合　ひかせた 2 / ひいた 1", 30, KOGE, anchor="end", stroke="#FFFFFF", sw=6))
    b.append(kotatsu_logo())
    b.append(text(1880, 1060, "クリック：カードを ひく", 26, KOGE, anchor="end", weight=700))
    return svg("".join(b))


def screen_result():
    b = [background(kotatsu=True, banner=False), f'<rect width="1920" height="1080" fill="#000" opacity="0.4"/>',
         f'<rect width="1920" height="1080" fill="{CREAM}" opacity="0.6"/>']
    b.append(f'<g filter="url(#sticker)"><rect x="240" y="90" width="1440" height="810" rx="40" fill="#FFFFFF" stroke="{AI}" stroke-width="10"/></g>')
    b.append(f'<g transform="rotate(-12 400 205)"><circle cx="400" cy="205" r="92" fill="none" stroke="{SHU}" stroke-width="12"/>'
             + text(400, 226, "かち！", 54, SHU) + "</g>")
    b.append(face(1520, 230, 95, "tome", dict(gx=0.2, gy=0.3, mouth=-0.8, brow=0.9, open=0.0, sweat=0.5), body=False))
    b.append(text(1520, 380, "まいったねぇ", 30, KOGE))
    b.append(text(580, 200, "VS トメばあちゃん", 48, KOGE, anchor="start"))
    b.append(f'<g filter="url(#sticker_s)"><rect x="570" y="225" width="760" height="86" rx="16" fill="{YAMABUKI}"/></g>')
    b.append(text(950, 287, "しょうごう『何度もだました顔』", 50, AI))
    states = [dict(gx=0.9, mouth=0.9, brow=0.6, sweat=0.2), dict(gx=-0.9, mouth=-0.5, brow=-0.8, sweat=0.8, blush=0.7, nostril=1),
              dict(gx=0, gy=0.9, mouth=-1, brow=1, sweat=0.5, blush=0.4), dict(gx=0.2, mouth=0.1, brow=0.0, nostril=1)]
    caps = ["1回目 JOKER", "2回目 JOKER", "3回目 JOKER", "4回目 ♥7"]
    for i, (st, cap) in enumerate(zip(states, caps)):
        x = 330 + i * 250
        b.append(f'<g transform="rotate({(-3, 2, -2, 3)[i]} {x+110} 470)" filter="url(#sticker_s)"><rect x="{x}" y="350" width="220" height="260" rx="8" fill="#FFFFFF" stroke="#E5DCC8" stroke-width="3"/>'
                 f'<rect x="{x+14}" y="364" width="192" height="192" fill="#EAF6FB"/>{face(x+110, 455, 70, "kaoru", st, body=False)}'
                 + text(x + 110, 595, cap, 26) + "</g>")
    b.append(f'<g filter="url(#sticker_s)"><rect x="330" y="640" width="1260" height="225" rx="14" fill="#FFFDF0"/></g>')
    for i in range(4):
        b.append(f'<line x1="350" y1="{712+i*42}" x2="1570" y2="{712+i*42}" stroke="#BFD7EA" stroke-width="2"/>')
    b.append(text(360, 690, "トメばあちゃんの メモ", 34, SHU, anchor="start"))
    memo = ["1回目：みぎで 汗 → ひだり（はずれ！）", "2回目：ひだりで お鼻 → みぎ（はずれ！）", "3回目：カン → みぎ（はずれ！）"]
    for i, m in enumerate(memo):
        b.append(text(370, 742 + i * 42, m, 30, KOGE, anchor="start", weight=700))
    for i, (s, hov) in enumerate([("つぎへ", True), ("もういちど", False), ("がぞうを ほぞん", False), ("Xに とうこう", False)]):
        b.append(button(960 + (i - 1.5) * 370, 985, s, w=340, hover=hov))
    return svg("".join(b))


if __name__ == "__main__":
    screens = {"01_title": screen_title, "02_story": screen_story, "03_defense": screen_defense,
               "04_attack": screen_attack, "05_result": screen_result}
    for name, fn in screens.items():
        with open(os.path.join(OUT, name + ".svg"), "w", encoding="utf-8") as fp:
            fp.write(fn())
        print("wrote", name)

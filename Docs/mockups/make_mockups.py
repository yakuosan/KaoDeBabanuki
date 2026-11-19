#!/usr/bin/env python3
"""カオでババぬき 画面モック生成スクリプト（v3：切り絵・紙人形劇スタイル）

SPEC.md の 6章（レイアウト）と 7章（アート）の数値を使って SVG と PNG を書き出す。
使い方:  python3 Docs/mockups/make_mockups.py
出力:    Docs/mockups/0X_*.svg と .png（PNG化は Google Chrome のヘッドレス機能）
旧版：v1_kids/（子ども向け）、v2_gekijo/（勝負番組スタイル）。どちらも参照しない。

紙の表現（SPEC 7-1）：
  切り口のガタつき（feDisplacementMap）＋白いけば（feMorphology で膨らませた生成り）＋
  台紙に落ちる柔らかい影（ぼかし＋ずらし）。filter の id が「紙の層」を表す。
"""
import math
import os
import subprocess

OUT = os.path.dirname(os.path.abspath(__file__))
CHROME = "/Applications/Google Chrome.app/Contents/MacOS/Google Chrome"

# ---- パレット（SPEC 7-2） ----
SUMI, KINARI, SHU, AI, KIN, KARASHI, MATCHA = "#1E1B18", "#F3E9D2", "#D2462F", "#1F3557", "#C9A24A", "#E0B232", "#7E9A5C"
WALL, FUSUMA, FUSUMA_PAT, TATAMI, TATAMI_EDGE = "#CFC2A6", "#E6DCC4", "#B9A98A", "#BFAE7C", "#3F4F35"
TABLE, TABLE_EDGE, FUTON, MIKAN, HETA = "#7A4B2A", "#5A3520", "#A8382A", "#E8892A", "#4F7A3A"
PAPER, WIPE_BG, KEBA = "#FBF6EA", "#5D6B73", "#FBF6EA"
CB, CB_D = "#B5864F", "#A97B47"               # 段ボール
DONCHO, DONCHO_D = "#5E1A1E", "#45121A"       # 緞帳（臙脂）
BRASS, BRASS_D = "#C9A24A", "#7A5E22"         # 真鍮（割りピン・画鋲）
BAMBOO = "#C9A26B"                            # 竹ひご
PINK, SWEATP, MOUTH, TEETH = "#E28B7C", "#9CCBE0", "#8E2F2A", "#FBF6EA"
TAPE = "#EDE3C4"                              # マスキングテープ
GOTHIC = "'Zen Kaku Gothic New','Hiragino Sans','Hiragino Kaku Gothic ProN',sans-serif"
HEAVY = "'Dela Gothic One','Hiragino Sans','Hiragino Kaku Gothic ProN',sans-serif"
MINCHO = "'Shippori Mincho B1','Hiragino Mincho ProN','Yu Mincho',serif"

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


# 紙の層（SPEC 7-1 の表）：id, けば(px), 影dx, 影dy, 影ぼかし, 影の濃さ, 切り口の揺れ, seed
PAPER_LAYERS = [
    ("Pb", 3.0, 5, 7, 3.0, 0.30, 5, 3),    # 背景の小道具
    ("P", 4.0, 10, 14, 4.0, 0.42, 6, 5),   # 人形の大きな部品（頭・胴・髪）
    ("Pm", 3.0, 6, 8, 2.5, 0.40, 4, 7),    # 中くらい（カード、小さめの人形）
    ("Ps", 2.5, 3, 4, 1.5, 0.38, 3.5, 9),  # 顔のパーツ
    ("Pxs", 1.5, 2, 3, 1.0, 0.35, 2.5, 11),  # 小さな顔のパーツ（写真の中など）
    ("Pu", 3.5, 7, 9, 3.0, 0.42, 4, 13),   # UI
    ("Pt", 4.5, 6, 8, 2.0, 0.45, 2.5, 15),  # 切り文字
]


def paper_filter(fid, dil, dx, dy, blur, op, disp, seed, shadow=True):
    """shadow=False で影を除く（Unity用PNGの書き出しはこちら。影はUnity側で付ける）。"""
    merge = '<feMergeNode in="sh"/>' if shadow else ""
    return f"""<filter id="{fid}" x="-25%" y="-25%" width="150%" height="150%" color-interpolation-filters="sRGB">
 <feTurbulence type="fractalNoise" baseFrequency="0.05" numOctaves="2" seed="{seed}" result="n"/>
 <feDisplacementMap in="SourceGraphic" in2="n" scale="{disp}" xChannelSelector="R" yChannelSelector="G" result="cut"/>
 <feMorphology in="cut" operator="dilate" radius="{dil}" result="dil"/>
 <feDisplacementMap in="dil" in2="n" scale="{disp*1.6:.1f}" xChannelSelector="G" yChannelSelector="R" result="rim0"/>
 <feFlood flood-color="{KEBA}"/><feComposite in2="rim0" operator="in" result="rim"/>
 <feGaussianBlur in="rim0" stdDeviation="{blur}" result="sb"/><feOffset in="sb" dx="{dx}" dy="{dy}" result="so"/>
 <feFlood flood-color="#1E1208" flood-opacity="{op}"/><feComposite in2="so" operator="in" result="sh"/>
 <feMerge>{merge}<feMergeNode in="rim"/><feMergeNode in="cut"/></feMerge>
</filter>"""


def defs(shadow=True):
    """shadow=False：アセット書き出し用（紙の影を焼き込まない）。"""
    return ("<defs>" + "".join(paper_filter(*p, shadow=shadow) for p in PAPER_LAYERS) + f"""
<filter id="torn" x="-5%" y="-5%" width="110%" height="115%">
 <feTurbulence type="fractalNoise" baseFrequency="0.04 0.12" numOctaves="3" seed="21" result="n"/>
 <feDisplacementMap in="SourceGraphic" in2="n" scale="16" xChannelSelector="R" yChannelSelector="G" result="cut"/>
 <feGaussianBlur in="cut" stdDeviation="3" result="sb"/><feOffset in="sb" dx="7" dy="9" result="so"/>
 <feFlood flood-color="#1E1208" flood-opacity="0.4"/><feComposite in2="so" operator="in" result="sh"/>
 <feMerge><feMergeNode in="sh"/><feMergeNode in="cut"/></feMerge>
</filter>
<filter id="grain" x="0" y="0" width="100%" height="100%">
 <feTurbulence type="fractalNoise" baseFrequency="0.75" numOctaves="2" seed="4"/>
 <feColorMatrix values="0 0 0 0 0.25  0 0 0 0 0.18  0 0 0 0 0.10  0 0 0 0.11 0"/>
</filter>
<filter id="dim"><feColorMatrix type="matrix" values="0.62 0 0 0 0 0 0.62 0 0 0 0 0 0.66 0 0 0 0 0 1 0"/></filter>
<pattern id="corr" width="16" height="16" patternUnits="userSpaceOnUse"><rect width="16" height="16" fill="{CB}"/><rect width="7" height="16" fill="{CB_D}"/></pattern>
<pattern id="asanoha" width="64" height="64" patternUnits="userSpaceOnUse">
 <rect width="64" height="64" fill="{AI}"/>
 <path d="M0,0 L64,64 M64,0 L0,64 M32,0 L32,64 M0,32 L64,32 M0,0 L32,32 L64,0 M0,64 L32,32 L64,64" stroke="{KIN}" stroke-width="1.6" opacity="0.55" fill="none"/>
</pattern>
<pattern id="koshi" width="90" height="90" patternUnits="userSpaceOnUse">
 <rect width="90" height="90" fill="{FUTON}"/>
 <path d="M0,0 H90 M0,45 H90 M0,0 V90 M45,0 V90" stroke="{KINARI}" stroke-width="4" opacity="0.35"/>
 <path d="M0,22 H90 M22,0 V90 M0,67 H90 M67,0 V90" stroke="{SUMI}" stroke-width="2" opacity="0.25"/>
</pattern>
<pattern id="rule" width="40" height="40" patternUnits="userSpaceOnUse"><rect width="40" height="40" fill="#FFFDF2"/><line x1="0" y1="39" x2="40" y2="39" stroke="#B9C6CF" stroke-width="2"/></pattern>
<radialGradient id="spot" cx="52%" cy="58%" r="62%">
 <stop offset="0%" stop-color="#FFF1C9" stop-opacity="0.20"/>
 <stop offset="45%" stop-color="#000" stop-opacity="0"/>
 <stop offset="100%" stop-color="#000" stop-opacity="0.62"/>
</radialGradient>
<radialGradient id="spotTitle" cx="50%" cy="55%" r="60%">
 <stop offset="0%" stop-color="#FFF1C9" stop-opacity="0.16"/>
 <stop offset="40%" stop-color="#000" stop-opacity="0.12"/>
 <stop offset="100%" stop-color="#000" stop-opacity="0.78"/>
</radialGradient>
</defs>""")


def text(x, y, s, size=44, fill=SUMI, anchor="middle", weight=700, family=GOTHIC, extra=""):
    return (f'<text x="{x}" y="{y}" font-family="{family}" font-size="{size}" font-weight="{weight}" '
            f'fill="{fill}" text-anchor="{anchor}" {extra}>{s}</text>')


def pc(inner, f="P"):
    """1枚の紙片。中身はひとつのシルエットとして切り抜かれる。"""
    return f'<g filter="url(#{f})">{inner}</g>'


def pin(x, y, r=13):
    """真鍮の割りピン（関節）／画鋲。"""
    return (pc(f'<circle cx="{x}" cy="{y}" r="{r}" fill="{BRASS}"/>', "Pxs")
            + f'<circle cx="{x}" cy="{y}" r="{r*0.62}" fill="none" stroke="{BRASS_D}" stroke-width="{max(1.5, r*0.18)}"/>'
            + f'<path d="M{x-r*0.45},{y} H{x+r*0.45}" stroke="{BRASS_D}" stroke-width="{max(1.5, r*0.2)}"/>')


def drop_path(x, y, h):
    return f'M{x},{y-h/2} C{x+h*0.48},{y} {x+h*0.38},{y+h/2} {x},{y+h/2} C{x-h*0.38},{y+h/2} {x-h*0.48},{y} {x},{y-h/2}Z'


# ---------------------------------------------------------------- 口のパーツ（SPEC 7-3：9枚＋開き2枚）
def mouth_piece(mx, my, R, mouth, opn, f):
    if opn > 0.15:  # 開いた口（小・大）
        big = opn > 0.6
        w, h = R * (0.22 if big else 0.15), R * (0.24 if big else 0.13)
        s = (f'<path d="M{mx-w},{my-h*0.25} Q{mx},{my-h*0.7} {mx+w},{my-h*0.25} Q{mx+w*1.05},{my+h} {mx},{my+h} Q{mx-w*1.05},{my+h} {mx-w},{my-h*0.25}Z" fill="{MOUTH}"/>'
             f'<path d="M{mx-w*0.75},{my-h*0.32} Q{mx},{my-h*0.6} {mx+w*0.75},{my-h*0.32} L{mx+w*0.7},{my-h*0.05} Q{mx},{my-h*0.2} {mx-w*0.7},{my-h*0.05}Z" fill="{TEETH}"/>')
        return pc(s, f)
    idx = max(0, min(8, round((mouth + 1) * 4)))     # 0=大きなへの字 … 4=一文字 … 8=歯を見せて笑う
    c = (idx - 4) / 4
    w = R * (0.28 + 0.04 * abs(c))
    d = c * R * 0.17 if idx != 4 else R * 0.012
    t = R * (0.055 + 0.03 * abs(c))
    s = f'<path d="M{mx-w},{my-d*0.35} Q{mx},{my+d*1.3} {mx+w},{my-d*0.35}" fill="none" stroke="{MOUTH}" stroke-width="{t}" stroke-linecap="round"/>'
    if idx >= 7:  # 歯を見せる笑い（大人の笑い）
        tw = w * (0.55 if idx == 7 else 0.7)
        s = (f'<path d="M{mx-w},{my-d*0.35} Q{mx},{my+d*1.5} {mx+w},{my-d*0.35} Q{mx},{my+d*0.2} {mx-w},{my-d*0.35}Z" fill="{MOUTH}" stroke="{MOUTH}" stroke-width="{t*0.6}" stroke-linejoin="round"/>'
             f'<path d="M{mx-tw},{my-d*0.12} Q{mx},{my+d*0.5} {mx+tw},{my-d*0.12} Q{mx},{my+d*0.25} {mx-tw},{my-d*0.12}Z" fill="{TEETH}"/>')
    return pc(s, f)


# ---------------------------------------------------------------- 顔（SPEC 7-3）
def face(cx, cy, R, who, st=None, body=True, stick=False):
    base = dict(gx=0, gy=0, brow=0, mouth=0, open=0, sweat=0, blush=0, nostril=0)
    base.update(st or {})
    st = base
    c = CHARS["kaoru" if who == "mirror" else who]
    skin, hair, cloth = c["skin"], c["hair"], c["cloth"]
    if who == "mirror":
        skin, hair, cloth = "#BFD0E6", "#5E7499", "#BFD0E6"
    part = "#3E5478" if who == "mirror" else SUMI
    big, fp, fx = ("P", "Ps", "Pxs") if R >= 120 else ("Pm", "Pxs", "Pxs")
    RY = 1.1

    def P(x, y):
        return cx + x * R, cy - y * R

    def hp(seq):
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
    if who == "mirror":  # 金の鏡枠（紙の輪）
        g.append(pc(f'<path d="M{cx-R*1.95},{cy+R*0.35} a{R*1.95},{R*2.25} 0 1 0 {R*3.9},0 a{R*1.95},{R*2.25} 0 1 0 {-R*3.9},0Z '
                    f'M{cx-R*1.8},{cy+R*0.35} a{R*1.8},{R*2.1} 0 1 1 {R*3.6},0 a{R*1.8},{R*2.1} 0 1 1 {-R*3.6},0Z" fill="{KIN}" fill-rule="evenodd"/>', big))
    # ---- 竹ひご（人形を下から支える） ----
    if stick:
        x0, y0 = P(0, -2.2)
        g.append(f'<rect x="{x0-R*0.07}" y="{y0}" width="{R*0.14}" height="{R*4}" fill="{BAMBOO}" stroke="{darker(BAMBOO,0.7)}" stroke-width="2"/>')
    # ---- 体（肩） ----
    if body:
        bx, by = P(0, -1.75)
        g.append(pc(f'<path d="M{bx-R*1.55},{by+R*0.95} Q{bx-R*1.5},{by-R*0.7} {bx-R*0.55},{by-R*0.78} L{bx+R*0.55},{by-R*0.78} Q{bx+R*1.5},{by-R*0.7} {bx+R*1.55},{by+R*0.95}Z" fill="{cloth}"/>', big))
        nx, ny = P(0, -0.9)
        g.append(pc(f'<rect x="{nx-R*0.26}" y="{ny}" width="{R*0.52}" height="{R*0.5}" fill="{darker(skin)}"/>', big))
        if who in ("kaoru", "mirror"):
            g.append(pc(f'<path d="M{bx-R*0.42},{by-R*0.8} L{bx-R*0.05},{by-R*0.38} L{bx-R*0.12},{by-R*0.82}Z" fill="#FFFFFF"/>', fp))
            g.append(pc(f'<path d="M{bx+R*0.42},{by-R*0.8} L{bx+R*0.05},{by-R*0.38} L{bx+R*0.12},{by-R*0.82}Z" fill="#FFFFFF"/>', fp))
            if who == "kaoru":
                g.append(pc(f'<path d="M{bx-R*0.09},{by-R*0.52} L{bx+R*0.11},{by-R*0.5} L{bx+R*0.2},{by+R*0.55} L{bx+R*0.02},{by+R*0.68} L{bx-R*0.07},{by+R*0.5}Z" fill="{SHU}" transform="rotate(16 {bx} {by-R*0.5})"/>', fp))
        if who == "takumi":
            g.append(pc(f'<rect x="{bx-R*0.4}" y="{by-R*0.98}" width="{R*0.8}" height="{R*0.32}" rx="{R*0.1}" fill="#3A3A40"/>', fp))
        if who == "tome":
            g.append(pc(f'<path d="M{bx-R*0.45},{by-R*0.78} L{bx},{by-R*0.2} L{bx+R*0.45},{by-R*0.78}" fill="none" stroke="#7E2E3A" stroke-width="{R*0.13}"/>', fp))
        if who == "misaki":
            for i in range(3):
                g.append(pc(f'<circle cx="{bx}" cy="{by-R*0.45+i*R*0.32}" r="{R*0.05}" fill="{KINARI}"/>', fx))
        if who == "haru":
            g.append(pc(f'<path d="M{bx-R*0.5},{by-R*0.78} Q{bx-R*0.25},{by-R*0.35} {bx},{by-R*0.7} Q{bx+R*0.25},{by-R*0.35} {bx+R*0.5},{by-R*0.78}Z" fill="{KINARI}"/>', fp))
        if who == "gen":
            g.append(pc(f'<path d="M{bx-R*0.6},{by-R*0.75} L{bx-R*0.15},{by-R*0.1} L{bx-R*0.1},{by-R*0.75}Z" fill="{darker(cloth)}"/>', fp))
            g.append(pc(f'<path d="M{bx+R*0.6},{by-R*0.75} L{bx+R*0.15},{by-R*0.1} L{bx+R*0.1},{by-R*0.75}Z" fill="{darker(cloth)}"/>', fp))

    # ---- 後ろ髪・耳・頭 ----
    if who == "haru":
        x, y = P(0, 0.15)
        g.append(pc(f'<circle cx="{x}" cy="{y}" r="{R*1.12}" fill="{hair}"/>', big))
    if who == "tome":
        x, y = P(0, 1.2)
        g.append(pc(f'<circle cx="{x}" cy="{y}" r="{R*0.36}" fill="{hair}"/>', big))
    if who == "misaki":
        x, y = P(0.2, 1.1)
        g.append(pc(f'<ellipse cx="{x}" cy="{y}" rx="{R*0.42}" ry="{R*0.3}" fill="{hair}"/>', big))
    for side in (-1, 1):
        x, y = P(side * 0.98, 0)
        g.append(pc(f'<ellipse cx="{x}" cy="{y}" rx="{R*0.16}" ry="{R*0.22}" fill="{darker(skin,0.95)}"/>', big))
    g.append(pc(f'<ellipse cx="{cx}" cy="{cy}" rx="{R}" ry="{R*RY}" fill="{skin}"/>', big))

    # ---- 前髪・帽子（1枚の紙） ----
    def cap_path(y_edge, top=1.16, bulge=0.0):
        x0, y0 = P(-1.0, y_edge)
        x1, y1 = P(1.0, y_edge)
        _, yt = P(0, top)
        _, yb = P(0, y_edge - bulge)
        return f'M{x0},{y0} C{x0},{yt} {x1},{yt} {x1},{y1} Q{cx},{yb} {x0},{y0}Z'

    if who in ("kaoru", "mirror"):
        x, y = P(0.12, 1.2)  # アホ毛（紙の細い帯。人形でも1本だけ立っている）
        g.append(pc(f'<path d="M{x},{y+R*0.1} C{x+R*0.05},{y-R*0.5} {x+R*0.5},{y-R*0.45} {x+R*0.32},{y-R*0.16}" fill="none" stroke="{hair}" stroke-width="{R*0.08}" stroke-linecap="round"/>', fp))
        g.append(pc(f'<path d="{hp([(-1.0,0.25),"C",(-1.05,1.42),(1.05,1.42),(1.0,0.3),"Q",(0.85,0.58),(0.5,0.62),"Q",(-0.05,0.74),(-0.5,0.52),"Q",(-0.82,0.42),(-1.0,0.25)])}" fill="{hair}"/>', big))
    if who == "haru":
        g.append(pc(f'<path d="{cap_path(0.58, 1.4, -0.02)}" fill="{hair}"/>', big))
        x, y = P(0, 1.02)
        g.append(pc(f'<ellipse cx="{x}" cy="{y+R*0.06}" rx="{R*1.02}" ry="{R*0.13}" fill="{AI}"/>', big))
        g.append(pc(f'<path d="M{cx-R*0.72},{y} A{R*0.72} {R*0.55} 0 0 1 {cx+R*0.72},{y} Z" fill="#D9B54A"/>', big))
    if who == "takumi":
        g.append(pc(f'<path d="{hp([(-0.98,0.3),"C",(-1.02,1.45),(1.02,1.45),(0.98,0.3),"Q",(0.82,0.72),(0.3,0.76),"L",(0,0.64),"L",(-0.3,0.76),"Q",(-0.82,0.72),(-0.98,0.3)])}" fill="{hair}"/>', big))
    if who == "tome":
        g.append(pc(f'<path d="{hp([(-0.95,0.4),"C",(-1.0,1.38),(1.0,1.38),(0.95,0.4),"Q",(0.0,0.82),(-0.95,0.4)])}" fill="{hair}"/>', big))
    if who == "misaki":
        g.append(pc(f'<path d="{hp([(-1.04,-0.15),"C",(-1.12,1.45),(1.12,1.45),(1.04,-0.15),"L",(0.86,-0.1),"Q",(0.84,0.56),(0.06,0.7),"Q",(-0.84,0.56),(-0.86,-0.1),"Z"])}" fill="{hair}"/>', big))
    if who == "gen":
        x, y = P(0, 0.62)
        g.append(pc(f'<path d="M{cx-R*1.0},{y} C{cx-R*1.0},{cy-R*1.75} {cx+R*1.0},{cy-R*1.75} {cx+R*1.0},{y}Z" fill="#7A5E40"/>', big))
        for i in range(-3, 4):
            g.append(f'<line x1="{cx+i*R*0.24}" y1="{y-R*0.04}" x2="{cx+i*R*0.18}" y2="{y-R*0.8}" stroke="#5A4430" stroke-width="{R*0.04}"/>')
        g.append(pc(f'<path d="M{cx-R*1.15},{y} Q{cx},{y+R*0.2} {cx+R*1.15},{y} Q{cx},{y-R*0.06} {cx-R*1.15},{y}Z" fill="#5A4430"/>', fp))

    # ---- 顔パーツ（それぞれ別の紙片） ----
    op = min(1.0, st["blush"] + (0.45 if who == "haru" else 0))
    if op > 0.05:  # 頬：桃色の紙の楕円。blushで大きくなる
        k = 0.45 + 0.55 * op
        for side in (-1, 1):
            x, y = P(side * 0.58, -0.22)
            g.append(pc(f'<ellipse cx="{x}" cy="{y}" rx="{R*0.18*k}" ry="{R*0.1*k}" fill="{PINK}" transform="rotate({side*-6} {x} {y})"/>', fp))
    lid = 0.35 if who in ADULT else 0.08
    lid = max(0.0, min(0.7, lid - st["brow"] * 0.3))
    if who == "tome":
        lid = 0.55
    for side in (-1, 1):
        ex, ey = P(side * 0.36, 0.12)
        rx, ry = R * 0.22, R * 0.17
        cid = uid("eye")
        g.append(f'<clipPath id="{cid}"><ellipse cx="{ex}" cy="{ey}" rx="{rx}" ry="{ry}"/></clipPath>')
        g.append(pc(f'<ellipse cx="{ex}" cy="{ey}" rx="{rx}" ry="{ry}" fill="#FFFDF6"/>', fp))
        px, py = ex + st["gx"] * 0.12 * R, ey - st["gy"] * 0.09 * R
        g.append(f'<g clip-path="url(#{cid})">' + pc(f'<circle cx="{px}" cy="{py}" r="{R*0.085}" fill="{part}"/>', fx) + "</g>")
        # まぶた：肌色の紙のふた＋下端に黒い紙のまつげ帯。lidで上下にスライドする
        ly = ey - ry + ry * 2 * lid
        top = ey - ry * 1.35
        lid_id = uid("lid")
        g.append(f'<clipPath id="{lid_id}"><ellipse cx="{ex}" cy="{ey}" rx="{rx*1.08}" ry="{ry*1.12}"/></clipPath>')
        g.append(f'<g clip-path="url(#{lid_id})"><path d="M{ex-rx*1.2},{ly} Q{ex},{ly-ry*0.35} {ex+rx*1.2},{ly} L{ex+rx*1.2},{top} L{ex-rx*1.2},{top}Z" fill="{darker(skin,0.95)}"/></g>')
        g.append(pc(f'<path d="M{ex-rx*1.12},{ly+ry*0.05} Q{ex},{ly-ry*0.33} {ex+rx*1.12},{ly+ry*0.05}" fill="none" stroke="{part}" stroke-width="{R*0.045}" stroke-linecap="round"/>', fx))
        if who == "misaki":
            g.append(pc(f'<path d="M{ex-R*0.29},{ey} a{R*0.29},{R*0.22} 0 1 0 {R*0.58},0 a{R*0.29},{R*0.22} 0 1 0 {-R*0.58},0Z M{ex-R*0.25},{ey} a{R*0.25},{R*0.18} 0 1 1 {R*0.5},0 a{R*0.25},{R*0.18} 0 1 1 {-R*0.5},0Z" fill="{SHU}" fill-rule="evenodd"/>', fx))
        if who == "takumi":
            g.append(pc(f'<path d="M{ex-R*0.3},{ey-R*0.2} h{R*0.6} v{R*0.36} h{-R*0.6}Z M{ex-R*0.26},{ey-R*0.16} v{R*0.28} h{R*0.52} v{-R*0.28}Z" fill="{SUMI}" fill-rule="evenodd"/>', fx))
    if who in ("misaki", "takumi"):
        a, b = P(-0.07, 0.14)
        g.append(pc(f'<rect x="{a}" y="{b-R*0.017}" width="{R*0.14}" height="{R*0.034}" fill="{SHU if who=="misaki" else SUMI}"/>', fx))
    # 眉：黒い紙の帯（両端を細く切る）。browで上下と回転
    for side in (-1, 1):
        bx, by = P(side * 0.36, 0.5 + st["brow"] * 0.14)
        ang = st["brow"] * 18 * (1 if side < 0 else -1)
        bc = part if who == "mirror" else ("#A9A49A" if who == "tome" else hair)
        g.append(pc(f'<path d="M{bx-R*0.22},{by+R*0.03} Q{bx},{by-R*0.08} {bx+R*0.22},{by+R*0.01} L{bx+R*0.21},{by+R*0.075} Q{bx},{by-R*0.01} {bx-R*0.22},{by+R*0.085}Z" fill="{bc}" transform="rotate({-ang} {bx} {by})"/>', fp))
    # 鼻：少し濃い肌色の紙の三角
    nx, ny = P(0.0, -0.12)
    g.append(pc(f'<path d="M{nx},{ny-R*0.3} L{nx+R*0.1},{ny+R*0.02} Q{nx},{ny+R*0.08} {nx-R*0.1},{ny+R*0.02}Z" fill="{darker(skin,0.86)}"/>', fp))
    for side in (-1, 1):  # 鼻の穴：黒い紙の楕円。nostrilで大きくなる
        x, y = P(side * 0.055, -0.15)
        rr = R * (0.022 + st["nostril"] * 0.03)
        g.append(pc(f'<ellipse cx="{x}" cy="{y}" rx="{rr}" ry="{rr*0.8}" fill="{part}"/>', fx))
    if who in ("tome", "gen"):  # しわ：濃い肌色の細い紙
        for side in (-1, 1):
            x, y = P(side * 0.2, -0.22)
            g.append(pc(f'<path d="M{x},{y} q{side*R*0.12},{R*0.18} {side*R*0.05},{R*0.3}" fill="none" stroke="{darker(skin,0.78)}" stroke-width="{R*0.03}"/>', fx))
    mx, my = P(0, -0.5)
    g.append(mouth_piece(mx, my, R, st["mouth"], st["open"], fp))
    if who == "gen":
        stub = "".join(f'<circle cx="{P(0.42*math.cos(math.pi*(1.05+0.9*i/17)), -0.62+0.3*math.sin(math.pi*(1.05+0.9*i/17)))[0]}" cy="{P(0.42*math.cos(math.pi*(1.05+0.9*i/17)), -0.62+0.3*math.sin(math.pi*(1.05+0.9*i/17)))[1]}" r="{R*0.02}" fill="{hair}"/>' for i in range(18))
        g.append(f'<g opacity="0.8">{stub}</g>')
        px0, py0 = P(0.26, -0.52)
        g.append(pc(f'<path d="M{px0},{py0} l{R*0.38},{R*0.12}" stroke="{SUMI}" stroke-width="{R*0.06}" stroke-linecap="round"/><circle cx="{px0+R*0.46}" cy="{py0+R*0.14}" r="{R*0.1}" fill="#5A3A22"/>', fp))
    # 汗：水色の紙のしずく。上から糸で吊って下ろす（SPEC 9 FX_SWEAT）
    for (sx, sy), th in zip(((0.9, 0.42), (-0.94, 0.28), (0.74, 0.86)), (0.15, 0.45, 0.75)):
        if st["sweat"] > th:
            x, y = P(sx, sy)
            h = R * 0.3
            g.append(f'<line x1="{x}" y1="{y-h/2}" x2="{x}" y2="{cy-R*1.75}" stroke="#F3E9D2" stroke-width="{max(1.2, R*0.008)}" opacity="0.75"/>')
            g.append(pc(f'<path d="{drop_path(x, y, h)}" fill="{SWEATP}"/>', fp))
    if st["sweat"] > 0.6:  # 冷や汗：額に貼る水色の細い紙3枚
        for k in range(3):
            x, y = P(-0.18 + k * 0.18, 0.62)
            g.append(pc(f'<rect x="{x-R*0.018}" y="{y}" width="{R*0.036}" height="{R*(0.2+0.06*(k%2))}" fill="{SWEATP}"/>', fx))
    return "<g>" + "".join(g) + "</g>"


# ---------------------------------------------------------------- 背景（SPEC 7-5）
def stage_frame():
    """公民館の舞台：緞帳の一文字幕（上）と袖幕（左右）。"""
    scal = "".join(f"Q{1920 - i*120 - 60},{110} {1920 - (i+1)*120},{64}" for i in range(16))
    s = [pc(f'<rect x="0" y="0" width="46" height="1080" fill="{DONCHO}"/><rect x="1874" y="0" width="46" height="1080" fill="{DONCHO}"/>', "Pb")]
    s.append(f'<path d="M14,0 V1080 M30,0 V1080 M1890,0 V1080 M1906,0 V1080" stroke="{DONCHO_D}" stroke-width="5"/>')
    s.append(pc(f'<path d="M0,0 H1920 V64 {scal} Z" fill="{DONCHO}"/>', "Pb"))
    s.append(f'<path d="M0,40 H1920" stroke="{KIN}" stroke-width="4" opacity="0.8"/>')
    return "".join(s)


def background(kotatsu=True, banner=True):
    s = [f'<rect width="1920" height="1080" fill="url(#corr)"/>']
    s.append(pc(f'<rect x="20" y="40" width="1880" height="560" fill="{WALL}"/>', "Pb"))
    s.append(pc(f'<rect x="20" y="78" width="1880" height="30" fill="{TABLE}"/>', "Pb"))
    for i in range(4):  # ふすま：枠の紙の上に、地の紙と山並みの切り紙
        x = 180 + i * 400
        s.append(pc(f'<rect x="{x-6}" y="122" width="392" height="478" fill="{TABLE_EDGE}"/>', "Pb"))
        s.append(pc(f'<rect x="{x+6}" y="134" width="368" height="460" fill="{FUSUMA}"/>', "Pb"))
        y0 = 470 + (i % 2) * 20
        s.append(pc(f'<path d="M{x+10},{y0} Q{x+90},{y0-90} {x+190},{y0-20} T{x+368},{y0-50} L{x+368},{y0+118} L{x+10},{y0+118}Z" fill="{FUSUMA_PAT}"/>', "Pxs"))
        s.append(pc(f'<circle cx="{x+(340 if i%2==0 else 40)}" cy="380" r="13" fill="{TABLE_EDGE}"/>', "Pxs"))
    # 柱時計
    s.append(pc(f'<rect x="1770" y="150" width="90" height="190" rx="8" fill="{TABLE}"/>', "Pb"))
    s.append(pc(f'<circle cx="1815" cy="205" r="34" fill="{KINARI}"/>', "Pxs"))
    s.append(pc(f'<rect x="1812" y="180" width="6" height="26" fill="{SUMI}"/><rect x="1813" y="202" width="20" height="6" fill="{SUMI}" transform="rotate(20 1815 205)"/>', "Pxs"))
    s.append(pc(f'<path d="M1815,260 l-6,50 h12z" fill="{KIN}"/><circle cx="1815" cy="315" r="12" fill="{KIN}"/>', "Pxs"))
    if banner:
        s.append(pc(f'<rect x="560" y="160" width="800" height="90" fill="{KINARI}"/>', "Pm"))
        s.append(pc("".join(f'<rect x="{560+i*40}" y="136" width="20" height="24" fill="{SHU}"/>' for i in range(20)), "Pxs"))
        s.append(text(960, 220, "第三十八回　町内年忘れ　顔ババ抜き大会", 36, SUMI, family=MINCHO, weight=800))
    # 畳
    s.append(pc(f'<rect x="20" y="596" width="1880" height="484" fill="{TATAMI}"/>', "Pb"))
    for y in (700, 900):
        s.append(pc(f'<rect x="20" y="{y}" width="1880" height="12" fill="{TATAMI_EDGE}"/>', "Pxs"))
    # 業務用テレビカメラ（紙の箱＋竹ひごの三脚）
    s.append(f'<line x1="135" y1="560" x2="78" y2="780" stroke="{BAMBOO}" stroke-width="9"/><line x1="135" y1="560" x2="192" y2="780" stroke="{BAMBOO}" stroke-width="9"/>')
    s.append(pc(f'<rect x="65" y="462" width="170" height="104" rx="6" fill="#3A3A3E"/><rect x="235" y="488" width="44" height="54" fill="#2A2A2E"/>', "Pm"))
    s.append(pc(f'<circle cx="89" cy="484" r="9" fill="{SHU}"/>', "Pxs"))
    s.append(text(155, 530, "KTV", 26, KINARI, family=HEAVY, weight=400))
    if kotatsu:
        s.append(kotatsu_front())
    return "".join(s)


def kotatsu_front():
    s = [pc(f'<path d="M520,740 L1540,740 L1700,1080 L360,1080Z" fill="url(#koshi)"/>', "P"),
         pc(f'<rect x="545" y="642" width="970" height="136" rx="8" fill="{TABLE_EDGE}"/>', "Pm"),
         pc(f'<rect x="560" y="628" width="940" height="128" rx="8" fill="{TABLE}"/>', "Pm"),
         pc(f'<path d="M612,602 L618,650 Q640,662 662,650 L668,602Z" fill="#6E7F6A"/>', "Ps"),
         pc(f'<ellipse cx="1420" cy="662" rx="74" ry="24" fill="#8A6A44"/>', "Ps")]
    for (x, y) in ((1395, 642), (1442, 640), (1418, 619)):
        s.append(pc(f'<circle cx="{x}" cy="{y}" r="24" fill="{MIKAN}"/>', "Ps"))
        s.append(pc(f'<path d="M{x-7},{y-20} q7,-9 14,0z" fill="{HETA}"/>', "Pxs"))
    return "".join(s)


def lighting(kind="spot"):
    return f'<rect width="1920" height="1080" fill="url(#{kind})"/>'


def grain():
    return '<rect width="1920" height="1080" filter="url(#grain)"/>'


# ---------------------------------------------------------------- カード（SPEC 7-6）
def card(cx, cy, kind, w=170, h=240, rot=0, lifted=False):
    x, y = cx - w / 2, cy - h / 2
    s = [f'<g transform="rotate({rot} {cx} {cy})">']
    if lifted:  # 芥子色の紙の枠を後ろに
        s.append(pc(f'<path d="M{x-16},{y-16} h{w+32} v{h+32} h{-w-32}Z M{x-6},{y-6} v{h+12} h{w+12} v{-h-12}Z" fill="{KARASHI}" fill-rule="evenodd"/>', "Pm"))
    if kind == "back":
        s.append(pc(f'<rect x="{x}" y="{y}" width="{w}" height="{h}" rx="8" fill="url(#asanoha)"/>', "Pm"))
        s.append(f'<rect x="{x+9}" y="{y+9}" width="{w-18}" height="{h-18}" rx="5" fill="none" stroke="{KIN}" stroke-width="2.5"/>')
        s.append(pc(f'<rect x="{cx-w*0.2}" y="{cy-w*0.2}" width="{w*0.4}" height="{w*0.4}" fill="{SHU}"/>', "Pxs"))
        s.append(text(cx, cy + w * 0.11, "顔", w * 0.3, KINARI, family=MINCHO, weight=800))
    else:
        s.append(pc(f'<rect x="{x}" y="{y}" width="{w}" height="{h}" rx="8" fill="{PAPER}"/>', "Pm"))
        s.append(f'<rect x="{x+9}" y="{y+9}" width="{w-18}" height="{h-18}" rx="5" fill="none" stroke="{KIN}" stroke-width="2"/>')
        if kind == "heart7":
            s.append(text(x + 26, y + 48, "7", 36, SHU, family=MINCHO, weight=800) + text(x + 26, y + 76, "♥", 24, SHU))
            s.append(f'<g transform="rotate(180 {x+w-26} {y+h-40})">' + text(x + w - 26, y + h - 26, "7", 36, SHU, family=MINCHO, weight=800) + "</g>")
            r = w * 0.2
            s.append(pc(f'<path d="M{cx},{cy+r*1.2} C{cx-r*2},{cy} {cx-r*1.2},{cy-r*1.4} {cx},{cy-r*0.5} C{cx+r*1.2},{cy-r*1.4} {cx+r*2},{cy} {cx},{cy+r*1.2}Z" fill="{SHU}"/>', "Ps"))
        else:  # JOKER＝ババ札：おかめ面のおばけを貼り重ねる
            s.append(text(cx, y + 42, "JOKER", 24, SUMI, family=HEAVY, weight=400))
            gx, gy, r = cx, cy + 10, w * 0.3
            s.append(pc(f'<path d="M{gx-r},{gy+r*1.05} L{gx-r},{gy} A{r} {r*1.05} 0 0 1 {gx+r},{gy} L{gx+r},{gy+r*1.05} l{-r/2},{-r/3} l{-r/2},{r/3} l{-r/2},{-r/3}Z" fill="#F6EFE2"/>', "Ps"))
            for sd in (-1, 1):
                s.append(f'<path d="M{gx+sd*r*0.6},{gy-r*0.15} q{-sd*r*0.15},{-r*0.14} {-sd*r*0.32},0" fill="none" stroke="{SUMI}" stroke-width="3" stroke-linecap="round"/>')
                s.append(pc(f'<circle cx="{gx+sd*r*0.55}" cy="{gy+r*0.2}" r="{r*0.15}" fill="{PINK}"/>', "Pxs"))
                s.append(f'<ellipse cx="{gx+sd*r*0.25}" cy="{gy-r*0.62}" rx="{r*0.1}" ry="{r*0.06}" fill="{SUMI}"/>')
            s.append(pc(f'<path d="M{gx-r*0.2},{gy+r*0.38} Q{gx},{gy+r*0.6} {gx+r*0.2},{gy+r*0.38}Z" fill="{MOUTH}"/>', "Pxs"))
            s.append(text(cx, y + h - 18, "ババ", 22, SHU, family=MINCHO, weight=800))
    s.append("</g>")
    return "".join(s)


# ---------------------------------------------------------------- UI 部品（SPEC 7-7）
def cut_letters(x, y, s, tile=66, gap=6, bg=SUMI, fg=KARASHI, size=46, family=HEAVY, seed=0):
    """1文字ずつ別の紙に貼った切り文字。少しずつ傾きと高さをずらす。"""
    out = []
    rots = [-4, 3, -2, 5, -3, 2, -5, 4, -1, 3, -4, 2]
    dys = [0, -4, 3, -2, 4, -3, 2, -4, 3, 0, -2, 4]
    for i, ch in enumerate(s):
        cx = x + i * (tile + gap) + tile / 2
        r, dy = rots[(i + seed) % 12], dys[(i + seed) % 12]
        cbg = bg[i % len(bg)] if isinstance(bg, list) else bg
        cfg = fg[i % len(fg)] if isinstance(fg, list) else fg
        out.append(f'<g transform="rotate({r} {cx} {y+dy})">' + pc(f'<rect x="{cx-tile/2}" y="{y+dy-tile/2}" width="{tile}" height="{tile}" fill="{cbg}"/>', "Pu")
                   + text(cx, y + dy + size * 0.36, ch, size, cfg, family=family, weight=400 if family == HEAVY else 900) + "</g>")
    return "".join(out)


def telop(cx, cy, label, s, color):
    """左に漢字1字の札（明朝）、右に切り文字の見出し。"""
    tile, gap = 66, 6
    w = 150 + len(s) * (tile + gap)
    x0 = cx - w / 2
    return "".join([
        f'<g transform="rotate(-3 {x0+65} {cy})">' + pc(f'<rect x="{x0}" y="{cy-66}" width="130" height="132" fill="{color}"/>', "Pu")
        + text(x0 + 65, cy + 30, label, 86, KINARI, family=MINCHO, weight=800) + "</g>",
        cut_letters(x0 + 150, cy, s, tile, gap)])


def button(cx, cy, s, w=340, h=92, hover=False, locked=False):
    """荷札の形。左に真鍮の鳩目と紐。"""
    fill = "#9C9486" if locked else (KARASHI if hover else KINARI)
    x, y = cx - w / 2, cy - h / 2
    rot = -2.5 if hover else 0
    c = 18
    tag = f'M{x+c},{y} H{x+w} V{y+h} H{x+c} L{x},{y+h-c} V{y+c}Z'
    out = (f'<g transform="rotate({rot} {cx} {cy})">'
           + f'<path d="M{x+22},{cy} C{x-30},{cy-20} {x-20},{cy-70} {x-60},{cy-90}" fill="none" stroke="{KINARI}" stroke-width="3" opacity="0.8"/>'
           + pc(f'<path d="{tag}" fill="{fill}"/>', "Pu")
           + f'<circle cx="{x+24}" cy="{cy}" r="9" fill="{BRASS}" stroke="{BRASS_D}" stroke-width="3"/>'
           + text(cx + 14, cy + 14, ("🔒 " if locked else "") + s, 38, "#3A362F" if locked else SUMI, weight=900) + "</g>")
    return out


def bubble(x0, y0, x1, y1, lines, tail_to=None, size=40):
    bx = x0 + 40
    inner = f'<rect x="{x0}" y="{y0}" width="{x1-x0}" height="{y1-y0}" rx="6" fill="{KINARI}"/>'
    if tail_to:
        tx, ty = tail_to
        inner += f'<polygon points="{bx},{y1-6} {bx+60},{y1-6} {tx},{ty}" fill="{KINARI}"/>'
    out = [pc(inner, "Pu"), pin(x0 + 22, y0 + 20, 11)]
    ty0 = y0 + (y1 - y0) / 2 - (len(lines) - 1) * size * 0.65 + size * 0.35
    for i, line in enumerate(lines):
        out.append(text((x0 + x1) / 2 + 10, ty0 + i * size * 1.3, line, size, weight=900))
    return "".join(out)


def ktv_logo(x=60, y=30):
    return (pc(f'<rect x="{x}" y="{y}" width="250" height="74" fill="{SUMI}"/>', "Pu")
            + f'<g transform="rotate(-4 {x+37} {y+37})">' + pc(f'<rect x="{x}" y="{y}" width="74" height="74" fill="{SHU}"/>', "Pu")
            + text(x + 37, y + 52, "生", 46, KINARI, family=MINCHO, weight=800) + "</g>"
            + text(x + 160, y + 50, "こたつTV", 32, KINARI, family=HEAVY, weight=400))


def tape(x, y, w, h, rot=0, s=None, size=26):
    out = f'<g transform="rotate({rot} {x+w/2} {y+h/2})"><rect x="{x}" y="{y}" width="{w}" height="{h}" fill="{TAPE}" opacity="0.88"/>'
    out += f'<path d="M{x},{y} l4,{h/4} l-4,{h/4} l4,{h/4} l-4,{h/4} M{x+w},{y} l-4,{h/4} l4,{h/4} l-4,{h/4} l4,{h/4}" stroke="{TAPE}" stroke-width="3" fill="none" opacity="0.6"/>'
    if s:
        out += text(x + w / 2, y + h / 2 + size * 0.36, s, size, SUMI, weight=900)
    return out + "</g>"


def wipe(st):
    """段ボールで作ったテレビ。中にカオルの人形が映る。"""
    s = [pc(f'<rect x="30" y="470" width="570" height="580" fill="url(#corr)"/>', "Pu"),
         f'<rect x="54" y="494" width="522" height="532" fill="{WIPE_BG}"/>',
         f'<rect x="54" y="494" width="522" height="532" fill="none" stroke="#000" stroke-opacity="0.35" stroke-width="10"/>',
         '<clipPath id="wipeclip"><rect x="54" y="494" width="522" height="532"/></clipPath>',
         '<g clip-path="url(#wipeclip)">' + face(315, 760, 205, "kaoru", st, body=True) + "</g>",
         pc(f'<rect x="30" y="432" width="462" height="56" fill="{SHU}"/>', "Pu"),
         text(261, 470, "あなたの顔（相手に見えています）", 26, KINARI, weight=900),
         tape(500, 440, 92, 36, 6, "WIPE", 20)]
    nv = st.get("nervous", 0.6)
    s.append(pc(f'<rect x="60" y="1000" width="510" height="30" fill="{SUMI}"/>', "Pu"))
    s.append(pc(f'<rect x="100" y="1006" width="{466*nv-36}" height="18" fill="{SHU}"/>', "Pxs"))
    s.append(pc(f'<path d="M80,1026 C60,1012 66,998 80,1006 C94,998 100,1012 80,1026Z" fill="{SHU}"/>', "Pxs"))
    return "".join(s)


def arm(x0, y0, x1, y1, skin, sleeve):
    """紙の腕：袖（上腕）＋前腕＋指。肩とひじに割りピン。"""
    ex, ey = x0 + (x1 - x0) * 0.45 + 50, y0 + (y1 - y0) * 0.45 + 30   # ひじ（少し外側に張る）
    hx, hy = x1, y1 - 46
    return (pc(f'<line x1="{x0}" y1="{y0}" x2="{ex}" y2="{ey}" stroke="{sleeve}" stroke-width="66" stroke-linecap="round"/>', "P")
            + pc(f'<line x1="{ex}" y1="{ey}" x2="{hx}" y2="{hy}" stroke="{skin}" stroke-width="46" stroke-linecap="round"/>', "P")
            + pc(f'<line x1="{hx}" y1="{hy}" x2="{x1}" y2="{y1}" stroke="{skin}" stroke-width="22" stroke-linecap="round"/>', "Ps")
            + pin(x0, y0, 15) + pin(ex, ey, 13))


def hint(s="マウス：目線　ホイール：口　右ドラッグ：眉　スペース：深呼吸"):
    return (pc(f'<rect x="1050" y="1026" width="840" height="48" fill="{SUMI}"/>', "Pu")
            + text(1870, 1059, s, 25, KINARI, anchor="end", weight=700))


def nameplate(x, y, s, laugh=None):
    out = [pc(f'<rect x="{x}" y="{y}" width="380" height="62" fill="{SUMI}"/>', "Pu"),
           pc(f'<rect x="{x}" y="{y}" width="16" height="62" fill="{KARASHI}"/>', "Pxs"),
           text(x + 197, y + 44, s, 36, KINARI, weight=900)]
    if laugh is not None:
        out.append(pc(f'<rect x="{x}" y="{y+76}" width="300" height="22" fill="{SUMI}"/>', "Pu"))
        out.append(pc(f'<rect x="{x+4}" y="{y+80}" width="{292*laugh}" height="14" fill="{KARASHI}"/>', "Pxs"))
        out.append(tape(x + 312, y + 70, 72, 34, -4, "笑い", 22))
    return "".join(out)


def score(s):
    return tape(1430, 84, 430, 50, 1.5, s, 26)


def svg(body, w=1920, h=1080, shadow=True):
    return (f'<svg xmlns="http://www.w3.org/2000/svg" width="{w}" height="{h}" viewBox="0 0 {w} {h}">'
            f'{defs(shadow)}{body}</svg>')


# ---------------------------------------------------------------- 画面
def screen_title():
    b = [background(kotatsu=True, banner=False), stage_frame(), lighting("spotTitle")]
    b.append(ktv_logo())
    b.append(cut_letters(310, 310, "カオで", tile=150, gap=14, bg=[KINARI, KARASHI, KINARI], fg=SUMI, size=110, seed=2))
    b.append(pc(text(1180, 380, "ババ抜き", 200, SHU, family=MINCHO, weight=800), "Pt"))
    b.append(f'<g transform="rotate(6 1700 330)">' + pc(f'<rect x="1645" y="275" width="110" height="110" fill="{SHU}"/>', "Pu")
             + text(1700, 362, "顔", 84, KINARI, family=MINCHO, weight=800) + "</g>")
    b.append(f'<g transform="rotate(-1.5 960 445)">' + pc(f'<rect x="640" y="412" width="640" height="70" fill="{SUMI}"/>', "Pu")
             + text(960, 463, "その顔、読まれてますよ。", 46, KINARI, family=MINCHO, weight=800) + "</g>")
    b.append(face(960, 685, 140, "kaoru", dict(gx=0.7, gy=0.1, mouth=0.6, brow=-0.3, sweat=0.2), body=True, stick=True))
    labels = [("大会に出る", False, True), ("フリー対戦", False, False), ("本日の相手", True, False), ("設定", False, False)]
    for i, (s, locked, hov) in enumerate(labels):
        b.append(button(985 + (i - 1.5) * 380, 925, s, w=320, hover=hov, locked=locked))
    b.append(hint("マウス：目線　ホイール：口　右ドラッグ：眉"))
    b.append(grain())
    return svg("".join(b))


def screen_story():
    b = [background(kotatsu=False), stage_frame(), lighting("spot")]
    b.append(f'<g filter="url(#dim)">{face(480, 520, 190, "kaoru", dict(gx=0.6, mouth=-0.3, brow=0.5, sweat=0.3), body=True)}</g>')
    b.append(face(1440, 520, 190, "takumi", dict(gx=-0.7, mouth=0.35, brow=-0.6), body=True))
    b.append(pc(f'<rect x="110" y="790" width="1700" height="240" fill="{KINARI}"/>', "Pu"))
    b.append(pc(f'<rect x="110" y="790" width="18" height="240" fill="{SHU}"/>', "Pxs"))
    for x in (140, 1780):
        b.append(pin(x, 812, 11))
    b.append(f'<g transform="rotate(-2 295 775)">' + pc(f'<rect x="150" y="742" width="290" height="66" fill="{SUMI}"/>', "Pu")
             + text(295, 788, "タクミ", 38, KINARI, weight=900) + "</g>")
    b.append(text(180, 892, "お前の目は、いつもジョーカーを見てる。", 50, anchor="start", weight=900))
    b.append(text(180, 966, "十年分の観察結果だ。", 50, anchor="start", weight=900))
    b.append(pc(f'<polygon points="1735,990 1765,990 1750,1010" fill="{SUMI}"/>', "Pxs"))
    b.append(ktv_logo())
    b.append(grain())
    return svg("".join(b))


def screen_defense():
    b = [background(kotatsu=False, banner=False)]
    b.append(face(1180, 375, 140, "takumi", dict(gx=-0.8, gy=-0.7, brow=-0.5, mouth=0.1), body=True))
    b.append(kotatsu_front())
    b.append(card(840, 905, "joker", rot=-6))
    b.append(card(1080, 905, "heart7", rot=6))
    b.append(arm(1090, 540, 852, 765, CHARS["takumi"]["skin"], CHARS["takumi"]["cloth"]))
    b.append(stage_frame())
    b.append(lighting("spot"))
    b.append(wipe(dict(gx=0.9, gy=-0.3, mouth=0.75, brow=0.25, sweat=0.7, blush=0.7, nostril=0, nervous=0.66)))
    b.append(telop(960, 120, "守", "ジョーカーを引かせろ", SHU))
    b.append(bubble(1410, 170, 1860, 330, ["…今、目が動いたな？"], tail_to=(1330, 375)))
    b.append(nameplate(1440, 560, "タクミ", laugh=0.35))
    b.append(score("第2試合　引かせた 1／引いた 0"))
    b.append(ktv_logo())
    b.append(hint())
    b.append(grain())
    return svg("".join(b))


def screen_attack():
    b = [background(kotatsu=False, banner=False)]
    b.append(face(1180, 360, 140, "tome", dict(gx=-0.3, gy=-0.5, mouth=0.25), body=True))
    b.append(kotatsu_front())
    b.append(card(1060, 572, "back", 150, 212, lifted=True))
    b.append(card(1300, 600, "back", 150, 212))
    b.append(card(960, 905, "heart7", rot=0))
    # カオルの手（紙の手を竹ひごで差し出す＝カーソル）
    b.append(f'<line x1="1110" y1="1090" x2="1080" y2="700" stroke="{BAMBOO}" stroke-width="10"/>')
    b.append(pc(f'<ellipse cx="1078" cy="690" rx="38" ry="44" fill="{CHARS["kaoru"]["skin"]}"/><rect x="1066" y="606" width="24" height="70" rx="12" fill="{CHARS["kaoru"]["skin"]}"/>', "Pm"))
    b.append(pc(f'<rect x="1040" y="722" width="76" height="40" fill="{CHARS["kaoru"]["cloth"]}"/>', "Pm"))
    b.append(stage_frame())
    b.append(lighting("spot"))
    b.append(cut_letters(1250, 440, "カチッ", tile=56, gap=4, bg=KINARI, fg=SUMI, size=40, seed=5))
    b.append(wipe(dict(gx=0.8, gy=0.3, mouth=-0.1, brow=0.6, nervous=0.2)))
    b.append(telop(960, 120, "攻", "安全なカードを引け", AI))
    b.append(bubble(1410, 170, 1860, 330, ["ゆっくりお選び。"], tail_to=(1330, 355)))
    b.append(nameplate(1440, 560, "トメばあちゃん"))
    b.append(score("第3試合　引かせた 2／引いた 1"))
    b.append(ktv_logo())
    b.append(hint("クリック：カードを引く"))
    b.append(grain())
    return svg("".join(b))


def screen_result():
    b = [background(kotatsu=True, banner=False), stage_frame(), lighting("spotTitle"), f'<rect width="1920" height="1080" fill="{SUMI}" opacity="0.35"/>']
    b.append(pc(f'<rect x="240" y="80" width="1440" height="820" fill="{PAPER}"/>', "P"))
    b.append(pc(f'<rect x="240" y="80" width="1440" height="18" fill="{SHU}"/>', "Pxs"))
    for (x, y) in ((262, 112), (1658, 112), (262, 878), (1658, 878)):
        b.append(pin(x, y, 12))
    b.append(f'<g transform="rotate(-8 390 225)">' + pc(f'<rect x="300" y="135" width="180" height="180" fill="{SHU}"/>', "Pu")
             + text(390, 275, "勝", 140, KINARI, family=MINCHO, weight=800) + "</g>")
    for i, (dx, dy) in enumerate(((-120, -60), (130, -70), (-110, 95), (120, 90), (0, -110), (150, 10))):  # 朱の紙吹雪（押した勢い）
        b.append(pc(f'<rect x="{390+dx}" y="{225+dy}" width="12" height="9" fill="{SHU}" transform="rotate({i*37} {390+dx} {225+dy})"/>', "Pxs"))
    b.append(text(540, 190, "対　トメばあちゃん（大会十二連覇）", 40, SUMI, anchor="start", family=MINCHO, weight=800))
    b.append(cut_letters(540, 262, "称号『何度もだました顔』", tile=62, gap=4, bg=SUMI, fg=KARASHI, size=42, seed=1))
    b.append(face(1530, 235, 90, "tome", dict(gx=0.2, gy=0.3, mouth=-0.7, brow=0.9, sweat=0.5), body=False))
    b.append(text(1530, 380, "参ったねぇ", 30, SUMI, family=MINCHO, weight=800))
    states = [dict(gx=0.9, mouth=0.8, brow=0.5, sweat=0.2), dict(gx=-0.9, mouth=-0.5, brow=-0.8, sweat=0.8, blush=0.7, nostril=1),
              dict(gx=0, gy=0.9, mouth=-1, brow=1, sweat=0.7, blush=0.4), dict(gx=0.2, mouth=0.1, brow=-0.2, nostril=1)]
    caps = ["一回目　JOKER", "二回目　JOKER", "三回目　JOKER", "四回目　♥7"]
    b.append(text(330, 395, "証拠写真", 30, SHU, anchor="start", family=MINCHO, weight=800))
    for i, (st, cap) in enumerate(zip(states, caps)):
        x = 330 + i * 250
        cid = uid("ph")
        b.append(f'<g transform="rotate({(-3, 2, -2, 3)[i]} {x+110} 530)">' + pc(f'<rect x="{x}" y="410" width="220" height="250" fill="#FFFFFF"/>', "Pm")
                 + f'<clipPath id="{cid}"><rect x="{x+12}" y="422" width="196" height="184"/></clipPath>'
                 f'<rect x="{x+12}" y="422" width="196" height="184" fill="{WIPE_BG}"/><g clip-path="url(#{cid})">{face(x+110, 515, 64, "kaoru", st, body=True)}</g>'
                 + text(x + 110, 642, cap, 24, weight=900) + tape(x + 75, 398, 70, 26, (-6, 4, -3, 7)[i]) + "</g>")
    b.append(f'<g filter="url(#torn)"><rect x="330" y="684" width="1260" height="196" fill="url(#rule)"/><rect x="330" y="684" width="1260" height="196" fill="#FFFDF2" opacity="0.35"/></g>')
    b.append(text(355, 728, "トメばあちゃんの手帳", 32, SHU, anchor="start", family=MINCHO, weight=800))
    memo = ["一回目：右で汗 → 左を引いた（外れ）", "二回目：左で鼻がふくらんだ → 右を引いた（外れ）", "三回目：勘 → 右を引いた（外れ）"]
    for i, m in enumerate(memo):
        b.append(text(370, 786 + i * 40, m, 28, SUMI, anchor="start", weight=900))
    for i, (s, hov) in enumerate([("次へ", True), ("もう一度", False), ("画像を保存", False), ("Xに投稿", False)]):
        b.append(button(985 + (i - 1.5) * 380, 985, s, w=320, hover=hov))
    b.append(grain())
    return svg("".join(b))


def render(name, content):
    sp, pp = os.path.join(OUT, name + ".svg"), os.path.join(OUT, name + ".png")
    with open(sp, "w", encoding="utf-8") as fp:
        fp.write(content)
    if os.path.exists(CHROME):
        subprocess.run([CHROME, "--headless=new", "--disable-gpu", "--hide-scrollbars", "--window-size=1920,1080",
                        f"--screenshot={pp}", "file://" + sp], check=True, capture_output=True)
    print("wrote", name)


if __name__ == "__main__":
    import sys
    screens = {"01_title": screen_title, "02_story": screen_story, "03_defense": screen_defense,
               "04_attack": screen_attack, "05_result": screen_result}
    for name, fn in screens.items():
        if len(sys.argv) > 1 and not any(a in name for a in sys.argv[1:]):
            continue
        render(name, fn())

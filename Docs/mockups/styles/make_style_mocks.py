# -*- coding: utf-8 -*-
"""絵のタッチ比較モック（5案）。同一構図：攻めフェーズ、タクミが2枚持ちで焦っている。
出力: A_ukiyoe / B_clay / C_ps1 / D_kirie / E_cartoon (.svg/.png)"""
import os, subprocess, base64
from PIL import Image

HERE = os.path.dirname(os.path.abspath(__file__))
CHROME = "/Applications/Google Chrome.app/Contents/MacOS/Google Chrome"
MIN = "'Shippori Mincho B1','Hiragino Mincho ProN',serif"
GO = "'Zen Kaku Gothic New','Hiragino Sans',sans-serif"
HV = "'Dela Gothic One','Hiragino Sans',sans-serif"
W, H = 1920, 1080


def svg(body, w=W, h=H, defs=""):
    return (f'<svg xmlns="http://www.w3.org/2000/svg" width="{w}" height="{h}" viewBox="0 0 {w} {h}">'
            f'<defs>{defs}</defs>{body}</svg>')


def render(name, content, w=W, h=H):
    sp = os.path.join(HERE, name + ".svg"); pp = os.path.join(HERE, name + ".png")
    open(sp, "w", encoding="utf-8").write(content)
    subprocess.run([CHROME, "--headless=new", "--disable-gpu", "--hide-scrollbars",
                    f"--window-size={w},{h}", f"--screenshot={pp}", "file://" + sp],
                   check=True, capture_output=True)
    return pp


def label(tag, title, sub, dark=False):
    fg, bg = ("#F3E9D2", "#1E1B18") if not dark else ("#1E1B18", "#F3E9D2")
    return (f'<g><rect x="0" y="975" width="620" height="105" fill="{bg}" opacity="0.92"/>'
            f'<text x="28" y="1032" font-family="{HV}" font-size="44" fill="{fg}">{tag}</text>'
            f'<text x="90" y="1020" font-family="{GO}" font-weight="900" font-size="30" fill="{fg}">{title}</text>'
            f'<text x="90" y="1058" font-family="{GO}" font-size="22" fill="{fg}" opacity="0.8">{sub}</text></g>')


# ---------------------------------------------------------------- A 浮世絵 大首絵
def style_a():
    INK = "#22190F"
    defs = f'''
<filter id="washi" x="0" y="0" width="100%" height="100%">
  <feTurbulence type="fractalNoise" baseFrequency="0.9" numOctaves="3" seed="7"/>
  <feColorMatrix values="0 0 0 0 0.35  0 0 0 0 0.25  0 0 0 0 0.12  0 0 0 0.16 0"/></filter>
<filter id="fiber"><feTurbulence type="fractalNoise" baseFrequency="0.004 0.08" numOctaves="2" seed="3"/>
  <feColorMatrix values="0 0 0 0 0.4  0 0 0 0 0.3  0 0 0 0 0.15  0 0 0 0.10 0"/></filter>
<linearGradient id="bokashi" x1="0" y1="0" x2="0" y2="1">
  <stop offset="0" stop-color="#1F3557"/><stop offset="0.28" stop-color="#1F3557" stop-opacity="0"/></linearGradient>
<radialGradient id="beni"><stop offset="0" stop-color="#D2462F" stop-opacity="0.45"/><stop offset="1" stop-color="#D2462F" stop-opacity="0"/></radialGradient>
<pattern id="shima" width="34" height="34" patternUnits="userSpaceOnUse" patternTransform="rotate(8)">
  <rect width="34" height="34" fill="#1F3557"/><rect x="0" width="7" height="34" fill="#E9DDC0"/><rect x="14" width="3" height="34" fill="#E9DDC0"/></pattern>
<pattern id="asa" width="40" height="40" patternUnits="userSpaceOnUse">
  <rect width="40" height="40" fill="#8E2A1E"/>
  <path d="M0 0L20 20L40 0M0 40L20 20L40 40M20 0V40M0 20H40" stroke="#E0B232" stroke-width="1.6" fill="none"/></pattern>
'''
    o = 'fill="none" stroke="%s" stroke-linecap="round" stroke-linejoin="round"' % INK
    # 版ずれ：色面を(+6,+4)にずらし、墨線は正位置
    off = 'transform="translate(6,4)"'
    b = []
    b.append('<rect width="1920" height="1080" fill="#E9D8B0"/>')
    b.append('<rect width="1920" height="1080" fill="url(#bokashi)"/>')
    # 霞
    for y, x0, x1 in [(150, -40, 760), (210, 1250, 1960), (950, -40, 1960)]:
        b.append(f'<path d="M{x0} {y}H{x1}a40 40 0 0 1 0 80H{x0}z" fill="#F4E9CC" stroke="{INK}" stroke-width="3"/>')
    # 雲母摺り風の金粉
    for i in range(70):
        x = (i * 271) % 1900; y = (i * 137) % 260 + 10
        b.append(f'<circle cx="{x}" cy="{y}" r="{1.5 + (i % 3)}" fill="#C9A24A" opacity="0.6"/>')
    # 胴（縞の半纏）
    body_d = "M520 1080C540 900 640 790 800 760L960 830L1120 760C1280 790 1380 900 1400 1080Z"
    b.append(f'<path d="{body_d}" fill="url(#shima)" {off}/><path d="{body_d}" {o} stroke-width="5"/>')
    coll = "M800 760L960 1000L1120 760L1070 750L960 900L850 750Z"
    b.append(f'<path d="{coll}" fill="#1E1B18" {off}/><path d="{coll}" {o} stroke-width="4"/>')
    b.append(f'<path d="M850 750L960 900L1070 750L1040 745L960 850L880 745Z" fill="#D2462F" {off}/>')
    # 首
    b.append(f'<path d="M890 650V770Q960 800 1030 770V650Z" fill="#F4EAD5" {off}/><path d="M890 650V770M1030 650V770" {o} stroke-width="4"/>')
    # 顔：細面、顎すぼまり
    face = "M800 420C795 250 870 170 960 170C1050 170 1125 250 1120 420C1116 560 1050 690 960 700C870 690 804 560 800 420Z"
    b.append(f'<path d="{face}" fill="#F6EEDC" {off}/>')
    b.append('<ellipse cx="868" cy="520" rx="60" ry="40" fill="url(#beni)"/><ellipse cx="1052" cy="520" rx="60" ry="40" fill="url(#beni)"/>')
    b.append(f'<path d="{face}" {o} stroke-width="5"/>')
    # 耳
    for s in (-1, 1):
        x = 960 + s * 160
        b.append(f'<path d="M{x} 380q{s*38} -10 {s*34} 50q-4 50 {-s*30} 60" fill="#F6EEDC" stroke="{INK}" stroke-width="4"/>')
    # 髪（オールバック＋毛割）
    hair = "M790 400C770 230 850 120 960 118C1080 116 1160 220 1130 400C1110 300 1060 230 960 232C880 236 830 290 790 400Z"
    b.append(f'<path d="{hair}" fill="#16120E" {off}/><path d="{hair}" {o} stroke-width="4"/>')
    for i in range(26):
        x = 815 + i * 12
        b.append(f'<path d="M{x} {330 - abs(i-13)*4}Q{x+10} 200 {960 + (x-960)*0.4} 132" stroke="#5A4A3A" stroke-width="1.6" fill="none"/>')
    # 隈取り風の朱線（見得）
    b.append(f'<path d="M842 352Q880 300 930 345" stroke="#C8342A" stroke-width="7" fill="none" stroke-linecap="round"/>')
    b.append(f'<path d="M1078 352Q1040 300 990 345" stroke="#C8342A" stroke-width="7" fill="none" stroke-linecap="round"/>')
    # 眉：困り眉（内側が上がる）太筆
    b.append(f'<path d="M838 338Q880 330 932 296L936 306Q886 348 840 350Z" fill="{INK}"/>')
    b.append(f'<path d="M1082 338Q1040 330 988 296L984 306Q1034 348 1080 350Z" fill="{INK}"/>')
    # 目：切れ長＋寄り目（左のカードを見る）
    for cx, px in [(885, 868), (1035, 1012)]:
        b.append(f'<path d="M{cx-48} 405Q{cx} 372 {cx+48} 398Q{cx} 418 {cx-48} 405Z" fill="#FFFDF5" stroke="{INK}" stroke-width="3"/>')
        b.append(f'<circle cx="{px}" cy="398" r="9" fill="{INK}"/>')
        b.append(f'<path d="M{cx-52} 404Q{cx} 364 {cx+52} 396" {o} stroke-width="7"/>')
    # 鼻（鉤鼻、小鼻が膨らむ）
    b.append(f'<path d="M965 420Q955 500 985 520Q970 538 946 528" {o} stroke-width="4"/>')
    b.append(f'<path d="M930 528q-8 -14 8 -16M992 528q8 -14 -8 -16" {o} stroke-width="3.5"/>')
    # 口：への字、紅
    b.append(f'<path d="M905 600Q960 570 1015 600" {o} stroke-width="6"/>')
    b.append(f'<path d="M935 594Q960 584 985 594Q960 606 935 594Z" fill="#C8342A"/>')
    # 汗：浮世絵の雨線＋大粒
    for i in range(18):
        x = 1130 + i * 22
        b.append(f'<line x1="{x}" y1="{180 + (i%4)*30}" x2="{x-60}" y2="{520 + (i%3)*40}" stroke="{INK}" stroke-width="1.3" opacity="0.7"/>')
    for x, y, s in [(1110, 300, 1.2), (812, 330, 1.0), (1128, 460, 0.8)]:
        b.append(f'<path transform="translate({x},{y}) scale({s})" d="M0 -40C14 -10 22 6 22 18A22 22 0 0 1 -22 18C-22 6 -14 -10 0 -40Z" fill="#BFD4DE" stroke="{INK}" stroke-width="3.5"/>')
    # 手と札
    for cx, rot, j in [(800, -10, 0), (1120, 10, 1)]:
        b.append(f'<g transform="rotate({rot} {cx} 860)">'
                 f'<rect x="{cx-95}" y="720" width="190" height="270" rx="10" fill="url(#asa)" {off}/>'
                 f'<rect x="{cx-95}" y="720" width="190" height="270" rx="10" {o} stroke-width="5"/>'
                 f'<rect x="{cx-70}" y="745" width="140" height="220" fill="none" stroke="#E0B232" stroke-width="3"/>'
                 f'<circle cx="{cx}" cy="855" r="40" fill="#F4E9CC" stroke="{INK}" stroke-width="3"/>'
                 f'<text x="{cx}" y="872" text-anchor="middle" font-family="{MIN}" font-weight="800" font-size="48" fill="{INK}">顔</text></g>')
        b.append(f'<path d="M{cx-60} 1000Q{cx-70} 950 {cx-40} 930L{cx+50} 930Q{cx+70} 960 {cx+60} 1000Z" fill="#F6EEDC" stroke="{INK}" stroke-width="4"/>')
    # プレイヤーの指（左札へ）
    b.append(f'<path d="M230 1080L470 850L560 930L400 1080Z" fill="url(#shima)" stroke="{INK}" stroke-width="5"/>')
    b.append(f'<path d="M470 850Q500 800 560 790L650 760Q672 756 668 776L600 806Q640 820 610 880L560 930Z" fill="#F6EEDC" stroke="{INK}" stroke-width="5"/>')
    b.append(f'<path d="M580 800Q600 830 585 860" {o} stroke-width="3"/>')
    # 短冊（役者名）
    b.append(f'<rect x="1560" y="90" width="130" height="470" fill="#E0B232" stroke="{INK}" stroke-width="4"/>'
             f'<rect x="1572" y="102" width="106" height="446" fill="none" stroke="#C8342A" stroke-width="3"/>'
             f'<text x="1625" y="150" font-family="{MIN}" font-weight="800" font-size="62" fill="{INK}" style="writing-mode:vertical-rl">見得切りの巧</text>')
    b.append(f'<rect x="1700" y="90" width="90" height="270" fill="#F4E9CC" stroke="{INK}" stroke-width="4"/>'
             f'<text x="1745" y="130" font-family="{MIN}" font-weight="800" font-size="38" fill="{INK}" style="writing-mode:vertical-rl">幼馴染 タクミ</text>')
    # 題箋＋落款
    b.append(f'<rect x="120" y="70" width="110" height="330" fill="#F4E9CC" stroke="{INK}" stroke-width="4"/>'
             f'<text x="175" y="110" font-family="{MIN}" font-weight="800" font-size="50" fill="{INK}" style="writing-mode:vertical-rl">顔出婆抜</text>'
             f'<rect x="130" y="420" width="90" height="90" fill="#C8342A"/>'
             f'<text x="175" y="488" text-anchor="middle" font-family="{MIN}" font-weight="800" font-size="64" fill="#F4E9CC">攻</text>')
    b.append('<rect width="1920" height="1080" filter="url(#washi)"/><rect width="1920" height="1080" filter="url(#fiber)"/>')
    b.append(label("A", "浮世絵・大首絵", "見得＝顔芸／版ずれ・和紙・ぼかし摺り"))
    return render("A_ukiyoe", svg("".join(b), defs=defs))


# ---------------------------------------------------------------- B クレイアニメ
def style_b():
    def clay(id_, seed, disp=5, ss=7):
        return f'''
<filter id="{id_}" x="-10%" y="-10%" width="120%" height="120%">
  <feTurbulence type="fractalNoise" baseFrequency="0.02" numOctaves="2" seed="{seed}" result="n"/>
  <feDisplacementMap in="SourceGraphic" in2="n" scale="{disp}" xChannelSelector="R" yChannelSelector="G" result="d"/>
  <feGaussianBlur in="d" stdDeviation="9" result="ba"/>
  <feColorMatrix in="ba" type="matrix" values="0 0 0 0 0 0 0 0 0 0 0 0 0 0 0 0 0 0 1 0" result="bah"/>
  <feTurbulence type="turbulence" baseFrequency="0.09 0.03" numOctaves="2" seed="{seed+5}" result="fp"/>
  <feColorMatrix in="fp" type="matrix" values="0 0 0 0 0 0 0 0 0 0 0 0 0 0 0 0 0 0 0.12 0" result="fpa"/>
  <feComposite in="bah" in2="fpa" operator="arithmetic" k2="1" k3="1" result="h"/>
  <feDiffuseLighting in="h" surfaceScale="{ss}" diffuseConstant="1.25" lighting-color="#FFF4E2" result="diff">
    <feDistantLight azimuth="235" elevation="55"/></feDiffuseLighting>
  <feSpecularLighting in="h" surfaceScale="{ss}" specularConstant="0.45" specularExponent="16" lighting-color="#FFFFFF" result="spec">
    <feDistantLight azimuth="235" elevation="50"/></feSpecularLighting>
  <feComposite in="d" in2="diff" operator="arithmetic" k1="1" result="lit"/>
  <feComposite in="lit" in2="d" operator="in" result="lit2"/>
  <feComposite in="spec" in2="d" operator="in" result="spec2"/>
  <feMerge><feMergeNode in="lit2"/><feMergeNode in="spec2"/></feMerge>
</filter>'''
    defs = "".join(clay(f"c{i}", i * 3 + 1) for i in range(12))
    defs += '''
<filter id="dof"><feGaussianBlur stdDeviation="7"/></filter>
<filter id="soft"><feGaussianBlur stdDeviation="18"/></filter>
<radialGradient id="warm" cx="0.5" cy="0.35" r="0.75"><stop offset="0" stop-color="#FFE2A8" stop-opacity="0.25"/>
  <stop offset="0.6" stop-color="#000" stop-opacity="0"/><stop offset="1" stop-color="#1A0F08" stop-opacity="0.75"/></radialGradient>
<radialGradient id="drop" cx="0.35" cy="0.3" r="0.8"><stop offset="0" stop-color="#FFFFFF" stop-opacity="0.95"/>
  <stop offset="0.25" stop-color="#CFE7F0" stop-opacity="0.7"/><stop offset="1" stop-color="#7FB3C8" stop-opacity="0.55"/></radialGradient>
'''
    b = []
    # ミニチュアセット（背景はボケ）
    bg = ['<rect width="1920" height="1080" fill="#6B4A32"/>']
    for i in range(14):
        bg.append(f'<rect x="{i*140}" y="0" width="136" height="760" fill="{["#7A5638","#6E4C31","#82603F"][i%3]}"/>')
    bg.append('<rect x="1250" y="120" width="420" height="380" fill="#F2E3C2"/>')
    for i in range(1, 4):
        bg.append(f'<rect x="{1250 + i*105 - 4}" y="120" width="8" height="380" fill="#5A3D27"/>')
    bg.append('<rect x="1250" y="306" width="420" height="8" fill="#5A3D27"/>')
    bg.append('<rect x="260" y="150" width="200" height="260" fill="#EDE3D0"/><rect x="260" y="150" width="200" height="70" fill="#C8342A"/>')
    bg.append('<rect x="0" y="740" width="1920" height="340" fill="#9C8452"/>')
    b.append(f'<g filter="url(#dof)">{"".join(bg)}</g>')
    # 影（壁に落ちる）
    b.append('<ellipse cx="1010" cy="560" rx="330" ry="380" fill="#2A1A10" opacity="0.35" filter="url(#soft)"/>')
    # 胴：芥子色セーター
    b.append('<path d="M560 1080C570 880 680 770 960 760C1240 770 1350 880 1360 1080Z" fill="#C99A3A" filter="url(#c0)"/>')
    for i in range(9):
        x = 640 + i * 80
        b.append(f'<path d="M{x} 860v220" stroke="#A97E2B" stroke-width="9" stroke-linecap="round" filter="url(#c1)"/>')
    b.append('<path d="M860 770Q960 840 1060 770L1040 760Q960 800 880 760Z" fill="#EDE6D6" filter="url(#c2)"/>')
    # 首・頭
    b.append('<rect x="890" y="620" width="140" height="160" rx="50" fill="#E3A67F" filter="url(#c3)"/>')
    b.append('<ellipse cx="960" cy="430" rx="200" ry="235" fill="#E8B48C" filter="url(#c4)"/>')
    b.append('<ellipse cx="760" cy="440" rx="34" ry="54" fill="#E3A67F" filter="url(#c5)"/><ellipse cx="1160" cy="440" rx="34" ry="54" fill="#E3A67F" filter="url(#c5)"/>')
    # 髪：オールバックの塊
    b.append('<path d="M760 380C740 220 840 150 960 150C1090 150 1185 230 1160 380C1130 290 1050 240 990 236L960 262L930 236C870 240 790 290 760 380Z" fill="#3B2A22" filter="url(#c6)"/>')
    for i in range(7):
        x = 840 + i * 40
        b.append(f'<path d="M{x} {262 - abs(x-960)*0.15}Q{960 + (x-960)*1.1} 200 {960 + (x-960)*0.6} 160" stroke="#2A1D17" stroke-width="5" fill="none" stroke-linecap="round"/>')
    # 頬
    b.append('<ellipse cx="840" cy="530" rx="52" ry="28" fill="#E77D6E" filter="url(#c7)"/><ellipse cx="1080" cy="530" rx="52" ry="28" fill="#E77D6E" filter="url(#c7)"/>')
    # 目：白玉＋黒ビーズ（左を見る）
    for cx in (880, 1040):
        b.append(f'<ellipse cx="{cx}" cy="420" rx="56" ry="62" fill="#F4EFE4" filter="url(#c8)"/>')
        b.append(f'<circle cx="{cx-26}" cy="440" r="22" fill="#1A1410" filter="url(#c9)"/>')
        b.append(f'<circle cx="{cx-33}" cy="436" r="6" fill="#FFFFFF" opacity="0.9"/>')
        b.append(f'<path d="M{cx-60} 418Q{cx} 340 {cx+60} 418Q{cx} 392 {cx-60} 418Z" fill="#D99E78" filter="url(#c3)"/>')
    # 眉：ソーセージ（困り）
    b.append('<path d="M820 352Q860 330 920 316" stroke="#3B2A22" stroke-width="30" stroke-linecap="round" fill="none" filter="url(#c10)"/>')
    b.append('<path d="M1100 352Q1060 330 1000 316" stroke="#3B2A22" stroke-width="30" stroke-linecap="round" fill="none" filter="url(#c10)"/>')
    # 鼻
    b.append('<ellipse cx="960" cy="505" rx="36" ry="30" fill="#E3A274" filter="url(#c11)"/>')
    b.append('<ellipse cx="946" cy="516" rx="7" ry="5" fill="#5A2E22"/><ellipse cx="974" cy="516" rx="7" ry="5" fill="#5A2E22"/>')
    # 口：凹ませた波線
    b.append('<path d="M890 600Q915 585 940 600T990 600T1035 598" stroke="#6A2E28" stroke-width="13" stroke-linecap="round" fill="none" filter="url(#c2)"/>')
    # 汗：ツヤのある粒（フィルタ無し＝透明感）
    for x, y, s in [(1110, 300, 1.4), (800, 320, 1.0), (1150, 470, 0.9), (1080, 610, 0.7)]:
        b.append(f'<path transform="translate({x},{y}) scale({s})" d="M0 -40C14 -10 22 6 22 18A22 22 0 0 1 -22 18C-22 6 -14 -10 0 -40Z" fill="url(#drop)"/>')
    # 手と札（厚紙）
    for cx, rot in [(790, -9), (1130, 9)]:
        b.append(f'<g transform="rotate({rot} {cx} 860)"><rect x="{cx-92}" y="720" width="184" height="260" rx="14" fill="#2F4A6B" filter="url(#c1)"/>'
                 f'<rect x="{cx-68}" y="746" width="136" height="208" rx="8" fill="none" stroke="#E7D7A8" stroke-width="10" filter="url(#c3)"/>'
                 f'<text x="{cx}" y="880" text-anchor="middle" font-family="{HV}" font-size="70" fill="#E7D7A8">顔</text></g>')
        b.append(f'<ellipse cx="{cx}" cy="985" rx="80" ry="55" fill="#E8B48C" filter="url(#c4)"/>')
    # プレイヤーの手
    b.append('<path d="M300 1120L540 820L600 870L400 1140Z" fill="#5E7A8C" filter="url(#c5)"/>')
    b.append('<ellipse cx="575" cy="820" rx="70" ry="55" fill="#E8B48C" filter="url(#c6)"/>')
    b.append('<rect x="590" y="752" width="100" height="36" rx="18" fill="#E8B48C" transform="rotate(-28 640 770)" filter="url(#c7)"/>')
    # 段ボール札
    b.append('<g transform="rotate(-4 260 150)"><rect x="90" y="70" width="380" height="150" rx="6" fill="#C89A64" filter="url(#c7)"/>'
             f'<text x="280" y="140" text-anchor="middle" font-family="{HV}" font-size="52" fill="#3B2A22">攻めの番</text>'
             f'<text x="280" y="192" text-anchor="middle" font-family="{GO}" font-weight="900" font-size="28" fill="#3B2A22">タクミ（24）幼なじみ</text></g>')
    b.append('<rect width="1920" height="1080" fill="url(#warm)"/>')
    b.append(label("B", "クレイアニメ（コマ撮り）", "粘土の凹凸・指紋／12fpsで動かす"))
    return render("B_clay", svg("".join(b), defs=defs))


# ---------------------------------------------------------------- C 初代プレステ風ローポリ
def style_c():
    w, h = 480, 270
    b = []
    defs = '''<linearGradient id="wall" x1="0" y1="0" x2="0" y2="1"><stop offset="0" stop-color="#3E5450"/><stop offset="1" stop-color="#1B2523"/></linearGradient>
<linearGradient id="fog" x1="0" y1="0" x2="0" y2="1"><stop offset="0" stop-color="#0A1210" stop-opacity="0.0"/><stop offset="1" stop-color="#0A1210" stop-opacity="0.55"/></linearGradient>
<linearGradient id="win" x1="0" y1="0" x2="0" y2="1"><stop offset="0" stop-color="#2A3C8C"/><stop offset="1" stop-color="#0C1440"/></linearGradient>'''
    b.append('<rect width="480" height="270" fill="url(#wall)"/>')
    # 蛍光灯
    b.append('<polygon points="170,0 310,0 296,12 184,12" fill="#E8FFF2"/><polygon points="120,0 360,0 330,30 150,30" fill="#CFF5DE" opacity="0.15"/>')
    # 畳（遠近）
    b.append('<polygon points="0,190 480,190 480,270 0,270" fill="#6E7A3E"/>')
    for x in range(-200, 700, 70):
        b.append(f'<line x1="{240 + (x-240)*0.35}" y1="190" x2="{x}" y2="270" stroke="#4E5A2A" stroke-width="1"/>')
    b.append('<polygon points="0,205 480,205 480,207 0,207" fill="#4E5A2A"/>')
    # 胴（ポロシャツ、面ごとに陰影）
    tris = [("150,270 190,175 240,185", "#4A4E5A"), ("240,185 290,175 330,270", "#3A3E48"),
            ("150,270 240,185 240,270", "#555A66"), ("240,185 240,270 330,270", "#444852"),
            ("190,175 220,168 240,185", "#5E6370"), ("260,168 290,175 240,185", "#4C505C")]
    for p, c in tris:
        b.append(f'<polygon points="{p}" fill="{c}"/>')
    b.append('<polygon points="222,170 258,170 240,192" fill="#D9D2C4"/>')
    # 首
    b.append('<polygon points="226,140 254,140 258,172 222,172" fill="#B88A68"/>')
    # 頭（ファン状の三角形）
    C = (240, 102)
    ring = [(240, 52), (268, 58), (284, 80), (286, 108), (276, 132), (258, 148), (240, 152), (222, 148), (204, 132), (194, 108), (196, 80), (212, 58)]
    shades = ["#E2B392", "#D6A684", "#C99877", "#BE8D6E", "#B28265", "#A97A5F", "#B08164", "#BC8C6C", "#C89878", "#D3A383", "#DCAE8D", "#E4B696"]
    for i in range(12):
        a, bb = ring[i], ring[(i + 1) % 12]
        b.append(f'<polygon points="{C[0]},{C[1]} {a[0]},{a[1]} {bb[0]},{bb[1]}" fill="{shades[i]}"/>')
    # 髪（角ばった塊）
    b.append('<polygon points="194,82 198,58 218,44 240,40 264,44 284,58 288,82 276,70 240,62 206,70" fill="#1F1A18"/>')
    b.append('<polygon points="218,44 240,40 264,44 252,52 228,52" fill="#3A322E"/>')
    # 耳
    b.append('<polygon points="194,96 186,102 188,118 196,120" fill="#A87B5E"/><polygon points="286,96 294,102 292,118 284,120" fill="#A87B5E"/>')
    # 顔テクスチャ（大きな目・小さい瞳が左へ）
    for cx in (224, 256):
        b.append(f'<polygon points="{cx-11},96 {cx+11},94 {cx+12},104 {cx-12},106" fill="#F4F4EC"/>')
        b.append(f'<rect x="{cx-9}" y="97" width="4" height="5" fill="#101010"/>')
    b.append('<polygon points="210,86 236,80 237,84 212,90" fill="#2A201C"/><polygon points="270,86 244,80 243,84 268,90" fill="#2A201C"/>')
    b.append('<polygon points="236,108 244,108 246,122 234,122" fill="#C08F70"/>')
    b.append('<polygon points="228,134 252,133 250,138 230,139" fill="#6A2E2A"/>')
    b.append('<polygon points="210,116 220,116 218,120 208,120" fill="#D46A60"/><polygon points="260,116 270,116 272,120 262,120" fill="#D46A60"/>')
    # 汗（三角ポリゴン）
    for x, y in [(280, 74), (200, 78), (284, 120)]:
        b.append(f'<polygon points="{x},{y} {x+5},{y+10} {x},{y+14} {x-5},{y+10}" fill="#9FD8F0"/><polygon points="{x},{y} {x+5},{y+10} {x},{y+8}" fill="#E8FAFF"/>')
    # こたつ（台＋布団）
    b.append('<polygon points="60,215 420,215 440,232 40,232" fill="#8A5A34"/><polygon points="40,232 440,232 440,238 40,238" fill="#5E3C22"/>')
    b.append('<polygon points="30,238 450,238 470,270 10,270" fill="#A8342C"/>')
    for x in range(40, 460, 60):
        b.append(f'<polygon points="{x},238 {x+30},238 {x+22},270 {x-8},270" fill="#8E2A24"/>')
    # カード（遠近の四角形）
    b.append('<polygon points="176,168 214,162 220,214 180,220" fill="#E9E4D6"/><polygon points="181,173 209,168 214,209 185,214" fill="#2D4E8E"/>')
    b.append('<polygon points="266,162 304,168 300,220 260,214" fill="#E9E4D6"/><polygon points="271,168 299,173 295,214 266,209" fill="#2D4E8E"/>')
    b.append('<polygon points="180,212 214,208 216,224 182,226" fill="#C99877"/><polygon points="264,208 300,212 298,226 262,224" fill="#C99877"/>')
    # プレイヤーの手
    b.append('<polygon points="70,270 110,270 182,200 172,192" fill="#D6A684"/><polygon points="172,192 182,200 196,188 190,182" fill="#E2B392"/>')
    b.append('<rect width="480" height="270" fill="url(#fog)"/>')
    # UIウィンドウ
    b.append('<rect x="14" y="10" width="44" height="30" fill="url(#win)" stroke="#E8E8F0" stroke-width="2"/>'
             f'<text x="36" y="32" text-anchor="middle" font-family="{GO}" font-weight="900" font-size="18" fill="#FFFFFF">攻</text>')
    b.append('<rect x="300" y="12" width="166" height="40" fill="url(#win)" stroke="#E8E8F0" stroke-width="2"/>'
             f'<text x="310" y="29" font-family="{GO}" font-weight="900" font-size="11" fill="#FFE070">TAKUMI</text>'
             f'<text x="310" y="45" font-family="{GO}" font-weight="900" font-size="11" fill="#FFFFFF">冷静さ ■■■□□□</text>')
    big = render("C_ps1_raw", svg("".join(b), w, h, defs), w, h)
    # 量子化＋ディザ＋最近傍拡大
    im = Image.open(big).convert("RGB").resize((w, h))
    bayer = [[0, 8, 2, 10], [12, 4, 14, 6], [3, 11, 1, 9], [15, 7, 13, 5]]
    px = im.load()
    for y in range(h):
        for x in range(w):
            r, g, bl = px[x, y]
            t = (bayer[y % 4][x % 4] - 7.5) * 1.1
            px[x, y] = tuple(max(0, min(255, (int(v + t) >> 3) << 3)) for v in (r, g, bl))
    im = im.resize((W, H), Image.NEAREST)
    up = os.path.join(HERE, "C_ps1_lowres.png"); im.save(up)
    data = base64.b64encode(open(up, "rb").read()).decode()
    body = (f'<image href="data:image/png;base64,{data}" width="1920" height="1080" style="image-rendering:pixelated"/>'
            '<rect x="0" y="0" width="1920" height="1080" fill="none"/>'
            + "".join(f'<rect x="0" y="{y}" width="1920" height="2" fill="#000" opacity="0.12"/>' for y in range(0, 1080, 4))
            + label("C", "初代プレステ風ローポリ", "粗いポリゴン・ディザ・頂点の震え"))
    for f in ("C_ps1_raw.png", "C_ps1_raw.svg"):
        os.remove(os.path.join(HERE, f))
    p = render("C_ps1", svg(body))
    os.remove(up)
    return p


# ---------------------------------------------------------------- D 切り絵・紙人形劇
def style_d():
    defs = '''
<filter id="paper" x="-15%" y="-15%" width="130%" height="130%">
  <feTurbulence type="fractalNoise" baseFrequency="0.06" numOctaves="2" seed="4" result="n"/>
  <feDisplacementMap in="SourceGraphic" in2="n" scale="5" result="cut"/>
  <feMorphology in="cut" operator="dilate" radius="5" result="dil"/>
  <feDisplacementMap in="dil" in2="n" scale="9" result="edge0"/>
  <feFlood flood-color="#FBF6EA"/><feComposite in2="edge0" operator="in" result="edge"/>
  <feGaussianBlur in="edge0" stdDeviation="5" result="sb"/><feOffset in="sb" dx="12" dy="16" result="so"/>
  <feFlood flood-color="#1E1208" flood-opacity="0.45"/><feComposite in2="so" operator="in" result="shadow"/>
  <feTurbulence type="fractalNoise" baseFrequency="0.7" numOctaves="2" seed="9" result="g"/>
  <feColorMatrix in="g" values="0 0 0 0 0  0 0 0 0 0  0 0 0 0 0  0 0 0 0.18 0" result="ga"/>
  <feComposite in="ga" in2="cut" operator="in" result="grain"/>
  <feMerge><feMergeNode in="shadow"/><feMergeNode in="edge"/><feMergeNode in="cut"/><feMergeNode in="grain"/></feMerge>
</filter>
<filter id="paperflat" x="-10%" y="-10%" width="120%" height="120%">
  <feTurbulence type="fractalNoise" baseFrequency="0.06" numOctaves="2" seed="11" result="n"/>
  <feDisplacementMap in="SourceGraphic" in2="n" scale="5" result="cut"/>
  <feGaussianBlur in="SourceAlpha" stdDeviation="2" result="sb"/><feOffset in="sb" dx="3" dy="4" result="so"/>
  <feFlood flood-color="#000" flood-opacity="0.35"/><feComposite in2="so" operator="in" result="shadow"/>
  <feMerge><feMergeNode in="shadow"/><feMergeNode in="cut"/></feMerge>
</filter>
<pattern id="corr" width="16" height="16" patternUnits="userSpaceOnUse"><rect width="16" height="16" fill="#B5864F"/><rect width="7" height="16" fill="#A97B47"/></pattern>
<radialGradient id="spot" cx="0.5" cy="0.42" r="0.6"><stop offset="0" stop-color="#FFF1C9" stop-opacity="0.35"/><stop offset="0.55" stop-color="#000" stop-opacity="0"/><stop offset="1" stop-color="#000" stop-opacity="0.6"/></radialGradient>
<pattern id="kasuri" width="60" height="60" patternUnits="userSpaceOnUse"><rect width="60" height="60" fill="#25406A"/>
  <path d="M10 10h14M36 40h14M30 18v10M8 46v8" stroke="#D9CFB6" stroke-width="5"/></pattern>
'''
    pin = lambda x, y: (f'<circle cx="{x}" cy="{y}" r="15" fill="#C9A24A" stroke="#7A5E22" stroke-width="3"/>'
                        f'<path d="M{x-7} {y}h14" stroke="#7A5E22" stroke-width="3"/>')
    b = ['<rect width="1920" height="1080" fill="url(#corr)"/>']
    # 舞台枠とフェルト幕
    b.append('<path d="M0 0H330V1080H0Z" fill="#7A1E1A"/><path d="M1590 0H1920V1080H1590Z" fill="#7A1E1A"/>')
    for i in range(6):
        b.append(f'<path d="M{20+i*52} 0V1080" stroke="#5E1512" stroke-width="10"/><path d="M{1610+i*52} 0V1080" stroke="#5E1512" stroke-width="10"/>')
    b.append('<path d="M0 0H1920V90' + "".join(f"Q{1920 - i*120 - 60} 170 {1920 - (i+1)*120} 90" for i in range(16)) + 'Z" fill="#8E2620"/>')
    # 遠景の紙（障子・時計）
    b.append('<g filter="url(#paperflat)"><rect x="1240" y="200" width="300" height="340" fill="#EFE4C8"/>'
             '<path d="M1340 200V540M1440 200V540M1240 320H1540M1240 430H1540" stroke="#7A5A36" stroke-width="8"/>'
             '<circle cx="520" cy="560" r="85" fill="#EFE4C8"/><path d="M520 560V505M520 560L565 580" stroke="#1E1B18" stroke-width="9"/></g>')
    # 人形の棒
    b.append('<rect x="945" y="880" width="30" height="260" fill="#C9A26B" stroke="#7A5E3A" stroke-width="3"/>')
    # 胴
    b.append('<g filter="url(#paper)"><path d="M610 1000C620 860 700 770 960 760C1220 770 1300 860 1310 1000Z" fill="url(#kasuri)"/></g>')
    b.append('<g filter="url(#paper)"><path d="M870 770L960 900L1050 770Z" fill="#EFE4C8"/></g>')
    # 腕（関節ピン）
    for s in (-1, 1):
        sx = 960 + s * 280
        b.append(f'<g filter="url(#paper)"><path d="M{sx} 820L{sx + s*60} 940L{sx + s*20} 960L{sx - s*40} 840Z" fill="#25406A"/></g>')
        b.append(pin(sx, 830))
    # 首・顔
    b.append('<g filter="url(#paper)"><rect x="905" y="640" width="110" height="140" fill="#E8C29A"/></g>')
    b.append('<g filter="url(#paper)"><path d="M790 430C790 260 870 190 960 190C1050 190 1130 260 1130 430C1130 590 1050 690 960 690C870 690 790 590 790 430Z" fill="#E8C29A"/></g>')
    b.append('<g filter="url(#paper)"><path d="M780 400C760 230 850 150 960 150C1080 150 1160 230 1140 400C1100 300 1050 270 960 270C870 270 820 300 780 400Z" fill="#1E1B18"/></g>')
    # 顔パーツ（別の紙片・少し回転）
    b.append('<g filter="url(#paperflat)">'
             '<ellipse cx="860" cy="535" rx="48" ry="26" fill="#E28B7C" transform="rotate(-8 860 535)"/>'
             '<ellipse cx="1060" cy="535" rx="48" ry="26" fill="#E28B7C" transform="rotate(6 1060 535)"/>'
             '<ellipse cx="885" cy="430" rx="52" ry="40" fill="#FBF6EA" transform="rotate(-6 885 430)"/>'
             '<ellipse cx="1040" cy="430" rx="52" ry="40" fill="#FBF6EA" transform="rotate(4 1040 430)"/>'
             '<circle cx="862" cy="436" r="20" fill="#1E1B18"/><circle cx="1016" cy="436" r="20" fill="#1E1B18"/>'
             '<rect x="830" y="350" width="110" height="24" fill="#1E1B18" transform="rotate(-16 885 362)"/>'
             '<rect x="985" y="350" width="110" height="24" fill="#1E1B18" transform="rotate(16 1040 362)"/>'
             '<path d="M960 450L990 530L935 530Z" fill="#D7AE84"/>'
             '<path d="M895 610Q960 585 1030 612L1028 628Q960 604 897 626Z" fill="#B8352B"/>'
             '</g>')
    # 貼り直しのセロテープ
    b.append('<rect x="1000" y="330" width="90" height="34" fill="#F6EEC8" opacity="0.55" transform="rotate(-22 1045 347)"/>')
    # 汗（水色の紙片）
    b.append('<g filter="url(#paper)">' + "".join(
        f'<path transform="translate({x},{y}) scale({s})" d="M0 -40C14 -10 22 6 22 18A22 22 0 0 1 -22 18C-22 6 -14 -10 0 -40Z" fill="#8EC3D6"/>'
        for x, y, s in [(1150, 300, 1.3), (775, 330, 1.0), (1170, 470, 0.9)]) + '</g>')
    # 汗の吊り糸
    b.append('<path d="M1150 0V255M775 0V295M1170 0V430" stroke="#F3E9D2" stroke-width="1.5" opacity="0.7"/>')
    # 札（手に貼り付け）
    for cx, rot in [(770, -10), (1150, 10)]:
        b.append(f'<g filter="url(#paper)" transform="rotate({rot} {cx} 860)"><rect x="{cx-85}" y="740" width="170" height="240" fill="#C8342A"/>'
                 f'<rect x="{cx-62}" y="765" width="124" height="190" fill="none" stroke="#E0B232" stroke-width="8"/></g>')
        b.append(f'<g filter="url(#paperflat)"><ellipse cx="{cx}" cy="975" rx="62" ry="40" fill="#E8C29A"/></g>')
    # プレイヤーの手（別の棒人形）
    b.append('<rect x="380" y="900" width="24" height="240" fill="#C9A26B" stroke="#7A5E3A" stroke-width="3" transform="rotate(30 392 1000)"/>')
    b.append('<g filter="url(#paper)"><path d="M360 1000L520 840L590 900L440 1060Z" fill="#7E9A5C"/></g>')
    b.append('<g filter="url(#paper)"><path d="M520 840Q540 800 590 800L670 776Q690 776 684 796L620 820Q640 860 590 900Z" fill="#E8C29A"/></g>')
    # こたつ（紙）
    b.append('<g filter="url(#paper)"><path d="M330 960H1590V1080H330Z" fill="#7E9A5C"/></g>')
    b.append('<g filter="url(#paperflat)"><path d="M330 960H1590" stroke="#5E7A40" stroke-width="10"/></g>')
    # 切り文字
    letters = [("攻", "#C8342A", "#FBF6EA"), ("め", "#E0B232", "#1E1B18"), ("の", "#1F3557", "#FBF6EA"), ("番", "#FBF6EA", "#1E1B18")]
    for i, (ch, bgc, fg) in enumerate(letters):
        x = 380 + i * 105; r = [-8, 5, -3, 9][i]
        b.append(f'<g filter="url(#paperflat)" transform="rotate({r} {x+45} 260)"><rect x="{x}" y="215" width="92" height="92" fill="{bgc}"/>'
                 f'<text x="{x+46}" y="285" text-anchor="middle" font-family="{HV}" font-size="66" fill="{fg}">{ch}</text></g>')
    b.append('<g filter="url(#paperflat)" transform="rotate(3 1400 640)"><rect x="1280" y="610" width="280" height="64" fill="#FBF6EA"/>'
             f'<text x="1420" y="653" text-anchor="middle" font-family="{GO}" font-weight="900" font-size="30" fill="#1E1B18">タクミ（24）</text></g>')
    b.append(pin(1300, 625))
    b.append('<rect width="1920" height="1080" fill="url(#spot)"/>')
    b.append(label("D", "切り絵・紙人形劇", "表情は紙パーツ差し替え／割りピン・吊り糸"))
    return render("D_kirie", svg("".join(b), defs=defs))


# ---------------------------------------------------------------- E 洋雑誌の一コマ漫画
def style_e():
    defs = '''
<filter id="pen"><feTurbulence type="fractalNoise" baseFrequency="0.03" numOctaves="2" seed="5" result="n"/>
  <feDisplacementMap in="SourceGraphic" in2="n" scale="4"/></filter>
<filter id="wash" x="-20%" y="-20%" width="140%" height="140%">
  <feTurbulence type="fractalNoise" baseFrequency="0.015" numOctaves="3" seed="2" result="n"/>
  <feDisplacementMap in="SourceGraphic" in2="n" scale="40" result="d"/>
  <feTurbulence type="fractalNoise" baseFrequency="0.25" numOctaves="2" seed="8" result="g"/>
  <feColorMatrix in="g" values="0 0 0 0 0 0 0 0 0 0 0 0 0 0 0 0 0 0 -0.6 1" result="ga"/>
  <feComposite in="d" in2="ga" operator="in"/></filter>
<filter id="paperE"><feTurbulence type="fractalNoise" baseFrequency="0.6" numOctaves="2" seed="1"/>
  <feColorMatrix values="0 0 0 0 0.4 0 0 0 0 0.35 0 0 0 0 0.3 0 0 0 0.07 0"/></filter>
'''
    INK = "#262626"
    ln = f'fill="none" stroke="{INK}" stroke-linecap="round" stroke-linejoin="round"'
    b = ['<rect width="1920" height="1080" fill="#F6F1E6"/>']
    # 水彩（2色＋差し色）
    b.append('<g filter="url(#wash)" opacity="0.5">'
             '<rect x="660" y="200" width="620" height="200" rx="40" fill="#9DB4C6" opacity="0"/>'
             '<path d="M720 846C730 800 800 770 960 760C1120 770 1190 800 1200 846Z" fill="#7D9BB5"/>'
             '<rect x="300" y="846" width="1320" height="54" fill="#D98A73"/>'
             '<ellipse cx="960" cy="440" rx="150" ry="180" fill="#EEC9AE"/>'
             '<circle cx="1420" cy="760" r="40" fill="#E39A3B"/><circle cx="1480" cy="770" r="40" fill="#E39A3B"/><circle cx="1450" cy="720" r="40" fill="#E39A3B"/>'
             '</g>')
    b.append(f'<g filter="url(#pen)">')
    # 枠
    b.append(f'<rect x="200" y="70" width="1520" height="830" {ln} stroke-width="2.5"/>')
    # 壁の時計・カレンダー
    b.append(f'<circle cx="1480" cy="220" r="60" {ln} stroke-width="3"/><path d="M1480 220V180M1480 220L1510 236" {ln} stroke-width="3"/>')
    b.append(f'<rect x="330" y="160" width="140" height="190" {ln} stroke-width="2.5"/><path d="M350 200H450M350 230H450M350 260H420" {ln} stroke-width="1.6"/>')
    # 胴
    b.append(f'<path d="M722 830C735 800 800 775 960 762C1120 775 1185 800 1198 830" {ln} stroke-width="3"/>')
    b.append(f'<path d="M900 768L960 830L1020 768" {ln} stroke-width="3"/>')
    # 頭（小さめ・細身）
    b.append(f'<path d="M840 420C836 300 890 250 960 250C1030 250 1084 300 1080 420C1076 530 1030 610 960 616C890 610 844 530 840 420Z" {ln} stroke-width="3"/>')
    b.append(f'<path d="M920 612V700Q960 714 1000 700V612" {ln} stroke-width="3"/>')
    b.append(f'<path d="M836 400C826 290 880 232 962 232C1050 232 1096 300 1084 400" {ln} stroke-width="3"/>'
             f'<path d="M870 300C900 270 960 262 1030 280M880 330C930 300 1000 296 1060 316" {ln} stroke-width="1.8"/>')
    # 眉（片方上がる）、目（点、左を見る）、口（平たい線）
    b.append(f'<path d="M878 372Q900 350 928 360" {ln} stroke-width="2.6"/><path d="M996 352Q1022 340 1046 352" {ln} stroke-width="2.6"/>')
    b.append(f'<circle cx="894" cy="404" r="6" fill="{INK}"/><circle cx="1004" cy="404" r="6" fill="{INK}"/>')
    b.append(f'<path d="M958 420Q950 470 968 482Q960 490 948 486" {ln} stroke-width="2.4"/>')
    b.append(f'<path d="M928 540H992" {ln} stroke-width="2.6"/>')
    # 汗（控えめな3本線＋一滴）
    b.append(f'<path d="M1100 330l18 -14M1108 360l22 -6M1104 390l20 4" {ln} stroke-width="2"/>')
    b.append(f'<path transform="translate(1066,452) scale(0.5)" d="M0 -40C14 -10 22 6 22 18A22 22 0 0 1 -22 18C-22 6 -14 -10 0 -40Z" {ln} stroke-width="4"/>')
    # 札と手
    for cx, rot in [(820, -8), (1100, 8)]:
        b.append(f'<g transform="rotate({rot} {cx} 820)"><rect x="{cx-70}" y="700" width="140" height="200" rx="6" {ln} stroke-width="3"/>'
                 f'<rect x="{cx-56}" y="714" width="112" height="172" rx="3" {ln} stroke-width="1.4"/></g>')
        b.append(f'<path d="M{cx-50} 900Q{cx-56} 860 {cx-30} 850H{cx+40}Q{cx+58} 874 {cx+50} 900" {ln} stroke-width="3"/>')
    # こたつ天板と布団
    b.append(f'<path d="M300 830H1620M290 846H1630" {ln} stroke-width="3"/><path d="M300 846Q316 880 304 900M1620 846Q1604 880 1616 900" {ln} stroke-width="3"/>')
    b.append(f'<path d="M1400 800a40 40 0 1 1 1 0M1460 806a40 40 0 1 1 1 0M1430 760a40 40 0 1 1 1 0" {ln} stroke-width="2"/>')
    # プレイヤーの手（左下から）
    b.append(f'<path d="M202 820L520 735M202 880L540 790M520 735Q560 722 600 726L690 716Q712 718 704 734L610 752Q600 780 540 790" {ln} stroke-width="3"/>')
    b.append('</g>')
    # キャプション
    b.append(f'<text x="1010" y="955" text-anchor="middle" font-family="{MIN}" font-weight="800" font-size="36" fill="{INK}">「どっちも普通のカードだよ」と彼は言った。目だけが、左を見ていた。</text>')
    b.append(f'<text x="1700" y="885" text-anchor="end" font-family="{MIN}" font-size="24" fill="{INK}" font-style="italic">kao.</text>')
    b.append(f'<circle cx="1660" cy="130" r="34" fill="none" stroke="#C8342A" stroke-width="3"/><text x="1660" y="143" text-anchor="middle" font-family="{MIN}" font-weight="800" font-size="36" fill="#C8342A">攻</text>')
    b.append('<rect width="1920" height="1080" filter="url(#paperE)"/>')
    b.append(label("E", "洋雑誌の一コマ漫画", "細いペン線＋淡彩／すまし顔の笑い"))
    return render("E_cartoon", svg("".join(b), defs=defs))


if __name__ == "__main__":
    import sys
    todo = sys.argv[1:] or ["a", "b", "c", "d", "e"]
    for k in todo:
        print(globals()["style_" + k]())

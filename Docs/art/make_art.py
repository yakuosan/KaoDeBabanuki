"""Export the prototype's separable paper pieces from the approved mockup geometry."""
import argparse
import subprocess
import sys
import tempfile
from PIL import Image
from pathlib import Path
import xml.etree.ElementTree as ET

here = Path(__file__).resolve().parent
sys.dont_write_bytecode = True
sys.path.insert(0, str(here.parent / 'mockups'))
import make_mockups as m

art = here.parents[1] / 'Assets/KaoDeBabanuki/Art'
parser = argparse.ArgumentParser()
parser.add_argument('group', choices=['face', 'match', 'final', 'tournament'])
args = parser.parse_args()


def export(name, body, w, h, view=None):
    svg = m.svg(body, w, h, shadow=False)
    if view:
        svg = svg.replace(f'viewBox="0 0 {w} {h}"', f'viewBox="{view}"')
    file = here / (name+'.svg')
    file.write_text(svg)
    with tempfile.TemporaryDirectory() as profile:
        subprocess.run([m.CHROME, '--headless=new', '--disable-gpu', '--disable-extensions',
                        '--hide-scrollbars', '--force-device-scale-factor=1',
                        '--user-data-dir='+profile, '--default-background-color=00000000',
                        f'--window-size={max(w,500)},{max(h,500)}', '--screenshot='+str(art/(name+'.png')),
                        file.as_uri()], check=True, stdout=subprocess.DEVNULL, stderr=subprocess.DEVNULL)
    # Chrome enforces minimum window dimensions. Crop from the SVG viewport origin.
    if w < 500 or h < 500:
        dest=art/(name+'.png')
        with Image.open(dest) as image:
            cropped=image.crop((0,0,w,h))
        cropped.save(dest)


def character(who):
    # The static silhouette ends at the first eye clip. Separate body from head
    # by the first ear/back-hair so each can be independently masked or scaled.
    nodes = list(ET.fromstring(m.face(512,512,300,who)))
    if who=='mirror':
        export('MIRROR_FRAME',ET.tostring(nodes.pop(0),encoding='unicode'),1024,1024,'-160 -200 1344 1560')
    end = next(i for i,n in enumerate(nodes) if n.tag=='clipPath')
    body_count = {'kaoru':5,'haru':3,'takumi':3,'tome':3,'misaki':5,'gen':4,'mirror':4}[who]
    def join(items):
        return ''.join(ET.tostring(n,encoding='unicode') for n in items)
    export('CHR_BODY_'+who,join(nodes[:body_count]),1024,512,'0 750 1024 600')
    head = [n for n in nodes[body_count:end] if m.PINK not in ET.tostring(n,encoding='unicode')]
    export('CHR_HAIR_'+who,join(head),1024,1024)
    if who=='gen':
        export('GEN_PIPE',join(nodes[-2:]),1024,1024)
    if who in ('takumi','misaki'):
        export('GLASSES' if who=='takumi' else 'MISAKI_GLASSES',join([n for n in nodes[end:] if 'fill-rule="evenodd"' in ET.tostring(n,encoding='unicode') or (len(n) and n[0].tag=='rect')]),1024,1024)


if args.group=='face':
    character('kaoru')
    for i in range(11):
        export('CHR_MOUTH_'+str(i),m.mouth_piece(128,128,300,(min(i,8)-4)/4,0 if i<9 else (.3 if i==9 else 1),'Ps'),256,256)
elif args.group=='match':
    character('haru')
    for name,body in [('BG_STAGE',m.background(False,False)),('FG_KOTATSU',m.kotatsu_front()),
                      ('FG_CURTAIN',m.stage_frame()),('FX_SPOT',m.lighting()),('UI_DEF',m.telop(960,120,'守','ジョーカーを引かせろ',m.SHU)),
                      ('UI_ATK',m.telop(960,120,'攻','安全なカードを引け',m.AI))]:
        export(name,body,1920,1080)
    for kind in ['joker','heart7','back']:
        export('CARD_'+kind.upper(),m.card(0,0,kind),340,480,'-94 -133 188 266')
    export('KTV',m.ktv_logo(),360,140)
    export('BUBBLE',m.bubble(65,15,515,175,[],(10,205)),540,220)
elif args.group=='tournament':
    for who in ('misaki','gen','mirror'):
        character(who)
else:
    character('takumi')
    character('tome')
    export('BG_STAGE_BANNER',m.background(False,True),1920,1080)
    export('FX_SPOT_TITLE',m.lighting('spotTitle'),1920,1080)
    export('TAG',m.button(240,105,''),430,170)
    title=m.screen_title().split(m.ktv_logo(),1)[1].split('<g><rect',1)[0]
    # Isolate the lettering, seal and subtitle before the puppet group.
    title=title.split('<g><line',1)[0].split('<g><rect',1)[0]
    export('UI_LOGO_TITLE',title,1920,560)

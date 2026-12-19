# usage: python3 -I post.py <trailer_dir> <project_dir>
import sys, os, json, subprocess, wave, numpy as np
from PIL import Image, ImageDraw, ImageFont, ImageFilter
T, P = sys.argv[1], sys.argv[2]
FPS, SR = 30, 44100
ev = [l.split('\t') for l in open(os.path.join(T, 'events.tsv'), encoding='utf-8').read().splitlines() if l]
marks = {e[2]: int(e[0]) for e in ev if e[1] == 'MARK'}
nrec = len(os.listdir(os.path.join(T, 'frames')))
# ---- phone shot ----
PH = 75
phone_at = marks['phone']
pdir = os.path.join(T, 'phone'); os.makedirs(pdir, exist_ok=True)
font = os.path.join(P, 'Assets/KaoDeBabanuki/Fonts/ZenKakuGothicNew-Black.ttf')
bg = Image.open(os.path.join(T, 'frames', '%05d.jpg' % (phone_at - 1))).convert('RGB').filter(ImageFilter.GaussianBlur(14))
bg = Image.eval(bg, lambda v: int(v * .45))
shot = Image.open(os.path.join(P, 'Logs/M5-screens/850x390-defense.png')).convert('RGB')
def caption(img, text, x=1540, y=1000, w=700, size=44):
    d = ImageDraw.Draw(img); h = 104
    d.rectangle([x - w/2, y - h/2, x + w/2, y + h/2], fill=(0x1E, 0x1B, 0x18))
    d.rectangle([x - w/2 + 3, y - h/2, x - w/2 + 17, y + h/2], fill=(0xE0, 0xB2, 0x32))
    f = ImageFont.truetype(font, size); tw = d.textlength(text, font=f)
    d.text((x + 10 - tw/2, y - size*0.62), text, font=f, fill=(0xF3, 0xE9, 0xD2))
for i in range(PH):
    u = i / (PH - 1); s = 1.0 + 0.04 * u
    W, H = int(1360 * s), int(1360 * 390 / 850 * s)
    img = bg.copy(); d = ImageDraw.Draw(img)
    cx, cy = 960, 470
    bez = 34 * s
    d.rounded_rectangle([cx - W/2 - bez, cy - H/2 - bez*0.8, cx + W/2 + bez, cy + H/2 + bez*0.8], radius=int(70*s), fill=(18, 18, 20), outline=(70, 70, 74), width=4)
    img.paste(shot.resize((W, H), Image.LANCZOS), (int(cx - W/2), int(cy - H/2)))
    caption(img, 'スマホのブラウザでも遊べる。')
    img.save(os.path.join(pdir, '%05d.jpg' % i), quality=94)
# ---- frame list ----
order = [os.path.join(T, 'frames', '%05d.jpg' % i) for i in range(phone_at)]
order += [os.path.join(pdir, '%05d.jpg' % i) for i in range(PH)]
order += [os.path.join(T, 'frames', '%05d.jpg' % i) for i in range(phone_at, nrec)]
open(os.path.join(T, 'framelist.txt'), 'w').write('\n'.join(order))
total = len(order) / FPS
def out_time(f): return (f + (PH if f >= phone_at else 0)) / FPS
# ---- audio ----
gains = json.load(open(os.path.join(P, 'Assets/KaoDeBabanuki/Resources/Data/audio.json')))
adir = os.path.join(P, 'Assets/KaoDeBabanuki/Resources/Audio'); cache = os.path.join(T, 'pcm'); os.makedirs(cache, exist_ok=True)
def load(id):
    src = next(os.path.join(adir, f) for f in os.listdir(adir) if f.split('.')[0] == id and not f.endswith('.meta'))
    dst = os.path.join(cache, id + '.wav')
    if not os.path.exists(dst): subprocess.run(['afconvert', '-f', 'WAVE', '-d', 'LEI16@44100', '-c', '2', src, dst], check=True)
    w = wave.open(dst); a = np.frombuffer(w.readframes(w.getnframes()), np.int16).reshape(-1, 2).astype(np.float32) / 32768
    return a
N = int(total * SR) + SR
mix = np.zeros((N, 2), np.float32)
music = [(out_time(int(e[0])), e[1]) for e in ev if e[1].startswith(('BGM_', 'JINGLE_'))]
if not music or music[0][0] > 0: music.insert(0, (0.0, 'BGM_TITLE'))
for k, (t, id) in enumerate(music):
    a = load(id) * gains[id] * 0.6 * 1.6
    start = int(t * SR); end = int(music[k+1][0] * SR) if k + 1 < len(music) else N
    nxt = music[k+1][1] if k + 1 < len(music) else None
    fade = int(0.5 * SR) if (id.startswith('BGM_') and nxt and nxt.startswith('BGM_')) else int(0.08 * SR)
    length = end - start + fade
    if id.startswith('BGM_'):
        reps = int(np.ceil(length / len(a))) + 1; seg = np.tile(a, (reps, 1))[:length]
    else:
        seg = np.zeros((length, 2), np.float32); n = min(len(a), length); seg[:n] = a[:n]
    env = np.ones(len(seg), np.float32)
    if k > 0 and id.startswith('BGM_') and music[k-1][1].startswith('BGM_'): env[:fade] = np.linspace(0, 1, fade)
    env[-fade:] = np.minimum(env[-fade:], np.linspace(1, 0, fade))
    seg = seg * env[:, None]; seg = seg[:max(0, N - start)]
    mix[start:start + len(seg)] += seg
# even out the music bus: 1.5 s RMS envelope, boost quiet parts up to +12 dB
win = int(1.5 * SR); sq = (mix ** 2).mean(axis=1)
env = np.sqrt(np.convolve(sq, np.ones(win) / win, mode='same')) + 1e-6
target = np.percentile(env, 80)
g = np.clip(target / env, 0.5, 4.0)
g = np.convolve(g, np.ones(win) / win, mode='same')
mix *= g[:, None].astype(np.float32)
for e in ev:
    if e[1].startswith('SE_') and e[2] == '1':
        t = out_time(int(e[0])); a = load(e[1]) * gains[e[1]] * 0.8
        s = int(t * SR); a = a[:max(0, N - s)]; mix[s:s + len(a)] += a
mix = mix[:int(total * SR)]
fi, fo = int(.25 * SR), int(1.2 * SR)
mix[:fi] *= np.linspace(0, 1, fi)[:, None]; mix[-fo:] *= np.linspace(1, 0, fo)[:, None]
rms = np.sqrt((mix ** 2).mean()); mix *= 10 ** (-17 / 20) / rms
peak = np.abs(mix).max(); mix = 0.95 * np.tanh(mix)
w = wave.open(os.path.join(T, 'mix.wav'), 'wb'); w.setnchannels(2); w.setsampwidth(2); w.setframerate(SR)
w.writeframes((mix * 32767).astype(np.int16).tobytes()); w.close()
print('frames', len(order), 'seconds %.2f' % total, 'marks', marks, 'peak %.3f' % peak)

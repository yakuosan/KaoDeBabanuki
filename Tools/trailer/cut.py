# usage: python3 cut.py <trailer_dir> <project_dir>  -> short/framelist.txt, short/mix.wav
import sys, os, json, subprocess, wave, numpy as np
T, P = sys.argv[1], sys.argv[2]; SR = 44100
segs = [(84,150),(420,480),(515,605),(995,1060),(1124,1150),(1330,1356),(1478,1513),(1700,1790)]
out = os.path.join(T, 'short'); os.makedirs(out, exist_ok=True)
order, remap = [], {}
for a, b in segs:
    for f in range(a, b): remap[f] = len(order); order.append(os.path.join(T, 'frames', '%05d.jpg' % f))
open(os.path.join(out, 'framelist.txt'), 'w').write('\n'.join(order))
N = int(len(order) / 30 * SR); end_at = remap[segs[-1][0]] / 30
gains = json.load(open(os.path.join(P, 'Assets/KaoDeBabanuki/Resources/Data/audio.json')))
cache = os.path.join(T, 'pcm')
def load(id):
    w = wave.open(os.path.join(cache, id + '.wav')); return np.frombuffer(w.readframes(w.getnframes()), np.int16).reshape(-1, 2).astype(np.float32) / 32768
mix = np.zeros((N, 2), np.float32)
m = load('BGM_MATCH') * gains['BGM_MATCH']; e = int(end_at * SR); x = int(.3 * SR)
seg = np.tile(m, (2, 1))[:e + x].copy(); seg[-x:] *= np.linspace(1, 0, x)[:, None]; mix[:e + x] += seg
t = load('BGM_TITLE')[int(21.7 * SR):] * gains['BGM_TITLE']; seg = t[:N - e].copy(); seg[:x] *= np.linspace(0, 1, x)[:, None]; mix[e:e + len(seg)] += seg
win = int(1.0 * SR); env = np.sqrt(np.convolve((mix ** 2).mean(1), np.ones(win) / win, 'same')) + 1e-6
g = np.convolve(np.clip(np.percentile(env, 80) / env, .5, 4), np.ones(win) / win, 'same'); mix *= g[:, None].astype(np.float32)
mus_rms = np.sqrt((mix ** 2).mean())
for l in open(os.path.join(T, 'events.tsv'), encoding='utf-8').read().splitlines():
    f, id, r = l.split('\t')
    if id.startswith('SE_') and r == '1' and int(f) in remap:
        a = load(id) if os.path.exists(os.path.join(cache, id + '.wav')) else None
        if a is None: continue
        s = int(remap[int(f)] / 30 * SR); a = a[:N - s] * gains[id] * 1.3; mix[s:s + len(a)] += a
mix *= 10 ** (-16 / 20) / np.sqrt((mix ** 2).mean()); mix = 0.95 * np.tanh(mix)
fi, fo = int(.15 * SR), int(.8 * SR); mix[:fi] *= np.linspace(0, 1, fi)[:, None]; mix[-fo:] *= np.linspace(1, 0, fo)[:, None]
w = wave.open(os.path.join(out, 'mix.wav'), 'wb'); w.setnchannels(2); w.setsampwidth(2); w.setframerate(SR); w.writeframes((mix * 32767).astype(np.int16).tobytes()); w.close()
print('frames', len(order), 'sec %.2f' % (len(order) / 30), 'end card at %.2f' % end_at)

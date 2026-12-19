# Episode audio: BGM bed + the sound effects logged by EpisodeDirector.
# usage: python3 ep_post.py <episode_dir> <project_dir> [--no-bgm]   -> framelist.txt, mix.wav (mix_nobgm.wav)
#   --no-bgm: sound effects only, quiet, so a song can be added in the TikTok / Instagram app
import sys, os, json, subprocess, wave, numpy as np
T, P = sys.argv[1], sys.argv[2]
NOBGM = '--no-bgm' in sys.argv
FPS, SR = 30, 44100
ev = [l.split('\t') for l in open(os.path.join(T, 'events.tsv'), encoding='utf-8').read().splitlines() if l]
frames = sorted(os.listdir(os.path.join(T, 'frames')))
open(os.path.join(T, 'framelist.txt'), 'w').write('\n'.join(os.path.join(T, 'frames', f) for f in frames))
total = len(frames) / FPS
gains = json.load(open(os.path.join(P, 'Assets/KaoDeBabanuki/Resources/Data/audio.json')))
adir = os.path.join(P, 'Assets/KaoDeBabanuki/Resources/Audio'); cache = os.path.join(T, 'pcm'); os.makedirs(cache, exist_ok=True)
def load(id):
    src = next(os.path.join(adir, f) for f in os.listdir(adir) if f.split('.')[0] == id and not f.endswith('.meta'))
    dst = os.path.join(cache, id + '.wav')
    if not os.path.exists(dst): subprocess.run(['afconvert', '-f', 'WAVE', '-d', 'LEI16@44100', '-c', '2', src, dst], check=True)
    w = wave.open(dst); return np.frombuffer(w.readframes(w.getnframes()), np.int16).reshape(-1, 2).astype(np.float32) / 32768
N = int(total * SR)
bgm = load('BGM_TITLE') * gains['BGM_TITLE']
bed = np.tile(bgm, (int(np.ceil(N / len(bgm))) + 1, 1))[:N]
win = int(1.5 * SR); sq = (bed ** 2).mean(axis=1)
env = np.sqrt(np.convolve(sq, np.ones(win) / win, mode='same')) + 1e-6
g = np.convolve(np.clip(np.percentile(env, 80) / env, .5, 4), np.ones(win) / win, mode='same')
mix = bed * g[:, None].astype(np.float32) * (0 if NOBGM else 0.55)
for e in ev:
    if e[1].startswith('SE_'):
        s = int(int(e[0]) / FPS * SR); a = load(e[1]) * gains[e[1]] * 0.9; a = a[:max(0, N - s)]; mix[s:s + len(a)] += a
fi, fo = int(.2 * SR), int(.5 * SR)
mix[:fi] *= np.linspace(0, 1, fi)[:, None]; mix[-fo:] *= np.linspace(1, .4, fo)[:, None]
if NOBGM: mix *= 0.5 / max(1e-6, np.abs(mix).max())   # effects peak at about -6 dB, leaving room for the song
else: mix *= 10 ** (-17 / 20) / np.sqrt((mix ** 2).mean())
mix = 0.95 * np.tanh(mix)
w = wave.open(os.path.join(T, 'mix_nobgm.wav' if NOBGM else 'mix.wav'), 'wb'); w.setnchannels(2); w.setsampwidth(2); w.setframerate(SR)
w.writeframes((mix * 32767).astype(np.int16).tobytes()); w.close()
print('frames', len(frames), 'seconds %.2f' % total, 'sfx', sum(1 for e in ev if e[1].startswith('SE_')))

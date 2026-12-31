# U-291: level of every SOUNDS row (file in Resources/Audio x row dB) vs levels.csv (muc_dich_LUFS); pass+chime together <= -16.
# Usage: python3 unity/tools/audio/u291-check.py [levels.csv]   (stdlib only; exit 1 if a row is off by > 1.5 dB or a file is missing)
import os, re, sys, csv, math
here = os.path.dirname(os.path.abspath(__file__)); sys.path.insert(0, here); import lufs
root = os.path.normpath(os.path.join(here, '..', '..')); aud = os.path.join(root, 'CityBlastU', 'Assets', 'Resources', 'Audio')
src = open(os.path.join(root, 'CityBlastU', 'Assets', 'Scripts', 'AudioMan.cs'), encoding='utf-8').read()
rows = {m.group(1): (m.group(2), float(m.group(3))) for m in re.finditer(r'new Snd\("([\w-]+)", "([\w-]+)", (-?[0-9.]+)f', src)}
lv = sys.argv[1] if len(sys.argv) > 1 else '/Users/khaile/cb-unity/unity/.loop/run/audio-3112/levels.csv'
want = {r['id']: float(r['muc_dich_LUFS']) for r in csv.DictReader(open(lv, encoding='utf-8'))}
bad = 0
for i, t in want.items():
    if i not in rows: print('%-12s NOT IN TABLE' % i); bad += 1; continue
    f, db = rows[i]; p = os.path.join(aud, f + '.wav')
    if not os.path.exists(p): print('%-12s MISSING %s' % (i, p)); bad += 1; continue
    l = lufs.meas(p, i in ('menu', 'play'))[0] + db
    ok = abs(l - t) <= 1.5; bad += 0 if ok else 1
    print('%-12s %-16s %+5.1f dB -> %6.2f  want %6.2f  %s' % (i, f, db, l, t, 'ok' if ok else 'OFF'))
# pass + chime played together
fs, [a], _ = lufs.load(os.path.join(aud, rows['pass'][0] + '.wav')); _, [b], _ = lufs.load(os.path.join(aud, rows['chime'][0] + '.wav'))
g = 10 ** (rows['chime'][1] / 20); n = max(len(a), len(b)); m = [0.0] * n
for k, v in enumerate(a): m[k] += v
for k, v in enumerate(b): m[k] += v * g
import tempfile, wave, array
tmp = os.path.join(tempfile.mkdtemp(), 'mix.wav'); w = wave.open(tmp, 'wb'); w.setnchannels(1); w.setsampwidth(2); w.setframerate(fs)
w.writeframes(array.array('h', (max(-32768, min(32767, int(v * 32768))) for v in m)).tobytes()); w.close()
pc = lufs.meas(tmp)[0]; print('pass+chime   %6.2f  want <= -16  %s' % (pc, 'ok' if pc <= -16 else 'OFF')); bad += 0 if pc <= -16 else 1
print('BAD', bad); sys.exit(1 if bad else 0)

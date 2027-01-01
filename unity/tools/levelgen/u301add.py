#!/usr/bin/env python3
"""U-301: đưa JSON màn của xưởng vào game, MỖI MÀN MỘT COMMIT chỉ chứa file của màn đó (Lxx.json + .meta).

    python3 -I unity/tools/levelgen/u301add.py 54 51 52 53          # chép + commit từng màn
    python3 -I unity/tools/levelgen/u301add.py --dry-run 61 62      # chỉ in sẽ làm gì
    python3 -I unity/tools/levelgen/u301add.py --no-commit 61       # chép, không commit (đo thử trong lượt build)

Nguồn: --src (mặc định <repo chính>/unity/.loop/run/plan-3010/levels/json/L<n>.json, bản xưởng đã đo web).
Đích: unity/CityBlastU/Assets/Resources/Levels/L<nn>.json (2 chữ số, như export-levels.js).

Vì sao không sửa LevelData.Order trong commit của màn: relay gỡ màn bị từ chối bằng "git diff sha^ sha | git apply -R"
(drop_rejected). Hai màn thêm hai dòng Order liền nhau thì commit của màn trước không gỡ riêng được nữa (ngữ cảnh đã đổi) và
relay đổi cả lượt thành FAIL. Thử ngày 01/01 23:xx: thêm "52," rồi "53," sau "51," -> gỡ "52," báo "patch does not apply".
Nên commit của màn chỉ có file mới / file của riêng nó; màn chưa có trong Order chơi SAU danh sách, theo số file (LevelData.Slots).
Xếp vị trí theo nhịp khó là một commit riêng, làm sau khi các màn đã có phán quyết.

.meta: giữ .meta đang có; không có thì lấy lại GUID cũ của đúng đường dẫn đó trong lịch sử git (màn từng vào game rồi rút);
không có nữa thì sinh GUID mới. Màn có "handEdited" (Level Editor) thì không ghi đè, trừ khi --force.
Chỉ chạy trong worktree / thư mục repo của Claude. Không push.
"""
import argparse
import json
import os
import re
import subprocess
import sys
import uuid

HERE = os.path.dirname(os.path.abspath(__file__))
REPO = os.path.normpath(os.path.join(HERE, '..', '..', '..'))
LV = os.path.join(REPO, 'unity', 'CityBlastU', 'Assets', 'Resources', 'Levels')
SRC = '/Users/khaile/cb-unity/unity/.loop/run/plan-3010/levels/json'
TIERS = {'R': 'Nghỉ / rất dễ', 'N': 'Thường', 'H': 'Khó', 'B': 'Siêu khó'}
META = ('fileFormatVersion: 2\nguid: {guid}\nTextScriptImporter:\n  externalObjects: {{}}\n  userData: \n'
        '  assetBundleName: \n  assetBundleVariant: \n')
TRAILER = 'Co-Authored-By: Claude Opus 5.5 <noreply@anthropic.com>'


def git(*a, check=True):
    r = subprocess.run(['git', '-C', REPO] + list(a), capture_output=True, text=True)
    if check and r.returncode != 0:
        raise SystemExit('git %s: %s' % (' '.join(a), r.stderr.strip()))
    return r.stdout


def old_guid(rel_meta):
    # newest version of this .meta anywhere in history (a level that was in the game once keeps its GUID)
    shas = git('log', '--all', '--format=%H', '--', rel_meta, check=False).split()
    for sha in shas:
        txt = git('show', '%s:%s' % (sha, rel_meta), check=False)
        m = re.search(r'^guid: ([0-9a-f]{32})$', txt, re.M)
        if m:
            return m.group(1), sha[:8]
    return None, None


def workshop_sha(n):
    lvjs = 'unity/tools/levelgen/lv/L%d.js' % n
    return git('log', '-1', '--format=%h', '--', lvjs, check=False).strip() or '?'


def main(argv):
    ap = argparse.ArgumentParser()
    ap.add_argument('slots', nargs='+', type=int)
    ap.add_argument('--src', default=SRC)
    ap.add_argument('--dry-run', action='store_true')
    ap.add_argument('--no-commit', action='store_true')
    ap.add_argument('--force', action='store_true', help='ghi đè cả màn handEdited')
    ap.add_argument('--note', default='PREP 01/01 23:06', help='mục notes-claude có kế hoạch đo (ghi vào thân commit)')
    a = ap.parse_args(argv)
    if git('diff', '--cached', '--name-only').strip():
        raise SystemExit('index đang có file đã stage: commit hoặc bỏ stage trước (mỗi commit chỉ chứa file của một màn)')
    rc = 0
    for n in a.slots:
        src = os.path.join(a.src, 'L%d.json' % n)
        name = 'L%02d.json' % n
        dst = os.path.join(LV, name)
        rel = os.path.relpath(dst, REPO)
        rel_meta = rel + '.meta'
        if not os.path.exists(src):
            print('L%d: KHÔNG có %s' % (n, src)); rc = 1; continue
        raw = open(src, 'rb').read()
        try:
            d = json.loads(raw.decode('utf-8'))
        except ValueError as e:
            print('L%d: JSON hỏng: %s' % (n, e)); rc = 1; continue
        bad = []
        if d.get('slot') != n: bad.append('slot %r != %d' % (d.get('slot'), n))
        nb = len(d.get('blocks') or [])
        cap = 400 if d.get('tier') == 'R' else 450
        if nb > cap: bad.append('%d khối > %d' % (nb, cap))
        tnt = (d.get('stock') or {}).get('tnt')
        if not tnt or d.get('tntStart') != tnt: bad.append('stock.tnt %r / tntStart %r' % (tnt, d.get('tntStart')))
        if not d.get('plan'): bad.append('không có plan')
        if bad:
            print('L%d: DỪNG, %s' % (n, '; '.join(bad))); rc = 1; continue
        what = 'thêm'
        if os.path.exists(dst):
            cur = open(dst, 'rb').read()
            if cur == raw:
                print('L%d: đã có, trùng từng byte, bỏ qua' % n); continue
            try:
                he = json.loads(cur.decode('utf-8')).get('handEdited')
            except ValueError:
                he = None
            if he and not a.force:
                print('L%d: DỪNG, bản trong game đã sửa tay (%s); --force để ghi đè' % (n, he)); rc = 1; continue
            what = 'thay'
        guid, gsha = None, None
        if os.path.exists(dst + '.meta'):
            meta_note = '.meta giữ nguyên'
        else:
            guid, gsha = old_guid(rel_meta)
            meta_note = ('.meta GUID cũ %s (từ %s)' % (guid[:8], gsha)) if guid else '.meta GUID mới'
            if not guid:
                guid = uuid.uuid4().hex
        tier = d.get('tier') or '?'
        line = 'L%d %s [%s %s] %s khối, %s TNT, plan %d: %s %s, %s' % (
            n, d.get('name'), tier, TIERS.get(tier, ''), nb, tnt, len(d['plan']), what, rel, meta_note)
        print(('(thử) ' if a.dry_run else '') + line)
        if a.dry_run:
            continue
        open(dst, 'wb').write(raw)
        if guid:
            open(dst + '.meta', 'w').write(META.format(guid=guid))
        if a.no_commit:
            continue
        paths = [rel] + ([rel_meta] if guid else [])
        git('add', '--', *paths)
        head = ('unity: [U-301] L%d %s [%s] %s: JSON xưởng (lv %s), %d khối, %s TNT; chưa đo Unity'
                % (n, d.get('name'), TIERS.get(tier, tier), 'vào game' if what == 'thêm' else 'thay bản trong game', workshop_sha(n), nb, tnt))
        body = ('Chỉ file của màn này (gỡ riêng được: revert commit này là màn ra khỏi game). Chưa đặt vào LevelData.Order: '
                'chơi sau danh sách, theo số file. Đo trên Unity ở lượt build (notes-claude, %s).' % a.note)
        git('commit', '-q', '-m', head, '-m', body, '-m', TRAILER, '--', *paths)
        print('   -> ' + git('log', '-1', '--format=%h %s').strip())
    return rc


if __name__ == '__main__':
    sys.exit(main(sys.argv[1:]))

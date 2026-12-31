#!/usr/bin/env python3
"""U-270 — L35 Grand Stage: sửa từng bước trên nền vòng 2 (`fe184e69`, = bản chấm 1e94682a).

Vì sao là script: L35.json là một dòng; ws-unity đang có L35 = cg-good (16c6a5b3) còn wt-claude
đang ở vòng 2, sửa thẳng file thì relay gộp sẽ xung đột. Lượt build (sau khi gộp) chạy:

    python3 -I unity/tools/u270_l35.py keep          # bước 1: chỉ dời 2 nhà xanh
    python3 -I unity/tools/u270_l35.py keep brick    # bước 1 + 2: thêm vỏ sảnh F bằng gạch
    python3 -I unity/tools/u270_l35.py keep bkcol    # vòng 4: chỉ cột F sang gạch, tấm giữ cpan

Nền luôn đọc lại từ `git show fe184e69:<L35>` (không cộng dồn khi chạy lại), ghi đè L35.json
dạng json compact (round-trip giống hệt file gốc khi không bước nào).

keep : hai nhà xanh (keep, x < 0 và x > 0) dời ra ngoài theo x thêm KEEP_DX m (p + spawn).
       Khe theo x: A (x ±6) 2.54 → 6.54 m; R (x ±8) 0.54 → 4.54 m. Không link nào nối keep với toà khác.
brick: sảnh trước F: cột `concrete` → `bk` (gạch, hp 70, armor 0.1, đỏ), tấm `cpan` → `bkw`
       (tường gạch, hp 40, armor 0.1, cam). Số vật liệu chép đúng bản `bk`/`bkw` các màn L4+ (người chơi
       đã học gạch ở L4). Sàn F (a1mdC/a1lite) giữ. Bond vẫn `concrete` → links không đổi.
       mass = density × 8·hx·hy·hz như exporter.
bkcol: vòng 4 (sau chấm FAIL test-20261231-0942: keep+brick 1 Net 8/10, F sập chỉ 5–6 TNT):
       chỉ cột `concrete` của F → `bk`; tấm `cpan` giữ nguyên. Không dùng cùng `brick`.
"""
import json, subprocess, sys, os

BASE_REF = "fe184e69"
REL = "unity/CityBlastU/Assets/Resources/Levels/L35.json"
KEEP_DX = 4.0

BK = {"hp": 70, "density": 1900, "fric": 0.75, "rest": 0.05, "dmg": 1, "armor": 0.1, "shatter": 8,
      "bond": "concrete", "color": "#c9583a", "glass": False, "volatile": False, "prop": False, "hide": False}
BKW = {"hp": 40, "density": 1800, "fric": 0.75, "rest": 0.05, "dmg": 1, "armor": 0.1, "shatter": 8,
       "bond": "concrete", "color": "#d9714a", "glass": False, "volatile": False, "prop": False, "hide": False}


def root():
    return subprocess.check_output(["git", "rev-parse", "--show-toplevel"]).decode().strip()


def step_keep(d):
    n = 0
    for x in d["blocks"]:
        if not x["keep"]:
            continue
        s = 1 if x["p"][0] > 0 else -1
        x["p"][0] = round(x["p"][0] + KEEP_DX * s, 4)
        x["spawn"][0] = round(x["spawn"][0] + KEEP_DX * s, 4)
        n += 1
    return "keep: %d khối dời x ±%.1f" % (n, KEEP_DX)


def step_brick(d, cols_only=False):
    d["materials"]["bk"] = dict(BK)
    swap = {"concrete": ("bk", BK)}
    if not cols_only:
        d["materials"]["bkw"] = dict(BKW)
        swap["cpan"] = ("bkw", BKW)
    n = {"bk": 0, "bkw": 0}
    m0 = m1 = 0.0
    for x in d["blocks"]:
        if x["bid"] != "F" or x["key"] not in swap:
            continue
        k, mat = swap[x["key"]]
        h = x["h"]
        m0 += x["mass"]
        x["key"] = k
        x["hp"] = mat["hp"]
        x["color"] = mat["color"]
        x["mass"] = round(mat["density"] * 8 * h[0] * h[1] * h[2], 4)
        m1 += x["mass"]
        n[k] += 1
    return ("bkcol" if cols_only else "brick") + ": F cột→bk %d, tấm→bkw %d, khối lượng vỏ %.0f → %.0f kg" % (n["bk"], n["bkw"], m0, m1)


def main(argv):
    ok = ("keep", "brick", "bkcol")
    steps = [a for a in argv if a in ok]
    bad = [a for a in argv if a not in ok]
    if bad:
        print("không hiểu: %s (chỉ keep, brick, bkcol)" % bad)
        return 2
    if "brick" in steps and "bkcol" in steps:
        print("brick và bkcol không dùng cùng nhau")
        return 2
    r = root()
    src = subprocess.check_output(["git", "-C", r, "show", "%s:%s" % (BASE_REF, REL)]).decode("utf-8")
    d = json.loads(src)
    if json.dumps(d, separators=(",", ":"), ensure_ascii=False) != src:
        print("nền không round-trip được, dừng")
        return 1
    for s in steps:
        if s == "keep":
            print(step_keep(d))
        else:
            print(step_brick(d, cols_only=(s == "bkcol")))
    out = json.dumps(d, separators=(",", ":"), ensure_ascii=False)
    with open(os.path.join(r, REL), "w", encoding="utf-8") as f:
        f.write(out)
    nb = sum(x["mass"] for x in d["blocks"] if not x["keep"] and not x["anchor"])
    nf = sum(x["mass"] for x in d["blocks"] if x["bid"] == "F" and not x["anchor"])
    print("ghi %s (bước: %s); F = %.1f %% khối lượng tính điểm" % (REL, "+".join(steps) or "nền", 100 * nf / nb))
    return 0


if __name__ == "__main__":
    sys.exit(main(sys.argv[1:]))

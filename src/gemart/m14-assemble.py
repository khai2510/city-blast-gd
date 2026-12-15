# Test build helper (Art 14/12): adds the test flags (rsmon, shop, iapdev, adsdev, dev), the mon1214 skin + art and the
# ?uxdemo=1 UX demo to a built main+ws-art+ws-mon page.
#   python3 -I src/gemart/m14-assemble.py <built html> <out html> [--site <dir>] [--uxdemo]
# --uxdemo: the page opens with ?uxdemo=1 unless the URL says otherwise (?uxdemo=0 = the before view).
# --site <dir>: also write <dir>/<out name> with local three.js / Rapier paths (for the QA server in src/gemart/qa/).
import base64, glob, json, os, sys
args = sys.argv[1:]
SITE = None
UXD = '--uxdemo' in args
if UXD: args.remove('--uxdemo')
if '--site' in args:
    i = args.index('--site'); SITE = args[i + 1]; del args[i:i + 2]
if len(args) != 2: sys.exit('usage: m14-assemble.py <built html> <out html> [--site <dir>] [--uxdemo]')
SRC, OUT = args
P = os.path.dirname(os.path.abspath(__file__))
b64 = lambda f: 'data:image/webp;base64,' + base64.b64encode(open(f, 'rb').read()).decode()
A = {os.path.basename(f)[:-5]: b64(f) for f in glob.glob(P + '/assets-m14/*.webp')}
for k in ['panel', 'btn-green-l', 'btn-green-m', 'btn-green-r', 'btn-blue', 'btn-round', 'ic-close', 'ribbon', 'ic-coin']: A[k] = b64(P + '/assets-p1/' + k + '.webp')
h = open(SRC, encoding='utf-8').read()
flags = "<script>/* TEST BUILD 14/12 (Art): RSMON on, shop tab on, simulated store + ads, level picker */(function(){try{var q=new URLSearchParams(location.search);[['rsmon','1'],['shop','1'],['iapdev','1'],['adsdev','1'],['dev','1']"+(",['uxdemo','1']" if UXD else "")+"].forEach(function(p){if(!q.has(p[0]))q.set(p[0],p[1]);});history.replaceState(null,'',location.pathname+'?'+q.toString()+location.hash);}catch(e){}window.CB_MON=Object.assign(window.CB_MON||{},{rsmon:true});})();</script>"
i = h.find('<head>') + len('<head>'); h = h[:i] + flags + h[i:]
js = open(P + '/mon1214.js', encoding='utf-8').read()
ux = open(P + '/uxdemo1215.js', encoding='utf-8').read() if os.path.exists(P + '/uxdemo1215.js') else ''
tail = '<script>window.__M14=' + json.dumps(A) + ';</script><script>' + js + '</script>' + ('<script>' + ux + '</script>' if ux else '') + '\n</body>'
j = h.rfind('</body>'); h = h[:j] + tail + h[j + 7:]
open(OUT, 'w', encoding='utf-8').write(h)
if SITE:
    s = h.replace('https://cdnjs.cloudflare.com/ajax/libs/three.js/r128/three.min.js', 'three.min.js').replace('https://cdn.jsdelivr.net/npm/@dimforge/rapier3d-compat@0.19.3/rapier.mjs', './rapier/rapier.mjs')
    open(os.path.join(SITE, os.path.basename(OUT)), 'w', encoding='utf-8').write(s)
print('ok', len(h) // 1024, 'KB')

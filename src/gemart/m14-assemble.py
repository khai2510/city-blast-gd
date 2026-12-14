# Test build helper (Art 14/12): python3 -I src/gemart/m14-assemble.py <unused> <built html (main+ws-art+ws-mon)> <out html>. Adds the test flags (rsmon, shop, iapdev, adsdev, dev) and the mon1214 skin + art.
import json,sys
S=sys.argv[1]; SRC=sys.argv[2]; OUT=sys.argv[3]
h=open(SRC,encoding='utf-8').read()
import base64,glob,os
P=os.path.join(os.path.dirname(os.path.abspath(__file__)))
A={os.path.basename(f)[:-5]:'data:image/webp;base64,'+base64.b64encode(open(f,'rb').read()).decode() for f in glob.glob(P+'/assets-m14/*.webp')}
for k in ['panel','btn-green-l','btn-green-m','btn-green-r','btn-blue','btn-round','ic-close','ribbon','ic-coin']: A[k]='data:image/webp;base64,'+base64.b64encode(open(P+'/assets-p1/'+k+'.webp','rb').read()).decode()
flags="<script>/* TEST BUILD 14/12 (Art): RSMON on, shop tab on, simulated store + ads, level picker */(function(){try{var q=new URLSearchParams(location.search);[['rsmon','1'],['shop','1'],['iapdev','1'],['adsdev','1'],['dev','1']].forEach(function(p){if(!q.has(p[0]))q.set(p[0],p[1]);});history.replaceState(null,'',location.pathname+'?'+q.toString()+location.hash);}catch(e){}window.CB_MON=Object.assign(window.CB_MON||{},{rsmon:true});})();</script>"
i=h.find('<head>')+len('<head>'); h=h[:i]+flags+h[i:]
js=open('/home/user/city-blast-gd/src/gemart/mon1214.js',encoding='utf-8').read()
tail='<script>window.__M14='+json.dumps(A)+';</script><script>'+js+'</script>\n</body>'
j=h.rfind('</body>'); h=h[:j]+tail+h[j+7:]
open(OUT,'w',encoding='utf-8').write(h)
s=h.replace('https://cdnjs.cloudflare.com/ajax/libs/three.js/r128/three.min.js','three.min.js').replace('https://cdn.jsdelivr.net/npm/@dimforge/rapier3d-compat@0.19.3/rapier.mjs','./rapier/rapier.mjs')
open('/tmp/cbqa/site/t9art.html','w',encoding='utf-8').write(s)
print('ok',len(h)//1024,'KB')

# U-224 static estimate of one Sky Strike (no physics): old web numbers vs the material scaling in Game.Sky.
# Run from unity/CityBlastU/Assets: python3 -I ../../tools/bench/u224-static.py 0.3 1.5 1.1  (kH depth, kr core, dmg x hp)

import json,sys,math
def near_box(b,c):
    p=b['p'];h=b['h']; return [min(max(c[i],p[i]-h[i]),p[i]+h[i]) for i in range(3)]
def seg(a,bb,p):
    ab=[bb[i]-a[i] for i in range(3)]; L2=sum(x*x for x in ab) or 1e-6
    t=max(0,min(1,sum((p[i]-a[i])*ab[i] for i in range(3))/L2)); return [a[i]+ab[i]*t for i in range(3)]
def matk(b,mats):
    m=mats.get(b['key'],{}); k=b['key']; bond=m.get('bond','')
    if m.get('glass'): return 2
    if bond=='steel': return 0
    if k.startswith('w') or 'wood' in k or 'timber' in k or k in('g7roofL','mdW'): return 1.5
    if bond=='masonry' or 'brick' in k or k=='bk': return 1.15
    return 1
def run(n,kH,kr,dm,mode):
    d=json.load(open('Resources/Levels/L%02d.json'%n)); mats=d['materials']
    B=[x for x in d['blocks'] if not x['anchor']]
    T=[x for x in B if not x['keep'] and not x['prop']]
    tot=sum(x['mass'] for x in T); H0=max(x['p'][1]+x['h'][1] for x in T)
    m=max(T,key=lambda x:x['p'][1]+x['h'][1])
    col=[b for b in B if not b['keep'] and not b['prop'] and abs(b['p'][0]-m['p'][0])<2 and abs(b['p'][2]-m['p'][2])<2]
    roof=max(b['p'][1]+b['h'][1] for b in col)
    bld=[b for b in T if b['bid']==m['bid']]; base=min(b['p'][1]-b['h'][1] for b in bld); Hb=roof-base
    s=min(1,max(.4,d['tntStart']/8))
    if mode=='old': depth=7.5*s; rc=1.4; R=3.2; dmg=780
    else:
        a=[m['p'][0],roof,m['p'][2]]; bb=[a[0],roof-7.5*s,a[2]]
        hard=max([b['hp'] for b in T if matk(b,mats)>0 and math.dist(near_box(b,seg(a,bb,b['p'])),seg(a,bb,b['p']))<=1.4] or [0])
        if hard<=780: return run(n,0,0,0,'old')
        depth=max(7.5*s,kH*Hb); hw=max(m['h'][0],m['h'][2]); rc=min(3.6,max(1.4,kr*hw)); R=rc+1.8
        a=[m['p'][0],roof,m['p'][2]]; bb=[a[0],roof-depth,a[2]]
        hp=0
        for b in T:
            if matk(b,mats)==0: continue
            c=seg(a,bb,b['p']); q=near_box(b,c); 
            if math.dist(q,c)<=rc: hp=max(hp,b['hp'])
        dmg=max(780,dm*hp)
    a=[m['p'][0],roof,m['p'][2]]; bb=[a[0],roof-depth,a[2]]
    kill=[]
    for b in B:
        if b['keep']: continue
        c=seg(a,bb,b['p']); q=near_box(b,c); dist=math.dist(q,c)
        if dist>R: continue
        k=matk(b,mats)
        if k==0: continue
        f=1 if dist<=rc else max(0,1-(dist-rc)/(R-rc))**0.9
        if dmg*f*k>=b['hp']: kill.append(b)
    km=sum(b['mass'] for b in kill if not b['prop'])
    alive=[b for b in T if b not in kill]; Hs=max(b['p'][1]+b['h'][1] for b in alive)
    pct=0.6*km/tot+0.4*(H0-Hs)/H0
    return '%d k%d dep%.1f/H%.0f rc%.1f dmg%.0f mass%.1f%% h%.1f%% -> %.1f%%'%(n,len(kill),depth,Hb,rc,dmg,100*km/tot,100*(H0-Hs)/H0,100*pct)
kH,kr,dm=map(float,sys.argv[1:4])
for n in [9,14,18,20,21,22,23,24,25,26,27,28,29,30,31,32,33,34,35,36,37,38,39]:
    try: print('old',run(n,0,0,0,'old'),' | new',run(n,kH,kr,dm,'new'))
    except Exception as e: print(n,'err',e)

import json,sys
L={x['s']:x for x in json.load(open('../perf/list2.json'))}
B={}
for l in open('bots.jsonl'):
    d=json.loads(l);r=[x for x in d['res'] if 'pct' in x];w=[x for x in r if x['win']]
    B.setdefault(d['lv'],{})[d['prof']]=(len(w),len(r),round(sum(100*x['used']/x['B'] for x in w)/len(w)) if w else None,sorted(x['pct'] for x in r))
G={}
for l in open('gate.jsonl'):
    try: g=json.loads(l);G[g['lv']]=g
    except: pass
BAND={'T':(80,90,70,80),'N':(80,90,70,80),'R':(80,90,70,80),'H':(30,50,85,95),'SH':(25,35,85,95)}
out={}
for n in sorted(B):
    t='B' if L[n].get('boss') else L[n]['tier'];lo,hi,ulo,uhi=BAND['SH' if t=='B' else t]
    c=B[n].get('casual');e=B[n].get('expert');g=G.get(n,{})
    f=100*c[0]/c[1] if c and c[1] else None
    fails=[]
    if g.get('rest',0)>0.5: fails.append('1')
    if g and g.get('best3',0)>=50: fails.append('3')
    if g and g.get('bestHalf',0)>=85: fails.append('4')
    if f is not None and not(lo<=f<=hi): fails.append('6')
    u=e[2] if e and e[2] is not None else (c[2] if c else None)
    if u is not None and not(ulo<=u<=uhi): fails.append('7')
    out[n]=dict(n=n,name=L[n]['name'],tier=t,casual=f"{c[0]}/{c[1]}" if c else None,expert=f"{e[0]}/{e[1]}" if e else None,usedC=c[2] if c else None,usedE=e[2] if e else None,best3=g.get('best3'),half=g.get('bestHalf'),rest=g.get('rest'),fails=fails,lose=[p for p in (c[3] if c else []) if p<85])
json.dump(out,open('sum.json','w'),ensure_ascii=False)
for n,o in out.items(): print(n,o['name'][:16],o['tier'],'c',o['casual'],'e',o['expert'],'u',o['usedC'],o['usedE'],'b3',o['best3'],'h',o['half'],'fail',','.join(o['fails']))

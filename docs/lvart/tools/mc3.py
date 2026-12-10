import sys,statistics
from PIL import Image
img,d1,d2=sys.argv[1:4]
a=Image.open(img).convert('RGB').load();m1=Image.open(d1).convert('RGB').load();m2=Image.open(d2).convert('RGB').load()
def lin(c):
  c=c/255; return c/12.92 if c<=0.04045 else ((c+0.055)/1.055)**2.4
def L(p): r,g,b=[lin(v) for v in p]; return 0.2126*r+0.7152*g+0.0722*b
leg=[];wall=[]
for y in range(130,780):
  for x in range(393):
    p1,p2=m1[x,y],m2[x,y]
    if sum(p2)-sum(p1)>150: leg.append(L(a[x,y]))
    else:
      r,g,b=p1
      if g>130 and b>130 and r<110 and g-r>60: wall.append(L(a[x,y]))
mL=statistics.median(leg) if leg else 0; mW=statistics.median(wall) if wall else 0
print(img.split('/')[-1],'px leg %d wall %d  Lleg %.3f Lwall %.3f  ratio %.2f'%(len(leg),len(wall),mL,mW,(max(mL,mW)+0.05)/(min(mL,mW)+0.05)))

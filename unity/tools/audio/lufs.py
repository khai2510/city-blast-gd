import wave, struct, sys, math, array
def biq(x,b,a):
    b0,b1,b2=b; a1,a2=a[1],a[2]; y=array.array('d',[0.0])*len(x); x1=x2=y1=y2=0.0
    for i,v in enumerate(x):
        o=b0*v+b1*x1+b2*x2-a1*y1-a2*y2; x2=x1;x1=v;y2=y1;y1=o; y[i]=o
    return y
def coeffs(fs):
    # BS.1770 K-weighting (pyloudnorm-style)
    G=3.999843853973347; f0=1681.974450955533; Q=0.7071752369554196
    K=math.tan(math.pi*f0/fs); Vh=10**(G/20); Vb=Vh**0.4996667741545416
    a0=1+K/Q+K*K; b=[(Vh+Vb*K/Q+K*K)/a0,2*(K*K-Vh)/a0,(Vh-Vb*K/Q+K*K)/a0]; a=[1,2*(K*K-1)/a0,(1-K/Q+K*K)/a0]
    f0=38.13547087602444; Q=0.5003270373238773; K=math.tan(math.pi*f0/fs)
    a0=1+K/Q+K*K; b2=[1,-2,1]; a2=[1,2*(K*K-1)/a0,(1-K/Q+K*K)/a0]
    return (b,a),(b2,a2)
def load(p):
    w=wave.open(p); ch=w.getnchannels(); sw=w.getsampwidth(); fs=w.getframerate(); n=w.getnframes(); raw=w.readframes(n)
    assert sw==2
    s=array.array('h'); s.frombytes(raw)
    chans=[array.array('d',(v/32768.0 for v in s[c::ch])) for c in range(ch)]
    return fs,chans,ch
def meas(p,mean=False,step=1):
    fs,chans,ch=load(p)
    (b1,a1),(b2,a2)=coeffs(fs)
    pw=None
    for x in chans:
        if step>1: pass
        y=biq(biq(x,b1,a1),b2,a2); sq=array.array('d',(v*v for v in y))
        pw=sq if pw is None else array.array('d',(u+v for u,v in zip(pw,sq)))
    n=len(pw); peak=max(max(abs(v) for v in x) for x in chans)
    if mean:
        m=sum(pw)/n; return -0.691+10*math.log10(m), 20*math.log10(peak), ch, fs, n/fs
    W=int(0.4*fs); hop=int(0.01*fs); c=[0.0]
    acc=0.0; cs=array.array('d',[0.0])
    for v in pw: acc+=v; cs.append(acc)
    best=0.0
    if n<=W: best=cs[n]/W
    else:
        for i in range(0,n-W+1,hop): best=max(best,(cs[i+W]-cs[i])/W)
    return -0.691+10*math.log10(best+1e-20), 20*math.log10(peak), ch, fs, n/fs
if __name__=='__main__':
    for p in sys.argv[1:]:
        mean = p.endswith(('menu.wav','play.wav'))
        r=meas(p,mean)
        print("%-28s %7.2f LUFS  peak %6.2f dBFS  ch%d %d %.2fs" % (p.split('/')[-1],)+r) if False else print("%-28s %7.2f  pk %6.2f  ch%d %d %.2fs" % ((p.split('/')[-1],)+r))

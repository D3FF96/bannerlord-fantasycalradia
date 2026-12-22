"""Tival woodwork, in metres, Z up. Bake the same indexed meshes for Bannerlord and Blender."""
from pathlib import Path
from math import sin, cos, pi, tau
import gzip, struct, io
import numpy as np
from PIL import Image

ROOT = Path(__file__).resolve().parent
OAK, BRASS, SLATE, STONE, LEAF, JADE, BARK, GREEN = range(8)
V = lambda *a: np.array(a, dtype=float)
def unit(v):
    assert np.linalg.norm(v) > 1e-8
    return v / np.linalg.norm(v)

def atlas():
    rng = np.random.default_rng(1284)
    h, w = 512, 256
    y,x = np.mgrid[0:h,0:w] / V(h,w)[:,None,None]
    def noise(s,t):
        data = rng.standard_normal((s,t)).astype('f')
        return np.asarray(Image.fromarray(data).resize((w,h), Image.Resampling.BICUBIC))
    patches=[]
    for i,base in enumerate([(99,62,38),(163,124,71),(43,78,66),(121,116,98),
                             (84,113,60),(148,241,179),(70,42,27),(51,84,47)]):
        grit=noise(h,w)
        stain=noise(9,6)
        tone=grit*.045 + stain*.055 + noise(54,34)*.06
        if i in (OAK,BARK):
            a=x + .015*noise(6,5)+.01*np.sin(y*18)
            for u,v in ((.37,.27),(.67,.81)):
                r=np.hypot((x-u)*1.5,(y-v)*4)
                a += (x-u)*np.exp(-45*r*r)*1.75
                tone -= .55*np.exp(-960*r*r)
            grain=np.abs(np.sin(89*a+noise(24,18)*.33))
            tone += grain*.17 - .23*(grain<.13) + noise(12,154)*.13 + noise(72,235)*.06
        if i==BRASS:
            tone += .13*noise(5,28) + .09*np.sin(x*pi) - .21*(noise(32,19)>.98)
        if i==STONE:
            tone += noise(100,50)*.115 - .34*(np.abs(noise(6,4)+noise(33,22)*.07)<.035)
        if i==SLATE:
            tone += noise(21,83)*.11 + .16*np.cos(y*6.28)
        if i in (LEAF,GREEN):
            tone += .22*(np.abs(x-.5)<.018)+.12*np.cos(60*(y-abs(x-.5)*.51))
        if i==JADE:
            tone += .20*np.cos((x-.5)*6.28)-.13*abs(2*y-1)
        patches.append(np.clip(np.array(base)[None,None,:]*(1+tone[:,:,None]),0,255).astype('uint8'))
    data=np.vstack([np.hstack(patches[i:i+4]) for i in [0,4]])
    tex=Image.fromarray(data).convert('RGBA')
    tex.save(ROOT/'tival.png')
    return tex.tobytes()

class Timber:
    def __init__(self):
        self.vertices=[];self.faces=[];self.ids={}
    def point(self,p,n,m,u,v):
        rec=tuple(round(float(x),6) for x in (*p,*n,(m%4+.035+.93*u)/4,(m//4+.025+.95*v)/2))
        if rec not in self.ids:
            self.ids[rec]=len(self.vertices)
            self.vertices.append(rec)
        return self.ids[rec]
    def pipe(self,path,radii,m,n=8,depth=1,axis=(0,1,0),twist=0):
        line=np.array(path,dtype=float)
        if np.isscalar(radii): radii=[radii]*len(line)
        assert len(radii)==len(line)
        length=np.r_[0,np.cumsum(np.linalg.norm(np.diff(line,axis=0),axis=1))]
        prev=None
        for i,(p,r) in enumerate(zip(line,radii)):
            t=unit(line[min(i+1,len(line)-1)]-line[max(i-1,0)])
            s=unit(np.cross(axis,t)); f=np.cross(t,s)
            row=[]
            for j in range(n+1):
                a=tau*j/n+pi/n+twist*i
                v=cos(a)*s+sin(a)*f*depth
                normal=unit(cos(a)*s+sin(a)*f/depth)
                row.append(self.point(p+r*v,normal,m,j/n,length[i]/length[-1]))
                if prev and j:
                    self.faces.extend([(prev[j-1],prev[j],row[j]),(prev[j-1],row[j],row[j-1])])
            if i==0 or i==len(line)-1:
                cap=[self.point(self.vertices[j][:3],t if i else -t,m,.5+.46*cos(k*tau/n),.5+.46*sin(k*tau/n)) for k,j in enumerate(row[:-1])]
                for k in range(1,n-1):
                    face=cap[0],cap[k],cap[k+1]
                    self.faces.append(face if i else face[::-1])
            prev=row
    def turned(self,x,y,profile,m,n=8):
        self.pipe([(x,y,z) for z,r in profile],[r for z,r in profile],m,n)
    def leaf(self,a,b,width,m=LEAF,axis=(0,1,0)):
        a,b=np.array(a),np.array(b)
        path=[a+(b-a)*t+np.array(axis)*width*.36*sin(pi*t) for t in (0,.23,.49,.76,1)]
        self.pipe(path,[.005,width*.76,width,width*.6,.004],m,4,.21,axis)
    def foot(self,x):
        self.turned(x,0,[(-.34,.4),(.08,.4),(.16,.33),(.21,.32)],STONE)
        self.turned(x,0,[(.19,.33),(.24,.35),(.3,.28),(.53,.235),(.62,.27)],STONE)
        self.turned(x,0,[(.53,.26),(.58,.29),(.62,.29),(.69,.2)],BRASS)
        self.turned(x,0,[(.62,.21),(.81,.21),(.9,.165)],BARK)
        for z in (.73,.82):
            self.turned(x,0,[(z,.225),(z+.027,.222)],BRASS)
    def gem(self,z,r):
        self.turned(0,0,[(z-r*1.72,.012),(z-r*.33,r),(z+r*.6,r*.87),(z+r*1.21,.025)],JADE)
        for side in (-1,1):
            self.pipe([(0,0,z-r*1.85),(side*r*1.15,0,z-r*.34),(side*r*1.02,0,z+r*.61),(0,0,z+r*1.4)],r*.12,BRASS,5)
        for h in (-1.9,1.31):
            self.turned(0,0,[(z+r*h,r*.27),(z+r*(h+.16),r*.29)],BRASS)
    def gate(self):
        for d in (-1,1):
            x=d*1.86
            self.foot(x)
            def curve(pts,y=0):return [(d*u,y,z) for u,z in pts]
            self.pipe(curve([(1.86,.64),(1.88,1.4),(1.78,2.28),(1.56,2.91),(1.17,3.43),(.52,3.93),(0,4.52)]),
                      [.19,.157,.18,.16,.135,.11,.08],OAK,10,1.32)
            self.pipe(curve([(1.84,.85),(1.7,1.44),(1.55,2.34),(1.34,2.89),(.96,3.28),(.29,3.77),(0,4.07)]),
                      [.11,.079,.084,.085,.075,.05,.035],BARK,8)
            self.pipe(curve([(1.86,1.15),(2.09,2.0),(2.16,2.68),(2.07,3.13),(1.85,3.56),(1.59,3.82)]),
                      [.07,.122,.11,.088,.055,.01],OAK,8)
            # Curved eaves, brass ribs and inlaid twin vines on both faces.
            roof=[(2.55,3.49),(2.12,3.36),(1.72,3.44),(1.27,3.66),(.76,3.98),(.32,4.38),(0,4.91)]
            self.pipe(curve(roof),[.035,.13,.14,.15,.15,.15,.08],SLATE,8,2.85)
            for k in (-1,1):
                self.pipe([(d*u,k*y,z-.055) for (u,z),y in zip(roof,[.07,.35,.37,.407,.407,.41,.19])],.039,BRASS,6)
                self.pipe(curve([(1.86,.77),(1.93,1.45),(1.72,2.26),(1.62,2.68),(1.42,3.09),(1.09,3.46),(.4,4.08)],k*.205),.024,BRASS,5)
                self.pipe(curve([(1.86,1.06),(1.72,1.56),(1.84,2.1),(2.04,2.5),(2.13,2.91),(2.01,3.27)],k*.12),.033,BRASS,5)
                for i,(a,z,du,dz) in enumerate([(1.83,1.08,-.28,.53),(1.81,1.38,.29,.45),(1.8,1.81,-.33,.57),
                    (1.84,2.13,.37,.51),(1.65,2.55,.29,.58),(1.52,2.82,-.46,.21),(1.41,3.16,.22,.46),
                    (2.12,3.36,.41,.4),(1.94,3.46,-.04,.57),(.72,4.1,.02,.57),(.32,4.43,.14,.54)]):
                    self.pipe([(a*d,0,z),(a*d,k*.245,z),(d*(a+.3*du),k*.272,z+.3*dz)],.019,BRASS,5,axis=(1,0,0))
                    self.leaf((a*d,k*.235,z),((a+du)*d,k*.25,z+dz),.113,LEAF if i%2 else GREEN,(0,k,0))
                # Individual overlapping scallops of the copper roof
                for a,b in zip(roof,roof[1:]):
                    a,b=V(*a),V(*b)
                    for t in (0,.33,.66):
                        u,z=a+(b-a)*t
                        self.leaf((d*u,0,z+.135),(d*(u+.10),k*.49,z-.1),.115,SLATE,(0,0,1))
            self.pipe(curve([(0,3.58),(.3,3.65),(.64,3.83),(.78,4.0)]),.031,BRASS,6)
            self.pipe(curve([(0,3.43),(.37,3.72),(.47,4.05),(.39,4.48),(0,5.23)]),[.034,.058,.066,.049,.008],BRASS,7)
        self.turned(0,0,[(3.22,.023),(3.69,.027)],BRASS)
        self.gem(3.12,.151)
        self.gem(4.16,.226)
        self.turned(0,0,[(4.79,.11),(4.97,.115),(5.48,.008)],BRASS)
    def lantern(self):
        self.foot(0)
        self.turned(0,0,[(.71,.19),(1.09,.135),(1.5,.115),(1.8,.16),(1.92,.28)],OAK,10)
        self.turned(0,0,[(1.84,.24),(1.97,.36),(2.04,.27)],SLATE,10)
        self.turned(0,0,[(1.94,.361),(1.99,.362)],BRASS,10)
        self.gem(2.4,.202)
        self.turned(0,0,[(2.66,.19),(2.71,.46),(2.79,.41),(2.97,.18),(3.25,.04)],SLATE,10)
        self.turned(0,0,[(2.69,.448),(2.73,.46)],BRASS,10)
        self.turned(0,0,[(3.11,.104),(3.21,.089),(3.58,.005)],BRASS)
        for i in range(8):
            a=tau*i/8
            def p(r,z,da=0):return (r*cos(a+da),r*sin(a+da),z)
            axis=p(1,0,pi/2)
            self.pipe([p(.19,.81),p(.18,1.04,.27),p(.136,1.52,.62),p(.31,1.94,.79)],.021,BRASS,5,axis=axis)
            self.pipe([p(.19,1.72),p(.355,2.06),p(.369,2.34),p(.28,2.59),p(.19,2.77)],.028,OAK,6,axis=axis)
            self.leaf(p(.18,1.63),p(.44,2.17),.099,GREEN,p(1,0))
            self.leaf(p(.105,3.12),p(.55,2.68),.168,SLATE,p(1,.14))
            self.leaf(p(.115,3.08),p(.235,3.44),.065,LEAF,p(1,0))
            self.pipe([p(.55,2.68),p(.31,2.87),p(.086,3.17)],.019,BRASS,5,axis=axis)
    def bake(self):
        vertices=np.array(self.vertices,'<f4')
        faces=np.array(self.faces,'<i4')
        a,b,c=vertices[faces,:3].transpose(1,0,2)
        assert np.isfinite(vertices).all() and len(vertices)<65535
        assert np.all(np.linalg.norm(np.cross(b-a,c-a),axis=1)>1.e-8)
        assert vertices[:,6:].min()>0 and vertices[:,6:].max()<1
        print(len(vertices),'corners',len(faces),'triangles')
        return struct.pack('<ii',len(vertices),len(faces))+vertices.tobytes()+faces.tobytes()

if __name__=='__main__':
    buf=io.BytesIO()
    buf.write(atlas())
    for method in (Timber.gate,Timber.lantern):
        t=Timber()
        method(t)
        buf.write(t.bake())
    (ROOT/'tival.gz').write_bytes(gzip.compress(buf.getvalue(),compresslevel=7,mtime=0))


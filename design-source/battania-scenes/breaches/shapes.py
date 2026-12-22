"""Original invasion landmarks. Z up, metres. Map LODs, battle landmarks and flank markers."""
from pathlib import Path
from math import sin, cos, pi, tau
import gzip, struct, io, sys, json
import numpy as np
from PIL import Image
ROOT = Path(__file__).resolve().parent
sys.path.insert(0,str(ROOT.parent/'tival'))
from carve import Timber, V, unit

BASALT, COPPER, CRUST, FIRE, LIMESTONE, IRON, VERDIGRIS, WISP = range(8)

def atlas():
    rng=np.random.default_rng(59)
    h,w=256,128
    y,x=np.mgrid[0:h,0:w]/V(h,w)[:,None,None]
    def noise(hh,ww):
        return np.asarray(Image.fromarray(rng.standard_normal((hh,ww)).astype('f')).resize((w,h),Image.Resampling.BICUBIC))
    patches=[]
    for i,c in enumerate([(55,42,44),(184,102,44),(103,36,22),(255,114,10),
                          (137,152,145),(45,60,68),(70,126,116),(94,245,226)]):
        cracks=np.abs(noise(6,5)+noise(22,11)*.19+noise(60,40)*.066)
        grit=noise(256,128)*.095+noise(48,22)*.075+noise(8,5)*.11
        tone=1+grit
        if i in (BASALT, LIMESTONE):
            tone-=.36*(cracks<.053)+.15*(noise(55,30)<-.9)
            tone+=.08*np.sin(y*91+noise(4,4)*2)
        elif i in (FIRE,WISP):
            tone=1.35+grit*.4+.46*np.sin(23*x+3*noise(4,3)+y*6)+.25*np.sin(y*11)
        elif i==CRUST:
            tone+=1.4*(cracks<.19)+2.4*(cracks<.067)
        else:
            tone+=.19*np.sin(3.14*x)-.32*(noise(19,12)>.95)+.11*noise(6,50)
        rgb=np.array(c)[None,None,:]*tone[:,:,None]
        if i==FIRE:
            rgb[:,:,0]=np.maximum(rgb[:,:,0],226)
            rgb[:,:,1]+=75*(tone>1.55)
        patches.append(np.clip(rgb,0,255).astype('uint8'))
    tex=Image.fromarray(np.vstack([np.hstack(patches[i:i+4]) for i in (0,4)])).convert('RGBA')
    tex.save(ROOT/'Breaches.png')
    return tex.tobytes()

class Site(Timber):
    def hoop(self,z,r,a,b,m,thick,n=24,y=0):
        self.pipe([(r*sin(t),y,z+r*cos(t)) for t in np.linspace(a,b,n+1)],thick,m,6)
    def disk(self,z,r,y,m,n):
        for d in (-1,1):
            normal=(0,d,0)
            face_y=y+d*.025
            center=self.point((0,face_y,z),normal,m,.5,.5)
            ring=[self.point((r*cos(t),face_y,z+r*sin(t)),normal,m,.5+.49*cos(t),.5+.49*sin(t))
                  for t in (tau*i/n for i in range(n))]
            for i,k in enumerate(ring):
                a=(center,ring[i-1],k)
                self.faces.append(a if d<0 else a[::-1])
    def fang(self,x,y,z,d,r,h,m=CRUST):
        self.pipe([(x,y,z),(x+d*.4*r,y,z+h*.38),(x+d*1.35*r,y,z+h*.76),
                   (x+d*2.7*r,y,z+h)], [r,r*.81,r*.42,.015],m,7)
    def ash(self,detail):
        self.turned(0,0,[(-.74,4.2),(.56,3.98),(.89,3.45)],BASALT,12 if detail else 8)
        self.disk(4.21,2.95,0,FIRE,40 if detail else 12)
        self.hoop(4.21,3.18,0,tau,BASALT,.49,34 if detail else 12)
        for d in (-1,1):
            self.pipe([(3*d,0,.2),(3.4*d,0,2.6),(3.5*d,0,5),(3.04*d,0,7.36),(3.58*d,0,9.33)],
                      [.97,.79,.64,.37,.025],CRUST,9 if detail else 5)
            self.fang(d*3.48,0,2.6,d,.66,3.59,BASALT)
            self.fang(d*3.12,0,5.87,-d,.48,2.67,BASALT)
        self.turned(0,0,[(6.46,.04),(7.52,.83),(8.73,.02)],COPPER,5)
        if not detail:
            return
        self.turned(0,0,[(.19,4.16),(.27,4.17),(.35,4.07)],CRUST,12)
        self.turned(0,0,[(.49,4.02),(.58,4.09),(.67,3.9)],COPPER,12)
        for side in (-1,1):
            self.hoop(4.21,2.88,0,tau,COPPER,.115,44,side*.44)
            self.hoop(4.21,3.37,0,tau,CRUST,.084,44,side*.42)
            # Uneven radial masonry, inlaid wedges, and a suspended split seal.
            for j in range(24):
                t=tau*j/24
                def at(rad,da,dy):return (rad*sin(t+da),side*dy,4.21+rad*cos(t+da))
                self.pipe([at(2.94,-.09,.45),at(3.19,0,.54),at(2.94,.09,.45)],.061,COPPER,5)
                self.pipe([at(3.54,0,.26),at(3.18,0,.62),at(2.79,0,.47)],
                          [.055,.131,.028],FIRE if j%3==0 else BASALT,5)
                if j%3==0:
                    self.pipe([at(2.87,0,.46),at(2.42,.02,.37),at(1.95,.11,.21)],
                              [.16,.105,.006],BASALT,6)
            for k in range(5):
                t0=tau*k/5
                ts=np.linspace(0,1,16)
                self.pipe([((2.72-2.27*q)*sin(t0+q*1.85),side*(.04+q*.17),4.21+(2.72-2.27*q)*cos(t0+q*1.85))
                           for q in ts], [.06+.14*sin(q*pi) for q in ts],CRUST,5,.25)
            self.pipe([(0,side*.36,2.54),(-.58,side*.36,4.16),(0,side*.36,5.88),(.58,side*.36,4.16),(0,side*.36,2.54)],
                      .118,BASALT,6)
            self.turned(0,side*.41,[(3.01,.01),(4.18,.27),(5.33,.01)],BASALT,6)
            self.turned(0,side*.66,[(7.01,.01),(7.59,.34),(8.12,.01)],FIRE,6)
        for j in range(16):
            t=tau*j/16
            x,y=3.62*cos(t),3.62*sin(t)
            if abs(y)<1.22:continue
            self.fang(x,y,.49,1 if x>0 else -1,.31,1.1+.65*(j%3),BASALT)
            self.fang(x*.90,y,.58,-1 if x>0 else 1,.16,1.0,CRUST)
        for d in (-1,1):
            for h,x,r in ((1.38,3.2,1.02),(2.12,3.34,.9),(5.82,3.35,.67),(6.37,3.29,.55)):
                self.turned(d*x,0,[(h,r),(h+.12,r*1.04),(h+.21,r)],COPPER,9)
            for k in range(10):
                self.pipe([(d*(3.28+.31*sin(k*.5)),y,1.53+k*.39+dy)
                           for y,dy in [(-.68,-.19),(-.91,0),(-.68,.22),(-.45,0),(-.68,-.19)]],.055,IRON,5,axis=(1,0,0))

    def dead(self,detail):
        n=8
        self.turned(0,0,[(-.85,3.63),(.57,3.58),(.9,3.12),(1.2,2.82)],LIMESTONE,n)
        self.turned(0,0,[(1.11,2.63),(2.93,2.5),(3.33,2.11)],IRON,n)
        self.turned(0,0,[(3.01,2.23),(3.35,2.72),(3.64,2.67)],LIMESTONE,n)
        self.turned(0,0,[(3.52,1.25),(5.04,1.53),(6.61,1.23)],WISP,8)
        for j in range(6):
            a=tau*j/6
            x,y=2.15*cos(a),2.15*sin(a)
            self.turned(x,y,[(3.43,.34),(6.65,.32)],LIMESTONE,7 if detail else 4)
            if not detail:continue
            for z in (3.53,3.87,5.87,6.19):
                self.turned(x,y,[(z,.39),(z+.12,.44),(z+.2,.35)],VERDIGRIS)
            def p(da,z,r=2.16):return (r*cos(a+da),r*sin(a+da),z)
            for d in (-1,1):
                self.pipe([p(0,5.36),p(.14*d,5.97),p(.52*d,6.45)],.14,LIMESTONE,6,axis=(cos(a),sin(a),0))
            self.pipe([p(0,4.35,2.47),p(0,5.11,2.5),p(0,5.72,2.47)],[.01,.132,.01],WISP,5)
        self.turned(0,0,[(6.44,2.72),(6.8,2.8),(7.01,2.4)],LIMESTONE,n)
        self.turned(0,0,[(6.95,2.55),(7.91,1.11),(9.93,.11)],VERDIGRIS,n)
        self.turned(0,0,[(9.28,.15),(9.79,.44),(10.88,.013)],WISP,5)
        if not detail:return
        for z,r in [(.29,3.69),(.64,3.49),(1.01,3.09),(2.78,2.61),(3.38,2.78),(6.47,2.78),(6.79,2.84),(7.29,2.15),(7.93,1.19),(8.65,.82)]:
            self.turned(0,0,[(z,r),(z+.125,r)],VERDIGRIS if z<7 else IRON,n)
        for j in range(8):
            a=tau*(j+.5)/8
            def p(r,z,da=0):return (r*cos(a+da),r*sin(a+da),z)
            x,y,z=p(2.95,.39)
            self.turned(x,y,[(z,.53),(1.44,.52),(2.66,.35),(3.55,.29),(4.1,.014)],LIMESTONE,5)
            self.turned(x,y,[(2.53,.39),(2.72,.46),(2.84,.34)],IRON,6)
            self.pipe([p(3.41,1.1),p(3.35,1.84),p(3.3,2.44)],[.02,.16,.02],WISP,5)
            self.pipe([p(2.65,6.97),p(1.12,7.96),p(.19,9.85)],.105,IRON,6)
            self.pipe([p(2.36,6.77),p(2.52,7.73),p(2.45,8.48)],[.28,.18,.01],LIMESTONE,6)
            for d in (-1,1):
                self.pipe([p(2.57,1.08,.38+d*.21),p(2.56,2.02,.38+d*.19),p(2.52,2.68,.38)],.107,LIMESTONE,5)
            self.pipe([p(2.54,1.19,.38),p(2.54,1.97,.38),p(2.54,2.52,.38)],[.02,.146,.02],WISP,5)
            for z in (1.3,1.72,2.2,2.95):
                self.turned(x,y,[(z,.53-.062*(z-1.3)),(z+.074,.53-.062*(z-1.3))],VERDIGRIS,5)
        for j in range(12):
            t=tau*j/12
            self.pipe([(1.57*cos(t),1.57*sin(t),3.5),(1.7*cos(t+.28),1.7*sin(t+.28),5.14),
                       (1.52*cos(t+.61),1.52*sin(t+.61),6.5)],.077,IRON,5)
    def flank(self,ash):
        rock,trim,glow=(BASALT,COPPER,FIRE) if ash else (LIMESTONE,IRON,WISP)
        self.turned(0,0,[(-.61,1.03),(.44,1),(.58,.8),(.96,.75)],rock,8)
        for z,r in ((.35,1.03),(.74,.82),(1.01,.79)):
            self.turned(0,0,[(z,r),(z+.1,r)],trim)
        if ash:
            for d in (-1,1):
                self.fang(d*.38,0,.87,d,.46,3.2,CRUST)
                self.fang(d*.65,0,.69,d,.31,1.81,BASALT)
        else:
            self.turned(0,0,[(1,.69),(2.17,.54),(2.33,.82),(2.55,.74)],LIMESTONE)
            for i in range(4):
                x,y=cos(i*pi/2)*.62,sin(i*pi/2)*.62
                self.turned(x,y,[(2.33,.16),(3.42,.12),(3.93,.01)],IRON,5)
            self.turned(0,0,[(3.43,.84),(3.51,.91),(4.36,.015)],VERDIGRIS,8)
        h=2.27 if ash else 3.03
        self.turned(0,0,[(h-1.23 if ash else h-.55,.03),(h,.52),(h+.95 if ash else h+.55,.02)],glow,6)

names=['AshMap','GraveMap','AshBreach','GraveBeacon','AshWard','GraveWard']
if __name__=='__main__':
    buf=io.BytesIO()
    buf.write(atlas())
    counts={}
    for i,name in enumerate(names):
        s=Site()
        if i<4:(s.ash if i%2==0 else s.dead)(i>=2)
        else:s.flank(i==4)
        counts[name]=len(s.faces)
        buf.write(s.bake())
    (ROOT/'Breaches.gz').write_bytes(gzip.compress(buf.getvalue(),compresslevel=7,mtime=0))
    print(counts)


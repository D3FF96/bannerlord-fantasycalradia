"""Ash caldera and sunken cloister kit. Uses the same 512px atlas as the breach."""
from shapes import Site, ROOT, BASALT, CRUST, FIRE, LIMESTONE, IRON, VERDIGRIS, WISP, COPPER
from math import sin, cos, pi, tau
import gzip

class Arena(Site):
    def caldera(self):
        for j in range(7):
            x=(j-3)*1.1
            y=.44*cos(j*1.7)
            h=[3.5,6.1,4,8.4,6.5,4.8,2.4][j]
            r=.66+(j%3)*.14
            d=1 if j>=3 else -1
            self.turned(x,y,[(-1.5,r*1.45),(.66,r*1.18),(1.05,r)],BASALT,6)
            self.fang(x,y,.4,d,r,h,CRUST if j%3==1 else BASALT)
            self.fang(x,y-.7,.22,-d,.38,h*.46,CRUST)
            self.fang(x,y-.96,-.08,d,.21,h*.27,FIRE)
            if j%2==1:
                for z in [1.01,1.27]:
                    self.turned(x+d*.12,y,[(z,r*1.05),(z+.13,r*1.07)],COPPER,7)
        for k in range(3):
            self.pipe([(-3.3,-1.05,.86+k*.13),(-1.84,-1.26,.32+k*.1),(-.3,-1.43,.68+k*.1),
                       (1.3,-1.33,.26+k*.1),(3.25,-1,.58+k*.14)],.058,FIRE,5)
    def cloister(self):
        for d in (-1,1):
            x=3.0*d
            self.turned(x,0,[(-1.5,1.21),(.68,1.13),(.97,.91),(1.25,.84),(1.47,.66),
                             (5.28,.6),(5.5,.87),(5.82,.96),(6.1,.78),(7,.5),(8.33,.02)],LIMESTONE,8)
            for z,r in [(.41,1.19),(1.17,.92),(1.55,.69),(5.16,.68),(5.64,1),(6.3,.77)]:
                self.turned(x,0,[(z,r),(z+.093,r)],VERDIGRIS,8)
            for k in range(6):
                a=tau*k/6
                self.turned(x+.6*cos(a),.6*sin(a),[(1.42,.15),(5.34,.12)],IRON,5)
            self.pipe([(x,-.74,2),(x,-.75,3.8),(x,-.72,4.93)],[.01,.22,.02],WISP,6)
            for y,r,m in [(0,.53,LIMESTONE),(-.46,.11,VERDIGRIS),(.46,.11,VERDIGRIS)]:
                self.pipe([(d*3,y,5.53),(d*2.7,y,6.61),(d*1.76,y,7.77),(0,y,8.95)],r,m,8)
            self.pipe([(d*2.56,0,5.48),(d*2.12,0,6.12),(d*1.33,0,6.88),(0,0,7.7)],.135,IRON,6)
            for j in range(5):
                x0=abs(x)-j*.58
                h=6.21+j*.8
                self.turned(d*x0,0,[(h-.4,.19),(h+.26,.25),(h+1,.02)],VERDIGRIS,5)
        self.turned(0,0,[(6.71,.045),(7.81,.59),(9.05,.39),(10.17,.01)],IRON,6)
        self.turned(0,0,[(4.12,.01),(5.47,.55),(6.88,.01)],WISP,6)
        self.hoop(5.47,1.06,0,tau,VERDIGRIS,.085,18)
    def seal(self,ash):
        trim,glow,rock=(COPPER,FIRE,BASALT) if ash else (VERDIGRIS,WISP,LIMESTONE)
        n=6 if ash else 8
        self.turned(0,0,[(-1,1.35),(.21,1.34),(.39,1.15),(.56,1.05),(.71,.95)],rock,n)
        for z,r in ((.22,1.37),(.48,1.19),(.73,1.02)):
            self.turned(0,0,[(z,r),(z+.082,r)],trim,n)
        self.turned(0,0,[(.82,.05),(1.58,.46),(2.32,.015)],glow,n)
        for a,b,r in [(0,tau,1.04),(0,tau,1.45)]:
            self.hoop(3.43,r,a,b,trim,.095,24)
        for j in range(n*2):
            t=tau*j/(n*2)
            def p(r,dt=0):
                return (r*sin(t+dt),0,3.43+r*cos(t+dt))
            self.pipe([p(.96),p(1.31),p(1.85 if j%2==0 else 1.53)],[.056,.164,.015],glow,5)
            if j%2==0:
                self.pipe([p(.24),p(.65,.39 if ash else 0),p(.97,.58 if ash else 0)],[.08,.16,.026],glow,6)
        self.turned(0,0,[(3.01,.01),(3.42,.33),(3.85,.01)],glow,6)

if __name__=='__main__':
    buf=bytearray()
    for name in ['Caldera','Cloister','CinderSeal','BellSeal']:
        mesh=Arena()
        if name=='Caldera': mesh.caldera()
        elif name=='Cloister': mesh.cloister()
        else: mesh.seal(name=='CinderSeal')
        print(name)
        buf.extend(mesh.bake())
    (ROOT/'Arenas.gz').write_bytes(gzip.compress(buf,mtime=0))

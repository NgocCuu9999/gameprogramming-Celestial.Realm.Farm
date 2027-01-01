"""Original sprites for the journal and garden. Side 96, two movement frames per animal."""
from math import cos, sin, pi
from pixel import Canvas
from creatures import eyes, MONSTERS

GOLD, JADE, NIGHT, CREAM, RED = 'F2B83B', '36ACA2', '25395C', 'F7EBCA', 'D64545'
COLORS = ('F7CF94', '35B995', 'E9EAED', '71BD6A', 'F05237', 'F7B332')


def streak(c, pts, size, color):
    c.stroke(pts, size, color, 'even', line='soft')


def jewel(c, x, y, r, colour):
    c.facet([(x, y-r), (x+r*.8, y), (x, y+r), (x-r*.8, y)], .55, colour)
    c.facet([(x, y-r*.82), (x+r*.55, y), (x, y+r*.52)], .86, colour, None)


def crown(c, x, y, color, size=1.):
    """Three gold points on a band. Every face is convex, as facet() needs."""
    at = lambda dx, dy: (x + dx*size, y + dy*size)
    for d in (-1,1): c.facet([at(15*d,-1), at(18*d,-15), at(4*d,-3)], .56, GOLD)
    c.facet([at(-8,-2), at(0,-20), at(8,-2)], .66, GOLD)
    c.facet([at(-15,1), at(15,1), at(16,-5), at(-16,-5)], .5, GOLD)
    for d in (-1,0,1): c.ball(*at(17*d,(-20 if d == 0 else -15)),2*size,None,CREAM)
    jewel(c,x,y-4*size,5*size,color)


def pet(c, k, frame, grown=False):
    fur = COLORS[k]
    h = 4 if frame else -3
    if k == 0:
        # The fox grows a fan of nine separate white-tipped tails.
        for n in range(9 if grown else 1):
            a = n * pi / 9 + .16
            tx, ty = ((48 + 45*cos(a), 62-53*sin(a)) if grown else (90, 22+h))
            c.stroke([(48,72),(tx*.75+16,ty*.5+34),(tx,ty)], 8 if grown else 14, 'FAAB59', 'leaf', vein=.12)
            c.stroke([(tx*.84+8,ty*.82+12),(tx,ty)], 4.5 if grown else 7, CREAM, 'leaf',line=None)
    elif k == 1:
        c.stroke([(28,64),(63,78),(81,65),(72,45),(85,26+h)], 10, fur,'round',vein=.18)
        c.stroke([(37,69),(64,73),(77,60)], 3.4, CREAM,'even',line=None)
        for x,y in [(66,79),(81,68),(79,50),(84,32+h)]:
            c.leaf(x,y,-.9,13,4,GOLD)
        for d in (-1,1):
            x = 36+d*10
            streak(c, [(x,37),(x+6*d,20),(x+4*d,8)], 3, GOLD)
            streak(c, [(x+6*d,20),(x+14*d,12)], 2,GOLD)
    elif k == 2:
        streak(c, [(65,69),(86,56),(80,33+h),(73,40+h)], 5, NIGHT)
        streak(c, [(67,65),(82,55),(82,44+h)], 4, 'D9DAE2')
    elif k == 3:
        c.ball(58,56,31,28,'2B7762')
        for x,y,r in [(55,48,14),(40,40,8),(74,42,9),(75,61,10),(54,67,8)]:
            c.ball(x,y,r,r*.91,'48AF78', line='soft')
        c.ball(58,71,33,7,GOLD)
    elif k == 4:
        for i in range(3):
            c.stroke([(53,65),(68+i*5,77-i*7),(91-i*3,65-i*15+h)], 6, [GOLD,RED,'FF8931'][i],vein=.2)
        for d in (-1,1):
            for t in range(4):
                c.stroke([(45,56),(45+d*(22+3*t), 39+t*6+h),(45+d*(34+t*3),14+t*11+2*h)], 6, [RED,'F26E31',GOLD,CREAM][t])
        for x in (28,40,52): c.stroke([(37,41),(x,13)],5,GOLD)
    else:
        for side in (-1,1):
            c.ball(49+side*18,36+h,15,24,'BDEEF8',turn=-side*.6)
            c.ball(51+side*21,43+h,12,14,'F9FFFF',turn=-side*.5)
        c.ball(62,64,23,16,GOLD)
        for x in (57,71): streak(c, [(x-2,50),(x+1,60),(x-2,77)],3,NIGHT)
        for d in (-1,1):
            streak(c,[(34+d*7,39),(34+d*14,22+h)],1.4,NIGHT)
            c.ball(34+d*14,22+h,3,None,RED)
    if k in (0,2,3,4):
        if k != 3: c.ball(48,64,22,17,fur)
        for x in (33,58):
            c.ball(x,79+(h*.5 if x==33 else -h*.5),8,6,CREAM if k!=3 else fur)
    y = 48 if k not in (3,5) else 58
    x = 37 if k != 3 else 25
    if k == 0:
        for d in (-1,1):
            c.facet([(x+8*d,y-12),(x+22*d,y-34),(x+23*d,y)],.58,fur)
            c.facet([(x+13*d,y-13),(x+20*d,y-27),(x+20*d,y-5)],.6,'E88486',None)
    if k == 2:
        for d in (-1,1):
            c.ball(x+17*d,y-14,9,10,NIGHT)
            c.ball(x+17*d,y-14,6,6,'F1B396')
    c.ball(x,y,23 if k!=3 else 19,19 if k!=3 else 16,fur)
    if k in (0,1,2):
        c.ball(x,y+9,17,9,CREAM,line=None,gloss=False)
        c.ball(x-2,y+6,3,2.3,NIGHT,line=None)
    if k==2:
        for dx in (-10,0,10):
            streak(c,[(x+dx,y-16),(x+dx,y-10)],1.8,NIGHT)
        for d in (-1,1):
            for dy in (2,7): streak(c,[(x+d*21,y+dy),(x+d*15,y+dy-2)],1.5,NIGHT)
    if k in (0,1,4): jewel(c,x,y-10,4.5, 'E54640' if k==0 else GOLD)
    if k==4: c.facet([(x-7,y+4),(x+4,y+4),(x-3,y+11)],.6,GOLD)
    eyes(c,x-1,y,9,3.8,'teal' if k==0 else 'white')
    if grown: crown(c,x,y-13,'F45444' if k<4 else JADE,.72)
    if k!=3:
        streak(c,[(x-9,y+16),(x+1,y+19),(x+14,y+15)],2,'E34537')
        c.ball(x+2,y+20,4,None,GOLD)
    else: jewel(c,58,49,7,'5DE4CE')


def equipment(c,k):
    if k == 0:
        streak(c,[(16,80),(39,57)],4,'465F9D')
        c.facet([(30,56),(72,14),(87,9),(81,24),(40,66)],.72,'60D6DD')
        c.facet([(35,60),(84,12),(41,64)],.91,'DFFFFA')
        streak(c,[(19,52),(33,62),(46,75)],3,GOLD)
        jewel(c,34,61,7,'EA5459')
        c.ball(14,82,5,5,GOLD)
    elif k==1:
        steel, plate = '3C6388', '6C97BC'
        for d in (-1,1):
            c.facet([(48+17*d,16),(48+30*d,21),(48+44*d,57),(48+27*d,64),(48+16*d,38)],.5,steel)
            streak(c,[(48+42*d,54),(48+28*d,60)],3,GOLD)
        c.facet([(31,50),(65,50),(77,84),(19,84)],.5,steel)
        for d in (-1,1): c.lines([((48+d*(9+4*n),56),(48+d*(11+8*n),82)) for n in range(3)],steel,1)
        c.facet([(40,53),(56,53),(60,85),(36,85)],.55,'A23939')
        for y in (63,74): jewel(c,48,y,4,GOLD)
        streak(c,[(19,84),(48,86),(77,84)],2.4,GOLD)
        c.facet([(33,13),(63,13),(68,30),(65,52),(31,52),(28,30)],.55,steel)
        for row in range(3):
            for n in range(4): c.ball(33.5+n*9.7+(row%2)*1.5-.7,45-row*8,5.4,5,plate,line='soft')
        for d in (1,-1): streak(c,[(48+15*d,14),(48+4*d,30),(48-9*d,46)],2.8,CREAM)
        for d in (-1,1):
            c.ball(48+25*d,22,12,9,plate,turn=24*d)
            streak(c,[(48+14*d,26),(48+26*d,31),(48+36*d,29)],2,GOLD)
        streak(c,[(29,50),(48,53),(67,50)],4.2,'A23939')
        jewel(c,48,51,7,GOLD)
    elif k==2:
        c.ball(48,37,19,22,'36AA8A')
        for n in range(3):
            y=47+n*11
            c.facet([(18-n*3,y),(78+n*3,y),(83+n*3,y+10),(13-n*3,y+10)],.59,[GOLD,JADE,'CB474A'][n])
        jewel(c,48,34,11,'9CEDC6')
    elif k==3:
        c.ball(48,20,10,11,GOLD)
        c.ball(48,77,8,9,'DE6653')
        c.ball(48,48,24,29,GOLD)
        c.ball(48,68,32,8,'D58733')
        jewel(c,48,45,12,JADE)
        streak(c,[(26,54),(46,59),(70,54)],2,CREAM)
    elif k==4:
        p=[(48+42*cos(a*pi/16),53-40*sin(a*pi/16)) for a in range(17)]
        c.facet([(48,80)]+p,.58,JADE)
        for i in range(0,17,2): streak(c,[(48,81),p[i]],1.6,CREAM if i in (0,16) else '177C72')
        streak(c,p,2,GOLD)
        jewel(c,48,72,8,'F8B640')
    elif k==5:
        c.ball(48,48,36,36,GOLD)
        c.ball(48,48,29,29,'558CD7')
        c.ball(48,48,22,22,'90EBD7')
        for a in range(8): c.ball(48+32*cos(pi*a/4),48+32*sin(pi*a/4),3,3,'C75032')
        jewel(c,48,48,13,CREAM)

def person(c,k):
    robe = ['CB6741','328887','535E81','5865AE','5BA082','B35960','6962AC'][k]
    hair = ['3A2634','35234C','8F97A7','202B46','432543','593021','25384A'][k]
    for d in (-1,1):
        c.ball(48+d*8,84,8,4,NIGHT)
        c.ball(48+d*16,64,9,12,robe)
    c.facet([(37,45),(59,45),(68,81),(28,81)],.57,robe)
    for d in (-1,1): streak(c,[(48+d*8,51),(48-d*5,67)],2,CREAM)
    streak(c,[(34,67),(62,67)],2.6,NIGHT)
    jewel(c,48,67,4,GOLD)
    if k in (0,3): streak(c,[(17,84),(23,24)],2,GOLD)
    if k==3: c.facet([(12,36),(19,5),(29,36)],.65,JADE)
    if k==2: streak(c,[(19,78),(21,49)],3,NIGHT); streak(c,[(11,47),(32,48)],6,'92A6AE')
    c.ball(48,33,23,22,hair)
    c.ball(48,38,19,16,'F4BE95')
    c.ball(48,13,10,8,hair)
    streak(c,[(39,17),(58,17)],2,GOLD)
    c.stroke([(57,23),(42,25),(27,37)],7,hair,'round')
    c.stroke([(52,22),(62,28),(68,46)],6,hair,'leaf')
    eyes(c,48,39,8,2.6,'black')
    c.ball(48,47,3,1,RED,line=None)
    if k==0:
        c.facet([(12,27),(46,5),(86,27),(45,33)],.54,'D19345')
        streak(c,[(16,27),(49,30),(82,27)],2,GOLD)
    if k in (0,2): c.stroke([(37,47),(49,53),(55,62)],6,hair)
    if k==1: jewel(c,65,21,7,'F4828F')


def item(c,k):
    if k==35:
        crystal = ['A15CCB','EC8141','F6BE42']
        for n in range(3):
            x=18+n*16
            c.stroke([(x,73),(x+9,42),(x+35,8+n*7)],12,crystal[n],vein=.25)
        c.ball(37,62,26,24,'584878')
        for x,y in ((28,62),(50,70),(41,51)): jewel(c,x,y,8,'FF9A48')
    elif k==36:
        streak(c,[(15,78),(67,20)],4,'B87838')
        c.facet([(48,20),(75,14),(85,21),(70,44)],.63,'92B5BB')
        streak(c,[(53,19),(75,17)],2,CREAM)
    elif k==37:
        c.ball(27,49,20,18,'299A99')
        c.ball(27,49,14,12,CREAM)
        c.stroke([(51,61),(66,56),(81,34)],6,'4DBEA8','even')
        c.ball(81,34,8,5,GOLD,turn=.7)
        c.facet([(22,33),(64,33),(59,77),(22,77)],.53,JADE)
        c.ball(43,33,21,5,'90DBE8')
        jewel(c,43,56,9,'FFF0AA')
    elif k==38:
        c.ball(48,48,24,33,'CF8533')
        c.ball(48,48,19,27,CREAM)
        for x in (29,48,66): c.ball(x,47,12,12,'D9533A')
        c.facet([(14,48),(82,48),(70,78),(26,78)],.52,'DCA54E')
        for y in (50,60,70): streak(c,[(17+(y-50)*.45,y),(79-(y-50)*.45,y)],2,CREAM)
    elif k==39:
        c.stroke([(9,77),(15,42),(44,19),(86,23)],9,'7CFFFE',vein=.3,line=None)
        c.stroke([(12,68),(25,41),(54,23),(86,23)],3,'FFF7CF',line=None)
    elif k==46:
        c.ball(48,48,29,29,'B54C94')
        jewel(c,48,48,18,'FBCF60')
        c.ball(44,37,6,5,CREAM,line=None)
    elif k==47:
        c.facet([(34,11),(71,20),(55,85),(17,76)],.6,'FFD170')
        for d in (0,15,30):
            streak(c,[(39-d*.2,26+d),(51-d*.2,35+d),(61-d*.2,27+d)],2,RED)
        jewel(c,49,22,6,JADE)
    else:
        tint = ['D34C39','3D9ADB','58B971','926DE3','EAAC35','379A9C'][k-40]
        c.ball(48,48,39,39,tint)
        c.ball(48,48,34,34,'16363D')
        p=[(48+31*cos(a*pi/3),48+31*sin(a*pi/3)) for a in range(6)]
        for first in (0,1): streak(c,[p[first],p[first+2],p[first+4],p[first]],1.5,CREAM)
        for a in p: c.ball(*a,3,None,GOLD)
        jewel(c,48,48,16,tint)


# Aura and light of the ten gate pills, from Trúc Cơ Đan to Tiên Đế Đan.
PILLS = (('4FB25C','C9F29A'), ('EBA72C','FFF0A0'), ('E56A86','FFD3DA'), ('9A5BDD','E3C4FF'), ('3C6FD6','B6D6FF'),
         ('22A79C','B5F5E4'), ('EC7430','FFD9A0'), ('3F9FE8','F4FBFF'), ('CDD6E4','FFF6D8'), ('CF2F3C','FFD76A'))


def pill(c,k):
    """A pill on a small dish. The number of gold beads on its rim tells which gate it opens."""
    body, light = PILLS[k]
    c.ball(48,82,29,7,GOLD,gloss=False)
    c.ball(48,79,24,4.6,'7A4A1E',gloss=False,line=None)
    for s in (-1,1): c.stroke([(48+s*17,84),(48+s*31,80),(48+s*38,68)],5,GOLD,'petal')
    c.ball(48,48,29,29,body)
    # One long breath of spirit cloud winds around it.
    c.stroke([(20,55),(33,64),(48,55),(62,44),(76,47)],3.2,light,'leaf',.18,line=None)
    c.stroke([(27,64),(40,71),(54,64),(68,58)],2.2,light,'leaf',.1,line=None)
    c.stroke([(36,36),(50,33),(63,30)],1.8,light,'leaf',.12,line=None)
    c.ball(36,32,6.5,4.4,CREAM,turn=-35,gloss=False,line=None,tone=.35)
    for n in range(k+1):
        a=pi*(1.5+(n-k/2)*.155)
        c.ball(48+36.5*cos(a),48+36.5*sin(a),3.5,None,GOLD)
    return c.image(light,.55,2+k//3,light)


def shard(c,x,y,a,h,w,colour):
    """One prism of a crystal: a bright face, a dark face and a cut tip."""
    from math import radians
    r=radians(a); ux,uy=sin(r),-cos(r); nx,ny=cos(r),sin(r)
    at=lambda s,d: (x+ux*h*s+nx*w*d, y+uy*h*s+ny*w*d)
    c.facet([at(0,-1),at(.74,-1),at(1,-.1),at(.74,1),at(0,1)],.42,colour)
    c.facet([at(0,-1),at(.74,-1),at(1,-.1),at(.66,-.1),at(0,-.1)],.72,colour,None)
    c.facet([at(.74,-1),at(1,-.1),at(.66,-.1)],.95,colour,None)
    c.facet([at(.66,-.1),at(1,-.1),at(.74,1)],.62,colour,None)


def crystal_star(c):
    """Linh tinh. Violet, so that it is never taken for the green source stone."""
    for x,y,a,h,w,t in ((34,76,-36,38,7.5,'8E4FE0'),(63,77,38,36,7.5,'B35BE6'),(39,80,-15,55,9.5,'A457EA'),(58,80,17,50,9,'7B54E8'),(49,84,2,72,12,'C46BF2')):
        shard(c,x,y,a,h,w,t)
    for x,y,rx in ((32,82,11),(64,83,12),(48,86,14)): c.ball(x,y,rx,5.5,'4B3A78',gloss=False)
    return c.image('D9A2FF',.6,5,'FFF0FF')


def ruin(c):
    """Lies on the soil of a plot: cracks from one heavy step, loose clods, stones and what is left of the plant."""
    for a,n,w in ((.25,45,4),(1.25,34,3.4),(2.2,38,3.8),(2.95,46,4),(3.85,40,3.6),(4.75,33,3.2),(5.6,42,3.8)):
        p=[(47+cos(a+.22*sin(5*t+a))*n*t, 50+sin(a+.22*sin(5*t+a))*n*t*.8) for t in (.1,.35,.6,.82,1.0)]
        c.stroke(p,w,'241418','stem',-.25,line=None)
        q=[(p[2][0],p[2][1]),(p[2][0]+cos(a+.9)*n*.22,p[2][1]+sin(a+.9)*n*.18),(p[2][0]+cos(a+.7)*n*.36,p[2][1]+sin(a+.7)*n*.3)]
        c.stroke(q,w*.55,'241418','stem',-.25,line=None)
    c.ball(47,50,17,11,'2C191A',gloss=False,flat=.7,line=None)
    c.ball(46,51,11,7,'190D13',gloss=False,flat=.7,line=None)
    for x,y,rx,ry in ((25,38,10,7),(16,45,5,3.6),(70,66,11,7.5),(81,60,5,3.6),(63,26,7,5),(35,75,8,5.4),(45,78,4,3)):
        c.ball(x,y,rx,ry,'93623E',gloss=False)
    for x,y,r in ((71,38,8),(28,62,6.5),(53,70,5)):
        c.facet([(x-r,y+r*.5),(x-r*.5,y-r*.6),(x+r*.5,y-r*.8),(x+r,y+r*.3),(x+r*.3,y+r*.8)],.5,'8C8C98')
        c.facet([(x-r,y+r*.5),(x-r*.5,y-r*.6),(x+r*.5,y-r*.8),(x,y)],.8,'8C8C98',None)
    c.stroke([(44,54),(50,42),(60,46),(66,52)],2.4,'6E7A34','stem')
    for x,y,a,n in ((64,51,125,13),(54,43,-25,12),(49,46,-70,11),(38,56,-115,12)): c.leaf(x,y,a,n,3.8,'94913C',.5)
    return c.image()


def sprite(k):
    c=Canvas(720+k)
    if k==48: return crystal_star(c)
    if k==49: return ruin(c)
    if k>=50: return pill(c,k-50)
    if k<12: pet(c,k//2,k%2)
    elif k<18: pet(c,k-12,0,True)
    elif k<24: equipment(c,k-18)
    elif k<28:
        MONSTERS[[5,0,8,6][k-24]](c)
        crown(c,48,24,['69FFAB','F75C45','DD71CD','76BDFE'][k-24])
        for d in (-1,1):
            jewel(c,48+36*d,46,9,GOLD)
    elif k<35: person(c,k-28)
    else: item(c,k)
    return c.image()

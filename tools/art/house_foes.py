"""
The house chapter's enemies. Each starts from something of Terraria's and ends up somebody.
"""
import os, sys
from darkart import *

OUT = os.path.join(os.path.dirname(os.path.abspath(__file__)), '..', '..', 'DarkWorld', 'Foes')
# ------------------------------------------------------------------ the chair: a footman who has waited so long that he's
# grown into it. He sits in himself with his legs crossed, its back curling over him, his chin in one hand and in the other a
# bell nobody answers
PU=('#8656ea','#4a2ba0'); WO=('#c4814e','#74402f'); WH=('#f6f2ff','#a89edb'); RE=('#dc4560','#8a2550'); GO='#f2be52'; K=INK
P2=dict(k=K,p=PU[0],d=PU[1],t=WO[0],b=WO[1],w=WH[0],s=WH[1],r=RE[0],m=RE[1],g=GO)
NB=('#5a78d2','#2c3c86'); IR=('#58b8f4','#2a62b4'); RT=('#a8c860','#587c40'); GR=(WH[1],PU[1]); GE=('#5a9cf0','#2c5cba'); PK=('#ee6a92','#a42e62')
POLY=lambda pts,smooth=True:(lambda q:q.poly(curve(pts+[pts[0]],6) if smooth else pts,'#ffffff'))
# (Where a head would be there's only the dark under the curl of the chair, and it's looking at you)
def shade(p,x,y,riled,u):
    a=lambda i,j,r:p.art(x+i,y+j,r,P2)
    body(p,POLY([(x+i,y+j) for i,j in ((4,20),(1,15),(2,8),(7,3),(15,0),(24,1),(31,8),(32,18),(28,24),(12,23))]),('#2f1f63',K))
    if riled: a(4,9,['rr.....rr','rrrr.rrrr','.rgr.rgr.','..rr.rr..'])
    elif u: a(4,11,['gggg..gggg'])
    else: a(4,9,['.ggg..ggg.','gggg..gggg','gkkg..gkkg'])
def chair(f):
    riled,u=f>=2,f%2
    p=Pix(72,74); a=lambda x,y,r:p.art(x,y,r,P2)
    X=lambda pts,dx=0:[(x+dx,y+u) for x,y in pts]
    lean=-3 if riled else 0
    # the chair he's grown into: back legs, and a back that curls over him like a wave
    tube(p,[(50,52),(55,60),(63,71)],5,3,WO,light=(-1,0)); tube(p,[(41,54),(39,62),(41,72)],4,3,WO,light=(-1,0))
    back=[(50,54),(56,42),(57,26),(51,13),(39,6),(26,6),(18,12),(18,19),(23,21)]
    tube(p,back,10,5,WO)
    # its padding, worn, and the studs that hold it
    tube(p,[(47,50),(51,40),(52,27),(47,16),(38,11),(29,11)],5,3,RE,line=None,light=(1,1))
    for x,y in ((57,44),(59,34),(58,24),(53,14),(45,8),(35,5)): a(x-1,y-1,['gg','gb'])
    p.line([(20,13),(24,9),(28,8)],WO[1]); p.line([(55,50),(57,45)],WO[1]); a(20,16,['bt','.b'])
    # coat tails, sat on
    body(p,POLY([(44,44),(52,49),(56,58),(53,66),(49,60),(46,64),(42,56)]),PU,lambda o:(o.poly([(47,48),(58,56),(56,68),(50,58)],PU[1]),o.line([(46,52),(47,62)],PU[1])))
    # far leg
    far=[(38,50),(26,50),(24,60),(25,69)] if not riled else [(38,50),(25,46),(13,53),(9,68)]
    tube(p,far[:2]+[((far[1][0]+far[2][0])/2,(far[1][1]+far[2][1])/2)],10,7,(WH[1],WH[1]))
    tube(p,far[1:],6,4,(WH[1],WH[1]))
    x,y=far[-1]; x=int(x)
    a(x-11,65,['.......kkkkk','.....kkkddkk','..kkkkkkggkk','.kkkkkkkkkkk','kkkkkkkkkkkk'] )
    # cushion, squashed
    body(p,POLY([(20,53),(30,51),(48,51),(55,54),(54,58),(46,60),(26,60),(19,58)]),RE,lambda o:(o.poly([(18,57),(56,55),(56,62),(18,62)],RE[1]),o.line([(28,53),(31,55)],RE[1]),o.line([(45,53),(43,55)],RE[1])))
    p.rect(22,59,32,1,GO) ; p.rect(22,60,32,1,K); a(17,57,['.gg','gkg','gg.','g.g'])
    s=lambda pts:[(x+lean*(52-y)/28,y+u) for x,y in pts]
    # far arm: his chin's in it, or it's on his knee
    if not riled:
        tube(p,s([(31,33),(21,41),(19,31)]),7,4,(PU[1],PU[1]))
    else:
        tube(p,s([(31,33),(20,36),(21,45)]),7,4,(PU[1],PU[1]))
    # coat, waistcoat with too few buttons, a sash
    body(p,POLY(s([(30,28),(40,27),(47,32),(49,42),(48,53),(38,55),(28,53),(28,44),(26,36)])),PU,lambda o:(
        o.poly(s([(46,30),(52,40),(50,56),(40,56),(45,46),(44,38)]),PU[1]),
        o.poly(s([(25,30),(33,29),(35,40),(34,56),(26,56)]),WH[0]), o.poly(s([(32,32),(34,40),(33,56),(31,56),(31,42)]),WH[1]),
        o.line(s([(34,29),(36,40),(35,56)]),K), o.line(s([(27,45),(31,44)]),WH[1]),
        [o.dot(int(x),int(y),GO) for x,y in s([(29,40),(29,44),(29,49)])], o.line(s([(40,46),(45,45)]),PU[1])))
    # near leg: over the other one, its foot going; or stamped down
    if not riled:
        k=(0,-3)[f]
        body(p,lambda q:limb(q,[(43,50),(31,45),(22,46)],11,'#ffffff',8),WH,lambda o:(o.poly([(50,51),(34,51),(22,51),(18,56),(50,60)],WH[1]),o.line([(35,42),(33,46)],WH[1]),o.line([(29,41),(28,44)],WH[1])))
        tube(p,[(20,47),(13,53+k/2),(8,61+k)],7,4,WH)
        p.line([(19,43),(23,48)],GO,2); a(17,50,['g.','gg','.g'])
        a(0,57+k,['.......kkkk.','..kk..kggkk.','.kpkkkkkkkkk','kpkkkkkkkkk.','kkkkkkkkkk..','.kkkkk......'])
    else:
        body(p,lambda q:limb(q,[(42,50),(30,48),(25,53)],12,'#ffffff',8),WH,lambda o:(o.poly([(50,53),(34,54),(27,58),(27,64),(50,62)],WH[1]),o.line([(35,44),(33,48)],WH[1])))
        tube(p,[(25,55),(27,62),(26,69)],7,4,WH); p.line([(21,55),(28,56)],GO,2)
        a(13-u,66,['.......kkkkkkk','.....kkkkggkkk','..kkkkkkkkkkkk','.kpkkkkkkkkkkk','kkkkkkkkkkkkkk'])
    body(p,POLY([(37,44+u),(47,42+u),(51,50),(49,56),(43,55),(39,57),(36,51)]),PU,lambda o:(o.poly([(46,42),(53,48),(50,58),(44,58)],PU[1]),o.line([(40,52),(40,58)],PU[1])),join=(43,44+u,8))
    hx,hy=int(20+lean),10+u
    shade(p,hx,hy-3,riled,u)
    # ruff and jabot
    a(hx+4,hy+15,['..kkkkkkkkkk...','.kwwkwwkwwwkk..','kwswwswwswwswk.','kwwswwswwswwsk.','.kskwskwskwsk..','..k.kswwsk.k...','....kwswwk.....','.....kswsk.....','......kwk......','.......k.......'])
    glove=['..kk.kk...','.kwwkwwkk.','kkwwkwwkwk','kwkwwwwkwk','kwwwwwwwwk','.kswwwwsk.','..kssssk..']
    if not riled:
        # hand under his chin
        a(15,24+u,['...kkkk.','.kkwwwwk','kwwkwwwk','kswwkkwk','.kswwwsk','..kkssk.','...kggk.'])
        # near arm, across him, and the bell in it, asleep
        body(p,lambda q:limb(q,s([(43,33),(44,41),(30,41)]),9,'#ffffff',6),PU,lambda o:(limb(o,s([(46,35),(48,44),(31,45)]),7,PU[1],4),o.line(s([(43,38),(47,39)]),PU[1])),join=(*s([(42,33)])[0],7))
        p.line(s([(31,38),(31,44)]),GO,2); a(25,38+u,['.kk.','kwsk','kswk','kwwk','kswk','.kk.'])
        a(18,37+u,['...kkkkk','.kkwwwwk','kwwkwwwk','kssswwsk','kwwkwwsk','.kssswsk','..kkkkk.'])
        a(15,43+u,['...kk...','..kggk..','..kggk..','.kgwbgk.','.kgbbgk.','kggbbbgk','kkkkkkkk','...gg...'])
    else:
        a(int(14+lean),44+u,['..kkkkk.','.kwwwwwk','kwkwkwsk','kwkwkwsk','.k.k.kk.'])
        body(p,lambda q:limb(q,s([(42,33),(33,38),(20,33),(13,24)]),9,'#ffffff',6),PU,lambda o:(limb(o,s([(43,37),(33,42),(19,37),(11,26)]),7,PU[1],4),o.line(s([(24,33),(23,37)]),PU[1])),join=(*s([(42,33)])[0],7))
        gx,gy=(3,10) if not u else (5,12)
        a(gx+1,gy+10,['.kkkkkk.','kwwwwwwk','kskskswk','kwkwkwwk','kskskswk','.kwwwssk','..kgggk.','..kkkkk.'])
        a(gx-2+3*u,gy,['....kk....','...kggk...','..kgwbgk..','..kgbbgk..','.kggbbbgk.','.kggbbbgk.','kgggbbbbgk','kkkkkkkkkk','....gg....'])
        for (x,y) in ((gx-3,gy+2),(gx-2,gy+6),(gx+11,gy)): p.dot(x,y,GO) if u else None
    return p


# ------------------------------------------------------------------ the slime: there's a ninja in every king. This one got out, and got on. The king's sulking about it, with everything he
# ever swallowed still going round in him
def slime(f):
    riled,u=f>=2,f%2
    p=Pix(106,106); a=lambda x,y,r:p.art(x,y,r,P2); G=PK if riled else GE; k=u
    P=dict(P2,j=G[1],l=G[0])
    # the king, sagging off his own shoulders
    out=[(5-k,99),(4-k,90),(12,83+k),(9,74+k),(15,63+k),(21,52+k),(34,45+k),(50,43+k),(66,45+k),(80,53+k),(86,66+k),(88,77+k),(97,84+k),(102,93),(98,101),(80,102),(66,102),(48,102),(30,102),(12,102)]
    body(p,POLY(out),G,lambda o:(
        o.poly(curve([(78,50+k),(86,64+k),(84,80+k),(98,90),(108,86),(106,108),(0,108),(0,88),(12,87),(26,90),(46,87),(64,90),(80,86),(82,76+k),(80,62+k)]),G[1]),
        o.line(curve([(15,72+k),(19,62+k),(26,54+k)]),WH[0],2),o.dot(29,51+k,WH[0]),o.dot(14,76+k,WH[0]),o.line([(90,82+k),(95,86+k)],G[0],2)))
    pa=lambda x,y,r:p.art(x,y,r,P)
    # what he's eaten, going round in him: a skull, a boot, a sword, small change, a key
    pa(69,63-u,['...jjjjj...','..jjjjjjjj.','.jjjjjjjjjj','.jjlljjjllj','.jjlljjjllj','.jjjjjljjjj','..jjjjjjjj.','...jljljl..','...jljljl..'])
    pa(83,87+u,['lll....','lll....','llll...','lllllll','lllllll'])
    pa(12,92-u,['....l.............','....l.............','llllllllllllllllll','llllllllllllllll..','....l.............','....l.............'])
    a(61,80+u,['.gg.','gggb','ggbb','.bb.']); a(68,77-u,['gg','gb']); pa(44,93-u,['.lll.......','l...l......','l...lllllll','l...l...l.l','.lll.......'])
    pa(13,79+u,['.jj','j..','j..','.jj']); pa(70,56+u,['jj.','..j']); 
    # his face
    if riled:
        a(17,58+u,['kkk...........','kkkkkk........','kwwkkkkkk.....','kwwwwwkkkkkk..','kwwwwwwwwkkkk.','.kwwkkkwwwssk.','.kwwkrkwwssk..','..kwkkkwssk...','...kkkkkkk....'])
        a(43,58+u,['...........kkk','........kkkkkk','.....kkkkkkwwk','..kkkkkkwwwwwk','.kkkkwwwwwwwwk','.ksswwwkkkwwk.','..ksswwkrkwwk.','...ksswkkkwk..','....kkkkkkk...'])
        body(p,POLY([(17,75+u),(28,72+u),(40,71+u),(52,72+u),(60,75+u),(57,86),(45,89),(30,89),(20,85)]),(K,K),lambda o:o.poly(curve([(28,86),(38,82),(50,85),(48,90),(30,90)]),RE[1]))
        for x in range(20,56,7): a(x,73+u,['wwwww','wwwws','.wws.','..s..'])
        for x in range(25,53,7): a(x,84,['..w..','.wws.','wwwss'])
    else:
        a(18,60+u,['..kkkkkkkkkk.','.kkkkkkkkkkkk','kwwwwwwwwwwk.','kwkkkwwwwssk.','kwkkkwwwssk..','.kwkkwwssk...','..kkkkkkk....'] if not u else ['.............','.............','.kkkkkkkkkkk.','kkkkkkkkkkkkk','.kwkkwwwwssk.','..kkkkkkkkk..','.............'])
        a(43,60+u,['.kkkkkkkkkk..','kkkkkkkkkkkk.','.kwwwwwwwwwwk','.kwkkkwwwwssk','..kwkkwwwssk.','...kwwwwssk..','....kkkkkk...'] if not u else ['.............','.............','.kkkkkkkkkkk.','kkkkkkkkkkkkk','.kwkkwwwwssk.','..kkkkkkkkk..','.............'])
        pa(22,69+u,['jj.....jj','..jjjjj..']); pa(46,69+u,['jj.....jj','..jjjjj..'])
        pa(20,76+u,['.............kkkkkkkkk.............','.......kkkkkk.........kkkkkk.......','...kkkk.....................kkkk...','.kkk...........................kkk.','kk...............................kk','k.......jjj.............jjj.......k','...........jjjjjjjjjjjjj...........'])
    # the reins: his own scarf, from the corners of the king's mouth up to his hands. When it matters, one hand has both
    reins=lambda:[tube(p,l,3,3,RE,line=None,light=(0,1)) for l in ([[(18,77+u),(10,66+u),(18,50+u),(44,45+u),(66,37+u)],[(59,77+u),(66,64+u),(69,50+u),(67,37+u)]] if riled else [[(18,80+u),(10,68+u),(16,53+u),(26,47+u),(37,44+u)],[(56,80+u),(66,66+u),(66,53+u),(61,47+u),(54,44+u)]])]
    if riled: reins()
    # the ninja: legs, a skirt of a coat, sleeves too big
    nx=-3 if riled else 0; s=lambda pts:[(x+nx,y+u) for x,y in pts]
    tube(p,s([(50,37),(60,41),(60,49)]),7,5,(PU[1],PU[1])); a(53+nx,48+u,['..kkkkkkk','.krrrrrmk','krrrrrmmk','kkkkkkkkk'])
    body(p,POLY(s([(38,25),(48,23),(55,28),(58,38),(66,42),(58,46),(46,45),(36,44),(35,36)])),PU,lambda o:(o.poly(s([(51,24),(60,34),(68,42),(58,48),(52,46),(54,38)]),PU[1]),o.line(s([(44,38),(43,45)]),PU[1]),o.line(s([(40,24),(44,30),(48,24)]),WH[0],2),o.poly(s([(34,34),(56,34),(57,37),(34,37)]),RE[0]),o.poly(s([(50,34),(57,34),(58,37),(50,37)]),RE[1])))
    body(p,lambda q:limb(q,s([(43,41),(33,41),(31,49)]),8,'#ffffff',6),PU,lambda o:limb(o,s([(44,45),(35,45),(34,51)]),6,PU[1],4),join=(*s([(44,41)])[0],6))
    a(23+nx,48+u,['...kkkkkkk','.kkrrrrrmk','krrrrrrmmk','kkkkkkkkkk'])
    # head: hood, band, eyes that have seen worse
    tail=[[(55,14),(63,10),(69,14),(77,10)],[(55,16),(62,18),(68,23),(74,21)]]
    for i,t in enumerate(tail): tube(p,s([(x,y+(u if j%2 else -u)) for j,(x,y) in enumerate(t)]),5,3,RE,light=(0,-1))
    body(p,POLY(s([(33,14),(37,8),(45,6),(53,9),(56,17),(54,25),(46,29),(38,28),(33,23)])),(K,K),lambda o:(o.line(s([(39,10),(45,8),(50,10)]),PU[1],2),o.line(s([(52,19),(51,24)]),PU[1])))
    a(33+nx,17+u,['wwwwwwwwwwwwws..','wwwwwwwwwwwwws..','wwwwwwwwwwwwss..','.wwwwwwwwwwss...'])
    a(32+nx,12+u,['.rrrrrrrrrrrrrrrrrrrr.k','krrrwwwwrrrrrrrrrrmmmrk','krrrwsswrrrrrrrrrmmmmrk','kmmmmmmmmmmmmmmmmmmmmk.','.kkkkkkkkkkkkkkkkkkkk..'])
    if riled: a(34+nx,17+u,['kk....kk','kkk..kkk','.rk..kr.'])
    else: a(35+nx,17+u,['.kk...kk','.kk...kk','.kk...kk'] if not u else ['........','kkk..kkk','........'])
    a(54+nx,14+u,['.kkk','krrk','krmk','.kkk'])
    # crown: the king's. It's too big, and still in the air when he's come down
    cy=0; a(34+nx,cy,['.kk....kk....kk.','kggk..kggk..kggk','.kggkkgrrgkkgbk.','.kgggggrrggggbk.','.kgbbbbbbbbbbbk.','..kkkkkkkkkkkk..'])
    # far sleeve
    if riled:
        tube(p,s([(52,29),(62,30),(67,35)]),8,8,(PU[1],PU[1])); a(66+nx,33+u,['.kkkkk.','kwkwkwk','kwkwkwk','kswswsk','.kkkkk.'])
        body(p,lambda q:limb(q,s([(41,29),(30,31),(21,29)]),8,'#ffffff',11),PU,lambda o:limb(o,s([(42,33),(30,36),(20,34)]),5,PU[1],7),join=(*s([(42,29)])[0],6))
        a(2+nx+3,24+u,['kkkkkkkk.kkk..','kwwwwwwwkwwwk.','.kkkkkwwwwwwsk','.....kwkwkwssk','.....kswkwksk.','......kkkkkk..'])
        a(17+nx,25+u,['rr','rr','rr','rm','mm','mm'])
    else:
        reins()
        body(p,lambda q:limb(q,s([(51,29),(59,35),(55,40)]),8,'#ffffff',9),PU,lambda o:limb(o,s([(55,30),(63,36),(57,44)]),7,PU[1],7),join=(*s([(50,29)])[0],5)); a(50+nx,40+u,['.kkkk..','kwkwkwk','kwkwkwk','kswswsk','.kkkkk.'])
        body(p,lambda q:limb(q,s([(41,29),(33,35),(36,40)]),8,'#ffffff',9),PU,lambda o:limb(o,s([(43,32),(35,39),(37,45)]),5,PU[1],6),join=(*s([(42,29)])[0],5)); a(34+nx,40+u,['..kkkk.','kwkwkwk','kwkwkwk','kswswsk','.kkkkk.'])
    return p


# ------------------------------------------------------------------ the chest: a mimic is a lady of business. She leans out of her own box over the counter, the lid open behind her for a
# collar, and nobody's allowed to notice the tongue
def mimic(f):
    riled,u=f>=2,f%2
    p=Pix(90,86); a=lambda x,y,r:p.art(x,y,r,P2); d=u+(3 if riled else 0)
    # the lid, standing open behind her for a collar: the roof of a mouth
    body(p,POLY([(30,54),(26,38+d),(29,20+d),(40,8+d),(55,4+d),(70,10+d),(78,24+d),(78,40+d),(73,54)]),WO,lambda o:(
        o.poly([(66,4+d),(82,20+d),(82,56),(70,56),(73,30+d)],WO[1]),[o.line([(x,y+d),(x+3,y+5+d)],WO[1]) for x,y in ((34,14),(44,6),(60,6))]))
    for x,y in ((25,36),(33,15),(52,4),(70,12)): a(x,y+d,['gg','gg','gk'])
    body(p,POLY([(35,54),(32,38+d),(35,24+d),(43,14+d),(55,10+d),(66,16+d),(72,28+d),(72,42+d),(68,54)]),RE,lambda o:(
        o.poly([(30,56),(30,36+d),(36,20+d),(54,8+d),(68,16+d),(60,17+d),(46,20+d),(40,34+d),(40,56)],RE[1]),o.line([(62,24+d),(66,36+d),(65,48)],RE[1]),o.line([(56,20+d),(59,32+d)],RE[1])))
    for x,y in ((33,29),(37,20),(44,13),(53,10),(62,13),(68,21),(71,31)): a(x-2,y+d,['kkkkk','kwwsk','.kwk.','..k..'])
    if not riled:   # the tongue, over the side, minding the till
        tube(p,[(62,50),(73,47),(81,53),(77,62),(80,72-2*u)],8,5,RE,line=INK); p.line([(74,50),(77,55),(74,62)],RE[1])
        a(76,71-2*u,['.kkkk.','kggggk','kgbbgk','kggggk','.kkkk.'])
    # her: a gown off the shoulder
    s=lambda pts:[(x,y+u) for x,y in pts]
    if riled:       # far arm, up
        tube(p,s([(54,41),(68,46),(75,33)]),7,5,(PU[1],PU[1])); p.line(s([(72,33),(77,34)]),GO,2); a(70,25+u,['.kkkkkk.','kwwwwwwk','kwkwkwsk','kwkwkwsk','kswkswsk','.kk.kk..'])
    body(p,POLY(s([(38,56),(39,46),(37,41),(44,36),(52,36),(59,41),(58,48),(61,56)])),PU,lambda o:(
        o.poly(s([(36,34),(56,34),(55,40),(47,45),(39,42)]),WH[0]),o.poly(s([(50,34),(58,36),(56,41),(48,45)]),WH[1]),o.poly(s([(53,44),(62,40),(64,58),(54,58)]),PU[1]),o.line(s([(46,46),(45,56)]),PU[1])))
    # hair: her own tongue, or somebody's, put up in a roll with everything she's ever swallowed for pins
    body(p,POLY(s([(33,15),(29,10),(32,5),(40,3),(50,3),(58,7),(61,14),(59,20),(63,27),(61,36),(54,36),(52,28),(48,16),(40,13)])),RE,lambda o:(
        o.poly(s([(52,0),(64,8),(66,30),(60,40),(54,38),(57,28),(54,18),(56,9)]),RE[1]),o.line(curve(s([(33,8),(40,4),(48,5),(53,11)])),RE[1]),o.line(curve(s([(38,11),(44,9),(50,14),(54,24),(57,33)])),RE[1])))
    a(39,u,['..g...g...g','..gg.ggg.gg','..ggggmgggb','..bbbbbbbbb']); a(55,11+u,['.gg.','ggbg','gbbg','.gg.']); a(57,24+u,['ww','ws'])
    # her face is the lock
    body(p,POLY(s([(31,14),(36,11),(47,12),(51,16),(50,25),(45,31),(38,32),(33,29),(31,23)])),(GO,WO[0]),lambda o:(
        o.poly(s([(47,10),(54,12),(52,30),(41,34),(45,27)]),WO[0]),o.line(s([(37,13),(45,13)]),WH[0]),[o.dot(i,j+u,WO[1]) for i,j in ((34,14),(47,15),(37,30),(46,28))]))
    if riled:
        a(32,14+u,['kk.......kk','kkkk...kkkk','.wwkk.kkww.','.wrw...wrw.','..w.....w..']); a(32,20+u,['..kkkkkkkkk..','.kkwwkwwkwwk.','kkwwwkwwkwwkk','kkkkkkkkkkkkk','kkmmmmmmmmmkk','.kwwkwwkwwwk.','.kkwkwwkwwkk.','...kkmmmkk...','....kmmmk....','...kkmmmkk...','...kkkkkkk...'] if u else ['..kkkkkkkkk..','.kkwwkwwkwwk.','kkwwwkwwkwwkk','kkkkkkkkkkkkk','.kwwkwwkwwwk.','.kkwkwwkwwkk.','...kkmmmkk...','....kmmmk....','...kkmmmkk...','...kkkkkkk...'])
        for i,j in ((33,19),(45,19),(44,29)): p.dot(i,j+u,WO[1])
        p.line(s([(46,17),(49,21)]),WO[1]); p.line(s([(30,17),(32,19)]),WO[1])
    else:
        a(31,14+u,['k.kkkk..kkkk.k','.kkkkkkkkkkkk.','.kwwkw..wwkwk.','.kwkkw..wkkwk.','..wkkw..wkkw..','...ww....ww...'] if not u else ['..............','..............','..............','kkkkkk..kkkkkk','.kkkk....kkkk.','k.k.k....k.k.k'])
        a(37,23+u,['.kk.','kkkk','kkkk','.kk.','.kk.','kkkk'])
    a(50,24+u,['.w.','wws','.s.'])
    for i in range(5): p.dot(41+3*i-(i==4),38+u-(i in(0,4))+(i==2),GO)
    # the box, bellied like a dresser
    body(p,POLY([(20,56),(76,56),(78,66),(73,79),(23,79),(18,66)]),WO,lambda o:(o.poly([(62,54),(82,54),(80,82),(60,82),(66,70)],WO[1]),o.rect(16,74,64,8,WO[1]),[o.line([(x,y),(x+w,y)],WO[1]) for x,y,w in ((31,62,8),(27,70,12),(50,71,9),(56,63,7))]))
    for x,dx in ((22,1),(66,-1)):
        body(p,POLY([(x,56),(x+7,56),(x+6+dx,66),(x+7+dx,79),(x+1+dx,79),(x-dx,66)],False),(GO,GO),lambda o:o.poly([(x+5,54),(x+9,54),(x+9,82),(x+5+dx,82)],WO[1])); a(x+2,59,['bb','bb']); a(x+2+dx,73,['bb','bb'])
    a(18,78,['...kkkkkkkkk','.kkggggggbbk','kgggggggbbbk','kkkkkkkkkkkk']); a(64,78,['kkkkkkkkk...','kggggggbbkk.','kgggggggbbbk','kkkkkkkkkkkk'])
    a(40,58,['..kkkkkkkkkk..','.kggggggggbbk.','kggkkkkkkggbbk','kggggkkgggggbk','kggggkkggggbbk','.kgggkkgggbbk.','..kkggggbbkk..','....kkkkkk....'])
    # its lip is her counter
    body(p,POLY([(16,52),(80,52),(81,57),(15,57)],False),(GO,WO[1]),lambda o:o.rect(10,55,75,4,WO[1]))
    glove=['..kkkkk.','.kwwwwwk','kwkwkwsk','kwkwkwsk','.k.k.kk.']
    if riled:
        for x in range(24,74,8): a(x,47+(x//8)%2,['..k..','.kwk.','.kwk.','kwwsk','kkkkk'])
        tube(p,[(46,51),(34,49),(29,58),(18,60),(9,55),(3,61-2*u)],9,4,RE); p.line(curve([(44,53),(33,52),(28,60),(17,62),(10,58)]),RE[1])
        # near arm: out, elbow and all, at you. The other hand's about to shut the lid on this
        body(p,lambda q:(limb(q,s([(41,42),(31,48)]),9,'#ffffff',8),limb(q,s([(31,48),(17,35)]),8,'#ffffff',5)),PU,lambda o:(o.poly(s([(42,47),(31,52),(26,48),(15,38),(13,42),(30,60)]),PU[1]),o.line(s([(33,45),(30,46)]),PU[1])),join=(43,43+u,6))
        p.line(s([(15,37),(20,33)]),GO,2)
        a(3,26+u,['.kk..........','kwwkkk.......','.kwwwwkkkk...','..kkkwwwwwk..','....kwkwkwwk.','...kswkwkwwk.','....kswkswsk.','.....kkkkkk..'])
    else:
        # far elbow on the counter, and her chin on that hand
        body(p,lambda q:limb(q,[(54,43+u),(56,51),(44,50),(35,40+u)],8,'#ffffff',5),PU,lambda o:limb(o,[(58,44+u),(59,54),(44,54),(37,42+u)],6,PU[1],3),join=(54,42+u,6))
        p.line(s([(32,38),(38,36)]),GO,2); a(28,25+u,['....kk....','...kwwk...','.kkwwwk...','kwwkwwk...','kwwwkwwkk.','.kwwwkwwwk','.kswwwwwsk','..kswwwssk','...kssssk.','....kkkk..'])
        # near arm: from the other shoulder along the counter, and the hand's out for your coin
        body(p,lambda q:limb(q,[(40,43+u),(34,50),(24,50),(15,46)],8,'#ffffff',5),PU,lambda o:limb(o,[(42,47+u),(34,54),(23,54),(14,49)],6,PU[1],4),join=(41,43+u,6))
        p.line([(17,43),(15,50)],GO,2)
        a(3,42,['kk.......kk.','kwkkk.kkkwwk','kwwwwkwwwwwk','.kwwwwwwwwsk','..kswwwwssk.','...kkkkkkk..']); a(5,33-2*u,['..kkk..','.kgggk.','kggwgbk','kgwggbk','kggggbk','.kgbbk.','..kkk..'])
    return p


# ------------------------------------------------------------------ the zombie: he lived here. He's brought his own front door so that he can knock, and he's far too long to hide behind it
def zombie(f):
    riled,u=f>=2,f%2
    P=dict(P2,z=RT[0],Z=RT[1],n=GR[0],N=GR[1])
    p=Pix(78,82); a=lambda x,y,r:p.art(x,y,r,P)
    HAIR=['....kk...k...kk.....','..kkkkk.kkk.kkkkk...','.kkkddkkkkkkkkddkkk.','kkkdkkkkkkkkkkkkdkkk','.kkkkkkkkkkkkkkkkkkk','kkkkkkkkkkkkkkkkkkk.']
    def head(x,y):
        body(p,POLY([(x+2,y+5),(x+8,y+2),(x+18,y+3),(x+21,y+10),(x+20,y+20),(x+14,y+25),(x+5,y+24),(x+1,y+18),(x+1,y+10)]),RT,lambda o:(o.poly([(x+15,y+2),(x+24,y+8),(x+22,y+28),(x+12,y+27),(x+17,y+18)],RT[1]),))
        a(x+16,y+10,['.kkk.','kzzzk','kzZzk','kzzZk','.kkk.'])
        if riled:
            a(x+1,y+8,['kkkk....kkkk','.kwwk..kwwk.','kwrwk..kwrwk','.kkk....kkk.']); a(x+1,y+15,['kkkkkkkkkkkkk','kwwkwkwwkwwkk','kkkkkkkkkkkkk','kwkwwkwwkwk..','.kkkkkkkkkk..'] if not u else ['kkkkkkkkkkkkk','kwwkwkwwkwwkk','.kmmmmmmmmmk.','.kwkwwkwwkk..','..kkkkkkkk...'])
        else:
            a(x+1,y+8,['.kkkk...kkkk','kwwwwk.kZZZk','kwwkkk..kkk.','kwwkkk......','.kwwk.......'] if not u else ['.kkkk...kkkk','kZZZZk.kZZZk','kkkkkk..kkk.','............','............']); a(x+2,y+16,['......kkk','.kkkkk...','..w..w...'])
            a(x+3,y+20,['.ZZ.ZZ'])
        a(x+1,y-2,HAIR); a(x+17,y+3,['kkkk','.kkk','.kk.','.k..'])
        a(x+12,y+13,['k.k','.k.','k.k'])
    if not riled:
        # the coat he was buried in: tails first
        far=[(52,56),(57,65),(58,74)]
        tube(p,far,8,5,(GR[1],GR[1])); a(50,73,['...kkkkkkk.','.kkZZZkZZZk','kZkZZkZZZZk','kkkkkkkkkkk'])
        body(p,POLY([(39,32+u),(52,29+u),(63,36+u),(68,50),(75,62),(68,61),(66,67),(60,60),(52,63),(42,60),(41,48),(37,40+u)]),PU,lambda o:(
            o.poly([(57,30),(68,42),(78,64),(64,68),(60,54),(56,42)],PU[1]),o.poly([(38,34),(46,36),(46,48),(42,62),(38,50)],WH[0]),o.line([(47,36),(46,50),(47,62)],K),o.line([(62,48),(67,60)],PU[0]),o.line([(50,58),(51,63)],PU[1])))
        body(p,lambda q:limb(q,[(48,57),(44,66),(43,74)],10,'#ffffff',7),GR,lambda o:(limb(o,[(51,59),(47,68),(46,76)],6,GR[1],4),o.rect(43,66,3,2,RT[0])))
        a(32,73,['....kkkkkkkkk','.kkktttttttbk','kttttttttbbbk','kkkkkkkkkkkkk'])
        head(29,8+u); a(41,33+u,['kk...kk','krkkkrk','krrkrrk','krkkkmk','kk...kk'])
        # the door he brought, in case nobody opens: he looks round it
        body(p,POLY([(3,17),(28,16),(29,79),(4,80)],False),WO,lambda o:(o.poly([(24,16),(30,16),(30,80),(25,80)],WO[1]),o.rect(4,78,26,2,WO[1])))
        for y,h in ((21,20),(46,25)):
            p.rect(8,y,14,h,K); p.rect(9,y+1,13,h-1,WO[1]); p.rect(11,y+3,9,h-6,WO[0]); p.line([(12,y+h-5),(19,y+h-5)],WO[1])
        p.line([(5,30),(5,44)],WO[1]); p.line([(13,51),(15,58),(14,63)],WO[1]); a(22,42,['gg','gb','.g']); a(24,20,['gg','gg']); a(24,71,['gg','gg'])
        # one hand over the top of it, the other knocking on it
        a(18,11+u,['.kk.kk.kk.','kzzkzzkzzk','kzzkzzkzzk','kzZkzZkzZk','.kk.kk.kk.'])
        arm=[(50,38+u),(48,50+u),(34,50+u)]
        body(p,lambda q:limb(q,arm,10,'#ffffff',7),PU,lambda o:(limb(o,[(54,40+u),(52,54+u),(35,54+u)],8,PU[1],4),o.line([(46,44+u),(49,46+u)],PU[1])),join=(51,37+u,7))
        a(34,46+u,['kw','kw','ks','kw','ks','kw','kk']); kx=24+2*u
        a(kx,45+u,['..kkkkkkk.','.kzkzzzzzk','kzzzkzzzzk','kZkzzzzZzk','kzzkzzZZk.','.kZkZZZk..','..kkkkk...'])
    else:
        far=[(48,58),(59,63),(64,73)]
        tube(p,far,8,5,GR); a(57,73,['...kkkkkkk.','.kkZZZkZZZk','kZkZZkZZZZk','kkkkkkkkkkk'])
        # far arm up
        tube(p,[(49,42),(60,41),(68,32),(64,17)],8,6,(PU[1],PU[1])); p.line([(61,19),(67,18)],WH[1],2)
        body(p,POLY([(32,40),(46,37),(56,42),(62,47),(76,47-2*u),(69,52),(77,58-u),(65,57),(60,63),(52,61),(40,64),(33,60),(34,50)]),PU,lambda o:(
            o.poly([(50,38),(62,44),(80,46),(78,62),(58,66),(52,58)],PU[1]),o.poly([(30,42),(39,43),(40,54),(38,66),(32,64)],WH[0]),o.line([(40,42),(41,54),(40,65)],K)))
        body(p,lambda q:limb(q,[(42,60),(30,64),(26,74)],10,'#ffffff',7),GR,lambda o:(limb(o,[(45,63),(34,67),(29,76)],6,GR[1],4),o.rect(29,66,3,2,RT[0])))
        a(14,73,['....kkkkkkkkk','.kkktttttttbk','kttttttttbbbk','kkkkkkkkkkkkk'])
        head(22-u,16+u); a(33,41,['kk...kk','krkkkrk','krrkrrk','krkkkmk','kk...kk'])
        # the door, over his head, coming apart
        dy=2*u
        body(p,POLY([(1,10+dy),(37,4+dy),(39,9+dy),(36,11+dy),(39,15+dy),(4,22+dy)],False),WO,lambda o:(o.poly([(3,19+dy),(39,12+dy),(40,17+dy),(4,24+dy)],WO[1]),o.poly([(8,12+dy),(20,10+dy),(21,15+dy),(10,17+dy)],WO[1]),o.poly([(24,9+dy),(33,8+dy),(33,12+dy),(25,14+dy)],WO[1])))
        body(p,POLY([(41,4+dy),(74,0+dy),(76,12+dy),(43,15+dy),(41,11+dy),(44,8+dy)],False),WO,lambda o:(o.poly([(42,12+dy),(76,9+dy),(77,14+dy),(42,18+dy)],WO[1]),o.poly([(47,6+dy),(59,4+dy),(60,9+dy),(49,10+dy)],WO[1]),o.poly([(63,4+dy),(71,3+dy),(72,7+dy),(64,8+dy)],WO[1])))
        for x,y in ((39,1),(41,18),(36,20)): a(x,y+dy,['tb','t.'])
        a(59,11+dy,['.kkkkkkk.','kzzkzzkzk','kzzkzzkzk','kZzkZzkZk','.kzzzzzk.','..kkkkk..'])
        arm=[(41,47),(28,50),(15,40),(17,26)]
        body(p,lambda q:limb(q,arm,10,'#ffffff',6),PU,lambda o:limb(o,[(43,51),(28,54),(13,43),(15,28)],7,PU[1],4),join=(42,46,7))
        p.line([(14,27),(18,27)],WH[0],2)
        a(12,16+dy,['.kkkkkkk.','kzzkzzkzk','kzzkzzkzk','kZzkZzkZk','.kzzzzzk.','..kkkkk..'])
    return p


# ------------------------------------------------------------------ the eye: the night watchman, on his rounds, on tiptoe. He has never once blinked
def eye(f):
    riled,u=f>=2,f%2
    P=dict(P2,n=NB[0],N=NB[1],i=IR[0],I=IR[1])
    p=Pix(82,74); a=lambda x,y,r:p.art(x,y,r,P)
    # nerves, streaming off the back of him, three that don't agree
    for pts,w in (([(44,14+u),(55,9+u),(64,14-u),(76,7+2*u)],6),([(46,20+u),(58,20+u),(66,26-u),(78,21+u)],6),([(43,27+u),(53,30+u),(61,37-u),(68,35)],5)):
        tube(p,pts,w,1.5,RE,light=(0,-1))
    # far arm, behind him
    if riled:
        tube(p,[(44,38+u),(58,45+u),(70,38+u)],7,5,(NB[1],NB[1])); a(68,30+u,['..kk.kk..','.kwkkwkk.','kwwkwwkwk','kswwwwwwk','.kswwwsk.','..kkkkk..'])
    # far leg, back
    far=[(45,52),(53,59),(63,62)] if not riled else [(45,51),(58,54),(65,62)]
    tube(p,far,7,4,(NB[1],NB[1]))
    a(int(far[-1][0])-2,int(far[-1][1])-3-u*(not riled),['..kkk..','.kmmmk.','kmmmmk.','kmmmk..','kkmk...','.kk....'])
    # near leg, out in front, on its toe
    # coat, collar up, tails out behind
    body(p,POLY([(33,31+u),(45,29+u),(52,38+u),(56,46),(67,53),(61,54),(63,61),(54,57),(51,62),(46,56),(38,56),(33,47)]),NB,lambda o:(
        o.poly([(48,30),(56,42),(70,52),(64,64),(52,64),(47,54),(46,42)],NB[1]),o.line([(38,36),(37,46),(39,56)],NB[1]),o.line([(52,46),(58,52)],NB[0])))
    for y in (38,43,48): p.dot(36,y+u,GO)
    p.line([(34,51),(49,50)],K); p.rect(38,49,4,3,GO); p.dot(39,50,K)
    body(p,lambda q:limb(q,[(42,53),(29,52),(27,60),(23,66)],9,'#ffffff',5),NB,lambda o:(limb(o,[(43,57),(32,57),(29,63),(25,68)],5,NB[1],3)),join=(43,51,6))
    a(11,64,['.......kkkkk.','....kkkrrrrrk','.kkkrrrrrrmmk','krrrrrrmmmmk.','kkkkkkkkkkkk.'])
    # collar and muffler
    # the eye, thrust out ahead of the rest of him
    body(p,lambda q:q.ell(13,3+u,35,33,'#ffffff'),WH,lambda o:(o.ell(16,6+u,35,33,WH[1]),o.ell(12,2+u,32,30,WH[0])))
    body(p,lambda q:q.ell(12,9+u,18,20,'#ffffff'),IR if not riled else RE,lambda o:(o.ell(14,8+u,17,20,(IR if not riled else RE)[1]),o.ell(13,11+u,12,15,(IR if not riled else RE)[0])))
    if riled: p.ell(17,16+u,5,6,K); p.dot(18,17+u,WH[0]); [p.line(l,RE[1]) for l in ([(14,13+u),(16,15+u)],[(24,13+u),(22,15+u)],[(14,25+u),(17,22+u)])]
    else: p.ell(15,13+u,9,12,K); a(16,15+u,['ww.','ww.','...','..s'])
    for l in ([(47,18+u),(41,17+u),(38,20+u),(35,19+u)],[(41,17+u),(39,14+u)],[(46,26+u),(41,26+u),(38,29+u)],[(41,26+u),(38,24+u)]): p.line(l,RE[0])
    a(30,31+u,['s.s','.s.'])
    # cap: worn low, for an eyelid. It has never helped
    body(p,POLY([(15,10+u),(16,3+u),(24,-1+u+1),(38,1+u),(46,7+u),(45,12+u),(34,9+u),(24,9+u)]),NB,lambda o:(o.poly([(36,0),(48,6+u),(47,14+u),(38,10+u)],NB[1]),o.line([(18,5+u),(30,3+u)],NB[0])))
    a(7,8+u,['.......kkkkkkkkkkkkkk.......','..kkkkkNNNNNNNNNNNNNNkkkk...','.kNNNNNkkkkkkkkkkkkkkNNNNkk.','..kkkkk..............kkkkkkk'] if not riled else ['....kkkkkkkkkkkkkkkkk.......','.kkkNNNNNNNNNNNNNNNNNkkkk...','kNNNNNkkkkkkkkkkkkkkkNNNNkk.','.kkkkk...............kkkkkkk'])
    a(21,2+u,['.ggg.','ggkgg','.ggg.','..g..'])
    # muffler
    body(p,POLY([(29,33+u),(37,37+u),(47,33+u),(51,28+u),(53,34+u),(46,40+u),(35,42+u),(28,38+u)]),RE,lambda o:(o.poly([(28,38+u),(36,41+u),(47,37+u),(54,32+u),(50,44),(30,44)],RE[1]),o.line([(38,37+u),(40,41+u)],RE[1])))
    tube(p,[(48,36+u),(56,41+u),(62,38+2*u)] if not riled else [(47,36+u),(53,39+u),(55,47+2*u)],5,3,RE,light=(0,-1))
    # near arm and the lantern, held out as far as it'll go
    if riled: arm=[(42,39+u),(30,47+u),(17,40+u)]
    else: arm=[(42,40+u),(30,48+u),(16,44+u)]
    ax,ay=arm[-1]
    body(p,lambda q:limb(q,arm,8,'#ffffff',5),NB,lambda o:limb(o,[(x+1,y+4) for x,y in arm],7,NB[1],4),join=(43,40+u,5))
    p.line([(ax+3,ay-3),(ax+2,ay+3)],GO,2)
    lx=ax-10+(2*u if riled else 0); ly=ay+1
    a(lx,ly,['...kkkk...','..kg..gk..','.kg....gk.','kkkkkkkkkk','kggggggggk','.kbwwwwbk.','.kwwggwwk.','.kwggggwk.','.kwggggwk.','.kbwggwbk.','kggggggggk','kkkkkkkkkk'] if not riled else ['...kkkk...','..kg..gk..','.kg....gk.','kkkkkkkkkk','kggggggggk','.kbrrrrbk.','.krrggrrk.','.krggggrk.','.krrggrrk.','.kbrrrrbk.','kggggggggk','kkkkkkkkkk'])
    a(ax-9,ay-4,['..kkkkk..','.kwkwkwk.','kwwkwkwwk','kswkskwwk','.kswswsk.','..kkkkk..'])
    if not riled:
        # a finger to where his lips would be
        tube(p,[(40,36+u),(33,41+u),(28,35+u)],6,4,(NB[1],NB[1]),join=4); a(22,22+u,['..kk...','.kwwk..','.kwsk..','.kwskk.','.kwwwwk','kwkwkwk','kswkswk','.kswsk.','..kkk..'])
    return p


# ------------------------------------------------------------------ the clock: master of the house. A grandfather clock with a grandfather's back. He straightens up when he's angry, and
# duels with his long hand
def face(p,x,y,riled,u):
    # the dial is his face: his hands are its brows, and it's ten to ten or twenty to four
    a=lambda i,j,r:p.art(x+i,y+j,r,P2)
    body(p,lambda q:q.ell(x,y,30,29,'#ffffff'),WO,lambda o:(o.ell(x+3,y+3,30,29,WO[1]),o.ell(x+2,y+2,25,25,WO[1])))
    body(p,lambda q:q.ell(x+3,y+3,23,23,'#ffffff'),WH,lambda o:(o.ell(x+3,y+3,26,26,WH[1]),o.ell(x+2,y+2,22,22,WH[0])))
    for i,j in ((14,4),(14,24),(4,14),(24,14)): a(i,j,['bb'] if i==14 else ['b','b'])
    for i,j in ((8,6),(20,6),(6,20),(22,20)): p.dot(x+i,y+j,WO[1])
    if riled:
        p.line([(x+13,y+13),(x+6,y+8)],K,2); p.line([(x+15,y+13),(x+22,y+7)],K,2)
        a(6,10,['kk...','krkk.','.rrk.']); a(17,10,['...kk','.kkrk','.krr.'])
        a(6,17,['kkkkkkkkkkkkkkkk','kwwkwwkwwkwwkwwk','kkkkkkkkkkkkkkkk','.kwkwwkwwkwwkwk.','..kkkkkkkkkkkk..'] if not u else ['kkkkkkkkkkkkkkkk','kwwkwwkwwkwwkwwk','.kmmmmmmmmmmmmk.','.kwkwwkwwkwwkwk.','..kkkkkkkkkkkk..'])
    else:
        p.line([(x+13,y+12),(x+6,y+10)],K,2); p.line([(x+16,y+12),(x+22,y+11)],K,2)
        a(6,12,['.kkkk','.skk.','.kkk.','ss...'] if not u else ['.....','kkkkk','.....','.ss..']); a(17,12,['kkkk.','.kks.','.kkk.','...ss'] if not u else ['.....','kkkkk','.....','..ss.'])
        # moustache: the maker's scrollwork, gone grey
        a(5,17,['.....ss..ss.....','..ssswwsswwsss..','.sswwwwkkwwwwss.','sswk..kkkk..kwss','.k...k....k...k.'])
def clock(f):
    riled,u=f>=2,f%2
    p=Pix(104,98); a=lambda x,y,r:p.art(x,y,r,P2)
    if not riled:
        # bent over his cane: a case with a grandfather's back
        # the cape he sleeps in, down his back
        body(p,POLY([(52,26+u),(66,24+u),(77,32+u),(84,48),(87,66),(92,86),(84,83),(81,90),(74,84),(69,91),(62,84)]),PU,lambda o:(
            o.poly([(74,30),(88,52),(94,90),(82,92),(78,60)],PU[1]),o.line([(70,40),(76,62),(76,86)],PU[1],2),o.line([(64,60),(68,86)],PU[1],2)))
        # legs: thin stockings, big slippers
        tube(p,[(62,72),(64,80),(62,90)],7,4,(WH[1],WH[1])); tube(p,[(52,72),(50,80),(50,90)],7,4,WH)
        p.rect(60,81,6,2,GO); p.rect(48,81,6,2,GO)
        a(52,88,['....kkkkkkk...','.kkkmmmmmmmkk.','kmmmmmmmmmmmmk','kkkkkkkkkkkkkk']); a(38,88,['....kkkkkkk...','.kkkrrrrrrrkk.','krrrgrrrrrrrmk','kkkkkkkkkkkkkk'])
        # far arm: on the cane too, behind
        tube(p,[(43,38+u),(34,48+u),(24,46+u)],7,4,(PU[1],PU[1]))
        # the case: narrow waist, foot that's wider, the door hanging open on what makes him go
        body(p,POLY([(38,26+u),(52,21+u),(63,27+u),(69,40+u),(70,56),(74,66),(76,75),(44,76),(43,66),(49,54),(47,42+u),(41,36+u)]),WO,lambda o:(
            o.poly([(60,24),(72,40),(72,56),(80,78),(66,78),(64,58),(62,40)],WO[1]),o.line([(45,70),(74,69)],K),o.line([(45,72),(74,71)],WO[1]),o.line([(47,66),(62,66)],WO[1])))
        body(p,POLY([(51,34+u),(58,34+u),(62,44+u),(61,58),(63,64),(50,64),(54,54),(53,43+u)]),(K,K),None)
        p.line([(56,37+u),(57,46+u),(56,52)],GO); p.line([(59,40+u),(59,50)],WO[1])
        a(53 if u else 55,51,['.kk.kk.','krrkrrk','krrrrmk','krrrmmk','.krrmk.','..krk..','...k...'])
        # epaulette, near shoulder
        # head, thrust forward on a neck of brass
        tube(p,[(46,32+u),(38,28+u),(32,25+u)],10,9,WO)
        a(17,1+u,['......kkk.......','.kkk.kgggk..kkk.','kgggkktttkkkgggk','kgggktttttttkggk','.kkktttttttttkk.','..kttttbbbttttk.','.ktttbb...bbttbk'])
        face(p,9,6+u,False,u)
        # cane, taller than it has to be
        p.rect(23,48+u,4,44-u,K); p.rect(24,48+u,1,43-u,GO); p.rect(25,48+u,1,43-u,WO[1]); a(21,90,['kkkkkkkk','kggggbbk','.kkkkkk.'])
        # near arm: across the case to the cane
        body(p,lambda q:limb(q,[(57,33+u),(55,47+u),(43,56+u),(31,50+u)],11,'#ffffff',6),PU,lambda o:(limb(o,[(61,35+u),(59,50+u),(44,60+u),(31,54+u)],9,PU[1],4),o.line([(53,43+u),(57,46+u)],PU[1]),o.line([(46,51+u),(48,55+u)],PU[1])),join=None)
        a(50,25+u,['..kkkkkkkk..','.kggggggggk.','kgbgbgbgbggk','kgkgkgkgkgkk','.k.k.k.k.k..'])
        p.line([(33,46+u),(32,53+u)],GO,2)
        a(21,44+u,['..kkkkkk..','.kwwkwwwk.','kwkwwkwwwk','kwwkwwkwwk','kswwkwwwsk','.ksswwssk.','..kkkkkk..'])
    else:
        # up straight for the first time in years, on guard with his long hand
        body(p,POLY([(56,28),(68,27),(79,36),(98-3*u,32+3*u),(90,44),(101-2*u,55+3*u),(89,58),(95,74+2*u),(82,68),(78,78),(70,66)]),PU,lambda o:(
            o.poly([(80,38),(100,30),(88,46),(100,58),(86,60),(96,78),(78,68),(76,50)],PU[1]),o.line([(72,38),(80,56),(80,70)],PU[1],2)))
        # back leg, straight; front leg, bent into the lunge
        tube(p,[(66,72),(76,80),(86,91)],8,4,(WH[1],WH[1])); p.line([(74,82),(79,77)],GO,2)
        a(77,88,['....kkkkkkkk','.kkkmmmmmmmk','kmmmmmmmmmmk','kkkkkkkkkkkk'])
        # far arm: thrown up behind him, for balance
        tube(p,[(66,34),(78,36),(85,28),(84,17)],8,5,(PU[1],PU[1])); p.line([(81,19),(87,19)],GO,2)
        a(79,8+u,['..kk.kk...','.kwkkwk.kk','kwwkwwkkwk','kswkwwkwwk','.kwwwwwwsk','.kswwwssk.','..kkkkkk..'])
        tube(p,[(56,72),(41,72),(36,80),(36,91)],10,4,WH,on=lambda o:(o.line([(48,69),(45,74)],WH[1]),)); p.line([(33,81),(40,81)],GO,2)
        a(23,88,['....kkkkkkkk..','.kkkrrrrrrrkk.','krrrgrrrrrrrmk','kkkkkkkkkkkkkk'])
        body(p,POLY([(48,29),(60,26),(68,33),(68,48),(65,58),(72,66),(74,77),(44,78),(46,67),(51,58),(49,46),(46,37)]),WO,lambda o:(
            o.poly([(62,26),(72,36),(68,58),(78,80),(66,80),(61,60),(63,42)],WO[1]),o.line([(46,71),(74,70)],K),o.line([(46,73),(74,72)],WO[1])))
        body(p,POLY([(51,38),(58,37),(62,46),(60,58),(62,66),(51,66),(55,57),(52,46)]),(K,K),None)
        p.line([(56,40),(55+2*u,50)],GO); a(51+4*u,49,['.kk.kk.','krrkrrk','krrrrmk','krrrmmk','.krrmk.','..krk..','...k...'])
        # head up
        tube(p,[(56,32),(54,28),(52,25)],11,10,WO)
        a(43,0+u,['......kkk.......','.kkk.kgggk..kkk.','kgggkktttkkkgggk','kgggktttttttkggk','.kkktttttttttkk.','..kttttbbbttttk.','.ktttbb...bbttbk'])
        face(p,35,5+u,True,u)
        # near arm: from the shoulder, straight along the hand he's holding
        body(p,lambda q:limb(q,[(62,37),(51,46),(38,45),(29,42)],10,'#ffffff',6),PU,lambda o:(limb(o,[(64,41),(51,50),(38,49),(29,46)],8,PU[1],4),o.line([(49,41),(51,45)],PU[1])),join=None)
        a(56,28,['..kkkkkkkk..','.kggggggggk.','kgbgbgbgbggk','kgkgkgkgkgkk','.k.k.k.k.k..'])
        p.line([(31,38),(30,46)],GO,2)
        # the long hand, off his own dial
        p.line([(23,41),(9,38)],K,5); p.line([(23,41),(9,38)],GO,2)
        body(p,POLY([(0,35),(11,29),(9,35),(15,38),(9,41),(9,46)],False),(GO,WO[1]),lambda o:o.poly([(0,36),(12,39),(9,47)],WO[1]))
        a(20,37,['.kkkkkk.','kwwkwwwk','kskwwkwk','kwwkwwkk','kswwkwsk','.ksswsk.','..kkkk..'])
    return p


ALL = dict(Chair=chair, Mimic=mimic, Slime=slime, Zombie=zombie, Eye=eye, Clock=clock)

if __name__ == '__main__':
    os.makedirs(OUT, exist_ok=True)
    paths = [os.path.join(OUT, n + '.png') for n in ALL]
    for path, draw in zip(paths, ALL.values()):
        sheet([draw(i) for i in range(4)], path, 11, 2)
    if len(sys.argv) > 1:
        contact(paths, sys.argv[1], 2)

import bpy, math, os
from mathutils import Vector

BASE = os.path.dirname(os.path.abspath(__file__))
OUT = os.path.normpath(os.path.join(BASE, '../../Assets/Resources/Characters'))
os.makedirs(OUT, exist_ok=True)
bpy.ops.object.select_all(action='SELECT')
bpy.ops.object.delete(use_global=False)

colors = {
    'Ash':(.48,.45,.36),'Clay':(.25,.22,.18),'Void':(.002,.003,.004),'Glint':(1,.87,.47),
    'SkinWarm': (.62,.38,.25), 'SkinLight': (.76,.52,.37), 'SkinDeep': (.38,.22,.15),
    'HairDark': (.055,.039,.033), 'HairGrey': (.36,.34,.30), 'HairBrown': (.19,.085,.043),
    'Navy': (.035,.065,.12), 'Charcoal': (.065,.075,.085), 'Olive': (.16,.19,.12),
    'Burgundy': (.25,.055,.075), 'Cream': (.76,.70,.57), 'Blue': (.15,.27,.39),
    'Leather': (.055,.035,.025), 'Sole': (.025,.028,.032), 'Brass': (.62,.39,.12),
    'Silver': (.40,.46,.49), 'Eye': (.022,.026,.025), 'White': (.83,.82,.74)
}
materials = {}
for name, color in colors.items():
    m=bpy.data.materials.new(name); m.diffuse_color=(*color,1)
    m.use_nodes=True; bs=m.node_tree.nodes.get('Principled BSDF')
    bs.inputs['Base Color'].default_value=(*color,1)
    bs.inputs['Roughness'].default_value=.72 if name not in ('Brass','Silver','Leather') else .32
    materials[name]=m

collection=None
def finish(o,name,mat,parent=None):
    o.name=name
    for c in list(o.users_collection): c.objects.unlink(o)
    collection.objects.link(o)
    if mat: o.data.materials.append(materials[mat])
    if parent: o.parent=parent
    return o
def ball(name,loc,scale,mat,parent=None):
    bpy.ops.mesh.primitive_uv_sphere_add(segments=16,ring_count=10,location=loc)
    o=bpy.context.object; o.scale=scale
    for p in o.data.polygons: p.use_smooth=True
    return finish(o,name,mat,parent)
def box(name,loc,scale,mat,parent=None,bevel=.015):
    bpy.ops.mesh.primitive_cube_add(size=1,location=loc)
    o=bpy.context.object; o.scale=scale
    bpy.ops.object.transform_apply(location=False,rotation=False,scale=True)
    if bevel:
        mod=o.modifiers.new('Rounded edges','BEVEL'); mod.width=bevel; mod.segments=2
        bpy.context.view_layer.objects.active=o; bpy.ops.object.modifier_apply(modifier=mod.name)
    return finish(o,name,mat,parent)
def pivot(name,loc,parent):
    o=bpy.data.objects.new(name,None); collection.objects.link(o); o.location=loc; o.parent=parent
    return o
def loft(name,rings,mat,parent=None):
    verts=[]; faces=[]; n=16
    for z,rx,ry,y in rings:
        for i in range(n):
            a=2*math.pi*i/n; verts.append((rx*math.cos(a),y+ry*math.sin(a),z))
    faces.append(tuple(reversed(range(n))))
    for j in range(len(rings)-1):
        for i in range(n): faces.append((j*n+i,j*n+(i+1)%n,(j+1)*n+(i+1)%n,(j+1)*n+i))
    faces.append(tuple((len(rings)-1)*n+i for i in range(n)))
    mesh=bpy.data.meshes.new(name); mesh.from_pydata(verts,[],faces); mesh.update()
    o=bpy.data.objects.new(name,mesh); collection.objects.link(o)
    if parent: o.parent=parent
    mesh.materials.append(materials[mat])
    for p in mesh.polygons: p.use_smooth=True
    return o

def panel(name,points,mat,parent):
    normal=(Vector(points[1])-Vector(points[0])).cross(Vector(points[2])-Vector(points[0]))
    if normal.y>0: points=list(reversed(points))
    mesh=bpy.data.meshes.new(name); mesh.from_pydata(points,[],[tuple(range(len(points)))]); mesh.update()
    o=bpy.data.objects.new(name,mesh); collection.objects.link(o); o.parent=parent
    mesh.materials.append(materials[mat]); return o

variants=[
    ('Teacher_01','Charcoal','SkinLight','HairGrey','Burgundy',False),
    ('Teacher_02','Olive','SkinWarm','HairBrown','Cream',False),
    ('Teacher_03','Navy','SkinDeep','HairDark','Blue',False),
    ('Guard','Navy','SkinWarm','HairDark','Blue',True)]
for idx,(name,coat,skin,hair,accent,guard) in enumerate(variants):
    collection=bpy.data.collections.new(name); bpy.context.scene.collection.children.link(collection)
    root=pivot('Character', (0,0,0),None)
    # Each head has its own leaning pivot. Keep the same joint axes as the patrol rig.
    hem=(.77,.52,.71,.87)[idx]
    loft('Jacket',[(hem,.266,.202,0),(.94,.228,.17,0),(1.095,.177,.125,.01),
        (1.29,.227,.157,0),(1.41,.253,.14,0),(1.482,.136,.10,0)],coat,root)
    loft('Neck',[(1.42,.09,.08,0),(1.53,.057,.063,-.027),(1.68,.065,.072,-.07)],'Ash',root)
    head=pivot('MaskPivot',(0,-.074,1.703),root)
    head.rotation_euler=(.06,(-.21,.34,-.11,.1)[idx],0)
    loft('Face',[(-.176,.031,.044,-.061),(-.156,.063,.071,-.046),(-.1,.084,.093,-.035),
                 (-.033,.115,.115,-.014),(.055,.122,.125,0),(.125,.108,.107,.005),
                 (.168,.068,.072,.005),(.18,.02,.02,0)],'Ash',head)
    ball('Hair',(0,.041,.11),(.133,.121,.092),hair,head)
    ball('Nape',(0,.081,.017),(.105,.078,.131),hair,head)
    if idx==1:
        ball('Bun',(0,.157,.106),(.095,.075,.09),hair,head)
    for s in (-1,1):
        ball('Ear',(s*.115,0,-.016),(.019,.026,.046),'Ash',head)
        ball('Temple',(s*.109,.014,.052),(.021,.055,.083),hair,head)
        eye=ball('Hollow',(s*.053,-.115,.026),(.048,.026,.033),'Void',head)
        eye.rotation_euler.y=s*-.26
        brow=ball('Brow',(s*.054,-.112,.057),(.06,.018,.012),'Clay',head)
        brow.rotation_euler.y=s*-.18
        ball('Glint',(s*.05,-.141,.021),(.009,.005,.011),'Glint',head)
        for k in range(3):
            u=s*(.033+.017*k)
            panel('Streak',[(u,-.138,.013),(u+s*.014,-.138,.01),(u+s*.009,-.13,-.084+.023*k)],'Void',head)
        if idx==0:
            bpy.ops.mesh.primitive_torus_add(major_radius=.044,minor_radius=.004,major_segments=22,
                minor_segments=6,location=(s*.054,-.144,.022),rotation=(math.pi/2,0,0))
            finish(bpy.context.object,'Glasses','Brass',head)
        if idx==1:
            for j in range(4):
                strand=ball('Lock',(s*(.088+.013*j),-.024+.038*j,-.084),(.027,.043,.203-.013*j),hair,head)
                strand.rotation_euler.y=-s*.08
    if idx==0: box('Bridge',(0,-.144,.028),(.03,.006,.007),'Brass',head,.002)
    ball('Nose',(0,-.125,-.024),(.018,.023,.042),'Clay',head)
    if guard:
        ball('Cap',(0,.019,.137),(.161,.148,.066),'Navy',head)
        box('Cap visor',(0,-.134,.093),(.247,.17,.017),'Leather',head)
        ball('Cap badge',(0,-.13,.14),(.027,.011,.036),'Brass',head)
        ball('Respirator',(0,-.116,-.094),(.103,.078,.095),'Sole',head)
        for s in (-1,1):
            box('Filter',(s*.086,-.164,-.1),(.063,.074,.08),'Olive',head)
            for k in range(4): box('Vent',(s*.086,-.202,-.122+.015*k),(.045,.004,.006),'Eye',head,0)
    else:
        if idx==2:
            ball('Lower jaw',(0,-.112,-.115),(.09,.052,.109),hair,head)
        sz=(.037,.067,.056)[idx]
        front=-.166 if idx==2 else -.132
        ball('Mouth',(0,front,-.102),(.059,.017,sz),'Void',head)
        for s in [-1,1]:
            panel('Fissure',[(s*.028,front-.009,-.085),(s*.047,front,-.106),(s*.097,-.102,-.043)],'Void',head)
        for j in range(-3,4):
            box('Tooth',(.012*j,front-.013,-.106+sz*.78-abs(j)*.003),(.009,.007,.012+.003*(j%3)),'Clay',head,.001)
    if guard:
        box('Belt',(0,0,.98),(.415,.29,.06),'Leather',root)
        box('Buckle',(0,-.154,.98),(.07,.025,.048),'Brass',root)
        box('Badge',(.115,-.145,1.34),(.068,.025,.085),'Brass',root)
        box('Belt pouch',(.21,0,.96),(.085,.15,.13),'Leather',root)
    else:
        panel('Shirt',[(-.095,-.139,1.465),(.095,-.139,1.465),(0,-.158,1.23)],'Cream',root)
        for s in (-1,1):
            panel('Lapel',[(s*.095,-.141,1.465),(s*.165,-.139,1.39),
                (s*.105,-.153,1.35),(0,-.16,1.22)],coat,root)
        box('Tie',(0,-.16,1.32),(.042,.018,.19),accent,root,.009)
        box('Pocket',(-.15,-.133,1.27),(.10,.024,.075),coat,root)
        if idx==1:
            box('Notebook',(.13,-.17,1.13),(.15,.06,.24),'Burgundy',root)
            box('Pages',(.13,-.205,1.13),(.125,.012,.20),'Cream',root)
    if guard:
        panel('Collar left',[(-.10,-.14,1.46),(0,-.15,1.41),(-.055,-.155,1.36)],'Blue',root)
        panel('Collar right',[(.10,-.14,1.46),(.055,-.155,1.36),(0,-.15,1.41)],'Blue',root)
    for z in (1.08,1.17,1.26):
        ball('Button',(.025,-.15,z),(.014,.009,.014),'Brass' if guard else 'Leather',root)
    for s,label in ((-1,'L'),(1,'R')):
        leg=pivot('Leg_'+label,(s*.108,0,.92),root)
        loft('Trouser', [(-.79,.078,.084,0),(-.43,.087,.095,-.012),(-.19,.086,.092,0),(0,.088,.085,0)],'Charcoal',leg)
        box('Shoe',(0,-.059,-.854),(.17,.32,.13),'Leather',leg,.042)
        box('Sole',(0,-.06,-.916),(.18,.33,.035),'Sole',leg,.012)
        arm=pivot('Arm_'+label,(s*.235,0,1.405),root)
        ball('Shoulder',(0,0,-.039),(.086,.098,.103),coat,arm)
        loft('Sleeve',[(-.573,.054,.064,-.048),(-.54,.06,.066,-.042),(-.36,.063,.072,.006),
            (-.315,.071,.084,.015),(-.284,.061,.072,.015),(-.063,.084,.098,0)],coat,arm)
        ball('Palm',(0,-.058,-.619),(.046,.044,.083),'Ash',arm)
        for j in range(4):
            finger=ball('Finger',((j-1.5)*.021,-.08,-.713),(.011,.013,.081-.009*abs(j-1)),'Clay',arm)
            finger.rotation_euler=(.23,(1.5-j)*.069,0)
        ball('Thumb',(-s*.048,-.088,-.648),(.016,.017,.05),'Clay',arm).rotation_euler.y=.39*s
        arm.rotation_euler.y=-s*(.072+.035*idx)
        if guard:
            box('Shoulder tab',(0,0,-.015),(.17,.16,.035),'Blue',arm)
    # Batch fine details by moving joint and material before FBX export.
    for joint in [o for o in collection.objects if o.type=='EMPTY']:
        for mat in materials.values():
            group=[part for part in joint.children if part.type=='MESH' and part.data.materials[0]==mat]
            if len(group)<2: continue
            bpy.ops.object.select_all(action='DESELECT')
            for o in group: o.select_set(True)
            bpy.context.view_layer.objects.active=group[0]
            bpy.ops.object.join()
    bpy.ops.object.select_all(action='DESELECT')
    for o in collection.objects: o.select_set(True)
    bpy.context.view_layer.objects.active=root
    bpy.ops.export_scene.fbx(filepath=os.path.join(OUT,name+'.fbx'),use_selection=True,
        object_types={'MESH','EMPTY'},axis_forward='-Z',axis_up='Y',add_leaf_bones=False,
        bake_anim=False,apply_unit_scale=True)
    root.location.x=(idx-1.5)*1.25

bpy.ops.object.select_all(action='DESELECT')
bpy.context.scene.world.color=(.22,.22,.22)
bpy.context.preferences.filepaths.save_version=0
bpy.ops.wm.save_as_mainfile(filepath=os.path.join(BASE,'CampusCharacters.blend'))

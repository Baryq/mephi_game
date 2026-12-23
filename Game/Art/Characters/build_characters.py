import bpy, math, os
from mathutils import Vector

BASE = os.path.dirname(os.path.abspath(__file__))
OUT = os.path.normpath(os.path.join(BASE, '../../Assets/Resources/Characters'))
os.makedirs(OUT, exist_ok=True)
bpy.ops.object.select_all(action='SELECT')
bpy.ops.object.delete(use_global=False)

colors = {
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
    loft('Jacket',[(.88,.205,.135,0),(1.00,.20,.14,0),(1.28,.245,.15,0),(1.43,.235,.13,0),(1.48,.105,.10,0)],coat,root)
    ball('Neck',(0,0,1.49),(.085,.085,.13),skin,root)
    ball('Head',(0,-.015,1.68),(.145,.135,.195),skin,root)
    ball('Nose',(0,-.145,1.67),(.033,.043,.041),skin,root)
    ball('Mouth',(0,-.139,1.613),(.042,.008,.009),'Burgundy',root)
    for s in (-1,1):
        ball('Ear',(s*.145,0,1.66),(.035,.035,.058),skin,root)
        ball('Side hair',(s*.127,.025,1.735),(.029,.095,.073),hair,root)
        ball('Eye',(s*.061,-.133,1.705),(.027,.014,.017),'Eye',root)
        box('Brow',(s*.063,-.134,1.744),(.071,.018,.018),hair,root,.008)
    ball('Hair',(0,.016,1.795),(.151,.14,.105),hair,root)
    ball('Back hair',(0,.085,1.71),(.14,.08,.14 if idx==1 else .095),hair,root)
    if idx==2:
        ball('Beard',(0,-.09,1.57),(.105,.068,.071),hair,root)
    if idx==1:
        ball('Hair bun',(0,.14,1.77),(.091,.085,.088),hair,root)
    if idx==0:
        for s in (-1,1):
            box('Glasses frame',(s*.064,-.151,1.707),(.09,.018,.053),'Leather',root,.012)
            box('Lens tint',(s*.064,-.162,1.709),(.071,.009,.034),'Blue',root,.007)
        box('Bridge',(0,-.16,1.714),(.035,.015,.012),'Leather',root)
    if guard:
        ball('Cap',(0,.005,1.84),(.17,.155,.095),'Navy',root)
        box('Cap visor',(0,-.155,1.805),(.25,.16,.026),'Leather',root)
        ball('Cap badge',(0,-.143,1.85),(.035,.012,.043),'Brass',root)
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
        loft('Trouser', [(-.79,.078,.084,0),(-.43,.087,.095,-.012),(-.19,.102,.107,0),(0,.105,.11,0)],'Charcoal',leg)
        box('Shoe',(0,-.059,-.854),(.17,.32,.13),'Leather',leg,.042)
        box('Sole',(0,-.06,-.916),(.18,.33,.035),'Sole',leg,.012)
        arm=pivot('Arm_'+label,(s*.235,0,1.405),root)
        ball('Shoulder',(0,0,-.035),(.105,.115,.115),coat,arm)
        loft('Sleeve',[(-.52,.066,.071,0),(-.25,.079,.087,0),(-.05,.094,.105,0)],coat,arm)
        ball('Hand',(0,-.006,-.59),(.068,.065,.115),skin,arm)
        if guard:
            box('Shoulder tab',(0,0,-.015),(.17,.16,.035),'Blue',arm)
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

import bpy, math, os
from mathutils import Vector

base=os.path.dirname(os.path.abspath(__file__))
resources=os.path.normpath(os.path.join(base,'../../Assets/Resources/Props'))
models=os.path.join(resources,'Models'); tex=os.path.join(resources,'Textures')
os.makedirs(models,exist_ok=True)
bpy.ops.object.select_all(action='SELECT'); bpy.ops.object.delete(use_global=False)
spec={
    'PropGlove':(None,(.078,.055,.039),0,.72),
    'PropSleeve':(None,(.08,.12,.17),0,.7),
    'PropOilskin':('Oilskin',(.52,.28,.05),0,.61),
    'PropRubber':('Rubber',(.025,.034,.038),.08,.72),
    'PropPaint':('Paint',(.62,.34,.025),.45,.42),
    'PropSteel':('Steel',(.36,.42,.43),.8,.34),
    'PropBody':('Body',(.045,.065,.07),.65,.38),
    'PropCellLabel':('CellLabel',(.03,.08,.08),.15,.48),
    'PropTorchLabel':('TorchLabel',(.03,.04,.04),.2,.5),
    'PropBrass':(None,(.55,.32,.075),.8,.3),
    'PropLens':(None,(.48,.67,.67),.4,.15),
    'PropDark':(None,(.018,.024,.026),.2,.6)
}
mats={}
for name,(image,color,metal,rough) in spec.items():
    m=bpy.data.materials.new(name); m.diffuse_color=(*color,1); m.use_nodes=True
    bs=m.node_tree.nodes.get('Principled BSDF'); bs.inputs['Base Color'].default_value=(*color,1)
    bs.inputs['Metallic'].default_value=metal; bs.inputs['Roughness'].default_value=rough
    if image:
        node=m.node_tree.nodes.new('ShaderNodeTexImage'); node.image=bpy.data.images.load(os.path.join(tex,image+'.png'),check_existing=True)
        m.node_tree.links.new(node.outputs['Color'],bs.inputs['Base Color']); m.node_tree.nodes.active=node
    mats[name]=m

parts=[]
def finish(o,name,mat):
    o.name=name; o.data.materials.clear(); o.data.materials.append(mats[mat]); parts.append(o); return o
def box(name,loc,dimensions,mat,bevel=.01,rotation=None):
    bpy.ops.mesh.primitive_cube_add(size=1,location=loc); o=bpy.context.object
    o.scale=dimensions; bpy.ops.object.transform_apply(location=False,rotation=False,scale=True)
    if rotation: o.rotation_euler=rotation
    if bevel:
        mod=o.modifiers.new('Edge radius','BEVEL'); mod.width=bevel; mod.segments=3
        bpy.context.view_layer.objects.active=o; bpy.ops.object.modifier_apply(modifier=mod.name)
        mod=o.modifiers.new('Face normals','WEIGHTED_NORMAL'); bpy.ops.object.modifier_apply(modifier=mod.name)
    return finish(o,name,mat)
def beam(name,a,b,width,depth,mat):
    a,b=Vector(a),Vector(b); o=box(name,(a+b)/2,(width,depth,(b-a).length),mat,.012)
    o.rotation_euler=(b-a).to_track_quat('Z','Y').to_euler(); return o
def lathe(name,profile,mat,axis='z',offset=(0,0,0),segments=48):
    verts=[]; faces=[]; uv=[]; z0=profile[0][0]; z1=profile[-1][0]
    for z,r in profile:
        for i in range(segments):
            a=2*math.pi*i/segments-(math.pi if axis=="torch" else 1.5*math.pi); x=r*math.cos(a); y=r*math.sin(a)
            p=(x,-z,y) if axis=='torch' else (x,y,z)
            verts.append(tuple(p[k]+offset[k] for k in range(3)))
    for j in range(len(profile)-1):
        v0=(profile[j][0]-z0)/(z1-z0); v1=(profile[j+1][0]-z0)/(z1-z0)
        for i in range(segments):
            faces.append((j*segments+i,j*segments+(i+1)%segments,(j+1)*segments+(i+1)%segments,(j+1)*segments+i))
            uv.extend(((i/segments,v0),((i+1)/segments,v0),((i+1)/segments,v1),(i/segments,v1)))
    mesh=bpy.data.meshes.new(name); mesh.from_pydata(verts,[],faces); mesh.update()
    layer=mesh.uv_layers.new(name='UVMap')
    for loop,co in zip(layer.data,uv): loop.uv=co
    for p in mesh.polygons: p.use_smooth=True
    o=bpy.data.objects.new(name,mesh); bpy.context.collection.objects.link(o)
    return finish(o,name,mat)
def export(name):
    global parts
    # One mesh per material keeps the imported objects inexpensive to draw.
    merged=[]
    groups={mat:[o for o in parts if o.data.materials[0].name==mat] for mat in mats}
    for mat,group in groups.items():
        if not group: continue
        bpy.ops.object.select_all(action='DESELECT')
        for o in group: o.select_set(True)
        bpy.context.view_layer.objects.active=group[0]
        if len(group)>1: bpy.ops.object.join()
        obj=bpy.context.object; obj.name=mat; merged.append(obj)
    bpy.ops.object.select_all(action='DESELECT')
    for o in merged: o.select_set(True)
    bpy.context.view_layer.objects.active=merged[0]
    if name not in ('Flashlight','Cloak','Key','Glove') and '--equipment-only' in __import__('sys').argv:
        for o in merged: bpy.data.objects.remove(o,do_unlink=True)
        parts=[]
        return
    bpy.ops.export_scene.fbx(filepath=os.path.join(models,name+'.fbx'),use_selection=True,
        object_types={'MESH'},axis_forward='-Z',axis_up='Y',bake_anim=False)
    for o in merged: bpy.data.objects.remove(o,do_unlink=True)
    parts=[]

# Handheld inspection light, axis pointing forward.
lathe('Housing',[(-.19,.001),(-.19,.036),(-.18,.041),(.075,.041),(.11,.055),(.16,.058),(.17,.057)],'PropBody','torch')
lathe('Grip',[(-.145,.042),(-.137,.045),(.032,.045),(.043,.042)],'PropRubber','torch')
for z in (-.174,-.16,.105,.12,.145):
    r=.042 if z<.08 else .059
    lathe('Machined ring',[(z,r),(z+.004,r+.001),(z+.007,r)],'PropSteel','torch')
lathe('Printed band',[(.043,.043),(.074,.043),(.102,.054)],'PropTorchLabel','torch')
lathe('Bezel',[(.16,.058),(.17,.061),(.184,.061),(.19,.053),(.19,.047)],'PropBody','torch')
lathe('Reflector',[(.17,.012),(.185,.045)],'PropSteel','torch')
lathe('Lens',[(.189,.048),(.192,.035),(.194,.001)],'PropLens','torch')
box('Switch',(0,-.091,.052),(.026,.043,.012),'PropRubber',.006)
for z in (-.144,-.128,-.112,-.096,-.080,-.064,-.048,-.032,-.016,0,.016,.032):
    lathe('Grip rib',[(z,.044),(z+.002,.047),(z+.006,.047),(z+.008,.044)],'PropRubber','torch')
lathe('Enamel rim',[(.128,.060),(.142,.06)],'PropPaint','torch')
lathe('Tail paint',[(-.184,.041),(-.176,.043)],'PropPaint','torch')
lathe('Tail cap',[(-.194,.0001),(-.193,.031),(-.19,.036)],'PropSteel','torch')
lathe('Tail seal',[(-.196,.00001),(-.196,.023),(-.193,.028)],'PropRubber','torch')
for i in range(10):
    a=2*math.pi*i/10
    box('Bezel tooth',(.058*math.sin(a),-.167,.058*math.cos(a)),(.012,.036,.009),'PropSteel',.002,(0,a,0))
box('Orange switch',(0,-.091,.058),(.02,.031,.006),'PropPaint',.002)
export('Flashlight')

# D-size cell with printed sleeve and metal terminals.
lathe('Cell sleeve',[(.008,.037),(.015,.042),(.181,.042),(.19,.038)],'PropCellLabel')
lathe('Bottom cap',[(.002,.001),(.002,.034),(.007,.041),(.014,.042)],'PropSteel')
lathe('Top cap',[(.181,.042),(.19,.038),(.192,.001)],'PropSteel')
lathe('Positive terminal',[(.191,.014),(.198,.014),(.2,.011),(.2,.001)],'PropBrass')
export('Battery')

# Folding stepladder with a front flight and rear support.
for s in (-1,1):
    x=s*.34
    beam('Front rail',(x,-.34,.06),(x,0,1.56),.065,.085,'PropPaint')
    beam('Rear rail',(x,.34,.06),(x,0,1.56),.055,.065,'PropPaint')
    for y in (-.34,.34): box('Rubber foot',(x,y,.045),(.105,.14,.09),'PropRubber',.018)
    beam('Spread limit',(x,-.22,.65),(x,.22,.65),.025,.035,'PropSteel')
    box('Hinge plate',(x,0,1.49),(.085,.12,.16),'PropSteel',.018)
for i in range(1,6):
    z=i*.25; y=-.34*(1-z/1.56)
    box('Tread',(0,y,z),(.64,.19,.055),'PropSteel',.012)
    for j in (-1,0,1): box('Tread grip',(0,y+j*.047,z+.03),(.55,.012,.008),'PropRubber',.003)
for z in (.38,.82,1.22):
    y=.34*(1-z/1.56); box('Rear brace',(0,y,z),(.65,.04,.045),'PropSteel',.008)
box('Top platform',(0,0,1.57),(.81,.25,.085),'PropRubber',.022)
export('Stepladder')

# Installed ladder used at the climb point.
for s in (-1,1):
    box('Rail',(s*.38,0,1.8),(.09,.12,3.6),'PropPaint',.018)
for i in range(1,10):
    box('Rung',(0,0,i*.36),(.76,.12,.075),'PropSteel',.016)
    box('Grip',(0,0,i*.36+.041),(.62,.09,.009),'PropRubber',.003)
export('InstalledLadder')

# A field cape on its hook, with a gathered hem, storm flap and a lined hood.
def drape(name,rings,mat,hood=False):
    verts=[]; faces=[]; uv=[]; count=80
    for row,(z,rx,ry,cx,cy,fold) in enumerate(rings):
        for i in range(count):
            a=math.tau*i/count+math.pi/2
            wave=fold*(math.sin(a*12+.8*z)+.5*math.sin(21*a+2*z)+.6*math.cos(7*a-3*z))
            verts.append((cx+(rx+wave)*math.cos(a),cy+(ry+wave)*math.sin(a),z+fold*.55*math.cos(6*a)))
            if row:
                if hood and abs(i+.5-count/2)<[0,7,12,12,8,2][row]: continue
                b=(row-1)*count; j=(i+1)%count
                faces.append((b+i,b+j,b+j+count,b+i+count))
                v=(z-rings[0][0])/(rings[-1][0]-rings[0][0])
                t=(rings[row-1][0]-rings[0][0])/(rings[-1][0]-rings[0][0])
                uv.extend(((i/count,t),((i+1)/count,t),((i+1)/count,v),(i/count,v)))
    mesh=bpy.data.meshes.new(name); mesh.from_pydata(verts,[],faces); mesh.update()
    layer=mesh.uv_layers.new(name='UVMap')
    for loop,co in zip(layer.data,uv): loop.uv=co
    for p in mesh.polygons: p.use_smooth=True
    obj=bpy.data.objects.new(name,mesh); bpy.context.collection.objects.link(obj)
    finish(obj,name,mat)
drape('Cape',[(.06,.46,.23,0,0,.032),(.19,.438,.218,0,0,.031),(.45,.403,.192,0,0,.026),
    (.78,.33,.164,0,0,.023),(1.02,.29,.151,0,0,.017),(1.19,.281,.154,0,0,.012),
    (1.28,.225,.13,0,0,.008),(1.34,.095,.073,0,0,.002)],'PropOilskin')
for side in [-1,1]:
    drape('Sleeve',[(.48,.085,.081,.423*side,-.04,.009),(.56,.093,.092,.408*side,-.028,.01),
        (.84,.111,.112,.346*side,0,.012),(1.15,.122,.128,.26*side,0,.008),
        (1.25,.101,.108,.223*side,0,.006),(1.308,.034,.056,.17*side,0,.001)],'PropOilskin')
    beam('Pocket',(side*.13,-.185,.66),(side*.24,-.144,.765),.031,.02,'PropDark')
drape('Capelet',[(1.038,.386,.189,0,0,.015),(1.094,.38,.181,0,0,.011),(1.242,.32,.161,0,0,.009),
                 (1.31,.204,.123,0,0,.009),(1.35,.124,.091,0,0,.007)],'PropOilskin')
drape('Hood',[(1.281,.17,.176,0,-.02,.008),(1.4,.163,.158,0,-.033,.008),
    (1.53,.145,.16,0,-.06,.004),(1.605,.101,.139,0,-.063,.004),
    (1.64,.046,.09,0,-.057,.002),(1.652,.001,.005,0,-.057,0)],'PropOilskin',True)
hood=parts[-1]
hood.data.materials.append(mats['PropDark'])
lining=hood.modifiers.new('Lined hood','SOLIDIFY')
lining.thickness=.013
lining.material_offset=1
lining.material_offset_rim=1
bpy.context.view_layer.objects.active=hood
bpy.ops.object.modifier_apply(modifier=lining.name)
def oval(name,loc,dimensions,mat):
    bpy.ops.mesh.primitive_uv_sphere_add(segments=28,ring_count=14,location=loc)
    o=bpy.context.object; o.scale=dimensions
    for p in o.data.polygons: p.use_smooth=True
    return finish(o,name,mat)

oval('Lining',(0,.008,1.432),(.135,.067,.153),'PropDark')
beam('Storm flap',(0,-.242,.07),(0,-.163,1.054),.043,.042,'PropRubber')
for j in range(7):
    oval('Snap',(0,-.268+.011*j,.14+.146*j),(.012,.006,.012),'PropBrass')
for side in [-1,1]:
    beam('Toggle',(side*.078,-.196,1.32),(side*.095,-.21,1.128),.009,.008,'PropDark')
    oval('Knot',(side*.095,-.21,1.128),(.01,.012,.02),'PropSteel')
box('Chest patch',(.167,-.166,1.169),(.097,.014,.082),'PropDark',.006)
for i in range(3):
    a=math.tau*i/3
    box('Trefoil',(.167+.022*math.sin(a),-.176,1.169-.022*math.cos(a)),(.021,.006,.018),'PropPaint',.003,(0,-a,0))
export('Cloak')

# Gate key with an oval bow, brass teeth and a painted metal tag.
bpy.ops.mesh.primitive_torus_add(major_radius=.026,minor_radius=.0055,location=(0,0,.103),
    rotation=(math.pi/2,0,0),major_segments=40,minor_segments=10)
finish(bpy.context.object,'Bow','PropBrass')
box('Shaft',(0,0,.043),(.013,.012,.086),'PropBrass',.002)
box('Collar',(0,0,.073),(.023,.016,.009),'PropSteel',.002)
for i,w in enumerate((.029,.018,.024)):
    box('Bit',(w*.5-.006,0,.005+i*.011),(w,.012,.009),'PropBrass',.001)
bpy.ops.mesh.primitive_torus_add(major_radius=.022,minor_radius=.0025,location=(.018,0,.143),
    rotation=(math.pi/2,.72,0),major_segments=36,minor_segments=8)
finish(bpy.context.object,'Ring','PropSteel')
box('Tag',(.048,.004,.119),(.031,.01,.067),'PropPaint',.005,(0,-.32,0))
export('Key')

# Right hand in flashlight-local space. The torch points along -Y.
def leather(a,b,r):
    a,b=Vector(a),Vector(b)
    pad=oval('Glove pad',(a+b)/2,(r,r,(b-a).length*.5+r*.78),'PropGlove')
    pad.rotation_euler=(b-a).to_track_quat('Z','Y').to_euler()
oval('Palm',(-.045,.067,-.032),(.037,.071,.047),'PropGlove')
for i in range(4):
    a=.013+i*.028
    radius=.016-i*.0005
    joints=[(-.043,a,-.042),(.009,a+.001,-.059),(.044,a+.002,-.038),
            (.055,a+.002,-.008),(.049,a+.001,.016-i*.003)]
    for j in range(len(joints)-1):
        leather(joints[j],joints[j+1],radius-j*.0004)
leather((-.052,.094,-.01),(-.052,.064,.03),.023)
leather((-.052,.066,.028),(-.03,.026,.049),.022)
leather((-.03,.026,.049),(.002,.003,.055),.019)
oval('Thumb reinforcement',(-.013,.014,.065),(.024,.017,.011),'PropRubber').rotation_euler.z=-.66
wrist=Vector((-.058,.099,-.045))
rotation=Vector((-.54,.81,-.52)).to_track_quat('Z','Y').to_euler()
for label,profile,mat in [('Knit cuff',[(0,.044),(.018,.056),(.068,.055)],'PropRubber'),
    ('Cuff seam',[(.022,.056),(.027,.058),(.03,.056)],'PropGlove'),
    ('Jacket sleeve',[(.052,.054),(.059,.071),(.084,.077),(.102,.07),(.118,.078),(.30,.105)],'PropSleeve')]:
    arm=lathe(label,profile,mat)
    arm.location=wrist
    arm.rotation_euler=rotation
export('Glove')

# Keep an editable, packed Blender scene alongside the generation scripts.
for i,name in enumerate(('Flashlight','Battery','Stepladder','InstalledLadder','Cloak','Key','Glove')):
    bpy.ops.import_scene.fbx(filepath=os.path.join(models,name+'.fbx'))
    objects=list(bpy.context.selected_objects)
    collection=bpy.data.collections.new(name); bpy.context.scene.collection.children.link(collection)
    for o in objects:
        for old in list(o.users_collection): old.objects.unlink(o)
        collection.objects.link(o)
        if not o.parent: o.location.x+=(-2, -1, 0, 3, 5, 6, 7)[i]
        if o.type=='MESH':
            for slot in o.material_slots:
                if slot.material:
                    key=slot.material.name.split('.')[0]
                    if key in mats: slot.material=mats[key]
bpy.ops.object.select_all(action='DESELECT')
bpy.ops.file.pack_all()
bpy.context.preferences.filepaths.save_version=0
bpy.ops.wm.save_as_mainfile(filepath=os.path.join(base,'CampusProps.blend'))

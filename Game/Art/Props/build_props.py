import bpy, math, os
from mathutils import Vector

base=os.path.dirname(os.path.abspath(__file__))
resources=os.path.normpath(os.path.join(base,'../../Assets/Resources/Props'))
models=os.path.join(resources,'Models'); tex=os.path.join(resources,'Textures')
os.makedirs(models,exist_ok=True)
bpy.ops.object.select_all(action='SELECT'); bpy.ops.object.delete(use_global=False)
spec={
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
            a=2*math.pi*i/segments-1.5*math.pi; x=r*math.cos(a); y=r*math.sin(a)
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
lathe('Printed band',[(.045,.0425),(.075,.0425),(.10,.052)],'PropTorchLabel','torch')
lathe('Bezel',[(.16,.058),(.17,.061),(.184,.061),(.19,.053),(.19,.047)],'PropBody','torch')
lathe('Reflector',[(.17,.012),(.185,.045)],'PropSteel','torch')
lathe('Lens',[(.189,.048),(.192,.035),(.194,.001)],'PropLens','torch')
box('Switch',(0,-.091,.052),(.026,.043,.012),'PropRubber',.006)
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

# Keep an editable, packed Blender scene alongside the generation scripts.
for i,name in enumerate(('Flashlight','Battery','Stepladder','InstalledLadder')):
    bpy.ops.import_scene.fbx(filepath=os.path.join(models,name+'.fbx'))
    objects=list(bpy.context.selected_objects)
    collection=bpy.data.collections.new(name); bpy.context.scene.collection.children.link(collection)
    for o in objects:
        for old in list(o.users_collection): old.objects.unlink(o)
        collection.objects.link(o)
        if not o.parent: o.location.x+=(-2, -1, 0, 3)[i]
        if o.type=='MESH':
            for slot in o.material_slots:
                if slot.material:
                    key=slot.material.name.split('.')[0]
                    if key in mats: slot.material=mats[key]
bpy.ops.object.select_all(action='DESELECT')
bpy.ops.file.pack_all()
bpy.context.preferences.filepaths.save_version=0
bpy.ops.wm.save_as_mainfile(filepath=os.path.join(base,'CampusProps.blend'))

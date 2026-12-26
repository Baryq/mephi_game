"""Run in Blender with CampusProps.blend open to render the item cutouts."""
import bpy, math, os
from mathutils import Vector, Quaternion

dest=os.path.normpath(os.path.join(os.path.dirname(__file__),'../../Assets/Resources/Hud'))
scene=bpy.context.scene
scene.render.engine='CYCLES'
scene.cycles.samples=10
scene.cycles.max_bounces=3
scene.cycles.use_denoising=True
scene.render.film_transparent=True
scene.render.resolution_x=scene.render.resolution_y=512
scene.render.resolution_percentage=100
scene.render.image_settings.file_format='PNG'
scene.render.image_settings.color_mode='RGBA'
scene.world.use_nodes=True
scene.world.node_tree.nodes.get('Background').inputs[0].default_value=(.32,.37,.45,1)
scene.view_settings.view_transform='AgX'
scene.view_settings.look='AgX - Medium High Contrast'
scene.view_settings.exposure=.5
bpy.ops.object.camera_add()
cam=bpy.context.object
scene.camera=cam
cam.data.type='ORTHO'
cam.data.clip_start=.001
lights=[]
for pos,power,tint in [((-1.4,-1.7,2.2),125,(1,.91,.75)),((1.1,-.9,.8),55,(.8,.89,1)),((-.6,1.3,1),155,(.85,.94,1))]:
    bpy.ops.object.light_add(type='AREA')
    o=bpy.context.object
    o.data.color=tint
    o.rotation_euler=(-Vector(pos)).to_track_quat('-Z','Y').to_euler()
    lights.append((o,Vector(pos),power))

poses={'Flashlight':((1,-.56,.54),-4,1.11),'Key':((.32,-1,.3),-32,1.13),
       'Cloak':((.38,-1,.13),0,1.085),'Battery':((.25,-1,.42),26,1.19),
       'Stepladder':((.65,-1,.31),0,1.23)}
for name,(view,roll,margin) in poses.items():
    for obj in scene.objects:
        if obj.type=='MESH': obj.hide_render=obj.name not in bpy.data.collections[name].objects
    pts=[o.matrix_world@Vector(v.co) for o in bpy.data.collections[name].objects if o.type=='MESH' for v in o.data.vertices]
    direction=Vector(view).normalized()
    q=(-direction).to_track_quat('-Z','Y')@Quaternion((0,0,1),math.radians(roll))
    coords=[q.inverted()@v for v in pts]
    a=Vector([min(v[i] for v in coords) for i in range(3)])
    b=Vector([max(v[i] for v in coords) for i in range(3)])
    center=q@((a+b)*.5)
    size=max((b-a).x,(b-a).y)*margin
    cam.rotation_euler=q.to_euler()
    cam.location=center+direction*size*3
    cam.data.ortho_scale=size
    for o,pos,power in lights:
        o.location=center+pos*size
        o.data.size=size*1.35
        o.data.energy=power*size**2
    scene.render.filepath=os.path.join(dest,name+'.png')
    bpy.ops.render.render(write_still=True)


import bpy, os
from mathutils import Vector

base=os.path.dirname(os.path.abspath(__file__))
resources=os.path.normpath(os.path.join(base,'../../Assets/Resources/Props'))
images={'PropRubber':'Rubber','PropPaint':'Paint','PropSteel':'Steel','PropBody':'Body',
        'PropCellLabel':'CellLabel','PropTorchLabel':'TorchLabel'}
for name in ('Flashlight','Battery','Stepladder','InstalledLadder'):
    bpy.ops.object.select_all(action='SELECT'); bpy.ops.object.delete(use_global=False)
    bpy.ops.import_scene.fbx(filepath=os.path.join(resources,'Models',name+'.fbx'))
    objects=list(bpy.context.selected_objects)
    points=[o.matrix_world@Vector(c) for o in objects if o.type=='MESH' for c in o.bound_box]
    low=Vector(tuple(min(p[i] for p in points) for i in range(3)))
    high=Vector(tuple(max(p[i] for p in points) for i in range(3)))
    center=(low+high)/2; size=max(high-low)
    for o in objects:
        if o.type!='MESH': continue
        for mat in o.data.materials:
            key=mat.name.split('.')[0] if mat else ''
            if key in images:
                mat.use_nodes=True
                node=mat.node_tree.nodes.new('ShaderNodeTexImage')
                node.image=bpy.data.images.load(os.path.join(resources,'Textures',images[key]+'.png'),check_existing=True)
                mat.node_tree.nodes.active=node
    direction=Vector((1.5,-2.5,1.5)).normalized()
    bpy.ops.object.camera_add(location=center+direction*size*3)
    camera=bpy.context.object; camera.rotation_euler=(center-camera.location).to_track_quat('-Z','Y').to_euler()
    camera.data.type='ORTHO'; camera.data.ortho_scale=size*1.65
    scene=bpy.context.scene; scene.camera=camera; scene.render.engine='BLENDER_WORKBENCH'
    sh=scene.display.shading; sh.light='STUDIO'; sh.color_type='TEXTURE'; sh.show_shadows=True
    sh.show_cavity=True; sh.cavity_type='BOTH'; sh.background_type='WORLD'
    scene.render.resolution_x=720; scene.render.resolution_y=600; scene.render.resolution_percentage=100
    scene.render.filepath=os.path.join(base,name+'.png'); bpy.ops.render.render(write_still=True)

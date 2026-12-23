import bpy, os
from mathutils import Vector

scene=bpy.context.scene
bpy.ops.object.camera_add(location=(0,-9,2.7))
camera=bpy.context.object
camera.rotation_euler=(Vector((0,0,.98))-camera.location).to_track_quat('-Z','Y').to_euler()
camera.data.type='ORTHO'; camera.data.ortho_scale=5.5; scene.camera=camera
scene.render.engine='BLENDER_WORKBENCH'
sh=scene.display.shading
sh.light='STUDIO'; sh.color_type='MATERIAL'; sh.show_shadows=True
sh.show_cavity=True; sh.cavity_type='BOTH'; sh.curvature_ridge_factor=1.1
sh.background_type='WORLD'
scene.render.resolution_x=1400; scene.render.resolution_y=650; scene.render.resolution_percentage=100
scene.render.image_settings.file_format='PNG'
scene.render.filepath=os.path.join(os.path.dirname(bpy.data.filepath),'CampusCharacters.png')
bpy.ops.render.render(write_still=True)

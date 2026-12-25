import bpy, math
from mathutils import Vector

scene = bpy.context.scene
scene.render.engine = 'BLENDER_WORKBENCH'
scene.render.resolution_x = 800
scene.render.resolution_y = 600
scene.render.resolution_percentage = 100
scene.render.image_settings.file_format = 'PNG'
scene.render.filepath = r'D:\AnatoCards-AI-XR\Tests\skull_blender_preview.png'
scene.display.shading.light = 'STUDIO'
scene.display.shading.color_type = 'MATERIAL'
scene.display.shading.show_cavity = True

cam_data = bpy.data.cameras.new('PreviewCam')
cam_data.lens = 50
cam = bpy.data.objects.new('PreviewCam', cam_data)
scene.collection.objects.link(cam)
scene.camera = cam

# Front 3/4 view looking at origin (Z-Anatomy faces -Y, +Z up)
cam.location = Vector((0.26, -0.38, 0.08))
direction = Vector((0.0, 0.0, -0.005)) - cam.location
cam.rotation_euler = direction.to_track_quat('-Z', 'Y').to_euler()

bpy.ops.render.render(write_still=True)
print('Saved preview to', r'D:\AnatoCards-AI-XR\Tests\skull_blender_preview.png')

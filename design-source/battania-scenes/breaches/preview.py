"""Run in Blender --background --factory-startup. Preview actual game buffers."""
from pathlib import Path
import bpy, io, gzip, struct, mathutils
root=Path(__file__).resolve().parent
bpy.ops.wm.read_factory_settings(use_empty=True)
sc=bpy.context.scene
bpy.context.preferences.filepaths.save_version=0
f=io.BytesIO(gzip.decompress((root/'Breaches.gz').read_bytes()))
f.seek(512*512*4)
mat=bpy.data.materials.new('Ash & Grave')
mat.use_nodes=True
tree=mat.node_tree
p=next(n for n in tree.nodes if n.type=='BSDF_PRINCIPLED')
tex=tree.nodes.new('ShaderNodeTexImage')
tex.image=bpy.data.images.load(str(root/'Breaches.png'))
tex.image.pack()
tree.links.new(tex.outputs['Color'],p.inputs['Base Color'])
p.inputs['Roughness'].default_value=.67
for i,label in enumerate(['AshMap','GraveMap','AshBreach','GraveBeacon','AshWard','GraveWard']):
    nv,nf=struct.unpack('<ii',f.read(8))
    data=list(struct.iter_unpack('<8f',f.read(32*nv)))
    faces=list(struct.iter_unpack('<3i',f.read(12*nf)))
    m=bpy.data.meshes.new(label)
    m.from_pydata([d[:3] for d in data],[],faces)
    m.update()
    assert not m.validate()
    uv=m.uv_layers.new(name='Breach')
    for loop in m.loops:
        d=data[loop.vertex_index]
        uv.data[loop.index].uv=(d[6],1-d[7])
    m.materials.append(mat)
    obj=bpy.data.objects.new(label,m)
    sc.collection.objects.link(obj)
    obj.location=((-1.4,-5,0),(1.4,-5,0),(-5,0,0),(5,0,0),(-10,-4,0),(10,-4,0))[i]
    if i<2:obj.scale=(.22,)*3
    obj.select_set(True)
assert not f.read(1)
bpy.ops.export_scene.gltf(filepath=str(root/'Breaches.glb'),use_selection=True)
bpy.ops.mesh.primitive_plane_add(size=200, location=(0,0,0))
ground=bpy.context.object
g=bpy.data.materials.new('Clay')
g.diffuse_color=(.061,.075,.069,1)
ground.data.materials.append(g)
sc.world=bpy.data.worlds.new('Soft light')
sc.world.color=(.32,.37,.45)
def aim(o,pt):
    o.rotation_euler=(mathutils.Vector(pt)-o.location).to_track_quat('-Z','Y').to_euler()
for xyz,power,col,size in [((-8,-9,16),4100,(1,.83,.62),5),((6,5,13),5100,(.82,.95,1),3),((5,-9,7),1100,(1,.88,.71),3)]:
    bpy.ops.object.light_add(type='AREA',location=xyz)
    ob=bpy.context.object
    ob.data.energy=power
    ob.data.size=size
    ob.data.color=col
    aim(ob,(0,0,2))
for xyz in [(-5,-1.7,4.2),(5,-1.75,5.1),(-10,-4.7,2.2),(10,-4.7,3)]:
    bpy.ops.object.light_add(type='POINT',location=xyz)
    ob=bpy.context.object
    ob.data.energy=600 if xyz[1]>-2 else 95
    ob.data.color=(1,.15,.025) if xyz[0]<0 else (.13,1,.9)
    ob.data.shadow_soft_size=1.2
bpy.ops.object.camera_add(location=(5,-37,15))
sc.camera=bpy.context.object
aim(sc.camera,(0,0,4.4))
sc.camera.data.type='ORTHO'
sc.camera.data.ortho_scale=25
sc.render.engine='CYCLES'
sc.cycles.samples=6
sc.cycles.use_denoising=True
sc.render.resolution_x=1440
sc.render.resolution_y=870
sc.render.resolution_percentage=100
sc.render.filepath=str(root/'Preview.png')
bpy.ops.wm.save_as_mainfile(filepath=str(root/'Breaches.blend'))
bpy.ops.render.render(write_still=True)

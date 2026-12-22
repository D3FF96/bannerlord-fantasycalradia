"""Run in Blender --background --factory-startup. Preview actual game buffers."""
from pathlib import Path
import bpy, io, gzip, struct, mathutils
root=Path(__file__).resolve().parent
bpy.ops.wm.read_factory_settings(use_empty=True)
sc=bpy.context.scene
bpy.context.preferences.filepaths.save_version=0
f=io.BytesIO(gzip.decompress((root/'Breaches.gz').read_bytes()))
f.seek(512*512*4)
f=io.BytesIO(f.read()+gzip.decompress((root/'Arenas.gz').read_bytes()))
mat=bpy.data.materials.new('Ash & Grave')
mat.use_nodes=True
tree=mat.node_tree
p=next(n for n in tree.nodes if n.type=='BSDF_PRINCIPLED')
tex=tree.nodes.new('ShaderNodeTexImage')
tex.image=bpy.data.images.load(str(root/'Breaches.png'))
tex.image.pack()
tree.links.new(tex.outputs['Color'],p.inputs['Base Color'])
p.inputs['Roughness'].default_value=.67
for i,label in enumerate(['AshMap','GraveMap','AshBreach','GraveBeacon','AshWard','GraveWard','Caldera','Cloister','CinderSeal','BellSeal']):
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
    if i<2:obj.hide_render=True
    else:
        obj.location=[(-11,3,0),(11,3,0),(-19,1,0),(19,1,0),(-18,-5,0),(18,-5,0),(-10,-8,0),(10,-8,0)][i-2]
        obj.select_set(True)
assert not f.read(1)
bpy.ops.export_scene.gltf(filepath=str(root/'Arenas.glb'),use_selection=True)
def add(name,xyz,yaw=0):
    ob=bpy.data.objects[name].copy()
    ob.location=xyz
    ob.rotation_euler.z=yaw
    sc.collection.objects.link(ob)
for d in (-1,1):
    for index in range(3):
        add('Caldera',(-11+d*(6+index*1.35),9-index*6,0),d*-.89)
    add('Cloister',(11+6.6*d,9,0),-.4*d)
    add('Cloister',(11+6.6*d,1,0),1.57)
    for k in range(3):
        add('AshWard',(-11+d*4.8,-1-k*4,0))
        add('GraveWard',(11+d*4.8,-1-k*4,0))
bpy.ops.mesh.primitive_plane_add(size=200, location=(0,0,0))
ground=bpy.context.object
g=bpy.data.materials.new('Clay')
g.use_nodes=True
next(n for n in g.node_tree.nodes if n.type=="BSDF_PRINCIPLED").inputs["Base Color"].default_value=(.042,.037,.036,1)
ground.data.materials.append(g)
sc.world=bpy.data.worlds.new('Soft light')
sc.world.color=(.12,.15,.21)
def aim(o,pt):
    o.rotation_euler=(mathutils.Vector(pt)-o.location).to_track_quat('-Z','Y').to_euler()
for xyz,power,col,size in [((-8,-9,16),4100,(1,.83,.62),5),((6,5,13),5100,(.82,.95,1),3),((5,-9,7),1100,(1,.88,.71),3)]:
    bpy.ops.object.light_add(type='AREA',location=xyz)
    ob=bpy.context.object
    ob.data.energy=power
    ob.data.size=size
    ob.data.color=col
    aim(ob,(0,0,2))
for xyz in [(-11,1.3,4.2),(11,1.25,5.1),(-10,-9,3.4),(10,-9,3.4),(-16,-4,4),(16,-4,4)]:
    bpy.ops.object.light_add(type='POINT',location=xyz)
    ob=bpy.context.object
    ob.data.energy=1750 if xyz[1]>-2 else 1250
    ob.data.color=(1,.15,.025) if xyz[0]<0 else (.13,1,.9)
    ob.data.shadow_soft_size=1.2
bpy.ops.object.camera_add(location=(0,-48,20))
sc.camera=bpy.context.object
aim(sc.camera,(0,0,4.05))
sc.camera.data.type='ORTHO'
sc.camera.data.ortho_scale=48
sc.render.engine='CYCLES'
sc.cycles.samples=10
sc.cycles.use_denoising=True
sc.render.resolution_x=1440
sc.render.resolution_y=710
sc.render.resolution_percentage=100
sc.render.filepath=str(root/'ArenaPreview.png')
bpy.ops.wm.save_as_mainfile(filepath=str(root/'Arenas.blend'))
bpy.ops.render.render(write_still=True)

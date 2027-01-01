# Karanlik Okul - Blender character generator
# Open this file in Blender's Scripting workspace and press Run Script.
# Exports two GLB files beside this script: student.glb and oco.glb.
import bpy, math, os
from mathutils import Vector

def clear_scene():
    bpy.ops.object.select_all(action='SELECT')
    bpy.ops.object.delete(use_global=False)

def mat(name, color, rough=0.72, metallic=0.0):
    m=bpy.data.materials.new(name); m.diffuse_color=(*color,1)
    m.use_nodes=True
    bs=m.node_tree.nodes.get("Principled BSDF")
    bs.inputs["Base Color"].default_value=(*color,1)
    bs.inputs["Roughness"].default_value=rough
    bs.inputs["Metallic"].default_value=metallic
    return m

def uv(name, loc, scale, material, collection=None):
    bpy.ops.mesh.primitive_uv_sphere_add(segments=24, ring_count=16, location=loc)
    o=bpy.context.object; o.name=name; o.scale=scale
    bpy.ops.object.transform_apply(location=False, rotation=False, scale=True)
    o.data.materials.append(material)
    for p in o.data.polygons:p.use_smooth=True
    return o

def capsule_part(name, a, b, radius, material):
    mid=(Vector(a)+Vector(b))/2
    direction=Vector(b)-Vector(a)
    bpy.ops.mesh.primitive_uv_sphere_add(segments=20, ring_count=14, location=mid)
    o=bpy.context.object;o.name=name
    o.scale=(radius,radius,direction.length/2+radius*.45)
    o.rotation_mode='QUATERNION'
    o.rotation_quaternion=Vector((0,0,1)).rotation_difference(direction.normalized())
    o.data.materials.append(material)
    for p in o.data.polygons:p.use_smooth=True
    return o

def cube(name, loc, scale, material, bevel=.04):
    bpy.ops.mesh.primitive_cube_add(size=1, location=loc)
    o=bpy.context.object;o.name=name;o.dimensions=scale
    bpy.ops.object.transform_apply(location=False, rotation=False, scale=True)
    o.data.materials.append(material)
    if bevel:
        mod=o.modifiers.new("Soft crafted edges","BEVEL");mod.width=bevel;mod.segments=3
        o.modifiers.new("Weighted corner normals","WEIGHTED_NORMAL")
    return o

def export_glb(filename, objects):
    out_dir=os.path.join(os.path.dirname(os.path.abspath(__file__)), 'exports')
    os.makedirs(out_dir, exist_ok=True)
    bpy.ops.object.select_all(action='DESELECT')
    for o in objects:o.select_set(True)
    bpy.context.view_layer.objects.active=objects[0]
    bpy.ops.export_scene.gltf(filepath=os.path.join(out_dir,filename),
        export_format='GLB', use_selection=True, export_apply=True)

def build_student():
    skin=mat("Skin - warm natural",(.55,.34,.23))
    hair=mat("Hair - dark brown",(.035,.022,.018))
    shirt=mat("School uniform - navy",(.045,.105,.19))
    trim=mat("Uniform trim",(.72,.72,.67))
    pants=mat("Trousers",(.055,.065,.085))
    shoes=mat("Shoes",(.018,.022,.027))
    backpack=mat("Backpack",(.10,.16,.19))
    eye=mat("Eyes",(.012,.009,.008),.28)
    objects=[]
    def add(o):objects.append(o);return o
    add(capsule_part("Student torso",(0,0,1.00),(0,0,1.55),.25,shirt))
    add(capsule_part("Neck",(0,0,1.53),(0,0,1.67),.075,skin))
    add(uv("Head",(0,0,1.82),(.19,.18,.24),skin))
    add(uv("Hair cap",(0,-.005,1.96),(.195,.185,.14),hair))
    add(cube("Fringe",(0,-.17,1.94),(.25,.055,.07),hair,.025))
    for side in [-1,1]:
        add(uv("Ear",(side*.19,0,1.82),(.045,.055,.07),skin))
        add(uv("Eye",(side*.075,-.169,1.85),(.022,.018,.027),eye))
        add(capsule_part("Upper arm",(side*.25,0,1.45),(side*.32,0,1.10),.075,shirt))
        add(capsule_part("Forearm",(side*.32,0,1.10),(side*.34,-.015,.83),.06,shirt))
        add(uv("Hand",(side*.34,-.015,.79),(.055,.055,.07),skin))
        add(capsule_part("Thigh",(side*.12,0,.88),(side*.13,0,.49),.105,pants))
        add(capsule_part("Shin",(side*.13,0,.49),(side*.13,-.015,.12),.075,pants))
        add(cube("Sneaker",(side*.13,-.07,.075),(.15,.29,.13),shoes,.045))
    add(cube("Backpack",(0,.22,1.20),(.34,.17,.43),backpack,.07))
    add(cube("Collar",(0,-.205,1.49),(.19,.035,.07),trim,.015))
    return objects

def build_oco():
    shadow=mat("Ocu - charcoal",(.012,.016,.022),.98)
    cloth=mat("Ocu - worn dark fabric",(.025,.03,.038),.96)
    eye=mat("Cold pale eyes",(.68,.82,.83),.22)
    objects=[]
    def add(o):objects.append(o);return o
    add(capsule_part("Tall shadow torso",(0,0,1.00),(0,0,1.85),.34,cloth))
    add(uv("Head",(0,0,2.08),(.24,.22,.29),shadow))
    # Hood silhouette
    add(uv("Hood",(0,.015,2.18),(.29,.27,.28),cloth))
    for side in [-1,1]:
        add(capsule_part("Long arm",(side*.31,0,1.75),(side*.43,-.02,.82),.095,cloth))
        add(uv("Hand",(side*.43,-.02,.75),(.09,.085,.13),shadow))
        add(capsule_part("Long leg",(side*.15,0,.95),(side*.17,.01,.12),.12,cloth))
        add(uv("Eye",(side*.085,-.214,2.10),(.026,.018,.022),eye))
    # Ragged lower cloak panels
    for side in [-1,1]:
        p=cube("Cloak hem",(side*.16,.015,.45),(.24,.18,.68),cloth,.025)
        p.rotation_euler[1]=side*.08;add(p)
    return objects

def main():
    clear_scene()
    # Character one
    student=build_student()
    export_glb("student.glb",student)
    # Remove first character before making the creature
    bpy.ops.object.select_all(action='DESELECT')
    for o in student:o.select_set(True)
    bpy.ops.object.delete()
    oco=build_oco()
    export_glb("oco.glb",oco)
    print("Karanlik Okul: student.glb and oco.glb exported.")

main()

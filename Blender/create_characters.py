# Karanlik Okul - Blender character generator
# Open this file in Blender's Scripting workspace and press Run Script.
# Exports two GLB files beside this script: student.glb and oco.glb.
import bpy, math, os
from mathutils import Vector
from mathutils import noise as blender_noise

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
        export_format='GLB', use_selection=True, export_apply=True,
        export_animations=True, export_nla_strips=True, export_force_sampling=True)



def rig_and_animate(objects, creature=False):
    """Create an exported skeletal rig with looping walk/run/sway animation clips."""
    bpy.ops.object.armature_add(enter_editmode=True, location=(0,0,0))
    arm=bpy.context.object
    arm.name="Ocu_Rig" if creature else "Student_Rig"
    arm.data.name=arm.name+"_Skeleton"
    edit=arm.data.edit_bones
    edit.remove(edit[0])

    def bone(name, head, tail, parent=None):
        b=edit.new(name);b.head=head;b.tail=tail
        if parent:b.parent=edit[parent]
        return b.name

    if creature:
        bone("Root",(0,0,0),(0,0,.9))
        bone("Spine",(0,0,.9),(0,0,1.85),"Root")
        bone("Head",(0,0,1.85),(0,0,2.35),"Spine")
        for side,sign in (("L",1),("R",-1)):
            bone("UpperArm."+side,(sign*.31,0,1.75),(sign*.43,0,.82),"Spine")
            bone("Hand."+side,(sign*.43,0,.82),(sign*.43,0,.68),"UpperArm."+side)
            bone("Thigh."+side,(sign*.15,0,.95),(sign*.17,0,.48),"Root")
            bone("Shin."+side,(sign*.17,0,.48),(sign*.17,0,.12),"Thigh."+side)
    else:
        bone("Root",(0,0,0),(0,0,.88))
        bone("Spine",(0,0,.88),(0,0,1.55),"Root")
        bone("Head",(0,0,1.55),(0,0,2.02),"Spine")
        for side,sign in (("L",1),("R",-1)):
            bone("UpperArm."+side,(sign*.25,0,1.45),(sign*.32,0,1.10),"Spine")
            bone("Forearm."+side,(sign*.32,0,1.10),(sign*.34,0,.83),"UpperArm."+side)
            bone("Thigh."+side,(sign*.12,0,.88),(sign*.13,0,.49),"Root")
            bone("Shin."+side,(sign*.13,0,.49),(sign*.13,-.015,.12),"Thigh."+side)
    bpy.ops.object.mode_set(mode='OBJECT')

    for obj in objects:
        if obj.type != 'MESH':
            continue
        name=obj.name.lower()
        side="L" if obj.location.x >= 0 else "R"
        if any(word in name for word in ("head","hood","hair","fringe","ear","eye")):
            target="Head"
        elif "forearm" in name:
            target="Forearm."+side if not creature else "Hand."+side
        elif "arm" in name:
            target="UpperArm."+side
        elif "hand" in name:
            target="Hand."+side if creature else "Forearm."+side
        elif "thigh" in name or "long leg" in name:
            target="Thigh."+side
        elif "shin" in name or "sneaker" in name or "cloak hem" in name:
            target="Shin."+side
        elif "neck" in name or "collar" in name:
            target="Spine"
        else:
            target="Spine"
        group=obj.vertex_groups.new(name=target)
        if len(obj.data.vertices):
            group.add(list(range(len(obj.data.vertices))),1.0,'REPLACE')
        obj.parent=arm
        mod=obj.modifiers.new("Character skeleton","ARMATURE")
        mod.object=arm
        obj.matrix_parent_inverse=arm.matrix_world.inverted()

    def make_clip(name, stride, arm_swing, frames):
        bpy.context.view_layer.objects.active=arm
        action=bpy.data.actions.new(name)
        arm.animation_data_create()
        arm.animation_data.action=action
        for frame in frames:
            phase=(frame-1)/24.0*math.tau
            for side in ("L","R"):
                leg=arm.pose.bones.get("Thigh."+side)
                shin=arm.pose.bones.get("Shin."+side)
                upper=arm.pose.bones.get("UpperArm."+side)
                fore=arm.pose.bones.get("Forearm."+side)
                hand=arm.pose.bones.get("Hand."+side)
                offset=0 if side=="L" else math.pi
                if leg:
                    leg.rotation_mode='XYZ'
                    leg.rotation_euler.x=math.sin(phase+offset)*stride
                    leg.keyframe_insert(data_path="rotation_euler",frame=frame)
                if shin:
                    shin.rotation_mode='XYZ'
                    shin.rotation_euler.x=max(0,math.sin(phase+offset))*stride*.65
                    shin.keyframe_insert(data_path="rotation_euler",frame=frame)
                if upper:
                    upper.rotation_mode='XYZ'
                    upper.rotation_euler.x=-math.sin(phase+offset)*arm_swing
                    upper.keyframe_insert(data_path="rotation_euler",frame=frame)
                if fore:
                    fore.rotation_mode='XYZ'
                    fore.rotation_euler.x=.12+max(0,math.sin(phase+offset))*stride*.18
                    fore.keyframe_insert(data_path="rotation_euler",frame=frame)
                if hand:
                    hand.rotation_mode='XYZ'
                    hand.rotation_euler.x=.08*math.sin(phase+offset)
                    hand.keyframe_insert(data_path="rotation_euler",frame=frame)
            spine=arm.pose.bones.get("Spine")
            if spine:
                spine.rotation_mode='XYZ'
                spine.rotation_euler.z=math.sin(phase*2)*(.035 if creature else .025)
                spine.rotation_euler.x=math.cos(phase*2)*(.018 if creature else .012)
                spine.keyframe_insert(data_path="rotation_euler",frame=frame)
            head=arm.pose.bones.get("Head")
            if head:
                head.rotation_mode='XYZ'
                head.rotation_euler.z=math.sin(phase)*(.045 if creature else .025)
                head.keyframe_insert(data_path="rotation_euler",frame=frame)
            root=arm.pose.bones.get("Root")
            if root and not creature:
                root.location.z=abs(math.sin(phase*2))*.025
                root.keyframe_insert(data_path="location",frame=frame)
        track=arm.animation_data.nla_tracks.new()
        track.name=name
        strip=track.strips.new(name,1,action)
        strip.action_frame_start=1
        strip.action_frame_end=25
        arm.animation_data.action=None

    if creature:
        make_clip("Ocu_Sway",.12,.08,[1,7,13,19,25])
        make_clip("Ocu_Walk",.42,.24,[1,7,13,19,25])
    else:
        make_clip("Student_Walk",.48,.32,[1,7,13,19,25])
        make_clip("Student_Run",.82,.52,[1,7,13,19,25])
    return objects+[arm]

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
    student=rig_and_animate(student, creature=False)
    export_glb("student.glb",student)
    # Remove first character before making the creature
    bpy.ops.object.select_all(action='DESELECT')
    for o in student:o.select_set(True)
    bpy.ops.object.delete()
    oco=build_oco()
    oco=rig_and_animate(oco, creature=True)
    export_glb("oco.glb",oco)
    # Export a real Blender displacement-style courtyard terrain.
    verts=[]; faces=[]
    size=100.0; steps=160
    def height(x,y):
        # Multi-octave procedural Perlin noise (FBM) plus subtle ridged detail.
        p=Vector((x*.075+13.7,y*.075-8.2,2.4))
        fbm=blender_noise.fractal(p,1.0,2.0,5,noise_basis='PERLIN_NEW')
        ridge=1.0-abs(blender_noise.fractal(Vector((x*.19-4.1,y*.19+9.3,7.1)),1.0,2.0,3,noise_basis='PERLIN_NEW'))
        micro=blender_noise.noise_vector(Vector((x*.42,y*.42,3.8)),noise_basis='PERLIN_NEW').z
        edge=max(0.0,min(1.0,(math.hypot(x,y)-27.0)/23.0))
        amplitude=(1.0-edge*.72)
        return (fbm*.24+(ridge-.5)*.045+micro*.012)*amplitude
    for j in range(steps+1):
        y=-size/2+size*j/steps
        for i in range(steps+1):
            x=-size/2+size*i/steps
            verts.append((x,y,height(x,y)))
    stride=steps+1
    for j in range(steps):
        for i in range(steps):
            a=j*stride+i; b=a+1; d=(j+1)*stride+i; cc=d+1
            faces.append((a,d,cc,b))
    mesh=bpy.data.meshes.new("Courtyard_Displacement_Mesh")
    mesh.from_pydata(verts,[],faces); mesh.update()
    uv_layer=mesh.uv_layers.new(name="TerrainUV")
    for poly in mesh.polygons:
        for loop_index in poly.loop_indices:
            vi=mesh.loops[loop_index].vertex_index
            vx,vy,_=verts[vi]
            uv_layer.data[loop_index].uv=((vx+size/2)/size,(vy+size/2)/size)
    terrain=bpy.data.objects.new("Courtyard_Displaced_Terrain",mesh)
    bpy.context.collection.objects.link(terrain)
    ground=mat("Courtyard grass - full PBR",(.24,.34,.17),.92)
    nodes=ground.node_tree.nodes; links=ground.node_tree.links
    bs=nodes.get("Principled BSDF")
    bs.inputs["Metallic"].default_value=.02
    # Procedurally bake PBR base-color and roughness maps for reliable GLB export.
    base_img=bpy.data.images.new("Courtyard_PBR_BaseColor",width=512,height=512,alpha=False)
    base_img.colorspace_settings.name='sRGB'
    rough_img=bpy.data.images.new("Courtyard_PBR_Roughness",width=512,height=512,alpha=False)
    rough_img.colorspace_settings.name='Non-Color'
    base_pixels=[]; rough_pixels=[]
    texel=size/512.0
    for py in range(512):
        y=-size/2+(py+.5)*texel
        for px in range(512):
            x=-size/2+(px+.5)*texel
            n=blender_noise.fractal(Vector((x*.16+4.2,y*.16-2.7,5.4)),1.0,2.0,4,noise_basis='PERLIN_NEW')
            patch=blender_noise.noise(Vector((x*.055-1.3,y*.055+7.8,2.1)),noise_basis='PERLIN_NEW')
            shade=max(.62,min(1.28,.96+n*.38+patch*.12))
            base_pixels.extend((.24*shade,.34*shade,.17*shade,1.0))
            rough=max(.72,min(.99,.88+n*.08))
            rough_pixels.extend((rough,rough,rough,1.0))
    base_img.pixels.foreach_set(base_pixels);base_img.pack()
    rough_img.pixels.foreach_set(rough_pixels);rough_img.pack()
    base_tex=nodes.new("ShaderNodeTexImage");base_tex.image=base_img;base_tex.label="PBR Base Color"
    rough_tex=nodes.new("ShaderNodeTexImage");rough_tex.image=rough_img;rough_tex.label="PBR Roughness";rough_tex.image.colorspace_settings.name='Non-Color'
    links.new(base_tex.outputs["Color"],bs.inputs["Base Color"])
    links.new(rough_tex.outputs["Color"],bs.inputs["Roughness"])
    # Bake a tangent-space normal map from the same procedural noise height field.
    normal_img=bpy.data.images.new("Courtyard_Procedural_Normal",width=512,height=512,alpha=False)
    normal_img.colorspace_settings.name='Non-Color'
    pixels=[]
    texel=size/512.0
    for py in range(512):
        y=-size/2+(py+.5)*texel
        for px in range(512):
            x=-size/2+(px+.5)*texel
            dx=(height(x+texel,y)-height(x-texel,y))/(2*texel)
            dy=(height(x,y+texel)-height(x,y-texel))/(2*texel)
            nx,ny,nz=-dx*2.8,-dy*2.8,1.0
            length=math.sqrt(nx*nx+ny*ny+nz*nz)
            pixels.extend((nx/length*.5+.5,ny/length*.5+.5,nz/length*.5+.5,1.0))
    normal_img.pixels.foreach_set(pixels)
    normal_img.pack()
    tex=nodes.new("ShaderNodeTexImage");tex.image=normal_img;tex.label="Generated terrain normal map"
    tex.interpolation='Linear'
    normal=nodes.new("ShaderNodeNormalMap");normal.space='TANGENT';normal.inputs["Strength"].default_value=.72
    links.new(tex.outputs["Color"],normal.inputs["Color"])
    links.new(normal.outputs["Normal"],bs.inputs["Normal"])
    terrain.data.materials.append(ground)
    for poly in mesh.polygons: poly.use_smooth=True
    terrain["displacement_source"]="Multi-octave procedural noise height field"
    terrain["normal_map"]="Generated tangent-space normal map"
    terrain["pbr_maps"]="Base Color + Roughness + Metallic"
    terrain["grid_resolution"]=str(steps)+" x "+str(steps)
    export_glb("courtyard_terrain.glb",[terrain])
    print("Karanlik Okul: student.glb, oco.glb and courtyard_terrain.glb exported.")

main()

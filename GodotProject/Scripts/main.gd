extends Node3D

# Initial project scaffold only. Replace blockout geometry with licensed,
# rigged character/environment assets before calling this a realistic build.

var player: CharacterBody3D
var camera_pivot: Node3D
var camera: Camera3D
var speed := 4.0
var run_speed := 6.5
var gravity := 18.0
var touch_move := Vector2.ZERO
var look_touch := -1
var last_look := Vector2.ZERO
var run_held := false

func _ready() -> void:
    _build_world()
    _build_player()
    _build_lighting()
    _build_mobile_ui()
    _add_audio_and_story()

func _build_world() -> void:
    var ground := MeshInstance3D.new()
    var plane := PlaneMesh.new()
    plane.size = Vector2(90, 90)
    ground.mesh = plane
    ground.position.y = -0.08
    var ground_mat := StandardMaterial3D.new()
    ground_mat.albedo_color = Color(0.20, 0.27, 0.20)
    ground_mat.roughness = 1.0
    ground.material_override = ground_mat
    add_child(ground)

    _make_box("SchoolMainBlock", Vector3(0, 4, 19), Vector3(30, 8, 10), Color(0.67, 0.62, 0.52))
    _make_box("LeftWing", Vector3(-19, 3.5, 21), Vector3(10, 7, 16), Color(0.58, 0.57, 0.51))
    _make_box("RightWing", Vector3(19, 3.5, 21), Vector3(10, 7, 16), Color(0.58, 0.57, 0.51))
    _make_box("EntranceCanopy", Vector3(0, 5.0, 12.8), Vector3(9, 0.45, 3.5), Color(0.24, 0.28, 0.30))
    _make_entrance_sign()
    _make_box("EntranceDoorLeft", Vector3(-0.72, 1.65, 13.82), Vector3(1.35, 3.3, 0.16), Color(0.18, 0.25, 0.29))
    _make_box("EntranceDoorRight", Vector3(0.72, 1.65, 13.82), Vector3(1.35, 3.3, 0.16), Color(0.18, 0.25, 0.29))
    _make_box("CourtyardPath", Vector3(0, 0.01, 0), Vector3(7, 0.03, 24), Color(0.38, 0.38, 0.35))
    _make_box("BackWall", Vector3(0, 1.5, 33), Vector3(52, 3, 0.5), Color(0.38, 0.40, 0.38))

    for i in range(6):
        var x := -11.0 + float(i) * 4.4
        _make_box("Window_%d" % i, Vector3(x, 4.7, 13.85), Vector3(2.3, 2.0, 0.12), Color(0.12, 0.22, 0.28))

    for i in range(5):
        var x := -12.0 + float(i) * 6.0
        _make_tree(Vector3(x, 0, -8.0 if i % 2 == 0 else -13.0))

    _make_box("BasketballBackboard", Vector3(16, 3.4, -8), Vector3(2.2, 1.4, 0.15), Color(0.82, 0.83, 0.79))
    _make_box("BasketballPole", Vector3(16, 1.7, -8), Vector3(0.16, 3.4, 0.16), Color(0.22, 0.23, 0.23))

    for i in range(8):
        var x := -10.0 + float(i % 4) * 6.5
        var z := -5.0 - float(i / 4) * 5.0
        _make_student(Vector3(x, 0, z), i)

func _build_player() -> void:
    player = CharacterBody3D.new()
    player.name = "Player"
    player.position = Vector3(0, 0.15, -19)
    add_child(player)

    var capsule := CapsuleMesh.new()
    capsule.radius = 0.34
    capsule.height = 1.75
    var body := MeshInstance3D.new()
    body.mesh = capsule
    body.position.y = 0.9
    var mat := StandardMaterial3D.new()
    mat.albedo_color = Color(0.16, 0.22, 0.31)
    body.material_override = mat
    player.add_child(body)

    var collision := CollisionShape3D.new()
    var shape := CapsuleShape3D.new()
    shape.radius = 0.34
    shape.height = 1.75
    collision.shape = shape
    collision.position.y = 0.9
    player.add_child(collision)

    camera_pivot = Node3D.new()
    camera_pivot.position = Vector3(0, 1.5, 0)
    player.add_child(camera_pivot)
    camera = Camera3D.new()
    camera.position = Vector3(0.0, 1.0, 5.5)
    camera.rotation_degrees.x = -10
    camera.current = true
    camera.fov = 72.0
    camera_pivot.add_child(camera)

func _build_lighting() -> void:
    var world_env := WorldEnvironment.new()
    var env := Environment.new()
    env.background_mode = Environment.BG_SKY
    env.sky = Sky.new()
    env.ambient_light_source = Environment.AMBIENT_SOURCE_COLOR
    env.ambient_light_color = Color(0.48, 0.53, 0.60)
    env.ambient_light_energy = 0.65
    env.tonemap_mode = Environment.TONE_MAPPER_FILMIC
    env.fog_enabled = true
    env.fog_light_color = Color(0.58, 0.64, 0.68)
    env.fog_density = 0.006
    env.fog_sky_affect = 0.35
    env.ssao_enabled = true
    env.ssao_radius = 1.4
    env.ssao_intensity = 1.1
    world_env.environment = env
    add_child(world_env)

    var sun := DirectionalLight3D.new()
    sun.rotation_degrees = Vector3(-48, -28, 0)
    sun.light_energy = 1.15
    sun.shadow_enabled = true
    add_child(sun)

func _make_box(label: String, pos: Vector3, size: Vector3, color: Color) -> void:
    var node := StaticBody3D.new()
    node.name = label
    node.position = pos
    var mesh := MeshInstance3D.new()
    var box := BoxMesh.new()
    box.size = size
    mesh.mesh = box
    var material := StandardMaterial3D.new()
    material.albedo_color = color
    material.roughness = 0.9
    mesh.material_override = material
    node.add_child(mesh)
    var collision := CollisionShape3D.new()
    var shape := BoxShape3D.new()
    shape.size = size
    collision.shape = shape
    node.add_child(collision)
    add_child(node)

func _make_entrance_sign() -> void:
    # School name sign, facing the courtyard and the arriving player.
    _make_box("SchoolNameSignBoard", Vector3(0, 6.45, 13.72), Vector3(9.4, 1.25, 0.24), Color(0.10, 0.16, 0.22))
    var sign_text := Label3D.new()
    sign_text.name = "SchoolNameText"
    sign_text.text = "ZONGULDAK MERKEZ ORTAOKULU"
    sign_text.position = Vector3(0, 6.43, 13.575)
    sign_text.font_size =  sixty_four()
    sign_text.pixel_size = 0.012
    sign_text.outline_size = 8
    sign_text.modulate = Color(0.98, 0.95, 0.82)
    sign_text.horizontal_alignment = HORIZONTAL_ALIGNMENT_CENTER
    sign_text.vertical_alignment = VERTICAL_ALIGNMENT_CENTER
    add_child(sign_text)

func sixty_four() -> int:
    return 64

func _make_tree(pos: Vector3) -> void:
    var trunk := MeshInstance3D.new()
    var trunk_mesh := CylinderMesh.new()
    trunk_mesh.top_radius = 0.18
    trunk_mesh.bottom_radius = 0.28
    trunk_mesh.height = 2.2
    trunk.mesh = trunk_mesh
    trunk.position = pos + Vector3(0, 1.1, 0)
    var bark := StandardMaterial3D.new()
    bark.albedo_color = Color(0.25, 0.16, 0.10)
    trunk.material_override = bark
    add_child(trunk)

    var crown := MeshInstance3D.new()
    var crown_mesh := SphereMesh.new()
    crown_mesh.radius = 1.35
    crown_mesh.height = 2.5
    crown.mesh = crown_mesh
    crown.position = pos + Vector3(0, 2.8, 0)
    var leaves := StandardMaterial3D.new()
    leaves.albedo_color = Color(0.12, 0.24, 0.15)
    crown.material_override = leaves
    add_child(crown)

func _make_student(pos: Vector3, index: int) -> void:
    var npc := Node3D.new()
    npc.name = "Student_%d" % index
    npc.position = pos
    var idle_script = preload("res://Scripts/student_idle.gd")
    npc.set_script(idle_script)
    add_child(npc)
    var torso := MeshInstance3D.new()
    var mesh := CapsuleMesh.new()
    mesh.radius = 0.27
    mesh.height = 1.45
    torso.mesh = mesh
    torso.position.y = 0.76
    var m := StandardMaterial3D.new()
    m.albedo_color = [Color(0.20,0.26,0.38), Color(0.42,0.22,0.18), Color(0.22,0.34,0.26)][index % 3]
    torso.material_override = m
    npc.add_child(torso)
    var head := MeshInstance3D.new()
    var head_mesh := SphereMesh.new()
    head_mesh.radius = 0.22
    head_mesh.height = 0.44
    head.mesh = head_mesh
    head.position.y = 1.68
    var skin := StandardMaterial3D.new()
    skin.albedo_color = Color(0.72, 0.54, 0.42)
    head.material_override = skin
    npc.add_child(head)

func _add_audio_and_story() -> void:
    var audio_script = preload("res://Scripts/audio_manager.gd")
    var audio_node = audio_script.new()
    audio_node.name = "AudioManager"
    add_child(audio_node)
    var story_script = preload("res://Scripts/story_hud.gd")
    var story_node = story_script.new()
    story_node.name = "StoryHUD"
    add_child(story_node)

func _build_mobile_ui() -> void:
    var controls_script = preload("res://Scripts/mobile_controls.gd")
    var controls = controls_script.new()
    add_child(controls)
    controls.move_changed.connect(_on_move_changed)
    controls.look_changed.connect(_on_look_changed)
    controls.run_changed.connect(_on_run_changed)

func _on_move_changed(value: Vector2) -> void:
    touch_move = value

func _on_look_changed(delta: Vector2) -> void:
    camera_pivot.rotate_y(-delta.x * 0.006)
    camera.rotate_x(-delta.y * 0.004)
    camera.rotation.x = clamp(camera.rotation.x, deg_to_rad(-35), deg_to_rad(25))

func _on_run_changed(pressed: bool) -> void:
    run_held = pressed

func _unhandled_input(event: InputEvent) -> void:
    if event is InputEventMouseMotion and Input.is_mouse_button_pressed(MOUSE_BUTTON_RIGHT):
        camera_pivot.rotate_y(-event.relative.x * 0.004)
        camera.rotate_x(-event.relative.y * 0.003)
        camera.rotation.x = clamp(camera.rotation.x, deg_to_rad(-35), deg_to_rad(25))

func _physics_process(delta: float) -> void:
    if player == null:
        return
    var keyboard_vec := Vector2(
        Input.get_action_strength("ui_right") - Input.get_action_strength("ui_left"),
        Input.get_action_strength("ui_down") - Input.get_action_strength("ui_up")
    )
    var input_vec := touch_move if touch_move.length() > 0.08 else keyboard_vec
    var direction := (camera_pivot.global_basis * Vector3(input_vec.x, 0, input_vec.y)).normalized()
    direction.y = 0
    var target_speed := run_speed if (run_held or Input.is_key_pressed(KEY_SHIFT)) else speed
    player.velocity.x = direction.x * target_speed
    player.velocity.z = direction.z * target_speed
    if not player.is_on_floor():
        player.velocity.y -= gravity * delta
    else:
        player.velocity.y = 0
    player.move_and_slide()
    var audio_node = get_node_or_null("AudioManager")
    if audio_node:
        audio_node.update_footsteps(input_vec.length() > 0.08, run_held or Input.is_key_pressed(KEY_SHIFT), delta)

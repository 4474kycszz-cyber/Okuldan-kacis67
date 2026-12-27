extends CanvasLayer

signal move_changed(value: Vector2)
signal look_changed(delta: Vector2)
signal run_changed(pressed: bool)

var joystick_center := Vector2.ZERO
var joystick_value := Vector2.ZERO
var joystick_active := false
var look_active := false
var last_look := Vector2.ZERO
var joystick_radius := 74.0
var move_pad: Control
var look_pad: Control

func _ready() -> void:
    _build_overlay()

func _build_overlay() -> void:
    var root := Control.new()
    root.set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
    root.mouse_filter = Control.MOUSE_FILTER_IGNORE
    add_child(root)

    var title := Label.new()
    title.text = "KARANLIK OKUL"
    title.position = Vector2(22, 18)
    title.add_theme_font_size_override("font_size", 20)
    title.add_theme_color_override("font_color", Color(0.92, 0.93, 0.90))
    root.add_child(title)

    move_pad = Control.new()
    move_pad.name = "MoveJoystick"
    move_pad.position = Vector2(26, -190)
    move_pad.set_anchors_preset(Control.PRESET_BOTTOM_LEFT)
    move_pad.size = Vector2(170, 170)
    move_pad.mouse_filter = Control.MOUSE_FILTER_STOP
    move_pad.draw.connect(_draw_joystick)
    move_pad.gui_input.connect(_on_move_input)
    root.add_child(move_pad)

    look_pad = Control.new()
    look_pad.name = "LookArea"
    look_pad.set_anchors_preset(Control.PRESET_RIGHT_WIDE)
    look_pad.anchor_left = 0.48
    look_pad.anchor_right = 1.0
    look_pad.anchor_top = 0.12
    look_pad.anchor_bottom = 0.82
    look_pad.mouse_filter = Control.MOUSE_FILTER_STOP
    look_pad.gui_input.connect(_on_look_input)
    root.add_child(look_pad)

    var run_button := Button.new()
    run_button.text = "KOŞ"
    run_button.custom_minimum_size = Vector2(94, 58)
    run_button.anchor_left = 1.0
    run_button.anchor_right = 1.0
    run_button.anchor_top = 1.0
    run_button.anchor_bottom = 1.0
    run_button.offset_left = -122
    run_button.offset_right = -24
    run_button.offset_top = -178
    run_button.offset_bottom = -120
    run_button.button_down.connect(func(): run_changed.emit(true))
    run_button.button_up.connect(func(): run_changed.emit(false))
    root.add_child(run_button)

func _draw_joystick() -> void:
    var center := move_pad.size * 0.5
    move_pad.draw_circle(center, joystick_radius, Color(0.05, 0.07, 0.09, 0.34))
    move_pad.draw_arc(center, joystick_radius, 0, TAU, 48, Color(0.85, 0.88, 0.90, 0.55), 3.0)
    move_pad.draw_circle(center + joystick_value * 48.0, 27.0, Color(0.78, 0.83, 0.86, 0.72))

func _on_move_input(event: InputEvent) -> void:
    if event is InputEventScreenTouch:
        joystick_active = event.pressed
        if not event.pressed:
            joystick_value = Vector2.ZERO
            move_changed.emit(Vector2.ZERO)
            move_pad.queue_redraw()
    elif event is InputEventScreenDrag and joystick_active:
        var center := move_pad.size * 0.5
        var offset := (event.position - center) / joystick_radius
        joystick_value = offset.limit_length(1.0)
        move_changed.emit(Vector2(joystick_value.x, joystick_value.y))
        move_pad.queue_redraw()
    elif event is InputEventMouseButton:
        joystick_active = event.pressed
        if not event.pressed:
            joystick_value = Vector2.ZERO
            move_changed.emit(Vector2.ZERO)
    elif event is InputEventMouseMotion and joystick_active:
        joystick_value = ((event.position - move_pad.size * 0.5) / joystick_radius).limit_length(1.0)
        move_changed.emit(joystick_value)
        move_pad.queue_redraw()

func _on_look_input(event: InputEvent) -> void:
    if event is InputEventScreenTouch:
        look_active = event.pressed
        last_look = event.position
    elif event is InputEventScreenDrag and look_active:
        var delta := event.position - last_look
        last_look = event.position
        look_changed.emit(delta)
    elif event is InputEventMouseButton:
        look_active = event.pressed
        last_look = event.position
    elif event is InputEventMouseMotion and look_active:
        var delta := event.position - last_look
        last_look = event.position
        look_changed.emit(delta)

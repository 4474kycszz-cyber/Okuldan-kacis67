extends CanvasLayer

var objective_label: Label
var subtitle_label: Label
var action_button: Button
var stage := 0

func _ready() -> void:
    var root := Control.new()
    root.set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
    root.mouse_filter = Control.MOUSE_FILTER_IGNORE
    add_child(root)

    objective_label = Label.new()
    objective_label.text = "GÖREV  •  Okul kapısına doğru ilerle"
    objective_label.position = Vector2(24, 76)
    objective_label.add_theme_font_size_override("font_size", 17)
    objective_label.add_theme_color_override("font_color", Color(0.95, 0.91, 0.78))
    root.add_child(objective_label)

    subtitle_label = Label.new()
    subtitle_label.text = "Sabah zili çalmak üzere. Herkes bahçede."
    subtitle_label.position = Vector2(24, 112)
    subtitle_label.add_theme_font_size_override("font_size", 15)
    subtitle_label.add_theme_color_override("font_color", Color(0.85, 0.88, 0.90))
    root.add_child(subtitle_label)

    action_button = Button.new()
    action_button.text = "ETKİLEŞİM"
    action_button.custom_minimum_size = Vector2(118, 54)
    action_button.anchor_left = 1.0
    action_button.anchor_right = 1.0
    action_button.anchor_top = 1.0
    action_button.anchor_bottom = 1.0
    action_button.offset_left = -148
    action_button.offset_right = -24
    action_button.offset_top = -94
    action_button.offset_bottom = -32
    action_button.pressed.connect(_on_action)
    root.add_child(action_button)

func _on_action() -> void:
    stage += 1
    if stage == 1:
        objective_label.text = "GÖREV  •  Arkadaşlarının yanına git"
        subtitle_label.text = "Zil sesi bahçede yankılanıyor."
    elif stage == 2:
        objective_label.text = "GÖREV  •  Okul girişini bul"
        subtitle_label.text = "Bir anlığına binanın içinden tuhaf bir ses geldi."
    else:
        objective_label.text = "GÖREV  •  Sınıfına ulaş"
        subtitle_label.text = "Koridor bugün her zamankinden sessiz."

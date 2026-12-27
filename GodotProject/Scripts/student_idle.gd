extends Node3D

@export var sway_amount := 0.035
@export var sway_speed := 1.1
var _origin := Vector3.ZERO
var _phase := 0.0

func _ready() -> void:
    _origin = position
    _phase = randf() * TAU

func _process(delta: float) -> void:
    _phase += delta * sway_speed
    position = _origin + Vector3(0.0, sin(_phase) * sway_amount, 0.0)
    rotation.y = sin(_phase * 0.42) * 0.12

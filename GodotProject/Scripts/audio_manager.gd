extends Node

var ambience_player: AudioStreamPlayer
var bell_player: AudioStreamPlayer
var footsteps_player: AudioStreamPlayer
var _step_timer := 0.0
var _bell_timer: Timer

func _ready() -> void:
    ambience_player = AudioStreamPlayer.new()
    ambience_player.name = "CourtyardAmbience"
    ambience_player.volume_db = -25.0
    ambience_player.stream = _make_ambience()
    add_child(ambience_player)
    ambience_player.play()

    bell_player = AudioStreamPlayer.new()
    bell_player.name = "SchoolBell"
    bell_player.volume_db = -9.0
    bell_player.stream = _make_bell()
    add_child(bell_player)

    footsteps_player = AudioStreamPlayer.new()
    footsteps_player.name = "Footsteps"
    footsteps_player.volume_db = -17.0
    footsteps_player.stream = _make_footstep()
    add_child(footsteps_player)

    _bell_timer = Timer.new()
    _bell_timer.wait_time = 28.0
    _bell_timer.one_shot = true
    _bell_timer.timeout.connect(play_bell)
    add_child(_bell_timer)
    _bell_timer.start()

func play_bell() -> void:
    if bell_player:
        bell_player.play()

func update_footsteps(moving: bool, running: bool, delta: float) -> void:
    if not moving:
        _step_timer = 0.0
        return
    _step_timer -= delta
    if _step_timer <= 0.0:
        footsteps_player.pitch_scale = 1.18 if running else 0.92
        footsteps_player.play()
        _step_timer = 0.34 if running else 0.52

func _make_bell() -> AudioStreamWAV:
    return _make_tone(2.4, 660.0, true)

func _make_footstep() -> AudioStreamWAV:
    var stream := _make_tone(0.13, 85.0, false)
    return stream

func _make_ambience() -> AudioStreamWAV:
    var rate := 22050
    var frames := rate * 5
    var data := PackedByteArray()
    data.resize(frames * 2)
    var rng := RandomNumberGenerator.new()
    rng.randomize()
    for i in range(frames):
        var t := float(i) / float(rate)
        var hum := sin(TAU * 110.0 * t) * 0.018 + sin(TAU * 164.8 * t) * 0.010
        var wind := rng.randf_range(-0.012, 0.012)
        var value := clampf(hum + wind, -1.0, 1.0)
        data.encode_s16(i * 2, int(value * 32767.0))
    var stream := AudioStreamWAV.new()
    stream.format = AudioStreamWAV.FORMAT_16_BITS
    stream.mix_rate = rate
    stream.stereo = false
    stream.data = data
    stream.loop_mode = AudioStreamWAV.LOOP_FORWARD
    stream.loop_begin = 0
    stream.loop_end = frames
    return stream

func _make_tone(duration: float, frequency: float, bell: bool) -> AudioStreamWAV:
    var rate := 22050
    var frames := int(duration * rate)
    var data := PackedByteArray()
    data.resize(frames * 2)
    for i in range(frames):
        var t := float(i) / float(rate)
        var fade := 1.0 - float(i) / float(frames)
        var wave := sin(TAU * frequency * t)
        if bell:
            wave = sin(TAU * frequency * t) + 0.48 * sin(TAU * frequency * 2.01 * t) + 0.22 * sin(TAU * frequency * 3.0 * t)
            fade = exp(-2.0 * t) * minf(1.0, t * 18.0)
        else:
            wave *= exp(-t * 25.0)
        var sample := clampf(wave * fade * 0.34, -1.0, 1.0)
        data.encode_s16(i * 2, int(sample * 32767.0))
    var stream := AudioStreamWAV.new()
    stream.format = AudioStreamWAV.FORMAT_16_BITS
    stream.mix_rate = rate
    stream.stereo = false
    stream.data = data
    return stream

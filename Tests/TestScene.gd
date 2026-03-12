extends Node

func _ready() -> void:
  var test_scene: PackedScene = load("res://Tests/TestSceneCSharp.tscn")
  if test_scene == null:
    push_error("Unable to load res://Tests/TestSceneCSharp.tscn")
    get_tree().quit(1)
    return

  add_child(test_scene.instantiate())


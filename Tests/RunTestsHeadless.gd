extends SceneTree

func _initialize() -> void:
  var test_scene: PackedScene = load("res://Tests/TestSceneCSharp.tscn")
  if test_scene == null:
    push_error("Unable to load res://Tests/TestSceneCSharp.tscn")
    quit(1)
    return

  root.add_child(test_scene.instantiate())


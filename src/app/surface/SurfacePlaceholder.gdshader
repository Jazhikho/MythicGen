shader_type spatial;

uniform sampler2D height_texture : hint_default_white;
uniform float sea_level : hint_range(0.0, 1.0) = 0.5;

void vertex() {
	float h = texture(height_texture, UV).r;
	float disp = (h - sea_level) * 0.1;
	VERTEX += NORMAL * disp;
}

void fragment() {
	float h = texture(height_texture, UV).r;
	ALBEDO = vec3(h, h, h);
}

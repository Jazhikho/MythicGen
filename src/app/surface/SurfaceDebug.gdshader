shader_type spatial;

uniform sampler2D height_texture : hint_default_white;
uniform sampler2D liquid_mask_texture : hint_default_black;
uniform sampler2D river_mask_texture : hint_default_black;
uniform int debug_layer : hint_range(0, 3) = 0;

void vertex() {
}

void fragment() {
	vec3 out_color;
	if (debug_layer == 0) {
		float h = texture(height_texture, UV).r;
		out_color = vec3(h, h, h);
	} else if (debug_layer == 1) {
		float liquid = texture(liquid_mask_texture, UV).r;
		out_color = vec3(liquid, liquid, liquid);
	} else if (debug_layer == 2) {
		float river = texture(river_mask_texture, UV).r;
		out_color = vec3(river, river, river);
	} else {
		float h = texture(height_texture, UV).r;
		float liquid = texture(liquid_mask_texture, UV).r;
		float river = texture(river_mask_texture, UV).r;
		out_color = vec3(h, liquid, river);
	}
	ALBEDO = out_color;
}

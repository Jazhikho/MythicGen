shader_type spatial;

uniform sampler2D height_texture : hint_default_white;
uniform sampler2D surface_class_texture : hint_default_black;
uniform sampler2D liquid_mask_texture : hint_default_black;
uniform sampler2D river_mask_texture : hint_default_black;
uniform sampler2D temperature_texture : hint_default_black;
uniform sampler2D moisture_texture : hint_default_black;
uniform sampler2D palette_texture : hint_default_white;
uniform int analysis_layer : hint_range(0, 5) = 0;

vec3 banded(float v) {
	float band = floor(v * 8.0) / 8.0;
	return vec3(band, band * 0.8, 1.0 - band);
}

void vertex() {
}

void fragment() {
	vec3 out_color;
	if (analysis_layer == 0) {
		float id = texture(surface_class_texture, UV).r;
		out_color = texture(palette_texture, vec2(id, 0.5)).rgb;
	} else if (analysis_layer == 1) {
		float t = texture(temperature_texture, UV).r;
		out_color = banded(t);
	} else if (analysis_layer == 2) {
		float m = texture(moisture_texture, UV).r;
		out_color = banded(m);
	} else if (analysis_layer == 3) {
		float river = texture(river_mask_texture, UV).r;
		out_color = vec3(river, river * 0.5, 1.0);
	} else if (analysis_layer == 4) {
		float h = texture(height_texture, UV).r;
		out_color = banded(h);
	} else {
		float liquid = texture(liquid_mask_texture, UV).r;
		out_color = vec3(0.0, liquid, 1.0 - liquid);
	}
	ALBEDO = out_color;
}

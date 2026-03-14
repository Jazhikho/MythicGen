shader_type spatial;

uniform sampler2D height_texture : hint_default_white;
uniform sampler2D surface_class_texture : hint_default_black;
uniform sampler2D liquid_mask_texture : hint_default_black;
uniform sampler2D river_mask_texture : hint_default_black;
uniform sampler2D palette_texture : hint_default_white;
uniform sampler2D normal_texture : hint_default_white;
uniform sampler2D temperature_texture : hint_default_black;
uniform float sea_level : hint_range(0.0, 1.0) = 0.5;
uniform float displacement_strength : hint_range(0.0, 1.0) = 0.15;
uniform vec3 light_direction = vec3(0.5, 0.5, 0.7);
uniform float ocean_depth_tint : hint_range(0.0, 1.0) = 0.3;
uniform float snow_line : hint_range(0.0, 1.0) = 0.85;
uniform float rim_strength : hint_range(0.0, 1.0) = 0.4;

void vertex() {
	float h = texture(height_texture, UV).r;
	float disp = (h - sea_level) * displacement_strength;
	VERTEX += NORMAL * disp;
}

void fragment() {
	float h = texture(height_texture, UV).r;
	float liquid = texture(liquid_mask_texture, UV).r;
	float river = texture(river_mask_texture, UV).r;
	float surface_id = texture(surface_class_texture, UV).r;
	float temp = texture(temperature_texture, UV).r;
	vec3 surface_color = texture(palette_texture, vec2(surface_id, 0.5)).rgb;

	vec3 land_color = surface_color;
	float snow_blend = smoothstep(snow_line - 0.05, snow_line + 0.05, h) * (1.0 - temp * 0.5);
	land_color = mix(land_color, vec3(0.95, 0.97, 1.0), snow_blend * (1.0 - liquid));

	vec3 water_color = mix(vec3(0.1, 0.25, 0.5), vec3(0.05, 0.15, 0.35), (sea_level - h) * 2.0);
	vec3 base_color = mix(land_color, water_color, liquid);

	vec3 river_color = vec3(0.2, 0.4, 0.6);
	base_color = mix(base_color, river_color, river * 0.8);

	vec3 norm = NORMAL;
	vec3 normal_map = texture(normal_texture, UV).rgb;
	vec3 tangent_normal = normal_map * 2.0 - 1.0;
	norm = normalize(norm + tangent_normal * 0.5);

	float NdotL = max(0.0, dot(norm, normalize(light_direction)));
	float diffuse = 0.5 + 0.5 * NdotL;

	float rim = 1.0 - max(0.0, dot(norm, VIEW));
	rim = pow(rim, 2.0) * rim_strength;
	ALBEDO = base_color * diffuse + vec3(0.6, 0.7, 0.9) * rim;
}

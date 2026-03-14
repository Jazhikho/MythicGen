shader_type spatial;

uniform sampler2D height_texture : hint_default_white, filter_linear_mipmap, repeat_enable;
uniform sampler2D surface_class_texture : hint_default_black, filter_linear_mipmap, repeat_enable;
uniform sampler2D liquid_mask_texture : hint_default_black, filter_linear_mipmap, repeat_enable;
uniform sampler2D river_mask_texture : hint_default_black, filter_linear_mipmap, repeat_enable;
uniform sampler2D palette_texture : hint_default_white, filter_linear_mipmap, repeat_enable;
uniform sampler2D normal_texture : hint_default_white, filter_linear_mipmap, repeat_enable;
uniform sampler2D temperature_texture : hint_default_black, filter_linear_mipmap, repeat_enable;
uniform float sea_level : hint_range(0.0, 1.0) = 0.5;
uniform float displacement_strength : hint_range(0.0, 1.0) = 0.15;
uniform vec3 light_direction = vec3(0.5, 0.5, 0.7);
uniform float ocean_depth_tint : hint_range(0.0, 1.0) = 0.3;
uniform float snow_line : hint_range(0.0, 1.0) = 0.85;
uniform float rim_strength : hint_range(0.0, 1.0) = 0.4;

// Equirectangular UV: wrap X to avoid seam; soften poles to reduce pinching.
vec2 globe_uv(vec2 uv) {
	float u = fract(uv.x);
	float v = uv.y;
	return vec2(u, v);
}

// Blend factor for pole softening (1.0 at pole, 0.0 away from pole).
float pole_blend(vec2 uv) {
	float near_top = 1.0 - smoothstep(0.0, 0.06, uv.y);
	float near_bot = smoothstep(1.0, 0.94, uv.y);
	return clamp(near_top + near_bot, 0.0, 1.0);
}

void vertex() {
	vec2 uv = globe_uv(UV);
	float h = texture(height_texture, uv).r;
	float disp = (h - sea_level) * displacement_strength;
	VERTEX += NORMAL * disp;
}

void fragment() {
	vec2 uv = globe_uv(UV);
	float pole = pole_blend(uv);

	float h = texture(height_texture, uv).r;
	float liquid = texture(liquid_mask_texture, uv).r;
	float river = texture(river_mask_texture, uv).r;
	float surface_id = texture(surface_class_texture, uv).r;
	float temp = texture(temperature_texture, uv).r;
	vec3 surface_color = texture(palette_texture, vec2(surface_id, 0.5)).rgb;

	vec3 land_color = surface_color;
	float snow_blend = smoothstep(snow_line - 0.05, snow_line + 0.05, h) * (1.0 - temp * 0.5);
	land_color = mix(land_color, vec3(0.95, 0.97, 1.0), snow_blend * (1.0 - liquid));

	vec3 water_color = mix(vec3(0.1, 0.25, 0.5), vec3(0.05, 0.15, 0.35), (sea_level - h) * 2.0);
	vec3 base_color = mix(land_color, water_color, liquid);

	vec3 river_color = vec3(0.2, 0.4, 0.6);
	base_color = mix(base_color, river_color, river * 0.8);

	vec3 norm = NORMAL;
	vec3 normal_map = texture(normal_texture, uv).rgb;
	vec3 tangent_normal = normal_map * 2.0 - 1.0;
	norm = normalize(norm + tangent_normal * 0.5);

	float NdotL = max(0.0, dot(norm, normalize(light_direction)));
	float diffuse = 0.5 + 0.5 * NdotL;

	float rim = 1.0 - max(0.0, dot(norm, VIEW));
	rim = pow(rim, 2.0) * rim_strength;
	vec3 final_color = base_color * diffuse + vec3(0.6, 0.7, 0.9) * rim;

	// Soften pole pinch: blend toward a uniform pole color (ice/water tint).
	vec3 pole_color = mix(vec3(0.5, 0.6, 0.85), vec3(0.7, 0.8, 0.95), temp);
	ALBEDO = mix(final_color, pole_color, pole * 0.7);
}

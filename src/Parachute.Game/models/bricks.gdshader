shader_type spatial;

// Red lines on white, like the walls on the original screen.
uniform vec4 brick_colour : source_color = vec4(0.95, 0.93, 0.9, 1.0);
uniform vec4 mortar_colour : source_color = vec4(0.8, 0.13, 0.12, 1.0);
uniform vec4 pavement_colour : source_color = vec4(0.62, 0.64, 0.66, 1.0);
uniform vec2 brick_size = vec2(1.1, 0.52);
uniform float mortar_width = 0.07;

varying vec3 world_position;
varying vec3 world_normal;

void vertex() {
	world_position = (MODEL_MATRIX * vec4(VERTEX, 1.0)).xyz;
	world_normal = MODEL_NORMAL_MATRIX * NORMAL;
}

void fragment() {
	// The sides of the box face along x, so they need z to run along the bricks.
	float along = abs(world_normal.x) > 0.5 ? world_position.z : world_position.x;
	float row = floor(world_position.y / brick_size.y);
	vec2 in_brick = vec2(
		mod(along + mod(row, 2.0) * brick_size.x * 0.5, brick_size.x),
		mod(world_position.y, brick_size.y));
	bool is_mortar = in_brick.x < mortar_width || in_brick.y < mortar_width;
	vec3 wall = is_mortar ? mortar_colour.rgb : brick_colour.rgb;
	ALBEDO = world_normal.y > 0.5 ? pavement_colour.rgb : wall;
	ROUGHNESS = 0.8;
}

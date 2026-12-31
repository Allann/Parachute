// Runs on the graphics card. vertex() runs for every corner of the mesh, fragment() for every pixel.
shader_type spatial;

uniform vec3 deep_colour : source_color = vec3(0.05, 0.33, 0.55);
uniform vec3 crest_colour : source_color = vec3(0.3, 0.68, 0.8);

varying vec2 surface_position;

void vertex() {
	surface_position = VERTEX.xz;
	VERTEX.y += 0.06 * sin(VERTEX.x * 0.7 + TIME * 1.3) + 0.04 * sin(VERTEX.z * 1.3 + TIME);
}

void fragment() {
	// Bend the coordinates first, so that the ripples wander instead of forming a grid.
	vec2 p = surface_position;
	p += 0.9 * vec2(sin(p.y * 0.8 + TIME * 0.4), sin(p.x * 0.55 - TIME * 0.3));
	p += 0.5 * vec2(sin(p.y * 1.9 - TIME * 0.5), sin(p.x * 1.3 + TIME * 0.4));
	float ripple = sin(p.y * 3.2 + sin(p.x * 0.9) * 1.5 + TIME * 0.8);
	float patches = 0.5 + 0.5 * sin(p.x * 0.8 + p.y * 0.37);

	// Fade ripples with distance, where they would be too fine to draw cleanly.
	float nearness = 1.0 - smoothstep(12.0, 45.0, -VERTEX.z);
	float crest = smoothstep(0.75, 1.0, ripple) * patches * nearness;

	ALBEDO = mix(deep_colour, crest_colour, crest);
	ROUGHNESS = 0.3;
}

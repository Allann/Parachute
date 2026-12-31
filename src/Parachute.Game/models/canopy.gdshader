// Paints white panels on a black canopy and cuts a scalloped edge out of the rim.
shader_type spatial;
render_mode cull_disabled;

const float PANELS = 8.0;

varying vec3 dome_position;

void vertex() {
	dome_position = VERTEX;
}

void fragment() {
	float turn = atan(dome_position.x, dome_position.z) / TAU;
	float across_panel = abs(fract(turn * PANELS) - 0.5) * 2.0; // 0 mid-panel, 1 at a seam

	float scallop = 0.16 * (1.0 - across_panel * across_panel);
	if (dome_position.y < scallop) {
		discard;
	}

	bool is_white = across_panel < 0.5 && dome_position.y > 0.28 && dome_position.y < 0.8;
	ALBEDO = is_white ? vec3(0.95) : vec3(0.035, 0.035, 0.045);
	ROUGHNESS = 0.6;
}

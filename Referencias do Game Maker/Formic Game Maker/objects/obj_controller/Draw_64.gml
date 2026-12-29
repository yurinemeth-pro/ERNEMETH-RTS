if (is_selecting) {
    var _cor = make_color_rgb(0, 120, 215);
    draw_set_alpha(0.25);
    draw_set_color(_cor);
    draw_rectangle(sel_x1, sel_y1, sel_x2, sel_y2, false);
    draw_set_alpha(0.7);
    draw_rectangle(sel_x1, sel_y1, sel_x2, sel_y2, true);
    draw_set_alpha(1);
}

draw_set_halign(fa_left); // Reseta o alinhamento

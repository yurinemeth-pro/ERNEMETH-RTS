// --- EVENTO DRAW (obj_player) ---

// 1. CÁLCULO DA INTENSIDADE (TRANSIÇÃO SMOOTH)
// Usamos vel_atual em vez de speed para garantir que o balanço suma ao acelerar
var _alvo_intensidade = (vel_atual < 0.5) ? 1 : 0;
intensidade_balanco = lerp(intensidade_balanco, _alvo_intensidade, 0.05);

var _bv = 0; var _ox = 0; var _oy = 0;

// Efeito de flutuação (Balanço)
_bv = (dsin(current_time * 0.12) * 6) * intensidade_balanco;
_ox = (dsin(current_time * 0.08) * 5) * intensidade_balanco;
_oy = (dcos(current_time * 0.16) * 3) * intensidade_balanco;

// 2. CONTORNO VIBRANTE (Aura de Seleção)
if (is_selected) {
    gpu_set_blendmode(bm_add);
    // Usando o azul tecnológico suave (mesmo tom da UI que ajustamos antes)
    var _cor_neon = make_color_rgb(150, 200, 255); 
    
    for (var i = 0; i < 360; i += 45) {
        var _lx = lengthdir_x(3, i);
        var _ly = lengthdir_y(3, i);
        draw_sprite_ext(sprite_index, image_index, x + _ox + _lx, y + _oy + _ly, image_xscale, image_yscale, image_angle + _bv, _cor_neon, 0.4);
    }
    gpu_set_blendmode(bm_normal);
}

// 3. DESENHO DA NAVE
draw_sprite_ext(sprite_index, image_index, x + _ox, y + _oy, image_xscale, image_yscale, image_angle + _bv, image_blend, image_alpha);

// 4. INDICADOR DE DESTINO (Círculo do Botão Direito)
if (is_selected && mostrar_alvo) {
    var _cor_alvo = make_color_rgb(150, 200, 255); // Azul suave
    
    // Desenha o preenchimento bem fraquinho
    draw_set_alpha(0.1);
    draw_set_color(_cor_alvo);
    draw_circle(target_x, target_y, 45, false); 
    
    // Desenha a borda um pouco mais visível
    draw_set_alpha(0.4);
    draw_circle(target_x, target_y, 45, true);
    
    // Efeito visual extra: Uma linha fina da nave até o alvo (opcional, remova se não gostar)
    // draw_line_width_color(x, y, target_x, target_y, 1, _cor_alvo, _cor_alvo);
    
    draw_set_alpha(1);
}

// --- DESENHO DO ESCUDO (DUNA STYLE) ---
if (shield_active) {
    var _cor_escudo = make_color_rgb(0, 255, 255); // Ciano Neon
    draw_set_alpha(0.5 + random(0.2)); // Flicker
    
    // Desenha o arco frontal baseado no image_angle
    for (var i = -shield_arc/2; i < shield_arc/2; i += 10) {
        var _x1 = x + lengthdir_x(50, image_angle + i);
        var _y1 = y + lengthdir_y(50, image_angle + i);
        var _x2 = x + lengthdir_x(55, image_angle + i + 10);
        var _y2 = y + lengthdir_y(55, image_angle + i + 10);
        
        draw_line_width_color(_x1, _y1, _x2, _y2, 3, _cor_escudo, _cor_escudo);
    }
    draw_set_alpha(1);
}

// (Sua lógica de desenho da nave e aura de seleção continua abaixo...)

// Efeito visual de morte (Tela escurecendo)
if (estado_morte) {
    var _alpha = 1 - (timer_morte / 180); // Vai de 0 a 1 conforme o tempo passa
    draw_set_alpha(_alpha);
    draw_set_color(c_black);
    draw_rectangle(0, 0, display_get_gui_width(), display_get_gui_height(), false);
    draw_set_alpha(1);
    
    // Texto opcional de derrota
    draw_set_halign(fa_center);
    draw_set_valign(fa_middle);
    draw_text_transformed(display_get_gui_width()/2, display_get_gui_height()/2, "SISTEMAS CRÍTICOS: FALHA TOTAL", 1.5, 1.5, 0);
}
// --- Evento DRAW GUI ---

draw_set_halign(fa_left);
draw_set_valign(fa_top);
draw_set_font(-1); 

// Debug
var _cor_debug = make_color_rgb(0, 50, 100);
draw_text_color(10, 10, "ESTADO: " + string(estagio_transicao), _cor_debug, _cor_debug, _cor_debug, _cor_debug, 1);

// 3. TÍTULO PRINCIPAL
if (menu_alpha > 0) {
    draw_set_halign(fa_center);
    draw_set_font(fnt_titulo);
    draw_text_transformed_color(display_get_gui_width()/2, 150, "PROJETO NETUNO", 2, 2, 0, c_aqua, c_aqua, c_white, c_white, menu_alpha);
}

// 4. MÁQUINA DE ESTADOS
switch (estagio_transicao) {
    case "MENU":
    case "DESCENDO":
        draw_set_halign(fa_center);
        draw_set_font(fnt_menu);
        var _flash = (estagio_transicao == "MENU") ? abs(dsin(current_time * 0.005)) : 1;
        draw_text_color(display_get_gui_width()/2, display_get_gui_height()/2 + 50, "PRESSIONE QUALQUER TECLA PARA INICIALIZAR", c_white, c_white, c_white, c_white, _flash * menu_alpha);
        break;
        
    case "JOGANDO":
        var _texto_completo = "- Sonda de reconhecimento ativa. Identifique o objeto.";
        if (caracteres_exibidos < string_length(_texto_completo)) caracteres_exibidos += 0.3; 
        else timer_mensagem++; 
        
        if (timer_mensagem > 120) alpha_missao -= 0.02;
        
        if (alpha_missao > 0) {
            draw_set_halign(fa_center);
            var _texto_parcial = string_copy(_texto_completo, 1, floor(caracteres_exibidos));
            draw_set_font(fnt_missao);
            draw_text_color(display_get_gui_width()/2, display_get_gui_height() - 120, _texto_parcial, c_aqua, c_aqua, c_aqua, c_aqua, alpha_missao);
        }
        break;

    case "CUTSCENE":
        draw_set_halign(fa_center);
        draw_set_font(fnt_missao);
        draw_text_color(display_get_gui_width()/2, display_get_gui_height() - 100, "IDENTIFICANDO ALVO...", c_aqua, c_aqua, c_aqua, c_aqua, 1);
        break;
}
draw_set_alpha(1);


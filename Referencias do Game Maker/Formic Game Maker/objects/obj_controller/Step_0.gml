// 1. CAPTURA AS DUAS COORDENADAS
var _mouse_mundo_x = mouse_x;
var _mouse_mundo_y = mouse_y;
var _mouse_gui_x = device_mouse_x_to_gui(0);
var _mouse_gui_y = device_mouse_y_to_gui(0);

// 2. INÍCIO DA SELEÇÃO
if (mouse_check_button_pressed(mb_left)) {
    is_selecting = true;
    
    // Coordenadas para o DESENHO (GUI)
    sel_x1 = _mouse_gui_x; 
    sel_y1 = _mouse_gui_y;
    
    // Coordenadas para a LÓGICA (MUNDO)
    mundo_x1 = _mouse_mundo_x;
    mundo_y1 = _mouse_mundo_y;

    // Limpa seleção atual
    with(obj_player) is_selected = false;
    ds_list_clear(global.selected_units);
}

// 3. DURANTE A SELEÇÃO
if (is_selecting) {
    sel_x2 = _mouse_gui_x;
    sel_y2 = _mouse_gui_y;
    
    mundo_x2 = _mouse_mundo_x;
    mundo_y2 = _mouse_mundo_y;

    // 4. FINALIZAR SELEÇÃO (SOLTAR BOTÃO)
    if (mouse_check_button_released(mb_left)) {
        is_selecting = false;

        // Usamos as coordenadas do MUNDO para checar se o player está dentro
        var _x1 = min(mundo_x1, mundo_x2);
        var _y1 = min(mundo_y1, mundo_y2);
        var _x2 = max(mundo_x1, mundo_x2);
        var _y2 = max(mundo_y1, mundo_y2);

        with(obj_player) {
            if (point_in_rectangle(x, y, _x1, _y1, _x2, _y2)) {
                is_selected = true;
                ds_list_add(global.selected_units, id);
            }
        }
    }
}

// 5. COMANDO DE MOVIMENTO (Botão Direito)
if (mouse_check_button_pressed(mb_right)) {
    for (var i = 0; i < ds_list_size(global.selected_units); i++) {
        var _u = global.selected_units[| i];
        if (instance_exists(_u)) {
            _u.target_x = mouse_x;
            _u.target_y = mouse_y;
        }
    }
}

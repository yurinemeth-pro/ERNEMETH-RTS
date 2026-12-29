// --- BLOCO 1: LÓGICA DO MENU ---
if (estagio_transicao == "MENU") {
    menu_alpha = 1;
    zoom_nivel = zoom_menu; 

    // AGORA ACEITA QUALQUER TECLA OU MOUSE
    if (mouse_check_button_pressed(mb_any) || keyboard_check_pressed(vk_anykey)) {
        window_set_fullscreen(true); 
        game_started = true;
        estagio_transicao = "DESCENDO";
        estagio_transicao_iniciada = false; 
    }
    exit; 
}

// --- BLOCO 2: TRANSIÇÃO DE DESCIDA (O ZOOM) ---
if (estagio_transicao == "DESCENDO") {
    if (estagio_transicao_iniciada == false) {
        origem_x = camera_get_view_x(camera);
        origem_y = camera_get_view_y(camera);
        
        // Alvo dinâmico (onde o player estiver agora)
        destino_x = obj_player.x - (largura_alvo / 2);
        destino_y = obj_player.y - (altura_alvo / 2);
        
        estagio_transicao_iniciada = true;
    }
    
    // Suavização do zoom e do alpha
    zoom_nivel = lerp(zoom_nivel, 1.0, 0.03); 
    menu_alpha = lerp(menu_alpha, 0, 0.05); 
    
    var _total_zoom = zoom_menu - 1.0;
    var _progresso = clamp((zoom_menu - zoom_nivel) / _total_zoom, 0, 1);
    
    var _cam_x = lerp(origem_x, destino_x, _progresso);
    var _cam_y = lerp(origem_y, destino_y, _progresso);
    
    camera_set_view_pos(camera, _cam_x, _cam_y);
    camera_set_view_size(camera, largura_alvo * zoom_nivel, altura_alvo * zoom_nivel);

    if (zoom_nivel <= 1.01) {
        zoom_nivel = 1.0;
        menu_alpha = 0;
        estagio_transicao = "JOGANDO"; 
        follow_player = true;
        target_look = obj_player;
    }
}

// --- BLOCO 3: GAMEPLAY + CUTSCENE ---
if (estagio_transicao == "JOGANDO" || estagio_transicao == "CUTSCENE") {
    // 3.1 Espaço trava/destrava
    if (keyboard_check_pressed(vk_space)) {
        follow_player = !follow_player;
        if (follow_player) target_look = obj_player;
    }
    
    if (follow_player && instance_exists(obj_player)) target_look = obj_player;

    // 3.2 Zoom Manual
    var _mouse_wheel = mouse_wheel_down() - mouse_wheel_up();
    if (_mouse_wheel != 0) {
        zoom_nivel = clamp(zoom_nivel + (_mouse_wheel * 0.5), zoom_min, zoom_max);
        var _novo_w = largura_alvo * zoom_nivel;
        var _novo_h = altura_alvo * zoom_nivel;
        var _cx = camera_get_view_x(camera) + (camera_get_view_width(camera)/2);
        var _cy = camera_get_view_y(camera) + (camera_get_view_height(camera)/2);
        camera_set_view_size(camera, _novo_w, _novo_h);
        camera_set_view_pos(camera, _cx - (_novo_w/2), _cy - (_novo_h/2));
    }

    // 3.3 Middle Mouse Drag
    if (mouse_check_button_pressed(mb_middle)) {
        drag_x = mouse_x; drag_y = mouse_y;
        is_dragging = true; follow_player = false; 
    }
    if (is_dragging) {
        if (mouse_check_button(mb_middle)) {
            camera_set_view_pos(camera, camera_get_view_x(camera) + (drag_x - mouse_x), camera_get_view_y(camera) + (drag_y - mouse_y));
        } else { is_dragging = false; }
    } 
    
    // 3.4 Seguir Alvo
    if (!is_dragging && instance_exists(target_look)) {
		
		// --- DENTRO DO BLOCO DE SEGUIR ALVO (STEP) ---
		if (!is_dragging && instance_exists(target_look)) {
		    var _tx = target_look.x - (camera_get_view_width(camera) / 2);
		    var _ty = target_look.y - (camera_get_view_height(camera) / 2);
    
		    // Aplicamos o tremor de forma aleatória baseado na shake_force
		    var _shake_x = random_range(-shake_force, shake_force);
		    var _shake_y = random_range(-shake_force, shake_force);
    
		    // Posição final = Suavização (Lerp) + Tremor
		    var _final_x = lerp(camera_get_view_x(camera), _tx, 0.05) + _shake_x;
		    var _final_y = lerp(camera_get_view_y(camera), _ty, 0.05) + _shake_y;
    
		    camera_set_view_pos(camera, _final_x, _final_y);
    
		    // Reduz o tremor gradualmente (Efeito de amortecimento)
		    shake_force = lerp(shake_force, 0, 0.1); 
		}
        var _tx = target_look.x - (camera_get_view_width(camera) / 2);
        var _ty = target_look.y - (camera_get_view_height(camera) / 2);
        camera_set_view_pos(camera, lerp(camera_get_view_x(camera), _tx, 0.05), lerp(camera_get_view_y(camera), _ty, 0.05));
    }
}
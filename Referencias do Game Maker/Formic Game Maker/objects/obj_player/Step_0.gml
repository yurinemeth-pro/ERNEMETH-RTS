// =============================================================================
// EVENTO STEP - obj_player (VERSÃO FINAL RESTAURADA + ITEM 10)
// =============================================================================

// --- 1. ENTRADA DE CONTROLES ---
var _key_up    = keyboard_check(ord("W")) || keyboard_check(vk_up);
var _key_left  = keyboard_check(ord("A")) || keyboard_check(vk_left);
var _key_right = keyboard_check(ord("D")) || keyboard_check(vk_right);
var _mouse_click_left  = mouse_check_button_pressed(mb_left);
var _mouse_click_right = mouse_check_button_pressed(mb_right);
var _key_space = keyboard_check_pressed(vk_space);

// --- 2. GESTÃO DE VELOCIDADE (OVERFLOW) ---
if (vel_max_atual > vel_max_base) {
    vel_max_atual -= 0.15; 
} else {
    vel_max_atual = vel_max_base;
}

// --- 3. SELEÇÃO E ALVO ---
if (_mouse_click_left) is_selected = position_meeting(mouse_x, mouse_y, id);

if (_mouse_click_right && is_selected) {
    var _check_inimigo = instance_nearest(mouse_x, mouse_y, obj_enemy_worker);
    if (_check_inimigo != noone && point_distance(mouse_x, mouse_y, _check_inimigo.x, _check_inimigo.y) < 150) {
        alvo_enxame = _check_inimigo;
        mostrar_alvo = false;
        fase_dogfight = "AFASTAR"; 
        timer_fuga_maxima = 0; 
    } else {
        alvo_enxame = noone;
        target_x = mouse_x; target_y = mouse_y;
        mostrar_alvo = true;
    }
}

// --- 4. LÓGICA DE MOVIMENTAÇÃO E IA ---
// 1. Inicializa a variável de controle para o sistema de boost não dar erro de leitura
var _ia_pediu_boost = false; 

if (estado_morte) {
    alvo_enxame = noone; 
    mostrar_alvo = false; 
    image_angle += 0.3; 
} 
else {
    // A. MANUAL (Prioridade se o jogador apertar teclas)
    if (is_selected && (_key_up || _key_left || _key_right)) {
        alvo_enxame = noone; 
        mostrar_alvo = false;
        if (_key_left)  image_angle += velocidade_giro;
        if (_key_right) image_angle -= velocidade_giro;
        if (_key_up)    vel_atual = min(vel_atual + aceleracao, vel_max_atual);
        else            vel_atual = max(vel_atual - desaceleracao, 0);
    }
    
    // B. IA DOGFIGHT (Lógica de combate contra o enxame)
    else if (instance_exists(alvo_enxame)) {
        var _inimigo_prox = instance_nearest(x, y, obj_enemy_worker);
        var _dist = distance_to_object(_inimigo_prox);
        var _dir_inimigo = point_direction(x, y, _inimigo_prox.x, _inimigo_prox.y);

        switch (fase_dogfight) {
            case "AFASTAR":
                // TRAVA DE SEGURANÇA: Se o escudo está ativo, ignora a fuga e mantém o curso do impacto!
                if (shield_active) {
                    vel_atual = vel_max_atual; // Garante que a velocidade de boost não seja cortada
                    break; 
                }

                if (energia_atual >= custo_combo) timer_fuga_maxima++;
                
                var _dir_fuga = _dir_inimigo + 180;
                image_angle -= clamp(angle_difference(image_angle, _dir_fuga), -velocidade_giro, velocidade_giro);
                vel_atual = min(vel_atual + aceleracao, vel_max_base); 
                
                // Só vira para o ataque se estiver longe e com energia, ou se o timer de "medo" estourar
                if ((_dist >= distancia_segura && energia_atual >= custo_combo) || timer_fuga_maxima >= 300) {
                    timer_fuga_maxima = 0;
                    fase_dogfight = "ATACAR";
                }
            break;

            case "ATACAR":
                // Aborta se a energia sumiu no caminho e não estamos protegidos
                if (energia_atual < 15 && !shield_active) { fase_dogfight = "AFASTAR"; break; }

                var _diff_atk = angle_difference(image_angle, _dir_inimigo);
                image_angle -= clamp(_diff_atk, -velocidade_giro, velocidade_giro);
                vel_atual = min(vel_atual + aceleracao, vel_max_base);

                if (abs(_diff_atk) < 30 && can_shoot && energia_atual >= 10) {
                    can_shoot = false; alarm[2] = 10;
                    var _t = instance_create_layer(x, y, "Instances", obj_projectile);
                    _t.direction = image_angle; _t.image_angle = image_angle;
                }
                
                // Se chegar muito perto, prepara o atravessar
                if (_dist < 180) fase_dogfight = "ATRAVESSAR";
            break;

            case "ATRAVESSAR":
                _ia_pediu_boost = true; // Aciona o gatilho do Tópico 5
                
                // Só muda de fase quando o escudo ligar, confirmando que o boost aconteceu
                if (shield_active) {
                    fase_dogfight = "AFASTAR"; 
                }
            break;
        }
    }
    
    // C. MOUSE (Movimentação por clique no mapa)
    else if (mostrar_alvo) {
        var _dist_real = point_distance(x, y, target_x, target_y);
        if (_dist_real > 10) {
            var _dir_alvo = point_direction(x, y, target_x, target_y);
            image_angle -= clamp(angle_difference(image_angle, _dir_alvo), -velocidade_giro, velocidade_giro);
            
            if (_dist_real < dist_frenagem) vel_atual = max(vel_atual - desaceleracao, 0);
            else vel_atual = min(vel_atual + aceleracao, vel_max_atual);
        } 
        else { mostrar_alvo = false; vel_atual = 0; }
    }
    
    // D. NEUTRO (Desaceleração natural)
    else { 
        vel_atual = max(vel_atual - desaceleracao, 0); 
    }
}

// --- 5. BOOST E ESCUDO ---
if ((_key_space || _ia_pediu_boost) && !estado_morte) {
    // 1º DASH (Gasta energia)
    if (can_boost && energia_atual >= custo_combo) {
        can_boost = false; 
        can_dash_again = false; // Bloqueado até o Alarm 3 liberar
        boost_timer = boost_cooldown; 
        energia_atual -= custo_combo;
        
        shield_active = true; 
        shield_timer = shield_duration;
        vel_max_atual = vel_boost; 
        vel_atual = vel_boost;
        
        if (instance_exists(obj_camera)) obj_camera.shake_force = 15;
        part_particles_create(sistema_rastro, x, y, tipo_rastro, 25);
        alarm[3] = 60; // Libera o "can_dash_again" em 1 segundo
    } 
    // 2º DASH (O "Double Dash" grátis após 1s)
    else if (can_dash_again) {
        can_dash_again = false; 
        shield_active = true; 
        shield_timer = shield_duration; // Renova o escudo
        vel_max_atual = vel_boost;
        vel_atual = vel_boost;
        
        if (instance_exists(obj_camera)) obj_camera.shake_force = 20;
        part_particles_create(sistema_rastro, x, y, tipo_rastro, 30);
    }
}

// Gerenciamento dos estados (Essencial para não bugar)
if (shield_active) {
    shield_timer--;
    if (shield_timer <= 0) shield_active = false;
    
    // Repulsão de inimigos
    var _lp = ds_list_create();
    var _n = collision_circle_list(x, y, 100, obj_enemy_worker, false, true, _lp, false);
    for (var i = 0; i < _n; i++) {
        var _en = _lp[| i];
        var _db = point_direction(x, y, _en.x, _en.y);
        if (abs(angle_difference(image_angle, _db)) < shield_arc / 2) with(_en) motion_add(_db, 10);
    }
    ds_list_destroy(_lp);
}

if (!can_boost) {
    boost_timer--;
    if (boost_timer <= 0) can_boost = true;
}
energia_atual = min(energia_atual + energia_recuperacao, energia_max);

// --- 6. APLICAÇÃO DA FÍSICA ---
x += lengthdir_x(vel_atual, (estado_morte ? direcao_morte : image_angle));
y += lengthdir_y(vel_atual, (estado_morte ? direcao_morte : image_angle));

// --- 7. DANO E COMBATE ---
if (pode_apanhar && !estado_morte) {
    var _in = instance_place(x, y, obj_enemy_worker);
    if (_in != noone) {
        var _dir_d = point_direction(x, y, _in.x, _in.y);
        var _blq = (shield_active && abs(angle_difference(image_angle, _dir_d)) < shield_arc / 2);
        if (!_blq) {
            hp -= _in.dano_ao_player; pode_apanhar = false; alarm[0] = 30;
            image_blend = c_orange;
            if (instance_exists(obj_camera)) obj_camera.shake_force = 10;
        }
    }
}
image_blend = merge_color(image_blend, c_white, 0.1);

// --- 8. ANIMAÇÃO E ESTÉTICA (SISTEMA GRADUAL INVERSO) ---

var _dg = angle_difference(image_angle, angle_anterior);

// 1. Define para onde a nave "quer" inclinar
if (abs(_dg) > 0.1) {
    inclina_alvo = (_dg > 0) ? 2 : -2; // 2 para Esquerda, -2 para Direita
} else {
    inclina_alvo = 0; // Quer voltar para o centro
}

// 2. Aproxima a inclinação atual do alvo (Interpolação)
if (inclina_atual < inclina_alvo) inclina_atual += velocidade_inclina;
if (inclina_atual > inclina_alvo) inclina_atual -= velocidade_inclina;

// 3. Mapeia a inclinação para os Frames
// Arredondamos para pegar o frame exato
var _frame_arredondado = round(inclina_atual);

switch(_frame_arredondado) {
    case 2:  image_index = 2; break; // Esquerda Forte
    case 1:  image_index = 1; break; // Esquerda Leve
    case 0:  image_index = 0; break; // Centro
    case -1: image_index = 3; break; // Direita Leve
    case -2: image_index = 4; break; // Direita Forte
}

angle_anterior = image_angle;

// --- Rastro (Mantido) ---
if (vel_atual > 1 && !estado_morte) {
    var _cx = x + lengthdir_x(-22, image_angle);
    var _cy = y + lengthdir_y(-22, image_angle);
    part_type_direction(tipo_rastro, image_angle + 170, image_angle + 190, 0, 0);
    part_particles_create(sistema_rastro, _cx, _cy, tipo_rastro, (vel_atual > vel_max_base ? 5 : 2));
}

// --- 9. MORTE ---
if (hp <= 0 && !estado_morte) {
    estado_morte = true; timer_morte = 240; direcao_morte = image_angle;
    image_blend = c_dkgray;
}
if (estado_morte) {
    timer_morte--; image_angle += 0.3;
    if (timer_morte <= 0) { global.cutscene_feita = false; room_restart(); }
}

// --- 10. TRIGGER DE CUTSCENE (O VOLTA DO QUE NÃO FOI!) ---
if (instance_exists(obj_enemy_spawner)) {
    if (point_distance(x, y, obj_enemy_spawner.x, obj_enemy_spawner.y) < 1700 && !global.cutscene_feita) {
        global.cutscene_feita = true;
        if (instance_exists(obj_camera)) {
            obj_camera.estagio_transicao = "CUTSCENE"; 
            obj_camera.follow_player = false;
            obj_camera.target_look = obj_enemy_spawner; 
            obj_camera.alarm[0] = 180; // Tempo da câmera focada no spawner
        }
    }
}
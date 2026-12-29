speed *= 0.98; // Atrito

// 1. ESTADOS
var _alvo_x = x; var _alvo_y = y;
if (instance_exists(obj_player)) {
    var _dist_p = point_distance(x, y, obj_player.x, obj_player.y);
    estado = (_dist_p < range_deteccao) ? "cacar" : "rondar";
}

// 2. ALVOS
if (estado == "cacar") {
    _alvo_x = obj_player.x + lengthdir_x(32, real(id) % 360);
    _alvo_y = obj_player.y + lengthdir_y(32, real(id) % 360);
} else if (instance_exists(meu_spawner)) {
    var _ang = (current_time * 0.05 + (real(id) * 0.1)) % 360;
    _alvo_x = meu_spawner.x + lengthdir_x(30, _ang);
    _alvo_y = meu_spawner.y + lengthdir_y(30, _ang);
}

motion_add(point_direction(x, y, _alvo_x, _alvo_y), 0.15);

// 3. SEPARAÇÃO DINÂMICA E CAOS (A nuvem cresce com a quantidade)
if (check_timer-- <= 0) {
    var _total_inimigos = instance_number(obj_enemy_worker);
    
    // CALCULANDO O RAIO DINÂMICO AQUI (O segredo para a nuvem expandir)
    // Se quiser que ela cresça MAIS, aumente o 0.1 para 0.2
    var _raio_dinamico = 80 + (_total_inimigos * 0.1); 
    _raio_dinamico = min(_raio_dinamico, 600); // Limite máximo de espalhamento

    var _v = instance_find(obj_enemy_worker, irandom(_total_inimigos - 1));
    
    if (_v != id && _v != noone) {
        if (point_distance(x, y, _v.x, _v.y) < _raio_dinamico) {
            var _dir_rep = point_direction(_v.x, _v.y, x, y) + random_range(-45, 45);
            
            // Força de empurrão levemente maior para nuvens grandes
            var _forca_expansao = 0.9 + (_total_inimigos * 0.0005);
            motion_add(_dir_rep, _forca_expansao * resistencia_caotica);
        }
    }
    check_timer = 10;
}

// MANTENHA O RESTANTE DO CÓDIGO IGUAL (EFEITO BARATA TONTA)
if (timer_espasmo-- <= 0) {
    direction += random_range(-60, 60); 
    speed += random_range(0.5, 1.1);
    timer_espasmo = irandom_range(30, 90);
}


direction += (dsin(current_time * 0.12 + (real(id) * 0.73)) * 4) * agitacao_individual;

// 4. FINALIZAÇÃO
if (speed > velocidade) speed = velocidade;
image_angle = direction;

if (hp <= 0) {
    // REPEAT faz o código rodar várias vezes no mesmo frame
    repeat(12) { 
        // Cria o estilhaço na posição do inimigo
        var _pedaco = instance_create_layer(x, y, "Instances", obj_debris);
        
        // Garante que ele receba uma direção aleatória aqui mesmo
        _pedaco.direction = random(360);
        _pedaco.speed = random_range(3, 8);
		
    }
    
    // Agora sim o inimigo some
    instance_destroy();
}


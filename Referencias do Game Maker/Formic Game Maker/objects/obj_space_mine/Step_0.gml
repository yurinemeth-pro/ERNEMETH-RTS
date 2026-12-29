image_angle += 2;

// 1. DETECÇÃO POR CONTATO FÍSICO (Mais preciso para um torpedo)
var _inst = instance_place(x, y, obj_enemy_worker);

if (_inst != noone) {
    
    // 2. EXPLOSÃO ÚNICA EM ÁREA
    with (obj_enemy_worker) {
        if (point_distance(x, y, other.x, other.y) < other.raio_dano) {
            hp = 0; // Mata os inimigos no raio
        }
    }
    
    // 3. CRIA O EFEITO VISUAL AZUL (Ajustaremos o objeto abaixo)
    instance_create_layer(x, y, "Instances", obj_explosion_visual);
    
    // 4. DESTRUIÇÃO IMEDIATA (Para não ficar matando em loop)
    instance_destroy();
}

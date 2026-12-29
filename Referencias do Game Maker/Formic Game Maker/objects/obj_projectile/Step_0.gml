// 1. O tiro verifica se colidiu com um inimigo (worker ou qualquer outro)
// Usamos instance_place para detectar a colisão física baseada no sprite
var _alvo = instance_place(x, y, obj_enemy_worker);

if (_alvo != noone) {
    // 2. Tira vida do inimigo usando o HP dele
    _alvo.hp -= 1; 
    
    // 3. O tiro se destrói ao impactar
    instance_destroy();
    
    // Opcional: Aqui você pode criar uma pequena faísca ou som de impacto
}

// 4. Segurança: Se o tiro sair da tela, ele também se destrói
if (x < -100 || x > room_width + 100 || y < -100 || y > room_height + 100) {
    instance_destroy();
}

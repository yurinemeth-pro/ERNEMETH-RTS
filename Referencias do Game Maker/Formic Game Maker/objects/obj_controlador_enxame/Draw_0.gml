// No Draw Event do Controlador
with (obj_enemy_worker) {
    var _dist_player = point_distance(x, y, obj_player.x, obj_player.y);
    // Diminui um pouco a escala de quem está longe (simula perspectiva)
    var _escala = clamp(1 - (_dist_player / 6000), 0.5, 1.2); 
    
    draw_sprite_ext(sprite_index, image_index, x, y, _escala, _escala, direction, c_white, 1);
}

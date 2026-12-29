if (!surface_exists(fog_surf)) {
    fog_surf = surface_create(room_width, room_height);
}

surface_set_target(fog_surf);
    draw_clear_alpha(c_black, 0.98); // Escuridão profunda

    gpu_set_blendmode(bm_subtract);
    
    // O segredo do fade sem bordas:
    // Desenhamos o Sprite de degradê que você criou. 
    // O tamanho dele é controlado pelo raio_visao.
    var _escala = (raio_visao * 2) / sprite_get_width(spr_light_grad);
    
    // Desenhamos 2 vezes para garantir que o centro seja 100% limpo e a borda 100% esfumaçada
    draw_sprite_ext(spr_light_grad, 0, luz_x, luz_y, _escala, _escala, 0, c_white, 1);
    draw_sprite_ext(spr_light_grad, 0, luz_x, luz_y, _escala * 0.8, _escala * 0.8, 0, c_white, 0.5);
    
    gpu_set_blendmode(bm_normal);
surface_reset_target();

draw_surface(fog_surf, 0, 0);

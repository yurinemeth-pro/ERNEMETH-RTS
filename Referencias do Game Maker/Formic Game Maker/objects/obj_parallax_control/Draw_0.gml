// 1. Tenta pegar o depth. Se a camada não existir, ele usa o depth padrão (0)
if (layer_exists("Camada_Estrelas_2")) {
    depth = layer_get_depth("Camada_Estrelas_2");
}

// 2. Coordenadas
var _cam = view_camera[0];
var _cx = camera_get_view_x(_cam) + (camera_get_view_width(_cam) / 2);
var _cy = camera_get_view_y(_cam) + (camera_get_view_height(_cam) / 2);

var _mx = 5000 + (_cx - 5000) * distancia_estrelas_2;
var _my = 5000 + (_cy - 5000) * distancia_estrelas_2;

// 3. Desenho Seguro
// Resetamos o blend mode antes de começar só por garantia
gpu_set_blendmode(bm_normal); 

if (sprite_exists(spr_parallax_estrelas_2)) {
    gpu_set_blendmode(bm_add);

    // Verificamos se o array existe antes do loop
    if (is_array(mosaico_dados)) {
        for (var i = 0; i < array_length(mosaico_dados); i++) {
            var _d = mosaico_dados[i];
            draw_sprite_ext(spr_parallax_estrelas_2, 0, _mx + _d.offX, _my + _d.offY, 1, 1, _d.angle, c_white, 0.4);
        }
    }

    gpu_set_blendmode(bm_normal); // <--- OBRIGATÓRIO FECHAR AQUI
}
// 1. Pega a posição central da câmera
// IMPORTANTE: Use view_camera[0] para garantir que pega a câmera ativa
var _cam_id = view_camera[0];
var _cam_x = camera_get_view_x(_cam_id) + (camera_get_view_width(_cam_id) / 2);
var _cam_y = camera_get_view_y(_cam_id) + (camera_get_view_height(_cam_id) / 2);

// 2. Faz as coordenadas da "Luz" seguirem a câmera (Suave)
luz_x = lerp(luz_x, _cam_x, 0.1);
luz_y = lerp(luz_y, _cam_y, 0.1);

// 3. Crescimento Gradual após a cutscene
if (global.cutscene_feita) {
    raio_visao = lerp(raio_visao, raio_max_fase, 0.005); 
}

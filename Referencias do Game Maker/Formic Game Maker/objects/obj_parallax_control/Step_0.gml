// 1. Pegar a posição central da visão (onde o Player está)
var _cam_x = camera_get_view_x(view_camera[0]);
var _cam_y = camera_get_view_y(view_camera[0]);
var _cam_w = camera_get_view_width(view_camera[0]);
var _cam_h = camera_get_view_height(view_camera[0]);

var _centro_x = _cam_x + (_cam_w / 2);
var _centro_y = _cam_y + (_cam_h / 2);

// 2. Agora centralizamos as imagens de 10k no Player 
// E aplicamos o "atraso" (parallax) baseado no quanto o player se moveu do centro da sala (5000)

var _desvio_x = (_centro_x - 5000);
var _desvio_y = (_centro_y - 5000);

// Nebulosas: Quase não saem do lugar em relação ao player
layer_x("Camada_Nebulosas", 0 + _desvio_x * 0.98);
layer_y("Camada_Nebulosas", 0 + _desvio_y * 0.98);

// Estrelas: Abrem uma distância média
layer_x("Camada_Estrelas", 0 + _desvio_x * 0.90);
layer_y("Camada_Estrelas", 0 + _desvio_y * 0.90);

// Planetas: São os que mais se "afastam" do player quando ele corre
layer_x("Camada_Planetas", 0 + _desvio_x * 0.70);
layer_y("Camada_Planetas", 0 + _desvio_y * 0.70);

// O fundo preto acompanha o player 100% (ou fica fixo no 0,0 da sala)
layer_x("Camada_Preto", 0);
layer_y("Camada_Preto", 0);
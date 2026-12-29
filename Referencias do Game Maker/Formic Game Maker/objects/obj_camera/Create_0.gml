// --- 1. CONFIGURAÇÕES DE SISTEMA ---
gpu_set_tex_filter(false);
largura_alvo = 1920; 
altura_alvo = 1080;
surface_resize(application_surface, largura_alvo, altura_alvo);
window_set_size(largura_alvo, altura_alvo);

// --- 2. VARIÁVEIS DE ESTADO ---
game_started = false;
menu_alpha = 1;
alpha_missao = 1;
zoom_menu = 10.0;           
zoom_nivel = zoom_menu;     
estagio_transicao = "MENU"; 
timer_mensagem = 0;         
caracteres_exibidos = 0;
velocidade_digitacao = 0.15;

// --- SISTEMA DE SCREEN SHAKE ---
shake_force = 0;

// --- 2.1 MOVIMENTO ---
estagio_transicao_iniciada = false;
destino_x = 0; destino_y = 0;
origem_x = 0; origem_y = 0;

// --- 3. CONFIGURAÇÃO DA CÂMERA ---
view_enabled = true;
view_visible[0] = true;

var _cam_w = largura_alvo * zoom_nivel;
var _cam_h = altura_alvo * zoom_nivel;
// Centralização inicial absoluta na Room
var _start_x = (room_width / 2) - (_cam_w / 2);
var _start_y = (room_height / 2) - (_cam_h / 2);

camera = camera_create_view(_start_x, _start_y, _cam_w, _cam_h);
view_set_camera(0, camera);

zoom_min = 0.5; 
zoom_max = 10.0;           
is_dragging = false;
follow_player = false; 
target_look = obj_player;
// =============================================================================
// EVENTO CREATE - obj_player (VERSÃO COMPLETA E INTEGRADA)
// =============================================================================

// --- 1. ESTADOS E CONTROLE ---
estado_morte = false;
timer_morte = 0;
blur_intensidade = 0;
controle_manual  = false;
is_selected      = false;     // Define se a unidade está selecionada
mostrar_alvo     = false;     // Controla o desenho do círculo de destino
estado_voo       = "NORMAL";  // Estados: NORMAL, EVASIVO, INTERCEPTAR

// --- 2. SISTEMA DE IA E ALVOS ---
alvo_enxame           = noone; // Referência para o grupo de inimigos
distancia_engajamento = 250;   // Raio de percepção para o ataque automático
fase_dogfight         = "AFASTAR"; // Fases: AFASTAR, ATACAR, ATRAVESSAR
distancia_segura      = 750;   // Distância para manobra de retorno
timer_fuga_maxima     = 0;     // Cronômetro para evitar que a nave fique "medrosa" por muito tempo

// --- 3. FÍSICA E MOVIMENTAÇÃO BASE ---
target_x = x;
target_y = y;

vel_atual       = 0;    
aceleracao      = 0.2;  
desaceleracao   = 0.2;  
velocidade_giro = 3.5;  
dist_frenagem   = 80;   
angle_anterior  = image_angle;

// --- 4. SISTEMA DE VELOCIDADE DINÂMICA (OVERFLOW) ---
vel_max_base    = 7;    
vel_max_atual   = 7;    
vel_boost       = 22;   

// --- 5. ATRIBUTOS E SOBREVIVÊNCIA ---
hp              = 100;
pode_apanhar    = true;  // I-Frames
raio_pessoal    = 55;    // Separação entre aliados
forca_separacao = 0.5;  

// --- 6. SISTEMA DE COMBATE (TIRO) ---
can_shoot      = true;
distancia_tiro = 45;    

// --- 7. COMBO ESPECIAL (DOUBLE DASH + ESCUDO) ---
can_boost       = true;
boost_cooldown  = 180;  // 3 segundos
boost_timer     = 0;
can_dash_again  = false; // LIBERADO PELO ALARM[3] após o primeiro dash

shield_active   = false;
shield_timer    = 0;
shield_duration = 45;   // Duração de cada carga de escudo
shield_arc      = 170;  

// --- 8. GERENCIAMENTO DE ENERGIA TÁTICA ---
energia_max         = 100;
energia_atual       = 100;
energia_recuperacao = 0.4; 
custo_combo         = 40;  // Custo do primeiro dash (o segundo é "por conta da casa")

// --- 9. ESTÉTICA E FEEDBACK VISUAL ---
// 0 = Centro, quanto mais longe de 0, mais inclinada
inclina_alvo = 0; 
inclina_atual = 0; 
velocidade_inclina = 0.2; // Ajuste para ser mais rápido ou lento
image_speed         = 0;
intensidade_balanco = 0; 

// --- 10. SISTEMA DE RASTRO (PARTÍCULAS) ---
sistema_rastro = part_system_create();
tipo_rastro    = part_type_create();

part_type_shape(tipo_rastro, pt_shape_sphere);
part_type_size(tipo_rastro, 0.1, 0.2, -0.005, 0);
part_type_color2(tipo_rastro, c_white, c_aqua); 
part_type_alpha3(tipo_rastro, 0.8, 0.4, 0);
part_type_blend(tipo_rastro, true); 
part_type_life(tipo_rastro, 10, 20);
part_type_speed(tipo_rastro, 1, 2, 0, 0);

// --- 11. VARIÁVEIS GLOBAIS E PERSISTÊNCIA ---
if (!variable_global_exists("cutscene_feita")) {
    global.cutscene_feita = false;
}
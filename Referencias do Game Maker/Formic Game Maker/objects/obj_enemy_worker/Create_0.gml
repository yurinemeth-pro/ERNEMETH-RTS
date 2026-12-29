// --- ATRIBUTOS DE VIDA E COMBATE ---
hp = 2;                  // Resistência a tiros
dano_ao_player = 10;     // Valor de dano que o Player lerá ao colidir
ataques_restantes = 10;  // Quantas "mordidas" antes de sumir
pode_atacar = true;      // Controle interno para o cooldown do ataque
cooldown_ataque = 60;    // Tempo de espera entre mordidas (1 segundo)

// --- INTELIGÊNCIA DE ENXAME (ESTADOS) ---
meu_spawner = noone;    // ID do spawner que o criou
range_deteccao = 1600;   // Distância para perceber o Player
estado = "rondar";      // "rondar" (no spawner) ou "cacar" (no player)

// --- COMPORTAMENTO DE RONDA E BOTE (ATAQUE/RECUO) ---
distancia_ronda = random_range(150, 400); // Distância da órbita ao redor do player
timer_bote = irandom_range(60, 180);      // Timer para decidir quando avançar
estado_combate = "esperando";             // "esperando" (na órbita) ou "atacar" (avança)

// --- MOVIMENTO E FÍSICA ---
velocidade = 10.0;          
raio_separacao = 600;       
resistencia_caotica = random_range(0.8, 1.2);
check_timer = 15 + random(10);           // Timer para otimização da separação

// --- CAOS VISUAL (BARATA TONTA) ---
agitacao_individual = random_range(0.1, 0.5); 
timer_espasmo = irandom(60); 

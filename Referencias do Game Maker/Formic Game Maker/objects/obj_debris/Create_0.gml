// 1. SORTEIO DE DIREÇÃO E VELOCIDADE (Ocorre apenas 1 vez)
direction = random(360);      // Escolhe o rumo e mantém a linha reta
speed = random_range(4, 8);    // Velocidade do estilhaço

// 2. ROTAÇÃO DO SPRITE (Giro no próprio eixo)
rot_speed = random_range(-15, 15); 
image_angle = random(360);     // Começa em um ângulo aleatório

// 3. APARÊNCIA ALEATÓRIA
// Sorteia um tamanho diferente para cada pedaço
var _escala = random_range(0.5, 1.5);
image_xscale = _escala;
image_yscale = _escala;

// Sorteia uma cor entre tons de cinza e laranja de explosão
image_blend = choose(c_white, c_gray, c_dkgray, c_orange);

// 4. TEMPO DE VIDA
alarm[0] = irandom_range(30, 60); // Destruição via alarme entre 0.5 e 1s

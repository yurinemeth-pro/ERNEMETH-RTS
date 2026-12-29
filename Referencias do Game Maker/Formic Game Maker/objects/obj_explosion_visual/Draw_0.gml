// Aplica a transparência atual
draw_set_alpha(opacidade);

// Define o Azul que você pediu
var _cor_azul = make_color_rgb(0, 162, 255); 

// Desenha o brilho da explosão (Preenchido)
draw_set_color(_cor_azul);
draw_circle(x, y, raio, false);

// Desenha a onda de choque (Borda branca)
draw_set_color(c_white);
draw_circle(x, y, raio, true);

// Reseta o Alpha para não bugar o resto do jogo
draw_set_alpha(1);

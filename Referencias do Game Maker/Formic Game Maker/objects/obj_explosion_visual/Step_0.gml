// Faz o círculo expandir
raio += velocidade_exp;

// Faz a opacidade sumir suavemente
opacidade = lerp(opacidade, 0, 0.1);

// Se ficar quase invisível, deleta o objeto para poupar memória
if (opacidade <= 0.05) {
    instance_destroy();
}

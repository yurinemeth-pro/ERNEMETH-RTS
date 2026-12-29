// 1. Pegar o ID das camadas (pelo nome que você deu na Room)
var _lay_nebulosa = layer_get_id("Camada_Nebulosas");
var _lay_estrelas  = layer_get_id("Camada_Estrelas");

// 2. Pegar o ID do ELEMENTO de background dentro dessas camadas
var _back_nebulosa = layer_background_get_id(_lay_nebulosa);
var _back_estrelas  = layer_background_get_id(_lay_estrelas);

// 3. Definir a Opacidade (Alpha)
// Exemplo: Deixar a nebulosa mais suave (50%) e as estrelas normais
layer_background_alpha(_back_nebulosa, 0.5); 
layer_background_alpha(_back_estrelas, 0.8);

// Fator de parallax: entre a nebulosa (0.99) e a estrela (0.95)
distancia_estrelas_2 = 0.97; 

// Criamos uma lista de posições e ângulos para o mosaico
// offX e offY são os deslocamentos em relação ao centro (5000, 5000)
mosaico_dados = [
    {angle: 0,   offX: -2500, offY: -2500}, // Superior Esquerdo
    {angle: 90,  offX: 2500,  offY: -2500},  // Superior Direito
    {angle: 180, offX: -2500, offY: 2500},  // Inferior Esquerdo
    {angle: 270, offX: 2500,  offY: 2500}    // Inferior Direito
];
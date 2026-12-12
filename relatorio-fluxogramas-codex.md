# Contexto de implementação — Fluxogramas do jogo

## Fonte e escopo

Leitura do arquivo Fluxogramas.canvas, no vault Obsidian Vault. O canvas organiza a área RECURSOS em quatro blocos — ONDE COLETAR, CAPTAÇÃO DE RECURSOS, RESULTADO DA EXTRAÇÃO e RESULTADO REFINARIA — e mostra também FORMAÇÃO DE PILOTOS.

A interpretação das conexões abaixo segue o sentido do campo de origem para o de destino no JSON Canvas. O arquivo não foi alterado.

## Legenda e regras de leitura

### Cores explicitamente descritas no canvas

A legenda do bloco de recursos diz:

- Azul: material simples/necessário.
- Amarelo: material intermediário.
- Vermelho: material avançado.
- Roxo: combustível.
- Dourado: raro/melhorias.

No JSON Canvas, as cores de paleta usadas são 1 vermelho, 2 laranja/dourado, 3 amarelo, 5 azul/ciano e 6 roxo. Há também um azul customizado, #1100ff, no bloco EM TERRA. Não há uso relevante da cor verde 4.

A legenda de materiais vale para os recursos e produtos. A cor não tem um significado único em todo o canvas: o mesmo vermelho aparece como classe de material no mapa de recursos, transporte com tempo no bloco de captação e combate/retorno no fluxo de pilotos.

### Setas e cores por bloco

- CAPTAÇÃO DE RECURSOS: conforme explicação do usuário, as setas vermelhas com o rótulo Transporte representam transporte físico que leva tempo; as ligações cinzas/default representam conexões automáticas por interligação local. O rótulo Na própria TERRA marca uma rota local, sem transporte. Os caminhos laranja/dourados terminam em Disponível UTILIZAÇÃO (Sem transporte).
- ONDE COLETAR: as setas coloridas ligam um local aos materiais que existem nele. Elas não são rotas de transporte. A cor da seta repete a cor do local de origem.
- RESULTADO DA EXTRAÇÃO e RESULTADO REFINARIA: setas cinzas/default descrevem conversão ou relação entre material de entrada e produto. Não significam, por si só, transferência logística automática.
- FORMAÇÃO DE PILOTOS: o vermelho marca combate e retorno dos perdedores; o azul marca etapas de formação/avanço dos vencedores; o dourado marca a saída de pilotos utilizáveis. Essa leitura é inferida pelos rótulos das setas, não há uma legenda de cores separada neste bloco. As setas cinzas/default são conexões estruturais entre escola, G-0, alojamento e grupos de combate; não há base para classificá-las como transporte automático.

Na área ONDE COLETAR, as cores dos locais parecem indicar uma faixa de progressão ou dificuldade de acesso: azul para Terra e Lua da Terra; amarelo para Marte, Lua de Marte e planetas anões do cinturão; vermelho para luas/anéis dos planetas externos; dourado para asteroides e planetas anões distantes. Essa classificação é compatível com a legenda visual, mas o canvas não inclui uma legenda textual própria para a dificuldade dos locais. Tratar como interpretação, não como regra confirmada.

## 1. ONDE COLETAR

O bloco relaciona locais a depósitos de matéria-prima. Um local pode fornecer vários materiais e o mesmo material aparece em vários locais.

| Local | Matérias-primas ligadas no canvas |
|---|---|
| TERRA | Água, Gelo, Carbonáceos, Silicatos, Minério de Ferro, Minério de Alumínio |
| LUA (TERRA) | Gelo, Silicatos |
| MARTE | Carbonáceos, Gelo, Silicatos, Minério de Ferro |
| LUA (MARTE) | Gelo, Silicatos, Minério de Ferro, Minério de Alumínio |
| PLANETAS ANÕES (CINTURÃO DE ASTEROIDES) | Gelo, Silicatos, Minério de Ferro, Minério de Alumínio |
| LUAS (JUPITER) | Gelo, Silicatos, Carbonáceos, Minério de Alumínio, Minério de Níquel, Minério de Titânio, Minério Sulfurado |
| LUAS (SATURNO) | Gelo, Silicatos, Minério de Ferro, Minério de Alumínio, Minério de Níquel, Minério de Titânio, Minério Sulfurado |
| ANÉIS (SATURNO) | Gelo, Silicatos, Minério de Ferro, Minério de Alumínio, Minério de Níquel, Minério de Titânio, Minério Sulfurado |
| LUAS (URANO) | Gelo, Minério de Níquel, Minério de Titânio, Minério Sulfurado |
| LUAS (NETUNO) | Minério de Níquel, Minério de Titânio, Minério Sulfurado |
| ASTEROIDES | Silicatos, Minérios de Ferro, Alumínio, Níquel, Titânio, Sulfurado e MGP |
| PLANETAS ANÕES DISTANTES | Silicatos, Minérios de Níquel, Titânio, Sulfurado e MGP |

Há uma observação ligada à Terra: seria o único local com Coletadoras T1, Refinarias T1 e Mineradora T2 sem custo de construção, em quantidades limitadas. O número de estruturas gratuitas não está indicado.

## 2. CAPTAÇÃO DE RECURSOS: logística, transporte e armazenagem

O nó de entrada é “Captação de recursos / Mineração - Extração”.

### Transporte com tempo

As cinco ligações vermelhas rotuladas Transporte são:

1. Captação/extração → Refinarias ORBITAS.
2. Captação/extração → Armazenagem TERRA.
3. Captação/extração → Armazenagem ORBITAS.
4. Refinarias ORBITAS → Armazenagem TERRA.
5. Refinarias ORBITAS → Armazenagem ORBITAS.

Interpretação funcional: o material percorre uma viagem real e não fica disponível no destino no mesmo instante. O canvas ainda não define o tempo de viagem, a capacidade da carga, o veículo, o custo, a fila de transporte ou se o jogador despacha cada viagem manualmente.

### Conexões automáticas locais

- Captação/extração → Armazenagem TERRA também tem uma ligação cinza com o rótulo Na própria TERRA. Essa é a rota local que evita a viagem marcada como Transporte.
- Armazenagem TERRA ↔ Refinarias TERRA tem ligações cinzas nos dois sentidos. Uma delas diz São interligadas. Isso indica acesso automático entre esses dois pontos; não há um veículo ou viagem vermelha entre eles.

### Uso sem transporte adicional

As setas laranja/douradas levam a Disponível UTILIZAÇÃO (Sem transporte) a partir de:

- Armazenagem TERRA.
- Refinarias TERRA.
- Armazenagem ORBITAS.

Não há ligação direta de Refinarias ORBITAS para uso disponível. Pelo desenho, o estoque orbital precisa seguir para Armazenagem ORBITAS ou Armazenagem TERRA para chegar à saída indicada.

## 3. RESULTADO DA EXTRAÇÃO

### Conversão de matérias-primas em materiais

- Água → Hidrogênio e Oxigênio.
- Gelo → Água, que então pode gerar Hidrogênio e Oxigênio.
- Carbonáceos → Matéria Orgânica e Carbono.
- Silicatos → Oxigênio e Matéria Mineral.
- Matéria Mineral → Silício.
- Minério de Ferro → Ferro.
- Minério de Alumínio → Alumínio.
- Minério de Níquel → Níquel.
- Minério de Titânio → Titânio.
- Minério Sulfurado → Enxofre.
- Minério MGP → Platina, Paládio, Irídio, Ródio, Rutênio e Ósmio.

MGP não é expandido no canvas; manter a sigla até o autor confirmar o nome completo.

### Grupos por nível em extração e refinaria

Os contornos coloridos agrupam visualmente os recursos e produtos associados a cada nível. Essa leitura vem do que cada grupo envolve no canvas; o contorno não é uma seta nem uma transferência. A lista abaixo registra o agrupamento visual como regra provável de elegibilidade/produção, mas convém confirmar se cada estrutura realmente só pode atuar sobre esses itens.

| Nível | Grupo de extração: matérias-primas visualmente dentro do grupo | Grupo de refinaria: produtos visualmente dentro do grupo |
|---|---|---|
| T1 | Coletadora: Água, Gelo, Carbonáceos, Silicatos | Hidrogênio, Oxigênio, Matéria Orgânica, Carbono, Matéria Mineral, Silício |
| T2 | Mineradora: Minério de Ferro, Minério de Alumínio | Ferro, Alumínio |
| T3 | Mineradora: Minério de Níquel, Minério de Titânio, Minério Sulfurado | Níquel, Titânio, Enxofre |
| T4 | Mineradora: Minério MGP | Platina, Paládio, Irídio, Ródio, Rutênio, Ósmio |

As cores dos grupos são azul, amarelo, vermelho e dourado para T1–T4, respectivamente, sugerindo progressão por nível. A associação dos materiais aos grupos é visível, mas o canvas não declara se há exceções, desbloqueios cruzados ou requisitos adicionais.

## 4. RESULTADO REFINARIA E receitas/custos anotados

Os cartões de estrutura distinguem custo único de construção de custo de uso. As quantidades por receita ou intervalo não aparecem.

| Estrutura | Custo único de construção | Custo de uso ou combustível anotado |
|---|---|---|
| Coletadora T1 | Matéria Mineral | Custo de uso: Água + Oxigênio + Matéria Orgânica |
| Mineradora T2 | Matéria Mineral + Silício | Custo de uso: Água + Oxigênio + Matéria Orgânica |
| Mineradora T3 | Carbono + Matéria Mineral + Silício + Ferro + Alumínio | Custo de uso: Água + Oxigênio + Matéria Orgânica + Hidrogênio |
| Mineradora T4 | Hidrogênio + Oxigênio + Enxofre + Silício + Ferro + Alumínio + Níquel + Titânio | Custo de uso: Água + Oxigênio + Matéria Orgânica + Hidrogênio + Enxofre |
| Refinaria T1 | Matéria Mineral | Combustível: Água + Oxigênio + Matéria Orgânica |
| Refinaria T2 | Matéria Mineral + Silício | Combustível: Água + Oxigênio + Matéria Orgânica + Carbonáceos |
| Refinaria T3 | Carbono + Matéria Mineral + Silício + Ferro + Alumínio | Combustível: Água + Oxigênio + Matéria Orgânica + Hidrogênio |
| Refinaria T4 | Hidrogênio + Silício + Ferro + Alumínio + Níquel + Titânio | Combustível: Água + Oxigênio + Matéria Orgânica + Hidrogênio + Enxofre |

“Combustível” aparece como lista de ingredientes, mas o canvas não define se representa custo de operação, fórmula de produção ou insumo por ciclo. Confirmar antes de traduzir isso para uma receita consumida pelo jogo.

## 5. FORMAÇÃO DE PILOTOS

### Sequência de turmas

1. TERRA → Escola Primária de Cadetes, com cadência “cada X min”.
2. Escola Primária → Incubadora Orbital, Ala BETA, Escola Secundária de Soldados T2. A seta diz que após X minutos forma 24 cadetes.
3. Ala BETA → Treinamento G-0 com 2 losangos neutros → alojamento de Soldados T2. Após X minutos, forma 24 Soldados T2.
4. Os alojamentos distribuem 24 soldados em dois grupos de 12 Soldados + 2 Losangos. As duas equipes entram em Combate.
   - 12 perdedores voltam à Escola Secundária T2.
   - 12 vencedores avançam para a Escola de Soldados T3, Ala DELTA.
5. Ala DELTA → Treinamento G-0 com 3 losangos neutros → alojamento de Soldados T3. Após X minutos, forma 20 Soldados T3.
6. Os alojamentos distribuem 20 soldados em dois grupos de 10 Soldados + 4 Losangos. As duas equipes entram em Combate.
   - 10 perdedores voltam à Escola T3.
   - 10 vencedores avançam para a Escola de Pilotos T4, Ala ALPHA.
7. Ala ALPHA → Treinamento G-0 com 6 losangos neutros → alojamento de Pilotos T4. Após X minutos, forma 10 Pilotos T4.
8. O combate final usa dois grupos escritos como 5 Soldados + 5 Losangos.
   - 5 perdedores voltam à Escola de Pilotos T4.
   - 5 vencedores tornam-se Pilotos Utilizáveis.

**Cuidado com os grupos vermelhos:** há contornos intitulados “NA ESFERA DE COMBATE” envolvendo cartões de treinamento G-0 nas etapas T2, T3 e T4. O rótulo do contorno conflita com o conteúdo: G-0 aparece no caminho entre escola e alojamento, sem seta de vitória/derrota ou indicação de combate. Interpretar os combates pelos cartões “Combate” e pelas setas de equipes/perdedores/vencedores; não interpretar o G-0 como combate. Vale renomear ou reposicionar esses contornos no canvas para eliminar a ambiguidade.

### Cores nesse fluxo

- Azul: etapas cronometradas de formação e avanços dos vencedores para a próxima escola.
- Vermelho: entradas de combate e ciclo de retorno dos perdedores.
- Dourado: saída de pilotos utilizáveis.
- Cinza/default: ligações entre escola, treinamento, alojamento e equipes, sem uma instrução de transporte ou duração.

Essa leitura decorre do texto nas setas e dos destinos; não assumir que “azul”, “vermelho” ou “cinza” têm o mesmo significado do bloco de logística.

## O que está definido e o que falta definir

### Definido no arquivo ou pelo autor

- A direção origem → destino das setas.
- A legenda de categorias de materiais.
- No bloco de captação, vermelho Transporte significa viagem com espera; cinza significa conexão local automática.
- As rotas locais Terra e as três saídas “Sem transporte”.
- Os locais e as matérias-primas listadas acima.
- As relações de transformação de matéria-prima em produto.
- Custos de construção de estruturas e listas de custo de uso/combustível.
- Turmas, tamanhos de equipes, losangos de treinamento e retornos dos perdedores.
- Agrupamentos visuais dos materiais por nível de extração e dos produtos por nível de refinaria (a confirmar como restrição efetiva de elegibilidade).
- A Terra tem algumas estruturas iniciais gratuitas e limitadas.

### Decisões abertas para balanceamento ou confirmação

1. Tempos X separados para cada ciclo de cadetes, Soldados T2, Soldados T3 e Pilotos T4; a cadência “cada X min” da Escola Primária também precisa de valor.
2. Tempo de viagem de cada rota vermelha, capacidade por viagem, número de transportes, custo e regra de despacho/fila.
3. Taxa de coleta por estrutura e nível, quantidade de cada depósito, exaustão/regeneração e se locais têm abundância diferente.
4. Quantidade de entrada e saída de cada receita, tempo de refinamento, desperdício/byproducts e capacidade da refinaria.
5. Se “custo de uso” é por minuto, por ciclo, por unidade produzida ou enquanto a estrutura está ativa.
6. Como a lista “Combustível” da refinaria é usada: receita, manutenção ou ambos.
7. Capacidade de armazenamento em órbita e na Terra; política quando depósito/armazenamento está cheio.
8. Quantidade exata de estruturas iniciais gratuitas na Terra.
9. Se a cor dos locais representa dificuldade, distância ou progressão; a legenda escrita explica categorias de material, não classes de local.
10. Quantos cadetes entram em cada ciclo e como funciona a fila/reentrada de perdedores.
11. A Ala DELTA recebe 12 vencedores T2, mas sua etapa forma 20 Soldados T3. Se cada escola trabalha com lotes isolados, faltam 8 entradas; se são ciclos contínuos, indicar que o 20 representa produção de outro lote/fluxo.
12. O combate final recebe “Soldados” T4, embora o alojamento e o treino produzam Pilotos T4. Confirmar se a equipe deveria dizer 5 Pilotos T4 + 5 Losangos.
13. O que são os Losangos, se são unidades, recursos ou apoio, se são consumidos no treinamento/combate e se os 2/3/6 losangos neutros de G-0 têm relação com os 2/4/5 por equipe de combate.
14. Critério de vitória, perdas, saúde/recuperação e tempo de cada combate.
15. Carbonáceos aparece no combustível da Refinaria T2, mas não nos cartões T3/T4; o T3 troca esse insumo por Hidrogênio. Confirmar se é uma receita intencional ou uma progressão que deve acumular insumos.

## Recomendações de logística e modelagem

- Tratar as cores como apresentação, não como regra executável. Usar tipos explícitos de conexão: origem de depósito, transformação, ligação automática local, transporte com viagem, produção após duração, combate, avanço de vencedor e retorno de perdedor.
- Separar “precisa de viagem” de “quem despacha a viagem”. O canvas confirma espera no transporte vermelho; a escolha entre despacho manual e fila automática ainda está aberta.
- Para as ligações cinzas de Terra, definir transferência local instantânea ou automática com atraso de processamento. Mesmo automática, ela ainda deve respeitar capacidade de estoque/refinaria se o jogo usar estoques limitados.
- Manter coleta contínua e transporte em lotes pode criar uma escolha logística clara: extração acumula no local, naves levam cargas com capacidade finita, refinarias processam por ciclo. Explicitar o buffer do local e o que acontece quando enche.
- Configurar recursos em dados: fontes, classe, taxa de extração, estoque/capacidade, receita de refinaria, duração e custo. Configurar viagens separadamente com origem, destino, velocidade/tempo, capacidade, custo, fila e automação.
- Configurar treinamento com duração por nível, tamanho de lote, custo de G-0, equipes, regra do combate e destino de vencedores/perdedores. Não usar um único X global para tudo.
- Calibrar a economia pela vazão mínima da cadeia: extração, transporte, armazenamento e refinaria. O gargalo deve ser intencional; por exemplo, aumentar coleta sem capacidade de transporte deve gerar estoque local, não recursos instantâneos na base.
- Antes de escolher tempos absolutos, definir uma meta de ritmo de jogo, como tempo até a primeira equipe T2, até o primeiro piloto utilizável e tempo de recuperação após uma derrota. Depois ajustar X, taxa de recursos e viagens para atingir essa meta.
- Para legibilidade futura, manter legenda própria em cada bloco e adicionar rótulos textuais às relações sem cor. Isso evita que “cinza automático” da captação seja interpretado como regra nos mapas de transformação ou no fluxo de treinamento.

## Contrato mínimo sugerido para implementação

Cada ligação de jogo deve carregar semântica explícita, independente de sua cor de Canvas:

- Tipo: local automático, viagem, fonte/depósito, transformação, formação cronometrada, entrada de combate, avanço ou retorno.
- Origem e destino.
- Duração, se houver.
- Quantidade/capacidade, se houver.
- Insumos consumidos e saídas produzidas, se houver.
- Regra de despacho/automação ou regra de vitória/derrota, quando aplicável.

O modelo de jogo deve preservar as relações acima, deixando os valores ainda indefinidos configuráveis e marcados como pendentes. Não preencher X, taxas ou capacidades por adivinhação.


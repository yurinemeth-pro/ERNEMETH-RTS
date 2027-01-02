---
projeto: ERNEMETH-RTS
tipo: diario-de-bordo
ultima_atualizacao: 2026-12-12
engine: Unity 6 (2D Core template, com elementos 3D/2.5D)
repositorio: GitHub público, GPL-3.0, Git LFS ativo
---

> **Contexto histórico (revisado em 2026-12-10):** este diário preserva o estado e as decisões anotados em 06/08/2026. Para o estado técnico verificado, consulte [`PROJECT_AUDIT.md`](PROJECT_AUDIT.md); para o design e os planos atuais, consulte os documentos de `Docs/`. TODOs e afirmações de implementação abaixo podem estar desatualizados e devem ser conferidos no projeto antes de orientar mudanças.

# ERNEMETH-RTS — Diário de Bordo

> Este arquivo deve ser mantido em `Docs/DEVLOG.md` na raiz do repositório (fora de `Assets`), e commitado junto com o código a cada sessão de progresso relevante. Serve para qualquer pessoa (ou IA) entender o estado atual do projeto sem precisar reconstruir o histórico da conversa.

## Como usar este arquivo
- Novas entradas vão no topo da seção "Histórico de sessões", mais recentes primeiro.
- A seção "Estado atual do sistema" deve ser **reescrita** (não acumulada) a cada atualização grande, pra sempre refletir a realidade presente, não o histórico.
- Bugs resolvidos e decisões de arquitetura ficam registrados permanentemente na seção própria, mesmo depois de o código evoluir — é conhecimento institucional, não muda mesmo se o código mudar de novo depois.

---

## Estado atual do sistema (visão geral, sempre atualizada)

### Mapa e modos

- MainMenu é a entrada normal. Um menu em estilo console orbital oferece Story, Sandbox, os dois testes de inimigos e saída. Story e Sandbox abrem SolarSystem.
- SolarSystem contém corpos celestes baseados em CelestialBodyData/OrbitingBodyData/StarData e nas configurações compartilhadas de escala. A simulação calcula órbitas simplificadas e desenha corpos, órbitas e destaques.
- CameraZoom controla mapa, foco, quadrantes, transições e acompanhamento temporário da nave tática. Um segundo clique no quadrante não acrescenta zoom. O foco esmaece a órbita do corpo e mantém uma vinheta fina encaixada ao redor do planeta. As linhas de divisão usam a contagem configurada e são desenhadas à frente da esfera.
- GameClock mantém a data, pausa, direção e velocidade da simulação. Os valores de velocidade serializados ainda precisam ser reconciliados com o limite declarado pela API.

### Prólogo e combate local

- Em Story, StoryIntroController mostra cartões progressivos e avança com Espaço/Enter. O voo de 20 segundos sincroniza o relógio orbital com as datas de lançamento e sobrevoo da Voyager 2; usa os períodos e ângulos já configurados no projeto, sem ephemeris JPL ou solver gravitacional. Cada trecho passa fora do centro do planeta. A vista geral permanece parada durante a travessia, a rota não fica desenhada, e uma cauda de 3 px se dissipa em 0,72 s. Após o cartão de perda de sinal desconhecida, a câmera faz um movimento linear de 8 s até Netuno.
- Um setor aleatório de Netuno voltado para a Terra é marcado com três pips pequenos que piscam quando Netuno está focado. Eles se apagam durante a seleção do setor correto. Não existe mais o grande retículo azul no alvo. A interface identifica o número do setor; selecionar outro setor apenas mostra uma mensagem e não inicia a missão.
- Depois de selecionar o setor indicado, NeptuneMissionController cria o encontro. Três grupos de destroços e zonas de captura ficam entre a nave do jogador e a rainha, que aparece a 4,2 alturas locais de arena da nave. A produção de inimigos começa quando o jogador se aproxima de uma zona; a câmera identifica os destroços, mostra a rainha e o enxame antes de devolver o controle.
- A vista tática e os tamanhos usam proporções provisórias derivadas do diâmetro visual de Netuno; a escala e as distâncias globais permanecem iguais.
- Durante o encontro, o relógio estratégico é pausado e a batalha continua usando o tempo normal do Unity.
- PlayerShipController usa os cinco frames importados de `spr_player`, controla a nave por heading e mantém o rastro que afina e desaparece. A aceleração/rotação seguem o ramo manual GameMaker (0,2 por quadro, 3,5° por quadro a 60 Hz), com teto Unity de 0,22 altura da arena/s. EnemyUnit mantém movimento errático com aceleração contínua e arrasto, com teto padrão 0,18 altura da arena/s; a mudança de direção não substitui a velocidade de uma vez.
- QueenSpawner cria três unidades por onda, com intervalo de seis segundos e limite de 21 ativas. Cada kamikaze morre após dois contatos e causa cinco pontos de dano por contato. A rainha e as unidades mantêm escala no mundo; não crescem para compensar o zoom.
- A arte do trabalhador GameMaker é compartilhada: sprite a partir de 18 pixels projetados e pontos individuais no zoom médio. O trabalhador usa multiplicador visual 2× sobre diâmetro de colisão de 0,008 da arena; a rainha usa base de 0,072 da arena e multiplicador 4×. Player, hitbox, trabalhador e rainha podem ser ajustados no bloco `Mission Tuning` do componente `StoryIntroController` na cena SolarSystem. O sprite não aumenta a hitbox.
- VoyagerRecoveryObjective distribui três zonas de tamanhos diferentes entre os grupos de destroços. O tempo dentro de qualquer zona acumula para ler os dados da caixa-preta em 24 segundos e montar a cápsula em mais 4,5 segundos; sair pausa o progresso. E lança a cápsula a partir da nave na direção da Terra; R inicia a retirada depois do lançamento, concluída além de 1,8 altura local da arena em relação ao campo.

### Desenvolvimento, arte e verificação

- EnemyMovement_Test é o ensaio menor de perseguição e dano; SampleScene guarda o cenário de estresse com 30.000 unidades. O cenário grande ainda precisa de medição.
- Scout, trabalhador e rainha usam sprites do GameMaker; o sprite do jogador reaproveita os cinco frames originais. A vista distante usa pontos com as cores principais dos planetas. A HUD de telemetria e os indicadores de setas seguem as referências de painel fornecidas em 2026-12-12.
- O estado descrito acima foi atualizado estaticamente no código e na cena `SolarSystem`. Unity Editor, compilação, build, importação e Play Mode não foram usados nesta atualização; a apresentação e a fluidez precisam de conferência runtime. O estado histórico e os limites da auditoria original continuam em [Project Audit](PROJECT_AUDIT.md).

---
## Decisões de arquitetura (permanentes, não mudam com o código)

1. **GPL-3.0**, repositório único público, Git LFS desde o commit inicial.
2. **Sol é âncora fixa e eterna do sistema de coordenadas** (`0,0,0`), nunca orbita nada — mesmo em fases interestelares futuras, não será perceptível o Sol orbitando o centro galáctico, então essa simplificação é permanente, não temporária.
3. **Escala dupla**: distância orbital comprimida por um fator ajustável (`unitsPerAU`, no `SolarSystemSettings`), tamanho visual dos planetas (`visualDiameter`) é **independente** da distância — decisão consciente de não usar escala real 1:1. Existe também um modo de escala **realista** opcional (`useRealisticScale` + `realDiameterAU` por corpo) pra comparação científica ("Hard Mode" cogitado como feature futura).
4. **Hierarquia orbital por parentesco explícito de `Transform`** (`orbitCenter`), não por física real simulada — cada corpo orbita exatamente **um** "pai gravitacional" (Sol para planetas, planeta para luas), nunca N corpos ao mesmo tempo. É uma simplificação real (patched conics), não gambiarra.
5. **Visão sempre top-down**: câmera olha ao longo do eixo Z, perpendicular ao plano orbital. Isso implica que, ignorando inclinação axial (decisão deliberada, adiada — ver Urano abaixo), estamos sempre vendo o **polo** de cada corpo. Texturas equirretangulares reais (fonte: solarsystemscope.com/textures, CC-BY 4.0) encaixam direto nisso porque já têm dados reais de polo.
6. **Tempo tem três controles independentes**: pausa, direção (frente/trás), intensidade (1x–100x) — não devem ser misturados num único valor.
7. **Anéis e cinturão de asteroides como decoração visual foram DESCARTADOS** (versão antiga com `RingData`/`AsteroidBeltData`/`PlanetRings`/`AsteroidBelt` existiu brevemente e foi abandonada). O cinturão de asteroides será refeito como **sistema de gameplay real** — fonte principal de recursos coletáveis pelo jogador, funcionando como barreira física em campos de batalha. Ainda não implementado nessa nova concepção.
8. **Batalhas rodam em tempo normal** (não aceleração de time warp) — o time warp de 1x–100x é exclusivo do módulo de navegação/lançamento no Sistema Solar.

---

## Bugs resolvidos (registro permanente — não repetir estas causas)

| Sintoma | Causa raiz | Lição |
|---|---|---|
| `Can't add script behaviour X, needs to derive from MonoBehaviour` | Nome do arquivo `.cs` diferente do nome da classe declarada dentro dele | SEMPRE conferir que nome do arquivo = nome da classe, exatamente |
| Objetos configurados durante o Play somem ao parar | Unity descarta mudanças na Hierarchy feitas durante o Play Mode | Configurar sempre em modo Edit, nunca durante Play |
| Zoom não funcionava, erro de Input System | Projeto configurado pro novo Input System, script usava API antiga (`Input.GetAxis`) | Project Settings → Player → Active Input Handling → **Both** |
| Curva rosácea / movimento "bolinha de gude" em tentativas de movimento errático (enxame) | Combinações de força+atrito mal calibradas geram osciladores harmônicos acidentais; suavização (Lerp/Perlin) é o oposto de "errático" | Pra movimento tipo formiga: decisão de direção sobrescrita em intervalos IRREGULARES, não força acumulada suavizada |
| Planetas viravam "rosquinha"/anel grosso | `LineRenderer.startWidth/endWidth` é multiplicado pela `transform.localScale` do objeto onde está — mesmo objeto tinha escala grande (diâmetro do planeta) | Linha de órbita deve viver em objeto **separado**, sem herdar escala do planeta |
| Tudo "pixelado/8-bit" no Editor | Não era bug: o controle **Scale** da aba Game do Editor estava em zoom (ex: 3.4x) | Resetar Scale pra 1x — não afeta build final |
| Zoom da câmera "travava" mesmo com valores enormes | Zoom implementado de forma LINEAR não escala bem quando a cena tem 300x+ de diferença de escala (perto de planeta vs sistema inteiro) | Zoom deve ser MULTIPLICATIVO/exponencial |
| Textura do planeta duplicada (2 Américas) | Erro de compilação (`daysElapsed` usado antes de declarado) fazia o Unity rodar a última versão compilada com sucesso, não o código atual — parecia bug de UV mas era código não atualizado | Sempre conferir o Console por erros ANTES de investigar sintomas visuais complexos |
| Planeta com Orbital Period Days = 0 quebrava tudo (NaN se espalhando) | Divisão por zero em float não trava, gera `Infinity`→`NaN`, que se propaga por qualquer cálculo que toque a posição do objeto (câmera seguindo, raycast medindo distância, etc) | Proteger toda divisão por período/tempo com checagem `> 0f`; resolvido definitivamente restruturando `StarData` pra nunca ter esse campo |
| Reparentar objetos (`SetParent`) causou escala/posição bugada em cascata (Júpiter gigante, tudo desalinhado) | Reparentar herda automaticamente escala/rotação do pai no Unity — planetas viraram "filhos" acidentais do Sol | Linhas de órbita nunca devem ter parentesco; recalcular posição em coordenadas de mundo manualmente todo frame é mais seguro |
| Órbita da Lua "brilhava" mesmo com mouse longe dela, perto do Sol | Checagem de distância até a órbita usava a origem do mundo (0,0,0) fixa, mas a Lua orbita a Terra, não a origem | Sempre medir distância a partir do `OrbitCenterPosition` real daquele corpo específico, nunca assumir origem fixa |
| Fundo de estrelas mostrava borda visível em planetas distantes (Netuno saía pra fora do campo) | Tamanho do campo calculado uma única vez no `Start()`, não recalculado depois — erro proporcional ficava mais visível em zooms extremos | Cobertura de fundo infinito deve ser recalculada TODO frame a partir do zoom/aspect atuais, nunca um valor fixo assumido uma vez |
| `CS0101`/`CS0111` (classe/método duplicado) | Arquivo `.cs` colado por cima do conteúdo antigo sem apagar o anterior primeiro, ou arquivo duplicado sobrando em outra pasta do projeto | Usar a busca do painel Project pra achar TODOS os arquivos com aquele nome antes de assumir que só existe um |

---

## Pendências / próximos passos conhecidos

- [ ] Validar em Play Mode o menu, o prólogo lento, a legibilidade das proporções, o ritmo de produção da rainha, a coleta dos dados, as cápsulas e a retirada.
- [ ] Ajustar equilíbrio entre tempo de captura, dano por contato, dash e pressão do enxame após observar a primeira missão em Unity.
- [ ] Medir o cenário de estresse de 30.000 unidades e registrar hardware, frame time e memória.
- [ ] Definir o modelo global de escala e navegação antes de estender as proporções táticas de Netuno a outros corpos.
- [ ] Expandir os controles da referência GameMaker com armas, escudo/energia, ordens pelo mouse e outros tipos de inimigo.
- [ ] Adicionar luas e definir suas referências visuais conforme entrarem nas missões.
- [ ] Resolver a inclinação axial de Urano e planejar floating origin antes de implementar zoom de superfície.

---
### Ajustes guiados pelo vídeo e pela transcrição (2026-12-11)
- Combinados os quadros do vídeo com a transcrição: cartões de história avançam somente depois da leitura; a rota visual da Voyager é curva e a câmera a segue por trás, chegando depois da sonda; a linha da rota some antes do sinal corrompido.
- A escala de naves, rainha, marcadores e destroços permanece no mundo. O enxame simplifica de sprite para pontos e depois para uma marca agregada, com fade/desaparecimento; o marcador do setor some no zoom do sistema.
- A recuperação agora apresenta três zonas ao longo dos destroços, com progresso único compartilhado. A cápsula parte da nave do jogador. Permanecem as ondas da rainha, o dano por contato e morte do kamikaze após dois contatos.
- Órbita do planeta focado esmaece; divisores de setor afunilam e usam a cor de destaque do próprio planeta.
- Atualizados Game Design, Architecture, Decisions, Art Guide, Performance e Roadmap para refletir o protótipo. Revisão estática apenas: Unity Editor, compilação, build e Play Mode não foram usados.

---
## Histórico de sessões

### Rota da Voyager, controle e HUD de movimento (2026-12-12)
- O vídeo fornecido mostra uma animação de trajetória da Voyager, não a movimentação do protótipo GameMaker; o movimento foi comparado aos GML de `obj_player` e `obj_enemy_worker`.
- A trajetória agora usa eventos datados e posições calculadas com os períodos orbitais existentes. Uma cauda TrailRenderer de 3 px substitui a linha permanente; a câmera espera a chegada e depois aproxima de Netuno em linha linear.
- A introdução mostra telemetria separada da narrativa e informa apenas que o contato foi perdido, sem declarar a destruição da Voyager. O HUD tático acende as teclas de movimento enquanto pressionadas.
- A nave usa os cinco frames de `spr_player`; movimento inimigo usa aceleração e arrasto contínuos. As proporções da nave, da hitbox inimiga, do sprite inimigo e da rainha estão expostas em `StoryIntroController.MissionTuning` no Inspector.
- Corrigida a largura das divisões de quadrante para manter pixels constantes e colocá-las à frente das esferas. Adicionados marcadores pequenos com as cores-base dos planetas distantes; o realce continua reservado a foco e interação.
- Preservados os valores de escala e duração ajustados pelo usuário. As bordas dos quadrantes agora ficam fora da silhueta do planeta; os pips de destroços ficam no plano da câmera e o marcador da Voyager some ao chegar. O sprite 768×768 da rainha passa a ser importado sem redução/compressão. O modo ponto inimigo tem diâmetro constante em pixels e limite de troca editável; o movimento não foi alterado.
- A compilação C# com o Roslyn fornecido pelo Unity concluiu sem erros; restaram apenas avisos de APIs obsoletas. Play Mode não foi executado.
- Corrigidos três erros de compilação em `OrbitalBody.cs`; o Unity 6.5 confirmou compilação de scripts bem-sucedida. O Play Mode e o build do jogo não foram executados. As posições históricas continuam aproximadas porque os ângulos de início existentes não são efemérides históricas.

### Ajuste da primeira missão e referência dos fluxogramas (2026-12-10)
- Reduzidas as velocidades do jogador e dos inimigos; o jogador conserva vantagem de velocidade, o freio e o atrito são leves, e as silhuetas de scout e inimigos foram reduzidas mantendo a proporção aproximada.
- A rainha usa a arte original `spr_new_queen` maior e mais distante; os inimigos usam o `spr_enemy_worker` compartilhado perto da câmera e pontos pequenos no zoom afastado. As imagens ficam em Resources e são referenciadas sem cópia por unidade.
- O início de Story cria um marcador para um setor aleatório de Netuno. O prólogo deixa a Voyager alcançar Netuno antes da câmera, que começa a segui-la após uma pausa; a trajetória continua sendo uma aproximação visual e não calcula assistência gravitacional.
- A zona dos destroços ativa a revelação da rainha. O objetivo único é ler os dados da caixa-preta, permanecer 4,5 segundos para montar a cápsula, lançá-la com E e então poder retirar-se com R. A tela confirma hostilidade no primeiro dano.
- O relatório do Fluxogramas foi resumido em Game Design. Extração, refinarias, transportes e formação de pilotos seguem como desenho; tempos X, capacidades, receitas quantitativas e inconsistências permanecem pendentes.
- Revisão estática dos arquivos. O Unity Editor, compilação, build e Play Mode não foram usados nesta atualização.

### Enxame e recuperação da Voyager (2026-12-10)
- Reduzida a escala da nave do jogador e das unidades inimigas; a rainha mantém uma silhueta maior e visível.
- QueenSpawner libera grupos de três inimigos a cada quatro segundos, com limite de 15 ativos. A pressão persiste porque a rainha continua repondo unidades; cada inimigo kamikaze morre após dois contatos.
- Adicionados os destroços da Voyager, um raio de captura, coleta gradual de dados, envio de cápsulas para a direção da Terra, leitura opcional da caixa-preta e decisão de retirada.
- O prólogo passa a levar 20 segundos até Netuno, mantém o sinal por 10 segundos e revela os textos em cadência mais calma. O menu e as legendas foram redesenhados com base no portfólio HTML fornecido.
- Revisão estática; compilação e Play Mode não foram executados nesta sessão.

### Primeiro combate em Netuno (2026-12-10)
- A câmera da rota da Voyager começa a aproximação desde o início, com cadência relativa constante até Netuno; removidas a espera até 55% da rota e a aceleração concentrada no final.
- A sonda usa um marcador menor, uma rota discreta e uma cauda fina de cometa que desaparece.
- Selecionar um quadrante de Netuno depois do prólogo abre uma área tática local, sem alterar as distâncias orbitais globais.
- A nave do jogador é um triângulo branco: W/Seta para cima impulsiona, A/D ou setas laterais giram, S/Seta para baixo freia e Espaço dá uma arrancada. O rastro de propulsão é estreito e esmaecido.
- A primeira investida cria três inimigos laranja-avermelhados. Eles rondam o ninho fora do alcance de detecção, avançam de modo errático ao perceber o jogador, causam dano ao contato e morrem depois de dois contatos separados.
- O tamanho da vista tática e das naves é uma proporção provisória do diâmetro visual de Netuno. A escala geral do mapa não mudou.
- Revisão estática do código; compilação e Play Mode no Unity não foram executados nesta sessão. Permanecem pendentes o teste com 30.000 unidades, a investigação do objeto, a recuperação dos dados da Voyager e as cápsulas de retorno.


### Sessão atual (06/08/2026)
- Sol: emissão HDR pulsante (`StarGlow`) + raios de luz irregulares e animados (`SunRays`), Bloom configurado via Global Volume no URP.
- Corrigido: seleção/hover agora ignora apenas o corpo travado no momento (`lockedBody`), permitindo interagir com outros astros mesmo travado num planeta.
- Corrigido definitivamente o bug de borda visível no fundo de estrelas (cobertura recalculada todo frame, não mais um valor fixo).
- Adicionado: controle de tempo via UI (Canvas + botões Pause/Rewind/Forward + slider 1x-100x), `GameClock` reestruturado com `isPaused`/`direction`/`timeScale` independentes.
- Decisão: anéis e cinturão de asteroides como decoração visual foram descartados; cinturão será refeito como sistema de gameplay (recursos + barreira de batalha).
- Iniciando: sistema de quadrantes clicáveis ao redor de planetas/luas.
- Criado este diário de bordo, para commitar no repositório e manter atualizado dali em diante.

### Sessões anteriores (resumidas — ver DEVLOG anterior gerado em 2026-08-03 pra detalhe linha-a-linha)
- Setup inicial do repositório GitHub + Git LFS + Unity.
- Protótipo de enxame inimigo (35-40 mil unidades, movimento errático tipo formiga).
- Sistema Solar fundacional: `GameClock`, `PlanetData`→ reestruturado em `CelestialBodyData`/`OrbitingBodyData`/`StarData`, órbitas circulares simplificadas, câmera de zoom com pan/hover/clique/foco.
- Esferas proceduralmente geradas (UV sphere própria) com resolução ajustável por planeta, texturizadas com mapas equirretangulares reais.
- Linha de órbita normal + linha de destaque + círculo marcador preenchido sobre o planeta selecionado, com fade suave.

### Implementação atual (2026-12-10)
- Menu: o botão de Créditos virou um seletor entre os testes `EnemyMovement_Test` e `SampleScene`, ambos no Build Settings. Esc retorna de cada teste ao menu.
- Teste de inimigos: 3.000 unidades perseguem uma nave-alvo, causam dano e exibem a integridade da nave. O teste de 30.000 continua como cenário de estresse.
- Sistema Solar: cliques repetidos em quadrantes não aplicam zoom adicional.
- História: prólogo provisório abre no sistema inteiro, anima a rota da Voyager até Netuno enquanto aproxima a câmera, mostra um sinal degradado e aguarda Espaço/Enter no objetivo da primeira missão. Controles reais da nave e recuperação de dados ainda faltam.
- Pendente: validar em Play Mode o teste de escala com 30.000 unidades, revisar a apresentação visual das unidades e implementar cápsulas de dados e artes finais da primeira fase.

### Referências de arte e correção do teste inimigo (2026-12-10)
- Registrada a direção visual provisória do `index.html` (fundo `#05070a`, texto `#d7e6e2`, acento menta `#6de3c9`, azul `#7db3e8`, tipografia monoespaçada) e a arte do GameMaker como referência de gameplay da primeira fase.
- Os overlays temporários do seletor de testes, do alvo de combate e do retorno ao menu agora usam esses tokens visuais.
- O teste inimigo cria unidades em lotes de 100 por frame e configura o alvo de ataque imediatamente após instanciar cada unidade. Isso evita concentrar as 3.000 instanciações num único frame e remove a dependência da ordem de `Start()`.
- A primeira tentativa em Play Mode revelou uma referência órfã na lista `SceneRoots` de `EnemyMovement_Test.unity` (`fileID 1076813741`), que impedia abrir o teste. Removida a raiz sem objeto correspondente.
- Ao repetir o fluxo, o clique da janela IMGUI também atingia os botões UGUI do menu por baixo e abria o Modo História. O seletor agora desativa a interação do Canvas Group do menu enquanto permanece aberto.
- Validação no Unity 6000.5.3f1: compilação sem erros; `EnemyMovement_Test` abriu pelo menu, a nave-alvo recebeu dano até ser destruída e Esc retornou ao menu. Console sem erros no teste; os avisos de Input Manager, APIs obsoletas e dynamic batching continuam sendo avisos de depreciação.

### Unity play-test corrections (2026-12-11)
- Reviewed the supplied Unity recording and compared the worker and player Step/Draw events in the GameMaker prototype. The GameMaker worker makes irregular direction and speed changes; the human ship moves predictably while translating. Unity keeps the erratic steering on enemies, removes the contact-triggered retreat burst, and leaves player movement stable.
- Moved camera follow to `LateUpdate`, and ordered starfield parallax after the camera to avoid one-frame background lag. Removed the contact damage position nudge, reduced passive and manual braking, widened the player propulsion tail, and preserved its time-based fade.
- Replaced the Voyager's alternating semicircle route with continuous off-center flybys, safe clearance around planets, a softened gravity-like direction bias, uniform-distance path samples, and an arrival point beside Neptune. Thickened the trail and stopped emission at arrival so it dissipates. This remains cinematic, not a physical orbit solver.
- `CameraZoom` now draws all configured radial quadrant boundaries without a filled sector. The Moon asset defines three; Neptune uses `CelestialBodyData`'s six-quadrant default. The focused orbit remains suppressed through the transition into the Neptune encounter.
- Added small, slowly blinking debris signals that fade when encounter control starts; the three capture outlines pulse and remain dark for part of the cycle. Sized the Neptune target reticle to meet the planet's visible edge.
- Enlarged the queen art about 20× and worker art about 10× relative to the previous tactical values, while retaining the worker's earlier logical contact diameter. Removed the overlapping queen core/group marker, spread spawns around the queen's forward flank, raised enemy pursuit speed from 0.18 to 0.26 arena heights per second, and kept individual dots visible down to 0.12 projected pixels.
- Updated the current design, architecture, art, performance, and open-question notes. Only static source/document inspection was performed; the Unity Editor, compile, build, and Play Mode were not used.

### Follow-up visual and movement pass (2026-12-11)
- Reviewed the newer Unity recording and the supplied GameMaker player events. Rebuilt `PlayerShipController` around stable heading-based thrust, turn, and deceleration from the GameMaker manual movement branch; selection orders and dogfight automation are excluded. The enemy keeps its separate erratic pursuit behavior.
- The Voyager route stays a smooth visual flyby and uses a thicker continuous overview line; its comet tail stops emitting at arrival and fades. The intro camera no longer tracks the probe: it moves straight from the system center to Neptune and interpolates zoom linearly, starting immediately and arriving after the probe. Space/Enter can reveal an in-progress card, then advance it with a second press.
- Reduced the previous queen multiplier from 20× to 4× and worker multiplier from 10× to 2× (approximately one-fifth their preceding rendered size). Preserved the worker contact range and distant dot LOD.
- Replaced the large sector signal circle with three small, slow blinking target pips that switch off when the marked sector is selected. Existing capture-zone rings remain the encounter's blinking indicators. Restored a thin planet focus halo and moved quadrant spokes in front of the sphere; Moon uses three configured divisions and Neptune inherits six.
- Updated the current design, architecture, art, performance, decisions, and roadmap notes. Static inspection only; no Unity compile, build, or Play Mode was run.

### Movement correction (2026-12-28)

- Compared the supplied GameMaker player, worker and camera events with the campaign and the 3,000/30,000-unit test scripts. The test attack branch stopped workers at the target, bypassing erratic movement. Tactical movement also added small steps directly to large float coordinates near Neptune.
- Player controls retain heading-based acceleration, turning and braking on the arrows and WASD. Removed the temporary boost and propulsion trail. No dogfight automation was added.
- Workers now share approach and departure movement across campaign and tests. Discrete heading/speed changes and periodically sampled separation preserve individual variation. Contact checks use the swept movement segment.
- Added double-precision position accumulation for tactical units and camera follow. Tactical follow uses time-based smoothing and skips map hover while following.
- C# compilation was checked with Unity's bundled Roslyn compiler and the project's existing Unity reference list. Visual Play Mode and performance measurements remain unverified.

### Tactical rendering and speed correction (2026-12-28)

- The previous precision fix still placed render transforms and the camera millions of units from the origin. The Neptune encounter now switches to a local origin after the map transition, using the Tactical Space layer to separate its rendering from the map.
- Tactical camera follow runs after player movement with no follow delay. The starfield updates after the camera. Hidden orbital and solar-ray updates are suspended during the encounter and restored on cleanup.
- Doubled the configured Neptune worker speed from 0.3 to 0.6 arena heights per second. The scene sizes and damage settings remain unchanged.
- C# compilation was checked using the Unity reference list. Visual verification of movement and frame pacing is still required.

## Neptune menu and map depth review

- Saved the new main menu controls under the scene canvas. The previous scene children are inactive. The map now presents one interceptor and one unidentified contact. The settings panel controls display mode.
- Changed the Voyager marker and trail display depth during the orthographic flyby. The route samples still provide XY coordinates. Previously all samples used Z = -0.5, which can lie inside a planet mesh. The sector pips already use camera-relative depth.
- Reviewed movement against b178733. PlayerShipController integrates manual flight in Update using PrecisePosition2D. CameraZoom follows in LateUpdate. Intro and tactical transitions also set views, with the normal camera controls suspended during the intro. NeptuneMissionController builds the tactical encounter near zero and switches the camera mask to the tactical layer. QueenSpawner derives worker speed from arena height. These findings do not identify a remaining jitter cause or a verified last smooth commit.
- Regression check for motion: fly straight and turn at fixed zoom, then repeat at near and far zoom. Sample frame time, player XY after movement, camera XY after LateUpdate, projected player pixels and enemy pixels. Compare stationary screen drift during straight flight on the same hardware. Separately inspect the Voyager marker and tail at planetary crossings. A playthrough is still needed for these observations.
- Project orientation and tuning: use AGENTS.md for the document map. StoryIntroController / Mission Tuning exposes player, worker and queen diameters, worker speed and sprite thresholds in SolarSystem. PlayerShipController.Initialize sets the player top speed in code. CameraZoom owns zoom and following. Individual planet assets and SolarSystemSettings control body data and global scale.
- Unity 6000.5.3f1 opened MainMenu in Play Mode. The check resolved all 11 button actions and the map sprite, opened the unidentified-contact panel, and captured the scene at 1920 × 1080. [Play Mode capture](Design/menu/Unity.png). Mission flight and build verification remain pending.

## Orbital background and flight sampling — stage 1

- StarfieldLayer now draws a single viewport quad using Resources/OrbitalSky. The two star fields and cool dust move at different rates over #08111C. Ignore the map-to-local position jump when the layer switches. SolarSystem stores the two intensity controls. No camera, flight, enemy or planet logic changed.
- Unity 6000.5.3f1 batch Play Mode in an isolated copy, RTX 4060, 1920 × 1080 camera target, VSync off. Two paired runs in opposite order, 840 frames per version per static view. Median / p95 wall time in ms before → after: overview 2.79 / 4.19 → 2.84 / 4.90, Neptune 2.61 / 3.92 → 2.59 / 4.09, tactical idle 1.84 / 2.86 → 1.81 / 2.66. Editor SearchDatabase threw an indexing exception in both versions. All probes completed. No build or GPU-only timings.
- The harness entered sector 3 directly and simulated W then W+D in the copy. After the transition, projected pivot drift was zero in both versions. At 120 simulated steps/s, displacement was 1.98 px ±0.00003 in straight and turning flight. Exclude the first straight step after resetting the previous position. A second pass with variable delta also stayed within 0.00003 px of 237.6 px/s times delta. This does not measure sprite aliasing, the intro zoom, or display pacing.
- Recheck by panning the overview, focusing Neptune, entering the marked sector and turning at steady thrust. Compare star drift, ship readability and screen edges. The new sky covered all four corners at 21 sampled orthographic sizes from 20 to 40,000,000. Planet visibility during the tactical layer switch remains separate.

## Interactive Neptune console

- Updated MainMenu only. The existing scene commands retain their UnityEvent bindings. MenuRadar renders a separate menu disk and sweep. MenuConsole builds the frame and signal, and CommandMenuButton styles the six existing rows. See [editing notes](Design/menu/MENU.md), [Story](Design/menu/Console.png) and [War](Design/menu/War.png).
- Figma metadata confirmed the 1920 × 1080 frame (1:14). The plan limit prevented a Figma render, so placement follows the supplied brief and the earlier visual reference.
- Isolated Unity 6000.5.3f1 batch Play Mode. For capture only, the probe routed the overlay canvas through a camera render target at 1920 × 1080 and 1280 × 720. It sent EventSystem navigation and hover events to all six commands, opened the debris dialog, returned, submitted Story and confirmed SolarSystem in Story mode. Both radar echoes ranged from 0.267 to 1.000 over 8.05 seconds. Ship alpha remained 1. Editor SearchDatabase logged its indexing exception. No standalone build or allocation profile.

## Neptune approach and return

- The former linear planet zoom kept the disk small until the end. The marked sector chained a map zoom and a 6.5-second flight with tactical renderers masked, then dropped the planet. The halo also used a depth outside the camera range. The new path starts with a visible focus ring and uses one eased log zoom per level.
- CameraZoom exposes focus and tactical durations, easing curves, log-scale fade ranges, pulse period and strength, and the visual limb offset. StoryIntroController retains the cinematic approach duration. The map and the local render proxy use the same mesh and material. The local view keeps the planet behind the player and preserves solar light direction. The encounter keeps its original unit positions and arena size.
- In Play Mode, start Story and advance the Voyager cards. Click the pulsing sector, scroll out through planet and system or use Backspace once per level. Select Neptune again and reenter. Check the original manual zoom, middle-button pan and other planet selection separately.
- Unity 6000.5.3f1, isolated copy, simulated briefing advance, mouse click and wheel input, 60 Hz simulation. [Camera captures](Design/neptune-zoom/overview.png) show both approaches at 1920 × 1080 before overlay UI. Planet focus reached size 5514.29. At tactical size 2406.21, label and unit alphas were 0.68 and 0.44. At 825.22 the units reached full opacity before settling at 154.4. Scrolling restored 5514.29 and 4038720. A competing focus request was ignored, and reentry kept one PlayerShipController. The editor search index logged its existing exception. No standalone build, full GC profile or post-combat run.

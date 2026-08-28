---
projeto: ERNEMETH-RTS
tipo: diario-de-bordo
ultima_atualizacao: 2026-08-06
engine: Unity 6 (2D Core template, com elementos 3D/2.5D)
repositorio: GitHub público, GPL-3.0, Git LFS ativo
---

# ERNEMETH-RTS — Diário de Bordo

> Este arquivo deve ser mantido em `Docs/DEVLOG.md` na raiz do repositório (fora de `Assets`), e commitado junto com o código a cada sessão de progresso relevante. Serve para qualquer pessoa (ou IA) entender o estado atual do projeto sem precisar reconstruir o histórico da conversa.

## Como usar este arquivo
- Novas entradas vão no topo da seção "Histórico de sessões", mais recentes primeiro.
- A seção "Estado atual do sistema" deve ser **reescrita** (não acumulada) a cada atualização grande, pra sempre refletir a realidade presente, não o histórico.
- Bugs resolvidos e decisões de arquitetura ficam registrados permanentemente na seção própria, mesmo depois de o código evoluir — é conhecimento institucional, não muda mesmo se o código mudar de novo depois.

---

## Estado atual do sistema (visão geral, sempre atualizada)

### Arquitetura de dados (ScriptableObjects)

```
CelestialBodyData (abstract) — nome, rotação, visual, cor de destaque, anéis (não usado por ora)
├── OrbitingBodyData (abstract) — + raio orbital, período orbital, ângulo inicial
│   ├── PlanetData — planetas
│   │   └── DwarfPlanetData — planetas-anões (herda tudo de PlanetData, sem diferença de comportamento ainda)
│   └── MoonData — satélites naturais
└── StarData — o Sol; SEM órbita (nunca orbita nada); tem brilho (cor, intensidade, pulsação)
```

Assets salvos em `Assets/Data/Planets` (Sun, Mercury, Venus, Earth, Mars, Jupiter, Saturn, Uranus, Neptune — Moon da Terra ainda não criada) e `Assets/Data/Settings` (MainSettings, um `SolarSystemSettings` único, global).

### Scripts principais (`Assets/Scripts/Solar`)

- **`GameClock.cs`**: relógio de simulação com `DateTime` real, início configurável (25/08/1989 por padrão). Agora suporta **pausa** (`isPaused`), **direção** (`direction`: 1 ou -1, avança/retrocede) e **intensidade** (`timeScale`, 1x–100x, sempre positivo) como três controles independentes. Métodos públicos: `TogglePause()`, `SetPaused()`, `SetDirectionForward()`, `SetDirectionBackward()`, `SetSpeed()`.
- **`OrbitalBody.cs`**: o script mais central do projeto. Por corpo celeste, faz TUDO: gera a esfera 3D proceduralmente (UV sphere feita à mão, resolução configurável por corpo via `sphereResolution`, eixo dos polos alinhado com Z pra bater com a câmera top-down), calcula posição orbital (ou fica fixo se for `StarData`), calcula rotação própria, desenha linha de órbita normal + linha de órbita de destaque (dois `LineRenderer` em objetos **separados e sem parentesco**, recalculados em coordenadas de mundo todo frame — ver nota de bug abaixo sobre por que não usam parentesco), desenha um círculo marcador preenchido sobre o planeta quando destacado (malha própria, escala ajustada pra manter tamanho constante na tela). Tem sistema de fade suave pro destaque (`highlightAmount`, interpolado com `Mathf.MoveTowards`, não liga/desliga instantâneo).
- **`StarGlow.cs`**: emissão HDR pulsante pro Sol (só roda em corpos `StarData`).
- **`SunRays.cs`**: raios de luz irregulares saindo do Sol, cada um com ângulo/comprimento/velocidade de pulsação aleatórios e independentes, feito com malha de triângulos (não `LineRenderer`), gerado como filho do Sol.
- **`CameraZoom.cs`**: controla zoom (agora **suave**, via `targetZoom` + `Lerp`, não mais instantâneo), pan (arrastar com botão do meio do mouse), hover (destaca o planeta/órbita mais próximo do mouse) e clique (foca e trava a câmera num planeta, com transição suave via coroutine). Tolerância de clique/hover é ajustável no Inspector (`bodyToleranceMultiplier`, `ringToleranceFactor`, etc). **Importante**: quando a câmera está travada num corpo (`lockedBody`), o hover/clique continua funcionando normalmente pra **outros** corpos — só o corpo travado fica de fora da checagem, permitindo trocar de planeta sem precisar soltar o travamento primeiro (arrastar com o botão do meio ainda solta o travamento, se quiser navegação livre).
- **`StarfieldLayer.cs`**: fundo de estrelas proceduralmente gerado (malha de quads com textura de "estrela com raios" compartilhada, não sprites individuais), com escala e cobertura de tela **recalculadas todo frame** (nunca fica desatualizado, cobre a tela em qualquer zoom/proporção), e paralaxe cuja intensidade cresce com o zoom out (quase travado perto de planetas, movimento sutil perceptível vendo o sistema inteiro).
- **`TimeControlUI.cs`**: liga uma interface de UI (Canvas com botões Pause/Rewind/Forward e slider 1x–100x) ao `GameClock`.

### Câmera e navegação
- Zoom: scroll do mouse, suave, multiplicativo (não linear — necessário pela diferença de escala entre "perto de planeta" e "sistema inteiro").
- Pan: segurar botão do meio do mouse e arrastar.
- Clique num planeta ou em qualquer ponto da órbita dele: câmera transita suavemente e trava nele, com zoom calibrado usando Júpiter como "régua" (`referencePlanet`) — todo planeta clicado enche a tela na mesma proporção relativa ao tamanho de Júpiter, dando noção de escala comparativa.
- Consulte o campo **Camera Zoom** no `Main Camera` pra tolerâncias e velocidades ajustáveis sem mexer em código.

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

## Pendências / próximos passos conhecidos (atualizar conforme avançam)

- [ ] **Sistema de quadrantes**: dividir a órbita/espaço próximo de um planeta ou lua em N seções clicáveis ("fatias de pizza"), cada uma levando a um zoom mais próximo ainda, travado, pra controle/gerência de frotas naquele quadrante específico. Campo `quadrantCount` a ser adicionado em `CelestialBodyData`. Em desenvolvimento a partir desta sessão.
- [ ] **Luas dos outros planetas** (além da Lua da Terra): texturas mais difíceis de achar que as dos planetas principais — resolver fonte de imagem por lua conforme forem sendo adicionadas.
- [ ] **Cinturão de asteroides como sistema de gameplay real** (fonte de recursos + barreira física em batalha) — versão decorativa antiga foi descartada, sistema novo ainda não desenhado.
- [ ] **Sol com vídeo/animação real** em vez de textura estática (adiado, sem solução ainda).
- [ ] **Urano**: inclinação axial extrema (98°) entra em conflito com a visão sempre-top-down do jogo — solução ainda não decidida (aceitar inconsistência, inclinar câmera só perto dele, ou tratar como exceção de renderização).
- [ ] **Floating origin**: dívida técnica conhecida — zoom extremo perto de um planeta distante da origem pode causar imprecisão de ponto flutuante. Não é urgente ainda, mas será necessário quando o zoom de "superfície de planeta" for implementado de verdade.
- [ ] Interface de lançamento do satélite (painel retrô estilo controle de missão) — ainda não iniciada, depende do Sistema Solar estar mais maduro (quadrantes, luas).
- [ ] `SatelliteTravel.cs` tem um warning pendente (campo `elapsedTime` declarado mas não usado) — cosmético, resolver quando esse script for retomado.

---

## Histórico de sessões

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

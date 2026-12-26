| 🇺🇸 [en](README.md) | 🇧🇷 [pt-BR](README.pt-BR.md) | 🤖 [ai](README.ai.md) |
|---|---|---|

# Seiji-Man: Public Money Dash

Um político corrupto corre pelos labirintos da administração pública, enchendo a maleta com o
dinheiro dos impostos enquanto investigadores o perseguem. Um jogo de labirinto estilo arcade e
sátira política feito com MonoGame (C#/.NET): seis fases de carreira, um jogo rápido com regras
personalizadas e uma loja de cosméticos.

"Seiji-man" é um trocadilho com a palavra japonesa para política (*seiji*). Todos os personagens,
órgãos, jornais e manchetes do jogo são fictícios: nenhuma pessoa, partido, instituição ou país
real é retratado.

Este é um **jogo didático**, criado com a skill
[create-didactic-monogame](https://github.com/cpzjunior/skills/tree/main/game-development/create-didactic-monogame):
o código é todo documentado, e a [documentação](#aprenda-com-o-código) explica como e por que ele
foi feito assim.

## Recursos

- **Recolha todos os impostos** para vencer o labirinto. Três prisões encerram a partida; cada
  uma custa um *habeas corpus*.
- **Imunidade Parlamentar:** por alguns segundos, todos fogem de você. Encoste nos
  investigadores para mandá-los a um serviço interno.
- **Provas:** pastas que só podem ser apagadas com imunidade. O que sobrar vira multa, então
  cada decreto pede um plano.
- **Perseguidores com função própria:** o investigador segue você, a promotora corta o caminho,
  o auditor vigia as provas e a viatura é rápida nas retas, mas lenta depois das curvas. Todos
  fazem pausa para o café.
- **Seis fases, seis ideias:** Prefeitura (fácil), Câmara (túneis e a promotora), Obras Públicas
  (barreiras), Alfândega (esteiras de mão única e a viatura), Arquivo Público (apagão) e o
  Palácio (tudo ao mesmo tempo).
- **Estrelas e manchetes:** vença o labirinto, bata o tempo-alvo e não deixe provas. Um jornal
  conta a história de cada partida.
- **Jogo rápido:** qualquer fase liberada, com velocidade, perseguidores, imunidade, vidas e
  malas de dinheiro à sua escolha.
- **Loja:** os favores de cada partida compram ternos, gravatas, chapéus, rostos e rastros. Só
  visual.
- **Opções:** 5 idiomas (English, Português, Español, Italiano, Deutsch); volumes geral, da
  música e dos efeitos; teclado, mouse ou controle; tela cheia; 4 temas de cores; chave para os
  efeitos de movimento.
- **Sem arquivos de arte ou som:** a arte usa formas primitivas, e os efeitos e a música do menu
  são sintetizados em código.

## Capturas de tela

Feitas com a tecla F2 do próprio jogo, enquanto o bot da simulação jogava.

| | |
|---|---|
| ![Prefeitura](docs/media/images/city-hall.png) | ![Câmara, com imunidade](docs/media/images/council.png) |
| ![Alfândega, com esteiras](docs/media/images/customs.png) | ![Arquivo Público no escuro](docs/media/images/archive.png) |
| ![O Palácio](docs/media/images/palace.png) | ![Tela de resultado](docs/media/images/result.png) |

## Vídeos

> **Observação:** os vídeos não têm som. O MonoGame não expõe o áudio mixado, então o gravador do
> jogo (F3) captura apenas a imagem.

Clique em uma imagem para abrir o vídeo.

<table>
<tr>
<td align="center"><a href="docs/media/videos/video-20261222-212021.mp4"><img src="docs/media/images/video-city-hall.png" alt="Jogo rápido: Prefeitura, prova apagada com imunidade (0:43)"></a><br><sub>▶ Jogo rápido: Prefeitura, prova apagada com imunidade (0:43)</sub></td>
<td align="center"><a href="docs/media/videos/video-20261222-212123.mp4"><img src="docs/media/images/video-council.png" alt="Carreira: a Câmara, com uma prisão e um habeas corpus (0:27)"></a><br><sub>▶ Carreira: a Câmara, com uma prisão e um habeas corpus (0:27)</sub></td>
<td align="center"><a href="docs/media/videos/video-20261222-212205.mp4"><img src="docs/media/images/video-public-works.png" alt="Carreira: Obras Públicas, as três provas apagadas (0:58)"></a><br><sub>▶ Carreira: Obras Públicas, as três provas apagadas (0:58)</sub></td>
</tr>
</table>

## Requisitos

O jogo de desktop só precisa do [.NET 10 SDK](https://dotnet.microsoft.com/download). As outras
versões são opcionais:

| Versão | Projeto | MonoGame | O que instalar além do .NET |
|---|---|---|---|
| Desktop (Windows, Linux, macOS) | `src/SeijiMan` | DesktopGL 3.8.6.1 | Nada |
| Navegador | `src/SeijiMan.Web` | WebGL2 3.8.7-preview.1 (uma prévia) | Workload `wasm-tools` |
| Android 9 ou mais novo | `src/SeijiMan.Android` | Android 3.8.6.1 | Workload `android`, Android SDK e um JDK |

Os comandos estão em [Gerar as versões de navegador e Android](docs/03-how-to/README.pt-BR.md#gerar-as-versões-de-navegador-e-android).

## Executar

```bash
dotnet run --project src/SeijiMan
dotnet test
```

A primeira compilação restaura as ferramentas de conteúdo do MonoGame
(`.config/dotnet-tools.json`) e gera as fontes.

## Como jogar

| | Teclado | Mouse | Controle | Toque |
|---|---|---|---|---|
| Correr | Setas ou WASD | Seiji-Man segue o cursor | Analógico esquerdo ou direcional | Deslize o dedo em qualquer lugar |
| Menus | Setas, Enter, Esc | Passar, clicar, roda | Direcional, A, B | Botões na tela, ou dois toques na linha |
| Pausa | Esc ou P | — | Start | Botão no canto |
| Tela cheia | F11 ou Alt+Enter | — | — | — |
| Captura de tela | F2 | — | — | — |
| Gravar vídeo (precisa do ffmpeg) | F3 | — | — | — |

Você pode apertar a direção antes da esquina: a curva acontece na próxima abertura. A última
moeda encerra a fase, então apague as provas antes.

Em compilações Debug, **F9** vence a fase e **F10** prende você na hora
([detalhes](docs/04-stages-and-shop/README.pt-BR.md#modo-debug)). Para recomeçar, use **Apagar
progresso da carreira** na tela da carreira (favores e visuais continuam).

## Aprenda com o código

| Capítulo | O que você vai aprender |
|---|---|
| [1. Arquitetura](docs/01-architecture/README.pt-BR.md) | Camadas, a regra "o Core não conhece o MonoGame", padrões, sistemas de coordenadas |
| [2. Movimento e perseguição](docs/02-movement-and-chase/README.pt-BR.md) | Laço do jogo, movimento em corredores, busca em largura, personalidades dos perseguidores |
| [3. Receitas](docs/03-how-to/README.pt-BR.md) | Criar tela, texto, opção, fase, perseguidor, cosmético, som; capturar; publicar |
| [4. Fases, estrelas e loja](docs/04-stages-and-shop/README.pt-BR.md) | Labirintos como dados, pontuação, liberação de fases, balanceamento por simulação |
| [5. Áudio](docs/05-audio/README.pt-BR.md) | Sons e música sem arquivos |

Regras impostas pela compilação: avisos são erros, sem usings implícitos, tipos de referência
anuláveis e **documentação XML obrigatória** em todo membro público.

## Lançamento

`scripts/publish.ps1` executa os testes e gera um pacote independente por sistema em
`artifacts/release/<versão>/` ([detalhes](docs/03-how-to/README.pt-BR.md#publicar-uma-versão)).

## Contribuição e licença

Contribuições são bem-vindas: veja [CONTRIBUTING](CONTRIBUTING.pt-BR.md). O código está sob a
[Licença MIT](LICENSE).

## Créditos

Conceito original: [Seiji-Man: Public Money Dash](https://github.com/cpzjunior/project-ideas/tree/main/game-concepts/beginner/seiji-man-public-money-dash),
do repositório [project-ideas](https://github.com/cpzjunior/project-ideas). O conceito é inspirado
nos clássicos de perseguição em labirinto dos arcades; personagens, labirintos, arte e som deste
jogo são originais.

Fontes: [Archivo Black](https://github.com/Omnibus-Type/ArchivoBlack) e Anonymous Pro (Mark
Simonson), ambas sob a SIL Open Font License (veja `src/SeijiMan/Content/Fonts`). Música e efeitos
sonoros: originais, gerados pelo código do jogo.

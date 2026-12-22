| 🇺🇸 [en](README.md) | 🇧🇷 [pt-BR](README.pt-BR.md) | 🤖 [ai](README.ai.md) |
|---|---|---|

# 5. Áudio: sons e música sem arquivos

O jogo não traz arquivos `.wav` nem `.mp3`. Todo som é **sintetizado em código** ao iniciar e entregue ao
MonoGame como `SoundEffect`.

## Como um som é feito

Som é uma lista de números (*amostras*), dezenas de milhares por segundo, que descrevem como o alto-falante
se move. `ToneGenerator` os escreve em quatro etapas:

1. **Oscilador:** uma onda que se repete. A *quadrada* é áspera, a *triangular* é suave.
2. **Deslize de altura:** subir soa como boa notícia, descer soa como má notícia.
3. **Envelope:** uma subida de 4 ms evita estalos, e depois o som desaparece aos poucos.
4. **PCM de 16 bits:** cada amostra vira um número de -32768 a 32767.

Exemplo: `Generate(440f, 620f, 0.045f, Waveform.Triangle, 0.28f)`, a moeda de imposto, dura 45 ms, então tem
44100 x 0,045 = 1984 amostras.

## Os sons de uma partida

| Som | Receita | Sensação |
|---|---|---|
| `Tax` | Triangular, 440 a 620 Hz, 45 ms | Curto e baixo: toca quase 200 vezes por fase |
| `Bag` | Triangular, 520 a 1040 Hz, 180 ms | Um prêmio de verdade |
| `Immunity` | Triangular, 262 a 784 Hz, 550 ms | O jogo virou |
| `ImmunityEnds` | Triangular, 600 a 300 Hz | Corra |
| `Shred` | Quadrada, 150 a 95 Hz, 320 ms | Um triturador de papel |
| `Transfer` | Quadrada, 300 a 900 Hz | Direto para o serviço interno |
| `Denied` | Triangular, 220 a 200 Hz | Prova sem imunidade |
| `Coffee` | Triangular, 660 a 523 Hz | Respire |
| `Arrest`, `Lost` | Quedas longas | Preso |
| `Cleared` | Triangular, 523 a 1568 Hz, 700 ms | Um cofre vazio |

A moeda alterna entre duas alturas. A altura muda na reprodução (`AudioService.Play(cue, pitch)`), então não
é preciso um segundo som.

## A música

`Audio/Music/` contém um pequeno sintetizador. `MenuTheme` é a partitura: um **tango** pomposo, 16 compassos a
112 BPM em lá menor, original deste jogo.

- **Acordes:** Am - Dm - E7 - Am, e um trecho mais claro, F - G - C - Am, na terceira seção.
- **Baixo:** uma *habanera*, nos tempos 1, 2½, 3 e 4. Esse passo irregular é o que faz dela um tango.
- **Acordes quebrados** respondem depois de cada tempo, como um violão.
- `SongRenderer` transforma a partitura em amostras e as suaviza com um filtro passa-baixa.

### Regras para agradar por horas

| Regra | Por quê | Verificada por |
|---|---|---|
| Melodia só em A C D E G (pentatônica de lá menor) | Poucos choques com os acordes | `MusicTests` |
| Nada acima de G5 (784 Hz) | Sons agudos cansam o ouvido | `MusicTests` |
| Laço completo de 16 compassos | O laço nunca tropeça | `MusicTests` |
| Toda nota termina dentro do laço | Nada é cortado ao recomeçar | `MusicTests` |
| Pico de 0,55 | Nunca mais alta que o jogo | `MusicTests` |
| Pausas e uma seção sem bateria | O ouvido descansa | — |

`MusicService` toca a música nos menus e na pausa, baixa o volume até sumir durante as partidas e retoma de
onde parou.

Anterior: [4. Fases, estrelas e loja](../04-stages-and-shop/README.pt-BR.md) · Voltar ao [README](../../README.pt-BR.md)

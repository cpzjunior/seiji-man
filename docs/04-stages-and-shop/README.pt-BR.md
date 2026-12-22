| 🇺🇸 [en](README.md) | 🇧🇷 [pt-BR](README.pt-BR.md) | 🤖 [ai](README.ai.md) |
|---|---|---|

# 4. Fases, estrelas e loja

![Tela da carreira](../media/images/career.png)

## Uma ideia por fase

Uma mecânica nova se aprende melhor sozinha. Cada fase adiciona uma coisa e mantém as anteriores fáceis
de reconhecer:

| Fase | Novidade | Provas | Tempo-alvo | Imunidade | Estrelas para abrir |
|---|---|---|---|---|---|
| Prefeitura | Nenhuma: o básico, com perseguidores lentos | 2 | 1:20 | 7 s | 0 |
| Câmara | Túneis e a promotora | 3 | 1:30 | 6,5 s | 1 |
| Obras Públicas | Barreiras que se alternam a cada 5 s | 3 | 1:45 | 6 s | 3 |
| Alfândega | Esteiras de mão única e a viatura | 3 | 1:35 | 5,5 s | 6 |
| Arquivo Público | Um apagão | 4 | 1:40 | 5,5 s | 8 |
| O Palácio | Todos, com um segundo investigador | 3 | 1:45 | 4,5 s | 11 |

As fases são dados (`Core/Stages/StageCatalog.cs`): um labirinto em texto e um record `RunRules`.

![Introdução da fase](../media/images/stage-intro.png)

## A decisão no centro do jogo

Só com moedas, o jogador varreria o labirinto em qualquer ordem. As provas transformam isso em um plano:

- elas só podem ser apagadas com imunidade, que dura poucos segundos;
- a última moeda **encerra a fase na hora**, então não dá para deixar as provas para depois;
- os decretos são reemitidos após 25 segundos, então uma tentativa ruim não é o fim.

"Uso este decreto agora para sobreviver ou guardo para a pasta do outro lado?" é a pergunta que toda fase
faz.

## Estrelas

| Estrela | Condição |
|---|---|
| Completa | Recolher todos os impostos |
| Rápido | Terminar dentro do tempo-alvo |
| Ficha limpa | Não deixar provas |

Só o melhor resultado de cada fase conta. As fases abrem pelo **total** de estrelas, então quem travar
pode melhorar uma fase anterior. O Palácio pede 11 das 15 estrelas anteriores.

## Pontuação

| Origem | Pontos |
|---|---|
| Imposto | 10 |
| Mala de dinheiro | 300 |
| Perseguidores afastados em sequência | 200, 400, 800, 1600 |
| Prova apagada / deixada | +400 / -250 |
| Vencer a fase | 1000 |
| Cada segundo abaixo do alvo | 20 |
| Cada habeas corpus restante | 300 |

Os três últimos só contam ao vencer a fase. Exemplo: $ 3.000 recolhidos, uma pasta deixada, 60 s com alvo
de 75 s e duas vidas: 3000 - 250 + 1000 + 15 x 20 + 2 x 300 = **4.650 pontos**.

![Tela de resultado](../media/images/result.png)

## Favores e a loja

Uma partida paga 1 favor a cada 10 moedas, 25 por vencer e 10 por estrela. Perder também paga, então quem
travou continua avançando. Os 32 itens custam 5.510 favores no total. Com cerca de 55 favores por partida,
a loja inteira leva umas 100 partidas, ou de duas a três horas. Um teste vigia esse número.

Cosméticos nunca mudam as regras, e apagar a carreira não os remove.

## Balanceamento por simulação

`BalanceSimulator` joga partidas completas sem gráficos. `PlayerBot` obedece às mesmas regras de uma
pessoa; em cada célula, procura a rota mais barata até algo valioso, e células perto de um perseguidor são
caras.

| Bot | Curvas erradas | Esquece de olhar os perseguidores | Planeja as provas |
|---|---|---|---|
| Fraco | 8% | 50% das células | Não |
| Médio | 3% | 25% | Sim |
| Forte | Nunca | Nunca | Sim |

Partidas vencidas, e média de estrelas, em 200 partidas por fase e bot:

| Fase | Fraco | Médio | Forte |
|---|---|---|---|
| Prefeitura | 91% (1,78) | 99% (2,49) | 100% (2,44) |
| Câmara | 45% (0,92) | 98% (2,59) | 100% (2,48) |
| Obras Públicas | 24% (0,47) | 87% (2,38) | 99% (2,40) |
| Alfândega | 33% (0,67) | 76% (1,89) | 93% (2,29) |
| Arquivo Público | 18% (0,40) | 88% (2,55) | 99% (2,77) |
| O Palácio | 1% (0,03) | 46% (1,33) | 94% (2,39) |

Como ler:

- A primeira fase é gentil até com o bot fraco, e o Palácio é quase impossível para ele.
- O bot médio, mais próximo de um jogador comum, vai de quase sempre a cerca de metade.
- O bot forte nunca deixa de ver um perseguidor e tem reflexos perfeitos, então seus números são um teto,
  não uma previsão.
- O Arquivo parece mais fácil do que sua posição porque **os bots enxergam no escuro**. Pessoas, não.
- Obras Públicas tem um tempo-alvo folgado porque esperar as barreiras leva tempo.

A primeira versão era fácil demais: até o bot fraco vencia o Palácio em 88% das vezes. Fazer o bot ignorar
perseguidores às vezes mostrou o quanto o jogo dependia de atenção perfeita, e as velocidades foram
reajustadas depois disso. `BalanceTests` repete uma versão de 30 partidas em cada `dotnet test`.

Esses números vêm de bots. Eles não substituem testes com pessoas.

## Jogo rápido

![Jogo rápido](../media/images/quick-play.png)

As mesmas fases, com as suas regras: velocidade, perseguidores, imunidade, vidas e malas. Dá favores, mas
não estrelas, para a carreira manter o sentido.

## Modo Debug

Em compilações Debug, **F9** vence a fase (contando todas as moedas) e **F10** prende você de vez. As duas
passam pelo fim normal da partida, então estrelas, favores e fases liberadas são registrados.

Anterior: [3. Receitas](../03-how-to/README.pt-BR.md) · Próximo: [5. Áudio](../05-audio/README.pt-BR.md)

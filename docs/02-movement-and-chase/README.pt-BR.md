| 🇺🇸 [en](README.md) | 🇧🇷 [pt-BR](README.pt-BR.md) | 🤖 [ai](README.ai.md) |
|---|---|---|

# 2. Movimento e perseguição

![Seiji-Man na Câmara, com imunidade](../media/images/council.png)

## O laço do jogo

O MonoGame chama `Update` e `Draw` 60 vezes por segundo, com passo fixo de 1/60 s. `StageRun` ainda
limita cada passo a 1/30 s: se o computador travar, o jogo fica lento em vez de deixar alguém
atravessar uma parede.

## Andar em corredores

Todos no labirinto são um `MazeWalker`: sempre na linha entre os centros de duas células vizinhas. Ele
guarda o último centro alcançado (`Cell`), uma `Direction` e um `Offset` em pixels. As decisões
acontecem **só nos centros**, e é por isso que jogos de corredor parecem precisos.

Um quadro raramente termina bem no centro. A 200 pixels por segundo, cada quadro anda 3,33 pixels.
Então `Advance` anda até o centro, pergunta a direção e gasta o resto do passo nela:

```csharp
var step = MathF.Min(left, StageMap.CellSize - Offset);
Offset += step;
left -= step;
```

Exemplo: offset 38, passo 3,33. Dois pixels chegam ao centro, ele vira, e 1,33 pixel é andado no novo
corredor. Nenhum centro é pulado e ninguém sai da linha.

## Ler a mente do jogador

- **O último desejo fica guardado.** Uma tecla tocada antes da esquina ainda faz a curva lá.
- **Duas teclas juntas:** `Directions.Split` põe primeiro a que vira. Correr para a direita segurando
  direita e cima significa "suba na próxima abertura e siga reto até lá".
- **Dar meia-volta é imediato**, mesmo entre duas células. É um movimento de fuga e não pode esperar.
  A exceção são as esteiras.

## Túneis, esteiras e barreiras

- `StageMap.Neighbor` une as bordas esquerda e direita, então o túnel não precisa de código especial: a
  célula à esquerda da coluna 0 é a coluna 31. A arte desenha quem atravessa nos dois lados.
- Um passo é recusado se uma das duas células tem esteira no sentido contrário. A mesma verificação
  impede subir na esteira pela contramão.
- As barreiras formam dois grupos que se alternam. Fechada, ela só bloqueia a *entrada*, então ninguém
  fica preso dentro.

## Achar o caminho: busca em largura

Os perseguidores precisam do caminho mais curto até uma célula. Todo passo custa o mesmo, então explorar
o labirinto em círculos crescentes já resolve: sem pesos nem heurística (`MazePaths`).

```text
2 1 2 3        Cada número é a distância até o início (0).
1 0 1 2        A primeira chegada a uma célula é o caminho mais curto,
2 # 2 3        e cada célula lembra o PRIMEIRO passo da sua rota.
```

O labirinto tem 512 células e o perseguidor só busca nos cruzamentos, então o custo é desprezível. O
mapa de distâncias do Seiji-Man é reaproveitado até ele chegar a outra célula.

## Quatro personalidades, um algoritmo

Todos usam a mesma busca. O que muda é o **objetivo**, e isso é dado em `ChaserCatalog`:

| Perseguidor | Objetivo | Velocidade | Ponto fraco |
|---|---|---|---|
| Investigador | A célula onde está o Seiji-Man | 100% | Está sempre atrás |
| Promotora | Até 4 células à frente dele | 97% | Dê meia-volta e ela se perde |
| Auditor | A prova mais próxima dele; o próprio, a até 7 passos | 94% | Previsível |
| Viatura | A célula onde ele está | 50% a 128% | Leva 1,1 s para acelerar depois da curva |

As velocidades são relativas à dos perseguidores da fase. Na reta, a viatura é mais rápida que o
Seiji-Man; depois de duas curvas, fica bem para trás.

## Por que parece justo

Um perseguidor que sempre escolhe o melhor caminho é impossível de despistar. Quatro regras dão folga:

1. **Sem meia-volta** no corredor. Passar por trás deles é seguro por um instante.
2. **Erros.** No cruzamento há uma chance (`ChaserMistakeChance`, 35% na Prefeitura e 8% no Palácio) de
   virar ao acaso.
3. **Pausa para o café.** Depois de alguns segundos de perseguição, todos vagam a 70% da velocidade, de
   xícara na mão. Ainda prendem quem esbarrar neles.
4. **Saída escalonada.** Eles deixam a delegacia um por um.

## O jogo vira

A imunidade muda o humor de todos na rua para `Fleeing`: dão meia-volta, caem para 60% da velocidade e
escolhem o corredor mais distante de você. Encostar em um o manda para uma mesa por alguns segundos;
cada um em sequência paga o dobro (200, 400, 800...). A viatura também foge, mas não pode ser
transferida. Os últimos 1,8 segundo piscam.

## A luz no arquivo

`LightCone` lança 41 raios por lanterna e os interrompe nas paredes. O renderizador pinta a escuridão em
uma imagem separada, *apaga* onde há luz e põe o resultado sobre o labirinto, então luzes sobrepostas se
somam. A luz é só visual: os perseguidores sempre sabem onde você está.

![O arquivo no escuro](../media/images/archive.png)

Anterior: [1. Arquitetura](../01-architecture/README.pt-BR.md) · Próximo: [3. Receitas](../03-how-to/README.pt-BR.md)

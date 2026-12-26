| 🇺🇸 [en](README.md) | 🇧🇷 [pt-BR](README.pt-BR.md) | 🤖 [ai](README.ai.md) |
|---|---|---|

# 1. Arquitetura

O jogo inteiro segue uma regra: **`Core/` não conhece o MonoGame**. Todo o resto existe para mostrar
o que acontece no Core ou para dizer a ele o que o jogador quer.

```text
Input ──RunCommand──▶ Core (StageRun) ──eventos──▶ Scenes, Audio
                         │
                         └──estado só leitura──▶ Rendering
```

Para quem vem de aplicações de negócio: o Core é a camada de domínio, as cenas são os controllers e
o MonoGame é o framework web, útil, substituível e mantido do lado de fora.

## Pastas

| Pasta | Responsabilidade | Pode depender de |
|---|---|---|
| `Core/` | Regras, labirintos, perseguidores, pontuação, carreira, loja, simulação | Só .NET |
| `Scenes/` | Uma classe por tela; liga tudo | Tudo |
| `Rendering/` | Formas primitivas, arte, luz, captura | Core, MonoGame |
| `Input/` | Dispositivos transformados em comandos | Core, MonoGame |
| `Platform/` | O que muda entre desktop, navegador e Android | MonoGame |
| `Audio/` | Sintetizador e reprodução | MonoGame |
| `UI/`, `Localization/`, `Settings/` | Menus, textos, preferências salvas | Core |

O que isso traz: os 119 testes nunca abrem uma janela, e milhares de partidas completas podem ser
simuladas para balancear o jogo ([capítulo 4](../04-stages-and-shop/README.pt-BR.md#balanceamento-por-simulação)).

## Padrões e onde encontrá-los

| Padrão | Onde | Por quê |
|---|---|---|
| Composition root | `SeijiManGame.LoadContent` | Os serviços nascem uma vez, em um lugar legível |
| Máquina de estados | `SceneManager` | Uma tela ativa; trocas esperam o próximo update |
| Observer | `Core/Events/EventBus.cs` | A partida diz "uma mala foi pega"; som e partículas reagem |
| Strategy | `IPlayerController` | Teclado, mouse, controle, toque e bot são intercambiáveis |
| Command | `RunCommand` | Os controles pedem; `StageRun` decide |
| Dados em vez de código | `StageCatalog`, `ChaserCatalog`, `ShopCatalog` | Uma variante nova é um item novo, não um `if` novo |

### Eventos na prática

```csharp
Listen<BagCollected>(bag =>
{
    Services.Audio.Play(SoundCue.Bag);
    Gain(bag.Position, bag.Money, 18);
});
```

`StageRun` publicou o evento sem saber que existe som. As cenas assinam em `Enter` e descartam em
`Exit`; esquecer a segunda parte deixaria telas mortas reagindo para sempre.

### Regras como records

`RunRules` é um record imutável com todos os números do jogo. Uma fase é
`RunRules.Default with { ImmunitySeconds = 4.5f, ... }`, e o jogo rápido altera o mesmo record outra
vez. Ninguém muda as regras no meio da partida por acidente.

## Um jogo, várias plataformas

`Platform/IGamePlatform.cs` lista tudo o que muda entre os sistemas: onde ficam os saves, se o
jogo pode fechar, se ele roda em uma janela, quais controles existem. As cenas fazem
perguntas ("posso sair?") e nunca verificam em que sistema estão.

| Projeto | Classe de plataforma | Saves | Fica de fora |
|---|---|---|---|
| `src/SeijiMan` | `DesktopPlatform` | Arquivos | — |
| `src/SeijiMan.Web` | `WebPlatform` | `localStorage` do navegador | Capturas, "Sair" |
| `src/SeijiMan.Android` | `AndroidPlatform` | Arquivos do aplicativo | Capturas, opções de janela |

Os projetos web e Android incluem os arquivos do projeto de desktop, em vez de referenciar uma
biblioteca, porque cada um compila com um pacote diferente do MonoGame.

O toque segue a mesma ideia: `TouchStick` transforma um dedo em direção e não sabe nada de labirintos. O
centro dele é onde o dedo encosta, então ele funciona tanto como deslize quanto como direcional segurado. As
regras já guardam o último desejo até a esquina, então o deslize pode terminar bem antes da curva.

## Sistemas de coordenadas

1. **Células:** 32 colunas por 16 linhas. Usadas nas regras de paredes e itens.
2. **Pixels da arena:** 1280x640, 40 pixels por célula, (0,0) no canto superior esquerdo. Usados no
   movimento.
3. **Tela virtual:** sempre 1280x720, com um HUD de 80 pixels no topo. `ArenaLayout` é o único lugar
   que converte a partir da arena.
4. **Janela:** qualquer tamanho. O `Renderer` ajusta a tela virtual e adiciona barras pretas.

Exemplo: a célula (3, 2) tem centro em (3,5 x 40, 2,5 x 40) = (140, 100) na arena e em (140, 180) na
tela virtual.

## Sementes em vez de acaso

`StageRun` recebe uma semente e cria dois geradores aleatórios, um para as malas e outro para os
perseguidores. A mesma semente com os mesmos comandos gera exatamente a mesma partida. É isso que
torna possível o teste `A_simulated_run_is_repeatable`.

Próximo: [2. Movimento e perseguição](../02-movement-and-chase/README.pt-BR.md)

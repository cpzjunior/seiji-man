| 🇺🇸 [en](CONTRIBUTING.md) | 🇧🇷 [pt-BR](CONTRIBUTING.pt-BR.md) | 🤖 [ai](CONTRIBUTING.ai.md) |
|---|---|---|

# Como contribuir

Contribuições para o Seiji-Man são bem-vindas. Este é um jogo didático, então o código existe para
ser lido tanto quanto jogado: correções, balanceamento, traduções, documentação e código mais claro
contam igualmente.

## Issues

Para um bug, informe quando possível: versão do jogo (no menu principal) e sistema operacional,
tipo de controle, fase, se era carreira ou jogo rápido, passos para reproduzir e o que você
esperava. Para uma ideia, explique como ela muda a forma de jogar. Discuta mudanças grandes em uma
issue antes.

## Pull requests

Mantenha o foco e explique o que mudou e por quê. Antes de abrir:

* Rode `dotnet build` e `dotnet test`. Avisos são erros.
* Jogue a mudança pelo menos uma vez: testes não mostram se algo é divertido.

## Diretrizes de código

* Mantenha o `Core/` livre do MonoGame.
* Comunique sistemas por eventos (`EventBus`), não por chamadas diretas.
* Documente todo membro público com `/// <summary>` e escreva todo `using` explicitamente.
* Escreva comentários em inglês e explique o porquê, não só o quê.
* Crie ou atualize testes para mudanças no `Core/`.
* Baseie mudanças de balanceamento na [simulação](docs/03-how-to/README.pt-BR.md#ajustar-a-dificuldade).

## Diretrizes da sátira

Tudo é fictício e deve continuar assim: nada de pessoas, partidos, órgãos ou países reais, nem seus
símbolos, em textos ou na arte. A piada é sempre sobre o abuso de poder.

## Traduções

Os textos do jogo ficam em `scripts/generate-texts.cs`, com os cinco idiomas lado a lado. Adicione a
linha lá e rode `dotnet run scripts/generate-texts.cs`; nunca edite os JSON à mão. Use só caracteres
Latin-1 e textos curtos. Mudanças na documentação devem chegar a todos os formatos; se não puder
traduzir, altere a versão em inglês e avise.

## Recursos

A arte usa formas primitivas e o áudio é sintetizado. Não adicione imagens, sons, músicas ou fontes
que você não possa compartilhar, nem personagens de outros jogos.

## Licença

Ao contribuir, você concorda que suas contribuições podem ser distribuídas sob a
[Licença MIT](LICENSE).

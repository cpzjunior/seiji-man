using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Xna.Framework;
using SeijiMan.Audio;
using SeijiMan.Core.Arena;
using SeijiMan.Core.Shop;
using SeijiMan.Rendering;
using SeijiMan.UI;

namespace SeijiMan.Scenes;

/// <summary>
/// The cosmetics shop: favors earned in runs buy suits, ties, hats, faces and trails.
/// Highlighting an item previews it on the big Seiji-Man; activating it buys it (and wears it) or,
/// if it is already owned, wears it. Cosmetics never change the rules.
/// </summary>
public sealed class ShopScene : Scene
{
    private const float MessageSeconds = 1.6f;

    private readonly IScene _returnTo;
    private readonly List<ShopItem> _shelfItems = new();
    private Menu _menu = new();
    private ShopCategory _category = ShopCategory.Suit;
    private string? _message;
    private Color _messageColor;
    private float _messageTimer;
    private float _time;

    /// <summary>Opens the shop on the first shelf.</summary>
    /// <param name="services">Shared game services.</param>
    /// <param name="returnTo">Scene to go back to.</param>
    public ShopScene(GameServices services, IScene returnTo)
        : base(services)
    {
        _returnTo = returnTo;
        BuildMenu(selectRow: 0);
    }

    /// <inheritdoc />
    public override void Update(float deltaSeconds)
    {
        _time += deltaSeconds;
        _messageTimer = MathF.Max(0f, _messageTimer - deltaSeconds);
        Services.Backdrop.Update(deltaSeconds);
        _menu.Update(Input, Services.Audio);
    }

    /// <inheritdoc />
    public override void Draw(Renderer renderer)
    {
        Services.Backdrop.Draw(renderer, Services.PlayerLook);
        var theme = renderer.Theme;
        ScreenDrawing.DrawTitle(renderer, Text.Get("shop.title"), 14f);
        ScreenDrawing.DrawFavors(renderer, 1250f, 26f, Services.Shop.Favors, 0.85f);

        // The preview: the highlighted item over what he already wears.
        var preview = SelectedItem() is { } item ? ShopCatalog.Wear(Services.PlayerLook, item) : Services.PlayerLook;
        renderer.FillRect(IsNarrow ? TouchLayout.RowsStart : 60f, 120f, IsNarrow ? 280f : 400f, 440f, theme.Panel * 0.6f);
        DrawPreview(renderer, preview);

        _menu.Draw(renderer);

        var stats = Text.Format("shop.progress", OwnedCount(), ShopCatalog.All.Count, Services.Shop.TotalEarned);
        renderer.DrawWrapped(renderer.UiFont, stats, PreviewCenter, 572f, IsNarrow ? 280f : 380f, theme.TextDim, 0.55f);

        if (_messageTimer > 0f && _message is not null)
        {
            renderer.DrawText(renderer.UiFont, _message, new Vector2(ListCenter, 612f), _messageColor * MathF.Min(1f, _messageTimer * 2f), TextAlign.Center, 0.75f);
        }

        ScreenDrawing.DrawFooter(renderer, Text.Get("shop.hint"));
    }

    /// <summary>With a finger, the preview and the list leave both sides to the buttons.</summary>
    private bool IsNarrow => Input.UsingTouch;

    private float PreviewCenter => IsNarrow ? TouchLayout.RowsStart + 140f : 260f;

    private float ListCenter => IsNarrow ? TouchLayout.RowsStart + TouchLayout.MenuRoom - 280f : 860f;

    /// <summary>A big Seiji-Man running on the spot, wearing the previewed look.</summary>
    private void DrawPreview(Renderer renderer, Outfit look)
    {
        var scale = IsNarrow ? 4.5f : 6.5f;
        var center = new Vector2(PreviewCenter, 345f);
        PoliticianArt.Draw(renderer, center, Direction.Right, look, _time * 0.6f, isMoving: true, 1f, scale);
        if (look.Trail != Trail.None)
        {
            for (var i = 0; i < 4; i++)
            {
                var drift = (_time * 0.5f + i * 0.25f) % 1f;
                var at = center + new Vector2(-95f - drift * 80f, 60f - i * 32f) * (scale / 6.5f);
                RunEffects.DrawTrailPiece(renderer, look.Trail, at, i, _time, 2.2f, 1f - drift);
            }
        }
    }

    /// <summary>
    /// Rebuilds the menu for the current shelf: a shelf selector, one row per item and "Back".
    /// Rows are fixed when a menu is built, so changing shelves builds a new menu.
    /// </summary>
    private void BuildMenu(int selectRow)
    {
        _shelfItems.Clear();
        _shelfItems.AddRange(ShopCatalog.InCategory(_category));

        var menu = new Menu { CenterX = ListCenter, Top = 110f, Width = IsNarrow ? 560f : 700f, RowHeight = 44f, TextScale = IsNarrow ? 0.7f : 0.82f, OnBack = GoBack }
            .Add(new ChoiceItem<ShopCategory>(
                () => Text.Get("shop.shelf"),
                Enum.GetValues<ShopCategory>(),
                () => _category,
                ChangeShelf,
                category => Text.Get($"shelf.{category}")));

        foreach (var item in _shelfItems)
        {
            menu.Add(new ButtonItem(
                () => Text.Get($"item.{item.Id}"),
                () => Activate(item),
                () => StatusOf(item),
                () => Services.Shop.Owns(item) || Services.Shop.Favors >= item.Price));
        }

        menu.Add(new ButtonItem(() => Text.Get("shop.back"), GoBack));
        menu.Select(selectRow);
        _menu = menu;
    }

    /// <summary>Switches shelf, keeping the shelf selector highlighted.</summary>
    private void ChangeShelf(ShopCategory category)
    {
        _category = category;
        BuildMenu(selectRow: 0);
    }

    /// <summary>The item on the highlighted row, if the row is an item.</summary>
    private ShopItem? SelectedItem()
    {
        var index = _menu.SelectedIndex - 1;
        return index >= 0 && index < _shelfItems.Count ? _shelfItems[index] : null;
    }

    /// <summary>Right-hand text of an item row: wearing, owned or its price.</summary>
    private string StatusOf(ShopItem item)
    {
        var shop = Services.Shop;
        if (shop.IsWearing(item))
        {
            return Text.Get("shop.wearing");
        }

        return shop.Owns(item) ? Text.Get("shop.owned") : Text.Format("shop.price", item.Price);
    }

    /// <summary>Buys or wears an item, saves, and says what happened.</summary>
    private void Activate(ShopItem item)
    {
        var result = Services.Shop.Buy(item);
        Services.SaveShop();
        switch (result)
        {
            case PurchaseResult.Bought:
                Services.Audio.Play(SoundCue.Purchase);
                ShowMessage(Text.Format("shop.bought", Text.Get($"item.{item.Id}")), Services.Renderer.Theme.Good);
                break;
            case PurchaseResult.TooExpensive:
                ShowMessage(Text.Format("shop.missing", item.Price - Services.Shop.Favors), Services.Renderer.Theme.Bad);
                break;
        }
    }

    /// <summary>Shows a message under the list for a moment.</summary>
    private void ShowMessage(string message, Color color)
    {
        _message = message;
        _messageColor = color;
        _messageTimer = MessageSeconds;
    }

    /// <summary>Items owned, free ones included.</summary>
    private int OwnedCount() => ShopCatalog.All.Count(item => Services.Shop.Owns(item));

    /// <summary>Returns to the scene that opened the shop.</summary>
    private void GoBack() => Services.Scenes.Switch(_returnTo);
}

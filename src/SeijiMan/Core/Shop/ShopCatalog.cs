using System;
using System.Collections.Generic;
using System.Linq;

namespace SeijiMan.Core.Shop;

/// <summary>The shelves of the shop.</summary>
public enum ShopCategory
{
    /// <summary>Suits.</summary>
    Suit,

    /// <summary>Ties.</summary>
    Tie,

    /// <summary>Hats.</summary>
    Hat,

    /// <summary>Faces.</summary>
    Face,

    /// <summary>Trails.</summary>
    Trail,
}

/// <summary>Something sold in the shop.</summary>
/// <param name="Category">Shelf it is on.</param>
/// <param name="Name">Name of the enum value (e.g. "Crown"); with the category it forms the id.</param>
/// <param name="Price">Cost in favors; 0 for the free starting items.</param>
public sealed record ShopItem(ShopCategory Category, string Name, int Price)
{
    /// <summary>Unique id, also the end of its translation key ("Hat.Crown" → "item.Hat.Crown").</summary>
    public string Id => $"{Category}.{Name}";

    /// <summary>True for the items every player owns from the start.</summary>
    public bool IsFree => Price == 0;
}

/// <summary>
/// Everything for sale, with prices. Prices are data: they were chosen so a player who plays
/// normally can buy the whole shop in about two hours (see <see cref="Favors"/> and the stages
/// and shop chapter of the docs for the numbers).
/// </summary>
public static class ShopCatalog
{
    private static readonly Dictionary<Suit, int> SuitPrices = new()
    {
        [Suit.Navy] = 0,
        [Suit.Charcoal] = 100,
        [Suit.Burgundy] = 100,
        [Suit.Cream] = 150,
        [Suit.Emerald] = 150,
        [Suit.Purple] = 200,
        [Suit.Pinstripe] = 250,
        [Suit.Gold] = 700,
    };

    private static readonly Dictionary<Tie, int> TiePrices = new()
    {
        [Tie.Red] = 0,
        [Tie.Blue] = 80,
        [Tie.Stripes] = 120,
        [Tie.Dots] = 120,
        [Tie.BowTie] = 180,
        [Tie.Banknote] = 350,
    };

    private static readonly Dictionary<Hat, int> HatPrices = new()
    {
        [Hat.None] = 0,
        [Hat.Cap] = 100,
        [Hat.Panama] = 150,
        [Hat.PartyHat] = 150,
        [Hat.TopHat] = 220,
        [Hat.Halo] = 300,
        [Hat.Crown] = 450,
    };

    private static readonly Dictionary<Face, int> FacePrices = new()
    {
        [Face.Smile] = 0,
        [Face.Mustache] = 100,
        [Face.Glasses] = 120,
        [Face.Monocle] = 160,
        [Face.Sunglasses] = 180,
        [Face.Mask] = 250,
    };

    private static readonly Dictionary<Trail, int> TrailPrices = new()
    {
        [Trail.None] = 0,
        [Trail.Papers] = 130,
        [Trail.Coins] = 180,
        [Trail.Confetti] = 220,
        [Trail.Banknotes] = 300,
    };

    /// <summary>Every item, shelf by shelf, cheapest first inside each shelf.</summary>
    public static IReadOnlyList<ShopItem> All { get; } =
        Items(ShopCategory.Suit, SuitPrices)
            .Concat(Items(ShopCategory.Tie, TiePrices))
            .Concat(Items(ShopCategory.Hat, HatPrices))
            .Concat(Items(ShopCategory.Face, FacePrices))
            .Concat(Items(ShopCategory.Trail, TrailPrices))
            .ToArray();

    /// <summary>Favors needed to buy everything.</summary>
    public static int TotalPrice => All.Sum(item => item.Price);

    /// <summary>Items of one shelf.</summary>
    /// <param name="category">The shelf.</param>
    public static IEnumerable<ShopItem> InCategory(ShopCategory category) => All.Where(item => item.Category == category);

    /// <summary>Finds an item by id, or null.</summary>
    /// <param name="id">Item id, e.g. "Hat.Crown".</param>
    public static ShopItem? Find(string id) => All.FirstOrDefault(item => item.Id == id);

    /// <summary>The item that a look wears on a shelf.</summary>
    /// <param name="look">The look.</param>
    /// <param name="category">The shelf.</param>
    public static ShopItem ItemOf(Outfit look, ShopCategory category) => category switch
    {
        ShopCategory.Suit => Get(category, look.Suit.ToString()),
        ShopCategory.Tie => Get(category, look.Tie.ToString()),
        ShopCategory.Hat => Get(category, look.Hat.ToString()),
        ShopCategory.Face => Get(category, look.Face.ToString()),
        _ => Get(category, look.Trail.ToString()),
    };

    /// <summary>Returns the look with one item swapped in.</summary>
    /// <param name="look">Current look.</param>
    /// <param name="item">Item to wear.</param>
    public static Outfit Wear(Outfit look, ShopItem item) => item.Category switch
    {
        ShopCategory.Suit => look with { Suit = Enum.Parse<Suit>(item.Name) },
        ShopCategory.Tie => look with { Tie = Enum.Parse<Tie>(item.Name) },
        ShopCategory.Hat => look with { Hat = Enum.Parse<Hat>(item.Name) },
        ShopCategory.Face => look with { Face = Enum.Parse<Face>(item.Name) },
        _ => look with { Trail = Enum.Parse<Trail>(item.Name) },
    };

    /// <summary>One item per enum value, in enum order, with its price.</summary>
    private static IEnumerable<ShopItem> Items<T>(ShopCategory category, IReadOnlyDictionary<T, int> prices)
        where T : struct, Enum =>
        Enum.GetValues<T>().Select(value => new ShopItem(category, value.ToString(), prices[value]));

    /// <summary>An item that must exist.</summary>
    private static ShopItem Get(ShopCategory category, string name) =>
        Find($"{category}.{name}") ?? throw new InvalidOperationException($"No item {category}.{name}.");
}

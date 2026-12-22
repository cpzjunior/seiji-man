using System;
using System.Linq;
using SeijiMan.Core;
using SeijiMan.Core.Events;
using SeijiMan.Core.Shop;
using Xunit;

namespace SeijiMan.Tests;

public class ShopTests
{
    private static ShopItem Item(string id) => ShopCatalog.Find(id)!;

    [Fact]
    public void Every_shelf_has_one_free_item_and_every_enum_value_is_for_sale()
    {
        foreach (var category in Enum.GetValues<ShopCategory>())
        {
            Assert.Single(ShopCatalog.InCategory(category), item => item.IsFree);
        }

        var expected = Enum.GetValues<Suit>().Length + Enum.GetValues<Tie>().Length + Enum.GetValues<Hat>().Length
            + Enum.GetValues<Face>().Length + Enum.GetValues<Trail>().Length;
        Assert.Equal(expected, ShopCatalog.All.Count);
        Assert.Equal(ShopCatalog.All.Count, ShopCatalog.All.Select(item => item.Id).Distinct().Count());
    }

    [Fact]
    public void The_free_items_make_the_plain_look()
    {
        var shop = new ShopProgress();

        Assert.Equal(Outfit.Plain, shop.Look);
        Assert.All(Enum.GetValues<ShopCategory>(), category => Assert.True(shop.IsWearing(ShopCatalog.ItemOf(Outfit.Plain, category))));
    }

    [Fact]
    public void Buying_spends_favors_and_wears_the_item()
    {
        var shop = new ShopProgress();
        shop.Earn(500);

        Assert.Equal(PurchaseResult.Bought, shop.Buy(Item("Hat.TopHat")));

        Assert.Equal(280, shop.Favors);
        Assert.Equal(Hat.TopHat, shop.Look.Hat);
        Assert.True(shop.Owns(Item("Hat.TopHat")));
    }

    [Fact]
    public void Items_cost_their_price_only_once()
    {
        var shop = new ShopProgress();
        shop.Earn(500);
        shop.Buy(Item("Hat.TopHat"));
        shop.Wear(Item("Hat.None"));

        Assert.Equal(PurchaseResult.AlreadyOwned, shop.Buy(Item("Hat.TopHat")));
        Assert.Equal(280, shop.Favors);
        Assert.Equal(Hat.TopHat, shop.Look.Hat);
    }

    [Fact]
    public void Nothing_happens_without_enough_favors()
    {
        var shop = new ShopProgress();
        shop.Earn(100);

        Assert.Equal(PurchaseResult.TooExpensive, shop.Buy(Item("Hat.Crown")));
        Assert.Equal(100, shop.Favors);
        Assert.Equal(Hat.None, shop.Look.Hat);
    }

    [Fact]
    public void Items_not_owned_cannot_be_worn()
    {
        var shop = new ShopProgress();

        shop.Wear(Item("Suit.Gold"));

        Assert.Equal(Suit.Navy, shop.Look.Suit);
    }

    [Fact]
    public void Sanitize_drops_unknown_items_and_takes_off_what_is_not_owned()
    {
        var shop = new ShopProgress
        {
            Favors = -10,
            Owned = { "Hat.Crown", "Hat.Crown", "Spaceship.Rocket" },
            Look = new Outfit(Suit.Gold, (Tie)77, Hat.Crown, Face.Smile, Trail.None),
        };

        shop.Sanitize();

        Assert.Equal(0, shop.Favors);
        Assert.Equal(new[] { "Hat.Crown" }, shop.Owned);
        Assert.Equal(Suit.Navy, shop.Look.Suit);
        Assert.Equal(Tie.Red, shop.Look.Tie);
        Assert.Equal(Hat.Crown, shop.Look.Hat);
    }

    [Fact]
    public void Runs_pay_for_coins_clearing_and_stars()
    {
        var arrested = new RunResult(EndCause.Arrested, 900, 95, 170, 0, 2, 30f, 80f, 0);
        var perfect = new RunResult(EndCause.Cleared, 2500, 170, 170, 2, 2, 60f, 80f, 3);

        Assert.Equal(9, Favors.ForRun(arrested));
        Assert.Equal(17 + Favors.ClearBonus + 3 * Favors.PerStar, Favors.ForRun(perfect));
    }

    [Fact]
    public void The_whole_shop_takes_about_two_hours_of_play()
    {
        // A typical run lasts about a minute and a half and pays about 55 favors (see the balance
        // simulation in the stages chapter): 70 to 120 runs is roughly 2 to 3 hours.
        const int typicalFavors = 55;
        var runs = ShopCatalog.TotalPrice / typicalFavors;

        Assert.InRange(runs, 70, 120);
    }
}

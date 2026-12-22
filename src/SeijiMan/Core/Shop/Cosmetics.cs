namespace SeijiMan.Core.Shop;

/// <summary>Color of the suit.</summary>
public enum Suit
{
    /// <summary>Navy blue (free).</summary>
    Navy,

    /// <summary>Charcoal gray.</summary>
    Charcoal,

    /// <summary>Deep red wine.</summary>
    Burgundy,

    /// <summary>Cream linen, for the tropics.</summary>
    Cream,

    /// <summary>Emerald green.</summary>
    Emerald,

    /// <summary>Royal purple.</summary>
    Purple,

    /// <summary>Black with white pinstripes.</summary>
    Pinstripe,

    /// <summary>Solid gold. Nobody asks where it came from.</summary>
    Gold,
}

/// <summary>What hangs from the collar.</summary>
public enum Tie
{
    /// <summary>Plain red (free).</summary>
    Red,

    /// <summary>Plain blue.</summary>
    Blue,

    /// <summary>Diagonal stripes.</summary>
    Stripes,

    /// <summary>White dots.</summary>
    Dots,

    /// <summary>A bow tie.</summary>
    BowTie,

    /// <summary>Made of real banknotes.</summary>
    Banknote,
}

/// <summary>Something on Seiji-Man's head.</summary>
public enum Hat
{
    /// <summary>Nothing: slicked hair only (free).</summary>
    None,

    /// <summary>A campaign cap.</summary>
    Cap,

    /// <summary>A straw panama hat.</summary>
    Panama,

    /// <summary>A striped party cone.</summary>
    PartyHat,

    /// <summary>A tall black top hat.</summary>
    TopHat,

    /// <summary>A halo. Completely innocent.</summary>
    Halo,

    /// <summary>A golden crown.</summary>
    Crown,
}

/// <summary>What he wears on his face.</summary>
public enum Face
{
    /// <summary>The official smile (free).</summary>
    Smile,

    /// <summary>A thick mustache.</summary>
    Mustache,

    /// <summary>Serious round glasses.</summary>
    Glasses,

    /// <summary>A monocle with a chain.</summary>
    Monocle,

    /// <summary>Dark sunglasses.</summary>
    Sunglasses,

    /// <summary>A bandit's eye mask. Subtle.</summary>
    Mask,
}

/// <summary>What he leaves behind as he runs.</summary>
public enum Trail
{
    /// <summary>Nothing (free).</summary>
    None,

    /// <summary>Loose documents.</summary>
    Papers,

    /// <summary>Dropped coins.</summary>
    Coins,

    /// <summary>Campaign confetti.</summary>
    Confetti,

    /// <summary>Flying banknotes.</summary>
    Banknotes,
}

/// <summary>Everything Seiji-Man wears.</summary>
/// <param name="Suit">Suit color.</param>
/// <param name="Tie">Tie.</param>
/// <param name="Hat">Head item.</param>
/// <param name="Face">Face item.</param>
/// <param name="Trail">Trail behind him.</param>
public readonly record struct Outfit(Suit Suit, Tie Tie, Hat Hat, Face Face, Trail Trail)
{
    /// <summary>What every politician owns from the start.</summary>
    public static Outfit Plain => new(Suit.Navy, Tie.Red, Hat.None, Face.Smile, Trail.None);
}

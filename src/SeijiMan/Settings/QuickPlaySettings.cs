using System;
using SeijiMan.Core;
using SeijiMan.Core.Stages;

namespace SeijiMan.Settings;

/// <summary>Speed of everybody in quick play.</summary>
public enum GameSpeed
{
    /// <summary>More time to think.</summary>
    Slow,

    /// <summary>The stage's own speed.</summary>
    Normal,

    /// <summary>Pure reflexes.</summary>
    Fast,
}

/// <summary>How hard the chasers try in quick play.</summary>
public enum ChaserLevel
{
    /// <summary>Slower and distracted.</summary>
    Calm,

    /// <summary>As in the career.</summary>
    Normal,

    /// <summary>Faster and almost never wrong.</summary>
    Relentless,
}

/// <summary>How long Parliamentary Immunity lasts in quick play.</summary>
public enum ImmunityLevel
{
    /// <summary>Under review: 60% of the stage's time.</summary>
    Short,

    /// <summary>As in the career.</summary>
    Normal,

    /// <summary>The supreme kind: 160% of the stage's time.</summary>
    Long,
}

/// <summary>
/// Choices of the quick play screen. They only affect quick play: career stages keep their own
/// rules, otherwise the stars could be earned the easy way.
/// </summary>
public sealed class QuickPlaySettings
{
    /// <summary>Fewest lives.</summary>
    public const int MinLives = 1;

    /// <summary>Most lives.</summary>
    public const int MaxLives = 5;

    /// <summary>Stage to play (only unlocked stages can be picked on screen).</summary>
    public StageId Stage { get; set; } = StageId.CityHall;

    /// <summary>Speed of the game.</summary>
    public GameSpeed Speed { get; set; } = GameSpeed.Normal;

    /// <summary>Chaser strength.</summary>
    public ChaserLevel Chasers { get; set; } = ChaserLevel.Normal;

    /// <summary>Length of the immunity.</summary>
    public ImmunityLevel Immunity { get; set; } = ImmunityLevel.Normal;

    /// <summary>Habeas corpus at the start.</summary>
    public int Lives { get; set; } = 3;

    /// <summary>Cash bags on or off.</summary>
    public bool Bags { get; set; } = true;

    /// <summary>Turns the menu choices into the numbers the run understands.</summary>
    /// <param name="stage">The chosen stage.</param>
    public RunRules ToRules(StageDefinition stage)
    {
        var rules = stage.Rules;
        return rules with
        {
            // Chaser speed is relative to the player's, so one number changes the whole pace.
            PlayerSpeed = rules.PlayerSpeed * Speed switch
            {
                GameSpeed.Slow => 0.8f,
                GameSpeed.Fast => 1.25f,
                _ => 1f,
            },
            Lives = Lives,
            BagIntervalSeconds = Bags ? rules.BagIntervalSeconds : 0f,
            ImmunitySeconds = rules.ImmunitySeconds * Immunity switch
            {
                ImmunityLevel.Short => 0.6f,
                ImmunityLevel.Long => 1.6f,
                _ => 1f,
            },
            ChaserSpeedFactor = rules.ChaserSpeedFactor * Chasers switch
            {
                ChaserLevel.Calm => 0.85f,
                ChaserLevel.Relentless => 1.08f,
                _ => 1f,
            },
            ChaserMistakeChance = Chasers switch
            {
                ChaserLevel.Calm => MathF.Min(0.6f, rules.ChaserMistakeChance * 1.6f),
                ChaserLevel.Relentless => rules.ChaserMistakeChance * 0.4f,
                _ => rules.ChaserMistakeChance,
            },
        };
    }

    /// <summary>Brings every value back into its valid range.</summary>
    public void Sanitize()
    {
        Stage = Enum.IsDefined(Stage) ? Stage : StageId.CityHall;
        Speed = Enum.IsDefined(Speed) ? Speed : GameSpeed.Normal;
        Chasers = Enum.IsDefined(Chasers) ? Chasers : ChaserLevel.Normal;
        Immunity = Enum.IsDefined(Immunity) ? Immunity : ImmunityLevel.Normal;
        Lives = Math.Clamp(Lives, MinLives, MaxLives);
    }
}

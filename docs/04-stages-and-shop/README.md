| 🇺🇸 [en](README.md) | 🇧🇷 [pt-BR](README.pt-BR.md) | 🤖 [ai](README.ai.md) |
|---|---|---|

# 4. Stages, stars and the shop

![Career screen](../media/images/career.png)

## One idea per stage

A new mechanic is learned best alone. Each stage adds one thing and keeps the previous ones easy
to recognize:

| Stage | New idea | Evidence | Par | Immunity | Stars to open |
|---|---|---|---|---|---|
| City Hall | None: the basics, with slow chasers | 2 | 1:20 | 7 s | 0 |
| Council | Tunnels and the prosecutor | 3 | 1:30 | 6.5 s | 1 |
| Public Works | Barriers that take turns every 5 s | 3 | 1:45 | 6 s | 3 |
| Customs | One-way belts and the patrol car | 3 | 1:35 | 5.5 s | 6 |
| Public Archive | A power cut | 4 | 1:40 | 5.5 s | 8 |
| The Palace | Everybody, with a second investigator | 3 | 1:45 | 4.5 s | 11 |

Stages are data (`Core/Stages/StageCatalog.cs`): a maze in text and a `RunRules` record.

![Stage introduction](../media/images/stage-intro.png)

## The decision at the heart of the game

Coins alone would make the player sweep the maze in any order. Evidence turns it into a plan:

- it can only be destroyed under immunity, which lasts a few seconds;
- the last coin **ends the stage at once**, so evidence cannot be left for later;
- decrees are reissued after 25 seconds, so a bad attempt is not the end.

"Do I take this decree now to survive, or save it for the folder across the maze?" is the
question every stage asks.

## Stars

| Star | Condition |
|---|---|
| Cleared | Collect every tax coin |
| Speedy | Finish within the par time |
| Clean | Leave no evidence |

Only the best result of each stage counts. Stages open by the **total** of stars, so a stuck
player can polish an earlier stage instead. The Palace needs 11 of the 15 stars before it.

## Score

| Source | Points |
|---|---|
| Tax coin | 10 |
| Cash bag | 300 |
| Chasers sent away in a row | 200, 400, 800, 1600 |
| Evidence destroyed / left | +400 / -250 |
| Clearing the stage | 1000 |
| Each second under par | 20 |
| Each habeas corpus left | 300 |

The last three count only when the stage is cleared. Worked example: $3,000 collected, one
folder left, 60 s with a par of 75 s and two lives: 3000 - 250 + 1000 + 15 x 20 + 2 x 300 =
**4,650 points**.

![Result screen](../media/images/result.png)

## Favors and the shop

A run pays 1 favor per 10 coins collected, 25 for clearing and 10 per star. Failing still pays,
so a stuck player keeps moving. The 32 items cost 5,510 favors in total. At about 55 favors per
run, the whole shop takes about 100 runs, or two to three hours. A test watches that number.

Cosmetics never change the rules, and resetting the career keeps them.

## Balance by simulation

`BalanceSimulator` plays complete runs without graphics. `PlayerBot` obeys the same rules as a
person; on every cell it looks for the cheapest route to something valuable, where cells near a
chaser are expensive.

| Bot | Wrong turns | Forgets to look at the chasers | Plans the evidence |
|---|---|---|---|
| Weak | 8% | 50% of the cells | No |
| Medium | 3% | 25% | Yes |
| Strong | Never | Never | Yes |

Runs cleared, and average stars, in 200 runs per stage and bot:

| Stage | Weak | Medium | Strong |
|---|---|---|---|
| City Hall | 91% (1.78) | 99% (2.49) | 100% (2.44) |
| Council | 45% (0.92) | 98% (2.59) | 100% (2.48) |
| Public Works | 24% (0.47) | 87% (2.38) | 99% (2.40) |
| Customs | 33% (0.67) | 76% (1.89) | 93% (2.29) |
| Public Archive | 18% (0.40) | 88% (2.55) | 99% (2.77) |
| The Palace | 1% (0.03) | 46% (1.33) | 94% (2.39) |

How to read it:

- The first stage is kind even to the weak bot, and the Palace is almost impossible for it.
- The medium bot, closest to an average player, goes from nearly always to about half.
- The strong bot never misses a chaser and has perfect reflexes, so its numbers are a ceiling,
  not a prediction.
- The Archive looks easier than its position because **bots see in the dark**. People do not.
- Public Works has a generous par because waiting for barriers takes time.

The first version was far too easy: even the weak bot cleared the Palace 88% of the time. Making the
bot overlook chasers exposed how much the game depended on perfect attention, and the speeds were
tuned again after that. `BalanceTests` repeats a 30-run version in every `dotnet test`.

These numbers come from bots. They do not replace playtests with people.

## Quick play

![Quick play](../media/images/quick-play.png)

Same stages, your rules: speed, chasers, immunity, lives and bags. It pays favors but no stars, so
the career keeps its meaning.

## Debug mode

In Debug builds, **F9** clears the stage (counting every coin) and **F10** gets you arrested for
good. Both go through the normal end of a run, so stars, favors and unlocks are recorded.

Previous: [3. How-to recipes](../03-how-to/README.md) · Next: [5. Audio](../05-audio/README.md)

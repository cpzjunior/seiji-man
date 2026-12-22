| 🇺🇸 [en](README.md) | 🇧🇷 [pt-BR](README.pt-BR.md) | 🤖 [ai](README.ai.md) |
|---|---|---|

# 2. Movement and the chase

![Seiji-Man in the Council, under immunity](../media/images/council.png)

## The game loop

MonoGame calls `Update` and `Draw` 60 times per second with a fixed step of 1/60 s. `StageRun`
also caps every step at 1/30 s: if the computer stalls, the game slows down instead of letting
somebody jump over a wall.

## Walking in corridors

Everybody in the maze is a `MazeWalker`: always on the line between the centers of two
neighboring cells. It stores the last center reached (`Cell`), a `Direction` and an `Offset` in
pixels. Decisions happen **only at centers**, which is why corridor games feel precise.

A frame rarely ends right on a center. At 200 pixels per second a frame moves 3.33 pixels, so
`Advance` walks to the center, asks for a direction and spends the rest of the step in it:

```csharp
var step = MathF.Min(left, StageMap.CellSize - Offset);
Offset += step;
left -= step;
```

Worked example: offset 38, step 3.33. Two pixels reach the center, the walker turns, and 1.33
pixels are walked in the new corridor. No center is skipped and nobody drifts off the line.

## Reading the player's mind

- **The last wish is kept.** A key tapped before the corner still turns there.
- **Two keys at once:** `Directions.Split` puts the one that turns first. Running right with
  right and up held means "turn up at the next opening, keep running until then".
- **Turning around is immediate**, even between two cells. It is an escape move and must not
  wait. The exception is a conveyor belt.

## Tunnels, belts and barriers

- `StageMap.Neighbor` joins the left and right edges, so a tunnel needs no special code: the
  cell to the left of column 0 is column 31. The art draws whoever is crossing on both sides.
- A step is refused if either cell has a belt pointing the other way. The same check stops
  people from getting on a belt backward.
- Barriers belong to two groups that take turns. A closed one only blocks *entering*, so nobody
  gets stuck inside.

## Finding the way: breadth-first search

Chasers need the shortest route to a cell. Every step costs the same, so exploring the maze in
growing circles already finds it: no weights and no heuristic (`MazePaths`).

```text
2 1 2 3        Each number is the distance from the start (0).
1 0 1 2        The first time a cell is reached is the shortest way to it,
2 # 2 3        and each cell remembers the FIRST step of its route.
```

The maze has 512 cells and a chaser searches only at junctions, so the cost is negligible.
Seiji-Man's own distance map is reused until he reaches another cell.

## Four personalities, one algorithm

All chasers share the search. What changes is the **goal**, and that is data in `ChaserCatalog`:

| Chaser | Goal | Speed | Weakness |
|---|---|---|---|
| Investigator | The cell where Seiji-Man is | 100% | Always behind you |
| Prosecutor | Up to 4 cells ahead of him | 97% | Turn around and she is lost |
| Auditor | The evidence closest to him; the man himself within 7 steps | 94% | Predictable |
| Patrol car | The cell where he is | 50% to 128% | Needs 1.1 s to speed up after a corner |

Speeds are relative to the stage's chaser speed. On a straight, the car is faster than
Seiji-Man; after two corners, it is far behind.

## Why it feels fair

A chaser that always takes the best way cannot be shaken off. Four rules leave room to breathe:

1. **No turning around** in a corridor. Passing behind a chaser is safe for a moment.
2. **Mistakes.** At a junction there is a chance (`ChaserMistakeChance`, 35% in City Hall and 8%
   in the Palace) of a random turn.
3. **Coffee breaks.** After some seconds of chase, everybody wanders around at 70% speed with
   a cup in hand. They still arrest anyone they bump into.
4. **Staggered release.** They leave the station one by one.

## The tables turn

Immunity changes the mood of every chaser on the street to `Fleeing`: they turn around, slow to
60% and choose the corridor farthest from you. Touching one sends it to a desk for a few
seconds; each one in a row pays double (200, 400, 800...). The car also flees, but cannot be
transferred. The last 1.8 seconds blink.

## Light in the archive

`LightCone` sends 41 rays per flashlight and stops them at walls. The renderer paints the
darkness on a separate image, *erases* it where light falls and lays the result over the maze,
so overlapping lights add up. Light is only visual: chasers always know where you are.

![The archive in the dark](../media/images/archive.png)

Previous: [1. Architecture](../01-architecture/README.md) · Next: [3. How-to recipes](../03-how-to/README.md)

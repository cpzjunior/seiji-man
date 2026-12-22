Loop: fixed 60 Hz; `StageRun` caps dt at 1/30 s. `MazeWalker` (Cell, Direction, Offset) moves between centers of neighboring 40-px cells; `Advance(distance, choose, arrived)` stops at each center, reports arrival, asks for a direction and spends the remaining distance, so no center is skipped.

Player input: `StageRun.Listen` keeps the last wish; `Directions.Split(wish, current)` returns up to two directions, the turning one first, ignoring a component below 40% of the larger; reversal is immediate between cells unless a belt or a closed barrier forbids it. `StageMap.Neighbor` wraps columns (tunnels). `StageMap.AllowsStep` rejects walls, the station (for the player) and any step against a belt on either cell; closed barriers block entry only. Belts multiply speed by 1.4 for everybody.

Search: `MazePaths.Explore` is a breadth-first search over 512 cells that stores distance and first step per cell; chasers forbid the reverse direction as first step. The player's distance field is cached until his cell or the barriers change.

Chasers (`ChaserCatalog`): Investigator targets the player cell (speed 1.0); Prosecutor targets up to 4 cells ahead (0.97); Auditor guards the evidence closest to the player while farther than 7 steps, else chases (0.94); PatrolCar chases with speed factor 1.28, dropping to 50% after a turn and recovering in 1.1 s, and cannot be transferred. States: Waiting, Chasing, OnBreak (random turns, 70% speed, still dangerous), Fleeing (60% speed, picks the neighbor farthest from the player), Transferred. Fairness: no reversal in corridors, `ChaserMistakeChance` at junctions, coffee breaks, staggered release (`ReleaseSeconds`).

Immunity sets every working chaser to Fleeing and reverses it; contact transfers it (200, doubling in a chain, for `TransferSeconds`). The coffee clock pauses during immunity.

Light: `LightCone.Trace` casts 41 rays over about 52 degrees; `Renderer.DrawDarkness` erases light from a dark overlay; purely visual, chasers always know the player's cell.

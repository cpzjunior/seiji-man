Stages (`StageCatalog`; evidence, par, immunity, stars to open): City Hall (2, 1:20, 7 s, 0) basics with slow investigator and auditor; Council (3, 1:30, 6.5 s, 1) tunnels and prosecutor; Public Works (3, 1:45, 6 s, 3) two alternating barrier groups every 5 s; Customs (3, 1:35, 5.5 s, 6) one-way belts and patrol car; Public Archive (4, 1:40, 5.5 s, 8) darkness, light radius 120 px, flashlights 260 px; The Palace (3, 1:45, 4.5 s, 11) five chasers, tunnels, barriers every 6 s, belts.

Core decision: evidence can only be destroyed under immunity and the last coin ends the stage at once; decrees reappear after 25 s.

Stars (`RunResult`): cleared, within par, no evidence left. `CareerProgress` keeps the best per stage and unlocks by total.

Score (`Scoring`): 10 per coin, 300 per bag, transfers 200 doubling per chain, evidence +400 destroyed or -250 left; only when cleared 1000 + 20 per second under par + 300 per life. Example: 3000 - 250 + 1000 + 300 + 600 = 4650.

Favors (`Favors.ForRun`): coins/10 + 25 if cleared + 10 per star. Shop: 32 items, 5510 favors, about 100 runs at 55 favors. Cosmetics only; separate save.

Balance: `BalanceSimulator` with `PlayerBot` (Dijkstra with danger costs). Profiles: weak 8% wrong turns, 50% oversight, no evidence planning; medium 3%, 25%, plans; strong none, plans. Clear rate (average stars) in 200 runs, weak / medium / strong: City Hall 91% (1.78) / 99% (2.49) / 100% (2.44); Council 45% (0.92) / 98% (2.59) / 100% (2.48); Public Works 24% (0.47) / 87% (2.38) / 99% (2.40); Customs 33% (0.67) / 76% (1.89) / 93% (2.29); Public Archive 18% (0.40) / 88% (2.55) / 99% (2.77); The Palace 1% (0.03) / 46% (1.33) / 94% (2.39). Bots see in the dark, so the Archive is harder for people; the strong bot is a ceiling. The first tuning was too easy (weak bot cleared the Palace 88% of the time) until bots could overlook chasers. `BalanceTests` guards the curve with 30-run checks. No human playtest data exists yet.

Quick play (`QuickPlaySettings.ToRules`): speed 80/100/125%, chaser level, immunity 60/100/160%, 1 to 5 lives, bags on or off; favors but no stars. Debug builds: F9 clears, F10 arrests, both through the normal end.

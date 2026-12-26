// Entry point. "using var" disposes the game (and its GPU/audio resources) when the window closes.
using var game = new SeijiMan.SeijiManGame(new SeijiMan.Platform.DesktopPlatform());
game.Run();

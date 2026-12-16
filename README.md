# Wriggle Pong

![Pong example](screenshot.png)

A small, polished Pong built with [Wriggle](https://github.com/Ibi-bit/Wriggle), a tiny C# 2D engine on Raylib-cs.

## What it teaches

- Scenes and switching with `Scenes.ChangeTo` (`TitleScene` <-> `GameScene`)
- Named input actions via `Controller.Rebind`, `Value` and `WasPressed`
- Drawing shapes and text that scale with the window
- Live tuning with ImGui sliders in `DrawDebugUI`

Open `Scenes/GameScene.cs` first; it holds the whole match in a few hundred lines.

## Controls

- **Title:** Space starts the match, Escape quits.
- **Match:** W / S moves the left paddle, Escape returns to the title.
- **After a win:** Space plays again (first to 7 wins).
- **Debug:** F1 ImGui demo, F2 debug window, F10 screenshot.

## Run

```bash
git clone --recurse-submodules https://github.com/Ibi-bit/Wriggle.Example.Pong.git
cd Wriggle.Example.Pong
dotnet run
```

`--recurse-submodules` is required so the engine module under `Modules/` comes along.

More about the engine: [Wriggle on GitHub](https://github.com/Ibi-bit/Wriggle) and the [Wriggle wiki](https://github.com/Ibi-bit/Wriggle/wiki).

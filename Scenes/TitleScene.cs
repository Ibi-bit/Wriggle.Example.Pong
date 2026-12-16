using System.Numerics;
using Raylib_cs;
using Wriggle.Core;

namespace WrigglePong.Scenes;

public sealed class TitleScene : Scene
{
    public override string Name => "Title";

    private const float Width = 800f;
    private const float Height = 600f;

    private bool _quitBound;

    public override void OnEnter()
    {
        Controller.Rebind("start", InputBinding.Keyboard(KeyboardKey.Space));
        // Bound once: rebinding while Esc is still held would count as a new press and quit.
        if (!_quitBound) Controller.Bind("quit", InputBinding.Keyboard(KeyboardKey.Escape));
        _quitBound = true;
    }

    public override void Update(float dt)
    {
        if (Controller.WasPressed("start")) Scenes.ChangeTo<GameScene>();
        if (Controller.WasPressed("quit")) Raylib.CloseWindow();
    }

    public override void Draw()
    {
        Raylib.BeginMode2D(CameraForWindow());

        Color faint = new(45, 50, 65, 255);
        Color muted = new(70, 80, 105, 255);
        Raylib.DrawRectangleLinesEx(new Rectangle(16f, 16f, Width - 32f, Height - 32f), 2f, faint);
        for (float y = 24f; y < Height - 24f; y += 36f)
            Raylib.DrawRectangleV(new Vector2(Width / 2f - 2f, y), new Vector2(4f, 18f), faint);
        Raylib.DrawRectangleV(new Vector2(40f, Height / 2f - 50f), new Vector2(14f, 100f), muted);
        Raylib.DrawRectangleV(new Vector2(Width - 54f, Height / 2f - 50f), new Vector2(14f, 100f), muted);

        DrawCenteredText("PONG", Width / 2f, 130f, 128, Color.White);
        DrawCenteredText("A tiny Wriggle example", Width / 2f, 290f, 22, Color.LightGray);

        float pulse = 0.6f + 0.4f * MathF.Sin((float)Raylib.GetTime() * 4f);
        DrawCenteredText("Press Space to start", Width / 2f, 380f, 28, new Color(135, 206, 250, (int)(pulse * 255)));
        DrawCenteredText("W / S to move   -   Esc to quit", Width / 2f, Height - 36f, 18, Color.Gray);

        Raylib.EndMode2D();
    }

    private static Camera2D CameraForWindow()
    {
        int width = Raylib.GetScreenWidth();
        int height = Raylib.GetScreenHeight();
        return new Camera2D
        {
            Offset = new Vector2(width, height) / 2f,
            Target = new Vector2(Width / 2f, Height / 2f),
            Zoom = MathF.Min(width / Width, height / Height),
        };
    }

    private static void DrawCenteredText(string text, float centerX, float y, int size, Color color)
    {
        int width = Raylib.MeasureText(text, size);
        Raylib.DrawText(text, (int)(centerX - width / 2f), (int)y, size, color);
    }
}

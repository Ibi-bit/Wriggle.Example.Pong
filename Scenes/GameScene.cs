using System.Numerics;
using ImGuiNET;
using Raylib_cs;
using Wriggle.Core;

namespace WrigglePong.Scenes;

// Your first scene. New to this? https://github.com/Ibi-bit/Wriggle/wiki
public sealed class GameScene : Scene
{
    public override string Name => "Game";

    private const float Width = 800f;
    private const float Height = 600f;
    private const float PaddleWidth = 14f;
    private const float PaddleHeight = 100f;
    private const float PaddleInset = 32f;
    private const float BallRadius = 9f;
    private const float PlayerSpeed = 520f;
    private const float MaxBounceAngle = MathF.PI / 3f;
    private const int WinningScore = 7;

    // Tweaked live from the ImGui debug window.
    private float _ballSpeed = 420f;
    private float _aiSpeed = 280f;

    private Vector2 _ball;
    private Vector2 _ballDirection;
    private float _leftY;
    private float _rightY;
    private int _playerScore;
    private int _aiScore;
    private string? _winner;

    public override void OnEnter()
    {
        Controller.Rebind("move", InputBinding.KeyboardAxis(KeyboardKey.W, KeyboardKey.S));
        Controller.Rebind("start", InputBinding.Keyboard(KeyboardKey.Space));
        Controller.Rebind("back", InputBinding.Keyboard(KeyboardKey.Escape));

        // Scene instances are cached, so reset the match every time we enter.
        ResetMatch();
    }

    private void ResetMatch()
    {
        _playerScore = 0;
        _aiScore = 0;
        _winner = null;
        _leftY = Height / 2f;
        _rightY = Height / 2f;
        Serve(Random.Shared.Next(2) == 0 ? -1 : 1);
    }

    private void Serve(int direction)
    {
        _ball = new Vector2(Width / 2f, Height / 2f);
        float angle = (Random.Shared.NextSingle() - 0.5f) * MaxBounceAngle;
        _ballDirection = new Vector2(direction * MathF.Cos(angle), MathF.Sin(angle));
    }

    public override void Update(float dt)
    {
        if (Controller.WasPressed("back"))
        {
            Scenes.ChangeTo<TitleScene>();
            return;
        }

        if (_winner is not null)
        {
            if (Controller.WasPressed("start")) ResetMatch();
            return;
        }

        // Player (left paddle).
        _leftY += Controller.Value("move") * PlayerSpeed * dt;
        _leftY = Math.Clamp(_leftY, PaddleHeight / 2f, Height - PaddleHeight / 2f);

        // Simple AI (right paddle): chase the ball, but slower than the ball.
        float aiStep = _aiSpeed * dt;
        if (_ball.Y < _rightY) _rightY = MathF.Max(_rightY - aiStep, _ball.Y);
        else _rightY = MathF.Min(_rightY + aiStep, _ball.Y);
        _rightY = Math.Clamp(_rightY, PaddleHeight / 2f, Height - PaddleHeight / 2f);

        _ball += _ballDirection * _ballSpeed * dt;

        // Bounce off the top and bottom walls.
        if (_ball.Y - BallRadius < 0f)
        {
            _ball.Y = BallRadius;
            _ballDirection.Y = MathF.Abs(_ballDirection.Y);
        }
        else if (_ball.Y + BallRadius > Height)
        {
            _ball.Y = Height - BallRadius;
            _ballDirection.Y = -MathF.Abs(_ballDirection.Y);
        }

        Rectangle leftPaddle = PaddleRect(PaddleInset, _leftY);
        Rectangle rightPaddle = PaddleRect(Width - PaddleInset - PaddleWidth, _rightY);

        if (_ballDirection.X < 0f && BallTouches(leftPaddle))
        {
            _ball.X = leftPaddle.X + leftPaddle.Width + BallRadius;
            BounceOffPaddle(leftPaddle, 1f);
        }
        else if (_ballDirection.X > 0f && BallTouches(rightPaddle))
        {
            _ball.X = rightPaddle.X - BallRadius;
            BounceOffPaddle(rightPaddle, -1f);
        }

        if (_ball.X + BallRadius < 0f)
        {
            _aiScore++;
            ScorePoint();
        }
        else if (_ball.X - BallRadius > Width)
        {
            _playerScore++;
            ScorePoint();
        }
    }

    private bool BallTouches(Rectangle paddle) =>
        _ball.X + BallRadius >= paddle.X &&
        _ball.X - BallRadius <= paddle.X + paddle.Width &&
        _ball.Y + BallRadius >= paddle.Y &&
        _ball.Y - BallRadius <= paddle.Y + paddle.Height;

    private void BounceOffPaddle(Rectangle paddle, float directionX)
    {
        float offset = (_ball.Y - (paddle.Y + paddle.Height / 2f)) / (paddle.Height / 2f);
        offset = Math.Clamp(offset, -1f, 1f);
        float angle = offset * MaxBounceAngle;
        _ballDirection = new Vector2(directionX * MathF.Cos(angle), MathF.Sin(angle));
    }

    private void ScorePoint()
    {
        if (_playerScore >= WinningScore) _winner = "Player wins!";
        else if (_aiScore >= WinningScore) _winner = "AI wins!";
        else Serve(Random.Shared.Next(2) == 0 ? -1 : 1);
    }

    private static Rectangle PaddleRect(float x, float centerY) =>
        new(x, centerY - PaddleHeight / 2f, PaddleWidth, PaddleHeight);

    public override void Draw()
    {
        Raylib.BeginMode2D(CameraForWindow());

        Color faint = new(45, 50, 65, 255);
        Raylib.DrawRectangleLinesEx(new Rectangle(16f, 16f, Width - 32f, Height - 32f), 2f, faint);
        for (float y = 24f; y < Height - 24f; y += 36f)
            Raylib.DrawRectangleV(new Vector2(Width / 2f - 2f, y), new Vector2(4f, 18f), faint);

        DrawCenteredText(_playerScore.ToString(), Width / 4f, 70f, 64, Color.SkyBlue);
        DrawCenteredText(_aiScore.ToString(), Width * 3f / 4f, 70f, 64, Color.Orange);
        DrawCenteredText("YOU", Width / 4f, 40f, 18, Color.Gray);
        DrawCenteredText("AI", Width * 3f / 4f, 40f, 18, Color.Gray);

        Raylib.DrawRectangleRec(PaddleRect(PaddleInset, _leftY), Color.SkyBlue);
        Raylib.DrawRectangleRec(PaddleRect(Width - PaddleInset - PaddleWidth, _rightY), Color.Orange);
        Raylib.DrawCircleV(_ball, BallRadius, Color.White);

        DrawCenteredText("W / S to move   -   Esc to title", Width / 2f, Height - 36f, 18, Color.Gray);
        DrawCenteredText("First to 7", Width / 2f, 24f, 18, Color.Gray);

        if (_winner is not null)
        {
            Raylib.DrawRectangle(0, 0, (int)Width, (int)Height, new Color(0, 0, 0, 170));
            DrawCenteredText(_winner, Width / 2f, 235f, 56, Color.White);
            DrawCenteredText("Press Space to play again", Width / 2f, 320f, 26, Color.SkyBlue);
        }

        Raylib.EndMode2D();
    }

    public override void DrawDebugUI()
    {
        ImGui.SetNextWindowPos(new Vector2(12f, 230f), ImGuiCond.FirstUseEver);
        if (ImGui.Begin("Pong", ImGuiWindowFlags.AlwaysAutoResize))
        {
            ImGui.SliderFloat("Ball speed", ref _ballSpeed, 200f, 900f);
            ImGui.SliderFloat("AI speed", ref _aiSpeed, 60f, 600f);
        }
        ImGui.End();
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

using WrigglePong.Core;

namespace WrigglePong;

internal static class Program
{
    private static void Main()
    {
        GameConfig config = GameConfig.Load();
        using Game game = new(config);
        game.Run();
    }
}

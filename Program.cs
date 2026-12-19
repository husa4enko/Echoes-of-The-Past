namespace Echoes_Of_The_Past;

public static class Program {
    public static void Main(string[] args) {
        using var game = new Core.Echoes_Of_The_PastGame();
        game.Run();
    }
}
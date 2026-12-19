namespace Echoes_Of_The_Past.Core.Mechanics;

public abstract class Puzzle {
    protected bool isSolved;

    public bool IsSolved() {
        return isSolved;
    }

    public abstract void Update();
}
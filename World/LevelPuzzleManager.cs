using System.Collections.Generic;
using Echoes_Of_The_Past.Core.Mechanics;

namespace Echoes_Of_The_Past.Core.World;

public class LevelPuzzleManager {
    private readonly List<Puzzle> puzzles = new List<Puzzle>();

    public void AddPuzzle(Puzzle puzzle) {
        puzzles.Add(puzzle);
    }

    public bool HasPuzzles() {
        return puzzles.Count > 0;
    }

    public void Update() {
        foreach (Puzzle puzzle in puzzles) {
            if (!puzzle.IsSolved()) {
                puzzle.Update();
            }
        }
    }

    public bool AllPuzzlesSolved() {
        if (puzzles.Count != 0) {
            foreach (Puzzle puzzle in puzzles) {
                if (!puzzle.IsSolved()) {
                    return false;
                }
            }
        }

        return true;
    }
    
    public T GetPuzzle<T>() where T : Puzzle {
        foreach (Puzzle puzzle in puzzles) {
            if (puzzle is T typedPuzzle) {
                return typedPuzzle;
            }
        }
        return null;
    }

    public void Clear() {
        puzzles.Clear();
    }
}
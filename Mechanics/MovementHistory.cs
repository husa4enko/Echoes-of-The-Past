using System.Collections.Generic;
using Echoes_Of_The_Past.Core.World;
using Microsoft.Xna.Framework;

namespace Echoes_Of_The_Past.Core.Mechanics;

public class MovementHistory {

    private readonly int delay;
    
    private List<Point> movementHistory;

    public MovementHistory(int delay) {
        this.delay = delay;
        movementHistory = new List<Point>();
        InitMovementHistory();
    }
    
    public void AddMovement(Point movement) {
        movementHistory.Add(movement);
        movementHistory.RemoveAt(0);
    }

    public Point GetMovement() {
        return movementHistory[0];
    }

    private void InitMovementHistory() {
        for (int i = 0; i < delay + 1; i++) {
            movementHistory.Add(new Point(0, 0));
        }
    }
    
    public void RemoveMovement() {
        movementHistory.RemoveAt(0);
    }

    public bool HasQueuedMovements() {
        return movementHistory.Count > 0;
    }
}
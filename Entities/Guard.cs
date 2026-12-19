using System;
using System.Numerics;
using Echoes_Of_The_Past.Core.Entities;
using Microsoft.Xna.Framework;

namespace Echoes_Of_The_Past.Entities;

public class Guard : Entity {
    private readonly int endX;
    private readonly int endY;
    private readonly int startX;
    private readonly int startY;

    private Point movementDirection;
    private Point oppositeMovementDirection;
    private Point nextMovement;

    private int seeingDistance;

    public Guard(int startX, int startY, int endX, int endY, int seeingDistance) : base(startX, startY) {
        this.endX = endX;
        this.endY = endY;
        this.startX = startX;
        this.startY = startY;

        movementDirection = new Point(
            Math.Sign(endX - startX),
            Math.Sign(endY - startY)
        );

        oppositeMovementDirection = new Point(
            -movementDirection.X,
            -movementDirection.Y
        );

        nextMovement = movementDirection;
        this.seeingDistance = seeingDistance;
    }

    public override void MoveTo(int moveToX, int moveToY) {
        base.MoveTo(moveToX, moveToY);

        if ((x == endX && y == endY) || (x == startX && y == startY)) {
            Point temp = movementDirection;
            movementDirection = oppositeMovementDirection;
            oppositeMovementDirection = temp;
        }

        nextMovement = movementDirection;
    }

    public bool CanSee(int targetX, int targetY) {
        int dx = targetX - GetX();
        int dy = targetY - GetY();

        int forward;
        int side;

        if (movementDirection.X != 0) {
            forward = dx * movementDirection.X;
            side = Math.Abs(dy);
        } else {
            forward = dy * movementDirection.Y;
            side = Math.Abs(dx);
        }

        return forward >= 1 && forward <= seeingDistance && side <= forward;
    }

    public Point GetNextMovement() {
        return nextMovement;
    }

    public int GetNextX() {
        return GetX() + nextMovement.X;
    }

    public int GetNextY() {
        return GetY() + nextMovement.Y;
    }

    public void SetSeeingDistance(int distance) {
        seeingDistance = distance;
    }
}
using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Vector2 = System.Numerics.Vector2;

namespace Echoes_Of_The_Past.Core.Entities;

public abstract class Entity {
    protected int x;
    protected int y;

    protected Vector2 drawPosition;
    protected Vector2 startPosition;
    protected Vector2 targetPosition;
    
    protected Texture2D entityTexture;

    protected float movementProgress;
    protected float movementDuration;

    protected const float MovementDuration = 0.15f;

    public Entity(int x, int y) {
        this.x = x;
        this.y = y;

        drawPosition = new Vector2(x, y);
        startPosition = drawPosition;
        targetPosition = drawPosition;

        movementProgress = 1f;
    }

    public virtual void MoveTo(int x, int y) {
        this.x = x;
        this.y = y;

        startPosition = drawPosition;
        targetPosition = new Vector2(x, y);
        movementProgress = 0f;
    }

    public void SetPosition(int newX, int newY) {
        x = newX;
        y = newY;

        drawPosition = new Vector2(newX, newY);
        startPosition = drawPosition;
        targetPosition = drawPosition;

        movementProgress = 1f;
    }

    public void UpdateMovement(GameTime gameTime) {
        if (movementProgress >= 1f)
            return;

        movementProgress += (float)gameTime.ElapsedGameTime.TotalSeconds
                            / MovementDuration;

        movementProgress = Math.Min(movementProgress, 1f);

        drawPosition = Vector2.Lerp(
            startPosition,
            targetPosition,
            movementProgress
        );
    }

    public Vector2 GetDrawPosition() {
        return drawPosition;
    }

    public void SetTexture(Texture2D texture) {
        this.entityTexture = texture;
    }

    public Texture2D GetTexture() {
        return entityTexture;
    }

    public int GetX() {
        return this.x;
    }
    
    public int GetY() {
        return this.y;
    }
}
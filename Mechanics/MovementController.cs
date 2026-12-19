using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;

namespace Echoes_Of_The_Past.Core.Controllers;

public class MovementController {
    private KeyboardState previousKeyboardState;

    public Point GetMovement(KeyboardState keyboardState) {
        Point movement = Point.Zero;

        if (keyboardState.IsKeyDown(Keys.W) &&
            previousKeyboardState.IsKeyUp(Keys.W)) {
            movement = new Point(0, -1);
        } else if (keyboardState.IsKeyDown(Keys.S) &&
                   previousKeyboardState.IsKeyUp(Keys.S)) {
            movement = new Point(0, 1);
        } else if (keyboardState.IsKeyDown(Keys.A) &&
                   previousKeyboardState.IsKeyUp(Keys.A)) {
            movement = new Point(-1, 0);
        } else if (keyboardState.IsKeyDown(Keys.D) &&
                   previousKeyboardState.IsKeyUp(Keys.D)) {
            movement = new Point(1, 0);
        }

        return movement;
    }

    public Point GetLookingDirection(KeyboardState keyboardState) {
        Point direction = Point.Zero;

        if (keyboardState.IsKeyDown(Keys.Up)) {
            direction = new Point(0, -1);
        } else if (keyboardState.IsKeyDown(Keys.Down)) {
            direction = new Point(0, 1);
        } else if (keyboardState.IsKeyDown(Keys.Left)) {
            direction = new Point(-1, 0);
        } else if (keyboardState.IsKeyDown(Keys.Right)) {
            direction = new Point(1, 0);
        }

        return direction;
    }

    public void UpdateKeyboardState(KeyboardState keyboardState) {
        previousKeyboardState = keyboardState;
    }
}
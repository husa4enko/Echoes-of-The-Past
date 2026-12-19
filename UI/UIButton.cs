namespace Echoes_Of_The_Past.Core.UI;

using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

public class UIButton {
    private readonly Rectangle bounds;
    public readonly string text;
    public readonly SpriteFont font;
    public readonly SpriteBatch spriteBatch;
    public Texture2D texture;
    
    private Color colour;
    
    private MouseState currentMouseState;

    public UIButton(Rectangle bounds, string text, SpriteFont font, SpriteBatch spriteBatch, Texture2D texture) {
        this.bounds = bounds;
        this.text = text;
        this.font = font;
        this.spriteBatch = spriteBatch;
        this.texture = texture;
        this.colour = Color.White;
        this.currentMouseState = Mouse.GetState();
    }

        public bool Update() {
            MouseState mouseState = Mouse.GetState();
            bool clicked = mouseState.LeftButton == ButtonState.Pressed &&
                           currentMouseState.LeftButton == ButtonState.Released &&
                           bounds.Contains(mouseState.Position);
            currentMouseState = mouseState;
            return clicked;
        }

    public void Draw() {
        spriteBatch.Draw(texture, bounds, colour);
        Vector2 textSize = font.MeasureString(text);
        Vector2 textPosition = new Vector2(bounds.Center.X - textSize.X / 2, bounds.Center.Y - textSize.Y / 2);
        spriteBatch.DrawString(font, text, textPosition, colour);
    }

    public void SetTexture(Texture2D newTexture) {
        texture = newTexture;
    }

    public void SetColour(Color colour) {
        this.colour = colour;
    }
    
    public Rectangle GetBounds() {
        return bounds;
    }

}
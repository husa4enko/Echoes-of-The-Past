using System;
using System.Net.Mime;
using Echoes_Of_The_Past.Core.UI;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Audio;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

namespace Echoes_Of_The_Past.Core.Screens;

public class GameOverScreen : Screen {
    private readonly GraphicsDevice graphicsDevice;
    private readonly SpriteBatch spriteBatch;
    private readonly Texture2D screenTexture;

    private readonly Action exit;
    private readonly Action tryAgain;
    
    private readonly Texture2D[] buttonTextures;
    private readonly Texture2D[] titleTextures;
    
    private readonly SpriteFont font;
    
    private UIButton mainMenuButton;
    private UIButton tryAgainButton;

    private Rectangle titleUpper;
    private Rectangle titleMiddle;
    private Rectangle titleLower;
    
    public GameOverScreen(GraphicsDevice graphicsDevice, SpriteBatch spriteBatch, Texture2D screenTexture, Texture2D[] buttonTextures, Texture2D[] titleTextures, Action exit, Action tryAgain, SpriteFont font) {
        this.graphicsDevice = graphicsDevice;
        this.spriteBatch = spriteBatch;
        this.screenTexture = screenTexture;
        this.buttonTextures = buttonTextures;
        this.titleTextures = titleTextures;
        this.exit = exit;
        this.tryAgain = tryAgain;
        this.font = font;

        InitializeButtons();
        InitializeTitle();
    }

    public override void Draw() {
        spriteBatch.Begin();
        spriteBatch.Draw(screenTexture, new  Rectangle(0,0, graphicsDevice.Viewport.Width, graphicsDevice.Viewport.Height),  Color.White);
        spriteBatch.End();
        DrawButtons();
        DrawTitle();
    }

    private void DrawButtons() {
        spriteBatch.Begin();
        mainMenuButton.Draw();
        tryAgainButton.Draw();
        spriteBatch.End();
    }

    private void DrawTitle() {
        spriteBatch.Begin();
        spriteBatch.Draw(titleTextures[0], titleUpper, Color.White);
        spriteBatch.Draw(titleTextures[1], titleMiddle, Color.White);
        spriteBatch.Draw(titleTextures[2], titleLower, Color.White);
        spriteBatch.End();
    }

    public override void Update(GameTime gameTime) {
        if (mainMenuButton.Update()) {
            exit();
        }

        if (tryAgainButton.Update()) {
            tryAgain();
        }
    }

    private void InitializeButtons() {
        int centerX = screenTexture.Width / 2;
        int centerY = screenTexture.Height / 2;
        mainMenuButton = new UIButton(new Rectangle(centerX - centerX / 6, centerY, 330, 72), "", font, spriteBatch, buttonTextures[0]);
        tryAgainButton = new UIButton(new Rectangle(centerX - centerX / 6, centerY + centerY / 3, 330, 72), "", font, spriteBatch, buttonTextures[1]);
    }

    private void InitializeTitle() {
        int centerX = screenTexture.Width / 2;
        int centerY = screenTexture.Height / 2;

        titleUpper = new Rectangle(
            centerX - 648 / 2,
            centerY / 3 - 300 / 2,
            648,
            102
        );

        titleMiddle = new Rectangle(
            centerX - 1869 / 2,
            centerY / 3 - 63 / 2,
            1869,
            63
        );

        titleLower = new Rectangle(
            centerX - 1173 / 2,
            centerY / 2 - 50 / 2,
            1173,
            60
        );
    }

}
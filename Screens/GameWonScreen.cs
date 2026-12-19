using System;
using Echoes_Of_The_Past.Core.UI;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Audio;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

namespace Echoes_Of_The_Past.Core.Screens;

public class GameWonScreen : Screen{
    private readonly GraphicsDevice graphicsDevice;
    private readonly SpriteBatch spriteBatch;
    private readonly Texture2D screenTexture;
    private readonly SpriteFont gameFont;

    private readonly Action toMainMenu;
    private readonly Action playAgain;
    
    private readonly Texture2D[] buttonTextures;
    private readonly Texture2D[] titleTextures;
    
    private UIButton mainMenuButton;
    private UIButton playAgainButton;
    
    private Rectangle titleUpper;
    private Rectangle titleLower;
    
    public GameWonScreen(GraphicsDevice graphicsDevice, SpriteBatch spriteBatch, Texture2D screenTexture, Texture2D[] buttonTextures, Texture2D[] titleTextures, SpriteFont gameFont, Action toMainMenu, Action playAgain) {
        this.graphicsDevice = graphicsDevice;
        this.spriteBatch = spriteBatch;
        this.screenTexture = screenTexture;
        this.gameFont = gameFont;
        this.toMainMenu = toMainMenu;
        this.playAgain = playAgain;
        
        this.buttonTextures = buttonTextures;
        this.titleTextures = titleTextures;

        InitializeButtons();
        InitializeTitle();
    }

    public override void Draw() {
        spriteBatch.Begin();
        spriteBatch.Draw(screenTexture, new  Rectangle(0,0, graphicsDevice.Viewport.Width, graphicsDevice.Viewport.Height),  Color.White);
        spriteBatch.End();
        
        DrawTitle();
        DrawButtons();
    }

    private void DrawTitle() {
        spriteBatch.Begin();
        spriteBatch.Draw(titleTextures[0], titleUpper, Color.White);
        spriteBatch.Draw(titleTextures[1], titleLower, Color.White);
        spriteBatch.End();
    }

    private void DrawButtons() {
        spriteBatch.Begin();
        mainMenuButton.Draw();
        playAgainButton.Draw();
        spriteBatch.End();
    }

    public override void Update(GameTime gameTime) {
        if (mainMenuButton.Update()) {
            toMainMenu();
        }

        if (playAgainButton.Update()) {
            playAgain();
        }
    }

    private void InitializeButtons() {
        int centerX = screenTexture.Width / 2;
        int centerY = screenTexture.Height / 2;
        mainMenuButton = new UIButton(new Rectangle(centerX - centerX / 6, centerY, 330, 72), "", gameFont, spriteBatch, buttonTextures[0]);
        playAgainButton = new UIButton(new Rectangle(centerX - centerX / 6, centerY + centerY / 3, 330, 72), "", gameFont, spriteBatch, buttonTextures[1]);
    }
    
    private void InitializeTitle() {
        int centerX = screenTexture.Width / 2;
        int centerY = screenTexture.Height / 2;

        titleUpper = new Rectangle(
            centerX - 1173 / 2,
            centerY / 3 - 200 / 2,
            1173,
            84
        );

        titleLower = new Rectangle(
            centerX - 1230 / 2,
            centerY / 2 - 100 / 2,
            1230,
            45
        );
    }
}
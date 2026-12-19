using System;
using Echoes_Of_The_Past.Core.UI;

namespace Echoes_Of_The_Past.Core.Screens;

using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

public class TitleScreen : Screen{
    private readonly GraphicsDevice  graphicsDevice;
    private readonly SpriteBatch spriteBatch;
    private readonly SpriteFont gameFont;
    private readonly Echoes_Of_The_PastGame game;
    
    private readonly Texture2D[] buttonTextures;
    private readonly Texture2D backgroundTexture;
    private readonly Texture2D titleTexture;
    
    private readonly UIButton startUiButton;
    private readonly UIButton quitUiButton;
    private UIButton continueUiButton;

    private readonly Action startGame;
    private readonly Action continueGame;
    private readonly Action quitGame;

    private readonly int centerX;
    private readonly int centerY;

    public TitleScreen(GraphicsDevice graphicsDevice, SpriteBatch spriteBatch, SpriteFont gameFont, Texture2D[] buttonTextures, Texture2D backgroundTexture, Texture2D titleTexture, Action startGame, Action continueGame, Action quitGame, Echoes_Of_The_PastGame game) {
        this.graphicsDevice = graphicsDevice;
        this.spriteBatch = spriteBatch;
        this.gameFont = gameFont;
        
        this.buttonTextures = buttonTextures;
        this.backgroundTexture = backgroundTexture;
        this.titleTexture = titleTexture;
        
        this.startGame = startGame;
        this.continueGame = continueGame;
        this.quitGame = quitGame;
        this.game = game;
        
        int buttonWidth = 330;
        int buttonHeight = 72;
        int buttonSpacing = 48;

        centerX = graphicsDevice.Viewport.Width / 2;
        centerY = graphicsDevice.Viewport.Height / 2;

        int totalHeight = buttonHeight * 3 + buttonSpacing * 2;
        int startY = centerY - totalHeight / 2 - centerY / 25;

        continueUiButton = new UIButton(
            new Rectangle(
                centerX - buttonWidth / 2,
                startY,
                buttonWidth,
                buttonHeight),
            "",
            gameFont,
            spriteBatch,
            buttonTextures[0]);
        
        continueUiButton.SetColour(Color.DimGray);

        startUiButton = new UIButton(
            new Rectangle(
                centerX - buttonWidth / 2,
                startY + buttonHeight + buttonSpacing,
                buttonWidth,
                buttonHeight),
            "",
            gameFont,
            spriteBatch,
            buttonTextures[1]);
        
        quitUiButton = new UIButton(
            new Rectangle(
                centerX - buttonWidth / 2,
                startY + (buttonHeight + buttonSpacing) * 2,
                buttonWidth,
                buttonHeight),
            "",
            gameFont,
            spriteBatch,
            buttonTextures[2]);
    }

    public override void Update(GameTime gameTime) {
        if (startUiButton.Update()) {
            continueUiButton.SetColour(Color.White);
            startGame();
        }

        if (continueUiButton.Update() && game.HasGameStarted()) {
            continueGame();
        }

        if (quitUiButton.Update()) {
            quitGame();
        }
    }
    
    public override void Draw() {
        
        spriteBatch.Begin();
        
        spriteBatch.Draw(backgroundTexture, new  Rectangle(0,0, graphicsDevice.Viewport.Width, graphicsDevice.Viewport.Height),  Color.White);
        
        float titleScale = 1f;

        Vector2 titlePosition = new Vector2(
            centerX - titleTexture.Width * titleScale / 2f,
            centerY / 3f - titleTexture.Height * titleScale / 2f
        );

        spriteBatch.Draw(
            titleTexture,
            titlePosition,
            null,
            Color.White,
            0f,
            Vector2.Zero,
            titleScale,
            SpriteEffects.None,
            0f
        );
        
        continueUiButton.Draw();
        startUiButton.Draw();
        quitUiButton.Draw();
        
        spriteBatch.End();
    }

    public void GameLost() {
        continueUiButton.SetColour(Color.DimGray);
    }
}
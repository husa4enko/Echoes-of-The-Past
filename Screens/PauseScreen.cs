using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

namespace Echoes_Of_The_Past.Core.Screens;

public class PauseScreen : Screen {
    
    private readonly GraphicsDevice graphicsDevice;
    private readonly SpriteBatch spriteBatch;
    private readonly SpriteFont gameFont;
    private readonly Texture2D screenTexture;
    
    private readonly Action startGame;      //TODO redundant?
    private readonly Action continueGame;
    private readonly Action quitGame;
    private readonly Action toMainMenu;
    private readonly Action openPauseScreen;
    
    private KeyboardState previousKeyboardState;

    public PauseScreen(GraphicsDevice graphicsDevice, SpriteBatch spriteBatch, SpriteFont gameFont, Action continueGame, Action toMainMenu, Action quitGame, Action openPauseScreen) {
        this.graphicsDevice = graphicsDevice;
        this.spriteBatch = spriteBatch;
        this.gameFont = gameFont;
        this.continueGame = continueGame;
        this.quitGame = quitGame;
        this.toMainMenu = toMainMenu;
        this.openPauseScreen = openPauseScreen;
        
        this.screenTexture = new Texture2D(graphicsDevice, 1, 1);
        this.screenTexture.SetData(new[] { Color.White });
    }
    public override void Draw() {
        spriteBatch.Begin(blendState: BlendState.AlphaBlend);
        spriteBatch.Draw(
            screenTexture,
            new Rectangle(0, 0, graphicsDevice.Viewport.Width, graphicsDevice.Viewport.Height),
            new Color(10, 10, 10, 1));
        spriteBatch.End();
    }

    public override void Update(GameTime gameTime) {
        KeyboardState currentKeyboardState = Keyboard.GetState();

        bool escapePressed =
            currentKeyboardState.IsKeyDown(Keys.Escape) &&
            previousKeyboardState.IsKeyUp(Keys.Escape);

        if (escapePressed) {
            continueGame();
        }

        previousKeyboardState = currentKeyboardState;
    }


    public void Open() {
        previousKeyboardState = Keyboard.GetState();
        openPauseScreen();
    }
}
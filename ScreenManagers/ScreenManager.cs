namespace Echoes_Of_The_Past.Core.ScreenManagers;

using Microsoft.Xna.Framework;
using Echoes_Of_The_Past.Core.Screens;

public class ScreenManager {
    private Screen currentScreen;

    public ScreenManager() {
    }

    public void SetScreen(Screen screen) {
        this.currentScreen = screen;
    }

    public void Update(GameTime gameTime) {
        currentScreen?.Update(gameTime);
    }

    public void Draw() {
        currentScreen?.Draw();
    }
}
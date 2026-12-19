using Microsoft.Xna.Framework;

namespace Echoes_Of_The_Past.Core.Screens;

public abstract class Screen {
    public abstract void Draw();
    public abstract void Update(GameTime gameTime);
    
}
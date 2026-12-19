namespace Echoes_Of_The_Past.Core.World;

public class FloorButton {
    private bool isPressed;
    private bool hasObjectOnTop;

    private readonly int x;
    private readonly int y;

    public FloorButton(int x, int y) {
        this.isPressed = false;
        this.x = x;
        this.y = y;
    }
    
    public bool IsPressed() {
        return isPressed;
    }

    public void PressButton() {
        this.isPressed = true;
        int debug = 0;
    }

    public void PressWithBox() {
        this.hasObjectOnTop = true;
        this.isPressed = true;
    }

    public void ReleaseWithBox() {
        this.isPressed = false;
        this.hasObjectOnTop = false;
    }

    public void ReleaseButton() {
        this.isPressed = false;
        int debug = 0;
    }

    public bool HasBoxOn () {
        return hasObjectOnTop;
    }

    public int GetX() {
        return x;
    }
    public int GetY() {
        return y;
    }
}
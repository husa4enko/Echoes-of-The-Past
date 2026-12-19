using System.Collections.Generic;
using System.IO.Pipelines;
using Echoes_Of_The_Past.Core.World;

namespace Echoes_Of_The_Past.Core.Mechanics;

public class FloorButtonPuzzle : Puzzle {
    private List<FloorButton> buttons;

    public FloorButtonPuzzle() {
        this.buttons = new List<FloorButton>();
    }

    public void AddButton(FloorButton button) {
        buttons.Add(button);
    }

    public void UpdateButtons() {
        foreach (FloorButton button in buttons) {
            if (!button.HasBoxOn()) {
                button.ReleaseButton();
            }
        }
        Update();
    }
    
    public override void Update() {
        foreach (FloorButton button in buttons) {
            if (!button.IsPressed()) {
                isSolved = false;
                int debug = 0;
                return;
            }
        }
        isSolved = buttons.Count > 0;
    }

    public FloorButton GetButton(int x, int y) {
        foreach (FloorButton button in buttons) {
            if (button.GetX() == x && button.GetY() == y) {
                return button;
            }
        }
        return null;
    }
}
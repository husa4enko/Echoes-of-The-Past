using System;
using System.Collections.Generic;
using System.Linq;
using Echoes_Of_The_Past.Core.Mechanics;
using Echoes_Of_The_Past.Core.Mechanics.Interactibles;
using Echoes_Of_The_Past.Entities;
using Microsoft.VisualBasic.CompilerServices;
using Microsoft.Xna.Framework.Graphics;

namespace Echoes_Of_The_Past.Core.World;

public class Level {

    private TileType[,] tiles;
    private TileType[,] activeTiles;
    private int width;
    private int height;
    
    private int playerX;
    private int playerY;
    private int phantomX;
    private int phantomY;
    private int guardStartingX;
    private int guardStartingY;
    private int guardEndingX;
    private int guardEndingY;

    private int initialPlayerTextureNum;
    private int initialPhantomTextureNum;
    private int initialGuardTextureNum;

    private Texture2D levelTexture;
    
    private int phantomDelay;
    
    private readonly LevelPuzzleManager puzzleManager;
    private readonly List<Box> boxes;

    private bool hasGuard = true;

    private int guardSeeingDistance;
    
    private readonly string levelLayout;

    public Level(string levelLayout) {
        this.levelLayout = levelLayout;
        puzzleManager = new LevelPuzzleManager();
        boxes = new List<Box>();
        BuildLevel(levelLayout);
    }

    public void SetTexture(Texture2D texture) {
        this.levelTexture = texture;
    }

    public Texture2D GetTexture() {
        return levelTexture;
    }

    public TileType GetTile(int x, int y) {
        return tiles[x, y];
    }

    public int GetWidth() {
        return width;
    }

    public int GetHeight() {
        return height;
    }

    public int GetPlayerX() {
        return playerX;
    }
    
    public int GetPlayerY() {
        return playerY;
    }

    public int GetPhantomX() {
        return phantomX;
    }
    
    public int GetPhantomY() {
        return phantomY;
    }

    public int GetPhantomDelay() {
        return phantomDelay;
    }

    public int IsWalkable(int x, int y) {
        switch (x) {
            case >= 0 when x < width && y >= 0 && y < height && activeTiles[x, y] == TileType.Floor:
                return 1;   //Return 1 if walkable
            case >= 0 when x < width && y >= 0 && y < height && activeTiles[x, y] == TileType.Wall:
                return 0;   //Return 0 if is not walkable
            case >= 0 when x < width && y >= 0 && y < height && activeTiles[x, y] == TileType.Button:
                return 2;   //Return 2 if a button
            case >= 0 when x < width && y >= 0 && y < height && activeTiles[x, y] == TileType.Box:
                return 4;   //Return 4 if a box
            case >= 0 when x < width && y >= 0 && y < height && activeTiles[x, y] == TileType.Door:
                return 3;   //Return 3 if a door
            case >= 0 when x < width && y >= 0 && y < height && activeTiles[x, y] == TileType.GameLostButton:
                return 6;   //Return 6 if is GameLostButton
            case >= 0 when x < width && y >= 0 && y < height && activeTiles[x, y] == TileType.GameWonButton:
                return 7;   //Return 7 if is GameWonButton
            default:
                return 5;   //Return 5 if is an Easter Egg Door
        }
    }

    private void BuildLevel(string levelLayout) {
        string[] lines = levelLayout
            .TrimEnd('\r', '\n')
            .Split(new[] { "\r\n", "\n", "\r" }, StringSplitOptions.None);
        string firstRow = lines[0];                 //The first row is being separately assigned as a variable
        string[] rows = lines.Skip(1).ToArray();    //The main rows[] array is being created without the first row
        
        CreatePuzzles(firstRow);                    //Then the first row is being sent to the CreatePuzzles method
        
        bool guardDone = false;

        height = rows.Length - 1;
        width = 0;

        foreach (string row in rows) {
            width = Math.Max(width, row.TrimEnd('\r').Length);
        }

        tiles = new TileType[width, height];
        activeTiles = new TileType[width, height];
        
        for (int y = 0; y < height; y++) {
            string row = rows[y].TrimEnd('\r');
            for (int x = 0; x < row.Length; x++) {
                switch (row[x]) {
                    case 'W':
                        tiles[x, y] = TileType.Wall;
                        activeTiles[x, y] = TileType.Wall;
                        break;
                    
                    case 'F':
                        tiles[x, y] = TileType.Floor;
                        activeTiles[x, y] = TileType.Floor;
                        break;
                    case 'B':
                        tiles[x, y] = TileType.Button;
                        activeTiles[x, y] = TileType.Button;
                        FloorButtonPuzzle puzzle = puzzleManager.GetPuzzle<FloorButtonPuzzle>();
                        puzzle.AddButton(new FloorButton(x, y));
                        break;
                    
                    case 'X':
                        tiles[x, y] = TileType.Floor;
                        activeTiles[x, y] = TileType.Box;
                        boxes.Add(new Box(x, y));
                        break;
                    case 'D':
                        tiles[x, y] = TileType.Door;
                        activeTiles[x, y] = TileType.Door;
                        break;
                    
                    case 'P':
                        tiles[x, y] = TileType.Floor;
                        activeTiles[x, y] = TileType.Floor;
                        playerX = x;
                        playerY = y;
                        phantomX = x;
                        phantomY = y;
                        break;
                    case 'p':
                        tiles[x, y] = TileType.Floor;
                        activeTiles[x, y] = TileType.Floor;
                        playerX = x;
                        playerY = y;
                        break;
                    case 'G':
                        tiles[x, y] = TileType.Floor;
                        activeTiles[x, y] = TileType.Floor;
                        phantomX = x;
                        phantomY = y;
                        break;
                    case 'g':
                        guardStartingX = x;
                        guardStartingY = y;
                        break;
                    case 'f':
                        guardEndingX = x;
                        guardEndingY = y;
                        break;
                    case 'E':
                        tiles[x,y] = TileType.EasterEggDoor;
                        activeTiles[x, y] = TileType.EasterEggDoor;
                        break;
                    case '™':
                        tiles[x,y] = TileType.GameWonButton;
                        activeTiles[x, y] = TileType.GameWonButton;
                        break;
                    case 'Ž':
                        tiles[x,y] = TileType.GameLostButton;
                        activeTiles[x, y] = TileType.GameLostButton;
                        break;
                    default:
                        break;
                }
            }
        }

        int[] lastRowArgs = new int[5];
        string[] temp = rows[rows.Length - 1].Split(' ');
        for (int i = 0; i < lastRowArgs.Length; i++) {
            lastRowArgs[i] = int.Parse(temp[i]);
        }
        
        phantomDelay = lastRowArgs[0];
        initialPlayerTextureNum = lastRowArgs[1];
        initialPhantomTextureNum = lastRowArgs[2];
        initialGuardTextureNum =  lastRowArgs[3];
        guardSeeingDistance = lastRowArgs[4];
        if (initialGuardTextureNum == 0) {
            hasGuard = false;
        } else {
            hasGuard = true;        //TODO Probably redundant
        }
    }
    
    private void CreatePuzzles(string puzzleConfig) {
        puzzleManager.Clear();
        string[] puzzleCounts = puzzleConfig.Split(' ');

        for (int i = 0; i < puzzleCounts.Length; i++) {
            int count = int.Parse(puzzleCounts[i]);

            switch (i) {            //The switch statement as well as other redundant for now logic is left as a template for future scaling
                case 0:
                    for (int j = 0; j < count; j++) {
                        puzzleManager.AddPuzzle(new FloorButtonPuzzle());
                    }
                    break;
            }
        }
    }
    
    public LevelPuzzleManager GetPuzzleManager() {
        return puzzleManager;
    }

    public Box GetBox(int x, int y) {
        foreach (Box box in boxes) {
            if (box.GetX() == x && box.GetY() == y) {
                return box;
            }
        }
        return null;
    }

    public List<Box> GetBoxes() {
        return boxes;
    }

    public bool HasBoxes() {
        return boxes.Count > 0;
    }

    public void MoveBox(int BoxX, int BoxY, int MovX, int MovY) {
        Box box = GetBox(BoxX, BoxY);
        box.MoveTo(BoxX + MovX, BoxY + MovY);
        activeTiles[BoxX, BoxY] = TileType.Floor;
        activeTiles[BoxX + MovX, BoxY + MovY] = TileType.Box;
    }

    public void PressButton(int x, int y) {
        FloorButtonPuzzle buttonPuzzle = puzzleManager.GetPuzzle<FloorButtonPuzzle>();
        if (buttonPuzzle != null) {
            FloorButton button = buttonPuzzle.GetButton(x, y);
            button.PressButton();
            buttonPuzzle.Update();
        }
    }

    public void PressButtonWithBox(int x, int y) {
        FloorButtonPuzzle buttonPuzzle = puzzleManager.GetPuzzle<FloorButtonPuzzle>();
        if (HasBoxes() && buttonPuzzle != null) {
            FloorButton button = buttonPuzzle.GetButton(x, y);
            button.PressWithBox();
            buttonPuzzle.Update();
        }
    }

    public void ReleaseButton(int x, int y) {
        FloorButtonPuzzle buttonPuzzle = puzzleManager.GetPuzzle<FloorButtonPuzzle>();
        FloorButton button = buttonPuzzle.GetButton(x, y);
        button.ReleaseButton();
        buttonPuzzle.Update();
    }
    
    public void ReleaseButtonWithBox(int x, int y) {
        FloorButtonPuzzle buttonPuzzle = puzzleManager.GetPuzzle<FloorButtonPuzzle>();
        if (HasBoxes() && buttonPuzzle != null) {
            FloorButton button = buttonPuzzle.GetButton(x, y);
            if (button == null) {
                return;
            }
            activeTiles[x, y] = TileType.Button;
            button.ReleaseWithBox();
            buttonPuzzle.Update();
        }
    }

    public bool HasButtonAt(int x, int y) {
        return tiles[x, y] == TileType.Button;
    }

    public void Restart() {
        boxes.Clear();
        BuildLevel(levelLayout);
    }

    public int GetInitialPlayerTexture() {
        return initialPlayerTextureNum;
    }
    
    public int GetInitialPhantomTexture() {
        return initialPhantomTextureNum;
    }

    public int GetInitialGuardTexture() {
        return initialGuardTextureNum;
    }

    public bool HasGuard() {
        return hasGuard;
    }

    public int GetGuardInitX() {
        return guardStartingX;
    }
    
    public int GetGuardInitY() {
        return guardStartingY;
    }
    
    public int GetGuardEndingX() {
        return guardEndingX;
    }
    public int GetGuardEndingY() {
        return guardEndingY;
    }
    
    public int GetGuardSeeingDistance() {
        return guardSeeingDistance;
    }
}
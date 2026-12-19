using System;
using System.Collections.Generic;
using System.IO;
using Echoes_Of_The_Past.Core.Controllers;
using Echoes_Of_The_Past.Core.Entities;
using Echoes_Of_The_Past.Core.World;
using Echoes_Of_The_Past.Core.Mechanics;
using Echoes_Of_The_Past.Core.Mechanics.Interactibles;
using Echoes_Of_The_Past.Core.UI;
using Echoes_Of_The_Past.Entities;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Audio;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

namespace Echoes_Of_The_Past.Core.Screens;

public class GameplayScreen : Screen {

    private readonly int TileSize = 64;

    private readonly GraphicsDevice graphicsDevice;
    private readonly SpriteBatch spriteBatch;

    private Texture2D levelTexture;
    private readonly Texture2D[] playerTextures;
    private readonly Texture2D[] phantomTextures;
    private readonly Texture2D[] guardTextures;
    private readonly Texture2D boxTexture;
    
    private Vector2 pauseTextPosition;


    private readonly MovementController movControl;
    private readonly Player player;
    private Phantom phantom;
    private Guard guard;

    private Rectangle playerRectangle;
    private Rectangle phantomRectangle;

    private readonly Echoes_Of_The_PastGame game;

    private int centeringX;
    private int centeringY;
    private bool doorUnlocked;

    private Level currLevel;
    private Level firstLevel;
    private LevelPuzzleManager puzzleManager;
    private MovementHistory movementHistory;

    private readonly SoundEffect doorUnlock;
    private readonly SoundEffect doorLock;
    private readonly SoundEffect boxMove;

    private readonly PauseScreen pauseScreen;

    private KeyboardState previousKeyboardState;

    private readonly Action mainMenu;

    private bool isFirstUpdateCycle = true;

    private readonly Action quitGame;
    private bool isOnPause = false;
    private bool gameLost = false;
    private bool playerCaught = false;

    private UIButton continueUiButton;
    private UIButton exitToMainMenuUiButton;
    private UIButton restartLevelUiButton;

    private readonly SpriteFont gameFont;

    private readonly Texture2D[] pauseMenuButtonTextures;
    private readonly Texture2D pauseMenuTextTexture;

    private bool isCurrLevelEasterEgg = false;

    private readonly Texture2D LvivskeRizdviane;

    private readonly Texture2D legacyGameWonScreenTexture;
    private readonly Texture2D legacyGameOverScreenTexture;
    private readonly SoundEffect yippee;
    private readonly SoundEffect legacyGameOverSoundEffect;

    private readonly string legacyGameEndText = "Press \"ESC\" to quit";

    private bool legacyGameOverScreenTriggered = false;
    private bool legacyGameWonScreenTriggered = false;

    private bool isFirstLegacyGameEndCycle = false;

    private Texture2D guardCatchBackgroundTexture;
    private Texture2D guardCatchTitleTexture;
    private Texture2D[] guardCatchButtonTextures;
    
    private UIButton restartAfterCatchButton;
    private UIButton exitAfterCatchButton;

    private Texture2D kidnapper;
    private Texture2D chairFaceUpBack;
    
    private readonly Texture2D[] ChristmasTreePhases;
    
    private float ChristmasTreePhasesTimer;
    private int currentChristmasTreePhase;
    private const float TextureChangeInterval = 3f;

    private Texture2D currentChristmasTreeTexture;
    
    public GameplayScreen(
        Echoes_Of_The_PastGame game,
        GraphicsDevice graphicsDevice,
        SpriteBatch spriteBatch,
        Texture2D[] playerTextures,
        Texture2D[] phantomTextures,
        Texture2D[] guardTextures,
        Texture2D boxTexture,
        MovementController movControl,
        Player player,
        Level currLevel,
        SoundEffect doorLock,
        SoundEffect doorUnlock,
        SoundEffect boxMove,
        Action quitGame,
        PauseScreen pauseScreen,
        SpriteFont gameFont,
        Texture2D[] pauseMenuButtonTextures,
        Texture2D pauseMenuTextTexture,
        Action mainMenu,
        Texture2D LvivskeRizdviane,     //Note: Yes, this variable is named in a way that is not following the convention. But that IS an Easter Egg, AND a proper noun
        Texture2D legacyGameWonScreenTexture,
        Texture2D legacyGameOverScreenTexture,
        SoundEffect yippee,
        SoundEffect legacyGameOverSoundEffect,
        Texture2D guardCatchBackgroundTexture,
        Texture2D guardCatchTitleTexture,
        Texture2D[]  guardCatchButtonTextures,
        Texture2D kidnapper,
        Texture2D chairFaceUpBack,
        Texture2D[] ChristmasTreePhases
    )
    {
        this.game = game;
        this.graphicsDevice = graphicsDevice;
        this.spriteBatch = spriteBatch;
        this.playerTextures = playerTextures;
        this.phantomTextures = phantomTextures;
        this.guardTextures = guardTextures;
        this.boxTexture = boxTexture;
        this.movControl = movControl;
        this.player = player;
        this.currLevel = currLevel;

        this.doorUnlock = doorUnlock;
        this.doorLock = doorLock;
        this.boxMove = boxMove;

        this.quitGame = quitGame;

        this.pauseScreen = pauseScreen;
        this.gameFont = gameFont;
        this.pauseMenuButtonTextures = pauseMenuButtonTextures;
        this.pauseMenuTextTexture = pauseMenuTextTexture;
        this.mainMenu = mainMenu;
        this.firstLevel = currLevel;
        this.LvivskeRizdviane = LvivskeRizdviane;
        
        this.legacyGameWonScreenTexture = legacyGameWonScreenTexture;
        this.legacyGameOverScreenTexture = legacyGameOverScreenTexture;
        this.yippee = yippee;
        this.legacyGameOverSoundEffect = legacyGameOverSoundEffect;
        
        this.guardCatchBackgroundTexture = guardCatchBackgroundTexture;
        this.guardCatchTitleTexture = guardCatchTitleTexture;
        this.guardCatchButtonTextures = guardCatchButtonTextures;
        this.kidnapper = kidnapper;
        this.chairFaceUpBack = chairFaceUpBack;
        this.ChristmasTreePhases = ChristmasTreePhases;
        this.currentChristmasTreeTexture = this.ChristmasTreePhases[0];
        
        InitialiseScreen();
    }

    public override void Update(GameTime gameTime) {
        
        ChristmasTreePhasesTimer += (float)gameTime.ElapsedGameTime.TotalSeconds;

        if (ChristmasTreePhasesTimer >= TextureChangeInterval)
        {
            ChristmasTreePhasesTimer -= TextureChangeInterval;

            currentChristmasTreePhase =
                (currentChristmasTreePhase + 1) % ChristmasTreePhases.Length;

            currentChristmasTreeTexture =
                ChristmasTreePhases[currentChristmasTreePhase];
        }
        
        if (!isFirstLegacyGameEndCycle) {
            if (legacyGameWonScreenTriggered) {
                yippee.Play();
            }
            if (legacyGameOverScreenTriggered) {
                legacyGameOverSoundEffect.Play();
            }
        }

        if (legacyGameOverScreenTriggered || legacyGameWonScreenTriggered) {
            isFirstLegacyGameEndCycle = true;
            if (CheckIfEscPressed()) {
                legacyGameOverScreenTriggered = false;
                legacyGameWonScreenTriggered = false;
                isFirstLegacyGameEndCycle = false;
            }
        }

        if (gameLost && playerCaught) {
            if (Keyboard.GetState().IsKeyDown(Keys.Space) || exitAfterCatchButton.Update()) {
                playerCaught = false;
                game.GameOver();
            }

            if (Keyboard.GetState().IsKeyDown(Keys.R) || restartAfterCatchButton.Update()) {
                gameLost = false;
                playerCaught =  false;
                currLevel.Restart();
                InitialiseLevel();
            }

            return;
        }

        if (CheckIfEscPressed()) {
            isOnPause = !isOnPause;
            return;
        }

        if (isOnPause) OnPause();

        KeyboardState keyboardState = Keyboard.GetState();

        Point playerTurningDirection = movControl.GetLookingDirection(keyboardState);
        Point playerMovement = movControl.GetMovement(keyboardState);
        LogPlayerMovement(playerMovement);

        movControl.UpdateKeyboardState(keyboardState);

        switch (playerTurningDirection) {
            case (0, -1):
                player.SetTexture(playerTextures[0]); // Up
                break;
            case (-1, 0):
                player.SetTexture(playerTextures[1]); // Left
                break;
            case (0, 1):
                player.SetTexture(playerTextures[2]); // Down
                break;
            case (1, 0):
                player.SetTexture(playerTextures[3]); // Right
                break;
        }

        player.UpdateMovement(gameTime);
        phantom.UpdateMovement(gameTime);
        if (currLevel.HasGuard()) {
            guard.UpdateMovement(gameTime);
        }
        
        foreach (Box box in currLevel.GetBoxes()) {
            box.UpdateMovement(gameTime);
        }
        
        if (playerMovement == Point.Zero)
            return;

        if (!IsMovementValid(playerMovement))
            return;

        Level previousLevel = currLevel;
        ProcEntity(player, playerMovement);

        if (currLevel != previousLevel)
            return;
        Point phantomMovement = movementHistory.GetMovement();

        if (phantomMovement != Point.Zero) {
            int nextX = phantom.GetX() + phantomMovement.X;
            int nextY = phantom.GetY() + phantomMovement.Y;

            int nextTile = currLevel.IsWalkable(nextX, nextY);

            if (nextTile != 0 && nextTile != 4)
            {
                //TODO Simplify the logic
                if (CheckIfTileHasEntity(nextX, nextY) == 0)
                {
                    ProcEntity(phantom, phantomMovement);
                }
                /*} else if (nextTile == 0 && movementHistory.HasQueuedMovements()) { //TODO Left for now, in case the logic is needed later. CUT OUT IF REDUNDANT IN THE FINAL VERSION OF THE GAME
                    Point movement = CalculateMovement(player.GetX(), player.GetY(), newX, newY);
                    movementHistory.AddMovement();
                } */
            } else if (nextTile == 4) {
                ProcEntity(phantom, phantomMovement);
            }

            puzzleManager.Update();
        }

        if (currLevel.HasGuard()) {
            int nextX = guard.GetNextX();
            int nextY = guard.GetNextY();
            
            if (CheckIfTileHasEntity(nextX, nextY) == 0) {
                ProcEntity(guard, guard.GetNextMovement());
            }
        }
        

        bool allPuzzlesSolved = puzzleManager.AllPuzzlesSolved();

        if (isFirstUpdateCycle) {
            doorUnlocked = allPuzzlesSolved;
            isFirstUpdateCycle = false;
        } else if (allPuzzlesSolved != doorUnlocked) {
            doorUnlocked = allPuzzlesSolved;

            if (doorUnlocked)
                doorUnlock.Play();
            else
                doorLock.Play();
        }
    }

    private void ProcCaseMoveEntity(Entity entity, int newX, int newY, Point movement) {
        MoveEntityTo(entity, newX, newY, movement);
    }

    private void ProcCaseButton(Entity entity, int newX, int newY, Point movement) {
        MoveEntityTo(entity, newX, newY, movement);

        if (GetEntityType(entity) == 1) {
            currLevel.PressButton(newX, newY);
        } else {
            currLevel.PressButton(newX, newY);
        }
    }

    private void ProcCaseHitBox(Entity entity, int newX, int newY, Point movement) {
        int boxX = newX + movement.X;
        int boxY = newY + movement.Y;

        int canBoxMove = currLevel.IsWalkable(boxX, boxY);

        if (CheckIfTileHasEntity(boxX, boxY) != 0) {
            return;
        }

        switch (canBoxMove) {
            case 1: // Next tile is Floor
                MoveEntityTo(entity, newX, newY, movement);
                currLevel.MoveBox(newX, newY, movement.X, movement.Y);
                if (currLevel.HasButtonAt(newX, newY)) {
                    currLevel.ReleaseButtonWithBox(newX, newY);
                }

                boxMove.Play();

                break;
            case 2: // Next tile is Button
                MoveEntityTo(entity, newX, newY, movement);
                currLevel.MoveBox(newX, newY, movement.X, movement.Y);

                currLevel.PressButtonWithBox(boxX, boxY);

                if (currLevel.HasButtonAt(newX, newY)) {
                    currLevel.ReleaseButtonWithBox(newX, newY);
                }
                
                boxMove.Play();
                
                break;
        }
    }

    private void ProcCaseEasterEgg(Entity entity) {
        if (GetEntityType(entity) != 1) {
            return;
        }

        isCurrLevelEasterEgg = true;
        
        currLevel = game.getEasterEggLevel();
        isFirstUpdateCycle = true;
        puzzleManager = currLevel.GetPuzzleManager();
        movementHistory = new MovementHistory(currLevel.GetPhantomDelay());
        levelTexture = currLevel.GetTexture();
        
        player.SetPosition(currLevel.GetPlayerX(), currLevel.GetPlayerY());
        player.SetTexture(playerTextures[currLevel.GetInitialPlayerTexture() - 1]);
        
        phantom.SetPosition(currLevel.GetPhantomX(), currLevel.GetPhantomY());
        phantom.SetTexture(phantomTextures[currLevel.GetInitialPhantomTexture() - 1]);
    }

    private void ProcCaseLegacyGameWonScreen(Entity entity, int newX, int newY, Point movement) {
        if (GetEntityType(entity) == 1) {
            legacyGameWonScreenTriggered = true;
        }
        MoveEntityTo(entity, newX, newY, movement);
    }

    private void ProcCaseLegacyGameOverScreen(Entity entity, int newX, int newY, Point movement) {
        if (GetEntityType(entity) == 1) {
            legacyGameOverScreenTriggered = true;
        }
        MoveEntityTo(entity, newX, newY, movement);
    }

    private void DrawLegacyGameEndScreen(Texture2D screenTexture) {
        
        Vector2 textSize = gameFont.MeasureString(legacyGameEndText);
        
        int viewportHeight = graphicsDevice.Viewport.Height;
        int viewportWidth = graphicsDevice.Viewport.Width;
        
        float marginFromBottom = viewportHeight / 50f;
        
        Vector2 screenTextPos = new Vector2(
            (viewportWidth - textSize.X) / 2f,
            viewportHeight - marginFromBottom - textSize.Y
        );
        spriteBatch.Begin();
        spriteBatch.Draw(screenTexture, new  Rectangle(0,0, graphicsDevice.Viewport.Width, graphicsDevice.Viewport.Height),  Color.White);
        spriteBatch.DrawString(gameFont, legacyGameEndText, screenTextPos, Color.Black);
        spriteBatch.End();
    }

    private void ProcCaseDoorHit() {
        currLevel = game.getNextLevel();
        isCurrLevelEasterEgg = false;
        if (currLevel == null) {
            game.GameWon();
            return;
        }

        isFirstUpdateCycle = true;
        puzzleManager = currLevel.GetPuzzleManager();
        movementHistory = new MovementHistory(currLevel.GetPhantomDelay());
        levelTexture = currLevel.GetTexture();
        
        player.SetPosition(currLevel.GetPlayerX(), currLevel.GetPlayerY());
        player.SetTexture(playerTextures[currLevel.GetInitialPlayerTexture() - 1]);
        
        phantom.SetPosition(currLevel.GetPhantomX(), currLevel.GetPhantomY());
        phantom.SetTexture(phantomTextures[currLevel.GetInitialPhantomTexture() - 1]);
        
        if (currLevel.HasGuard()) {
            guard = new Guard(currLevel.GetGuardInitX(), currLevel.GetGuardInitY(), currLevel.GetGuardEndingX(), currLevel.GetGuardEndingY(), currLevel.GetGuardSeeingDistance());
            guard.SetPosition(currLevel.GetGuardInitX(), currLevel.GetGuardInitY());
            guard.SetTexture(guardTextures[currLevel.GetInitialGuardTexture()]);
        }
    }

    private void ProcEntity(Entity entity, Point movement) {
        int newX = entity.GetX() + movement.X;
        int newY = entity.GetY() + movement.Y;
        int tileType = currLevel.IsWalkable(newX, newY);

        switch (tileType) {
            case 1: // Floor
                ProcCaseMoveEntity(entity, newX, newY, movement);
                break;

            case 2: // Button
                ProcCaseButton(entity, newX, newY, movement);
                break;

            case 3: // Door
                if (GetEntityType(entity) == 1 && puzzleManager.AllPuzzlesSolved()) {
                    ProcCaseDoorHit();
                }

                break;

            case 4: // Box
                ProcCaseHitBox(entity, newX, newY, movement);
                break;
            case 5:
                ProcCaseEasterEgg(entity);
                break;
            case 6: 
                ProcCaseLegacyGameWonScreen(entity, newX, newY, movement);
                break;
            case 7:
                ProcCaseLegacyGameOverScreen(entity, newX, newY, movement);
                break;
        }
    }

    private void MoveEntityTo(Entity entity, int newX, int newY, Point movementProbRedundant) {

        ProcReleaseButton(entity.GetX(), entity.GetY());
        Point movement = CalculateMovement(entity.GetX(), entity.GetY(), newX, newY);
        int entityType = GetEntityType(entity);
        
        switch (entityType) {
            case 1:     //Case Player
                movementHistory.AddMovement(movement);
            
                switch (movement) {
                    case (0, -1) : player.SetTexture(playerTextures[0]);
                        break;
                    case (-1, 0) : player.SetTexture(playerTextures[1]);
                        break;
                    case (0 ,1)  : player.SetTexture(playerTextures[2]);
                        break;
                    case (1, 0)  : player.SetTexture(playerTextures[3]);
                        break;
                }

                break;
            case 2:     //Case Phantom
                switch (movement) {
                    case (0, -1) : phantom.SetTexture(phantomTextures[0]);
                        break;
                    case (-1, 0) : phantom.SetTexture(phantomTextures[1]);
                        break;
                    case (0 ,1)  : phantom.SetTexture(phantomTextures[2]);
                        break;
                    case (1, 0)  : phantom.SetTexture(phantomTextures[3]);
                        break;
                }

                break;
            case 3:     //Case Guard
                if (guard.CanSee(player.GetX(), player.GetY())) {
                    gameLost = true;
                    playerCaught = true;
                }

                switch (movement) {
                    case (0, -1) : guard.SetTexture(guardTextures[0]);
                        break;
                    case (-1, 0) : guard.SetTexture(guardTextures[1]);
                        break;
                    case (0 ,1)  : guard.SetTexture(guardTextures[2]);
                        break;
                    case (1, 0)  : guard.SetTexture(guardTextures[3]);
                        break;
                }

                break;
        }

        entity.MoveTo(newX, newY);
    }


    private int GetEntityType(Entity entity) {
        switch (entity) {
            case Player:
                return 1;
            case Phantom:
                return 2;
            case Guard:
                return 3;
            default:
                return 0;
        }
    }

    private bool IsMovementValid(Point movement) {
        int nextX = player.GetX() + movement.X;
        int nextY = player.GetY() + movement.Y;

        int nextTile = currLevel.IsWalkable(nextX, nextY);

        if (nextTile == 0)
            return false;

        if (nextTile == 3 && !puzzleManager.AllPuzzlesSolved())
            return false;

        if (nextTile == 4)
            return CanBoxMove(nextX, nextY, movement);

        if (CheckIfTileHasEntity(nextX, nextY) != 0)
            return false;

        return true;
    }

    private void ProcReleaseButton(int x, int y) {
        if (currLevel.HasButtonAt(x, y)) {
            currLevel.ReleaseButton(x, y);
        }
    }

    private Point CalculateMovement(int oldX, int oldY, int newX, int newY) {
        return new Point(
            Math.Sign(newX - oldX),
            Math.Sign(newY - oldY)
        );
    }

    private int CheckIfTileHasEntity(int x, int y) {
        if (player.GetX() == x && player.GetY() == y) {
            return 1; //Return 1 if the player is on those coordinates
        }

        if (phantom.GetX() == x && phantom.GetY() == y) {
            return 2; //Return 2 if the phantom is on those coordinates
        }

        if (currLevel.HasGuard() && (guard.GetX() == x && guard.GetY() == y)) {
            return 3; //Return 3 if the guard is on those coordinates
        }

        return 0; //Return 0 if no-one is on those coordinates
    }

    private bool CanBoxMove(int boxX, int boxY, Point movement) {
        int nextX = boxX + movement.X;
        int nextY = boxY + movement.Y;

        int nextTile = currLevel.IsWalkable(nextX, nextY);

        if (nextTile == 0 || nextTile == 3 || nextTile == 4)
            return false;

        if (CheckIfTileHasEntity(nextX, nextY) != 0)
            return false;

        return true;
    }




    public override void Draw() {
        graphicsDevice.Clear(Color.Black);
        DrawLevel();
        if (currLevel.HasBoxes()) {
            DrawBoxes();
        }

        DrawPhantom();
        DrawPlayer();
        if (currLevel.HasGuard()) {
            DrawGuard();
        }

        if (isCurrLevelEasterEgg) {
            int scale = 4;
            
            spriteBatch.Begin(samplerState: SamplerState.PointClamp);
            spriteBatch.Draw(LvivskeRizdviane, new Rectangle(1 * TileSize + centeringX + TileSize / 4, 2 * TileSize + centeringY - TileSize / 8, 16, 64), Color.White);
            spriteBatch.Draw(kidnapper, new Rectangle(7 * TileSize + centeringX,  1 * TileSize + centeringY, kidnapper.Width * scale, kidnapper.Height * scale), Color.White);
            spriteBatch.Draw(chairFaceUpBack, new Rectangle(1 * TileSize + centeringX,  4 * TileSize + centeringY, kidnapper.Width * scale, kidnapper.Height * scale), Color.White);
            spriteBatch.Draw(currentChristmasTreeTexture, new Rectangle(1 * TileSize + centeringX,  6 * TileSize + centeringY, kidnapper.Width * scale, kidnapper.Height * scale), Color.White);
            spriteBatch.End();
        }
        
        if (playerCaught) {
            DrawGuardCatch();
        }

        if (isOnPause) {
            pauseScreen.Draw();
            DrawButtons();
        }
        
        if (legacyGameWonScreenTriggered) {
            DrawLegacyGameEndScreen(legacyGameWonScreenTexture);
        }

        if (legacyGameOverScreenTriggered) {
            DrawLegacyGameEndScreen(legacyGameOverScreenTexture);
        }
    }

    private void DrawPlayer() {
        spriteBatch.Begin(samplerState: SamplerState.PointClamp);

        Vector2 position = player.GetDrawPosition();

        Rectangle playerRectangle = new Rectangle(
            (int)(position.X * TileSize + centeringX),
            (int)(position.Y * TileSize + centeringY),
            TileSize,
            TileSize
        );

        spriteBatch.Draw(player.GetTexture(), playerRectangle, Color.White);

        spriteBatch.End();
    }

    private void DrawPhantom() {
        spriteBatch.Begin(samplerState: SamplerState.PointClamp);
        Vector2 position = phantom.GetDrawPosition();

        Rectangle phantomRectangle = new Rectangle(
            (int)(position.X * TileSize + centeringX),
            (int)(position.Y * TileSize + centeringY),
            TileSize,
            TileSize
        );
        spriteBatch.Draw(phantom.GetTexture(), phantomRectangle, Color.White);

        spriteBatch.End();
    }

    private void DrawGuard() {
        spriteBatch.Begin(samplerState: SamplerState.PointClamp);
        Vector2 position = guard.GetDrawPosition();

        Rectangle guardRectangle = new Rectangle(
            (int)(position.X * TileSize + centeringX),
            (int)(position.Y * TileSize + centeringY),
            TileSize,
            TileSize
        );
        spriteBatch.Draw(guard.GetTexture(), guardRectangle, Color.White);

        spriteBatch.End();
    }

    private void DrawLevel() {
        float scale = 4f;

        int levelWidth = (int)(levelTexture.Width * scale);
        int levelHeight = (int)(levelTexture.Height * scale);

        centeringX = (graphicsDevice.Viewport.Width - levelWidth) / 2;
        centeringY = (graphicsDevice.Viewport.Height - levelHeight) / 2;

        spriteBatch.Begin(samplerState: SamplerState.PointClamp);

        spriteBatch.Draw(
            levelTexture,
            new Rectangle(centeringX, centeringY, levelWidth, levelHeight),
            Color.White
        );

        spriteBatch.End();
    }

    private void DrawBoxes() {
        spriteBatch.Begin(samplerState: SamplerState.PointClamp);

        List<Box> boxes = currLevel.GetBoxes();

        foreach (Box box in boxes) {
            Vector2 position = box.GetDrawPosition();

            Rectangle boxRectangle = new Rectangle(
                (int)(position.X * TileSize + centeringX),
                (int)(position.Y * TileSize + centeringY),
                TileSize,
                TileSize
            );
            spriteBatch.Draw(boxTexture, boxRectangle, Color.White);
        }

        spriteBatch.End();
    }

    private void DrawButtons() {
        spriteBatch.Begin(samplerState: SamplerState.PointClamp);
        
        float titleScale = 1f;

        int centerX = graphicsDevice.Viewport.Width / 2;
        int centerY = graphicsDevice.Viewport.Height / 2;
        
        Vector2 titlePosition = new Vector2(
            centerX - pauseMenuTextTexture.Width * titleScale / 2f,
            centerY / 3f - pauseMenuTextTexture.Height * titleScale / 2f
        );

        spriteBatch.Draw(
            pauseMenuTextTexture,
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
        restartLevelUiButton.Draw();
        exitToMainMenuUiButton.Draw();
        spriteBatch.End();
    }

    private void DrawGuardCatch() {
        int centerX = graphicsDevice.Viewport.Width / 2;
        int centerY = graphicsDevice.Viewport.Height / 2;

        int scale = 3;

        int backgroundWidth = guardCatchBackgroundTexture.Width * scale;
        int backgroundHeight = guardCatchBackgroundTexture.Height * scale;

        int titleWidth = guardCatchTitleTexture.Width * scale;
        int titleHeight = guardCatchTitleTexture.Height * scale;

        int buttonWidth = guardCatchButtonTextures[0].Width * scale;
        int buttonHeight = guardCatchButtonTextures[0].Height * scale;

        int backgroundTop = centerY - backgroundHeight / 2;

        int titleX = centerX - titleWidth / 2;
        int titleY = backgroundTop + 20;

        int button1X = centerX - buttonWidth / 2;
        int button1Y = titleY + titleHeight + 30;

        int button2X = centerX - buttonWidth / 2;
        int button2Y = button1Y + buttonHeight + 15;

        spriteBatch.Begin(samplerState: SamplerState.PointClamp);

        spriteBatch.Draw(
            guardCatchBackgroundTexture,
            new Rectangle(centerX - backgroundWidth / 2, backgroundTop, backgroundWidth, backgroundHeight),
            Color.White
        );

        spriteBatch.Draw(
            guardCatchTitleTexture,
            new Rectangle(titleX, titleY, titleWidth, titleHeight),
            Color.White
        );
        
        restartAfterCatchButton.Draw();
        exitAfterCatchButton.Draw();

        spriteBatch.End();
    }

    private bool CheckIfEscPressed() {
        KeyboardState currentKeyboardState = Keyboard.GetState();
        
        bool escapePressed =
            currentKeyboardState.IsKeyDown(Keys.Escape) &&
            previousKeyboardState.IsKeyUp(Keys.Escape);

        previousKeyboardState = currentKeyboardState;
        return escapePressed;
    }

    private void OnPause() {
        if (continueUiButton.Update()) {
            isOnPause = false;
            return;
        }

        if (restartLevelUiButton.Update()) {
            currLevel.Restart();
            InitialiseLevel();
            isOnPause = false;
            return;
        }

        if (exitToMainMenuUiButton.Update()) {
            isOnPause = false;
            mainMenu();
        }
    }

    private void InitialiseLevel() {
        levelTexture = currLevel.GetTexture();
        puzzleManager = currLevel.GetPuzzleManager();
        player.SetPosition(currLevel.GetPlayerX(), currLevel.GetPlayerY());
        player.SetTexture(playerTextures[currLevel.GetInitialPlayerTexture() - 1]);     //Subtracting one here is required, since in the Level Files the texture numeration starts with 1 and in the array with 0
        movementHistory = new MovementHistory(currLevel.GetPhantomDelay());
        phantom = new Phantom(currLevel.GetPhantomX(), currLevel.GetPhantomY());
        if (currLevel.HasGuard()) {
            guard = new Guard(currLevel.GetGuardInitX(), currLevel.GetGuardInitY(), currLevel.GetGuardEndingX(), currLevel.GetGuardEndingY(), currLevel.GetGuardSeeingDistance());
            guard.SetTexture(guardTextures[currLevel.GetInitialGuardTexture() - 1]);    //Subtracting one here is required, since in the Level Files the texture numeration starts with 1 and in the array with 0
        }
        phantom.SetTexture(phantomTextures[currLevel.GetInitialPhantomTexture() - 1]);  //Subtracting one here is required, since in the Level Files the texture numeration starts with 1 and in the array with 0
        doorUnlocked = puzzleManager.AllPuzzlesSolved();
    }

    private void InitialiseScreen() {
        InitialiseLevel();

        int buttonWidth = 330;
        int buttonHeight = 72;
        int buttonSpacing = 20;

        int centerX = graphicsDevice.Viewport.Width / 2;
        int centerY = graphicsDevice.Viewport.Height / 2;

        int totalHeight = buttonHeight * 3 + buttonSpacing * 2;
        int startY = centerY - totalHeight / 2;

        continueUiButton = new UIButton(
            new Rectangle(centerX - buttonWidth / 2, startY, buttonWidth, buttonHeight),
            "", gameFont, spriteBatch, pauseMenuButtonTextures[0]);

        restartLevelUiButton = new UIButton(
            new Rectangle(centerX - buttonWidth / 2,
                startY + buttonHeight + buttonSpacing, buttonWidth, buttonHeight),
            "", gameFont, spriteBatch, pauseMenuButtonTextures[1]);

        exitToMainMenuUiButton = new UIButton(
            new Rectangle(centerX - buttonWidth / 2,
                startY + (buttonHeight + buttonSpacing) * 2, buttonWidth, buttonHeight),
            "", gameFont, spriteBatch, pauseMenuButtonTextures[2]);


        int scale = 3;

        int guardButtonWidth = guardCatchButtonTextures[0].Width * scale;
        int guardButtonHeight = guardCatchButtonTextures[0].Height * scale;
        int guardButtonSpacing = 15 * scale;

        int backgroundTop = centerY - guardCatchBackgroundTexture.Height * scale / 2;
        int titleY = backgroundTop + 20;

        int button1Y = titleY + guardCatchTitleTexture.Height * scale + 30;
        int button2Y = button1Y + guardButtonHeight + guardButtonSpacing;

        restartAfterCatchButton = new UIButton(
            new Rectangle(centerX - guardButtonWidth / 2, button1Y,
                guardButtonWidth, guardButtonHeight),
            "", gameFont, spriteBatch, guardCatchButtonTextures[0]);

        exitAfterCatchButton = new UIButton(
            new Rectangle(centerX - guardButtonWidth / 2, button2Y,
                guardButtonWidth, guardButtonHeight),
            "", gameFont, spriteBatch, guardCatchButtonTextures[1]);
        
    }


    public void Restart() {
        currLevel = firstLevel;
        gameLost = false;
        playerCaught = false;
        InitialiseScreen();
    }
    
    private void LogPlayerMovement(Point movement) {
        string logPath = "PlayerLog.txt";

        if (Keyboard.GetState().IsKeyDown(Keys.R)) {
            File.WriteAllText(logPath, "");
            return;
        }

        string arrow = movement switch {
            (0, -1) => "↑",
            (-1, 0) => "←",
            (0, 1) => "↓",
            (1, 0) => "→",
            _ => null
        };

        if (arrow == null)
            return;

        File.AppendAllText(logPath, arrow + Environment.NewLine);
    }
}
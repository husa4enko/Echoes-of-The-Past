using System;
using Echoes_Of_The_Past.Core.Localization;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using Echoes_Of_The_Past.Core.Controllers;
using Echoes_Of_The_Past.Core.Entities;
using Echoes_Of_The_Past.Core.ScreenManagers;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Echoes_Of_The_Past.Core.Screens;
using Echoes_Of_The_Past.Core.World;
using Microsoft.Xna.Framework.Input;
using static System.Net.Mime.MediaTypeNames;
using Microsoft.Xna.Framework.Audio;
using Microsoft.Xna.Framework.Media;

namespace Echoes_Of_The_Past.Core
{
    /// <summary>
    /// The main class for the game, responsible for managing game components, settings, 
    /// and platform-specific configurations.
    /// </summary>
    public class Echoes_Of_The_PastGame : Game
    {
        // Resources for drawing.
        private GraphicsDeviceManager graphicsDeviceManager;
        private TitleScreen titleScreen;
        private GameOverScreen gameOverScreen;
        private GameWonScreen gameWonScreen;
        private PauseScreen pauseScreen;
        private GameplayScreen gameplayScreen;
        private SpriteBatch spriteBatch;
        private SpriteFont gameFont;
        private ScreenManager screenManager;
        private readonly int numLevels = 5;     //Change this value whenever the number of levels changes. Easter Egg level does not count
        private int currLevelNum = 1;

        private bool hasGameStarted = false;

        private SoundEffect yippee;
        
        private List <Level> levels;
        private Level easterEggLevel;

        /// <summary>
        /// Indicates if the game is running on a mobile platform.
        /// </summary>
        public readonly static bool IsMobile = OperatingSystem.IsAndroid() || OperatingSystem.IsIOS();

        /// <summary>
        /// Indicates if the game is running on a desktop platform.
        /// </summary>
        public readonly static bool IsDesktop =
            OperatingSystem.IsMacOS() || OperatingSystem.IsLinux() || OperatingSystem.IsWindows();

        /// <summary>
        /// Initializes a new instance of the game. Configures platform-specific settings, 
        /// initializes services like settings and leaderboard managers, and sets up the 
        /// screen manager for screen transitions.
        /// </summary>
        public Echoes_Of_The_PastGame() {
            graphicsDeviceManager = new GraphicsDeviceManager(this);
            
            graphicsDeviceManager.PreferredBackBufferWidth = 1920;
            graphicsDeviceManager.PreferredBackBufferHeight = 1080;

            graphicsDeviceManager.IsFullScreen = false;
            Window.IsBorderless = true;
            graphicsDeviceManager.ApplyChanges();

            // Share GraphicsDeviceManager as a service.
            Services.AddService(typeof(GraphicsDeviceManager), graphicsDeviceManager);

            Content.RootDirectory = "Content";
            IsMouseVisible = true;

            // Configure screen orientations.
            graphicsDeviceManager.SupportedOrientations =
                DisplayOrientation.LandscapeLeft | DisplayOrientation.LandscapeRight;
        }

        /// <summary>
        /// Initializes the game, including setting up localization and adding the 
        /// initial screens to the ScreenManager.
        /// </summary>
        protected override void Initialize() {

            // Load supported languages and set the default language.
            List<CultureInfo> cultures = LocalizationManager.GetSupportedCultures();
            var languages = new List<CultureInfo>();
            
            for (int i = 0; i < cultures.Count; i++)
            {
                languages.Add(cultures[i]);
            }
            
            levels = new List<Level>();

            for (int i = 0; i < numLevels; i++) {
                string levelLayout = File.ReadAllText($".\\LevelFiles\\Level{i}.txt");
                levels.Add(new Level(levelLayout));
            }

            { 
               string easterEggLevelLayout = File.ReadAllText(".\\LevelFiles\\LevelE.txt");
               easterEggLevel = new Level(easterEggLevelLayout);
            }



            base.Initialize();

            // TODO You should load this from a settings file or similar,
            // based on what the user or operating system selected.
            var selectedLanguage = LocalizationManager.DEFAULT_CULTURE_CODE;
            LocalizationManager.SetCulture(selectedLanguage);
        }

        /// <summary>
        /// Loads game content, such as textures and particle systems.
        /// </summary>
        protected override void LoadContent()
        {
            spriteBatch = new SpriteBatch(GraphicsDevice);
            gameFont = Content.Load<SpriteFont>(@"Fonts\GameFont");
            
            Texture2D texture = Content.Load<Texture2D>(@"Textures\UI\Cursor");
            MouseCursor cursor = MouseCursor.FromTexture2D(texture, 0, 0);
            
            Mouse.SetCursor(cursor);


            Texture2D titleScreenTitleTexture = Content.Load<Texture2D>(@"Textures\UI\\Screens\Title Screen\Title");

            Texture2D titleScreenBackground = Content.Load<Texture2D>(@"Textures\UI\Screens\Title Screen\Background");
            Texture2D legacyGameOverScreenTexture =
                Content.Load<Texture2D>(@"Textures\UI\Screens\Game Over Screen\GameOverScreen");
            Texture2D legacyGameWonScreenTexture =
                Content.Load<Texture2D>(@"Textures\UI\Screens\Game Won Screen\GoodEndingScreen");

            Texture2D boxTexture = Content.Load<Texture2D>(@"Textures\World\Interactibles\Box");

            yippee = Content.Load<SoundEffect>(@"Audio\Yippee");
            SoundEffect legacyGameOverSoundEffect = Content.Load<SoundEffect>(@"Audio\Game_Lost");
            SoundEffect doorUnlock = Content.Load<SoundEffect>(@"Audio\Door_Unlocking");
            SoundEffect doorLock = Content.Load<SoundEffect>(@"Audio\Door_Locking");
            SoundEffect boxMove = Content.Load<SoundEffect>(@"Audio\Box_Move");

            Texture2D[] playerTextures = new Texture2D[4];
            playerTextures[0] = Content.Load<Texture2D>(@"Textures\Characters\Ben\Ben_Look_Up");
            playerTextures[1] = Content.Load<Texture2D>(@"Textures\Characters\Ben\Ben_Look_Left");
            playerTextures[2] = Content.Load<Texture2D>(@"Textures\Characters\Ben\Ben_Look_Down");
            playerTextures[3] = Content.Load<Texture2D>(@"Textures\Characters\Ben\Ben_Look_Right");

            Texture2D[] phantomTextures = new Texture2D[4];
            phantomTextures[0] = Content.Load<Texture2D>(@"Textures\Characters\Phantom\Phantom_Look_Up");
            phantomTextures[1] = Content.Load<Texture2D>(@"Textures\Characters\Phantom\Phantom_Look_Left");
            phantomTextures[2] = Content.Load<Texture2D>(@"Textures\Characters\Phantom\Phantom_Look_Down");
            phantomTextures[3] = Content.Load<Texture2D>(@"Textures\Characters\Phantom\Phantom_Look_Right");

            Texture2D[] guardTextures = new Texture2D[4];
            guardTextures[0] = Content.Load<Texture2D>(@"Textures\Characters\Guard\Guard_Look_Up");
            guardTextures[1] = Content.Load<Texture2D>(@"Textures\Characters\Guard\Guard_Look_Left");
            guardTextures[2] = Content.Load<Texture2D>(@"Textures\Characters\Guard\Guard_Look_Down");
            guardTextures[3] = Content.Load<Texture2D>(@"Textures\Characters\Guard\Guard_Look_Right");

            Texture2D[] titleScreenButtonTextures = new Texture2D[3];

            titleScreenButtonTextures[0] =
                Content.Load<Texture2D>(@"Textures\UI\Screens\Title Screen\Buttons\Continue_Game_Button");
            titleScreenButtonTextures[1] =
                Content.Load<Texture2D>(@"Textures\UI\Screens\Title Screen\Buttons\New_Game_Button");
            titleScreenButtonTextures[2] =
                Content.Load<Texture2D>(@"Textures\UI\Screens\Title Screen\Buttons\Quit_Button");

            Texture2D gamePauseTextTexture =
                Content.Load<Texture2D>(@"Textures\UI\Screens\Pause Screen\Game_Paused_Text");

            Texture2D[] gamePauseButtonTextures = new Texture2D[3];

            gamePauseButtonTextures[0] =
                Content.Load<Texture2D>(@"Textures\UI\Screens\Pause Screen\Buttons\Continue_Game_Button");
            gamePauseButtonTextures[1] =
                Content.Load<Texture2D>(@"Textures\UI\Screens\Pause Screen\Buttons\Restart_Level_Button");
            gamePauseButtonTextures[2] =
                Content.Load<Texture2D>(@"Textures\UI\Screens\Pause Screen\Buttons\Main_Menu_Button");

            Texture2D gameWonBackground =
                Content.Load<Texture2D>(@"Textures\UI\Screens\Game Won Screen\Good_Ending_Background");

            Texture2D[] gameWonButtonTextures = new Texture2D[2];

            gameWonButtonTextures[0] =
                Content.Load<Texture2D>(@"Textures\UI\Screens\Game Won Screen\Buttons\Main_Menu_Button");
            gameWonButtonTextures[1] =
                Content.Load<Texture2D>(@"Textures\UI\Screens\Game Won Screen\Buttons\Play_Again_Button");

            Texture2D[] gameWonTitleTextures = new Texture2D[2];

            gameWonTitleTextures[0] = Content.Load<Texture2D>(@"Textures\UI\Screens\Game Won Screen\Title\Title_Upper");
            gameWonTitleTextures[1] = Content.Load<Texture2D>(@"Textures\UI\Screens\Game Won Screen\Title\Title_Lower");

            Texture2D gameOverBackground =
                Content.Load<Texture2D>(@"Textures\UI\Screens\Game Over Screen\Bad_Ending_Background");

            Texture2D[] gameOverButtonTextures = new Texture2D[2];

            gameOverButtonTextures[0] =
                Content.Load<Texture2D>(@"Textures\UI\Screens\Game Over Screen\Buttons\Main_Menu_Button");
            gameOverButtonTextures[1] =
                Content.Load<Texture2D>(@"Textures\UI\Screens\Game Over Screen\Buttons\Try_Again_Button");

            Texture2D[] gameOverTitleTextures = new Texture2D[3];

            gameOverTitleTextures[0] =
                Content.Load<Texture2D>(@"Textures\UI\Screens\Game Over Screen\Title\Title_Upper");
            gameOverTitleTextures[1] =
                Content.Load<Texture2D>(@"Textures\UI\Screens\Game Over Screen\Title\Title_Middle");
            gameOverTitleTextures[2] =
                Content.Load<Texture2D>(@"Textures\UI\Screens\Game Over Screen\Title\Title_Lower");

            Texture2D LvivskeRizdviane = Content.Load<Texture2D>(@"Textures\World\Interactibles\Lvivs'ke_Rizdviane");   //The variable is not named here according to the convention, I know. But that IS, again, an Easter Egg AND a proper noun

            Texture2D guardCatchBackgroundTexture = Content.Load<Texture2D>(@"Textures\UI\Screens\Guard Catch Screen\Guard_UI_Background");
            Texture2D guardCatchTitleTexture = Content.Load<Texture2D>(@"Textures\UI\Screens\Guard Catch Screen\Guard_UI_Title");
            
            Texture2D[] guardCatchButtonTextures = new Texture2D[2];
            guardCatchButtonTextures[0] = Content.Load<Texture2D>(@"Textures\UI\Screens\Guard Catch Screen\Buttons\Button_1");
            guardCatchButtonTextures[1] = Content.Load<Texture2D>(@"Textures\UI\Screens\Guard Catch Screen\Buttons\Button_2");
            
            Texture2D kidnapper =  Content.Load<Texture2D>(@"Textures\Characters\Kidnapper");
            Texture2D chairFaceUpBack =  Content.Load<Texture2D>(@"Textures\World\Interactibles\Chair_Face_Up_Back");

            Texture2D[] ChristmasTreePhases = new Texture2D[2];
            
            ChristmasTreePhases[0] = Content.Load<Texture2D>(@"Textures\World\Interactibles\Christmas_Tree_Phase_1");
            ChristmasTreePhases[1] = Content.Load<Texture2D>(@"Textures\World\Interactibles\Christmas_Tree_Phase_2");

            for (int i = 0; i < numLevels; i++) {
                Texture2D levelTexture = Content.Load<Texture2D>($@"Textures\Levels\Level{i}");
                levels[i].SetTexture(levelTexture);
            }
            
            

            easterEggLevel.SetTexture(Content.Load<Texture2D>(@"Textures\Levels\LevelE"));

            MovementController movControl = new MovementController();
            Player player = new Player(1, 1);

            screenManager = new ScreenManager();

            //Screen creation
            gameWonScreen = new GameWonScreen(GraphicsDevice, spriteBatch, gameWonBackground, gameWonButtonTextures,
                gameWonTitleTextures, gameFont, () =>
                {
                    screenManager.SetScreen(titleScreen);
                    hasGameStarted = false;
                    titleScreen.GameLost();
                }, () => { StartGame(); }
            );

            titleScreen = new TitleScreen(GraphicsDevice, spriteBatch, gameFont, titleScreenButtonTextures,
                titleScreenBackground, titleScreenTitleTexture, () => { StartGame(); }, () => { ContinueGame(); }, Exit,
                this);

            pauseScreen = new PauseScreen(GraphicsDevice, spriteBatch, gameFont,
                () => { screenManager.SetScreen(gameplayScreen); }, () => screenManager.SetScreen(titleScreen), Exit,
                () => screenManager.SetScreen(pauseScreen));

            gameplayScreen = new GameplayScreen(
                this,
                GraphicsDevice,
                spriteBatch,
                playerTextures,
                phantomTextures,
                guardTextures,
                boxTexture,
                movControl,
                player,
                levels[0],
                doorLock,
                doorUnlock,
                boxMove,
                Exit,
                pauseScreen,
                gameFont,
                gamePauseButtonTextures,
                gamePauseTextTexture,
                () => screenManager.SetScreen(titleScreen),
                LvivskeRizdviane,
                legacyGameWonScreenTexture,
                legacyGameOverScreenTexture,
                yippee,
                legacyGameOverSoundEffect,
                guardCatchBackgroundTexture,
                guardCatchTitleTexture,
                guardCatchButtonTextures,
                kidnapper,
                chairFaceUpBack,
                ChristmasTreePhases
            );

        screenManager.SetScreen(titleScreen);
            gameOverScreen = new GameOverScreen(GraphicsDevice, spriteBatch, gameOverBackground, gameOverButtonTextures, gameOverTitleTextures, () => { screenManager.SetScreen(titleScreen);
                hasGameStarted = false;
                titleScreen.GameLost();
            }, () => { StartGame();}, gameFont);
            base.LoadContent();
        }

        /// <summary>
        /// Updates the game's logic, called once per frame.
        /// </summary>
        /// <param name="gameTime">
        /// Provides a snapshot of timing values used for game updates.
        /// </param>
        protected override void Update(GameTime gameTime) {
            screenManager.Update(gameTime);

            // TODO: Add your update logic here

            base.Update(gameTime);
        }

        /// <summary>
        /// Draws the game's graphics, called once per frame.
        /// </summary>
        /// <param name="gameTime">
        /// Provides a snapshot of timing values used for rendering.
        /// </param>
        protected override void Draw(GameTime gameTime) {
            screenManager.Draw();

            base.Draw(gameTime);
        }

        public Level getNextLevel() {
            return levels.Count > currLevelNum ? levels[currLevelNum++] : null;
        }

        public void GameWon() {
            screenManager.SetScreen(gameWonScreen);
        }

        public void GameOver() {
            screenManager.SetScreen(gameOverScreen);
        }

        public bool HasGameStarted() {
            return hasGameStarted;
        }

        public void StartGame() {
            currLevelNum = 1;
            foreach (var level in levels) {
                level.Restart();
            }
            gameplayScreen.Restart();
            screenManager.SetScreen(gameplayScreen);
            hasGameStarted = true;
        }
        
        public void ContinueGame() {
            screenManager.SetScreen(gameplayScreen);
        }
        
        public Level getEasterEggLevel() {
            return easterEggLevel;
        }
    }
}
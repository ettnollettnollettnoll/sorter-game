using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Audio;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.GamerServices;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using Microsoft.Xna.Framework.Media;
using System.Collections;

namespace SorterGame
{
    /// <summary>
    /// Spelets huvudklass.
    /// </summary>
    public class MyGame : Microsoft.Xna.Framework.Game
    {
        //Ljud
        private SoundEffect soundEngine;
        private SoundEffectInstance soundEngineInstance;
        private SoundEffect soundEngineGood;
        private SoundEffectInstance soundEngineInstanceGood;
        private SoundEffect soundEngineBad;
        private SoundEffectInstance soundEngineInstanceBad;
        private SoundEffect soundEngineBoing;
        private SoundEffectInstance soundEngineInstanceBoing;

        //Grafik
        private GraphicsDeviceManager graphics;
        private SpriteBatch spriteBatch;
        private Texture2D background;
        private Texture2D background2;
        private Texture2D wheel;
        private Texture2D startScreen;
        private Texture2D endScreen;
        private Texture2D scoreBoard;
        private Texture2D life;
        private Texture2D textureBook2;
        private Texture2D textureBin2;
        private Texture2D card;

        //Fonter
        private SpriteFont font;
        private SpriteFont font2;
        private SpriteFont font3;

        //Vinkel på transportbandets hjul
        private float angle = 0;

        //Flaggor för spelets status
        private bool gameStarted = false;
        private bool gameOver = false;

        //Diverse objekt
        private LoadBooks loadBooks;
        private Book book;
        private Score score;
        private BibliographicInfo bibliographicInfo;
        private Bin[] binArray = new Bin[10];

        //Vågräta min- och max-värden
        private int min_vagr;
        private int max_vagr;

        //Gamla keyboard- och gamepad-värden
        private KeyboardState oldKeyboardState;
        private GamePadState oldGamePadState;

        //Tid då vibration började
        private TimeSpan vibrationStart;

        /// <summary>
        /// Konstruktor, skapar ett GraphicsDeviceManager-objekt
        /// och sätter sökvägen till filer som ska inkluderas.
        /// </summary>
        public MyGame()
        {
            graphics = new GraphicsDeviceManager(this);
            Content.RootDirectory = "Content";
            this.IsMouseVisible = true; //visa muspekaren
        }

        /// <summary>
        /// Kan användas för nödvändig initialisering.
        /// </summary>
        protected override void Initialize()
        {
            base.Initialize();
            this.oldKeyboardState = Keyboard.GetState();
            this.oldGamePadState = GamePad.GetState(PlayerIndex.One);
        }

        /// <summary>
        /// Läser in bilder, fonter och ljud.
        /// </summary>
        protected override void LoadContent()
        {
            // Skapar en SpriteBatch som används för att rita ut texturer.
            spriteBatch = new SpriteBatch(GraphicsDevice);

            Viewport viewport = graphics.GraphicsDevice.Viewport;

            //Ljudeffekter
            soundEngine = Content.Load<SoundEffect>("audio/engine_2");
            soundEngineInstance = soundEngine.CreateInstance();
            soundEngineInstance.IsLooped = true;

            soundEngineGood = Content.Load<SoundEffect>("audio/good");
            soundEngineInstanceGood = soundEngineGood.CreateInstance();
            soundEngineInstanceGood.IsLooped = false;

            soundEngineBad = Content.Load<SoundEffect>("audio/bad");
            soundEngineInstanceBad = soundEngineBad.CreateInstance();
            soundEngineInstanceBad.IsLooped = false;

            soundEngineBoing = Content.Load<SoundEffect>("audio/boing");
            soundEngineInstanceBoing = soundEngineBoing.CreateInstance();
            soundEngineInstanceBoing.IsLooped = false;

            //Fonter
            font = Content.Load<SpriteFont>("ScoreSpriteFont");
            font2 = Content.Load<SpriteFont>("CardSpriteFont");
            font3 = Content.Load<SpriteFont>("GameOverSpriteFont");

            //Diverse grafik
            startScreen = Content.Load<Texture2D>("pix/start");
            endScreen = Content.Load<Texture2D>("pix/end");
            background = Content.Load<Texture2D>("pix/back"); 
            background2 = Content.Load<Texture2D>("pix/back2");
            wheel = Content.Load<Texture2D>("pix/wheel");
            scoreBoard = Content.Load<Texture2D>("pix/score_board");
            life = Content.Load<Texture2D>("pix/life");

            //book
            textureBook2 = Content.Load<Texture2D>("pix/book2");
            this.loadBooks = new LoadBooks(textureBook2);
            this.book = this.loadBooks.GetBook();

            //poäng
            score = new Score(scoreBoard,life,0,3);

            //katalogkort
            card = Content.Load<Texture2D>("pix/card");
            bibliographicInfo = new BibliographicInfo(card, this.book.ddc, this.book.GetBibliographicInfo(), this.score.points);

            //bin
            textureBin2 = Content.Load<Texture2D>("pix/cart_temp2");
            this.min_vagr = 0 - (((textureBin2.Width * 10) - viewport.Width) / 2);
            this.max_vagr = viewport.Width + (((textureBin2.Width * 10) - viewport.Width) / 2);
            //skapar 10 bins
            for (int i = 0; i <= 9; i++)
            {
                binArray[i] = new Bin(textureBin2, i, GraphicsDevice.Viewport.Bounds.Height, min_vagr + (textureBin2.Width * i));
            }
        }

        /// <summary>
        /// Kan användas frigöra resurser.
        /// </summary>
        protected override void UnloadContent()
        {
        }

        /// <summary>
        /// Sköter spelets logik.
        /// Går i korthet ut på att undersöka om spelaren flyttar en vagn
        /// och om böcker hamnar i rätt vagn.
        /// </summary>
        /// <param name="gameTime">Snapshot av tidsvärden.</param>
        protected override void Update(GameTime gameTime)
        {
            if (gameTime.TotalGameTime.TotalSeconds - this.vibrationStart.TotalSeconds > 0.3f)
            {
                GamePad.SetVibration(PlayerIndex.One, 0.0f, 0.0f);
            }
            if (!this.gameStarted)
            {
                KeyboardState newKeyboardState = Keyboard.GetState();
                GamePadState newGamePadState = GamePad.GetState(PlayerIndex.One);
                if ((newKeyboardState != oldKeyboardState) || (newGamePadState != oldGamePadState))
                {
                    if ((GamePad.GetState(PlayerIndex.One).Buttons.Start == ButtonState.Pressed) ||
                    (GamePad.GetState(PlayerIndex.One).Buttons.A == ButtonState.Pressed) ||
                    (GamePad.GetState(PlayerIndex.One).Buttons.B == ButtonState.Pressed) ||
                    (GamePad.GetState(PlayerIndex.One).Buttons.X == ButtonState.Pressed) ||
                    (GamePad.GetState(PlayerIndex.One).Buttons.Y == ButtonState.Pressed) ||
                    (Keyboard.GetState().IsKeyDown(Keys.Enter)))
                    {
                        this.gameStarted = true;
                    }
                    else if ((GamePad.GetState(PlayerIndex.One).Buttons.Back == ButtonState.Pressed) ||
                        (Keyboard.GetState().IsKeyDown(Keys.Escape)))
                    {
                        this.Exit();
                    }
                }
                this.oldKeyboardState = Keyboard.GetState();
                this.oldGamePadState = GamePad.GetState(PlayerIndex.One);
            }
            else if(this.gameOver)
            {
                this.oldKeyboardState = Keyboard.GetState();
                this.oldGamePadState = GamePad.GetState(PlayerIndex.One);
                if ((GamePad.GetState(PlayerIndex.One).Buttons.Start == ButtonState.Pressed) ||
                    (GamePad.GetState(PlayerIndex.One).Buttons.Back == ButtonState.Pressed) ||
                    (GamePad.GetState(PlayerIndex.One).Buttons.A == ButtonState.Pressed) ||
                    (GamePad.GetState(PlayerIndex.One).Buttons.B == ButtonState.Pressed) ||
                    (GamePad.GetState(PlayerIndex.One).Buttons.X == ButtonState.Pressed) ||
                    (GamePad.GetState(PlayerIndex.One).Buttons.Y == ButtonState.Pressed) ||
                    (Keyboard.GetState().IsKeyDown(Keys.Enter)))
                {
                    this.gameStarted = false;
                    this.gameOver = false;
                    this.soundEngineInstance.Stop();
                    this.score.points = 0;
                    this.score.lives = 3;
                    this.book = this.loadBooks.GetBook();
                    this.bibliographicInfo.Update(this.book.ddc, this.book.GetBibliographicInfo(), this.score.points);
                }
                else if ((GamePad.GetState(PlayerIndex.One).Buttons.Back == ButtonState.Pressed) ||
                    (Keyboard.GetState().IsKeyDown(Keys.Escape)))
                {
                    this.Exit();
                }
             }

            else
            {
                soundEngineInstance.Volume = 0.60f;
                soundEngineInstance.Play();

                // avsluta spelet
                if ((GamePad.GetState(PlayerIndex.One).Buttons.Back == ButtonState.Pressed) ||
                    (Keyboard.GetState().IsKeyDown(Keys.Escape)))
                {
                    this.Exit();
                }

                int move = 0;

                if ((GamePad.GetState(PlayerIndex.One).ThumbSticks.Right.X == 1.0f) ||
                    (GamePad.GetState(PlayerIndex.One).ThumbSticks.Left.X == 1.0f) ||
                    (GamePad.GetState(PlayerIndex.One).DPad.Right == ButtonState.Pressed) ||
                    (Keyboard.GetState().IsKeyDown(Keys.Right)))
                {
                    move = 10;
                }

                if ((GamePad.GetState(PlayerIndex.One).ThumbSticks.Right.X == -1.0f) ||
                    (GamePad.GetState(PlayerIndex.One).ThumbSticks.Left.X == - 1.0f) ||
                    (GamePad.GetState(PlayerIndex.One).DPad.Left == ButtonState.Pressed) ||
                    (Keyboard.GetState().IsKeyDown(Keys.Left)))
                {
                    move = -10;
                }

                //om bokens lodrätta koordinater är större eller lika med
                //fönstrets höjd (koordinaterna längst ned i fönstret är max, högst upp är 0)
                //minus vagnens höjd
                //minus bokens höjd
                //och boken inte redan studsar
                //det betyder alltså att boken träffat en vagn
                int myBinDdc = -1;
                string falling = "none";
                if (book.ladr >= GraphicsDevice.Viewport.Bounds.Height - binArray[0].Texture.Height - book.Texture.Height & !book.hitBin)
                {
                    book.hitBin = true;

                    for (int i = 0; i <= 9; i++)
                    {
                        //boken ramlar rakt ned
                        if ((this.binArray[i].vagr <= 550 + book.Texture.Width / 2) && ((this.binArray[i].vagr + this.binArray[i].Texture.Width) >= (550 + book.Texture.Width * 1.5)))
                        {
                            falling = "none";
                            myBinDdc = this.binArray[i].ddc;
                        }
                        //boken studsar åt vänster
                        else if ((this.binArray[i].vagr < 550 + book.Texture.Width / 2) && (this.binArray[i].vagr + this.binArray[i].Texture.Width > 550 + book.Texture.Width / 2)
                            && ((this.binArray[i].vagr + this.binArray[i].Texture.Width) - (550 + book.Texture.Width / 2) > book.Texture.Width / 2))
                        {
                            falling = "left";
                            myBinDdc = this.binArray[i].ddc;
                            soundEngineInstanceBoing.Volume = 0.50f;
                            soundEngineInstanceBoing.Play();
                        }
                        //boken studsar åt höger
                        else if ((this.binArray[i].vagr < 550 + book.Texture.Width / 2) && (this.binArray[i].vagr + this.binArray[i].Texture.Width > 550 + book.Texture.Width / 2)
                                                && ((this.binArray[i].vagr + this.binArray[i].Texture.Width) - (550 + book.Texture.Width / 2) <= book.Texture.Width / 2))
                        {
                            falling = "right";
                            myBinDdc = this.binArray[(i + 1) % 10].ddc;
                            soundEngineInstanceBoing.Volume = 0.50f;
                            soundEngineInstanceBoing.Play();
                        }
                        //boken ramlar i rätt vagn
                        if (myBinDdc == book.ddc)
                        {
                            book.hitGoalBin = true;
                        }
                    }
                }

                if (book.ladr >= GraphicsDevice.Viewport.Bounds.Height - binArray[0].Texture.Height & !book.inBin)
                {
                    if (book.hitGoalBin)
                    {
                        score.Update();
                        soundEngineInstanceGood.Volume = 0.60f;
                        soundEngineInstanceGood.Play();
                    }
                    else
                    {
                        score.Update(false);
                        soundEngineInstanceBad.Volume = 0.60f;
                        soundEngineInstanceBad.Play();
                        GamePad.SetVibration(PlayerIndex.One, 1.0f, 1.0f);
                        this.vibrationStart = gameTime.TotalGameTime;
                    }
                    book.inBin = true;
                }

                //book
                book.Update(GraphicsDevice.Viewport.Bounds.Height, falling, move, this.score.points);
                //bin
                for (int i = 0; i <= 9; i++)
                {
                    this.binArray[i].Update(move, this.min_vagr, this.max_vagr);
                }
                //wheel
                angle += 0.06f;

                //om boken lämnat fönstret så skapa en ny
                if (book.outOfFrame)
                {
                    Texture2D textureBook2 = Content.Load<Texture2D>("pix/book2");
                    this.book = this.loadBooks.GetBook();
                    this.bibliographicInfo.Update(this.book.ddc, this.book.GetBibliographicInfo(), this.score.points);
                }

                //om liv + extraliv är slut så är spelet över
                if (this.score.lives < 0)
                {
                    this.gameOver = true;
                }
            }
        }

        /// <summary>
        /// Ritar ut spelets grafiska komponenter.
        /// </summary>
        /// <param name="gameTime">Snapshot av tidsvärden.</param>
        protected override void Draw(GameTime gameTime)
        {
            GraphicsDevice.Clear(Color.White);

            if (!this.gameStarted)
            {
                spriteBatch.Begin();
                spriteBatch.Draw(startScreen, new Rectangle(0, 0, 800, 480), Color.White);
                spriteBatch.End();
            }
            else if(this.gameOver){
                spriteBatch.Begin();
                spriteBatch.Draw(endScreen, new Rectangle(0, 0, 800, 480), Color.White);
                spriteBatch.DrawString(font3, "Du fick " + this.score.points.ToString() + " poäng.", new Vector2(200, 250), Color.Black);
                spriteBatch.End();
            }
            else
            {
                spriteBatch.Begin();
                spriteBatch.Draw(background, new Rectangle(0, 0, 800, 480), Color.White);
                //nedanstående för att få rotation kring mittpunkten
                Vector2 origin = new Vector2(wheel.Width / 2, wheel.Height / 2);
                Vector2 location = new Vector2(563, 252);
                spriteBatch.Draw(wheel, location, null, Color.White, angle, origin, 1.0f, SpriteEffects.None, 1);
                location = new Vector2(463, 252);
                spriteBatch.Draw(wheel, location, null, Color.White, angle + 5, origin, 1.0f, SpriteEffects.None, 1);
                location = new Vector2(363, 252);
                spriteBatch.Draw(wheel, location, null, Color.White, angle + 10, origin, 1.0f, SpriteEffects.None, 1);
                location = new Vector2(263, 252);
                spriteBatch.Draw(wheel, location, null, Color.White, angle + 15, origin, 1.0f, SpriteEffects.None, 1);
                location = new Vector2(163, 252);
                spriteBatch.Draw(wheel, location, null, Color.White, angle + 20, origin, 1.0f, SpriteEffects.None, 1);
                location = new Vector2(63, 252);
                spriteBatch.Draw(wheel, location, null, Color.White, angle + 25, origin, 1.0f, SpriteEffects.None, 1);
                spriteBatch.End();

                bibliographicInfo.Draw(spriteBatch, font2);
                book.Draw(spriteBatch);
                score.Draw(spriteBatch, font);

                spriteBatch.Begin();
                spriteBatch.Draw(background2, new Rectangle(0, 365, 800, 115), Color.White);
                spriteBatch.End();

                for (int i = 0; i <= 9; i++)
                {
                    binArray[i].Draw(spriteBatch, font);
                }
            }
        }
    }
}

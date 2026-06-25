using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

namespace WarioHop
{
    public class Game1 : Game
    {
        private GraphicsDeviceManager _graphics;
        private SpriteBatch _spriteBatch;
        private Player player;
        private Obstacle obstacle;

        private Texture2D backgroundTexture;

        private SpriteFont gameFont;

        private bool isGameOver = false;
        private int score = 0;

        public Game1()
        {
            _graphics = new GraphicsDeviceManager(this);
            Content.RootDirectory = "Content";
            IsMouseVisible = false;

            _graphics.PreferredBackBufferWidth = 1920;
            _graphics.PreferredBackBufferHeight = 1080;
        }

        protected override void Initialize()
        {
            base.Initialize();
        }

        protected override void LoadContent()
        {
            _spriteBatch = new SpriteBatch(GraphicsDevice);

            backgroundTexture = Content.Load<Texture2D>("LightBackground");

            Texture2D playerTexture = Content.Load<Texture2D>("player");

            Texture2D obstacleTexture = Content.Load<Texture2D>("tileset_blocks");

            gameFont = Content.Load<SpriteFont>("oyunFontu");

            player = new Player(playerTexture, new Vector2(200, 925));
            obstacle = new Obstacle(obstacleTexture, new Vector2(1920, 940));
        }

        protected override void Update(GameTime gameTime)
        {
            if (GamePad.GetState(PlayerIndex.One).Buttons.Back == ButtonState.Pressed || Keyboard.GetState().IsKeyDown(Keys.Escape))
                Exit();

            if (isGameOver)
            {
                if (Keyboard.GetState().IsKeyDown(Keys.Enter))
                {
                    isGameOver = false;
                    score = 0;
                    player.Position.Y = player.GroundLevel;
                    
                    obstacle.Position.X = 1920; 
                    obstacle.Speed = 5f;
                }
                return; 
            }

            player.Update();
            obstacle.Update();

            if (obstacle.Position.X < -50)
            {
                // When obstacle is at -50, it goes back to 1920
                obstacle.Reset(1920); 
                score++; 
            }

            // Collision Check
            if (player.GetBounds().Intersects(obstacle.GetBounds()))
            {
                isGameOver = true;
            }

            base.Update(gameTime);
        }

        protected override void Draw(GameTime gameTime)
        {
            GraphicsDevice.Clear(Color.Black); 

            _spriteBatch.Begin();

            _spriteBatch.Draw(backgroundTexture, new Rectangle(0, 0, 1920, 1080), Color.White);
            player.Draw(_spriteBatch);
            obstacle.Draw(_spriteBatch);

            // Score
            _spriteBatch.DrawString(gameFont, "Score: " + score, new Vector2(20, 20), Color.White);

            // Game Over
            if (isGameOver)
            {
                _spriteBatch.DrawString(gameFont, "GAME OVER! Press ENTER to restart.", new Vector2(700, 500), Color.Red);
            }

            _spriteBatch.End();

            base.Draw(gameTime);
        }
    }
}
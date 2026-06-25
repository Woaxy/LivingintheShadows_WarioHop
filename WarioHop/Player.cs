using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

namespace WarioHop
{
    public class Player
    {
        public Texture2D Texture;
        public Vector2 Position;
        public float GroundLevel = 925f; 
        public float Scale = 2f; 

        private float verticalVelocity = 0f;
        private float gravity = 0.6f;
        private float jumpForce = -12f;
        private bool isJumping = false;

        public Player(Texture2D texture, Vector2 startPosition)
        {
            Texture = texture;
            Position = startPosition;
        }

        public void Update()
        {
            KeyboardState keyboardState = Keyboard.GetState();

            if (keyboardState.IsKeyDown(Keys.Space) && isJumping == false)
            {
                isJumping = true;
                verticalVelocity = jumpForce;
            }

            if (isJumping)
            {
                verticalVelocity += gravity; 
                Position.Y += verticalVelocity;

                if (Position.Y >= GroundLevel)
                {
                    Position.Y = GroundLevel; 
                    isJumping = false;
                    verticalVelocity = 0f;
                }
            }
        }

        public void Draw(SpriteBatch spriteBatch)
        {
            int yeniGenislik = (int)(Texture.Width * Scale);
            int yeniYukseklik = (int)(Texture.Height * Scale);

            spriteBatch.Draw(Texture, new Rectangle((int)Position.X, (int)Position.Y, yeniGenislik, yeniYukseklik), Color.White);
        }

        public Rectangle GetBounds()
        {
            //Collision box matches the scaled size
            int yeniGenislik = (int)(Texture.Width * Scale);
            int yeniYukseklik = (int)(Texture.Height * Scale);

            return new Rectangle((int)Position.X, (int)Position.Y, yeniGenislik, yeniYukseklik); 
        }
    }
}
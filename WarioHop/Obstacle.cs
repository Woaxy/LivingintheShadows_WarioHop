using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace WarioHop
{
    public class Obstacle
    {
        public Texture2D Texture;
        public Vector2 Position;
        public float Speed = 5f;
        public float Scale = 1.5f; 

        public Obstacle(Texture2D texture, Vector2 startPosition)
        {
            Texture = texture;
            Position = startPosition;
        }

        public void Update()
        {
            // Move obstacle to the left
            Position.X -= Speed;
        }

        public void Reset(float startX)
        {
            Position.X = startX;
            Speed += 1f; // Increase speed
        }

        public void Draw(SpriteBatch spriteBatch)
        {
            int newWidth = (int)(Texture.Width * Scale);
            int newHeight = (int)(Texture.Height * Scale);

            spriteBatch.Draw(Texture, new Rectangle((int)Position.X, (int)Position.Y, newWidth, newHeight), Color.White);
        }

        public Rectangle GetBounds()
        {
            // Collision box matches the scaled size
            int newWidth = (int)(Texture.Width * Scale);
            int newHeight = (int)(Texture.Height * Scale);

            return new Rectangle((int)Position.X, (int)Position.Y, newWidth, newHeight); 
        }
    }
}
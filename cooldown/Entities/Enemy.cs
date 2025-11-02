using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Cooldown.Entities
{
    public class Enemy
    {
        public Vector2 Position;
        private Texture2D _texture;

        public Enemy(Texture2D texture, Vector2 startPos)
        {
            _texture = texture;
            Position = startPos;
        }

        public void Update(GameTime gameTime, Vector2 playerPos)
        {
            // 简单追踪逻辑
            Vector2 direction = playerPos - Position;
            if (direction.Length() > 1)
            {
                direction.Normalize();
                Position += direction * 50f * (float)gameTime.ElapsedGameTime.TotalSeconds;
            }
        }

        public void Draw(SpriteBatch spriteBatch)
        {
            spriteBatch.Draw(_texture, Position, Color.Red);
        }
    }
}
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

namespace Cooldown.Entities
{
    public class Player
    {
        public Vector2 Position;
        private Texture2D _texture;
        private float _speed = 200f;

        public Player(GraphicsDevice device)
        {
            _texture = new Texture2D(device, 32, 32);
            Color[] colorData = new Color[32 * 32];
            for (int i = 0; i < colorData.Length; i++)
                colorData[i] = Color.White;
            _texture.SetData(colorData);

            Position = new Vector2(100, 300);
        }

        public void Update(GameTime gameTime)
        {
            var keyboard = Keyboard.GetState();
            float delta = (float)gameTime.ElapsedGameTime.TotalSeconds;
            
            Vector2 move = Vector2.Zero;
            if (keyboard.IsKeyDown(Keys.A) || keyboard.IsKeyDown(Keys.Left))
                move.X -= 1;
            if (keyboard.IsKeyDown(Keys.D) || keyboard.IsKeyDown(Keys.Right))
                move.X += 1;
            if (keyboard.IsKeyDown(Keys.W) || keyboard.IsKeyDown(Keys.Up))
                move.Y -= 1;
            if (keyboard.IsKeyDown(Keys.S) || keyboard.IsKeyDown(Keys.Down))
                move.Y += 1;

            if (move != Vector2.Zero)
                move.Normalize();

            Position += move * _speed * delta;
        }

        public void Draw(SpriteBatch spriteBatch)
        {
            spriteBatch.Draw(_texture, Position, Color.White);
        }
    }
}
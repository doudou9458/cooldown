using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Cooldown.Entities;
using Microsoft.Xna.Framework.Content;

namespace Cooldown.Systems
{
    public class EntityManager
    {
        private readonly ContentManager _content;
        private Texture2D _groundTexture;
        private Ground _ground;
        private Player _player;
        private Enemy _enemy;

        public EntityManager(ContentManager content)
        {
            _content = content;
        }

        public void LoadContent(GraphicsDevice device)
        {
            // Ground texture
            _groundTexture = new Texture2D(device, 1, 1);
            _groundTexture.SetData(new[] { Color.Brown });
            _ground = new Ground(_content, 4000, 100);


            // Player
            _player = new Player(device); 

            // Enemy
            Texture2D enemyTex = new Texture2D(device, 1, 1);
            enemyTex.SetData(new[] { Color.Red });
            _enemy = new Enemy(enemyTex, new Vector2(800, 300));
        }

        public void Update(GameTime gameTime)
        {
            _player.Update(gameTime);
            _enemy.Update(gameTime, _player.Position);
        }

        public void Draw(SpriteBatch spriteBatch)
        {
            _ground.Draw(spriteBatch);
            _player.Draw(spriteBatch);
            _enemy.Draw(spriteBatch);
        }
    }
}
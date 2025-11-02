using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using Cooldown.Data;

namespace Cooldown.Systems
{
    public class GameManager
    {
        private readonly EntityManager _entityManager;
        private readonly InputManager _inputManager;
        private readonly Camera2D _camera;

        public GameManager(GraphicsDevice device, ContentManager content)
        {
            _inputManager = new InputManager();
            _entityManager = new EntityManager(content);
            _entityManager.LoadContent(device);

            // Initialize camera with the current viewport
            _camera = new Camera2D(device.Viewport);
        }

        public void Update(GameTime gameTime)
        {
            _inputManager.Update();
            _entityManager.Update(gameTime);

            // Follow the player's position
            _camera.Follow(_entityManager.Player.Position);
        }

        public void Draw(SpriteBatch spriteBatch)
        {
            // Use the camera's transform matrix for world scrolling
            spriteBatch.Begin(transformMatrix: _camera.GetViewMatrix());
            _entityManager.Draw(spriteBatch);
            spriteBatch.End();
        }
    }
}
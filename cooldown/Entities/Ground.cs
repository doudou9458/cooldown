using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;

namespace Cooldown.Entities
{
    public class Ground
    {
        private Texture2D _tile;
        private int _tileSize;
        private int _worldWidth;
        private int _worldHeight;

        public Ground(ContentManager content, int worldWidth, int worldHeight)
        {
            _tile = content.Load<Texture2D>("Tiles/ground");
            _tileSize = _tile.Width;
            _worldWidth = worldWidth;
            _worldHeight = worldHeight;
        }

        public void Draw(SpriteBatch spriteBatch)
        {
            int tilesX = _worldWidth / _tileSize + 1;
            int tilesY = _worldHeight / _tileSize + 1;

            for (int x = 0; x < tilesX; x++)
            {
                for (int y = 0; y < tilesY; y++)
                {
                    spriteBatch.Draw(_tile, new Vector2(x * _tileSize, y * _tileSize), Color.White);
                }
            }
        }
    }
}
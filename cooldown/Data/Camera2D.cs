using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Cooldown.Data
{
    public class Camera2D
    {
        private Vector2 _position;
        private float _zoom;
        private float _rotation;
        private readonly Viewport _viewport;

        public Matrix Transform { get; private set; }

        public Camera2D(Viewport viewport)
        {
            _viewport = viewport;
            _zoom = 1.0f;
            _rotation = 0.0f;
            _position = Vector2.Zero;
        }

        public void Follow(Vector2 target)
        {
            // Center the camera on the target
            _position = target - new Vector2(_viewport.Width / 2f, _viewport.Height / 2f);

            // Build the transformation matrix
            Transform = Matrix.CreateTranslation(new Vector3(-_position, 0)) *
                        Matrix.CreateRotationZ(_rotation) *
                        Matrix.CreateScale(_zoom, _zoom, 1f);
        }

        public Matrix GetViewMatrix()
        {
            return Transform;
        }
    }
}
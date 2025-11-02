using Microsoft.Xna.Framework.Input;

namespace Cooldown.Systems
{
    public class InputManager
    {
        private KeyboardState _current;
        private KeyboardState _previous;

        public void Update()
        {
            _previous = _current;
            _current = Keyboard.GetState();
        }

        public bool Up => _current.IsKeyDown(Keys.W);
        public bool Down => _current.IsKeyDown(Keys.S);
        public bool Left => _current.IsKeyDown(Keys.A);
        public bool Right => _current.IsKeyDown(Keys.D);
    }
}
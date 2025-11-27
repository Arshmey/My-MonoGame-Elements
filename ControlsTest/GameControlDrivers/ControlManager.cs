using Microsoft.Xna.Framework;

namespace GameControlDrivers
{
    internal class ControlManager
    {

        public KeyboardDriver keyboard { get; init; }
        public MouseDriver mouse { get; init; }

        public ControlManager()
        {
            keyboard = new KeyboardDriver();
            mouse = new MouseDriver();
        }

        public void Update(GameWindow window)
        {
            keyboard.CheckKeyboard();
            mouse.UpdateState(window);
        }
    }
}

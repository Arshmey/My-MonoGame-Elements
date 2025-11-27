using GameControlDrivers;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace ConstructionElements.Elements
{
    internal class Button : AbstractElement
    {

        private string text;
        private Vector2 locateText;

        private bool isFocused;

        public Button(Visual visual, Vector2 locate, string text)
            : base(visual, locate)
        {
            this.text = text;
            isFocused = false;

            Vector2 measure = visual.font.MeasureString(text);
            Vector2 size = visual.texture.Bounds.Size.ToVector2();

            if (size.X < measure.X || size.Y < measure.Y)
            {
                scale = (measure / size).LengthSquared();
                rect = new Rectangle(locate.ToPoint(), new Point((int)(size.X * scale), (int)(size.Y * scale)));
                size = rect.Size.ToVector2();
            }

            locateText = locate + ((size - measure) / 2);
        }

        public override void Update(GameTime gameTime, ControlManager controlsManager)
        {
            if (IsCollision(controlsManager.mouse.GetCursor()))
            {
                isFocused = true;
            } else { isFocused = false; }
        }

        public override void Draw(SpriteBatch spriteBatch)
        {
            Color background = isFocused ? new Color(visual.background.ToVector3() / 2) : visual.background;

            spriteBatch.Draw(visual.texture, locate, null, background, 0f, Vector2.Zero, scale, SpriteEffects.None, 0);
            spriteBatch.DrawString(visual.font, text, locateText, visual.foreground);
        }
    }
}

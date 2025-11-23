using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace ConstructionElements.Elements
{
    internal class Label : AbstractTextElement
    {
        public Label(SpriteFont font, Color textColor, string text, Texture2D texture, Vector2 locate, Color elementColor)
            : base(font, textColor, text, texture, locate, elementColor)
        {
            ScaleForText();
        }

        public override void GetDraw(SpriteBatch spriteBatch)
        {
            spriteBatch.Draw(texture, locate, elementColor);
            spriteBatch.DrawString(font, text, locateText, textColor);
        }
    }
}

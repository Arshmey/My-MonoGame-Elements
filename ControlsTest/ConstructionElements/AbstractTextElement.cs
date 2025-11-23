using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace ConstructionElements.Elements
{
    internal abstract class AbstractTextElement : AbstractElement
    {
        private protected SpriteFont font;
        private protected Vector2 locateText;
        private protected Color textColor;
        public string text;


        public AbstractTextElement(SpriteFont font, Color textColor, string text, Texture2D texture, Vector2 locate, Color elementColor)
            : base(texture, locate, elementColor)
        {
            this.font = font;
            this.textColor = textColor;
            this.text = text;
        }
        private protected Vector2 TextSize() => font.MeasureString(text);

        private protected void ScaleForText()
        {
            locateText = locate + new Vector2(8, 4);

            if (!GetRect().IsEmpty)
            {
                if (GetSize().X < TextSize().X || GetSize().Y < TextSize().Y)
                {
                    scale = TextSize() / GetSize();
                    fullRectangle = new Rectangle(fullRectangle.Location,
                        new Point((int)(GetSize().X * scale.Length()), (int)(GetSize().Y * scale.Length())));
                }
            }
        }
    }
}

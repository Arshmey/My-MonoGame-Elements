using GameControlDrivers;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;

namespace ConstructionElements.Elements
{
    internal class Button : AbstractTextElement
    {
        private Action action;
        public event Action Action { add { action = value; } remove { action -= value; } }

        public Button(SpriteFont font, Color textColor, string text, Texture2D texture, Vector2 locate, Color elementColor)
            : base(font, textColor, text, texture, locate, elementColor)
        {
            ScaleForText();
            locateText = GetCenter() - (TextSize() / 2);
        }

        public override void FocusAndAction(MouseDriver mouse)
        {
            if (IsCollision(mouse.GetCursor()) && !IsFocused)
            {
                IsFocused = true;
            }
            else if (!IsCollision(mouse.GetCursor()) && IsFocused)
            {
                IsFocused = false;
            }

            if (IsFocused && mouse.LeftClick() && action is not null)
            {
                action.Invoke();
            }
        }

        public override void GetDraw(SpriteBatch spriteBatch)
        {
            switch (!IsFocused)
            {
                case true:
                    spriteBatch.Draw(texture, locate, null, elementColor, 0f, Vector2.Zero, scale.Length(), 0, 0f);
                    spriteBatch.DrawString(font, text, locateText, textColor);
                    break;
                case false:
                    spriteBatch.Draw(texture, locate, null, new Color(elementColor.ToVector3() / 2), 0f, Vector2.Zero, scale.Length(), 0, 0f);
                    spriteBatch.DrawString(font, text, locateText, textColor);
                    break;
            }
        }
    }
}

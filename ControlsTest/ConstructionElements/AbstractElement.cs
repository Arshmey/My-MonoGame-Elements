using GameControlDrivers;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace ConstructionElements.Elements
{
    internal abstract class AbstractElement
    {

        private protected Texture2D texture;
        private protected Vector2 locate;
        private protected Color elementColor;

        public Rectangle fullRectangle;
        private protected Vector2 scale;
        private protected bool IsFocused;

        public AbstractElement(Texture2D texture, Vector2 locate, Color elementColor)
        {
            this.texture = texture;
            this.locate = locate;
            this.elementColor = elementColor;

            fullRectangle = texture is not null ? new Rectangle(locate.ToPoint(), texture.Bounds.Size) : Rectangle.Empty;
            scale = ConstantElementSettings.STANDART_SCALE;
            IsFocused = false;
        }

        public Rectangle GetRect() => fullRectangle;

        public Vector2 GetSize() => fullRectangle.Size.ToVector2();

        public Vector2 GetLocate() => locate;

        public Vector2 GetCenter()
        {
            return locate + (GetSize() / 2);
        }

        public virtual void FocusAndAction(MouseDriver mouse) { }

        public virtual void KeyboardAction(KeyboardDriver keyboard) { }

        public virtual bool IsCollision(Rectangle rectOther)
        {
            bool collisionX = fullRectangle.X < rectOther.X + rectOther.Width
                && fullRectangle.X + fullRectangle.Width > rectOther.X;

            bool collisionY = fullRectangle.Y < rectOther.Y + rectOther.Height
                && fullRectangle.Y + fullRectangle.Height > rectOther.Y;

            return collisionX && collisionY;
        }

        public abstract void GetDraw(SpriteBatch spriteBatch);
    }
}

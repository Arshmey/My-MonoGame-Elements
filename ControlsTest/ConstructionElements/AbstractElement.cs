using GameControlDrivers;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;

namespace ConstructionElements
{
    internal abstract class AbstractElement
    {

        private protected Visual visual;
        private protected Vector2 locate;

        private protected float scale;
        private protected Rectangle rect;

        public AbstractElement(Visual visual, Vector2 locate)
        {
            this.visual = visual;
            this.locate = locate;

            scale = new Vector2(MathF.Sqrt(0.5f)).LengthSquared();
            rect = new Rectangle(locate.ToPoint(), visual.texture.Bounds.Size);
        }

        public abstract void Update(GameTime gameTime, ControlManager controlsManager);

        public abstract void Draw(SpriteBatch spriteBatch);

        public virtual bool IsCollision(Rectangle rectOther)
        {
            bool collisionX = rect.X < rectOther.X + rectOther.Width
                && rect.X + rect.Width > rectOther.X;

            bool collisionY = rect.Y < rectOther.Y + rectOther.Height
                && rect.Y + rect.Height > rectOther.Y;

            return collisionX && collisionY;
        }
    }
}

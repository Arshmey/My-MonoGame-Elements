using GameControlDrivers;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace ConstructionElements.Elements
{
    internal class Lable : AbstractElement
    {

        private string text;

        public Lable(Visual visual, Vector2 locate, string text)
            : base(visual, locate) 
        {
            this.text = text;
        }

        public override void Update(GameTime gameTime, ControlManager controlsManager) { }

        public override void Draw(SpriteBatch spriteBatch)
        {
            spriteBatch.DrawString(visual.font, text, locate, visual.foreground);
        }
    }
}

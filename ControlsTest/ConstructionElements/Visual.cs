using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace ConstructionElements
{
    internal class Visual
    {

        public Texture2D texture;
        public SpriteFont font;

        public Color background;
        public Color foreground;

        public Visual(Texture2D texture = null, SpriteFont font = null,
            Color background = new Color(), Color foreground = new Color())
        {
            this.texture = texture;
            this.font = font;

            this.background = background;
            this.foreground = foreground;
        }
    }
}

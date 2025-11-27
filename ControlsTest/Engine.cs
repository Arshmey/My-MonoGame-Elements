using ConstructionElements;
using ConstructionElements.Elements;
using GameControlDrivers;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System.Collections.Concurrent;
using System.IO;
using System.Reflection.Emit;

namespace ComtrolsTest
{
    public class Engine : Game
    {
        private GraphicsDeviceManager graphics;
        private SpriteBatch spriteBatch;
        private Rectangle screen;
        private ControlManager controlsManager;

        private ConcurrentDictionary<string, object> contents;
        private Button button1;
        private Button button2;
        private Lable lable;

        public Engine()
        {
            graphics = new GraphicsDeviceManager(this);
            Content.RootDirectory = "Content";
            IsMouseVisible = true;
        }

        protected override void Initialize()
        {
            screen = Window.ClientBounds;
            controlsManager = new ControlManager();

            contents = new ConcurrentDictionary<string, object>();
            base.Initialize();
        }

        protected override void LoadContent()
        {
            spriteBatch = new SpriteBatch(GraphicsDevice);
            LoadFiles();

            Visual buttonVisual = new Visual((Texture2D)contents["Button"], (SpriteFont)contents["Font"], Color.White, Color.White);
            Visual font = new Visual(new Texture2D(GraphicsDevice, 1, 1), (SpriteFont)contents["Font"], default, Color.White);
            button1 = new Button(buttonVisual, new Vector2(8, 8), "New Game");
            button2 = new Button(buttonVisual, new Vector2(8, 64), "Load Game");
            lable = new Lable(font, new Vector2(8, 128), "Test Lable AHahhaha");
        }

        protected override void Update(GameTime gameTime)
        {
            controlsManager.Update(Window);

            button1.Update(gameTime, controlsManager);
            button2.Update(gameTime, controlsManager);
            base.Update(gameTime);
        }

        protected override void Draw(GameTime gameTime)
        {
            GraphicsDevice.Clear(Color.CornflowerBlue);
            spriteBatch.Begin();
            button1.Draw(spriteBatch);
            button2.Draw(spriteBatch);
            lable.Draw(spriteBatch);
            spriteBatch.End();
            base.Draw(gameTime);
        }

        private void LoadFiles()
        {
            foreach (string path in Directory.GetDirectories(Content.RootDirectory))
            {
                string foldername = new DirectoryInfo(path).Name;

                foreach (string filePath in Directory.GetFiles(Path.Combine(Content.RootDirectory, foldername)))
                {
                    string fileName = Path.GetFileNameWithoutExtension(filePath);

                    contents.TryAdd(fileName, Content.Load<object>(Path.Combine(foldername, fileName)));
                }
            }
        }
    }
}

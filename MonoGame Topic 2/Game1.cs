using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

namespace MonoGame_Topic_2
{
    public class Game1 : Game
    {
        private GraphicsDeviceManager _graphics;
        private SpriteBatch _spriteBatch;
        Rectangle window;
        Texture2D circleTexture;
        Texture2D rectangleTexture;
        Rectangle rec1;
        Rectangle cir1;
        Rectangle topRect;
        Rectangle halfRect;
        Rectangle bottomRect;
        Rectangle centerTopRect;
        Rectangle centerCircle;
        SpriteFont textFont;
        public Game1()
        {
            _graphics = new GraphicsDeviceManager(this);
            Content.RootDirectory = "Content";
            IsMouseVisible = true;
        }

        protected override void Initialize()
        {
            window = new Rectangle(0, 0, 800, 600);
            _graphics.PreferredBackBufferWidth = window.Width;
            _graphics.PreferredBackBufferHeight = window.Height;
            _graphics.ApplyChanges();
            rec1 = new Rectangle(50, 50, 75, 200);
            cir1 = new Rectangle(300, 25, 150, 85);
            topRect = new Rectangle(0, 0, window.Width, 15);
            halfRect = new Rectangle(0, 20, window.Width/2, 15);
            bottomRect = new Rectangle(0, 585, window.Width, 20);
            centerCircle = new Rectangle(window.Width/2-25, window.Height/2-25, 100, 100);
            centerTopRect = new Rectangle(400, 0, 50, 50);
            

            base.Initialize();
        }

        protected override void LoadContent()
        {
            _spriteBatch = new SpriteBatch(GraphicsDevice);
            circleTexture = Content.Load<Texture2D>("circle");
            rectangleTexture = Content.Load<Texture2D>("rectangle");
            textFont = Content.Load<SpriteFont>("Text Font");


            // TODO: use this.Content to load your game content here
        }

        protected override void Update(GameTime gameTime)
        {
            if (GamePad.GetState(PlayerIndex.One).Buttons.Back == ButtonState.Pressed || Keyboard.GetState().IsKeyDown(Keys.Escape))
                Exit();

            

            base.Update(gameTime);
        }

        protected override void Draw(GameTime gameTime)
        {
            GraphicsDevice.Clear(Color.Black);
            _spriteBatch.Begin();
            _spriteBatch.Draw(rectangleTexture, rec1, Color.RoyalBlue);
            _spriteBatch.Draw(circleTexture, cir1, Color.RosyBrown);
            _spriteBatch.Draw(rectangleTexture, topRect, Color.Red);
            _spriteBatch.Draw(rectangleTexture, halfRect, Color.BlueViolet);
            _spriteBatch.Draw(rectangleTexture, bottomRect, Color.LightPink);
            _spriteBatch.Draw(circleTexture, centerCircle, Color.PaleVioletRed);
            _spriteBatch.Draw(rectangleTexture, centerTopRect, Color.PaleVioletRed);
            _spriteBatch.DrawString(textFont, "Hello!", new Vector2(10, 10), Color.PaleGoldenrod);
            _spriteBatch.End();
            
            base.Draw(gameTime);
        }
    }
}

using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using System.Collections.Generic;
using System.Security.Authentication.ExtendedProtection;

namespace Summative_Game___Breakout //Maxym F.
{

    enum Screen 
    {
        introScreen,
        gameScreen,
        winnerScreen,
        loserScreen
    }




    public class Game1 : Game
    {

        private GraphicsDeviceManager _graphics;
        private SpriteBatch _spriteBatch;

        int score; //Remember to use score++ when doing the if for the ball hitting the blocks.

        Rectangle window;
        Rectangle blockRect;
        Rectangle paddleRect;
        Rectangle ballRect;

        List<Block> blocks;

        Ball ball;

        Texture2D blockTexture;
        
        Texture2D ballTexture;
       
        Texture2D paddleTexture;

        KeyboardState keyboardState;

        Vector2 paddleSpeed;
        Vector2 ballSpeed;

        public Game1()
        {
            _graphics = new GraphicsDeviceManager(this);
            Content.RootDirectory = "Content";
            IsMouseVisible = true;
        }

        protected override void Initialize()
        {
            // TODO: Add your initialization logic here

            score = 0;

            window = new Rectangle(0, 0, 800, 600);

            _graphics.PreferredBackBufferWidth = window.Width;
            _graphics.PreferredBackBufferHeight = window.Height;
            _graphics.ApplyChanges();


            //    x ,  y , width, height
            paddleRect = new Rectangle(365, 450, 75, 23); 
            ballRect = new Rectangle(375, 400, 50, 50);
            blockRect = new Rectangle();


           
            blocks = new List<Block>();

            base.Initialize();

            for (int x = 0; x < (window.Width - 100) / 100; x++) 
            {
                for (int y = 0; y < 5; y++) 
                {
                    blocks.Add(new Block(new Rectangle(105 * x + 35 , 50 * y + 50, 100, 25), blockTexture));

                }
            }

            ball = new Ball(ballTexture, ballRect);

        }

        protected override void LoadContent()
        {
            _spriteBatch = new SpriteBatch(GraphicsDevice);

            // TODO: use this.Content to load your game content here

            paddleTexture = Content.Load<Texture2D>("Images/paddle");
            ballTexture = Content.Load<Texture2D>("Images/verity");
            blockTexture = Content.Load<Texture2D>("Images/brick");
        }

        protected override void Update(GameTime gameTime)
        {
            if (GamePad.GetState(PlayerIndex.One).Buttons.Back == ButtonState.Pressed || Keyboard.GetState().IsKeyDown(Keys.Escape))
                Exit();

            // TODO: Add your update logic here

            keyboardState = Keyboard.GetState();

            paddleSpeed = new Vector2(0, 0);
            ballSpeed = new Vector2(2, 2);
            
           
            //Paddle:

            if (keyboardState.IsKeyDown(Keys.A) && paddleRect.X <= window.Width) 
            {
                paddleSpeed.X += -3;
            }

            if (keyboardState.IsKeyDown(Keys.D) && paddleRect.X < window.Width) 
            {
                paddleSpeed.X += 3;
            }

            if (paddleRect.Left <= window.Left) 
            {
                paddleSpeed.X += 3;
            }

            if (paddleRect.Right >= window.Width) 
            {
                paddleSpeed.X += -3;
            }


            //Ball:


            


            //if (ballRect.Right >= window.Right || ballRect.Bottom <= window.Bottom)
            //{
            //    ballSpeed.Y *= -1;
            //}

            //if (ballRect.Left <= window.Left || ballRect.Top >= window.Top)
            //{
            //    ballSpeed.Y *= -1;
            //}





            ball.Update(window, paddleRect);

            paddleRect.Offset(paddleSpeed);
            ballRect.Offset(ballSpeed);
           
            base.Update(gameTime);
        }

        protected override void Draw(GameTime gameTime)
        {
            GraphicsDevice.Clear(Color.CornflowerBlue);

            // TODO: Add your drawing code here

            _spriteBatch.Begin();

            

            _spriteBatch.Draw(paddleTexture, paddleRect, Color.White);

            foreach (Block block in blocks) 
            {
                block.Draw(_spriteBatch);
            }

            ball.Draw(_spriteBatch);

            _spriteBatch.End();

            base.Draw(gameTime);
        }
    }
}

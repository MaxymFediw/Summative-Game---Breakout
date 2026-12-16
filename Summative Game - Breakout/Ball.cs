using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Summative_Game___Breakout
{


    public class Ball
    {

        private Vector2 _speed;
        private Rectangle _rect;
        private Texture2D _texture;
        private Rectangle _paddleRect;
        public bool _paddleMovementRight;

        KeyboardState keyboardState;


        

        public Rectangle Paddle 
        {
            get { return _paddleRect; }
            set { _paddleRect = value; }
        }

        public Ball(Texture2D ballTexture, Rectangle ballRect) 
        {

            _paddleMovementRight = false;
            
            _rect = ballRect;
            
            _texture = ballTexture;

         //                      x, y
            _speed = new Vector2(0, -2);
        }
        
        public void Update(Rectangle window, Rectangle paddleRect)
        {

            keyboardState = Keyboard.GetState();

            _rect.X += (int)_speed.X;
            _rect.Y += (int)_speed.Y;

            if (_rect.Top <= window.Top && _rect.Bottom >= window.Bottom) 
            {
                _speed.Y *= -1;
            }

            if (_rect.Bottom == paddleRect.Top && (_rect.Left <= paddleRect.Right && _rect.Right >= paddleRect.Left))
            {
                _speed.Y *= -1;
            }

            if (_rect.Top <= window.Top)
            {
                _speed.Y *= -1;
            }

            if (_rect.Right == window.Right || _rect.Left == window.Left) 
            {
                _speed.Y *= -1;
            }

            if (keyboardState.IsKeyDown(Keys.D)) 
            {
                _paddleMovementRight = true;
            }

            if (_paddleMovementRight = true || _rect.Bottom == paddleRect.Top && (_rect.Left <= paddleRect.Right && _rect.Right >= paddleRect.Left)) 
            {
                _speed.X += 1;
            }

            //Fix ts ^^
        }

        public void Draw(SpriteBatch spriteBatch)
        {
            spriteBatch.Draw(_texture, _rect, Color.White);
        }



    }



}

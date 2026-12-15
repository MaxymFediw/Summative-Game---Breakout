using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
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

        public Ball(Texture2D ballTexture, Rectangle ballRect) 
        {
            
            
            _rect = ballRect;
            
            _texture = ballTexture;

         //                      x, y
            _speed = new Vector2(0, -2);
        }
        
        public void Update(Rectangle window)
        {
            _rect.X += (int)_speed.X;
            _rect.Y += (int)_speed.Y;

            if (_rect.Top <= window.Top && _rect.Bottom >= window.Bottom) 
            {
                _speed.Y *= -1;
            }

           

        }

        public void Draw(SpriteBatch spriteBatch)
        {
            spriteBatch.Draw(_texture, _rect, Color.White);
        }

    }



}

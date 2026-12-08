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

        public Ball(Texture2D ballTexture, Vector2 speed, Rectangle location) 
        {
            
            _speed = speed;
            _rect = location;
            
            _texture = ballTexture;
            

        }
        
        public void Update(Rectangle window)
        {
            _rect.X += (int)_speed.X;

            //if (window.Contains != ) 
            //{
                
            //}


        }

        public void Draw(SpriteBatch spriteBatch)
        {
            spriteBatch.Draw(_texture, _rect, Color.White);
        }

    }



}

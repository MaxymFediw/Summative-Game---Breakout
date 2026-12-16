using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Numerics;
using System.Security.Principal;
using System.Text;
using System.Threading.Tasks;

namespace Summative_Game___Breakout
{


    public class Paddle
    {
        private Vector2 _speed;
        private Rectangle _paddle;
        private Texture2D _texture;



        public Paddle(Vector2 speed, Rectangle paddle, Texture2D paddleTexture)
        {
            _speed = speed;
            _paddle = paddle;
            _texture = paddleTexture;

        }

        public void Update() 
        {
            
        }

        public void Draw(SpriteBatch spriteBatch) 
        {
            
        }

    }

    




}

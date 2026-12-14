using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using System.Linq;
using System.Runtime.InteropServices.Marshalling;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Xna.Framework.Graphics;

namespace Summative_Game___Breakout
{

  

    public class Block
    {

        private Rectangle _rect;
        private Texture2D _texture;
        
        public Block(Rectangle location, Texture2D texture) 
        {
            _rect = location;
            _texture = texture;

        }

        public void Draw(SpriteBatch spriteBatch) 
        {
            spriteBatch.Draw(_texture, _rect, Color.White);
        }

    }








}

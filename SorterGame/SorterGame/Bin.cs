using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework;

namespace SorterGame
{
    /// <summary>
    /// Representerar en vagn i återlämningsmaskinen.
    /// </summary>
    public class Bin
    {
        public Texture2D Texture { get; set; }
        public bool outOfFrame { get; set; }
        public int ddc { get; set; }
        public int vagr  { get; set; }
        public int ladr { get; set; }

        /// <summary>
        /// Konstruktor för att initiera objektet med en textur, en ddc-kod, fönsterhöjd, vågrätt position, outOfFrame.
        /// </summary>
        /// <param name="texture">Vagnens textur.</param>
        /// <param name="ddc">Ddc-kod, endast huvudkoden mellan 0-9.</param>
        /// <param name="viewportHeight">Höjd på fönstret.</param>
        /// <param name="vagr">Vågrätt position.</param>
        public Bin(Texture2D texture, int ddc = 0, int viewportHeight = 0, int vagr = 0)
        {
            this.Texture = texture;
            this.ddc = ddc;

            this.ladr = viewportHeight - this.Texture.Height;

            this.vagr = vagr;

            this.outOfFrame = false;
        }

        /// <summary>
        /// Uppdaterar vagnens position.
        /// </summary>
        /// <param name="move">Vagnens rörelse.</param>
        /// <param name="min_vagr">Min för vågrätt position.</param>
        /// <param name="max_vagr">Max för vågrätt position.</param>
        public void Update(int move, int min_vagr, int max_vagr)
        {
            this.vagr += move;

            if (this.vagr > max_vagr)
            {
                this.vagr = min_vagr + (this.vagr - max_vagr);
            }

            if (this.vagr < min_vagr)
            {
                this.vagr = max_vagr + (this.vagr - min_vagr);
            }
        }

        /// <summary>
        /// Ritar ut vagnen.
        /// </summary>
        /// <param name="spriteBatch">SpriteBatch för att rita ut vagnen.</param>
        /// <param name="font">SpriteFont att skriva ut ddc-koden med.</param>
        public void Draw(SpriteBatch spriteBatch, SpriteFont font)
        {
            spriteBatch.Begin();
            spriteBatch.Draw(this.Texture, new Vector2(this.vagr, this.ladr), Color.White);
            spriteBatch.DrawString(font, this.ddc.ToString() + "00", new Vector2(this.vagr+75, this.ladr+30), Color.Black);
            spriteBatch.End();
        }
    }
}

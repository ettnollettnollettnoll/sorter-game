using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework;

namespace SorterGame
{
    /// <summary>
    /// Håller reda på poäng och liv i spelet.
    /// </summary>
    class Score
    {
        public Texture2D Texture1 { get; set; }
        public Texture2D Texture2 { get; set; }
        public int points { get; set; }
        public int lives { get; set; }

        private int vagr = 600;
        private int ladr = 10;

        /// <summary>
        /// Konstruktor för att initiera objektet med två texturer, antalet poäng och antalet extraliv.
        /// </summary>
        /// <param name="texture1">Objektets bakgrundstextur.</param>
        /// <param name="texture2">Extralivens textur.</param>
        /// <param name="points">Antalet poäng.</param>
        /// <param name="lives">Antalet extraliv.</param>
        public Score(Texture2D texture1, Texture2D texture2, int points = 0, int lives = 3)
        {
            this.Texture1 = texture1;
            this.Texture2 = texture2;
            this.points = points;
            this.lives = lives;
        }

        /// <summary>
        /// Uppdaterar antalet poäng och extraliv.
        /// </summary>
        /// <param name="hit">Anger om en bok hamnat i rätt vagn eller ej.</param>
        public void Update(bool hit = true)
        {
            if (hit)
            {
                this.points += 10;
            }
            else
            {
                this.lives--;
            }
        }

        /// <summary>
        /// Ritar ut poängen och antalet extraliv.
        /// </summary>
        /// <param name="spriteBatch">SpriteBatch för att rita ut poäng och extraliv.</param>
        /// <param name="font">SpriteFont att skriva ut poängen med.</param>
        public void Draw(SpriteBatch spriteBatch, SpriteFont font)
        {
            spriteBatch.Begin();
            spriteBatch.Draw(this.Texture1, new Vector2(this.vagr, this.ladr), Color.White);
            for (int i = 0; i < this.lives; i++)
            {
                spriteBatch.Draw(this.Texture2, new Vector2(this.vagr + this.Texture1.Width + (this.Texture2.Width * i), this.ladr + 8), Color.White);
            }
            spriteBatch.DrawString(font, this.points.ToString(), new Vector2(this.vagr + this.Texture1.Width, this.ladr + 42), Color.Black);
            spriteBatch.End();
        }
    }
}

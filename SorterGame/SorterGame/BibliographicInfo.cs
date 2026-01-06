using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework;

namespace SorterGame
{
    /// <summary>
    /// Representerar bibliografisk information och ritar ut ett katalogkort.
    /// </summary>
    class BibliographicInfo
    {
        public Texture2D Texture { get; set; }

        private int ddc = 0;

        private IDictionary<string, string> bibliographicDict;

        private Random rnd = new Random();
        private int rndNo = 0;

        private int points = 0;

        private int vagr = 330;
        private int ladr = 10;

        /// <summary>
        /// Konstruktor för att initiera objektet med en textur, en ddc-kod, bibliografisk information och poäng.
        /// </summary>
        /// <param name="texture">Katalogkortets textur.</param>
        /// <param name="ddc">Ddc-kod som ska visas, endast huvudkoden mellan 0-9.</param>
        /// <param name="bibliographicDict">Bibliografisk information som ska visas.</param>
        /// <param name="points">Poäng som ska visas.</param>
        public BibliographicInfo(Texture2D texture, int ddc, IDictionary<string, string> bibliographicDict, int points)
        {
            this.Texture = texture;
            this.ddc = ddc;
            this.points = points;
            this.bibliographicDict = bibliographicDict;
        }

        /// <summary>
        /// Uppdaterar den bibliografiska informationen och sätter rndNo till 0 eller 1.
        /// </summary>
        /// <param name="ddc">Ddc-kod som ska visas, endast huvudkoden mellan 0-9.</param>
        /// <param name="bibliographicDict">Bibliografisk information som ska visas.</param>
        /// <param name="points">Poäng som ska visas.</param>
        public void Update(int ddc, IDictionary<string, string> bibliographicDict, int points)
        {
            this.ddc = ddc;
            this.points = points;
            this.bibliographicDict = bibliographicDict;
            this.rndNo = this.rnd.Next(2); // creates a number between 0 and 1
        }

        /// <summary>
        /// Ritar ut ett katalogkort.
        /// </summary>
        /// <param name="spriteBatch">SpriteBatch för att rita ut katalogkortet.</param>
        /// <param name="font">SpriteFont att skriva ut informationen med.</param>
        public void Draw(SpriteBatch spriteBatch, SpriteFont font)
        {
            spriteBatch.Begin();
            spriteBatch.Draw(this.Texture, new Vector2(this.vagr, this.ladr), Color.White);

            if (this.points < 20)
            {
                spriteBatch.DrawString(font, this.ddc.ToString() + "00", new Vector2(this.vagr + 10 , this.ladr + 3), Color.Black);
                spriteBatch.DrawString(font, this.bibliographicDict["author"], new Vector2(this.vagr + 13, this.ladr + 38), Color.Black);
                spriteBatch.DrawString(font, this.bibliographicDict["title"], new Vector2(this.vagr + 13, this.ladr + 63), Color.Black);
                spriteBatch.DrawString(font, this.bibliographicDict["subject"], new Vector2(this.vagr + 13, this.ladr + 113), Color.Black);
                spriteBatch.DrawString(font, this.bibliographicDict["sab"], new Vector2(this.vagr + 13, this.ladr + 138), Color.Black);
            }
            else if (this.points < 70)
            {
                spriteBatch.DrawString(font, this.bibliographicDict["author"], new Vector2(this.vagr + 13, this.ladr + 38), Color.Black);
                spriteBatch.DrawString(font, this.bibliographicDict["title"], new Vector2(this.vagr + 13, this.ladr + 63), Color.Black);
                if(this.rndNo == 1)
                {
                    spriteBatch.DrawString(font, this.bibliographicDict["subject"], new Vector2(this.vagr + 13, this.ladr + 113), Color.Black);
                }
                else
                {
                    spriteBatch.DrawString(font, this.bibliographicDict["sab"], new Vector2(this.vagr + 13, this.ladr + 138), Color.Black);
                }
            }
            else
            {
                spriteBatch.DrawString(font, this.bibliographicDict["author"], new Vector2(this.vagr + 13, this.ladr + 38), Color.Black);
                spriteBatch.DrawString(font, this.bibliographicDict["title"], new Vector2(this.vagr + 13, this.ladr + 63), Color.Black);
            }

            spriteBatch.End();
        }
    }
}

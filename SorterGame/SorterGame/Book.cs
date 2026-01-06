using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework;

namespace SorterGame
{
    /// <summary>
    /// Representerar en bok.
    /// </summary>
    class Book
    {
        public Texture2D Texture { get; set; }

        //bokens dewey-kod
        public int ddc { get; set; }

        //ett antal flaggor för att avgöra vilket tillstånd en bok befinner sig i
        public bool hitBin { get; set; }
        public bool hitGoalBin { get; set; }
        public bool inBin { get; set; }
        public bool outOfFrame { get; set; }
        public int bounce { get; set; }
        public int vagr { get; set; }
        public int ladr { get; set; }

        //bibliografisk information
        private IDictionary<string, string> bibliographicDict;

        //bokens eventuella lutning
        private float bookAngle = 0;

        //bokens hastighet
        private int speed = 1;

        //det håll boken eventuellt studsar åt
        private string falling = "";

        /// <summary>
        /// Konstruktor för att initiera objektet med en textur, en ddc-kod och bibliografisk information.
        /// </summary>
        /// <param name="texture">Bokens textur.</param>
        /// <param name="ddc">Bokens ddc-kod, endast huvudkoden mellan 0-9.</param>
        /// <param name="title">Bokens titel.</param>
        /// <param name="author">Bokens upphovsman.</param>
        /// <param name="sab">Bokens sab-kod.</param>
        /// <param name="subject">Bokens ämne.</param>
        public Book(Texture2D texture, int ddc = 0, string title = "", string author = "", string sab = "", string subject = "")
        {
            Texture = texture;
            this.ddc = ddc;

            this.bibliographicDict = new Dictionary<string, string>();
            this.bibliographicDict["title"] = title;
            this.bibliographicDict["author"] = author;
            this.bibliographicDict["sab"] = sab;
            this.bibliographicDict["subject"] = subject;

            this.ladr = 127;
            this.vagr = this.vagr - this.Texture.Width;
            this.bounce = 0;

            this.hitBin = false;
            this.hitGoalBin = false;
            this.inBin = false;
            this.outOfFrame = false;

        }

        /// <summary>
        /// Uppdaterar bokens position och flaggan outOfFrame.
        /// </summary>
        /// <param name="viewportHeight">Fönstrets höjd, avgör när boken är outOfFrame.</param>
        /// <param name="falling">Det håll boken eventuellt studsar åt.</param>
        /// <param name="move">Bokens rörelse.</param>
        /// <param name="points">Spelarens poäng, avgör bokens fart.</param>
        public void Update(int viewportHeight, string falling, int move, int points)
        {
            if(points > 30)
            {
                this.speed = 2;
            }

            if (points > 90)
            {
                this.speed = 3;
            }

            if (points > 140)
            {
                this.speed = 4;
            }

            if (points > 190)
            {
                this.speed = 5;
            }

            if (bounce > 0)
            {
                if (this.falling == "right")
                {
                    this.bookAngle += 0.1f;
                }
                else if (this.falling == "left")
                {
                    this.bookAngle -= 0.1f;
                }
            }
            else
            {
                //this.bookAngle = 0;
            }

            if (falling != "none") {
                bounce = 1;
                this.falling = falling;
            }

            //om boken studsar
            if (bounce > 0)
            {
                if (bounce < 21)
                {
                    this.ladr -= 15;
                }
                bounce += 1;
                
                if(this.falling == "left"){
                    this.vagr -= 2;
                }
                else
                {
                    this.vagr += 2;
                }
            }

            if (this.vagr > 550 || this.hitBin)
            {
                if (this.ladr > viewportHeight)
                {
                    //this.vagr = 0 - this.Texture.Width;
                    //this.ladr = 50;
                }
                else
                {
                    this.ladr += 10;
                }
            }
            else
            {
                this.vagr += this.speed;
            }

            if (this.ladr > viewportHeight)
            {
                this.outOfFrame = true;
            }

            if (this.hitBin)
            {
                this.vagr += move;
            }
        }

        /// <summary>
        /// Ritar ut boken.
        /// </summary>
        /// <param name="spriteBatch">SpriteBatch för att rita ut boken.</param>
        public void Draw(SpriteBatch spriteBatch)
        {
            Vector2 bookLocation = new Vector2(this.vagr, this.ladr);
            Rectangle bookSourceRectangle = new Rectangle(0, 0, this.Texture.Width, this.Texture.Height);
            Vector2 bookOrigin = new Vector2(this.Texture.Width / 2, this.Texture.Height);

            spriteBatch.Begin();
            //http://gamedev.stackexchange.com/questions/51508/weird-behavior-with-xna-spritebatch-draw-origin
            spriteBatch.Draw(this.Texture, new Vector2(this.vagr + (this.Texture.Width), this.ladr + (this.Texture.Height)), null, Color.White, this.bookAngle, bookOrigin, 1.0f, SpriteEffects.None, 1);
            spriteBatch.End();
        }

        /// <summary>
        /// Returnerar bokens bibliografiska information.
        /// </summary>
        /// <returns>Bokens bibliografiska information.</returns>
        public IDictionary<string, string> GetBibliographicInfo()
        {
            return this.bibliographicDict;
        }
    }
}

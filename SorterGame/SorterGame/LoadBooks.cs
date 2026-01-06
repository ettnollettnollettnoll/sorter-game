using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework;

namespace SorterGame
{
    /// <summary>
    /// Läser in och returnerar böcker.
    /// </summary>
    class LoadBooks
    {
        private int prevBook = -1;
        private Random rnd = new Random();
        private Texture2D texture;

        /// <summary>
        /// Konstruktor för att initiera objektet med en textur.
        /// </summary>
        /// <param name="texture">Böckernas textur.</param>
         public LoadBooks(Texture2D texture)
        {
            this.texture = texture;
        }

         /// <summary>
         /// Returnerar en bok.
         /// </summary>
         /// <returns>En bok.</returns>
        public Book GetBook()
        {
            int rndNo = this.rnd.Next(50); // returnerar ett nummer mellan 0 och 49
            while (rndNo == this.prevBook)
            {
                rndNo = rnd.Next(50);
            }
            this.prevBook = rndNo;
            
            Book[] bookArray = new Book[50];
            bookArray[0] = new Book(texture, 0, "1852 års samling af svenska\nanekdoter", "Stenman, I G", "B", "Allmänt och blandat");
            bookArray[1] = new Book(texture, 1, "Avhandling om den mänskliga\nnaturen", "Hume, David", "Dd", "Kunskapsteori");
            bookArray[2] = new Book(texture, 2, "Hugonis de Sancto Victore\nOpera", "Hugo av Saint-Victor", "Cdb", "Religion");
            bookArray[3] = new Book(texture, 3, "Bureaucracy in the modern\nstate", "Pierre, Jon", "Od", "Förvaltning");
            bookArray[4] = new Book(texture, 4, "Actes du sixième Congrès\ninternational des linguistes", "Lejeune, Michel", "F", "Språkvetenskap");
            bookArray[5] = new Book(texture, 5, "Geology applied to\nengineering", "West, Terry R", "Ud", "Ingenjörsgeologi");
            bookArray[6] = new Book(texture, 6, "Dállodoallu : historjá,\nneavvut, doahpagat", "Solbakk, Aage", "Qd-db=uea", "Lantbruk");
            bookArray[7] = new Book(texture, 7, "Art and social tension\nin southern Benin", "Adande, C Joseph", "Ia-pcdc", "Konst Allmänt");
            bookArray[8] = new Book(texture, 8, "American ballads and\nsongs", "Pound, Louise", "Heq.07", "Skönlitteratur");
            bookArray[9] = new Book(texture, 9, "The prehistoric exploration\n& colonisation of the Pacific", "Irwin, Geoffrey", "Kr.2", "Historia Oceanien Forntiden");
            bookArray[10] = new Book(texture, 0, "Vägen till C", "Bilting, Ulf", "Pubbz C", "C (programspråk)");
            bookArray[11] = new Book(texture, 1, "Råttmannen :\nett fall av tvångsneuros", "Freud, Sigmund", "Docba", "Psykoanalys");
            bookArray[12] = new Book(texture, 2, "Illusionen om Gud", "Dawkins, Richard", "C:d", "Ateism");
            bookArray[13] = new Book(texture, 3, "Vår ekonomi", "Eklund, Klas", "Qad-c", "Nationalekonomi");
            bookArray[14] = new Book(texture, 4, "Klingon for the\ngalactic traveler", "Okrand, Marc", "Fy", "Språkvetenskap");
            bookArray[15] = new Book(texture, 5, "Om naturvetenskapen", "Einstein, Albert", "Ucc", "Fysik");
            bookArray[16] = new Book(texture, 6, "Internmedicin", "Berglund, Göran", "Ve", "Internmedicin");
            bookArray[17] = new Book(texture, 7, "Leonardo da Vinci :\nliv och verk", "Buchholz, Elke Linda", "Ibz", "Konst");
            bookArray[18] = new Book(texture, 8, "Röda rummet", "Strindberg, August", "Hc.01", "Skönlitteratur");
            bookArray[19] = new Book(texture, 9, "100 år i Rynninge", "Wentzel, Ann-Marie", "Ncad", "Geografi Örebro");
            bookArray[20] = new Book(texture, 0, "Sociala medier &\nhärskartekniker", "Nyberg, Annakarin", "Bv", "Informationsteknik");
            bookArray[21] = new Book(texture, 1, "Tractatus\nlogico-philosophicus", "Wittgenstein, Ludwig", "Dca", "Analytisk filosofi");
            bookArray[22] = new Book(texture, 2, "Tao enligt Puh", "Hoff, Benjamin", "Cmbab", "Kinesisk religion");
            bookArray[23] = new Book(texture, 3, "Samhällsvetenskapens\nhantverk", "Bergman, Paavo", "O:dd", "Samhällsvetenskap");
            bookArray[24] = new Book(texture, 4, "Japansk ordlista", "Fujio Düring, Chieko", "Fxj(x)", "Språkvetenskap");
            bookArray[25] = new Book(texture, 5, "Kosmos : \nen kort historik", "Hawking, S W", "Uaa", "Kosmologi");
            bookArray[26] = new Book(texture, 6, "Rutiga kokboken", "Rasmusson, Birgitta", "Qcaa", "Matlagning");
            bookArray[27] = new Book(texture, 7, "1.001 filmer du\nmåste se innan du dör", "Schneider, S J", "Imb.5", "Filmhistoria");
            bookArray[28] = new Book(texture, 8, "Skräcknoveller", "Lovecraft, H P", "Hceeq.016", "Skönlitteratur");
            bookArray[29] = new Book(texture, 9, "Historien in på\nlivet", "Eriksen, Anne", "K", "Historia");
            bookArray[30] = new Book(texture, 0, "Klassifikationssystem\nför svenska bibliotek", "Viktorsson, Elisabet", "Abdc", "Klassifikation");
            bookArray[31] = new Book(texture, 1, "Filosofin genom\ntiderna", "Marc-Wogau, Konrad", "D", "Filosofi");
            bookArray[32] = new Book(texture, 2, "Mellan teologins krav\noch filosofins fria bruk", "Eriksson, Gunnar", "Cjz", "Kyrkohistoria");
            bookArray[33] = new Book(texture, 3, "Resan från högskola\ntill universitet", "Lind, Ingemar", "Ep-cz", "Högskolor");
            bookArray[34] = new Book(texture, 4, "Språk i Norden 2008", "Hällström-Reijonen, C af", "Fbn.03", "Nordiska språk");
            bookArray[35] = new Book(texture, 5, "Svampar :\nen fälthandbok", "Ryman, Svengunnar", "Ufhe", "Fungi");
            bookArray[36] = new Book(texture, 6, "En stor bok om\nstädning", "Antas, Maria", "Qcbc", "Bostadsvård");
            bookArray[37] = new Book(texture, 7, "Kraftwerk :\nI was a robot", "Flür, Wolfgang", "Ijz", "Särskilda tonkonstnärer");
            bookArray[38] = new Book(texture, 8, "Bråvallahus", "Mörner, Birger", "Hcbb.01", "Skönlitteratur");
            bookArray[39] = new Book(texture, 9, "Vilda Västern", "Genberg, Kjell E", "Kqa.4", "Historia");
            bookArray[40] = new Book(texture, 0, "Programming Perl", "Wall, Larry", "Pubbz", "Programmering");
            bookArray[41] = new Book(texture, 1, "Västerlandets\nvisdom", "Russell, Bertrand", "Db", "Filosofi");
            bookArray[42] = new Book(texture, 2, "Du store Gud?", "Hitchens, Christopher", "C:d", "Rationalism");
            bookArray[43] = new Book(texture, 3, "Den osynliga\nhanden", "Smith, Adam", "Qaabae", "Ekonomisk teori");
            bookArray[44] = new Book(texture, 4, "From Elvish\nto Klingon", "Adams, Michael", "Fy", "Konstgjorda språk");
            bookArray[45] = new Book(texture, 5, "Fysiken i\nStar Trek", "Krauss, Lawrence M", "Ucc", "Fysik");
            bookArray[46] = new Book(texture, 6, "Grundläggande\nelektronik", "Johnsson, Bo", "Pci", "Elektronik");
            bookArray[47] = new Book(texture, 7, "Star Wars :\nmyternas makt", "Wahlberg, Björn", "Imbae", "Filmhistoria");
            bookArray[48] = new Book(texture, 8, "Egen rymddräkt\nfinnes", "Heinlein, Robert A", "He.01=c", "Skönlitteratur");
            bookArray[49] = new Book(texture, 9, "Vandra i\nSverige", "Magnusson, Lars", "Nc.08", "Vandringsleder");

            return bookArray[rndNo];
        }
    }
}

using System;

namespace SorterGame
{
#if WINDOWS || XBOX
    static class Program
    {
        /// <summary>
        /// Här börjar programmet.
        /// </summary>
        static void Main(string[] args)
        {
            using (MyGame game = new MyGame())
            {
                game.Run();
            }
        }
    }
#endif
}


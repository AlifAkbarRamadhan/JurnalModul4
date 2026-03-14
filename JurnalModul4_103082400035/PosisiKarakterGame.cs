using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JurnalModul4_103082400035
{
    internal class PosisiKarakterGame
    {
        private string state;

        public PosisiKarakterGame()
        {
            state = "Berdiri";
            Console.WriteLine("State awal: Berdiri");
        }

        public void tekanW()
        {
            if (state == "Berdiri")
            {
                state = "Terbang";
                Console.WriteLine("Karakter terbang");
            }
        }

        public void tekanS()
        {
            if (state == "Berdiri")
            {
                state = "Jongkok";
                Console.WriteLine("Karakter jongkok");
            }
        }

        public void tekanX()
        {
            if (state == "Jongkok")
            {
                state = "Tengkurap";
                Console.WriteLine("Karakter tengkurap");
            }
        }

        public void tekanW_lagi()
        {
            if (state == "Jongkok")
            {
                state = "Berdiri";
                Console.WriteLine("Karakter kembali berdiri");
            }
        }

        public void tekanS_lagi()
        {
            if (state == "Tengkurap")
            {
                state = "Jongkok";
                Console.WriteLine("Karakter kembali jongkok");
            }
        }

        public void tekanX_lagi()
        {
            if (state == "Terbang")
            {
                state = "Berdiri";
                Console.WriteLine("Karakter kembali berdiri");
            }
        }
    }
}

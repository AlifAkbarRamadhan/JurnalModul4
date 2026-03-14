using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JurnalModul4_103082400035
{
    internal class Program
    {
        static void Main(string[] args)
        {
                Console.WriteLine("=== Kode Buah ===");

                KodeBuah kode = new KodeBuah();
                Console.WriteLine("Kode Apel: " + kode.getKodeBuah("Apel"));
                Console.WriteLine("Kode Durian: " + kode.getKodeBuah("Durian"));

                Console.WriteLine("\n=== Simulasi Karakter Game ===");

                PosisiKarakterGame karakter = new PosisiKarakterGame();

                karakter.tekanS();
                karakter.tekanX();
                karakter.tekanS_lagi();
                karakter.tekanW_lagi();
                karakter.tekanW();
                karakter.tekanX_lagi();
        }
    }
}

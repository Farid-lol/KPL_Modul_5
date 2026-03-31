using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Modul5
{
    internal class Penjumlahan
    {
        public void JumlahTigaAngka<T>(T a,T b ,T c)
        {
            T hasil = (dynamic)a + (dynamic)b + (dynamic)c;
            Console.WriteLine($"Hasil penjumlahan {a} + {b} + {c} = {hasil}");
        }
    }
}

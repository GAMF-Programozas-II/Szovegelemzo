using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace Szovegelemzo
{
    /// <summary>
    /// Szöveges fájlok elemzésére szolgáló osztály, amely számokat és szavakat különít el a tartalomból.
    /// </summary>
    class Szövegelemző
    {
        /// <summary>
        /// A fájl neve és elérési útvonala.
        /// </summary>
        private string fájlnév;
        
        /// <summary>
        /// A fájl tartalmának első 256 karaktere, vagy a teljes tartalom, ha az rövidebb.
        /// </summary>
        private string kezdet;
        
        /// <summary>
        /// A fájlból kinyert számok tömbje.
        /// </summary>
        private double[] számok;
        
        /// <summary>
        /// A fájlból kinyert szavak tömbje.
        /// </summary>
        private string[] szavak;

        /// <summary>
        /// Konstruktor. A megadott fájl beolvasása és elemzése.
        /// </summary>
        /// <param name="fájlnév">Az elemzendő fájl neve és elérési útvonala</param>
        /// <exception cref="IOException">Kivétel dobódik, ha a fájl mérete meghaladja a 64000 bájtot</exception>
        public Szövegelemző(string fájlnév)
        {
            this.fájlnév = fájlnév;
            FileInfo fi = new FileInfo(fájlnév);
            var méret = fi.Length;
            if (méret > 64000)
            {
                Console.WriteLine("A fájl nagyobb, mint 64000 bájt!");
                throw new IOException("A fájl nagyobb, mint 64000 bájt!");
            }
            string tartalom=File.ReadAllText(fájlnév);
            if(tartalom.Length<256)
                kezdet = tartalom;
            else
                kezdet =tartalom.Substring(0, 256);
            string[] blokkok = tartalom.Split(
                ['\t', '\n', '\r', ',', ' ']);
            List<double> számlista=new List<double>();
            List<string> szólista=new List<string>();
            foreach (var blokk in blokkok)
            {
                if (blokk.Length == 0) continue;
                string b = blokk;
                if (b[b.Length-1]=='.')
                    b=b.Substring(0,b.Length-1);
                if (Szám_e(b))
                {
                    számlista.Add(double.Parse(b,
                        NumberStyles.Any,
                        CultureInfo.InvariantCulture));
                }
                else 
                    szólista.Add(b);
            }
            számok = számlista.ToArray();
            szavak=szólista.ToArray();
        }

        /// <summary>
        /// A fájlból kinyert számok darabszáma.
        /// </summary>
        public int darabszám => (számok==null ? 0 : számok.Length);
        
        /// <summary>
        /// A fájlból kinyert szavak darabszáma.
        /// </summary>
        public int darabszó => (szavak == null ? 0 : szavak.Length);

        /// <summary>
        /// Meghatározza, hogy a megadott karakterblokk értelmezhető-e számként.
        /// </summary>
        /// <param name="karakterblokk">Az ellenőrizendő karakterlánc</param>
        /// <returns>Igaz, ha a karakterblokk szám; egyébként hamis</returns>
        public bool Szám_e(string karakterblokk)
        {
            return double.TryParse(karakterblokk,NumberStyles.Any,
                CultureInfo.InvariantCulture,out _);
        }

        /// <summary>
        /// Kiírja a konzolra a fájlból kinyert számokat vesszővel elválasztva.
        /// </summary>
        public void SzámokatKiír()
        {
            if(számok== null)
                return;
            for (int i = 0; i < számok.Length; i++)
            {
                Console.Write(számok[i] + 
                    (i<számok.Length-1?", ":"") );
            } 
            Console.WriteLine();
        }

        /// <summary>
        /// Kiírja a konzolra a fájlból kinyert szavakat vesszővel elválasztva.
        /// </summary>
        public void SzavakatKiír()
        {
            if (szavak == null)
                return;
            for (int i = 0; i < szavak.Length; i++)
            {
                Console.Write(szavak[i] +
                    (i < szavak.Length - 1 ? ", " : ""));
            }
            Console.WriteLine();
        }

        /// <summary>
        /// Visszaadja a fájlnevet és a tartalom kezdetét tartalmazó karakterláncot.
        /// </summary>
        /// <returns>A fájlnév és az első maximum 256 karakter kombinációja</returns>
        public override string? ToString()
        {
            return fájlnév+": "+kezdet;
        }
    }
}

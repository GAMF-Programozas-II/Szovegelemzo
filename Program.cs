namespace Szovegelemzo
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Szövegelemző");
            // Szövegelemző objektum létrehozása az adatfájl beolvasásával
            Szövegelemző sz = new Szövegelemző("..\\..\\..\\adatfile.txt");
            
            // A beolvasott számok darabszámának kiírása
            Console.WriteLine($"Számok száma: {sz.darabszám}");
            
            // Fejléc kiírása a számok listájához
            Console.WriteLine("Számok:");
            
            // Az összes talált szám kiírása
            sz.SzámokatKiír();
            
            // A beolvasott szavak darabszámának kiírása
            Console.WriteLine($"Szavak száma: {sz.darabszó}");
            
            // Fejléc kiírása a szavak listájához
            Console.WriteLine("Szavak:");
            
            // Az összes talált szó kiírása
            sz.SzavakatKiír();
        }
    } 
}

using System;

namespace DoWhilePratik
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== While vs Do-While Pratik Uygulaması ===");
            Console.WriteLine();

            // Test değerleri
            int[] testValues = { 10, -5 };

            foreach (int limit in testValues)
            {
                Console.WriteLine($"--- Limit değeri: {limit} ---");
                Console.WriteLine();

                // While döngüsü ile çözüm
                Console.WriteLine("WHILE DÖNGÜSÜ:");
                WhileSolution(limit);
                Console.WriteLine();

                // Do-While döngüsü ile çözüm
                Console.WriteLine("DO-WHILE DÖNGÜSÜ:");
                DoWhileSolution(limit);
                Console.WriteLine();

                Console.WriteLine("==========================================");
                Console.WriteLine();
            }

            Console.WriteLine("Çıkmak için bir tuşa basın...");
            Console.ReadKey();
        }

        static void WhileSolution(int limit)
        {
            int sayac = 0;
            
            while (sayac <= limit)
            {
                Console.WriteLine("Ben bir Patika'lıyım");
                sayac++;
            }
            
            Console.WriteLine($"While döngüsü tamamlandı. Toplam iterasyon: {sayac}");
        }

        static void DoWhileSolution(int limit)
        {
            int sayac = 0;
            
            do
            {
                Console.WriteLine("Ben bir Patika'lıyım");
                sayac++;
            } while (sayac <= limit);
            
            Console.WriteLine($"Do-While döngüsü tamamlandı. Toplam iterasyon: {sayac}");
        }
    }
}

/*
=== WHILE vs DO-WHILE ARASINDAKİ FARKLAR ===

1. ÇALIŞMA PRENSİBİ:
   - WHILE: Önce koşulu kontrol eder, koşul sağlanırsa döngüye girer
   - DO-WHILE: Önce döngüyü bir kez çalıştırır, sonra koşulu kontrol eder

2. İLK İTERASYON:
   - WHILE: Koşul false ise hiç çalışmaz
   - DO-WHILE: Koşul false olsa bile en az bir kez çalışır

3. ÖRNEK TEST SONUÇLARI:
   
   Limit = 10 için:
   - Her iki döngü de 11 kez çalışır (0'dan 10'a kadar)
   - Sonuçlar aynıdır
   
   Limit = -5 için:
   - WHILE: Hiç çalışmaz (0 <= -5 false olduğu için)
   - DO-WHILE: 1 kez çalışır (önce çalıştırır, sonra kontrol eder)

4. KULLANIM ALANLARI:
   - WHILE: Koşul baştan belli olduğunda, sıfır iterasyon gerekebilir
   - DO-WHILE: En az bir kez çalışması gereken durumlarda (menü sistemleri, kullanıcı girişi)

5. PERFORMANS:
   - WHILE: Koşul false ise hiç çalışmadığı için daha verimli
   - DO-WHILE: Her zaman en az bir kez çalıştığı için gereksiz işlem yapabilir
*/

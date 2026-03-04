using System;

namespace ödev_9C
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello World!");
            Console.Write("oyun tekrar etsin mi :");
            string cevap = Console.ReadLine();
            Console.WriteLine("tamam");

            for (int i; cevap == "evet";)
            {
                Console.WriteLine("merhaba oyuna hoş geldin " +
                    "hazır mısın");
                string ad = Console.ReadLine();
                if (ad == "evet")
                {
                    Console.WriteLine("1 ile 10 arasından bi sayı tut");
                    Console.ReadLine();
                    Console.WriteLine("2 ile çarp");
                    Console.ReadLine();
                    Console.WriteLine(" 6 ile topla");
                    Console.ReadLine();
                    Console.WriteLine("karekök içi 4 e böl");
                    Console.ReadLine();
                    Console.WriteLine("başta tuttuğun sayıyı çıkar");
                    Console.ReadLine();
                    Console.WriteLine("sonuc= 3 ");
                }
                else if (ad == "hayır") { Console.WriteLine("tamam sorry"); }
                else
                {
                    Console.WriteLine("üzgünüm anlamadım");
                }
            }
            Console.WriteLine("merhaba oyuna hoş geldin " +
                   "hazır mısın");
            string a = Console.ReadLine();
            if (a == "evet")
            {
                Console.WriteLine("1 ile 10 arasından bi sayı tut");
                Console.WriteLine("2 ile çarp");
                Console.WriteLine(" 6 ile topla");
                Console.WriteLine("karekök içi 4 e böl");

                Console.WriteLine("başta tuttuğun sayıyı çıkar");
                Console.WriteLine("sonuc= 3 ");
            }
            else if (a == "hayır") { Console.WriteLine("tamam sorry"); }
            else
            {
                Console.WriteLine("üzgünüm anlamadım");
            }
            Console.ReadKey();
        }
    }
}

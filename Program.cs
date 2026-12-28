using System;

namespace SinemaBiletOtomasyonu
{
    internal class Program
    {
        private const double TamBiletFiyat = 180.0;
        private const double OgrenciIndirimOrani = 0.25;
        private const double VipCarpan = 1.5;

        private static readonly string[] Filmler =
        {
            "Yildizlararasi",
            "Guzel Bir Gun",
            "Kod Adi Gece"
        };

        private static readonly string[] Seanslar =
        {
            "14:00",
            "17:30",
            "21:00"
        };

        static void Main()
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.WriteLine("=== BLI 1117 SINEMA BILET OTOMASYONU ===");

            Console.Write("Musteri adi soyadi: ");
            string adSoyad = (Console.ReadLine() ?? "").Trim();
            adSoyad = BicimlendirAd(adSoyad);

            ListeleSecenekler("Filmler", Filmler);
            Console.Write("Film secimi (1-3): ");
            int filmSecim = OkuTamsayi(1, Filmler.Length);

            ListeleSecenekler("Seanslar", Seanslar);
            Console.Write("Seans secimi (1-3): ");
            int seansSecim = OkuTamsayi(1, Seanslar.Length);

            Console.Write("Salon tipi (1: Standart, 2: VIP): ");
            int salonTipi = OkuTamsayi(1, 2);

            Console.Write("Ogrenci mi? (E/H): ");
            string ogrenciYanit = (Console.ReadLine() ?? "").Trim().ToUpperInvariant();
            bool ogrenciMi = ogrenciYanit.StartsWith("E");

            Console.Write("Kac bilet alinacak: ");
            int adet = OkuTamsayi(1, 10);

            double birimFiyat = HesaplaBirimFiyat(salonTipi, ogrenciMi);
            double araToplam = HesaplaToplamRecursive(birimFiyat, adet);
            double grupIndirimi = (adet >= 4) ? araToplam * 0.10 : 0.0;
            double genelToplam = araToplam - grupIndirimi;

            string filmAdi = Filmler[filmSecim - 1];
            string seansSaati = Seanslar[seansSecim - 1];
            string salonAdi = (salonTipi == 2) ? "VIP" : "Standart";

            Console.WriteLine("\n--- BILET OZETI ---");
            Console.WriteLine($"Musteri : {adSoyad}");
            Console.WriteLine($"Film    : {filmAdi} | Seans: {seansSaati}");
            Console.WriteLine($"Salon   : {salonAdi} | Adet: {adet}");
            Console.WriteLine($"Ara Toplam   : {araToplam:F2} TL");
            Console.WriteLine($"Grup Indirimi: {grupIndirimi:F2} TL");
            Console.WriteLine($"Genel Toplam : {genelToplam:F2} TL");
        }

        private static string BicimlendirAd(string giris)
        {
            if (string.IsNullOrWhiteSpace(giris))
                return "Misafir Kullanici";

            string[] parcalar = giris.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            for (int i = 0; i < parcalar.Length; i++)
            {
                string p = parcalar[i].ToLowerInvariant();
                parcalar[i] = char.ToUpperInvariant(p[0]) + p.Substring(1);
            }
            return string.Join(" ", parcalar);
        }

        private static void ListeleSecenekler(string baslik, string[] dizi)
        {
            Console.WriteLine($"\n{baslik}:");
            int sira = 1;
            foreach (string eleman in dizi)
            {
                Console.WriteLine($"  {sira}. {eleman}");
                sira++;
            }
        }

        private static double HesaplaBirimFiyat(int salonTipi, bool ogrenciMi)
        {
            double fiyat = TamBiletFiyat;

            switch (salonTipi)
            {
                case 2:
                    fiyat *= VipCarpan;
                    break;
                default:
                    break;
            }

            if (ogrenciMi)
            {
                fiyat = fiyat * (1.0 - OgrenciIndirimOrani);
            }

            return fiyat;
        }

        private static double HesaplaToplamRecursive(double birimFiyat, int kalanAdet)
        {
            if (kalanAdet <= 0)
                return 0.0;

            return birimFiyat + HesaplaToplamRecursive(birimFiyat, kalanAdet - 1);
        }

        private static int OkuTamsayi(int min, int max)
        {
            while (true)
            {
                string? okunan = Console.ReadLine();
                if (int.TryParse(okunan, out int deger) && deger >= min && deger <= max)
                    return deger;

                Console.Write($"Gecerli bir deger girin ({min}-{max}): ");
            }
        }
    }
}
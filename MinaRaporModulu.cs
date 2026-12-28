using System;
using System.Text;

namespace SinemaBiletOtomasyonu
{
    internal static class MinaRaporModulu
    {
        public static string OlusturFisKodu(string musteriAdi, string filmAdi, string seans)
        {
            string temizAd = (musteriAdi ?? "MISAFIR").Trim().ToUpperInvariant().Replace(" ", "");
            string kodOnEk = temizAd.Length >= 3 ? temizAd.Substring(0, 3) : temizAd.PadRight(3, 'X');
            string saatKodu = (seans ?? "0000").Replace(":", "");
            return $"BLI-{kodOnEk}-{saatKodu}-{filmAdi.Length}";
        }

        public static string YazdirGeriSayimRecursive(int saniye)
        {
            if (saniye <= 0)
                return "Salon kapilari acik!";

            return $"{saniye}... " + YazdirGeriSayimRecursive(saniye - 1);
        }

        public static string OzetiMetneCevir(
            string musteriAdi,
            string filmAdi,
            string seans,
            string salonAdi,
            int adet,
            double genelToplam)
        {
            var sb = new StringBuilder();
            sb.AppendLine("====================================");
            sb.AppendLine($"Fis Kodu : {OlusturFisKodu(musteriAdi, filmAdi, seans)}");
            sb.AppendLine($"Musteri  : {musteriAdi}");
            sb.AppendLine($"Film     : {filmAdi} ({seans})");
            sb.AppendLine($"Salon    : {salonAdi} | Adet: {adet}");
            sb.AppendLine($"Tutar    : {genelToplam:F2} TL");
            sb.AppendLine($"Geri Say : {YazdirGeriSayimRecursive(3)}");
            sb.AppendLine("====================================");
            return sb.ToString();
        }
    }
}
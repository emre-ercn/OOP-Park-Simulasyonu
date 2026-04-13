using System;

namespace ParkEtmeOyunu
{
    public class Otomobil : Arac
    {
        public Otomobil(float baslangicX, float baslangicY) : base(baslangicX, baslangicY)
        {
            MaksimumHiz = 10f;
            Genislik = 20;
            Uzunluk = 40;
        }

        // DÜZELTİLDİ: Artık vites parametresi alıyor
        public override void GazVer(string vites)
        {
            if (Yakit <= 0) return;
            Yakit -= 0.05f;

            if (vites == "D" && Hiz < MaksimumHiz) Hiz += 1.0f; // Otomobil hızlı ivmelenir
            else if (vites == "R" && Hiz > -MaksimumHiz / 2) Hiz -= 1.0f;
        }
    }
}
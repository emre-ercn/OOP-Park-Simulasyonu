using System;

namespace ParkEtmeOyunu
{
    public abstract class Arac
    {
        public float X { get; protected set; }
        public float Y { get; protected set; }
        public float Hiz { get; protected set; }
        public float MaksimumHiz { get; protected set; }
        public float DonusAcisi { get; protected set; }

        // YENİ: Yakıt Kapsüllemesi
        public float Yakit { get; protected set; }

        public int Genislik { get; set; }
        public int Uzunluk { get; set; }

        public Arac(float baslangicX, float baslangicY)
        {
            X = baslangicX;
            Y = baslangicY;
            Hiz = 0;
            DonusAcisi = 0;
            Yakit = 100f; // 100 Litre full depo
        }

        public virtual void GazVer(string vites)
        {
            if (Yakit <= 0) return; // Yakıt bittiyse gaz yemez!
            Yakit -= 0.05f; // Gaza her basıldığında yakıt düşer

            if (vites == "D" && Hiz < MaksimumHiz)
                Hiz += 0.5f;
            else if (vites == "R" && Hiz > -MaksimumHiz / 2) // Geri vites hızı maks hızın yarısıdır
                Hiz -= 0.5f;
        }

        public virtual void FrenYap()
        {
            // Hız pozitifse (ileri gidiyorsa) yavaşlat, negatifse (geri gidiyorsa) sıfıra yaklaştır
            if (Hiz > 0) Hiz -= 0.5f;
            else if (Hiz < 0) Hiz += 0.5f;

            // Çok düşük hızlarda aracı tam durdur (Kaymayı önler)
            if (Math.Abs(Hiz) < 0.6f) Hiz = 0;
        }

        public virtual void SagaDon()
        {
            // Sadece araç hareket halindeyse direksiyon döner (Gerçekçilik!)
            if (Hiz != 0) DonusAcisi += (Hiz > 0) ? 4 : -4;
            if (DonusAcisi >= 360) DonusAcisi -= 360;
        }

        public virtual void SolaDon()
        {
            if (Hiz != 0) DonusAcisi -= (Hiz > 0) ? 4 : -4;
            if (DonusAcisi < 0) DonusAcisi += 360;
        }

        public virtual void HareketEt()
        {
            double radyan = DonusAcisi * (Math.PI / 180);
            X += (float)(Math.Cos(radyan) * Hiz);
            Y += (float)(Math.Sin(radyan) * Hiz);
        }
    }
}
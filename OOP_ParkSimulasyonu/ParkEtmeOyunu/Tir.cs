using System;

namespace ParkEtmeOyunu
{
    public class Tir : Arac
    {
        // 1. KOMPOZİSYON (HAS-A): Tır sınıfı, içinde bir Dorse nesnesi barındırır.
        public Dorse ArkaDorse { get; private set; }

        public Tir(float baslangicX, float baslangicY) : base(baslangicX, baslangicY)
        {
            MaksimumHiz = 4f;
            Genislik = 30;
            Uzunluk = 80;

            // Tır yaratıldığında dorsesi de arkasında yaratılır
            ArkaDorse = new Dorse(baslangicX, baslangicY);
        }

        public override void SagaDon()
        {
            if (Hiz != 0) DonusAcisi += (Hiz > 0) ? 2 : -2;
        }

        public override void SolaDon()
        {
            if (Hiz != 0) DonusAcisi -= (Hiz > 0) ? 2 : -2;
        }

        public override void GazVer(string vites)
        {
            if (Yakit <= 0) return;
            Yakit -= 0.05f;

            if (vites == "D" && Hiz < MaksimumHiz) Hiz += 0.2f;
            else if (vites == "R" && Hiz > -MaksimumHiz / 2) Hiz -= 0.2f;
        }

        // 2. POLİMORFİZM (ÇOK BİÇİMLİLİK): Tır hareket ettiğinde dorseyi de peşinden çeker.
        public override void HareketEt()
        {
            base.HareketEt(); // Önce Tırın kendi kasası hareket eder
            ArkaDorse.TakipEt(X, Y, DonusAcisi); // Sonra Dorse o kasayı takip eder
        }
    }
}
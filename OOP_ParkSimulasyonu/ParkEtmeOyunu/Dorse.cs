using System;

namespace ParkEtmeOyunu
{
    public class Dorse
    {
        public float X { get; private set; }
        public float Y { get; private set; }
        public float DonusAcisi { get; private set; }
        public int Uzunluk { get; private set; } = 70; // Tır kadar uzun bir dorse
        public int Genislik { get; private set; } = 30;

        public Dorse(float baslangicX, float baslangicY)
        {
            X = baslangicX - 50;
            Y = baslangicY;
            DonusAcisi = 0;
        }

        // FİZİK MOTORU: Dorse, mafsal (bağlantı) noktasından tırı takip eder
        public void TakipEt(float tirX, float tirY, float tirAci)
        {
            double radyan = tirAci * (Math.PI / 180);

            // Tırın arka bağlantı noktası (Mafsal)
            float mafsalX = tirX - (float)(Math.Cos(radyan) * 40);
            float mafsalY = tirY - (float)(Math.Sin(radyan) * 40);

            // Dorse o mafsala tutunur
            X = mafsalX - (float)(Math.Cos(DonusAcisi * (Math.PI / 180)) * 35);
            Y = mafsalY - (float)(Math.Sin(DonusAcisi * (Math.PI / 180)) * 35);

            // Dorsenin açısı, tırın açısına göre yavaşça bükülür (Makaslama hissi)
            float aciFarki = tirAci - DonusAcisi;
            if (aciFarki > 180) aciFarki -= 360;
            if (aciFarki < -180) aciFarki += 360;

            DonusAcisi += aciFarki * 0.05f;
        }
    }
}
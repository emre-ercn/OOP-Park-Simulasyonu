using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace ParkEtmeOyunu
{
    public partial class Form1 : Form
    {
        Arac oyuncuAraci;
        System.Windows.Forms.Timer oyunZamanlayici;
        System.Windows.Forms.Timer saniyeZamanlayici;

        bool ileriBasili, geriBasili, sagBasili, solBasili;
        string aktifVites = "N";
        bool isTir = false; // Oyuncunun týr seçip seçmediðini hafýzada tutuyoruz

        List<Rectangle> engeller = new List<Rectangle>();
        Rectangle parkAlani;

        int kalanSure;
        int skor = 2000;

        // YENÝ: LEVEL SÝSTEMÝ DEÐÝÞKENLERÝ
        int aktifSeviye = 1;
        int maxSeviye = 3;

        public Form1()
        {
            InitializeComponent();
            AracSecimiYap();
        }

        private void AracSecimiYap()
        {
            var sonuc = MessageBox.Show("Park Simülasyonuna Hoþ Geldin!\nTýr ile oynamak ister misin? (Evet = Týr, Hayýr = Otomobil)", "Araç Seçimi", MessageBoxButtons.YesNo);
            isTir = (sonuc == DialogResult.Yes);

            OyunKurulumu();
        }

        private void OyunKurulumu()
        {
            this.DoubleBuffered = true;
            this.Width = 800; this.Height = 600;
            this.BackColor = Color.FromArgb(15, 15, 15);

            oyunZamanlayici = new System.Windows.Forms.Timer { Interval = 20 };
            oyunZamanlayici.Tick += OyunDongusu;

            saniyeZamanlayici = new System.Windows.Forms.Timer { Interval = 1000 };
            saniyeZamanlayici.Tick += SaniyeGecisi;

            this.KeyDown += Form_KeyDown;
            this.KeyUp += Form_KeyUp;
            this.Paint += Form_Paint;

            // Ýlk bölümü yükle ve zamanlayýcýlarý baþlat
            SeviyeYukle();

            MessageBox.Show("KONTROLLER:\nW-A-S-D: Yönlendirme\n'F' Tuþu: Ýleri Vites (D)\n'R' Tuþu: Geri Vites (R)", "Eðitim", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        // YENÝ: BÖLÜMLERÝ DÝNAMÝK YÜKLEYEN METOT
        private void SeviyeYukle()
        {
            engeller.Clear();
            aktifVites = "N";
            ileriBasili = geriBasili = sagBasili = solBasili = false;

            // Dýþ Duvarlar (Sabit)
            engeller.Add(new Rectangle(0, 0, 800, 20));
            engeller.Add(new Rectangle(0, 540, 800, 20));
            engeller.Add(new Rectangle(0, 0, 20, 600));
            engeller.Add(new Rectangle(760, 0, 20, 600));

            this.Text = $"OOP Profesyonel Park Simülasyonu - LEVEL {aktifSeviye}";

            if (aktifSeviye == 1)
            {
                // LEVEL 1: Temel Otopark (Geniþ Alan)
                kalanSure = 80;
                if (isTir) oyuncuAraci = new Tir(150, 300); else oyuncuAraci = new Otomobil(150, 300);

                parkAlani = new Rectangle(600, 50, 120, 90); // Geniþ park yeri
                engeller.Add(new Rectangle(400, 20, 40, 350)); // Ortadan inen basit duvar
            }
            else if (aktifSeviye == 2)
            {
                // LEVEL 2: Dar Sokak / Paralel Park Hissi
                kalanSure = 60;
                if (isTir) oyuncuAraci = new Tir(150, 100); else oyuncuAraci = new Otomobil(150, 100);

                parkAlani = new Rectangle(400, 420, 100, 80); // Daha dar park yeri

                // L þeklinde zorlayýcý engeller
                engeller.Add(new Rectangle(300, 0, 40, 300)); // Yukarýdan inen duvar
                engeller.Add(new Rectangle(300, 400, 40, 140)); // Aþaðýdan çýkan duvar (Sadece dar bir geçiþ var)
                engeller.Add(new Rectangle(550, 200, 250, 40)); // Sað tarafý kapatan yatay duvar
            }
            else if (aktifSeviye == 3)
            {
                // LEVEL 3: Usta Ýþi Labirent
                kalanSure = 50;
                if (isTir) oyuncuAraci = new Tir(150, 450); else oyuncuAraci = new Otomobil(150, 450);

                parkAlani = new Rectangle(650, 50, 85, 75); // Daracýk, milimetrik park yeri!

                // S Çizdiren Labirent Duvarlarý
                engeller.Add(new Rectangle(250, 150, 40, 400)); // Aþaðýdan yukarý duvar
                engeller.Add(new Rectangle(450, 0, 40, 400)); // Yukarýdan aþaðý duvar
            }

            oyunZamanlayici.Start();
            saniyeZamanlayici.Start();
        }

        private void SaniyeGecisi(object sender, EventArgs e)
        {
            kalanSure--;
            skor -= 5;
            if (kalanSure <= 0)
            {
                oyunZamanlayici.Stop(); saniyeZamanlayici.Stop();
                MessageBox.Show("Süren bitti usta! Park edemedin.", "Zaman Aþýmý", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                Application.Restart();
            }
        }

        private void OyunDongusu(object sender, EventArgs e)
        {
            if (ileriBasili) oyuncuAraci.GazVer(aktifVites);
            if (geriBasili) oyuncuAraci.FrenYap();
            if (sagBasili) oyuncuAraci.SagaDon();
            if (solBasili) oyuncuAraci.SolaDon();

            oyuncuAraci.HareketEt();
            if (!ileriBasili && !geriBasili) oyuncuAraci.FrenYap();

            CarpismaKontrolu();
            this.Invalidate();
        }

        private void CarpismaKontrolu()
        {
            Rectangle aKutu = new Rectangle((int)oyuncuAraci.X - oyuncuAraci.Uzunluk / 2, (int)oyuncuAraci.Y - oyuncuAraci.Genislik / 2, oyuncuAraci.Uzunluk, oyuncuAraci.Genislik);

            Rectangle dorseKutu = Rectangle.Empty;
            if (oyuncuAraci is Tir tir)
                dorseKutu = new Rectangle((int)tir.ArkaDorse.X - tir.ArkaDorse.Uzunluk / 2, (int)tir.ArkaDorse.Y - tir.ArkaDorse.Genislik / 2, tir.ArkaDorse.Uzunluk, tir.ArkaDorse.Genislik);

            foreach (var en in engeller)
            {
                if (aKutu.IntersectsWith(en) || (!dorseKutu.IsEmpty && dorseKutu.IntersectsWith(en)))
                {
                    oyunZamanlayici.Stop(); saniyeZamanlayici.Stop();
                    MessageBox.Show($"Duvara Çarptýn! Araba Pert Oldu.\nLevel {aktifSeviye}'de elendin.", "Kaza Raporu", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    Application.Restart();
                }
            }

            // LEVEL GEÇÝÞ SÝSTEMÝ
            if (parkAlani.Contains(aKutu) && oyuncuAraci.Hiz == 0)
            {
                oyunZamanlayici.Stop(); saniyeZamanlayici.Stop();

                if (aktifSeviye < maxSeviye)
                {
                    MessageBox.Show($"LEVEL {aktifSeviye} TAMAMLANDI!\nSkor: {skor}\nSýradaki, daha zor bölüme geçiliyor...", "Tebrikler usta!");
                    aktifSeviye++;
                    SeviyeYukle(); // Bir sonraki haritayý yükle
                }
                else
                {
                    MessageBox.Show($"OYUNU BÝTÝRDÝN EFSANE!\nTüm levelleri baþarýyla geçtin.\nToplam Skor: {skor}", "Oyun Bitti", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    Application.Exit();
                }
            }
        }

        private void Form_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.W || e.KeyCode == Keys.Up) ileriBasili = true;
            if (e.KeyCode == Keys.S || e.KeyCode == Keys.Down) geriBasili = true;
            if (e.KeyCode == Keys.D || e.KeyCode == Keys.Right) sagBasili = true;
            if (e.KeyCode == Keys.A || e.KeyCode == Keys.Left) solBasili = true;

            if (e.KeyCode == Keys.F) aktifVites = "D";
            if (e.KeyCode == Keys.R) aktifVites = "R";
        }

        private void Form_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.W || e.KeyCode == Keys.Up) ileriBasili = false;
            if (e.KeyCode == Keys.S || e.KeyCode == Keys.Down) geriBasili = false;
            if (e.KeyCode == Keys.D || e.KeyCode == Keys.Right) sagBasili = false;
            if (e.KeyCode == Keys.A || e.KeyCode == Keys.Left) solBasili = false;
        }

        private void Form_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            g.DrawRectangle(new Pen(Color.Lime, 3) { DashStyle = DashStyle.Dash }, parkAlani);
            g.DrawString("PARK", new Font("Arial", 14, FontStyle.Bold), Brushes.White, parkAlani.X + 20, parkAlani.Y + 30);

            foreach (var en in engeller) g.FillRectangle(Brushes.DarkGray, en);

            if (oyuncuAraci is Tir tir)
            {
                g.TranslateTransform(tir.ArkaDorse.X, tir.ArkaDorse.Y);
                g.RotateTransform(tir.ArkaDorse.DonusAcisi);
                g.FillRectangle(Brushes.DarkRed, -tir.ArkaDorse.Uzunluk / 2, -tir.ArkaDorse.Genislik / 2, tir.ArkaDorse.Uzunluk, tir.ArkaDorse.Genislik);
                g.DrawRectangle(Pens.Black, -tir.ArkaDorse.Uzunluk / 2, -tir.ArkaDorse.Genislik / 2, tir.ArkaDorse.Uzunluk, tir.ArkaDorse.Genislik);
                g.ResetTransform();
                g.DrawLine(new Pen(Color.Gray, 4), tir.X, tir.Y, tir.ArkaDorse.X, tir.ArkaDorse.Y);
            }

            g.TranslateTransform(oyuncuAraci.X, oyuncuAraci.Y);
            g.RotateTransform(oyuncuAraci.DonusAcisi);

            if (aktifVites == "D" || aktifVites == "N")
            {
                Point[] farPoligonu = {
                    new Point(oyuncuAraci.Uzunluk / 2, -10),
                    new Point(oyuncuAraci.Uzunluk / 2, 10),
                    new Point(oyuncuAraci.Uzunluk / 2 + 300, 150),
                    new Point(oyuncuAraci.Uzunluk / 2 + 300, -150)
                };
                g.FillPolygon(new SolidBrush(Color.FromArgb(40, 255, 255, 0)), farPoligonu);
            }
            if (aktifVites == "R")
                g.FillRectangle(new SolidBrush(Color.FromArgb(100, 255, 255, 255)), -oyuncuAraci.Uzunluk / 2 - 20, -15, 20, 30);

            g.FillRectangle(Brushes.RoyalBlue, -oyuncuAraci.Uzunluk / 2, -oyuncuAraci.Genislik / 2, oyuncuAraci.Uzunluk, oyuncuAraci.Genislik);
            g.FillRectangle(Brushes.Yellow, (oyuncuAraci.Uzunluk / 2) - 5, -oyuncuAraci.Genislik / 2, 5, 8);
            g.FillRectangle(Brushes.Yellow, (oyuncuAraci.Uzunluk / 2) - 5, (oyuncuAraci.Genislik / 2) - 8, 5, 8);
            g.FillRectangle(Brushes.Red, (-oyuncuAraci.Uzunluk / 2), -oyuncuAraci.Genislik / 2, 5, 8);
            g.FillRectangle(Brushes.Red, (-oyuncuAraci.Uzunluk / 2), (oyuncuAraci.Genislik / 2) - 8, 5, 8);
            g.ResetTransform();

            g.FillRectangle(new SolidBrush(Color.FromArgb(200, 0, 0, 0)), 0, 540, 800, 60);

            g.DrawString($"VÝTES: [{aktifVites}]", new Font("Consolas", 18, FontStyle.Bold), aktifVites == "R" ? Brushes.Red : Brushes.Lime, 20, 550);
            g.DrawString($"LEVEL: {aktifSeviye}", new Font("Consolas", 18, FontStyle.Bold), Brushes.Yellow, 220, 550);
            g.DrawString($"SÜRE: {kalanSure}", new Font("Consolas", 16, FontStyle.Bold), Brushes.White, 420, 553);
            g.DrawString($"SKOR: {skor}", new Font("Consolas", 16, FontStyle.Bold), Brushes.Cyan, 620, 553);
        }
    }
}
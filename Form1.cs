using System;
using System.Diagnostics;
using System.Drawing;
using System.Windows.Forms;

namespace FlappyBird
{
    public partial class Form1 : Form
    {
        private readonly Stopwatch sureOlcer = new Stopwatch();
        private Oyun oyun;
        private bool wBasili;
        private double imzaRenkAcisi;

        public Form1()
        {
            InitializeComponent();
            DoubleBuffered = true;
            btnYeniOyun.Click += YeniOyun_Click;
            tmrOyun.Tick += OyunZamani_Tick;
            tmrImza.Tick += ImzaRengi_Tick;
            KeyDown += Oyun_KeyDown;
            KeyUp += Oyun_KeyUp;
            KeyPress += Oyun_KeyPress;
            Deactivate += Oyun_Deactivate;
            Activated += Oyun_Activated;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            var engeller = new[]
            {
                new EngelGrubu(pnlEngel1Ust.Bounds, pnlEngel1Alt.Bounds),
                new EngelGrubu(pnlEngel2Ust.Bounds, pnlEngel2Alt.Bounds)
            };

            oyun = new Oyun(new Oyuncu(picOyuncu.Bounds), engeller,
                pnlOyun.ClientSize.Width, pnlZemin.Top);
            lblKontrol.Text = "Yeni Oyun ile başla · W ile yüksel";
            EkraniGuncelle();
            tmrImza.Start();
        }

        private void ImzaRengi_Tick(object sender, EventArgs e)
        {
            const double tamTur = 2 * Math.PI;
            const double kanalAraligi = tamTur / 3;
            imzaRenkAcisi = (imzaRenkAcisi + 0.035) % tamTur;
            lblImza.ForeColor = Color.FromArgb(
                ImzaRenkKanali(imzaRenkAcisi),
                ImzaRenkKanali(imzaRenkAcisi + kanalAraligi),
                ImzaRenkKanali(imzaRenkAcisi + 2 * kanalAraligi));

            lblGitHub.ForeColor = Color.FromArgb(
                ImzaRenkKanali(imzaRenkAcisi),
                ImzaRenkKanali(imzaRenkAcisi + kanalAraligi),
                ImzaRenkKanali(imzaRenkAcisi + 2 * kanalAraligi));
        }

        private static int ImzaRenkKanali(double aci)
        {
            return (int)Math.Round(95 + 55 * Math.Sin(aci));
        }

        private void YeniOyun_Click(object sender, EventArgs e)
        {
            tmrOyun.Stop();
            oyun.Baslat();
            wBasili = false;
            lblGameOver.Visible = false;
            lblKontrol.Text = "W ile yüksel";
            btnYeniOyun.Text = "Yeni Oyun";
            EkraniGuncelle();
            sureOlcer.Restart();
            tmrOyun.Start();
        }

        private void OyunZamani_Tick(object sender, EventArgs e)
        {
            float saniye = (float)sureOlcer.Elapsed.TotalSeconds;
            sureOlcer.Restart();
            oyun.Guncelle(saniye);
            EkraniGuncelle();

            if (oyun.Durum == OyunDurumu.Bitti)
            {
                tmrOyun.Stop();
                sureOlcer.Stop();
                lblGameOver.Visible = true;
                lblGameOver.BringToFront();
                lblKontrol.Text = "Yeniden Başlat ile tekrar dene";
                btnYeniOyun.Text = "Yeniden Başlat";
            }
        }

        private void Oyun_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode != Keys.W || e.Modifiers != Keys.None)
            {
                return;
            }

            if (!wBasili && oyun != null)
            {
                oyun.Zipla();
                wBasili = true;
            }

            e.Handled = true;
        }

        private void Oyun_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.W)
            {
                wBasili = false;
                e.Handled = true;
            }
        }

        private void Oyun_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (char.ToUpperInvariant(e.KeyChar) == 'W')
            {
                e.Handled = true;
            }
        }

        private void Oyun_Deactivate(object sender, EventArgs e)
        {
            wBasili = false;
            tmrOyun.Stop();
            sureOlcer.Stop();

            if (oyun != null && oyun.Durum == OyunDurumu.Oynaniyor)
            {
                lblKontrol.Text = "Beklemede · Pencereye dönünce devam eder";
            }
        }

        private void Oyun_Activated(object sender, EventArgs e)
        {
            if (oyun != null && oyun.Durum == OyunDurumu.Oynaniyor)
            {
                lblKontrol.Text = "W ile yüksel";
                sureOlcer.Restart();
                tmrOyun.Start();
            }
        }

        private void EkraniGuncelle()
        {
            picOyuncu.Bounds = Rectangle.Round(oyun.Oyuncu.Sinirlar);
            EngeliCiz(oyun.Engeller[0], pnlEngel1Ust, pnlEngel1Alt);
            EngeliCiz(oyun.Engeller[1], pnlEngel2Ust, pnlEngel2Alt);
            lblSkor.Text = "Skor " + oyun.Skor;
        }

        private static void EngeliCiz(EngelGrubu engel, Panel ustPanel, Panel altPanel)
        {
            ustPanel.Bounds = Rectangle.Round(engel.UstSinirlar);
            altPanel.Bounds = Rectangle.Round(engel.AltSinirlar);
        }

    }
}

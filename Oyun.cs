using System;
using System.Collections.Generic;

namespace FlappyBird
{
    internal enum OyunDurumu
    {
        Hazir,
        Oynaniyor,
        Bitti
    }

    internal sealed class Oyun
    {
        private readonly Random rastgele = new Random();
        private readonly EngelGrubu[] engeller;
        private readonly float alanGenisligi;
        private readonly float zeminY;
        private readonly float engelAraligi;
        private readonly float olcek;

        public Oyuncu Oyuncu { get; }
        public IReadOnlyList<EngelGrubu> Engeller { get; }
        public OyunDurumu Durum { get; private set; }
        public int Skor { get; private set; }
        public float EngelHizi => 140 * olcek;
        public float YerCekimi => 700 * olcek;
        public float ZiplamaHizi => 250 * olcek;

        public Oyun(Oyuncu oyuncu, EngelGrubu[] engeller, float alanGenisligi, float zeminY)
        {
            Oyuncu = oyuncu;
            this.engeller = engeller;
            Engeller = Array.AsReadOnly(engeller);
            this.alanGenisligi = alanGenisligi;
            this.zeminY = zeminY;
            engelAraligi = engeller[1].UstSinirlar.X - engeller[0].UstSinirlar.X;
            olcek = oyuncu.Sinirlar.Height / 30f;
            Durum = OyunDurumu.Hazir;
        }

        public void Baslat()
        {
            Oyuncu.Sifirla();
            foreach (EngelGrubu engel in engeller)
            {
                engel.Sifirla();
            }

            Skor = 0;
            Durum = OyunDurumu.Oynaniyor;
        }

        public void Zipla()
        {
            if (Durum == OyunDurumu.Oynaniyor)
            {
                Oyuncu.Zipla(ZiplamaHizi);
            }
        }

        public void Guncelle(float saniye)
        {
            if (Durum != OyunDurumu.Oynaniyor || saniye <= 0)
            {
                return;
            }

            // Büyük bir gecikmede engellerin oyuncunun içinden atlamasını önle.
            saniye = Math.Min(saniye, 0.05f);
            Oyuncu.Guncelle(saniye, YerCekimi, 450 * olcek);

            foreach (EngelGrubu engel in engeller)
            {
                engel.HareketEt(EngelHizi * saniye);
            }

            if (Oyuncu.Sinirlar.Bottom >= zeminY)
            {
                Oyuncu.ZemineYerlestir(zeminY);
                Durum = OyunDurumu.Bitti;
                return;
            }

            foreach (EngelGrubu engel in engeller)
            {
                if (engel.Carpisiyor(Oyuncu.Sinirlar))
                {
                    Durum = OyunDurumu.Bitti;
                    return;
                }
            }

            foreach (EngelGrubu engel in engeller)
            {
                if (engel.PuanKazandir(Oyuncu.Sinirlar.Left))
                {
                    Skor++;
                }

                if (engel.UstSinirlar.Right <= 0)
                {
                    float enSagX = Math.Max(engeller[0].UstSinirlar.X, engeller[1].UstSinirlar.X);
                    float yeniX = Math.Max(alanGenisligi, enSagX + engelAraligi);
                    float enKucukUst = 60 * olcek;
                    float enBuyukUst = zeminY - engel.BoslukYuksekligi - 60 * olcek;
                    float boslukUstu = enKucukUst + (float)rastgele.NextDouble() * (enBuyukUst - enKucukUst);
                    engel.YenidenKonumlandir(yeniX, boslukUstu);
                }
            }
        }
    }
}

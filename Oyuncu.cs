using System.Drawing;

namespace FlappyBird
{
    internal sealed class Oyuncu
    {
        private readonly RectangleF baslangicKonumu;

        public RectangleF Sinirlar { get; private set; }
        public float DikeyHiz { get; private set; }

        public Oyuncu(RectangleF baslangicKonumu)
        {
            this.baslangicKonumu = baslangicKonumu;
            Sifirla();
        }

        public void Sifirla()
        {
            Sinirlar = baslangicKonumu;
            DikeyHiz = 0;
        }

        public void Zipla(float ziplamaHizi)
        {
            DikeyHiz = -ziplamaHizi;
        }

        public void Guncelle(float saniye, float yerCekimi, float enYuksekDusmeHizi)
        {
            DikeyHiz = System.Math.Min(DikeyHiz + yerCekimi * saniye, enYuksekDusmeHizi);
            float yeniY = Sinirlar.Y + DikeyHiz * saniye;

            // Ekranın üst sınırında oyuncuyu oyun alanı içinde tut.
            if (yeniY < 0)
            {
                yeniY = 0;
                DikeyHiz = 0;
            }

            Sinirlar = new RectangleF(Sinirlar.X, yeniY, Sinirlar.Width, Sinirlar.Height);
        }

        public void ZemineYerlestir(float zeminY)
        {
            Sinirlar = new RectangleF(Sinirlar.X, zeminY - Sinirlar.Height,
                Sinirlar.Width, Sinirlar.Height);
        }
    }
}

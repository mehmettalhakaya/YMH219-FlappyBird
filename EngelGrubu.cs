using System.Drawing;

namespace FlappyBird
{
    internal sealed class EngelGrubu
    {
        private readonly RectangleF baslangicUst;
        private readonly RectangleF baslangicAlt;

        public RectangleF UstSinirlar { get; private set; }
        public RectangleF AltSinirlar { get; private set; }
        public bool PuanVerildi { get; private set; }
        public float BoslukYuksekligi => baslangicAlt.Top - baslangicUst.Bottom;

        public EngelGrubu(RectangleF ustEngel, RectangleF altEngel)
        {
            baslangicUst = ustEngel;
            baslangicAlt = altEngel;
            Sifirla();
        }

        public void Sifirla()
        {
            UstSinirlar = baslangicUst;
            AltSinirlar = baslangicAlt;
            PuanVerildi = false;
        }

        public void HareketEt(float mesafe)
        {
            UstSinirlar = new RectangleF(UstSinirlar.X - mesafe, UstSinirlar.Y,
                UstSinirlar.Width, UstSinirlar.Height);
            AltSinirlar = new RectangleF(AltSinirlar.X - mesafe, AltSinirlar.Y,
                AltSinirlar.Width, AltSinirlar.Height);
        }

        public bool Carpisiyor(RectangleF oyuncu)
        {
            return oyuncu.IntersectsWith(UstSinirlar) || oyuncu.IntersectsWith(AltSinirlar);
        }

        public bool PuanKazandir(float oyuncuX)
        {
            if (PuanVerildi || UstSinirlar.Right >= oyuncuX)
            {
                return false;
            }

            PuanVerildi = true;
            return true;
        }

        public void YenidenKonumlandir(float x, float boslukUstu)
        {
            float boslukAlti = boslukUstu + BoslukYuksekligi;
            UstSinirlar = new RectangleF(x, 0, UstSinirlar.Width, boslukUstu);
            AltSinirlar = new RectangleF(x, boslukAlti, AltSinirlar.Width,
                baslangicAlt.Bottom - boslukAlti);
            PuanVerildi = false;
        }
    }
}

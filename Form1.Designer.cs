namespace FlappyBird
{
    partial class Form1
    {
        /// <summary>
        ///Gerekli tasarımcı değişkeni.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///Kullanılan tüm kaynakları temizleyin.
        /// </summary>
        ///<param name="disposing">yönetilen kaynaklar dispose edilmeliyse doğru; aksi halde yanlış.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                this.picOyuncu.Image?.Dispose();
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer üretilen kod

        /// <summary>
        /// Tasarımcı desteği için gerekli metot - bu metodun 
        ///içeriğini kod düzenleyici ile değiştirmeyin.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            this.pnlOyun = new System.Windows.Forms.Panel();
            this.lblGameOver = new System.Windows.Forms.Label();
            this.pnlEngel2Alt = new System.Windows.Forms.Panel();
            this.pnlEngel2Ust = new System.Windows.Forms.Panel();
            this.pnlEngel1Alt = new System.Windows.Forms.Panel();
            this.pnlEngel1Ust = new System.Windows.Forms.Panel();
            this.pnlZemin = new System.Windows.Forms.Panel();
            this.picOyuncu = new System.Windows.Forms.PictureBox();
            this.lblBaslik = new System.Windows.Forms.Label();
            this.lblKontrol = new System.Windows.Forms.Label();
            this.lblSkor = new System.Windows.Forms.Label();
            this.btnYeniOyun = new System.Windows.Forms.Button();
            this.lblImza = new System.Windows.Forms.Label();
            this.tmrOyun = new System.Windows.Forms.Timer(this.components);
            this.tmrImza = new System.Windows.Forms.Timer(this.components);
            this.lblGitHub = new System.Windows.Forms.Label();
            this.pnlOyun.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picOyuncu)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlOyun
            // 
            this.pnlOyun.BackColor = System.Drawing.Color.LightCyan;
            this.pnlOyun.Controls.Add(this.lblGameOver);
            this.pnlOyun.Controls.Add(this.pnlEngel2Alt);
            this.pnlOyun.Controls.Add(this.pnlEngel2Ust);
            this.pnlOyun.Controls.Add(this.pnlEngel1Alt);
            this.pnlOyun.Controls.Add(this.pnlEngel1Ust);
            this.pnlOyun.Controls.Add(this.pnlZemin);
            this.pnlOyun.Controls.Add(this.picOyuncu);
            this.pnlOyun.Location = new System.Drawing.Point(20, 68);
            this.pnlOyun.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.pnlOyun.Name = "pnlOyun";
            this.pnlOyun.Size = new System.Drawing.Size(640, 400);
            this.pnlOyun.TabIndex = 0;
            // 
            // lblGameOver
            // 
            this.lblGameOver.BackColor = System.Drawing.Color.White;
            this.lblGameOver.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold);
            this.lblGameOver.ForeColor = System.Drawing.Color.MidnightBlue;
            this.lblGameOver.Location = new System.Drawing.Point(170, 150);
            this.lblGameOver.Name = "lblGameOver";
            this.lblGameOver.Size = new System.Drawing.Size(300, 70);
            this.lblGameOver.TabIndex = 6;
            this.lblGameOver.Text = "Game Over";
            this.lblGameOver.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblGameOver.Visible = false;
            // 
            // pnlEngel2Alt
            // 
            this.pnlEngel2Alt.BackColor = System.Drawing.Color.SeaGreen;
            this.pnlEngel2Alt.Location = new System.Drawing.Point(580, 275);
            this.pnlEngel2Alt.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.pnlEngel2Alt.Name = "pnlEngel2Alt";
            this.pnlEngel2Alt.Size = new System.Drawing.Size(50, 95);
            this.pnlEngel2Alt.TabIndex = 5;
            // 
            // pnlEngel2Ust
            // 
            this.pnlEngel2Ust.BackColor = System.Drawing.Color.SeaGreen;
            this.pnlEngel2Ust.Location = new System.Drawing.Point(580, 0);
            this.pnlEngel2Ust.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.pnlEngel2Ust.Name = "pnlEngel2Ust";
            this.pnlEngel2Ust.Size = new System.Drawing.Size(50, 140);
            this.pnlEngel2Ust.TabIndex = 4;
            // 
            // pnlEngel1Alt
            // 
            this.pnlEngel1Alt.BackColor = System.Drawing.Color.SeaGreen;
            this.pnlEngel1Alt.Location = new System.Drawing.Point(320, 235);
            this.pnlEngel1Alt.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.pnlEngel1Alt.Name = "pnlEngel1Alt";
            this.pnlEngel1Alt.Size = new System.Drawing.Size(50, 135);
            this.pnlEngel1Alt.TabIndex = 3;
            // 
            // pnlEngel1Ust
            // 
            this.pnlEngel1Ust.BackColor = System.Drawing.Color.SeaGreen;
            this.pnlEngel1Ust.Location = new System.Drawing.Point(320, 0);
            this.pnlEngel1Ust.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.pnlEngel1Ust.Name = "pnlEngel1Ust";
            this.pnlEngel1Ust.Size = new System.Drawing.Size(50, 100);
            this.pnlEngel1Ust.TabIndex = 2;
            // 
            // pnlZemin
            // 
            this.pnlZemin.BackColor = System.Drawing.Color.Tan;
            this.pnlZemin.Location = new System.Drawing.Point(0, 370);
            this.pnlZemin.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.pnlZemin.Name = "pnlZemin";
            this.pnlZemin.Size = new System.Drawing.Size(640, 30);
            this.pnlZemin.TabIndex = 1;
            // 
            // picOyuncu
            // 
            this.picOyuncu.BackColor = System.Drawing.Color.Transparent;
            this.picOyuncu.Image = ((System.Drawing.Image)(resources.GetObject("picOyuncu.Image")));
            this.picOyuncu.Location = new System.Drawing.Point(100, 160);
            this.picOyuncu.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.picOyuncu.Name = "picOyuncu";
            this.picOyuncu.Size = new System.Drawing.Size(30, 30);
            this.picOyuncu.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picOyuncu.TabIndex = 0;
            this.picOyuncu.TabStop = false;
            // 
            // lblBaslik
            // 
            this.lblBaslik.AutoSize = true;
            this.lblBaslik.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblBaslik.ForeColor = System.Drawing.Color.MidnightBlue;
            this.lblBaslik.Location = new System.Drawing.Point(20, 13);
            this.lblBaslik.Name = "lblBaslik";
            this.lblBaslik.Size = new System.Drawing.Size(220, 32);
            this.lblBaslik.TabIndex = 1;
            this.lblBaslik.Text = "MTK - Flappy Bird";
            // 
            // lblKontrol
            // 
            this.lblKontrol.AutoSize = true;
            this.lblKontrol.ForeColor = System.Drawing.Color.SlateGray;
            this.lblKontrol.Location = new System.Drawing.Point(20, 46);
            this.lblKontrol.Name = "lblKontrol";
            this.lblKontrol.Size = new System.Drawing.Size(69, 15);
            this.lblKontrol.TabIndex = 2;
            this.lblKontrol.Text = "W ile yüksel";
            // 
            // lblSkor
            // 
            this.lblSkor.AutoSize = true;
            this.lblSkor.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblSkor.Location = new System.Drawing.Point(390, 24);
            this.lblSkor.Name = "lblSkor";
            this.lblSkor.Size = new System.Drawing.Size(57, 21);
            this.lblSkor.TabIndex = 3;
            this.lblSkor.Text = "Skor 0";
            // 
            // btnYeniOyun
            // 
            this.btnYeniOyun.BackColor = System.Drawing.Color.MidnightBlue;
            this.btnYeniOyun.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnYeniOyun.ForeColor = System.Drawing.Color.White;
            this.btnYeniOyun.Location = new System.Drawing.Point(535, 18);
            this.btnYeniOyun.Name = "btnYeniOyun";
            this.btnYeniOyun.Size = new System.Drawing.Size(125, 36);
            this.btnYeniOyun.TabIndex = 4;
            this.btnYeniOyun.Text = "Yeni Oyun";
            this.btnYeniOyun.UseVisualStyleBackColor = false;
            // 
            // lblImza
            // 
            this.lblImza.Font = new System.Drawing.Font("Segoe UI", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblImza.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(95)))), ((int)(((byte)(143)))), ((int)(((byte)(47)))));
            this.lblImza.Location = new System.Drawing.Point(21, 518);
            this.lblImza.Name = "lblImza";
            this.lblImza.Size = new System.Drawing.Size(640, 48);
            this.lblImza.TabIndex = 5;
            this.lblImza.Text = "mtkaya.me";
            this.lblImza.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // tmrOyun
            // 
            this.tmrOyun.Interval = 25;
            // 
            // tmrImza
            // 
            this.tmrImza.Interval = 50;
            // 
            // lblGitHub
            // 
            this.lblGitHub.Font = new System.Drawing.Font("Segoe UI", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblGitHub.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(95)))), ((int)(((byte)(143)))), ((int)(((byte)(47)))));
            this.lblGitHub.Location = new System.Drawing.Point(18, 471);
            this.lblGitHub.Name = "lblGitHub";
            this.lblGitHub.Size = new System.Drawing.Size(640, 48);
            this.lblGitHub.TabIndex = 6;
            this.lblGitHub.Text = "GitHub: mehmettalhakaya";
            this.lblGitHub.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.WhiteSmoke;
            this.ClientSize = new System.Drawing.Size(680, 575);
            this.Controls.Add(this.lblGitHub);
            this.Controls.Add(this.lblImza);
            this.Controls.Add(this.btnYeniOyun);
            this.Controls.Add(this.lblSkor);
            this.Controls.Add(this.lblKontrol);
            this.Controls.Add(this.lblBaslik);
            this.Controls.Add(this.pnlOyun);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.KeyPreview = true;
            this.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.MaximizeBox = false;
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Flappy Bird";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.pnlOyun.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.picOyuncu)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel pnlOyun;
        private System.Windows.Forms.PictureBox picOyuncu;
        private System.Windows.Forms.Panel pnlZemin;
        private System.Windows.Forms.Panel pnlEngel1Ust;
        private System.Windows.Forms.Panel pnlEngel2Alt;
        private System.Windows.Forms.Panel pnlEngel2Ust;
        private System.Windows.Forms.Panel pnlEngel1Alt;
        private System.Windows.Forms.Label lblBaslik;
        private System.Windows.Forms.Label lblKontrol;
        private System.Windows.Forms.Label lblSkor;
        private System.Windows.Forms.Label lblGameOver;
        private System.Windows.Forms.Button btnYeniOyun;
        private System.Windows.Forms.Label lblImza;
        private System.Windows.Forms.Timer tmrOyun;
        private System.Windows.Forms.Timer tmrImza;
        private System.Windows.Forms.Label lblGitHub;
    }
}


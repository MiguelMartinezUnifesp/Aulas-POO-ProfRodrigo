namespace WindowsFormsApp111111
{
    partial class Form1
    {
        /// <summary>
        /// Variável de designer necessária.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpar os recursos que estão sendo usados.
        /// </summary>
        /// <param name="disposing">true se for necessário descartar os recursos gerenciados; caso contrário, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código gerado pelo Windows Form Designer

        /// <summary>
        /// Método necessário para suporte ao Designer - não modifique 
        /// o conteúdo deste método com o editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.meuTimer = new System.Windows.Forms.Timer(this.components);
            this.minhaEstrela = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.minhaEstrela)).BeginInit();
            this.SuspendLayout();
            // 
            // meuTimer
            // 
            this.meuTimer.Enabled = true;
            this.meuTimer.Interval = 30;
            this.meuTimer.Tick += new System.EventHandler(this.meuTimer_Tick);
            // 
            // minhaEstrela
            // 
            this.minhaEstrela.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.minhaEstrela.BackgroundImage = global::WindowsFormsApp111111.Properties.Resources.pngtree_gold_star_symbol_png_image_13130484;
            this.minhaEstrela.Location = new System.Drawing.Point(61, 39);
            this.minhaEstrela.Name = "minhaEstrela";
            this.minhaEstrela.Size = new System.Drawing.Size(165, 125);
            this.minhaEstrela.TabIndex = 0;
            this.minhaEstrela.TabStop = false;
            this.minhaEstrela.Click += new System.EventHandler(this.minhaEstrela_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.minhaEstrela);
            this.Name = "Form1";
            this.Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)(this.minhaEstrela)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Timer meuTimer;
        private System.Windows.Forms.PictureBox minhaEstrela;
    }
}


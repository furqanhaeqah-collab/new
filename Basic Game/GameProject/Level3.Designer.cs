namespace GameProject
{
    partial class Level3
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.player1 = new System.Windows.Forms.PictureBox();
            this.timerlevel3 = new System.Windows.Forms.Timer(this.components);
            ((System.ComponentModel.ISupportInitialize)(this.player1)).BeginInit();
            this.SuspendLayout();
            // 
            // player1
            // 
            this.player1.BackColor = System.Drawing.Color.Transparent;
            this.player1.Image = global::GameProject.Properties.Resources.playerShip1_orange;
            this.player1.InitialImage = null;
            this.player1.Location = new System.Drawing.Point(329, 332);
            this.player1.Name = "player1";
            this.player1.Size = new System.Drawing.Size(114, 96);
            this.player1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.player1.TabIndex = 3;
            this.player1.TabStop = false;
            // 
            // timerlevel3
            // 
            this.timerlevel3.Enabled = true;
            this.timerlevel3.Interval = 60;
            this.timerlevel3.Tick += new System.EventHandler(this.timerlevel3_Tick_1);
            // 
            // Level3
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = global::GameProject.Properties.Resources.background_with_stars;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.player1);
            this.Name = "Level3";
            this.Text = "Level3";
            this.Load += new System.EventHandler(this.Level3_Load);
            ((System.ComponentModel.ISupportInitialize)(this.player1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        public System.Windows.Forms.PictureBox player1;
        private System.Windows.Forms.Timer timerlevel3;
    }
}
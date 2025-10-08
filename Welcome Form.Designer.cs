namespace Espace_Solution
{
    partial class Welcomeform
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
            this.btngs = new System.Windows.Forms.Button();
            this.pbclose = new System.Windows.Forms.PictureBox();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.label1 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.pbclose)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // btngs
            // 
            this.btngs.BackColor = System.Drawing.Color.Moccasin;
            this.btngs.Font = new System.Drawing.Font("Roboto", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btngs.Location = new System.Drawing.Point(800, 469);
            this.btngs.Name = "btngs";
            this.btngs.Size = new System.Drawing.Size(136, 44);
            this.btngs.TabIndex = 1;
            this.btngs.Text = "Get Start";
            this.btngs.UseVisualStyleBackColor = false;
            this.btngs.Click += new System.EventHandler(this.btngs_Click);
            // 
            // pbclose
            // 
            this.pbclose.BackColor = System.Drawing.Color.Transparent;
            this.pbclose.BackgroundImage = global::Espace_Solution.Properties.Resources.digital_art_moon_wallpaper;
            this.pbclose.Image = global::Espace_Solution.Properties.Resources.delete_removebg_preview;
            this.pbclose.Location = new System.Drawing.Point(926, 13);
            this.pbclose.Name = "pbclose";
            this.pbclose.Size = new System.Drawing.Size(61, 48);
            this.pbclose.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pbclose.TabIndex = 2;
            this.pbclose.TabStop = false;
            this.pbclose.Click += new System.EventHandler(this.pictureBox2_Click);
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = global::Espace_Solution.Properties.Resources.digital_art_moon_wallpaper;
            this.pictureBox1.Location = new System.Drawing.Point(-7, -9);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(1008, 570);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 0;
            this.pictureBox1.TabStop = false;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.White;
            this.label1.Font = new System.Drawing.Font("Poppins", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(361, 215);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(351, 50);
            this.label1.TabIndex = 3;
            this.label1.Text = "Welcome Mars Colony ";
            // 
            // Welcomeform
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1000, 557);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.pbclose);
            this.Controls.Add(this.btngs);
            this.Controls.Add(this.pictureBox1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "Welcomeform";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Welcome Form";
            this.Load += new System.EventHandler(this.Welcomeform_Load);
            ((System.ComponentModel.ISupportInitialize)(this.pbclose)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Button btngs;
        private System.Windows.Forms.PictureBox pbclose;
        private System.Windows.Forms.Label label1;
    }
}


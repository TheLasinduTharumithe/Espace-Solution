namespace Espace_Solution
{
    partial class Job_Register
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
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.txtsh = new System.Windows.Forms.TextBox();
            this.btnclr = new System.Windows.Forms.Button();
            this.btndlt = new System.Windows.Forms.Button();
            this.btnudt = new System.Windows.Forms.Button();
            this.btnrg = new System.Windows.Forms.Button();
            this.dgvjob = new System.Windows.Forms.DataGridView();
            this.txtjobfield = new System.Windows.Forms.TextBox();
            this.txtdescription = new System.Windows.Forms.TextBox();
            this.txtjobid = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.pictureBox2 = new System.Windows.Forms.PictureBox();
            this.pbback = new System.Windows.Forms.PictureBox();
            this.pbclose = new System.Windows.Forms.PictureBox();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvjob)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbback)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbclose)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.txtsh);
            this.groupBox1.Controls.Add(this.btnclr);
            this.groupBox1.Controls.Add(this.btndlt);
            this.groupBox1.Controls.Add(this.btnudt);
            this.groupBox1.Controls.Add(this.btnrg);
            this.groupBox1.Controls.Add(this.dgvjob);
            this.groupBox1.Controls.Add(this.txtjobfield);
            this.groupBox1.Controls.Add(this.txtdescription);
            this.groupBox1.Controls.Add(this.txtjobid);
            this.groupBox1.Controls.Add(this.label3);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Controls.Add(this.pictureBox2);
            this.groupBox1.Font = new System.Drawing.Font("Poppins SemiBold", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox1.Location = new System.Drawing.Point(68, 65);
            this.groupBox1.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Padding = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.groupBox1.Size = new System.Drawing.Size(985, 489);
            this.groupBox1.TabIndex = 11;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Job Register";
            // 
            // txtsh
            // 
            this.txtsh.Location = new System.Drawing.Point(732, 109);
            this.txtsh.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txtsh.Name = "txtsh";
            this.txtsh.Size = new System.Drawing.Size(168, 33);
            this.txtsh.TabIndex = 26;
            this.txtsh.Text = "Search";
            this.txtsh.TextChanged += new System.EventHandler(this.txtsh_TextChanged);
            // 
            // btnclr
            // 
            this.btnclr.BackColor = System.Drawing.Color.LightCoral;
            this.btnclr.Location = new System.Drawing.Point(880, 32);
            this.btnclr.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnclr.Name = "btnclr";
            this.btnclr.Size = new System.Drawing.Size(85, 34);
            this.btnclr.TabIndex = 25;
            this.btnclr.Text = "Clear";
            this.btnclr.UseVisualStyleBackColor = false;
            this.btnclr.Click += new System.EventHandler(this.btnclr_Click);
            // 
            // btndlt
            // 
            this.btndlt.BackColor = System.Drawing.Color.LightCoral;
            this.btndlt.Location = new System.Drawing.Point(784, 32);
            this.btndlt.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btndlt.Name = "btndlt";
            this.btndlt.Size = new System.Drawing.Size(97, 34);
            this.btndlt.TabIndex = 24;
            this.btndlt.Text = "Delete";
            this.btndlt.UseVisualStyleBackColor = false;
            this.btndlt.Click += new System.EventHandler(this.btndlt_Click);
            // 
            // btnudt
            // 
            this.btnudt.BackColor = System.Drawing.Color.LightCoral;
            this.btnudt.Location = new System.Drawing.Point(681, 32);
            this.btnudt.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnudt.Name = "btnudt";
            this.btnudt.Size = new System.Drawing.Size(97, 34);
            this.btnudt.TabIndex = 23;
            this.btnudt.Text = "Update";
            this.btnudt.UseVisualStyleBackColor = false;
            this.btnudt.Click += new System.EventHandler(this.btnudt_Click);
            // 
            // btnrg
            // 
            this.btnrg.BackColor = System.Drawing.Color.LightCoral;
            this.btnrg.Location = new System.Drawing.Point(560, 32);
            this.btnrg.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnrg.Name = "btnrg";
            this.btnrg.Size = new System.Drawing.Size(120, 34);
            this.btnrg.TabIndex = 22;
            this.btnrg.Text = "Register";
            this.btnrg.UseVisualStyleBackColor = false;
            this.btnrg.Click += new System.EventHandler(this.btnrg_Click);
            // 
            // dgvjob
            // 
            this.dgvjob.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvjob.Location = new System.Drawing.Point(369, 193);
            this.dgvjob.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.dgvjob.Name = "dgvjob";
            this.dgvjob.RowHeadersWidth = 51;
            this.dgvjob.RowTemplate.Height = 24;
            this.dgvjob.Size = new System.Drawing.Size(531, 266);
            this.dgvjob.TabIndex = 21;
            // 
            // txtjobfield
            // 
            this.txtjobfield.Location = new System.Drawing.Point(183, 241);
            this.txtjobfield.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txtjobfield.Name = "txtjobfield";
            this.txtjobfield.Size = new System.Drawing.Size(168, 33);
            this.txtjobfield.TabIndex = 19;
            // 
            // txtdescription
            // 
            this.txtdescription.Location = new System.Drawing.Point(183, 292);
            this.txtdescription.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txtdescription.Name = "txtdescription";
            this.txtdescription.Size = new System.Drawing.Size(168, 33);
            this.txtdescription.TabIndex = 17;
            // 
            // txtjobid
            // 
            this.txtjobid.Location = new System.Drawing.Point(183, 193);
            this.txtjobid.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txtjobid.Name = "txtjobid";
            this.txtjobid.Size = new System.Drawing.Size(168, 33);
            this.txtjobid.TabIndex = 16;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(32, 292);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(112, 30);
            this.label3.TabIndex = 13;
            this.label3.Text = "Description";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(32, 244);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(95, 30);
            this.label2.TabIndex = 12;
            this.label2.Text = " Job Field";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(32, 196);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(67, 30);
            this.label1.TabIndex = 11;
            this.label1.Text = "Job Id";
            // 
            // pictureBox2
            // 
            this.pictureBox2.Image = global::Espace_Solution.Properties.Resources.job_search1;
            this.pictureBox2.Location = new System.Drawing.Point(364, 32);
            this.pictureBox2.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.pictureBox2.Name = "pictureBox2";
            this.pictureBox2.Size = new System.Drawing.Size(191, 119);
            this.pictureBox2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox2.TabIndex = 6;
            this.pictureBox2.TabStop = false;
            // 
            // pbback
            // 
            this.pbback.BackColor = System.Drawing.Color.Transparent;
            this.pbback.BackgroundImage = global::Espace_Solution.Properties.Resources.digital_art_moon_wallpaper;
            this.pbback.Image = global::Espace_Solution.Properties.Resources.left_arrow;
            this.pbback.Location = new System.Drawing.Point(12, 10);
            this.pbback.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.pbback.Name = "pbback";
            this.pbback.Size = new System.Drawing.Size(61, 48);
            this.pbback.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pbback.TabIndex = 13;
            this.pbback.TabStop = false;
            this.pbback.Click += new System.EventHandler(this.pbback_Click);
            // 
            // pbclose
            // 
            this.pbclose.BackColor = System.Drawing.Color.Transparent;
            this.pbclose.BackgroundImage = global::Espace_Solution.Properties.Resources.digital_art_moon_wallpaper;
            this.pbclose.Image = global::Espace_Solution.Properties.Resources.delete_removebg_preview;
            this.pbclose.Location = new System.Drawing.Point(992, 10);
            this.pbclose.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.pbclose.Name = "pbclose";
            this.pbclose.Size = new System.Drawing.Size(61, 48);
            this.pbclose.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pbclose.TabIndex = 12;
            this.pbclose.TabStop = false;
            this.pbclose.Click += new System.EventHandler(this.pbclose_Click);
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = global::Espace_Solution.Properties.Resources.digital_art_moon_wallpaper;
            this.pictureBox1.Location = new System.Drawing.Point(-4, -9);
            this.pictureBox1.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(1085, 617);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 10;
            this.pictureBox1.TabStop = false;
            // 
            // Job_Register
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1075, 596);
            this.Controls.Add(this.pbback);
            this.Controls.Add(this.pbclose);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.pictureBox1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.Name = "Job_Register";
            this.Text = "Job_Register";
            this.Load += new System.EventHandler(this.Job_Register_Load);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvjob)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbback)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbclose)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.PictureBox pbback;
        private System.Windows.Forms.PictureBox pbclose;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Button btnclr;
        private System.Windows.Forms.Button btndlt;
        private System.Windows.Forms.Button btnudt;
        private System.Windows.Forms.Button btnrg;
        private System.Windows.Forms.DataGridView dgvjob;
        private System.Windows.Forms.TextBox txtjobfield;
        private System.Windows.Forms.TextBox txtdescription;
        private System.Windows.Forms.TextBox txtjobid;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.PictureBox pictureBox2;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.TextBox txtsh;
    }
}
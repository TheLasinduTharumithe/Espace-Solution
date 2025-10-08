namespace Espace_Solution
{
    partial class Trip_Register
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
            this.dtprd = new System.Windows.Forms.DateTimePicker();
            this.dtpld = new System.Windows.Forms.DateTimePicker();
            this.lbl = new System.Windows.Forms.Label();
            this.txtJetCode = new System.Windows.Forms.TextBox();
            this.btnclear = new System.Windows.Forms.Button();
            this.btndelete = new System.Windows.Forms.Button();
            this.btnud = new System.Windows.Forms.Button();
            this.btnrg = new System.Windows.Forms.Button();
            this.dgvtrip = new System.Windows.Forms.DataGridView();
            this.txtTripId = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.pictureBox2 = new System.Windows.Forms.PictureBox();
            this.pictureBox10 = new System.Windows.Forms.PictureBox();
            this.pbclose = new System.Windows.Forms.PictureBox();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.txtsh = new System.Windows.Forms.TextBox();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvtrip)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox10)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbclose)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.txtsh);
            this.groupBox1.Controls.Add(this.dtprd);
            this.groupBox1.Controls.Add(this.dtpld);
            this.groupBox1.Controls.Add(this.lbl);
            this.groupBox1.Controls.Add(this.txtJetCode);
            this.groupBox1.Controls.Add(this.btnclear);
            this.groupBox1.Controls.Add(this.btndelete);
            this.groupBox1.Controls.Add(this.btnud);
            this.groupBox1.Controls.Add(this.btnrg);
            this.groupBox1.Controls.Add(this.dgvtrip);
            this.groupBox1.Controls.Add(this.txtTripId);
            this.groupBox1.Controls.Add(this.label3);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Controls.Add(this.pictureBox2);
            this.groupBox1.Font = new System.Drawing.Font("Poppins SemiBold", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox1.Location = new System.Drawing.Point(80, 70);
            this.groupBox1.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Padding = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.groupBox1.Size = new System.Drawing.Size(964, 478);
            this.groupBox1.TabIndex = 12;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Trip Register";
            // 
            // dtprd
            // 
            this.dtprd.Location = new System.Drawing.Point(183, 338);
            this.dtprd.Margin = new System.Windows.Forms.Padding(4);
            this.dtprd.Name = "dtprd";
            this.dtprd.Size = new System.Drawing.Size(168, 33);
            this.dtprd.TabIndex = 29;
            // 
            // dtpld
            // 
            this.dtpld.Location = new System.Drawing.Point(183, 287);
            this.dtpld.Margin = new System.Windows.Forms.Padding(4);
            this.dtpld.Name = "dtpld";
            this.dtpld.Size = new System.Drawing.Size(168, 33);
            this.dtpld.TabIndex = 28;
            // 
            // lbl
            // 
            this.lbl.AutoSize = true;
            this.lbl.Location = new System.Drawing.Point(51, 238);
            this.lbl.Name = "lbl";
            this.lbl.Size = new System.Drawing.Size(97, 30);
            this.lbl.TabIndex = 27;
            this.lbl.Text = "Jert Code";
            // 
            // txtJetCode
            // 
            this.txtJetCode.Location = new System.Drawing.Point(183, 238);
            this.txtJetCode.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txtJetCode.Name = "txtJetCode";
            this.txtJetCode.Size = new System.Drawing.Size(168, 33);
            this.txtJetCode.TabIndex = 26;
            // 
            // btnclear
            // 
            this.btnclear.BackColor = System.Drawing.Color.LightCoral;
            this.btnclear.Location = new System.Drawing.Point(871, 32);
            this.btnclear.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnclear.Name = "btnclear";
            this.btnclear.Size = new System.Drawing.Size(85, 34);
            this.btnclear.TabIndex = 25;
            this.btnclear.Text = "Clear";
            this.btnclear.UseVisualStyleBackColor = false;
            this.btnclear.Click += new System.EventHandler(this.btnclear_Click);
            // 
            // btndelete
            // 
            this.btndelete.BackColor = System.Drawing.Color.LightCoral;
            this.btndelete.Location = new System.Drawing.Point(779, 32);
            this.btndelete.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btndelete.Name = "btndelete";
            this.btndelete.Size = new System.Drawing.Size(95, 34);
            this.btndelete.TabIndex = 24;
            this.btndelete.Text = "Delete";
            this.btndelete.UseVisualStyleBackColor = false;
            this.btndelete.Click += new System.EventHandler(this.btndelete_Click);
            // 
            // btnud
            // 
            this.btnud.BackColor = System.Drawing.Color.LightCoral;
            this.btnud.Location = new System.Drawing.Point(680, 32);
            this.btnud.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnud.Name = "btnud";
            this.btnud.Size = new System.Drawing.Size(96, 34);
            this.btnud.TabIndex = 23;
            this.btnud.Text = "Update";
            this.btnud.UseVisualStyleBackColor = false;
            this.btnud.Click += new System.EventHandler(this.btnud_Click);
            // 
            // btnrg
            // 
            this.btnrg.BackColor = System.Drawing.Color.LightCoral;
            this.btnrg.Location = new System.Drawing.Point(563, 32);
            this.btnrg.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnrg.Name = "btnrg";
            this.btnrg.Size = new System.Drawing.Size(112, 34);
            this.btnrg.TabIndex = 22;
            this.btnrg.Text = "Register";
            this.btnrg.UseVisualStyleBackColor = false;
            this.btnrg.Click += new System.EventHandler(this.btnrg_Click);
            // 
            // dgvtrip
            // 
            this.dgvtrip.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvtrip.Location = new System.Drawing.Point(364, 176);
            this.dgvtrip.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.dgvtrip.Name = "dgvtrip";
            this.dgvtrip.RowHeadersWidth = 51;
            this.dgvtrip.RowTemplate.Height = 24;
            this.dgvtrip.Size = new System.Drawing.Size(568, 258);
            this.dgvtrip.TabIndex = 21;
            // 
            // txtTripId
            // 
            this.txtTripId.Location = new System.Drawing.Point(183, 193);
            this.txtTripId.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txtTripId.Name = "txtTripId";
            this.txtTripId.Size = new System.Drawing.Size(168, 33);
            this.txtTripId.TabIndex = 16;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(32, 338);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(115, 30);
            this.label3.TabIndex = 13;
            this.label3.Text = "Return Date";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(32, 287);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(121, 30);
            this.label2.TabIndex = 12;
            this.label2.Text = "Launch Date";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(85, 193);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(68, 30);
            this.label1.TabIndex = 11;
            this.label1.Text = "Trip Id";
            // 
            // pictureBox2
            // 
            this.pictureBox2.Image = global::Espace_Solution.Properties.Resources.travel_bag1;
            this.pictureBox2.Location = new System.Drawing.Point(357, 32);
            this.pictureBox2.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.pictureBox2.Name = "pictureBox2";
            this.pictureBox2.Size = new System.Drawing.Size(191, 119);
            this.pictureBox2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox2.TabIndex = 6;
            this.pictureBox2.TabStop = false;
            // 
            // pictureBox10
            // 
            this.pictureBox10.BackColor = System.Drawing.Color.Transparent;
            this.pictureBox10.BackgroundImage = global::Espace_Solution.Properties.Resources.digital_art_moon_wallpaper;
            this.pictureBox10.Image = global::Espace_Solution.Properties.Resources.left_arrow;
            this.pictureBox10.Location = new System.Drawing.Point(12, 12);
            this.pictureBox10.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.pictureBox10.Name = "pictureBox10";
            this.pictureBox10.Size = new System.Drawing.Size(61, 48);
            this.pictureBox10.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox10.TabIndex = 11;
            this.pictureBox10.TabStop = false;
            this.pictureBox10.Click += new System.EventHandler(this.pictureBox10_Click);
            // 
            // pbclose
            // 
            this.pbclose.BackColor = System.Drawing.Color.Transparent;
            this.pbclose.BackgroundImage = global::Espace_Solution.Properties.Resources.digital_art_moon_wallpaper;
            this.pbclose.Image = global::Espace_Solution.Properties.Resources.delete_removebg_preview;
            this.pbclose.Location = new System.Drawing.Point(983, 12);
            this.pbclose.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.pbclose.Name = "pbclose";
            this.pbclose.Size = new System.Drawing.Size(61, 48);
            this.pbclose.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pbclose.TabIndex = 10;
            this.pbclose.TabStop = false;
            this.pbclose.Click += new System.EventHandler(this.pbclose_Click);
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = global::Espace_Solution.Properties.Resources.digital_art_moon_wallpaper;
            this.pictureBox1.Location = new System.Drawing.Point(-7, -28);
            this.pictureBox1.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(1079, 597);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 3;
            this.pictureBox1.TabStop = false;
            // 
            // txtsh
            // 
            this.txtsh.Location = new System.Drawing.Point(764, 97);
            this.txtsh.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txtsh.Name = "txtsh";
            this.txtsh.Size = new System.Drawing.Size(168, 33);
            this.txtsh.TabIndex = 30;
            this.txtsh.Text = "Search";
            this.txtsh.TextChanged += new System.EventHandler(this.txtsh_TextChanged);
            // 
            // Trip_Register
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1056, 559);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.pictureBox10);
            this.Controls.Add(this.pbclose);
            this.Controls.Add(this.pictureBox1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.Name = "Trip_Register";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Trip_Register";
            this.Load += new System.EventHandler(this.Trip_Register_Load);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvtrip)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox10)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbclose)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.PictureBox pictureBox10;
        private System.Windows.Forms.PictureBox pbclose;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Button btnclear;
        private System.Windows.Forms.Button btndelete;
        private System.Windows.Forms.Button btnud;
        private System.Windows.Forms.Button btnrg;
        private System.Windows.Forms.DataGridView dgvtrip;
        private System.Windows.Forms.TextBox txtTripId;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.PictureBox pictureBox2;
        private System.Windows.Forms.Label lbl;
        private System.Windows.Forms.TextBox txtJetCode;
        private System.Windows.Forms.DateTimePicker dtprd;
        private System.Windows.Forms.DateTimePicker dtpld;
        private System.Windows.Forms.TextBox txtsh;
    }
}
namespace QLSV.GUI
{
    partial class GV_Diem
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
            this.panel1 = new System.Windows.Forms.Panel();
            this.label11 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.cbbNamHoc = new System.Windows.Forms.ComboBox();
            this.cbbHocKy = new System.Windows.Forms.ComboBox();
            this.dgvDiem = new System.Windows.Forms.DataGridView();
            this.btnHocBong = new System.Windows.Forms.Button();
            this.btnLuuDiem = new System.Windows.Forms.Button();
            this.btnRot = new System.Windows.Forms.Button();
            this.btnChon = new System.Windows.Forms.Button();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.btnThongBao = new System.Windows.Forms.Button();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.btnCanhCao = new System.Windows.Forms.Button();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDiem)).BeginInit();
            this.groupBox1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.label11);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel1.Location = new System.Drawing.Point(70, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1487, 68);
            this.panel1.TabIndex = 66;
            // 
            // label11
            // 
            this.label11.BackColor = System.Drawing.Color.LemonChiffon;
            this.label11.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label11.Dock = System.Windows.Forms.DockStyle.Left;
            this.label11.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.125F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label11.Location = new System.Drawing.Point(0, 0);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(272, 68);
            this.label11.TabIndex = 36;
            this.label11.Text = "Quản lý Điểm";
            this.label11.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label2
            // 
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.875F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(138, 179);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(141, 46);
            this.label2.TabIndex = 71;
            this.label2.Text = "Năm học";
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label1
            // 
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.875F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(138, 90);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(120, 46);
            this.label1.TabIndex = 70;
            this.label1.Text = "Học Kỳ";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // cbbNamHoc
            // 
            this.cbbNamHoc.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cbbNamHoc.FormattingEnabled = true;
            this.cbbNamHoc.Location = new System.Drawing.Point(322, 181);
            this.cbbNamHoc.Name = "cbbNamHoc";
            this.cbbNamHoc.Size = new System.Drawing.Size(198, 45);
            this.cbbNamHoc.TabIndex = 69;
            // 
            // cbbHocKy
            // 
            this.cbbHocKy.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cbbHocKy.FormattingEnabled = true;
            this.cbbHocKy.Location = new System.Drawing.Point(322, 92);
            this.cbbHocKy.Name = "cbbHocKy";
            this.cbbHocKy.Size = new System.Drawing.Size(198, 45);
            this.cbbHocKy.TabIndex = 68;
            // 
            // dgvDiem
            // 
            this.dgvDiem.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvDiem.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvDiem.Location = new System.Drawing.Point(70, 248);
            this.dgvDiem.Name = "dgvDiem";
            this.dgvDiem.RowHeadersWidth = 82;
            this.dgvDiem.RowTemplate.Height = 33;
            this.dgvDiem.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvDiem.Size = new System.Drawing.Size(1370, 558);
            this.dgvDiem.TabIndex = 67;
            this.dgvDiem.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvDiem_CellClick);
            this.dgvDiem.CellValidating += new System.Windows.Forms.DataGridViewCellValidatingEventHandler(this.dgvDiem_CellValidating);
            // 
            // btnHocBong
            // 
            this.btnHocBong.BackColor = System.Drawing.Color.Aquamarine;
            this.btnHocBong.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.125F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnHocBong.Location = new System.Drawing.Point(47, 44);
            this.btnHocBong.Name = "btnHocBong";
            this.btnHocBong.Size = new System.Drawing.Size(198, 118);
            this.btnHocBong.TabIndex = 73;
            this.btnHocBong.Text = "DSSV Đạt học bổng";
            this.btnHocBong.UseVisualStyleBackColor = false;
            this.btnHocBong.Click += new System.EventHandler(this.btnHocBong_Click);
            // 
            // btnLuuDiem
            // 
            this.btnLuuDiem.BackColor = System.Drawing.SystemColors.ControlLight;
            this.btnLuuDiem.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.125F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnLuuDiem.Location = new System.Drawing.Point(1076, 107);
            this.btnLuuDiem.Name = "btnLuuDiem";
            this.btnLuuDiem.Size = new System.Drawing.Size(180, 69);
            this.btnLuuDiem.TabIndex = 72;
            this.btnLuuDiem.Text = "Lưu điểm";
            this.btnLuuDiem.UseVisualStyleBackColor = false;
            this.btnLuuDiem.Click += new System.EventHandler(this.btnLuuDiem_Click);
            // 
            // btnRot
            // 
            this.btnRot.BackColor = System.Drawing.Color.LightPink;
            this.btnRot.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.125F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRot.Location = new System.Drawing.Point(61, 54);
            this.btnRot.Name = "btnRot";
            this.btnRot.Size = new System.Drawing.Size(180, 99);
            this.btnRot.TabIndex = 74;
            this.btnRot.Text = "DSSV Rớt";
            this.btnRot.UseVisualStyleBackColor = false;
            this.btnRot.Click += new System.EventHandler(this.btnRot_Click);
            // 
            // btnChon
            // 
            this.btnChon.BackColor = System.Drawing.SystemColors.ControlLight;
            this.btnChon.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.125F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnChon.Location = new System.Drawing.Point(679, 107);
            this.btnChon.Name = "btnChon";
            this.btnChon.Size = new System.Drawing.Size(180, 69);
            this.btnChon.TabIndex = 75;
            this.btnChon.Text = "Chọn";
            this.btnChon.UseVisualStyleBackColor = false;
            this.btnChon.Click += new System.EventHandler(this.btnChon_Click);
            // 
            // groupBox1
            // 
            this.groupBox1.BackColor = System.Drawing.Color.CadetBlue;
            this.groupBox1.Controls.Add(this.btnThongBao);
            this.groupBox1.Controls.Add(this.btnHocBong);
            this.groupBox1.Location = new System.Drawing.Point(176, 825);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(567, 209);
            this.groupBox1.TabIndex = 76;
            this.groupBox1.TabStop = false;
            // 
            // btnThongBao
            // 
            this.btnThongBao.BackColor = System.Drawing.SystemColors.Control;
            this.btnThongBao.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.125F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnThongBao.Location = new System.Drawing.Point(311, 68);
            this.btnThongBao.Name = "btnThongBao";
            this.btnThongBao.Size = new System.Drawing.Size(206, 94);
            this.btnThongBao.TabIndex = 77;
            this.btnThongBao.Text = "Gửi Thông báo";
            this.btnThongBao.UseVisualStyleBackColor = false;
            this.btnThongBao.Click += new System.EventHandler(this.btnThongBao_Click);
            // 
            // groupBox2
            // 
            this.groupBox2.BackColor = System.Drawing.Color.PaleVioletRed;
            this.groupBox2.Controls.Add(this.btnCanhCao);
            this.groupBox2.Controls.Add(this.btnRot);
            this.groupBox2.Location = new System.Drawing.Point(850, 825);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(567, 209);
            this.groupBox2.TabIndex = 77;
            this.groupBox2.TabStop = false;
            // 
            // btnCanhCao
            // 
            this.btnCanhCao.BackColor = System.Drawing.SystemColors.Control;
            this.btnCanhCao.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.125F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCanhCao.Location = new System.Drawing.Point(311, 68);
            this.btnCanhCao.Name = "btnCanhCao";
            this.btnCanhCao.Size = new System.Drawing.Size(180, 71);
            this.btnCanhCao.TabIndex = 77;
            this.btnCanhCao.Text = "Cảnh cáo";
            this.btnCanhCao.UseVisualStyleBackColor = false;
            this.btnCanhCao.Click += new System.EventHandler(this.btnCanhCao_Click);
            // 
            // GV_Diem
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(12F, 25F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ControlLightLight;
            this.ClientSize = new System.Drawing.Size(1557, 1048);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.btnChon);
            this.Controls.Add(this.btnLuuDiem);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.cbbNamHoc);
            this.Controls.Add(this.cbbHocKy);
            this.Controls.Add(this.dgvDiem);
            this.Name = "GV_Diem";
            this.Padding = new System.Windows.Forms.Padding(70, 0, 0, 0);
            this.Text = "Diem";
            this.Load += new System.EventHandler(this.GV_Diem_Load);
            this.panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvDiem)).EndInit();
            this.groupBox1.ResumeLayout(false);
            this.groupBox2.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ComboBox cbbNamHoc;
        private System.Windows.Forms.ComboBox cbbHocKy;
        private System.Windows.Forms.DataGridView dgvDiem;
        private System.Windows.Forms.Button btnHocBong;
        private System.Windows.Forms.Button btnLuuDiem;
        private System.Windows.Forms.Button btnRot;
        private System.Windows.Forms.Button btnChon;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Button btnThongBao;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.Button btnCanhCao;
    }
}
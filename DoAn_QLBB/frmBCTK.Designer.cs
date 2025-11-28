namespace QLSP
{
    partial class frmThongKeBaoCao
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
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.dgvBangChiTiet = new System.Windows.Forms.DataGridView();
            this.label7 = new System.Windows.Forms.Label();
            this.datNgay = new System.Windows.Forms.DateTimePicker();
            this.datDenNgay = new System.Windows.Forms.DateTimePicker();
            this.radNgay = new System.Windows.Forms.RadioButton();
            this.pnNgayThangNam = new System.Windows.Forms.Panel();
            this.btnThongKe = new System.Windows.Forms.Button();
            this.btnReset = new System.Windows.Forms.Button();
            this.groThoiGianTongKe = new System.Windows.Forms.GroupBox();
            ((System.ComponentModel.ISupportInitialize)(this.dgvBangChiTiet)).BeginInit();
            this.pnNgayThangNam.SuspendLayout();
            this.groThoiGianTongKe.SuspendLayout();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.White;
            this.label1.Font = new System.Drawing.Font("Times New Roman", 24F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.SaddleBrown;
            this.label1.Location = new System.Drawing.Point(497, 22);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(456, 45);
            this.label1.TabIndex = 0;
            this.label1.Text = "THỐNG KÊ - BÁO CÁO";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Times New Roman", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(74, 30);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(95, 26);
            this.label2.TabIndex = 6;
            this.label2.Text = "Từ ngày:";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Times New Roman", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(74, 91);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(108, 26);
            this.label3.TabIndex = 7;
            this.label3.Text = "Đến ngày:";
            // 
            // dgvBangChiTiet
            // 
            this.dgvBangChiTiet.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
            this.dgvBangChiTiet.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvBangChiTiet.Location = new System.Drawing.Point(216, 314);
            this.dgvBangChiTiet.Name = "dgvBangChiTiet";
            this.dgvBangChiTiet.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
            this.dgvBangChiTiet.RowHeadersWidth = 51;
            this.dgvBangChiTiet.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvBangChiTiet.Size = new System.Drawing.Size(1109, 448);
            this.dgvBangChiTiet.TabIndex = 11;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.BackColor = System.Drawing.Color.White;
            this.label7.Font = new System.Drawing.Font("Times New Roman", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.label7.Location = new System.Drawing.Point(212, 258);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(127, 26);
            this.label7.TabIndex = 12;
            this.label7.Text = "Bảng chi tiết";
            // 
            // datNgay
            // 
            this.datNgay.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.datNgay.Location = new System.Drawing.Point(229, 26);
            this.datNgay.Name = "datNgay";
            this.datNgay.Size = new System.Drawing.Size(172, 34);
            this.datNgay.TabIndex = 13;
            // 
            // datDenNgay
            // 
            this.datDenNgay.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.datDenNgay.Location = new System.Drawing.Point(229, 86);
            this.datDenNgay.Name = "datDenNgay";
            this.datDenNgay.Size = new System.Drawing.Size(172, 34);
            this.datDenNgay.TabIndex = 14;
            // 
            // radNgay
            // 
            this.radNgay.AutoSize = true;
            this.radNgay.Location = new System.Drawing.Point(45, 15);
            this.radNgay.Name = "radNgay";
            this.radNgay.Size = new System.Drawing.Size(82, 30);
            this.radNgay.TabIndex = 15;
            this.radNgay.TabStop = true;
            this.radNgay.Text = "Ngày";
            this.radNgay.UseVisualStyleBackColor = true;
            // 
            // pnNgayThangNam
            // 
            this.pnNgayThangNam.Controls.Add(this.radNgay);
            this.pnNgayThangNam.Font = new System.Drawing.Font("Times New Roman", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.pnNgayThangNam.Location = new System.Drawing.Point(718, 87);
            this.pnNgayThangNam.Name = "pnNgayThangNam";
            this.pnNgayThangNam.Size = new System.Drawing.Size(194, 63);
            this.pnNgayThangNam.TabIndex = 16;
            // 
            // btnThongKe
            // 
            this.btnThongKe.BackColor = System.Drawing.Color.SkyBlue;
            this.btnThongKe.Font = new System.Drawing.Font("Times New Roman", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnThongKe.Location = new System.Drawing.Point(718, 178);
            this.btnThongKe.Name = "btnThongKe";
            this.btnThongKe.Size = new System.Drawing.Size(170, 44);
            this.btnThongKe.TabIndex = 17;
            this.btnThongKe.Text = "Thống kê";
            this.btnThongKe.UseVisualStyleBackColor = false;
            this.btnThongKe.Click += new System.EventHandler(this.btnThongKe_Click);
            // 
            // btnReset
            // 
            this.btnReset.BackColor = System.Drawing.Color.SkyBlue;
            this.btnReset.Font = new System.Drawing.Font("Times New Roman", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnReset.Location = new System.Drawing.Point(943, 178);
            this.btnReset.Name = "btnReset";
            this.btnReset.Size = new System.Drawing.Size(175, 44);
            this.btnReset.TabIndex = 18;
            this.btnReset.Text = "Reset";
            this.btnReset.UseVisualStyleBackColor = false;
            this.btnReset.Click += new System.EventHandler(this.btnReset_Click_1);
            // 
            // groThoiGianTongKe
            // 
            this.groThoiGianTongKe.BackColor = System.Drawing.Color.Linen;
            this.groThoiGianTongKe.Controls.Add(this.label2);
            this.groThoiGianTongKe.Controls.Add(this.datNgay);
            this.groThoiGianTongKe.Controls.Add(this.datDenNgay);
            this.groThoiGianTongKe.Controls.Add(this.label3);
            this.groThoiGianTongKe.Font = new System.Drawing.Font("Times New Roman", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groThoiGianTongKe.Location = new System.Drawing.Point(217, 76);
            this.groThoiGianTongKe.Name = "groThoiGianTongKe";
            this.groThoiGianTongKe.Size = new System.Drawing.Size(439, 146);
            this.groThoiGianTongKe.TabIndex = 20;
            this.groThoiGianTongKe.TabStop = false;
            this.groThoiGianTongKe.Text = "Thời gian thống kê";
            // 
            // frmThongKeBaoCao
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(11F, 22F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(1337, 763);
            this.Controls.Add(this.groThoiGianTongKe);
            this.Controls.Add(this.btnReset);
            this.Controls.Add(this.btnThongKe);
            this.Controls.Add(this.pnNgayThangNam);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.dgvBangChiTiet);
            this.Controls.Add(this.label1);
            this.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "frmThongKeBaoCao";
            this.Text = "Thống Kê Báo Cáo";
            this.Load += new System.EventHandler(this.frmThongKeBaoCao_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvBangChiTiet)).EndInit();
            this.pnNgayThangNam.ResumeLayout(false);
            this.pnNgayThangNam.PerformLayout();
            this.groThoiGianTongKe.ResumeLayout(false);
            this.groThoiGianTongKe.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.DataGridView dgvBangChiTiet;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.DateTimePicker datNgay;
        private System.Windows.Forms.DateTimePicker datDenNgay;
        private System.Windows.Forms.RadioButton radNgay;
        private System.Windows.Forms.Panel pnNgayThangNam;
        private System.Windows.Forms.Button btnThongKe;
        private System.Windows.Forms.Button btnReset;
        private System.Windows.Forms.GroupBox groThoiGianTongKe;
    }
}
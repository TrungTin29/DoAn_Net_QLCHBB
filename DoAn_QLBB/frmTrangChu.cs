using DoAn_QLBB;
using DoAn_QLBH;
using QLSP;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace giaodien
{
    public partial class frmTrangChu : Form
    {
        public frmTrangChu()
        {
            InitializeComponent();
        }
        
        private void Form1_Load(object sender, EventArgs e)
        {
            SqlConnection conn = new SqlConnection();
            conn.ConnectionString = @"Data Source=LAPTOP-JLG8762D\MSSQLSERVER02;Initial Catalog=qlbanhang;Integrated Security=True";
        }
        private void OpenChildForm(Form childForm)
        {
            // Xóa form cũ trong panel
            if (panelMain.Controls.Count > 0)
                panelMain.Controls[0].Dispose();

            childForm.TopLevel = false; // Form con không phải top-level
            childForm.FormBorderStyle = FormBorderStyle.None; // Không viền
            childForm.Dock = DockStyle.Fill; // Chiếm hết panel
            panelMain.Controls.Add(childForm);
            panelMain.Tag = childForm;

            childForm.Show();
        }
        private void btndanhmuc_Click(object sender, EventArgs e)
        {
            frmTrangChu frm = new frmTrangChu();
            OpenChildForm(frm);
            frm.Show();

        }

        private void btnHoaDon_Click(object sender, EventArgs e)
        {
            frmHoaDon frm = new frmHoaDon();
            OpenChildForm(frm);
            frm.Show();
        }

        private void btnThongKe_Click(object sender, EventArgs e)
        {
            frmThongKeBaoCao frm = new frmThongKeBaoCao();
            OpenChildForm(frm);
            frm.Show();
        }

        private void btnSanPham_Click(object sender, EventArgs e)
        {
            frmQLSP frm = new frmQLSP();
            OpenChildForm(frm);
            frm.Show();
        }

        private void btnNhapHang_Click(object sender, EventArgs e)
        {
            frmNhapSanPham frm = new frmNhapSanPham();
            OpenChildForm(frm);
            frm.Show();
        }

        private void btnDangNhap_Click(object sender, EventArgs e)
        {
            frmDangNhap frm = new frmDangNhap();
            OpenChildForm(frm);
            frm.Show();
        }

        private void iconButton5_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}

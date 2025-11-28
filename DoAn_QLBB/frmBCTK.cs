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

namespace QLSP
{
    public partial class frmThongKeBaoCao : Form
    {
        public frmThongKeBaoCao()
        {
            InitializeComponent();
        }

        private void frmThongKeBaoCao_Load(object sender, EventArgs e)
        {
            
        }

        private void btnThongKe_Click(object sender, EventArgs e)
        {
            SqlConnection conn = new SqlConnection();
            conn.ConnectionString = @"Data Source=LAPTOP-JLG8762D\MSSQLSERVER02;Initial Catalog=qlbanhang;Integrated Security=True";

            try
            {
                conn.Open();

                string query = "";

                if (radNgay.Checked)
                {
                    query = @"
                SELECT 
                    hd.NgayLap, 
                    hd.MaHD, 
                    SUM(ct.ThanhTien) AS TongTien,
                    hd.TenNV
                FROM HoaDon hd
                JOIN CTHD ct ON hd.MaHD = ct.MaHD
                WHERE hd.NgayLap BETWEEN @TuNgay AND @DenNgay
                GROUP BY hd.NgayLap, hd.MaHD, hd.TenNV
                ORDER BY hd.NgayLap";
                }

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@TuNgay", datNgay.Value);
                cmd.Parameters.AddWithValue("@DenNgay", datDenNgay.Value);

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);

                dgvBangChiTiet.DataSource = dt;
                dgvBangChiTiet.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

                conn.Close();

                TinhToanTongKet();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi thống kê: " + ex.Message);
                conn.Close();
            }
        }

        private void TinhToanTongKet()
        {
            decimal tongDoanhThu = 0;
            int soLuongBan = 0;

            for (int i = 0; i < dgvBangChiTiet.Rows.Count; i++)
            {
                // CỘT TỔNG TIỀN
                if (dgvBangChiTiet.Rows[i].Cells["TongTien"].Value != DBNull.Value)
                {
                    tongDoanhThu += Convert.ToDecimal(dgvBangChiTiet.Rows[i].Cells["TongTien"].Value);
                }

                // ĐẾM SỐ HOÁ ĐƠN (hoặc có bảng chi tiết thì sum số lượng)
                soLuongBan++;
            }
        }
        private void btnReset_Click(object sender, EventArgs e)
        {

            datNgay.Value = DateTime.Now.AddMonths(-1);
            datDenNgay.Value = DateTime.Now;

            dgvBangChiTiet.DataSource = null;
        }

        private void btnReset_Click_1(object sender, EventArgs e)
        {
            
            // Reset ngày về hôm nay
            datNgay.Value = DateTime.Today;
            datDenNgay.Value = DateTime.Today;

            // Bỏ chọn radio button
            radNgay.Checked = true;
            //radThang.Checked = false;
            //radNam.Checked = false;

            // Xóa nội dung các TextBox
            //txtTongDoanhThu.Clear();
            //txtTongSoDon.Clear();
            //txtSPBanChay.Clear();

            // Xóa bảng chi tiết
            dgvBangChiTiet.DataSource = null;
            dgvBangChiTiet.Rows.Clear();
        

    }
}
}
            

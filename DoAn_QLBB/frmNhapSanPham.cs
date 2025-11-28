using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace DoAn_QLBH
{
    public partial class frmNhapSanPham : Form
    {
        string connectionString = @"Data Source=LAPTOP-JLG8762D\MSSQLSERVER02;Initial Catalog=qlbanhang;Integrated Security=True";

        SqlDataAdapter da;
        DataTable dt = new DataTable();

        public frmNhapSanPham()
        {
            InitializeComponent();
        }

        // ================== LOAD FORM =====================
        private void frmNhapSanPham_Load(object sender, EventArgs e)
        {
            LoadData();
        }

        private void LoadData()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                da = new SqlDataAdapter("SELECT * FROM NhapHang", conn);
                dt = new DataTable();
                da.Fill(dt);
                dgvNhapHang.DataSource = dt;
            }
        }

        // ================== THÊM =====================
        private void btnThem_Click(object sender, EventArgs e)
        {
            // Kiểm tra DataTable đã được khởi tạo chưa
            if (dt == null)
            {
                dt = new DataTable();
                dt.Columns.Add("TenNV", typeof(string));
                dt.Columns.Add("NgayNhap", typeof(DateTime));
                dt.Columns.Add("MaSP", typeof(string));
                dt.Columns.Add("MaPN", typeof(string));
                dt.Columns.Add("SoLuong", typeof(int));
                dt.Columns.Add("DonGia", typeof(double));
                dt.Columns.Add("TongTien", typeof(double));
            }

            int soLuong;
            double donGia;

            // Kiểm tra dữ liệu nhập
            if (!int.TryParse(txtSoLuong.Text, out soLuong) || !double.TryParse(txtDonGia.Text, out donGia))
            {
                MessageBox.Show("Vui lòng nhập số hợp lệ cho Số lượng và Đơn giá.");
                return;
            }

            DataRow row = dt.NewRow();
            row["TenNV"] = txtNhanVien.Text;
            row["NgayNhap"] = dtpNgayNhap.Value;
            row["MaSP"] = txtMaSP.Text;
            row["MaPN"] = txtMaPN.Text;
            row["SoLuong"] = soLuong;
            row["DonGia"] = donGia;
            row["TongTien"] = soLuong * donGia;

            dt.Rows.Add(row);

            // Cập nhật DataGridView nếu có
            dgvNhapHang.DataSource = null;
            dgvNhapHang.DataSource = dt;
        }


        // ================== CHỌN HÀNG =====================
        private void dgvNhapHang_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return; // click tiêu đề cột

            DataGridViewRow row = dgvNhapHang.Rows[e.RowIndex];

            if (row.Cells["MaPN"].Value != null)
                txtMaPN.Text = row.Cells["MaPN"].Value.ToString();

            if (row.Cells["TenNV"].Value != null)
                txtNhanVien.Text = row.Cells["TenNV"].Value.ToString();

            if (row.Cells["MaSP"].Value != null)
                txtMaSP.Text = row.Cells["MaSP"].Value.ToString();

            if (row.Cells["SoLuong"].Value != null)
                txtSoLuong.Text = row.Cells["SoLuong"].Value.ToString();

            if (row.Cells["DonGia"].Value != null)
                txtDonGia.Text = row.Cells["DonGia"].Value.ToString();

            if (row.Cells["TongTien"].Value != null)
                txtTongTien.Text = row.Cells["TongTien"].Value.ToString();

            if (row.Cells["NgayNhap"].Value != null)
                dtpNgayNhap.Value = Convert.ToDateTime(row.Cells["NgayNhap"].Value);


        }

        // ================== SỬA =====================
        private void btnSua_Click(object sender, EventArgs e)
        {
            if (dgvNhapHang.CurrentRow == null) return;

            int index = dgvNhapHang.CurrentRow.Index;

            dt.Rows[index]["TenNV"] = txtNhanVien.Text;
            dt.Rows[index]["NgayNhap"] = dtpNgayNhap.Value.ToString("yyyy-MM-dd");
            dt.Rows[index]["MaSP"] = txtMaSP.Text;
            dt.Rows[index]["MaPN"] = txtMaPN.Text;
            dt.Rows[index]["SoLuong"] = txtSoLuong.Text;
            dt.Rows[index]["DonGia"] = txtDonGia.Text;
            dt.Rows[index]["TongTien"] =
            Convert.ToInt32(txtSoLuong.Text) * Convert.ToDouble(txtDonGia.Text);
        }

        // ================== XÓA =====================
        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (dgvNhapHang.CurrentRow == null) return;

            int index = dgvNhapHang.CurrentRow.Index;
            dt.Rows.RemoveAt(index);
        }


        private void btnLuu_Click(object sender, EventArgs e)
        {
            if (dt == null || dt.Rows.Count == 0)
            {
                MessageBox.Show("Chưa có dữ liệu để lưu!");
                return;
            }

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                SqlTransaction tran = conn.BeginTransaction();

                try
                {
                    foreach (DataRow row in dt.Rows)
                    {
                        string query = @"INSERT INTO NhapHang(MaNH, NgayNhap, TenNV, TongTien, SoLuongNhap)
                                 VALUES(@MaNH, @NgayNhap, @TenNV, @TongTien, @SoLuongNhap)";

                        SqlCommand cmd = new SqlCommand(query, conn, tran);

                        cmd.Parameters.Add("@MaNH", SqlDbType.Char, 5).Value = row["MaPN"].ToString();
                        cmd.Parameters.Add("@NgayNhap", SqlDbType.Date).Value = Convert.ToDateTime(row["NgayNhap"]);
                        cmd.Parameters.Add("@TenNV", SqlDbType.NVarChar, 50).Value = row["TenNV"].ToString();
                        cmd.Parameters.Add("@TongTien", SqlDbType.Float).Value = Convert.ToDouble(row["TongTien"]);
                        cmd.Parameters.Add("@SoLuongNhap", SqlDbType.Int).Value = Convert.ToInt32(row["SoLuong"]);

                        cmd.ExecuteNonQuery();
                    }

                    tran.Commit();
                    MessageBox.Show("Lưu dữ liệu thành công!");
                }
                catch (Exception ex)
                {
                    tran.Rollback();
                    MessageBox.Show("Lưu dữ liệu thất bại: " + ex.Message);
                }
            }
        }


        private void TaoBang()
        {
            dt.Columns.Add("TenNV");
            dt.Columns.Add("NgayNhap");
            dt.Columns.Add("MaSP");
            dt.Columns.Add("MaPN");
            dt.Columns.Add("SoLuong");
            dt.Columns.Add("DonGia");
            dt.Columns.Add("TongTien");

            dgvNhapHang.DataSource = dt;
        }
        private void frmNhapSanPham_Load_1(object sender, EventArgs e)
        {

            TaoBang();
        }
    }
}

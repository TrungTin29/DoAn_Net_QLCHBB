using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace DoAn_QLBH
{
    public partial class frmHoaDon : Form
    {
        // Kết nối dữ liệu vào sql server 
        SqlConnection kn = new SqlConnection(@"Data Source=LAPTOP-JLG8762D\MSSQLSERVER02;Initial Catalog=qlbanhang;Integrated Security=True");
        SqlDataAdapter adapter;
        DataSet ds = new DataSet();
        BindingSource bs = new BindingSource();
        DataTable dtGioHang = new DataTable();

        public frmHoaDon()
        {
            InitializeComponent();
        }
        private void ThucHienDataBinding()
        {
            // Lấy dữ liệu từ server
            adapter = new SqlDataAdapter("SELECT * FROM SanPham", kn);
            // Đổ dữ liệu vào dataset ds
            adapter.Fill(ds);
            bs.DataSource = ds.Tables[0];

            datGioHang.DataSource = bs;
        }

       

        private void TaoComBoBoxMaHang()
        {
            // Truy vấn dữ liệu
            string sql = "SELECT * FROM SanPham";
            adapter = new SqlDataAdapter(sql, kn);
            DataTable dtbSP = new DataTable();
            adapter.Fill(dtbSP);
            comMaHang.DataSource = dtbSP;
            comMaHang.DisplayMember = "MaSP";
            comMaHang.ValueMember = "MaSP";

        }
        
        private void frmHoaDon_Load(object sender, EventArgs e)
        {
            //ThucHienDataBinding();
            TaoGioHang();
            TaoComBoBoxMaHang();
            TaoComBoBoxTHD();


        }
        
        private void LayThongTinSanPham()
        {

            DataTable dtbSP = (DataTable)comMaHang.DataSource;
            DataRow[] dr = dtbSP.Select("MaSP='" + comMaHang.SelectedValue + "'");
            if(dr.Length > 0)
            {
                txtTenSanPham.Text = dr[0]["TenSP"].ToString();
                txtDonGia.Text = dr[0]["DonGia"].ToString();
                txtSoLuong.Text = dr[0]["SoLuong"].ToString();
            }
            
        }
        private void comMaHang_SelectedIndexChanged(object sender, EventArgs e)
        {
            LayThongTinSanPham();
        }

        private void thoátToolStripMenuItem_Click(object sender, EventArgs e)
        {
            DialogResult traloi;
            traloi = MessageBox.Show("Bạn có muốn thoát khỏi chương trình ?","Thông báo",
                MessageBoxButtons.OKCancel, MessageBoxIcon.Question);
            if(traloi == DialogResult.OK)
                this.Close();
        }

        private bool KiemTraTrungMaHD()
        {
            string sql = "SELECT * FROM HoaDon WHERE MaHD='" + txtMaHD.Text + "'";
            adapter = new SqlDataAdapter(sql, kn);
            DataTable dtbHD = new DataTable();
            adapter.Fill(dtbHD);
            if (datGioHang.Rows.Count > 0)
            {
                return false;
            }
            return true;
        }
        
        
        private double TinhTienGioHang()
        {
            double TongTien = 0;
            foreach(DataRow sanpham in dtGioHang.Rows)
            {
                TongTien += Convert.ToDouble(sanpham["ThanhTien"].ToString());

            }
            return TongTien;
        }
        private void TaoGioHang()
        {
            dtGioHang.Columns.Add("MaSP");
            dtGioHang.Columns.Add("TenSP");
            dtGioHang.Columns.Add("GiaBan");
            dtGioHang.Columns.Add("SoLuong");
            dtGioHang.Columns.Add("ThanhTien");
            
            datGioHang.DataSource = dtGioHang;
        }
        private void btnThemGH_Click(object sender, EventArgs e)
        {
            // Lấy DataRow của sản phẩm từ ComboBox
            DataTable dtbSP = (DataTable)comMaHang.DataSource;
            DataRow[] dr = dtbSP.Select("MaSP='" + comMaHang.SelectedValue + "'");
            decimal donGia = decimal.Parse(txtDonGia.Text);
            int soLuong = int.Parse(txtSoLuong.Text);

            // Lấy số lượng tồn kho hiện tại
            int soLuongKho = Convert.ToInt32(dr[0]["SoLuong"]);

            if (soLuong > soLuongKho)
            {
                MessageBox.Show("Số lượng đặt lớn hơn tồn kho!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            
            
            dtGioHang.Rows.Add(comMaHang.SelectedValue, txtTenSanPham.Text, txtDonGia.Text, txtSoLuong.Text, donGia*soLuong );
            txtThanhTien.Text = TinhTienGioHang().ToString();
            // Trừ tồn kho
            dr[0]["SoLuong"] = soLuongKho - soLuong;
        }

        private void datGioHang_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            if (datGioHang.Rows.Count > 0) {
                int stt = datGioHang.CurrentRow.Index;
                datGioHang.Rows.RemoveAt(stt);
            }
            txtThanhTien.Text = TinhTienGioHang().ToString();
        }

        
        private void TaoComBoBoxTHD()
        {
            string sql = "SELECT * FROM HoaDon";
            adapter = new SqlDataAdapter(sql, kn);
            DataTable dtbHD = new DataTable();
            adapter.Fill(dtbHD);
            comTimHoaDon.DataSource = dtbHD;
            comTimHoaDon.DisplayMember = "MaHD";
            comTimHoaDon.ValueMember = "MaHD";
        }

        // Cho người dùng nhắn số trong nút So luong
        private void txtSoLuong_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (char.IsDigit(e.KeyChar) || (char.IsControl(e.KeyChar))) 
            { 
                e.Handled = false;
            }
            else
            {
                e.Handled = true;
            }
        }
        // Cho người dùng nhắn số trong nút Don gia
        private void txtDonGia_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (char.IsDigit(e.KeyChar) || (char.IsControl(e.KeyChar)))
            {
                e.Handled = false;
            }
            else
            {
                e.Handled = true;
            }
        }

        private void btnXoaSP_Click(object sender, EventArgs e)
        {
            // Không có chọn dòng để xoá
            if(datGioHang.Rows.Count == 0)
            {
                MessageBox.Show("Giỏ hàng đang rỗng!","Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return; 
            }
            if(datGioHang.CurrentRow == null)
            {
                MessageBox.Show("Hãy chọn sản phẩm cần xoá!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int rowIndex = datGioHang.CurrentRow.Index;

            DialogResult tl;
            tl = MessageBox.Show("Bạn có chắc muốn xoá sản phẩm này!","Thông báo",
                MessageBoxButtons.OKCancel, MessageBoxIcon.Question);
            if (tl == DialogResult.OK)
            {
                dtGioHang.Rows.RemoveAt(rowIndex);
                txtThanhTien.Text = TinhTienGioHang().ToString(); // Cập nhật lại thành tiền
            }
            else
                return;
        }

        private void btnSuaSP_Click(object sender, EventArgs e)
        {
            
            // 1️⃣ Kiểm tra có dòng được chọn
            if (txtMaHD.Tag == null)
            {
                MessageBox.Show("Hãy chọn sản phẩm cần sửa trong giỏ hàng!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int rowIndex = (int)txtMaHD.Tag;

            // 2️⃣ Kiểm tra chỉ số hợp lệ
            if (rowIndex < 0 || rowIndex >= dtGioHang.Rows.Count)
            {
                MessageBox.Show("Dòng được chọn không hợp lệ!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DataRow row = dtGioHang.Rows[rowIndex];

            try
            {
                // 3️⃣ Lấy dữ liệu nhập từ các control
                string maSP = comMaHang.SelectedValue?.ToString() ?? "";
                string tenSP = txtTenSanPham.Text ?? "";

                decimal donGia = decimal.TryParse(txtDonGia.Text, out decimal dg) ? dg : 0;
                int soLuong = int.TryParse(txtSoLuong.Text, out int sl) ? sl : 0;

                if (soLuong <= 0 || donGia <= 0)
                {
                    MessageBox.Show("Số lượng và đơn giá phải lớn hơn 0!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // 4️⃣ Cập nhật DataRow
                row["MaSP"] = maSP;
                row["TenSP"] = tenSP;
                row["GiaBan"] = donGia;
                row["SoLuong"] = soLuong;
                row["ThanhTien"] = donGia * soLuong;

                // 5️⃣ Xóa tag dòng đã chọn
                txtMaHD.Tag = null;

                // 6️⃣ Cập nhật tổng tiền
                txtThanhTien.Text = TinhTienGioHang().ToString("N0");

                MessageBox.Show("Sửa sản phẩm thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi cập nhật sản phẩm: " + ex.Message, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        
        }

        private void datGioHang_CellClick(object sender, DataGridViewCellEventArgs e)
        {

            if (e.RowIndex >= 0)
            {

                DataGridViewRow row = datGioHang.Rows[e.RowIndex];
                comMaHang.SelectedValue = row.Cells["MaSP"].Value.ToString();
                txtTenSanPham.Text = row.Cells["TenSP"].Value.ToString();
                txtDonGia.Text = row.Cells["GiaBan"].Value.ToString();
                txtSoLuong.Text = row.Cells["SoLuong"].Value.ToString();

                txtMaHD.Tag = e.RowIndex;
            }


        }

        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            if (comTimHoaDon.SelectedValue == null)
            {
                MessageBox.Show("Hãy chọn mã hóa đơn!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string maHD = comTimHoaDon.SelectedValue.ToString();

            try
            {
                string sql = @"
            SELECT CTHD.MaSP, SanPham.TenSP, CTHD.DonGia, 
                   CTHD.SoLuong, CTHD.ThanhTien
            FROM CTHD 
            INNER JOIN SanPham ON CTHD.MaSP = SanPham.MaSP
            WHERE CTHD.MaHD = @MaHD";

                SqlDataAdapter ad = new SqlDataAdapter(sql, kn);
                ad.SelectCommand.Parameters.AddWithValue("@MaHD", maHD);

                DataTable dt = new DataTable();
                ad.Fill(dt);

                // Dùng BindingSource tạm, không phá dtGioHang
                BindingSource bsTemp = new BindingSource();
                bsTemp.DataSource = dt;
                datGioHang.DataSource = bsTemp;

                // Tính tổng tiền
                double tong = dt.AsEnumerable()
                                .Sum(r => r.Field<double?>("ThanhTien") ?? 0);
                txtThanhTien.Text = tong.ToString("N0");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
            }

        }

        private bool ThemHoaDon()
        {
            string sqlHD = @"INSERT INTO [dbo].[HoaDon]
           ([MaHD]
           ,[NgayLap]
           ,[TenNV])
         VALUES
           ('" + txtMaHD.Text + "', '" + datNgayLap.Value + "','" + txtTenNV.Text + "'')";
            SqlCommand cmd = new SqlCommand(sqlHD,kn);
            if (kn.State == ConnectionState.Closed) {
                kn.Open();
            }
            int kq = cmd.ExecuteNonQuery();
            {
                if (kq != 0)
                    return true;
                return false;
                
            }

        }
        private bool ThemCTHD()
        {
            foreach (DataRow monhang in dtGioHang.Rows) {
                string sqlCTHD = @"INSERT INTO [dbo].[CTHD]
           ([MaHD]
           ,[MaSP]
           ,[DonGia]
           ,[SoLuong]
           ,[ThanhTien])
     VALUES
           ('" + txtMaHD.Text + "','" + comMaHang.SelectedValue + "','" + txtDonGia.Text + "','" + txtSoLuong.Text + "','" + txtThanhTien.Text + "')";
                SqlCommand cmd = new SqlCommand(sqlCTHD, kn);
                if (kn.State == ConnectionState.Closed)
                {
                    kn.Open();
                }
                int kq = cmd.ExecuteNonQuery();
                return true;
                
            }
            return false;

        }

        private void btnCapNhatHD_Click(object sender, EventArgs e)
        {
            // Kiểm tra nhập số hoá đơn
            if (txtMaHD.Text == "")
            {
                MessageBox.Show("Hãy nhập vào mã hoá đơn!", "Chú ý",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtMaHD.Focus();
                return;
            }
            // Kiểm tra trùng mã hoá đơn
            else if (KiemTraTrungMaHD())
            {
                MessageBox.Show("Mã hoá đơn bị trùng!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtMaHD.Focus();
                return;
            }
            // Kiểm tra giỏ hàng rỗng
            else if (dtGioHang.Rows.Count == 0)
            {
                MessageBox.Show("Giỏ hàng đang rỗng!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            // Kiểm tra tên nhân viên rỗng
            else if (txtTenNV.Text == "")
            {
                MessageBox.Show("Hãy nhập vào tên nhân viên !", "Chú ý",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtTenNV.Focus();
                return;
            }
            if (ThemHoaDon())
            {
                if (ThemCTHD())
                {
                    MessageBox.Show("Cập nhật hoá đơn thành công!", "Thông báo");
                }
                else
                {
                    MessageBox.Show("lỗi không thể cập nhật!", "Thông báo");
                }
            }
        }

        private void datGioHang_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {

                DataGridViewRow row = datGioHang.Rows[e.RowIndex];
                comMaHang.SelectedValue = row.Cells["MaSP"].Value.ToString();
                txtTenSanPham.Text = row.Cells["TenSP"].Value.ToString();
                txtDonGia.Text = row.Cells["GiaBan"].Value.ToString();
                txtSoLuong.Text = row.Cells["SoLuong"].Value.ToString();

                txtMaHD.Tag = e.RowIndex;
            }
        }

        
    }

}

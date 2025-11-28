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

namespace QLSP
{
    public partial class frmQLSP : Form
    {
        public frmQLSP()
        {
            InitializeComponent();
        }

        DataSet ds = new DataSet("dsQLBB");
        SqlDataAdapter daDonViTinh;
        SqlDataAdapter daSanPham;
        private void frmQLSP_Load(object sender, EventArgs e)
        {

            //dữ liệu combobox
            SqlConnection conn = new SqlConnection();
            conn.ConnectionString = @"Data Source=LAPTOP-JLG8762D\MSSQLSERVER02;Initial Catalog=qlbanhang;Integrated Security=True";
            String sQueryDonViTinh = @"select * from SanPham";
            daDonViTinh = new SqlDataAdapter(sQueryDonViTinh, conn);
            daDonViTinh.Fill(ds, "tblDonViTinh");
            cboDVT.DataSource = ds.Tables["tblDonViTinh"];
            cboDVT.ValueMember = "DonViTinh";
            cboDVT.SelectedIndex = -1;
            //Du lieu Datagrid
            String sQuerySanPham = @"select MaSP, TenSP, GiaNhap, DonGia, SoLuong, DonViTinh, HanSuDung from SanPham";
            daSanPham = new SqlDataAdapter(sQuerySanPham, conn);
            daSanPham.Fill(ds, "tblDSSanPham");
            dgvQLSP.DataSource = ds.Tables["tblDSSanPham"];

            dgvQLSP.Columns["MaSP"].HeaderText = "Mã SP";
            dgvQLSP.Columns["MaSP"].Width = 60;
            dgvQLSP.Columns["TenSP"].HeaderText = "Tên SP";
            dgvQLSP.Columns["TenSP"].Width = 150;
            dgvQLSP.Columns["DonGia"].HeaderText = "Giá bán";
            dgvQLSP.Columns["DonGia"].Width = 60;
            dgvQLSP.Columns["GiaNhap"].HeaderText = "Giá nhập";
            dgvQLSP.Columns["GiaNhap"].Width = 80;
            dgvQLSP.Columns["DonViTinh"].HeaderText = "Đơn vị tính";
            dgvQLSP.Columns["DonViTinh"].Width = 100;
            dgvQLSP.Columns["SoLuong"].HeaderText = "Số Lượng";
            dgvQLSP.Columns["SoLuong"].Width = 100;
            dgvQLSP.Columns["HanSuDung"].HeaderText = "HSD";
            dgvQLSP.Columns["HanSuDung"].Width = 100;



            ///Comand them san pham
            string sThemSP = @"insert into SanP values (@MaSP, @TenSP, @DonGia, @GiaNhap, @DonViTinh, @SoLuong, @HSD)";
            SqlCommand cmThemSP = new SqlCommand(sThemSP, conn);
            cmThemSP.Parameters.Add("@MaSP", SqlDbType.NVarChar, 5, "MaSP");
            cmThemSP.Parameters.Add("@TenSP", SqlDbType.NVarChar, 50, "TenSP");
            cmThemSP.Parameters.Add("@MaLoai", SqlDbType.NVarChar, 10, "MaLoai");
            cmThemSP.Parameters.Add("@DonGia", SqlDbType.Float, 20, "DonGia");
            cmThemSP.Parameters.Add("@GiaNhap", SqlDbType.Float, 20, "GiaNhap");
            cmThemSP.Parameters.Add("@DonViTinh", SqlDbType.NVarChar, 7, "DonViTinh");
            cmThemSP.Parameters.Add("@SoLuong", SqlDbType.Int, 5, "SoLuong");
            cmThemSP.Parameters.Add("@HanSuDung", SqlDbType.NVarChar, 20, "HSD");
            daSanPham.InsertCommand = cmThemSP;

            //Xoa san pham
            string sXoaSP = @"DELETE FROM SanPham WHERE MaSP = @MaSP";
            SqlCommand cmXoaSP = new SqlCommand(sXoaSP, conn);

            cmXoaSP.Parameters.Add("@MaSP", SqlDbType.NVarChar, 5, "MaSP");
            daSanPham.DeleteCommand = cmXoaSP;

            //SỬA sản phẩm
            string sSuaSP = @"UPDATE SanPham 
                  SET TenSP = @TenSP, DonGia = @DonGia, GiaNhap = @GiaNhap, DonViTinh = @DonViTinh, SoLuong = @SoLuong, HanSuDung = @HanSuDung
                  WHERE MaSP = @MaSP";

            SqlCommand cmSuaSP = new SqlCommand(sSuaSP, conn);

            // Thêm các tham số cần thiết
            cmSuaSP.Parameters.Add("@MaSP", SqlDbType.NVarChar, 5, "MaSP");
            cmSuaSP.Parameters.Add("@TenSP", SqlDbType.NVarChar, 50, "TenSP");
            cmSuaSP.Parameters.Add("@DonGia", SqlDbType.Float, 20, "DonGia");
            cmSuaSP.Parameters.Add("@GiaNhap", SqlDbType.Float, 20, "GiaNhap");
            cmSuaSP.Parameters.Add("@DonViTinh", SqlDbType.NVarChar, 7, "DonViTinh");
            cmSuaSP.Parameters.Add("@SoLuong", SqlDbType.Int, 5, "SoLuong");
            cmSuaSP.Parameters.Add("@HanSuDung", SqlDbType.NVarChar, 20, "HanSuDung"); // Hoặc kiểu dữ liệu phù hợp

            daSanPham.UpdateCommand = cmSuaSP;
        }

        

        private void dgvQLSP_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            DataGridViewRow dr = dgvQLSP.SelectedRows[0];
            txtMaSanPham.Text = dr.Cells["MaSP"].Value.ToString();
            txtTenSanPham.Text = dr.Cells["TenSP"].Value.ToString();
            txtGíaBan.Text = dr.Cells["DonGia"].Value.ToString();
            txtGiaNhap.Text = dr.Cells["GiaNhap"].Value.ToString();
            txtMaSanPham.Text = dr.Cells["MaSP"].Value.ToString();
            txtSoLuong.Text = dr.Cells["SoLuong"].Value.ToString();
            txtHSD.Text = dr.Cells["HanSuDung"].Value.ToString();
            cboDVT.SelectedValue = dr.Cells["DonViTinh"].Value.ToString();

        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            if ((txtMaSanPham.Text == "") || (txtTenSanPham.Text == "") || txtGíaBan.Text == "" || txtGiaNhap.Text == "" || txtSoLuong.Text == "" || txtHSD.Text == "" || cboDVT.SelectedIndex == -1)
            {
                MessageBox.Show("Hãy nhập đủ thông tin!", "Thông báo");
            }
            else
            {
                DataRow row = ds.Tables["tblDSSanPham"].NewRow();
                row["MaSP"] = txtMaSanPham.Text;
                row["TenSP"] = txtTenSanPham.Text;
                row["DonGia"] = txtGíaBan.Text;
                row["GiaNhap"] = txtGiaNhap.Text;
                row["SoLuong"] = txtSoLuong.Text;
                row["HanSuDung"] = txtHSD.Text;
                row["DonViTinh"] = cboDVT.Text;
                ds.Tables["tblDSSanPham"].Rows.Add(row);

            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (dgvQLSP.SelectedRows.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn một dòng để xóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return; // Dừng nếu chưa chọn dòng nào
            }

            DialogResult dr = MessageBox.Show("Bạn có muốn xóa sản phẩm này không?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (dr == DialogResult.Yes)
            {
                try
                {
                    // Lấy chỉ mục của dòng được chọn đầu tiên
                    int rowIndex = dgvQLSP.SelectedRows[0].Index;

                    // Lấy đối tượng DataRow tương ứng trong DataSet
                    ds.Tables["tblDSSanPham"].Rows[rowIndex].Delete();

                    // Cập nhật thay đổi trở lại Database
                    daSanPham.Update(ds, "tblDSSanPham");

                    MessageBox.Show("Xóa sản phẩm thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ClearChiTietSanPham();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Xóa thất bại: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }

            }
        }

        //xóa khoảng trắng
        private void ClearChiTietSanPham()
        {
            // Xóa trắng các TextBox
            txtMaSanPham.Text = string.Empty;
            txtTenSanPham.Text = string.Empty;
            txtGíaBan.Text = string.Empty;
            txtGiaNhap.Text = string.Empty;
            txtSoLuong.Text = string.Empty;
            txtHSD.Text = string.Empty;
            cboDVT.SelectedIndex = -1;

            // Đặt focus về ô đầu tiên 
            txtMaSanPham.Focus();
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (dgvQLSP.SelectedRows.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn một dòng để sửa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Kiểm tra các trường thông tin không được để trống (Thêm kiểm tra cho cboDVT.Text nếu cần)
            if (string.IsNullOrWhiteSpace(txtMaSanPham.Text) || string.IsNullOrWhiteSpace(txtTenSanPham.Text) ||
                string.IsNullOrWhiteSpace(txtGíaBan.Text) || string.IsNullOrWhiteSpace(txtGiaNhap.Text) ||
                string.IsNullOrWhiteSpace(txtSoLuong.Text) || string.IsNullOrWhiteSpace(txtHSD.Text) ||
                cboDVT.SelectedIndex == -1)
            {
                MessageBox.Show("Hãy nhập đủ thông tin để cập nhật!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                // Lấy DataRow cần sửa 
                int rowIndex = dgvQLSP.SelectedRows[0].Index;
                DataRow row = ds.Tables["tblDSSanPham"].Rows[rowIndex];

                //Cập nhật dữ liệu vào DataRow từ các controls
                row["TenSP"] = txtTenSanPham.Text;
                row["DonGia"] = txtGíaBan.Text;
                row["GiaNhap"] = txtGiaNhap.Text;
                row["SoLuong"] = txtSoLuong.Text;
                row["HanSuDung"] = txtHSD.Text;
                row["DonViTinh"] = cboDVT.Text;
                //Cập nhật thay đổi trở lại Database
                daSanPham.Update(ds, "tblDSSanPham");

                MessageBox.Show("Đã sửa sản phẩm thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // 4. Xóa trắng chi tiết sản phẩm sau khi sửa xong
                ClearChiTietSanPham();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Cập nhật thất bại: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void txtTimKiem_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                string maSPCanTim = txtTimKiem.Text.Trim();

                // Tạo DataView từ bảng sản phẩm trong DataSet
                DataView dv = new DataView(ds.Tables["tblDSSanPham"]);

                // Thiết lập bộ lọc (RowFilter) - Tìm chính xác
                dv.RowFilter = string.Format("MaSP = '{0}'", maSPCanTim);

                // 2. Gán DataView đã lọc cho DataGridView
                dgvQLSP.DataSource = dv;

                // 3. Kiểm tra kết quả và thông báo
                if (dv.Count == 0)
                {
                    MessageBox.Show($"Không tìm thấy sản phẩm với Mã SP: {maSPCanTim}", "Thông báo",MessageBoxButtons.OK, MessageBoxIcon.Information);
                    dgvQLSP.DataSource = ds.Tables["tblDSSanPham"];
                    txtTimKiem.Text = string.Empty;

                    ClearChiTietSanPham();
                }
                else // Tìm thấy sản phẩm
                {
                    // Tự động chọn dòng đầu tiên của kết quả tìm kiếm
                    if (dgvQLSP.Rows.Count > 0)
                    {
                        dgvQLSP.ClearSelection();
                        dgvQLSP.Rows[0].Selected = true;

                        // ⭐ Bổ sung: Tự động hiển thị chi tiết sản phẩm lên các ô nhập liệu ⭐
                        HienThiChiTietSanPham(dgvQLSP.Rows[0].Cells);
                    }
                }

                // Ngăn chặn tiếng "bíp" mặc định khi nhấn Enter
                e.SuppressKeyPress = true;
            }
        }

        
        private void HienThiChiTietSanPham(DataGridViewCellCollection cells)
        {
          
            txtMaSanPham.Text = cells[0].Value.ToString();
            txtTenSanPham.Text = cells[1].Value.ToString();
            txtGiaNhap.Text = cells[2].Value.ToString();
            txtGíaBan.Text = cells[3].Value.ToString();
            txtSoLuong.Text = cells[4].Value.ToString();
            cboDVT.Text = cells[5].Value.ToString();
            txtHSD.Text = cells[6].Value.ToString();
           
        }

        private void txtSoLuong_KeyPress(object sender, KeyPressEventArgs e)
        {
            if(char.IsDigit(e.KeyChar)||(char.IsControl(e.KeyChar)))
            {
                e.Handled = false;
            }
            else
            {
                e.Handled = true;
            }

        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            DialogResult kq = MessageBox.Show("Bạn có muốn thoát không?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if(kq == DialogResult.Yes)
            {
                Application.Exit();
            }    
                
        }
    }

}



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
using QuanLyCuaHang.Class;

namespace QuanLyCuaHang
{
    public partial class frmHangHoa : Form
    {
        DataTable tblH;
        public frmHangHoa()
        {
            InitializeComponent();
        }

        private void frmHangHoa_Load(object sender, EventArgs e)
        {
            txtMaHang.Enabled = false;
            btnLuu.Enabled = false;
            LoadDataGridView();
            ResetValues();
        }
        private void ResetValues()
        {
            txtMaHang.Text = "";
            txtTenHang.Text = "";
            txtSoLuong.Text = "0";
            txtGiaNhap.Text = "0";
            txtGiaBan.Text = "0";
            /*txtSoLuong.Enabled = true;
            txtGiaNhap.Enabled = true;
            txtGiaBan.Enabled = true;*/
        }
        private void LoadDataGridView()
        {
            string sql;
            sql = "SELECT * from HangHoa";
            tblH = Functions.GetDataToTable(sql);
            dgvHangHoa.DataSource = tblH;
            dgvHangHoa.Columns[0].HeaderText = "Mã hàng";
            dgvHangHoa.Columns[1].HeaderText = "Tên hàng";
            dgvHangHoa.Columns[2].HeaderText = "Số lượng";
            dgvHangHoa.Columns[3].HeaderText = "Giá nhập";
            dgvHangHoa.Columns[4].HeaderText = "Giá bán";
            dgvHangHoa.Columns[0].Width = 100;
            dgvHangHoa.Columns[1].Width = 250;
            dgvHangHoa.Columns[2].Width = 300;
            dgvHangHoa.Columns[3].Width = 300;
            dgvHangHoa.Columns[4].Width = 300;
            dgvHangHoa.AllowUserToAddRows = false;
            dgvHangHoa.EditMode = DataGridViewEditMode.EditProgrammatically;
        }
        // Hàm kiểm tra và đọc các giá trị số từ các TextBox, trả về false nếu có lỗi
        private bool TryReadHangHoaNumbers(out decimal soLuong, out decimal giaNhap, out decimal giaBan)
        {
            
            giaNhap = 0m;
            giaBan = 0m;

            if (!InputValidator.TryParseNonNegativeDecimal(txtSoLuong.Text, out soLuong))
            {
                MessageBox.Show("Số lượng phải là số không âm.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtSoLuong.Focus();
                return false;
            }
            if (!InputValidator.TryParseNonNegativeDecimal(txtGiaNhap.Text, out giaNhap))
            {
                MessageBox.Show("Giá nhập phải là số không âm.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtGiaNhap.Focus();
                return false;
            }
            if (!InputValidator.TryParseNonNegativeDecimal(txtGiaBan.Text, out giaBan))
            {
                MessageBox.Show("Giá bán phải là số không âm.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtGiaBan.Focus();
                return false;
            }
            return true;
        }
        
        private void btnDong_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        private void dgvHangHoa_Click(object sender, EventArgs e)
        {
            if (btnThem.Enabled == false)
            {
                MessageBox.Show("Đang ở chế độ thêm mới!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtMaHang.Focus();
                return;
            }
            if (tblH.Rows.Count == 0)
            {
                MessageBox.Show("Không có dữ liệu!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            txtMaHang.Text = dgvHangHoa.CurrentRow.Cells["MaHang"].Value.ToString();
            txtTenHang.Text = dgvHangHoa.CurrentRow.Cells["TenHang"].Value.ToString();
            txtSoLuong.Text = dgvHangHoa.CurrentRow.Cells["SoLuong"].Value.ToString();
            txtGiaNhap.Text = dgvHangHoa.CurrentRow.Cells["GiaNhap"].Value.ToString();
            txtGiaBan.Text = dgvHangHoa.CurrentRow.Cells["GiaBan"].Value.ToString();
            btnSua.Enabled = true;
            btnXoa.Enabled = true;
        }
        private void btnThem_Click(object sender, EventArgs e)
        {
            btnSua.Enabled = false;
            btnXoa.Enabled = false;
            btnLuu.Enabled = true;
            btnThem.Enabled = false;
            ResetValues();
            txtMaHang.Enabled = true;
            txtMaHang.Focus();
            txtSoLuong.Enabled = true;
            txtGiaNhap.Enabled = true;
            txtGiaBan.Enabled = true;
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            string maHang = txtMaHang.Text.Trim();
            string tenHang = txtTenHang.Text.Trim();
            if (maHang.Length == 0)
            {
                MessageBox.Show("Bạn phải nhập mã hàng.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtMaHang.Focus();
                return;
            }
            if (tenHang.Length == 0)
            {
                MessageBox.Show("Bạn phải nhập tên hàng.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtTenHang.Focus();
                return;
            }

            decimal soLuong, giaNhap, giaBan;
            if (!TryReadHangHoaNumbers(out soLuong, out giaNhap, out giaBan))
                return;

            if (Functions.CheckKey("SELECT 1 FROM HangHoa WHERE MaHang = @MaHang", new[] { new SqlParameter("@MaHang", maHang) }))
            {
                MessageBox.Show("Mã hàng này đã tồn tại, bạn phải chọn mã hàng khác.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtMaHang.Focus();
                return;
            }

            Functions.RunSQL(
                @"INSERT INTO HangHoa(MaHang, TenHang, SoLuong, GiaNhap, GiaBan)
          VALUES (@MaHang, @TenHang, @SoLuong, @GiaNhap, @GiaBan)",
                new[]
                {
            new SqlParameter("@MaHang", maHang),
            new SqlParameter("@TenHang", tenHang),
            new SqlParameter("@SoLuong", soLuong),
            new SqlParameter("@GiaNhap", giaNhap),
            new SqlParameter("@GiaBan", giaBan)
                });

            LoadDataGridView();
            ResetValues();
            btnXoa.Enabled = true;
            btnThem.Enabled = true;
            btnSua.Enabled = true;
            btnLuu.Enabled = false;
            txtMaHang.Enabled = false;
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (tblH.Rows.Count == 0)
            {
                MessageBox.Show("Không còn dữ liệu.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            string maHang = txtMaHang.Text.Trim();
            if (maHang.Length == 0)
            {
                MessageBox.Show("Bạn chưa chọn bản ghi nào.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtMaHang.Focus();
                return;
            }
            string tenHang = txtTenHang.Text.Trim();
            if (tenHang.Length == 0)
            {
                MessageBox.Show("Bạn phải nhập tên hàng.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtTenHang.Focus();
                return;
            }

            decimal soLuong, giaNhap, giaBan;
            if (!TryReadHangHoaNumbers(out soLuong, out giaNhap, out giaBan))
                return;

            Functions.RunSQL(
                @"UPDATE HangHoa
          SET TenHang = @TenHang, SoLuong = @SoLuong, GiaNhap = @GiaNhap, GiaBan = @GiaBan
          WHERE MaHang = @MaHang",
                new[]
                {
            new SqlParameter("@TenHang", tenHang),
            new SqlParameter("@SoLuong", soLuong),
            new SqlParameter("@GiaNhap", giaNhap),
            new SqlParameter("@GiaBan", giaBan),
            new SqlParameter("@MaHang", maHang)
                });

            LoadDataGridView();
            ResetValues();
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (tblH.Rows.Count == 0)
            {
                MessageBox.Show("Không còn dữ liệu!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            string maHang = txtMaHang.Text.Trim();
            if (maHang.Length == 0)
            {
                MessageBox.Show("Bạn chưa chọn bản ghi nào.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (MessageBox.Show("Bạn có muốn xoá bản ghi này không?", "Thông báo", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            try
            {
                Functions.RunSQL("DELETE FROM HangHoa WHERE MaHang = @MaHang", new[] { new SqlParameter("@MaHang", maHang) });
                LoadDataGridView();
                ResetValues();
            }
            catch (SqlException ex)
            {
                if (Functions.IsForeignKeyViolation(ex))
                    MessageBox.Show("Không thể xóa hàng hóa đã phát sinh trong hóa đơn.", "Không thể xóa", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                else
                    MessageBox.Show("Lỗi cơ sở dữ liệu: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgvHangHoa_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}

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
    public partial class frmKhachHang : Form
    {
        DataTable tblKH;
        public frmKhachHang()
        {
            InitializeComponent();
        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void frmKhachHang_Load(object sender, EventArgs e)
        {
            txtMaKH.Enabled = false;
            btnLuu.Enabled = false;
            LoadDataGridView();
        }
        private void LoadDataGridView()
        {
            string sql;
            sql = "SELECT * from KhachHang";
            tblKH = Functions.GetDataToTable(sql); //Lấy dữ liệu từ bảng
            dgvKhachHang.DataSource = tblKH; //Hiển thị vào dataGridView
            dgvKhachHang.Columns[0].HeaderText = "Mã khách";
            dgvKhachHang.Columns[1].HeaderText = "Tên khách";
            dgvKhachHang.Columns[2].HeaderText = "Địa chỉ";
            dgvKhachHang.Columns[3].HeaderText = "Điện thoại";
            dgvKhachHang.Columns[0].Width = 200;
            dgvKhachHang.Columns[1].Width = 300;
            dgvKhachHang.Columns[2].Width = 350;
            dgvKhachHang.Columns[3].Width = 250;
            dgvKhachHang.AllowUserToAddRows = false;
            dgvKhachHang.EditMode = DataGridViewEditMode.EditProgrammatically;
        }
        private void btnDong_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void dgvKhachHang_Click(object sender, EventArgs e)
        {
            if (btnThem.Enabled == false)
            {
                MessageBox.Show("Đang ở chế độ thêm mới!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtMaKH.Focus();
                return;
            }
            if (tblKH.Rows.Count == 0)
            {
                MessageBox.Show("Không có dữ liệu!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            txtMaKH.Text = dgvKhachHang.CurrentRow.Cells["MaKhachHang"].Value.ToString();
            txtTenKH.Text = dgvKhachHang.CurrentRow.Cells["TenKhachHang"].Value.ToString();
            txtDiaChi.Text = dgvKhachHang.CurrentRow.Cells["DiaChi"].Value.ToString();
            txtDienThoaiKH.Text = dgvKhachHang.CurrentRow.Cells["DienThoai"].Value.ToString();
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
            txtMaKH.Enabled = true;
            txtMaKH.Focus();
        }
        private void ResetValues()
        {
            txtMaKH.Text = "";
            txtTenKH.Text = "";
            txtDiaChi.Text = "";
            txtDienThoaiKH.Text = "";
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            string maKH = txtMaKH.Text.Trim();
            string tenKH = txtTenKH.Text.Trim();
            string diaChi = txtDiaChi.Text.Trim();
            string dienThoai = txtDienThoaiKH.Text.Trim();

            if (maKH.Length == 0 || maKH.Length > 10)
            {
                MessageBox.Show("Mã khách hàng không được để trống và tối đa 10 ký tự.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtMaKH.Focus();
                return;
            }
            if (tenKH.Length == 0)
            {
                MessageBox.Show("Bạn phải nhập tên khách.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtTenKH.Focus();
                return;
            }
            if (diaChi.Length == 0)
            {
                MessageBox.Show("Bạn phải nhập địa chỉ.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtDiaChi.Focus();
                return;
            }
            if (!InputValidator.HasPhoneDigits(dienThoai))
            {
                MessageBox.Show("Bạn phải nhập điện thoại.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtDienThoaiKH.Focus();
                return;
            }

            if (Functions.CheckKey("SELECT 1 FROM KhachHang WHERE MaKhachHang = @MaKH", new[] { new SqlParameter("@MaKH", maKH) }))
            {
                MessageBox.Show("Mã khách này đã tồn tại.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtMaKH.Focus();
                return;
            }

            Functions.RunSQL(
                @"INSERT INTO KhachHang(MaKhachHang, TenKhachHang, DiaChi, DienThoai)
          VALUES (@MaKH, @TenKH, @DiaChi, @DienThoai)",
                new[]
                {
            new SqlParameter("@MaKH", maKH),
            new SqlParameter("@TenKH", tenKH),
            new SqlParameter("@DiaChi", diaChi),
            new SqlParameter("@DienThoai", dienThoai)
                });

            LoadDataGridView();
            ResetValues();
            btnXoa.Enabled = true;
            btnThem.Enabled = true;
            btnSua.Enabled = true;
            btnLuu.Enabled = false;
            txtMaKH.Enabled = false;
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (tblKH.Rows.Count == 0)
            {
                MessageBox.Show("Không còn dữ liệu.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            string maKH = txtMaKH.Text.Trim();
            if (maKH.Length == 0)
            {
                MessageBox.Show("Bạn phải chọn bản ghi cần sửa.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            string tenKH = txtTenKH.Text.Trim();
            string diaChi = txtDiaChi.Text.Trim();
            string dienThoai = txtDienThoaiKH.Text.Trim();

            if (tenKH.Length == 0)
            {
                MessageBox.Show("Bạn phải nhập tên khách.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtTenKH.Focus();
                return;
            }
            if (diaChi.Length == 0)
            {
                MessageBox.Show("Bạn phải nhập địa chỉ.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtDiaChi.Focus();
                return;
            }
            if (!InputValidator.HasPhoneDigits(dienThoai))
            {
                MessageBox.Show("Bạn phải nhập điện thoại.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtDienThoaiKH.Focus();
                return;
            }

            Functions.RunSQL(
                @"UPDATE KhachHang
          SET TenKhachHang = @TenKH, DiaChi = @DiaChi, DienThoai = @DienThoai
          WHERE MaKhachHang = @MaKH",
                new[]
                {
            new SqlParameter("@TenKH", tenKH),
            new SqlParameter("@DiaChi", diaChi),
            new SqlParameter("@DienThoai", dienThoai),
            new SqlParameter("@MaKH", maKH)
                });

            LoadDataGridView();
            ResetValues();
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (tblKH.Rows.Count == 0)
            {
                MessageBox.Show("Không còn dữ liệu.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            string maKH = txtMaKH.Text.Trim();
            if (maKH.Length == 0)
            {
                MessageBox.Show("Bạn chưa chọn bản ghi nào.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (MessageBox.Show("Bạn có muốn xoá bản ghi này không?", "Thông báo", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            try
            {
                Functions.RunSQL("DELETE FROM KhachHang WHERE MaKhachHang = @MaKH", new[] { new SqlParameter("@MaKH", maKH) });
                LoadDataGridView();
                ResetValues();
            }
            catch (SqlException ex)
            {
                if (Functions.IsForeignKeyViolation(ex))
                    MessageBox.Show("Không thể xóa khách hàng đã có hóa đơn.", "Không thể xóa", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                else
                    MessageBox.Show("Lỗi cơ sở dữ liệu: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}

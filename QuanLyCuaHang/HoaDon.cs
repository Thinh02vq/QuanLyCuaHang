using QuanLyCuaHang.Class;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using COMExcel = Microsoft.Office.Interop.Excel;
namespace QuanLyCuaHang
{
    public partial class frmHoaDon : Form
    {
        DataTable tblHDB;
        public frmHoaDon()
        {
            InitializeComponent();
        }

        private void frmHoaDon_Load(object sender, EventArgs e)
        {
            btnThem.Enabled = true;
            btnLuu.Enabled = false;
            btnXoa.Enabled = false;
            btnInHoaDon.Enabled = false;
            txtMaHD.ReadOnly = true;
            txtTenNV.ReadOnly = true;
            txtTenKH.ReadOnly = true;
            txtDiaChi.ReadOnly = true;
            txtDienThoaiKH.ReadOnly = true;
            txtTenHang.ReadOnly = true;
            txtDonGia.ReadOnly = true;
            txtThanhTien.ReadOnly = true;
            txtTongTien.ReadOnly = true;
            txtGiamGia.Text = "0";
            txtTongTien.Text = "0";
            Functions.FillCombo("SELECT MaKhachHang, TenKhachHang FROM KhachHang", cboMaKH, "MaKhachHang", "MaKhachHang");
            cboMaKH.SelectedIndex = -1;
            Functions.FillCombo("SELECT MaNhanVien, TenNhanVien FROM NhanVien", cboMaNV, "MaNhanVien", "TenNhanVien");
            cboMaNV.SelectedIndex = -1;
            Functions.FillCombo("SELECT MaHang, TenHang FROM HangHoa", cboMaHang, "MaHang", "TenHang");
            cboMaHang.SelectedIndex = -1;
            //Hiển thị thông tin của một hóa đơn được gọi từ form tìm kiếm
            if (txtMaHD.Text != "")
            {
                LoadInfoHoaDon();
                btnXoa.Enabled = true;
                btnInHoaDon.Enabled = true;
            }
            LoadDataGridView();
        }
        private void LoadDataGridView()
        {
            string sql = @"SELECT a.MaHang, b.TenHang, a.SoLuong, a.DonGia, a.GiamGia, a.ThanhTien
                   FROM ChiTietHD AS a
                   INNER JOIN HangHoa AS b ON a.MaHang = b.MaHang
                   WHERE a.MaHoaDon = @MaHD";
            SqlParameter[] p = { new SqlParameter("@MaHD", txtMaHD.Text.Trim()) };
            tblHDB = Functions.GetDataToTable(sql, p);
            dgvHoaDon.DataSource = tblHDB;
            dgvHoaDon.Columns[0].HeaderText = "Mã hàng";
            dgvHoaDon.Columns[1].HeaderText = "Tên hàng";
            dgvHoaDon.Columns[2].HeaderText = "Số lượng";
            dgvHoaDon.Columns[3].HeaderText = "Đơn giá";
            dgvHoaDon.Columns[4].HeaderText = "Giảm giá(%)";
            dgvHoaDon.Columns[5].HeaderText = "Thành tiền";
            dgvHoaDon.Columns[0].Width = 100;
            dgvHoaDon.Columns[1].Width = 300;
            dgvHoaDon.Columns[2].Width = 100;
            dgvHoaDon.Columns[3].Width = 250;
            dgvHoaDon.Columns[4].Width = 100;
            dgvHoaDon.Columns[5].Width = 250;
            dgvHoaDon.AllowUserToAddRows = false;
            dgvHoaDon.EditMode = DataGridViewEditMode.EditProgrammatically;
        }
        private void LoadInfoHoaDon()
        {
            string sql = @"SELECT NgayBan, MaNhanVien, MaKhachHang, TongTien
                   FROM HoaDon
                   WHERE MaHoaDon = @MaHD";
            SqlParameter[] p = { new SqlParameter("@MaHD", txtMaHD.Text.Trim()) };
            DataTable dt = Functions.GetDataToTable(sql, p);
            if (dt.Rows.Count == 0)
                return;

            DataRow row = dt.Rows[0];
            if (row["NgayBan"] != DBNull.Value)
                dateTimePickerNgayBan.Value = Convert.ToDateTime(row["NgayBan"]);
            if (row["MaNhanVien"] != DBNull.Value)
                cboMaNV.SelectedValue = row["MaNhanVien"].ToString();
            if (row["MaKhachHang"] != DBNull.Value)
                cboMaKH.SelectedValue = row["MaKhachHang"].ToString();
            txtTongTien.Text = row["TongTien"] != DBNull.Value ? row["TongTien"].ToString() : "0";
        }
        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label7_Click(object sender, EventArgs e)
        {

        }

        private void label8_Click(object sender, EventArgs e)
        {

        }

        private void label9_Click(object sender, EventArgs e)
        {

        }

        private void label10_Click(object sender, EventArgs e)
        {

        }

        private void btnDong_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            btnXoa.Enabled = false;
            btnLuu.Enabled = true;
            btnInHoaDon.Enabled = false;
            btnThem.Enabled = false;
            ResetValues();
            txtMaHD.Text = Functions.CreateKey("HDB");
            LoadDataGridView();
        }
        private void ResetValues()
        {
            txtMaHD.Text = "";
            dateTimePickerNgayBan.Value = DateTime.Now;
            cboMaNV.Text = "";
            cboMaKH.Text = "";
            txtTongTien.Text = "0";
            cboMaHang.Text = "";
            txtSoLuong.Text = "";
            txtGiamGia.Text = "0";
            txtThanhTien.Text = "0";
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            string maHD = txtMaHD.Text.Trim();
            if (maHD.Length == 0)
            {
                MessageBox.Show("Bạn phải bấm Thêm hoặc chọn một hóa đơn trước khi lưu.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (cboMaNV.SelectedValue == null || cboMaNV.SelectedValue is DataRowView)
            {
                MessageBox.Show("Bạn phải chọn nhân viên.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                cboMaNV.Focus();
                return;
            }
            if (cboMaKH.SelectedValue == null || cboMaKH.SelectedValue is DataRowView)
            {
                MessageBox.Show("Bạn phải chọn khách hàng.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                cboMaKH.Focus();
                return;
            }
            if (cboMaHang.SelectedValue == null || cboMaHang.SelectedValue is DataRowView)
            {
                MessageBox.Show("Bạn phải chọn mã hàng.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                cboMaHang.Focus();
                return;
            }

            decimal soLuong;
            if (!InputValidator.TryParsePositiveDecimal(txtSoLuong.Text, out soLuong))
            {
                MessageBox.Show("Số lượng phải là số lớn hơn 0.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtSoLuong.Focus();
                return;
            }

            decimal giamGia;
            if (!InputValidator.TryParseDiscountPercent(txtGiamGia.Text, out giamGia))
            {
                MessageBox.Show("Giảm giá phải là số trong khoảng 0 - 100%.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtGiamGia.Focus();
                return;
            }

            string maNV = cboMaNV.SelectedValue.ToString();
            string maKH = cboMaKH.SelectedValue.ToString();
            string maHang = cboMaHang.SelectedValue.ToString();
            DateTime ngayBan = dateTimePickerNgayBan.Value;
            decimal tongMoi = 0m;

            try
            {
                Functions.RunInTransaction((conn, tran) =>
                {
                    object existsObj = Functions.ExecuteScalar(
                        "SELECT COUNT(1) FROM HoaDon WHERE MaHoaDon = @MaHD",
                        conn, tran,
                        new SqlParameter("@MaHD", maHD));

                    if (Convert.ToInt32(existsObj) == 0)
                    {
                        decimal tongBanDau = 0m;
                        Functions.ExecuteNonQuery(
                            @"INSERT INTO HoaDon(MaHoaDon, NgayBan, MaNhanVien, MaKhachHang, TongTien)
                      VALUES (@MaHD, @NgayBan, @MaNV, @MaKH, @TongTien)",
                            conn, tran,
                            new SqlParameter("@MaHD", maHD),
                            new SqlParameter("@NgayBan", ngayBan),
                            new SqlParameter("@MaNV", maNV),
                            new SqlParameter("@MaKH", maKH),
                            new SqlParameter("@TongTien", tongBanDau));
                    }

                    object dupObj = Functions.ExecuteScalar(
                        "SELECT COUNT(1) FROM ChiTietHD WHERE MaHoaDon = @MaHD AND MaHang = @MaHang",
                        conn, tran,
                        new SqlParameter("@MaHD", maHD),
                        new SqlParameter("@MaHang", maHang));

                    if (Convert.ToInt32(dupObj) > 0)
                        throw new InvalidOperationException("Mã hàng này đã có trong hóa đơn, bạn phải chọn mã khác.");

                    DataTable dtHang = Functions.GetDataToTable(
                        "SELECT SoLuong, GiaBan FROM HangHoa WITH (UPDLOCK, ROWLOCK) WHERE MaHang = @MaHang",
                        conn, tran,
                        new SqlParameter("@MaHang", maHang));

                    if (dtHang.Rows.Count == 0)
                        throw new InvalidOperationException("Không tìm thấy mặt hàng trong kho.");

                    decimal tonKho = dtHang.Rows[0]["SoLuong"] != DBNull.Value ? Convert.ToDecimal(dtHang.Rows[0]["SoLuong"]) : 0m;
                    decimal donGiaDb = dtHang.Rows[0]["GiaBan"] != DBNull.Value ? Convert.ToDecimal(dtHang.Rows[0]["GiaBan"]) : 0m;

                    decimal slCon = InvoiceCalculator.CalculateRemainingStock(tonKho, soLuong);
                    decimal thanhTien = InvoiceCalculator.CalculateLineTotal(soLuong, donGiaDb, giamGia);

                    Functions.ExecuteNonQuery(
                        @"INSERT INTO ChiTietHD(MaHoaDon, MaHang, SoLuong, DonGia, GiamGia, ThanhTien)
                  VALUES (@MaHD, @MaHang, @SoLuong, @DonGia, @GiamGia, @ThanhTien)",
                        conn, tran,
                        new SqlParameter("@MaHD", maHD),
                        new SqlParameter("@MaHang", maHang),
                        new SqlParameter("@SoLuong", soLuong),
                        new SqlParameter("@DonGia", donGiaDb),
                        new SqlParameter("@GiamGia", giamGia),
                        new SqlParameter("@ThanhTien", thanhTien));

                    int updated = Functions.ExecuteNonQuery(
                        "UPDATE HangHoa SET SoLuong = @SLCon WHERE MaHang = @MaHang AND SoLuong >= @SoLuong",
                        conn, tran,
                        new SqlParameter("@SLCon", slCon),
                        new SqlParameter("@MaHang", maHang),
                        new SqlParameter("@SoLuong", soLuong));

                    if (updated == 0)
                        throw new InvalidOperationException("Cập nhật tồn kho thất bại do số lượng không đủ.");

                    object tongObj = Functions.ExecuteScalar(
                        @"UPDATE HoaDon
                  SET TongTien = ISNULL((SELECT SUM(ThanhTien) FROM ChiTietHD WHERE MaHoaDon = @MaHD), 0)
                  OUTPUT INSERTED.TongTien
                  WHERE MaHoaDon = @MaHD",
                        conn, tran,
                        new SqlParameter("@MaHD", maHD));

                    tongMoi = tongObj != null && tongObj != DBNull.Value ? Convert.ToDecimal(tongObj) : 0m;
                });

                LoadDataGridView();
                txtTongTien.Text = tongMoi.ToString();
                ResetValuesHang();
                btnXoa.Enabled = true;
                btnThem.Enabled = true;
                btnInHoaDon.Enabled = true;
            }
            catch (InvalidOperationException ex)
            {
                MessageBox.Show(ex.Message, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (ArgumentOutOfRangeException ex)
            {
                MessageBox.Show(ex.Message, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi lưu hóa đơn: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void ResetValuesHang()
        {
            cboMaHang.Text = "";
            txtSoLuong.Text = "";
            txtGiamGia.Text = "0";
            txtThanhTien.Text = "0";
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            string maHD = txtMaHD.Text.Trim();
            if (maHD.Length == 0)
            {
                MessageBox.Show("Bạn chưa chọn hóa đơn nào để xóa.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (MessageBox.Show("Bạn có chắc chắn muốn xóa không?", "Thông báo", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            try
            {
                Functions.RunInTransaction((conn, tran) =>
                {
                    DataTable tblHang = Functions.GetDataToTable(
                        "SELECT MaHang, SoLuong FROM ChiTietHD WHERE MaHoaDon = @MaHD",
                        conn, tran,
                        new SqlParameter("@MaHD", maHD));

                    foreach (DataRow row in tblHang.Rows)
                    {
                        string maHang = row["MaHang"].ToString();
                        decimal slXoa = row["SoLuong"] != DBNull.Value ? Convert.ToDecimal(row["SoLuong"]) : 0m;

                        Functions.ExecuteNonQuery(
                            "UPDATE HangHoa SET SoLuong = SoLuong + @SLXoa WHERE MaHang = @MaHang",
                            conn, tran,
                            new SqlParameter("@SLXoa", slXoa),
                            new SqlParameter("@MaHang", maHang));
                    }

                    Functions.ExecuteNonQuery(
                        "DELETE FROM ChiTietHD WHERE MaHoaDon = @MaHD",
                        conn, tran,
                        new SqlParameter("@MaHD", maHD));

                    Functions.ExecuteNonQuery(
                        "DELETE FROM HoaDon WHERE MaHoaDon = @MaHD",
                        conn, tran,
                        new SqlParameter("@MaHD", maHD));
                });

                ResetValues();
                LoadDataGridView();
                btnXoa.Enabled = false;
                btnInHoaDon.Enabled = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi xóa hóa đơn: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void cboMaNV_TextChanged(object sender, EventArgs e)
        {
            // Khi chọn mã nhân viên thì tên nhân viên sẽ hiện ra
            if (string.IsNullOrWhiteSpace(cboMaNV.Text) || cboMaNV.SelectedValue == null || cboMaNV.SelectedValue is DataRowView)
            {
                txtTenNV.Text = "";
                return;
            }
            // Lấy tên nhân viên từ cơ sở dữ liệu dựa trên mã nhân viên được chọn
            txtTenNV.Text = Functions.GetFieldValues(
                "SELECT TenNhanVien FROM NhanVien WHERE MaNhanVien = @MaNV",
                new[] { new SqlParameter("@MaNV", cboMaNV.SelectedValue.ToString()) });
        }

        private void cboMaKH_TextChanged(object sender, EventArgs e)
        {
            // Khi chọn mã khách hàng thì các thông tin về khách hàng hiện ra
            if (string.IsNullOrWhiteSpace(cboMaKH.Text) || cboMaKH.SelectedValue == null || cboMaKH.SelectedValue is DataRowView)
            {
                txtTenKH.Text = "";
                txtDiaChi.Text = "";
                txtDienThoaiKH.Text = "";
                return;
            }
            // Lấy thông tin khách hàng từ cơ sở dữ liệu dựa trên mã khách hàng được chọn
            DataTable dt = Functions.GetDataToTable(
                "SELECT TenKhachHang, DiaChi, DienThoai FROM KhachHang WHERE MaKhachHang = @MaKH",
                new[] { new SqlParameter("@MaKH", cboMaKH.SelectedValue.ToString()) });
            if (dt.Rows.Count == 0) // Nếu không tìm thấy khách hàng, đặt các textbox về rỗng
            {
                txtTenKH.Text = "";
                txtDiaChi.Text = "";
                txtDienThoaiKH.Text = "";
                return;
            }
            txtTenKH.Text = dt.Rows[0]["TenKhachHang"].ToString();
            txtDiaChi.Text = dt.Rows[0]["DiaChi"].ToString();
            txtDienThoaiKH.Text = dt.Rows[0]["DienThoai"].ToString();
        }

        private void cboMaHang_TextChanged(object sender, EventArgs e)
        {
            // Khi chọn mã hàng thì các thông tin về hàng hóa hiện ra
            if (string.IsNullOrWhiteSpace(cboMaHang.Text) || cboMaHang.SelectedValue == null || cboMaHang.SelectedValue is DataRowView)
            {
                txtTenHang.Text = "";
                txtDonGia.Text = "";
                return;
            }
            // Lấy thông tin hàng hóa từ cơ sở dữ liệu dựa trên mã hàng được chọn
            DataTable dt = Functions.GetDataToTable(
                "SELECT TenHang, GiaBan FROM HangHoa WHERE MaHang = @MaHang",
                new[] { new SqlParameter("@MaHang", cboMaHang.SelectedValue.ToString()) });
            if (dt.Rows.Count == 0) // Nếu không tìm thấy hàng hóa, đặt các textbox về rỗng
            {
                txtTenHang.Text = "";
                txtDonGia.Text = "";
                return;
            }
            txtTenHang.Text = dt.Rows[0]["TenHang"].ToString();
            txtDonGia.Text = dt.Rows[0]["GiaBan"].ToString();
        }
        private void CapNhatThanhTienTamTinh()
        {
            // Cập nhật thành tiền tạm tính khi số lượng, đơn giá hoặc giảm giá thay đổi
            decimal sl, dg, gg;
            if (!InputValidator.TryParsePositiveDecimal(txtSoLuong.Text, out sl) ||
                !InputValidator.TryParseNonNegativeDecimal(txtDonGia.Text, out dg) ||
                !InputValidator.TryParseDiscountPercent(txtGiamGia.Text, out gg))
            {
                txtThanhTien.Text = "0";
                return;
            }

            txtThanhTien.Text = InvoiceCalculator.CalculateLineTotal(sl, dg, gg).ToString();
        }
        private void txtSoLuong_TextChanged(object sender, EventArgs e)
        {
            CapNhatThanhTienTamTinh();
        }

        private void txtGiamGia_TextChanged(object sender, EventArgs e)
        {
            CapNhatThanhTienTamTinh();
        }

        private void btnInHoaDon_Click(object sender, EventArgs e)
        {
            string maHD = txtMaHD.Text.Trim();
            if (maHD.Length == 0)
            {
                MessageBox.Show("Chưa có mã hóa đơn để in.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string sqlHD = @"SELECT a.MaHoaDon, a.NgayBan, a.TongTien, b.TenKhachHang, b.DiaChi, b.DienThoai, c.TenNhanVien
                     FROM HoaDon AS a
                     INNER JOIN KhachHang AS b ON a.MaKhachHang = b.MaKhachHang
                     INNER JOIN NhanVien AS c ON a.MaNhanVien = c.MaNhanVien
                     WHERE a.MaHoaDon = @MaHD";
            DataTable tblThongtinHD = Functions.GetDataToTable(sqlHD, new[] { new SqlParameter("@MaHD", maHD) });

            string sqlHang = @"SELECT b.TenHang, a.SoLuong, a.DonGia, a.GiamGia, a.ThanhTien
                       FROM ChiTietHD AS a
                       INNER JOIN HangHoa AS b ON a.MaHang = b.MaHang
                       WHERE a.MaHoaDon = @MaHD";
            DataTable tblThongtinHang = Functions.GetDataToTable(sqlHang, new[] { new SqlParameter("@MaHD", maHD) });

            if (tblThongtinHD.Rows.Count == 0 || tblThongtinHang.Rows.Count == 0)
            {
                MessageBox.Show("Hóa đơn chưa có mặt hàng nào để xuất Excel.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            COMExcel.Application exApp = null;
            COMExcel.Workbook exBook = null;
            COMExcel.Worksheet exSheet = null;
            bool openedSuccessfully = false;

            try
            {
                exApp = new COMExcel.Application();
                exBook = exApp.Workbooks.Add(COMExcel.XlWBATemplate.xlWBATWorksheet);
                exSheet = (COMExcel.Worksheet)exBook.Worksheets[1];

                COMExcel.Range exRange = (COMExcel.Range)exSheet.Cells[1, 1];
                exRange.Range["A1:Z300"].Font.Name = "Times New Roman";
                exRange.Range["A1:B3"].Font.Size = 10;
                exRange.Range["A1:B3"].Font.Bold = true;
                exRange.Range["A1:B3"].Font.ColorIndex = 5;
                exRange.Range["A1:A1"].ColumnWidth = 7;
                exRange.Range["B1:B1"].ColumnWidth = 15;
                exRange.Range["A1:B1"].MergeCells = true;
                exRange.Range["A1:B1"].HorizontalAlignment = COMExcel.XlHAlign.xlHAlignCenter;
                exRange.Range["A1:B1"].Value = "Cửa Hàng Mẫu";
                exRange.Range["A2:B2"].MergeCells = true;
                exRange.Range["A2:B2"].HorizontalAlignment = COMExcel.XlHAlign.xlHAlignCenter;
                exRange.Range["A2:B2"].Value = "Hà Nội";
                exRange.Range["A3:B3"].MergeCells = true;
                exRange.Range["A3:B3"].HorizontalAlignment = COMExcel.XlHAlign.xlHAlignCenter;
                exRange.Range["A3:B3"].Value = "Điện thoại: 0900 000 000";

                exRange.Range["C2:E2"].Font.Size = 16;
                exRange.Range["C2:E2"].Font.Bold = true;
                exRange.Range["C2:E2"].Font.ColorIndex = 3;
                exRange.Range["C2:E2"].MergeCells = true;
                exRange.Range["C2:E2"].HorizontalAlignment = COMExcel.XlHAlign.xlHAlignCenter;
                exRange.Range["C2:E2"].Value = "HÓA ĐƠN BÁN";

                exRange.Range["B6:C9"].Font.Size = 12;
                exRange.Range["B6:B6"].Value = "Mã hóa đơn:";
                exRange.Range["C6:E6"].MergeCells = true;
                exRange.Range["C6:E6"].Value = tblThongtinHD.Rows[0][0].ToString();
                exRange.Range["B7:B7"].Value = "Khách hàng:";
                exRange.Range["C7:E7"].MergeCells = true;
                exRange.Range["C7:E7"].Value = tblThongtinHD.Rows[0][3].ToString();
                exRange.Range["B8:B8"].Value = "Địa chỉ:";
                exRange.Range["C8:E8"].MergeCells = true;
                exRange.Range["C8:E8"].Value = tblThongtinHD.Rows[0][4].ToString();
                exRange.Range["B9:B9"].Value = "Điện thoại:";
                exRange.Range["C9:E9"].MergeCells = true;
                exRange.Range["C9:E9"].Value = tblThongtinHD.Rows[0][5].ToString();

                exRange.Range["A11:F11"].Font.Bold = true;
                exRange.Range["A11:F11"].HorizontalAlignment = COMExcel.XlHAlign.xlHAlignCenter;
                exRange.Range["C11:F11"].ColumnWidth = 12;
                exRange.Range["A11:A11"].Value = "STT";
                exRange.Range["B11:B11"].Value = "Tên hàng";
                exRange.Range["C11:C11"].Value = "Số lượng";
                exRange.Range["D11:D11"].Value = "Đơn giá";
                exRange.Range["E11:E11"].Value = "Giảm giá";
                exRange.Range["F11:F11"].Value = "Thành tiền";

                int hang;
                for (hang = 0; hang < tblThongtinHang.Rows.Count; hang++)
                {
                    exSheet.Cells[hang + 12, 1] = hang + 1;
                    for (int cot = 0; cot < tblThongtinHang.Columns.Count; cot++)
                    {
                        string val = tblThongtinHang.Rows[hang][cot].ToString();
                        exSheet.Cells[hang + 12, cot + 2] = cot == 3 ? val + "%" : val;
                    }
                }

                exRange = (COMExcel.Range)exSheet.Cells[hang + 14, 5];
                exRange.Font.Bold = true;
                exRange.Value2 = "Tổng tiền:";
                exRange = (COMExcel.Range)exSheet.Cells[hang + 14, 6];
                exRange.Font.Bold = true;
                exRange.Value2 = tblThongtinHD.Rows[0][2].ToString();

                exRange = (COMExcel.Range)exSheet.Cells[hang + 17, 4];
                exRange.Range["A1:C1"].MergeCells = true;
                exRange.Range["A1:C1"].Font.Italic = true;
                exRange.Range["A1:C1"].HorizontalAlignment = COMExcel.XlHAlign.xlHAlignCenter;
                DateTime d = Convert.ToDateTime(tblThongtinHD.Rows[0][1]);
                exRange.Range["A1:C1"].Value = "Hà Nội, ngày " + d.Day + " tháng " + d.Month + " năm " + d.Year;
                exRange.Range["A2:C2"].MergeCells = true;
                exRange.Range["A2:C2"].Font.Italic = true;
                exRange.Range["A2:C2"].HorizontalAlignment = COMExcel.XlHAlign.xlHAlignCenter;
                exRange.Range["A2:C2"].Value = "Nhân viên bán hàng";
                exRange.Range["A6:C6"].MergeCells = true;
                exRange.Range["A6:C6"].Font.Italic = true;
                exRange.Range["A6:C6"].HorizontalAlignment = COMExcel.XlHAlign.xlHAlignCenter;
                exRange.Range["A6:C6"].Value = tblThongtinHD.Rows[0][6];

                exSheet.Name = "Hóa đơn bán hàng";
                exApp.Visible = true;
                openedSuccessfully = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không thể xuất hóa đơn Excel (kiểm tra máy đã cài Microsoft Excel chưa): " + ex.Message,
                    "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                if (!openedSuccessfully)
                {
                    if (exBook != null) exBook.Close(false);
                    if (exApp != null) exApp.Quit();
                }
                if (exSheet != null) Marshal.ReleaseComObject(exSheet);
                if (exBook != null) Marshal.ReleaseComObject(exBook);
                if (exApp != null) Marshal.ReleaseComObject(exApp);
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (cboMaHD.Text == "")
            {
                MessageBox.Show("Bạn phải chọn một mã hóa đơn để tìm", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                cboMaHD.Focus();
                return;
            }
            txtMaHD.Text = cboMaHD.Text;
            LoadInfoHoaDon();
            LoadDataGridView();
            btnXoa.Enabled = true;
            btnLuu.Enabled = true;
            btnInHoaDon.Enabled = true;
            cboMaHD.SelectedIndex = -1;
        }

        private void txtSoLuong_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (((e.KeyChar >= '0') && (e.KeyChar <= '9')) || (Convert.ToInt64(e.KeyChar) == 8))
                e.Handled = false;
            else e.Handled = true;
        }

        private void txtGiamGia_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (((e.KeyChar >= '0') && (e.KeyChar <= '9')) || (Convert.ToInt64(e.KeyChar) == 8))
                e.Handled = false;
            else e.Handled = true;
        }

        private void cboMaHD_DropDown(object sender, EventArgs e)
        {
            Functions.FillCombo("SELECT MaHoaDon FROM HoaDon", cboMaHD, "MaHoaDon", "MaHoaDon");
            cboMaHD.SelectedIndex = -1;
        }
    }
}

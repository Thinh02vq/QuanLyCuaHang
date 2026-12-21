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
using Excel = Microsoft.Office.Interop.Excel;

namespace QuanLyCuaHang
{
    public partial class ThongKe : Form
    {
        public ThongKe()
        {
            InitializeComponent();
        }

        private void btnThongKe_Click(object sender, EventArgs e)
        {
            DateTime tuNgay = dtpTuNgay.Value.Date;
            DateTime denNgay = dtpDenNgay.Value.Date;

            if (!InputValidator.IsValidDateRange(tuNgay, denNgay))
            {
                MessageBox.Show("Ngày bắt đầu không được lớn hơn ngày kết thúc.", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string query = @"SELECT hd.MaHoaDon, hd.NgayBan, hd.MaKhachHang, ct.MaHang, ct.SoLuong, ct.DonGia, ct.GiamGia,
                            (ct.SoLuong * ct.DonGia * (1 - ct.GiamGia / 100.0)) AS ThanhTien
                     FROM HoaDon hd
                     INNER JOIN ChiTietHD ct ON hd.MaHoaDon = ct.MaHoaDon
                     WHERE hd.NgayBan >= @TuNgay AND hd.NgayBan < @DenNgayKeTiep";

            SqlParameter[] p =
            {
        new SqlParameter("@TuNgay", tuNgay),
        new SqlParameter("@DenNgayKeTiep", denNgay.AddDays(1))
    };

            DataTable dt = Functions.GetDataToTable(query, p);
            dgvKetQua.AllowUserToAddRows = false;
            dgvKetQua.DataSource = dt;

            decimal tongDoanhThu = 0m;
            foreach (DataRow row in dt.Rows)
            {
                if (row["ThanhTien"] != DBNull.Value)
                    tongDoanhThu += Convert.ToDecimal(row["ThanhTien"]);
            }
            lblKetQua.Text = $"Tổng doanh thu: {tongDoanhThu:N0} VNĐ";
        }
        private void btnXuatExcel_Click(object sender, EventArgs e)
        {
            if (dgvKetQua.Rows.Count == 0)
            {
                MessageBox.Show("Không có dữ liệu để xuất.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using (SaveFileDialog saveDialog = new SaveFileDialog())
            {
                saveDialog.Filter = "Excel files (*.xlsx)|*.xlsx";
                saveDialog.FileName = "ThongKeDoanhThu.xlsx";
                if (saveDialog.ShowDialog() != DialogResult.OK)
                    return;

                try
                {
                    ExportToExcel(dgvKetQua, saveDialog.FileName);

                    // Chạy GC sau khi frame của ExportToExcel đã thoát hẳn
                    GC.Collect();
                    GC.WaitForPendingFinalizers();
                    GC.Collect();
                    GC.WaitForPendingFinalizers();

                    MessageBox.Show("Xuất file Excel thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi khi xuất Excel (kiểm tra máy đã cài Microsoft Excel chưa): " + ex.Message,
                        "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
        private void ExportToExcel(DataGridView dgv, string filePath)
        {
            Excel.Application xlApp = null;
            Excel.Workbooks xlWorkBooks = null;
            Excel.Workbook xlWorkBook = null;
            Excel.Sheets xlSheets = null;
            Excel.Worksheet xlWorkSheet = null;
            Excel.Range xlCells = null;
            Excel.Range startCell = null;
            Excel.Range endCell = null;
            Excel.Range writeRange = null;
            Excel.Range xlColumns = null;

            try
            {
                int colCount = dgv.Columns.Count;
                int rowCount = dgv.Rows.Count;
                object[,] data = new object[rowCount + 1, colCount];

                for (int j = 0; j < colCount; j++)
                    data[0, j] = dgv.Columns[j].HeaderText;

                for (int i = 0; i < rowCount; i++)
                {
                    for (int j = 0; j < colCount; j++)
                    {
                        object val = dgv.Rows[i].Cells[j].Value;
                        data[i + 1, j] = (val == null || val == DBNull.Value) ? "" : val.ToString();
                    }
                }

                xlApp = new Excel.Application();
                xlApp.DisplayAlerts = false;

                xlWorkBooks = xlApp.Workbooks;
                xlWorkBook = xlWorkBooks.Add(Type.Missing);
                xlSheets = xlWorkBook.Sheets;
                xlWorkSheet = (Excel.Worksheet)xlSheets[1];
                xlWorkSheet.Name = "ThongKeDoanhThu";

                xlCells = xlWorkSheet.Cells;
                startCell = (Excel.Range)xlCells[1, 1];
                endCell = (Excel.Range)xlCells[rowCount + 1, colCount];
                writeRange = xlWorkSheet.Range[startCell, endCell];
                writeRange.Value2 = data;

                xlColumns = xlWorkSheet.Columns;
                xlColumns.AutoFit();

                xlWorkBook.SaveAs(filePath);
            }
            finally
            {
                try
                {
                    if (xlWorkBook != null) xlWorkBook.Close(false);
                }
                catch { }

                try
                {
                    if (xlApp != null) xlApp.Quit();
                }
                catch { }

                ReleaseComObject(xlColumns);
                ReleaseComObject(writeRange);
                ReleaseComObject(endCell);
                ReleaseComObject(startCell);
                ReleaseComObject(xlCells);
                ReleaseComObject(xlWorkSheet);
                ReleaseComObject(xlSheets);
                ReleaseComObject(xlWorkBook);
                ReleaseComObject(xlWorkBooks);
                ReleaseComObject(xlApp);
            }
        }

        private static void ReleaseComObject(object obj)
        {
            if (obj != null && Marshal.IsComObject(obj))
            {
                Marshal.FinalReleaseComObject(obj);
            }
        }

        private void ThongKe_Load(object sender, EventArgs e)
        {
            dgvKetQua.AllowUserToAddRows = false;
        }
    }
}

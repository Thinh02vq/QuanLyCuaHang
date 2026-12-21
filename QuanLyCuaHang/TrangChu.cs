using QuanLyCuaHang.Class;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QuanLyCuaHang
{
    public partial class frmTrangChu : Form
    {
        public frmTrangChu()
        {
            InitializeComponent();
        }
        public bool IsLogout { get; private set; } = false;
        private void DangXuat()
        {
            if (MessageBox.Show("Bạn có chắc chắn muốn đăng xuất?", "Đăng xuất", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                Functions.Logout();
                IsLogout = true;
                this.Close();
            }
        }

        private void mnuThoat_Click(object sender, EventArgs e)
        {
            DangXuat();
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            DangXuat();
        }
        // Hàm mở form duy nhất
        private void OpenSingleForm<T>() where T : Form, new()
        {
            Form existing = Application.OpenForms.OfType<T>().FirstOrDefault();
            if (existing != null)
            {
                if (existing.WindowState == FormWindowState.Minimized)
                    existing.WindowState = FormWindowState.Normal;
                existing.Activate();
                return;
            }

            T frm = new T();
            frm.Show(this);
        }
        private void btnThongKe_Click(object sender, EventArgs e)
        {                                                    
            using (ThongKe frm = new ThongKe())
            {
                frm.ShowDialog(this);
            }
        }

        private void mnuVaiNet_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Phần mềm quản lý cửa hàng\nTác giả: Thịnh\nSố điện thoại: 0123456789");
        }

        private void mnuNhanVien_Click(object sender, EventArgs e)
        {
            OpenSingleForm<frmNhanVien>();
        }

        private void mnuKhachHang_Click(object sender, EventArgs e)
        {
            OpenSingleForm<frmKhachHang>();
        }

        private void mnuHangHoa_Click(object sender, EventArgs e)
        {
            OpenSingleForm<frmHangHoa>();
        }

        private void mnuChiTietHD_Click(object sender, EventArgs e)
        {
            OpenSingleForm<frmHoaDon>();
        }

        private void frmTrangChu_Load(object sender, EventArgs e)
        {

        }   
    }
}

using ChamSocKhachHang.Data;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ChamSocKhachHang.form
{
    public partial class frmMain : Form
    {
        CSKHContext context = new CSKHContext(); // Khởi tạo biến ngữ cảnh CSDL

        frmKhachHang khachHang = null;
        frmNhanVien nhanVien = null;
        frmLichHen lichHen = null;
        frmDichVu dichVu = null;
        frmLichSuChamSoc lichSuChamSoc = null;
        frmDangNhap dangNhap = null;

        string hoVaTenNhanVien = ""; // Hiển thị trên StatusStrip

        public frmMain()
        {
            InitializeComponent();
        }

        private void DangNhap()
        {
        LamLai:
            // Tạo form đăng nhập nếu chưa có hoặc đã dispose
            if (dangNhap == null || dangNhap.IsDisposed)
                dangNhap = new frmDangNhap();

            // ✅ Xóa nội dung cũ trước khi hiển thị
            dangNhap.txtTenDangNhap.Clear();
            dangNhap.txtMatKhau.Clear();
            dangNhap.txtTenDangNhap.Focus();

            // Hiển thị form đăng nhập
            if (dangNhap.ShowDialog() == DialogResult.OK)
            {
                string tenDangNhap = dangNhap.txtTenDangNhap.Text.Trim();
                string matKhau = dangNhap.txtMatKhau.Text.Trim();

                if (tenDangNhap == "")
                {
                    MessageBox.Show("Tên đăng nhập không được bỏ trống!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    dangNhap.txtTenDangNhap.Focus();
                    goto LamLai;
                }
                if (matKhau == "")
                {
                    MessageBox.Show("Mật khẩu không được bỏ trống!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    dangNhap.txtMatKhau.Focus();
                    goto LamLai;
                }

                var nv = context.NhanViens
                    .Where(r => r.TenDangNhap == tenDangNhap && r.MatKhau == matKhau)
                    .SingleOrDefault();

                if (nv == null)
                {
                    MessageBox.Show("Tên đăng nhập hoặc mật khẩu không chính xác!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    dangNhap.txtTenDangNhap.Focus();
                    goto LamLai;
                }

                hoVaTenNhanVien = nv.HoTen;

                QuyenNhanVien(); // bật quyền cho nhân viên
            }
        }

        public void ChuaDangNhap()
        {
            mnuDangNhap.Enabled = true;
            mnuDangXuat.Enabled = false;
            mnuDoiMatKhau.Enabled = false;

            mnuKhachHang.Enabled = false;
            mnuNhanVien.Enabled = false;
            mnuLichHen.Enabled = false;
            mnuDichVu.Enabled = false;
            mnuLichSuChamSoc.Enabled = false;

            lblTrangThai.Text = "Chưa đăng nhập.";
        }

        public void QuyenNhanVien()
        {
            mnuDangNhap.Enabled = false;
            mnuDangXuat.Enabled = true;
            mnuDoiMatKhau.Enabled = true;

            // Mọi nhân viên đều được quyền mở các form
            mnuKhachHang.Enabled = true;
            mnuNhanVien.Enabled = true;
            mnuLichHen.Enabled = true;
            mnuDichVu.Enabled = true;
            mnuLichSuChamSoc.Enabled = true;

            lblTrangThai.Text = "Nhân viên: " + hoVaTenNhanVien;
        }

        private void thoátToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void frmMain_Load(object sender, EventArgs e)
        {
            ChuaDangNhap();
            DangNhap();
        }

        private void mnuKhachHang_Click(object sender, EventArgs e)
        {
            if (khachHang == null || khachHang.IsDisposed)
            {
                khachHang = new frmKhachHang();
                khachHang.MdiParent = this;
                khachHang.Show();
            }
            else
                khachHang.Activate();
        }


        private void mnuNhanVien_Click(object sender, EventArgs e)
        {
            if (nhanVien == null || nhanVien.IsDisposed)
            {
                nhanVien = new frmNhanVien();
                nhanVien.MdiParent = this;
                nhanVien.Show();
            }
            else
            {
                nhanVien.Activate();
            }
        }

        private void mnuLichHen_Click(object sender, EventArgs e)
        {
            if (lichHen == null || lichHen.IsDisposed)
            {
                lichHen = new frmLichHen();
                lichHen.MdiParent = this;
                lichHen.Show();
            }
            else
            {
                lichHen.Activate();
            }
        }

        private void mnuDichVu_Click(object sender, EventArgs e)
        {
            if (dichVu == null || dichVu.IsDisposed)
            {
                dichVu = new frmDichVu();
                dichVu.MdiParent = this;
                dichVu.Show();
            }
            else
            {
                dichVu.Activate();
            }
        }

        private void mnuLichSuChamSoc_Click(object sender, EventArgs e)
        {
            if (lichSuChamSoc == null || lichSuChamSoc.IsDisposed)
            {
                lichSuChamSoc = new frmLichSuChamSoc();
                lichSuChamSoc.MdiParent = this;
                lichSuChamSoc.Show();
            }
            else
            {
                lichSuChamSoc.Activate();
            }
        }

        private void lblLienKet_Click(object sender, EventArgs e)
        {
            try
            {
                ProcessStartInfo info = new ProcessStartInfo();
                info.FileName = "explorer.exe";
                info.Arguments = "https://fit.agu.edu.vn";
                Process.Start(info);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không mở được trang web: " + ex.Message);
            }
        }

        private void mnuDangNhap_Click(object sender, EventArgs e)
        {
            DangNhap();
        }

        private void mnuDangXuat_Click(object sender, EventArgs e)
        {
            foreach (Form child in MdiChildren)
                child.Close();

            ChuaDangNhap();
        }
    }
}

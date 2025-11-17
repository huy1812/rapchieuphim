using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using BLL;
using DAL;

namespace RapPhim
{
    public partial class fCaNhan : UserControl
    {
        public NhanVien nv;
        public fCaNhan()
        {
            InitializeComponent();

        }

        private void button3_Click(object sender, EventArgs e)
        {
            
        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }
        private void loadData()
        {
            txtHoTen.Text = nv.HoTen.ToString();
            txtNgaySinh.Text = nv.NgaySinh.ToString("dd/MM/yyyy");
            txtNgayVaoLam.Text = nv.NgayVaoLam.ToString("dd/MM/yyyy");
            txtChucVu.Text = nv.ChucVu.ToString();
            txtGioiTinh.Text = nv.GioiTinh.ToString();
            txtSDT.Text = nv.SoDienThoai.ToString();
            txtLuong.Text = nv.Luong.ToString();
            txtEmail.Text = nv.Email.ToString();
            if (nv.AnhNV != null && nv.AnhNV.Length > 0)
            {
                using (var ms = new System.IO.MemoryStream(nv.AnhNV))
                {
                    pictureBox1.Image = Image.FromStream(ms);
                }
            }
            else
            {
                pictureBox1.Image = null;
            }
        }
        private void fCaNhan_Load(object sender, EventArgs e)
        {
            if(nv != null)
            {
                loadData();
            }
        }

        private void btnDoiAnh_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            if (ofd.ShowDialog() == DialogResult.OK)
            {
                string fileName = ofd.FileName;
                byte[] byteAnh = System.IO.File.ReadAllBytes(fileName);
                nv.AnhNV = byteAnh;
                NhanVienService nhanVienService = new NhanVienService();
                nhanVienService.Update(nv);
                MessageBox.Show("Cập nhật ảnh thành công");
                loadData();
            }
        }

        private void btnDoiMatKhau_Click(object sender, EventArgs e)
        {
            try
            {

                if (txtMatKhauCu.Text == "" || txtMatKhauMoi.Text == "" || txtXacNhanMatKhau.Text == "")
                {
                    MessageBox.Show("Vui lòng nhập đầy đủ thông tin");
                    return;
                }
                if (txtMatKhauCu.Text != nv.TaiKhoans.FirstOrDefault().MatKhau)
                {
                    MessageBox.Show("Mật khẩu cũ không đúng");
                    return;
                }
                if (txtMatKhauMoi.Text != txtXacNhanMatKhau.Text)
                {
                    MessageBox.Show("Mật khẩu mới không trùng khớp");
                    return;
                }
                AccountService taiKhoanService = new AccountService();
                taiKhoanService.Update(nv.TaiKhoans.FirstOrDefault().MaTK, txtMatKhauMoi.Text);
                MessageBox.Show("Đổi mật khẩu thành công");
                txtMatKhauCu.Text = "";
                txtMatKhauMoi.Text = "";
                txtXacNhanMatKhau.Text = "";
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
}

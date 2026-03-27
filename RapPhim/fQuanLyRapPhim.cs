using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Net.Mail;
using System.Windows.Forms;
using DAL;

namespace GUI_RapPhim
{
    public partial class fQuanLyRapPhim : Form
    {
        bool isDisable;
        NhanVien nv;
        public fQuanLyRapPhim(int i,NhanVien nv)
        {
            InitializeComponent();
            if (i == 0)
                isDisable = true;
            this.nv = nv;
            fCaNhan1.nv = this.nv;
            qlThucAn1.Visible = false;
            fQuanLySuatChieu1.Visible = false;
            qlNhanSu1.Visible = false;
            fSuCo1.Visible = false;
            qlThongKe1.Visible = false;
            fQuanLyPhim1.Visible = false;
            fCaNhan1.Visible = true;
            voucher1.Visible = false;
        }

        private void toolStripStatusLabel1_Click(object sender, EventArgs e)
        {

        }

        private void qLyPhim_MouseMove(object sender, MouseEventArgs e)
        {
            toolStripStatusLabel1.Text = "Quản lý phim";
        }

        private void datVe_MouseMove(object sender, MouseEventArgs e)
        {
            toolStripStatusLabel1.Text = "Quản lý nhân sự";

        }

        private void label2_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void qLyPhim_Click(object sender, EventArgs e)
        {
            //if (isDisable)
            //{
            //    MessageBox.Show("Bạn không có quyền truy cập");
            //    return;
            //}
            fQuanLyPhim1.loadData();
            fQuanLyPhim1.SetupAutoComplete();
            qlThucAn1.Visible = false;
            fSuCo1.Visible = false;
            qlThongKe1.Visible = false;
            fQuanLySuatChieu1.Visible = false;
            qlNhanSu1.Visible = false;
            fQuanLyPhim1.Visible = true;
            fCaNhan1.Visible = false;
            voucher1.Visible = false;

        }

        private void btnCaNhan_Click(object sender, EventArgs e)
        {
            qlThucAn1.Visible = false;
            qlNhanSu1.Visible = false;
            fSuCo1.Visible = false;
            qlThongKe1.Visible = false;

            fQuanLySuatChieu1.Visible = false;
            fQuanLyPhim1.Visible = false;
            voucher1.Visible = false;
            fCaNhan1.Visible = true;
        }

        private void fCaNhan1_Load(object sender, EventArgs e)
        {
            qlNhanSu1.LoadNhanVien();
        }

        private void btnQuanLyNhanSu_Click(object sender, EventArgs e)
        {
            qlThucAn1.Visible = false;
            qlNhanSu1.Visible = true;
            fQuanLyPhim1.Visible = false;
            fCaNhan1.Visible = false;
            fSuCo1.Visible = false;
            qlThongKe1.Visible = false;

            voucher1.Visible = false;
        }

        private void btnQuanLySanPham_Click(object sender, EventArgs e)
        {
            qlThucAn1.Visible = true;
            qlNhanSu1.Visible = false;
            fQuanLyPhim1.Visible = false;
            fCaNhan1.Visible = false;
            voucher1.Visible = false;
            fSuCo1.Visible = false;
            fQuanLySuatChieu1.Visible = false;

            qlThongKe1.Visible = false;


        }

        private void qlThucAn1_Load(object sender, EventArgs e)
        {
            qlThucAn1.LoadSanPhams();
        }

        private void qlThucAn1_Load_1(object sender, EventArgs e)
        {
            qlThucAn1.loadAllSP();
        }

        private void btnSuCo_Click(object sender, EventArgs e)
        {
            qlThucAn1.Visible = false;
            qlNhanSu1.Visible = false;
            fQuanLyPhim1.Visible = false;
            fCaNhan1.Visible = false;
            fSuCo1.Visible = true;
            voucher1.Visible = false;
            fQuanLySuatChieu1.Visible = false;

            qlThongKe1.Visible = false;
        }

        private void qlNhanSu1_Load(object sender, EventArgs e)
        {
            qlNhanSu1.LoadNhanVien();
        }

        private void fQuanLyPhim1_Load(object sender, EventArgs e)
        {
            fQuanLyPhim1.loadData();
        }

        private void fSuCo1_Load(object sender, EventArgs e)
        {

        }

        private void button6_Click(object sender, EventArgs e)
        {
            qlThucAn1.Visible = false;
            qlNhanSu1.Visible = false;
            fQuanLyPhim1.Visible = false;
            fCaNhan1.Visible = false;
            voucher1.Visible = true;
            fSuCo1.Visible = false;
            qlThongKe1.Visible = false;
            fQuanLySuatChieu1.Visible = false;

        }

        private void voucher1_Load(object sender, EventArgs e)
        {
            voucher1.loadData();
        }

        private void fSuCo1_Load_1(object sender, EventArgs e)
        {
            fSuCo1.loadData();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void qLySuatChieu_MouseMove(object sender, MouseEventArgs e)
        {
            toolStripStatusLabel1.Text = "Quản lý suất chiếu";
        }

        private void btnQuanLySanPham_MouseMove(object sender, MouseEventArgs e)
        {
            toolStripStatusLabel1.Text = "Quản lý sản phẩm";
        }

        private void button6_MouseMove(object sender, MouseEventArgs e)
        {
            toolStripStatusLabel1.Text = "Voucher";
        }

        private void btnSuCo_MouseMove(object sender, MouseEventArgs e)
        {
            toolStripStatusLabel1.Text = "Sự cố";
        }

        private void btnCaNhan_MouseMove(object sender, MouseEventArgs e)
        {
            toolStripStatusLabel1.Text = "Cá nhân";
        }

        private void button1_MouseMove(object sender, MouseEventArgs e)
        {
            toolStripStatusLabel1.Text = "Đăng xuất";
        }

        private void button2_Click(object sender, EventArgs e)
        {
            qlThongKe1.Visible = true;
            qlThucAn1.Visible = false;
            qlNhanSu1.Visible = false;
            fQuanLyPhim1.Visible = false;
            fCaNhan1.Visible = false;
            voucher1.Visible = false;
            fSuCo1.Visible = false;
            fQuanLySuatChieu1.Visible = false;

        }

        private void qlThongKe1_Load(object sender, EventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void qLySuatChieu_Click_1(object sender, EventArgs e)
        {
            fQuanLySuatChieu1.Visible = true;
            qlThongKe1.Visible = false;
            qlThucAn1.Visible = false;
            qlNhanSu1.Visible = false;
            fQuanLyPhim1.Visible = false;
            fCaNhan1.Visible = false;
            voucher1.Visible = false;
            fSuCo1.Visible = false;
        }
    }
}

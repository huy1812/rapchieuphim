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
using GUI_RapPhim;
namespace RapPhim
{
    public partial class ThanhToanHoaDon : UserControl
    {
        public ThanhToanHoaDon()
        {
            InitializeComponent();

        }
        public int soGhe;
        public string soGheDaChon;
        public int tongTienAn = 0;
        public int tongTienVe = 0;
        public ThanhToanHoaDon(int soGhe)
        {
            InitializeComponent();

        }
        public SuatChieu suatChieu;
        private void button1_Click(object sender, EventArgs e)
        {
            var voucher = new VoucherService();
            HoaDonService hoaDonService = new HoaDonService();
            KhachHangService khachHangService = new KhachHangService();
            var hoaDon = new HoaDon();
            hoaDon.MaHD = int.Parse(textBox7.Text);
            hoaDon.NgayLapHoaDon = DateTime.Now;
            hoaDon.SoLuongVe = soGhe;
            hoaDon.GiaVe = int.Parse(textBox15.Text);
            hoaDon.GhiChu = txtMoTa.Text;
            try
            {
                if (txtChiPhi.Text == "" || textBox3.Text == "" || textBox1.Text == "")
                    throw new Exception("Vui lòng nhập đầy đủ thông tin!");
                else
                {
                    var khachHang = new KhachHang();
                    khachHang.MaKH = int.Parse(textBox14.Text);
                    khachHang.HoTen = textBox3.Text;
                    khachHang.SoDienThoai = txtChiPhi.Text;
                    khachHang.Email = textBox1.Text;
                    khachHang.DiemTichLuy = 10;
                    khachHang.NgaySinh = DateTime.Now;
                    khachHang.NgayDangKy = DateTime.Now;
                    khachHang.GioiTinh = "Nữ";
                    khachHangService.AddKhachHang(khachHang);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            hoaDonService.addHoaDon(hoaDon);
            MessageBox.Show("Hóa đơn đã được tạo thành công!");
            this.Visible = false;
            this.tongTienAn = 0;
        }
        private void button2_Click(object sender, EventArgs e)
        {
            this.Visible = false;
        }
        public void loadData()
        {
            var thuAnService = new ThucAnService();
            comboBox2.DataSource = thuAnService.GetThucAns();
            comboBox2.DisplayMember = "TenSanPHam";
            comboBox2.SelectedIndex = 0;
            textBox8.Text = soGheDaChon;
            textBox2.Text = suatChieu.Phim.TieuDe;
            textBox4.Text = suatChieu.ThoiGianBatDau.ToString("dd/MM/yyyy");
            textBox5.Text = suatChieu.ThoiGianBatDau.ToString("HH:mm");
            textBox15.Text = suatChieu.GiaVe.ToString();
            textBox12.Text = (soGhe * suatChieu.GiaVe).ToString();
            textBox11.Text = textBox12.Text;
            this.tongTienVe = int.Parse(textBox12.Text);
        }
        private void ThanhToanHoaDon_Load(object sender, EventArgs e)
        {
            loadData();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (comboBox2.SelectedItem is SanPham selectedThucAn)
            {
                int soLuong = int.Parse(textBox13.Text);
                int giaBan = (int)selectedThucAn.GiaBan;
                int tongTien = giaBan * soLuong;
                this.tongTienAn += tongTien;
                this.tongTienVe += tongTien;
                textBox20.Text = this.tongTienAn.ToString();
                textBox11.Text = this.tongTienVe.ToString();
            }
        }

        private void button2_Click_1(object sender, EventArgs e)
        {
            VoucherService voucherService = new VoucherService();
            var voucher = voucherService.GetVoucherById(textBox6.Text);
            if (voucher != null)
            {
                tongTienVe -= voucher.Giam;
                textBox10.Text = voucher.Giam.ToString();
                textBox11.Text = tongTienVe.ToString();
            }
            else
            {
                MessageBox.Show("Voucher không tồn tại!");
            }
        }
    }
}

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
    public partial class fThemSuatChieu : Form
    {
        public fThemSuatChieu()
        {
            InitializeComponent();
        }

        private void label6_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        private void loadData()
        {
            comboBox1.Items.Clear();
            comboBox2.Items.Clear();
            var phimSer = new PhimService();
            var phongSer = new PhongService();
            var listPhong = phongSer.getPhong();
            var listPhim = phimSer.phimList("Đang phát hành");
            comboBox1.DataSource = listPhim;
            comboBox2.DataSource = listPhong;
            comboBox1.DisplayMember = "TieuDe";
            comboBox2.DisplayMember = "TenPhong";
            comboBox1.ValueMember = "MaPhim";
            comboBox2.ValueMember = "MaPhong";
        }
        private void fThemSuatChieu_Load(object sender, EventArgs e)
        {
            loadData();
        }
        private void button1_Click(object sender, EventArgs e)
        {
            var suatChieuSer = new SuatChieuService();
            var suaChieu = new SuatChieu();
            if (comboBox1.SelectedItem is Phim selectedPhim && comboBox2.SelectedItem is PhongChieu selectedPhong)
            {
                suaChieu.MaSC = int.Parse(textBox2.Text);
                suaChieu.MaPhim = selectedPhim.MaPhim;
                suaChieu.MaPhong = selectedPhong.MaPhong;
                DateTime date = dateTimePicker1.Value.Date;
                DateTime time = dateTimePicker2.Value;
                var tgbd = new DateTime(date.Year, date.Month, date.Day, time.Hour, time.Minute, time.Second);
                MessageBox.Show(tgbd.ToString());
                suaChieu.ThoiGianBatDau = tgbd;
                if (!int.TryParse(textBox2.Text, out int giaVe))
                {
                    MessageBox.Show("Vui lòng nhập giá vé hợp lệ.");
                    return;
                }
                suaChieu.GiaVe = giaVe;
                try
                {
                    suatChieuSer.addSuatChieu(suaChieu);
                    MessageBox.Show("Thêm suất chiếu thành công!");
                    this.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Có lỗi xảy ra: " + ex.Message);
                }
            }
            else
            {
                MessageBox.Show("Vui lòng chọn phim và phòng chiếu hợp lệ.");
            }
        }
        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }
    }
}

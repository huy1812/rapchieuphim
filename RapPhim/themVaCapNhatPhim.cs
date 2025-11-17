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
    public partial class themVaCapNhatPhim : Form
    {
        public themVaCapNhatPhim()
        {
            InitializeComponent();
        }
        public themVaCapNhatPhim(Phim phim)
        {
            InitializeComponent();
            txtTenPhim.Text = phim.TieuDe;
            txtDaoDien.Text = phim.DaoDien;
            txtGiaNhap.Text = phim.GiaNhap.ToString();
            txtTheLoai.Text = phim.TheLoai;
            txtQuocGia.Text = phim.QuocGia;
            txtThoiLuong.Text = phim.ThoiLuong.ToString();
            txtMoTa.Text = phim.MoTa;
            txtNgonNgu.Text = phim.NgonNgu;
            txtNPH.Text = phim.NamPhatHanh.ToString();
            txtTrailer.Text = phim.LinkTrailer;
            dateTimePicker1.Text = phim.NgayKhoiChieu.ToString();
            comboBox1.SelectedItem = phim.TrangThai;
            duongDanAnh = phim.AnhPhim;
            if (duongDanAnh != null && duongDanAnh.Length > 0)
            {
                using (var ms = new System.IO.MemoryStream(duongDanAnh))
                {
                    try
                    {
                        pictureBox1.Image = Image.FromStream(ms);
                    }
                    catch (ArgumentException ex)
                    {
                        MessageBox.Show("The image data is not valid.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            else
            {
                MessageBox.Show("No image data available.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private byte[] duongDanAnh;
        private void loadData()
        {
            comboBox1.Items.Add("Đang Chiếu");
            comboBox1.Items.Add("Sắp Chiếu");
            comboBox1.Items.Add("Dừng Chiếu");
            comboBox1.SelectedIndex = 0;
        }
        private void themVaCapNhatPhim_Load(object sender, EventArgs e)
        {
            loadData();
        }

        private void label13_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            try
            {
                if (txtTenPhim.Text == "" || txtDaoDien.Text == "" || txtGiaNhap.Text == "" || txtTheLoai.Text == "" || txtQuocGia.Text == "" || txtThoiLuong.Text == "" || txtMoTa.Text == "" || txtNgonNgu.Text == "" || txtNPH.Text == "" || txtTrailer.Text == "")//:)))
                {
                    throw new Exception("Vui lòng nhập đầy đủ thông tin");
                }
                else if (duongDanAnh == null || duongDanAnh.Length == 0)
                {
                    throw new Exception("Vui lòng chọn ảnh cho phim");
                }
                else
                {
                    var phimService = new PhimService();
                    phimService.themPhim(txtTenPhim.Text, txtMoTa.Text, txtDaoDien.Text, txtTheLoai.Text, int.Parse(txtNPH.Text), txtNgonNgu.Text, txtQuocGia.Text, int.Parse(txtThoiLuong.Text), txtTrailer.Text,DateTime.Parse(dateTimePicker1.Text) , comboBox1.SelectedItem.ToString(), int.Parse(txtGiaNhap.Text), duongDanAnh);
                    MessageBox.Show("Thành công");
                    this.Close();
                }
                }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        private void txtMoTa_TextChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            if (ofd.ShowDialog() == DialogResult.OK)
            {
                string fileName = ofd.FileName;
                byte[] byteAnh = System.IO.File.ReadAllBytes(fileName);
                this.duongDanAnh = byteAnh;
                    using (var ms = new System.IO.MemoryStream(duongDanAnh))
                    {
                        pictureBox1.Image = Image.FromStream(ms);
                    }
            }
        }
    }
}

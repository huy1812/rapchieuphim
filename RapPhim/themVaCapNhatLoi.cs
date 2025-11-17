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
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace RapPhim
{
    public partial class themVaCapNhatLoi : Form
    {
        private byte[] duongDanAnh;

        public themVaCapNhatLoi()
        {
            InitializeComponent();
        }
        public themVaCapNhatLoi(Loi loi)
        {
            InitializeComponent();
            txtTenLoi.Text = loi.TenLoi;
            txtNV.Text = loi.MaNV.HasValue ? loi.MaNV.Value.ToString() : string.Empty;
            txtMoTa.Text = loi.MoTa;
            duongDanAnh = loi.AnhLoi;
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
        private void button1_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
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
        private void button2_Click(object sender, EventArgs e)
        {
            try
            {
                if (txtTenLoi.Text == "" || txtMoTa.Text == "" || txtNV.Text == "")
                {
                    throw new Exception("Vui lòng nhập đầy đủ thông tin");
                }
                else if (duongDanAnh == null || duongDanAnh.Length == 0)
                {
                    throw new Exception("Vui lòng chọn ảnh cho sự cố");
                }
                else
                {
                    var suCoService = new SuCoService();
                    suCoService.themLoi(txtTenLoi.Text, txtMoTa.Text, DateTime.Now, "Chờ tiếp nhận", DateTime.Now, 0, int.Parse(txtNV.Text), duongDanAnh);
                    MessageBox.Show("Thành công");
                    this.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        private void label4_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}


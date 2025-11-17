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

namespace RapPhim
{
    public partial class Thay_Đổi_Thông_Tin : Form
    {
        private DAL.Loi loi;
        private string trangThai;

        public Thay_Đổi_Thông_Tin(DAL.Loi loi, string trangThai)
        {
            InitializeComponent();
            this.loi = loi;
            this.trangThai = trangThai;
            LoadLoiData();
        }

        private void LoadLoiData()
        {
            {
                txtNV.Text = loi.MaNV.HasValue ? loi.MaNV.Value.ToString() : string.Empty;
                txtTenNV.Text = loi.NhanVien?.HoTen ?? string.Empty;
                dateTimePicker1.Value = loi.NgayBaoCao.HasValue ? loi.NgayBaoCao.Value : DateTime.Now;
                if (loi.AnhLoi != null && loi.AnhLoi.Length > 0)
                {
                    using (var ms = new System.IO.MemoryStream(loi.AnhLoi))
                    {
                        try
                        {
                            pictureBox1.Image = Image.FromStream(ms);
                        }
                        catch (ArgumentException ex)
                        {
                            pictureBox1.Image = null;
                        }
                    }
                }
                else
                {
                    pictureBox1.Image = null;
                }
                txtSuco.Text = loi.TenLoi;
                txtMoTa.Text = loi.MoTa;
                comboBox1.SelectedItem = trangThai;
                dateTimePicker2.Value = loi.NgayKetThuc.HasValue ? loi.NgayKetThuc.Value : DateTime.Now;
                txtChiPhi.Text = loi.ChiPhi.HasValue ? loi.ChiPhi.Value.ToString() : string.Empty;

                txtNV.Enabled = false;
                txtTenNV.Enabled = false;
                dateTimePicker1.Enabled = false;
                pictureBox1.Enabled = false;
                txtSuco.Enabled = false;
                txtMoTa.Enabled = false;
            }
        }
        
        public void loadData()
        {
            comboBox1.Items.Add("Chưa xử lý");
            comboBox1.Items.Add("Chờ tiếp nhận");
            comboBox1.Items.Add("Đang xử lý");
            comboBox1.Items.Add("Đã xử lý");
            comboBox1.SelectedItem = trangThai;
        }


        private void Thay_Đổi_Thông_Tin_Load_1(object sender, EventArgs e)
        {
            loadData();
        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            try
            {
                loi.TrangThai = comboBox1.SelectedItem.ToString();
                loi.NgayKetThuc = dateTimePicker2.Value;
                loi.ChiPhi = int.Parse(txtChiPhi.Text);

           
                if (!loi.NgayBaoCao.HasValue)
                {
                    loi.NgayBaoCao = DateTime.Now;
                }

                var suCoService = new SuCoService();
                suCoService.CapNhatLoi(loi);

                MessageBox.Show("Cập nhật thành công");
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }


        private void label13_Click_1(object sender, EventArgs e)
        {
            Close();
        }
    }
}


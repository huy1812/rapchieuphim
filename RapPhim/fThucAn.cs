using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using DAL;

namespace RapPhim
{
    public partial class fThucAn : Form
    {
        public int MaSanPham
        {
            get { return int.Parse(txtMaSP.Text); }
            set { txtMaSP.Text = value.ToString(); }
        }
        public string TenSanPham
        {
            get { return txtTenSanPham.Text; }
            set { txtTenSanPham.Text = value; }
        }

        public int SoLuong
        {
            get { return (int)numSoLuong.Value; }
            set { numSoLuong.Value = value; }
        }

        public decimal GiaBan
        {
            get { return numGiaBan.Value; }
            set { numGiaBan.Value = value; }
        }

        public byte[] AnhSP
        {
            get
            {
                if (pictureBox1.Image == null)
                {
                    MessageBox.Show("Không có hình ảnh.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return null;
                }

                using (var ms = new MemoryStream())
                    {
                        pictureBox1.Image.Save(ms, pictureBox1.Image.RawFormat);
                        return ms.ToArray();
                    }
                
            }
            set
            {
                if (value != null && value.Length > 0)
                {
                    try
                    {
                        using (var ms = new MemoryStream(value))
                        {
                            pictureBox1.Image = Image.FromStream(ms);
                        }
                    }
                    catch (ArgumentException ex)
                    {
                        MessageBox.Show("Dữ liệu ảnh không hợp lệ. Vui lòng chọn ảnh khác.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                else
                {
                    pictureBox1.Image = null;
                }
            }
        }

        public int GiaNhap
        {
            get { return (int)numGiaNhap.Value; }
            set { numGiaNhap.Value = value; }
        }

    
        public fThucAn()
        {
            InitializeComponent();
        }

        public fThucAn(SanPham sanPham) : this()
        {
            MaSanPham = sanPham.MaSP;
            TenSanPham = sanPham.TenSanPham;
            SoLuong = sanPham.SoLuong;
            GiaBan = sanPham.GiaBan ?? 0;
            AnhSP = sanPham.AnhSP;
            GiaNhap = sanPham.GiaNhap; 
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.OK;
            Close();
        }

        private void btnBrowse_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog openFileDialog = new OpenFileDialog())
            {
                openFileDialog.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp";
                if (openFileDialog.ShowDialog() == DialogResult.OK)
                {
                    pictureBox1.Image = Image.FromFile(openFileDialog.FileName);
                }
            }
        }

        private void label6_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}

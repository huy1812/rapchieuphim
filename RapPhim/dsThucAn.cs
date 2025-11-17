using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using DAL;

namespace RapPhim
{
    public partial class dsThucAn : UserControl
    {
        private SanPham _sanPham;
        public dsThucAn(SanPham sanPham)
        {
            InitializeComponent();
            _sanPham = sanPham;
            LoadProductDetails();
        }
        public  void LoadProductDetails()
        {
            lblTenSanPham.Text = _sanPham.TenSanPham;
            lblSoLuong.Text = $"SL: {_sanPham.SoLuong}";
            lblGiaBan.Text = $"{_sanPham.GiaBan} VND";
            if (_sanPham.AnhSP != null && _sanPham.AnhSP.Length > 0)
            {
                using (var ms = new MemoryStream(_sanPham.AnhSP))
                {
                    pictureBox1.Image = Image.FromStream(ms);
                }
            }
        }

        public SanPham SanPham
        {
            get { return _sanPham; }
        }
        public event EventHandler EditClicked;
        public event EventHandler DeleteClicked;

        private void btnSua_Click(object sender, EventArgs e)
        {
            EditClicked?.Invoke(this, EventArgs.Empty);
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            DeleteClicked?.Invoke(this, EventArgs.Empty);
        }
    }
}

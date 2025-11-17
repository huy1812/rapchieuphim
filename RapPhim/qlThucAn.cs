using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.Entity;
using System.Data.Entity.Infrastructure;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using BLL;
using DAL;

namespace RapPhim
{
    public partial class qlThucAn : UserControl
    {
        private ThucAnService sp = new ThucAnService();
        private Rap_Phim_Data context = new Rap_Phim_Data();
        public qlThucAn()
        {
            InitializeComponent();
            //LoadSanPhams();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            var addForm = new fThucAn();
            if (addForm.ShowDialog() == DialogResult.OK)
            {
                if (!ValidateSanPham(addForm))
                {
                    return;
                }

                if (context.SanPhams.Any(sp => sp.MaSP == addForm.MaSanPham))
                {
                    MessageBox.Show("Mã sản phẩm đã tồn tại.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                var sanPham = new SanPham
                {
                    MaSP = int.Parse(addForm.MaSanPham.ToString()),
                    TenSanPham = addForm.TenSanPham,
                    SoLuong = int.Parse(addForm.SoLuong.ToString()),
                    GiaBan = int.Parse(addForm.GiaBan.ToString()),
                    AnhSP = addForm.AnhSP,
                    GiaNhap = addForm.GiaNhap,
                };
                try
                {
                    sp.AddSanPham(sanPham);
                    var productControl = new dsThucAn(sanPham);
                    productControl.EditClicked += ProductControl_EditClicked;
                    productControl.DeleteClicked += ProductControl_DeleteClicked;
                    flowLayoutPanel2.Controls.Add(productControl);
                }
                catch (DbUpdateException ex)
                {
                    MessageBox.Show(ex.InnerException?.InnerException?.Message ?? ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            string filter = textBox1.Text;
            LoadSanPhams(filter);
        }
        public void loadAllSP()
        {
            flowLayoutPanel2.Controls.Clear();
            var sanPhams = sp.GetThucAns();
            foreach (var sanPham in sanPhams)
            {
                var productControl = new dsThucAn(sanPham);
                productControl.EditClicked += ProductControl_EditClicked;
                productControl.DeleteClicked += ProductControl_DeleteClicked;
                flowLayoutPanel2.Controls.Add(productControl);
            }
        }
        public void LoadSanPhams(string filter = "")
        {
            var sanPhams = sp.GetThucAns();
            if (!string.IsNullOrWhiteSpace(filter))
            {
                filter = filter.ToLower();
                sanPhams = sanPhams
                    .Where(sp => sp.TenSanPham.ToLower().Contains(filter) ||
                                 sp.MaSP.ToString().Contains(filter))
                    .ToList();
            }

            flowLayoutPanel2.Controls.Clear();

            foreach (var sanPham in sanPhams)
            {
                var productControl = new dsThucAn(sanPham);
                productControl.EditClicked += ProductControl_EditClicked;
                productControl.DeleteClicked += ProductControl_DeleteClicked;
                flowLayoutPanel2.Controls.Add(productControl);
            }
        }
        private void ProductControl_EditClicked(object sender, EventArgs e)
        {
            var productControl = sender as dsThucAn;
            if (productControl != null)
            {
                var sanPham = productControl.SanPham;
                var editForm = new fThucAn(sanPham);
                if (editForm.ShowDialog() == DialogResult.OK)
                {
                    if (!ValidateSanPham(editForm))
                    {
                        return;
                    }
                    sanPham.MaSP = editForm.MaSanPham;
                    sanPham.TenSanPham = editForm.TenSanPham;
                    sanPham.SoLuong = int.Parse(editForm.SoLuong.ToString());
                    sanPham.GiaBan = int.Parse(editForm.GiaBan.ToString());
                    sanPham.AnhSP = editForm.AnhSP;
                    sp.UpdateSanPham(sanPham);
                    productControl.LoadProductDetails();
                }
            }
        }
        private void ProductControl_DeleteClicked(object sender, EventArgs e)
        {
            var productControl = sender as dsThucAn;
            if (productControl != null)
            {
                var sanPham = productControl.SanPham;
                sp.DeleteSanPham(sanPham);
                flowLayoutPanel2.Controls.Remove(productControl);
            }
        }
        private bool ValidateSanPham(fThucAn form)
        {
            if (string.IsNullOrWhiteSpace(form.TenSanPham))
            {
                MessageBox.Show("Tên sản phẩm không được để trống.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            if (form.SoLuong < 0)
            {
                MessageBox.Show("Số lượng không được nhỏ hơn 0.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            if (form.GiaBan <= 0)
            {
                MessageBox.Show("Giá bán phải lớn hơn 0.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            if (form.GiaNhap <= 0)
            {
                MessageBox.Show("Giá nhập phải lớn hơn 0.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            if (form.AnhSP == null)
            {
                MessageBox.Show("Hình ảnh không hợp lệ.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
            return true;
        }
    }
}

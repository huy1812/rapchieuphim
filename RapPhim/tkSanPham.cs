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
    public partial class tkSanPham : UserControl
    {
        public tkSanPham()
        {
            InitializeComponent();
        }
        private readonly HoaDonService hoaDonService = new HoaDonService();
        public void hienThi()
        {
            LoadComboBoxData();
        }
        private void label3_Click(object sender, EventArgs e)
        {

        }
        private void LoadComboBoxData()
        {
            // Nạp dữ liệu cho ComboBox tháng (cbMonth)
            cbMonth.Items.Clear();
            cbMonth.Items.AddRange(Enumerable.Range(1, 12).Cast<object>().ToArray());
            cbMonth.SelectedIndex = 0; // Chọn tháng đầu tiên (tháng 1) mặc định

            // Nạp dữ liệu cho ComboBox năm (cbYear)
            cbYear.Items.Clear();
            for (int year = DateTime.Now.Year; year >= DateTime.Now.Year - 50; year--)
            {
                cbYear.Items.Add(year);
            }
            cbYear.SelectedIndex = 0; // Chọn năm hiện tại mặc định
        }
        private void button1_Click(object sender, EventArgs e)
        {
            int year;
            if (!int.TryParse(cbYear.Text, out year))
            {
                MessageBox.Show("Please enter a valid year.");
                return;
            }

            int month;
            if (int.TryParse(cbMonth.Text, out month))
            {
                var productSales = hoaDonService.GetProductSalesByMonthYear(month, year);
                dgvSanPham.DataSource = productSales;
            }
            else
            {
                var productSales = hoaDonService.GetProductSalesByYear(year);
                dgvSanPham.DataSource = productSales;
            }
        }
    }
}

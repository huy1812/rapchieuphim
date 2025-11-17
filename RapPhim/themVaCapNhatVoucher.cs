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
    public partial class themVaCapNhatVoucher : Form
    {
        public themVaCapNhatVoucher()
        {
            InitializeComponent();
        }
        public themVaCapNhatVoucher(Voucher voucher)
        {
            InitializeComponent();
            textBox1.Text = voucher.MaVC;
            textBox3.Text = voucher.Giam.ToString();
            textBox4.Text = voucher.TenVoucher;
            txtMoTa.Text = voucher.ChiTietVoucher;
            comboBox1.SelectedItem = voucher.Loai;
            dateTimePicker1.Text = voucher.NgayBatDau.ToString();
            dateTimePicker2.Text = voucher.NgayKetThuc.ToString();

        }
        private void textBox5_TextChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                if (textBox1.Text == "" || textBox3.Text == "" || textBox4.Text == "")
                {
                    throw new Exception("Vui lòng nhập đủ thông tin");
                }
                var voucherService = new VoucherService();
                var voucher = new Voucher();
                voucher.MaVC = textBox1.Text;
                voucher.TenVoucher = textBox4.Text;
                voucher.Giam = int.Parse(textBox3.Text);
                voucher.ChiTietVoucher = txtMoTa.Text;
                voucher.Loai = comboBox1.SelectedItem.ToString();
                voucher.NgayBatDau = DateTime.Parse(dateTimePicker1.Text);
                voucher.NgayKetThuc = DateTime.Parse(dateTimePicker1.Text);
                voucherService.addOrUpdate(voucher);
                MessageBox.Show("Thêm thành công");
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Thêm thất bại");
            }
        }

        private void themVaCapNhatVoucher_Load(object sender, EventArgs e)
        {
            comboBox1.Items.Clear();
            comboBox1.Items.Add("Tri Ân");
            comboBox1.Items.Add("Khuyến Mãi");
            comboBox1.Items.Add("Khác");
        }

        private void label7_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}

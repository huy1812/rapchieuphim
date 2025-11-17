using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using BLL;
using DAL;

namespace RapPhim
{
    public partial class qlThongKe : UserControl
    {
        private ThongKeService tk = new ThongKeService();
        private Rap_Phim_Data db = new Rap_Phim_Data();
        public qlThongKe()
        {
            InitializeComponent();
           
        }

        private void button1_Click(object sender, EventArgs e)
        {
            thongKeTQ2.Visible = true;
            tkPhim2.Visible = false;
            tkSanPham2.Visible = false;
            tkKhachHang2.Visible = false;
        }

      
        private void button2_Click(object sender, EventArgs e)
        {
            thongKeTQ2.Visible = false;
            tkPhim2.Visible = false;
            tkSanPham2.Visible = false;
            tkKhachHang2.Visible = true;
        }


        private void button4_Click(object sender, EventArgs e)
        {
            thongKeTQ2.Visible = false;
            tkPhim2.Visible = false;
            tkSanPham2.Visible = true;
            tkKhachHang2.Visible = false;
        }

        private void button3_Click(object sender, EventArgs e)
        {
            thongKeTQ2.Visible = false;
            tkPhim2.Visible = true;
            tkSanPham2.Visible = false;
            tkKhachHang2.Visible = false;
        }


        private void thongKeTQ2_Load(object sender, EventArgs e)
        {

        }

        private void tkKhachHang2_Load(object sender, EventArgs e)
        {
            tkKhachHang2.hiethi();
        }

        private void tkPhim2_Load(object sender, EventArgs e)
        {
            tkPhim2.LoadComboBoxData();
        }

        private void tkSanPham2_Load(object sender, EventArgs e)
        {
            tkSanPham2.hienThi();
        }
    }
}


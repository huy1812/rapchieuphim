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
    public partial class tkKhachHang : UserControl
    {
        private readonly KhachHangService kh = new KhachHangService();

        public tkKhachHang()
        {
            InitializeComponent();
        }
        public void hiethi()
        {
            BindGrid(1, 2025);
            // LoadChartData(1, 2025);
            InitializeComboBoxes();
        }
        public void BindGrid(int month, int year)
        {
 
            var khachHangDetails = kh.GetKhachHangDetailsWithSpendInMonth(month, year);
            dgvDTL.DataSource = khachHangDetails;
            dgvDTL.Columns["STT"].HeaderText = "STT";
            dgvDTL.Columns["HoTen"].HeaderText = "Họ Tên";
            dgvDTL.Columns["DiemTichLuy"].HeaderText = "Điểm Tích Lũy";
            dgvDTL.Columns["TotalSpend"].HeaderText = "Số Tiền Đã Chi Tiêu";
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void dgvDTL_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
        private void InitializeComboBoxes()
        {
            cmbYear.Items.Clear();
            for (int year = 2000; year <= DateTime.Now.Year; year++)
            {
                cmbYear.Items.Add(year);
            }
            cmbYear.SelectedItem = DateTime.Now.Year;
            cmbMonth.Items.Clear();
            for (int month = 1; month <= 12; month++)
            {
                cmbMonth.Items.Add(month);
            }
            cmbMonth.SelectedItem = DateTime.Now.Month;
        }
        private void btnTim_Click(object sender, EventArgs e)
        {
            if (cmbYear.SelectedItem != null && cmbMonth.SelectedItem != null)
            {
                int year = (int)cmbYear.SelectedItem;
                int month = (int)cmbMonth.SelectedItem;
                BindGrid(month, year);
                LoadChartData(month, year);
            }
            else
            {
                MessageBox.Show("Vui lòng chọn năm và tháng.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
        public void LoadChartData(int month, int year)
        {
            var dailyCustomerCounts = kh.GetDailyCustomerCountsInMonth(month, year);
            chart1.Series.Clear();
            var series = new Series
            {
                Name = "DailyCustomerCount",
                Color = System.Drawing.Color.Blue,
                ChartType = SeriesChartType.Spline
            };
            foreach (var item in dailyCustomerCounts)
            {
                series.Points.AddXY(item.Day, item.CustomerCount);
            }
            chart1.Series.Add(series);
            chart1.Titles.Clear();
            chart1.Titles.Add($"Mật độ khách hàng trong tháng {month}/{year}");


            chart1.ChartAreas[0].AxisX.Title = "Ngày";
            chart1.ChartAreas[0].AxisY.Title = "Số lượng khách hàng";
            chart1.ChartAreas[0].AxisX.Interval = 1; 
            chart1.ChartAreas[0].AxisX.Minimum = 1;
            chart1.ChartAreas[0].AxisX.Maximum = DateTime.DaysInMonth(year, month);
            chart1.ChartAreas[0].AxisY.Minimum = 0;
        }

        private void tkKhachHang_Load(object sender, EventArgs e)
        {

        }
    }
    }

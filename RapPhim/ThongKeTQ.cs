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
    public partial class ThongKeTQ : UserControl
    {
        private ThongKeService tk = new ThongKeService();
        private Rap_Phim_Data db = new Rap_Phim_Data();
        public ThongKeTQ()
        {
            InitializeComponent();
            InitializeComboBoxes();
        }
        private void InitializeComboBoxes()
        {
            cmb1.Items.Clear();
            cmb1.Items.Add("Tháng");
            cmb1.Items.Add("Năm");       
            cmbYear.Items.Clear();
            for (int year = DateTime.Now.Year; year >= 2000; year--)
            {
                cmbYear.Items.Add(year);
            }
            cmbYear.SelectedIndex = 0; 

            UpdateComboBox2();
        }
        private void UpdateComboBox2()
        {
            cmb2.Items.Clear();
            cmb2.Enabled = false; 
            if (cmb1.SelectedItem != null)
            {
                if (cmb1.SelectedItem.ToString() == "Năm")
                {
                    cmb2.Visible = false;
                }
                else if (cmb1.SelectedItem.ToString() == "Tháng")
                {
                    cmb2.Visible = true; 
                    cmb2.Enabled = true; 
                    for (int month = 1; month <= 12; month++)
                    {
                        cmb2.Items.Add(month);
                    }
                    cmb2.SelectedIndex = 0;
                }
            }
        }
        private void Tim_Click(object sender, EventArgs e)
        {
            DateTime fromDate = DateTime.MinValue, toDate = DateTime.MinValue;
            if (cmb1.SelectedItem != null)
            {
                int selectedYear = (int)cmbYear.SelectedItem;

                if (cmb1.SelectedItem.ToString() == "Tháng")
                {
                    int month = (int)cmb2.SelectedItem;
                    fromDate = new DateTime(selectedYear, month, 1);
                    toDate = fromDate.AddMonths(1).AddDays(-1);
                }
                else if (cmb1.SelectedItem.ToString() == "Năm")
                {
                    fromDate = new DateTime(selectedYear, 1, 1);
                    toDate = new DateTime(selectedYear, 12, 31);
                }

                int totalIncome = tk.GetTotalIncome(fromDate, toDate);
                int totalExpenses = tk.GetTotalHDNP(fromDate, toDate) + tk.GetTotalHDNSP(fromDate, toDate) + tk.GetTotalChiPhiLoi(fromDate, toDate);

                // Cập nhật biểu đồ doanh thu và chi phí
                chart1.Series.Clear();
                Series seriesIncome = new Series("Doanh Thu")
                {
                    ChartType = SeriesChartType.Column,
                    Color = Color.Green
                };
                Series seriesExpenses = new Series("Chi Phí")
                {
                    ChartType = SeriesChartType.Column,
                    Color = Color.Red
                };

                bool hasData = false;

                if (totalIncome > 0)
                {
                    seriesIncome.Points.AddXY("Doanh Thu", totalIncome);
                    hasData = true;
                }
                if (totalExpenses > 0)
                {
                    seriesExpenses.Points.AddXY("Chi Phí", totalExpenses);
                    hasData = true;
                }

                if (hasData)
                {
                    chart1.Series.Add(seriesIncome);
                    chart1.Series.Add(seriesExpenses);
                    chart1.Titles.Clear();
                    chart1.Titles.Add("Biểu Đồ Doanh Thu & Chi Phí");
                }
                else
                {
                    chart1.Titles.Clear();
                    chart1.Titles.Add("Không có dữ liệu để hiển thị");
                }

                lblDoanhThu.Text = $"Doanh Thu: {totalIncome} VND";
                lblChiPhi.Text = $"Chi Phí: {totalExpenses} VND";

                int productIncome = tk.GetProductIncome(fromDate, toDate);
                int ticketIncome = tk.GetTicketIncome(fromDate, toDate);


                chart.Series.Clear();

                // Tạo Series cho Thu Nhập Sản Phẩm
                Series seriesProductIncome = new Series("Sản Phẩm")
                {
                    ChartType = SeriesChartType.Column, // Đổi từ Pie sang Column
                    IsValueShownAsLabel = true, // Hiển thị giá trị trên biểu đồ
                    Color = Color.Red // Cài màu cho phần Sản Phẩm
                };

                // Tạo Series cho Thu Nhập Vé
                Series seriesTicketIncome = new Series("Thu Nhập Vé")
                {
                    ChartType = SeriesChartType.Column, // Đổi từ Pie sang Column
                    IsValueShownAsLabel = true, // Hiển thị giá trị trên biểu đồ
                    Color = Color.Orange // Cài màu cho phần Vé
                };

          

                if (productIncome > 0)
                {
                    seriesProductIncome.Points.AddXY("", productIncome);
                    hasData = true;
                }
                if (ticketIncome > 0)
                {
                    seriesTicketIncome.Points.AddXY("", ticketIncome);
                    hasData = true;
                }

                if (hasData)
                {
                    chart.Series.Add(seriesProductIncome);
                    chart.Series.Add(seriesTicketIncome);
                    chart.Titles.Clear();
                    chart.Titles.Add("Cơ Cấu Doanh Thu");
                }
                else
                {
                    chart.Titles.Clear();
                    chart.Titles.Add("Không có dữ liệu để hiển thị");
                }
                chart.ChartAreas[0].AxisX.Title = "";
                chart.ChartAreas[0].AxisY.Title = "Giá Trị (VND)";
                // Cập nhật biểu đồ chi phí
                chart3.Series.Clear();

                Series seriesExpensesPie = new Series("Chi Phí")
                {
                    ChartType = SeriesChartType.Pie,
                    IsValueShownAsLabel = true,
                };

                int totalHDNP = tk.GetTotalHDNP(fromDate, toDate);
                int totalHDNSP = tk.GetTotalHDNSP(fromDate, toDate);
                int totalChiPhiLoi = tk.GetTotalChiPhiLoi(fromDate, toDate);

                hasData = false;

                if (totalHDNP > 0)
                {
                    seriesExpensesPie.Points.AddXY("Chi Phí Nhập Phim", totalHDNP);
                    hasData = true;
                }
                if (totalHDNSP > 0)
                {
                    seriesExpensesPie.Points.AddXY("Chi Phí Nhập Sản Phẩm", totalHDNSP);
                    hasData = true;
                }

                if (totalChiPhiLoi > 0)
                {
                    seriesExpensesPie.Points.AddXY("Chi Phí Lỗi", totalChiPhiLoi);
                    hasData = true;
                }

                if (hasData)
                {
                    chart3.Series.Add(seriesExpensesPie);
                    chart3.Titles.Clear();
                    chart3.Titles.Add("Cơ Cấu Chi Phí");
                }
                else
                {
                    chart3.Titles.Clear();
                    chart3.Titles.Add("Không có dữ liệu để hiển thị");
                }
            }
            else
            {
                MessageBox.Show("Please select an option in the first combobox.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void cmb1_SelectedIndexChanged(object sender, EventArgs e)
        {
            UpdateComboBox2();
        }

       
    }
}

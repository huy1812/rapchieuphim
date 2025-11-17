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
    public partial class tkPhim : UserControl
    {
        public tkPhim()
        {
            InitializeComponent();
        }
        private readonly HoaDonService hoaDonService = new HoaDonService();

        public void LoadComboBoxData()
        {
            cbMonth.Items.Clear();
            cbMonth.Items.AddRange(Enumerable.Range(1, 12).Cast<object>().ToArray());
            cbMonth.SelectedIndex = 0; 
            cbYear.Items.Clear();
            for (int year = DateTime.Now.Year; year >= DateTime.Now.Year - 50; year--)
            {
                cbYear.Items.Add(year);
            }
            cbYear.SelectedIndex = 0; // Set default selection to the current year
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
                var movieTicketSales = hoaDonService.GetMovieTicketSalesByMonthYear(month, year);
                dgvPhim.DataSource = movieTicketSales;
            }
            else
            {
                var movieTicketSales = hoaDonService.GetMovieTicketSalesByYear(year);
                dgvPhim.DataSource = movieTicketSales;
            }
        }
    }
}

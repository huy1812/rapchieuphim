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
    public partial class fDatVe : Form
    {

        public SuatChieu suatChieu;
        private List<Button> seatButtons;
        public static int soGhe;
        public fDatVe()
        {
            InitializeComponent();
            thanhToanHoaDon1.Visible = false;
        }
        public fDatVe(SuatChieu suatChieu)
        {
            InitializeComponent();
            this.suatChieu = suatChieu;
            seatButtons = new List<Button>();
            thanhToanHoaDon1.Visible = false;
            InitializeSeatButtons();
            MessageBox.Show(suatChieu.MaSC.ToString());
            thanhToanHoaDon1.suatChieu = suatChieu;
        }
        private void InitializeSeatButtons()
        {
            using (var context = new Rap_Phim_Data())
            {
                var gheTheoSuatChieuList = context.GheTheoSuatChieux
                    .Where(g => g.MaSC == suatChieu.MaSC)
                    .ToList();
                for (int i = 1; i <= 100; i++)
                {
                    Button seatButton = this.Controls.Find($"button{i}", true).FirstOrDefault() as Button;
                    if (seatButton != null)
                    {
                        var ghe = gheTheoSuatChieuList.FirstOrDefault(g => g.MaGhe == i);
                        if (ghe != null)
                        {
                            if (ghe.TinhTrang == true)
                            {
                                seatButton.BackColor = Color.Red;
                                seatButton.Enabled = false;
                            }
                            else
                            {
                                seatButton.BackColor = SystemColors.Control;
                                seatButton.Enabled = true;
                                seatButton.Click += SeatButton_Click;
                            }
                            seatButtons.Add(seatButton);
                        }
                    }
                }
            }
        }
        private void SeatButton_Click(object sender, EventArgs e)
        {
            Button clickedButton = sender as Button;
            if (clickedButton.BackColor == Color.Yellow)
            {
                clickedButton.BackColor = SystemColors.Control;
            }
            else
            {
                clickedButton.BackColor = Color.Yellow;
            }
        }

        private void label13_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void fDatVe_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
           
        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            List<string> selectedSeats = seatButtons
        .Where(b => b.BackColor == Color.Yellow)
        .Select(b => b.Text)
        .ToList();
            using (var context = new Rap_Phim_Data())
            {
                foreach (var seatButton in seatButtons)
                {
                    if (seatButton.BackColor == Color.Yellow)
                    {
                        seatButton.BackColor = Color.Red;
                        seatButton.Enabled = false;
                        string seatNumberText = new string(seatButton.Text.Where(char.IsDigit).ToArray());
                        int seatNumber = int.Parse(seatNumberText);
                        var ghe = context.GheTheoSuatChieux
                            .FirstOrDefault(g => g.MaGhe == seatNumber && g.MaSC == this.suatChieu.MaSC);
                        if (ghe != null)
                        {
                            ghe.TinhTrang = true;
                        }
                        else
                        {

                        }
                    }
                    context.SaveChanges();
                }

                if (selectedSeats.Count > 0)
                {
                    string cacGhe = string.Join(", ", selectedSeats);
                    thanhToanHoaDon1.soGhe = selectedSeats.Count;
                    thanhToanHoaDon1.soGheDaChon = cacGhe;
                    MessageBox.Show($"Bạn đã chọn các ghế: {string.Join(", ", selectedSeats)}");
                    thanhToanHoaDon1.Visible = true;
                }
                else
                {
                    MessageBox.Show("Bạn chưa chọn ghế nào.");
                }
            }
        }

        private void btnSeat1_Click(object sender, EventArgs e)
        {
            MessageBox.Show(button1.Text);
        }

        private void btnSeat12_Click(object sender, EventArgs e)
        {

        }

        private void thanhToanHoaDon1_Load(object sender, EventArgs e)
        {
        }
    }
}

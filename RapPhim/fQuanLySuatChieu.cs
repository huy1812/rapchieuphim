using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using DAL;
using BLL;
namespace RapPhim
{
    public partial class fQuanLySuatChieu : UserControl
    {
        public fQuanLySuatChieu()
        {
            InitializeComponent();
            toolStripLabel1.ForeColor = Color.IndianRed;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            fThemSuatChieu f = new fThemSuatChieu();
            f.FormClosed += load_FormClosed;
            f.ShowDialog();
        }
        private void load_FormClosed(object sender, FormClosedEventArgs e)
        {
            loadData(); // Gọi phương thức load lại dữ liệu
        }
        private void loadData()
        {
            var suatChieuSer = new SuatChieuService();
            var listSuatChieu = suatChieuSer.getSuatChieu();
            dataGridView1.Rows.Clear();
            foreach (var item in listSuatChieu)
            {
                dataGridView1.Rows.Add(item.MaSC,item.Phim.TieuDe, item.Phim.ThoiLuong, item.ThoiGianBatDau);
            }
        }
        private void loadData(int maPhong)
        {
            dataGridView1.Rows.Clear();
            var suatChieuSer = new SuatChieuService();
            var listSuatChieu = suatChieuSer.getSuatChieu(maPhong);
            foreach (var item in listSuatChieu)
            {
                dataGridView1.Rows.Add(item.MaSC,item.Phim.TieuDe, item.Phim.ThoiLuong, item.ThoiGianBatDau);
            }
        }
        private void fQuanLySuatChieu_Load(object sender, EventArgs e)
        {
            loadData();
        }

        private void toolStripLabel1_Click(object sender, EventArgs e)
        {
            loadData();
            toolStripLabel1.ForeColor = Color.IndianRed;
            toolStripLabel2.ForeColor = Color.Black;
            toolStripLabel3.ForeColor = Color.Black;
            toolStripLabel4.ForeColor = Color.Black;
        }

        private void toolStripLabel2_Click(object sender, EventArgs e)
        {
            loadData(1);
            toolStripLabel1.ForeColor = Color.Black;
            toolStripLabel2.ForeColor = Color.IndianRed;
            toolStripLabel3.ForeColor = Color.Black;
            toolStripLabel4.ForeColor = Color.Black;
        }

        private void toolStripLabel3_Click(object sender, EventArgs e)
        {
            loadData(2);
            toolStripLabel1.ForeColor = Color.Black;
            toolStripLabel2.ForeColor = Color.Black;
            toolStripLabel3.ForeColor = Color.IndianRed;
            toolStripLabel4.ForeColor = Color.Black;
        }

        private void toolStripLabel4_Click(object sender, EventArgs e)
        {
            loadData(3);
            toolStripLabel1.ForeColor = Color.Black;
            toolStripLabel2.ForeColor = Color.Black;
            toolStripLabel3.ForeColor = Color.Black;
            toolStripLabel4.ForeColor = Color.IndianRed;
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            SuatChieuService suatChieuSer = new SuatChieuService();
            if (e.RowIndex >= 0)
            {
                int maSuatChieu = int.Parse(dataGridView1.Rows[e.RowIndex].Cells[0].Value.ToString());
                var suatChieu = suatChieuSer.findSC(maSuatChieu);
                    fDatVe fdv = new fDatVe(suatChieu);
                    fdv.ShowDialog();
            }
        }

        private void toolStrip1_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {

        }
    }
}

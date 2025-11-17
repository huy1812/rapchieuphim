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
    public partial class fSuCo : UserControl
    {
        public fSuCo()
        {
            InitializeComponent();
            dataGridView1.CellFormatting += dataGridView1_CellFormatting;
        }
        public void loadData()
        {
            var loiService = new SuCoService();
            var loiList = loiService.loilist();
            try
            {
                dataGridView1.Rows.Clear();
                foreach (var item in loiList)
                {
                    dataGridView1.Rows.Add(item.TenLoi, item.NgayBaoCao.HasValue ? item.NgayBaoCao.Value.ToString("g") : DateTime.Now.ToString("g"), item.TrangThai);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải dữ liệu: " + ex.Message);
            }

            comboBox1.Items.Clear();
            comboBox1.Items.Add("Chưa xử lý");
            comboBox1.Items.Add("Chờ tiếp nhận");
            comboBox1.Items.Add("Đang xử lý");
            comboBox1.Items.Add("Đã xử lý");
            comboBox1.Items.Add("Tất cả");
            comboBox1.SelectedIndex = 4;
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            SuCoService suCoService = new SuCoService();
            if (e.RowIndex >= 0)
            {
                var tenLoi = dataGridView1.Rows[e.RowIndex].Cells[0].Value.ToString();
                var loi = suCoService.loilist().FirstOrDefault(l => l.TenLoi == tenLoi);
                string trangThai = dataGridView1.Rows[e.RowIndex].Cells[2].Value.ToString(); 

                if (e.ColumnIndex == dataGridView1.Columns[3].Index)
                {
                    Thay_Đổi_Thông_Tin tvcn = new Thay_Đổi_Thông_Tin(loi, trangThai);
                    tvcn.ShowDialog();
                    loadData();
                }
                if (e.ColumnIndex == dataGridView1.Columns[4].Index)
                {
                    suCoService.xoaLoi(loi.MaLoi);
                    loadData();
                }
            }
        }
        private void ComboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            var loiService = new SuCoService();
            var loilist = loiService.loilist();
            var selectedStatus = comboBox1.SelectedItem.ToString();
            dataGridView1.Rows.Clear();
            if (selectedStatus == "Tất cả")
            {
                foreach (var item in loilist)
                {
                    dataGridView1.Rows.Add(item.TenLoi, item.NgayBaoCao, item.TrangThai);
                }
            }
            else
            {
                foreach (var item in loilist)
                {
                    if (item.TrangThai == selectedStatus)
                    {
                        dataGridView1.Rows.Add(item.TenLoi, item.NgayBaoCao, item.TrangThai);
                    }
                }
            }
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }
        private void dataGridView1_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {

            if (e.ColumnIndex == dataGridView1.Columns[2].Index)
            {
                string trangThai = e.Value?.ToString();

                if (trangThai == "Chờ tiếp nhận")
                {
                    e.CellStyle.ForeColor = Color.Red;
                    e.CellStyle.BackColor = Color.White;
                }
                else if (trangThai == "Đã xử lý")
                {
                    e.CellStyle.ForeColor = Color.Green;
                    e.CellStyle.BackColor = Color.White;
                }
                else if (trangThai == "Đã hủy")
                {
                    e.CellStyle.ForeColor = Color.Gray;
                    e.CellStyle.BackColor = Color.White;
                }
                else if (trangThai == "Đang xử lý")
                {
                    e.CellStyle.ForeColor = Color.Goldenrod;
                    e.CellStyle.BackColor = Color.White;
                }
                else
                {
                    e.CellStyle.ForeColor = Color.Black;
                    e.CellStyle.BackColor = Color.White;
                }
            }
        }
        private void button1_Click(object sender, EventArgs e)
        {
            themVaCapNhatLoi tvcn = new themVaCapNhatLoi();
            tvcn.ShowDialog();
            loadData();
        }

    }
}


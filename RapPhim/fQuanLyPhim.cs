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
    public partial class fQuanLyPhim : UserControl
    {
        public void loadData()
        {
            dataGridView1.Rows.Clear();
            var phimService = new PhimService();
            var phimList = phimService.phimList();
            dataGridView1.Rows.Clear();
            foreach(var item in phimList)
            {
                dataGridView1.Rows.Add(item.MaPhim,item.TieuDe,item.TrangThai,item.ThoiLuong);
            }
            comboBox1.Items.Clear();
            comboBox1.Items.Add("Đang Chiếu");
            comboBox1.Items.Add("Sắp Chiếu");
            comboBox1.Items.Add("Dừng Chiếu");
            comboBox1.Items.Add("Tất Cả");
            comboBox1.SelectedIndex = 3;
        }
        public fQuanLyPhim()
        {
            InitializeComponent();
        }
        public void SetupAutoComplete()
        {
            var phimService = new PhimService();
            var phimList = phimService.phimList();
            AutoCompleteStringCollection autoCompleteCollection = new AutoCompleteStringCollection();
            autoCompleteCollection.AddRange(phimList.Select(p => p.TieuDe).ToArray());

            textBox1.AutoCompleteCustomSource = autoCompleteCollection;
            textBox1.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            textBox1.AutoCompleteSource = AutoCompleteSource.CustomSource;
        }
        private void textBox1_Enter(object sender, EventArgs e)
        {
            if (textBox1.Text == "Tìm Kiếm Phim")
            {
                textBox1.Text = string.Empty;
                textBox1.ForeColor = Color.Black;
            }
        }

        private void textBox1_Leave(object sender, EventArgs e)
        {
            if (textBox1.Text == "Tìm Kiếm Phim")
            {
                textBox1.Text = string.Empty;
                textBox1.ForeColor = Color.LightGray;
            }
        }  

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            var phimService = new PhimService();
            var phimList = phimService.phimList();
            var searchText = textBox1.Text.ToLower();
            var filteredList = phimList.Where(p => p.TieuDe.ToLower().Contains(searchText)).ToList();
            dataGridView1.Rows.Clear();
            foreach (var item in filteredList)
            {
                dataGridView1.Rows.Add(item.MaPhim, item.TieuDe, item.TrangThai, item.ThoiLuong);
            }
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            PhimService phimService = new PhimService();
            if (e.RowIndex >= 0)
            {
                int maPhim = int.Parse(dataGridView1.Rows[e.RowIndex].Cells[0].Value.ToString());
                var phim = phimService.findPhim(maPhim);
                
                if (e.ColumnIndex == dataGridView1.Columns[4].Index) {
                    themVaCapNhatPhim tvcn = new themVaCapNhatPhim(phim);
                    tvcn.ShowDialog();
                    loadData();
                }
                if (e.ColumnIndex == dataGridView1.Columns[5].Index)
                    phimService.xoaPhim(maPhim);
                    loadData();
            }
        }
        private void fQuanLyPhim_Load_1(object sender, EventArgs e)
        {
            
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            var phimService = new PhimService();
            var phimList = phimService.phimList();
            var selectedStatus = comboBox1.SelectedItem.ToString();
            dataGridView1.Rows.Clear();
            if (selectedStatus != "Tất Cả")
            {
                phimList = phimList.Where(x => x.TrangThai == selectedStatus).ToList();
            }
            foreach (var item in phimList)
            {
                dataGridView1.Rows.Add(item.MaPhim,item.TieuDe, item.TrangThai, item.ThoiLuong);
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            themVaCapNhatPhim tvcn = new themVaCapNhatPhim();
            tvcn.ShowDialog();
            loadData();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}

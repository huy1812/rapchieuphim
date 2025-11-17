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
    public partial class TaiKhoanNV : Form
    {
        private NhanVienService nv = new NhanVienService();
        private AccountService tk = new AccountService();
        public TaiKhoanNV()
        {
            InitializeComponent();
        }
       

        private void BindGrid(List<NhanVien> dsNv)
        {
            dgvtaiKhoan.Rows.Clear();
            foreach (var nv in dsNv)
            {
                int index = dgvtaiKhoan.Rows.Add();
                dgvtaiKhoan.Rows[index].Cells[0].Value = nv.MaNV;
                dgvtaiKhoan.Rows[index].Cells[1].Value = nv.HoTen;
                dgvtaiKhoan.Rows[index].Cells[2].Value = nv.NgaySinh;
                var taiKhoan = nv.TaiKhoans.FirstOrDefault();
                dgvtaiKhoan.Rows[index].Cells[3].Value = taiKhoan?.TenDangNhap;
                dgvtaiKhoan.Rows[index].Cells[4].Value = taiKhoan?.MatKhau;
               dgvtaiKhoan.Rows[index].Cells[5].Value = nv.ChucVu;
            }
        }
        private void button1_Click(object sender, EventArgs e)
        {
            string tenDangNhap = txtTaiKhoan.Text;
            string matKhau = txtMK.Text;
            int maNV = int.Parse(txtMaNV.Text);

            TaiKhoan taiKhoan = new TaiKhoan
            {
                TenDangNhap = tenDangNhap,
                MatKhau = matKhau,
                MaNV = maNV
            };

            tk.addAcc(taiKhoan);
            LoadNhanVien();
            BindGrid(nv.GetNhanViens());
        }

        private void TaiKhoanNV_Load(object sender, EventArgs e)
        {
            LoadNhanVien();
        }
        private void LoadNhanVien()
        {
            var dsNv = nv.GetNhanViens();
            BindGrid(dsNv);
                 
        }

        private void txtMaNV_TextChanged(object sender, EventArgs e)
        {
            TimKiemNhanVien();
        }
        private void TimKiemNhanVien()
        {
            string maNVText = txtMaNV.Text;
            string hoTenText = txtHoTen.Text;
            if (!string.IsNullOrEmpty(maNVText) || !string.IsNullOrEmpty(hoTenText))
            {
                int? maNV = string.IsNullOrEmpty(maNVText) ? (int?)null : int.Parse(maNVText);
                var ketQua = nv.TimNhanVien(maNV: maNV, hoTen: hoTenText);
                BindGrid(ketQua);
            }
            else
            {
                LoadNhanVien();
            }
        }

        private void dgvtaiKhoan_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && e.RowIndex < dgvtaiKhoan.Rows.Count)
            {
                var row = dgvtaiKhoan.Rows[e.RowIndex];
                txtMaNV.TextChanged -= txtMaNV_TextChanged;
                txtHoTen.TextChanged -= txtHoTen_TextChanged;
                txtMaNV.Text = row.Cells[0].Value.ToString();
                txtHoTen.Text = row.Cells[1].Value.ToString();           
                txtTaiKhoan.Text = row.Cells[3].Value?.ToString();
                txtMK.Text = row.Cells[4].Value?.ToString();
                txtMaNV.TextChanged += txtMaNV_TextChanged;
                txtHoTen.TextChanged += txtHoTen_TextChanged;
            }
        }
        private void ClearSearchFields()
        {
            txtHoTen.Text = string.Empty;
            txtMaNV.Text = string.Empty;
            txtTaiKhoan.Text = string.Empty;
            txtMK.Text = string.Empty;
        }
        private void txtHoTen_TextChanged(object sender, EventArgs e)
        {
            TimKiemNhanVien();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            ClearSearchFields();
        }

        private void label2_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}

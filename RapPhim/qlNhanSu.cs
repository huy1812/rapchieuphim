using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.Entity.Validation;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using BLL;
using DAL;

namespace RapPhim
{
    public partial class qlNhanSu : UserControl
    {
        private NhanVienService nv = new NhanVienService();


        public qlNhanSu()
        {
            InitializeComponent();
        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void label8_Click(object sender, EventArgs e)
        {

        }
        public void LoadNhanVien()
        {
            var dsNv = nv.GetNhanViens();
            BindGrid(dsNv);
            dtpNgaySinh.CustomFormat = " ";
            dtpNgaySinh.Format = DateTimePickerFormat.Custom;
            dtpNgayVaoLam.CustomFormat = " ";
            dtpNgayVaoLam.Format = DateTimePickerFormat.Custom;
        }
        private void BindGrid(List<NhanVien> dsNv)
        {
            dgvNhanVien.Rows.Clear();
            foreach (var nv in dsNv)
            {
                int index = dgvNhanVien.Rows.Add();
                dgvNhanVien.Rows[index].Cells[0].Value = nv.MaNV;
                dgvNhanVien.Rows[index].Cells[1].Value = nv.HoTen;
                dgvNhanVien.Rows[index].Cells[2].Value = nv.NgaySinh;
                dgvNhanVien.Rows[index].Cells[3].Value = nv.GioiTinh;
                dgvNhanVien.Rows[index].Cells[5].Value = nv.SoDienThoai;
                dgvNhanVien.Rows[index].Cells[4].Value = nv.Email;
                dgvNhanVien.Rows[index].Cells[6].Value = nv.Luong;
                dgvNhanVien.Rows[index].Cells[7].Value = nv.ChucVu;
                dgvNhanVien.Rows[index].Cells[8].Value = nv.NgayVaoLam;
            }
        }

        private NhanVien GetNhanVienFromInput(bool isUpdate = false)
        {
            // Kiểm tra các trường bắt buộc không được để trống
            if (string.IsNullOrEmpty(txtMaNV.Text) || string.IsNullOrEmpty(txtHoTen.Text) ||
                string.IsNullOrEmpty(txtEmail.Text) || string.IsNullOrEmpty(txtSoDienThoai.Text) ||
                string.IsNullOrEmpty(txtLuong.Text) || cmbChucVu.SelectedItem == null)
            {
                throw new InvalidOperationException("Vui lòng nhập đủ thông tin.");
            }
            if (!int.TryParse(txtMaNV.Text, out int maNV))
            {
                throw new InvalidOperationException("Nhập sai định dạng mã nhân viên.");
            }

            if (!int.TryParse(txtLuong.Text, out int luong))
            {
                throw new InvalidOperationException("Nhập sai định dạng lương");
            }
            string gioiTinh = rbNam.Checked ? "Nam" : rbNu.Checked ? "Nữ" : throw new InvalidOperationException("Vui lòng chọn giới tính");
            byte[] anhNv = null;
            if (pictureBox1.Image != null)
            {
                using (MemoryStream ms = new MemoryStream())
                {
                    pictureBox1.Image.Save(ms, pictureBox1.Image.RawFormat);
                    anhNv = ms.ToArray();
                }
            }
            return new NhanVien
            {
                MaNV = isUpdate ? maNV : int.Parse(txtMaNV.Text),
                HoTen = txtHoTen.Text,
                NgaySinh = dtpNgaySinh.Value,
                GioiTinh = rbNam.Checked ? "Nam" : "Nữ",
                Email = txtEmail.Text,
                SoDienThoai = txtSoDienThoai.Text,
                Luong = int.Parse(txtLuong.Text),
                ChucVu = cmbChucVu.SelectedItem.ToString(),
                NgayVaoLam = dtpNgayVaoLam.Value,
                AnhNV = anhNv
            };
        }

        private void btnCapNhat_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgvNhanVien.CurrentRow != null)
                {
                    NhanVien nhanVien = GetNhanVienFromInput(isUpdate: true);
                    nhanVien.MaNV = (int)dgvNhanVien.CurrentRow.Cells["MaNV"].Value;
                    nv.UpdateNhanVien(nhanVien);
                    MessageBox.Show("Cập nhật nhân viên thành công");
                    LoadNhanVien();
                    Default();
                }
                else
                {
                    MessageBox.Show("Vui lòng chọn một nhân viên để cập nhật.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi: {ex.Message}");
            }
        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void btnTim_Click(object sender, EventArgs e)
        {
            string hoTen = txtHoTen.Text;
            int? maNV = string.IsNullOrEmpty(txtMaNV.Text) ? (int?)null : int.Parse(txtMaNV.Text);
            string email = txtEmail.Text;
            string sdt = txtSoDienThoai.Text;
            string gioiTinh = rbNam.Checked ? "Nam" : rbNu.Checked ? "Nữ" : null;
            string chucvu = cmbChucVu.SelectedItem?.ToString();

            var ketQua = nv.TimNhanVien(hoTen, maNV, email, sdt, gioiTinh, chucvu);
            BindGrid(ketQua);
            ClearSearchFields();
        }

        private void groupBox2_Enter(object sender, EventArgs e)
        {

        }
        private void ClearSearchFields()
        {
            txtHoTen.Text = string.Empty;
            txtMaNV.Text = string.Empty;
            txtEmail.Text = string.Empty;
            txtSoDienThoai.Text = string.Empty;
            rbNam.Checked = false;
            rbNu.Checked = false;
            txtLuong.Text = string.Empty;
            cmbChucVu.SelectedIndex = -1;
            dtpNgaySinh.CustomFormat = " ";
            dtpNgaySinh.Format = DateTimePickerFormat.Custom;
            dtpNgayVaoLam.CustomFormat = " ";
            dtpNgayVaoLam.Format = DateTimePickerFormat.Custom;
        }
        private void btnClear_Click(object sender, EventArgs e)
        {
            LoadNhanVien();
            ClearSearchFields();
        }

        private void dtpNgaySinh_ValueChanged(object sender, EventArgs e)
        {
            dtpNgaySinh.Format = DateTimePickerFormat.Short;
        }

        private void dtpNgayVaoLam_ValueChanged(object sender, EventArgs e)
        {
            dtpNgayVaoLam.Format = DateTimePickerFormat.Short;
        }

        private void txtMaNV_TextChanged(object sender, EventArgs e)
        {
            timMahoTen();
        }
        private void timMahoTen()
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
        private void txtHoTen_TextChanged(object sender, EventArgs e)
        {
            timMahoTen();
        }

        private void btnTaoTK_Click(object sender, EventArgs e)
        {

        }
        private void Default()
        {
            txtMaNV.Text = "";
            txtHoTen.Text = "";
            dtpNgaySinh.Value = DateTime.Now;
            rbNam.Checked = false;
            rbNu.Checked = false;
            txtEmail.Text = "";
            txtSoDienThoai.Text = "";
            txtLuong.Text = "";
            cmbChucVu.SelectedIndex = -1;
            dtpNgayVaoLam.Value = DateTime.Now;
            pictureBox1.Image = null;
        }
        private void btnThem_Click_1(object sender, EventArgs e)
        {
            try
            {
                NhanVien nhanVienMoi = GetNhanVienFromInput();
                nv.AddNhanVien(nhanVienMoi);
                MessageBox.Show("Thêm nhân viên thành công");
                Default();
                LoadNhanVien();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnTaoTK_Click_1(object sender, EventArgs e)
        {
            Form taotk = new TaiKhoanNV();
            taotk.Show();
        }

        private void btnCapNhat_Click_1(object sender, EventArgs e)
        {
            try
            {
                if (dgvNhanVien.CurrentRow != null)
                {
                    NhanVien nhanVien = GetNhanVienFromInput(isUpdate: true);
                    nhanVien.MaNV = (int)dgvNhanVien.CurrentRow.Cells["MaNV"].Value;
                    nhanVien.HoTen = dgvNhanVien.CurrentRow.Cells["HoTen"].Value.ToString();
                    if (nhanVien.AnhNV == null)
                    {
                        nhanVien.AnhNV = nv.GetNhanVien(nhanVien.MaNV).AnhNV;
                    }
                    nv.UpdateNhanVien(nhanVien);
                    MessageBox.Show("Cập nhật nhân viên thành công");
                    LoadNhanVien();
                    Default();
                }
                else
                {
                    MessageBox.Show("Vui lòng chọn một nhân viên để cập nhật.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi: {ex.Message}");
            }
        }

        private void btnXoa_Click_1(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtMaNV.Text))
            {
                MessageBox.Show("Vui lòng chọn nhân viên cần xóa.");
                return;
            }
            // Xác nhận trước khi xóa
            var confirm = MessageBox.Show(
                $"Bạn có chắc muốn xóa nhân viên mã {txtMaNV.Text}?\nHành động này không thể hoàn tác.",
                "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (confirm != DialogResult.Yes) return;
            try
            {
                nv.DeleteNhanVien(int.Parse(txtMaNV.Text));
                MessageBox.Show("Xóa nhân viên thành công.");
                LoadNhanVien();
                Default();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnTim_Click_1(object sender, EventArgs e)
        {
            string hoTen = txtHoTen.Text;
            int? maNV = string.IsNullOrEmpty(txtMaNV.Text) ? (int?)null : int.Parse(txtMaNV.Text);
            string email = txtEmail.Text;
            string sdt = txtSoDienThoai.Text;
            string gioiTinh = rbNam.Checked ? "Nam" : rbNu.Checked ? "Nữ" : null;
            string chucvu = cmbChucVu.SelectedItem?.ToString();

            var ketQua = nv.TimNhanVien(hoTen, maNV, email, sdt, gioiTinh, chucvu);
            BindGrid(ketQua);
            ClearSearchFields();
        }

        private void dgvNhanVien_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && e.RowIndex < dgvNhanVien.Rows.Count)
            {
                var row = dgvNhanVien.Rows[e.RowIndex];
                txtMaNV.TextChanged -= txtMaNV_TextChanged;
                txtHoTen.TextChanged -= txtHoTen_TextChanged;
                txtMaNV.Text = row.Cells[0].Value.ToString();
                txtHoTen.Text = row.Cells[1].Value.ToString();
                dtpNgaySinh.Value = (DateTime)row.Cells[2].Value;
                if (row.Cells[3].Value.ToString() == "Nam")
                {
                    rbNam.Checked = true;
                }
                else
                {
                    rbNu.Checked = true;
                }
                txtEmail.Text = row.Cells[4].Value.ToString();
                txtSoDienThoai.Text = row.Cells[5].Value.ToString();
                txtLuong.Text = row.Cells[6].Value.ToString();
                cmbChucVu.Text = row.Cells[7].Value.ToString();
                dtpNgayVaoLam.Value = (DateTime)row.Cells[8].Value;

                byte[] anhNv = nv.GetNhanVien((int)row.Cells[0].Value).AnhNV;
                if (anhNv != null && anhNv.Length > 0)
                {
                    using (MemoryStream ms = new MemoryStream(anhNv))
                    {
                        pictureBox1.Image = Image.FromStream(ms);
                    }
                }
                else
                {
                    pictureBox1.Image = null;
                }
                txtMaNV.TextChanged += txtMaNV_TextChanged;
                txtHoTen.TextChanged += txtHoTen_TextChanged;
            }
        }

        private void btntai_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog
            {
                Title = "Chọn ảnh nhân viên",
                Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp",
                InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.MyPictures)
            };

            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                string selectedFilePath = openFileDialog.FileName;
                try
                {
                    pictureBox1.Image = Image.FromFile(selectedFilePath);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Lỗi khi tải ảnh: {ex.Message}");
                }
            }
        }

        private void qlNhanSu_Load(object sender, EventArgs e)
        {

        }

        private void dtpNgaySinh_ValueChanged_1(object sender, EventArgs e)
        {
            dtpNgaySinh.Format = DateTimePickerFormat.Short;
        }

        private void dtpNgayVaoLam_ValueChanged_1(object sender, EventArgs e)
        {
            dtpNgayVaoLam.Format = DateTimePickerFormat.Short;
        }

        private void btnClear_Click_1(object sender, EventArgs e)
        {
            LoadNhanVien();
            ClearSearchFields();
        }

        private void groupBox1_Enter_1(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

    }
}

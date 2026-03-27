using System;
using System.Configuration;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net.Mail;
using System.Threading.Tasks;
using System.Windows.Forms;
using BLL;
using System.Collections.Generic;
namespace RapPhim
{
    public partial class fVoucher : UserControl
    {
        public fVoucher()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            themVaCapNhatVoucher themVaCapNhatVoucher = new themVaCapNhatVoucher();
            themVaCapNhatVoucher.ShowDialog();
            loadData();
        }

        public void loadData()
        {
            dataGridView1.Rows.Clear(); // chỉ gọi 1 lần
            var voucherService = new VoucherService();
            var voucherList = voucherService.GetVoucher();
            foreach (var item in voucherList)
            {
                dataGridView1.Rows.Add(item.MaVC, item.TenVoucher, item.Giam, item.ChiTietVoucher, item.NgayBatDau, item.NgayKetThuc);
            }
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        public void SetupAutoComplete()
        {
            var voucherSer = new VoucherService();
            var voucherList = voucherSer.GetVoucher();
            AutoCompleteStringCollection autoCompleteCollection = new AutoCompleteStringCollection();
            autoCompleteCollection.AddRange(voucherList.Select(p => p.MaVC).ToArray());

            textBox1.AutoCompleteCustomSource = autoCompleteCollection;
            textBox1.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            textBox1.AutoCompleteSource = AutoCompleteSource.CustomSource;
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            var voucher = new VoucherService();
            var voucherList = voucher.GetVoucher();
            var searchText = textBox1.Text.ToLower();
            var filteredList = voucherList.Where(p => p.MaVC.ToLower().Contains(searchText)).ToList();
            dataGridView1.Rows.Clear();
            foreach (var item in filteredList)
            {
                dataGridView1.Rows.Add(item.MaVC, item.TenVoucher, item.Giam, item.ChiTietVoucher, item.NgayBatDau, item.NgayKetThuc);
            }
        }

        private void textBox1_Enter(object sender, EventArgs e)
        {
            if (textBox1.Text == "Tìm Kiếm Voucher")
            {
                textBox1.Text = string.Empty;
                textBox1.ForeColor = Color.Black;
            }
        }

        private void textBox1_Leave(object sender, EventArgs e)
        {
            if (textBox1.Text == "Tìm Kiếm Voucher")
            {
                textBox1.Text = string.Empty;
                textBox1.ForeColor = Color.LightGray;
            }
        }

        private async void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            VoucherService voucherService = new VoucherService();
            KhachHangService khachHangService = new KhachHangService();

            if (e.RowIndex >= 0)
            {
                string maVC = dataGridView1.Rows[e.RowIndex].Cells[0].Value.ToString();
                var voucher = voucherService.GetVoucherById(maVC);

                if (e.ColumnIndex == dataGridView1.Columns[6].Index)
                {
                    themVaCapNhatVoucher tvcn = new themVaCapNhatVoucher(voucher);
                    tvcn.ShowDialog();
                    loadData();
                }

                if (e.ColumnIndex == dataGridView1.Columns[7].Index)
                {
                    // Đọc credentials từ App.config - không hardcode trong source code
                    string fromEmail = ConfigurationManager.AppSettings["GmailFrom"];
                    string fromPassword = ConfigurationManager.AppSettings["GmailAppPassword"];

                    if (string.IsNullOrEmpty(fromEmail) || string.IsNullOrEmpty(fromPassword))
                    {
                        MessageBox.Show("Chưa cấu hình email trong App.config.", "Lỗi cấu hình", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    var emailList = khachHangService.layEmail()
                        .Where(email => !string.IsNullOrEmpty(email))
                        .ToList();

                    if (emailList.Count == 0)
                    {
                        MessageBox.Show("Không có email khách hàng nào để gửi.");
                        return;
                    }

                    string subject = "Voucher giảm giá từ Rạp Phim";
                    string body = $"Mã voucher của bạn là: {maVC}";

                    // Gửi async để không đơ UI
                    await Task.Run(() =>
                    {
                        var errors = new List<string>();
                        foreach (var email in emailList)
                        {
                            try
                            {
                                var fromAddress = new MailAddress(fromEmail);
                                var toAddress = new MailAddress(email);
                                using (var smtp = new SmtpClient
                                {
                                    Host = "smtp.gmail.com",
                                    Port = 587,
                                    EnableSsl = true,
                                    DeliveryMethod = SmtpDeliveryMethod.Network,
                                    UseDefaultCredentials = false,
                                    Credentials = new System.Net.NetworkCredential(fromAddress.Address, fromPassword)
                                })
                                using (var message = new MailMessage(fromAddress, toAddress)
                                {
                                    Subject = subject,
                                    Body = body
                                })
                                {
                                    smtp.Send(message);
                                }
                            }
                            catch (Exception ex)
                            {
                                errors.Add($"{email}: {ex.Message}");
                            }
                        }
                        if (errors.Count > 0)
                        {
                            string errorMsg = string.Join("\n", errors);
                            System.Windows.Forms.MessageBox.Show(
                                $"Một số email gửi thất bại:\n{errorMsg}",
                                "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        }
                    });

                    MessageBox.Show("Mã Voucher đã được gửi đến tất cả các khách hàng.");
                }
                loadData();
            }
        }
    }
}

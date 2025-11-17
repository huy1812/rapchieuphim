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
namespace GUI_RapPhim
{
    public partial class fLogin : Form
    {
        public fLogin()
        {
            InitializeComponent();
        }
        public static NhanVien nv;
        AccountService accountService = new AccountService();
        private void btnLogin_Click(object sender, EventArgs e)
        {
            try
            {
                if (txtUsername.Text == "" || txtPassword.Text == "")
                {
                    throw new Exception("Vui lòng nhập đầy đủ thông tin đăng nhập");
                }
                if (accountService.Login(txtUsername.Text, txtPassword.Text))
                {
                MessageBox.Show("Đăng nhập thành công");
                    int i;
                    if (accountService.adminOrUser(txtUsername.Text))
                        i = 1;
                    else
                        i = 0;
                    var nv1 = accountService.findAcc(txtUsername.Text).NhanVien;
                    nv = nv1;
                    fQuanLyRapPhim fQuanLyRapPhim = new fQuanLyRapPhim(i,nv1);
                    txtUsername.Text = "";
                    txtPassword.Text = "";
                    fQuanLyRapPhim.Show();
                }
                else
                {
                    MessageBox.Show("Đăng nhập thất bại");
                }
        }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
}

        private void label1_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void label6_Click(object sender, EventArgs e)
        {
            //fSignUp f = new fSignUp();
            //f.Show();
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            txtPassword.PasswordChar = checkBox1.Checked ? '\0' : '*';
        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void txtPassword_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtUsername_TextChanged(object sender, EventArgs e)
        {

        }

        private void fLogin_Load(object sender, EventArgs e)
        {

        }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DAL;

namespace BLL
{
    public class AccountService
    {
        Rap_Phim_Data db = new Rap_Phim_Data();
        public TaiKhoan findAcc(string username)
        {
            return db.TaiKhoans.FirstOrDefault(a => a.TenDangNhap == username);
        }
        public bool Login(string username, string password)
        {
            var account = db.TaiKhoans.FirstOrDefault(a => a.TenDangNhap == username && a.MatKhau == password); ;
            if (account != null)
            {
                return true;
            }
            return false;
        }
        public bool adminOrUser(string username)
        {
            var account = findAcc(username);
            if (account.NhanVien.ChucVu == "Quản Lý")
            {
                return true;
            }
            return false;
        }

        public void Update(int maTK, string text)
        {
            var acc = db.TaiKhoans.FirstOrDefault(a => a.MaTK == maTK);
            acc.MatKhau = text;
            db.SaveChanges();
        }
        public void addAcc(TaiKhoan tk)
        {
            var existingTaiKhoan = db.TaiKhoans.Find(tk.MaTK);
            if (existingTaiKhoan == null)
            {
                db.TaiKhoans.Add(tk);
            }
            else
            {
                db.Entry(existingTaiKhoan).CurrentValues.SetValues(tk);
            }
            db.SaveChanges();
        }
    }
}

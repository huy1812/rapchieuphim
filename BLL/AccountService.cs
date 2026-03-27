using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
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
        /// <summary>Băm chuỗi thành MD5 hex lowercase.</summary>
        public static string HashMD5(string input)
        {
            using (var md5 = MD5.Create())
            {
                byte[] bytes = md5.ComputeHash(Encoding.UTF8.GetBytes(input));
                var sb = new StringBuilder();
                foreach (byte b in bytes)
                    sb.Append(b.ToString("x2"));
                return sb.ToString();
            }
        }

        public bool Login(string username, string password)
        {
            string hashed = HashMD5(password);
            var account = db.TaiKhoans.FirstOrDefault(a => a.TenDangNhap == username && a.MatKhau == hashed);
            return account != null;
        }

        public bool adminOrUser(string username)
        {
            var account = findAcc(username);
            if (account == null) return false;
            return account.NhanVien?.ChucVu == "Quản Lý";
        }

        public void Update(int maTK, string newPassword)
        {
            var acc = db.TaiKhoans.FirstOrDefault(a => a.MaTK == maTK);
            if (acc == null) throw new Exception("Không tìm thấy tài khoản.");
            acc.MatKhau = HashMD5(newPassword);
            db.SaveChanges();
        }
        public void addAcc(TaiKhoan tk)
        {
            // Hash mật khẩu trước khi lưu
            tk.MatKhau = HashMD5(tk.MatKhau);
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

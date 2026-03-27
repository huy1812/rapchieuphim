using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DAL;
namespace BLL
{
    public class NhanVienService
    {
        Rap_Phim_Data db = new Rap_Phim_Data();
        public void Update(NhanVien nv)
        {
            var nhanVien = db.NhanViens.FirstOrDefault(a => a.MaNV == nv.MaNV);
            if (nhanVien == null) throw new Exception($"Không tìm thấy nhân viên mã {nv.MaNV}.");
            nhanVien.AnhNV = nv.AnhNV;
            db.SaveChanges();
        }
        public NhanVien GetNhanVien(int maNV)
        {
            return db.NhanViens.FirstOrDefault(a => a.MaNV == maNV);
        }
        public List<NhanVien> GetNhanViens()
        {
            return db.NhanViens.ToList();
        }
        public void UpdateNhanVien(NhanVien nv)
        {
            var nhanVien = db.NhanViens.FirstOrDefault(a => a.MaNV == nv.MaNV);
            if (nhanVien == null) throw new Exception($"Không tìm thấy nhân viên mã {nv.MaNV}.");
            nhanVien.HoTen = nv.HoTen;
            nhanVien.NgaySinh = nv.NgaySinh;
            nhanVien.GioiTinh = nv.GioiTinh;
            nhanVien.Email = nv.Email;
            nhanVien.SoDienThoai = nv.SoDienThoai;
            nhanVien.Luong = nv.Luong;
            nhanVien.ChucVu = nv.ChucVu;
            nhanVien.NgayVaoLam = nv.NgayVaoLam;
            nhanVien.AnhNV = nv.AnhNV;
            db.SaveChanges();
        }
        public void AddNhanVien(NhanVien nv)
        {
            db.NhanViens.Add(nv);
            db.SaveChanges();
        }
        public void DeleteNhanVien(int maNV)
        {
            {
                using (var transaction = db.Database.BeginTransaction())
                {
                    try
                    {
                        var nhanVien = db.NhanViens.FirstOrDefault(a => a.MaNV == maNV);
                        if (nhanVien == null)
                        {
                            throw new Exception("Không có nhân viên.");
                        }

                        var relatedTaiKhoans = db.TaiKhoans.Where(tk => tk.MaNV == maNV).ToList();
                        foreach (var taiKhoan in relatedTaiKhoans)
                        {
                            db.TaiKhoans.Remove(taiKhoan);
                        }
                        db.NhanViens.Remove(nhanVien);
                        db.SaveChanges();
                        transaction.Commit();
                    }
                    catch (Exception ex)
                    {

                        transaction.Rollback();
                        throw new Exception("Lỗi xảy ra khi xóa.", ex);
                    }
                }
            }
        }
        public List<NhanVien> TimNhanVien(string hoTen = null, int? maNV = null, string email = null, string sdt = null, string gioiTinh = null, string chucvu = null)
        {
            var query = db.NhanViens.AsQueryable();

            if (!string.IsNullOrEmpty(hoTen))
            {
                query = query.Where(nv => nv.HoTen.Contains(hoTen));
            }

            if (maNV.HasValue)
            {
                query = query.Where(nv => nv.MaNV == maNV);
            }

            if (!string.IsNullOrEmpty(email))
            {
                query = query.Where(nv => nv.Email.Contains(email));
            }

            if (!string.IsNullOrEmpty(sdt))
            {
                query = query.Where(nv => nv.SoDienThoai.Contains(sdt));
            }

            if (!string.IsNullOrEmpty(gioiTinh))
            {
                query = query.Where(nv => nv.GioiTinh == gioiTinh);
            }
            if (!string.IsNullOrEmpty(chucvu))
            {
                query = query.Where(nv => nv.ChucVu == chucvu);
            }

            return query.ToList();
        }
    }
}

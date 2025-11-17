using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DAL;

namespace BLL
{
    public class SuCoService
    {
        Rap_Phim_Data db = new Rap_Phim_Data();
        public List<Loi> loilist()
        {
            return db.Lois.ToList();
        }

        public Loi findLoi(int maLoi)
        {
            return db.Lois.Where(p => p.MaLoi == maLoi).FirstOrDefault();
        }
        public void xoaLoi(int maLoi)
        {
            var loi = findLoi(maLoi);
            if (loi != null)
            {
                db.Lois.Remove(loi);
                db.SaveChanges();
            }
        }
        public void themLoi(string TenLoi, string Mota, DateTime NgayBaoCao, string TrangThai, DateTime NgayKetThuc, int ChiPhi, int MaNV, byte[] duongDanAnh)
        {
            var loiMoi = new Loi
            {
                TenLoi = TenLoi,
                MoTa = Mota,
                NgayBaoCao = NgayBaoCao,
                TrangThai = TrangThai,
                NgayKetThuc = NgayKetThuc,
                ChiPhi = ChiPhi,
                MaNV = MaNV,
                AnhLoi = duongDanAnh
            };
            db.Lois.Add(loiMoi);
            db.SaveChanges();
        }

        public void CapNhatLoi(Loi loi)
        {
            var loicapnhat = db.Lois.FirstOrDefault(a => a.MaLoi == loi.MaLoi);
            loicapnhat.TenLoi = loi.TenLoi;
            loicapnhat.MoTa = loi.MoTa;
            loicapnhat.NgayBaoCao = loi.NgayBaoCao;
            loicapnhat.TrangThai = loi.TrangThai;
            loicapnhat.NgayKetThuc = loi.NgayKetThuc;
            loicapnhat.ChiPhi = loi.ChiPhi;
            loicapnhat.MaNV = loi.MaNV;
            loicapnhat.AnhLoi = loi.AnhLoi;
            db.SaveChanges();
        }
    }
}

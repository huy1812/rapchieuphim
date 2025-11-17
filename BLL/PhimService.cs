using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DAL;
namespace BLL
{
    public class PhimService
    {
        Rap_Phim_Data db = new Rap_Phim_Data();
        public List<Phim> phimList()
        {
            return db.Phims.ToList();
        }
        public List<Phim> phimList(string tinhTrang)
        {
            return db.Phims.Where(p => p.TrangThai == "Đang phát hành").ToList();
        }
        public Phim findPhim(string tieuDe)
        {
            return db.Phims.Where(p => p.TieuDe == tieuDe).FirstOrDefault();
        }
        public Phim findPhim(int maphim)
        {
            return db.Phims.Where(p => p.MaPhim == maphim).FirstOrDefault();
        }
        public void xoaPhim(int maPhim)
        {
            var phim = findPhim(maPhim);
            if (phim != null)
            {
                db.Phims.Remove(phim);
                db.SaveChanges();
            }
        }
        public void themPhim(string tieuDe,string moTa, string daoDien, string theLoai, int NPH, string ngonNgu, string quocGia, int thoiLuong, string trailer, DateTime ngayKhoiChieu, string trangThai, int giaNhap, byte[] duongDanAnh)
        {
            var phim = findPhim(tieuDe);
            if(phim != null)
            {
                phim.TieuDe = tieuDe;
                phim.MoTa = moTa;
                phim.TheLoai = theLoai;
                phim.DaoDien = daoDien;
                phim.NamPhatHanh = NPH;
                phim.NgonNgu = ngonNgu;
                phim.QuocGia = quocGia;
                phim.ThoiLuong = thoiLuong;
                phim.LinkTrailer = trailer;
                phim.NgayKhoiChieu = ngayKhoiChieu;
                phim.TrangThai = trangThai;
                phim.GiaNhap = giaNhap;
                phim.AnhPhim = duongDanAnh;
                db.SaveChanges();
            }
            else
            {
                var phimMoi = new Phim();
                phimMoi.TieuDe = tieuDe;
                phimMoi.MoTa = moTa;
                phimMoi.TheLoai = theLoai;
                phimMoi.DaoDien = daoDien;
                phimMoi.NamPhatHanh = NPH;
                phimMoi.NgonNgu = ngonNgu;
                phimMoi.QuocGia = quocGia;
                phimMoi.ThoiLuong = thoiLuong;
                phimMoi.LinkTrailer = trailer;
                phimMoi.NgayKhoiChieu = ngayKhoiChieu;
                phimMoi.TrangThai = trangThai;
                phimMoi.GiaNhap = giaNhap;
                phimMoi.AnhPhim = duongDanAnh;
                db.Phims.Add(phimMoi);
                db.SaveChanges();
            }
        }
    }
}

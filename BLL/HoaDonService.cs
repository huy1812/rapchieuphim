using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DAL;

namespace BLL
{
    public class HoaDonService
    {
        private readonly Rap_Phim_Data db;

        public HoaDonService()
        {
            db = new Rap_Phim_Data();
        }
        public void addHoaDon(HoaDon hoaDon)
        {
            db.HoaDons.Add(hoaDon);
            db.SaveChanges();
        }
        public List<HoaDon> GetHoaDonsByMonthYear(int month, int year)
        {
            return db.HoaDons
                .Where(hd => hd.NgayLapHoaDon.Month == month && hd.NgayLapHoaDon.Year == year)
                .ToList();
        }

        public List<HoaDon> GetHoaDonsByYear(int year)
        {
            return db.HoaDons
                .Where(hd => hd.NgayLapHoaDon.Year == year)
                .ToList();
        }
        public List<ProductSalesInfo> GetProductSalesByMonthYear(int month, int year)
        {
            var result = db.ChiTietHoaDons
                .Where(cthd => cthd.HoaDon.NgayLapHoaDon.Month == month && cthd.HoaDon.NgayLapHoaDon.Year == year)
                .GroupBy(cthd => cthd.MaSP)
                .Select(g => new ProductSalesInfo
                {
                    MaSP = (int)g.Key,
                    TenSP = g.FirstOrDefault().SanPham.TenSanPham,
                    SoLuong = g.Sum(cthd => cthd.SoLuong),
                    DoanhThu = (int)g.Sum(cthd => cthd.TongTien)
                })
                .OrderByDescending(p => p.SoLuong)
                .ToList();

            return result;
        }

        public List<ProductSalesInfo> GetProductSalesByYear(int year)
        {
            var result = db.ChiTietHoaDons
           .Where(cthd => cthd.HoaDon.NgayLapHoaDon.Year == year)
           .GroupBy(cthd => cthd.MaSP)
           .Select(g => new ProductSalesInfo
           {
               MaSP = (int)g.Key,
               TenSP = g.FirstOrDefault().SanPham.TenSanPham,
               SoLuong = g.Sum(cthd => cthd.SoLuong),
               DoanhThu = (int)g.Sum(cthd => cthd.TongTien)
           })
           .OrderByDescending(p => p.SoLuong)
           .ToList();

            return result;
        }
        public List<MovieTicketSalesInfo> GetMovieTicketSalesByMonthYear(int month, int year)
        {
            var result = db.HoaDons
                .Where(hd => hd.NgayLapHoaDon.Month == month && hd.NgayLapHoaDon.Year == year)
                .GroupBy(hd => hd.SuatChieu.Phim.TieuDe)
                .Select(g => new MovieTicketSalesInfo
                {
                    TieuDe = g.Key,
                    SoLuongVe = g.Sum(hd => hd.SoLuongVe),
                    DoanhThu = g.Sum(hd => hd.TongTien)
                })
                .OrderByDescending(p => p.DoanhThu)
                .ToList();

            return result;
        }

        public List<MovieTicketSalesInfo> GetMovieTicketSalesByYear(int year)
        {
            var result = db.HoaDons
                .Where(hd => hd.NgayLapHoaDon.Year == year)
                .GroupBy(hd => hd.SuatChieu.Phim.TieuDe)
                .Select(g => new MovieTicketSalesInfo
                {
                    TieuDe = g.Key,
                    SoLuongVe = g.Sum(hd => hd.SoLuongVe),
                    DoanhThu = g.Sum(hd => hd.TongTien)
                })
                .OrderByDescending(p => p.DoanhThu)
                .ToList();

            return result;
        }


    }
    public class MovieTicketSalesInfo
    {
        public string TieuDe { get; set; }
        public int SoLuongVe { get; set; }
        public decimal DoanhThu { get; set; }
    }
    public class ProductSalesInfo
    {
        public int MaSP { get; set; }
        public string TenSP { get; set; }
        public int SoLuong { get; set; }
        public int DoanhThu { get; set; }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DAL;

namespace BLL
{
    public class KhachHangService
    {
        Rap_Phim_Data db = new Rap_Phim_Data();
        public KhachHang GetKhachHangByEmail(string email)
        {
            return db.KhachHangs.FirstOrDefault(kh => kh.Email == email);
        }
        public void AddKhachHang(KhachHang khachHang)
        {
            db.KhachHangs.Add(khachHang);
            db.SaveChanges();
        }
        public List<KhachHang> GetKhachHang()
        {
            return db.KhachHangs.ToList();
        }
        public List<string> layEmail()
        {
            List<string> list = new List<string>();
            foreach (KhachHang kh in db.KhachHangs)
            {
                list.Add(kh.Email);
            }
            return list;
        }
        public List<KhachHangDetail> GetKhachHangDetailsWithSpendInMonth(int month, int year)
        {
            var khachHangDetails = db.KhachHangs
              .GroupJoin(db.HoaDons.Where(hd => hd.NgayLapHoaDon.Month == month && hd.NgayLapHoaDon.Year == year),
                  kh => kh.MaKH,
                  hd => hd.MaKH,
                  (kh, hoaDons) => new
                  {
                      KhachHang = kh,
                      TotalSpend = hoaDons.Sum(hd => (int?)hd.TongTien) ?? 0
                  })
              .ToList() // Chuyển đổi thành danh sách để sử dụng LINQ to Objects
              .Select((result, index) => new KhachHangDetail
              {
                  STT = index + 1,
                  HoTen = result.KhachHang.HoTen,
                  DiemTichLuy = result.KhachHang.DiemTichLuy,
                  TotalSpend = result.TotalSpend
              })
              .ToList();

            return khachHangDetails;
        }
        public List<DailyCustomerCount> GetDailyCustomerCountsInMonth(int month, int year)
        {
            var dailyCustomerCounts = db.HoaDons
                .Where(hd => hd.NgayLapHoaDon.Month == month && hd.NgayLapHoaDon.Year == year)
                .GroupBy(hd => hd.NgayLapHoaDon.Day)
                .Select(g => new DailyCustomerCount
                {
                    Day = g.Key,
                    CustomerCount = g.Count()
                })
                .ToList();

            return dailyCustomerCounts;
        }
    }


    public class KhachHangDetail
    {
        public int STT { get; set; }
        public string HoTen { get; set; }
        public int DiemTichLuy { get; set; }
        public int TotalSpend { get; set; }
    }



    public class DailyCustomerCount
    {
        public int Day { get; set; }
        public int CustomerCount { get; set; }
    }
}
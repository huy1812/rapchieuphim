using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DAL;

namespace BLL
{
    public class ThongKeService
    {
        private Rap_Phim_Data db;

        public ThongKeService()
        {
            db = new Rap_Phim_Data();
        }

        public int GetTotalIncome(DateTime fromDate, DateTime toDate)
        {
            int? totalIncomeNullable = db.HoaDons
                                         .Where(hd => hd.NgayLapHoaDon >= fromDate && hd.NgayLapHoaDon <= toDate)
                                         .Sum(hd => (int?)hd.TongTien);

            return totalIncomeNullable ?? 0;
        }

        public int GetProductIncome(DateTime fromDate, DateTime toDate)
        {
            int? productIncomeNullable = db.ChiTietHoaDons
                .Where(ct => ct.HoaDon.NgayLapHoaDon >= fromDate && ct.HoaDon.NgayLapHoaDon <= toDate)
                .Sum(ct => (int?)(ct.SoLuong * ct.GiaDonVi));

            return productIncomeNullable ?? 0;
        }

        public int GetTicketIncome(DateTime fromDate, DateTime toDate)
        {
            var ticketIncome = db.HoaDons
                .Where(hd => hd.NgayLapHoaDon >= fromDate && hd.NgayLapHoaDon <= toDate)
                .Select(hd => new
                {
                    hd.SoLuongVe,
                    hd.GiaVe
                })
                .ToList() // Lấy dữ liệu vào danh sách để kiểm tra
                .Sum(hd => hd.SoLuongVe * hd.GiaVe); // Thực hiện tính toán

            return ticketIncome;
        }

        public int GetTotalHDNP(DateTime fromDate, DateTime toDate)
        {
            int? totalHDNP = db.HoaDonNhapPhims
                              .Where(hdnp => hdnp.NgayLapHoaDon >= fromDate && hdnp.NgayLapHoaDon <= toDate)
                              .Sum(hdnp => (int?)hdnp.TongTien);

            return totalHDNP ?? 0;
        }

        public int GetTotalHDNSP(DateTime fromDate, DateTime toDate)
        {
            int? totalHDNSP = db.HoaDonNhapSanPhams
                               .Where(hdns => hdns.NgayLapHoaDon >= fromDate && hdns.NgayLapHoaDon <= toDate)
                               .Sum(hdns => (int?)hdns.TongTien);

            return totalHDNSP ?? 0;
        }

        public int GetTotalChiPhiLoi(DateTime fromDate, DateTime toDate)
        {
            int? totalChiPhiLoi = db.Lois
                                  .Where(loi => loi.NgayKetThuc != null && loi.NgayKetThuc >= fromDate && loi.NgayKetThuc <= toDate)
                                  .Sum(loi => (int?)loi.ChiPhi);

            return totalChiPhiLoi ?? 0;
        }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DAL;
namespace BLL
{
    public class SuatChieuService
    {
        Rap_Phim_Data db = new Rap_Phim_Data();

        public List<SuatChieu> getSuatChieu()
        {
            return db.SuatChieux.ToList();
        }
        public List<SuatChieu> getSuatChieu(int maPhong)
        {
            return db.SuatChieux.Where(x => x.MaPhong == maPhong).ToList();
        }
        public void addSuatChieu(SuatChieu sc)
        {
            db.SuatChieux.Add(sc);
            db.SaveChanges();
        }
        public void deleteSuatChieu(int maSC)
        {
            var sc = db.SuatChieux.Find(maSC);
            db.SuatChieux.Remove(sc);
            db.SaveChanges();
        }
        public SuatChieu findSC(int maSC)
        {
            return db.SuatChieux.Find(maSC);
        }
    }
}

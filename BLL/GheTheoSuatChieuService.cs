using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DAL;
namespace BLL
{
    public class GheTheoSuatChieuService
    {
        Rap_Phim_Data db = new Rap_Phim_Data();
        public List<GheTheoSuatChieu> gheTheoSuatChieus()
        {
            return db.GheTheoSuatChieux.ToList();
        }
        public List<GheTheoSuatChieu> getGheTheoSuatChieu(int maGheSC)
        {
            return db.GheTheoSuatChieux.Where(x => x.MaGhe == maGheSC).ToList();
        }
    }
}

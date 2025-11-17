using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DAL;

namespace BLL
{
    public class PhongService
    {
        Rap_Phim_Data db = new Rap_Phim_Data();
        public List<PhongChieu> getPhong()
        {
            return db.PhongChieux.ToList();
        }
    }
}

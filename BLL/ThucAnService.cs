using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DAL;

namespace BLL
{
    public class ThucAnService
    {
        private Rap_Phim_Data db = new Rap_Phim_Data();
        public List<SanPham> GetThucAns()
        {
            return db.SanPhams.ToList();
        }
        public void AddSanPham(SanPham sanPham)
        {
            db.SanPhams.Add(sanPham);
            db.SaveChanges();
        }
        public void UpdateSanPham(SanPham sanPham)
        {
            db.Entry(sanPham).State = EntityState.Modified;
            db.SaveChanges();
        }
        public void DeleteSanPham(SanPham sanPham)
        {
            db.SanPhams.Attach(sanPham);
            db.SanPhams.Remove(sanPham);
            db.SaveChanges();
        }
    }
}

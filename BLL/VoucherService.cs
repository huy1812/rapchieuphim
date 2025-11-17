using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DAL;
namespace BLL
{

    public class VoucherService
    {
        private readonly Rap_Phim_Data db = new Rap_Phim_Data();

        public List<Voucher> GetVoucher()
        {
            return db.Vouchers.ToList();
        }

        public Voucher GetVoucherById(string maVC)
        {
            return db.Vouchers.Find(maVC);
        }
        public void AddVoucher(Voucher voucher)
        {
            try
            {
                db.Vouchers.Add(voucher);
                db.SaveChanges();
            }
            catch (Exception ex)
            {
                throw new Exception("Error adding voucher: " + ex.Message);
            }
        }
        public void addOrUpdate(Voucher voucher)
        {
            try
            {
                Voucher v = db.Vouchers.Find(voucher.MaVC);
                if (v == null)
                {
                    db.Vouchers.Add(voucher);
                }
                else
                {
                    v.MaVC = voucher.MaVC;
                    v.Giam = voucher.Giam;
                    v.ChiTietVoucher = voucher.ChiTietVoucher;
                    v.Loai = voucher.Loai;
                    v.NgayBatDau = voucher.NgayBatDau;
                    v.NgayKetThuc = voucher.NgayKetThuc;
                }
                db.SaveChanges();
            }
            catch (Exception ex)
            {
                throw new Exception("Error adding or updating voucher: " + ex.Message);
            }
        }
        public void UpdateVoucher(Voucher voucher)
        {
            try
            {
                Voucher v = db.Vouchers.Find(voucher.MaVC);
                if (v != null)
                {
                    v.MaVC = voucher.MaVC;
                    v.Giam = voucher.Giam;
                    v.ChiTietVoucher = voucher.ChiTietVoucher;
                    v.Loai = voucher.Loai;
                    v.NgayBatDau = voucher.NgayBatDau;
                    v.NgayKetThuc = voucher.NgayKetThuc;
                    db.SaveChanges();
                }
                else
                {
                    throw new Exception("Voucher not found");
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error updating voucher: " + ex.Message);
            }
        }
        public void DeleteVoucher(int id)
        {
            try
            {
                Voucher v = db.Vouchers.Find(id);
                if (v != null)
                {
                    db.Vouchers.Remove(v);
                    db.SaveChanges();
                }
                else
                {
                    throw new Exception("Voucher not found");
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error deleting voucher: " + ex.Message);
            }
        }
    }
}
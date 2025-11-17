namespace DAL
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("HoaDonNhapThemSanPham")]
    public partial class HoaDonNhapThemSanPham
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int MaHDNTSP { get; set; }

        public int? MaSP { get; set; }

        [Column(TypeName = "smalldatetime")]
        public DateTime NgayLapHoaDon { get; set; }

        public int SoLuong { get; set; }

        public int GiaNhap { get; set; }

        [DatabaseGenerated(DatabaseGeneratedOption.Computed)]
        public int? TongTien { get; set; }

        public virtual SanPham SanPham { get; set; }
    }
}

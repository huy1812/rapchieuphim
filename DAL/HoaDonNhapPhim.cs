namespace DAL
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("HoaDonNhapPhim")]
    public partial class HoaDonNhapPhim
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int MaHDNP { get; set; }

        public int? MaPhim { get; set; }

        [Column(TypeName = "smalldatetime")]
        public DateTime NgayLapHoaDon { get; set; }

        public int TongTien { get; set; }

        public virtual Phim Phim { get; set; }
    }
}

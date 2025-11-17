namespace DAL
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("Loi")]
    public partial class Loi
    {
        [Key]
        public int MaLoi { get; set; }

        [Required]
        [StringLength(100)]
        public string TenLoi { get; set; }

        [Required]
        [StringLength(200)]
        public string MoTa { get; set; }

        [Column(TypeName = "smalldatetime")]
        public DateTime? NgayBaoCao { get; set; }

        [StringLength(50)]
        public string TrangThai { get; set; }

        [Column(TypeName = "smalldatetime")]
        public DateTime? NgayKetThuc { get; set; }

        public int? ChiPhi { get; set; }

        public int? MaNV { get; set; }

        [Required]
        public byte[] AnhLoi { get; set; }

        public virtual NhanVien NhanVien { get; set; }
    }
}

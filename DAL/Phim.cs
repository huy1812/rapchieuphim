namespace DAL
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("Phim")]
    public partial class Phim
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public Phim()
        {
            HoaDonNhapPhims = new HashSet<HoaDonNhapPhim>();
            SuatChieux = new HashSet<SuatChieu>();
        }

        [Key]
        public int MaPhim { get; set; }

        [Required]
        [StringLength(100)]
        public string TieuDe { get; set; }

        [Required]
        [StringLength(500)]
        public string MoTa { get; set; }

        [Required]
        [StringLength(100)]
        public string TheLoai { get; set; }

        [Required]
        [StringLength(50)]
        public string DaoDien { get; set; }

        public int NamPhatHanh { get; set; }

        [Required]
        [StringLength(20)]
        public string NgonNgu { get; set; }

        [Required]
        [StringLength(20)]
        public string QuocGia { get; set; }

        public int ThoiLuong { get; set; }

        [Required]
        [StringLength(200)]
        public string LinkTrailer { get; set; }

        [Column(TypeName = "smalldatetime")]
        public DateTime NgayKhoiChieu { get; set; }

        [Required]
        [StringLength(50)]
        public string TrangThai { get; set; }

        public int GiaNhap { get; set; }

        [Required]
        public byte[] AnhPhim { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<HoaDonNhapPhim> HoaDonNhapPhims { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<SuatChieu> SuatChieux { get; set; }
    }
}

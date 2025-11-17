namespace DAL
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("Voucher")]
    public partial class Voucher
    {
        [Key]
        [StringLength(10)]
        public string MaVC { get; set; }

        [Required]
        [StringLength(50)]
        public string TenVoucher { get; set; }

        public int Giam { get; set; }

        [Column(TypeName = "ntext")]
        [Required]
        public string ChiTietVoucher { get; set; }

        [Required]
        [StringLength(10)]
        public string Loai { get; set; }

        [Column(TypeName = "smalldatetime")]
        public DateTime NgayBatDau { get; set; }

        [Column(TypeName = "smalldatetime")]
        public DateTime NgayKetThuc { get; set; }
    }
}

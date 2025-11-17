namespace DAL
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("GheTheoSuatChieu")]
    public partial class GheTheoSuatChieu
    {
        [Key]
        public int MaGheSC { get; set; }

        public int MaGhe { get; set; }

        public int MaSC { get; set; }

        public bool? TinhTrang { get; set; }

        public virtual Ghe Ghe { get; set; }

        public virtual SuatChieu SuatChieu { get; set; }
    }
}

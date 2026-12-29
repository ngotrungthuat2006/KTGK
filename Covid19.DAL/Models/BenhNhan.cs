using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Covid19.DAL.Models
{
    [Table("BenhNhan")]
    public class BenhNhan
    {
        [Key]
        [StringLength(6)]
        public string MaBN { get; set; } = string.Empty;

        [Required]
        [StringLength(150)]
        public string TenBN { get; set; } = string.Empty;

        [Required]
        public int MaTT { get; set; }

        public string? GhiChu { get; set; }

        [StringLength(6)]
        public string? BNTXG { get; set; }

        [ForeignKey(nameof(MaTT))]
        public TinhTrang? TinhTrang { get; set; }

        public override string ToString()
        {
            return MaBN;
        }
    }
}

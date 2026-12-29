using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Covid19.DAL.Models
{
    [Table("TinhTrang")]
    public class TinhTrang
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int MaTT { get; set; }

        [Required]
        [StringLength(150)]
        public string TenTT { get; set; } = string.Empty;

        public ICollection<BenhNhan> BenhNhans { get; set; } = new List<BenhNhan>();

        public override string ToString()
        {
            return TenTT;
        }
    }
}

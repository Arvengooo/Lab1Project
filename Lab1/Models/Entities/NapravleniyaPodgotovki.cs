using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Lab1.Models.Entities
{
    [Table("Направления_подготовки")]
    public class NapravleniyaPodgotovki
    {
        [Key]
        [StringLength(8)]
        [Column("Код_направления_подготовки", TypeName = "char(8)")]
        public string КодНаправленияПодготовки { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        [Column("Наименование")]
        public string Наименование { get; set; } = string.Empty;

        public virtual ICollection<Gruppy> Группы { get; set; } = new HashSet<Gruppy>();
    }
}

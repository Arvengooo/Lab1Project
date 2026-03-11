using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Lab1.Models.Entities
{
    [Table("Формы_оплаты")]
    public class FormyOplaty
    {
        [Key]
        [Column("Код_формы_оплаты")]
        public int КодФормыОплаты { get; set; }

        [Required]
        [StringLength(100)]
        [Column("Наименование")]
        public string Наименование { get; set; } = string.Empty;

        public virtual ICollection<StudentyVGruppah> СтудентыВГруппах { get; set; } = new HashSet<StudentyVGruppah>();
    }
}

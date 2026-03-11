using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Lab1.Models.Entities
{
    [Table("Формы_обучения")]
    public class FormyObucheniya
    {
        [Key]
        [Column("Код_формы_обучения")]
        public int КодФормыОбучения { get; set; }

        [Required]
        [StringLength(100)]
        [Column("Наименование")]
        public string Наименование { get; set; } = string.Empty;

        public virtual ICollection<Gruppy> Группы { get; set; } = new HashSet<Gruppy>();
    }
}

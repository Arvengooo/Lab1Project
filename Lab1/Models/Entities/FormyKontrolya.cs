using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Lab1.Models.Entities
{
    [Table("Формы_контроля")]
    public class FormyKontrolya
    {
        [Key]
        [Column("Код_формы_контроля")]
        public int КодФормыКонтроля { get; set; }

        [Required]
        [StringLength(100)]
        [Column("Наименование")]
        public string Наименование { get; set; } = string.Empty;

        public virtual ICollection<DisciplinyVSemestre> ДисциплиныВСеместре { get; set; } = new HashSet<DisciplinyVSemestre>();
    }
}

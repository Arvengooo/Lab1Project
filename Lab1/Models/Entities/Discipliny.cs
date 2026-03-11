using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Lab1.Models.Entities
{
    [Table("Дисциплины")]
    public class Discipliny
    {
        [Key]
        [StringLength(15)]
        [Column("Код_дисциплины", TypeName = "varchar(15)")]
        public string КодДисциплины { get; set; } = string.Empty;

        [Required]
        [StringLength(50)]
        [Column("Наименование", TypeName = "varchar(50)")]
        public string Наименование { get; set; } = string.Empty;

        public virtual ICollection<DisciplinyVSemestre> ДисциплиныВСеместре { get; set; } = new HashSet<DisciplinyVSemestre>();
    }
}

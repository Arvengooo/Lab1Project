using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Lab1.Models.Entities
{
    [Table("Преподаватели")]
    public class Prepodavateli
    {
        [Key]
        [Column("ID_преподавателя")]
        public Guid IdПреподавателя { get; set; }

        [Column("ID_института")]
        public Guid IdИнститута { get; set; }

        [Required]
        [StringLength(50)]
        [Column("Фамилия", TypeName = "varchar(50)")]
        public string Фамилия { get; set; } = string.Empty;

        [Required]
        [StringLength(50)]
        [Column("Имя", TypeName = "varchar(50)")]
        public string Имя { get; set; } = string.Empty;

        [StringLength(50)]
        [Column("Отчество", TypeName = "varchar(50)")]
        public string? Отчество { get; set; }

        [StringLength(50)]
        [Column("Должность", TypeName = "varchar(50)")]
        public string? Должность { get; set; }

        [StringLength(50)]
        [Column("Учёное_звание", TypeName = "varchar(50)")]
        public string? УчёноеЗвание { get; set; }

        [StringLength(50)]
        [Column("Семейное_положение", TypeName = "varchar(50)")]
        public string? СемейноеПоложение { get; set; }

        [ForeignKey("IdИнститута")]
        public virtual Instituty? Институт { get; set; }

        public virtual ICollection<DisciplinyVSemestre> ДисциплиныВСеместре { get; set; } = new HashSet<DisciplinyVSemestre>();
    }
}

using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Lab1.Models.Entities
{
    [Table("Институты")]
    public class Instituty
    {
        [Key]
        [Column("ID_института")]
        public Guid IdИнститута { get; set; }

        [Required]
        [StringLength(100)]
        [Column("Наименование")]
        public string Наименование { get; set; } = string.Empty;

        public virtual ICollection<Gruppy> Группы { get; set; } = new HashSet<Gruppy>();
        public virtual ICollection<Prepodavateli> Преподаватели { get; set; } = new HashSet<Prepodavateli>();
    }
}

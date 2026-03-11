using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Lab1.Models.Entities
{
    [Table("Зачётная_ведомость")]
    public class ZachetnayaVedomost
    {
        [Column("ID_студента")]
        public Guid IdСтудента { get; set; }

        [Column("ID_группы")]
        public Guid IdГруппы { get; set; }

        [Column("ID_дисциплины_в_семестре")]
        public Guid IdДисциплиныВСеместре { get; set; }

        [Column("Дата_сдачи")]
        public DateTime ДатаСдачи { get; set; }

        [Column("Балл")]
        public int Балл { get; set; }

        [Column("Отметка")]
        public int Отметка { get; set; }

        [StringLength(1)]
        [Column("Литера", TypeName = "char(1)")]
        public string? Литера { get; set; }

        [ForeignKey("IdСтудента")]
        public virtual Studenty? Студент { get; set; }

        [ForeignKey("IdГруппы")]
        public virtual Gruppy? Группа { get; set; }

        [ForeignKey("IdДисциплиныВСеместре")]
        public virtual DisciplinyVSemestre? ДисциплинаВСеместре { get; set; }
    }
}

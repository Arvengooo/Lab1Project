using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Lab1.Models.Entities
{
    [Table("Группы")]
    public class Gruppy
    {
        [Key]
        [Column("ID_группы")]
        public Guid IdГруппы { get; set; }

        [Column("ID_института")]
        public Guid IdИнститута { get; set; }

        [Required]
        [StringLength(10)]
        [Column("Наименование", TypeName = "varchar(10)")]
        public string Наименование { get; set; } = string.Empty;

        [Column("Год_поступления")]
        public int ГодПоступления { get; set; }

        [Column("Длительность_обучения")]
        public int ДлительностьОбучения { get; set; }

        [Column("Код_формы_обучения")]
        public int КодФормыОбучения { get; set; }

        [StringLength(8)]
        [Column("Код_направления_подготовки", TypeName = "char(8)")]
        public string КодНаправленияПодготовки { get; set; } = string.Empty;

        [ForeignKey("IdИнститута")]
        public virtual Instituty? Институт { get; set; }

        [ForeignKey("КодФормыОбучения")]
        public virtual FormyObucheniya? ФормаОбучения { get; set; }

        [ForeignKey("КодНаправленияПодготовки")]
        public virtual NapravleniyaPodgotovki? НаправлениеПодготовки { get; set; }

        public virtual ICollection<StudentyVGruppah> СтудентыВГруппах { get; set; } = new HashSet<StudentyVGruppah>();
        public virtual ICollection<DisciplinyVSemestre> ДисциплиныВСеместре { get; set; } = new HashSet<DisciplinyVSemestre>();
        public virtual ICollection<ZachetnayaVedomost> ЗачётнаяВедомость { get; set; } = new HashSet<ZachetnayaVedomost>();
    }
}

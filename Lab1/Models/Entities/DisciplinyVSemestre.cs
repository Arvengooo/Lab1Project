using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Lab1.Models.Entities
{
    [Table("Дисциплины_в_семестре")]
    public class DisciplinyVSemestre
    {
        [Key]
        [Column("ID_дисциплины_в_семестре")]
        public Guid IdДисциплиныВСеместре { get; set; }

        [Column("ID_лектора")]
        public Guid IdЛектора { get; set; }

        [Column("ID_группы")]
        public Guid IdГруппы { get; set; }

        [StringLength(15)]
        [Column("Код_дисциплины", TypeName = "varchar(15)")]
        public string КодДисциплины { get; set; } = string.Empty;

        [Column("Номер_семестра_обучения")]
        public int НомерСеместраОбучения { get; set; }

        [Column("Количество_часов_в_неделю")]
        public int КоличествоЧасовВНеделю { get; set; }

        [Column("Код_формы_контроля")]
        public int КодФормыКонтроля { get; set; }

        [ForeignKey("IdЛектора")]
        public virtual Prepodavateli? Лектор { get; set; }

        [ForeignKey("IdГруппы")]
        public virtual Gruppy? Группа { get; set; }

        [ForeignKey("КодДисциплины")]
        public virtual Discipliny? Дисциплина { get; set; }

        [ForeignKey("КодФормыКонтроля")]
        public virtual FormyKontrolya? ФормаКонтроля { get; set; }

        public virtual ICollection<ZachetnayaVedomost> ЗачётнаяВедомость { get; set; } = new HashSet<ZachetnayaVedomost>();
    }
}

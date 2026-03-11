using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Lab1.Models.Entities
{
    [Table("Студенты_в_группах")]
    public class StudentyVGruppah
    {
        [Column("ID_студента")]
        public Guid IdСтудента { get; set; }

        [Column("ID_группы")]
        public Guid IdГруппы { get; set; }

        [Column("Код_формы_оплаты")]
        public int КодФормыОплаты { get; set; }

        [ForeignKey("IdСтудента")]
        public virtual Studenty? Студент { get; set; }

        [ForeignKey("IdГруппы")]
        public virtual Gruppy? Группа { get; set; }

        [ForeignKey("КодФормыОплаты")]
        public virtual FormyOplaty? ФормаОплаты { get; set; }
    }
}

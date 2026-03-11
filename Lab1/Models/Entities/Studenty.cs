using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Lab1.Models.Entities
{
    [Table("Студенты")]
    public class Studenty
    {
        [Key]
        [Column("ID_студента")]
        public Guid IdСтудента { get; set; }

        [Required]
        [StringLength(50)]
        [Column("Фамилия", TypeName = "nvarchar(50)")]
        public string Фамилия { get; set; } = string.Empty;

        [Required]
        [StringLength(50)]
        [Column("Имя", TypeName = "nvarchar(50)")]
        public string Имя { get; set; } = string.Empty;

        [StringLength(50)]
        [Column("Отчество", TypeName = "nvarchar(50)")]
        public string? Отчество { get; set; }

        [Column("Пол")]
        public bool Пол { get; set; }

        [StringLength(1000)]
        [Column("Адрес_проживания", TypeName = "varchar(1000)")]
        public string? АдресПроживания { get; set; }

        [Column("Дата_рождения")]
        public DateTime ДатаРождения { get; set; }

        [StringLength(50)]
        [Column("Уровень_владения_ИЯ", TypeName = "varchar(50)")]
        public string? УровеньВладенияИЯ { get; set; }

        public virtual ICollection<StudentyVGruppah> СтудентыВГруппах { get; set; } = new HashSet<StudentyVGruppah>();
        public virtual ICollection<ZachetnayaVedomost> ЗачётнаяВедомость { get; set; } = new HashSet<ZachetnayaVedomost>();
    }
}

using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace Lab1.Models.ViewModels
{
    public class StudentVM
    {
        [Key]
        public Guid ID_студента { get; set; }

        [Required(ErrorMessage = "Фамилия обязательна")]
        [DisplayName("Фамилия")]
        [StringLength(50, MinimumLength = 2)]
        public string Фамилия { get; set; } = string.Empty;

        [Required(ErrorMessage = "Имя обязательно")]
        [DisplayName("Имя")]
        [StringLength(50, MinimumLength = 2)]
        public string Имя { get; set; } = string.Empty;

        [DisplayName("Отчество")]
        [StringLength(50)]
        public string? Отчество { get; set; }

        [DisplayName("Пол")]
        public bool Пол { get; set; }

        [DisplayName("Адрес проживания")]
        [StringLength(1000)]
        public string? Адрес_проживания { get; set; }

        [Required(ErrorMessage = "Дата рождения обязательна")]
        [DisplayName("Дата рождения")]
        [DataType(DataType.Date)]
        public DateTime Дата_рождения { get; set; }

        [DisplayName("Уровень владения ИЯ")]
        [StringLength(50)]
        public string? Уровень_владения_ИЯ { get; set; }

        // Для отображения в списке
        public string? НаименованиеГруппы { get; set; }
    }
}

using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Lab1.Models.Entities;
using Lab1.Models.ViewModels;

namespace Lab1.Controllers
{
    public class DBController : Controller
    {
        private readonly AppDbContext _context;

        public DBController(AppDbContext context)
        {
            _context = context;
        }

        // GET: DB/ListOfStudents?sortOrder=name_desc
        public IActionResult ListOfStudents(string sortOrder)
        {
            ViewBag.CurrentSort = sortOrder;
            ViewBag.NameSortParam = sortOrder == "name_asc" ? "name_desc" : "name_asc";
            ViewBag.DateSortParam = sortOrder == "date_asc" ? "date_desc" : "date_asc";
            ViewBag.SurnameSortParam = sortOrder == "surname_asc" ? "surname_desc" : "surname_asc";

            var students = _context.Студенты
                .Include(s => s.СтудентыВГруппах)
                    .ThenInclude(sg => sg.Группа)
                .AsQueryable();

            students = sortOrder switch
            {
                "name_asc" => students.OrderBy(s => s.Имя),
                "name_desc" => students.OrderByDescending(s => s.Имя),
                "surname_asc" => students.OrderBy(s => s.Фамилия),
                "surname_desc" => students.OrderByDescending(s => s.Фамилия),
                "date_asc" => students.OrderBy(s => s.ДатаРождения),
                "date_desc" => students.OrderByDescending(s => s.ДатаРождения),
                _ => students.OrderBy(s => s.Фамилия).ThenBy(s => s.Имя)
            };

            var list = students.Select(s => new StudentVM
            {
                ID_студента = s.IdСтудента,
                Фамилия = s.Фамилия,
                Имя = s.Имя,
                Отчество = s.Отчество,
                Пол = s.Пол,
                Адрес_проживания = s.АдресПроживания,
                Дата_рождения = s.ДатаРождения,
                Уровень_владения_ИЯ = s.УровеньВладенияИЯ,
                НаименованиеГруппы = s.СтудентыВГруппах
                    .Select(sg => sg.Группа!.Наименование)
                    .FirstOrDefault() ?? "Не числится"
            }).ToList();

            return View(list);
        }

        // GET: DB/StudentInfo/{id}
        public IActionResult StudentInfo(Guid id)
        {
            var student = _context.Студенты.Find(id);
            if (student == null) return NotFound();

            var groupName = (from sg in _context.СтудентыВГруппах
                             join g in _context.Группы on sg.IdГруппы equals g.IdГруппы
                             where sg.IdСтудента == id
                             select g.Наименование).FirstOrDefault();

            var model = new StudentVM
            {
                ID_студента = student.IdСтудента,
                Фамилия = student.Фамилия,
                Имя = student.Имя,
                Отчество = student.Отчество,
                Пол = student.Пол,
                Адрес_проживания = student.АдресПроживания,
                Дата_рождения = student.ДатаРождения,
                Уровень_владения_ИЯ = student.УровеньВладенияИЯ,
                НаименованиеГруппы = groupName ?? "Не числится"
            };

            return View(model);
        }

        // GET: DB/CreateStudent
        public IActionResult CreateStudent()
        {
            ViewBag.Genders = GetGenderSelectList();
            return View();
        }

        // POST: DB/CreateStudent
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult CreateStudent(StudentVM newStudent)
        {
            if (ModelState.IsValid)
            {
                var stud = new Studenty
                {
                    IdСтудента = Guid.NewGuid(),
                    Фамилия = newStudent.Фамилия,
                    Имя = newStudent.Имя,
                    Отчество = newStudent.Отчество,
                    Пол = newStudent.Пол,
                    АдресПроживания = newStudent.Адрес_проживания,
                    ДатаРождения = newStudent.Дата_рождения,
                    УровеньВладенияИЯ = newStudent.Уровень_владения_ИЯ
                };
                _context.Студенты.Add(stud);
                _context.SaveChanges();
                return RedirectToAction("ListOfStudents");
            }
            ViewBag.Genders = GetGenderSelectList();
            return View(newStudent);
        }

        // GET: DB/EditStudent/{id}
        public IActionResult EditStudent(Guid id)
        {
            var student = _context.Студенты.Find(id);
            if (student == null) return NotFound();

            var model = new StudentVM
            {
                ID_студента = student.IdСтудента,
                Фамилия = student.Фамилия,
                Имя = student.Имя,
                Отчество = student.Отчество,
                Пол = student.Пол,
                Адрес_проживания = student.АдресПроживания,
                Дата_рождения = student.ДатаРождения,
                Уровень_владения_ИЯ = student.УровеньВладенияИЯ
            };

            ViewBag.Genders = GetGenderSelectList();
            return View(model);
        }

        // POST: DB/EditStudent
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult EditStudent(StudentVM editedStudent)
        {
            if (ModelState.IsValid)
            {
                var stud = _context.Студенты.Find(editedStudent.ID_студента);
                if (stud == null) return NotFound();

                stud.Фамилия = editedStudent.Фамилия;
                stud.Имя = editedStudent.Имя;
                stud.Отчество = editedStudent.Отчество;
                stud.Пол = editedStudent.Пол;
                stud.АдресПроживания = editedStudent.Адрес_проживания;
                stud.ДатаРождения = editedStudent.Дата_рождения;
                stud.УровеньВладенияИЯ = editedStudent.Уровень_владения_ИЯ;

                _context.SaveChanges();
                return RedirectToAction("ListOfStudents");
            }
            ViewBag.Genders = GetGenderSelectList();
            return View(editedStudent);
        }

        // GET: DB/DeleteStudent/{id}
        public IActionResult DeleteStudent(Guid id)
        {
            var student = _context.Студенты.Find(id);
            if (student == null) return NotFound();

            var model = new StudentVM
            {
                ID_студента = student.IdСтудента,
                Фамилия = student.Фамилия,
                Имя = student.Имя,
                Отчество = student.Отчество,
                Пол = student.Пол,
                Адрес_проживания = student.АдресПроживания,
                Дата_рождения = student.ДатаРождения,
                Уровень_владения_ИЯ = student.УровеньВладенияИЯ
            };

            return View(model);
        }

        // POST: DB/DeleteStudent/{id}
        [HttpPost, ActionName("DeleteStudent")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(Guid id)
        {
            var student = _context.Студенты.Find(id);
            if (student != null)
            {
                // Удаляем связанные записи в Студенты_в_группах
                var links = _context.СтудентыВГруппах.Where(sg => sg.IdСтудента == id);
                _context.СтудентыВГруппах.RemoveRange(links);

                _context.Студенты.Remove(student);
                _context.SaveChanges();
            }
            return RedirectToAction("ListOfStudents");
        }

        private SelectList GetGenderSelectList()
        {
            var genders = new List<SelectListItem>
            {
                new SelectListItem { Value = "true", Text = "Мужской" },
                new SelectListItem { Value = "false", Text = "Женский" }
            };
            return new SelectList(genders, "Value", "Text");
        }
    }
}

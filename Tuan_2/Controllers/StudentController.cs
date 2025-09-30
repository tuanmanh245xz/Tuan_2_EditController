using Microsoft.AspNetCore.Mvc;
using System.Security.Cryptography.X509Certificates;
using Tuan_2.Models;

namespace Tuan_2.Controllers
{
    public class StudentController : Controller
    {
        public static readonly List<Student> students = new List<Student>()
        {
            new Student(){Id=1,Name="Nguyen Van A",Age=20,Email="tuanmanh435@gmail.com  "},
            new Student(){Id=2,Name="Nguyen Van B",Age=21,Email="test@gmail.com"},
        };
        //id tu dong tang
        private static int nextId = 3;
        public IActionResult Index()
        {
            //ViewBag.Name = "Nguyen Van A";
            //Db lay du lieu
            
            return View(students);
        }
        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Create(Student s)
        {
             if(ModelState.IsValid)
             {
               
                s.Id = nextId++;
                students.Add(s);
                return RedirectToAction("Index");
            }
             return View(s);
        }
        public IActionResult Detail(int id)
        {
            return Content($"Stundent Id : {id}");
        }
        public IActionResult Edit(int id)
        {
            var student = students.FirstOrDefault(s => s.Id == id);
            if (student == null)
            {
                return NotFound();
            }
            return View(student);
        }
        [HttpPost]
        public IActionResult Edit(int id, Student model)
        {
            if (id != model.Id) return BadRequest();
            if (!ModelState.IsValid) return View(model);

            var s = students.FirstOrDefault(x => x.Id == id);
            if (s == null) return NotFound();

            s.Name = model.Name;
            s.Age = model.Age;
            s.Email = model.Email;
            return RedirectToAction("Index");

        }


    }
}

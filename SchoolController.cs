using Microsoft.AspNetCore.Mvc;
using tapsiriq_2.Models;
using System.Collections.Generic;
using System.Security.Cryptography.X509Certificates;

namespace tapsiriq_2.Controllers
{
    public class SchoolController : Controller
    {
        public IActionResult Index()
        {
            var teachers = new List<Teacher>()
            {
                new Teacher { Id = 1, Name = "Meherrem Isayev", Subject = "Riyaziyyat" },
                new Teacher { Id = 2, Name = "Kerim Musayev", Subject = "Fizika"}
            };

            var books = new List<Book>()
            {
                new Book {Id = 1, Title = "C# Basics", Author = "John Smith"},
                new Book {Id = 2, Title = "ASP.NET Core", Author = "David Brown"}
            };

            ViewBag.Teachers = teachers;
            ViewBag.Books = books;

            return View();
        }
    }
}

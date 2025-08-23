using System.Diagnostics;
using System.Numerics;
using DoctorsApplication.Models;
using DoctorsApplication.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace DoctorsApplication.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
         
        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        public IActionResult Index(string Name,string Specialization, int page=1)
        {
            List<DoctorsVM> doctorsInfo = new List<DoctorsVM>
{
    new DoctorsVM { Id =  1, Name = "Dr. John Smith",        Specialization = "Cardiology",        Img = "doctor1.jpg"  },
    new DoctorsVM { Id =  2, Name = "Dr. Sarah Johnson",     Specialization = "Pediatrics",        Img = "doctor2.jpg"  },
    new DoctorsVM { Id =  3, Name = "Dr. Emily Davis",       Specialization = "Dermatology",       Img = "doctor3.jpg"  },
    new DoctorsVM { Id =  4, Name = "Dr. Michael Lee",       Specialization = "Orthopedics",       Img = "doctor4.jpg"  },
    new DoctorsVM { Id =  5, Name = "Dr. William Clark",     Specialization = "Neurology",         Img = "doctor5.jpg"  },
    new DoctorsVM { Id =  6, Name = "Dr. Olivia Brown",      Specialization = "Cardiology",        Img = "doctor6.jpg"  },
    new DoctorsVM { Id =  7, Name = "Dr. James Wilson",      Specialization = "Oncology",          Img = "doctor7.jpg"  },
    new DoctorsVM { Id =  8, Name = "Dr. Emma Thomas",       Specialization = "Pediatrics",        Img = "doctor8.jpg"  },
    new DoctorsVM { Id =  9, Name = "Dr. Daniel Harris",     Specialization = "Endocrinology",     Img = "doctor9.jpg"  },
    new DoctorsVM { Id = 10, Name = "Dr. Sophia Martin",     Specialization = "Dermatology",       Img = "doctor10.jpg" },
    new DoctorsVM { Id = 11, Name = "Dr. Liam Walker",       Specialization = "Orthopedics",       Img = "doctor5.jpg" },
    new DoctorsVM { Id = 12, Name = "Dr. Isabella Hall",     Specialization = "Neurology",         Img = "doctor1.jpg" },
    new DoctorsVM { Id = 13, Name = "Dr. Benjamin Allen",    Specialization = "Cardiology",        Img = "doctor3.jpg" },
    new DoctorsVM { Id = 14, Name = "Dr. Charlotte Young",   Specialization = "Oncology",          Img = "doctor6.jpg" },
    new DoctorsVM { Id = 15, Name = "Dr. Ethan King",        Specialization = "Psychiatry",        Img = "doctor7.jpg" },
    new DoctorsVM { Id = 16, Name = "Dr. Ava Scott",         Specialization = "Radiology",         Img = "doctor5.jpg" },
    new DoctorsVM { Id = 17, Name = "Dr. Mason Green",       Specialization = "Radiology",         Img = "doctor10.jpg" },
    new DoctorsVM { Id = 18, Name = "Dr. Mia Adams",         Specialization = "Cardiology",        Img = "doctor2.jpg" },
    new DoctorsVM { Id = 19, Name = "Dr. Noah Baker",        Specialization = "Pediatrics",        Img = "doctor8.jpg" },
    new DoctorsVM { Id = 20, Name = "Dr. Lily Nelson",       Specialization = "Psychiatry",        Img = "doctor5.jpg" },
    new DoctorsVM { Id = 21, Name = "Dr. Lucas Carter",      Specialization = "Neurology",         Img = "doctor7.jpg" },
    new DoctorsVM { Id = 22, Name = "Dr. Grace Mitchell",    Specialization = "Orthopedics",       Img = "doctor6.jpg" },
    new DoctorsVM { Id = 23, Name = "Dr. Henry Perez",       Specialization = "Endocrinology",     Img = "doctor2.jpg" },
    new DoctorsVM { Id = 24, Name = "Dr. Chloe Roberts",     Specialization = "Radiology",         Img = "doctor9.jpg" },
    new DoctorsVM { Id = 25, Name = "Dr. Jack Turner",       Specialization = "Dermatology",       Img = "doctor4.jpg" }
};

            if (Name is not null)
            {
                doctorsInfo = doctorsInfo
                   .Where(d => d.Name.Equals(Name, StringComparison.OrdinalIgnoreCase))
                   .ToList();
                ViewBag.Name = Name;

                
            }
            if(Specialization is not null)
            {
                doctorsInfo = doctorsInfo
                   .Where(d => d.Specialization.Equals(Specialization, StringComparison.OrdinalIgnoreCase))
                   .ToList();
                ViewBag.Specialization = Specialization;

                
            }
            // Paginitation
           
            var totalNumberOfPages = Math.Ceiling(doctorsInfo.Count() / 8.0);
            var currentPage = page;
            ViewBag.totalNumberOfPages = totalNumberOfPages;
            ViewBag.currentPage = currentPage;

            doctorsInfo = doctorsInfo.Skip((page - 1) * 8).Take(4).ToList();

            return View(doctorsInfo.ToList());
        }

        public IActionResult Privacy()
        {
            return View();
        }
        [HttpGet]
        public IActionResult Appointment()
        {

            return View();
        }

        [HttpPost]
        public IActionResult Appointment(Appointment appointment)
        {
            return RedirectToAction(nameof(Appointment));
        }
        public IActionResult Contact()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}

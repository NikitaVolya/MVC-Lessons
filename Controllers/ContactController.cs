using Microsoft.AspNetCore.Mvc;
using MVC_Lesson.Models;


namespace MVC_Lesson.Controllers
{
    public class ContactController : Controller
    {
        public static List<ContactForm> ContactForms = new List<ContactForm>();

        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Index(ContactForm contactForm) 
        {
            if (ModelState.IsValid)
            {
                ContactForms.Add(contactForm);
                return RedirectToAction(nameof(Submit));
            }
            return View(contactForm);
        }

        public IActionResult Submit()
        {
            return View(ContactForms);
        }
    }
}

using Microsoft.AspNetCore.Mvc;
using MVC_Lesson.Models;

namespace MVC_Lesson.Controllers
{
    public class TodoController : Controller
    {
        public static List<TodoItem> TodoList = new List<TodoItem>
        {
            new TodoItem { Id = 1, Title = "Buy groceries", IsCompleted = false },
            new TodoItem { Id = 2, Title = "Walk the dog", IsCompleted = true },
            new TodoItem { Id = 3, Title = "Read a book", IsCompleted = false }
        };

        public IActionResult Index()
        {
            return View(TodoList);
        }

        public IActionResult Add()
        {
            return View();
        }

        public IActionResult ToggleComplete(int id)
        {
            var todo = TodoList.FirstOrDefault(t => t.Id == id);
            if (todo != null)
            {
                todo.IsCompleted = !todo.IsCompleted;
            }
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Add(TodoItem todoItem)
        {
            if (ModelState.IsValid)
            {
                todoItem.Id = TodoList.Max(t => t.Id) + 1;
                todoItem.IsCompleted = false;
                TodoList.Add(todoItem);
                return RedirectToAction(nameof(Index));
            }
            return View(todoItem);
        }
    }
}

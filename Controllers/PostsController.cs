using Microsoft.AspNetCore.Mvc;
using MVC_Lesson.Models;


namespace MVC_Lesson.Controllers
{
    

    public class PostsController : Controller
    {
        public static List<Post> Posts = new List<Post> {
            new Post { Id = 0, Title = "First Post", Content = "This is the content of the first post.", Author = "Alice" },
            new Post { Id = 1, Title = "Second Post", Content = "This is the content of the second post.", Author = "Bob" }
        };

        public IActionResult Index()
        {
            return View(Posts);
        }

        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Post post)
        {
            if (ModelState.IsValid)
            {
                post.Id = Posts.Max(p => p.Id) + 1;
                Posts.Add(post);
                return RedirectToAction(nameof(Index));
            }
            return View(post);
        }

        public IActionResult Details(int id)
        {
            var post = Posts.FirstOrDefault(p => p.Id == id);
            if (post == null)
            {
                return NotFound();
            }
            return View(post);
        }
    }
}

using Microsoft.AspNetCore.Mvc;
using To_Do_List_WebApplication.Models.Item;

namespace To_Do_List_WebApplication.Controllers.To_Do_Item
{
    /// <summary>
    /// Provides actions for managing to-do items, including displaying the list, adding new items, marking items as
    /// completed, and deleting items.
    /// </summary>
    /// <remarks>This controller handles basic CRUD operations for to-do items within an in-memory list. All
    /// actions operate on a static list shared across requests and users, which is suitable for demonstration or
    /// testing purposes but not for production scenarios.</remarks>
    public class ToDoItemController : Controller
    {
        private static List<ToDoItem> toDoList = new List<ToDoItem>();
        private static int idCounter = 1;
        public IActionResult Index()
        {
            return View(toDoList);
        }

        [HttpPost]
        public IActionResult AddItem(string task)
        {
            if (!string.IsNullOrWhiteSpace(task))
            {
                toDoList.Add(new ToDoItem { Id = idCounter++, Task = task, IsCompleted = false });
            }
            return RedirectToAction("Index");
        }
        [HttpPost]
        public IActionResult Complete(int id)
        {
            var item = toDoList.FirstOrDefault(t => t.Id == id);
            if (item != null)
            {
                item.IsCompleted = !item.IsCompleted;
            }
            return RedirectToAction("Index");
        }

        [HttpPost]
        public IActionResult DeleteItem(int id)
        {
            var item = toDoList.FirstOrDefault(t => t.Id == id);
            if (item != null)
            {
                toDoList.Remove(item);
            }
            return RedirectToAction("Index");
        }
    }
}

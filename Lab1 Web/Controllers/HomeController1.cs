 using Microsoft.AspNetCore.Mvc;

namespace Lab1_Web.Controllers
{
    public class HomeController1 : Controller
    {
            private readonly ILogger<HomeController1> _logger;
        public HomeController1(ILogger<HomeController1> logger)
        {
            _logger = logger;
        }
        
        public ViewResult Index() { return View(); }

 

        public IActionResult ListAll()
        {
            return Content("Danh sách sinh viên");
        }

        public IActionResult DelStudent()
        {
            return Content("<a href='/Student/ListAll'>Xóa xong - quay lại</a>", "text/html");
        }
    }
}

using Microsoft.AspNetCore.Mvc;
namespace NHPCComplaintSystem.Controllers{
    public class HomeController : Controller{
        public IActionResult Index() => View();
        public IActionResult Error() => View();
    }
}
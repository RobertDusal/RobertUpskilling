using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using RobertDemoApplication.Models;

namespace RobertDemoApplication.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        public IActionResult Index()
        {
            var upskills = new List<Upskills>
            {
                new Upskills{ 
                    Id = 1, 
                    ParticipantName = "Roberto Jr M. Dusal", 
                    TrainingTitle = "Azure Integration Services", 
                    UpdateDate = DateOnly.Parse("11/14/2025"),
                    Progress = "100%", 
                    Status = "Completed"
                },
                new Upskills{
                    Id = 2,
                    ParticipantName = "Roberto Jr M. Dusal",
                    TrainingTitle = "Azure DevOps",
                    UpdateDate = DateOnly.Parse("12/10/2025"),
                    Progress = "80%",
                    Status = "In-Progress"
                }
            };

            return View(upskills);
        }

        public IActionResult Privacy()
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

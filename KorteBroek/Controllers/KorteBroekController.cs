using KorteBroek.Models;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace KorteBroek.Controllers
{
    public class KorteBroekController : Controller
    {
        private readonly ILogger<KorteBroekController> _logger;

        public KorteBroekController(ILogger<KorteBroekController> logger)
        {
            _logger = logger;
        }

        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Weer(int temp = 20, int rainchance = 10)
        {
            var viewModel = new WeerViewModel
            {
                Temperatuur = temp,
                Regenkans = rainchance
            };

            if (temp >= 20 && rainchance < 50)
            {
                viewModel.Antwoord = "Ja, je kunt vandaag een korte broek aan!";
            }
            else
            {
                viewModel.Antwoord = "Nee, je kunt vandaag helaas geen korte broek aan";
                viewModel.AfbeeldingUrl = "/images/no-man-c.png";
            }
            return View("weer", viewModel);
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}

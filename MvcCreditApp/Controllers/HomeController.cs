using System.Diagnostics;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MvcCreditApp.Data;
using MvcCreditApp.Models;

namespace MvcCreditApp.Controllers
{
    public class HomeController : Controller
    {
        private readonly CreditContext _db;
        private readonly ILogger<HomeController> _logger;

        public HomeController(ILogger<HomeController> logger, CreditContext context)
        {
            _logger = logger;
            _db = context;
        }

        public IActionResult Index()
        {
            GiveCredits();
            return View();
        }

        public void GiveCredits()
        {
            var allCredits = _db.Credits.ToList<Credit>();
            ViewBag.Credits = allCredits;
        }

        [Authorize]
        [HttpGet]
        public ActionResult CreateBid()
        {
            GiveCredits();
            var allBids = _db.Bids.ToList<Bid>();
            ViewBag.Bids = allBids;
            return View();
        }

        [HttpPost]
        public string CreateBid(Bid b)
        {
            b.BidDate = DateTime.Now;
            _db.Bids.Add(b);
            _db.SaveChanges();
            return "Thanks, " + b.Name + " for choosing our bank. Your application will be considered within 10 days.";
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

        public ActionResult BidSearch(string name)
        {
            var allBids = _db.Bids.Where(b=>b.CreditHead.Contains(name)).ToList();

            if (allBids.Count == 0)
            {
                return Content("”казанный кредитный продукт " + name + " не найден");
            }
            return PartialView(allBids);
        }
    }
}

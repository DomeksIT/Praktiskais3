using CarWebApp.Data;
using CarWebApp.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CarWebApp.Controllers
{
    public class CarsController : Controller
    {
        private readonly CarDbContext _context;

        public CarsController(CarDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            return View();
        }

    
        [HttpPost]
        public IActionResult SearchByOwner(string ownerName)
        {
            var result = _context.Cars
                .Include(c => c.Owner)
                .Where(c => c.Owner != null && c.Owner.Name.Contains(ownerName))
                .ToList();

            return View("ResultsOwners", result);
        }

       
        [HttpPost]
        public IActionResult SearchByBrand(string brand)
        {
            var result = _context.Cars
                .Include(c => c.Owner)
                .Include(c => c.Dealer)
                .Where(c => c.Brand.Contains(brand))
                .ToList();

            return View("Results", result);
        }

        [HttpPost]
        public IActionResult SearchByDealer(string dealer)
        {
            var result = _context.Cars
                .Include(c => c.Dealer)
                .Where(c => c.Dealer != null && c.Dealer.Name.Contains(dealer))
                .ToList();

            return View("ResultsDealers", result);
        }

        public IActionResult AllCars()
        {
            var cars = _context.Cars
                .Include(c => c.Owner)
                .Include(c => c.Dealer)
                .ToList();

            return View("Results", cars);
        }

       
        public IActionResult CarsWithOwners()
        {
            var cars = _context.Cars
                .Include(c => c.Owner)
                .ToList();

            return View("ResultsOwners", cars);
        }

      
        public IActionResult CarsWithDealers()
        {
            var cars = _context.Cars
                .Include(c => c.Dealer)
                .ToList();

            return View("ResultsDealers", cars);
        }
    }
}

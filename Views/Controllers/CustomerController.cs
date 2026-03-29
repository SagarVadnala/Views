using Microsoft.AspNetCore.Mvc;
using Views.Models;

namespace Views.Controllers
{
    public class CustomerController : Controller
    {
        public IActionResult Index()
        {

            List<CustomerViewModel> customerViewModel = new List<CustomerViewModel>() {
                new CustomerViewModel() { Id = 1, Name = "Sagar",
                    partialViewModel = new PartialViewModel(){ Address = "Hyderabad"} },
                new CustomerViewModel() { Id = 2, Name = "Smith",
                    partialViewModel = new PartialViewModel(){ Address = "earth"} },
                new CustomerViewModel() { Id = 3, Name = "goddomain",
                    partialViewModel = new PartialViewModel(){ Address = "space"} },
            };

            var wrapper = new PaetialViewModelWrapper
            {
                Customers = customerViewModel,
                partialViewModel = new PartialViewModel
                {
                    Address = "Global Address"
                }
            };

            return View(wrapper);
        }

        public IActionResult Details()
            {

            List<CustomerViewModel> customerViewModel = new List<CustomerViewModel>() {
                new CustomerViewModel() { Id = 1, Name = "salsa",
                    partialViewModel = new PartialViewModel(){ Address = "pune"} },
                new CustomerViewModel() { Id = 2, Name = "sruthi",
                    partialViewModel = new PartialViewModel(){ Address = "knr"} },
                new CustomerViewModel() { Id = 3, Name = "lucy",
                    partialViewModel = new PartialViewModel(){ Address = "Hyderabad"} },
            };
            return View();
            }
    }
}

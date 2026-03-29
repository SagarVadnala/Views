using Microsoft.AspNetCore.Mvc;
using Views.Models;

namespace Views.Controllers
{
    public class EmployeeController : Controller
    {
        public IActionResult Index()
        {
            EmployeeCustomerWrapper empCustomer = new EmployeeCustomerWrapper();

            List<CustomerViewModel> customerViewModel = new List<CustomerViewModel>() {
                new CustomerViewModel() { Id = 1, Name = "Sagar" },
                new CustomerViewModel() { Id = 2, Name = " Smith" },
                new CustomerViewModel() { Id = 3, Name = " Smith" }
            };

            //EMP DETAILS FORM db BELOW
            List < EmployeeViewModel > employeeViewModel = new List<EmployeeViewModel>() {
                new EmployeeViewModel() { Id = 1, Name = "John Doe" },
                new EmployeeViewModel() { Id = 2, Name = "Jane Smith" },
                new EmployeeViewModel() { Id = 3, Name = "Janeasd Smith" }
            };

            empCustomer.Employees = employeeViewModel;
            empCustomer.Customers = customerViewModel;

            return View(empCustomer);
        }
        public IActionResult LoadEmployees()
        {
            return View();
        }
    }
}

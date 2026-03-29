namespace Views.Models
{
    public class EmployeeViewModel
    {

        public int Id { get; set; }

        public string Name { get; set; }

    }


    // TO PASS 2 MODELS i.E LIST OF MODELS

    public class EmployeeCustomerWrapper
    {
        public List<EmployeeViewModel> Employees { get; set; }

        public List<CustomerViewModel> Customers { get; set; }

    }
}

namespace Views.Models
{
    public class CustomerViewModel
    {

        public int Id { get; set; }

        public string Name { get; set; }

        public PartialViewModel partialViewModel { get; set; }

    }
    public class PaetialViewModelWrapper
    {
        public List<CustomerViewModel> Customers { get; set; }
        public PartialViewModel partialViewModel { get; set; }
    }



   
    
}

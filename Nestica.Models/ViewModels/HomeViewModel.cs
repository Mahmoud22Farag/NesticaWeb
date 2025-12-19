namespace Nestica.Models.ViewModels
{
    public class HomeViewModel
    {
       
        public List<Product> Products { get; set; } = new List<Product>();
        public List<Category> Categories { get; set; }
        public List<Product> LatestProducts { get; set; }
        public List<Product> FeaturedProducts { get; set; }

        //public string LatestProducts { get; set; }
    }




}
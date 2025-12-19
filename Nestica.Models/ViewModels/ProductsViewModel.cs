namespace Nestica.Models.ViewModels
{
    public class ProductsViewModel
    {
        public int CurrentPage { get; set; }
        public int TotalPages { get; set; }
 
        public List<Product> Products { get; set; }
        public List<Category> Categories { get; set; }
        public int? SelectedCategoryId { get; set; }
        public string SearchTerm { get; set; }
        public string SortBy { get; set; }
    }
}
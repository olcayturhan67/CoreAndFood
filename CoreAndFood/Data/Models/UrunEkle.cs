namespace CoreAndFood.Data.Models
{
    public class UrunEkle
    {
        public string FoodName { get; set; }
        public string Description { get; set; }
        public double Price { get; set; }
        public IFormFile ImageUrl { get; set; }
        public int Stock { get; set; }
        public int CategoryID { get; set; }
        public Category category { get; set; }
    }
}

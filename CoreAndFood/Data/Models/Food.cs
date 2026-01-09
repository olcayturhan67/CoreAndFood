using System.ComponentModel.DataAnnotations;

namespace CoreAndFood.Data.Models
{
    public class Food
    {
        [Key]
        public int FoodID { get; set; }
        public string FoodName { get; set; }
        public string Description { get; set; }
        public double Price { get; set; }
        public string ImageUrl { get; set; }
        public int Stock { get; set; }

        //İLişkilendirme
        public int CategoryID { get; set; }
        public Category category { get; set; } // propt Catgory sınıfından oluşan categoriy classı oluşuyor ve bunhu diğer alanlşar ınjection etmek öenmli
        

    }
}

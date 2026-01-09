using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CoreAndFood.Data.Models
{
    public class Category
    {
        [Key]
        public int CategoryID { get; set; }

        [Required(ErrorMessage ="Kategori adı Boş Geçilemez...")]
        [StringLength(20,ErrorMessage ="Please maximum enter 4-20 characters", MinimumLength =4)]
        public string CategoryName { get; set; }
        [Required(ErrorMessage = "Description alanı adı Boş Geçilemez...")]
        public string CategoryDescription { get; set; }
        public bool Status { get; set; }

        //her kategori birden fazla yiycekte bulunailir
        public List<Food> Foods { get; set; }          

    }
}

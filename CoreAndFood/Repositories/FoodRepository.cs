using CoreAndFood.Data.Models;
using Microsoft.EntityFrameworkCore;

namespace CoreAndFood.Repositories
{
    public class FoodRepository : GenericRepositroy<Food>
    {
        private readonly Context c;
        public FoodRepository(Context context) : base(context)
        {
            c = context;
        }
        
    }
}

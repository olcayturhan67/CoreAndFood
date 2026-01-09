using CoreAndFood.Data.Models;
using Microsoft.EntityFrameworkCore.Metadata.Internal;

namespace CoreAndFood.Repositories
{
    public class CategoryRepository : GenericRepositroy<Category>
    {
        public CategoryRepository(Context context) : base(context)
        {
        }
    }
}

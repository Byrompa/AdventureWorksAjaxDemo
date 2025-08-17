using Microsoft.EntityFrameworkCore;

namespace AdventureWorksAjaxDemo.Models
{
    public class AdventureWorksContext : DbContext
    {
        public AdventureWorksContext(DbContextOptions<AdventureWorksContext> options) : base(options) { }

        public DbSet<Product> Products { get; set; }
        public DbSet<ProductCategory> ProductCategories { get; set; }
    }

    public class Product
    {
        public int ProductId { get; set; }
        public string Name { get; set; }
        public decimal ListPrice { get; set; }
        public string? Color { get; set; }
        public int ProductCategoryID { get; set; }
    }

    public class ProductCategory
    {
        public int ProductCategoryId { get; set; }
        public string Name { get; set; }
    }
}

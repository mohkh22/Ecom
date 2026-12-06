namespace Ecom.Core.Entities.product
{
    public class Category:BaseEntity<int>
    {
        public string Name { get; set; } = null!;
        public string Description { get; set; } = null!;

        //public virtual ICollection<Product> Products { get; set; } = new HashSet<Product>();

    }
}

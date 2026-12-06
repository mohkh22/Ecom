namespace Ecom.Core.Entities
{
    public class Photo:BaseEntity<int>
    {
        public string ImageName { get; set; } = null!;

        //public int ProductId { get; set; }
        //[ForeignKey(nameof(ProductId))]
        //public virtual Product? Product { get; set; }
    }
}

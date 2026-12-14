using System.ComponentModel.DataAnnotations.Schema;

namespace Ecom.Core.Entities.product
{
    public class Product:BaseEntity<int>
    {
        public string Name { get; set; } = null!; 
        public string Description { get; set; } = null!;
        public decimal NewPrice { get; set; }
        public decimal OldPrice { get; set; }
        public virtual List<Photo> Photos { get; set; } = new List<Photo>();
        public int CategoryId { get; set; }
        [ForeignKey(nameof(CategoryId))]
        public virtual Category Category { get; set; } 
    }
}

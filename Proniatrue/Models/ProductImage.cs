using Proniatrue.Models.Base;

namespace Proniatrue.Models
{
    public class ProductImage:BaseEntity
    {
        public string Image { get; set; }
        //public string Alt { get; set; }
        public bool? IsPrimary { get; set; }
        public int ProductId { get; set; }
        public Product Product { get; set; }
    }
}

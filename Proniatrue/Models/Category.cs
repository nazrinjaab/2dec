using Proniatrue.Models.Base;

namespace Proniatrue.Models
{
    public class Category:BaseEntity
    {
        public string Name { get; set; }
        public List<Product> Products { get; set; }
    }
}

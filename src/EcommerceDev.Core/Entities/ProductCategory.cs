namespace EcommerceDev.Core.Entities
{
    public class ProductCategory : BaseEntity
    {
        public ProductCategory(string name, string subcategory)
        
        {
            Name = name;
            Subcategory = subcategory;
        }

        public string Name { get; set; }
        public string Subcategory { get; set; }
        public List<Product> Products { get; set; } = [];
    }
}

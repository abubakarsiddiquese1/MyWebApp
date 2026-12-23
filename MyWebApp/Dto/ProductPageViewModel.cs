namespace MyWebApp.Dto
{
    public class ProductPageViewModel
    {
        public ProductDto? Product { get; set; }
        public List<ProductDto> Products { get; set; } = new();
    }
}
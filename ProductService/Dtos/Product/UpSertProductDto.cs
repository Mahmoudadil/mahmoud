namespace ProductService.Dtos.Product
{
    public class UpSertProductDto
    {
        public string Name { get; set; }
        public string Description { get; set; }
        public decimal Price { get; set; }
        public string? Image { get; set; }
        public IFormFile? ImageUrl { get; set; }
        public int Quantity { get; set; }
        public int CategoryId { get; set; }
    }
}

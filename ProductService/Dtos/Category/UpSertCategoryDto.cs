namespace ProductService.Dtos.Category
{
    public class UpSertCategoryDto
    {
        public string Name { get; set; } = null!;
        public string? Image { get; set; }
        public IFormFile? ImageUrl { get; set; }
        public string? Description { get; set; }
    }
}


namespace ecoMarket.Application.DTOs
{
    public class ProductDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public int StockQuantity { get; set; }
        public string? ImageUrl { get; set; }
        public bool IsOrganic { get; set; }
        public bool IsBiodegradable { get; set; }
        public bool IsRecyclable { get; set; }
        public string? EcoCertification { get; set; }
        public decimal CarbonFootprint { get; set; }
        public CategoryDto Category { get; set; } = null!;
        public double AverageRating { get; set; }
        public int ReviewCount { get; set; }
    }

    public class CreateProductDto
    {
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public int StockQuantity { get; set; }
        public string? ImageUrl { get; set; }
        public Guid CategoryId { get; set; }
        public bool IsOrganic { get; set; }
        public bool IsBiodegradable { get; set; }
        public bool IsRecyclable { get; set; }
        public string? EcoCertification { get; set; }
        public decimal CarbonFootprint { get; set; }
    }

    public class UpdateProductDto
    {
        public string? Name { get; set; }
        public string? Description { get; set; }
        public decimal? Price { get; set; }
        public int? StockQuantity { get; set; }
        public string? ImageUrl { get; set; }
        public bool? IsOrganic { get; set; }
        public bool? IsBiodegradable { get; set; }
        public bool? IsRecyclable { get; set; }
        public string? EcoCertification { get; set; }
        public decimal? CarbonFootprint { get; set; }
    }
}
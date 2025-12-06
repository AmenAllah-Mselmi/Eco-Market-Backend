using System.ComponentModel.DataAnnotations;

namespace ecoMarket.Domain.Entities
{
    public class Product
    {
        public Product()
        {
            CreatedAt = DateTime.UtcNow;
            IsActive = true;
        }

        public Guid Id { get; set; } = Guid.NewGuid();
        
        [Required]
        [MaxLength(200)]
        public string Name { get; set; } = string.Empty;
        
        [MaxLength(1000)]
        public string Description { get; set; } = string.Empty;
        
        [Range(0, double.MaxValue)]
        public decimal Price { get; set; }
        
        [Range(0, int.MaxValue)]
        public int StockQuantity { get; set; }
        
        public string? ImageUrl { get; set; }
        
        public bool IsOrganic { get; set; }
        public bool IsBiodegradable { get; set; }
        public bool IsRecyclable { get; set; }
        public string? EcoCertification { get; set; }
        public decimal CarbonFootprint { get; set; }
        
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
        
        public bool IsActive { get; set; }
        
        public Guid CategoryId { get; set; }
        
        public virtual Category Category { get; set; } = null!;
        public virtual ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
        public virtual ICollection<ProductReview> Reviews { get; set; } = new List<ProductReview>();
    }
}
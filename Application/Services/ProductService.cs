using ecoMarket.Application.DTOs;
using ecoMarket.Application.Interfaces;
using ecoMarket.Domain.Entities;
using ecoMarket.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace ecoMarket.Application.Services
{
    public class ProductService : IProductService
    {
        private readonly EcoMarketDbContext _context;

        public ProductService(EcoMarketDbContext context)
        {
            _context = context;
        }

        public async Task<PagedResult<ProductDto>> GetProductsAsync(ProductQuery query)
        {
            var productsQuery = _context.Products
                .Include(p => p.Category)
                .Include(p => p.Reviews)
                .Where(p => p.IsActive);

            if (!string.IsNullOrEmpty(query.SearchTerm))
            {
                productsQuery = productsQuery.Where(p => 
                    p.Name.Contains(query.SearchTerm) || 
                    p.Description.Contains(query.SearchTerm));
            }

            if (query.CategoryId.HasValue)
            {
                productsQuery = productsQuery.Where(p => p.CategoryId == query.CategoryId.Value);
            }

            if (query.MinPrice.HasValue)
            {
                productsQuery = productsQuery.Where(p => p.Price >= query.MinPrice.Value);
            }

            if (query.MaxPrice.HasValue)
            {
                productsQuery = productsQuery.Where(p => p.Price <= query.MaxPrice.Value);
            }

            if (query.IsOrganic.HasValue)
            {
                productsQuery = productsQuery.Where(p => p.IsOrganic == query.IsOrganic.Value);
            }

            if (query.IsBiodegradable.HasValue)
            {
                productsQuery = productsQuery.Where(p => p.IsBiodegradable == query.IsBiodegradable.Value);
            }

            productsQuery = query.SortBy?.ToLower() switch
            {
                "price" => query.SortDescending 
                    ? productsQuery.OrderByDescending(p => p.Price)
                    : productsQuery.OrderBy(p => p.Price),
                "name" => query.SortDescending
                    ? productsQuery.OrderByDescending(p => p.Name)
                    : productsQuery.OrderBy(p => p.Name),
                "carbon" => query.SortDescending
                    ? productsQuery.OrderByDescending(p => p.CarbonFootprint)
                    : productsQuery.OrderBy(p => p.CarbonFootprint),
                _ => query.SortDescending
                    ? productsQuery.OrderByDescending(p => p.CreatedAt)
                    : productsQuery.OrderBy(p => p.CreatedAt)
            };

            var totalCount = await productsQuery.CountAsync();

            var products = await productsQuery
                .Skip((query.Page - 1) * query.PageSize)
                .Take(query.PageSize)
                .Select(p => new ProductDto
                {
                    Id = p.Id,
                    Name = p.Name,
                    Description = p.Description,
                    Price = p.Price,
                    StockQuantity = p.StockQuantity,
                    ImageUrl = p.ImageUrl,
                    IsOrganic = p.IsOrganic,
                    IsBiodegradable = p.IsBiodegradable,
                    IsRecyclable = p.IsRecyclable,
                    EcoCertification = p.EcoCertification,
                    CarbonFootprint = p.CarbonFootprint,
                    Category = new CategoryDto
                    {
                        Id = p.Category.Id,
                        Name = p.Category.Name,
                        Description = p.Category.Description
                    },
                    AverageRating = p.Reviews.Any() ? p.Reviews.Average(r => r.Rating) : 0,
                    ReviewCount = p.Reviews.Count
                })
                .ToListAsync();

            return new PagedResult<ProductDto>
            {
                Items = products,
                TotalCount = totalCount,
                Page = query.Page,
                PageSize = query.PageSize
            };
        }

        public async Task<ProductDto?> GetProductByIdAsync(Guid id)
        {
            var product = await _context.Products
                .Include(p => p.Category)
                .Include(p => p.Reviews)
                .FirstOrDefaultAsync(p => p.Id == id && p.IsActive);

            if (product == null) return null;

            return new ProductDto
            {
                Id = product.Id,
                Name = product.Name,
                Description = product.Description,
                Price = product.Price,
                StockQuantity = product.StockQuantity,
                ImageUrl = product.ImageUrl,
                IsOrganic = product.IsOrganic,
                IsBiodegradable = product.IsBiodegradable,
                IsRecyclable = product.IsRecyclable,
                EcoCertification = product.EcoCertification,
                CarbonFootprint = product.CarbonFootprint,
                Category = new CategoryDto
                {
                    Id = product.Category.Id,
                    Name = product.Category.Name,
                    Description = product.Category.Description
                },
                AverageRating = product.Reviews.Any() ? product.Reviews.Average(r => r.Rating) : 0,
                ReviewCount = product.Reviews.Count
            };
        }

        public async Task<ProductDto> CreateProductAsync(CreateProductDto createProductDto)
        {
            var product = new Product
            {
                Name = createProductDto.Name,
                Description = createProductDto.Description,
                Price = createProductDto.Price,
                StockQuantity = createProductDto.StockQuantity,
                ImageUrl = createProductDto.ImageUrl,
                CategoryId = createProductDto.CategoryId,
                IsOrganic = createProductDto.IsOrganic,
                IsBiodegradable = createProductDto.IsBiodegradable,
                IsRecyclable = createProductDto.IsRecyclable,
                EcoCertification = createProductDto.EcoCertification,
                CarbonFootprint = createProductDto.CarbonFootprint
            };

            _context.Products.Add(product);
            await _context.SaveChangesAsync();

            return await GetProductByIdAsync(product.Id) 
                ?? throw new InvalidOperationException("Failed to create product");
        }

        public async Task<ProductDto?> UpdateProductAsync(Guid id, UpdateProductDto updateProductDto)
        {
            var product = await _context.Products.FindAsync(id);
            if (product == null) return null;

            if (!string.IsNullOrEmpty(updateProductDto.Name))
                product.Name = updateProductDto.Name;

            if (!string.IsNullOrEmpty(updateProductDto.Description))
                product.Description = updateProductDto.Description;

            if (updateProductDto.Price.HasValue)
                product.Price = updateProductDto.Price.Value;

            if (updateProductDto.StockQuantity.HasValue)
                product.StockQuantity = updateProductDto.StockQuantity.Value;

            if (updateProductDto.ImageUrl != null)
                product.ImageUrl = updateProductDto.ImageUrl;

            if (updateProductDto.IsOrganic.HasValue)
                product.IsOrganic = updateProductDto.IsOrganic.Value;

            if (updateProductDto.IsBiodegradable.HasValue)
                product.IsBiodegradable = updateProductDto.IsBiodegradable.Value;

            if (updateProductDto.IsRecyclable.HasValue)
                product.IsRecyclable = updateProductDto.IsRecyclable.Value;

            if (updateProductDto.EcoCertification != null)
                product.EcoCertification = updateProductDto.EcoCertification;

            if (updateProductDto.CarbonFootprint.HasValue)
                product.CarbonFootprint = updateProductDto.CarbonFootprint.Value;

            product.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            return await GetProductByIdAsync(id);
        }

        public async Task<bool> DeleteProductAsync(Guid id)
        {
            var product = await _context.Products.FindAsync(id);
            if (product == null) return false;

            product.IsActive = false;
            product.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<List<CategoryDto>> GetCategoriesAsync()
        {
            return await _context.Categories
                .Select(c => new CategoryDto
                {
                    Id = c.Id,
                    Name = c.Name,
                    Description = c.Description,
                    ImageUrl = c.ImageUrl
                })
                .ToListAsync();
        }
    }
}
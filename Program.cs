using ecoMarket.Application.Interfaces;
using ecoMarket.Application.Services;
using ecoMarket.Domain.Entities;
using ecoMarket.Infrastructure.Data;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();

// Configure Swagger with JWT support
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo 
    { 
        Title = "ecoMarket API", 
        Version = "v1",
        Description = "API pour la plateforme d'achat de produits écologiques ecoMarket",
        Contact = new OpenApiContact
        {
            Name = "Support ecoMarket",
            Email = "support@ecomarket.com"
        }
    });
    
    // Add JWT Authentication to Swagger
    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Description = @"JWT Authorization header using the Bearer scheme. 
                      Enter your token in the text input below.
                      Example: 'Bearer eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...'",
        Name = "Authorization",
        In = ParameterLocation.Header,
        Type = SecuritySchemeType.ApiKey,
        Scheme = "Bearer"
    });
    
    c.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = "Bearer"
                },
                Scheme = "oauth2",
                Name = "Bearer",
                In = ParameterLocation.Header
            },
            new List<string>()
        }
    });
});

// Database Configuration for MySQL
builder.Services.AddDbContext<EcoMarketDbContext>(options =>
    options.UseMySql(
        builder.Configuration.GetConnectionString("DefaultConnection"),
        new MySqlServerVersion(new Version(8, 0, 21))
    ));

// JWT Authentication
var jwtKey = builder.Configuration["Jwt:Key"] ?? throw new InvalidOperationException("JWT Key is not configured");
var jwtIssuer = builder.Configuration["Jwt:Issuer"] ?? throw new InvalidOperationException("JWT Issuer is not configured");
var jwtAudience = builder.Configuration["Jwt:Audience"] ?? throw new InvalidOperationException("JWT Audience is not configured");

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey)),
            ValidateIssuer = true,
            ValidIssuer = jwtIssuer,
            ValidateAudience = true,
            ValidAudience = jwtAudience,
            ValidateLifetime = true,
            ClockSkew = TimeSpan.Zero
        };
    });

// Services
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<IProductService, ProductService>();
builder.Services.AddScoped<IOrderService, OrderService>();

// CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

// Add HttpContextAccessor
builder.Services.AddHttpContextAccessor();

var app = builder.Build();

// Configure the HTTP request pipeline
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "ecoMarket API v1");
        c.RoutePrefix = string.Empty;
    });
}

app.UseHttpsRedirection();
app.UseCors("AllowAll");
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

// Database Migration and Seeding
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    try
    {
        var context = services.GetRequiredService<EcoMarketDbContext>();
        context.Database.Migrate();
        await InitializeSeedData(context, services);
    }
    catch (Exception ex)
    {
        var logger = services.GetRequiredService<ILogger<Program>>();
        logger.LogError(ex, "An error occurred while migrating or seeding the database.");
    }
}

app.Run();

// Seed Data Function inside Program.cs
async Task InitializeSeedData(EcoMarketDbContext context, IServiceProvider serviceProvider)
{
    // Seed Categories
    if (!context.Categories.Any())
    {
        var categories = new[]
        {
            new Category 
            { 
                Id = Guid.NewGuid(),
                Name = "Alimentation Bio", 
                Description = "Produits alimentaires biologiques et naturels",
                ImageUrl = "/images/categories/bio-food.jpg"
            },
            new Category 
            { 
                Id = Guid.NewGuid(),
                Name = "Cosmétiques Naturels", 
                Description = "Cosmétiques et soins naturels sans produits chimiques",
                ImageUrl = "/images/categories/natural-cosmetics.jpg"
            },
            new Category 
            { 
                Id = Guid.NewGuid(),
                Name = "Maison Écologique", 
                Description = "Produits pour une maison durable et écologique",
                ImageUrl = "/images/categories/eco-home.jpg"
            },
            new Category 
            { 
                Id = Guid.NewGuid(),
                Name = "Hygiène Zéro Déchet", 
                Description = "Produits d'hygiène réutilisables et écologiques",
                ImageUrl = "/images/categories/zero-waste.jpg"
            }
        };

        await context.Categories.AddRangeAsync(categories);
        await context.SaveChangesAsync();
    }

    // Create default admin user if not exists
    if (!context.Users.Any(u => u.Email == "admin@ecomarket.com"))
    {
        using var scope = serviceProvider.CreateScope();
        var authService = scope.ServiceProvider.GetRequiredService<IAuthService>();
        
        try
        {
            await authService.RegisterAsync(new ecoMarket.Application.DTOs.RegisterDto
            {
                FirstName = "Admin",
                LastName = "EcoMarket",
                Email = "admin@ecomarket.com",
                Password = "Admin123!",
                Phone = "+1234567890",
                Address = "123 Admin Street, Eco City"
            });

            // Update user role to Admin
            var adminUser = await context.Users.FirstAsync(u => u.Email == "admin@ecomarket.com");
            adminUser.Role = UserRole.Admin;
            await context.SaveChangesAsync();
            
            Console.WriteLine("Admin user created successfully");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error creating admin user: {ex.Message}");
        }
    }

    // Seed Sample Products
    if (!context.Products.Any())
    {
        var categories = await context.Categories.ToListAsync();
        var alimentationBio = categories.First(c => c.Name == "Alimentation Bio");
        var cosmetiquesNaturels = categories.First(c => c.Name == "Cosmétiques Naturels");
        var maisonEcologique = categories.First(c => c.Name == "Maison Écologique");
        var hygieneZeroDechet = categories.First(c => c.Name == "Hygiène Zéro Déchet");

        var products = new[]
        {
            // Alimentation Bio
            new Product
            {
                Id = Guid.NewGuid(),
                Name = "Miel Bio de Lavande",
                Description = "Miel biologique récolté dans les champs de lavande de Provence. 100% naturel et artisanal.",
                Price = 12.50m,
                StockQuantity = 50,
                ImageUrl = "/images/products/lavender-honey.jpg",
                CategoryId = alimentationBio.Id,
                IsOrganic = true,
                IsBiodegradable = true,
                IsRecyclable = true,
                EcoCertification = "AB",
                CarbonFootprint = 0.5m
            },
            new Product
            {
                Id = Guid.NewGuid(),
                Name = "Café Équitable Bio",
                Description = "Café grains arabica issu du commerce équitable et de l'agriculture biologique.",
                Price = 8.90m,
                StockQuantity = 100,
                ImageUrl = "/images/products/fair-coffee.jpg",
                CategoryId = alimentationBio.Id,
                IsOrganic = true,
                IsBiodegradable = true,
                IsRecyclable = true,
                EcoCertification = "FairTrade",
                CarbonFootprint = 1.2m
            },

            // Cosmétiques Naturels
            new Product
            {
                Id = Guid.NewGuid(),
                Name = "Shampoing Solide à l'Argile",
                Description = "Shampoing solide naturel à base d'argile verte pour cheveux normaux à gras. Zéro déchet.",
                Price = 9.90m,
                StockQuantity = 75,
                ImageUrl = "/images/products/solid-shampoo.jpg",
                CategoryId = cosmetiquesNaturels.Id,
                IsOrganic = true,
                IsBiodegradable = true,
                IsRecyclable = true,
                EcoCertification = "Cosmebio",
                CarbonFootprint = 0.1m
            },

            // Maison Écologique
            new Product
            {
                Id = Guid.NewGuid(),
                Name = "Brosse de Nettoyage en Bois",
                Description = "Brosse de nettoyage écologique en bois naturel et fibres végétales. Alternative zéro déchet.",
                Price = 15.90m,
                StockQuantity = 30,
                ImageUrl = "/images/products/wooden-brush.jpg",
                CategoryId = maisonEcologique.Id,
                IsOrganic = false,
                IsBiodegradable = true,
                IsRecyclable = true,
                EcoCertification = "FSC",
                CarbonFootprint = 0.3m
            },

            // Hygiène Zéro Déchet
            new Product
            {
                Id = Guid.NewGuid(),
                Name = "Brosse à Dents en Bambou",
                Description = "Brosse à dents écologique en bambou avec poils en nylon compostable. Emballage recyclable.",
                Price = 4.50m,
                StockQuantity = 200,
                ImageUrl = "/images/products/bamboo-toothbrush.jpg",
                CategoryId = hygieneZeroDechet.Id,
                IsOrganic = false,
                IsBiodegradable = true,
                IsRecyclable = true,
                EcoCertification = null,
                CarbonFootprint = 0.2m
            }
        };

        await context.Products.AddRangeAsync(products);
        await context.SaveChangesAsync();
    }
}
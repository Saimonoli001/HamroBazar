
using System.Security.Claims;
using HamroBazar.Data;
using HamroBazar.DTOs.Products;
using HamroBazar.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HamroBazar.Controllers;

[Route("api/[controller]")]
[ApiController]
[Authorize]
public class ProductController : ControllerBase
{
    private readonly HamroBazarDbContext _context;

    public ProductController(HamroBazarDbContext context)
    {
        _context = context;
    }

    // GET: api/Product
    // View all active products
    [HttpGet]
    [AllowAnonymous]
    public async Task<IActionResult> GetAllProducts()
    {
        var products = await _context.Products
            .Where(p => p.ListingStatus == "Active")
            .Select(p => new
            {
                p.ProductId,
                p.ProductName,
                p.Description,
                p.Unit,
                p.PricePerUnit,
                p.AvailableQuantity,
                p.HarvestDate,
                p.ExpiryDate,
                p.StorageType,
                p.ListingStatus,
                p.CategoryId,
                CategoryName = p.Category.CategoryName,
                p.FarmerId
            })
            .ToListAsync();

        return Ok(products);
    }

    // GET: api/Product/5
    // View a single active product
    [HttpGet("{id:int}")]
    [AllowAnonymous]
    public async Task<IActionResult> GetProductById(int id)
    {
        var product = await _context.Products
            .Where(p => p.ProductId == id &&
                        p.ListingStatus == "Active")
            .Select(p => new
            {
                p.ProductId,
                p.ProductName,
                p.Description,
                p.Unit,
                p.PricePerUnit,
                p.AvailableQuantity,
                p.HarvestDate,
                p.ExpiryDate,
                p.StorageType,
                p.ListingStatus,
                p.CategoryId,
                CategoryName = p.Category.CategoryName,
                p.FarmerId
            })
            .FirstOrDefaultAsync();

        if (product == null)
            return NotFound(new { message = "Product not found." });

        return Ok(product);
    }

    // POST: api/Product
    // Farmer adds a product
    [HttpPost]
    [Authorize(Roles = "Farmer")]
    public async Task<IActionResult> CreateProduct(
        [FromBody] CreateProductDto request)
    {
        if (request.HarvestDate.HasValue &&
            request.ExpiryDate.HasValue &&
            request.ExpiryDate < request.HarvestDate)
        {
            return BadRequest(new
            {
                message = "Expiry date cannot be earlier than harvest date."
            });
        }

        var userIdValue = User.FindFirstValue(
            ClaimTypes.NameIdentifier);

        if (!int.TryParse(userIdValue, out int userId))
            return Unauthorized();

        var farmer = await _context.FarmerProfiles
            .FirstOrDefaultAsync(f => f.UserId == userId);

        if (farmer == null)
            return BadRequest(new
            {
                message = "Farmer profile not found."
            });

        var categoryExists = await _context.Categories
            .AnyAsync(c => c.CategoryId == request.CategoryId &&
                           c.IsActive);

        if (!categoryExists)
            return BadRequest(new
            {
                message = "Invalid or inactive category."
            });

        var product = new Product
        {
            FarmerId = farmer.FarmerId,
            CategoryId = request.CategoryId,
            ProductName = request.ProductName.Trim(),
            Description = request.Description?.Trim(),
            Unit = request.Unit.Trim(),
            PricePerUnit = request.PricePerUnit,
            AvailableQuantity = request.AvailableQuantity,
            HarvestDate = request.HarvestDate,
            ExpiryDate = request.ExpiryDate,
            StorageType = request.StorageType?.Trim(),
            ListingStatus = "Active",
            CreatedAt = DateTime.UtcNow
        };

        _context.Products.Add(product);
        await _context.SaveChangesAsync();

        return CreatedAtAction(
            nameof(GetProductById),
            new { id = product.ProductId },
            new
            {
                message = "Product created successfully.",
                product.ProductId,
                product.ProductName,
                product.FarmerId,
                product.CategoryId
            });
    }

    // GET: api/Product/my-products
    // Farmer views own products
    [HttpGet("my-products")]
    [Authorize(Roles = "Farmer")]
    public async Task<IActionResult> GetMyProducts()
    {
        var userIdValue = User.FindFirstValue(
            ClaimTypes.NameIdentifier);

        if (!int.TryParse(userIdValue, out int userId))
            return Unauthorized();

        var farmer = await _context.FarmerProfiles
            .FirstOrDefaultAsync(f => f.UserId == userId);

        if (farmer == null)
            return NotFound(new
            {
                message = "Farmer profile not found."
            });

        var products = await _context.Products
            .Where(p => p.FarmerId == farmer.FarmerId)
            .Select(p => new
            {
                p.ProductId,
                p.ProductName,
                p.Description,
                p.Unit,
                p.PricePerUnit,
                p.AvailableQuantity,
                p.HarvestDate,
                p.ExpiryDate,
                p.StorageType,
                p.ListingStatus,
                p.CategoryId,
                CategoryName = p.Category.CategoryName
            })
            .ToListAsync();

        return Ok(products);
    }

    // PUT: api/Product/5
    // Farmer updates own product
    [HttpPut("{id:int}")]
    [Authorize(Roles = "Farmer")]
    public async Task<IActionResult> UpdateProduct(
        int id,
        [FromBody] UpdateProductDto request)
    {
        var userIdValue = User.FindFirstValue(
            ClaimTypes.NameIdentifier);

        if (!int.TryParse(userIdValue, out int userId))
            return Unauthorized();

        var farmer = await _context.FarmerProfiles
            .FirstOrDefaultAsync(f => f.UserId == userId);

        if (farmer == null)
            return NotFound(new
            {
                message = "Farmer profile not found."
            });

        var product = await _context.Products
            .FirstOrDefaultAsync(p =>
                p.ProductId == id &&
                p.FarmerId == farmer.FarmerId);

        if (product == null)
            return NotFound(new
            {
                message = "Product not found or you do not own this product."
            });

        if (request.HarvestDate.HasValue &&
            request.ExpiryDate.HasValue &&
            request.ExpiryDate < request.HarvestDate)
        {
            return BadRequest(new
            {
                message = "Expiry date cannot be earlier than harvest date."
            });
        }

        var categoryExists = await _context.Categories
            .AnyAsync(c => c.CategoryId == request.CategoryId &&
                           c.IsActive);

        if (!categoryExists)
            return BadRequest(new
            {
                message = "Invalid or inactive category."
            });

        product.ProductName = request.ProductName.Trim();
        product.Description = request.Description?.Trim();
        product.Unit = request.Unit.Trim();
        product.PricePerUnit = request.PricePerUnit;
        product.AvailableQuantity = request.AvailableQuantity;
        product.HarvestDate = request.HarvestDate;
        product.ExpiryDate = request.ExpiryDate;
        product.StorageType = request.StorageType?.Trim();
        product.CategoryId = request.CategoryId;
        product.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        return Ok(new
        {
            message = "Product updated successfully.",
            product.ProductId,
            product.ProductName
        });
    }

    // DELETE: api/Product/5
    // Soft delete: marks product as inactive
    [HttpDelete("{id:int}")]
    [Authorize(Roles = "Farmer")]
    public async Task<IActionResult> DeleteProduct(int id)
    {
        var userIdValue = User.FindFirstValue(
            ClaimTypes.NameIdentifier);

        if (!int.TryParse(userIdValue, out int userId))
            return Unauthorized();

        var farmer = await _context.FarmerProfiles
            .FirstOrDefaultAsync(f => f.UserId == userId);

        if (farmer == null)
            return NotFound(new
            {
                message = "Farmer profile not found."
            });

        var product = await _context.Products
            .FirstOrDefaultAsync(p =>
                p.ProductId == id &&
                p.FarmerId == farmer.FarmerId);

        if (product == null)
            return NotFound(new
            {
                message = "Product not found or you do not own this product."
            });

        product.ListingStatus = "Inactive";
        product.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        return Ok(new
        {
            message = "Product listing deactivated successfully."
        });
    }
}

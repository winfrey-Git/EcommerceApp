using Ecommerce.Domain.Entities;
using Ecommerce.Domain.Interfaces.Categories;
using Ecommerce.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Ecommerce.Infrastructure.Repositories.Categories;

public class CategoryRepository : ICategoryRepository
{
    private readonly AppDbContext _context;

    public CategoryRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Category>> GetAllCategoriesAsync()
    {
        return await _context.Categories
            .Include(c => c.SubCategories)
            .Where(c => !c.IsDeleted)
            .ToListAsync();
    }

    public async Task<Category?> GetCategoryByIdAsync(int id)
    {
        return await _context.Categories
            .Include(c => c.SubCategories)
            .FirstOrDefaultAsync(c => c.Id == id && !c.IsDeleted);
    }

    public async Task<Category?> GetCategoryBySlugAsync(string slug)
    {
        return await _context.Categories
            .FirstOrDefaultAsync(c => c.Slug == slug && !c.IsDeleted);
    }

    public async Task<IEnumerable<Category>> GetRootCategoriesAsync()
    {
        return await _context.Categories
            .Where(c => c.ParentCategoryId == null && !c.IsDeleted)
            .ToListAsync();
    }

    public async Task<IEnumerable<Category>> GetSubCategoriesAsync(int parentId)
    {
        return await _context.Categories
            .Where(c => c.ParentCategoryId == parentId && !c.IsDeleted)
            .ToListAsync();
    }

    public async Task AddCategoryAsync(Category category)
    {
        await _context.Categories.AddAsync(category);
    }

    public Task UpdateCategoryAsync(Category category)
    {
        _context.Categories.Update(category);
        return Task.CompletedTask;
    }

    public async Task DeleteCategoryAsync(int id)
    {
        var category = await _context.Categories.FindAsync(id);
        if (category is not null)
        {
            category.SoftDelete();
            _context.Categories.Update(category);
        }
    }
    public async Task<Category?> GetSubCategoryWithProductsAsync(int subCategoryId)
    {
        return await _context.Categories
            .Include(c => c.ParentCategory)
            .Include(c => c.Products)
                .ThenInclude(p => p.ProductImages)
            .FirstOrDefaultAsync(c => c.Id == subCategoryId
                                    && c.ParentCategoryId != null
                                    && !c.IsDeleted);
    }

    public async Task<IEnumerable<Product>> GetProductsBySubCategoryAsync(int subCategoryId)
    {
        return await _context.Products
            .Include(p => p.ProductImages)
            .Include(p => p.Category)
            .Where(p => p.CategoryId == subCategoryId
                     && p.IsActive
                     && !p.IsDeleted)
            .ToListAsync();
    }
}
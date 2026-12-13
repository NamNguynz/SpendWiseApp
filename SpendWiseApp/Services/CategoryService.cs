using Microsoft.EntityFrameworkCore;
using SpendWiseApp.Data;
using SpendWiseApp.Models.Entities;
using SpendWiseApp.Shared;
using System;
using System.Collections.Generic;
using System.Text;

namespace SpendWiseApp.Services
{
    public class CategoryService
    {
        private readonly IDbContextFactory<AppDBContext> _factory;

        public CategoryService(IDbContextFactory<AppDBContext> factory)
        {
            _factory = factory;
        }

        public async Task<IReadOnlyCollection<CategoryEntity>> GetAsync(CategoryType? type = null)
        {
            await using var db = await _factory.CreateDbContextAsync();
            IQueryable<CategoryEntity> query = db.Categories;

            if (type is not null)
                query = query.Where(c => c.Type == type);

            return await query.OrderBy(c => c.CategoryName).ToListAsync();
        }

        public async Task<CategoryEntity?> GetByIdAsync(int id)
        {
            await using var db = await _factory.CreateDbContextAsync();
            return await db.Categories.FindAsync(id);
        }

        public async Task<string?> CreateAsync(CategoryEntity category)
        {
            await using var db = await _factory.CreateDbContextAsync();

            var error = Validate(category);
            if (error is not null)
                return error;

            var name = category.CategoryName.Trim();
            if (await db.Categories.AnyAsync(c => c.CategoryName == name && c.Type == category.Type))
                return "Danh mục đã tồn tại.";

            var entity = new CategoryEntity
            {
                CategoryName = name,
                Type = category.Type,
                Icon = NormalizeIcon(category.Icon)
            };

            db.Categories.Add(entity);

            try
            {
                await db.SaveChangesAsync();
            }
            catch (DbUpdateException)
            {
                return "Không thể thêm danh mục. Vui lòng kiểm tra lại dữ liệu.";
            }

            return null;
        }

        public async Task<string?> UpdateAsync(CategoryEntity category)
        {
            await using var db = await _factory.CreateDbContextAsync();
            var existing = await db.Categories.FindAsync(category.Id);
            if (existing is null)
                return "Không tìm thấy danh mục.";

            var error = Validate(category);
            if (error is not null)
                return error;

            var name = category.CategoryName.Trim();
            if (await db.Categories.AnyAsync(c => c.Id != category.Id && c.CategoryName == name && c.Type == category.Type))
                return "Danh mục đã tồn tại.";

            existing.CategoryName = name;
            existing.Type = category.Type;
            existing.Icon = NormalizeIcon(category.Icon);

            try
            {
                await db.SaveChangesAsync();
            }
            catch (DbUpdateException)
            {
                return "Không thể cập nhật danh mục. Vui lòng kiểm tra lại dữ liệu.";
            }

            return null;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            await using var db = await _factory.CreateDbContextAsync();
            var existing = await db.Categories.FindAsync(id);
            if (existing is null)
                return false;
            
            var inUse = await db.Transactions.AnyAsync(t => t.CategoryId == id) || await db.Budgets.AnyAsync(b => b.CategoryId == id);
            if (inUse)
                return false;

            db.Categories.Remove(existing);
            await db.SaveChangesAsync();
            return true;
        }

        private static string? Validate(CategoryEntity category)
        {
            if (string.IsNullOrWhiteSpace(category.CategoryName))
                return "Tên danh mục không được để trống.";

            if (category.CategoryName.Trim().Length > 100)
                return "Tên danh mục tối đa 100 ký tự.";

            if (!IconCatalog.IsValidCategoryIcon(NormalizeIcon(category.Icon)))
                return "Icon không hợp lệ.";

            return null;
        }

        private static string NormalizeIcon(string? icon) =>
            string.IsNullOrWhiteSpace(icon) ? IconCatalog.DefaultKey : icon.Trim();
    }
}

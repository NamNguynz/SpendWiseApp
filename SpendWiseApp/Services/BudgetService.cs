using Microsoft.EntityFrameworkCore;
using SpendWiseApp.Data;
using SpendWiseApp.Models.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace SpendWiseApp.Services
{
    public class BudgetService
    {
        private readonly IDbContextFactory<AppDBContext> _factory;

        public BudgetService(IDbContextFactory<AppDBContext> factory)
        {
            _factory = factory;
        }

        public async Task<(IReadOnlyCollection<BudgetEntity>, int Total)> GetAsync(int? month, int? year, int? categoryId, int pageNumber, int pageSize)
        {
            await using var db = await _factory.CreateDbContextAsync();
            IQueryable<BudgetEntity> query = db.Budgets;

            if (month is not null)
                query = query.Where(b => b.Month == month);
            if (year is not null)
                query = query.Where(b => b.Year == year);
            if (categoryId is not null)
                query = query.Where(b => b.CategoryId == categoryId);

            pageNumber = Math.Max(pageNumber, 1);
            pageSize = Math.Max(pageSize, 1);

            var total = await query.CountAsync();
            var items = await query.OrderByDescending(b => b.Year).ThenByDescending(b => b.Month).ThenBy(b => b.Title).Skip((pageNumber - 1) * pageSize).Take(pageSize).ToListAsync();

            return (items, total);
        }

        public async Task<BudgetEntity?> GetByIdAsync(int id)
        {
            await using var db = await _factory.CreateDbContextAsync();
            return await db.Budgets.FindAsync(id);
        }

        public async Task<string?> CreateAsync(BudgetEntity budget)
        {
            await using var db = await _factory.CreateDbContextAsync();

            var error = Validate(budget);
            if (error is not null)
                return error;
            if (budget.CategoryId is not null && !await db.Categories.AnyAsync(c => c.Id == budget.CategoryId))
                return "Danh mục không tồn tại.";
            if (await IsDuplicatedAsync(db, budget, null))
                return DuplicatedMessage(budget);

            var entity = new BudgetEntity
            {
                CategoryId = budget.CategoryId,
                Title = budget.Title.Trim(),
                Amount = budget.Amount,
                Month = budget.Month,
                Year = budget.Year
            };

            db.Budgets.Add(entity);

            try
            {
                await db.SaveChangesAsync();
            }
            catch (DbUpdateException)
            {
                return "Không thể thêm ngân sách. Vui lòng kiểm tra lại dữ liệu.";
            }

            return null;
        }

        public async Task<string?> UpdateAsync(BudgetEntity budget)
        {
            await using var db = await _factory.CreateDbContextAsync();
            var existing = await db.Budgets.FindAsync(budget.Id);
            if (existing is null)
                return "Không tìm thấy ngân sách.";

            var error = Validate(budget);
            if (error is not null)
                return error;
            if (budget.CategoryId is not null && !await db.Categories.AnyAsync(c => c.Id == budget.CategoryId))
                return "Danh mục không tồn tại.";
            if (await IsDuplicatedAsync(db, budget, budget.Id))
                return DuplicatedMessage(budget);

            existing.CategoryId = budget.CategoryId;
            existing.Title = budget.Title.Trim();
            existing.Amount = budget.Amount;
            existing.Month = budget.Month;
            existing.Year = budget.Year;

            try
            {
                await db.SaveChangesAsync();
            }
            catch (DbUpdateException)
            {
                return "Không thể cập nhật ngân sách. Vui lòng kiểm tra lại dữ liệu.";
            }

            return null;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            await using var db = await _factory.CreateDbContextAsync();
            var existing = await db.Budgets.FindAsync(id);
            if (existing is null)
                return false;

            db.Budgets.Remove(existing);
            await db.SaveChangesAsync();
            return true;
        }

        private static string? Validate(BudgetEntity budget)
        {
            if (string.IsNullOrWhiteSpace(budget.Title))
                return "Tên ngân sách không được để trống.";
            if (budget.Title.Trim().Length > 100)
                return "Tên ngân sách tối đa 100 ký tự.";
            if (budget.Amount <= 0)
                return "Hạn mức phải lớn hơn 0.";
            if (budget.Month < 1 || budget.Month > 12)
                return "Tháng phải nằm trong khoảng 1 đến 12.";
            if (budget.Year < 1)
                return "Năm không hợp lệ.";

            return null;
        }

        private static Task<bool> IsDuplicatedAsync(AppDBContext db, BudgetEntity budget, int? excludeId)
        {
            var query = db.Budgets.Where(b => b.Month == budget.Month && b.Year == budget.Year);

            if (budget.CategoryId is null)
                query = query.Where(b => b.CategoryId == null);
            else
                query = query.Where(b => b.CategoryId == budget.CategoryId);
            if (excludeId is not null)
                query = query.Where(b => b.Id != excludeId);

            return query.AnyAsync();
        }

        private static string DuplicatedMessage(BudgetEntity budget)
        {
            return budget.CategoryId is null ? $"Đã có ngân sách chung cho tháng {budget.Month}/{budget.Year}." : $"Đã có ngân sách cho danh mục này trong tháng {budget.Month}/{budget.Year}.";
        }
    }
}

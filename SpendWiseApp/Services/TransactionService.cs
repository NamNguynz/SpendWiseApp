using Microsoft.EntityFrameworkCore;
using SpendWiseApp.Data;
using SpendWiseApp.Models.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace SpendWiseApp.Services
{
    public class TransactionService
    {
        private readonly IDbContextFactory<AppDBContext> _factory;

        public TransactionService(IDbContextFactory<AppDBContext> factory)
        {
            _factory = factory;
        }

        public async Task<(IReadOnlyCollection<TransactionEntity> Items, int Total)> GetAsync(string? title, long? amount, DateTime? date, int? categoryId, int pageNumber, int pageSize)
        {
            await using var db = await _factory.CreateDbContextAsync();
            IQueryable<TransactionEntity> query = db.Transactions;

            if (!string.IsNullOrWhiteSpace(title))
            {
                var keyword = title.Trim().ToLower();
                query = query.Where(t => t.Title.ToLower().Contains(keyword));
            }
            if (amount is not null)
                query = query.Where(t => t.Amount == amount);
            if (date is not null)
            {
                var start = date.Value.Date;
                var end = start.AddDays(1);
                query = query.Where(t => t.Date >= start && t.Date < end);
            }
            if (categoryId is not null)
                query = query.Where(t => t.CategoryId == categoryId);

            pageNumber = Math.Max(pageNumber, 1);
            pageSize = Math.Max(pageSize, 1);

            var total = await query.CountAsync();
            var items = await query.Include(t => t.Category).OrderByDescending(t => t.Date).ThenByDescending(t => t.Id).Skip((pageNumber - 1) * pageSize).Take(pageSize).ToListAsync();

            return (items, total);
        }

        public async Task<TransactionEntity?> GetByIdAsync(int id)
        {
            await using var db = await _factory.CreateDbContextAsync();
            return await db.Transactions.Include(t => t.Category).FirstOrDefaultAsync(t => t.Id == id);
        }

        public async Task<string?> CreateAsync(TransactionEntity transaction)
        {
            await using var db = await _factory.CreateDbContextAsync();

            var error = Validate(transaction);
            if (error is not null)
                return error;
            if (!await db.Categories.AnyAsync(c => c.Id == transaction.CategoryId))
                return "Danh mục không tồn tại.";

            var entity = new TransactionEntity
            {
                Title = transaction.Title.Trim(),
                Amount = transaction.Amount,
                Date = transaction.Date,
                CategoryId = transaction.CategoryId,
                Description = transaction.Description
            };

            db.Transactions.Add(entity);
            try
            {
                await db.SaveChangesAsync();
            }
            catch (DbUpdateException)
            {
                return "Không thể thêm giao dịch. Vui lòng kiểm tra lại dữ liệu.";
            }

            return null;
        }

        public async Task<string?> UpdateAsync(TransactionEntity transaction)
        {
            await using var db = await _factory.CreateDbContextAsync();
            var existing = await db.Transactions.FindAsync(transaction.Id);
            if (existing is null)
                return "Không tìm thấy giao dịch.";
            var error = Validate(transaction);
            if (error is not null)
                return error;
            if (!await db.Categories.AnyAsync(c => c.Id == transaction.CategoryId))
                return "Danh mục không tồn tại.";

            existing.Title = transaction.Title.Trim();
            existing.Amount = transaction.Amount;
            existing.Date = transaction.Date;
            existing.CategoryId = transaction.CategoryId;
            existing.Description = transaction.Description;

            try
            {
                await db.SaveChangesAsync();
            }
            catch (DbUpdateException)
            {
                return "Không thể cập nhật giao dịch. Vui lòng kiểm tra lại dữ liệu.";
            }

            return null;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            await using var db = await _factory.CreateDbContextAsync();
            var existing = await db.Transactions.FindAsync(id);
            if (existing is null)
                return false;

            db.Transactions.Remove(existing);
            await db.SaveChangesAsync();
            return true;
        }

        private static string? Validate(TransactionEntity transaction)
        {
            if (string.IsNullOrWhiteSpace(transaction.Title))
                return "Tên giao dịch không được để trống.";
            if (transaction.Title.Trim().Length > 100)
                return "Tên giao dịch tối đa 100 ký tự.";
            if (transaction.Amount <= 0)
                return "Số tiền phải lớn hơn 0.";
            if (transaction.Description is not null && transaction.Description.Length > 500)
                return "Mô tả tối đa 500 ký tự.";

            return null;
        }
    }
}

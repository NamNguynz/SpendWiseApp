using Microsoft.EntityFrameworkCore;
using SpendWiseApp.Data;
using SpendWiseApp.Models.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace SpendWiseApp.Services
{
    public class ReportService
    {
        private readonly IDbContextFactory<AppDBContext> _factory;

        public ReportService(IDbContextFactory<AppDBContext> factory)
        {
            _factory = factory;
        }

        // Tổng thu nhập và chi tiêu trong một tháng.
        public async Task<(long Income, long Expense)> GetMonthAsync(int month, int year)
        {
            await using var db = await _factory.CreateDbContextAsync();
            var start = new DateTime(year, month, 1);
            var end = start.AddMonths(1);

            return await GetTotalsAsync(db, db.Transactions.Where(t => t.Date >= start && t.Date < end));
        }

        // Số dư lũy kế đến hết tháng được chọn: tổng thu - tổng chi của mọi giao dịch trước mốc cuối tháng.
        public async Task<long> GetBalanceAsync(int month, int year)
        {
            await using var db = await _factory.CreateDbContextAsync();
            var end = new DateTime(year, month, 1).AddMonths(1);

            var totals = await GetTotalsAsync(db, db.Transactions.Where(t => t.Date < end));
            return totals.Income - totals.Expense;
        }

        private static async Task<(long Income, long Expense)> GetTotalsAsync(AppDBContext db, IQueryable<TransactionEntity> query)
        {
            var totals = await query
                .GroupBy(t => t.Category.Type)
                .Select(g => new { Type = g.Key, Total = g.Sum(t => t.Amount) })
                .ToListAsync();

            return (totals.Where(x => x.Type == CategoryType.Income).Sum(x => x.Total),
                    totals.Where(x => x.Type == CategoryType.Expense).Sum(x => x.Total));
        }
    }
}

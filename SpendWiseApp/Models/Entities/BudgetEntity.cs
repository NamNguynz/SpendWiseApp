using System;
using System.Collections.Generic;
using System.Text;

namespace SpendWiseApp.Models.Entities
{
    public class BudgetEntity
    {
        public int Id { get; set; }
        public int? CategoryId { get; set; }
        public string Title { get; set; } = string.Empty;
        public long Amount { get; set; }
        public int Month { get; set; }
        public int Year { get; set; }
        public CategoryEntity category { get; set; } = null!;
    }
}

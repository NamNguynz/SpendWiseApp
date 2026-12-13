using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace SpendWiseApp.Models.Entities
{
    public enum CategoryType
    {
        Income,
        Expense
    }
    public class CategoryEntity
    {
        public int Id { get; set; }
        [Required]
        public string CategoryName { get; set; } = string.Empty;
        public CategoryType Type { get; set; }
        public string Icon { get; set; } = "wallet-cards";
        public ICollection<TransactionEntity> Transactions { get; set; } = new List<TransactionEntity>();
        public ICollection<BudgetEntity> Budgets { get; set; } = new List<BudgetEntity>();
    }
}

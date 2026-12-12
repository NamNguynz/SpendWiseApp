using System;
using System.Collections.Generic;
using System.Text;

namespace SpendWiseApp.Models.Entities
{
    public class TransactionEntity
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public long Amount { get; set; }
        public DateTime Date { get; set; }
        public int CategoryId { get; set; }
        public string Description { get; set; } = string.Empty;
        public CategoryEntity Category { get; set; } = null!;
    }
}

using System;
using System.Collections.Generic;
using System.Text;

namespace FinanceApp.Models
{
    public class Category
    {
        public int Id { get; private set; }
        public string CategoryName { get; private set; }
        public string Type { get; private set; }

        public Category() { }
        public Category(int id, string categoryName, string type)
        {
            Id = id;
            CategoryName = categoryName;
            Type = type;
        }
    }
}

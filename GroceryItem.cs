using System;

namespace PantryPal
{
    // Model class: one grocery item
    public class GroceryItem
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int Quantity { get; set; }
        public DateTime ExpirationDate { get; set; }

        // Shown in the grid: Good, Nearly Expired, or Expired
        public string Status
        {
            get
            {
                int daysLeft = (ExpirationDate.Date - DateTime.Today).Days;

                if (daysLeft < 0)
                {
                    return "Expired";
                }
                else if (daysLeft <= 7)
                {
                    return "Nearly Expired";
                }
                else
                {
                    return "Good";
                }
            }
        }
    }
}

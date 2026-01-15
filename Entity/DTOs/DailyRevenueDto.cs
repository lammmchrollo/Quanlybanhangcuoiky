using System;

namespace Entity.DTOs
{
    public class DailyRevenueDto
    {
        public DateTime Date { get; set; }
        public decimal Revenue { get; set; }
        public int TotalQuantity { get; set; }
        public int TotalLines { get; set; }
    }
}

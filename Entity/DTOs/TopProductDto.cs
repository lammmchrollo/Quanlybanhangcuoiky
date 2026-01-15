namespace Entity.DTOs
{
    public class TopProductDto
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; } = "";
        public int TotalQuantity { get; set; }
        public decimal Revenue { get; set; }
    }
}

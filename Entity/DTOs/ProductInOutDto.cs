namespace Entity.DTOs
{
    public class ProductInOutDto
    {
        public int ProductId { get; set; }
        public string ProductCode { get; set; } = "";
        public string ProductName { get; set; } = "";

        public int InQty { get; set; }
        public decimal InAmount { get; set; }

        public int OutQty { get; set; }
        public decimal OutAmount { get; set; }

        public decimal GrossProfit { get; set; } // OutAmount - (ước tính vốn theo InAmount hoặc theo giá bán - giá nhập)
    }
}

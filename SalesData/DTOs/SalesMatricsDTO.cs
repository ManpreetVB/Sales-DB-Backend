namespace SalesData.DTOs
{
    public class SalesMatricsDTO
    {
        public decimal TotalSales { get; set; }
        public int TotalOrders { get; set; }
        public decimal AverageOrderValue { get; set; }

        public List<DailySalesDTO> DailySales { get; set; }
        public List<ProductDTO> TopProducts { get; set; }
        public List<RegionalSalesDTO> RegionalSales { get; set; }
    }
}

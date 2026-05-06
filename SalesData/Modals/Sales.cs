namespace SalesData.Modals
{
    public class Sales
    {
        public int SaleId { get; set; }
        public int ProductId { get; set; }
        public int RegionId { get; set; }
        public decimal SaleAmount { get; set; }
        public int Quantity { get; set; }
        public DateTime SaleDate { get; set; }
    }
}

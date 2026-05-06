using SalesData.DAL;
using SalesData.DTOs;
using SalesData.Modals;

namespace SalesData.BAL
{
    public class SalesBAL
    {
        private readonly SalesDAL _salesDAL;

        public SalesBAL(SalesDAL salesDAL)
        {
            _salesDAL = salesDAL;
        }

        public List<Sales> GetAllSales()
        {
            return _salesDAL.GetAllSales();
        }

        
public SalesMatricsDTO GetDashboardMetrics()
    {
        var sales = _salesDAL.GetAllSales();
            var products = _salesDAL.GetAllProducts();
            var regions = _salesDAL.GetAllRegions();
            var totalSales = sales.Sum(s => s.SaleAmount);
        var totalOrders = sales.Count;
        var avgOrder = totalOrders > 0 ? totalSales / totalOrders : 0;

    
        var dailySales = sales
            .GroupBy(s => s.SaleDate.Date)
            .Select(g => new DailySalesDTO
            {
                Date = g.Key,
                Amount = g.Sum(x => x.SaleAmount)
            })
            .OrderBy(x => x.Date)
            .ToList();

            // Top Products

            var topProducts = sales
    .GroupBy(s => s.ProductId)
    .Select(g => new ProductDTO
    {
        ProductId = g.Key,
        ProductName = products
            .FirstOrDefault(p => p.ProductId == g.Key)?.ProductName,
        TotalSales = g.Sum(x => x.SaleAmount),
        UnitsSold = g.Sum(x => x.Quantity)
    })
    .OrderByDescending(x => x.TotalSales)
    .Take(5)
    .ToList();
            var Products = sales
            .GroupBy(s => s.ProductId)
            .Select(g => new ProductDTO
            {
                ProductId = g.Key,
                TotalSales = g.Sum(x => x.SaleAmount),
                UnitsSold = g.Sum(x => x.Quantity)
            })
            .OrderByDescending(x => x.TotalSales)
            .Take(5)
            .ToList();

        // Regional Sales


        var regionalSales = sales
            .GroupBy(s => s.RegionId)
            .Select(g => new RegionalSalesDTO
            {
                RegionId = g.Key,
                RegionName = regions
            .FirstOrDefault(r => r.RegionId == g.Key)?.RegionName,
                TotalSales = g.Sum(x => x.SaleAmount)
            })
            .OrderByDescending(x => x.TotalSales)
        .ToList();


        return new SalesMatricsDTO
        {
            TotalSales = totalSales,
            TotalOrders = totalOrders,
            AverageOrderValue = avgOrder,
            DailySales = dailySales,
            TopProducts = topProducts,
            RegionalSales = regionalSales
        };
    }
        public bool AddSale(Sales sale)
        {
            if (sale.SaleAmount <= 0)
                return false;

            if (sale.Quantity <= 0)
                return false;

            return _salesDAL.AddSale(sale);
        }
    }
}

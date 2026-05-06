using System.Data.SqlClient;
using SalesData.Modals;
using System.Data.Common;
using System.Data;

namespace SalesData.DAL
{
    public class SalesDAL
    {
        private readonly string _connection;

        public SalesDAL(string connectionString)
        {
            _connection = connectionString;
        }


        public List<Sales> GetAllSales()
        {
            List<Sales> list = new List<Sales>();

            using (SqlConnection con = new SqlConnection(_connection))
            {
                string query = "SELECT * FROM Sales";

                SqlCommand cmd = new SqlCommand(query, con);

                con.Open();
                SqlDataReader dr = cmd.ExecuteReader();

                while (dr.Read())
                {
                    list.Add(new Sales
                    {
                        SaleId = Convert.ToInt32(dr["SaleId"]),
                        ProductId = Convert.ToInt32(dr["ProductId"]),
                        RegionId = Convert.ToInt32(dr["RegionId"]),
                        SaleAmount = Convert.ToDecimal(dr["SaleAmount"]),
                        Quantity = Convert.ToInt32(dr["Quantity"]),
                        SaleDate = Convert.ToDateTime(dr["SaleDate"])
                    });
                }
            }

            return list;
        }

        public List<Product> GetAllProducts()
        {
            List<Product> list = new List<Product>();

            using (SqlConnection con = new SqlConnection(_connection))
            {
                string query = "SELECT * FROM Products";
                SqlCommand cmd = new SqlCommand(query, con);

                con.Open();
                SqlDataReader dr = cmd.ExecuteReader();

                while (dr.Read())
                {
                    list.Add(new Product
                    {
                        ProductId = Convert.ToInt32(dr["ProductId"]),
                        ProductName = Convert.ToString(dr["ProductName"]),
                        Price = Convert.ToDecimal(dr["Price"]),
                        Category = Convert.ToString(dr["Category"])
                    });
                }
            }

            return list;
        }

        public List<Region> GetAllRegions()
        {
            List<Region> list = new List<Region>();

            using (SqlConnection con = new SqlConnection(_connection))
            {
                string query = "SELECT * FROM Regions";
                SqlCommand cmd = new SqlCommand(query, con);

                con.Open();
                SqlDataReader dr = cmd.ExecuteReader();

                while (dr.Read())
                {
                    list.Add(new Region
                    {
                        RegionId = Convert.ToInt32(dr["RegionId"]),
                        RegionName = Convert.ToString(dr["RegionName"])
                    });
                }
            }

            return list;
        }

        public bool AddSale(Sales sale)
        {
            using (SqlConnection con = new SqlConnection(_connection))
            {
                string query = @"INSERT INTO Sales 
        (ProductId, RegionId, SaleAmount, SaleDate, Quantity)
        VALUES (@ProductId, @RegionId, @SaleAmount, @SaleDate, @Quantity)";

                SqlCommand cmd = new SqlCommand(query, con);

                cmd.Parameters.AddWithValue("@ProductId", sale.ProductId);
                cmd.Parameters.AddWithValue("@RegionId", sale.RegionId);
                cmd.Parameters.AddWithValue("@SaleAmount", sale.SaleAmount);
                cmd.Parameters.AddWithValue("@SaleDate", DateTime.Now);
                cmd.Parameters.AddWithValue("@Quantity", sale.Quantity);

                con.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

    }
}




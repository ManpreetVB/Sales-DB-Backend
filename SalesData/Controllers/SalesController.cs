using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SalesData.BAL;
using SalesData.Modals;

namespace SalesData.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SalesController : ControllerBase
    {
        
            private readonly SalesBAL _salesBAL;

            public SalesController(SalesBAL salesBAL)
            {
                _salesBAL = salesBAL;
            }

            [HttpGet]
            public IActionResult GetSales()
            {
                var data = _salesBAL.GetAllSales();
                return Ok(data);
            }

        [HttpGet("matrics")]
        public IActionResult GetMatrics()
        {
            var data = _salesBAL.GetDashboardMetrics();
            return Ok(data);
        }

        [HttpPost("add")]
        public IActionResult AddSale([FromBody] Sales sale)
        {
            var result = _salesBAL.AddSale(sale);

            if (result)
                return Ok("Sale added");
            else
                return BadRequest("Error");
        }

    }
}

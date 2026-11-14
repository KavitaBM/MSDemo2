using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using OrderService.Models;

namespace OrderService.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrderrController : ControllerBase
    {
        private readonly HttpClient obj;

        public OrderrController(IHttpClientFactory factory)
        {
            obj = factory.CreateClient();
        }
        [HttpGet]
        public async Task<IActionResult> GetOrder()
        {
            var products = await obj.GetStringAsync("https://localhost:44318/api/Product");
            return Ok(products);
        }
    }
}

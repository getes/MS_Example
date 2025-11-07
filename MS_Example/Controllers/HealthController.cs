using Microsoft.AspNetCore.Mvc;
using AutoMapper;
using MS_Example.Models;
using MS_Example_Infra.Models;

namespace MS_Example.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class HealthController : ControllerBase
    {
        private readonly IMapper _mapper;

        public HealthController(IMapper mapper)
        {
            _mapper = mapper;
        }

        [HttpGet]
        public IActionResult Get()
        {
            try
            {
                // Test AutoMapper configuration
                var testProduct = new Product { Id = 1, Name = "Test", Price = 10.0m };
                var dbProduct = _mapper.Map<dBProduct>(testProduct);
                var mappedBack = _mapper.Map<Product>(dbProduct);

                return Ok(new
                {
                    Status = "Healthy",
                    AutoMapper = "Working",
                    TestMapping = new
                    {
                        Original = testProduct,
                        Mapped = dbProduct,
                        MappedBack = mappedBack
                    }
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    Status = "Error",
                    Message = ex.Message,
                    StackTrace = ex.StackTrace
                });
            }
        }
    }
}

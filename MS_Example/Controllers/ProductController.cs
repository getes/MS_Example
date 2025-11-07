using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MS_Example.Models;
using MS_Example_Infra;
using MS_Example_Infra.Models;
using AutoMapper;

namespace MS_Example.Controllers
{

    [ApiController]
    [Route("api/[controller]")]
    public class ProductsController : ControllerBase
    {
        private readonly ProductDbContext _context;
        private readonly IMapper _mapper;

        public ProductsController(ProductDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Product>>> GetProducts()
        {
            var products = await _context.Products.ToListAsync();
            return Ok(_mapper.Map<List<Product>>(products));
        }

        [HttpPost]
        public async Task<ActionResult<Product>> CreateProduct(Product product)
        {
            var dbProduct = _mapper.Map<dBProduct>(product);
            _context.Products.Add(dbProduct);
            await _context.SaveChangesAsync();

            // Map back to Product to get the generated Id
            var createdProduct = _mapper.Map<Product>(dbProduct);
            return CreatedAtAction(nameof(GetProducts), new { id = createdProduct.Id }, createdProduct);
        }
    }

}

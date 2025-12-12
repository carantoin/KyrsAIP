using KyrsAIP.Services;
using KyrsAIP.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Cors.Infrastructure;
using Microsoft.AspNetCore.Mvc;

namespace KursAPI.Controllers
{
    [ApiController]
    [Authorize]
    [Route("api/[controller]")]

    public class ProductController : ControllerBase
    {
        private readonly ProductService chitService;

        public ProductController(ProductService service)
        {
            this.chitService = service;
        }
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Product>>> GetAllChitatels()
        {
            return Ok(await chitService.GetAll());
        }
        [HttpGet("{id}")]
        public async Task<ActionResult<Product>> GetChitatelById(int id)
        {
            var chit = await chitService.GetById(id);
            if (chit == null) return NotFound();
            return Ok(chit);
        }
        [HttpPost]
        public async Task<ActionResult<Product>> CreateChitatel([FromBody] Product chit)
        {
            await chitService.Create(chit);
            return CreatedAtAction(nameof(GetChitatelById), new { Id = chit.Id }, chit);
        }
        [HttpPut("{id}")]
        public async Task<ActionResult<Product>> UpdateChitatel(int id, [FromBody] Product chit)
        {
            if (chit.Id != id) return BadRequest();
            await chitService.Update(chit);
            return Ok(chit);
        }
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            await chitService.Delete(id);
            return NoContent();
        }
    }
}
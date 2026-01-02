using Microsoft.AspNetCore.Mvc;
using RestApiApp.Models;
using System.Collections.Generic;
using System.Linq;

namespace RestApiApp.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ItemsController : ControllerBase
    {
        private static List<Item> items = new List<Item>
        {
            new Item { Id = 1, Name = "Item1" },
            new Item { Id = 2, Name = "Item2" }
        };

        [HttpGet]
        public IActionResult GetAll() => Ok(items);

        [HttpGet("{id}")]
        public IActionResult Get(int id)
        {
            var item = items.FirstOrDefault(x => x.Id == id);
            return item == null ? NotFound() : Ok(item);
        }

        [HttpPost]
        public IActionResult Create([FromBody] Item item)
        {
            if (item == null || string.IsNullOrEmpty(item.Name)) return BadRequest();
            item.Id = items.Max(x => x.Id) + 1;
            items.Add(item);
            return CreatedAtAction(nameof(Get), new { id = item.Id }, item);
        }

        [HttpPut("{id}")]
        public IActionResult Update(int id, [FromBody] Item updatedItem)
        {
            var item = items.FirstOrDefault(x => x.Id == id);
            if (item == null) return NotFound();
            if (updatedItem == null || string.IsNullOrEmpty(updatedItem.Name)) return BadRequest();
            item.Name = updatedItem.Name;
            return Ok(item);
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var item = items.FirstOrDefault(x => x.Id == id);
            if (item == null) return NotFound();
            items.Remove(item);
            return NoContent();
        }
    }
}
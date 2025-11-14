using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Migrations_test.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CounterController(AppDBContext _context) : ControllerBase
    {
        [HttpGet]
        public IActionResult GetCount()
        {
            var count = _context.Counter.Where(e => e.id == 1).FirstOrDefault();
            if (count == null)
            {
                return Ok(0);
            }
            return Ok(count.value);
        }

        [HttpPost]
        public IActionResult Increment()
        {
            var count = _context.Counter.Where(e => e.id == 1).FirstOrDefault();
            if (count == null)
            {
                count = new Count { value = 1 };
                _context.Counter.Add(count);
            }
            else
            {
                _context.Counter.Update(count);
                count.value += 1;
            }
            _context.SaveChanges();
            return Ok(count.value);
        }
    }
}

using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
public class ItemsController : ControllerBase
{
    private readonly IItemService _service;

    public ItemsController(IItemService service)
    {
        _service = service;
    }

    // GET: api/items
    [HttpGet]
    public IActionResult GetAll()
    {
        try
        {
            return Ok(_service.GetAll()); // 200 OK
        }
        catch (Exception ex)
        {
            return StatusCode(500, ex.Message); // Server error
        }
    }

    // GET: api/items/{id}
    [HttpGet("{id}")]
    public IActionResult GetById(int id)
    {
        try
        {
            var item = _service.GetById(id);
            if (item == null)
                return NotFound(); // 404

            return Ok(item); // 200
        }
        catch (Exception ex)
        {
            return StatusCode(500, ex.Message);
        }
    }

    // POST: api/items
    [HttpPost]
    public IActionResult Add(Item item)
    {
        try
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState); // 400 validation error

            var created = _service.Add(item);

            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created); // 201 Created
        }
        catch (Exception ex)
        {
            return StatusCode(500, ex.Message);
        }
    }

    // PUT: api/items
    [HttpPut]
    public IActionResult Update(Item item)
    {
        try
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState); // 400

            var updated = _service.Update(item);
            if (updated == null)
                return NotFound(); // 404

            return Ok(updated); // 200
        }
        catch (Exception ex)
        {
            return StatusCode(500, ex.Message);
        }
    }
}

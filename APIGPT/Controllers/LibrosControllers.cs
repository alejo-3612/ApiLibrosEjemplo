using Microsoft.AspNetCore.Mvc;
using APIGPT.Models;
using APIGPT.Interfaces;

namespace APIGPT.Controllers
{

    [ApiController]
    [Route("api/[controller]")]
    public class LibrosController : ControllerBase
    {
        private readonly ILibrosService _librosService;

        public LibrosController(ILibrosService librosService)
        {
            _librosService = librosService;
        }

        [HttpGet]
        public ActionResult<List<Libro>> GetAll()
            => Ok(_librosService.GetAll());

        [HttpGet("{id}")]
        public ActionResult<Libro> GetById(Guid id)
        {
            var libro = _librosService.GetById(id);
            return libro == null ? NotFound() : Ok(libro);
        }

        [HttpPost]
        public ActionResult<Libro> Create([FromBody] Libro libro)
        {
            var createdLibro = _librosService.Create(libro);
            return CreatedAtAction(nameof(GetById),
                new { id = createdLibro.Id },
                createdLibro);
        }

        [HttpPut("{id}")]
        public IActionResult Update(Guid id, [FromBody] Libro libro)
        {
            return !_librosService.Update(id, libro)
                ? NotFound()
                : NoContent();
        }

        [HttpPatch("{id}/status")]
        public IActionResult ChangeStatus(Guid id)
        {
            return !_librosService.ChangeStatus(id)
                ? NotFound()
                : NoContent();
        }
    }
}


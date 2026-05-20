using Microsoft.AspNetCore.Mvc;
using MorpionApi.Services;

namespace MorpionApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class MorpionController : ControllerBase
    {
        private readonly MorpionService _service;

        public MorpionController(MorpionService service)
        {
            _service = service;
        }

        // POST /api/morpion/creer
        [HttpPost("creer")]
        public IActionResult CreerPartie()
        {
            var partie = _service.CreerPartie();
            return Ok(partie);
        }

        // GET /api/morpion/{id}
        [HttpGet("{id}")]
        public IActionResult ObtenirPartie(Guid id)
        {
            var partie = _service.ObtenirPartie(id);
            if (partie == null) return NotFound("Partie introuvable");
            return Ok(partie);
        }

        // POST /api/morpion/{id}/jouer/{case}
        [HttpPost("{id}/jouer/{case_}")]
        public IActionResult JouerCoup(Guid id, int case_)
        {
            var (partie, erreur) = _service.JouerCoup(id, case_);
            if (partie == null) return NotFound(erreur);
            if (erreur != null) return BadRequest(erreur);
            return Ok(partie);
        }
    }
}
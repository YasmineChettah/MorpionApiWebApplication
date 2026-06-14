using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MorpionApi.Services;
using System.Security.Claims;

namespace MorpionApi.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class MorpionController : ControllerBase
    {
        private readonly MorpionService _service;

        public MorpionController(MorpionService service)
        {
            _service = service;
        }

        private string GetUserId() =>
            User.FindFirstValue(ClaimTypes.NameIdentifier)!;

        [HttpPost("creer")]
        public IActionResult CreerPartie()
        {
            var partie = _service.CreerPartie(GetUserId());
            return Ok(partie);
        }

        [HttpGet("{id}")]
        public IActionResult ObtenirPartie(Guid id)
        {
            var partie = _service.ObtenirPartie(id, GetUserId());
            if (partie == null) return NotFound("Partie introuvable");
            return Ok(partie);
        }

        [HttpPost("{id}/jouer/{case_}")]
        public IActionResult JouerCoup(Guid id, int case_)
        {
            var (partie, erreur) = _service.JouerCoup(id, case_, GetUserId());
            if (partie == null) return NotFound(erreur);
            if (erreur != null) return BadRequest(erreur);
            return Ok(partie);
        }
    }
}
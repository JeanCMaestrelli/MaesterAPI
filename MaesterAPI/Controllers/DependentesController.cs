using MaesterAPI.Models;
using MaesterAPI.Repository;
using Microsoft.AspNetCore.Mvc;

namespace MaesterAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class DependentesController : ControllerBase
    {
        private readonly DependentesRepository _repository;

        public DependentesController(DependentesRepository repository)
        {
            _repository = repository;
        }

        // GET: api/dependentes/cadastro/5
        [HttpGet("cadastro/{cadastroId}")]
        public async Task<IActionResult> GetByCadastroId(int cadastroId)
        {
            var dependentes = await _repository.GetDependentesByCadastroIdAsync(cadastroId);
            return Ok(dependentes);
        }

        // POST: api/dependentes/cadastro/5
        [HttpPost("cadastro/{cadastroId}")]
        public async Task<IActionResult> Create(int cadastroId, [FromBody] DependenteMdl dependente)
        {
            var id = await _repository.InsertDependenteAsync(dependente, cadastroId);
            //dependente.Id = id;
            return CreatedAtAction(nameof(GetByCadastroId), new { cadastroId }, dependente);
        }

        // DELETE: api/dependentes/10
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var response = await _repository.DeleteDependenteAsync(id);
            if (!response.IsOk)
                return BadRequest(response);

            return Ok(response);
        }
    }
}
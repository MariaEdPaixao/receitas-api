using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using receitas_da_duda.Infrastructure.Contexts;
using receitas_da_duda.Infrastructure.Persistense;

namespace receitas_da_duda.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RecipeCooksController : ControllerBase
    {
        private readonly RecipeCookContext _context;

        public RecipeCooksController(RecipeCookContext context)
        {
            _context = context;
        }

        // GET: api/RecipeCooks
        [HttpGet]
        [ProducesResponseType((int)HttpStatusCode.OK)] 
        public async Task<ActionResult<IEnumerable<RecipeCook>>> GetRecipesCook()
        {
            return await _context.RecipesCook.ToListAsync();
        }

        // GET: api/RecipeCooks/5
        [HttpGet("{id}")]
        [ProducesResponseType((int)HttpStatusCode.OK)] // retorna o objeto
        [ProducesResponseType((int)HttpStatusCode.NotFound)] //caso a receita com id não seja encontrada 
        public async Task<ActionResult<RecipeCook>> GetRecipeCook(Guid id)
        {
            var recipeCook = await _context.RecipesCook.FindAsync(id);

            if (recipeCook == null)
            {
                return NotFound();
            }

            return recipeCook;
        }

        // PUT: api/RecipeCooks/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        [ProducesResponseType((int)HttpStatusCode.NoContent)] //tudo esta certo, porem não precisa retornar um conteudo
        [ProducesResponseType((int)HttpStatusCode.BadRequest)] // Se o id fornecido na URL for diferente do id do objeto RecipeCook enviado no corpo da requisição.
        [ProducesResponseType((int)HttpStatusCode.NotFound)] //caso a receita com id não seja encontrada 
        public async Task<IActionResult> PutRecipeCook(Guid id, RecipeCook recipeCook)
        {
            if (id != recipeCook.Id)
            {
                return BadRequest();
            }

            _context.Entry(recipeCook).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!RecipeCookExists(id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }

            return NoContent();
        }

        // POST: api/RecipeCooks
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        [ProducesResponseType((int)HttpStatusCode.Created)] //tudo esta certo, retorna o objeto criado
        [ProducesResponseType((int)HttpStatusCode.BadRequest)] // Se houver falha na validação no modelo de entrada
        public async Task<ActionResult<RecipeCook>> PostRecipeCook(RecipeCook recipeCook)
        {
            _context.RecipesCook.Add(recipeCook);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetRecipeCook", new { id = recipeCook.Id }, recipeCook);
        }

        // DELETE: api/RecipeCooks/5
        [HttpDelete("{id}")]
        [ProducesResponseType((int)HttpStatusCode.NoContent)] // exclusão bem sucedida
        [ProducesResponseType((int)HttpStatusCode.NotFound)] //caso a receita com id não seja encontrada 
        public async Task<IActionResult> DeleteRecipeCook(Guid id)
        {
            var recipeCook = await _context.RecipesCook.FindAsync(id);
            if (recipeCook == null)
            {
                return NotFound();
            }

            _context.RecipesCook.Remove(recipeCook);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool RecipeCookExists(Guid id)
        {
            return _context.RecipesCook.Any(e => e.Id == id);
        }
    }
}

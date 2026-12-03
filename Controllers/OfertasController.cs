using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OffFoodApi.Data;
using OffFoodApi.Models;
using System.Text.Json;

namespace OffFoodApi.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class OfertasController : ControllerBase
    {
        private readonly DataContext _context;

        public OfertasController(DataContext context)
        {
            _context = context;
        }

        // GET /Ofertas/GetAll
        [HttpGet("GetAll")]
        public async Task<IActionResult> Get()
        {
            try
            {
                var ofertas = await _context.TB_OFERTAS.ToListAsync();
                return Ok(ofertas);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        // GET /Ofertas/1
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetSingle(int id)
        {
            try
            {
                var oferta = await _context.TB_OFERTAS
                    .FirstOrDefaultAsync(o => o.Id == id);

                if (oferta == null)
                {
                    return NotFound("Oferta não encontrada.");
                }

                return Ok(oferta);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        // POST /Ofertas - aceita um objeto { } ou uma lista [ ]
        [HttpPost]
        public async Task<IActionResult> Add()
        {
            try
            {
                using var reader = new StreamReader(Request.Body);
                var body = await reader.ReadToEndAsync();

                if (string.IsNullOrWhiteSpace(body))
                {
                    return BadRequest("Corpo da requisição vazio.");
                }

                List<Oferta> ofertas;

                // Tenta ler como array primeiro; se falhar, tenta ler como objeto único.
                var trimmed = body.Trim();
                if (trimmed.StartsWith("["))
                {
                    ofertas = JsonSerializer.Deserialize<List<Oferta>>(body)
                        ?? new List<Oferta>();
                }
                else
                {
                    var unica = JsonSerializer.Deserialize<Oferta>(body)
                        ?? throw new Exception("Não foi possível ler a oferta.");
                    ofertas = new List<Oferta> { unica };
                }

                if (ofertas == null || ofertas.Count == 0)
                {
                    return BadRequest("Informe ao menos uma oferta.");
                }

                foreach (var oferta in ofertas)
                {
                    oferta.Id = 0;
                    _context.TB_OFERTAS.Add(oferta);
                }

                await _context.SaveChangesAsync();

                var ids = ofertas.Select(o => o.Id).ToList();
                return Ok(ids);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        // PUT /Ofertas
        [HttpPut]
        public async Task<IActionResult> Update(Oferta oferta)
        {
            try
            {
                var ofertaBanco = await _context.TB_OFERTAS
                    .FirstOrDefaultAsync(o => o.Id == oferta.Id);

                if (ofertaBanco == null)
                {
                    return NotFound("Oferta não encontrada.");
                }

                ofertaBanco.Titulo = oferta.Titulo;
                ofertaBanco.Descricao = oferta.Descricao;
                ofertaBanco.Categoria = oferta.Categoria;
                ofertaBanco.PrecoOriginal = oferta.PrecoOriginal;
                ofertaBanco.PrecoPromocional = oferta.PrecoPromocional;
                ofertaBanco.Quantidade = oferta.Quantidade;
                ofertaBanco.JanelaInicio = oferta.JanelaInicio;
                ofertaBanco.JanelaFim = oferta.JanelaFim;
                ofertaBanco.Status = oferta.Status;

                int linhasAfetadas = await _context.SaveChangesAsync();
                return Ok(linhasAfetadas);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        // DELETE /Ofertas/1
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var oferta = await _context.TB_OFERTAS
                    .FirstOrDefaultAsync(o => o.Id == id);

                if (oferta == null)
                {
                    return NotFound("Oferta não encontrada.");
                }

                _context.TB_OFERTAS.Remove(oferta);
                int linhasAfetadas = await _context.SaveChangesAsync();
                return Ok(linhasAfetadas);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}

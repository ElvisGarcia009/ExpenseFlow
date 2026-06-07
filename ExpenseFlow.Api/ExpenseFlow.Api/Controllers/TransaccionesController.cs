using ExpenseFlow.Core.Categorization;
using ExpenseFlow.Core.DB;
using ExpenseFlow.Core.Extraction;
using ExpenseFlow.Core.Models;
using Microsoft.AspNetCore.Mvc;

namespace ExpenseFlow.Api.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class TransaccionesController(ExpenseFlowDB context, IExtractorTransacciones transacOpciones, Categorizador categorizar) : ControllerBase
    {
        private readonly ExpenseFlowDB _context = context;
        private readonly IExtractorTransacciones _transacOpciones = transacOpciones;
        private readonly Categorizador _categorizar = categorizar;


        [HttpPost(Name = "SubirEstadoCuentas")]
        public async Task<ActionResult<List<Transaccion>>> SubirDocumento(IFormFile documento, string? password)
        {
            if (documento == null || documento.Length == 0) return BadRequest();

            Stream document = documento.OpenReadStream();
            List<Transaccion> Transacciones = new();

            try
            {
                Transacciones = _transacOpciones.Extraer(document, password);

            } catch (Exception)
            {
                return BadRequest("PDF protegido o contraseña incorrecta");
            }
            


            foreach (Transaccion transaccion in Transacciones)
            {
                transaccion.Categoria = _categorizar.CategorizarTransaccion(transaccion.Entidad);
            }
            _context.AddRange(Transacciones);
            await _context.SaveChangesAsync();

            return Ok(Transacciones);
        }
    }
}

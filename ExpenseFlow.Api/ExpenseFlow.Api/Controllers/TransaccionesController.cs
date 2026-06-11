using ExpenseFlow.Core.DB.Contexto_Categoria;
using ExpenseFlow.Core.DB.Contexto_Transaccion;
using ExpenseFlow.Core.Extraction;
using ExpenseFlow.Core.Models;
using Microsoft.AspNetCore.Mvc;

namespace ExpenseFlow.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TransaccionesController(IExtractorTransacciones transacOpciones, ITransaccionContext context, ICategoriaContext categorizar) : ControllerBase
    {
        private readonly ITransaccionContext _context = context;
        private readonly IExtractorTransacciones _transacOpciones = transacOpciones;
        private readonly ICategoriaContext _categorizar = categorizar;


        [HttpGet("ConsultarGastos")]
        public ActionResult<List<Transaccion>> ConsultarGastos()
        {
            return _context.GetTransacciones();
        }


        [HttpPost("SubirDocumento")]
        public async Task<ActionResult<List<Transaccion>>> SubirDocumento(IFormFile documento, string? password)
        {
            if (documento == null || documento.Length == 0) return BadRequest();

            Stream document = documento.OpenReadStream();
            List<Transaccion> Transacciones = new();

            try
            {
                Transacciones = _transacOpciones.Extraer(document, password);
            }
            catch (Exception)
            {
                return BadRequest("PDF protegido o contraseña incorrecta");
            }

            foreach (Transaccion transaccion in Transacciones)
            {
                if (transaccion.CodigoCategoria1 == null) 
                {
                    transaccion.Categoria = "Otros";
                    continue;
                }

                transaccion.Categoria = _categorizar.EncontrarCategoria(int.Parse(transaccion.CodigoCategoria1));
            }

            await _context.SubirTransacciones(Transacciones);

            return Ok(Transacciones);
        }
    }
}

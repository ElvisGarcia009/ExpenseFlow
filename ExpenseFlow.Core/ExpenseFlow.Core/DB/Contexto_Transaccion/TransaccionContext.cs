using ExpenseFlow.Core.Models;

namespace ExpenseFlow.Core.DB.Contexto_Transaccion
{
    public class TransaccionContext(ExpenseFlowDB context): ITransaccionContext
    {
        private readonly ExpenseFlowDB _context = context;

        public List<Transaccion> GetTransacciones()
        {
            List<Transaccion> transacciones = _context.Transacciones.ToList(); ;

            return transacciones;
        }

        public async Task SubirTransacciones(List<Transaccion> transacciones)
        {
            _context.AddRange(transacciones);
            await _context.SaveChangesAsync();
        }
    }
}

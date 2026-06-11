using ExpenseFlow.Core.Models;

namespace ExpenseFlow.Core.DB.Contexto_Transaccion
{
    public interface ITransaccionContext
    {
        List<Transaccion> GetTransacciones();
        Task SubirTransacciones(List<Transaccion> transacciones);

    }
}

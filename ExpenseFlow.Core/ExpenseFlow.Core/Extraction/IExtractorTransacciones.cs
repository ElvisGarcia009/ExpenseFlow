using ExpenseFlow.Core.Models;

namespace ExpenseFlow.Core.Extraction
{
    public interface IExtractorTransacciones
    {
        List<Transaccion> Extraer(Stream documento, string? password);
    }
}

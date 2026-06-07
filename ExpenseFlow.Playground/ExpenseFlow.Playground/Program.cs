using ExpenseFlow.Core.Categorization;
using ExpenseFlow.Core.Extraction;
using ExpenseFlow.Core.Models;


//Transacciones
Stream documento = File.OpenRead(@"C:\Users\Elvis\csharp\PdfSpike\pdfSpike\example.pdf");
string password = "";

List<Transaccion> transacciones = new ExtractorBancoPopular().Extraer(documento, password);
Categorizador categorizador = new();

foreach (Transaccion transaccion in transacciones)
{
    transaccion.Categoria = categorizador.CategorizarTransaccion(transaccion.Entidad);
    transaccion.GetInfo();
}








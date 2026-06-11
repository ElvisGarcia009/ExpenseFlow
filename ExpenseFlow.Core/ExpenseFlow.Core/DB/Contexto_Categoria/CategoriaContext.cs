using System;

namespace ExpenseFlow.Core.DB.Contexto_Categoria
{
    public class CategoriaContext(ExpenseFlowDB context) : ICategoriaContext
    {
        private readonly ExpenseFlowDB _context = context;
        public string? EncontrarCategoria(int codigoComercio)
        {
            string categoria = _context.Categorias.Where(cat => cat.Codigo == codigoComercio).Select(cat => cat.Descrip).FirstOrDefault() ?? "Otros";

            return categoria;
        }
    }
}

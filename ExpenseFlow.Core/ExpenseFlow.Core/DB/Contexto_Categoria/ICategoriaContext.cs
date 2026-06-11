using System;
using System.Collections.Generic;
using System.Text;

namespace ExpenseFlow.Core.DB.Contexto_Categoria
{
    public interface ICategoriaContext
    {
        string? EncontrarCategoria(int codigoComercio);
    }
}

using System;
using System.Collections.Generic;
using System.Text;

namespace ExpenseFlow.Core.Categorization
{
    public class Categorizador
    {
        private readonly Dictionary<string, string> buscaCategoria = new();
        public Categorizador()
        {
            buscaCategoria.Add("smart fit", "Gimnasio");
            buscaCategoria.Add("pedidosya", "Comida");
            buscaCategoria.Add("farma", "Farmacia");
            buscaCategoria.Add("apple", "Gasto Digital");
            buscaCategoria.Add("spotify", "Streaming");
            buscaCategoria.Add("altice", "Servicios Básicos");
            buscaCategoria.Add("codecademy", "Gasto Digital");
            buscaCategoria.Add("fcia", "Farmacia");
        }

        public string CategorizarTransaccion(string entidad)
        {
            entidad = entidad.ToLower();

            string? result = buscaCategoria.Where(busca => entidad.Contains(busca.Key)).Select(busca => busca.Value).FirstOrDefault();

            result ??= "Otros";

            return result;

        }
    }
}

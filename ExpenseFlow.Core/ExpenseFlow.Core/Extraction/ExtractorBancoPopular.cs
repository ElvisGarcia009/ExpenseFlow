using ExpenseFlow.Core.Models;
using System.Globalization;
using UglyToad.PdfPig;
using UglyToad.PdfPig.Content;

namespace ExpenseFlow.Core.Extraction
{
    public class ExtractorBancoPopular : IExtractorTransacciones
    {
        public List<Transaccion> Extraer(Stream documento, string? password)
        {
            
            List<List<Word>> AllRenglones = new();
            List<Transaccion> resultado = new();
            PdfDocument document;


            if (password != null) document = PdfDocument.Open(documento, new ParsingOptions { Password = password });
            else document = PdfDocument.Open(documento); 
            

            AllRenglones = AgruparRenglones(document);
            resultado = ArmarTransacciones(AllRenglones);

            return resultado;
        }

        private List<List<Word>> AgruparRenglones(PdfDocument document)
        {
            List<List<Word>> AllRenglones = new();
            List<Word> renglon = new();
            double PosicionAnteriorY = 0, PosicionY = 0;
            int idx = 0;
            

            foreach (var page in document.GetPages())
            {
                foreach (var word in page.GetWords())
                {
                    PosicionY = Math.Round(word.BoundingBox.Bottom);

                    if (idx == 0)
                    {
                        PosicionAnteriorY = PosicionY;
                        renglon.Add(word);
                        idx++;
                        continue;
                    }


                    if (PosicionY == PosicionAnteriorY)
                    {
                        renglon.Add(word);
                    }
                    else
                    {
                        AllRenglones.Add(renglon);
                        renglon = [word];
                        PosicionAnteriorY = PosicionY;
                    }
                }
            }

            return AllRenglones;
        }

        private List<Transaccion> ArmarTransacciones(List<List<Word>> Renglones)
        {
            bool esFecha = false;
            string formarEntidad = "";
            List<Transaccion> resultado = new();
            int palabrasEntidad = 0;
            int idx = 3;

            for (int i = 0; i < Renglones.Count; i++)
            {
                //Se toma el renglon a analizar
                var linea = Renglones[i];

                //Todos los renglones de transaccion empiezan con una fecha tal que "dia/mes"
                esFecha = DateTime.TryParseExact(linea[0].Text, "dd/MM",
                    CultureInfo.InvariantCulture, DateTimeStyles.None, out _);

                //si el renglon no empieza con el formato de fecha indicado no es una transaccion, lo saltamos
                if (!esFecha) 
                { 
                    continue; 
                }

                Transaccion t = new();

                //Como nunca se sabe que tan largo será el nombre de la entidad, tomamos por sentado los 4 campos que siempre aparecen en una transaccion: las dos fechas, la referencia y el monto.
                //Estos campos siempre aparecen y siempre son una sola entidad, no hay que concatenar nada para obtenerlos a diferencia de la entidad, los codigos de categoria estan en el otro renglon (si es que hay).
                //Por lo tanto lo restamos del total de elementos del renglon y como resultado tenemos el nombre de la entidad (que tenemos que concatenar).
                palabrasEntidad = linea.Count();
                palabrasEntidad -= 4;


                //Tomamos el primer campo que es la primera fecha
                DateTime.TryParseExact(
                    linea[0].Text,
                    "dd/MM",
                    CultureInfo.InvariantCulture,
                    DateTimeStyles.None,
                    out DateTime fecha1);

                t.Fecha1 = fecha1;


                //Tomamos la segunda fecha
                DateTime.TryParseExact(
                    linea[1].Text,
                    "dd/MM",
                    CultureInfo.InvariantCulture,
                    DateTimeStyles.None,
                    out DateTime fecha2);

                t.Fecha2 = fecha2;

                //Tomamos la referencia
                t.Referencia = linea[2].Text;

                while (palabrasEntidad > 0)
                {
                    formarEntidad += linea[idx] + " ";

                    idx = idx + 1;
                    palabrasEntidad = palabrasEntidad - 1;
                }

                //Reseteamos estos valores para utilizarlos en el proximo ciclo
                idx = 3;
                t.Entidad = formarEntidad;
                formarEntidad = "";

                //Tomamos el ultimo valor del renglon, el monto
                decimal.TryParse(linea[linea.Count() - 1].Text, out decimal result);

                t.Monto = result;

                //Si hay un renglon existente despues de este y se puede parsear a int, entonces no es una fecha, es un codigo de categoria
                if (i + 1 < Renglones.Count && int.TryParse(Renglones[i + 1][0].Text, out _))
                {
                    var sig = Renglones[i + 1];
                    t.CodigoCategoria1 = sig[0].Text;

                    if (sig.Count > 1) 
                    { 
                        t.CodigoCategoria2 = sig[1].Text; 
                    }
                }

                resultado.Add(t);
            }

            return resultado;

        }
    }
}
